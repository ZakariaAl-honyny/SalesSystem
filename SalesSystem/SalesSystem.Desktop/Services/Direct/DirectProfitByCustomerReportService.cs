using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// تنفيذ مباشر لخدمة تقرير «الربح حسب العميل» — TASK-092 Stage B (RULE-N168):
/// يفوّض كل المنطق إلى ISalesReportService.GetProfitByCustomer في طبقة الأعمال (RULE-N11/N12),
/// ولا يرمي استثناءً (RULE-N14) — يترجمه إلى Result.Failure عربي.
/// </summary>
public class DirectProfitByCustomerReportService : IProfitByCustomerReportDesktopService
{
    private readonly BizInterfaces.ISalesReportService _bll;

    public DirectProfitByCustomerReportService(BizInterfaces.ISalesReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<ProfitByCustomerDto>> GetProfitByCustomer(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetProfitByCustomer(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<ProfitByCustomerDto>>.Success(result.Value!)
                : Result<IReadOnlyList<ProfitByCustomerDto>>.Failure(result.Error!, result.ErrorCode);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تقرير الربح حسب العميل");
            return Result<IReadOnlyList<ProfitByCustomerDto>>.Failure("تعذر تحميل تقرير الربح حسب العميل");
        }
    }
}
