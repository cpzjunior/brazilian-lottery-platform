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

        return Evaluate(
            config,
            new LotteryEvaluationCache(config, history),
            gamesPerDraw,
            randomSeed);
    }

    /// <summary>
    /// Evaluates a lottery configuration using a precomputed evaluation cache.
    /// </summary>
    /// <remarks>
    /// Build the cache once and reuse it for every configuration evaluated on the same history.
    /// The result is identical to evaluating with the history itself.
    /// </remarks>
    /// <param name="config">The lottery configuration to evaluate.</param>
    /// <param name="cache">The evaluation cache built from the historical draws.</param>
    /// <param name="gamesPerDraw">The number of games generated for each evaluated draw.</param>
    /// <param name="randomSeed">The random seed used during simulations.</param>
    /// <returns>The average number of hits per generated game.</returns>
    public static double Evaluate(
        LotteryConfig config,
        LotteryEvaluationCache cache,
        int gamesPerDraw,
        int randomSeed)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(cache);

        if (cache.Count < 2 || gamesPerDraw <= 0)
            return 0;

        if (cache.MinValue != config.MinValue ||
            cache.MaxValue != config.MaxValue)
        {
            throw new ArgumentException(
                "The evaluation cache was built for a different number range.",
                nameof(cache));
        }

        long totalHits = 0;
        int totalGames = 0;

        for (int index = 1; index < cache.Count; index++)
        {
            LotteryHistory targetDraw = cache.GetDraw(index);

            IReadOnlyList<FrequencyData> frequencies =
                cache.GetFrequencies(
                    index,
                    config.RecentWindowSize);

            IReadOnlyList<NumberScore> scores =
                LotteryScoreHelper.CalculateScores(
                    config,
                    frequencies);

            Random random = new(
                CreateDrawSeed(randomSeed, targetDraw.Draw));

            IReadOnlyList<HashSet<int>> games =
                LotteryNumberHelper.GenerateFromOrderedHistory(
                    config,
                    cache.GetHistory(index),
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

    /// <summary>
    /// Creates the random seed used to generate the games of a simulated draw.
    /// </summary>
    /// <remarks>
    /// Deterministic across processes, unlike <see cref="HashCode.Combine{T1, T2}(T1, T2)"/>,
    /// whose result changes every time the application starts. The same request seed
    /// therefore always reproduces the same simulation.
    /// </remarks>
    /// <param name="randomSeed">The random seed of the simulation.</param>
    /// <param name="draw">The number of the simulated draw.</param>
    /// <returns>The seed for that draw.</returns>
    public static int CreateDrawSeed(int randomSeed, int draw)
    {
        // SplitMix64 finalizer: spreads both values over all bits.
        ulong value = ((ulong)(uint)randomSeed << 32) | (uint)draw;

        value ^= value >> 33;
        value *= 0xFF51AFD7ED558CCDUL;
        value ^= value >> 33;
        value *= 0xC4CEB9FE1A85EC53UL;
        value ^= value >> 33;

        return unchecked((int)value);
    }
}
