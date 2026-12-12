using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryFilterHelperTests
{
    [Fact]
    public void GetBinCount_ForMegaSena_KeepsRangeDividedByGameSize()
    {
        Assert.Equal(10, LotteryFilterHelper.GetBinCount(CreateMegaSenaConfig()));
    }

    [Fact]
    public void GetBinCount_ForLotofacil_UsesSquareRootOfRange()
    {
        Assert.Equal(5, LotteryFilterHelper.GetBinCount(CreateLotofacilConfig()));
    }

    [Fact]
    public void CreateFilter_ForBaseGameSize_ReturnsConfiguredLimits()
    {
        LotteryConfig config = CreateMegaSenaConfig();

        LotteryGameFilter filter = LotteryFilterHelper.CreateFilter(config, config.MinNumbersPerGame);

        Assert.Equal(config.MinSum, filter.MinSum);
        Assert.Equal(config.MaxSum, filter.MaxSum);
        Assert.Equal(config.MinRepetition, filter.MinRepetition);
        Assert.Equal(config.MaxRepetition, filter.MaxRepetition);
        Assert.Equal(config.MinBins, filter.MinBins);
        Assert.Equal(config.MaxBins, filter.MaxBins);
        Assert.Equal(config.MaxParity, filter.MaxParity);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(20)]
    public void CreateFilter_ForLargerGames_ShiftsSumRangeUpwards(int gameSize)
    {
        LotteryConfig config = CreateMegaSenaConfig();

        LotteryGameFilter filter = LotteryFilterHelper.CreateFilter(config, gameSize);

        Assert.True(filter.MinSum > config.MinSum);
        Assert.True(filter.MaxSum > config.MaxSum);
        Assert.True(filter.MinSum <= filter.MaxSum);
    }

    [Theory]
    [InlineData(6)]
    [InlineData(12)]
    [InlineData(20)]
    public void CreateFilter_ForMegaSena_ReturnsFeasibleLimits(int gameSize)
    {
        AssertFeasible(CreateMegaSenaConfig(), gameSize, drawSize: 6);
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(18)]
    [InlineData(20)]
    public void CreateFilter_ForLotofacil_ReturnsFeasibleLimits(int gameSize)
    {
        AssertFeasible(CreateLotofacilConfig(), gameSize, drawSize: 15);
    }

    private static void AssertFeasible(LotteryConfig config, int gameSize, int drawSize)
    {
        int rangeSize = config.MaxValue - config.MinValue + 1;

        LotteryGameFilter filter = LotteryFilterHelper.CreateFilter(config, gameSize);

        Assert.InRange(filter.MinRepetition, Math.Max(0, gameSize + drawSize - rangeSize), filter.MaxRepetition);
        Assert.InRange(filter.MaxRepetition, filter.MinRepetition, Math.Min(gameSize, drawSize));
        Assert.InRange(filter.MinBins, 1, filter.MaxBins);
        Assert.InRange(filter.MaxBins, filter.MinBins, Math.Min(gameSize, filter.BinCount));
        Assert.InRange(filter.MaxParity, (gameSize + 1) / 2, gameSize);
        Assert.True(filter.MinSum <= filter.MaxSum);
    }

    internal static LotteryConfig CreateMegaSenaConfig()
    {
        return new LotteryConfig
        {
            Id = "mega-sena",
            Name = "Mega-Sena",
            MinNumbersPerGame = 6,
            MaxNumbersPerGame = 20,
            MinValue = 1,
            MaxValue = 60,
            BasePrice = 6.00m,
            MinBins = 4,
            MaxBins = 5,
            MaxParity = 4,
            MinRepetition = 0,
            MaxRepetition = 1,
            MinSum = 130,
            MaxSum = 236,
            RecentWindowSize = 300,
            Lambda = 0.75,
            Alpha = 1.5,
            Beta = 1.4,
            Gamma = 1.25,
            GapEpsilon = 1.2,
            Delta = 1
        };
    }

    internal static LotteryConfig CreateLotofacilConfig()
    {
        return new LotteryConfig
        {
            Id = "lotofacil",
            Name = "Loto Facil",
            MinNumbersPerGame = 15,
            MaxNumbersPerGame = 20,
            MinValue = 1,
            MaxValue = 25,
            BasePrice = 3.50m,
            MinBins = 5,
            MaxBins = 5,
            MaxParity = 9,
            MinRepetition = 8,
            MaxRepetition = 10,
            MinSum = 170,
            MaxSum = 220,
            RecentWindowSize = 300,
            Lambda = 0.65,
            Alpha = 1.50,
            Beta = 0.90,
            Gamma = 1.80,
            GapEpsilon = 1.25,
            Delta = 1.00
        };
    }
}
