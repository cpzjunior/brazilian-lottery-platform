
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Presentation.Mcp.Tools;

/// <summary>
/// Provides MCP tools for lottery game operations.
/// </summary>
[McpServerToolType]
public class LotteryGameTools(ILotteryGameService lotteryGameService)
{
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
        return lotteryGameService.DistributeBudget(
            lotteryConfigId,
            budget,
            cancellationToken);
    }
}
