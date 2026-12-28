# TASK-091 — G9 — تدقيق وضبط التقارير التحليلية والمالية الثمانية + تحقق E2E وبوابة الإصدار (`REL-001`)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-091` |
| العنوان | G9 — التقارير التحليلية والمالية وجاهزية الإصدار: تدقيق/ضبط التقارير الثمانية بمحاكاة (Stage A) + `TC-G9-001` + `TC-G9-002` + بوابة `REL-001` |
| الحالة الحالية | `IN_PROGRESS` — المرحلة (أ) مُنجَزة · المرحلة (ب) مُنجَزة (تدقيق التقارير الثمانية + 4 تقارير معدَّلة · `PASS WITH NOTES` 0B/0M/6m) · المتبقي: المرحلة (ج) + (د) + قرارا المالك |
| الحالة القديمة المقابلة | `in-progress` |
| الحالة السابقة | `OPEN` |
| الأولوية | عالية — آخر وحدة في خطة `G1`…`G9` قبل بوابة الإصدار `REL-001` |
| الحساسية | **حساس** — تقارير مالية/تحليلية (`RULE-N218`: المال والتقارير المالية ترفع الضوابط) · مراجعة مستقلة إلزامية + موافقة مالك مكتوبة |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-004` (`ui-agent` / desktop-developer) لكل شريحة تقرير — وكيل منفِّذ واحد للقائمة المغلقة كاملة (`RULE-N265`) · وكل تقرير شريحة مستقلة بوكيل مستقل (`RULE-N156`) · المرحلة (أ) `TASK-090` ببطاقته المستقلة |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) + `mock-qa` عند مساس المحاكاة |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-28 |
| آخر تحديث | 2026-12-28 |
| مسار المخرج | هذه البطاقة `docs/TASKS/TASK-091-g9-reports-analytical-financial-release.md` + صف `TASK-091` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md` — والتنفيذ لاحقاً: التقارير الثمانية في `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/**` + تقارير الفحص/الاختبار في `docs/reports/**` (و`docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/` يملكها وكيلها — لا تُكتب من EMP-008) |
| مسار التشغيل | **شات مستقل Brief-First لكل مرحلة/شريحة تقرير** (`RULE-N239` · `RULE-N241`) — Plan → تنفيذ/تدقيق → بناء 0 Errors → مراجعة مستقلة → اختبار المالك اليدوي — بلا تداخل ملفات (`RULE-N158`/`N159`) |

> **حالة الطلب:** **`IN_PROGRESS`** — المرحلة (أ) `TASK-090` مُنجَزة (`awaiting-owner` — اختبار المالك اليدوي فقط · لا يوقف G9) · والمرحلة (ب) تدقيق/ضبط التقارير الثمانية **مُنجَزة** (8 وكلاء مستقلين · 4 تقارير نظيفة 10/10 · 4 معدَّلة · المراجعة المستقلة `PASS WITH NOTES` 0B/0M/6m · الكومِت `3a54bc6`) — **المتبقي:** المرحلة (ج) `TC-G9-001` · المرحلة (د) `TC-G9-002` + بوابة `REL-001` + قرارا المالك في العيبين Major — التفصيل في §10 و§11 و§12 و§14.

## 1. الهدف / المشكلة

**المصدر:** خطة `G8/G9` المعتمدة من المالك (2026-12-28) — المرحلة 2: تهيئة الدخول إلى `G9` (التقارير التحليلية والمالية وجاهزية الإصدار) بعد إغلاق `G8` (`Owner Approved` · اختبار المالك اليدوي ✅ 2026-12-28 «قمت بالاختبار اليدوي، كل شيء تمام» · كومِت الإغلاق `01a8d6b` · `master @ 01a8d6b`).

**نطاق `G9` المعلن في بطاقة الشريحة `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/SLICE-CARD.md`:**
- التقارير التحليلية والمالية (`TC-G9-001`: تطابق التقارير المالية والتحليلية مع العمليات الفعلية لـ`G4`–`G8`).
- الانحدار الشامل وبوابة الإصدار (`TC-G9-002` + `REL-001-MVP.md`).

**القياس الفعلي (بالأمر — `RULE-N195`):** التقارير الثمانية المذكورة في بطاقة الشريحة **موجودة كلها** بملفاتها الثلاثة (`.cs` + `.Designer.cs` + `.resx`) تحت `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/`:

| # | التقرير | المسار | الملفات |
|---|---|---|---|
| 1 | `frmAccountStatementReport` | `Financial/` | 3/3 ✅ |
| 2 | `frmCashFlowReport` | `Financial/` | 3/3 ✅ |
| 3 | `frmIncomeStatementReport` | `Financial/` | 3/3 ✅ |
| 4 | `frmProfitByCustomerReport` | `Sales/` | 3/3 ✅ |
| 5 | `frmSalesByCategoryReport` | `Sales/` | 3/3 ✅ |
| 6 | `frmSalesByCustomerReport` | `Sales/` | 3/3 ✅ |
| 7 | `frmSalesByProductReport` | `Sales/` | 3/3 ✅ |
| 8 | `frmPurchasesByProductReport` | `Purchases/` | 3/3 ✅ |

⇒ لذلك **`G9` = تدقيق/ضبط/تحقق وربط محاكاة** (لا بناء من الصفر إلا إن ظهر نقص بالقياس).
**⚠️ فرق في الحصر:** بطاقة الشريحة تقول «10 تقارير متبقية» وقائمتها تسرد **8** — **الحصر النهائي يُثبت بالأمر عند البدء** (`RULE-N195` · يُسجَّل الفرق في §13 وفي تقرير EMP-008/EMP-001، ولا تُخترع أرقام).

