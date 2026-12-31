namespace ChefsDelivery.Tests;

using StardewModdingAPI;
using Xunit;

public sealed class ModConfigTests
{
    [Fact]
    public void DefaultOpenMenuKeyIsK()
    {
        // Arrange

        // Act
        var config = new ModConfig();
        var openMenuKey = config.OpenMenuKey;

        // Assert
        Assert.Equal(SButton.K, openMenuKey);
    }
}
