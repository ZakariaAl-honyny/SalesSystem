using System.Globalization;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// <b>بيت واحد لأثر المخزون في وضع التجربة (RULE-N169 / RULE-N172):</b> تُستهلك من
/// فاتورة البيع · فاتورة الشراء · مرتجع البيع · مرتجع الشراء (وتسويات المخزون) — ولا تُنسخ نسخة ثانية في أي منها.
/// <para>
/// <b>الثابت الملزم (RULE-N167):</b> رصيد بيانات التجربة يعكس المستندات
/// <b>المرحّلة وغير الملغاة</b> فقط — الحفظ/التعديل كمسودة لا يحرّك رصيداً،
/// والحركة تقع مرة واحدة عند الترحيل، وتُعكس مرة واحدة عند إلغاء مستند مرحّل.
/// </para>
/// <para>
/// <b>كل تغيير رصيد يُسجَّل حركة (AGENTS.md §2.7):</b> <see cref="Apply"/> لم يبقَ يكتب
/// <c>CurrentStock</c> وحده — يُلحق سطر حركة في <see cref="MockInventoryData.Movements"/>
/// فتُرى ترحيلات المالك نفسها في شاشة حركات المخزون (<c>frmListInventoryTransactions</c>).
/// ترتيب الكتابة مقصود: <b>الحركة أولاً ثم الرصيد</b> — فلا يبقى رصيد تغيّر بلا سطر حركة.
/// </para>
/// <para>
/// <b>الدفعات في مسارات الترحيل (RULE-N167):</b> هذا الصنف هو البيت الواحد لدفعات المستندات في
/// <b>مسار التسويات/الرصيد الافتتاحي</b>: كل خصم يستهلك
/// <see cref="MockInventoryData.Batches"/> للصنف في المخزن نفسه وفق <see cref="FefoFifoOrder"/>
/// — FEFO إذا وُجد <c>ExpiryDate</c> (الأقرب انتهاءً أولاً ثم <c>Id</c>)، وإلا FIFO بـ<c>Id</c>
/// (<c>RULE-N210</c>) — (<c>QuantityRemaining -= المأخوذ</c>، بدون سالب)، وكل زيادة في هذا المسار تُنشئ دفعاتها عبر
/// <see cref="RecordIncreaseBatches"/> (دفعة لكل سطر زيادة، بالوحدة الأساسية) ويُغلقها الإلغاء عبر
/// <see cref="ReverseIncreaseBatches"/> من الدفعة نفسها لا بـFEFO/FIFO (<c>RULE-N206</c>).
/// </para>
/// <para>
/// <b>ليس البيت الوحيد لكل إنشاء دفعة في المحاكاة:</b> شاشة دفعات المخزون اليدوية
/// (<c>MockInventoryBatchDesktopService</c>) تُضيف دفعاتها مباشرة،
/// وفاتورة الشراء (<c>MockPurchaseInvoiceDesktopService.PostAsync</c>) تُنشئ دفعاتها عبر
/// <see cref="RecordIncreaseBatches"/> بتاريخ سطرها (<c>RULE-N217</c>) — فلا يُفهم من هذا الصنف أنه يعالج كل زيادة مستندية.
/// </para>
/// <para>
/// في <b>مسارات الترحيل</b> هذا الصنف هو الموضع الوحيد الذي يكتب <c>MockData.Products.CurrentStock</c>
/// ويستهلك/يُنشئ دفعاتها معاً (RULE-N171)؛ أما شاشة الدفعات اليدوية فتُدير دفعاتها مباشرة.
/// </para>
/// </summary>
internal static class MockStockLedger
{
    /// <summary>نص رفض نقص المخزون — مصدر واحد لكل الخدمات التي تحرّك الرصيد (نفس نص رفض BLL في المرحلة ب).</summary>
    internal const string ShortageMessage = "الكمية المطلوبة أكبر من المتاح في المخزن";

    /// <summary>نص رفض إلغاء زيادة بلا دفعة أصلية (نفس نص <c>InventoryAdjustmentService.ReverseIncreaseAsync</c>).</summary>
    internal const string MissingBatchMessage = "الدفعة الأصلية لهذا المستند غير موجودة — لا يمكن إلغاؤه بأمان";

