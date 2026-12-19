# TASK-028 — نص اتصال واحد للمشروع كله (Single Connection String)

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-028` |
| `العنوان` | **توحيد نص الاتصال في مصدر واحد (`SalesSystem.Desktop/appsettings.json`) وإزالة نمط المصنع من مسار الاتصال** |
| `الحجم` | **S** — 5 ملفات منتج (حذف اثنين · تعديل ثلاثة) + ملف توثيق · صفر هيكل · صفر ترحيل |
| `المرحلة` | `—` (توحيد إعداد · لا ميزة) |
| `الحالة` | **مفتوحة** (2026-11-20) — **مكتملة التنفيذ ومتحقَّق منها بأمرين**: بناء **0 Errors / 112 Warning(s)** · `dotnet ef dbcontext info` يطبع `Database name: SalesSystem_V1_Test` في **كلا** مساري التشغيل |
| `الوكيل المالك` | `fast-agent` ×3 (كل موجة بملفات مغلقة) · البناء والتحقق: الـOrchestrator |
| `أثر قاعدة البيانات` | **لا شيء** — صفر `DROP` · صفر `ALTER` · صفر `dotnet ef database update` · صفر كتابة على أي قاعدة |
| `التاريخ` | `2026-11-20` |
| `أمر المالك` | «use one connection setring from C:\Users\ALlahabi\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\appsettings.json» ثم «revome Factory pattern use normol or simple class like SalesDbContext» |

---

## 1. القياس قبل أي تغيير (Baseline)

**أربعة قرّاء لنص الاتصال في الحل، وثلاثة منها لا تقرأ `appsettings.json`:**

| # | القارئ | الملف | ما كان يقرأه | الحكم |
|---|---|---|---|---|
| 1 | تسجيل DI وقت التشغيل | `Program.cs:165` | `context.Configuration.GetConnectionString("DefaultConnection")` ← **appsettings.json** | ✅ صحيح |
| 2 | مصنع وقت التصميم (`dotnet ef`) | `SalesDbContextFactory.cs:13-18` | متغيّر البيئة `SALESSYSTEM_DB_CONNECTION`، وإلا **قيمة حرفية** `Server=.;Database=SalesSystemDb;…` | ❌ **مصدر ثانٍ** — وهو سبب توجيه أدوات EF إلى قاعدة غير قاعدة التطبيق |
| 3 | دالة ساكنة في السياق | `SalesDbContext.cs:187-190` | متغيّر البيئة `SALESSYSTEM_DB_CONNECTION` فقط | ❌ **كود ميت** — صفر مستهلك في الحل كله |
| 4 | مصنع «الآمن» للنسخ الاحتياطي | `SecureDbContextFactory.cs:22-29` | الإعدادات ثم متغيّر البيئة كاحتياط | ❌ **غير مسجَّل في DI** ⇒ `IBackupService` غير قابل للحلّ |

**الفجوة المقيسة في النسخ الاحتياطي (عيب سلوكي حقيقي):**

- `Program.cs:178` → `services.AddScoped<IBackupService, BackupService>()` ✅
- `Program.cs` → **صفر** `AddScoped<SecureDbContextFactory>` / `AddTransient<SecureDbContextFactory>`
- `BackupService` كان يطلب `SecureDbContextFactory` في مُنشئه ⇒ `GetRequiredService<IBackupService>()` كان يرمي `Unable to resolve service for type 'SecureDbContextFactory'`.
- لم يظهر ذلك في وضع التجربة لأن الفرع التجريبي يستخدم `MockBackupDesktopService`. **`frmBackup` في الوضع الحقيقي كان معطّلاً.**

**لماذا يهمّ هذا الآن:** المصدر الثاني (القيمة الحرفية `SalesSystemDb`) هو ما جعل أدوات EF تستهدف قاعدةً بينما التطبيق يستهدف أخرى — وهو نفس نوع الانحراف الذي طلب المالك إغلاقه.

### 1ب. حالة القواعد المقيسة في نفس اليوم (تغيّرت قبل هذا العمل)

| # | ما قِيس | القيمة |
|---|---|---|
| 1 | `SalesSystemDb` — `create_date` | **2026-11-20 13:30:44** · **34** جدولاً · **1** صف في `__EFMigrationsHistory` (`20261120065605_InitialCreate`) · **0** صفوف في `Products`/`Customers`/`SalesInvoices`/`Users`/`Units`/`SystemSettings` |
| 2 | النسخة المقيسة سابقاً في اليوم نفسه (42 جدولاً · 14 صنفاً · عميلان · 4 فواتير · 3 مستخدمين) | **لم تعد موجودة على هذا المثيل** |
| 3 | `SalesSystem_V1_Test` — `create_date` | **2026-11-20 13:37:22** · **34** جدولاً · صف الهجرة نفسه · بذور: `Users` 1 · `Units` 7 · `ProductCategories` 1 · `Customers` 1 · `Suppliers` 1 · `Warehouses` 1 · `CashBoxes` 1 · `SystemSettings` 43 · `DocumentSequences` 7 |
| 4 | أحدث نسخة احتياطية على القرص | `…\Backup\SalesSystemDb_before_realrun_20261112_223032.bak` — **1.14 MB** · 2026-11-12 22:30 · `RESTORE HEADERONLY` يؤكد `DatabaseName = SalesSystemDb` (قراءة فقط) |

> **حدّ المسؤولية:** لم ينفّذ أي وكيل في هذه الجلسة `DROP` ولا `ALTER` ولا `database update`. كل ما نُفِّذ على SQL قراءة فقط: `sys.databases` · `sys.tables` · `INFORMATION_SCHEMA` · `COUNT(*)` · `RESTORE HEADERONLY`. إعادة إنشاء `SalesSystemDb` حدثت **قبل** هذا العمل ولا تُنسب إلى هذه الموجة.

---

## 2. القرار

**مصدر واحد، بيت واحد، وبلا مصنع:**

| # | القرار | السبب |
|---|---|---|
| 1 | المصدر الوحيد = `ConnectionStrings:DefaultConnection` في `SalesSystem.Desktop/appsettings.json` | أمر المالك · والملف هو ما يقرأه التطبيق فعلاً |
| 2 | بيت واحد للحلّ = `SalesSystem.DataAccess/Persistence/ConnectionStringProvider.cs` | `RULE-N169` — اسم المفتاح واسم الملف وترتيب البحث في مكان واحد |
| 3 | **حذف `SalesDbContextFactory`** وتهيئة `SalesDbContext` نفسه: مُنشئ بلا وسائط + `OnConfiguring` | هذا هو **المسار (3)** الموثّق رسمياً في EF Core: «Using a constructor with no parameters … configured using the `OnConfiguring` method» — فيصير السياق «صنفاً عادياً» كما طلب المالك |
| 4 | **حذف `SecureDbContextFactory`** ودمج سطره الوحيد في `BackupService` | لا يُنشئ `DbContext` إطلاقاً، وغير مسجَّل في DI، ومستهلكه الوحيد `BackupService` |
| 5 | حذف `SalesDbContext.GetConnectionString()` الساكنة | صفر مستهلك · تقرأ متغيّر بيئة فقط |

**لماذا لا ينكسر `dotnet ef` بعد حذف المصنع — نصّ التوثيق الرسمي حرفياً:**
> «If an `IDesignTimeDbContextFactory<TContext>` is found, the tools use it instead of the other creation patterns. … If the DbContext can't be obtained from the application service provider, the tools look for the derived DbContext type inside the project. Then they try to create an instance using a constructor with no parameters. This can be the default constructor if the DbContext is configured using the `OnConfiguring` method.»

و`Program.cs` **لا يحتوي `CreateHostBuilder`** (مقيس = 0)، فالمسار (2) لا يُستدعى، وتهبط الأدوات على المسار (3) الذي أضفناه.

---

## 3. التغيير المنفَّذ

| # | الملف | التغيير | الأسطر |
|---|---|---|---|
| 1 | `DataAccess/Persistence/ConnectionStringProvider.cs` | **ملف جديد** — الحلّ الوحيد: `Resolve(IConfiguration?)` → الإعدادات إن وُجدت، وإلا يبحث عن `SalesSystem.Desktop/appsettings.json` صعوداً (8 مستويات من مجلد التشغيل ومجلد التطبيق) ثم يقرأه بـ`System.Text.Json`. فشل صريح برسالة عربية، بلا قيمة حرفية وبلا متغيّر بيئة | +96 |
| 2 | `DataAccess/SalesDbContextFactory.cs` | **حُذف** | −24 |
| 3 | `DataAccess/Persistence/SecureDbContextFactory.cs` | **حُذف** | −33 |
| 4 | `DataAccess/SalesDbContext.cs` | + `using SalesSystem.DataAccess.Persistence;` · + مُنشئ بلا وسائط · + `OnConfiguring` محروس بـ`IsConfigured` · − الدالة الساكنة الميتة | +18 / −5 |
| 5 | `DataAccess/Services/BackupService.cs` | `SecureDbContextFactory` → `IConnectionStringProtector` + `IConfiguration` + خاصية `ConnectionString` واحدة تحلّ محلّ 4 استدعاءات | +13 / −7 |
| 6 | `Desktop/Program.cs` | سطر واحد: `context.Configuration.GetConnectionString("DefaultConnection")` → `ConnectionStringProvider.Resolve(context.Configuration)` | +1 / −1 |

`OnConfiguring` الملحق:

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    // وقت التشغيل: الخيارات تأتي من DI في Program.cs (AddDbContext + UseSqlServer) — لا نلمسها.
    // وقت التصميم (dotnet ef): بلا خيارات، فنقرأ النص الوحيد من appsettings.json عبر ConnectionStringProvider.
    if (!optionsBuilder.IsConfigured)
        optionsBuilder.UseSqlServer(ConnectionStringProvider.Resolve());
}
```

