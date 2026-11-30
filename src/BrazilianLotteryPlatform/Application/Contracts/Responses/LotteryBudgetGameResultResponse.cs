namespace BrazilianLotteryPlatform.Application.Contracts.Responses;

using BrazilianLotteryPlatform.Domain.ValueObjects;
using System.Collections.Generic;

/// <summary>
/// Represents the result of generating lottery games based on a budget.
/// </summary>
public sealed record LotteryBudgetGameResultResponse
{
    /// <summary>
    /// Gets the budget distribution.
    /// </summary>
    public LotteryBudgetDistribution Distribution { get; init; } = new();

    /// <summary>
    /// Gets the generated games.
    /// </summary>
    public IReadOnlyList<LotteryGameResponse> Games { get; init; } = [];
}
