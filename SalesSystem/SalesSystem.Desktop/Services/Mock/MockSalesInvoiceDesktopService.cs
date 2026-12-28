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
/// محاكاة خدمة فواتير البيع — تدعم CRUD + ترحيل + إلغاء.
/// <para>
/// <b>تكافؤ المحاكاة (RULE-N167):</b> ترفض ما سترفضه طبقة الأعمال في المرحلة ب —
/// فاتورة بلا أصناف · كمية غير موجبة · سعر غير موجب · مدفوع أكبر من الإجمالي ·
/// كمية تتجاوز المخزون المتاح · تعديل/ترحيل فاتورة مرحلة — كلها برسائل عربية عبر <see cref="Result.Failure"/>،
/// ولا تُحفظ الفاتورة جزئياً (التحقق يسبق أي كتابة).
/// </para>
/// <para>
/// <b>أثر المخزون (RULE-N167):</b> الثابت الملزم — رصيد بيانات التجربة (<c>MockData.Products.CurrentStock</c>)
/// يعكس المستندات <b>المرحّلة وغير الملغاة</b> فقط: الحفظ كمسودة (<c>Status = 1</c>) لا يحرّك أي رصيد،
/// والخصم يقع <b>مرة واحدة</b> في <see cref="PostAsync"/> عند نجاح الانتقال مسودة → مرحلة.
/// و<see cref="CancelAsync"/> يرفض إلغاء الفاتورة المُرحَّلة بنفس نص الخدمة الحقيقية (RULE-N263): تُعكس بمرتجع بيع
/// (كامل أو جزئي) — فالإلغاء للمسودة فقط (وهي لم تخصم شيئاً فلا يُعاد لها شيء). وكل حركة تُسجَّل في سجل الحركات الواحد
/// (<c>MockStockLedger</c>) بنوع «بيع» ومخزن الفاتورة ورقمها — فتُقرأ في شاشة الحركات والتقارير.
/// </para>
/// <para>
/// <b>مطابقة الحقيقي (G6):</b> «الكل» في <see cref="GetAllAsync"/> يستبعد الملغاة وفلتر «ملغاة» يُعيدها (G6-M6) ·
/// <see cref="CreateAsync"/> يُرحّل تلقائياً بعد الحفظ إذا كان <c>MockData.SalesAutoPost</c> مفعّلاً (G6-M9) ·
/// والبحث يشمل Id/InvoiceNo والعميل والبيان واسم الصنف في السطور (G6-M7).
/// </para>
/// </summary>
public class MockSalesInvoiceDesktopService : ISalesInvoiceDesktopService
{
    // ═══════════════════════════════════════════════
    // رسائل الرفض العربية — نص واحد لكل قاعدة (RULE-N169)
    // ═══════════════════════════════════════════════
    private const string EmptyLinesMessage = "لا يمكن حفظ الفاتورة بدون أصناف";
    private const string ZeroQuantityMessage = "الكمية يجب أن تكون أكبر من صفر";
    private const string ZeroPriceMessage = "السعر يجب أن يكون أكبر من صفر";
    // G6 — نص SalesService.CancelAsync حرفياً (RULE-N263): لا تُلغى فاتورة البيع المُرحَّلة
    private const string PostedInvoiceCancelMessage = "لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)";
    // G6-F1/F7 — نصوص SalesService.CreateAsync حرفياً (RULE-N167)
    private const string DraftsDisabledMessage = "السماح بالمسودات معطّل — يرجى الترحيل مباشرة";
    private const string CustomerNotFoundMessage = "العميل غير موجود";
    private const string CashBoxNotFoundMessage = "الصندوق غير موجود";
    // رسائل الخصم/الإجمالي/الدفع المشتركة في البيت الواحد MockInvoiceMath (Minor #9)

    /// <summary>نص واحد مشترك لأي رفض بسبب نقص المخزون (بيت الأثر الواحد — RULE-N169).</summary>
    private const string InsufficientStockMessage = MockStockLedger.ShortageMessage;

    private const string UnexpectedErrorMessage = "تعذر إتمام العملية في وضع التجربة. يرجى إعادة المحاولة.";

