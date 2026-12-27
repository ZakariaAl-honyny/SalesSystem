using SalesSystem.Business.Helpers;
using SalesSystem.Models;

namespace SalesSystem.Tests.G8;

/// <summary>
/// G8 (الموجة 5أ) — صيغة صافي المرتجع في البيت الواحد <see cref="PartyBalanceCalculator"/> (D-07):
/// <c>TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount</c> مقرَّبة منزلتين AwayFromZero.
/// </summary>
public class G8ReturnNetAmountTests
{
    private static SalesReturn CreateSalesReturn(decimal lineAmount)
    {
        var salesReturn = SalesReturn.Create(
            returnNo: 1,
            salesInvoiceId: 1,
            customerId: 1,
            warehouseId: 1);
        salesReturn.AddLine(SalesReturnLine.Create(salesInvoiceLineId: 1, quantity: 1m, amount: lineAmount));
        return salesReturn;
    }

    private static PurchaseReturn CreatePurchaseReturn(decimal lineAmount)
    {
        var purchaseReturn = PurchaseReturn.Create(
            returnNo: 1,
            supplierId: 1,
            warehouseId: 1);
        purchaseReturn.AddLine(PurchaseReturnLine.Create(
            productId: 1, productUnitId: 1, quantity: 1m, amount: lineAmount));
        return purchaseReturn;
    }

    [Fact]
    public void SalesReturnNetAmount_WithDiscountAndCharge_ReturnsTotalMinusDiscountPlusCharge()
    {
        var salesReturn = CreateSalesReturn(100m);
        salesReturn.SetProportionalAmounts(discountPortion: 5m, chargesPortion: 2m);

        Assert.Equal(97m, PartyBalanceCalculator.SalesReturnNetAmount(salesReturn));
    }

    [Fact]
    public void SalesReturnNetAmount_WithZeroDiscountAndCharge_ReturnsTotalAmount()
    {
        var salesReturn = CreateSalesReturn(250.50m);

        Assert.Equal(250.50m, PartyBalanceCalculator.SalesReturnNetAmount(salesReturn));
    }

    [Fact]
    public void SalesReturnNetAmount_RoundsHalfAwayFromZeroToTwoDecimals()
    {
        // 0.125 ⇒ 0.13 (AwayFromZero لا Banker's) · 0.055 ⇒ 0.06 · 0.015 ⇒ 0.02 ⇒ 0.13 − 0.06 + 0.02 = 0.09
        var salesReturn = CreateSalesReturn(0.125m);
        salesReturn.SetProportionalAmounts(discountPortion: 0.055m, chargesPortion: 0.015m);

        Assert.Equal(0.13m, salesReturn.TotalAmount);
        Assert.Equal(0.09m, PartyBalanceCalculator.SalesReturnNetAmount(salesReturn));
    }

    [Fact]
    public void PurchaseReturnNetAmount_WithDiscountAndCharge_ReturnsTotalMinusDiscountPlusCharge()
    {
        var purchaseReturn = CreatePurchaseReturn(200m);
        purchaseReturn.SetProportionalAmounts(discountPortion: 10m, chargesPortion: 4m);

        Assert.Equal(194m, PartyBalanceCalculator.PurchaseReturnNetAmount(purchaseReturn));
    }

    [Fact]
    public void PurchaseReturnNetAmount_WithZeroDiscountAndCharge_ReturnsTotalAmount()
    {
        var purchaseReturn = CreatePurchaseReturn(150m);

        Assert.Equal(150m, PartyBalanceCalculator.PurchaseReturnNetAmount(purchaseReturn));
    }

    [Fact]
    public void PurchaseReturnNetAmount_RoundsHalfAwayFromZeroToTwoDecimals()
    {
        // 0.125 ⇒ 0.13 · 0.055 ⇒ 0.06 · 0.005 ⇒ 0.01 ⇒ 0.13 − 0.06 + 0.01 = 0.08
        var purchaseReturn = CreatePurchaseReturn(0.125m);
        purchaseReturn.SetProportionalAmounts(discountPortion: 0.055m, chargesPortion: 0.005m);

        Assert.Equal(0.13m, purchaseReturn.TotalAmount);
        Assert.Equal(0.08m, PartyBalanceCalculator.PurchaseReturnNetAmount(purchaseReturn));
    }
}
