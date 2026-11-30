using BrazilianLotteryPlatform.Domain.Entities;
using BrazilianLotteryPlatform.Infrastructure.Configuration.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace BrazilianLotteryPlatformTests.Infrastructure.Providers;

public class LotteryHistoryProviderTests
{
    [Fact]
    public void Constructor_NullHttpClient_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new LotteryHistoryProvider(null!, CreateOptions()));
    }

    [Fact]
    public void Constructor_NullOptions_ThrowsArgumentNullException()
    {
        using HttpClient httpClient = new(new StubHttpMessageHandler());

        Assert.Throws<ArgumentNullException>(
            () => new LotteryHistoryProvider(httpClient, null!));
    }

    [Fact]
    public async Task Import_ValidCsv_ReturnsDrawHistoryForRequestedModality()
    {
        const string csv = "concurso,dezenas\n1,01 02 03 04 05 06\n2,07 08 09 10 11 12\n";
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, csv);
        using HttpClient httpClient = new(handler)
        {
            BaseAddress = new Uri("https://example.test/")
        };
        LotteryHistoryProvider provider = new(httpClient, CreateOptions());
        LotteryConfig config = CreateConfig("Mega-Sena");

        IReadOnlyList<LotteryHistory> result = await provider.Import(config);

        Assert.Equal(2, result.Count);
        Assert.Equal("Mega-Sena", result[0].LotteryConfigId);
        Assert.Equal(1, result[0].Draw);
        Assert.Equal([1, 2, 3, 4, 5, 6], result[0].Numbers.Order());
        Assert.Equal(2, result[1].Draw);
        Assert.Equal([7, 8, 9, 10, 11, 12], result[1].Numbers.Order());
        Assert.Equal("/dados-abertos/mega-sena/concursos.csv", handler.RequestPath);
    }

    [Fact]
    public async Task Import_CsvWithBlankNumbers_ReturnsEmptyNumberSet()
    {
        const string csv = "concurso,dezenas\n15,\n";
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, csv);
        using HttpClient httpClient = new(handler)
        {
            BaseAddress = new Uri("https://example.test/")
        };
        LotteryHistoryProvider provider = new(httpClient, CreateOptions());

        IReadOnlyList<LotteryHistory> result =
            await provider.Import(CreateConfig("lotofacil"));

        LotteryHistory history = Assert.Single(result);
        Assert.Equal(15, history.Draw);
        Assert.Empty(history.Numbers);
    }

    [Fact]
    public async Task Import_HttpError_ThrowsHttpRequestException()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, "not found");
        using HttpClient httpClient = new(handler)
        {
            BaseAddress = new Uri("https://example.test/")
        };
        LotteryHistoryProvider provider = new(httpClient, CreateOptions());

        await Assert.ThrowsAsync<HttpRequestException>(
            () => provider.Import(CreateConfig("lotofacil")));
    }

    [Fact]
    public async Task Import_CancelledRequest_ThrowsTaskCanceledException()
    {
        StubHttpMessageHandler handler = new()
        {
            ResponseFactory = async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return new HttpResponseMessage(HttpStatusCode.OK);
            }
        };
        using HttpClient httpClient = new(handler)
        {
            BaseAddress = new Uri("https://example.test/")
        };
        LotteryHistoryProvider provider = new(httpClient, CreateOptions());
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => provider.Import(CreateConfig("lotofacil"), cancellation.Token));
    }

    private static IOptions<LotteryHistoryProviderOptions> CreateOptions()
    {
        return Options.Create(new LotteryHistoryProviderOptions
        {
            BaseUrl = "https://example.test/",
            CsvPath = "dados-abertos/{modality}/concursos.csv",
            DrawColumn = "concurso",
            NumbersColumn = "dezenas"
        });
    }

    private static LotteryConfig CreateConfig(string id)
    {
        return new LotteryConfig
        {
            Id = id,
            Name = id,
            MinNumbersPerGame = 6,
            MaxNumbersPerGame = 15,
            MinValue = 1,
            MaxValue = 60,
            BasePrice = 6m
        };
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpStatusCode statusCode;
        private readonly string content;

        public StubHttpMessageHandler()
        {
            statusCode = HttpStatusCode.OK;
            content = string.Empty;
        }

        public StubHttpMessageHandler(HttpStatusCode statusCode, string content)
        {
            this.statusCode = statusCode;
            this.content = content;
        }

        public string RequestPath { get; private set; }

        public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>
            ResponseFactory
        { get; set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestPath = request.RequestUri?.AbsolutePath;

            if (ResponseFactory is not null)
                return ResponseFactory(request, cancellationToken);

            HttpResponseMessage response = new(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, "text/csv")
            };
            return Task.FromResult(response);
        }
    }
}
