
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
    private const int MaximumFailuresPerOverlapLimit = 200;

    /// <summary>
    /// Generates lottery games using weighted random selection and configured validation rules.
    /// </summary>
    /// <remarks>
    /// When requested, the numbers shared by any two games are limited in the same proportion that
    /// <see cref="LotteryConfig.MaxRepetition"/> has to the base game size. Fixed numbers do not count.
    /// The limit is raised one number at a time when no more games fit in it.
    /// </remarks>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="historyList">Historical lottery draws for reference.</param>
    /// <param name="scoreList">Numbers with their associated scores.</param>
    /// <param name="numberOfGames">Number of games to generate.</param>
    /// <param name="numbersPerGame">Number of selections in each game. Defaults to the configured minimum.</param>
    /// <param name="random">The random number generator.</param>
    /// <param name="fixedNumbers">Numbers to include in at least one game.</param>
    /// <param name="fixedNumbersInAllGames">Whether to include fixed numbers in every game.</param>
    /// <param name="previousGames">Games already generated, which the new games must also differ from.</param>
    /// <param name="limitOverlap">Whether to limit the numbers shared by any two games.</param>
    /// <returns>A collection of unique games represented as sets of numbers.</returns>
    public static IReadOnlyList<HashSet<int>> GenerateLotteryNumbers(
        LotteryConfig config,
        IEnumerable<LotteryHistory> historyList,
        IEnumerable<NumberScore> scoreList,
        int numberOfGames,
        int? numbersPerGame = null,
        Random random = null,
        IEnumerable<int> fixedNumbers = null,
        bool fixedNumbersInAllGames = false,
        IReadOnlyList<HashSet<int>> previousGames = null,
        bool limitOverlap = false)
    {
        if (numberOfGames <= 0)
            return [];

        List<LotteryHistory> history = historyList
            .OrderByDescending(draw => draw.Draw)
            .ToList();

        return GenerateFromOrderedHistory(
            config,
            history,
            scoreList,
            numberOfGames,
            numbersPerGame,
            random,
            fixedNumbers,
            fixedNumbersInAllGames,
            previousGames,
            limitOverlap);
    }

    /// <summary>
    /// Generates lottery games from a history that is already ordered from the most recent draw.
    /// </summary>
    /// <remarks>
    /// Used by historical simulations, which reuse the same ordered history for every draw
    /// instead of copying and sorting it again.
    /// </remarks>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="history">Historical lottery draws, most recent first.</param>
    /// <param name="scoreList">Numbers with their associated scores.</param>
    /// <param name="numberOfGames">Number of games to generate.</param>
    /// <param name="numbersPerGame">Number of selections in each game. Defaults to the configured minimum.</param>
    /// <param name="random">The random number generator.</param>
    /// <param name="fixedNumbers">Numbers to include in at least one game.</param>
    /// <param name="fixedNumbersInAllGames">Whether to include fixed numbers in every game.</param>
    /// <param name="previousGames">Games already generated, which the new games must also differ from.</param>
    /// <param name="limitOverlap">Whether to limit the numbers shared by any two games.</param>
    /// <returns>A collection of unique games represented as sets of numbers.</returns>
    internal static IReadOnlyList<HashSet<int>> GenerateFromOrderedHistory(
        LotteryConfig config,
        IReadOnlyList<LotteryHistory> history,
        IEnumerable<NumberScore> scoreList,
        int numberOfGames,
        int? numbersPerGame = null,
        Random random = null,
        IEnumerable<int> fixedNumbers = null,
        bool fixedNumbersInAllGames = false,
        IReadOnlyList<HashSet<int>> previousGames = null,
        bool limitOverlap = false)
    {
        if (numberOfGames <= 0)
            return [];

        random ??= Random.Shared;

        int gameSize = numbersPerGame ?? config.MinNumbersPerGame;

        if (gameSize < config.MinNumbersPerGame ||
            gameSize > config.MaxNumbersPerGame)
        {
            return [];
        }

        List<NumberScore> scores = scoreList
            .Where(score => score.Number >= config.MinValue &&
                            score.Number <= config.MaxValue)
            .GroupBy(score => score.Number)
            .Select(group => group.First())
            .ToList();

        HashSet<int> requiredNumbers = (fixedNumbers ?? [])
            .Where(number => number >= config.MinValue &&
                             number <= config.MaxValue)
            .ToHashSet();

        if (requiredNumbers.Count > gameSize)
            return [];

        HashSet<int> lastDrawNumbers = history
            .FirstOrDefault()?.Numbers ?? [];

        LotteryGameFilter filter = LotteryFilterHelper.CreateFilter(config, gameSize);

        int maximumAttempts = (int)Math.Min(
            int.MaxValue,
            Math.Max(MinimumAttempts, (long)numberOfGames * AttemptsPerGame));

        List<HashSet<int>> games = [];
        HashSet<string> generatedGames = (previousGames ?? [])
            .Select(CreateGameKey)
            .ToHashSet();

        List<OverlapReference> overlapReferences = limitOverlap
            ? (previousGames ?? [])
                .Select(game => CreateOverlapReference(config, game, gameSize, requiredNumbers))
                .ToList()
            : [];

        // Raising the limit up to the game size uses at most about half of the attempts,
        // so the limit alone does not reduce the number of games returned.
        int failuresPerOverlapLimit = Math.Clamp(
            maximumAttempts / (2 * (gameSize + 1)),
            1,
            MaximumFailuresPerOverlapLimit);

        int overlapSlack = 0;
        int consecutiveFailures = 0;

        for (int attempt = 0;
             attempt < maximumAttempts && games.Count < numberOfGames;
             attempt++)
        {
            if (consecutiveFailures >= failuresPerOverlapLimit)
            {
                overlapSlack++;
                consecutiveFailures = 0;
            }

            // Reset below when the attempt produces a valid game.
            consecutiveFailures++;

            bool applyFixedNumbers =
                fixedNumbersInAllGames || games.Count == 0;

            HashSet<int> game = applyFixedNumbers
                ? [.. requiredNumbers]
                : [];

            List<NumberScore> availableScores = scores
                .Where(score => !game.Contains(score.Number))
                .ToList();

            int additionalNumbersCount = gameSize - game.Count;

            if (availableScores.Count < additionalNumbersCount)
                return games;

            game.UnionWith(
                SelectWeightedNumbers(
                    availableScores,
                    additionalNumbersCount,
                    random,
                    overlapReferences,
                    overlapSlack));

            if (game.Count != gameSize)
                continue;

            if (!ValidateParity(filter, game))
                continue;

            if (!ValidateSum(filter, game))
                continue;

            if (!ValidateBins(config, filter, game))
                continue;

            if (!ValidateRepetition(filter, game, lastDrawNumbers))
                continue;

            if (!ValidateHistorySimilarity(history, game, gameSize))
                continue;

            string gameKey = CreateGameKey(game);

            if (!generatedGames.Add(gameKey))
                continue;

            games.Add(game);
            consecutiveFailures = 0;

            if (limitOverlap)
            {
                overlapReferences.Add(
                    CreateOverlapReference(config, game, gameSize, requiredNumbers));
            }
        }

        return games;
    }

    /// <summary>
    /// Creates the reference used to limit the numbers a new game shares with an existing one.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="existingGame">The game already generated.</param>
    /// <param name="gameSize">The number of selections in the new game.</param>
    /// <param name="fixedNumbers">The fixed numbers, which do not count as shared.</param>
    /// <returns>The countable numbers of the existing game and how many of them can be shared.</returns>
    private static OverlapReference CreateOverlapReference(
        LotteryConfig config,
        HashSet<int> existingGame,
        int gameSize,
        HashSet<int> fixedNumbers)
    {
        HashSet<int> numbers = existingGame
            .Where(number => !fixedNumbers.Contains(number))
            .ToHashSet();

        double proportion = (double)config.MaxRepetition / Math.Max(1, config.MinNumbersPerGame);

        int limit = (int)Math.Round(
            proportion * Math.Min(gameSize, existingGame.Count),
            MidpointRounding.AwayFromZero);

        // Two games that together exceed the range always share numbers.
        int rangeSize = config.MaxValue - config.MinValue + 1;
        int unavoidable = gameSize + numbers.Count - rangeSize;

        return new OverlapReference(numbers, Math.Max(0, Math.Max(limit, unavoidable)));
    }

    /// <summary>
    /// Selects unique numbers using weighted random selection without replacement.
    /// </summary>
    /// <param name="scores">The available numbers and their scores.</param>
    /// <param name="count">The number of selections required.</param>
    /// <param name="random">The random number generator.</param>
    /// <param name="overlapReferences">The existing games whose shared numbers are limited.</param>
    /// <param name="overlapSlack">How many shared numbers are allowed above each limit.</param>
    /// <returns>A set with the selected numbers, smaller than requested when the limits leave no candidates.</returns>
    private static HashSet<int> SelectWeightedNumbers(
        IReadOnlyList<NumberScore> scores,
        int count,
        Random random,
        IReadOnlyList<OverlapReference> overlapReferences,
        int overlapSlack)
    {
        List<(int Number, double Weight)> candidates = scores
            .Select(score => (
                score.Number,
                double.IsFinite(score.Score) && score.Score > 0
                    ? score.Score
                    : 0))
            .ToList();

        HashSet<int> selected = [];
        int[] remainingOverlaps = new int[overlapReferences.Count];

        for (int index = 0; index < overlapReferences.Count; index++)
        {
            OverlapReference reference = overlapReferences[index];
            remainingOverlaps[index] = reference.Limit + overlapSlack;

            if (remainingOverlaps[index] == 0)
                candidates.RemoveAll(candidate => reference.Numbers.Contains(candidate.Number));
        }

        while (selected.Count < count && candidates.Count > 0)
        {
            double totalWeight = candidates.Sum(candidate => candidate.Weight);

            int selectedIndex;

            if (totalWeight <= 0 || !double.IsFinite(totalWeight))
            {
                selectedIndex = random.Next(candidates.Count);
            }
            else
            {
                double threshold = random.NextDouble() * totalWeight;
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

            int selectedNumber = candidates[selectedIndex].Number;

            selected.Add(selectedNumber);
            candidates.RemoveAt(selectedIndex);

            for (int index = 0; index < overlapReferences.Count; index++)
            {
                OverlapReference reference = overlapReferences[index];

                // Once the limit is reached, no other number of that game can be selected.
                if (reference.Numbers.Contains(selectedNumber) && --remainingOverlaps[index] == 0)
                    candidates.RemoveAll(candidate => reference.Numbers.Contains(candidate.Number));
            }
        }

        return selected;
    }

    /// <summary>
    /// Validates the balance between even and odd selections in a game.
    /// </summary>
    /// <param name="filter">Validation limits for the game size.</param>
    /// <param name="game">The generated game.</param>
    /// <returns>True when neither the even nor the odd count exceeds the parity limit.</returns>
    private static bool ValidateParity(
        LotteryGameFilter filter,
        HashSet<int> game)
    {
        int evenCount = game.Count(number => number % 2 == 0);
        int oddCount = game.Count - evenCount;

        return Math.Max(evenCount, oddCount) <= filter.MaxParity;
    }

    /// <summary>
    /// Validates the sum of the selected numbers.
    /// </summary>
    /// <param name="filter">Validation limits for the game size.</param>
    /// <param name="game">The generated game.</param>
    /// <returns>True when the sum constraints are satisfied.</returns>
    private static bool ValidateSum(
        LotteryGameFilter filter,
        HashSet<int> game)
    {
        int sum = game.Sum();

        return sum >= filter.MinSum &&
               sum <= filter.MaxSum;
    }

    /// <summary>
    /// Validates the distribution of selected numbers across the configured range bins.
    /// </summary>
    /// <param name="config">Lottery configuration settings.</param>
    /// <param name="filter">Validation limits for the game size.</param>
    /// <param name="game">The generated game.</param>
    /// <returns>True when the bin coverage constraints are satisfied.</returns>
    private static bool ValidateBins(
        LotteryConfig config,
        LotteryGameFilter filter,
        HashSet<int> game)
    {
        int coveredBins = game
            .Select(number => LotteryFilterHelper.GetBin(config, filter.BinCount, number))
            .Distinct()
            .Count();

        return coveredBins >= filter.MinBins &&
               coveredBins <= filter.MaxBins;
    }

    /// <summary>
    /// Validates the number of selections repeated from the latest draw.
    /// </summary>
    /// <param name="filter">Validation limits for the game size.</param>
    /// <param name="game">The generated game.</param>
    /// <param name="lastDrawNumbers">Numbers from the latest draw.</param>
    /// <returns>True when the repetition constraints are satisfied.</returns>
    private static bool ValidateRepetition(
        LotteryGameFilter filter,
        HashSet<int> game,
        HashSet<int> lastDrawNumbers)
    {
        int repeated = game.Count(lastDrawNumbers.Contains);

        return repeated >= filter.MinRepetition &&
               repeated <= filter.MaxRepetition;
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

        // A draw is too similar when at most one selection is missing from it.
        const int allowedMisses = 1;

        for (int index = 0; index < history.Count; index++)
        {
            HashSet<int> drawNumbers = history[index].Numbers;

            if (drawNumbers.Count < similarityThreshold)
                continue;

            int misses = 0;

            foreach (int number in game)
            {
                if (!drawNumbers.Contains(number) && ++misses > allowedMisses)
                    break;
            }

            if (misses <= allowedMisses)
                return false;
        }

        return true;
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
    /// Represents an existing game and the limit of numbers a new game can share with it.
    /// </summary>
    /// <param name="Numbers">The numbers of the existing game that count as shared.</param>
    /// <param name="Limit">The maximum number of shared numbers.</param>
    private sealed record OverlapReference(HashSet<int> Numbers, int Limit);
}
