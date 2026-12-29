using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Business.Services;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.Models;

namespace SalesSystem.Tests.G8;

/// <summary>
/// TASK-084 (الموجة 3ب — Stage B) — تخصيصات سند القبض:
/// «المتاح للتخصيص» بعد العكس المُرحَّل (R-20) + استبدال/حذف تخصيص قائم لمسودة + حارس تعديل مبلغ السند.
/// تُختبر الخدمة نفسها فوق <see cref="IUnitOfWork"/> وهمي في الذاكرة (بلا قاعدة بيانات — <c>RULE-N216</c>).
/// </summary>
public class G8CustomerReceiptApplicationTests
{
    // ═══════════════════════════════════════════════
    // 1) المتاح للتخصيص بعد العكس المُرحَّل (R-20)
    // ═══════════════════════════════════════════════

    [Fact]
    public void AddApplication_AfterPostedReceiptAndHalfReversal_AllowsExactlyEffectiveRemaining()
    {
        // فاتورة 10,000 → قبض مرحّل 10,000 → عكس مرحّل 5,000 ⇒ المتاح للتخصيص = 5,000 (لا 0 ولا 10,000)
        var (service, uow) = CreateService();
        var invoice = SeedReversedInvoiceScenario(uow);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 5000m);

        var postedApplied = CustomerReceiptApplicationCalculator.GetPostedApplied(uow, invoice.Id);
        var effectiveRemaining = CustomerReceiptApplicationCalculator.EffectiveRemaining(
            invoice.NetTotal, invoice.PaidAmount, postedApplied);
        Assert.Equal(5000m, effectiveRemaining);

        var result = service.AddApplication(
            draftReceipt.Id,
            new AddReceiptApplicationRequest(draftReceipt.Id, invoice.Id, 5000m));

