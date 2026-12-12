using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Services;
using BrazilianLotteryPlatform.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Services;

public class LotteryConfigServiceTests
{
    [Fact]
    public void Constructor_WithNullDependency_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new LotteryConfigService(new TestErrorResolver(), null!));
    }

    [Fact]
    public async Task List_ReturnsConfigurations()
    {
        LotteryConfig config = CreateConfig("test");
        ConfigRepository repository = new(config);
        LotteryConfigService service = new(new TestErrorResolver(), repository);

        var result = await service.List();

        Assert.True(result.IsSuccess);
        Assert.Same(config, Assert.Single(result.Value));
    }

    [Fact]
    public async Task GetById_WhenMissing_ReturnsNotFound()
    {
        LotteryConfigService service = new(
            new TestErrorResolver(),
            new ConfigRepository(null));

        var result = await service.GetById("missing");

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task GetById_WhenFound_ReturnsConfiguration()
    {
        LotteryConfig config = CreateConfig("test");
        LotteryConfigService service = new(
            new TestErrorResolver(),
            new ConfigRepository(config));

        var result = await service.GetById("test");

        Assert.True(result.IsSuccess);
        Assert.Same(config, result.Value);
    }

    [Fact]
    public async Task Create_WhenDuplicate_ReturnsConflict()
    {
        LotteryConfig config = CreateConfig("test");
        ConfigRepository repository = new(config);
        LotteryConfigService service = new(new TestErrorResolver(), repository);

        var result = await service.Create(config);

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.Conflict, result.Error.Type);
        Assert.False(repository.InsertCalled);
    }

    [Fact]
    public async Task Create_WhenNew_InsertsAndSucceeds()
    {
        ConfigRepository repository = new(null);
        LotteryConfigService service = new(new TestErrorResolver(), repository);
        LotteryConfig config = CreateConfig("test");

        var result = await service.Create(config);

        Assert.True(result.IsSuccess);
        Assert.True(repository.InsertCalled);
    }

    [Fact]
    public async Task Update_WhenMissing_ReturnsNotFound()
    {
        LotteryConfigService service = new(
            new TestErrorResolver(),
            new ConfigRepository(null));

        var result = await service.Update(CreateConfig("missing"));

        Assert.False(result.IsSuccess);
        Assert.Equal(ErrorType.NotFound, result.Error.Type);
    }

    [Fact]
    public async Task Delete_WhenFound_DeletesAndSucceeds()
    {
        LotteryConfig config = CreateConfig("test");
        ConfigRepository repository = new(config);
        LotteryConfigService service = new(new TestErrorResolver(), repository);

        var result = await service.Delete("test");

        Assert.True(result.IsSuccess);
        Assert.True(repository.DeleteCalled);
    }

    [Theory]
    [InlineData(0.001, 1.1)]
    [InlineData(1.0, 1.1)]
    [InlineData(double.NaN, 1.1)]
    [InlineData(1.25, 1.25)]
    public async Task Create_RaisesGapEpsilonToMinimum(double gapEpsilon, double expected)
    {
        ConfigRepository repository = new(null);
        LotteryConfigService service = new(new TestErrorResolver(), repository);
        LotteryConfig config = CreateConfig("test");
        config.GapEpsilon = gapEpsilon;

        var result = await service.Create(config);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, config.GapEpsilon);
    }

    [Theory]
    [InlineData(0.5, 1.1)]
    [InlineData(2.0, 2.0)]
    public async Task Update_RaisesGapEpsilonToMinimum(double gapEpsilon, double expected)
    {
        LotteryConfig config = CreateConfig("test");
        config.GapEpsilon = gapEpsilon;
        LotteryConfigService service = new(new TestErrorResolver(), new ConfigRepository(config));

        var result = await service.Update(config);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, config.GapEpsilon);
    }

    private static LotteryConfig CreateConfig(string id)
    {
        return new LotteryConfig
        {
            Id = id,
            Name = "Test",
            MinNumbersPerGame = 3,
            MaxNumbersPerGame = 6,
            MinValue = 1,
            MaxValue = 6
        };
    }

    private sealed class ConfigRepository : ILotteryConfigRepository
    {
        private readonly LotteryConfig _config;

        public ConfigRepository(LotteryConfig config) => _config = config;
        public bool InsertCalled { get; private set; }
        public bool DeleteCalled { get; private set; }

        public Task Delete(string id, CancellationToken cancellationToken = default)
        {
            DeleteCalled = true;
            return Task.CompletedTask;
        }

        public Task<LotteryConfig> GetById(
            string id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(_config!);

        public Task Insert(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default)
        {
            InsertCalled = true;
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<LotteryConfig>> List(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<LotteryConfig>>(_config is null ? [] : [_config]);

        public Task Update(LotteryConfig lotteryConfig, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class TestErrorResolver : IErrorInfoResolver
    {
        public ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null)
        {
            ErrorType type = errorCode == nameof(ErrorCode.Conflict)
                ? ErrorType.Conflict
                : ErrorType.NotFound;

            return new ErrorInfo(errorCode, type, errorCode);
        }
    }
}
