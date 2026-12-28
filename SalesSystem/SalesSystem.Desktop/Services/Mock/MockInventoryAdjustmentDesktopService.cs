using System.Globalization;
using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using InventoryTxType = SalesSystem.Common.Enums.InventoryTransactionType;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة تسويات المخزون — تعيد بيانات من MockInventoryData.
/// </summary>
/// <remarks>
/// RULE-N167 — تكافؤ الرفض: تسوية بلا أصناف · بند بكمية صفر أو سالبة · خصم يتجاوز الرصيد المتاح ·
/// معامل تحويل وحدة غير صالح · إلغاء زيادة دفعتُها الأصلية غير موجودة أو سبق استهلاكها.
/// «الرصيد المتاح» في وضع التجربة = مجموع <c>QuantityRemaining</c> لدفعات الصنف في مخزن التسوية
/// (<c>MockInventoryData.Batches</c>) — وهو البديل الوحيد لجدول <c>WarehouseStocks</c> في هذه الطبقة.
/// <para>
/// <b>تكافؤ الوحدة الأساسية (<c>RULE-N207</c> / <c>BR-200</c>):</b> كل سطر يُحوَّل إلى الوحدة الأساسية
/// (<c>BaseQuantity = round(InputQuantity × Factor, 3)</c> و<c>BaseUnitCost = round(UnitCost ÷ Factor, 2)</c>)
/// من <c>MockData.ProductUnits.ConversionFactor</c> لوحدة السطر نفسها — <b>قبل</b> أي كتابة على الرصيد،
/// والزيادة تُنشئ <b>دفعة لكل سطر</b> عبر <see cref="MockStockLedger.RecordIncreaseBatchesForDocument"/> —
/// تماماً كما يفعل <c>InventoryAdjustmentService.PostAsync</c> في المرحلة ب.
/// </para>
/// </remarks>
public class MockInventoryAdjustmentDesktopService : IInventoryAdjustmentDesktopService
{
    /// <summary>نص رفض معامل الوحدة غير الصالح — مطابق لرسالة BLL (<c>RULE-N207</c>).</summary>
    private const string InvalidFactorMessage = "معامل تحويل الوحدة غير صالح — راجع وحدات الصنف";

    /// <summary>نمط التسوية «رصيد افتتاحي» (AdjustmentType = 4) — حركة المخزون تُسجَّل بنوع <c>OpeningBalance</c>.</summary>
    private const byte OpeningType = 4;

    /// <summary>نص رفض وحدة الصنف غير الموجودة — مصدر واحد لمسار الإضافة والتحويل والترحيل.</summary>
    private const string ProductUnitMissingMessage = "وحدة الصنف غير موجودة";

    /// <summary>
    /// نص رفض الفرق الصفري (الفعلي == المتوقع) — نص واحد مطابق لـ BLL و<c>InventoryAdjustmentLine.Create</c>
    /// (<c>RULE-N172</c>/<c>RULE-N167</c>).
    /// </summary>
    private const string ZeroDeltaMessage = "الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى";

    public Task<Result<IReadOnlyList<InventoryAdjustmentDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        IEnumerable<InventoryAdjustmentDto> query = MockInventoryData.Adjustments;

        if (!includeInactive)
            query = query.Where(a => a.Status != 3); // Exclude Cancelled

