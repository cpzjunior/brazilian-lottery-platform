
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.ValueObjects;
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
}
