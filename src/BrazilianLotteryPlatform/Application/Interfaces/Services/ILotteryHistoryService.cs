
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services.Interfaces;

/// <summary>
/// Defines operations for managing lottery draw history.
/// </summary>
public interface ILotteryHistoryService
{
    /// <summary>
    /// Creates a lottery draw history entry.
    /// </summary>
    Task<ResultEmpty> Create(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a lottery draw history entry.
    /// </summary>
    Task<ResultEmpty> Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific draw from a lottery configuration.
    /// </summary>
    Task<Result<LotteryHistory>> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the latest draw from a lottery configuration.
    /// </summary>
    Task<Result<LotteryHistory>> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Imports lottery draw history entries.
    /// </summary>
    Task<ResultEmpty> Import(
        string lotteryConfigId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all draw history entries for a lottery configuration.
    /// </summary>
    Task<Result<IReadOnlyList<LotteryHistory>>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a lottery draw history entry.
    /// </summary>
    Task<ResultEmpty> Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default);
}
