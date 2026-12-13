using BrazilianLotteryPlatform.Application.Helpers;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.Helpers;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Helpers;

public class LotteryEvaluationCacheTests
{
    [Theory]
    [InlineData(0, 300)]
    [InlineData(1, 300)]
    [InlineData(2, 1)]
    [InlineData(57, 10)]
    [InlineData(150, 300)]
    [InlineData(300, 0)]
    [InlineData(300, -1)]
    [InlineData(300, 5000)]
    public void GetFrequencies_MatchesFrequencyHelper(int count, int recentHalfLife)
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        config.RecentHalfLife = recentHalfLife;
        List<LotteryHistory> history = CreateRandomHistory(config, 300, drawSize: 6, seed: 3);

        LotteryEvaluationCache cache = new(config, Shuffle(history, seed: 4));

        IReadOnlyList<FrequencyData> expected = LotteryFrequencyHelper.CalculateFrequencies(
            config,
            history.Take(count));

        IReadOnlyList<FrequencyData> actual = cache.GetFrequencies(count, recentHalfLife);

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void GetHistory_ReturnsFirstDrawsMostRecentFirst()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        List<LotteryHistory> history = CreateRandomHistory(config, 10, drawSize: 6, seed: 5);

        LotteryEvaluationCache cache = new(config, Shuffle(history, seed: 6));

        IReadOnlyList<LotteryHistory> result = cache.GetHistory(4);

