# TASK-093 · S09-G9 (`REPORTS-AND-RELEASE`) — فحص الكود الحقيقي + موجة الإصلاح النهائية قبل اختبار المالك

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S09-G9` — `G9-REPORTS-AND-RELEASE` (**الشريحة الأخيرة**) |
| النوع | فحص كود (قراءة فقط) + موجات إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — اعتماد المالك نتيجة اختبار G9 ✅ (2026-12-28) — نصّه الحرفي «انتهيت الان» — لم تُسجَّل نتيجة بند-ببند (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (8 تقارير G9 + خدماتها — حسب التكليف · مُبلَّغ)

- **التقارير المالية (3):** `frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport`.
- **التقارير التحليلية (5):** `frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `frmPurchasesByProductReport`.
- **الخدمات/البيوت:** `FinancialReportService` · `SalesReportService` · `PurchaseReportService` · `PartyBalanceCalculator` · `IFinancialReportService` · `IProfitByCustomerReportDesktopService` · `DirectFinancialReportService`.
- **المكبدات (تحقق):** `MockInvoiceMath` · `MockProfitByCustomerReportDesktopService` · `MockSalesReportDesktopService` · `MockFinancialReportDesktopService` · `MockReportDesktopService` · `MockPurchaseReportDesktopService`.
- **مرجع الإصدار المُدقَّق (قراءة فقط):** `docs/QUALITY/RELEASES/REL-001-MVP.md`.
- **خارج النطاق:** أي كود · `docs/QUALITY/**` · `INDEX`/`ACTIVE` · `git` (في جلسة EMP-008).

## 2. الفحص — 5 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | التقارير المالية الثلاثة (واجهة) | `FAIL` | **1** | 1 | 9 |
| B | التقارير التحليلية الخمسة (واجهة) | `FAIL` | 0 | 1 | 4 |
| C | باك-إند التقارير المالية | `PASS WITH NOTES` | 0 | 0 | 6 |
| D | باك-إند التقارير التحليلية | `PASS WITH NOTES` | 0 | 1 | 3 |
| E | المكبدات + DI + المسح الشامل + الأمان + `REL-001` | `PASS WITH NOTES` | 0 | 0 | 4 |
| **الإجمالي** | | | **1** | **3** | **26** |

- **الأمان `0/0/0`** (الفحص E مُشغَّل · البقية غير منطبقة).
- **DI:** 5/5 عقود بالفرعين + 8/8 شاشات + 8/8 في قائمة `frmMain`.
- **`RULE-N254`:** 6/8 بـ`ShowKeyColumn` (والاثنان التحليليان صفوف إجمالية بلا كيان — استثناء موثَّق) · **`RULE-N179`: 0** · **`RULE-N193`: 0** (تقارير معفاة) · `.Date` عبر `ReportDateRange` · `decimal` فقط · `MessageBox`/`ex.Message` = 0.
- **أهم الـBlocker:** `frmCashFlowReport.cs:134-142` يبني سطور الشبكة كـ`List<object>` من أنواع مجهولة ⇒ **لا أعمدة ولا صفوف** (الشبكة فارغة).
- **تصحيح مقدمات:** `ReportService.cs`/`ReportRepository.cs` لا يحملان دوال G9 (المالية في `FinancialReportService` عبر `CashMovementCalculator`/`PartyBalanceCalculator` · التحليلية في `SalesReportService`/`PurchaseReportService`).
- **`ISS-127`…`ISS-130` تبقى `Deferred`** (قرار مالك سابق — لم تُمسّ).

## 3. قرارات المالك

- **لم يُطرح سؤال مالك جديد في G9** — كل العيوب إصلاحات اتساق/قاعدة.
- **القرارات السابقة السارية:** `ISS-127…130` مؤجَّلة · `ISS-125`/`ISS-126`/`ISS-131` مغلقة.

## 4. موجات الإصلاح (تعديل فقط `RULE-N270` · مُبلَّغة)

