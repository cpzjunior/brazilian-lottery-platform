
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Contracts.Responses;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Mcp.Tools;

/// <summary>
/// Provides MCP tools for lottery game operations.
/// </summary>
[McpServerToolType]
public class LotteryGameTools
{
    private readonly ILotteryGameService _lotteryGameService;

    /// <summary>
    /// Initializes a new instance of the LotteryGameTools class.
    /// </summary>
    /// <param name="lotteryGameService">The service used to provide operations for managing lottery games.</param>
    public LotteryGameTools(ILotteryGameService lotteryGameService)
    {
        _lotteryGameService = lotteryGameService ?? throw new ArgumentNullException(nameof(lotteryGameService));
    }

    /// <summary>
    /// Calculates a ticket distribution based on the specified lottery configuration and budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="budget">The available budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculated budget distribution.</returns>
    [McpServerTool]
    [Description("Calculates a lottery ticket distribution based on a configuration and an available budget. Prioritizes tickets with the highest number of selected numbers.")]
    public Task<Result<LotteryBudgetDistribution>> DistributeBudget(
        [Description("The lottery configuration identifier.")] string lotteryConfigId,
        [Description("The available budget.")] decimal budget,
        CancellationToken cancellationToken = default)
    {
        return _lotteryGameService.DistributeBudget(
            lotteryConfigId,
            budget,
            cancellationToken);
    }

    /// <summary>
    /// Generates lottery games based on the requested game groups.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="requests">The requested game groups.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated lottery games.</returns>
    [McpServerTool]
    [Description("Generates lottery games using the requested number of numbers and game quantities for each group. Optionally includes fixed numbers in at least one game per group or in every game; numbers outside the lottery range are ignored.")]
    public Task<Result<IReadOnlyList<LotteryGameResponse>>> Generate(
        [Description("The lottery configuration identifier.")] string lotteryConfigId,
        [Description("The requested game groups, each containing the number of selected numbers and the quantity of games.")] IReadOnlyList<LotteryGameRequest> requests,
        CancellationToken cancellationToken = default)
    {
        return _lotteryGameService.Generate(
            lotteryConfigId,
            requests,
            cancellationToken);
    }

    /// <summary>
    /// Generates lottery games based on the specified budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The budget generation request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget distribution and generated games.</returns>
    [McpServerTool]
    [Description("Calculates a ticket distribution for the available budget and generates the corresponding lottery games. Optionally includes fixed numbers in at least one game or in every game; numbers outside the lottery range are ignored.")]
    public Task<Result<LotteryBudgetGameResultResponse>> GenerateByBudget(
        [Description("The lottery configuration identifier.")] string lotteryConfigId,
        [Description("The budget available for generating lottery games.")] LotteryBudgetGameRequest request,
        CancellationToken cancellationToken = default)
    {
        return _lotteryGameService.GenerateByBudget(
            lotteryConfigId,
            request,
            cancellationToken);
    }
}