---

## 4. البوابات المقيسة

| # | البوابة | الأمر | النتيجة |
|---|---|---|---|
| 1 | بناء الحل | `dotnet build .\SalesSystem.slnx` | ✅ **0 Errors / 112 Warning(s)** (مرتان: مع `ArtifactsPath` وبدونه) |
| 2 | `dotnet ef` — بدء التشغيل مكتبة (`DataAccess`) | `dotnet ef dbcontext info --project SalesSystem.DataAccess --startup-project SalesSystem.DataAccess --no-build` | ✅ `Type: SalesSystem.DataAccess.SalesDbContext` · `Database name: SalesSystem_V1_Test` · `Data source: .` |
| 3 | `dotnet ef` — بدء التشغيل تطبيق WinForms (`Desktop`) | نفس الأمر بـ`--startup-project SalesSystem.Desktop` | ✅ نفس الناتج حرفياً — بلا نافذة ولا تعليق ولا استدعاء لـ`Program.Main` |
| 4 | صفر مصنع | `grep -rn "SalesDbContextFactory" SalesSystem` | ✅ **0** |
| 5 | صفر مصنع آمن | `grep -rn "SecureDbContextFactory" SalesSystem` | ✅ **0** |
| 6 | صفر متغيّر بيئة | `grep -rn "SALESSYSTEM_DB_CONNECTION" SalesSystem/**/*.cs` | ✅ **0** |
| 7 | صفر قيمة اتصال حرفية | `grep -rn "Server=\." SalesSystem/**/*.cs` | ✅ **0** |
| 8 | موضع واحد لاسم المفتاح | `grep -rn "DefaultConnection" SalesSystem/**/*.cs` | ✅ **2** — كلاهما في `ConnectionStringProvider.cs` (تعليق XML + `const`) |
| 9 | لا التباس في DI | `AddScoped<SalesDbContext>` / `AddTransient<SalesDbContext>` | ✅ **0** — `AddDbContext` وحدها (سطر 164) ومُنشئ الخيارات كما هو |

