using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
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
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectSalesReportService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<SalesByCustomerDto>>> GetSalesByCustomerAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ISalesReportService>();
                var result = await bll.GetSalesByCustomerAsync(from, to, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<SalesByCustomerDto>>.Success(result.Value!)
                    : Result<IReadOnlyList<SalesByCustomerDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب العميل");
            return Result<IReadOnlyList<SalesByCustomerDto>>.Failure("تعذر تحميل تقرير المبيعات حسب العميل");
        }
    }

    public async Task<Result<IReadOnlyList<SalesByProductDto>>> GetSalesByProductAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ISalesReportService>();
                var result = await bll.GetSalesByProductAsync(from, to, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<SalesByProductDto>>.Success(result.Value!)
                    : Result<IReadOnlyList<SalesByProductDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب الصنف");
            return Result<IReadOnlyList<SalesByProductDto>>.Failure("تعذر تحميل تقرير المبيعات حسب الصنف");
        }
    }

    public async Task<Result<IReadOnlyList<SalesByCategoryDto>>> GetSalesByCategoryAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ISalesReportService>();
                var result = await bll.GetSalesByCategoryAsync(from, to, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<SalesByCategoryDto>>.Success(result.Value!)
                    : Result<IReadOnlyList<SalesByCategoryDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير المبيعات حسب المجموعة");
            return Result<IReadOnlyList<SalesByCategoryDto>>.Failure("تعذر تحميل تقرير المبيعات حسب المجموعة");
        }
    }

    public async Task<Result<IReadOnlyList<DailySalesSummaryDto>>> GetDailySalesSummaryAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.ISalesReportService>();
                var result = await bll.GetDailySalesSummaryAsync(from, to, ct);
                return result.IsSuccess
                    ? Result<IReadOnlyList<DailySalesSummaryDto>>.Success(result.Value!)
                    : Result<IReadOnlyList<DailySalesSummaryDto>>.Failure(result.Error!, result.ErrorCode);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل الملخص اليومي للمبيعات");
            return Result<IReadOnlyList<DailySalesSummaryDto>>.Failure("تعذر تحميل الملخص اليومي للمبيعات");
        }
    }
}
