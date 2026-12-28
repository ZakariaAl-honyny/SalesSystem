using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Models;

public class SalesInvoice : DocumentEntity
{
    public int CustomerId { get; private set; }
    public short WarehouseId { get; private set; }
    public int? CashBoxId { get; private set; }
    public DateTime InvoiceDate { get; private set; }
    public PaymentType PaymentType { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public DiscountType DiscountType { get; private set; }
    public decimal? DiscountRate { get; private set; }
    /// <summary>
    /// مصاريف إضافية / أخرى (شحن، تغليف، ...)
    /// </summary>
    public decimal OtherCharges { get; private set; }
    public decimal NetTotal { get; private set; }
    public decimal PaidAmount { get; private set; }
    public decimal RemainingAmount { get; private set; }
    public int InvoiceNo { get; private set; }
    public string? Notes { get; private set; }
    public InvoiceStatus Status { get; private set; }

    // ─── Computed Properties ─────────────────────────────────────────────

    public virtual Customer? Customer { get; private set; }
    public virtual Warehouse? Warehouse { get; private set; }
    public virtual CashBox? CashBox { get; private set; }
    public virtual List<SalesInvoiceLine> Items { get; private set; } = new();

    private SalesInvoice() { }

    public static SalesInvoice Create(
        short warehouseId,
        int invoiceNo,
        int customerId,
        DateTime? invoiceDate = null,
        PaymentType paymentType = PaymentType.Cash,
        decimal discountAmount = 0,
        decimal otherCharges = 0,
        string? notes = null,
        int? cashBoxId = null,
        DiscountType discountType = DiscountType.Amount,
        decimal? discountRate = null,
        string? createdByUserName = null)
    {
        if (warehouseId <= 0)
            throw new DomainException("المستودع مطلوب.");
        if (invoiceNo <= 0)
            throw new DomainException("رقم الفاتورة غير صحيح.");
        if (customerId <= 0)
            throw new DomainException("العميل مطلوب.");
        if (discountAmount < 0)
            throw new DomainException("الخصم لا يمكن أن يكون سالباً.");
        if (otherCharges < 0)
            throw new DomainException("المصاريف الإضافية لا يمكن أن تكون سالبة.");
        if (discountType == DiscountType.Percentage && (!discountRate.HasValue || discountRate.Value < 0 || discountRate.Value > 100))
            throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100.");

        var invoice = new SalesInvoice
        {
            WarehouseId = warehouseId,
            InvoiceNo = invoiceNo,
            CashBoxId = cashBoxId,
            CustomerId = customerId,
            // G6-F1: تاريخ المستند افتراضياً اليوم المحلي (DateTime.Today) لا وقت UTC
            InvoiceDate = invoiceDate ?? DateTime.Today,
            PaymentType = paymentType,
            DiscountType = discountType,
            DiscountRate = discountType == DiscountType.Percentage ? discountRate : null,
            // خصم النسبة يُحسب من الإجمالي الفرعي في RecalculateTotals — تُطبَّع القيمة الواردة إلى 0
            DiscountAmount = discountType == DiscountType.Percentage ? 0 : discountAmount,
            OtherCharges = otherCharges,
            Notes = notes,
            Status = InvoiceStatus.Draft
        };
        if (!string.IsNullOrWhiteSpace(createdByUserName)) invoice.SetCreatedBy(createdByUserName.Trim());
        return invoice;
    }

    public void AddItem(SalesInvoiceLine item)
    {
        if (item == null)
            throw new DomainException("الصنف مطلوب.");
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن إضافة أصناف لفاتورة غير مسودة.");

        Items.Add(item);
        RecalculateTotals();
    }

    public void RemoveItem(SalesInvoiceLine item)
    {
        if (item == null)
            throw new DomainException("الصنف مطلوب.");
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("لا يمكن حذف أصناف من فاتورة غير مسودة.");

        Items.Remove(item);
        RecalculateTotals();
    }

    public void RecalculateTotals()
    {
        SubTotal = Items.Sum(i => i.LineTotal);

        // Compute discount based on type
        if (DiscountType == DiscountType.Percentage)
        {
            var rate = DiscountRate ?? 0;
            if (rate < 0 || rate > 100)
                throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100.");
            DiscountAmount = Math.Round(SubTotal * rate / 100m, 2, MidpointRounding.AwayFromZero);
        }
        else
        {
            DiscountAmount = Math.Round(DiscountAmount, 2, MidpointRounding.AwayFromZero);
        }

        if (SubTotal > 0 && DiscountAmount > SubTotal)
            throw new DomainException("الخصم لا يمكن أن يتجاوز الإجمالي الفرعي للفاتورة.");

        NetTotal = Math.Round(SubTotal - DiscountAmount + OtherCharges, 2, MidpointRounding.AwayFromZero);
        if (NetTotal < 0)
            throw new DomainException("الإجمالي الصافي للفاتورة لا يمكن أن يكون سالباً.");
        RemainingAmount = Math.Round(NetTotal - PaidAmount, 2, MidpointRounding.AwayFromZero);
    }

    public void SetPaidAmount(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("المبلغ المدفوع لا يمكن أن يكون سالباً.");
        if (amount > NetTotal)
            throw new DomainException("المبلغ المدفوع أكبر من الإجمالي.");

        PaidAmount = amount;
        RecalculateTotals();
    }

    public void Post()
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("فقط الفواتير المسودة يمكن ترحيلها.");

        if (!Items.Any())
            throw new DomainException("لا يمكن ترحيل فاتورة بدون أصناف.");

        RecalculateTotals();
        PostedAt = DateTime.UtcNow;
        Status = InvoiceStatus.Posted;
    }