---

## 5. المخاطر والحدود

| # | الخطر | الضبط المقيس |
|---|---|---|
| 1 | وقت التشغيل قد يتأثر بالمُنشئ الجديد | `IsConfigured` يمنع أي مساس بالخيارات القادمة من DI؛ والبناء 0 أخطاء. **لم يُشغَّل التطبيق** (`RULE-N117`) فالتشغيل يبقى على المالك |
| 2 | `frmBackup` لم يُختبر وقت التشغيل | العيب القديم كان **فشل حلّ خدمة** مؤكَّداً بالكود (لا تسجيل لـ`SecureDbContextFactory`)؛ الآن كلتا التبعيتين مسجَّلتان (`IConnectionStringProtector` سطر 179 · `IConfiguration` من المضيف). يبقى تأكيد المالك |
| 3 | لو أُضيف `Program.CreateHostBuilder` لاحقاً | ستستخدمه أدوات EF أولاً بدل المسار (3) — والناتج **نفس** النص لأنه يأتي من `AddDbContext` ← `ConnectionStringProvider`؛ فلا ينكسر شيء |
| 4 | `SalesDbContextFactory` كان موصى به رسمياً لتطبيقات ذات بدء تشغيل خاص بالنظام | الحل المعتمد هو المسار الموثّق الآخر (مُنشئ بلا وسائط + `OnConfiguring`)، **ومُتحقَّق منه بأمر فعلي على هذا المشروع** لا بالنظرية |
| 5 | `dotnet ef` من خارج المستودع أكثر من 8 مستويات | يرمي رسالة عربية تسمّي `ConnectionStrings:DefaultConnection` — فشل صريح لا هبوط صامت على قاعدة أخرى |