| الموجة | الوكيل | أهم إصلاح |
|---|---|---|
| `G9-F1` | (باك-إند التقارير) | `GetSalesByCategoryAsync`: إزالة `Include(Product).ThenInclude(ProductCategory)` المفلتر وقراءة `Products`/`ProductCategories` بـ`ignoreQueryFilters: true` والتجميع بالـ`CategoryId` الحقيقي (حتى لا تسقط أصناف/تصنيفات معطَّلة إلى «غير مصنف») · `FinancialRounding.Money` لمجموعي التصنيف · قراءة `ProductUnits`/`Units` المطلوبة فقط (`SalesReportService` + `PurchaseReportService`) · فرعا `LogInformation` ثابتان في `FinancialReportService` · حدّ أعلى `<= to` في استعلامات كشف الحساب (`PartyBalanceCalculator` للعميل والمورد) · نص احتياطي عربي في `DirectFinancialReportService` عند `Error` فارغ · تحديث تعليقَي XML (`IFinancialReportService` · `IProfitByCustomerReportDesktopService` → Stage B). |
| `G9-F1-إصلاح` | (إصلاح بناء CS0173) | `SalesReportService.cs:216` و`PurchaseReportService.cs:123` — `new Dictionary<int,string>()` ← `new Dictionary<short,string>()` (نوع `Unit.Id`/`ProductUnit.UnitId` = `short`). |
| `G9-F2` | (واجهة التقارير المالية الثلاثة) | **`record CashFlowRow(string Category, decimal Amount)` بدل `List<object>`** (الـBlocker) · **النطاق الافتراضي «آخر شهر»** (`dtpTo = Today` · `dtpFrom = Today.AddMonths(-1)`) في الثلاثة · `Value is not null` + رسالة + `return` في كشف الحساب · عمود `ReferenceNumber` عنوانه «رقم المستند» (وبقي «رقم المرجع» لعمود المفتاح) · `_cashBoxes = cbResult.Value ?? Array.Empty<CashBoxDto>()` · `frm_Load` محمي بـ`try/catch` (`RULE-N25`) · حذف `AcceptButton = btnClose` من مصمّم قائمة الدخل · تحديث تعليقين قديمين · `SaveFileDialog using var` ×3. |
| `G9-F3` | (واجهة التقارير التحليلية الخمسة) | `SetHeader("UnitName","الوحدة")`/`SetHeader("ProductUnitId","رقم الوحدة")` + `SetColumnOrder` في `frmSalesByProductReport` · عدّاد «عدد الصفوف (صنف × وحدة)» بـ`Distinct` · `using var` ×5 · عنوانا «نسبة الربح %» و«هامش الربح %». |
| `G9-F4` | (المكبدات) | بيت واحد `MockInvoiceMath` (أُضيف إليه `UnitCostOf`/`LineUnitCost`/`LineCost`/`MarginPercent`) وإزالة النسخ من `MockSalesReportDesktopService`/`MockProfitByCustomerReportDesktopService`/`MockFinancialReportDesktopService` · تحديث تعليقات «UnitCost = 0» · تحقق «المبيعات حسب التصنيف» مطابق. |
| `G9-R1` | (المراجعة التفاضلية — باك-إند/Mock) | `ReportDateRange.EndExclusive` في الكشف (`PartyBalanceCalculator:336`) · تقريب الربح قبل الهامش في المحاكاة · `<summary>` لـ`MockInvoiceMath` · توحيد ترتيب `MarginPercent(sales, profit)` بوسائط مسمّاة · حذف نسختَي `Money` المحليتين واستهلاك `MockInvoiceMath.Money`. |
| `G9-R2` | (المراجعة التفاضلية — واجهة) | تحديث تعليق `label1` في `frmSalesByProductReport` · نقل `label1.Text` قبل `ApplyForm`/`ApplyReferenceLook` في تقريرَي «حسب المنتج» · `rows` واحدة لـ`DataSource`/الملخّص في كشف الحساب. |

### المراجعتان المستقلتان التفاضليتان (بعد البناء الأول · مُبلَّغة)

