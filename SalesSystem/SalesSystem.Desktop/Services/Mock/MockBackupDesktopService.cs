// -----------------------------------------------------------------------------
// MockBackupDesktopService.cs — النسخة الوهمية لعقد النسخ الاحتياطي (المرحلة أ)
//
// تُغلق فجوة التغطية المانعة في docs/MOCK-COVERAGE.md (RULE-N173/RULE-N178):
// شاشة frmBackup تُفتح وتُستخدم **بلا قاعدة بيانات إطلاقاً**.
//
// تكافؤ المحاكاة (RULE-N167) — ترفض ما ترفضه الخدمة الحقيقية/طبقة الأعمال:
//   • استعادة بلا اسم ملف            ⇒ «يجب تحديد ملف النسخة الاحتياطية.»
//   • استعادة اسم غير موجود في القائمة ⇒ «ملف النسخة الاحتياطية غير موجود.»
//   • اسم غير مطابق للاصطلاح         ⇒ لا يمنع الاستعادة (سلوك الخدمة الحقيقية:
//     الملف موجود ⇒ تُقبل الاستعادة)، لكن الشاشة تعرض تاريخه «—».
//   • تعذّر توليد اسم فريد (نفاد محاولات إزاحة الطابع الزمني)
//                                    ⇒ «تعذر إنشاء اسم نسخة فريد. يرجى إعادة المحاولة.»
//     ولا يُضاف أي اسم مكرّر إلى القائمة.
// والمسار السعيد: إنشاء نسخة تُضيف اسماً جديداً بتاريخ اللحظة الراهنة فتنمو القائمة.
//
// ما لا تفعله إطلاقاً: لا نظام ملفات، لا SQL، لا Business/**، ولا استثناء يفلت
// (RULE-N14 spirit) — كل خطأ يُسجَّل في Serilog ويُعاد Result فاشل برسالة عربية.
// -----------------------------------------------------------------------------

using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// تنفيذ وهمي (في الذاكرة) لعقد <see cref="IBackupDesktopService"/> — للوضع التجريبي فقط.
/// </summary>
public sealed class MockBackupDesktopService : IBackupDesktopService
{
    /// <summary>رسالة الرفض المشتركة — مطابقة لنص الخدمة الحقيقية.</summary>
    private const string MissingFileNameMessage = "يجب تحديد ملف النسخة الاحتياطية.";

    /// <summary>رسالة رفض استعادة اسم غير موجود — مطابقة لسلوك طبقة الأعمال.</summary>
    private const string UnknownFileNameMessage = "ملف النسخة الاحتياطية غير موجود.";

    /// <summary>رسالة رفض إنشاء نسخة باسم لا يمكن تمييزه (فشل كل محاولات إزاحة الطابع الزمني).</summary>
    private const string UnableToBuildUniqueNameMessage = "تعذر إنشاء اسم نسخة فريد. يرجى إعادة المحاولة.";

    /// <summary>عدد محاولات إزاحة الطابع الزمني ثانيةً عند تعارض الاسم.</summary>
    private const int MaxUniqueNameAttempts = 5;

    // ── رسائل الرفض لمجلد النسخ الاحتياطي والاستيراد (تطابق نص الخدمة الحقيقية — RULE-N167) ──
    private const string EmptyFolderMessage = "يجب اختيار مجلد للنسخ الاحتياطي.";
    private const string RelativeFolderMessage = "يجب اختيار مسار مجلد كامل (مطلق)، مثل D:\\SalesSystemBackups.";
    private const string InvalidFolderMessage = "مسار المجلد غير صالح.";
    private const string SystemDriveFolderMessage =
        "يجب اختيار مجلد على قرص غير قرص النظام — اختر مجلداً على قرص آخر (مثل D:).";

    private const string MissingImportFileMessage = "يجب تحديد ملف النسخة الاحتياطية.";
    private const string ImportExtensionMessage = "يجب اختيار ملف نسخة احتياطية بامتداد .bak.";
    private const string InvalidImportPathMessage = "مسار ملف النسخة الاحتياطية غير صالح.";
    private const string ImportFileNotFoundMessage = "ملف النسخة الاحتياطية غير موجود.";

    /// <summary>
    /// إنشاء نسخة احتياطية: يُضاف اسم جديد بالأصطلاح الرسمي وبتاريخ اللحظة الراهنة.
    /// </summary>
    /// <returns>اسم الملف الجديد (لا مسار كامل — الشاشة لا تستخدم القيمة كاسم ملف).</returns>
    public Task<Result<string>> CreateBackupAsync(CancellationToken ct = default)
    {
        try
        {
            var createdAt = DateTime.Now;
            var fileName = MockBackupData.BuildFileName(createdAt);

            // إنشاء نسختين في الثانية نفسها لا يُنتج صفّين بنفس الاسم: يُزحزح الطابع ثانية.
            for (var attempt = 0; attempt < MaxUniqueNameAttempts && MockBackupData.Contains(fileName); attempt++)
            {
                createdAt = createdAt.AddSeconds(1);
                fileName = MockBackupData.BuildFileName(createdAt);
            }

            // نفدت المحاولات وما زال الاسم مكرّراً ⇒ رفض عربي ولا يُضاف شيء (لا اسم مكرّر في القائمة).
            if (MockBackupData.Contains(fileName))
                return Task.FromResult(Result<string>.Failure(UnableToBuildUniqueNameMessage));

            MockBackupData.Add(fileName);

            return Task.FromResult(Result<string>.Success(fileName));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر إنشاء نسخة احتياطية (محاكاة)");
            return Task.FromResult(Result<string>.Failure("تعذر إنشاء النسخة الاحتياطية. يرجى إعادة المحاولة."));
        }
    }

