using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Core.Services;

namespace RWD.NumPicker.Tests;

public sealed class StatsAndPickServiceTests
{
    private static readonly GameDefinition MegaMillions = new()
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
        DrawDays = [DayOfWeek.Tuesday, DayOfWeek.Friday]
    };

    [Fact]
    public void BuildStats_And_GeneratePicks_ProduceValidNonEmptySuggestions()
    {
        var drawings = new List<Drawing>
        {
            new(new DateTime(2026, 12, 18), [new(3, 1), new(18, 2), new(32, 3), new(47, 4), new(64, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 15), [new(5, 1), new(21, 2), new(35, 3), new(51, 4), new(68, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 11), [new(3, 1), new(21, 2), new(40, 3), new(55, 4), new(69, 5), new(9, 6)])
        };

        var nextDraw = new DateTime(2026, 12, 22);
        var stats = StatsService.BuildStats(MegaMillions, drawings, nextDraw);
        var picks = PickGeneratorService.GeneratePicks(MegaMillions, stats);

        Assert.Equal(6, stats.Count);
        Assert.NotEmpty(picks);
        Assert.All(picks, p => Assert.Equal(6, p.Balls.Count));
    }

    [Fact]
    public void BuildStats_WithEmptyDrawings_DoesNotThrow()
    {
        var nextDraw = new DateTime(2026, 12, 22);
        var stats = StatsService.BuildStats(MegaMillions, [], nextDraw);
        var picks = PickGeneratorService.GeneratePicks(MegaMillions, stats);

        Assert.Equal(6, stats.Count);
        Assert.NotEmpty(picks);
    }

    [Fact]
    public void BuildStats_UsesGameDrawDays_AndPreservesDecimalPrecision()
    {
        var powerball = new GameDefinition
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
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Saturday]
        };

        var drawings = new List<Drawing>
        {
            new(new DateTime(2026, 12, 19), [new(4, 1), new(18, 2), new(32, 3), new(47, 4), new(64, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 16), [new(5, 1), new(21, 2), new(35, 3), new(51, 4), new(68, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 14), [new(4, 1), new(21, 2), new(40, 3), new(55, 4), new(69, 5), new(9, 6)])
        };

        // Next draw: Mon Dec 21, 2026.
        // Ball 4 in pos 1: positional 2/3 (66.67%), overall 2/3 (66.67%) => frequencyScore = 333.33
        // Last hit: Dec 19 => 2 days elapsed => overdueScore = 2 * 0.5 = 1.0 => 334.33
        var stats = StatsService.BuildStats(powerball, drawings, new DateTime(2026, 12, 21));
        var ball4 = stats[0].Single(b => b.Id == 4);

        Assert.Equal(334.33, ball4.Score);
    }

    [Fact]
    public void BuildStats_BlendsOverallDrumFrequency_ForLottoGames()
    {
        var powerball = new GameDefinition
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
            DrawDays = [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Saturday]
        };

        // Ball 18 appears in pos 2 once AND in pos 1 once (overall 2/2 = 100%, pos 2 = 1/2 = 50%).
        // Ball 19 appears only in pos 2 once (overall 1/2 = 50%, pos 2 = 1/2 = 50%) on the same date.
        var drawings = new List<Drawing>
        {
            new(new DateTime(2026, 12, 19), [new(5, 1), new(18, 2), new(32, 3), new(47, 4), new(64, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 19), [new(6, 1), new(19, 2), new(35, 3), new(51, 4), new(68, 5), new(12, 6)]),
            new(new DateTime(2026, 12, 16), [new(18, 1), new(21, 2), new(40, 3), new(55, 4), new(69, 5), new(9, 6)])
        };

        var stats = StatsService.BuildStats(powerball, drawings, new DateTime(2026, 12, 21));
        var ball18Pos2 = stats[1].Single(b => b.Id == 18);
        var ball19Pos2 = stats[1].Single(b => b.Id == 19);

        Assert.True(ball18Pos2.Score > ball19Pos2.Score);
    }

    [Fact]
    public void BuildStats_UsesDailyHourMultiplier_ForPickGames()
    {
        var pick3 = new GameDefinition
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
            IsDailyDraw = true
        };

        var drawings = new List<Drawing>
        {
            new(new DateTime(2026, 12, 21, 19, 29, 0), [new(4, 1), new(1, 2), new(7, 3)]),
            new(new DateTime(2026, 12, 21, 12, 29, 0), [new(9, 1), new(2, 2), new(8, 3)])
        };

        // Next draw: Dec 22, 12:29 (17 hours after Dec 21 19:29).
        // Digit 4 in pos 1: 1/2 = 50% * 5 = 250.0 + (17 * 0.15 = 2.55) => 252.55
        var stats = StatsService.BuildStats(pick3, drawings, new DateTime(2026, 12, 22, 12, 29, 0));
        var digit4 = stats[0].Single(b => b.Id == 4);

        Assert.Equal(252.55, digit4.Score);
    }

    [Fact]
    public void BuildStats_And_GeneratePicks_ForFloridaLotto_UsesPositionalBoundsAndNoRepeats()
    {
        var flLotto = new GameDefinition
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
            IsDailyDraw = false,
            DrawDays = [DayOfWeek.Wednesday, DayOfWeek.Saturday]
        };

        var drawings = new List<Drawing>
        {
            new(new DateTime(2026, 12, 19), [new(15, 1), new(20, 2), new(26, 3), new(31, 4), new(42, 5), new(50, 6)]),
            new(new DateTime(2026, 12, 16), [new(15, 1), new(20, 2), new(28, 3), new(35, 4), new(44, 5), new(53, 6)]),
            new(new DateTime(2026, 12, 12), [new(3, 1), new(12, 2), new(22, 3), new(30, 4), new(40, 5), new(49, 6)])
        };

        var stats = StatsService.BuildStats(flLotto, drawings, new DateTime(2026, 12, 23));
        var picks = PickGeneratorService.GeneratePicks(flLotto, stats);

        Assert.Equal(1, stats[0].Min(b => b.Id));
        Assert.Equal(48, stats[0].Max(b => b.Id));
        Assert.Equal(6, stats[5].Min(b => b.Id));
        Assert.Equal(53, stats[5].Max(b => b.Id));

        Assert.Contains(picks, p => p.StrategyName == "Zone");
        Assert.Contains(picks, p => p.StrategyName == "Ascending");
        Assert.All(picks, p => Assert.Equal(6, p.Balls.Select(b => b.Id).Distinct().Count()));
    }
}
