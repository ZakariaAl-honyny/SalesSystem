using SalesSystem.DTO;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية لسندات صرف الموردين — مستقلة للاختبار بدون API.
/// </summary>
/// <remarks>
/// R-14 (TASK-066): المبالغ مضبوطة بحيث لا يتجاوز مجموع دفعات كل مورد مستحقه
/// (فواتير <c>MockPurchasesData.Purchases</c> المرحّلة − مرتجع الشراء المرحّل 2001 = 45,000):
/// <list type="bullet">
/// <item>المورد 1: مستحق 120,000 − مرتجع 45,000 = 75,000 · دفعات 2001 (45,000) + 2005 (20,000) = 65,000 ⇒ الرصيد 10,000</item>
/// <item>المورد 2: فاتورة 5002 مدفوعة بالكامل (مستحق 0) ⇒ لا سندات</item>
/// <item>المورد 3: بلا فواتير شراء (مستحق 0) ⇒ لا سندات</item>
/// <item>المورد 4: مستحق 52,500 · دفعة 2004 (45,000) ⇒ الرصيد 7,500</item>
/// </list>
/// R-1: كل سند صرف يُرحَّل عند الإنشاء (Status = InvoiceStatus.Posted = 2 · StatusName = «مرحّل»)
/// ومربوط بصندوق (<c>CashBoxId = 1</c> — الصندوق الرئيسي الموجود في البذور) ليظهر في حركة/ملخص الصندوق.
/// أرقام السندات 2001/2004/2005 تُركت كما هي (2001 كان للمورد 1 · 2004 للمورد 4 · 2005 للمورد 1) —
/// وأُزيلت 2002/2003 (موردان بلا مستحق) فبقي أعلى رقم 2005 ⇒ الرقم التالي من التسلسل 2006 كما هو.
/// </remarks>
internal static class MockSupplierPaymentsData
{
    public static List<SupplierPaymentDto> Payments { get; } = new()
    {
        // ── سند 1: شيك بنكي لمجموعة هائل سعيد ──
        new SupplierPaymentDto(
            Id: 1,
            PaymentNo: "2001",
            SupplierId: 1,
            SupplierName: "مجموعة هائل سعيد أنعم وشركاه",
            Amount: 45000m,
            PaymentMethod: 3, // تحويل بنكي
            PaymentDate: new DateOnly(2026, 9, 1),
            PurchaseInvoiceId: null,
            Notes: "سداد دفعة من مستحقات فواتير الزيوت والمواد التموينية",
            CashBoxId: 1,
            Status: 2, // Posted
            StatusName: "مرحّل"),

        // ── سند 4: تحويل بنكي لشركة الكبوس ──
        new SupplierPaymentDto(
            Id: 4,
            PaymentNo: "2004",
            SupplierId: 4,
            SupplierName: "شركة الكبوس للتجارة والصناعة",
            Amount: 45000m,
            PaymentMethod: 3, // تحويل بنكي
            PaymentDate: new DateOnly(2026, 9, 15),
            PurchaseInvoiceId: null,
            Notes: "سداد دفعة على الحساب عن توريد شاي وبهارات",
            CashBoxId: 1,
            Status: 2, // Posted
            StatusName: "مرحّل"),

        // ── سند 5: نقداً لمجموعة هائل سعيد (دفعة ثانية) ──
        new SupplierPaymentDto(
            Id: 5,
            PaymentNo: "2005",
            SupplierId: 1,
            SupplierName: "مجموعة هائل سعيد أنعم وشركاه",
            Amount: 20000m,
            PaymentMethod: 1, // نقدي
            PaymentDate: new DateOnly(2026, 9, 20),
            PurchaseInvoiceId: null,
            Notes: "دفعة نقدية على الحساب الجاري — سداد جزئي",
            CashBoxId: 1,
            Status: 2, // Posted
            StatusName: "مرحّل")
    };
}
