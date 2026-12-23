# TASK-073 — مراجعة مستقلة لدلتا توحيد إطار النافذة والخيار 1 + إصلاح Helpers التقارير

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-073` |
| العنوان | مراجعة مستقلة لدلتا توحيد إطار النافذة والخيار 1 + إصلاح Helpers التقارير |
| الحجم | `M` — مراجعة قراءة فقط + توثيق (بلا تعديل كود) |
| الطبقة | **مراجعة قراءة فقط + توثيق** — بلا تعديل كود · بلا باك-إند · بلا Mock (`RULE-N230`/`RULE-N231`) |
| الحالة الحالية | `NEEDS_REVIEW` — **الجولة 1 (مراجعة مستقلة أولى) تمّت:** **0 Blocker / 1 Major / 3 Minor** → أُصلح الـMajor (تمرير `Form` إلى `GreenThemeHelper.Apply(Form)` من `ReportUiStandardizer.Apply`) + تحصين `BuildReportShell` + `navHost` داخل `pnlContent` + تصحيح استشهادات §2.49 + بناء **0 Errors / 91 Warning** → **أُرسلت إعادة مراجعة تفاضلية** · Minor التوثيقي #3/#4 يُعالج الآن في هذه البطاقة |
| الحالة القديمة المقابلة | `built` |
| الحالة السابقة | — (بطاقة توثيق مراجعة) |
| الأولوية | عادية |
| الحساسية | **عادية** — مراجعة قراءة فقط + كتابة سجل توثيقي داخل `docs/TASKS/` — بعيداً عن المال/المخزون/الأمان/الهيكل |
| الموظف الأساسي | `EMP-006` — مهندس ضمان الجودة (`code-reviewer`) — مراجعة قراءة فقط وفق `AGENTS.md` §2.50 |
| المراجع المستقل | `EMP-006` / `code-reviewer` (قراءة فقط) وفق `AGENTS.md` §2.50 |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | تقرير مراجعة مستقل (بلا ملفات كود) — يُسجَّل مخرجه في هذه البطاقة §11 عند وروده |

## 1. الهدف / المشكلة
مراجعة مستقلة لدلتا commit `7047293` بعد TASK-072: (أ) توحيد إطار النافذة وتوسيط عمود المحتوى وفق قانون `AGENTS.md` §2.49، و(ب) الخيار 1 + إصلاح Helpers التقارير (بعد التقاط عيب صنف Helpers التقارير — `RULE-N251` — الذي أُبلغ به في مراجعة TASK-072). المطلوب حكم مستقل: 0 Blocker / 0 Major، والتحقق أن الدلتا لم تمس ملفات خارج النطاق.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.49 (`RULE-N247`…`RULE-N249`) · §2.50 (`RULE-N250`…`RULE-N252`) · §2.51/المراجعة التفاضلية
  - `.opencode/agents/code-reviewer.md`
  - `docs/team/REVIEW-CHECKLIST.md`
  - `docs/team/WORKFLOW.md`
  - `docs/TASKS/TASK-072-window-chrome-centered-content.md`
- **النطاق المغلق للمراجعة (بعد commit `7047293`):**
  - `SalesSystem/SalesSystem.Desktop/Helpers/WindowLayoutOptions.cs`
  - `SalesSystem/SalesSystem.Desktop/Helpers/WindowLayoutHelper.cs`
  - `SalesSystem/SalesSystem.Desktop/Helpers/GreenThemeHelper.cs` (نداء واحد داخل `Apply(Form)`)
  - `SalesSystem/SalesSystem.Desktop/Helpers/ReportUiStandardizer.cs`
  - `SalesSystem/SalesSystem.Desktop/Helpers/ReportNavigationHelper.cs`
  - عينة/فحص آلي لـ**70 مصمماً** في commit `7047293` (و**72/72** محلياً)
- **المستبعد صراحةً — Gate B مؤجل (خارج المراجعة ولا يُحكم فيه):**
  - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPOS.Designer.cs` (`TASK-069`/`TASK-070`)
  - `SalesSystem/SalesSystem.Desktop/Screens/**/frmImportOpeningStockExcel.Designer.cs` + `frmImportOpeningStockExcel.resx` (`TASK-071`)
  - `docs/TASKS/INDEX.md` (صفوف مختلطة بمهام أخرى — يُترك مؤقتاً)
  - بقية ملفات المهام الأخرى خارج النطاق

> أي ملف خارج القائمة المغلقة أعلاه **ممنوع**.

## 3. نطاق العمل
- مراجعة كود Helpers التقارير (`ReportUiStandardizer` · `ReportNavigationHelper`) بعد إصلاح عيب صنف العناصر داخل `pnlContent` (`RULE-N251`).
- مراجعة `WindowLayoutOptions`/`WindowLayoutHelper` وسطر `GreenThemeHelper.Apply(Form)` الواحد.
- التحقق من عدّ المصمّات: 70/72 على `7047293` مقابل 72/72 محلياً؛ وتحديد الفرق بدقة.
- التحقق أن الدلتا لا تحوي ملفات خارج القائمة المغلقة، وتوثيق الحكم في §11.
> لا تعديل كود ولا إصلاحات جانبية ولا لمس `INDEX.md`.

