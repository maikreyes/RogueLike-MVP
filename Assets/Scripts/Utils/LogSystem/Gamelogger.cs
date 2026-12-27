using System;
using System.IO;
using UnityEngine;

namespace Game.Core.Utils
{
    [Flags]
    public enum LogDestination
    {
        None = 0,
        Console = 1,
        PersistantData = 2,
        Both = Console | PersistantData
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    public static class GameLogger
    {
        private static LogConfig _config;
        private static string _logFilePath;

        public static string _configFileName = "GameLogConfig";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            _config = Resources.Load<LogConfig>(_configFileName);

            if (_config == null)
            {
                LogError($"{typeof(GameLogger).Name.ToUpper()}", $"Can't find {_configFileName} in the resources folder.");
                _logFilePath = Path.Combine(Application.persistentDataPath, "fallback_log.csv");
            }
            else
            {
                _logFilePath = Path.Combine(Application.persistentDataPath, _config.fileName);
            }

            if (!File.Exists(_logFilePath))
            {
                File.WriteAllText(_logFilePath, "Date,Time,Level,System,Message" + Environment.NewLine);
            }

            LogInfo($"{typeof(GameLogger).Name.ToUpper()}", $"Log file path: {_logFilePath}");

        }

        public static void Log(string system, string message, LogLevel level = LogLevel.Info, LogDestination? customDestination = null, Color? color = null)
        {
            if (_config != null && !_config.logEnable) return;
            if (!Debug.isDebugBuild && (_config != null && !_config.enableInRelaseBuild)) return;
            if (_config != null && level < _config.minimumLogLevel) return;

            LogDestination destination = customDestination ?? (_config != null ? _config.defaultDestination : LogDestination.Console);

            // Get the color from parameters, search in config, or use a default "Fallback" color (White)
            Color finalColor = color ?? (_config != null ? _config.GetColorForSystem(system) : Color.white);

            // Get the hexadecimal color for the System
            string hexColor = ColorUtility.ToHtmlStringRGB(finalColor);

            // Determine the hexadecimal color according to the level (Info = White, Warning = Yellow, Error = Red)
            string levelHexColor = level switch
            {
                LogLevel.Warning => "FFFF00", // Yellow
                LogLevel.Error => "FF0000",   // Red
                _ => "FFFFFF"                 // White (default for Info)
            };

            // Format the console message with color for both the level and the system
            string ConsoleMessage = $"[<color=#{levelHexColor}>{level}</color>] [<color=#{hexColor}>{system}</color>] {message}";

            // File message in CSV format...
            string fileMessage = $"{DateTime.Now:dd/MM/yyyy},{DateTime.Now:HH:mm:ss},{level},{system},{message}";

            if (destination.HasFlag(LogDestination.Console))
            {
                WriteToUnityConsole(ConsoleMessage, level);
            }

            if (destination.HasFlag(LogDestination.PersistantData))
            {
                WriteToPersistentFile(fileMessage);
            }

        }

        public static void LogError(string system, string message, Exception ex = null)
        {
            string fullMessage = ex != null ? $"{message}\nException: {ex.Message}\nStackTrace: {ex.StackTrace}" : message;
            Log(system, fullMessage, LogLevel.Error);
        }

        public static void LogWarning(string system, string message)
        {
            Log(system, message, LogLevel.Warning);
        }

        public static void LogInfo(string system, string message)
        {
            Log(system, message, LogLevel.Info);
        }

        private static void WriteToPersistentFile(string message)
        {
            try
            {
                File.AppendAllText(_logFilePath, message + Environment.NewLine);
            }
            catch (Exception e)
            {
                LogError($"{typeof(GameLogger).Name.ToUpper()}", $"Error writing to persistent file: {e.Message}");
            }
        }

        private static void WriteToUnityConsole(string message, LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Warning:
                    Debug.LogWarning(message);
                    break;
                case LogLevel.Error:
                    Debug.LogError(message);
                    break;
                case LogLevel.Info:
                default:
                    Debug.Log(message);
                    break;
            }
        }
    }
}