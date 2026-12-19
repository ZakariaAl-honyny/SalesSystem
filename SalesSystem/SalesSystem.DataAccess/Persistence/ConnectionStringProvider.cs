using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace SalesSystem.DataAccess.Persistence;

/// <summary>
/// البيت الواحد لحل نص الاتصال بقاعدة البيانات في الحل كله (<c>RULE-N169</c>).
/// المصدر الوحيد هو <c>SalesSystem.Desktop/appsettings.json</c> ← <c>ConnectionStrings:DefaultConnection</c>،
/// ولا يوجد نص اتصال ثانٍ في الكود: لا قيمة حرفية ولا متغيّر بيئة ولا مسار احتياطي صامت.
/// أي مستهلك (تسجيل DI في التطبيق · مصنع وقت التصميم لـ<c>EF Core</c> · المصنع الآمن) يستدعي
/// <see cref="Resolve(IConfiguration?)"/> ولا يعرف اسم المفتاح ولا اسم الملف ولا ترتيب البحث.
/// </summary>
public static class ConnectionStringProvider
{
    /// <summary>اسم المفتاح داخل قسم <c>ConnectionStrings</c> — معرَّف هنا مرة واحدة فقط.</summary>
    public const string Key = "DefaultConnection";

    private const string SettingsFileName = "appsettings.json";
    private const string DesktopFolderName = "SalesSystem.Desktop";
    private const int MaxParentLevels = 8;

    /// <summary>
    /// يُعيد نص الاتصال من الإعدادات المُمرَّرة إن وُجد، وإلا يقرأه من ملف إعدادات التطبيق مباشرة.
    /// </summary>
    /// <param name="configuration">إعدادات المضيف إن كانت متاحة وقت التنفيذ (تسجيل DI). تُمرَّر <c>null</c> في وقت التصميم.</param>
    /// <returns>نص الاتصال غير الفارغ.</returns>
    /// <exception cref="InvalidOperationException">
    /// إن لم يُعثر على ملف الإعدادات، أو كان مفتاح نص الاتصال (<see cref="Key"/>) مفقوداً أو فارغاً.
    /// لا يوجد بديل صامت: الفشل صريح برسالة عربية.
    /// </exception>
    public static string Resolve(IConfiguration? configuration = null)
    {
        var fromConfiguration = configuration?.GetConnectionString(Key);
        if (!string.IsNullOrWhiteSpace(fromConfiguration))
            return fromConfiguration;

        var settingsPath = FindSettingsFile()
            ?? throw new InvalidOperationException(
                $"لم يُعثر على ملف الإعدادات '{SettingsFileName}' أثناء البحث عن '{Key}'. " +
                $"المطلوب المفتاح ConnectionStrings:{Key} داخل '{DesktopFolderName}/{SettingsFileName}'، " +
                $"وبُحث عنه صعوداً حتى {MaxParentLevels} مستوى من مجلد التشغيل ومجلد التطبيق.");

        var connectionString = ReadConnectionString(settingsPath)
            ?? throw new InvalidOperationException(
                $"المفتاح ConnectionStrings:{Key} مفقود أو فارغ في ملف الإعدادات '{settingsPath}'. " +
                $"املأ '{Key}' بنص اتصال صالح في '{DesktopFolderName}/{SettingsFileName}'.");

        return connectionString;
    }

    private static string? FindSettingsFile()
    {
        foreach (var root in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            DirectoryInfo? directory = new DirectoryInfo(root);

            for (var level = 0; level <= MaxParentLevels && directory is not null; level++)
            {
                // 1) تخطيط المستودع: <repo>/SalesSystem/SalesSystem.Desktop/appsettings.json
                var nested = Path.Combine(directory.FullName, DesktopFolderName, SettingsFileName);
                if (File.Exists(nested))
                    return nested;

                // 2) مجلد التنفيذ: نسخة البناء المجاورة للملف التنفيذي
                var flat = Path.Combine(directory.FullName, SettingsFileName);
                if (File.Exists(flat))
                    return flat;

                directory = directory.Parent;
            }
        }

        return null;
    }

    private static string? ReadConnectionString(string settingsPath)
    {
        var json = File.ReadAllText(settingsPath); // File.ReadAllText يتعامل مع BOM تلقائياً

        using var document = JsonDocument.Parse(json, new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var section) ||
            section.ValueKind != JsonValueKind.Object)
            return null;

        if (!section.TryGetProperty(Key, out var value) || value.ValueKind != JsonValueKind.String)
            return null;

        var connectionString = value.GetString();
        return string.IsNullOrWhiteSpace(connectionString) ? null : connectionString;
    }
}
