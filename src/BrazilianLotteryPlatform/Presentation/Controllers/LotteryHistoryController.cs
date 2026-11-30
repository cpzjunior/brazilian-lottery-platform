using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Services.Interfaces;
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Controllers;

/// <summary>
/// Provides endpoints for managing lottery draw history.
/// </summary>
[ApiController]
[Route("api/lottery/history/{lotteryConfigId}")]
public class LotteryHistoryController : ControllerBase
{
    private readonly ILotteryHistoryService _lotteryHistoryService;

    /// <summary>
    /// Initializes a new instance of the LotteryHistoryController class.
    /// </summary>
    /// <param name="lotteryHistoryService">The service used to provide operations for managing lottery history.</param>
    public LotteryHistoryController(
        ILotteryHistoryService lotteryHistoryService)
    {
        _lotteryHistoryService = lotteryHistoryService ?? throw new ArgumentNullException(nameof(lotteryHistoryService));
    }

    /// <summary>
    /// Creates a lottery draw history entry.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="lotteryHistory">The draw history entry to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost]
    [ProducesResponseType(typeof(LotteryHistory), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        string lotteryConfigId,
        [FromBody] LotteryHistory lotteryHistory,
        CancellationToken cancellationToken)
    {
        if (lotteryHistory.LotteryConfigId != lotteryConfigId)
        {
            return BadRequest();
        }

        ResultEmpty result = await _lotteryHistoryService.Create(
            lotteryHistory, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return CreatedAtAction(
            nameof(GetByDraw),
            new { lotteryConfigId, draw = lotteryHistory.Draw },
            lotteryHistory);
    }

    /// <summary>
    /// Deletes a lottery draw history entry.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="draw">The draw identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpDelete("{draw:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken)
    {
        ResultEmpty result = await _lotteryHistoryService.Delete(
            lotteryConfigId, draw, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return NoContent();
    }

    /// <summary>
    /// Retrieves a specific draw from a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="draw">The draw identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpGet("{draw:int}")]
    [ProducesResponseType(typeof(LotteryHistory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken)
    {
        Result<LotteryHistory> result = await _lotteryHistoryService.GetByDraw(
            lotteryConfigId, draw, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Retrieves the latest draw from a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpGet("latest")]
    [ProducesResponseType(typeof(LotteryHistory), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        Result<LotteryHistory> result = await _lotteryHistoryService.GetLatest(
            lotteryConfigId, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Imports lottery draw history entries.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPost("import")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Import(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        ResultEmpty result = await _lotteryHistoryService.Import(
            lotteryConfigId, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return NoContent();
    }

    /// <summary>
    /// Retrieves all draw history entries for a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<LotteryHistory>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<LotteryHistory>> result = await _lotteryHistoryService.List(
            lotteryConfigId, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return Ok(result.Value);
    }

    /// <summary>
    /// Updates an existing lottery draw history entry.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="lotteryHistory">The updated draw history entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        string lotteryConfigId,
        [FromBody] LotteryHistory lotteryHistory,
        CancellationToken cancellationToken)
    {
        if (lotteryHistory.LotteryConfigId != lotteryConfigId)
        {
            return BadRequest();
        }

        ResultEmpty result = await _lotteryHistoryService.Update(
            lotteryHistory, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode((int)result.Error.Type, result.Error);
        }

        return NoContent();
    }
}
