
namespace BrazilianLotteryPlatform.Domain.ValueObjects;

/// <summary>
/// Represents the calculated score for a lottery number.
/// </summary>
public sealed record NumberScore
{
    /// <summary>
    /// Gets the lottery number.
    /// </summary>
    public int Number { get; init; }

    /// <summary>
    /// Gets the final calculated score.
    /// </summary>
    public double Score { get; init; }
}
