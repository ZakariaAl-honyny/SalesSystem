using System.Globalization;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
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
    private readonly ILogger<SalesReturnService> _logger;

    public SalesReturnService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IDocumentSequenceService sequenceService,
        ICashBoxService cashBoxService,
        IProductCostService productCostService,
        IFifoAllocationService fifoAllocationService,
        ILogger<SalesReturnService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _sequenceService = sequenceService;
        _cashBoxService = cashBoxService;
        _productCostService = productCostService;
        _fifoAllocationService = fifoAllocationService;
        _logger = logger;
    }

    public async Task<Result<SalesReturnDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        var sr = await _uow.SalesReturns.FirstOrDefaultAsync(
            r => r.Id == id, ct, "Customer", "Warehouse", "Lines.SalesInvoiceLine.Product");

        if (sr == null)
            return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود", ErrorCodes.NotFound);

        return Result<SalesReturnDto>.Success(MapToDto(sr));
    }

    public async Task<Result<PagedResult<SalesReturnDto>>> GetAllAsync(int? customerId, int page, int pageSize, bool includeInactive = false, CancellationToken ct = default)
    {
        System.Linq.Expressions.Expression<System.Func<SalesReturn, bool>> predicate = r =>
            (!customerId.HasValue || r.CustomerId == customerId.Value) &&
            (includeInactive || r.Status != InvoiceStatus.Cancelled);

        var includes = new[] { "Customer", "Warehouse", "Lines.SalesInvoiceLine.Product" };

        var (items, total) = await _uow.SalesReturns.GetPagedAsync(
            predicate, q => q.OrderByDescending(r => r.ReturnDate), page, pageSize, ct, includeInactive, includes);

        var dtos = items.Select(MapToDto).ToList();
        return Result<PagedResult<SalesReturnDto>>.Success(PagedResult<SalesReturnDto>.Create(dtos, total, page, pageSize));
    }

    public async Task<Result<SalesReturnDto>> CreateAsync(CreateSalesReturnRequest request, int userId, CancellationToken ct)
    {
        // ── D-06 (F-10-1/2/4): المرجع الأصلي مطلوب، العميل يُشتق من الفاتورة، والمبلغ من سطر الفاتورة ──
        if (request.SalesInvoiceId is null or <= 0)
            return Result<SalesReturnDto>.Failure("فاتورة المبيعات الأصلية مطلوبة");
        if (request.Items == null || request.Items.Count == 0)
            return Result<SalesReturnDto>.Failure("يجب إضافة أصناف للمرتجع");

        var invoice = await _uow.SalesInvoices.FirstOrDefaultAsync(
            i => i.Id == request.SalesInvoiceId.Value, ct, "Items");

        if (invoice == null) return Result<SalesReturnDto>.Failure("الفاتورة الأصلية غير موجودة");

        // S-2 (Major #3): لا يُنشأ مرتجع على فاتورة أصلية غير مرحّلة
        if (invoice.Status != InvoiceStatus.Posted)
            return Result<SalesReturnDto>.Failure(
                "لا يمكن إنشاء مرتجع على فاتورة بيع غير مرحّلة — يجب أن تكون الفاتورة الأصلية مرحّلة");

        var customerId = request.CustomerId.GetValueOrDefault();
        if (customerId <= 0) customerId = invoice.CustomerId;

        // مجموع الكميات المرتجعة غير الملغاة لنفس سطر الفاتورة (تراكمي)
        var alreadyReturned = await GetReturnedQuantitiesPerLineAsync(invoice.Id, null, ct);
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
        return await _uow.ExecuteTransactionAsync<Result<SalesReturnDto>>(async () =>
        {
            try
            {
                var returnNoResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.SalesReturn, request.ReturnNo, ct);
                if (!returnNoResult.IsSuccess) return Result<SalesReturnDto>.Failure(returnNoResult.Error!);

                var returnNo = returnNoResult.Value;
                var duplicateReturnNo = await _uow.SalesReturns.AnyAsync(r => r.ReturnNo == returnNo, ct);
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

                await _uow.SalesReturns.AddAsync(salesReturn, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Sales Return created as Draft: {ReturnNo} (ID: {Id})", salesReturn.ReturnNo, salesReturn.Id);

                return await GetByIdAsync(salesReturn.Id, ct);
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
        }, ct);
    }

    public async Task<Result<SalesReturnDto>> PostAsync(int id, PostSalesReturnRequest request, int userId, CancellationToken ct)
        => await PostCoreAsync(id, request, userId, ct);

    public async Task<Result<SalesReturnDto>> PostAsync(int id, int userId, CancellationToken ct)
        => await PostCoreAsync(id, null, userId, ct);

    private async Task<Result<SalesReturnDto>> PostCoreAsync(
        int id, PostSalesReturnRequest? request, int userId, CancellationToken ct)
    {
        var sr = await _uow.SalesReturns.FirstOrDefaultAsync(
            r => r.Id == id, ct, "Lines.SalesInvoiceLine.Product", "SalesInvoice", "Customer");

        if (sr == null) return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود");
        if (sr.Status != InvoiceStatus.Draft) return Result<SalesReturnDto>.Failure("يمكن فقط ترحيل المرتجعات المسودة");
        if (sr.SalesInvoice == null || sr.SalesInvoiceId <= 0)
            return Result<SalesReturnDto>.Failure("فاتورة المبيعات الأصلية غير موجودة");
        if (!sr.Lines.Any())
            return Result<SalesReturnDto>.Failure("لا يمكن ترحيل مرتجع بدون أصناف");
        if (sr.Lines.Any(l => l.Id <= 0))
            return Result<SalesReturnDto>.Failure("لا يمكن ترحيل مرتجع يحتوي سطوراً غير محفوظة — أعد حفظ المستند");

        var invoice = sr.SalesInvoice;

        // S-2 (Major #3): لا يُرحَّل مرتجع على فاتورة أصلية غير مرحّلة — رفض قبل أي كتابة مخزنية/نقدية
        if (invoice.Status != InvoiceStatus.Posted)
            return Result<SalesReturnDto>.Failure(
                "لا يمكن ترحيل مرتجع على فاتورة بيع أصلية غير مرحّلة — يجب ترحيل الفاتورة الأصلية أولاً");

        var linesList = sr.Lines.ToList();
        var lineBaseQuantities = new decimal[linesList.Count];
        var lineBaseCosts = new decimal[linesList.Count];

        var alreadyReturned = await GetReturnedQuantitiesPerLineAsync(sr.SalesInvoiceId, sr.Id, ct);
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
            var unit = await _uow.ProductUnits.GetByIdAsync(originalLine.ProductUnitId, ct);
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
                var costResult = await _productCostService.GetAverageCostAsync(originalLine.ProductId, ct);
                lineBaseCosts[i] = costResult.IsSuccess ? costResult.Value : 0m;
            }
        }

        // ── D-02 (F-10-3): نسبة من المصدر + تقريب، ثم RefundAmount = max(0, TotalAmount − ReturnedDiscount + ReturnedCharge)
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

        return await _uow.ExecuteTransactionAsync<Result<SalesReturnDto>>(async () =>
        {
            try
            {
                sr.Post();
                await _uow.SaveChangesAsync(ct);

                // R-4: تجميع كميات نفس الصنف قبل IncreaseStockAsync (نداء واحد لكل productId)
                var stockIncreaseTotals = new Dictionary<int, (decimal Quantity, decimal CostSum)>();
                for (int i = 0; i < linesList.Count; i++)
                {
                    var line = linesList[i];
                    var originalLine = line.SalesInvoiceLine!;
                    var productId = originalLine.ProductId;
                    var baseQuantity = lineBaseQuantities[i];
                    if (productId <= 0 || baseQuantity <= 0) continue;

                    var current = stockIncreaseTotals.GetValueOrDefault(productId);
                    stockIncreaseTotals[productId] = (
                        current.Quantity + baseQuantity,
                        current.CostSum + baseQuantity * lineBaseCosts[i]);
                }
                foreach (var (productId, total) in stockIncreaseTotals)
                {
                    var weightedUnitCost = total.Quantity > 0
                        ? FinancialRounding.Money(total.CostSum / total.Quantity)
                        : (decimal?)null;
                    var increaseResult = await _inventoryService.IncreaseStockAsync(
                        productId,
                        sr.WarehouseId,
                        total.Quantity,
                        unitCost: weightedUnitCost,
                        userId: userId,
                        ct: ct);

                    if (!increaseResult.IsSuccess)
                    {
                        _logger.LogWarning("Stock increase failed for sales return post {Id}, Product {ProductId}: {Error}",
                            sr.Id, productId, increaseResult.Error);
                        return Result<SalesReturnDto>.Failure(increaseResult.Error ?? "تعذر تحديث رصيد المخزون");
                    }
                }

                // Return batch per line — batch number from DocumentSequence (D-08), kept in the audit line
                var returnBatchNos = new string?[linesList.Count];
                for (int i = 0; i < linesList.Count; i++)
                {
                    var line = linesList[i];
                    var originalLine = line.SalesInvoiceLine!;
                    var productId = originalLine.ProductId;
                    var baseQuantity = lineBaseQuantities[i];
                    var baseUnitCost = lineBaseCosts[i];
                    if (productId <= 0 || baseQuantity <= 0) continue;

                    var batchResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                        productId,
                        sr.WarehouseId,
                        baseQuantity,
                        baseUnitCost,
                        batchNo: null,
                        expiryDate: originalLine.ExpiryDate.ToDateOnlyOrNull(),
                        purchaseInvoiceId: null,
                        isOpeningBatch: false,
                        ct: ct);

                    if (!batchResult.IsSuccess)
                    {
                        _logger.LogWarning("Return batch creation failed for sales return item {ItemId}: {Error}",
                            line.Id, batchResult.Error);
                        return Result<SalesReturnDto>.Failure(
                            batchResult.Error ?? "تعذر إنشاء دفعة المرتجع");
                    }

                    returnBatchNos[i] = batchResult.Value?.FirstOrDefault()?.BatchNo;
                }

                // ─── InventoryTransaction Audit Trail ────────────────────────────
                var srTxSeq = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryTransaction, null, ct);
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
                        // RULE-N207: السطر يحفظ كمية المستخدم وتكلفته + ProductUnitId ورقم دفعة المرتجع
                        srInvTx.AddLine(InventoryTransactionLine.Create(
                            srInvTx.Id,
                            originalLine.ProductUnitId,
                            line.Quantity,
                            FinancialRounding.Money(line.Amount / line.Quantity),
                            returnBatchNos[i],
                            originalLine.ExpiryDate.ToDateOnlyOrNull(),
                            sr.WarehouseId));
                    }
                    await _uow.InventoryTransactions.AddAsync(srInvTx, ct);
                }

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Sales Return posted: {ReturnNo} (ID: {Id})", sr.ReturnNo, sr.Id);
                return await GetByIdAsync(sr.Id, ct);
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
        }, ct);
    }

    public async Task<Result<SalesReturnDto>> CancelAsync(int id, int userId, CancellationToken ct)
    {
        var sr = await _uow.SalesReturns.FirstOrDefaultAsync(
            r => r.Id == id, ct, "Lines.SalesInvoiceLine", "Customer");

        if (sr == null) return Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود");
        if (sr.Status == InvoiceStatus.Cancelled)
            return Result<SalesReturnDto>.Failure("مرتجع المبيعات ملغى بالفعل", ErrorCodes.InvalidOperation);

        var linesList = sr.Lines.ToList();
        var lineBaseQuantities = new decimal[linesList.Count];

        // D-03/D-06: كل الكميات بالوحدة الأساسية من وحدة سطر الفاتورة الأصلية
        for (int i = 0; i < linesList.Count; i++)
        {
            var line = linesList[i];
            var originalLine = line.SalesInvoiceLine;
            if (originalLine == null)
                return Result<SalesReturnDto>.Failure("سطر الفاتورة الأصلية للمرتجع غير موجود");

            var unit = await _uow.ProductUnits.GetByIdAsync(originalLine.ProductUnitId, ct);
            if (unit == null)
                return Result<SalesReturnDto>.Failure("وحدة الصنف في الفاتورة الأصلية غير موجودة");
            if (unit.Factor <= 0)
                return Result<SalesReturnDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            lineBaseQuantities[i] = unit.ToBaseUnitQuantity(line.Quantity);
        }

        // ─── Stock sufficiency check BEFORE the transaction (RULE-N210) ─────────
        // Cancelling a posted return takes the goods out of the warehouse again, so the
        // quantity being deducted must exist (بالوحدة الأساسية).
        if (sr.Status == InvoiceStatus.Posted)
        {
            for (int i = 0; i < linesList.Count; i++)
            {
                var originalLine = linesList[i].SalesInvoiceLine!;
                if (originalLine.ProductId <= 0 || lineBaseQuantities[i] <= 0) continue;

                var validation = await _inventoryService.ValidateStockAsync(
                    originalLine.ProductId, sr.WarehouseId, lineBaseQuantities[i], allowNegativeStock: false, ct);
                if (!validation.IsSuccess)
                    return Result<SalesReturnDto>.Failure(validation.Error!);
            }
        }

        return await _uow.ExecuteTransactionAsync<Result<SalesReturnDto>>(async () =>
        {
            try
            {
                if (sr.Status == InvoiceStatus.Posted)
                {
                    // D-08: return batch numbers are read from the posted audit transaction — no composed names
                    var originalTxList = await _uow.InventoryTransactions.ToListAsync(
                        t => t.ReferenceType == InventoryReferenceType.SalesReturn && t.ReferenceId == sr.Id,
                        q => q.OrderBy(t => t.Id), ct, false, "Lines");
                    var originalInvTx = originalTxList.FirstOrDefault();

                    var postedBatchNosByKey = new Dictionary<(int ProductUnitId, decimal Quantity), Queue<string>>();
                    if (originalInvTx != null)
                    {
                        foreach (var txLine in originalInvTx.Lines.OrderBy(l => l.Id))
                        {
                            if (string.IsNullOrWhiteSpace(txLine.BatchNo)) continue;
                            var key = (txLine.ProductUnitId, txLine.Quantity);
                            if (!postedBatchNosByKey.TryGetValue(key, out var queue))
                            {
                                queue = new Queue<string>();
                                postedBatchNosByKey[key] = queue;
                            }
                            queue.Enqueue(txLine.BatchNo);
                        }
                    }

                    // Resolve + validate every return batch BEFORE any write (fast fail)
                    var returnBatchNos = new string?[linesList.Count];
                    var returnBatches = new InventoryBatch?[linesList.Count];
                    for (int i = 0; i < linesList.Count; i++)
                    {
                        var line = linesList[i];
                        var originalLine = line.SalesInvoiceLine!;
                        var productId = originalLine.ProductId;
                        var baseQuantity = lineBaseQuantities[i];
                        if (productId <= 0 || baseQuantity <= 0) continue;

                        var allocationKey = (originalLine.ProductUnitId, line.Quantity);
                        if (!postedBatchNosByKey.TryGetValue(allocationKey, out var batchQueue) || batchQueue.Count == 0)
                        {
                            _logger.LogWarning("Original return batch number not found for sales return {Id}, line {LineId}", sr.Id, line.Id);
                            return Result<SalesReturnDto>.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");
                        }

                        var returnBatchNo = batchQueue.Dequeue();
                        var returnBatch = await _uow.InventoryBatches.FirstOrDefaultAsync(
                            b => b.BatchNo == returnBatchNo && b.ProductId == productId && b.WarehouseId == sr.WarehouseId, ct);
                        if (returnBatch == null)
                            return Result<SalesReturnDto>.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");
                        if (returnBatch.QuantityRemaining < baseQuantity - 0.0001m)
                            return Result<SalesReturnDto>.Failure("لا يمكن إلغاء المرتجع بعد استهلاك كميته من المخزون");

                        returnBatchNos[i] = returnBatchNo;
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

                        var stockResult = await _inventoryService.DecreaseStockAsync(
                            productId,
                            sr.WarehouseId,
                            baseQuantity,
                            unitCost: FinancialRounding.Money(line.Amount / line.Quantity),
                            userId: userId,
                            ct: ct);

                        if (!stockResult.IsSuccess)
                        {
                            _logger.LogWarning("Stock decrease failed for sales return cancel {Id}, Product {ProductId}: {Error}",
                                sr.Id, productId, stockResult.Error);
                            return Result<SalesReturnDto>.Failure(stockResult.Error!);
                        }

                        returnBatches[i]!.Deduct(baseQuantity);
                    }

                    // ─── InventoryTransaction Reversal Audit Trail ────────────────
                    var srCancelTxSeq = await _sequenceService.ReserveAsync(
                        DocumentSequenceKeys.InventoryTransaction, null, ct);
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
                            srCancelInvTx.AddLine(InventoryTransactionLine.Create(
                                srCancelInvTx.Id,
                                originalLine.ProductUnitId,
                                line.Quantity,
                                FinancialRounding.Money(line.Amount / line.Quantity),
                                returnBatchNos[i],
                                originalLine.ExpiryDate.ToDateOnlyOrNull(),
                                sr.WarehouseId));
                        }
                        await _uow.InventoryTransactions.AddAsync(srCancelInvTx, ct);
                    }
                }

                sr.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Sales Return cancelled: {ReturnNo} (ID: {Id})", sr.ReturnNo, sr.Id);
                return await GetByIdAsync(sr.Id, ct);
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
        }, ct);
    }

    /// <summary>
    /// مجموع الكميات المرتجعة (غير الملغاة) لكل سطر فاتورة أصلية — D-06.
    /// </summary>
    private async Task<Dictionary<int, decimal>> GetReturnedQuantitiesPerLineAsync(
        int salesInvoiceId, int? excludeReturnId, CancellationToken ct)
    {
        var returns = await _uow.SalesReturns.ToListAsync(
            r => r.SalesInvoiceId == salesInvoiceId
                 && r.Status != InvoiceStatus.Cancelled
                 && (!excludeReturnId.HasValue || r.Id != excludeReturnId.Value),
            null, ct, false, "Lines");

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

    private static SalesReturnDto MapToDto(SalesReturn r)
    {
        return new SalesReturnDto(
            r.Id,
            r.ReturnNo,
            r.WarehouseId,
            r.Warehouse?.Name ?? "غير معروف",
            r.CustomerId,
            r.Customer?.Name ?? "غير معروف",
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
                it.SalesInvoiceLine?.Product?.Name ?? "غير معروف",
                it.Quantity,
                it.Quantity > 0 ? FinancialRounding.Money(it.Amount / it.Quantity) : 0m,
                0,
                it.Amount,
                1
            )).ToList()
        );
    }
}
