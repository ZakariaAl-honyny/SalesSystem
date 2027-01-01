# نظام الشركة المصغّرة (Mini-Company Team System)

> **تاريخ التأسيس:** 2026-12-17 — بموافقة المالك.
> **الطبقة:** نظام تنظيمي فوق الحوكمة القائمة (`AGENTS.md` — ومنه جسر التوافق §2.44 · `docs/GOVERNANCE/` · `docs/prompts/ORCHESTRATOR.md` · `docs/MOCK-COVERAGE.md`) ولا يلغيها. عند أي تعارض تُطبَّق القاعدة الأشدّ ويُرفع الأمر للمالك.

هذا المجلد يعرّف فريق عمل من موظفين (EMP-001 … EMP-010) بأدوار وكتّاب وحدود كتابة وصلاحيات محددة، فوق الوكلاء القائمين في `.opencode/agents/`. الهدف: **تسليم منضبط، ملفات بلا تكرار، وموافقة مالك واضحة** — بلا إلغاء أي بوابة قائمة.

---

## 1. الهيكل الإداري

```text
المالك (صاحب النظام — السلطة النهائية والموافقات)
        │
        ▼
EMP-001 — مدير الشركة المصغّرة (Orchestrator) — قيد قراءة الملفات + أوامر Git العادية فقط
        │
        ├── EMP-002 — محلل المنتج
        ├── EMP-003 — مصمم تجربة/واجهة المستخدم
        ├── EMP-004 — مطور سطح المكتب (ui-agent)
        ├── EMP-005 — مهندس الباك-إند وقاعدة البيانات
        ├── EMP-006 — مراجع الكود وضامن الجودة (مستقل — قراءة فقط)
        ├── EMP-007 — موظف الأرشيف والتوثيق
        ├── EMP-008 — منسق المهام
        ├── EMP-009 — مراجع تحسين الموظفين والأدوار
        └── EMP-010 — مطوّر وصيانة الوكلاء والموظفين (Agent Maintainer)
```

- **المالك** هو الجهة الوحيدة التي تمنح الاعتماد النهائي، وتعدّل الأدوار/الصلاحيات، وتنشئ/تعدّل وكلاء `.opencode/agents/`، وتقرر الأمور الحساسة.
- **EMP-001** يدير التنسيق: يقبل البطاقات ويفوّض موظفاً أساسياً واحداً لكل مهمة ويتابع التصعيد — **لا يكتب ملفات** (`edit deny`)، ويُسمح له بأوامر Git العادية فقط (`status/diff/log/show/add/commit/push`) بموافقة المالك، ويستدعي `agent-maintainer`.
- **EMP-010** هو المنفّذ التقني لتعديلات الوكلاء والصلاحيات وسجلات الموظفين وسجل الأوامر، ويشغّل أوامر Git العادية فقط بعد أمر مالك مكتوب.
- **EMP-006** مستقل وظيفياً في إصدار حكمه، ويتبع إدارياً لـEMP-001، ولا يكتب أي ملف.

---

## 2. خريطة الموظفين والوكلاء

