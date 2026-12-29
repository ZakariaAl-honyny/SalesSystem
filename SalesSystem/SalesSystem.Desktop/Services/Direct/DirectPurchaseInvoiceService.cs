using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة فواتير الشراء — يفوّض كل المنطق إلى IPurchaseService في طبقة الأعمال.
/// </summary>
public class DirectPurchaseInvoiceService : IPurchaseInvoiceDesktopService
{
    private readonly BizInterfaces.IPurchaseService _bll;
    private readonly ISessionService _session;

    public DirectPurchaseInvoiceService(BizInterfaces.IPurchaseService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public Result<IReadOnlyList<PurchaseInvoiceDto>> GetAll(
        string? search = null,
        DateTime? from = null,
        DateTime? to = null,
        byte? status = null)
    {
        try
        {
            var result = _bll.GetAll(
                supplierId: null,
                status: status,
                search: search,
                from: from,
                to: to,
                page: 1,
                pageSize: int.MaxValue,
                includeInactive: false);

            return result.IsSuccess
                ? Result<IReadOnlyList<PurchaseInvoiceDto>>.Success(result.Value!.Items.ToList())
                : Result<IReadOnlyList<PurchaseInvoiceDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة فواتير الشراء");
            return Result<IReadOnlyList<PurchaseInvoiceDto>>.Failure("تعذر تحميل قائمة فواتير الشراء");
        }
    }

    public Result<PurchaseInvoiceDto> GetById(int id)
    {
        try
        {
            return _bll.GetById(id);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل فاتورة الشراء {InvoiceId}", id);
            return Result<PurchaseInvoiceDto>.Failure("تعذر تحميل فاتورة الشراء");
        }
    }

    public Result<PurchaseInvoiceDto> Create(CreatePurchaseInvoiceRequest r)
    {
        try
        {
            return _bll.Create(r, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إنشاء فاتورة الشراء");
            return Result<PurchaseInvoiceDto>.Failure("تعذر إنشاء فاتورة الشراء");
        }
    }

    public Result<PurchaseInvoiceDto> Update(int id, CreatePurchaseInvoiceRequest r)
    {
        try
        {
            // Create → Update: الحقل InvoiceNo غير موجود في UpdatePurchaseInvoiceRequest ولا يُحدَّث.
            var request = new UpdatePurchaseInvoiceRequest(
                WarehouseId: r.WarehouseId,
                SupplierId: r.SupplierId,
                InvoiceDate: r.InvoiceDate,
                PaymentType: r.PaymentType,
                DiscountAmount: r.DiscountAmount,
                DiscountType: r.DiscountType,
                DiscountRate: r.DiscountRate,
                OtherCharges: r.OtherCharges,
                PaidAmount: r.PaidAmount,
                Notes: r.Notes,
                AttachmentPath: r.AttachmentPath,
                Items: r.Items,
                CashBoxId: r.CashBoxId,
                SupplierInvoiceNo: r.SupplierInvoiceNo);

            return _bll.Update(id, request, UserId);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحديث فاتورة الشراء {InvoiceId}", id);
            return Result<PurchaseInvoiceDto>.Failure("تعذر تحديث فاتورة الشراء");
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
            Serilog.Log.Error(ex, "فشل ترحيل فاتورة الشراء {InvoiceId}", id);
            return Result.Failure("تعذر ترحيل فاتورة الشراء");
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
            Serilog.Log.Error(ex, "فشل إلغاء فاتورة الشراء {InvoiceId}", id);
            return Result.Failure("تعذر إلغاء فاتورة الشراء");
        }
    }
}
