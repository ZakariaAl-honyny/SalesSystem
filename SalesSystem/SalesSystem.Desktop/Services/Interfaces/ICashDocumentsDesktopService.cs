using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

/// <summary>
/// التركيبات الخمس للشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c>) — <c>TASK-084</c>:
/// <c>CustomerReceipt</c> = T1 (عميل + قبض) · <c>SupplierPayment</c> = T2 (مورد + صرف) ·
/// <c>CustomerReceiptReversal</c> = T3 (عميل + صرف = عكس سند قبض) · <c>SupplierPaymentReversal</c> = T4 (مورد + قبض = عكس سند صرف) ·
/// <c>Expense</c> = T5 (صندوق + صرف = مصروف — النموذج النهائي 2026-12-28).
/// </summary>
public enum CashDocumentKind
{
    /// <summary>T1 — سند قبض عميل (المسار القائم).</summary>
    CustomerReceipt = 1,

    /// <summary>T2 — سند صرف مورد (المسار القائم — يُرحَّل فور الحفظ).</summary>
    SupplierPayment = 2,

    /// <summary>T3 — عكس سند قبض (صرف لعميل) — جديد في Stage A (محاكاة).</summary>
    CustomerReceiptReversal = 3,

    /// <summary>T4 — عكس سند صرف (قبض من مورد) — جديد في Stage A (محاكاة).</summary>
    SupplierPaymentReversal = 4,

    /// <summary>T5 — مصروف (صندوق + صرف · الصندوق والمبلغ والتاريخ والبيان — النموذج النهائي 2026-12-28 · يُفوَّض لـ<c>IExpenseDesktopService</c>).</summary>
    Expense = 5
}

/// <summary>
/// خيار الطرف الثالث في القائمة الموحّدة (عملاء + موردون) — جديد 2026-12-28 (R-12 · RULE-N264):
/// <see cref="Key"/> مفتاح فريد للربط في <c>ComboBox</c> (<see cref="Id"/> للعميل و<see cref="Id"/> سالباً للمورد)،
/// و<see cref="Display"/> بصيغة «الاسم (الرقم)».
/// </summary>
public sealed record CashThirdPartyOptionDto(int Key, int Id, bool IsSupplier, string Display);

/// <summary>
/// صف المستند الموحّد الذي تعرضه شبكة الشاشة العامة (السندات الأربعة) — يحمل الحقول المشتركة
/// لكل التراكيب: <see cref="Id"/> (عمود «الرقم» — RULE-N254) · <see cref="PartyDisplay"/> بصيغة
/// «الاسم (الرقم)» (RULE-N264) · <see cref="CashBoxDisplay"/> بصيغة «الاسم (الرقم)» · رمز الحالة ونصها.
/// </summary>
public sealed record CashDocumentDto(
    int Id,
    CashDocumentKind Kind,
    string DocumentNo,
    DateTime DocumentDate,
    int PartyId,
    string PartyName,
    string PartyDisplay,
    int? CashBoxId,
    string? CashBoxName,
    string CashBoxDisplay,
    decimal Amount,
    byte PaymentMethod,
    string PaymentMethodName,
    byte Status,
    string StatusName,
    string? Notes,
    int? PurchaseInvoiceId,
    int? OriginalDocumentId,
    string? OriginalDocumentNo,
    IReadOnlyList<CustomerReceiptApplicationDto>? Applications = null,
    int? ThirdPartyId = null,
    string? ThirdPartyDisplay = null,
    // R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»: إشارة المستند العاكس إلى فاتورة
    // السند الأصلي التي يُنقص تخصيصَها عند الترحيل (لا ربط فاتورة جديد — R-04-9 يبقى).
    int? ReversalInvoiceId = null,
    string? ReversalInvoiceNo = null);

/// <summary>
/// طلب حفظ/تعديل مستند نقدي (المسودة) من الشاشة العامة — لكل التراكيب الأربعة.
/// <para>
/// <b><c>LinkedInvoiceId</c> (TASK-086 — T1 عميل + قبض):</b> فاتورة المبيعات المرتبطة في نمط «ربط بفاتورة» —
/// يُطبَّق مبلغ السند كتخصيص على الفاتورة المرتبطة الواحدة عند الحفظ (R-18-4 · §11.9).
/// و<c>PurchaseInvoiceId</c> يبقى لفاتورة الشراء المرتبطة في T2 (مورد + صرف).
/// </para>
/// </summary>
public sealed record CashDocumentSaveRequest(
    CashDocumentKind Kind,
    int? Id,
    int PartyId,
    int CashBoxId,
    decimal Amount,
    byte PaymentMethod,
    DateTime DocumentDate,
    int? DocumentNo = null,
    string? Notes = null,
    int? PurchaseInvoiceId = null,
    int? OriginalDocumentId = null,
    int? ThirdPartyId = null,
    string? ThirdPartyDisplay = null,
    int? LinkedInvoiceId = null,
    // R-20 — العكس المرتبط بالفاتورة (T3/T4 فقط): فاتورة السند الأصلي المخصَّص عليها (تُختار إلزامياً إن وُجد تخصيص).
    int? ReversalInvoiceId = null);

/// <summary>
/// المستند الأصلي القابل للعكس (R-04-11) — يحمل المبلغ الأصلي والمُعكَس سابقاً والمتبقي القابل للعكس وعدد العكوس.
/// </summary>
public sealed record CashReversalSourceDto(
    int OriginalId,
    string DocumentNo,
    DateTime DocumentDate,
    int PartyId,
    string PartyName,
    decimal OriginalAmount,
    decimal ReversedAmount,
    decimal ReversibleRemaining,
    int ReversalCount);

