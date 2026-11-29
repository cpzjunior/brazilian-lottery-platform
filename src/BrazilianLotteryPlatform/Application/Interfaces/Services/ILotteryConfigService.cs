using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Interfaces.Services;

/// <summary>
/// Defines operations for managing lottery configurations.
/// </summary>
public interface ILotteryConfigService
{
    /// <summary>
    /// Retrieves all lottery configurations.
    /// </summary>
    Task<Result<IReadOnlyList<LotteryConfig>>> List(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a lottery configuration by its identifier.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<Result<LotteryConfig>> GetById(
        string id,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<ResultEmpty> Create(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing lottery configuration.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<ResultEmpty> Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a lottery configuration by its identifier.
    /// </summary>
    /// <param name="id">The configuration identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task<ResultEmpty> Delete(
        string id,
        CancellationToken cancellationToken = default);
}
