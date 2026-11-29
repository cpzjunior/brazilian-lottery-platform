
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides endpoints for managing lottery configurations.
/// </summary>
[ApiController]
[Route("api/lottery/config")]
public class LotteryConfigController(
    ILotteryConfigService lotteryConfigService) : ControllerBase
{
    /// <summary>
    /// Retrieves all lottery configurations.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LotteryConfig>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await lotteryConfigService.List(cancellationToken);

        return Ok(result.Value);
    }

    /// <summary>
    /// Retrieves a lottery configuration by its identifier.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LotteryConfig), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await lotteryConfigService.GetById(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleError(result.Error!);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Creates a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to create.</param>
    [HttpPost]
    [ProducesResponseType(typeof(LotteryConfig), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        var result = await lotteryConfigService.Create(
            lotteryConfig, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleError(result.Error!);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = lotteryConfig.Id },
            lotteryConfig);
    }

    /// <summary>
    /// Updates an existing lottery configuration.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="lotteryConfig">The updated configuration.</param>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        if (id != lotteryConfig.Id)
            return BadRequest("The route identifier does not match the configuration identifier.");

        var result = await lotteryConfigService.Update(
            lotteryConfig, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleError(result.Error!);
        }

        return NoContent();
    }

    /// <summary>
    /// Deletes a lottery configuration.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await lotteryConfigService.Delete(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return HandleError(result.Error!);
        }

        return NoContent();
    }

    private IActionResult HandleError(Error error)
    {
        return error.Code switch
        {
            "LOTTERY_CONFIG_NOT_FOUND" => NotFound(error),
            "LOTTERY_CONFIG_ALREADY_EXISTS" => Conflict(error),
            _ => BadRequest(error)
        };
    }
}
