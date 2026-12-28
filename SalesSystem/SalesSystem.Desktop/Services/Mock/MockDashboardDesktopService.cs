using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة لوحة المعلومات — تُشتق أرقامها من مستندات بيانات التجربة <b>المرحّلة فقط</b> (F-29 / D-07):
/// <c>MockData.Invoices</c> · <c>MockPurchasesData.Purchases</c> · <c>MockReturnsData</c> ·
/// <c>MockCustomerReceiptsData</c> · <c>MockSupplierPaymentsData</c>، والمخزون المنخفض من نفس صفوف
/// تقرير المخزون المنخفض (<see cref="MockReportDesktopService.CountLowStockItems"/>).
/// لا قيم مفبركة ولا أرقام احتياطية ثابتة: عند فشل التحميل تُعاد رسالة عربية عبر <see cref="Result{T}.Failure"/>.
/// لا تلمس قاعدة البيانات ولا ترمي استثناءً أبداً.
/// </summary>
public class MockDashboardDesktopService : IDashboardDesktopService
{
    /// <summary>المستند المرحّل فقط (Draft = 1, Posted = 2, Cancelled = 3).</summary>
    private const byte Posted = 2;

    private const string DashboardError = "حدث خطأ أثناء إنشاء ملخص لوحة التحكم";

    public Task<Result<DashboardSummaryDto>> GetSummaryAsync(CancellationToken ct = default)
    {
        try
        {
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var todayDateOnly = DateOnly.FromDateTime(today);
            var monthStartDateOnly = DateOnly.FromDateTime(monthStart);

            // ═══════════════════════════════════════════════
            // المبيعات — المستندات المرحّلة فقط (F-29: كانت Status != 3 فتشمل المسودات)
            // ═══════════════════════════════════════════════
            var postedSales = MockData.Invoices
                .Where(i => i.Status == Posted)
                .ToList();

            var salesToday = postedSales
                .Where(i => i.InvoiceDate.Date == today)
                .ToList();

            var totalSalesToday = Money(salesToday.Sum(i => i.NetTotal));
            var numberOfSalesToday = salesToday.Count;
            var totalSalesMonth = Money(postedSales
                .Where(i => i.InvoiceDate.Date >= monthStart && i.InvoiceDate.Date <= today)
                .Sum(i => i.NetTotal));

            // ═══════════════════════════════════════════════
            // المشتريات — المستندات المرحّلة فقط
            // ═══════════════════════════════════════════════
            var postedPurchases = MockPurchasesData.Purchases
                .Where(p => p.Status == Posted)
                .ToList();

            var totalPurchasesToday = Money(postedPurchases
                .Where(p => p.InvoiceDate == todayDateOnly)
                .Sum(p => p.NetTotal));

            var totalPurchasesMonth = Money(postedPurchases
                .Where(p => p.InvoiceDate >= monthStartDateOnly && p.InvoiceDate <= todayDateOnly)
                .Sum(p => p.NetTotal));

            // ═══════════════════════════════════════════════
            // المخزون المنخفض — نفس صفوف تقرير المخزون المنخفض (لا رقم ثابت 3)
            // ═══════════════════════════════════════════════
            var lowStock = MockReportDesktopService.CountLowStockItems();

            // ═══════════════════════════════════════════════
            // الذمم — نفس معادلة تقريري أرصدة العملاء والموردين وPartyBalanceCalculator (D-07)
            // ═══════════════════════════════════════════════
            var postedSalesReturns = MockReturnsData.SalesReturns
                .Where(r => r.Status == Posted)
                .ToList();
            var postedReceipts = MockCustomerReceiptsData.Receipts
                .Where(r => r.Status == Posted)
                .ToList();

            // TASK-088: عكس سند القبض المرحّل (T3) يعكس أثر سند القبض (الخصم) ⇒ يُضاف للمستحق على العملاء.
            // البيت الواحد: PostedCustomerReceiptReversals — لا معادلة ثانية (RULE-N172).
            var customerReceiptReversals = MockData.Customers
                .Sum(c => MockCashBoxReportDesktopService.PostedCustomerReceiptReversals(c.Id));

            var totalReceivables = Money(
                postedSales.Sum(i => i.NetTotal - i.PaidAmount)
                - postedSalesReturns.Sum(MockCashBoxReportDesktopService.SalesReturnNetAmount)
                - postedReceipts.Sum(r => r.Amount)
                + customerReceiptReversals);

            var postedPurchaseReturns = MockReturnsData.PurchaseReturns
                .Where(r => r.Status == Posted)
                .ToList();
            // TASK-088: عكس سند الصرف المرحّل (T4) يعكس أثر سند الصرف (الخصم) ⇒ يُضاف لما للموردين.
            // البيت الواحد: PostedSupplierPaymentReversals — لا معادلة ثانية (RULE-N172).
            var supplierPaymentReversals = MockSuppliersData.Suppliers
                .Sum(s => MockCashBoxReportDesktopService.PostedSupplierPaymentReversals(s.Id));

            // R-1 (TASK-066): SupplierPaymentDto يحمل Status — تُحتسب السندات المرحّلة فقط (نفس شرط BLL: Status == Posted)
            var totalPayables = Money(
                postedPurchases.Sum(p => p.NetTotal - p.PaidAmount)
                - postedPurchaseReturns.Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount)
                - MockSupplierPaymentsData.Payments.Where(p => p.Status == Posted).Sum(p => p.Amount)
                + supplierPaymentReversals);

            // ═══════════════════════════════════════════════
            // الأعداد
            // ═══════════════════════════════════════════════
            var activeCustomers = MockData.Customers.Count(c => c.IsActive);
            var activeSuppliers = MockSuppliersData.Suppliers.Count(s => s.IsActive);
            var totalProducts = MockData.Products.Count(p => p.IsActive);

            var summary = new DashboardSummaryDto(
                TotalSalesToday: totalSalesToday,
                NumberOfSalesToday: numberOfSalesToday,
                TotalPurchasesToday: totalPurchasesToday,
                LowStockItemsCount: lowStock,
                ActiveCustomersCount: activeCustomers,
                ActiveSuppliersCount: activeSuppliers,
                TotalProductsCount: totalProducts,
                TotalReceivables: totalReceivables,
                TotalPayables: totalPayables,
                TotalSalesMonth: totalSalesMonth,
                TotalPurchasesMonth: totalPurchasesMonth);

            return Task.FromResult(Result<DashboardSummaryDto>.Success(summary));
        }
        catch (Exception)
        {
            // F-29: لا قيم احتياطية مفبركة — فشل عربي صريح
            return Task.FromResult(Result<DashboardSummaryDto>.Failure(DashboardError));
        }
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
