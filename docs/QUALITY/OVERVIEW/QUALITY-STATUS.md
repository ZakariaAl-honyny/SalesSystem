# لوحة حالة الجودة (`QUALITY-STATUS`)

- **الإصدار الحالي:** `REL-001-MVP` (`Planned`)
- **سجل العيوب الدائم:** [ISSUES-REGISTER.md](../ISSUES-REGISTER.md) (`1` مفتوح (`Awaiting Manual Verification` — `ISS-125` · `TASK-092` — Stage A+B منفَّذان 2026-12-28، **لم يُغلق** بانتظار تحقق المالك) · `100` مغلق مسجَّل · `30` مؤجَّل — محدَّث 2026-12-28 بعد قرارات المالك على `ISS-125`…`ISS-131`: `ISS-126` و`ISS-131` أُغلقا · `ISS-125` `Awaiting Manual Verification`)
- **سجل حالات الاختبار:** [TEST-CASES-REGISTER.md](../TEST-CASES-REGISTER.md) (`4` اختبارات آلية فعلية في `SalesSystem.Tests`) — ⚠️ الرقم قديم مقارنةً بـ`173/173` (لم يُحدَّث في هذه الدفعة)
- **مصفوفة الانحدار:** [REGRESSION-MATRIX.md](../INTEGRATION/REGRESSION-MATRIX.md)
- **خريطة مجموعات MVP:** [MVP-USER-JOURNEY-ROADMAP.md](../../product/MVP-USER-JOURNEY-ROADMAP.md)

| المجموعة | البطاقة | الحالة | العيوب المفتوحة |
|---|---|---|---|
| **G1** | [SLICE-CARD](../MODULES/G1-CORE-AND-SETTINGS/SLICE-CARD.md) | `Owner Approved` | `0` (`5` مغلق) |
| **G2** | [SLICE-CARD](../MODULES/G2-PRODUCTS-AND-MASTER/SLICE-CARD.md) | `Owner Approved` | `0` (`4` مغلق) |
| **G3** | [SLICE-CARD](../MODULES/G3-CUSTOMERS-AND-SUPPLIERS/SLICE-CARD.md) | `Owner Approved` | `0` (`4` مغلق) |
| **G4** | [SLICE-CARD](../MODULES/G4-INVENTORY-AND-OPENING/SLICE-CARD.md) | `Owner Approved` · اعتماد المالك 2026-12-26 (اختبار يدوي ✅ 6/6 · بناء `0 Errors` · `92/92` · `code-reviewer`: `PASS`) | `0` (`4` مغلق) |
| **G5** | [SLICE-CARD](../MODULES/G5-PURCHASES/SLICE-CARD.md) | `Owner Approved` · اعتماد المالك 2026-12-26 (اختبار يدوي ✅ 16/16 · بناء `0 Errors` · `108/108` · `code-reviewer`: `PASS`) | `0` (`17` مغلق · `3` مؤجَّل) |
| **G6** | [SLICE-CARD](../MODULES/G6-SALES-AND-POS/SLICE-CARD.md) | `Owner Approved` · اعتماد المالك 2026-12-27 (اختبار يدوي ✅ · بناء `0 Errors` · `110/110` · `code-reviewer`: `PASS` · مع `G6-FU1` المعتمدة 2026-12-27) | `0` (`24` مغلق · `8` مؤجَّل — G6 + G6-FU1) |
| **G7** | [SLICE-CARD](../MODULES/G7-ADJUSTMENTS-AND-RETURNS/SLICE-CARD.md) | `Owner Approved` · `code-reviewer`: `PASS WITH NOTES` (0 Blocker · 0 Major · 2 Minor) — اعتماد المالك 2026-12-27 | `0` (`12` مغلق · `5` مؤجَّل) |
| **G8** | [SLICE-CARD](../MODULES/G8-CASHBOX-RECEIPTS-PAYMENTS/SLICE-CARD.md) | `Owner Approved` · اعتماد المالك 2026-12-28 (اختبار يدوي ✅ 23/23 — «قمت بالاختبار اليدوي، كل شيء تمام») · بناء `0 Errors` (`102` تحذيراً قائماً) · `173/173` · `master @ 801d149` · `code-reviewer`: `0 Blocker · 1 Major (مُؤجَّل إلى TASK‑090) · 4 Minor (أُصلحت)` · Security `0/0/0` | `0` (`20` مغلق · `10` مؤجَّل) |
| **G9** | [SLICE-CARD](../MODULES/G9-REPORTS-AND-RELEASE/SLICE-CARD.md) | `In Progress` · بدء 2026-12-28 بعد اعتماد G8 · تدقيق التقارير الثمانية اكتمل (`master @ 3a54bc6`) · **القائمة اليدوية جاهزة (`29` بنداً — `27` للمحاكاة + بندا الوضع الحقيقي 28–29 (`TASK-092` Stage B) — [MANUAL-CHECKLIST.md](../MODULES/G9-REPORTS-AND-RELEASE/MANUAL-CHECKLIST.md)) والاختبار لم يُنفَّذ بعد** · ⚠️ **قرارات المالك 2026-12-28:** `ISS-126` `Closed` (تصحيح `RULE-N78/N78a` · شريط التنقل مؤجَّل تحسيناً لاحقاً) · `ISS-131` `Closed` (توحيد على «رقم المجموعة») · **`ISS-125` `Awaiting Manual Verification` (`TASK-092` Stage A+B منفَّذان 2026-12-28 — بناء `0 Errors` · `185/185` · `code-reviewer`: `PASS WITH NOTES` 0B/0M/8m · Security `0/0/0` · `mock-qa`: مؤهل للمراجعة · لم يُغلق)** — وترحيله (`RULE‑N216`) · **بوابة `0 Blocker · 0 Major مفتوح` غير مستوفاة بعد حتى إغلاق `ISS-125` بتحقق المالك** | `1` مفتوح (`ISS-125` — `Awaiting Manual Verification` · `TASK-092`) · `4` مؤجَّل (`Deferred`) — تدقيق G9 (ب) 2026-12-28 · `master @ 3a54bc6` |
