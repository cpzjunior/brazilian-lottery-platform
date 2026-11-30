using BrazilianLotteryPlatform.Application.Interfaces.Providers;
using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Configuration.Options;
using CsvHelper;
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
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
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

        using StreamReader reader = new(stream);
        using CsvReader csv = CsvReader.Create(reader);

        csv.Read();
        csv.ReadHeader();

        List<LotteryHistory> history = [];

        while (csv.Read())
        {
            int draw = csv.Parse<int>(_options.DrawColumn);

            string numbersField = csv.GetString(_options.NumbersColumn)
                ?? string.Empty;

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
}