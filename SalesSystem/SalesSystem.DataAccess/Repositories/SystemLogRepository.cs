using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Models;
using SalesSystem.DataAccess;

namespace SalesSystem.DataAccess.Repositories;

/// <summary>
/// Repository implementation for SystemLog entities which use a long (bigint) primary key.
/// </summary>
public class SystemLogRepository : ISystemLogRepository
{
    protected readonly SalesDbContext _context;

    public SystemLogRepository(SalesDbContext context)
    {
        _context = context;
    }

    public SystemLog Add(SystemLog entity)
    {
        _context.SystemLogs.Add(entity);
        return entity;
    }

    public (IReadOnlyList<SystemLog> Items, int TotalCount) GetAll(
        int? level, string? source, string? search,
        DateTime? from, DateTime? to,
        int page, int pageSize)
    {
        var query = _context.SystemLogs.AsQueryable();

        if (level.HasValue)
            query = query.Where(x => x.Level == level.Value);
        if (!string.IsNullOrWhiteSpace(source))
            query = query.Where(x => x.Source != null && x.Source.Contains(source));
        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(x => x.Message.Contains(search) || (x.Exception != null && x.Exception.Contains(search)));
        if (from.HasValue)
            query = query.Where(x => x.CreatedAt >= from.Value);
        if (to.HasValue)
            query = query.Where(x => x.CreatedAt <= to.Value);

        var totalCount = query.Count();
        var items = query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (items.AsReadOnly(), totalCount);
    }
}
