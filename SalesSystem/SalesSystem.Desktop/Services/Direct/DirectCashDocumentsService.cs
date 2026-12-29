using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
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
/// ويمرّر <c>UserId</c> من الجلسة و<see cref="CancellationToken"/> (<c>RULE-N13</c>):
/// <list type="bullet">
/// <item><c>T1</c> عميل+قبض ⇒ <see cref="BizInterfaces.ICustomerReceiptService"/>.</item>
/// <item><c>T2</c> مورد+صرف ⇒ <see cref="BizInterfaces.ISupplierPaymentService"/> (يُنشأ مُرحَّلاً فور الحفظ).</item>
/// <item><c>T3/T4</c> المستند العاكس ⇒ <see cref="BizInterfaces.ICashReversalService"/>.</item>
/// <item><c>T5</c> مصروف ⇒ <see cref="BizInterfaces.IExpenseService"/>.</item>
/// </list>
/// <para>
/// <b>المستندات القابلة للعكس وفواتير التخصيص:</b> عقد BLL لا يعرّض دالة مستقلة لهذه القراءات،
/// فتقرأ الخدمة سندات القبض/الصرف من خدمتيهما والمُعكَس من <c>ICashReversalService.GetAllAsync</c>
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

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ISessionService _session;

    public DirectCashDocumentsService(
        IServiceScopeFactory scopeFactory,
        ISessionService session)
    {
        _scopeFactory = scopeFactory;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    // ─── قراءة المستندات ───

    public async Task<Result<IReadOnlyList<CashDocumentDto>>> GetAllAsync(
        CashDocumentKind kind, int? partyId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                switch (kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                    {
                        var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                        var result = await receipts.GetAllAsync(ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات القبض.");

                        var cache = new Dictionary<int, string>();
                        var rows = new List<CashDocumentDto>();
                        foreach (var receipt in result.Value)
                        {
                            if (partyId is int customerId && receipt.CustomerId != customerId) continue;
                            rows.Add(await MapReceiptAsync(receipt, cache, sp, ct));
                        }

                        return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                    }

                    case CashDocumentKind.SupplierPayment:
                    {
                        var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
                        var result = await payments.GetAllAsync(null, null, null, 1, int.MaxValue, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل سندات الصرف.");

                        var thirdPartyCache = new Dictionary<int, string>();
                        var cashBoxCache = new Dictionary<int, string?>();
                        var rows = new List<CashDocumentDto>();
                        foreach (var payment in result.Value.Items)
                        {
                            if (partyId is int supplierId && payment.SupplierId != supplierId) continue;
                            rows.Add(await MapPaymentAsync(payment, thirdPartyCache, cashBoxCache, sp, ct));
                        }

                        return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                    }

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                    {
                        var reversalsResult = await LoadReversalsAsync(kind, sp, ct);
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
                        var expenses = sp.GetRequiredService<BizInterfaces.IExpenseService>();
                        var result = await expenses.GetAllAsync(null, null, null, 1, int.MaxValue, includeInactive: true, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<IReadOnlyList<CashDocumentDto>>.Failure(result.Error ?? "تعذر تحميل المصروفات.");

                        var thirdPartyCache = new Dictionary<int, string>();
                        var cashBoxCache = new Dictionary<int, string?>();
                        var rows = new List<CashDocumentDto>();
                        foreach (var expense in result.Value.Items)
                            rows.Add(await MapExpenseAsync(expense, thirdPartyCache, cashBoxCache, sp, ct));

                        return Result<IReadOnlyList<CashDocumentDto>>.Success(rows.AsReadOnly());
                    }

                    default:
                        return Result<IReadOnlyList<CashDocumentDto>>.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetAllAsync failed for {Kind}", kind);
            return Result<IReadOnlyList<CashDocumentDto>>.Failure("حدث خطأ غير متوقع أثناء تحميل المستندات.");
        }
    }

    public async Task<Result<CashDocumentDto>> GetByIdAsync(
        CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        try
        {
            if (id <= 0)
                return Result<CashDocumentDto>.Failure("المستند غير موجود");

            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                switch (kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                    {
                        var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                        var result = await receipts.GetByIdAsync(id, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<CashDocumentDto>.Failure(result.Error ?? "سند القبض غير موجود");

                        return Result<CashDocumentDto>.Success(
                            await MapReceiptAsync(result.Value, new Dictionary<int, string>(), sp, ct));
                    }

                    case CashDocumentKind.SupplierPayment:
                    {
                        var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
                        var result = await payments.GetByIdAsync(id, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<CashDocumentDto>.Failure(result.Error ?? "سند الصرف غير موجود");

                        return Result<CashDocumentDto>.Success(await MapPaymentAsync(
                            result.Value, new Dictionary<int, string>(), new Dictionary<int, string?>(), sp, ct));
                    }

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                    {
                        var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
                        var result = await reversals.GetByIdAsync(id, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<CashDocumentDto>.Failure(result.Error ?? "المستند غير موجود");
                        if (!MatchesReversalKind(kind, result.Value))
                            return Result<CashDocumentDto>.Failure("المستند غير موجود");

                        return Result<CashDocumentDto>.Success(MapReversal(result.Value, kind));
                    }

                    case CashDocumentKind.Expense:
                    {
                        var expenses = sp.GetRequiredService<BizInterfaces.IExpenseService>();
                        var result = await expenses.GetByIdAsync(id, ct);
                        if (!result.IsSuccess || result.Value is null)
                            return Result<CashDocumentDto>.Failure(result.Error ?? "المصروف غير موجود");

                        return Result<CashDocumentDto>.Success(await MapExpenseAsync(
                            result.Value, new Dictionary<int, string>(), new Dictionary<int, string?>(), sp, ct));
                    }

                    default:
                        return Result<CashDocumentDto>.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetByIdAsync failed for {Kind}/{Id}", kind, id);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تحميل المستند.");
        }
    }

    public async Task<Result<int>> GetNextNumberAsync(CashDocumentKind kind, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                switch (kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                        return await sp.GetRequiredService<BizInterfaces.IDocumentSequenceService>()
                            .PeekNextAsync(DocumentSequenceKeys.CustomerReceipt, ct);

                    case CashDocumentKind.SupplierPayment:
                        return await sp.GetRequiredService<BizInterfaces.IDocumentSequenceService>()
                            .PeekNextAsync(DocumentSequenceKeys.SupplierPayment, ct);

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                        return await sp.GetRequiredService<BizInterfaces.ICashReversalService>().GetNextNumberAsync(ct);

                    case CashDocumentKind.Expense:
                        return await sp.GetRequiredService<BizInterfaces.IDocumentSequenceService>()
                            .PeekNextAsync(DocumentSequenceKeys.Expense, ct);

                    default:
                        return Result<int>.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetNextNumberAsync failed for {Kind}", kind);
            return Result<int>.Failure("حدث خطأ غير متوقع أثناء قراءة الرقم التالي.");
        }
    }

    // ─── الحفظ والتعديل ───

    public async Task<Result<CashDocumentDto>> CreateAsync(CashDocumentSaveRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var (thirdPartyError, thirdPartyKind) =
                    await ResolveThirdPartyRequestAsync(
                        request.ThirdPartyId, request.ThirdPartyDisplay,
                        existingThirdPartyId: null, existingThirdPartyKind: null, sp, ct);
                if (thirdPartyError is not null)
                    return Result<CashDocumentDto>.Failure(thirdPartyError);

                switch (request.Kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                        return await CreateCustomerReceiptAsync(request, thirdPartyKind, sp, ct);

                    case CashDocumentKind.SupplierPayment:
                        return await CreateSupplierPaymentAsync(request, thirdPartyKind, sp, ct);

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                        return await CreateReversalAsync(request, thirdPartyKind, sp, ct);

                    case CashDocumentKind.Expense:
                        return await CreateExpenseAsync(request, thirdPartyKind, sp, ct);

                    default:
                        return Result<CashDocumentDto>.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.CreateAsync failed for {Kind}", request.Kind);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء حفظ المستند.");
        }
    }

    public async Task<Result<CashDocumentDto>> UpdateAsync(CashDocumentSaveRequest request, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                // Minor #8 — الطرف الثالث المرتبط سابقاً ولم يتغير يُقبل ولو صار غير نشط (نفس قاعدة BLL)
                var (existingThirdPartyId, existingThirdPartyKind) =
                    await FindExistingThirdPartyAsync(request.Kind, request.Id, sp, ct);
                var (thirdPartyError, thirdPartyKind) =
                    await ResolveThirdPartyRequestAsync(
                        request.ThirdPartyId, request.ThirdPartyDisplay,
                        existingThirdPartyId, existingThirdPartyKind, sp, ct);
                if (thirdPartyError is not null)
                    return Result<CashDocumentDto>.Failure(thirdPartyError);

                switch (request.Kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                        return await UpdateCustomerReceiptAsync(request, thirdPartyKind, sp, ct);

                    case CashDocumentKind.SupplierPayment:
                        return Result<CashDocumentDto>.Failure("لا يمكن تعديل سند صرف مرحّل — يجب عكسه بمستند عكس");

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                        return await UpdateReversalAsync(request, thirdPartyKind, sp, ct);

                    case CashDocumentKind.Expense:
                        return await UpdateExpenseAsync(request, thirdPartyKind, sp, ct);

                    default:
                        return Result<CashDocumentDto>.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.UpdateAsync failed for {Kind}", request.Kind);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تحديث المستند.");
        }
    }

    private async Task<Result<CashDocumentDto>> CreateCustomerReceiptAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();

        // TASK-084 — Major #3: السند + تخصيصه في معاملة BLL واحدة (RULE-N213: فشل التخصيص يتراجع بالكامل
        // فلا يبقى سند ملغى برقم مستهلك — ولا تعويض يدوي هنا: الغلاف رقيق RULE-N11)
        var created = await receipts.CreateDraftWithApplicationAsync(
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
            UserId, ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند القبض.");

        return Result<CashDocumentDto>.Success(
            await MapReceiptAsync(created.Value, new Dictionary<int, string>(), sp, ct));
    }

    private async Task<Result<CashDocumentDto>> UpdateCustomerReceiptAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("سند القبض غير موجود");

        var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();

        // TASK-084 — Major #3: تحديث السند + إدارة التخصيص (حذف القديم/إنشاء الجديد/إزالة عند عدم الربط)
        // في معاملة BLL واحدة — لا 3–4 معاملات ولا تعويض يدوي هنا (RULE-N11/N12).
        var updated = await receipts.UpdateDraftWithApplicationAsync(
            id,
            new UpdateCustomerReceiptRequest(
                r.CashBoxId, r.Amount, r.Notes, r.PaymentMethod, r.ThirdPartyId, thirdPartyKind),
            r.LinkedInvoiceId,
            r.LinkedInvoiceId.HasValue ? r.Amount : null,
            UserId, ct);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(updated.Error ?? "تعذر تحديث سند القبض.");

        return Result<CashDocumentDto>.Success(
            await MapReceiptAsync(updated.Value, new Dictionary<int, string>(), sp, ct));
    }

    private async Task<Result<CashDocumentDto>> CreateSupplierPaymentAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
        var created = await payments.CreateAsync(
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
            UserId, ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ سند الصرف.");

        return Result<CashDocumentDto>.Success(await MapPaymentAsync(
            created.Value, new Dictionary<int, string>(), new Dictionary<int, string?>(), sp, ct));
    }

    private async Task<Result<CashDocumentDto>> CreateExpenseAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        var expenses = sp.GetRequiredService<BizInterfaces.IExpenseService>();
        var created = await expenses.CreateAsync(
            new CreateExpenseRequest(
                r.DocumentDate, r.CashBoxId, r.Amount, r.Notes, r.DocumentNo, r.ThirdPartyId, thirdPartyKind),
            UserId, ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ المصروف.");

        return Result<CashDocumentDto>.Success(await MapExpenseAsync(
            created.Value, new Dictionary<int, string>(), new Dictionary<int, string?>(), sp, ct));
    }

    private async Task<Result<CashDocumentDto>> UpdateExpenseAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("المصروف غير موجود");

        var expenses = sp.GetRequiredService<BizInterfaces.IExpenseService>();
        var updated = await expenses.UpdateAsync(
            id,
            new UpdateExpenseRequest(
                r.DocumentDate, r.CashBoxId, r.Amount, r.Notes, r.ThirdPartyId, thirdPartyKind),
            UserId, ct);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(
                updated.Error ?? "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط");

        return Result<CashDocumentDto>.Success(await MapExpenseAsync(
            updated.Value, new Dictionary<int, string>(), new Dictionary<int, string?>(), sp, ct));
    }

    private async Task<Result<CashDocumentDto>> CreateReversalAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        byte? direction = ReversalDirectionOf(r.Kind);
        if (direction is null)
            return Result<CashDocumentDto>.Failure(UnknownKindError);

        var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
        var created = await reversals.CreateAsync(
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
            UserId, ct);

        if (!created.IsSuccess || created.Value is null)
            return Result<CashDocumentDto>.Failure(created.Error ?? "تعذر حفظ مستند العكس.");

        return Result<CashDocumentDto>.Success(MapReversal(created.Value, r.Kind));
    }

    private async Task<Result<CashDocumentDto>> UpdateReversalAsync(
        CashDocumentSaveRequest r, byte? thirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        if (r.Id is not int id || id <= 0)
            return Result<CashDocumentDto>.Failure("المستند غير موجود");

        byte? direction = ReversalDirectionOf(r.Kind);
        if (direction is null)
            return Result<CashDocumentDto>.Failure(UnknownKindError);

        var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
        var updated = await reversals.UpdateAsync(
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
            UserId, ct);

        if (!updated.IsSuccess || updated.Value is null)
            return Result<CashDocumentDto>.Failure(updated.Error ?? "تعذر تحديث مستند العكس.");

        return Result<CashDocumentDto>.Success(MapReversal(updated.Value, r.Kind));
    }

    // ─── الترحيل والإلغاء ───

    public async Task<Result> PostAsync(CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                switch (kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                        return await sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>().PostAsync(id, UserId, ct);

                    case CashDocumentKind.SupplierPayment:
                        return Result.Failure("سند الصرف يُرحَّل فور الحفظ ولا يحتاج ترحيلاً.");

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                        return await sp.GetRequiredService<BizInterfaces.ICashReversalService>().PostAsync(id, UserId, ct);

                    case CashDocumentKind.Expense:
                    {
                        var result = await sp.GetRequiredService<BizInterfaces.IExpenseService>().PostAsync(id, UserId, ct);
                        return result.IsSuccess
                            ? Result.Success()
                            : Result.Failure(result.Error ?? "فقط المصروفات المسودة يمكن ترحيلها.");
                    }

                    default:
                        return Result.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.PostAsync failed for {Kind}/{Id}", kind, id);
            return Result.Failure("حدث خطأ غير متوقع أثناء ترحيل المستند.");
        }
    }

    public async Task<Result> CancelAsync(CashDocumentKind kind, int id, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                switch (kind)
                {
                    case CashDocumentKind.CustomerReceipt:
                        return await sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>().CancelAsync(id, UserId, ct);

                    case CashDocumentKind.SupplierPayment:
                        return await sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>().CancelAsync(id, UserId, ct);

                    case CashDocumentKind.CustomerReceiptReversal:
                    case CashDocumentKind.SupplierPaymentReversal:
                        return await sp.GetRequiredService<BizInterfaces.ICashReversalService>().CancelAsync(id, UserId, ct);

                    case CashDocumentKind.Expense:
                    {
                        var result = await sp.GetRequiredService<BizInterfaces.IExpenseService>().CancelAsync(id, ct);
                        return result.IsSuccess
                            ? Result.Success()
                            : Result.Failure(result.Error ?? "تعذر إلغاء المصروف.");
                    }

                    default:
                        return Result.Failure(UnknownKindError);
                }
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.CancelAsync failed for {Kind}/{Id}", kind, id);
            return Result.Failure("حدث خطأ غير متوقع أثناء إلغاء المستند.");
        }
    }

    // ─── التخصيص (T1) ───

    public async Task<Result<CashDocumentDto>> AddAllocationAsync(
        int receiptId, int salesInvoiceId, decimal appliedAmount, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                var result = await receipts.AddApplicationAsync(
                    receiptId,
                    new AddReceiptApplicationRequest(receiptId, salesInvoiceId, appliedAmount),
                    ct);

                if (!result.IsSuccess || result.Value is null)
                    return Result<CashDocumentDto>.Failure(result.Error ?? "تعذر تخصيص المبلغ.");

                return Result<CashDocumentDto>.Success(
                    await MapReceiptAsync(result.Value, new Dictionary<int, string>(), sp, ct));
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.AddAllocationAsync failed for receipt {ReceiptId}", receiptId);
            return Result<CashDocumentDto>.Failure("حدث خطأ غير متوقع أثناء تخصيص المبلغ.");
        }
    }

    // ─── خيارات الطرف الثالث الموحّدة (عملاء + موردون نشطون — R-12 · RULE-N264) ───

    public async Task<Result<IReadOnlyList<CashThirdPartyOptionDto>>> GetThirdPartyOptionsAsync(
        CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var customerService = sp.GetRequiredService<BizInterfaces.ICustomerService>();
                var supplierService = sp.GetRequiredService<BizInterfaces.ISupplierService>();

                var options = new List<CashThirdPartyOptionDto>();

                var customers = await customerService.GetAllAsync(null, 1, int.MaxValue, includeInactive: false, ct);
                if (!customers.IsSuccess || customers.Value is null)
                    return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Failure(
                        customers.Error ?? "تعذر تحميل قائمة العملاء.");

                foreach (var customer in customers.Value.Items.Where(c => c.IsActive))
                    options.Add(new CashThirdPartyOptionDto(
                        customer.Id, customer.Id, false, FormatParty(customer.Name, customer.Id)));

                var suppliers = await supplierService.GetAllAsync(null, 1, int.MaxValue, includeInactive: false, ct);
                if (!suppliers.IsSuccess || suppliers.Value is null)
                    return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Failure(
                        suppliers.Error ?? "تعذر تحميل قائمة الموردين.");

                foreach (var supplier in suppliers.Value.Items.Where(s => s.IsActive))
                    options.Add(new CashThirdPartyOptionDto(
                        -supplier.Id, supplier.Id, true, FormatParty(supplier.Name, supplier.Id)));

                return Result<IReadOnlyList<CashThirdPartyOptionDto>>.Success(options.AsReadOnly());
            });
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
    private async Task<(string? Error, byte? Kind)> ResolveThirdPartyRequestAsync(
        int? thirdPartyId, string? thirdPartyDisplay,
        int? existingThirdPartyId, byte? existingThirdPartyKind, IServiceProvider sp, CancellationToken ct)
    {
        if (thirdPartyId is not int id || id <= 0)
            return (null, null);

        if (existingThirdPartyId == id)
        {
            return existingThirdPartyKind is null or ThirdPartyKindCustomer or ThirdPartyKindSupplier
                ? (null, existingThirdPartyKind)
                : ("الطرف الثالث غير موجود.", null);
        }

        var customerService = sp.GetRequiredService<BizInterfaces.ICustomerService>();
        var supplierService = sp.GetRequiredService<BizInterfaces.ISupplierService>();

        var candidates = new List<(string Display, byte Kind)>();

        var customer = await customerService.GetByIdAsync(id, ct);
        if (customer.IsSuccess && customer.Value is { IsActive: true } c)
            candidates.Add((FormatParty(c.Name, c.Id), ThirdPartyKindCustomer));

        var supplier = await supplierService.GetByIdAsync(id, ct);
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
    private async Task<(int? Id, byte? Kind)> FindExistingThirdPartyAsync(
        CashDocumentKind kind, int? id, IServiceProvider sp, CancellationToken ct)
    {
        if (id is not int documentId || documentId <= 0)
            return (null, null);

        switch (kind)
        {
            case CashDocumentKind.CustomerReceipt:
            {
                var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                var result = await receipts.GetByIdAsync(documentId, ct);
                return result.IsSuccess && result.Value is not null
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            case CashDocumentKind.CustomerReceiptReversal:
            case CashDocumentKind.SupplierPaymentReversal:
            {
                var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
                var result = await reversals.GetByIdAsync(documentId, ct);
                return result.IsSuccess && result.Value is not null && MatchesReversalKind(kind, result.Value)
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            case CashDocumentKind.Expense:
            {
                var expenses = sp.GetRequiredService<BizInterfaces.IExpenseService>();
                var result = await expenses.GetByIdAsync(documentId, ct);
                return result.IsSuccess && result.Value is not null
                    ? (result.Value.ThirdPartyId, result.Value.ThirdPartyKind)
                    : (null, null);
            }

            default:
                return (null, null);
        }
    }

    // ─── المستندات القابلة للعكس (T3/T4) ───

    public async Task<Result<IReadOnlyList<CashReversalSourceDto>>> GetReversalSourcesAsync(
        CashDocumentKind reversalKind, int partyId, CancellationToken ct = default)
    {
        try
        {
            if (partyId <= 0)
                return Result<IReadOnlyList<CashReversalSourceDto>>.Failure("يرجى اختيار الطرف أولاً.");

            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reversalsResult = await LoadReversalsAsync(reversalKind, sp, ct);
                if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                    return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                        reversalsResult.Error ?? UnknownKindError);
                var reversals = reversalsResult.Value;

                if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
                {
                    var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                    var result = await receipts.GetAllAsync(ct);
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
                    var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
                    var result = await payments.GetAllAsync(null, null, null, 1, int.MaxValue, ct);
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
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalSourcesAsync failed for {Kind}", reversalKind);
            return Result<IReadOnlyList<CashReversalSourceDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل المستندات القابلة للعكس.");
        }
    }

    public async Task<Result<CashReversalSourceDto>> GetReversalSourceAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reversalsResult = await LoadReversalsAsync(reversalKind, sp, ct);
                if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                    return Result<CashReversalSourceDto>.Failure(reversalsResult.Error ?? UnknownKindError);
                var reversals = reversalsResult.Value;

                if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
                {
                    var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                    var result = await receipts.GetByIdAsync(originalId, ct);
                    if (!result.IsSuccess || result.Value is null)
                        return await SourceNotFoundOrReversalAsync(originalId, sp, ct);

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
                    var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
                    var result = await payments.GetByIdAsync(originalId, ct);
                    if (!result.IsSuccess || result.Value is null)
                        return await SourceNotFoundOrReversalAsync(originalId, sp, ct);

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
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalSourceAsync failed for {Kind}/{Id}", reversalKind, originalId);
            return Result<CashReversalSourceDto>.Failure("حدث خطأ غير متوقع أثناء تحميل المستند الأصلي.");
        }
    }

    public async Task<Result<IReadOnlyList<CashReversalInvoiceDto>>> GetReversalInvoicesAsync(
        CashDocumentKind reversalKind, int originalId, int? excludeReversalId = null, CancellationToken ct = default)
    {
        try
        {
            if (originalId <= 0)
                return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("يرجى اختيار المستند الأصلي.");

            if (reversalKind is not (CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal))
                return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure("نوع المستند العاكس غير معروف.");

            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reversalsResult = await LoadReversalsAsync(reversalKind, sp, ct);
                if (!reversalsResult.IsSuccess || reversalsResult.Value is null)
                    return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure(
                        reversalsResult.Error ?? UnknownKindError);
                var reversals = reversalsResult.Value;

                var rows = new List<CashReversalInvoiceDto>();

                if (reversalKind == CashDocumentKind.CustomerReceiptReversal)
                {
                    var receipts = sp.GetRequiredService<BizInterfaces.ICustomerReceiptService>();
                    var sales = sp.GetRequiredService<BizInterfaces.ISalesService>();
                    var result = await receipts.GetByIdAsync(originalId, ct);
                    if (result.IsSuccess && result.Value is not null)
                    {
                        var receipt = result.Value;
                        var activeApplications = (receipt.Applications ?? new List<CustomerReceiptApplicationDto>())
                            .Where(a => a.IsActive)
                            .ToList();

                        foreach (var group in activeApplications.GroupBy(a => a.SalesInvoiceId))
                        {
                            var invoiceResult = await sales.GetByIdAsync(group.Key, ct);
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
                    var payments = sp.GetRequiredService<BizInterfaces.ISupplierPaymentService>();
                    var purchases = sp.GetRequiredService<BizInterfaces.IPurchaseService>();
                    var result = await payments.GetByIdAsync(originalId, ct);
                    if (result.IsSuccess && result.Value is not null
                        && result.Value.PurchaseInvoiceId is int purchaseInvoiceId && purchaseInvoiceId > 0)
                    {
                        var payment = result.Value;
                        var invoiceResult = await purchases.GetByIdAsync(purchaseInvoiceId, ct);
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
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectCashDocumentsService.GetReversalInvoicesAsync failed for {Kind}/{Id}", reversalKind, originalId);
            return Result<IReadOnlyList<CashReversalInvoiceDto>>.Failure(
                "حدث خطأ غير متوقع أثناء تحميل فواتير السند الأصلي.");
        }
    }

    // ─── مساعدات المستند العاكس ───

    private async Task<Result<List<CashReversalDto>>> LoadReversalsAsync(
        CashDocumentKind reversalKind, IServiceProvider sp, CancellationToken ct)
    {
        byte? direction = ReversalDirectionOf(reversalKind);
        if (direction is null)
            return Result<List<CashReversalDto>>.Failure("نوع المستند العاكس غير معروف.");

        var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
        var result = await reversals.GetAllAsync(direction: direction, ct: ct);
        if (!result.IsSuccess || result.Value is null)
            return Result<List<CashReversalDto>>.Failure(result.Error ?? "تعذر تحميل سندات العكس.");

        return Result<List<CashReversalDto>>.Success(result.Value);
    }

    private async Task<Result<CashReversalSourceDto>> SourceNotFoundOrReversalAsync(
        int originalId, IServiceProvider sp, CancellationToken ct)
    {
        var reversals = sp.GetRequiredService<BizInterfaces.ICashReversalService>();
        var reversal = await reversals.GetByIdAsync(originalId, ct);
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

    private async Task<CashDocumentDto> MapReceiptAsync(
        CustomerReceiptDto r, Dictionary<int, string> thirdPartyCache, IServiceProvider sp, CancellationToken ct)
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
            ThirdPartyDisplay: await ResolveThirdPartyDisplayAsync(
                r.ThirdPartyId, r.ThirdPartyKind, thirdPartyCache, sp, ct));
    }

    private async Task<CashDocumentDto> MapPaymentAsync(
        SupplierPaymentDto p,
        Dictionary<int, string> thirdPartyCache,
        Dictionary<int, string?> cashBoxCache,
        IServiceProvider sp,
        CancellationToken ct)
    {
        string? cashBoxName = p.CashBoxId is int boxId
            ? await ResolveCashBoxNameAsync(boxId, cashBoxCache, sp, ct)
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
            ThirdPartyDisplay: await ResolveThirdPartyDisplayAsync(
                p.ThirdPartyId, p.ThirdPartyKind, thirdPartyCache, sp, ct));
    }

    /// <summary>
    /// T5 — خريطة المصروف إلى صف المستند الموحّد: بلا طرف (PartyId = 0) وبلا طريقة دفع
    /// (PaymentMethod = 0) — المصروف لا يحملهما (R-11-9).
    /// </summary>
    private async Task<CashDocumentDto> MapExpenseAsync(
        ExpenseDto e,
        Dictionary<int, string> thirdPartyCache,
        Dictionary<int, string?> cashBoxCache,
        IServiceProvider sp,
        CancellationToken ct)
    {
        string? cashBoxName = !string.IsNullOrWhiteSpace(e.CashBoxName)
            ? e.CashBoxName
            : await ResolveCashBoxNameAsync(e.CashBoxId, cashBoxCache, sp, ct);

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
            ThirdPartyDisplay: await ResolveThirdPartyDisplayAsync(
                e.ThirdPartyId, e.ThirdPartyKind, thirdPartyCache, sp, ct));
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

    private async Task<string?> ResolveThirdPartyDisplayAsync(
        int? thirdPartyId, byte? kind, Dictionary<int, string> cache, IServiceProvider sp, CancellationToken ct)
    {
        if (thirdPartyId is not int id || id <= 0) return null;
        if (cache.TryGetValue(id, out var cached)) return cached;

        var supplierService = sp.GetRequiredService<BizInterfaces.ISupplierService>();
        var customerService = sp.GetRequiredService<BizInterfaces.ICustomerService>();

        string? name = null;
        if (kind == ThirdPartyKindSupplier)
        {
            var supplier = await supplierService.GetByIdAsync(id, ct);
            if (supplier.IsSuccess && supplier.Value is not null) name = supplier.Value.Name;
        }
        else
        {
            var customer = await customerService.GetByIdAsync(id, ct);
            if (customer.IsSuccess && customer.Value is not null)
            {
                name = customer.Value.Name;
            }
            else
            {
                var supplier = await supplierService.GetByIdAsync(id, ct);
                if (supplier.IsSuccess && supplier.Value is not null) name = supplier.Value.Name;
            }
        }

        string display = string.IsNullOrWhiteSpace(name) ? $"#{id}" : $"{name.Trim()} ({id})";
        cache[id] = display;
        return display;
    }

    private async Task<string?> ResolveCashBoxNameAsync(
        int cashBoxId, Dictionary<int, string?> cache, IServiceProvider sp, CancellationToken ct)
    {
        if (cache.TryGetValue(cashBoxId, out var cached)) return cached;

        var cashBoxService = sp.GetRequiredService<BizInterfaces.ICashBoxService>();
        var result = await cashBoxService.GetByIdAsync(cashBoxId, ct);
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
