# TASK-096 — توحيد نظام تسجيل الأخطاء (Serilog): مسار ثابت + جسر ILogger + مستويات وملفات + بدء جلسة

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-096` |
| العنوان | توحيد نظام تسجيل الأخطاء (Serilog): مسار ثابت + جسر ILogger + مستويات وملفات + بدء جلسة |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` (`in-progress`) |
| الأولوية | عالية |
| الحساسية | عادي — تسجيل فقط بلا منطق أعمال/مال/مخزون ولا تغيير هيكل قاعدة بيانات |
| الموظف الأساسي | `EMP-004` / `implement-agent` (Desktop: `Helpers` + `Program.cs` + شاشة الشراء) — التعديلات مُنجَزة |
| المراجع المستقل | `EMP-006` — `code-reviewer` (**جولتان — انتهت إلى 0 Blocker · 0 Major · 0 Minor** في ملفات التسجيل الثلاثة) + Security Pass (**0/0/0**) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-29 |
| آخر تحديث | 2026-12-29 |
| مسار المخرج | هذه البطاقة + الكود داخل القائمة المغلقة (§2) + صف `TASK-096` في `docs/TASKS/INDEX.md` |
| مسار التشغيل (لبرامج الفحص فقط) | لا ينطبق (ليست برنامج الفحص `TASK-082`) |

## 1. الهدف / المشكلة

توحيد نظام تسجيل الأخطاء (Serilog) في تطبيق سطح المكتب: **مسار سجلات ثابت** بجانب التطبيق، **ملف أخطاء يومي فقط** (`Errors ONLY`)، **جسر `ILogger`** لاستدعاءات `Microsoft.Extensions.Logging` (Error/Critical)، **SelfLog**، **علامة بدء/انتهاء جلسة**، مع **صفر تغيير** في منطق الأعمال أو الشاشات أو الرسائل أو `Result Pattern` أو الهيكل.

**الفجوات المقيسة (نقل EMP-001 — لا ادّعاء تحقق شخصي):**
- `MinimumLevel.Error` فقط ⇒ استدعاءات `ILogger` في `Business` (461 استدعاءً) و`DataAccess` (52 استدعاءً) **غير مرئية** في السجلات.
- **لا جسر** بين `Microsoft.Extensions.Logging.ILogger` وSerilog.
- `clsDialogs.Error(string)` (**511 استدعاءً**) **لا يسجّل** — بينما `Error(Exception, string)` هو الوحيد الذي يسجّل (**استدعاء واحد**).
- **مسار نسبي** في `Program.cs:58` (`Logs/AI_Error_Log_.txt`) — يتوقف على مجلد العمل الحالي؛ وسجلات `SalesSystem.Desktop\Logs` القديمة (نوفمبر فقط) لم تعد تُكتب.
- **لا `SelfLog`** لمراقبة أخطاء Serilog نفسها، ولا **علامة بدء/انتهاء جلسة**.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- **المدخلات/المراجع (قراءة فقط):**
  - `AGENTS.md` — `RULE-N169`…`RULE-N172` (المكان الواحد) · `RULE-N230`/`RULE-N231` (حدود الطبقات — المكبدات خارج النطاق) · `RULE-N216` (الترحيلات للمالك وحده) · `RULE-N232`/`RULE-N233`/`RULE-N269` (الإغلاق والرفع).
  - `docs/TASKS/INDEX.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md`.
- **الملفات المسموح تعديلها/إنشاؤها (قائمة مغلقة نهائية):**
  - `SalesSystem/SalesSystem.Desktop/Helpers/AppLogging.cs` (**جديد**)
  - `SalesSystem/SalesSystem.Desktop/Helpers/SerilogLoggerProvider.cs` (**جديد**)
  - `SalesSystem/SalesSystem.Desktop/Program.cs` (**تعديل**)
  - `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` (**تعديل** — أُضيف إلى القائمة أثناء التنفيذ: تحويل 4 كتل `catch` إلى `clsDialogs.Error(ex, msg)` بدون تغيير الرسائل — مرجع التوسيع في §9)

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل — **التصميم النهائي (يحل محل التصميم الأولي)**

> **ملاحظة تاريخية:** التصميم الأولي كان بملفّين في السجلات (`AI_Error_Log_YYYYMMDD.txt` + `AI_Log_YYYYMMDD.txt` بـ`Warning +` وعلامات الجلسة). **أُلغي** بعد قرار المالك (2026-12-29): **تسجيل الأخطاء فقط** — لا `AI_Log_.txt` ولا `Warning`/`Information` تشغيلي.

