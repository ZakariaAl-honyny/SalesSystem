using System.Globalization;
using SalesSystem.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة الشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-084</c> · Stage A):
/// التركيبات القائمة (T1 عميل+قبض · T2 مورد+صرف) <b>تُفوَّض حرفياً</b> للـMockين القائمين
/// (<see cref="ICustomerReceiptDesktopService"/> و <see cref="ISupplierPaymentDesktopService"/>)
/// فلا تتغيّر نصوص الرفض ولا السلوك القائم، والتركيبات الجديدة (T3/T4 — المستند العاكس) تُدار في
/// الذاكرة عبر <see cref="MockCashDocumentsData"/> بقواعد R-04.
/// <para>
/// <b>T5 — مصروف (توسعة 2026-12-27):</b> يُفوَّض حرفياً لـ<c>IExpenseDesktopService</c> القائم
/// (<c>MockExpenseDesktopService</c>) بنفس نصوص الرفض القائمة، ولا يُرسل له أي طرف ولا طريقة دفع.
/// </para>
/// <para>
/// <b>تكافؤ الرفض (<c>RULE-N167</c>):</b> لا عكس لمسودة · لا عكس لملغي · لا عكس لسند عاكس ·
/// مجموع العكوس غير الملغاة لا يتجاوز مبلغ الأصل · العكس يشترط الطرف نفسه · المبلغ &gt; 0 ·
/// رقم المستند &gt; 0 وغير مكرر داخل نوعه · الصندوق موجود وطريقة الدفع صالحة ·
/// وفي المصروف: الصندوق إلزامي · البيان إلزامي · غير المسودة لا تُعدَّل · المُرحَّل لا يُلغى.
/// </para>
/// <para>
/// <b>«العكس المرتبط بالفاتورة» (R-20 — قرار المالك 2026-12-28):</b> إن كان السند الأصلي مربوطاً بفاتورة
/// (له تخصيص قابل للعكس) ⇒ اختيار الفاتورة إلزامي والسقف = المخصّص القابل للعكس عليها، ويُخصم العكس
/// المرحّل من تخصيص الفاتورة (فتزيد <c>EffectiveRemaining</c> عبر <see cref="MockCustomerReceiptsData"/>
/// و<see cref="MockSupplierPaymentsData"/>) — والتخصيص المستنفد يُعامل كأنه بلا تخصيص.
/// </para>
/// </summary>
public class MockCashDocumentsDesktopService : ICashDocumentsDesktopService
{
    private readonly ICustomerReceiptDesktopService _customerReceipts;
    private readonly ISupplierPaymentDesktopService _supplierPayments;
    private readonly IDocumentSequenceDesktopService _sequences;
    private readonly IExpenseDesktopService _expenses;

    // نفس قيم InvoiceStatus (RULE-019) — مسودة/مرحّل/ملغي.
    private const byte DraftStatus = 1;
    private const byte PostedStatus = 2;
    private const byte CancelledStatus = 3;

    // بدايات ترقيم المستندات العاكسة (مفتاح مستقل لكل اتجاه في المحاكاة — Stage B يحدّد مفتاح التتابع الرسمي).
    private const int CustomerReceiptReversalStart = 3001;
    private const int SupplierPaymentReversalStart = 4001;

    public MockCashDocumentsDesktopService(
        ICustomerReceiptDesktopService customerReceipts,
        ISupplierPaymentDesktopService supplierPayments,
        IDocumentSequenceDesktopService sequences,
        IExpenseDesktopService expenses)
    {
        _customerReceipts = customerReceipts;
        _supplierPayments = supplierPayments;
        _sequences = sequences;
        _expenses = expenses;
    }

    // ═══════════════════════════════════════════════
    // قراءة المستندات
    // ═══════════════════════════════════════════════

    public async Task<Result<IReadOnlyList<CashDocumentDto>>> GetAllAsync(
        CashDocumentKind kind, int? partyId = null, CancellationToken ct = default)
    {
        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
            {
                var result = await _customerReceipts.GetAllAsync(ct);
                if (!result.IsSuccess || result.Value is null)
                    return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات القبض.");

                IEnumerable<CashDocumentDto> rows = result.Value
                    .Select(r => AttachStoredThirdParty(CashDocumentKind.CustomerReceipt, MapReceipt(r)));
                if (partyId is int customerId)
                    rows = rows.Where(d => d.PartyId == customerId);

                return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.ToList().AsReadOnly());
            }

