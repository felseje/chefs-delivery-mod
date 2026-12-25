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
    public void ToSnakeCase_ConvertsKey(string key, string expected)
    {
        Assert.Equal(expected, NamingHelper.ToSnakeCase(key));
    }

    [Fact]
    public void ToSnakeCase_NullKey_ReturnsNull()
    {
        Assert.Null(NamingHelper.ToSnakeCase(null!));
    }
}
