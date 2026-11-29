using BrazilianLotteryPlatform.Application.Common.Errors;

namespace BrazilianLotteryPlatform.Application.Common.Results;

/// <summary>
/// Represents the result of an operation without a return value.
/// </summary>
public class ResultEmpty
{
    /// <summary>
    /// Gets the error returned by the operation, or null when the operation succeeds.
    /// </summary>
    public ErrorInfo Error { get; }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess => Error is null;

    private ResultEmpty(ErrorInfo error)
    {
        Error = error;
    }

    /// <summary>
    /// Creates a successful result.
    /// </summary>
    /// <returns>A successful result.</returns>
    public static ResultEmpty Success() =>
        new(null);

    /// <summary>
    /// Creates a failed result containing the specified error.
    /// </summary>
    /// <param name="error">The error to return.</param>
    /// <returns>A failed result.</returns>
    public static ResultEmpty Failure(ErrorInfo error) =>
        new(error);
}
