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
    private readonly BizInterfaces.ICashBoxReportService _bll;

    public DirectCashBoxReportService(BizInterfaces.ICashBoxReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<CashBoxSummaryDto>> GetCashBoxSummary(
        DateTime? asOfDate = null)
    {
        try
        {
            var r = _bll.GetCashBoxSummary(asOfDate);
            return r.IsSuccess
                ? Result<IReadOnlyList<CashBoxSummaryDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<CashBoxSummaryDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<CashBoxSummaryDto>>.Failure("حدث خطأ أثناء جلب ملخص الصناديق");
        }
    }
}
