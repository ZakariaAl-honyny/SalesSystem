using System.Globalization;
using SalesSystem.Business.Helpers;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// الغلاف المباشر للشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-084</c> · Stage B):
/// يفوّض كل تركيب إلى خدمة BLL التي تملكه بلا منطق عمل خاص (<c>RULE-N11</c>/<c>RULE-N12</c>)
/// ويمرّر <c>UserId</c> من الجلسة (<c>RULE-N13</c>):
/// <list type="bullet">
/// <item><c>T1</c> عميل+قبض ⇒ <see cref="BizInterfaces.ICustomerReceiptService"/>.</item>
/// <item><c>T2</c> مورد+صرف ⇒ <see cref="BizInterfaces.ISupplierPaymentService"/> (يُنشأ مُرحَّلاً فور الحفظ).</item>
/// <item><c>T3/T4</c> المستند العاكس ⇒ <see cref="BizInterfaces.ICashReversalService"/>.</item>
/// <item><c>T5</c> مصروف ⇒ <see cref="BizInterfaces.IExpenseService"/>.</item>
/// </list>
/// <para>
/// <b>المستندات القابلة للعكس وفواتير التخصيص:</b> عقد BLL لا يعرّض دالة مستقلة لهذه القراءات،
/// فتقرأ الخدمة سندات القبض/الصرف من خدمتيهما والمُعكَس من <c>ICashReversalService.GetAll</c>
/// (بنفس شرط «غير الملغى») — والتحقق الحاكم يبقى في <c>CashReversalService</c> داخل المعاملة عند الحفظ/الترحيل.
/// </para>
/// </summary>
public class DirectCashDocumentsService : ICashDocumentsDesktopService
{
    // نفس قيم InvoiceStatus (RULE-019) — مسودة/مرحّل/ملغي.
    private const byte DraftStatus = 1;
    private const byte PostedStatus = 2;
    private const byte CancelledStatus = 3;

    // نوع الطرف الثالث الاختياري — اصطلاح محلي مطابق لخيارات الشاشة الموحّدة (R-12): 1 عميل · 2 مورد.
    private const byte ThirdPartyKindCustomer = 1;
    private const byte ThirdPartyKindSupplier = 2;

    private const string UnknownKindError = "نوع المستند غير معروف.";

    private readonly BizInterfaces.ICustomerReceiptService _customerReceipts;
    private readonly BizInterfaces.ISupplierPaymentService _supplierPayments;
    private readonly BizInterfaces.ICashReversalService _cashReversals;
    private readonly BizInterfaces.IExpenseService _expenses;
    private readonly BizInterfaces.ICashBoxService _cashBoxes;
    private readonly BizInterfaces.IDocumentSequenceService _sequences;
    private readonly BizInterfaces.ICustomerService _customers;
    private readonly BizInterfaces.ISupplierService _suppliers;
    private readonly BizInterfaces.ISalesService _sales;
    private readonly BizInterfaces.IPurchaseService _purchases;
    private readonly ISessionService _session;

