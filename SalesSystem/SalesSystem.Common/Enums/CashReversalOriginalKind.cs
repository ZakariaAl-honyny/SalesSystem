namespace SalesSystem.Common.Enums;

/// <summary>
/// نوع المستند الأصلي الذي يعكسه سند العكس (TASK-084 — قرار المالك 2026-12-28).
/// مُشتق من <see cref="CashReversalDirection"/> — المصدر الوحيد للاتجاه هو <c>CashReversal.Direction</c>
/// ولا يُخزَّن عمود مستقل له في القاعدة (منعاً لتضارب الحقيقة).
/// </summary>
public enum CashReversalOriginalKind : byte
{
    /// <summary>سند قبض عميل.</summary>
    CustomerReceipt = 1,

    /// <summary>سند صرف مورد.</summary>
    SupplierPayment = 2
}
