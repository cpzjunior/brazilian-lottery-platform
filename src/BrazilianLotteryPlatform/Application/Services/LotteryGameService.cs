
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Contracts.Responses;
using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Application.Services;

/// <summary>
/// Provides operations for generating lottery games and distributing budgets.
/// </summary>
public class LotteryGameService : ILotteryGameService
{
    private readonly IErrorInfoResolver _errorInfoResolver;
    private readonly ILotteryConfigRepository _lotteryConfigRepository;
    private readonly ILotteryHistoryRepository _lotteryHistoryRepository;
    private readonly ILotteryHistoryProvider _lotteryHistoryProvider;

    /// <summary>
    /// Initializes a new instance of the LotteryGameService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    /// <param name="lotteryHistoryRepository">The repository used to access lottery history.</param>
    /// <param name="lotteryHistoryProvider">The provider used to import lottery history.</param>
    public LotteryGameService(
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
    public async Task<Result<LotteryBudgetDistribution>> DistributeBudget(
        string lotteryConfigId,
        decimal budget,
        CancellationToken cancellationToken = default)
    {
        if (budget <= 0)
        {
            return Result<LotteryBudgetDistribution>.Success(
                new LotteryBudgetDistribution
                {
                    Budget = budget
                });
        }

        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId,
            cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryBudgetDistribution>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryTicketPrice> prices =
            LotteryTicketPriceHelper.GeneratePrices(
                lotteryConfig.MinNumbersPerGame,
                lotteryConfig.MaxNumbersPerGame,
                lotteryConfig.BasePrice);

        decimal remainingBudget = budget;
        decimal totalCost = 0;
        int totalTickets = 0;

        List<LotteryBudgetDistributionItem> distribution = [];

        foreach (LotteryTicketPrice price in prices.OrderByDescending(x => x.Numbers))
        {
            int quantity = (int)(remainingBudget / price.Price);

            if (quantity == 0)
                continue;

            decimal subtotal = quantity * price.Price;

            distribution.Add(new LotteryBudgetDistributionItem
            {
                Numbers = price.Numbers,
                UnitPrice = price.Price,
                Quantity = quantity,
                Subtotal = subtotal
            });

            totalTickets += quantity;
            totalCost += subtotal;
            remainingBudget -= subtotal;
        }

        return Result<LotteryBudgetDistribution>.Success(
            new LotteryBudgetDistribution
            {
                Budget = budget,
                TotalCost = totalCost,
                RemainingBudget = remainingBudget,
                TotalTickets = totalTickets,
                Distribution = distribution
            });
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<LotteryGameResponse>>> Generate(
        string lotteryConfigId,
        IReadOnlyList<LotteryGameRequest> requests,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId,
            cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<IReadOnlyList<LotteryGameResponse>>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        IReadOnlyList<LotteryGameResponse> games = await GenerateGames(
            lotteryConfig,
            requests,
            cancellationToken);

        return Result<IReadOnlyList<LotteryGameResponse>>.Success(games);
    }

    /// <inheritdoc />
    public async Task<Result<LotteryBudgetGameResultResponse>> GenerateByBudget(
        string lotteryConfigId,
        LotteryBudgetGameRequest request,
        CancellationToken cancellationToken = default)
    {
        LotteryConfig lotteryConfig = await _lotteryConfigRepository.GetById(
            lotteryConfigId,
            cancellationToken);

        if (lotteryConfig is null)
        {
            return Result<LotteryBudgetGameResultResponse>.Failure(
                _errorInfoResolver.Resolve(ErrorCode.NotFound.ToString()));
        }

        Result<LotteryBudgetDistribution> distributionResult =
            await DistributeBudget(
                lotteryConfigId,
                request.Budget,
                cancellationToken);

        if (!distributionResult.IsSuccess)
        {
            return Result<LotteryBudgetGameResultResponse>.Failure(
                distributionResult.Error!);
        }

        LotteryBudgetDistribution distribution = distributionResult.Value!;

        IReadOnlyList<LotteryGameRequest> requests = distribution.Distribution
            .Select(item => new LotteryGameRequest
            {
                Numbers = item.Numbers,
                Quantity = item.Quantity,
                FixedNumbers = request.FixedNumbers,
                FixedNumbersInAllGames = request.FixedNumbersInAllGames
            })
            .ToList();

        IReadOnlyList<LotteryGameResponse> games = await GenerateGames(
            lotteryConfig,
            requests,
            cancellationToken);

        return Result<LotteryBudgetGameResultResponse>.Success(
            new LotteryBudgetGameResultResponse
            {
                Distribution = distribution,
                Games = games
            });
    }

    /// <summary>
    /// Generates lottery games using historical frequency and scoring data.
    /// </summary>
    /// <param name="lotteryConfig">The lottery configuration.</param>
    /// <param name="requests">The requested game groups.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated lottery games.</returns>
    private async Task<IReadOnlyList<LotteryGameResponse>> GenerateGames(
        LotteryConfig lotteryConfig,
        IReadOnlyList<LotteryGameRequest> requests,
        CancellationToken cancellationToken)
    {
        List<LotteryGameRequest> validRequests = requests
            .Where(request =>
                request.Quantity > 0 &&
                request.Numbers >= lotteryConfig.MinNumbersPerGame &&
                request.Numbers <= lotteryConfig.MaxNumbersPerGame)
            .ToList();

        if (validRequests.Count == 0)
            return [];

        IReadOnlyList<LotteryHistory> history =
            await GetHistory(lotteryConfig, cancellationToken);

        if (history.Count == 0)
            return [];

        IReadOnlyList<FrequencyData> frequencies =
            LotteryFrequencyHelper.CalculateFrequencies(
                lotteryConfig,
                history);

        IReadOnlyList<NumberScore> scores =
            LotteryScoreHelper.CalculateScores(
                lotteryConfig,
                frequencies);

        List<HashSet<int>> games = [];

        foreach (LotteryGameRequest request in validRequests)
        {
            IReadOnlyList<HashSet<int>> generatedGames =
                LotteryNumberHelper.GenerateLotteryNumbers(
                    lotteryConfig,
                    history,
                    scores,
                    request.Quantity,
                    request.Numbers,
                    fixedNumbers: request.FixedNumbers,
                    fixedNumbersInAllGames: request.FixedNumbersInAllGames,
                    previousGames: games,
                    limitOverlap: true);

            games.AddRange(generatedGames);
        }

        return games
            .Select(numbers => new LotteryGameResponse
            {
                Numbers = numbers.Order().ToList()
            })
            .ToList();
    }

    /// <summary>
    /// Retrieves lottery history and imports it when no records are available.
    /// </summary>
    /// <param name="lotteryConfig">The lottery configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The available lottery history.</returns>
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
}
