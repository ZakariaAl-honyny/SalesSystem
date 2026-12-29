using SalesSystem.DTO.Common;

namespace SalesSystem.Business.Interfaces.Services;

public interface IBackupService
{
    Task<Result<string>> CreateBackupAsync(string? folderPath = null, CancellationToken ct = default);
    Task<Result> RestoreBackupAsync(string filePath, CancellationToken ct = default);
    Task<Result<List<string>>> GetBackupListAsync(CancellationToken ct = default);
    Task<Result> DeleteOldBackupsAsync(int retentionDays, CancellationToken ct = default);

    /// <summary>
    /// يعيد مجلد النسخ الاحتياطي الحالي وفق ترتيب الأولوية:
    /// إعداد محفوظ (Backup.FolderPath) ← appsettings (Backup:DefaultBackupPath) ←
    /// أول قرص ثابت غير قرص النظام ← احتياط أخير بجوار التطبيق.
    /// </summary>
    Task<Result<string>> GetBackupFolderPathAsync(CancellationToken ct = default);

    /// <summary>
    /// يحفظ مجلد النسخ الاحتياطي في SystemSettings (Backup.FolderPath).
    /// يرفض المسار النسبي ومجلدات قرص النظام.
    /// </summary>
    Task<Result> SetBackupFolderPathAsync(string folderPath, CancellationToken ct = default);

    /// <summary>
    /// ينسخ ملف نسخة احتياطية (.bak) من مسار خارجي (فلاشة/قرص) إلى مجلد النسخ الاحتياطي الحالي
    /// باسم فريد عند التعارض، ويعيد المسار الكامل للملف المستورد.
    /// </summary>
    Task<Result<string>> ImportBackupFileAsync(string sourceFilePath, CancellationToken ct = default);
}
