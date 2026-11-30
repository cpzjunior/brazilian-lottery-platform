using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Infrastructure.Configuration.Enums;
using BrazilianLotteryPlatform.Infrastructure.Configuration.Options;
using BrazilianLotteryPlatform.Infrastructure.Data;
using BrazilianLotteryPlatform.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using LoggingOptions = BrazilianLotteryPlatform.Infrastructure.Configuration.Options.LoggingOptions;

namespace BrazilianLotteryPlatform.Infrastructure.Extensions;

/// <summary>
/// Provides extension methods for infrastructure dependency injection.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    private const string INMEMORY_DATABASE_NAME = "BrazilianLotteryPlatform";

    /// <summary>
    /// Registers infrastructure dependencies.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<LoggingOptions>(
            configuration.GetSection("Logging:RequestResponse"));

        services.Configure<DatabaseOptions>(
            configuration.GetSection("Database"));

        services.Configure<LotteryHistoryProviderOptions>(
            configuration.GetSection("LotteryHistoryProvider"));

        services.AddDbContext<ApplicationDbContext>(ConfigureDatabase);

        services.AddScoped<ILotteryConfigRepository, LotteryConfigRepository>();
        services.AddScoped<ILotteryHistoryRepository, LotteryHistoryRepository>();

        services.AddHttpClient<ILotteryHistoryProvider, LotteryHistoryProvider>(
            ConfigureLotteryHistoryHttpClient);

        return services;
    }

    /// <summary>
    /// Configures the database provider using the registered database options.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve database options.</param>
    /// <param name="options">The database context options builder.</param>
    private static void ConfigureDatabase(
        IServiceProvider serviceProvider,
        DbContextOptionsBuilder options)
    {
        DatabaseOptions databaseOptions = serviceProvider
            .GetRequiredService<IOptions<DatabaseOptions>>()
            .Value;

        switch (databaseOptions.Provider)
        {
            case DatabaseProviderType.SQLite:
                options.UseSqlite(databaseOptions.ConnectionString);
                break;

            case DatabaseProviderType.InMemory:
                options.UseInMemoryDatabase(INMEMORY_DATABASE_NAME);
                break;

            default:
                throw new NotSupportedException(
                    $"Database provider '{databaseOptions.Provider}' is not supported.");
        }
    }

    /// <summary>
    /// Configures the HTTP client used by the lottery history provider.
    /// </summary>
    /// <param name="serviceProvider">The service provider used to resolve provider options.</param>
    /// <param name="client">The HTTP client to configure.</param>
    private static void ConfigureLotteryHistoryHttpClient(
        IServiceProvider serviceProvider,
        HttpClient client)
    {
        LotteryHistoryProviderOptions providerOptions = serviceProvider
            .GetRequiredService<IOptions<LotteryHistoryProviderOptions>>()
            .Value;

        client.BaseAddress = new Uri(providerOptions.BaseUrl);
    }
}
