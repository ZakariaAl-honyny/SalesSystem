# G9 — التقارير التحليلية والمالية وجاهزية الإصدار

- **الترتيب:** 9 من 9 · **الاعتمادية:** G1–G8 · **الحالة:** `In Progress`
- **الشاشات الفعلية (10 تقارير متبقية):** `frmAccountStatementReport`, `frmCashFlowReport`, `frmIncomeStatementReport`, `frmPurchasesByProductReport`, `frmProfitByCustomerReport`, `frmSalesByCategoryReport`, `frmSalesByCustomerReport`, `frmSalesByProductReport` (+ تحقق E2E عبر `REL-001`)

> **ملاحظة مؤرخة (2026-12-28) — بدء G9:** بدأت G9 بعد **اعتماد المالك لـG8** (اختبار يدوي ✅ 2026‑12‑28 — نصّه: «قمت بالاختبار اليدوي، كل شيء تمام»).
> - **قياس فعلي (`glob` على `Screens/Reports/Forms/`):** التقارير الثمانية المذكورة أعلاه **موجودة كلها** — `Financial/`: `frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport` · `Sales/`: `frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `Purchases/`: `frmPurchasesByProductReport` ⇒ **النطاق الفعلي = تدقيق وضبط وتحقق وربط محاكاة (لا بناءً جديداً افتراضياً)**. السطر الأصلي («10 تقارير متبقية») يبقى تاريخياً والحصر النهائي يُثبَت عند بدء التنفيذ.
> - **الترتيب المعتمد من المالك:** (1) **`TASK‑090` أولاً** — استخراج الدوال المكرّرة من `Controls/*` إلى `Helpers/` (الـMajor المؤجَّل من مراجعة `TASK‑089` — حجزه انفكّ 2026‑12‑28) · (2) تدقيق/ضبط تقارير G9 بمحاكاة (Stage A) بقواعد `RULE‑N121` و`RULE‑N254` و`L‑20` · (3) `TC‑G9‑001` (تطابق التقارير مع عمليات `G4`–`G8`) · (4) `TC‑G9‑002` (انحدار شامل) وبوابة `REL‑001`.
> - **بطاقة G9:** الرقم التالي الحر — **`TASK‑091`** (يُنشئها `task-coordinator` — يُبلَّغ للمطابقة إن كان الرقم مختلفاً).
> - **الوضع الحقيقي:** G9 الحقيقية تبقى بانتظار **ترحيل المالك** (`CashReversals` + 6 أعمدة NULL — `RULE‑N216`).
> - **ملاحظة مؤرخة (2026-12-28) — قرارات المالك على عيوب G9:** `ISS-126` → **`Closed`** (اختياره «أ) تصحيح القاعدة وتأجيل الشريط» — `RULE-N78/N78a` المصحَّحة · **شريط التنقل مؤجَّل تحسيناً لاحقاً**) · `ISS-131` → **`Closed`** (توحيد على «رقم المجموعة» — اللقب الأقرب للمستخدم العادي — وإرجاع عنوان `frmSalesByCategoryReport` في نفس الموجة · `frmCRUDCategoryMaster` كما هي) · `ISS-125` → **`In Progress`** (اختياره «أ) عقد ربح حقيقي» — `TASK-092`: `ProfitByCustomerDto` Stage A محاكاة ثم Stage B بموافقة المالك · مرتبط بـ`RULE-N211`).
> - **ملاحظة مؤرخة (2026‑12‑28) — تدقيق G9 المرحلة (ب):** 8 تقارير (`frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport` · `frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `frmPurchasesByProductReport`) — `code-reviewer`: `PASS WITH NOTES` (`0 Blocker · 0 Major · 6 Minor` داخل الدلتا · `master @ 3a54bc6`) · 4 معدَّلة محافظة (6 ملفات) و4 نظيفة · سُجِّلت `ISS-125`…`ISS-131` (3 `Triaged` بانتظار قرار المالك · 4 `Deferred`) · الحالة `In Progress` كما هي — انظر [ISSUES.md](ISSUES.md).

## حالات الاختبار المرتبطة (`TC-G9-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G9-001` | تطابق التقارير المالية والتحليلية مع العمليات الفعلية لـ`G4`–`G8` | Manual | Not Run — بانتظار المالك ([MANUAL-CHECKLIST.md](MANUAL-CHECKLIST.md) 1–16) |
| `TC-G9-002` | Regression شامل على المسارات الحرجة قبل `REL-001` | Regression + E2E | Not Run — بانتظار المالك ([MANUAL-CHECKLIST.md](MANUAL-CHECKLIST.md) 17–27) |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق — حالة صادقة (2026‑12‑28 · `master @ 3a54bc6` · الحالة تبقى **`In Progress`**)

- [x] **بناء** — `dotnet build` ⇒ **`0 Errors`** (`102` تحذيراً قائماً) · ⚠️ **بناء نهائي `--no-incremental` لم يُنفَّذ بعد** (يُعاد قبل الإطلاق).
- [x] **اختبارات آلية** — **`173/173`** ناجحة.
- [x] **مراجعة مستقلة** — `code-reviewer`: `PASS WITH NOTES` (`0 Blocker · 0 Major · 6 Minor` داخل الدلتا · تدقيق G9 المرحلة (ب): 8 تقارير — 4 معدَّلة/4 نظيفة).
- [ ] **`0 B`/`0 M` مفتوح** — ❌ **غير مستوفى**: `0` Blocker لكن **`Major` واحد مفتوح `In Progress` `ISS-125`** (عقد «الربح حسب العميل» — قرار المالك 2026-12-28: عقد ربح حقيقي `TASK-092` Stage A ثم Stage B) · **`ISS-126` و`ISS-131` أُغلقا بقرار المالك 2026-12-28** (تصحيح `RULE-N78/N78a` وتأجيل الشريط · توحيد على «رقم المجموعة») · `4` `Deferred` (`ISS-127`…`ISS-130`) · التفصيل في [ISSUES.md](ISSUES.md).
- [ ] **اختبار المالك اليدوي** — ❌ **لم يُنفَّذ بعد** — القائمة جاهزة: [MANUAL-CHECKLIST.md](MANUAL-CHECKLIST.md) (`27` بنداً: `TC‑G9‑001` = 1–16 · `TC‑G9‑002` = 17–27 — كلها `☐ بانتظار المالك`).
- [ ] **ترحيل المالك** — ⏳ **معلّق**: الوضع الحقيقي بانتظار `CashReversals` + 6 أعمدة NULL (`RULE‑N216`) · كل القياسات أعلاه على المحاكاة (`UseMockData = true`).
- [ ] **موافقة المالك في `REL-001-MVP.md`** — ⏳ **لم تُتَّخذ قرار الإطلاق بعد** (بوابة اعتماد الإصدار في `REL-001-MVP.md` مُنَبَّهة للحالة الصادقة).

> **الصيغة الأصلية للبوابة (محفوظة تاريخياً — قبل تعبئة الأدلة):** «☐ 0 Blocker و0 Major مفتوح · ☐ بناء نهائي ناجح · ☐ اختبارات آلية ناجحة · ☐ موافقة المالك في REL-001-MVP.md».
