using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Contracts.Requests;

/// <summary>
/// Represents a request to generate lottery games based on a budget.
/// </summary>
public sealed record LotteryBudgetGameRequest
{
    /// <summary>
    /// Gets the numbers that should be included in the generated games.
    /// </summary>
    public IReadOnlyList<int> FixedNumbers { get; init; } = [];

    /// <summary>
    /// Gets whether fixed numbers should be included in every generated game.
    /// </summary>
    public bool FixedNumbersInAllGames { get; init; }

    /// <summary>
    /// Gets the available budget.
    /// </summary>
    public decimal Budget { get; init; }
}
