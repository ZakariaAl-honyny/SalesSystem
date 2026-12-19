# TASK-035 — `IncreaseStockAsync`: أول إدخال يُنشئ الرصيد **بالكمية** لا بصفر

| الحقل | القيمة |
|---|---|
| الحجم | **S** — سطر واحد · ملف واحد · بلا تغيير عقد · بلا تغيير هيكل |
| الأولوية | 🔴 **Blocker** — يسبق `TASK-034` (وإلا ظهر الرصيد 0 بعد إصلاح التحويل) |
| المرحلة | Stage B — إصلاح عيب مُثبت، بموافقة المالك المكتوبة (2026-11-23) |
| الحالة | 🔄 مفتوحة — W1 |

## 1. الهدف
أول زيادة على رصيد غير موجود لأي (مخزن، صنف) يجب أن تُسجّل **الكمية الفعلية**، لا صفراً.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | عند `stock == null` يُستدعى `WarehouseStock.Create((short)warehouseId, productId, **0**)` | `InventoryService.cs:82` |
| 2 | `IncreaseQuantity(quantity)` **لا يُستدعى** إلا في فرع `else` (أي عندما يكون الصف موجوداً) | `InventoryService.cs:85-88` |
| 3 | `WarehouseStock.Create` مُستدعى في **موضع واحد** في الحل كله | `grep "WarehouseStock.Create"` = 1 |
| 4 | `IncreaseStockAsync` له **7 مستدعين** (شراء · مرتجع بيع · إلغاء بيع · مرتجع شراء · 4 مواضع تسويات) | `grep "IncreaseStockAsync"` |
| 5 | `WarehouseStock.Create(…, quantity = 0, …)` يقبل الكمية الابتدائية ويضبط `Quantity = quantity` | `Models/WarehouseStock.cs:28-49` |

**الأثر:** أي إدخال أول (رصيد افتتاحي · فاتورة شراء · مرتجع بيع · إضافة تسوية) يُسجَّل **0** ⇒ الكمية تضيع كاملة ⇒ الثابت الذهبي (`RULE-N206`) مكسور من أول صف.

## 3. داخل النطاق (قائمة مغلقة)
`SalesSystem/SalesSystem.Business/Services/InventoryService.cs` — الدالة `IncreaseStockAsync` فقط.

## 4. خارج النطاق
`Models/**` · `DataAccess/**` · `Migrations/**` · `Screens/**` · `Services/**` · `InventoryAdjustmentService` (يخصّه `TASK-034`) · `FifoAllocationService` · أي خدمة أخرى.

## 5. التغيير المطلوب (سطر واحد)
```csharp
// قبل
stock = WarehouseStock.Create((short)warehouseId, productId, 0);

// بعد
stock = WarehouseStock.Create((short)warehouseId, productId, quantity);
```
- **أبقِ** فرع `else` كما هو (`stock.IncreaseQuantity(quantity)`) — لا زيادة مزدوجة.
- لا تغيّر التوقيع، ولا الواجهة، ولا الرسائل العربية.

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `grep "WarehouseStock.Create"` ⇒ سطر واحد **بلا** `0`.
- لا استدعاء ثانٍ لـ`IncreaseQuantity` في مسار الإنشاء.

## 7. التحقق اليدوي (للمالك)
إدخال رصيد افتتاحي لصنف لم يُخزَّن قبل في ذلك المخزن ⇒ `WarehouseStocks.Quantity` = الكمية المدخلة (لا 0).

## 8. الأدلة المطلوبة في التقرير
الملف · رقم السطر · الفرق (`git diff`) · مخرج البناء.