        // m-4 — تكافؤ الترتيب مع BLL (InventoryAdjustmentService.GetAllAsync): الأحدث إنشاءً أولاً
        return Task.FromResult(Result<IReadOnlyList<InventoryAdjustmentDto>>.Success(
            query.OrderByDescending(a => a.CreatedAt).ToList().AsReadOnly()));
    }

    public Task<Result<InventoryAdjustmentDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var adj = MockInventoryData.Adjustments.FirstOrDefault(a => a.Id == id);
        return adj is null
            ? Task.FromResult(Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة"))
            : Task.FromResult(Result<InventoryAdjustmentDto>.Success(adj));
    }

    public Task<Result<InventoryAdjustmentDto>> CreateAsync(CreateInventoryAdjustmentRequest request, CancellationToken ct = default)
    {
        try
        {
            var nextId = MockInventoryData.Adjustments.Select(a => a.Id).DefaultIfEmpty(0).Max() + 1;

            // D-08 — رقم التسوية المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            // البديل عند الغياب: رقم تسلسلي بسيط (1، 2، …) بدل البادئة القديمة.
            string adjNo;
            if (request.AdjustmentNo is int requestedAdjustmentNo)
            {
                if (requestedAdjustmentNo <= 0)
                    return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));

                adjNo = requestedAdjustmentNo.ToString(CultureInfo.InvariantCulture);
                if (MockInventoryData.Adjustments.Any(a => a.AdjustmentNo == adjNo))
                    return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("رقم التسوية مستخدم بالفعل"));
            }
            else
            {
                int nextNumber = MockInventoryData.Adjustments
                    .Select(a => int.TryParse(a.AdjustmentNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n) ? n : 0)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
                adjNo = nextNumber.ToString(CultureInfo.InvariantCulture);
            }

            // G7-F1 (بند 7) — نظير InventoryAdjustmentService.CreateAsync:99 نوع التسوية معرَّف في التعداد
            if (!Enum.IsDefined(typeof(SalesSystem.Common.Enums.InventoryAdjustmentType), request.AdjustmentType))
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("نوع التسوية غير صالح"));

            // G7-F1 (بند 7) — نظير InventoryAdjustmentService.CreateAsync:105 وجود المخزن قبل الحفظ
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == request.WarehouseId);
            if (warehouse is null)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("المخزن غير موجود"));

            string adjTypeName = request.AdjustmentType switch
            {
                1 => "إضافة",
                2 => "خصم",
                3 => "تصحيح",
                4 => "رصيد افتتاحي",
                _ => "غير محدد"
            };

            var adj = new InventoryAdjustmentDto(
                Id: nextId,
                AdjustmentNo: adjNo,
                WarehouseId: request.WarehouseId,
                WarehouseName: warehouse?.Name ?? $"مستودع {request.WarehouseId}",
                AdjustmentType: request.AdjustmentType,
                AdjustmentTypeName: adjTypeName,
                Reason: request.Reason,
                Status: 1,
                StatusName: "مسودة",
                CreatedAt: DateTime.Now,
                CreatedByUserName: "مدير النظام",
                PostedAt: null,
                CancelledAt: null,
                Lines: new List<InventoryAdjustmentLineDto>());

            // RULE-N167: رأس التسوية يُنشأ بلا بنود (البنود تُضاف بعد ذلك عبر AddLineAsync)،
            // لذلك لا يُرفض «الحفظ بلا أصناف» هنا — الرفض عند الترحيل في PostAsync.
            MockInventoryData.Adjustments.Add(adj);
            return Task.FromResult(Result<InventoryAdjustmentDto>.Success(adj));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("تعذر حفظ مسودة تسوية المخزون"));
        }
    }

    public Task<Result<InventoryAdjustmentDto>> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockInventoryData.Adjustments.FirstOrDefault(a => a.Id == id);
            if (existing is null)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة"));

            // G7-F1 (بند 1) — نظير InventoryAdjustmentService.PostAsync:203 التسوية الملغاة لا تُرحَّل
            if (existing.Status == 3)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("التسوية ملغاة — لا يمكن ترحيلها"));

            if (existing.Status != 1)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("فقط التسويات المسودة يمكن ترحيلها"));

            var lines = existing.Lines ?? new List<InventoryAdjustmentLineDto>();

            // RULE-N167 — لا تُحفظ/تُرحَّل تسوية بلا أصناف.
            if (lines.Count == 0)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("لا يمكن حفظ التسوية بدون أصناف"));

            // RULE-N167 + TASK-053 — كمية الحركة (الفرق الموقّع) لا تساوي صفراً؛ السالب نقص صالح.
            if (lines.Any(l => InventoryAdjustmentQuantity.SignedDelta(l.ExpectedQuantity, l.ActualQuantity) == 0m))
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(ZeroDeltaMessage));

            // RULE-N207 — التحويل إلى الوحدة الأساسية **قبل** أي كتابة: معامل غير صالح ⇒ رفض عربي
            // بلا رصيد ولا دفعة (لا حركة جزئية عند الرفض).
            if (!_TryBuildBaseEffects(existing, out var effects, out var conversionError))
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(conversionError));

            // RULE-N217 — صنف «ينتهي؟ = نعم» بلا تاريخ في مسار الزيادة ⇒ رفض عربي قبل أي كتابة (تكافؤ BLL).
            if (!_TryValidateIncreaseExpiry(effects, out var expiryError))
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(expiryError));

            // RULE-N207 — تجميع الزيادة/الخصم لكل (مخزن، صنف) قبل أي كتابة: كتابة واحدة لكل صنف
            // (نفس دلالة الفهرس الفريد (WarehouseId, ProductId) في المرحلة ب — فلا حركة جزئية عند الرفض).
            var (inboundTotals, outboundTotals) = _Aggregate(effects);

            // RULE-N167 + §2.7 — لا خصم يتجاوز الرصيد المتاح في مخزن التسوية (بالوحدة الأساسية).
            if (outboundTotals.Any(pair => pair.Value > MockStockLedger.RemainingQuantity(pair.Key, existing.WarehouseId)))
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("الكمية المخصومة أكبر من الرصيد المتاح"));

            // S16-05 — الرصيد الافتتاحي لا يُضاف لصنف له رصيد حالي في المخزن نفسه (RULE-N167).
            if (existing.AdjustmentType == OpeningType)
            {
                foreach (var (productId, quantity) in inboundTotals)
                {
                    if (quantity <= 0m)
                        continue;

                    if (MockStockLedger.RemainingQuantity(productId, existing.WarehouseId) > 0m)
                    {
                        var existingName = MockData.Products.FirstOrDefault(p => p.Id == productId)?.Name ?? $"صنف {productId}";
                        return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(
                            $"لا يمكن إضافة رصيد افتتاحي للصنف «{existingName}» — له رصيد حالي في المخزن"));
                    }
                }
            }

            var index = MockInventoryData.Adjustments.IndexOf(existing);
            var posted = existing with
            {
                Status = 2,
                StatusName = "مرحّل",
                PostedAt = DateTime.Now
            };

            // الأثر المخزني: MockStockLedger هو البيت الوحيد الذي يكتب CurrentStock (RULE-N171) —
            // خارج = −1 (خصم) ثم داخل = +1 (إضافة)، والسطور المتوازنة في التسوية الواحدة تُطبَّق مرة واحدة.
            var movementType = existing.AdjustmentType == OpeningType
                ? InventoryTxType.OpeningBalance
                : InventoryTxType.Adjustment;

            // RULE-N206 — دفعة لكل سطر زيادة بالوحدة الأساسية، قبل زيادة الرصيد (ترتيب المرحلة ب).
            MockStockLedger.RecordIncreaseBatchesForDocument(existing.Id, _InboundBatchesOf(effects, existing.WarehouseId));

            // RULE-N206 — الخصم يستهلك الدفعات FIFO **ويسجّل** الدفعات التي أُخذت منها الكمية لهذا المستند،
            // فيُعيدها الإلغاء إلى دفعاتها نفسها (MockStockLedger هو البيت الواحد للسجل والكتابة).
            MockStockLedger.ApplyAndRecordConsumption(
                existing.Id, outboundTotals, -1, movementType, existing.WarehouseId, existing.AdjustmentNo);
            MockStockLedger.Apply(inboundTotals, +1, movementType, existing.WarehouseId, existing.AdjustmentNo);

            MockInventoryData.Adjustments[index] = posted;
            return Task.FromResult(Result<InventoryAdjustmentDto>.Success(posted));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("تعذر ترحيل تسوية المخزون"));
        }
    }

    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockInventoryData.Adjustments.FirstOrDefault(a => a.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("التسوية غير موجودة"));

            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("التسوية ملغاة بالفعل"));

            // RULE-N167 + RULE-004 — عكس أثر المخزون للمرحّل فقط: المسودة لم تحرّك رصيداً فلا شيء يُعكس،
            // والملغاة سبق رفضها أعلاه. ولا حذف نهائي — الإلغاء حالة لا حذف.
            if (existing.Status == 2)
            {
                // RULE-N207 — نفس تحويل الوحدة الأساسية قبل أي كتابة (معامل غير صالح ⇒ رفض بلا كتابة).
                if (!_TryBuildBaseEffects(existing, out var effects, out var conversionError))
                    return Task.FromResult(Result.Failure(conversionError));

                var (inboundTotals, outboundTotals) = _Aggregate(effects);

                // RULE-N206 — إلغاء الخصم يعيد الكمية إلى **الدفعات التي أُخذت منها** عند الترحيل؛ غياب سجل
                // الاستهلاك (مستند رُحّل قبل تسجيله أو بيانات مزروعة) ⇒ رفض عربي قبل أي كتابة (اختيار الرفض
                // الآمن: الكميات المأخوذة من كل دفعة غير قابلة للاسترجاع بثقة، فلا يكسر الإلغاء الثابت الذهبي).
                if (outboundTotals.Count > 0)
                {
                    var consumptionCheck = MockStockLedger.ValidateConsumedBatches(existing.Id);
                    if (!consumptionCheck.IsSuccess)
                        return Task.FromResult(consumptionCheck);
                }

                // RULE-N167 + §2.7 — سحب ما سبق إضافته عند الترحيل لا يجعل الرصيد سالباً إن بيعت الكمية بعده؛
                // والتحقق **قبل** أي كتابة على الرصيد (لا حركة جزئية عند الرفض)، بنفس نص الرفض الموحّد.
                if (inboundTotals.Any(pair => pair.Value > MockStockLedger.RemainingQuantity(pair.Key, existing.WarehouseId)))
                    return Task.FromResult(Result.Failure(MockStockLedger.ShortageMessage));

                // RULE-N206 — إلغاء الزيادة يقرأ **دفعات المستند نفسها** بالـId (سجل الزيادات لهذا المستند):
                // غيابها أو استهلاك كميتها ⇒ رفض عربي قبل أي كتابة (يُغلق كل دفعة زيادة عند صفرها).
                var closeBatches = MockStockLedger.ReverseIncreaseBatches(existing.Id);
                if (!closeBatches.IsSuccess)
                    return Task.FromResult(closeBatches);

                // عكس الإشارة: ما خُصم عند الترحيل يعود +1، وما أُضيف يُسحب −1 (MockStockLedger وحده يكتب الرصيد).
                // consumesBatches: false — دفعة الزيادة أُغلقت للتوّ، فلو استهلك الخصم FIFO لخُصمت الكمية مرتين.
                var cancelMovementType = existing.AdjustmentType == OpeningType
                    ? InventoryTxType.OpeningBalance
                    : InventoryTxType.Adjustment;

                MockStockLedger.Apply(outboundTotals, +1, cancelMovementType, existing.WarehouseId, existing.AdjustmentNo);
                MockStockLedger.Apply(inboundTotals, -1, cancelMovementType, existing.WarehouseId, existing.AdjustmentNo,
                    consumeBatches: false);

                // RULE-N206 — إعادة الكمية التي خصمها الترحيل إلى **نفس الدفعات** المسجّلة في سجل المستند:
                // يبقى CurrentStock == SUM(QuantityRemaining) بعد الإلغاء، والدفعة المغلقة تُفتح تلقائياً.
                if (outboundTotals.Count > 0)
                {
                    var restoreBatches = MockStockLedger.RestoreConsumedBatches(existing.Id);
                    if (!restoreBatches.IsSuccess)
                        return Task.FromResult(restoreBatches);
                }
            }

            var index = MockInventoryData.Adjustments.IndexOf(existing);
            MockInventoryData.Adjustments[index] = existing with
            {
                Status = 3,
                StatusName = "ملغي",
                CancelledAt = DateTime.Now
            };
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure("تعذر إلغاء تسوية المخزون"));
        }
    }

    public Task<Result<InventoryAdjustmentDto>> AddLineAsync(int id, AddInventoryAdjustmentLineRequest request, CancellationToken ct = default)
    {
        try
        {
            var existing = MockInventoryData.Adjustments.FirstOrDefault(a => a.Id == id);
            if (existing is null)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("التسوية غير موجودة"));

            // G7-F1 (بند 1) — نظير InventoryAdjustmentService.AddLineAsync:153 لا سطر لتسوية ملغاة
            if (existing.Status == 3)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("لا يمكن إضافة سطر لتسوية ملغاة"));

            if (existing.Status != 1)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("لا يمكن إضافة أصناف لتسوية غير مسودة"));

            // RULE-N167 — الحقول السالبة ووحدة الصنف تُرفض قبل أي إضافة.
            if (request.ExpectedQuantity < 0m)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("الكمية المتوقعة لا يمكن أن تكون سالبة."));

            if (request.ActualQuantity < 0m)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("الكمية الفعلية لا يمكن أن تكون سالبة."));

            if (request.UnitCost < 0m)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("تكلفة الوحدة لا يمكن أن تكون سالبة."));

            if (request.ProductUnitId <= 0)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(ProductUnitMissingMessage));

            if (MockData.ProductUnits.FirstOrDefault(pu => pu.Id == request.ProductUnitId) is not { } productUnit)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(ProductUnitMissingMessage));

            // RULE-N167 + TASK-053 — كمية الحركة (الفرق الموقّع) لا تساوي صفراً؛ السالب نقص صالح.
            if (InventoryAdjustmentQuantity.SignedDelta(request.ExpectedQuantity, request.ActualQuantity) == 0m)
                return Task.FromResult(Result<InventoryAdjustmentDto>.Failure(ZeroDeltaMessage));

            var nextLineId = MockInventoryData.Adjustments
                .SelectMany(a => a.Lines ?? new List<InventoryAdjustmentLineDto>())
                .Select(l => l.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            var productId = productUnit?.ProductId ?? 0;
            var productName = MockData.Products.FirstOrDefault(p => p.Id == productId)?.Name;

            var line = new InventoryAdjustmentLineDto(
                Id: nextLineId,
                InventoryAdjustmentId: id,
                ProductUnitId: request.ProductUnitId,
                ProductUnitName: $"{productName} — {productUnit?.UnitName ?? "وحدة"}",
                ExpectedQuantity: request.ExpectedQuantity,
                ActualQuantity: request.ActualQuantity,
                UnitCost: request.UnitCost,
                ExpiryDate: request.ExpiryDate,
                ProductId: productId);
            // ملاحظة: ProductName / UnitName غير موجودين في العقد — الاسم المركّب في ProductUnitName (RULE-N167).

            var lines = existing.Lines is { Count: > 0 }
                ? new List<InventoryAdjustmentLineDto>(existing.Lines) { line }
                : new List<InventoryAdjustmentLineDto> { line };

            var index = MockInventoryData.Adjustments.IndexOf(existing);
            MockInventoryData.Adjustments[index] = existing with { Lines = lines };

            return Task.FromResult(Result<InventoryAdjustmentDto>.Success(MockInventoryData.Adjustments[index]));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<InventoryAdjustmentDto>.Failure("تعذر إضافة صنف إلى تسوية المخزون"));
        }
    }

    /// <summary>
    /// سطر تسوية محوَّل إلى الوحدة الأساسية — البيت الواحد للتحويل (<c>RULE-N207</c> / <c>BR-200</c>):
    /// <c>SignedBaseQuantity = round(الكمية الفعّالة × Factor, 3)</c> بإشارتها (+ زيادة / − نقص)،
    /// و<c>BaseUnitCost = round(UnitCost ÷ Factor, 2)</c>. <c>Factor</c> من وحدة السطر نفسها
    /// (<c>ProductUnitId</c> ← <c>MockData.ProductUnits.ConversionFactor</c>) لا من ثابت مخمَّن.
    /// </summary>
    private readonly record struct _BaseLineEffect(
        int ProductId,
        decimal SignedBaseQuantity,
        decimal BaseUnitCost,
        DateOnly? ExpiryDate);

    /// <summary>
    /// <c>RULE-N207</c> — يحوّل كل بنود التسوية إلى الوحدة الأساسية <b>قبل</b> أي كتابة، ويجمع بنود المستند
    /// في قائمة واحدة يستهلكها <c>PostAsync</c> و<c>CancelAsync</c> (لا تحويل ثانٍ في أي منهما — <c>RULE-N172</c>).
    /// وحدة بند غير موجودة ترفض كل شيء برسالة عربية بلا كتابة، ومعامل <c>&lt;= 0</c> يوقف كل شيء برسالة عربية بلا كتابة.
    /// </summary>
    private static bool _TryBuildBaseEffects(
        InventoryAdjustmentDto adjustment,
        out List<_BaseLineEffect> effects,
        out string error)
    {
        effects = new List<_BaseLineEffect>();
        error = string.Empty;

        foreach (var line in adjustment.Lines ?? new List<InventoryAdjustmentLineDto>())
        {
            var productUnit = MockData.ProductUnits.FirstOrDefault(pu => pu.Id == line.ProductUnitId);
            if (productUnit is null)
            {
                error = ProductUnitMissingMessage;
                return false;
            }

            decimal factor = productUnit.ConversionFactor;
            if (factor <= 0m)
            {
                error = InvalidFactorMessage;
                return false;
            }

            // TASK-053 (RULE-N169): البيت الواحد للفرق الموقّع — موجب = زيادة، سالب = نقص، صفر = لا حركة
            decimal signedInput = InventoryAdjustmentQuantity.SignedDelta(line.ExpectedQuantity, line.ActualQuantity);

            effects.Add(new _BaseLineEffect(
                ProductId: productUnit.ProductId,
                SignedBaseQuantity: Math.Round(signedInput * factor, 3, MidpointRounding.AwayFromZero),
                BaseUnitCost: Math.Round(line.UnitCost / factor, 2, MidpointRounding.AwayFromZero),
                ExpiryDate: line.ExpiryDate.ToDateOnlyOrNull()));
        }

        return true;
    }

    /// <summary>
    /// <c>RULE-N217</c> — حكم مسار <b>الزيادة</b> وحده لكل الأنواع حين يكون الفرق الموقّع موجباً (<c>delta &gt; 0</c>):
    /// الصنف يُقرأ من <see cref="MockData.Products"/> بمعرّفه الحقيقي (لا باسم السطر)، ويُرفض الترحيل برسالة
    /// عربية مطابقة لرسالة BLL (<c>InventoryAdjustmentService.EnsureExpiryForIncreaseAsync</c>) عندما
    /// <c>TrackExpiry = true</c> بلا تاريخ انتهاء. مسارات النقص و«لا ينتهي» لا تُرفض. الحكم **قبل أي كتابة**
    /// على الرصيد أو الدفعات فلا حركة جزئية عند الرفض.
    /// </summary>
    private static bool _TryValidateIncreaseExpiry(
        IReadOnlyList<_BaseLineEffect> effects,
        out string error)
    {
        error = string.Empty;

        foreach (var effect in effects)
        {
            if (effect.SignedBaseQuantity <= 0m || effect.ExpiryDate != null)
                continue;

            var product = MockData.Products.FirstOrDefault(p => p.Id == effect.ProductId);
            if (product is not { TrackExpiry: true })
                continue;

            error = $"تاريخ انتهاء الصلاحية مطلوب للصنف «{product.Name}» — الصنف مسجّل أنه ينتهي";
            return false;
        }

        return true;
    }

    /// <summary>
    /// <c>RULE-N207</c> — تجميع أثر التسوية لكل صنف قبل أي كتابة (كتابة واحدة لكل صنف): قاموس «داخل» (زيادة)
    /// وقاموس «خارج» (نقص) بالوحدة الأساسية. والتجميع عبر
    /// <see cref="MockStockLedger.QuantitiesByProduct"/> — لا تجميع ثانٍ هنا (<c>RULE-N169</c>).
    /// </summary>
    private static (Dictionary<int, decimal> Inbound, Dictionary<int, decimal> Outbound) _Aggregate(
        IReadOnlyList<_BaseLineEffect> effects)
    {
        var inbound = new List<(int ProductId, decimal Quantity)>();
        var outbound = new List<(int ProductId, decimal Quantity)>();

        foreach (var effect in effects)
        {
            if (effect.SignedBaseQuantity > 0m)
                inbound.Add((effect.ProductId, effect.SignedBaseQuantity));
            else if (effect.SignedBaseQuantity < 0m)
                outbound.Add((effect.ProductId, -effect.SignedBaseQuantity));
        }

        return (MockStockLedger.QuantitiesByProduct(inbound), MockStockLedger.QuantitiesByProduct(outbound));
    }

    /// <summary>
    /// <c>RULE-N206</c> — دفعة لكل سطر زيادة بالوحدة الأساسية، بلا رقم دفعة نصي: معرّف الدفعة
    /// (<c>Id</c> من <see cref="MockStockLedger.RecordIncreaseBatches"/>) هو مرجعها ويُسجَّل للمستند
    /// فيُقرأ به عند الإلغاء بلا تخمين (<see cref="MockStockLedger.RecordIncreaseBatchesForDocument"/>).
    /// </summary>
    private static List<MockStockLedger.InboundBatch> _InboundBatchesOf(
        IReadOnlyList<_BaseLineEffect> effects,
        short warehouseId)
    {
        var batches = new List<MockStockLedger.InboundBatch>();

        foreach (var effect in effects)
        {
            if (effect.SignedBaseQuantity <= 0m)
                continue;

            batches.Add(new MockStockLedger.InboundBatch(
                ProductId: effect.ProductId,
                WarehouseId: warehouseId,
                BaseQuantity: effect.SignedBaseQuantity,
                BaseUnitCost: effect.BaseUnitCost,
                ExpiryDate: effect.ExpiryDate));
        }

        return batches;
    }
}
