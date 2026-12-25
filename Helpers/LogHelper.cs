using StardewModdingAPI;

namespace ChefsDelivery.Helpers;

public sealed class LogHelper(IMonitor monitor)
{
    public void Trace(string message)
    {
        monitor.Log(message, LogLevel.Trace);
    }

    public void Debug(string message)
    {
        monitor.Log(message, LogLevel.Debug);
    }

    public void Info(string message)
    {
        monitor.Log(message, LogLevel.Info);
    }

    public void Warn(string message)
    {
        monitor.Log(message, LogLevel.Warn);
    }

    public void Error(string message)
    {
        monitor.Log(message, LogLevel.Error);
    }
}