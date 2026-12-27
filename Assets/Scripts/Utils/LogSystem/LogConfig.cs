using UnityEngine;
using System.Collections.Generic;

namespace Game.Core.Utils
{
    // Structure to associate a system/category with a color
    [System.Serializable]
    public struct LogCategory
    {
        public string systemName;
        public Color color;
    }

    [CreateAssetMenu(fileName = "GameLogConfig", menuName = "ScriptableObjects/LogSystem/Log Config")]
    public class LogConfig : ScriptableObject
    {
        [Header("Global Settings")]
        [Tooltip("Enable or disable logging globally")]
        public bool logEnable = true;
        [Tooltip("Enable logging in release builds")]
        public bool enableInRelaseBuild = false;

        [Header("Log Default Destination and Level")]
        [Tooltip("Minimum log level to display")]
        public LogLevel minimumLogLevel = LogLevel.Info;
        [Tooltip("Default destination for log messages")]
        public LogDestination defaultDestination = LogDestination.Console;

        [Header("Persistent Data Settings")]
        [Tooltip("Name of the log file")]
        public string fileName = "wonderful_nightmare_logs.csv";

        [Header("Appearance")]
        [Tooltip("Default color for log messages if no specific category color is set")]
        public Color defaultColor = Color.white;
        [Tooltip("Add specific colors for different systems or categories")]
        public List<LogCategory> categoryColors = new List<LogCategory>();

        public Color GetColorForSystem(string system)
        {
            foreach (var category in categoryColors)
            {
                if (system.IndexOf(category.systemName, System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return category.color;
                }
            }
            return defaultColor;
        }
    }
}