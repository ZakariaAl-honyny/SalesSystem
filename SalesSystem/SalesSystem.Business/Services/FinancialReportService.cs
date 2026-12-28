using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Models;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Services;

public class FinancialReportService : IFinancialReportService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<FinancialReportService> _logger;

    public FinancialReportService(IUnitOfWork uow, ILogger<FinancialReportService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    // ─── Income Statement ──────────────────────────────────────────

    /// <summary>
    /// D-07-1 (F-01): صافي الإيرادات (مبيعات − مرتجعات) − تكلفة البضاعة المباعة (COGS) − المصروفات.
    /// </summary>
    public async Task<Result<List<IncomeStatementDto>>> GetIncomeStatementAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<IncomeStatementDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Generating income statement from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            var salesInvoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);
            var grossSales = FinancialRounding.Money(salesInvoices.Sum(si => si.NetTotal));

            var salesReturns = await _uow.SalesReturns.ToListAsync(
                sr => sr.Status == InvoiceStatus.Posted && sr.ReturnDate >= fromDate && sr.ReturnDate < toExclusive,
                null, ct, false, "Lines.SalesInvoiceLine");
            var salesReturnsNet = FinancialRounding.Money(
                salesReturns.Sum(sr => Math.Max(0m, PartyBalanceCalculator.SalesReturnNetAmount(sr))));

            // COGS المبيعات = Σ (الكمية × UnitCost المُدخلة بعد TASK-059) لسطور الفواتير المرحّلة في الفترة
            var salesInvoiceLines = await _uow.SalesInvoiceLines.ToListAsync(
                l => l.SalesInvoice!.Status == InvoiceStatus.Posted
                  && l.SalesInvoice.InvoiceDate >= fromDate
                  && l.SalesInvoice.InvoiceDate < toExclusive,
                null, ct);
            var cogsSales = FinancialRounding.Money(salesInvoiceLines.Sum(l => l.Quantity * l.UnitCost));

            // COGS المرتجعات = Σ (كمية المرتجع × تكلفة سطر الفاتورة الأصلي)
            var cogsReturns = FinancialRounding.Money(
                salesReturns.SelectMany(sr => sr.Lines)
                    .Sum(l => l.Quantity * (l.SalesInvoiceLine?.UnitCost ?? 0m)));

            var expenseRows = await _uow.Expenses.ToListAsync(
                e => e.Status == InvoiceStatus.Posted && e.ExpenseDate >= fromDate && e.ExpenseDate < toExclusive,
                ct: ct);
            var expenses = FinancialRounding.Money(expenseRows.Sum(e => e.Amount));

            var netRevenue = FinancialRounding.Money(grossSales - salesReturnsNet);
            var cogs = FinancialRounding.Money(cogsSales - cogsReturns);
            var netProfit = FinancialRounding.Money(netRevenue - cogs - expenses);

            var items = new List<IncomeStatementDto>
            {
                new("إيرادات", "إيرادات المبيعات", grossSales),
                new("إيرادات", "مرتجعات المبيعات", -salesReturnsNet),
                new("إيرادات", "صافي الإيرادات", netRevenue),
                new("تكاليف", "تكلفة البضاعة المباعة", cogs),
                new("تكاليف", "المصروفات", expenses),
                new(netProfit >= 0 ? "أرباح" : "خسائر",
                    netProfit >= 0 ? "صافي الربح" : "صافي الخسارة",
                    Math.Abs(netProfit))
            };

            _logger.LogInformation(
                "Income statement generated: GrossSales={GrossSales}, Returns={Returns}, NetRevenue={NetRevenue}, COGS={Cogs}, Expenses={Expenses}, Net={NetProfit}",
                grossSales, salesReturnsNet, netRevenue, cogs, expenses, netProfit);

            return Result<List<IncomeStatementDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating income statement");
            return Result<List<IncomeStatementDto>>.Failure("حدث خطأ أثناء إنشاء قائمة الدخل");
        }
    }

    // ─── Cash Flow Report ─────────────────────────────────────────────────

    /// <summary>
    /// D-07-2 (F-02): تدفق نقدي من المصدر الموحّد <see cref="CashMovementCalculator"/> برصيد افتتاحي محسوب.
    /// </summary>
    public async Task<Result<CashFlowReportDto>> GetCashFlowReportAsync(DateTime from, DateTime to, int? cashBoxId, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<CashFlowReportDto>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            // G9-F1: قالب سجل ثابت لكل فرع بدل دمج نصّي شرطي لقالب فيه {CashBoxId} مع تمرير 3 وسائط دائماً.
            if (cashBoxId.HasValue)
                _logger.LogInformation(
                    "Generating cash flow report from {From} to {To} for cash box {CashBoxId}",
                    from, to, cashBoxId.Value);
            else
                _logger.LogInformation("Generating cash flow report from {From} to {To}", from, to);

            var summary = await CashMovementCalculator.ComputeAsync(_uow, cashBoxId, from, to, ct);

            var dto = new CashFlowReportDto(
                OpeningBalance: summary.OpeningBalance,
                TotalIncome: summary.TotalIncome,
                TotalExpense: summary.TotalExpense,
                NetCashFlow: summary.NetMovement,
                ClosingBalance: summary.ClosingBalance,
                IncomeItems: summary.IncomeItems.ToList(),
                ExpenseItems: summary.ExpenseItems.ToList()
            );

            _logger.LogInformation(
                "Cash flow report generated: Opening={OpeningBalance}, Income={TotalIncome}, Expense={TotalExpense}, Net={NetCashFlow}, Closing={ClosingBalance}",
                summary.OpeningBalance, summary.TotalIncome, summary.TotalExpense, summary.NetMovement, summary.ClosingBalance);

            return Result<CashFlowReportDto>.Success(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating cash flow report");
            return Result<CashFlowReportDto>.Failure("حدث خطأ أثناء إنشاء تقرير التدفق النقدي");
        }
    }

    // ─── Account Statements ──────────────────────────────────────────────────────

    /// <summary>D-07-3 (F-04): كشف عميل يشمل الفواتير والسندات والمرتجعات والرصيد الافتتاحي.</summary>
    public async Task<Result<List<AccountStatementDto>>> GetAccountStatementAsync(int customerId, DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<AccountStatementDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
            if (customerId <= 0)
                return Result<List<AccountStatementDto>>.Failure("معرف العميل غير صالح");

            _logger.LogInformation("Generating account statement for customer {CustomerId} from {From} to {To}", customerId, from, to);

            var entries = await PartyBalanceCalculator.BuildCustomerStatementAsync(_uow, customerId, from, to, ct);
            var finalBalance = entries.Count > 0 ? entries[^1].Balance : 0m;

            _logger.LogInformation("Account statement for customer {CustomerId}: {Count} entries, final balance {Balance}",
                customerId, entries.Count, finalBalance);

            return Result<List<AccountStatementDto>>.Success(entries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating account statement for customer {CustomerId}", customerId);
            return Result<List<AccountStatementDto>>.Failure("حدث خطأ أثناء إنشاء كشف حساب العميل");
        }
    }

    /// <summary>D-07-3 (F-05): كشف مورد يشمل مرتجعات الشراء والدفعات المرحّلة والرصيد الافتتاحي.</summary>
    public async Task<Result<List<AccountStatementDto>>> GetSupplierStatementAsync(int supplierId, DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<AccountStatementDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
            if (supplierId <= 0)
                return Result<List<AccountStatementDto>>.Failure("معرف المورد غير صالح");

            _logger.LogInformation("Generating account statement for supplier {SupplierId} from {From} to {To}", supplierId, from, to);

            var entries = await PartyBalanceCalculator.BuildSupplierStatementAsync(_uow, supplierId, from, to, ct);
            var finalBalance = entries.Count > 0 ? entries[^1].Balance : 0m;

            _logger.LogInformation("Account statement for supplier {SupplierId}: {Count} entries, final balance {Balance}",
                supplierId, entries.Count, finalBalance);

            return Result<List<AccountStatementDto>>.Success(entries);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating account statement for supplier {SupplierId}", supplierId);
            return Result<List<AccountStatementDto>>.Failure("حدث خطأ أثناء إنشاء كشف حساب المورد");
        }
    }
}
