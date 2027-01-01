# TASK-001 — AccountingLab (مشروع تعلم المحاسبة بالبرمجة)

**الحالة:** `IN_PROGRESS` (المراجعة المستقلة جارية) · **التاريخ:** 2027-01-01 · **الحجم:** L (مشروع جديد)

> تحديث الحالة 2027-01-01: من «مفتوحة» إلى `IN_PROGRESS` — المراجعة المستقلة جارية (المصدر: تكليف EMP-001).
>
> تحديث الحالة 2027-01-01 (لاحق): من `IN_PROGRESS` إلى `DONE` — البناء النهائي 0 Errors والمراجعتان مكتملتان (المصدر: تكليف EMP-001). التفاصيل في قسم «الإغلاق النهائي (2027-01-01)» أدناه. المتبقي: الكومِت وإغلاق `docs/TASKS/ACTIVE.md` — من مسؤولية `orchestrator`.

## الهدف
مشروع محاسبي تعليمي صغير ونظيف (4 مشاريع) لتعلم أساسيات المحاسبة عبر الكود:
شجرة الحسابات → القيد المزدوج → القيد اليومي (مسودة/ترحيل/إلغاء بقيد عكسي) → ميزان المراجعة.

## القرارات
- النظام القديم `SalesSystem` أُرشف في الكومِت `49c5643` والوسم `archive/sales-system-v5` ثم حُذف من الشجرة.
- قاعدة بيانات جديدة منفصلة `AccountingLearnDb` (SQL Server المحلي) — لا نلمس قاعدة النظام القديم.
- المرحلة الأولى: دليل الحسابات + القيود اليومية + ميزان المراجعة.
- المرحلة الثانية (لاحقاً): دفتر الأستاذ · قائمة الدخل · الميزانية العمومية.

## البنية
```
AccountingLab/
├── AccountingLab.Domain/    الكيانات + Enums + قواعد العمل
├── AccountingLab.Data/      EF Core + DbContext + Configurations + Migration + Seeder
├── AccountingLab.Business/  Result<T> + DTOs + Interfaces + Services
└── AccountingLab.Desktop/   WinForms (RTL · Tahoma · رسائل عربية)
```

## الموجات
| الموجة | المحتوى | الحالة |
|---|---|---|
| 0 | كومِت + وسم الأرشيف | ✅ `49c5643` / `archive/sales-system-v5` |
| 1 | حذف القديم + هيكل الحل + طبقة Domain | ✅ (4 مشاريع + 7 ملفات Domain + حذف `SalesSystem/`) |
| 2 | طبقة Data (+ Seeder) + طبقة Business | ✅ (DbContext + 3 Configurations + Seeder 31 حساباً/7 قيود + 17 ملف Business) |
| 3 | Migration + طبقة Desktop (4 شاشات) | 🔄 Migration `InitialCreate` ✅ · وكيلا الواجهة يعملان |
| 4 | مراجعة + LESSONS.md + اختبار يدوي | 🔄 `docs/LESSONS.md` ✅ |
| 5 | تحديث نظام الموظفين (الطاقم EMP) من `new Agents data/agents` (2026-12-28) بنسخة AccountingLab | ✅ 13 وكيلاً + `docs/team/**` + تحديث AGENTS.md + أرشفة 5 وكلاء قدماء |

## الأدلة المقيسة (2027-01-01)
- `dotnet build .\AccountingLab\AccountingLab.slnx` → **0 Errors** (تحذيرات NU1900 فقط: مصدر بيانات الثغرات غير متاح أوفلاين).
- Migration: `AccountingLab/AccountingLab.Data/Migrations/20270101145243_InitialCreate.cs` → 3 جداول (`Accounts` · `JournalEntries` · `JournalEntryLines`) + الفهارس + CHECK `CK_JournalEntryLines_Amount`.
- تحديث الطاقم (الموجة 5 — 2027-01-01): 13 ملف وكيل في `.opencode/agents/` — YAML صالح لكل ملف (تحقق آلي) · صفر مراجع `SalesSystem` خارج رابط الـremote · صفر مراجع لملفات `docs/GOVERNANCE|QUALITY|prompts|MOCK-COVERAGE` · كل مسارات `docs/**` المشار إليها موجودة · 5 وكلاء قدماء مؤرشفون في `docs/archive/agents-old/`.

## الأدلة
- **البناء:** `dotnet build .\AccountingLab\AccountingLab.slnx` → **0 Errors** · 10 تحذيرات (6 × NU1900 بسبب تعذّر الوصول لبيانات الثغرات أوفلاين · 4 × CS8669 في ملفات Designer الأربعة).
- **Migration:** `AccountingLab/AccountingLab.Data/Migrations/20270101145243_InitialCreate.cs` → 3 جداول `Accounts` · `JournalEntries` · `JournalEntryLines` + الفهارس + CHECK `CK_JournalEntryLines_Amount` (أُنشئت 2027-01-01).
- **البذور:** 31 حساباً · 6 قيود مرحّلة (`JE-000001`…`JE-000006`) + قيد مسودة (`JE-000007`).
- **الملفات:** Domain (7 ملفات) · Data (6 ملفات + Migration) · Business (17 ملفاً) · Desktop (`Program.cs` · `Helpers/UiHelper.cs` · 4 شاشات × ملفان).
- **قاعدة تنظيمية:** الترحيلات للمالك وحده من الآن (الترحيل الأولى سُجّل قبل تحديث `AGENTS.md`).

