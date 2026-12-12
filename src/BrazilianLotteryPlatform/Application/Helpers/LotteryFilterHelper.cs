using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Linq;

namespace BrazilianLotteryPlatform.Domain.Helpers;

/// <summary>
/// Rescales the validation limits of a lottery configuration to any game size.
/// </summary>
/// <remarks>
/// The configured limits (sum, parity, repetition and bins) are interpreted as calibrated for the
/// base game size, which is <see cref="LotteryConfig.MinNumbersPerGame"/>. The number of drawn
/// numbers is also assumed to be the base game size. For other game sizes, each limit keeps the same
/// position relative to the expected value of its statistic, measured in standard deviations.
/// For the base game size the configured limits are returned unchanged.
/// </remarks>
public static class LotteryFilterHelper
{
    /// <summary>
    /// Gets the number of equal-width bins the lottery range is divided into.
    /// </summary>
    /// <remarks>
    /// The count depends only on the lottery, not on the game size, so bin limits keep their meaning
    /// for every game size. It is the range divided by the base game size, but never fewer than the
    /// rounded square root of the range, which avoids a single bin in dense lotteries.
    /// </remarks>
    /// <param name="config">Lottery configuration settings.</param>
    /// <returns>The number of bins.</returns>
    public static int GetBinCount(LotteryConfig config)
    {
        int rangeSize = config.MaxValue - config.MinValue + 1;

        if (rangeSize <= 0)
            return 1;

        int baseSize = Math.Max(1, config.MinNumbersPerGame);

        int byGameSize = rangeSize / baseSize;
        int bySquareRoot = (int)Math.Round(Math.Sqrt(rangeSize));

        return Math.Clamp(Math.Max(byGameSize, bySquareRoot), 1, rangeSize);
    }

    /// <summary>
    /// Gets the bin index of a number.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="binCount">The number of bins.</param>
    /// <param name="number">The lottery number.</param>
    /// <returns>The zero-based bin index.</returns>
    public static int GetBin(LotteryConfig config, int binCount, int number)
    {
        int rangeSize = config.MaxValue - config.MinValue + 1;
        double binSize = (double)rangeSize / binCount;

        return Math.Clamp(
            (int)((number - config.MinValue) / binSize),
            0,
            binCount - 1);
    }

    /// <summary>
    /// Creates the validation limits for a game of the given size.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="gameSize">The number of selections in the game.</param>
    /// <returns>The validation limits for that game size.</returns>
    public static LotteryGameFilter CreateFilter(LotteryConfig config, int gameSize)
    {
        int rangeSize = config.MaxValue - config.MinValue + 1;
        int baseSize = config.MinNumbersPerGame;
        int binCount = GetBinCount(config);

        if (gameSize == baseSize || rangeSize <= 0 || baseSize <= 0)
        {
            return new LotteryGameFilter
            {
                GameSize = gameSize,
                BinCount = binCount,
                MinBins = config.MinBins,
                MaxBins = config.MaxBins,
                MaxParity = config.MaxParity,
                MinRepetition = config.MinRepetition,
                MaxRepetition = config.MaxRepetition,
                MinSum = config.MinSum,
                MaxSum = config.MaxSum
            };
        }

        (int minSum, int maxSum) = ScaleSum(config, rangeSize, baseSize, gameSize);
        (int minRepetition, int maxRepetition) = ScaleRepetition(config, rangeSize, baseSize, gameSize);
        (int minBins, int maxBins) = ScaleBins(config, rangeSize, baseSize, gameSize, binCount);

        return new LotteryGameFilter
        {
            GameSize = gameSize,
            BinCount = binCount,
            MinBins = minBins,
            MaxBins = maxBins,
            MaxParity = ScaleParity(config, rangeSize, baseSize, gameSize),
            MinRepetition = minRepetition,
            MaxRepetition = maxRepetition,
            MinSum = minSum,
            MaxSum = maxSum
        };
    }

    /// <summary>
    /// Rescales the sum limits using the mean and standard deviation of the sum
    /// of numbers drawn without replacement from the range.
    /// </summary>
    private static (int Min, int Max) ScaleSum(
        LotteryConfig config,
        int rangeSize,
        int baseSize,
        int gameSize)
    {
        double meanValue = (config.MinValue + config.MaxValue) / 2.0;
        double valueVariance = ((double)rangeSize * rangeSize - 1) / 12.0;

        double baseMean = baseSize * meanValue;
        double gameMean = gameSize * meanValue;
        double baseDeviation = SumStandardDeviation(valueVariance, rangeSize, baseSize);
        double gameDeviation = SumStandardDeviation(valueVariance, rangeSize, gameSize);

        double scale = baseDeviation > 0 ? gameDeviation / baseDeviation : 0;

        int lowest = SumOfRange(config.MinValue, gameSize);
        int highest = SumOfRange(config.MaxValue - gameSize + 1, gameSize);

        int minimum = (int)Math.Floor(gameMean + (config.MinSum - baseMean) * scale);
        int maximum = (int)Math.Ceiling(gameMean + (config.MaxSum - baseMean) * scale);

        return (
            Math.Clamp(minimum, lowest, highest),
            Math.Clamp(maximum, lowest, highest));
    }

