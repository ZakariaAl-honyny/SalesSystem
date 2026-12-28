using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// A single line in a sales return — links back to the original invoice line.
/// Schema 6.4: SalesReturnLines. Columns: SalesReturnId FK, SalesInvoiceLineId FK (NOT null),
/// Quantity decimal(18,3), Amount decimal(18,2).
/// </summary>
public class SalesReturnLine : Entity
{
    public int SalesReturnId { get; private set; }
    public int SalesInvoiceLineId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal Amount { get; private set; }

    // Navigation properties
    public virtual SalesReturn? SalesReturn { get; private set; }
    public virtual SalesInvoiceLine? SalesInvoiceLine { get; private set; }

    private SalesReturnLine() { } // EF Core

    public static SalesReturnLine Create(int salesInvoiceLineId, decimal quantity, decimal amount)
    {
        if (salesInvoiceLineId <= 0)
            throw new DomainException("رقم بند الفاتورة الأصلي مطلوب.");
        if (quantity <= 0)
            throw new DomainException("الكمية يجب أن تكون أكبر من الصفر.");
        if (amount < 0)
            throw new DomainException("المبلغ لا يمكن أن يكون سالباً.");

        return new SalesReturnLine
        {
            SalesInvoiceLineId = salesInvoiceLineId,
            Quantity = quantity,
            Amount = amount
        };
    }
}

/// <summary>
/// Represents a sales return (return of goods from a customer).
/// Schema 6.3: SalesReturns. Status: Draft=1, Posted=2, Cancelled=3.
/// </summary>
public class SalesReturn : DocumentEntity
{
    public int ReturnNo { get; private set; }
    public DateTime ReturnDate { get; private set; }
    public int SalesInvoiceId { get; private set; }
    public int CustomerId { get; private set; }
    public short WarehouseId { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal ReturnedDiscountAmount { get; private set; }
    public decimal ReturnedChargeAmount { get; private set; }
    public decimal RefundAmount { get; private set; }
    public string? ReturnReason { get; private set; }
    public string? Notes { get; private set; }
    public InvoiceStatus Status { get; private set; }

    // Navigation properties
    public virtual SalesInvoice? SalesInvoice { get; private set; }
    public virtual Customer? Customer { get; private set; }
    public virtual Warehouse? Warehouse { get; private set; }
    private readonly List<SalesReturnLine> _lines = new();
    public IReadOnlyCollection<SalesReturnLine> Lines => _lines.AsReadOnly();

    private SalesReturn() { } // EF Core

    public static SalesReturn Create(
        int returnNo,
        int salesInvoiceId,
        int customerId,
        short warehouseId,
        DateTime? returnDate = null,
        string? notes = null,
        string? returnReason = null,
        string? createdByUserName = null)
    {
        if (returnNo <= 0)
            throw new DomainException("رقم الإرجاع مطلوب.");
        if (salesInvoiceId <= 0)
            throw new DomainException("فاتورة المبيعات الأصلية مطلوبة.");
        if (customerId <= 0)
            throw new DomainException("العميل مطلوب.");
        if (warehouseId <= 0)
            throw new DomainException("المستودع مطلوب.");

        var sr = new SalesReturn
        {
            ReturnNo = returnNo,
            SalesInvoiceId = salesInvoiceId,
            CustomerId = customerId,
            WarehouseId = warehouseId,
            // G6-F1: تاريخ المستند افتراضياً اليوم المحلي (DateTime.Today) لا وقت UTC
            ReturnDate = returnDate ?? DateTime.Today,
            ReturnReason = returnReason?.Trim(),
            Notes = notes,
            Status = InvoiceStatus.Draft
        };
        if (!string.IsNullOrWhiteSpace(createdByUserName)) sr.SetCreatedBy(createdByUserName.Trim());
        return sr;
    }

    public void AddLine(SalesReturnLine line)
    {
        if (line == null)
            throw new DomainException("صنف الإرجاع مطلوب.");
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن إضافة أصناف لمرتجع غير مسودة.");
        _lines.Add(line);
        RecalculateTotals();
        UpdateTimestamp();
    }

    public void RecalculateTotals()
    {
        TotalAmount = Math.Round(_lines.Sum(l => l.Amount), 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Sets proportional amounts for discount and charges based on the original invoice.
    /// Called by the service layer BEFORE Post() — the service computes the ratio
    /// from the original invoice's SubTotal, DiscountAmount, OtherCharges.
    /// </summary>
    public void SetProportionalAmounts(decimal discountPortion, decimal chargesPortion)
    {
        if (discountPortion < 0)
            throw new DomainException("الخصم المتناسب للمرتجع لا يمكن أن يكون سالباً.");
        if (chargesPortion < 0)
            throw new DomainException("الرسوم المتناسبة للمرتجع لا يمكن أن تكون سالبة.");
        ReturnedDiscountAmount = Math.Round(discountPortion, 2, MidpointRounding.AwayFromZero);
        ReturnedChargeAmount = Math.Round(chargesPortion, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Sets the refund amount (total to return to the customer).
    /// </summary>
    public void SetRefundAmount(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("مبلغ الاسترداد لا يمكن أن يكون سالباً.");
        RefundAmount = amount;
        UpdateTimestamp();
    }

    /// <summary>
    /// Sets the return reason.
    /// </summary>
    public void SetReturnReason(string? reason)
    {
        ReturnReason = reason?.Trim();
        UpdateTimestamp();
    }

    public void Post()
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("فقط مرتجعات المبيعات المسودة يمكن ترحيلها.");
        if (!_lines.Any())
            throw new DomainException("لا يمكن ترحيل مرتجع بدون أصناف.");
        PostedAt = DateTime.UtcNow;
        Status = InvoiceStatus.Posted;
        UpdateTimestamp();
    }

    public void Cancel()
    {
        if (Status == InvoiceStatus.Cancelled)
            throw new DomainException("مرتجع المبيعات ملغي بالفعل.");
        CancelledAt = DateTime.UtcNow;
        Status = InvoiceStatus.Cancelled;
        UpdateTimestamp();
    }
}
