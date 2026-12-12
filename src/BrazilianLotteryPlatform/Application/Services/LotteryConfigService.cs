using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services;

/// <summary>
/// Provides operations for managing lottery configurations.
/// </summary>
public class LotteryConfigService : ILotteryConfigService
{
    private readonly IErrorInfoResolver _errorInfoResolver;
    private readonly ILotteryConfigRepository _lotteryConfigRepository;

    /// <summary>
    /// Initializes a new instance of the LotteryConfigService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    public LotteryConfigService(
        IErrorInfoResolver errorInfoResolver,
        ILotteryConfigRepository lotteryConfigRepository)
    {
        _errorInfoResolver = errorInfoResolver ?? throw new ArgumentNullException(nameof(errorInfoResolver));
        _lotteryConfigRepository = lotteryConfigRepository ?? throw new ArgumentNullException(nameof(lotteryConfigRepository));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<LotteryConfig>>> List(
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<LotteryConfig> configurations = await _lotteryConfigRepository.List(cancellationToken);

        return Result<IReadOnlyList<LotteryConfig>>.Success(configurations);
    }

    /// <inheritdoc />
    public async Task<Result<LotteryConfig>> GetById(
        string id,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig configuration = await _lotteryConfigRepository.GetById(id, cancellationToken);

        if (configuration is null)
        {
            return Result<LotteryConfig>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        return Result<LotteryConfig>.Success(configuration);
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Create(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig existingConfiguration = await _lotteryConfigRepository.GetById(
            lotteryConfig.Id, cancellationToken);

        if (existingConfiguration is not null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.Conflict.ToString()));
        }

        ApplyMinimumValues(lotteryConfig);

        await _lotteryConfigRepository.Insert(lotteryConfig, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Update(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig existingConfiguration = await _lotteryConfigRepository.GetById(
            lotteryConfig.Id, cancellationToken);

        if (existingConfiguration is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        ApplyMinimumValues(lotteryConfig);

        await _lotteryConfigRepository.Update(lotteryConfig, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Delete(
        string id,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig existingConfiguration = await _lotteryConfigRepository.GetById(
            id, cancellationToken);

        if (existingConfiguration is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        await _lotteryConfigRepository.Delete(id, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <summary>
    /// Raises values below their allowed minimum to that minimum.
    /// </summary>
    /// <param name="lotteryConfig">The configuration to adjust.</param>
    private static void ApplyMinimumValues(LotteryConfig lotteryConfig)
    {
        // Written as a negated comparison so NaN is also replaced.
        if (!(lotteryConfig.GapEpsilon >= LotteryConfig.MinimumGapEpsilon))
            lotteryConfig.GapEpsilon = LotteryConfig.MinimumGapEpsilon;
    }
}
