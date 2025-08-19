using System.Text;
using Task3.Services.Logging;

namespace Task3.Infrastructure.Logging
{
    /// <summary>
    /// AppData klasörü altýnda metin dosyasýna log yazar.
    /// </summary>
    public sealed class AppFileLogger(IWebHostEnvironment env) : IAppFileLogger
    {
        private readonly string _appDataDir = Path.Combine(env.ContentRootPath, "AppData");

        private string GetLogFilePath()
        {
            var fileName = $"log-{DateTime.UtcNow:yyyyMMdd}.txt";
            return Path.Combine(_appDataDir, fileName);
        }

        private void EnsureDirectory()
        {
            if (!Directory.Exists(_appDataDir))
                Directory.CreateDirectory(_appDataDir);
        }

        private static string ComposeLine(string level, string message, Exception ex)
        {
            var sb = new StringBuilder();
            sb.Append(DateTime.UtcNow.ToString("O"));
            sb.Append(" [");
            sb.Append(level);
            sb.Append("] ");
            sb.Append(message);
            if (ex != null)
            {
                sb.Append(" | ");
                sb.Append(ex.GetType().FullName);
                sb.Append(": ");
                sb.Append(ex.Message);
                if (ex.StackTrace != null)
                {
                    sb.AppendLine();
                    sb.Append(ex.StackTrace);
                }
            }
            return sb.ToString();
        }

        private void Write(string level, string message, Exception ex)
        {
            try
            {
                EnsureDirectory();
                var path = GetLogFilePath();
                var line = ComposeLine(level, message, ex) + Environment.NewLine;
                File.AppendAllText(path, line, Encoding.UTF8);
            }
            catch
            {
            }
        }

        public void LogInfo(string message) => Write("INFO", message, null);
        public void LogWarning(string message, Exception ex = null) => Write("WARN", message, ex);
        public void LogError(string message, Exception ex = null) => Write("ERROR", message, ex);
    }
}
