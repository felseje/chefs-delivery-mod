namespace ChefsDelivery.Tests;

using StardewModdingAPI;
using Xunit;

public sealed class ModConfigTests
{
    [Fact]
    public void DefaultOpenMenuKey_IsK()
    {
        Assert.Equal(SButton.K, new ModConfig().OpenMenuKey);
    }
}
