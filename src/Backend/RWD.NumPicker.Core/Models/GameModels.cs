namespace RWD.NumPicker.Core.Models;

/// <summary>
/// Categorizes a lottery game as multi-state (Common) or state-specific.
/// </summary>
public enum GameCategory
{
    Common,
    State
}

/// <summary>
/// Defines configuration, rules, and data source metadata for a lottery game.
/// </summary>
public sealed record GameDefinition
{
    public required string Id { get; init; }
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required GameCategory Category { get; init; }
    public string? StateCode { get; init; }
    public string? StateName { get; init; }
    public int MinBallValue { get; init; } = 1;
    public int MaxBallValue { get; init; }
    public int BallCount { get; init; }
    public bool HasSpecialBall { get; init; }
    public string? SpecialBallName { get; init; }
    public int MaxSpecialBallValue { get; init; }
    public bool IsDailyDraw { get; init; }
    public IReadOnlyList<DayOfWeek> DrawDays { get; init; } = [];
    public string Description { get; init; } = string.Empty;
    public string RulesSummary { get; init; } = string.Empty;
    public string ProviderType { get; init; } = string.Empty;
    public string SourceUrl { get; init; } = string.Empty;
    public string? TableId { get; init; }
}

/// <summary>
/// Represents a single ball drawn in a lottery drawing or generated pick.
/// </summary>
public sealed record DrawnBall(int Id, int Sequence);

/// <summary>
/// Represents a single lottery drawing with its date and drawn balls.
/// </summary>
public sealed record Drawing(DateTime DrawDate, IReadOnlyList<DrawnBall> Balls);

/// <summary>
/// Holds frequency and overdue scoring metrics for a ball at a specific position.
/// </summary>
public sealed class BallStat
{
    public int Id { get; init; }
    public int Position { get; init; }
    public DateTime LastHit { get; set; }
    public double Score { get; set; }
    public int HitCount { get; set; }
}

/// <summary>
/// Represents a generated number pick along with the strategy used.
/// </summary>
public sealed record PickSuggestion(string StrategyName, IReadOnlyList<DrawnBall> Balls);

/// <summary>
/// API response payload containing game metadata, next draw, picks, recent drawings, and ball statistics.
/// </summary>
public sealed record GameAnalysisResponse(
    GameDefinition Game,
    DateTime NextDrawDate,
    string DataSourceStatus,
    string? DataSourceNote,
    IReadOnlyList<Drawing> RecentDrawings,
    IReadOnlyList<PickSuggestion> Picks,
    IReadOnlyList<IReadOnlyList<BallStat>> BallStatsByPosition);