| المراجعة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| باك-إند + Mock | `PASS WITH NOTES` | 0 / 0 / 5m | صارت `G9-R1` |
| واجهة | `PASS WITH NOTES` | 0 / 0 / 4m | صارت `G9-R2` |
| **الأمان** | — | — | غير مُشغَّل |

## 5. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي أول (بعد `F1–F4`):** **`FAILED — 2 Error(s) / 3 Warning(s)`** — `CS0173` في `SalesReportService.cs(215,33)` و`PurchaseReportService.cs(122,33)` ⇒ `G9-F1-إصلاح`.
- **بعد الإصلاح:** **`0 Error(s) / 73 Warning(s)`** (زمن `00:01:03.91`) · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`** (845 ms).
- **بناء مركزي نهائي (بعد `G9-R1`/`G9-R2`):** **`0 Error(s) / 73 Warning(s)`** (زمن `00:00:33.62`) · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`** (888 ms).
- **تحذيرات معلومة سابقة:** `CS8618` `_serviceProvider` · `CS8602`/`CS8604`/`CS8600` · `CS0169` حقول مصمّم · `CA1416` — لا تمنع الإغلاق.

## 6. ملاحظات مؤجّلة مقصودة / خارج النطاق

- **`ISS-127`…`ISS-130` تبقى `Deferred`** (قرار مالك — لم تُمسّ).
- **ملاحظات Minor أُبلغت ولم تُصلَح:**
  - `cashBoxId` غير مُتحقَّق في `FinancialReportService` (أصفار صامتة).
  - صف «رصيد افتتاحي» بـ`ReferenceId = 0` وسطرا الفاتورة بنفس المرجع (ليس ترقيماً وهمياً).
  - `cogsReturns` قد يصبح سالباً (سليم محاسبياً).
  - نص رفض نطاق التاريخ بنقطة في `clsValidation` وبلا نقطة في الخدمات/المكبدات (5 نسخ).
  - **13 موضعاً في تقارير أخرى بـ`SaveFileDialog.ShowDialog()` بلا مالك `this`** (خارج نطاق G9 — موجة لاحقة).
  - `MockSalesReportDesktopService` `totalAmount`/`totalCost` غير مُقرَّبين قبل الربح.
  - `MockReportDesktopService` تحمل `Money` محلية.
  - تكرار `EndOfDayExclusive`/`RoundMoney`/`RoundQuantity` في `ReportRepository` (`RULE-N172`).
  - `frmSalesByProductReport` `ToList()` مرتان.
  - تباين `lblContractNote` بين المصمّم وقائمة G9 (يملكه وكيل آخر).
  - تصحيح مرجع `SalesService.cs:621-623` في نص `AGENTS.md §2.7` (توثيقي).
- **الترحيل معلّق** (`CashReversals` + 6 أعمدة NULL) — وتقارير G9 المالية/الأرصدة ستخطئ SQL قبل الترحيل (الماً لا تعديله) — **تحديث (2026-12-28): لم يُثبَت تنفيذه بالقياس — لا ملف Migration جديد (`Migrations/` 4 ترحيلات)؛ إن نُفِّذ بSQL مباشر من المالك يُسجَّل لاحقاً.**
- `docs/QUALITY/**` لم تُسجَّل (وكيل آخر) · **لا تغيير هيكل.**

## 7. الخطوة التالية

