namespace BrazilianLotteryPlatform.Application.Common.Errors.Enums;

/// <summary>
/// Predefined application error codes.
/// </summary>
public enum ErrorCode
{
    /// <summary>
    /// Indicates a bad request
    /// </summary>
    BadRequest,

    /// <summary>
    /// Indicates that authentication is required or has failed.
    /// </summary>
    Unauthorized,

    /// <summary>
    /// Indicates that the authenticated user lacks permission to perform the action.
    /// </summary>
    Forbidden,

    /// <summary>
    /// Indicates that the requested resource could not be found.
    /// </summary>
    NotFound,

    /// <summary>
    /// Indicates a conflict with the current state of the resource.
    /// </summary>
    Conflict,

    /// <summary>
    /// Indicates that the request is syntactically valid but cannot be processed.
    /// </summary>
    UnprocessableContent,

    /// <summary>
    /// Indicates that the request limit has been exceeded.
    /// </summary>
    TooManyRequests,

    /// <summary>
    /// Indicates an unexpected application error.
    /// </summary>
    UnknownError,

    /// <summary>
    /// Indicates that the request data is invalid.
    /// </summary>
    InvalidRequest,

    /// <summary>
    /// Indicates that a record could not be saved.
    /// </summary>
    SavingError,
}