            case CashDocumentKind.SupplierPayment:
            {
                var result = await _supplierPayments.GetAllAsync(null, null, null, ct);
                if (!result.IsSuccess || result.Value is null)
                    return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

                IEnumerable<CashDocumentDto> rows = result.Value
                    .Select(p => AttachStoredThirdParty(CashDocumentKind.SupplierPayment, MapPayment(p)));
                if (partyId is int supplierId)
                    rows = rows.Where(d => d.PartyId == supplierId);

                return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.ToList().AsReadOnly());
            }

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
            {
                IEnumerable<CashDocumentDto> rows = MockCashDocumentsData.Reversals.Where(r => r.Kind == kind);
                if (partyId is int id)
                    rows = rows.Where(d => d.PartyId == id);

                return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.ToList().AsReadOnly());
            }

            case CashDocumentKind.Expense:
            {
                // T5 — المصروف بلا طرف، والملغى يظهر في الشبكة (includeInactive: true) كبقية المستندات.
                var result = await _expenses.GetAllAsync(null, null, null, includeInactive: true, ct);
                if (!result.IsSuccess || result.Value is null)
                    return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل المصروفات.");

                return Result<IReadOnlyList<CashDocumentDto>>.Success(
                    result.Value
                        .Select(e => AttachStoredThirdParty(CashDocumentKind.Expense, MapExpense(e)))
                        .ToList()
                        .AsReadOnly());
            }

            default:
                return Result<IReadOnlyList<CashDocumentDto>>.Failure("نوع المستند غير معروف.");
        }
    }

    public async Task<Result<CashDocumentDto>> GetByIdAsync(
        CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        if (id <= 0)
            return Result<CashDocumentDto>.Failure("المستند غير موجود");

        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
            {
                var result = await _customerReceipts.GetByIdAsync(id, ct);
                if (!result.IsSuccess || result.Value is null)
                    return Result<CashDocumentDto>.Failure(result.Error ?? "سند القبض غير موجود");

                return Result<CashDocumentDto>.Success(
                    AttachStoredThirdParty(CashDocumentKind.CustomerReceipt, MapReceipt(result.Value)));
            }

            case CashDocumentKind.SupplierPayment:
            {
                var result = await _supplierPayments.GetAllAsync(null, null, null, ct);
                if (!result.IsSuccess || result.Value is null)
                    return Result<CashDocumentDto>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

                var payment = result.Value.FirstOrDefault(p => p.Id == id);
                return payment is null
                    ? Result<CashDocumentDto>.Failure("سند الصرف غير موجود")
                    : Result<CashDocumentDto>.Success(
                        AttachStoredThirdParty(CashDocumentKind.SupplierPayment, MapPayment(payment)));
            }

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
            {
                var reversal = MockCashDocumentsData.Reversals.FirstOrDefault(r => r.Kind == kind && r.Id == id);
                return reversal is null
                    ? Result<CashDocumentDto>.Failure("سند العكس غير موجود")
                    : Result<CashDocumentDto>.Success(reversal);
            }

            case CashDocumentKind.Expense:
            {
                var expense = await _expenses.GetByIdAsync(id, ct);
                if (!expense.IsSuccess || expense.Value is null)
                    return Result<CashDocumentDto>.Failure(expense.Error ?? "المصروف غير موجود");

                return Result<CashDocumentDto>.Success(
                    AttachStoredThirdParty(CashDocumentKind.Expense, MapExpense(expense.Value)));
            }

            default:
                return Result<CashDocumentDto>.Failure("نوع المستند غير معروف.");
        }
    }

    public async Task<Result<int>> GetNextNumberAsync(CashDocumentKind kind, CancellationToken ct = default)
    {
        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
                return await _sequences.GetNextNumberAsync(DocumentSequenceKeys.CustomerReceipt, ct);

            case CashDocumentKind.SupplierPayment:
                return await _sequences.GetNextNumberAsync(DocumentSequenceKeys.SupplierPayment, ct);

            case CashDocumentKind.CustomerReceiptReversal:
                return Result<int>.Success(NextReversalNumber(CustomerReceiptReversalStart));

            case CashDocumentKind.SupplierPaymentReversal:
                return Result<int>.Success(NextReversalNumber(SupplierPaymentReversalStart));

            case CashDocumentKind.Expense:
                return await _sequences.GetNextNumberAsync(DocumentSequenceKeys.Expense, ct);

            default:
                return Result<int>.Failure("نوع المستند غير معروف.");
        }
    }

    // ═══════════════════════════════════════════════
    // الحفظ والتعديل
    // ═══════════════════════════════════════════════

    public async Task<Result<CashDocumentDto>> CreateAsync(CashDocumentSaveRequest request, CancellationToken ct = default)
    {
        string? thirdPartyError = ValidateThirdParty(
            request.ThirdPartyId, request.ThirdPartyDisplay, existingThirdPartyId: null, existingThirdPartyDisplay: null,
            out string? thirdPartyDisplay);
        if (thirdPartyError is not null)
            return Result<CashDocumentDto>.Failure(thirdPartyError);

        Result<CashDocumentDto> result;
        switch (request.Kind)
        {
            case CashDocumentKind.CustomerReceipt:
                result = await CreateCustomerReceiptAsync(request, ct);
                break;

            case CashDocumentKind.SupplierPayment:
                result = await CreateSupplierPaymentAsync(request, ct);
                break;

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
                result = await CreateReversalAsync(request);
                break;

            case CashDocumentKind.Expense:
                result = await CreateExpenseAsync(request, ct);
                break;

            default:
                return Result<CashDocumentDto>.Failure("نوع المستند غير معروف.");
        }

        if (!result.IsSuccess || result.Value is null)
            return result;

        return Result<CashDocumentDto>.Success(
            AttachThirdParty(request.Kind, result.Value, request.ThirdPartyId, thirdPartyDisplay));
    }

    public async Task<Result<CashDocumentDto>> UpdateAsync(CashDocumentSaveRequest request, CancellationToken ct = default)
    {
        // Minor #8 — الطرف الثالث المرتبط سابقاً ولم يتغير يُقبل ولو صار غير نشط (نفس قاعدة BLL/Direct)
        var (existingThirdPartyId, existingThirdPartyDisplay) = FindStoredThirdParty(request.Kind, request.Id);
        string? thirdPartyError = ValidateThirdParty(
            request.ThirdPartyId, request.ThirdPartyDisplay,
            existingThirdPartyId, existingThirdPartyDisplay, out string? thirdPartyDisplay);
        if (thirdPartyError is not null)
            return Result<CashDocumentDto>.Failure(thirdPartyError);

        Result<CashDocumentDto> result;
        switch (request.Kind)
        {
            case CashDocumentKind.CustomerReceipt:
                result = await UpdateCustomerReceiptAsync(request, ct);
                break;

            case CashDocumentKind.SupplierPayment:
                result = Result<CashDocumentDto>.Failure(
                    "لا يمكن تعديل سند صرف مرحّل — يجب عكسه بمستند عكس");
                break;

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
                result = await UpdateReversalAsync(request);
                break;

            case CashDocumentKind.Expense:
                result = await UpdateExpenseAsync(request, ct);
                break;

            default:
                return Result<CashDocumentDto>.Failure("نوع المستند غير معروف.");
        }

        if (!result.IsSuccess || result.Value is null)
            return result;

        return Result<CashDocumentDto>.Success(
            AttachThirdParty(request.Kind, result.Value, request.ThirdPartyId, thirdPartyDisplay));
    }

    private async Task<Result<CashDocumentDto>> CreateCustomerReceiptAsync(
        CashDocumentSaveRequest r, CancellationToken ct)
    {
        // TASK-086 (R-18-4 · T1) + TASK-084 (Major #3/#9): «ربط بفاتورة» — التحقق الكامل قبل أي إنشاء،
        // فرفض الربط يتوقّف بلا إنشاء سند إطلاقاً (مطابق لمعاملة BLL الواحدة: لا سند ملغى برقم مستهلك).
        if (r.LinkedInvoiceId is int invoiceId)
        {
            string? linkError = ValidateSalesInvoiceLink(invoiceId, r.PartyId, r.Amount, excludeReceiptId: null);
            if (linkError is not null)
                return Result<CashDocumentDto>.Failure(linkError);
        }

        var created = await _customerReceipts.CreateAsync(
            new CreateCustomerReceiptRequest(
                r.PartyId,
                r.CashBoxId,
                r.Amount,
                r.Notes,
                r.PaymentMethod,
                r.DocumentNo,
                r.DocumentDate),
            ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند القبض.");

        if (r.LinkedInvoiceId is not int linkedInvoiceId)
            return Result<CashDocumentDto>.Success(MapReceipt(created.Value));

        var applied = await _customerReceipts.AddApplicationAsync(
            created.Value.Id,
            new AddReceiptApplicationRequest(created.Value.Id, linkedInvoiceId, r.Amount),
            ct);

        if (applied.IsSuccess && applied.Value is not null)
            return Result<CashDocumentDto>.Success(MapReceipt(applied.Value));

        // Minor #9: عند فشل التخصيص يُلغى السند (Cancel) ولا يُحذف من القائمة حذفاً نهائياً
        // (RULE-004 — لا حذف نهائي للمستندات) — نفس سلوك السند المُرحَّل في الوضع الحقيقي.
        await _customerReceipts.CancelAsync(created.Value.Id, ct);
        return Result<CashDocumentDto>.Failure(
            applied.Error ?? "تعذر تخصيص المبلغ للفاتورة المرتبطة.");
    }

    private async Task<Result<CashDocumentDto>> UpdateCustomerReceiptAsync(
        CashDocumentSaveRequest r, CancellationToken ct)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("سند القبض غير موجود");

        // TASK-086 (R-18-4 · T1 — تعديل مسودة): التحقق من الربط قبل أي كتابة.
        if (r.LinkedInvoiceId is int invoiceId)
        {
            string? linkError = ValidateSalesInvoiceLink(invoiceId, r.PartyId, r.Amount, excludeReceiptId: id);
            if (linkError is not null)
                return Result<CashDocumentDto>.Failure(linkError);
        }

        int index = MockCustomerReceiptsData.Receipts.FindIndex(x => x.Id == id);
        if (index < 0)
            return Result<CashDocumentDto>.Failure("سند القبض غير موجود");

        var original = MockCustomerReceiptsData.Receipts[index];

        // R-18-4: مبلغ السند يُستبدل كتخصيص للفاتورة المرتبطة الواحدة — تُفرَّغ التخصيصات القديمة
        // مؤقتاً حتى لا يرفض UpdateAsync تخفيض المبلغ («مجموع التخصيصات أكبر من مبلغ السند»)،
        // ويُعاد إسناد المبلغ الجديد بعد نجاح التحديث (أو يُستعاد السجل الأصلي عند الفشل).
        if (original.Applications is { Count: > 0 })
            MockCustomerReceiptsData.Receipts[index] =
                original with { Applications = new List<CustomerReceiptApplicationDto>() };

        var updated = await _customerReceipts.UpdateAsync(
            id,
            new UpdateCustomerReceiptRequest(r.CashBoxId, r.Amount, r.Notes, r.PaymentMethod),
            ct);

        if (!updated.IsSuccess || updated.Value is null)
        {
            MockCustomerReceiptsData.Receipts[index] = original;
            return Result<CashDocumentDto>.Failure(updated.Error ?? "تعذر تحديث سند القبض.");
        }

        var receipt = updated.Value;

        // «ربط بفاتورة» ⇒ تخصيص كامل المبلغ للسند على الفاتورة المرتبطة الواحدة ·
        // «مبلغ مفتوح (بدون ربط)» ⇒ بلا فاتورة ولا تخصيص (R-16-4 · R-18-5).
        if (r.LinkedInvoiceId is int linkedInvoiceId)
        {
            var invoice = MockData.Invoices.First(i => i.Id == linkedInvoiceId);

            int nextApplicationId = MockCustomerReceiptsData.Receipts
                .SelectMany(x => x.Applications ?? new List<CustomerReceiptApplicationDto>())
                .Select(a => a.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            receipt = receipt with
            {
                Applications = new List<CustomerReceiptApplicationDto>
                {
                    new(nextApplicationId, id, invoice.Id, invoice.InvoiceNo, r.Amount, true)
                }
            };

            int updatedIndex = MockCustomerReceiptsData.Receipts.FindIndex(x => x.Id == id);
            if (updatedIndex >= 0)
                MockCustomerReceiptsData.Receipts[updatedIndex] = receipt;
        }

        return Result<CashDocumentDto>.Success(MapReceipt(receipt));
    }

    /// <summary>
    /// R-15-5 · R-18-4 — شروط الفاتورة المرتبطة في سند القبض (T1): موجودة · مُرحَّلة ·
    /// لنفس العميل · والمبلغ ≤ المتبقي المتاح (طلب الفاتورة − تخصيصات سندات القبض غير الملغاة).
    /// </summary>
    private static string? ValidateSalesInvoiceLink(
        int invoiceId, int partyId, decimal amount, int? excludeReceiptId)
    {
        var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == invoiceId);
        if (invoice is null)
            return "فاتورة المبيعات غير موجودة";

        if (invoice.Status != PostedStatus)
            return "لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة";

        if (invoice.CustomerId != partyId)
            return "فاتورة المبيعات لا تنتمي إلى عميل سند القبض";

        // نص الرفض نفسه حرفياً في BLL (ValidateApplicationAsync في CustomerReceiptService — RULE-N167)
        decimal available = AvailableForSalesInvoice(invoice.Id, excludeReceiptId);
        if (amount > available)
            return "المبلغ المطبق أكبر من متبقي الفاتورة";

        return null;
    }

    /// <summary>
    /// المتبقي المتاح للتحصيل على فاتورة مبيعات (T1) = <c>RemainingAmount</c> − مجموع تخصيصات
    /// سندات القبض غير الملغاة (مع استثناء السند الجاري تعديله عند الانطباق — R-15-4 الدفع المتعدد).
    /// </summary>
    private static decimal AvailableForSalesInvoice(int salesInvoiceId, int? excludeReceiptId)
    {
        decimal applied = MockCustomerReceiptsData.Receipts
            .Where(r => r.Status != CancelledStatus
                && (excludeReceiptId is null || r.Id != excludeReceiptId.Value))
            .SelectMany(r => r.Applications ?? new List<CustomerReceiptApplicationDto>())
            .Where(a => a.SalesInvoiceId == salesInvoiceId && a.IsActive)
            .Sum(a => a.AppliedAmount);

        var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == salesInvoiceId);
        if (invoice is null)
            return 0m;

        // R-20-4: العكس المرحّل المرتبط بالفاتورة يُنقص تخصيصها ⇒ جزء من المبلغ يعود متاحاً للتحصيل.
        decimal reversed = MockCashDocumentsData.PostedReversedForInvoice(
            CashDocumentKind.CustomerReceiptReversal, salesInvoiceId);

        return Math.Max(0m, MockInvoiceMath.Money(invoice.RemainingAmount - applied + reversed));
    }

    private async Task<Result<CashDocumentDto>> CreateSupplierPaymentAsync(
        CashDocumentSaveRequest r, CancellationToken ct)
    {
        var created = await _supplierPayments.CreateAsync(
            new CreateSupplierPaymentRequest(
                r.PartyId,
                r.Amount,
                (SalesSystem.DTO.Enums.PaymentMethod)r.PaymentMethod,
                r.DocumentDate,
                r.PurchaseInvoiceId,
                r.CashBoxId,
                r.Notes,
                r.DocumentNo),
            ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند الصرف.");

        return Result<CashDocumentDto>.Success(MapPayment(created.Value));
    }

    // ─── T5 — مصروف (يُفوَّض لـIExpenseDesktopService القائم — قرار المالك 2026-12-27) ───

    private async Task<Result<CashDocumentDto>> CreateExpenseAsync(
        CashDocumentSaveRequest r, CancellationToken ct)
    {
        if (ValidateExpenseCashBox(r.CashBoxId) is { } cashBoxError)
            return Result<CashDocumentDto>.Failure(cashBoxError);

        var created = await _expenses.CreateAsync(
            new CreateExpenseRequest(r.DocumentDate, r.CashBoxId, r.Amount, r.Notes, r.DocumentNo),
            ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ المصروف.");

        return Result<CashDocumentDto>.Success(MapExpense(created.Value));
    }

    private async Task<Result<CashDocumentDto>> UpdateExpenseAsync(
        CashDocumentSaveRequest r, CancellationToken ct)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("المصروف غير موجود");

        if (ValidateExpenseCashBox(r.CashBoxId) is { } cashBoxError)
            return Result<CashDocumentDto>.Failure(cashBoxError);

        var updated = await _expenses.UpdateAsync(
            id,
            new UpdateExpenseRequest(r.DocumentDate, r.CashBoxId, r.Amount, r.Notes),
            ct);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(
                updated.Error ?? "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط");

        return Result<CashDocumentDto>.Success(MapExpense(updated.Value));
    }

    /// <summary>R-11-3 + G8-F6 — الصندوق إلزامي وموجود بنص سلسلة BLL حرفياً (ExpenseService.cs:36,40 — رسالة الشاشة تبقى للواجهة).</summary>
    private static string? ValidateExpenseCashBox(int cashBoxId)
    {
        if (cashBoxId <= 0)
            return "الصندوق مطلوب.";

        // G8-R1 — الباك-إند يفحص بـAnyAsync المفلتر بـIsActive ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
        return MockData.CashBoxes.Any(b => b.Id == cashBoxId && b.IsActive) ? null : "الصندوق غير موجود";
    }

    private async Task<Result> PostExpenseAsync(int id, CancellationToken ct)
    {
        var result = await _expenses.PostAsync(id, ct);
        return result.IsSuccess
            ? Result.Success()
            : Result.Failure(result.Error ?? "فقط المصروفات المسودة يمكن ترحيلها.");
    }

    private async Task<Result> CancelExpenseAsync(int id, CancellationToken ct)
    {
        var result = await _expenses.CancelAsync(id, ct);
        return result.IsSuccess
            ? Result.Success()
            : Result.Failure(result.Error ?? "تعذر إلغاء المصروف.");
    }

    // ═══════════════════════════════════════════════
    // الترحيل والإلغاء
    // ═══════════════════════════════════════════════

    public Task<Result> PostAsync(CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
                return _customerReceipts.PostAsync(id, ct);

            case CashDocumentKind.SupplierPayment:
                return Task.FromResult(Result.Failure("سند الصرف يُرحَّل فور الحفظ ولا يحتاج ترحيلاً."));

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
                return PostReversalAsync(kind, id);

            case CashDocumentKind.Expense:
                return PostExpenseAsync(id, ct);

            default:
                return Task.FromResult(Result.Failure("نوع المستند غير معروف."));
        }
    }

    public Task<Result> CancelAsync(CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
                return _customerReceipts.CancelAsync(id, ct);

            case CashDocumentKind.SupplierPayment:
                return _supplierPayments.CancelAsync(id, ct);

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
                return Task.FromResult(CancelReversalAsync(kind, id));

            case CashDocumentKind.Expense:
                return CancelExpenseAsync(id, ct);

            default:
                return Task.FromResult(Result.Failure("نوع المستند غير معروف."));
        }
    }

    // ═══════════════════════════════════════════════
    // التخصيص (T1 فقط)
    // ═══════════════════════════════════════════════

    public async Task<Result<CashDocumentDto>> AddAllocationAsync(
        int receiptId, int salesInvoiceId, decimal appliedAmount, CancellationToken ct = default)
    {
        var result = await _customerReceipts.AddApplicationAsync(
            receiptId,
            new AddReceiptApplicationRequest(receiptId, salesInvoiceId, appliedAmount),
            ct);

        if (!result.IsSuccess || result.Value is null)
            return Result<CashDocumentDto>.Failure(result.Error ?? "تعذر تخصيص المبلغ.");

        return Result<CashDocumentDto>.Success(MapReceipt(result.Value));
    }

    // ═══════════════════════════════════════════════
    // الطرف الثالث (جديد 2026-12-28 — R-12 · Stage A محاكاة)
    // ═══════════════════════════════════════════════

    public Task<Result<IReadOnlyList<CashThirdPartyOptionDto>>> GetThirdPartyOptionsAsync(
        CancellationToken ct = default)
    {
        var options = new List<CashThirdPartyOptionDto>();

        foreach (var customer in MockData.Customers.Where(c => c.IsActive))
            options.Add(new CashThirdPartyOptionDto(
                customer.Id, customer.Id, false, FormatParty(customer.Name, customer.Id)));

        foreach (var supplier in MockSuppliersData.Suppliers.Where(s => s.IsActive))
            options.Add(new CashThirdPartyOptionDto(
                -supplier.Id, supplier.Id, true, FormatParty(supplier.Name, supplier.Id)));

        return Task.FromResult(Result<IReadOnlyList<CashThirdPartyOptionDto>>.Success(options.AsReadOnly()));
    }

    /// <summary>
    /// تحقق الطرف الثالث الاختياري (R-12): إن أُرسل معرّف يجب أن يطابق طرفاً نشطاً (عميل أو مورد)
    /// — والنص يُطبَّع من بيانات المحاكاة بصيغة «الاسم (الرقم)» (RULE-N264).
    /// Minor #8: إن كان المعرّف نفسه مرتبطاً سابقاً بالمستند ولم يتغير ⇒ يُقبل ولو صار غير نشط (نفس قاعدة BLL/Direct).
    /// </summary>
    private static string? ValidateThirdParty(
        int? thirdPartyId, string? thirdPartyDisplay,
        int? existingThirdPartyId, string? existingThirdPartyDisplay,
        out string? normalizedDisplay)
    {
        normalizedDisplay = null;

        if (thirdPartyId is not int id || id <= 0)
            return null;

        if (existingThirdPartyId == id)
        {
            normalizedDisplay = string.IsNullOrWhiteSpace(existingThirdPartyDisplay)
                ? (string.IsNullOrWhiteSpace(thirdPartyDisplay) ? null : thirdPartyDisplay.Trim())
                : existingThirdPartyDisplay;
            return null;
        }

        var candidates = new List<string>();

        foreach (var customer in MockData.Customers.Where(c => c.IsActive && c.Id == id))
            candidates.Add(FormatParty(customer.Name, customer.Id));

        foreach (var supplier in MockSuppliersData.Suppliers.Where(s => s.IsActive && s.Id == id))
            candidates.Add(FormatParty(supplier.Name, supplier.Id));

        if (candidates.Count == 0)
            return "الطرف الثالث غير موجود.";

        string? requested = string.IsNullOrWhiteSpace(thirdPartyDisplay) ? null : thirdPartyDisplay.Trim();
        if (requested is null)
        {
            normalizedDisplay = candidates[0];
            return null;
        }

        string? match = candidates.FirstOrDefault(c => string.Equals(c, requested, StringComparison.Ordinal));
        if (match is null)
            return "الطرف الثالث غير موجود.";

        normalizedDisplay = match;
        return null;
    }

    /// <summary>الطرف الثالث المحفوظ حالياً على المستند (صف العكس أو مخزن روابط الخدمات المفوَّضة).</summary>
    private static (int? Id, string? Display) FindStoredThirdParty(CashDocumentKind kind, int? id)
    {
        if (id is not int docId || docId <= 0)
            return (null, null);

        if (kind is CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal)
        {
            var reversal = MockCashDocumentsData.Reversals.FirstOrDefault(r => r.Kind == kind && r.Id == docId);
            return reversal is null ? (null, null) : (reversal.ThirdPartyId, reversal.ThirdPartyDisplay);
        }

        return MockCashDocumentsData.ThirdPartyLinks.TryGetValue((kind, docId), out var link)
            ? (link.Id, link.Display)
            : (null, null);
    }

    /// <summary>يُسند ربط الطرف الثالث المحفوظ (لمستندات الخدمات المفوَّضة) إلى صف العرض.</summary>
    private static CashDocumentDto AttachStoredThirdParty(CashDocumentKind kind, CashDocumentDto dto)
    {
        if (dto.ThirdPartyId is not null)
            return dto;

        return MockCashDocumentsData.ThirdPartyLinks.TryGetValue((kind, dto.Id), out var link)
            ? dto with { ThirdPartyId = link.Id, ThirdPartyDisplay = link.Display }
            : dto;
    }

    /// <summary>حفظ/مسح ربط الطرف الثالث بعد نجاح الكتابة — في صف المستند العاكس أو في مخزن الروابط.</summary>
    private static CashDocumentDto AttachThirdParty(
        CashDocumentKind kind, CashDocumentDto dto, int? thirdPartyId, string? thirdPartyDisplay)
    {
        int? id = thirdPartyId is int value && value > 0 ? value : null;
        string? display = id is null ? null : thirdPartyDisplay;

        if (kind is CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal)
        {
            var list = MockCashDocumentsData.Reversals;
            int index = list.FindIndex(x => x.Kind == kind && x.Id == dto.Id);
            if (index >= 0)
            {
                var updated = list[index] with { ThirdPartyId = id, ThirdPartyDisplay = display };
                list[index] = updated;
                return updated;
            }
        }
        else
        {
            var key = (kind, dto.Id);
            if (id is int linkId)
                MockCashDocumentsData.ThirdPartyLinks[key] =
                    new MockCashDocumentsData.ThirdPartyLink(linkId, display ?? string.Empty);
            else
                MockCashDocumentsData.ThirdPartyLinks.Remove(key);
        }

        return dto with { ThirdPartyId = id, ThirdPartyDisplay = display };
    }

    // ═══════════════════════════════════════════════
    // المستند العاكس (T3/T4 — قواعد R-04)
    // ═══════════════════════════════════════════════

    public async Task<Result<IReadOnlyList<CashReversalSourceDto>>> GetReversalSourcesAsync(
        CashDocumentKind reversalKind, int partyId, CancellationToken ct = default)
    {
        if (partyId <= 0)
            return Result<IReadOnlyList<CashReversalSourceDto>>.Failure("يرجى اختيار الطرف أولاً.");

        if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
        {
            var result = await _customerReceipts.GetAllAsync(ct);
            if (!result.IsSuccess || result.Value is null)
                return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(result.Error ?? "تعذر تحميل سندات القبض.");

            var sources = result.Value
                .Where(r => r.Status == PostedStatus && r.CustomerId == partyId)
                .Select(r => BuildReversalSource(
                    reversalKind,
                    r.Id,
                    r.ReceiptNo.ToString(CultureInfo.InvariantCulture),
                    r.ReceiptDate,
                    r.CustomerId,
                    r.CustomerName,
                    r.Amount,
                    excludeReversalId: null))
                .Where(s => s.ReversibleRemaining > 0m)
                .ToList();

            return Result<IReadOnlyList<CashReversalSourceDto>>.Success(sources.AsReadOnly());
        }

        if (reversalKind == CashDocumentKind.SupplierPaymentReversal)
        {
            var result = await _supplierPayments.GetAllAsync(partyId, null, null, ct);
            if (!result.IsSuccess || result.Value is null)
                return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

            var sources = result.Value
                .Where(p => p.Status == PostedStatus && p.SupplierId == partyId)
                .Select(p => BuildReversalSource(
                    reversalKind,
                    p.Id,
                    p.PaymentNo ?? string.Empty,
                    p.PaymentDate.ToDateTime(TimeOnly.MinValue),
                    p.SupplierId,
                    p.SupplierName,
                    p.Amount,
                    excludeReversalId: null))
                .Where(s => s.ReversibleRemaining > 0m)
                .ToList();

            return Result<IReadOnlyList<CashReversalSourceDto>>.Success(sources.AsReadOnly());
        }

        return Result<IReadOnlyList<CashReversalSourceDto>>.Failure("نوع المستند العاكس غير معروف.");
    }

    public async Task<Result<CashReversalSourceDto>> GetReversalSourceAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default)
    {
        if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
        {
            var result = await _customerReceipts.GetAllAsync(ct);
            if (!result.IsSuccess || result.Value is null)
                return Result<CashReversalSourceDto>.Failure(result.Error ?? "تعذر تحميل سندات القبض.");

            var receipt = result.Value.FirstOrDefault(r => r.Id == originalId);
            if (receipt is null)
            {
                bool isReversal = MockCashDocumentsData.Reversals.Any(r => r.Id == originalId);
                return Result<CashReversalSourceDto>.Failure(isReversal
                    ? "لا يمكن عكس مستند عاكس — العكس يكون للسندات الأصلية فقط."
                    : "المستند الأصلي غير موجود");
            }

            if (ReversalStatusError(receipt.Status) is { } statusError)
                return Result<CashReversalSourceDto>.Failure(statusError);

            return Result<CashReversalSourceDto>.Success(BuildReversalSource(
                reversalKind,
                receipt.Id,
                receipt.ReceiptNo.ToString(CultureInfo.InvariantCulture),
                receipt.ReceiptDate,
                receipt.CustomerId,
                receipt.CustomerName,
                receipt.Amount,
                excludeReversalId));
        }

        if (reversalKind == CashDocumentKind.SupplierPaymentReversal)
        {
            var result = await _supplierPayments.GetAllAsync(null, null, null, ct);
            if (!result.IsSuccess || result.Value is null)
                return Result<CashReversalSourceDto>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

            var payment = result.Value.FirstOrDefault(p => p.Id == originalId);
            if (payment is null)
            {
                bool isReversal = MockCashDocumentsData.Reversals.Any(r => r.Id == originalId);
                return Result<CashReversalSourceDto>.Failure(isReversal
                    ? "لا يمكن عكس مستند عاكس — العكس يكون للسندات الأصلية فقط."
                    : "المستند الأصلي غير موجود");
            }

            if (ReversalStatusError(payment.Status) is { } statusError)
                return Result<CashReversalSourceDto>.Failure(statusError);

            return Result<CashReversalSourceDto>.Success(BuildReversalSource(
                reversalKind,
                payment.Id,
                payment.PaymentNo ?? string.Empty,
                payment.PaymentDate.ToDateTime(TimeOnly.MinValue),
                payment.SupplierId,
                payment.SupplierName,
                payment.Amount,
                excludeReversalId));
        }

        return Result<CashReversalSourceDto>.Failure("نوع المستند العاكس غير معروف.");
    }

    /// <summary>
    /// فواتير السند الأصلي المخصَّص عليها (R-20 — قرار المالك 2026-12-28): التخصيص الذي قابل للعكس = 0
    /// (مستنفد) لا يظهر — فيُعامل السند كأنه بلا تخصيص (عكس على السند وحده).
    /// </summary>
    public Task<Result<IReadOnlyList<CashReversalInvoiceDto>>> GetReversalInvoicesAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default)
    {
        if (originalId <= 0)
            return Task.FromResult(Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("يرجى اختيار المستند الأصلي."));

        if (reversalKind is not (CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal))
            return Task.FromResult(Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("نوع المستند العاكس غير معروف."));

        var rows = BuildReversalInvoiceRows(reversalKind, originalId, excludeReversalId)
            .Where(x => x.Reversible > 0m)
            .ToList();

        return Task.FromResult(Result<IReadOnlyList<CashReversalInvoiceDto>>.Success(rows.AsReadOnly()));
    }

    private async Task<Result<CashDocumentDto>> CreateReversalAsync(CashDocumentSaveRequest r)
    {
        var (error, source, cashBoxName, invoice) = await ValidateReversalRequestAsync(r, excludeReversalId: null);
        if (error is not null)
            return Result<CashDocumentDto>.Failure(error);

        int documentNo;
        if (r.DocumentNo is int entered)
        {
            if (entered <= 0)
                return Result<CashDocumentDto>.Failure(DocumentNumberHelper.InvalidNumberMessage);

            // Minor #11 — التكرار يُفحص على كل العكوس (الاتجاهين) لأن رقم السند فريد على مستوى الجدول
            // (نفس فحص BLL: CashReversals.Any(r => r.DocumentNo == documentNo) وبالنص نفسه — RULE-N167)
            if (MockCashDocumentsData.Reversals.Any(x =>
                    x.DocumentNo == entered.ToString(CultureInfo.InvariantCulture)))
                return Result<CashDocumentDto>.Failure("رقم سند العكس مستخدم بالفعل");

            documentNo = entered;
        }
        else
        {
            documentNo = NextReversalNumber(ReversalStartFor(r.Kind));
        }

        // Minor #11 — المعرّف فريد على كل العكوس (الاتجاهين معاً)
        int nextId = MockCashDocumentsData.Reversals
            .Select(x => x.Id)
            .DefaultIfEmpty(0)
            .Max() + 1;

        string partyName = source!.PartyName;
        string documentNoText = documentNo.ToString(CultureInfo.InvariantCulture);

        var doc = new CashDocumentDto(
            Id: nextId,
            Kind: r.Kind,
            DocumentNo: documentNoText,
            DocumentDate: r.DocumentDate.Date,
            PartyId: r.PartyId,
            PartyName: partyName,
            PartyDisplay: FormatParty(partyName, r.PartyId),
            CashBoxId: r.CashBoxId,
            CashBoxName: cashBoxName,
            CashBoxDisplay: FormatCashBox(cashBoxName, r.CashBoxId),
            Amount: r.Amount,
            PaymentMethod: r.PaymentMethod,
            PaymentMethodName: DocumentTextHelper.PaymentMethodText(r.PaymentMethod),
            Status: DraftStatus,
            StatusName: DocumentTextHelper.StatusText(DraftStatus),
            Notes: r.Notes,
            PurchaseInvoiceId: null,
            OriginalDocumentId: source.OriginalId,
            OriginalDocumentNo: source.DocumentNo,
            Applications: null,
            ReversalInvoiceId: invoice?.InvoiceId,
            ReversalInvoiceNo: invoice?.InvoiceNo);

        MockCashDocumentsData.Reversals.Add(doc);
        return Result<CashDocumentDto>.Success(doc);
    }

    private async Task<Result<CashDocumentDto>> UpdateReversalAsync(CashDocumentSaveRequest r)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("سند العكس غير موجود");

        // Minor #11 — المعرّف فريد على كل العكوس (الاتجاهين معاً) ⇒ البحث بالمعرّف وحده يسمح بكشف تغيير النوع.
        var list = MockCashDocumentsData.Reversals;
        int index = list.FindIndex(x => x.Id == id);
        if (index < 0)
            return Result<CashDocumentDto>.Failure("سند العكس غير موجود");

        var existing = list[index];
        if (existing.Status != DraftStatus)
            return Result<CashDocumentDto>.Failure("لا يمكن تعديل مستند عاكس مرحّل أو ملغى.");

        // Minor #2 — نفس قيود BLL (CashReversalService.UpdateAsync) وبنفس النصوص حرفياً (RULE-N167):
        // النوع والطرف والمستند الأصلي والصندوق لا تتغير بعد حفظ العكس.
        if (existing.Kind != r.Kind)
            return Result<CashDocumentDto>.Failure("لا يمكن تغيير نوع المستند لسند عكس محفوظ.");
        if (existing.PartyId != r.PartyId)
            return Result<CashDocumentDto>.Failure("لا يمكن تغيير الطرف لسند عكس محفوظ.");
        if (existing.OriginalDocumentId != r.OriginalDocumentId)
            return Result<CashDocumentDto>.Failure("لا يمكن تغيير المستند الأصلي لسند عكس محفوظ.");
        if (existing.CashBoxId != r.CashBoxId)
            return Result<CashDocumentDto>.Failure("لا يمكن تغيير الصندوق لسند عكس محفوظ.");

        var (error, source, cashBoxName, invoice) = await ValidateReversalRequestAsync(r, excludeReversalId: id);
        if (error is not null)
            return Result<CashDocumentDto>.Failure(error);

        var updated = existing with
        {
            DocumentDate = r.DocumentDate.Date,
            PartyId = r.PartyId,
            PartyName = source!.PartyName,
            PartyDisplay = FormatParty(source.PartyName, r.PartyId),
            CashBoxId = r.CashBoxId,
            CashBoxName = cashBoxName,
            CashBoxDisplay = FormatCashBox(cashBoxName, r.CashBoxId),
            Amount = r.Amount,
            PaymentMethod = r.PaymentMethod,
            PaymentMethodName = DocumentTextHelper.PaymentMethodText(r.PaymentMethod),
            Notes = r.Notes,
            OriginalDocumentId = source.OriginalId,
            OriginalDocumentNo = source.DocumentNo,
            ReversalInvoiceId = invoice?.InvoiceId,
            ReversalInvoiceNo = invoice?.InvoiceNo
        };

        list[index] = updated;
        return Result<CashDocumentDto>.Success(updated);
    }

    private async Task<Result> PostReversalAsync(CashDocumentKind kind, int id)
    {
        var list = MockCashDocumentsData.Reversals;
        int index = list.FindIndex(x => x.Kind == kind && x.Id == id);
        if (index < 0)
            return Result.Failure("سند العكس غير موجود");

        // Minor #5 — نص واحد مع BLL/الكيان: «فقط سندات العكس المسودة يمكن ترحيلها.»
        var existing = list[index];
        if (existing.Status != DraftStatus)
            return Result.Failure("فقط سندات العكس المسودة يمكن ترحيلها.");

        if (existing.Amount <= 0m)
            return Result.Failure("المبلغ يجب أن يكون أكبر من الصفر.");

        if (existing.OriginalDocumentId is not int originalId || originalId <= 0)
            return Result.Failure("يرجى اختيار المستند الأصلي.");

        var sourceResult = await GetReversalSourceAsync(kind, originalId, excludeReversalId: existing.Id);
        if (!sourceResult.IsSuccess || sourceResult.Value is null)
            return Result.Failure(sourceResult.Error ?? "المستند الأصلي غير متاح.");

        if (existing.Amount > sourceResult.Value.ReversibleRemaining)
            return Result.Failure(RemainingExceededMessage(sourceResult.Value.ReversibleRemaining));

        // R-20-3 (قرار المالك 2026-12-28): العكس المرتبط بفاتورة لا يتجاوز المخصّص القابل للعكس على تلك الفاتورة
        // (تُستثنى هذه المسودة من المحجوز — هي التي تُرحَّل الآن).
        if (existing.ReversalInvoiceId is int invoiceId)
        {
            var rows = BuildReversalInvoiceRows(kind, originalId, excludeReversalId: existing.Id);
            var invoice = rows.FirstOrDefault(x => x.InvoiceId == invoiceId);
            if (invoice is null)
                return Result.Failure("الفاتورة المرتبطة بالسند الأصلي غير صالحة.");
            if (existing.Amount > invoice.Reversible)
                return Result.Failure(InvoiceRemainingExceededMessage(invoice.Reversible));
        }

        list[index] = existing with { Status = PostedStatus, StatusName = DocumentTextHelper.StatusText(PostedStatus) };
        return Result.Success();
    }

    private static Result CancelReversalAsync(CashDocumentKind kind, int id)
    {
        var list = MockCashDocumentsData.Reversals;
        int index = list.FindIndex(x => x.Kind == kind && x.Id == id);
        if (index < 0)
            return Result.Failure("سند العكس غير موجود");

        // Minor #5 — نص واحد مع BLL/الكيان (RULE-N167 · RULE-N263)
        var existing = list[index];
        if (existing.Status == CancelledStatus)
            return Result.Failure("سند العكس ملغي بالفعل.");

        if (existing.Status == PostedStatus)
            return Result.Failure("لا يمكن إلغاء سند عكس مُرحَّل — المُرحَّل يُعكس لا يُلغى.");

        list[index] = existing with
        {
            Status = CancelledStatus,
            StatusName = DocumentTextHelper.StatusText(CancelledStatus)
        };
        return Result.Success();
    }

    // ═══════════════════════════════════════════════
    // مساعدات المستند العاكس
    // ═══════════════════════════════════════════════

    private async Task<(string? Error, CashReversalSourceDto? Source, string? CashBoxName, CashReversalInvoiceDto? Invoice)> ValidateReversalRequestAsync(
        CashDocumentSaveRequest r, int? excludeReversalId)
    {
        if (r.Amount <= 0m)
            return ("المبلغ يجب أن يكون أكبر من الصفر.", null, null, null);

        if (r.CashBoxId <= 0)
            return ("الصندوق مطلوب.", null, null, null);

        // G8-R1 — الباك-إند يفحص بـFirstOrDefaultAsync المفلتر بـIsActive (CashReversalService.cs:394) ⇒ المعطَّل يُرفض
        var cashBox = MockData.CashBoxes.FirstOrDefault(b => b.Id == r.CashBoxId && b.IsActive);
        if (cashBox is null)
            return ("الصندوق غير موجود", null, null, null);

        if (r.PaymentMethod < 1 || r.PaymentMethod > 4)
            return ("طريقة الدفع غير صالحة", null, null, null);

        if (r.OriginalDocumentId is not int originalId || originalId <= 0)
            return ("يرجى اختيار المستند الأصلي.", null, null, null);

        var sourceResult = await GetReversalSourceAsync(r.Kind, originalId, excludeReversalId);
        if (!sourceResult.IsSuccess || sourceResult.Value is null)
            return (sourceResult.Error ?? "المستند الأصلي غير متاح.", null, null, null);

        var source = sourceResult.Value;
        if (source.PartyId != r.PartyId)
        {
            string partyError = r.Kind == CashDocumentKind.CustomerReceiptReversal
                ? "المستند الأصلي لا يتبع العميل المحدد."
                : "المستند الأصلي لا يتبع المورد المحدد.";
            return (partyError, null, null, null);
        }

        if (r.Amount > source.ReversibleRemaining)
            return (RemainingExceededMessage(source.ReversibleRemaining), null, null, null);

        // R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»:
        // إن كان للسند الأصلي تخصيص قابل للعكس ⇒ اختيار الفاتورة إلزامي، والسقف = المخصّص القابل للعكس عليها.
        // والتخصيص المستنفد (القابل للعكس = 0) لا يُظهر خيارات ⇒ يُعامل كأنه بلا تخصيص (عكس على السند وحده).
        var invoiceRows = BuildReversalInvoiceRows(r.Kind, originalId, excludeReversalId);
        CashReversalInvoiceDto? invoice = null;

        if (invoiceRows.Any(x => x.Reversible > 0m))
        {
            if (r.ReversalInvoiceId is not int invoiceId || invoiceId <= 0)
                return ("يرجى اختيار الفاتورة المرتبطة بالسند الأصلي.", null, null, null);

            invoice = invoiceRows.FirstOrDefault(x => x.InvoiceId == invoiceId);
            if (invoice is null)
                return ("الفاتورة المرتبطة بالسند الأصلي غير صالحة.", null, null, null);

            if (r.Amount > invoice.Reversible)
                return (InvoiceRemainingExceededMessage(invoice.Reversible), null, null, null);
        }

        // G8-F1b نظير G8-R1 — إرسال فاتورة مرتبطة بلا تخصيص قابل للعكس = رفض صريح لا تجاهل صامت
        // (نص CashReversalService.cs:546-548 حرفياً — RULE-N167)
        if (invoice is null && r.ReversalInvoiceId is int requestedInvoiceId && requestedInvoiceId > 0)
            return ("الفاتورة المرتبطة بالسند الأصلي غير صالحة للعكس.", null, null, null);

        return (null, source, cashBox.Name, invoice);
    }

    private static string? ReversalStatusError(byte status) => status switch
    {
        DraftStatus => "لا يمكن عكس مستند غير مُرحَّل — العكس يكون للمستندات المُرحَّلة فقط.",
        CancelledStatus => "لا يمكن عكس مستند ملغي.",
        PostedStatus => null,
        _ => "لا يمكن عكس هذا المستند."
    };

    /// <summary>
    /// Minor #10 — نفس تنسيق BLL حرفياً (InvariantCulture «N2») حتى يتطابق النص بين الوضعين
    /// للحالة نفسها مهما كانت إعدادات التنسيق الحيّة (لا clsFormat.Money هنا — RULE-N167).
    /// </summary>
    private static string MoneyText(decimal value)
        => value.ToString("N2", CultureInfo.InvariantCulture);

    private static string RemainingExceededMessage(decimal remaining)
        => $"المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: {MoneyText(remaining)}).";

    /// <summary>R-20-3 — نص رفض تجاوز المخصّص القابل للعكس على الفاتورة المختارة (ثابت في التصميم §10.2).</summary>
    private static string InvoiceRemainingExceededMessage(decimal remaining)
        => $"المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: {MoneyText(remaining)}).";

    /// <summary>
    /// تخصيصات السند الأصلي على الفواتير (R-20 — قرار المالك 2026-12-28): لكل فاتورة —
    /// المخصّص الفعّال بعد العكوس المرحّلة · المُعكَس المرحّل · القابل للعكس (المخصّص الأصلي −
    /// كل العكوس غير الملغاة، مع استثناء مسودة العكس الجاري تعديلها).
    /// <para>T3: من <c>CustomerReceiptApplications</c> · T4: من <c>SupplierPayment.PurchaseInvoiceId</c> (المبلغ = مبلغ السند).</para>
    /// </summary>
    private static List<CashReversalInvoiceDto> BuildReversalInvoiceRows(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId)
    {
        var rows = new List<CashReversalInvoiceDto>();

        if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
        {
            var receipt = MockCustomerReceiptsData.Receipts.FirstOrDefault(x => x.Id == originalId);
            if (receipt?.Applications is null || receipt.Applications.Count == 0)
                return rows;

            var reversals = MockCashDocumentsData.Reversals
                .Where(x => x.Kind == reversalKind && x.OriginalDocumentId == originalId)
                .ToList();

            foreach (var group in receipt.Applications.Where(a => a.IsActive).GroupBy(a => a.SalesInvoiceId))
            {
                var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == group.Key);
                int? appInvoiceNo = group.Select(a => a.InvoiceNo).FirstOrDefault(n => n.HasValue);
                string invoiceNo = (appInvoiceNo ?? invoice?.InvoiceNo)?.ToString(CultureInfo.InvariantCulture)
                    ?? group.Key.ToString(CultureInfo.InvariantCulture);
                DateTime invoiceDate = invoice?.InvoiceDate.Date ?? receipt.ReceiptDate.Date;
                decimal originalAllocated = group.Sum(a => a.AppliedAmount);

                rows.Add(BuildReversalInvoiceRow(
                    group.Key, invoiceNo, invoiceDate, originalAllocated, reversals, excludeReversalId));
            }

            return rows;
        }

        if (reversalKind == CashDocumentKind.SupplierPaymentReversal)
        {
            var payment = MockSupplierPaymentsData.Payments.FirstOrDefault(x => x.Id == originalId);
            if (payment?.PurchaseInvoiceId is not int invoiceId || invoiceId <= 0)
                return rows;

            var invoice = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == invoiceId);
            string invoiceNo = invoice is not null
                ? invoice.InvoiceNo.ToString(CultureInfo.InvariantCulture)
                : invoiceId.ToString(CultureInfo.InvariantCulture);
            DateTime invoiceDate = invoice is not null
                ? invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue)
                : payment.PaymentDate.ToDateTime(TimeOnly.MinValue);

            var reversals = MockCashDocumentsData.Reversals
                .Where(x => x.Kind == reversalKind && x.OriginalDocumentId == originalId)
                .ToList();

            rows.Add(BuildReversalInvoiceRow(
                invoiceId, invoiceNo, invoiceDate, payment.Amount, reversals, excludeReversalId));
        }

        return rows;
    }

    private static CashReversalInvoiceDto BuildReversalInvoiceRow(
        int invoiceId,
        string invoiceNo,
        DateTime invoiceDate,
        decimal originalAllocated,
        IReadOnlyList<CashDocumentDto> originalReversals,
        int? excludeReversalId)
    {
        var onInvoice = originalReversals.Where(x => x.ReversalInvoiceId == invoiceId).ToList();

        decimal postedReversed = onInvoice
            .Where(x => x.Status == PostedStatus)
            .Sum(x => x.Amount);

        decimal reserved = onInvoice
            .Where(x => x.Status != CancelledStatus
                && (excludeReversalId is null || x.Id != excludeReversalId.Value))
            .Sum(x => x.Amount);

        return new CashReversalInvoiceDto(
            InvoiceId: invoiceId,
            InvoiceNo: invoiceNo,
            InvoiceDate: invoiceDate,
            Allocated: Math.Max(0m, MockInvoiceMath.Money(originalAllocated - postedReversed)),
            Reversed: MockInvoiceMath.Money(postedReversed),
            Reversible: Math.Max(0m, MockInvoiceMath.Money(originalAllocated - reserved)));
    }

    private static CashReversalSourceDto BuildReversalSource(
        CashDocumentKind reversalKind,
        int originalId,
        string documentNo,
        DateTime documentDate,
        int partyId,
        string? partyName,
        decimal originalAmount,
        int? excludeReversalId)
    {
        var reversals = MockCashDocumentsData.Reversals
            .Where(x => x.Kind == reversalKind
                && x.OriginalDocumentId == originalId
                && x.Status != CancelledStatus
                && (excludeReversalId is null || x.Id != excludeReversalId.Value))
            .ToList();

        decimal reversed = reversals.Sum(x => x.Amount);

        return new CashReversalSourceDto(
            OriginalId: originalId,
            DocumentNo: documentNo,
            DocumentDate: documentDate,
            PartyId: partyId,
            PartyName: partyName ?? string.Empty,
            OriginalAmount: originalAmount,
            ReversedAmount: reversed,
            ReversibleRemaining: Math.Max(0m, originalAmount - reversed),
            ReversalCount: reversals.Count);
    }

    private static int ReversalStartFor(CashDocumentKind kind)
        => kind == CashDocumentKind.CustomerReceiptReversal
            ? CustomerReceiptReversalStart
            : SupplierPaymentReversalStart;

    private static int NextReversalNumber(int start)
    {
        // Minor #11 — الرقم فريد على كل العكوس (الاتجاهين) مثل تسلسل BLL الواحد (DocumentSequenceKeys.CashReversal)
        int max = MockCashDocumentsData.Reversals
            .Select(x => int.TryParse(x.DocumentNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out int no) ? no : 0)
            .DefaultIfEmpty(0)
            .Max();

        return Math.Max(start, max + 1);
    }

    // ═══════════════════════════════════════════════
    // الخرائط والنصوص (المكان الواحد داخل الملف)
    // ═══════════════════════════════════════════════

    private static CashDocumentDto MapReceipt(CustomerReceiptDto r) => new(
        Id: r.Id,
        Kind: CashDocumentKind.CustomerReceipt,
        DocumentNo: r.ReceiptNo.ToString(CultureInfo.InvariantCulture),
        DocumentDate: r.ReceiptDate,
        PartyId: r.CustomerId,
        PartyName: r.CustomerName ?? string.Empty,
        PartyDisplay: FormatParty(r.CustomerName, r.CustomerId),
        CashBoxId: r.CashBoxId,
        CashBoxName: r.CashBoxName,
        CashBoxDisplay: FormatCashBox(r.CashBoxName, r.CashBoxId),
        Amount: r.Amount,
        PaymentMethod: r.PaymentMethod,
        PaymentMethodName: r.PaymentMethodName ?? DocumentTextHelper.PaymentMethodText(r.PaymentMethod),
        Status: r.Status,
        StatusName: r.StatusName ?? DocumentTextHelper.StatusText(r.Status),
        Notes: r.Notes,
        PurchaseInvoiceId: null,
        OriginalDocumentId: null,
        OriginalDocumentNo: null,
        Applications: r.Applications);

    private static CashDocumentDto MapPayment(SupplierPaymentDto p) => new(
        Id: p.Id,
        Kind: CashDocumentKind.SupplierPayment,
        DocumentNo: p.PaymentNo ?? string.Empty,
        DocumentDate: p.PaymentDate.ToDateTime(TimeOnly.MinValue),
        PartyId: p.SupplierId,
        PartyName: p.SupplierName ?? string.Empty,
        PartyDisplay: FormatParty(p.SupplierName, p.SupplierId),
        CashBoxId: p.CashBoxId,
        CashBoxName: CashBoxNameOf(p.CashBoxId),
        CashBoxDisplay: FormatCashBox(CashBoxNameOf(p.CashBoxId), p.CashBoxId),
        Amount: p.Amount,
        PaymentMethod: p.PaymentMethod,
        PaymentMethodName: DocumentTextHelper.PaymentMethodText(p.PaymentMethod),
        Status: p.Status,
        StatusName: p.StatusName ?? DocumentTextHelper.StatusText(p.Status),
        Notes: p.Notes,
        PurchaseInvoiceId: p.PurchaseInvoiceId,
        OriginalDocumentId: null,
        OriginalDocumentNo: null,
        Applications: null);

    private static string? CashBoxNameOf(int? cashBoxId)
        => cashBoxId is int id ? MockData.CashBoxes.FirstOrDefault(b => b.Id == id)?.Name : null;

    /// <summary>
    /// T5 — خريطة المصروف إلى صف المستند الموحّد: بلا طرف (PartyId = 0) وبلا طريقة دفع
    /// (PaymentMethod = 0) — المصروف لا يحملهما (R-11-9).
    /// </summary>
    private static CashDocumentDto MapExpense(ExpenseDto e)
    {
        string? cashBoxName = e.CashBoxName ?? CashBoxNameOf(e.CashBoxId);
        byte status = e.Status;

        return new CashDocumentDto(
            Id: e.Id,
            Kind: CashDocumentKind.Expense,
            DocumentNo: e.ExpenseNo.ToString(CultureInfo.InvariantCulture),
            DocumentDate: e.ExpenseDate,
            PartyId: 0,
            PartyName: string.Empty,
            PartyDisplay: string.Empty,
            CashBoxId: e.CashBoxId,
            CashBoxName: cashBoxName,
            CashBoxDisplay: FormatCashBox(cashBoxName, e.CashBoxId),
            Amount: e.Amount,
            PaymentMethod: 0,
            PaymentMethodName: string.Empty,
            Status: status,
            StatusName: e.StatusName ?? DocumentTextHelper.StatusText(status),
            Notes: e.Notes,
            PurchaseInvoiceId: null,
            OriginalDocumentId: null,
            OriginalDocumentNo: null,
            Applications: null);
    }

    private static string FormatParty(string? name, int id)
        => string.IsNullOrWhiteSpace(name)
            ? $"#{id}"
            : $"{name.Trim()} ({id})";

    private static string FormatCashBox(string? name, int? id)
    {
        if (id is not int boxId)
            return string.Empty;

        return string.IsNullOrWhiteSpace(name)
            ? $"صندوق #{boxId}"
            : $"{name.Trim()} ({boxId})";
    }
}
