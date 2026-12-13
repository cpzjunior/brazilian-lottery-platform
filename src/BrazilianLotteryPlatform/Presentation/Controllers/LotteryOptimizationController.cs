
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides API endpoints for optimizing lottery configurations.
/// </summary>
[ApiController]
[Route("api/lottery/optimization")]
public sealed class LotteryOptimizationController : ControllerBase
{
    private readonly ILotteryOptimizationService _lotteryOptimizationService;

    /// <summary>
    /// Initializes a new instance of the LotteryOptimizationController class.
    /// </summary>
    /// <param name="lotteryOptimizationService">The service used to provide operations for optimizing lottery configurations.</param>
    public LotteryOptimizationController(
        ILotteryOptimizationService lotteryOptimizationService)
    {
        _lotteryOptimizationService = lotteryOptimizationService ?? throw new ArgumentNullException(nameof(lotteryOptimizationService));
    }

    /// <summary>
    /// Optimizes the parameters of a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The optimization settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored configuration and its scores on the tuning and validation draws.</returns>
    [HttpPost("{lotteryConfigId}")]
    public async Task<IActionResult> Optimize(
        string lotteryConfigId,
        [FromBody] LotteryOptimizationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _lotteryOptimizationService.Optimize(
            lotteryConfigId,
            request,
            cancellationToken);

        if (!result.IsSuccess)
            return StatusCode((int)result.Error!.Type, result.Error);

        return Ok(result.Value);
    }
}
