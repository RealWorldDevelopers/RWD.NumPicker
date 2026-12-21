using RWD.NumPicker.Core.Models;
using RWD.NumPicker.Core.Services;

namespace RWD.NumPicker.Tests;

public sealed class DrawScheduleServiceTests
{
    [Fact]
    public void CalculateNextDrawDate_WeeklyGame_ReturnsNextScheduledDay()
    {
        var game = new GameDefinition
        {
            Id = "test-mega",
            Slug = "mega-millions",
            Name = "Mega Millions",
            Category = GameCategory.Common,
            MaxBallValue = 70,
            BallCount = 5,
            DrawDays = [DayOfWeek.Tuesday, DayOfWeek.Friday]
        };

        // Wednesday 2026-12-23 -> next draw should be Friday 2026-12-25
        var now = new DateTime(2026, 12, 23, 10, 0, 0);
        var next = DrawScheduleService.CalculateNextDrawDate(game, now);

        Assert.Equal(new DateTime(2026, 12, 25), next.Date);
    }

    [Fact]
    public void CalculateNextDrawDate_DailyGame_SwitchesMiddayToEveningToNextDay()
    {
        var game = new GameDefinition
        {
            Id = "test-pick3",
            Slug = "pick-3",
            Name = "Pick 3",
            Category = GameCategory.State,
            MinBallValue = 0,
            MaxBallValue = 9,
            BallCount = 3,
            IsDailyDraw = true
        };

        var morning = new DateTime(2026, 12, 21, 9, 0, 0);
        Assert.Equal(new DateTime(2026, 12, 21, 12, 29, 0), DrawScheduleService.CalculateNextDrawDate(game, morning));

        var afternoon = new DateTime(2026, 12, 21, 15, 0, 0);
        Assert.Equal(new DateTime(2026, 12, 21, 19, 29, 0), DrawScheduleService.CalculateNextDrawDate(game, afternoon));

        var lateNight = new DateTime(2026, 12, 21, 21, 0, 0);
        Assert.Equal(new DateTime(2026, 12, 22, 12, 29, 0), DrawScheduleService.CalculateNextDrawDate(game, lateNight));
    }
}
