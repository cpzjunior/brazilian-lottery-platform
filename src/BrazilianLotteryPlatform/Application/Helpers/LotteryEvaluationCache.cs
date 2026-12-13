using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BrazilianLotteryPlatform.Application.Helpers;

/// <summary>
/// Holds, in memory, the frequency statistics of every prefix of a lottery history.
/// </summary>
/// <remarks>
/// Historical simulations score each draw using only the draws before it. Recomputing those
/// statistics from scratch for every draw costs O(n²) per evaluation. Except for the local
/// frequency, none of them depend on the tuned parameters, so they are computed once, incrementally.
/// The local frequency depends on the half-life: it is computed incrementally the first time a
/// half-life is requested and kept for later requests.
/// The values are identical to those of <see cref="LotteryFrequencyHelper.CalculateFrequencies"/>.
/// </remarks>
public sealed class LotteryEvaluationCache
{
    private readonly LotteryHistory[] _ascending;
    private readonly LotteryHistory[] _descending;
    private readonly int _minValue;
    private readonly int _rangeSize;

    private readonly double[][] _globalFrequency;
    private readonly int[][] _currentGap;
    private readonly double[][] _averageGap;
    private readonly double[][] _conditionalProbability;
    private readonly double[][] _markovProbability;
    private readonly Dictionary<int, double[][]> _localFrequencies = [];

    /// <summary>
    /// Initializes a new instance of the LotteryEvaluationCache class.
    /// </summary>
    /// <param name="config">Lottery configuration that defines the number range.</param>
    /// <param name="history">Historical lottery draws, in any order.</param>
    public LotteryEvaluationCache(
        LotteryConfig config,
        IEnumerable<LotteryHistory> history)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(history);

        MinValue = config.MinValue;
        MaxValue = config.MaxValue;

        _minValue = config.MinValue;
        _rangeSize = Math.Max(0, config.MaxValue - config.MinValue + 1);

        _ascending = history
            .OrderBy(draw => draw.Draw)
            .ToArray();

        _descending = _ascending
            .Reverse()
            .ToArray();

        int count = _ascending.Length;

        _globalFrequency = new double[count + 1][];
        _currentGap = new int[count + 1][];
        _averageGap = new double[count + 1][];
        _conditionalProbability = new double[count + 1][];
        _markovProbability = new double[count + 1][];

