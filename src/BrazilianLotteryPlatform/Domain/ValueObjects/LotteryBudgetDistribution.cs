using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Domain.ValueObjects;

/// <summary>
/// Represents the result of a lottery budget distribution.
/// </summary>
public sealed record LotteryBudgetDistribution
{
    /// <summary>
    /// Gets the original budget.
    /// </summary>
    public decimal Budget { get; init; }

    /// <summary>
    /// Gets the total amount spent.
    /// </summary>
    public decimal TotalCost { get; init; }

    /// <summary>
    /// Gets the remaining budget.
    /// </summary>
    public decimal RemainingBudget { get; init; }

    /// <summary>
    /// Gets the total number of tickets.
    /// </summary>
    public int TotalTickets { get; init; }

    /// <summary>
    /// Gets the ticket distribution.
    /// </summary>
    public IReadOnlyList<LotteryBudgetDistributionItem> Distribution { get; init; } = [];
}