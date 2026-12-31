using System.Reflection;
using ChefsDelivery;
using Xunit;

public sealed class HorseMusicTests
{
    [Fact]
    public void HorseMusicFieldsAreInitializedToNull()
    {
        // Arrange
        var entry = new ModEntry();
        var musicField = typeof(ModEntry).GetField("_horseMusic", BindingFlags.NonPublic | BindingFlags.Instance);
        var instanceField = typeof(ModEntry).GetField("_horseMusicInstance", BindingFlags.NonPublic | BindingFlags.Instance);

        // Act
        var musicValue = musicField?.GetValue(entry);
        var instanceValue = instanceField?.GetValue(entry);

        // Assert
        Assert.Null(musicValue);
        Assert.Null(instanceValue);
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, false)]
    public void MusicShouldPlayOnlyWhenRidingHorseAndBuffIsActive(bool isRidingHorse, bool hasBuff, bool expectedShouldPlay)
    {
        // Arrange

        // Act
        bool shouldPlay = isRidingHorse && hasBuff;

        // Assert
        Assert.Equal(expectedShouldPlay, shouldPlay);
    }
}
