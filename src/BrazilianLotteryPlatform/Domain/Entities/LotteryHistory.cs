
using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Domain.Entities;

/// <summary>
/// Represents a historical draw entry for a lottery.
/// </summary>
public sealed class LotteryHistory
{
    /// <summary>
    /// Identifier of the associated lottery configuration.
    /// </summary>
    public required string LotteryConfigId { get; init; }

    /// <summary>
    /// Unique identifier of the draw within the lottery.
    /// </summary>
    public required int Draw { get; init; }

    /// <summary>
    /// The set of numbers drawn in this specific contest.
    /// </summary>
    public required HashSet<int> Numbers { get; init; }
}
