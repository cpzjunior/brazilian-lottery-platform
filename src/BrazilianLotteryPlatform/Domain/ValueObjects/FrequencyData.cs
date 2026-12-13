namespace BrazilianLotteryPlatform.Domain.ValueObjects;

/// <summary>
/// Represents the frequency statistics calculated for a lottery number.
/// </summary>
public sealed record FrequencyData
{
    /// <summary>
    /// Gets the lottery number.
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// Gets the normalized frequency across the complete history.
    /// </summary>
    public double GlobalFrequency { get; init; }

    /// <summary>
    /// Gets the frequency weighted by recency, with weights that halve every
    /// <see cref="Entities.LotteryConfig.RecentHalfLife"/> draws back in time.
    /// </summary>
    public double LocalFrequency { get; init; }

    /// <summary>
    /// Gets the number of draws since the last occurrence.
    /// </summary>
    public int CurrentGap { get; init; }

    /// <summary>
    /// Gets the average expected interval between occurrences.
    /// </summary>
    public double AverageGap { get; init; }

    /// <summary>
    /// Gets the conditional probability based on the high or low distribution of the previous draw.
    /// </summary>
    public double ConditionalProbability { get; init; }

    /// <summary>
    /// Gets the Markov transition probability based on the entropy state of the previous draw.
    /// </summary>
    public double MarkovProbability { get; init; }
}
