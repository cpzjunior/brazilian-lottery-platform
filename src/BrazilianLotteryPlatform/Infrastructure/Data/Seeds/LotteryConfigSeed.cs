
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
                MinBins = 5,
                MaxBins = 5,
                MaxParity = 9,
                MinRepetition = 8,
                MaxRepetition = 10,
                MinSum = 170,
                MaxSum = 220,
                RecentWindowSize = 300,
                Lambda = 0.65,
                Alpha = 1.50,
                Beta = 0.90,
                Gamma = 1.80,
                GapEpsilon = 1.25,
                Delta = 1.00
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
                MaxParity = 4,
                MinRepetition = 0,
                MaxRepetition = 1,
                MinSum = 130,
                MaxSum = 236,
                RecentWindowSize = 300,
                Lambda = 0.75,
                Alpha = 1.5,
                Beta = 1.4,
                Gamma = 1.25,
                GapEpsilon = 1.2,
                Delta = 1,
            });
    }
}