    /// <summary>قائمة أسماء النسخ الاحتياطية المتاحة — الأحدث أولاً (بلا مسارات).</summary>
    public Task<Result<List<string>>> GetBackupListAsync(CancellationToken ct = default)
    {
        try
        {
            return Task.FromResult(Result<List<string>>.Success(MockBackupData.Snapshot()));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحميل قائمة النسخ الاحتياطية (محاكاة)");
            return Task.FromResult(Result<List<string>>.Failure(
                "تعذر تحميل قائمة النسخ الاحتياطية. يرجى إعادة المحاولة."));
        }
    }

    /// <summary>استعادة نسخة — ترفض الاسم الفارغ وغير الموجود، وتنجح لغيرهما.</summary>
    public Task<Result> RestoreBackupAsync(string fileName, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return Task.FromResult(Result.Failure(MissingFileNameMessage));

            if (!MockBackupData.Contains(fileName.Trim()))
                return Task.FromResult(Result.Failure(UnknownFileNameMessage));

            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر استعادة النسخة الاحتياطية (محاكاة) — الملف {FileName}", fileName);
            return Task.FromResult(Result.Failure("تعذر استعادة النسخة الاحتياطية. يرجى إعادة المحاولة."));
        }
    }

    /// <summary>مجلد النسخ الاحتياطي الحالي في الذاكرة (افتراضياً على قرص غير قرص النظام).</summary>
    public Task<Result<string>> GetBackupFolderPathAsync(CancellationToken ct = default)
    {
        try
        {
            return Task.FromResult(Result<string>.Success(MockBackupData.FolderPath));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحديد مجلد النسخ الاحتياطي (محاكاة)");
            return Task.FromResult(Result<string>.Failure("تعذر تحديد مجلد النسخ الاحتياطي."));
        }
    }

    /// <summary>حفظ مجلد النسخ الاحتياطي — يرفض المسار النسبي ومجلدات قرص النظام مثل الخدمة الحقيقية.</summary>
    public Task<Result> SetBackupFolderPathAsync(string folderPath, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                return Task.FromResult(Result.Failure(EmptyFolderMessage));

            if (!Path.IsPathRooted(folderPath.Trim()))
                return Task.FromResult(Result.Failure(RelativeFolderMessage));

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(folderPath.Trim());
            }
            catch (Exception)
            {
                return Task.FromResult(Result.Failure(InvalidFolderMessage));
            }

            if (_IsOnSystemDrive(fullPath))
                return Task.FromResult(Result.Failure(SystemDriveFolderMessage));

            MockBackupData.SetFolderPath(fullPath);
            return Task.FromResult(Result.Success());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر حفظ مجلد النسخ الاحتياطي (محاكاة) — المجلد {FolderPath}", folderPath);
            return Task.FromResult(Result.Failure("تعذر حفظ مجلد النسخ الاحتياطي."));
        }
    }

    /// <summary>
    /// استيراد نسخة احتياطية: يتحقق من الامتداد ووجود الملف، ويُضيف اسماً فريداً إلى القائمة
    /// ويعيد مساره الكامل داخل المجلد الحالي — (لا نسخ فعلي على القرص — المحاكاة في الذاكرة فقط).
    /// </summary>
    public Task<Result<string>> ImportBackupFileAsync(string sourceFilePath, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                return Task.FromResult(Result<string>.Failure(MissingImportFileMessage));

            if (!sourceFilePath.Trim().EndsWith(BackupFileNameHelper.Extension, StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(Result<string>.Failure(ImportExtensionMessage));

            string fullSource;
            try
            {
                fullSource = Path.GetFullPath(sourceFilePath.Trim());
            }
            catch (Exception)
            {
                return Task.FromResult(Result<string>.Failure(InvalidImportPathMessage));
            }

            // قراءة فقط للتحقق من الوجود — لا كتابة ولا إنشاء على القرص.
            if (!File.Exists(fullSource))
                return Task.FromResult(Result<string>.Failure(ImportFileNotFoundMessage));

            var importedName = MockBackupData.BuildUniqueFileName(Path.GetFileName(fullSource));
            MockBackupData.Add(importedName);

            // مسار كامل داخل المجلد الحالي — نفس ما تعيده الخدمة الحقيقية (الشاشة تطبّع بـ Path.GetFileName).
            var importedPath = Path.Combine(MockBackupData.FolderPath, importedName);
            return Task.FromResult(Result<string>.Success(importedPath));
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر استيراد النسخة الاحتياطية (محاكاة) — الملف {SourceFilePath}", sourceFilePath);
            return Task.FromResult(Result<string>.Failure("تعذر استيراد النسخة الاحتياطية."));
        }
    }

    private static bool _IsOnSystemDrive(string fullPath)
    {
        try
        {
            var systemRoot = _NormalizeRoot(Path.GetPathRoot(Environment.SystemDirectory));
            var pathRoot = _NormalizeRoot(Path.GetPathRoot(fullPath));
            return string.Equals(pathRoot, systemRoot, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static string _NormalizeRoot(string? root)
    {
        if (string.IsNullOrWhiteSpace(root)) return string.Empty;

        var trimmed = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        return trimmed + Path.DirectorySeparatorChar;
    }
}
