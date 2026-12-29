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

    public Result<int> GetNextNumber(string documentKey)
    {
        try
        {
            return _bll.PeekNext(documentKey);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل قراءة الرقم التالي للمستند {DocumentKey}", documentKey);
            return Result<int>.Failure("تعذر قراءة الرقم التالي للمستند");
        }
    }
}
