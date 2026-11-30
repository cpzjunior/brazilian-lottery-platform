
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using ModelContextProtocol.Server;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Mcp.Tools;

/// <summary>
/// Provides MCP tools for optimizing lottery configurations.
/// </summary>
[McpServerToolType]
public sealed class LotteryOptimizationTools
{
    private readonly ILotteryOptimizationService lotteryOptimizationService;

    /// <summary>
    /// Initializes a new instance of the LotteryOptimizationTools class.
    /// </summary>
    /// <param name="lotteryOptimizationService">The service used to provide operations for optimizing lottery configurations.</param>
    public LotteryOptimizationTools(ILotteryOptimizationService lotteryOptimizationService)
    {
        this.lotteryOptimizationService = lotteryOptimizationService ?? throw new ArgumentNullException(nameof(lotteryOptimizationService));
    }

    /// <summary>
    /// Optimizes the parameters of a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The optimization settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The optimization result.</returns>
    [McpServerTool(Name = "optimize_lottery_configuration")]
    [Description("Optimizes the parameters of a lottery configuration using historical draw data.")]
    public Task<Result<LotteryConfig>> Optimize(
        string lotteryConfigId,
        LotteryOptimizationRequest request,
        CancellationToken cancellationToken = default)
    {
        return lotteryOptimizationService.Optimize(
            lotteryConfigId,
            request,
            cancellationToken);
    }
}
