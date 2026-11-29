using BrazilianLotteryPlatform.Application.Common.Errors.Resolvers;
using BrazilianLotteryPlatform.Application.Common.Errors.Resolvers.Interfaces;
using BrazilianLotteryPlatform.Application.Interfaces.Services;
using BrazilianLotteryPlatform.Application.Services;
using BrazilianLotteryPlatform.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace BrazilianLotteryPlatform.Application.Extensions;

/// <summary>
/// Provides extension methods for registering application dependencies.
/// </summary>
public static class DependencyInjectionExtensions
{
    /// <summary>
    /// Registers application dependencies.
    /// </summary>
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IErrorInfoResolver, ErrorInfoResolver>()
            .AddScoped<ILotteryConfigService, LotteryConfigService>()
            .AddScoped<ILotteryHistoryService, LotteryHistoryService>();

        return services;
    }
}
