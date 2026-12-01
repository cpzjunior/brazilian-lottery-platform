using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryNumberHelperTests
{
    [Fact]
    public void GenerateLotteryNumbers_WithNonPositiveGameCount_ReturnsEmpty()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 0);

        Assert.Empty(result);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(7)]
    public void GenerateLotteryNumbers_WithInvalidNumbersPerGame_ReturnsEmpty(int numbersPerGame)
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 1,
                numbersPerGame: numbersPerGame);

        Assert.Empty(result);
    }

    [Fact]
    public void GenerateLotteryNumbers_WithTooFewScores_ReturnsEmpty()
    {
        LotteryConfig config = CreateConfig();
        NumberScore[] scores =
        [
            new NumberScore { Number = 1, Score = 1 },
            new NumberScore { Number = 2, Score = 1 }
        ];

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                scores,
                numberOfGames: 1,
                numbersPerGame: 3);

        Assert.Empty(result);
    }

    [Fact]
    public void GenerateLotteryNumbers_WithValidInput_ReturnsUniqueValidGames()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 5,
                numbersPerGame: 3,
                random: new Random(42));

        Assert.NotEmpty(result);
        Assert.True(result.Count <= 5);
        Assert.Equal(result.Count, result.Select(CreateGameKey).Distinct().Count());

        foreach (HashSet<int> game in result)
        {
            Assert.Equal(3, game.Count);
            Assert.All(game, number => Assert.InRange(number, 1, 6));

            int evenCount = game.Count(number => number % 2 == 0);
            Assert.InRange(evenCount, 0, config.MaxParity);
            Assert.InRange(game.Sum(), config.MinSum, config.MaxSum);
        }
    }

    [Fact]
    public void GenerateLotteryNumbers_WithFixedNumbers_IncludesThemInEveryGameWhenRequested()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 3,
                numbersPerGame: 3,
                random: new Random(42),
                fixedNumbers: [1, 61],
                fixedNumbersInAllGames: true);

        Assert.NotEmpty(result);
        Assert.All(result, game => Assert.Contains(1, game));
        Assert.All(result, game => Assert.DoesNotContain(61, game));
    }

    [Fact]
    public void GenerateLotteryNumbers_WithFixedNumbers_IncludesThemInAtLeastOneGameByDefault()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 3,
                numbersPerGame: 3,
                random: new Random(42),
                fixedNumbers: [1]);

        Assert.NotEmpty(result);
        Assert.Contains(result, game => game.Contains(1));
    }

    [Fact]
    public void GenerateLotteryNumbers_WithMoreFixedNumbersThanGameSize_ReturnsEmpty()
    {
        LotteryConfig config = CreateConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateScores(),
                numberOfGames: 1,
                numbersPerGame: 3,
                fixedNumbers: [1, 2, 3, 4]);

        Assert.Empty(result);
    }

    [Fact]
    public void GenerateLotteryNumbers_RespectsRepetitionLimit()
    {
        LotteryConfig config = CreateConfig();
        config.MaxRepetition = 0;
        LotteryHistory[] history =
        [
            CreateHistory(1, 1, 2, 3)
        ];

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                history,
                CreateScores(),
                numberOfGames: 3,
                numbersPerGame: 3,
                random: new Random(7));

        Assert.NotEmpty(result);

        foreach (HashSet<int> game in result)
        {
            Assert.DoesNotContain(game, number => number <= 3);
        }
    }

    [Fact]
    public void GenerateLotteryNumbers_FiltersScoresOutsideConfiguredRange()
    {
        LotteryConfig config = CreateConfig();
        NumberScore[] scores =
        [
            new NumberScore { Number = 1, Score = 1 },
            new NumberScore { Number = 99, Score = 100 }
        ];

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                scores,
                numberOfGames: 1,
                numbersPerGame: 3,
                random: new Random(11));

        Assert.Empty(result);
    }

    [Fact]
    public void GenerateLotteryNumbers_DeduplicatesScoresByNumber()
    {
        LotteryConfig config = CreateConfig();
        NumberScore[] scores =
        [
            new NumberScore { Number = 1, Score = 1 },
            new NumberScore { Number = 1, Score = 100 },
            new NumberScore { Number = 2, Score = 1 },
            new NumberScore { Number = 3, Score = 1 }
        ];

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                scores,
                numberOfGames: 1,
                numbersPerGame: 3,
                random: new Random(13));

        Assert.Single(result);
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
            MinBins = 1,
            MaxBins = 2,
            MaxParity = 2,
            MinRepetition = 0,
            MaxRepetition = 3,
            MinSum = 6,
            MaxSum = 15,
            RecentWindowSize = 10
        };
    }

    private static NumberScore[] CreateScores()
    {
        return Enumerable.Range(1, 6)
            .Select(number => new NumberScore
            {
                Number = number,
                Score = number
            })
            .ToArray();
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

    private static string CreateGameKey(HashSet<int> game)
    {
        return string.Join(",", game.Order());
    }
}