    public DirectCashDocumentsService(
        BizInterfaces.ICustomerReceiptService customerReceipts,
        BizInterfaces.ISupplierPaymentService supplierPayments,
        BizInterfaces.ICashReversalService cashReversals,
        BizInterfaces.IExpenseService expenses,
        BizInterfaces.ICashBoxService cashBoxes,
        BizInterfaces.IDocumentSequenceService sequences,
        BizInterfaces.ICustomerService customers,
        BizInterfaces.ISupplierService suppliers,
        BizInterfaces.ISalesService sales,
        BizInterfaces.IPurchaseService purchases,
        ISessionService session)
    {
        _customerReceipts = customerReceipts;
        _supplierPayments = supplierPayments;
        _cashReversals = cashReversals;
        _expenses = expenses;
        _cashBoxes = cashBoxes;
        _sequences = sequences;
        _customers = customers;
        _suppliers = suppliers;
        _sales = sales;
        _purchases = purchases;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    // ─── قراءة المستندات ───

    public Result<IReadOnlyList<CashDocumentDto>> GetAll(
        CashDocumentKind kind, int? partyId = null)
    {
        try
        {
            switch (kind)
            {
                case CashDocumentKind.CustomerReceipt:
                {
                    var result = _customerReceipts.GetAll();
                    if (!result.IsSuccess || result.Value is null)
                        return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات القبض.");

                    var cache = new Dictionary<int, string>();
                    var rows = new List<CashDocumentDto>();
                    foreach (var receipt in result.Value)
                    {
                        if (partyId is int customerId && receipt.CustomerId != customerId) continue;
                        rows.Add(MapReceipt(receipt, cache));
                    }

                    return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                }

                case CashDocumentKind.SupplierPayment:
                {
                    var result = _supplierPayments.GetAll(null, null, null, 1, int.MaxValue);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

                    var thirdPartyCache = new Dictionary<int, string>();
                    var cashBoxCache = new Dictionary<int, string?>();
                    var rows = new List<CashDocumentDto>();
                    foreach (var payment in result.Value.Items)
                    {
                        if (partyId is int supplierId && payment.SupplierId != supplierId) continue;
                        rows.Add(MapPayment(payment, thirdPartyCache, cashBoxCache));
                    }

                    return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                }

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                {
                    var reversalsResult = LoadReversals(kind);
                    if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                        return Result<IReadOnlyList<CashDocumentDto>>.Failure(
                            reversalsResult.Error ?? "تعذر تحميل سندات العكس.");

                    IEnumerable<CashDocumentDto> rows = reversalsResult.Value
                        .Select(r => MapReversal(r, kind));
                    if (partyId is int id)
                        rows = rows.Where(d => d.PartyId == id);

                    return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.ToList().AsReadOnly());
                }

                case CashDocumentKind.Expense:
                {
                    // T5 — المصروف بلا طرف، والملغى يظهر في الشبكة (includeInactive: true) كبقية المستندات.
                    var result = _expenses.GetAll(null, null, null, 1, int.MaxValue, includeInactive: true);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل المصروفات.");

                    var thirdPartyCache = new Dictionary<int, string>();
                    var cashBoxCache = new Dictionary<int, string?>();
                    var rows = new List<CashDocumentDto>();
                    foreach (var expense in result.Value.Items)
                        rows.Add(MapExpense(expense, thirdPartyCache, cashBoxCache));

                    return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                }

                default:
                    return Result<IReadOnlyList<CashDocumentDto>>.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetAllAsync failed for {Kind}", kind);
            return Result<IReadOnlyList<CashDocumentDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل المستندات.");
        }
    }

    public Result<CashDocumentDto> GetById(
        CashDocumentKind kind, int id)
    {
        try
        {
            if (id <= 0)
                return Result<CashDocumentDto>.Failure("المستند غير موجود");

            switch (kind)
            {
                case CashDocumentKind.CustomerReceipt:
                {
                    var result = _customerReceipts.GetById(id);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<CashDocumentDto>.Failure(result.Error ?? "سند القبض غير موجود");

                    return Result<CashDocumentDto>.Success(
                        MapReceipt(result.Value, new Dictionary<int, string>()));
                }

                case CashDocumentKind.SupplierPayment:
                {
                    var result = _supplierPayments.GetById(id);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<CashDocumentDto>.Failure(result.Error ?? "سند الصرف غير موجود");

                    return Result<CashDocumentDto>.Success(MapPayment(
                        result.Value, new Dictionary<int, string>(), new Dictionary<int, string?>()));
                }

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                {
                    var result = _cashReversals.GetById(id);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<CashDocumentDto>.Failure(result.Error ?? "المستند غير موجود");
                    if (!MatchesReversalKind(kind, result.Value))
                        return Result<CashDocumentDto>.Failure("المستند غير موجود");

                    return Result<CashDocumentDto>.Success(MapReversal(result.Value, kind));
                }

                case CashDocumentKind.Expense:
                {
                    var result = _expenses.GetById(id);
                    if (!result.IsSuccess || result.Value is null)
                        return Result<CashDocumentDto>.Failure(result.Error ?? "المصروف غير موجود");

                    return Result<CashDocumentDto>.Success(MapExpense(
                        result.Value, new Dictionary<int, string>(), new Dictionary<int, string?>()));
                }

                default:
                    return Result<CashDocumentDto>.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetByIdAsync failed for {Kind}/{Id}", kind, id);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تحميل المستند.");
        }
    }

    public Result<int> GetNextNumber(CashDocumentKind kind)
    {
        try
        {
            switch (kind)
            {
                case CashDocumentKind.CustomerReceipt:
                    return _sequences.PeekNext(DocumentSequenceKeys.CustomerReceipt);

                case CashDocumentKind.SupplierPayment:
                    return _sequences.PeekNext(DocumentSequenceKeys.SupplierPayment);

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                    return _cashReversals.GetNextNumber();

                case CashDocumentKind.Expense:
                    return _sequences.PeekNext(DocumentSequenceKeys.Expense);

                default:
                    return Result<int>.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetNextNumberAsync failed for {Kind}", kind);
            return Result<int>.Failure("حدث خطأ غير متوقع أثناء قراءة الرقم التالي.");
        }
    }

    // ─── الحفظ والتعديل ───

    public Result<CashDocumentDto> Create(CashDocumentSaveRequest request)
    {
        try
        {
            var (thirdPartyError, thirdPartyKind) =
                ResolveThirdPartyRequest(
                    request.ThirdPartyId, request.ThirdPartyDisplay,
                    existingThirdPartyId: null, existingThirdPartyKind: null);
            if (thirdPartyError is not null)
                return Result<CashDocumentDto>.Failure(thirdPartyError);

            switch (request.Kind)
            {
                case CashDocumentKind.CustomerReceipt:
                    return CreateCustomerReceipt(request, thirdPartyKind);

                case CashDocumentKind.SupplierPayment:
                    return CreateSupplierPayment(request, thirdPartyKind);

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                    return CreateReversal(request, thirdPartyKind);

                case CashDocumentKind.Expense:
                    return CreateExpense(request, thirdPartyKind);

                default:
                    return Result<CashDocumentDto>.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.CreateAsync failed for {Kind}", request.Kind);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء حفظ المستند.");
        }
    }

    public Result<CashDocumentDto> Update(CashDocumentSaveRequest request)
    {
        try
        {
            // Minor #8 — الطرف الثالث المرتبط سابقاً ولم يتغير يُقبل ولو صار غير نشط (نفس قاعدة BLL)
            var (existingThirdPartyId, existingThirdPartyKind) =
                FindExistingThirdParty(request.Kind, request.Id);
            var (thirdPartyError, thirdPartyKind) =
                ResolveThirdPartyRequest(
                    request.ThirdPartyId, request.ThirdPartyDisplay,
                    existingThirdPartyId, existingThirdPartyKind);
            if (thirdPartyError is not null)
                return Result<CashDocumentDto>.Failure(thirdPartyError);

            switch (request.Kind)
            {
                case CashDocumentKind.CustomerReceipt:
                    return UpdateCustomerReceipt(request, thirdPartyKind);

                case CashDocumentKind.SupplierPayment:
                    return Result<CashDocumentDto>.Failure("لا يمكن تعديل سند صرف مرحّل — يجب عكسه بمستند عكس");

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                    return UpdateReversal(request, thirdPartyKind);

                case CashDocumentKind.Expense:
                    return UpdateExpense(request, thirdPartyKind);

                default:
                    return Result<CashDocumentDto>.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.UpdateAsync failed for {Kind}", request.Kind);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تحديث المستند.");
        }
    }

    private Result<CashDocumentDto> CreateCustomerReceipt(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        // TASK-084 — Major #3: السند + تخصيصه في معاملة BLL واحدة (RULE-N213: فشل التخصيص يتراجع بالكامل
        // فلا يبقى سند ملغى برقم مستهلك — ولا تعويض يدوي هنا: الغلاف رقيق RULE-N11)
        var created = _customerReceipts.CreateDraftWithApplication(
            new CreateCustomerReceiptRequest(
                CustomerId: r.PartyId,
                CashBoxId: r.CashBoxId,
                Amount: r.Amount,
                Notes: r.Notes,
                PaymentMethod: r.PaymentMethod,
                ReceiptNo: r.DocumentNo,
                ReceiptDate: r.DocumentDate,
                ThirdPartyId: r.ThirdPartyId,
                ThirdPartyKind: thirdPartyKind),
            r.LinkedInvoiceId,
            r.LinkedInvoiceId.HasValue ? r.Amount : null,
            UserId);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند القبض.");

        return Result<CashDocumentDto>.Success(
            MapReceipt(created.Value, new Dictionary<int, string>()));
    }

    private Result<CashDocumentDto> UpdateCustomerReceipt(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("سند القبض غير موجود");

        // TASK-084 — Major #3: تحديث السند + إدارة التخصيص (حذف القديم/إنشاء الجديد/إزالة عند عدم الربط)
        // في معاملة BLL واحدة — لا 3–4 معاملات ولا تعويض يدوي هنا (RULE-N11/N12).
        var updated = _customerReceipts.UpdateDraftWithApplication(
            id,
            new UpdateCustomerReceiptRequest(
                r.CashBoxId, r.Amount, r.Notes, r.PaymentMethod, r.ThirdPartyId, thirdPartyKind),
            r.LinkedInvoiceId,
            r.LinkedInvoiceId.HasValue ? r.Amount : null,
            UserId);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(updated.Error ?? "تعذر تحديث سند القبض.");

        return Result<CashDocumentDto>.Success(
            MapReceipt(updated.Value, new Dictionary<int, string>()));
    }

    private Result<CashDocumentDto> CreateSupplierPayment(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        var created = _supplierPayments.Create(
            new CreateSupplierPaymentRequest(
                SupplierId: r.PartyId,
                Amount: r.Amount,
                PaymentMethod: (SalesSystem.DTO.Enums.PaymentMethod)r.PaymentMethod,
                PaymentDate: r.DocumentDate,
                PurchaseInvoiceId: r.PurchaseInvoiceId,
                CashBoxId: r.CashBoxId,
                Notes: r.Notes,
                PaymentNo: r.DocumentNo,
                ThirdPartyId: r.ThirdPartyId,
                ThirdPartyKind: thirdPartyKind),
            UserId);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند الصرف.");

        return Result<CashDocumentDto>.Success(MapPayment(
            created.Value, new Dictionary<int, string>(), new Dictionary<int, string?>()));
    }

    private Result<CashDocumentDto> CreateExpense(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        var created = _expenses.Create(
            new CreateExpenseRequest(
                r.DocumentDate, r.CashBoxId, r.Amount, r.Notes, r.DocumentNo, r.ThirdPartyId, thirdPartyKind),
            UserId);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ المصروف.");

        return Result<CashDocumentDto>.Success(MapExpense(
            created.Value, new Dictionary<int, string>(), new Dictionary<int, string?>()));
    }

    private Result<CashDocumentDto> UpdateExpense(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("المصروف غير موجود");

        var updated = _expenses.Update(
            id,
            new UpdateExpenseRequest(
                r.DocumentDate, r.CashBoxId, r.Amount, r.Notes, r.ThirdPartyId, thirdPartyKind),
            UserId);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(
                updated.Error ?? "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط");

        return Result<CashDocumentDto>.Success(MapExpense(
            updated.Value, new Dictionary<int, string>(), new Dictionary<int, string?>()));
    }

    private Result<CashDocumentDto> CreateReversal(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        byte? direction = ReversalDirectionOf(r.Kind);
        if (direction is null)
            return Result<CashDocumentDto>.Failure(UnknownKindError);

        var created = _cashReversals.Create(
            new CreateCashReversalRequest(
                Direction: direction.Value,
                OriginalDocumentId: r.OriginalDocumentId ?? 0,
                PartyId: r.PartyId,
                Amount: r.Amount,
                CashBoxId: r.CashBoxId,
                PaymentMethod: r.PaymentMethod,
                ReversalDate: DateOnly.FromDateTime(r.DocumentDate),
                OriginalInvoiceId: r.ReversalInvoiceId,
                Notes: r.Notes,
                ThirdPartyId: r.ThirdPartyId,
                ThirdPartyKind: thirdPartyKind,
                DocumentNo: r.DocumentNo),
            UserId);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ مستند العكس.");

        return Result<CashDocumentDto>.Success(MapReversal(created.Value, r.Kind));
    }

    private Result<CashDocumentDto> UpdateReversal(
        CashDocumentSaveRequest r, byte? thirdPartyKind)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("المستند غير موجود");

        byte? direction = ReversalDirectionOf(r.Kind);
        if (direction is null)
            return Result<CashDocumentDto>.Failure(UnknownKindError);

        var updated = _cashReversals.Update(
            id,
            new UpdateCashReversalRequest(
                Direction: direction.Value,
                OriginalDocumentId: r.OriginalDocumentId ?? 0,
                PartyId: r.PartyId,
                Amount: r.Amount,
                CashBoxId: r.CashBoxId,
                PaymentMethod: r.PaymentMethod,
                ReversalDate: DateOnly.FromDateTime(r.DocumentDate),
                OriginalInvoiceId: r.ReversalInvoiceId,
                Notes: r.Notes,
                ThirdPartyId: r.ThirdPartyId,
                ThirdPartyKind: thirdPartyKind),
            UserId);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(updated.Error ?? "تعذر تحديث مستند العكس.");

        return Result<CashDocumentDto>.Success(MapReversal(updated.Value, r.Kind));
    }

    // ─── الترحيل والإلغاء ───

    public Result Post(CashDocumentKind kind, int id)
    {
        try
        {
            switch (kind)
            {
                case CashDocumentKind.CustomerReceipt:
                    return _customerReceipts.Post(id, UserId);

                case CashDocumentKind.SupplierPayment:
                    return Result.Failure("سند الصرف يُرحَّل فور الحفظ ولا يحتاج ترحيلاً.");

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                    return _cashReversals.Post(id, UserId);

                case CashDocumentKind.Expense:
                {
                    var result = _expenses.Post(id, UserId);
                    return result.IsSuccess
                        ? Result.Success()
                        : Result.Failure(result.Error ?? "فقط المصروفات المسودة يمكن ترحيلها.");
                }

                default:
                    return Result.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.PostAsync failed for {Kind}/{Id}", kind, id);
            return Result.Failure("حدث خطأ غير متوقع أثناء ترحيل المستند.");
        }
    }

    public Result Cancel(CashDocumentKind kind, int id)
    {
        try
        {
            switch (kind)
            {
                case CashDocumentKind.CustomerReceipt:
                    return _customerReceipts.Cancel(id, UserId);

                case CashDocumentKind.SupplierPayment:
                    return _supplierPayments.Cancel(id, UserId);

                case CashDocumentKind.CustomerReceiptReversal:
                case CashDocumentKind.SupplierPaymentReversal:
                    return _cashReversals.Cancel(id, UserId);

                case CashDocumentKind.Expense:
                {
                    var result = _expenses.Cancel(id);
                    return result.IsSuccess
                        ? Result.Success()
                        : Result.Failure(result.Error ?? "تعذر إلغاء المصروف.");
                }

                default:
                    return Result.Failure(UnknownKindError);
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.CancelAsync failed for {Kind}/{Id}", kind, id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إلغاء المستند.");
        }
    }

    // ─── التخصيص (T1) ───

    public Result<CashDocumentDto> AddAllocation(
        int receiptId, int salesInvoiceId, decimal appliedAmount)
    {
        try
        {
            var result = _customerReceipts.AddApplication(
                receiptId,
                new AddReceiptApplicationRequest(receiptId, salesInvoiceId, appliedAmount));

            if (!result.IsSuccess || result.Value is null)
                return Result<CashDocumentDto>.Failure(result.Error ?? "تعذر تخصيص المبلغ.");

            return Result<CashDocumentDto>.Success(
                MapReceipt(result.Value, new Dictionary<int, string>()));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.AddAllocationAsync failed for receipt {ReceiptId}", receiptId);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تخصيص المبلغ.");
        }
    }

    // ─── خيارات الطرف الثالث الموحّدة (عملاء + موردون نشطون — R-12 · RULE-N264) ───

    public Result<IReadOnlyList<CashThirdPartyOptionDto>> GetThirdPartyOptions()
    {
        try
        {
            var options = new List<CashThirdPartyOptionDto>();

            var customers = _customers.GetAll(null, 1, int.MaxValue, includeInactive: false);
            if (!customers.IsSuccess || customers.Value is null)
                return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Failure(
                    customers.Error ?? "تعذر تحميل قائمة العملاء.");

            foreach (var customer in customers.Value.Items.Where(c => c.IsActive))
                options.Add(new CashThirdPartyOptionDto(
                    customer.Id, customer.Id, false, FormatParty(customer.Name, customer.Id)));

            var suppliers = _suppliers.GetAll(null, 1, int.MaxValue, includeInactive: false);
            if (!suppliers.IsSuccess || suppliers.Value is null)
                return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Failure(
                    suppliers.Error ?? "تعذر تحميل قائمة الموردين.");

            foreach (var supplier in suppliers.Value.Items.Where(s => s.IsActive))
                options.Add(new CashThirdPartyOptionDto(
                    -supplier.Id, supplier.Id, true, FormatParty(supplier.Name, supplier.Id)));

            return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Success(options.AsReadOnly());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetThirdPartyOptionsAsync failed");
            return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل قائمة الأطراف.");
        }
    }

    /// <summary>
    /// تحقق الطرف الثالث الاختياري (R-12) بنفس نص الـMock: إن أُرسل معرّف يجب أن يطابق طرفاً
    /// نشطاً (عميل أو مورد) — ويُشتق نوعه (1 عميل · 2 مورد) من مطابقة «الاسم (الرقم)».
    /// Minor #8: النوع المُشتق/المحفوظ يجب أن يكون ∈ {1,2}، وإن كان المعرّف نفسه مرتبطاً سابقاً
    /// بالمستند ولم يتغير يُقبل ولو صار غير نشط (نفس قاعدة CashReversalService.ValidateAsync).
    /// </summary>
    private (string? Error, byte? Kind) ResolveThirdPartyRequest(
        int? thirdPartyId, string? thirdPartyDisplay,
        int? existingThirdPartyId, byte? existingThirdPartyKind)
    {
        if (thirdPartyId is not int id || id <= 0)
            return (null, null);

        if (existingThirdPartyId == id)
        {
            return existingThirdPartyKind is null or ThirdPartyKindCustomer or ThirdPartyKindSupplier
                ? (null, existingThirdPartyKind)
                : ("الطرف الثالث غير موجود.", null);
        }

        var candidates = new List<(string Display, byte Kind)>();

        var customer = _customers.GetById(id);
        if (customer.IsSuccess && customer.Value is { IsActive: true } c)
            candidates.Add((FormatParty(c.Name, c.Id), ThirdPartyKindCustomer));

        var supplier = _suppliers.GetById(id);
        if (supplier.IsSuccess && supplier.Value is { IsActive: true } s)
            candidates.Add((FormatParty(s.Name, s.Id), ThirdPartyKindSupplier));

        if (candidates.Count == 0)
            return ("الطرف الثالث غير موجود.", null);

        string? requested = string.IsNullOrWhiteSpace(thirdPartyDisplay) ? null : thirdPartyDisplay.Trim();
        if (requested is null)
            return (null, candidates[0].Kind);

        foreach (var candidate in candidates)
        {
            if (string.Equals(candidate.Display, requested, StringComparison.Ordinal))
                return (null, candidate.Kind);
        }

        return ("الطرف الثالث غير موجود.", null);
    }

    /// <summary>
    /// الطرف الثالث المحفوظ حالياً على المستند (Minor #8): يُقرأ من خدمته حسب النوع —
    /// ويُقبل كما هو عند التعديل إن لم يتغير (حتى لو صار الطرف غير نشط).
    /// </summary>
    private (int? Id, byte? Kind) FindExistingThirdParty(
        CashDocumentKind kind, int? id)
    {
        if (id is not int documentId || documentId <= 0)
            return (null, null);

        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
            {
                var result = _customerReceipts.GetById(documentId);
                return result.IsSuccess && result.Value is not null
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
            {
                var result = _cashReversals.GetById(documentId);
                return result.IsSuccess && result.Value is not null && MatchesReversalKind(kind, result.Value)
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            case CashDocumentKind.Expense:
            {
                var result = _expenses.GetById(documentId);
                return result.IsSuccess && result.Value is not null
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            default:
                return (null, null);
        }
    }

    // ─── المستندات القابلة للعكس (T3/T4) ───

    public Result<IReadOnlyList<CashReversalSourceDto>> GetReversalSources(
        CashDocumentKind reversalKind, int partyId)
    {
        try
        {
            if (partyId <= 0)
                return Result<IReadOnlyList<CashReversalSourceDto>>.Failure("يرجى اختيار الطرف أولاً.");

            var reversalsResult = LoadReversals(reversalKind);
            if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                    reversalsResult.Error ?? UnknownKindError);
            var reversals = reversalsResult.Value;

            if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
            {
                var result = _customerReceipts.GetAll();
                if (!result.IsSuccess || result.Value is null)
                    return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                        result.Error ?? "تعذر تحميل سندات القبض.");

                var sources = result.Value
                    .Where(r => r.Status == PostedStatus && r.CustomerId == partyId)
                    .Select(r => BuildReversalSource(
                        r.Id,
                        r.ReceiptNo.ToString(CultureInfo.InvariantCulture),
                        r.ReceiptDate,
                        r.CustomerId,
                        r.CustomerName,
                        r.Amount,
                        reversals,
                        excludeReversalId: null))
                    .Where(s => s.ReversibleRemaining > 0m)
                    .ToList();

                return Result<IReadOnlyList<CashReversalSourceDto>>.Success(sources.AsReadOnly());
            }

            if (reversalKind == CashDocumentKind.SupplierPaymentReversal)
            {
                // BLL يرشّح بالبحث النصي فقط ⇒ الجلب كامل والترشيح بالطرف في الذاكرة (نفس DirectSupplierPaymentService).
                var result = _supplierPayments.GetAll(null, null, null, 1, int.MaxValue);
                if (!result.IsSuccess || result.Value is null)
                    return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                        result.Error ?? "تعذر تحميل سندات الصرف.");

                var sources = result.Value.Items
                    .Where(p => p.Status == PostedStatus && p.SupplierId == partyId)
                    .Select(p => BuildReversalSource(
                        p.Id,
                        p.PaymentNo ?? string.Empty,
                        p.PaymentDate.ToDateTime(TimeOnly.MinValue),
                        p.SupplierId,
                        p.SupplierName,
                        p.Amount,
                        reversals,
                        excludeReversalId: null))
                    .Where(s => s.ReversibleRemaining > 0m)
                    .ToList();

                return Result<IReadOnlyList<CashReversalSourceDto>>.Success(sources.AsReadOnly());
            }

            return Result<IReadOnlyList<CashReversalSourceDto>>.Failure("نوع المستند العاكس غير معروف.");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalSourcesAsync failed for {Kind}", reversalKind);
            return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل المستندات القابلة للعكس.");
        }
    }

