using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryFrequencyHelperTests
{
    [Fact]
    public void CalculateFrequencies_WithInvalidRange_ReturnsEmpty()
    {
        LotteryConfig config = CreateConfig(minValue: 5, maxValue: 4);

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, []);

        Assert.Empty(result);
    }

    [Fact]
    public void CalculateFrequencies_WithEmptyHistory_ReturnsZeroedRange()
    {
        LotteryConfig config = CreateConfig(minValue: 1, maxValue: 3);

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, []);

        Assert.Collection(
            result,
            item =>
            {
                Assert.Equal(1, item.Number);
                Assert.Equal(0, item.GlobalFrequency);
                Assert.Equal(0, item.LocalFrequency);
                Assert.Equal(0, item.CurrentGap);
                Assert.Equal(0, item.AverageGap);
                Assert.Equal(0.5, item.ConditionalProbability);
            },
            item =>
            {
                Assert.Equal(2, item.Number);
                Assert.Equal(0, item.GlobalFrequency);
                Assert.Equal(0, item.LocalFrequency);
            },
            item =>
            {
                Assert.Equal(3, item.Number);
                Assert.Equal(0, item.GlobalFrequency);
                Assert.Equal(0, item.LocalFrequency);
            });
    }

    [Fact]
    public void CalculateFrequencies_WithHistory_CalculatesGlobalAndLocalFrequency()
    {
        LotteryConfig config = CreateConfig(minValue: 1, maxValue: 4);
        LotteryHistory[] history =
        [
            CreateHistory(2, 1, 2, 3),
            CreateHistory(1, 2, 3, 4)
        ];

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, history);

        // Half-life 10: the older draw weighs 0.5^(1/10) of the newer one.
        double olderWeight = System.Math.Pow(0.5, 1.0 / 10);

        FrequencyData number1 = result.Single(item => item.Number == 1);
        Assert.Equal(0.5, number1.GlobalFrequency);
        Assert.Equal(1 / (1 + olderWeight), number1.LocalFrequency, 12);
        Assert.Equal(0, number1.CurrentGap);

        FrequencyData number4 = result.Single(item => item.Number == 4);
        Assert.Equal(0.5, number4.GlobalFrequency);
        Assert.Equal(olderWeight / (1 + olderWeight), number4.LocalFrequency, 12);
        Assert.Equal(1, number4.AverageGap);
    }

    [Fact]
    public void CalculateFrequencies_WithLastContest_FiltersOlderDraws()
    {
        LotteryConfig config = CreateConfig(minValue: 1, maxValue: 3);
        LotteryHistory[] history =
        [
            CreateHistory(3, 1, 2, 3),
            CreateHistory(2, 1, 2),
            CreateHistory(1, 1)
        ];

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, history, lastContest: 2);

        FrequencyData number3 = result.Single(item => item.Number == 3);
        Assert.Equal(0, number3.GlobalFrequency);
    }

    [Fact]
    public void CalculateFrequencies_WithHalfLife_HalvesWeightPerHalfLife()
    {
        LotteryConfig config = CreateConfig(minValue: 1, maxValue: 3);
        config.RecentHalfLife = 1;
        LotteryHistory[] history =
        [
            CreateHistory(3, 1),
            CreateHistory(2, 2),
            CreateHistory(1, 3)
        ];

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, history);

        // Weights 1, 0.5 and 0.25 from the newest draw back; they sum to 1.75.
        Assert.Equal(1 / 1.75, result.Single(item => item.Number == 1).LocalFrequency, 12);
        Assert.Equal(0.5 / 1.75, result.Single(item => item.Number == 2).LocalFrequency, 12);
        Assert.Equal(0.25 / 1.75, result.Single(item => item.Number == 3).LocalFrequency, 12);
        Assert.Equal(1, result.Sum(item => item.LocalFrequency), 12);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void CalculateFrequencies_WithoutPositiveHalfLife_ReturnsZeroLocalFrequency(int halfLife)
    {
        LotteryConfig config = CreateConfig(minValue: 1, maxValue: 3);
        config.RecentHalfLife = halfLife;
        LotteryHistory[] history =
        [
            CreateHistory(2, 1, 2),
            CreateHistory(1, 3)
        ];

        IReadOnlyList<FrequencyData> result =
            LotteryFrequencyHelper.CalculateFrequencies(config, history);

        Assert.All(result, item => Assert.Equal(0, item.LocalFrequency));
    }

    private static LotteryConfig CreateConfig(int minValue, int maxValue)
    {
        return new LotteryConfig
        {
            Id = "test",
            Name = "Test",
            MinNumbersPerGame = 3,
            MaxNumbersPerGame = 3,
            MinValue = minValue,
            MaxValue = maxValue,
            BasePrice = 1,
            MinBins = 1,
            MaxBins = 3,
            MaxParity = 3,
            MinRepetition = 0,
            MaxRepetition = 3,
            MinSum = 1,
            MaxSum = 100,
            RecentHalfLife = 10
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
