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

    public Result<SalesInvoiceDto> GetById(int id)
    {
        // G6 — نظير G5-03: الفلتر العام (Status != Cancelled) يحجب الفاتورة الملغاة — نقرأ متجاهلاً الفلاتر
        // حتى تُقرأ الفاتورة الملغاة للعرض (ويبقى حارس التعديل يعمل على الحالة).
        // G6-F1 (RULE-N251): "Items" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (المعطَّل يسقط من Include)
        var invoice = _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(
            i => i.Id == id, "Items");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

        // TASK-086 §16: القيمة الفعلية = PaidAmount المخزَّن (المدفوع عند الإنشاء) + تخصيصات سندات القبض المرحّلة
        var postedApplied = CustomerReceiptApplicationCalculator.GetPostedApplied(_uow, invoice.Id);
        var names = BuildNameLookup(new[] { invoice });
        return Result<SalesInvoiceDto>.Success(MapToDto(invoice, names, postedApplied));
    }

    public Result<PagedResult<SalesInvoiceDto>> GetAll(
        int? customerId, 
        int? status, 
        string? search = null, 
        DateTime? from = null, 
        DateTime? to = null, 
        int page = 1, 
        int pageSize = 10, 
        bool includeInactive = false)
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

        var (items, total) = _uow.SalesInvoices.GetPaged(
            predicate, q => q.OrderByDescending(i => i.InvoiceDate), page, pageSize, ignoreQueryFilters, includes);

        // TASK-086 §16: استعلام واحد لمخصصات سندات القبض المرحّلة لكل فواتير الصفحة
        var postedAppliedByInvoice = CustomerReceiptApplicationCalculator
            .GetPostedAppliedByInvoice(_uow, items.Select(i => i.Id).ToList());
        var names = BuildNameLookup(items);
        var dtos = items
            .Select(i => MapToDto(i, names, postedAppliedByInvoice.GetValueOrDefault(i.Id, 0m)))
            .ToList();

        return Result<PagedResult<SalesInvoiceDto>>.Success(PagedResult<SalesInvoiceDto>.Create(dtos, total, page, pageSize));
    }

    public Result<SalesInvoiceDto> Create(CreateSalesInvoiceRequest request, int userId)
    {
        // G6-F1: فحص مبكر للأصناف قبل المعاملة — نفس نص رفض الـMock (RULE-N167)
        // (أما حلّ الافتراضيين وفحص وجود العميل/الصندوق فيجري داخل المعاملة وقبل أي كتابة — انظر أدناه)
        if (request.Items is null || request.Items.Count == 0)
            return Result<SalesInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        // G6-F1 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة يتخطّى الترحيل التلقائي (الإعداد AutoPostInvoices كما هو).
        var autoPost = _systemSettingsRepo.GetBool("AutoPostInvoices", true);

        var createResult = _uow.ExecuteTransaction<Result<SalesInvoiceDto>>(() =>
        {
            try
            {
                // ── AllowDrafts setting gate ─────────────────────
                // G6-F1: حارس المسودات يقيس «هل الناتج مسودة؟» — طلب حفظ مسودة صريح أو تعطيل الترحيل التلقائي
                // (AllowDrafts=false + AutoPostInvoices=false يُنشئ مسودة بلا ترحيل ⇒ يُرفض).
                var allowDrafts = _systemSettingsRepo.GetBool("AllowDrafts", true);
                if (!allowDrafts && (request.SaveAsDraft || !autoPost))
                {
                    _logger.LogInformation("Draft invoices disabled via AllowDrafts setting");
                    return Result<SalesInvoiceDto>.Failure("السماح بالمسودات معطّل — يرجى الترحيل مباشرة");
                }

                // Resolve InvoiceNo INSIDE transaction — Reserve raises the sequence without saving (D-08)
                var invoiceNoResult = _documentSequenceService.Reserve(
                    DocumentSequenceKeys.SalesInvoice, request.InvoiceNo);
                if (!invoiceNoResult.IsSuccess)
                    return Result<SalesInvoiceDto>.Failure(invoiceNoResult.Error ?? "فشل في توليد رقم الفاتورة");

                var invoiceNo = invoiceNoResult.Value;
                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم فاتورة ملغاة سابقاً
                var duplicateInvoiceNo = _uow.SalesInvoices.AnyIgnoreFilters(i => i.InvoiceNo == invoiceNo);
                if (duplicateInvoiceNo)
                    return Result<SalesInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل");

                // Auto-assign default cash customer for cash sales only; Credit/Mixed require a real customer account
                var paymentType = (PaymentType)request.PaymentType;
                var defaultCashCustomerId = _systemSettingsRepo.GetInt("DefaultCashCustomerId", 1);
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
                    var defaultWarehouse = _systemSettingsRepo.GetString("DefaultWarehouse", "1") ?? "1";
                    warehouseId = short.Parse(defaultWarehouse);
                    _logger.LogInformation("Applied DefaultWarehouse fallback: WarehouseId={WarehouseId}", warehouseId);
                }

                // G6-F1: فحص وجود العميل/الصندوق داخل المعاملة وقبل أي كتابة (نفس نمط G5 في PurchaseService)
                if (_uow.Customers.GetById(customerId) is null)
                    return Result<SalesInvoiceDto>.Failure("العميل غير موجود");
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0
                    && _uow.CashBoxes.GetById(request.CashBoxId.Value) is null)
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
                var preventBelowRetailPrice = _systemSettingsRepo.GetBool("PreventBelowRetailPrice", false);
                if (preventBelowRetailPrice)
                {
                    foreach (var item in request.Items)
                    {
                        if (item.ProductUnitId <= 0) continue;
                        var unit = _uow.ProductUnits.FirstOrDefault(pu => pu.Id == item.ProductUnitId);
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

                _uow.SalesInvoices.Add(invoice);
                _uow.SaveChanges();

                _logger.LogInformation("Sales Invoice created as Draft: ID {Id} by User {UserId}", invoice.Id, userId);

                return GetById(invoice.Id);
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
        });

        if (!createResult.IsSuccess || createResult.Value is null)
            return createResult;

        // RULE-N213 / §2.3 — the auto-post runs its OWN transaction; never nest one inside another.
        // G6-F1 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة يتخطّى الترحيل التلقائي (الإعداد AutoPostInvoices كما هو).
        if (!request.SaveAsDraft && autoPost)
        {
            _logger.LogInformation("Auto-posting sales invoice {Id} via AutoPostInvoices setting", createResult.Value.Id);
            var postResult = Post(createResult.Value.Id, userId);
            if (postResult.IsSuccess)
                return postResult;
            _logger.LogWarning("Auto-post failed for invoice {Id}: {Error} — returning draft", createResult.Value.Id, postResult.Error);
            return createResult;   // the draft is committed and stays valid
        }

        return createResult;
    }

    public Result<SalesInvoiceDto> Update(int id, UpdateSalesInvoiceRequest request, int userId)
    {
        // G6-F1: نفس الفحص المبكر للأصناف في CreateAsync — قبل أي قراءة/معاملة/كتابة ونفس نص رفض الـMock (RULE-N167)
        if (request.Items is null || request.Items.Count == 0)
            return Result<SalesInvoiceDto>.Failure("لا يمكن حفظ الفاتورة بدون أصناف");

        var invoice = _uow.SalesInvoices.FirstOrDefault(
            i => i.Id == id, "Items");

        if (invoice == null)
            return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);

        if (invoice.Status != InvoiceStatus.Draft)
            return Result<SalesInvoiceDto>.Failure("يمكن تعديل الفواتير المسودة فقط");

        // RULE-N213 — أي رفض داخل المعاملة يتراجع ويُفرغ ChangeTracker (فتُسقط تعديلات المسودة المرفوضة)
        return _uow.ExecuteTransaction<Result<SalesInvoiceDto>>(() =>
        {
            try
            {
                var paymentType = (PaymentType)request.PaymentType;
                var defaultCashCustomerId = _systemSettingsRepo.GetInt("DefaultCashCustomerId", 1);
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
                    var customer = _uow.Customers.GetById(customerId);
                    if (customer == null)
                        return Result<SalesInvoiceDto>.Failure("العميل غير موجود");
                }

                // G6-F1: فحص وجود الصندوق قبل أي كتابة (نفس نمط G5 في PurchaseService.UpdateAsync)
                if (request.CashBoxId.HasValue && request.CashBoxId.Value > 0)
                {
                    var cashBox = _uow.CashBoxes.GetById(request.CashBoxId.Value);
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

                _uow.SalesInvoices.Update(invoice);
                _uow.SaveChanges();

                return GetById(invoice.Id);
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
        });
    }

    public Result<SalesInvoiceDto> Post(int id, PostSalesInvoiceRequest request, int userId)
    {
        // Delegate to the existing Post which uses the invoice's own CashBoxId
        // The request can provide an override for CashBoxId if not already set
        if (request.CashBoxId.HasValue)
        {
            var invoice = _uow.SalesInvoices.GetById(id);
            if (invoice != null && !invoice.CashBoxId.HasValue)
            {
                // CashBoxId can be set directly in the service if needed
                // For now, the existing post logic handles CashBoxId from the invoice entity
            }
        }

        return Post(id, userId);
    }

    public Result<SalesInvoiceDto> Post(int id, int userId)
    {
        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يُعيد «غير موجودة» لفاتورة ملغاة
        var invoice = _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(
            i => i.Id == id, "Items.Product", "Items.ProductUnit");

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

        var allowNegativeStock = _systemSettingsRepo.GetBool("AllowNegativeStock", false);

        // ── D-03 (RULE-N207/N210): كل كتابة مخزنية بالوحدة الأساسية — اقرأ Factor لكل سطر أولاً
        var itemsList = invoice.Items.ToList();
        var lineUnits = new ProductUnit[itemsList.Count];
        var lineBaseQuantities = new decimal[itemsList.Count];
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var unit = item.ProductUnit ?? _uow.ProductUnits.GetById(item.ProductUnitId);
            if (unit == null)
                return Result<SalesInvoiceDto>.Failure($"وحدة الصنف «{item.Product?.Name ?? item.ProductId.ToString()}» غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            lineUnits[i] = unit;
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(item.Quantity);
        }

        // ── 0. Price Enforcement (BEFORE Transaction) ──────────────
        var preventBelowRetailPrice = _systemSettingsRepo.GetBool("PreventBelowRetailPrice", false);
        var allowBelowCostSale = _systemSettingsRepo.GetBool("AllowBelowCostSale", true);

                if (preventBelowRetailPrice)
                {
                    foreach (var item in invoice.Items)
                    {
                        var unit = _uow.ProductUnits.FirstOrDefault(pu => pu.Id == item.ProductUnitId);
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
                var costResult = _productCostService.GetAverageCost(productId);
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
            var stockValidation = _inventoryService.ValidateStock(
                item.ProductId, invoice.WarehouseId, lineBaseQuantities[i], allowNegativeStock);
            if (!stockValidation.IsSuccess)
                return Result<SalesInvoiceDto>.Failure(stockValidation.Error!);
        }

        // ── D-04 (F-13-1): رصيد العميل الموحّد (PartyBalanceCalculator: فواتير بيع مرحّلة − مرتجعات − سندات قبض)
        //    + متبقي الفاتورة الحالية > CreditLimit
        if (invoice.RemainingAmount > 0)
        {
            // G6-F1: القراءة بـIgnoreFilters — فلتر IsActive كان يُسقط عميلاً عُطِّل بعد إنشاء الفاتورة فلا تُرحَّل أبداً
            var customer = _uow.Customers.FirstOrDefaultIgnoreFilters(c => c.Id == invoice.CustomerId);
            if (customer == null)
                return Result<SalesInvoiceDto>.Failure("العميل غير موجود");

            var creditLimitAlert = _systemSettingsRepo.GetBool("CreditLimitAlert", true);
            if (creditLimitAlert && customer.CreditLimit > 0)
            {
                var customerBalance = PartyBalanceCalculator.GetCustomerBalance(_uow, invoice.CustomerId);
                if (customerBalance + invoice.RemainingAmount > customer.CreditLimit)
                {
                    _logger.LogWarning(
                        "Customer {CustomerId} credit limit exceeded. Limit: {Limit}, Outstanding: {Outstanding}, InvoiceRemaining: {Remaining}",
                        customer.Id, customer.CreditLimit, customerBalance, invoice.RemainingAmount);
                    return Result<SalesInvoiceDto>.Failure("تجاوز الحد الائتماني للعميل");
                }
            }
        }

        // 2. Open Transaction via ExecuteTransaction
        return _uow.ExecuteTransaction<Result<SalesInvoiceDto>>(() =>
        {
            try
            {
                invoice.Post();
                _uow.SaveChanges();

                // 3. Deduct Stock (بالوحدة الأساسية — D-03/RULE-N207)
                for (int i = 0; i < itemsList.Count; i++)
                {
                    var item = itemsList[i];
                    var stockResult = _inventoryService.DecreaseStock(
                        item.ProductId,
                        invoice.WarehouseId,
                        lineBaseQuantities[i],
                        unitCost: item.UnitPrice,
                        userId: userId);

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
                    var fifoResult = _fifoAllocationService.DeductFromBatches(
                        item.ProductId,
                        invoice.WarehouseId,
                        lineBaseQuantities[i],
                        item.Id,
                        userId);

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
                var invTxSeq = _documentSequenceService.Reserve(
                    DocumentSequenceKeys.InventoryTransaction, null);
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
                    _uow.InventoryTransactions.Add(invTx);
                }

                _uow.SaveChanges();

                // 7. Auto-print intent logging (actual print triggered from the Desktop in-process)
                var autoPrint = _systemSettingsRepo.GetBool("AutoPrintAfterPosting", false);
                if (autoPrint)
                {
                    _logger.LogInformation("AutoPrintAfterPosting enabled for sales invoice {InvoiceId}", invoice.Id);
                }

                return GetById(invoice.Id);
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
        });
    }

    public Result<SalesInvoiceDto> Cancel(int id, int userId)
    {
        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يحجب الفاتورة الملغاة
        // فيصير حارس «الفاتورة ملغاة بالفعل» غير قابل للبلوغ
        var invoice = _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(
            i => i.Id == id, "Items.Product", "Items.ProductUnit");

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
        var hasReturns = _uow.SalesReturns.Any(
            r => r.SalesInvoiceId == id && r.Status == InvoiceStatus.Posted);
        if (hasReturns)
            return Result<SalesInvoiceDto>.Failure("لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.",
                ErrorCodes.InvalidOperation);

        // GUARD: Check for customer receipts applied to this invoice (posted receipts only — R-9)
        var hasPayments = _uow.CustomerReceiptApplications.Any(
            a => a.SalesInvoiceId == id
                 && a.CustomerReceipt != null
                 && a.CustomerReceipt.Status == InvoiceStatus.Posted);
        if (hasPayments)
            return Result<SalesInvoiceDto>.Failure("لا يمكن إلغاء فاتورة تم تحصيل جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.",
                ErrorCodes.InvalidOperation);

        // ── D-03: كل كتابة مخزنية بالوحدة الأساسية — اقرأ Factor لكل سطر أولاً
        var itemsList = invoice.Items.ToList();
        var lineBaseQuantities = new decimal[itemsList.Count];
        for (int i = 0; i < itemsList.Count; i++)
        {
            var item = itemsList[i];
            var unit = item.ProductUnit ?? _uow.ProductUnits.GetById(item.ProductUnitId);
            if (unit == null)
                return Result<SalesInvoiceDto>.Failure($"وحدة الصنف «{item.Product?.Name ?? item.ProductId.ToString()}» غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesInvoiceDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(item.Quantity);
        }

        return _uow.ExecuteTransaction<Result<SalesInvoiceDto>>(() =>
        {
            try
            {
                if (invoice.Status == InvoiceStatus.Posted)
                {
                    // 3a. Load original InventoryTransaction + its batch allocations BEFORE any write (fast fail)
                    var originalInvTx = _uow.InventoryTransactions.FirstOrDefault(
                        t => t.ReferenceType == InventoryReferenceType.SalesInvoice
                             && t.ReferenceId == id,
                        "Lines", "Lines.BatchAllocations");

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
                        var batch = _uow.InventoryBatches.GetById(allocation.InventoryBatchId);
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
                        var stockResult = _inventoryService.IncreaseStock(
                            item.ProductId,
                            invoice.WarehouseId,
                            lineBaseQuantities[i],
                            unitCost: item.UnitPrice,
                            userId: userId);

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
                    var cancelInvTxSeq = _documentSequenceService.Reserve(
                        DocumentSequenceKeys.InventoryTransaction, null);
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
                        _uow.InventoryTransactions.Add(invTx);
                    }
                }

                // Zero out PaidAmount before Cancel() — financial entries have already been reversed
                if (invoice.PaidAmount > 0)
                    invoice.SetPaidAmount(0);

                invoice.Cancel();
                _uow.SaveChanges();

                _logger.LogInformation("Sales Invoice cancelled: ID {Id} by User {UserId}", invoice.Id, userId);

                // G6 — القراءة بعد الإلغاء عبر الفلتر العام تُعيد null ⇒ Failure داخل المعاملة فيتراجع الإلغاء (RULE-N213).
                // نقرأ بـIgnoreQueryFilters ونعيد DTO للفاتورة الملغاة.
                // G6-F1 (RULE-N251): "Items" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
                var cancelled = _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(
                    i => i.Id == invoice.Id, "Items");
                if (cancelled == null)
                    return Result<SalesInvoiceDto>.Failure("فاتورة المبيعات غير موجودة", ErrorCodes.NotFound);
                var names = BuildNameLookup(new[] { cancelled });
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
        });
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
    private SalesNameLookup BuildNameLookup(
        IReadOnlyCollection<SalesInvoice> invoices)
    {
        var customerIds = invoices.Select(i => i.CustomerId).ToHashSet();
        var warehouseIds = invoices.Select(i => (int)i.WarehouseId).ToHashSet();
        var cashBoxIds = invoices.Where(i => i.CashBoxId is > 0).Select(i => i.CashBoxId!.Value).ToHashSet();
        var productIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductId).ToHashSet();
        var productUnitIds = invoices.SelectMany(i => i.Items).Select(it => it.ProductUnitId).ToHashSet();

        var customerNames = customerIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Customers.ToList(
                    c => customerIds.Contains(c.Id), null, ignoreQueryFilters: true)
                .ToDictionary(c => c.Id, c => c.Name);

        var warehouseNames = warehouseIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Warehouses.ToList(
                    w => warehouseIds.Contains(w.Id), null, ignoreQueryFilters: true)
                .ToDictionary(w => (int)w.Id, w => w.Name); // Warehouse.Id = new short ⇒ المفتاح int موحَّد مع الفرع الفارغ

        var cashBoxNames = cashBoxIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.CashBoxes.ToList(
                    b => cashBoxIds.Contains(b.Id), null, ignoreQueryFilters: true)
                .ToDictionary(b => b.Id, b => b.Name);

        var productNames = productIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Products.ToList(
                    p => productIds.Contains(p.Id), null, ignoreQueryFilters: true)
                .ToDictionary(p => p.Id, p => p.Name);

        var unitNamesByProductUnitId = new Dictionary<int, string>();
        var unitBarcodesByProductUnitId = new Dictionary<int, string?>();
        if (productUnitIds.Count > 0)
        {
            var productUnits = _uow.ProductUnits.ToList(
                pu => productUnitIds.Contains(pu.Id),
                q => q.Include(pu => pu.Unit),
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
