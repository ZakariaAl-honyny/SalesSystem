# عيوب المجموعة G8-CASHBOX-RECEIPTS-PAYMENTS

> التفاصيل الكاملة في `docs/QUALITY/ISSUES-REGISTER.md` — يُسجَّل هنا معرّف العيب وملخصه فقط.
> **الحالة:** `awaiting-owner` — اختبار المالك اليدوي **لم يُنفَّذ بعد** (`MANUAL-CHECKLIST.md` · 9 خطوات) · `0` عيب مفتوح (`20` مُصلَح بانتظار اختبار المالك · `10` مؤجَّل `Deferred`).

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
| `ISS-112` | شاشة المصروفات لا تستهلك `includeInactive` | Major | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | — |
| `ISS-113` | `btnClearFilters` في `pnlSummary` لا `gbFilter` | Minor | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | — |
| `ISS-114` | تعليقا `Cancel()` يخالفان قاعدة «المرحل ممنوع إلغاؤه» | Minor | `Fixed` — بُني 0 Errors · 132/132 مُعاد تشغيلها بعد الموجة 5ب · بانتظار اختبار المالك | — |
| `ISS-115` | كشف العميل من 3 عقود بدل عقد واحد | Minor | `Deferred` | — |
| `ISS-116` | `ReportNavigationHelper` مذكور وغير موجود | Minor | `Deferred` | — |
| `ISS-117` | ثغرة `PreviewKeyDown` في 3 شاشات | Minor | `Deferred` | — |
| `ISS-118` | `ReportRepository.cs:374` وسيط `SupplierId:` | Minor | `Deferred` | — |
| `ISS-119` | بيت صافي المرتجع داخل Mock | Minor | `Deferred` | — |
| `ISS-120` | حركات الصندوق: «الحالة» بلا صفوف | Minor | `Deferred` | — |
| `ISS-121` | `ApplyUiTheme()` مرتين في سند القبض | Minor | `Deferred` | — |
| `ISS-122` | لا تغطية آلية لقواعد الخدمة الجديدة | Minor | `Deferred` | — |
| `ISS-123` | `frmCRUDCExpensesMaster`: مقام عدّاد «من X» يبقى شاملاً للملغي المحمَّل بعد العودة من «الملغاة فقط» إلى العرض الافتراضي (بصري فقط — «المعروض» صحيح) | Minor | `Deferred` | — |
| `ISS-124` | `frmListCashBoxTransactions`: `gbFilter` مزدحم بعد نقل `btnClearFilters` إليه (حقل البحث 730→620) — قد يظهر `Placeholder` الطويل مقتطعاً | Minor | `Deferred` | — |
