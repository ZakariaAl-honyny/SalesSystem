using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

/// <summary>
/// عقد الطبقة المكتبية لتسلسل أرقام المستندات (D-08):
/// يقرأ الرقم التالي للمفتاح المطلوب **بلا استهلاك** (Peek) لعرضه في حقل «جديد».
/// الحفظ والاستهلاك (Reserve) يقعان داخل الباك-إند عند إنشاء المستند.
/// </summary>
public interface IDocumentSequenceDesktopService
{
    /// <summary>
    /// يعيد الرقم التالي للمستند المسجَّل تحت <paramref name="documentKey"/>
    /// (ثوابت <c>SalesSystem.Common.DocumentSequenceKeys</c>) دون استهلاكه.
    /// </summary>
    Task<Result<int>> GetNextNumberAsync(string documentKey, CancellationToken ct = default);
}
