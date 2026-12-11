using System;
using System.IO;
using Domain.Interfaces;

namespace Data.Logging
{
    public class FileLogger : ILogger
    {
        private readonly string _logFilePath;

        public FileLogger(string logFilePath = "application.log") 
        {
            _logFilePath = logFilePath;
        }

        public void LogInfo(string message)
        {
            AppendLog($"[INFO] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
        }

        public void LogError(string message, Exception? ex = null)
        {
            string log = $"[ERROR] [{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            if (ex != null)
            {
                log += $"\nException: {ex.Message}\nStackTrace: {ex.StackTrace}";
            }
            AppendLog(log);
        }

        public string[] GetLogs()
        {
            return File.Exists(_logFilePath) ? File.ReadAllLines(_logFilePath) : Array.Empty<string>();
        }

        public void ClearLogs()
        {
            if (File.Exists(_logFilePath))
            {
                File.Delete(_logFilePath);
            }
        }

        private void AppendLog(string entry)
        {
            try
            {
                File.AppendAllText(_logFilePath, entry + Environment.NewLine);
            }
            catch
            {
            }
        }
    }
}