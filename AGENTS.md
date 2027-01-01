# AGENTS.md — AccountingLab (مشروع تعلم المحاسبة بالبرمجة)

> مشروع تعليمي صغير للمحاسبة فقط: شجرة الحسابات · القيود اليومية (قيد مزدوج) · ميزان المراجعة.
> النظام القديم (SalesSystem) مؤرشف في الوسم `archive/sales-system-v5` (والكومِت `49c5643`).

## البنية (4 مشاريع · .NET 10)

```
AccountingLab/
├── AccountingLab.Domain/    ← الكيانات + Enums + قواعد العمل داخل الكيان (DomainException)
├── AccountingLab.Data/      ← EF Core + SQL Server + DbContext + Configurations + Migration + Seeder
├── AccountingLab.Business/  ← Result<T> + DTOs + Interfaces + Services
└── AccountingLab.Desktop/   ← WinForms (RTL · Tahoma · رسائل عربية)
```

المسار: `Desktop → Business → Data (EF Core) → SQL Server` — الشاشة لا تلمس DbContext مباشرة.

## القواعد الجوهرية
- المال `decimal(18,2)` دائماً — لا `float`/`double`.
- كل خدمة تُعيد `Result` أو `Result<T>` برسالة عربية عند الفشل — لا استثناءات تخرج للشاشة.
- قواعد العمل المحاسبية تعيش داخل الكيانات (`Account` · `JournalEntry` · `JournalEntryLine`) وترمي `DomainException` برسالة عربية؛ الخدمة تلتقطها وتعيد `Result.Failure`.
- القيد: مسودة ← مرحّل ← ملغى. لا تعديل على قيد مرحّل. الإلغاء = قيد عكسي مرحّل تلقائياً (قلب المدين والدائن).
- الترحيل لا يُقبل إلا إذا: سطران على الأقل · مجموع المدين = مجموع الدائن · الحساب فرعي ونشط.
- ميزان المراجعة يُحسب من القيود **المرحّلة فقط**.
- الشاشات: WinForms كلاسيكية (code-behind) · `RightToLeft = Yes` · خط `Tahoma` · رسائل عربية · DI عبر `IServiceProvider` · التنسيق المشترك في `AccountingLab.Desktop/Helpers/UiHelper.cs`.
- لا اختبارات آلية — الاختبار يدوي ومسؤولية المالك.

## قاعدة البيانات
- الاتصال في `AccountingLab/AccountingLab.Desktop/appsettings.json` → قاعدة `AccountingLearnDb` على `Server=.;Trusted_Connection=True`.
- الترحيل (Migration) يُنشئ الجداول عند أول تشغيل، ثم يعمل الـ Seeder إن كانت شجرة الحسابات فارغة.
- **الترحيلات للمالك وحده:** لا وكيل ينشئ أو يعدّل أو يشغّل `AccountingLab.Data/Migrations/**` أو `dotnet ef`؛ الوكيل يسلّم جدول التغيير الحرفي والمالك يولّد الترحيل ويشغّله.

## البناء
```powershell
dotnet build .\AccountingLab\AccountingLab.slnx
```
على مسار OneDrive عند الحاجة: أضف `-p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\acc-artifacts`. البوابة **0 Errors**؛ التحذيرات تُذكر ولا تمنع.

## التوثيق
- الدروس: `docs/LESSONS.md`
- المهام: `docs/TASKS/TASK-001-accounting-lab.md` · `docs/TASKS/ACTIVE.md` · `docs/TASKS/INDEX.md`
- الفريق: `docs/team/EMPLOYEE-REGISTER.csv` · `docs/team/ROLES-REGISTER.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/workers/`
- المنتج: `docs/product/` · التصميم: `docs/design/` · التقارير: `docs/reports/`
- الأرشيف: `docs/archive/INDEX.md` · السجل: `docs/CHANGELOG.md`

