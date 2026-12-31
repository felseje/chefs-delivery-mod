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
    public void ConstructorNullTranslationThrows()
    {
        // Arrange

        // Act
        var exception = Record.Exception(() => new TranslationHelper(null!));

        // Assert
        Assert.NotNull(exception);
        Assert.IsType<ArgumentNullException>(exception);
    }

    [Fact]
    public void GetWithoutTokensDelegatesToTranslationHelper()
    {
        // Arrange
        var inner = new Mock<ITranslationHelper>(MockBehavior.Strict);
        inner.Setup(t => t.Get("key")).Returns(CreateTranslation("key", "Hello"));
        var helper = new TranslationHelper(inner.Object);

        // Act
        var result = helper.Get("key");

        // Assert
        Assert.Equal("Hello", result);
        inner.Verify(t => t.Get("key"), Times.Once);
    }

    [Fact]
    public void GetWithTokensDelegatesToTranslationHelper()
    {
        // Arrange
        var tokens = new { itemId = "chefsdelivery_TidalFeast" };
        var inner = new Mock<ITranslationHelper>(MockBehavior.Strict);
        inner.Setup(t => t.Get("key", tokens)).Returns(CreateTranslation("key", "Hello"));
        var helper = new TranslationHelper(inner.Object);

        // Act
        var result = helper.Get("key", tokens);

        // Assert
        Assert.Equal("Hello", result);
        inner.Verify(t => t.Get("key", tokens), Times.Once);
    }

    private static Translation CreateTranslation(string key, string text)
    {
        // Arrange
        var translation = (Translation)Activator.CreateInstance(
            typeof(Translation),
            BindingFlags.Instance | BindingFlags.NonPublic,
            binder: null,
            args: ["", key, text],
            culture: null)!;

        // Act
        typeof(Translation)
            .GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
            .First(field => field.Name.Contains("ShouldApplyGenderSwitchBlocks"))
            .SetValue(translation, false);

        // Assert (o auxiliar retorna a instância configurada)
        return translation;
    }
}
