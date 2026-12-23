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
/// فاتورة بلا أصناف · كمية غير موجبة · سعر تكلفة غير موجب · مدفوع أكبر من الإجمالي ·
/// تعديل/ترحيل فاتورة مرحلة — كلها برسائل عربية عبر <see cref="Result.Failure"/>،
/// ولا تُحفظ الفاتورة جزئياً (التحقق يسبق أي كتابة). الفرق الوحيد عن فاتورة البيع أن الشراء
/// لا يُرفض لعدم كفاية المخزون لأنه يزيده.
/// </para>
/// <para>
/// <b>أثر المخزون (RULE-N167):</b> الثابت الملزم — رصيد بيانات التجربة (<c>MockData.Products.CurrentStock</c>)
/// يعكس المستندات <b>المرحّلة وغير الملغاة</b> فقط: الحفظ كمسودة (<c>Status = 1</c>) لا يزيد أي رصيد،
/// والزيادة تقع <b>مرة واحدة</b> في <see cref="PostAsync"/> عند نجاح الانتقال مسودة → مرحلة،
/// و<see cref="CancelAsync"/> يخصم الكميات <b>مرة واحدة</b> فقط إن كانت الفاتورة مرحلة.
/// وكل حركة تُسجَّل في سجل الحركات الواحد (<c>MockStockLedger</c>) بنوع «شراء» ومخزن الفاتورة ورقمها.
/// </para>
/// </summary>
public class MockPurchaseInvoiceDesktopService : IPurchaseInvoiceDesktopService
{
    // ═══════════════════════════════════════════════
    // رسائل الرفض العربية — نص واحد لكل قاعدة (RULE-N169)
    // ═══════════════════════════════════════════════
    private const string EmptyLinesMessage = "لا يمكن حفظ الفاتورة بدون أصناف";
    private const string ZeroQuantityMessage = "الكمية يجب أن تكون أكبر من صفر";
    private const string ZeroPriceMessage = "السعر يجب أن يكون أكبر من صفر";
    // رسائل الخصم/الإجمالي/الدفع المشتركة في البيت الواحد MockInvoiceMath (Minor #9)

    /// <summary>نص واحد مشترك لأي رفض بسبب نقص المخزون (بيت الأثر الواحد — RULE-N169).</summary>
    private const string InsufficientStockMessage = MockStockLedger.ShortageMessage;

    private const string UnexpectedErrorMessage = "تعذر إتمام العملية في وضع التجربة. يرجى إعادة المحاولة.";

