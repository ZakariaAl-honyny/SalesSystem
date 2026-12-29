using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة المخزون — يفوّض كل المنطق إلى IInventoryService في طبقة الأعمال.
/// </summary>
public class DirectInventoryService : IInventoryDesktopService
{
    private readonly BizInterfaces.IInventoryService _bll;
    private readonly ISessionService _session;

    public DirectInventoryService(BizInterfaces.IInventoryService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<WarehouseStockDto>> GetStockByWarehouse(int warehouseId)
    {
        try
        {
            var result = _bll.GetWarehouseStock(warehouseId, search: null);
            return result.IsSuccess
                ? Result<IReadOnlyList<WarehouseStockDto>>.Success(result.Value!.ToList())
                : Result<IReadOnlyList<WarehouseStockDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل أرصدة المخزون للمستودع {WarehouseId}", warehouseId);
            return Result<IReadOnlyList<WarehouseStockDto>>.Failure("تعذر تحميل أرصدة المخزون للمستودع");
        }
    }

    public Result<IReadOnlyList<WarehouseStockDto>> GetStockByProduct(int productId)
    {
        try
        {
            var result = _bll.GetWarehouseStocks(
                warehouseId: null,
                productId: productId,
                page: 1,
                pageSize: int.MaxValue);

            return result.IsSuccess
                ? Result<IReadOnlyList<WarehouseStockDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<WarehouseStockDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل أرصدة المخزون للصنف {ProductId}", productId);
            return Result<IReadOnlyList<WarehouseStockDto>>.Failure("تعذر تحميل أرصدة المخزون للصنف");
        }
    }

    public Result<IReadOnlyList<InventoryTransactionDto>> GetMovements(
        int? productId = null,
        int? warehouseId = null,
        int? movementType = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 50)
    {
        try
        {
            var result = _bll.GetMovements(
                productId: productId,
                warehouseId: warehouseId,
                transactionType: movementType,
                from: from,
                to: to,
                page: page,
                pageSize: pageSize);

            return result.IsSuccess
                ? Result<IReadOnlyList<InventoryTransactionDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<InventoryTransactionDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل حركات المخزون");
            return Result<IReadOnlyList<InventoryTransactionDto>>.Failure("تعذر تحميل حركات المخزون");
        }
    }

    public Result<InventoryTransactionDto> CreateInventoryTransaction(
        CreateInventoryTransactionRequest request)
    {
        try
        {
            return _bll.CreateTransaction(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء حركة مخزون");
            return Result<InventoryTransactionDto>.Failure("تعذر إنشاء حركة المخزون");
        }
    }

    public Result<InventoryTransactionDto> PostInventoryTransaction(int id)
    {
        try
        {
            return _bll.PostTransaction(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل حركة المخزون {TransactionId}", id);
            return Result<InventoryTransactionDto>.Failure("تعذر ترحيل حركة المخزون");
        }
    }

    public Result<InventoryTransactionDto> CancelInventoryTransaction(int id)
    {
        try
        {
            return _bll.CancelTransaction(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء حركة المخزون {TransactionId}", id);
            return Result<InventoryTransactionDto>.Failure("تعذر إلغاء حركة المخزون");
        }
    }

    public Result<InventoryTransactionDto> GetInventoryTransactionById(int id)
    {
        try
        {
            return _bll.GetTransactionById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل حركة المخزون {TransactionId}", id);
            return Result<InventoryTransactionDto>.Failure("تعذر تحميل حركة المخزون");
        }
    }
}
