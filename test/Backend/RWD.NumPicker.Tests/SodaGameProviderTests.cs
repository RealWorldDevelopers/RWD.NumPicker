using System.Text.Json;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Infrastructure.Providers;

namespace RWD.NumPicker.Tests;

public sealed class SodaGameProviderTests
{
    [Fact]
    public void ParseSodaRows_ParsesCash4LifeAndPowerballFormats()
    {
        var cash4Life = new GameDefinition
        {
            Id = "fl-cash4life",
            Slug = "cash4life",
            Name = "Cash4Life",
            Category = GameCategory.State,
            StateCode = "FL",
            MinBallValue = 1,
            MaxBallValue = 60,
            BallCount = 5,
            HasSpecialBall = true,
            SpecialBallName = "Cash Ball",
            MaxSpecialBallValue = 4
        };

        var json = JsonDocument.Parse("""
        [
          {
            "draw_date": "2026-02-21T00:00:00.000",
            "winning_numbers": "20 25 30 52 55",
            "cash_ball": "04"
          }
        ]
        """).RootElement.EnumerateArray().ToList();

        var drawings = SodaGameProvider.ParseSodaRows(json, cash4Life);

        Assert.Single(drawings);
        Assert.Equal(6, drawings[0].Balls.Count);
        Assert.Equal(4, drawings[0].Balls[5].Id);
        Assert.Equal(6, drawings[0].Balls[5].Sequence);
    }

    [Fact]
    public void ParseSodaRows_ParsesMillionaireForLifeFormat()
    {
        var millionaireForLife = new GameDefinition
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
            MaxSpecialBallValue = 5
        };

        var json = JsonDocument.Parse("""
        [
          {
            "draw_date": "2026-12-21T00:00:00.000",
            "winning_numbers": "06 17 21 25 40",
            "mill_ball": "2"
          }
        ]
        """).RootElement.EnumerateArray().ToList();

        var drawings = SodaGameProvider.ParseSodaRows(json, millionaireForLife);

        Assert.Single(drawings);
        Assert.Equal(6, drawings[0].Balls.Count);
        Assert.Equal(2, drawings[0].Balls[5].Id);
        Assert.Equal(6, drawings[0].Balls[5].Sequence);
    }
}
