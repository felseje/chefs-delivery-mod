namespace ChefsDelivery.Tests;

using Xunit;

public sealed class ModRulesTests
{
    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, false, false)]
    [InlineData(true, false, true, true)]
    [InlineData(true, true, false, true)]
    [InlineData(true, true, true, true)]
    public void HasHorseBonusRequiresHorseAndDish(
        bool isRiding, bool hasPie, bool hasSoup, bool expected)
    {
        // Arrange

        // Act
        var result = ModRules.HasHorseBonus(isRiding, hasPie, hasSoup);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(96, 148)]
    [InlineData(128, 198)]
    [InlineData(366, 567)] // logo abaixo do limite
    [InlineData(367, 568)] // bate no limite
    [InlineData(500, 568)]
    public void BoostedBarHeightMultipliesAndCaps(int height, int expected)
    {
        // Arrange

        // Act
        var result = ModRules.BoostedBarHeight(height);

        // Assert
        Assert.Equal(expected, result);
    }
}
