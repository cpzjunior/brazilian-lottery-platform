using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Infrastructure.Repositories;

/// <summary>
/// Provides data access operations for lottery draw history.
/// </summary>
public class LotteryHistoryRepository : ILotteryHistoryRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="LotteryHistoryRepository"/> class.
    /// </summary>
    /// <param name="applicationDbContext">The database context used to access lottery history data.</param>
    public LotteryHistoryRepository(
        ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext ?? throw new ArgumentNullException(nameof(applicationDbContext));
    }

    /// <inheritdoc />
    public async Task Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default)
    {
        LotteryHistory lotteryHistory = await _applicationDbContext.LotteryHistories
            .FindAsync([lotteryConfigId, draw], cancellationToken);

        if (lotteryHistory is null)
        {
            return;
        }

        _applicationDbContext.LotteryHistories.Remove(lotteryHistory);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<LotteryHistory>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        return await _applicationDbContext.LotteryHistories
            .AsNoTracking()
            .Where(x => x.LotteryConfigId == lotteryConfigId)
            .OrderByDescending(x => x.Draw)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LotteryHistory> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default)
    {
        return await _applicationDbContext.LotteryHistories
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.LotteryConfigId == lotteryConfigId && x.Draw == draw,
                cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LotteryHistory> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        return await _applicationDbContext.LotteryHistories
            .AsNoTracking()
            .Where(x => x.LotteryConfigId == lotteryConfigId)
            .OrderByDescending(x => x.Draw)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Insert(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default)
    {
        await _applicationDbContext.LotteryHistories.AddAsync(lotteryHistory, cancellationToken);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task InsertRange(
        IEnumerable<LotteryHistory> lotteryHistories,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(lotteryHistories);

        if (!lotteryHistories.Any())
        {
            return;
        }

        string lotteryConfigId = lotteryHistories.First().LotteryConfigId;

        await using IDbContextTransaction transaction = await _applicationDbContext.Database.BeginTransactionAsync(
            cancellationToken);

        await _applicationDbContext.LotteryHistories
            .Where(x => x.LotteryConfigId == lotteryConfigId)
            .ExecuteDeleteAsync(cancellationToken);

        await _applicationDbContext.LotteryHistories.AddRangeAsync(
            lotteryHistories, cancellationToken);

        await _applicationDbContext.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default)
    {
        LotteryHistory existing = await _applicationDbContext.LotteryHistories
            .FirstOrDefaultAsync(
                x => x.LotteryConfigId == lotteryHistory.LotteryConfigId
                    && x.Draw == lotteryHistory.Draw,
                cancellationToken)
            ?? throw new InvalidOperationException("Lottery history entry was not found.");

        _applicationDbContext.Entry(existing).CurrentValues.SetValues(lotteryHistory);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }
}
