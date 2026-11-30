using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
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

public class LotteryHistoryServiceTests
{
    [Fact]
    public async Task Create_WhenConfigMissing_ReturnsNotFound()
    {
        LotteryHistoryService service = CreateService(null, null);

        var result = await service.Create(CreateHistory("missing", 1));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Create_WhenDrawExists_ReturnsConflict()
    {
        LotteryHistory existing = CreateHistory("test", 1);
        LotteryHistoryService service = CreateService(
            CreateConfig("test"),
            existing);

        var result = await service.Create(existing);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
    }

    [Fact]
    public async Task Create_WhenNew_InsertsAndSucceeds()
    {
        ConfigRepository configs = new(CreateConfig("test"));
        HistoryRepository history = new();
        LotteryHistoryService service = new(
            new TestErrorResolver(),
            configs,
            history,
            new TestHistoryProvider());

        var result = await service.Create(CreateHistory("test", 2));

        Assert.True(result.IsSuccess);
        Assert.True(history.InsertCalled);
    }

    [Fact]
    public async Task GetByDraw_WhenMissingReturnsNotFound()
    {
        LotteryHistoryService service = CreateService(CreateConfig("test"), null);

        var result = await service.GetByDraw("test", 99);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task GetByDraw_WhenFoundReturnsHistory()
    {
        LotteryHistory expected = CreateHistory("test", 5);
        LotteryHistoryService service = CreateService(CreateConfig("test"), expected);

        var result = await service.GetByDraw("test", 5);

        Assert.True(result.IsSuccess);
        Assert.Same(expected, result.Value);
    }

    [Fact]
    public async Task GetLatest_WhenFoundReturnsHistory()
    {
        LotteryHistory expected = CreateHistory("test", 10);
        LotteryHistoryService service = CreateService(CreateConfig("test"), expected);

        var result = await service.GetLatest("test");

        Assert.True(result.IsSuccess);
        Assert.Same(expected, result.Value);
    }

    [Fact]
    public async Task Import_WhenProviderReturnsEmpty_ReturnsNotFound()
    {
        LotteryHistoryService service = CreateService(
            CreateConfig("test"),
            null,
            new TestHistoryProvider());

        var result = await service.Import("test");

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Import_WhenProviderReturnsHistory_InsertsAndSucceeds()
    {
        LotteryHistory imported = CreateHistory("test", 1);
        HistoryRepository history = new();
        LotteryHistoryService service = new(
            new TestErrorResolver(),
            new ConfigRepository(CreateConfig("test")),
            history,
            new TestHistoryProvider(imported));

        var result = await service.Import("test");

        Assert.True(result.IsSuccess);
        Assert.True(history.InsertRangeCalled);
    }

    [Fact]
    public async Task Delete_WhenMissingReturnsNotFound()
    {
        LotteryHistoryService service = CreateService(CreateConfig("test"), null);

        var result = await service.Delete("test", 1);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    private static LotteryHistoryService CreateService(
        LotteryConfig config,
        LotteryHistory history,
        ILotteryHistoryProvider provider = null)
    {
        return new LotteryHistoryService(
            new TestErrorResolver(),
            new ConfigRepository(config),
            new HistoryRepository(history),
            provider ?? new TestHistoryProvider());
    }

    private static LotteryConfig CreateConfig(string id) => new()
    {
        Id = id,
        Name = "Test",
        MinNumbersPerGame = 3,
        MaxNumbersPerGame = 6,
        MinValue = 1,
        MaxValue = 6
    };

    private static LotteryHistory CreateHistory(string configId, int draw) => new()
    {
        LotteryConfigId = configId,
        Draw = draw,
        Numbers = [1, 2, 3]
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

    private sealed class HistoryRepository(LotteryHistory history = null) : ILotteryHistoryRepository
    {
        public bool InsertCalled { get; private set; }
        public bool InsertRangeCalled { get; private set; }
        public Task Delete(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<LotteryHistory> GetByDraw(string lotteryConfigId, int draw, CancellationToken cancellationToken = default) =>
            Task.FromResult(history!);
        public Task<LotteryHistory> GetLatest(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult(history!);
        public Task Insert(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default)
        {
            InsertCalled = true;
            return Task.CompletedTask;
        }
        public Task InsertRange(IEnumerable<LotteryHistory> lotteryHistories, CancellationToken cancellationToken = default)
        {
            InsertRangeCalled = true;
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<LotteryHistory>> List(string lotteryConfigId, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LotteryHistory>>(history is null ? [] : [history]);
        public Task Update(LotteryHistory lotteryHistory, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class TestHistoryProvider(params LotteryHistory[] history) : ILotteryHistoryProvider
    {
        public Task<IReadOnlyList<LotteryHistory>> Import(
            LotteryConfig lotteryConfig,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LotteryHistory>>(history);
    }

    private sealed class TestErrorResolver : IErrorInfoResolver
    {
        public ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null) => new(
            errorCode,
            errorCode == nameof(ErrorCode.Conflict) ? ErrorType.Conflict : ErrorType.NotFound,
            errorCode);
    }
}