    /// <summary>حالة المستند كما في <c>InvoiceStatus</c> (RULE-019) — المرحّل = 2 والملغى = 3 (للفلترة وحرّاس الإلغاء).</summary>
    private const byte PostedStatus = 2;
    private const byte CancelledStatus = 3;

    /// <summary>
    /// G6-F1/F7 — نظير مفتاح <c>AllowDrafts</c> في <c>SystemSettings</c> (DbSeeder: <c>"true"</c>):
    /// طلب الحفظ كمسودة صريح (<c>SaveAsDraft = true</c>) يُرفض إن كان معطّلاً بنفس نص الخدمة الحقيقية (RULE-N167).
    /// يُعلَن هنا لأن <c>MockData</c> خارج القائمة المغلقة لهذه الموجة.
    /// </summary>
    public static bool AllowDrafts { get; set; } = true;

    public Task<Result<IReadOnlyList<SalesInvoiceDto>>> GetAllAsync(
        string? search = null, DateTime? from = null, DateTime? to = null,
        byte? status = null, CancellationToken ct = default)
    {
        IEnumerable<SalesInvoiceDto> query = MockData.Invoices;

        // G6-M6 — نظير SalesService.GetAllAsync: «الكل» (status = null) يستبعد الملغاة،
        // و«ملغاة» (3) يُعيد الملغاة فقط، وبقية الحالات تُصفّى بحالة المستند كما هي.
        query = status.HasValue
            ? query.Where(i => i.Status == status.Value)
            : query.Where(i => i.Status != CancelledStatus);

        // G6-F1 — نظير SalesService.GetAllAsync:111-113: المقارنة بالتاريخ فقط (InvoiceDate يحمل وقتاً)
        if (from.HasValue)
            query = query.Where(i => i.InvoiceDate.Date >= from.Value.Date);

        if (to.HasValue)
            query = query.Where(i => i.InvoiceDate.Date <= to.Value.Date);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            // G6-M7 — نظير SalesService.GetAllAsync: مطابقة Id/InvoiceNo الدقيقة عندما يكون نص البحث رقماً،
            // مع بقاء البحث النصي وInvoiceNo الجزئي واسم العميل والبيان واسم الصنف في سطور الفاتورة.
            int? searchId = int.TryParse(s, out int parsedId) ? parsedId : null;
            query = query.Where(i =>
                (searchId.HasValue && (i.Id == searchId.Value || i.InvoiceNo == searchId.Value)) ||
                i.InvoiceNo.ToString().Contains(s) ||
                (i.CustomerName != null && i.CustomerName.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (i.Notes != null && i.Notes.Contains(s, StringComparison.OrdinalIgnoreCase)) ||
                (i.Items ?? Array.Empty<SalesInvoiceLineDto>()).Any(it =>
                    it.ProductName != null && it.ProductName.Contains(s, StringComparison.OrdinalIgnoreCase)));
        }

        return Task.FromResult(Result<IReadOnlyList<SalesInvoiceDto>>.Success(
            query.OrderByDescending(i => i.InvoiceDate).ThenByDescending(i => i.InvoiceNo)
                .Select(WithEffectiveAmounts).ToList().AsReadOnly()));
    }

