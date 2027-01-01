using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;

namespace AccountingLab.Business.Interfaces;

public interface IGeneralLedgerService
{
    Task<Result<AccountStatementReportDto>> GetAccountStatementAsync(int accountId, DateTime fromDate, DateTime toDate, CancellationToken ct = default);
}
