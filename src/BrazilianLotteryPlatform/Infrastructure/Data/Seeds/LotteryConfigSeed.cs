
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
                MinRepetition = 6,
                MaxRepetition = 10,
                MinSum = 170,
                MaxSum = 220,
                RecentHalfLife = 140,
                Lambda = 0.45,
                Alpha = 1.5,
                Beta = 0.9,
                Gamma = 1.8,
                GapEpsilon = 1.25,
                Delta = 1,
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
                // Recency-weighted frequency only, concentrated on the hottest numbers:
                // the only setting that held up on draws held out of the tuning.
                // Beta, Gamma and Delta at zero turn off the gap, conditional and Markov factors.
                RecentHalfLife = 300,
                Lambda = 1,
                Alpha = 20,
                Beta = 0,
                Gamma = 0,
                GapEpsilon = 1.2,
                Delta = 0,
            });
    }
}
