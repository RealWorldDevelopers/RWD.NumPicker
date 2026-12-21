using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Core.Interfaces;

/// <summary>
/// Fetches historical drawings for a configured lottery game.
/// </summary>
public interface IGameDataProvider
{
    /// <summary>
    /// Gets the provider identifier (e.g., "Soda", "OhioRss", "Florida").
    /// </summary>
    string ProviderType { get; }

    /// <summary>
    /// Retrieves recent drawings for the specified game.
    /// </summary>
    Task<(IReadOnlyList<Drawing> Drawings, string Status, string? Note)> GetDrawingsAsync(
        GameDefinition game,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Orchestrates game catalog lookup and full statistical/pick analysis.
/// </summary>
public interface IGameAnalysisService
{
    IReadOnlyList<GameDefinition> GetAllGames();
    GameDefinition? FindGame(string groupOrState, string slug);
    Task<GameAnalysisResponse?> AnalyzeGameAsync(
        string groupOrState,
        string slug,
        CancellationToken cancellationToken = default);
}
