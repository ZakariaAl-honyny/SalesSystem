# G8 — الصناديق والمصروفات وسندات القبض والصرف

- **الترتيب:** 8 من 9 · **الاعتمادية:** G3, G5, G6 · **الحالة:** `Owner Approved` (اعتماد المالك 2026-12-28 — التفاصيل النهائية في قسم «الإغلاق النهائي — 2026-12-28» أسفل)
- **الشاشات الفعلية (6 + 5 تقارير):** `frmCRUDCashBoxMaster`, `frmListCashBoxTransactions`, `frmCRUDCExpensesMaster`, `frmCRUDCustomerReceiptsMaster`, `frmCRUDSupplierPaymentsMaster`, `frmCustomerStatement`
- **التقارير الأساسية:** `frmCashBoxSummaryReport`, `frmDailyClosureReport`, `frmCustomerBalanceReport`, `frmSupplierBalanceReport`, `frmAgingReport`
- **الحالة المقيسة (2026-12-27 — `master @ 8020030` + التغييرات في الشجرة):**
  - **البناء:** `dotnet build` بعد الموجة 5ب = **`0 Errors`** (`103` تحذيراً قائماً قبل الشريحة).
  - **الاختبارات الآلية:** `dotnet test` بعد الموجة 5ب = **`132/132` ناجحة** = `116` قائمة + **`16` جديدة** (`SalesSystem.Tests/G8/G8ReturnNetAmountTests.cs` = 6 · `SalesSystem.Tests/G8/G8DocumentStateRulesTests.cs` = 10) — مُعاد تشغيلها بعد الموجة 5ب.
  - **المراجعة المستقلة (`code-reviewer`):** **`0 Blocker · 1 Major · 4 Minor`** · **Security Pass: `0/0/0`** — والـMajor (`ISS-112` — استهلاك `includeInactive` في شاشة المصروفات) **Fixed — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب**.
  - **اختبار المالك اليدوي:** **لم يُنفَّذ بعد** (`MANUAL-CHECKLIST.md` — 9 خطوات) ⇒ الحالة **`awaiting-owner`** (لم تُغلق ولم تُعتمد من المالك بعد).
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
| `TC-G8-001` | سند قبض عميل + تخصيص + أثر الرصيد والصندوق + الإلغاء | Unit (جزئي) + Integration + Manual | الآلي: **جزئي** — `16` اختبار وحدة جديدة (`G8ReturnNetAmountTests` 6 · `G8DocumentStateRulesTests` 10) ضمن **`173/173`** · اليدوي: ✅ **اعتماد المالك 2026-12-28** |
| `TC-G8-002` | سند صرف مورد + تخصيص + أثر الرصيد والصندوق + الإلغاء | Unit (جزئي) + Integration + Manual | الآلي: **جزئي** — نفس الـ16 اختبار وحدة ضمن **`173/173`** · اليدوي: ✅ **اعتماد المالك 2026-12-28** |
| `TC-G8-003` | المصروفات وحركات الصندوق والإقفال اليومي وأرصدة العملاء/الموردين | Manual | ✅ **اعتماد المالك 2026-12-28** (`MANUAL-CHECKLIST.md` — 23 خطوة) |

