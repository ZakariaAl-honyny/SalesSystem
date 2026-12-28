using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface ICustomerReceiptService
{
    Task<Result<List<CustomerReceiptDto>>> GetAllAsync(CancellationToken ct);
    Task<Result<CustomerReceiptDto>> GetByIdAsync(int id, CancellationToken ct);
    Task<Result<CustomerReceiptDto>> CreateAsync(CreateCustomerReceiptRequest request, int userId, CancellationToken ct);
    Task<Result<CustomerReceiptDto>> UpdateAsync(int id, UpdateCustomerReceiptRequest request, int userId, CancellationToken ct);
    Task<Result> PostAsync(int id, int userId, CancellationToken ct);
    Task<Result> CancelAsync(int id, int userId, CancellationToken ct);
    Task<Result<CustomerReceiptDto>> AddApplicationAsync(int receiptId, AddReceiptApplicationRequest request, CancellationToken ct);

    /// <summary>
    /// حفظ مسودة سند قبض جديدة + تخصيصها على الفاتورة المرتبطة في <b>معاملة واحدة</b>
    /// (TASK-084 · Major #3): إن فشل التحقق من التخصيص يتراجع كل شيء (RULE-N213) فلا يبقى سند
    /// ولا رقم مستهلك. <c>linkedInvoiceId = null</c> ⇒ سند مفتوح بلا تخصيص.
    /// </summary>
    Task<Result<CustomerReceiptDto>> CreateDraftWithApplicationAsync(
        CreateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId, CancellationToken ct);

    /// <summary>
    /// تعديل مسودة سند قبض + إدارة تخصيصها (حذف القديم/إنشاء الجديد/إزالة عند عدم الربط)
    /// في <b>معاملة واحدة</b> (TASK-084 · Major #3) — أي رفض يترك الحالة كما كانت (RULE-N213).
    /// </summary>
    Task<Result<CustomerReceiptDto>> UpdateDraftWithApplicationAsync(
        int receiptId, UpdateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId, CancellationToken ct);

    /// <summary>
    /// استبدال مبلغ تخصيص قائم لسند قبض مسودة على فاتورة مبيعات (<c>newAmount == 0</c> ⇒ حذف التخصيص).
    /// يتحقق من مبلغ السند والمتبقي الفعّال للفاتورة (بعد العكس المُرحَّل) — والرفض للـمُرحَّل/الملغي (RULE-N263 · RULE-N167).
    /// </summary>
    Task<Result<CustomerReceiptDto>> ReplaceApplicationAsync(int receiptId, int salesInvoiceId, decimal newAmount, int userId, CancellationToken ct);
}
