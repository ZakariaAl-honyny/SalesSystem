using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for recording and querying audit log entries.
/// </summary>
public interface IAuditLogService
{
    /// <summary>
    /// Records an audit log entry.
    /// When autoSave is true (default), immediately persists the entry via SaveChanges.
    /// When autoSave is false, the caller is responsible for calling SaveChanges.
    /// Use autoSave=false when the audit log is part of a larger transaction managed by the caller.
    /// </summary>
    Result Log(int? userId, string action, string entityType,
        int? entityId = null, string? details = null, string? ipAddress = null,
        bool autoSave = true);

    /// <summary>
    /// Queries audit logs with optional filters and pagination.
    /// </summary>
    Result<PaginatedResult<AuditLogDto>> Query(AuditLogQuery query);

    /// <summary>
    /// Gets the recent audit history for a specific user.
    /// </summary>
    Result<IReadOnlyList<AuditLogDto>> GetUserHistory(int userId, int limit = 50);

    /// <summary>
    /// Gets the recent login history, optionally filtered by user.
    /// </summary>
    Result<IReadOnlyList<AuditLogDto>> GetLoginHistory(int? userId = null, int limit = 50);
}
