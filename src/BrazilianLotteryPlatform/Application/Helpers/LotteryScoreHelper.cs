
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BrazilianLotteryPlatform.Domain.Helpers;

/// <summary>
/// Provides utility methods to calculate statistical scores for lottery numbers
/// based on frequency, gap patterns, conditional probabilities and Markov transitions.
/// </summary>
public static class LotteryScoreHelper
{
    /// <summary>
    /// Calculates a weighted score for each number in the frequency list.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="frequencyList">Frequency and statistical data for lottery numbers.</param>
    /// <returns>A collection of scores sorted from highest to lowest.</returns>
    public static IReadOnlyList<NumberScore> CalculateScores(
        LotteryConfig config,
        IEnumerable<FrequencyData> frequencyList)
    {
        List<FrequencyData> list = frequencyList.ToList();

        if (list.Count == 0)
            return [];

        double lambda = config.Lambda;
        double lambdaComplement = 1 - lambda;
        double alpha = config.Alpha;
        double beta = config.Beta;
        double gamma = config.Gamma;
        double delta = config.Delta;
        double gapEpsilon = config.GapEpsilon;

        List<double> blendedValues = list
            .Select(frequency =>
                lambda * frequency.LocalFrequency +
                lambdaComplement * frequency.GlobalFrequency)
            .ToList();

        double mean = blendedValues.Average();

        double standardDeviation = Math.Sqrt(
            blendedValues.Average(value => Math.Pow(value - mean, 2)));

        double minimumZScore = standardDeviation > 0
            ? blendedValues.Min(value => (value - mean) / standardDeviation)
            : 0;

        double shift = Math.Abs(minimumZScore) + 1;
        double inverseStandardDeviation = standardDeviation > 0
            ? 1.0 / standardDeviation
            : 0;

        return list
            .Select((frequency, index) =>
            {
                double zScore =
                    (blendedValues[index] - mean) * inverseStandardDeviation;

                double shiftedZScore = Math.Max(zScore + shift, 0.001);

                double gapRatio = frequency.AverageGap > 0
                    ? frequency.CurrentGap / frequency.AverageGap
                    : 0;

                double logGap = Math.Pow(
                    Math.Log(gapRatio + gapEpsilon),
                    beta);

                double conditional = Math.Pow(
                    Math.Max(frequency.ConditionalProbability, 0.001),
                    gamma);

                double markov = Math.Pow(
                    Math.Max(frequency.MarkovProbability, 0.001),
                    delta);

                double score = Math.Round(
                    Math.Pow(shiftedZScore, alpha) *
                    logGap *
                    conditional *
                    markov,
                    8,
                    MidpointRounding.AwayFromZero);

                return new NumberScore
                {
                    Number = frequency.Number,
                    Score = score
                };
            })
            .OrderByDescending(number => number.Score)
            .ToList();
    }
}