    public Result<CashReversalSourceDto> GetReversalSource(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null)
    {
        try
        {
            var reversalsResult = LoadReversals(reversalKind);
            if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                return Result<CashReversalSourceDto>.Failure(reversalsResult.Error ?? UnknownKindError);
            var reversals = reversalsResult.Value;

            if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
            {
                var result = _customerReceipts.GetById(originalId);
                if (!result.IsSuccess || result.Value is null)
                    return SourceNotFoundOrReversal(originalId);

                if (ReversalStatusError(result.Value.Status) is { } statusError)
                    return Result<CashReversalSourceDto>.Failure(statusError);

                return Result<CashReversalSourceDto>.Success(BuildReversalSource(
                    result.Value.Id,
                    result.Value.ReceiptNo.ToString(CultureInfo.InvariantCulture),
                    result.Value.ReceiptDate,
                    result.Value.CustomerId,
                    result.Value.CustomerName,
                    result.Value.Amount,
                    reversals,
                    excludeReversalId));
            }

            if (reversalKind == CashDocumentKind.SupplierPaymentReversal)
            {
                var result = _supplierPayments.GetById(originalId);
                if (!result.IsSuccess || result.Value is null)
                    return SourceNotFoundOrReversal(originalId);

                if (ReversalStatusError(result.Value.Status) is { } statusError)
                    return Result<CashReversalSourceDto>.Failure(statusError);

                return Result<CashReversalSourceDto>.Success(BuildReversalSource(
                    result.Value.Id,
                    result.Value.PaymentNo ?? string.Empty,
                    result.Value.PaymentDate.ToDateTime(TimeOnly.MinValue),
                    result.Value.SupplierId,
                    result.Value.SupplierName,
                    result.Value.Amount,
                    reversals,
                    excludeReversalId));
            }

            return Result<CashReversalSourceDto>.Failure("نوع المستند العاكس غير معروف.");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalSourceAsync failed for {Kind}/{Id}", reversalKind, originalId);
            return Result<CashReversalSourceDto>.Failure("حدث خطأ غير متوقع أثناء تحميل المستند الأصلي.");
        }
    }