    /// <summary>نص رفض إلغاء زيادة سبق استهلاك كميتها من الدفعة نفسها (نفس رسالة BLL عند فشل <c>batch.Deduct</c>).</summary>
    internal const string ConsumedBatchMessage = "لا يمكن إلغاء المستند بعد استهلاك كميته من المخزون";

    /// <summary>نص رفض إلغاء مستند خصم رُحّل بلا سجل استهلاك دفعات (لا يمكن إعادة الكمية إلى دفعاتها بأمان — <c>RULE-N206</c>).</summary>
    internal const string MissingConsumptionRecordMessage = "لا يمكن إلغاء المستند — سجل استهلاك دفعاته غير متوفر لإعادة الكمية إلى المخزون";

    /// <summary>
    /// بند زيادة واحد محوَّل إلى الوحدة الأساسية — مدخل <see cref="RecordIncreaseBatches"/> و
    /// <see cref="RecordIncreaseBatchesForDocument"/>: دفعة لكل سطر زيادة، و«رقم الدفعة» هو معرّفها
    /// الرقمي <c>Id</c> (1, 2, 3…) الذي يُسنده <see cref="NextBatchId"/> — لا حقل نصي لرقم الدفعة
    /// (<c>RULE-N206</c>/<c>RULE-N207</c>).
    /// وحقل <c>ExpiryDate</c> هو تاريخ انتهاء الدفعة المولَّدة من سطر المستند (<c>RULE-N217</c>):
    /// <c>null</c> لصنف «لا ينتهي» أو حين لا يُدخل المستخدم تاريخاً.
    /// </summary>
    internal readonly record struct InboundBatch(
        int ProductId,
        short WarehouseId,
        decimal BaseQuantity,
        decimal BaseUnitCost,
        DateOnly? ExpiryDate = null);

    /// <summary>
    /// كمية أُخذت من دفعة واحدة عند خصم مستند (<c>RULE-N206</c>) — مدخل سجل الاستهلاك الذي
    /// يُعيده الإلغاء إلى <b>الدفعة نفسها</b> عبر <see cref="RestoreConsumedBatches"/>.
    /// </summary>
    internal readonly record struct ConsumedBatch(int BatchId, decimal Quantity);

    /// <summary>
    /// <b>سجل استهلاك الدفعات لكل مستند خصم (<c>RULE-N206</c>):</b> معرّف المستند ← الدفعات التي
    /// خُصمت منها الكمية عند الترحيل (FEFO/FIFO وفق <c>RULE-N210</c>). يعيش هنا في البيت الواحد فيقرأه الإلغاء بلا تخمين،
    /// فتُعاد الكمية إلى كل دفعة أُخذت منها ويبقى <c>CurrentStock == SUM(QuantityRemaining)</c>.
    /// </summary>
    private static readonly Dictionary<int, List<ConsumedBatch>> _consumedBatchesByDocument = new();

    /// <summary>
    /// <b>سجل دفعات الزيادة لكل مستند (<c>RULE-N206</c>):</b> معرّف المستند ← الدفعات التي أنشأتها زيادةُه
    /// (<c>BatchId</c> = <c>InventoryBatches.Id</c> + الكمية) — يعيش هنا في البيت الواحد فيقرأه الإلغاء
    /// بالـ<c>Id</c> مباشرة (<see cref="ReverseIncreaseBatches(int)"/>) بلا تخمين نصي.
    /// </summary>
    private static readonly Dictionary<int, List<ConsumedBatch>> _increaseBatchesByDocument = new();

    /// <summary>
    /// بذرة سجل زيادات التسوية المزروعة المرحّلة (تسوية <c>Id = 1</c> — ADJ-2026-001):
    /// دفعة السكر المزروعة <c>Id = 7</c> بكمية <c>3</c> — ليعمل إلغاء التسوية المزروعة بنفس مسار الإلغاء العادي.
    /// </summary>
    static MockStockLedger()
    {
        _increaseBatchesByDocument[1] = new List<ConsumedBatch> { new(7, 3m) };
    }

    /// <summary>اسم مستخدم بيانات التجربة الذي تُنسب إليه الحركات المولَّدة (مطابق للمستخدم المزروع في الحركات الأولى).</summary>
    private const string MockUserName = "مدير النظام";