## الفريق — نظام الموظفين EMP (13 وكيلاً)
| # | الوكيل | الدور | mode | يكتب فقط |
|---|---|---|---|---|
| EMP-001 | `orchestrator` | المدير — تصنيف وتوزيع وتحقق وبناء ورفع | primary | لا شيء (للقراءة + أوامر البناء/الـgit) |
| — | `planner` | المخطط — خطة برؤوس أقلام بلا تنفيذ | primary | لا شيء |
| EMP-002 | `product-analyst` | محلل المنتج والمتطلبات | subagent | `docs/product/**` |
| EMP-003 | `ui-ux-designer` | مصمم تجربة وواجهة المستخدم | subagent | `docs/design/**` |
| EMP-004 | `ui-agent` | مطور WinForms (يبني ما كتبه) | subagent | `Desktop/{Screens,Controls,Helpers}/**` · `Desktop/Program.cs` |
| EMP-005 | `backend-architect` | مهندس طبقة الأعمال (BLL/DTO/Interfaces) | subagent | `AccountingLab.Business/**` |
| EMP-005 | `database-engineer` | مهندس قاعدة البيانات والكيانات (بلا Migrations) | subagent | `AccountingLab.Domain/**` · `AccountingLab.Data/**` عدا `Migrations/**` |
| EMP-006 | `code-reviewer` | مراجع الكود (قراءة فقط + Security Pass) | subagent | لا شيء |
| EMP-007 | `archive-documentation-officer` | مسؤول الأرشيف والتوثيق | subagent | `docs/archive/**` · `docs/CHANGELOG.md` |
| EMP-008 | `task-coordinator` | منسّق المهام والتقارير | subagent | `docs/TASKS/**` · `docs/reports/**` |
| EMP-009 | `employee-improvement-reviewer` | مراجع أدوار وتحسين الموظفين | subagent | `docs/team/**` |
| EMP-010 | `agent-maintainer` | مطوّر الوكلاء والموظفين والصلاحيات + Git | all | `.opencode/agents/**` · `docs/team/**` · `AGENTS.md` (بأمر مكتوب) |
| — | `implement-agent` | منفّذ شامل + المسار السريع (يبني ما كتبه) | subagent | `AccountingLab/**` عدا `Migrations/**` |

> الطاقم محدّث من `new Agents data/agents` (2026-12-28) بنسخة AccountingLab. الوكلاء القدامى غير الموجودين في النسخة الجديدة (`fast-agent` · `printing` · `security-auditor` · `test-engineer` · `mock-qa`) مؤرشفة في `docs/archive/agents-old/` ومهامهم مدمجة في الطاقم الحالي. ملفات `new Agents data/` مصدر مرجعي لا يُعدَّل.

## سير العمل والحوكمة (ملخص ملزم)

### 1) تصنيف الطلب — S0–S3 (الخطر يعلو على الحجم)
| المستوى | أمثلة | التنفيذ | بطاقة مهمة | مراجعة |
|---|---|---|---|---|
| **S0** تافه | إصلاح سطر/تسمية/مرجع | مباشرة إن سمحت الصلاحيات، بلا وكيل | لا | فحص الـdiff |
| **S1** صغير | إصلاح معزول/تحقق بسيط/تعديل واجهة محدود | مباشرة إن سمحت الصلاحيات أو وكيل واحد | لا (إلا عند وجود سبب أدناه) | مراجعة ذاتية |
| **S2** متوسط | ميزة على عدة ملفات/طبقتين | خطة موجزة + الوكلاء اللازمون | عند الحاجة للتتبع/التنسيق | مستقلة عند وجود خطر تكامل |
| **S3** كبير/حسّاس | ميزة كبيرة/تدفق عمل/تغيير معماري | بطاقة مهمة + توزيع + مراجعة مستقلة + قائمة اختبار يدوي + بوابات المالك | نعم | إلزامية |

**رفع مستوى التحكم تلقائياً عند أي مساس بـ:** المصادقة/كلمات المرور/الصلاحيات · الحسابات المالية أو القيود أو الأرصدة · هيكل قاعدة البيانات/الترحيلات · الأسرار/سلاسل الاتصال/النسخ الاحتياطي · العمليات المدمّرة/الإصدار. لا يُخفَّض التحكم لأن الفرق سطر واحد.

تُنشأ بطاقة مهمة فقط عند: تعدد المراحل · تنسيق عدة وكلاء · امتداد عبر جلسات · اعتماديات ومعايير تحتاج تتبعاً · موافقة مالك على مرحلة · حاجة لسجل تدقيق. لا بطاقات فارغة للمهام التافهة.

