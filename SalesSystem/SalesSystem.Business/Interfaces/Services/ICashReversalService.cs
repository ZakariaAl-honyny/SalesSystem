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
    Task<Result<List<CashReversalDto>>> GetAllAsync(
        byte? direction = null,
        byte? status = null,
        DateTime? from = null,
        DateTime? to = null,
        string? search = null,
        CancellationToken ct = default);

    Task<Result<CashReversalDto>> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>الرقم التالي المقترح من تسلسل <c>CashReversal</c> المشترك للاتجاهين (بلا استهلاك).</summary>
    Task<Result<int>> GetNextNumberAsync(CancellationToken ct = default);

    /// <summary>إنشاء سند عكس مسودة (R-04/R-20 — التحقق الكامل قبل المعاملة ثم ترقيم داخلها).</summary>
    Task<Result<CashReversalDto>> CreateAsync(CreateCashReversalRequest request, int userId, CancellationToken ct = default);

    /// <summary>تعديل مسودة سند عكس فقط مع إعادة التحقق الكامل.</summary>
    Task<Result<CashReversalDto>> UpdateAsync(int id, UpdateCashReversalRequest request, int userId, CancellationToken ct = default);

    /// <summary>ترحيل المسودة (تحقق أخير من المتبقي القابل للعكس والمخصّص على الفاتورة قبل الترحيل).</summary>
    Task<Result> PostAsync(int id, int userId, CancellationToken ct = default);

    /// <summary>إلغاء المسودة فقط — المُرحَّل لا يُلغى (RULE-N263).</summary>
    Task<Result> CancelAsync(int id, int userId, CancellationToken ct = default);
}
