using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Data;
using BrazilianLotteryPlatform.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Infrastructure.Repositories;

public class LotteryHistoryRepositoryTests
{
    [Fact]
    public void Constructor_NullContext_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new LotteryHistoryRepository(null!));
    }

    [Fact]
    public async Task InsertAndGetByDraw_PersistsAndReturnsHistory()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        LotteryHistoryRepository repository = new(database.Context);
        LotteryHistory history = CreateHistory("test-config", 42, [1, 2, 3]);

        await repository.Insert(history);

        LotteryHistory result = await repository.GetByDraw("test-config", 42);
        Assert.NotNull(result);
        Assert.Equal([1, 2, 3], result.Numbers.Order());
    }

    [Fact]
    public async Task List_FiltersByConfigAndOrdersDrawsDescending()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        await AddLotteryConfig(database.Context, "other-config");
        LotteryHistoryRepository repository = new(database.Context);
        await repository.Insert(CreateHistory("test-config", 10, [1]));
        await repository.Insert(CreateHistory("test-config", 30, [3]));
        await repository.Insert(CreateHistory("test-config", 20, [2]));
        await repository.Insert(CreateHistory("other-config", 99, [9]));

        IReadOnlyList<LotteryHistory> result = await repository.List("test-config");

        Assert.Equal([30, 20, 10], result.Select(x => x.Draw));
    }

    [Fact]
    public async Task GetLatest_ReturnsHighestDraw()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        LotteryHistoryRepository repository = new(database.Context);
        await repository.Insert(CreateHistory("test-config", 11, [1]));
        await repository.Insert(CreateHistory("test-config", 15, [5]));

        LotteryHistory result = await repository.GetLatest("test-config");

        Assert.NotNull(result);
        Assert.Equal(15, result.Draw);
    }

    [Fact]
    public async Task Update_ChangesPersistedNumbers()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        LotteryHistoryRepository repository = new(database.Context);
        await repository.Insert(CreateHistory("test-config", 42, [1, 2, 3]));

        await repository.Update(CreateHistory("test-config", 42, [4, 5, 6]));

        LotteryHistory result = await repository.GetByDraw("test-config", 42);
        Assert.NotNull(result);
        Assert.Equal([4, 5, 6], result.Numbers.Order());
    }

    [Fact]
    public async Task Delete_RemovesExistingDraw()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        LotteryHistoryRepository repository = new(database.Context);
        await repository.Insert(CreateHistory("test-config", 42, [1, 2, 3]));

        await repository.Delete("test-config", 42);

        Assert.Null(await repository.GetByDraw("test-config", 42));
    }

    [Fact]
    public async Task Delete_MissingDraw_DoesNotThrow()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        LotteryHistoryRepository repository = new(database.Context);

        await repository.Delete("test-config", 999);

        Assert.Null(await repository.GetByDraw("test-config", 999));
    }

    [Fact]
    public async Task InsertRange_ReplacesOnlyTheSelectedConfiguration()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        await AddLotteryConfig(database.Context, "test-config");
        await AddLotteryConfig(database.Context, "other-config");
        LotteryHistoryRepository repository = new(database.Context);
        await repository.Insert(CreateHistory("test-config", 10, [1]));
        await repository.Insert(CreateHistory("test-config", 20, [2]));
        await repository.Insert(CreateHistory("other-config", 99, [9]));

        await repository.InsertRange([
            CreateHistory("test-config", 30, [3]),
            CreateHistory("test-config", 40, [4])
        ]);

        IReadOnlyList<LotteryHistory> selected = await repository.List("test-config");
        IReadOnlyList<LotteryHistory> other = await repository.List("other-config");
        Assert.Equal([40, 30], selected.Select(x => x.Draw));
        Assert.Equal([99], other.Select(x => x.Draw));
    }

    [Fact]
    public async Task InsertRange_EmptyEnumerable_DoesNotThrow()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryHistoryRepository repository = new(database.Context);

        await repository.InsertRange([]);

        Assert.Empty(await repository.List("test-config"));
    }

    [Fact]
    public async Task InsertRange_NullEnumerable_ThrowsArgumentNullException()
    {
        await using TestDatabase database = await TestDatabase.CreateAsync();
        LotteryHistoryRepository repository = new(database.Context);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => repository.InsertRange(null!));
    }

    private static LotteryHistory CreateHistory(string configId, int draw, IEnumerable<int> numbers)
    {
        return new LotteryHistory
        {
            LotteryConfigId = configId,
            Draw = draw,
            Numbers = numbers.ToHashSet()
        };
    }

    private static async Task AddLotteryConfig(ApplicationDbContext context, string id)
    {
        if (await context.LotteryConfigs.AnyAsync(x => x.Id == id))
            return;

        context.LotteryConfigs.Add(new LotteryConfig
        {
            Id = id,
            Name = id,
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
        });
        await context.SaveChangesAsync();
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
