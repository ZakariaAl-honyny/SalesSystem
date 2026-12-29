using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة تقارير البيع — يفوّض كل المنطق إلى ISalesReportService في طبقة الأعمال.
/// </summary>
public class DirectSalesReportService : ISalesReportDesktopService
{
    private readonly BizInterfaces.ISalesReportService _bll;

    public DirectSalesReportService(BizInterfaces.ISalesReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<SalesByCustomerDto>> GetSalesByCustomer(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetSalesByCustomer(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<SalesByCustomerDto>>.Success(result.Value!)
                : Result<IReadOnlyList<SalesByCustomerDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب العميل");
            return Result<IReadOnlyList<SalesByCustomerDto>>.Failure("تعذر تحميل تقرير المبيعات حسب العميل");
        }
    }

    public Result<IReadOnlyList<SalesByProductDto>> GetSalesByProduct(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetSalesByProduct(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<SalesByProductDto>>.Success(result.Value!)
                : Result<IReadOnlyList<SalesByProductDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب الصنف");
            return Result<IReadOnlyList<SalesByProductDto>>.Failure("تعذر تحميل تقرير المبيعات حسب الصنف");
        }
    }

    public Result<IReadOnlyList<SalesByCategoryDto>> GetSalesByCategory(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetSalesByCategory(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<SalesByCategoryDto>>.Success(result.Value!)
                : Result<IReadOnlyList<SalesByCategoryDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب المجموعة");
            return Result<IReadOnlyList<SalesByCategoryDto>>.Failure("تعذر تحميل تقرير المبيعات حسب المجموعة");
        }
    }

    public Result<IReadOnlyList<DailySalesSummaryDto>> GetDailySalesSummary(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetDailySalesSummary(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<DailySalesSummaryDto>>.Success(result.Value!)
                : Result<IReadOnlyList<DailySalesSummaryDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل الملخص اليومي للمبيعات");
            return Result<IReadOnlyList<DailySalesSummaryDto>>.Failure("تعذر تحميل الملخص اليومي للمبيعات");
        }
    }
}
