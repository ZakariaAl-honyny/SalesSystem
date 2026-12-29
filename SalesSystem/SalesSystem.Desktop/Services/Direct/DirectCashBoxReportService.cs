using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لتقارير الصناديق — يستدعي خدمات طبقة الأعمال داخل نفس العملية.
/// </summary>
public class DirectCashBoxReportService : ICashBoxReportDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectCashBoxReportService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<CashBoxSummaryDto>>> GetCashBoxSummaryAsync(
        DateTime? asOfDate = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.ICashBoxReportService>();
                var r = await reports.GetCashBoxSummaryAsync(asOfDate, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<CashBoxSummaryDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<CashBoxSummaryDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<CashBoxSummaryDto>>.Failure("حدث خطأ أثناء جلب ملخص الصناديق");
        }
    }
}