    /// <summary>
    /// Rescales the repetition limits using the hypergeometric distribution of the
    /// overlap between the game and the latest draw.
    /// </summary>
    private static (int Min, int Max) ScaleRepetition(
        LotteryConfig config,
        int rangeSize,
        int baseSize,
        int gameSize)
    {
        int drawSize = baseSize;

        double baseMean = OverlapMean(rangeSize, drawSize, baseSize);
        double gameMean = OverlapMean(rangeSize, drawSize, gameSize);
        double baseDeviation = OverlapStandardDeviation(rangeSize, drawSize, baseSize);
        double gameDeviation = OverlapStandardDeviation(rangeSize, drawSize, gameSize);

        double scale = baseDeviation > 0 ? gameDeviation / baseDeviation : 0;

        int lowest = Math.Max(0, gameSize + drawSize - rangeSize);
        int highest = Math.Min(gameSize, drawSize);

        int minimum = (int)Math.Floor(gameMean + (config.MinRepetition - baseMean) * scale + 1e-9);
        int maximum = (int)Math.Ceiling(gameMean + (config.MaxRepetition - baseMean) * scale - 1e-9);

        return (
            Math.Clamp(minimum, lowest, highest),
            Math.Clamp(maximum, lowest, highest));
    }

    /// <summary>
    /// Rescales the parity limit, which bounds both the even and the odd count,
    /// keeping its distance from half of the game in standard deviations.
    /// </summary>
    private static int ScaleParity(
        LotteryConfig config,
        int rangeSize,
        int baseSize,
        int gameSize)
    {
        double baseSpread = (double)baseSize * (rangeSize - baseSize);
        double gameSpread = (double)gameSize * (rangeSize - gameSize);

        double scale = baseSpread > 0 ? Math.Sqrt(gameSpread / baseSpread) : 0;

        double deviation = (config.MaxParity - baseSize / 2.0) * scale;
        int limit = (int)Math.Ceiling(gameSize / 2.0 + deviation - 1e-9);

        return Math.Clamp(limit, (gameSize + 1) / 2, gameSize);
    }

    /// <summary>
    /// Rescales the bin limits by the change in the expected number of covered bins.
    /// </summary>
    private static (int Min, int Max) ScaleBins(
        LotteryConfig config,
        int rangeSize,
        int baseSize,
        int gameSize,
        int binCount)
    {
        int[] binSizes = new int[binCount];

        for (int number = config.MinValue; number <= config.MaxValue; number++)
            binSizes[GetBin(config, binCount, number)]++;

        double shift =
            ExpectedCoveredBins(binSizes, rangeSize, gameSize) -
            ExpectedCoveredBins(binSizes, rangeSize, baseSize);

        int highest = Math.Min(gameSize, binCount);
        int lowest = Math.Min(highest, (int)Math.Ceiling((double)gameSize / binSizes.Max()));

        int minimum = (int)Math.Floor(config.MinBins + shift + 1e-9);
        int maximum = (int)Math.Ceiling(config.MaxBins + shift - 1e-9);

        return (
            Math.Clamp(minimum, Math.Max(1, lowest), highest),
            Math.Clamp(maximum, Math.Max(1, lowest), highest));
    }

    private static double SumStandardDeviation(double valueVariance, int rangeSize, int size)
    {
        if (rangeSize <= 1)
            return 0;

        double variance = size * valueVariance * (rangeSize - size) / (rangeSize - 1);
        return variance > 0 ? Math.Sqrt(variance) : 0;
    }

    private static double OverlapMean(int rangeSize, int drawSize, int gameSize)
    {
        return (double)gameSize * drawSize / rangeSize;
    }

    private static double OverlapStandardDeviation(int rangeSize, int drawSize, int gameSize)
    {
        if (rangeSize <= 1)
            return 0;

        double p = (double)drawSize / rangeSize;
        double variance = gameSize * p * (1 - p) * (rangeSize - gameSize) / (rangeSize - 1);

        return variance > 0 ? Math.Sqrt(variance) : 0;
    }

    private static double ExpectedCoveredBins(int[] binSizes, int rangeSize, int gameSize)
    {
        double expected = 0;

        foreach (int binSize in binSizes)
        {
            // Probability that none of the selections falls in this bin.
            double empty = 1;

            for (int index = 0; index < gameSize; index++)
            {
                double remaining = rangeSize - binSize - index;

                if (remaining <= 0)
                {
                    empty = 0;
                    break;
                }

                empty *= remaining / (rangeSize - index);
            }

            expected += 1 - empty;
        }

        return expected;
    }

    private static int SumOfRange(int start, int count)
    {
        return count <= 0 ? 0 : count * start + count * (count - 1) / 2;
    }
}
