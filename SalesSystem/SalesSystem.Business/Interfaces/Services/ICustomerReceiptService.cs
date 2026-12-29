using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface ICustomerReceiptService
{
    Result<List<CustomerReceiptDto>> GetAll();
    Result<CustomerReceiptDto> GetById(int id);
    Result<CustomerReceiptDto> Create(CreateCustomerReceiptRequest request, int userId);
    Result<CustomerReceiptDto> Update(int id, UpdateCustomerReceiptRequest request, int userId);
    Result Post(int id, int userId);
    Result Cancel(int id, int userId);
    Result<CustomerReceiptDto> AddApplication(int receiptId, AddReceiptApplicationRequest request);

    /// <summary>
    /// حفظ مسودة سند قبض جديدة + تخصيصها على الفاتورة المرتبطة في <b>معاملة واحدة</b>
    /// (TASK-084 · Major #3): إن فشل التحقق من التخصيص يتراجع كل شيء (RULE-N213) فلا يبقى سند
    /// ولا رقم مستهلك. <c>linkedInvoiceId = null</c> ⇒ سند مفتوح بلا تخصيص.
    /// </summary>
    Result<CustomerReceiptDto> CreateDraftWithApplication(
        CreateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId);

    /// <summary>
    /// تعديل مسودة سند قبض + إدارة تخصيصها (حذف القديم/إنشاء الجديد/إزالة عند عدم الربط)
    /// في <b>معاملة واحدة</b> (TASK-084 · Major #3) — أي رفض يترك الحالة كما كانت (RULE-N213).
    /// </summary>
    Result<CustomerReceiptDto> UpdateDraftWithApplication(
        int receiptId, UpdateCustomerReceiptRequest request, int? linkedInvoiceId, decimal? applicationAmount, int userId);

    /// <summary>
    /// استبدال مبلغ تخصيص قائم لسند قبض مسودة على فاتورة مبيعات (<c>newAmount == 0</c> ⇒ حذف التخصيص).
    /// يتحقق من مبلغ السند والمتبقي الفعّال للفاتورة (بعد العكس المُرحَّل) — والرفض للـمُرحَّل/الملغي (RULE-N263 · RULE-N167).
    /// </summary>
    Result<CustomerReceiptDto> ReplaceApplication(int receiptId, int salesInvoiceId, decimal newAmount, int userId);
}
