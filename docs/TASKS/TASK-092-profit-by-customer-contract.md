# TASK-092 — عقد «الربح حسب العميل»: `ProfitByCustomerDto` + حساب التكلفة/الربح من الدفعات (إغلاق `ISS-125`)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-092` |
| العنوان | عقد الربح حسب العميل — `ProfitByCustomerDto` + حساب تكلفة/ربح لكل عميل من الدفعات (يعتمد على `RULE-N211`) — Stage A محاكاة ثم موافقة المالك ثم Stage B |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `OPEN` (`open`) |
| الأولوية | عالية — عيب **Major** (`ISS-125`) مفتوح في `frmProfitByCustomerReport` |
| الحساسية | **حساس** — المال والتقارير المالية (`RULE-N218`: الخطر يعلو على الحجم) · مراجعة مستقلة إلزامية + اختبار المالك اليدوي + **Stage B بموافقة مالك مكتوبة** (`RULE-N166`) |
| الموظف الأساسي | **وكيل منفِّذ واحد للقائمة المغلقة كاملة** (`RULE-N265`) — **المنفِّذ الفعلي لـStage A: `implement-agent`** (6 ملفات) · **`EMP-005`** (backend-architect) لـStage B بعد الموافقة المكتوبة |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) + `mock-qa` عند مساس المحاكاة |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-28 |
| آخر تحديث | 2026-12-28 |
| مسار المخرج | هذه البطاقة `docs/TASKS/TASK-092-profit-by-customer-contract.md` + صف `TASK-092` في `docs/TASKS/INDEX.md` — والتنفيذ (عند بطاقة التوجيه): `SalesSystem/SalesSystem.DTO/ReportDtos.cs` + `SalesSystem.Desktop/Services/**` + `SalesSystem.Desktop/Program.cs` + `SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmProfitByCustomerReport.{cs,Designer.cs,resx}` |
| مسار التشغيل | **شات مستقل Brief-First** (`RULE-N239` · `RULE-N241` · `RULE-N242`) — Plan (بطاقة توجيه + رؤوس أقلام — `RULE-N228`/`RULE-N253`) → **Stage A (محاكاة)** → اختبار المالك اليدوي → **موافقة مكتوبة** → Stage B — بلا تداخل ملفات (`RULE-N158`/`RULE-N240`) |

> **حالة البطاقة:** **`AWAITING_OWNER_APPROVAL`** (`awaiting-owner`) — **Stage A (محاكاة) منجَز** (6 ملفات · بناء 0 Errors · اختبارات 173/173) + **المراجعتان مكتملتان** (`code-reviewer`: `PASS WITH NOTES` — 0 Blocker · 0 Major · 7 Minor · `mock-qa`: **`مؤهل للمراجعة`** — بوابة 0c) ⇒ **جاهز لمراجعة/اختبار المالك** (دليل عربي 7 خطوات في تقرير `mock-qa`/`MOCK-COVERAGE`) · **Stage B لم يبدأ** — لا كود باك-إند قبل موافقة مالك مكتوبة (`RULE-N166`) — التفاصيل في §8/§11/§12 وسجل الحالة §10. البند **بدأ في `TASK-091`** (المرحلة (ب) — تدقيق التقارير الثمانية: العيب Major الأول من العيبين خارج الدلتا · `TASK-091 §14` بند 1) ثم اختار المالك علاجه في **شريحة جديدة مستقلة** (`TASK-092`).

## 1. الهدف / المشكلة

**العيب `ISS-125` (Major · `docs/QUALITY/ISSUES-REGISTER.md` — سطر 138):**
`frmProfitByCustomerReport` («الربح حسب العميل» — `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/`) يستدعي `ISalesReportDesktopService.GetSalesByCustomerAsync` التي تُعيد `SalesByCustomerDto` (`CustomerId`, `CustomerName`, `TotalAmount`, `PaidAmount`, `DueAmount`, `InvoiceCount`) — **بلا تكلفة/ربح**؛ ولا توجد في `ISalesReportDesktopService` دالة ربح حسب العميل؛ والشاشة تعرض `lblContractNote` صريحاً («المعروض: المبيعات والمدفوع والمستحق») ولا تختلق ربحاً.

**قرار المالك (2026-12-28 — اختياره على سؤال `ISS-125`):** **«أ) عقد ربح حقيقي (موصى به)»** — شريحة جديدة: عقد `ProfitByCustomerDto` + حساب تكلفة/ربح لكل عميل من الدفعات — Stage A محاكاة ثم موافقة المالك على Stage B (التفصيل الحرفي في §9).

