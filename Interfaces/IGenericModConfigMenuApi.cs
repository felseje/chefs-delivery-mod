namespace ChefsDelivery.Interfaces;

using System;
using StardewModdingAPI;

/// <summary>Subset of the Generic Mod Config Menu API used by this mod.</summary>
public interface IGenericModConfigMenuApi
{
    /// <summary>Register a mod whose config can be edited through the UI.</summary>
    void Register(IManifest manifest, Action reset, Action save, bool titleScreenOnly = false);

    /// <summary>Add a keybind option at the current position in the form.</summary>
    void AddKeybind(
        IManifest manifest,
        Func<SButton> getValue,
        Action<SButton> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        string? fieldId = null
    );
}
