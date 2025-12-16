using NLog;
using NLog.Config;
using NLog.Targets;

namespace HRMS_Worker.Core.Logging;

/// <summary>
/// Static application logger using NLog for HRMS Worker Service.
/// Provides centralized logging functionality with file output.
/// </summary>
public static class AppLogger
{
    private static readonly Logger _logger;

    static AppLogger()
    {
        var config = new LoggingConfiguration();

        // Local file log target with rolling file support
        var logfile = new FileTarget("logfile")
        {
            FileName = Path.Combine(AppContext.BaseDirectory, "logs", "worker-${shortdate}.log"),
            Layout = "${longdate}|${level:uppercase=true}|${logger}|${message}|${exception:format=toString}",
            ArchiveEvery = FileArchivePeriod.Day,
            ArchiveNumbering = ArchiveNumberingMode.Date,
            MaxArchiveFiles = 30,
            KeepFileOpen = false,
            ConcurrentWrites = true
        };

        // Console target for debugging
        var consoleTarget = new ConsoleTarget("console")
        {
            Layout = "${longdate}|${level:uppercase=true}|${message}|${exception:format=toString}"
        };

        config.AddTarget(logfile);
        config.AddTarget(consoleTarget);
        
        config.AddRuleForAllLevels(logfile);
        config.AddRuleForAllLevels(consoleTarget);

        LogManager.Configuration = config;
        _logger = LogManager.GetCurrentClassLogger();
    }

    public static void Info(string message) => _logger.Info(message);
    
    public static void InfoWithContext(string workerName, string action, string message)
        => _logger.Info($"[{workerName}] {action}: {message}");

    public static void Warn(string message) => _logger.Warn(message);
    
    public static void WarnWithContext(string workerName, string action, string message)
        => _logger.Warn($"[{workerName}] {action}: {message}");
    
    public static void WarnWithContext(string workerName, string action, string message, Exception? ex)
        => _logger.Warn(ex, $"[{workerName}] {action}: {message}");

    public static void Error(string message, Exception? ex = null) => _logger.Error(ex, message);
    
    public static void ErrorWithContext(string workerName, string action, string message, Exception? ex = null)
        => _logger.Error(ex, $"[{workerName}] {action}: {message}");

    public static void Debug(string message) => _logger.Debug(message);
    
    public static void DebugWithContext(string workerName, string action, string message)
        => _logger.Debug($"[{workerName}] {action}: {message}");

    /// <summary>
    /// Logs worker lifecycle events (start, stop, pause)
    /// </summary>
    public static void Lifecycle(string workerName, string lifecycle, string? details = null)
    {
        var message = details != null 
            ? $"[{workerName}] LIFECYCLE: {lifecycle} - {details}" 
            : $"[{workerName}] LIFECYCLE: {lifecycle}";
        _logger.Info(message);
    }

    /// <summary>
    /// Logs API call attempts with details
    /// </summary>
    public static void ApiCall(string workerName, string endpoint, string method, string? details = null)
    {
        var message = details != null
            ? $"[{workerName}] API CALL: {method} {endpoint} - {details}"
            : $"[{workerName}] API CALL: {method} {endpoint}";
        _logger.Info(message);
    }

    /// <summary>
    /// Logs API call results
    /// </summary>
    public static void ApiResult(string workerName, string endpoint, bool success, int statusCode, string? message = null)
    {
        var logMessage = $"[{workerName}] API RESULT: {endpoint} - Status: {statusCode} - Success: {success}";
        if (!string.IsNullOrEmpty(message))
        {
            logMessage += $" - {message}";
        }

        if (success)
        {
            _logger.Info(logMessage);
        }
        else
        {
            _logger.Error(logMessage);
        }
    }

    /// <summary>
    /// Logs scheduled task execution timing
    /// </summary>
    public static void Schedule(string workerName, DateTime nextRun, string? timezone = null)
    {
        var message = timezone != null
            ? $"[{workerName}] SCHEDULE: Next run at {nextRun:yyyy-MM-dd HH:mm:ss} ({timezone})"
            : $"[{workerName}] SCHEDULE: Next run at {nextRun:yyyy-MM-dd HH:mm:ss}";
        _logger.Info(message);
    }
}
