using System;
using BETAS.Attributes;
using BETAS.Helpers;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace BETAS.TokenizableStrings;

public static class TKLowercase
{
    /// <summary>When given a string, converts it to all lowercase characters.</summary>
    /// <inheritdoc cref="T:StardewValley.TokenizableStrings.TokenParserDelegate" />
    [TKString("Lowercase")]
    public static bool Parse(string[] query, out string? replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetRemainder(query, 1, out var args, out var error, name: "string Text"))
        {
            return TokenParser.LogTokenError(query, error, out replacement);
        }
        
        replacement = args.ToLowerInvariant();
        return true;
    }
}