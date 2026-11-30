using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Configuration.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Provides lottery history data from the configured CSV source.
/// </summary>
public class LotteryHistoryProvider : ILotteryHistoryProvider
{
    private readonly LotteryHistoryProviderOptions _options;
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="LotteryHistoryProvider"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to request the CSV file.</param>
    /// <param name="options">The lottery history provider configuration.</param>
    public LotteryHistoryProvider(
        HttpClient httpClient,
        IOptions<LotteryHistoryProviderOptions> options)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    /// <summary>
    /// Imports lottery history for the specified lottery.
    /// </summary>
    /// <param name="lotteryConfig">The lottery configuration.</param>
    /// <param name="cancellationToken">The token used to cancel the operation.</param>
    /// <returns>The imported lottery history entries.</returns>
    public async Task<IReadOnlyList<LotteryHistory>> Import(
        LotteryConfig lotteryConfig,
        CancellationToken cancellationToken = default)
    {
        string modality = lotteryConfig.Id.ToLowerInvariant();

        string endpoint = _options.CsvPath.Replace(
            "{modality}",
            modality,
            StringComparison.OrdinalIgnoreCase);

        using HttpResponseMessage response = await _httpClient.GetAsync(
            endpoint,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        await using Stream stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        List<LotteryHistory> history = [];
        using StreamReader reader = new(stream);

        string headerLine = await reader.ReadLineAsync(cancellationToken);
        if (headerLine is null)
            return history;

        string[] headers = ParseCsvLine(headerLine)
            .Select(header => header.Trim().TrimStart('\uFEFF'))
            .ToArray();

        int drawIndex = Array.FindIndex(
            headers,
            header => header.Equals(
                _options.DrawColumn,
                StringComparison.OrdinalIgnoreCase));
        int numbersIndex = Array.FindIndex(
            headers,
            header => header.Equals(
                _options.NumbersColumn,
                StringComparison.OrdinalIgnoreCase));

        if (drawIndex < 0 || numbersIndex < 0)
            return history;

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            string[] fields = ParseCsvLine(line);
            if (drawIndex >= fields.Length)
                continue;

            int draw = int.Parse(fields[drawIndex], CultureInfo.InvariantCulture);
            string numbersField = numbersIndex < fields.Length
                ? fields[numbersIndex]
                : string.Empty;

            HashSet<int> numbers = numbersField
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(number => int.Parse(
                    number,
                    CultureInfo.InvariantCulture))
                .ToHashSet();

            history.Add(new LotteryHistory
            {
                LotteryConfigId = lotteryConfig.Id,
                Draw = draw,
                Numbers = numbers
            });
        }

        return history;
    }

    private static string[] ParseCsvLine(string line)
    {
        List<string> fields = [];
        System.Text.StringBuilder field = new();
        bool insideQuotes = false;

        for (int index = 0; index < line.Length; index++)
        {
            char character = line[index];

            if (character == '"')
            {
                if (insideQuotes && index + 1 < line.Length && line[index + 1] == '"')
                {
                    field.Append('"');
                    index++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (character == ',' && !insideQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        fields.Add(field.ToString());
        return fields.ToArray();
    }
}