using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة تقارير المشتريات — تُشتق كل الأرقام من مخازن بيانات التجربة فقط:
/// <c>MockPurchasesData.Purchases</c> (الفواتير وسطورها)، <c>MockSuppliersData.Suppliers</c>
/// (أسماء الموردين) و<c>MockData.Products</c> (أسماء الأصناف)، و<c>MockSupplierPaymentsData</c>
/// (المدفوع/المتبقي الفعليان لكل فاتورة — TASK-081).
/// لا تلمس قاعدة البيانات ولا أي اتصال شبكي ولا ترمي استثناءً.
/// </summary>
public class MockPurchaseReportDesktopService : IPurchaseReportDesktopService
{
    /// <summary>الفواتير المرحّلة فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    private const string DateRangeError = "تاريخ البداية يجب أن يكون قبل تاريخ النهاية";
    private const string UnknownProduct = "غير معروف";
    private const string UnknownSupplier = "مورد";
    // G5-R5b (D-1) — نص PurchaseReportService.GetPurchasesByProductAsync:132 حرفياً عند فقد اسم الوحدة.
    private const string UnknownUnit = "غير معروف";

    // ═══════════════════════════════════════════════
    // 1) المشتريات حسب المورد
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<PurchasesBySupplierDto>>> GetPurchasesBySupplierAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            return Task.FromResult(Result<IReadOnlyList<PurchasesBySupplierDto>>.Failure(DateRangeError));

        var invoices = PostedPurchases(from, to);

        // TASK-081 — المدفوع/المتبقي الفعليان لكل فاتورة (المخزَّن عند الإنشاء + سندات الصرف المرحّلة
        // المرتبطة) من بيت الحساب الواحد MockSupplierPaymentsData — نظير PurchaseReportService في الباك-إند.
        var list = invoices
            .GroupBy(i => i.SupplierId)
            .Select(g => new PurchasesBySupplierDto(
                g.Key,
                SupplierName(g.Key, g.Select(i => i.SupplierName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))),
                g.Count(),
                // G5-27 — البيت الواحد للحساب المالي MockInvoiceMath.Money (RULE-N169/N172)
                MockInvoiceMath.Money(g.Sum(i => i.NetTotal)),
                MockInvoiceMath.Money(g.Sum(MockSupplierPaymentsData.EffectivePaid)),
                MockInvoiceMath.Money(g.Sum(MockSupplierPaymentsData.EffectiveRemaining))))
            .OrderByDescending(d => d.TotalAmount)
            .ToList();

        return Task.FromResult(Result<IReadOnlyList<PurchasesBySupplierDto>>.Success(list));
    }

    // ═══════════════════════════════════════════════
    // 2) المشتريات حسب الصنف
    // ═══════════════════════════════════════════════
    public Task<Result<IReadOnlyList<PurchasesByProductDto>>> GetPurchasesByProductAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            return Task.FromResult(Result<IReadOnlyList<PurchasesByProductDto>>.Failure(DateRangeError));

        var lines = PostedPurchases(from, to).SelectMany(i => i.Items);

        // G5-R5b (D-1) — نظير PurchaseReportService.GetPurchasesByProductAsync:123-143: التجميع بمفتاح
        // (ProductId + ProductUnitId) فلا تُخلط كميات وحدات إدخال مختلفة، واسم الوحدة من بذور ProductUnits.
        var list = lines
            .GroupBy(l => new { l.ProductId, l.ProductUnitId })
            .Select(g => new PurchasesByProductDto(
                g.Key.ProductId,
                ProductName(g.Key.ProductId, g.Select(l => l.ProductName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n))),
                Qty(g.Sum(l => l.Quantity)),
                MockInvoiceMath.Money(g.Sum(l => l.LineTotal)))
            {
                ProductUnitId = g.Key.ProductUnitId,
                UnitName = UnitName(g.Key.ProductUnitId, g.Select(l => l.ProductUnitName).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)))
            })
            .OrderByDescending(d => d.TotalCost)
            .ToList();

        return Task.FromResult(Result<IReadOnlyList<PurchasesByProductDto>>.Success(list));
    }

    // ═══════════════════════════════════════════════
    // مخازن البيانات المساعدة
    // ═══════════════════════════════════════════════

    private static List<PurchaseInvoiceDto> PostedPurchases(DateTime from, DateTime to)
    {
        var fromDate = DateOnly.FromDateTime(from.Date);
        var toDate = DateOnly.FromDateTime(to.Date);

        return MockPurchasesData.Purchases
            .Where(i => i.Status == Posted)
            .Where(i => i.InvoiceDate >= fromDate && i.InvoiceDate <= toDate)
            .ToList();
    }

    private static string SupplierName(int supplierId, string? fallback)
    {
        var name = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == supplierId)?.Name;
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        return !string.IsNullOrWhiteSpace(fallback) ? fallback! : UnknownSupplier;
    }

    private static string ProductName(int productId, string? fallback)
    {
        var name = MockData.Products.FirstOrDefault(p => p.Id == productId)?.Name;
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        return !string.IsNullOrWhiteSpace(fallback) ? fallback! : UnknownProduct;
    }

    private static string UnitName(int productUnitId, string? fallback)
    {
        var name = MockData.ProductUnits.FirstOrDefault(u => u.Id == productUnitId)?.UnitName;
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        return !string.IsNullOrWhiteSpace(fallback) ? fallback! : UnknownUnit;
    }

    // G5-27 — تقريب المال من البيت الواحد MockInvoiceMath.Money (لا نسخة محلية)؛
    // وتقريب الكمية (3 منازل) لا نظير له في MockInvoiceMath فيبقى هنا.
    private static decimal Qty(decimal value) => Math.Round(value, 3, MidpointRounding.AwayFromZero);
}
