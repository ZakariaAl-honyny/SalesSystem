using System.Globalization;
using SalesSystem.Common.Helpers;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Enums;
using SalesSystem.DTO.Requests;
using InventoryTxType = SalesSystem.Common.Enums.InventoryTransactionType;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة فواتير المشتريات — تدعم CRUD + ترحيل + إلغاء.
/// <para>
/// <b>تكافؤ المحاكاة (RULE-N167):</b> ترفض ما سترفضه طبقة الأعمال في المرحلة ب —
/// مورد/مستودع غير معرّف · فاتورة بلا أصناف · كمية غير موجبة · سعر تكلفة سالب (و0 مقبول) ·
/// مدفوع أكبر من الإجمالي · تعديل/ترحيل فاتورة مرحلة — كلها برسائل عربية عبر <see cref="Result.Failure"/>،
/// ولا تُحفظ الفاتورة جزئياً (التحقق يسبق أي كتابة). الفرق الوحيد عن فاتورة البيع أن الشراء
/// لا يُرفض لعدم كفاية المخزون لأنه يزيده. والشراء النقدي بلا مورد (<c>SupplierId ≤ 0</c>) يُسنَد إلى
/// المورد الافتراضي <see cref="MockSuppliersData.DefaultCashSupplierId"/> — نظير <c>PurchaseService.CreateAsync/UpdateAsync</c>
/// مع <c>DefaultCashSupplierId</c> (RULE-N167).
/// </para>
/// <para>
/// <b>أثر المخزون (RULE-N167):</b> الثابت الملزم — رصيد بيانات التجربة (<c>MockData.Products.CurrentStock</c>)
/// يعكس المستندات <b>المرحّلة وغير الملغاة</b> فقط: الحفظ كمسودة (<c>Status = 1</c>) لا يزيد أي رصيد،
/// والزيادة تقع <b>مرة واحدة</b> في <see cref="PostAsync"/> عند نجاح الانتقال مسودة → مرحلة،
/// و<see cref="CancelAsync"/> يخصم الكميات <b>مرة واحدة</b> فقط إن كانت الفاتورة مرحلة، ويرفض الإلغاء إن كان
/// على الفاتورة مرتجع شراء مرحّل · أو سند صرف مرحّل مرتبط · أو مبلغ مدفوع (G5-02) · أو استُهلكت دفعة من
/// دفعاتها (D-05 / G5-06) — والقيد العكسي بنوع «مرتجع شراء» كما الحقيقي (G5-23).
/// وكل حركة تُسجَّل في سجل الحركات الواحد (<c>MockStockLedger</c>) بنوع «شراء» ومخزن الفاتورة ورقمها.
/// </para>
/// <para>
/// <b>مطابقة الحقيقي (G5):</b> «الكل» في <see cref="GetAllAsync"/> يستبعد الملغاة وفلتر «ملغاة» يُعيدها (G5-03) ·
/// <see cref="CreateAsync"/> يُرحّل تلقائياً بعد الحفظ إذا كان <c>MockPurchasesData.PurchaseAutoPost</c> مفعّلاً (G5-04) ·
/// المصاريف الإضافية تُوزَّع على تكلفة الوحدة المستلمة والدفعة وتُحفظ <c>AdditionalFeesAmount</c> (G5-23) ·
/// تاريخ الانتهاء يُحفظ لصنف «ينتهي؟ = نعم» فقط ويُمحى لبقية الأصناف (G5-05) ·
/// و<see cref="PostAsync"/> يعيد التحقق من شروط الدفع (G5-23).
/// </para>
/// <para>
/// <b>المدفوع/المتبقي الفعليان (TASK-081):</b> المخزَّن في <c>MockPurchasesData</c> هو «المدفوع عند
/// إنشاء الفاتورة فقط»، ولا يتغيّر عند إنشاء/إلغاء سند صرف؛ وما يعيده <see cref="GetAllAsync"/> و
/// <see cref="GetByIdAsync"/> (وبقية الإرجاعات) يحمل القيم الفعلية = المخزَّن + سندات الصرف المرحّلة
/// المرتبطة بالفاتورة (بيت الحساب الواحد <see cref="MockSupplierPaymentsData"/>).
/// </para>
/// </summary>
public class MockPurchaseInvoiceDesktopService : IPurchaseInvoiceDesktopService
{
    // ═══════════════════════════════════════════════
    // رسائل الرفض العربية — نص واحد لكل قاعدة (RULE-N169)
    // ═══════════════════════════════════════════════
    private const string EmptyLinesMessage = "لا يمكن حفظ الفاتورة بدون أصناف";
    private const string ZeroQuantityMessage = "الكمية يجب أن تكون أكبر من صفر";
    // G5-22 — نص الكيان PurchaseInvoiceLine.Create حرفياً: يُرفض السعر السالب فقط و0 مقبول.
    private const string NegativePriceMessage = "سعر الوحدة لا يمكن أن يكون سالباً.";
    // G5-22 — نصا الكيان PurchaseInvoice.Create/UpdateDraftHeader حرفياً (المورد والمستودع إلزاميان).
    private const string SupplierRequiredMessage = "المورد مطلوب.";
    private const string WarehouseRequiredMessage = "المستودع مطلوب.";
    // G5-R5b (m-4) — نصا PurchaseService.CreateAsync:141-145 / UpdateAsync:285-301 حرفياً عند مرجع غير موجود.
    private const string SupplierNotFoundMessage = "المورد غير موجود";
    private const string CashBoxNotFoundMessage = "الصندوق غير موجود";
    // قرار المالك 2026-12-26 — نص الخدمة الحقيقية حرفياً عند محاولة إلغاء فاتورة مُرحَّلة.
    private const string PostedInvoiceCancelMessage = "لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع شراء (كامل أو جزئي)";
    // G5-02 — نص PurchaseService.CancelAsync حرفياً عند إلغاء فاتورة مدفوعة مباشرة (PaidAmount > 0).
    private const string PaidInvoiceCancelMessage = "لا يمكن إلغاء فاتورة مدفوعة مباشرة — استخدم مرتجع شراء";
    // G5 Minor #5 — نص PurchaseService.CancelAsync حرفياً عند وجود تخصيصات سندات صرف مرحّلة على الفاتورة.
    private const string AppliedPaymentsCancelMessage = "لا يمكن إلغاء فاتورة تم سداد جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.";
    // G5-06 (D-05) — نص PurchaseService.CancelAsync حرفياً عند استهلاك دفعة من دفعات الفاتورة.
    private const string ConsumedBatchCancelMessage = "لا يمكن إلغاء الفاتورة بعد استهلاك جزء من دفعاتها — استخدم مرتجع شراء";
    // رسائل الخصم/الإجمالي/الدفع المشتركة في البيت الواحد MockInvoiceMath (Minor #9)

