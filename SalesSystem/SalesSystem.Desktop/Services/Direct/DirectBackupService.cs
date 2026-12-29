using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL backup service (in-process, no HTTP).
/// </summary>
public class DirectBackupService : IBackupDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectBackupService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<string>> CreateBackupAsync(CancellationToken ct = default)
    {
        try
        {
            // Null folder path lets the BLL use its configured default backup directory.
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.CreateBackupAsync(null, ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.CreateBackupAsync failed");
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء إنشاء النسخة الاحتياطية.");
        }
    }

    public async Task<Result<List<string>>> GetBackupListAsync(CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.GetBackupListAsync(ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.GetBackupListAsync failed");
            return Result<List<string>>.Failure("حدث خطأ غير متوقع أثناء تحميل قائمة النسخ الاحتياطية.");
        }
    }

    public async Task<Result> RestoreBackupAsync(string fileName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return Result.Failure("يجب تحديد ملف النسخة الاحتياطية.");

        try
        {
            // The BLL resolves a bare file name against its configured backup folder and also accepts a full path.
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.RestoreBackupAsync(fileName, ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.RestoreBackupAsync failed for {FileName}", fileName);
            return Result.Failure("حدث خطأ غير متوقع أثناء استعادة النسخة الاحتياطية.");
        }
    }

    public async Task<Result<string>> GetBackupFolderPathAsync(CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.GetBackupFolderPathAsync(ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.GetBackupFolderPathAsync failed");
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء تحديد مجلد النسخ الاحتياطي.");
        }
    }

    public async Task<Result> SetBackupFolderPathAsync(string folderPath, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            return Result.Failure("يجب اختيار مجلد للنسخ الاحتياطي.");

        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.SetBackupFolderPathAsync(folderPath, ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.SetBackupFolderPathAsync failed for {FolderPath}", folderPath);
            return Result.Failure("حدث خطأ غير متوقع أثناء حفظ مجلد النسخ الاحتياطي.");
        }
    }

    public async Task<Result<string>> ImportBackupFileAsync(string sourceFilePath, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath))
            return Result<string>.Failure("يجب تحديد ملف النسخة الاحتياطية.");

        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var bll = sp.GetRequiredService<BizInterfaces.IBackupService>();
                return await bll.ImportBackupFileAsync(sourceFilePath, ct);
            });
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.ImportBackupFileAsync failed for {SourceFilePath}", sourceFilePath);
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء استيراد النسخة الاحتياطية.");
        }
    }
}
