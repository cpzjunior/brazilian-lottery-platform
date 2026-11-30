using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Domain.Entities;
using System.Linq;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryOptimizationHelperTests
{
    [Fact]
    public void Evaluate_WithEmptyHistory_ReturnsZero()
    {
        double result = LotteryOptimizationHelper.Evaluate(
            CreateConfig(),
            [],
            gamesPerDraw: 5,
            randomSeed: 42);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Evaluate_WithSingleHistoryDraw_ReturnsZero()
    {
        LotteryHistory[] history =
        [
            CreateHistory(1, 1, 2, 3)
        ];

        double result = LotteryOptimizationHelper.Evaluate(
            CreateConfig(),
            history,
            gamesPerDraw: 5,
            randomSeed: 42);

        Assert.Equal(0, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Evaluate_WithNonPositiveGamesPerDraw_ReturnsZero(int gamesPerDraw)
    {
        LotteryHistory[] history =
        [
            CreateHistory(1, 1, 2, 3),
            CreateHistory(2, 2, 3, 4)
        ];

        double result = LotteryOptimizationHelper.Evaluate(
            CreateConfig(),
            history,
            gamesPerDraw,
            randomSeed: 42);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Evaluate_WhenGeneratedGamesCannotMatchValidation_ReturnsZero()
    {
        LotteryConfig config = CreateConfig();
        config.MinSum = 100;
        config.MaxSum = 100;
        LotteryHistory[] history =
        [
            CreateHistory(1, 1, 2, 3),
            CreateHistory(2, 2, 3, 4)
        ];

        double result = LotteryOptimizationHelper.Evaluate(
            config,
            history,
            gamesPerDraw: 5,
            randomSeed: 42);

        Assert.Equal(0, result);
    }

    [Fact]
    public void Evaluate_WithValidHistory_ReturnsAverageBetweenZeroAndGameSize()
    {
        LotteryHistory[] history =
        [
            CreateHistory(2, 2, 3, 4),
            CreateHistory(1, 1, 2, 3)
        ];

        double result = LotteryOptimizationHelper.Evaluate(
            CreateConfig(),
            history,
            gamesPerDraw: 5,
            randomSeed: 42);

        Assert.True(double.IsFinite(result));
        Assert.InRange(result, 0, CreateConfig().MinNumbersPerGame);
    }

    [Fact]
    public void Evaluate_WithSameInputs_ReturnsSameResult()
    {
        LotteryHistory[] history =
        [
            CreateHistory(1, 1, 2, 3),
            CreateHistory(2, 2, 3, 4),
            CreateHistory(3, 3, 4, 5)
        ];

        LotteryConfig config = CreateConfig();

        double first = LotteryOptimizationHelper.Evaluate(
            config,
            history,
            gamesPerDraw: 5,
            randomSeed: 123);

        double second = LotteryOptimizationHelper.Evaluate(
            config,
            history,
            gamesPerDraw: 5,
            randomSeed: 123);

        Assert.Equal(first, second);
    }

    private static LotteryConfig CreateConfig()
    {
        return new LotteryConfig
        {
            Id = "test",
            Name = "Test",
            MinNumbersPerGame = 3,
            MaxNumbersPerGame = 3,
            MinValue = 1,
            MaxValue = 6,
            BasePrice = 1,
            MinBins = 1,
            MaxBins = 2,
            MinParity = 1,
            MaxParity = 2,
            MinRepetition = 0,
            MaxRepetition = 3,
            MinSum = 6,
            MaxSum = 15,
            RecentWindowSize = 10,
            Lambda = 0.5,
            Alpha = 1.2,
            Beta = 1,
            Gamma = 1,
            GapEpsilon = 1,
            Delta = 1
        };
    }

    private static LotteryHistory CreateHistory(int draw, params int[] numbers)
    {
        return new LotteryHistory
        {
            LotteryConfigId = "test",
            Draw = draw,
            Numbers = numbers.ToHashSet()
        };
    }
}
