using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية لسندات صرف الموردين — مستقلة للاختبار بدون API.
/// </summary>
/// <remarks>
/// S01-02/G-01 — <b>تواريخ البذور نسبية إلى اليوم داخل الشهر الحالي دائماً:</b> الشاشة تفتح
/// افتراضياً على «من بداية الشهر الحالي إلى اليوم» (RULE-N59)، فالتواريخ الثابتة في شهر سابق
/// كانت تُبقي الشبكة فارغة. التواريخ تُبنى عبر <see cref="DaysAgo"/> وتُقصّ عند بداية الشهر
/// الحالي (<c>Math.Min(days, DateTime.Today.Day - 1)</c>) فلا تخرج منه في أول أيام الشهر.
/// R-14 (TASK-066): المبالغ مضبوطة بحيث لا يتجاوز مجموع دفعات كل مورد مستحقه
/// (فواتير <c>MockPurchasesData.Purchases</c> المرحّلة − مرتجع الشراء المرحّل 2001 = 45,000):
/// <list type="bullet">
/// <item>المورد 2: مستحق 120,000 − مرتجع 45,000 = 75,000 · دفعات 2001 (45,000) + 2005 (20,000) = 65,000 ⇒ الرصيد 10,000
///   (G-02: السند 2001 مربوط بفاتورة الشراء 5001 للمورد نفسه ⇒ المدفوع الفعلي للفاتورة 45,000 والمتبقي الفعلي 75,000)</item>
/// <item>المورد 3: فاتورة 5002 مدفوعة بالكامل (مستحق 0) ⇒ لا سندات</item>
/// <item>المورد 4: بلا فواتير شراء (مستحق 0) ⇒ لا سندات</item>
/// <item>المورد 5: مستحق 52,500 · دفعة 2004 (45,000) ⇒ الرصيد 7,500 · وله سند ملغى 2002 (15,000) لا يدخل في أي حساب</item>
/// </list>
/// R-1: السندات المرحّلة تُرحَّل عند الإنشاء (Status = InvoiceStatus.Posted = 2 · StatusName = «مرحّل»)
/// ومربوطة بصندوق (<c>CashBoxId = 1</c> — الصندوق الرئيسي الموجود في البذور) ليظهر في حركة/ملخص الصندوق.
/// G-02 — سند بذرة ملغى (2002 للمورد 5 · Status = 3 · StatusName = «ملغي») يبقى في القائمة (RULE-004 —
/// الإلغاء حالة لا حذف) ولا يدخل في أي مجموع لأن كل حسابات القراءة تشترط <c>Status == Posted</c>.
/// أرقام السندات 2001/2002/2004/2005 (2001 للمورد 2 · 2004 للمورد 5 · 2005 للمورد 2) —
/// وأُزيل 2003 (مورد بلا مستحق) فبقي أعلى رقم 2005 ⇒ الرقم التالي من التسلسل 2006 كما هو.
/// </remarks>
internal static class MockSupplierPaymentsData
{
    /// <summary>
    /// تاريخ ميلادي داخل الشهر الحالي دائماً: <paramref name="days"/> أيام قبل اليوم، مقصوصاً
    /// عند بداية الشهر الحالي (لا يخرج منه في أول أيام الشهر — <c>DateTime.Today.Day - 1</c> أيام متاحة).
    /// </summary>
    private static DateOnly DaysAgo(int days)
        => DateOnly.FromDateTime(DateTime.Today.AddDays(-Math.Min(days, DateTime.Today.Day - 1)));

