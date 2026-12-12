using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BrazilianLotteryPlatform.Domain.Helpers;

/// <summary>
/// Provides methods to calculate frequency and statistical data
/// used to score lottery numbers.
/// </summary>
public static class LotteryFrequencyHelper
{
    internal const int EntropyBins = 3;

    /// <summary>
    /// Calculates frequency metrics and statistical indicators for each possible number.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="history">Historical lottery draw data.</param>
    /// <param name="lastContest">Optional filter to limit analysis up to a specific contest.</param>
    /// <returns>A collection containing the calculated metrics for each possible number.</returns>
    public static IReadOnlyList<FrequencyData> CalculateFrequencies(
        LotteryConfig config,
        IEnumerable<LotteryHistory> history,
        int? lastContest = null)
    {
        List<LotteryHistory> completeHistory = history
            .Where(draw => !lastContest.HasValue || draw.Draw <= lastContest.Value)
            .OrderByDescending(draw => draw.Draw)
            .ToList();

        int totalDraws = completeHistory.Count;
        int rangeSize = config.MaxValue - config.MinValue + 1;

        if (rangeSize <= 0)
            return [];

        List<LotteryHistory> recentHistory = completeHistory
            .Take(config.RecentWindowSize)
            .ToList();

        Dictionary<int, int> globalCounts = [];
        Dictionary<int, int> firstAppearance = [];

        for (int index = 0; index < completeHistory.Count; index++)
        {
            foreach (int number in completeHistory[index].Numbers)
            {
                globalCounts[number] = globalCounts.GetValueOrDefault(number) + 1;
                firstAppearance.TryAdd(number, index);
            }
        }

        Dictionary<int, int> localCounts = [];

        foreach (LotteryHistory draw in recentHistory)
        {
            foreach (int number in draw.Numbers)
                localCounts[number] = localCounts.GetValueOrDefault(number) + 1;
        }

        double mid = (config.MinValue + config.MaxValue) / 2.0;

        HashSet<int> lastNumbers = completeHistory
            .FirstOrDefault()?.Numbers ?? [];

        bool lastSideIsHigh = IsHighSide(lastNumbers, mid);

        int afterHighToLow = 0;
        int afterHighToHigh = 0;
        int afterLowToHigh = 0;
        int afterLowToLow = 0;

        Dictionary<int, Dictionary<int, int>> transitions = [];

        for (int index = 1; index < completeHistory.Count; index++)
        {
            HashSet<int> previousNumbers = completeHistory[index].Numbers;
            HashSet<int> currentNumbers = completeHistory[index - 1].Numbers;

            bool previousIsHigh = IsHighSide(previousNumbers, mid);
            bool currentIsHigh = IsHighSide(currentNumbers, mid);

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

            int previousEntropyState = ComputeEntropyState(
                previousNumbers,
                config.MinValue,
                config.MaxValue,
                EntropyBins);

            if (!transitions.TryGetValue(previousEntropyState, out Dictionary<int, int> transitionRow))
            {
                transitionRow = [];
                transitions[previousEntropyState] = transitionRow;
            }

            foreach (int number in currentNumbers)
            {
                transitionRow[number] = transitionRow.GetValueOrDefault(number) + 1;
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

        Dictionary<int, int> transitionTotals = transitions.ToDictionary(
            entry => entry.Key,
            entry => entry.Value.Values.Sum());

        int lastEntropyState = ComputeEntropyState(
            lastNumbers,
            config.MinValue,
            config.MaxValue,
            EntropyBins);

        double uniformProbability = 1.0 / rangeSize;

        List<FrequencyData> result = [];

        for (int number = config.MinValue; number <= config.MaxValue; number++)
        {
            int globalCount = globalCounts.GetValueOrDefault(number);
            int localCount = localCounts.GetValueOrDefault(number);

            double globalFrequency = totalDraws > 0
                ? (double)globalCount / totalDraws
                : 0;

            double localFrequency = recentHistory.Count > 0
                ? (double)localCount / recentHistory.Count
                : 0;

            int currentGap = firstAppearance.GetValueOrDefault(number, totalDraws);

            double averageGap = globalCount > 0
                ? (double)totalDraws / globalCount - 1
                : totalDraws;

            bool numberIsHigh = number > mid;

            double conditionalProbability = lastSideIsHigh
                ? numberIsHigh ? 1 - probabilityAfterHigh : probabilityAfterHigh
                : numberIsHigh ? probabilityAfterLow : 1 - probabilityAfterLow;

            double markovProbability = transitions.TryGetValue(
                lastEntropyState,
                out Dictionary<int, int> transitionRow)
                ? (double)transitionRow.GetValueOrDefault(number) /
                  Math.Max(transitionTotals.GetValueOrDefault(lastEntropyState), 1)
                : uniformProbability;

            result.Add(new FrequencyData
            {
                Number = number,
                GlobalFrequency = globalFrequency,
                LocalFrequency = localFrequency,
                CurrentGap = currentGap,
                AverageGap = averageGap,
                ConditionalProbability = conditionalProbability,
                MarkovProbability = markovProbability
            });
        }

        return result;
    }

    /// <summary>
    /// Determines whether a draw contains more numbers above the midpoint than below it.
    /// </summary>
    /// <param name="numbers">The numbers in the draw.</param>
    /// <param name="midpoint">The midpoint of the lottery number range.</param>
    /// <returns>True when the draw has a high-side predominance.</returns>
    internal static bool IsHighSide(IEnumerable<int> numbers, double midpoint)
    {
        int highCount = numbers.Count(number => number > midpoint);
        int lowCount = numbers.Count(number => number <= midpoint);

        return highCount > lowCount;
    }

    /// <summary>
    /// Computes the entropy state of a draw based on the distribution of its numbers across the lottery range.
    /// </summary>
    /// <param name="numbers">The numbers in the draw.</param>
    /// <param name="minValue">The minimum possible lottery number.</param>
    /// <param name="maxValue">The maximum possible lottery number.</param>
    /// <param name="bins">The number of equal-width entropy bins.</param>
    /// <returns>The entropy state: 0 for low, 1 for medium, or 2 for high entropy.</returns>
    internal static int ComputeEntropyState(
        IEnumerable<int> numbers,
        int minValue,
        int maxValue,
        int bins)
    {
        double binSize = (maxValue - minValue + 1.0) / bins;
        int[] counts = new int[bins];

        foreach (int number in numbers)
        {
            int bin = (int)((number - minValue) / binSize);
            bin = Math.Clamp(bin, 0, bins - 1);

            counts[bin]++;
        }

        int total = counts.Sum();

        if (total == 0)
            return 0;

        double entropy = -counts
            .Where(count => count > 0)
            .Sum(count =>
            {
                double probability = (double)count / total;
                return probability * Math.Log2(probability);
            });

        double maxEntropy = Math.Log2(bins);
        double ratio = maxEntropy > 0 ? entropy / maxEntropy : 0;

        if (ratio < 0.33)
            return 0;

        if (ratio < 0.66)
            return 1;

        return 2;
    }
}
