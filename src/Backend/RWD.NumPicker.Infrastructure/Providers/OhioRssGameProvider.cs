using System.ServiceModel.Syndication;
using System.Xml;
using RWD.NumPicker.Core.Interfaces;
using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Infrastructure.Providers;

/// <summary>
/// Fetches lottery drawings from Ohio Lottery FeedBurner RSS/XML feeds.
/// </summary>
public sealed class OhioRssGameProvider(HttpClient httpClient) : IGameDataProvider
{
    public string ProviderType => "OhioRss";

    public async Task<(IReadOnlyList<Drawing> Drawings, string Status, string? Note)> GetDrawingsAsync(
        GameDefinition game,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(game.SourceUrl))
            return ([], "Unavailable", "Missing RSS feed URL.");

        await using var stream = await httpClient.GetStreamAsync(game.SourceUrl, cancellationToken);
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        using var reader = XmlReader.Create(stream, settings);
        var feed = SyndicationFeed.Load(reader);
        var drawings = ParseFeed(feed, game);

        return (drawings, drawings.Count > 0 ? "Live" : "Unavailable", null);
    }

    internal static List<Drawing> ParseFeed(SyndicationFeed feed, GameDefinition game)
    {
        var drawings = new List<Drawing>();

        foreach (var item in feed.Items)
        {
            var title = item.Title?.Text ?? string.Empty;
            var summary = item.Summary?.Text ?? string.Empty;

            if (game.Slug == "lucky-for-life")
            {
                var datePart = title.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                if (!DateTime.TryParse(datePart, out var drawDate))
                    continue;

                var start = summary.IndexOf(':') + 2;
                var end = summary.IndexOf("<br", StringComparison.OrdinalIgnoreCase);
                if (start <= 1 || end <= start)
                    continue;

                var numbers = summary[start..end]
                    .Replace("+", ",")
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                var balls = new List<DrawnBall>();
                for (var i = 0; i < numbers.Length; i++)
                {
                    if (int.TryParse(numbers[i], out var val))
                        balls.Add(new DrawnBall(val, i + 1));
                }

                if (balls.Count >= game.BallCount)
                    drawings.Add(new Drawing(drawDate, balls));
            }
            else
            {
                var datePart = title.Split(' ', StringSplitOptions.RemoveEmptyEntries).LastOrDefault();
                if (!DateTime.TryParse(datePart, out var drawDate))
                    continue;

                var middayStart = summary.IndexOf("Midday:", StringComparison.OrdinalIgnoreCase);
                var eveningStart = summary.IndexOf("Evening:", StringComparison.OrdinalIgnoreCase);

                if (middayStart >= 0)
                {
                    var middayEnd = summary.IndexOf("<br", middayStart, StringComparison.OrdinalIgnoreCase);
                    var sliceEnd = middayEnd > middayStart ? middayEnd : summary.Length;
                    var raw = summary[(middayStart + "Midday:".Length)..sliceEnd].Trim();
                    var balls = ParseCommaNumbers(raw);
                    if (balls.Count == game.BallCount)
                        drawings.Add(new Drawing(drawDate.Date + new TimeSpan(12, 29, 0), balls));
                }

                if (eveningStart >= 0)
                {
                    var raw = summary[(eveningStart + "Evening:".Length)..].Trim();
                    var balls = ParseCommaNumbers(raw);
                    if (balls.Count == game.BallCount)
                        drawings.Add(new Drawing(drawDate.Date + new TimeSpan(19, 29, 0), balls));
                }
            }
        }

        return drawings;
    }

    private static List<DrawnBall> ParseCommaNumbers(string raw)
    {
        var parts = raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var balls = new List<DrawnBall>();
        for (var i = 0; i < parts.Length; i++)
        {
            if (int.TryParse(parts[i], out var val))
                balls.Add(new DrawnBall(val, i + 1));
        }
        return balls;
    }
}
