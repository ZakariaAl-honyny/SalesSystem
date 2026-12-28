using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Business.Services;
using SalesSystem.DTO;

namespace SalesSystem.Tests.Business;

/// <summary>
/// TASK-092 Stage B — اختبارات الحساب النقي لتقرير «الربح حسب العميل» وإصلاح RULE-N211:
/// هامش الربح في البيت الواحد <see cref="SalesReportService.ProfitMarginPercent"/> (AwayFromZero · مقياس 0..100 · حماية القسمة على صفر)،
/// ومتوسط تكلفة الوحدة المُدخلة من تخصيصات الدفعات <see cref="SalesService.WeightedEnteredUnitCost"/>،
/// وعقد <see cref="ProfitByCustomerDto"/>.
/// </summary>
public class ProfitByCustomerCalculationTests
{
    // ── ProfitMarginPercent ──────────────────────────────────────────

    [Fact]
    public void ProfitMarginPercent_WhenSalesIsZero_ReturnsZero()
    {
        Assert.Equal(0m, SalesReportService.ProfitMarginPercent(totalSales: 0m, totalProfit: 0m));
        Assert.Equal(0m, SalesReportService.ProfitMarginPercent(totalSales: 0m, totalProfit: 50m));
    }

    [Fact]
    public void ProfitMarginPercent_ComputesPercentageOnZeroToHundredScale()
    {
        // الربح 300 من مبيعات 1000 ⇒ 30%
        Assert.Equal(30m, SalesReportService.ProfitMarginPercent(totalSales: 1000m, totalProfit: 300m));
    }

    [Fact]
    public void ProfitMarginPercent_RoundsHalfAwayFromZeroToTwoDecimals()
    {
        // 1 ÷ 800 × 100 = 0.125 ⇒ AwayFromZero = 0.13 (Banker's كانت ستعطي 0.12)
        Assert.Equal(0.13m, SalesReportService.ProfitMarginPercent(totalSales: 800m, totalProfit: 1m));
    }

    [Fact]
    public void ProfitMarginPercent_WithLoss_ReturnsNegativePercentage()
    {
        // خسارة 25 من مبيعات 100 ⇒ −25%
        Assert.Equal(-25m, SalesReportService.ProfitMarginPercent(totalSales: 100m, totalProfit: -25m));
    }

    // ── WeightedEnteredUnitCost (RULE-N211) ─────────────────────────

    [Fact]
    public void WeightedEnteredUnitCost_WhenNoAllocations_ReturnsNull()
    {
        Assert.Null(SalesService.WeightedEnteredUnitCost(null, factor: 1m));
        Assert.Null(SalesService.WeightedEnteredUnitCost(
            Array.Empty<InventoryBatchAllocation>(), factor: 1m));
    }

    [Fact]
    public void WeightedEnteredUnitCost_WhenAllocatedQuantityIsZero_ReturnsNull()
    {
        var allocations = new[]
        {
            new InventoryBatchAllocation(BatchId: 1, Quantity: 0m, UnitCost: 10m, SalesInvoiceLineId: 5)
        };

        Assert.Null(SalesService.WeightedEnteredUnitCost(allocations, factor: 1m));
    }

    [Fact]
    public void WeightedEnteredUnitCost_AveragesBatchCostsWeightedByAllocatedQuantity()
    {
        // دفعة 1: 2 × 10 = 20 · دفعة 2: 3 × 20 = 60 ⇒ (20 + 60) ÷ 5 = 16
        var allocations = new[]
        {
            new InventoryBatchAllocation(BatchId: 1, Quantity: 2m, UnitCost: 10m, SalesInvoiceLineId: 5),
            new InventoryBatchAllocation(BatchId: 2, Quantity: 3m, UnitCost: 20m, SalesInvoiceLineId: 5)
        };

        Assert.Equal(16m, SalesService.WeightedEnteredUnitCost(allocations, factor: 1m));
    }

    [Fact]
    public void WeightedEnteredUnitCost_MultipliesByUnitFactorAfterAveraging()
    {
        // المتوسط الأساسي 16 × معامل الوحدة (كرتون = 12 حبة) = 192 تكلفة الوحدة المُدخلة
        var allocations = new[]
        {
            new InventoryBatchAllocation(BatchId: 1, Quantity: 2m, UnitCost: 10m, SalesInvoiceLineId: 5),
            new InventoryBatchAllocation(BatchId: 2, Quantity: 3m, UnitCost: 20m, SalesInvoiceLineId: 5)
        };

        Assert.Equal(192m, SalesService.WeightedEnteredUnitCost(allocations, factor: 12m));
    }

    [Fact]
    public void WeightedEnteredUnitCost_RoundsAwayFromZeroToTwoDecimals()
    {
        // (8 × 0.125) ÷ 8 = 0.125 ⇒ 0.13 (FinancialRounding.Money — AwayFromZero)
        var allocations = new[]
        {
            new InventoryBatchAllocation(BatchId: 1, Quantity: 8m, UnitCost: 0.125m, SalesInvoiceLineId: 5)
        };

        Assert.Equal(0.13m, SalesService.WeightedEnteredUnitCost(allocations, factor: 1m));
    }

    // ── ProfitByCustomerDto contract ────────────────────────────────

    [Fact]
    public void ProfitByCustomerDto_PositionalOrderMatchesMockContract()
    {
        var dto = new ProfitByCustomerDto(
            CustomerId: 7,
            CustomerName: "عميل التجربة",
            InvoiceCount: 3,
            TotalSales: 1000m,
            TotalCost: 700m,
            TotalProfit: 300m,
            ProfitMargin: 30m);

        Assert.Equal(7, dto.CustomerId);
        Assert.Equal("عميل التجربة", dto.CustomerName);
        Assert.Equal(3, dto.InvoiceCount);
        Assert.Equal(1000m, dto.TotalSales);
        Assert.Equal(700m, dto.TotalCost);
        Assert.Equal(300m, dto.TotalProfit);
        Assert.Equal(30m, dto.ProfitMargin);
    }
}
