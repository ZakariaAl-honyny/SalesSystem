using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICashBoxReportDesktopService
{
    Result<IReadOnlyList<CashBoxSummaryDto>> GetCashBoxSummary(DateTime? asOfDate = null);
}