    /// <summary>مجاميع الكميات لكل صنف من سطور مستند (يجمع السطور المتكررة لنفس الصنف).</summary>
    internal static Dictionary<int, decimal> QuantitiesByProduct(IEnumerable<(int ProductId, decimal Quantity)> lines)
    {
        var result = new Dictionary<int, decimal>();
        foreach (var line in lines)
            result[line.ProductId] = (result.TryGetValue(line.ProductId, out var qty) ? qty : 0m) + line.Quantity;

        return result;
    }

    /// <summary>
    /// هل يكفي الرصيد لكل الأصناف المطلوبة؟ يُستدعى **قبل** أي خصم حتى لا تحدث حركة جزئية.
    /// صنف بلا رصيد في بيانات التجربة لا يُقارن (لا رصيد معروف له).
    /// </summary>
    internal static bool HasSufficientStock(IReadOnlyDictionary<int, decimal> quantities)
    {
        foreach (var (productId, quantity) in quantities)
        {
            if (quantity <= 0m)
                continue;

            var product = MockData.Products.FirstOrDefault(p => p.Id == productId);
            if (product is null)
                continue;

            if (quantity > product.CurrentStock)
                return false;
        }

        return true;
    }

    /// <summary>
    /// الرصيد المتبقي للصنف في مخزن واحد = مجموع <c>QuantityRemaining</c> لدفعاته في المخزن نفسه
    /// (<c>RULE-N206</c>) — البيت الواحد لقراءة الرصيد المخزني في وضع التجربة (<c>RULE-N169</c>/<c>RULE-N172</c>).
    /// </summary>
    internal static decimal RemainingQuantity(int productId, short warehouseId)
        => MockInventoryData.Batches
            .Where(b => b.ProductId == productId && b.WarehouseId == warehouseId)
            .Sum(b => b.QuantityRemaining);

    /// <summary>
    /// يطبّق الأثر على الأرصدة دفعة واحدة، ويسجّل **حركة مخزون لكل صنف تغيّر رصيده فعلاً**:
    /// <c>direction = -1</c> خصم (بيع · مرتجع شراء) و<c>+1</c> إضافة (شراء · مرتجع بيع).
    /// </summary>
    /// <param name="quantities">مجموع الكمية لكل صنف (من <see cref="QuantitiesByProduct"/>).</param>
    /// <param name="direction">اتجاه الأثر: <c>-1</c> خارج · <c>+1</c> داخل.</param>
    /// <param name="type">
    /// نوع الحركة الواقعي — كل مستدعٍ يمرّر نوع مستنده الحقيقي
    /// (<see cref="InventoryTransactionType.Sale"/> · <see cref="InventoryTransactionType.Purchase"/> ·
    /// المرتجعان · <see cref="InventoryTransactionType.Adjustment"/>). والافتراضي
    /// <see cref="InventoryTransactionType.Adjustment"/> باقٍ للاستدعاء القديم بلا سياق فقط.
    /// </param>
    /// <param name="warehouseId">المخزن — <c>0</c> يعني: المخزن النشط الأول.</param>
    /// <param name="reference">رقم المستند المرجعي: يُحفظ نصاً في البيان، وكمعرّف رقمي إن كان رقماً.</param>
    /// <param name="date">تاريخ الحركة — الافتراضي «الآن».</param>
    /// <param name="consumeBatches">
    /// هل يستهلك الخصم دفعات الصنف (FEFO/FIFO وفق <c>RULE-N210</c>)؟ الافتراضي <c>true</c>. يُمرَّر <c>false</c> حين تكون الدفعة
    /// المستهدفة **معروفة** لصاحب المستند (إلغاء زيادة) فيتولاها <see cref="ReverseIncreaseBatches"/>
    /// — فلا تُخصم الكمية مرتين من مجموع الدفعات (كسر الثابت الذهبي <c>RULE-N206</c>).
    /// </param>
    internal static void Apply(
        IReadOnlyDictionary<int, decimal> quantities,
        int direction,
        InventoryTransactionType type = InventoryTransactionType.Adjustment,
        short warehouseId = 0,
        string? reference = null,
        DateTime? date = null,
        bool consumeBatches = true)
        => _ = ApplyCore(quantities, direction, type, warehouseId, reference, date, consumeBatches);

