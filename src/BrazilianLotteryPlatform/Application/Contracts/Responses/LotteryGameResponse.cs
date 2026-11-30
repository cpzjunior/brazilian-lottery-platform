using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Contracts.Responses;

/// <summary>
/// Represents a generated lottery game.
/// </summary>
public sealed record LotteryGameResponse
{
    /// <summary>
    /// Gets the selected numbers.
    /// </summary>
    public IReadOnlyList<int> Numbers { get; init; } = [];
}
