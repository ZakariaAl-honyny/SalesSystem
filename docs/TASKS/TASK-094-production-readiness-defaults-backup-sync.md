# TASK-094 — Production Readiness: كلمة السر الافتراضية `111` · قاعدة البيانات `SalesSystemDB` · النسخ الاحتياطي على قرص غير `C` · إغلاق ثغرة كلمة السر في إدارة المستخدمين · إصلاح تزامن `DbContext` و`GreenThemeHelper`

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-094` |
| العنوان | Production Readiness — جاهزية الإنتاج: توحيد كلمة السر الافتراضية `111` · اسم قاعدة البيانات `SalesSystemDB` · النسخ الاحتياطي على قرص غير `C` (مجرد قابل للتغيير + استيراد `.bak` + زر فتح المجلد) · إغلاق ثغرة كلمة السر في إدارة المستخدمين · إصلاح تزامن `DbContext` و`GreenThemeHelper` |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` (`in-progress`) |
| الأولوية | عالية — جاهزية إنتاج (أمان كلمات السر + نسخ احتياطي + تزامن قاعدة البيانات) |
| الحساسية | **حساس** — كلمات السر/المصادقة · النسخ الاحتياطي والبيانات · اسم قاعدة البيانات · حالة `DbContext` المشتركة (`RULE-N218`) |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-005` (باك-إند: `Models`/`Business`/`DataAccess`/`DTO`) و`EMP-004` (واجهة: `Screens`/`Helpers`/`Mock`) **كلٌّ داخل طبقه** (`RULE-N230` · `RULE-N265`) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (إلزامي — حساس) + Security Pass |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-29 |
| آخر تحديث | 2026-12-29 |
| مسار المخرج | هذه البطاقة + الكود داخل القوائم المغلقة لكل شريحة (§2) + صف `TASK-094` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md` |
| مسار التشغيل (لبرامج الفحص فقط) | لا ينطبق (ليست برنامج الفحص `TASK-082` — `RULE-N261`) |

## 1. الهدف / المشكلة

**قرارات المالك المعتمدة (2026-12-29 — ملخص نقل EMP-001 في §8):** إغلاق خمس فجوات جاهزية إنتاج قبل الإطلاق:

1. **كلمة السر الافتراضية = `111`:** مصدر واحد `User.DefaultPassword` وتوحيد `DbSeeder` وMock والتلميحات — **المقيس الحالي:** `User.DefaultPassword = "1"` (`SalesSystem/SalesSystem.Models/User.cs:113`) · `MockSecurityData.DefaultPassword = "1"` (`MockSecurityData.cs:23`) · `DbSeeder.cs:182` يهشِّر `"12345678"` (مصدر ثانٍ منفصل) ⇒ يجب توحيد الجميع على `"111"` من المصدر الواحد.
2. **اسم قاعدة البيانات = `SalesSystemDB` في `appsettings.json`** — **المقيس الحالي:** `DefaultConnection` يحمل `Database=SalesSystem_V1_Test` (`appsettings.json:6`).
3. **النسخ الاحتياطي على قرص غير `C`:** مجلد قابل للتغيير (اختيار ذكي لقرص غير `C` + حفظ من الشاشة) + إظهار المسار + زر فتح المجلد + استيراد `.bak` من ملف/فلاشة + إصلاح توقيت اسم الملف `_fff` + السماح بأي `.bak` داخل مجلد الباك أب — **المقيس الحالي:** `BackupService.cs:30-31` المجلد الافتراضي `Backup:DefaultBackupPath` أو `BaseDirectory/Backups` (على قرص التطبيق غالباً `C`) · `BackupService.cs:50` اسم الملف `{db}_{yyyyMMdd_HHmmss_fff}.bak` (`_fff` = أجزاء الثانية) · `BackupService.cs:92-98` الاستعادة محصورة داخل المجلد الافتراضي وامتداد `.bak` فقط.
4. **شاشة إدارة المستخدمين (`frmCRUDUserMaster` + `UserService`):** كلمة السر للقراءة فقط تظهر `111` بلا نجوم · لا تُرسل في `Create`/`Update` · `UserService.UpdateAsync` لا تغيّر كلمة السر · التغيير فقط من `frmPasswordChange` أو زر إعادة التعيين إلى `111` مع إلزام التغيير (`MustChangePassword = true`) — **المقيس الحالي:** `UserService.cs:156-159` يغيّر كلمة السر إن مُرِّر `request.Password` · `frmCRUDUserMaster.cs:738-740` يجمع `txtPassword` ويرسله.
5. **التزامن:** Scope لكل عملية عبر `IServiceScopeFactory` في `Direct*Service` + Helper واحد + إصلاح `GreenThemeHelper.RecalculateGridHeaderHeight` + حالات واضحة في الداشبورد — **المقيس الحالي:** `Program.cs:166-168` يسجّل `SalesDbContext`/`IUnitOfWork` كـ`Scoped` بينما `Direct*Service` مسجَّل `Transient` فوق `IServiceProvider` واحد مُعاش لعمر التطبيق (`RULE-N106` نطاق واحد) ⇒ تزامن `DbContext` بين عمليات متوازية · `GreenThemeHelper.RecalculateGridHeaderHeight` في `Helpers/GreenThemeHelper.cs:568`.

