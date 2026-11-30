using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides endpoints for managing lottery configurations.
/// </summary>
[ApiController]
[Route("api/lottery/config")]
public class LotteryConfigController : ControllerBase
{
    private readonly ILotteryConfigService _lotteryConfigService;

    /// <summary>
    /// Initializes a new instance of the LotteryConfigController class.
    /// </summary>
    /// <param name="lotteryConfigService">The service used to provide operations for managing lottery configs.</param>
    public LotteryConfigController(
        ILotteryConfigService lotteryConfigService)
    {
        _lotteryConfigService = lotteryConfigService ?? throw new ArgumentNullException(nameof(lotteryConfigService));
    }

    /// <summary>
    /// Creates a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost]
    [ProducesResponseType(typeof(LotteryConfig), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        ResultEmpty result = await _lotteryConfigService.Create(
            lotteryConfig, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return CreatedAtAction(
            nameof(GetById),
            new { id = lotteryConfig.Id },
            lotteryConfig);
    }

    /// <summary>
    /// Deletes a lottery configuration.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        ResultEmpty result = await _lotteryConfigService.Delete(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return NoContent();
    }

    /// <summary>
    /// Retrieves a lottery configuration by its identifier.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(LotteryConfig), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        Result<LotteryConfig> result = await _lotteryConfigService.GetById(id, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Retrieves all lottery configurations.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LotteryConfig>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<LotteryConfig>> result = await _lotteryConfigService.List(cancellationToken);

        return Ok(result.Value);
    }

    /// <summary>
    /// Updates an existing lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The updated configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromBody] LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        ResultEmpty result = await _lotteryConfigService.Update(
            lotteryConfig, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return NoContent();
    }
}
