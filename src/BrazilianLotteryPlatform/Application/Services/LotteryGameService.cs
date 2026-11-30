
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Contracts.Responses;
using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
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

    /// <summary>
    /// Initializes a new instance of the LotteryGameService class.
    /// </summary>
    /// <param name="errorInfoResolver">The resolver used to resolve application errors.</param>
    /// <param name="lotteryConfigRepository">The repository used to access lottery configurations.</param>
    public LotteryGameService(
        IErrorInfoResolver errorInfoResolver,
        ILotteryConfigRepository lotteryConfigRepository)
    {
        _errorInfoResolver = errorInfoResolver;
        _lotteryConfigRepository = lotteryConfigRepository;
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
            {
                continue;
            }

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

        IReadOnlyList<LotteryGameResponse> games = GenerateGames(
            lotteryConfig,
            requests);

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
                Quantity = item.Quantity
            })
            .ToList();

        IReadOnlyList<LotteryGameResponse> games = GenerateGames(
            lotteryConfig,
            requests);

        return Result<LotteryBudgetGameResultResponse>.Success(
            new LotteryBudgetGameResultResponse
            {
                Distribution = distribution,
                Games = games
            });
    }

    /// <summary>
    /// Generates lottery games for the specified requests.
    /// </summary>
    /// <param name="lotteryConfig">The lottery configuration.</param>
    /// <param name="requests">The requested game groups.</param>
    /// <returns>The generated lottery games.</returns>
    private static IReadOnlyList<LotteryGameResponse> GenerateGames(
        LotteryConfig lotteryConfig,
        IReadOnlyList<LotteryGameRequest> requests)
    {
        List<LotteryGameResponse> games = [];

        foreach (LotteryGameRequest request in requests)
        {
            for (int i = 0; i < request.Quantity; i++)
            {
                List<int> numbers = Enumerable
                    .Range(lotteryConfig.MinValue,
                        lotteryConfig.MaxValue - lotteryConfig.MinValue + 1)
                    .ToList();

                for (int j = 0; j < request.Numbers; j++)
                {
                    int randomIndex = Random.Shared.Next(j, numbers.Count);

                    (numbers[j], numbers[randomIndex]) =
                        (numbers[randomIndex], numbers[j]);
                }

                games.Add(new LotteryGameResponse
                {
                    Numbers = numbers
                        .Take(request.Numbers)
                        .Order()
                        .ToList()
                });
            }
        }

        return games;
    }
}
