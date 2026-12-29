using System.Linq.Expressions;
using SalesSystem.Common;

namespace SalesSystem.Business.Interfaces.Repositories;

public interface IGenericRepository<T> where T : Entity
{
    T? GetById(int id);
    IReadOnlyList<T> GetAll();
    T Add(T entity);
    void Update(T entity);
    void SoftDelete(int id);
    void HardDelete(int id);
    void DeleteRange(IEnumerable<T> entities);
    IQueryable<T> Query();

    // ─── Sync query replacements (avoid EF Core extension methods in Application) ───────

    /// <summary>
    /// Finds first entity matching predicate with optional include paths (e.g., "Customer", "Items.Product").
    /// </summary>
    T? FirstOrDefault(
        Expression<Func<T, bool>> predicate,
        params string[] includePaths);

    /// <summary>
    /// Finds first entity matching predicate ignoring soft-delete filter, with optional include paths.
    /// </summary>
    T? FirstOrDefaultIgnoreFilters(
        Expression<Func<T, bool>> predicate,
        params string[] includePaths);

    /// <summary>
    /// Gets all entities as a list (no predicate) with optional include paths.
    /// </summary>
    List<T> ToList(
        params string[] includePaths);

    /// <summary>
    /// Gets entities matching predicate with optional query config (ordering/paging) and include paths.
    /// The queryConfig lambda receives an IQueryable and may call standard LINQ methods (OrderBy, Skip, Take).
    /// </summary>
    List<T> ToList(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IQueryable<T>>? queryConfig = null,
        bool ignoreQueryFilters = false,
        params string[] includePaths);

    /// <summary>
    /// Gets a page of results and total count matching predicate with ordering and include paths.
    /// </summary>
    (List<T> Items, int TotalCount) GetPaged(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IQueryable<T>>? orderConfig,
        int page,
        int pageSize,
        bool ignoreQueryFilters = false,
        params string[] includePaths);

    /// <summary>
    /// Gets all entities ignoring soft-delete filter with optional include paths.
    /// </summary>
    List<T> ToListIgnoreFilters(
        params string[] includePaths);

    /// <summary>
    /// Counts entities matching optional predicate.
    /// </summary>
    int Count(
        Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// Counts entities matching optional predicate ignoring soft-delete filter.
    /// </summary>
    int CountIgnoreFilters(
        Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// Returns true if any entity matches the predicate.
    /// </summary>
    bool Any(
        Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Returns true if any entity matches the predicate ignoring soft-delete filter.
    /// </summary>
    bool AnyIgnoreFilters(
        Expression<Func<T, bool>> predicate);
}
