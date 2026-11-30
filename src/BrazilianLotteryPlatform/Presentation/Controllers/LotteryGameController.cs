using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides REST endpoints for lottery game operations.
/// </summary>
[ApiController]
[Route("api/lottery/game")]
public class LotteryGameController : ControllerBase
{
    private readonly ILotteryGameService lotteryGameService;

    /// <summary>
    /// Initializes a new instance of the LotteryGameController class.
    /// </summary>
    /// <param name="lotteryGameService">The service used to provide operations for managing lottery games.</param>
    public LotteryGameController(
        ILotteryGameService lotteryGameService)
    {
        this.lotteryGameService = lotteryGameService ?? throw new ArgumentNullException(nameof(lotteryGameService));
    }

    /// <summary>
    /// Calculates a ticket distribution based on the specified lottery configuration and budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="budget">The available budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculated budget distribution.</returns>
    [HttpPost("budget/distribution/{lotteryConfigId}")]
    public async Task<IActionResult> DistributeBudget(
        [FromRoute] string lotteryConfigId,
        [FromBody] decimal budget,
        CancellationToken cancellationToken)
    {
        var result = await lotteryGameService.DistributeBudget(
            lotteryConfigId,
            budget,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error!.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Generates lottery games based on the requested game groups.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="requests">The requested game groups.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated lottery games.</returns>
    [HttpPost("generate/{lotteryConfigId}")]
    public async Task<IActionResult> Generate(
        [FromRoute] string lotteryConfigId,
        [FromBody] IReadOnlyList<LotteryGameRequest> requests,
        CancellationToken cancellationToken)
    {
        var result = await lotteryGameService.Generate(
            lotteryConfigId,
            requests,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error!.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Generates lottery games based on the specified budget.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The budget generation request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget distribution and generated games.</returns>
    [HttpPost("budget/generate/{lotteryConfigId}")]
    public async Task<IActionResult> GenerateByBudget(
        [FromRoute] string lotteryConfigId,
        [FromBody] LotteryBudgetGameRequest request,
        CancellationToken cancellationToken)
    {
        var result = await lotteryGameService.GenerateByBudget(
            lotteryConfigId,
            request,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error!.Type, result.Error);
        }

        return Ok(result.Value);
    }
}
