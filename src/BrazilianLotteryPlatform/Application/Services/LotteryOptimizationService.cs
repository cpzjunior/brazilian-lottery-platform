
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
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
    private readonly ILotteryHistoryProvider _lotteryHistoryProvider;

    /// <summary>
    /// Initializes a new instance of the LotteryOptimizationService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    /// <param name="lotteryHistoryRepository">The repository used to access lottery history.</param>
    /// <param name="lotteryHistoryProvider">The provider used to import lottery history.</param>
    public LotteryOptimizationService(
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

        LotteryConfig lotteryConfig =
            await _lotteryConfigRepository.GetById(
                lotteryConfigId,
                cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryConfig>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryHistory> history =
            await GetHistory(lotteryConfig, cancellationToken);

        if (history.Count < 2)
        {
            return Result<LotteryConfig>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.UnprocessableContent.ToString()));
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

            double iterationStartScore = currentScore;

            // 1. Recent window
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.RecentWindowSize,
                (x, value) => x.RecentWindowSize = value,
                _ => 1,
                _ => history.Count,
                [30, 10, 2, 1],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 2. Lambda
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Lambda,
                (x, value) => x.Lambda = value,
                0, 1,
                [0.1, 0.05, 0.01],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 3. Alpha
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Alpha,
                (x, value) => x.Alpha = value,
                0, 5,
                [0.5, 0.1, 0.01],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 4. Beta
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Beta,
                (x, value) => x.Beta = value,
                0, 5,
                [0.5, 0.1, 0.01],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 5. Gamma
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Gamma,
                (x, value) => x.Gamma = value,
                0, 5,
                [0.5, 0.1, 0.01],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 6. Delta
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.Delta,
                (x, value) => x.Delta = value,
                0, 5,
                [0.5, 0.1, 0.01],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 7. Gap epsilon
            lotteryConfig = OptimizeDoubleParameter(
                lotteryConfig, history, request,
                x => x.GapEpsilon,
                (x, value) => x.GapEpsilon = value,
                0.000001, 1,
                [0.1, 0.01, 0.001],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 8. Min bins
            int maximumBins = GetMaximumBins(lotteryConfig);

            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinBins,
                (x, value) => x.MinBins = value,
                _ => 1,
                _ => maximumBins,
                [5, 2, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MinBins <= x.MaxBins);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 9. Max bins
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxBins,
                (x, value) => x.MaxBins = value,
                _ => 1,
                _ => maximumBins,
                [5, 2, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MaxBins >= x.MinBins);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 10. Max parity
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxParity,
                (x, value) => x.MaxParity = value,
                _ => 0,
                x => x.MinNumbersPerGame,
                [2, 1],
                currentScore,
                out currentScore,
                cancellationToken);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 11. Min repetition
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinRepetition,
                (x, value) => x.MinRepetition = value,
                _ => 0,
                x => x.MinNumbersPerGame,
                [2, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MinRepetition <= x.MaxRepetition);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 12. Max repetition
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxRepetition,
                (x, value) => x.MaxRepetition = value,
                _ => 0,
                x => x.MinNumbersPerGame,
                [2, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MaxRepetition >= x.MinRepetition);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 13. Min sum
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MinSum,
                (x, value) => x.MinSum = value,
                GetMinimumSum,
                GetMaximumSum,
                [50, 10, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MinSum <= x.MaxSum);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            // 14. Max sum
            lotteryConfig = OptimizeIntegerParameter(
                lotteryConfig, history, request,
                x => x.MaxSum,
                (x, value) => x.MaxSum = value,
                GetMinimumSum,
                GetMaximumSum,
                [50, 10, 1],
                currentScore,
                out currentScore,
                cancellationToken,
                x => x.MaxSum >= x.MinSum);

            await SaveCheckpoint(lotteryConfig, cancellationToken);

            double improvement = currentScore - iterationStartScore;

            // Stop when the complete optimization cycle
            // no longer produces meaningful improvement.
            if (improvement <= request.MinimumImprovement)
                break;
        }

        return Result<LotteryConfig>.Success(lotteryConfig);
    }

    private async Task<IReadOnlyList<LotteryHistory>> GetHistory(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<LotteryHistory> history =
            await _lotteryHistoryRepository.List(
                lotteryConfig.Id,
                cancellationToken);

        if (history.Count > 0)
            return history;

        IReadOnlyList<LotteryHistory> importedHistory =
            await _lotteryHistoryProvider.Import(
                lotteryConfig,
                cancellationToken);

        if (importedHistory.Count == 0)
            return [];

        await _lotteryHistoryRepository.InsertRange(
            importedHistory,
            cancellationToken);

        return importedHistory;
    }

    /// <summary>
    /// Persists an optimization checkpoint.
    /// </summary>
    private Task SaveCheckpoint(
        LotteryConfig config,
        CancellationToken cancellationToken)
    {
        return _lotteryConfigRepository.Update(
            config,
            cancellationToken);
    }

    /// <summary>
    /// Optimizes an integer parameter using progressive coordinate search.
    /// </summary>
    private static LotteryConfig OptimizeIntegerParameter(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        LotteryOptimizationRequest request,
        Func<LotteryConfig, int> getter,
        Action<LotteryConfig, int> setter,
        Func<LotteryConfig, int> minimum,
        Func<LotteryConfig, int> maximum,
        int[] steps,
        double currentScore,
        out double bestScore,
        CancellationToken cancellationToken,
        Func<LotteryConfig, bool> validator = null)
    {
        bestScore = currentScore;

        foreach (int step in steps)
        {
            bool improved;

            do
            {
                cancellationToken.ThrowIfCancellationRequested();

                improved = false;

                int currentValue = getter(config);

                int lowerBound = minimum(config);
                int upperBound = Math.Max(
                    lowerBound,
                    maximum(config));

                int[] candidates =
                [
                    Math.Clamp(
                        currentValue - step,
                        lowerBound,
                        upperBound),

                    Math.Clamp(
                        currentValue + step,
                        lowerBound,
                        upperBound)
                ];

                LotteryConfig bestConfig = config;

                foreach (int candidate in candidates.Distinct())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (candidate == currentValue)
                        continue;

                    LotteryConfig candidateConfig = Clone(config);

                    setter(candidateConfig, candidate);

                    if (validator is not null &&
                        !validator(candidateConfig))
                        continue;

                    double candidateScore =
                        LotteryOptimizationHelper.Evaluate(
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

                if (bestScore > currentScore)
                {
                    config = bestConfig;
                    currentScore = bestScore;
                    improved = true;
                }

            } while (improved);
        }

        return config;
    }

    /// <summary>
    /// Optimizes a decimal parameter using progressive coordinate search.
    /// </summary>
    private static LotteryConfig OptimizeDoubleParameter(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        LotteryOptimizationRequest request,
        Func<LotteryConfig, double> getter,
        Action<LotteryConfig, double> setter,
        double minimum,
        double maximum,
        double[] steps,
        double currentScore,
        out double bestScore,
        CancellationToken cancellationToken)
    {
        bestScore = currentScore;

        foreach (double step in steps)
        {
            bool improved;

            do
            {
                cancellationToken.ThrowIfCancellationRequested();

                improved = false;

                double currentValue = getter(config);

                double[] candidates =
                [
                    Math.Clamp(
                        currentValue - step,
                        minimum,
                        maximum),

                    Math.Clamp(
                        currentValue + step,
                        minimum,
                        maximum)
                ];

                LotteryConfig bestConfig = config;

                foreach (double candidate in candidates.Distinct())
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    if (Math.Abs(candidate - currentValue) < 1e-12)
                        continue;

                    LotteryConfig candidateConfig = Clone(config);

                    setter(candidateConfig, candidate);

                    double candidateScore =
                        LotteryOptimizationHelper.Evaluate(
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

                if (bestScore > currentScore)
                {
                    config = bestConfig;
                    currentScore = bestScore;
                    improved = true;
                }

            } while (improved);
        }

        return config;
    }

    /// <summary>
    /// Gets the maximum possible number of bins.
    /// </summary>
    private static int GetMaximumBins(LotteryConfig config)
    {
        int totalNumbers =
            config.MaxValue - config.MinValue + 1;

        int numberOfBins =
            totalNumbers / config.MinNumbersPerGame;

        return Math.Max(
            1,
            Math.Min(
                config.MinNumbersPerGame,
                numberOfBins));
    }

    /// <summary>
    /// Gets the minimum possible sum.
    /// </summary>
    private static int GetMinimumSum(LotteryConfig config)
    {
        return Enumerable.Range(
            config.MinValue,
            config.MinNumbersPerGame).Sum();
    }

    /// <summary>
    /// Gets the maximum possible sum.
    /// </summary>
    private static int GetMaximumSum(LotteryConfig config)
    {
        return Enumerable.Range(
            config.MaxValue - config.MinNumbersPerGame + 1,
            config.MinNumbersPerGame).Sum();
    }

    /// <summary>
    /// Creates an independent copy of a lottery configuration.
    /// </summary>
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
}