- **1) مجلد السجلات القانوني (`AppLogging.cs`):** يُشتق تلقائياً من `AppContext.BaseDirectory` — يُحذف آخر مقطع `\bin\…` ويُلحق `Logs` ⇒ في بناءَي Debug/Release =
  `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\Logs\`؛
  بديل احتياطي `BaseDirectory\Logs` إن لم يوجد `\bin\`؛ ويمكن التجاوز بـ`Logging:LogDirectory` في `appsettings.json` (المسار النسبي يُحسم إلى `BaseDirectory`؛ JSON يُقبل فيه تعليقات وفواصل زائدة).
- **2) ملف الأخطاء الواحد الدوّار (`AI_Error_Log_YYYYMMDD.txt`):** `Error`/`Fatal` **+ علامات بدء/انتهاء الجلسة فقط** — احتفاظ **30** ملفاً يومياً. لا `AI_Log_.txt` ولا تسجيل `Warning`/`Information` تشغيلي.
- **3) ملف SelfLog (`AI_Log_SelfError.txt`):** يُفعَّل **قبل** إنشاء المجلد؛ بديل طارئ `%TEMP%\SalesSystem_Logs`؛ قفل + تدوير إلى `.old` عند تجاوز 1 MiB.
- **4) جسر `ILogger` → Serilog (`SerilogLoggerProvider.cs`):** يُسقط `Microsoft.Extensions.Logging.ILogger` إلى Serilog (بلا أي حزمة NuGet جديدة)؛ `IsEnabled` صحيح فقط لـ`Error`/`Critical` المُسقَطين إلى `Error+`؛ يُسجَّل عبر `HostBuilder.ConfigureLogging(AddProvider)`. استدعاءات `Business`/`DataAccess` بمستوى `Error`/`Critical` تصل الآن إلى ملف الأخطاء — **لا كل الـ513 استدعاءً**: `Information`/`Warning` تسقط بقرار Errors-Only.
- **5) `Program.cs`:** `ConnectionStringProvider.Resolve(context.Configuration)` في الوضع الحقيقي فقط · متغيّر `AppSettings` واحد · حرس `sessionStarted` بحيث لا يُكتب `SESSION END` إلا بعد `SESSION START` · في Mock تُكتب `Database=none` · **لا أسرار تُسجَّل أبداً**.
- **6) لا تغيير** في: منطق الأعمال · الرسائل العربية · `Result Pattern` · هيكل قاعدة البيانات · الترحيلات · `async`/التزامن.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)

- الكود: الملفات الأربعة في القائمة المغلقة (§2).
- هذه البطاقة `docs/TASKS/TASK-096-unified-error-logging.md` + صف `TASK-096` في `docs/TASKS/INDEX.md` بحالة `awaiting-owner`.
- **بناء مركزي: 0 Errors / 60 Warning(s)** (incremental؛ لا تحذير جديد من الملفات المعدَّلة) · **اختبارات: 186 Passed · 0 Failed · 0 Skipped** · **مراجعة `code-reviewer`: 0B/0M/0m** + **Security Pass: 0/0/0** · قائمة اختبار يدوي عربية للمالك (§16 — **5 خطوات · بانتظار التنفيذ**).

## 5. خارج النطاق صراحةً (ممنوع)

- `SalesSystem.DataAccess/Migrations/**` و`dotnet ef` وأي `ALTER`/`CREATE`/`DROP` — **للمالك وحده** (`RULE-N216`).
- أي تعديل على منطق الأعمال أو الشاشات (عدا كتل `catch` الأربع في `frmAddUpdatePurchaseInvoice.cs` — §2) أو الرسائل أو `Result Pattern` أو `async`/التزامن.
- `SalesSystem.Desktop/Services/Mock/**` (المكبدات لا تُعدَّل — `RULE-N231`).
- أي حزمة NuGet جديدة.
- ملفات خارج القائمة المغلقة (§2).
- `commit`/`push` بلا موافقة المالك.
- **تسجيل أخطاء المستخدم (Validation):** قرار المالك — أخطاء المستخدم تُعرض كإشعار تحقّق ولا تُسجَّل في سجل الأخطاء.

## 6. معايير القبول القابلة للتحقق

- [x] **بناء مركزي: 0 Errors / 60 Warning(s)** (incremental؛ لا تحذير جديد من الملفات المعدَّلة).
- [x] **الاختبارات الآلية: 186 Passed · 0 Failed · 0 Skipped** (`dotnet test --no-build` — `implement-agent`).
- [x] **مراجعة `code-reviewer` (جولتان):** النهائي **0 Blocker · 0 Major · 0 Minor** في ملفات التسجيل الثلاثة بعد إغلاق كل الـMinors · **Security Pass: 0 Blocker · 0 Major · 0 Minor** (لا أسرار/نصوص اتصال في السجل · المسار آمن ضد traversal · فشل التسجيل لا يُسقط التطبيق) · ملاحظة `N4` (14 كتلة `catch`) **ثبت أنها إيجابية كاذبة** (كلها تحمل `Log.Error` أصلاً — بلا تعديل).
- [x] **تدقيق الشاشات:** **460** كتلة `catch(Exception)` — بعد إصلاح **4** كتل، صار **0** كتلة `catch` تحمل `clsDialogs.Error(string)` بلا `Log.*` / `clsDialogs.Error(ex, ...)` (على مستوى grep).
- [ ] **اختبار المالك اليدوي (الجلسة):** ⏳ **لم يُنفَّذ — بانتظار المالك** — القائمة في §16 (5 خطوات): علامة `SESSION START` في `AI_Error_Log_YYYYMMDD.txt` بالمسار الثابت `SalesSystem.Desktop\Logs\` بلا `AI_Log_*.txt` · خطأ `ThirdPartyId` يُسجَّل مرة · رسالة تحقق لا تُسجَّل · عملية ناجحة لا تُسجَّل · `SESSION END` عند الإغلاق.
- [x] الملفات المتغيَّرة داخل القائمة المغلقة (§2) — **4 ملفات** (مع توثيق إضافة `frmAddUpdatePurchaseInvoice.cs` في §9) — والأدلة في §11/§14.
- [x] لا تغيير في منطق الأعمال/الشاشات (عدا 4 كتل `catch`)/الرسائل/`Result`/الهيكل/الترحيلات.
- [ ] **الحالة `awaiting-owner`** — لا `closed`/`done` قبل نتيجة اختبار المالك + اعتماد الرفع (`RULE-N262`).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` (**جولتان — 0B/0M/0m**) + Security Pass (**0/0/0**) |
| هل المهمة حساسة؟ | عادي — تسجيل فقط · **تنبيه:** انحراف الهيكل (§13) للمالك (`RULE-N216`) ولا يُصلَح هنا |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار يدوي للجلسة (§16) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — نتيجة اختبار المالك + اعتماد الرفع |
| هل يُسمح بأمر shell؟ | `dotnet build`/`dotnet test` للوكيل المخوّل فقط · البناء مركزي متسلسل واحد (`RULE-N270`) |
| هل يُسمح بـcommit/push؟ | لا — بعد موافقة المالك الصريحة فقط (`RULE-N232` · `RULE-N233` · `RULE-N244`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-29
> **نصوص قرار المالك (اقتباس حرفي — نقل EMP-001):**
> 1. «موضوع المسار، المسار التخزين الأخطاء وكذا. أحتاج إني أراجعها وأقول بسهولة. لذا أنا أقترح عليك هذا المسار. كيف تحط لي المسار هذا C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\Logs\ ماريك قبل ان نبداء التنفيذ»
> 2. «ابدأ»
> 3. «نفعّل تسجيل الأخطاء فقط في البرمجي. نعمل نظام لوجينج لكل شيء، فقط الأخطاء، نركز عليها الآن... ومعك إشعار الخطأ لازم يتأرشف من أجل إنه إحنا نحله، في خطأ في الكود»
> 4. «أخطاء المستخدم تعطيها إشعار Validation تحقق وكذا، ما يحتاج تسجيل أخطاء.»
> **نطاق القرار:** المسار القانوني = `SalesSystem.Desktop\Logs\` (مشتق من `AppContext.BaseDirectory`) · **الأخطاء فقط** (ملف أخطاء يومي واحد + SelfLog + علامة جلسة) · أخطاء التحقق للمستخدم لا تُسجَّل · الحفظ/الأرشفة لمعرفة الخطأ وحلّه.
> **سجّله:** EMP-008 (من تكليف EMP-001)

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-29 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة — الإصلاح البرمجي قيد التطبيق · صف `TASK-096` في `docs/TASKS/INDEX.md` |
| 2026-12-29 | `IN_PROGRESS` (تصميم أولي) | `IN_PROGRESS` (تصميم نهائي) | EMP-008 | **قرار المالك 2026-12-29 (§8):** تسجيل **الأخطاء فقط** + المسار `SalesSystem.Desktop\Logs\` — أُلغي ملف `AI_Log_YYYYMMDD.txt` و`Warning` التشغيلي · **توسيع القائمة المغلقة:** إضافة `frmAddUpdatePurchaseInvoice.cs` (تحويل 4 كتل `catch` إلى `clsDialogs.Error(ex, msg)` — الرسائل بلا تغيير) بعد تدقيق 460 كتلة `catch` |
| 2026-12-29 | `in-progress` | `awaiting-owner` | EMP-008 | **اكتمل التنفيذ والتحقق والمراجعة** — بناء مركزي **0 Errors / 60 Warning(s)** (incremental) · اختبارات **186/186** · `code-reviewer` جولتان: النهائي **0B/0M/0m** + Security Pass **0/0/0** · تدقيق `catch`: 4 أُصلحت ← **0** متبقٍ · **اختبار المالك اليدوي «لم يُنفَّذ — بانتظار المالك»** (§16) · صف `TASK-096` في `INDEX.md` → `awaiting-owner` |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-29 | مراجعة مستقلة — جولة 1 | `EMP-006` — `code-reviewer` | ملاحظات Minor أُغلقت كلها | — |
| 2026-12-29 | مراجعة مستقلة — جولة 2 (بعد الإصلاح) | `EMP-006` — `code-reviewer` | **0 Blocker · 0 Major · 0 Minor** في ملفات التسجيل الثلاثة | بعد إغلاق كل الـMinors · ملاحظة `N4` (14 كتلة `catch`) ثبت أنها **إيجابية كاذبة** — كلها تحمل `Log.Error` أصلاً (بلا تعديل) |
| 2026-12-29 | Security Pass | مراجع الأمان | **0 Blocker · 0 Major · 0 Minor** | لا أسرار/نصوص اتصال في السجل · المسار آمن ضد traversal · فشل التسجيل لا يُسقط التطبيق |
| — | اختبار المالك اليدوي | المالك | ⏳ **لم يُنفَّذ — بانتظار المالك** | القائمة في §16 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | نظام تسجيل أخطاء موحّد **Errors-Only** — مسار مشتق من `AppContext.BaseDirectory` ⇒ `SalesSystem.Desktop\Logs\` (بديل `BaseDirectory\Logs` · تجاوز `Logging:LogDirectory`) · ملف أخطاء يومي واحد `AI_Error_Log_YYYYMMDD.txt` (Error/Fatal + علامة جلسة — احتفاظ 30) · `AI_Log_SelfError.txt` (قبل إنشاء المجلد · بديل `%TEMP%\SalesSystem_Logs` · قفل + تدوير `.old` عند 1 MiB) · جسر `SerilogLoggerProvider` (`ILogger` → Serilog — بلا NuGet · Error/Critical فقط عبر `HostBuilder.ConfigureLogging(AddProvider)`) · `Program.cs`: `ConnectionStringProvider.Resolve` في الوضع الحقيقي فقط · `AppSettings` واحد · حرس `sessionStarted` (لا `SESSION END` بلا `SESSION START`) · Mock: `Database=none` · لا أسرار · 4 كتل `catch` في `frmAddUpdatePurchaseInvoice.cs` → `clsDialogs.Error(ex, msg)` بنفس الرسائل (§14) |
| الملفات المتغيرة | `SalesSystem/SalesSystem.Desktop/Helpers/AppLogging.cs` (جديد) · `SalesSystem/SalesSystem.Desktop/Helpers/SerilogLoggerProvider.cs` (جديد) · `SalesSystem/SalesSystem.Desktop/Program.cs` (تعديل) · `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` (تعديل — 4 كتل `catch`) |
| ما تم التحقق منه (بالأمر/المخرج) | **بناء مركزي:** 0 Errors / 60 Warning(s) (incremental؛ لا تحذير جديد من الملفات المعدَّلة) · **اختبارات:** `dotnet test --no-build` = 186 Passed · 0 Failed · 0 Skipped (`implement-agent`) · **`code-reviewer`:** جولتان → النهائي **0B/0M/0m** · **Security Pass:** 0/0/0 · **تدقيق `catch`:** 460 كتلة `catch(Exception)` ← 4 أُصلحت ← **0** كتلة `clsDialogs.Error(string)` بلا `Log.*`/`clsDialogs.Error(ex, ...)` (grep) |
| ما لم يُتحقق منه | **اختبار المالك اليدوي — «لم يُنفَّذ — بانتظار المالك»** (§16 — 5 خطوات) · **الترحيل:** لم يُنفَّذ — للمالك (`RULE-N216`) (§13) |
| المخاطر / العوائق المفتوحة | **عائق منفصل (ليس التسجيل):** انحراف الهيكل `Invalid column name 'ThirdPartyId'/'ThirdPartyKind'` — `Models`/`Configurations` فيها الأعمدة منذ `TASK-084` (`f8c614b`) و`Migrations` 4 ترحيلات نوفمبر فقط — **على المالك توليد/تطبيق الترحيل قبل اختبار الوضع الحقيقي الكامل** · استدعاءات `ILogger` بـ`Information`/`Warning` لا تظهر (بقرار Errors-Only) · `commit`/`push` لم يُنفَّذ (بانتظار موافقة المالك) |
| رابط/مرجع تقرير QA (إن وُجد) | `code-reviewer` (جولتان — 0B/0M/0m) + Security Pass (0/0/0) — §10/§15 |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة |

## 12. ملاحظات وروابط

- `AGENTS.md` §2.30 (`RULE-N169`…`RULE-N172`) · §2.41 (`RULE-N216`) · §2.45 (`RULE-N228`…`RULE-N233`) · §2.48 (`RULE-N243`…`RULE-N246`) · §2.56 (`RULE-N270`).
- `docs/TASKS/INDEX.md` · `docs/TASKS/TASK-095-full-sync-conversion.md` (المهمة السابقة).

## 13. النتائج المقيسة (محدَّثة 2026-12-29 — نقل EMP-001)

- **السجل اليومي (2026-12-29):** `SalesSystem.Desktop\bin\Debug\net8.0-windows\Logs\AI_Error_Log_20261229.txt` فيه **7 مدخلات**:
  - **2** أخطاء قديمة من `GreenThemeHelper` — 08:04:42.
  - **5** أخطاء SQL — 19:31–19:32: `Invalid column name 'ThirdPartyId'` / `'ThirdPartyKind'` من `DirectCustomerService.GetAll` و`DirectSupplierService.GetById`/`GetAll` (`CustomerService`/`SupplierService` عبر `PartyBalanceCalculator` ← `CashReversals`).
- **انحراف الهيكل — عائق منفصل عن التسجيل (للمالك وحده · `RULE-N216`):** `Models`/`Configurations` تحتوي `ThirdPartyId`/`ThirdPartyKind` منذ `TASK-084` (الكومِت `f8c614b`)، بينما `DataAccess\Migrations` فيه **4 ترحيلات (نوفمبر) فقط** وبلا أعمدة `ThirdParty`؛ فيجب على المالك توليد/تطبيق الترحيل قبل **اختبار الوضع الحقيقي الكامل** — **ممنوع على الوكلاء تعديل `Migrations/**`** — وهو مسجَّل **5 مرات** في سجل اليوم القديم.
- **السجلات القديمة:** `SalesSystem.Desktop\Logs` (نوفمبر فقط) لم تعد تُكتب.
- **فجوات التسجيل المقيسة سابقاً — حالتها بعد التنفيذ:** `MinimumLevel.Error` (بقي Errors-Only بقرار المالك — لكن جسر `ILogger` أُضيف لـError/Critical) · لا جسر `ILogger` (**أُضيف**) · `clsDialogs.Error(string)` (511 استدعاءً) لا يسجّل (**المُصلَح:** 4 كتل `catch` في `frmAddUpdatePurchaseInvoice.cs` تحوّلت إلى `clsDialogs.Error(ex, msg)` — **وبقي 0 كتلة** `clsDialogs.Error(string)` بلا تسجيل بعد التدقيق على 460 كتلة `catch(Exception)`) · مسار نسبي (**صار ثابتاً مشتقاً من `AppContext.BaseDirectory`**) · لا `SelfLog` ولا علامة جلسة (**أُضيفا**).

## 14. التنفيذ (Execution) — 2026-12-29 (نقل EMP-001)

- **الملفات المُسلَّمة (4 — قائمة مغلقة §2):**
  - `SalesSystem\SalesSystem.Desktop\Helpers\AppLogging.cs` (جديد) — المسار المشتق من `AppContext.BaseDirectory` (حذف آخر `\bin\…` + `Logs` ⇒ `SalesSystem.Desktop\Logs\`) · بديل `BaseDirectory\Logs` · تجاوز `Logging:LogDirectory` (نسبي ⇒ `BaseDirectory` · JSON بتعليقات/فواصل زائدة) · `AI_Error_Log_YYYYMMDD.txt` (Error/Fatal + علامات جلسة فقط — احتفاظ 30) · `AI_Log_SelfError.txt` (يُفعَّل قبل إنشاء المجلد · بديل `%TEMP%\SalesSystem_Logs` · قفل + تدوير `.old` عند 1 MiB).
  - `SalesSystem\SalesSystem.Desktop\Helpers\SerilogLoggerProvider.cs` (جديد) — جسر `Microsoft.Extensions.Logging.ILogger` → Serilog بلا NuGet · `IsEnabled` للـ`Error`/`Critical` فقط.
  - `SalesSystem\SalesSystem.Desktop\Program.cs` (تعديل) — `HostBuilder.ConfigureLogging(AddProvider)` · `ConnectionStringProvider.Resolve(context.Configuration)` في الوضع الحقيقي فقط · `AppSettings` واحد · حرس `sessionStarted` · Mock: `Database=none` · لا أسرار.
  - `SalesSystem\SalesSystem.Desktop\Screens\All Invoices Screens\Purchases\frmAddUpdatePurchaseInvoice.cs` (تعديل) — **4 كتل `catch`** → `clsDialogs.Error(ex, msg)` — الرسائل بلا تغيير.
- **تدقيق الشاشات:** **460** كتلة `catch(Exception)` في الشاشات — 4 أُصلحت — بعدها **0** كتلة `clsDialogs.Error(string)` بلا `Log.*` / `clsDialogs.Error(ex, ...)` (grep).
- **تحسينات الشاشة:** تقريباً لا تغيير سلوك — الرسائل العربية كما هي؛ أخطاء Validate للمستخدم لا تُسجَّل (§8).
- **الاختبارات الآلية:** 186/186 · **البناء:** 0 Errors / 60 Warning(s) (incremental).

## 15. المراجعة (Review) — 2026-12-29 (نقل EMP-001)

- **جولة 1:** ملاحظات Minor — أُصلحت كلها.
- **جولة 2 (نهائية):** **0 Blocker · 0 Major · 0 Minor** في ملفات التسجيل الثلاثة.
- **ملاحظة `N4`:** 14 كتلة `catch` — **إيجابية كاذبة** (كلها تحمل `Log.Error` أصلاً — بلا تعديل).
- **Security Pass:** **0 Blocker · 0 Major · 0 Minor** — لا أسرار/نصوص اتصال في السجل · المسار آمن ضد traversal · فشل التسجيل لا يُسقط التطبيق.

## 16. اختبار المالك اليدوي (Manual Test) — ⏳ لم يُنفَّذ — بانتظار المالك

**قائمة الاختبار اليدوي (5 خطوات):**
1. **تشغيل التطبيق (بناء جديد):** افتح `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\Logs\` وتحقّق أن سجل اليوم `AI_Error_Log_YYYYMMDD.txt` يحتوي سطر بدء جلسة جديد
   `SESSION START | Mode=Real | Database=SalesSystemDB | Version=...`
   **ولا يوجد** `AI_Log_*.txt` مُنشأ.
2. **خطأ معروف:** افتح العملاء/الموردين (خطأ `ThirdPartyId` المعروف) ← **مدخل `Error` واحد** مع Stack Trace في المسار الثابت.
3. **رسالة تحقق:** أَحدث رسالة تحقق (حقل مطلوب فارغ / تكرار) ← الرسالة تظهر للمستخدم **ولا سطر سجل جديد**.
4. **عملية ناجحة:** تحميل قائمة / حفظ ← **لا سطر سجل جديد**.
5. **إغلاق التطبيق:** أُضيف `SESSION END` إلى السجل.

> **ملاحظة مسبقة:** أخطاء `ThirdPartyId`/`ThirdPartyKind` في الوضع الحقيقي سببها انحراف الهيكل (§13) ولا يُصلحها هذا التغيير — **الترحيل للمالك (`RULE-N216`)** قبل اختبار الوضع الحقيقي الكامل.
> **النتيجة:** ⏳ **لم يُنفَّذ — بانتظار المالك**.

## 17. نتيجة المالك (Owner Result)

- ⏳ **معلَّقة** — لم يُسجَّل نتيجة/اعتماد المالك بعد. لا `closed`/`done` بلا نتيجة اختبار المالك + اعتماد الرفع (`RULE-N262`). `commit`/`push` لم يُنفَّذ بعد — بانتظار موافقة المالك.
