using BrazilianLotteryPlatform.Application.Common.Errors.Enums;

namespace BrazilianLotteryPlatform.Application.Common.Errors;

/// <summary>
/// Represents an error entry in the registry, containing the code, type, and error message.
/// </summary>
public record ErrorRegistryItem(
    string Code,
    ErrorType Type,
    string Message);