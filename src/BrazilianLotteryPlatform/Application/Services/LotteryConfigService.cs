
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services;

/// <summary>
/// Provides operations for managing lottery configurations.
/// </summary>
public class LotteryConfigService(
    ILotteryConfigRepository repository) : ILotteryConfigService
{
    private const string NotFoundCode = "LOTTERY_CONFIG_NOT_FOUND";
    private const string AlreadyExistsCode = "LOTTERY_CONFIG_ALREADY_EXISTS";

    private const string NotFoundMessage = "Lottery configuration was not found.";
    private const string AlreadyExistsMessage = "Lottery configuration already exists.";

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<LotteryConfig>>> List(
        CancellationToken cancellationToken = default)
    {
        var configurations = await repository.List(cancellationToken);

        return Result<IReadOnlyList<LotteryConfig>>.Success(configurations);
    }

    /// <inheritdoc />
    public async Task<Result<LotteryConfig>> GetById(
        string id,
        CancellationToken cancellationToken = default)
    {
        var configuration = await repository.GetById(id, cancellationToken);

        if (configuration is null)
        {
            return Result<LotteryConfig>.Failure(
                new Error(NotFoundCode, NotFoundMessage));
        }

        return Result<LotteryConfig>.Success(configuration);
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Create(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        var existingConfiguration = await repository.GetById(
            lotteryConfig.Id, cancellationToken);

        if (existingConfiguration is not null)
        {
            return ResultEmpty.Failure(
                new Error(AlreadyExistsCode, AlreadyExistsMessage));
        }

        await repository.Add(lotteryConfig, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        var existingConfiguration = await repository.GetById(
            lotteryConfig.Id, cancellationToken);

        if (existingConfiguration is null)
        {
            return ResultEmpty.Failure(
                new Error(NotFoundCode, NotFoundMessage));
        }

        await repository.Update(lotteryConfig, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Delete(
        string id,
        CancellationToken cancellationToken = default)
    {
        var existingConfiguration = await repository.GetById(
            id, cancellationToken);

        if (existingConfiguration is null)
        {
            return ResultEmpty.Failure(
                new Error(NotFoundCode, NotFoundMessage));
        }

        await repository.Delete(id, cancellationToken);

        return ResultEmpty.Success();
    }
}
