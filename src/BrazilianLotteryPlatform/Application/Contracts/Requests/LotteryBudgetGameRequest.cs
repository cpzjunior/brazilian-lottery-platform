namespace BrazilianLotteryPlatform.Application.Contracts.Requests;

/// <summary>
/// Represents a request to generate lottery games based on a budget.
/// </summary>
public sealed record LotteryBudgetGameRequest
{
    /// <summary>
    /// Gets the available budget.
    /// </summary>
    public decimal Budget { get; init; }
}
