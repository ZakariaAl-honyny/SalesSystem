using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة سندات صرف الموردين — تعيد بيانات من MockSupplierPaymentsData.
/// </summary>
/// <remarks>
/// RULE-N167 — تكافؤ الرفض: مبلغ صفر أو سالب (بنص الكيان حرفياً) · مبلغ أكبر من المتبقي الفعلي
/// للفاتورة المرتبطة (عند ربط السند بفاتورة) · صندوق غير موجود · رقم مستند غير صالح «رقم المستند
/// يجب أن يكون أكبر من الصفر» (نص <c>DocumentSequenceService</c> حرفياً) · رقم سند مكرر.
/// R-1 — السند يُرحَّل فور الإنشاء (نظير <c>SupplierPaymentService.CreateAsync</c> الذي ينادي
/// <c>payment.Post()</c>) ويُربط بالصندوق المرسل في الطلب؛ حالته تطابق <c>InvoiceStatus</c>
/// (Draft=1 · Posted=2 · Cancelled=3 — RULE-019) كما يعيدها <c>MapToDto</c> في الباك-إند.
/// العقد <see cref="ISupplierPaymentDesktopService"/> يعرّض <c>GetAllAsync</c> و<c>CreateAsync</c>
/// و<c>CancelAsync</c> (إلغاء السند بحالة «ملغي» — بديل الحذف RULE-004)، فلا جلب-بالمعرّف زائد
/// خارج العقد (Minor #9 — TASK-066).
/// TASK-081 — المخزَّن في <c>MockPurchasesData.Purchases</c> هو «المدفوع عند إنشاء الفاتورة فقط»
/// ولا يُعدَّل عند إنشاء/إلغاء سند؛ والقيم الفعلية (المدفوع الفعلي = المخزَّن + مخصصات السندات
/// المرحّلة · المتبقي الفعلي = <c>NetTotal − المدفوع الفعلي</c> بحد أدنى صفر) تُحسب عند القراءة
/// من البيت الواحد <see cref="MockSupplierPaymentsData"/> — نظير <c>SupplierPaymentApplicationCalculator</c>
/// في الباك-إند. ولا سقف على سداد غير مرتبط بفاتورة (الباك-إند يفرض السقف على الفاتورة المرتبطة وحدها).
/// </remarks>
public class MockSupplierPaymentDesktopService : ISupplierPaymentDesktopService
{
    /// <summary>حالة المستند كما في <c>InvoiceStatus</c> (RULE-019) — نفس ما يعيده الباك-إند في <c>MapToDto</c>.</summary>
    private const byte PostedStatus = 2;

    private const string PostedStatusName = "مرحّل";

    public Task<Result<IReadOnlyList<SupplierPaymentDto>>> GetAllAsync(int? supplierId = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        IEnumerable<SupplierPaymentDto> query = MockSupplierPaymentsData.Payments;

        if (supplierId.HasValue)
            query = query.Where(p => p.SupplierId == supplierId.Value);

        if (from.HasValue)
            query = query.Where(p => p.PaymentDate >= DateOnly.FromDateTime(from.Value));

        if (to.HasValue)
            query = query.Where(p => p.PaymentDate <= DateOnly.FromDateTime(to.Value));

        // RULE-004 — السند الملغى يبقى في القائمة (الإلغاء حالة لا حذف).
        return Task.FromResult(Result<IReadOnlyList<SupplierPaymentDto>>.Success(
            query.Select(Normalize).ToList().AsReadOnly()));
    }

    public Task<Result<SupplierPaymentDto>> CreateAsync(CreateSupplierPaymentRequest r, CancellationToken ct = default)
    {
        try
        {
            // G8-R1 — حرّاس الصندوق/طريقة الدفع قبل أي كتابة — نفس نص SupplierPaymentService.CreateAsync:39-45 حرفياً (RULE-N167)
            if (r.CashBoxId is not int cashBoxId || cashBoxId <= 0)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("الصندوق مطلوب."));

            // الباك-إند يفحص بـAnyAsync المفلتر بـIsActive ⇒ الصندوق المعطَّل يُرفض «الصندوق غير موجود»
            if (!MockData.CashBoxes.Any(b => b.Id == cashBoxId && b.IsActive))
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("الصندوق غير موجود"));

