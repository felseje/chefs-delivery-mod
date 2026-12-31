namespace ChefsDelivery.Tests;

using ChefsDelivery.Helpers;
using Moq;
using StardewModdingAPI;
using Xunit;

public sealed class LogHelperTests
{
    [Theory]
    [InlineData("Trace", LogLevel.Trace)]
    [InlineData("Debug", LogLevel.Debug)]
    [InlineData("Info", LogLevel.Info)]
    [InlineData("Warn", LogLevel.Warn)]
    [InlineData("Error", LogLevel.Error)]
    public void LogMethodsForwardMessageAndLevel(string methodName, LogLevel expectedLevel)
    {
        // Arrange
        var monitor = new Mock<IMonitor>();
        var log = new LogHelper(monitor.Object);

        // Act
        typeof(LogHelper).GetMethod(methodName)!.Invoke(log, ["message"]);

        // Assert
        monitor.Verify(m => m.Log("message", expectedLevel), Times.Once);
    }
}
