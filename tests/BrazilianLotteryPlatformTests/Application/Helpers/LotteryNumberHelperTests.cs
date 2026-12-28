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

    [Fact]
    public void GenerateLotteryNumbers_LimitsBothEvenAndOddCounts()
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

        foreach (HashSet<int> game in result)
        {
            int evenCount = game.Count(number => number % 2 == 0);
            int oddCount = game.Count - evenCount;

            Assert.InRange(evenCount, 1, config.MaxParity);
            Assert.InRange(oddCount, 1, config.MaxParity);
        }
    }

    [Theory]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(18)]
    [InlineData(19)]
    [InlineData(20)]
    public void GenerateLotteryNumbers_ForLotofacil_GeneratesEveryGameSize(int numbersPerGame)
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateLotofacilConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                CreateRandomHistory(config, drawSize: 15, seed: 1),
                CreateUniformScores(config),
                numberOfGames: 5,
                numbersPerGame: numbersPerGame,
                random: new Random(42));

        Assert.Equal(5, result.Count);
        Assert.All(result, game => Assert.Equal(numbersPerGame, game.Count));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(10)]
    [InlineData(14)]
    [InlineData(20)]
    public void GenerateLotteryNumbers_ForMegaSena_GeneratesEveryGameSize(int numbersPerGame)
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                CreateRandomHistory(config, drawSize: 6, seed: 2),
                CreateUniformScores(config),
                numberOfGames: 5,
                numbersPerGame: numbersPerGame,
                random: new Random(42));

        Assert.Equal(5, result.Count);
        Assert.All(result, game => Assert.Equal(numbersPerGame, game.Count));
    }

    [Theory]
    [InlineData(6, 5, 1)]
    [InlineData(9, 5, 2)]
    [InlineData(12, 3, 2)]
    public void GenerateLotteryNumbers_WithConcentratedScores_LimitsNumbersSharedByGames(
        int numbersPerGame,
        int numberOfGames,
        int expectedLimit)
    {
        LotteryConfig config = CreateOverlapConfig();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateConcentratedScores(config),
                numberOfGames: numberOfGames,
                numbersPerGame: numbersPerGame,
                random: new Random(42),
                limitOverlap: true);

        Assert.Equal(numberOfGames, result.Count);
        Assert.InRange(GetLargestOverlap(result), 0, expectedLimit);
    }

    [Fact]
    public void GenerateLotteryNumbers_WithPreviousGames_LimitsNumbersSharedWithThem()
    {
        LotteryConfig config = CreateOverlapConfig();
        HashSet<int> previousGame = Enumerable.Range(1, 12).ToHashSet();

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateConcentratedScores(config),
                numberOfGames: 1,
                numbersPerGame: 11,
                random: new Random(42),
                limitOverlap: true,
                previousGames: [previousGame]);

        HashSet<int> game = Assert.Single(result);
        Assert.InRange(game.Count(previousGame.Contains), 0, 2);
    }

    [Fact]
    public void GenerateLotteryNumbers_WithZeroMaxRepetition_SharesNoNumbers()
    {
        LotteryConfig config = CreateOverlapConfig();
        config.MaxRepetition = 0;

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateConcentratedScores(config),
                numberOfGames: 5,
                numbersPerGame: 6,
                random: new Random(42),
                limitOverlap: true);

        Assert.Equal(5, result.Count);
        Assert.Equal(0, GetLargestOverlap(result));
    }

    [Fact]
    public void GenerateLotteryNumbers_WithFixedNumbersInAllGames_DoesNotCountThemAsShared()
    {
        LotteryConfig config = CreateOverlapConfig();
        int[] fixedNumbers = [10, 25, 40];

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateConcentratedScores(config),
                numberOfGames: 5,
                numbersPerGame: 6,
                random: new Random(42),
                limitOverlap: true,
                fixedNumbers: fixedNumbers,
                fixedNumbersInAllGames: true);

        Assert.Equal(5, result.Count);
        Assert.All(result, game => Assert.Superset(fixedNumbers.ToHashSet(), game));
        Assert.InRange(
            GetLargestOverlap(result.Select(game => game.Except(fixedNumbers).ToHashSet()).ToList()),
            0,
            1);
    }

    [Fact]
    public void GenerateLotteryNumbers_WhenGamesDoNotFitTheLimit_RaisesItInsteadOfReturningFewer()
    {
        LotteryConfig config = CreateOverlapConfig();
        config.MaxRepetition = 0;

        // Only ten disjoint games of six numbers exist in a range of sixty.
        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                [],
                CreateConcentratedScores(config),
                numberOfGames: 15,
                numbersPerGame: 6,
                random: new Random(42),
                limitOverlap: true);

        Assert.Equal(15, result.Count);
        Assert.InRange(GetLargestOverlap(result), 1, 2);
    }

    [Fact]
    public void GenerateLotteryNumbers_ForLotofacil_LimitsNumbersSharedByGames()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateLotofacilConfig();
        config.MaxRepetition = 10;

        IReadOnlyList<HashSet<int>> result =
            LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                CreateRandomHistory(config, drawSize: 15, seed: 1),
                CreateUniformScores(config),
                numberOfGames: 10,
                random: new Random(42),
                limitOverlap: true);

        Assert.Equal(10, result.Count);
        Assert.InRange(GetLargestOverlap(result), 5, 10);
    }

    private static LotteryConfig CreateOverlapConfig()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        config.MinRepetition = 0;
        config.MaxRepetition = 1;

        return config;
    }

    private static NumberScore[] CreateConcentratedScores(LotteryConfig config)
    {
        return Enumerable.Range(config.MinValue, config.MaxValue - config.MinValue + 1)
            .Select(number => new NumberScore
            {
                Number = number,
                Score = Math.Pow(0.6, number * 7 % 60)
            })
            .ToArray();
    }

    private static int GetLargestOverlap(IReadOnlyList<HashSet<int>> games)
    {
        return games
            .SelectMany((game, index) => games
                .Skip(index + 1)
                .Select(other => game.Count(other.Contains)))
            .DefaultIfEmpty(0)
            .Max();
    }

    private static LotteryHistory[] CreateRandomHistory(LotteryConfig config, int drawSize, int seed)
    {
        Random random = new(seed);

        return Enumerable.Range(1, 50)
            .Select(draw => new LotteryHistory
            {
                LotteryConfigId = config.Id,
                Draw = draw,
                Numbers = Enumerable.Range(config.MinValue, config.MaxValue - config.MinValue + 1)
                    .OrderBy(_ => random.Next())
                    .Take(drawSize)
                    .ToHashSet()
            })
            .ToArray();
    }

    private static NumberScore[] CreateUniformScores(LotteryConfig config)
    {
        return Enumerable.Range(config.MinValue, config.MaxValue - config.MinValue + 1)
            .Select(number => new NumberScore
            {
                Number = number,
                Score = 1
            })
            .ToArray();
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
            RecentHalfLife = 10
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
