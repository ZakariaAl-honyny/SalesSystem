using SalesSystem.Common;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// A single line within an inventory transaction.
/// Stores ProductUnitId, Quantity, UnitCost, optional expiry info, and batch allocations
/// (<see cref="InventoryTransactionLineBatch"/> — ربط الدفعات بأرقام صحيحة).
/// Maps to "InventoryTransactionLines" table.
/// Schema: int PK, int InventoryTransactionId FK, int ProductUnitId FK,
/// decimal(18,3) Quantity, decimal(18,2) UnitCost,
/// date ExpiryDate (nullable), smallint WarehouseId (nullable).
/// Entity (no audit).
/// </summary>
public class InventoryTransactionLine : Entity
{
    /// <summary>
    /// FK to the parent transaction.
    /// القيمة 0 تعني «سيُسنَد من الأب عند الحفظ (EF navigation fixup)» — لا يُرفض السطر قبل الحفظ.
    /// </summary>
    public int InventoryTransactionId { get; private set; }

    /// <summary>
    /// FK to ProductUnit — identifies the product and unit.
    /// </summary>
    public int ProductUnitId { get; private set; }

    public decimal Quantity { get; private set; }
    public decimal UnitCost { get; private set; }

    /// <summary>
    /// Optional expiry date for batch tracking.
    /// </summary>
    public DateOnly? ExpiryDate { get; private set; }

    /// <summary>
    /// Optional warehouse override (if different from parent transaction).
    /// </summary>
    public short? WarehouseId { get; private set; }

    // Navigation properties
    public virtual InventoryTransaction? InventoryTransaction { get; private set; }
    public virtual ProductUnit? ProductUnit { get; private set; }

    /// <summary>
    /// تخصيصات الدفعات المستهلكة لهذا السطر (كل صف = دفعة + كمية بأرقام صحيحة).
    /// </summary>
    private readonly List<InventoryTransactionLineBatch> _batchAllocations = new();
    public IReadOnlyCollection<InventoryTransactionLineBatch> BatchAllocations => _batchAllocations.AsReadOnly();

    /// <summary>
    /// يسجّل تخصيص دفعة على هذا السطر: ينشئ <see cref="InventoryTransactionLineBatch"/>،
    /// يربطه بالأب (<see cref="AttachTo"/>) ثم يضيفه إلى القائمة.
    /// </summary>
    public void AddBatchAllocation(int inventoryBatchId, decimal quantity)
    {
        var allocation = InventoryTransactionLineBatch.Create(Id, inventoryBatchId, quantity);
        allocation.AttachTo(this);
        _batchAllocations.Add(allocation);
    }

    /// <summary>يربط السطر بأبيه فيُسنِد EF المفتاح الأجنبي عند الحفظ.</summary>
    internal void AttachTo(InventoryTransaction parent)
    {
        InventoryTransaction = parent ?? throw new DomainException("المعاملة مطلوبة.");
    }

    private InventoryTransactionLine() { } // EF Core

    /// <summary>
    /// Creates a new inventory transaction line.
    /// يقبل <paramref name="inventoryTransactionId"/> = 0 لأن رأس الحركة يُنشأ في الذاكرة قبل
    /// الحفظ (Id = 0)؛ والقيمة 0 تعني «سيُسنَد من الأب عند الحفظ (EF navigation fixup)»
    /// عبر <see cref="InventoryTransaction.AddLine"/> ← <see cref="AttachTo"/>.
    /// </summary>
    public static InventoryTransactionLine Create(
        int inventoryTransactionId,
        int productUnitId,
        decimal quantity,
        decimal unitCost,
        DateOnly? expiryDate = null,
        short? warehouseId = null)
    {
        if (inventoryTransactionId < 0)
            throw new DomainException("رقم المعاملة غير صالح.");
        if (productUnitId <= 0)
            throw new DomainException("الوحدة مطلوبة.");
        if (quantity <= 0)
            throw new DomainException("الكمية يجب أن تكون أكبر من الصفر.");
        if (unitCost < 0)
            throw new DomainException("تكلفة الوحدة لا يمكن أن تكون سالبة.");

        return new InventoryTransactionLine
        {
            InventoryTransactionId = inventoryTransactionId,
            ProductUnitId = productUnitId,
            Quantity = quantity,
            UnitCost = unitCost,
            ExpiryDate = expiryDate,
            WarehouseId = warehouseId
        };
    }
}
