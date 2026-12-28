using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة تقرير «الربح حسب العميل» — TASK-092 (Stage A · محاكاة فقط):
/// المبيعات وعدد الفواتير تُستهلك من العقد القائم <see cref="MockSalesReportDesktopService.GetSalesByCustomerAsync"/>
/// (RULE-N169 — لا نسخة ثانية من التصفية الزمنية ولا التجميع)، والتكلفة = مجموع (كمية سطر البيع × تكلفته)
/// لسطور فواتير البيع المُرحَّلة خلال النطاق (بذور <c>MockData</c> تحمل <c>UnitCost</c> من
/// <c>ProductUnits.CostPrice</c> — R-14). الربح = إجمالي المبيعات − التكلفة، والهامش = الربح ÷ المبيعات × 100
/// (على مقياس 0..100 — يُعرض بـ <c>GridFormatKind.Ratio</c>).
/// لا تلمس قاعدة البيانات ولا أي اتصال شبكي ولا ترمي استثناءً.
/// </summary>
public class MockProfitByCustomerReportDesktopService : IProfitByCustomerReportDesktopService
{
    /// <summary>الفواتير المُرحَّلة فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    private const string DateRangeError = "تاريخ البداية يجب أن يكون قبل تاريخ النهاية";

    public async Task<Result<IReadOnlyList<ProfitByCustomerDto>>> GetProfitByCustomerAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            return Result<IReadOnlyList<ProfitByCustomerDto>>.Failure(DateRangeError);

        // المبيعات وعدد الفواتير وأسماء العملاء من العقد القائم (RULE-N169 — مصدر واحد للتجميع والتصفية الزمنية).
        var salesResult = await new MockSalesReportDesktopService().GetSalesByCustomerAsync(from, to, ct);
        if (!salesResult.IsSuccess || salesResult.Value is null)
            return Result<IReadOnlyList<ProfitByCustomerDto>>.Failure(
                salesResult.Error ?? "تعذر تحميل تقرير الربح حسب العميل", salesResult.ErrorCode);

        var costByCustomer = PostedInvoices(from, to)
            .GroupBy(i => i.CustomerId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Items.Sum(MockInvoiceMath.LineCost)));

        var list = salesResult.Value
            .Select(s =>
            {
                var totalSales = s.TotalAmount;
                var totalCost = MockInvoiceMath.Money(costByCustomer.TryGetValue(s.CustomerId, out var cost) ? cost : 0m);
                var totalProfit = MockInvoiceMath.Money(totalSales - totalCost);
                return new ProfitByCustomerDto(
                    s.CustomerId,
                    s.CustomerName,
                    s.InvoiceCount,
                    totalSales,
                    totalCost,
                    totalProfit,
                    MockInvoiceMath.MarginPercent(sales: totalSales, profit: totalProfit));
            })
            .OrderByDescending(d => d.TotalProfit)
            .ThenByDescending(d => d.TotalSales)
            .ToList();

        return Result<IReadOnlyList<ProfitByCustomerDto>>.Success(list);
    }

    private static IEnumerable<SalesInvoiceDto> PostedInvoices(DateTime from, DateTime to)
        => MockData.Invoices
            .Where(i => i.Status == Posted)
            .Where(i => i.InvoiceDate.Date >= from.Date && i.InvoiceDate.Date <= to.Date);

    // تكلفة سطر البيع والهامش وتقريب المال من البيت الواحد MockInvoiceMath (G9-F4 — RULE-N169/N172):
    // MockInvoiceMath.LineCost و MockInvoiceMath.MarginPercent و MockInvoiceMath.Money (لا نسخة محلية).
}
