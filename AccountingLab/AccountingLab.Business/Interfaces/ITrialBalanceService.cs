using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;

namespace AccountingLab.Business.Interfaces;

public interface ITrialBalanceService
{
    Task<Result<TrialBalanceReportDto>> GetAsync(DateTime fromDate, DateTime toDate, CancellationToken ct = default);
}
