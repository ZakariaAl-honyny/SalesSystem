using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// Represents a receipt collected from a customer against one or more sales invoices.
/// Schema 6.5: CustomerReceipts. Columns: ReceiptNo (int unique), ReceiptDate, CustomerId FK,
/// CashBoxId FK, Amount, Notes, Status (tinyint), audit fields.
/// </summary>
public class CustomerReceipt : DocumentEntity
{
    public int ReceiptNo { get; private set; }
    public DateTime ReceiptDate { get; private set; }
    public int CustomerId { get; private set; }
    public int CashBoxId { get; private set; }

    public decimal Amount { get; private set; }

    /// <summary>
    /// Payment method: Cash, Cheque, BankTransfer, or CreditCard.
    /// </summary>
    public PaymentMethod PaymentMethod { get; private set; }

    public string? Notes { get; private set; }

    /// <summary>الطرف الثالث الاختياري (TASK-084 · R-12).</summary>
    public int? ThirdPartyId { get; private set; }

    /// <summary>نوع الطرف الثالث الاختياري (عميل/مورّد) — اختياري.</summary>
    public byte? ThirdPartyKind { get; private set; }

    public InvoiceStatus Status { get; private set; }

    // Navigation properties
    public virtual Customer? Customer { get; private set; }
    public virtual CashBox? CashBox { get; private set; }
    private readonly List<CustomerReceiptApplication> _applications = new();
    public IReadOnlyCollection<CustomerReceiptApplication> Applications => _applications.AsReadOnly();

    private CustomerReceipt() { } // EF Core

    public static CustomerReceipt Create(
        int receiptNo,
        DateTime receiptDate,
        int customerId,
        int cashBoxId,
        decimal amount,
        PaymentMethod paymentMethod = PaymentMethod.Cash,
        string? notes = null,
        string? createdByUserName = null,
        int? thirdPartyId = null,
        byte? thirdPartyKind = null)
    {
        if (receiptNo <= 0)
            throw new DomainException("رقم السند يجب أن يكون أكبر من الصفر.");
        if (customerId <= 0)
            throw new DomainException("العميل مطلوب.");
        if (cashBoxId <= 0)
            throw new DomainException("الصندوق مطلوب.");
        if (amount <= 0)
            throw new DomainException("المبلغ يجب أن يكون أكبر من الصفر.");
        if (thirdPartyId.HasValue && thirdPartyId.Value <= 0)
            throw new DomainException("الطرف الثالث غير صالح.");

        var receipt = new CustomerReceipt
        {
            ReceiptNo = receiptNo,
            ReceiptDate = receiptDate.Date,
            CustomerId = customerId,
            CashBoxId = cashBoxId,
            Amount = amount,
            PaymentMethod = paymentMethod,
            Notes = notes,
            ThirdPartyId = thirdPartyId,
            ThirdPartyKind = thirdPartyKind,
            Status = InvoiceStatus.Draft
        };
        if (!string.IsNullOrWhiteSpace(createdByUserName)) receipt.SetCreatedBy(createdByUserName.Trim());
        return receipt;
    }

    /// <summary>
    /// Sets the payment method. Only allowed while the receipt is in Draft status.
    /// </summary>
    public void SetPaymentMethod(PaymentMethod method)
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن تغيير طريقة الدفع لسند غير مسود.");
        PaymentMethod = method;
        UpdateTimestamp();
    }

    /// <summary>
    /// Posts the receipt — confirms the collection. Only drafts can be posted.
    /// </summary>
    public void Post()
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("فقط السندات المسودة يمكن ترحيلها.");
        PostedAt = DateTime.UtcNow;
        Status = InvoiceStatus.Posted;
        UpdateTimestamp();
    }

    /// <summary>
    /// Cancels the receipt. Only draft receipts can be cancelled — a posted receipt cannot be
    /// cancelled and is reversed with an offsetting document instead (RULE-N263). That guard is
    /// enforced in the service layer (CustomerReceiptService.CancelAsync).
    /// </summary>
    public void Cancel()
    {
        if (Status == InvoiceStatus.Cancelled)
            throw new DomainException("السند ملغي بالفعل.");
        CancelledAt = DateTime.UtcNow;
        Status = InvoiceStatus.Cancelled;
        UpdateTimestamp();
    }

    /// <summary>
    /// Updates the receipt fields. Only allowed while the receipt is in Draft status.
    /// </summary>
    public void Update(
        int cashBoxId,
        decimal amount,
        string? notes,
        PaymentMethod paymentMethod = PaymentMethod.Cash,
        int? thirdPartyId = null,
        byte? thirdPartyKind = null)
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("فقط السندات المسودة يمكن تعديلها.");
        if (cashBoxId <= 0)
            throw new DomainException("الصندوق مطلوب.");
        if (amount <= 0)
            throw new DomainException("المبلغ يجب أن يكون أكبر من الصفر.");
        if (thirdPartyId.HasValue && thirdPartyId.Value <= 0)
            throw new DomainException("الطرف الثالث غير صالح.");
        if (_applications.Sum(a => a.AppliedAmount) > amount)
            throw new DomainException("إجمالي التخصيص أكبر من مبلغ السند");

        CashBoxId = cashBoxId;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        ThirdPartyId = thirdPartyId;
        ThirdPartyKind = thirdPartyKind;
        UpdateTimestamp();
    }

    /// <summary>
    /// Adds an application of this receipt amount to a specific sales invoice.
    /// Only allowed while the receipt is in Draft status.
    /// </summary>
    public void AddApplication(CustomerReceiptApplication application)
    {
        if (application == null)
            throw new DomainException("التخصيص مطلوب.");
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن إضافة تخصيصات لسند غير مسود.");
        _applications.Add(application);
        UpdateTimestamp();
    }
}
