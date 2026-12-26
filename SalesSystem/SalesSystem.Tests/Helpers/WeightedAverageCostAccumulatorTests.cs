using SalesSystem.Business.Helpers;

namespace SalesSystem.Tests.Helpers;

/// <summary>
/// اختبارات G5-27 — بيت حساب الزيادة بالمتوسط المرجّح (WeightedAverageCostAccumulator).
/// </summary>
public class WeightedAverageCostAccumulatorTests
{
    [Fact]
    public void Accumulate_WhenSameProductTwice_SumsQuantityAndCost()
    {
        var totals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();

        WeightedAverageCostAccumulator.Accumulate(totals, productId: 7, quantity: 10m, unitCost: 4.50m);
        WeightedAverageCostAccumulator.Accumulate(totals, productId: 7, quantity: 5m, unitCost: 6m);

        Assert.Equal(15m, totals[7].Quantity);
        Assert.Equal(75m, totals[7].CostSum);
        Assert.Equal(5m, WeightedAverageCostAccumulator.WeightedUnitCost(totals[7].Quantity, totals[7].CostSum));
    }

    [Fact]
    public void Accumulate_WhenDifferentProducts_KeepsTotalsSeparate()
    {
        var totals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();

        WeightedAverageCostAccumulator.Accumulate(totals, productId: 1, quantity: 2m, unitCost: 10m);
        WeightedAverageCostAccumulator.Accumulate(totals, productId: 2, quantity: 3m, unitCost: 5m);

        Assert.Equal(2, totals.Count);
        Assert.Equal(20m, totals[1].CostSum);
        Assert.Equal(15m, totals[2].CostSum);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    [InlineData(5, 0)]
    [InlineData(5, -2)]
    public void Accumulate_WhenInvalidInput_IgnoresLine(int productId, int quantity)
    {
        var totals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();

        WeightedAverageCostAccumulator.Accumulate(totals, productId, quantity, unitCost: 9m);

        Assert.Empty(totals);
    }

    [Fact]
    public void WeightedUnitCost_WhenZeroQuantity_ReturnsNull()
    {
        Assert.Null(WeightedAverageCostAccumulator.WeightedUnitCost(0m, 100m));
    }

    [Fact]
    public void WeightedUnitCost_RoundsAwayFromZeroToTwoDecimals()
    {
        // 1 / 8 = 0.125 ⇒ AwayFromZero = 0.13 (FinancialRounding.Money)
        var cost = WeightedAverageCostAccumulator.WeightedUnitCost(quantity: 8m, costSum: 1m);

        Assert.Equal(0.13m, cost);
    }
}