**لماذا الآن:** الإطلاق الحقيقي يتطلب كلمة سر افتراضية موحّدة وآمنة، واسم قاعدة إنتاجي، ونسخاً احتياطية خارج قرص النظام مع استيراد مرن، ومنع تغيير كلمة السر من شاشة الإدارة، ومنع تعارض `DbContext` تحت التحميل المتوازي (`RULE-N218` — الخطر يعلو على الحجم).

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- **المدخلات/المراجع (قراءة فقط):**
  - `AGENTS.md` — `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N230` (حدود الطبقات) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N232`/`RULE-N233`/`RULE-N269` (الإغلاق · كومِت واحد مستقل · التنفيذ التلقائي) · `RULE-N165`…`RULE-N168` (Stage A/B عند الانطباق) · `RULE-N198`/`RULE-N216` (هيكل القاعدة والترحيلات للمالك وحده) · `RULE-N196` (الدليل لا الادعاء) · `RULE-N169`…`RULE-N172` (المكان الواحد) · `RULE-N254`/`RULE-N264` (عرض المعرّف).
  - `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`.
- **الملفات المسموحة (النطاق المعلن — تُثبَّت القائمة المغلقة بالاسم لكل شريحة تنفيذ قبل أول تعديل — `RULE-N228`):**
  - **المحور 1 (كلمة السر `111`):** `SalesSystem/SalesSystem.Models/User.cs` · `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSecurityData.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockAuthDesktopService.cs` · ما يعرض التلميحات/نصوص `111` في شاشات الدخول/المستخدمين (`Screens/Users/**` · `Screens/Login/**` حسب المقاس).
  - **المحور 2 (اسم القاعدة):** `SalesSystem/SalesSystem.Desktop/appsettings.json` (سطر `DefaultConnection` فقط).
  - **المحور 3 (النسخ الاحتياطي):** `SalesSystem/SalesSystem.DataAccess/Services/BackupService.cs` · `SalesSystem/SalesSystem.Business/Interfaces/Services/IBackupService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Interfaces/IBackupDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectBackupService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockBackupDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockBackupData.cs` · `SalesSystem/SalesSystem.Desktop/Helpers/BackupFileNameHelper.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Settings/Forms/frmBackup.cs` + `.Designer.cs` + `.resx` · `Program.cs` (تسجيل ما يلزم) · `appsettings.json` (مفتاح مجلد النسخ إن لزم).
  - **المحور 4 (إدارة المستخدمين):** `SalesSystem/SalesSystem.Business/Services/UserService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Interfaces/IUserDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectUserService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockUserDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Users/Forms/frmCRUDUserMaster.cs` + `.Designer.cs` + `.resx` · ملفات DTO/الطلبات الخاصة بالمستخدم داخل `SalesSystem/SalesSystem.DTO/**` (تُسمّى بالاسم في شريحة التنفيذ).
  - **المحور 5 (التزامن):** `SalesSystem/SalesSystem.Desktop/Services/Direct/*.cs` (الـ32 خدمة — Scope لكل عملية) · Helper واحد جديد في `SalesSystem/SalesSystem.Desktop/Helpers/` (اسمه يُعتمد في شريحة التنفيذ — `RULE-N169`) · `SalesSystem/SalesSystem.Desktop/Helpers/GreenThemeHelper.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Dashboard/Controls/ctrlDashboard.cs` (+ `.Designer.cs` إن لزم) · `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectDashboardService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockDashboardDesktopService.cs` · `Program.cs`.
- **ملفات الكتابة لهذه البطاقة الدورية (EMP-008):** `docs/TASKS/**` و`docs/reports/**` فقط.

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل

- **المحور 1 — كلمة السر الافتراضية `111`:**
  - `User.DefaultPassword` = `"111"` (المصدر الوحيد) · توحيد `DbSeeder` و`MockSecurityData`/`MockAuthDesktopService` على الثابت نفسه (صفر نص `"1"`/`"12345678"` مكرّر) · توحيد التلميحات النصية المعروضة (`111`).
- **المحور 2 — اسم قاعدة البيانات:**
  - `DefaultConnection` في `appsettings.json` ← `Database=SalesSystemDB` (بقية النص كما هي).
- **المحور 3 — النسخ الاحتياطي على قرص غير `C`:**
  - مجلد النسخ الاحتياطي قابل للتغيير مع **اختيار ذكي لقرص غير `C`** (افتراضي عند عدم وجود إعداد محفوظ) + **حفظ المجلد من شاشة النسخ الاحتياطي** (يُستمر في `SystemSettings` عبر الخدمة القائمة — بلا هيكل جديد).
  - **إظهار المسار** الحالي في الشاشة + **زر فتح المجلد** في المستكشف.
  - **استيراد `.bak` من ملف/فلاشة** (`OpenFileDialog`) ثم استعادة الملف المستورد.
  - **إصلاح توقيت اسم الملف:** إزالة `_fff` من اسم النسخة (الاصطلاح `{DatabaseName}_{yyyyMMdd_HHmmss}.bak` مطابقاً لـ`BackupFileNameHelper`) — مع بقاء قراءة الأسماء القديمة.
  - **السماح بأي `.bak` داخل مجلد الباك أب** عند الاستعادة/العرض (لا حصر باسم القاعدة فقط).
- **المحور 4 — إغلاق ثغرة كلمة السر في إدارة المستخدمين:**
  - `frmCRUDUserMaster`: حقل كلمة السر **للقراءة فقط** يظهر `111` بدون نجوم · **لا تُرسل كلمة السر في `Create`/`Update`**.
  - `UserService.UpdateAsync`: **لا يغيّر كلمة السر** إطلاقاً.
  - التغيير فقط من `frmPasswordChange` أو زر **إعادة التعيين إلى `111`** مع `MustChangePassword = true` (`ResetPasswordAsync`).
- **المحور 5 — إصلاح التزامن:**
  - **Scope لكل عملية** عبر `IServiceScopeFactory` في `Direct*Service` + **Helper واحد** في `SalesSystem.Desktop/Helpers/` يُستهلك من الجميع (`RULE-N169`…`N172`).
  - إصلاح `GreenThemeHelper.RecalculateGridHeaderHeight` (السلوك المتزامن/إعادة الدخول على الشبكات — يُقاس العيب ويُصلح في البيت الواحد).
  - **حالات واضحة في الداشبورد** (حالة تحميل/خطأ/فراغ مفهومة للعرض) عبر `ctrlDashboard` وخدمته.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. لا تغيير هيكل قاعدة بيانات ولا ترحيل (`RULE-N198` · `RULE-N216` — الترحيل للمالك وحده).

## 4. مخرج العمل المطلوب (المسار)

- هذه البطاقة `docs/TASKS/TASK-094-production-readiness-defaults-backup-sync.md` (تُحدَّث مع كل شريحة).
- صف `TASK-094` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md`.
- الكود داخل القوائم المغلقة (§2) + بناء `dotnet build` بـ**0 Errors** عند تغيّر كود + مراجعة `code-reviewer` (حساس) + قائمة اختبار يدوي عربية (المالك ينفّذها).

## 5. خارج النطاق صراحةً (ممنوع)

- `SalesSystem.DataAccess/Migrations/**` و`dotnet ef` وأي `ALTER`/`CREATE`/`DROP` — **للمالك وحده** (`RULE-N216` · `RULE-N198`).
- تشغيل التطبيق أو قاعدة الإنتاج أو الاختبارات اليدوية بواسطة أي وكيل (`RULE-N117`).
- تعديل المكبدات خارج ما نصّ عليه المحور 3/4/5 (`RULE-N231`).
- تعديل `AGENTS.md` أو `.opencode/**` أو `opencode.json` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- **`git add/commit/push` في هذه البطاقة الافتتاحية** — الإغلاق والرفع وفق `RULE-N232`/`RULE-N233`/`RULE-N269` بعد الاعتماد.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [ ] `User.DefaultPassword` = `"111"` · `DbSeeder` و`Mock` يستخدمان الثابت نفسه · صفر نص `"12345678"`/`"1"` مكرّر لكلمة السر الافتراضية (`grep` = 0) · تلميحات الشاشات تعرض `111`.
- [ ] `appsettings.json` يحمل `Database=SalesSystemDB` في `DefaultConnection`.
- [ ] مجلد النسخ الاحتياطي قابل للتغيير ويُحفظ · الاختيار الافتراضي على قرص غير `C` · المسار معروض في الشاشة · زر فتح المجلد يعمل · استيراد `.bak` من ملف/فلاشة يعمل · اسم الملف بلا `_fff` · الاستعادة تقبل أي `.bak` داخل مجلد الباك أب.
- [ ] `frmCRUDUserMaster` يعرض كلمة السر للقراءة فقط `111` بلا نجوم · لا تُرسل في `Create`/`Update` · `UserService.UpdateAsync` لا يغيّر كلمة السر · التغيير فقط عبر `frmPasswordChange` أو إعادة التعيين إلى `111` مع إلزام التغيير.
- [ ] كل `Direct*Service` يعمل داخل Scope لكل عملية عبر `IServiceScopeFactory` + Helper واحد · `GreenThemeHelper.RecalculateGridHeaderHeight` مُصلَح · الداشبورد يعرض حالات واضحة.
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة لكل شريحة (§2)، وسجل التسليم يذكر الأدلة (أمر/مخرج).
- [ ] بناء **0 Errors** إن تغيّر كود · مراجعة `code-reviewer` حساسة (`0 Blocker · 0 Major`) · قائمة اختبار يدوي عربية مرفقة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا `commit/push` بلا موافقة المالك (`RULE-N232`/`RULE-N233`/`RULE-N269`).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` + Security Pass (حساس) |
| هل المهمة حساسة؟ | **نعم** — كلمات السر/المصادقة · النسخ الاحتياطي/البيانات · اسم قاعدة البيانات · تزامن `DbContext` (`RULE-N218`) |
| هل يلزم مراجعة بشرية من المالك؟ | **نعم** — اختبار يدوي وقبول |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | **نعم** — اعتماد نتيجة الاختبار والرفع |
| هل يُسمح بأمر shell؟ | `dotnet build` للوكيل المنفِّذ المخوَّل فقط (`RULE-N265`/`RULE-N270` — بناء مركزي متسلسل واحد) |
| هل يُسمح بـcommit/push؟ | بعد الاعتماد فقط — `commit` واحد مستقل لكل محور (`RULE-N233`) · `RULE-N269` للعمل غير الحسّاس · حسّاس ⇒ سؤال المالك |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-29
> **نص قرار المالك (نقل EMP-001 — الملخص المعتمد؛ لا اقتباس حرفي متوفر في جلسة EMP-008):** «كلمة السر الافتراضية `111` · قاعدة البيانات `SalesSystemDB` · الباك أب على قرص غير C مع واجهة فتح/استيراد وتغيير المجلد · حل التزامن = Scope لكل عملية + إصلاح `GreenThemeHelper`».
> **نطاق القرار:** المحاور الخمسة المذكورة في §3 — كلمة السر `111` · قاعدة `SalesSystemDB` · الباك أب على قرص غير `C` مع فتح/استيراد/تغيير المجلد · إغلاق ثغرة كلمة السر في إدارة المستخدمين · Scope لكل عملية عبر `IServiceScopeFactory` + Helper واحد + إصلاح `GreenThemeHelper` + حالات واضحة في الداشبورد.
> **سجّله:** EMP-008 (من رسالة تكليف EMP-001) — يُستكمل الاقتباس الحرفي عند توفره.

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-29 | — | `OPEN` → `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بقرار المالك 2026-12-29 (§8) — حالتها `IN_PROGRESS` (`in-progress`) قبل بدء التنفيذ · صف `TASK-094` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md` |
| 2026-12-29 | `in-progress` | `awaiting-owner` | EMP-008 | اكتمل التنفيذ والتحقق والمراجعة التفاضلية — **57 ملف كود + سجلات docs** · البناء المركزي **0 Error(s) / 71 Warning(s)** · الاختبارات الآلية **186/186** · `code-reviewer`: **0 Blocker · 0 Major** (حكم تفاضلي نهائي) · Security Pass: **0 Blocker · 0 Major · 5 Minor** · ⏳ **بانتظار اختبار المالك اليدوي واعتماد الرفع** (لم يُنفَّذ commit/push — مهمة حساسة) · التفاصيل في §13 · صف `TASK-094` في `INDEX.md` → `awaiting-owner` |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-29 | مراجعة مستقلة أولى + Security Pass | EMP-006 — `code-reviewer` | **0 Blocker · 2 Major · 9 Minor** | أُصلح الـ2 Major (تلميح دخول `111` + أعمدة `dgvBackups` المعلنة) + عدد من الـMinors (تحصين `BackupService` · ترشيح `.bak` · تعليقات Mock · حارس `CreateAsync`) — §13 |
| 2026-12-29 | مراجعة تفاضلية نهائية | EMP-006 — `code-reviewer` | **مقبول — 0 Blocker · 0 Major** | بعد الإصلاحات وإعادة البناء/الاختبارات — §13 |
| 2026-12-29 | Security Pass | مراجع الأمان | **0 Blocker · 0 Major · 5 Minor** | §13 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | **جولة تنفيذ 2026-12-29 (§13):** المحاور الخمسة منفَّذة — كلمة السر `111` عبر مصدر واحد `SalesSystem.Common.DefaultCredentials.DefaultPassword` (مربوطة في `User.DefaultPassword`/Mock/Seeder/شاشة الدخول/إدارة المستخدمين) · قاعدة البيانات `SalesSystemDB` · الباك أب على قرص غير قرص النظام (إظهار المسار + فتح المجلد + تغيير المجلد + استيراد `.bak` من ملف/فلاشة + قراءة تواريخ `_yyyyMMdd_HHmmss` و`_fff` القديمة + السماح بأي `.bak` داخل المجلد) · إغلاق ثغرة كلمة السر في إدارة المستخدمين · التزامن عبر `ServiceScopeFactory` + `ScopedServiceRunner` في **32/32 `Direct*Service`** + إصلاح `GreenThemeHelper.RecalculateGridHeaderHeight` + حالات لوحة المعلومات · **المراجعة:** 0B/0M نهائي · ⏳ **بانتظار اختبار المالك اليدوي** |
| الملفات المتغيرة | **57 ملف كود (مقيس من `git status` — نقل EMP-001):** 12 ملفاً لشريحة كلمة السر/المستخدمين (منها `SalesSystem/SalesSystem.Common/DefaultCredentials.cs` جديد و`SalesSystem/SalesSystem.Tests/Models/UserAuthRulesTests.cs`) · 10 ملفات لشريحة الباك أب/القاعدة (منها `appsettings.json` و`BackupService` و`frmBackup`) · 2 ملف UI (`GreenThemeHelper.cs` · `ctrlDashboard`) · 33 ملفاً للتزامن (`SalesSystem/SalesSystem.Desktop/Helpers/ScopedServiceRunner.cs` جديد + 32 `Direct*Service`) · + سجلات docs (`docs/TASKS/**`) |
| ما تم التحقق منه (بالأمر/المخرج) | **مُبلَّغ من EMP-001 (لا أمر في جلسة EMP-008):** بناء مركزي `dotnet build .\\SalesSystem.slnx -p:ArtifactsPath=...` = **0 Error(s) / 71 Warning(s)** (incremental بعد إصلاحات المراجعة · لا تحذير جديد من الملفات المعدَّلة) · `dotnet test SalesSystem/SalesSystem.Tests/SalesSystem.Tests.csproj --no-build ...` = **186 Passed · 0 Failed · 0 Skipped** · `code-reviewer`: 0B/0M نهائي · Security Pass: 0B/0M/5m. **مقيس بالقراءة في جلسة EMP-008:** `DefaultCredentials.cs:13` `DefaultPassword = "111"` · `appsettings.json:6` `Database=SalesSystemDB` · `ScopedServiceRunner.cs` موجود و`ScopedServiceRunner.RunAsync` مستهلك في `Direct*Service` · `Services/Direct/` = **32 ملفاً** · `UserAuthRulesTests.cs` موجود. (المقيسات قبل الفتح: `User.cs:113` `"1"` · `MockSecurityData.cs:23` `"1"` · `DbSeeder.cs:182` `"12345678"` · `UserService.cs:156-159` · `frmCRUDUserMaster.cs:738-740` · `appsettings.json:6` `SalesSystem_V1_Test` · `BackupService.cs:30-31/50/92-98` · `GreenThemeHelper.cs:568` · `Program.cs:166-168`) |
| ما لم يُتحقق منه | **اختبار المالك اليدوي — «لم يُنفَّذ — بانتظار المالك»** (القائمة في §13) · **`commit`/`push` لم يُنفَّذ بعد — بانتظار موافقة المالك (مهمة حساسة)** · اختبار فعلي على قرص غير `C` · اختبار فعلي لاستعادة من فلاشة |
| المخاطر / العوائق المفتوحة | **ملاحظات مؤجَّلة (تُسجَّل ولا تُصلَح الآن — §13):** تخطي `AuthService` التحقق من كلمة المرور الحالية عند `MustChangePassword=true` (سلوك سابق خارج الموجة) · `admin` في Mock بلا إلزام تغيير بينما `warehouse1` يغطيه · سقف إعادة جدولة رأس الشبكة · `DirectSettingsService.RefreshCache` no-op قديم · عدم وجود اختبارات وحدة لـ`BackupService`/`ScopedServiceRunner` (مشروع الاختبار لا يشير إلى Desktop) · بقية Minor-ات تقرير المراجعة |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة `code-reviewer` المستقلة + Security Pass (2026-12-29 — التفاصيل في §13) |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة |

## 12. ملاحظات وروابط

- `AGENTS.md` §2.43 (`RULE-N218` الخطر يعلو على الحجم) · §2.45 (`RULE-N228`…`RULE-N233`) · §2.48 (`RULE-N243`…`RULE-N246`) · §2.56 (`RULE-N265`…`RULE-N270`).
- `docs/TASKS/TASK-093-real-mode-verification-cycle.md` (الدورة السابقة — مغلقة 2026-12-28).
- ملفات المحاور: `SalesSystem/SalesSystem.Models/User.cs` · `SalesSystem/SalesSystem.Business/Services/UserService.cs` · `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` · `SalesSystem/SalesSystem.DataAccess/Services/BackupService.cs` · `SalesSystem/SalesSystem.Desktop/Helpers/BackupFileNameHelper.cs` · `SalesSystem/SalesSystem.Desktop/Helpers/GreenThemeHelper.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Settings/Forms/frmBackup.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Users/Forms/frmCRUDUserMaster.cs` · `SalesSystem/SalesSystem.Desktop/Program.cs` · `SalesSystem/SalesSystem.Desktop/appsettings.json`.
- الحجم المقترح: **L** (متعدد الطبقات ومحاور خمسة) · الحساسية: **حساس**.

## 13. جولة التنفيذ (2026-12-29) — Production Readiness

### 13.1 القرارات النهائية للمالك (2026-12-29)
- **كلمة السر الافتراضية = `111`** — نُفِّذت في `SalesSystem.Common.DefaultCredentials.DefaultPassword` وربطها `User.DefaultPassword`/Mock/Seeder/شاشة الدخول/إدارة المستخدمين.
- **اسم قاعدة البيانات = `SalesSystemDB`.**
- **مجلد الباك أب = قرص غير قرص النظام** مع إظهار المسار + فتح المجلد + تغيير المجلد + استيراد `.bak` من ملف/فلاشة + قراءة تواريخ `_yyyyMMdd_HHmmss` و`\_fff` القديمة + السماح بأي `.bak` داخل المجلد.
- **حل التزامن = Scope لكل عملية** عبر `ServiceScopeFactory` + `ScopedServiceRunner` في **32/32 `Direct*Service`** + إصلاح `GreenThemeHelper.RecalculateGridHeaderHeight` + حالات لوحة المعلومات.

### 13.2 الملفات المنفَّذة (مقيس من `git status` — نقل EMP-001)
- **12 ملفاً** لشريحة كلمة السر/المستخدمين (منها `SalesSystem/SalesSystem.Common/DefaultCredentials.cs` جديد و`SalesSystem/SalesSystem.Tests/Models/UserAuthRulesTests.cs`).
- **10 ملفات** لشريحة الباك أب/القاعدة (منها `appsettings.json` و`BackupService` و`frmBackup`).
- **2 ملف UI** (`GreenThemeHelper` · `ctrlDashboard`).
- **33 ملفاً** للتزامن (`SalesSystem/SalesSystem.Desktop/Helpers/ScopedServiceRunner.cs` جديد + 32 `Direct*Service`).
- **الإجمالي: 57 ملف كود + سجلات docs.**

### 13.3 البناء المركزي
`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=...` ناجح **0 Error(s) / 71 Warning(s)** في الوضع incremental بعد إصلاحات المراجعة (لا تحذير جديد من الملفات المعدَّلة).

### 13.4 الاختبارات الآلية
`dotnet test SalesSystem/SalesSystem.Tests/SalesSystem.Tests.csproj --no-build ...` = **186 Passed · 0 Failed · 0 Skipped** بعد الإصلاحات.

### 13.5 المراجعة المستقلة (`code-reviewer` + Security Pass)
- **الحكم الأولي:** 0 Blocker · 2 Major · 9 Minor.
- **أُصلح:** الـ2 Major (تلميح دخول `111` + أعمدة `dgvBackups` المعلنة) + عدد من الـMinors (تحصين `BackupService` · ترشيح `.bak` · تعليقات Mock · حارس `CreateAsync`).
- **الحكم التفاضلي النهائي:** **مقبول — 0 Blocker · 0 Major**.
- **Security Pass:** 0 Blocker · 0 Major · 5 Minor.

### 13.6 الملاحظات المؤجَّلة (تُسجَّل ولا تُصلَح الآن)
- تخطي `AuthService` التحقق من كلمة المرور الحالية عند `MustChangePassword=true` (سلوك سابق خارج الموجة).
- `admin` في Mock بلا إلزام تغيير بينما `warehouse1` يغطيه.
- سقف إعادة جدولة رأس الشبكة.
- `DirectSettingsService.RefreshCache` no-op قديم.
- عدم وجود اختبارات وحدة لـ`BackupService`/`ScopedServiceRunner` (مشروع الاختبار لا يشير إلى Desktop).
- بقية ملاحظات Minor المذكورة في تقرير المراجعة.

### 13.7 قائمة اختبار المالك اليدوي (عربية — 3–7 خطوات لكل محور)
1. **الدخول:** الدخول بكلمة `111` → يجب طلب تغيير كلمة السر فوراً (`frmPasswordChange`) ثم الدخول للشاشة الرئيسية.
2. **إدارة المستخدمين:** كلمة السر تظهر `111` للقراءة فقط بلا نجوم · لا يمكن تعديلها من الشاشة · زر «إعادة تعيين كلمة المرور» يعيدها `111` ويُلزم التغيير عند الدخول التالي.
3. **النسخ الاحتياطي:** يظهر مسار مجلد على قرص غير `C` (أو تحذير إن لم يوجد قرص بديل) · «فتح المجلد» يفتح Explorer · «تغيير المجلد» يقبل قرصاً غير `C` ويرفض `C` برسالة · «إنشاء نسخة» ينتج `SalesSystemDB_yyyyMMdd_HHmmss.bak` ويظهر بتاريخه · «استيراد نسخة» من فلاشة ينسخها ويحددها · «استعادة» تعمل لأي `.bak` داخل المجلد.
4. **لوحة المعلومات:** تعرض حالة «جارٍ التحميل» ثم أرقاماً حقيقية أو رسالة «لا توجد بيانات بعد» إذا القاعدة فارغة أو «تعذر التحميل — اضغط تحديث» عند الفشل · وفتح عدة شاشات/حفظ فاتورة أثناء تحديث اللوحة لا يُظهر «فشل في تحميل بيانات الشاشة».
5. **شاشة `frmBackup` والشبكات:** لا يظهر عمودا `CreatedAtKey`/`DateText` · وتظهر أعمدة «اسم الملف» و«تاريخ النسخة» فقط.
6. **قاعدة البيانات:** الاسم `SalesSystemDB` (تظهر في SQL Server) · وأول تشغيل ينشئها ويزرع `admin` بكلمة `111`.

### 13.8 الحالة
- **اختبار المالك اليدوي:** «لم يُنفَّذ — بانتظار المالك».
- **الـcommit/الرفع:** لم يُنفَّذ بعد — بانتظار موافقة المالك (مهمة حسّاسة).
- **الحالة:** `awaiting-owner` (بانتظار اختبار المالك واعتماد الرفع).
