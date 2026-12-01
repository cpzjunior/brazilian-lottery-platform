using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Contracts.Requests;

/// <summary>
/// Represents a request to generate a group of lottery games.
/// </summary>
public sealed record LotteryGameRequest
{
    /// <summary>
    /// Gets the numbers that should be included in the generated games.
    /// </summary>
    public IReadOnlyList<int> FixedNumbers { get; init; } = [];

    /// <summary>
    /// Gets whether fixed numbers should be included in every generated game.
    /// </summary>
    public bool FixedNumbersInAllGames { get; init; }

    /// <summary>
    /// Gets the number of selected numbers per game.
    /// </summary>
    public int Numbers { get; init; }

    /// <summary>
    /// Gets the number of games to generate.
    /// </summary>
    public int Quantity { get; init; }
}