    /// <summary>
    /// يطبّق أثر الخصم على الرصيد والدفعات (نفس <see cref="Apply"/> بدقة) و<b>يسجّل</b> الدفعات
    /// التي استُهلكت بـFEFO/FIFO لهذا المستند في <see cref="_consumedBatchesByDocument"/> — فيُعيد الإلغاء
    /// الكمية إلى <b>دفعاتها نفسها</b> عبر <see cref="RestoreConsumedBatches"/> (<c>RULE-N206</c>).
    /// </summary>
    internal static void ApplyAndRecordConsumption(
        int documentId,
        IReadOnlyDictionary<int, decimal> quantities,
        int direction,
        InventoryTransactionType type,
        short warehouseId,
        string? reference,
        DateTime? date = null)
    {
        var consumed = ApplyCore(quantities, direction, type, warehouseId, reference, date, consumeBatches: true);
        _consumedBatchesByDocument[documentId] = consumed;
    }

    /// <summary>جوهر <see cref="Apply"/> — يُعيد الدفعات التي استُهلكت حتى يسجّلها المستدعي أو تُتجاهل.</summary>
    private static List<ConsumedBatch> ApplyCore(
        IReadOnlyDictionary<int, decimal> quantities,
        int direction,
        InventoryTransactionType type,
        short warehouseId,
        string? reference,
        DateTime? date,
        bool consumeBatches)
    {
        var consumed = new List<ConsumedBatch>();
        if (quantities is null || quantities.Count == 0)
            return consumed;

        short resolvedWarehouseId = ResolveWarehouseId(warehouseId);
        string? warehouseName = MockData.Warehouses.FirstOrDefault(w => w.Id == resolvedWarehouseId)?.Name;
        DateTime movedAt = date ?? DateTime.Now;

        foreach (var (productId, quantity) in quantities)
        {
            decimal change = direction * quantity;
            if (change == 0m)
                continue;

            var product = MockData.Products.FirstOrDefault(p => p.Id == productId);
            if (product is null)
                continue; // لا رصيد في بيانات التجربة لهذا الصنف

            decimal newBalance = product.CurrentStock + change;

            // الحركة أولاً ثم الرصيد: لو تعثّر السطر لا يكون الرصيد قد تحرّك (§2.7)
            AppendMovement(product, change, newBalance, type, resolvedWarehouseId, warehouseName, reference, movedAt);

            // الدفعات تشيخ مع الرصيد: الخصم يستهلك الدفعات بـFEFO/FIFO (RULE-N210)، والإضافة **لا** تنشئ دفعة هنا
            // (إنشاء دفعة الزيادة شأن <see cref="RecordIncreaseBatches"/> في مستندها — RULE-N167).
            if (change < 0m && consumeBatches)
                consumed.AddRange(ConsumeBatches(productId, resolvedWarehouseId, -change));

            var index = MockData.Products.IndexOf(product);
            MockData.Products[index] = product with { CurrentStock = newBalance };
        }

        return consumed;
    }

