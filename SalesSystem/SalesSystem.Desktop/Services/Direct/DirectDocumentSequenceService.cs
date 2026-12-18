using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>قراءة الرقم التالي للمستند (Peek) من طبقة الأعمال — لا استهلاك للرقم.</summary>
public class DirectDocumentSequenceService : IDocumentSequenceDesktopService
{
    private readonly BizInterfaces.IDocumentSequenceService _bll;

    public DirectDocumentSequenceService(BizInterfaces.IDocumentSequenceService bll)
    {
        _bll = bll;
    }

    public async Task<Result<int>> GetNextNumberAsync(string documentKey, CancellationToken ct = default)
    {
        try
        {
            return await _bll.PeekNextAsync(documentKey, ct);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل قراءة الرقم التالي للمستند {DocumentKey}", documentKey);
            return Result<int>.Failure("تعذر قراءة الرقم التالي للمستند");
        }
    }
}
