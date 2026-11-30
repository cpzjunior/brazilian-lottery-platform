
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Infrastructure.Repositories;

/// <summary>
/// Implements persistence operations for lottery configurations.
/// </summary>
public class LotteryConfigRepository : ILotteryConfigRepository
{
    private readonly ApplicationDbContext context;

    /// <summary>
    /// Initializes a new instance of the <see cref="LotteryConfigRepository"/> class.
    /// </summary>
    /// <param name="context">The database context used to access lottery configuration data.</param>
    public LotteryConfigRepository(ApplicationDbContext context)
    {
        this.context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<LotteryConfig>> List(
        CancellationToken cancellationToken = default)
    {
        return await context.LotteryConfigs
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LotteryConfig> GetById(
        string id,
        CancellationToken cancellationToken = default)
    {
        return await context.LotteryConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task Insert(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        await context.LotteryConfigs.AddAsync(lotteryConfig, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        context.LotteryConfigs.Update(lotteryConfig);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Delete(
        string id,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await context.LotteryConfigs
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (lotteryConfig is null)
            return;

        context.LotteryConfigs.Remove(lotteryConfig);
        await context.SaveChangesAsync(cancellationToken);
    }
}
