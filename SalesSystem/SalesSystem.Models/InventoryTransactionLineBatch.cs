using SalesSystem.Common;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Models;

/// <summary>
/// ربط سطر حركة المخزون بالدفعة المستهلكة منه (كل تخصيص = صف بأرقام صحيحة:
/// <see cref="InventoryBatchId"/> + <see cref="Quantity"/> — لا عمود نصي «batchId:qty»).
/// يُقرأ عند الإلغاء لإعادة الكمية إلى الدفعة نفسها بالمعرّف (<c>IncreaseRemaining</c>).
/// Maps to "InventoryTransactionLineBatches" table.
/// Schema: int PK, int InventoryTransactionLineId FK (NOT NULL),
/// int InventoryBatchId FK (NOT NULL), decimal(18,3) Quantity (NOT NULL, CHECK Quantity &gt; 0).
/// Entity (no audit).
/// </summary>
public class InventoryTransactionLineBatch : Entity
{
    /// <summary>
    /// FK to the parent inventory transaction line.
    /// القيمة 0 تعني «سيُسنَد من الأب عند الحفظ (EF navigation fixup)» — لا يُرفض قبل الحفظ.
    /// </summary>
    public int InventoryTransactionLineId { get; private set; }

    /// <summary>
    /// FK to the consumed batch (InventoryBatches.Id — «رقم الدفعة»).
    /// </summary>
    public int InventoryBatchId { get; private set; }

    /// <summary>
    /// الكمية المخصصة من هذه الدفعة (بالوحدة الأساسية). decimal(18,3).
    /// </summary>
    public decimal Quantity { get; private set; }

    // Navigation properties
    public virtual InventoryTransactionLine? InventoryTransactionLine { get; private set; }
    public virtual InventoryBatch? InventoryBatch { get; private set; }

    private InventoryTransactionLineBatch() { } // EF Core

    /// <summary>
    /// Creates a new batch allocation row for an inventory transaction line.
    /// يقبل <paramref name="inventoryTransactionLineId"/> = 0 لأن السطر قد يكون جديداً في الذاكرة
    /// (Id = 0)؛ ويُسنَد عبر <see cref="AttachTo"/> من <see cref="InventoryTransactionLine.AddBatchAllocation"/>.
    /// </summary>
    public static InventoryTransactionLineBatch Create(
        int inventoryTransactionLineId,
        int inventoryBatchId,
        decimal quantity)
    {
        if (inventoryTransactionLineId < 0)
            throw new DomainException("رقم سطر حركة المخزون غير صالح.");
        if (inventoryBatchId <= 0)
            throw new DomainException("رقم الدفعة مطلوب.");
        if (quantity <= 0)
            throw new DomainException("الكمية يجب أن تكون أكبر من الصفر.");

        return new InventoryTransactionLineBatch
        {
            InventoryTransactionLineId = inventoryTransactionLineId,
            InventoryBatchId = inventoryBatchId,
            Quantity = quantity
        };
    }

    /// <summary>يربط الصف بالسطر الأب فيُسنِد EF المفتاح الأجنبي عند الحفظ.</summary>
    internal void AttachTo(InventoryTransactionLine parent)
    {
        InventoryTransactionLine = parent ?? throw new DomainException("سطر حركة المخزون مطلوب.");
    }
}
