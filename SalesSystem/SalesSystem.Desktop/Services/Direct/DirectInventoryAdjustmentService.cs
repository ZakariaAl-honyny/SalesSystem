using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة تسويات المخزون — يفوّض كل المنطق إلى IInventoryAdjustmentService في طبقة الأعمال.
/// </summary>
public class DirectInventoryAdjustmentService : IInventoryAdjustmentDesktopService
{
    private readonly BizInterfaces.IInventoryAdjustmentService _bll;
    private readonly ISessionService _session;

    public DirectInventoryAdjustmentService(BizInterfaces.IInventoryAdjustmentService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<InventoryAdjustmentDto>> GetAll(
        bool includeInactive = false)
    {
        try
        {
            // ملاحظة: خدمة الأعمال تُصفّي الملغاة ما لم يُطلب includeInactive.
            var result = _bll.GetAll(includeInactive);
            return result.IsSuccess
                ? Result<IReadOnlyList<InventoryAdjustmentDto>>.Success(result.Value!)
                : Result<IReadOnlyList<InventoryAdjustmentDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة تسويات المخزون");
            return Result<IReadOnlyList<InventoryAdjustmentDto>>.Failure("تعذر تحميل قائمة تسويات المخزون");
        }
    }

    public Result<InventoryAdjustmentDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر تحميل تسوية المخزون");
        }
    }

    public Result<InventoryAdjustmentDto> Create(
        CreateInventoryAdjustmentRequest request)
    {
        try
        {
            return _bll.Create(request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء تسوية مخزون");
            return Result<InventoryAdjustmentDto>.Failure("تعذر إنشاء تسوية المخزون");
        }
    }

    public Result<InventoryAdjustmentDto> Post(int id)
    {
        try
        {
            return _bll.Post(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل تسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر ترحيل تسوية المخزون");
        }
    }

    public Result Cancel(int id)
    {
        try
        {
            return _bll.Cancel(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء تسوية المخزون {AdjustmentId}", id);
            return Result.Failure("تعذر إلغاء تسوية المخزون");
        }
    }

    public Result<InventoryAdjustmentDto> AddLine(
        int id, AddInventoryAdjustmentLineRequest request)
    {
        try
        {
            return _bll.AddLine(adjustmentId: id, request);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إضافة صنف لتسوية المخزون {AdjustmentId}", id);
            return Result<InventoryAdjustmentDto>.Failure("تعذر إضافة صنف لتسوية المخزون");
        }
    }
}
