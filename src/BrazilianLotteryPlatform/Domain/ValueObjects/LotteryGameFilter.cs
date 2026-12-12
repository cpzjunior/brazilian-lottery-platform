namespace BrazilianLotteryPlatform.Domain.ValueObjects;

/// <summary>
/// Represents the validation limits applied to a game of a specific size.
/// </summary>
/// <remarks>
/// The limits stored in the lottery configuration are calibrated for the base game size
/// (the minimum numbers per game). This record holds those limits rescaled for a given game size.
/// </remarks>
public sealed record LotteryGameFilter
{
    /// <summary>
    /// Gets the number of selections in the game these limits apply to.
    /// </summary>
    public int GameSize { get; init; }

    /// <summary>
    /// Gets the number of equal-width bins the lottery range is divided into.
    /// </summary>
    public int BinCount { get; init; }

    /// <summary>
    /// Gets the minimum number of bins that must be covered.
    /// </summary>
    public int MinBins { get; init; }

    /// <summary>
    /// Gets the maximum number of bins that may be covered.
    /// </summary>
    public int MaxBins { get; init; }

    /// <summary>
    /// Gets the maximum count allowed for either even or odd numbers.
    /// </summary>
    public int MaxParity { get; init; }

    /// <summary>
    /// Gets the minimum number of selections repeated from the latest draw.
    /// </summary>
    public int MinRepetition { get; init; }

    /// <summary>
    /// Gets the maximum number of selections repeated from the latest draw.
    /// </summary>
    public int MaxRepetition { get; init; }

    /// <summary>
    /// Gets the minimum allowed sum of the selections.
    /// </summary>
    public int MinSum { get; init; }

    /// <summary>
    /// Gets the maximum allowed sum of the selections.
    /// </summary>
    public int MaxSum { get; init; }
}
