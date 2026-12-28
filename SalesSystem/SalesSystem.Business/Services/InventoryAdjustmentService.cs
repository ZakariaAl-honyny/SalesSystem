using System.Globalization;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Exceptions;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Business.Services;

public class InventoryAdjustmentService : IInventoryAdjustmentService
{
    private readonly IUnitOfWork _uow;
    private readonly IInventoryService _inventoryService;
    private readonly IFifoAllocationService _fifoAllocationService;
    private readonly IDocumentSequenceService _sequenceService;
    private readonly ILogger<InventoryAdjustmentService> _logger;

    public InventoryAdjustmentService(
        IUnitOfWork uow,
        IInventoryService inventoryService,
        IFifoAllocationService fifoAllocationService,
        IDocumentSequenceService sequenceService,
        ILogger<InventoryAdjustmentService> logger)
    {
        _uow = uow;
        _inventoryService = inventoryService;
        _fifoAllocationService = fifoAllocationService;
        _sequenceService = sequenceService;
        _logger = logger;
    }

    public async Task<Result<List<InventoryAdjustmentDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // G7-F1 (بند 2): ignoreQueryFilters = true حتى تُحمَّل أسماء المخزن/الصنف/الوحدة المعطَّلة (فلاتر IsActive تسري على Include)،
            // واستبعاد الملغاة يبقى صريحاً في المُصفّي عندما includeInactive = false.
            // G7-R1: ignoreQueryFilters: true مقصود (الفلاتر العامة: IsActive + Status != Cancelled) — فلا يُعوَّل على الفلتر العام
            // لإخفاء الملغاة؛ الاستبعاد يقع حصراً على المُصفّي الصريح أعلاه (a.Status != Cancelled) عندما includeInactive = false.
            var adjustments = await _uow.InventoryAdjustments.ToListAsync(
                a => includeInactive || a.Status != InventoryCountStatus.Cancelled,
                q => q.OrderByDescending(a => a.CreatedAt),
                ct,
                true,
                "Warehouse", "Lines", "Lines.ProductUnit", "Lines.ProductUnit.Product", "Lines.ProductUnit.Unit");
            var dtos = adjustments.Select(a => MapToDto(a)).ToList();
            return Result<List<InventoryAdjustmentDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving inventory adjustments");
            return Result<List<InventoryAdjustmentDto>>.Failure("حدث خطأ أثناء استرجاع قائمة التسويات");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> GetByIdAsync(int id, CancellationToken ct)
    {
        try
        {
            var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultIgnoreFiltersAsync(
                a => a.Id == id, ct, "Warehouse", "Lines", "Lines.ProductUnit", "Lines.ProductUnit.Product", "Lines.ProductUnit.Unit");
            if (adjustment == null)
                return Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

            return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving inventory adjustment {Id}", id);
            return Result<InventoryAdjustmentDto>.Failure("حدث خطأ أثناء استرجاع بيانات التسوية");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> CreateAsync(CreateInventoryAdjustmentRequest request, int userId, CancellationToken ct)
    {
        return await _uow.ExecuteTransactionAsync<Result<InventoryAdjustmentDto>>(async () =>
        {
            try
            {
                // D-08: reserve the adjustment number inside the transaction (plain integer)
                var seqResult = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryAdjustment, request.AdjustmentNo, ct);
                if (!seqResult.IsSuccess)
                    return Result<InventoryAdjustmentDto>.Failure(seqResult.Error!);
                var adjustmentNo = seqResult.Value.ToString(CultureInfo.InvariantCulture);

                // G6-F1: الفحص بـIgnoreFilters — الفهرس الفريد يشمل الملغاة فلا يُسمح برقم تسوية ملغاة سابقاً
                var duplicateNo = await _uow.InventoryAdjustments.AnyIgnoreFiltersAsync(
                    a => a.AdjustmentNo == adjustmentNo, ct);
                if (duplicateNo)
                    return Result<InventoryAdjustmentDto>.Failure("رقم التسوية مستخدم بالفعل");

                // G7-F1 (بند 7): نوع التسوية يجب أن يكون قيمة معرَّفة من InventoryAdjustmentType
                if (!Enum.IsDefined(typeof(InventoryAdjustmentType), request.AdjustmentType))
                    return Result<InventoryAdjustmentDto>.Failure("نوع التسوية غير صالح");

                // G7-F1 (بند 7): وجود المخزن قبل الحفظ — برسالة عربية
                // G7-R1b: قراءة المخزن (لا Any) لتمرير اسمه إلى MapToDto — الطلب المُنشأ حديثاً بلا ملاحة محمَّلة
                var warehouse = await _uow.Warehouses.FirstOrDefaultIgnoreFiltersAsync(
                    w => w.Id == request.WarehouseId, ct);
                if (warehouse is null)
                    return Result<InventoryAdjustmentDto>.Failure("المخزن غير موجود");

                // G7-F1 (بند 7): اسم المستخدم المنشئ يُمرَّر للكيان (InventoryAdjustment.Create يقبله)
                var createdByUser = userId > 0
                    ? await _uow.Users.FirstOrDefaultIgnoreFiltersAsync(u => u.Id == userId, ct)
                    : null;
                var createdByUserName = createdByUser?.UserName
                    ?? (userId > 0 ? userId.ToString(CultureInfo.InvariantCulture) : null);

                var adjustment = InventoryAdjustment.Create(
                    adjustmentNo,
                    request.WarehouseId,
                    (InventoryAdjustmentType)request.AdjustmentType,
                    reason: request.Reason,
                    createdByUserName: createdByUserName);

                await _uow.InventoryAdjustments.AddAsync(adjustment, ct);
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Inventory adjustment created (No: {AdjustmentNo}, ID: {Id}) by User {UserId}",
                    adjustment.AdjustmentNo, adjustment.Id, userId);
                return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment, warehouseName: warehouse.Name));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation creating inventory adjustment: {Message}", ex.Message);
                return Result<InventoryAdjustmentDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating inventory adjustment");
                return Result<InventoryAdjustmentDto>.Failure("حدث خطأ أثناء إنشاء التسوية");
            }
        }, ct);
    }

    public async Task<Result<InventoryAdjustmentDto>> AddLineAsync(int adjustmentId, AddInventoryAdjustmentLineRequest request, CancellationToken ct)
    {
        try
        {
            // G7-F1 (بند 3): قراءة بـIgnoreFilters حتى لا تُخفى التسوية الملغاة بحرس الفلتر العام (Status != Cancelled)
            // G7-R1: إضافة «Warehouse» — MapToDto يقرأ Warehouse?.Name فيعود اسم المخزن لا null
            var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultIgnoreFiltersAsync(
                a => a.Id == adjustmentId, ct, "Warehouse", "Lines", "Lines.ProductUnit", "Lines.ProductUnit.Product", "Lines.ProductUnit.Unit");
            if (adjustment == null)
                return Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

            // G7-F1 (بند 3): حارس مبكر — لا إضافة سطر لتسوية ملغاة
            if (adjustment.Status == InventoryCountStatus.Cancelled)
                return Result<InventoryAdjustmentDto>.Failure("لا يمكن إضافة سطر لتسوية ملغاة");

            var line = InventoryAdjustmentLine.Create(
                adjustmentId,
                request.ProductUnitId,
                request.ExpectedQuantity,
                request.ActualQuantity,
                request.UnitCost,
                request.ExpiryDate);

            adjustment.AddLine(line);
            await _uow.SaveChangesAsync(ct);

            // RULE-N254: «رقم الصنف» يُمرَّر من وحدة الصنف نفسها لسطر لم تُحمَّل علاقته بعد
            // G7-F1 (بند 8): IgnoreFilters حتى لا يُشوَّه اسم الصنف/الوحدة عندما يكون أحدهما معطَّلاً
            var productUnit = await _uow.ProductUnits.FirstOrDefaultIgnoreFiltersAsync(
                pu => pu.Id == request.ProductUnitId, ct, "Product", "Unit");
            var productIdsByProductUnitId = productUnit is null
                ? null
                : new Dictionary<int, int> { [productUnit.Id] = productUnit.ProductId };
            var productUnitNamesById = productUnit is null
                ? null
                : new Dictionary<int, string> { [productUnit.Id] = FormatProductUnitName(productUnit) };

            _logger.LogInformation("Line added to inventory adjustment {AdjustmentId}: ProductUnit {ProductUnitId}, Expected {Expected}, Actual {Actual}",
                adjustmentId, request.ProductUnitId, request.ExpectedQuantity, request.ActualQuantity);
            return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment, productIdsByProductUnitId, productUnitNamesById));
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain rule violation adding line to inventory adjustment {AdjustmentId}: {Message}", adjustmentId, ex.Message);
            return Result<InventoryAdjustmentDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding line to inventory adjustment {Id}", adjustmentId);
            return Result<InventoryAdjustmentDto>.Failure("حدث خطأ أثناء إضافة بند التسوية");
        }
    }

    public async Task<Result<InventoryAdjustmentDto>> PostAsync(int id, int userId, CancellationToken ct)
    {
        // G7-F1 (بند 3): قراءة بـIgnoreFilters حتى لا تُخفى التسوية الملغاة بحرس الفلتر العام (Status != Cancelled)
        var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultIgnoreFiltersAsync(
            a => a.Id == id, ct, "Warehouse", "Lines", "Lines.ProductUnit", "Lines.ProductUnit.Product", "Lines.ProductUnit.Unit");
        if (adjustment == null)
            return Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

        // G7-F1 (بند 3): حارس مبكر — التسوية الملغاة لا تُرحَّل (قبل بقية الفحوص وقبل فتح المعاملة)
        if (adjustment.Status == InventoryCountStatus.Cancelled)
            return Result<InventoryAdjustmentDto>.Failure("التسوية ملغاة — لا يمكن ترحيلها");

        // RULE-N209: سطر غير محفوظ (Id = 0) لا يصلح للربط بدفعة/سجل حركة صحيح — الرفض قبل فتح المعاملة.
        if (adjustment.Lines.Any(l => l.Id <= 0))
            return Result<InventoryAdjustmentDto>.Failure("لا يمكن ترحيل تسوية تحتوي سطوراً غير محفوظة — أعد حفظ المستند");

        // RULE-N225 + G7: سطر بفرق صفري (الفعلي == المتوقع) لا يوجد ما يُسوّى — الرفض قبل فتح المعاملة وقبل أي كتابة
        if (adjustment.Lines.Any(l => InventoryAdjustmentQuantity.SignedDelta(l.ExpectedQuantity, l.ActualQuantity) == 0m))
            return Result<InventoryAdjustmentDto>.Failure("الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى");

        // M1 / RULE-N210 (خطوة 0): التحقق من كفاية المخزون لسطور الخصم (delta < 0) قبل فتح المعاملة — بلا أي كتابة.
        // G7-F1 (بند 4): يُجمَّع المطلوب لكل ProductId أولاً ثم يُتحقق من المجموع عبر ValidateStockAsync (سطران لنفس الصنف)
        var decreaseTotals = new Dictionary<int, decimal>();
        var decreaseProductNames = new Dictionary<int, string>();
        var decreaseProductOrder = new List<int>();
        foreach (var line in adjustment.Lines)
        {
            var delta = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);
            if (delta >= 0) continue;

            var productUnit = line.ProductUnit;
            if (productUnit == null)
                return Result<InventoryAdjustmentDto>.Failure("وحدة الصنف غير موجودة — تعذر ترحيل التسوية");
            if (productUnit.Factor <= 0)
                return Result<InventoryAdjustmentDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

            var baseQuantity = productUnit.ToBaseUnitQuantity(Math.Abs(delta));
            if (!decreaseTotals.ContainsKey(productUnit.ProductId))
            {
                decreaseProductOrder.Add(productUnit.ProductId);
                decreaseProductNames[productUnit.ProductId] = productUnit.Product?.Name
                    ?? productUnit.ProductId.ToString(CultureInfo.InvariantCulture);
            }
            decreaseTotals[productUnit.ProductId] =
                decreaseTotals.GetValueOrDefault(productUnit.ProductId) + baseQuantity;
        }

        foreach (var productId in decreaseProductOrder)
        {
            var productName = decreaseProductNames[productId];
            var stockValidation = await _inventoryService.ValidateStockAsync(
                productId, adjustment.WarehouseId, decreaseTotals[productId], allowNegativeStock: false, ct);
            if (!stockValidation.IsSuccess)
            {
                _logger.LogWarning(
                    "Insufficient stock for adjustment post {Id}, product '{Product}': {Error}",
                    id, productName, stockValidation.Error);
                return Result<InventoryAdjustmentDto>.Failure(
                    $"المخزون غير كافٍ للصنف «{productName}» — تعذر ترحيل التسوية: {stockValidation.Error}");
            }
        }

        return await _uow.ExecuteTransactionAsync<Result<InventoryAdjustmentDto>>(async () =>
        {
            try
            {
                // S16-03: حلّ وحدات كل السطور والتحقق منها قبل أي كتابة/Post()
                var productUnits = new Dictionary<int, ProductUnit>();
                foreach (var productUnitId in adjustment.Lines.Select(l => l.ProductUnitId).Distinct())
                {
                    var productUnit = await _uow.ProductUnits.GetByIdAsync(productUnitId, ct);
                    if (productUnit == null)
                    {
                        _logger.LogWarning("ProductUnit {ProductUnitId} not found for adjustment post {Id}", productUnitId, id);
                        return Result<InventoryAdjustmentDto>.Failure("وحدة الصنف غير موجودة — تعذر ترحيل التسوية");
                    }

                    // RULE-N207: معامل غير صالح ⇒ رفض عربي بلا أي كتابة
                    if (productUnit.Factor <= 0)
                        return Result<InventoryAdjustmentDto>.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

                    productUnits[productUnitId] = productUnit;
                }

                // S16-05: الرصيد الافتتاحي لا يُضاف لصنف له رصيد حالي في المخزن المختار (للزيادة فقط)
                if (adjustment.AdjustmentType == InventoryAdjustmentType.Opening)
                {
                    var openingProductIds = adjustment.Lines
                        .Where(l => InventoryAdjustmentQuantity.SignedDelta(l.ExpectedQuantity, l.ActualQuantity) > 0)
                        .Select(l => productUnits[l.ProductUnitId].ProductId)
                        .Distinct();

                    foreach (var openingProductId in openingProductIds)
                    {
                        var existingStock = await _uow.WarehouseStocks.FirstOrDefaultAsync(
                            ws => ws.WarehouseId == adjustment.WarehouseId && ws.ProductId == openingProductId, ct);
                        if (existingStock is { Quantity: > 0 })
                        {
                            // G7-R1 (RULE-N167): صنف معطَّل لا يُسقط الرسالة إلى المعرّف — يُقرأ بـIgnoreFilters (نمط EnsureExpiryForIncreaseAsync:660)
                            var product = await _uow.Products.FirstOrDefaultIgnoreFiltersAsync(p => p.Id == openingProductId, ct);
                            var productName = product?.Name ?? openingProductId.ToString(CultureInfo.InvariantCulture);
                            return Result<InventoryAdjustmentDto>.Failure(
                                $"لا يمكن إضافة رصيد افتتاحي للصنف «{productName}» — له رصيد حالي في المخزن المختار");
                        }
                    }
                }

                adjustment.Post();

                var isOpening = adjustment.AdjustmentType == InventoryAdjustmentType.Opening;

                // RULE-N207: كل كتابة على WarehouseStocks/InventoryBatches بالوحدة الأساسية.
                // الزيادة تُجمَّع لكل صنف لأن WarehouseStocks عليه فهرس فريد (WarehouseId, ProductId)
                // وسطران لنفس الصنف في نفس المستند يُنشئان صفين قبل الحفظ ⇒ مخالفة الفهرس.
                var increaseTotals = new Dictionary<int, decimal>();
                var allocationsByLine = new Dictionary<int, List<InventoryBatchAllocation>>();

                foreach (var line in adjustment.Lines)
                {
                    var productUnit = productUnits[line.ProductUnitId];

                    var productId = productUnit.ProductId;
                    // D-03/RULE-N207: تكلفة الوحدة الأساسية = تكلفة المُدخلة ÷ Factor (البيت الواحد ProductUnit)
                    var baseUnitCost = productUnit.ToBaseUnitCost(line.UnitCost);
                    // TASK-053 (RULE-N169): البيت الواحد للفرق الموقّع — موجب = زيادة، سالب = نقص، صفر = لا حركة
                    var delta = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);

                    if (delta > 0)
                    {
                        // RULE-N217: صنف «ينتهي؟ = نعم» يستلزم تاريخ انتهاء قبل أي كتابة — لكل مسارات الزيادة
                        var expiryCheck = await EnsureExpiryForIncreaseAsync(productId, line, ct);
                        if (!expiryCheck.IsSuccess)
                            return Result<InventoryAdjustmentDto>.Failure(expiryCheck.Error!, expiryCheck.ErrorCode);

                        var baseQuantity = productUnit.ToBaseUnitQuantity(delta);
                        // TASK-077: بلا رقم دفعة نصي — الدفعة مرتبطة بسطر التسوية (InventoryAdjustmentLineId)
                        var batchResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                            productId: productId,
                            warehouseId: adjustment.WarehouseId,
                            quantity: baseQuantity,
                            unitCost: baseUnitCost,
                            expiryDate: line.ExpiryDate.ToDateOnlyOrNull(),
                            purchaseInvoiceId: null,
                            isOpeningBatch: isOpening,
                            inventoryAdjustmentLineId: line.Id,
                            ct: ct);
                        if (!batchResult.IsSuccess)
                            return Result<InventoryAdjustmentDto>.Failure(batchResult.Error ?? "تعذر إنشاء دفعة المخزون", batchResult.ErrorCode);

                        increaseTotals[productId] = increaseTotals.GetValueOrDefault(productId) + baseQuantity;
                    }
                    else if (delta < 0)
                    {
                        var baseQuantity = productUnit.ToBaseUnitQuantity(Math.Abs(delta));
                        var decreaseResult = await _inventoryService.DecreaseStockAsync(
                            productId, adjustment.WarehouseId, baseQuantity, baseUnitCost, userId, ct);
                        if (!decreaseResult.IsSuccess)
                            return Result<InventoryAdjustmentDto>.Failure(decreaseResult.Error ?? "تعذر خصم الكمية من المخزون", decreaseResult.ErrorCode);

                        // F-07-1 (RULE-N206/N210): خصم الدفعات FIFO/FEFO بنفس الكمية الأساسية داخل المعاملة
                        var fifoResult = await _fifoAllocationService.DeductFromBatchesAsync(
                            productId, adjustment.WarehouseId, baseQuantity,
                            SalesInvoiceLineId: null, createdByUserId: userId, ct: ct);
                        if (!fifoResult.IsSuccess)
                            return Result<InventoryAdjustmentDto>.Failure(
                                fifoResult.Error ?? "تعذر خصم الكميات من دفعات المخزون", fifoResult.ErrorCode);

                        var allocations = fifoResult.Value ?? new List<InventoryBatchAllocation>();
                        if (allocations.Count > 0)
                            allocationsByLine[line.Id] = allocations;
                    }
                }

                // RULE-N207: رصيد المخزن بالوحدة الأساسية — مرة واحدة لكل (مخزن، صنف) بعد تجميع السطور
                foreach (var (productId, totalBaseQuantity) in increaseTotals)
                {
                    var stockResult = await _inventoryService.IncreaseStockAsync(
                        productId, adjustment.WarehouseId, totalBaseQuantity, unitCost: null, userId: userId, ct: ct);
                    if (!stockResult.IsSuccess)
                        return Result<InventoryAdjustmentDto>.Failure(stockResult.Error ?? "تعذر تحديث رصيد المخزون", stockResult.ErrorCode);
                }

                // ─── InventoryTransaction Audit Trail ────────────────────────────
                var adjTxSeq = await _sequenceService.ReserveAsync(
                    DocumentSequenceKeys.InventoryTransaction, null, ct);
                if (!adjTxSeq.IsSuccess)
                {
                    _logger.LogWarning("Failed to reserve inventory transaction number for adjustment post {Id}: {Error}",
                        adjustment.Id, adjTxSeq.Error);
                    return Result<InventoryAdjustmentDto>.Failure(
                        "تعذر حجز رقم حركة المخزون — أعد المحاولة", adjTxSeq.ErrorCode);
                }
                else
                {
                    var adjInvTx = InventoryTransaction.Create(
                        adjTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                        isOpening ? InventoryTransactionType.OpeningBalance : InventoryTransactionType.Adjustment,
                        adjustment.WarehouseId,
                        InventoryReferenceType.Adjustment,
                        adjustment.Id,
                        isOpening ? $"رصيد افتتاحي - رقم {adjustment.AdjustmentNo}" : $"تسوية مخزون - رقم {adjustment.AdjustmentNo}");

                    // RULE-N169: لا حفظ وسيط — السطر يُسنَد لأبيه في الذاكرة وEF يُصلح المفتاح عند الحفظ النهائي
                    await _uow.InventoryTransactions.AddAsync(adjInvTx, ct);

                    foreach (var line in adjustment.Lines)
                    {
                        // TASK-053: الكمية المحرَّكة فعلاً = |الفرق الموقّع| (لا ActualQuantity)
                        var qty = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);
                        if (qty == 0) continue;
                        // RULE-N207: السطر يحفظ الكمية والتكلفة كما أدخلها المستخدم + ProductUnitId
                        // RULE-N217: تاريخ الانتهاء يُنسخ من السطر ليطابق سجل الحركة الدفعةَ الناتجة.
                        // G7-F1 (بند 5): تاريخ الانتهاء خاص بالزيادة فقط — سطر الخصم بلا تاريخ (كما الإلغاء)
                        var invLine = InventoryTransactionLine.Create(
                            adjInvTx.Id,
                            line.ProductUnitId,
                            Math.Abs(qty),
                            line.UnitCost,
                            qty > 0 ? line.ExpiryDate.ToDateOnlyOrNull() : null,
                            adjustment.WarehouseId);

                        // TASK-077: تخصيصات الدفعات (عند الخصم) تُسجَّل صفوفاً في جدول الربط
                        if (allocationsByLine.TryGetValue(line.Id, out var lineAllocations))
                        {
                            foreach (var allocation in lineAllocations)
                                invLine.AddBatchAllocation(allocation.BatchId, allocation.Quantity);
                        }

                        adjInvTx.AddLine(invLine);
                    }
                }

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Inventory adjustment {Id} posted by User {UserId}", id, userId);
                return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment));
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation posting inventory adjustment {Id}: {Message}", id, ex.Message);
                return Result<InventoryAdjustmentDto>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting inventory adjustment {Id}", id);
                return Result<InventoryAdjustmentDto>.Failure("حدث خطأ أثناء ترحيل التسوية");
            }
        }, ct);
    }

    public async Task<Result> CancelAsync(int id, CancellationToken ct)
    {
        var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultIgnoreFiltersAsync(
            a => a.Id == id, ct, "Lines");
        if (adjustment == null)
            return Result.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

        // G7: حارس مبكر — التسوية الملغاة لا تُلغى مرتين (قبل فتح المعاملة وقبل أي قراءة/كتابة)
        if (adjustment.Status == InventoryCountStatus.Cancelled)
            return Result.Failure("التسوية ملغاة بالفعل");

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                // S16-03: حلّ وحدات كل السطور والتحقق منها قبل أي كتابة/Cancel()
                var productUnits = new Dictionary<int, ProductUnit>();
                foreach (var productUnitId in adjustment.Lines.Select(l => l.ProductUnitId).Distinct())
                {
                    var productUnit = await _uow.ProductUnits.GetByIdAsync(productUnitId, ct);
                    if (productUnit == null)
                    {
                        _logger.LogWarning("ProductUnit {ProductUnitId} not found for adjustment cancel {Id}", productUnitId, id);
                        return Result.Failure("وحدة الصنف غير موجودة — تعذر إلغاء التسوية");
                    }

                    // RULE-N207: معامل غير صالح ⇒ رفض عربي بلا أي كتابة
                    if (productUnit.Factor <= 0)
                        return Result.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

                    productUnits[productUnitId] = productUnit;
                }

                // ─── Reverse Stock Changes (if Posted) ───────────────────────────
                if (adjustment.Status == InventoryCountStatus.Posted)
                {
                    // RULE-N207: إعادة الرصيد تُجمَّع لكل صنف (فهرس WarehouseStocks فريد)
                    var reverseIncreaseTotals = new Dictionary<int, decimal>();
                    // G7-F1 (بند 6): يُحسب مبكراً ليمرَّر للدفعة الاحتياطية في مسار عكس النقص (كما الترحيل) ولسجل الحركة
                    var isOpening = adjustment.AdjustmentType == InventoryAdjustmentType.Opening;

                    // TASK-077: توزيعات الدفعات المسجَّلة عند الترحيل تُقرأ من جدول الربط (Lines.BatchAllocations)
                    var postedAllocationsByKey = new Dictionary<(int ProductUnitId, decimal Quantity), Queue<IReadOnlyCollection<InventoryTransactionLineBatch>>>();
                    var originalTxList = await _uow.InventoryTransactions.ToListAsync(
                        t => t.ReferenceType == InventoryReferenceType.Adjustment && t.ReferenceId == adjustment.Id,
                        q => q.OrderBy(t => t.Id), ct, false, "Lines", "Lines.BatchAllocations");
                    var originalInvTx = originalTxList.FirstOrDefault();
                    if (originalInvTx != null)
                    {
                        foreach (var txLine in originalInvTx.Lines.OrderBy(l => l.Id))
                        {
                            if (txLine.BatchAllocations.Count == 0) continue;
                            var key = (txLine.ProductUnitId, txLine.Quantity);
                            if (!postedAllocationsByKey.TryGetValue(key, out var allocationQueue))
                            {
                                allocationQueue = new Queue<IReadOnlyCollection<InventoryTransactionLineBatch>>();
                                postedAllocationsByKey[key] = allocationQueue;
                            }
                            allocationQueue.Enqueue(txLine.BatchAllocations);
                        }
                    }

                    foreach (var line in adjustment.Lines)
                    {
                        var productUnit = productUnits[line.ProductUnitId];

                        var productId = productUnit.ProductId;
                        // D-03/RULE-N207: تكلفة الوحدة الأساسية = تكلفة المُدخلة ÷ Factor (البيت الواحد ProductUnit)
                        var baseUnitCost = productUnit.ToBaseUnitCost(line.UnitCost);
                        // TASK-053: الإلغاء يعكس الفرق الموقّع نفسه الذي حرّكه الترحيل (RULE-N206)
                        var delta = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);

                        if (delta > 0)
                        {
                            // Reverse: decrease what was added — and its batch (RULE-N206)
                            // TASK-077: الدفعة الأصلية تُطابق بربطها بسطر التسوية (InventoryAdjustmentLineId)
                            var adjustmentBatch = await _uow.InventoryBatches.FirstOrDefaultAsync(
                                b => b.InventoryAdjustmentLineId == line.Id
                                     && b.ProductId == productId
                                     && b.WarehouseId == adjustment.WarehouseId, ct);
                            if (adjustmentBatch == null)
                            {
                                _logger.LogWarning(
                                    "Original batch not found for adjustment {Id}, line {LineId}", adjustment.Id, line.Id);
                                return Result.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");
                            }
                            var reverseResult = await ReverseIncreaseAsync(
                                productId, adjustment.WarehouseId, productUnit.ToBaseUnitQuantity(delta), baseUnitCost,
                                adjustmentBatch.Id, ct);
                            if (!reverseResult.IsSuccess)
                                return reverseResult;
                        }
                        else if (delta < 0)
                        {
                            // F-07-1: عكس النقص — إعادة الكمية الأساسية للرصيد واستعادة الدفعات نفسها (RULE-N206)
                            var baseQuantity = productUnit.ToBaseUnitQuantity(Math.Abs(delta));
                            reverseIncreaseTotals[productId] =
                                reverseIncreaseTotals.GetValueOrDefault(productId) + baseQuantity;

                            var allocationKey = (line.ProductUnitId, Math.Abs(delta));
                            if (postedAllocationsByKey.TryGetValue(allocationKey, out var allocatedQueue) && allocatedQueue.Count > 0)
                            {
                                var allocations = allocatedQueue.Dequeue();
                                // تحقق أولاً من وجود كل الدفعات قبل أي كتابة
                                var batchesToRestore = new List<(InventoryBatch Batch, decimal Quantity)>(allocations.Count);
                                foreach (var allocation in allocations)
                                {
                                    var batch = await _uow.InventoryBatches.GetByIdAsync(allocation.InventoryBatchId, ct);
                                    if (batch == null)
                                        return Result.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");
                                    batchesToRestore.Add((batch, allocation.Quantity));
                                }
                                foreach (var (batch, quantity) in batchesToRestore)
                                    batch.IncreaseRemaining(quantity);
                            }
                            else
                            {
                                // RULE-N217: صنف «ينتهي؟ = نعم» يستلزم تاريخ انتهاء قبل إنشاء دفعة — نفس حكم مسار الزيادة
                                var expiryCheck = await EnsureExpiryForIncreaseAsync(productId, line, ct);
                                if (!expiryCheck.IsSuccess)
                                    return expiryCheck;

                                // مستند سُجّل قبل الإصلاح بلا توزيع دفعات — أنشئ دفعة مطابقة للكمية/التاريخ/التكلفة.
                                // G7-F1 (بند 6): ربط الدفعة الاحتياطية بسطر التسوية ووسمها افتتاحية كما الترحيل
                                var fallbackResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                                    productId: productId,
                                    warehouseId: adjustment.WarehouseId,
                                    quantity: baseQuantity,
                                    unitCost: baseUnitCost,
                                    expiryDate: line.ExpiryDate.ToDateOnlyOrNull(),
                                    purchaseInvoiceId: null,
                                    isOpeningBatch: isOpening,
                                    inventoryAdjustmentLineId: line.Id,
                                    ct: ct);
                                if (!fallbackResult.IsSuccess)
                                    return Result.Failure(fallbackResult.Error ?? "تعذر إنشاء دفعة المخزون", fallbackResult.ErrorCode);
                            }
                        }
                    }

                    foreach (var (productId, totalBaseQuantity) in reverseIncreaseTotals)
                    {
                        var stockResult = await _inventoryService.IncreaseStockAsync(
                            productId, adjustment.WarehouseId, totalBaseQuantity, unitCost: null, userId: null, ct: ct);
                        if (!stockResult.IsSuccess)
                            return Result.Failure(stockResult.Error ?? "تعذر تحديث رصيد المخزون", stockResult.ErrorCode);
                    }

                    // ─── InventoryTransaction Reversal Audit Trail ────────────────
                    var adjCancelTxSeq = await _sequenceService.ReserveAsync(
                        DocumentSequenceKeys.InventoryTransaction, null, ct);
                    if (!adjCancelTxSeq.IsSuccess)
                    {
                        _logger.LogWarning("Failed to reserve inventory transaction number for adjustment cancel {Id}: {Error}",
                            adjustment.Id, adjCancelTxSeq.Error);
                        return Result.Failure(
                            "تعذر حجز رقم حركة المخزون — أعد المحاولة", adjCancelTxSeq.ErrorCode);
                    }
                    else
                    {
                        var adjCancelInvTx = InventoryTransaction.Create(
                            adjCancelTxSeq.Value.ToString(CultureInfo.InvariantCulture),
                            isOpening ? InventoryTransactionType.OpeningBalance : InventoryTransactionType.Adjustment,
                            adjustment.WarehouseId,
                            InventoryReferenceType.Adjustment,
                            adjustment.Id,
                            isOpening ? $"إلغاء رصيد افتتاحي - رقم {adjustment.AdjustmentNo}" : $"إلغاء تسوية مخزون - رقم {adjustment.AdjustmentNo}",
                            null);

                        // RULE-N169: لا حفظ وسيط — السطر يُسنَد لأبيه في الذاكرة وEF يُصلح المفتاح عند الحفظ النهائي
                        await _uow.InventoryTransactions.AddAsync(adjCancelInvTx, ct);

                        foreach (var line in adjustment.Lines)
                        {
                            // TASK-053: الكمية المعكوسة = |الفرق الموقّع|
                            var qty = -InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);
                            if (qty == 0) continue;
                            adjCancelInvTx.AddLine(InventoryTransactionLine.Create(
                                adjCancelInvTx.Id,
                                line.ProductUnitId,
                                Math.Abs(qty),
                                line.UnitCost,
                                null,
                                adjustment.WarehouseId));
                        }
                    }
                }

                adjustment.Cancel();
                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Inventory adjustment {Id} cancelled", id);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation cancelling inventory adjustment {Id}: {Message}", id, ex.Message);
                return Result.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling inventory adjustment {Id}", id);
                return Result.Failure("حدث خطأ أثناء إلغاء التسوية");
            }
        }, ct);
    }

    // ─── Private Helpers ─────────────────────────────────

    /// <summary>
    /// حكم `RULE-N217` لمسار **الزيادة** وحده — لكل نوع حين يكون الفرق الموقّع موجباً (<c>delta &gt; 0</c>):
    /// الصنف يُقرأ من <c>ProductUnits.ProductId</c> ← <c>Products</c> (لا تخمين)، ويُرفض الترحيل
    /// برسالة عربية عندما <c>TrackExpiry = true</c> بلا تاريخ. مسارات الخصم لا تُستدعي هذا الحكم.
    /// </summary>
    private async Task<Result> EnsureExpiryForIncreaseAsync(
        int productId, InventoryAdjustmentLine line, CancellationToken ct)
    {
        // G7-F1 (بند 1): صنف معطَّل لا يُسقط حكم RULE-N217 — يُقرأ بـIgnoreFilters (نمط PurchaseService)
        var product = await _uow.Products.FirstOrDefaultIgnoreFiltersAsync(p => p.Id == productId, ct);
        if (product is not { TrackExpiry: true } || line.ExpiryDate != null)
            return Result.Success();

        _logger.LogWarning("Adjustment post refused — product {ProductId} tracks expiry but line {LineId} has no expiry date",
            productId, line.Id);
        return Result.Failure($"تاريخ انتهاء الصلاحية مطلوب للصنف «{product.Name}» — الصنف مسجّل أنه ينتهي");
    }

    /// <summary>
    /// يعكس زيادة مخزون (RULE-N206): تُبحث الدفعة **أولاً** وتُرفض إن غابت (فشل سريع قبل أي كتابة)،
    /// ثم يُخصم رصيد المخزن ثم تُخصم الدفعة. الدفعة المستهلكة جزئياً ترفض الإلغاء برسالة عربية.
    /// </summary>
    private async Task<Result> ReverseIncreaseAsync(
        int productId, short warehouseId, decimal baseQuantity, decimal baseUnitCost,
        int batchId, CancellationToken ct)
    {
        var batch = await _uow.InventoryBatches.GetByIdAsync(batchId, ct);
        if (batch == null || batch.ProductId != productId || batch.WarehouseId != warehouseId)
            return Result.Failure("الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان");

        var decreaseResult = await _inventoryService.DecreaseStockAsync(
            productId, warehouseId, baseQuantity, baseUnitCost, null, ct);
        if (!decreaseResult.IsSuccess)
            return Result.Failure(decreaseResult.Error ?? "تعذر خصم الكمية من المخزون", decreaseResult.ErrorCode);

        try
        {
            batch.Deduct(baseQuantity);
        }
        catch (DomainException)
        {
            return Result.Failure("لا يمكن إلغاء المستند بعد استهلاك كميته من المخزون");
        }

        return Result.Success();
    }

    private static InventoryAdjustmentDto MapToDto(
        InventoryAdjustment adjustment,
        IReadOnlyDictionary<int, int>? productIdsByProductUnitId = null,
        IReadOnlyDictionary<int, string>? productUnitNamesById = null,
        string? warehouseName = null)
    {
        return new InventoryAdjustmentDto(
            adjustment.Id,
            adjustment.AdjustmentNo,
            adjustment.WarehouseId,
            // G7-R1b: اسم المخزن من الملاحة المحمَّلة أو من المُمرَّر (إنشاء حديث بلا Include)
            adjustment.Warehouse?.Name ?? warehouseName,
            (byte)adjustment.AdjustmentType,
            GetAdjustmentTypeName(adjustment.AdjustmentType),
            adjustment.Reason,
            (byte)adjustment.Status,
            GetStatusName(adjustment.Status),
            adjustment.CreatedAt,
            adjustment.CreatedByUserName,
            adjustment.PostedAt,
            adjustment.CancelledAt,
            adjustment.Lines?.Select(l => new InventoryAdjustmentLineDto(
                l.Id,
                l.InventoryAdjustmentId,
                l.ProductUnitId,
                l.ProductUnit is not null
                    ? FormatProductUnitName(l.ProductUnit)
                    : productUnitNamesById is not null
                        && productUnitNamesById.TryGetValue(l.ProductUnitId, out var productUnitName)
                            ? productUnitName
                            : null,
                l.ExpectedQuantity,
                l.ActualQuantity,
                l.UnitCost,
                l.ExpiryDate,
                l.ProductUnit?.ProductId
                    ?? (productIdsByProductUnitId is not null
                        && productIdsByProductUnitId.TryGetValue(l.ProductUnitId, out var productId) ? productId : 0)
            )).ToList()
        );
    }

    private static string FormatProductUnitName(ProductUnit productUnit)
        => $"{productUnit.Product?.Name} — {productUnit.Unit?.Name ?? "وحدة"}";

    private static string? GetAdjustmentTypeName(InventoryAdjustmentType type) => type switch
    {
        InventoryAdjustmentType.Addition => "إضافة",
        InventoryAdjustmentType.Deduction => "خصم",
        InventoryAdjustmentType.Correction => "تصحيح",
        InventoryAdjustmentType.Opening => "رصيد افتتاحي",
        _ => null
    };

    private static string? GetStatusName(InventoryCountStatus status) => status switch
    {
        InventoryCountStatus.Draft => "مسودة",
        InventoryCountStatus.Posted => "مرحّل",
        InventoryCountStatus.Cancelled => "ملغي",
        _ => null
    };
}
