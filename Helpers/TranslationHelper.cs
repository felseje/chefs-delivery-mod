using System;
using StardewModdingAPI;

namespace ChefsDelivery.Helpers;

public class TranslationHelper(ITranslationHelper translation)
{
    private readonly ITranslationHelper _translation =
        translation ?? throw new ArgumentNullException(nameof(translation));

    public string Get(string key, object? tokens = null)
    {
        return tokens == null ? _translation.Get(key) : _translation.Get(key, tokens);
    }
}
