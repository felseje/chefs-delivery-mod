namespace ChefsDelivery.Tests;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using ChefsDelivery.Helpers;
using ChefsDelivery.Models;
using Xunit;

public sealed class ContentTests
{
    private static readonly string ProjectRoot = FindProjectRoot();

    [Fact]
    public void ManifestIsValidAndMatchesProject()
    {
        // Arrange
        var manifestPath = Path.Combine(ProjectRoot, "manifest.json");
        var csprojPath = Path.Combine(ProjectRoot, "ChefsDelivery.csproj");
        using var document = JsonDocument.Parse(File.ReadAllText(manifestPath));
        var root = document.RootElement;
        var csproj = File.ReadAllText(csprojPath);
        var csprojVersion = Regex.Match(csproj, @"<Version>([^<]+)</Version>").Groups[1].Value;
        var manifestVersion = root.GetProperty("Version").GetString();

        // Act
        var name = root.GetProperty("Name").GetString();
        var author = root.GetProperty("Author").GetString();
        var uniqueId = root.GetProperty("UniqueID").GetString();
        var entryDll = root.GetProperty("EntryDll").GetString();
        var minimumApiVersion = root.GetProperty("MinimumApiVersion").GetString();
        var updateKeys = root.GetProperty("UpdateKeys").EnumerateArray().ToArray();

        // Assert
        Assert.Equal("Chef’s Delivery", name);
        Assert.Equal("Felseje", author);
        Assert.Equal("Felseje.ChefsDelivery", uniqueId);
        Assert.Equal("ChefsDelivery.dll", entryDll);
        Assert.Equal("4.0.0", minimumApiVersion);
        Assert.NotEmpty(updateKeys);

        // %ProjectVersion% é um token substituído durante o empacotamento de release.
        // Em desenvolvimento, o manifesto fonte envia o literal do token.
        if (manifestVersion == "%ProjectVersion%")
        {
            Assert.NotEmpty(manifestVersion);
        }
        else
        {
            Assert.Equal(csprojVersion, manifestVersion);
        }
    }

    [Theory]
    [InlineData("default.json")]
    [InlineData("pt.json")]
    public void LocaleFileIsValidJsonWithoutDuplicateKeys(string fileName)
    {
        // Arrange
        var path = Path.Combine(ProjectRoot, "i18n", fileName);
        using var document = JsonDocument.Parse(File.ReadAllText(path));

        // Act
        var keys = document.RootElement.EnumerateObject().Select(property => property.Name).ToArray();

        // Assert
        Assert.NotEmpty(keys);
        Assert.Equal(keys.Length, keys.Distinct().Count());
    }

    [Theory]
    [InlineData("default.json")]
    [InlineData("pt.json")]
    public void LocaleFileContainsAllRequiredKeys(string fileName)
    {
        // Arrange
        var keys = LoadLocaleKeys(fileName);

        // Act
        var hasGmcmKey = keys.Contains("log.gmcm.not-detected");
        var hasItemCreateFailedKey = keys.Contains("log.item.create-failed");
        var hasMenuKey = keys.Contains("log.menu.no-valid-items");
        var hasConfigNameKey = keys.Contains("config.open-menu-key.name");
        var hasConfigDescriptionKey = keys.Contains("config.open-menu-key.description");

        // Assert
        Assert.True(hasGmcmKey);
        Assert.True(hasItemCreateFailedKey);
        Assert.True(hasMenuKey);
        Assert.True(hasConfigNameKey);
        Assert.True(hasConfigDescriptionKey);

        foreach (var dish in DishCatalog.Dishes)
        {
            var dishKey = NamingHelper.ToSnakeCase(dish.Key);
            Assert.Contains($"dish.{dishKey}.name", keys);
            Assert.Contains($"dish.{dishKey}.description", keys);
        }
    }

    [Fact]
    public void LogMessageTemplatesContainExpectedTokens()
    {
        // Arrange
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ProjectRoot, "i18n", "default.json")));

        // Act
        var template = document.RootElement.GetProperty("log.item.create-failed").GetString();

        // Assert
        Assert.Contains("{{itemId}}", template);
    }

    [Fact]
    public void TranslationKeysUsedInCodeExistInDefaultLocale()
    {
        // Arrange
        var sourceFiles = Directory.GetFiles(ProjectRoot, "*.cs")
            .Concat(Directory.GetFiles(Path.Combine(ProjectRoot, "Helpers"), "*.cs"))
            .Concat(Directory.GetFiles(Path.Combine(ProjectRoot, "Models"), "*.cs"))
            .Where(path => !path.Contains(Path.DirectorySeparatorChar + "tests" + Path.DirectorySeparatorChar))
            .ToArray();

        var keysInCode = sourceFiles
            .SelectMany(path =>
            {
                var source = File.ReadAllText(path);
                return Regex.Matches(source, @"_translation\.Get\(""([^""]+)""")
                    .Select(match => match.Groups[1].Value);
            })
            .ToArray();

        var localeKeys = LoadLocaleKeys("default.json");

        // Act
        var allKeysExist = keysInCode.All(key => localeKeys.Contains(key));

        // Assert
        Assert.NotEmpty(keysInCode);
        Assert.True(allKeysExist);
    }

    [Fact]
    public void EveryDishHasMatchingAssetAndNoOrphanAssetsExist()
    {
        // Arrange
        var assetsDir = Path.Combine(ProjectRoot, "assets");
        var expectedFiles = DishCatalog.Dishes
            .Select(dish => NamingHelper.ToSnakeCase(dish.Key) + ".png")
            .ToArray();
        var actualFiles = Directory.GetFiles(assetsDir, "*.png")
            .Select(Path.GetFileName)
            .ToArray();

        // Act
        var orderedExpected = expectedFiles.OrderBy(name => name).ToArray();
        var orderedActual = actualFiles.OrderBy(name => name).ToArray();

        // Assert
        Assert.Equal(orderedExpected, orderedActual);
        Assert.All(expectedFiles, file => Assert.True(File.Exists(Path.Combine(assetsDir, file))));
    }

    private static HashSet<string> LoadLocaleKeys(string fileName)
    {
        // Arrange
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(ProjectRoot, "i18n", fileName)));

        // Act
        var keys = document.RootElement.EnumerateObject().Select(property => property.Name).ToHashSet();

        // Assert
        return keys;
    }

    private static string FindProjectRoot()
    {
        // Arrange
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        // Act
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "manifest.json")) &&
                File.Exists(Path.Combine(directory.FullName, "ChefsDelivery.csproj")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        // Assert
        throw new DirectoryNotFoundException("Could not locate the project root from " + AppContext.BaseDirectory);
    }
}