        Assert.True(result.IsSuccess, result.Error);
        var row = Assert.Single(result.Value!.Applications!);
        Assert.Equal(5000m, row.AppliedAmount);
        Assert.Equal(invoice.Id, row.SalesInvoiceId);
    }

    [Fact]
    public void AddApplication_AfterHalfReversal_RejectsAmountAboveEffectiveRemaining()
    {
        var (service, uow) = CreateService();
        var invoice = SeedReversedInvoiceScenario(uow);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);

        var result = service.AddApplication(
            draftReceipt.Id,
            new AddReceiptApplicationRequest(draftReceipt.Id, invoice.Id, 5000.01m));

        Assert.False(result.IsSuccess);
        Assert.Equal("المبلغ المطبق أكبر من متبقي الفاتورة", result.Error);
        Assert.Empty(draftReceipt.Applications); // لا كتابة عند الرفض
    }

    [Fact]
    public void AddApplication_SubtractsOtherDraftApplicationsOnTheSameInvoice()
    {
        // المتبقي الفعّال 5,000 − تخصيص مسودة جارية لسند آخر 1,000 ⇒ المتاح 4,000
        var (service, uow) = CreateService();
        var invoice = SeedReversedInvoiceScenario(uow);

        var otherDraft = SeedDraftReceipt(uow, id: 3, customerId: 1, amount: 1000m);
        SeedDraftApplication(uow, otherDraft, invoice.Id, 1000m);

        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 4000m);
        var accepted = service.AddApplication(
            draftReceipt.Id,
            new AddReceiptApplicationRequest(draftReceipt.Id, invoice.Id, 4000m));
        Assert.True(accepted.IsSuccess, accepted.Error);

        var secondDraft = SeedDraftReceipt(uow, id: 4, customerId: 1, amount: 4001m);
        var refused = service.AddApplication(
            secondDraft.Id,
            new AddReceiptApplicationRequest(secondDraft.Id, invoice.Id, 4000.01m));

        Assert.False(refused.IsSuccess);
        Assert.Equal("المبلغ المطبق أكبر من متبقي الفاتورة", refused.Error);
    }

    // ═══════════════════════════════════════════════
    // 2) استبدال التخصيص القائم (ReplaceApplicationAsync)
    // ═══════════════════════════════════════════════

    [Fact]
    public void ReplaceApplication_UpdatesAmount_ThenDeletesWhenNewAmountIsZero()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 10000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 4000m);

        var replaced = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 3000m, userId: 1);

        Assert.True(replaced.IsSuccess, replaced.Error);
        var row = Assert.Single(replaced.Value!.Applications!);
        Assert.Equal(3000m, row.AppliedAmount);
        Assert.Equal(invoice.Id, row.SalesInvoiceId);

        var removed = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 0m, userId: 1);

        Assert.True(removed.IsSuccess, removed.Error);
        Assert.Empty(removed.Value!.Applications!);
        var remainingRows = uow.CustomerReceiptApplicationsRepo.ToList();
        Assert.Empty(remainingRows);
    }

    [Fact]
    public void ReplaceApplication_OnPostedReceipt_IsRejected()
    {
        var (service, uow) = CreateService();
        var invoice = SeedReversedInvoiceScenario(uow); // السند 1 مرحّل بتخصيص 10,000

        var result = service.ReplaceApplication(
            receiptId: 1, invoice.Id, 5000m, userId: 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("لا يمكن تعديل تخصيصات سند قبض مرحّل أو ملغي", result.Error);
    }

    [Fact]
    public void ReplaceApplication_AfterHalfReversal_AllowsUpToEffectiveRemaining_ExcludingReplacedRow()
    {
        // المتبقي الفعّال 5,000 · تخصيص المسودة 1,000 مستبدَل (يُستثنى من الحجز) ⇒ المتاح 5,000
        var (service, uow) = CreateService();
        var invoice = SeedReversedInvoiceScenario(uow);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 1000m);

        var accepted = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 5000m, userId: 1);
        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(5000m, Assert.Single(accepted.Value!.Applications!).AppliedAmount);

        // 5,001 > المتاح 5,000 رغم أن المبلغ ≤ مبلغ السند (6,000) ⇒ رفض من حارس متبقي الفاتورة
        var refused = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 5000.01m, userId: 1);
        Assert.False(refused.IsSuccess);
        Assert.Equal("المبلغ المطبق أكبر من متبقي الفاتورة", refused.Error);
    }

    [Fact]
    public void ReplaceApplication_WithNoExistingRow_IsRejected()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 1000m);

        var result = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 500m, userId: 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("لا يوجد تخصيص قائم لهذه الفاتورة على سند القبض", result.Error);
    }

    [Fact]
    public void ReplaceApplication_AboveReceiptAmount_IsRejectedBeforeInvoiceCheck()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 20000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 1000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 900m);

        var result = service.ReplaceApplication(
            draftReceipt.Id, invoice.Id, 1001m, userId: 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("مجموع تخصيصات السند أكبر من مبلغ السند", result.Error);
    }

    // ═══════════════════════════════════════════════
    // 2-ب) UpdateAsync — حارس تخفيض مبلغ السند تحت Σ التخصيصات
    // ═══════════════════════════════════════════════

    [Fact]
    public void UpdateAsync_WhenNewAmountBelowAllocatedTotal_IsRejected_AndEqualAmountPasses()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 1000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 600m);

        var refused = service.Update(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 500m, Notes: null, PaymentMethod: 1),
            userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("إجمالي التخصيص أكبر من مبلغ السند", refused.Error);

        var accepted = service.Update(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 600m, Notes: null, PaymentMethod: 1),
            userId: 1);

        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(600m, accepted.Value!.Amount);
    }

    // ═══════════════════════════════════════════════
    // 3) Minor #1 — تخفيض مبلغ سند قبض مرتبط بتخصيص (UpdateDraftWithApplicationAsync)
    // ═══════════════════════════════════════════════

    [Fact]
    public void UpdateAsync_WithSixThousandAllocation_ReducingToFiveHundred_IsRejected()
    {
        // سند مسودة 6,000 مخصَّص 6,000 على الفاتورة 10 ⇒ UpdateAsync بتخفيض المبلغ إلى 500 يُرفض
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 6000m);

        var refused = service.Update(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 500m, Notes: null, PaymentMethod: 1),
            userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("إجمالي التخصيص أكبر من مبلغ السند", refused.Error);
        Assert.Equal(6000m, uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id).Amount);
        Assert.Equal(6000m, Assert.Single(uow.CustomerReceiptApplicationsRepo.Items).AppliedAmount);
    }

    [Fact]
    public void UpdateDraftWithApplication_ReducingAmountBelowAllocatedTotal_WithSameApplication_IsRejected()
    {
        // سند مسودة 6,000 مخصَّص 6,000 على الفاتورة 10 ⇒ تخفيض المبلغ إلى 500 مع الإبقاء على تخصيص 6,000 مرفوض
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 6000m);

        var refused = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 500m, Notes: null, PaymentMethod: 1),
            linkedInvoiceId: invoice.Id,
            applicationAmount: 6000m,
            userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("مجموع تخصيصات السند أكبر من مبلغ السند", refused.Error);

        // لا تعديل جزئي: السند والتخصيص كما كانا
        Assert.Equal(6000m, uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id).Amount);
        var existing = Assert.Single(uow.CustomerReceiptApplicationsRepo.Items);
        Assert.Equal(6000m, existing.AppliedAmount);
    }

    [Fact]
    public void UpdateDraftWithApplication_ReducingAmountWithReallocation_IsAccepted_AndUnlinkClearsApplication()
    {
        // Minor #1 — تخفيض المبلغ إلى 500 مع إعادة تخصيص إلى 500 (أو فصل التخصيص) لا يصطدم بحارس زائف
        // من التخصيص القديم المحذوف (DeleteRange ثم SaveChanges ثم receipt.Update).
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);
        SeedDraftApplication(uow, draftReceipt, invoice.Id, 6000m);

        var reallocated = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 500m, Notes: null, PaymentMethod: 1),
            linkedInvoiceId: invoice.Id,
            applicationAmount: 500m,
            userId: 1);

        Assert.True(reallocated.IsSuccess, reallocated.Error);
        Assert.Equal(500m, reallocated.Value!.Amount);
        var row = Assert.Single(reallocated.Value.Applications!);
        Assert.Equal(500m, row.AppliedAmount);
        Assert.Equal(invoice.Id, row.SalesInvoiceId);
        Assert.Equal(500m, uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id).Amount);
        Assert.Equal(500m, Assert.Single(uow.CustomerReceiptApplicationsRepo.Items).AppliedAmount);

        // فصل التخصيص (بلا فاتورة) مع المبلغ 500 ⇒ مقبول والتخصيص يُحذف
        var unlinked = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 500m, Notes: null, PaymentMethod: 1),
            linkedInvoiceId: null,
            applicationAmount: null,
            userId: 1);

        Assert.True(unlinked.IsSuccess, unlinked.Error);
        Assert.Empty(unlinked.Value!.Applications!);
        Assert.Empty(uow.CustomerReceiptApplicationsRepo.Items);
    }

    // ═══════════════════════════════════════════════
    // 4) Minor #3 — تغطية Create/UpdateDraftWithApplicationAsync + الطرف الثالث
    // ═══════════════════════════════════════════════

    [Fact]
    public void CreateDraftWithApplication_CreatesReceiptAndApplicationTogether()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);

        var created = service.CreateDraftWithApplication(
            new CreateCustomerReceiptRequest(CustomerId: 1, CashBoxId: 1, Amount: 4000m),
            linkedInvoiceId: invoice.Id,
            applicationAmount: 4000m,
            userId: 1);

        Assert.True(created.IsSuccess, created.Error);
        Assert.Equal(1001, created.Value!.ReceiptNo);
        Assert.Equal(4000m, created.Value.Amount);
        var row = Assert.Single(created.Value.Applications!);
        Assert.Equal(4000m, row.AppliedAmount);
        Assert.Equal(invoice.Id, row.SalesInvoiceId);

        var receipt = Assert.Single(uow.CustomerReceiptsRepo.Items);
        Assert.Equal(InvoiceStatus.Draft, receipt.Status);
        var storedApp = Assert.Single(uow.CustomerReceiptApplicationsRepo.Items);
        Assert.Equal(receipt.Id, storedApp.CustomerReceiptId);
        Assert.Equal(4000m, storedApp.AppliedAmount);
    }

    [Fact]
    public void CreateDraftWithApplication_WhenAllocationRejected_LeavesNoReceiptAndDoesNotConsumeNumber()
    {
        // Minor #3-ب — فشل التخصيص (5,000 > متبقي الفاتورة 1,000) يتراجع بالكامل: لا سند ولا رقم مستهلك
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 1000m);

        var failed = service.CreateDraftWithApplication(
            new CreateCustomerReceiptRequest(CustomerId: 1, CashBoxId: 1, Amount: 5000m),
            linkedInvoiceId: invoice.Id,
            applicationAmount: 5000m,
            userId: 1);

        Assert.False(failed.IsSuccess);
        Assert.Equal("المبلغ المطبق أكبر من متبقي الفاتورة", failed.Error);
        Assert.Empty(uow.CustomerReceiptsRepo.Items);            // لا سند
        Assert.Empty(uow.CustomerReceiptApplicationsRepo.Items); // لا تخصيص

        // الرقم لم يُستهلك: السند التالي الصالح يأخذ 1001 (لا 1002)
        var accepted = service.CreateDraftWithApplication(
            new CreateCustomerReceiptRequest(CustomerId: 1, CashBoxId: 1, Amount: 1000m),
            linkedInvoiceId: invoice.Id,
            applicationAmount: 1000m,
            userId: 1);

        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(1001, accepted.Value!.ReceiptNo);
        Assert.Single(uow.CustomerReceiptsRepo.Items);
    }

    [Fact]
    public void UpdateDraftWithApplication_ChangingAmountAndInvoice_ReplacesApplicationAtomically()
    {
        // Minor #3-ج — تعديل السند وتخصيصه معاً (مبلغ 6,000/فاتورة 10 → 7,000/فاتورة 11) ذرّي
        var (service, uow) = CreateService();
        var invoice10 = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var invoice11 = SeedPostedInvoice(uow, id: 11, customerId: 1, total: 10000m);
        var invoice12 = SeedPostedInvoice(uow, id: 12, customerId: 1, total: 500m);
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 6000m);
        SeedDraftApplication(uow, draftReceipt, invoice10.Id, 6000m);

        var moved = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 7000m, Notes: "تعديل", PaymentMethod: 1),
            linkedInvoiceId: invoice11.Id,
            applicationAmount: 7000m,
            userId: 1);

        Assert.True(moved.IsSuccess, moved.Error);
        Assert.Equal(7000m, moved.Value!.Amount);
        var movedRow = Assert.Single(moved.Value.Applications!);
        Assert.Equal(invoice11.Id, movedRow.SalesInvoiceId);
        Assert.Equal(7000m, movedRow.AppliedAmount);
        var storedAfterMove = Assert.Single(uow.CustomerReceiptApplicationsRepo.Items);
        Assert.Equal(invoice11.Id, storedAfterMove.SalesInvoiceId);
        Assert.Equal(7000m, storedAfterMove.AppliedAmount);

        // رفض التخصيص (الفاتورة 12 متبقيها 500 فقط) لا يترك تعديلاً جزئياً على السند أو التخصيص
        var refused = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(CashBoxId: 1, Amount: 7000m, Notes: null, PaymentMethod: 1),
            linkedInvoiceId: invoice12.Id,
            applicationAmount: 7000m,
            userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("المبلغ المطبق أكبر من متبقي الفاتورة", refused.Error);
        var afterRefusal = uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id);
        Assert.Equal(7000m, afterRefusal.Amount);
        Assert.Equal("تعديل", afterRefusal.Notes);
        var storedAfterRefusal = Assert.Single(uow.CustomerReceiptApplicationsRepo.Items);
        Assert.Equal(invoice11.Id, storedAfterRefusal.SalesInvoiceId);
        Assert.Equal(7000m, storedAfterRefusal.AppliedAmount);
    }

    [Fact]
    public void UpdateDraftWithApplication_ThirdParty_NullClears_AndInvalidKindIsRejected()
    {
        // Minor #3-د — الطرف الثالث: null يمسح · النوع غير الصالح (3) يُرفض بنفس نص BLL/Mock/Direct
        var (service, uow) = CreateService();
        var draftReceipt = SeedDraftReceipt(uow, id: 2, customerId: 1, amount: 1000m);

        var withThirdParty = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(
                CashBoxId: 1, Amount: 1000m, Notes: null, PaymentMethod: 1,
                ThirdPartyId: 1, ThirdPartyKind: 1),
            linkedInvoiceId: null,
            applicationAmount: null,
            userId: 1);

        Assert.True(withThirdParty.IsSuccess, withThirdParty.Error);
        Assert.Equal(1, withThirdParty.Value!.ThirdPartyId);
        Assert.Equal((byte)1, withThirdParty.Value.ThirdPartyKind);

        var invalidKind = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(
                CashBoxId: 1, Amount: 1000m, Notes: null, PaymentMethod: 1,
                ThirdPartyId: 1, ThirdPartyKind: 3),
            linkedInvoiceId: null,
            applicationAmount: null,
            userId: 1);

        Assert.False(invalidKind.IsSuccess);
        Assert.Equal("الطرف الثالث غير موجود.", invalidKind.Error);
        Assert.Equal((byte)1, uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id).ThirdPartyKind);

        var cleared = service.UpdateDraftWithApplication(
            draftReceipt.Id,
            new UpdateCustomerReceiptRequest(
                CashBoxId: 1, Amount: 1000m, Notes: null, PaymentMethod: 1,
                ThirdPartyId: null, ThirdPartyKind: null),
            linkedInvoiceId: null,
            applicationAmount: null,
            userId: 1);

        Assert.True(cleared.IsSuccess, cleared.Error);
        Assert.Null(cleared.Value!.ThirdPartyId);
        Assert.Null(cleared.Value.ThirdPartyKind);
        Assert.Null(uow.CustomerReceiptsRepo.Items.Single(r => r.Id == draftReceipt.Id).ThirdPartyId);

        // الإنشاء كذلك يرفض النوع غير الصالح
        var invalidCreate = service.CreateDraftWithApplication(
            new CreateCustomerReceiptRequest(
                CustomerId: 1, CashBoxId: 1, Amount: 1000m,
                ThirdPartyId: 1, ThirdPartyKind: 3),
            linkedInvoiceId: null,
            applicationAmount: null,
            userId: 1);

        Assert.False(invalidCreate.IsSuccess);
        Assert.Equal("الطرف الثالث غير موجود.", invalidCreate.Error);
        Assert.Single(uow.CustomerReceiptsRepo.Items); // لم يُضف سند جديد عند الرفض
    }

    // ═══════════════════════════════════════════════
    // Seed + Fakes
    // ═══════════════════════════════════════════════

    private static (CustomerReceiptService Service, InMemoryUnitOfWork Uow) CreateService()
    {
        var sequences = new SequentialNumbers();
        var uow = new InMemoryUnitOfWork(sequences);
        var cashBox = CashBox.Create("الصندوق الرئيسي");
        SetId(cashBox, 1);
        uow.CashBoxesRepo.Items.Add(cashBox);
        var customer = Customer.Create("عميل نقدي");
        SetId(customer, 1);
        uow.CustomersRepo.Items.Add(customer);
        return (new CustomerReceiptService(uow, sequences, NullLogger<CustomerReceiptService>.Instance), uow);
    }

    private static SalesInvoice SeedPostedInvoice(InMemoryUnitOfWork uow, int id, int customerId, decimal total)
    {
        var invoice = SalesInvoice.Create(warehouseId: 1, invoiceNo: 1001, customerId: customerId);
        invoice.AddItem(SalesInvoiceLine.Create(productId: 1, productUnitId: 1, quantity: 1m, unitPrice: total));
        invoice.Post();
        SetId(invoice, id);
        uow.SalesInvoicesRepo.Items.Add(invoice);
        return invoice;
    }

    private static CustomerReceipt SeedDraftReceipt(InMemoryUnitOfWork uow, int id, int customerId, decimal amount)
    {
        var receipt = CustomerReceipt.Create(
            receiptNo: 1000 + id,
            receiptDate: new DateTime(2026, 12, 28),
            customerId: customerId,
            cashBoxId: 1,
            amount: amount);
        SetId(receipt, id);
        uow.CustomerReceiptsRepo.Items.Add(receipt);
        return receipt;
    }

    private static CustomerReceiptApplication SeedDraftApplication(
        InMemoryUnitOfWork uow, CustomerReceipt draftReceipt, int salesInvoiceId, decimal amount)
    {
        var application = CustomerReceiptApplication.Create(draftReceipt.Id, salesInvoiceId, amount);
        SetId(application, uow.CustomerReceiptApplicationsRepo.Items.Count + 1);
        LinkApplicationToReceipt(application, draftReceipt);
        draftReceipt.AddApplication(application);
        uow.CustomerReceiptApplicationsRepo.Items.Add(application);
        return application;
    }

    /// <summary>
    /// السيناريو المرجعي للمالك: فاتورة 10,000 مُرحَّلة · قبض مرحّل 10,000 مخصَّص عليها ·
    /// عكس مرحّل 5,000 على الفاتورة نفسها ⇒ المتبقي الفعّال 5,000.
    /// </summary>
    private static SalesInvoice SeedReversedInvoiceScenario(InMemoryUnitOfWork uow)
    {
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);

        var postedReceipt = SeedDraftReceipt(uow, id: 1, customerId: 1, amount: 10000m);
        SeedDraftApplication(uow, postedReceipt, invoice.Id, 10000m);
        postedReceipt.Post();

        var reversal = CashReversal.Create(
            documentNo: 3001,
            direction: CashReversalDirection.CustomerReceiptReversal,
            originalDocumentId: postedReceipt.Id,
            partyId: 1,
            amount: 5000m,
            cashBoxId: 1,
            originalInvoiceId: invoice.Id);
        reversal.Post();
        uow.CashReversalsRepo.Items.Add(reversal);

        return invoice;
    }

    private static void SetId(Entity entity, int id)
        => typeof(Entity)
            .GetField("<Id>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(entity, id);

    private static readonly FieldInfo ApplicationsField = typeof(CustomerReceipt)
        .GetField("_applications", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private static readonly FieldInfo ReceiptNavigationField = typeof(CustomerReceiptApplication)
        .GetField("<CustomerReceipt>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private static void LinkApplicationToReceipt(CustomerReceiptApplication application, CustomerReceipt receipt)
        => ReceiptNavigationField.SetValue(application, receipt);

    /// <summary>
    /// محاكاة EF fixup: تُزامن <c>CustomerReceipt._applications</c> مع مستودع التخصيصات
    /// (الاستبدال/الحذف في الخدمة يمرّ عبر المستودع لا عبر الـnavigation).
    /// </summary>
    private static void SyncReceiptApplications(InMemoryUnitOfWork uow)
    {
        var applications = uow.CustomerReceiptApplicationsRepo.Items;
        foreach (var receipt in uow.CustomerReceiptsRepo.Items)
        {
            var list = (List<CustomerReceiptApplication>)ApplicationsField.GetValue(receipt)!;
            list.Clear();
            foreach (var application in applications.Where(a => a.CustomerReceiptId == receipt.Id))
            {
                ReceiptNavigationField.SetValue(application, receipt);
                list.Add(application);
            }
        }
    }

    // ═══════════════════════════════════════════════
    // Fake IUnitOfWork / IGenericRepository<T> (نطاق الاختبار فقط)
    // ═══════════════════════════════════════════════

    private sealed class SequentialNumbers : IDocumentSequenceService
    {
        private int _next = 1001;

        /// <summary>حالة التسلسل الحالية — للتراجع مع المعاملة في المحاكاة (RULE-N213).</summary>
        public int CurrentNext => _next;

        public void RestoreNext(int next) => _next = next;

        public Result<int> PeekNext(string key)
            => Result<int>.Success(_next);

        public Result<int> Reserve(string key, int? requestedNumber)
        {
            if (requestedNumber.HasValue && requestedNumber.Value <= 0)
                return Result<int>.Failure("رقم المستند يجب أن يكون أكبر من الصفر");

            var chosen = requestedNumber ?? _next;
            _next = Math.Max(_next, chosen + 1);
            return Result<int>.Success(chosen);
        }

        public Result<List<SalesSystem.DTO.DocumentSequenceDto>> GetAll()
            => throw new NotSupportedException();

        public Result<SalesSystem.DTO.DocumentSequenceDto> UpdateSequence(int id, int nextNumber)
            => throw new NotSupportedException();
    }

    private sealed class FakeRepository<T> : IGenericRepository<T> where T : Entity
    {
        private readonly Action? _onChanged;

        public FakeRepository(Action? onChanged = null)
        {
            _onChanged = onChanged;
        }

        public List<T> Items { get; } = new();

        public T Add(T entity)
        {
            if (entity.Id == 0)
                SetId(entity, Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1);
            Items.Add(entity);
            _onChanged?.Invoke();
            return entity;
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities.ToList())
                Items.Remove(entity);
            _onChanged?.Invoke();
        }

        public T? FirstOrDefault(
            Expression<Func<T, bool>> predicate, params string[] includePaths)
            => Items.FirstOrDefault(predicate.Compile());

        public T? FirstOrDefaultIgnoreFilters(
            Expression<Func<T, bool>> predicate, params string[] includePaths)
            => Items.FirstOrDefault(predicate.Compile());

        public List<T> ToList(params string[] includePaths)
            => Items.ToList();

        public List<T> ToList(
            Expression<Func<T, bool>>? predicate,
            Func<IQueryable<T>, IQueryable<T>>? queryConfig = null,
            bool ignoreQueryFilters = false,
            params string[] includePaths)
            => predicate is null ? Items.ToList() : Items.Where(predicate.Compile()).ToList();

        public List<T> ToListIgnoreFilters(params string[] includePaths)
            => Items.ToList();

        public bool Any(Expression<Func<T, bool>> predicate)
            => Items.Any(predicate.Compile());

        public bool AnyIgnoreFilters(Expression<Func<T, bool>> predicate)
            => Items.Any(predicate.Compile());

        public int Count(Expression<Func<T, bool>>? predicate = null)
            => predicate is null ? Items.Count : Items.Count(predicate.Compile());

        public int CountIgnoreFilters(Expression<Func<T, bool>>? predicate = null)
            => predicate is null ? Items.Count : Items.Count(predicate.Compile());

        public T? GetById(int id)
            => Items.FirstOrDefault(x => x.Id == id);

        public IReadOnlyList<T> GetAll()
            => Items.ToList();

        public void Update(T entity) { }

        public void SoftDelete(int id) => throw new NotSupportedException();

        public void HardDelete(int id) => throw new NotSupportedException();

        public IQueryable<T> Query() => Items.AsQueryable();

        public (List<T> Items, int TotalCount) GetPaged(
            Expression<Func<T, bool>>? predicate,
            Func<IQueryable<T>, IQueryable<T>>? orderConfig,
            int page,
            int pageSize,
            bool ignoreQueryFilters = false,
            params string[] includePaths)
            => throw new NotSupportedException();
    }

    private sealed class InMemoryUnitOfWork : IUnitOfWork
    {
        private readonly SequentialNumbers _sequences;

        public InMemoryUnitOfWork(SequentialNumbers sequences)
        {
            _sequences = sequences;
            CustomerReceiptApplicationsRepo = new FakeRepository<CustomerReceiptApplication>(
                () => SyncReceiptApplications(this));
        }

        public FakeRepository<CustomerReceipt> CustomerReceiptsRepo { get; } = new();
        public FakeRepository<CustomerReceiptApplication> CustomerReceiptApplicationsRepo { get; }
        public FakeRepository<SalesInvoice> SalesInvoicesRepo { get; } = new();
        public FakeRepository<CashReversal> CashReversalsRepo { get; } = new();
        public FakeRepository<CashBox> CashBoxesRepo { get; } = new();
        public FakeRepository<Customer> CustomersRepo { get; } = new();

        IGenericRepository<CustomerReceipt> IUnitOfWork.CustomerReceipts => CustomerReceiptsRepo;
        IGenericRepository<CustomerReceiptApplication> IUnitOfWork.CustomerReceiptApplications => CustomerReceiptApplicationsRepo;
        IGenericRepository<SalesInvoice> IUnitOfWork.SalesInvoices => SalesInvoicesRepo;
        IGenericRepository<CashReversal> IUnitOfWork.CashReversals => CashReversalsRepo;
        IGenericRepository<CashBox> IUnitOfWork.CashBoxes => CashBoxesRepo;
        IGenericRepository<Customer> IUnitOfWork.Customers => CustomersRepo;

        // بقية المستودعات غير مستهلكة في هذه الاختبارات
        IGenericRepository<User> IUnitOfWork.Users => throw new NotSupportedException();
        IGenericRepository<Unit> IUnitOfWork.Units => throw new NotSupportedException();
        IGenericRepository<Product> IUnitOfWork.Products => throw new NotSupportedException();
        IGenericRepository<Warehouse> IUnitOfWork.Warehouses => throw new NotSupportedException();
        IGenericRepository<Supplier> IUnitOfWork.Suppliers => throw new NotSupportedException();
        IGenericRepository<DocumentSequence> IUnitOfWork.DocumentSequences => throw new NotSupportedException();
        IGenericRepository<WarehouseStock> IUnitOfWork.WarehouseStocks => throw new NotSupportedException();
        IGenericRepository<PurchaseInvoice> IUnitOfWork.PurchaseInvoices => throw new NotSupportedException();
        IGenericRepository<SalesReturn> IUnitOfWork.SalesReturns => throw new NotSupportedException();
        IGenericRepository<PurchaseReturn> IUnitOfWork.PurchaseReturns => throw new NotSupportedException();
        IGenericRepository<SupplierPayment> IUnitOfWork.SupplierPayments => throw new NotSupportedException();
        ISystemLogRepository IUnitOfWork.SystemLogs => throw new NotSupportedException();
        IGenericRepository<SalesInvoiceLine> IUnitOfWork.SalesInvoiceLines => throw new NotSupportedException();
        IGenericRepository<PurchaseInvoiceLine> IUnitOfWork.PurchaseInvoiceLines => throw new NotSupportedException();
        IGenericRepository<ProductUnit> IUnitOfWork.ProductUnits => throw new NotSupportedException();
        IGenericRepository<SystemSetting> IUnitOfWork.SystemSettings => throw new NotSupportedException();
        IGenericRepository<InventoryBatch> IUnitOfWork.InventoryBatches => throw new NotSupportedException();
        IAuditLogRepository IUnitOfWork.AuditLogs => throw new NotSupportedException();
        IGenericRepository<ProductCategory> IUnitOfWork.ProductCategories => throw new NotSupportedException();
        IGenericRepository<InventoryAdjustment> IUnitOfWork.InventoryAdjustments => throw new NotSupportedException();
        IGenericRepository<InventoryAdjustmentLine> IUnitOfWork.InventoryAdjustmentLines => throw new NotSupportedException();
        IGenericRepository<Expense> IUnitOfWork.Expenses => throw new NotSupportedException();
        IGenericRepository<SupplierPaymentApplication> IUnitOfWork.SupplierPaymentApplications => throw new NotSupportedException();
        IGenericRepository<CompanySettings> IUnitOfWork.CompanySettings => throw new NotSupportedException();
        IGenericRepository<InventoryTransaction> IUnitOfWork.InventoryTransactions => throw new NotSupportedException();
        IGenericRepository<InventoryTransactionLine> IUnitOfWork.InventoryTransactionLines => throw new NotSupportedException();

        /// <summary>
        /// محاكاة EF save: التخصيصات المُضافة عبر الـnavigation (<c>CustomerReceipt.AddApplication</c>)
        /// تُحفظ كصفوف في المستودع ثم تُعاد مزامنة الـnavigation (نفس fixup الحقيقي).
        /// </summary>
        public int SaveChanges()
        {
            foreach (var receipt in CustomerReceiptsRepo.Items.ToList())
            {
                var navApps = ((List<CustomerReceiptApplication>)ApplicationsField.GetValue(receipt)!).ToList();
                foreach (var application in navApps)
                {
                    if (!CustomerReceiptApplicationsRepo.Items.Contains(application))
                        CustomerReceiptApplicationsRepo.Add(application);
                }
            }

            SyncReceiptApplications(this);
            return 0;
        }

        public IDbContextTransaction BeginTransaction()
            => throw new NotSupportedException();

        public T Execute<T>(Func<T> operation)
            => operation();

        public void ExecuteTransaction(Action operation)
            => operation();

        /// <summary>
        /// محاكاة معاملة RULE-N213: أي <see cref="Result"/> فاشل أو استثناء يتراجع بالكامل
        /// (المستودعات + تسلسل أرقام المستندات) — لا كتابة جزئية ولا رقم مستهلك عند الفشل.
        /// </summary>
        public TResult ExecuteTransaction<TResult>(Func<TResult> operation)
        {
            var snapshot = TakeSnapshot();
            try
            {
                var result = operation();
                if (result is Result r && !r.IsSuccess)
                    Restore(snapshot);
                return result;
            }
            catch
            {
                Restore(snapshot);
                throw;
            }
        }

        private sealed record Snapshot(
            List<CustomerReceipt> Receipts,
            List<CustomerReceiptApplication> Applications,
            List<SalesInvoice> Invoices,
            List<CashReversal> Reversals,
            List<CashBox> CashBoxes,
            List<Customer> Customers,
            int NextSequence);

        private Snapshot TakeSnapshot() => new(
            CustomerReceiptsRepo.Items.ToList(),
            CustomerReceiptApplicationsRepo.Items.ToList(),
            SalesInvoicesRepo.Items.ToList(),
            CashReversalsRepo.Items.ToList(),
            CashBoxesRepo.Items.ToList(),
            CustomersRepo.Items.ToList(),
            _sequences.CurrentNext);

        private void Restore(Snapshot snapshot)
        {
            static void Reset<T>(List<T> target, List<T> source)
            {
                target.Clear();
                target.AddRange(source);
            }

            Reset(CustomerReceiptsRepo.Items, snapshot.Receipts);
            Reset(CustomerReceiptApplicationsRepo.Items, snapshot.Applications);
            Reset(SalesInvoicesRepo.Items, snapshot.Invoices);
            Reset(CashReversalsRepo.Items, snapshot.Reversals);
            Reset(CashBoxesRepo.Items, snapshot.CashBoxes);
            Reset(CustomersRepo.Items, snapshot.Customers);
            _sequences.RestoreNext(snapshot.NextSequence);
        }
    }
}
