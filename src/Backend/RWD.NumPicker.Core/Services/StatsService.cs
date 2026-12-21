using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Core.Services;

/// <summary>
/// Computes positional frequency and overdue scores for each ball in a game.
/// </summary>
public static class StatsService
{
    public const double UnseenBallScore = 99999D;

    /// <summary>
    /// Builds positional ball statistics across all historical drawings.
    /// </summary>
    public static IReadOnlyList<IReadOnlyList<BallStat>> BuildStats(
        GameDefinition game,
        IReadOnlyList<Drawing> drawings,
        DateTime nextDrawDate)
    {
        var totalPositions = game.HasSpecialBall ? game.BallCount + 1 : game.BallCount;
        var result = new List<BallStat>[totalPositions];
        for (var i = 0; i < totalPositions; i++)
            result[i] = [];

        for (var pos = 1; pos <= game.BallCount; pos++)
        {
            var minForPos = game.HasSpecialBall ? Math.Max(game.MinBallValue, pos) : game.MinBallValue;
            var maxForPos = game.HasSpecialBall
                ? game.MaxBallValue - (game.BallCount - pos)
                : game.MaxBallValue;

            for (var ballNbr = minForPos; ballNbr <= maxForPos; ballNbr++)
            {
                result[pos - 1].Add(
                    CalcBallPositionStats(ballNbr, pos, drawings, nextDrawDate, game.IsDailyDraw));
            }
        }

        if (game.HasSpecialBall)
        {
            var specialPos = game.BallCount + 1;
            for (var ballNbr = 1; ballNbr <= game.MaxSpecialBallValue; ballNbr++)
            {
                result[specialPos - 1].Add(
                    CalcBallPositionStats(ballNbr, specialPos, drawings, nextDrawDate, game.IsDailyDraw));
            }
        }

        return result;
    }

    private static BallStat CalcBallPositionStats(
        int ballNbr,
        int position,
        IReadOnlyList<Drawing> allDrawings,
        DateTime nextPickDate,
        bool isDailyDraw)
    {
        var matchingDrawings = allDrawings
            .Where(d => d.Balls.Any(b => b.Sequence == position && b.Id == ballNbr))
            .ToList();

        if (matchingDrawings.Count == 0 || allDrawings.Count == 0)
        {
            return new BallStat
            {
                Id = ballNbr,
                Position = position,
                Score = UnseenBallScore,
                HitCount = 0
            };
        }

        var lastHit = matchingDrawings.Max(d => d.DrawDate);
        var totalDrawings = allDrawings.Count;
        var dueInDrawingsCount = Math.Max(1, totalDrawings / matchingDrawings.Count);

        double score = Convert.ToInt32(matchingDrawings.Count / Convert.ToDouble(totalDrawings) * 100);

        var dueDraw = lastHit;
        if (isDailyDraw)
        {
            for (var i = 1; i < dueInDrawingsCount; i++)
                dueDraw = dueDraw.Hour >= 19 ? dueDraw.AddHours(17) : dueDraw.AddHours(7);

            score += Convert.ToInt32((nextPickDate - dueDraw).TotalHours);
        }
        else
        {
            for (var i = 1; i < dueInDrawingsCount; i++)
                dueDraw = dueDraw.DayOfWeek == DayOfWeek.Friday ? dueDraw.AddDays(4) : dueDraw.AddDays(3);

            score += Convert.ToInt32((nextPickDate - dueDraw).TotalDays);
        }

        return new BallStat
        {
            Id = ballNbr,
            Position = position,
            LastHit = lastHit,
            HitCount = matchingDrawings.Count,
            Score = score
        };
    }
}