/// <summary>
/// فاتورة السند الأصلي المخصَّص عليها — «العكس المرتبط بالفاتورة» (R-20 · قرار المالك 2026-12-28):
/// <see cref="Allocated"/> = المخصّص الفعّال على الفاتورة من السند الأصلي بعد خصم العكوس المرحّلة ·
/// <see cref="Reversed"/> = المُعكَس المرحّل على الفاتورة · <see cref="Reversible"/> = القابل للعكس
/// (المخصّص الأصلي − كل العكوس غير الملغاة، مع استثناء مسودة العكس الجاري تعديلها — لا يتجاوز).
/// <see cref="InvoiceNo"/> = رقم الفاتورة الظاهر (<c>InvoiceNo</c> — Q-2، لا <c>Id</c>).
/// </summary>
public sealed record CashReversalInvoiceDto(
    int InvoiceId,
    string InvoiceNo,
    DateTime InvoiceDate,
    decimal Allocated,
    decimal Reversed,
    decimal Reversible);

/// <summary>
/// عقد الشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-084</c> · Stage A محاكاة فقط):
/// قراءة المستندات حسب النوع والشهر · جلب مستند · حفظ/تعديل مسودة · ترحيل · إلغاء (للمسودة) ·
/// تخصيص (لقبض قائم) · قائمة المستندات الأصلية القابلة للعكس وحفظ/ترحيل العكس.
/// <para>
/// المسار القائم (T1/T2) يفوّض للعقدين القائمين <see cref="ICustomerReceiptDesktopService"/> و
/// <see cref="ISupplierPaymentDesktopService"/>، والعكس (T3/T4) يُدار في المحاكاة بنفس نصوص الرفض (RULE-N167).
/// </para>
/// </summary>
public interface ICashDocumentsDesktopService
{
    /// <summary>كل مستندات التركيبة المطلوبة (مع تصفية اختيارية بالطرف) — كل الحالات (مسودة/مرحّل/ملغي).</summary>
    Task<Result<IReadOnlyList<CashDocumentDto>>> GetAllAsync(CashDocumentKind kind, int? partyId = null, CancellationToken ct = default);

    /// <summary>المستند بالمعرّف من التركيبة المطلوبة.</summary>
    Task<Result<CashDocumentDto>> GetByIdAsync(CashDocumentKind kind, int id, CancellationToken ct = default);

    /// <summary>الرقم التالي المقترح لحقل «رقم السند» في وضع الإضافة (بلا استهلاك) — ترقيم مستقل لكل نوع.</summary>
    Task<Result<int>> GetNextNumberAsync(CashDocumentKind kind, CancellationToken ct = default);

    /// <summary>حفظ مستند جديد (T1: مسودة · T2: يُرحَّل فوراً · T3/T4: مسودة عكس).</summary>
    Task<Result<CashDocumentDto>> CreateAsync(CashDocumentSaveRequest request, CancellationToken ct = default);

    /// <summary>تعديل مسودة محفوظة (T1 · T3/T4 — T2 لا يُعدَّل).</summary>
    Task<Result<CashDocumentDto>> UpdateAsync(CashDocumentSaveRequest request, CancellationToken ct = default);

    /// <summary>ترحيل المسودة (T1 · T3/T4 — T2 يُرحَّل عند الإنشاء).</summary>
    Task<Result> PostAsync(CashDocumentKind kind, int id, CancellationToken ct = default);

    /// <summary>إلغاء المستند <b>المسودة فقط</b> (RULE-N263: المُرحَّل لا يُلغى — يُعكس بمستند عكس).</summary>
    Task<Result> CancelAsync(CashDocumentKind kind, int id, CancellationToken ct = default);

    /// <summary>تخصيص جزء من مبلغ سند قبض (مسودة) لفاتورة مبيعات مُرحَّلة — T1.</summary>
    Task<Result<CashDocumentDto>> AddAllocationAsync(int receiptId, int salesInvoiceId, decimal appliedAmount, CancellationToken ct = default);

    /// <summary>
    /// خيارات «الطرف الثالث» الموحّدة (عملاء + موردون النشطون) بصيغة «الاسم (الرقم)» — جديد 2026-12-28 (R-12 · RULE-N264).
    /// </summary>
    Task<Result<IReadOnlyList<CashThirdPartyOptionDto>>> GetThirdPartyOptionsAsync(CancellationToken ct = default);

    /// <summary>قائمة المستندات الأصلية القابلة للعكس (للعكس T3/T4): سندات الطرف المُرحَّلة ولها متبقٍّ قابل للعكس &gt; 0.</summary>
    Task<Result<IReadOnlyList<CashReversalSourceDto>>> GetReversalSourcesAsync(
        CashDocumentKind reversalKind, int partyId, CancellationToken ct = default);

    /// <summary>
    /// تفاصيل المستند الأصلي (للعكس) — يُستهلك لعرض الأصل المختار في المحرر أو عند تحميل مسودة عكس.
    /// <paramref name="excludeReversalId"/> يستثني مسودة العكس نفسها من المُعكَس سابقاً (المتبقي القابل للعكس لها).
    /// </summary>
    Task<Result<CashReversalSourceDto>> GetReversalSourceAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default);

    /// <summary>
    /// فواتير السند الأصلي المخصَّص عليها (R-20 — قرار المالك 2026-12-28): تُعرض فقط التي قابلها للعكس &gt; 0
    /// (التخصيص المستنفد لا يظهر ويُعامل كأنه بلا تخصيص — عكس على السند وحده).
    /// <paramref name="excludeReversalId"/> يستثني مسودة العكس الجاري تعديلها من المحجوز.
    /// </summary>
    Task<Result<IReadOnlyList<CashReversalInvoiceDto>>> GetReversalInvoicesAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default);
}
