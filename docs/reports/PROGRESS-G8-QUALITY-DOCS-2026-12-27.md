# تقرير EMP-008 — توثيق G8 (الوضع: `DOCS`) — 2026-12-27

- **المسار الرسمي:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System`
- **الشريحة:** `G8` — الصناديق والمصروفات وسندات القبض والصرف (`docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/`) · `master @ 8020030` · التغييرات في الشجرة
- **الحالة الموثَّقة:** **`awaiting-owner`** — اختبار المالك اليدوي **لم يُنفَّذ بعد** (لا `closed` ولا `Owner Approved`)
- **المُعِدّ:** `EMP-008` (منسّق المهام والتقارير)
- **الوضع:** `DOCS` — لا كود · لا `git` · لا حذف

---

## ⚠️ معوّق الكتابة (RULE-N267 · مبلَّغ لا مُتجاوَز)

**صفحة صلاحيتي (`docs/TASKS/**` + `docs/reports/**` فقط) رفضت كل ملفات `docs/QUALITY/**`:**

| المحاولة | النتيجة |
|---|---|
| `edit` → `docs/QUALITY/ISSUES-REGISTER.md` (إضافة `ISS-095`…`ISS-122`) | ❌ `Permission denied: edit` |
| `write` → `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/ISSUES.md` | ❌ `Permission denied: edit` |

⇒ **لم يُكتب أي ملف تحت `docs/QUALITY/**`**، وكل الملفات المطلوبة (8 ملفات) **جاهزة للنقل الحرفي** في الملاحق أدناه (يُنفَّذ عبر `orchestrator`/`agent-maintainer` أو بصلاحية تسمح بذلك).

**الملفات التي لم تُكتب (كاملة):**

1. `docs/QUALITY/ISSUES-REGISTER.md` — ملحق أ (إضافة 28 صفاً: `ISS-095`…`ISS-122`).
2. `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/ISSUES.md` — ملحق ب (استبدال كامل).
3. `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/SLICE-CARD.md` — ملحق ج (استبدال كامل).
4. `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/TESTS.md` — ملحق د (استبدال كامل).
5. `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/MANUAL-CHECKLIST.md` — ملحق هـ (استبدال كامل — 9 خطوات).
6. `docs/QUALITY/OVERVIEW/QUALITY-STATUS.md` — ملحق و (سطر `G8` فقط — السطر 18).
7. `docs/QUALITY/RELEASES/REL-001-MVP.md` — ملحق ز (سطر `G8` فقط — السطر 18).
8. `docs/QUALITY/ROUND-2026-12-27-FU.md` — ملحق ح (فقرة حالة G8 — تُلحق بعد سطر 5).

---

## ما تم التحقق منه (مقروء فعلاً)

- `docs/QUALITY/ISSUES-REGISTER.md` — الرأس (السكيمة 12 عموداً + الحالات المعتمدة) وآخر 12 صفاً (`ISS-083`…`ISS-094`) ⇒ الترقيم التالي **`ISS-095`**، والحالة المستخدمة للإصلاح غير المُختبَر هي `Fixed`، وللمؤجَّل `Deferred` مع `Closed In = —`.
- `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/` — 4 ملفات مبدئية (قوالب فارغة).
- `docs/QUALITY/MODULES/G7-ADJUSTMENTS-AND-RETURNS/` (`SLICE-CARD.md` · `TESTS.md`) — نموذج الإغلاق المرجعي للتنسيق (صفوف `ISS` · `TC` · بوابة الإغلاق).
- `docs/QUALITY/OVERVIEW/QUALITY-STATUS.md` · `docs/QUALITY/RELEASES/REL-001-MVP.md` · `docs/QUALITY/ROUND-2026-12-27-FU.md` — أسطر `G7` المرجعية فقط.

## ما لم يُتحقق

- أرقام حالة G8 (البناء/الاختبارات/المراجعة/القرارات) **منقولة كما وردت في التكليف** (لم أشغّل `dotnet` ولا `git` — لا صلاحية ولا `shell`).
- `git show --stat 8020030` لم يُنفَّذ.
- لم أفتح أي كود لمنتجات G8 (نطاق `DOCS` — التوثيق من التكليف).

---

## ملحق أ — صفوف تُضاف إلى نهاية جدول `docs/QUALITY/ISSUES-REGISTER.md` (بعد `ISS-094`)

```markdown
| `ISS-095` | `G8 / ExpenseService.CancelAsync` | `G8` | Business Logic (`RULE-N213` / `L-24`) | Blocker | `CancelAsync` يرمي `NullReferenceException` بعد حفظ الإلغاء (فلتر `QueryFilter` يُخفي الملغى) ⇒ الإلغاء يفشل دائماً في الوضع الحقيقي | قراءة السجل بعد الحفظ بفلتر `QueryFilter` يستثني الملغى | `G8` (`IgnoreQueryFilters` على القراءة + المعاملة تتراجع عند `Result.Failure` — `RULE-N213`) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-096` | `G8 / ExpenseService.GetByIdAsync + DeleteAsync + Expense` | `G8` | Business Logic | Major | المصروف الملغى غير مقروء في `GetByIdAsync`/`DeleteAsync` + حارس الكيان (`Expense.Cancel`) ميت لا يُستدعى | نفس سبب `ISS-095` (`QueryFilter`) + حارس في الكيان بلا مسار يستدعيه | `G8` (قراءة بـ`IgnoreQueryFilters` + حارس الإلغاء المزدوج في الكيان) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-097` | `G8 / عقد المصروفات (BLL + Desktop + Mock)` | `G8` | Contract (`RULE-N167`) | Major | عقد المصروفات بلا معامل `includeInactive` (BLL/Desktop/Mock) ⇒ لا سبيل لعرض الملغاة | المعامل غير مُعرَّض في العقد | `G8` (إضافة `includeInactive` في الواجهة/الخدمة/الغلاف/الـMock) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-098` | `G8 / 5 شاشات — cbFilterBy` | `G8` | UI UX (`L-07` / `L-21`) | Major | `cbFilterBy` في 5 شاشات مخالف معيار البحث المباشر | نمط قديم باقٍ بعد موجات التوحيد | `G8` (حذف `cbFilterBy` + بحث مباشر + `PlaceholderText`) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-099` | `G8 / بذور MockData + MockExpenseDesktopService` | `G8` | Parity (Mock) / بيانات محاكاة (`L-26` / `L-33` / `RULE-N264`) | Major | بذور Mock بمرجع معلّق (`CashBoxId=4`) وأسماء صناديق مخالفة للدليل | بذرة بمرجع غير موجود واسم قديم | `G8` (تصحيح المرجع والأسماء إلى هوية الدليل) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-100` | `G8 / CustomerReceiptService + ExpenseService + CashBoxService` | `G8` | Business Logic | Major | غياب الحرّاس المبكرة للإلغاء/التعطيل المزدوج (سند قبض · مصروف · صندوق) | لا حارس قبل بدء المعاملة | `G8` (حارس مبكر برسائل عربية: «السند ملغي بالفعل» · «المصروف ملغي بالفعل» · «الصندوق النقدي معطّل بالفعل») | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-101` | `G8 / سندات القبض والصرف — مفاتيح الطرف` | `G8` | Contract / Naming | Major | مفتاح الطرف غير موحّد (`Id` / `SupplierId` / `PartyId`) في عقود/بذور السندات ⇒ وُحِّد `PartyId` | تسمية غير موحّدة | `G8` (توحيد المفتاح `PartyId`) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-102` | `G8 / frmCRUDCustomerReceiptsMaster.Designer.cs` | `G8` | UI UX (`L-30`) | Major | بناء شاشة سند القبض بثلاثة صناديق + `TabIndex` مكررة + ترتيب مخالف | تخطيط قديم بلا مرجع التخطيط الموحّد | `G8` (قرار `G8-09` — الخيار أ: صندوق واحد «بيانات سند القبض» + ترتيب/إندكس `0..7`) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-103` | `G8 / frmCRUDCustomerReceiptsMaster.Designer.cs` | `G8` | UI UX (`L-05`) | Minor | `txtCode` بلا تعطيل/رمادي | حقل رمز غير موحّد مع `L-05` | `G8` (`Enabled = false` + `SystemColors.Control`) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-104` | `G8 / frmListCashBoxTransactions` | `G8` | UI UX / Data Integrity | Major | شاشة حركات الصندوق تبني من مصدرين فقط والرصيد محسوب على العرض المصفّى | مصدرا بيانات غير موحّدين + رصيد على الصفوف المعروضة | `G8` (المصدر الموحّد + الرصيد على المجموعة الكاملة) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-105` | `G8 / frmListCashBoxTransactions.cs` | `G8` | UI UX | Minor | `_ClearFilterInputs` بلا راية تهيئة + عدّ ملخص قديم | لا راية تهيئة عند المسح | `G8` (راية تهيئة + تحديث الملخص) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-106` | `G8 / شاشات المصروف والسند` | `G8` | UI Messaging (`L-20`) | Minor | نص «السند ملغي» لمصروف + خيار «لا شيء» مضلّل | نص منسوخ من شاشة السند | `G8` (نص صحيح + خيار غير مضلّل) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-107` | `G8 / تقارير G8` | `G8` | Data Integrity (`L-26` / `RULE-N254`) | Minor | عمودا «كود العميل/المورد» مشتقّان من `Id` | عمود مشتق بدل المعرّف الحقيقي | `G8` (عمود «الرقم» = المعرّف) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-108` | `G8 / Mock↔BLL` | `G8` | Parity (`RULE-N167`) | Minor | فروق حرّاس/نصوص Mock↔BLL | نص/حارس Mock غير مطابق للخدمة الحقيقية | `G8` (توحيد النصوص المرفوضة) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-109` | `G8 / كشف العميل (ReportRepository + MockCashBoxReportDesktopService)` | `G8` | Data Integrity (المال) | Major | كشف العميل يعرض «مردود مبيعات» بـ`TotalAmount` بدل صافي المرتجع (`SalesReturnNetAmount`) ⇒ اختلاف عن «أرصدة العملاء» | استخدام إجمالي المرتجع بدل الصافي | `G8` (بيت صيغة صافي المرتجع + استخدامها في الكشف) | `G8ReturnNetAmountTests` (6) | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-110` | `G8 / frmCRUDCExpensesMaster (حقل التصفية)` | `G8` | UI UX (`RULE-N193`) | Major | حقل تصفية المصروفات: `Enter` يبتلعه `AcceptButton` (تنفيذ الزر بدل التصفية) | غياب إعلان `Enter` مفتاحَ إدخال في `PreviewKeyDown` | `G8` (إعلان `Enter` مفتاح إدخال ⇒ التصفية لا تنفيذ الزر) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-111` | `G8 / frmAgingReport` | `G8` | UI Messaging | Minor | تقرير الأعمار: رسالة خطأ قد تكون فارغة | رسالة بلا نص عربي افتراضي | `G8` (نص عربي افتراضي) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-112` | `G8 / frmCRUDCExpensesMaster` | `G8` (review) | UI UX / Data (`L-26`) | Major | شاشة المصروفات لا تستهلك `includeInactive` ⇒ «الملغاة فقط» صفر دائماً والمصروف الملغى يختفي بعد الإلغاء | العقد أُضيف في `ISS-097` ولم تستهلكه الشاشة | `G8` (الموجة 5ب — استهلاك `includeInactive` في التحميل والفلترة) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-113` | `G8 / frmCRUDCExpensesMaster.Designer.cs` | `G8` (review) | UI UX (`RULE-N148` / `RULE-N62`) | Minor | `btnClearFilters` في `pnlSummary` لا `gbFilter` + موضعه `Top=-4` | نقل الزر إلى التخطيط القديم | `G8` (الموجة 5ب — نقل الزر إلى `gbFilter` وتصحيح الموضع) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-114` | `G8 / Expense.cs + CustomerReceipt.cs` | `G8` (review) | Docs / Contract comments | Minor | تعليقا `Cancel()` يخالفان قاعدة «المرحل ممنوع إلغاؤه» (`RULE-N263`) — توثيقي فقط | تعليق قديم بعد قاعدة 2026-12-26 | `G8` (الموجة 5ب — تحديث التعليقين) | — | ⏳ بانتظار اختبار المالك (G8) | `Fixed` | — |
| `ISS-115` | `G8 / frmCustomerStatement + PartyBalanceCalculator` | `G8` (review) | Architecture / Contracts | Minor | كشف العميل يُبنى من 3 عقود `GetAllAsync` بدل عقد كشف واحد (`PartyBalanceCalculator.BuildCustomerStatementAsync` قائم غير مستهلك) | عقد موحّد قائم بلا استهلاك | — (شريحة مستقلة لاحقة) | — | — | `Deferred` | — |
| `ISS-116` | `G8 / ReportNavigationHelper` | `G8` (review) | Docs / Helpers | Minor | `ReportNavigationHelper` مذكور في التوثيق وغير موجود في `Desktop/Helpers/` | ذكر بلا ملف مقابل | — (شريحة مستقلة لاحقة) | — | — | `Deferred` | — |
| `ISS-117` | `G8 / frmCRUDWarehouseMaster + frmBackup + frmCRUDCProductUnitMaster` | `G8` (review) | UI UX (`RULE-N193`) | Minor | نفس ثغرة `PreviewKeyDown` (`RULE-N193` — `AcceptButton` يبتلع `Enter`) في 3 شاشات | نفس سبب `ISS-110` ولم تُمسّ الشاشات الثلاث | — (شريحة مستقلة لاحقة) | — | — | `Deferred` | — |
| `ISS-118` | `G8 / ReportRepository.cs:374` | `G8` (review) | Naming / Quality | Minor | يستخدم الوسيط المسمّى `SupplierId:` — توحيده `PartyId` لاحقاً | تسمية غير موحّدة مع `ISS-101` | — (أول مساس لاحق) | — | — | `Deferred` | — |
| `ISS-119` | `G8 / MockCashBoxReportDesktopService` | `G8` (review) | Quality (`RULE-N169`) | Minor | بيت صيغة صافي المرتجع في طبقة الواجهة داخل صنف Mock — نقله إلى `Desktop/Helpers/` | الصيغة وُضعت في الـMock لا في بيت مساعدات | — (شريحة مستقلة لاحقة) | — | — | `Deferred` | — |
| `ISS-120` | `G8 / frmListCashBoxTransactions` | `G8` | UI UX | Minor | عمود «الحالة» وخيارا «مسودة/ملغي» بلا صفوف بعد توحيد المصدر | توحيد المصدر (`ISS-104`) أزال الصفوف المسودة/الملغاة — **قرار المالك** | — (قرار المالك) | — | — | `Deferred` | — |
| `ISS-121` | `G8 / frmCRUDCustomerReceiptsMaster.cs` | `G8` (review) | UI UX | Minor | الشاشة تنادي `ApplyUiTheme()` مرتين (المُنشئ + `Load`) | نداء مكرر | — (أول مساس لاحق) | — | — | `Deferred` | — |
| `ISS-122` | `G8 / SalesSystem.Tests` | `G8` (review) | Testing | Minor | لا تغطية آلية لقواعد الخدمة الجديدة (مشروع الاختبار بلا مرجع `Desktop`/بلا DB) | حدّ المشروع — التكامل يُغطّى باختبار المالك | — (دَين اختبار) | — | — | `Deferred` | — |
```

---

## ملحق ب — `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/ISSUES.md` (استبدال كامل)

```markdown
# عيوب المجموعة G8-CASHBOX-RECEIPTS-PAYMENTS

> التفاصيل الكاملة في `docs/QUALITY/ISSUES-REGISTER.md` — يُسجَّل هنا معرّف العيب وملخصه فقط.
> **الحالة:** `awaiting-owner` — اختبار المالك اليدوي **لم يُنفَّذ بعد** (`MANUAL-CHECKLIST.md` · 9 خطوات) · `0` عيب مفتوح (`20` مُصلَح بانتظار اختبار المالك · `8` مؤجَّل `Deferred`).

| Issue ID | الشاشة | الخطورة | الحالة | اختبار الحماية |
|---|---|---|---|---|
| `ISS-095` | `ExpenseService.CancelAsync` | Blocker | `Fixed` · بانتظار اختبار المالك | — (يدوي) |
| `ISS-096` | `ExpenseService.GetByIdAsync`/`DeleteAsync` + `Expense` | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-097` | عقد المصروفات (BLL/Desktop/Mock) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-098` | `cbFilterBy` في 5 شاشات | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-099` | بذور Mock (`CashBoxId=4` · أسماء صناديق) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-100` | حرّاس مبكرة (سند قبض · مصروف · صندوق) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-101` | مفتاح الطرف (`Id`/`SupplierId`/`PartyId` ⇒ `PartyId`) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-102` | `frmCRUDCustomerReceiptsMaster.Designer.cs` (صناديق/إندكس) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-103` | `txtCode` بلا تعطيل/رمادي | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-104` | `frmListCashBoxTransactions` (المصدر الموحّد/الرصيد) | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-105` | `_ClearFilterInputs` بلا راية تهيئة + الملخص | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-106` | نص «السند ملغي» لمصروف + خيار «لا شيء» | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-107` | عمودا «كود العميل/المورد» من `Id` | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-108` | فروق حرّاس/نصوص Mock↔BLL | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-109` | كشف العميل: صافي المرتجع (`SalesReturnNetAmount`) | Major | `Fixed` · بانتظار اختبار المالك | `G8ReturnNetAmountTests` (6) |
| `ISS-110` | حقل تصفية المصروفات: `Enter` يبتلعه `AcceptButton` | Major | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-111` | تقرير الأعمار: رسالة خطأ قد تكون فارغة | Minor | `Fixed` · بانتظار اختبار المالك | — |
| `ISS-112` | شاشة المصروفات لا تستهلك `includeInactive` | Major | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | — |
| `ISS-113` | `btnClearFilters` في `pnlSummary` لا `gbFilter` | Minor | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | — |
| `ISS-114` | تعليقا `Cancel()` يخالفان قاعدة «المرحل ممنوع إلغاؤه» | Minor | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | — |
| `ISS-115` | كشف العميل من 3 عقود بدل عقد واحد | Minor | `Deferred` | — |
| `ISS-116` | `ReportNavigationHelper` مذكور وغير موجود | Minor | `Deferred` | — |
| `ISS-117` | ثغرة `PreviewKeyDown` في 3 شاشات | Minor | `Deferred` | — |
| `ISS-118` | `ReportRepository.cs:374` وسيط `SupplierId:` | Minor | `Deferred` | — |
| `ISS-119` | بيت صافي المرتجع داخل Mock | Minor | `Deferred` | — |
| `ISS-120` | حركات الصندوق: «الحالة» بلا صفوف | Minor | `Deferred` | — |
| `ISS-121` | `ApplyUiTheme()` مرتين في سند القبض | Minor | `Deferred` | — |
| `ISS-122` | لا تغطية آلية لقواعد الخدمة الجديدة | Minor | `Deferred` | — |
```

---

## ملحق ج — `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/SLICE-CARD.md` (استبدال كامل)

```markdown
# G8 — الصناديق والمصروفات وسندات القبض والصرف

- **الترتيب:** 8 من 9 · **الاعتمادية:** G3, G5, G6 · **الحالة:** `awaiting-owner`
- **الشاشات الفعلية (6 + 5 تقارير):** `frmCRUDCashBoxMaster`, `frmListCashBoxTransactions`, `frmCRUDCExpensesMaster`, `frmCRUDCustomerReceiptsMaster`, `frmCRUDSupplierPaymentsMaster`, `frmCustomerStatement`
- **التقارير الأساسية:** `frmCashBoxSummaryReport`, `frmDailyClosureReport`, `frmCustomerBalanceReport`, `frmSupplierBalanceReport`, `frmAgingReport`
- **الحالة المقيسة (2026-12-27 — `master @ 8020030` + التغييرات في الشجرة):**
  - **البناء:** `0 Errors` (آخر بناء موحّد **قبل الموجة 5ب** — `103` تحذيراً قائماً قبل الشريحة) · يُعاد البناء الموحّد بعد الموجة 5ب.
  - **الاختبارات الآلية:** `dotnet test` = **`132/132` ناجحة** = `116` قائمة + **`16` جديدة** (`SalesSystem.Tests/G8/G8ReturnNetAmountTests.cs` = 6 · `SalesSystem.Tests/G8/G8DocumentStateRulesTests.cs` = 10) — **في انتظار بناء الموجة 5ب** (متوقّع إعادة `132/132`).
  - **المراجعة المستقلة (`code-reviewer`):** **`0 Blocker · 1 Major · 4 Minor`** · **Security Pass: `0/0/0`** — والـMajor (`ISS-112` — استهلاك `includeInactive` في شاشة المصروفات) **أُصلح في الموجة 5ب** (في الشجرة — بانتظار البناء/المراجعة التفاضلية).
  - **اختبار المالك اليدوي:** **لم يُنفَّذ بعد** (`MANUAL-CHECKLIST.md` — 9 خطوات) ⇒ الحالة **`awaiting-owner`** (لا `closed` ولا `Owner Approved`).
- **الكومِت/الفرع:** `master @ 8020030` والتغييرات في الشجرة (غير مرفوعة) · **لا رفع بلا موافقة المالك** (`RULE-N232`/`RULE-N244`).

## قرارات المالك (2026-12-27 — نصوصها الحرفية)
1. **G8‑09 — الخيار (أ):** «والموصى به أ تقريبا 99%» ⇒ دمج صندوقَي بيانات سند القبض في صندوق واحد + ترتيب/إندكس سند الصرف + إبقاء صندوق التخصيص وزرّ الترحيل (`ISS-102`).
2. **«المرحل ممنوع إلغاؤه. يتم عكسه»** ⇒ التنفيذ الآن في G8 · النطاق: **السندات + المصروفات** · **`TASK-084`** (المستند العاكس باتجاهين) **أول شريحة بعد G8**.
3. **المصروفات:** «إبقاء «إلغاء المستند» وحده» ⇒ حذف زرّ «حذف» وبند القائمة.
4. **G8‑N2:** «إصلاح كامل الآن» ⇒ المصدر الموحّد لحركات الصندوق + الرصيد على المجموعة الكاملة (`ISS-104`).
5. **سند الصرف يُنشأ مرحّلاً دائماً** ⇒ «نبقي كما هو (موصى به)» (لا إلغاء له حتى المستند العاكس).
6. **قاعدة العمل الجديد:** «العمل المتوازي داخل الشريحة» — مُسجَّلة في `docs/team/DIRECTION-PROTOCOL.md` (سطور 571–594).

## حالات الاختبار المرتبطة (`TC-G8-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G8-001` | سند قبض عميل + تخصيص + أثر الرصيد والصندوق + الإلغاء | Unit (جزئي) + Integration + Manual | الآلي: **جزئي** — `16` اختبار وحدة جديدة (`G8ReturnNetAmountTests` 6 · `G8DocumentStateRulesTests` 10) ضمن **`132/132`** (116 + 16) · اليدوي: **بانتظار المالك** (`Not Run`) |
| `TC-G8-002` | سند صرف مورد + تخصيص + أثر الرصيد والصندوق + الإلغاء | Unit (جزئي) + Integration + Manual | الآلي: **جزئي** — نفس الـ16 اختبار وحدة ضمن **`132/132`** · اليدوي: **بانتظار المالك** (`Not Run`) |
| `TC-G8-003` | المصروفات وحركات الصندوق والإقفال اليومي وأرصدة العملاء/الموردين | Manual | **بانتظار المالك** (`Not Run`) |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-095` | `ExpenseService.CancelAsync` | Blocker | `Fixed` · بانتظار اختبار المالك | `IgnoreQueryFilters` بعد الحفظ + تراجع المعاملة عند `Result.Failure` (`RULE-N213` / `L-24`) |
| `ISS-096` | `ExpenseService.GetByIdAsync`/`DeleteAsync` + `Expense` | Major | `Fixed` · بانتظار اختبار المالك | قراءة الملغى + حارس الإلغاء المزدوج في الكيان |
| `ISS-097` | عقد المصروفات (BLL/Desktop/Mock) | Major | `Fixed` · بانتظار اختبار المالك | إضافة `includeInactive` عبر الطبقات |
| `ISS-098` | `cbFilterBy` في 5 شاشات | Major | `Fixed` · بانتظار اختبار المالك | حذف `cbFilterBy` + بحث مباشر (`L-07`/`L-21`) |
| `ISS-099` | بذور Mock | Major | `Fixed` · بانتظار اختبار المالك | تصحيح `CashBoxId` والأسماء لهوية الدليل (`L-26`/`L-33` · `RULE-N264`) |
| `ISS-100` | حرّاس مبكرة | Major | `Fixed` · بانتظار اختبار المالك | رسائل «ملغي/معطّل بالفعل» |
| `ISS-101` | مفاتيح الطرف | Major | `Fixed` · بانتظار اختبار المالك | توحيد `PartyId` |
| `ISS-102` | `frmCRUDCustomerReceiptsMaster.Designer.cs` | Major | `Fixed` · بانتظار اختبار المالك | صندوق واحد «بيانات سند القبض» + `0..7` (الخيار أ) |
| `ISS-103` | `txtCode` | Minor | `Fixed` · بانتظار اختبار المالك | `Enabled = false` + `SystemColors.Control` (`L-05`) |
| `ISS-104` | `frmListCashBoxTransactions` | Major | `Fixed` · بانتظار اختبار المالك | المصدر الموحّد + الرصيد على المجموعة الكاملة (`G8-N2`) |
| `ISS-105` | `frmListCashBoxTransactions.cs` | Minor | `Fixed` · بانتظار اختبار المالك | راية تهيئة + تحديث الملخص |
| `ISS-106` | نصوص المصروف/السند | Minor | `Fixed` · بانتظار اختبار المالك | نص صحيح + خيار غير مضلّل |
| `ISS-107` | تقارير G8 | Minor | `Fixed` · بانتظار اختبار المالك | «الرقم» = المعرّف (`L-26` / `RULE-N254`) |
| `ISS-108` | Mock↔BLL | Minor | `Fixed` · بانتظار اختبار المالك | توحيد الحرّاس/النصوص (`RULE-N167`) |
| `ISS-109` | كشف العميل | Major | `Fixed` · بانتظار اختبار المالك | صافي المرتجع (`SalesReturnNetAmount`) بدل `TotalAmount` |
| `ISS-110` | `frmCRUDCExpensesMaster` (التصفية) | Major | `Fixed` · بانتظار اختبار المالك | `PreviewKeyDown` — `Enter` يصفّي لا ينفّذ الزر (`RULE-N193`) |
| `ISS-111` | `frmAgingReport` | Minor | `Fixed` · بانتظار اختبار المالك | نص رسالة عربي افتراضي |
| `ISS-112` | `frmCRUDCExpensesMaster` (review) | Major | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | استهلاك `includeInactive` في التحميل والفلترة |
| `ISS-113` | `frmCRUDCExpensesMaster.Designer.cs` (review) | Minor | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | نقل `btnClearFilters` إلى `gbFilter` + تصحيح `Top` |
| `ISS-114` | `Expense.cs` + `CustomerReceipt.cs` (review) | Minor | `Fixed` (الموجة 5ب) · بانتظار اختبار المالك | تحديث تعليقَي `Cancel()` (`RULE-N263`) |
| `ISS-115` | `frmCustomerStatement` + `PartyBalanceCalculator` | Minor | `Deferred` | عقد كشف واحد بدل 3 عقود `GetAllAsync` |
| `ISS-116` | `ReportNavigationHelper` | Minor | `Deferred` | مذكور في التوثيق وغير موجود في `Desktop/Helpers/` |
| `ISS-117` | 3 شاشات (`frmCRUDWarehouseMaster` · `frmBackup` · `frmCRUDCProductUnitMaster`) | Minor | `Deferred` | ثغرة `PreviewKeyDown` (`RULE-N193`) |
| `ISS-118` | `ReportRepository.cs:374` | Minor | `Deferred` | وسيط مسمّى `SupplierId:` ⇒ `PartyId` |
| `ISS-119` | `MockCashBoxReportDesktopService` | Minor | `Deferred` | بيت صافي المرتجع ⇒ `Desktop/Helpers/` |
| `ISS-120` | `frmListCashBoxTransactions` | Minor | `Deferred` | «الحالة» بلا صفوف بعد توحيد المصدر (قرار المالك) |
| `ISS-121` | `frmCRUDCustomerReceiptsMaster.cs` | Minor | `Deferred` | `ApplyUiTheme()` مرتين |
| `ISS-122` | `SalesSystem.Tests` | Minor | `Deferred` | لا تغطية آلية لقواعد الخدمة الجديدة |

## بوابة الإغلاق
- [x] `dotnet build` — **`0 Errors`** (آخر بناء موحّد قبل الموجة 5ب · `103` تحذيراً قائماً سابقاً) — يُعاد بعد الموجة 5ب
- [x] اختبارات آلية — **`132/132` ناجحة** (`116` + `16` جديدة) — يُعاد بعد بناء الموجة 5ب
- [ ] `code-reviewer` — الحكم الحالي `0 Blocker · 1 Major · 4 Minor` (Security `0/0/0`) · الـMajor (`ISS-112`) أُصلح في الشجرة (الموجة 5ب) — بانتظار البناء/المراجعة التفاضلية
- [ ] اختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 9 خطوات) — **لم يُنفَّذ بعد** ⇒ الحالة **`awaiting-owner`**
- [ ] العيوب المفتوحة `0` — `20` مُصلَح بانتظار اختبار المالك (`ISS-095`…`ISS-114`) · `8` مؤجَّل (`ISS-115`…`ISS-122` `Deferred`)
- [ ] رفع — **بانتظار موافقة المالك** (`RULE-N232`/`RULE-N244`) · الشريحة التالية: **`TASK-084`** (المستند العاكس باتجاهين)
```

---

## ملحق د — `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/TESTS.md` (استبدال كامل)

```markdown
# حالات اختبار المجموعة G8-CASHBOX-RECEIPTS-PAYMENTS

> المرجع: `SLICE-CARD.md` · كود الاختبارات الآلية في `SalesSystem/SalesSystem.Tests/`.
> **الحالة:** `awaiting-owner` — اختبار المالك اليدوي **لم يُنفَّذ بعد** (`MANUAL-CHECKLIST.md`).

| Test ID | النوع | الوصف | الحالة | آخر نتيجة |
|---|---|---|---|---|
| `TC-G8-001` | Unit (جزئي) + Integration + Manual | سند قبض عميل + تخصيص + أثر الرصيد والصندوق + الإلغاء | الآلي: **جزئي** · اليدوي: `Not Run` | الآلي: `16` اختبار وحدة جديدة (`G8/G8ReturnNetAmountTests.cs` 6 · `G8/G8DocumentStateRulesTests.cs` 10) ضمن **`132/132`** (`116` قائمة + `16`) · اليدوي: **بانتظار المالك** |
| `TC-G8-002` | Unit (جزئي) + Integration + Manual | سند صرف مورد + تخصيص + أثر الرصيد والصندوق + الإلغاء | الآلي: **جزئي** · اليدوي: `Not Run` | الآلي: نفس الـ`16` اختبار وحدة ضمن **`132/132`** · اليدوي: **بانتظار المالك** |
| `TC-G8-003` | Manual | المصروفات وحركات الصندوق والإقفال اليومي وأرصدة العملاء/الموردين | `Not Run` | **بانتظار المالك** (`MANUAL-CHECKLIST.md`) |
| `Suite` | Unit | مجموعة `SalesSystem.Tests` — `116` قائمة + `16` اختبار G8 الجديدة | `Passed` | **`132/132`** · 0 Failed · 0 Skipped — **في انتظار إعادة البناء/التشغيل بعد الموجة 5ب** (متوقّع إعادة `132/132`) |

## الاختبارات الآلية الجديدة (`16` اختبار — `Unit`)

| الملف | العدد | ما يغطّيه |
|---|---|---|
| `SalesSystem/SalesSystem.Tests/G8/G8ReturnNetAmountTests.cs` | `6` | صيغة **صافي المرتجع** (`SalesReturnNetAmount`) المستخدمة في «مردود مبيعات» بكشف العميل (`ISS-109`) |
| `SalesSystem/SalesSystem.Tests/G8/G8DocumentStateRulesTests.cs` | `10` | **حالات الكيانات** — حرّاس السند/المصروف/الصندوق (الإلغاء/التعطيل المزدوج — `ISS-096`/`ISS-100`) |

> **ملاحظة:** حدّ المشروع (بلا مرجع `Desktop` وبلا قاعدة بيانات) يمنع تغطية آلية لقواعد الخدمة الجديدة (`ISS-122` · `Deferred`) — ويُغطّى التكامل والأثر المالي/المخزني باختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 9 خطوات). **النتيجة (2026-12-27):** `132/132` ناجحة · **الاختبار اليدوي لم يُنفَّذ بعد** ⇒ الحالة `awaiting-owner` (لا `closed`).
```

---

## ملحق هـ — `docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/MANUAL-CHECKLIST.md` (استبدال كامل — 9 خطوات)

```markdown
# قائمة الاختبار اليدوي للمالك — G8-CASHBOX-RECEIPTS-PAYMENTS

> تُنفَّذ بيد المالك وحده داخل تطبيق WinForms (الوكلاء لا يفتحون الواجهة).
> تحقّق من سياسة الرسائل: حقل ناقص Inline · رفض عمل سياقي · خطأ تقني Dialog · نجاح `clsDialogs.Success` · تأكيد حساس افتراضه «لا».
> **الحالة:** `awaiting-owner` — **لم تُنفَّذ بعد** · `9` خطوات.

| # | الشاشة | الخطوة | المتوقع | النتيجة |
|---|---|---|---|---|
| 1 | دليل الصناديق (`frmCRUDCashBoxMaster`) | بحث مباشر (اسم/رقم) بلا «تصفية بـ» · `txtCode` رمادي معطّل · «معطّل» ثم «مسح التصفية» · تعطيل معطّل | لا `cbFilterBy` · `txtCode` معطّل رمادي (`L-05`) · الشبكة = الملخص بعد المسح · تعطيل المعطّل ⇒ «الصندوق النقدي معطّل بالفعل» | ☐ بانتظار المالك |
| 2 | حركات الصندوق (`frmListCashBoxTransactions`) | حركات من كل المصادر · «الرصيد» ثابت مع أي تصفية · «الرصيد الجاري» على التسلسل الكامل · `Enter` يفتح المستند الصحيح **ويحدّد سند الصرف** · «مسح التصفية» داخل `gbFilter` · النطاق «إلى» شامل اليوم | المصدر الموحّد (كل Sources) · الرصيد على المجموعة الكاملة لا على المصفّى · الرصيد الجاري على التسلسل الكامل · `Enter` يفتح المستند الصحيح (سند الصرف محدَّد) · `btnClearFilters` داخل `gbFilter` · «إلى» شامل اليوم | ☐ بانتظار المالك |
| 3 | المصروفات (1) (`frmCRUDCExpensesMaster`) | لا زرّ «حذف» ولا بند «حذف» · «إلغاء المستند» + `F4` للترحيل · بحث مباشر (رقم/بيان/صندوق/مبلغ) و`Enter` في الحقل يصفّي لا ينفّذ الزر | لا «حذف» (قرار المالك: «إبقاء «إلغاء المستند» وحده») · «إلغاء المستند» و`F4` للترحيل · بحث مباشر · `Enter` في حقل التصفية يصفّي ولا ينفّذ الزر (`RULE-N193` — `ISS-110`) | ☐ بانتظار المالك |
| 4 | المصروفات (2) | إلغاء مسودة ⇒ يختفي من العرض الافتراضي ويظهر في «الملغاة فقط»/«الحالة = ملغي» · إلغاء ملغى ⇒ «المصروف ملغي بالفعل.» | يختفي من الافتراضي ويظهر في «الملغاة فقط» (`includeInactive` — `ISS-112`) · الإلغاء الثاني ⇒ «المصروف ملغي بالفعل.» (`ISS-100`) · لا استثناء `NullReferenceException` (`ISS-095`) | ☐ بانتظار المالك |
| 5 | المصروفات (3) | مصروف مُرحَّل ⇒ «إلغاء المستند» معطّل · والنداء يرد بالرسالة | «إلغاء المستند» معطّل للمرحّل · النداء ⇒ «لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس» (`RULE-N263`) | ☐ بانتظار المالك |
| 6 | سند القبض (1) (`frmCRUDCustomerReceiptsMaster`) | صندوق واحد «بيانات سند القبض» · الترتيب: العميل ← المبلغ+التفقيط ← الصندوق+«افتراضي» ← طريقة الدفع ← التاريخ ← رقم السند ← البيان · `Enter`/`Tab` بهذا الترتيب · «تخصيص السند للفواتير» و«ترحيل» كما هما | صندوق واحد «بيانات سند القبض» (الخيار أ — `G8‑09` / `ISS-102`) · الترتيب المذكور و`TabIndex` `0..7` بلا تكرار · `Enter`/`Tab` يسيران بهذا الترتيب · التخصيص والترحيل كما هما | ☐ بانتظار المالك |
| 7 | سند القبض (2) + سند الصرف (`frmCRUDSupplierPaymentsMaster`) | بحث مباشر في الشاشتين · سند قبض مُرحَّل: زرّ الإلغاء + قائمة السياق معطّلان · سند صرف مرحّل | لا `cbFilterBy` في الشاشتين · سند القبض المُرحَّل: زرّ الإلغاء وبند السياق معطّلان والنص «لا يمكن إلغاء سند قبض مُرحَّل — يجب عكسه بمستند عكس» · سند الصرف: «لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس» (وسنده دائماً مرحّل — يُبقى كما هو) | ☐ بانتظار المالك |
| 8 | كشف العميل + التقارير الخمسة | كشف العميل (مردود مبيعات = صافي المرتجع) · أرصدة العملاء/الموردين والأعمار: عمود «الرقم» = المعرّف بلا «كود» مكرر · ملخص الصندوق = `GetBalanceAsync` · الإقفال اليومي تنبيهه ظاهر · تصدير Excel لا ملف رؤوس فقط | «مردود مبيعات» = صافي المرتجع (`SalesReturnNetAmount` — `ISS-109`) ومطابق لـ«أرصدة العملاء» · عمود «الرقم» = المعرّف بلا عمود «كود» مكرر (`ISS-107` · `RULE-N254`) · ملخص الصندوق = رصيد `GetBalanceAsync` · تنبيه الإقفال اليومي ظاهر · تصدير Excel فيه صفوف لا رؤوس فقط · رسالة الأعمار لا تكون فارغة (`ISS-111`) | ☐ بانتظار المالك |
| 9 | انحدار + معرفات | أرقام المعرّفات ظاهرة في كل الشبكات · حركات G1–G7 الأساسية سليمة | عمود «الرقم» = المفتاح الأساسي من قاعدة البيانات في كل شبكة (`RULE-N254`) · بيع/شراء/مرتجع/تسوية/رصيد افتتاحي تعمل كالمعتاد | ☐ بانتظار المالك |

> **النتيجة:** ☐ لم تُنفَّذ بعد ⇒ الحالة **`awaiting-owner`** (لا `closed` ولا `Owner Approved` قبل نتيجة المالك + اعتماد الرفع المكتوب).
```

---

## ملحق و — `docs/QUALITY/OVERVIEW/QUALITY-STATUS.md` (السطر 18 فقط — `G8`)

استبدل:
```markdown
| **G8** | [SLICE-CARD](../MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/SLICE-CARD.md) | `Planned` | `0` |
```
بـ:
```markdown
| **G8** | [SLICE-CARD](../MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/SLICE-CARD.md) | `awaiting-owner` · `code-reviewer`: `0 Blocker · 1 Major · 4 Minor` · Security `0/0/0` — الـMajor (`ISS-112`) أُصلح في الموجة 5ب (في الشجرة) · اختبار المالك اليدوي لم يُنفَّذ (2026-12-27) | `0` (`20` مُصلَح بانتظار اختبار المالك · `8` مؤجَّل) |
```

---

## ملحق ز — `docs/QUALITY/RELEASES/REL-001-MVP.md` (السطر 18 فقط — `G8`)

استبدل:
```markdown
| **G8** | الصناديق والمصروفات وسندات القبض والصرف | `Planned` | — | — | — | — |
```
بـ:
```markdown
| **G8** | الصناديق والمصروفات وسندات القبض والصرف | `awaiting-owner` (اختبار المالك اليدوي لم يُنفَّذ — `0` عيب مفتوح: `20` مُصلَح بانتظار الاختبار · `8` مؤجَّل) | `0 Errors` (آخر بناء موحّد قبل الموجة 5ب) | `132/132 Passed` (`116` + `16` جديدة) | `0 Blocker · 1 Major · 4 Minor` (Security `0/0/0` — الـMajor أُصلح في الموجة 5ب) | ☐ بانتظار المالك |
```

---

## ملحق ح — `docs/QUALITY/ROUND-2026-12-27-FU.md` (فقرة حالة G8 — تُلحق بعد سطر 5)

```markdown
> **حالة G8 (2026-12-27 — `master @ 8020030` + التغييرات في الشجرة):** **`awaiting-owner`** — البناء **`0 Errors`** (آخر بناء موحّد قبل الموجة 5ب · `103` تحذيراً قائماً سابقاً) · الاختبارات الآلية **`132/132` ناجحة** = `116` قائمة + **`16` جديدة** (`G8/G8ReturnNetAmountTests.cs` 6 · `G8/G8DocumentStateRulesTests.cs` 10) — في انتظار بناء الموجة 5ب (متوقّع إعادة `132/132`) · المراجعة المستقلة: **`0 Blocker · 1 Major · 4 Minor`** · Security `0/0/0` — الـMajor (`ISS-112`) أُصلح في الموجة 5ب (في الشجرة) · **اختبار المالك اليدوي لم يُنفَّذ بعد** (`docs/QUALITY/MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/MANUAL-CHECKLIST.md` — 9 خطوات) · العيوب: `20` مُصلَح بانتظار اختبار المالك (`ISS-095`…`ISS-114`) · `8` مؤجَّل `Deferred` (`ISS-115`…`ISS-122`) · **لا `closed` ولا رفع بلا اختبار المالك وموافقته** · الشريحة التالية: **`TASK-084`** (المستند العاكس باتجاهين).
```

---

## سطر القياس

**قراءات: 19 · بحث: 3** (`grep` × 3 على `ISSUES-REGISTER` · `QUALITY-STATUS` · `REL-001-MVP`/`ROUND` — بلا `shell` وبلا `git`) · **ملفات مكتوبة: 1** (`docs/reports/PROGRESS-G8-QUALITY-DOCS-2026-12-27.md`) · **ملفات مرفوضة بالصلاحية: 8** (`docs/QUALITY/**`).