    /// <summary>
    /// يُنشئ <b>دفعة لكل سطر زيادة</b> بالوحدة الأساسية (<c>RULE-N206</c>/<c>RULE-N207</c>): الكمية
    /// <c>QuantityReceived = QuantityRemaining = BaseQuantity</c> والتكلفة <c>UnitCost = BaseUnitCost</c>،
    /// و«رقم الدفعة» هو معرّفها الرقمي <c>Id</c> من <see cref="NextBatchId"/>. يُعيد الدفعات المنشأة.
    /// <para>
    /// <b>بيت واحد لكتابة دفعات مسار الترحيل (التسويات/الرصيد الافتتاحي) (<c>RULE-N171</c>):</b>
    /// خدمة هذا المسار <see cref="MockInventoryAdjustmentDesktopService"/> لا تُضيف دفعةً بنفسها — تُنشئها
    /// هنا (عبر <see cref="RecordIncreaseBatchesForDocument"/>) وتستهلكها عبر <see cref="ConsumeBatches"/>
    /// وتُغلقها عبر <see cref="ReverseIncreaseBatches(int)"/>.
    /// (شاشة الدفعات اليدوية <c>MockInventoryBatchDesktopService</c> تُضيف دفعاتها مباشرة، ودفعات الشراء
    /// تُنشأ من <c>MockPurchaseInvoiceDesktopService.PostAsync</c> عبر هذا الموضع نفسه — <c>RULE-N217</c>.)
    /// </para>
    /// </summary>
    internal static List<InventoryBatchDto> RecordIncreaseBatches(IReadOnlyList<InboundBatch>? batches)
    {
        var created = new List<InventoryBatchDto>();
        if (batches is null || batches.Count == 0)
            return created;

        foreach (var item in batches)
        {
            if (item.BaseQuantity <= 0m)
                continue;

            var product = MockData.Products.FirstOrDefault(p => p.Id == item.ProductId);
            var warehouseName = MockData.Warehouses.FirstOrDefault(w => w.Id == item.WarehouseId)?.Name;

            var batch = new InventoryBatchDto(
                Id: NextBatchId(),
                ProductId: item.ProductId,
                ProductName: product?.Name,
                PurchaseInvoiceId: null,
                PurchaseInvoiceLineId: null,
                WarehouseId: item.WarehouseId,
                WarehouseName: warehouseName,
                QuantityReceived: item.BaseQuantity,
                QuantityRemaining: item.BaseQuantity,
                UnitCost: item.BaseUnitCost,
                ExpiryDate: item.ExpiryDate);

            MockInventoryData.Batches.Add(batch);
            created.Add(batch);
        }

        return created;
    }

    /// <summary>
    /// ينشئ دفعات زيادة المستند (<see cref="RecordIncreaseBatches"/>) <b>ويسجّل معرّفاتها</b> في
    /// <see cref="_increaseBatchesByDocument"/> — فيُغلقها الإلغاء بالـ<c>Id</c> مباشرة (<see cref="ReverseIncreaseBatches(int)"/>).
    /// </summary>
    internal static void RecordIncreaseBatchesForDocument(int documentId, IReadOnlyList<InboundBatch>? batches)
    {
        var created = RecordIncreaseBatches(batches);
        _increaseBatchesByDocument[documentId] = created
            .Select(b => new ConsumedBatch(b.Id, b.QuantityReceived))
            .ToList();
    }

    /// <summary>
    /// يعكس زيادات المستند <b>من دفعاته هو بالـ<c>Id</c></b> (<c>RULE-N206</c> عكسياً — مطابق لـ<c>ReverseIncreaseAsync</c>):
    /// يُقرأ سجل <see cref="_increaseBatchesByDocument"/> للمستند وتُخصم الكمية من كل دفعة سُجّلت فيه (فتُغلق عند الصفر)
    /// — <b>لا FEFO ولا FIFO</b>، فلا يُخصم من دفعة سطر آخر. مستند بلا سجل زيادات ⇒ لا شيء يُعكس (نجاح).
    /// <para>
    /// <b>لا كتابة جزئية (<c>RULE-N167</c>):</b> يُتحقق من <b>كل</b> الدفعات أولاً — غياب دفعة ⇒
    /// <see cref="MissingBatchMessage"/>، وكمية متبقية أقل من المسحوبة ⇒ <see cref="ConsumedBatchMessage"/>.
    /// </para>
    /// </summary>
    internal static Result ReverseIncreaseBatches(int documentId)
    {
        if (!_increaseBatchesByDocument.TryGetValue(documentId, out var batches) || batches.Count == 0)
            return Result.Success();

        foreach (var item in batches)
        {
            var batch = MockInventoryData.Batches.FirstOrDefault(b => b.Id == item.BatchId);
            if (batch is null)
                return Result.Failure(MissingBatchMessage);

            if (batch.QuantityRemaining + 0.0001m < item.Quantity)
                return Result.Failure(ConsumedBatchMessage);
        }

        foreach (var item in batches)
        {
            var batch = MockInventoryData.Batches.First(b => b.Id == item.BatchId);
            decimal remaining = batch.QuantityRemaining - item.Quantity;

            MockInventoryData.Batches[MockInventoryData.Batches.IndexOf(batch)] =
                batch with { QuantityRemaining = remaining < 0m ? 0m : remaining };
        }

        return Result.Success();
    }

