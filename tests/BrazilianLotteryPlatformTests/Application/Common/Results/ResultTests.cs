using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Common.Results;

public class ResultTests
{
    [Fact]
    public void Success_WithValue_ReturnsSuccessfulResult()
    {
        const string value = "result";

        Result<string> result = Result<string>.Success(value);

        Assert.True(result.IsSuccess);
        Assert.Equal(value, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Success_WithNullReferenceValue_ReturnsSuccessfulResult()
    {
        Result<string> result = Result<string>.Success(null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_WithError_ReturnsFailedResultAndDefaultValue()
    {
        ErrorInfo error = new(
            "NotFound",
            ErrorType.NotFound,
            "Resource not found.");

        Result<int> result = Result<int>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.Equal(0, result.Value);
        Assert.Same(error, result.Error);
    }

    [Fact]
    public void Failure_WithReferenceType_ReturnsDefaultValue()
    {
        ErrorInfo error = new(
            "Forbidden",
            ErrorType.Forbidden,
            "Access denied.");

        Result<string> result = Result<string>.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Same(error, result.Error);
    }
}
