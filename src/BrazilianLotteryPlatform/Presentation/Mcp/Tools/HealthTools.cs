using ModelContextProtocol.Server;
using System;
using System.ComponentModel;

namespace BrazilianLotteryPlatform.Presentation.Mcp.Tools;

/// <summary>
/// Provides MCP tools for application health checks.
/// </summary>
[McpServerToolType]
public class HealthTools
{
    /// <summary>
    /// Retrieves the application health status.
    /// </summary>
    [McpServerTool]
    [Description("Returns the application health status and the current UTC timestamp.")]
    public static object GetHealth()
    {
        return new
        {
            Status = "Healthy",
            Timestamp = DateTimeOffset.UtcNow
        };
    }
}
