using System.Globalization;
using System.Linq.Expressions;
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
/// خدمة مرتجعات المشتريات — تدعم الربط بالفاتورة والمرتجعات المستقلة والعملات.
/// </summary>
public class PurchaseReturnService : IPurchaseReturnService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventoryService;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly IFifoAllocationService _fifoAllocationService;
    private readonly ILogger<PurchaseReturnService> _logger;

    public PurchaseReturnService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IDocumentSequenceService sequenceService,
        ISystemSettingsRepository systemSettingsRepo,
        IFifoAllocationService fifoAllocationService,
        ILogger<PurchaseReturnService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _sequenceService = sequenceService;
        _systemSettingsRepo = systemSettingsRepo;
        _fifoAllocationService = fifoAllocationService;
        _logger = logger;
    }

    public async Task<Result<PurchaseReturnDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        // G5-R5a (RULE-N251): أسماء المورد/المخزن/الصنف/الوحدة تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
        // (المعطَّل كان يسقط من Include فيظهر «غير معروف») — فلا تُحمَّل نويات الأسماء هنا.
        var pr = await _uow.PurchaseReturns.FirstOrDefaultIgnoreFiltersAsync(
            r => r.Id == id, ct, "Lines");

        if (pr == null)
            return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات غير موجود", ErrorCodes.NotFound);

        var names = await BuildNameLookupAsync(new[] { pr! }, ct);
        return Result<PurchaseReturnDto>.Success(MapToDto(pr, names));
    }

    public async Task<Result<PagedResult<PurchaseReturnDto>>> GetAllAsync(
        int? supplierId, int page, int pageSize, bool includeInactive = false,
        string? search = null, DateTime? from = null, DateTime? to = null,
        CancellationToken ct = default)
    {
        // G5 — تكافؤ البحث/التاريخ مع MockPurchaseReturnDesktopService (RULE-N167): الرقم أو اسم المورد أو الملاحظات · نطاق ReturnDate
        var searchTerm = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var searchLower = searchTerm?.ToLower() ?? string.Empty;
        DateOnly? fromDate = from.HasValue ? DateOnly.FromDateTime(from.Value) : null;
        DateOnly? toDate = to.HasValue ? DateOnly.FromDateTime(to.Value) : null;

        // G7-F2 (Minor #4): مطابقة اسم المورد عبر IgnoreQueryFilters — المورد المعطَّل يُطابق بالبحث أيضاً
        // (BuildNameLookupAsync يعرض اسمه بـIgnoreQueryFilters؛ فلتر IsActive في النواة كان يُسقطه من المطابقة)
        int[] matchingSupplierIds = Array.Empty<int>();
        if (searchTerm != null)
        {
            var matchingSuppliers = await _uow.Suppliers.ToListAsync(
                s => s.Name.ToLower().Contains(searchLower), null, ct, ignoreQueryFilters: true);
            matchingSupplierIds = matchingSuppliers.Select(s => s.Id).ToArray();
        }

        Expression<Func<PurchaseReturn, bool>> predicate = r =>
            (includeInactive || r.Status != InvoiceStatus.Cancelled) &&
            (!supplierId.HasValue || r.SupplierId == supplierId.Value) &&
            (!fromDate.HasValue || r.ReturnDate >= fromDate.Value) &&
            (!toDate.HasValue || r.ReturnDate <= toDate.Value) &&
            (searchTerm == null ||
             r.ReturnNo.ToString().Contains(searchTerm) ||
             matchingSupplierIds.Contains(r.SupplierId) ||
             (r.Notes != null && r.Notes.ToLower().Contains(searchLower)));

        var totalItems = includeInactive
            ? await _uow.PurchaseReturns.CountIgnoreFiltersAsync(predicate, ct)
            : await _uow.PurchaseReturns.CountAsync(predicate, ct);
        // G5-R5a (RULE-N251): نويات الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (صف الصفحة فقط) — لا Include لها
        var items = await _uow.PurchaseReturns.ToListAsync(
            predicate,
            q => q.OrderByDescending(r => r.ReturnDate).Skip((page - 1) * pageSize).Take(pageSize),
            ct,
            includeInactive,
            "Lines");

        var names = await BuildNameLookupAsync(items, ct);
        var dtos = items.Select(r => MapToDto(r, names)).ToList();

        return Result<PagedResult<PurchaseReturnDto>>.Success(PagedResult<PurchaseReturnDto>.Create(dtos, totalItems, page, pageSize));
    }

    public async Task<Result<PurchaseReturnDto>> CreateAsync(CreatePurchaseReturnRequest request, int userId, CancellationToken ct)
    {
        if (request.Items == null || request.Items.Count == 0)
            return Result<PurchaseReturnDto>.Failure("يجب إضافة أصناف للمرتجع");

        // ─── D-06 + Major #4: تجميع/تحقق الكمية مقابل الفاتورة الأصلية، واشتقاق الصنف/الوحدة من السطر الأصلي ───
        PurchaseInvoice? invoice = null;
        Dictionary<int, decimal> alreadyReturned = new();
        var requestedPerLine = new Dictionary<int, decimal>();

        if (request.PurchaseInvoiceId.HasValue)
        {
            // G7-F2 (Major #2): القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل الفاتورة الملغاة «غير موجودة»
            invoice = await _uow.PurchaseInvoices.FirstOrDefaultIgnoreFiltersAsync(
                i => i.Id == request.PurchaseInvoiceId.Value, ct, "Items");

            if (invoice == null)
                return Result<PurchaseReturnDto>.Failure("الفاتورة الأصلية غير موجودة");
            if (invoice.Status == InvoiceStatus.Cancelled)
                return Result<PurchaseReturnDto>.Failure("الفاتورة الأصلية ملغاة — لا يمكن إنشاء مرتجع عليها");

            // S-2 (Major #3): لا يُنشأ مرتجع على فاتورة شراء أصلية غير مرحّلة
            if (invoice.Status != InvoiceStatus.Posted)
                return Result<PurchaseReturnDto>.Failure(
                    "لا يمكن إنشاء مرتجع على فاتورة شراء غير مرحّلة — يجب أن تكون الفاتورة الأصلية مرحّلة");

            // G7-F2 (Major #5): المورد يُشتق من الفاتورة الأصلية — ورفض طلباً بمورد مختلف (أثر رصيد المورد)
            if (request.SupplierId > 0 && request.SupplierId != invoice.SupplierId)
                return Result<PurchaseReturnDto>.Failure("المورد المرسل لا يطابق مورد الفاتورة الأصلية");

            alreadyReturned = await GetReturnedQuantitiesPerLineAsync(invoice.Id, null, ct);
        }

        var itemsCount = request.Items.Count;
        var resolvedProductIds = new int[itemsCount];
        var resolvedUnitIds = new int[itemsCount];
        var resolvedAmounts = new decimal[itemsCount];

        for (int i = 0; i < itemsCount; i++)
        {
            var item = request.Items[i];
            if (item.Quantity <= 0)
                return Result<PurchaseReturnDto>.Failure("الكمية يجب أن تكون أكبر من الصفر");

            PurchaseInvoiceLine? originalLine = null;
            if (invoice != null)
            {
                if (item.PurchaseInvoiceLineId <= 0)
                    return Result<PurchaseReturnDto>.Failure("بند فاتورة الشراء الأصلي مطلوب");

                originalLine = invoice.Items.FirstOrDefault(it => it.Id == item.PurchaseInvoiceLineId);
                if (originalLine == null)
                    return Result<PurchaseReturnDto>.Failure("المنتج غير موجود في الفاتورة الأصلية");

                var newTotal = requestedPerLine.GetValueOrDefault(item.PurchaseInvoiceLineId) + item.Quantity;
                if (alreadyReturned.GetValueOrDefault(item.PurchaseInvoiceLineId) + newTotal > originalLine.Quantity + 0.0001m)
                    return Result<PurchaseReturnDto>.Failure(
                        $"الكمية المرتجعة للمنتج أكبر من الكمية المشتراة ({originalLine.Quantity})");
                requestedPerLine[item.PurchaseInvoiceLineId] = newTotal;
            }

            // Major #4: مع فاتورة أصلية تُشتق ProductId/ProductUnitId من السطر الأصلي ويُرفض اختلاف الطلب؛
            // والمسار المستقل يتحقق من وجود الوحدة وتطابق صنفها.
            var identity = await ResolveLineIdentityAsync(
                originalLine != null ? (int?)item.PurchaseInvoiceLineId : null,
                originalLine,
                item.ProductId,
                item.ProductUnitId,
                rejectMismatch: true,
                ct: ct);
            if (!identity.Success)
                return Result<PurchaseReturnDto>.Failure(identity.Error!);

            resolvedProductIds[i] = identity.ProductId;
            resolvedUnitIds[i] = identity.ProductUnitId;
            // F-10-4 (D-06): عند وجود فاتورة أصلية يُحسب المبلغ من سطرها ويُتجاهل مبلغ العميل
            resolvedAmounts[i] = originalLine != null
                ? FinancialRounding.Money((originalLine.LineTotal / originalLine.Quantity) * item.Quantity)
                : item.Amount;
        }

        // ─── Transaction ─────────────────────────────────────────────────────
        return await _uow.ExecuteTransactionAsync<Result<PurchaseReturnDto>>(async () =>
        {
            try
            {
                var returnNoResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.PurchaseReturn, request.ReturnNo, ct);
                if (!returnNoResult.IsSuccess)
                    return Result<PurchaseReturnDto>.Failure(returnNoResult.Error!);

                var returnNo = returnNoResult.Value;
                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم مرتجع ملغى سابقاً
                var duplicateReturnNo = await _uow.PurchaseReturns.AnyIgnoreFiltersAsync(r => r.ReturnNo == returnNo, ct);
                if (duplicateReturnNo)
                    return Result<PurchaseReturnDto>.Failure("رقم المرتجع مستخدم بالفعل");

                // F-10-7: احترام نوع الخصم ونسبته القادمين من الطلب
                var discountType = request.DiscountType.HasValue
                    ? (DiscountType)request.DiscountType.Value
                    : DiscountType.Amount;

                var purchaseReturn = PurchaseReturn.Create(
                    returnNo: returnNo,
                    supplierId: invoice?.SupplierId ?? request.SupplierId,
                    warehouseId: (short)request.WarehouseId,
                    returnDate: request.ReturnDate.HasValue
                        ? DateOnly.FromDateTime(request.ReturnDate.Value)
                        : DateOnly.FromDateTime(DateTime.Today),
                    purchaseInvoiceId: request.PurchaseInvoiceId,
                    discountType: discountType,
                    discountRate: request.DiscountRate,
                    notes: request.Notes);

                for (int i = 0; i < itemsCount; i++)
                {
                    var item = request.Items[i];
                    var line = PurchaseReturnLine.Create(
                        resolvedProductIds[i],
                        resolvedUnitIds[i],
                        item.Quantity,
                        resolvedAmounts[i],
                        item.PurchaseInvoiceLineId > 0 ? item.PurchaseInvoiceLineId : null);
                    purchaseReturn.AddLine(line);
                }

                await _uow.PurchaseReturns.AddAsync(purchaseReturn, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("تم إنشاء مرتجع مشتريات كمسودة: {ReturnNo} (المعرف {Id})",
                    purchaseReturn.ReturnNo, purchaseReturn.Id);

                return await GetByIdAsync(purchaseReturn.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء إنشاء مرتجع المشتريات: {Message}", ex.Message);
                return Result<PurchaseReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إنشاء مرتجع المشتريات");
                return Result<PurchaseReturnDto>.Failure("حدث خطأ أثناء حفظ مرتجع المشتريات");
            }
        }, ct);
    }

    public async Task<Result<PurchaseReturnDto>> PostAsync(int id, int userId, CancellationToken ct)
    {
        // G7-F2 (Major #2): القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل المرتجع الملغى «غير موجود»
        // G7-F2 (Minor #3): تقليص التضمينات لما يُستهلك فعلاً — لا Lines.ProductUnit ولا Supplier
        var pr = await _uow.PurchaseReturns.FirstOrDefaultIgnoreFiltersAsync(
            r => r.Id == id, ct, "Lines.PurchaseInvoiceLine.Product", "PurchaseInvoice");

        if (pr == null)
            return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات غير موجود");
        if (pr.Status == InvoiceStatus.Cancelled)
            return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات ملغى بالفعل — لا يمكن ترحيله");
        if (pr.Status != InvoiceStatus.Draft)
            return Result<PurchaseReturnDto>.Failure("يمكن فقط ترحيل المرتجعات المسودة");
        if (!pr.Lines.Any())
            return Result<PurchaseReturnDto>.Failure("لا يمكن ترحيل مرتجع بدون أصناف");
        if (pr.Lines.Any(l => l.Id <= 0))
            return Result<PurchaseReturnDto>.Failure("لا يمكن ترحيل مرتجع يحتوي سطوراً غير محفوظة — أعد حفظ المستند");

        // ─── D-06: تحقق المجموع التراكمي عند وجود فاتورة أصلية ────────────────
        if (pr.PurchaseInvoiceId.HasValue)
        {
            // G7-F2 (Major #2): القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل الفاتورة الملغاة «غير موجودة»
            var originalInvoice = await _uow.PurchaseInvoices.FirstOrDefaultIgnoreFiltersAsync(
                i => i.Id == pr.PurchaseInvoiceId.Value, ct, "Items");
            if (originalInvoice == null)
                return Result<PurchaseReturnDto>.Failure("الفاتورة الأصلية غير موجودة");
            if (originalInvoice.Status == InvoiceStatus.Cancelled)
                return Result<PurchaseReturnDto>.Failure("الفاتورة الأصلية ملغاة — لا يمكن ترحيل مرتجع عليها");

            // S-2 (Major #3): لا يُرحَّل مرتجع على فاتورة شراء أصلية غير مرحّلة — رفض قبل أي كتابة مخزنية/نقدية
            if (originalInvoice.Status != InvoiceStatus.Posted)
                return Result<PurchaseReturnDto>.Failure(
                    "لا يمكن ترحيل مرتجع على فاتورة شراء أصلية غير مرحّلة — يجب ترحيل الفاتورة الأصلية أولاً");

            var alreadyReturned = await GetReturnedQuantitiesPerLineAsync(originalInvoice.Id, pr.Id, ct);
            // Minor #10: تجميع كميات السطور التي تشير لنفس PurchaseInvoiceLineId داخل نفس المستند
            var requestedPerLine = new Dictionary<int, decimal>();
            foreach (var line in pr.Lines)
            {
                if (!line.PurchaseInvoiceLineId.HasValue || line.PurchaseInvoiceLineId.Value <= 0)
                    return Result<PurchaseReturnDto>.Failure("بند فاتورة الشراء الأصلي مطلوب");

                var originalLine = originalInvoice.Items.FirstOrDefault(it => it.Id == line.PurchaseInvoiceLineId.Value);
                if (originalLine == null)
                    return Result<PurchaseReturnDto>.Failure("المنتج غير موجود في الفاتورة الأصلية");

                var newTotal = requestedPerLine.GetValueOrDefault(line.PurchaseInvoiceLineId.Value) + line.Quantity;
                if (alreadyReturned.GetValueOrDefault(line.PurchaseInvoiceLineId.Value) + newTotal > originalLine.Quantity + 0.0001m)
                    return Result<PurchaseReturnDto>.Failure(
                        $"الكمية المرتجعة للمنتج أكبر من الكمية المشتراة ({originalLine.Quantity})");
                requestedPerLine[line.PurchaseInvoiceLineId.Value] = newTotal;
            }
        }

        // ─── D-03/RULE-N207 + Major #4: اشتقاق الصنف/الوحدة (من السطر الأصلي عند الربط) + Factor ───
        var linesList = pr.Lines.ToList();
        var lineProductIds = new int[linesList.Count];
        var lineUnitIds = new int[linesList.Count];
        var lineBaseQuantities = new decimal[linesList.Count];
        var lineBaseCosts = new decimal[linesList.Count];
        var lineExpiries = new DateOnly?[linesList.Count];
        for (int i = 0; i < linesList.Count; i++)
        {
            var line = linesList[i];
            var linkedLineId = pr.PurchaseInvoiceId.HasValue && line.PurchaseInvoiceLineId is > 0
                ? line.PurchaseInvoiceLineId
                : null;
            var originalLine = linkedLineId != null ? line.PurchaseInvoiceLine : null;

            var identity = await ResolveLineIdentityAsync(
                linkedLineId,
                originalLine,
                line.ProductId,
                line.ProductUnitId,
                rejectMismatch: false,
                ct: ct);
            if (!identity.Success)
                return Result<PurchaseReturnDto>.Failure(identity.Error!);

            var unit = identity.Unit!;
            if (unit.Factor <= 0)
                return Result<PurchaseReturnDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            lineProductIds[i] = identity.ProductId;
            lineUnitIds[i] = identity.ProductUnitId;
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);
            var enteredUnitCost = line.Quantity > 0 ? line.Amount / line.Quantity : 0m;
            lineBaseCosts[i] = unit.ToBaseUnitCost(enteredUnitCost);

            // G5-05 (RULE-N217) + G5-28b + G5-29: تاريخ الانتهاء الفعلي لسطر الحركة من سطر الأصل —
            // الحارس موحَّد مع CancelAsync عبر البيت الواحد ResolveLineExpiryAsync: صنف «ينتهي؟ = نعم»
            // بلا تاريخ انتهاء في سطر الفاتورة الأصلية يُرفض ترحيله قبل أي كتابة (RULE-N217)
            var expiry = await ResolveLineExpiryAsync(originalLine?.Product, originalLine, identity.ProductId, ct);
            if (!expiry.Success)
                return Result<PurchaseReturnDto>.Failure(expiry.Error!);
            lineExpiries[i] = expiry.Expiry;
        }

        var allowNegativeStock = await _systemSettingsRepo.GetBoolAsync("AllowNegativeStock", false, ct);

        // G7-F2 (Minor #6): تجميع كميات نفس الصنف قبل ValidateStockAsync (نداء واحد لكل ProductId)
        var stockCheckTotals = new Dictionary<int, decimal>();
        for (int i = 0; i < linesList.Count; i++)
        {
            if (lineProductIds[i] <= 0 || lineBaseQuantities[i] <= 0) continue;
            stockCheckTotals[lineProductIds[i]] =
                stockCheckTotals.GetValueOrDefault(lineProductIds[i]) + lineBaseQuantities[i];
        }
        foreach (var (productId, quantity) in stockCheckTotals)
        {
            var stockValidation = await _inventoryService.ValidateStockAsync(
                productId, pr.WarehouseId, quantity, allowNegativeStock, ct);
            if (!stockValidation.IsSuccess)
                return Result<PurchaseReturnDto>.Failure(stockValidation.Error!);
        }

        return await _uow.ExecuteTransactionAsync<Result<PurchaseReturnDto>>(async () =>
        {
            try
            {
                // ---- F-10-4: نسبة من المصدر مع تقريب لمنزلتين (داخل المعاملة — فشلها يتراجع معها — RULE-N213) ----
                if (pr.PurchaseInvoiceId.HasValue && pr.PurchaseInvoice != null)
                {
                    var invoice = pr.PurchaseInvoice;
                    var ratio = invoice.SubTotal > 0 ? pr.TotalAmount / invoice.SubTotal : 0m;
                    pr.SetProportionalAmounts(
                        FinancialRounding.Money(invoice.DiscountAmount * ratio),
                        FinancialRounding.Money(invoice.OtherCharges * ratio));
                }

                pr.Post();
                await _uow.SaveChangesAsync(ct);

                // Update Stock — decrease from warehouse (بالوحدة الأساسية)
                for (int i = 0; i < linesList.Count; i++)
                {
                    var productId = lineProductIds[i];
                    if (productId <= 0 || lineBaseQuantities[i] <= 0) continue;

                    var stockResult = await _inventoryService.DecreaseStockAsync(
                        productId,
                        pr.WarehouseId,
                        lineBaseQuantities[i],
                        unitCost: lineBaseCosts[i],
                        userId: userId,
                        ct: ct);

                    if (!stockResult.IsSuccess)
                    {
                        _logger.LogWarning("Stock decrease failed for purchase return post {Id}, Product {ProductId}: {Error}",
                            pr.Id, productId, stockResult.Error);
                        return Result<PurchaseReturnDto>.Failure(stockResult.Error!);
                    }
                }

                await _uow.SaveChangesAsync(ct);

                // ─── FIFO Batch Deduction (بالوحدة الأساسية) ─────────────────────
                // TASK-077: تخصيصات الدفعات (BatchId, Quantity) تُسجَّل صفوفاً في جدول الربط — بلا عمود نصي
                var lineAllocations = new List<InventoryBatchAllocation>?[linesList.Count];
                for (int i = 0; i < linesList.Count; i++)
                {
                    var productId = lineProductIds[i];
                    if (productId <= 0 || lineBaseQuantities[i] <= 0) continue;

                    var fifoResult = await _fifoAllocationService.DeductFromBatchesAsync(
                        productId,
                        pr.WarehouseId,
                        lineBaseQuantities[i],
                        SalesInvoiceLineId: null,   // purchase return — not linked to a sales line
                        createdByUserId: userId,
                        ct: ct);

                    if (!fifoResult.IsSuccess)
                    {
                        _logger.LogWarning("FIFO batch deduction failed for purchase return {Id}, Product {ProductId}: {Error}",
                            pr.Id, productId, fifoResult.Error);
                        return Result<PurchaseReturnDto>.Failure(fifoResult.Error!);
                    }

                    var allocations = fifoResult.Value ?? new List<InventoryBatchAllocation>();
                    if (allocations.Count > 0)
                        lineAllocations[i] = allocations;
                }

                // ─── InventoryTransaction Audit Trail ────────────────────────────
                var prTxSeq = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryTransaction, null, ct);
                if (!prTxSeq.IsSuccess)
                {
                    _logger.LogWarning("Failed to reserve inventory transaction number for purchase return post {Id}: {Error}",
                        pr.Id, prTxSeq.Error);
                    return Result<PurchaseReturnDto>.Failure(
                        "تعذر حجز رقم حركة المخزون — أعد المحاولة", prTxSeq.ErrorCode);
                }
                else
                {
                    var prInvTx = InventoryTransaction.Create(
                        prTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                        InventoryTransactionType.PurchaseReturn,
                        pr.WarehouseId,
                        InventoryReferenceType.PurchaseReturn,
                        pr.Id,
                        $"مرتجع شراء - رقم {pr.ReturnNo}");
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var line = linesList[i];
                        if (lineProductIds[i] <= 0) continue;
                        // RULE-N207: السطر يحفظ كمية المستخدم وتكلفته + ProductUnitId المشتق
                        // G5-28b (RULE-N217): تاريخ الانتهاء الفعلي لسطر الأصل (مع احترام TrackExpiry)
                        var invLine = InventoryTransactionLine.Create(
                            prInvTx.Id,
                            lineUnitIds[i],
                            line.Quantity,
                            FinancialRounding.Money(line.Amount / line.Quantity),
                            lineExpiries[i], pr.WarehouseId);

                        // TASK-077: تخصيصات الدفعات تُسجَّل صفوفاً في جدول الربط
                        var allocations = lineAllocations[i];
                        if (allocations != null)
                        {
                            foreach (var allocation in allocations)
                                invLine.AddBatchAllocation(allocation.BatchId, allocation.Quantity);
                        }

                        prInvTx.AddLine(invLine);
                    }
                    await _uow.InventoryTransactions.AddAsync(prInvTx, ct);
                }

                // Major #1: حفظ الدفعات والحركة ورفع تسلسل InventoryTransaction داخل المعاملة نفسها
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("تم ترحيل مرتجع المشتريات: {ReturnNo} (المعرف {Id})",
                    pr.ReturnNo, pr.Id);
                return await GetByIdAsync(pr.Id, ct);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء ترحيل مرتجع المشتريات {Id}: {Message}", id, ex.Message);
                return Result<PurchaseReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء ترحيل مرتجع المشتريات {Id}", id);
                return Result<PurchaseReturnDto>.Failure("حدث خطأ أثناء ترحيل مرتجع المشتريات");
            }
        }, ct);
    }

    public async Task<Result<PurchaseReturnDto>> CancelAsync(int id, int userId, CancellationToken ct)
    {
        // G7-F2 (Minor #3): تقليص التضمينات لما يُستهلك فعلاً — لا Lines.ProductUnit ولا Supplier
        var pr = await _uow.PurchaseReturns.FirstOrDefaultIgnoreFiltersAsync(
            r => r.Id == id, ct, "Lines.PurchaseInvoiceLine.Product");

        if (pr == null)
            return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات غير موجود");
        if (pr.Status == InvoiceStatus.Cancelled)
            return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات ملغي بالفعل", ErrorCodes.InvalidOperation);

        var isPosted = pr.Status == InvoiceStatus.Posted;

        // ─── D-03/D-06 + F-07-5 + Major #4: وحدة أساسية + هوية مشتقة من السطر الأصلي + تاريخ الانتهاء ───
        var linesList = pr.Lines.ToList();
        var lineProductIds = new int[linesList.Count];
        var lineUnitIds = new int[linesList.Count];
        var lineBaseQuantities = new decimal[linesList.Count];
        var lineBaseCosts = new decimal[linesList.Count];
        var lineExpiries = new DateOnly?[linesList.Count];

        for (int i = 0; i < linesList.Count; i++)
        {
            var line = linesList[i];
            var linkedLineId = pr.PurchaseInvoiceId.HasValue && line.PurchaseInvoiceLineId is > 0
                ? line.PurchaseInvoiceLineId
                : null;
            var originalLine = linkedLineId != null ? line.PurchaseInvoiceLine : null;

            var identity = await ResolveLineIdentityAsync(
                linkedLineId,
                originalLine,
                line.ProductId,
                line.ProductUnitId,
                rejectMismatch: false,
                ct: ct);
            if (!identity.Success)
                return Result<PurchaseReturnDto>.Failure(identity.Error!);

            var productId = identity.ProductId;
            var unit = identity.Unit!;
            if (unit.Factor <= 0)
                return Result<PurchaseReturnDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            lineProductIds[i] = productId;
            lineUnitIds[i] = identity.ProductUnitId;
            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);
            var enteredUnitCost = line.Quantity > 0 ? line.Amount / line.Quantity : 0m;
            lineBaseCosts[i] = unit.ToBaseUnitCost(enteredUnitCost);

            // G7-F2 (Major #1): حارس الانتهاء يخصّ المرتجع المُرحَّل فقط — إلغاء المسودة لا يستهلك/يعيد دفعة
            // (وإلا فمسودة مرتجع شراء لصنف ينتهي بلا تاريخ أصل تتعذّر إلغاؤها — كما SalesReturnService.CancelAsync)
            if (isPosted)
            {
                // F-07-5 + G5-05 (RULE-N217) + G5-29: تاريخ الدفعة يعود إلى تاريخ سطر فاتورة الشراء الأصل —
                // إلزامي لصنف «ينتهي؟ = نعم»، ويُصفَّر (null) لصنف «ينتهي؟ = لا» (البيت الواحد EffectiveExpiryDate).
                // الحارس نفسه في PostAsync عبر ResolveLineExpiryAsync — رسالة واحدة ومنطق واحد في الاتجاهين
                var expiry = await ResolveLineExpiryAsync(originalLine?.Product, originalLine, productId, ct);
                if (!expiry.Success)
                    return Result<PurchaseReturnDto>.Failure(expiry.Error!);
                lineExpiries[i] = expiry.Expiry;
            }
        }

        return await _uow.ExecuteTransactionAsync<Result<PurchaseReturnDto>>(async () =>
        {
            try
            {
                if (pr.Status == InvoiceStatus.Posted)
                {
                    // Reverse Stock — increase back (بالوحدة الأساسية) + فحص النتيجة (F-07-5)
                    // R-4: تجميع كميات نفس الصنف قبل IncreaseStockAsync (نداء واحد لكل productId)
                    // G5-27 (RULE-N172): حساب المتوسط المرجّح في البيت الواحد WeightedAverageCostAccumulator
                    var stockIncreaseTotals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        WeightedAverageCostAccumulator.Accumulate(
                            stockIncreaseTotals, lineProductIds[i], lineBaseQuantities[i], lineBaseCosts[i]);
                    }
                    foreach (var (productId, total) in stockIncreaseTotals)
                    {
                        var weightedUnitCost = WeightedAverageCostAccumulator.WeightedUnitCost(total.Quantity, total.CostSum);
                        var increaseResult = await _inventoryService.IncreaseStockAsync(
                            productId,
                            pr.WarehouseId,
                            total.Quantity,
                            unitCost: weightedUnitCost,
                            userId: userId,
                            ct: ct);

                        if (!increaseResult.IsSuccess)
                        {
                            _logger.LogWarning("Stock increase failed for purchase return cancel {Id}, Product {ProductId}: {Error}",
                                pr.Id, productId, increaseResult.Error);
                            return Result<PurchaseReturnDto>.Failure(
                                increaseResult.Error ?? "تعذر تحديث رصيد المخزون");
                        }
                    }

                    // ─── FIFO Batch Restoration (بالوحدة الأساسية + تاريخ الأصل + التكلفة) ───
                    // TASK-077: بلا رقم دفعة نصي
                    // G5-28: نستهلك الدفعات المُعادة لربطها بسطر الحركة العكسي + ربطها بالفاتورة الأصلية إن وُجدت
                    var restoredBatchesByLine = new List<InventoryBatch>?[linesList.Count];
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var productId = lineProductIds[i];
                        if (productId <= 0 || lineBaseQuantities[i] <= 0) continue;

                        var line = linesList[i];
                        var linkedLineId = pr.PurchaseInvoiceId.HasValue && line.PurchaseInvoiceLineId is > 0
                            ? line.PurchaseInvoiceLineId
                            : null;
                        var batchResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                            productId: productId,
                            warehouseId: pr.WarehouseId,
                            quantity: lineBaseQuantities[i],
                            unitCost: lineBaseCosts[i],
                            expiryDate: lineExpiries[i],
                            purchaseInvoiceId: linkedLineId != null ? pr.PurchaseInvoiceId : null,
                            isOpeningBatch: false,
                            purchaseInvoiceLineId: linkedLineId,
                            ct: ct);

                        if (!batchResult.IsSuccess)
                        {
                            _logger.LogWarning("Batch restoration failed for purchase return cancel {Id}, Product {ProductId}: {Error}",
                                pr.Id, productId, batchResult.Error);
                            return Result<PurchaseReturnDto>.Failure(batchResult.Error!);
                        }

                        restoredBatchesByLine[i] = batchResult.Value ?? new List<InventoryBatch>();
                    }

                    // G5-28: حفظ الدفعات المستعادة أولاً لتثبيت معرّفاتها (InventoryBatches.Id) قبل ربطها بسطر الحركة
                    await _uow.SaveChangesAsync(ct);

                    // ─── InventoryTransaction Reversal Audit Trail ────────────────
                    var prCancelTxSeq = await _sequenceService.ReserveAsync(
                        DocumentSequenceKeys.InventoryTransaction, null, ct);
                    if (!prCancelTxSeq.IsSuccess)
                    {
                        _logger.LogWarning("Failed to reserve inventory transaction number for purchase return cancel {Id}: {Error}",
                            pr.Id, prCancelTxSeq.Error);
                        return Result<PurchaseReturnDto>.Failure(
                            "تعذر حجز رقم حركة المخزون — أعد المحاولة", prCancelTxSeq.ErrorCode);
                    }
                    else
                    {
                        var prCancelInvTx = InventoryTransaction.Create(
                            prCancelTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                            InventoryTransactionType.Purchase,   // reversing the return
                            pr.WarehouseId,
                            InventoryReferenceType.PurchaseReturn,
                            pr.Id,
                            $"إلغاء مرتجع شراء - رقم {pr.ReturnNo}");
                        for (int i = 0; i < linesList.Count; i++)
                        {
                            var line = linesList[i];
                            if (lineProductIds[i] <= 0) continue;

                            // G5-28b (RULE-N217): تاريخ الانتهاء الفعلي لسطر الأصل (مع احترام TrackExpiry)
                            var invLine = InventoryTransactionLine.Create(
                                prCancelInvTx.Id,
                                lineUnitIds[i],
                                line.Quantity,
                                FinancialRounding.Money(line.Amount / line.Quantity),
                                lineExpiries[i], pr.WarehouseId);

                            // G5-28a (RULE-N210/N217): ربط سطر الحركة العكسي بالدفعات المستعادة
                            var restoredBatches = restoredBatchesByLine[i];
                            if (restoredBatches != null)
                            {
                                foreach (var batch in restoredBatches)
                                    invLine.AddBatchAllocation(batch.Id, batch.QuantityReceived);
                            }

                            prCancelInvTx.AddLine(invLine);
                        }
                        await _uow.InventoryTransactions.AddAsync(prCancelInvTx, ct);
                    }
                }

                pr.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("تم إلغاء مرتجع المشتريات: {ReturnNo} (المعرف {Id})", pr.ReturnNo, pr.Id);

                // G5-01 (RULE-N213): الفلتر العام (Status != Cancelled) يحجب المرتجع الملغى بعد الحفظ،
                // فكانت GetByIdAsync تُعيد null فيتراجع الإلغاء بالكامل. نقرأ بـIgnoreQueryFilters ونعيد DTO للمرتجع الملغى.
                // G5-R5a (RULE-N251): "Lines" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
                var cancelled = await _uow.PurchaseReturns.FirstOrDefaultIgnoreFiltersAsync(
                    r => r.Id == pr.Id, ct, "Lines");
                if (cancelled == null)
                    return Result<PurchaseReturnDto>.Failure("مرتجع المشتريات غير موجود", ErrorCodes.NotFound);

                var names = await BuildNameLookupAsync(new[] { cancelled! }, ct);
                return Result<PurchaseReturnDto>.Success(MapToDto(cancelled, names));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "خطأ في المجال أثناء إلغاء مرتجع المشتريات {Id}: {Message}", id, ex.Message);
                return Result<PurchaseReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "حدث خطأ أثناء إلغاء مرتجع المشتريات {Id}", id);
                return Result<PurchaseReturnDto>.Failure("حدث خطأ أثناء إلغاء مرتجع المشتريات");
            }
        }, ct);
    }

    /// <summary>
    /// G5-29 (RULE-N217): البيت الواحد لحكم تاريخ الانتهاء في مرتجع المشتريات — يستهلكه PostAsync وCancelAsync
    /// معاً حتى لا يفترق الحارسان (سطر المرتجع لا يحمل تاريخ انتهاء، فالمصدر الوحيد سطر الفاتورة الأصلية).
    /// صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء في السطر الأصل (أو مرتجع مستقل بلا فاتورة أصل) ⇒ رفض عربي قبل أي كتابة،
    /// لأن إلغاء المرتجع المرحَّل يستعيد دفعة مخزون وتاريخ الانتهاء إلزامي لها (RULE-N217).
    /// صنف «ينتهي؟ = لا» ⇒ null (البيت الواحد EffectiveExpiryDate).
    /// </summary>
    private async Task<(bool Success, DateOnly? Expiry, string? Error)> ResolveLineExpiryAsync(
        Product? product,
        PurchaseInvoiceLine? originalLine,
        int productId,
        CancellationToken ct)
    {
        // m-1: القراءة بـIgnoreFilters حتى لا يُسقط فلتر IsActive صنفاً معطّلاً فيُقرأ TrackExpiry = false صامتاً
        var resolvedProduct = product
            ?? await _uow.Products.FirstOrDefaultIgnoreFiltersAsync(p => p.Id == productId, ct);
        var trackExpiry = resolvedProduct?.TrackExpiry == true;
        var originalExpiry = originalLine?.ExpiryDate.ToDateOnlyOrNull();
        if (trackExpiry && originalExpiry == null)
        {
            var productName = resolvedProduct?.Name ?? productId.ToString(CultureInfo.InvariantCulture);
            _logger.LogWarning(
                "Purchase return expiry guard refused — product {ProductId} tracks expiry but line has no expiry date",
                productId);
            return (false, null,
                $"تاريخ انتهاء الصلاحية مطلوب للصنف «{productName}» — الصنف مسجّل أنه ينتهي");
        }

        return (true, EffectiveExpiryDate.Resolve(trackExpiry, originalExpiry), null);
    }

    /// <summary>
    /// Major #4: هوية بند المرتجع — مع فاتورة أصلية تُشتق ProductId/ProductUnitId من السطر الأصلي
    /// ويُرفض اختلاف ما أرسله الطلب (Create)؛ والمسار المستقل يتحقق من وجود الوحدة وتطابق صنفها.
    /// </summary>
    private async Task<(bool Success, int ProductId, int ProductUnitId, ProductUnit? Unit, string? Error)> ResolveLineIdentityAsync(
        int? purchaseInvoiceLineId,
        PurchaseInvoiceLine? originalLine,
        int requestedProductId,
        int requestedProductUnitId,
        bool rejectMismatch,
        CancellationToken ct)
    {
        if (purchaseInvoiceLineId is > 0)
        {
            if (originalLine == null)
                return (false, 0, 0, null, "بند فاتورة الشراء الأصلي غير موجود");

            if (rejectMismatch && requestedProductId != originalLine.ProductId)
                return (false, 0, 0, null, "المنتج المرسل لا يطابق المنتج في بند فاتورة الشراء الأصلية");

            if (rejectMismatch && requestedProductUnitId != originalLine.ProductUnitId)
                return (false, 0, 0, null, "وحدة القياس المرسلة لا تطابق وحدة بند فاتورة الشراء الأصلية");

            var originalUnit = await _uow.ProductUnits.GetByIdAsync(originalLine.ProductUnitId, ct);
            if (originalUnit == null)
                return (false, 0, 0, null, "وحدة الصنف في بند فاتورة الشراء الأصلي غير موجودة");
            if (originalUnit.ProductId != originalLine.ProductId)
                return (false, 0, 0, null, "وحدة القياس لا تنتمي لصنف بند فاتورة الشراء الأصلي");

            return (true, originalLine.ProductId, originalLine.ProductUnitId, originalUnit, null);
        }

        // المسار المستقل (بلا فاتورة أصلية) — تحقق أساسي
        if (requestedProductId <= 0)
            return (false, 0, 0, null, "المنتج مطلوب في بند المرتجع");
        if (requestedProductUnitId <= 0)
            return (false, 0, 0, null, "وحدة القياس مطلوبة في بند المرتجع");

        var unit = await _uow.ProductUnits.GetByIdAsync(requestedProductUnitId, ct);
        if (unit == null)
            return (false, 0, 0, null, "وحدة الصنف في بند المرتجع غير موجودة");
        if (unit.ProductId != requestedProductId)
            return (false, 0, 0, null, "وحدة القياس لا تنتمي إلى الصنف المحدد");

        return (true, requestedProductId, requestedProductUnitId, unit, null);
    }

    /// <summary>
    /// F-10-2/D-06: مجموع كميات المرتجعات (غير الملغاة) لكل سطر فاتورة شراء أصلية.
    /// </summary>
    private async Task<Dictionary<int, decimal>> GetReturnedQuantitiesPerLineAsync(
        int purchaseInvoiceId, int? excludeReturnId, CancellationToken ct)
    {
        var returns = await _uow.PurchaseReturns.ToListAsync(
            r => r.PurchaseInvoiceId == purchaseInvoiceId
                 && r.Status != InvoiceStatus.Cancelled
                 && (!excludeReturnId.HasValue || r.Id != excludeReturnId.Value),
            null, ct, false, "Lines");

        var totals = new Dictionary<int, decimal>();
        foreach (var purchaseReturn in returns)
        {
            foreach (var line in purchaseReturn.Lines)
            {
                if (!line.PurchaseInvoiceLineId.HasValue) continue;
                var lineId = line.PurchaseInvoiceLineId.Value;
                totals[lineId] = totals.GetValueOrDefault(lineId) + line.Quantity;
            }
        }

        return totals;
    }

    /// <summary>
    /// G5-R5a (RULE-N251): قاموس أسماء العرض المحمَّل بـIgnoreQueryFilters — المورد/المخزن/الصنف/الوحدة
    /// كلها بفلاتر HasQueryFilter(IsActive) فالمعطَّل كان يسقط من Include فيظهر «غير معروف».
    /// </summary>
    private sealed record PurchaseReturnNameLookup(
        Dictionary<int, string> WarehouseNames,
        Dictionary<int, string> SupplierNames,
        Dictionary<int, string> ProductNames,
        Dictionary<int, string> UnitNamesByProductUnitId);

    /// <summary>
    /// G5-R5a (RULE-N251): استعلام واحد لكل نوع اسم — للمعرّفات الموجودة في الصفحة/المرتجع فقط.
    /// وحدة الإدخال من ProductUnit←Unit في استعلام واحد (IgnoreQueryFilters يسري على الـInclude أيضاً).
    /// </summary>
    private async Task<PurchaseReturnNameLookup> BuildNameLookupAsync(
        IReadOnlyCollection<PurchaseReturn> purchaseReturns, CancellationToken ct)
    {
        var warehouseIds = purchaseReturns.Select(r => (int)r.WarehouseId).ToHashSet();
        var supplierIds = purchaseReturns.Select(r => r.SupplierId).ToHashSet();
        var productIds = purchaseReturns.SelectMany(r => r.Lines).Select(l => l.ProductId).ToHashSet();
        var productUnitIds = purchaseReturns.SelectMany(r => r.Lines).Select(l => l.ProductUnitId).ToHashSet();

        var warehouseNames = warehouseIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Warehouses.ToListAsync(
                    w => warehouseIds.Contains(w.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(w => (int)w.Id, w => w.Name); // Warehouse.Id = new short ⇒ المفتاح int موحَّد مع الفرع الفارغ

        var supplierNames = supplierIds.Count == 0
            ? new Dictionary<int, string>()
            : (await _uow.Suppliers.ToListAsync(
                    s => supplierIds.Contains(s.Id), null, ct, ignoreQueryFilters: true))
                .ToDictionary(s => s.Id, s => s.Name);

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

        return new PurchaseReturnNameLookup(warehouseNames, supplierNames, productNames, unitNamesByProductUnitId);
    }

    private static string NameOrUnknown(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name) ? name : "غير معروف";

    private static string? NameOrNull(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name) ? name : null;

    private static PurchaseReturnDto MapToDto(PurchaseReturn r, PurchaseReturnNameLookup names)
    {
        return new PurchaseReturnDto(
            r.Id,
            r.ReturnNo,
            r.WarehouseId,
            NameOrUnknown(names.WarehouseNames, r.WarehouseId),
            r.SupplierId,
            NameOrUnknown(names.SupplierNames, r.SupplierId),
            r.PurchaseInvoiceId,
            r.PurchaseInvoiceId.HasValue, // LinkToInvoice = true when linked to an invoice
            r.ReturnDate,
            r.TotalAmount, // SubTotal — لا عمود مستقل في المرتجع؛ يطابق TotalAmount (تكافؤ الـMock — RULE-N167)
            r.TotalAmount,
            r.ReturnedDiscountAmount,
            r.ReturnedChargeAmount,
            (byte)r.DiscountType,
            r.DiscountRate,
            r.Notes,
            (byte)r.Status,
            r.Lines.Select(it => new PurchaseReturnItemDto(
                it.Id,
                it.ProductId,
                NameOrUnknown(names.ProductNames, it.ProductId),
                it.ProductUnitId,
                NameOrNull(names.UnitNamesByProductUnitId, it.ProductUnitId),
                it.Quantity,
                // C-1: Amount إجمالي السطر (RecalculateTotals) ⇒ UnitCost = Amount ÷ Quantity بتقريب المال
                it.Quantity > 0 ? FinancialRounding.Money(it.Amount / it.Quantity) : 0m,
                it.Amount,
                it.PurchaseInvoiceLineId
            )).ToList()
        );
    }
}