**الاعتمادية الحسّاسة (مُعلنة):** الحساب الحقيقي للتكلفة/الربح يعتمد على **`RULE-N211`** (تكلفة سطر البيع تُكتب من الدفعات — `InventoryBatchAllocation.UnitCost` — عيب مفتوح في `BLL` مُسجَّل في `docs/Inventory.md` §12.5 بند 10: `SalesInvoiceLine.SetUnitCost`/`SetProfitAmount` معلنان و**صفر مستهلك** ⇒ `UnitCost`/`ProfitAmount` = **0**) — **يُعالَج في Stage B بموافقة مالك مكتوبة** (`RULE-N166`). وفي `AGENTS.md` §2.7 نصٌّ أن إصلاح `RULE-N211` **شريحة مستقلة** — يُثبَت/يُبلَّغ لـEMP-001 في بطاقة توجيه Stage B.

**لماذا الآن:** `ISS-125` عيب Major يحجب إغلاق `G9`/`REL-001`؛ و`G9` (`TASK-091`) لا يزال `in-progress` (اختبار المالك اليدوي بانتظار المالك) — **وتدقيق G9 انتهى فلا تقاطع ملفات الآن** (`frmProfitByCustomerReport` كان جزءاً من تدقيق `TASK-091`، وتعديلات البطاقتين لا تتصادم في هذه اللحظة — `RULE-N158`/`N240`).

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- **المدخلات/المراجع (قراءة فقط):**
  - `AGENTS.md` — `RULE-N121` (تقارير قراءة فقط: `ReportUiStandardizer` + `ReportNavigationHelper` + تصدير Excel) · `RULE-N254` (§2.51 عمود «الرقم» = `Id` الحقيقي) · `RULE-N211` (§2.7 تكلفة سطر البيع من الدفعات) · `RULE-N165`/`RULE-N166` (Stage A/B والموافقة المكتوبة) · `RULE-N167` (تكافؤ الرفض في المحاكاة) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N169`…`RULE-N172` (المكان الواحد) · `RULE-N196` (الدليل لا الادعاء) · `RULE-N216` (الترحيلات للمالك وحده) · `RULE-N218` (الحساسية) · `RULE-N265`/`RULE-N266`/`RULE-N267` (وكيل منفِّذ واحد يبني بنفسه · القراءة الاقتصادية · إبلاغ الملاحظات) · `RULE-N239`…`RULE-N242` (شات مستقل Brief-First) · `RULE-N253` (رؤوس أقلام الخطة).
  - `docs/QUALITY/ISSUES-REGISTER.md` (`ISS-125` — قراءة فقط، يملكه وكيل `docs/QUALITY`).
  - `docs/Inventory.md` §12.5 بند 10 (`RULE-N211`) — قراءة فقط.
  - `docs/TASKS/TASK-091-g9-reports-analytical-financial-release.md` (§14 — أصل البلاغ) · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` · `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md`.
