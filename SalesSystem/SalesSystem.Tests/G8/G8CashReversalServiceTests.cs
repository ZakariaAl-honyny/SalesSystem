using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Extensions.Logging.Abstractions;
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
/// TASK-084 (Stage B) — اختبارات خدمة سند العكس النقدي (<see cref="CashReversalService"/>):
/// قبول/رفض المبلغ (المتبقي القابل للعكس من الأصل · سقف المخصّص على الفاتورة R-20) ·
/// استثناء المسودة الجارية من Σ عند التعديل · رفض عكس المسودة/الملغي/السند العاكس ·
/// حرس Post/Cancel (RULE-N263) · تكرار رقم السند · اتجاه عكس سند الصرف (T4).
/// تُختبر الخدمة نفسها فوق <see cref="IUnitOfWork"/> وهمي في الذاكرة (بلا قاعدة بيانات — <c>RULE-N216</c>).
/// </summary>
public class G8CashReversalServiceTests
{
    private static readonly DateOnly ReversalDate = new(2026, 12, 28);

    // ═══════════════════════════════════════════════
    // 1) المبلغ: القبول ≤ المتبقي القابل للعكس · الرفض فوقه
    // ═══════════════════════════════════════════════

    [Fact]
    public void Create_UpToRemaining_IsAccepted_AndAboveRemaining_IsRejected()
    {
        // قبض مرحّل 10,000 مخصَّص بالكامل على الفاتورة 10 ⇒ عكس 4,000 مقبول · 6,000.01 مرفوض بالمتبقي 6,000.00
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var accepted = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice.Id), userId: 1);

        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(4000m, accepted.Value!.Amount);
        Assert.Equal((byte)CashReversalDirection.CustomerReceiptReversal, accepted.Value.Direction);
        Assert.Equal((byte)InvoiceStatus.Draft, accepted.Value.Status);

        var refused = service.Create(
            CustomerReversalRequest(receipt.Id, 6000.01m, originalInvoiceId: invoice.Id), userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: 6,000.00).", refused.Error);
        Assert.Single(uow.CashReversalsRepo.Items); // لا كتابة عند الرفض
    }

    [Fact]
    public void Create_ExactOriginalAmount_IsAccepted_AndAboveOriginal_IsRejected()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var above = service.Create(
            CustomerReversalRequest(receipt.Id, 10000.01m, originalInvoiceId: invoice.Id), userId: 1);

        Assert.False(above.IsSuccess);
        Assert.Equal("المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: 10,000.00).", above.Error);

        var exact = service.Create(
            CustomerReversalRequest(receipt.Id, 10000m, originalInvoiceId: invoice.Id), userId: 1);

        Assert.True(exact.IsSuccess, exact.Error);
        Assert.Equal(10000m, exact.Value!.Amount);
    }

    [Fact]
    public void Create_IgnoresCancelledReversals_InReversibleRemaining()
    {
        // Minor #4 — الفلتر العام لـCashReversal (Status != Cancelled) في CashReversalConfiguration:
        // أصل 10,000 · عكس ملغى 4,000 لا يُحتسب · عكس مسودة 2,000 يُحتسب ⇒ المتبقي 8,000 (لا 4,000 ولا 10,000)
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var cancelled = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(cancelled.IsSuccess, cancelled.Error);
        var cancelResult = service.Cancel(cancelled.Value!.Id, userId: 1);
        Assert.True(cancelResult.IsSuccess, cancelResult.Error);

        var draft = service.Create(
            CustomerReversalRequest(receipt.Id, 2000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(draft.IsSuccess, draft.Error);

        // لو حُسب الملغى 4,000 لصار المتبقي 4,000 ورُفض 8,000.01 بمتبقٍّ أصغر — والرسالة تُظهر 8,000.00
        var aboveRemaining = service.Create(
            CustomerReversalRequest(receipt.Id, 8000.01m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.False(aboveRemaining.IsSuccess);
        Assert.Equal("المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: 8,000.00).", aboveRemaining.Error);

        var accepted = service.Create(
            CustomerReversalRequest(receipt.Id, 8000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(8000m, accepted.Value!.Amount);
        Assert.Equal(3, uow.CashReversalsRepo.Items.Count); // الملغى يبقى في الجدول (لا حذف نهائي) لكنه لا يُحتسب
    }

    // ═══════════════════════════════════════════════
    // 2) R-20: سقف المخصّص على الفاتورة (مع فاتورة · بلا فاتورة)
    // ═══════════════════════════════════════════════

    [Fact]
    public void Create_AboveInvoiceReversibleCap_IsRejected_AndAtCapIsAccepted()
    {
        // قبض 10,000 مخصَّص على فاتورتين: الفاتورة 10 = 6,000 والفاتورة 11 = 4,000
        var (service, uow) = CreateService();
        var invoice10 = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 6000m);
        var invoice11 = SeedPostedInvoice(uow, id: 11, customerId: 1, total: 4000m);
        var receipt = SeedPostedReceipt(
            uow, id: 1, customerId: 1, amount: 10000m, (invoice10.Id, 6000m), (invoice11.Id, 4000m));

        var aboveCap = service.Create(
            CustomerReversalRequest(receipt.Id, 6000.01m, originalInvoiceId: invoice10.Id), userId: 1);
        Assert.False(aboveCap.IsSuccess);
        Assert.Equal("المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: 6,000.00).", aboveCap.Error);

        var atCap = service.Create(
            CustomerReversalRequest(receipt.Id, 6000m, originalInvoiceId: invoice10.Id), userId: 1);
        Assert.True(atCap.IsSuccess, atCap.Error);
        Assert.Equal(invoice10.Id, atCap.Value!.OriginalInvoiceId);

        // بعد استهلاك سقف الفاتورة 10 ♦ أي مبلغ إضافي عليها مرفوض بسقف 0.00 (رغم بواقي الأصل)
        var exhausted = service.Create(
            CustomerReversalRequest(receipt.Id, 0.01m, originalInvoiceId: invoice10.Id), userId: 1);
        Assert.False(exhausted.IsSuccess);
        Assert.Equal("المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: 0.00).", exhausted.Error);

        // استهلاك بقيّة الأصل بالضبط على الفاتورة 11 (4,000 ≤ سقفها 4,000) مقبول
        var secondInvoice = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice11.Id), userId: 1);
        Assert.True(secondInvoice.IsSuccess, secondInvoice.Error);
        Assert.Equal(2, uow.CashReversalsRepo.Items.Count);
    }

    [Fact]
    public void Create_WhenReceiptHasAllocations_RequiresInvoice_AndRejectsWrongInvoice()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var missingInvoice = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m), userId: 1);
        Assert.False(missingInvoice.IsSuccess);
        Assert.Equal("يرجى اختيار الفاتورة المرتبطة بالسند الأصلي.", missingInvoice.Error);

        var wrongInvoice = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m, originalInvoiceId: 99), userId: 1);
        Assert.False(wrongInvoice.IsSuccess);
        Assert.Equal("الفاتورة المرتبطة بالسند الأصلي غير صالحة.", wrongInvoice.Error);
        Assert.Empty(uow.CashReversalsRepo.Items);
    }

    // ═══════════════════════════════════════════════
    // 3) استثناء المسودة الجارية من Σ عند التعديل (لا تُحسب مرتين)
    // ═══════════════════════════════════════════════

    [Fact]
    public void Update_ExcludesTheDraftBeingEdited_FromReversedTotal()
    {
        // عكس مُرحَّل 4,000 + مسودة جارية 4,000 ⇒ عند تعديل المسودة يُستثنى مبلغها القديم من Σ
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var posted = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(posted.IsSuccess, posted.Error);
        var postedResult = service.Post(posted.Value!.Id, userId: 1);
        Assert.True(postedResult.IsSuccess, postedResult.Error);

        var draft = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(draft.IsSuccess, draft.Error);

        // لو حُسبت المسودة على نفسها لكان المتبقي 2,000 ورُفض التعديل إلى 6,000 — لكنه يُستثنى فيُقبل بالضبط
        var accepted = service.Update(
            draft.Value!.Id,
            UpdateReversalRequest(receipt.Id, 6000m, originalInvoiceId: invoice.Id),
            userId: 1);

        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal(6000m, accepted.Value!.Amount);
        Assert.Equal(InvoiceStatus.Draft, uow.CashReversalsRepo.Items.Single(r => r.Id == draft.Value.Id).Status);

        var refused = service.Update(
            draft.Value.Id,
            UpdateReversalRequest(receipt.Id, 6000.01m, originalInvoiceId: invoice.Id),
            userId: 1);

        Assert.False(refused.IsSuccess);
        Assert.Equal("المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: 6,000.00).", refused.Error);
    }

    // ═══════════════════════════════════════════════
    // 4) المستند الأصلي: مسودة / ملغي / سند عاكس / غير موجود
    // ═══════════════════════════════════════════════

    [Fact]
    public void Create_ReversingDraftOriginal_IsRejected()
    {
        var (service, uow) = CreateService();
        var receipt = SeedDraftReceipt(uow, id: 1, customerId: 1, amount: 10000m);

        var result = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m), userId: 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("لا يمكن عكس مستند غير مُرحَّل — العكس يكون للمستندات المُرحَّلة فقط.", result.Error);
        Assert.Empty(uow.CashReversalsRepo.Items);
    }

    [Fact]
    public void Create_ReversingCancelledOriginal_IsRejected()
    {
        var (service, uow) = CreateService();
        var receipt = SeedDraftReceipt(uow, id: 1, customerId: 1, amount: 10000m);
        receipt.Cancel();

        var result = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m), userId: 1);

        Assert.False(result.IsSuccess);
        Assert.Equal("لا يمكن عكس مستند ملغي.", result.Error);
        Assert.Empty(uow.CashReversalsRepo.Items);
    }

    [Fact]
    public void Create_ReversingAReversalDocument_IsRejected_AndUnknownOriginalIsNotFound()
    {
        var (service, uow) = CreateService();
        var invoice = SeedPostedInvoice(uow, id: 10, customerId: 1, total: 10000m);
        var receipt = SeedPostedReceipt(uow, id: 10, customerId: 1, amount: 10000m, (invoice.Id, 10000m));

        var existing = service.Create(
            CustomerReversalRequest(receipt.Id, 4000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.True(existing.IsSuccess, existing.Error);
        var reversalId = existing.Value!.Id; // المستند العاكس (رقم مستقل عن رقم سند القبض 10)

        var reverseReversal = service.Create(
            CustomerReversalRequest(reversalId, 1000m, originalInvoiceId: invoice.Id), userId: 1);
        Assert.False(reverseReversal.IsSuccess);
        Assert.Equal("لا يمكن عكس مستند عاكس — العكس يكون للسندات الأصلية فقط.", reverseReversal.Error);

        var unknown = service.Create(
            CustomerReversalRequest(999, 1000m), userId: 1);
        Assert.False(unknown.IsSuccess);
        Assert.Equal("المستند الأصلي غير موجود", unknown.Error);
        Assert.Single(uow.CashReversalsRepo.Items);
    }

    // ═══════════════════════════════════════════════
    // 5) Post · Cancel — RULE-N263 (المُرحَّل يُعكس لا يُلغى)
    // ═══════════════════════════════════════════════

    [Fact]
    public void Post_OnlyDraftIsAllowed_AndDraftPosts()
    {
        var (service, uow) = CreateService();
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m);

        var draft = service.Create(
            CustomerReversalRequest(receipt.Id, 3000m), userId: 1);
        Assert.True(draft.IsSuccess, draft.Error);

        var posted = service.Post(draft.Value!.Id, userId: 1);
        Assert.True(posted.IsSuccess, posted.Error);
        Assert.Equal(InvoiceStatus.Posted, uow.CashReversalsRepo.Items.Single(r => r.Id == draft.Value.Id).Status);

        var secondPost = service.Post(draft.Value.Id, userId: 1);
        Assert.False(secondPost.IsSuccess);
        Assert.Equal("فقط سندات العكس المسودة يمكن ترحيلها.", secondPost.Error);

        // الملغى لا يُرحَّل أيضاً
        var cancelledDraft = service.Create(
            CustomerReversalRequest(receipt.Id, 2000m), userId: 1);
        Assert.True(cancelledDraft.IsSuccess, cancelledDraft.Error);
        var cancel = service.Cancel(cancelledDraft.Value!.Id, userId: 1);
        Assert.True(cancel.IsSuccess, cancel.Error);

        var postCancelled = service.Post(cancelledDraft.Value.Id, userId: 1);
        Assert.False(postCancelled.IsSuccess);
        Assert.Equal("فقط سندات العكس المسودة يمكن ترحيلها.", postCancelled.Error);
    }

    [Fact]
    public void Cancel_DraftSucceeds_AndPostedIsRejectedWithRuleN263Message()
    {
        var (service, uow) = CreateService();
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m);

        var draft = service.Create(
            CustomerReversalRequest(receipt.Id, 2000m), userId: 1);
        Assert.True(draft.IsSuccess, draft.Error);

        var cancelled = service.Cancel(draft.Value!.Id, userId: 1);
        Assert.True(cancelled.IsSuccess, cancelled.Error);
        Assert.Equal(InvoiceStatus.Cancelled, uow.CashReversalsRepo.Items.Single(r => r.Id == draft.Value.Id).Status);

        var secondCancel = service.Cancel(draft.Value.Id, userId: 1);
        Assert.False(secondCancel.IsSuccess);
        Assert.Equal("سند العكس ملغي بالفعل.", secondCancel.Error);

        var postedDraft = service.Create(
            CustomerReversalRequest(receipt.Id, 3000m), userId: 1);
        Assert.True(postedDraft.IsSuccess, postedDraft.Error);
        var post = service.Post(postedDraft.Value!.Id, userId: 1);
        Assert.True(post.IsSuccess, post.Error);

        var cancelPosted = service.Cancel(postedDraft.Value.Id, userId: 1);
        Assert.False(cancelPosted.IsSuccess);
        Assert.Equal("لا يمكن إلغاء سند عكس مُرحَّل — المُرحَّل يُعكس لا يُلغى.", cancelPosted.Error);
        Assert.Equal(InvoiceStatus.Posted, uow.CashReversalsRepo.Items.Single(r => r.Id == postedDraft.Value.Id).Status);
    }

    // ═══════════════════════════════════════════════
    // 6) تكرار رقم السند المُدخل
    // ═══════════════════════════════════════════════

    [Fact]
    public void Create_WithDuplicateEnteredDocumentNo_IsRejected()
    {
        var (service, uow) = CreateService();
        var receipt = SeedPostedReceipt(uow, id: 1, customerId: 1, amount: 10000m);

        var first = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m, documentNo: 3001), userId: 1);
        Assert.True(first.IsSuccess, first.Error);
        Assert.Equal(3001, first.Value!.DocumentNo);

        var duplicate = service.Create(
            CustomerReversalRequest(receipt.Id, 1000m, documentNo: 3001), userId: 1);

        Assert.False(duplicate.IsSuccess);
        Assert.Equal("رقم سند العكس مستخدم بالفعل", duplicate.Error);
        Assert.Single(uow.CashReversalsRepo.Items);
    }

    // ═══════════════════════════════════════════════
    // 7) الاتجاه الثاني — عكس سند صرف مورّد (T4)
    // ═══════════════════════════════════════════════

    [Fact]
    public void Create_SupplierPaymentReversal_RespectsInvoiceCap_AndPosts()
    {
        // سند صرف مرحّل 5,000 مخصَّص 3,000 على فاتورة الشراء 30 ⇒ السقف 3,000 رغم بقاء 5,000 من الأصل
        var (service, uow) = CreateService();
        var payment = SeedPostedSupplierPayment(uow, id: 20, supplierId: 2, amount: 5000m, (30, 3000m));

        var aboveCap = service.Create(
            SupplierReversalRequest(payment.Id, supplierId: 2, amount: 3000.01m, originalInvoiceId: 30),
            userId: 1);
        Assert.False(aboveCap.IsSuccess);
        Assert.Equal("المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: 3,000.00).", aboveCap.Error);

        var accepted = service.Create(
            SupplierReversalRequest(payment.Id, supplierId: 2, amount: 3000m, originalInvoiceId: 30),
            userId: 1);
        Assert.True(accepted.IsSuccess, accepted.Error);
        Assert.Equal((byte)CashReversalDirection.SupplierPaymentReversal, accepted.Value!.Direction);
        Assert.Equal(30, accepted.Value.OriginalInvoiceId);

        var posted = service.Post(accepted.Value.Id, userId: 1);
        Assert.True(posted.IsSuccess, posted.Error);
        Assert.Equal(InvoiceStatus.Posted, uow.CashReversalsRepo.Items.Single(r => r.Id == accepted.Value.Id).Status);

        // بعد ترحيل 3,000 يتبقى من الأصل 2,000 ⇒ 2,000.01 يُرفض برسالة المتبقي
        var aboveRemaining = service.Create(
            SupplierReversalRequest(payment.Id, supplierId: 2, amount: 2000.01m, originalInvoiceId: 30),
            userId: 1);
        Assert.False(aboveRemaining.IsSuccess);
        Assert.Equal("المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: 2,000.00).", aboveRemaining.Error);
    }

    // ═══════════════════════════════════════════════
    // Seed + Helpers
    // ═══════════════════════════════════════════════

    private static (CashReversalService Service, InMemoryUnitOfWork Uow) CreateService()
    {
        var uow = new InMemoryUnitOfWork();
        var cashBox = CashBox.Create("الصندوق الرئيسي");
        SetId(cashBox, 1);
        uow.CashBoxesRepo.Items.Add(cashBox);
        return (new CashReversalService(uow, new SequentialNumbers(), NullLogger<CashReversalService>.Instance), uow);
    }

    private static CreateCashReversalRequest CustomerReversalRequest(
        int originalDocumentId,
        decimal amount,
        int partyId = 1,
        int? originalInvoiceId = null,
        int? documentNo = null)
        => new(
            Direction: (byte)CashReversalDirection.CustomerReceiptReversal,
            OriginalDocumentId: originalDocumentId,
            PartyId: partyId,
            Amount: amount,
            CashBoxId: 1,
            PaymentMethod: (byte)PaymentMethod.Cash,
            ReversalDate: ReversalDate,
            OriginalInvoiceId: originalInvoiceId,
            DocumentNo: documentNo);

    private static CreateCashReversalRequest SupplierReversalRequest(
        int originalDocumentId,
        int supplierId,
        decimal amount,
        int? originalInvoiceId = null)
        => new(
            Direction: (byte)CashReversalDirection.SupplierPaymentReversal,
            OriginalDocumentId: originalDocumentId,
            PartyId: supplierId,
            Amount: amount,
            CashBoxId: 1,
            PaymentMethod: (byte)PaymentMethod.Cash,
            ReversalDate: ReversalDate,
            OriginalInvoiceId: originalInvoiceId);

    private static UpdateCashReversalRequest UpdateReversalRequest(
        int originalDocumentId,
        decimal amount,
        int partyId = 1,
        int? originalInvoiceId = null)
        => new(
            Direction: (byte)CashReversalDirection.CustomerReceiptReversal,
            OriginalDocumentId: originalDocumentId,
            PartyId: partyId,
            Amount: amount,
            CashBoxId: 1,
            PaymentMethod: (byte)PaymentMethod.Cash,
            ReversalDate: ReversalDate,
            OriginalInvoiceId: originalInvoiceId);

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

    private static CustomerReceipt SeedPostedReceipt(
        InMemoryUnitOfWork uow,
        int id,
        int customerId,
        decimal amount,
        params (int InvoiceId, decimal Amount)[] applications)
    {
        var receipt = SeedDraftReceipt(uow, id, customerId, amount);

        // التخصيصات تُضاف قبل الترحيل (AddApplication يشترط المسودة)
        foreach (var (invoiceId, appliedAmount) in applications)
        {
            var application = CustomerReceiptApplication.Create(receipt.Id, invoiceId, appliedAmount);
            receipt.AddApplication(application);
        }

        receipt.Post();
        return receipt;
    }

    private static SupplierPayment SeedPostedSupplierPayment(
        InMemoryUnitOfWork uow,
        int id,
        int supplierId,
        decimal amount,
        params (int InvoiceId, decimal Amount)[] applications)
    {
        var payment = SupplierPayment.Create(
            paymentNo: 2000 + id,
            supplierId: supplierId,
            amount: amount,
            paymentMethod: PaymentMethod.Cash,
            cashBoxId: 1,
            paymentDate: ReversalDate);
        SetId(payment, id);

        foreach (var (invoiceId, appliedAmount) in applications)
        {
            var application = SupplierPaymentApplication.Create(payment.Id, invoiceId, appliedAmount);
            payment.AddApplication(application);
        }

        payment.Post();
        uow.SupplierPaymentsRepo.Items.Add(payment);
        return payment;
    }

    private static void SetId(Entity entity, int id)
        => typeof(Entity)
            .GetField("<Id>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(entity, id);

    // ═══════════════════════════════════════════════
    // Fake IUnitOfWork / IGenericRepository<T> (نطاق الاختبار فقط)
    // ═══════════════════════════════════════════════

    private sealed class SequentialNumbers : IDocumentSequenceService
    {
        private int _next = 1001;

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
        private readonly Func<T, bool>? _queryFilter;

        public FakeRepository(Func<T, bool>? queryFilter = null)
        {
            _queryFilter = queryFilter;
        }

        public List<T> Items { get; } = new();

        /// <summary>محاكاة الفلتر العام لـEF (HasQueryFilter) — يُطبَّق على القراءات بلا Ignore فقط.</summary>
        private IEnumerable<T> Filtered => _queryFilter is null ? Items : Items.Where(_queryFilter);

        public T Add(T entity)
        {
            if (entity.Id == 0)
                SetId(entity, Items.Count == 0 ? 1 : Items.Max(x => x.Id) + 1);
            Items.Add(entity);
            return entity;
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            foreach (var entity in entities.ToList())
                Items.Remove(entity);
        }

        public T? FirstOrDefault(
            Expression<Func<T, bool>> predicate, params string[] includePaths)
            => Filtered.FirstOrDefault(predicate.Compile());

        public T? FirstOrDefaultIgnoreFilters(
            Expression<Func<T, bool>> predicate, params string[] includePaths)
            => Items.FirstOrDefault(predicate.Compile());

        public List<T> ToList(params string[] includePaths)
            => Filtered.ToList();

        public List<T> ToList(
            Expression<Func<T, bool>>? predicate,
            Func<IQueryable<T>, IQueryable<T>>? queryConfig = null,
            bool ignoreQueryFilters = false,
            params string[] includePaths)
        {
            var source = ignoreQueryFilters ? Items : Filtered;
            return predicate is null ? source.ToList() : source.Where(predicate.Compile()).ToList();
        }

        public List<T> ToListIgnoreFilters(params string[] includePaths)
            => Items.ToList();

        public bool Any(Expression<Func<T, bool>> predicate)
            => Filtered.Any(predicate.Compile());

        public bool AnyIgnoreFilters(Expression<Func<T, bool>> predicate)
            => Items.Any(predicate.Compile());

        public int Count(Expression<Func<T, bool>>? predicate = null)
            => predicate is null ? Filtered.Count() : Filtered.Count(predicate.Compile());

        public int CountIgnoreFilters(Expression<Func<T, bool>>? predicate = null)
            => predicate is null ? Items.Count : Items.Count(predicate.Compile());

        public T? GetById(int id)
            => Filtered.FirstOrDefault(x => x.Id == id);

        public IReadOnlyList<T> GetAll()
            => Filtered.ToList();

        public void Update(T entity) { }

        public void SoftDelete(int id) => throw new NotSupportedException();

        public void HardDelete(int id) => throw new NotSupportedException();

        public IQueryable<T> Query() => Filtered.AsQueryable();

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
        public FakeRepository<CashBox> CashBoxesRepo { get; } = new();
        public FakeRepository<CustomerReceipt> CustomerReceiptsRepo { get; } = new();
        public FakeRepository<CustomerReceiptApplication> CustomerReceiptApplicationsRepo { get; } = new();
        public FakeRepository<SupplierPayment> SupplierPaymentsRepo { get; } = new();
        // Minor #4 — محاكاة الفلتر العام لـCashReversalConfiguration (HasQueryFilter: Status != Cancelled).
        public FakeRepository<CashReversal> CashReversalsRepo { get; } =
            new(r => r.Status != InvoiceStatus.Cancelled);
        public FakeRepository<SalesInvoice> SalesInvoicesRepo { get; } = new();
        public FakeRepository<PurchaseInvoice> PurchaseInvoicesRepo { get; } = new();
        public FakeRepository<Customer> CustomersRepo { get; } = new();
        public FakeRepository<Supplier> SuppliersRepo { get; } = new();

        IGenericRepository<CashBox> IUnitOfWork.CashBoxes => CashBoxesRepo;
        IGenericRepository<CustomerReceipt> IUnitOfWork.CustomerReceipts => CustomerReceiptsRepo;
        IGenericRepository<CustomerReceiptApplication> IUnitOfWork.CustomerReceiptApplications => CustomerReceiptApplicationsRepo;
        IGenericRepository<SupplierPayment> IUnitOfWork.SupplierPayments => SupplierPaymentsRepo;
        IGenericRepository<CashReversal> IUnitOfWork.CashReversals => CashReversalsRepo;
        IGenericRepository<SalesInvoice> IUnitOfWork.SalesInvoices => SalesInvoicesRepo;
        IGenericRepository<PurchaseInvoice> IUnitOfWork.PurchaseInvoices => PurchaseInvoicesRepo;
        IGenericRepository<Customer> IUnitOfWork.Customers => CustomersRepo;
        IGenericRepository<Supplier> IUnitOfWork.Suppliers => SuppliersRepo;

        // بقية المستودعات غير مستهلكة في هذه الاختبارات
        IGenericRepository<User> IUnitOfWork.Users => throw new NotSupportedException();
        IGenericRepository<Unit> IUnitOfWork.Units => throw new NotSupportedException();
        IGenericRepository<Product> IUnitOfWork.Products => throw new NotSupportedException();
        IGenericRepository<Warehouse> IUnitOfWork.Warehouses => throw new NotSupportedException();
        IGenericRepository<DocumentSequence> IUnitOfWork.DocumentSequences => throw new NotSupportedException();
        IGenericRepository<WarehouseStock> IUnitOfWork.WarehouseStocks => throw new NotSupportedException();
        IGenericRepository<SalesReturn> IUnitOfWork.SalesReturns => throw new NotSupportedException();
        IGenericRepository<PurchaseReturn> IUnitOfWork.PurchaseReturns => throw new NotSupportedException();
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

        public int SaveChanges() => 0;

        public IDbContextTransaction BeginTransaction()
            => throw new NotSupportedException();

        public T Execute<T>(Func<T> operation)
            => operation();

        public void ExecuteTransaction(Action operation)
            => operation();

        public TResult ExecuteTransaction<TResult>(Func<TResult> operation)
            => operation();
    }
}
