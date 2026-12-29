using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة مرتجعات الشراء — يفوّض كل المنطق إلى IPurchaseReturnService في طبقة الأعمال.
/// </summary>
public class DirectPurchaseReturnService : IPurchaseReturnDesktopService
{
    private readonly BizInterfaces.IPurchaseReturnService _bll;
    private readonly ISessionService _session;

    public DirectPurchaseReturnService(BizInterfaces.IPurchaseReturnService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<PurchaseReturnDto>> GetAll(
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        int? supplierId = null,
        bool includeInactive = false)
    {
        try
        {
            var result = _bll.GetAll(
                supplierId: supplierId,
                page: 1,
                pageSize: int.MaxValue,
                includeInactive: includeInactive,
                search: search,
                from: from,
                to: to);

            return result.IsSuccess
                ? Result<IReadOnlyList<PurchaseReturnDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<PurchaseReturnDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة مرتجعات الشراء");
            return Result<IReadOnlyList<PurchaseReturnDto>>.Failure("تعذر تحميل قائمة مرتجعات الشراء");
        }
    }

    public Result<PurchaseReturnDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل مرتجع الشراء {ReturnId}", id);
            return Result<PurchaseReturnDto>.Failure("تعذر تحميل مرتجع الشراء");
        }
    }

    public Result<PurchaseReturnDto> Create(CreatePurchaseReturnRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء مرتجع الشراء");
            return Result<PurchaseReturnDto>.Failure("تعذر إنشاء مرتجع الشراء");
        }
    }

    public Result Post(int id)
    {
        try
        {
            var result = _bll.Post(id, UserId);
            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل مرتجع الشراء {ReturnId}", id);
            return Result.Failure("تعذر ترحيل مرتجع الشراء");
        }
    }

    public Result Cancel(int id)
    {
        try
        {
            var result = _bll.Cancel(id, UserId);
            return result.IsSuccess
                ? Result.Success()
                : Result.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء مرتجع الشراء {ReturnId}", id);
            return Result.Failure("تعذر إلغاء مرتجع الشراء");
        }
    }
}
