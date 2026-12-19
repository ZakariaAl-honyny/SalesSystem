# TASK-045 — تكافؤ الـMock للرصيد الافتتاحي (تحويل + دفعة + عكس)

| الحقل | القيمة |
|---|---|
| الحجم | **M** — ملفان داخل `Services/Mock/` · بلا تغيير عقد · بلا باك-إند |
| المرحلة | Stage A parity — `RULE-N167`/`RULE-N173` |
| الحالة | ✅ **منفَّذ — بناء 0 Errors** · بانتظار اختبار المالك · فجوة متبقية مسجَّلة: سطر الحركة في الـMock ما زال `BatchNo = null` (تحسين لاحق في البيت الواحد) |

## 1. الهدف
وضع التجربة يُظهر نفس سلوك الحقيقي: إدخال 2 كرتون (Factor 12) ⇒ رصيد **24** ودفعة **24** بتكلفة أساسية، والإلغاء يعكس الدفعة.

## 2. القياس
| # | الحقيقة | الدليل |
|---|---|---|
| 1 | الـMock يطبّق الكميات كما أُدخلت بلا `× Factor` | `MockInventoryAdjustmentDesktopService.cs:~137-138,176-177` |
| 2 | لا مفهوم دفعة في الـMock | `MockStockLedger` |
| 3 | الحقيقي صار يحوّل ويُنشئ دفعة (`TASK-034`) | `InventoryAdjustmentService.cs` |

## 3. داخل النطاق
`Services/Mock/MockInventoryAdjustmentDesktopService.cs` · `Services/Mock/MockStockLedger.cs` — الـMock هم البيت الواحد للكتابة التجريبية.

## 4. القاعدة
- `BaseQuantity = round(Input × Factor, 3, AwayFromZero)` و`Factor <= 0` ⇒ رفض عربي.
- تجميع لكل (مخزن، صنف) · دفعة لكل سطر زيادة برقم `OPN-/ADJ-<رقم المستند>-<رقم السطر>`.
- الإلغاء يُصفّر `QuantityRemaining` للدفعة، وغيابها ⇒ رفض عربي.

## 5. معيار الاكتمال
- `dotnet build` = 0 Errors · `UseMockData = true` يفتح ويحفظ.
- `grep "Factor"` في خدمة الـMock ≥ 1 والحساب قبل أي كتابة.

## 6. التحقق اليدوي
`UseMockData = true` ⇒ رصيد افتتاحي 2 كرتون Factor 12 ⇒ المتاح 24 ودفعة 24 · إلغاء ⇒ الدفعة صفر · Factor 0 ⇒ رفض.