> **ملاحظة مؤرخة (2026-12-28):** عمود «الحالة» أعلاه مُحدَّث للنهائي — كان الآلي `132/132` واليدوي «بانتظار المالك» (`Not Run`) قبل اكتمال الإغلاق (التاريخ محفوظ في قسم «تحديث 2026-12-28» أدناه).

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-095` | `ExpenseService.CancelAsync` | Blocker | `Closed` · ✅ اعتماد المالك 2026-12-28 | `IgnoreQueryFilters` بعد الحفظ + تراجع المعاملة عند `Result.Failure` (`RULE-N213` / `L-24`) |
| `ISS-096` | `ExpenseService.GetByIdAsync`/`DeleteAsync` + `Expense` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | قراءة الملغى + حارس الإلغاء المزدوج في الكيان |
| `ISS-097` | عقد المصروفات (BLL/Desktop/Mock) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | إضافة `includeInactive` عبر الطبقات |
| `ISS-098` | `cbFilterBy` في 5 شاشات | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | حذف `cbFilterBy` + بحث مباشر (`L-07`/`L-21`) |
| `ISS-099` | بذور Mock | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | تصحيح `CashBoxId` والأسماء لهوية الدليل (`L-26`/`L-33` · `RULE-N264`) |
| `ISS-100` | حرّاس مبكرة | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | رسائل «ملغي/معطّل بالفعل» |
| `ISS-101` | مفاتيح الطرف | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | توحيد `PartyId` |
| `ISS-102` | `frmCRUDCustomerReceiptsMaster.Designer.cs` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | صندوق واحد «بيانات سند القبض» + `0..7` (الخيار أ) |
| `ISS-103` | `txtCode` | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | `Enabled = false` + `SystemColors.Control` (`L-05`) |
| `ISS-104` | `frmListCashBoxTransactions` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | المصدر الموحّد + الرصيد على المجموعة الكاملة (`G8-N2`) |
| `ISS-105` | `frmListCashBoxTransactions.cs` | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | راية تهيئة + تحديث الملخص |
| `ISS-106` | نصوص المصروف/السند | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | نص صحيح + خيار غير مضلّل |
| `ISS-107` | تقارير G8 | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | «الرقم» = المعرّف (`L-26` / `RULE-N254`) |
| `ISS-108` | Mock↔BLL | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | توحيد الحرّاس/النصوص (`RULE-N167`) |
| `ISS-109` | كشف العميل | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | صافي المرتجع (`SalesReturnNetAmount`) بدل `TotalAmount` |
| `ISS-110` | `frmCRUDCExpensesMaster` (التصفية) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | `PreviewKeyDown` — `Enter` يصفّي لا ينفّذ الزر (`RULE-N193`) |
| `ISS-111` | `frmAgingReport` | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | نص رسالة عربي افتراضي |
| `ISS-112` | `frmCRUDCExpensesMaster` (review) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | استهلاك `includeInactive` في التحميل والفلترة |
| `ISS-113` | `frmCRUDCExpensesMaster.Designer.cs` (review) | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | نقل `btnClearFilters` إلى `gbFilter` + تصحيح `Top` |
| `ISS-114` | `Expense.cs` + `CustomerReceipt.cs` (review) | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | تحديث تعليقَي `Cancel()` (`RULE-N263`) |
| `ISS-115` | `frmCustomerStatement` + `PartyBalanceCalculator` | Minor | `Deferred` | عقد كشف واحد بدل 3 عقود `GetAllAsync` |
| `ISS-116` | `ReportNavigationHelper` | Minor | `Deferred` | مذكور في التوثيق وغير موجود في `Desktop/Helpers/` |
| `ISS-117` | 3 شاشات (`frmCRUDWarehouseMaster` · `frmBackup` · `frmCRUDCProductUnitMaster`) | Minor | `Deferred` | ثغرة `PreviewKeyDown` (`RULE-N193`) |
| `ISS-118` | `ReportRepository.cs:374` | Minor | `Deferred` | وسيط مسمّى `SupplierId:` ⇒ `PartyId` |
| `ISS-119` | `MockCashBoxReportDesktopService` | Minor | `Deferred` | بيت صافي المرتجع ⇒ `Desktop/Helpers/` |
| `ISS-120` | `frmListCashBoxTransactions` | Minor | `Deferred` | «الحالة» بلا صفوف بعد توحيد المصدر (قرار المالك) |
| `ISS-121` | `frmCRUDCustomerReceiptsMaster.cs` | Minor | `Deferred` | `ApplyUiTheme()` مرتين |
| `ISS-122` | `SalesSystem.Tests` | Minor | `Deferred` | لا تغطية آلية لقواعد الخدمة الجديدة |
| `ISS-123` | `frmCRUDCExpensesMaster` | Minor | `Deferred` | مقام عدّاد «من X» يبقى شاملاً للملغي المحمَّل بعد العودة من «الملغاة فقط» إلى العرض الافتراضي (بصري فقط — «المعروض» صحيح) |
| `ISS-124` | `frmListCashBoxTransactions` | Minor | `Deferred` | `gbFilter` مزدحم بعد نقل `btnClearFilters` إليه (حقل البحث 730→620) — قد يظهر `Placeholder` الطويل مقتطعاً |

## بوابة الإغلاق — محدَّثة نهائياً (2026-12-28 · `Owner Approved`)
- [x] `dotnet build` — **`0 Errors`** (`102` تحذيراً قائماً) عند `master @ 801d149` (والسابق: `0 Errors` بعد الموجة 5ب — `103` تحذيراً قائماً)
- [x] اختبارات آلية — **`173/173` ناجحة** (والسابق: `132/132` بعد الموجة 5ب)
- [x] `code-reviewer` — `0 Blocker · 1 Major (مُؤجَّل إلى TASK‑090 بقرار المالك 2026-12-28) · 4 Minor (أُصلحت)` · Security Pass `0/0/0`
- [x] اختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 23 خطوة) — ✅ **اعتماد المالك 2026-12-28** — نصّه: «قمت بالاختبار اليدوي، كل شيء تمام»
- [x] العيوب المفتوحة `0` — `20` مغلق (`ISS-095`…`ISS-114` `Closed` · ✅ اعتماد المالك 2026-12-28 · `Closed In: REL-001-MVP`) · `10` مؤجَّل (`ISS-115`…`ISS-124` `Deferred` · لا تُغلق)
- [x] رفع — على `origin/master` حتى **`master @ 801d149`** (الرفع التالي: بعد سؤال المالك — `RULE-N232`/`RULE-N244`) · الشريحة التالية: **`TASK-084`** (المستند العاكس باتجاهين) · ثم `TASK-090`

> **ملاحظة مؤرخة (2026-12-28):** البوابة الأصلية (قبل اعتماد المالك) كانت: بناء `0 Errors` بعد الموجة 5ب · اختبارات `132/132` · مراجعة `0 Blocker · 1 Major (ISS-112) · 4 Minor` · اختبار المالك «لم يُنفَّذ» · `awaiting-owner` — التاريخ محفوظ في قسم «تحديث 2026-12-28» أدناه.

---

## تحديث 2026-12-28 — الحالة الحالية قبل اختبار المالك

- الشاشة العامة الموحّدة `frmCashDocumentsMaster` (5 تركيبات T1–T5 + T6 معطّل) حلّت محلّ الشاشات الثلاث المؤرشفة (`docs/archive/dead-code-2026-12-28/`).
- بناء **0 Errors** · اختبارات **173/173** (`master @ 1936947`).
- تقارير/ميزات أحدث منطبقة بالشريحة: `TASK‑084` (العكس) · `TASK‑085` · `TASK‑086` (ربط الفاتورة) · `TASK‑087` (البيان التلقائي) · `TASK‑088` (تقارير جديدة + `frmCashReversalsReport`).
- اختبار المالك اليدوي: **لم يُنفَّذ بعد** — القائمة الحالية **23 خطوة** في `MANUAL-CHECKLIST.md` (محدَّثة 2026-12-28).
- الوضع الحقيقي: بانتظار **ترحيل المالك** (`CashReversals` + 6 أعمدة NULL — `RULE‑N216`).
- الحالة تبقى **`awaiting-owner`** حتى نتيجة المالك + اعتماد الرفع.

---

## الإغلاق النهائي — 2026-12-28 (`Owner Approved`)

- **الحالة:** ✅ **`Owner Approved`** — اعتماد المالك 2026-12-28 بعد إكمال الاختبار اليدوي (`23/23` خطوة)، نصّه الحرفي: «قمت بالاختبار اليدوي، كل شيء تمام».
- **الحالة المقيسة (2026-12-28 — نهائية):**
  - **النسخة:** `master @ 801d149`.
  - **البناء:** `dotnet build` ⇒ **`0 Errors`** (`102` تحذيراً قائماً).
  - **الاختبارات الآلية:** **`173/173` ناجحة**.
  - **المراجعة المستقلة (`code-reviewer`):** **`0 Blocker · 1 Major · 4 Minor`** · **Security Pass `0/0/0`** — الـMajor (`RULE‑N172` — ازدواج الدوال المكرّرة في عناصر `CashDocuments/Controls`) **مُؤجَّل إلى `TASK‑090`** بقرار المالك 2026-12-28 («شريحة تالية مستقلة») · الـ4 Minor **أُصلحت**.
  - **اختبار المالك اليدوي:** ✅ **اعتماد المالك 2026-12-28** — `MANUAL-CHECKLIST.md` (23 خطوة).
- **تغييرات نهائية بعد كتابة القائمة/البطاقة (تعكسها الوثائق — مؤرخة 2026-12-28):**
  - **حُذف «الطرف الثالث»:** `cmbThirdParty` أُزيل من العناصر الأربعة (`ctrlExpenseEditor` · `ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor`) وعمود `colThirdParty` أُزيل من شبكة `frmCashDocumentsMaster` (صارت 10 أعمدة، «الرقم» `colId` أولاً من اليمين) — الحقول تُرسل `null`؛ بقي `cmbCashBox` و`cmbPaymentMethod` (كومِت `4defda3`).
  - **أُضيف `txtInvoiceId`:** في `ctrlCustomerReceiptEditor` (T1) و`ctrlSupplierPaymentEditor` (T2) بجوار حقل الفاتورة المرتبطة — خانة ID رمادية قراءة‑فقط بنمط `txtPartyId` (كومِت `6fee50a`) + إصلاح `_loadedInvoiceId` في T1.
  - **بذور المحاكاة:** 8 فواتير بيع مُرحَّلة (Id `8..15`) + 4 شراء (Id `5..8`).
- **الكومِتات الرئيسية:** `8020030` (حالة G8 بعد الموجة 5ب) · `f8c614b` (حفظ قبل تقسيم الشاشة) · `1936947` · `2b74043` · `7caf12b` (`TASK‑089` — العناصر الأربعة + تنظيف الشل) · `4defda3` (حذف الطرف الثالث) · `6fee50a` (`txtInvoiceId` + إصلاح `_loadedInvoiceId`) · **`master @ 801d149`** عند الاعتماد.
- **العيوب:** المفتوحة `0` — `20` مغلق (`ISS-095`…`ISS-114` · `Closed` · `Closed In: REL-001-MVP`) · `10` مؤجَّل (`ISS-115`…`ISS-124` · `Deferred`).
- **ملاحظة الترحيل المتبقية على المالك (`RULE‑N216`):** الوضع الحقيقي **لا يعمل قبل تطبيق المالك للترحيل** (`CashReversals` + 6 أعمدة NULL) — الاعتماد الحالي على المحاكاة (`UseMockData = true`).
- **التالي:** `TASK‑084` (المستند العاكس باتجاهين) · `TASK‑090` (استخراج الدوال المكرّرة — الـMajor المؤجَّل).
