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

    /// <summary>حالة المستند كما في <c>InvoiceStatus</c> (RULE-019) — Posted = 2.</summary>
    private const byte PostedStatus = 2;

    // ═══════════════════════════════════════════════
    // القيم الفعلية للمدفوع/المتبقي — بيت الحساب الواحد (TASK-081 · RULE-N169/N172)
    // ═══════════════════════════════════════════════
    // قاعدة TASK-081: <c>PurchaseInvoice.PaidAmount/RemainingAmount</c> المخزَّن في
    // <c>MockPurchasesData.Purchases</c> هو «المدفوع عند إنشاء الفاتورة فقط» ولا يُعدَّل عند
    // إنشاء/إلغاء سند صرف. المدفوع الفعلي = المخزَّن + مجموع سندات الصرف المرحّلة (Posted)
    // المرتبطة بالفاتورة، والمتبقي الفعلي = NetTotal − المدفوع الفعلي بحد أدنى صفر —
    // نظير SupplierPaymentApplicationCalculator في الباك-إند، ويُستهلك عند القراءة فقط
    // (طبقة العرض والتحقق والتقارير) فلا تُنسخ المعادلة في أي ملف آخر.

    /// <summary>مجموع مبالغ سندات الصرف المرحّلة (<c>Status = 2</c>) المرتبطة بفاتورة شراء واحدة — السند الملغى لا يُحتسب.</summary>
    internal static decimal PostedAppliedForInvoice(int invoiceId)
        => MockInvoiceMath.Money(Payments
            .Where(p => p.Status == PostedStatus && p.PurchaseInvoiceId == invoiceId)
            .Sum(p => p.Amount));

    /// <summary>المدفوع الفعلي = <c>PaidAmount</c> المخزَّن (المدفوع عند الإنشاء) + مخصصات السندات المرحّلة.</summary>
    internal static decimal EffectivePaid(PurchaseInvoiceDto invoice)
        => MockInvoiceMath.Money(invoice.PaidAmount + PostedAppliedForInvoice(invoice.Id));

    /// <summary>المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر.</summary>
    internal static decimal EffectiveRemaining(PurchaseInvoiceDto invoice)
        => Math.Max(0m, MockInvoiceMath.Money(invoice.NetTotal - EffectivePaid(invoice)));
}
