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

public class SalesReturnService : ISalesReturnService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventoryService;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ICashBoxService _cashBoxService;
    private readonly IProductCostService _productCostService;
    private readonly IFifoAllocationService _fifoAllocationService;
    private readonly ISystemSettingsRepository _systemSettingsRepo;
    private readonly ILogger<SalesReturnService> _logger;

    public SalesReturnService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IDocumentSequenceService sequenceService,
        ICashBoxService cashBoxService,
        IProductCostService productCostService,
        IFifoAllocationService fifoAllocationService,
        ISystemSettingsRepository systemSettingsRepo,
        ILogger<SalesReturnService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _sequenceService = sequenceService;
        _cashBoxService = cashBoxService;
        _productCostService = productCostService;
        _fifoAllocationService = fifoAllocationService;
        _systemSettingsRepo = systemSettingsRepo;
        _logger = logger;
    }

    public Result<SalesReturnDto> GetById(int id)
    {
        // G6-F1 (RULE-N251): أسماء العميل/المخزن/الصنف تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
        // (المعطَّل كان يسقط من Include فيظهر «غير معروف») — فلا تُحمَّل نويات الأسماء هنا.
        var sr = _uow.SalesReturns.FirstOrDefaultIgnoreFilters(
            r => r.Id == id, "Lines.SalesInvoiceLine");

        if (sr == null)
            return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود", ErrorCodes.NotFound);

        var names = BuildNameLookup(new[] { sr });
        return Result<SalesReturnDto>.Success(MapToDto(sr, names));
    }

    public Result<PagedResult<SalesReturnDto>> GetAll(
        int? customerId, int page, int pageSize, bool includeInactive = false,
        string? search = null, DateTime? from = null, DateTime? to = null)
    {
        // G6-F1 — تكافؤ البحث/التاريخ مع MockSalesReturnDesktopService (RULE-N167): الرقم أو اسم العميل أو الملاحظات · نطاق ReturnDate
        var searchTerm = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var searchLower = searchTerm?.ToLower() ?? string.Empty;
        DateTime? fromDate = from?.Date;
        DateTime? toDate = to?.Date;

        // G7-F2 (Minor #4): مطابقة اسم العميل عبر IgnoreQueryFilters — العميل المعطَّل يُطابق بالبحث أيضاً
        // (BuildNameLookupAsync يعرض اسمه بـIgnoreQueryFilters؛ فلتر IsActive في النواة كان يُسقطه من المطابقة)
        int[] matchingCustomerIds = Array.Empty<int>();
        if (searchTerm != null)
        {
            var matchingCustomers = _uow.Customers.ToList(
                c => c.Name.ToLower().Contains(searchLower), null, ignoreQueryFilters: true);
            matchingCustomerIds = matchingCustomers.Select(c => c.Id).ToArray();
        }

        System.Linq.Expressions.Expression<System.Func<SalesReturn, bool>> predicate = r =>
            (!customerId.HasValue || r.CustomerId == customerId.Value) &&
            (includeInactive || r.Status != InvoiceStatus.Cancelled) &&
            (!fromDate.HasValue || r.ReturnDate.Date >= fromDate.Value) &&
            (!toDate.HasValue || r.ReturnDate.Date <= toDate.Value) &&
            (searchTerm == null ||
             r.ReturnNo.ToString().Contains(searchTerm) ||
             matchingCustomerIds.Contains(r.CustomerId) ||
             (r.Notes != null && r.Notes.ToLower().Contains(searchLower)));

        // G6-F1 (RULE-N251): نويات الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync (صف الصفحة فقط) — لا Include لها
        var includes = new[] { "Lines.SalesInvoiceLine" };

        var (items, total) = _uow.SalesReturns.GetPaged(
            predicate, q => q.OrderByDescending(r => r.ReturnDate), page, pageSize, includeInactive, includes);

        var names = BuildNameLookup(items);
        var dtos = items.Select(r => MapToDto(r, names)).ToList();
        return Result<PagedResult<SalesReturnDto>>.Success(PagedResult<SalesReturnDto>.Create(dtos, total, page, pageSize));
    }

    public Result<SalesReturnDto> Create(CreateSalesReturnRequest request, int userId)
    {
        // ── D-06 (F-10-1/2/4): المرجع الأصلي مطلوب، العميل يُشتق من الفاتورة، والمبلغ من سطر الفاتورة ──
        if (request.SalesInvoiceId is null or <= 0)
            return Result<SalesReturnDto>.Failure("فاتورة المبيعات الأصلية مطلوبة");
        if (request.Items == null || request.Items.Count == 0)
            return Result<SalesReturnDto>.Failure("يجب إضافة أصناف للمرتجع");

        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل الفاتورة الملغاة «غير موجودة»
        var invoice = _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(
            i => i.Id == request.SalesInvoiceId.Value, "Items");

        if (invoice == null) return Result<SalesReturnDto>.Failure("الفاتورة الأصلية غير موجودة");
        if (invoice.Status == InvoiceStatus.Cancelled)
            return Result<SalesReturnDto>.Failure("الفاتورة الأصلية ملغاة — لا يمكن إنشاء مرتجع عليها");

        // S-2 (Major #3): لا يُنشأ مرتجع على فاتورة أصلية غير مرحّلة
        if (invoice.Status != InvoiceStatus.Posted)
            return Result<SalesReturnDto>.Failure(
                "لا يمكن إنشاء مرتجع على فاتورة بيع غير مرحّلة — يجب أن تكون الفاتورة الأصلية مرحّلة");

        // G7-F2 (Major #5): الطرف يُشتق من الفاتورة الأصلية — ورفض طلباً بعميل مختلف (أثر رصيد العميل)
        if (request.CustomerId is > 0 && request.CustomerId.Value != invoice.CustomerId)
            return Result<SalesReturnDto>.Failure("العميل المرسل لا يطابق عميل الفاتورة الأصلية");
        var customerId = invoice.CustomerId;

        // مجموع الكميات المرتجعة غير الملغاة لنفس سطر الفاتورة (تراكمي)
        var alreadyReturned = GetReturnedQuantitiesPerLine(invoice.Id, null);
        var requestedPerLine = new Dictionary<int, decimal>();

        foreach (var item in request.Items)
        {
            if (item.SalesInvoiceLineId <= 0)
                return Result<SalesReturnDto>.Failure("بند الفاتورة الأصلية مطلوب");
            if (item.Quantity <= 0)
                return Result<SalesReturnDto>.Failure("الكمية يجب أن تكون أكبر من الصفر");

            var originalLine = invoice.Items.FirstOrDefault(it => it.Id == item.SalesInvoiceLineId);
            if (originalLine == null)
                return Result<SalesReturnDto>.Failure("المنتج غير موجود في الفاتورة الأصلية");

            var newTotal = requestedPerLine.GetValueOrDefault(item.SalesInvoiceLineId) + item.Quantity;
            if (alreadyReturned.GetValueOrDefault(item.SalesInvoiceLineId) + newTotal > originalLine.Quantity + 0.0001m)
                return Result<SalesReturnDto>.Failure(
                    $"الكمية المرتجعة للمنتج أكبر من الكمية المباعة ({originalLine.Quantity})");

            requestedPerLine[item.SalesInvoiceLineId] = newTotal;
        }

        // 2. Transaction
        return _uow.ExecuteTransaction<Result<SalesReturnDto>>(() =>
        {
            try
            {
                var returnNoResult = _sequenceService.Reserve(
                    DocumentSequenceKeys.SalesReturn, request.ReturnNo);
                if (!returnNoResult.IsSuccess) return Result<SalesReturnDto>.Failure(returnNoResult.Error!);

                var returnNo = returnNoResult.Value;
                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم مرتجع ملغى سابقاً
                var duplicateReturnNo = _uow.SalesReturns.AnyIgnoreFilters(r => r.ReturnNo == returnNo);
                if (duplicateReturnNo)
                    return Result<SalesReturnDto>.Failure("رقم المرتجع مستخدم بالفعل");

                var salesReturn = SalesReturn.Create(
                    returnNo: returnNo,
                    salesInvoiceId: invoice.Id,
                    customerId: customerId,
                    warehouseId: request.WarehouseId,
                    returnDate: request.ReturnDate,
                    notes: request.Notes,
                    returnReason: request.ReturnReason
                );

                foreach (var item in request.Items)
                {
                    var originalLine = invoice.Items.First(it => it.Id == item.SalesInvoiceLineId);
                    // F-10-4 (D-06): المبلغ من سطر الفاتورة الأصلي — يُتجاهل مبلغ العميل
                    var amount = FinancialRounding.Money(
                        (originalLine.LineTotal / originalLine.Quantity) * item.Quantity);
                    var line = SalesReturnLine.Create(
                        item.SalesInvoiceLineId,
                        item.Quantity,
                        amount);
                    salesReturn.AddLine(line);
                }

                _uow.SalesReturns.Add(salesReturn);
                _uow.SaveChanges();

                _logger.LogInformation("Sales Return created as Draft: {ReturnNo} (ID: {Id})", salesReturn.ReturnNo, salesReturn.Id);

                return GetById(salesReturn.Id);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception creating sales return: {Message}", ex.Message);
                return Result<SalesReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sales return");
                return Result<SalesReturnDto>.Failure("حدث خطأ أثناء حفظ المرتجع");
            }
        });
    }

    public Result<SalesReturnDto> Post(int id, PostSalesReturnRequest request, int userId)
        => PostCore(id, request, userId);

    public Result<SalesReturnDto> Post(int id, int userId)
        => PostCore(id, null, userId);

    private Result<SalesReturnDto> PostCore(
        int id, PostSalesReturnRequest? request, int userId)
    {
        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل المرتجع الملغى «غير موجود»
        // G7-F2 (Minor #3): تقليص التضمينات لما يُستهلك فعلاً — لا Customer (الأسماء تُقرأ في BuildNameLookupAsync)
        var sr = _uow.SalesReturns.FirstOrDefaultIgnoreFilters(
            r => r.Id == id, "Lines.SalesInvoiceLine.Product", "SalesInvoice");

        if (sr == null) return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود");
        if (sr.Status == InvoiceStatus.Cancelled)
            return Result<SalesReturnDto>.Failure("مرتجع المبيعات ملغى بالفعل — لا يمكن ترحيله");
        if (sr.Status != InvoiceStatus.Draft) return Result<SalesReturnDto>.Failure("يمكن فقط ترحيل المرتجعات المسودة");
        if (sr.SalesInvoiceId <= 0)
            return Result<SalesReturnDto>.Failure("فاتورة المبيعات الأصلية غير موجودة");

        // G6-F1: القراءة بـIgnoreFilters — الفلتر العام (Status != Cancelled) كان يجعل الفاتورة الملغاة «غير موجودة»
        var invoice = sr.SalesInvoice
            ?? _uow.SalesInvoices.FirstOrDefaultIgnoreFilters(i => i.Id == sr.SalesInvoiceId);
        if (invoice == null)
            return Result<SalesReturnDto>.Failure("فاتورة المبيعات الأصلية غير موجودة");
        if (invoice.Status == InvoiceStatus.Cancelled)
            return Result<SalesReturnDto>.Failure("الفاتورة الأصلية ملغاة — لا يمكن ترحيل مرتجع عليها");

        if (!sr.Lines.Any())
            return Result<SalesReturnDto>.Failure("لا يمكن ترحيل مرتجع بدون أصناف");
        if (sr.Lines.Any(l => l.Id <= 0))
            return Result<SalesReturnDto>.Failure("لا يمكن ترحيل مرتجع يحتوي سطوراً غير محفوظة — أعد حفظ المستند");

        // S-2 (Major #3): لا يُرحَّل مرتجع على فاتورة أصلية غير مرحّلة — رفض قبل أي كتابة مخزنية/نقدية
        if (invoice.Status != InvoiceStatus.Posted)
            return Result<SalesReturnDto>.Failure(
                "لا يمكن ترحيل مرتجع على فاتورة بيع أصلية غير مرحّلة — يجب ترحيل الفاتورة الأصلية أولاً");

        var linesList = sr.Lines.ToList();
        var lineBaseQuantities = new decimal[linesList.Count];
        var lineBaseCosts = new decimal[linesList.Count];
        var lineExpiries = new DateOnly?[linesList.Count];

        var alreadyReturned = GetReturnedQuantitiesPerLine(sr.SalesInvoiceId, sr.Id);
        // Minor #10: تجميع كميات السطور التي تشير لنفس SalesInvoiceLineId داخل نفس المستند قبل المقارنة
        var requestedPerLine = new Dictionary<int, decimal>();

        for (int i = 0; i < linesList.Count; i++)
        {
            var line = linesList[i];
            var originalLine = line.SalesInvoiceLine;
            if (line.SalesInvoiceLineId <= 0 || originalLine == null)
                return Result<SalesReturnDto>.Failure("المنتج غير موجود في الفاتورة الأصلية");

            // D-06: تحقق المجموع التراكمي للمرتجعات لنفس سطر الفاتورة
            var newTotal = requestedPerLine.GetValueOrDefault(line.SalesInvoiceLineId) + line.Quantity;
            if (alreadyReturned.GetValueOrDefault(line.SalesInvoiceLineId) + newTotal > originalLine.Quantity + 0.0001m)
                return Result<SalesReturnDto>.Failure(
                    $"الكمية المرتجعة للمنتج أكبر من الكمية المباعة ({originalLine.Quantity})");
            requestedPerLine[line.SalesInvoiceLineId] = newTotal;

            // D-03/D-06: المخزون بالوحدة الأساسية من وحدة سطر الفاتورة الأصلية
            var unit = _uow.ProductUnits.GetById(originalLine.ProductUnitId);
            if (unit == null)
                return Result<SalesReturnDto>.Failure("وحدة الصنف في الفاتورة الأصلية غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesReturnDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);

            // F-10-5 (D-06): تكلفة الأساس من originalLine.UnitCost (تكلفة الوحدة المُدخلة) ÷ Factor
            // أو متوسط ProductCostService إن كانت 0
            if (originalLine.UnitCost > 0)
            {
                lineBaseCosts[i] = unit.ToBaseUnitCost(originalLine.UnitCost);
            }
            else
            {
                var costResult = _productCostService.GetAverageCost(originalLine.ProductId);
                lineBaseCosts[i] = costResult.IsSuccess ? costResult.Value : 0m;
            }

            // M7 (G7) / RULE-N217: تاريخ الانتهاء الفعلي من سطر الفاتورة الأصلية — حارس موحَّد
            // ResolveLineExpiryAsync: صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء يُرفض قبل أي كتابة
            var expiry = ResolveLineExpiry(originalLine.Product, originalLine, originalLine.ProductId);
            if (!expiry.Success)
                return Result<SalesReturnDto>.Failure(expiry.Error!);
            lineExpiries[i] = expiry.Expiry;
        }

        return _uow.ExecuteTransaction<Result<SalesReturnDto>>(() =>
        {
            try
            {
                // ── D-02 (F-10-3): نسبة من المصدر + تقريب، ثم RefundAmount = max(0, TotalAmount − ReturnedDiscount + ReturnedCharge)
                // G6-F1: داخل المعاملة قبل Post() — كما G5 (PurchaseReturnService) — أي رفض يتراجع معها (RULE-N213)
                var ratio = invoice.SubTotal > 0 ? sr.TotalAmount / invoice.SubTotal : 0m;
                sr.SetProportionalAmounts(
                    FinancialRounding.Money(invoice.DiscountAmount * ratio),
                    FinancialRounding.Money(invoice.OtherCharges * ratio));
                var refundAmount = Math.Max(0m, FinancialRounding.Money(
                    sr.TotalAmount - sr.ReturnedDiscountAmount + sr.ReturnedChargeAmount));
                sr.SetRefundAmount(refundAmount);

                if (request?.RefundAmount is decimal requestedRefund && requestedRefund != refundAmount)
                {
                    _logger.LogWarning(
                        "PostSalesReturnRequest.RefundAmount {Requested} ignored for return {ReturnId} — computed refund {Computed} is authoritative (D-02)",
                        requestedRefund, sr.Id, refundAmount);
                }

                sr.Post();
                _uow.SaveChanges();

                // R-4: تجميع كميات نفس الصنف قبل IncreaseStockAsync (نداء واحد لكل productId)
                // G7-F2 (Minor #7 / RULE-N172): المتوسط المرجّح في البيت الواحد WeightedAverageCostAccumulator
                var stockIncreaseTotals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();
                for (int i = 0; i < linesList.Count; i++)
                {
                    var originalLine = linesList[i].SalesInvoiceLine!;
                    WeightedAverageCostAccumulator.Accumulate(
                        stockIncreaseTotals, originalLine.ProductId, lineBaseQuantities[i], lineBaseCosts[i]);
                }
                foreach (var (productId, total) in stockIncreaseTotals)
                {
                    var weightedUnitCost =
                        WeightedAverageCostAccumulator.WeightedUnitCost(total.Quantity, total.CostSum);
                    var increaseResult = _inventoryService.IncreaseStock(
                        productId,
                        sr.WarehouseId,
                        total.Quantity,
                        unitCost: weightedUnitCost,
                        userId: userId);

                    if (!increaseResult.IsSuccess)
                    {
                        _logger.LogWarning("Stock increase failed for sales return post {Id}, Product {ProductId}: {Error}",
                            sr.Id, productId, increaseResult.Error);
                        return Result<SalesReturnDto>.Failure(increaseResult.Error ?? "تعذر تحديث رصيد المخزون");
                    }
                }

                // Return batch per line — TASK-077: بلا رقم دفعة نصي، الدفعة مرتبطة بسطر المرتجع (SalesReturnLineId)
                var returnBatchesByLine = new List<InventoryBatch>?[linesList.Count];
                for (int i = 0; i < linesList.Count; i++)
                {
                    var line = linesList[i];
                    var originalLine = line.SalesInvoiceLine!;
                    var productId = originalLine.ProductId;
                    var baseQuantity = lineBaseQuantities[i];
                    var baseUnitCost = lineBaseCosts[i];
                    if (productId <= 0 || baseQuantity <= 0) continue;

                    var batchResult = _fifoAllocationService.AddPurchaseBatches(
                        productId: productId,
                        warehouseId: sr.WarehouseId,
                        quantity: baseQuantity,
                        unitCost: baseUnitCost,
                        expiryDate: lineExpiries[i],
                        purchaseInvoiceId: null,
                        isOpeningBatch: false,
                        salesReturnLineId: line.Id);

                    if (!batchResult.IsSuccess)
                    {
                        _logger.LogWarning("Return batch creation failed for sales return item {ItemId}: {Error}",
                            line.Id, batchResult.Error);
                        return Result<SalesReturnDto>.Failure(
                            batchResult.Error ?? "تعذر إنشاء دفعة المرتجع");
                    }

                    returnBatchesByLine[i] = batchResult.Value ?? new List<InventoryBatch>();
                }

                // G6-F1 (TASK-077): حفظ الدفعات أولاً لتثبيت معرّفاتها (InventoryBatches.Id) قبل ربطها بسطر الحركة
                // (نفس نمط G5 في PurchaseReturnService — AddBatchAllocation يشترط BatchId > 0)
                _uow.SaveChanges();

                // ─── InventoryTransaction Audit Trail ────────────────────────────
                var srTxSeq = _sequenceService.Reserve(
                    DocumentSequenceKeys.InventoryTransaction, null);
                if (!srTxSeq.IsSuccess)
                {
                    _logger.LogWarning("Failed to reserve inventory transaction number for sales return post {Id}: {Error}",
                        sr.Id, srTxSeq.Error);
                    return Result<SalesReturnDto>.Failure(
                        "تعذر حجز رقم حركة المخزون — أعد المحاولة", srTxSeq.ErrorCode);
                }
                else
                {
                    var srInvTx = InventoryTransaction.Create(
                        srTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                        InventoryTransactionType.SaleReturn,
                        sr.WarehouseId,
                        InventoryReferenceType.SalesReturn,
                        sr.Id,
                        $"مرتجع مبيعات - رقم {sr.ReturnNo}");
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var line = linesList[i];
                        var originalLine = line.SalesInvoiceLine;
                        if (originalLine == null) continue;
                        // RULE-N207: السطر يحفظ كمية المستخدم وتكلفته + ProductUnitId (والدفعة مربوطة بالـFK)
                        var invLine = InventoryTransactionLine.Create(
                            srInvTx.Id,
                            originalLine.ProductUnitId,
                            line.Quantity,
                            FinancialRounding.Money(line.Amount / line.Quantity),
                            lineExpiries[i],
                            sr.WarehouseId);

                        // G6-F1 (TASK-077 / RULE-N210): ربط سطر الحركة بدفعة المرتجع (InventoryTransactionLineBatches)
                        var lineBatches = returnBatchesByLine[i];
                        if (lineBatches != null)
                        {
                            foreach (var batch in lineBatches)
                                invLine.AddBatchAllocation(batch.Id, batch.QuantityReceived);
                        }

                        srInvTx.AddLine(invLine);
                    }
                    _uow.InventoryTransactions.Add(srInvTx);
                }

                _uow.SaveChanges();

                _logger.LogInformation("Sales Return posted: {ReturnNo} (ID: {Id})", sr.ReturnNo, sr.Id);
                return GetById(sr.Id);
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception posting sales return {Id}: {Message}", id, ex.Message);
                return Result<SalesReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting sales return {Id}", id);
                return Result<SalesReturnDto>.Failure("حدث خطأ أثناء ترحيل المرتجع");
            }
        });
    }

    public Result<SalesReturnDto> Cancel(int id, int userId)
    {
        // G6-F1 (RULE-N251): "Lines.SalesInvoiceLine" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
        var sr = _uow.SalesReturns.FirstOrDefaultIgnoreFilters(
            r => r.Id == id, "Lines.SalesInvoiceLine");

        if (sr == null) return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود");
        if (sr.Status == InvoiceStatus.Cancelled)
            return Result<SalesReturnDto>.Failure("مرتجع المبيعات ملغى بالفعل", ErrorCodes.InvalidOperation);

        var isPosted = sr.Status == InvoiceStatus.Posted;
        var linesList = sr.Lines.ToList();
        var lineBaseQuantities = new decimal[linesList.Count];
        var lineExpiries = new DateOnly?[linesList.Count];

        // D-03/D-06: كل الكميات بالوحدة الأساسية من وحدة سطر الفاتورة الأصلية
        for (int i = 0; i < linesList.Count; i++)
        {
            var line = linesList[i];
            var originalLine = line.SalesInvoiceLine;
            if (originalLine == null)
                return Result<SalesReturnDto>.Failure("سطر الفاتورة الأصلية للمرتجع غير موجود");

            var unit = _uow.ProductUnits.GetById(originalLine.ProductUnitId);
            if (unit == null)
                return Result<SalesReturnDto>.Failure("وحدة الصنف في الفاتورة الأصلية غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesReturnDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);

            // G6-F1: حارس الانتهاء (M7 / RULE-N217) يخصّ المرتجع المُرحَّل فقط — إلغاء المسودة لا يستهلك/يعيد دفعة
            if (isPosted)
            {
                // M7 (G7) / RULE-N217: الحارس نفسه في PostCoreAsync — صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء
                // في سطر الفاتورة الأصلية يُرفض إلغاؤه قبل أي كتابة (البيت الواحد EffectiveExpiryDate)
                var expiry = ResolveLineExpiry(originalLine.Product, originalLine, originalLine.ProductId);
                if (!expiry.Success)
                    return Result<SalesReturnDto>.Failure(expiry.Error!);
                lineExpiries[i] = expiry.Expiry;
            }
        }

        // ─── Stock sufficiency check BEFORE the transaction (RULE-N210) ─────────
        // Cancelling a posted return takes the goods out of the warehouse again, so the
        // quantity being deducted must exist (بالوحدة الأساسية).
        if (isPosted)
        {
            // G6-F1: إعداد AllowNegativeStock كما SalesService (RULE-N170 — لا قيمة ثابتة مكان الإعداد)
            var allowNegativeStock = _systemSettingsRepo.GetBool("AllowNegativeStock", false);
            // G7-F2 (Minor #6): تجميع كميات نفس الصنف قبل ValidateStockAsync (نداء واحد لكل ProductId)
            var stockCheckTotals = new Dictionary<int, decimal>();
            for (int i = 0; i < linesList.Count; i++)
            {
                var originalLine = linesList[i].SalesInvoiceLine!;
                if (originalLine.ProductId <= 0 || lineBaseQuantities[i] <= 0) continue;
                stockCheckTotals[originalLine.ProductId] =
                    stockCheckTotals.GetValueOrDefault(originalLine.ProductId) + lineBaseQuantities[i];
            }
            foreach (var (productId, quantity) in stockCheckTotals)
            {
                var validation = _inventoryService.ValidateStock(
                    productId, sr.WarehouseId, quantity, allowNegativeStock);
                if (!validation.IsSuccess)
                    return Result<SalesReturnDto>.Failure(validation.Error!);
            }
        }

        return _uow.ExecuteTransaction<Result<SalesReturnDto>>(() =>
        {
            try
            {
                if (sr.Status == InvoiceStatus.Posted)
                {
                    // TASK-077: دفعة المرتجع تُطابق بربطها بسطر المرتجع (SalesReturnLineId) — لا رقم دفعة نصي
                    // Resolve + validate every return batch BEFORE any write (fast fail)
                    var returnBatches = new InventoryBatch?[linesList.Count];
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var line = linesList[i];
                        var originalLine = line.SalesInvoiceLine!;
                        var productId = originalLine.ProductId;
                        var baseQuantity = lineBaseQuantities[i];
                        if (productId <= 0 || baseQuantity <= 0) continue;

                        var returnBatch = _uow.InventoryBatches.FirstOrDefault(
                            b => b.SalesReturnLineId == line.Id && b.ProductId == productId && b.WarehouseId == sr.WarehouseId);
                        if (returnBatch == null)
                        {
                            _logger.LogWarning("Original return batch not found for sales return {Id}, line {LineId}", sr.Id, line.Id);
                            return Result<SalesReturnDto>.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");
                        }
                        if (returnBatch.QuantityRemaining < baseQuantity - 0.0001m)
                            return Result<SalesReturnDto>.Failure("لا يمكن إلغاء المرتجع بعد استهلاك كميته من المخزون");

                        returnBatches[i] = returnBatch;
                    }

                    // Reverse Stock (بالوحدة الأساسية — D-06) + deduct the resolved return batches
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var line = linesList[i];
                        var originalLine = line.SalesInvoiceLine!;
                        var productId = originalLine.ProductId;
                        var baseQuantity = lineBaseQuantities[i];
                        if (productId <= 0 || baseQuantity <= 0) continue;

                        var stockResult = _inventoryService.DecreaseStock(
                            productId,
                            sr.WarehouseId,
                            baseQuantity,
                            unitCost: FinancialRounding.Money(line.Amount / line.Quantity),
                            userId: userId);

                        if (!stockResult.IsSuccess)
                        {
                            _logger.LogWarning("Stock decrease failed for sales return cancel {Id}, Product {ProductId}: {Error}",
                                sr.Id, productId, stockResult.Error);
                            return Result<SalesReturnDto>.Failure(stockResult.Error!);
                        }

                        returnBatches[i]!.Deduct(baseQuantity);
                    }

                    // ─── InventoryTransaction Reversal Audit Trail ────────────────
                    var srCancelTxSeq = _sequenceService.Reserve(
                        DocumentSequenceKeys.InventoryTransaction, null);
                    if (!srCancelTxSeq.IsSuccess)
                    {
                        _logger.LogWarning("Failed to reserve inventory transaction number for sales return cancel {Id}: {Error}",
                            sr.Id, srCancelTxSeq.Error);
                        return Result<SalesReturnDto>.Failure(
                            "تعذر حجز رقم حركة المخزون — أعد المحاولة", srCancelTxSeq.ErrorCode);
                    }
                    else
                    {
                        var srCancelInvTx = InventoryTransaction.Create(
                            srCancelTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                            InventoryTransactionType.Sale,   // reversing the return
                            sr.WarehouseId,
                            InventoryReferenceType.SalesReturn,
                            sr.Id,
                            $"إلغاء مرتجع مبيعات - رقم {sr.ReturnNo}");
                        for (int i = 0; i < linesList.Count; i++)
                        {
                            var line = linesList[i];
                            var originalLine = line.SalesInvoiceLine;
                            if (originalLine == null) continue;
                            var invLine = InventoryTransactionLine.Create(
                                srCancelInvTx.Id,
                                originalLine.ProductUnitId,
                                line.Quantity,
                                FinancialRounding.Money(line.Amount / line.Quantity),
                                lineExpiries[i],
                                sr.WarehouseId);

                            // G6-F1 (TASK-077 / RULE-N210): ربط سطر الحركة العكسي بالدفعة التي خُصمت (دفعة المرتجع الأصلية)
                            var cancelledBatch = returnBatches[i];
                            if (cancelledBatch != null)
                                invLine.AddBatchAllocation(cancelledBatch.Id, lineBaseQuantities[i]);

                            srCancelInvTx.AddLine(invLine);
                        }
                        _uow.InventoryTransactions.Add(srCancelInvTx);
                    }
                }

                sr.Cancel();
                _uow.SaveChanges();

                _logger.LogInformation("Sales Return cancelled: {ReturnNo} (ID: {Id})", sr.ReturnNo, sr.Id);

                // G6 — القراءة بعد الإلغاء عبر الفلتر العام تُعيد null ⇒ Failure داخل المعاملة فيتراجع الإلغاء (RULE-N213).
                // G6-F1 (RULE-N251): "Lines.SalesInvoiceLine" فقط — الأسماء تُقرأ بـIgnoreQueryFilters في BuildNameLookupAsync
                var cancelled = _uow.SalesReturns.FirstOrDefaultIgnoreFilters(
                    r => r.Id == sr.Id, "Lines.SalesInvoiceLine");
                if (cancelled == null)
                    return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود", ErrorCodes.NotFound);
                var names = BuildNameLookup(new[] { cancelled });
                return Result<SalesReturnDto>.Success(MapToDto(cancelled, names));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain exception cancelling sales return {Id}: {Message}", id, ex.Message);
                return Result<SalesReturnDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling sales return {Id}", id);
                return Result<SalesReturnDto>.Failure("حدث خطأ أثناء إلغاء المرتجع");
            }
        });
    }

    /// <summary>
    /// مجموع الكميات المرتجعة (غير الملغاة) لكل سطر فاتورة أصلية — D-06.
    /// </summary>
    private Dictionary<int, decimal> GetReturnedQuantitiesPerLine(
        int salesInvoiceId, int? excludeReturnId)
    {
        var returns = _uow.SalesReturns.ToList(
            r => r.SalesInvoiceId == salesInvoiceId
                 && r.Status != InvoiceStatus.Cancelled
                 && (!excludeReturnId.HasValue || r.Id != excludeReturnId.Value),
            null, false, "Lines");

        var totals = new Dictionary<int, decimal>();
        foreach (var salesReturn in returns)
        {
            foreach (var line in salesReturn.Lines)
            {
                totals[line.SalesInvoiceLineId] =
                    totals.GetValueOrDefault(line.SalesInvoiceLineId) + line.Quantity;
            }
        }

        return totals;
    }

    /// <summary>
    /// M7 (G7) / RULE-N217: البيت الواحد لحكم تاريخ الانتهاء في مرتجع المبيعات — يستهلكه PostCoreAsync وCancelAsync
    /// معاً حتى لا يفترق الحارسان (سطر المرتجع لا يحمل تاريخ انتهاء، فالمصدر الوحيد سطر الفاتورة الأصلية).
    /// صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء في السطر الأصل ⇒ رفض عربي قبل أي كتابة،
    /// لأن دفعة المرتجع (واستعادتها عند الإلغاء) تحتاج تاريخ الانتهاء (RULE-N217).
    /// صنف «ينتهي؟ = لا» ⇒ null (البيت الواحد EffectiveExpiryDate).
    /// </summary>
    private (bool Success, DateOnly? Expiry, string? Error) ResolveLineExpiry(
        Product? product,
        SalesInvoiceLine? originalLine,
        int productId)
    {
        // m-1: القراءة بـIgnoreFilters حتى لا يُسقط فلتر IsActive صنفاً معطّلاً فيُقرأ TrackExpiry = false صامتاً
        var resolvedProduct = product
            ?? _uow.Products.FirstOrDefaultIgnoreFilters(p => p.Id == productId);
        var trackExpiry = resolvedProduct?.TrackExpiry == true;
        var originalExpiry = originalLine?.ExpiryDate.ToDateOnlyOrNull();
        if (trackExpiry && originalExpiry == null)
        {
            var productName = resolvedProduct?.Name ?? productId.ToString(CultureInfo.InvariantCulture);
            _logger.LogWarning(
                "Sales return expiry guard refused — product {ProductId} tracks expiry but line has no expiry date",
                productId);
            return (false, null,
                $"تاريخ انتهاء الصلاحية مطلوب للصنف «{productName}» — الصنف مسجّل أنه ينتهي");
        }

        return (true, EffectiveExpiryDate.Resolve(trackExpiry, originalExpiry), null);
    }

    /// <summary>
    /// G6-F1 (RULE-N251): قاموس أسماء العرض المحمَّل بـIgnoreQueryFilters — المخزن/العميل/الصنف
    /// (كلها بفلاتر HasQueryFilter(IsActive)) فالمعطَّل كان يسقط من Include فيظهر «غير معروف».
    /// </summary>
    private sealed record SalesReturnNameLookup(
        Dictionary<int, string> WarehouseNames,
        Dictionary<int, string> CustomerNames,
        Dictionary<int, string> ProductNames);

    /// <summary>
    /// G6-F1 (RULE-N251): استعلام واحد لكل نوع اسم — للمعرّفات الموجودة في الصفحة/المرتجع فقط (0 للفارغة).
    /// </summary>
    private SalesReturnNameLookup BuildNameLookup(
        IReadOnlyCollection<SalesReturn> salesReturns)
    {
        var warehouseIds = salesReturns.Select(r => (int)r.WarehouseId).ToHashSet();
        var customerIds = salesReturns.Select(r => r.CustomerId).ToHashSet();
        var productIds = salesReturns
            .SelectMany(r => r.Lines)
            .Select(l => l.SalesInvoiceLine?.ProductId ?? 0)
            .Where(id => id > 0)
            .ToHashSet();

        var warehouseNames = warehouseIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Warehouses.ToList(
                    w => warehouseIds.Contains(w.Id), null, ignoreQueryFilters: true)
                .ToDictionary(w => (int)w.Id, w => w.Name); // Warehouse.Id = new short ⇒ المفتاح int موحَّد مع الفرع الفارغ

        var customerNames = customerIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Customers.ToList(
                    c => customerIds.Contains(c.Id), null, ignoreQueryFilters: true)
                .ToDictionary(c => c.Id, c => c.Name);

        var productNames = productIds.Count == 0
            ? new Dictionary<int, string>()
            : _uow.Products.ToList(
                    p => productIds.Contains(p.Id), null, ignoreQueryFilters: true)
                .ToDictionary(p => p.Id, p => p.Name);

        return new SalesReturnNameLookup(warehouseNames, customerNames, productNames);
    }

    private static string NameOrUnknown(Dictionary<int, string> names, int id)
        => names.TryGetValue(id, out var name) && !string.IsNullOrWhiteSpace(name) ? name : "غير معروف";

    private static SalesReturnDto MapToDto(SalesReturn r, SalesReturnNameLookup names)
    {
        return new SalesReturnDto(
            r.Id,
            r.ReturnNo,
            r.WarehouseId,
            NameOrUnknown(names.WarehouseNames, r.WarehouseId),
            r.CustomerId,
            NameOrUnknown(names.CustomerNames, r.CustomerId),
            r.SalesInvoiceId,
            r.ReturnDate,
            r.Lines?.Sum(l => l.Amount) ?? 0m,
            0m, // DiscountAmount — F-10-8: المرتجع لا يحمل خصم ترويسة؛ خصم المرتجع في ReturnedDiscountAmount
            r.TotalAmount,
            r.ReturnedDiscountAmount,
            r.ReturnedChargeAmount,
            r.Notes,
            r.ReturnReason,
            (byte)r.Status,
            null, // CashBoxId
            null, // CashBoxName
            r.RefundAmount,
            r.Lines.Select(it => new SalesReturnItemDto(
                it.Id,
                it.SalesInvoiceLine?.ProductId ?? 0,
                it.SalesInvoiceLine?.ProductUnitId ?? 0,
                NameOrUnknown(names.ProductNames, it.SalesInvoiceLine?.ProductId ?? 0),
                it.Quantity,
                it.Quantity > 0 ? FinancialRounding.Money(it.Amount / it.Quantity) : 0m,
                0,
                it.Amount,
                1
            )).ToList()
        );
    }
}
