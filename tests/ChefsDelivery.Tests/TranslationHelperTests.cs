namespace ChefsDelivery.Tests;

using System;
using System.Linq;
using System.Reflection;
using ChefsDelivery.Helpers;
using Moq;
using StardewModdingAPI;
using Xunit;

public sealed class TranslationHelperTests
{
    [Fact]
    public void Constructor_NullTranslation_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TranslationHelper(null!));
    }

    [Fact]
    public void Get_WithoutTokens_DelegatesToTranslationHelper()
    {
        var inner = new Mock<ITranslationHelper>(MockBehavior.Strict);
        inner.Setup(t => t.Get("key")).Returns(CreateTranslation("key", "Hello"));

        var helper = new TranslationHelper(inner.Object);
        var result = helper.Get("key");

        Assert.Equal("Hello", result);
        inner.Verify(t => t.Get("key"), Times.Once);
    }

    [Fact]
    public void Get_WithTokens_DelegatesToTranslationHelper()
    {
        var tokens = new { itemId = "chefsdelivery_TidalFeast" };
        var inner = new Mock<ITranslationHelper>(MockBehavior.Strict);
        inner.Setup(t => t.Get("key", tokens)).Returns(CreateTranslation("key", "Hello"));

        var helper = new TranslationHelper(inner.Object);
        var result = helper.Get("key", tokens);

        Assert.Equal("Hello", result);
        inner.Verify(t => t.Get("key", tokens), Times.Once);
    }

    private static Translation CreateTranslation(string key, string text)
    {
        var translation = (Translation)Activator.CreateInstance(
            typeof(Translation),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: ["", key, text],
            culture: null)!;

        typeof(Translation)
            .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
            .First(field => field.Name.Contains("ShouldApplyGenderSwitchBlocks"))
            .SetValue(translation, false);

        return translation;
    }
}
