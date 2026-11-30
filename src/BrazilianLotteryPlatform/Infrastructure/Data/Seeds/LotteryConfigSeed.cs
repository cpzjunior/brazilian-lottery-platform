
using BrazilianLotteryPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BrazilianLotteryPlatform.Infrastructure.Data.Seeds;

/// <summary>
/// Defines the initial lottery configuration data.
/// </summary>
public static class LotteryConfigSeed
{
    /// <summary>
    /// Adds the initial Mega-Sena configuration and ticket prices.
    /// </summary>
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LotteryConfig>().HasData(
            new LotteryConfig
            {
                Id = "lotofacil",
                Name = "Loto Facil",
                MinNumbersPerGame = 15,
                MaxNumbersPerGame = 20,
                MinValue = 1,
                MaxValue = 25,
                BasePrice = 3.50m,
                MinBins = 1,
                MaxBins = 1,
                MinParity = 7,
                MaxParity = 8,
                MinRepetition = 8,
                MaxRepetition = 10,
                MinSum = 177,
                MaxSum = 213,
                RecentWindowSize = 588,
                Lambda = 0.65,
                Alpha = 1.5875,
                Beta = 0.8,
                Gamma = 2.2,
                GapEpsilon = 1.27,
                Delta = 1
            });

        modelBuilder.Entity<LotteryConfig>().HasData(
            new LotteryConfig
            {
                Id = "mega-sena",
                Name = "Mega-Sena",
                MinNumbersPerGame = 6,
                MaxNumbersPerGame = 20,
                MinValue = 1,
                MaxValue = 60,
                BasePrice = 6.00m,
                MinBins = 4,
                MaxBins = 5,
                MinParity = 2,
                MaxParity = 4,
                MinRepetition = 0,
                MaxRepetition = 1,
                MinSum = 143,
                MaxSum = 223,
                RecentWindowSize = 296,
                Lambda = 0.76,
                Alpha = 1.6,
                Beta = 1.4,
                Gamma = 1.3,
                GapEpsilon = 1.2,
                Delta = 1,
            });
    }
}
