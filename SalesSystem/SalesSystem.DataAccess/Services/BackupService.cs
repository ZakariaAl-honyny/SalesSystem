using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Repositories;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DataAccess.Persistence;

namespace SalesSystem.DataAccess.Services;

public sealed class BackupService : IBackupService
{
    /// <summary>مفتاح SystemSettings لمجلد النسخ الاحتياطي المحفوظ (المصدر الأول للأولوية).</summary>
    public const string BackupFolderSettingKey = "Backup.FolderPath";

    /// <summary>مفتاح appsettings للمجلد الافتراضي (المصدر الثاني للأولوية — إن كان معرَّفاً وصالحاً).</summary>
    public const string DefaultBackupPathConfigKey = "Backup:DefaultBackupPath";

    /// <summary>اسم المجلد الذي يُنشأ على أول قرص ثابت غير قرص النظام.</summary>
    public const string BackupFolderName = "SalesSystemBackups";

    private const string BackupExtension = ".bak";
    private const string TimestampFormat = "yyyyMMdd_HHmmss";

    /// <summary>عدد محاولات إزاحة الطابع الزمني ثانيةً عند تعارض الاسم (نفس نمط المحاكاة).</summary>
    private const int MaxUniqueNameAttempts = 5;

    /// <summary>الحد الأدنى للمساحة الحرة المطلوبة لاختيار القرص تلقائياً.</summary>
    private const long MinimumFreeSpaceBytes = 200L * 1024 * 1024;

    private const string SystemDriveFolderRefusalMessage =
        "يجب اختيار مجلد على قرص غير قرص النظام — اختر مجلداً على قرص آخر (مثل D:).";

    private readonly IConnectionStringProtector _protector;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BackupService> _logger;
    private readonly ISystemSettingsRepository _settings;
    private readonly IUnitOfWork _uow;
    private readonly string _databaseName;

    public BackupService(
        IConnectionStringProtector protector,
        IConfiguration configuration,
        ILogger<BackupService> logger,
        ISystemSettingsRepository settings,
        IUnitOfWork uow)
    {
        _protector = protector;
        _configuration = configuration;
        _logger = logger;
        _settings = settings;
        _uow = uow;

        var connectionString = ConnectionString;
        var builder = new SqlConnectionStringBuilder(connectionString);
        _databaseName = builder.InitialCatalog;
    }

    // نص الاتصال الوحيد: من appsettings.json عبر البيت الواحد ConnectionStringProvider ثم فكّ DPAPI إن كان مشفّراً.
    private string ConnectionString
        => _protector.Unprotect(ConnectionStringProvider.Resolve(_configuration));

    // ─────────────────────────────────────────────────────────────────────────
    //  مجلد النسخ الاحتياطي — ترتيب الأولوية (RULE-N169)
    //    (أ) إعداد محفوظ في SystemSettings (Backup.FolderPath)
    //    (ب) Backup:DefaultBackupPath من appsettings إن وُجد وصالحاً
    //    (ج) أول قرص ثابت غير قرص النظام وجاهز وفيه مساحة كافية ⇒ <Root>\SalesSystemBackups
    //    (د) احتياط أخير: <BaseDirectory>\Backups مع تسجيل تحذير — لا مسار ثابت على C
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<Result<string>> GetBackupFolderPathAsync(CancellationToken ct = default)
    {
        try
        {
            var folder = await ResolveBackupFolderAsync(ct);
            EnsureFolderQuietly(folder);
            return Result<string>.Success(folder);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resolving backup folder path");
            return Result<string>.Failure("تعذر تحديد مجلد النسخ الاحتياطي.");
        }
    }

    public async Task<Result> SetBackupFolderPathAsync(string folderPath, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                return Result.Failure("يجب اختيار مجلد للنسخ الاحتياطي.");

            if (!Path.IsPathRooted(folderPath.Trim()))
                return Result.Failure("يجب اختيار مسار مجلد كامل (مطلق)، مثل D:\\SalesSystemBackups.");

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(folderPath.Trim());
            }
            catch (Exception)
            {
                return Result.Failure("مسار المجلد غير صالح.");
            }

            if (IsOnSystemDrive(fullPath))
                return Result.Failure(SystemDriveFolderRefusalMessage);

            var folderExisted = Directory.Exists(fullPath);

