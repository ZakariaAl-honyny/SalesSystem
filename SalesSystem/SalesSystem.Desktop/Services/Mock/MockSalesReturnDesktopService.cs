using System.Globalization;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using InventoryTxType = SalesSystem.Common.Enums.InventoryTransactionType;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة مرتجعات المبيعات — تعيد بيانات من MockReturnsData.
/// <para>
/// <b>تكافؤ المحاكاة (RULE-N167):</b> ترفض ما سترفضه طبقة الأعمال في المرحلة ب —
/// كمية إرجاع غير موجبة · كمية إرجاع أكبر من الكمية المباعة (ناقص ما سبق إرجاعه)
/// — برسائل عربية عبر <see cref="Result.Failure"/>، مع بقاء رفض الترحيل/الإلغاء القائم.
/// </para>
/// <para>
/// <b>أثر المخزون:</b> الثابت الملزم — رصيد بيانات التجربة يعكس المرتجعات
/// <b>المرحّلة وغير الملغاة</b> فقط: حفظ المرتجع كمسودة (<c>Status = 1</c>) لا يعيد أي بضاعة،
/// و<see cref="PostAsync"/> هو ما يُعيد الكميات إلى المخزن، و<see cref="CancelAsync"/> يخصمها
/// مرة أخرى فقط إن كان المرتجع مرحّلاً.
/// </para>
/// </summary>
public class MockSalesReturnDesktopService : ISalesReturnDesktopService
{
    // ═══════════════════════════════════════════════
    // رسائل الرفض العربية — نص واحد لكل قاعدة (RULE-N169)
    // ═══════════════════════════════════════════════
    private const string ZeroQuantityMessage = "الكمية يجب أن تكون أكبر من صفر";
    private const string MissingInvoiceMessage = "فاتورة المبيعات الأصلية مطلوبة";
    private const string EmptyItemsMessage = "يجب إضافة أصناف للمرتجع";
    private const string InvoiceNotFoundMessage = "الفاتورة الأصلية غير موجودة";
    // G6-F1 — نص SalesReturnService.PostCoreAsync:219 حرفياً (RULE-N167): لا يُرحَّل مرتجع على فاتورة أصلية ملغاة
    private const string CancelledOriginalInvoiceMessage = "الفاتورة الأصلية ملغاة — لا يمكن ترحيل مرتجع عليها";
    private const string LineRequiredMessage = "بند الفاتورة الأصلية مطلوب";
    private const string LineNotInInvoiceMessage = "المنتج غير موجود في الفاتورة الأصلية";
    private const string CustomerRequiredMessage = "العميل مطلوب.";

    /// <summary>نص واحد مشترك لأي رفض بسبب نقص المخزون (بيت الأثر الواحد — RULE-N169).</summary>
    private const string InsufficientStockMessage = MockStockLedger.ShortageMessage;

    private const string UnexpectedErrorMessage = "تعذر إتمام العملية في وضع التجربة. يرجى إعادة المحاولة.";

