using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Interfaces.Repositories;

/// <summary>
/// Defines operations for managing lottery draw history.
/// </summary>
public interface ILotteryHistoryRepository
{
    /// <summary>
    /// Deletes a draw history entry.
    /// </summary>
    Task Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a specific draw from a lottery configuration.
    /// </summary>
    Task<LotteryHistory> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the latest draw from a lottery configuration.
    /// </summary>
    Task<LotteryHistory> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserts a draw history entry.
    /// </summary>
    Task Insert(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the existing draw history with multiple entries.
    /// </summary>
    Task InsertRange(
        IEnumerable<LotteryHistory> lotteryHistories,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all draw history entries for a lottery configuration.
    /// </summary>
    Task<IReadOnlyList<LotteryHistory>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a draw history entry.
    /// </summary>
    Task Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default);
}
