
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
            {
                double local = double.IsFinite(frequency.LocalFrequency)
                    ? frequency.LocalFrequency
                    : 0;
                double global = double.IsFinite(frequency.GlobalFrequency)
                    ? frequency.GlobalFrequency
                    : 0;

                double value = lambda * local + lambdaComplement * global;
                return double.IsFinite(value) ? value : 0;
            })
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

                double gapRatio = frequency.AverageGap > 0 &&
                                  double.IsFinite(frequency.AverageGap) &&
                                  double.IsFinite(frequency.CurrentGap)
                    ? frequency.CurrentGap / frequency.AverageGap
                    : 0;

                double gapArgument = gapRatio + gapEpsilon;
                double logGap = gapArgument > 0 &&
                                double.IsFinite(gapArgument)
                    ? Math.Pow(Math.Log(gapArgument), beta)
                    : 0;

                if (!double.IsFinite(logGap))
                    logGap = 0;

                double conditionalProbability = double.IsFinite(frequency.ConditionalProbability)
                    ? Math.Max(frequency.ConditionalProbability, 0.001)
                    : 0.001;

                double markovProbability = double.IsFinite(frequency.MarkovProbability)
                    ? Math.Max(frequency.MarkovProbability, 0.001)
                    : 0.001;

                double conditional = Math.Pow(conditionalProbability, gamma);
                double markov = Math.Pow(markovProbability, delta);

                double rawScore = Math.Pow(shiftedZScore, alpha) *
                                  logGap *
                                  conditional *
                                  markov;

                double score = double.IsFinite(rawScore)
                    ? Math.Round(rawScore, 8, MidpointRounding.AwayFromZero)
                    : 0;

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
