#nullable enable

using BrazilianLotteryPlatform.Infrastructure.Configuration.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrazilianLotteryPlatform.Infrastructure.Logging;

/// <summary>
/// Logs HTTP requests, responses, and unhandled exceptions.
/// </summary>
public sealed class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly LoggingOptions _loggingOptions;
    private readonly ILogger<LoggingMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoggingMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the request pipeline.</param>
    /// <param name="options">The logging configuration options.</param>
    /// <param name="logger">The logger instance.</param>
    public LoggingMiddleware(
        RequestDelegate next,
        IOptions<LoggingOptions> options,
        ILogger<LoggingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _loggingOptions = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Processes an HTTP request and logs its request and response details.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        if (!_loggingOptions.Enabled)
        {
            await _next(context);
            return;
        }

        Stopwatch stopwatch = Stopwatch.StartNew();

        string? requestBody = await ReadRequestBody(context.Request);

        Dictionary<string, string[]>? requestHeaders =
            _loggingOptions.IncludeHeaders
                ? context.Request.Headers.ToDictionary(
                    header => header.Key,
                    header => header.Value
                        .Where(value => value is not null)
                        .Select(value => value!)
                        .ToArray())
                : null;

        Stream originalResponseBody = context.Response.Body;

        bool isMcpRequest = context.Request.Path.StartsWithSegments("/mcp");
        bool captureResponseBody = _loggingOptions.IncludeResponseBody && !isMcpRequest;

        await using MemoryStream responseBody = new();

        if (captureResponseBody)
            context.Response.Body = responseBody;

        try
        {
            _logger.LogInformation(
                "HTTP Request: {Method} {Path}{QueryString} | IP: {RemoteIpAddress} | Headers: {@Headers} | Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Request.QueryString,
                context.Connection.RemoteIpAddress?.ToString(),
                requestHeaders,
                requestBody);

            await _next(context);

            stopwatch.Stop();

            string? responseContent = null;

            if (captureResponseBody)
            {
                if (IsTextContent(context.Response.ContentType))
                {
                    responseBody.Position = 0;
                    responseContent = await ReadStream(responseBody);
                }

                responseBody.Position = 0;

                await responseBody.CopyToAsync(
                    originalResponseBody,
                    context.RequestAborted);
            }

            _logger.LogInformation(
                "HTTP Response: {Method} {Path} | Status: {StatusCode} | Duration: {ElapsedMilliseconds}ms | Body: {Body}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds,
                responseContent);
        }
        catch (Exception exception)
        {
            stopwatch.Stop();

            _logger.LogError(
                exception,
                "HTTP Exception: {Method} {Path} | Duration: {ElapsedMilliseconds}ms",
                context.Request.Method,
                context.Request.Path,
                stopwatch.ElapsedMilliseconds);

            throw;
        }
        finally
        {
            if (captureResponseBody)
                context.Response.Body = originalResponseBody;
        }
    }

    /// <summary>
    /// Reads the request body without consuming the original stream.
    /// </summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The request body content.</returns>
    private async Task<string?> ReadRequestBody(HttpRequest request)
    {
        if (!_loggingOptions.IncludeRequestBody ||
            !IsTextContent(request.ContentType) ||
            request.ContentLength is null or 0 ||
            request.ContentLength > _loggingOptions.MaxBodySize)
            return null;

        request.EnableBuffering();
        request.Body.Position = 0;

        string body = await ReadStream(request.Body);

        request.Body.Position = 0;

        return body;
    }

    /// <summary>
    /// Reads a stream up to the configured maximum body size.
    /// </summary>
    /// <param name="stream">The stream to read.</param>
    /// <returns>The stream content.</returns>
    private async Task<string> ReadStream(Stream stream)
    {
        using StreamReader reader = new(
            stream,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            leaveOpen: true);

        char[] buffer = new char[_loggingOptions.MaxBodySize];

        int read = await reader.ReadBlockAsync(buffer);

        return new string(buffer, 0, read);
    }

    /// <summary>
    /// Determines whether a content type represents textual data.
    /// </summary>
    /// <param name="contentType">The content type.</param>
    /// <returns>True when the content type is textual.</returns>
    private static bool IsTextContent(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        return contentType.StartsWith("text/", StringComparison.OrdinalIgnoreCase) ||
               contentType.Contains("json", StringComparison.OrdinalIgnoreCase) ||
               contentType.Contains("xml", StringComparison.OrdinalIgnoreCase) ||
               contentType.Contains("form-urlencoded", StringComparison.OrdinalIgnoreCase);
    }
}