**الترتيب المعتمد من المالك:**
1. `TASK-090` (استخراج الدوال المكرّرة من `Controls/*` إلى `Helpers/` — الـMajor المؤجَّل من مراجعة `TASK-089`) **أولاً** — قبل تقارير G9 أو بالتوازي؛ ملفاته (`Controls/*` + `Helpers/`) لا تتقاطع مع `Reports/**` (`RULE-N158`/`N159`).
2. ثم تقارير `G9` بمحاكاة (`Stage A`).
3. أي عيب يمسّ `BLL`/`DTO` ⇒ **Stage B بموافقة مالك مكتوبة** (`RULE-N166`) — لا تُلمس طبقات الباك-إند بلا ذلك.
4. **الوضع الحقيقي لـ`G8`/`G9` يبقى بانتظار ترحيل المالك** (`CashReversals` + 6 أعمدة `NULL` — `RULE-N216`) — يُصرَّح بذلك في كل تسليم ولا تُوصف ميزة معتمدة على ترحيل بأنها «جاهزة للوضع الحقيقي» (`RULE-N196`).

**لماذا الآن:** `G8` مغلقة ومشهودة باختبار المالك؛ و`TASK-090` انفكّ حجزه؛ و`G9` آخر وحدة قبل بوابة الإصدار `REL-001`.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- **المدخلات/المراجع (قراءة فقط):**
  - `AGENTS.md` — `RULE-N121` (تقارير قراءة فقط: `ReportUiStandardizer` + `ReportNavigationHelper` + `IExportableReport`/تصدير Excel صفوفاً) · `RULE-N254` (§2.51 عمود «الرقم» = `Id` الحقيقي) · `RULE-N169`…`N172` (المكان الواحد · سقف التكرار) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N165`/`N166` (Stage A/B وموافقة مكتوبة) · `RULE-N216` (الترحيلات للمالك وحده) · `RULE-N218` (الخطر يعلو على الحجم — التقارير المالية حساسة) · `RULE-N265`/`N266`/`N267` (وكيل منفِّذ واحد يبني بنفسه · القراءة الاقتصادية · إبلاغ الملاحظات) · `RULE-N239`…`N242` (شات مستقل Brief-First · Plan → Pilot → تعميم) · `RULE-N253` (رؤوس أقلام الخطة) · `RULE-N195`/`N196` (القياس والدليل).
  - `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` (سياسة الاختبارات الآلية/اليدوية والجودة) · `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md` (`L-20` تعريب رؤوس الأعمدة).
  - `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/SLICE-CARD.md` (بطاقة شريحة G9 — مصدر النطاق و`TC-G9-*` و`REL-001`) — **قراءة فقط، يملكها وكيلها**.
  - `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/ROLES-REGISTER.md`.
  - بطاقات ذات صلة: `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` (المرحلة أ) · `docs/TASKS/TASK-088-new-details-reports.md` (تقارير G8 الجديدة — مرجع الشكل) · `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md`.
- **الملفات المرشَّحة للتنفيذ عند البدء (تُثبَّت في بطاقة توجيه كل شريحة):**
  - **التقارير الثمانية (تُدقَّق/تُضبط — `.cs` + `.Designer.cs` + `.resx` عند اللزوم):**
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Financial/frmAccountStatementReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Financial/frmCashFlowReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Financial/frmIncomeStatementReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmProfitByCustomerReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmSalesByCategoryReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmSalesByCustomerReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmSalesByProductReport.{cs,Designer.cs,resx}`
    - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Purchases/frmPurchasesByProductReport.{cs,Designer.cs,resx}`
  - **Helpers المشتركة (إن ظهر عيب نمط مشترك — `RULE-N251`):** `SalesSystem/SalesSystem.Desktop/Helpers/ReportUiStandardizer.cs` · `ReportNavigationHelper.cs` · `ExportHelper.cs` — بشرط موافقة/بطاقة توجيه (نفس نمط `TASK-072`).
  - **المرحلة (أ) `TASK-090`:** ملفاتها المغلقة في بطاقتها المستقلة `TASK-090-single-home-payment-thirdparty-bindings.md` (تُستهلك ولا تُكرَّر هنا).
  - **التوثيق (يملكها EMP-008):** `docs/TASKS/TASK-091-g9-reports-analytical-financial-release.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · تقارير `docs/reports/**` عند وجودها.

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§10) قبل التنفيذ.
> **ملاحظة ملكية:** `docs/QUALITY/**` (بما فيه `MODULES/G9-REPORTS-AND-RELEASE/*` و`REL-001-MVP.md` و`ISSUES-REGISTER.md` و`TESTS-REGISTER.md`) **يملكها وكيل آخر — لا يكتب فيها EMP-008 ولا الوكلاء المنفِّذون**؛ تُسجَّل النتائج في `docs/TASKS/**`/`docs/reports/**` ويُبلَّغ صاحبها.

## 3. نطاق العمل

العمل مقسَّم إلى أربع مراحل متسلسلة — **كل مرحلة شريحة مستقلة ببطاقة توجيه ورؤوس أقلام (`RULE-N228` · `RULE-N253`)**:

### المرحلة (أ) — `TASK-090` أولاً (الاعتمادية)
- تنفيذ `TASK-090` (استخراج `BindPaymentMethods`/`SelectPaymentMethod`/`GetSelectedPaymentMethod` و`BindThirdPartyOptions`/`SetThirdPartySelection`/`TryGetSelectedId` إلى بيوتها الواحدة في `Helpers/` وتحويل العناصر الأربعة للاستهلاك) — **ببطاقته المستقلة** (`TASK-090-single-home-payment-thirdparty-bindings.md`). لا يُكرَّر نطاقه هنا.
- **لا تبدأ المرحلة (ب) قبل إغلاق `TASK-090`** (أو بموازاة معتمدة صراحةً من EMP-001 — ملفاته لا تتقاطع مع `Reports/**` — `RULE-N158`/`N159`).

### المرحلة (ب) — تدقيق/ضبط التقارير الثمانية بمحاكاة (`Stage A`)
- **كل تقرير = شريحة/وكيل مستقل** (`RULE-N156` — لا يُجمَع تقريران في وكيل واحد؛ ويجوز للتقارير الصغيرة/المتشابهة دفعة ≤ 4 عند ثبات التماثل الحرفي بموافقة EMP-001 — `RULE-N157`).
- لكل تقرير قائمة تحقق آمرة (`grep`/قراءة مقاطع — `RULE-N266`):
  - **`RULE-N121`:** `ReportUiStandardizer.ApplyForm(this)` + `ReportNavigationHelper.Attach(this, _serviceProvider)` كآخر سطرين في المُنشئ · تصدير Excel عبر `IExportableReport` (حارس تصدير: لا تصدير بلا صفوف — لا رؤوس فقط) · صفحة واحدة لكل تقرير `frm*Report` مستقلة مسجَّلة في DI وتُفتح من قائمة واحدة (`RULE-N70`…`N78`).
  - **`RULE-N254` (§2.51):** عمود «الرقم» = المفتاح الأساسي الحقيقي (`Id`/`ProductId`/`CustomerId`… من البيانات) — صفر `e.RowIndex + 1` · `LineNo = i + 1` · `RowNum = ++rowNumber` · أي ترقيم وهمي · ولا إخفاء لمفاتيح التقارير.
  - **`L-20`:** تعريب كل رؤوس أعمدة `DataGridView` (لا عنوان إنجليزي ناتج عن ربط `DataTable` — `Id`/`Name`/`Phone`… تُضبط `HeaderText`/`Caption` بالعربية).
  - **التنسيق:** المبالغ `N2` والكميات `N3` عبر `clsFormat` (`RULE-N001`/`N002`) · لا لون/خط/اختصار مكرر داخل الشاشة (`RULE-N112`/`N169`…`N172`).
  - **صفر `ex.Message` للمستخدم** (`RULE-N29` · `clsDialogs` وحده للرسائل — صفر `MessageBox.Show`).
  - **المحاكاة:** ربط التقرير ببيانات المحاكاة الصحيحة (`MockReportDesktopService*`/`MockData`) والتحقق أن الأرقام تعكس عمليات `G4`–`G8` — **README/المكبدات لا تُعدَّل افتراضياً** (`RULE-N231`) إلا بموافقة/ضرورة موثّقة في بطاقة التوجيه.
  - **البناء الأخضر:** `0 Errors` (الوكيل المنفِّذ يبني بنفسه ويُصلح أخطاء ترجمته — `RULE-N265`).
- **قاعدة العيب النمطي:** أي عيب مشترك يُكتشف في أكثر من تقرير ⇒ يُصلَح في بيته الواحد (`ReportUiStandardizer`/`ReportNavigationHelper`/`ExportHelper`) ثم يُتحقق من كل المستهلكين ككتلة (`RULE-N251` · `RULE-N250` التفاضلية).
- **أي عيب يمسّ `BLL`/`DTO`/`Direct*`:** **لا يُلمس في Stage A** — يُسجَّل ويُرفع للمالك لطلب **Stage B بموافقة مكتوبة** (`RULE-N166`).

### المرحلة (ج) — `TC-G9-001` (تطابق التقارير مع العمليات)
- إثبات تطابق التقارير المالية والتحليلية الثمانية مع العمليات الفعلية لـ`G4`–`G8` (بيانات المحاكاة) — سيناريو اختبار موثَّق (الشاشة · الخطوة · النتيجة المتوقعة) + أرقام مطابقة من بيانات المحاكاة · يُسجَّل «لم يُنفَّذ — بانتظار المالك» حتى اختباره يدوياً.

### المرحلة (د) — `TC-G9-002` + بوابة `REL-001`
- **`TC-G9-002`:** Regression شامل على المسارات الحرجة قبل `REL-001` (قائمة عربية مجمعة عبر الوحدات المعتمدة `G1`–`G9`).
- **بوابة `REL-001`:** `0 Blocker · 0 Major` مفتوح · بناء نهائي `--no-incremental` **0 Errors** · اختبارات آلية ناجحة · `local == origin` (بعد الرفع) · موافقة المالك في `REL-001-MVP.md` (يملكه وكيل `docs/QUALITY`).
- **التصريح الإلزامي:** الوضع الحقيقي لـ`G8`/`G9` (والوحدات التي سبق اعتمادها على المحاكاة) **بانتظار ترحيل المالك** (`CashReversals` + 6 أعمدة `NULL` — `RULE-N216`) — لا تُعلن «جاهزة للوضع الحقيقي» (`RULE-N196`).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة خارج ما يثبته التدقيق. **السلوك المالي لا يتغير بلا موافقة مكتوبة.**

## 4. مخرج العمل المطلوب (المسار)

