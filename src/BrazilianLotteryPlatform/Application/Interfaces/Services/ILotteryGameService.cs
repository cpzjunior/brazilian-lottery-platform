using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Interfaces.Services;

/// <summary>
/// Defines operations for generating lottery games and distributing budgets.
/// </summary>
public interface ILotteryGameService
{
    /// <summary>
    /// Calculates a ticket distribution for the specified lottery configuration and budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="budget">The available budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<Result<LotteryBudgetDistribution>> DistributeBudget(
        string lotteryConfigId,
        decimal budget,
        CancellationToken cancellationToken = default);
}
