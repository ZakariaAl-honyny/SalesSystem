using SalesSystem.Common;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IBackupDesktopService
{
    Result<string> CreateBackup();
    Result<List<string>> GetBackupList();
    Result RestoreBackup(string fileName);

    /// <summary>مجلد النسخ الاحتياطي الحالي (إعداد محفوظ ← appsettings ← قرص غير قرص النظام ← احتياط أخير).</summary>
    Result<string> GetBackupFolderPath();

    /// <summary>حفظ مجلد النسخ الاحتياطي — يرفض المسار النسبي ومجلدات قرص النظام.</summary>
    Result SetBackupFolderPath(string folderPath);

    /// <summary>نسخ ملف .bak من مسار خارجي إلى مجلد النسخ الاحتياطي الحالي باسم فريد عند التعارض.</summary>
    Result<string> ImportBackupFile(string sourceFilePath);
}