    /// <summary>
    /// يستهلك <paramref name="quantity"/> من دفعات (الصنف، المخزن) وفق <see cref="FefoFifoOrder"/>:
    /// FEFO إذا وُجد <c>ExpiryDate</c> (الأقرب انتهاءً أولاً، والدفعات بلا تاريخ آخراً) ثم <c>Id</c>،
    /// وإلا FIFO بـ<c>Id</c> (<c>RULE-N210</c>).
    /// <para>
    /// القواعد الملزمة: <c>QuantityRemaining -= المأخوذ</c> لكل دفعة بالترتيب، والتوقف عند
    /// انتهاء الكمية المطلوبة، و<b>لا سالب أبداً</b> (الدفعة المنتهية تبقى <c>0</c> ولا تُحذف).
    /// </para>
    /// <para>
    /// إن نفدت كل الدفعات وبقيت كمية غير مُخصَّصة (صنف بلا دفعات مثل السكر، أو رصيده الأكبر في
    /// مخزن آخر) فلا يُرفض شيء هنا: الحارس الملزم للرصيد هو
    /// <see cref="HasSufficientStock"/> قبل النداء، ورصيد المحاكاة على مستوى الصنف لا المخزن.
    /// </para>
    /// </summary>
    private static List<ConsumedBatch> ConsumeBatches(int productId, short warehouseId, decimal quantity)
    {
        var consumed = new List<ConsumedBatch>();
        decimal remaining = quantity;
        if (remaining <= 0m)
            return consumed;

        var (_, batches) = FefoFifoOrder.OrderForDispatch(
            MockInventoryData.Batches.Where(b => b.ProductId == productId
                                                && b.QuantityRemaining > 0m
                                                && (warehouseId <= 0 || b.WarehouseId == warehouseId)),
            b => b.ExpiryDate,
            b => b.Id);

        foreach (var batch in batches)
        {
            if (remaining <= 0m)
                break;

            decimal taken = Math.Min(batch.QuantityRemaining, remaining);
            if (taken <= 0m)
                continue;

            int index = MockInventoryData.Batches.IndexOf(batch);
            MockInventoryData.Batches[index] = batch with { QuantityRemaining = batch.QuantityRemaining - taken };
            consumed.Add(new ConsumedBatch(batch.Id, taken));
            remaining -= taken;
        }

        return consumed;
    }

    /// <summary>
    /// يتحقق <b>بلا كتابة</b> أن للمستند سجل استهلاك دفعات وأن كل دفعة في السجل لا تزال موجودة
    /// — يُستدعى قبل أي كتابة عند الإلغاء فلا حركة جزئية عند الرفض (<c>RULE-N167</c>، <c>RULE-N206</c>).
    /// </summary>
    internal static Result ValidateConsumedBatches(int documentId)
    {
        if (!_consumedBatchesByDocument.TryGetValue(documentId, out var consumed))
            return Result.Failure(MissingConsumptionRecordMessage);

        foreach (var item in consumed)
        {
            if (!MockInventoryData.Batches.Any(b => b.Id == item.BatchId))
                return Result.Failure(MissingBatchMessage);
        }

        return Result.Success();
    }

    /// <summary>
    /// <c>RULE-N206</c> — يعيد الكمية التي خصمها المستند إلى <b>كل دفعة أُخذت منها</b>
    /// (<c>QuantityRemaining += qty</c>) بعد التحقق أولاً؛ والدفعة التي أُغلقت عند صفرها تُفتح
    /// تلقائياً لأن الإغلاق في بيانات التجربة مشتق من <c>QuantityRemaining &lt;= 0</c>.
    /// </summary>
    internal static Result RestoreConsumedBatches(int documentId)
    {
        var validation = ValidateConsumedBatches(documentId);
        if (!validation.IsSuccess)
            return validation;

        foreach (var item in _consumedBatchesByDocument[documentId])
        {
            var batch = MockInventoryData.Batches.First(b => b.Id == item.BatchId);
            int index = MockInventoryData.Batches.IndexOf(batch);
            MockInventoryData.Batches[index] = batch with { QuantityRemaining = batch.QuantityRemaining + item.Quantity };
        }

        return Result.Success();
    }

