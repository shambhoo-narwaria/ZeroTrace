using System.Diagnostics;
using System.IO;
using System.Text;

namespace BulkCrapUninstaller.ModernUI.Services;

public static class AppLogger
{
    private static readonly object Sync = new();
    private static readonly string _logFilePath;

    public static string LogFilePath => _logFilePath;
    public static string LogDirectory => Path.GetDirectoryName(_logFilePath) ?? AppContext.BaseDirectory;

    static AppLogger()
    {
        var logDir = ResolveLogDirectory();
        Directory.CreateDirectory(logDir);
        _logFilePath = Path.Combine(logDir, $"modernui-{DateTime.Now:yyyy-MM-dd}.log");
    }

    private static string ResolveLogDirectory()
    {
        // Prefer saving directly inside source\BulkCrapUninstaller.ModernUI\logs when running from the repo
        try
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (var i = 0; i < 6 && dir is not null; i++)
            {
                var projectDir = Path.Combine(dir.FullName, "source", "BulkCrapUninstaller.ModernUI");
                if (Directory.Exists(projectDir))
                    return Path.Combine(projectDir, "logs");

                dir = dir.Parent;
            }
        }
        catch { }

        // Fallback to a logs folder beside the executable
        return Path.Combine(AppContext.BaseDirectory, "logs");
    }

    public static void Info(string category, string message) => Write("INFO", category, message, null);
    public static void Warn(string category, string message) => Write("WARN", category, message, null);
    public static void Error(string category, string message, Exception? ex = null) => Write("ERROR", category, message, ex);
    public static void Fatal(string category, string message, Exception? ex = null) => Write("FATAL", category, message, ex);

    private static void Write(string level, string category, string message, Exception? ex)
    {
        try
        {
            var sb = new StringBuilder();
            sb.Append('[')
              .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
              .Append("] [")
              .Append(level)
              .Append("] [")
              .Append(category)
              .Append("] ")
              .AppendLine(message);

            if (ex is not null)
                sb.AppendLine(ex.ToString());

            var entry = sb.ToString();
            Trace.Write(entry);

            lock (Sync)
            {
                File.AppendAllText(_logFilePath, entry, Encoding.UTF8);
            }
        }
        catch
        {
            // Never throw from logger
        }
    }
}
