using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Contracts.Request;
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Services;

public class LotteryOptimizationServiceTests
{
    [Fact]
    public async Task Optimize_WithNullRequest_ReturnsBadRequest()
    {
        LotteryOptimizationService service = CreateService(CreateConfig("test"), []);

        var result = await service.Optimize("test", null!);
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.BadRequest, result.Error.Type);
    }

    [Fact]
    public async Task Optimize_WithInvalidRequest_ReturnsBadRequest()
    {
        LotteryOptimizationService service = CreateService(CreateConfig("test"), []);

        var result = await service.Optimize("test", new LotteryOptimizationRequest
            {
                MaxIterations = 0
            });
        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.BadRequest, result.Error.Type);
    }

    [Fact]
    public async Task Optimize_WhenConfigMissing_ReturnsNotFound()
    {
        LotteryOptimizationService service = CreateService(null, []);

        var result = await service.Optimize(
            "missing",
            new LotteryOptimizationRequest { MaxIterations = 1 });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Optimize_WhenHistoryInsufficient_ReturnsUnprocessableContent()
    {
        LotteryOptimizationService service = CreateService(
            CreateConfig("test"),
            [CreateHistory(1)]);

        var result = await service.Optimize(
            "test",
            new LotteryOptimizationRequest { MaxIterations = 1 });

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.UnprocessableContent, result.Error.Type);
    }

    [Fact]
    public async Task Optimize_WithValidData_ReturnsConfigurationAndUpdatesRepository()
    {
        LotteryConfig config = CreateConfig("test");
        OptimizationConfigRepository configRepository = new(config);
        OptimizationHistoryRepository historyRepository = new(
            [
                CreateHistory(1),
                CreateHistory(2)
            ]);
        LotteryOptimizationService service = new(
            new TestErrorResolver(),
            configRepository,
            historyRepository,
            new TestHistoryProvider());

        var result = await service.Optimize(
            "test",
            new LotteryOptimizationRequest
            {
                MaxIterations = 1,
                GamesPerDraw = 1,
                RandomSeed = 42
            });

        Assert.True(result.IsSuccess);
        Assert.Same(configRepository.Config, result.Value);
        Assert.True(configRepository.UpdateCalled);
    }

    [Fact]
    public async Task Optimize_WhenHistoryIsEmpty_ImportsAndStoresHistory()
    {
        LotteryConfig config = CreateConfig("test");
        OptimizationHistoryRepository historyRepository = new([]);
        TestHistoryProvider historyProvider = new(
            CreateHistory(1),
            CreateHistory(2));
        LotteryOptimizationService service = new(
            new TestErrorResolver(),
            new OptimizationConfigRepository(config),
            historyRepository,
            historyProvider);

        var result = await service.Optimize(
            "test",
            new LotteryOptimizationRequest
            {
                MaxIterations = 1,
                GamesPerDraw = 1,
                RandomSeed = 42
            });

        Assert.True(result.IsSuccess);
        Assert.True(historyProvider.ImportCalled);
        Assert.True(historyRepository.InsertRangeCalled);
    }

    private static LotteryOptimizationService CreateService(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history)
    {
        return new LotteryOptimizationService(
            new TestErrorResolver(),
            new OptimizationConfigRepository(config),
            new OptimizationHistoryRepository(history),
            new TestHistoryProvider());
    }

    private static LotteryConfig CreateConfig(string id) => new()
    {
        Id = id,
        Name = "Test",
        MinNumbersPerGame = 3,
        MaxNumbersPerGame = 3,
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
        RecentWindowSize = 10,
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
        Numbers = draw == 1
            ? new HashSet<int> { 1, 2, 3 }
            : new HashSet<int> { 2, 3, 4 }
    };

    private sealed class OptimizationConfigRepository(LotteryConfig config) : ILotteryConfigRepository
    {
        public LotteryConfig Config { get; private set; } = config;
        public bool UpdateCalled { get; private set; }

        public Task Delete(string id, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LotteryConfig> GetById(string id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Config!);
        public Task Insert(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<LotteryConfig>> List(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LotteryConfig>>(Config is null ? [] : [Config]);
        public Task Update(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default)
        {
            Config = lotteryConfig;
            UpdateCalled = true;
            return Task.CompletedTask;
        }
    }

    private sealed class OptimizationHistoryRepository(IReadOnlyList<LotteryHistory> history) : ILotteryHistoryRepository
    {
        public bool InsertRangeCalled { get; private set; }

        public Task Delete(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LotteryHistory> GetByDraw(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) =>
            Task.FromResult<LotteryHistory>(null!);
        public Task<LotteryHistory> GetLatest(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult<LotteryHistory>(null!);
        public Task Insert(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task InsertRange(IEnumerable<LotteryHistory> lotteryHistories, CancellationToken cancellationToken = default)
        {
            InsertRangeCalled = true;
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<LotteryHistory>> List(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult(history);
        public Task Update(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class TestHistoryProvider(params LotteryHistory[] history) : ILotteryHistoryProvider
    {
        public bool ImportCalled { get; private set; }

        public Task<IReadOnlyList<LotteryHistory>> Import(
            LotteryConfig lotteryConfig,
            CancellationToken cancellationToken = default)
        {
            ImportCalled = true;
            return Task.FromResult<IReadOnlyList<LotteryHistory>>(history);
        }
    }

    private sealed class TestErrorResolver : IErrorInfoResolver
    {
        public ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null) => new(
            errorCode,
            errorCode switch
            {
                "BadRequest" => ErrorType.BadRequest,
                "UnprocessableContent" => ErrorType.UnprocessableContent,
                "Conflict" => ErrorType.Conflict,
                _ => ErrorType.NotFound
            },
            errorCode);
    }
}
