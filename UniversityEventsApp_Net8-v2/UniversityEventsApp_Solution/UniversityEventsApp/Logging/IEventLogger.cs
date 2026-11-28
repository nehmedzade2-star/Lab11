namespace UniversityEventsApp.Logging;

/// <summary>
/// Tətbiqdaxili əməliyyatları və xətaları qeydə almaq üçün logging interfeysi.
/// </summary>
public interface IEventLogger
{
    string LogFilePath { get; }
    void LogSuccess(string operation);
    void LogError(string operation, string errorMessage);
    string ReadLogs();
}