- **المرحلة الأولى (هذه البطاقة — منجزة):** `docs/TASKS/TASK-091-g9-reports-analytical-financial-release.md` + صف `TASK-091` في `docs/TASKS/INDEX.md` + مؤشر `docs/TASKS/ACTIVE.md`.
- **المرحلة الثانية (عند البدء — لكل مرحلة/شريحة):** بطاقة التوجيه (`RULE-N228`) + رؤوس أقلام الخطة (`RULE-N253`) ← قياس/تدقيق بالأمر ← إصلاحات داخل القائمة المغلقة ← بناء `0 Errors` + اختبارات آلية ← مراجعة مستقلة (`EMP-006`) ← قائمة اختبار يدوي عربية ← تقرير تسليم + تحديث الصناديق (§14 من هذه البطاقة عند وجود أقسام اختبار مخصّصة).
- **الملفات المرافقة المتوقّعة:** تعديلات `.cs`/`.Designer.cs`/`.resx` للتقارير الثمانية (بحسب ما يثبته التدقيق) + `ReportUiStandardizer`/`ReportNavigationHelper`/`ExportHelper` إن ثبت عيب نمط مشترك.

## 5. خارج النطاق صراحةً (ممنوع)

- **`SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `SalesSystem.DTO/**` · `SalesSystem.DataAccess/Migrations/**`** (`RULE-N216`/`RULE-N198`) — أي مساس بـ`BLL`/`DTO` يتطلب **Stage B بموافقة مالك مكتوبة** (`RULE-N166`) وبطاقة مستقلة.
- **المكبدات (`Services/Mock/**` · `MockData`)** — لا تُعدَّل افتراضياً (`RULE-N231`).
- **`docs/QUALITY/**`** (بما فيه `MODULES/G9-REPORTS-AND-RELEASE/*` و`REL-001-MVP.md` و`ISSUES-REGISTER.md` و`TESTS-REGISTER.md`) — يملكها وكيل آخر.
- **`SalesSystem.Desktop/Controls/**` و`Screens/CashDocuments/**`** — ملكية `TASK-090` (لا تتداخل معه).
- **بقية التقارير غير الثمانية** (تقارير الوحدات الأخرى) — إلا بعيب نمط مشترك يُصلَح في بيته الواحد بموافقة (`RULE-N251`).
- تعديل `AGENTS.md` أو `.opencode/**` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- تشغيل/فتح WinForms (`RULE-N117`) · قاعدة الإنتاج · ترحيلات · `git add/commit/push` بلا موافقة مالك مكتوبة (`RULE-N232`/`RULE-N244`).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [x] صف `TASK-091` مسجَّل في `docs/TASKS/INDEX.md` بعد `TASK-090` بالسكيمة القائمة (`open`) بلا مسّ أي صف آخر (وخاصةً صف `TASK-082`).
- [x] `docs/TASKS/ACTIVE.md` يضبط «المهمة الكبيرة الجارية» إلى `TASK-091` (المسار + `open`) — ومؤشر برنامج الفحص `TASK-082` باقٍ كما هو.
- [x] البطاقة تستوفي حقول `docs/team/TASK-CARD-TEMPLATE.md` (الهدف · المدخلات المغلقة · النطاق · المخرج · خارج النطاق · معايير القبول · المراجعة والموافقة · خطة الاختبار · القرار الحرفي · سجل الحالة).
- [ ] الحصر النهائي للتقارير يُثبَت بالأمر عند البدء — وفرق «10 مقابل 8» مسجَّل (`RULE-N195`/`RULE-N196`). *(المرحلة (ب) دقّقت التقارير الثمانية فعلياً (24/24)؛ فرق «10 مقابل 8» ما زال مسجَّلاً في §13 — لم يُوسَم.)*
- [x] المرحلة (أ): `TASK-090` مغلقة قبل بدء المرحلة (ب) (أو موازاة معتمدة صراحةً من EMP-001 — `RULE-N158`/`N159`). *(مُنجَزة — حالتها `awaiting-owner` · اختبار المالك اليدوي فقط — لا يوقف G9 · `RULE-N269`)*
- [x] المرحلة (ب): لكل تقرير من الثمانية شريحة/وكيل مستقل (`RULE-N156`) مع قائمة تحقق: `RULE-N121` · `RULE-N254` (عمود «الرقم» = `Id` بلا ترقيم وهمي) · `L-20` (رؤوس عربية) · `N2`/`N3` عبر `clsFormat` · صفر `ex.Message` · صفر `MessageBox` خارج `clsDialogs` · تصدير Excel صفوفاً. *(8 وكلاء مستقلين — 4 نظيفة 10/10 · 4 معدَّلة · المراجعة 0B/0M/6m — §14 · **ملاحظة:** اختبار المالك اليدوي بانتظار المالك · والعيبان Major خارج الدلتا بانتظار قرار المالك: `frmProfitByCustomerReport` بلا حساب تكلفة/ربح · `ReportNavigationHelper` غير موجود و`pnlReportNav` 2/30)*
- [ ] بناء `0 Errors` من الوكيل المنفِّذ (`RULE-N265`) + مراجعة مستقلة `code-reviewer` + قائمة اختبار يدوي عربية (`RULE-N116`) + سطر القياس «قراءات: N · بحث: M · بناء: K» (`RULE-N266`). *(البناء **0 Errors** ✅ والمراجعة **PASS WITH NOTES** ✅ · قائمة الاختبار اليدوي العربية النهائية للتقارير الثمانية لم تُرفَق في معطيات هذا التحديث — تنتظر الإعداد/تسجيل اختبار المالك)*
- [ ] المرحلة (ج): `TC-G9-001` موثَّق (الشاشة · الخطوة · النتيجة المتوقعة) ونتيجته «لم يُنفَّذ — بانتظار المالك» حتى اختباره. *(لم تبدأ)*
- [ ] المرحلة (د): `TC-G9-002` Regression شامل + بنود بوابة `REL-001` مستوفاة (`0 Blocker · 0 Major` · بناء نهائي `--no-incremental` · اختبارات آلية · موافقة المالك في `REL-001-MVP.md`). *(لم تبدأ)*
- [x] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة بالأمر/المخرج (`RULE-N196`). *(دلتا `3a54bc6` = 6 ملفات من التقارير الأربعة المعدَّلة داخل القائمة المغلقة · المراجعة `PASS WITH NOTES`)*
- [x] لم تُشغَّل ترحيلات ولا قاعدة إنتاج ولا commit/push (إلا بتفويض مالك مكتوب) — والوضع الحقيقي مُصرَّحٌ بأنه بانتظار ترحيل المالك (`RULE-N216`). *(الكومِتات `3a54bc6` و`e8bf4c3` عبر المدير وفق `RULE-N269`)*

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` (قراءة فقط) بعد كل شريحة تقرير · و`mock-qa` عند مساس المحاكاة |
| هل المهمة حساسة؟ | **نعم** — تقارير مالية/تحليلية (`RULE-N218`: المال/التقارير المالية ترفع الضوابط) + إصدار (`REL-001`) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار المالك اليدوي لكل تقرير + `TC-G9-001` + `TC-G9-002` |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اختبار المالك اليدوي + موافقته النهائية + موافقة `REL-001` |
| هل يُسمح بأمر shell؟ | نعم عند التنفيذ — `dotnet build`/`dotnet test` فقط للوكيل المنفِّذ المخوَّل (`RULE-N265`) |
| هل يُسمح بـcommit/push؟ | لا — لا `commit` ولا `push` بلا سؤال المالك وموافقته (`RULE-N232`/`RULE-N244`) |

## 8. خطة الاختبار (وفق `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`)

| البند | المحتوى الحالي (لحظة التسجيل — لم تبدأ) |
|---|---|
| **Automated Test Plan** | بعد كل شريحة يمسّ كودها: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` → **0 Errors** · و`dotnet test --no-build` على `SalesSystem/SalesSystem.Tests` (المخوَّل: الوكيل المنفِّذ فقط — `RULE-N115`/`RULE-N265`) — خط الأساس آخر قياس مسجَّل: **173/173** (G8 · 2026-12-28) · لا اختبارات آلية جديدة إلا إن نصّت عليها بطاقة الشريحة (`Test Set`). |
| **Automated Test Results** | ⏳ **لم يُنفَّذ** — يُملأ لكل شريحة بالأمر والمخرج (`RULE-N196`)؛ لا ادعاء نجاح بلا مخرج. |
| **Manual Test Plan (Owner)** | قائمة عربية لكل تقرير (الشاشة · الخطوة · النتيجة المتوقعة) تغطي: فتح التقرير من القائمة · التصفية بالتاريخ/الطرف/الصنف · عمود «الرقم» = `Id` الحقيقي · رؤوس الأعمدة عربية · تنسيق `N2`/`N3` · تصدير Excel (صفوف البيانات لا رؤوس فقط) · مطابقة الأرقام مع عمليات `G4`–`G8` (`TC-G9-001`) · Regression شامل (`TC-G9-002`) · بنود `REL-001`. |
| **Owner Test Result** | ⏳ **لم يُنفَّذ — بانتظار المالك** (تسجيل النتيجة الحرفية للمالك بتاريخها عند التنفيذ). |
| **Final Status** | `open` — لم تبدأ (المهمة مسجَّلة فقط) · لا `closed`/`done` بلا اختبار مالك يدوي ✅ + اعتماد رفع/إغلاق مكتوب (`RULE-N232`/`RULE-N262`). |

## 9. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي):** لم يُنقل نصّ حرفي في تكليف التسجيل هذا — **المُثبت:** اعتماد المالك خطة `G8/G9` (2026-12-28) وترتيبها: `TASK-090` أولاً ثم تقارير `G9` بمحاكاة (`Stage A`)، وأي عيب يمسّ `BLL`/`DTO` ⇒ `Stage B` بموافقة مكتوبة، والوضع الحقيقي لـ`G8`/`G9` بانتظار ترحيل المالك (`RULE-N216`). *(يُستكمل الاقتباس الحرفي عند توفّره من EMP-001/المالك.)*
> **نطاق القرار:** فتح `G9` (تقارير + تحقق E2E + بوابة `REL-001`) وتسجيلها `TASK-091` — **تسجيل فقط: لا كود ولا تنفيذ قبل بطاقة التوجيه**.
> **سجّله:** EMP-008 (من رسالة EMP-001 الناقلة)

## 10. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-28 | — | `OPEN` | EMP-008 | إنشاء البطاقة (اعتماد المالك خطة `G8/G9` 2026-12-28 — المرحلة 2) + صف `TASK-091` في `docs/TASKS/INDEX.md` + تحديث `docs/TASKS/ACTIVE.md` |
| 2026-12-28 | `OPEN` | `IN_PROGRESS` | EMP-008 | **المرحلة (أ) (`TASK-090`) مُنجَزة** — الحالة `awaiting-owner` (اختبار المالك اليدوي فقط — لا يوقف G9 · `RULE-N269`) · المراجعة `PASS WITH NOTES` 0B/0M/5m · **المرحلة (ب) — تدقيق التقارير الثمانية مُنجَز** (8 وكلاء مستقلين — `RULE-N156`): **4 نظيفة 10/10 بلا تعديل** (`frmAccountStatementReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `frmPurchasesByProductReport`) + **4 معدَّلة** (`frmCashFlowReport` 3 تعديلات · `frmIncomeStatementReport` تعديل واحد · `frmProfitByCustomerReport` تعديلان · `frmSalesByCategoryReport` تعديلان — الجدول الكامل في §14) · الكومِت `3a54bc6` (`master` — 6 ملفات · `+11/−5`) · `e8bf4c3` = توثيق `TASK-090` + قانون `RULE-N269` (`AGENTS.md §2.58`) · البناء **0 Errors** (102 تحذيراً قائماً) · اختبارات **173/173** · صفر تغيير في أي معادلة مالية · **المراجعة المستقلة للدلتا (`code-reviewer`): `PASS WITH NOTES` — 0 Blocker · 0 Major · 6 Minor** (Security Pass غير مطلوب) · **عيبان Major قائمان خارج الدلتا بانتظار قرار المالك** (① `frmProfitByCustomerReport` — عنوان «الربح حسب العميل» يستدعي `GetSalesByCustomerAsync` بلا تكلفة/ربح · ② `ReportNavigationHelper` غير موجود في المشروع كله (0 مراجع) و`pnlReportNav` معلن في 2/30 مصمّم تقرير — يخالف نصّ `RULE-N78`/`N78a` «31/31») · **المتبقي:** المرحلة (ج) `TC-G9-001` · المرحلة (د) `TC-G9-002` + بوابة `REL-001` · التفصيل: §11 (المراجعة) · §12 (التسليم) · §14 (نتائج المرحلة ب) |
| 2026-12-28 | `IN_PROGRESS` | `IN_PROGRESS` (بلا تغيير) | EMP-008 (من تكليف EMP-001) | **إعداد المرحلة (ج)/(د): قائمتا الفحص اليدوي `TC-G9-001`/`TC-G9-002` جاهزتان** في `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/MANUAL-CHECKLIST.md` (يملؤها `agent-maintainer` — خارج نطاق EMP-008): `TC-G9-001` (تطابق التقارير الثمانية مع عمليات `G4`–`G8`) · `TC-G9-002` (Regression/E2E شامل) · **ويحدّث `TESTS.md`** (**Not Run — بانتظار المالك**) · **`SLICE-CARD.md`** (بوابة الإغلاق: 2 Major `Triaged` `ISS-125`/`ISS-126` بانتظار قرار المالك · 1 Minor `Triaged` `ISS-131` · اختبار المالك لم يُنفَّذ) · **`REL-001-MVP.md`** (بوابة الاعتماد غير مستوفاة: Major‑ان مفتوحان · بناء نهائي `--no-incremental` لم يُنفَّذ · E2E بانتظار المالك · ترحيل المالك معلّق) · **الحالة تبقى `IN_PROGRESS`** — لا إغلاق قبل: قرارَي المالك `ISS-125`/`ISS-126` · اختبار المالك اليدوي (القائمتان) · ترحيل المالك للوضع الحقيقي (`RULE-N216`) · المتبقي في §12 · `ACTIVE.md` بلا تغيير |
|  |  |  |  |  |

## 11. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-28 | المرحلة (أ) — `TASK-090` | `code-reviewer` (`EMP-006`) | `PASS WITH NOTES` — 0B · 0M · 5m | مُنجَزة · الحالة `awaiting-owner` (اختبار المالك اليدوي فقط — لا يوقف G9 · `RULE-N269`) — تفاصيلها في صف `TASK-090` في `docs/TASKS/INDEX.md` |
| 2026-12-28 | المرحلة (ب) — تدقيق التقارير الثمانية (الدلتا) | `code-reviewer` (`EMP-006`) | `PASS WITH NOTES` — 0 Blocker · 0 Major · 6 Minor | داخل الدلتا · Security Pass غير مطلوب · الوكيلان المنفِّذان بنيا ذاتياً (`RULE-N265`): **0 Errors** (102 تحذيراً قائماً) · **173/173** · صفر تغيير في أي معادلة مالية · الكومِت `3a54bc6` · اختبار المالك اليدوي بانتظار المالك |
| — | عيبان Major قائمان **خارج الدلتا** | EMP-008 (يُسجَّلان في `ISSUES-REGISTER` بواسطة `agent-maintainer`) | **بانتظار قرار المالك** | ① `frmProfitByCustomerReport` — عنوان «الربح حسب العميل» يستدعي `GetSalesByCustomerAsync` (DTO بلا تكلفة/ربح؛ الشاشة تعرض ملاحظة صريحة ولا تختلق ربحاً) ⇒ قرار: عقد `ProfitByCustomerDto` بحساب التكلفة/الربح (مرتبط بـ`RULE-N211`) أو إعادة تسمية/دمج مع `frmSalesByCustomerReport` · ② `ReportNavigationHelper` غير موجود في المشروع كله (0 مراجع) و`pnlReportNav` معلن في **2/30** مصمّم تقرير فقط — يخالف نصّ `AGENTS.md` `RULE-N78`/`N78a` «31/31» ⇒ قرار: بناء الـHelper + تعميم أو تصحيح نصّ القاعدة |
| — | Minors مؤجَّلة (تُسجَّل عبر `agent-maintainer`) | EMP-008 | 6 Minor (مؤجَّلة) | CS1998 متبقٍّ في ~6/8 تقارير مدقَّقة (~24 تقريراً) · `result.Error!` في 3 تقارير أخرى · بقاء بيانات الشبكة القديمة عند فشل التحميل · `MaximizeBox/MinimizeBox` غير معلنين في 2/8 مصمّمات مدقَّقة (و7 نماذج تقارير) · تعارض تسمية «رقم المجموعة» (شاشة التصنيفات) مع «رقم التصنيف» (التقرير) · ألوان `frmAccountStatementReport.Designer.cs` بصيغة مختصرة (دَين `PAL-5` قديم — ليس عيباً جديداً) |

## 12. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | **التسجيل (2026-12-28):** بطاقة `docs/TASKS/TASK-091-g9-reports-analytical-financial-release.md` + صف `TASK-091` في `docs/TASKS/INDEX.md` + ضبط «المهمة الكبيرة الجارية» في `docs/TASKS/ACTIVE.md` · **المرحلة (أ):** `TASK-090` مُنجَزة — الحالة `awaiting-owner` (اختبار المالك اليدوي فقط — لا يوقف G9 · `RULE-N269`) · **المرحلة (ب):** تدقيق التقارير الثمانية (8 وكلاء مستقلين — `RULE-N156`): 4 نظيفة 10/10 بلا تعديل · 4 معدَّلة (7 تعديلات على 6 ملفات — `3a54bc6`) — الجدول الكامل في §14 · **إعداد المرحلة (ج)/(د) (2026-12-28):** قائمتا الفحص اليدوي `TC-G9-001`/`TC-G9-002` جاهزتان في `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/MANUAL-CHECKLIST.md` + تحديث `TESTS.md` (`Not Run — بانتظار المالك`) و`SLICE-CARD.md` و`REL-001-MVP.md` (بواسطة `agent-maintainer` — خارج نطاق كتابة EMP-008) · الحالة تبقى `IN_PROGRESS` |
| الملفات المتغيرة | **هذه البطاقة + `docs/TASKS/INDEX.md` + `docs/TASKS/ACTIVE.md`** (EMP-008) · **كود المرحلة (ب) — `3a54bc6` (`master`) — 6 ملفات · `+11/−5`:** `frmCashFlowReport.cs` + `frmCashFlowReport.Designer.cs` · `frmIncomeStatementReport.cs` · `frmProfitByCustomerReport.cs` + `frmProfitByCustomerReport.Designer.cs` · `frmSalesByCategoryReport.cs` · **`e8bf4c3`:** توثيق `TASK-090` + قانون `RULE-N269` (`AGENTS.md §2.58`) |
| ما تم التحقق منه (بالأمر/المخرج) | التسجيل: التقارير الثمانية موجودة 24/24 ملفاً (`glob` تحت `Screens/Reports/Forms/{Financial,Sales,Purchases}/`) · الحصر المقيس: 8 تقارير مُدقَّقة · **المرحلة (ب):** البناء **0 Errors** (102 تحذيراً قائماً) — بناء ذاتي من الوكيلين المنفِّذين (`RULE-N265`) · اختبارات **173/173** · صفر تغيير في أي معادلة مالية · الكومِت `3a54bc6` · المراجعة المستقلة للدلتا `PASS WITH NOTES` 0B/0M/6m |
| ما لم يُتحقق منه | **المتبقي:** اختبار المالك اليدوي للتقارير (`TC-G9-001`/`TC-G9-002` مُعدَّتان في `G9/MANUAL-CHECKLIST.md` · `TESTS.md` = Not Run — بانتظار المالك) · قرارا المالك في العيبين Major (`ISS-125`/`ISS-126` — `Triaged`) · `ISS-131` (Minor `Triaged`) · بناء نهائي `--no-incremental` (لم يُنفَّذ) · ترحيل المالك للوضع الحقيقي (`RULE-N216` — معلّق) · فرق الحصر «10 مقابل 8» ما زال مسجَّلاً في §13 |
| المخاطر / العوائق المفتوحة | عيبان Major قائمان `Triaged` بانتظار قرار المالك (`ISS-125`/`ISS-126` — `frmProfitByCustomerReport` بلا حساب تكلفة/ربح · `ReportNavigationHelper` غير موجود و`pnlReportNav` 2/30) · `ISS-131` (Minor `Triaged`) و6 Minor مؤجَّلة (§11) · الوضع الحقيقي لـ`G8`/`G9` بانتظار ترحيل المالك (`RULE-N216`) · بوابة `REL-001-MVP.md` غير مستوفاة (Major‑ان مفتوحان · بناء نهائي `--no-incremental` لم يُنفَّذ · E2E بانتظار المالك · ترحيل المالك معلّق) — يملكها وكيل `docs/QUALITY` · `TASK-090` `awaiting-owner` |
| رابط/مرجع تقرير QA (إن وُجد) | `code-reviewer` — المرحلة (أ): `PASS WITH NOTES` 0B/0M/5m · المرحلة (ب) الدلتا: `PASS WITH NOTES` 0B/0M/6m |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة — §10 · §11 · §12 · §14 |

## 13. ملاحظات وروابط

- بطاقات ذات صلة: `TASK-090` (المرحلة أ — الاعتمادية الأولى) · `TASK-088` (تقارير `G8` الجديدة — مرجع الشكل) · `TASK-089` (تقسيم الشاشة العامة — أصل `TASK-090`) · `TASK-082` (برنامج الفحص المُجزَّأ — مؤشر `ACTIVE.md` يُحفظ كما هو).
- بطاقة شريحة `G9` (قراءة فقط): `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/SLICE-CARD.md` — `TC-G9-001` · `TC-G9-002` · بوابة `REL-001`.
- قواعد حاكمة: `RULE-N121` · `RULE-N254` · `L-20` · `RULE-N166` · `RULE-N216` · `RULE-N231` · `RULE-N156` · `RULE-N158`/`N159` · `RULE-N169`…`N172` · `RULE-N218` · `RULE-N239`…`N242` · `RULE-N253` · `RULE-N265`/`N266`/`N267` · `RULE-N195`/`N196`.
- **⚠️ ملاحظتان مفتوحتان (تُبلَّغان للمالك/EMP-001 — `RULE-N267`):**
  1. **فرق الحصر:** بطاقة الشريحة تقول «10 تقارير متبقية» بينما تسرد 8 — يُثبَت الحصر بالأمر عند البدء.
  2. الإشارة إلى `docs/QUALITY/MODULES/G9-REPORTS-AND-RELEASE/REL-001-MVP.md` ضمن بوابة الإغلاق — لم يُتحقق من وجود الملف الآن (خارج نطاق EMP-008 ويملكه وكيل `docs/QUALITY`).
- الحجم المقترح: **L** (تقارير متعددة + تحقق E2E + إصدار) · الحساسية: **حساس** (تقارير مالية/إصدار — `RULE-N218`) · الاعتمادية: `TASK-090` (أولاً) ثم G4–G8 المعتمدة.

## 14. نتائج المرحلة (ب) — تدقيق التقارير الثمانية (8 وكلاء مستقلين · `RULE-N156`)

> **الكومِت:** `3a54bc6` (`master`) — 6 ملفات · `+11/−5` · صفر تغيير في أي معادلة مالية · البناء **0 Errors** (102 تحذيراً قائماً) · اختبارات **173/173** · المراجعة المستقلة للدلتا: **`PASS WITH NOTES` — 0 Blocker · 0 Major · 6 Minor** · **اختبار المالك اليدوي: بانتظار المالك** (لا `closed`/`done` بلا اختبار + اعتماد — `RULE-N262`).

| # | التقرير | النتيجة | التعديلات (المقيسة) |
|---|---|---|---|
| 1 | `frmAccountStatementReport` | ✅ نظيف 10/10 | بلا تعديل — (ملاحظة: ألوان مصمّمه بصيغة مختصرة = دَين `PAL-5` قديم — ليس عيباً جديداً) |
| 2 | `frmCashFlowReport` | 🔧 3 تعديلات | `clsDialogs.Error(result.Error ?? "تعذر تحميل تقرير التدفقات النقدية")` · `SelectionMode = FullRowSelect` أُعلن في المصمّم وحُذف المكرر من المُنشئ |
| 3 | `frmIncomeStatementReport` | 🔧 تعديل واحد | `ExportToExcelAsync` → `Task` مع `Task.CompletedTask` (إزالة CS1998) |
| 4 | `frmProfitByCustomerReport` | 🔧 تعديلان | `InvoiceCount` بـ`GridFormatKind.Number` · `MaximizeBox/MinimizeBox = true` في المصمّم |
| 5 | `frmSalesByCategoryReport` | 🔧 تعديلان | عنوان المفتاح «رقم المجموعة» → «رقم التصنيف» · `InvoiceCount` بـ`GridFormatKind.Number` |
| 6 | `frmSalesByCustomerReport` | ✅ نظيف 10/10 | بلا تعديل |
| 7 | `frmSalesByProductReport` | ✅ نظيف 10/10 | بلا تعديل |
| 8 | `frmPurchasesByProductReport` | ✅ نظيف 10/10 | بلا تعديل |

**عيبان Major قائمان خارج الدلتا — بانتظار قرار المالك (يُسجَّلان في `ISSUES-REGISTER` بواسطة `agent-maintainer`):**
1. **`frmProfitByCustomerReport`** — العنوان «الربح حسب العميل» لكنه يستدعي `GetSalesByCustomerAsync` (DTO بلا تكلفة/ربح؛ الواجهة لا تعرض دالة ربح حسب العميل؛ الشاشة تعرض ملاحظة صريحة ولا تختلق ربحاً) — القرار المطلوب: عقد `ProfitByCustomerDto` بحساب التكلفة/الربح (مرتبط بـ`RULE-N211`) أو إعادة تسمية/دمج مع `frmSalesByCustomerReport`.
2. **`ReportNavigationHelper`** غير موجود في المشروع كله (0 مراجع) و`pnlReportNav` معلن في **2/30** مصمّم تقرير فقط — يخالف نصّ `AGENTS.md` `RULE-N78`/`N78a` الذي يقول «31/31» — القرار المطلوب: بناء الـHelper + تعميم أو تصحيح نصّ القاعدة.

**Minors مؤجَّلة (تُسجَّل عبر `agent-maintainer`):** CS1998 متبقٍّ في ~6/8 تقارير مدقَّقة (~24 تقريراً) · `result.Error!` في 3 تقارير أخرى · بقاء بيانات الشبكة القديمة عند فشل التحميل · `MaximizeBox/MinimizeBox` غير معلنين في 2/8 مصمّمات مدقَّقة (و7 نماذج تقارير) · تعارض تسمية «رقم المجموعة» (شاشة التصنيفات) مع «رقم التصنيف» (التقرير) · ألوان `frmAccountStatementReport.Designer.cs` بصيغة مختصرة (دَين `PAL-5` قديم).

**المتبقي:** المرحلة (ج) `TC-G9-001` (تطابق التقارير مع عمليات `G4`–`G8` — توثيق سيناريو ونتائج) · المرحلة (د) `TC-G9-002` (Regression شامل) + بوابة `REL-001` + قرارا المالك أعلاه.
