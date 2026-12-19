# TASK-041 — منتقي الأصناف: عرض الكمية بالتفكيك الهرمي + تحقّق المستخدم بدل المنع

| الحقل | القيمة |
|---|---|
| الحجم | **M** — ملفان/ثلاثة (Helper جديد + شاشة + مصمّم إن لزم) · بلا تغيير عقد · بلا هيكل |
| الأولوية | 🟠 بعد موجة المخزون (يعتمد على أرصدة صحيحة) |
| المرحلة | تعديل واجهة على شاشة قائمة — **مرحلة واحدة** (§2.37: التلميع/الإصلاح داخل شاشة قائمة ليس مسار بيانات جديد) |
| الحالة | 🔄 مفتوحة |

## 1. الهدف
الكمية في منتقي الأصناف تُعرض كما يقرأها التاجر: **«2 كرتون و 1 باكت و 1 حبة»** بدل `24.000` — وعند اختيار وحدة رصيدها صفر **تُسأل** لا تُمنع صامتة.

## 2. قرار المالك (2026-11-23)
- عمود الكمية = **التفكيك الهرمي** (`BR-200`…`BR-204`).
- المنع «لا توجد كمية متاحة» **يُلغى كحجب** ويصبح **نافذة تحقّق** للمستخدم (نعم/لا) — نصّه: «just show verify for end user … show for user showDialog for verify this».

## 3. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة | الدليل |
|---|---|---|
| 1 | شبكة الأصناف تعرض `Available` نصاً = الكمية الأساسية | `frmProductSelection.cs:136,153` · المصمّم `colStock.HeaderText = "المتاح (وحدة أساسية)"` |
| 2 | شبكة الوحدات تعرض `base ÷ Factor` | `frmProductSelection.cs:271,277` |
| 3 | الرصيد من `GetStockByWarehouseAsync` (صحيح، وحدة أساسية) | `InventoryService.cs:120-140` |
| 4 | **`QuantityBreakdownHelper` غير موجود** — `Factor` = 0 موضع في `Desktop/Helpers/` | `grep` |
| 5 | الحجب الحالي: `clsDialogs.Warning` ثم `return` | `frmProductSelection.cs:565-569` |
| 6 | لا طريقة وحدات مجمّعة في العقد — الوحدات تُقرأ لكل صنف | `IProductDesktopService.cs:23` |
| 7 | `ProductDto` لا يحمل وحدات | `ProductDtos.cs:3-23` |

## 4. داخل النطاق (قائمة مغلقة)
1. **جديد:** `SalesSystem.Desktop/Helpers/QuantityBreakdownHelper.cs` — البيت الواحد (`BR-204`).
2. `SalesSystem.Desktop/Screens/Products/Forms/frmProductSelection.cs`
3. `SalesSystem.Desktop/Screens/Products/Forms/frmProductSelection.Designer.cs` — **فقط** إن احتاج نص `lblSelectedProduct` توسيعاً.

## 5. خارج النطاق
`Business/**` · `Models/**` · `DataAccess/**` · `DTO/**` · `Services/**` (عقود/تنفيذ) · بقية الشاشات · `docs/**` · `AGENTS.md`.

## 6. القاعدة
- التفكيك: ترتيب تنازلي بـ`Factor` · `Factor <= 0` يُستبعد · `عدد = ⌊المتبقي ÷ Factor⌋` ثم `المتبقي mod Factor` · حذف المستويات الصفرية · الوصل بـ« و » · الرصيد 0 ⇒ `0` + اسم الوحدة الأساسية · الكسر مسموح في المستوى الأخير فقط · بلا `Math.Round` على المستويات.
- الشاشة تستهلك الـHelper ولا تكرّر الخوارزمية (`RULE-N172`).
- الحجب ⇒ `clsDialogs.Confirm(...)` (افتراضيه «لا») وتُكمل عند «نعم».

## 7. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `grep "Math.Floor\|% "` في `frmProductSelection.cs` = 0 (الخوارزمية في الـHelper وحده).
- `grep "clsDialogs.Warning(\"لا توجد كمية"` = 0 · `clsDialogs.Confirm` ≥ 1.

## 8. التحقق اليدوي (للمالك)
رصيد 55 بوحدات كرتون 24 · باكت 6 · حبة 1 ⇒ العمود يعرض **«2 كرتون و 1 باكت و 1 حبة»**. واختيار وحدة رصيدها صفر ⇒ نافذة تحقّق؛ «لا» تُبقي الشاشة، «نعم» تُكمل الاختيار.

## 9. الأدلة
الملفات · الفروق · مخرج البناء.
