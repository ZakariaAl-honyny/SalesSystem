# عيوب المجموعة G8-CASHBOX-RECEIPTS-PAYMENTS

> التفاصيل الكاملة في `docs/QUALITY/ISSUES-REGISTER.md` — يُسجَّل هنا معرّف العيب وملخصه فقط.
> **الحالة:** `Owner Approved` — ✅ **اعتماد المالك 2026-12-28** بعد الاختبار اليدوي (`MANUAL-CHECKLIST.md` · 23 خطوة · «قمت بالاختبار اليدوي، كل شيء تمام») · `0` عيب مفتوح (`20` مغلق `Closed` · `Closed In: REL-001-MVP` — `10` مؤجَّل `Deferred`).
> **ملاحظة مؤرخة (2026-12-28):** الحالة السابقة كانت: `awaiting-owner` — اختبار المالك اليدوي لم يُنفَّذ بعد · `20` مُصلَح بانتظار اختبار المالك · `10` مؤجَّل `Deferred` (أُغلقت العشرون بـ«✅ اعتماد المالك 2026-12-28»).

| Issue ID | الشاشة | الخطورة | الحالة | اختبار الحماية |
|---|---|---|---|---|
| `ISS-095` | `ExpenseService.CancelAsync` | Blocker | `Closed` · ✅ اعتماد المالك 2026-12-28 | — (يدوي) |
| `ISS-096` | `ExpenseService.GetByIdAsync`/`DeleteAsync` + `Expense` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-097` | عقد المصروفات (BLL/Desktop/Mock) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-098` | `cbFilterBy` في 5 شاشات | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-099` | بذور Mock (`CashBoxId=4` · أسماء صناديق) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-100` | حرّاس مبكرة (سند قبض · مصروف · صندوق) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-101` | مفتاح الطرف (`Id`/`SupplierId`/`PartyId` ⇒ `PartyId`) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-102` | `frmCRUDCustomerReceiptsMaster.Designer.cs` (صناديق/إندكس) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-103` | `txtCode` بلا تعطيل/رمادي | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-104` | `frmListCashBoxTransactions` (المصدر الموحّد/الرصيد) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-105` | `_ClearFilterInputs` بلا راية تهيئة + الملخص | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-106` | نص «السند ملغي» لمصروف + خيار «لا شيء» | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-107` | عمودا «كود العميل/المورد» من `Id` | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-108` | فروق حرّاس/نصوص Mock↔BLL | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-109` | كشف العميل: صافي المرتجع (`SalesReturnNetAmount`) | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | `G8ReturnNetAmountTests` (6) |
| `ISS-110` | حقل تصفية المصروفات: `Enter` يبتلعه `AcceptButton` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-111` | تقرير الأعمار: رسالة خطأ قد تكون فارغة | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-112` | شاشة المصروفات لا تستهلك `includeInactive` | Major | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-113` | `btnClearFilters` في `pnlSummary` لا `gbFilter` | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
| `ISS-114` | تعليقا `Cancel()` يخالفان قاعدة «المرحل ممنوع إلغاؤه» | Minor | `Closed` · ✅ اعتماد المالك 2026-12-28 | — |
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
