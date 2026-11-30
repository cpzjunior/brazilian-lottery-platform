using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BrazilianLotteryPlatform.Application.Helpers;

/// <summary>
/// Provides methods for evaluating lottery configurations using historical simulations.
/// </summary>
public static class LotteryOptimizationHelper
{
    /// <summary>
    /// Evaluates a lottery configuration using historical draws.
    /// </summary>
    /// <param name="config">The lottery configuration to evaluate.</param>
    /// <param name="history">The historical lottery draws.</param>
    /// <param name="gamesPerDraw">The number of games generated for each evaluated draw.</param>
    /// <param name="randomSeed">The random seed used during simulations.</param>
    /// <returns>The average number of hits per generated game.</returns>
    public static double Evaluate(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        int gamesPerDraw,
        int randomSeed)
    {
        if (history.Count < 2 || gamesPerDraw <= 0)
            return 0;

        List<LotteryHistory> orderedHistory = history
            .OrderBy(draw => draw.Draw)
            .ToList();

        long totalHits = 0;
        int totalGames = 0;

        for (int index = 1; index < orderedHistory.Count; index++)
        {
            List<LotteryHistory> trainingHistory = orderedHistory
                .Take(index)
                .ToList();

            LotteryHistory targetDraw = orderedHistory[index];

            IReadOnlyList<FrequencyData> frequencies =
                LotteryFrequencyHelper.CalculateFrequencies(
                    config,
                    trainingHistory);

            IReadOnlyList<NumberScore> scores =
                LotteryScoreHelper.CalculateScores(
                    config,
                    frequencies);

            Random random = new(
                HashCode.Combine(randomSeed, targetDraw.Draw));

            IReadOnlyList<HashSet<int>> games =
                LotteryNumberHelper.GenerateLotteryNumbers(
                    config,
                    trainingHistory,
                    scores,
                    gamesPerDraw,
                    config.MinNumbersPerGame,
                    random);

            foreach (HashSet<int> game in games)
            {
                totalHits += game.Count(targetDraw.Numbers.Contains);
                totalGames++;
            }
        }

        return totalGames == 0
            ? 0
            : (double)totalHits / totalGames;
    }
}
