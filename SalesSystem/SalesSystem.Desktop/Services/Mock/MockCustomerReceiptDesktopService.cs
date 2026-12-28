using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// محاكاة خدمة سندات قبض العملاء — تعيد بيانات من MockCustomerReceiptsData.
/// </summary>
public class MockCustomerReceiptDesktopService : ICustomerReceiptDesktopService
{
    // TASK-007 — الختم يأتي من المستخدم الفعّال في الجلسة، تماماً كما يفعل SalesDbContext.
    private readonly SalesSystem.Common.ICurrentUserProvider _currentUser;

    public MockCustomerReceiptDesktopService(SalesSystem.Common.ICurrentUserProvider currentUser)
    {
        _currentUser = currentUser;
    }

    // RULE-N167 — نصوص الرفض العربية في مكان واحد داخل الملف (RULE-N169)، مطابقة لرسائل BLL.
    private const string NotFoundError = "سند القبض غير موجود";
    private const string ZeroAmountError = "المبلغ يجب أن يكون أكبر من الصفر.";
    private const string PaymentMethodInvalidError = "طريقة الدفع غير صالحة";
    private const string CashBoxRequiredError = "الصندوق مطلوب.";
    private const string CashBoxNotFoundError = "الصندوق غير موجود";
    private const string AllocationOverAmountError = "إجمالي التخصيص أكبر من مبلغ السند";
    private const string UnexpectedError = "تعذر تنفيذ العملية على سند القبض. يرجى إعادة المحاولة.";

