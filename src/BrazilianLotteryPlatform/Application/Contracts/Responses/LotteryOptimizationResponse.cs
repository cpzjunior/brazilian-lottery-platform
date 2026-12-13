using BrazilianLotteryPlatform.Domain.Entities;

namespace BrazilianLotteryPlatform.Application.Contracts.Responses;

/// <summary>
/// Represents the outcome of a lottery configuration optimization.
/// </summary>
/// <remarks>
/// Scores are average hits per generated game. Tuning scores come from the draws the parameters
/// were tuned on; validation scores come from the most recent draws, which the tuning never saw.
/// </remarks>
public sealed record LotteryOptimizationResponse
{
    /// <summary>
    /// Gets the configuration now stored: the optimized one when accepted, otherwise the starting one.
    /// </summary>
    public required LotteryConfig Config { get; init; }

    /// <summary>
    /// Gets a value indicating whether the optimized configuration was accepted and stored.
    /// </summary>
    public bool Accepted { get; init; }

    /// <summary>
    /// Gets the number of draws predicted while tuning.
    /// </summary>
    public int TuningDraws { get; init; }

    /// <summary>
    /// Gets the number of most recent draws predicted only for validation.
    /// </summary>
    public int ValidationDraws { get; init; }

    /// <summary>
    /// Gets the score of the starting configuration on the tuning draws.
    /// </summary>
    public double StartingTuningScore { get; init; }

    /// <summary>
    /// Gets the score of the optimized configuration on the tuning draws.
    /// </summary>
    public double OptimizedTuningScore { get; init; }

    /// <summary>
    /// Gets the score of the starting configuration on the validation draws, or null without validation.
    /// </summary>
    public double? StartingValidationScore { get; init; }

    /// <summary>
    /// Gets the score of the optimized configuration on the validation draws, or null without validation.
    /// </summary>
    public double? OptimizedValidationScore { get; init; }
}
