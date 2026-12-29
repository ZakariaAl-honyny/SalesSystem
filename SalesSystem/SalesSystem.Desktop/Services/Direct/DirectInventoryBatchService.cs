using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة دفعات المخزون — يفوّض كل المنطق إلى IInventoryBatchService في طبقة الأعمال.
/// </summary>
public class DirectInventoryBatchService : IInventoryBatchDesktopService
{
    private readonly BizInterfaces.IInventoryBatchService _bll;
    private readonly ISessionService _session;

    public DirectInventoryBatchService(BizInterfaces.IInventoryBatchService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<InventoryBatchDto>> GetByProduct(
        int productId, int? warehouseId = null)
    {
        try
        {
            var result = _bll.GetByProduct(productId, warehouseId);
            return result.IsSuccess
                ? Result<IReadOnlyList<InventoryBatchDto>>.Success(result.Value!)
                : Result<IReadOnlyList<InventoryBatchDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل دفعات صنف {ProductId}", productId);
            return Result<IReadOnlyList<InventoryBatchDto>>.Failure("تعذر تحميل دفعات الصنف");
        }
    }

    public Result<InventoryBatchDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل دفعة مخزون {BatchId}", id);
            return Result<InventoryBatchDto>.Failure("تعذر تحميل دفعة المخزون");
        }
    }

    public Result<InventoryBatchDto> Create(
        CreateInventoryBatchRequest request)
    {
        try
        {
            return _bll.Create(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء دفعة مخزون");
            return Result<InventoryBatchDto>.Failure("تعذر إنشاء دفعة المخزون");
        }
    }

    public Result Deactivate(int id)
    {
        try
        {
            return _bll.Deactivate(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء تنشيط دفعة المخزون {BatchId}", id);
            return Result.Failure("تعذر إلغاء تنشيط دفعة المخزون");
        }
    }
}
