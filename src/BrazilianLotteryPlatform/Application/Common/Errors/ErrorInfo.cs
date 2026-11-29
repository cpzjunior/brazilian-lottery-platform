using BrazilianLotteryPlatform.Application.Common.Errors.Enums;

namespace BrazilianLotteryPlatform.Application.Common.Errors;

/// <summary>
/// Represents a structured error with a machine-readable code and a localized message resolved at runtime.
/// </summary>
public record ErrorInfo(
    string Code,
    ErrorType Type,
    string Message);
