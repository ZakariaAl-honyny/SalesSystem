using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة سندات صرف الموردين — تعيد بيانات من MockSupplierPaymentsData.
/// </summary>
/// <remarks>
/// RULE-N167 — تكافؤ الرفض: مبلغ صفر أو سالب (بنص الكيان حرفياً) · مبلغ أكبر من المتبقي للمورد
/// (بعد خصم مرتجعات الشراء المرحّلة) · صندوق غير موجود · رقم مستند غير صالح «رقم المستند يجب أن يكون
/// أكبر من الصفر» (نص <c>DocumentSequenceService</c> حرفياً) · رقم سند مكرر.
/// R-1 — السند يُرحَّل فور الإنشاء (نظير <c>SupplierPaymentService.CreateAsync</c> الذي ينادي
/// <c>payment.Post()</c>) ويُربط بالصندوق المرسل في الطلب؛ حالته تطابق <c>InvoiceStatus</c>
/// (Draft=1 · Posted=2 · Cancelled=3 — RULE-019) كما يعيدها <c>MapToDto</c> في الباك-إند.
/// العقد <see cref="ISupplierPaymentDesktopService"/> يعرّض <c>GetAllAsync</c> و<c>CreateAsync</c> فقط،
/// فلا ترحيل/إلغاء/جلب-بالمعرّف زائد خارج العقد (Minor #9 — TASK-066).
/// «المتبقي للمورد» في وضع التجربة = مجموع <c>RemainingAmount</c> لفواتير الشراء غير الملغاة
/// (<c>MockPurchasesData.Purchases</c>) − صافي مرتجعات الشراء المرحّلة، أو متبقي الفاتورة المرتبطة
/// − مرتجعاتها المرحّلة إن وُجدت — لأن <c>SupplierDto.CurrentBalance</c> ثابت على صفر في هذه الطبقة.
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
            // RULE-N167 — نص الكيان حرفياً (SupplierPayment.Create).
            if (r.Amount <= 0m)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("المبلغ يجب أن يكون أكبر من الصفر."));

            var supplier = MockSuppliersData.Suppliers.FirstOrDefault(s => s.Id == r.SupplierId);
            if (supplier is null)
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("المورد غير موجود"));

            // RULE-N167 — لا سداد أكبر من المتبقي للمورد (أو من متبقي الفاتورة إن رُبط السند بها).
            if (r.Amount > _RemainingFor(r.SupplierId, r.PurchaseInvoiceId))
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("المبلغ أكبر من المتبقي للمورد"));

            // R-1 — الصندوق إن أُرسل يجب أن يكون موجوداً في بيانات التجربة.
            if (r.CashBoxId is int boxId && !MockData.CashBoxes.Any(b => b.Id == boxId))
                return Task.FromResult(Result<SupplierPaymentDto>.Failure("الصندوق غير موجود"));

            // D-08 — رقم السند: المطلوب من الشاشة إن أُرسل (مع منع التكرار)، وإلا التالي تلقائياً.
            int paymentNo;
            if (r.PaymentNo is int requestedNo)
            {
                // RULE-N167 — نص BLL حرفياً (DocumentSequenceService).
                if (requestedNo <= 0)
                    return Task.FromResult(Result<SupplierPaymentDto>.Failure("رقم المستند يجب أن يكون أكبر من الصفر"));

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
                    : DateOnly.FromDateTime(DateTime.UtcNow),
                PurchaseInvoiceId: r.PurchaseInvoiceId,
                Notes: r.Notes,
                CashBoxId: r.CashBoxId,
                Status: PostedStatus,
                StatusName: PostedStatusName);

            MockSupplierPaymentsData.Payments.Add(payment);
            return Task.FromResult(Result<SupplierPaymentDto>.Success(payment));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<SupplierPaymentDto>.Failure("تعذر حفظ سند الصرف"));
        }
    }

    /// <summary>
    /// توافق الحالة بعد R-1: بذور <c>MockSupplierPaymentsData</c> تحمل <c>Status = 2 (Posted)</c>
    /// و<c>StatusName = "مرحّل"</c> صراحةً؛ وأي سند بلا <c>StatusName</c> يُعامل «مرحّل».
    /// </summary>
    private static SupplierPaymentDto Normalize(SupplierPaymentDto p)
        => p.StatusName is null
            ? p with { Status = PostedStatus, StatusName = PostedStatusName }
            : p;

    /// <summary>
    /// RULE-N167 — المتبقي: متبقي الفاتورة المرتبطة إن وُجدت، وإلا مجموع متبقي فواتير المورد
    /// غير الملغاة (مسودة + مرحّلة) من بيانات المشتريات التجريبية — وفي الحالتين تُخصم مرتجعات الشراء
    /// **المرحّلة** بصافيها <c>TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount</c>
    /// (R-1/R-14 — نفس صيغة <see cref="MockCashBoxReportDesktopService.PurchaseReturnNetAmount"/> المستخدمة في تقارير المحاكاة).
    /// </summary>
    private static decimal _RemainingFor(int supplierId, int? purchaseInvoiceId)
    {
        if (purchaseInvoiceId is int invoiceId)
        {
            var invoice = MockPurchasesData.Purchases
                .FirstOrDefault(i => i.Id == invoiceId && i.SupplierId == supplierId && i.Status != 3);

            if (invoice is null) return 0m;

            decimal linkedReturns = MockReturnsData.PurchaseReturns
                .Where(r => r.Status == PostedStatus && r.SupplierId == supplierId && r.PurchaseInvoiceId == invoiceId)
                .Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount);

            return Math.Max(0m, invoice.RemainingAmount - linkedReturns);
        }

        decimal remaining = MockPurchasesData.Purchases
            .Where(i => i.SupplierId == supplierId && i.Status != 3)
            .Sum(i => i.RemainingAmount);

        decimal postedReturns = MockReturnsData.PurchaseReturns
            .Where(r => r.Status == PostedStatus && r.SupplierId == supplierId)
            .Sum(MockCashBoxReportDesktopService.PurchaseReturnNetAmount);

        return Math.Max(0m, remaining - postedReturns);
    }
}
