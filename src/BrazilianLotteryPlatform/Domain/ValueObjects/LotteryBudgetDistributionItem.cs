namespace BrazilianLotteryPlatform.Domain.ValueObjects;

/// <summary>
/// Represents a ticket size allocation within a budget distribution.
/// </summary>
public sealed record LotteryBudgetDistributionItem
{
    /// <summary>
    /// Gets the number of selected lottery numbers per ticket.
    /// </summary>
    public int Numbers { get; init; }

    /// <summary>
    /// Gets the unit price of the ticket.
    /// </summary>
    public decimal UnitPrice { get; init; }

    /// <summary>
    /// Gets the number of tickets allocated.
    /// </summary>
    public int Quantity { get; init; }

    /// <summary>
    /// Gets the subtotal for this ticket size.
    /// </summary>
    public decimal Subtotal { get; init; }
}