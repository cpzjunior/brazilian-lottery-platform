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
    private readonly ApplicationDbContext _applicationDbContext;

    /// <summary>
    /// Initializes a new instance of the <see cref="LotteryConfigRepository"/> class.
    /// </summary>
    /// <param name="applicationDbContext">The database context used to access lottery configuration data.</param>
    public LotteryConfigRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext ?? throw new ArgumentNullException(nameof(applicationDbContext));
    }

    /// <inheritdoc />
    public async Task Delete(
        string id,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _applicationDbContext.LotteryConfigs
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        if (lotteryConfig is null)
            return;

        _applicationDbContext.LotteryConfigs.Remove(lotteryConfig);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LotteryConfig> GetById(
        string id,
        CancellationToken cancellationToken = default)
    {
        return await _applicationDbContext.LotteryConfigs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task Insert(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        await _applicationDbContext.LotteryConfigs.AddAsync(lotteryConfig, cancellationToken);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<LotteryConfig>> List(
        CancellationToken cancellationToken = default)
    {
        return await _applicationDbContext.LotteryConfigs
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig existing = await _applicationDbContext.LotteryConfigs
            .FirstOrDefaultAsync(x => x.Id == lotteryConfig.Id, cancellationToken)
            ?? throw new InvalidOperationException("Lottery configuration was not found.");

        _applicationDbContext.Entry(existing).CurrentValues.SetValues(lotteryConfig);
        await _applicationDbContext.SaveChangesAsync(cancellationToken);
    }
}
