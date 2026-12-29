using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Models;
using SalesSystem.DataAccess;

namespace SalesSystem.DataAccess.Repositories;

/// <summary>
/// Repository implementation for AuditLog entities which use a long (bigint) primary key.
/// </summary>
public class AuditLogRepository : IAuditLogRepository
{
    protected readonly SalesDbContext _context;

    public AuditLogRepository(SalesDbContext context)
    {
        _context = context;
    }

    public AuditLog Add(AuditLog entity)
    {
        _context.AuditLogs.Add(entity);
        return entity;
    }

    public (List<AuditLog> Items, int TotalCount) GetPaged(
        Expression<Func<AuditLog, bool>>? predicate,
        Func<IQueryable<AuditLog>, IQueryable<AuditLog>>? orderConfig,
        int page,
        int pageSize,
        bool ignoreQueryFilters = false,
        params string[] includePaths)
    {
        IQueryable<AuditLog> query = ignoreQueryFilters
            ? _context.AuditLogs.IgnoreQueryFilters()
            : _context.AuditLogs;

        foreach (var path in includePaths)
            query = query.Include(path);

        if (predicate != null)
            query = query.Where(predicate);

        var totalCount = query.Count();

        IQueryable<AuditLog> ordered = orderConfig != null ? orderConfig(query) : query;
        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (items, totalCount);
    }

    public List<AuditLog> ToList(
        Expression<Func<AuditLog, bool>>? predicate = null,
        Func<IQueryable<AuditLog>, IQueryable<AuditLog>>? queryConfig = null,
        bool ignoreQueryFilters = false,
        params string[] includePaths)
    {
        IQueryable<AuditLog> query = ignoreQueryFilters
            ? _context.AuditLogs.IgnoreQueryFilters()
            : _context.AuditLogs;

        foreach (var path in includePaths)
            query = query.Include(path);

        if (predicate != null)
            query = query.Where(predicate);

        if (queryConfig != null)
            query = queryConfig(query);

        return query.ToList();
    }

    public List<AuditLog> ToList(
        params string[] includePaths)
    {
        IQueryable<AuditLog> query = _context.AuditLogs;
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.ToList();
    }

    public AuditLog? FirstOrDefault(
        Expression<Func<AuditLog, bool>> predicate,
        params string[] includePaths)
    {
        IQueryable<AuditLog> query = _context.AuditLogs;
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.FirstOrDefault(predicate);
    }
}
