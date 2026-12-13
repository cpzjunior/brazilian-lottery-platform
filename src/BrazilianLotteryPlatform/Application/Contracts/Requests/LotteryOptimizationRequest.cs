
namespace BrazilianLotteryPlatform.Application.Contracts.Request;

/// <summary>
/// Represents a request to optimize lottery configuration parameters.
/// </summary>
public sealed record LotteryOptimizationRequest
{
    /// <summary>
    /// Gets the maximum number of optimization iterations.
    /// </summary>
    public int MaxIterations { get; init; } = 20;

    /// <summary>
    /// Gets the minimum improvement, in average hits per game, required to accept a candidate
    /// and to start another iteration.
    /// </summary>
    /// <remarks>
    /// Improvements smaller than about 0.01 are within the random noise of a historical simulation.
    /// </remarks>
    public double MinimumImprovement { get; init; } = 0.01;

    /// <summary>
    /// Gets the number of games generated for each historical draw.
    /// </summary>
    public int GamesPerDraw { get; init; } = 1;

    /// <summary>
    /// Gets the random seed used during historical simulations.
    /// </summary>
    public int RandomSeed { get; init; } = 12345;

    /// <summary>
    /// Gets the number of most recent draws held out of the tuning and used only to validate it.
    /// </summary>
    /// <remarks>
    /// Parameters are tuned on the older draws. The optimized configuration is kept only when it
    /// also beats the starting configuration on these held-out draws; otherwise the starting one is restored.
    /// Zero disables the validation and tunes on every draw.
    /// </remarks>
    public int ValidationDraws { get; init; } = 300;
}
