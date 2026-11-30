using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Interfaces.Providers;

/// <summary>
/// Defines operations for importing lottery draw history from an external provider.
/// </summary>
public interface ILotteryHistoryProvider
{
    /// <summary>
    /// Imports the complete draw history for a lottery configuration.
    /// </summary>
    Task<IReadOnlyList<LotteryHistory>> Import(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default);
}
