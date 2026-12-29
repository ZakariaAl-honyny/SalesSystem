using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لبيانات لوحة المعلومات — يستدعي خدمات طبقة الأعمال داخل نفس العملية.
/// </summary>
public class DirectDashboardService : IDashboardDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectDashboardService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<DashboardSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                return await reports.GetDashboardSummaryAsync(ct);
            });
        }
        catch (Exception)
        {
            return Result<DashboardSummaryDto>.Failure("حدث خطأ أثناء جلب ملخص لوحة المعلومات");
        }
    }
}