    public Task<Result<IReadOnlyList<PurchaseInvoiceDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        byte? status = null, CancellationToken ct = default)
    {
        IEnumerable<PurchaseInvoiceDto> query = MockPurchasesData.Purchases;

        if (status.HasValue)
            query = query.Where(i => i.Status == status.Value);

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
            query = query.Where(i =>
                i.InvoiceNo.ToString().Contains(s) ||
                (i.SupplierName != null && i.SupplierName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (i.Notes != null && i.Notes.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        return Task.FromResult(Result<IReadOnlyList<PurchaseInvoiceDto>>.Success(
            query.OrderByDescending(i => i.InvoiceDate).ThenByDescending(i => i.InvoiceNo).ToList().AsReadOnly()));
    }

    public Task<Result<PurchaseInvoiceDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var invoice = MockPurchasesData.Purchases.FirstOrDefault(i => i.Id == id);
        return invoice is null
            ? Task.FromResult(Result<PurchaseInvoiceDto>.Failure("فاتورة المشتريات غير موجودة"))
            : Task.FromResult(Result<PurchaseInvoiceDto>.Success(invoice));
    }

    public Task<Result<PurchaseInvoiceDto>> CreateAsync(CreatePurchaseInvoiceRequest r, CancellationToken ct = default)
    {
        try
        {
            // ── تكافؤ المحاكاة: كل رفض طبقة الأعمال قبل أي كتابة (RULE-N167) ──
            string? validationError = ValidateInvoice(r);
            if (validationError is not null)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(validationError));

            // D-08 — رقم الفاتورة المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (r.InvoiceNo is int requestedInvoiceNo)
            {
                if (requestedInvoiceNo <= 0)
                    return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));
                if (MockPurchasesData.Purchases.Any(i => i.InvoiceNo == requestedInvoiceNo))
                    return Task.FromResult(Result<PurchaseInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل"));
            }

            var nextId = MockPurchasesData.Purchases.Count == 0 ? 1 : MockPurchasesData.Purchases.Max(i => i.Id) + 1;
            var nextInvoiceNo = r.InvoiceNo is int enteredInvoiceNo && enteredInvoiceNo > 0
                ? enteredInvoiceNo
                : (MockPurchasesData.Purchases.Count == 0 ? 5001 : MockPurchasesData.Purchases.Max(i => i.InvoiceNo) + 1);
            var supplierName = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == r.SupplierId)?.Name
                ?? "مورد غير معروف";
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);

            var items = BuildItems(r.Items);

            decimal subTotal = items.Sum(i => i.LineTotal);
            MockInvoiceMath.TryResolveHeaderAdjustments(subTotal, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.PurchaseNegativeChargesMessage,
                out decimal effectiveDiscount, out decimal netTotal, out _);
            decimal remaining = MockInvoiceMath.Money(netTotal - r.PaidAmount);

            var invoice = new PurchaseInvoiceDto(
                Id: nextId, InvoiceNo: nextInvoiceNo,
                SupplierId: r.SupplierId, SupplierName: supplierName,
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

            // لا أثر مخزني عند الحفظ: المسودة (Status = 1) لا تحرّك رصيداً — الزيادة في PostAsync وحده.

            return Task.FromResult(Result<PurchaseInvoiceDto>.Success(invoice));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر حفظ فاتورة المشتريات (محاكاة)");
            return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(UnexpectedErrorMessage));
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

            string? validationError = ValidateInvoice(r);
            if (validationError is not null)
                return Task.FromResult(Result<PurchaseInvoiceDto>.Failure(validationError));

            var supplierName = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == r.SupplierId)?.Name
                ?? existing.SupplierName;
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
                SupplierId = r.SupplierId,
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

            return Task.FromResult(Result<PurchaseInvoiceDto>.Success(updated));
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

            if (existing.Status == 2)
                return Task.FromResult(Result.Failure("الفاتورة مرحلة بالفعل"));

            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("لا يمكن ترحيل فاتورة ملغية"));

            // RULE-N217 — صنف «ينتهي؟ = نعم» بلا تاريخ على سطره ⇒ رفض عربي قبل أي كتابة
            // (نفس نص PurchaseService.PostAsync — تكافؤ RULE-N167: لا رصيد ولا دفعة عند الرفض).
            foreach (var line in existing.Items ?? Array.Empty<PurchaseInvoiceLineDto>())
            {
                if (line.ExpiryDate != null)
                    continue;

                var product = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId);
                if (product is not { TrackExpiry: true })
                    continue;

                return Task.FromResult(Result.Failure(
                    $"تاريخ انتهاء الصلاحية مطلوب للصنف «{product.Name}» — الصنف مسجّل أنه ينتهي"));
            }

            var index = MockPurchasesData.Purchases.IndexOf(existing);

            // RULE-N206 + RULE-N217 — دفعة لكل سطر شراء تحمل تاريخ انتهاء سطره (تكافئ AddPurchaseBatchesAsync).
            // تُسجَّل قبل زيادة الرصيد — نفس ترتيب مسار التسوية (RULE-N210).
            MockStockLedger.RecordIncreaseBatches(BuildInboundBatches(existing));

            // الترحيل هو النقطة الوحيدة التي تُحرّك المخزون (Draft → Posted): إضافة الكميات المشتراة
            // الحركة تحمل سياقها الحقيقي: نوع «شراء» + مخزن الفاتورة + رقمها + تاريخها (RULE-N167)
            MockStockLedger.Apply(QuantitiesOf(existing),
                direction: +1,
                type: InventoryTxType.Purchase,
                warehouseId: (short)existing.WarehouseId,
                reference: existing.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                date: existing.InvoiceDate.ToDateTime(TimeOnly.MinValue));

            MockPurchasesData.Purchases[index] = existing with { Status = 2 };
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

            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("الفاتورة ملغية بالفعل"));

            var index = MockPurchasesData.Purchases.IndexOf(existing);

            // الإلغاء يعكس الأثر مرة واحدة فقط: المرحّلة (2) أضافت عند الترحيل فتُخصم كمياتها الآن،
            // والمسودة (1) لم تحرّك شيئاً فلا يُخصم لها شيء.
            if (existing.Status == 2)
            {
                var quantities = QuantitiesOf(existing);

                // تكافؤ الرفض: لا رصيد سالباً (CHECK (Quantity >= 0)) — يُفحص قبل أي حركة
                if (!MockStockLedger.HasSufficientStock(quantities))
                    return Task.FromResult(Result.Failure(InsufficientStockMessage));

                // قيد عكسي (تسوية): النوع الذي يحفظ إشارة الكمية — مع رقم الفاتورة ومخزنها
                MockStockLedger.Apply(quantities,
                    direction: -1,
                    type: InventoryTxType.Adjustment,
                    warehouseId: (short)existing.WarehouseId,
                    reference: existing.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                    date: existing.InvoiceDate.ToDateTime(TimeOnly.MinValue));
            }

            MockPurchasesData.Purchases[index] = existing with { Status = 3 };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر إلغاء فاتورة المشتريات (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    // ═══════════════════════════════════════════════
    // بناء السطور والحسابات — مكان واحد للفورمولا (AGENTS §2.2)
    // ═══════════════════════════════════════════════
    private static List<PurchaseInvoiceLineDto> BuildItems(IEnumerable<CreatePurchaseInvoiceLineRequest> lines)
    {
        return lines.Select((line, idx) =>
        {
            var productName = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId)?.Name ?? "منتج غير معروف";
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
                ExpiryDate: line.ExpiryDate);
        }).ToList();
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
    /// رفض واحد يسبق الكتابة (RULE-N167): أصناف · كمية · سعر التكلفة · خصم · مدفوع.
    /// يعيد نص الرفض العربي أو <c>null</c> عند الصلاحية. الشراء لا يُرفض لعدم كفاية المخزون.
    /// </summary>
    private static string? ValidateInvoice(CreatePurchaseInvoiceRequest r)
    {
        if (r.Items is null || r.Items.Count == 0)
            return EmptyLinesMessage;

        if (r.Items.Any(line => line.Quantity <= 0m))
            return ZeroQuantityMessage;

        if (r.Items.Any(line => line.UnitPrice <= 0m))
            return ZeroPriceMessage;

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

    /// <summary>مجاميع كميات هذه الفاتورة لكل صنف — تُستهلك في الترحيل والإلغاء.</summary>
    private static Dictionary<int, decimal> QuantitiesOf(PurchaseInvoiceDto invoice)
        => MockStockLedger.QuantitiesByProduct(
            (invoice.Items ?? Array.Empty<PurchaseInvoiceLineDto>()).Select(i => (i.ProductId, i.Quantity)));
}
