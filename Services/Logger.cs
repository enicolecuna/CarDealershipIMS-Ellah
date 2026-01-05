using System;

namespace CarDealershipIMS.Services
{
    public class Logger
    {
        private readonly LogLevel _logLevel;

        public Logger(LogLevel logLevel)
        {
            _logLevel = logLevel;
        }

        public void LogDebug(string message)
        {
            if (_logLevel <= LogLevel.Debug)
            {
                Console.WriteLine($"DEBUG: {message}");
            }
        }

        public void LogInfo(string message)
        {
            if (_logLevel <= LogLevel.Info)
            {
                Console.WriteLine($"INFO: {message}");
            }
        }

        public void LogError(string message)
        {
            if (_logLevel <= LogLevel.Error)
            {
                Console.WriteLine($"ERROR: {message}");
            }
        }
    }

    public enum LogLevel
    {
        Debug,
        Info,
        Error
    }
}