    /// <summary>
    /// يُسجّل حركة واحدة بسطر واحد لصنف تغيّر رصيده — كل حقول
    /// <see cref="InventoryTransactionDto"/> و<see cref="InventoryTransactionLineDto"/> معبَّأة من بيانات التجربة.
    /// </summary>
    private static void AppendMovement(
        ProductDto product,
        decimal change,
        decimal newBalance,
        InventoryTransactionType type,
        short warehouseId,
        string? warehouseName,
        string? reference,
        DateTime movedAt)
    {
        // الوحدة الأساسية للصنف هي وحدة الحركة — ونفس الترتيب الذي تتبعه شاشات المخزون عند قراءة الوحدة
        var unit = MockData.ProductUnits.FirstOrDefault(u => u.ProductId == product.Id && u.IsBaseUnit)
                   ?? MockData.ProductUnits.FirstOrDefault(u => u.ProductId == product.Id);

        int movementId = NextMovementId();

        var line = new InventoryTransactionLineDto(
            Id: NextLineId(),
            InventoryTransactionId: movementId,
            ProductUnitId: unit?.Id ?? 0,
            ProductUnitName: unit?.UnitName,
            Quantity: SignedQuantity(change, type),
            UnitCost: unit?.CostPrice ?? 0m,
            ExpiryDate: null,
            WarehouseId: warehouseId);

        var movement = new InventoryTransactionDto(
            Id: movementId,
            TransactionNo: NextTransactionNo(),
            MovementType: (byte)type,
            WarehouseId: warehouseId,
            WarehouseName: warehouseName,
            ReferenceId: ParseReferenceId(reference),
            ReferenceType: ReferenceTypeOf(type),
            Notes: BuildNotes(product.Name, change, newBalance, reference),
            CreatedAt: movedAt,
            CreatedByUserName: MockUserName,
            Lines: new List<InventoryTransactionLineDto> { line });

        MockInventoryData.Movements.Add(movement);
    }

    /// <summary>المخزن المطلوب، أو المخزن النشط الأول حين لا يمرّر المستدعي مخزناً (<c>0</c>).</summary>
    private static short ResolveWarehouseId(short warehouseId)
    {
        if (warehouseId > 0)
            return warehouseId;

        var fallback = MockData.Warehouses.FirstOrDefault(w => w.IsActive) ?? MockData.Warehouses.FirstOrDefault();
        return fallback?.Id ?? (short)0;
    }

    /// <summary>
    /// إشارة الكمية في سطر الحركة — بنفس اصطلاح بيانات التجربة المزروعة: التسوية
    /// تُحفظ بإشارتها (خصم = سالب، كما في الحركتين <c>000008</c>/<c>000014</c>)، وبقية الأنواع
    /// موجبة لأن الاتجاه يقرأه المستخدم من نوع الحركة (كما في حركات البيع المزروعة).
    /// </summary>
    private static decimal SignedQuantity(decimal change, InventoryTransactionType type)
        => KeepsSignedQuantity(type) ? change : Math.Abs(change);

    /// <summary>
    /// هل نوع الحركة يحفظ إشارة الكمية بنفسه؟ (نوعا <see cref="InventoryTransactionType.Adjustment"/> و<see cref="InventoryTransactionType.Count"/> فقط)
    /// <para>
    /// <b>بيت واحد لقراءة الاتجاه (RULE-N169 / RULE-N171):</b> تُستهلك هنا وفي مولّد حركات
    /// التقارير — فلا تُكتب خريطة «نوع ← اتجاه» مرة ثانية في أي ملف.
    /// </para>
    /// </summary>
    internal static bool KeepsSignedQuantity(InventoryTransactionType type)
        => type is InventoryTransactionType.Adjustment or InventoryTransactionType.Count;

    /// <summary>هل الحركة تُخرج بضاعة من المخزن؟ (تُستخدم لاستنتاج الإشارة حين يحمل النوع اتجاهه).</summary>
    internal static bool IsOutbound(InventoryTransactionType type)
        => type is InventoryTransactionType.Sale
                or InventoryTransactionType.PurchaseReturn
                or InventoryTransactionType.TransferOut
                or InventoryTransactionType.Damage
                or InventoryTransactionType.InternalIssue;

