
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
    /// Gets the minimum improvement required to accept a candidate.
    /// </summary>
    public double MinimumImprovement { get; init; } = 0.0001;

    /// <summary>
    /// Gets the convergence tolerance for decimal parameters.
    /// </summary>
    public double ConvergenceTolerance { get; init; } = 0.001;

    /// <summary>
    /// Gets the convergence tolerance for integer parameters.
    /// </summary>
    public int IntegerConvergenceTolerance { get; init; } = 1;

    /// <summary>
    /// Gets the number of games generated for each historical draw.
    /// </summary>
    public int GamesPerDraw { get; init; } = 1;

    /// <summary>
    /// Gets the random seed used during historical simulations.
    /// </summary>
    public int RandomSeed { get; init; } = 12345;
}
