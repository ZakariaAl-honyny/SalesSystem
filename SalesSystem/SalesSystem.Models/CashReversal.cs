using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// سند العكس النقدي باتجاهين (TASK-084 — قرار المالك 2026-12-28):
/// <c>CustomerReceiptReversal</c> = عكس سند قبض عميل (صرف للعميل) ·
/// <c>SupplierPaymentReversal</c> = عكس سند صرف مورد (قبض من المورد).
/// الحالة: Draft → Posted (والملغى للمسودة فقط — RULE-N263: المُرحَّل يُعكس لا يُلغى).
/// </summary>
public class CashReversal : DocumentEntity
{
    /// <summary>رقم سند العكس — فريد (فهرس Unique).</summary>
    public int DocumentNo { get; private set; }

    /// <summary>اتجاه العكس (المصدر الوحيد لنوع المستند الأصلي).</summary>
    public CashReversalDirection Direction { get; private set; }

    /// <summary>معرّف المستند الأصلي (سند قبض أو سند صرف بحسب <see cref="Direction"/>).</summary>
    public int OriginalDocumentId { get; private set; }

    /// <summary>العميل أو المورّد صاحب السند الأصلي.</summary>
    public int PartyId { get; private set; }

    /// <summary>الفاتورة المرتبطة بتخصيص السند الأصلي (اختياري — «العكس المرتبط بالفاتورة»).</summary>
    public int? OriginalInvoiceId { get; private set; }

    public decimal Amount { get; private set; }

    public int CashBoxId { get; private set; }

    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>تاريخ سند العكس.</summary>
    public DateOnly ReversalDate { get; private set; }

    /// <summary>البيان التلقائي القابل للتعديل.</summary>
    public string? Notes { get; private set; }

    /// <summary>الطرف الثالث الاختياري (TASK-084 · R-12).</summary>
    public int? ThirdPartyId { get; private set; }

    /// <summary>نوع الطرف الثالث الاختياري (عميل/مورّد) — اختياري.</summary>
    public byte? ThirdPartyKind { get; private set; }

    public InvoiceStatus Status { get; private set; }

    /// <summary>
    /// نوع المستند الأصلي — مُشتق من <see cref="Direction"/> (مصدر الحقيقة الوحيد) ولا يُخزَّن في القاعدة.
    /// </summary>
    public CashReversalOriginalKind OriginalDocumentKind
        => Direction == CashReversalDirection.CustomerReceiptReversal
            ? CashReversalOriginalKind.CustomerReceipt
            : CashReversalOriginalKind.SupplierPayment;

    // Navigation properties
    public virtual CashBox? CashBox { get; private set; }

    private CashReversal() { } // EF Core

    public static CashReversal Create(
        int documentNo,
        CashReversalDirection direction,
        int originalDocumentId,
        int partyId,
        decimal amount,
        int cashBoxId,
        PaymentMethod paymentMethod = PaymentMethod.Cash,
        DateOnly? reversalDate = null,
        int? originalInvoiceId = null,
        string? notes = null,
        int? thirdPartyId = null,
        byte? thirdPartyKind = null,
        string? createdByUserName = null)
    {
        if (documentNo <= 0)
            throw new DomainException("رقم سند العكس مطلوب.");
        if (direction != CashReversalDirection.CustomerReceiptReversal &&
            direction != CashReversalDirection.SupplierPaymentReversal)
            throw new DomainException("اتجاه سند العكس غير صالح.");
        if (originalDocumentId <= 0)
            throw new DomainException("السند الأصلي مطلوب.");
        if (partyId <= 0)
            throw new DomainException("الطرف مطلوب.");
        if (amount <= 0)
            throw new DomainException("المبلغ يجب أن يكون أكبر من الصفر.");
        if (cashBoxId <= 0)
            throw new DomainException("الصندوق مطلوب.");
        if (originalInvoiceId.HasValue && originalInvoiceId.Value <= 0)
            throw new DomainException("الفاتورة المرتبطة غير صالحة.");
        if (thirdPartyId.HasValue && thirdPartyId.Value <= 0)
            throw new DomainException("الطرف الثالث غير صالح.");

        var reversal = new CashReversal
        {
            DocumentNo = documentNo,
            Direction = direction,
            OriginalDocumentId = originalDocumentId,
            PartyId = partyId,
            OriginalInvoiceId = originalInvoiceId,
            Amount = amount,
            CashBoxId = cashBoxId,
            PaymentMethod = paymentMethod,
            ReversalDate = reversalDate ?? DateOnly.FromDateTime(DateTime.Today),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            ThirdPartyId = thirdPartyId,
            ThirdPartyKind = thirdPartyKind,
            Status = InvoiceStatus.Draft
        };
        if (!string.IsNullOrWhiteSpace(createdByUserName)) reversal.SetCreatedBy(createdByUserName.Trim());
        return reversal;
    }

    /// <summary>تعديل حقول المسودة فقط.</summary>
    public void Update(
        decimal amount,
        PaymentMethod paymentMethod,
        DateOnly? reversalDate,
        string? notes,
        int? originalInvoiceId = null,
        int? thirdPartyId = null,
        byte? thirdPartyKind = null)
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن تعديل سند عكس مرحل أو ملغي.");
        if (amount <= 0)
            throw new DomainException("المبلغ يجب أن يكون أكبر من الصفر.");
        if (originalInvoiceId.HasValue && originalInvoiceId.Value <= 0)
            throw new DomainException("الفاتورة المرتبطة غير صالحة.");
        if (thirdPartyId.HasValue && thirdPartyId.Value <= 0)
            throw new DomainException("الطرف الثالث غير صالح.");

        Amount = amount;
        PaymentMethod = paymentMethod;
        if (reversalDate.HasValue) ReversalDate = reversalDate.Value;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        OriginalInvoiceId = originalInvoiceId;
        ThirdPartyId = thirdPartyId;
        ThirdPartyKind = thirdPartyKind;
        UpdateTimestamp();
    }

    /// <summary>ترحيل سند العكس — من المسودة فقط.</summary>
    public void Post()
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("فقط سندات العكس المسودة يمكن ترحيلها.");
        PostedAt = DateTime.UtcNow;
        Status = InvoiceStatus.Posted;
        UpdateTimestamp();
    }

    /// <summary>
    /// إلغاء سند العكس — من المسودة فقط (RULE-N263: المُرحَّل يُعكس لا يُلغى).
    /// </summary>
    public void Cancel()
    {
        if (Status == InvoiceStatus.Cancelled)
            throw new DomainException("سند العكس ملغي بالفعل.");
        if (Status == InvoiceStatus.Posted)
            throw new DomainException("لا يمكن إلغاء سند عكس مُرحَّل — المُرحَّل يُعكس لا يُلغى.");
        CancelledAt = DateTime.UtcNow;
        Status = InvoiceStatus.Cancelled;
        UpdateTimestamp();
    }
}
