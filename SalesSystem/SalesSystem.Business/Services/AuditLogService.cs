using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Models;

namespace SalesSystem.Business.Services;

/// <summary>
/// Service for recording and querying audit log entries using the AuditLog entity.
/// </summary>
public class AuditLogService : IAuditLogService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(IUnitOfWork uow, ILogger<AuditLogService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public Result Log(int? userId, string action, string entityType,
        int? entityId = null, string? details = null, string? ipAddress = null,
        bool autoSave = true)
    {
        try
        {
            _logger.LogInformation("Audit log: User {UserId} performed {Action} on {EntityType}#{EntityId}",
                userId, action, entityType, entityId);

            // Store provided details in NewValues (preserving backward compatibility
            // for callers that pass simple description text via the 'details' parameter)
            var auditLog = AuditLog.Create(userId, action, entityType,
                entityId, oldValues: null, newValues: details, changedColumns: null, ipAddress);

            _uow.AuditLogs.Add(auditLog);

            if (autoSave)
                _uow.SaveChanges();

            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to record audit log");
            return Result.Failure("حدث خطأ أثناء تسجيل السجل.");
        }
    }

    public Result<PaginatedResult<AuditLogDto>> Query(AuditLogQuery query)
    {
        try
        {
            var predicate = BuildPredicate(query);

            var (items, totalCount) = _uow.AuditLogs.GetPaged(
                predicate,
                orderConfig: q => q.OrderByDescending(l => l.Id),
                query.Page,
                query.PageSize,
                ignoreQueryFilters: false,
                includePaths: new[] { "User" });

            var dtos = items.Select(MapToDto).ToList();

            var result = new PaginatedResult<AuditLogDto>(dtos, totalCount, query.Page, query.PageSize);
            return Result<PaginatedResult<AuditLogDto>>.Success(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to query audit logs");
            return Result<PaginatedResult<AuditLogDto>>.Failure("حدث خطأ أثناء جلب سجلات المراجعة.");
        }
    }

    public Result<IReadOnlyList<AuditLogDto>> GetUserHistory(int userId, int limit = 50)
    {
        try
        {
            var items = _uow.AuditLogs.ToList(
                l => l.UserId == userId,
                q => q.OrderByDescending(l => l.Id),
                ignoreQueryFilters: false,
                includePaths: new[] { "User" });

            var dtos = items.Take(limit).Select(MapToDto).ToList();
            return Result<IReadOnlyList<AuditLogDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get user history for user {UserId}", userId);
            return Result<IReadOnlyList<AuditLogDto>>.Failure("حدث خطأ أثناء جلب سجل المستخدم.");
        }
    }

    public Result<IReadOnlyList<AuditLogDto>> GetLoginHistory(int? userId = null, int limit = 50)
    {
        try
        {
            List<AuditLog> items;

            if (userId.HasValue)
            {
                items = _uow.AuditLogs.ToList(
                    l => l.UserId == userId &&
                         (l.Action == "LoginSuccess" || l.Action == "LoginFailed"),
                    q => q.OrderByDescending(l => l.Id),
                    ignoreQueryFilters: false,
                    includePaths: new[] { "User" });
            }
            else
            {
                items = _uow.AuditLogs.ToList(
                    l => l.Action == "LoginSuccess" || l.Action == "LoginFailed",
                    q => q.OrderByDescending(l => l.Id),
                    ignoreQueryFilters: false,
                    includePaths: new[] { "User" });
            }

            var dtos = items.Take(limit).Select(MapToDto).ToList();
            return Result<IReadOnlyList<AuditLogDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get login history");
            return Result<IReadOnlyList<AuditLogDto>>.Failure("حدث خطأ أثناء جلب سجل تسجيل الدخول.");
        }
    }

    private static System.Linq.Expressions.Expression<Func<AuditLog, bool>>? BuildPredicate(AuditLogQuery query)
    {
        if (!query.UserId.HasValue && string.IsNullOrWhiteSpace(query.Action) &&
            string.IsNullOrWhiteSpace(query.EntityType) && !query.From.HasValue && !query.To.HasValue)
            return null;

        System.Linq.Expressions.Expression<Func<AuditLog, bool>>? predicate = null;

        if (query.UserId.HasValue)
        {
            int uid = query.UserId.Value;
            predicate = l => l.UserId == uid;
        }

        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            var action = query.Action;
            predicate = predicate != null
                ? Combine(predicate, l => l.Action.Contains(action))
                : l => l.Action.Contains(action);
        }

        if (!string.IsNullOrWhiteSpace(query.EntityType))
        {
            var entityType = query.EntityType;
            predicate = predicate != null
                ? Combine(predicate, l => (l.EntityType ?? "").Contains(entityType))
                : l => (l.EntityType ?? "").Contains(entityType);
        }

        if (query.From.HasValue)
        {
            var from = query.From.Value;
            predicate = predicate != null
                ? Combine(predicate, l => l.CreatedAt >= from)
                : l => l.CreatedAt >= from;
        }

        if (query.To.HasValue)
        {
            var to = query.To.Value;
            predicate = predicate != null
                ? Combine(predicate, l => l.CreatedAt <= to)
                : l => l.CreatedAt <= to;
        }

        return predicate;
    }

    private static System.Linq.Expressions.Expression<Func<T, bool>> Combine<T>(
        System.Linq.Expressions.Expression<Func<T, bool>> left,
        System.Linq.Expressions.Expression<Func<T, bool>> right)
    {
        var parameter = System.Linq.Expressions.Expression.Parameter(typeof(T));
        var body = System.Linq.Expressions.Expression.AndAlso(
            System.Linq.Expressions.Expression.Invoke(left, parameter),
            System.Linq.Expressions.Expression.Invoke(right, parameter));
        return System.Linq.Expressions.Expression.Lambda<Func<T, bool>>(body, parameter);
    }

    private static AuditLogDto MapToDto(AuditLog log)
    {
        return new AuditLogDto(
            Id: log.Id,
            UserId: log.UserId,
            UserName: log.User?.UserName,
            Action: log.Action,
            EntityType: log.EntityType,
            EntityId: log.EntityId,
            OldValues: log.OldValues,
            NewValues: log.NewValues,
            ChangedColumns: log.ChangedColumns,
            IpAddress: log.IpAddress,
            Timestamp: log.CreatedAt
        );
    }
}
