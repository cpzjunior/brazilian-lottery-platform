using BrazilianLotteryPlatform.Infrastructure.Configuration.Enums;

namespace BrazilianLotteryPlatform.Infrastructure.Configuration.Options;

/// <summary>
/// Defines the database configuration options.
/// </summary>
public sealed class DatabaseOptions
{
    /// <summary>
    /// Gets or sets the database provider.
    /// </summary>
    public DatabaseProviderType Provider { get; set; } = DatabaseProviderType.SQLite;

    /// <summary>
    /// Gets or sets the database connection string.
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;
}