- **ملفات **Stage A (محاكاة)** — قائمة مغلقة (تُثبَّت الأسماء النهائية في بطاقة التوجيه):**
  - `SalesSystem/SalesSystem.DTO/ReportDtos.cs` — إضافة **`ProfitByCustomerDto`** (مثال مقترح: `CustomerId`, `CustomerName`, `InvoiceCount`, `TotalSales`, `TotalCost`, `TotalProfit`, `ProfitMargin` — الأسماء النهائية تُثبَّت في بطاقة التوجيه/التنفيذ).
  - `SalesSystem/SalesSystem.Desktop/Services/Interfaces/**` — **واجهة مستقلة** (مثل `IProfitByCustomerReportDesktopService.cs`) بدالة العقد (`GetProfitByCustomerAsync`) — **يُفضَّل عدم مسّ `ISalesReportDesktopService`** لأن إضافة عضو إليه تكسر `DirectSalesReportService` ولا يُلمس `Services/Direct/**` في Stage A (قرار المعمار النهائي يثبته المنفِّذ بشرط: بناء 0 Errors + صفر مساس بـ`Services/Direct/**`).
  - `SalesSystem/SalesSystem.Desktop/Services/Mock/**` — تنفيذ `Mock` يحسب التكلفة/الربح من بيانات المحاكاة (من الدفعات/التكلفة إن وُجدت، أو بذور تكلفة موثَّقة إن لزم) + **رفض عربي لنطاق معكوس** (`RULE-N167`).
  - `SalesSystem/SalesSystem.Desktop/Program.cs` — **تسجيل فرع Mock فقط** (Stage A · `RULE-N168`).
  - `SalesSystem/SalesSystem.Desktop/Screens/Reports/Forms/Sales/frmProfitByCustomerReport.cs` + `.Designer.cs` + `.resx` — أعمدة «إجمالي المبيعات · التكلفة · الربح · هامش الربح» + تحديث/إزالة `lblContractNote` + تنسيق `N2`/`N3` عبر البيت الواحد + `ShowKeyColumn` «رقم العميل» + رؤوس عربية + تصدير Excel.
  - **التوثيق (يملكه EMP-008):** `docs/TASKS/TASK-092-profit-by-customer-contract.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · تقارير `docs/reports/**` عند وجودها.
- **ملفات **Stage B** (لاحقاً — بموافقة ملك مكتوبة `RULE-N166` وبطاقة توجيه مستقلة — لا تُلمس قبلها):**
  - `SalesSystem/SalesSystem.Business/**` — `GetProfitByCustomerAsync` + إصلاح `RULE-N211` (تكلفة سطر البيع من الدفعات `InventoryBatchAllocation.UnitCost`).
  - `SalesSystem/SalesSystem.Desktop/Services/Direct/**` — التنفيذ الحقيقي + تسجيل الفرع الحقيقي في `Program.cs` (يبقى الفرعان مسجَّلين — `RULE-N168`).
  - `SalesSystem/SalesSystem.Tests/**` — اختبارات آلية (`Test Set`).

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§10) قبل التنفيذ.
> **ملاحظة ملكية:** `docs/QUALITY/**` (بما فيه `ISSUES-REGISTER.md` و`MODULES/G9-REPORTS-AND-RELEASE/*`) **يملكها وكيل آخر — لا يكتب فيها EMP-008 ولا الوكلاء المنفِّذون**؛ تُسجَّل النتائج في `docs/TASKS/**`/`docs/reports/**` ويُبلَّغ صاحبها.

## 3. نطاق العمل

### Stage A — محاكاة (يبدأ فوراً بعد بطاقة التوجيه)
- إضافة `ProfitByCustomerDto` إلى `ReportDtos.cs` بالأسماء المعتمدة (المبلغ `decimal` — لا `float`/`double`).
- إضافة دالة العقد (واجهة مستقلة مسجَّلة في فرع Mock فقط) — **بلا مسّ `Services/Direct/**`** وبلا كسر البناء.
- تنفيذ `Mock` يحسب:
  - `TotalSales` من فواتير البيع المُرحَّلة للمحاكاة خلال النطاق الزمني،
  - `TotalCost` من الدفعات/التكلفة المتاحة في المحاكاة (أو بذور تكلفة موثَّقة إن لم توجد — تُذكر صراحةً ولا تُخترع أرقام)،
  - `TotalProfit` و`ProfitMargin` من البيت الواحد (لا نسخة ثانية من معادلة — `RULE-N172`).
  - **رفض عربي** لنطاق تاريخ معكوس (`from > to`) — `RULE-N167`.
- تحديث `frmProfitByCustomerReport` (الشاشة + المصمّم + الموارد): الأعمدة الجديدة · `N2`/`N3` عبر `clsFormat`/`FormatColumn` القائم · عمود «الرقم» = `CustomerId` (`ShowKeyColumn` — `RULE-N254`) · رؤوس عربية (`L-20`) · تحديث/إزالة `lblContractNote` بما يطابق المعروض الجديد · التصدير يشمل الأعمدة الجديدة.
- **بناء 0 Errors** من الوكيل المنفِّذ (`RULE-N265`) + مراجعة مستقلة `code-reviewer` + `mock-qa` عند مساس المحاكاة + قائمة اختبار يدوي عربية.

### Stage B — حقيقي (لاحقاً — بموافقة مالك مكتوبة `RULE-N166` فقط)
- إصلاح **`RULE-N211`**: كتابة تكلفة سطر البيع وربحه من الدفعات (`InventoryBatchAllocation.UnitCost`) — ربطاً بعيب `UnitCost`/`ProfitAmount = 0` المسجَّل في `docs/Inventory.md` §12.5 بند 10.
- `SalesReportService.GetProfitByCustomerAsync` في BLL + `Direct*` + تسجيل الفرع الحقيقي + اختبارات آلية على خط الأساس القائم.
- **لا تغيير هيكل قاعدة بيانات متوقَّع** (بلا أعمدة/جداول جديدة) — وإن لزم إصداراً هيكلياً فعنه بطاقة مالك مكتوبة (`RULE-N198`) والترحيل للمالك وحده (`RULE-N216`).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. **لا يُلمس الباك-إند في Stage A** (`RULE-N165`).

## 4. مخرج العمل المطلوب (المسار)

- **التسجيل (هذه البطاقة — منجَز):** `docs/TASKS/TASK-092-profit-by-customer-contract.md` + صف `TASK-092` في `docs/TASKS/INDEX.md` + إشارة `TASK-092` في `docs/TASKS/ACTIVE.md`.
- **عند التنفيذ (لكل مرحلة):** بطاقة التوجيه (`RULE-N228`) + رؤوس أقلام الخطة (`RULE-N253`) ← قياس/تعديل داخل القائمة المغلقة ← بناء `0 Errors` (الوكيل المنفِّذ) ← مراجعة مستقلة (`EMP-006`) ← قائمة اختبار يدوي عربية (`RULE-N116`) ← تقرير تسليم + سجل تسليم في §12.
- **الملفات المرافقة المتوقّعة (Stage A):** `ReportDtos.cs` + واجهة/`Mock` + `Program.cs` (فرع Mock) + ملفات `frmProfitByCustomerReport` الثلاثة.

## 5. خارج النطاق صراحةً (ممنوع)

- **في Stage A (ممنوع مطلقاً — `RULE-N165`):** `SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `SalesSystem.Desktop/Services/Direct/**` · `SalesSystem.DataAccess/Migrations/**` (`RULE-N216`) · أي حفظ حقيقي أو ترحيل.
- **`ISalesReportDesktopService`** — لا تُضاف إليها عضو يكسر `DirectSalesReportService` أثناء Stage A (يُؤجَّل للـStage B أو يُتمّ عبر واجهة مستقلة).
- **المكبدات (`Services/Mock/**` · `MockData`)**:授权的 تعديل في هذه المهمة **داخل نطاق Stage A المعلن أعلاه فقط** (`RULE-N231` بند (1) مهمة تحليل/مكبدات محددة) — لا تُعدَّل «احتياطاً» في أي موضع آخر.
- **`docs/QUALITY/**`** — يملكه وكيل آخر (تسجيل/تحديث `ISS-125` وحالاتها يُبلَّغ إليه).
- **بقية التقارير** (التقارير الأخرى في `Screens/Reports/Forms/**`) — بلا مساس.
- تعديل `AGENTS.md` أو `.opencode/**` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- تشغيل/فتح WinForms (`RULE-N117`) · قاعدة الإنتاج · ترحيلات · `git add/commit/push` بلا موافقة مالك مكتوبة (`RULE-N232`/`RULE-N244`).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [x] `ProfitByCustomerDto` معلن في `SalesSystem/SalesSystem.DTO/ReportDtos.cs` بالحقول المعتمدة (مبالغ `decimal`) — لا `float`/`double`. *(Stage A: الحقول `CustomerId, CustomerName, InvoiceCount, TotalSales, TotalCost, TotalProfit, ProfitMargin` — بناء 0 Errors)*
- [x] دالة العقد موجودة وقابلة للاستدعاء في وضع المحاكاة (`UseMockData = true`) بلا كسر `Direct*` وبلا مساس `Services/Direct/**` في Stage A. *(واجهة مستقلة جديدة `IProfitByCustomerReportDesktopService.cs` — `ISalesReportDesktopService` لم تُمسّ · تسجيل فرع Mock فقط `Program.cs:106`)*
- [x] `Mock` يحسب `TotalCost`/`TotalProfit`/`ProfitMargin` من بيانات المحاكاة/الدفعات (أو بذور موثَّقة) ويرفض النطاق المعكوس برسالة عربية (`RULE-N167`). *(`MockProfitByCustomerReportDesktopService.cs` جديد — المبيعات من `MockSalesReportDesktopService.GetSalesByCustomerAsync` · التكلفة = Σ(كمية × `UnitCost`) مع سقوط إلى `ProductUnits.CostPrice` · الربح = المبيعات − التكلفة · الهامش = الربح ÷ المبيعات × 100 · رفض نطاق معكوس عربي)*
- [x] `frmProfitByCustomerReport` يعرض: «رقم العميل» (`CustomerId` — `RULE-N254`) · إجمالي المبيعات · التكلفة · الربح · هامش الربح — بتنسيق `N2`/`N3` عبر البيت الواحد ورؤوس عربية (`L-20`)، و`lblContractNote` مُحدَّث/مُزال بما لا يخالف المعروض. *(الأعمدة: «رقم العميل» `ShowKeyColumn` · «اسم العميل» · «عدد الفواتير» · «إجمالي المبيعات» · «التكلفة» · «الربح» · «هامش الربح» + `UpdateSummary` + نص `lblContractNote` جديد في `.Designer.cs` · `.resx` لم يُمسّ)*
- [ ] التصدير يشمل الأعمدة الجديدة · `RULE-N121` ما زال مطبَّقاً (`ReportUiStandardizer` + التصدير عبر `IExportableReport` عند القائمة). *(لا دليل تصدير صريح في تسليم Stage A — يُثبَّت في اختبار المالك اليدوي)*
- [ ] بناء **0 Errors** من الوكيل المنفِّذ (`RULE-N265`) + مراجعة مستقلة `code-reviewer` (و`mock-qa` عند مساس المحاكاة) + قائمة اختبار يدوي عربية (`RULE-N116`) + سطر القياس «قراءات: N · بحث: M · بناء: K» (`RULE-N266`). *(✅ البناء 0 Errors · ✅ المراجعة 0B/0M/7m · ✅ `mock-qa` مؤهل للمراجعة + دليل عربي 7 خطوات — المتبقي: تنفيذ المالك للاختبار اليدوي)*
- [x] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة بالأمر/المخرج (`RULE-N196`). *(6 ملفات داخل القائمة المغلقة — المراجعة المستقلة 0 Blocker · 0 Major · الـ7 Minors لا تشمل ملفاً خارج النطاق)*
- [x] لم تُشغَّل ترحيلات ولا قاعدة إنتاج ولا commit/push (إلا بتفويض مالك مكتوب) — و**Stage B لم يبدأ** قبل تسجيل موافقة المالك المكتوبة بنصها وتاريخها (`RULE-N166`). *(التعديلات غير مرفوعة · `Services/Direct/**`/`Business/**` بلا مساس)*
- [ ] **Stage B (لاحقاً):** إصلاح `RULE-N211` + `BLL` + `Direct` + تسجيل الفرع الحقيقي + اختبارات آلية — بموافقة ملك مكتوبة مسجَّلة في §9. *(لم يبدأ — بانتظار موافقة المالك المكتوبة)*

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | **نعم** — `code-reviewer` (قراءة فقط) بعد التسليم · و`mock-qa` عند مساس المحاكاة (`RULE-N175`) |
| هل المهمة حساسة؟ | **نعم** — مالي/تقارير مالية (`RULE-N218`) + اعتمادية على `RULE-N211` |
| هل يلزم مراجعة بشرية من المالك؟ | **نعم** — اختبار المالك اليدوي للشاشة (الخطوات + النتيجة) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | **نعم** — اختبار المالك اليدوي + موافقته النهائية + **موافقة مكتوبة منفصلة لبدء Stage B (`RULE-N166`)** |
| هل يُسمح بأمر shell؟ | نعم عند التنفيذ — `dotnet build`/`dotnet test` فقط للوكيل المنفِّذ المخوَّل (`RULE-N265`) |
| هل يُسمح بـcommit/push؟ | لا — لا `commit` ولا `push` بلا سؤال المالك وموافقته (`RULE-N232`/`RULE-N244`، إلا وفق `RULE-N269` عند اعتماد الخطة) |

## 8. خطة الاختبار (وفق `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`)

| البند | المحتوى الحالي (لحظة التسجيل — لم تبدأ) |
|---|---|
| **Automated Test Plan** | بعد التنفيذ: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` → **0 Errors** · و`dotnet test --no-build` على `SalesSystem/SalesSystem.Tests` (المخوَّل: الوكيل المنفِّذ فقط — `RULE-N115`/`RULE-N265`) — خط الأساس آخر قياس مسجَّل: **173/173** (`G8` — 2026-12-28) · اختبارات آلية جديدة للـStage B تُحدَّد في بطاقة الشريحة (`Test Set`). |
| **Automated Test Results** | **Stage A (ذاتي — الوكيل المنفِّذ):** `dotnet build --no-incremental` ⇒ **0 Error(s) · 102 Warning(s)** (صفر تحذير من الملفات المعدَّلة) · `dotnet test` ⇒ **173/173** ✅. |
| **Manual Test Plan (Owner)** | **دليل المراجعة العربي — 7 خطوات** (في تقرير `mock-qa` وسيُدرج صفه في `docs/MOCK-COVERAGE.md` — يحدّثه `agent-maintainer`) · تنبيه الدليل: تكلفة المحاكاة = `CostPrice` (`R-14`) · الوضع الحقيقي غير مسجَّل حتى Stage B · **ويغطي:** فتح «الربح حسب العميل» من القائمة · التصفية بالتاريخ (نطاق سليم + نطاق معكوس ⇒ رسالة رفض عربية) · عمود «رقم العميل» = `Id` حقيقي (`RULE-N254`) · ظهور أعمدة التكلفة/الربح/هامش الربح بأرقام مطابقة لبيانات المحاكاة (`N2`/`N3`) · رؤوس عربية · تصدير Excel بالأعمدة الجديدة · `lblContractNote` لا يخالف المعروض. |
| **Owner Test Result** | ⏳ **لم يُنفَّذ — بانتظار المالك** (يُسجَّل النص الحرفي بتاريخه عند التنفيذ). |
| **Final Status** | **`awaiting-owner`** — Stage A منجَز (**6 ملفات** · بناء **0 Errors** · اختبارات **173/173** · مراجعة `code-reviewer`: **PASS WITH NOTES 0B/0M/7m** · `mock-qa`: **مؤهل للمراجعة** — بوابة 0c · 0 فجوات مانعة · `MOCK-COVERAGE` قيد التحديث) ⇒ **بانتظار مراجعة/اختبار المالك** · **Stage B لم يبدأ** (بموافقة مالك مكتوبة — `RULE-N166`) · لا `closed`/`done` بلا اختبار مالك يدوي ✅ + اعتماد مكتوب (`RULE-N232`/`RULE-N262`). |

## 9. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي — نقل EMP-001):** على سؤال `ISS-125` اختار المالك: **«أ) عقد ربح حقيقي (موصى به)»** — ونطاق الخيار كما نُقل: «شريحة جديدة: عقد `ProfitByCustomerDto` + حساب تكلفة/ربح لكل عميل من الدفعات (يعتمد على إصلاح تكلفة البيع `RULE-N211` أولاً) — Stage A محاكاة ثم موافقة المالك على Stage B».
> **نطاق القرار:** فتح `TASK-092` كشريحة مستقلة لإغلاق `ISS-125` — **تسجيل فقط: لا كود قبل بطاقة التوجيه** · Stage A محاكاة أولاً · Stage B بموافقة مكتوبة لاحقة (`RULE-N166`).
> **سجّله:** EMP-008 (من تكليف EMP-001 الناقل)

> **موافقة Stage B:** **لم تُسجَّل بعد** — Stage A جاهز لمراجعة المالك (`awaiting-owner`)؛ لا يبدأ أي ملف من ملفات Stage B قبل موافقة مالك مكتوبة (تاريخ + نص حرفي) تُسجَّل هنا (`RULE-N166`).

## 10. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-28 | — | `OPEN` | EMP-008 | إنشاء البطاقة (قرار المالك 2026-12-28 على `ISS-125` — أصل البلاغ `TASK-091 §14` بند 1) + صف `TASK-092` في `docs/TASKS/INDEX.md` + إشارة عليه في `docs/TASKS/ACTIVE.md` |
| 2026-12-28 | `OPEN` | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | EMP-008 | **Stage A (محاكاة) منجَز** — تنفيذ `implement-agent` (6 ملفات: `ReportDtos.cs` تحديث `ProfitByCustomerDto` · `IProfitByCustomerReportDesktopService.cs` جديد · `MockProfitByCustomerReportDesktopService.cs` جديد · `Program.cs:106` فرع Mock فقط · `frmProfitByCustomerReport.cs` · `.Designer.cs` — `.resx` لم يُمسّ) · بناء `--no-incremental`: **0 Error(s) · 102 Warning(s)** · اختبارات **173/173** · مراجعة `code-reviewer`: **`PASS WITH NOTES` 0B/0M/7m** · `mock-qa`: **`مؤهل للمراجعة`** (بوابة 0c — 0 فجوات مانعة · `MOCK-COVERAGE` قيد التحديث بواسطة `agent-maintainer` · دليل مراجعة عربي 7 خطوات) · **الـMinors المؤجَّلة:** تكرار `LineCost`/`ProfitMargin` في المكبدات (دَين لشريحة مستقلة) · `TotalSales = NetTotal` مقابل `LineTotal` في تقارير الربح (يتثبّت في Stage B) · غياب التسجيل الحقيقي (مقبول لـStage A — `RULE-N168`) · عرض `lblContractNote` · `DateRangeError` بلا نقطة · `ToList()` مكرّر · تركيب `new MockSalesReportDesktopService()` داخلي · **Stage B بانتظار موافقة مالك مكتوبة** (`RULE-N166`) + ملاحظة §13 عن `RULE-N211` («شريحة مستقلة») تُثبَّت في بطاقة Stage B |

## 11. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-28 | Stage A — محاكاة | `code-reviewer` (EMP-006) | **`PASS WITH NOTES`** — **0 Blocker · 0 Major · 7 Minor** | الملاحظات السبع: تكرار `LineCost`/`ProfitMargin` في المكبدات (دَين لشريحة مستقلة) · `TotalSales = NetTotal` مقابل `LineTotal` في تقارير الربح (يتثبّت في Stage B) · غياب التسجيل الحقيقي **مقبول لـStage A** (`RULE-N168`) · عرض `lblContractNote` · `DateRangeError` بلا نقطة · `ToList()` مكرّر · تركيب `new MockSalesReportDesktopService()` داخلي |
| 2026-12-28 | Stage A — محاكاة | `mock-qa` (EMP-006) | **`مؤهل للمراجعة (Mock-ready)`** — بوابة 0c ✅ | 0 فجوات مانعة · تحديث `docs/MOCK-COVERAGE.md` بصف جديد (يقوم به `agent-maintainer`) · دليل مراجعة عربي **7 خطوات** للمالك · تنبيهات: تكلفة المحاكاة = `CostPrice` (`R-14`) · الوضع الحقيقي غير مسجَّل حتى Stage B |

## 12. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | **Stage A (محاكاة):** `ProfitByCustomerDto` محدَّث (`CustomerId, CustomerName, InvoiceCount, TotalSales, TotalCost, TotalProfit, ProfitMargin`) · واجهة مستقلة `IProfitByCustomerReportDesktopService` + `MockProfitByCustomerReportDesktopService` (المبيعات من `MockSalesReportDesktopService.GetSalesByCustomerAsync` · التكلفة = Σ(كمية × `UnitCost` من `SalesInvoiceLineDto.UnitCost` مع سقوط إلى `ProductUnits.CostPrice`) · الربح = المبيعات − التكلفة · الهامش = الربح ÷ المبيعات × 100 · رفض نطاق معكوس عربي) · تسجيل فرع Mock فقط · `frmProfitByCustomerReport`: أعمدة «رقم العميل» (`ShowKeyColumn`) · «اسم العميل» · «عدد الفواتير» · «إجمالي المبيعات» · «التكلفة» · «الربح» · «هامش الربح» + `UpdateSummary` + نص `lblContractNote` جديد |
| الملفات المتغيرة | **6 ملفات:** `SalesSystem.DTO/ReportDtos.cs` · `Services/Interfaces/IProfitByCustomerReportDesktopService.cs` (جديد) · `Services/Mock/MockProfitByCustomerReportDesktopService.cs` (جديد) · `Program.cs:106` · `Screens/Reports/Forms/Sales/frmProfitByCustomerReport.cs` · `frmProfitByCustomerReport.Designer.cs` — `.resx` لم يُمسّ |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build --no-incremental` ⇒ **0 Error(s) · 102 Warning(s)** (صفر تحذير من الملفات المعدَّلة) · `dotnet test` ⇒ **173/173** · مراجعة مستقلة `code-reviewer`: **PASS WITH NOTES 0B/0M/7m** · `mock-qa`: **مؤهل للمراجعة** (بوابة 0c — 0 فجوات مانعة) |
| ما لم يُتحقق منه | اختبار المالك اليدوي (7 خطوات — دليل `mock-qa`/`MOCK-COVERAGE`) · التصدير بالأعمدة الجديدة (لا دليل تصدير صريح في تسليم Stage A) · `docs/MOCK-COVERAGE.md` صف `TASK-092` (قيد التحديث بواسطة `agent-maintainer`) · الوضع الحقيقي (غير مسجَّل حتى Stage B) |
| المخاطر / العوائق المفتوحة | **Stage B لا يبدأ بلا موافقة مالك مكتوبة** (`RULE-N166`) · الاعتمادية على **`RULE-N211`** (تكلفة سطر البيع من الدفعات) — و`AGENTS.md` §2.7 يصف إصلاحه **«شريحة مستقلة»** ⇒ تُثبَّت في بطاقة Stage B (§13) · **`TotalSales = NetTotal`** مقابل `LineTotal` في تقارير الربح — يتثبّت في Stage B · تكرار `LineCost`/`ProfitMargin` في المكبدات — دَين لشريحة مستقلة · تكلفة المحاكاة تقوم على `CostPrice` (`R-14`) |
| رابط/مرجع تقرير QA (إن وُجد) | تقرير `code-reviewer` (Stage A — `PASS WITH NOTES` 0B/0M/7m) · تقرير `mock-qa` (بوابة 0c — `مؤهل للمراجعة` · دليل مراجعة عربي 7 خطوات) — 2026-12-28 · مرجع صف `docs/MOCK-COVERAGE.md` (قيد التحديث — `agent-maintainer`) |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (`docs/TASKS/TASK-092-profit-by-customer-contract.md`) + صف `TASK-092` في `docs/TASKS/INDEX.md` + إشارة عليه في `docs/TASKS/ACTIVE.md` |

## 13. ملاحظات وروابط

- بطاقات ذات صلة: `TASK-091` (أصل البلاغ — العيب Major الأول في §14 · **لا يزال `in-progress`** — اختبار المالك اليدوي بانتظار المالك · لا تقاطع ملفات الآن) · `TASK-036` (تكلفة سطر البيع وربحه من الدفعات — مرجع `RULE-N211`) · `TASK-082` (برنامج الفحص المُجزَّأ — مؤشر `ACTIVE.md` يُحفظ كما هو) · `TASK-088` (تقارير G8 — مرجع الشكل).
- مراجع عيب `RULE-N211`: `AGENTS.md` §2.7 (`RULE-N211`) · `docs/Inventory.md` §12.5 بند 10.
- سجل العيب: `docs/QUALITY/ISSUES-REGISTER.md` سطر 138 (`ISS-125` — `Major` · `Triaged` · بانتظار قرار المالك؛ يُحدَّث بحالة «قرار المالك 2026-12-28 — أ) عقد ربح حقيقي — `TASK-092`» بواسطة صاحب الملف).
- قواعد حاكمة: `RULE-N165`/`N166` · `RULE-N167` · `RULE-N211` · `RULE-N121` · `RULE-N254` · `RULE-N231` · `RULE-N218` · `RULE-N169`…`N172` · `RULE-N216` · `RULE-N239`…`N242` · `RULE-N253` · `RULE-N265`/`N266`/`N267` · `RULE-N195`/`N196` · `RULE-N232`/`N244`.
- **⚠️ ملاحظة تقنية مفتوحة (تُبلَّغ لـEMP-001 — `RULE-N267`):** `AGENTS.md` §2.7 يذكر أن إصلاح `RULE-N211` **«شريحة مستقلة»** (`docs/Inventory.md` §12.5 بند 10) — بطاقة Stage B تُثبت هل يُنفَّذ `RULE-N211` داخل `TASK-092` كـشريحة Stage B مستقلة بموافقة مكتوبة أم ببطاقة `TASK` منفصلة قبله.
- **دليل مراجعة المالك (Stage A — 7 خطوات):** في تقرير `mock-qa` (بوابة 0c — `مؤهل للمراجعة`) وسيُدرج مع صف `TASK-092` في `docs/MOCK-COVERAGE.md` (يحدّثه `agent-maintainer`) — تنبيه: تكلفة المحاكاة = `CostPrice` (`R-14`) · الوضع الحقيقي غير مسجَّل حتى Stage B.
- الحجم المقترح: **M–L** (عقد DTO + واجهة/Mock + شاشة تقرير في Stage A · إصلاح `RULE-N211` + BLL + Direct في Stage B) · الحساسية: **حساس** (مال/تقارير مالية) · الاعتمادية: `RULE-N211` (Stage B) · أولوية على أساس العيب `Major`.
