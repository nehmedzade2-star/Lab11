using System.Text;

namespace UniversityEventsApp.Logging;

/// <summary>
/// Əməliyyatları və xətaları thread-safe şəkildə 'events-log.txt' faylına yazan logger.
/// </summary>
public sealed class FileEventLogger : IEventLogger
{
    private readonly object _syncLock = new();

    public string LogFilePath { get; }

    public FileEventLogger(string fileName = "events-log.txt")
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException("Log faylının adı boş ola bilməz.", nameof(fileName));
        }

        LogFilePath = Path.GetFullPath(fileName);
    }

    public void LogSuccess(string operation)
    {
        WriteEntry(operation, "Success");
    }

    public void LogError(string operation, string errorMessage)
    {
        WriteEntry(operation, $"Error: {errorMessage}");
    }

    public string ReadLogs()
    {
        lock (_syncLock)
        {
            if (!File.Exists(LogFilePath))
            {
                return string.Empty;
            }

            return File.ReadAllText(LogFilePath, Encoding.UTF8);
        }
    }

    private void WriteEntry(string operation, string result)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        string logLine = $"{timestamp} | {operation} | {result}";

        lock (_syncLock)
        {
            File.AppendAllText(LogFilePath, logLine + Environment.NewLine, Encoding.UTF8);
        }
    }
}
