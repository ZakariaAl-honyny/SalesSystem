# سجل قرارات المالك المعتمدة النهائي (`FINAL-DECISIONS-REGISTER`)

> **تاريخ الاعتماد:** 2026-12-25  
> **الغرض:** المرجع الدائم لقرارات المالك التشغيلية — لا حاجة للرجوع إلى المحادثة التاريخية أو مجلد التحضير المؤقت بعد اليوم.

| ID | الموضوع | القرار المعتمد نهائيًا | المرجع الرسمي |
|---|---|---|---|
| **D-001 / O-001..O-004** | الاختبارات الآلية | يُسمح فقط لـ**`backend-architect`** و**`implement-agent`** بكتابة وتشغيل Unit/Integration Tests في `SalesSystem/SalesSystem.Tests/**` ضمن `Test Set` وبيئة معزولة. `ui-agent` بلا Shell حاليًا. | `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` |
| **D-002** | منع تشغيل WinForms | يمنع جميع الوكلاء منعًا مطلقًا من فتح/تشغيل تطبيق WinForms أو شاشاته. المالك وحده ينفّذ الاختبار اليدوي. | `AGENTS.md` §2.31 (`RULE-N117`) |
| **D-003** | منع قاعدة الإنتاج | ممنوع تشغيل أي اختبار على قاعدة الإنتاج أو بياناتها. | `TESTING-AND-QUALITY-POLICY.md` |
| **D-004** | Migrations (`RULE-N216`) | المالك وحده ينشئ ويشغّل Migrations. | `AGENTS.md` (`RULE-N216`) |
| **D-005 / O-003** | تسلسل البناء والاختبار | **`orchestrator`** يبني الحل مرة واحدة (`dotnet build`)؛ ثم يشغّل الوكيل المخوّل **`dotnet test --no-build`**. | `docs/team/BUILD-POLICY.md` |
| **D-007 / D-008** | استقلالية المراجعة | **`code-reviewer`** و**`mock-qa`** يظلان قراءة فقط (لا تعديل، لا بناء، لا تشغيل اختبارات). | `.opencode/agents/code-reviewer.md` · `mock-qa.md` |
| **D-009..D-015 / O-008** | سياسة الرسائل وعدم ازدواج التسجيل | حقل: `Inline` (`clsInputFeedback`) · رفض عمل: `Context` · خطأ تقني: `clsDialogs.Error` · نجاح: `clsDialogs.Success` بعد كل عملية مستخدم (نتيجة واحدة للدفعة) · تأكيد خطر: `Confirm` افتراضي No · التسجيل مرة واحدة حيث يُمسك الاستثناء الأصلي. | `docs/GOVERNANCE/USER-MESSAGING-POLICY.md` |
| **D-017..D-019** | الجودة التراكمية ونطاق MVP | سجلات `docs/QUALITY/` تراكمية عبر الإصدارات؛ لا يُحذف العيب المغلق؛ لا تُنشأ ملفات تفصيلية لمحاسبة/بنوك غير موجودة. | `docs/QUALITY/README.md` |
| **D-020..D-024 / O-006** | التطوير المتتالي وGit | مجموعة واحدة بالتتابع (`G1`–`G9`)، Branches هي المسار الأساسي، Worktree اختياري، `awaiting-owner` لا يساوي الدمج، و`commit`/`push`/`merge` بموافقة المالك. | `docs/GOVERNANCE/GIT-BRANCH-WORKFLOW.md` |
| **تقني مثبّت** | إطار العمل الفعلي | **`net8.0`** / **`net8.0-windows`** في جميع مشاريع الحل الـ7. | `SalesSystem/**/*.csproj` |
| **مؤجّل / غير معتمد** | وكيل `sales-system-planner` | **لا يُنشأ حاليًا** — الأدوار القائمة تغطي التخطيط (`orchestrator`, `product-analyst`, `ui-ux-designer`, `task-coordinator`). | `docs/team/` |
