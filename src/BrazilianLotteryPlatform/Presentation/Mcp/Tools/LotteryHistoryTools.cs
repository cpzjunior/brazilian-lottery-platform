
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Services.Interfaces;
using BrazilianLotteryPlatform.Domain.Entities;
using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Provides MCP tools for managing lottery draw history.
/// </summary>
[McpServerToolType]
public class LotteryHistoryTools
{
    private readonly ILotteryHistoryService _lotteryHistoryService;

    /// <summary>
    /// Initializes a new instance of the LotteryHistoryTools class.
    /// </summary>
    /// <param name="lotteryHistoryService">The service used to provide operations for managing lottery draw history.</param>
    public LotteryHistoryTools(
        ILotteryHistoryService lotteryHistoryService)
    {
        _lotteryHistoryService = lotteryHistoryService ?? throw new ArgumentNullException(nameof(lotteryHistoryService));
    }

    /// <summary>
    /// Creates a lottery draw history entry.
    /// </summary>
    /// <param name="lotteryHistory">The draw history entry to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Creates a new lottery draw history entry.")]
    public Task<ResultEmpty> Create(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.Create(lotteryHistory, cancellationToken);
    }

    /// <summary>
    /// Deletes a lottery draw history entry.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="draw">The draw identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Deletes a lottery draw history entry by its configuration and draw identifiers.")]
    public Task<ResultEmpty> Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.Delete(
            lotteryConfigId, draw, cancellationToken);
    }

    /// <summary>
    /// Retrieves a specific draw from a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="draw">The draw identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Retrieves a specific lottery draw by its configuration and draw identifiers.")]
    public Task<Result<LotteryHistory>> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.GetByDraw(
            lotteryConfigId, draw, cancellationToken);
    }

    /// <summary>
    /// Retrieves the latest draw from a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Retrieves the latest draw for a lottery configuration.")]
    public Task<Result<LotteryHistory>> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.GetLatest(
            lotteryConfigId, cancellationToken);
    }

    /// <summary>
    /// Imports lottery draw history entries.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Imports lottery draw history entries for a lottery configuration.")]
    public Task<ResultEmpty> Import(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.Import(
            lotteryConfigId, cancellationToken);
    }

    /// <summary>
    /// Retrieves all draw history entries for a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Retrieves all draw history entries for a lottery configuration.")]
    public Task<Result<IReadOnlyList<LotteryHistory>>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.List(lotteryConfigId, cancellationToken);
    }

    /// <summary>
    /// Updates an existing lottery draw history entry.
    /// </summary>
    /// <param name="lotteryHistory">The draw history entry to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Updates an existing lottery draw history entry.")]
    public Task<ResultEmpty> Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken)
    {
        return _lotteryHistoryService.Update(lotteryHistory, cancellationToken);
    }
}