## ملاحظات
- ملفات الواجهة (الموجة 3): `Program.cs` · `Helpers/UiHelper.cs` · `Screens/frmMain.*` · `frmAccounts.*` · `frmJournalEntries.*` · `frmTrialBalance.*`.
- صلاحيات المدير (قرار المالك 2027-01-01 «نفذ» — نسخة AccountingLab من الطاقم الجديد): `orchestrator` للقراءة فقط (`edit "*" → deny`) + أوامر `git` العادية و`dotnet build`؛ كتابة الوثائق موزعة على `task-coordinator` · `archive-documentation-officer` · `agent-maintainer` · `product-analyst` · `ui-ux-designer` · `employee-improvement-reviewer`.
- السياسة: اختبار يدوي بلا اختبارات آلية وبلا طبقة Mock؛ الترحيلات للمالك وحده؛ الرفع تلقائي بعد التحقق في غير الحسّاس (`docs/team/DIRECTION-PROTOCOL.md` §3).

## الإغلاق النهائي (2027-01-01)

**الحالة:** `DONE` — اكتمل البناء والمراجعتان. المتبقي: الكومِت وإغلاق `docs/TASKS/ACTIVE.md` (يكملهما `orchestrator`).
**المصدر:** تكليف EMP-001 (2027-01-01). **لا يدّعي هذا السجل تنفيذ الاختبار اليدوي** — الاختبار يدوي ومسؤولية المالك (انظر `docs/reports/F-001-accounting-lab-delivery.md`).

### البناء النهائي (قياس 2027-01-01)
| الأمر | النتيجة |
|---|---|
| `dotnet build .\AccountingLab\AccountingLab.slnx` | **0 Errors · 6 Warnings** — كلها `NU1900` (تعذّر الوصول لبيانات الثغرات أوفلاين) |

### الترحيل
- `20270101145243_InitialCreate` — 3 جداول (`Accounts` · `JournalEntries` · `JournalEntryLines`) + الفهارس + CHECK `CK_JournalEntryLines_Amount` — سُجّل 2027-01-01.
- **قاعدة نافذة:** الترحيلات للمالك وحده من الآن — لا وكيل ينشئ أو يعدّل أو يشغّل `Migrations/**` أو `dotnet ef`.

### المراجعة المستقلة 1 (`code-reviewer`) — على الشريحة المنتهية
النتيجة: **0 Blocker · 2 Major · 13 Minor** (+ أمن: **0 حرج · 0 Major · 2 Minor**).

**الـMajor الاثنان أُغلِقا:**
| # | العيب | الإصلاح |
|---|---|---|
| (أ) | صف الإدخال الجديد في `frmJournalEntries` كان يُسقط السطر ويُظهر نجاحاً | `IsNewRow && IsRowEmpty` عند قراءة الأسطر + إضافة صف عادي (غير `IsNewRow`) في `StartNewEntry` |
| (ب) | إمكان جعل حساب له حركات «حساباً رئيسياً» | حارس في الكيان (`Account`) + في الخدمة (`Create`/`Update`) + إعادة التحقق عند الترحيل |

**إصلاحات Minor مغلقة:**
- فحص الأب عند التنشيط (لا تنشيط لحساب تحت أب معطّل).
- ترشيح استعلام ميزان المراجعة بالتاريخ (فصل ما قبل الفترة عن حركة الفترة).
- حارس بذر مزدوج (فصل حارس الحسابات عن حارس القيود).
- إزالة `ex.Message` من رسائل الشاشات والشاشة الرئيسية.
- رسالة النجاح بعد نجاح إعادة التحميل.
- توسيع نطاق التصفية ليشمل القيد المحفوظ.

### المراجعة 2 (تحقق) — 2027-01-01
النتيجة: **0 Blocker · 0 Major · 2 Minor** — أُغلقتا:
- رسالة `Program.cs` الثابتة.
- عدّاد السطر في `frmJournalEntries`.

### ملاحظات مؤجلة صراحةً (Minor — غير مانعة للإغلاق)
1. ربط حارس `Account.Update` بحالة الانتقال فقط.
2. FK/فهرس `ReversedByEntryId` (يحتاج ترحيلاً — للمالك).
3. سلسلة اتصال ثابتة في `DesignTimeDbContextFactory`.
4. ألوان حالة داخل الشاشتين بدل `UiHelper`.
5. تأكيد قبل التبديل مع تعديلات غير محفوظة.
6. `debounce` للبحث.
7. زر تحديث مكرر.
8. رسالة موحدة لفشل الترحيل/البذر في `Program.cs`.

### المنفَّذ مقابل المخطط
| المرحلة | المحتوى | الحالة |
|---|---|---|
| الأولى | شجرة الحسابات · القيود اليومية · ميزان المراجعة | ✅ منفَّذة |
| الثانية | دفتر الأستاذ · قائمة الدخل · الميزانية العمومية · قيود الإقفال | ⏳ مؤجلة |
