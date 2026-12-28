namespace SalesSystem.DTO;

/// <summary>
/// سند العكس النقدي (TASK-084 — قرار المالك 2026-12-28):
/// <c>Direction</c> = 1 عكس سند قبض عميل (صرف للعميل) · 2 عكس سند صرف مورد (قبض من المورد).
/// <c>OriginalInvoiceId</c> = «العكس المرتبط بالفاتورة» (R-20): الفاتورة التي يُنقص تخصيصُها بالمبلغ المعكوس.
/// </summary>
public record CashReversalDto(
    int Id,
    int DocumentNo,
    byte Direction,
    int OriginalDocumentId,
    string? OriginalDocumentNo,
    int PartyId,
    string? PartyName,
    int? OriginalInvoiceId,
    string? InvoiceNo,
    decimal Amount,
    int CashBoxId,
    string? CashBoxName,
    byte PaymentMethod,
    DateOnly ReversalDate,
    string? Notes,
    byte Status,
    int? ThirdPartyId = null,
    byte? ThirdPartyKind = null,
    string? ThirdPartyDisplay = null,
    DateTime CreatedAt = default,
    DateTime? PostedAt = null,
    string? PaymentMethodName = null,
    string? StatusName = null);
