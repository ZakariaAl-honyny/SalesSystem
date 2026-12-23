using SalesSystem.Common;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// Represents a batch/lot of inventory received via a single purchase/adjustment/sales-return line.
/// Enables FIFO/FEFO cost allocation.
/// Maps to "InventoryBatches" table.
/// Schema: date ExpiryDate (nullable),
/// decimal(18,3) QuantityReceived, decimal(18,3) QuantityRemaining, decimal(18,2) UnitCost,
/// int? PurchaseInvoiceId FK (nullable), int? PurchaseInvoiceLineId FK (nullable),
/// int? InventoryAdjustmentLineId FK (nullable), int? SalesReturnLineId FK (nullable).
/// «رقم الدفعة» هو <see cref="SalesSystem.Common.Entity.Id"/> وحده (1, 2, 3…) — لا عمود نصي.
/// AuditableEntity — hard-deleted, no IsActive.
/// </summary>
public class InventoryBatch : AuditableEntity
{
    /// <summary>
    /// FK to Product.
    /// </summary>
    public int ProductId { get; private set; }

    /// <summary>
    /// FK to Warehouse (smallint in DB).
    /// </summary>
    public short WarehouseId { get; private set; }

    /// <summary>
    /// FK to the PurchaseInvoice that brought in this stock.
    /// </summary>
    public int? PurchaseInvoiceId { get; private set; }

    /// <summary>
    /// FK to the PurchaseInvoiceLine that brought in this stock.
    /// </summary>
    public int? PurchaseInvoiceLineId { get; private set; }

    /// <summary>
    /// FK اختياري إلى سطر تسوية المخزون الذي أنشأ الدفعة (لا رقم دفعة نصي — الاعتماد على Id).
    /// </summary>
    public int? InventoryAdjustmentLineId { get; private set; }

    /// <summary>
    /// FK اختياري إلى سطر مرتجع البيع الذي أنشأ الدفعة (لا رقم دفعة نصي — الاعتماد على Id).
    /// </summary>
    public int? SalesReturnLineId { get; private set; }

    /// <summary>
    /// Expiry date (if applicable). Used for FEFO picking.
    /// </summary>
    public DateOnly? ExpiryDate { get; private set; }

    /// <summary>
    /// Quantity originally received. decimal(18,3).
    /// </summary>
    public decimal QuantityReceived { get; private set; }

    /// <summary>
    /// Quantity remaining in stock. decimal(18,3).
    /// Decreases on sale/transfer.
    /// </summary>
    public decimal QuantityRemaining { get; private set; }

    /// <summary>
    /// Unit cost per base unit for this batch. decimal(18,2).
    /// </summary>
    public decimal UnitCost { get; private set; }

    /// <summary>
    /// Indicates whether this batch is fully consumed (QuantityRemaining = 0).
    /// </summary>
    public bool IsFullyConsumed => QuantityRemaining <= 0.0001m;

    /// <summary>
    /// Indicates whether this batch is closed for further mutations.
    /// Set to true when QuantityRemaining reaches zero (fully consumed).
    /// Once closed, no further Deduct or UpdateExpiry
    /// operations are allowed — IncreaseRemaining reopens the batch.
    /// </summary>
    public bool IsClosed { get; private set; }

    // Navigation properties
    public virtual Product? Product { get; private set; }
    public virtual Warehouse? Warehouse { get; private set; }
    public virtual PurchaseInvoice? PurchaseInvoice { get; private set; }
    public virtual PurchaseInvoiceLine? PurchaseInvoiceLine { get; private set; }

    /// <summary>
    /// Guards against mutations on a closed batch (fully consumed).
    /// Throws <see cref="DomainException"/> if the batch is already closed.
    /// </summary>
    private void IsClosedGuard()
    {
        if (QuantityRemaining <= 0 || IsClosed)
            throw new DomainException("لا يمكن تعديل الدفعة بعد استهلاكها بالكامل");
    }

    private InventoryBatch() { } // EF Core

    /// <summary>
    /// Creates a new inventory batch record.
    /// «رقم الدفعة» هو المعرّف <see cref="SalesSystem.Common.Entity.Id"/> الذي يولّده قاعدة البيانات
    /// (بلا عمود نصي).
    /// </summary>
    public static InventoryBatch Create(
        int productId,
        short warehouseId,
        decimal quantityReceived,
        decimal unitCost,
        int? purchaseInvoiceId = null,
        int? purchaseInvoiceLineId = null,
        DateOnly? expiryDate = null,
        string? createdByUserName = null,
        int? inventoryAdjustmentLineId = null,
        int? salesReturnLineId = null)
    {
        if (productId <= 0)
            throw new DomainException("معرف المنتج مطلوب.");
        if (warehouseId <= 0)
            throw new DomainException("معرف المستودع مطلوب.");
        if (quantityReceived < 0)
            throw new DomainException("الكمية المستلمة لا يمكن أن تكون سالبة.");
        if (unitCost < 0)
            throw new DomainException("تكلفة الوحدة لا يمكن أن تكون سالبة.");

        var batch = new InventoryBatch
        {
            ProductId = productId,
            WarehouseId = warehouseId,
            PurchaseInvoiceId = purchaseInvoiceId,
            PurchaseInvoiceLineId = purchaseInvoiceLineId,
            InventoryAdjustmentLineId = inventoryAdjustmentLineId,
            SalesReturnLineId = salesReturnLineId,
            ExpiryDate = expiryDate,
            QuantityReceived = quantityReceived,
            QuantityRemaining = quantityReceived,
            UnitCost = unitCost
        };
        if (!string.IsNullOrWhiteSpace(createdByUserName)) batch.SetCreatedBy(createdByUserName.Trim());
        return batch;
    }

    /// <summary>
    /// Reduces the remaining quantity in this batch. Used when selling or transferring stock.
    /// </summary>
    public void Deduct(decimal quantity)
    {
        IsClosedGuard();
        if (quantity <= 0)
            throw new DomainException("كمية السحب يجب أن تكون أكبر من صفر.");
        if (quantity > QuantityRemaining + 0.0001m)
            throw new DomainException(
                $"الكمية المطلوبة ({quantity:N3}) تتجاوز المتاح في الدفعة ({QuantityRemaining:N3}).");

        QuantityRemaining -= quantity;
        if (IsFullyConsumed)
            IsClosed = true;
        UpdateTimestamp();
    }

    /// <summary>
    /// Increases the remaining quantity. Used for returns, adjustments, or cancelling a sale.
    /// A fully consumed (closed) batch is reopened — cancelling a sale that consumed the
    /// batch entirely must not throw (`F-07-3`).
    /// </summary>
    public void IncreaseRemaining(decimal quantity)
    {
        if (quantity <= 0)
            throw new DomainException("كمية الإضافة يجب أن تكون أكبر من صفر.");
        QuantityRemaining += quantity;
        // Reopening the batch — clear IsClosed flag
        IsClosed = false;
        UpdateTimestamp();
    }

    /// <summary>
    /// Updates the expiry date (for corrections).
    /// </summary>
    public void UpdateExpiry(DateOnly? newExpiryDate)
    {
        IsClosedGuard();
        ExpiryDate = newExpiryDate;
        UpdateTimestamp();
    }
}
