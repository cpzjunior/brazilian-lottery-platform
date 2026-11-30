using BrazilianLotteryPlatform.Application.Common.Errors;
using System.Collections.Generic;

namespace BrazilianLotteryPlatform.Application.Interfaces.Resolvers;

/// <summary>
/// Defines a resolver for retrieving error info from a string error code.
/// </summary>
public interface IErrorInfoResolver
{
    /// <summary>
    /// Resolves an error code to an ErrorInfo object, using the provided locale for message localization and optional field names for context.
    /// </summary>
    /// <param name="errorCode">The error code to resolve.</param>
    /// <param name="replaces">Optional values to replace placeholders in the error message.</param>
    /// <returns>An ErrorInfo object containing the resolved error information.</returns>
    ErrorInfo Resolve(string errorCode, Dictionary<string, string> replaces = null);
}
