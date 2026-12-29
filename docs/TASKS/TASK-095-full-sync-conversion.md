# TASK-095 — Full Sync Conversion: إزالة async/await/Task من المشروع بالكامل (Synchronous على خيط الواجهة)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-095` |
| العنوان | Full Sync Conversion — إزالة async/await/Task من المشروع بالكامل (Synchronous على خيط الواجهة) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` (`in-progress`) |
| الأولوية | عالية |
| الحساسية | **حساس جداً** — يمس المال والمخزون والمعاملات وكل الشاشات (`RULE-N218` — الخطر يعلو على الحجم) |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-005` (باك-إند: `Common`/`Models`/`DTO`/`DataAccess`/`Business`) و`EMP-004` (واجهة: `Screens`/`Controls`/`Helpers`/`Services`/`Program.cs`) و`EMP-006` مخوّل للاختبارات الآلية — **كلٌّ داخل طبقه وفي قائمة مغلقة لكل موجة** (`RULE-N230` · `RULE-N265`) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (**إلزامي — S3 + حساس جداً**) + Security Pass |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-29 |
| آخر تحديث | 2026-12-29 |
| مسار المخرج | هذه البطاقة + الكود داخل القوائم المغلقة لكل موجة (§2/§13) + صف `TASK-095` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md` |
| مسار التشغيل (لبرامج الفحص فقط) | لا ينطبق (ليست برنامج الفحص `TASK-082` — `RULE-N261`) |

## 1. الهدف / المشكلة

تحويل **كل الكود** في المشروع من `async/await/Task` إلى **Synchronous بسيط على خيط الواجهة الواحد** — المشروع محلّ صغير ومستخدم واحد وبيانات قليلة، فالتعقيد غير المتزامن (`async/await` · `Task` · `CancellationToken` · `IServiceScopeFactory`/`ScopedServiceRunner` · `Task.Run` · `Program.cs` `GetAwaiter().GetResult()`) لا يضيف قيمة تشغيلية، ويُبقي على أخطاء التزامن/Zombie-code.

**المطلوب الحرفي (نقل EMP-001):**
- الحفاظ **الحرفي** على كل قواعد العمل والمعاملات المالية/المخزنية والرسائل العربية و`Result Pattern`.
- **عدم تغيير** أي قاعدة عمل · صيغة · `Constraint` · `Schema` · `Migration` · رسالة · `ErrorCode` · عمود · لون · تخطيط.
- **عدم مسّ `Migrations/**`** (`RULE-N216` — الترحيلات ملك المالك وحده).

**لماذا الآن:** بعد `TASK-094` (إغلاق جاهزية الإنتاج على المحاكاة/الوضع الحقيقي) وقرارات المالك 2026-12-29 (§8)، صار التوحيد الكامل على النمط المتزامن هو الخطوة التالية قبل الإطلاق — بقرار مالك صريح لا تخميناً.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- **المدخلات/المراجع (قراءة فقط):**
  - `AGENTS.md` — `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N230` (حدود الطبقات) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً — **هذه المهمة نصّت على تحويلها صراحةً**) · `RULE-N169`…`RULE-N172` (المكان الواحد) · `RULE-N167` (تكافؤ الـMock) · `RULE-N213` (تراجع المعاملة عند `Result` فاشل) · `RULE-N198`/`RULE-N216` (هيكل القاعدة والترحيلات) · `RULE-N270` (بناء مركزي متسلسل واحد) · `RULE-N265` (وكيل واحد للقائمة المغلقة) · `RULE-N232`/`RULE-N233`/`RULE-N244`/`RULE-N269` (الإغلاق والرفع) · `RULE-N117`/`RULE-N115` (منع تشغيل WinForms وقاعدة الإنتاج · الاختبارات للمخوّلين).
  - `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · `docs/TASKS/TASK-094-production-readiness-defaults-backup-sync.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` · `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md`.
- **الملفات المسموحة (النطاق المعلن — تُثبَّت القائمة المغلقة بالاسم لكل موجة/وكيل قبل أول تعديل — `RULE-N228`):**
  - **كل كود المشروع (`SalesSystem/**/*.cs`) بلا `Migrations/**`:** `SalesSystem.Common/**` · `SalesSystem.Models/**` · `SalesSystem.DTO/**` · `SalesSystem.DataAccess/**` (عدا `Migrations/**`) · `SalesSystem.Business/**` · `SalesSystem.Desktop/**` (Program.cs · Helpers · Screens · Controls · Services/Direct · Services/Mock · Services/Interfaces · Printing) · `SalesSystem.Tests/**` — **لكل وكيل ملفاته المغلقة فقط في موجهته** (`RULE-N158`).
  - **حذف ملف واحد بأمر المالك في هذه المهمة:** `SalesSystem/SalesSystem.Desktop/Helpers/ScopedServiceRunner.cs`.
  - **ملفات الكتابة لهذه البطاقة الدورية (EMP-008):** `docs/TASKS/**` و`docs/reports/**` فقط.
- **ملفات المالك الأربعة (ممنوعة تماماً — لا تُلمس ولا تُضمّ لأي قومِت):** `.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/CashDocumentEditorBase.resx` (untracked).

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل — العقد الموحّد للتحويل (النص المرجعي)

- **إزالة `async/await/Task` نهائياً من كود الإنتاج والاختبارات:**
  - إزالة `async` · `await` · `Task<T>` · `Task` · `CancellationToken` · `ConfigureAwait` · `ValueTask` · `GetAwaiter().GetResult()` من كود الإنتاج والاختبارات.
  - إعادة تسمية كل عضو `XxxAsync` → `Xxx` (حذف لاحقة `Async`) في كل العقود والتنفيذ والمستدعين.
  - `Task<Result<T>>` → `Result<T>` · `Task<Result>` → `Result` · `Task` → `void` أو نتيجة متزامنة.
  - إزالة `CancellationToken` من كل عقود التطبيق واستدعاءاتها.
- **`IUnitOfWork` متزامن:** `int SaveChanges(); IDbContextTransaction BeginTransaction(); T Execute<T>(Func<T> operation); void ExecuteTransaction(Action operation); TResult ExecuteTransaction<TResult>(Func<TResult> operation);` + `IDbContextTransaction : IDisposable { void Commit(); void Rollback(); }` — **مع الحفاظ على `RULE-N213`** (Rollback + `ChangeTracker.Clear()` عند `Result` فاشل).
- **المستودعات:** EF متزامن (`ToList`/`FirstOrDefault`/`Any`/`Count`/`Sum`/`SingleOrDefault`/`Find`/`SaveChanges` …) و`IGenericRepository<T>`: `GetById` · `GetAll` · `Add` · `Update` · `SoftDelete` · `HardDelete` · `DeleteRange` · `Query` · `FirstOrDefault` · `FirstOrDefaultIgnoreFilters` · `ToList` (2 overload) · `GetPaged` · `ToListIgnoreFilters` · `Count` · `CountIgnoreFilters` · `Any` · `AnyIgnoreFilters` — **بلا `ct`**.
- **Business/Services:** EF متزامن · BCrypt متزامن · SQL متزامن · ملفات متزامنة.
- **DataAccess:** `Repositories` · `UnitOfWork` · `DbSeeder` · `DatabaseInitializer` · `BackupService` (SQL `Open`/`ExecuteNonQuery` متزامن بنفس الـTimeouts) · `Printing` (إزالة `Task.Run` — 7 مواضع — وتحويلها لتنفيذ متزامن).
- **Desktop/Services/Direct (32 خدمة):** إزالة `IServiceScopeFactory`/`ScopedServiceRunner` وحذف `Helpers/ScopedServiceRunner.cs` والعودة لحقن خدمات BLL مباشرة في المُنشئ (لأن كل شيء متزامن على خيط الواجهة).
- **Desktop/Services/Mock:** `Result<T>` مباشر مع **نفس الرفض والتكافؤ** (`RULE-N167`).
- **Desktop/Screens وControls وHelpers:** كل `async void` → `void` · كل `async Task` → نتيجة/`void` متزامنة · حذف كل `_ = …` وfire-and-forget و`Task.Yield` · **الحفاظ على `try/catch`** (`RULE-N25`) و`WaitCursor` و`finally` و`Result` والرسائل العربية · **ممنوع `Application.DoEvents`**. شاشتا `frmOpeningStock` و`frmProductSelection` (Products) تحوّلان من `IServiceScopeFactory` إلى حقن `IServiceProvider` قياسي (`RULE-N03`).
- **Program.cs:** `InitializeAsync().GetAwaiter().GetResult()` → `Initialize()` · theme/format startup → متزامنة · **إبقاء DI كما هو**.
- **SalesSystem.Tests:** تحويل كل الاختبارات والبدائل الوهمية (Fake `IUnitOfWork`/Repositories) إلى متزامنة بنفس التغطية.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. لا تغيير هيكل قاعدة بيانات ولا ترحيل (`RULE-N198` · `RULE-N216`).

## 4. مخرج العمل المطلوب (المسار)

- هذه البطاقة `docs/TASKS/TASK-095-full-sync-conversion.md` (تُحدَّث مع كل موجة).
- صف `TASK-095` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md`.
- الكود داخل القوائم المغلقة لكل موجة (§13) + **بناء مركزي متسلسل واحد بعد كل موجة** (`RULE-N270`) بـ**0 Errors** + اختبارات آليّة ناجحة (العدد ≥ 186) + مراجعة `code-reviewer` (إلزامية — S3/حساس جداً) + Security Pass + قائمة اختبار يدوي عربية للمالك (المرجع: §16.8).

## 5. خارج النطاق صراحةً (ممنوع)

- `SalesSystem/SalesSystem.DataAccess/Migrations/**` و`dotnet ef` وأي `ALTER`/`CREATE`/`DROP` — **للمالك وحده** (`RULE-N216` · `RULE-N198`).
- **ملفات المالك الأربعة** (§2) — لا تُلمس ولا تُضمّ لأي `commit`.
- تغيير أي قاعدة عمل · صيغة · رسالة · `ErrorCode` · اسم عمود · `DataGridView` · لون · تخطيط.
- إضافة أي حزمة NuGet.
- **حذف نهائي لأي ملف** عدا `SalesSystem/SalesSystem.Desktop/Helpers/ScopedServiceRunner.cs` (بأمر المالك في هذه المهمة).
- **`commit`/`push` قبل موافقة المالك** — المهمة **حسّاسة جداً** (`RULE-N244` — لا `RULE-N269` هنا).
- تشغيل التطبيق أو قاعدة الإنتاج أو الاختبارات اليدوية بواسطة أي وكيل (`RULE-N117`).
- تعديل `AGENTS.md` أو `.opencode/**` أو `opencode.json` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- **بناء متوازٍ أو أكثر من بناء في آنٍ واحد** (`RULE-N270`) — والوكلاء المنفّذون لا يبنون؛ البناء مركزي متسلسل واحد.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [x] `grep` على `SalesSystem/**/*.cs` (بلا `bin`/`obj`) = **0** لكل: `\basync\b` · `\bawait\b` · `\bTask<` · `\bTask\.Run\b` · `\bTask\.FromResult\b` · `\bTask\.FromException\b` · `\bCancellationToken\b` · `ConfigureAwait` · `GetAwaiter().GetResult()` · `\bValueTask\b` · `\bThreadPool\b` · `\bBackgroundWorker\b` · `\bThread\b` · `System.Threading.Timer` · `Parallel.For` · `Application.DoEvents` · `IServiceScopeFactory` · `ScopedServiceRunner` — **مقيس (نقل EMP-001) وجميعها = 0** (§16.5).
- [x] **الاستثناء الوحيد المسموح:** `System.Windows.Forms.Timer` (يعمل على خيط الواجهة فقط) — يُوثَّق.
- [x] **بناء مركزي:** 0 Errors (ولا تحذير جديد من الملفات المعدَّلة) — بعد كل موجة (`RULE-N270`) — **0 Error(s) / 71 Warning(s)** بعد الموجات و**0 Error(s) / 68 Warning(s)** (incremental) بعد إصلاح الـMajorين (§16.4).
- [x] **اختبارات:** كلها ناجحة (العدد ≥ 186) — `dotnet test --no-build` بوكلاء مخوّلين فقط (`RULE-N115`) — **186 Passed · 0 Failed · 0 Skipped** (§16.5).
- [x] **`code-reviewer`:** 0 Blocker · 0 Major + **Security Pass: 0 Blocker · 0 Major** (أو Minor موثّق) — أولية **0B · 2M · 5m** ← أُصلح الـMajorان ← تفاضلية **مقبول — 0B · 0M · 5m** · Security Pass **0B · 0M · 1m** (§10 · §16.6).
- [x] **قائمة اختبار يدوي عربية للمالك:** الدخول/كلمة السر · إضافة وحفظ وترحيل فاتورة بيع وشراء · مرتجع · مخزون/تسوية/تحويل · تقارير · نسخ احتياطي واستعادة · داشبورد · عدم ظهور «فشل في تحميل بيانات الشاشة» أو أخطاء concurrency · ملاحظة تجمّد مؤقت للعمليات الطويلة مقبول — **مُدرجة في §16.8 — بانتظار تنفيذ المالك**.
- [x] تحديث السجل والملفات/الوكلاء/Waves/الأرقام/الفجوات — **الحالة `awaiting-owner`** (§16).
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة لكل موجة، وسجل التسليم يذكر الأدلة (أمر/مخرج) — **`git diff --stat` = 299 ملفاً** يشمل ملفات المالك الأربعة/غير ذات الصلة + `ACTIVE.md`/`INDEX.md`؛ **الصافي من كود/اختبارات `TASK-095` ≈ 292 ملفاً** (§16.3) — مراجعة EMP-001/المالك للعزل قبل الـcommit.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق خارج المخوّلين، ولا ترحيلات، ولا `commit/push` بلا موافقة المالك — **الاختبارات الآلية نُفِّذت بوكلاء مخوّلين فقط · لا ترحيلات · `commit`/`push` لم يُنفَّذ** (§16.9).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | **نعم — إلزامي** (`RULE-N220` S3 + حساس جداً) — `code-reviewer` + Security Pass |
| هل المهمة حساسة؟ | **نعم — حسّاسة جداً** — المال · المخزون · المعاملات · كل الشاشات (`RULE-N218`) |
| هل يلزم مراجعة بشرية من المالك؟ | **نعم** — اختبار يدوي وقبول |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | **نعم** — اعتماد نتيجة الاختبار والرفع |
| هل يُسمح بأمر shell؟ | `dotnet build`/`dotnet test` للوكيل المخوّل فقط (`RULE-N265`)، والبناء مركزي متسلسل واحد (`RULE-N270`) |
| هل يُسمح بـcommit/push؟ | **لا — حسّاسة جداً: بعد موافقة المالك الصريحة فقط** (`RULE-N244`؛ بطاقة مراجعة الرفع + سؤال المالك قبل `commit` · `commit` واحد مستقل `RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-29
> **نص قرار المالك (نقل EMP-001 — اقتباس حرفي متوفر للبند 1 فقط):**
> 1. **قبل بدء التحويل:** تثبيت تغييرات `TASK-094` في `commit` محلي مستقل بلا `push` كنسخة رجوع — نصّه الحرفي: «نعم — commit محلي مستقل لـTASK-094 ثم نبدأ (موصى به)» — **نُفِّذ:** `6c511b1` على `master` (60 ملف `TASK-094` فقط) · عُزلت ملفات المالك الأربعة (`.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/CashDocumentEditorBase.resx` untracked) — لا تُلمس ولا تُضمّ لأي `commit`.
> 2. **تحويل كامل:** العقود والتنفيذ والـMock والشاشات و`Program.cs` والاختبارات.
> 3. **قبول:** العمليات الطويلة (Backup/Restore/التقارير الثقيلة) قد توقف الواجهة مؤقتاً — **مقبول بقرار المالك**؛ مع `Cursor = WaitCursor` وإعادته في `finally` و**ممنوع `Application.DoEvents`**.
> **نطاق القرار:** البنود الثلاثة أعلاه + العقد الموحّد للتحويل في §3.
> **سجّله:** EMP-008 (من رسالة تكليف EMP-001).

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-29 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بقرار المالك 2026-12-29 (§8) — حالتها `IN_PROGRESS` (`in-progress`) · صف `TASK-095` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md` |
| 2026-12-29 | `in-progress` | `awaiting-owner` | EMP-008 | اكتمل التنفيذ (3 موجات متوازية + متابعة/إصلاح) والتحقق والمراجعة — **299 ملفاً في `git diff --stat` (الصافي من كود/اختبارات TASK-095 ≈ 292)** · البناء المركزي **0 Error(s) / 71 Warning(s)** بعد الموجات ثم **0 Error(s) / 68 Warning(s)** (incremental) بعد إصلاح الـMajorين · الاختبارات الآلية **186 Passed · 0 Failed · 0 Skipped** · فحص `grep` القبول = **0** · `code-reviewer`: أولية 0B·2M·5m ← أُصلح الـMajorان ← **تفاضلية مقبول — 0 Blocker · 0 Major · 5 Minor** · Security Pass: **0 Blocker · 0 Major · 1 Minor** · قائمة اختبار المالك اليدوي جاهزة (§16.8) · التفاصيل في §16 · صف `TASK-095` في `INDEX.md` → `awaiting-owner` |
| 2026-12-29 | `awaiting-owner` | `awaiting-owner` (لا تغيير حالة — رفع فقط) | EMP-008 | **اعتماد المالك الرفع** — نصّه الحرفي: «ارفع الآن — commit واحد مستقل + push إلى master» — **نُفِّذ (§17):** `git add` لمسارات `TASK-095` فقط (بلا ملفات المالك الأربعة) · `git diff --cached --name-only` تحقّق = خالٍ من ملفات المالك · `commit` واحد مستقل **`ac86d66`** («TASK-095: full sync conversion - remove async/await/Task across the solution» — 298 ملفاً · +7012/−7977) · `git push origin master` نجح (النطاق `eab5d6b..ac86d66`) · **ملاحظة صريحة:** رفع `TASK-094` (`6c511b1`) أيضاً ضمن هذا النطاق لأنه كان مثبَّتاً محلياً بلا `push` — وتبقى `TASK-094` بحالة `awaiting-owner` لاختبار المالك · **الحالة تبقى `awaiting-owner`** حتى اختبار المالك اليدوي — الرفع تمّ باعتماد المالك قبل الاختبار ولا تُعلَن `closed`/`done` إلا بنتيجته (`RULE-N262`) |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-29 | مراجعة مستقلة أولية | EMP-006 — `code-reviewer` | **0 Blocker · 2 Major · 5 Minor** | الـMajorان: (1) `ChangeTracker` ناقص في `UnitOfWork` (`catch`/`SaveChanges`) · (2) لا `Clear` بعد `RestoreBackup` — أُصلحا (§16.7) |
| 2026-12-29 | مراجعة تفاضلية بعد الإصلاح | EMP-006 — `code-reviewer` | **مقبول — 0 Blocker · 0 Major · 5 Minor** | بعد إصلاح الـMajorين وإعادة البناء والاختبارات — إصلاحا الـMajor: `UnitOfWork` (`ChangeTracker.Clear` في `SaveChanges`/`catch` المعاملتين) + `BackupService` (حقن `SalesDbContext` + `ClearTrackedEntities` بعد الاستعادة/في `catch`) |
| 2026-12-29 | Security Pass | مراجع الأمان | **0 Blocker · 0 Major · 1 Minor** | الـMinor: `MockAuthService` يقبل أي كلمة مرور — سلوك محاكاة سابق (§16.7) |
| 2026-12-29 | اعتماد الرفع (قبل الاختبار اليدوي) | المالك | **موافقة على الرفع** — النص الحرفي: «ارفع الآن — commit واحد مستقل + push إلى master» | نُفِّذ: `commit` مستقل **`ac86d66`** (298 ملفاً · +7012/−7977) + `push origin master` (`eab5d6b..ac86d66`) — التفاصيل §17 · **الحالة تبقى `awaiting-owner`** (`RULE-N262`) |
| — | اختبار المالك اليدوي | المالك | ⏳ **لم يُنفَّذ — بانتظار المالك** | القائمة في §16.8 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | **تحويل كل الكود إلى Synchronous على خيط الواجهة** — 3 موجات متوازية بلا تقاطع ملفات (`RULE-N158`/`N159`) + موجات متابعة/إصلاح + إصلاحا الـMajorين من المراجعة — التفصيل الكامل في §16.1/§16.2 |
| الملفات المتغيرة | `git diff --stat` = **299 ملفاً** (يشمل ملفات المالك الأربعة/غير ذات الصلة: `.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · و`docs/TASKS/ACTIVE.md`+`INDEX.md`) + غير متتبع: `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/CashDocumentEditorBase.resx` (ملف مالك — لا يُضمّ) و`docs/TASKS/TASK-095-full-sync-conversion.md` (جديد) · **الصافي من كود/اختبارات TASK-095 ≈ 292 ملفاً** (§16.3) |
| ما تم التحقق منه (بالأمر/المخرج) | **نقل EMP-001 (مقيس):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=...` = **0 Error(s) / 71 Warning(s)** بعد الموجات · ثم (incremental) **0 Error(s) / 68 Warning(s)** بعد إصلاح الـMajorين (العدادات غير قابلة للمقارنة بين incremental/full) · `dotnet test SalesSystem.Tests.csproj --no-build -p:ArtifactsPath=...` = **186 Passed · 0 Failed · 0 Skipped** قبل وبعد إصلاح الـMajorين · فحص `grep` القبول على `SalesSystem/**/*.cs` = **0** لكل الأنماط (§6) · `code-reviewer`: أولية 0B·2M·5m ← تفاضلية **مقبول 0B·0M·5m** · Security Pass: **0B·0M·1m** |
| ما لم يُتحقق منه | **اختبار المالك اليدوي — «لم يُنفَّذ — بانتظار المالك»** (§16.8) · الحذف الفعلي لـ`Helpers/ScopedServiceRunner.cs` من القرص (أُفرغ لسطر تعليق — لا صلاحية حذف للأدوات؛ الحذف الفعلي للمالك) |
| الرفع (2026-12-29) | **اعتماد المالك:** «ارفع الآن — commit واحد مستقل + push إلى master» · `git add` لمسارات `TASK-095` فقط — `git diff --cached --name-only` تحقّق = خالٍ من ملفات المالك الأربعة · `commit` مستقل **`ac86d66`** («TASK-095: full sync conversion - remove async/await/Task across the solution» — 298 ملفاً · +7012/−7977) · `git push origin master` نجح (`eab5d6b..ac86d66`) · **ملاحظة صريحة:** رُفع أيضاً `6c511b1` (`TASK-094`) ضمن النطاق لأنه كان محلياً بلا `push` — `TASK-094` تبقى `awaiting-owner` لاختبار المالك · الشجرة بعد الرفع: نظيفة إلا ملفات المالك الأربعة المعزولة (`.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx` untracked) |
| المخاطر / العوائق المفتوحة | **5 Minor مؤجَّلة (§16.7)** + Minor الـSecurity Pass (`MockAuthService` يقبل أي كلمة مرور — سلوك محاكاة سابق) · **ملاحظة معروفة:** `ScopedServiceRunner.cs` لم يُحذف فعلياً من القرص (أُفرغ محتواه لسطر تعليق) · العمليات الطويلة قد تجمّد الواجهة مؤقتاً — مقبول بقرار المالك (§8) |
| رابط/مرجع تقرير QA (إن وُجد) | `code-reviewer` + Security Pass (§10 · §16.6) |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (§16) |

## 12. ملاحظات وروابط

- `AGENTS.md` §2.43 (`RULE-N218` الخطر يعلو على الحجم) · §2.45 (`RULE-N228`…`RULE-N233`) · §2.48 (`RULE-N243`…`RULE-N246`) · §2.56 (`RULE-N265`…`RULE-N270`) · §2.3 (`RULE-N213`).
- `docs/TASKS/TASK-094-production-readiness-defaults-backup-sync.md` (المهمة السابقة — `awaiting-owner` · مثبَّتة محلياً في `6c511b1` بلا `push` — نسخة الرجوع).
- **نسخة الرجوع للتحويل:** `6c511b1` على `master` (60 ملف `TASK-094` فقط).
- **الحجم:** L · **الحساسية:** حسّاسة جداً · **المرحلة:** متعدد الطبقات (Common/Models/DTO/DataAccess/Business/Desktop/Mock/Tests).

## 13. خطة الموجات (تُنفَّذ بالترتيب — قائمة مغلقة لكل وكيل)

> **حالة التنفيذ (2026-12-29):** ✅ نُفِّذت الموجات الثلاث + المتابعة/الإصلاح — انظر §16.1/§16.2 للقائمة الفعلية المسلَّمة (بأسماء الوحدات الفعلية) وأدلة البناء/الاختبار/المراجعة.

### 13.1 موجة 0/1 — المؤسسة + الطباعة + التقارير الخلفية + Desktop المشترك + الاختبارات
- **A0 البيانات الأساسية:** `IUnitOfWork`/المستودعات/`UnitOfWork`/`SalesDbContext`/`DatabaseInitializer`/`DbSeeder`/`LogService`/`LocalImageStorageService`/`ReportExportService`/`IApplicationInitializer`/Business Helpers calculators.
- **A1 الطباعة:** `DataAccess/Printing` + `Business/Printing` + `Desktop/Printing` (إزالة `Task.Run` — 7 مواضع).
- **A2a:** `ReportRepository`.
- **A2b:** خدمات التقارير + `Direct`/`Mock`/`Interfaces`.
- **A3 Desktop المشترك:** `Program.cs` + Helpers المتأثرة + `ToastForm` + حذف `ScopedServiceRunner`.
- **T1 الاختبارات:** تحويل كل الاختبارات والبدائل الوهمية إلى متزامنة بنفس التغطية.

### 13.2 موجة 2 — باك-إند الوحدات
- **M1a:** المبيعات + المرتجعات.
- **M2a:** المشتريات + مرتجع الشراء (ما عدا `IReturnServices` يملكه M1a).
- **M3a:** المخزون الأساسي.
- **M3b:** تسويات / دفعات / استيراد.
- **M4a:** الأصناف / الوحدات / الفئات / المخازن.
- **M5a:** العملاء / الموردون.
- **M6a:** الصناديق / المصروفات / سندات القبض / السندات الموحّدة.
- **M6b:** سندات الصرف / العكس.
- **M7a:** المستخدمون / المصادقة / سجل التدقيق.
- **M8a:** الإعدادات / النسخ الاحتياطي / الداشبورد.

### 13.3 موجة 3 — الشاشات
- **M1b1** `frmAddUpdateSalesInvoice` · **M1b2** `frmPOS` · **M1b3** `frmListSales` + `frmSalesInvoiceSelection` + `frmListReturns`.
- **M2b** `frmAddUpdatePurchaseInvoice` · **M2c** `frmListPurchases` + `frmPurchaseInvoiceSelection`.
- **M3c** شاشات المخزون 1 · **M3d** شاشات المخزون 2.
- **M4b** شاشات الأصناف · **M4c** شاشات الوحدات/الفئات/المخازن.
- **M5b** شاشات العملاء · **M5c** شاشات الموردين.
- **M6c** شاشات و`Controls` السندات النقدية · **M6d** شاشات الصناديق.
- **M7b** `frmLogin` / `frmCRUDUserMaster` / `frmPasswordChange` / `frmMain`.
- **M8b** `frmBackup` / `frmFormatingSetting` / `frmChangeSystemColorsSettings` / `ctrlDashboard` / `frmDashboard`.
- **R-s1** تقارير المبيعات + المشتريات · **R-s2** تقارير المخزون + المالية + العملاء والموردون + الصندوق.

### 13.4 البناء والاختبار والمراجعة والإغلاق
- **بناء مركزي متسلسل واحد بعد كل موجة** (`RULE-N270`) — لا بناء متوازٍ؛ الوكلاء لا يبنون.
- **بعد الأخضر:** `dotnet test --no-build` بوكلاء مخوّلين ثم `code-reviewer` (**إلزامي S3**) + **Security Pass**.
- **الإغلاق:** بطاقة مراجعة الرفع + سؤال المالك (**حسّاسة جداً — لا `commit`/`push` بلا موافقته** · `RULE-N244`) — ثم **الحالة `awaiting-owner`**.
- **ملاحظة التجميع المتوقعة عند التنفيذ:** تُحدَّث السجلات/الملفات/الوكلاء/Waves/الأرقام/الفجوات في §11/§13 بعد كل موجة مع الأدلة (أمر/مخرج — `RULE-N196`).

## 14. خطة الاختبار الآلي (مُملأة 2026-12-29)

- تحويل كل الاختبارات القائمة والبدائل الوهمية (Fake `IUnitOfWork`/Repositories) إلى متزامنة **بنفس التغطية** — لا حذف تغطية.
- **النتيجة الفعلية (نقل EMP-001):** `dotnet test SalesSystem.Tests.csproj --no-build -p:ArtifactsPath=...` = **186 Passed · 0 Failed · 0 Skipped** — قبل وبعد إصلاح الـMajorين.
- التشغيل: `dotnet test --no-build` — بوكلاء مخوّلين فقط (`RULE-N115` · `RULE-N117`).
- اختبارات الفحص المُضافة/المعدَّلة شملت `G8CashReversalServiceTests` (بديل `ExecuteTransaction` لا يحاكي التراجع — ملاحظة Minor #4 في §16.7).

## 15. الاستثناءات الموثَّقة

- **الاستثناء الوحيد المسموح للـTimer:** `System.Windows.Forms.Timer` (يعمل على خيط الواجهة فقط) — يُوثَّق في السجل عند وروده.
- أي استثناء مبرر آخر لمعايير الـ`grep` في §6 يُوثَّق بالملف والسطر والسبب قبل الإغلاق.
- **ملاحظة معروفة (2026-12-29):** `Helpers/ScopedServiceRunner.cs` لم يُحذف فعلياً من القرص (لا صلاحية حذف للأدوات) — أُفرغ محتواه لسطر تعليق فقط؛ الحذف الفعلي للمالك.

## 16. جولة التنفيذ والتسليم (2026-12-29) — Full Sync Conversion

### 16.1 الموجات المنفَّذة (3 موجات متوازية بلا تقاطع ملفات — `RULE-N158`/`RULE-N159`)
- **موجة 1 (مؤسسة):**
  - **A0** — أساس DataAccess/Business: `IUnitOfWork`/`IGenericRepository`/المستودعات/`UnitOfWork`/`SalesDbContext`/`DatabaseInitializer`/`DbSeeder`/`LogService`/`LocalImageStorageService`/`ReportExportService`/المحاسبان (calculators).
  - **A1** — الطباعة: `Business/Printing` + `DataAccess/Printing` (إزالة **7** `Task.Run`/`Task.Delay`).
  - **A2a** — `ReportRepository` + `IReportRepository`.
  - **A2b** — خدمات التقارير الست البك-إند + 6 `Direct` + 6 عقود.
  - **A3** — `Program.cs` + Helpers المشتركة (`DocumentNumberHelper`/`DefaultSelectionHelper`/`InventoryAdjustmentDraftHelper`/`ProductEntryHelper`/`FilterPanelHelper`) + `ToastForm` + إفراغ `ScopedServiceRunner`.
  - **T1** — الاختبارات.
- **موجة 2 (باك-إند الوحدات):**
  - **M1a** — المبيعات/المرتجعات/تسلسل المستندات · **M2a** — المشتريات/مرتجع الشراء · **M3a** — المخزون الأساسي/FIFO/التكلفة/التسعير/الباركود · **M3b** — التسويات/الدفعات/الاستيراد.
  - **M4a** — الأصناف/الوحدات/الفئات/المخازن · **M5a** — العملاء/الموردون · **M6a** — الصناديق/المصروفات/سندات القبض/السندات الموحّدة · **M6b** — سندات الصرف/العكس.
  - **M7a** — المستخدمون/المصادقة/التدقيق · **M8a** — الإعدادات/الألوان/التنسيق/النسخ الاحتياطي/الداشبورد.
- **موجة 3 (الشاشات والـControls):**
  - **M1b1** (`frmAddUpdateSalesInvoice`) · **M1b2** (`frmPOS`) · **M1b3** (`frmListSales`+`frmSalesInvoiceSelection`+`frmListReturns`).
  - **M2b** (`frmAddUpdatePurchaseInvoice`) · **M2c** (`frmListPurchases`+`frmPurchaseInvoiceSelection`).
  - **M3c** (`frmOpeningStock`+`frmAddUpdateInventoryAdjustment`+`frmListInventoryAdjustments`) · **M3d** (`frmListInventoryTransactions`+`frmListInventoryBatches`+`frmInventoryFifo`+`frmInventoryBarcode`+`frmImportOpeningStockExcel`).
  - **M4b** (`frmCRUDCProductMaster`+`frmCRUDCProductUnitMaster`+`frmImportProductsExcel`+`frmProductSelection`) · **M4c** (`frmCRUDUnitMaster`+`frmCRUDCategoryMaster`+`frmCRUDWarehouseMaster`).
  - **M5b** (شاشات/Controls العملاء) · **M5c** (شاشات/Controls الموردين).
  - **M6c** (`frmCashDocumentsMaster` + 6 ملفات Controls) · **M6d** (`frmCRUDCashBoxMaster`+`frmListCashBoxTransactions`).
  - **M7b** (`frmLogin`+`frmCRUDUserMaster`+`frmPasswordChange`) · **M8b** (`frmBackup`+`frmFormatingSetting`+`frmChangeSystemColorsSettings`+`ctrlDashboard`+`frmDashboard`).
  - **R-s1** (11 تقرير مبيعات/مشتريات) · **R-s2** (16 تقرير مخزون/مالية/عملاء/صندوق).

### 16.2 موجات المتابعة والإصلاح (Fix)
- **وكيل Mock التقارير الستة** (`Mock*ReportDesktopService`) · **وكيل Helpers الثلاثة** (`PartyBalanceCalculator`/`CashMovementCalculator`/`FileHelper`) · **وكيل تنظيف** (تعليقات `ctrlCrudToolbar`/`DocumentSequence`/Designer + إفراغ `ScopedServiceRunner.cs`).
- **إصلاحات البناء:** `UnitOfWork` (`verifySucceeded` + `Execute<Action,bool>`) · أقواس زائدة في 3 شاشات · مصمّمي `frmProductSelection`/`frmOpeningStock` (حذف `_scope?.Dispose();`).
- **إصلاحا المراجعة (Major):** `UnitOfWork` (`ChangeTracker.Clear` في `SaveChanges`/`catch` المعاملتين) + `BackupService` (حقن `SalesDbContext` + `ClearTrackedEntities` بعد الاستعادة/في `catch`).

### 16.3 الملفات (مقيس بـ`git diff --stat`)
- **299 ملفاً changed** في `git diff --stat` — يشمل ملفات المالك/غير ذات الصلة: `.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · و`docs/TASKS/ACTIVE.md`+`INDEX.md`.
- **غير متتبع:** `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/CashDocumentEditorBase.resx` (ملف مالك — لا يُضمّ) و`docs/TASKS/TASK-095-full-sync-conversion.md` (جديد).
- **الصافي من كود/اختبارات `TASK-095` ≈ 292 ملفاً** — رقم «≈» مشتق من الفرق أعلاه لا ادّعاء مطلق (الأمر: `git diff --stat` · مخرجه: 299).

