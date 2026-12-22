using RWD.NumPicker.Core.Models;

namespace RWD.NumPicker.Core.Services;

/// <summary>
/// Generates suggested number picks from positional ball statistics using multiple strategies.
/// </summary>
public static class PickGeneratorService
{
    /// <summary>
    /// Generates deduplicated pick suggestions for the specified game and positional stats.
    /// </summary>
    public static IReadOnlyList<PickSuggestion> GeneratePicks(
        GameDefinition game,
        IReadOnlyList<IReadOnlyList<BallStat>> ballStatsByPosition)
    {
        if (ballStatsByPosition.Count == 0)
            return [];

        var mainCount = game.HasSpecialBall ? ballStatsByPosition.Count - 1 : ballStatsByPosition.Count;
        if (mainCount <= 0)
            return [];

        var mainStats = ballStatsByPosition.Take(mainCount).ToArray();
        var seen = new List<IReadOnlyList<DrawnBall>>();
        var picks = new List<PickSuggestion>();

        DrawnBall? bestSpecialBall = null;
        if (game.HasSpecialBall)
        {
            var specialList = ballStatsByPosition[^1];
            var candidate = SelectBestCandidate(specialList);
            if (candidate is not null)
                bestSpecialBall = new DrawnBall(candidate.Id, candidate.Position);
        }

        void TryAdd(string strategyName, List<DrawnBall> mainBalls)
        {
            if (mainBalls.Count != mainCount)
                return;

            if (game.HasSpecialBall)
            {
                if (bestSpecialBall is null)
                    return;
                mainBalls.Add(bestSpecialBall);
            }

            if (IsDuplicate(seen, mainBalls))
                return;

            seen.Add(mainBalls);
            picks.Add(new PickSuggestion(strategyName, mainBalls));
        }

        TryAdd("Zone", BuildZonePick(mainStats, game.MaxBallValue));

        if (!game.IsDailyDraw)
        {
            TryAdd("Ascending", BuildAscendingPick(mainStats));
            TryAdd("Descending", BuildDescendingPick(mainStats, game.MaxBallValue));
        }

        TryAdd("Best Ball", BuildBestBallPick(mainStats, allowRepeats: game.IsDailyDraw));

        return picks;
    }

    private static List<DrawnBall> BuildZonePick(IReadOnlyList<BallStat>[] mainStats, int maxBallValue)
    {
        var picks = new List<DrawnBall>();
        var rangeSize = Math.Max(1, maxBallValue / mainStats.Length);
        var minId = 0;
        var maxId = rangeSize;

        foreach (var statList in mainStats)
        {
            var pool = statList.Where(b => b.Score < StatsService.UnseenBallScore && b.Id >= minId && b.Id <= maxId).ToList();
            if (pool.Count == 0)
                pool = statList.Where(b => b.Score < StatsService.UnseenBallScore).ToList();

            var chosen = SelectBestCandidate(pool) ?? statList.FirstOrDefault();
            if (chosen is null)
                return [];

            picks.Add(new DrawnBall(chosen.Id, chosen.Position));
            minId = maxId + 1;
            maxId = minId + rangeSize;
        }

        return picks;
    }

    private static List<DrawnBall> BuildAscendingPick(IReadOnlyList<BallStat>[] mainStats)
    {
        var picks = new List<DrawnBall>();
        var minBallId = 0;

        foreach (var statList in mainStats)
        {
            var pool = statList.Where(b => b.Score < StatsService.UnseenBallScore && b.Id > minBallId).ToList();
            var chosen = SelectBestCandidate(pool) ?? statList.Where(b => b.Id > minBallId).FirstOrDefault();
            if (chosen is null)
                return [];

            minBallId = chosen.Id;
            picks.Add(new DrawnBall(chosen.Id, chosen.Position));
        }

        return picks;
    }

    private static List<DrawnBall> BuildDescendingPick(IReadOnlyList<BallStat>[] mainStats, int maxBallValue)
    {
        var picks = new List<DrawnBall>();
        var maxId = maxBallValue + 1;

        for (var i = mainStats.Length - 1; i >= 0; i--)
        {
            var pool = mainStats[i].Where(b => b.Score < StatsService.UnseenBallScore && b.Id < maxId).ToList();
            var chosen = SelectBestCandidate(pool) ?? mainStats[i].Where(b => b.Id < maxId).LastOrDefault();
            if (chosen is null)
                return [];

            maxId = chosen.Id;
            picks.Add(new DrawnBall(chosen.Id, chosen.Position));
        }

        picks.Reverse();
        return picks;
    }

    private static List<DrawnBall> BuildBestBallPick(IReadOnlyList<BallStat>[] mainStats, bool allowRepeats)
    {
        var picks = new List<DrawnBall>();
        var usedIds = new HashSet<int>();

        foreach (var statList in mainStats)
        {
            var pool = statList
                .Where(b => b.Score < StatsService.UnseenBallScore && (allowRepeats || !usedIds.Contains(b.Id)))
                .ToList();

            var chosen = SelectBestCandidate(pool)
                ?? statList.FirstOrDefault(b => allowRepeats || !usedIds.Contains(b.Id));

            if (chosen is null)
                return [];

            usedIds.Add(chosen.Id);
            picks.Add(new DrawnBall(chosen.Id, chosen.Position));
        }

        return picks;
    }

    private static BallStat? SelectBestCandidate(IReadOnlyList<BallStat> candidates)
    {
        if (candidates.Count == 0)
            return null;

        var seen = candidates.Where(b => b.Score < StatsService.UnseenBallScore).ToList();
        var pool = seen.Count > 0 ? seen : candidates.ToList();
        return pool
            .OrderByDescending(b => b.Score)
            .ThenByDescending(b => b.HitCount)
            .ThenBy(b => b.LastHit)
            .First();
    }

    private static bool IsDuplicate(List<IReadOnlyList<DrawnBall>> existing, IReadOnlyList<DrawnBall> candidate)
    {
        foreach (var pick in existing)
        {
            if (pick.Count == candidate.Count &&
                candidate.All(ball => pick.Any(b => b.Id == ball.Id && b.Sequence == ball.Sequence)))
            {
                return true;
            }
        }
        return false;
    }
}
