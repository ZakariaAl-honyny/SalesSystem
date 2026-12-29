using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL supplier-payment service (in-process, no HTTP).
/// </summary>
public class DirectSupplierPaymentService : ISupplierPaymentDesktopService
{
    private readonly BizInterfaces.ISupplierPaymentService _bll;
    private readonly ISessionService _session;

    public DirectSupplierPaymentService(BizInterfaces.ISupplierPaymentService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<SupplierPaymentDto>> GetAll(
        int? supplierId = null, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            // BLL filters by search text only; supplier filtering is applied client-side on the returned set.
            var result = _bll.GetAll(null, from, to, 1, int.MaxValue);
            if (!result.IsSuccess)
                return Result<IReadOnlyList<SupplierPaymentDto>>.Failure(
                    result.Error ?? "تعذر تحميل مدفوعات الموردين.", result.ErrorCode);

            var items = result.Value?.Items.ToList() ?? new List<SupplierPaymentDto>();
            if (supplierId.HasValue)
                items = items.Where(p => p.SupplierId == supplierId.Value).ToList();

            return Result<IReadOnlyList<SupplierPaymentDto>>.Success(items);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierPaymentService.GetAll failed");
            return Result<IReadOnlyList<SupplierPaymentDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل مدفوعات الموردين.");
        }
    }

    public Result<SupplierPaymentDto> Create(CreateSupplierPaymentRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierPaymentService.Create failed");
            return Result<SupplierPaymentDto>.Failure("حدث خطأ غير متوقع أثناء إضافة دفعة المورد.");
        }
    }

    public Result Cancel(int id)
    {
        try
        {
            return _bll.Cancel(id, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectSupplierPaymentService.Cancel failed");
            return Result.Failure("تعذر إلغاء سند الصرف.");
        }
    }
}
