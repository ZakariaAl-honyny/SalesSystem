using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية لسندات قبض العملاء — مستوحاة من بيانات MockData.
/// التواريخ نسبية دائماً داخل «بداية الشهر الحالي ← اليوم» عبر <see cref="WithinThisMonth"/>.
/// </summary>
internal static class MockCustomerReceiptsData
{
    /// <summary>
    /// تاريخ نسبي داخل الشهر الحالي: اليوم ناقص <paramref name="daysAgo"/> يوماً،
    /// بحدٍّ أدنى عند أول يوم في الشهر الحالي (لا يعبر إلى شهر سابق).
    /// </summary>
    private static DateTime WithinThisMonth(int daysAgo)
        => DateTime.Today.AddDays(-Math.Min(daysAgo, DateTime.Today.Day - 1));

    public static List<CustomerReceiptDto> Receipts { get; } = new()
    {
        // ─── سند 1: مرحل — أحمد محمد علي — نقدي ───
        new CustomerReceiptDto(
            Id: 1,
            ReceiptNo: 1001,
            ReceiptDate: DateTime.Today,
            CustomerId: 2,
            CustomerName: "أحمد محمد علي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            Amount: 17500m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "تحصيل نقدي من العميل أحمد محمد علي سداداً لفاتورة البيع رقم 1007",
            Status: 2, // Posted
            StatusName: "مرحّل",
            PostedAt: DateTime.Today.AddHours(10),
            // التخصيص على فاتورة العميل نفسه: العميل 2 → الفاتورة 1007 (المتبقي 17,500).
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(1, 1, 7, 1007, 17500m, true)
            },
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده",
            UpdatedByUserName: "سامي عبدالملك الجوفي"
        ),

