# سجل الأدوار — AccountingLab (نظام الموظفين EMP)

> المصدر: `new Agents data/agents` (أحدث إصدار 2026-12-28) بعد تكييفه لمشروع AccountingLab.
> السجل الرسمي للأرقام والصلاحيات: `docs/team/EMPLOYEE-REGISTER.csv` · `AGENTS.md` §الفريق.

| الدور | الوكيل | الملف | mode | يكتب فقط | ملاحظة |
|---|---|---|---|---|---|
| EMP-001 — المدير | `orchestrator` | `.opencode/agents/orchestrator.md` | primary | لا شيء | يصنّف S0–S3 · يفوّض · يبني · يراجع · يرفع |
| المخطط | `planner` | `.opencode/agents/planner.md` | primary | لا شيء | خطة برؤوس أقلام ثم تسليم للمدير |
| EMP-002 — محلل المنتج | `product-analyst` | `.opencode/agents/product-analyst.md` | subagent | `docs/product/**` | قصص مستخدم · معايير قبول |
| EMP-003 — مصمم UI/UX | `ui-ux-designer` | `.opencode/agents/ui-ux-designer.md` | subagent | `docs/design/**` | تخطيط شاشات · RTL · تدفقات |
| EMP-004 — مطور الواجهة | `ui-agent` | `.opencode/agents/ui-agent.md` | subagent | `Desktop/{Screens,Controls,Helpers}/**` · `Desktop/Program.cs` | WinForms · يبني بنفسه |
| EMP-005 — مهندس الخلفية | `backend-architect` | `.opencode/agents/backend-architect.md` | subagent | `AccountingLab.Business/**` | BLL · DTO · Interfaces · Result<T> |
| EMP-005 — مهندس قاعدة البيانات | `database-engineer` | `.opencode/agents/database-engineer.md` | subagent | `AccountingLab.Domain/**` · `AccountingLab.Data/**` عدا `Migrations/**` | كيانات · Configurations · Seeder |
| EMP-006 — مراجع الكود | `code-reviewer` | `.opencode/agents/code-reviewer.md` | subagent | لا شيء | قراءة فقط · Security Pass عند الحاجة |
| EMP-007 — الأرشيف والتوثيق | `archive-documentation-officer` | `.opencode/agents/archive-documentation-officer.md` | subagent | `docs/archive/**` · `docs/CHANGELOG.md` | أرشفة بدل حذف |
| EMP-008 — منسّق المهام | `task-coordinator` | `.opencode/agents/task-coordinator.md` | subagent | `docs/TASKS/**` · `docs/reports/**` | بطاقات المهام والتقارير |
| EMP-009 — مراجع الأدوار | `employee-improvement-reviewer` | `.opencode/agents/employee-improvement-reviewer.md` | subagent | `docs/team/**` | تدقيق الأدوار واقتراح تحسينات |
| EMP-010 — مطوّر الوكلاء | `agent-maintainer` | `.opencode/agents/agent-maintainer.md` | all | `.opencode/agents/**` · `docs/team/**` · `AGENTS.md` (بأمر مكتوب) | تعديل الوكلاء والصلاحيات + Git |
| المنفّذ الشامل | `implement-agent` | `.opencode/agents/implement-agent.md` | subagent | `AccountingLab/**` عدا `Migrations/**` | حزمة مغلقة كاملة + المسار السريع |

## قواعد ثابتة
- **مالك واحد لكل ملف** في الموجة الواحدة — لا يكتب وكيلان في الملف نفسه.
- **المالك** هو من يعتمد الاختبار اليدوي والرفع الحسّاس ويولّد الترحيلات.
- **الترحيلات (`AccountingLab.Data/Migrations/**`) لا يملكها أي وكيل** — المالك وحده.
- **لا اختبارات آلية** — لا `dotnet test` ولا مشروع اختبارات؛ الاختبار يدوي.
- الوكلاء المؤرشفون (خارج التحميل): `fast-agent` · `printing` · `security-auditor` · `test-engineer` · `mock-qa` — انظر `docs/archive/agents-old/`.
