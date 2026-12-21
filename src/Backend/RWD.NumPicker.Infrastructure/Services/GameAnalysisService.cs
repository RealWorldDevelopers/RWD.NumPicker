using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RWD.NumPicker.Core.Interfaces;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Core.Services;
using RWD.NumPicker.Infrastructure.Catalog;
using RWD.NumPicker.Infrastructure.Options;

namespace RWD.NumPicker.Infrastructure.Services;

/// <summary>
/// Coordinates game catalog lookup, cached feed retrieval, statistics calculation, and pick generation.
/// </summary>
public sealed class GameAnalysisService(
    IEnumerable<IGameDataProvider> providers,
    IMemoryCache cache,
    IOptions<NumPickerOptions> options,
    ILogger<GameAnalysisService> logger) : IGameAnalysisService
{
    private readonly Dictionary<string, IGameDataProvider> _providers =
        providers.ToDictionary(p => p.ProviderType, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<GameDefinition> GetAllGames() => DefaultGameCatalog.Games;

    public GameDefinition? FindGame(string groupOrState, string slug)
    {
        var normalizedGroup = groupOrState.Trim();
        var normalizedSlug = slug.Trim();

        return DefaultGameCatalog.Games.FirstOrDefault(g =>
            string.Equals(g.Slug, normalizedSlug, StringComparison.OrdinalIgnoreCase) &&
            (string.Equals(normalizedGroup, "common", StringComparison.OrdinalIgnoreCase)
                ? g.Category == GameCategory.Common
                : string.Equals(g.StateCode, normalizedGroup, StringComparison.OrdinalIgnoreCase)));
    }

    public async Task<GameAnalysisResponse?> AnalyzeGameAsync(
        string groupOrState,
        string slug,
        CancellationToken cancellationToken = default)
    {
        var game = FindGame(groupOrState, slug);
        if (game is null)
            return null;

        var cacheKey = $"analysis:{game.Id}";
        if (cache.TryGetValue(cacheKey, out GameAnalysisResponse? cached) && cached is not null)
            return cached;

        IReadOnlyList<Drawing> drawings = [];
        var status = "Unavailable";
        string? note = null;

        if (_providers.TryGetValue(game.ProviderType, out var provider))
        {
            try
            {
                (drawings, status, note) = await provider.GetDrawingsAsync(game, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to fetch drawings for {GameId} via {Provider}", game.Id, game.ProviderType);
                status = "Unavailable";
                note = "Unable to reach upstream lottery data feed right now.";
            }
        }
        else
        {
            note = $"No data provider registered for '{game.ProviderType}'.";
        }

        var nextDrawDate = DrawScheduleService.CalculateNextDrawDate(game);
        var stats = StatsService.BuildStats(game, drawings, nextDrawDate);
        var picks = PickGeneratorService.GeneratePicks(game, stats);

        var response = new GameAnalysisResponse(
            Game: game,
            NextDrawDate: nextDrawDate,
            DataSourceStatus: status,
            DataSourceNote: note,
            RecentDrawings: drawings.Take(20).ToList(),
            Picks: picks,
            BallStatsByPosition: stats);

        var ttl = TimeSpan.FromMinutes(Math.Max(1, options.Value.CacheMinutes));
        cache.Set(cacheKey, response, ttl);

        return response;
    }
}
