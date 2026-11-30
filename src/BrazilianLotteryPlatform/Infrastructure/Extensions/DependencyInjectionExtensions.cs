
using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Application.Interfaces.Repositories;
using BrazilianLotteryPlatform.Infrastructure.Config.Options;
using BrazilianLotteryPlatform.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;

namespace BrazilianLotteryPlatform.Infrastructure.Extensions;

/// <summary>
/// Provides extension methods for dependency injection configuration.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Registers infrastructure dependencies.
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<LotteryHistoryProviderOptions>(
            configuration.GetSection("LotteryHistoryProvider"));

        services.AddScoped<ILotteryConfigRepository, LotteryConfigRepository>()
            .AddScoped<ILotteryHistoryRepository, LotteryHistoryRepository>()
            .AddHttpClient<ILotteryHistoryProvider, LotteryHistoryProvider>(
                (serviceProvider, client) =>
                {
                    LotteryHistoryProviderOptions options = serviceProvider
                        .GetRequiredService<IOptions<LotteryHistoryProviderOptions>>()
                        .Value;

                    client.BaseAddress = new Uri(options.BaseUrl);
                });

        return services;
    }
}
