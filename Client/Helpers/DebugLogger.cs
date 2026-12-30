using BepInEx.Logging;
using SPTRecoilRework.Config.Settings;

namespace SPTRecoilRework.Helpers
{
    public class DebugLogger
    {
        public static ManualLogSource Logger { get; set; }
        // check this before building a message, so nothing is formatted while debugging is off
        public static bool IsEnabled => DebugSettings.EnableDebug.Value;

        public static void Log(string message, LogLevel logLevel = LogLevel.Info)
        {
            if (!IsEnabled) return;

            Logger?.Log(logLevel, message);
        }

        public static void LogInfo(string message)
        {
            Log(message, LogLevel.Info);
        }

        public static void LogWarning(string message)
        {
            Log(message, LogLevel.Warning);
        }

        public static void LogError(string message)
        {
            Log(message, LogLevel.Error);
        }
    }
}
