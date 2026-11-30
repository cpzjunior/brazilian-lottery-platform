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
        services.Configure<DatabaseOptions>(
            configuration.GetSection("Database"));

        services.Configure<LotteryHistoryProviderOptions>(
            configuration.GetSection("LotteryHistoryProvider"));

        services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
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
        });

        services.AddScoped<ILotteryConfigRepository, LotteryConfigRepository>();
        services.AddScoped<ILotteryHistoryRepository, LotteryHistoryRepository>();

        services.AddHttpClient<ILotteryHistoryProvider, LotteryHistoryProvider>(
            (serviceProvider, client) =>
            {
                LotteryHistoryProviderOptions providerOptions = serviceProvider
                    .GetRequiredService<IOptions<LotteryHistoryProviderOptions>>()
                    .Value;

                client.BaseAddress = new Uri(providerOptions.BaseUrl);
            });

        return services;
    }
}
