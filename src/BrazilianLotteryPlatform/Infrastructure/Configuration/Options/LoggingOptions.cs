namespace BrazilianLotteryPlatform.Infrastructure.Configuration.Options;

/// <summary>
/// Defines the configuration options for HTTP request and response logging.
/// </summary>
public sealed class LoggingOptions
{
    /// <summary>
    /// Gets or sets whether request and response logging is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the directory where log files are stored.
    /// </summary>
    public string Directory { get; set; } = "Logs";

    /// <summary>
    /// Gets or sets whether request bodies are logged.
    /// </summary>
    public bool IncludeRequestBody { get; set; } = true;

    /// <summary>
    /// Gets or sets whether response bodies are logged.
    /// </summary>
    public bool IncludeResponseBody { get; set; } = true;

    /// <summary>
    /// Gets or sets whether HTTP headers are logged.
    /// </summary>
    public bool IncludeHeaders { get; set; } = true;

    /// <summary>
    /// Gets or sets the maximum body size to capture, in bytes.
    /// </summary>
    public int MaxBodySize { get; set; } = 65536;

    /// <summary>
    /// Gets or sets the maximum log file size, in megabytes.
    /// </summary>
    public int MaxFileSizeMb { get; set; } = 10;

    /// <summary>
    /// Gets or sets the number of retained log files.
    /// </summary>
    public int RetainedFileCount { get; set; } = 7;
}
