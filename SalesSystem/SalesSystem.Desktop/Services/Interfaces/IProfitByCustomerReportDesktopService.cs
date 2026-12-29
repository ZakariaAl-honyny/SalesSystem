using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

/// <summary>
/// عقد تقرير «الربح حسب العميل» — TASK-092 (Stage B — التنفيذ الحقيقي في DirectProfitByCustomerReportService).
/// واجهة مستقلة لا تمسّ <see cref="ISalesReportDesktopService"/>.
/// </summary>
public interface IProfitByCustomerReportDesktopService
{
    Result<IReadOnlyList<ProfitByCustomerDto>> GetProfitByCustomer(DateTime from, DateTime to);
}
