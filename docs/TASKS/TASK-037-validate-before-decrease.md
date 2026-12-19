# TASK-037 — فحص كفاية المخزون قبل الخصم في مساري المرتجع

| الحقل | القيمة |
|---|---|
| الحجم | **S** — ملفان · نفس النمط حرفياً · بلا تغيير عقد · بلا تغيير هيكل |
| الأولوية | 🟢 بعد `TASK-036` (لا يعتمد عليه تقنياً — الترتيب لتنظيم المراجعة) |
| المرحلة | Stage B — بموافقة المالك المكتوبة (2026-11-23) |
| الحالة | ✅ **مبني 0 Errors** (2026-11-23) — بانتظار اختبار المالك · **تصحيح مقدّمة:** `PurchaseReturnService.PostAsync` كان **فيه** فحص `ValidateStockAsync` مسبقاً (الأسطر 160-168)؛ النقص الحقيقي كان **قراءة `Result`** فيه، وإلغاء `SalesReturnService.CancelAsync` كان ينقصه الفحص والقراءة معاً |

## 1. الهدف
لا خصم من المخزون بلا فحص كفاية مسبق، ولا تجاهل لنتيجة `DecreaseStockAsync` — فالفشل يجب أن يصل للمستخدم رسالةً عربية، لا استثناء `CHECK` من القاعدة.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | مرتجع الشراء يخصم بلا فحص سابق وبلا قراءة `Result` | `PurchaseReturnService.cs:194-200` |
| 2 | إلغاء مرتجع البيع يخصم بلا فحص سابق وبلا قراءة `Result` | `SalesReturnService.cs:310` (`CancelAsync`) |
| 3 | النمط الصحيح القائم: `ValidateStockAsync` **قبل** المعاملة ثم قراءة `Result` | `SalesService.cs:454-487` |
| 4 | `DecreaseStockAsync` نفسه لا يفحص الكفاية — يفترض الفحص قبله | `InventoryService.cs:95-114` |

## 3. داخل النطاق (قائمة مغلقة)
1. `SalesSystem/SalesSystem.Business/Services/PurchaseReturnService.cs` — حول السطر 194 فقط.
2. `SalesSystem/SalesSystem.Business/Services/SalesReturnService.cs` — داخل `CancelAsync` حول السطر 310 فقط.

## 4. خارج النطاق
`Models/**` · `DataAccess/**` · `Migrations/**` · `InventoryService.cs` · `SalesService.cs` · `InventoryAdjustmentService.cs` · أي شاشة · `docs/**`.

## 5. القاعدة
- لكل سطر: `ValidateStockAsync(productId, warehouseId, quantity, allowNegativeStock, ct)` **قبل** `DecreaseStockAsync`؛ عند الفشل ⇒ `Result.Failure(validation.Error!)` وتراجع المعاملة.
- اقرأ نتيجة `DecreaseStockAsync` وارجع `Failure` عربية عند الفشل (كما في `SalesService.cs:482-486`).
- لا تُغيّر الترتيب ولا تُضِف جداول ولا تُغيِّر نصوصاً عربية قائمة.

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `grep "DecreaseStockAsync"` في الملفين: كل استدعاء يسبقه فحص كفاية، ونتيجته مقروءة.
- محاولة إرجاع كمية أكبر من الرصيد ⇒ رسالة عربية، لا استثناء `CHECK`.

## 7. التحقق اليدوي (للمالك)
بيع 5 من صنف رصيده 5، ثم محاولة مرتجع شراء/إلغاء مرتجع بكمية 10 ⇒ رفض عربي واضح، والرصيد لا يتغيّر.

## 8. الأدلة المطلوبة
الملفان · الأسطر · `git diff` · مخرج البناء.