    public Result<IReadOnlyList<CashReversalInvoiceDto>> GetReversalInvoices(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null)
    {
        try
        {
            if (originalId <= 0)
                return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("يرجى اختيار المستند الأصلي.");

            if (reversalKind is not (CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal))
                return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("نوع المستند العاكس غير معروف.");

            var reversalsResult = LoadReversals(reversalKind);
            if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure(
                    reversalsResult.Error ?? UnknownKindError);
            var reversals = reversalsResult.Value;

            var rows = new List<CashReversalInvoiceDto>();

            if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
            {
                var result = _customerReceipts.GetById(originalId);
                if (result.IsSuccess && result.Value is not null)
                {
                    var receipt = result.Value;
                    var activeApplications = (receipt.Applications ?? new List<CustomerReceiptApplicationDto>())
                        .Where(a => a.IsActive)
                        .ToList();

                    foreach (var group in activeApplications.GroupBy(a => a.SalesInvoiceId))
                    {
                        var invoiceResult = _sales.GetById(group.Key);
                        int? applicationInvoiceNo = group.Select(a => a.InvoiceNo).FirstOrDefault(n => n.HasValue);
                        int? resolvedInvoiceNo = applicationInvoiceNo
                            ?? (invoiceResult.IsSuccess && invoiceResult.Value is not null
                                ? invoiceResult.Value.InvoiceNo
                                : null);
                        string invoiceNo = resolvedInvoiceNo?.ToString(CultureInfo.InvariantCulture)
                            ?? group.Key.ToString(CultureInfo.InvariantCulture);
                        DateTime invoiceDate = invoiceResult.IsSuccess && invoiceResult.Value is not null
                            ? invoiceResult.Value.InvoiceDate.Date
                            : receipt.ReceiptDate.Date;

                        rows.Add(BuildReversalInvoiceRow(
                            group.Key, invoiceNo, invoiceDate,
                            group.Sum(a => a.AppliedAmount),
                            reversals, originalId, excludeReversalId));
                    }
                }
            }
            else
            {
                var result = _supplierPayments.GetById(originalId);
                if (result.IsSuccess && result.Value is not null
                    && result.Value.PurchaseInvoiceId is int purchaseInvoiceId && purchaseInvoiceId > 0)
                {
                    var payment = result.Value;
                    var invoiceResult = _purchases.GetById(purchaseInvoiceId);
                    string invoiceNo = invoiceResult.IsSuccess && invoiceResult.Value is not null
                        ? invoiceResult.Value.InvoiceNo.ToString(CultureInfo.InvariantCulture)
                        : purchaseInvoiceId.ToString(CultureInfo.InvariantCulture);
                    DateTime invoiceDate = invoiceResult.IsSuccess && invoiceResult.Value is not null
                        ? invoiceResult.Value.InvoiceDate.ToDateTime(TimeOnly.MinValue)
                        : payment.PaymentDate.ToDateTime(TimeOnly.MinValue);

                    rows.Add(BuildReversalInvoiceRow(
                        purchaseInvoiceId, invoiceNo, invoiceDate, payment.Amount,
                        reversals, originalId, excludeReversalId));
                }
            }

            var filtered = rows.Where(x => x.Reversible > 0m).ToList();
            return Result<IReadOnlyList<CashReversalInvoiceDto>>.Success(filtered.AsReadOnly());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalInvoicesAsync failed for {Kind}/{Id}", reversalKind, originalId);
            return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل فواتير السند الأصلي.");
        }
    }

