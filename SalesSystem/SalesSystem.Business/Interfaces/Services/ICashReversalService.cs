using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// خدمة سند العكس النقدي باتجاهين (TASK-084 — قرار المالك 2026-12-28):
/// <c>Direction = 1</c> عكس سند قبض عميل (صرف للعميل — T3) ·
/// <c>Direction = 2</c> عكس سند صرف مورد (قبض من المورد — T4).
/// الحالة: Draft ← ثم ترحيل (Posted) · المسودة فقط تُعدَّل وتُلغى (RULE-N263).
/// </summary>
public interface ICashReversalService
{
    /// <summary>قائمة سندات العكس مع تصفية اختيارية (الاتجاه · الحالة · الفترة · بحث).</summary>
    Result<List<CashReversalDto>> GetAll(
        byte? direction = null,
        byte? status = null,
        DateTime? from = null,
        DateTime? to = null,
        string? search = null);

    Result<CashReversalDto> GetById(int id);

    /// <summary>الرقم التالي المقترح من تسلسل <c>CashReversal</c> المشترك للاتجاهين (بلا استهلاك).</summary>
    Result<int> GetNextNumber();

    /// <summary>إنشاء سند عكس مسودة (R-04/R-20 — التحقق الكامل قبل المعاملة ثم ترقيم داخلها).</summary>
    Result<CashReversalDto> Create(CreateCashReversalRequest request, int userId);

    /// <summary>تعديل مسودة سند عكس فقط مع إعادة التحقق الكامل.</summary>
    Result<CashReversalDto> Update(int id, UpdateCashReversalRequest request, int userId);

    /// <summary>ترحيل المسودة (تحقق أخير من المتبقي القابل للعكس والمخصّص على الفاتورة قبل الترحيل).</summary>
    Result Post(int id, int userId);

    /// <summary>إلغاء المسودة فقط — المُرحَّل لا يُلغى (RULE-N263).</summary>
    Result Cancel(int id, int userId);
}
