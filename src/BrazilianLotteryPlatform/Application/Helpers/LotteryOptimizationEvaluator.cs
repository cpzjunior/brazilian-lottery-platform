using BrazilianLotteryPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace BrazilianLotteryPlatform.Application.Helpers;

/// <summary>
/// Evaluates lottery configurations during an optimization run, reusing one in-memory
/// evaluation cache and remembering the score of every configuration already evaluated.
/// </summary>
/// <remarks>
/// Intended to live for a single optimization run on a fixed history. It is not thread-safe.
/// </remarks>
public sealed class LotteryOptimizationEvaluator
{
    private readonly LotteryEvaluationCache _cache;
    private readonly int _gamesPerDraw;
    private readonly int _randomSeed;
    private readonly Dictionary<string, double> _scores = [];

    /// <summary>
    /// Initializes a new instance of the LotteryOptimizationEvaluator class.
    /// </summary>
    /// <param name="config">Lottery configuration that defines the number range.</param>
    /// <param name="history">The historical lottery draws.</param>
    /// <param name="gamesPerDraw">The number of games generated for each evaluated draw.</param>
    /// <param name="randomSeed">The random seed used during simulations.</param>
    public LotteryOptimizationEvaluator(
        LotteryConfig config,
        IEnumerable<LotteryHistory> history,
        int gamesPerDraw,
        int randomSeed)
    {
        _cache = new LotteryEvaluationCache(config, history);
        _gamesPerDraw = gamesPerDraw;
        _randomSeed = randomSeed;
    }

    /// <summary>
    /// Gets how many evaluations were answered from memory.
    /// </summary>
    public int CacheHits { get; private set; }

    /// <summary>
    /// Gets how many evaluations ran a historical simulation.
    /// </summary>
    public int Evaluations { get; private set; }

    /// <summary>
    /// Evaluates a configuration, returning the remembered score when it was already evaluated.
    /// </summary>
    /// <param name="config">The lottery configuration to evaluate.</param>
    /// <returns>The average number of hits per generated game.</returns>
    public double Evaluate(LotteryConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        string key = CreateKey(config);

        if (_scores.TryGetValue(key, out double score))
        {
            CacheHits++;
            return score;
        }

        score = LotteryOptimizationHelper.Evaluate(
            config,
            _cache,
            _gamesPerDraw,
            _randomSeed);

        _scores[key] = score;
        Evaluations++;

        return score;
    }

    /// <summary>
    /// Creates a key from every configuration value that affects the evaluation.
    /// </summary>
    private static string CreateKey(LotteryConfig config)
    {
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{config.MinNumbersPerGame}|{config.MinValue}|{config.MaxValue}|" +
            $"{config.MinBins}|{config.MaxBins}|{config.MaxParity}|" +
            $"{config.MinRepetition}|{config.MaxRepetition}|{config.MinSum}|{config.MaxSum}|" +
            $"{config.RecentWindowSize}|{config.Lambda:R}|{config.Alpha:R}|{config.Beta:R}|" +
            $"{config.Gamma:R}|{config.GapEpsilon:R}|{config.Delta:R}");
    }
}