    // ─── مساعدات المستند العاكس ───

    private Result<List<CashReversalDto>> LoadReversals(
        CashDocumentKind reversalKind)
    {
        byte? direction = ReversalDirectionOf(reversalKind);
        if (direction is null)
            return Result<List<CashReversalDto>>.Failure("نوع المستند العاكس غير معروف.");

        var result = _cashReversals.GetAll(direction: direction);
        if (!result.IsSuccess || result.Value is null)
            return Result<List<CashReversalDto>>.Failure(result.Error ?? "تعذر تحميل سندات العكس.");

        return Result<List<CashReversalDto>>.Success(result.Value);
    }

    private Result<CashReversalSourceDto> SourceNotFoundOrReversal(
        int originalId)
    {
        var reversal = _cashReversals.GetById(originalId);
        return Result<CashReversalSourceDto>.Failure(reversal.IsSuccess
            ? "لا يمكن عكس مستند عاكس — العكس يكون للسندات الأصلية فقط."
            : "المستند الأصلي غير موجود");
    }

    private static string? ReversalStatusError(byte status) => status switch
    {
        DraftStatus => "لا يمكن عكس مستند غير مُرحَّل — العكس يكون للمستندات المُرحَّلة فقط.",
        CancelledStatus => "لا يمكن عكس مستند ملغي.",
        PostedStatus => null,
        _ => "لا يمكن عكس هذا المستند."
    };

