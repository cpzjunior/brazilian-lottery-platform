
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services;

/// <summary>
/// Provides operations for optimizing lottery configuration parameters.
/// </summary>
public class LotteryOptimizationService : ILotteryOptimizationService
{
    private readonly IErrorInfoResolver _errorInfoResolver;
    private readonly ILotteryConfigRepository _lotteryConfigRepository;
    private readonly ILotteryHistoryRepository _lotteryHistoryRepository;

    /// <summary>
    /// Initializes a new instance of the LotteryOptimizationService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    /// <param name="lotteryHistoryRepository">The repository used to access lottery history.</param>
    public LotteryOptimizationService(
        IErrorInfoResolver errorInfoResolver,
        ILotteryConfigRepository lotteryConfigRepository,
        ILotteryHistoryRepository lotteryHistoryRepository)
    {
        _errorInfoResolver = errorInfoResolver ?? throw new ArgumentNullException(nameof(errorInfoResolver));
        _lotteryConfigRepository = lotteryConfigRepository ?? throw new ArgumentNullException(nameof(lotteryConfigRepository));
        _lotteryHistoryRepository = lotteryHistoryRepository ?? throw new ArgumentNullException(nameof(lotteryHistoryRepository));
    }

    /// <inheritdoc />
    public async Task<Result<LotteryConfig>> Optimize(
        string lotteryConfigId,
        LotteryOptimizationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.MaxIterations <= 0 ||
            request.GamesPerDraw <= 0 ||
            request.MinimumImprovement < 0 ||
            request.ConvergenceTolerance < 0 ||
            request.IntegerConvergenceTolerance < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "Optimization request contains invalid values.");
        }

        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId,
            cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryConfig>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryHistory> history =
            await _lotteryHistoryRepository.List(
                lotteryConfigId,
                cancellationToken);

        if (history.Count < 2)
        {
            return Result<LotteryConfig>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.Conflict.ToString()));
        }

        double currentScore = LotteryOptimizationHelper.Evaluate(
            lotteryConfig,
            history,
            request.GamesPerDraw,
            request.RandomSeed);

        for (int iteration = 0;
             iteration < request.MaxIterations;
             iteration++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            LotteryConfig iterationStart = Clone(lotteryConfig);

            double iterationStartScore = currentScore;

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig,
                history,
                request,
                x => x.RecentWindowSize,
                (x, value) => x.RecentWindowSize = value,
                1,
                int.MaxValue,
                currentScore,
                out currentScore,
                cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Lambda,
                (x, value) => x.Lambda = value,
                0, 1, 0.1, currentScore,
                out currentScore, cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Alpha,
                (x, value) => x.Alpha = value,
                0, 5, 0.1, currentScore,
                out currentScore, cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Beta,
                (x, value) => x.Beta = value,
                0, 5, 0.1, currentScore,
                out currentScore, cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Gamma,
                (x, value) => x.Gamma = value,
                0, 5, 0.1, currentScore,
                out currentScore, cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Delta,
                (x, value) => x.Delta = value,
                0, 5, 0.1, currentScore,
                out currentScore, cancellationToken);

            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.GapEpsilon,
                (x, value) => x.GapEpsilon = value,
                0.000001, 1, 0.1, currentScore,
                out currentScore, cancellationToken);

            int maximumBins = GetMaximumBins(lotteryConfig);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinBins,
                (x, value) => x.MinBins = value,
                1, maximumBins, currentScore,
                out currentScore, cancellationToken,
                x => x.MinBins <= x.MaxBins);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxBins,
                (x, value) => x.MaxBins = value,
                1, maximumBins, currentScore,
                out currentScore, cancellationToken,
                x => x.MaxBins >= x.MinBins);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinParity,
                (x, value) => x.MinParity = value,
                0, lotteryConfig.MinNumbersPerGame, currentScore,
                out currentScore, cancellationToken,
                x => x.MinParity <= x.MaxParity);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxParity,
                (x, value) => x.MaxParity = value,
                0, lotteryConfig.MinNumbersPerGame, currentScore,
                out currentScore, cancellationToken,
                x => x.MaxParity >= x.MinParity);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinRepetition,
                (x, value) => x.MinRepetition = value,
                0, lotteryConfig.MinNumbersPerGame, currentScore,
                out currentScore, cancellationToken,
                x => x.MinRepetition <= x.MaxRepetition);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxRepetition,
                (x, value) => x.MaxRepetition = value,
                0, lotteryConfig.MinNumbersPerGame, currentScore,
                out currentScore, cancellationToken,
                x => x.MaxRepetition >= x.MinRepetition);

            int minimumSum = Enumerable.Range(
                lotteryConfig.MinValue,
                lotteryConfig.MinNumbersPerGame).Sum();

            int maximumSum = Enumerable.Range(
                lotteryConfig.MaxValue - lotteryConfig.MinNumbersPerGame + 1,
                lotteryConfig.MinNumbersPerGame).Sum();

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinSum,
                (x, value) => x.MinSum = value,
                minimumSum, maximumSum, currentScore,
                out currentScore, cancellationToken,
                x => x.MinSum <= x.MaxSum);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxSum,
                (x, value) => x.MaxSum = value,
                minimumSum, maximumSum, currentScore,
                out currentScore, cancellationToken,
                x => x.MaxSum >= x.MinSum);

            cancellationToken.ThrowIfCancellationRequested();

            await _lotteryConfigRepository.Update(
                lotteryConfig,
                cancellationToken);

            double improvement = currentScore - iterationStartScore;

            double largestIntegerChange = GetLargestIntegerChange(
                iterationStart,
                lotteryConfig);

            double largestDecimalChange = GetLargestDecimalChange(
                iterationStart,
                lotteryConfig);

            bool converged =
                improvement < request.MinimumImprovement ||
                (largestIntegerChange <= request.IntegerConvergenceTolerance &&
                 largestDecimalChange <= request.ConvergenceTolerance);

            if (converged)
                break;
        }

        return Result<LotteryConfig>.Success(lotteryConfig);
    }

    /// <summary>
    /// Optimizes an integer parameter by testing neighboring values.
    /// </summary>
    /// <param name="config">The current configuration.</param>
    /// <param name="history">Historical lottery draws.</param>
    /// <param name="request">Optimization settings.</param>
    /// <param name="getter">Gets the parameter value.</param>
    /// <param name="setter">Sets the parameter value.</param>
    /// <param name="minimum">The minimum allowed value.</param>
    /// <param name="maximum">The maximum allowed value.</param>
    /// <param name="currentScore">The current evaluation score.</param>
    /// <param name="bestScore">The resulting best evaluation score.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="validator">An optional candidate validation function.</param>
    /// <returns>The configuration with the best parameter value.</returns>
    private static LotteryConfig OptimizeIntegerParameter(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        LotteryOptimizationRequest request,
        Func<LotteryConfig, int> getter,
        Action<LotteryConfig, int> setter,
        int minimum,
        int maximum,
        double currentScore,
        out double bestScore,
        CancellationToken cancellationToken,
        Func<LotteryConfig, bool> validator = null)
    {
        int currentValue = getter(config);
        int step = Math.Max(1, currentValue / 10);

        bestScore = currentScore;

        LotteryConfig bestConfig = config;

        int[] candidates =
        [
            Math.Max(minimum, currentValue - step),
            Math.Min(maximum, currentValue + step)
        ];

        foreach (int candidate in candidates.Distinct())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (candidate == currentValue)
                continue;

            LotteryConfig candidateConfig = Clone(config);
            setter(candidateConfig, candidate);

            if (validator is not null && !validator(candidateConfig))
                continue;

            double candidateScore = LotteryOptimizationHelper.Evaluate(
                candidateConfig,
                history,
                request.GamesPerDraw,
                request.RandomSeed);

            if (candidateScore >
                bestScore + request.MinimumImprovement)
            {
                bestScore = candidateScore;
                bestConfig = candidateConfig;
            }
        }

        return bestConfig;
    }

    /// <summary>
    /// Optimizes a decimal parameter by testing neighboring values.
    /// </summary>
    /// <param name="config">The current configuration.</param>
    /// <param name="history">Historical lottery draws.</param>
    /// <param name="request">Optimization settings.</param>
    /// <param name="getter">Gets the parameter value.</param>
    /// <param name="setter">Sets the parameter value.</param>
    /// <param name="minimum">The minimum allowed value.</param>
    /// <param name="maximum">The maximum allowed value.</param>
    /// <param name="step">The parameter variation step.</param>
    /// <param name="currentScore">The current evaluation score.</param>
    /// <param name="bestScore">The resulting best evaluation score.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration with the best parameter value.</returns>
    private static LotteryConfig OptimizeDoubleParameter(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        LotteryOptimizationRequest request,
        Func<LotteryConfig, double> getter,
        Action<LotteryConfig, double> setter,
        double minimum,
        double maximum,
        double step,
        double currentScore,
        out double bestScore,
        CancellationToken cancellationToken)
    {
        double currentValue = getter(config);

        bestScore = currentScore;

        LotteryConfig bestConfig = config;

        double[] candidates =
        [
            Math.Max(minimum, currentValue - step),
            Math.Min(maximum, currentValue + step)
        ];

        foreach (double candidate in candidates.Distinct())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (candidate == currentValue)
                continue;

            LotteryConfig candidateConfig = Clone(config);
            setter(candidateConfig, candidate);

            double candidateScore = LotteryOptimizationHelper.Evaluate(
                candidateConfig,
                history,
                request.GamesPerDraw,
                request.RandomSeed);

            if (candidateScore >
                bestScore + request.MinimumImprovement)
            {
                bestScore = candidateScore;
                bestConfig = candidateConfig;
            }
        }

        return bestConfig;
    }

    /// <summary>
    /// Creates an independent copy of a lottery configuration.
    /// </summary>
    /// <param name="config">The configuration to copy.</param>
    /// <returns>A new configuration containing the same values.</returns>
    private static LotteryConfig Clone(LotteryConfig config)
    {
        return new LotteryConfig
        {
            Id = config.Id,
            Name = config.Name,
            MinNumbersPerGame = config.MinNumbersPerGame,
            MaxNumbersPerGame = config.MaxNumbersPerGame,
            MinValue = config.MinValue,
            MaxValue = config.MaxValue,
            BasePrice = config.BasePrice,
            MinBins = config.MinBins,
            MaxBins = config.MaxBins,
            MinParity = config.MinParity,
            MaxParity = config.MaxParity,
            MinRepetition = config.MinRepetition,
            MaxRepetition = config.MaxRepetition,
            MinSum = config.MinSum,
            MaxSum = config.MaxSum,
            RecentWindowSize = config.RecentWindowSize,
            Lambda = config.Lambda,
            Alpha = config.Alpha,
            Beta = config.Beta,
            Gamma = config.Gamma,
            GapEpsilon = config.GapEpsilon,
            Delta = config.Delta
        };
    }

    /// <summary>
    /// Gets the maximum possible number of bins for the configured game size.
    /// </summary>
    /// <param name="config">The lottery configuration.</param>
    /// <returns>The maximum number of bins.</returns>
    private static int GetMaximumBins(LotteryConfig config)
    {
        int totalNumbers = config.MaxValue - config.MinValue + 1;

        int numberOfBins = totalNumbers / config.MinNumbersPerGame;

        return Math.Max(1, Math.Min(
            config.MinNumbersPerGame,
            numberOfBins));
    }

    /// <summary>
    /// Gets the largest integer parameter change between two configurations.
    /// </summary>
    /// <param name="original">The original configuration.</param>
    /// <param name="optimized">The optimized configuration.</param>
    /// <returns>The largest absolute integer difference.</returns>
    private static int GetLargestIntegerChange(
        LotteryConfig original,
        LotteryConfig optimized)
    {
        return new[]
        {
            Math.Abs(original.MinBins - optimized.MinBins),
            Math.Abs(original.MaxBins - optimized.MaxBins),
            Math.Abs(original.MinParity - optimized.MinParity),
            Math.Abs(original.MaxParity - optimized.MaxParity),
            Math.Abs(original.MinRepetition - optimized.MinRepetition),
            Math.Abs(original.MaxRepetition - optimized.MaxRepetition),
            Math.Abs(original.MinSum - optimized.MinSum),
            Math.Abs(original.MaxSum - optimized.MaxSum),
            Math.Abs(original.RecentWindowSize - optimized.RecentWindowSize)
        }.Max();
    }

    /// <summary>
    /// Gets the largest decimal parameter change between two configurations.
    /// </summary>
    /// <param name="original">The original configuration.</param>
    /// <param name="optimized">The optimized configuration.</param>
    /// <returns>The largest absolute decimal difference.</returns>
    private static double GetLargestDecimalChange(
        LotteryConfig original,
        LotteryConfig optimized)
    {
        return new[]
        {
            Math.Abs(original.Lambda - optimized.Lambda),
            Math.Abs(original.Alpha - optimized.Alpha),
            Math.Abs(original.Beta - optimized.Beta),
            Math.Abs(original.Gamma - optimized.Gamma),
            Math.Abs(original.Delta - optimized.Delta),
            Math.Abs(original.GapEpsilon - optimized.GapEpsilon)
        }.Max();
    }
}
