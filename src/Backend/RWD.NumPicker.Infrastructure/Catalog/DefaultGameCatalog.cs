using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Infrastructure.Catalog;

/// <summary>
/// Built-in catalog of supported Common (multi-state) and State-specific lottery games.
/// </summary>
public static class DefaultGameCatalog
{
    public static IReadOnlyList<GameDefinition> Games { get; } =
    [
        // Common (Multi-State) Games
        new GameDefinition
        {
            Id = "common-mega-millions",
            Slug = "mega-millions",
            Name = "Mega Millions",
            Category = GameCategory.Common,
            MinBallValue = 1,
            MaxBallValue = 70,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Mega Ball",
            MaxSpecialBallValue = 24,
            DrawDays = [DayOfWeek.Tuesday, DayOfWeek.Friday],
            Description = "Multi-state jackpot game drawing 5 white balls (1–70) and 1 Mega Ball (1–24).",
            RulesSummary = "Pick 5 numbers from 1 to 70 and 1 Mega Ball from 1 to 24. Drawings are held Tuesdays and Fridays.",
            ProviderType = "Soda",
            SourceUrl = "https://data.ny.gov",
            TableId = "5xaw-6ayf"
        },
        new GameDefinition
        {
            Id = "common-powerball",
            Slug = "powerball",
            Name = "Powerball",
            Category = GameCategory.Common,
            MinBallValue = 1,
            MaxBallValue = 69,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Powerball",
            MaxSpecialBallValue = 26,
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Saturday],
            Description = "Multi-state jackpot game drawing 5 white balls (1–69) and 1 Powerball (1–26).",
            RulesSummary = "Pick 5 numbers from 1 to 69 and 1 Powerball from 1 to 26. Drawings are held Mondays, Wednesdays, and Saturdays.",
            ProviderType = "Soda",
            SourceUrl = "https://data.ny.gov",
            TableId = "d6yy-54nr"
        },
        new GameDefinition
        {
            Id = "common-millionaire-for-life",
            Slug = "millionaire-for-life",
            Name = "Millionaire for Life",
            Category = GameCategory.Common,
            MinBallValue = 1,
            MaxBallValue = 58,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Millionaire Ball",
            MaxSpecialBallValue = 5,
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday],
            Description = "Multi-state lifetime-prize game drawing 5 balls (1–58) and 1 Millionaire Ball (1–5).",
            RulesSummary = "Pick 5 numbers from 1 to 58 and 1 Millionaire Ball from 1 to 5. Drawings occur nightly.",
            ProviderType = "Soda",
            SourceUrl = "https://data.ny.gov",
            TableId = "a4w9-a3tp"
        },

        // Ohio Games
        new GameDefinition
        {
            Id = "oh-pick-3",
            Slug = "pick-3",
            Name = "Ohio Pick 3",
            Category = GameCategory.State,
            StateCode = "OH",
            StateName = "Ohio",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 3,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Ohio daily 3-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 3 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "OhioRss",
            SourceUrl = "http://feeds.feedburner.com/ohiolottery/pick3?format=xml"
        },
        new GameDefinition
        {
            Id = "oh-pick-4",
            Slug = "pick-4",
            Name = "Ohio Pick 4",
            Category = GameCategory.State,
            StateCode = "OH",
            StateName = "Ohio",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 4,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Ohio daily 4-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 4 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "OhioRss",
            SourceUrl = "http://feeds.feedburner.com/ohiolottery/pick4?format=xml"
        },
        new GameDefinition
        {
            Id = "oh-pick-5",
            Slug = "pick-5",
            Name = "Ohio Pick 5",
            Category = GameCategory.State,
            StateCode = "OH",
            StateName = "Ohio",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 5,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Ohio daily 5-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 5 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "OhioRss",
            SourceUrl = "http://feeds.feedburner.com/ohiolottery/pick5?format=xml"
        }
    ];
}