    private static byte? ReversalDirectionOf(CashDocumentKind kind) => kind switch
    {
        CashDocumentKind.CustomerReceiptReversal => (byte)CashReversalDirection.CustomerReceiptReversal,
        CashDocumentKind.SupplierPaymentReversal => (byte)CashReversalDirection.SupplierPaymentReversal,
        _ => null
    };

    private static bool MatchesReversalKind(CashDocumentKind kind, CashReversalDto reversal)
        => ReversalDirectionOf(kind) is byte direction && reversal.Direction == direction;

    private static CashReversalSourceDto BuildReversalSource(
        int originalId,
        string documentNo,
        DateTime documentDate,
        int partyId,
        string? partyName,
        decimal originalAmount,
        IReadOnlyList<CashReversalDto> reversals,
        int? excludeReversalId)
    {
        var relevant = reversals
            .Where(x => x.OriginalDocumentId == originalId
                && x.Status != CancelledStatus
                && (excludeReversalId is null || x.Id != excludeReversalId.Value))
            .ToList();

        decimal reversed = FinancialRounding.Money(relevant.Sum(x => x.Amount));

        return new CashReversalSourceDto(
            OriginalId: originalId,
            DocumentNo: documentNo,
            DocumentDate: documentDate,
            PartyId: partyId,
            PartyName: partyName ?? string.Empty,
            OriginalAmount: originalAmount,
            ReversedAmount: reversed,
            ReversibleRemaining: Math.Max(0m, FinancialRounding.Money(originalAmount - reversed)),
            ReversalCount: relevant.Count);
    }

