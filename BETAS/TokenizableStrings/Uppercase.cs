using System;
using BETAS.Attributes;
using BETAS.Helpers;
using StardewValley;
using StardewValley.TokenizableStrings;

namespace BETAS.TokenizableStrings;

public static class TKUppercase
{
    /// <summary>When given a string, converts it to all uppercase characters.</summary>
    /// <inheritdoc cref="T:StardewValley.TokenizableStrings.TokenParserDelegate" />
    [TKString("Uppercase")]
    public static bool Parse(string[] query, out string? replacement, Random random, Farmer player)
    {
        if (!ArgUtility.TryGetRemainder(query, 1, out var args, out var error, name: "string Text"))
        {
            return TokenParser.LogTokenError(query, error, out replacement);
        }
        
        replacement = args.ToUpperInvariant();
        return true;
    }
}