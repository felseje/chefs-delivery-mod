namespace ChefsDelivery.Interfaces;

using System;
using StardewModdingAPI;

/// <summary>
/// Subset of the Generic Mod Config Menu API used by this mod.
/// </summary>
public interface IGenericModConfigMenuApi
{
    /// <summary>
    /// Register a mod whose config can be edited through the UI.
    /// </summary>
    void Register(
        IManifest manifest,
        Action reset,
        Action save,
        bool titleScreenOnly = false
    );

    /// <summary>
    /// Add a keybind option.
    /// </summary>
    void AddKeybind(
        IManifest manifest,
        Func<SButton> getValue,
        Action<SButton> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        string? fieldId = null
    );

    /// <summary>
    /// Add a boolean option.
    /// </summary>
    void AddBoolOption(
        IManifest manifest,
        Func<bool> getValue,
        Action<bool> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        string? fieldId = null
    );

    /// <summary>
    /// Add a numeric option.
    /// </summary>
    void AddNumberOption(
        IManifest manifest,
        Func<int> getValue,
        Action<int> setValue,
        Func<string> name,
        Func<string>? tooltip = null,
        int? min = null,
        int? max = null,
        int? interval = null,
        Func<int, string>? formatValue = null,
        string? fieldId = null
    );
}
