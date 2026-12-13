
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Contracts.Responses;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Interfaces.Services;

/// <summary>
/// Provides operations for optimizing lottery configuration parameters.
/// </summary>
public interface ILotteryOptimizationService
{
    /// <summary>
    /// Optimizes the parameters of a lottery configuration.
    /// </summary>
    /// <param name="lotteryConfigId">The lottery configuration identifier.</param>
    /// <param name="request">The optimization settings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored configuration and its scores on the tuning and validation draws.</returns>
    Task<Result<LotteryOptimizationResponse>> Optimize(
        string lotteryConfigId,
        LotteryOptimizationRequest request,
        CancellationToken cancellationToken = default);
}
