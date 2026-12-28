using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Contracts.Requests;
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatformTests.Application.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Services;

public class LotteryGameServiceTests
{
    [Fact]
    public async Task DistributeBudget_WithNonPositiveBudget_ReturnsZeroDistribution()
    {
        LotteryGameService service = CreateService(null);

        var result = await service.DistributeBudget("test", 0);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value.Budget);
        Assert.Equal(0, result.Value.TotalTickets);
        Assert.Empty(result.Value.Distribution);
    }

    [Fact]
    public async Task DistributeBudget_WhenConfigMissing_ReturnsNotFound()
    {
        LotteryGameService service = CreateService(null);

        var result = await service.DistributeBudget("missing", 100);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task DistributeBudget_WithValidBudget_ReturnsDistribution()
    {
        LotteryConfig config = CreateConfig();
        LotteryGameService service = CreateService(config);

        var result = await service.DistributeBudget("test", 20);

        Assert.True(result.IsSuccess);
        Assert.Equal(20, result.Value.Budget);
        Assert.True(result.Value.TotalTickets > 0);
        Assert.True(result.Value.TotalCost <= result.Value.Budget);
        Assert.Equal(result.Value.Budget - result.Value.TotalCost, result.Value.RemainingBudget);
    }

    [Fact]
    public async Task Generate_WhenConfigMissing_ReturnsNotFound()
    {
        LotteryGameService service = CreateService(null);

        var result = await service.Generate(
            "missing",
            [new LotteryGameRequest { Numbers = 3, Quantity = 1 }]);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Generate_WithInvalidRequests_ReturnsEmptyList()
    {
        LotteryGameService service = CreateService(CreateConfig());

        var result = await service.Generate(
            "test",
            [
                new LotteryGameRequest { Numbers = 2, Quantity = 1 },
                new LotteryGameRequest { Numbers = 3, Quantity = 0 }
            ]);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task Generate_WhenHistoryMissing_ReturnsEmptyList()
    {
        LotteryGameService service = CreateService(
            CreateConfig(),
            history: [],
            providerHistory: []);

        var result = await service.Generate(
            "test",
            [new LotteryGameRequest { Numbers = 3, Quantity = 1 }]);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task Generate_WhenHistoryAvailable_ReturnsGames()
    {
        LotteryHistory history = CreateHistory(1);
        LotteryGameService service = CreateService(
            CreateConfig(),
            history: [history]);

        var result = await service.Generate(
            "test",
            [new LotteryGameRequest { Numbers = 3, Quantity = 2 }]);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value);
        Assert.All(result.Value, game =>
            Assert.Equal(3, game.Numbers.Count));
    }

    [Fact]
    public async Task Generate_WithFixedNumbersInAllGames_IncludesThemInEveryGame()
    {
        LotteryGameService service = CreateService(
            CreateConfig(),
            history: [CreateHistory(1)]);

        var result = await service.Generate(
            "test",
            [
                new LotteryGameRequest
                {
                    Numbers = 3,
                    Quantity = 2,
                    FixedNumbers = [6, 61],
                    FixedNumbersInAllGames = true
                }
            ]);

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value);
        Assert.All(result.Value, game => Assert.Contains(6, game.Numbers));
        Assert.All(result.Value, game => Assert.DoesNotContain(61, game.Numbers));
    }

    [Fact]
    public async Task Generate_WithDifferentGroups_LimitsNumbersSharedBetweenThem()
    {
        LotteryConfig config = LotteryFilterHelperTests.CreateMegaSenaConfig();
        config.Alpha = 20;
        config.Lambda = 0;
        config.Beta = 0;
        config.Gamma = 0;
        config.Delta = 0;

        // Twelve hot numbers that both games would otherwise pick; every other number was drawn once.
        int[] hotNumbers = [8, 11, 14, 20, 23, 29, 32, 35, 41, 44, 47, 50];
        int[] latestNumbers = [1, 2, 3, 58, 59, 60];

        IEnumerable<int[]> otherDraws = Enumerable.Range(1, 60)
            .Except(hotNumbers)
            .Except(latestNumbers)
            .Chunk(6);

        IEnumerable<int[]> hotDraws = Enumerable.Repeat(hotNumbers.Chunk(6), 10)
            .SelectMany(draws => draws);

        List<LotteryHistory> history = otherDraws
            .Concat(hotDraws)
            .Append(latestNumbers)
            .Select((numbers, index) => new LotteryHistory
            {
                LotteryConfigId = "test",
                Draw = index + 1,
                Numbers = numbers.ToHashSet()
            })
            .ToList();

        LotteryGameService service = CreateService(
            config,
            history: history);

        var result = await service.Generate(
            "test",
            [
                new LotteryGameRequest { Numbers = 12, Quantity = 1 },
                new LotteryGameRequest { Numbers = 11, Quantity = 1 }
            ]);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Count);
        Assert.InRange(
            result.Value[0].Numbers.Intersect(result.Value[1].Numbers).Count(),
            0,
            2);
    }

    [Fact]
    public async Task GenerateByBudget_WithFixedNumbersInAllGames_IncludesThemInEveryGame()
    {
        LotteryGameService service = CreateService(
            CreateConfig(),
            history: [CreateHistory(1)]);

        var result = await service.GenerateByBudget(
            "test",
            new LotteryBudgetGameRequest
            {
                Budget = 2,
                FixedNumbers = [6],
                FixedNumbersInAllGames = true
            });

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Value.Games);
        Assert.All(result.Value.Games, game => Assert.Contains(6, game.Numbers));
    }

    [Fact]
    public async Task GenerateByBudget_WhenConfigMissing_ReturnsNotFound()
    {
        LotteryGameService service = CreateService(null);

        var result = await service.GenerateByBudget(
            "missing",
            new LotteryBudgetGameRequest { Budget = 100 });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    private static LotteryGameService CreateService(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history = null,
        IReadOnlyList<LotteryHistory> providerHistory = null)
    {
        return new LotteryGameService(
            new TestErrorResolver(),
            new ConfigRepository(config),
            new HistoryRepository(history ?? []),
            new TestHistoryProvider(providerHistory ?? []));
    }

    private static LotteryConfig CreateConfig() => new()
    {
        Id = "test",
        Name = "Test",
        MinNumbersPerGame = 3,
        MaxNumbersPerGame = 6,
        MinValue = 1,
        MaxValue = 6,
        BasePrice = 2,
        MinBins = 1,
        MaxBins = 2,
        MaxParity = 2,
        MinRepetition = 0,
        MaxRepetition = 3,
        MinSum = 6,
        MaxSum = 15,
        RecentHalfLife = 10,
        Lambda = 0.5,
        Alpha = 1.2,
        Beta = 1,
        Gamma = 1,
        GapEpsilon = 1,
        Delta = 1
    };

    private static LotteryHistory CreateHistory(int draw) => new()
    {
        LotteryConfigId = "test",
        Draw = draw,
        Numbers = new HashSet<int> { 1, 2, 3 }
    };

    private sealed class ConfigRepository(LotteryConfig config) : ILotteryConfigRepository
    {
        public Task Delete(string id, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LotteryConfig> GetById(string id, CancellationToken cancellationToken = default) =>
            Task.FromResult(config!);
        public Task Insert(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<LotteryConfig>> List(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LotteryConfig>>(config is null ? [] : [config]);
        public Task Update(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class HistoryRepository(IReadOnlyList<LotteryHistory> history) : ILotteryHistoryRepository
    {
        public Task Delete(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LotteryHistory> GetByDraw(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) =>
            Task.FromResult<LotteryHistory>(null!);
        public Task<LotteryHistory> GetLatest(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult<LotteryHistory>(null!);
        public Task Insert(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task InsertRange(IEnumerable<LotteryHistory> lotteryHistories, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<LotteryHistory>> List(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult(history);
        public Task Update(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class TestHistoryProvider(IReadOnlyList<LotteryHistory> history) : ILotteryHistoryProvider
    {
        public Task<IReadOnlyList<LotteryHistory>> Import(
            LotteryConfig lotteryConfig,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(history);
    }

    private sealed class TestErrorResolver : IErrorInfoResolver
    {
        public ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null) =>
            new(errorCode, ErrorType.NotFound, errorCode);
    }
}
