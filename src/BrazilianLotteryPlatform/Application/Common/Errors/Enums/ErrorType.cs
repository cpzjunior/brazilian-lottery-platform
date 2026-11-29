namespace BrazilianLotteryPlatform.Application.Common.Errors.Enums;

/// <summary>
/// Classifies the nature of an error. Each value corresponds directly to an HTTP status code,
/// allowing consumers to cast to int for the response status.
/// </summary>
public enum ErrorType
{
    /// <summary>
    /// Indicates an unknown error type.
    /// </summary>
    Unknown = 0,

    // 4xx - Client errors

    /// <summary>
    /// Indicates a bad request.
    /// </summary>
    BadRequest = 400,

    /// <summary>
    /// Indicates that authentication is required or has failed.
    /// </summary>
    Unauthorized = 401,

    /// <summary>
    /// Indicates that the authenticated user lacks permission to perform the action.
    /// </summary>
    Forbidden = 403,

    /// <summary>
    /// Indicates that the requested resource could not be found.
    /// </summary>
    NotFound = 404,

    /// <summary>
    /// Indicates a conflict with the current state of the resource.
    /// </summary>
    Conflict = 409,

    /// <summary>
    /// Indicates that the request is valid but cannot be processed.
    /// </summary>
    UnprocessableContent = 422,

    /// <summary>
    /// Indicates that the request limit has been exceeded.
    /// </summary>
    TooManyRequests = 429,

    // 5xx - Server errors
    /// <summary>
    /// Indicates an internal server error.
    /// </summary>
    InternalServerError = 500,

    /// <summary>
    /// Indicates that a required service is unavailable.
    /// </summary>
    ServiceUnavailable = 503,

    /// <summary>
    /// Indicates that a gateway timed out while waiting for a response.
    /// </summary>
    GatewayTimeout = 504,
}
