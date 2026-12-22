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
            var isSortedLotto = !game.IsDailyDraw;
            var minForPos = isSortedLotto ? Math.Max(game.MinBallValue, pos) : game.MinBallValue;
            var maxForPos = isSortedLotto
                ? game.MaxBallValue - (game.BallCount - pos)
                : game.MaxBallValue;

            for (var ballNbr = minForPos; ballNbr <= maxForPos; ballNbr++)
            {
                result[pos - 1].Add(
                    CalcBallPositionStats(ballNbr, pos, drawings, nextDrawDate, game));
            }
        }

        if (game.HasSpecialBall)
        {
            var specialPos = game.BallCount + 1;
            for (var ballNbr = 1; ballNbr <= game.MaxSpecialBallValue; ballNbr++)
            {
                result[specialPos - 1].Add(
                    CalcBallPositionStats(ballNbr, specialPos, drawings, nextDrawDate, game));
            }
        }

        return result;
    }

    private static BallStat CalcBallPositionStats(
        int ballNbr,
        int position,
        IReadOnlyList<Drawing> allDrawings,
        DateTime nextPickDate,
        GameDefinition game)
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
        var positionalHitPct = (matchingDrawings.Count / (double)totalDrawings) * 100.0;

        double effectiveHitPct;
        if (!game.IsDailyDraw && position <= game.BallCount)
        {
            var overallHits = allDrawings.Count(d =>
                d.Balls.Any(b => b.Sequence <= game.BallCount && b.Id == ballNbr));
            var overallHitPct = (overallHits / (double)totalDrawings) * 100.0;
            effectiveHitPct = (positionalHitPct * 0.7) + (overallHitPct * 0.3);
        }
        else
        {
            effectiveHitPct = positionalHitPct;
        }

        var frequencyScore = effectiveHitPct * 5.0;

        var elapsedSinceLastHit = game.IsDailyDraw
            ? Math.Max(0.0, (nextPickDate - lastHit).TotalHours)
            : Math.Max(0.0, (nextPickDate - lastHit).TotalDays);

        var overdueMultiplier = game.IsDailyDraw ? 0.15 : 0.5;
        var overdueScore = Math.Min(90.0, elapsedSinceLastHit * overdueMultiplier);
        var score = Math.Round(frequencyScore + overdueScore, 2);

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