### 16.4 البناء المركزي (`RULE-N270`)
- بعد الموجات: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=...` = **0 Error(s) / 71 Warning(s)** (نفس عدد تحذيرات خط الأساس).
- بعد إصلاح الـMajorين (incremental): **0 Error(s) / 68 Warning(s)** — العدادان غير قابلين للمقارنة بين incremental/full.

### 16.5 الاختبارات وفحص `grep` القبول
- **الاختبارات الآلية:** `dotnet test SalesSystem.Tests.csproj --no-build -p:ArtifactsPath=...` = **186 Passed · 0 Failed · 0 Skipped** — قبل وبعد إصلاح الـMajorين.
- **فحص `grep` القبول على `SalesSystem/**/*.cs` = 0** لكل: `\basync\b` · `\bawait\b` · `\bTask<` · `\bTask\.Run\b` · `\bTask\.FromResult\b` · `\bTask\.FromException\b` · `\bCancellationToken\b` · `ConfigureAwait` · `GetAwaiter().GetResult()` · `\bValueTask\b` · `\bThreadPool\b` · `\bBackgroundWorker\b` · `\bThread\b` · `System.Threading.Timer` · `Parallel.For` · `Application.DoEvents` · `IServiceScopeFactory` · `ScopedServiceRunner`.

### 16.6 المراجعة المستقلة
- **`code-reviewer` أولية:** **0 Blocker · 2 Major · 5 Minor** — الـMajor: `ChangeTracker` ناقص في `UnitOfWork` (`catch`/`SaveChanges`) · لا `Clear` بعد `RestoreBackup` ← **أُصلح الـMajorان**.
- **مراجعة تفاضلية:** **مقبول — 0 Blocker · 0 Major · 5 Minor**.
- **Security Pass:** **0 Blocker · 0 Major · 1 Minor** (`MockAuthService` يقبل أي كلمة مرور — سلوك محاكاة سابق).

### 16.7 الملاحظات المؤجَّلة (تُسجَّل ولا تُصلَح الآن — Minor)
1. نمو `ChangeTracker` في استعلامات القراءة بلا `AsNoTracking` (اقتراح لاحق).
2. إزالة `Fade` من `ToastForm` (يظهر/يختفي فورياً).
3. `ctrlDashboard.Refresh` صار `public new void Refresh()`.
4. بديل `ExecuteTransaction` في `G8CashReversalServiceTests` لا يحاكي التراجع (خلاف `G8CustomerReceiptApplicationTests`).
5. تعليقات/أسماء اختبارات/نصوص سجل تقنية فيها لاحقة `Async` + `Helpers/ScopedServiceRunner.cs` أُفرغ لسطر تعليق فقط (الحذف الفعلي يحتاج المالك/صلاحية حذف).
- **Minor الـSecurity Pass:** `MockAuthService` يقبل أي كلمة مرور — سلوك محاكاة سابق.

### 16.8 قائمة الاختبار اليدوي للمالك (عربية)
1. **الدخول:** دخول بكلمة `111` → إلزام تغيير كلمة السر → الدخول للرئيسية بلا أخطاء.
2. **فاتورة بيع:** فتح `frmAddUpdateSalesInvoice` → إضافة سطر (باركود/منتقي) → حفظ مسودة → ترحيل → تحقق من الرقم والمجاميع والتفقيط → إلغاء مسودة → فتح قائمة المبيعات والتصفية والبحث.
3. **فاتورة شراء:** إنشاء/حفظ مسودة/ترحيل → ثم مرتجع شراء جزئي/كامل من فاتورة مُرحَّلة (رفض الإلغاء المُرحَّل برسالة عربية).
4. **مرتجع بيع** من فاتورة بيع مُرحَّلة (كامل/جزئي) + أثر المخزون.
5. **المخزون:** بضاعة أول المدة → تسوية مخزون (زيادة/نقص، تاريخ انتهاء للزيادة) → قائمة التسويات (ترحيل/إلغاء مسودة) → الدفعات (FEFO/FIFO) → حركات المخزون.
6. **السندات النقدية:** سند قبض/سند صرف/مصروف → ترحيل → محاولة إلغاء مُرحَّل (يُرفض) → إلغاء مسودة → عكس سند.
7. **التقارير:** فتح 3–4 تقارير (مبيعات/كشف حساب/مخزون) → تصدير Excel.
8. **النسخ الاحتياطي:** إنشاء نسخة (على قرص غير C) → استيراد `.bak` → استعادة نسخة ثم إعادة فتح/تشغيل التطبيق للتأكد من ظهور بيانات النسخة المستعادة.
9. **الداشبورد:** فتح وتحديث (زر التحديث + الانتظار) — لا رسالة «فشل في تحميل بيانات الشاشة» ولا أخطاء تزامن.
10. **بيانات أساسية:** أصناف/وحدات/فئات/عملاء/موردون/مخازن/صناديق/مستخدمون — إضافة/تعديل/تعطيل/إعادة تنشيط.
11. **عام:** مؤشر الانتظار يظهر ويعود؛ العمليات الطويلة (استعادة/تقارير/طباعة) قد تجمّد الواجهة مؤقتاً — مقبول بقرار المالك؛ التوست يظهر ويختفي فورياً بلا تلاشٍ.

> **نتيجة الاختبار اليدوي:** «لم يُنفَّذ — بانتظار المالك».

### 16.9 حالة الإغلاق
- **الحالة:** **`awaiting-owner`** — بانتظار اختبار المالك اليدوي (الرفع تمّ باعتماد المالك قبل الاختبار — لا تُعلَن `closed`/`done` إلا بنتيجة اختبار المالك — `RULE-N262` · §17).
- **`commit`/`push`:** **نُفِّذ باعتماد المالك (2026-12-29)** — `commit` مستقل **`ac86d66`** (298 ملفاً · +7012/−7977) + `push origin master` (`eab5d6b..ac86d66`) (§17).
- **الأدلة:** البناء (0 Errors / 71 ثم 68 Warning — incremental) · الاختبارات (186/186) · فحص `grep` (0) · المراجعة (أولية 0B·2M·5m ← تفاضلية 0B·0M·5m) · Security Pass (0B·0M·1m).

### 16.10 بطاقة التسليم البشري (Handoff Card)
- **الشريحة والحالة:** `TASK-095` — Full Sync Conversion · **`awaiting-owner`** (`AWAITING_OWNER_APPROVAL`).
- **مسار التشغيل المختار:** 3 موجات متوازية بلا تقاطع ملفات (`RULE-N158`/`N159`) + موجات متابعة/إصلاح · بناء مركزي متسلسل واحد (`RULE-N270`).
- **ما أُنجز / ما بقي:** أُنجز التحويل الكامل (العقود/التنفيذ/الـMock/الشاشات/`Program.cs`/الاختبارات) + المراجعة + إصلاح الـMajorين + **الرفع باعتماد المالك** (`ac86d66` · `push` ناجح `eab5d6b..ac86d66` — §17) · **بقي:** اختبار المالك اليدوي (§16.8) — وحتى نتيجته تبقى الحالة `awaiting-owner` (`RULE-N262`) · الحذف الفعلي لـ`Helpers/ScopedServiceRunner.cs` (للمالك) · 5 Minor مؤجَّلة (§16.7).
- **الملفات والمالك (قائمة مغلقة):** كود المشروع `SalesSystem/**/*.cs` بلا `Migrations/**` + سجلات `docs/TASKS/TASK-095-full-sync-conversion.md` و`INDEX.md` و`ACTIVE.md` · **ملفات المالك الأربعة معزولة:** `.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx` (untracked) — لا تُضمّ لأي commit.
- **commit / الفرع / Worktree:** `master` · `commit` مستقل **`ac86d66`** («TASK-095: full sync conversion - remove async/await/Task across the solution» — 298 ملفاً · +7012/−7977) · `push origin master` ناجح (`eab5d6b..ac86d66`) · رُفع معه `6c511b1` (`TASK-094` — كان محلياً بلا `push`) · الشجرة بعد الرفع نظيفة إلا ملفات المالك الأربعة المعزولة (§17).
- **الفحوص والبناء:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=...` = **0 Error(s) / 71 Warning(s)** ثم incremental **0 Error(s) / 68 Warning(s)** · `dotnet test SalesSystem.Tests.csproj --no-build -p:ArtifactsPath=...` = **186 Passed · 0 Failed · 0 Skipped** · `grep` = 0 لكل أنماط القبول · `code-reviewer` تفاضلية 0B·0M·5m · Security Pass 0B·0M·1m.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** 11 بنداً في §16.8 — **النتيجة: لم يُنفَّذ — بانتظار المالك**.
- **قرارات المالك الحرفية + التاريخ:** 2026-12-29 — (1) «نعم — commit محلي مستقل لـTASK-094 ثم نبدأ (موصى به)» (نُفِّذ: `6c511b1`) · (2) تحويل كامل: العقود والتنفيذ والـMock والشاشات و`Program.cs` والاختبارات · (3) قبول تجمّد الواجهة المؤقت في العمليات الطويلة مع `WaitCursor`/`finally` ومنع `Application.DoEvents` (§8).
- **الفجوات المؤجلة:** الـ5 Minor في §16.7 + Minor الأمان (`MockAuthService`).
- **تحذيرات للمحادثة التالية (ملفات مشتركة/تغييرات غير مرفوعة):**
  - **الرفع نُفِّذ (2026-12-29):** `commit` مستقل **`ac86d66`** (298 ملفاً · +7012/−7977) + `push origin master` (`eab5d6b..ac86d66`) — `git add` كان لمسارات `TASK-095` فقط و`git diff --cached --name-only` تحقّق = خالٍ من ملفات المالك الأربعة (`.gitignore` · `V2_Archive/README.md` · `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx`) — وهذه الأربعة تبقى معزولة وغير مرفوعة (§17).
  - **رُفع أيضاً `6c511b1` (`TASK-094`) ضمن النطاق** لأنه كان مثبَّتاً محلياً بلا `push` — `TASK-094` تبقى بحالة `awaiting-owner` لاختبار المالك.
  - `Helpers/ScopedServiceRunner.cs` ما زال ملفاً على القرص بمحتوى سطر تعليق فقط — الحذف الفعلي للمالك.
  - رقم `git diff --stat` = 299 ملفاً (الصافي لكود/اختبارات TASK-095 ≈ 292) — و`commit` `ac86d66` يضم **298 ملفاً**.
- **الخطوة التالية المقترحة:** تنفيذ المالك لقائمة الاختبار اليدوي (§16.8) ← نتيجة المالك ← عند النجاح تُغلق `TASK-095` (`closed`/`done`) وتُؤرشف (`RULE-N262` · `RULE-N202`)؛ وإن ظهر عيب ⇒ شريحة إصلاح/`CHANGES_REQUESTED` بأقل تعديل.

## 17. اعتماد الرفع والتنفيذ (2026-12-29)

- **جواب المالك الحرفي (2026-12-29):** «ارفع الآن — commit واحد مستقل + push إلى master».
- **المنفَّذ:**
  - `git add` لمسارات `TASK-095` **فقط** — بلا ملفات المالك الأربعة.
  - `git diff --cached --name-only` تحقّق = **خالٍ من ملفات المالك**.
  - `commit` واحد مستقل **`ac86d66`** — الرسالة: «TASK-095: full sync conversion - remove async/await/Task across the solution» — **298 ملفاً · +7012/−7977** (`RULE-N233`).
  - `git push origin master` **نجح** — النطاق `eab5d6b..ac86d66`.
- **ملاحظة صريحة:** لأن `TASK-094` كانت مثبّتة محلياً بلا `push` (`6c511b1`)، فإن هذا الـ`push` رفع أيضاً `commit` `6c511b1` (`TASK-094`). **`TASK-094` تبقى بحالة `awaiting-owner`** لاختبار المالك اليدوي — ووجودها على الريموت لا يغيّر حالتها.
- **الشجرة بعد الرفع:** نظيفة إلا ملفات المالك الأربعة المعزولة (`.gitignore` · حذف `V2_Archive/README.md` · حذف `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx` untracked).
- **الحالة:** **تبقى `awaiting-owner`** حتى اختبار المالك اليدوي — الرفع تمّ باعتماد المالك **قبل** الاختبار، ولا تُعلَن `closed`/`done` إلا بنتيجته (`RULE-N262`).
