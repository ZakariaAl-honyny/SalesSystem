using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>قراءة الرقم التالي للمستند (Peek) من طبقة الأعمال — لا استهلاك للرقم.</summary>
public class DirectDocumentSequenceService : IDocumentSequenceDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectDocumentSequenceService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<int>> GetNextNumberAsync(string documentKey, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IDocumentSequenceService>();
                return await bll.PeekNextAsync(documentKey, ct);
            });
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل قراءة الرقم التالي للمستند {DocumentKey}", documentKey);
            return Result<int>.Failure("تعذر قراءة الرقم التالي للمستند");
        }
    }
}
