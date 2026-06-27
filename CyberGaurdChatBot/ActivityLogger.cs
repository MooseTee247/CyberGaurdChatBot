using System;
using System.Collections.Generic;
using System.IO;

namespace CyberGaurdChatBot
{
    public static class ActivityLogger
    {
        private static string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ActivityLog.txt");

        public static void LogAction(string action)
        {
            string entry = $"[{DateTime.Now:yyyy-SMM-dd HH:mm:ss}] {action}";
            File.AppendAllText(logFile, entry + Environment.NewLine);
        }

        public static List<string> GetLogs()
        {
            if (!File.Exists(logFile)) return new List<string> { "No activity logged yet." };

            var allLines = File.ReadAllLines(logFile);
            var recentLogs = new List<string>();

            int start = Math.Max(0, allLines.Length - 10);
            for (int i = start; i < allLines.Length; i++)
            {
                recentLogs.Add(allLines[i]);
            }
            return recentLogs;
        }
    }
}