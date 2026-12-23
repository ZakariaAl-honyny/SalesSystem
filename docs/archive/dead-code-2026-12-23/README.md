# حزمة `dead-code-2026-12-23` — أرشفة شاشة `frmCalculator` قبل إزالتها من المشروع

- **التاريخ:** 2026-12-23
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق (Archive & Documentation Officer).
- **السبب:** قرار المالك 2026-12-23 — استبدال شاشة الآلة الحاسبة الداخلية `frmCalculator` بأداة **آلة حاسبة ويندوز** تُفتح من «الأدوات ← الآلة الحاسبة» في `frmMain` عبر `calc.exe`؛ فأُرشفت الشاشة بملفاتها الثلاثة **قبل** إزالتها من المشروع (الأرشفة تسبق الإزالة — لا حذف من EMP-007).
- **الحالة وقت الأرشفة:** نسخ أرشيفية كاملة المحتوى (3 ملفات) — **لم يُحذف أي ملف من EMP-007** (الأرشفة تسبق الإزالة). **[مُتجاوَز بالتحديث أدناه]**
- **تحديث 2026-12-23 — الأصل أُزيل من `SalesSystem/**` بعد الأرشفة:** نُقلت الملفات الثلاثة فعلياً إلى `docs/archive/dead-code-2026-12-23/SalesSystem.Desktop/Screens/Tools/Forms/` وحُذف المصدر من `SalesSystem.Desktop/Screens/Tools/Forms/` — **النسخة الأرشيفية هي المرجع الوحيد**. `Program.cs` لم يعد يسجّل `frmCalculator` · زر «الأدوات ← الآلة الحاسبة» في `frmMain` يفتح `calc.exe` عبر `Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true })` مع `try/catch` و`Log.Error` و`clsDialogs.Error` برسالة عربية.
- **البناء بعد الإزالة (2026-12-23):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) · 91 Warning(s)** (مخرَج البناء من تقرير التنفيذ — لم أُعِد البناء بنفسي).

## 1. المحتوى (3 ملفات)

| # | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-23/`) |
|---|---|---|---|
| 1 | `frmCalculator.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.cs` |
| 2 | `frmCalculator.Designer.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.Designer.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.Designer.cs` |
| 3 | `frmCalculator.resx` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.resx` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.resx` |

- مساحة الاسم في النسخة الأصلية: `SalesSystem.Desktop.Screens.Tools.Forms` (لا تُغيَّر في النسخة الأرشيفية — تُحفظ كما هي).
- الشاشة أداة حساب محلية (Mock — لا خدمة بيانات) بلا أي أثر مالي/مخزني؛ استُبدلت بأداة ويندوز القياسية.

## 2. الفهرس والقيد

- **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` — قسم «2026-12-23 — حزمة `dead-code-2026-12-23`».
- **قيد `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-23 — «أرشفة شاشة `frmCalculator` وإزالتها من المشروع واستبدالها بآلة حاسبة ويندوز (قرار المالك)».
- **مرجع الوثائق العام:** `AGENTS.md` §8 (خريطة الملفات — `Screens/Tools/`) و§9 (حالة الوحدات — ملاحظة أداة الآلة الحاسبة).
- **قراءة الحزمة:** `docs/archive/README.md` §8.

## 3. القواعد

- لا تُعدَّل النسخ الأرشيفية لاحقاً؛ أي تحديث يُنشأ بنسخة جديدة بتاريخ جديد وسبب جديد مع الإشارة إلى هذه.
- الحذف ممنوع على EMP-007 — الأرشفة هي البديل الوحيد.
