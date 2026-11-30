using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Contracts.Responses;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System.Collections.Generic;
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


    /// <summary>
    /// Generates lottery games based on the requested game groups.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="requests">The requested game groups.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<Result<IReadOnlyList<LotteryGameResponse>>> Generate(
        string lotteryConfigId,
        IReadOnlyList<LotteryGameRequest> requests,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates lottery games based on the specified budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The budget generation request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<Result<LotteryBudgetGameResultResponse>> GenerateByBudget(
        string lotteryConfigId,
        LotteryBudgetGameRequest request,
        CancellationToken cancellationToken = default);
}