        Build(config);
    }

    /// <summary>
    /// Gets the number of draws in the cached history.
    /// </summary>
    public int Count => _ascending.Length;

    /// <summary>
    /// Gets the minimum lottery number the cache was built for.
    /// </summary>
    public int MinValue { get; }

    /// <summary>
    /// Gets the maximum lottery number the cache was built for.
    /// </summary>
    public int MaxValue { get; }

    /// <summary>
    /// Gets a draw by its position in chronological order.
    /// </summary>
    /// <param name="index">Zero-based position, the oldest draw being 0.</param>
    /// <returns>The draw at that position.</returns>
    public LotteryHistory GetDraw(int index)
    {
        return _ascending[index];
    }

    /// <summary>
    /// Gets the first <paramref name="count"/> draws, most recent first, without copying them.
    /// </summary>
    /// <param name="count">The number of draws, counted from the oldest.</param>
    /// <returns>The draws, ordered from the most recent to the oldest.</returns>
    public IReadOnlyList<LotteryHistory> GetHistory(int count)
    {
        return new ArraySegment<LotteryHistory>(
            _descending,
            _descending.Length - count,
            count);
    }

    /// <summary>
    /// Gets the frequency statistics computed from the first <paramref name="count"/> draws.
    /// </summary>
    /// <param name="count">The number of draws, counted from the oldest.</param>
    /// <param name="recentHalfLife">The half-life, in draws, of the weights used for the local frequency.</param>
    /// <returns>The statistics for each possible number, in ascending number order.</returns>
    public IReadOnlyList<FrequencyData> GetFrequencies(int count, int recentHalfLife)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, Count);

        double[] localFrequency = GetLocalFrequencies(recentHalfLife)[count];

        List<FrequencyData> result = new(_rangeSize);

        for (int offset = 0; offset < _rangeSize; offset++)
        {
            result.Add(new FrequencyData
            {
                Number = _minValue + offset,
                GlobalFrequency = _globalFrequency[count][offset],
                LocalFrequency = localFrequency[offset],
                CurrentGap = _currentGap[count][offset],
                AverageGap = _averageGap[count][offset],
                ConditionalProbability = _conditionalProbability[count][offset],
                MarkovProbability = _markovProbability[count][offset]
            });
        }

        return result;
    }

    /// <summary>
    /// Gets the recency-weighted frequencies of every prefix for a half-life, computing them on first use.
    /// </summary>
    /// <remarks>
    /// Mirrors <see cref="LotteryFrequencyHelper.CalculateFrequencies"/>, sharing its update step,
    /// so the values are bit-identical.
    /// </remarks>
    private double[][] GetLocalFrequencies(int recentHalfLife)
    {
        int halfLife = Math.Max(0, recentHalfLife);

        if (_localFrequencies.TryGetValue(halfLife, out double[][] cached))
            return cached;

        double[][] frequencies = new double[_ascending.Length + 1][];
        double[] weightedCounts = new double[_rangeSize];
        double decay = LotteryFrequencyHelper.GetDecayFactor(halfLife);
        double weightSum = 0;

        frequencies[0] = new double[_rangeSize];

        for (int count = 1; count <= _ascending.Length; count++)
        {
            double[] values = new double[_rangeSize];

            if (halfLife > 0)
            {
                LotteryFrequencyHelper.AddWeightedDraw(
                    weightedCounts,
                    _ascending[count - 1].Numbers,
                    _minValue,
                    decay,
                    ref weightSum);

                for (int offset = 0; offset < _rangeSize; offset++)
                    values[offset] = weightedCounts[offset] / weightSum;
            }

            frequencies[count] = values;
        }

        _localFrequencies[halfLife] = frequencies;

        return frequencies;
    }

    /// <summary>
    /// Computes the statistics of every prefix incrementally, mirroring
    /// <see cref="LotteryFrequencyHelper.CalculateFrequencies"/>.
    /// </summary>
    private void Build(LotteryConfig config)
    {
        int bins = LotteryFrequencyHelper.EntropyBins;
        double mid = (config.MinValue + config.MaxValue) / 2.0;
        double uniformProbability = _rangeSize > 0 ? 1.0 / _rangeSize : 0;

        int[] counts = new int[_rangeSize];
        int[] lastIndex = Enumerable.Repeat(-1, _rangeSize).ToArray();

        int afterHighToLow = 0;
        int afterHighToHigh = 0;
        int afterLowToHigh = 0;
        int afterLowToLow = 0;

        int[][] transitionRows = new int[bins][];
        int[] transitionTotals = new int[bins];

        for (int count = 0; count <= _ascending.Length; count++)
        {
            if (count > 0)
            {
                HashSet<int> current = _ascending[count - 1].Numbers;

                foreach (int number in current)
                {
                    int offset = number - _minValue;

                    if (offset < 0 || offset >= _rangeSize)
                        continue;

                    counts[offset]++;
                    lastIndex[offset] = count - 1;
                }

                if (count >= 2)
                {
                    HashSet<int> previous = _ascending[count - 2].Numbers;

                    bool previousIsHigh = LotteryFrequencyHelper.IsHighSide(previous, mid);
                    bool currentIsHigh = LotteryFrequencyHelper.IsHighSide(current, mid);

                    if (previousIsHigh)
                    {
                        if (currentIsHigh)
                            afterHighToHigh++;
                        else
                            afterHighToLow++;
                    }
                    else
                    {
                        if (currentIsHigh)
                            afterLowToHigh++;
                        else
                            afterLowToLow++;
                    }

                    int state = LotteryFrequencyHelper.ComputeEntropyState(
                        previous,
                        config.MinValue,
                        config.MaxValue,
                        bins);

                    transitionRows[state] ??= new int[_rangeSize];

                    foreach (int number in current)
                    {
                        // Totals include every drawn number, as in the original helper.
                        transitionTotals[state]++;

                        int offset = number - _minValue;

                        if (offset >= 0 && offset < _rangeSize)
                            transitionRows[state][offset]++;
                    }
                }
            }

            int highTotal = afterHighToLow + afterHighToHigh;
            int lowTotal = afterLowToHigh + afterLowToLow;

            double probabilityAfterHigh = highTotal > 0
                ? (double)afterHighToLow / highTotal
                : 0.5;

            double probabilityAfterLow = lowTotal > 0
                ? (double)afterLowToHigh / lowTotal
                : 0.5;

            HashSet<int> lastNumbers = count > 0
                ? _ascending[count - 1].Numbers
                : [];

            bool lastSideIsHigh = LotteryFrequencyHelper.IsHighSide(lastNumbers, mid);

            int lastState = LotteryFrequencyHelper.ComputeEntropyState(
                lastNumbers,
                config.MinValue,
                config.MaxValue,
                bins);

            int[] lastRow = transitionRows[lastState];

            double[] globalFrequency = new double[_rangeSize];
            int[] currentGap = new int[_rangeSize];
            double[] averageGap = new double[_rangeSize];
            double[] conditional = new double[_rangeSize];
            double[] markov = new double[_rangeSize];

            for (int offset = 0; offset < _rangeSize; offset++)
            {
                int number = _minValue + offset;
                int globalCount = counts[offset];

                globalFrequency[offset] = count > 0
                    ? (double)globalCount / count
                    : 0;

                currentGap[offset] = lastIndex[offset] >= 0
                    ? count - 1 - lastIndex[offset]
                    : count;

                averageGap[offset] = globalCount > 0
                    ? (double)count / globalCount - 1
                    : count;

                bool numberIsHigh = number > mid;

                conditional[offset] = lastSideIsHigh
                    ? numberIsHigh ? 1 - probabilityAfterHigh : probabilityAfterHigh
                    : numberIsHigh ? probabilityAfterLow : 1 - probabilityAfterLow;

                markov[offset] = lastRow is not null
                    ? (double)lastRow[offset] / Math.Max(transitionTotals[lastState], 1)
                    : uniformProbability;
            }

            _globalFrequency[count] = globalFrequency;
            _currentGap[count] = currentGap;
            _averageGap[count] = averageGap;
            _conditionalProbability[count] = conditional;
            _markovProbability[count] = markov;
        }
    }
}
