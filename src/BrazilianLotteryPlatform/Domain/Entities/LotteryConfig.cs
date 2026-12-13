namespace BrazilianLotteryPlatform.Domain.Entities;

/// <summary>
/// Represents the configuration of a lottery.
/// </summary>
public class LotteryConfig
{
    /// <summary>
    /// The smallest allowed gap epsilon. It keeps log(gapRatio + epsilon) positive in the score,
    /// including for numbers from the latest draw, whose gap ratio is zero.
    /// </summary>
    public const double MinimumGapEpsilon = 1.1;

    /// <summary>
    /// The unique identifier of the lottery configuration.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// The lottery's name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The minimum number of numbers drawn in each game.
    /// </summary>
    public int MinNumbersPerGame { get; init; }

    /// <summary>
    /// The maximum number of numbers drawn in each game.
    /// </summary>
    public int MaxNumbersPerGame { get; init; }

    /// <summary>
    /// The minimum value that can be drawn in the lottery.
    /// </summary>
    public int MinValue { get; init; }

    /// <summary>
    /// The maximum value that can be drawn in the lottery.
    /// </summary>
    public int MaxValue { get; init; }

    /// <summary>
    /// Gets the price of a standard ticket with the minimum number of selected numbers.
    /// </summary>
    public decimal BasePrice { get; init; }

    /// <summary>
    /// Gets or sets the minimum number of bins.
    /// </summary>
    public int MinBins { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of bins.
    /// </summary>
    public int MaxBins { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of even numbers.
    /// </summary>
    public int MaxParity { get; set; }

    /// <summary>
    /// Gets or sets the minimum number of repeated numbers from the previous draw.
    /// </summary>
    public int MinRepetition { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of repeated numbers from the previous draw.
    /// </summary>
    public int MaxRepetition { get; set; }

    /// <summary>
    /// Gets or sets the minimum sum of selected numbers.
    /// </summary>
    public int MinSum { get; set; }

    /// <summary>
    /// Gets or sets the maximum sum of selected numbers.
    /// </summary>
    public int MaxSum { get; set; }

    /// <summary>
    /// Gets or sets the half-life, in draws, of the exponential weights used for the local frequency.
    /// </summary>
    /// <remarks>
    /// Every draw counts, but its weight halves every <see cref="RecentHalfLife"/> draws back in time,
    /// so no fixed window has to be chosen. Zero or less disables the local frequency.
    /// </remarks>
    public int RecentHalfLife { get; set; }

    /// <summary>
    /// Gets or sets the local frequency weight.
    /// </summary>
    public double Lambda { get; set; }

    /// <summary>
    /// Gets or sets the frequency score exponent.
    /// </summary>
    public double Alpha { get; set; }

    /// <summary>
    /// Gets or sets the gap score exponent.
    /// </summary>
    public double Beta { get; set; }

    /// <summary>
    /// Gets or sets the conditional probability exponent.
    /// </summary>
    public double Gamma { get; set; }

    /// <summary>
    /// Gets or sets the minimum gap value used in the logarithmic calculation.
    /// </summary>
    public double GapEpsilon { get; set; }

    /// <summary>
    /// Gets or sets the Markov probability exponent.
    /// </summary>
    public double Delta { get; set; }
}
