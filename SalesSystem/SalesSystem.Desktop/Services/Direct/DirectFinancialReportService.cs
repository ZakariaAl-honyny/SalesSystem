using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لخدمة التقارير المالية الباقية في V1 — ينادي طبقة الأعمال داخل نفس العملية.
/// أربعة تقارير فقط: قائمة الدخل · التدفق النقدي · كشف حساب العميل · كشف حساب المورد.
/// </summary>
/// <remarks>
/// كشوف تشغيلية مبنية على المستندات (فواتير · مرتجعات · سندات قبض · دفعات موردين):
/// قائمة الدخل · التدفق النقدي · كشف حساب العميل · كشف حساب المورّد.
/// </remarks>
public class DirectFinancialReportService : IFinancialReportDesktopService
{
    private readonly BizInterfaces.IFinancialReportService _bll;

    public DirectFinancialReportService(BizInterfaces.IFinancialReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<IncomeStatementDto>> GetIncomeStatement(
        DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetIncomeStatement(from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<IncomeStatementDto>>.Success(result.Value!)
                : Result<IReadOnlyList<IncomeStatementDto>>.Failure(
                    string.IsNullOrWhiteSpace(result.Error)
                        ? "تعذر تحميل قائمة الدخل. حاول مرة أخرى."
                        : result.Error,
                    result.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<IncomeStatementDto>>.Failure("تعذر تحميل قائمة الدخل. حاول مرة أخرى.");
        }
    }

    public Result<CashFlowReportDto> GetCashFlowReport(
        DateTime from, DateTime to, int? cashBoxId = null)
    {
        try
        {
            return _bll.GetCashFlowReport(from, to, cashBoxId);
        }
        catch (Exception)
        {
            return Result<CashFlowReportDto>.Failure("تعذر تحميل تقرير التدفق النقدي. حاول مرة أخرى.");
        }
    }

    public Result<IReadOnlyList<AccountStatementDto>> GetAccountStatement(
        int customerId, DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetAccountStatement(customerId, from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<AccountStatementDto>>.Success(result.Value!)
                : Result<IReadOnlyList<AccountStatementDto>>.Failure(
                    string.IsNullOrWhiteSpace(result.Error)
                        ? "تعذر تحميل كشف حساب العميل. حاول مرة أخرى."
                        : result.Error,
                    result.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<AccountStatementDto>>.Failure("تعذر تحميل كشف حساب العميل. حاول مرة أخرى.");
        }
    }

    public Result<IReadOnlyList<AccountStatementDto>> GetSupplierStatement(
        int supplierId, DateTime from, DateTime to)
    {
        try
        {
            var result = _bll.GetSupplierStatement(supplierId, from, to);
            return result.IsSuccess
                ? Result<IReadOnlyList<AccountStatementDto>>.Success(result.Value!)
                : Result<IReadOnlyList<AccountStatementDto>>.Failure(
                    string.IsNullOrWhiteSpace(result.Error)
                        ? "تعذر تحميل كشف حساب المورد. حاول مرة أخرى."
                        : result.Error,
                    result.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<AccountStatementDto>>.Failure("تعذر تحميل كشف حساب المورد. حاول مرة أخرى.");
        }
    }
}
