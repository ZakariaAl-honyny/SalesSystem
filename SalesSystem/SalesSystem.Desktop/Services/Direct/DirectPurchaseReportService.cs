using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة تقارير الشراء — يفوّض كل المنطق إلى IPurchaseReportService في طبقة الأعمال.
/// </summary>
public class DirectPurchaseReportService : IPurchaseReportDesktopService
{
    private readonly BizInterfaces.IPurchaseReportService _bll;

    public DirectPurchaseReportService(BizInterfaces.IPurchaseReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<PurchasesBySupplierDto>> GetPurchasesBySupplier(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetPurchasesBySupplier(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<PurchasesBySupplierDto>>.Success(result.Value!)
                : Result<IReadOnlyList<PurchasesBySupplierDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المشتريات حسب المورد");
            return Result<IReadOnlyList<PurchasesBySupplierDto>>.Failure("تعذر تحميل تقرير المشتريات حسب المورد");
        }
    }

    public Result<IReadOnlyList<PurchasesByProductDto>> GetPurchasesByProduct(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetPurchasesByProduct(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<PurchasesByProductDto>>.Success(result.Value!)
                : Result<IReadOnlyList<PurchasesByProductDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المشتريات حسب الصنف");
            return Result<IReadOnlyList<PurchasesByProductDto>>.Failure("تعذر تحميل تقرير المشتريات حسب الصنف");
        }
    }
}
