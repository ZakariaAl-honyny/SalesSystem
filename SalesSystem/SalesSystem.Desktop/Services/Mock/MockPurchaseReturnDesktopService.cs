using System.Globalization;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Enums;
using SalesSystem.DTO.Requests;
using InventoryTxType = SalesSystem.Common.Enums.InventoryTransactionType;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة مرتجعات المشتريات — تعيد بيانات من MockReturnsData.
/// <para>
/// <b>أثر المخزون (RULE-N167):</b> الثابت الملزم — رصيد بيانات التجربة يعكس المرتجعات
/// <b>المرحّلة وغير الملغاة</b> فقط: حفظ المرتجع كمسودة (<c>Status = 1</c>) لا يخصم أي رصيد،
/// و<see cref="PostAsync"/> هو ما يُخرج الكميات من المخزن (ولا يسمح برصيد سالب)،
/// و<see cref="CancelAsync"/> يعيدها مرة واحدة فقط إن كان المرتجع مرحّلاً.
/// </para>
/// </summary>
public class MockPurchaseReturnDesktopService : IPurchaseReturnDesktopService
{
    // RULE-N167 — نصوص الرفض العربية في مكان واحد داخل الملف (RULE-N169).
    private const string NotFoundError = "مرتجع المشتريات غير موجود";
    private const string ZeroQuantityError = "الكمية يجب أن تكون أكبر من صفر";
    private const string OverPurchasedError = "كمية الإرجاع أكبر من الكمية المشتراة";
    private const string OriginalInvoiceNotPostedError =
        "لا يمكن إنشاء مرتجع على فاتورة شراء غير مرحّلة — يجب أن تكون الفاتورة الأصلية مرحّلة";
    // G7-F2 (Major #2/Major #5) — نصوص PurchaseReturnService.CreateAsync/PostAsync حرفياً (RULE-N167)
    private const string OriginalInvoiceNotFoundError = "الفاتورة الأصلية غير موجودة";
    private const string CancelledOriginalInvoiceMessage = "الفاتورة الأصلية ملغاة — لا يمكن إنشاء مرتجع عليها";
    private const string CancelledOriginalInvoicePostMessage = "الفاتورة الأصلية ملغاة — لا يمكن ترحيل مرتجع عليها";
    private const string NonPostedOriginalInvoicePostError =
        "لا يمكن ترحيل مرتجع على فاتورة شراء أصلية غير مرحّلة — يجب ترحيل الفاتورة الأصلية أولاً";
    private const string SupplierMismatchMessage = "المورد المرسل لا يطابق مورد الفاتورة الأصلية";
    private const string CancelledReturnPostMessage = "مرتجع المشتريات ملغى بالفعل — لا يمكن ترحيله";
    private const string CancelledReturnCancelMessage = "مرتجع المشتريات ملغي بالفعل";

    /// <summary>نص واحد مشترك لأي رفض بسبب نقص المخزون (بيت الأثر الواحد — RULE-N169).</summary>
    private const string InsufficientStockMessage = MockStockLedger.ShortageMessage;

    private const string UnexpectedError = "تعذر تنفيذ العملية على مرتجع المشتريات. يرجى إعادة المحاولة.";

    public Task<Result<IReadOnlyList<PurchaseReturnDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        int? supplierId = null, bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            IEnumerable<PurchaseReturnDto> query = MockReturnsData.PurchaseReturns;

            // RULE-N167 — تكافؤ مع BLL: الملغاة (Status = 3) تُخفى ما لم يُطلب إظهار غير النشط
            if (!includeInactive)
                query = query.Where(r => r.Status != 3);

            if (supplierId.HasValue)
                query = query.Where(r => r.SupplierId == supplierId.Value);

            if (from.HasValue)
                query = query.Where(r => r.ReturnDate >= DateOnly.FromDateTime(from.Value));

            if (to.HasValue)
                query = query.Where(r => r.ReturnDate <= DateOnly.FromDateTime(to.Value));

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(r =>
                    r.ReturnNo.ToString().Contains(s) ||
                    (r.SupplierName != null && r.SupplierName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                    (r.Notes != null && r.Notes.Contains(s, StringComparison.OrdinalIgnoreCase)));
            }

