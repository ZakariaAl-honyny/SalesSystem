using SalesSystem.Common.Helpers;

namespace SalesSystem.Tests.Helpers;

/// <summary>
/// G7 (الموجة 5) — اختبارات البيت الواحد لفرق التسوية الموقّع `SignedDelta = Actual − Expected` (RULE-N225).
/// </summary>
public class InventoryAdjustmentQuantityTests
{
    [Fact]
    public void SignedDelta_WhenActualGreaterThanExpected_ReturnsPositiveIncrease()
    {
        Assert.Equal(3.5m, InventoryAdjustmentQuantity.SignedDelta(10m, 13.5m));
    }

    [Fact]
    public void SignedDelta_WhenActualLessThanExpected_ReturnsNegativeShortage()
    {
        Assert.Equal(-4m, InventoryAdjustmentQuantity.SignedDelta(10m, 6m));
    }

    [Fact]
    public void SignedDelta_WhenActualEqualsExpected_ReturnsZero()
    {
        Assert.Equal(0m, InventoryAdjustmentQuantity.SignedDelta(10m, 10m));
    }
}
