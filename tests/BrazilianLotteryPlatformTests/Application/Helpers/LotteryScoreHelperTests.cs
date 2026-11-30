using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryScoreHelperTests
{
    [Fact]
    public void CalculateScores_WithEmptyFrequencyList_ReturnsEmpty()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<NumberScore> result =
            LotteryScoreHelper.CalculateScores(config, []);

        Assert.Empty(result);
    }

    [Fact]
    public void CalculateScores_WithSingleFrequency_ReturnsPositiveFiniteScore()
    {
        LotteryConfig config = CreateConfig();
        FrequencyData[] frequencies =
        [
            new FrequencyData
            {
                Number = 1,
                GlobalFrequency = 0.5,
                LocalFrequency = 0.5,
                CurrentGap = 2,
                AverageGap = 4,
                ConditionalProbability = 0.5,
                MarkovProbability = 0.5
            }
        ];

        IReadOnlyList<NumberScore> result =
            LotteryScoreHelper.CalculateScores(config, frequencies);

        NumberScore score = Assert.Single(result);
        Assert.Equal(1, score.Number);
        Assert.True(double.IsFinite(score.Score));
        Assert.True(score.Score > 0);
        Assert.Equal(score.Score, Math.Round(score.Score, 8));
    }

    [Fact]
    public void CalculateScores_ReturnsScoresSortedDescending()
    {
        LotteryConfig config = CreateConfig();
        FrequencyData[] frequencies =
        [
            CreateFrequency(1, 0.1, 0.1),
            CreateFrequency(2, 0.8, 0.9),
            CreateFrequency(3, 0.4, 0.3)
        ];

        IReadOnlyList<NumberScore> result =
            LotteryScoreHelper.CalculateScores(config, frequencies);

        Assert.Equal(3, result.Count);
        Assert.True(result.SequenceEqual(
            result.OrderByDescending(item => item.Score)));
        Assert.All(result, item =>
        {
            Assert.True(double.IsFinite(item.Score));
            Assert.True(item.Score >= 0);
        });
    }

    [Fact]
    public void CalculateScores_WithZeroAverageGap_DoesNotThrow()
    {
        LotteryConfig config = CreateConfig();
        FrequencyData[] frequencies =
        [
            CreateFrequency(1, 0.5, 0.5),
            CreateFrequency(2, 0.5, 0.5)
        ];

        IReadOnlyList<NumberScore> result =
            LotteryScoreHelper.CalculateScores(config, frequencies);

        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.True(double.IsFinite(item.Score)));
    }

    [Fact]
    public void CalculateScores_WithInvalidProbabilityAndGapValues_ReturnsFiniteScores()
    {
        LotteryConfig config = CreateConfig();
        FrequencyData[] frequencies =
        [
            new FrequencyData
            {
                Number = 1,
                GlobalFrequency = double.NaN,
                LocalFrequency = double.NaN,
                CurrentGap = -5,
                AverageGap = -2,
                ConditionalProbability = -1,
                MarkovProbability = -1
            }
        ];

        IReadOnlyList<NumberScore> result =
            LotteryScoreHelper.CalculateScores(config, frequencies);

        NumberScore score = Assert.Single(result);
        Assert.True(double.IsFinite(score.Score));
    }

    private static LotteryConfig CreateConfig()
    {
        return new LotteryConfig
        {
            Id = "test",
            Name = "Test",
            MinNumbersPerGame = 3,
            MaxNumbersPerGame = 6,
            MinValue = 1,
            MaxValue = 6,
            BasePrice = 1,
            Lambda = 0.5,
            Alpha = 1.2,
            Beta = 1,
            Gamma = 1,
            GapEpsilon = 1,
            Delta = 1
        };
    }

    private static FrequencyData CreateFrequency(
        int number,
        double globalFrequency,
        double localFrequency)
    {
        return new FrequencyData
        {
            Number = number,
            GlobalFrequency = globalFrequency,
            LocalFrequency = localFrequency,
            CurrentGap = number,
            AverageGap = 3,
            ConditionalProbability = 0.5,
            MarkovProbability = 0.5
        };
    }
}