    /// <summary>نص واحد مشترك لأي رفض بسبب نقص المخزون (بيت الأثر الواحد — RULE-N169).</summary>
    private const string InsufficientStockMessage = MockStockLedger.ShortageMessage;

    private const string UnexpectedErrorMessage = "تعذر إتمام العملية في وضع التجربة. يرجى إعادة المحاولة.";

    /// <summary>حالة المستند كما في <c>InvoiceStatus</c> (RULE-019) — المرحّل = 2 والملغى = 3 (للفلترة وحرّاس الإلغاء).</summary>
    private const byte PostedStatus = 2;
    private const byte CancelledStatus = 3;

    public Task<Result<IReadOnlyList<PurchaseInvoiceDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        byte? status = null, CancellationToken ct = default)
    {
        IEnumerable<PurchaseInvoiceDto> query = MockPurchasesData.Purchases;

        // G5-03 — نظير PurchaseService.GetAllAsync: «الكل» (status = null) يستبعد الملغاة،
        // و«ملغاة» (3) يُعيد الملغاة فقط، وبقية الحالات تُصفّى بحالة المستند كما هي.
        query = status.HasValue
            ? query.Where(i => i.Status == status.Value)
            : query.Where(i => i.Status != CancelledStatus);

        if (from.HasValue)
        {
            var fromDate = DateOnly.FromDateTime(from.Value);
            query = query.Where(i => i.InvoiceDate >= fromDate);
        }

        if (to.HasValue)
        {
            var toDate = DateOnly.FromDateTime(to.Value);
            query = query.Where(i => i.InvoiceDate <= toDate);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            // G5 Minor #3 — نظير PurchaseService.GetAllAsync:83,91-97: مطابقة Id/InvoiceNo الدقيقة
            // عندما يكون نص البحث رقماً، مع بقاء البحث النصي وInvoiceNo الجزئي كما هو.
            int? searchId = int.TryParse(s, out int parsedId) ? parsedId : null;
            query = query.Where(i =>
                (searchId.HasValue && (i.Id == searchId.Value || i.InvoiceNo == searchId.Value)) ||
                i.InvoiceNo.ToString().Contains(s) ||
                (i.SupplierName != null && i.SupplierName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (i.Notes != null && i.Notes.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                // G5-22 — نظير PurchaseService.GetAllAsync: البحث يشمل اسم الصنف في سطور الفاتورة.
                (i.Items ?? Array.Empty<PurchaseInvoiceLineDto>()).Any(it =>
                    it.ProductName != null && it.ProductName.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        return Task.FromResult(Result<IReadOnlyList<PurchaseInvoiceDto>>.Success(
            query.OrderByDescending(i => i.InvoiceDate).ThenByDescending(i => i.InvoiceNo)
                .Select(WithEffectiveAmounts).ToList().AsReadOnly()));
    }

    public Task<Result<PurchaseInvoiceDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var invoice = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == id);
        return invoice is null
            ? Task.FromResult(Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة"))
            : Task.FromResult(Result<PurchaseInvoiceDto>.Success(WithEffectiveAmounts(invoice)));
    }

    public async Task<Result<PurchaseInvoiceDto>> CreateAsync(CreatePurchaseInvoiceRequest r, CancellationToken ct = default)
    {
        try
        {
            // ── تكافؤ المحاكاة: كل رفض طبقة الأعمال قبل أي كتابة (RULE-N167) ──
            var supplierId = ResolveSupplierId(r);
            string? validationError = ValidateInvoice(r, supplierId);
            if (validationError is not null)
                return Result<PurchaseInvoiceDto>.Failure(validationError);

            // D-08 — رقم الفاتورة المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (r.InvoiceNo is int requestedInvoiceNo)
            {
                if (requestedInvoiceNo <= 0)
                    return Result<PurchaseInvoiceDto>.Failure(DocumentNumberHelper.InvalidNumberMessage);
                if (MockPurchasesData.Purchases.Any(i => i.InvoiceNo == requestedInvoiceNo))
                    return Result<PurchaseInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل");
            }

            var nextId = MockPurchasesData.Purchases.Count == 0 ? 1 : MockPurchasesData.Purchases.Max(i => i.Id) + 1;
            var nextInvoiceNo = r.InvoiceNo is int enteredInvoiceNo && enteredInvoiceNo > 0
                ? enteredInvoiceNo
                : (MockPurchasesData.Purchases.Count == 0 ? 5001 : MockPurchasesData.Purchases.Max(i => i.InvoiceNo) + 1);
            var supplierName = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == supplierId)?.Name
                ?? (supplierId == MockSuppliersData.DefaultCashSupplierId ? "المورد الافتراضي في النظام" : "مورد غير معروف");
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);

            var items = BuildItems(r.Items);

            decimal subTotal = items.Sum(i => i.LineTotal);
            MockInvoiceMath.TryResolveHeaderAdjustments(subTotal, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.PurchaseNegativeChargesMessage,
                out decimal effectiveDiscount, out decimal netTotal, out _);
            decimal remaining = MockInvoiceMath.Money(netTotal - r.PaidAmount);

            var invoice = new PurchaseInvoiceDto(
                Id: nextId, InvoiceNo: nextInvoiceNo,
                SupplierId: supplierId, SupplierName: supplierName,
                WarehouseId: r.WarehouseId,
                WarehouseName: warehouse?.Name ?? "مخزن غير معروف",
                InvoiceDate: DateOnly.FromDateTime(r.InvoiceDate ?? DateTime.Today),
                PaymentType: (byte)r.PaymentType,
                SubTotal: subTotal, DiscountAmount: effectiveDiscount,
                DiscountType: (byte)(r.DiscountType ?? DiscountType.Amount),
                DiscountRate: r.DiscountType == DiscountType.Percentage ? r.DiscountRate : null,
                OtherCharges: r.OtherCharges,
                NetTotal: netTotal, PaidAmount: r.PaidAmount, RemainingAmount: remaining,
                Notes: r.Notes, SupplierInvoiceNo: r.SupplierInvoiceNo,
                AttachmentPath: r.AttachmentPath, Status: 1,
                CashBoxId: r.CashBoxId, Items: items);

            MockPurchasesData.Purchases.Add(invoice);

            // لا أثر مخزني عند حفظ المسودة: المسودة (Status = 1) لا تحرّك رصيداً — الزيادة في PostAsync وحده.

            // G5-04 — نظير PurchaseService.CreateAsync: بعد تثبيت المسودة يُرحَّل المستند تلقائياً إذا كان
            // إعداد PurchaseAutoPost مفعّلاً (الافتراضي true كما DbSeeder) — الترحيل يعمل بمعاملته الخاصة
            // بعد الحفظ (RULE-N215). وإن فشل الترحيل تبقى المسودة صالحة ويُعاد بها كما الحقيقي.
            // G5-F8 — «مسودة حقيقية دائماً»: نفس شرط BLL — طلب المسودة الصريح يتخطّى الترحيل التلقائي (RULE-N167).
            if (!r.SaveAsDraft && MockPurchasesData.PurchaseAutoPost)
            {
                var postResult = await PostAsync(invoice.Id, ct);
                if (postResult.IsSuccess)
                {
                    var posted = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == invoice.Id) ?? invoice;
                    return Result<PurchaseInvoiceDto>.Success(WithEffectiveAmounts(posted));
                }

                Serilog.Log.Warning("فشل الترحيل التلقائي لفاتورة المشتريات {InvoiceId}: {Error} — تبقى مسودة",
                    invoice.Id, postResult.Error);
            }

            return Result<PurchaseInvoiceDto>.Success(WithEffectiveAmounts(invoice));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر حفظ فاتورة المشتريات (محاكاة)");
            return Result<PurchaseInvoiceDto>.Failure(UnexpectedErrorMessage);
        }
    }

    public Task<Result<PurchaseInvoiceDto>> UpdateAsync(int id, CreatePurchaseInvoiceRequest r, CancellationToken ct = default)
    {
        try
        {
            var existing = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة"));

            if (existing.Status == 2)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure("لا يمكن تعديل فاتورة مرحلة"));
            if (existing.Status == 3)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure("لا يمكن تعديل فاتورة ملغية"));

            var supplierId = ResolveSupplierId(r);
            string? validationError = ValidateInvoice(r, supplierId);
            if (validationError is not null)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(validationError));

            var supplierName = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == supplierId)?.Name
                ?? (supplierId == MockSuppliersData.DefaultCashSupplierId ? "المورد الافتراضي في النظام" : existing.SupplierName);
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);

            var items = BuildItems(r.Items);

            decimal subTotal = items.Sum(i => i.LineTotal);
            MockInvoiceMath.TryResolveHeaderAdjustments(subTotal, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.PurchaseNegativeChargesMessage,
                out decimal effectiveDiscount, out decimal netTotal, out _);
            decimal remaining = MockInvoiceMath.Money(netTotal - r.PaidAmount);

            // Minor #8 — parity مع PurchaseService.UpdateAsync: الحقول الاختيارية null في الطلب لا تُمحى
            // بل تُبقي القيمة القائمة (SupplierInvoiceNo · AttachmentPath · CashBoxId).
            var updated = existing with
            {
                SupplierId = supplierId,
                SupplierName = supplierName,
                WarehouseId = r.WarehouseId,
                WarehouseName = warehouse?.Name ?? existing.WarehouseName,
                InvoiceDate = r.InvoiceDate.HasValue ? DateOnly.FromDateTime(r.InvoiceDate.Value) : existing.InvoiceDate,
                PaymentType = (byte)r.PaymentType,
                SubTotal = subTotal,
                DiscountAmount = effectiveDiscount,
                DiscountType = (byte)(r.DiscountType ?? DiscountType.Amount),
                DiscountRate = r.DiscountType == DiscountType.Percentage ? r.DiscountRate : null,
                OtherCharges = r.OtherCharges,
                NetTotal = netTotal,
                PaidAmount = r.PaidAmount,
                RemainingAmount = remaining,
                Notes = r.Notes,
                SupplierInvoiceNo = r.SupplierInvoiceNo ?? existing.SupplierInvoiceNo,
                AttachmentPath = r.AttachmentPath ?? existing.AttachmentPath,
                CashBoxId = r.CashBoxId ?? existing.CashBoxId,
                Items = items
            };

            var index = MockPurchasesData.Purchases.IndexOf(existing);
            MockPurchasesData.Purchases[index] = updated;

            // لا أثر مخزني عند التعديل: المسودة لا تحرّك رصيداً، والمرحّلة غير قابلة للتعديل أصلاً.

            return Task.FromResult(Result<PurchaseInvoiceDto>.Success(WithEffectiveAmounts(updated)));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تعديل فاتورة المشتريات (محاكاة)");
            return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("فاتورة المشتريات غير موجودة"));

            if (existing.Status == PostedStatus)
                return Task.FromResult(Result.Failure("الفاتورة مرحلة بالفعل"));

            if (existing.Status == CancelledStatus)
                return Task.FromResult(Result.Failure("لا يمكن ترحيل فاتورة ملغية"));

            // G5-23 (3) — نظير PurchaseInvoice.ValidatePaymentTerms في PurchaseService.PostAsync:
            // إعادة التحقق من شروط أنواع الدفع الثلاثة قبل أي كتابة (البيت الواحد PaymentEntryHelper).
            string? paymentError = PaymentEntryHelper.ValidatePaymentAmount(
                (PaymentType)existing.PaymentType, existing.PaidAmount, existing.NetTotal, isPurchase: true);
            if (paymentError is not null)
                return Task.FromResult(Result.Failure(paymentError));

            // RULE-N217 + G5-05 — تاريخ انتهاء الصلاحية: إلزامي لصنف «ينتهي؟ = نعم» بلا تاريخ على سطره
            // (نفس نص PurchaseService.PostAsync — تكافؤ RULE-N167: لا رصيد ولا دفعة عند الرفض)،
            // ويُمحى (null) لصنف «ينتهي؟ = لا» ولو جاء تاريخ في الطلب.
            var postedItems = new List<PurchaseInvoiceLineDto>();
            foreach (var line in existing.Items ?? Array.Empty<PurchaseInvoiceLineDto>())
            {
                var product = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId);
                bool tracksExpiry = product is { TrackExpiry: true };

                if (tracksExpiry && line.ExpiryDate is null)
                    return Task.FromResult(Result.Failure(
                        $"تاريخ انتهاء الصلاحية مطلوب للصنف «{product!.Name}» — الصنف مسجّل أنه ينتهي"));

                postedItems.Add(tracksExpiry ? line : line with { ExpiryDate = null });
            }

            var index = MockPurchasesData.Purchases.IndexOf(existing);

            var normalized = existing with { Items = postedItems };

            // G5-23 (2) — توزيع المصاريف الإضافية على تكلفة الوحدة المستلمة لكل سطر
            // (LandedUnitCost/AdditionalFeesAmount) نظير AdditionalChargeAllocator + PostAsync (F-06-1).
            var postedInvoice = normalized with
            {
                Status = PostedStatus,
                Items = AllocateLandedCosts(normalized)
            };

            // RULE-N206 + RULE-N217 — دفعة لكل سطر شراء تحمل تاريخ انتهاء سطره (تكافئ AddPurchaseBatchesAsync).
            // تُسجَّل قبل زيادة الرصيد — نفس ترتيب مسار التسوية (RULE-N210).
            // G5-06 (D-05) — تُربط الدفعة بالفاتورة (PurchaseInvoiceId = Id) فيعمل حارس «الدفعة المستهلكة»
            // عند الإلغاء على دفعات هذه الفاتورة وحدها (نظير InventoryBatches.PurchaseInvoiceId في الباك-إند).
            var createdBatches = MockStockLedger.RecordIncreaseBatches(BuildInboundBatches(postedInvoice));
            foreach (var created in createdBatches)
            {
                var batchIndex = MockInventoryData.Batches.FindIndex(b => b.Id == created.Id);
                if (batchIndex >= 0)
                    MockInventoryData.Batches[batchIndex] =
                        MockInventoryData.Batches[batchIndex] with { PurchaseInvoiceId = existing.Id };
            }

            // الترحيل هو النقطة الوحيدة التي تُحرّك المخزون (Draft → Posted): إضافة الكميات المشتراة
            // الحركة تحمل سياقها الحقيقي: نوع «شراء» + مخزن الفاتورة + رقمها + تاريخها (RULE-N167)
            MockStockLedger.Apply(QuantitiesOf(postedInvoice),
                direction: +1,
                type: InventoryTxType.Purchase,
                warehouseId: (short)postedInvoice.WarehouseId,
                reference: postedInvoice.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                date: postedInvoice.InvoiceDate.ToDateTime(TimeOnly.MinValue));

            MockPurchasesData.Purchases[index] = postedInvoice;
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر ترحيل فاتورة المشتريات (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("فاتورة المشتريات غير موجودة"));

            if (existing.Status == CancelledStatus)
                return Task.FromResult(Result.Failure("الفاتورة ملغاة بالفعل"));

            // قرار المالك 2026-12-26: الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع شراء (كامل أو جزئي)
            if (existing.Status == PostedStatus)
                return Task.FromResult(Result.Failure(PostedInvoiceCancelMessage));

            // GUARD (تكافؤ مع PurchaseService.CancelAsync — TASK-081 · Major #2): لا تُلغى فاتورة
            // عليها مرتجعات شراء مرحّلة (المسودة غير المرتبطة لا تكفي — المرحّلة وحدها تمنع).
            if (MockReturnsData.PurchaseReturns.Any(r => r.Status == PostedStatus && r.PurchaseInvoiceId == id))
                return Task.FromResult(Result.Failure("لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً."));

            // GUARD (G5 Minor #5 · تكافؤ مع PurchaseService.CancelAsync:642-648): لا تُلغى فاتورة
            // عليها تخصيصات سندات صرف مرحّلة مرتبطة (يُفحص أولاً كما الحقيقي) — نص الخدمة الحقيقية حرفياً.
            if (MockSupplierPaymentsData.PostedAppliedForInvoice(id) > 0m)
                return Task.FromResult(Result.Failure(AppliedPaymentsCancelMessage));

            // GUARD (G5-02 · تكافؤ مع PurchaseService.CancelAsync:650-654): لا تُلغى فاتورة مدفوعة
            // مباشرة (PaidAmount المخزَّن > 0) — البديل مرتجع شراء.
            if (existing.PaidAmount > 0m)
                return Task.FromResult(Result.Failure(PaidInvoiceCancelMessage));

            // GUARD (D-05 — G5-06 · نظير PurchaseService.CancelAsync:643-654): لا تُلغى فاتورة
            // استُهلكت أي دفعة من دفعاتها جزئياً/كلياً — البديل مرتجع شراء، بلا مساس بالرصيد.
            if (existing.Status == PostedStatus
                && MockInventoryData.Batches.Any(b =>
                    b.PurchaseInvoiceId == existing.Id
                    && b.QuantityRemaining < b.QuantityReceived - 0.0001m))
                return Task.FromResult(Result.Failure(ConsumedBatchCancelMessage));

            var index = MockPurchasesData.Purchases.IndexOf(existing);

            // الإلغاء يعكس الأثر مرة واحدة فقط: المرحّلة (2) أضافت عند الترحيل فتُخصم كمياتها الآن،
            // والمسودة (1) لم تحرّك شيئاً فلا يُخصم لها شيء.
            if (existing.Status == PostedStatus)
            {
                var quantities = QuantitiesOf(existing);

                // تكافؤ الرفض: لا رصيد سالباً (CHECK (Quantity >= 0)) — يُفحص قبل أي حركة
                if (!MockStockLedger.HasSufficientStock(quantities))
                    return Task.FromResult(Result.Failure(InsufficientStockMessage));

                // G5-23 (1) — نظير PurchaseService.CancelAsync:709: القيد العكسي بنوع «مرتجع شراء»
                // (PurchaseReturn) لا «تسوية» — ودفعات هذه الفاتورة تُغلق بالـId أدناه لا بـFEFO/FIFO.
                MockStockLedger.Apply(quantities,
                    direction: -1,
                    type: InventoryTxType.PurchaseReturn,
                    warehouseId: (short)existing.WarehouseId,
                    reference: existing.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                    date: existing.InvoiceDate.ToDateTime(TimeOnly.MinValue),
                    consumeBatches: false);

                // D-05 — إغلاق دفعات هذه الفاتورة بالـId (الحارس أعلاه يضمن أنها غير مستهلكة) —
                // نظير batch.Deduct(batch.QuantityRemaining) في PurchaseService.CancelAsync.
                foreach (var batch in MockInventoryData.Batches
                             .Where(b => b.PurchaseInvoiceId == existing.Id && b.QuantityRemaining > 0m)
                             .ToList())
                {
                    var batchIndex = MockInventoryData.Batches.IndexOf(batch);
                    if (batchIndex >= 0)
                        MockInventoryData.Batches[batchIndex] = batch with { QuantityRemaining = 0m };
                }
            }

            MockPurchasesData.Purchases[index] = existing with { Status = CancelledStatus };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر إلغاء فاتورة المشتريات (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    // ═══════════════════════════════════════════════
    // القيم الفعلية للمدفوع/المتبقي على الـDTO المُعاد (TASK-081)
    // ═══════════════════════════════════════════════

    /// <summary>
    /// TASK-081 — نظير <c>MapToDto</c> + <c>SupplierPaymentApplicationCalculator</c> في الباك-إند:
    /// المخزَّن في <c>MockPurchasesData.Purchases</c> هو «المدفوع عند إنشاء الفاتورة فقط» ولا يُعدَّل
    /// عند إنشاء/إلغاء سند صرف؛ والقيم الفعلية تُحسب عند القراءة من البيت الواحد
    /// <see cref="MockSupplierPaymentsData"/> (المدفوع الفعلي = المخزَّن + مخصصات السندات المرحّلة ·
    /// المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر) — بلا مسّ للمخزن.
    /// </summary>
    private static PurchaseInvoiceDto WithEffectiveAmounts(PurchaseInvoiceDto invoice)
        => invoice with
        {
            PaidAmount = MockSupplierPaymentsData.EffectivePaid(invoice),
            RemainingAmount = MockSupplierPaymentsData.EffectiveRemaining(invoice)
        };

    // ═══════════════════════════════════════════════
    // بناء السطور والحسابات — مكان واحد للفورمولا (AGENTS §2.2)
    // ═══════════════════════════════════════════════
    private static List<PurchaseInvoiceLineDto> BuildItems(IEnumerable<CreatePurchaseInvoiceLineRequest> lines)
    {
        return lines.Select((line, idx) =>
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId);
            var productName = product?.Name ?? "منتج غير معروف";
            // خصم السطر وإجماليه — البيت الواحد MockInvoiceMath (نفس PurchaseInvoiceLine.RecalculateLineTotal)
            MockInvoiceMath.ValidateLineDiscount(line.Quantity, line.UnitPrice, line.DiscountType, line.DiscountRate,
                out decimal lineDiscount, out decimal lineTotal);
            return new PurchaseInvoiceLineDto(
                Id: idx + 1, ProductId: line.ProductId, ProductName: productName,
                ProductUnitId: line.ProductUnitId, ProductUnitName: null,
                Quantity: line.Quantity, UnitPrice: line.UnitPrice, LineTotal: lineTotal,
                LandedUnitCost: line.UnitPrice,
                DiscountType: (byte)(line.DiscountType ?? 0), DiscountRate: line.DiscountRate,
                DiscountAmount: lineDiscount,
                AdditionalFeesAmount: 0m,
                // G5-05 (RULE-N217) — تاريخ الانتهاء يُحفظ لصنف «ينتهي؟ = نعم» فقط ويُمحى لبقية الأصناف ولو جاء في الطلب.
                ExpiryDate: product is { TrackExpiry: true } ? line.ExpiryDate : null);
        }).ToList();
    }

    /// <summary>
    /// G5-23 (2) — توزيع المصاريف الإضافية على تكلفة الوحدة المستلمة لكل سطر — نظير
    /// <c>AdditionalChargeAllocator.Allocate</c> + <c>PurchaseService.PostAsync</c> (F-06-1):
    /// حصة السطر بنسبة إجمالي السطر من الإجمالي الفرعي، ثم
    /// <c>LandedUnitCost = round(UnitPrice + الحصة ÷ الكمية, 2)</c> و
    /// <c>AdditionalFeesAmount = max(0, round((LandedUnitCost − UnitPrice) × الكمية, 2))</c>.
    /// </summary>
    private static IReadOnlyList<PurchaseInvoiceLineDto> AllocateLandedCosts(PurchaseInvoiceDto invoice)
    {
        var lines = invoice.Items ?? Array.Empty<PurchaseInvoiceLineDto>();
        if (lines.Count == 0)
            return lines;

        var result = new List<PurchaseInvoiceLineDto>(lines.Count);
        foreach (var line in lines)
        {
            // AdditionalChargeAllocator يعيد قاموساً فارغاً عند SubTotal ≤ 0 ⇒ السقوط إلى UnitPrice ثم التقريب.
            decimal proportionalShare = invoice.SubTotal > 0m && line.Quantity > 0m
                ? line.LineTotal / invoice.SubTotal * invoice.OtherCharges
                : 0m;
            decimal landedUnitCost = MockInvoiceMath.Money(line.Quantity > 0m
                ? line.UnitPrice + proportionalShare / line.Quantity
                : line.UnitPrice);
            decimal additionalShare = MockInvoiceMath.Money((landedUnitCost - line.UnitPrice) * line.Quantity);

            result.Add(line with
            {
                LandedUnitCost = landedUnitCost,
                AdditionalFeesAmount = Math.Max(0m, additionalShare)
            });
        }

        return result;
    }

    /// <summary>
    /// RULE-N206 + RULE-N217 — دفعات فاتورة الشراء عند الترحيل: دفعة لكل سطر بالوحدة الأساسية وبتاريخ
    /// انتهاء سطره، بلا رقم دفعة نصي (معرّف الدفعة <c>Id</c> هو مرجعها) — البيت الواحد لإنشاء
    /// الدفعات <see cref="MockStockLedger.RecordIncreaseBatches"/>.
    /// </summary>
    private static List<MockStockLedger.InboundBatch> BuildInboundBatches(PurchaseInvoiceDto invoice)
    {
        var batches = new List<MockStockLedger.InboundBatch>();

        foreach (var line in invoice.Items ?? Array.Empty<PurchaseInvoiceLineDto>())
        {
            if (line.Quantity <= 0m)
                continue;

            batches.Add(new MockStockLedger.InboundBatch(
                ProductId: line.ProductId,
                WarehouseId: (short)invoice.WarehouseId,
                BaseQuantity: line.Quantity,
                BaseUnitCost: line.LandedUnitCost,
                ExpiryDate: line.ExpiryDate.ToDateOnlyOrNull()));
        }

        return batches;
    }

    /// <summary>
    /// رفض واحد يسبق الكتابة (RULE-N167): مورد/مستودع · أصناف · كمية · سعر التكلفة · خصم · مدفوع.
    /// يعيد نص الرفض العربي أو <c>null</c> عند الصلاحية. الشراء لا يُرفض لعدم كفاية المخزون.
    /// </summary>
    private static string? ValidateInvoice(CreatePurchaseInvoiceRequest r, int supplierId)
    {
        // G5-22 — نظير PurchaseInvoice.Create/UpdateDraftHeader: المورد والمستودع إلزاميان (≤ 0 مرفوض)،
        // والشراء النقدي بلا مورد سبق أن أُسنِد إلى المورد الافتراضي في ResolveSupplierId.
        if (supplierId <= 0)
            return SupplierRequiredMessage;

        if (r.WarehouseId <= 0)
            return WarehouseRequiredMessage;

        // G5-R5b (m-4) — نظير PurchaseService.CreateAsync:141-145 / UpdateAsync:285-301: وجود المورد والصندوق قبل أي كتابة.
        if (supplierId > 0 && !MockSuppliersData.Suppliers.Any(s => s.Id == supplierId))
            return SupplierNotFoundMessage;

        // G8-R1 — الباك-إند يقرأ CashBoxes.GetByIdAsync (مفلتر بـIsActive) ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
        if (r.CashBoxId.HasValue && r.CashBoxId.Value > 0
            && !MockData.CashBoxes.Any(b => b.Id == r.CashBoxId.Value && b.IsActive))
            return CashBoxNotFoundMessage;

        if (r.Items is null || r.Items.Count == 0)
            return EmptyLinesMessage;

        if (r.Items.Any(line => line.Quantity <= 0m))
            return ZeroQuantityMessage;

        // G5-22 — نظير PurchaseInvoiceLine.Create: السعر يُرفض إذا كان سالباً فقط و0 مقبول.
        if (r.Items.Any(line => line.UnitPrice < 0m))
            return NegativePriceMessage;

        // خصم السطر — نفس قواعد PurchaseInvoiceLine.Create (البيت الواحد MockInvoiceMath)
        foreach (var line in r.Items)
        {
            string? lineError = MockInvoiceMath.ValidateLineDiscount(
                line.Quantity, line.UnitPrice, line.DiscountType, line.DiscountRate, out _, out _);
            if (lineError is not null)
                return lineError;
        }

        // خصم ومصاريف الترويسة — نفس قواعد PurchaseInvoice.Create/RecalculateTotals (F-09-2/F-09-3/F-09-4):
        // نسبة 0..100 مقبولة وDiscountAmount يُطبَّع إلى 0 مع النسبة · الخصم لا يتجاوز الإجمالي · NetTotal ≥ 0.
        decimal subTotalForDiscount = BuildItems(r.Items).Sum(i => i.LineTotal);
        if (!MockInvoiceMath.TryResolveHeaderAdjustments(subTotalForDiscount, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.PurchaseNegativeChargesMessage,
                out _, out decimal netTotal, out string? headerError))
            return headerError;

        // قواعد الأنواع الثلاثة (نقدي=كامل · آجل=صفر · مختلط=جزئي) — البيت الواحد PaymentEntryHelper (RULE-N172)
        string? paymentError = PaymentEntryHelper.ValidatePaymentAmount(
            (PaymentType)r.PaymentType, r.PaidAmount, netTotal, isPurchase: true);
        if (paymentError is not null)
            return paymentError;

        return null;
    }

    /// <summary>
    /// يحلّ معرّف المورد: الشراء النقدي بلا مورد (<c>SupplierId ≤ 0</c>) يُسنَد إلى المورد الافتراضي
    /// <see cref="MockSuppliersData.DefaultCashSupplierId"/> — نفس سلوك <c>PurchaseService.CreateAsync/UpdateAsync</c>
    /// مع <c>DefaultCashSupplierId</c> (RULE-N167). وغير النقدي (آجل/مختلط) يبقى كما هو فيُرفض بـ«المورد مطلوب.».
    /// </summary>
    private static int ResolveSupplierId(CreatePurchaseInvoiceRequest r)
        => r.SupplierId > 0
            ? r.SupplierId
            : r.PaymentType == PaymentType.Cash
                ? MockSuppliersData.DefaultCashSupplierId
                : r.SupplierId;

    /// <summary>مجاميع كميات هذه الفاتورة لكل صنف — تُستهلك في الترحيل والإلغاء.</summary>
    private static Dictionary<int, decimal> QuantitiesOf(PurchaseInvoiceDto invoice)
        => MockStockLedger.QuantitiesByProduct(
            (invoice.Items ?? Array.Empty<PurchaseInvoiceLineDto>()).Select(i => (i.ProductId, i.Quantity)));
}
