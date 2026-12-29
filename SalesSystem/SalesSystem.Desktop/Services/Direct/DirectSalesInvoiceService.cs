using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة فواتير البيع — يفوّض كل المنطق إلى ISalesService في طبقة الأعمال (بدون HTTP).
/// </summary>
public class DirectSalesInvoiceService : ISalesInvoiceDesktopService
{
    private readonly BizInterfaces.ISalesService _bll;
    private readonly ISessionService _session;

    public DirectSalesInvoiceService(BizInterfaces.ISalesService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<SalesInvoiceDto>> GetAll(
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        byte? status = null)
    {
        try
        {
            var result = _bll.GetAll(
                customerId: null,
                status: status,
                search: search,
                from: from,
                to: to,
                page: 1,
                pageSize: int.MaxValue,
                includeInactive: false);

            return result.IsSuccess
                ? Result<IReadOnlyList<SalesInvoiceDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<SalesInvoiceDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة فواتير البيع");
            return Result<IReadOnlyList<SalesInvoiceDto>>.Failure("تعذر تحميل قائمة فواتير البيع");
        }
    }

    public Result<SalesInvoiceDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل فاتورة البيع {InvoiceId}", id);
            return Result<SalesInvoiceDto>.Failure("تعذر تحميل فاتورة البيع");
        }
    }

    public Result<SalesInvoiceDto> Create(CreateSalesInvoiceRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء فاتورة البيع");
            return Result<SalesInvoiceDto>.Failure("تعذر إنشاء فاتورة البيع");
        }
    }

    public Result<SalesInvoiceDto> Update(int id, CreateSalesInvoiceRequest r)
    {
        try
        {
            // Create → Update: الحقل غير الموجود في UpdateSalesInvoiceRequest (InvoiceNo) لا يُحدَّث.
            var request = new UpdateSalesInvoiceRequest(
                WarehouseId: r.WarehouseId,
                CustomerId: r.CustomerId,
                InvoiceDate: r.InvoiceDate,
                PaymentType: r.PaymentType,
                DiscountAmount: r.DiscountAmount,
                OtherCharges: r.OtherCharges,
                PaidAmount: r.PaidAmount,
                CashBoxId: r.CashBoxId,
                Notes: r.Notes,
                Items: r.Items,
                DiscountType: r.DiscountType,
                DiscountRate: r.DiscountRate);

            return _bll.Update(id, request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحديث فاتورة البيع {InvoiceId}", id);
            return Result<SalesInvoiceDto>.Failure("تعذر تحديث فاتورة البيع");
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
            Serilog.Log.Error(ex, "فشل ترحيل فاتورة البيع {InvoiceId}", id);
            return Result.Failure("تعذر ترحيل فاتورة البيع");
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
            Serilog.Log.Error(ex, "فشل إلغاء فاتورة البيع {InvoiceId}", id);
            return Result.Failure("تعذر إلغاء فاتورة البيع");
        }
    }
}
