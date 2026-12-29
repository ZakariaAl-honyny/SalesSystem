using SalesSystem.DTO.Common;

namespace SalesSystem.Business.Interfaces.Services;

public interface IBackupService
{
    Result<string> CreateBackup(string? folderPath = null);
    Result RestoreBackup(string filePath);
    Result<List<string>> GetBackupList();
    Result DeleteOldBackups(int retentionDays);

    /// <summary>
    /// يعيد مجلد النسخ الاحتياطي الحالي وفق ترتيب الأولوية:
    /// إعداد محفوظ (Backup.FolderPath) ← appsettings (Backup:DefaultBackupPath) ←
    /// أول قرص ثابت غير قرص النظام ← احتياط أخير بجوار التطبيق.
    /// </summary>
    Result<string> GetBackupFolderPath();

    /// <summary>
    /// يحفظ مجلد النسخ الاحتياطي في SystemSettings (Backup.FolderPath).
    /// يرفض المسار النسبي ومجلدات قرص النظام.
    /// </summary>
    Result SetBackupFolderPath(string folderPath);

    /// <summary>
    /// ينسخ ملف نسخة احتياطية (.bak) من مسار خارجي (فلاشة/قرص) إلى مجلد النسخ الاحتياطي الحالي
    /// باسم فريد عند التعارض، ويعيد المسار الكامل للملف المستورد.
    /// </summary>
    Result<string> ImportBackupFile(string sourceFilePath);
}
