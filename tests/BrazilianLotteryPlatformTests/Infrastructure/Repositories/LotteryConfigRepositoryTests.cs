using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Data;
using BrazilianLotteryPlatform.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Infrastructure.Repositories;

public class LotteryConfigRepositoryTests
{
    [Fact]
    public void Constructor_NullContext_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new LotteryConfigRepository(null!));
    }

    [Fact]
    public async Task InsertAndGetById_PersistsAndReturnsConfiguration()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryConfigRepository repository = new(database.Context);
        LotteryConfig config = CreateConfig("test-config", "Test Lottery");

        await repository.Insert(config);

        LotteryConfig result = await repository.GetById(config.Id);
        Assert.NotNull(result);
        Assert.Equal(config.Name, result.Name);
        Assert.Equal(config.MaxValue, result.MaxValue);
    }

    [Fact]
    public async Task List_ReturnsConfigurationsIncludingInsertedOne()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryConfigRepository repository = new(database.Context);
        LotteryConfig config = CreateConfig("test-config", "Test Lottery");
        await repository.Insert(config);

        IReadOnlyList<LotteryConfig> result = await repository.List();

        Assert.Contains(result, x => x.Id == config.Id);
    }

    [Fact]
    public async Task Update_ChangesPersistedConfiguration()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryConfigRepository repository = new(database.Context);
        await repository.Insert(CreateConfig("test-config", "Old Name"));
        LotteryConfig updated = CreateConfig("test-config", "New Name");

        await repository.Update(updated);

        LotteryConfig result = await repository.GetById("test-config");
        Assert.NotNull(result);
        Assert.Equal("New Name", result.Name);
    }

    [Fact]
    public async Task Delete_RemovesExistingConfiguration()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryConfigRepository repository = new(database.Context);
        await repository.Insert(CreateConfig("test-config", "Test Lottery"));

        await repository.Delete("test-config");

        Assert.Null(await repository.GetById("test-config"));
    }

    [Fact]
    public async Task Delete_MissingConfiguration_DoesNotThrow()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryConfigRepository repository = new(database.Context);

        await repository.Delete("missing-config");

        Assert.Null(await repository.GetById("missing-config"));
    }

    private static LotteryConfig CreateConfig(string id, string name)
    {
        return new LotteryConfig
        {
            Id = id,
            Name = name,
            MinNumbersPerGame = 6,
            MaxNumbersPerGame = 10,
            MinValue = 1,
            MaxValue = 60,
            BasePrice = 6m,
            MinBins = 1,
            MaxBins = 5,
            MinParity = 2,
            MaxParity = 4,
            MinRepetition = 0,
            MaxRepetition = 1,
            MinSum = 100,
            MaxSum = 200,
            RecentWindowSize = 100,
            Lambda = 0.5,
            Alpha = 1.5,
            Beta = 1.2,
            Gamma = 1.1,
            GapEpsilon = 1,
            Delta = 1
        };
    }

    private sealed class TestDatabase : IAsyncDisposable
    {
        private readonly SqliteConnection connection;

        private TestDatabase(SqliteConnection connection, ApplicationDbContext context)
        {
            this.connection = connection;
            Context = context;
        }

        public ApplicationDbContext Context { get; }

        public static async Task<TestDatabase> CreateAsync()
        {
            SqliteConnection connection = new("Data Source=:memory:");
            await connection.OpenAsync();

            DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            ApplicationDbContext context = new(options);
            await context.Database.EnsureCreatedAsync();
            return new TestDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
