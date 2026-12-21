using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Core.Services;

/// <summary>
/// Calculates the next scheduled drawing date for weekly-day and daily-draw games.
/// </summary>
public static class DrawScheduleService
{
    /// <summary>
    /// Computes the next draw date relative to <paramref name="now"/>.
    /// </summary>
    public static DateTime CalculateNextDrawDate(GameDefinition game, DateTime? now = null)
    {
        var current = now ?? DateTime.Now;

        if (game.IsDailyDraw)
        {
            var midday = current.Date + new TimeSpan(12, 29, 0);
            var evening = current.Date + new TimeSpan(19, 29, 0);

            if (current <= midday)
                return midday;
            if (current <= evening)
                return evening;

            return midday.AddDays(1);
        }

        if (game.DrawDays.Count == 0)
            return current.Date;

        var candidate = current.Date;
        for (var i = 0; i < 7; i++)
        {
            if (game.DrawDays.Contains(candidate.DayOfWeek))
                return candidate;
            candidate = candidate.AddDays(1);
        }

        return candidate;
    }
}
