using SalesSystem.Business.Helpers;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Models;

namespace SalesSystem.Tests.G8;

/// <summary>
/// TASK-084 (الموجة 2 — Stage B): قواعد كيان سند العكس + حسابات أثر العكس على
/// المتبقي الفعلي للفاتورة (R-20) واتجاه النقد (T3/T4).
/// ملاحظة: خدمات BLL التي تحتاج <c>IUnitOfWork</c>/قاعدة بيانات تُغطّى يدوياً بعد ترحيل المالك.
/// </summary>
public class G8CashReversalTests
{
    private static readonly DateOnly ReversalDate = new(2026, 12, 28);

    private static CashReversal CreateDraft(
        CashReversalDirection direction = CashReversalDirection.CustomerReceiptReversal,
        decimal amount = 10000m,
        int? originalInvoiceId = null)
        => CashReversal.Create(
            documentNo: 1,
            direction: direction,
            originalDocumentId: 10,
            partyId: 5,
            amount: amount,
            cashBoxId: 1,
            paymentMethod: PaymentMethod.Cash,
            reversalDate: ReversalDate,
            originalInvoiceId: originalInvoiceId);

    [Fact]
    public void Create_StartsWithDraft_AndDerivesOriginalKindFromDirection()
    {
        var customerReversal = CreateDraft(CashReversalDirection.CustomerReceiptReversal);
        var supplierReversal = CreateDraft(CashReversalDirection.SupplierPaymentReversal);

        Assert.Equal(InvoiceStatus.Draft, customerReversal.Status);
        Assert.Equal(CashReversalOriginalKind.CustomerReceipt, customerReversal.OriginalDocumentKind);
        Assert.Equal(CashReversalOriginalKind.SupplierPayment, supplierReversal.OriginalDocumentKind);
    }

    [Fact]
    public void Create_ZeroAmount_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => CreateDraft(amount: 0m));
        Assert.Equal("المبلغ يجب أن يكون أكبر من الصفر.", ex.Message);
    }

    [Fact]
    public void Post_FromDraft_SetsPostedAndPostedAt()
    {
        var reversal = CreateDraft();

        reversal.Post();

        Assert.Equal(InvoiceStatus.Posted, reversal.Status);
        Assert.NotNull(reversal.PostedAt);
    }

    [Fact]
    public void Post_FromPosted_Throws()
    {
        var reversal = CreateDraft();
        reversal.Post();

        var ex = Assert.Throws<DomainException>(() => reversal.Post());
        Assert.Equal("فقط سندات العكس المسودة يمكن ترحيلها.", ex.Message);
    }

    [Fact]
    public void Cancel_FromPosted_ThrowsRuleN263Message()
    {
        var reversal = CreateDraft();
        reversal.Post();

        var ex = Assert.Throws<DomainException>(() => reversal.Cancel());
        Assert.Equal("لا يمكن إلغاء سند عكس مُرحَّل — المُرحَّل يُعكس لا يُلغى.", ex.Message);
    }

    [Fact]
    public void Cancel_FromDraft_SetsCancelled_And_SecondCancelThrows()
    {
        var reversal = CreateDraft();

        reversal.Cancel();
        Assert.Equal(InvoiceStatus.Cancelled, reversal.Status);

        var ex = Assert.Throws<DomainException>(() => reversal.Cancel());
        Assert.Equal("سند العكس ملغي بالفعل.", ex.Message);
    }

    [Fact]
    public void Update_WhenPosted_Throws()
    {
        var reversal = CreateDraft();
        reversal.Post();

        var ex = Assert.Throws<DomainException>(() =>
            reversal.Update(5000m, PaymentMethod.Cash, ReversalDate, "ملاحظة"));
        Assert.Equal("لا يمكن تعديل سند عكس مرحل أو ملغي.", ex.Message);
    }

    [Fact]
    public void Update_Draft_ReplacesFields()
    {
        var reversal = CreateDraft();

        reversal.Update(
            amount: 4000m,
            paymentMethod: PaymentMethod.BankTransfer,
            reversalDate: new DateOnly(2026, 12, 29),
            notes: "تصحيح",
            originalInvoiceId: 100,
            thirdPartyId: 7,
            thirdPartyKind: 1);

        Assert.Equal(4000m, reversal.Amount);
        Assert.Equal(PaymentMethod.BankTransfer, reversal.PaymentMethod);
        Assert.Equal(new DateOnly(2026, 12, 29), reversal.ReversalDate);
        Assert.Equal("تصحيح", reversal.Notes);
        Assert.Equal(100, reversal.OriginalInvoiceId);
        Assert.Equal(7, reversal.ThirdPartyId);
        Assert.Equal((byte)1, reversal.ThirdPartyKind);
    }

    [Fact]
    public void CustomerReceipt_EffectiveRemaining_AfterPartialReversal_RisesByReversedAmount()
    {
        // مثال المالك: قبض 10,000 على فاتورة 10,000 ثم عكس 5,000 ⇒ المدفوع الفعلي 5,000 والمتبقي 5,000
        var net = CustomerReceiptApplicationCalculator.NetApplied(postedApplied: 10000m, postedReversed: 5000m);

        Assert.Equal(5000m, net);
        Assert.Equal(5000m, CustomerReceiptApplicationCalculator.EffectivePaid(0m, net));
        Assert.Equal(5000m, CustomerReceiptApplicationCalculator.EffectiveRemaining(10000m, 0m, net));
    }

    [Fact]
    public void CustomerReceipt_NetApplied_ClampsAtZero_WhenReversedExceedsApplied()
    {
        Assert.Equal(0m, CustomerReceiptApplicationCalculator.NetApplied(1000m, 1500m));
    }

    [Fact]
    public void SupplierPayment_EffectiveRemaining_AfterPartialReversal_RisesByReversedAmount()
    {
        var net = SupplierPaymentApplicationCalculator.NetApplied(postedApplied: 2000m, postedReversed: 750m);

        Assert.Equal(1250m, net);
        Assert.Equal(1250m, SupplierPaymentApplicationCalculator.EffectivePaid(0m, net));
        Assert.Equal(3750m, SupplierPaymentApplicationCalculator.EffectiveRemaining(5000m, 0m, net));
    }

    [Fact]
    public void CashMovement_ReversalCashFlow_T3IsCashOut_And_T4IsCashIn()
    {
        var t3 = CashMovementCalculator.ReversalCashFlow(CashReversalDirection.CustomerReceiptReversal, 500m);
        var t4 = CashMovementCalculator.ReversalCashFlow(CashReversalDirection.SupplierPaymentReversal, 700m);

        Assert.Equal(0m, t3.CashIn);
        Assert.Equal(500m, t3.CashOut);
        Assert.Equal(700m, t4.CashIn);
        Assert.Equal(0m, t4.CashOut);
    }
}
