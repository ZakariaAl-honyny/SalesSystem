namespace SalesSystem.Common.Enums;

/// <summary>
/// اتجاه سند العكس النقدي (TASK-084 — قرار المالك 2026-12-28):
/// <c>CustomerReceiptReversal</c> = عكس سند قبض عميل (صرف للعميل) ·
/// <c>SupplierPaymentReversal</c> = عكس سند صرف مورد (قبض من المورد).
/// </summary>
public enum CashReversalDirection : byte
{
    /// <summary>عكس سند قبض عميل = صرف للعميل.</summary>
    CustomerReceiptReversal = 1,

    /// <summary>عكس سند صرف مورد = قبض من المورد.</summary>
    SupplierPaymentReversal = 2
}