    /// <summary>
    /// التغيّر الموقّع لسطر حركة <b>مخزَّن</b>: يحفظ الإشارة للتسوية/العدّ، ويستنتجها من نوع
    /// الحركة لبقية الأنواع (هذا هو عكس <see cref="SignedQuantity"/> تماماً).
    /// </summary>
    internal static decimal SignedChangeOf(decimal storedQuantity, InventoryTransactionType type)
    {
        if (KeepsSignedQuantity(type))
            return storedQuantity;

        return IsOutbound(type) ? -Math.Abs(storedQuantity) : Math.Abs(storedQuantity);
    }

    /// <summary>نوع المستند المرجعي المكافئ لنوع الحركة — القراءة من تعداد النظام الواحد <see cref="InventoryReferenceType"/>.</summary>
    private static byte? ReferenceTypeOf(InventoryTransactionType type) => type switch
    {
        InventoryTransactionType.Purchase => (byte)InventoryReferenceType.PurchaseInvoice,
        InventoryTransactionType.Sale => (byte)InventoryReferenceType.SalesInvoice,
        InventoryTransactionType.PurchaseReturn => (byte)InventoryReferenceType.PurchaseReturn,
        InventoryTransactionType.SaleReturn => (byte)InventoryReferenceType.SalesReturn,
        InventoryTransactionType.TransferOut or InventoryTransactionType.TransferIn => (byte)InventoryReferenceType.Transfer,
        InventoryTransactionType.Count => (byte)InventoryReferenceType.Count,
        InventoryTransactionType.Adjustment => (byte)InventoryReferenceType.Adjustment,
        InventoryTransactionType.OpeningBalance => (byte)InventoryReferenceType.Adjustment,
        _ => null
    };

    /// <summary>المعرّف الرقمي للمستند من رقمه النصي — والنص يبقى كاملاً في البيان.</summary>
    private static int? ParseReferenceId(string? reference)
        => int.TryParse(reference?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var id)
            ? id
            : null;

    /// <summary>بيان الحركة: الصنف والاتجاه والرصيد الناتج ورقم المستند — بأرقام التنسيق الحيّة من <see cref="clsFormat"/>.</summary>
    private static string BuildNotes(string productName, decimal change, decimal newBalance, string? reference)
    {
        string directionText = change > 0m ? "إضافة" : "خصم";
        string referenceText = string.IsNullOrWhiteSpace(reference) ? string.Empty : $" · المستند {reference.Trim()}";

        return $"{productName} — {directionText} {clsFormat.Quantity(Math.Abs(change))} · الرصيد بعد الحركة {clsFormat.Quantity(newBalance)}{referenceText}";
    }

    /// <summary>معرّف الدفعة التالي — يواصل تسلسل الدفعات المزروعة (1..7).</summary>
    private static int NextBatchId()
    {
        int max = 0;
        foreach (var batch in MockInventoryData.Batches)
            if (batch.Id > max)
                max = batch.Id;

        return max + 1;
    }

    /// <summary>معرّف الحركة التالي — يواصل تسلسل الحركات المزروعة (1..14).</summary>
    private static int NextMovementId()
    {
        int max = 0;
        foreach (var movement in MockInventoryData.Movements)
            if (movement.Id > max)
                max = movement.Id;

        return max + 1;
    }

    /// <summary>معرّف سطر الحركة التالي — يواصل تسلسل سطور الحركات المزروعة عبر كل الحركات.</summary>
    private static int NextLineId()
    {
        int max = 0;
        foreach (var movement in MockInventoryData.Movements)
            foreach (var line in movement.Lines)
                if (line.Id > max)
                    max = line.Id;

        return max + 1;
    }

    /// <summary>يواصل تسلسل أرقام الحركات المزروعة (<c>000001</c>…) بصيغة ستة أرقام <c>D6</c>.</summary>
    private static string NextTransactionNo()
    {
        int max = 0;
        foreach (var movement in MockInventoryData.Movements)
            if (int.TryParse(movement.TransactionNo, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) &&
                number > max)
                max = number;

        return (max + 1).ToString("D6", CultureInfo.InvariantCulture);
    }
}
