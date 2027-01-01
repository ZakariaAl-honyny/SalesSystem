# CHANGELOG — AccountingLab

## 2027-01-01 — تحديث نظام الموظفين (الطاقم EMP) لنسخة AccountingLab
- استُبدل طاقم الوكلاء القديم (11 ملفاً) بالطاقم الجديد المأخوذ من `new Agents data/agents` (أحدث إصدار 2026-12-28) بعد تكييفه لمشروع AccountingLab: 13 وكيلاً بأدوار EMP-001…EMP-010.
- الوكلاء الجدد: `planner` · `product-analyst` · `ui-ux-designer` · `task-coordinator` · `archive-documentation-officer` · `employee-improvement-reviewer` · `agent-maintainer`.
- الوكلاء المُستبدلون بنسخ متكيّفة: `orchestrator` · `ui-agent` · `backend-architect` · `database-engineer` · `implement-agent` · `code-reviewer`.
- أُرشف وأُزيل من التحميل: `fast-agent` · `printing` · `security-auditor` · `test-engineer` · `mock-qa` (في `docs/archive/agents-old/`).
- أُضيفت وثائق الفريق والحوكمة الداعمة: `docs/team/**` · `docs/TASKS/ACTIVE.md` · `docs/TASKS/INDEX.md` · `docs/product/` · `docs/design/` · `docs/reports/` · `docs/archive/INDEX.md`.
- وُسّع `AGENTS.md` بقسمي الفريق وسير العمل والحوكمة، وصُحّحت مسارات التوثيق.
- السياسة المعتمدة: اختبار يدوي بلا اختبارات آلية وبلا طبقة Mock؛ الترحيلات للمالك وحده؛ الرفع تلقائي بعد التحقق في غير الحسّاس.

## 2027-01-01 — إنشاء AccountingLab (مشروع تعلم المحاسبة بالبرمجة)
- أُرشف نظام SalesSystem القديم (الوسم `archive/sales-system-v5` / الكومِت `49c5643`) وحُذف من الشجرة.
- أُنشئ حل `AccountingLab` بأربعة مشاريع: `Domain` · `Data` · `Business` · `Desktop` (.NET 10).
- Migration `InitialCreate` + Seeder (31 حساباً + 7 قيود) + شاشات الواجهة.
