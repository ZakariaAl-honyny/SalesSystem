using SalesSystem.Common.Exceptions;
using SalesSystem.Models;

namespace SalesSystem.Tests.Models;

/// <summary>
/// G7 (الموجة 5) — اختبارات كيان سطر التسوية المخزنية: رفض الفرق الصفري وقبول الفرق الموجب/السالب.
/// </summary>
public class InventoryAdjustmentLineTests
{
    private const string ZeroDifferenceMessage = "الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى";

    [Fact]
    public void Create_WhenActualEqualsExpected_ThrowsDomainExceptionWithUnifiedMessage()
    {
        var ex = Assert.Throws<DomainException>(() =>
            InventoryAdjustmentLine.Create(1, 1, expectedQuantity: 10m, actualQuantity: 10m, unitCost: 5m));

        Assert.Equal(ZeroDifferenceMessage, ex.Message);
    }

    [Fact]
    public void Create_WhenActualGreaterThanExpected_CreatesIncreaseLine()
    {
        var line = InventoryAdjustmentLine.Create(1, 2, expectedQuantity: 10m, actualQuantity: 13.5m, unitCost: 4.25m);

        Assert.Equal(1, line.InventoryAdjustmentId);
        Assert.Equal(2, line.ProductUnitId);
        Assert.Equal(10m, line.ExpectedQuantity);
        Assert.Equal(13.5m, line.ActualQuantity);
        Assert.Equal(4.25m, line.UnitCost);
    }

    [Fact]
    public void Create_WhenActualLessThanExpected_CreatesDecreaseLine()
    {
        var line = InventoryAdjustmentLine.Create(1, 2, expectedQuantity: 10m, actualQuantity: 6.25m, unitCost: 4.25m);

        Assert.Equal(10m, line.ExpectedQuantity);
        Assert.Equal(6.25m, line.ActualQuantity);
    }
}
