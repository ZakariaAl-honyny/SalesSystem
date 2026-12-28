namespace SalesSystem.DTO.Responses;

/// <summary>
/// نوع المستند الذي أنتج حركة النقد — يحدد شاشة فتح المستند بلا مقارنة نص عربي (RULE-N60).
/// </summary>
public enum CashMovementDocumentKind : byte
{
    SalesInvoice = 1,
    CustomerReceipt = 2,
    SupplierPayment = 3,
    Expense = 4,
    PurchaseInvoice = 5,
    SalesReturn = 6,
    PurchaseReturn = 7,
    // TASK-088 (Stage A) — سندات العكس المرحّلة (T3/T4): عكس سند قبض عميل = خارج · عكس سند صرف مورد = داخل.
    CustomerReceiptReversal = 8,
    SupplierPaymentReversal = 9
}

/// <summary>
/// حركة نقد واحدة من المصدر الموحّد (G8-N2) — نفس حركات <c>CashMovementCalculator</c> حرفياً:
/// التاريخ · المجموعة/النوع · مرجع المستند (النوع + المعرّف من قاعدة البيانات + الرقم) · وارد/صادر · البيان · الحالة.
/// </summary>
public record CashBoxMovementDto(
    int DocumentId,
    CashMovementDocumentKind DocumentKind,
    int DocumentNo,
    string Group,
    DateTime Date,
    decimal CashIn,
    decimal CashOut,
    string? Notes,
    byte Status);
