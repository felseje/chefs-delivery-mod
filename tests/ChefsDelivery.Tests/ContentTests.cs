namespace ChefsDelivery.Tests;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using ChefsDelivery.Helpers;
using Xunit;

public sealed class ContentTests
{
    private static readonly string ProjectRoot = FindProjectRoot();

    [Fact]
    public void Manifest_IsValidAndMatchesProject()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ProjectRoot, "manifest.json")));
        var root = document.RootElement;

        Assert.Equal("Chef’s Delivery", root.GetProperty("Name").GetString());
        Assert.Equal("Felseje", root.GetProperty("Author").GetString());
        Assert.Equal("Felseje.ChefsDelivery", root.GetProperty("UniqueID").GetString());
        Assert.Equal("ChefsDelivery.dll", root.GetProperty("EntryDll").GetString());
        Assert.Equal("4.0.0", root.GetProperty("MinimumApiVersion").GetString());
        Assert.NotEmpty(root.GetProperty("UpdateKeys").EnumerateArray());

        var csproj = File.ReadAllText(Path.Combine(ProjectRoot, "ChefsDelivery.csproj"));
        var version = Regex.Match(csproj, @"<Version>([^<]+)</Version>").Groups[1].Value;
        var manifestVersion = root.GetProperty("Version").GetString();

        // %ProjectVersion% é um token substituído durante o empacotamento de release.
        // Em desenvolvimento, o manifesto fonte envia o literal do token.
        if (manifestVersion == "%ProjectVersion%")
        {
            Assert.NotEmpty(manifestVersion);
        }
        else
        {
            Assert.Equal(version, manifestVersion);
        }
    }

    [Theory]
    [InlineData("default.json")]
    [InlineData("pt.json")]
    public void LocaleFile_IsValidJsonWithoutDuplicateKeys(string fileName)
    {
        var path = Path.Combine(ProjectRoot, "i18n", fileName);
        using var document = JsonDocument.Parse(File.ReadAllText(path));

        var keys = document.RootElement.EnumerateObject().Select(property => property.Name).ToArray();
        Assert.NotEmpty(keys);
        Assert.Equal(keys.Length, keys.Distinct().Count());
    }

    [Theory]
    [InlineData("default.json")]
    [InlineData("pt.json")]
    public void LocaleFile_ContainsAllRequiredKeys(string fileName)
    {
        var keys = LoadLocaleKeys(fileName);

        Assert.Contains("log.gmcm.not-detected", keys);
        Assert.Contains("log.item.create-failed", keys);
        Assert.Contains("log.menu.no-valid-items", keys);
        Assert.Contains("config.open-menu-key.name", keys);
        Assert.Contains("config.open-menu-key.description", keys);

        foreach (var dish in ModEntry.Dishes)
        {
            var dishKey = NamingHelper.ToSnakeCase(dish.Key);
            Assert.Contains($"dish.{dishKey}.name", keys);
            Assert.Contains($"dish.{dishKey}.description", keys);
        }
    }

    [Fact]
    public void LogMessageTemplates_ContainExpectedTokens()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ProjectRoot, "i18n", "default.json")));
        var template = document.RootElement.GetProperty("log.item.create-failed").GetString();

        Assert.Contains("{{itemId}}", template);
    }

    [Fact]
    public void TranslationKeysUsedInCode_ExistInDefaultLocale()
    {
        var source = File.ReadAllText(Path.Combine(ProjectRoot, "ModEntry.cs"));
        var keysInCode = Regex.Matches(source, @"_translation\.Get\(""([^""]+)""")
            .Select(match => match.Groups[1].Value)
            .ToArray();

        Assert.NotEmpty(keysInCode);
        Assert.All(keysInCode, key => Assert.Contains(key, LoadLocaleKeys("default.json")));
    }

    [Fact]
    public void EveryDish_HasMatchingAssetAndNoOrphanAssetsExist()
    {
        var assetsDir = Path.Combine(ProjectRoot, "assets");
        var expectedFiles = ModEntry.Dishes
            .Select(dish => NamingHelper.ToSnakeCase(dish.Key) + ".png")
            .ToArray();
        var actualFiles = Directory.GetFiles(assetsDir, "*.png")
            .Select(Path.GetFileName)
            .ToArray();

        Assert.Equal(expectedFiles.OrderBy(name => name), actualFiles.OrderBy(name => name));
        Assert.All(expectedFiles, file => Assert.True(File.Exists(Path.Combine(assetsDir, file))));
    }

    private static HashSet<string> LoadLocaleKeys(string fileName)
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ProjectRoot, "i18n", fileName)));
        return document.RootElement.EnumerateObject().Select(property => property.Name).ToHashSet();
    }

    private static string FindProjectRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "manifest.json")) &&
                File.Exists(Path.Combine(directory.FullName, "ChefsDelivery.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not locate the project root from " + AppContext.BaseDirectory);
    }
}
