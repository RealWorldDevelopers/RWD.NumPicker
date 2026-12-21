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
}
