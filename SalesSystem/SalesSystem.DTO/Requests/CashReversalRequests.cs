namespace SalesSystem.DTO.Requests;

/// <summary>
/// طلب إنشاء سند عكس نقدي (TASK-084 — R-04/R-20).
/// <c>Direction</c>: 1 = عكس سند قبض عميل · 2 = عكس سند صرف مورد.
/// <c>OriginalInvoiceId</c> إلزامي عندما يكون للسند الأصلي تخصيص قابل للعكس على فاتورة (R-20).
/// <c>DocumentNo</c> اختياري: إن أُرسل يُستخدم إن كان غير مكرر (وإلا يُرفض «رقم سند العكس مستخدم بالفعل»)،
/// وإن كان <c>null</c> يُسند من التسلسل — كسلوك سندات القبض/الصرف.
/// </summary>
public record CreateCashReversalRequest(
    byte Direction,
    int OriginalDocumentId,
    int PartyId,
    decimal Amount,
    int CashBoxId,
    byte PaymentMethod = 1,
    DateOnly? ReversalDate = null,
    int? OriginalInvoiceId = null,
    string? Notes = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null,
    int? DocumentNo = null);

/// <summary>طلب تعديل مسودة سند عكس نقدي (TASK-084).</summary>
public record UpdateCashReversalRequest(
    byte Direction,
    int OriginalDocumentId,
    int PartyId,
    decimal Amount,
    int CashBoxId,
    byte PaymentMethod = 1,
    DateOnly? ReversalDate = null,
    int? OriginalInvoiceId = null,
    string? Notes = null,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null);