    public static List<SupplierPaymentDto> Payments { get; } = new()
    {
        // ── سند 1: شيك بنكي لمجموعة هائل سعيد — مربوط بفاتورة الشراء 5001 (G-02) ──
        new SupplierPaymentDto(
            Id: 1,
            PaymentNo: "2001",
            SupplierId: 2,
            SupplierName: "مجموعة هائل سعيد أنعم وشركاه",
            Amount: 45000m,
            PaymentMethod: 3, // تحويل بنكي
            PaymentDate: DaysAgo(3),
            PurchaseInvoiceId: 1, // فاتورة الشراء 5001 — المورد نفسه
            Notes: "سداد دفعة من فاتورة الشراء رقم 5001 — مواد غذائية",
            CashBoxId: 1,
            Status: 2, // Posted
            StatusName: "مرحّل"),

        // ── سند 2: سند ملغى (RULE-004 — الإلغاء حالة لا حذف · لا يدخل في أي حساب · G-02) ──
        new SupplierPaymentDto(
            Id: 2,
            PaymentNo: "2002",
            SupplierId: 5,
            SupplierName: "شركة الكبوس للتجارة والصناعة",
            Amount: 15000m,
            PaymentMethod: 1, // نقدي
            PaymentDate: DaysAgo(2),
            PurchaseInvoiceId: null,
            Notes: "سند صرف ملغى — لا يدخل في أي مجموع أو رصيد",
            CashBoxId: 1,
            Status: 3, // Cancelled
            StatusName: "ملغي"),

        // ── سند 4: تحويل بنكي لشركة الكبوس ──
        new SupplierPaymentDto(
            Id: 4,
            PaymentNo: "2004",
            SupplierId: 5,
            SupplierName: "شركة الكبوس للتجارة والصناعة",
            Amount: 45000m,
            PaymentMethod: 3, // تحويل بنكي
            PaymentDate: DaysAgo(1),
            PurchaseInvoiceId: null,
            Notes: "سداد دفعة على الحساب عن توريد شاي وبهارات",
            CashBoxId: 1,
            Status: 2, // Posted
            StatusName: "مرحّل"),

        // ── سند 5: نقداً لمجموعة هائل سعيد (دفعة ثانية) ──
        new SupplierPaymentDto(
            Id: 5,
            PaymentNo: "2005",
            SupplierId: 2,
            SupplierName: "مجموعة هائل سعيد أنعم وشركاه",
            Amount: 20000m,
            PaymentMethod: 1, // نقدي
            PaymentDate: DaysAgo(0), // اليوم — يظهر في تصفية «اليوم» أيضاً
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

    /// <summary>
    /// صافي مبالغ سندات الصرف المرحّلة (<c>Status = 2</c>) المرتبطة بفاتورة شراء واحدة — السند الملغى لا يُحتسب.
    /// R-20-4 (قرار المالك 2026-12-28): يُخصم منه العكس المرحّل المرتبط بالفاتورة ⇒ تخصيص الفاتورة ينقص
    /// ومتبقيها الفعّال يزيد (المعادلة واحدة في هذا البيت — لا نسخة ثانية).
    /// </summary>
    internal static decimal PostedAppliedForInvoice(int invoiceId)
    {
        decimal applied = Payments
            .Where(p => p.Status == PostedStatus && p.PurchaseInvoiceId == invoiceId)
            .Sum(p => p.Amount);

        decimal reversed = MockCashDocumentsData.PostedReversedForInvoice(
            CashDocumentKind.SupplierPaymentReversal, invoiceId);

        return Math.Max(0m, MockInvoiceMath.Money(applied - reversed));
    }

    /// <summary>المدفوع الفعلي = <c>PaidAmount</c> المخزَّن (المدفوع عند الإنشاء) + مخصصات السندات المرحّلة.</summary>
    internal static decimal EffectivePaid(PurchaseInvoiceDto invoice)
        => MockInvoiceMath.Money(invoice.PaidAmount + PostedAppliedForInvoice(invoice.Id));

    /// <summary>المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر.</summary>
    internal static decimal EffectiveRemaining(PurchaseInvoiceDto invoice)
        => Math.Max(0m, MockInvoiceMath.Money(invoice.NetTotal - EffectivePaid(invoice)));
}
