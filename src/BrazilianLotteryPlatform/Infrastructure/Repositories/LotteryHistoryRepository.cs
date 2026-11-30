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
    private readonly ApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="LotteryHistoryRepository"/> class.
    /// </summary>
    /// <param name="context">The database context used to access lottery history data.</param>
    public LotteryHistoryRepository(
        ApplicationDbContext context)
    {
        this.context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default)
    {
        LotteryHistory lotteryHistory = await context.LotteryHistories
            .FindAsync([lotteryConfigId, draw], cancellationToken);

        if (lotteryHistory is null)
            return;

        context.LotteryHistories.Remove(lotteryHistory);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<LotteryHistory>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        return await context.LotteryHistories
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
        return await context.LotteryHistories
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
        return await context.LotteryHistories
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
        await context.LotteryHistories.AddAsync(lotteryHistory, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task InsertRange(
        IEnumerable<LotteryHistory> lotteryHistories,
        CancellationToken cancellationToken = default)
    {
        string lotteryConfigId = lotteryHistories.First().LotteryConfigId;

        await using IDbContextTransaction transaction = await context.Database.BeginTransactionAsync(
            cancellationToken);

        await context.LotteryHistories
            .Where(x => x.LotteryConfigId == lotteryConfigId)
            .ExecuteDeleteAsync(cancellationToken);

        await context.LotteryHistories.AddRangeAsync(
            lotteryHistories, cancellationToken);

        await context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default)
    {
        context.LotteryHistories.Update(lotteryHistory);
        await context.SaveChangesAsync(cancellationToken);
    }
}