### 2) بطاقة التوجيه والسؤال السريع
- قبل أي تعديل يعرض `orchestrator` بطاقة التوجيه: الطبقة · الهدف/الشاشة · الملفات المسموحة (قائمة مغلقة) · الممنوع · المسؤوليات · معيار القبول · التحقق · الإغلاق.
- الطلب الواضح 100% يبدأ بعد البطاقة. الغموض الجوهري ⇒ **سؤال واحد مُجمَّع** بخيارات (2–4 · الأول موصى به مع السبب · وخيار حر) مع رأي المدير. لا يُسأل المالك إلا في الحسّاس جداً؛ غير ذلك افتراض صريح في الخطة وامضِ.
- **حدود الطبقات ملزمة:** UI = `Desktop/{Screens,Controls,Helpers}` · الخلفية = `AccountingLab.{Business,Domain,Data}`. لا قراءة/تعديل طبقة أخرى إلا بضرورة معلنة في البطاقة. أي توسيع نطاق وسط العمل ⇒ توقّف وأعد التصنيف.
- رؤوس أقلام الخطة إلزامية (8–15 سطراً) ويعتمدها المالك قبل التحويل للتنفيذ (إلا في الحسّاس جداً).

### 3) بطاقة المهمة والتوثيق
- بطاقات المهام يكتبها `task-coordinator` في `docs/TASKS/TASK-NNN-slug.md` من قالب `docs/team/TASK-CARD-TEMPLATE.md` ويعتمدها `orchestrator`. الحالات المعتمدة: `OPEN` · `PLANNED` · `IN_PROGRESS` · `NEEDS_REVIEW` · `CHANGES_REQUESTED` · `AWAITING_OWNER_APPROVAL` · `DONE`.
- `docs/TASKS/INDEX.md` مرجع الحالة، و`docs/TASKS/ACTIVE.md` يحمل مؤشر المهمة الكبيرة المفتوحة (يُحدَّث قبل أول brief ويُغلق عند الإغلاق).
- **أرشفة بدل حذف:** `archive-documentation-officer` ينقل المستبدل/المكتمل إلى `docs/archive/**` (باسم يتضمن التاريخ والسبب) ويحدّث `docs/archive/INDEX.md` و`docs/CHANGELOG.md` إضافةً لا حذفاً.
- تحديث `AGENTS.md` عند تغيّر حالة ثابتة (الفريق · القواعد · التوثيق) يكون عبر `agent-maintainer` بأمر مالك مكتوب.

### 4) البناء والمراجعة والإغلاق
- `orchestrator` يبني بعد كل موجة؛ `ui-agent` و`implement-agent` يبنيان ما كتباه داخل الحزمة المغلقة. `backend-architect` و`database-engineer` لا shell لهما.
- المراجعة المستقلة مرة واحدة على الشريحة المنتهية عبر `code-reviewer` (قراءة فقط، بلا بناء). التغيير الحسّاس يُراجَع دائماً ولو كان سطراً واحداً (`code-reviewer` + Security Pass عند الأسرار/الاتصال).
- لا أحد يشغّل WinForms ولا `dotnet run` ولا قاعدة الإنتاج. لا اختبارات آلية (لا `dotnet test`) — الاختبار يدوي.
- **الإغلاق والرفع:** بعد 0 Errors والمراجعة وتحديث التوثيق: `git add` للمسارات المحددة فقط ← `git commit` واحد مستقل قابل للتراجع ← `git push origin master` — **تلقائي بعد التحقق في غير الحسّاس**؛ يُسأل المالك في الحسّاس جداً فقط. ممنوع `git add -A` و`--force`.
- **عزل ملفات المالك/المهام الأخرى:** إذا كانت الشجرة فيها تغييرات غير مكتملة لا تخص المهمة فاعزلها؛ تأكد أن `git diff --cached --name-only` = مسارات المهمة فقط، ولا ترفع ملفاً «مختلطاً».
- أي عيب/تعارض/عائق يلاحظه الوكيل يُبلَّغ في قسم `⚠️ مشاكل ملاحَظة` — خارج قائمته لا يصلح، وداخل قائمته وما يمنع البناء يصلح ويبلّغ.
- كل تقرير تسليم يُنهى بسطر: `لم تُجرَ اختبارات آلية — الاختبار يدوي ومسؤولية المالك`.

### 5) قانون المسار
- **المسار الرسمي الوحيد:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System2forAccounting` — لا تعمل من غيره ولا تنشئ نسخة ثانية.
- الريموت: `origin` → `https://github.com/ZakariaAl-honyny/SalesSystem.git` · الفرع: `master`.
- لا أسرار ولا سلاسل اتصال في أي مستند أو تقرير.
