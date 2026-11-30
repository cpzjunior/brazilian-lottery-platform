
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BrazilianLotteryPlatform.Domain.Helpers;

/// <summary>
/// Provides helper methods for generating lottery numbers
/// using weighted and random strategies.
/// </summary>
public static class LotteryNumberHelper
{
    private const int MinimumAttempts = 1_000;
    private const int AttemptsPerGame = 500;

    /// <summary>
    /// Generates lottery games using weighted random selection and configured validation rules.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="historyList">Historical lottery draws for reference.</param>
    /// <param name="scoreList">Numbers with their associated scores.</param>
    /// <param name="numberOfGames">Number of games to generate.</param>
    /// <param name="numbersPerGame">Number of selections in each game. Defaults to the configured minimum.</param>
    /// <returns>A collection of unique games represented as sets of numbers.</returns>
    public static IReadOnlyList<HashSet<int>> GenerateLotteryNumbers(
        LotteryConfig config,
        IEnumerable<LotteryHistory> historyList,
        IEnumerable<NumberScore> scoreList,
        int numberOfGames,
        int? numbersPerGame = null)
    {
        if (numberOfGames <= 0)
            return [];

        int gameSize = numbersPerGame ?? config.MinNumbersPerGame;

        if (gameSize < config.MinNumbersPerGame ||
            gameSize > config.MaxNumbersPerGame)
        {
            return [];
        }

        List<LotteryHistory> history = historyList
            .OrderByDescending(draw => draw.Draw)
            .ToList();

        List<NumberScore> scores = scoreList
            .Where(score => score.Number >= config.MinValue &&
                            score.Number <= config.MaxValue)
            .GroupBy(score => score.Number)
            .Select(group => group.First())
            .ToList();

        if (scores.Count < gameSize)
            return [];

        HashSet<int> lastDrawNumbers = history
            .FirstOrDefault()?.Numbers ?? [];

        int maximumAttempts = (int)Math.Min(
            int.MaxValue,
            Math.Max(MinimumAttempts, (long)numberOfGames * AttemptsPerGame));

        List<HashSet<int>> games = [];
        HashSet<string> generatedGames = [];

        for (int attempt = 0;
             attempt < maximumAttempts && games.Count < numberOfGames;
             attempt++)
        {
            HashSet<int> game = SelectWeightedNumbers(scores, gameSize);

            if (game.Count != gameSize)
                continue;

            if (!ValidateParity(config, game))
                continue;

            if (!ValidateSum(config, game))
                continue;

            if (!ValidateBins(config, game, gameSize))
                continue;

            if (!ValidateRepetition(config, game, lastDrawNumbers))
                continue;

            if (!ValidateHistorySimilarity(history, game, gameSize))
                continue;

            string gameKey = CreateGameKey(game);

            if (!generatedGames.Add(gameKey))
                continue;

            games.Add(game);
        }

        return games;
    }

    /// <summary>
    /// Selects unique numbers using weighted random selection without replacement.
    /// </summary>
    /// <param name="scores">The available numbers and their scores.</param>
    /// <param name="count">The number of selections required.</param>
    /// <returns>A set containing the selected numbers.</returns>
    private static HashSet<int> SelectWeightedNumbers(
        IReadOnlyList<NumberScore> scores,
        int count)
    {
        List<(int Number, double Weight)> candidates = scores
            .Select(score => (
                score.Number,
                double.IsFinite(score.Score) && score.Score > 0
                    ? score.Score
                    : 0))
            .ToList();

        HashSet<int> selected = [];

        while (selected.Count < count && candidates.Count > 0)
        {
            double totalWeight = candidates.Sum(candidate => candidate.Weight);

            int selectedIndex;

            if (totalWeight <= 0 || !double.IsFinite(totalWeight))
            {
                selectedIndex = Random.Shared.Next(candidates.Count);
            }
            else
            {
                double threshold = Random.Shared.NextDouble() * totalWeight;
                double cumulative = 0;

                selectedIndex = candidates.Count - 1;

                for (int index = 0; index < candidates.Count; index++)
                {
                    cumulative += candidates[index].Weight;

                    if (cumulative >= threshold)
                    {
                        selectedIndex = index;
                        break;
                    }
                }
            }

            selected.Add(candidates[selectedIndex].Number);
            candidates.RemoveAt(selectedIndex);
        }

        return selected;
    }

