
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides REST endpoints for lottery game operations.
/// </summary>
[ApiController]
[Route("api/lottery/game")]
public class LotteryGameController(
    ILotteryGameService lotteryGameService) : ControllerBase
{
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
}