    public void Cancel()
    {
        if (Status == InvoiceStatus.Cancelled)
            throw new DomainException("الفاتورة ملغاة بالفعل.");

        if (PaidAmount > 0)
            throw new DomainException("لا يمكن إلغاء فاتورة مدفوعة مباشرة.");

        CancelledAt = DateTime.UtcNow;
        Status = InvoiceStatus.Cancelled;
    }

    public void SetOtherCharges(decimal otherCharges)
    {
        if (otherCharges < 0)
            throw new DomainException("المصاريف الإضافية لا يمكن أن تكون سالبة.");
        OtherCharges = otherCharges;
        RecalculateTotals();
    }

    /// <summary>
    /// Sets discount with a fixed amount (resets discount type to Amount).
    /// </summary>
    public void SetDiscount(decimal discountAmount)
    {
        if (discountAmount < 0)
            throw new DomainException("الخصم لا يمكن أن يكون سالباً.");

        DiscountType = DiscountType.Amount;
        DiscountRate = null;
        DiscountAmount = discountAmount;
        RecalculateTotals();
        UpdateTimestamp();
    }

    /// <summary>
    /// Sets discount with type and optional rate.
    /// </summary>
    public void SetDiscount(DiscountType type, decimal? rate)
    {
        if (type == DiscountType.Percentage && (!rate.HasValue || rate.Value < 0 || rate.Value > 100))
            throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100.");

        DiscountType = type;
        DiscountRate = type == DiscountType.Percentage ? rate : null;
        if (type == DiscountType.Percentage)
        {
            // DiscountAmount will be computed in RecalculateTotals
            DiscountAmount = 0;
        }
        RecalculateTotals();
        UpdateTimestamp();
    }

    public void UpdateTotals(decimal discountAmount, decimal otherCharges = 0,
        DiscountType? discountType = null, decimal? discountRate = null)
    {
        if (discountAmount < 0)
            throw new DomainException("الخصم لا يمكن أن يكون سالباً.");
        if (otherCharges < 0)
            throw new DomainException("المصاريف الإضافية لا يمكن أن تكون سالبة.");

        if (discountType.HasValue)
        {
            if (discountType.Value == DiscountType.Percentage && (!discountRate.HasValue || discountRate.Value < 0 || discountRate.Value > 100))
                throw new DomainException("نسبة الخصم يجب أن تكون بين 0 و 100.");

            DiscountType = discountType.Value;
            DiscountRate = discountType.Value == DiscountType.Percentage ? discountRate : null;
        }

        DiscountAmount = DiscountType == DiscountType.Percentage ? 0 : discountAmount;
        OtherCharges = otherCharges;
        RecalculateTotals();
        UpdateTimestamp();
    }

    /// <summary>
    /// يتحقق من مطابقة المبلغ المدفوع لشروط نوع الدفع (نقدي = دفع كامل · آجل = صفر · مختلط = 0 &lt; paid &lt; total)
    /// عبر البيت الواحد <see cref="PaymentTypeRules"/>.
    /// </summary>
    public void ValidatePaymentTerms()
    {
        var error = PaymentTypeRules.ValidatePaymentAmount(PaymentType, PaidAmount, NetTotal, isPurchase: false);
        if (!string.IsNullOrWhiteSpace(error))
            throw new DomainException(error);
    }

    /// <summary>
    /// تحديث رأس الفاتورة (المسودة فقط): العميل · المستودع · التاريخ · نوع الدفع · الصندوق · الملاحظات.
    /// </summary>
    public void UpdateDraftHeader(
        int customerId,
        short warehouseId,
        DateTime invoiceDate,
        PaymentType paymentType,
        int? cashBoxId,
        string? notes)
    {
        if (Status != InvoiceStatus.Draft)
            throw new DomainException("يمكن تعديل الفواتير المسودة فقط.");
        if (customerId <= 0)
            throw new DomainException("العميل مطلوب.");
        if (warehouseId <= 0)
            throw new DomainException("المستودع مطلوب.");

        CustomerId = customerId;
        WarehouseId = warehouseId;
        InvoiceDate = invoiceDate;
        PaymentType = paymentType;
        CashBoxId = cashBoxId;
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        UpdateTimestamp();
    }
}
