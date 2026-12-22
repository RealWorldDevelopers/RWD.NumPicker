using System.ServiceModel.Syndication;
using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Infrastructure.Providers;

namespace RWD.NumPicker.Tests;

public sealed class OhioRssGameProviderTests
{
    [Fact]
    public void ParseFeed_LuckyForLife_ParsesLuckyBall_AndOrdersDescending()
    {
        var luckyForLife = new GameDefinition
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
            MaxSpecialBallValue = 18
        };

        var feed = new SyndicationFeed
        {
            Items =
            [
                new SyndicationItem
                {
                    Title = new TextSyndicationContent("Draw Date: Thursday, 08/28/2025"),
                    Summary = new TextSyndicationContent("Winning Numbers: 8,10,17,23,33<br />Lucky Ball: 2<br />Matched 5 + Lucky Ball: 0<br />")
                },
                new SyndicationItem
                {
                    Title = new TextSyndicationContent("Draw Date: Friday, 08/29/2025"),
                    Summary = new TextSyndicationContent("Winning Numbers: 8,14,22,24,30<br />Lucky Ball: 17<br />Matched 5 + Lucky Ball: 0<br />")
                }
            ]
        };

        var drawings = OhioRssGameProvider.ParseFeed(feed, luckyForLife);

        Assert.Equal(2, drawings.Count);
        Assert.Equal(new DateTime(2025, 8, 29), drawings[0].DrawDate);
        Assert.Equal(6, drawings[0].Balls.Count);
        Assert.Equal(17, drawings[0].Balls[5].Id);
        Assert.Equal(6, drawings[0].Balls[5].Sequence);
        Assert.Equal(2, drawings[1].Balls[5].Id);
    }

    [Fact]
    public void ParseFeed_OhioPickGames_ParsesMiddayAndEveningDrawings()
    {
        var pick4 = new GameDefinition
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
            IsDailyDraw = true
        };

        var feed = new SyndicationFeed
        {
            Items =
            [
                new SyndicationItem
                {
                    Title = new TextSyndicationContent("Draw Date: Monday, 12/21/2026"),
                    Summary = new TextSyndicationContent("Midday: 3,2,1,6  <br />Evening: 9,8,1,5<br />")
                }
            ]
        };

        var drawings = OhioRssGameProvider.ParseFeed(feed, pick4);

        Assert.Equal(2, drawings.Count);
        Assert.Equal(new DateTime(2026, 12, 21, 19, 29, 0), drawings[0].DrawDate);
        Assert.Equal([9, 8, 1, 5], drawings[0].Balls.Select(b => b.Id).ToArray());
        Assert.Equal(new DateTime(2026, 12, 21, 12, 29, 0), drawings[1].DrawDate);
        Assert.Equal([3, 2, 1, 6], drawings[1].Balls.Select(b => b.Id).ToArray());
    }
}