    public Task<Result<IReadOnlyList<CustomerReceiptDto>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            // كل السندات بكل حالاتها (مسودة · مرحّل · ملغي) — لا تصفية.
            var receipts = MockCustomerReceiptsData.Receipts.ToList().AsReadOnly();
            return Task.FromResult(Result<IReadOnlyList<CustomerReceiptDto>>.Success(receipts));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<IReadOnlyList<CustomerReceiptDto>>.Failure(UnexpectedError));
        }
    }

    public Task<Result<CustomerReceiptDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var receipt = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == id);
            return receipt is null
                ? Task.FromResult(Result<CustomerReceiptDto>.Failure(NotFoundError))
                : Task.FromResult(Result<CustomerReceiptDto>.Success(receipt));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<CustomerReceiptDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<CustomerReceiptDto>> CreateAsync(CreateCustomerReceiptRequest request, CancellationToken ct = default)
    {
        try
        {
            // RULE-N167 — الرفض نفسه الذي سيرفضه الباك-إند (لا فحص لرصيد العميل: السند المقدّم مسموح).
            if (request.CustomerId <= 0)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure("العميل مطلوب."));

            if (request.CashBoxId <= 0)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(CashBoxRequiredError));

            var customer = MockData.Customers.FirstOrDefault(c => c.Id == request.CustomerId);
            if (customer is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure("العميل غير موجود"));

            // G8-R1 — الباك-إند يفحص بـAnyAsync المفلتر بـIsActive (CustomerReceiptService.cs:82) ⇒ المعطَّل/غير الموجود يُرفض «الصندوق غير موجود»
            var cashBox = MockData.CashBoxes.FirstOrDefault(b => b.Id == request.CashBoxId && b.IsActive);
            if (cashBox is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(CashBoxNotFoundError));

            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(PaymentMethodInvalidError));

            if (request.Amount <= 0m)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(ZeroAmountError));

            // D-08 — رقم السند المُدخل من الشاشة (قابل للتعديل عند الإنشاء): > 0 وبلا تكرار (RULE-N167).
            if (request.ReceiptNo is int requestedReceiptNo)
            {
                if (requestedReceiptNo <= 0)
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure(DocumentNumberHelper.InvalidNumberMessage));
                if (MockCustomerReceiptsData.Receipts.Any(r => r.ReceiptNo == requestedReceiptNo))
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure("رقم السند مستخدم بالفعل"));
            }

            var all = MockCustomerReceiptsData.Receipts;
            var nextId = all.Count > 0 ? all.Max(r => r.Id) + 1 : 1;
            var nextNo = request.ReceiptNo is int enteredReceiptNo && enteredReceiptNo > 0
                ? enteredReceiptNo
                : (all.Count > 0 ? all.Max(r => r.ReceiptNo) + 1 : 1001);

            var receipt = new CustomerReceiptDto(
                Id: nextId,
                ReceiptNo: nextNo,
                ReceiptDate: (request.ReceiptDate ?? DateTime.Today).Date,
                CustomerId: request.CustomerId,
                CustomerName: customer.Name,
                CashBoxId: request.CashBoxId,
                CashBoxName: cashBox.Name,
                Amount: request.Amount,
                PaymentMethod: request.PaymentMethod,
                PaymentMethodName: PaymentMethodNameOf(request.PaymentMethod),
                Notes: request.Notes,
                Status: 1, // Draft
                StatusName: "مسودة",
                PostedAt: null,
                Applications: new List<CustomerReceiptApplicationDto>(),
                IsActive: true,
                CreatedByUserName: _currentUser.UserName
            );

            all.Add(receipt);
            return Task.FromResult(Result<CustomerReceiptDto>.Success(receipt));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<CustomerReceiptDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result<CustomerReceiptDto>> UpdateAsync(int id, UpdateCustomerReceiptRequest request, CancellationToken ct = default)
    {
        try
        {
            var existing = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(NotFoundError));

            if (existing.Status != 1)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "لا يمكن تعديل سند قبض مرحّل أو ملغى — السند المرحّل يُعكس بمستند عكس"));

            // RULE-N167 — مبلغ صفر/سالب · صندوق مفقود · طريقة دفع غير صالحة · تخصيص أكبر من مبلغ السند.
            if (request.Amount <= 0m)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(ZeroAmountError));

            if (request.CashBoxId <= 0)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(CashBoxRequiredError));

            // G8-R1 — الباك-إند يفحص بـAnyAsync المفلتر بـIsActive (CustomerReceiptService.cs:252,355) ⇒ المعطَّل/غير الموجود يُرفض «الصندوق غير موجود»
            var cashBox = MockData.CashBoxes.FirstOrDefault(b => b.Id == request.CashBoxId && b.IsActive);
            if (cashBox is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(CashBoxNotFoundError));

            if (request.PaymentMethod < 1 || request.PaymentMethod > 4)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(PaymentMethodInvalidError));

            if (AllocatedTotalOf(existing.Applications) > request.Amount)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(AllocationOverAmountError));

            var updated = existing with
            {
                CashBoxId = request.CashBoxId,
                CashBoxName = cashBox.Name,
                Amount = request.Amount,
                PaymentMethod = request.PaymentMethod,
                PaymentMethodName = PaymentMethodNameOf(request.PaymentMethod),
                Notes = request.Notes,
                UpdatedByUserName = _currentUser.UserName
            };

            var index = MockCustomerReceiptsData.Receipts.IndexOf(existing);
            MockCustomerReceiptsData.Receipts[index] = updated;
            return Task.FromResult(Result<CustomerReceiptDto>.Success(updated));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<CustomerReceiptDto>.Failure(UnexpectedError));
        }
    }

    public Task<Result> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            var existing = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure(NotFoundError));

            if (existing.Status != 1)
                return Task.FromResult(Result.Failure("فقط السندات المسودة يمكن ترحيلها."));

            // RULE-N167 — لا يُرحَّل سند بمبلغ صفر/سالب أو بتخصيص يتجاوز مبلغه.
            if (existing.Amount <= 0m)
                return Task.FromResult(Result.Failure(ZeroAmountError));

            if (AllocatedTotalOf(existing.Applications) > existing.Amount)
                return Task.FromResult(Result.Failure(AllocationOverAmountError));

            var posted = existing with
            {
                Status = 2,
                StatusName = "مرحّل",
                PostedAt = DateTime.UtcNow
            };

            var index = MockCustomerReceiptsData.Receipts.IndexOf(existing);
            MockCustomerReceiptsData.Receipts[index] = posted;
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
            var existing = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == id);
            if (existing is null)
                return Task.FromResult(Result.Failure(NotFoundError));

            if (existing.Status == 3)
                return Task.FromResult(Result.Failure("السند ملغي بالفعل."));

            // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — نفس نص BLL حرفياً (RULE-N167)
            if (existing.Status == 2)
                return Task.FromResult(Result.Failure("لا يمكن إلغاء سند قبض مُرحَّل — يجب عكسه بمستند عكس"));

            var cancelled = existing with
            {
                Status = 3,
                StatusName = "ملغي"
            };

            var index = MockCustomerReceiptsData.Receipts.IndexOf(existing);
            MockCustomerReceiptsData.Receipts[index] = cancelled;
            return Task.FromResult(Result.Success());
        }
        catch (Exception)
        {
            return Task.FromResult(Result.Failure(UnexpectedError));
        }
    }

    public Task<Result<CustomerReceiptDto>> AddApplicationAsync(int receiptId, AddReceiptApplicationRequest request, CancellationToken ct = default)
    {
        try
        {
            // RULE-N167 — نفس رفض ورسائل BLL بالترتيب.
            var receipt = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == receiptId);
            if (receipt is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(NotFoundError));

            // R-5: التخصيص مسموح للسند في حالة المسودة فقط.
            if (receipt.Status != 1)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "لا يمكن إضافة تخصيصات لسند قبض مرحّل أو ملغي"));

            if (request.AppliedAmount <= 0m)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "المبلغ المطبق يجب أن يكون أكبر من الصفر"));

            var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == request.SalesInvoiceId);
            if (invoice is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure("فاتورة المبيعات غير موجودة"));

            if (invoice.Status != 2)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة"));

            if (invoice.CustomerId != receipt.CustomerId)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "فاتورة المبيعات لا تنتمي إلى عميل سند القبض"));

            // مجموع تخصيصات السند + المبلغ المطبق لا يتجاوز مبلغ السند.
            if (AllocatedTotalOf(receipt.Applications) + request.AppliedAmount > receipt.Amount)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "مجموع تخصيصات السند أكبر من مبلغ السند"));

            // المبلغ المطبق لا يتجاوز المتاح على الفاتورة = المتبقي الفعّال (المدفوع المخزَّن + صافي
            // تخصيصات المُرحَّلة بعد العكس المُرحَّل) ناقص تخصيصات المسودات الجارية — نفس دلالة BLL (RULE-N167).
            var availableRemaining = AvailableForNewApplication(invoice.Id);
            if (request.AppliedAmount > availableRemaining)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "المبلغ المطبق أكبر من متبقي الفاتورة"));

            var maxApplicationId = MockCustomerReceiptsData.Receipts
                .SelectMany(r => r.Applications ?? new List<CustomerReceiptApplicationDto>())
                .Select(a => a.Id)
                .DefaultIfEmpty(0)
                .Max();

            var application = new CustomerReceiptApplicationDto(
                Id: maxApplicationId + 1,
                CustomerReceiptId: receiptId,
                SalesInvoiceId: invoice.Id,
                InvoiceNo: invoice.InvoiceNo,
                AppliedAmount: request.AppliedAmount,
                IsActive: true);

            var updated = receipt with
            {
                Applications = new List<CustomerReceiptApplicationDto>(receipt.Applications ?? new()) { application },
                UpdatedByUserName = _currentUser.UserName
            };

            var index = MockCustomerReceiptsData.Receipts.IndexOf(receipt);
            MockCustomerReceiptsData.Receipts[index] = updated;
            return Task.FromResult(Result<CustomerReceiptDto>.Success(updated));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<CustomerReceiptDto>.Failure(UnexpectedError));
        }
    }

    /// <summary>
    /// استبدال مبلغ تخصيص قائم لسند قبض مسودة على فاتورة مبيعات (<paramref name="newAmount"/> == 0 ⇒ حذف التخصيص) —
    /// نظير <c>ICustomerReceiptService.ReplaceApplicationAsync</c> في الباك-إند بنفس الرفض والنصوص (RULE-N167).
    /// </summary>
    public Task<Result<CustomerReceiptDto>> ReplaceApplicationAsync(
        int receiptId, int salesInvoiceId, decimal newAmount, CancellationToken ct = default)
    {
        try
        {
            if (newAmount < 0m)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "المبلغ المطبق يجب أن يكون أكبر من الصفر"));

            var receipt = MockCustomerReceiptsData.Receipts.FirstOrDefault(r => r.Id == receiptId);
            if (receipt is null)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(NotFoundError));

            if (receipt.Status != 1)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "لا يمكن تعديل تخصيصات سند قبض مرحّل أو ملغي"));

            var applications = receipt.Applications ?? new List<CustomerReceiptApplicationDto>();
            var existing = applications.Where(a => a.SalesInvoiceId == salesInvoiceId).ToList();
            if (existing.Count == 0)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "لا يوجد تخصيص قائم لهذه الفاتورة على سند القبض"));

            var others = applications.Where(a => a.SalesInvoiceId != salesInvoiceId).ToList();
            if (AllocatedTotalOf(others) + newAmount > receipt.Amount)
                return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                    "مجموع تخصيصات السند أكبر من مبلغ السند"));

            if (newAmount > 0m)
            {
                var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == salesInvoiceId);
                if (invoice is null)
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure("فاتورة المبيعات غير موجودة"));

                if (invoice.Status != 2)
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                        "لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة"));

                if (invoice.CustomerId != receipt.CustomerId)
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                        "فاتورة المبيعات لا تنتمي إلى عميل سند القبض"));

                var available = AvailableForNewApplication(
                    salesInvoiceId, existing.Select(a => a.Id).ToList());
                if (newAmount > available)
                    return Task.FromResult(Result<CustomerReceiptDto>.Failure(
                        "المبلغ المطبق أكبر من متبقي الفاتورة"));
            }

            var nextApplications = new List<CustomerReceiptApplicationDto>(others);
            if (newAmount > 0m)
            {
                var maxApplicationId = MockCustomerReceiptsData.Receipts
                    .SelectMany(r => r.Applications ?? new List<CustomerReceiptApplicationDto>())
                    .Select(a => a.Id)
                    .DefaultIfEmpty(0)
                    .Max();

                nextApplications.Add(new CustomerReceiptApplicationDto(
                    Id: maxApplicationId + 1,
                    CustomerReceiptId: receiptId,
                    SalesInvoiceId: salesInvoiceId,
                    InvoiceNo: existing[0].InvoiceNo,
                    AppliedAmount: newAmount,
                    IsActive: true));
            }

            var updated = receipt with
            {
                Applications = nextApplications,
                UpdatedByUserName = _currentUser.UserName
            };

            var index = MockCustomerReceiptsData.Receipts.IndexOf(receipt);
            MockCustomerReceiptsData.Receipts[index] = updated;
            return Task.FromResult(Result<CustomerReceiptDto>.Success(updated));
        }
        catch (Exception)
        {
            return Task.FromResult(Result<CustomerReceiptDto>.Failure(UnexpectedError));
        }
    }

    // ═══════════════════════════════════════════════
    // مساعدات التخصيص (RULE-N167)
    // ═══════════════════════════════════════════════

    /// <summary>
    /// المتاح للتخصيص الجديد على فاتورة مبيعات = المتبقي الفعّال (من <see cref="MockCustomerReceiptsData.EffectiveRemaining"/> —
    /// بعد خصم العكس المُرحَّل) ناقص تخصيصات المسودات الجارية (غير المُرحَّلة) على الفاتورة.
    /// <paramref name="excludedApplicationIds"/> يستثني تخصيصات قائمة تُستبدل (ReplaceApplicationAsync).
    /// </summary>
    private static decimal AvailableForNewApplication(
        int salesInvoiceId, IReadOnlyCollection<int>? excludedApplicationIds = null)
    {
        var invoice = MockData.Invoices.FirstOrDefault(i => i.Id == salesInvoiceId);
        if (invoice is null)
            return 0m;

        var effectiveRemaining = MockCustomerReceiptsData.EffectiveRemaining(invoice);
        var reservedByDrafts = MockInvoiceMath.Money(MockCustomerReceiptsData.Receipts
            .Where(r => r.Status == 1)
            .SelectMany(r => r.Applications ?? new List<CustomerReceiptApplicationDto>())
            .Where(a => a.SalesInvoiceId == salesInvoiceId
                        && a.IsActive
                        && (excludedApplicationIds is null || !excludedApplicationIds.Contains(a.Id)))
            .Sum(a => a.AppliedAmount));

        return Math.Max(0m, MockInvoiceMath.Money(effectiveRemaining - reservedByDrafts));
    }

    /// <summary>إجمالي المبالغ المخصَّصة على السند.</summary>
    private static decimal AllocatedTotalOf(List<CustomerReceiptApplicationDto>? applications)
        => applications?.Sum(a => a.AppliedAmount) ?? 0m;

    /// <summary>اسم طريقة الدفع من رقمها (مكان واحد للخريطة داخل الملف).</summary>
    private static string PaymentMethodNameOf(byte paymentMethod) => paymentMethod switch
    {
        1 => "نقدي",
        2 => "شيك",
        3 => "تحويل بنكي",
        4 => "بطاقة ائتمان",
        _ => "نقدي"
    };
}