    private static CashReversalInvoiceDto BuildReversalInvoiceRow(
        int invoiceId,
        string invoiceNo,
        DateTime invoiceDate,
        decimal originalAllocated,
        IReadOnlyList<CashReversalDto> reversals,
        int originalId,
        int? excludeReversalId)
    {
        var onInvoice = reversals
            .Where(x => x.OriginalDocumentId == originalId && x.OriginalInvoiceId == invoiceId)
            .ToList();

        decimal postedReversed = FinancialRounding.Money(onInvoice
            .Where(x => x.Status == PostedStatus)
            .Sum(x => x.Amount));

        decimal reserved = FinancialRounding.Money(onInvoice
            .Where(x => x.Status != CancelledStatus
                && (excludeReversalId is null || x.Id != excludeReversalId.Value))
            .Sum(x => x.Amount));

        return new CashReversalInvoiceDto(
            InvoiceId: invoiceId,
            InvoiceNo: invoiceNo,
            InvoiceDate: invoiceDate,
            Allocated: Math.Max(0m, FinancialRounding.Money(originalAllocated - postedReversed)),
            Reversed: postedReversed,
            Reversible: Math.Max(0m, FinancialRounding.Money(originalAllocated - reserved)));
    }

    // ─── الخرائط: BLL DTO → صف المستند الموحّد ───

    private CashDocumentDto MapReceipt(
        CustomerReceiptDto r, Dictionary<int, string> thirdPartyCache)
    {
        return new CashDocumentDto(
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
            PaymentMethodName: string.IsNullOrWhiteSpace(r.PaymentMethodName)
                ? DocumentTextHelper.PaymentMethodText(r.PaymentMethod)
                : r.PaymentMethodName!,
            Status: r.Status,
            StatusName: string.IsNullOrWhiteSpace(r.StatusName)
                ? DocumentTextHelper.StatusText(r.Status)
                : r.StatusName!,
            Notes: r.Notes,
            PurchaseInvoiceId: null,
            OriginalDocumentId: null,
            OriginalDocumentNo: null,
            Applications: r.Applications,
            ThirdPartyId: r.ThirdPartyId,
            ThirdPartyDisplay: ResolveThirdPartyDisplay(
                r.ThirdPartyId, r.ThirdPartyKind, thirdPartyCache));
    }

