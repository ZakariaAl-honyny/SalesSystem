# G8 — الصناديق والمصروفات وسندات القبض والصرف

- **الترتيب:** 8 من 9 · **الاعتمادية:** G3, G5, G6 · **الحالة:** `awaiting-owner`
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
| `ISS-112` | `frmCRUDCExpensesMaster` (review) | Major | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | استهلاك `includeInactive` في التحميل والفلترة |
| `ISS-113` | `frmCRUDCExpensesMaster.Designer.cs` (review) | Minor | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | نقل `btnClearFilters` إلى `gbFilter` + تصحيح `Top` |
| `ISS-114` | `Expense.cs` + `CustomerReceipt.cs` (review) | Minor | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | تحديث تعليقَي `Cancel()` (`RULE-N263`) |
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

## بوابة الإغلاق
- [x] `dotnet build` — **`0 Errors`** بعد الموجة 5ب (`103` تحذيراً قائماً سابقاً)
- [x] اختبارات آلية — **`132/132` ناجحة** (`116` + `16` جديدة) — مُعاد تشغيلها بعد الموجة 5ب
- [ ] `code-reviewer` — الحكم الحالي `0 Blocker · 1 Major · 4 Minor` (Security `0/0/0`) · الـMajor (`ISS-112`) `Fixed` — بُني `0 Errors` · `132/132` مُعاد تشغيلها بعد الموجة 5ب — بانتظار المراجعة التفاضلية/اختبار المالك
- [ ] اختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 9 خطوات) — **لم يُنفَّذ بعد** ⇒ الحالة **`awaiting-owner`**
- [ ] العيوب المفتوحة `0` — `20` مُصلَح بانتظار اختبار المالك (`ISS-095`…`ISS-114`) · `10` مؤجَّل (`ISS-115`…`ISS-124` `Deferred`)
- [ ] رفع — **بانتظار موافقة المالك** (`RULE-N232`/`RULE-N244`) · الشريحة التالية: **`TASK-084`** (المستند العاكس باتجاهين)

---

## تحديث 2026-12-28 — الحالة الحالية قبل اختبار المالك

- الشاشة العامة الموحّدة `frmCashDocumentsMaster` (5 تركيبات T1–T5 + T6 معطّل) حلّت محلّ الشاشات الثلاث المؤرشفة (`docs/archive/dead-code-2026-12-28/`).
- بناء **0 Errors** · اختبارات **173/173** (`master @ 1936947`).
- تقارير/ميزات أحدث منطبقة بالشريحة: `TASK‑084` (العكس) · `TASK‑085` · `TASK‑086` (ربط الفاتورة) · `TASK‑087` (البيان التلقائي) · `TASK‑088` (تقارير جديدة + `frmCashReversalsReport`).
- اختبار المالك اليدوي: **لم يُنفَّذ بعد** — القائمة الحالية **23 خطوة** في `MANUAL-CHECKLIST.md` (محدَّثة 2026-12-28).
- الوضع الحقيقي: بانتظار **ترحيل المالك** (`CashReversals` + 6 أعمدة NULL — `RULE‑N216`).
- الحالة تبقى **`awaiting-owner`** حتى نتيجة المالك + اعتماد الرفع.
