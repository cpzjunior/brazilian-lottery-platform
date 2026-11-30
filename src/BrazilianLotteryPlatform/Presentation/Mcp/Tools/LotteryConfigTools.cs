
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using ModelContextProtocol.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Mcp.Tools;

/// <summary>
/// Provides MCP tools for managing lottery configurations.
/// </summary>
[McpServerToolType]
public class LotteryConfigTools
{
    private readonly ILotteryConfigService _lotteryConfigService;

    /// <summary>
    /// Initializes a new instance of the LotteryConfigTools class.
    /// </summary>
    /// <param name="lotteryConfigService">The service used to provide operations for managing lottery configurations.</param>
    public LotteryConfigTools(
        ILotteryConfigService lotteryConfigService)
    {
        _lotteryConfigService = lotteryConfigService ?? throw new ArgumentNullException(nameof(lotteryConfigService));
    }

    /// <summary>
    /// Creates a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Creates a new lottery configuration.")]
    public Task<ResultEmpty> Create(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        return _lotteryConfigService.Create(lotteryConfig, cancellationToken);
    }

    /// <summary>
    /// Deletes a lottery configuration.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Deletes a lottery configuration by its identifier.")]
    public Task<ResultEmpty> Delete(
        string id,
        CancellationToken cancellationToken)
    {
        return _lotteryConfigService.Delete(id, cancellationToken);
    }

    /// <summary>
    /// Retrieves a lottery configuration by its identifier.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Retrieves a lottery configuration by its identifier.")]
    public Task<Result<LotteryConfig>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        return _lotteryConfigService.GetById(id, cancellationToken);
    }

    /// <summary>
    /// Retrieves all lottery configurations.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Retrieves all available lottery configurations.")]
    public Task<Result<IReadOnlyList<LotteryConfig>>> List(
        CancellationToken cancellationToken)
    {
        return _lotteryConfigService.List(cancellationToken);
    }

    /// <summary>
    /// Updates an existing lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    [McpServerTool]
    [Description("Updates an existing lottery configuration.")]
    public Task<ResultEmpty> Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        return _lotteryConfigService.Update(lotteryConfig, cancellationToken);
    }
}
