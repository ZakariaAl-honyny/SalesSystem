using System.Globalization;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة تسلسل أرقام المستندات (D-08): تقرأ الرقم التالي **بلا استهلاك** (Peek)
/// مطابقةً لـ<c>DocumentSequenceService.PeekNextAsync</c>.
/// <para>
/// القيمة الابتدائية لكل مفتاح في <see cref="StartNumbers"/> أعلى من أرقام بيانات المحاكاة المزروعة،
/// ويُؤخذ بعدها أكبر رقم قائم فعلاً في قوائم المحاكاة + 1 — فبعد حفظ أول مستند برقم مقترح لا يُعاد
/// اقتراح الرقم نفسه (وإلا رفضته المحاكاة كرقم مكرر).
/// </para>
/// </summary>
public class MockDocumentSequenceDesktopService : IDocumentSequenceDesktopService
{
    private const int DefaultStartNumber = 1;

    private static readonly IReadOnlyDictionary<string, int> StartNumbers =
        new Dictionary<string, int>(StringComparer.Ordinal)
        {
            [SalesSystem.Common.DocumentSequenceKeys.SalesInvoice] = 1008,
            [SalesSystem.Common.DocumentSequenceKeys.PurchaseInvoice] = 5004,
            [SalesSystem.Common.DocumentSequenceKeys.SalesReturn] = 1004,
            [SalesSystem.Common.DocumentSequenceKeys.PurchaseReturn] = 2003,
            [SalesSystem.Common.DocumentSequenceKeys.CustomerReceipt] = 1006,
            [SalesSystem.Common.DocumentSequenceKeys.SupplierPayment] = 2006,
            [SalesSystem.Common.DocumentSequenceKeys.Expense] = 1007,
            [SalesSystem.Common.DocumentSequenceKeys.InventoryAdjustment] = 4
        };

    public Task<Result<int>> GetNextNumberAsync(string documentKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(documentKey))
            return Task.FromResult(Result<int>.Failure("نوع المستند مطلوب"));

        try
        {
            int start = StartNumbers.TryGetValue(documentKey, out int configured)
                ? configured
                : DefaultStartNumber;

            int next = Math.Max(start, MaxInMemoryNumber(documentKey) + 1);
            return Task.FromResult(Result<int>.Success(next));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل قراءة الرقم التالي للمستند في وضع التجربة {DocumentKey}", documentKey);
            return Task.FromResult(Result<int>.Failure("تعذر قراءة الرقم التالي للمستند"));
        }
    }

    /// <summary>أكبر رقم قائم في بيانات المحاكاة للمفتاح المطلوب (0 عند عدم وجود أرقام قابلة للقياس).</summary>
    private static int MaxInMemoryNumber(string documentKey)
    {
        switch (documentKey)
        {
            case SalesSystem.Common.DocumentSequenceKeys.SalesInvoice:
                return MockData.Invoices.Count == 0 ? 0 : MockData.Invoices.Max(i => i.InvoiceNo);
            case SalesSystem.Common.DocumentSequenceKeys.PurchaseInvoice:
                return MockPurchasesData.Purchases.Count == 0 ? 0 : MockPurchasesData.Purchases.Max(i => i.InvoiceNo);
            case SalesSystem.Common.DocumentSequenceKeys.SalesReturn:
                return MockReturnsData.SalesReturns.Count == 0 ? 0 : MockReturnsData.SalesReturns.Max(r => r.ReturnNo);
            case SalesSystem.Common.DocumentSequenceKeys.PurchaseReturn:
                return MockReturnsData.PurchaseReturns.Count == 0 ? 0 : MockReturnsData.PurchaseReturns.Max(r => r.ReturnNo);
            case SalesSystem.Common.DocumentSequenceKeys.CustomerReceipt:
                return MockCustomerReceiptsData.Receipts.Count == 0 ? 0 : MockCustomerReceiptsData.Receipts.Max(r => r.ReceiptNo);
            case SalesSystem.Common.DocumentSequenceKeys.SupplierPayment:
                return MockSupplierPaymentsData.Payments
                    .Select(p => int.TryParse(p.PaymentNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0)
                    .DefaultIfEmpty(0)
                    .Max();
            case SalesSystem.Common.DocumentSequenceKeys.Expense:
                return MockExpensesData.Expenses.Count == 0 ? 0 : MockExpensesData.Expenses.Max(e => e.ExpenseNo);
            case SalesSystem.Common.DocumentSequenceKeys.InventoryAdjustment:
                return MockInventoryData.Adjustments
                    .Select(a => int.TryParse(a.AdjustmentNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0)
                    .DefaultIfEmpty(0)
                    .Max();
            default:
                return 0;
        }
    }
}
