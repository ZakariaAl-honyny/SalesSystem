using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Models;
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

    public async Task<Result<List<InventoryAdjustmentDto>>> GetAllAsync(CancellationToken ct)
    {
        try
        {
            var adjustments = await _uow.InventoryAdjustments.ToListAsync(ct, "Warehouse", "Lines");
            var dtos = adjustments.Select(MapToDto).ToList();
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
            var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultAsync(
                a => a.Id == id, ct, "Warehouse", "Lines");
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
        try
        {
            // Generate adjustment number via DocumentSequenceService (thread-safe)
            var seqResult = await _sequenceService.GetNextIntAsync("InventoryAdjustment", ct);
            if (!seqResult.IsSuccess)
                return Result<InventoryAdjustmentDto>.Failure(seqResult.Error!);
            var adjustmentNo = seqResult.Value.ToString("D6");

            var adjustment = InventoryAdjustment.Create(
                adjustmentNo,
                request.WarehouseId,
                (InventoryAdjustmentType)request.AdjustmentType,
                reason: request.Reason);

            await _uow.InventoryAdjustments.AddAsync(adjustment, ct);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Inventory adjustment created (No: {AdjustmentNo}, ID: {Id}) by User {UserId}",
                adjustment.AdjustmentNo, adjustment.Id, userId);
            return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment));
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
    }

    public async Task<Result<InventoryAdjustmentDto>> AddLineAsync(int adjustmentId, AddInventoryAdjustmentLineRequest request, CancellationToken ct)
    {
        try
        {
            var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultAsync(
                a => a.Id == adjustmentId, ct, "Lines");
            if (adjustment == null)
                return Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

            var line = InventoryAdjustmentLine.Create(
                adjustmentId,
                request.ProductUnitId,
                request.ExpectedQuantity,
                request.ActualQuantity,
                request.UnitCost,
                request.ExpiryDate);

            adjustment.AddLine(line);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Line added to inventory adjustment {AdjustmentId}: ProductUnit {ProductUnitId}, Expected {Expected}, Actual {Actual}",
                adjustmentId, request.ProductUnitId, request.ExpectedQuantity, request.ActualQuantity);
            return Result<InventoryAdjustmentDto>.Success(MapToDto(adjustment));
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

    public async Task<Result> PostAsync(int id, int userId, CancellationToken ct)
    {
        var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultAsync(
            a => a.Id == id, ct, "Lines");
        if (adjustment == null)
            return Result.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

        // RULE-N209: رقم الدفعة في BuildBatchNo مبني على line.Id — سطر غير محفوظ (Id = 0) يجعل كل سطور
        // المستند تحمل الرقم نفسه، فيُخصم عند الإلغاء من دفعة سطر آخر. الرفض قبل فتح المعاملة.
        if (adjustment.Lines.Any(l => l.Id <= 0))
            return Result.Failure("لا يمكن ترحيل تسوية تحتوي سطوراً غير محفوظة — أعد حفظ المستند");

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                adjustment.Post();

                var isOpening = adjustment.AdjustmentType == InventoryAdjustmentType.Opening;

                // RULE-N207: كل كتابة على WarehouseStocks/InventoryBatches بالوحدة الأساسية.
                // الزيادة تُجمَّع لكل صنف لأن WarehouseStocks عليه فهرس فريد (WarehouseId, ProductId)
                // وسطران لنفس الصنف في نفس المستند يُنشئان صفين قبل الحفظ ⇒ مخالفة الفهرس.
                var increaseTotals = new Dictionary<int, decimal>();
                var batchNumbers = new Dictionary<int, string>();

                foreach (var line in adjustment.Lines)
                {
                    var productUnit = await _uow.ProductUnits.GetByIdAsync(line.ProductUnitId, ct);
                    if (productUnit == null)
                    {
                        _logger.LogWarning("ProductUnit {ProductUnitId} not found for adjustment line {LineId}", line.ProductUnitId, line.Id);
                        continue;
                    }

                    // RULE-N207: معامل غير صالح ⇒ رفض عربي بلا أي كتابة
                    if (productUnit.Factor <= 0)
                        return Result.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

                    var productId = productUnit.ProductId;
                    var factor = productUnit.Factor;
                    var baseUnitCost = Math.Round(line.UnitCost / factor, 2, MidpointRounding.AwayFromZero);
                    // TASK-053 (RULE-N169): البيت الواحد للفرق الموقّع — موجب = زيادة، سالب = نقص، صفر = لا حركة
                    var delta = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);

                    if (delta > 0)
                    {
                        // RULE-N217: صنف «ينتهي؟ = نعم» يستلزم تاريخ انتهاء قبل أي كتابة — لكل مسارات الزيادة
                        var expiryCheck = await EnsureExpiryForIncreaseAsync(productId, line, ct);
                        if (!expiryCheck.IsSuccess)
                            return expiryCheck;

                        var baseQuantity = ToBase(delta, factor);
                        var batchNo = BuildBatchNo(adjustment, line.Id);
                        var batchResult = await _fifoAllocationService.AddPurchaseBatchesAsync(
                            productId, adjustment.WarehouseId, baseQuantity, baseUnitCost,
                            batchNo, line.ExpiryDate.ToDateOnlyOrNull(), null, isOpeningBatch: isOpening, ct: ct);
                        if (!batchResult.IsSuccess)
                            return Result.Failure(batchResult.Error ?? "تعذر إنشاء دفعة المخزون", batchResult.ErrorCode);

                        batchNumbers[line.Id] = batchNo;
                        increaseTotals[productId] = increaseTotals.GetValueOrDefault(productId) + baseQuantity;
                    }
                    else if (delta < 0)
                    {
                        var decreaseResult = await _inventoryService.DecreaseStockAsync(
                            productId, adjustment.WarehouseId, ToBase(Math.Abs(delta), factor), baseUnitCost, userId, ct);
                        if (!decreaseResult.IsSuccess)
                            return Result.Failure(decreaseResult.Error ?? "تعذر خصم الكمية من المخزون", decreaseResult.ErrorCode);
                    }
                }

                // RULE-N207: رصيد المخزن بالوحدة الأساسية — مرة واحدة لكل (مخزن، صنف) بعد تجميع السطور
                foreach (var (productId, totalBaseQuantity) in increaseTotals)
                {
                    var stockResult = await _inventoryService.IncreaseStockAsync(
                        productId, adjustment.WarehouseId, totalBaseQuantity, unitCost: null, userId: userId, ct: ct);
                    if (!stockResult.IsSuccess)
                        return Result.Failure(stockResult.Error ?? "تعذر تحديث رصيد المخزون", stockResult.ErrorCode);
                }

                // ─── InventoryTransaction Audit Trail ────────────────────────────
                var adjTxSeq = await _sequenceService.GetNextIntAsync("InventoryTransaction", ct);
                if (adjTxSeq.IsSuccess)
                {
                    var adjInvTx = InventoryTransaction.Create(
                        adjTxSeq.Value.ToString("D6"),
                        isOpening ? InventoryTransactionType.OpeningBalance : InventoryTransactionType.Adjustment,
                        adjustment.WarehouseId,
                        InventoryReferenceType.Adjustment,
                        adjustment.Id,
                        isOpening ? $"رصيد افتتاحي - رقم {adjustment.AdjustmentNo}" : $"تسوية مخزون - رقم {adjustment.AdjustmentNo}");

                    // RULE-N169: لا حفظ وسيط — السطر يُسنَد لأبيه في الذاكرة وEF يُصلح المفتاح عند الحفظ النهائي
                    await _uow.InventoryTransactions.AddAsync(adjInvTx, ct);

                    foreach (var line in adjustment.Lines)
                    {
                        var productUnit = await _uow.ProductUnits.GetByIdAsync(line.ProductUnitId, ct);
                        if (productUnit == null) continue;
                        // TASK-053: الكمية المحرَّكة فعلاً = |الفرق الموقّع| (لا ActualQuantity)
                        var qty = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);
                        if (qty == 0) continue;
                        // RULE-N207: السطر يحفظ الكمية والتكلفة كما أدخلها المستخدم + رقم الدفعة الناتج
                        // RULE-N217: تاريخ الانتهاء يُنسخ من السطر ليطابق سجل الحركة الدفعةَ الناتجة
                        adjInvTx.AddLine(InventoryTransactionLine.Create(
                            adjInvTx.Id,
                            line.ProductUnitId,
                            Math.Abs(qty),
                            line.UnitCost,
                            batchNumbers.GetValueOrDefault(line.Id), line.ExpiryDate.ToDateOnlyOrNull(), adjustment.WarehouseId));
                    }
                }

                await _uow.SaveChangesAsync(ct);

                _logger.LogInformation("Inventory adjustment {Id} posted by User {UserId}", id, userId);
                return Result.Success();
            }
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Domain rule violation posting inventory adjustment {Id}: {Message}", id, ex.Message);
                return Result.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting inventory adjustment {Id}", id);
                return Result.Failure("حدث خطأ أثناء ترحيل التسوية");
            }
        }, ct);
    }

    public async Task<Result> CancelAsync(int id, CancellationToken ct)
    {
        var adjustment = await _uow.InventoryAdjustments.FirstOrDefaultAsync(
            a => a.Id == id, ct, "Lines");
        if (adjustment == null)
            return Result.Failure("التسوية غير موجودة", ErrorCodes.NotFound);

        return await _uow.ExecuteTransactionAsync<Result>(async () =>
        {
            try
            {
                // ─── Reverse Stock Changes (if Posted) ───────────────────────────
                if (adjustment.Status == InventoryCountStatus.Posted)
                {
                    var batchNumbers = new Dictionary<int, string>();

                    // RULE-N207: إعادة الرصيد تُجمَّع لكل صنف (فهرس WarehouseStocks فريد)
                    var reverseIncreaseTotals = new Dictionary<int, decimal>();

                    foreach (var line in adjustment.Lines)
                    {
                        var productUnit = await _uow.ProductUnits.GetByIdAsync(line.ProductUnitId, ct);
                        if (productUnit == null)
                        {
                            _logger.LogWarning("ProductUnit {ProductUnitId} not found for adjustment cancel line {LineId}", line.ProductUnitId, line.Id);
                            continue;
                        }

                        // RULE-N207: معامل غير صالح ⇒ رفض عربي بلا أي كتابة
                        if (productUnit.Factor <= 0)
                            return Result.Failure("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");

                        var productId = productUnit.ProductId;
                        var factor = productUnit.Factor;
                        var baseUnitCost = Math.Round(line.UnitCost / factor, 2, MidpointRounding.AwayFromZero);
                        // TASK-053: الإلغاء يعكس الفرق الموقّع نفسه الذي حرّكه الترحيل (RULE-N206)
                        var delta = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);

                        if (delta > 0)
                        {
                            // Reverse: decrease what was added — and its batch (RULE-N206)
                            var batchNo = BuildBatchNo(adjustment, line.Id);
                            var reverseResult = await ReverseIncreaseAsync(
                                productId, adjustment.WarehouseId, ToBase(delta, factor), baseUnitCost, batchNo, ct);
                            if (!reverseResult.IsSuccess)
                                return reverseResult;
                            batchNumbers[line.Id] = batchNo;
                        }
                        else if (delta < 0)
                        {
                            // Reverse: increase what was deducted (لا دفعة أُنشئت عند الترحيل — العيب 7 مؤجَّل)
                            reverseIncreaseTotals[productId] =
                                reverseIncreaseTotals.GetValueOrDefault(productId) + ToBase(Math.Abs(delta), factor);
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
                    var isOpening = adjustment.AdjustmentType == InventoryAdjustmentType.Opening;
                    var adjCancelTxSeq = await _sequenceService.GetNextIntAsync("InventoryTransaction", ct);
                    if (adjCancelTxSeq.IsSuccess)
                    {
                        var adjCancelInvTx = InventoryTransaction.Create(
                            adjCancelTxSeq.Value.ToString("D6"),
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
                            var productUnit = await _uow.ProductUnits.GetByIdAsync(line.ProductUnitId, ct);
                            if (productUnit == null) continue;
                            // TASK-053: الكمية المعكوسة = |الفرق الموقّع|
                            var qty = -InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);
                            if (qty == 0) continue;
                            adjCancelInvTx.AddLine(InventoryTransactionLine.Create(
                                adjCancelInvTx.Id,
                                line.ProductUnitId,
                                Math.Abs(qty),
                                line.UnitCost,
                                batchNumbers.GetValueOrDefault(line.Id), null, adjustment.WarehouseId));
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
    /// رقم الدفعة الحتمي لكل سطر: <c>OPN-{الرقم}-{السطر}</c> للرصيد الافتتاحي و<c>ADJ-{الرقم}-{السطر}</c> خلافه.
    /// حتمي وفريد لكل سطر، فيُقرأ به عند الإلغاء بلا اعتماد على الرقم التلقائي (RULE-N209/RULE-N210).
    /// </summary>
    private static string BuildBatchNo(InventoryAdjustment adjustment, int lineId)
        => adjustment.AdjustmentType == InventoryAdjustmentType.Opening
            ? $"OPN-{adjustment.AdjustmentNo}-{lineId}"
            : $"ADJ-{adjustment.AdjustmentNo}-{lineId}";

    /// <summary>
    /// الكمية بالوحدة الأساسية بتقريب واحد (<c>decimal(18,3)</c>) — يُستهلك الناتج نفسه في الدفعة وفي
    /// رصيد المخزن، فلا يختلف مجموع السطور عن <c>WarehouseStocks</c> (RULE-N206/RULE-N207).
    /// </summary>
    private static decimal ToBase(decimal input, decimal factor)
        => Math.Round(input * factor, 3, MidpointRounding.AwayFromZero);

    /// <summary>
    /// حكم `RULE-N217` لمسار **الزيادة** وحده — لكل نوع حين يكون الفرق الموقّع موجباً (<c>delta &gt; 0</c>):
    /// الصنف يُقرأ من <c>ProductUnits.ProductId</c> ← <c>Products</c> (لا تخمين)، ويُرفض الترحيل
    /// برسالة عربية عندما <c>TrackExpiry = true</c> بلا تاريخ. مسارات الخصم لا تُستدعي هذا الحكم.
    /// </summary>
    private async Task<Result> EnsureExpiryForIncreaseAsync(
        int productId, InventoryAdjustmentLine line, CancellationToken ct)
    {
        var product = await _uow.Products.GetByIdAsync(productId, ct);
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
        string batchNo, CancellationToken ct)
    {
        var batch = await _uow.InventoryBatches.FirstOrDefaultAsync(
            b => b.BatchNo == batchNo && b.ProductId == productId && b.WarehouseId == warehouseId, ct);
        if (batch == null)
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

    private static InventoryAdjustmentDto MapToDto(InventoryAdjustment adjustment)
    {
        return new InventoryAdjustmentDto(
            adjustment.Id,
            adjustment.AdjustmentNo,
            adjustment.WarehouseId,
            adjustment.Warehouse?.Name,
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
                null,
                l.ExpectedQuantity,
                l.ActualQuantity,
                l.UnitCost,
                l.ExpiryDate
            )).ToList()
        );
    }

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