| ID | الدور | ملف الوكيل / الوكلاء | الحالة | نطاق الكتابة |
|---|---|---|---|---|
| EMP-001 | مدير الشركة المصغّرة (Orchestrator) | `.opencode/agents/orchestrator.md` | قائم | `none` — لا كتابة ملفات (`edit deny`) · أوامر Git العادية فقط بموافقة المالك |
| EMP-002 | محلل المنتج (Product Analyst) | `.opencode/agents/product-analyst.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `docs/product/**` |
| EMP-003 | مصمم تجربة وواجهة المستخدم (UI/UX Designer) | `.opencode/agents/ui-ux-designer.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `docs/design/**` |
| EMP-004 | مطور سطح المكتب (Desktop Developer) | `.opencode/agents/ui-agent.md` | قائم (خريطة `desktop-developer` → `ui-agent`) | `SalesSystem.Desktop/Screens/**` · `Controls/**` · `Helpers/**` · `Services/Mock/**` · `Services/Interfaces/**` · `Program.cs` |
| EMP-005 | مهندس الباك-إند وقاعدة البيانات (Backend Architect + Database Engineer) | `.opencode/agents/backend-architect.md` + `.opencode/agents/database-engineer.md` | قائم | `SalesSystem.Business/**` · `SalesSystem.DTO/**` · `SalesSystem.Common/**` · `SalesSystem.Models/**` · `SalesSystem.DataAccess/Configurations/**` · `DataAccess/Seeders/**` · `Desktop/Services/Interfaces/**` · `Desktop/Services/Direct/**` |
| EMP-006 | مراجع الكود وضامن الجودة (Code Reviewer + Mock QA) | `.opencode/agents/code-reviewer.md` + `.opencode/agents/mock-qa.md` | قائم | **لا كتابة — تقارير فقط (read-only)** |
| EMP-007 | موظف الأرشيف والتوثيق (Archive & Documentation Officer) | `.opencode/agents/archive-documentation-officer.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `docs/archive/**` · `docs/CHANGELOG.md` |
| EMP-008 | منسق المهام (Task Coordinator) | `.opencode/agents/task-coordinator.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `docs/TASKS/**` · `docs/reports/**` |
| EMP-009 | مراجع تحسين الموظفين والأدوار (Employee Improvement Reviewer) | `.opencode/agents/employee-improvement-reviewer.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `docs/team/**` |
| EMP-010 | مطوّر وصيانة الوكلاء والموظفين (Agent Maintainer) | `.opencode/agents/agent-maintainer.md` | فعّال — أُنشئ ملف الوكيل (2026-12-17) | `.opencode/agents/**` · `docs/team/**` · `docs/prompts/README.md` · `docs/prompts/ROLE-PROMPTS.md` |

> **ملاحظات الخريطة:**
> - الأدوار الجديدة EMP-002 · EMP-003 · EMP-007 · EMP-008 · EMP-009 · EMP-010 أُنشئت ملفات وكلائها في `.opencode/agents/` وسُجّلت بموافقة المالك (2026-12-17)، وصارت **فعّالة**؛ وكل الأدوار العشرة فعّالة الآن (EMP-001 قراءة للملفات + أوامر Git العادية فقط · EMP-006 قراءة فقط). ملفات `.opencode/agents/` لا يعدّلها الموظفون.
> - `docs/tasks` و`docs/TASKS` نفس المجلد على Windows؛ الاستخدام المعتمد هو `docs/TASKS/`.
> - تفاصيل الملفات: `EMPLOYEE-REGISTER.csv` (سجل آلي) · `ROLES-REGISTER.md` (الدور الكامل والصلاحيات وعقد التكليف) · `workers/EMP-*/PROFILE.md` (بروفايل كل موظف).

---

## 3. فهرس ملفات النظام

| الملف / المجلد | الغرض |
|---|---|
| `docs/team/README.md` | هذا الدليل — الهيكل والخريطة والقواعد السريعة |
| `docs/team/PROJECT-LOCATION.md` | **قانون مسار المشروع الوحيد (نافذ 2026-12-19):** المسار الرسمي `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` · GitHub `master` هو المصدر البعيد · لا نسخ أخرى ولا مسارات قديمة · يُذكَر المسار في كل تقرير/تسليم |
| `docs/team/EMPLOYEE-REGISTER.csv` | سجل الموظفين الآلي (ID · الدور · الوكيل · الحالة · النطاق · الصلاحيات) |
| `docs/team/ROLES-REGISTER.md` | جدول الأدوار الكامل + عقد التكليف المختصر + واجبات/محظورات EMP-001 + ملكية الملفات |
| `docs/team/TASK-CARD-TEMPLATE.md` | قالب بطاقة المهمة `docs/TASKS/TASK-NNN-<slug>.md` ودورة الحالة |
| `docs/team/WORKFLOW.md` | دورة العمل من إنشاء البطاقة إلى الأرشفة، والتفويض والمراجعة والاعتماد |
| `docs/team/DIRECTION-PROTOCOL.md` | **بروتوكول التوجيه والسؤال السريع (2026-12-22 — `AGENTS.md` §2.45 · `RULE-N228`…`N233`):** بطاقة التوجيه قبل أي تعديل · السؤال السريع بالخيارات عند الغموض · مصفوفة الطبقات والمسؤوليات · قاعدة المكبدات (لا تُعدَّل افتراضياً) · الإغلاق والرفع إلى GitHub (تأكيد المالك بعد كل مهمة + كومِت ذرّي) · مثال عملي |
| `docs/team/RELEASE-OPERATING-MODEL.md` | **خطة الإصدار والاختبار (2026-12-22):** المرحلة 0 خط الأساس/Tag/نسخة DB ← المرحلة 1 اختبار وإصلاح UI & UX على Mock بلا قاعدة بيانات (طبقة UI فقط) ← المرحلة 2 اختبار CRUD على قاعدة البيانات الحقيقية ← المرحلة 3 تثبيت v1.0.0 + قواعد حماية الملفات المشتركة وفصل الطبقات والتراجع |
| `docs/team/DEPLOYMENT-GUIDE.md` | دليل تصدير البرنامج إلى EXE وتثبيته على ويندوز (2026-12-31): Build 0 Errors ← Publish (Self-contained win-x64) ← appsettings.json (Real/Mock) ← التشغيل والتجربة ← التثبيت/Inno Setup ← متطلبات جهاز آخر |
| `docs/team/WORK-MACHINE-SQL-SERVER-GUIDE.txt` | ملف صيانة أوامر SQL Server لجهاز العمل (2027-01-01): فحص الخدمة/الإصدار/الصلاحيات + قرار التثبيت + ضبط appsettings.json + التحقق من قاعدة البيانات بعد أول تشغيل |
| `docs/team/UI-UX-TEST-MATRIX.md` | **مصفوفة اختبار الشاشات:** (الشاشة · حالة Mock UI & UX · حالة DB CRUD · آخر commit · ملاحظات) — تُملأ تدريجيًا مع كل شاشة تُختبر وتُعتمد |
| `docs/team/REVIEW-CHECKLIST.md` | قائمة فحص المراجعة المستقلة والاعتماد والأرشيف |
| `docs/team/PERFORMANCE-REVIEW.md` | تقييم الأداء والدورات ومؤشرات كل دور وقالب تحسين/دور جديد |
| `docs/team/BUILD-POLICY.md` | **قانون طلب البناء (2026-12-18 + التعديل الثاني المؤرخ 2026-12-18 §0):** يُشغَّل البناء **فوراً بعد الإنهاء بلا سؤال المالك مرة أخرى** — شرط السؤال التاريخي (§2.3) مستبدَل؛ استثناء وحيد: حجب صلاحية shell فيُسلَّم الأمر جاهزاً للمالك للتنفيذ الفوري كإجراء لا كطلب موافقة. يبقى: مرة واحدة عند الإتمام لا بعد كل تعديل صغير · منع `dotnet test`/`dotnet run`/تشغيل التطبيق من الوكلاء |
| `docs/team/READY-FOR-TEST-POLICY.md` | **قانون الجاهزية للتجربة (2026-12-18 — التعديل الثاني على سياسة البناء):** «لا تتوقف إلا بعد أن تتأكد أن كل المشروع جاهز للتجربة، وأنك قمت بمراجعة الكود كاملاً، وقمت بإصلاح أي خطأ فيه» — **بوابة الستة (Ready-for-Test Gate):** حذف/أرشفة المقرر فعلياً · تشغيل البناء وتسجيل الأمر والمخرج · 0 Errors وإصلاح داخل النطاق · مراجعة كود مستقلة كاملة (`code-reviewer`) وإغلاق ملاحظاتها · لا عوائق مفتوحة · جاهز للتجربة اليدوية بقائمة اختبار للمالك · منع التوقف المبكر والادعاء بلا مخرج (`RULE-N196`) · ملحق `AGENTS.md` المقترح (`RULE-N227`) للنسخ بيد المالك |
| `docs/team/workers/EMP-001-orchestrator/PROFILE.md` | بروفايل EMP-001 (قراءة للملفات + أوامر Git العادية فقط) |
| `docs/team/workers/EMP-002-product-analyst/PROFILE.md` | بروفايل EMP-002 |
| `docs/team/workers/EMP-003-ui-ux-designer/PROFILE.md` | بروفايل EMP-003 |
| `docs/team/workers/EMP-004-desktop-developer/PROFILE.md` | بروفايل EMP-004 |
| `docs/team/workers/EMP-005-backend-database-engineer/PROFILE.md` | بروفايل EMP-005 |
| `docs/team/workers/EMP-006-qa-engineer/PROFILE.md` | بروفايل EMP-006 (قراءة فقط — بلا اختبارات آلية) |
| `docs/team/workers/EMP-007-archive-documentation-officer/PROFILE.md` | بروفايل EMP-007 |
| `docs/team/workers/EMP-008-task-coordinator/PROFILE.md` | بروفايل EMP-008 |
| `docs/team/workers/EMP-009-employee-improvement-reviewer/PROFILE.md` | بروفايل EMP-009 |
| `docs/team/workers/EMP-010-agent-maintainer/PROFILE.md` | بروفايل EMP-010 |
| `docs/product/README.md` | مجلد EMP-002: المتطلبات وقصص المستخدم ومعايير القبول |
| `docs/design/README.md` | مجلد EMP-003: تخطيط الشاشات وUX وRTL والمواصفات البصرية |
| `docs/qa/README.md` | مجلد تقارير المراجعة المستقلة وأحكام EMP-006 |
| `docs/reports/README.md` | مجلد تقارير EMP-008 الدورية وتقارير التقدم |
| `docs/archive/README.md` | قواعد الأرشفة الإلزامية ومنع الحذف |

---

## 4. القواعد السريعة (ملزمة)

1. **المدير لا ينفّذ كتابة:** EMP-001 ممنوع عليه `edit`/`write`، ويُسمح له فقط بأوامر Git العادية (`status/diff/log/show/add/commit/push`) بموافقة مالك مكتوبة؛ يوجّه ويفوّض ويتابع ويصعّد، ويستدعي EMP-010 لتعديل الوكلاء/الصلاحيات.
2. **كاتب واحد لكل ملف:** لا يكتب في ملف إلا مالكه المفوض في بطاقة المهمة؛ ومن يحتاج تغييراً في ملف غيره يبلّغ EMP-001/EMP-008. الملكية الافتراضية في `ROLES-REGISTER.md` §4.
3. **بطاقة مهمة لكل عمل:** لا عمل بلا بطاقة `docs/TASKS/TASK-NNN-<slug>.md` من القالب. EMP-008 يكتب البطاقة، EMP-001 يوافق إجرائياً ويفوّض **موظفاً أساسياً واحداً** عبر subagent من الوكلاء المسجّلين. لا إخراج مكرر بالتوازي.
4. **الموظف يقرأ بطاقته ونطاقه فقط:** البطاقة + بروفايله + هذا النظام؛ لا يعدّل البطاقة ولا يعمل خارج الملفات المغلقة المذكورة فيها.
5. **لا حذف:** الحذف ممنوع على الموظفين؛ البديل نسخة أرشيف بتاريخ وسبب في `docs/archive/` + قيد في `docs/CHANGELOG.md` عبر EMP-007. الملف التاريخي `docs/archive/acounts.md` مرجع فقط ولا يُمسّ.
6. **لا اعتماد من وكيل:** أحكام EMP-006 وEMP-001 وEMP-009 توصيات/موافقات إجرائية للتنسيق فقط. **الاعتماد النهائي للمالك**؛ المهام الحساسة تتطلب مراجعة بشرية وموافقة مكتوبة مؤرخة (اقتباس حرفي).
7. **الحوكمة القائمة محفوظة:** `AGENTS.md` وبوابات Stage A/B وتغطية Mock وقفل الباك-إند وتجميد الهيكل سارية. الاختبارات الآلية للمخوّلَين فقط (`backend-architect` / `implement-agent` عبر `dotnet test --no-build` بعد بناء `orchestrator`)، وممنوع تشغيل WinForms أو قاعدة الإنتاج (`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`). الترحيلات ملك المالك وحده (`RULE-N216`) وممنوعة على الوكلاء. لا `git add/commit/push` بلا موافقة المالك — **والقرار النافذ (2026-12-22): بعد كل مهمة/إصلاح منتهٍ (وبناء 0 Errors إن تغيّر كود) يعرض EMP-001 ملخصًا ثم يسأل المالك «هل انتهينا؟ هل نرفع الآن؟»؛ وبعد موافقته: `git add` لمسارات محددة فقط ← `commit` واحد مستقل قابل للتراجع (`git revert`) ← `push origin master`** (بلا `add -A` · بلا `--force` · أُلغي الرفع التلقائي 2026-12-19) — التفصيل في `docs/team/WORKFLOW.md` §6 و`docs/team/PROJECT-LOCATION.md` و`docs/team/RELEASE-OPERATING-MODEL.md`. **والبناء `dotnet build` يُشغَّل فوراً بعد إنهاء المهمة/الموجة ولا يُسأل المالك مرة أخرى** (`docs/team/BUILD-POLICY.md` §0 · `docs/team/READY-FOR-TEST-POLICY.md`) — الاستثناء الوحيد: إن كانت صلاحية shell محجوبة في بيئة التنفيذ فيُسلَّم الأمر جاهزاً للمالك للتنفيذ الفوري كإجراء لا كطلب موافقة، ولا يُعلن الاكتمال قبل ورود مخرج حقيقي.
8. **الحساسية:** قواعد البيانات/الهيكل · الأمان · الحذف (ممنوع أصلاً) · الترحيل · الإصدار · المدفوعات/المال · الأسرار تتطلب موافقة مالك مكتوبة ومراجعة بشرية قبل `DONE`، مهما صغر التغيير.
9. **التسليم بتقرير:** كل تسليم يتضمن: ما أُنجز · ما تغيّر · ما تم التحقق منه (بالدليل) · ما لم يُتحقق · المخاطر/العوائق. بلا ادعاءات بلا دليل.
10. **قاعدة التوقف (Ready-for-Test Gate):** لا يُنهى العمل ولا يُسلَّم ولا يُعلن جاهزيته إلا بعد استيفاء البنود الستة في `docs/team/READY-FOR-TEST-POLICY.md` §2.2 (حذف/أرشفة المقرر فعلياً · تشغيل البناء وتسجيل الأمر والمخرج · 0 Errors وإصلاح كل خطأ ترجمة داخل النطاق · مراجعة كود مستقلة كاملة وإغلاق كل ملاحظاتها · لا عوائق مفتوحة تمنع التشغيل · جاهز للتجربة اليدوية بقائمة اختبار يدوي للمالك)؛ وممنوع التوقف المبكر أو ادعاء «0 Errors»/الجهوزية بلا مخرج أمر فعلي (`RULE-N196`). العنوان الملزم: «لا تتوقف إلا بعد أن تتأكد أن كل المشروع جاهز للتجربة، وأنك قمت بمراجعة الكود كاملاً، وقمت بإصلاح أي خطأ فيه».

---

## 5. التسلسل المختصر لدورة العمل

`طلب/حاجة → EMP-008 ينشئ بطاقة → EMP-001 يقرّها ويفوّض EMP واحداً → تنفيذ داخل النطاق → تقرير تسليم → مراجعة EMP-006 (إن لزمت) → موافقة المالك → DONE → أرشفة EMP-007 وتسجيل CHANGELOG`

التفاصيل الكاملة والاستثناءات: `WORKFLOW.md`. الحالات: `OPEN → PLANNED → IN_PROGRESS → NEEDS_REVIEW → CHANGES_REQUESTED → AWAITING_OWNER_APPROVAL → DONE` (مع خريطة الحالة القديمة في `TASK-CARD-TEMPLATE.md` و`WORKFLOW.md`).