- **الرفع** (كوميتات مستقلة) ثم **قائمة اختبار المالك اليدوي لـG9** (بعد ترحيله).
- **G9 هي الشريحة الأخيرة** — ثم **بوابة `REL-001`** (`docs/QUALITY/RELEASES/REL-001-MVP.md`).
- **نتيجة اختبار المالك لـ`G9` (2026-12-28):** **✅ مُقبل** — **نصّه الحرفي:** «انتهيت الان» — الحالة صارت `owner-accepted` — **لم تُسجَّل نتيجة بند-ببند** (`RULE-N196`) — **اكتملت الشرائح التسع `G1`–`G9`** وأُغلقت الدورة `TASK-093` (`closed`).

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S09-G9` — `G9-REPORTS-AND-RELEASE` — **`owner-accepted`** — اعتماد المالك نتيجة اختبار G9 ✅ (2026-12-28) — نصّه الحرفي «انتهيت الان» — لم تُسجَّل نتيجة بند-ببند (ليست `closed`/`done` — الإغلاق في بطاقة `TASK-093`).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز الفحص (5 فحوصات · `1 B · 3 M · 26 m` · الأمان `0/0/0`) + موجات الإصلاح `G9-F1`/`G9-F1-إصلاح`/`G9-F2`/`G9-F3`/`G9-F4` و`G9-R1`/`G9-R2` + مراجعتان مستقلتان تفاضليتان (`باك-إند+Mock 0/0/5m` · `واجهة 0/0/4m` · الأمان غير مُشغَّل) + بناء/اختبارات خضراء (مُبلَّغة) · **والاعتماد:** اعتمد المالك نتيجة اختبار `G9` ✅ (2026-12-28 — نصّه الحرفي: «انتهيت الان») ⇒ الحالة `owner-accepted` · **وبقي:** الترحيل (لم يُثبَت — لا ملف Migration جديد بالقياس) والرفع (كوميتات مستقلة — بياناته بعد الرفع).
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** يُضاف بعد الرفع — لا `git` في جلسة EMP-008 · الفرع `master`.
- **الفحوص والبناء:** بناء مركزي أول (بعد `F1–F4`) `FAILED — 2 Error(s) / 3 Warning(s)` (`CS0173` في `SalesReportService.cs(215,33)` و`PurchaseReportService.cs(122,33)`) · بعد الإصلاح `0 Error(s) / 73 Warning(s)` (00:01:03.91) · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` (845 ms) · بناء مركزي نهائي (بعد `G9-R1`/`G9-R2`) `0 Error(s) / 73 Warning(s)` (00:00:33.62) · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` (888 ms) — مُبلَّغة · تحذيرات معلومة سابقة `CS8618` `_serviceProvider` · `CS8602`/`CS8604`/`CS8600` · `CS0169` حقول مصمّم · `CA1416` لا تمنع الإغلاق.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **اعتمد المالك النتيجة — نصّه الحرفي «انتهيت الان» (2026-12-28) — لم تُسجَّل نتيجة بند-ببند** (النصّ المقتبس أعلاه هو المُسجَّل وحده · `RULE-N196`).
- **قرارات المالك الحرفية + التاريخ:** **لا قرارات مالك جديدة في G9** (القرارات السابقة: `ISS-127…130` مؤجَّلة · `ISS-125`/`ISS-126`/`ISS-131` مغلقة).
- **الفجوات المؤجلة:** §6 (`ISS-127…130` `Deferred` · Minor أُبلغت ولم تُصلَح · 13 موضعاً `SaveFileDialog.ShowDialog()` بلا مالك `this` بتقارير أخرى · تكرار في `ReportRepository` (`RULE-N172`) · تصحيح مرجعي توثيقي في `AGENTS.md §2.7` · `docs/QUALITY/**` لم تُسجَّل · الترحيل معلّق على المالك).
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب · **الترحيل معلّق على المالك** (`CashReversals` + 6 أعمدة NULL) — تقارير G9 المالية/الأرصدة ستخطئ SQL قبل تطبيقه (**لم يُثبَت تنفيذه بالقياس — 2026-12-28**) · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر) · كل تعديل لاحق = commit مستقل (`RULE-N233`) · بلا Migration من أي وكيل (`RULE-N216`) · **اعتمد المالك `G9` (2026-12-28 — «انتهيت الان») ⇒ `owner-accepted` · اكتملت الشرائح التسع `G1`–`G9` وأُغلقت `TASK-093`.**
- **الخطوة التالية المقترحة:** — (اكتملت الشرائح التسع `G1`–`G9` وأُغلقت `TASK-093` بعد اعتماد المالك «انتهيت الان» 2026-12-28 · الترحيل: لم يُثبَت — لا ملف Migration جديد بالقياس؛ إن نُفِّذ بSQL مباشر من المالك يُسجَّل لاحقاً · بقيت بوابة `REL-001` — `docs/QUALITY/RELEASES/REL-001-MVP.md`).