        Assert.Equal(new[] { 4, 3, 2, 1 }, result.Select(draw => draw.Draw));
        Assert.Equal(1, cache.GetDraw(0).Draw);
    }

    [Theory]
    [InlineData(6, 3)]
    [InlineData(6, 1)]
    public void Evaluate_WithCache_MatchesHistoricalSimulation(int gamesPerDraw, int recentHalfLife)
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        config.RecentHalfLife = recentHalfLife;
        List<LotteryHistory> history = CreateRandomHistory(config, 60, drawSize: 6, seed: 7);

        double expected = EvaluateWithoutCache(config, history, gamesPerDraw, randomSeed: 42);

        double fromHistory = LotteryOptimizationHelper.Evaluate(config, history, gamesPerDraw, randomSeed: 42);
        double fromCache = LotteryOptimizationHelper.Evaluate(
            config,
            new LotteryEvaluationCache(config, history),
            gamesPerDraw,
            randomSeed: 42);

        Assert.True(expected > 0);
        Assert.Equal(expected, fromHistory);
        Assert.Equal(expected, fromCache);
    }

    [Fact]
    public void GetFrequencies_ForSeveralHalfLives_KeepsEachOneSeparate()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        List<LotteryHistory> history = CreateRandomHistory(config, 50, drawSize: 6, seed: 10);
        LotteryEvaluationCache cache = new(config, history);

        foreach (int halfLife in new[] { 5, 40, 5 })
        {
            config.RecentHalfLife = halfLife;

            Assert.Equal(
                LotteryFrequencyHelper.CalculateFrequencies(config, history),
                cache.GetFrequencies(history.Count, halfLife));
        }
    }

    [Fact]
    public void Evaluate_OnRanges_AddsUpToWholeHistory()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        List<LotteryHistory> history = CreateRandomHistory(config, 40, drawSize: 6, seed: 11);
        LotteryEvaluationCache cache = new(config, history);
        const int split = 25;

        double whole = LotteryOptimizationHelper.Evaluate(config, cache, 3, 42);
        double older = LotteryOptimizationHelper.Evaluate(config, cache, 3, 42, 1, split);
        double recent = LotteryOptimizationHelper.Evaluate(config, cache, 3, 42, split, history.Count);

        // The whole history is the games-weighted mean of its two ranges.
        Assert.Equal(whole, LotteryOptimizationHelper.Evaluate(config, cache, 3, 42, 1, history.Count));
        Assert.InRange(whole, System.Math.Min(older, recent), System.Math.Max(older, recent));
        Assert.NotEqual(older, recent);
        Assert.Equal(0, LotteryOptimizationHelper.Evaluate(config, cache, 3, 42, split, split));
    }

    [Fact]
    public void OptimizationEvaluator_OnRange_CountsOnlyItsTargets()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        List<LotteryHistory> history = CreateRandomHistory(config, 30, drawSize: 6, seed: 12);
        LotteryEvaluationCache cache = new(config, history);

        LotteryOptimizationEvaluator tuning = new(cache, 2, 42, 1, 20);
        LotteryOptimizationEvaluator validation = new(cache, 2, 42, 20, history.Count);

        Assert.Equal(19, tuning.TargetCount);
        Assert.Equal(10, validation.TargetCount);
        Assert.Equal(
            LotteryOptimizationHelper.Evaluate(config, cache, 2, 42, 20, history.Count),
            validation.Evaluate(config));
    }

    [Fact]
    public void Evaluate_WithCacheForDifferentRange_Throws()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        LotteryEvaluationCache cache = new(
            LotteryFilterHelperTests.CreateLotofacilConfig(),
            CreateRandomHistory(config, 5, drawSize: 6, seed: 8));

        Assert.Throws<ArgumentException>(() =>
            LotteryOptimizationHelper.Evaluate(config, cache, 1, 42));
    }

    [Fact]
    public void OptimizationEvaluator_ReusesScoreOfRepeatedConfiguration()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        List<LotteryHistory> history = CreateRandomHistory(config, 30, drawSize: 6, seed: 9);

        LotteryOptimizationEvaluator evaluator = new(config, history, gamesPerDraw: 2, randomSeed: 42);

        double first = evaluator.Evaluate(config);

        LotteryConfig copy = LotteryFilterHelperTests.CreateMegaSenaConfig();
        double second = evaluator.Evaluate(copy);

        copy.Lambda = 0.1;
        evaluator.Evaluate(copy);

        Assert.Equal(first, second);
        Assert.Equal(1, evaluator.CacheHits);
        Assert.Equal(2, evaluator.Evaluations);
        Assert.Equal(LotteryOptimizationHelper.Evaluate(config, history, 2, 42), first);
    }

    [Fact]
    public void CreateDrawSeed_IsDeterministicAcrossRuns()
    {
        Assert.Equal(252452821, LotteryOptimizationHelper.CreateDrawSeed(12345, 100));
        Assert.NotEqual(
            LotteryOptimizationHelper.CreateDrawSeed(12345, 100),
            LotteryOptimizationHelper.CreateDrawSeed(12345, 101));
        Assert.NotEqual(
            LotteryOptimizationHelper.CreateDrawSeed(12345, 100),
            LotteryOptimizationHelper.CreateDrawSeed(12346, 100));
    }

    /// <summary>
    /// Reference implementation: recomputes every statistic from scratch for each draw.
    /// </summary>
    private static double EvaluateWithoutCache(
        LotteryConfig config,
        List<LotteryHistory> history,
        int gamesPerDraw,
        int randomSeed)
    {
        List<LotteryHistory> ordered = history.OrderBy(draw => draw.Draw).ToList();

        long hits = 0;
        int games = 0;

        for (int index = 1; index < ordered.Count; index++)
        {
            List<LotteryHistory> training = ordered.Take(index).ToList();
            LotteryHistory target = ordered[index];

            IReadOnlyList<NumberScore> scores = LotteryScoreHelper.CalculateScores(
                config,
                LotteryFrequencyHelper.CalculateFrequencies(config, training));

            IReadOnlyList<HashSet<int>> generated = LotteryNumberHelper.GenerateLotteryNumbers(
                config,
                training,
                scores,
                gamesPerDraw,
                config.MinNumbersPerGame,
                new Random(LotteryOptimizationHelper.CreateDrawSeed(randomSeed, target.Draw)));

            foreach (HashSet<int> game in generated)
            {
                hits += game.Count(target.Numbers.Contains);
                games++;
            }
        }

        return games == 0 ? 0 : (double)hits / games;
    }

    private static List<LotteryHistory> CreateRandomHistory(
        LotteryConfig config,
        int draws,
        int drawSize,
        int seed)
    {
        Random random = new(seed);

        return Enumerable.Range(1, draws)
            .Select(draw => new LotteryHistory
            {
                LotteryConfigId = config.Id,
                Draw = draw,
                Numbers = Enumerable.Range(config.MinValue, config.MaxValue - config.MinValue + 1)
                    .OrderBy(_ => random.Next())
                    .Take(drawSize)
                    .ToHashSet()
            })
            .ToList();
    }

    private static List<LotteryHistory> Shuffle(List<LotteryHistory> history, int seed)
    {
        Random random = new(seed);
        return history.OrderBy(_ => random.Next()).ToList();
    }
}
