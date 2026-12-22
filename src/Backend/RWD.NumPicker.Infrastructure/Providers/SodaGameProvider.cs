using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using RWD.NumPicker.Core.Interfaces;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Infrastructure.Options;

namespace RWD.NumPicker.Infrastructure.Providers;

/// <summary>
/// Fetches lottery drawings from Socrata Open Data (SODA) REST JSON endpoints.
/// </summary>
public sealed class SodaGameProvider(HttpClient httpClient, IOptions<NumPickerOptions> options) : IGameDataProvider
{
    public string ProviderType => "Soda";

    public async Task<(IReadOnlyList<Drawing> Drawings, string Status, string? Note)> GetDrawingsAsync(
        GameDefinition game,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(game.SourceUrl) || string.IsNullOrWhiteSpace(game.TableId))
            return ([], "Unavailable", "Missing SODA source URL or dataset table ID.");

        var sinceDate = DateTime.UtcNow.AddYears(-1).ToString("yyyy-MM-dd");
        var baseUrl = game.SourceUrl.TrimEnd('/');
        var requestUrl = $"{baseUrl}/resource/{Uri.EscapeDataString(game.TableId)}.json?$where=draw_date > '{sinceDate}'&$order=draw_date DESC&$limit=500";

        using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
        var appToken = options.Value.Soda.AppToken;
        if (!string.IsNullOrWhiteSpace(appToken))
            request.Headers.TryAddWithoutValidation("X-App-Token", appToken);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var rows = await response.Content.ReadFromJsonAsync<List<JsonElement>>(cancellationToken: cancellationToken)
            ?? [];

        var drawings = ParseSodaRows(rows, game);
        var note = drawings.Count == 0
            ? "SODA dataset returned no drawings within the last year."
            : null;

        return (drawings, drawings.Count > 0 ? "Live" : "Unavailable", note);
    }

    public static List<Drawing> ParseSodaRows(IReadOnlyList<JsonElement> rows, GameDefinition game)
    {
        var drawings = new List<Drawing>();

        foreach (var row in rows)
        {
            if (!row.TryGetProperty("draw_date", out var drawDateProp) ||
                !DateTime.TryParse(drawDateProp.GetString(), out var drawDate))
            {
                continue;
            }

            if (!row.TryGetProperty("winning_numbers", out var winningProp))
                continue;

            var parts = (winningProp.GetString() ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < game.BallCount)
                continue;

            var balls = new List<DrawnBall>();
            for (var i = 0; i < game.BallCount; i++)
            {
                if (int.TryParse(parts[i], out var ballVal))
                    balls.Add(new DrawnBall(ballVal, i + 1));
            }

            if (game.HasSpecialBall)
            {
                int? specialVal = null;
                if (parts.Length > game.BallCount && int.TryParse(parts[game.BallCount], out var embedded))
                    specialVal = embedded;
                else if (TryGetIntProperty(row, "mega_ball", out var mega))
                    specialVal = mega;
                else if (TryGetIntProperty(row, "cash_ball", out var cash))
                    specialVal = cash;
                else if (TryGetIntProperty(row, "mill_ball", out var mill))
                    specialVal = mill;

                if (specialVal.HasValue)
                    balls.Add(new DrawnBall(specialVal.Value, game.BallCount + 1));
            }

            if (balls.Count >= game.BallCount)
                drawings.Add(new Drawing(drawDate, balls));
        }

        return drawings;
    }

    private static bool TryGetIntProperty(JsonElement element, string propertyName, out int value)
    {
        value = 0;
        if (!element.TryGetProperty(propertyName, out var prop))
            return false;

        return prop.ValueKind switch
        {
            JsonValueKind.Number => prop.TryGetInt32(out value),
            JsonValueKind.String => int.TryParse(prop.GetString(), out value),
            _ => false
        };
    }
}
