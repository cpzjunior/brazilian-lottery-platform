using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Resolvers;
using System.Collections.Generic;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Resolvers;

public class ErrorInfoResolverTests
{
    private readonly ErrorInfoResolver resolver = new();

    [Theory]
    [InlineData("Unauthorized", "Unauthorized", ErrorType.Unauthorized, "Unauthorized.")]
    [InlineData("forbidden", "Forbidden", ErrorType.Forbidden, "Access denied.")]
    [InlineData("NOTFOUND", "NotFound", ErrorType.NotFound, "Resource not found.")]
    [InlineData("Conflict", "Conflict", ErrorType.Conflict, "State conflict.")]
    [InlineData("UnprocessableCode", "UnprocessableCode", ErrorType.UnprocessableContent, "Unprocessable entity.")]
    [InlineData("TooManyRequests", "TooManyRequests", ErrorType.TooManyRequests, "Too many requests.")]
    [InlineData("InvalidRequest", "InvalidRequest", ErrorType.BadRequest, "Request body is invalid.")]
    [InlineData("SavingError", "SavingError", ErrorType.InternalServerError, "An error occurred while trying to save the record.")]
    public void Resolve_KnownErrorCode_ReturnsRegisteredErrorInfo(
        string errorCode,
        string expectedCode,
        ErrorType expectedType,
        string expectedMessage)
    {
        ErrorInfo result = resolver.Resolve(errorCode);

        Assert.Equal(expectedCode, result.Code);
        Assert.Equal(expectedType, result.Type);
        Assert.Equal(expectedMessage, result.Message);
    }

    [Theory]
    [InlineData("unknown-code")]
    [InlineData("")]
    [InlineData(null)]
    public void Resolve_InvalidErrorCode_ReturnsUnknownError(string errorCode)
    {
        ErrorInfo result = resolver.Resolve(errorCode!);

        Assert.Equal("UnknownError", result.Code);
        Assert.Equal(ErrorType.InternalServerError, result.Type);
        Assert.Equal("Unknown error.", result.Message);
    }

    [Fact]
    public void Resolve_EnumValueMissingFromRegistry_ReturnsUnknownError()
    {
        ErrorInfo result = resolver.Resolve(nameof(ErrorCode.FieldRequired));

        Assert.Equal("UnknownError", result.Code);
        Assert.Equal(ErrorType.InternalServerError, result.Type);
        Assert.Equal("Unknown error.", result.Message);
    }

    [Fact]
    public void Resolve_WithReplacements_ReturnsResolvedErrorInfo()
    {
        ErrorInfo result = resolver.Resolve(
            nameof(ErrorCode.NotFound),
            new Dictionary<string, string>
            {
                ["field"] = "Lottery"
            });

        Assert.Equal("NotFound", result.Code);
        Assert.Equal(ErrorType.NotFound, result.Type);
        Assert.Equal("Resource not found.", result.Message);
    }
}