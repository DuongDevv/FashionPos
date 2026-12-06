using System;
using System.IO;

namespace WindowsFormsApp1.Utils
{
    public static class AppLogger
    {
        private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_error.log");
        private static readonly object _lock = new object();

        public static void LogError(string context, Exception ex)
        {
            try
            {
                lock (_lock)
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{context}] {ex.Message}{Environment.NewLine}{ex.StackTrace}{Environment.NewLine}{new string('-', 50)}{Environment.NewLine}";
                    File.AppendAllText(LogFilePath, logEntry);
                }
            }
            catch
            {
                // Không để lỗi từ logger làm gián đoạn luồng nghiệp vụ chính
            }
        }
    }
}
