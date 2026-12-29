using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة مرتجعات البيع — يفوّض كل المنطق إلى ISalesReturnService في طبقة الأعمال.
/// </summary>
public class DirectSalesReturnService : ISalesReturnDesktopService
{
    private readonly BizInterfaces.ISalesReturnService _bll;
    private readonly ISessionService _session;

    public DirectSalesReturnService(BizInterfaces.ISalesReturnService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<SalesReturnDto>> GetAll(
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        int? customerId = null,
        bool includeInactive = false)
    {
        try
        {
            // G6-F1: تمرير البحث النصي ونطاق التاريخ إلى خدمة الأعمال (كانت تُتجاهل في الوضع الحقيقي)
            var result = _bll.GetAll(
                customerId: customerId,
                page: 1,
                pageSize: int.MaxValue,
                includeInactive: includeInactive,
                search: search,
                from: from,
                to: to);

            return result.IsSuccess
                ? Result<IReadOnlyList<SalesReturnDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<SalesReturnDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة مرتجعات البيع");
            return Result<IReadOnlyList<SalesReturnDto>>.Failure("تعذر تحميل قائمة مرتجعات البيع");
        }
    }

    public Result<SalesReturnDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل مرتجع البيع {ReturnId}", id);
            return Result<SalesReturnDto>.Failure("تعذر تحميل مرتجع البيع");
        }
    }

    public Result<SalesReturnDto> Create(CreateSalesReturnRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء مرتجع البيع");
            return Result<SalesReturnDto>.Failure("تعذر إنشاء مرتجع البيع");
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
            Serilog.Log.Error(ex, "فشل ترحيل مرتجع البيع {ReturnId}", id);
            return Result.Failure("تعذر ترحيل مرتجع البيع");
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
            Serilog.Log.Error(ex, "فشل إلغاء مرتجع البيع {ReturnId}", id);
            return Result.Failure("تعذر إلغاء مرتجع البيع");
        }
    }
}
