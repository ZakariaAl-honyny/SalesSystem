using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// Desktop wrapper over the BLL backup service (in-process, no HTTP).
/// </summary>
public class DirectBackupService : IBackupDesktopService
{
    private readonly BizInterfaces.IBackupService _backup;

    public DirectBackupService(BizInterfaces.IBackupService backup)
    {
        _backup = backup;
    }

    public Result<string> CreateBackup()
    {
        try
        {
            // Null folder path lets the BLL use its configured default backup directory.
            return _backup.CreateBackup(null);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.CreateBackup failed");
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء إنشاء النسخة الاحتياطية.");
        }
    }

    public Result<List<string>> GetBackupList()
    {
        try
        {
            return _backup.GetBackupList();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.GetBackupList failed");
            return Result<List<string>>.Failure("حدث خطأ غير متوقع أثناء تحميل قائمة النسخ الاحتياطية.");
        }
    }

    public Result RestoreBackup(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return Result.Failure("يجب تحديد ملف النسخة الاحتياطية.");

        try
        {
            // The BLL resolves a bare file name against its configured backup folder and also accepts a full path.
            return _backup.RestoreBackup(fileName);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.RestoreBackup failed for {FileName}", fileName);
            return Result.Failure("حدث خطأ غير متوقع أثناء استعادة النسخة الاحتياطية.");
        }
    }

    public Result<string> GetBackupFolderPath()
    {
        try
        {
            return _backup.GetBackupFolderPath();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.GetBackupFolderPath failed");
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء تحديد مجلد النسخ الاحتياطي.");
        }
    }

    public Result SetBackupFolderPath(string folderPath)
    {
        if (string.IsNullOrWhiteSpace(folderPath))
            return Result.Failure("يجب اختيار مجلد للنسخ الاحتياطي.");

        try
        {
            return _backup.SetBackupFolderPath(folderPath);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.SetBackupFolderPath failed for {FolderPath}", folderPath);
            return Result.Failure("حدث خطأ غير متوقع أثناء حفظ مجلد النسخ الاحتياطي.");
        }
    }

    public Result<string> ImportBackupFile(string sourceFilePath)
    {
        if (string.IsNullOrWhiteSpace(sourceFilePath))
            return Result<string>.Failure("يجب تحديد ملف النسخة الاحتياطية.");

        try
        {
            return _backup.ImportBackupFile(sourceFilePath);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "DirectBackupService.ImportBackupFile failed for {SourceFilePath}", sourceFilePath);
            return Result<string>.Failure("حدث خطأ غير متوقع أثناء استيراد النسخة الاحتياطية.");
        }
    }
}
