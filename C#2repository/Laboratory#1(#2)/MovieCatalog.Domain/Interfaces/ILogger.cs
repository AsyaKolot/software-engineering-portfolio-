using System;

namespace Domain.Interfaces
{
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception? ex = null);
        string[] GetLogs();
        void ClearLogs();
    }
}