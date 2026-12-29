using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

/// <summary>
/// عقد التقارير المالية الباقية في V1 — أربعة تقارير فقط، وكلها مشتقة من المستندات التشغيلية:
/// قائمة الدخل · التدفق النقدي · كشف حساب العميل · كشف حساب المورد.
/// </summary>
/// <remarks>
/// كشوف تشغيلية مبنية على المستندات (فواتير · مرتجعات · سندات قبض · دفعات موردين):
/// قائمة الدخل · التدفق النقدي · كشف حساب العميل · كشف حساب المورّد.
/// </remarks>
public interface IFinancialReportDesktopService
{
    Result<IReadOnlyList<IncomeStatementDto>> GetIncomeStatement(DateTime from, DateTime to);
    Result<CashFlowReportDto> GetCashFlowReport(DateTime from, DateTime to, int? cashBoxId = null);
    Result<IReadOnlyList<AccountStatementDto>> GetAccountStatement(int customerId, DateTime from, DateTime to);
    Result<IReadOnlyList<AccountStatementDto>> GetSupplierStatement(int supplierId, DateTime from, DateTime to);
}
