using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Common.Results;
using Xunit;

namespace BrazilianLotteryPlatformTests.Application.Common.Results;

public class ResultEmptyTests
{
    [Fact]
    public void Success_ReturnsSuccessfulResult()
    {
        ResultEmpty result = ResultEmpty.Success();

        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_WithError_ReturnsFailedResult()
    {
        ErrorInfo error = new(
            "Conflict",
            ErrorType.Conflict,
            "State conflict.");

        ResultEmpty result = ResultEmpty.Failure(error);

        Assert.False(result.IsSuccess);
        Assert.Same(error, result.Error);
    }
}
