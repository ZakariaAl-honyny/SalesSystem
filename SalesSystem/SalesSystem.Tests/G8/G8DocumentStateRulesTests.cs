using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Models;

namespace SalesSystem.Tests.G8;

/// <summary>
/// G8 (الموجة 5أ) — قواعد حالات المستندات في الكيانات (سند قبض · سند صرف · مصروف).
///
/// ملاحظة شفافية: قاعدة «لا إلغاء للمُرحَّل» تُفرض في <b>الخدمات</b>
/// (ExpenseService.CancelAsync/DeleteAsync · CustomerReceiptService.CancelAsync · SupplierPaymentService.CancelAsync)،
/// واختبارها الآلي يحتاج قاعدة بيانات + IUnitOfWork (غير متاحة لمشروع الاختبار بلا EF InMemory)
/// ⇒ تُغطّى يدوياً في قائمة اختبار G8. الكيانات هنا لا تزال تسمح Cancel() من Posted (سلوك مقصود بالتصميم)
/// وهذا الاختبار يوثّق الحدّ الفاصل بين الكيان والخدمة.
/// </summary>
public class G8DocumentStateRulesTests
{
    private static CustomerReceipt CreateReceipt()
        => CustomerReceipt.Create(
            receiptNo: 1,
            receiptDate: new DateTime(2026, 12, 27),
            customerId: 1,
            cashBoxId: 1,
            amount: 100m);

    private static SupplierPayment CreatePayment()
        => SupplierPayment.Create(
            paymentNo: 1,
            supplierId: 1,
            amount: 100m,
            paymentMethod: PaymentMethod.Cash);

    private static Expense CreateExpense()
        => Expense.Create(
            expenseNo: 1,
            expenseDate: new DateTime(2026, 12, 27),
            cashBoxId: 1,
            amount: 50m,
            notes: "بيان اختبار");

    [Fact]
    public void CustomerReceipt_Post_FromDraft_SetsPosted()
    {
        var receipt = CreateReceipt();

        receipt.Post();

        Assert.Equal(InvoiceStatus.Posted, receipt.Status);
    }

    [Fact]
    public void CustomerReceipt_Post_FromPosted_ThrowsDomainException()
    {
        var receipt = CreateReceipt();
        receipt.Post();

        var ex = Assert.Throws<DomainException>(() => receipt.Post());
        Assert.Equal("فقط السندات المسودة يمكن ترحيلها.", ex.Message);
    }

    [Fact]
    public void CustomerReceipt_Cancel_FromCancelled_ThrowsAlreadyCancelled()
    {
        var receipt = CreateReceipt();
        receipt.Cancel();

        var ex = Assert.Throws<DomainException>(() => receipt.Cancel());
        Assert.Equal("السند ملغي بالفعل.", ex.Message);
    }

    [Fact]
    public void CustomerReceipt_Cancel_FromPosted_OnEntityStillAllowed_RuleEnforcedInService()
    {
        // الكيان يسمح Cancel من Posted — حارس «لا يمكن إلغاء سند قبض مُرحَّل» في CustomerReceiptService.CancelAsync
        var receipt = CreateReceipt();
        receipt.Post();

        receipt.Cancel();

        Assert.Equal(InvoiceStatus.Cancelled, receipt.Status);
    }

    [Fact]
    public void SupplierPayment_Post_FromDraft_SetsPosted()
    {
        var payment = CreatePayment();

        payment.Post();

        Assert.Equal(InvoiceStatus.Posted, payment.Status);
    }

    [Fact]
    public void SupplierPayment_Cancel_FromCancelled_ThrowsAlreadyCancelled()
    {
        var payment = CreatePayment();
        payment.Cancel();

        var ex = Assert.Throws<DomainException>(() => payment.Cancel());
        Assert.Equal("سند الصرف ملغي بالفعل.", ex.Message);
    }

    [Fact]
    public void SupplierPayment_Cancel_FromPosted_OnEntityStillAllowed_RuleEnforcedInService()
    {
        // الكيان يسمح Cancel من Posted — حارس «لا يمكن إلغاء سند صرف مُرحَّل» في SupplierPaymentService.CancelAsync
        var payment = CreatePayment();
        payment.Post();

        payment.Cancel();

        Assert.Equal(InvoiceStatus.Cancelled, payment.Status);
    }

    [Fact]
    public void Expense_Post_FromDraft_SetsPosted()
    {
        var expense = CreateExpense();

        expense.Post();

        Assert.Equal(InvoiceStatus.Posted, expense.Status);
    }

    [Fact]
    public void Expense_Cancel_FromCancelled_ThrowsAlreadyCancelled()
    {
        var expense = CreateExpense();
        expense.Cancel();

        var ex = Assert.Throws<DomainException>(() => expense.Cancel());
        Assert.Equal("المصروف ملغي بالفعل.", ex.Message);
    }

    [Fact]
    public void Expense_Update_WhenPosted_ThrowsCannotEditPosted()
    {
        var expense = CreateExpense();
        expense.Post();

        var ex = Assert.Throws<DomainException>(() =>
            expense.Update(new DateTime(2026, 12, 27), 1, 60m, null));
        Assert.Equal("لا يمكن تعديل مصروف بعد ترحيله.", ex.Message);
    }
}
