namespace ChefsDelivery.Tests;

using ChefsDelivery.Helpers;
using Xunit;

public sealed class NamingHelperTests
{
    [Theory]
    [InlineData("DeepDelversStew", "deep_delvers_stew")]
    [InlineData("BountifulHarvestPie", "bountiful_harvest_pie")]
    [InlineData("TidalFeast", "tidal_feast")]
    [InlineData("EnchantedForestPicnic", "enchanted_forest_picnic")]
    [InlineData("BraveheartSoup", "braveheart_soup")]
    [InlineData("", "")]
    [InlineData("A", "a")]
    [InlineData("XMLParser", "xml_parser")]
    [InlineData("ABc", "a_bc")]
    public void ToSnakeCaseConvertsKey(string key, string expected)
    {
        // Arrange

        // Act
        var actual = NamingHelper.ToSnakeCase(key);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ToSnakeCaseNullKeyReturnsNull()
    {
        // Arrange

        // Act
        var actual = NamingHelper.ToSnakeCase(null!);

        // Assert
        Assert.Null(actual);
    }
}