        // ─── سند 2: مرحل — شركة النور للتجارة — تحويل بنكي ───
        new CustomerReceiptDto(
            Id: 2,
            ReceiptNo: 1002,
            ReceiptDate: WithinThisMonth(3),
            CustomerId: 3,
            CustomerName: "شركة النور للتجارة",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            // R-14 (TASK-066): صافي الفاتورة 1002 (175,000) − مرتجع البيع المرحّل 1002 (50,000) = 125,000.
            Amount: 125000m,
            PaymentMethod: 3, // BankTransfer
            PaymentMethodName: "تحويل بنكي",
            Notes: "حوالة بنكية سداداً لفاتورة بيع جملة رقم 1002",
            Status: 2, // Posted
            StatusName: "مرحّل",
            PostedAt: WithinThisMonth(3).AddHours(14).AddMinutes(30),
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(2, 2, 2, 1002, 125000m, true)
            },
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي",
            UpdatedByUserName: "مدير النظام"
        ),

        // ─── سند 3: مسودة — مؤسسة اليمن الحديثة — نقدي ───
        new CustomerReceiptDto(
            Id: 3,
            ReceiptNo: 1003,
            ReceiptDate: WithinThisMonth(5),
            CustomerId: 4,
            CustomerName: "مؤسسة اليمن الحديثة",
            CashBoxId: 2,
            CashBoxName: "صندوق المعرض",
            Amount: 80000m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "دفعة مقدمة على حساب فاتورة قيد التجهيز",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده"
        ),

        // ─── سند 4: ملغى — محمد عبدالرحمن السالمي — نقدي ───
        new CustomerReceiptDto(
            Id: 4,
            ReceiptNo: 1004,
            ReceiptDate: WithinThisMonth(4),
            CustomerId: 5,
            CustomerName: "محمد عبدالرحمن السالمي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            Amount: 20000m,
            PaymentMethod: 1, // Cash
            PaymentMethodName: "نقدي",
            Notes: "سند ملغي — خطأ في التحصيل",
            Status: 3, // Cancelled
            StatusName: "ملغي",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "أحمد علي عبده",
            UpdatedByUserName: "مدير النظام"
        ),

        // ─── سند 5: مسودة — محلات البدر للمواد الغذائية — شيك ───
        new CustomerReceiptDto(
            Id: 5,
            ReceiptNo: 1005,
            ReceiptDate: WithinThisMonth(2),
            CustomerId: 7,
            CustomerName: "محلات البدر للمواد الغذائية",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            Amount: 200000m,
            PaymentMethod: 2, // Cheque
            PaymentMethodName: "شيك",
            Notes: "شيك بنكي رقم 550123 — سداد جزئي",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>(),
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي"
        ),

        // ─── سند 6: مسودة — محمد عبدالرحمن السالمي — شيك — مخصّص بالكامل على الفاتورة 1005 ───
        new CustomerReceiptDto(
            Id: 6,
            ReceiptNo: 1006,
            ReceiptDate: DateTime.Today,
            CustomerId: 5,
            CustomerName: "محمد عبدالرحمن السالمي",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            Amount: 12500m,
            PaymentMethod: 2, // Cheque
            PaymentMethodName: "شيك",
            Notes: "مسودة مخصّصة لاختبار حدّ التخصيص",
            Status: 1, // Draft
            StatusName: "مسودة",
            PostedAt: null,
            Applications: new List<CustomerReceiptApplicationDto>
            {
                new(3, 6, 5, 1005, 12500m, true)
            },
            IsActive: true,
            CreatedByUserName: "سامي عبدالملك الجوفي"
        )
    };

    // ═══════════════════════════════════════════════
    // القيم الفعلية للمدفوع/المتبقي — بيت الحساب الواحد (TASK-086 §16 · RULE-N169/N172)
    // ═══════════════════════════════════════════════
    // قاعدة §16: <c>SalesInvoice.PaidAmount/RemainingAmount</c> المخزَّن في
    // <c>MockData.Invoices</c> هو «المدفوع عند إنشاء الفاتورة فقط» ولا يُعدَّل عند
    // إنشاء/إلغاء سند قبض. المدفوع الفعلي = المخزَّن + مجموع تخصيصات سندات القبض المرحّلة
    // (Posted) المرتبطة بالفاتورة، والمتبقي الفعلي = NetTotal − المدفوع الفعلي بحد أدنى صفر —
    // نظير CustomerReceiptApplicationCalculator في الباك-إند، ويُستهلك عند القراءة فقط
    // (طبقة العرض والتحقق والتقارير) فلا تُنسخ المعادلة في أي ملف آخر.

    /// <summary>حالة المستند كما في <c>InvoiceStatus</c> (RULE-019) — Posted = 2.</summary>
    private const byte PostedStatus = 2;

    /// <summary>
    /// صافي مبالغ تخصيصات سندات القبض المرحّلة (<c>Status = 2</c>) على فاتورة بيع واحدة — السند الملغى/المسودة لا يُحتسب.
    /// R-20-4 (قرار المالك 2026-12-28): يُخصم منه العكس المرحّل المرتبط بالفاتورة ⇒ تخصيص الفاتورة ينقص
    /// ومتبقيها الفعّال يزيد (المعادلة واحدة في هذا البيت — لا نسخة ثانية).
    /// </summary>
    internal static decimal PostedAppliedForInvoice(int salesInvoiceId)
    {
        decimal applied = Receipts
            .Where(r => r.Status == PostedStatus)
            .SelectMany(r => r.Applications ?? new List<CustomerReceiptApplicationDto>())
            .Where(a => a.SalesInvoiceId == salesInvoiceId && a.IsActive)
            .Sum(a => a.AppliedAmount);

        decimal reversed = MockCashDocumentsData.PostedReversedForInvoice(
            CashDocumentKind.CustomerReceiptReversal, salesInvoiceId);

        return Math.Max(0m, MockInvoiceMath.Money(applied - reversed));
    }

    /// <summary>المدفوع الفعلي = <c>PaidAmount</c> المخزَّن (المدفوع عند الإنشاء) + تخصيصات السندات المرحّلة.</summary>
    internal static decimal EffectivePaid(SalesInvoiceDto invoice)
        => MockInvoiceMath.Money(invoice.PaidAmount + PostedAppliedForInvoice(invoice.Id));

    /// <summary>المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر.</summary>
    internal static decimal EffectiveRemaining(SalesInvoiceDto invoice)
        => Math.Max(0m, MockInvoiceMath.Money(invoice.NetTotal - EffectivePaid(invoice)));
}