    public Task<Result<IReadOnlyList<SalesReturnDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        int? customerId = null, bool includeInactive = false, CancellationToken ct = default)
    {
        IEnumerable<SalesReturnDto> query = MockReturnsData.SalesReturns;

        // RULE-N167 — تكافؤ مع BLL: الملغاة (Status = 3) تُخفى ما لم يُطلب إظهار غير النشط
        if (!includeInactive)
            query = query.Where(r => r.Status != 3);

        if (customerId.HasValue)
            query = query.Where(r => r.CustomerId == customerId.Value);

        // G6-F1 — نظير SalesReturnService.GetAllAsync:71-82: المقارنة بالتاريخ فقط (`ReturnDate.Date`)
        if (from.HasValue)
            query = query.Where(r => r.ReturnDate.Date >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(r => r.ReturnDate.Date <= to.Value.Date);

        // G6-F1 — نفس حقول بحث BLL: الرقم أو اسم العميل أو الملاحظات (لا سبب الإرجاع)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(r =>
                r.ReturnNo.ToString().Contains(s) ||
                (r.CustomerName != null && r.CustomerName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (r.Notes != null && r.Notes.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        return Task.FromResult(Result<IReadOnlyList<SalesReturnDto>>.Success(
            query.OrderByDescending(r => r.ReturnDate).ThenByDescending(r => r.ReturnNo).ToList().AsReadOnly()));
    }

    public Task<Result<SalesReturnDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = MockReturnsData.SalesReturns.FirstOrDefault(r => r.Id == id);
        return item is null
            ? Task.FromResult(Result<SalesReturnDto>.Failure("مرتجع المبيعات غير موجود"))
            : Task.FromResult(Result<SalesReturnDto>.Success(item));
    }

    public Task<Result<SalesReturnDto>> CreateAsync(CreateSalesReturnRequest r, CancellationToken ct = default)
    {
        try
        {
            // ── تكافؤ المحاكاة: كل رفض طبقة الأعمال قبل أي كتابة (RULE-N167) ──
            string? validationError = ValidateReturn(r, out SalesInvoiceDto? invoice, out int customerId);
            if (validationError is not null || invoice is null)
                return Task.FromResult(Result<SalesReturnDto>.Failure(validationError ?? InvoiceNotFoundMessage));

            // D-08 — رقم المرتجع المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (r.ReturnNo is int requestedReturnNo)
            {
                if (requestedReturnNo <= 0)
                    return Task.FromResult(Result<SalesReturnDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));
                if (MockReturnsData.SalesReturns.Any(x => x.ReturnNo == requestedReturnNo))
                    return Task.FromResult(Result<SalesReturnDto>.Failure("رقم المرتجع مستخدم بالفعل"));
            }

            var invoiceLines = invoice.Items ?? Array.Empty<SalesInvoiceLineDto>();
            var requestLines = r.Items!;

            var nextId = MockReturnsData.SalesReturns.Count == 0
                ? 1
                : MockReturnsData.SalesReturns.Max(x => x.Id) + 1;

            var nextReturnNo = r.ReturnNo is int enteredReturnNo && enteredReturnNo > 0
                ? enteredReturnNo
                : (MockReturnsData.SalesReturns.Count == 0
                    ? 1001
                    : MockReturnsData.SalesReturns.Max(x => x.ReturnNo) + 1);

            var customerName = MockData.Customers.FirstOrDefault(c => c.Id == customerId)?.Name ?? "عميل نقدي";

            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == r.WarehouseId);

            // F-10-4 — مبلغ كل بند من **سطر الفاتورة الأصلية** لا من سعر/خصم أرسله العميل:
            // Amount = round((originalLine.LineTotal ÷ originalLine.Quantity) × Quantity, 2, AwayFromZero)
            var items = requestLines.Select((line, idx) =>
            {
                var originalLine = invoiceLines.First(l => l.Id == line.SalesInvoiceLineId);
                var productName = MockData.Products.FirstOrDefault(p => p.Id == originalLine.ProductId)?.Name ?? "منتج غير معروف";

                decimal amount = MockInvoiceMath.Money(
                    (originalLine.LineTotal / originalLine.Quantity) * line.Quantity);
                decimal unitPrice = line.Quantity > 0m
                    ? MockInvoiceMath.Money(amount / line.Quantity)
                    : 0m;

                return new SalesReturnItemDto(
                    Id: idx + 1,
                    ProductId: originalLine.ProductId,
                    ProductUnitId: originalLine.ProductUnitId,
                    ProductName: productName,
                    Quantity: line.Quantity,
                    UnitPrice: unitPrice,
                    DiscountAmount: 0m,
                    LineTotal: amount,
                    Mode: line.Mode);
            }).ToList();

            // ربط بنود المرتجع ببنود الفاتورة الأصلية — تجميع الكميات التراكمي بالـ SalesInvoiceLineId (لا بالصنف)
            MockSalesReturnLineLinks.Set(nextId, requestLines.Select(l => l.SalesInvoiceLineId).ToList());

            decimal totalAmount = MockInvoiceMath.Money(items.Sum(i => i.LineTotal));

            var salesReturn = new SalesReturnDto(
                Id: nextId,
                ReturnNo: nextReturnNo,
                WarehouseId: r.WarehouseId,
                WarehouseName: warehouse?.Name ?? "مخزن غير معروف",
                CustomerId: customerId,
                CustomerName: customerName,
                SalesInvoiceId: invoice.Id,
                ReturnDate: r.ReturnDate ?? DateTime.Today,
                SubTotal: totalAmount,
                DiscountAmount: 0m,
                TotalAmount: totalAmount,
                ReturnedDiscountAmount: 0m,
                ReturnedChargeAmount: 0m,
                Notes: r.Notes,
                ReturnReason: r.ReturnReason,
                Status: 1,
                CashBoxId: null,
                CashBoxName: null,
                RefundAmount: 0m,
                Items: items.AsReadOnly());

            MockReturnsData.SalesReturns.Add(salesReturn);
            return Task.FromResult(Result<SalesReturnDto>.Success(salesReturn));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر حفظ مرتجع المبيعات (محاكاة)");
            return Task.FromResult(Result<SalesReturnDto>.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockReturnsData.SalesReturns.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("مرتجع المبيعات غير موجود"));

            if (existing.Status == 2)
                return Task.FromResult(Result.Failure("المرتجع مرحّل بالفعل"));

            // G6-F1 — نص SalesReturnService.PostCoreAsync حرفياً (RULE-N167) بعد قراءة الملغى بـIgnoreFilters
            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("مرتجع المبيعات ملغى بالفعل — لا يمكن ترحيله"));

            // G6-F1 — نظير SalesReturnService.PostCoreAsync:231-239: الفاتورة الأصلية تُقرأ بلا فلتر
            // (غير موجودة · ملغاة · غير مرحّلة) فيُرفض الترحيل بالنص الحرفي
            if (existing.SalesInvoiceId is int originalInvoiceId)
            {
                var originalInvoice = MockData.Invoices.FirstOrDefault(i => i.Id == originalInvoiceId);
                if (originalInvoice is null)
                    return Task.FromResult(Result.Failure("فاتورة المبيعات الأصلية غير موجودة"));

                if (originalInvoice.Status == 3)
                    return Task.FromResult(Result.Failure(CancelledOriginalInvoiceMessage));

                // S-2 (Major #3) — نظير SalesReturnService.PostCoreAsync:246-249
                if (originalInvoice.Status != 2)
                    return Task.FromResult(Result.Failure(
                        "لا يمكن ترحيل مرتجع على فاتورة بيع أصلية غير مرحّلة — يجب ترحيل الفاتورة الأصلية أولاً"));
            }

            // RULE-N167 + RULE-N217 — نفس حارس BLL: صنف «ينتهي؟ = نعم» بلا تاريخ انتهاء في سطر الفاتورة
            // الأصلية يُرفض ترحيله بنص الرفض الحرفي قبل أي كتابة على المخزون.
            if (!_TryValidateReturnExpiry(existing, out var expiryError))
                return Task.FromResult(Result.Failure(expiryError));

            var index = MockReturnsData.SalesReturns.IndexOf(existing);

            // الترحيل هو النقطة الوحيدة التي تُحرّك المخزون: بضاعة مرتجعة تعود إلى المخزن
            // الحركة تحمل سياقها الحقيقي: نوع «مرتجع بيع» + مخزن المرتجع + رقمه + تاريخه
            MockStockLedger.Apply(QuantitiesOf(existing),
                direction: +1,
                type: InventoryTxType.SaleReturn,
                warehouseId: (short)existing.WarehouseId,
                reference: existing.ReturnNo.ToString(CultureInfo.InvariantCulture),
                date: existing.ReturnDate);

            // F-10-3 — المبالغ المتناسبة مع الفاتورة الأصلية (نفس حساب SalesReturnService.PostAsync)،
            // ثم الاسترداد بالمعادلة المعتمدة: max(0, round(TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount, 2)).
            decimal returnedDiscount = existing.ReturnedDiscountAmount;
            decimal returnedCharge = existing.ReturnedChargeAmount;
            if (existing.SalesInvoiceId is int sourceInvoiceId)
            {
                var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == sourceInvoiceId);
                if (invoice is not null && invoice.SubTotal > 0m)
                {
                    decimal ratio = existing.TotalAmount / invoice.SubTotal;
                    returnedDiscount = MockInvoiceMath.Money(invoice.DiscountAmount * ratio);
                    returnedCharge = MockInvoiceMath.Money(invoice.OtherCharges * ratio);
                }
            }

            decimal refundAmount = Math.Max(0m, MockInvoiceMath.Money(
                existing.TotalAmount - returnedDiscount + returnedCharge));

            MockReturnsData.SalesReturns[index] = existing with
            {
                Status = 2,
                ReturnedDiscountAmount = returnedDiscount,
                ReturnedChargeAmount = returnedCharge,
                RefundAmount = refundAmount
            };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر ترحيل مرتجع المبيعات (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockReturnsData.SalesReturns.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("مرتجع المبيعات غير موجود"));

            // G6-F1 — نص SalesReturnService.CancelAsync حرفياً (RULE-N167)
            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("مرتجع المبيعات ملغى بالفعل"));

            // RULE-N167 + RULE-N217 — الحارس نفسه في الإلغاء (المرتجع المُرحَّل فقط — نظير isPosted في الحقيقي):
            // استعادة دفعة المرتجع المرحّل/خصم المخزون تتطلّب تاريخ انتهاء سطر الفاتورة الأصلية لصنف «ينتهي؟ = نعم».
            if (existing.Status == 2 && !_TryValidateReturnExpiry(existing, out var expiryError))
                return Task.FromResult(Result.Failure(expiryError));

            var index = MockReturnsData.SalesReturns.IndexOf(existing);

            // الإلغاء يعكس الأثر مرة واحدة فقط على المرتجع المرحّل (البضاعة تخرج ثانية)؛
            // والمسودة لم تُدخل شيئاً فلا يُخصم لها شيء.
            if (existing.Status == 2)
            {
                var quantities = QuantitiesOf(existing);

                // تكافؤ الرفض: لا رصيد سالباً (CHECK (Quantity >= 0)) — يُفحص قبل أي حركة
                if (!MockStockLedger.HasSufficientStock(quantities))
                    return Task.FromResult(Result.Failure(InsufficientStockMessage));

                // G6-F1 — تكافؤ النوع مع الحقيقي (SalesReturnService.CancelAsync:577): Sale — مع رقم المرتجع ومخزنه
                MockStockLedger.Apply(quantities,
                    direction: -1,
                    type: InventoryTxType.Sale,
                    warehouseId: (short)existing.WarehouseId,
                    reference: existing.ReturnNo.ToString(CultureInfo.InvariantCulture),
                    date: existing.ReturnDate);
            }

            MockReturnsData.SalesReturns[index] = existing with { Status = 3 };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر إلغاء مرتجع المبيعات (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    // ═══════════════════════════════════════════════
    // التحقق — رفض واحد يسبق الكتابة (RULE-N167)
    // ═══════════════════════════════════════════════
    /// <summary>
    /// نفس رفض SalesReturnService.CreateAsync (F-10-1/2/4): مرجع الفاتورة الأصلية إلزامي · أصناف غير فارغة ·
    /// كل بند يشير لبند أصلي صحيح · كمية &gt; صفر · المجموع التراكمي للمرتجعات غير الملغاة لنفس **السطر**
    /// (بالـ SalesInvoiceLineId لا بالصنف) لا يتجاوز الكمية المباعة. يعيد نص الرفض أو <c>null</c>،
    /// ويُخرج الفاتورة الأصلية والعميل المشتق منها (إن وصل CustomerId فارغاً/صفراً — #7).
    /// </summary>
    private static string? ValidateReturn(
        CreateSalesReturnRequest r, out SalesInvoiceDto? invoice, out int customerId)
    {
        invoice = null;
        customerId = 0;

        if (r.SalesInvoiceId is not int invoiceId || invoiceId <= 0)
            return MissingInvoiceMessage;

        if (r.Items is null || r.Items.Count == 0)
            return EmptyItemsMessage;

        invoice = MockData.Invoices.FirstOrDefault(i => i.Id == invoiceId);
        if (invoice is null)
            return InvoiceNotFoundMessage;

        // G6-F1 — تكافؤ الرفض مع SalesReturnService.CreateAsync: الفاتورة الأصلية الملغاة تُرفض برسالتها (RULE-N167)
        if (invoice.Status == 3)
            return "الفاتورة الأصلية ملغاة — لا يمكن إنشاء مرتجع عليها";

        // تكافؤ الرفض مع SalesReturnService.CreateAsync: لا مرتجع على فاتورة أصلية غير مرحّلة (RULE-N167)
        if (invoice.Status != 2)
            return "لا يمكن إنشاء مرتجع على فاتورة بيع غير مرحّلة — يجب أن تكون الفاتورة الأصلية مرحّلة";

        // G7-F2 (Major #5) — نظير SalesReturnService.CreateAsync:127-128: الطرف يُشتق من الفاتورة الأصلية
        // ويُرفض طلباً بعميل مختلف (أثر رصيد العميل)
        if (r.CustomerId is > 0 && r.CustomerId.Value != invoice.CustomerId)
            return "العميل المرسل لا يطابق عميل الفاتورة الأصلية";

        // العميل يُشتق من الفاتورة الأصلية إن وصل null/0 (الخدمة: customerId <= 0 ⇒ invoice.CustomerId)
        customerId = r.CustomerId.GetValueOrDefault();
        if (customerId <= 0) customerId = invoice.CustomerId;
        if (customerId <= 0)
            return CustomerRequiredMessage;

        IReadOnlyList<SalesInvoiceLineDto> invoiceLines = invoice.Items ?? Array.Empty<SalesInvoiceLineDto>();

        // المجموع التراكمي للمرتجعات غير الملغاة لنفس سطر الفاتورة (F-10-2)
        var alreadyReturned = GetReturnedQuantitiesPerLine(invoice, invoiceLines);
        var requestedPerLine = new Dictionary<int, decimal>();

        foreach (var item in r.Items)
        {
            if (item.SalesInvoiceLineId <= 0)
                return LineRequiredMessage;

            if (item.Quantity <= 0m)
                return ZeroQuantityMessage;

            var originalLine = invoiceLines.FirstOrDefault(l => l.Id == item.SalesInvoiceLineId);
            if (originalLine is null)
                return LineNotInInvoiceMessage;

            decimal newTotal = requestedPerLine.GetValueOrDefault(item.SalesInvoiceLineId) + item.Quantity;
            if (alreadyReturned.GetValueOrDefault(item.SalesInvoiceLineId) + newTotal > originalLine.Quantity + 0.0001m)
                return $"الكمية المرتجعة للمنتج أكبر من الكمية المباعة ({originalLine.Quantity})";

            requestedPerLine[item.SalesInvoiceLineId] = newTotal;
        }

        return null;
    }

    /// <summary>
    /// مجموع الكميات المرتجعة (غير الملغاة) لكل بند فاتورة أصلية — بالـ SalesInvoiceLineId (F-10-2).
    /// الربط يُقرأ من MockSalesReturnLineLinks للمرتجعات المنشأة في المحاكاة، أو يُستنتج للبيانات الأولية.
    /// </summary>
    private static Dictionary<int, decimal> GetReturnedQuantitiesPerLine(
        SalesInvoiceDto invoice, IReadOnlyList<SalesInvoiceLineDto> invoiceLines)
    {
        var totals = new Dictionary<int, decimal>();

        foreach (var salesReturn in MockReturnsData.SalesReturns
                     .Where(x => x.SalesInvoiceId == invoice.Id && x.Status != 3))
        {
            var items = salesReturn.Items ?? Array.Empty<SalesReturnItemDto>();
            for (int i = 0; i < items.Count; i++)
            {
                int lineId = MockSalesReturnLineLinks.LineIdAt(salesReturn, i, invoiceLines);
                if (lineId <= 0) continue;

                totals[lineId] = totals.GetValueOrDefault(lineId) + items[i].Quantity;
            }
        }

        return totals;
    }

    /// <summary>مجاميع كميات هذا المرتجع لكل صنف — تُستهلك في الترحيل والإلغاء.</summary>
    private static Dictionary<int, decimal> QuantitiesOf(SalesReturnDto salesReturn)
        => MockStockLedger.QuantitiesByProduct(
            ((IEnumerable<SalesReturnItemDto>?)salesReturn.Items ?? Array.Empty<SalesReturnItemDto>())
                .Select(i => (i.ProductId, i.Quantity)));

    /// <summary>
    /// RULE-N167 + RULE-N217 — الحارس الواحد للملف (يستهلكه <see cref="PostAsync"/> و<see cref="CancelAsync"/> معاً):
    /// صنف <c>TrackExpiry = true</c> بلا تاريخ انتهاء في سطر الفاتورة الأصلية يُرفض بنص BLL الحرفي
    /// (<c>SalesReturnService.ResolveLineExpiryAsync</c>) قبل أي كتابة. صنف «ينتهي؟ = لا» لا يُرفض.
    /// </summary>
    private static bool _TryValidateReturnExpiry(SalesReturnDto salesReturn, out string error)
    {
        error = string.Empty;

        var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == salesReturn.SalesInvoiceId);
        IReadOnlyList<SalesInvoiceLineDto> invoiceLines = invoice?.Items ?? Array.Empty<SalesInvoiceLineDto>();

        foreach (var item in salesReturn.Items ?? Array.Empty<SalesReturnItemDto>())
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product is not { TrackExpiry: true })
                continue;

            var originalLine = invoiceLines.FirstOrDefault(
                                   l => l.ProductId == item.ProductId && l.ProductUnitId == item.ProductUnitId)
                               ?? invoiceLines.FirstOrDefault(l => l.ProductId == item.ProductId);
            if (originalLine?.ExpiryDate != null)
                continue;

            error = $"تاريخ انتهاء الصلاحية مطلوب للصنف «{product.Name}» — الصنف مسجّل أنه ينتهي";
            return false;
        }

        return true;
    }
}
