using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Business.Services;

/// <summary>
/// خدمة فواتير الشراء — تدعم العملات المتعددة.
/// </summary>
public class PurchaseService : IPurchaseService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventoryService;
    private readonly IUpdateProductPricingService _pricingService;
    private readonly IDocumentSequenceService _documentSequenceService;
    private readonly IFifoAllocationService _fifoAllocationService;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly ILogger<PurchaseService> _logger;

    public PurchaseService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IUpdateProductPricingService pricingService,
        IDocumentSequenceService documentSequenceService,
        IFifoAllocationService fifoAllocationService,
        ISystemSettingsRepository systemSettingsRepo,
        ILogger<PurchaseService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _pricingService = pricingService;
        _documentSequenceService = documentSequenceService;
        _fifoAllocationService = fifoAllocationService;
        _systemSettingsRepo = systemSettingsRepo;
        _logger = logger;
    }

    public async Task<Result<PurchaseInvoiceDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        // G5-03: الفلتر العام (Status != Cancelled) يحجب الفاتورة الملغاة — نقرأ متجاهلاً الفلاتر
        // حتى تُقرأ الفاتورة الملغاة للعرض (ويبقى حارس التعديل يعمل على الحالة).
        // G5-R5a (RULE-N251): أسماء المورد/المخزن/الصنف/الوحدة تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
        // (المعطَّل كان يسقط من Include فيظهر «غير معروف») — فلا تُحمَّل نويات الأسماء هنا.
        var invoice = await _uow.PurchaseInvoices.FirstOrDefaultIgnoreFiltersAsync(
            i => i.Id == id, ct, "Items");

        if (invoice == null)
            return Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة", ErrorCodes.NotFound);

        // B1/B2: القيمة الفعلية = PaidAmount المخزَّن (المدفوع عند الإنشاء) + تخصيصات سندات الصرف المرحّلة
        var postedApplied = await SupplierPaymentApplicationCalculator.GetPostedAppliedAsync(_uow, invoice.Id, ct);
        var names = await BuildNameLookupAsync(new[] { invoice! }, ct);
        return Result<PurchaseInvoiceDto>.Success(MapToDto(invoice, names, postedApplied));
    }

    public async Task<Result<PagedResult<PurchaseInvoiceDto>>> GetAllAsync(
        int? supplierId, 
        int? status, 
        string? search = null, 
        DateTime? from = null, 
        DateTime? to = null, 
        int page = 1, 
        int pageSize = 10, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        var searchLower = string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();
        int? searchId = int.TryParse(searchLower, out var parsedId) ? parsedId : null;

        System.Linq.Expressions.Expression<System.Func<PurchaseInvoice, bool>> predicate = i =>
            (!supplierId.HasValue || i.SupplierId == supplierId.Value) &&
            (!status.HasValue || (int)i.Status == status.Value) &&
            (status.HasValue || includeInactive || i.Status != InvoiceStatus.Cancelled) &&
            (!from.HasValue || i.InvoiceDate >= DateOnly.FromDateTime(from.Value)) &&
            (!to.HasValue || i.InvoiceDate <= DateOnly.FromDateTime(to.Value)) &&
            (searchLower == null ||
             (searchId.HasValue && (i.Id == searchId.Value || i.InvoiceNo == searchId.Value)) ||
             (i.Supplier != null && i.Supplier.Name.ToLower().Contains(searchLower)) ||
             (i.Notes != null && i.Notes.ToLower().Contains(searchLower)) ||
             i.Items.Any(item =>
                 item.Product != null &&
                 item.Product.Name.ToLower().Contains(searchLower)));

        // G5-R5a (RULE-N251): نويات الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (صف الصفحة فقط) — لا Include لها
        var includes = new[] { "Items" };

        // G5-03: عند طلب الملغاة أو تضمين غير النشط يجب تجاهل الفلتر العام (Status != Cancelled) وإلا حجب النتيجة
        var ignoreQueryFilters = includeInactive || status == (int)InvoiceStatus.Cancelled;

        var (items, total) = await _uow.PurchaseInvoices.GetPagedAsync(
            predicate, q => q.OrderByDescending(i => i.InvoiceDate), page, pageSize, ct, ignoreQueryFilters, includes);

        // B1/B2: استعلام واحد لمخصصات السندات المرحّلة لكل فواتير الصفحة
        var postedAppliedByInvoice = await SupplierPaymentApplicationCalculator
            .GetPostedAppliedByInvoiceAsync(_uow, items.Select(i => i.Id).ToList(), ct);
        var names = await BuildNameLookupAsync(items, ct);
        var dtos = items
            .Select(i => MapToDto(i, names, postedAppliedByInvoice.GetValueOrDefault(i.Id, 0m)))
            .ToList();

        return Result<PagedResult<PurchaseInvoiceDto>>.Success(PagedResult<PurchaseInvoiceDto>.Create(dtos, total, page, pageSize));
    }

    public async Task<Result<PurchaseInvoiceDto>> CreateAsync(CreatePurchaseInvoiceRequest request, int userId, CancellationToken ct)
    {
        // G5: فحص مبكر للأصناف قبل المعاملة — نفس نص رفض الـMock (RULE-N167)
        // (أما حلّ الافتراضيين وفحص وجود المورد/الصندوق فيجري داخل المعاملة وقبل أي كتابة — انظر أدناه)
        if (request.Items is null || request.Items.Count == 0)
            return Result<PurchaseInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        var createResult = await _uow.ExecuteTransactionAsync<Result<PurchaseInvoiceDto>>(async () =>
        {
            try
            {
                // Resolve InvoiceNo inside transaction — ReserveAsync raises the sequence without saving (D-08)
                var invoiceNoResult = await _documentSequenceService.ReserveAsync(
                    DocumentSequenceKeys.PurchaseInvoice, request.InvoiceNo, ct);
                if (!invoiceNoResult.IsSuccess)
                {
                    return Result<PurchaseInvoiceDto>.Failure(invoiceNoResult.Error ?? "فشل في توليد رقم الفاتورة");
                }
                var invoiceNo = invoiceNoResult.Value;
                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم فاتورة ملغاة سابقاً
                var duplicateInvoiceNo = await _uow.PurchaseInvoices.AnyIgnoreFiltersAsync(i => i.InvoiceNo == invoiceNo, ct);
                if (duplicateInvoiceNo)
                {
                    return Result<PurchaseInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل");
                }

                var invoiceDate = request.InvoiceDate.HasValue ? DateOnly.FromDateTime(request.InvoiceDate.Value) : DateOnly.FromDateTime(DateTime.Today);

                // G5: حلّ الافتراضيين (المستودع المطلوب · المورد النقدي) + التحقق من وجود المورد/الصندوق قبل أي كتابة
                var (supplierId, warehouseId) = await ResolvePurchaseDefaultsAsync(
                    request.SupplierId, request.WarehouseId, (PaymentType)request.PaymentType, ct);

                if (supplierId > 0 && await _uow.Suppliers.GetByIdAsync(supplierId, ct) is null)
                    return Result<PurchaseInvoiceDto>.Failure("المورد غير موجود");
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0
                    && await _uow.CashBoxes.GetByIdAsync(request.CashBoxId.Value, ct) is null)
                    return Result<PurchaseInvoiceDto>.Failure("الصندوق غير موجود");

                // F-08-2: تمرير نوع الخصم ونسبته والمرفق — وF-09-2: خصم النسبة بلا مبلغ ثابت معه.
                var discountType = request.DiscountType.HasValue
                    ? (DiscountType)request.DiscountType.Value
                    : DiscountType.Amount;
                var invoice = PurchaseInvoice.Create(
                    supplierId: supplierId,
                    warehouseId: (short)warehouseId,
                    invoiceNo: invoiceNo,
                    invoiceDate: invoiceDate,
                    paymentType: (PaymentType)request.PaymentType,
                    discountAmount: discountType == DiscountType.Percentage ? 0m : request.DiscountAmount,
                    otherCharges: request.OtherCharges,
                    notes: request.Notes,
                    discountType: discountType,
                    discountRate: request.DiscountRate,
                    attachmentPath: request.AttachmentPath,
                    supplierInvoiceNo: request.SupplierInvoiceNo,
                    cashBoxId: request.CashBoxId
                );

                // G5-05 (RULE-N217): تاريخ الانتهاء يُكتب فقط لصنف «ينتهي؟ = نعم» وإلا يُصفَّر على السطر
                var trackExpiryByProduct = await GetTrackExpiryMapAsync(request.Items.Select(it => it.ProductId), ct);

                // TASK-070 (review Major): صفّر الخصم الثابت قبل إضافة السطور — AddItem يعيد الحساب بالخصم القديم
                // بينما المجموع الفرعي الجزئي أصغر منه فيرمي «الخصم لا يمكن أن يتجاوز…». النسبة ≤100 لا تتجاوز الجزئي.
                invoice.UpdateTotals(0m, invoice.OtherCharges, invoice.DiscountType, invoice.DiscountRate);
                foreach (var item in request.Items)
                {
                    var lineDiscountType = item.DiscountType.HasValue
                        ? (DiscountType)item.DiscountType.Value
                        : DiscountType.Amount;
                    var invoiceItem = PurchaseInvoiceLine.Create(
                        item.ProductId,
                        item.ProductUnitId,
                        item.Quantity,
                        item.UnitPrice,
                        lineDiscountType,
                        item.DiscountRate,
                        expiryDate: EffectiveExpiryDate.Resolve(
                            trackExpiryByProduct.GetValueOrDefault(item.ProductId), item.ExpiryDate)
                    );
                    invoice.AddItem(invoiceItem);
                }

                // TASK-070 (review Major): أعِد تطبيق الخصم النهائي من الطلب بعد بناء السطور (AddItem أعاد الحساب بخصم صفري)
                invoice.UpdateTotals(
                    discountType == DiscountType.Percentage ? 0m : request.DiscountAmount,
                    request.OtherCharges,
                    discountType,
                    request.DiscountRate);

                invoice.SetPaidAmount(request.PaidAmount);
                invoice.ValidatePaymentTerms();

                await _uow.PurchaseInvoices.AddAsync(invoice, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("تم إنشاء فاتورة شراء كمسودة: المعرف {Id} بواسطة المستخدم {UserId}", invoice.Id, userId);

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء إنشاء فاتورة الشراء: {Message}", ex.Message);
                return Result<PurchaseInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء فاتورة الشراء");
                return Result<PurchaseInvoiceDto>.Failure("حدث خطأ أثناء حفظ مسودة فاتورة الشراء");
            }
        }, ct);

        if (!createResult.IsSuccess || createResult.Value is null)
            return createResult;

        // RULE-N213 / §2.3 — the auto-post runs its OWN transaction; never nest one inside another.
        // G5-F8 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة يتخطّى الترحيل التلقائي (الإعداد PurchaseAutoPost كما هو).
        var autoPost = await _systemSettingsRepo.GetBoolAsync("PurchaseAutoPost", true, ct);
        if (!request.SaveAsDraft && autoPost)
        {
            _logger.LogInformation("Auto-posting purchase invoice {Id} via PurchaseAutoPost setting", createResult.Value.Id);
            var postResult = await PostAsync(createResult.Value.Id, userId, ct);
            if (postResult.IsSuccess)
                return postResult;
            _logger.LogWarning("Auto-post failed for purchase invoice {Id}: {Error} — returning draft", createResult.Value.Id, postResult.Error);
            return createResult;   // the draft is committed and stays valid
        }

        return createResult;
    }

    public async Task<Result<PurchaseInvoiceDto>> SetAttachmentAsync(int id, string filePath, CancellationToken ct)
    {
        var invoice = await _uow.PurchaseInvoices.GetByIdAsync(id, ct);
        if (invoice == null)
            return Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة", ErrorCodes.NotFound);

        try
        {
            invoice.SetAttachment(filePath);
            await _uow.PurchaseInvoices.UpdateAsync(invoice, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("تم تحديث المرفق لفاتورة الشراء {Id}: {Path}", id, filePath);

            return await GetByIdAsync(invoice.Id, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "خطأ أثناء تحديث المرفق لفاتورة الشراء {Id}", id);
            return Result<PurchaseInvoiceDto>.Failure("حدث خطأ أثناء تحديث المرفق");
        }
    }

    public async Task<Result<PurchaseInvoiceDto>> UpdateAsync(int id, UpdatePurchaseInvoiceRequest request, int userId, CancellationToken ct)
    {
        // G5-R5a: نفس الفحص المبكر للأصناف في CreateAsync — قبل أي قراءة/معاملة/كتابة ونفس نص رفض الـMock (RULE-N167)
        if (request.Items is null || request.Items.Count == 0)
            return Result<PurchaseInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        var invoice = await _uow.PurchaseInvoices.FirstOrDefaultAsync(
            i => i.Id == id, ct, "Items");

        if (invoice == null)
            return Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status != InvoiceStatus.Draft)
            return Result<PurchaseInvoiceDto>.Failure("يمكن تعديل الفواتير المسودة فقط");

        // RULE-N213 — أي رفض داخل المعاملة يتراجع ويُفرغ ChangeTracker (فتُسقط تعديلات المسودة المرفوضة)
        return await _uow.ExecuteTransactionAsync<Result<PurchaseInvoiceDto>>(async () =>
        {
            try
            {
                var finalType = request.PaymentType.HasValue
                    ? (PaymentType)request.PaymentType.Value
                    : invoice.PaymentType;

                // Minor #7: حلّ المورد الافتراضي للنقدي + التحقق من وجود المورد (بنفس نمط CreateAsync/تحديث البيع)
                var (supplierId, warehouseId) = await ResolvePurchaseDefaultsAsync(
                    request.SupplierId, request.WarehouseId, finalType, ct);
                if (supplierId > 0)
                {
                    var supplier = await _uow.Suppliers.GetByIdAsync(supplierId, ct);
                    if (supplier == null)
                        return Result<PurchaseInvoiceDto>.Failure("المورد غير موجود");
                }

                // R-2: ربط الصندوق ورقم فاتورة المورد والمرفق عند التعديل — Minor #6: القيم الفارغة لا تمسح القائم
                var cashBoxId = request.CashBoxId ?? invoice.CashBoxId;
                var supplierInvoiceNo = request.SupplierInvoiceNo ?? invoice.SupplierInvoiceNo;
                var attachmentPath = request.AttachmentPath ?? invoice.AttachmentPath;
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0)
                {
                    var cashBox = await _uow.CashBoxes.GetByIdAsync(request.CashBoxId.Value, ct);
                    if (cashBox == null)
                        return Result<PurchaseInvoiceDto>.Failure("الصندوق غير موجود");
                }

                // TASK-070: حفظ رأس المسودة كاملاً (المورد · المستودع · التاريخ · نوع الدفع · الصندوق · رقم فاتورة المورد · المرفق · الملاحظات)
                invoice.UpdateDraftHeader(
                    supplierId,
                    (short)warehouseId,
                    request.InvoiceDate.HasValue ? DateOnly.FromDateTime(request.InvoiceDate.Value) : invoice.InvoiceDate,
                    finalType,
                    cashBoxId,
                    supplierInvoiceNo,
                    request.Notes,
                    attachmentPath);

                // Re-create items FIRST (so totals & paid are computed over the new lines)
                _uow.PurchaseInvoiceLines.DeleteRange(invoice.Items);
                invoice.Items.Clear();

                // G5-05 (RULE-N217): تاريخ الانتهاء يُكتب فقط لصنف «ينتهي؟ = نعم» وإلا يُصفَّر على السطر
                var trackExpiryByProduct = await GetTrackExpiryMapAsync(request.Items.Select(it => it.ProductId), ct);

                // TASK-070 (review Major): صفّر الخصم الثابت قبل إضافة السطور — AddItem يعيد الحساب بالخصم القديم
                // بينما المجموع الفرعي الجزئي أصغر منه فيرمي «الخصم لا يمكن أن يتجاوز…». النسبة ≤100 لا تتجاوز الجزئي.
                invoice.UpdateTotals(0m, invoice.OtherCharges, invoice.DiscountType, invoice.DiscountRate);
                foreach (var item in request.Items)
                {
                    var lineDiscountType = item.DiscountType.HasValue
                        ? (DiscountType)item.DiscountType.Value
                        : DiscountType.Amount;
                    var invoiceItem = PurchaseInvoiceLine.Create(
                        item.ProductId,
                        item.ProductUnitId,
                        item.Quantity,
                        item.UnitPrice,
                        lineDiscountType,
                        item.DiscountRate,
                        expiryDate: EffectiveExpiryDate.Resolve(
                            trackExpiryByProduct.GetValueOrDefault(item.ProductId), item.ExpiryDate)
                    );
                    invoice.AddItem(invoiceItem);
                }

                var discountType = request.DiscountType.HasValue
                    ? (DiscountType)request.DiscountType.Value
                    : (DiscountType?)null;
                invoice.UpdateTotals(
                    discountType == DiscountType.Percentage ? 0m : request.DiscountAmount,
                    request.OtherCharges,
                    discountType,
                    request.DiscountRate);
                invoice.SetPaidAmount(request.PaidAmount);

                invoice.ValidatePaymentTerms();

                await _uow.PurchaseInvoices.UpdateAsync(invoice, ct);
                await _uow.SaveChangesAsync(ct);

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء تحديث فاتورة الشراء {Id}: {Message}", id, ex.Message);
                return Result<PurchaseInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "خطأ أثناء تحديث فاتورة الشراء {Id}", id);
                return Result<PurchaseInvoiceDto>.Failure("حدث خطأ أثناء تحديث الفاتورة");
            }
        }, ct);
    }

    public async Task<Result<PurchaseInvoiceDto>> PostAsync(int id, int userId, CancellationToken ct)
    {
        var invoice = await _uow.PurchaseInvoices.FirstOrDefaultAsync(
            i => i.Id == id, ct, "Items.Product", "Items.ProductUnit");

        if (invoice == null)
            return Result<PurchaseInvoiceDto>.Failure("الفاتورة غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status != InvoiceStatus.Draft)
        {
            _logger.LogWarning("لا يمكن ترحيل فاتورة الشراء {Id} لأن حالتها {Status}", invoice.Id, invoice.Status);
            return Result<PurchaseInvoiceDto>.Failure("يمكن فقط ترحيل الفواتير المسودة");
        }

        // ── TASK-070: شروط أنواع الدفع الثلاثة قبل بدء المعاملة وأي كتابة ──────────
        try
        {
            invoice.ValidatePaymentTerms();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "خطأ في المجال أثناء التحقق من شروط الدفع لفاتورة الشراء {Id}: {Message}", id, ex.Message);
            return Result<PurchaseInvoiceDto>.Failure(ex.Message);
        }

        return await _uow.ExecuteTransactionAsync<Result<PurchaseInvoiceDto>>(async () =>
        {
            try
            {
                var itemsList = invoice.Items.ToList();
                var lineUnits = new ProductUnit[itemsList.Count];
                var lineBaseQuantities = new decimal[itemsList.Count];
                var lineEffectiveExpiries = new DateOnly?[itemsList.Count];

                // ─── RULE-N217 — تاريخ الدفعة إلزامي عندما يكون «الصنف ينتهي؟» = نعم ───
                // ─── D-03/RULE-N207 — Factor لكل سطر (رفض <= 0) قبل أي كتابة ───
                // الرفض داخل المعاملة (RULE-N213): لا تُكتب دفعة ولا تُحرَّك كمية عند الفشل.
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var line = itemsList[i];
                    // G5: القراءة بـIgnoreFilters (نفس نمط PurchaseReturnService.ResolveLineExpiryAsync) حتى لا يُسقط الفلتر صنفاً معطّلاً فيُقرأ TrackExpiry = false صامتاً
                    var lineProduct = line.Product ?? await _uow.Products.FirstOrDefaultIgnoreFiltersAsync(p => p.Id == line.ProductId, ct);
                    if (lineProduct is { TrackExpiry: true } && line.ExpiryDate == null)
                    {
                        _logger.LogWarning(
                            "Purchase post refused — product {ProductId} tracks expiry but line {LineId} has no expiry date",
                            line.ProductId, line.Id);
                        return Result<PurchaseInvoiceDto>.Failure(
                            $"تاريخ انتهاء الصلاحية مطلوب للصنف «{lineProduct.Name}» — الصنف مسجّل أنه ينتهي");
                    }

                    // G5-05 (RULE-N217): صنف «ينتهي؟ = لا» ⇒ التاريخ يُصفَّر على السطر ولا يُمرَّر لدفعة ولا لسطر حركة
                    var effectiveExpiry = EffectiveExpiryDate.Resolve(lineProduct?.TrackExpiry, line.ExpiryDate);
                    if (line.ExpiryDate != effectiveExpiry)
                        line.SetExpiryDate(effectiveExpiry);
                    lineEffectiveExpiries[i] = effectiveExpiry.ToDateOnlyOrNull();

                    var unit = line.ProductUnit ?? await _uow.ProductUnits.GetByIdAsync(line.ProductUnitId, ct);
                    if (unit == null)
                        return Result<PurchaseInvoiceDto>.Failure($"وحدة الصنف «{lineProduct?.Name ?? line.ProductId.ToString()}» غير موجودة");
                    if (unit.Factor <= 0)
                        return Result<PurchaseInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

                    lineUnits[i] = unit;
                    lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);
                }

                invoice.Post();
                await _uow.SaveChangesAsync(ct);

                // ─── Compute Landed Costs ─────────────────────────────────────
                // توزيع المصاريف الإضافية (نقل، جمارك، إلخ) بشكل تناسبي على البنود
                var allocationLines = itemsList.Select((item, index) => new AllocationLine
                {
                    Index = index,
                    LineTotal = item.LineTotal,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitPrice
                }).ToArray();

                var landedCosts = AdditionalChargeAllocator.Allocate(
                    allocationLines,
                    invoice.OtherCharges,
                    invoice.SubTotal);

                // F-06-1: ضبط LandedUnitCost/AdditionalFeesAmount لكل سطر (تكلفة الوحدة المُدخلة بعد التوزيع)
                // D-03/F-11-2: تكلفة الوحدة الأساسية = تكلفة الوحدة المُدخلة ÷ Factor (تقريب 2 AwayFromZero)
                var lineLandedCosts = new decimal[itemsList.Count];
                var lineBaseCosts = new decimal[itemsList.Count];
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    var landedUnitCost = FinancialRounding.Money(landedCosts.GetValueOrDefault(i, item.UnitPrice));
                    var additionalShare = FinancialRounding.Money((landedUnitCost - item.UnitPrice) * item.Quantity);
                    item.SetLandedUnitCost(landedUnitCost);
                    item.SetAdditionalFeesAmount(Math.Max(0m, additionalShare));

                    lineLandedCosts[i] = landedUnitCost;
                    lineBaseCosts[i] = lineUnits[i].ToBaseUnitCost(landedUnitCost);
                }

                // ─── Update Stock (بالوحدة الأساسية — D-03/RULE-N207) ───────────
                // R-4: تجميع كميات نفس الصنف قبل IncreaseStockAsync (نداء واحد لكل productId)
                // G5-27 (RULE-N172): حساب المتوسط المرجّح في البيت الواحد WeightedAverageCostAccumulator
                var stockIncreaseTotals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    WeightedAverageCostAccumulator.Accumulate(
                        stockIncreaseTotals, item.ProductId, lineBaseQuantities[i], lineBaseCosts[i]);
                }
                foreach (var (productId, total) in stockIncreaseTotals)
                {
                    var weightedUnitCost = WeightedAverageCostAccumulator.WeightedUnitCost(total.Quantity, total.CostSum);
                    var stockResult = await _inventoryService.IncreaseStockAsync(
                        productId,
                        invoice.WarehouseId,
                        total.Quantity,
                        unitCost: weightedUnitCost,
                        userId: userId,
                        ct: ct);

                    if (!stockResult.IsSuccess)
                    {
                        _logger.LogWarning("فشل زيادة المخزون لفاتورة الشراء: {Error}", stockResult.Error);
                        return Result<PurchaseInvoiceDto>.Failure(stockResult.Error!);
                    }
                }

                // ─── InventoryTransaction audit trail for stock increase ───────
                var invTxSeq = await _documentSequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryTransaction, null, ct);
                if (!invTxSeq.IsSuccess)
                {
                    _logger.LogWarning("فشل حجز رقم حركة المخزون لفاتورة الشراء {Id}: {Error}",
                        invoice.Id, invTxSeq.Error);
                    return Result<PurchaseInvoiceDto>.Failure(
                        "تعذر حجز رقم حركة المخزون — أعد المحاولة", invTxSeq.ErrorCode);
                }
                else
                {
                    var invTx = InventoryTransaction.Create(
                        invTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                        InventoryTransactionType.Purchase,
                        (short)invoice.WarehouseId,
                        InventoryReferenceType.PurchaseInvoice,
                        invoice.Id,
                        $"شراء - فاتورة رقم {invoice.InvoiceNo}");
                    for (int i = 0; i < itemsList.Count; i++)
                    {
                        var item = itemsList[i];
                        // RULE-N207: السطر يحفظ كمية المستخدم وتكلفة الوحدة المُدخلة (landed) + ProductUnitId
                        invTx.AddLine(InventoryTransactionLine.Create(
                            invTx.Id, item.ProductUnitId, item.Quantity, lineLandedCosts[i],
                            lineEffectiveExpiries[i], (short)invoice.WarehouseId));
                    }
                    await _uow.InventoryTransactions.AddAsync(invTx, ct);
                }

                // ─── Auto-update product costs via pricing service ───────────────
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    if (item.Product == null) continue;

                    // G5: الخدمة تُعيد Result ولا ترمي — الفشل يُعالج كـResult طبيعي بلا catch محلي (RULE-N205)
                    var baseUnit = item.Product.GetBaseUnit();
                    var result = await _pricingService.UpdateFromPurchaseAsync(
                        new UpdatePricingRequest(
                            ProductUnitId: baseUnit.Id,
                            NewPurchaseCost: lineBaseCosts[i],
                            NewQuantityPurchased: lineBaseQuantities[i],
                            NewSalesPrice: null,
                            InvoiceId: invoice.Id,
                            ChangedBy: userId
                        ), ct);

                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("فشل تحديث تكلفة المنتج {ProductId} من الفاتورة {Id}: {Error}",
                            item.ProductId, invoice.Id, result.Error);
                    }
                }

                // ─── FIFO Batch Creation (بالوحدة الأساسية + PurchaseInvoiceLineId — F-08-5) ───
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    var batchResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                        productId: item.ProductId,
                        warehouseId: invoice.WarehouseId,
                        quantity: lineBaseQuantities[i],
                        unitCost: lineBaseCosts[i],
                        expiryDate: lineEffectiveExpiries[i],
                        purchaseInvoiceId: invoice.Id,
                        isOpeningBatch: false,
                        purchaseInvoiceLineId: item.Id,
                        ct: ct);

                    if (!batchResult.IsSuccess)
                    {
                        _logger.LogWarning("فشل إنشاء دفعة FIFO للمنتج {ProductId} في فاتورة الشراء {Id}: {Error}",
                            item.ProductId, invoice.Id, batchResult.Error);
                        return Result<PurchaseInvoiceDto>.Failure(batchResult.Error!);
                    }
                }

                await _uow.SaveChangesAsync(ct);

                // ─── Auto-print intent logging (actual print triggered from the Desktop in-process) ───
                var autoPrint = await _systemSettingsRepo.GetBoolAsync("AutoPrintAfterPosting", false, ct);
                if (autoPrint)
                {
                    _logger.LogInformation("AutoPrintAfterPosting enabled for purchase invoice {InvoiceId}", invoice.Id);
                }

                _logger.LogInformation("تم ترحيل فاتورة الشراء: المعرف {Id} بواسطة المستخدم {UserId}", invoice.Id, userId);

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء ترحيل فاتورة الشراء {Id}: {Message}", id, ex.Message);
                return Result<PurchaseInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء ترحيل فاتورة الشراء {Id}", id);
                return Result<PurchaseInvoiceDto>.Failure("حدث خطأ أثناء ترحيل فاتورة الشراء");
            }
        }, ct);
    }

    public async Task<Result<PurchaseInvoiceDto>> CancelAsync(int id, int userId, CancellationToken ct)
    {
        // G5: القراءة بـIgnoreFilters (نفس نمط PurchaseReturnService.CancelAsync) حتى لا يُسقط الفلتر العام (Status != Cancelled)
        // الفاتورة الملغاة فيموت فحص «ملغاة بالفعل» ويُرفض التعديل/الإلغاء برسالة خاطئة
        var invoice = await _uow.PurchaseInvoices.FirstOrDefaultIgnoreFiltersAsync(
            i => i.Id == id, ct, "Items.Product", "Items.ProductUnit");

        if (invoice == null)
            return Result<PurchaseInvoiceDto>.Failure("الفاتورة غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status == InvoiceStatus.Cancelled)
            return Result<PurchaseInvoiceDto>.Failure("الفاتورة ملغاة بالفعل", ErrorCodes.InvalidOperation);

        // قرار المالك 2026-12-26 (G5): الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع شراء (كامل أو جزئي) بالكميات.
        if (invoice.Status == InvoiceStatus.Posted)
            return Result<PurchaseInvoiceDto>.Failure(
                "لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع شراء (كامل أو جزئي)",
                ErrorCodes.InvalidOperation);

        // GUARD: Check for posted returns referencing this invoice
        var hasReturns = await _uow.PurchaseReturns.AnyAsync(
            r => r.PurchaseInvoiceId.HasValue && r.PurchaseInvoiceId.Value == id && r.Status == InvoiceStatus.Posted, ct);
        if (hasReturns)
            return Result<PurchaseInvoiceDto>.Failure("لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.",
                ErrorCodes.InvalidOperation);

        // GUARD: Check for posted supplier payments applied to this invoice
        // M2: تخصيصات السندات الملغاة تبقى للسجل التاريخي ولا تمنع الإلغاء — تُعدّ المرحّلة فقط
        var hasPayments = await _uow.SupplierPaymentApplications.AnyAsync(
            a => a.PurchaseInvoiceId == id
                 && a.SupplierPayment != null
                 && a.SupplierPayment.Status == InvoiceStatus.Posted, ct);
        if (hasPayments)
            return Result<PurchaseInvoiceDto>.Failure("لا يمكن إلغاء فاتورة تم سداد جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.",
                ErrorCodes.InvalidOperation);

        // G5-02 (قرار المالك 2026-12-26): لا تُلغى فاتورة مدفوعة مباشرة — استرداد المدفوع يمرّ عبر مرتجع شراء
        if (invoice.PaidAmount > 0)
            return Result<PurchaseInvoiceDto>.Failure(
                "لا يمكن إلغاء فاتورة مدفوعة مباشرة — استخدم مرتجع شراء",
                ErrorCodes.InvalidOperation);

        // ── D-05 (F-07-2): لا يُلغى مستند استُهلكت أي دفعة مرتبطة به جزئياً/كلياً — البديل مرتجع شراء
        var batches = await _uow.InventoryBatches.ToListAsync(
            b => b.PurchaseInvoiceId == id, null, ct);
        if (invoice.Status == InvoiceStatus.Posted)
        {
            var consumedBatch = batches.FirstOrDefault(b => b.QuantityRemaining < b.QuantityReceived - 0.0001m);
            if (consumedBatch != null)
            {
                _logger.LogWarning(
                    "Purchase cancel refused — batch {BatchId} linked to invoice {Id} is consumed ({Remaining}/{Received})",
                    consumedBatch.Id, id, consumedBatch.QuantityRemaining, consumedBatch.QuantityReceived);
                return Result<PurchaseInvoiceDto>.Failure(
                    "لا يمكن إلغاء الفاتورة بعد استهلاك جزء من دفعاتها — استخدم مرتجع شراء");
            }
        }

        // ── D-03: Factor لكل سطر قبل أي كتابة
        var itemsList = invoice.Items.ToList();
        var lineBaseQuantities = new decimal[itemsList.Count];
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var unit = item.ProductUnit ?? await _uow.ProductUnits.GetByIdAsync(item.ProductUnitId, ct);
            if (unit == null)
                return Result<PurchaseInvoiceDto>.Failure($"وحدة الصنف «{item.Product?.Name ?? item.ProductId.ToString()}» غير موجودة");
            if (unit.Factor <= 0)
                return Result<PurchaseInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(item.Quantity);
        }

        return await _uow.ExecuteTransactionAsync<Result<PurchaseInvoiceDto>>(async () =>
        {
            try
            {
                if (invoice.Status == InvoiceStatus.Posted)
                {
                    // Reverse Stock (بالوحدة الأساسية — D-03/RULE-N207)
                    for (int i = 0; i < itemsList.Count; i++)
                    {
                        var item = itemsList[i];
                        var stockResult = await _inventoryService.DecreaseStockAsync(
                            item.ProductId,
                            invoice.WarehouseId,
                            lineBaseQuantities[i],
                            unitCost: item.UnitPrice,
                            userId: userId,
                            ct: ct);

                        if (!stockResult.IsSuccess)
                        {
                            _logger.LogWarning("فشل عكس المخزون لإلغاء فاتورة الشراء: {Error}", stockResult.Error);
                            return Result<PurchaseInvoiceDto>.Failure(stockResult.Error!);
                        }
                    }

                    // InventoryTransaction audit trail for stock decrease (cancellation)
                    var cancelInvTxSeq = await _documentSequenceService.ReserveAsync(
                        DocumentSequenceKeys.InventoryTransaction, null, ct);
                    if (!cancelInvTxSeq.IsSuccess)
                    {
                        _logger.LogWarning("فشل حجز رقم حركة المخزون لإلغاء فاتورة الشراء {Id}: {Error}",
                            invoice.Id, cancelInvTxSeq.Error);
                        return Result<PurchaseInvoiceDto>.Failure(
                            "تعذر حجز رقم حركة المخزون — أعد المحاولة", cancelInvTxSeq.ErrorCode);
                    }
                    else
                    {
                        var invTx = InventoryTransaction.Create(
                            cancelInvTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                            InventoryTransactionType.PurchaseReturn,
                            (short)invoice.WarehouseId,
                            InventoryReferenceType.PurchaseInvoice,
                            invoice.Id,
                            $"إلغاء شراء - فاتورة رقم {invoice.InvoiceNo}");
                        foreach (var item in itemsList)
                        {
                            invTx.AddLine(InventoryTransactionLine.Create(
                                invTx.Id, item.ProductUnitId, item.Quantity, item.UnitPrice, null, (short)invoice.WarehouseId));
                        }
                        await _uow.InventoryTransactions.AddAsync(invTx, ct);
                    }

                    // ─── FIFO Batch Cleanup ───────────────────────────────────────────
                    // D-05: الحارس أعلاه يضمن أن كل دفعة مرتبطة غير مستهلكة ⇒ خصم كامل رصيدها يطابق
                    // الكمية الأساسية المعكوسة من الرصيد (RULE-N206).
                    foreach (var batch in batches)
                    {
                        if (batch.QuantityRemaining <= 0m) continue;
                        batch.Deduct(batch.QuantityRemaining);
                    }
                }

                invoice.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("تم إلغاء فاتورة الشراء: المعرف {Id} بواسطة المستخدم {UserId}", invoice.Id, userId);

                // Major #3: القراءة بعد الإلغاء عبر الفلتر العام تُعيد null لأن Status == Cancelled
                // فيُعيد Failure داخل المعاملة فيتراجع كل الإلغاء (RULE-N213).
                // نقرأ بـIgnoreQueryFilters ونعيد DTO للفاتورة الملغاة.
                // G5-R5a (RULE-N251): "Items" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
                var cancelled = await _uow.PurchaseInvoices.FirstOrDefaultIgnoreFiltersAsync(
                    i => i.Id == invoice.Id, ct, "Items");
                if (cancelled == null)
                    return Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة", ErrorCodes.NotFound);

                var names = await BuildNameLookupAsync(new[] { cancelled! }, ct);
                return Result<PurchaseInvoiceDto>.Success(MapToDto(cancelled, names, postedApplied: 0m));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء إلغاء فاتورة الشراء {Id}: {Message}", id, ex.Message);
                return Result<PurchaseInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إلغاء فاتورة الشراء {Id}", id);
                return Result<PurchaseInvoiceDto>.Failure("حدث خطأ أثناء إلغاء فاتورة الشراء");
            }
        }, ct);
    }

    /// <summary>
    /// G5: البيت الواحد لحلّ الافتراضيين في CreateAsync/UpdateAsync —
    /// المورد النقدي الافتراضي (DefaultCashSupplierId) والمستودع الافتراضي (DefaultWarehouse).
    /// short.TryParse بقيمة رجوع آمنة (1) حتى لا يرمي إعداد تالف.
    /// </summary>
    private async Task<(int SupplierId, int WarehouseId)> ResolvePurchaseDefaultsAsync(
        int supplierId, int warehouseId, PaymentType paymentType, CancellationToken ct)
    {
        if (warehouseId <= 0)
        {
            var defaultWarehouse = await _systemSettingsRepo.GetStringAsync("DefaultWarehouse", "1", ct) ?? "1";
            warehouseId = short.TryParse(defaultWarehouse, out var parsed) && parsed > 0 ? parsed : 1;
            _logger.LogInformation("Applied DefaultWarehouse fallback: WarehouseId={WarehouseId}", warehouseId);
        }

        // Auto-assign default cash supplier if none specified
        if (supplierId <= 0 && paymentType == PaymentType.Cash)
        {
            supplierId = await _systemSettingsRepo.GetIntAsync("DefaultCashSupplierId", 1, ct);
            _logger.LogInformation("Auto-assigned DefaultCashSupplierId={SupplierId} for cash purchase", supplierId);
        }

        return (supplierId, warehouseId);
    }

    /// <summary>
    /// G5-05 (RULE-N217): خريطة «هل الصنف ينتهي؟» لمعرّفات أصناف الطلب — تُقرأ مرة واحدة لكل صنف.
    /// </summary>
    private async Task<Dictionary<int, bool>> GetTrackExpiryMapAsync(
        IEnumerable<int> productIds, CancellationToken ct)
    {
        var map = new Dictionary<int, bool>();
        foreach (var productId in productIds.Where(id => id > 0).Distinct())
        {
            // G5: القراءة بـIgnoreFilters (نفس نمط PurchaseReturnService.ResolveLineExpiryAsync — RULE-N217)
            var product = await _uow.Products.FirstOrDefaultIgnoreFiltersAsync(p => p.Id == productId, ct);
            map[productId] = product?.TrackExpiry == true;
        }
        return map;
    }

    /// <summary>
    /// G5-R5a (RULE-N251): قاموس أسماء العرض المحمَّل بـIgnoreQueryFilters — المورد/المخزن/الصنف/الوحدة
    /// كلها بفلاتر HasQueryFilter(IsActive) فالمعطَّل كان يسقط من Include فيظهر «غير معروف».
    /// </summary>
    private sealed record PurchaseNameLookup(
        Dictionary<int, string> SupplierNames,
        Dictionary<int, string> WarehouseNames,
        Dictionary<int, string> ProductNames,
        Dictionary<int, string> UnitNamesByProductUnitId);

    /// <summary>
    /// G5-R5a (RULE-N251): استعلام واحد لكل نوع اسم — للمعرّفات الموجودة في الصفحة/الفاتورة فقط.
    /// وحدة الإدخال من ProductUnit←Unit في استعلام واحد (IgnoreQueryFilters يسري على الـInclude أيضاً).
    /// </summary>
    private async Task<PurchaseNameLookup> BuildNameLookupAsync(
        IReadOnlyCollection<PurchaseInvoice> invoices, CancellationToken ct)
    {
        var supplierIds = invoices.Select(i => i.SupplierId).ToHashSet();
        var warehouseIds = invoices.Select(i => (int)i.WarehouseId).ToHashSet();
        var productIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductId).ToHashSet();
        var productUnitIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductUnitId).ToHashSet();

        var supplierNames = supplierIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Suppliers.ToListAsync(
                    s => supplierIds.Contains(s.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(s => s.Id, s => s.Name);

        var warehouseNames = warehouseIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Warehouses.ToListAsync(
                    w => warehouseIds.Contains(w.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(w => (int)w.Id, w => w.Name); // Warehouse.Id = new short ⇒ المفتاح int موحَّد مع الفرع الفارغ

        var productNames = productIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Products.ToListAsync(
                    p => productIds.Contains(p.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(p => p.Id, p => p.Name);

        var unitNamesByProductUnitId = new Dictionary<int, string>();
        if (productUnitIds.Count > 0)
        {
            var productUnits = await _uow.ProductUnits.ToListAsync(
                pu => productUnitIds.Contains(pu.Id),
                q => q.Include(pu => pu.Unit),
                ct,
                ignoreQueryFilters: true);
            foreach (var pu in productUnits)
                if (!string.IsNullOrWhiteSpace(pu.Unit?.Name))
                    unitNamesByProductUnitId[pu.Id] = pu.Unit!.Name;
        }

        return new PurchaseNameLookup(supplierNames, warehouseNames, productNames, unitNamesByProductUnitId);
    }

    private static string NameOrUnknown(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name)
            ? name
            : "غير معروف";

    private PurchaseInvoiceDto MapToDto(PurchaseInvoice i, PurchaseNameLookup names, decimal postedApplied = 0m)
    {
        return new PurchaseInvoiceDto(
            i.Id,
            i.InvoiceNo,
            i.SupplierId,
            NameOrUnknown(names.SupplierNames, i.SupplierId),
            i.WarehouseId,
            NameOrUnknown(names.WarehouseNames, i.WarehouseId),
            i.InvoiceDate,
            (byte)i.PaymentType,
            i.SubTotal,
            i.DiscountAmount,
            (byte)i.DiscountType,
            i.DiscountRate,
            i.OtherCharges,
            i.NetTotal,
            SupplierPaymentApplicationCalculator.EffectivePaid(i.PaidAmount, postedApplied),
            SupplierPaymentApplicationCalculator.EffectiveRemaining(i.NetTotal, i.PaidAmount, postedApplied),
            i.Notes,
            i.SupplierInvoiceNo,
            i.AttachmentPath,
            (byte)i.Status,
            i.CashBoxId,
            i.Items.Select(it => new PurchaseInvoiceLineDto(
                it.Id,
                it.ProductId,
                NameOrUnknown(names.ProductNames, it.ProductId),
                it.ProductUnitId,
                NameOrUnknown(names.UnitNamesByProductUnitId, it.ProductUnitId),
                it.Quantity,
                it.UnitPrice,
                it.LineTotal,
                it.LandedUnitCost,
                (byte)it.DiscountType,
                it.DiscountRate,
                it.DiscountAmount,
                it.AdditionalFeesAmount,
                it.ExpiryDate
            )).ToList()
        );
    }
}
