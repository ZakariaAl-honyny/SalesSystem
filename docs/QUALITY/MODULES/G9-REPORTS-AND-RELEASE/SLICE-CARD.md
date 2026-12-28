# G9 — التقارير التحليلية والمالية وجاهزية الإصدار

- **الترتيب:** 9 من 9 · **الاعتمادية:** G1–G8 · **الحالة:** `In Progress`
- **الشاشات الفعلية (10 تقارير متبقية):** `frmAccountStatementReport`, `frmCashFlowReport`, `frmIncomeStatementReport`, `frmPurchasesByProductReport`, `frmProfitByCustomerReport`, `frmSalesByCategoryReport`, `frmSalesByCustomerReport`, `frmSalesByProductReport` (+ تحقق E2E عبر `REL-001`)

> **ملاحظة مؤرخة (2026-12-28) — بدء G9:** بدأت G9 بعد **اعتماد المالك لـG8** (اختبار يدوي ✅ 2026‑12‑28 — نصّه: «قمت بالاختبار اليدوي، كل شيء تمام»).
> - **قياس فعلي (`glob` على `Screens/Reports/Forms/`):** التقارير الثمانية المذكورة أعلاه **موجودة كلها** — `Financial/`: `frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport` · `Sales/`: `frmProfitByCustomerReport` · `frmSalesByCategoryReport` · `frmSalesByCustomerReport` · `frmSalesByProductReport` · `Purchases/`: `frmPurchasesByProductReport` ⇒ **النطاق الفعلي = تدقيق وضبط وتحقق وربط محاكاة (لا بناءً جديداً افتراضياً)**. السطر الأصلي («10 تقارير متبقية») يبقى تاريخياً والحصر النهائي يُثبَت عند بدء التنفيذ.
> - **الترتيب المعتمد من المالك:** (1) **`TASK‑090` أولاً** — استخراج الدوال المكرّرة من `Controls/*` إلى `Helpers/` (الـMajor المؤجَّل من مراجعة `TASK‑089` — حجزه انفكّ 2026‑12‑28) · (2) تدقيق/ضبط تقارير G9 بمحاكاة (Stage A) بقواعد `RULE‑N121` و`RULE‑N254` و`L‑20` · (3) `TC‑G9‑001` (تطابق التقارير مع عمليات `G4`–`G8`) · (4) `TC‑G9‑002` (انحدار شامل) وبوابة `REL‑001`.
> - **بطاقة G9:** الرقم التالي الحر — **`TASK‑091`** (يُنشئها `task-coordinator` — يُبلَّغ للمطابقة إن كان الرقم مختلفاً).
> - **الوضع الحقيقي:** G9 الحقيقية تبقى بانتظار **ترحيل المالك** (`CashReversals` + 6 أعمدة NULL — `RULE‑N216`).

## حالات الاختبار المرتبطة (`TC-G9-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G9-001` | تطابق التقارير المالية والتحليلية مع العمليات الفعلية لـ`G4`–`G8` | Manual | Not Run |
| `TC-G9-002` | Regression شامل على المسارات الحرجة قبل `REL-001` | Regression + E2E | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `0 Blocker` و`0 Major` مفتوح · [ ] بناء نهائي ناجح · [ ] اختبارات آلية ناجحة · [ ] موافقة المالك في `REL-001-MVP.md`
