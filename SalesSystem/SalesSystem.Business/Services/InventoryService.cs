using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Services;

/// <summary>
/// Inventory management service using the v4.10+ schema:
/// InventoryTransactions (immutable, no Status lifecycle).
/// Warehouse transfers and stocktaking are deferred to V2 and are not part of V1.
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _uow;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(
        IUnitOfWork uow,
        IDocumentSequenceService sequenceService,
        ISystemSettingsRepository systemSettingsRepo,
        ILogger<InventoryService> logger)
    {
        _uow = uow;
        _sequenceService = sequenceService;
        _systemSettingsRepo = systemSettingsRepo;
        _logger = logger;
    }

    #region Foundational Stock Methods

    public async Task<Result<decimal>> GetStockAsync(int productId, int warehouseId, CancellationToken ct)
    {
        var stock = await _uow.WarehouseStocks.FirstOrDefaultAsync(
            ws => ws.WarehouseId == warehouseId && ws.ProductId == productId, ct);

        if (stock == null)
        {
            _logger.LogWarning("Stock record not found for Product {ProductId} in Warehouse {WarehouseId}", productId, warehouseId);
            return Result<decimal>.Failure("لم يتم العثور على سجل مخزون لهذا المنتج في هذا المستودع");
        }

        return Result<decimal>.Success(stock.Quantity);
    }

    public async Task<Result> ValidateStockAsync(int productId, int warehouseId, decimal requiredQty, bool allowNegativeStock = false, CancellationToken ct = default)
    {
        if (allowNegativeStock)
            return Result.Success();

        var stockResult = await GetStockAsync(productId, warehouseId, ct);
        if (!stockResult.IsSuccess) return stockResult;

        if (stockResult.Value < requiredQty)
        {
            _logger.LogWarning("Insufficient stock for Product {ProductId} in Warehouse {WarehouseId}. Available: {Available}, Required: {Required}",
                productId, warehouseId, stockResult.Value, requiredQty);
            return Result.Failure($"المخزون غير كافٍ للمنتج {productId}: المتوفر {stockResult.Value}، المطلوب {requiredQty}");
        }

        return Result.Success();
    }

    public async Task<Result> IncreaseStockAsync(
        int productId, int warehouseId, decimal quantity,
        decimal? unitCost = null, int? userId = null,
        CancellationToken ct = default)
    {
        var stock = await _uow.WarehouseStocks.FirstOrDefaultAsync(
            ws => ws.WarehouseId == warehouseId && ws.ProductId == productId, ct);

        if (stock == null)
        {
            stock = WarehouseStock.Create((short)warehouseId, productId, quantity);
            await _uow.WarehouseStocks.AddAsync(stock, ct);
        }
        else
        {
            stock.IncreaseQuantity(quantity);
        }

        _logger.LogInformation("Stock Increased: Product {ProductId}, Warehouse {WarehouseId}, Qty +{Quantity}",
            productId, warehouseId, quantity);
        return Result.Success();
    }

    public async Task<Result> DecreaseStockAsync(
        int productId, int warehouseId, decimal quantity,
        decimal? unitCost = null, int? userId = null,
        CancellationToken ct = default)
    {
        var stock = await _uow.WarehouseStocks.FirstOrDefaultAsync(
            ws => ws.WarehouseId == warehouseId && ws.ProductId == productId, ct);

        if (stock == null)
        {
            _logger.LogWarning("Cannot decrease stock: record not found for Product {ProductId} in Warehouse {WarehouseId}",
                productId, warehouseId);
            return Result.Failure("سجل المخزون غير موجود");
        }

        stock.DecreaseQuantity(quantity);
        _logger.LogInformation("Stock Decreased: Product {ProductId}, Warehouse {WarehouseId}, Qty -{Quantity}",
            productId, warehouseId, quantity);
        return Result.Success();
    }

    #endregion

    #region Warehouse Stock Query

    public async Task<Result<IEnumerable<WarehouseStockDto>>> GetWarehouseStockAsync(
        int warehouseId, string? search, CancellationToken ct)
    {
        Expression<Func<WarehouseStock, bool>> predicate = s =>
            s.WarehouseId == warehouseId &&
            (string.IsNullOrWhiteSpace(search) || s.Product!.Name.Contains(search));

        var items = await _uow.WarehouseStocks.ToListAsync(
            predicate, null, ct, false, "Warehouse", "Product.Units.Unit");

        // F-08-8: تعبئة UnitName/AvgCost من البيانات الفعلية — الوحدة الأساسية للصنف
        // ومتوسط التكلفة المرجّح من دفعات نفس (المخزن، الصنف) ذات رصيد متبقٍ.
        var avgCosts = await GetAverageCostsAsync(
            items.Select(s => ((short)s.WarehouseId, s.ProductId)), ct);

        var dtos = items.Select(s => new WarehouseStockDto(
            s.WarehouseId,
            s.Warehouse?.Name,
            s.ProductId,
            s.Product?.Name ?? "غير معروف",
            GetBaseUnitName(s.Product),
            s.Quantity,
            avgCosts.GetValueOrDefault(((short)s.WarehouseId, s.ProductId))
        ));

        return Result<IEnumerable<WarehouseStockDto>>.Success(dtos);
    }

    public async Task<Result<PagedResult<WarehouseStockDto>>> GetWarehouseStocksAsync(
        int? warehouseId, int? productId, int page, int pageSize, CancellationToken ct)
    {
        Expression<Func<WarehouseStock, bool>> predicate = s =>
            (!warehouseId.HasValue || s.WarehouseId == warehouseId.Value) &&
            (!productId.HasValue || s.ProductId == productId.Value);

        var totalItems = await _uow.WarehouseStocks.CountAsync(predicate, ct);
        var items = await _uow.WarehouseStocks.ToListAsync(
            predicate,
            q => q.OrderBy(s => s.Warehouse!.Name).ThenBy(s => s.Product!.Name)
                  .Skip((page - 1) * pageSize).Take(pageSize),
            ct, false, "Warehouse", "Product.Units.Unit");

        // F-08-8: تعبئة UnitName/AvgCost من البيانات الفعلية (دفعات نفس المخزن/الصنف).
        var avgCosts = await GetAverageCostsAsync(
            items.Select(s => ((short)s.WarehouseId, s.ProductId)), ct);

        var dtos = items.Select(s => new WarehouseStockDto(
            s.WarehouseId,
            s.Warehouse?.Name,
            s.ProductId,
            s.Product?.Name ?? "غير معروف",
            GetBaseUnitName(s.Product),
            s.Quantity,
            avgCosts.GetValueOrDefault(((short)s.WarehouseId, s.ProductId))
        )).ToList();

        return Result<PagedResult<WarehouseStockDto>>.Success(
            PagedResult<WarehouseStockDto>.Create(dtos, totalItems, page, pageSize));
    }

    private static string? GetBaseUnitName(Product? product)
        => product?.Units?.FirstOrDefault(u => u.IsBaseUnit)?.Unit?.Name;

    /// <summary>
    /// متوسط التكلفة المرجّح للوحدة الأساسية من دفعات كل (مخزن، صنف) ذات رصيد متبقٍ.
    /// </summary>
    private async Task<Dictionary<(short WarehouseId, int ProductId), decimal>> GetAverageCostsAsync(
        IEnumerable<(short WarehouseId, int ProductId)> keys, CancellationToken ct)
    {
        var keyList = keys.Distinct().ToList();
        var result = new Dictionary<(short WarehouseId, int ProductId), decimal>();
        if (keyList.Count == 0)
            return result;

        var productIds = keyList.Select(k => k.ProductId).Distinct().ToList();
        var batches = await _uow.InventoryBatches.ToListAsync(
            b => productIds.Contains(b.ProductId) && b.QuantityRemaining > 0, null, ct);

        foreach (var group in batches.GroupBy(b => (b.WarehouseId, b.ProductId)))
        {
            var totalQuantity = group.Sum(b => b.QuantityRemaining);
            if (totalQuantity <= 0) continue;
            var totalValue = group.Sum(b => b.QuantityRemaining * b.UnitCost);
            result[group.Key] = FinancialRounding.Money(totalValue / totalQuantity);
        }

        return result;
    }

    #endregion

    #region Inventory Transaction (immutable — written once, no Status)

    public Task<Result<InventoryTransactionDto>> CreateTransactionAsync(
        CreateInventoryTransactionRequest request, int userId, CancellationToken ct)
    {
        // F-11-3 — بقرار EMP-001 المؤقت (RULE-N209): المستند هو السبب الوحيد لحركة المخزون،
        // والحركة اليدوية المباشرة تُرفض بأمان قبل أي كتابة على WarehouseStocks/InventoryBatches.
        // المسارات المعتمدة بدلاً منها: تسوية/رصيد افتتاحي أو فاتورة بيع/شراء أو مرتجع.
        _logger.LogWarning(
            "Direct inventory transaction rejected (F-11-3/RULE-N209) by User {UserId}", userId);
        return Task.FromResult(Result<InventoryTransactionDto>.Failure(
            "الحركة المخزنية المباشرة غير مدعومة — استخدم مستند تسوية مخزون أو فاتورة/مرتجع"));
    }

    /// <summary>
    /// InventoryTransactions are immutable — creation IS posting. This is a no-op returning the existing transaction.
    /// </summary>
    public async Task<Result<InventoryTransactionDto>> PostTransactionAsync(
        int transactionId, int userId, CancellationToken ct)
    {
        return await GetTransactionByIdAsync(transactionId, ct);
    }

    /// <summary>
    /// InventoryTransactions are immutable and cannot be cancelled.
    /// </summary>
    public async Task<Result<InventoryTransactionDto>> CancelTransactionAsync(
        int transactionId, int userId, CancellationToken ct)
    {
        return Result<InventoryTransactionDto>.Failure("المعاملة غير قابلة للإلغاء — المعاملات غير قابلة للتعديل");
    }

    public async Task<Result<InventoryTransactionDto>> GetTransactionByIdAsync(int id, CancellationToken ct)
    {
        var tx = await _uow.InventoryTransactions.FirstOrDefaultAsync(
            t => t.Id == id, ct, "Warehouse", "Lines.ProductUnit.Unit");

        if (tx == null)
            return Result<InventoryTransactionDto>.Failure("المعاملة غير موجودة", ErrorCodes.NotFound);

        return Result<InventoryTransactionDto>.Success(MapTransactionToDto(tx));
    }

    public async Task<Result<PagedResult<InventoryTransactionDto>>> GetAllTransactionsAsync(
        int? warehouseId, int? movementType, int page, int pageSize, CancellationToken ct)
    {
        Expression<Func<InventoryTransaction, bool>> predicate = t =>
            (!warehouseId.HasValue || t.WarehouseId == warehouseId.Value) &&
            (!movementType.HasValue || (int)t.MovementType == movementType.Value);

        var totalItems = await _uow.InventoryTransactions.CountAsync(predicate, ct);
        var items = await _uow.InventoryTransactions.ToListAsync(
            predicate,
            q => q.OrderByDescending(t => t.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize),
            ct, false, "Warehouse", "Lines.ProductUnit.Unit");

        var dtos = items.Select(MapTransactionToDto).ToList();

        return Result<PagedResult<InventoryTransactionDto>>.Success(
            PagedResult<InventoryTransactionDto>.Create(dtos, totalItems, page, pageSize));
    }

    #endregion

    #region Movement History

    public async Task<Result<PagedResult<InventoryTransactionDto>>> GetMovementsAsync(
        int? productId, int? warehouseId, int? movementType, DateTime? from, DateTime? to,
        int page, int pageSize, CancellationToken ct)
    {
        // from = بداية اليوم · to شاملة اليوم كاملاً (حد أعلى غير مشمول = اليوم التالي)
        var fromDate = from?.Date;
        var toExclusive = to?.Date.AddDays(1);

        Expression<Func<InventoryTransaction, bool>> predicate = t =>
            (!productId.HasValue || t.Lines.Any(l => l.ProductUnit != null && l.ProductUnit.ProductId == productId.Value)) &&
            (!warehouseId.HasValue || t.WarehouseId == warehouseId.Value) &&
            (!movementType.HasValue || (int)t.MovementType == movementType.Value) &&
            (!fromDate.HasValue || t.CreatedAt >= fromDate.Value) &&
            (!toExclusive.HasValue || t.CreatedAt < toExclusive.Value);

        var totalItems = await _uow.InventoryTransactions.CountAsync(predicate, ct);
        var items = await _uow.InventoryTransactions.ToListAsync(
            predicate,
            q => q.OrderByDescending(t => t.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize),
            ct, false, "Warehouse", "Lines.ProductUnit.Unit");

        var dtos = items.Select(MapTransactionToDto).ToList();

        return Result<PagedResult<InventoryTransactionDto>>.Success(
            PagedResult<InventoryTransactionDto>.Create(dtos, totalItems, page, pageSize));
    }

    #endregion

    #region Mapping Helpers

    private static InventoryTransactionDto MapTransactionToDto(InventoryTransaction tx)
    {
        return new InventoryTransactionDto(
            tx.Id,
            tx.TransactionNo,
            (byte)tx.MovementType,
            tx.WarehouseId,
            tx.Warehouse?.Name ?? "غير معروف",
            tx.ReferenceId,
            tx.ReferenceType.HasValue ? (byte?)tx.ReferenceType.Value : null,
            tx.Notes,
            tx.CreatedAt,
            tx.CreatedByUserName,
            tx.Lines.Select(l => new InventoryTransactionLineDto(
                l.Id,
                l.InventoryTransactionId,
                l.ProductUnitId,
                l.ProductUnit?.Unit?.Name ?? "غير معروف",
                l.Quantity,
                l.UnitCost,
                l.ExpiryDate,
                l.WarehouseId
            )).ToList()
        );
    }

    #endregion
}
