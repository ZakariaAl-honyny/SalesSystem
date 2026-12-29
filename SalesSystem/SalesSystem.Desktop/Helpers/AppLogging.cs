using System.Data.Common;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Serilog;
using Serilog.Debugging;
using Serilog.Events;
using Serilog.Filters;

namespace SalesSystem.Desktop.Helpers;

/// <summary>
/// البيت الواحد لتهيئة سجل Serilog (RULE-N169):
/// — مجلد ثابت واحد <see cref="LogDirectory"/>: يُشتق تلقائياً من AppContext.BaseDirectory بحذف "\bin\…"
///   (للبناء التجريبي = ...\SalesSystem\SalesSystem.Desktop\Logs)، مع تجاوز اختياري من appsettings.json
///   بالمفتاح <c>Logging:LogDirectory</c>.
/// — ملف الأخطاء فقط: AI_Error_Log_.txt (الأخطاء وما فوقها + أسطر بداية/نهاية الجلسة · 30 يوماً · تدوير يومي)
///   وملف أخطاء Serilog الذاتية AI_Log_SelfError.txt (يُدوَّر إلى .old عند تجاوز 1 ميجابايت).
/// </summary>
public static class AppLogging
{
    private const string ErrorLogFileName = "AI_Error_Log_.txt";
    private const string SelfErrorLogFileName = "AI_Log_SelfError.txt";
    private const long SelfErrorMaxBytes = 1_048_576; // 1 MiB

    private static readonly object SelfLogLock = new();
    private static string? _logDirectory;

    public static string LogDirectory => _logDirectory ??= ResolveLogDirectory();

    public static void Configure()
    {
        // SelfLog أولاً — حتى تُسجَّل أخطاء التهيئة نفسها لو فشل إنشاء المجلد أو الملف
        EnableSelfLog();

        try
        {
            Directory.CreateDirectory(LogDirectory);

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Logger(lc => lc
                    // ملف الأخطاء فقط: Error وما فوقه + أسطر بداية/نهاية الجلسة (وسم SessionMarker)
                    .Filter.ByIncludingOnly(e =>
                        e.Level >= LogEventLevel.Error ||
                        (e.Level == LogEventLevel.Information && e.Properties.ContainsKey("SessionMarker")))
                    .WriteTo.File(
                        Path.Combine(LogDirectory, ErrorLogFileName),
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 30,
                        outputTemplate: "=== {Timestamp:yyyy-MM-dd HH:mm:ss} ==={NewLine}Message: {Message}{NewLine}Exception: {Exception}{NewLine}--------------------------------------------------{NewLine}"))
                .CreateLogger();
        }
        catch (Exception ex)
        {
            try
            {
                SelfLog.WriteLine("AppLogging.Configure failed: {0}", ex);
            }
            catch
            {
                // لا نرمي من Configure أبداً
            }
        }
    }

