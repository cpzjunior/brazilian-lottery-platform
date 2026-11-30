
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Services.Interfaces;
using BrazilianLotteryPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services;

/// <summary>
/// Provides operations for managing lottery draw history.
/// </summary>
public class LotteryHistoryService : ILotteryHistoryService
{
    private readonly IErrorInfoResolver _errorInfoResolver;
    private readonly ILotteryConfigRepository _lotteryConfigRepository;
    private readonly ILotteryHistoryRepository _lotteryHistoryRepository;
    private readonly ILotteryHistoryProvider _lotteryHistoryProvider;

    /// <summary>
    /// Initializes a new instance of the LotteryHistoryService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    /// <param name="lotteryHistoryRepository">The repository used to access lottery draw history.</param>
    /// <param name="lotteryHistoryProvider">The provider used to import lottery draw history.</param>
    public LotteryHistoryService(
        IErrorInfoResolver errorInfoResolver,
        ILotteryConfigRepository lotteryConfigRepository,
        ILotteryHistoryRepository lotteryHistoryRepository,
        ILotteryHistoryProvider lotteryHistoryProvider)
    {
        _errorInfoResolver = errorInfoResolver ?? throw new ArgumentNullException(nameof(errorInfoResolver));
        _lotteryConfigRepository = lotteryConfigRepository ?? throw new ArgumentNullException(nameof(lotteryConfigRepository));
        _lotteryHistoryRepository = lotteryHistoryRepository ?? throw new ArgumentNullException(nameof(lotteryHistoryRepository));
        _lotteryHistoryProvider = lotteryHistoryProvider ?? throw new ArgumentNullException(nameof(lotteryHistoryProvider));
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Create(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryHistory.LotteryConfigId, cancellationToken);

        if (lotteryConfig is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        LotteryHistory existingHistory = await _lotteryHistoryRepository.GetByDraw(
            lotteryHistory.LotteryConfigId,
            lotteryHistory.Draw,
            cancellationToken);

        if (existingHistory is not null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.Conflict.ToString()));
        }

        await _lotteryHistoryRepository.Insert(lotteryHistory, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Delete(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default)
    {
        LotteryHistory existingHistory = await _lotteryHistoryRepository.GetByDraw(
            lotteryConfigId, draw, cancellationToken);

        if (existingHistory is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        await _lotteryHistoryRepository.Delete(
            lotteryConfigId, draw, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<Result<LotteryHistory>> GetByDraw(
        string lotteryConfigId,
        int draw,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId, cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryHistory>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        LotteryHistory history = await _lotteryHistoryRepository.GetByDraw(
            lotteryConfigId, draw, cancellationToken);

        if (history is null)
        {
            return Result<LotteryHistory>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        return Result<LotteryHistory>.Success(history);
    }

    /// <inheritdoc />
    public async Task<Result<LotteryHistory>> GetLatest(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId, cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryHistory>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        LotteryHistory history = await _lotteryHistoryRepository.GetLatest(
            lotteryConfigId, cancellationToken);

        if (history is null)
        {
            return Result<LotteryHistory>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        return Result<LotteryHistory>.Success(history);
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Import(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId, cancellationToken);

        if (lotteryConfig is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryHistory> history = await _lotteryHistoryProvider.Import(lotteryConfig, cancellationToken);

        if (history.Count == 0)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        await _lotteryHistoryRepository.InsertRange(history, cancellationToken);

        return ResultEmpty.Success();
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<LotteryHistory>>> List(
        string lotteryConfigId,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId, cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<IReadOnlyList<LotteryHistory>>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryHistory> history = await _lotteryHistoryRepository.List(
            lotteryConfigId, cancellationToken);

        return Result<IReadOnlyList<LotteryHistory>>.Success(history);
    }

    /// <inheritdoc />
    public async Task<ResultEmpty> Update(
        LotteryHistory lotteryHistory,
        CancellationToken cancellationToken = default)
    {
        LotteryHistory existingHistory = await _lotteryHistoryRepository.GetByDraw(
            lotteryHistory.LotteryConfigId,
            lotteryHistory.Draw,
            cancellationToken);

        if (existingHistory is null)
        {
            return ResultEmpty.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        await _lotteryHistoryRepository.Update(lotteryHistory, cancellationToken);

        return ResultEmpty.Success();
    }
}
