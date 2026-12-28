# عيوب المجموعة G9-REPORTS-AND-RELEASE

> التفاصيل الكاملة في \docs/QUALITY/ISSUES-REGISTER.md\ — يُسجَّل هنا معرّف العيب وملخصه فقط.
> **الحالة:** `In Progress` — بدأ G9 في 2026‑12‑28 بعد اعتماد المالك لـG8 — **7 عيوب مسجَّلة (`ISS-125`…`ISS-131`: 3 `Triaged` · 4 `Deferred`)**.
> **تدقيق G9 المرحلة (ب) — 2026‑12‑28:** 8 تقارير (`frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport` · `frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `frmPurchasesByProductReport`) — `code-reviewer`: `PASS WITH NOTES` (`0 Blocker · 0 Major · 6 Minor` داخل الدلتا · `master @ 3a54bc6`) · 4 معدَّلة بتعديلات محافظة (6 ملفات) و4 نظيفة.
> **ملاحظة (إحالة فقط — بلا معرّف جديد):** ألوان `frmAccountStatementReport.Designer.cs` بصيغة مختصرة (51 سطراً) = دَين `PAL-5` القائم (`RULE-N204` · `AGENTS.md` §2.40).

| Issue ID | الشاشة | الخطورة | الحالة | اختبار الحماية |
|---|---|---|---|---|
| `ISS-125` | `frmProfitByCustomerReport` — عنوان «الربح حسب العميل» يعرض بيانات مبيعات بلا تكلفة/ربح | Major | `Triaged` — بانتظار قرار المالك (عقد `ProfitByCustomerDto` مرتبط بـ`RULE-N211` · أو إعادة تسمية/دمج مع `frmSalesByCustomerReport`) | — |
| `ISS-126` | `ReportNavigationHelper` — `0` مراجع للصنف في `Desktop/Helpers/**` و`pnlReportNav` معلن في 2/30 مصمّم تقرير (`frmProductMovementReport` · `frmAccountStatementReport`) مقابل «31/31» في `RULE-N78/N78a` (مرتبط بـ`ISS-116`) | Major | `Triaged` — بانتظار قرار المالك/المدير (بناء الـHelper + تعميم · أو تصحيح نص القاعدة) | — |
| `ISS-127` | تقارير G9 الثمانية — CS1998 (`async Task ExportToExcelAsync` بلا `await`) في ~6/8 (~24 تقريراً إجمالاً) | Minor | `Deferred` — شريحة مسح لاحقة (`RULE-N157` ≤ 8 ملفات/دفعة) | — |
| `ISS-128` | عدة تقارير (`frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmIncomeStatementReport` · `frmAccountStatementReport`) — `clsDialogs.Error(result.Error!)` | Minor | `Deferred` — توحيد `?? "تعذر تحميل التقرير"` | — |
| `ISS-129` | 6 تقارير (`frmSalesByCategoryReport` · `frmProfitByCustomerReport` · `frmCashFlowReport` · `frmIncomeStatementReport` · `frmSalesByProductReport` · `frmPurchasesByProductReport`) — بقاء بيانات الشبكة والملخص عند فشل التحديث | Minor | `Deferred` — تصفير في فرع الفشل عبر بيت واحد | — |
| `ISS-130` | مصمّمات تقارير G9 (`frmSalesByCustomerReport` · `frmAccountStatementReport`) + 7 نماذج تقارير إجمالاً — `RULE-N247` (`MaximizeBox`/`MinimizeBox`) غير معلنين صراحةً | Minor | `Deferred` | — |
| `ISS-131` | `frmSalesByCategoryReport` + `frmCRUDCategoryMaster` — تعارض تسمية مفتاح التصنيف («رقم التصنيف» مقابل «رقم المجموعة») | Minor | `Triaged` — بانتظار قرار المالك | — |
