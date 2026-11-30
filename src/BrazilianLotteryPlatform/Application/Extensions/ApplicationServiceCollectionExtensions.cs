using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Application.Resolvers;
using BrazilianLotteryPlatform.Application.Services;
using BrazilianLotteryPlatform.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BrazilianLotteryPlatform.Application.Extensions;

/// <summary>
/// Provides extension methods for registering application dependencies.
/// </summary>
public static class ApplicationServiceCollectionExtensions
{
    /// <summary>
    /// Registers application dependencies.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IErrorInfoResolver, ErrorInfoResolver>();
        services.AddScoped<ILotteryConfigService, LotteryConfigService>();
        services.AddScoped<ILotteryHistoryService, LotteryHistoryService>();
        services.AddScoped<ILotteryGameService, LotteryGameService>();
        services.AddScoped<ILotteryOptimizationService, LotteryOptimizationService>();

        return services;
    }
}