            if ((int)r.PaymentMethod < 1 || (int)r.PaymentMethod > 4)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("طريقة الدفع غير صالحة"));

            // RULE-N167 — نص الكيان حرفياً (SupplierPayment.Create).
            if (r.Amount <= 0m)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("المبلغ يجب أن يكون أكبر من الصفر."));

            var supplier = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == r.SupplierId);
            if (supplier is null)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("المورد غير موجود"));

            // ربط السند بفاتورة شراء (RULE-N167 — تكافؤ مع الباك-إند): تحقق من وجودها ونسبتها للمورد
            // وأنها مُرحّلة وأن المبلغ لا يتجاوز متبقيها الفعلي (المخزَّن + مخصصات السندات المرحّلة — TASK-081).
            if (r.PurchaseInvoiceId is int invoiceId)
            {
                int idx = MockPurchasesData.Purchases.FindIndex(i => i.Id == invoiceId);
                if (idx < 0)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("فاتورة الشراء غير موجودة"));

                var linkedInvoice = MockPurchasesData.Purchases[idx];

                // Minor #4 (TASK-081) — الباك-إند يقرأ الفاتورة بفلتر الاستعلام الذي يخفي الملغى،
                // ففاتورة ملغاة تُعامل «غير موجودة» (قبل فحص المورد وحالة الترحيل).
                if (linkedInvoice.Status == CancelledStatus)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("فاتورة الشراء غير موجودة"));

                if (linkedInvoice.SupplierId != r.SupplierId)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("فاتورة الشراء لا تتبع المورد المحدد"));

                if (linkedInvoice.Status != PostedStatus)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("لا يمكن سداد إلا فاتورة شراء مُرحّلة"));

                if (r.Amount > MockSupplierPaymentsData.EffectiveRemaining(linkedInvoice))
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("المبلغ أكبر من المتبقي في الفاتورة"));
            }

            // R-1 — الصندوق إن أُرسل يجب أن يكون موجوداً ونشطاً في بيانات التجربة (G8-R1 — المفلتر بـIsActive).
            if (r.CashBoxId is int boxId && !MockData.CashBoxes.Any(b => b.Id == boxId && b.IsActive))
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("الصندوق غير موجود"));

            // D-08 — رقم السند: المطلوب من الشاشة إن أُرسل (مع منع التكرار)، وإلا التالي تلقائياً.
            int paymentNo;
            if (r.PaymentNo is int requestedNo)
            {
                // RULE-N167 — نص BLL حرفياً (DocumentSequenceService).
                if (requestedNo <= 0)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("رقم المستند يجب أن يكون أكبر من الصفر"));

                // يشمل السند الملغى أيضاً (بلا تصفية حالة) — نظير AnyIgnoreFiltersAsync في الباك-إند (الفهرس الفريد يغطي الرقم).
                if (MockSupplierPaymentsData.Payments.Any(p =>
                        int.TryParse(p.PaymentNo, out int existingNo) && existingNo == requestedNo))
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("رقم سند الصرف مستخدم بالفعل"));

                paymentNo = requestedNo;
            }
            else
            {
                paymentNo = MockSupplierPaymentsData.Payments
                    .Select(p => int.TryParse(p.PaymentNo, out int no) ? no : 0)
                    .DefaultIfEmpty(0)
                    .Max() + 1;
            }

            var nextId = MockSupplierPaymentsData.Payments.Select(p => p.Id).DefaultIfEmpty(0).Max() + 1;

            // R-1 — السند يُنشأ مرحّلاً (Posted) ومربوطاً بالصندوق، مطابقاً لـSupplierPaymentService.CreateAsync.
            var payment = new SupplierPaymentDto(
                Id: nextId,
                PaymentNo: paymentNo.ToString(),
                SupplierId: r.SupplierId,
                SupplierName: supplier.Name,
                Amount: r.Amount,
                PaymentMethod: (byte)r.PaymentMethod,
                PaymentDate: r.PaymentDate.HasValue
                    ? DateOnly.FromDateTime(r.PaymentDate.Value)
                    : DateOnly.FromDateTime(DateTime.Today),
                PurchaseInvoiceId: r.PurchaseInvoiceId,
                Notes: r.Notes,
                CashBoxId: r.CashBoxId,
                Status: PostedStatus,
                StatusName: PostedStatusName);

            // TASK-081 — لا يُعدَّل صف الفاتورة المرتبطة: المخزَّن «المدفوع عند الإنشاء فقط»،
            // والقيم الفعلية تُحسب عند القراءة من سندات الصرف المرحّلة (MockSupplierPaymentsData).
            MockSupplierPaymentsData.Payments.Add(payment);

            return Task.FromResult(Result<SupplierPaymentDto>.Success(payment));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<SupplierPaymentDto>.Failure("تعذر حفظ سند الصرف"));
        }
    }

    /// <summary>
    /// إلغاء سند صرف (RULE-004 — الإلغاء حالة لا حذف): يحوّل حالة السند إلى ملغي (<c>3</c>)
    /// ويرفض غير الموجود والملغى بالفعل برسائل عربية (<c>RULE-N167</c>).
    /// TASK-081 — لا يمسّ الفاتورة المرتبطة (ويبقى <c>PurchaseInvoiceId</c> كما هو): القيم الفعلية
    /// تُحسب عند القراءة من السندات المرحّلة وحدها، فالسند الملغى يخرج من الحساب تلقائياً.
    /// </summary>
    public Task<Result> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            int index = MockSupplierPaymentsData.Payments.FindIndex(p => p.Id == id);
            if (index < 0)
                return Task.FromResult(Result.Failure("سند الصرف غير موجود"));

            var payment = MockSupplierPaymentsData.Payments[index];
            if (payment.Status == CancelledStatus)
                return Task.FromResult(Result.Failure("سند الصرف ملغي بالفعل."));

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — نفس نص BLL حرفياً (RULE-N167)
            if (payment.Status == PostedStatus)
                return Task.FromResult(Result.Failure("لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس"));

            MockSupplierPaymentsData.Payments[index] = payment with { Status = CancelledStatus, StatusName = CancelledStatusName };
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure("تعذر إلغاء سند الصرف"));
        }
    }

    private const byte CancelledStatus = 3;

    private const string CancelledStatusName = "ملغي";

    /// <summary>
    /// توافق الحالة بعد R-1: بذور <c>MockSupplierPaymentsData</c> تحمل حالة صريحة
    /// (<c>Status</c> + <c>StatusName</c>) — فلا تُغيَّر <c>Status</c> هنا إطلاقاً؛ ويُملأ
    /// <c>StatusName</c> فقط من البيت الواحد <see cref="DocumentTextHelper.StatusText(byte)"/>
    /// عند غيابه (S01-07 — لا قلب للسند إلى «مرحّل» عند غياب الاسم).
    /// </summary>
    private static SupplierPaymentDto Normalize(SupplierPaymentDto p)
        => p.StatusName is null
            ? p with { StatusName = DocumentTextHelper.StatusText(p.Status) }
            : p;

    // TASK-081 — حُذف سقف السداد غير المرتبط (_RemainingFor): الباك-إند لا يفرض سقفاً على سند
    // غير مرتبط بفاتورة، بل على الفاتورة المرتبطة وحدها عبر المتبقي الفعلي (MockSupplierPaymentsData).
}
