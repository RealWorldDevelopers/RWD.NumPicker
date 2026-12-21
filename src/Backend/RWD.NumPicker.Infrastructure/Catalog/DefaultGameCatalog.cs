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
            MaxSpecialBallValue = 25,
            DrawDays = [DayOfWeek.Tuesday, DayOfWeek.Friday],
            Description = "Multi-state jackpot game drawing 5 white balls (1–70) and 1 Mega Ball (1–25).",
            RulesSummary = "Pick 5 numbers from 1 to 70 and 1 Mega Ball from 1 to 25. Drawings are held Tuesdays and Fridays.",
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
            Id = "common-lucky-for-life",
            Slug = "lucky-for-life",
            Name = "Lucky for Life",
            Category = GameCategory.Common,
            MinBallValue = 1,
            MaxBallValue = 48,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Lucky Ball",
            MaxSpecialBallValue = 18,
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday],
            Description = "Multi-state lifetime-prize game drawing 5 balls (1–48) and 1 Lucky Ball (1–18).",
            RulesSummary = "Pick 5 numbers from 1 to 48 and 1 Lucky Ball from 1 to 18. Drawings occur nightly.",
            ProviderType = "OhioRss",
            SourceUrl = "http://feeds.feedburner.com/OhioLottery-LuckyForLifeRecentWinningNumbers?format=xml"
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

        // Florida Games
        new GameDefinition
        {
            Id = "fl-lotto",
            Slug = "florida-lotto",
            Name = "Florida Lotto",
            Category = GameCategory.State,
            StateCode = "FL",
            StateName = "Florida",
            MinBallValue = 1,
            MaxBallValue = 53,
            BallCount = 6,
            HasSpecialBall = false,
            DrawDays = [DayOfWeek.Wednesday, DayOfWeek.Saturday],
            Description = "Florida's flagship 6-ball jackpot game (1–53).",
            RulesSummary = "Pick 6 numbers from 1 to 53. Drawings are held Wednesdays and Saturdays.",
            ProviderType = "Florida"
        },
        new GameDefinition
        {
            Id = "fl-cash4life",
            Slug = "cash4life",
            Name = "Cash4Life",
            Category = GameCategory.State,
            StateCode = "FL",
            StateName = "Florida",
            MinBallValue = 1,
            MaxBallValue = 60,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Cash Ball",
            MaxSpecialBallValue = 4,
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday],
            Description = "Multi-state game offered in Florida drawing 5 balls (1–60) and 1 Cash Ball (1–4).",
            RulesSummary = "Pick 5 numbers from 1 to 60 and 1 Cash Ball from 1 to 4. Drawings are held nightly.",
            ProviderType = "Soda",
            SourceUrl = "https://data.ny.gov",
            TableId = "kwxv-fwze"
        },
        new GameDefinition
        {
            Id = "fl-pick-3",
            Slug = "pick-3",
            Name = "Florida Pick 3",
            Category = GameCategory.State,
            StateCode = "FL",
            StateName = "Florida",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 3,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Florida daily 3-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 3 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "Florida"
        },
        new GameDefinition
        {
            Id = "fl-pick-4",
            Slug = "pick-4",
            Name = "Florida Pick 4",
            Category = GameCategory.State,
            StateCode = "FL",
            StateName = "Florida",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 4,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Florida daily 4-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 4 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "Florida"
        },
        new GameDefinition
        {
            Id = "fl-pick-5",
            Slug = "pick-5",
            Name = "Florida Pick 5",
            Category = GameCategory.State,
            StateCode = "FL",
            StateName = "Florida",
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 5,
            HasSpecialBall = false,
            IsDailyDraw = true,
            Description = "Florida daily 5-digit draw game with Midday and Evening drawings.",
            RulesSummary = "Pick 5 digits from 0 to 9 (repeats allowed). Midday and Evening drawings occur daily.",
            ProviderType = "Florida"
        }
    ];
}
