using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for user-related reports (Phase 31).
/// </summary>
public interface IUserReportService
{
    /// <summary>
    /// Gets user activity log within a date range.
    /// </summary>
    Result<List<UserActivityReportDto>> GetUserActivity(int? userId, DateTime from, DateTime to);

    /// <summary>
    /// Gets login history within a date range.
    /// </summary>
    Result<List<LoginHistoryDto>> GetLoginHistory(int? userId, DateTime from, DateTime to);

    /// <summary>
    /// Gets audit trail summary within a date range.
    /// </summary>
    Result<List<AuditTrailSummaryDto>> GetAuditTrailSummary(DateTime from, DateTime to);
}
