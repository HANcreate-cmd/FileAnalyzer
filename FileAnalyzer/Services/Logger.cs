using System;
using System.IO;

namespace FileAnalyzer.Services
{
    public static class Logger
    {
        private static string logFilePath = "process_logs.txt";

        public static void Log(string message)
        {
            // İşlem zamanı ve mesajı dosyaya ekler
            string logEntry = $"[{DateTime.Now}] {message}";
            File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
        }
    }
}