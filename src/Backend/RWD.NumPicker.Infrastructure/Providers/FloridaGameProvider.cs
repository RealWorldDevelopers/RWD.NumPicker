using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RWD.NumPicker.Core.Interfaces;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Infrastructure.Options;

namespace RWD.NumPicker.Infrastructure.Providers;

/// <summary>
/// Provides Florida Lottery drawing data from an optional configured JSON feed or deterministic sample data.
/// </summary>
public sealed class FloridaGameProvider(HttpClient httpClient, IOptions<NumPickerOptions> options) : IGameDataProvider
{
    public string ProviderType => "Florida";

    public async Task<(IReadOnlyList<Drawing> Drawings, string Status, string? Note)> GetDrawingsAsync(
        GameDefinition game,
        CancellationToken cancellationToken = default)
    {
        if (options.Value.FeedOverrides.TryGetValue(game.Id, out var overrideUrl) &&
            !string.IsNullOrWhiteSpace(overrideUrl))
        {
            var drawings = await httpClient.GetFromJsonAsync<List<Drawing>>(overrideUrl, cancellationToken) ?? [];
            return (drawings, drawings.Count > 0 ? "Live" : "Unavailable", null);
        }

        var sample = GenerateDeterministicSample(game);
        const string note = "Florida Lottery does not expose an unauthenticated public JSON/RSS API. Showing deterministic sample history; configure NumPicker:FeedOverrides to connect a live feed.";
        return (sample, "Sample", note);
    }

    internal static List<Drawing> GenerateDeterministicSample(GameDefinition game)
    {
        var rng = new Random(game.Id.GetHashCode(StringComparison.Ordinal));
        var drawings = new List<Drawing>();
        var baseDate = DateTime.UtcNow.Date;

        for (var i = 0; i < 60; i++)
        {
            var drawDate = game.IsDailyDraw
                ? baseDate.AddDays(-(i / 2)).AddHours(i % 2 == 0 ? 19.48 : 12.48)
                : baseDate.AddDays(-i * 3);

            var balls = new List<DrawnBall>();
            if (game.MinBallValue == 0)
            {
                for (var pos = 1; pos <= game.BallCount; pos++)
                    balls.Add(new DrawnBall(rng.Next(0, game.MaxBallValue + 1), pos));
            }
            else
            {
                var chosen = Enumerable.Range(game.MinBallValue, game.MaxBallValue - game.MinBallValue + 1)
                    .OrderBy(_ => rng.Next())
                    .Take(game.BallCount)
                    .OrderBy(n => n)
                    .ToList();

                for (var pos = 0; pos < chosen.Count; pos++)
                    balls.Add(new DrawnBall(chosen[pos], pos + 1));
            }

            if (game.HasSpecialBall)
                balls.Add(new DrawnBall(rng.Next(1, game.MaxSpecialBallValue + 1), game.BallCount + 1));

            drawings.Add(new Drawing(drawDate, balls));
        }

        return drawings;
    }
}
