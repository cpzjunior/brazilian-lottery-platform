using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Common.Errors;

/// <summary>
/// Static registry of all error codes and their localized Message.
/// </summary>
public static class ErrorRegistry
{
    /// <summary>
    /// Gets all predefined error entries keyed by error code.
    /// </summary>
    public static readonly IReadOnlyDictionary<ErrorCode, ErrorRegistryItem> Errors =
    new Dictionary<ErrorCode, ErrorRegistryItem>
    {
        [ErrorCode.BadRequest] = new ErrorRegistryItem
        (
            Code: ErrorCode.BadRequest.ToString(),
            Type: ErrorType.BadRequest,
            Message: "Bad request."
        ),
        [ErrorCode.Unauthorized] = new ErrorRegistryItem
        (
            Code: ErrorCode.Unauthorized.ToString(),
            Type: ErrorType.Unauthorized,
            Message: "Unauthorized."
        ),
        [ErrorCode.Forbidden] = new ErrorRegistryItem
        (
            Code: ErrorCode.Forbidden.ToString(),
            Type: ErrorType.Forbidden,
            Message: "Access denied."
        ),
        [ErrorCode.NotFound] = new ErrorRegistryItem
        (
            Code: ErrorCode.NotFound.ToString(),
            Type: ErrorType.NotFound,
            Message: "Resource not found."
        ),
        [ErrorCode.Conflict] = new ErrorRegistryItem
        (
            Code: ErrorCode.Conflict.ToString(),
            Type: ErrorType.Conflict,
            Message: "State conflict."
        ),
        [ErrorCode.UnprocessableContent] = new ErrorRegistryItem
        (
            Code: ErrorCode.UnprocessableContent.ToString(),
            Type: ErrorType.UnprocessableContent,
            Message: "Unprocessable entity."
        ),
        [ErrorCode.TooManyRequests] = new ErrorRegistryItem
        (
            Code: ErrorCode.TooManyRequests.ToString(),
            Type: ErrorType.TooManyRequests,
            Message: "Too many requests."
        ),
        [ErrorCode.UnknownError] = new ErrorRegistryItem
        (
            Code: ErrorCode.UnknownError.ToString(),
            Type: ErrorType.InternalServerError,
            Message: "Unknown error."
        ),
        [ErrorCode.InvalidRequest] = new ErrorRegistryItem
        (
            Code: ErrorCode.InvalidRequest.ToString(),
            Type: ErrorType.BadRequest,
            Message: "Request body is invalid."
        ),
        [ErrorCode.SavingError] = new ErrorRegistryItem
        (
            Code: ErrorCode.SavingError.ToString(),
            Type: ErrorType.InternalServerError,
            Message: "An error occurred while trying to save the record."
        ),
    };
}
