namespace BrazilianLotteryPlatform.Infrastructure.Configuration.Options;

/// <summary>
/// Defines the configuration options for the lottery history provider.
/// </summary>
public sealed class LotteryHistoryProviderOptions
{
    /// <summary>
    /// Gets or sets the provider base URL.
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the path to the CSV file containing the lottery history.
    /// </summary>
    public string CsvPath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSV column containing the draw number.
    /// </summary>
    public string DrawColumn { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the CSV column containing the drawn numbers.
    /// </summary>
    public string NumbersColumn { get; set; } = string.Empty;
}