            try
            {
                Directory.CreateDirectory(fullPath);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "No permission to create backup folder {Folder}", fullPath);
                return Result.Failure("تعذر إنشاء مجلد النسخ الاحتياطي — تحقق من صلاحيات المجلد.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating backup folder {Folder}", fullPath);
                return Result.Failure("تعذر إنشاء مجلد النسخ الاحتياطي.");
            }

            try
            {
                await _uow.ExecuteTransactionAsync(async () =>
                {
                    await _settings.SetStringAsync(BackupFolderSettingKey, fullPath, "Backup", null, ct);
                    await _uow.SaveChangesAsync(ct);
                }, ct);

                await _settings.InvalidateCache(BackupFolderSettingKey);
            }
            catch
            {
                // فشل حفظ الإعداد: لا نترك مجلداً يتيماً أنشأناه في هذه المحاولة.
                if (!folderExisted) TryDeleteCreatedFolder(fullPath);
                throw;
            }

            _logger.LogInformation("Backup folder changed to {Folder}", fullPath);
            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving backup folder path");
            return Result.Failure("تعذر حفظ مجلد النسخ الاحتياطي.");
        }
    }

    public async Task<Result<string>> ImportBackupFileAsync(string sourceFilePath, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                return Result<string>.Failure("يجب تحديد ملف النسخة الاحتياطية.");

            if (!sourceFilePath.Trim().EndsWith(BackupExtension, StringComparison.OrdinalIgnoreCase))
                return Result<string>.Failure("يجب اختيار ملف نسخة احتياطية بامتداد .bak.");

            string fullSource;
            try
            {
                fullSource = Path.GetFullPath(sourceFilePath.Trim());
            }
            catch (Exception)
            {
                return Result<string>.Failure("مسار ملف النسخة الاحتياطية غير صالح.");
            }

            if (!File.Exists(fullSource))
                return Result<string>.Failure("ملف النسخة الاحتياطية غير موجود.");

            var folder = await ResolveBackupFolderAsync(ct);

            try
            {
                Directory.CreateDirectory(folder);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "No permission to access backup folder {Folder}", folder);
                return Result<string>.Failure("تعذر الوصول إلى مجلد النسخ الاحتياطي — تحقق من صلاحيات المجلد.");
            }

            var sourceName = Path.GetFileName(fullSource);
            var destinationPath = Path.Combine(folder, sourceName);

            // الملف موجود أصلاً في مجلد النسخ الاحتياطي نفسه ⇒ لا نسخ ولا تكرار.
            if (string.Equals(Path.GetFullPath(destinationPath), fullSource, StringComparison.OrdinalIgnoreCase))
                return Result<string>.Success(fullSource);

            var uniqueName = BuildUniqueFileName(folder, sourceName);
            destinationPath = Path.Combine(folder, uniqueName);

            File.Copy(fullSource, destinationPath, overwrite: false);

            _logger.LogInformation("Backup file imported from {Source} to {Destination}", fullSource, destinationPath);
            return Result<string>.Success(destinationPath);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogError(ex, "No permission to import backup file {Source}", sourceFilePath);
            return Result<string>.Failure("تعذر نسخ ملف النسخة الاحتياطية — تحقق من صلاحيات المجلد.");
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "I/O error while importing backup file {Source}", sourceFilePath);
            return Result<string>.Failure("تعذر نسخ ملف النسخة الاحتياطية — قد يكون الملف مفتوحاً أو القرص ممتلئاً.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error importing backup file {Source}", sourceFilePath);
            return Result<string>.Failure("تعذر استيراد النسخة الاحتياطية.");
        }
    }

    private async Task<string> ResolveBackupFolderAsync(CancellationToken ct)
    {
        // (أ) إعداد محفوظ في SystemSettings — ويُرفض إن كان على قرص النظام (دفاع بعمق)
        try
        {
            var stored = await _settings.GetStringAsync(BackupFolderSettingKey, null, ct);
            if (!string.IsNullOrWhiteSpace(stored) && TryNormalizeAbsoluteFolder(stored, out var storedFull))
            {
                if (IsOnSystemDrive(storedFull))
                    _logger.LogWarning(
                        "Ignoring stored backup folder on the system drive; falling back to defaults: {Folder}", storedFull);
                else
                    return storedFull;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not read backup folder setting; falling back to defaults");
        }

        // (ب) appsettings: Backup:DefaultBackupPath إن كان معرَّفاً وصالحاً وغير قرص النظام
        var configured = _configuration[DefaultBackupPathConfigKey];
        if (!string.IsNullOrWhiteSpace(configured) && TryNormalizeAbsoluteFolder(configured, out var configuredFull))
        {
            if (IsOnSystemDrive(configuredFull))
                _logger.LogWarning(
                    "Ignoring configured backup folder on the system drive; falling back to defaults: {Folder}", configuredFull);
            else
                return configuredFull;
        }

        // (ج) أول قرص ثابت غير قرص النظام جاهز وفيه مساحة كافية
        var driveFolder = TryPickNonSystemDriveFolder();
        if (driveFolder is not null)
            return driveFolder;

        // (د) احتياط أخير بجوار التطبيق مع تسجيل تحذير (لا مسار ثابت على C)
        var fallback = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
        _logger.LogWarning(
            "No non-system fixed drive available for backups; falling back to {FallbackFolder}", fallback);
        return fallback;
    }

    private static bool TryNormalizeAbsoluteFolder(string candidate, out string fullPath)
    {
        fullPath = string.Empty;

        try
        {
            var trimmed = candidate.Trim();
            if (trimmed.Length == 0 || !Path.IsPathRooted(trimmed)) return false;

            fullPath = Path.GetFullPath(trimmed);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private string? TryPickNonSystemDriveFolder()
    {
        try
        {
            var systemRoot = NormalizeRoot(Path.GetPathRoot(Environment.SystemDirectory));

            foreach (var drive in DriveInfo.GetDrives()
                         .Where(d => d.DriveType == DriveType.Fixed)
                         .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase))
            {
                try
                {
                    if (!drive.IsReady) continue;

                    var root = NormalizeRoot(drive.RootDirectory.FullName);
                    if (string.Equals(root, systemRoot, StringComparison.OrdinalIgnoreCase)) continue;
                    if (drive.AvailableFreeSpace < MinimumFreeSpaceBytes) continue;

                    return Path.Combine(drive.RootDirectory.FullName, BackupFolderName);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Skipping drive {Drive} while resolving backup folder", drive.Name);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not enumerate drives while resolving backup folder");
        }

        return null;
    }

    private static string NormalizeRoot(string? root)
    {
        if (string.IsNullOrWhiteSpace(root)) return string.Empty;

        var trimmed = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return trimmed + Path.DirectorySeparatorChar;
    }

    private static bool IsOnSystemDrive(string fullPath)
    {
        try
        {
            var systemRoot = NormalizeRoot(Path.GetPathRoot(Environment.SystemDirectory));
            var pathRoot = NormalizeRoot(Path.GetPathRoot(fullPath));
            return string.Equals(pathRoot, systemRoot, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void EnsureFolderQuietly(string folder)
    {
        try
        {
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not create backup folder {Folder}", folder);
        }
    }

    /// <summary>يحذف مجلداً أنشأناه في هذه العملية ثم فشل حفظ الإعداد — بلا رمي (المجلد غير الفارغ يبقى).</summary>
    private void TryDeleteCreatedFolder(string folder)
    {
        try
        {
            if (Directory.Exists(folder)) Directory.Delete(folder, recursive: false);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not remove the newly created backup folder {Folder}", folder);
        }
    }

    private static string BuildBackupFileName(string databaseName, DateTime createdAt)
        => $"{databaseName}_{createdAt.ToString(TimestampFormat, System.Globalization.CultureInfo.InvariantCulture)}{BackupExtension}";

    private static string BuildUniqueFileName(string folder, string fileName)
    {
        var stem = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        var candidate = fileName;
        var counter = 1;

        while (File.Exists(Path.Combine(folder, candidate)) && counter <= 1000)
        {
            candidate = $"{stem} ({counter}){extension}";
            counter++;
        }

        return candidate;
    }

    private static bool IsAccessDenied(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is UnauthorizedAccessException) return true;

            var message = current.Message;
            if (message.Contains("Access is denied", StringComparison.OrdinalIgnoreCase)
                || message.Contains("Operating system error 5", StringComparison.OrdinalIgnoreCase)
                || message.Contains("permission", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    // ─────────────────────────────────────────────────────────────────────────
    //  الإنشاء والاستعادة والقائمة والتنظيف
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<Result<string>> CreateBackupAsync(string? folderPath = null, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                folderPath = await ResolveBackupFolderAsync(ct);
            }
            else
            {
                // مسار صريح من المستدعي — يخضع لنفس قواعد المسار (مطلق + ليس قرص النظام) قبل أي كتابة.
                if (!TryNormalizeAbsoluteFolder(folderPath, out var normalizedFolder))
                    return Result<string>.Failure("مسار مجلد النسخ الاحتياطي غير صالح — يجب أن يكون مساراً مطلقاً.");
                if (IsOnSystemDrive(normalizedFolder))
                    return Result<string>.Failure(SystemDriveFolderRefusalMessage);
                folderPath = normalizedFolder;
            }

            try
            {
                if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "No permission to create backup folder {Folder}", folderPath);
                return Result<string>.Failure(
                    "تعذر إنشاء النسخة الاحتياطية: لا توجد صلاحية للكتابة في مجلد النسخ الاحتياطي. اختر مجلداً آخر.");
            }

            // الاصطلاح الموحّد {Database}_{yyyyMMdd_HHmmss}.bak — وعند تعارض الاسم تُزاح الثانية.
            var stamp = DateTime.Now;
            var fileName = BuildBackupFileName(_databaseName, stamp);
            for (var attempt = 0;
                 attempt < MaxUniqueNameAttempts && File.Exists(Path.Combine(folderPath, fileName));
                 attempt++)
            {
                stamp = stamp.AddSeconds(1);
                fileName = BuildBackupFileName(_databaseName, stamp);
            }

            if (File.Exists(Path.Combine(folderPath, fileName)))
                return Result<string>.Failure("تعذر إنشاء اسم نسخة فريد. يرجى إعادة المحاولة.");

            var filePath = Path.Combine(folderPath, fileName);

            var connectionString = ConnectionString;
            await using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync(ct);

            var backupSql = $"""
                BACKUP DATABASE [{_databaseName}]
                TO DISK = @path
                WITH FORMAT,
                     MEDIANAME = 'SalesSystemBackup',
                     NAME = 'Full Database Backup - {DateTime.Now:yyyy-MM-dd HH:mm}',
                     STATS = 10;
                """;

            await using var command = new SqlCommand(backupSql, connection);
            command.CommandTimeout = 300;
            command.Parameters.AddWithValue("@path", filePath);

            await command.ExecuteNonQueryAsync(ct);

            _logger.LogInformation("Database backup created successfully at {FilePath}", filePath);
            return Result<string>.Success(filePath);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating database backup");

            if (IsAccessDenied(ex))
                return Result<string>.Failure(
                    "تعذر إنشاء النسخة الاحتياطية: خادم SQL Server لا يملك صلاحية الكتابة في مجلد النسخ الاحتياطي. اختر مجلداً يملك الخادم صلاحية الكتابة فيه.");

            return Result<string>.Failure("حدث خطأ أثناء إنشاء النسخة الاحتياطية");
        }
    }

    public async Task<Result> RestoreBackupAsync(string filePath, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return Result.Failure("ملف النسخة الاحتياطية غير موجود");

            var backupFolder = await ResolveBackupFolderAsync(ct);

            // اسم مجرّد ⇒ يُحلّ داخل مجلد النسخ الحالي؛ والمسار الكامل يبقى كما هو ثم يمرّ بالحارس أدناه.
            var candidate = Path.IsPathRooted(filePath)
                ? filePath
                : Path.Combine(backupFolder, Path.GetFileName(filePath));

            var fullBackupFolder = Path.GetFullPath(backupFolder);
            if (!fullBackupFolder.EndsWith(Path.DirectorySeparatorChar))
                fullBackupFolder += Path.DirectorySeparatorChar;

            var fullFilePath = Path.GetFullPath(candidate);
            if (!fullFilePath.StartsWith(fullBackupFolder, StringComparison.OrdinalIgnoreCase)
                || !fullFilePath.EndsWith(BackupExtension, StringComparison.OrdinalIgnoreCase))
                return Result.Failure("مسار النسخة الاحتياطية غير مسموح به.");

            // أي ملف .bak داخل مجلد الباك أب يُقبل (بما فيه النسخ القديمة/المستوردة بأي اسم).
            if (!File.Exists(fullFilePath))
                return Result.Failure("ملف النسخة الاحتياطية غير موجود");
            filePath = fullFilePath;

            var connectionString = ConnectionString;
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };

            await using var connection = new SqlConnection(builder.ConnectionString);
            await connection.OpenAsync(ct);

            var singleUserSql = $"ALTER DATABASE [{_databaseName}] SET SINGLE_USER WITH ROLLBACK AFTER 30;";
            await using (var cmd1 = new SqlCommand(singleUserSql, connection))
            {
                cmd1.CommandTimeout = 60;
                await cmd1.ExecuteNonQueryAsync(ct);
            }

            var restoreSql = $"""
                RESTORE DATABASE [{_databaseName}]
                FROM DISK = @path
                WITH REPLACE,
                     RECOVERY,
                     STATS = 10;
                """;

            await using (var cmd2 = new SqlCommand(restoreSql, connection))
            {
                cmd2.CommandTimeout = 600;
                cmd2.Parameters.AddWithValue("@path", filePath);
                await cmd2.ExecuteNonQueryAsync(ct);
            }

            var multiUserSql = $"ALTER DATABASE [{_databaseName}] SET MULTI_USER;";
            try
            {
                await using var cmd3 = new SqlCommand(multiUserSql, connection);
                await cmd3.ExecuteNonQueryAsync(ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database restored from {FilePath} but setting MULTI_USER failed", filePath);
                return Result.Failure(
                    "تمت استعادة النسخة الاحتياطية بنجاح، لكن تعذّر إعادة قاعدة البيانات إلى وضع MULTI_USER. " +
                    "أعد تشغيل التطبيق أو افتحه مجدداً، وإن استمرت المشكلة نفّذ الأمر: " +
                    $"ALTER DATABASE [{_databaseName}] SET MULTI_USER;");
            }

            _logger.LogInformation("Database restored successfully from {FilePath}", filePath);
            return Result.Success();
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            await TrySetMultiUserAsync(CancellationToken.None);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring database");

            await TrySetMultiUserAsync(CancellationToken.None);

            if (IsAccessDenied(ex))
                return Result.Failure(
                    "تعذر استعادة النسخة الاحتياطية: خادم SQL Server لا يملك صلاحية القراءة من مجلد النسخ الاحتياطي. انسخ الملف إلى مجلد يملك الخادم صلاحية الوصول إليه أو عدّل صلاحيات المجلد.");

            return Result.Failure("حدث خطأ أثناء استعادة النسخة الاحتياطية");
        }
    }

    public async Task<Result<List<string>>> GetBackupListAsync(CancellationToken ct = default)
    {
        try
        {
            var folder = await ResolveBackupFolderAsync(ct);

            if (!Directory.Exists(folder))
                return Result<List<string>>.Success(new List<string>());

            var files = Directory.GetFiles(folder, "*.bak")
                .Where(f => f.EndsWith(BackupExtension, StringComparison.OrdinalIgnoreCase))
                .Select(Path.GetFileName)
                .Where(f => f != null)
                .Cast<string>()
                .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return Result<List<string>>.Success(files);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting backup list");
            return Result<List<string>>.Failure("حدث خطأ أثناء جلب قائمة النسخ الاحتياطية");
        }
    }

    public async Task<Result> DeleteOldBackupsAsync(int retentionDays, CancellationToken ct = default)
    {
        try
        {
            var folder = await ResolveBackupFolderAsync(ct);

            if (!Directory.Exists(folder))
                return Result.Success();

            var cutoffDate = DateTime.Now.AddDays(-retentionDays);
            var oldFiles = Directory.GetFiles(folder, "*.bak")
                .Where(f => f.EndsWith(BackupExtension, StringComparison.OrdinalIgnoreCase))
                .Select(f => new FileInfo(f))
                .Where(f => f.CreationTime < cutoffDate)
                .ToList();

            foreach (var file in oldFiles)
            {
                file.Delete();
                _logger.LogInformation("Deleted old backup: {File}", file.Name);
            }

            _logger.LogInformation("Cleanup complete. Deleted {Count} old backups", oldFiles.Count);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Backup cleanup failed");
            return Result.Failure("حدث خطأ أثناء تنظيف النسخ الاحتياطية القديمة");
        }
    }

    private async Task TrySetMultiUserAsync(CancellationToken ct)
    {
        try
        {
            var connectionString = ConnectionString;
            var builder = new SqlConnectionStringBuilder(connectionString)
            {
                InitialCatalog = "master"
            };

            await using var conn = new SqlConnection(builder.ConnectionString);
            await conn.OpenAsync(ct);
            await using var cmd = new SqlCommand(
                $"ALTER DATABASE [{_databaseName}] SET MULTI_USER;", conn);
            await cmd.ExecuteNonQueryAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to restore MULTI_USER mode — manual intervention required");
        }
    }
}
