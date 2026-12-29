using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.DataAccess;
using SalesSystem.Common;

namespace SalesSystem.DataAccess.Repositories;

/// <summary>
/// Generic repository implementation using Entity Framework Core.
/// Uses entity-specific query filters configured via Fluent API.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : Entity
{
    protected readonly SalesDbContext _context;

    public GenericRepository(SalesDbContext context)
    {
        _context = context;
    }

    public T? GetById(int id)
    {
        // 1. جلب نوع المفتاح الأساسي للـ Entity الحالية من موديل EF Core
        var keyType = _context.Model.FindEntityType(typeof(T))
            ?.FindPrimaryKey()
            ?.Properties
            .FirstOrDefault()
            ?.ClrType;

        // 2. إذا كان نوع المفتاح ليس int (مثلاً short أو byte)، قم بتحويل القيمة ديناميكياً
        if (keyType != null && keyType != typeof(int))
        {
            var convertedId = Convert.ChangeType(id, keyType);
            return _context.Set<T>().Find([convertedId]);
        }

        // 3. إذا كان int، ابحث مباشرة بالـ id الحالي
        return _context.Set<T>().Find([id]);
    }

    public IReadOnlyList<T> GetAll()
    {
        return _context.Set<T>().ToList();
    }

    public T Add(T entity)
    {
        _context.Set<T>().Add(entity);
        return entity;
    }

    public void Update(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
    }

    public void SoftDelete(int id)
    {
        var keyType = _context.Model.FindEntityType(typeof(T))
            ?.FindPrimaryKey()
            ?.Properties
            .FirstOrDefault()
            ?.ClrType;

        object? entity;
        if (keyType != null && keyType != typeof(int))
        {
            var convertedId = Convert.ChangeType(id, keyType);
            entity = _context.Set<T>().Find([convertedId]);
        }
        else
        {
            entity = _context.Set<T>().Find([id]);
        }

        if (entity != null && entity is ActivatableEntity activatable)
        {
            activatable.MarkAsDeleted();
            _context.Entry(entity).State = EntityState.Modified;
        }
    }

    public void HardDelete(int id)
    {
        var entity = _context.Set<T>().IgnoreQueryFilters().FirstOrDefault(e => ((Entity)e).Id == id);
        if (entity != null)
        {
            _context.Set<T>().Remove(entity);
        }
    }

    public void DeleteRange(IEnumerable<T> entities)
    {
        _context.Set<T>().RemoveRange(entities);
    }

    public IQueryable<T> Query()
    {
        return _context.Set<T>().AsQueryable();
    }

    // ─── Sync query methods ─────────────────────────────────────────

    public T? FirstOrDefault(
        Expression<Func<T, bool>> predicate,
        params string[] includePaths)
    {
        IQueryable<T> query = _context.Set<T>();
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.FirstOrDefault(predicate);
    }

    public T? FirstOrDefaultIgnoreFilters(
        Expression<Func<T, bool>> predicate,
        params string[] includePaths)
    {
        IQueryable<T> query = _context.Set<T>().IgnoreQueryFilters();
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.FirstOrDefault(predicate);
    }

    public List<T> ToList(
        params string[] includePaths)
    {
        IQueryable<T> query = _context.Set<T>();
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.ToList();
    }

    public List<T> ToList(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IQueryable<T>>? queryConfig = null,
        bool ignoreQueryFilters = false,
        params string[] includePaths)
    {
        IQueryable<T> query = ignoreQueryFilters ? _context.Set<T>().IgnoreQueryFilters() : _context.Set<T>();
        foreach (var path in includePaths)
            query = query.Include(path);
        if (predicate != null)
            query = query.Where(predicate);
        if (queryConfig != null)
            query = queryConfig(query);
        return query.ToList();
    }

    public (List<T> Items, int TotalCount) GetPaged(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IQueryable<T>>? orderConfig,
        int page,
        int pageSize,
        bool ignoreQueryFilters = false,
        params string[] includePaths)
    {
        IQueryable<T> query = ignoreQueryFilters ? _context.Set<T>().IgnoreQueryFilters() : _context.Set<T>();
        foreach (var path in includePaths)
            query = query.Include(path);
        if (predicate != null)
            query = query.Where(predicate);

        var totalCount = query.Count();

        IQueryable<T> ordered = orderConfig != null ? orderConfig(query) : query;
        var items = ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return (items, totalCount);
    }

    public List<T> ToListIgnoreFilters(
        params string[] includePaths)
    {
        IQueryable<T> query = _context.Set<T>().IgnoreQueryFilters();
        foreach (var path in includePaths)
            query = query.Include(path);
        return query.ToList();
    }

    public int Count(
        Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _context.Set<T>();
        if (predicate != null)
            query = query.Where(predicate);
        return query.Count();
    }

    public bool Any(
        Expression<Func<T, bool>> predicate)
    {
        return _context.Set<T>().Any(predicate);
    }

    public bool AnyIgnoreFilters(
        Expression<Func<T, bool>> predicate)
    {
        return _context.Set<T>().IgnoreQueryFilters().Any(predicate);
    }

    public int CountIgnoreFilters(
        Expression<Func<T, bool>>? predicate = null)
    {
        IQueryable<T> query = _context.Set<T>().IgnoreQueryFilters();
        if (predicate != null)
            query = query.Where(predicate);
        return query.Count();
    }
}
