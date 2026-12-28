using SalesSystem.Desktop.Services.Interfaces;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بذور المستندات العاكسة (T3/T4 — جديدة في Stage A · <c>TASK-084</c>):
/// المستندان القائمان (سندات القبض في <see cref="MockCustomerReceiptsData"/> وسندات الصرف في
/// <see cref="MockSupplierPaymentsData"/>) يبقيان مصدر الحقيقة للأصل — وهنا تُخزَّن المستندات
/// العاكسة وحدها في الذاكرة (كيان/عقد مستقل لكل اتجاه — A-1).
/// <para>
/// التواريخ نسبية داخل الشهر الحالي دائماً (نفس <see cref="MockCustomerReceiptsData"/>)
/// حتى تظهر البذور في التصفية الافتراضية «هذا الشهر».
/// </para>
/// <para>
/// <b>T5 — المصروف (توسعة 2026-12-27):</b> بذوره في <see cref="MockExpensesData"/> (مصدر الحقيقة القائم)
/// ولا تُخزَّن هنا — هذا المخزن للمستندات العاكسة (T3/T4) وحدها.
/// </para>
/// </summary>
internal static class MockCashDocumentsData
{
    /// <summary>ربط طرف ثالث محفوظ على مستند — جديد 2026-12-28 (R-12 · Stage A: ذاكرة فقط).</summary>
    public sealed record ThirdPartyLink(int Id, string Display);

    /// <summary>
    /// روابط «الطرف الثالث» للمستندات المفوَّضة لخدماتها القائمة (سند القبض · سند الصرف · المصروف) —
    /// مفاتيحها (نوع المستند، معرّف المستند) لأن عقود تلك الخدمات لا تحمل الحقل الجديد بعد
    /// (Stage B: عمود جديد بترحيل المالك — RULE-N216). المستندات العاكسة تحمل الحقل في صفّها.
    /// </summary>
    public static Dictionary<(CashDocumentKind Kind, int Id), ThirdPartyLink> ThirdPartyLinks { get; } = new();

    /// <summary>تاريخ نسبي داخل الشهر الحالي: اليوم ناقص <paramref name="daysAgo"/> يوماً بحدّ أدنى أول الشهر.</summary>
    private static DateTime WithinThisMonth(int daysAgo)
        => DateTime.Today.AddDays(-Math.Min(daysAgo, DateTime.Today.Day - 1));

    // حالة المستند كما في InvoiceStatus (RULE-019) — Posted = 2.
    private const byte PostedStatus = 2;

    /// <summary>
    /// R-20-4 (قرار المالك 2026-12-28 — «العكس المرتبط بالفاتورة»): مجموع العكوس <b>المرحّلة</b>
    /// المرتبطة بفاتورة واحدة — يُخصم من المدفوع الفعّال للفاتورة (فيزيد متبقيها الفعّال).
    /// المسودة/الملغاة لا تُخصم (المسودة حجزٌ فقط — انظر حساب «القابل للعكس» في الخدمة).
    /// </summary>
    internal static decimal PostedReversedForInvoice(CashDocumentKind reversalKind, int invoiceId)
        => MockInvoiceMath.Money(Reversals
            .Where(x => x.Kind == reversalKind
                && x.ReversalInvoiceId == invoiceId
                && x.Status == PostedStatus)
            .Sum(x => x.Amount));

    /// <summary>كل المستندات العاكسة (T3 + T4) — مصادر الترقيم والتجميع والتحقق.</summary>
    public static List<CashDocumentDto> Reversals { get; } = new()
    {
        // ─── T3 — عكس سند قبض (عميل + صرف) — مُرحَّل: عكس جزئي لسند القبض 1001 (العميل 2) ───
        new CashDocumentDto(
            Id: 1,
            Kind: CashDocumentKind.CustomerReceiptReversal,
            DocumentNo: "3001",
            DocumentDate: WithinThisMonth(1),
            PartyId: 2,
            PartyName: "أحمد محمد علي",
            PartyDisplay: "أحمد محمد علي (2)",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            CashBoxDisplay: "الصندوق الرئيسي (1)",
            Amount: 5000m,
            PaymentMethod: 1,
            PaymentMethodName: "نقدي",
            Status: 2,
            StatusName: "مرحل",
            Notes: "عكس جزئي لسند القبض رقم 1001",
            PurchaseInvoiceId: null,
            OriginalDocumentId: 1,
            OriginalDocumentNo: "1001",
            Applications: null,
            ThirdPartyId: 5,
            ThirdPartyDisplay: "محمد عبدالرحمن السالمي (5)"),

        // ─── T3 — عكس سند قبض (عميل + صرف) — مسودة: عكس جزئي لسند القبض 1002 (العميل 3) ───
        new CashDocumentDto(
            Id: 2,
            Kind: CashDocumentKind.CustomerReceiptReversal,
            DocumentNo: "3002",
            DocumentDate: DateTime.Today,
            PartyId: 3,
            PartyName: "شركة النور للتجارة",
            PartyDisplay: "شركة النور للتجارة (3)",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            CashBoxDisplay: "الصندوق الرئيسي (1)",
            Amount: 25000m,
            PaymentMethod: 3,
            PaymentMethodName: "تحويل بنكي",
            Status: 1,
            StatusName: "مسودة",
            Notes: "عكس جزئي لسند القبض رقم 1002",
            PurchaseInvoiceId: null,
            OriginalDocumentId: 2,
            OriginalDocumentNo: "1002",
            Applications: null),

        // ─── T4 — عكس سند صرف (مورد + قبض) — مُرحَّل: عكس جزئي لسند الصرف 2001 (المورد 2) ───
        // Minor #11 — المعرّف فريد على كل العكوس (الاتجاهين): T3 يستهلك 1 و2 ⇒ T4 يأخذ 3
        new CashDocumentDto(
            Id: 3,
            Kind: CashDocumentKind.SupplierPaymentReversal,
            DocumentNo: "4001",
            DocumentDate: WithinThisMonth(1),
            PartyId: 2,
            PartyName: "مجموعة هائل سعيد أنعم وشركاه",
            PartyDisplay: "مجموعة هائل سعيد أنعم وشركاه (2)",
            CashBoxId: 1,
            CashBoxName: "الصندوق الرئيسي",
            CashBoxDisplay: "الصندوق الرئيسي (1)",
            Amount: 5000m,
            PaymentMethod: 1,
            PaymentMethodName: "نقدي",
            Status: 2,
            StatusName: "مرحل",
            Notes: "عكس جزئي لسند الصرف رقم 2001",
            PurchaseInvoiceId: null,
            OriginalDocumentId: 1,
            OriginalDocumentNo: "2001",
            Applications: null)
    };
}
