using BrazilianLotteryPlatform.Application.Common.Errors;

namespace BrazilianLotteryPlatform.Application.Common.Results;

/// <summary>
/// Represents the result of an operation.
/// </summary>
public class Result<T>
{
    /// <summary>
    /// Gets the value returned by the operation.
    /// </summary>
    public T Value { get; }

    /// <summary>
    /// Gets the error returned by the operation, or null when the operation succeeds.
    /// </summary>
    public ErrorInfo Error { get; }

    /// <summary>
    /// Gets a value indicating whether the operation succeeded.
    /// </summary>
    public bool IsSuccess => Error is null;

    private Result(T value, ErrorInfo error)
    {
        Value = value;
        Error = error;
    }

    /// <summary>
    /// Creates a successful result containing the specified value.
    /// </summary>
    /// <param name="value">The value to return.</param>
    /// <returns>A successful result.</returns>
    public static Result<T> Success(T value) =>
        new(value, null);

    /// <summary>
    /// Creates a failed result containing the specified error.
    /// </summary>
    /// <param name="error">The error to return.</param>
    /// <returns>A failed result.</returns>
    public static Result<T> Failure(ErrorInfo error) =>
        new(default, error);
}
