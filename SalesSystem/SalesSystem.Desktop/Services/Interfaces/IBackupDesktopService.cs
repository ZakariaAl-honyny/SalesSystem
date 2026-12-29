using SalesSystem.Common;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IBackupDesktopService
{
    Task<Result<string>> CreateBackupAsync(CancellationToken ct = default);
    Task<Result<List<string>>> GetBackupListAsync(CancellationToken ct = default);
    Task<Result> RestoreBackupAsync(string fileName, CancellationToken ct = default);

    /// <summary>مجلد النسخ الاحتياطي الحالي (إعداد محفوظ ← appsettings ← قرص غير قرص النظام ← احتياط أخير).</summary>
    Task<Result<string>> GetBackupFolderPathAsync(CancellationToken ct = default);

    /// <summary>حفظ مجلد النسخ الاحتياطي — يرفض المسار النسبي ومجلدات قرص النظام.</summary>
    Task<Result> SetBackupFolderPathAsync(string folderPath, CancellationToken ct = default);

    /// <summary>نسخ ملف .bak من مسار خارجي إلى مجلد النسخ الاحتياطي الحالي باسم فريد عند التعارض.</summary>
    Task<Result<string>> ImportBackupFileAsync(string sourceFilePath, CancellationToken ct = default);
}