---

## 6. قاعدة دائمة (لا تُنسى)

1. **نص اتصال واحد في الحل كله:** `SalesSystem/SalesSystem.Desktop/appsettings.json` → `ConnectionStrings:DefaultConnection`.
2. **ممنوع** كتابة `Server=…` أو `Database=…` أو `SALESSYSTEM_DB_CONNECTION` في أي ملف `.cs`.
3. أي مستهلك جديد يستدعي `ConnectionStringProvider.Resolve(...)` — ولا يعرف اسم المفتاح ولا اسم الملف.
4. **ممنوع** إضافة `IDesignTimeDbContextFactory` ثانٍ: `SalesDbContext` يهيّئ نفسه في `OnConfiguring`.
5. `dotnet ef` يقرأ الملف نفسه الذي يقرأه التطبيق — **أمر التحقق:** `dotnet ef dbcontext info --project SalesSystem.DataAccess --startup-project SalesSystem.Desktop` ⇒ `Database name` يجب أن يطابق `appsettings.json`.

---

## 7. سجل التغيير

| التاريخ | التغيير |
|---|---|
| `2026-11-20` | القياس: 4 قرّاء للنص · مصدر ثانٍ حرفي في مصنع وقت التصميم · دالة ساكنة ميتة · `SecureDbContextFactory` غير مسجَّل في DI ⇒ `IBackupService` غير قابل للحلّ |
| `2026-11-20` | `ConnectionStringProvider` (ملف جديد) + حذف `SalesDbContextFactory` و`SecureDbContextFactory` + `SalesDbContext` يهيّئ نفسه + `BackupService` يستقلّ + سطر واحد في `Program.cs` |
| `2026-11-20` | التحقق: بناء **0 / 112** · `dotnet ef dbcontext info` في مساري البدء ⇒ `Database name: SalesSystem_V1_Test` · صفر بقايا بالأسماء الأربعة |
