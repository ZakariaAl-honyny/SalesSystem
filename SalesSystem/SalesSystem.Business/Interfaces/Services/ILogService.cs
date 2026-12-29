using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for storing client logs (from Desktop app) into the database.
/// Replaces direct IUnitOfWork access from LogsController.
/// </summary>
public interface ILogService
{
    /// <summary>
    /// Creates a system log entry.
    /// </summary>
    /// <param name="logLevel">Log level (e.g., Info, Warning, Error, Fatal)</param>
    /// <param name="message">Log message</param>
    /// <param name="exception">Exception details</param>
    /// <param name="stackTrace">Stack trace</param>
    /// <param name="source">Source (e.g., "Desktop")</param>
    /// <param name="context">Context (method/screen name)</param>
    /// <param name="userId">User ID if available</param>
    /// <param name="machineName">Machine name</param>
    Result CreateLog(
        string logLevel,
        string message,
        string? exception,
        string? stackTrace,
        string? source,
        string? context,
        int? userId,
        string? machineName);

    /// <summary>
    /// Queries system logs with filtering and pagination.
    /// </summary>
    Result<PagedResult<SystemLogDto>> QueryLogs(
        int? level, string? source, string? search,
        DateTime? from, DateTime? to,
        int page, int pageSize);
}
