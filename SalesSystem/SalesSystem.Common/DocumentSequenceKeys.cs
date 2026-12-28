namespace SalesSystem.Common;

/// <summary>
/// Unified DocumentSequence keys (D-08) — one key per document type.
/// All document numbers are plain integers (1, 2, 3...) with no prefixes/years.
/// </summary>
public static class DocumentSequenceKeys
{
    public const string SalesInvoice = "SalesInvoice";
    public const string PurchaseInvoice = "PurchaseInvoice";
    public const string SalesReturn = "SalesReturn";
    public const string PurchaseReturn = "PurchaseReturn";
    public const string CustomerReceipt = "CustomerReceipt";
    public const string SupplierPayment = "SupplierPayment";
    public const string Expense = "Expense";
    public const string InventoryAdjustment = "InventoryAdjustment";
    public const string InventoryTransaction = "InventoryTransaction";

    /// <summary>
    /// سند العكس النقدي (TASK-084) — مفتاح واحد مشترك للاتجاهين (عكس قبض عميل · عكس صرف مورد)
    /// لأن <c>CashReversal.DocumentNo</c> فريد عالمياً على الجدول (IX_CashReversals_DocumentNo).
    /// </summary>
    public const string CashReversal = "CashReversal";

    /// <summary>Every sequence key, used by the seeder/sync (D-08).</summary>
    public static readonly string[] All =
    {
        SalesInvoice, PurchaseInvoice, SalesReturn, PurchaseReturn,
        CustomerReceipt, SupplierPayment, Expense, InventoryAdjustment,
        InventoryTransaction, CashReversal
    };
}