## 4. مخرج العمل المطلوب (المسار)
- حكم مراجعة مستقل (تقرير `EMP-006` — قراءة فقط) يُسجَّل في هذه البطاقة §11.
- بطاقة `docs/TASKS/TASK-073-review-window-layout-delta.md` (هذه) شاملة: النطاق · المعايير · سجل الحالة · سجل التسليم.

## 5. خارج النطاق صراحةً (ممنوع)
- أي تعديل كود (`SalesSystem/**`) — المراجعة قراءة فقط.
- `frmPOS.Designer.cs` و`frmImportOpeningStockExcel.Designer.cs`/`.resx` و`docs/TASKS/INDEX.md` (مستبعدة — Gate B مؤجل).
- `SalesSystem.DataAccess/Migrations/**` — ممنوع على الوكلاء (`RULE-N216`).
- الاختبارات الآلية والتطبيق (`RULE-N115`/`RULE-N117`).
- `git add`/`commit`/`push` — لا commit/push في هذه المهمة (`RULE-N232`).
- أي ملف غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [ ] حكم المراجعة المستقل: **0 Blocker / 0 Major** في النطاق المغلق (§2).
- [ ] **بناء 0 Errors** و**≤ 91 Warning** (بالأمر المسجَّل عند التحقق).
- [ ] **الأعداد مطابقة:** 72/72 محلياً و70/72 في commit `7047293` (مع بيان الفرق).
- [ ] **لا مساس** بملفات خارج النطاق المغلق (§2/§5) — بما فيها `frmPOS` و`frmImportOpeningStockExcel` و`INDEX.md`.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق ولا ترحيلات ولا commit/push.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — المراجعة نفسها من `code-reviewer` (قراءة فقط) وفق `AGENTS.md` §2.50 |
| هل المهمة حساسة؟ | عادي — مراجعة قراءة فقط + توثيق |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اعتماد المخرج/القرار النهائي للمالك |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اعتماد المالك لإغلاق البطاقة |
| هل يُسمح بأمر shell؟ | لا — المراجعة قراءة فقط وتوثيق (أي بناء يطلبه المالك/المسؤول) |
| هل يُسمح بـcommit/push؟ | **لا** — بلا commit/push في هذه المهمة (`RULE-N232`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> لا قرار مالك مسجَّل بعد في هذه البطاقة (بانتظار اعتماد المخرج).

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `NEEDS_REVIEW` | EMP-008 | إنشاء بطاقة توثيق المراجعة المستقلة لدلتا `7047293` بعد TASK-072 (`AGENTS.md` §2.49/§2.50) |
| 2026-12-23 | `NEEDS_REVIEW` | `CHANGES_REQUESTED` ثم `NEEDS_REVIEW` | EMP-008 | **الجولة 1:** مراجعة مستقلة أولى (`EMP-006`) ⇒ **0 Blocker / 1 Major / 3 Minor** · أُصلح الـMajor + تحصينات (`ReportUiStandardizer.Apply` يمرّر `Form` إلى `GreenThemeHelper.Apply(Form)` · تحصين `BuildReportShell` · `navHost` داخل `pnlContent` · تصحيح استشهادات §2.49) · بناء **0 Errors / 91 Warning** ⇒ **أُرسلت إعادة مراجعة تفاضلية** · Minor التوثيقي #3/#4 يُعالج الآن في هذه البطاقة |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | الجولة 1 — مراجعة مستقلة أولى | `EMP-006` (`code-reviewer`) | **0 Blocker / 1 Major / 3 Minor** | تفاصيل الحكم في §13 (الجولة 1) — الـMajor: `ReportUiStandardizer.Apply` لا يمرّر `Form` إلى `GreenThemeHelper.Apply(Form)` |
| 2026-12-23 | الجولة 1 — إصلاح الـMajor والتحصينات | الوكيل/المدير (`EMP-004`/`EMP-001`) | ✅ أُصلح | تمرير `Form` إلى `GreenThemeHelper.Apply(Form)` من `ReportUiStandardizer.Apply` · تحصين `BuildReportShell` · `navHost` داخل `pnlContent` · تصحيح استشهادات §2.49 · بناء **0 Errors / 91 Warning** |
| 2026-12-23 | الجولة 1 — إعادة مراجعة تفاضلية | `EMP-006` (`code-reviewer`) | ⏳ أُرسلت | وفق `RULE-N250` (تفاضلية: ما تغيّر بعد الإصلاح فقط + فحص آلي للصنف — `RULE-N251`/`RULE-N252`) |
| — | Minor التوثيقي #3/#4 | EMP-008 | 🔄 يُعالج الآن | تصحيح الاستشهاد/التوثيق في هذه البطاقة (بلا تعديل كود) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | **الجولة 1 (مراجعة مستقلة أولى): 0 Blocker / 1 Major / 3 Minor** · ثم أُصلح الـ**Major**: تمرير `Form` إلى `GreenThemeHelper.Apply(Form)` من `ReportUiStandardizer.Apply` · **تحصين `BuildReportShell`** · **`navHost` داخل `pnlContent`** · **تصحيح استشهادات §2.49** · بناء **0 Errors / 91 Warning** ⇒ **أُرسلت إعادة مراجعة تفاضلية** (`RULE-N250`/`RULE-N251`) · Minor التوثيقي #3/#4 يُعالج الآن |
| الملفات المتغيرة | لا تعديل كود في هذه البطاقة (توثيق فقط) — الإصلاحات جرت في نطاق الدلتا المذكور §2 (منها `ReportUiStandardizer.cs` · `ReportNavigationHelper.cs` · `GreenThemeHelper.cs` · `WindowLayoutHelper.cs`/`WindowLayoutOptions.cs`) |
| ما تم التحقق منه (بالأمر/المخرج) | حكم المراجعة المستقلة الأولى (تفاصيله في §13) · بناء بعد الإصلاح: **0 Errors / 91 Warning** (بالأمر المسجَّل في `TASK-072` §10/§11) · إعادة المراجعة أُرسلت لـ`EMP-006` |
| ما لم يُتحقق منه | **إعادة المراجعة التفاضلية** لم ترد بعد · اعتماد المالك النهائي · Gate B للمستبعدين المؤجّلين |
| المخاطر / العوائق المفتوحة | مستبعد صراحةً (Gate B مؤجل): `frmPOS.Designer.cs` (TASK-069/070) · `frmImportOpeningStockExcel.Designer.cs` + `.resx` (TASK-071) · `docs/TASKS/INDEX.md` (صفوف مختلطة) · **Minor التوثيقي #3/#4** قيد المعالجة (توثيقي بلا كود) |
| رابط/مرجع تقرير QA (إن وُجد) | تقرير `EMP-006` للجولة 1 (0B/1M/3m) + طلب إعادة مراجعة تفاضلية — ملخّصه في §13 |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (`TASK-073`) |

## 12. ملاحظات وروابط
- المرجع: commit `7047293` · `TASK-072` (`docs/TASKS/TASK-072-window-chrome-centered-content.md`) · `AGENTS.md` §2.49/§2.50 · `.opencode/agents/code-reviewer.md` · `docs/team/REVIEW-CHECKLIST.md` · `docs/team/WORKFLOW.md`.
- بطاقات ذات صلة: `TASK-069` · `TASK-070` · `TASK-071` · `TASK-072` (Gate B مؤجل — خارج هذه المراجعة).

## 13. سجل الجولات (Round Log)
| الجولة | التاريخ | الفاعل | الحكم / الإجراء | الأدلة |
|---|---|---|---|---|
| **الجولة 1 — مراجعة مستقلة أولى** | 2026-12-23 | `EMP-006` (`code-reviewer`) | **0 Blocker / 1 Major / 3 Minor** — الـMajor: `ReportUiStandardizer.Apply` لا يمرّر `Form` إلى `GreenThemeHelper.Apply(Form)` (فلا يُطبَّق `WindowLayoutHelper.Apply(form)` على مسار شاشات التقارير) | تقرير `EMP-006` (قراءة فقط) — النطاق المغلق في §2 |
| **الجولة 1 — إصلاح الـMajor والتحصينات** | 2026-12-23 | الوكيل/المدير (`EMP-004`/`EMP-001`) | ✅ تمرير `Form` إلى `GreenThemeHelper.Apply(Form)` من `ReportUiStandardizer.Apply` · ✅ تحصين `BuildReportShell` · ✅ `navHost` داخل `pnlContent` · ✅ تصحيح استشهادات §2.49 · بناء **0 Errors / 91 Warning** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=…\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ 0 Error(s) / 91 Warning(s) |
| **الجولة 1 — إعادة مراجعة تفاضلية** | 2026-12-23 | `EMP-006` (`code-reviewer`) | ⏳ **أُرسلت** — تفاضلية على ما تغيّر فقط + فحص آلي لصنف Helpers التقارير (`RULE-N250`/`RULE-N251`/`RULE-N252`) | — (بانتظار الحكم) |
| **Minor التوثيقي #3/#4** | 2026-12-23 | `EMP-008` | 🔄 **يُعالج الآن** — توثيقي في هذه البطاقة (بلا كود) | هذا الملف (§9/§10/§11/§13) |

> **ملاحظة نطاق:** لا `commit`/`push` في هذه المهمة (`RULE-N232`) — و`frmPOS.Designer.cs` و`frmImportOpeningStockExcel.Designer.cs`/`.resx` و`docs/TASKS/INDEX.md` مستبعدة (Gate B مؤجل).