    /// <summary>
    /// Validates the number of even selections in a game.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="game">The generated game.</param>
    /// <returns>True when the parity constraints are satisfied.</returns>
    private static bool ValidateParity(
        LotteryConfig config,
        HashSet<int> game)
    {
        int evenCount = game.Count(number => number % 2 == 0);

        return evenCount >= config.MinParity &&
               evenCount <= config.MaxParity;
    }

    /// <summary>
    /// Validates the sum of the selected numbers.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="game">The generated game.</param>
    /// <returns>True when the sum constraints are satisfied.</returns>
    private static bool ValidateSum(
        LotteryConfig config,
        HashSet<int> game)
    {
        int sum = game.Sum();

        return sum >= config.MinSum &&
               sum <= config.MaxSum;
    }

    /// <summary>
    /// Validates the distribution of selected numbers across the configured range bins.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="game">The generated game.</param>
    /// <param name="gameSize">The number of selections in the game.</param>
    /// <returns>True when the bin coverage constraints are satisfied.</returns>
    private static bool ValidateBins(
        LotteryConfig config,
        HashSet<int> game,
        int gameSize)
    {
        int totalNumbers = config.MaxValue - config.MinValue + 1;

        int numberOfBins = Math.Max(1, totalNumbers / gameSize);

        double binSize = (double)totalNumbers / numberOfBins;

        int coveredBins = game
            .Select(number => Math.Min(
                (int)((number - config.MinValue) / binSize),
                numberOfBins - 1))
            .Distinct()
            .Count();

        return coveredBins >= config.MinBins &&
               coveredBins <= config.MaxBins;
    }

    /// <summary>
    /// Validates the number of selections repeated from the latest draw.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="game">The generated game.</param>
    /// <param name="lastDrawNumbers">Numbers from the latest draw.</param>
    /// <returns>True when the repetition constraints are satisfied.</returns>
    private static bool ValidateRepetition(
        LotteryConfig config,
        HashSet<int> game,
        HashSet<int> lastDrawNumbers)
    {
        int repeated = game.Count(lastDrawNumbers.Contains);

        return repeated >= config.MinRepetition &&
               repeated <= config.MaxRepetition;
    }

    /// <summary>
    /// Validates that the generated game is not excessively similar to historical draws.
    /// </summary>
    /// <param name="history">Historical lottery draws.</param>
    /// <param name="game">The generated game.</param>
    /// <param name="gameSize">The number of selections in the game.</param>
    /// <returns>True when no historical draw exceeds the similarity threshold.</returns>
    private static bool ValidateHistorySimilarity(
        IReadOnlyList<LotteryHistory> history,
        HashSet<int> game,
        int gameSize)
    {
        if (gameSize <= 2)
            return true;

        int similarityThreshold = gameSize - 1;

        return !history.Any(draw =>
            game.Count(draw.Numbers.Contains) >= similarityThreshold);
    }

    /// <summary>
    /// Creates a consistent identifier for a game regardless of selection order.
    /// </summary>
    /// <param name="game">The generated game.</param>
    /// <returns>A string representing the sorted game numbers.</returns>
    private static string CreateGameKey(HashSet<int> game)
    {
        return string.Join(",", game.Order());
    }

    /// <summary>
    /// Generates a set of unique random numbers.
    /// </summary>
    /// <param name="count">Amount of numbers to generate.</param>
    /// <param name="minValue">Minimum value, inclusive.</param>
    /// <param name="maxValue">Maximum value, inclusive.</param>
    /// <returns>A set containing unique random numbers.</returns>
    public static HashSet<int> GenerateRandomNumbers(
        int count,
        int minValue,
        int maxValue)
    {
        ValidateInput(count, minValue, maxValue);

        HashSet<int> numbers = [];

        while (numbers.Count < count)
        {
            int number = (int)Random.Shared.NextInt64(
                minValue,
                (long)maxValue + 1);

            numbers.Add(number);
        }

        return numbers;
    }

    /// <summary>
    /// Validates input parameters for random number generation.
    /// </summary>
    /// <param name="count">Amount of numbers to generate.</param>
    /// <param name="minValue">Minimum possible value.</param>
    /// <param name="maxValue">Maximum possible value.</param>
    private static void ValidateInput(
        int count,
        int minValue,
        int maxValue)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (minValue > maxValue)
            throw new ArgumentException(
                "Minimum value cannot exceed maximum value.");

        if ((long)count > (long)maxValue - minValue + 1)
            throw new ArgumentException(
                "Count cannot exceed the available range.");
    }
}