            return Task.FromResult(Result<IReadOnlyList<PurchaseReturnDto>>.Success(
                query.OrderByDescending(r => r.ReturnDate).ThenByDescending(r => r.ReturnNo).ToList().AsReadOnly()));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<IReadOnlyList<PurchaseReturnDto>>.Failure(UnexpectedError));
        }
    }

    public Task<Result<PurchaseReturnDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var item = MockReturnsData.PurchaseReturns.FirstOrDefault(r => r.Id == id);
            return item is null
                ? Task.FromResult(Result<PurchaseReturnDto>.Failure(NotFoundError))
                : Task.FromResult(Result<PurchaseReturnDto>.Success(item));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<PurchaseReturnDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<PurchaseReturnDto>> CreateAsync(CreatePurchaseReturnRequest r, CancellationToken ct = default)
    {
        try
        {
            // RULE-N167 — الفاتورة الأصلية (عند الربط بها): موجودة · غير ملغاة · مرحّلة — نفس رفض PurchaseReturnService.CreateAsync.
            // G7-F2 (Major #2/Major #5) — نظير PurchaseReturnService.CreateAsync:126-138
            if (r.PurchaseInvoiceId is int linkedInvoiceId)
            {
                var originalInvoice = MockPurchasesData.Purchases.FirstOrDefault(p => p.Id == linkedInvoiceId);
                if (originalInvoice is null)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(OriginalInvoiceNotFoundError));

                if (originalInvoice.Status == (byte)InvoiceStatus.Cancelled)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(CancelledOriginalInvoiceMessage));

                if (originalInvoice.Status != (byte)InvoiceStatus.Posted)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(OriginalInvoiceNotPostedError));

                // G7-F2 (Major #5): المورد يُشتق من الفاتورة الأصلية — ورفض طلباً بمورد مختلف (أثر رصيد المورد)
                if (r.SupplierId > 0 && r.SupplierId != originalInvoice.SupplierId)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(SupplierMismatchMessage));
            }

            // RULE-N167 — الرفض نفسه الذي سيرفضه الباك-إند: كمية صفر/سالبة · إرجاع أكبر من المشترى.
            foreach (var line in r.Items)
            {
                if (line.Quantity <= 0m)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(ZeroQuantityError));

                var purchasedQuantity = PurchasedQuantityOf(line);
                if (purchasedQuantity <= 0m)
                    continue; // لا يوجد بند مشترى مرجعي في البيانات الأولية ⇒ لا مقارنة

                if (ReturnedQuantityOf(line) + line.Quantity > purchasedQuantity)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(OverPurchasedError));
            }

            // D-08 — رقم المرتجع المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (r.ReturnNo is int requestedReturnNo)
            {
                if (requestedReturnNo <= 0)
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));
                if (MockReturnsData.PurchaseReturns.Any(x => x.ReturnNo == requestedReturnNo))
                    return Task.FromResult(Result<PurchaseReturnDto>.Failure("رقم المرتجع مستخدم بالفعل"));
            }

            var nextId = MockReturnsData.PurchaseReturns.Count == 0
                ? 1
                : MockReturnsData.PurchaseReturns.Max(x => x.Id) + 1;

            var nextReturnNo = r.ReturnNo is int enteredReturnNo && enteredReturnNo > 0
                ? enteredReturnNo
                : (MockReturnsData.PurchaseReturns.Count == 0
                    ? 2001
                    : MockReturnsData.PurchaseReturns.Max(x => x.ReturnNo) + 1);

            var supplierName = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == r.SupplierId)?.Name
                ?? "مورد غير معروف";

            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);

            var items = r.Items.Select((line, idx) =>
            {
                var productName = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId)?.Name ?? "منتج غير معروف";
                return new PurchaseReturnItemDto(
                    Id: nextId * 100 + idx + 1,
                    ProductId: line.ProductId,
                    ProductName: productName,
                    ProductUnitId: line.ProductUnitId,
                    ProductUnitName: null,
                    Quantity: line.Quantity,
                    UnitCost: line.UnitCost,
                    LineTotal: line.Amount,
                    PurchaseInvoiceLineId: line.PurchaseInvoiceLineId > 0 ? line.PurchaseInvoiceLineId : null);
            }).ToList();

            decimal totalAmount = items.Sum(i => i.LineTotal);
            DateOnly returnDate = r.ReturnDate.HasValue
                ? DateOnly.FromDateTime(r.ReturnDate.Value)
                : DateOnly.FromDateTime(DateTime.Today);

            var purchaseReturn = new PurchaseReturnDto(
                Id: nextId,
                ReturnNo: nextReturnNo,
                WarehouseId: r.WarehouseId,
                WarehouseName: warehouse?.Name ?? "مخزن غير معروف",
                SupplierId: r.SupplierId,
                SupplierName: supplierName,
                PurchaseInvoiceId: r.PurchaseInvoiceId,
                LinkToInvoice: r.PurchaseInvoiceId.HasValue,
                ReturnDate: returnDate,
                SubTotal: totalAmount,
                TotalAmount: totalAmount,
                ReturnedDiscountAmount: 0m,
                ReturnedChargeAmount: 0m,
                DiscountType: (byte)(r.DiscountType ?? DiscountType.Amount),
                DiscountRate: r.DiscountRate,
                Notes: r.Notes,
                Status: 1,
                Items: items.AsReadOnly());

            MockReturnsData.PurchaseReturns.Add(purchaseReturn);
            return Task.FromResult(Result<PurchaseReturnDto>.Success(purchaseReturn));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<PurchaseReturnDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockReturnsData.PurchaseReturns.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure(NotFoundError));

            // G7-F2 (Major #2) — نظير PurchaseReturnService.PostAsync:266-273: الملغى أولاً ثم «المسودة فقط»
            if (existing.Status == 3)
                return Task.FromResult(Result.Failure(CancelledReturnPostMessage));

            if (existing.Status != 1)
                return Task.FromResult(Result.Failure("يمكن فقط ترحيل المرتجعات المسودة"));

            if (existing.Items.Count == 0)
                return Task.FromResult(Result.Failure("لا يمكن ترحيل مرتجع بدون أصناف"));

            // G7-F2 (Major #2) — نظير PurchaseReturnService.PostAsync:276-289: الفاتورة الأصلية تُقرأ بلا فلتر
            if (existing.PurchaseInvoiceId is int originalInvoiceId)
            {
                var originalInvoice = MockPurchasesData.Purchases.FirstOrDefault(p => p.Id == originalInvoiceId);
                if (originalInvoice is null)
                    return Task.FromResult(Result.Failure(OriginalInvoiceNotFoundError));

                if (originalInvoice.Status == (byte)InvoiceStatus.Cancelled)
                    return Task.FromResult(Result.Failure(CancelledOriginalInvoicePostMessage));

                // S-2 (Major #3) — لا يُرحَّل مرتجع على فاتورة شراء أصلية غير مرحّلة
                if (originalInvoice.Status != (byte)InvoiceStatus.Posted)
                    return Task.FromResult(Result.Failure(NonPostedOriginalInvoicePostError));
            }

            // RULE-N167 + RULE-N217 — نفس حارس BLL: صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء في سطر فاتورة
            // الشراء الأصلية (أو مرتجع مستقل بلا فاتورة) يُرفض ترحيله بنص الرفض الحرفي قبل أي كتابة.
            if (!_TryValidateReturnExpiry(existing, out var expiryError))
                return Task.FromResult(Result.Failure(expiryError));

            var index = MockReturnsData.PurchaseReturns.IndexOf(existing);

            // التحقق أولاً ثم الحركة: لا خصم جزئي — الترحيل هو النقطة الوحيدة التي تُخرج بضاعة
            var quantities = QuantitiesOf(existing);
            if (!MockStockLedger.HasSufficientStock(quantities))
                return Task.FromResult(Result.Failure(InsufficientStockMessage));

            // الحركة تحمل سياقها الحقيقي: نوع «مرتجع شراء» + مخزن المرتجع + رقمه + تاريخه
            MockStockLedger.Apply(quantities,
                direction: -1,
                type: InventoryTxType.PurchaseReturn,
                warehouseId: (short)existing.WarehouseId,
                reference: existing.ReturnNo.ToString(CultureInfo.InvariantCulture),
                date: existing.ReturnDate.ToDateTime(TimeOnly.MinValue));

            MockReturnsData.PurchaseReturns[index] = existing with { Status = 2 };
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure(UnexpectedError));
        }
    }

    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockReturnsData.PurchaseReturns.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure(NotFoundError));

            // G7-F2 — نظير PurchaseReturnService.CancelAsync:516 (لفظ «ملغي» للشراء)
            if (existing.Status == 3)
                return Task.FromResult(Result.Failure(CancelledReturnCancelMessage));

            // RULE-N167 + RULE-N217 — الحارس نفسه في الإلغاء (مطابق لـ PurchaseReturnService.CancelAsync:557-568):
            // استعادة دفعة المرتجع المرحّل تتطلّب تاريخ انتهاء سطر فاتورة الشراء الأصلية — للمرحّل (Status = 2) فقط؛
            // المسودة لم تُخرج شيئاً فلا يُشترط تاريخها (تماماً كما MockSalesReturnDesktopService.cs:280).
            if (existing.Status == 2 && !_TryValidateReturnExpiry(existing, out var expiryError))
                return Task.FromResult(Result.Failure(expiryError));

            var index = MockReturnsData.PurchaseReturns.IndexOf(existing);

            // الإلغاء يعكس الأثر مرة واحدة فقط على المرتجع المرحّل (البضاعة تعود إلى المخزن)؛
            // والمسودة لم تُخرج شيئاً فلا يُضاف لها شيء.
            // قيد عكسي (تسوية): النوع الذي يحفظ إشارة الكمية — مع رقم المرتجع ومخزنه
            if (existing.Status == 2)
                MockStockLedger.Apply(QuantitiesOf(existing),
                    direction: +1,
                    type: InventoryTxType.Adjustment,
                    warehouseId: (short)existing.WarehouseId,
                    reference: existing.ReturnNo.ToString(CultureInfo.InvariantCulture),
                    date: existing.ReturnDate.ToDateTime(TimeOnly.MinValue));

            MockReturnsData.PurchaseReturns[index] = existing with { Status = 3 };
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure(UnexpectedError));
        }
    }

    // ═══════════════════════════════════════════════
    // مساعدات المقارنة مع فواتير المشتريات (RULE-N167)
    // ═══════════════════════════════════════════════

    /// <summary>الكمية المشتراة: من بند الفاتورة المرجعي إن حُدِّد، وإلا لكل بنود الصنف في فواتير المشتريات.</summary>
    private static decimal PurchasedQuantityOf(CreatePurchaseReturnItemRequest line)
    {
        var purchaseLines = MockPurchasesData.Purchases.SelectMany(p => p.Items);

        return line.PurchaseInvoiceLineId > 0
            ? purchaseLines.Where(l => l.Id == line.PurchaseInvoiceLineId).Sum(l => l.Quantity)
            : purchaseLines.Where(l => l.ProductId == line.ProductId).Sum(l => l.Quantity);
    }

    /// <summary>الكمية المرتجعة سابقاً في المرتجعات غير الملغاة (3 = ملغي).</summary>
    private static decimal ReturnedQuantityOf(CreatePurchaseReturnItemRequest line)
    {
        var returnedItems = MockReturnsData.PurchaseReturns
            .Where(r => r.Status != 3)
            .SelectMany(r => r.Items);

        return line.PurchaseInvoiceLineId > 0
            ? returnedItems.Where(i => i.PurchaseInvoiceLineId == line.PurchaseInvoiceLineId).Sum(i => i.Quantity)
            : returnedItems.Where(i => i.ProductId == line.ProductId).Sum(i => i.Quantity);
    }

    /// <summary>مجاميع كميات هذا المرتجع لكل صنف — تُستهلك في الترحيل والإلغاء.</summary>
    private static Dictionary<int, decimal> QuantitiesOf(PurchaseReturnDto purchaseReturn)
        => MockStockLedger.QuantitiesByProduct(
            ((IEnumerable<PurchaseReturnItemDto>?)purchaseReturn.Items ?? Array.Empty<PurchaseReturnItemDto>())
                .Select(i => (i.ProductId, i.Quantity)));

    /// <summary>
    /// RULE-N167 + RULE-N217 — الحارس الواحد للملف (يستهلكه <see cref="PostAsync"/> و<see cref="CancelAsync"/> معاً):
    /// صنف <c>TrackExpiry = true</c> بلا تاريخ انتهاء في سطر فاتورة الشراء الأصلية (أو مرتجع مستقل بلا
    /// فاتورة أصل) يُرفض بنص BLL الحرفي (<c>PurchaseReturnService.ResolveLineExpiryAsync</c>) قبل أي كتابة.
    /// صنف «ينتهي؟ = لا» لا يُرفض.
    /// </summary>
    private static bool _TryValidateReturnExpiry(PurchaseReturnDto purchaseReturn, out string error)
    {
        error = string.Empty;

        var invoice = purchaseReturn.PurchaseInvoiceId is int invoiceId
            ? MockPurchasesData.Purchases.FirstOrDefault(p => p.Id == invoiceId)
            : null;
        IReadOnlyList<PurchaseInvoiceLineDto> invoiceLines = invoice?.Items ?? Array.Empty<PurchaseInvoiceLineDto>();

        foreach (var item in purchaseReturn.Items ?? Array.Empty<PurchaseReturnItemDto>())
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is not { TrackExpiry: true })
                continue;

            var originalLine = item.PurchaseInvoiceLineId is int lineId
                ? invoiceLines.FirstOrDefault(l => l.Id == lineId)
                : null;
            if (originalLine?.ExpiryDate != null)
                continue;

            error = $"تاريخ انتهاء الصلاحية مطلوب للصنف «{product.Name}» — الصنف مسجّل أنه ينتهي";
            return false;
        }

        return true;
    }
}