    public static void LogSessionStart(bool useMockData, string? databaseName)
    {
        try
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "(unknown)";
            Log.ForContext("SessionMarker", true).Information(
                "SESSION START | Mode={Mode} | Database={Database} | Version={Version}",
                useMockData ? "Mock" : "Real",
                string.IsNullOrWhiteSpace(databaseName) ? "none" : databaseName,
                version);
        }
        catch
        {
            // لا نرمي من التسجيل أبداً
        }
    }

    public static void LogSessionEnd()
    {
        try
        {
            Log.ForContext("SessionMarker", true).Information("SESSION END");
        }
        catch
        {
            // لا نرمي من التسجيل أبداً
        }
    }

    /// <summary>
    /// يقرأ اسم قاعدة البيانات فقط من نص الاتصال — ولا يُعيد ولا يسجّل النص الكامل أبداً.
    /// </summary>
    public static string? TryGetDatabaseName(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return null;

        try
        {
            var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };

            if (builder.TryGetValue("Database", out var database) &&
                !string.IsNullOrWhiteSpace(database?.ToString()))
            {
                return database!.ToString();
            }

            if (builder.TryGetValue("Initial Catalog", out var initialCatalog) &&
                !string.IsNullOrWhiteSpace(initialCatalog?.ToString()))
            {
                return initialCatalog!.ToString();
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// SelfLog → AI_Log_SelfError.txt في مجلد السجل (أو مجلد مؤقت بديل إن لم يوجد المجلد بعد).
    /// يُدوَّر الملف إلى .old عند تجاوز 1 ميجابايت. كل الأخطاء تُبتلع.
    /// </summary>
    private static void EnableSelfLog()
    {
        SelfLog.Enable(msg =>
        {
            try
            {
                var directory = Directory.Exists(LogDirectory)
                    ? LogDirectory
                    : Path.Combine(Path.GetTempPath(), "SalesSystem_Logs");

                Directory.CreateDirectory(directory);

                var filePath = Path.Combine(directory, SelfErrorLogFileName);

                lock (SelfLogLock)
                {
                    try
                    {
                        var info = new FileInfo(filePath);
                        if (info.Exists && info.Length > SelfErrorMaxBytes)
                        {
                            File.Move(filePath, filePath + ".old", overwrite: true);
                        }
                    }
                    catch
                    {
                        // تعذّر التدوير لا يمنع الكتابة
                    }

                    var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {msg}{Environment.NewLine}";
                    File.AppendAllText(filePath, line, Encoding.UTF8);
                }
            }
            catch
            {
                // لا نرمي من داخل SelfLog أبداً
            }
        });
    }

    /// <summary>
    /// مجلد السجل: تجاوز اختياري من appsettings.json (<c>Logging:LogDirectory</c>)، وإلا اشتقاق من
    /// AppContext.BaseDirectory بحذف مقطع "\bin\…" وإضافة "Logs" (وإلا AppContext.BaseDirectory\Logs).
    /// تُحفظ النتيجة في حقل ثابت فتكون <see cref="LogDirectory"/> مستقرة.
    /// </summary>
    private static string ResolveLogDirectory()
    {
        try
        {
            var overrideDirectory = TryReadLogDirectoryOverride();
            if (!string.IsNullOrWhiteSpace(overrideDirectory))
            {
                return Path.IsPathRooted(overrideDirectory)
                    ? overrideDirectory
                    : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, overrideDirectory));
            }
        }
        catch
        {
            // تجاهل أي خطأ والعودة إلى المسار المشتق
        }

        var baseDirectory = AppContext.BaseDirectory.TrimEnd(
            Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        // آخر مقطع "\bin\" — يتحمّل وجود "bin" داخل مسار أعلى (مثل اسم مستخدم)
        var binIndex = baseDirectory.LastIndexOf(@"\bin\", StringComparison.OrdinalIgnoreCase);
        if (binIndex > 0)
        {
            var candidate = baseDirectory.Substring(0, binIndex);
            var rootLength = (Path.GetPathRoot(candidate) ?? string.Empty).Length;

            // مسار جذري سليم لا مجرد اسم قرص مثل "C:" — وإلا نعود إلى BaseDirectory\Logs
            if (candidate.Length > rootLength)
                return Path.Combine(candidate, "Logs");
        }

        return Path.Combine(baseDirectory, "Logs");
    }

    private static string? TryReadLogDirectoryOverride()
    {
        try
        {
            var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(settingsPath))
                return null;

            using var document = JsonDocument.Parse(
                File.ReadAllText(settingsPath),
                new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });

            if (!document.RootElement.TryGetProperty("Logging", out var logging) ||
                logging.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (!logging.TryGetProperty("LogDirectory", out var value) ||
                value.ValueKind != JsonValueKind.String)
            {
                return null;
            }

            var path = value.GetString();
            return string.IsNullOrWhiteSpace(path) ? null : path.Trim();
        }
        catch
        {
            return null;
        }
    }
}
