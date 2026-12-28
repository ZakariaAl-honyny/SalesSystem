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
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Items.Sum(LineCost)));

        var list = salesResult.Value
            .Select(s =>
            {
                var totalSales = s.TotalAmount;
                var totalCost = Money(costByCustomer.TryGetValue(s.CustomerId, out var cost) ? cost : 0m);
                var totalProfit = Money(totalSales - totalCost);
                return new ProfitByCustomerDto(
                    s.CustomerId,
                    s.CustomerName,
                    s.InvoiceCount,
                    totalSales,
                    totalCost,
                    totalProfit,
                    ProfitMargin(totalProfit, totalSales));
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

    /// <summary>
    /// تكلفة سطر البيع = الكمية × UnitCost (من السطر إن كان &gt; 0 وإلا <c>ProductUnits.CostPrice</c>
    /// للوحدة أو الوحدة الأساسية) — نفس اشتقاق <c>MockSalesReportDesktopService.LineCost</c>
    /// (بذور <c>MockData.CreateInvoice</c> تكتب <c>UnitCost</c> من <c>CostPrice</c> — R-14).
    /// </summary>
    private static decimal LineCost(SalesInvoiceLineDto line)
    {
        var unitCost = line.UnitCost;
        if (unitCost <= 0m)
        {
            var unit = MockData.ProductUnits.FirstOrDefault(u => u.Id == line.ProductUnitId);
            unitCost = unit is not null && unit.ProductId == line.ProductId
                ? unit.CostPrice
                : MockData.ProductUnits
                    .FirstOrDefault(u => u.ProductId == line.ProductId && u.IsBaseUnit)?.CostPrice ?? 0m;
        }

        return unitCost * line.Quantity;
    }

    /// <summary>هامش الربح نسبة مئوية على مقياس 0..100 (كما GetSalesByProductAsync — يُعرض بـ GridFormatKind.Ratio).</summary>
    private static decimal ProfitMargin(decimal profit, decimal sales)
        => sales > 0m ? Math.Round(profit / sales * 100m, 2, MidpointRounding.AwayFromZero) : 0m;

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
