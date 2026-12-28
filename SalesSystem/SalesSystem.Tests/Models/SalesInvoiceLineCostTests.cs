using SalesSystem.Common.Exceptions;
using SalesSystem.Models;

namespace SalesSystem.Tests.Models;

/// <summary>
/// TASK-092 Stage B — عقد RULE-N211 على سطر فاتورة البيع:
/// <see cref="SalesInvoiceLine.SetUnitCost"/> يكتب تكلفة الوحدة، و<see cref="SalesInvoiceLine.SetProfitAmount"/>
/// يكتب الربح = LineTotal − (Quantity × UnitCost)، والتكلفة السالبة مرفوضة.
/// </summary>
public class SalesInvoiceLineCostTests
{
    [Fact]
    public void SetUnitCost_And_SetProfitAmount_StoreCostAndProfitPerRuleN211()
    {
        // LineTotal = 2 × 60 = 120 · التكلفة = 2 × 45 = 90 · الربح = 120 − 90 = 30
        var line = SalesInvoiceLine.Create(productId: 1, productUnitId: 1, quantity: 2m, unitPrice: 60m);

        line.SetUnitCost(45m);
        line.SetProfitAmount(line.LineTotal - (line.Quantity * line.UnitCost));

        Assert.Equal(45m, line.UnitCost);
        Assert.Equal(120m, line.LineTotal);
        Assert.Equal(30m, line.ProfitAmount);
    }

    [Fact]
    public void SetUnitCost_WhenNegative_ThrowsDomainException()
    {
        var line = SalesInvoiceLine.Create(productId: 1, productUnitId: 1, quantity: 1m, unitPrice: 10m);

        Assert.Throws<DomainException>(() => line.SetUnitCost(-0.01m));
        Assert.Equal(0m, line.UnitCost);
    }
}