    public Task<Result<SalesInvoiceDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == id);
        return invoice is null
            ? Task.FromResult(Result<SalesInvoiceDto>.Failure("الفاتورة غير موجودة"))
            : Task.FromResult(Result<SalesInvoiceDto>.Success(WithEffectiveAmounts(invoice)));
    }

    /// <summary>
    /// TASK-086 §16 — نظير <c>MapToDto</c> + <c>CustomerReceiptApplicationCalculator</c> في الباك-إند:
    /// المخزَّن في <c>MockData.Invoices</c> هو «المدفوع عند إنشاء الفاتورة فقط» ولا يُعدَّل
    /// عند إنشاء/إلغاء سند قبض؛ والقيم الفعلية تُحسب عند القراءة من البيت الواحد
    /// <see cref="MockCustomerReceiptsData"/> (المدفوع الفعلي = المخزَّن + تخصيصات السندات المرحّلة ·
    /// المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر) — بلا مسّ للمخزن.
    /// </summary>
    private static SalesInvoiceDto WithEffectiveAmounts(SalesInvoiceDto invoice)
        => invoice with
        {
            PaidAmount = MockCustomerReceiptsData.EffectivePaid(invoice),
            RemainingAmount = MockCustomerReceiptsData.EffectiveRemaining(invoice)
        };

    public async Task<Result<SalesInvoiceDto>> CreateAsync(CreateSalesInvoiceRequest r, CancellationToken ct = default)
    {
        try
        {
            // G6-F1 — فحص مبكر للأصناف قبل أي فحص آخر (نظير SalesService.CreateAsync:146-147)
            if (r.Items is null || r.Items.Count == 0)
                return Result<SalesInvoiceDto>.Failure(EmptyLinesMessage);

            // G6-F1 — حرس AllowDrafts يقيس «هل الناتج مسودة؟» (نظير SalesService.CreateAsync):
            // طلب حفظ مسودة صريح أو تعطيل الترحيل التلقائي (AllowDrafts=false + AutoPost=false ⇒ مسودة بلا ترحيل ⇒ رفض).
            if (!AllowDrafts && (r.SaveAsDraft || !MockData.SalesAutoPost))
                return Result<SalesInvoiceDto>.Failure(DraftsDisabledMessage);

            // D-08 — رقم الفاتورة المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (r.InvoiceNo is int requestedInvoiceNo)
            {
                if (requestedInvoiceNo <= 0)
                    return Result<SalesInvoiceDto>.Failure(DocumentNumberHelper.InvalidNumberMessage);
                if (MockData.Invoices.Any(i => i.InvoiceNo == requestedInvoiceNo))
                    return Result<SalesInvoiceDto>.Failure("رقم الفاتورة مستخدم بالفعل");
            }

            // ── تكافؤ المحاكاة: كل رفض طبقة الأعمال قبل أي كتابة (RULE-N167) ──
            string? validationError = ValidateInvoice(r);
            if (validationError is not null)
                return Result<SalesInvoiceDto>.Failure(validationError);

            var nextId = MockData.Invoices.Count == 0 ? 1 : MockData.Invoices.Max(i => i.Id) + 1;
            var nextInvoiceNo = r.InvoiceNo is int enteredInvoiceNo && enteredInvoiceNo > 0
                ? enteredInvoiceNo
                : (MockData.Invoices.Count == 0 ? 1001 : MockData.Invoices.Max(i => i.InvoiceNo) + 1);
            var customerId = ResolveCustomerId(r);
            var customerName = MockData.Customers.FirstOrDefault(c => c.Id == customerId)?.Name
                ?? (customerId == MockData.DefaultCashCustomerId ? "عميل نقدي" : null);
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);
            var cashBoxName = r.CashBoxId.HasValue
                ? MockData.CashBoxes.FirstOrDefault(c => c.Id == r.CashBoxId.Value)?.Name
                : null;

            var items = BuildItems(r.Items);

            decimal subTotal = items.Sum(i => i.LineTotal);
            MockInvoiceMath.TryResolveHeaderAdjustments(subTotal, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.SalesNegativeChargesMessage,
                out decimal effectiveDiscount, out decimal netTotal, out _);
            decimal remaining = MockInvoiceMath.Money(netTotal - r.PaidAmount);

            var invoice = new SalesInvoiceDto(
                Id: nextId, InvoiceNo: nextInvoiceNo, CustomerId: customerId,
                CustomerName: customerName, WarehouseId: r.WarehouseId,
                WarehouseName: warehouse?.Name ?? "مخزن غير معروف",
                InvoiceDate: r.InvoiceDate ?? DateTime.Today,
                PaymentType: (byte)r.PaymentType, SubTotal: subTotal,
                DiscountAmount: effectiveDiscount, DiscountType: (byte)r.DiscountType,
                DiscountRate: r.DiscountType == DiscountType.Percentage ? r.DiscountRate : null,
                OtherCharges: r.OtherCharges, NetTotal: netTotal,
                PaidAmount: r.PaidAmount, RemainingAmount: remaining,
                Notes: r.Notes, Status: 1,
                CashBoxId: r.CashBoxId, CashBoxName: cashBoxName, Items: items);

            MockData.Invoices.Add(invoice);

            // لا أثر مخزني عند الحفظ: المسودة (Status = 1) لا تحرّك رصيداً — الخصم في PostAsync وحده.

            // G6-M9 — نظير SalesService.CreateAsync: بعد تثبيت المسودة يُرحَّل المستند تلقائياً إذا كان
            // إعداد AutoPostInvoices مفعّلاً (MockData.SalesAutoPost — الافتراضي true كما DbSeeder) —
            // الترحيل يعمل بمعاملته الخاصة بعد الحفظ (RULE-N215). وإن فشل الترحيل تبقى المسودة صالحة ويُعاد بها كما الحقيقي.
            // G6-F1 — «مسودة حقيقية دائماً»: طلب الحفظ كمسودة (SaveAsDraft = true) يتخطّى الترحيل التلقائي — بلا خصم مخزون ولا فشل.
            if (!r.SaveAsDraft && MockData.SalesAutoPost)
            {
                var postResult = await PostAsync(invoice.Id, ct);
                if (postResult.IsSuccess)
                {
                    var posted = MockData.Invoices.FirstOrDefault(i => i.Id == invoice.Id) ?? invoice;
                    return Result<SalesInvoiceDto>.Success(posted);
                }

                Serilog.Log.Warning("فشل الترحيل التلقائي لفاتورة البيع {InvoiceId}: {Error} — تبقى مسودة",
                    invoice.Id, postResult.Error);
            }

            return Result<SalesInvoiceDto>.Success(invoice);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر حفظ فاتورة البيع (محاكاة)");
            return Result<SalesInvoiceDto>.Failure(UnexpectedErrorMessage);
        }
    }

    public Task<Result<SalesInvoiceDto>> UpdateAsync(int id, CreateSalesInvoiceRequest r, CancellationToken ct = default)
    {
        try
        {
            // G6-F1 — نفس الفحص المبكر للأصناف في CreateAsync قبل أي فحص آخر (نظير SalesService.UpdateAsync:312-313)
            if (r.Items is null || r.Items.Count == 0)
                return Task.FromResult(Result<SalesInvoiceDto>.Failure(EmptyLinesMessage));

            var existing = MockData.Invoices.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result<SalesInvoiceDto>.Failure("الفاتورة غير موجودة"));

            if (existing.Status == PostedStatus)
                return Task.FromResult(Result<SalesInvoiceDto>.Failure("لا يمكن تعديل فاتورة مرحلة"));
            if (existing.Status == CancelledStatus)
                return Task.FromResult(Result<SalesInvoiceDto>.Failure("لا يمكن تعديل فاتورة ملغية"));

            string? validationError = ValidateInvoice(r);
            if (validationError is not null)
                return Task.FromResult(Result<SalesInvoiceDto>.Failure(validationError));

            var customerId = ResolveCustomerId(r);
            var customerName = MockData.Customers.FirstOrDefault(c => c.Id == customerId)?.Name
                ?? (customerId == MockData.DefaultCashCustomerId ? "عميل نقدي" : null);
            var warehouse = MockData.Warehouses.FirstOrDefault(w => w.Id == (short)r.WarehouseId);
            var cashBoxName = r.CashBoxId.HasValue
                ? MockData.CashBoxes.FirstOrDefault(c => c.Id == r.CashBoxId.Value)?.Name
                : null;

            var items = BuildItems(r.Items);

            decimal subTotal = items.Sum(i => i.LineTotal);
            MockInvoiceMath.TryResolveHeaderAdjustments(subTotal, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.SalesNegativeChargesMessage,
                out decimal effectiveDiscount, out decimal netTotal, out _);
            decimal remaining = MockInvoiceMath.Money(netTotal - r.PaidAmount);

            var updated = existing with
            {
                CustomerId = customerId,
                CustomerName = customerName,
                WarehouseId = r.WarehouseId,
                WarehouseName = warehouse?.Name ?? existing.WarehouseName,
                InvoiceDate = r.InvoiceDate ?? existing.InvoiceDate,
                PaymentType = (byte)r.PaymentType,
                SubTotal = subTotal,
                DiscountAmount = effectiveDiscount,
                DiscountType = (byte)r.DiscountType,
                DiscountRate = r.DiscountType == DiscountType.Percentage ? r.DiscountRate : null,
                OtherCharges = r.OtherCharges,
                NetTotal = netTotal,
                PaidAmount = r.PaidAmount,
                RemainingAmount = remaining,
                Notes = r.Notes,
                CashBoxId = r.CashBoxId,
                CashBoxName = cashBoxName,
                Items = items
            };

            var index = MockData.Invoices.IndexOf(existing);
            MockData.Invoices[index] = updated;

            // لا أثر مخزني عند التعديل: المسودة لا تحرّك رصيداً، والمرحّلة غير قابلة للتعديل أصلاً.

            return Task.FromResult(Result<SalesInvoiceDto>.Success(updated));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تعديل فاتورة البيع (محاكاة)");
            return Task.FromResult(Result<SalesInvoiceDto>.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockData.Invoices.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("الفاتورة غير موجودة"));

            if (existing.Status == PostedStatus)
                return Task.FromResult(Result.Failure("الفاتورة مرحلة بالفعل"));

            // G6-F1 — نص SalesService.PostAsync حرفياً (RULE-N167) بعد قراءة الملغاة بـIgnoreFilters
            if (existing.Status == CancelledStatus)
                return Task.FromResult(Result.Failure("الفاتورة ملغاة بالفعل"));

            var index = MockData.Invoices.IndexOf(existing);

            // ── التحقق أولاً ثم الحركة: لا خصم جزئي — كل الأصناف تُفحص قبل أي تغيير (RULE-N167) ──
            // قواعد الأنواع الثلاثة (نقدي=كامل · آجل=صفر · مختلط=جزئي) تُفحص عند الترحيل أيضاً — البيت الواحد
            // PaymentEntryHelper (RULE-N172 · Minor #6): مسودة قديمة مخالفة لا تُرحَّل — فلا رصيد ولا حركة.
            string? paymentError = PaymentEntryHelper.ValidatePaymentAmount(
                (PaymentType)existing.PaymentType, existing.PaidAmount, existing.NetTotal, isPurchase: false);
            if (paymentError is not null)
                return Task.FromResult(Result.Failure(paymentError));

            var quantities = QuantitiesOf(existing);
            if (!MockStockLedger.HasSufficientStock(quantities))
                return Task.FromResult(Result.Failure(InsufficientStockMessage));

            // الترحيل هو النقطة الوحيدة التي تُحرّك المخزون (Draft → Posted)
            // الحركة تحمل سياقها الحقيقي: نوع «بيع» + مخزن الفاتورة + رقمها + تاريخها (RULE-N167)
            MockStockLedger.Apply(quantities,
                direction: -1,
                type: InventoryTxType.Sale,
                warehouseId: (short)existing.WarehouseId,
                reference: existing.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                date: existing.InvoiceDate);

            MockData.Invoices[index] = existing with { Status = PostedStatus };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر ترحيل فاتورة البيع (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockData.Invoices.FirstOrDefault(i => i.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure("الفاتورة غير موجودة"));

            // G6-F1 — نص SalesService.CancelAsync:692 حرفياً (بعد قراءة الملغاة بـIgnoreFilters)
            if (existing.Status == CancelledStatus)
                return Task.FromResult(Result.Failure("الفاتورة ملغاة بالفعل"));

            // قرار المالك 2026-12-26 (RULE-N263): الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع بيع (كامل أو جزئي)
            if (existing.Status == PostedStatus)
                return Task.FromResult(Result.Failure(PostedInvoiceCancelMessage));

            var index = MockData.Invoices.IndexOf(existing);

            // الإلغاء يعكس الأثر مرة واحدة فقط: المرحّلة (2) خصمت عند الترحيل فتُعاد كمياتها،
            // والمسودة (1) لم تخصم شيئاً فلا يُضاف لها شيء.
            // ملاحظة (L-28): الفرع التالي لعكس المُرحَّل لم يعد قابلاً للوصول بعد حارس RULE-N263 أعلاه؛
            // أُبقي موثَّقاً (نظير MockPurchaseInvoiceDesktopService.CancelAsync) مع تصحيح نوع القيد
            // إلى «مرتجع بيع» (SaleReturn) كما الحقيقي (SalesService.CancelAsync:755).
            if (existing.Status == PostedStatus)
                MockStockLedger.Apply(QuantitiesOf(existing),
                    direction: +1,
                    type: InventoryTxType.SaleReturn,
                    warehouseId: (short)existing.WarehouseId,
                    reference: existing.InvoiceNo.ToString(CultureInfo.InvariantCulture),
                    date: existing.InvoiceDate);

            MockData.Invoices[index] = existing with { Status = CancelledStatus };
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر إلغاء فاتورة البيع (محاكاة)");
            return Task.FromResult(Result.Failure(UnexpectedErrorMessage));
        }
    }

    // ═══════════════════════════════════════════════
    // بناء السطور والحسابات — مكان واحد للفورمولا (AGENTS §2.2)
    // ═══════════════════════════════════════════════
    private static List<SalesInvoiceLineDto> BuildItems(IEnumerable<CreateSalesInvoiceLineRequest> lines)
    {
        return lines.Select((line, idx) =>
        {
            var product = MockData.Products.FirstOrDefault(p => p.Id == line.ProductId);
            var productName = product?.Name ?? "منتج غير معروف";
            var productUnit = MockData.ProductUnits.FirstOrDefault(u => u.Id == line.ProductUnitId);

            // خصم السطر وإجماليه — البيت الواحد MockInvoiceMath (نفس SalesInvoiceLine.RecalculateLineTotal، تقريب منزلتين)
            MockInvoiceMath.ValidateLineDiscount(line.Quantity, line.UnitPrice, line.DiscountType, line.DiscountRate,
                out decimal disc, out decimal lineTotal);

            return new SalesInvoiceLineDto(
                Id: idx + 1, ProductId: line.ProductId, ProductName: productName,
                Quantity: line.Quantity, UnitPrice: line.UnitPrice, LineTotal: lineTotal,
                ProductUnitId: line.ProductUnitId,
                DiscountType: (byte)line.DiscountType, DiscountRate: line.DiscountRate,
                DiscountAmount: disc,
                ExpiryDate: line.ExpiryDate,
                UnitName: productUnit?.UnitName,
                // باركود السطر من الوحدة المختارة، وإلا الوحدة الأساسية، وإلا null (لا باركود على الصنف — TASK-031)
                ProductCode: productUnit is not null && productUnit.ProductId == line.ProductId
                    ? productUnit.Barcode
                    : MockData.ProductUnits.FirstOrDefault(u => u.ProductId == line.ProductId && u.IsBaseUnit)?.Barcode);
        }).ToList();
    }

    /// <summary>
    /// رفض واحد يسبق الكتابة (RULE-N167): أصناف · كمية · سعر · خصم · مدفوع · مخزون.
    /// يعيد نص الرفض العربي أو <c>null</c> عند الصلاحية.
    /// <para>
    /// فحص المخزون هنا **إنذار مبكر** فقط (دفعة مسودة بكيمة غير متاحة تُرفض قبل الحفظ)،
    /// والفحص المرجعي الملزم يقع في <see cref="PostAsync"/> لأن الرصيد يتغير بين الحفظ والترحيل.
    /// </para>
    /// </summary>
    private static string? ValidateInvoice(CreateSalesInvoiceRequest r)
    {
        if (r.Items is null || r.Items.Count == 0)
            return EmptyLinesMessage;

        // العميل مطلوب في البيع الآجل/المختلط (TASK-070 — تكافؤ Mock RULE-N167): معرّف موجب لا يكفي —
        // العميل النقدي الافتراضي (DefaultCashCustomerId أو اسم «عميل نقدي») مرفوض لغير النقدي.
        var paymentType = (PaymentType)r.PaymentType;
        if (PaymentEntryHelper.RequiresParty(paymentType))
        {
            var customer = r.CustomerId > 0
                ? MockData.Customers.FirstOrDefault(c => c.Id == r.CustomerId)
                : null;

            if (r.CustomerId <= 0
                || r.CustomerId == MockData.DefaultCashCustomerId
                || (customer is not null && PaymentEntryHelper.IsCashCustomerName(customer.Name)))
                return "البيع الآجل أو المختلط يتطلب اختيار حساب عميل (غير «عميل نقدي»).";
        }

        // G6-F1 — نظير SalesService.CreateAsync:202-207 و UpdateAsync:343-356: وجود العميل والصندوق قبل أي كتابة
        var resolvedCustomerId = ResolveCustomerId(r);
        if (!MockData.Customers.Any(c => c.Id == resolvedCustomerId))
            return CustomerNotFoundMessage;
        // G8-R1 — الباك-إند يقرأ CashBoxes.GetByIdAsync (مفلتر بـIsActive) ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
        if (r.CashBoxId.HasValue && r.CashBoxId.Value > 0
            && !MockData.CashBoxes.Any(c => c.Id == r.CashBoxId.Value && c.IsActive))
            return CashBoxNotFoundMessage;

        if (r.Items.Any(line => line.Quantity <= 0m))
            return ZeroQuantityMessage;

        if (r.Items.Any(line => line.UnitPrice <= 0m))
            return ZeroPriceMessage;

        // خصم السطر — نفس قواعد SalesInvoiceLine.Create (البيت الواحد MockInvoiceMath)
        foreach (var line in r.Items)
        {
            string? lineError = MockInvoiceMath.ValidateLineDiscount(
                line.Quantity, line.UnitPrice, line.DiscountType, line.DiscountRate, out _, out _);
            if (lineError is not null)
                return lineError;
        }

        // خصم ومصاريف الترويسة — نفس قواعد SalesInvoice.Create/RecalculateTotals (F-09-2/F-09-3/F-09-4):
        // نسبة 0..100 مقبولة وDiscountAmount يُطبَّع إلى 0 مع النسبة · الخصم لا يتجاوز الإجمالي · NetTotal ≥ 0.
        decimal subTotalForDiscount = BuildItems(r.Items).Sum(i => i.LineTotal);
        if (!MockInvoiceMath.TryResolveHeaderAdjustments(subTotalForDiscount, r.DiscountType, r.DiscountRate,
                r.DiscountAmount, r.OtherCharges, MockInvoiceMath.SalesNegativeChargesMessage,
                out _, out decimal netTotal, out string? headerError))
            return headerError;

        // قواعد الأنواع الثلاثة (نقدي=كامل · آجل=صفر · مختلط=جزئي) — البيت الواحد PaymentEntryHelper (RULE-N172)
        string? paymentError = PaymentEntryHelper.ValidatePaymentAmount(
            paymentType, r.PaidAmount, netTotal, isPurchase: false);
        if (paymentError is not null)
            return paymentError;

        var quantities = MockStockLedger.QuantitiesByProduct(r.Items.Select(line => (line.ProductId, line.Quantity)));
        if (!MockStockLedger.HasSufficientStock(quantities))
            return InsufficientStockMessage;

        return null;
    }

    /// <summary>
    /// يحلّ معرّف العميل: البيع النقدي بلا عميل (CustomerId ≤ 0) يُسنَد إلى العميل النقدي الافتراضي —
    /// نفس سلوك SalesService.CreateAsync مع DefaultCashCustomerId (RULE-N167).
    /// </summary>
    private static int ResolveCustomerId(CreateSalesInvoiceRequest r)
        => r.CustomerId > 0 ? r.CustomerId : MockData.DefaultCashCustomerId;

    /// <summary>مجاميع كميات هذه الفاتورة لكل صنف — تُستهلك في الترحيل والإلغاء.</summary>
    private static Dictionary<int, decimal> QuantitiesOf(SalesInvoiceDto invoice)
        => MockStockLedger.QuantitiesByProduct(
            (invoice.Items ?? Array.Empty<SalesInvoiceLineDto>()).Select(i => (i.ProductId, i.Quantity)));
}