    private CashDocumentDto MapPayment(
        SupplierPaymentDto p,
        Dictionary<int, string> thirdPartyCache,
        Dictionary<int, string?> cashBoxCache)
    {
        string? cashBoxName = p.CashBoxId is int boxId
            ? ResolveCashBoxName(boxId, cashBoxCache)
            : null;

        return new CashDocumentDto(
            Id: p.Id,
            Kind: CashDocumentKind.SupplierPayment,
            DocumentNo: p.PaymentNo ?? string.Empty,
            DocumentDate: p.PaymentDate.ToDateTime(TimeOnly.MinValue),
            PartyId: p.SupplierId,
            PartyName: p.SupplierName ?? string.Empty,
            PartyDisplay: FormatParty(p.SupplierName, p.SupplierId),
            CashBoxId: p.CashBoxId,
            CashBoxName: cashBoxName,
            CashBoxDisplay: FormatCashBox(cashBoxName, p.CashBoxId),
            Amount: p.Amount,
            PaymentMethod: p.PaymentMethod,
            PaymentMethodName: DocumentTextHelper.PaymentMethodText(p.PaymentMethod),
            Status: p.Status,
            StatusName: string.IsNullOrWhiteSpace(p.StatusName)
                ? DocumentTextHelper.StatusText(p.Status)
                : p.StatusName!,
            Notes: p.Notes,
            PurchaseInvoiceId: p.PurchaseInvoiceId,
            OriginalDocumentId: null,
            OriginalDocumentNo: null,
            Applications: null,
            ThirdPartyId: p.ThirdPartyId,
            ThirdPartyDisplay: ResolveThirdPartyDisplay(
                p.ThirdPartyId, p.ThirdPartyKind, thirdPartyCache));
    }

    /// <summary>
    /// T5 — خريطة المصروف إلى صف المستند الموحّد: بلا طرف (PartyId = 0) وبلا طريقة دفع
    /// (PaymentMethod = 0) — المصروف لا يحملهما (R-11-9).
    /// </summary>
    private CashDocumentDto MapExpense(
        ExpenseDto e,
        Dictionary<int, string> thirdPartyCache,
        Dictionary<int, string?> cashBoxCache)
    {
        string? cashBoxName = !string.IsNullOrWhiteSpace(e.CashBoxName)
            ? e.CashBoxName
            : ResolveCashBoxName(e.CashBoxId, cashBoxCache);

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
            Status: e.Status,
            StatusName: string.IsNullOrWhiteSpace(e.StatusName)
                ? DocumentTextHelper.StatusText(e.Status)
                : e.StatusName!,
            Notes: e.Notes,
            PurchaseInvoiceId: null,
            OriginalDocumentId: null,
            OriginalDocumentNo: null,
            Applications: null,
            ThirdPartyId: e.ThirdPartyId,
            ThirdPartyDisplay: ResolveThirdPartyDisplay(
                e.ThirdPartyId, e.ThirdPartyKind, thirdPartyCache));
    }

    private static CashDocumentDto MapReversal(CashReversalDto r, CashDocumentKind kind) => new(
        Id: r.Id,
        Kind: kind,
        DocumentNo: r.DocumentNo.ToString(CultureInfo.InvariantCulture),
        DocumentDate: r.ReversalDate.ToDateTime(TimeOnly.MinValue),
        PartyId: r.PartyId,
        PartyName: r.PartyName ?? string.Empty,
        PartyDisplay: FormatParty(r.PartyName, r.PartyId),
        CashBoxId: r.CashBoxId,
        CashBoxName: r.CashBoxName,
        CashBoxDisplay: FormatCashBox(r.CashBoxName, r.CashBoxId),
        Amount: r.Amount,
        PaymentMethod: r.PaymentMethod,
        PaymentMethodName: string.IsNullOrWhiteSpace(r.PaymentMethodName)
            ? DocumentTextHelper.PaymentMethodText(r.PaymentMethod)
            : r.PaymentMethodName!,
        Status: r.Status,
        StatusName: string.IsNullOrWhiteSpace(r.StatusName)
            ? DocumentTextHelper.StatusText(r.Status)
            : r.StatusName!,
        Notes: r.Notes,
        PurchaseInvoiceId: null,
        OriginalDocumentId: r.OriginalDocumentId,
        OriginalDocumentNo: r.OriginalDocumentNo,
        Applications: null,
        ThirdPartyId: r.ThirdPartyId,
        ThirdPartyDisplay: r.ThirdPartyDisplay,
        ReversalInvoiceId: r.OriginalInvoiceId,
        ReversalInvoiceNo: r.InvoiceNo);

    // ─── مساعدات الاسم/الإظهار ───

    private string? ResolveThirdPartyDisplay(
        int? thirdPartyId, byte? kind, Dictionary<int, string> cache)
    {
        if (thirdPartyId is not int id || id <= 0) return null;
        if (cache.TryGetValue(id, out var cached)) return cached;

        string? name = null;
        if (kind == ThirdPartyKindSupplier)
        {
            var supplier = _suppliers.GetById(id);
            if (supplier.IsSuccess && supplier.Value is not null) name = supplier.Value.Name;
        }
        else
        {
            var customer = _customers.GetById(id);
            if (customer.IsSuccess && customer.Value is not null)
            {
                name = customer.Value.Name;
            }
            else
            {
                var supplier = _suppliers.GetById(id);
                if (supplier.IsSuccess && supplier.Value is not null) name = supplier.Value.Name;
            }
        }

        string display = string.IsNullOrWhiteSpace(name) ? $"#{id}" : $"{name.Trim()} ({id})";
        cache[id] = display;
        return display;
    }

    private string? ResolveCashBoxName(
        int cashBoxId, Dictionary<int, string?> cache)
    {
        if (cache.TryGetValue(cashBoxId, out var cached)) return cached;

        var result = _cashBoxes.GetById(cashBoxId);
        string? name = result.IsSuccess && result.Value is not null ? result.Value.Name : null;
        cache[cashBoxId] = name;
        return name;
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
