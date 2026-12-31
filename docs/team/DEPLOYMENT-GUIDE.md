# دليل تصدير البرنامج إلى EXE وتثبيته على ويندوز (Deployment Guide) — 2026-12-31

> **المسار الرسمي الوحيد:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — كل أمر في هذا الدليل يُنفَّذ منه فقط.
> **المراجع:** `docs/team/RELEASE-OPERATING-MODEL.md` · `docs/PRODUCTION-READINESS.md`.
> **النوع:** دليل تشغيلي (توثيق فقط) — لا يعدّل كود المشروع ولا المثبّتات.
> **القاعدة الذهبية:** انسخ **المجلد كاملاً** (EXE + DLLs + `appsettings.json`) — **EXE وحده لا يعمل أبداً**.

---

## 1. الفرق بين Build وPublish

| | Build (بناء) | Publish (نشر/تصدير) |
|---|---|---|
| الأمر | `dotnet build` أو Build → Rebuild Solution في VS | `dotnet publish` أو Publish → Folder في VS |
| الناتج | `SalesSystem\SalesSystem.Desktop\bin\Release\net8.0-windows\` (ملفات ترجمة فقط) | مجلد نشر كامل جاهز للنقل: **EXE + كل الـDLLs + `appsettings.json` + ملفات التشغيل** |
| الغرض | التحقق من الكود (0 Errors) أثناء التطوير | نسخة تشغيل مستقلة على جهاز المستخدم |
| قابل للنقل لجهاز آخر؟ | ❌ (يعتمد على مخرجات بقية المشاريع وبعض المسارات) | ✅ (خصوصاً Self-contained) |

> **الخطأ الأكثر شيوعاً:** أخذ `SalesSystem.Desktop.exe` وحده من `bin\Release\…` إلى جهاز آخر ⇒ البرنامج لا يفتح لأنه لا يجد بقية المكتبات ولا `appsettings.json`. **الصحيح: Publish ثم نسخ المجلد كاملاً.**

---

## 2. الخطوة 1 — البناء (تأكد 0 Errors)

من مجلد `SalesSystem` تحت المسار الرسمي:

```powershell
cd "C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem"
dotnet build .\SalesSystem.slnx -c Release -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts
```

- أو من Visual Studio: **Build → Rebuild Solution** (تأكد أن التكوين `Release`).
- **المطلوب: `0 Error(s)`** — لا تُكمل إلى النشر قبل ذلك.

---

## 3. الخطوة 2 — اختيار نوع النشر

| | Framework-dependent (`--self-contained false`) | **Self-contained win-x64 (موصى به)** |
|---|---|---|
| يحتاج .NET على الجهاز؟ | ✅ **نعم** — .NET 8 Desktop Runtime x64 | ❌ لا — كل اللازم داخل المجلد |
| حجم المجلد | صغير (~5–15 MB) | كبير (~150–250 MB) |
| مناسب لـ | أجهزة تطويرك / فكّ اختبار سريع | **بيع/تسليم لجهاز المستخدم** |

> ⚠️ **لا تفعّل Trimming** (Publish trimming): WinForms وEF Core يعتمدان على Reflection فيُقصّ الكود اللازم ويتعطّل البرنامج وقت التشغيل. اتركه **`false`** دائماً.

---

## 4. الخطوة 3 — النشر من Visual Studio (Publish → Folder)

1. في Solution Explorer: **زر يمين على مشروع `SalesSystem.Desktop` → Publish…**
2. اختر **Folder** ثم اضبط مسار المجلد مثل `C:\SalesSystemPublish` ثم Finish.
3. اضغط **Show all settings** واضبط:

| الإعداد | القيمة |
|---|---|
| Configuration | `Release` |
| Target framework | `net8.0-windows` |
| Deployment mode | `Self-contained` |
| Target runtime | `win-x64` |
| Produce single file | اختياري (إن فُعّل فـ`appsettings.json` يبقى بجانب الـEXE) |
| ReadyToRun | اختياري (تسريع إقلاع مقابل حجم أكبر) |
| Trimming | **غير مفعّل** |

4. **Save** ثم **Publish**.
5. **الناتج في `C:\SalesSystemPublish`:** `SalesSystem.Desktop.exe` + `appsettings.json` + بقية الملفات (DLLs · `.deps.json` · `.runtimeconfig.json` …). **لا تحذف منها شيئاً.**

---

## 5. الخطوة 4 — النشر من PowerShell (أوامر جاهزة)

من مجلد `SalesSystem` تحت المسار الرسمي:

**Self-contained (موصى به):**

```powershell
cd "C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem"
dotnet publish .\SalesSystem.Desktop\SalesSystem.Desktop.csproj -c Release -r win-x64 --self-contained true -o "C:\SalesSystemPublish"
```

**Framework-dependent (يحتاج Runtime على الجهاز):**

```powershell
dotnet publish .\SalesSystem.Desktop\SalesSystem.Desktop.csproj -c Release -r win-x64 --self-contained false -o "C:\SalesSystemPublish"
```

**Single-file (اختياري — أضف هذه المعاملات):**

```powershell
dotnet publish .\SalesSystem.Desktop\SalesSystem.Desktop.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:PublishTrimmed=false -o "C:\SalesSystemPublish"
```

> - مع Single-file يبقى **`appsettings.json` ملفاً مستقلاً بجانب الـEXE** (يُقرأ منه ولا يُدمج).
> - **أغلق البرنامج قبل إعادة النشر** (البرنامج المفتوح يقفل الملفات فيفشل النسخ `MSB3021`).
> - عند إعادة النشر نظّف الهدف: `Remove-Item "C:\SalesSystemPublish\*" -Recurse -Force` ثم أعِد الأمر.

---

## 6. الخطوة 5 — `appsettings.json` داخل مجلد النشر

هو الملف الذي يقرأه البرنامج **بجانب الـEXE**. **إعادة النشر تستبدله** بنسخة من المصدر (`SalesSystem\SalesSystem.Desktop\appsettings.json`) — لذلك بعد كل نشر راجع هذا الملف وعدّله إن لزم.

### 6.1 مثال الوضع الحقيقي (Real — مع قاعدة البيانات)

```json
{
  "AppSettings": {
    "UseMockData": false
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=SalesSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Backup": {
    "DefaultBackupPath": "D:\\SalesSystemBackups"
  }
}
```

بدائل نص الاتصال:
- **SQL Express:** `Server=.\SQLEXPRESS;Database=SalesSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`
- **مصادقة SQL (User/Password):** `Server=.;Database=SalesSystemDB;User Id=sa;Password=YourStrongPassword;MultipleActiveResultSets=true;TrustServerCertificate=True`

### 6.2 مثال الوضع التجريبي (Mock — بلا قاعدة بيانات)

```json
{
  "AppSettings": {
    "UseMockData": true
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=SalesSystemDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "Backup": {
    "DefaultBackupPath": "D:\\SalesSystemBackups"
  }
}
```

- `UseMockData: true` = بلا قاعدة بيانات — البيانات في الذاكرة **وتضيع عند إغلاق البرنامج**.
- الدخول في Mock: `admin` / `111`.

### 6.3 مجلد السجلات (`Logging:LogDirectory`) — اختياري

- الافتراضي: السجلات في مجلد **`Logs` بجانب الـEXE**، واسم ملف الأخطاء **`AI_Error_Log_*.txt`** (تدوير يومي · 30 يوماً).
- إن ثُبّت البرنامج في مجلد **غير قابل للكتابة** (مثل `Program Files`) حدّد مساراً قابلاً للكتابة:

```json
{
  "Logging": {
    "LogDirectory": "C:\\Users\\Public\\Documents\\SalesSystem\\Logs"
  }
}
```

### 6.4 حقائق التشغيل الحقيقي (مهمة)

- **أول إقلاع بـ`UseMockData: false`** يطبّق **Migrations** ثم يزرع البيانات الأساسية (`DbSeeder`) ويُزامن ترقيم المستندات — تلقائياً.
- المستخدم الأول: **`admin`** وكلمة السر الافتراضية **`111`** مع **إجبار تغيير كلمة السر عند أول دخول**.
- **فشل التهيئة (اتصال/صلاحيات):** رسالة «**تعذر تجهيز قاعدة البيانات…**» ثم **إغلاق فوري** (fail-closed — لا شاشة دخول على قاعدة غير جاهزة). التفاصيل الكاملة في ملف السجل.
- **`Backup:DefaultBackupPath`:**
  - على قرص النظام `C:` **يُتجاهل** (النظام يرفض النسخ الاحتياطي على قرص النظام).
  - `A:\SalesSystemBackups` غير مناسب (غالباً القرص غير موجود).
  - **استخدم قرصاً حقيقياً غير `C:`** مثل `D:\SalesSystemBackups`، أو اتركه فارغاً فيختار البرنامج مساراً مناسباً.
- **صور المنتجات** تُخزَّن في `%AppData%\SalesSystem\Images` (خارج مجلد البرنامج — تبقى بعد إعادة التثبيت).

---

## 7. الخطوة 6 — التشغيل والتجربة على الجهاز

1. شغّل `SalesSystem.Desktop.exe` من مجلد النشر.
2. **SmartScreen** (لأن الملف غير موقّع): **More info → Run anyway**.
3. شاشة الدخول: `admin` / `111` ← يطلب تغيير كلمة السر عند أول دخول.
4. **تجربة سريعة:** إضافة صنف · فاتورة بيع · طباعة · تصدير Excel.

### أعطال شائعة وحلولها

| الأعراض | السبب | الحل |
|---|---|---|
| «التطبيق لا يعمل» / نواقص DLL | نُسخ EXE وحده | انسخ **المجلد كاملاً** من مجلد النشر |
| رسالة عن إعدادات/اتصال مفقود | نسيان `appsettings.json` | ضعه بجانب الـEXE (كما في مجلد النشر) |
| «تعذر تجهيز قاعدة البيانات…» | SQL Server متوقف · اسم الخادم/قاعدة خطأ · صلاحيات المستخدم | شغّل خدمة SQL Server · صحّح `DefaultConnection` · اضبط الصلاحيات · راجع السجل |
| لا تُحفظ السجلات/الألوان/الإعدادات | التثبيت في `Program Files` بلا صلاحية كتابة | ثبّت في `C:\SalesSystem` أو `%LocalAppData%\Programs\SalesSystem`، أو اضبط `Logging:LogDirectory` |
| تعذّر حفظ النسخة الاحتياطية | `DefaultBackupPath` على `C:` أو `A:` | قرص حقيقي غير `C:` (مثل `D:\SalesSystemBackups`) |

- **السجل:** `Logs\AI_Error_Log_*.txt` بجانب الـEXE (أو `Logging:LogDirectory`). اقرأ آخر ملف عند أي فشل.

---

## 8. الخطوة 7 — التثبيت على الجهاز

### 8.1 الطريقة البسيطة (نسخ مجلد)

1. انسخ مجلد النشر كاملاً إلى `C:\SalesSystem` أو `%LocalAppData%\Programs\SalesSystem` (لا تستخدم `Program Files` بدون ضبط `Logging:LogDirectory`).
2. أنشئ اختصاراً على سطح المكتب إلى `SalesSystem.Desktop.exe`.

### 8.2 الطريقة الاحترافية — Inno Setup (مثبّت Setup.exe)

**تحذير:** **لا تستخدم** `Installer\SalesSystem.iss` ولا `Installer\setup.iss` الموجودَين — فهما **قديمان** (يستهدفان `SalesSystem.DesktopPWF` / `SalesSystem.Api` / net10 / خدمة ويندوز) ولا يطابقان المشروع الحالي.

**الخطوات:**
1. نزّل **Inno Setup** من موقعه الرسمي وثبّته.
2. أنشئ ملف سكربت جديداً (مثلاً `Installer\SalesSystem.New.iss`) بالقالب التالي — **نص فقط للاسترشاد** (لم يُنشأ ضمن هذا الدليل):

```ini
#define MyAppName "نظام إدارة المبيعات"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Sales System"
#define MyAppExeName "SalesSystem.Desktop.exe"

[Setup]
AppId={{A7B1C2D3-1111-4E5F-9A0B-000000000001}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\SalesSystem
DefaultGroupName={#MyAppName}
OutputDir=Output
OutputBaseFilename=SalesSystem-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "arabic"; MessagesFile: "compiler:Languages\Arabic.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "C:\SalesSystemPublish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
```

3. في Inno Setup: **Compile** ← الناتج **`Installer\Output\SalesSystem-Setup-1.0.0.exe`**.
4. وزّع `SalesSystem-Setup-1.0.0.exe` — يثبّت في `%LocalAppData%\Programs\SalesSystem` بلا صلاحيات إدارية، ويُنشئ اختصارات.
5. **الإزالة:** Settings → Apps → «نظام إدارة المبيعات» → Uninstall.

> **ملاحظة:** بديل **Visual Studio Installer Projects (MSI)** أثقل ويحتاج تثبيت إضافة (extension) وحدها في VS، ولا يضيف قيمة مقابل Inno Setup لهذا التطبيق.

---

## 9. الخطوة 8 — متطلبات تشغيل على جهاز آخر

| المتطلب | التفصيل |
|---|---|
| النظام | Windows 10 أو 11 — **64-bit** |
| .NET | Self-contained: **لا يحتاج** تثبيت .NET · Framework-dependent: يحتاج **.NET 8 Desktop Runtime x64** |
| قاعدة البيانات | إن كان Real: SQL Server متاح ونص الاتصال صحيح وصلاحيات المستخدم كافية |
| النقل | انسخ **المجلد كاملاً** أو استخدم `SalesSystem-Setup-1.0.0.exe` — لا EXE وحده |
| الإعدادات | لكل جهاز `appsettings.json` صحيح (نص الاتصال · `UseMockData` · مسار النسخ الاحتياطي) |
| تشفير DPAPI | نص اتصال مشفّر بـ**DPAPI (LocalMachine)** قد **لا يُفكّ على جهاز آخر** — انقله كنص عادي ثم اترك البرنامج يشفّره على الجهاز الجديد |
| الصور والإعدادات المحفوظة | الصور في `%AppData%\SalesSystem\Images` على الجهاز الأصلي (انقلها يدوياً عند الحاجة) |

---

## 10. ملاحظات أخيرة

- **خصائص اختيارية في `SalesSystem.Desktop.csproj`** (للإرشاد فقط — بلا تعديل في هذا الدليل):

```xml
<PropertyGroup>
  <AssemblyName>SalesSystem.Desktop</AssemblyName>
  <ApplicationIcon>Resources\AppIcon.ico</ApplicationIcon>
  <Version>1.0.0</Version>
  <FileVersion>1.0.0.0</FileVersion>
  <Product>نظام إدارة المبيعات</Product>
</PropertyGroup>
```

- **تحذير SmartScreen** طبيعي للملفات غير الموقّعة. الحل الاحترافي طويل المدى: **Code Signing** (شهادة توقيع كود) باسم الشركة.
- **لا تنسخ الـEXE وحده أبداً** — النسخة الصحيحة هي المجلد كاملاً من `dotnet publish`.
- بعد كل تعديل كود: **أعِد البناء ثم أعِد النشر** ثم راجع `appsettings.json` في مجلد النشر.
