using BrazilianLotteryPlatform.Application.Common.Errors;
using BrazilianLotteryPlatform.Application.Common.Errors.Enums;
using BrazilianLotteryPlatform.Application.Interfaces.Resolvers;
using System;
using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Resolvers;

/// <summary>
/// Resolves error information from string-based codes using a static registry.
/// </summary>
public sealed class ErrorInfoResolver : IErrorInfoResolver
{
    /// <inheritdoc />
    public ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null)
    {
        if (!Enum.TryParse(errorCode, ignoreCase: true, out ErrorCode parsedCode) ||
            !ErrorRegistry.Errors.TryGetValue(parsedCode, out ErrorRegistryItem errorRegistryItem))
        {
            errorRegistryItem = ErrorRegistry.Errors[ErrorCode.UnknownError];
        }

        return new ErrorInfo
        (
            Code: errorRegistryItem.Code,
            Type: errorRegistryItem.Type,
            Message: errorRegistryItem.Message
        );
    }
}