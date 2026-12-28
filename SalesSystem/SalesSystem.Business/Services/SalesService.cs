using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.Business.Printing;
using SalesSystem.Business.Printing.Contracts;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Helpers;
using SalesSystem.Models;
using DomainDiscountType = SalesSystem.Common.Enums.DiscountType;
using SalesSystem.Common.Exceptions;

namespace SalesSystem.Business.Services;

public class SalesService : ISalesService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventoryService;
    private readonly IPrintDataService _printDataService;
    private readonly IPrintService _printService;
    private readonly IDocumentSequenceService _documentSequenceService;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly IProductCostService _productCostService;
    private readonly IFifoAllocationService _fifoAllocationService;
    private readonly ILogger<SalesService> _logger;

    public SalesService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IPrintDataService printDataService,
        IPrintService printService,
        IDocumentSequenceService documentSequenceService,
        ISystemSettingsRepository systemSettingsRepo,
        IProductCostService productCostService,
        IFifoAllocationService fifoAllocationService,
        ILogger<SalesService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _printDataService = printDataService;
        _printService = printService;
        _documentSequenceService = documentSequenceService;
        _systemSettingsRepo = systemSettingsRepo;
        _productCostService = productCostService;
        _fifoAllocationService = fifoAllocationService;
        _logger = logger;
    }

    /// <summary>
    /// RULE-N211 (TASK-092 Stage B — استخراج نقي بلا تغيير سلوك): تكلفة الوحدة المُدخلة من تخصيصات الدفعات
    /// = ( Σ(كمية الدفعة × تكلفتها الأساسية) ÷ إجمالي الكمية المسحوبة ) × Factor، مُقرَّبة AwayFromZero لمنزلتين.
    /// ترجع <c>null</c> إذا لم تُسحب أي كمية (فلا تُكتب تكلفة ولا ربح للسطر).
    /// </summary>
    public static decimal? WeightedEnteredUnitCost(
        IReadOnlyCollection<InventoryBatchAllocation>? allocations, decimal factor)
    {
        if (allocations is null || allocations.Count == 0) return null;

        var allocatedQty = allocations.Sum(a => a.Quantity);
        if (allocatedQty <= 0) return null;

        var weightedBaseCost = allocations.Sum(a => a.Quantity * a.UnitCost) / allocatedQty;
        return FinancialRounding.Money(weightedBaseCost * factor);
    }

    public async Task<Result<SalesInvoiceDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        // G6 — نظير G5-03: الفلتر العام (Status != Cancelled) يحجب الفاتورة الملغاة — نقرأ متجاهلاً الفلاتر
        // حتى تُقرأ الفاتورة الملغاة للعرض (ويبقى حارس التعديل يعمل على الحالة).
        // G6-F1 (RULE-N251): "Items" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (المعطَّل يسقط من Include)
        var invoice = await _uow.SalesInvoices.FirstOrDefaultIgnoreFiltersAsync(
            i => i.Id == id, ct, "Items");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

        // TASK-086 §16: القيمة الفعلية = PaidAmount المخزَّن (المدفوع عند الإنشاء) + تخصيصات سندات القبض المرحّلة
        var postedApplied = await CustomerReceiptApplicationCalculator.GetPostedAppliedAsync(_uow, invoice.Id, ct);
        var names = await BuildNameLookupAsync(new[] { invoice }, ct);
        return Result<SalesInvoiceDto>.Success(MapToDto(invoice, names, postedApplied));
    }

    public async Task<Result<PagedResult<SalesInvoiceDto>>> GetAllAsync(
        int? customerId, 
        int? status, 
        string? search = null, 
        DateTime? from = null, 
        DateTime? to = null, 
        int page = 1, 
        int pageSize = 10, 
        bool includeInactive = false, 
        CancellationToken ct = default)
    {
        // Build predicate dynamically for search conditions
        var searchLower = string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();

        // Parse search text as Id outside the expression tree (EF Core can't translate int.TryParse)
        int? searchId = int.TryParse(searchLower, out var parsedId) ? parsedId : null;

        System.Linq.Expressions.Expression<System.Func<SalesInvoice, bool>> predicate = i =>
            (!customerId.HasValue || i.CustomerId == customerId.Value) &&
            (!status.HasValue || (int)i.Status == status.Value) &&
            (status.HasValue || includeInactive || i.Status != InvoiceStatus.Cancelled) &&
            // G6-F1: المقارنة بالتاريخ فقط (InvoiceDate يحمل وقتاً — فواتير اليوم ذات الوقت كانت تُستبعد من «إلى»)
            (!from.HasValue || i.InvoiceDate.Date >= from.Value.Date) &&
            (!to.HasValue || i.InvoiceDate.Date <= to.Value.Date) &&
            (searchLower == null ||
             (searchId.HasValue && (i.Id == searchId.Value || i.InvoiceNo == searchId.Value)) ||
             (i.Customer != null && i.Customer.Name.ToLower().Contains(searchLower)) ||
             (i.Notes != null && i.Notes.ToLower().Contains(searchLower)) ||
             i.Items.Any(item =>
                 item.Product != null &&
                 item.Product.Name.ToLower().Contains(searchLower)));

        // G6-F1 (RULE-N251): نويات الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (صف الصفحة فقط) — لا Include لها
        var includes = new[] { "Items" };

        // G6 — عند طلب الملغاة أو تضمين غير النشط يجب تجاهل الفلتر العام (Status != Cancelled) وإلا حجب النتيجة
        var ignoreQueryFilters = includeInactive || status == (int)InvoiceStatus.Cancelled;

        var (items, total) = await _uow.SalesInvoices.GetPagedAsync(
            predicate, q => q.OrderByDescending(i => i.InvoiceDate), page, pageSize, ct, ignoreQueryFilters, includes);

        // TASK-086 §16: استعلام واحد لمخصصات سندات القبض المرحّلة لكل فواتير الصفحة
        var postedAppliedByInvoice = await CustomerReceiptApplicationCalculator
            .GetPostedAppliedByInvoiceAsync(_uow, items.Select(i => i.Id).ToList(), ct);
        var names = await BuildNameLookupAsync(items, ct);
        var dtos = items
            .Select(i => MapToDto(i, names, postedAppliedByInvoice.GetValueOrDefault(i.Id, 0m)))
            .ToList();

        return Result<PagedResult<SalesInvoiceDto>>.Success(PagedResult<SalesInvoiceDto>.Create(dtos, total, page, pageSize));
    }

    public async Task<Result<SalesInvoiceDto>> CreateAsync(CreateSalesInvoiceRequest request, int userId, CancellationToken ct)
    {
        // G6-F1: فحص مبكر للأصناف قبل المعاملة — نفس نص رفض الـMock (RULE-N167)
        // (أما حلّ الافتراضيين وفحص وجود العميل/الصندوق فيجري داخل المعاملة وقبل أي كتابة — انظر أدناه)
        if (request.Items is null || request.Items.Count == 0)
            return Result<SalesInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        // G6-F1 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة يتخطّى الترحيل التلقائي (الإعداد AutoPostInvoices كما هو).
        var autoPost = await _systemSettingsRepo.GetBoolAsync("AutoPostInvoices", true, ct);

        var createResult = await _uow.ExecuteTransactionAsync<Result<SalesInvoiceDto>>(async () =>
        {
            try
            {
                // ── AllowDrafts setting gate ─────────────────────
                // G6-F1: حارس المسودات يقيس «هل الناتج مسودة؟» — طلب حفظ مسودة صريح أو تعطيل الترحيل التلقائي
                // (AllowDrafts=false + AutoPostInvoices=false يُنشئ مسودة بلا ترحيل ⇒ يُرفض).
                var allowDrafts = await _systemSettingsRepo.GetBoolAsync("AllowDrafts", true, ct);
                if (!allowDrafts && (request.SaveAsDraft || !autoPost))
                {
                    _logger.LogInformation("Draft invoices disabled via AllowDrafts setting");
                    return Result<SalesInvoiceDto>.Failure("السماح بالمسودات معطّل — يرجى الترحيل مباشرة");
                }

                // Resolve InvoiceNo INSIDE transaction — ReserveAsync raises the sequence without saving (D-08)
                var invoiceNoResult = await _documentSequenceService.ReserveAsync(
                    DocumentSequenceKeys.SalesInvoice, request.InvoiceNo, ct);
                if (!invoiceNoResult.IsSuccess)
                    return Result<SalesInvoiceDto>.Failure(invoiceNoResult.Error ?? "فشل في توليد رقم الفاتورة");

                var invoiceNo = invoiceNoResult.Value;
                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم فاتورة ملغاة سابقاً
                var duplicateInvoiceNo = await _uow.SalesInvoices.AnyIgnoreFiltersAsync(i => i.InvoiceNo == invoiceNo, ct);
                if (duplicateInvoiceNo)
                    return Result<SalesInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل");

                // Auto-assign default cash customer for cash sales only; Credit/Mixed require a real customer account
                var paymentType = (PaymentType)request.PaymentType;
                var defaultCashCustomerId = await _systemSettingsRepo.GetIntAsync("DefaultCashCustomerId", 1, ct);
                var customerId = request.CustomerId;
                if (paymentType == PaymentType.Cash)
                {
                    if (customerId <= 0)
                    {
                        customerId = defaultCashCustomerId;
                        _logger.LogInformation("Auto-assigned DefaultCashCustomerId={CustomerId} for cash sale", customerId);
                    }
                }
                else if (PaymentTypeRules.RequiresParty(paymentType)
                         && (customerId <= 0 || customerId == defaultCashCustomerId))
                {
                    return Result<SalesInvoiceDto>.Failure("البيع الآجل أو المختلط يتطلب اختيار حساب عميل (غير «عميل نقدي»).");
                }

                // Apply DefaultWarehouse fallback when WarehouseId is not provided
                var warehouseId = request.WarehouseId;
                if (warehouseId <= 0)
                {
                    var defaultWarehouse = await _systemSettingsRepo.GetStringAsync("DefaultWarehouse", "1", ct) ?? "1";
                    warehouseId = short.Parse(defaultWarehouse);
                    _logger.LogInformation("Applied DefaultWarehouse fallback: WarehouseId={WarehouseId}", warehouseId);
                }

                // G6-F1: فحص وجود العميل/الصندوق داخل المعاملة وقبل أي كتابة (نفس نمط G5 في PurchaseService)
                if (await _uow.Customers.GetByIdAsync(customerId, ct) is null)
                    return Result<SalesInvoiceDto>.Failure("العميل غير موجود");
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0
                    && await _uow.CashBoxes.GetByIdAsync(request.CashBoxId.Value, ct) is null)
                    return Result<SalesInvoiceDto>.Failure("الصندوق غير موجود");

                // F-09-2: خصم النسبة يُحسب من النسبة وحدها — لا يُمرَّر مبلغ ثابت معها (الكيان يرفض الجمع).
                var discountType = (DiscountType)request.DiscountType;
                var invoice = SalesInvoice.Create(
                    warehouseId: (short)warehouseId,
                    invoiceNo: invoiceNo,
                    customerId: customerId,
                    invoiceDate: request.InvoiceDate,
                    paymentType: paymentType,
                    discountAmount: discountType == DiscountType.Percentage ? 0m : request.DiscountAmount,
                    otherCharges: request.OtherCharges,
                    notes: request.Notes,
                    cashBoxId: request.CashBoxId,
                    discountType: discountType,
                    discountRate: request.DiscountRate
                );

                // TASK-070 (review Major): صفّر الخصم الثابت قبل إضافة السطور — AddItem يعيد الحساب بالخصم القديم
                // بينما المجموع الفرعي الجزئي أصغر منه فيرمي «الخصم لا يمكن أن يتجاوز…». النسبة ≤100 لا تتجاوز الجزئي.
                invoice.UpdateTotals(0m, invoice.OtherCharges, invoice.DiscountType, invoice.DiscountRate);
                foreach (var item in request.Items)
                {
                    var invoiceItem = SalesInvoiceLine.Create(
                        item.ProductId,
                        item.ProductUnitId,
                        item.Quantity,
                        item.UnitPrice,
                        (DiscountType)item.DiscountType,
                        item.DiscountRate,
                        item.ExpiryDate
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

                // ── Price Enforcement (server-side) ─────────────────────
                var preventBelowRetailPrice = await _systemSettingsRepo.GetBoolAsync("PreventBelowRetailPrice", false, ct);
                if (preventBelowRetailPrice)
                {
                    foreach (var item in request.Items)
                    {
                        if (item.ProductUnitId <= 0) continue;
                        var unit = await _uow.ProductUnits.FirstOrDefaultAsync(pu => pu.Id == item.ProductUnitId, ct);
                        if (unit != null && item.UnitPrice < unit.SalePrice)
                        {
                            _logger.LogWarning(
                                "Price enforcement: Item ProductId={ProductId}, unit price {UnitPrice} < registered price {RegisteredPrice}",
                                item.ProductId, item.UnitPrice, unit.SalePrice);
                            return Result<SalesInvoiceDto>.Failure(
                                $"سعر البيع أقل من السعر الرسمي للمنتج (معرف المنتج: {item.ProductId})");
                        }
                    }
                }

                await _uow.SalesInvoices.AddAsync(invoice, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Sales Invoice created as Draft: ID {Id} by User {UserId}", invoice.Id, userId);

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Validation error creating sales invoice draft");
                return Result<SalesInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sales invoice draft");
                return Result<SalesInvoiceDto>.Failure("حدث خطأ أثناء حفظ مسودة الفاتورة");
            }
        }, ct);

        if (!createResult.IsSuccess || createResult.Value is null)
            return createResult;

        // RULE-N213 / §2.3 — the auto-post runs its OWN transaction; never nest one inside another.
        // G6-F1 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة يتخطّى الترحيل التلقائي (الإعداد AutoPostInvoices كما هو).
        if (!request.SaveAsDraft && autoPost)
        {
            _logger.LogInformation("Auto-posting sales invoice {Id} via AutoPostInvoices setting", createResult.Value.Id);
            var postResult = await PostAsync(createResult.Value.Id, userId, ct);
            if (postResult.IsSuccess)
                return postResult;
            _logger.LogWarning("Auto-post failed for invoice {Id}: {Error} — returning draft", createResult.Value.Id, postResult.Error);
            return createResult;   // the draft is committed and stays valid
        }

        return createResult;
    }

    public async Task<Result<SalesInvoiceDto>> UpdateAsync(int id, UpdateSalesInvoiceRequest request, int userId, CancellationToken ct)
    {
        // G6-F1: نفس الفحص المبكر للأصناف في CreateAsync — قبل أي قراءة/معاملة/كتابة ونفس نص رفض الـMock (RULE-N167)
        if (request.Items is null || request.Items.Count == 0)
            return Result<SalesInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        var invoice = await _uow.SalesInvoices.FirstOrDefaultAsync(
            i => i.Id == id, ct, "Items");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status != InvoiceStatus.Draft)
            return Result<SalesInvoiceDto>.Failure("يمكن تعديل الفواتير المسودة فقط");

        // RULE-N213 — أي رفض داخل المعاملة يتراجع ويُفرغ ChangeTracker (فتُسقط تعديلات المسودة المرفوضة)
        return await _uow.ExecuteTransactionAsync<Result<SalesInvoiceDto>>(async () =>
        {
            try
            {
                var paymentType = (PaymentType)request.PaymentType;
                var defaultCashCustomerId = await _systemSettingsRepo.GetIntAsync("DefaultCashCustomerId", 1, ct);
                var customerId = request.CustomerId;
                if (paymentType == PaymentType.Cash)
                {
                    if (customerId <= 0)
                        customerId = defaultCashCustomerId;
                }
                else if (PaymentTypeRules.RequiresParty(paymentType)
                         && (customerId <= 0 || customerId == defaultCashCustomerId))
                {
                    return Result<SalesInvoiceDto>.Failure("البيع الآجل أو المختلط يتطلب اختيار حساب عميل (غير «عميل نقدي»).");
                }

                if (customerId > 0)
                {
                    var customer = await _uow.Customers.GetByIdAsync(customerId, ct);
                    if (customer == null)
                        return Result<SalesInvoiceDto>.Failure("العميل غير موجود");
                }

                // G6-F1: فحص وجود الصندوق قبل أي كتابة (نفس نمط G5 في PurchaseService.UpdateAsync)
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0)
                {
                    var cashBox = await _uow.CashBoxes.GetByIdAsync(request.CashBoxId.Value, ct);
                    if (cashBox == null)
                        return Result<SalesInvoiceDto>.Failure("الصندوق غير موجود");
                }

                invoice.UpdateDraftHeader(
                    customerId,
                    (short)request.WarehouseId,
                    request.InvoiceDate ?? invoice.InvoiceDate,
                    paymentType,
                    request.CashBoxId,
                    request.Notes);

                // Re-create items FIRST (so totals & paid are computed over the new lines)
                _uow.SalesInvoiceLines.DeleteRange(invoice.Items);
                invoice.Items.Clear();

                // TASK-070 (review Major): صفّر الخصم الثابت قبل إضافة السطور — AddItem يعيد الحساب بالخصم القديم
                // بينما المجموع الفرعي الجزئي أصغر منه فيرمي «الخصم لا يمكن أن يتجاوز…». النسبة ≤100 لا تتجاوز الجزئي.
                invoice.UpdateTotals(0m, invoice.OtherCharges, invoice.DiscountType, invoice.DiscountRate);
                foreach (var item in request.Items)
                {
                    var invoiceItem = SalesInvoiceLine.Create(
                        item.ProductId,
                        item.ProductUnitId,
                        item.Quantity,
                        item.UnitPrice,
                        (DiscountType)item.DiscountType,
                        item.DiscountRate,
                        item.ExpiryDate
                    );
                    invoice.AddItem(invoiceItem);
                }

                var discountType = (DiscountType)request.DiscountType;
                invoice.UpdateTotals(
                    discountType == DiscountType.Percentage ? 0m : request.DiscountAmount,
                    request.OtherCharges,
                    discountType,
                    request.DiscountRate);
                invoice.SetPaidAmount(request.PaidAmount);

                invoice.ValidatePaymentTerms();

                await _uow.SalesInvoices.UpdateAsync(invoice, ct);
                await _uow.SaveChangesAsync(ct);

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                return Result<SalesInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sales invoice {Id}", id);
                return Result<SalesInvoiceDto>.Failure("حدث خطأ أثناء تحديث الفاتورة");
            }
        }, ct);
    }

    public async Task<Result<SalesInvoiceDto>> PostAsync(int id, PostSalesInvoiceRequest request, int userId, CancellationToken ct)
    {
        // Delegate to the existing PostAsync which uses the invoice's own CashBoxId
        // The request can provide an override for CashBoxId if not already set
        if (request.CashBoxId.HasValue)
        {
            var invoice = await _uow.SalesInvoices.GetByIdAsync(id, ct);
            if (invoice != null && !invoice.CashBoxId.HasValue)
            {
                // CashBoxId can be set directly in the service if needed
                // For now, the existing post logic handles CashBoxId from the invoice entity
            }
        }

        return await PostAsync(id, userId, ct);
    }

    public async Task<Result<SalesInvoiceDto>> PostAsync(int id, int userId, CancellationToken ct)
    {
        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يُعيد «غير موجودة» لفاتورة ملغاة
        var invoice = await _uow.SalesInvoices.FirstOrDefaultIgnoreFiltersAsync(
            i => i.Id == id, ct, "Items.Product", "Items.ProductUnit");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("الفاتورة غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status == InvoiceStatus.Cancelled)
            return Result<SalesInvoiceDto>.Failure("الفاتورة ملغاة بالفعل", ErrorCodes.InvalidOperation);

        if (invoice.Status != InvoiceStatus.Draft)
        {
            _logger.LogWarning("Cannot post invoice {Id} because status is {Status}", invoice.Id, invoice.Status);
            return Result<SalesInvoiceDto>.Failure("يمكن فقط ترحيل الفواتير المسودة");
        }

        // ── TASK-070: شروط أنواع الدفع الثلاثة قبل أي خصم/معاملة ──────────
        try
        {
            invoice.ValidatePaymentTerms();
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Payment terms validation failed posting sales invoice {Id}: {Message}", id, ex.Message);
            return Result<SalesInvoiceDto>.Failure(ex.Message);
        }

        var allowNegativeStock = await _systemSettingsRepo.GetBoolAsync("AllowNegativeStock", false, ct);

        // ── D-03 (RULE-N207/N210): كل كتابة مخزنية بالوحدة الأساسية — اقرأ Factor لكل سطر أولاً
        var itemsList = invoice.Items.ToList();
        var lineUnits = new ProductUnit[itemsList.Count];
        var lineBaseQuantities = new decimal[itemsList.Count];
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var unit = item.ProductUnit ?? await _uow.ProductUnits.GetByIdAsync(item.ProductUnitId, ct);
            if (unit == null)
                return Result<SalesInvoiceDto>.Failure($"وحدة الصنف «{item.Product?.Name ?? item.ProductId.ToString()}» غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            lineUnits[i] = unit;
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(item.Quantity);
        }

        // ── 0. Price Enforcement (BEFORE Transaction) ──────────────
        var preventBelowRetailPrice = await _systemSettingsRepo.GetBoolAsync("PreventBelowRetailPrice", false, ct);
        var allowBelowCostSale = await _systemSettingsRepo.GetBoolAsync("AllowBelowCostSale", true, ct);

                if (preventBelowRetailPrice)
                {
                    foreach (var item in invoice.Items)
                    {
                        var unit = await _uow.ProductUnits.FirstOrDefaultAsync(pu => pu.Id == item.ProductUnitId, ct);
                if (unit != null && item.UnitPrice < unit.SalePrice)
                {
                    var productName = item.Product?.Name ?? $"معرف {item.ProductId}";
                    _logger.LogWarning(
                        "Price enforcement on post: Product '{Product}' unit price {UnitPrice} < registered price {RegisteredPrice}",
                        productName, item.UnitPrice, unit.SalePrice);
                    return Result<SalesInvoiceDto>.Failure(
                        $"سعر البيع أقل من السعر الرسمي للمنتج: {productName}");
                }
            }
        }

        if (!allowBelowCostSale)
        {
            // Fetch costs per distinct product for the warning check
            var productCosts = new Dictionary<int, decimal>();
            foreach (var productId in invoice.Items.Select(i => i.ProductId).Distinct())
            {
                var costResult = await _productCostService.GetAverageCostAsync(productId, ct);
                if (costResult.IsSuccess && costResult.Value > 0)
                    productCosts[productId] = costResult.Value;
            }

            // Minor #7: مقارنة سعر الوحدة المُدخلة بتكلفة الوحدة المُدخلة = متوسط تكلفة الأساس × Factor
            for (int i = 0; i < itemsList.Count; i++)
            {
                var item = itemsList[i];
                if (!productCosts.TryGetValue(item.ProductId, out var avgCostBase)) continue;

                var enteredUnitCost = FinancialRounding.Money(avgCostBase * lineUnits[i].Factor);
                if (item.UnitPrice < enteredUnitCost)
                {
                    var productName = item.Product?.Name ?? $"معرف {item.ProductId}";
                    _logger.LogWarning(
                        "Sale below cost: Product '{Product}' (unit price {UnitPrice} < unit cost {Cost}) for invoice #{InvoiceNo} — warning only, sale allowed",
                        productName, item.UnitPrice, enteredUnitCost, invoice.InvoiceNo);
                    // Per analysis: warning only, do not block — user can proceed
                }
            }
        }

        // 1. Validate Stock BEFORE Transaction (بالوحدة الأساسية — RULE-N207)
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var stockValidation = await _inventoryService.ValidateStockAsync(
                item.ProductId, invoice.WarehouseId, lineBaseQuantities[i], allowNegativeStock, ct);
            if (!stockValidation.IsSuccess)
                return Result<SalesInvoiceDto>.Failure(stockValidation.Error!);
        }

        // ── D-04 (F-13-1): رصيد العميل الموحّد (PartyBalanceCalculator: فواتير بيع مرحّلة − مرتجعات − سندات قبض)
        //    + متبقي الفاتورة الحالية > CreditLimit
        if (invoice.RemainingAmount > 0)
        {
            // G6-F1: القراءة بـIgnoreFilters — فلتر IsActive كان يُسقط عميلاً عُطِّل بعد إنشاء الفاتورة فلا تُرحَّل أبداً
            var customer = await _uow.Customers.FirstOrDefaultIgnoreFiltersAsync(c => c.Id == invoice.CustomerId, ct);
            if (customer == null)
                return Result<SalesInvoiceDto>.Failure("العميل غير موجود");

            var creditLimitAlert = await _systemSettingsRepo.GetBoolAsync("CreditLimitAlert", true, ct);
            if (creditLimitAlert && customer.CreditLimit > 0)
            {
                var customerBalance = await PartyBalanceCalculator.GetCustomerBalanceAsync(_uow, invoice.CustomerId, ct);
                if (customerBalance + invoice.RemainingAmount > customer.CreditLimit)
                {
                    _logger.LogWarning(
                        "Customer {CustomerId} credit limit exceeded. Limit: {Limit}, Outstanding: {Outstanding}, InvoiceRemaining: {Remaining}",
                        customer.Id, customer.CreditLimit, customerBalance, invoice.RemainingAmount);
                    return Result<SalesInvoiceDto>.Failure("تجاوز الحد الائتماني للعميل");
                }
            }
        }

        // 2. Open Transaction via ExecuteTransactionAsync
        return await _uow.ExecuteTransactionAsync<Result<SalesInvoiceDto>>(async () =>
        {
            try
            {
                invoice.Post();
                await _uow.SaveChangesAsync(ct);

                // 3. Deduct Stock (بالوحدة الأساسية — D-03/RULE-N207)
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
                        _logger.LogWarning("Stock decrease failed for sales invoice post: {Error}", stockResult.Error);
                        return Result<SalesInvoiceDto>.Failure(stockResult.Error!);
                    }
                }

                // 3a. FIFO/FEFO Batch Allocation — deduct from specific batches (BEFORE InventoryTransaction)
                var fifoAllocationsPerItem = new List<List<InventoryBatchAllocation>>(itemsList.Count);
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    var fifoResult = await _fifoAllocationService.DeductFromBatchesAsync(
                        item.ProductId,
                        invoice.WarehouseId,
                        lineBaseQuantities[i],
                        item.Id,
                        userId,
                        ct);

                    if (!fifoResult.IsSuccess)
                    {
                        _logger.LogWarning("FIFO allocation failed for sales invoice {Id}, Product {ProductId}: {Error}",
                            invoice.Id, item.ProductId, fifoResult.Error);
                        return Result<SalesInvoiceDto>.Failure(fifoResult.Error!);
                    }

                    fifoAllocationsPerItem.Add(fifoResult.Value ?? new List<InventoryBatchAllocation>());
                }

                // 3a-1. RULE-N211 + D-01 (F-12-1/2) — تكلفة السطر = تكلفة الوحدة المُدخلة (المتوسط المرجّح الأساسي × Factor)،
                //        والربح = LineTotal − (Quantity × UnitCost) — إجمالي قبل خصم ترويسة الفاتورة.
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    var enteredUnitCost = WeightedEnteredUnitCost(fifoAllocationsPerItem[i], lineUnits[i].Factor);
                    if (enteredUnitCost is null) continue;

                    item.SetUnitCost(enteredUnitCost.Value);
                    item.SetProfitAmount(FinancialRounding.Money(
                        item.LineTotal - (item.Quantity * enteredUnitCost.Value)));
                }

                // 3b. Create InventoryTransaction audit trail for stock decrease (batch allocations recorded in InventoryTransactionLineBatches)
                var invTxSeq = await _documentSequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryTransaction, null, ct);
                if (!invTxSeq.IsSuccess)
                {
                    _logger.LogWarning("Failed to reserve inventory transaction number for sales invoice post {Id}: {Error}",
                        invoice.Id, invTxSeq.Error);
                    return Result<SalesInvoiceDto>.Failure(
                        "تعذر حجز رقم حركة المخزون — أعد المحاولة", invTxSeq.ErrorCode);
                }
                else
                {
                    var invTx = InventoryTransaction.Create(
                        invTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                        InventoryTransactionType.Sale,
                        (short)invoice.WarehouseId,
                        InventoryReferenceType.SalesInvoice,
                        invoice.Id,
                        $"بيع - فاتورة رقم {invoice.InvoiceNo}");
                    for (int i = 0; i < itemsList.Count; i++)
                    {
                        var item = itemsList[i];
                        var allocations = fifoAllocationsPerItem[i];

                        // RULE-N207: السطر يحفظ كمية المستخدم وتكلفته + ProductUnitId (والدفعات بالوحدة الأساسية)
                        var invLine = InventoryTransactionLine.Create(
                            invTx.Id, item.ProductUnitId, item.Quantity, item.UnitPrice, null, (short)invoice.WarehouseId);

                        // TASK-077: تخصيصات الدفعات تُسجَّل صفوفاً (InventoryBatchId, Quantity) — بلا عمود نصي
                        foreach (var allocation in allocations)
                            invLine.AddBatchAllocation(allocation.BatchId, allocation.Quantity);

                        invTx.AddLine(invLine);
                    }
                    await _uow.InventoryTransactions.AddAsync(invTx, ct);
                }

                await _uow.SaveChangesAsync(ct);

                // 7. Auto-print intent logging (actual print triggered from the Desktop in-process)
                var autoPrint = await _systemSettingsRepo.GetBoolAsync("AutoPrintAfterPosting", false, ct);
                if (autoPrint)
                {
                    _logger.LogInformation("AutoPrintAfterPosting enabled for sales invoice {InvoiceId}", invoice.Id);
                }

                return await GetByIdAsync(invoice.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception posting sales invoice {Id}: {Message}", id, ex.Message);
                return Result<SalesInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting sales invoice {Id}", id);
                return Result<SalesInvoiceDto>.Failure("حدث خطأ أثناء ترحيل الفاتورة");
            }
        }, ct);
    }

    public async Task<Result<SalesInvoiceDto>> CancelAsync(int id, int userId, CancellationToken ct)
    {
        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يحجب الفاتورة الملغاة
        // فيصير حارس «الفاتورة ملغاة بالفعل» غير قابل للبلوغ
        var invoice = await _uow.SalesInvoices.FirstOrDefaultIgnoreFiltersAsync(
            i => i.Id == id, ct, "Items.Product", "Items.ProductUnit");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("الفاتورة غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status == InvoiceStatus.Cancelled)
            return Result<SalesInvoiceDto>.Failure("الفاتورة ملغاة بالفعل", ErrorCodes.InvalidOperation);

        // قرار المالك 2026-12-26 (RULE-N263): لا تُلغى فاتورة المبيعات المُرحَّلة — تُعكس بمرتجع بيع كامل/جزئي
        if (invoice.Status == InvoiceStatus.Posted)
            return Result<SalesInvoiceDto>.Failure(
                "لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)",
                ErrorCodes.InvalidOperation);

        // GUARD: Check for posted returns referencing this invoice
        var hasReturns = await _uow.SalesReturns.AnyAsync(
            r => r.SalesInvoiceId == id && r.Status == InvoiceStatus.Posted, ct);
        if (hasReturns)
            return Result<SalesInvoiceDto>.Failure("لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.",
                ErrorCodes.InvalidOperation);

        // GUARD: Check for customer receipts applied to this invoice (posted receipts only — R-9)
        var hasPayments = await _uow.CustomerReceiptApplications.AnyAsync(
            a => a.SalesInvoiceId == id
                 && a.CustomerReceipt != null
                 && a.CustomerReceipt.Status == InvoiceStatus.Posted, ct);
        if (hasPayments)
            return Result<SalesInvoiceDto>.Failure("لا يمكن إلغاء فاتورة تم تحصيل جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.",
                ErrorCodes.InvalidOperation);

        // ── D-03: كل كتابة مخزنية بالوحدة الأساسية — اقرأ Factor لكل سطر أولاً
        var itemsList = invoice.Items.ToList();
        var lineBaseQuantities = new decimal[itemsList.Count];
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var unit = item.ProductUnit ?? await _uow.ProductUnits.GetByIdAsync(item.ProductUnitId, ct);
            if (unit == null)
                return Result<SalesInvoiceDto>.Failure($"وحدة الصنف «{item.Product?.Name ?? item.ProductId.ToString()}» غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(item.Quantity);
        }

        return await _uow.ExecuteTransactionAsync<Result<SalesInvoiceDto>>(async () =>
        {
            try
            {
                if (invoice.Status == InvoiceStatus.Posted)
                {
                    // 3a. Load original InventoryTransaction + its batch allocations BEFORE any write (fast fail)
                    var originalInvTx = await _uow.InventoryTransactions.FirstOrDefaultAsync(
                        t => t.ReferenceType == InventoryReferenceType.SalesInvoice
                             && t.ReferenceId == id,
                        ct, "Lines", "Lines.BatchAllocations");

                    if (originalInvTx == null
                        || originalInvTx.Lines.Count == 0
                        || originalInvTx.Lines.Any(l => l.BatchAllocations.Count == 0))
                    {
                        _logger.LogWarning(
                            "Sales invoice cancel refused — batch consumption record missing for invoice {Id} (Tx found: {HasTx}, Lines: {LineCount})",
                            id, originalInvTx != null, originalInvTx?.Lines.Count ?? 0);
                        return Result<SalesInvoiceDto>.Failure(
                            "سجل استهلاك دفعات هذه الفاتورة غير متوفر لإعادة الكمية — لا يمكن إلغاؤها بأمان");
                    }

                    // تحقق من وجود كل دفعة في التخصيصات قبل أي كتابة
                    var batchesById = new Dictionary<int, InventoryBatch>();
                    foreach (var allocation in originalInvTx.Lines.SelectMany(l => l.BatchAllocations))
                    {
                        if (batchesById.ContainsKey(allocation.InventoryBatchId)) continue;
                        var batch = await _uow.InventoryBatches.GetByIdAsync(allocation.InventoryBatchId, ct);
                        if (batch == null)
                        {
                            _logger.LogWarning(
                                "Sales invoice cancel refused — original batch {BatchId} not found for invoice {Id}",
                                allocation.InventoryBatchId, id);
                            return Result<SalesInvoiceDto>.Failure("الدفعة الأصلية لهذه الفاتورة غير موجودة — لا يمكن إلغاؤها بأمان");
                        }
                        batchesById[allocation.InventoryBatchId] = batch;
                    }

                    // Reverse Stock (بالوحدة الأساسية — D-03/RULE-N207)
                    for (int i = 0; i < itemsList.Count; i++)
                    {
                        var item = itemsList[i];
                        var stockResult = await _inventoryService.IncreaseStockAsync(
                            item.ProductId,
                            invoice.WarehouseId,
                            lineBaseQuantities[i],
                            unitCost: item.UnitPrice,
                            userId: userId,
                            ct: ct);

                        if (!stockResult.IsSuccess)
                        {
                            _logger.LogWarning("Stock increase reversal failed for sales invoice cancel: {Error}", stockResult.Error);
                            return Result<SalesInvoiceDto>.Failure(stockResult.Error!);
                        }
                    }

                    // 3a-1. Restore FIFO batch quantities from the pre-loaded batches
                    foreach (var allocation in originalInvTx.Lines.SelectMany(l => l.BatchAllocations))
                    {
                        var batch = batchesById[allocation.InventoryBatchId];
                        batch.IncreaseRemaining(allocation.Quantity);
                        _logger.LogInformation(
                            "FIFO batch restored: Batch {BatchId} +{Quantity} for cancelled sales invoice {InvoiceId}",
                            batch.Id, allocation.Quantity, id);
                    }

                    // 3b. Create InventoryTransaction audit trail for stock reversal (cancellation)
                    var cancelInvTxSeq = await _documentSequenceService.ReserveAsync(
                        DocumentSequenceKeys.InventoryTransaction, null, ct);
                    if (!cancelInvTxSeq.IsSuccess)
                    {
                        _logger.LogWarning("Failed to reserve inventory transaction number for sales invoice cancel {Id}: {Error}",
                            invoice.Id, cancelInvTxSeq.Error);
                        return Result<SalesInvoiceDto>.Failure(
                            "تعذر حجز رقم حركة المخزون — أعد المحاولة", cancelInvTxSeq.ErrorCode);
                    }
                    else
                    {
                        var invTx = InventoryTransaction.Create(
                            cancelInvTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                            InventoryTransactionType.SaleReturn,
                            (short)invoice.WarehouseId,
                            InventoryReferenceType.SalesInvoice,
                            invoice.Id,
                            $"إلغاء بيع - فاتورة رقم {invoice.InvoiceNo}");
                        foreach (var item in invoice.Items)
                        {
                            invTx.AddLine(InventoryTransactionLine.Create(
                                invTx.Id, item.ProductUnitId, item.Quantity, item.UnitPrice, null, (short)invoice.WarehouseId));
                        }
                        await _uow.InventoryTransactions.AddAsync(invTx, ct);
                    }
                }

                // Zero out PaidAmount before Cancel() — financial entries have already been reversed
                if (invoice.PaidAmount > 0)
                    invoice.SetPaidAmount(0);

                invoice.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Sales Invoice cancelled: ID {Id} by User {UserId}", invoice.Id, userId);

                // G6 — القراءة بعد الإلغاء عبر الفلتر العام تُعيد null ⇒ Failure داخل المعاملة فيتراجع الإلغاء (RULE-N213).
                // نقرأ بـIgnoreQueryFilters ونعيد DTO للفاتورة الملغاة.
                // G6-F1 (RULE-N251): "Items" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
                var cancelled = await _uow.SalesInvoices.FirstOrDefaultIgnoreFiltersAsync(
                    i => i.Id == invoice.Id, ct, "Items");
                if (cancelled == null)
                    return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);
                var names = await BuildNameLookupAsync(new[] { cancelled }, ct);
                return Result<SalesInvoiceDto>.Success(MapToDto(cancelled, names));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception cancelling sales invoice {Id}: {Message}", id, ex.Message);
                return Result<SalesInvoiceDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling sales invoice {Id}", id);
                return Result<SalesInvoiceDto>.Failure("حدث خطأ أثناء إلغاء الفاتورة");
            }
        }, ct);
    }

    /// <summary>
    /// G6-F1 (RULE-N251): قاموس أسماء العرض المحمَّل بـIgnoreQueryFilters — العميل/المخزن/الصندوق/الصنف/الوحدة
    /// (كلها بفلاتر HasQueryFilter(IsActive)) + باركود وحدة الإدخال — فالمعطَّل كان يسقط من Include فيظهر «غير معروف».
    /// </summary>
    private sealed record SalesNameLookup(
        Dictionary<int, string> CustomerNames,
        Dictionary<int, string> WarehouseNames,
        Dictionary<int, string> CashBoxNames,
        Dictionary<int, string> ProductNames,
        Dictionary<int, string> UnitNamesByProductUnitId,
        Dictionary<int, string?> UnitBarcodesByProductUnitId);

    /// <summary>
    /// G6-F1 (RULE-N251): استعلام واحد لكل نوع اسم — للمعرّفات الموجودة في الصفحة/الفاتورة فقط (0 للفارغة).
    /// وحدة الإدخال من ProductUnit←Unit في استعلام واحد (IgnoreQueryFilters يسري على الـInclude أيضاً).
    /// </summary>
    private async Task<SalesNameLookup> BuildNameLookupAsync(
        IReadOnlyCollection<SalesInvoice> invoices, CancellationToken ct)
    {
        var customerIds = invoices.Select(i => i.CustomerId).ToHashSet();
        var warehouseIds = invoices.Select(i => (int)i.WarehouseId).ToHashSet();
        var cashBoxIds = invoices.Where(i => i.CashBoxId is > 0).Select(i => i.CashBoxId!.Value).ToHashSet();
        var productIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductId).ToHashSet();
        var productUnitIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductUnitId).ToHashSet();

        var customerNames = customerIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Customers.ToListAsync(
                    c => customerIds.Contains(c.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(c => c.Id, c => c.Name);

        var warehouseNames = warehouseIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Warehouses.ToListAsync(
                    w => warehouseIds.Contains(w.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(w => (int)w.Id, w => w.Name); // Warehouse.Id = new short ⇒ المفتاح int موحَّد مع الفرع الفارغ

        var cashBoxNames = cashBoxIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.CashBoxes.ToListAsync(
                    b => cashBoxIds.Contains(b.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(b => b.Id, b => b.Name);

        var productNames = productIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Products.ToListAsync(
                    p => productIds.Contains(p.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(p => p.Id, p => p.Name);

        var unitNamesByProductUnitId = new Dictionary<int, string>();
        var unitBarcodesByProductUnitId = new Dictionary<int, string?>();
        if (productUnitIds.Count > 0)
        {
            var productUnits = await _uow.ProductUnits.ToListAsync(
                pu => productUnitIds.Contains(pu.Id),
                q => q.Include(pu => pu.Unit),
                ct,
                ignoreQueryFilters: true);
            foreach (var pu in productUnits)
            {
                if (!string.IsNullOrWhiteSpace(pu.Unit?.Name))
                    unitNamesByProductUnitId[pu.Id] = pu.Unit!.Name;
                if (!string.IsNullOrWhiteSpace(pu.Barcode))
                    unitBarcodesByProductUnitId[pu.Id] = pu.Barcode;
            }
        }

        return new SalesNameLookup(
            customerNames, warehouseNames, cashBoxNames, productNames,
            unitNamesByProductUnitId, unitBarcodesByProductUnitId);
    }

    private static string NameOrUnknown(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name)
            ? name
            : "غير معروف";

    private static string? NameOrNull(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name) ? name : null;

    private static SalesInvoiceDto MapToDto(SalesInvoice i, SalesNameLookup names, decimal postedApplied = 0m)
    {
        return new SalesInvoiceDto(
            i.Id,
            i.InvoiceNo,
            i.CustomerId,
            NameOrUnknown(names.CustomerNames, i.CustomerId),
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
            CustomerReceiptApplicationCalculator.EffectivePaid(i.PaidAmount, postedApplied),
            CustomerReceiptApplicationCalculator.EffectiveRemaining(i.NetTotal, i.PaidAmount, postedApplied),
            i.Notes,
            (byte)i.Status,
            i.CashBoxId,
            i.CashBoxId is > 0 ? NameOrUnknown(names.CashBoxNames, i.CashBoxId.Value) : null,
            i.Items.Select(it => new SalesInvoiceLineDto(
                it.Id,
                it.ProductId,
                NameOrUnknown(names.ProductNames, it.ProductId),
                it.Quantity,
                it.UnitPrice,
                it.LineTotal,
                it.ProductUnitId,
                (byte)it.DiscountType,
                it.DiscountRate,
                it.DiscountAmount,
                it.UnitCost,
                it.ProfitAmount,
                it.ExpiryDate,
                NameOrNull(names.UnitNamesByProductUnitId, it.ProductUnitId),
                names.UnitBarcodesByProductUnitId.GetValueOrDefault(it.ProductUnitId)
            )).ToList()
        );
    }
}
