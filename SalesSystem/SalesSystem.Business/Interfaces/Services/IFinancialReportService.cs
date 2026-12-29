using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

public interface IFinancialReportService
{
    /// <summary>
    /// Gets the income statement (قائمة الدخل) for a date range.
    /// Returns revenue items (gross sales, sales returns, net revenue), cost items (COGS, expenses),
    /// and net profit/loss (صافي الربح/الخسارة).
    /// </summary>
    Result<List<IncomeStatementDto>> GetIncomeStatement(DateTime from, DateTime to);

    /// <summary>
    /// Gets cash flow report (كشف التدفق النقدي) for a date range, optionally filtered by cash box.
    /// </summary>
    Result<CashFlowReportDto> GetCashFlowReport(DateTime from, DateTime to, int? cashBoxId);

    /// <summary>
    /// Gets customer account statement (كشف حساب عميل) for a date range.
    /// </summary>
    Result<List<AccountStatementDto>> GetAccountStatement(int customerId, DateTime from, DateTime to);

    /// <summary>
    /// Gets supplier account statement (كشف حساب مورد) for a date range.
    /// </summary>
    Result<List<AccountStatementDto>> GetSupplierStatement(int supplierId, DateTime from, DateTime to);
}
