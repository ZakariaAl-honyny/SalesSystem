# Business Rules — Sales Management System

> **Version**: v5.0.0 (WinForms N-Layer)
> **Source**: AGENTS.md, CONSTITUTION.md

---

## 1. Money & Quantity
| Rule | Description |
|------|-------------|
| BR-001 | ALL money fields = `decimal(18,2)` — NEVER `float`/`double`/`int` |
| BR-002 | ALL quantities = `decimal(18,3)` — NEVER `int` |

## 2. Flexible Input (Sales & Purchase Lines)
| Rule | Description |
|------|-------------|
| BR-020 | User enters ANY TWO of (Quantity, Price, Total) — system calculates the third. |

## 3. Invoice Lifecycle
| Rule | Description |
|------|-------------|
| BR-030 | States: Draft (1) → Posted (2) → Cancelled (3) — terminal at Cancelled. |
| BR-031 | Stock/balance changes ONLY when Status = Posted. |
| BR-032 | No editing a Posted invoice — cancel + create new. *(بعد 2026-12-26: المُرحَّلة تُعكس بمرتجع بيع/شراء لا بالإلغاء — `BR-034` · `RULE-N263`)* |
| BR-033 | Cancellation MUST reverse ALL stock and balance. *(بعد 2026-12-26: الإلغاء للمسودة فقط؛ عكس المُرحَّل يحدث عبر المرتجع — `BR-034` · `RULE-N263`)* |
| BR-034 | **الفاتورة المُرحَّلة لا تُلغى (بيعاً وشراءً) — تُعكس بمرتجع بيع/شراء كامل أو جزئي يحدّد كمية المرتجع وبياناته (قرار المالك 2026-12-26 — `RULE-N263` · `AGENTS.md` §2.4):** نصّ القرار: «الفواتير التي تم ترحيلها يجب أن تُعكس عن طريق المرتجع… لا يمكن إلغاء الفواتير المُرحَّلة… مرتجع كامل أو مرتجع جزئي… ويحدد كمية المرتجع بالضبط… عمم على كل النظام» — ثم اختار المالك: «فواتير البيع والشراء فقط» · «إزالة زر الإلغاء + رفض في الخدمة» · «المسودة تبقى كما هي» · «الشراء في G5 والمبيعات في G6». **السبب:** الإلغاء بلا بيانات؛ المرتجع يؤرشف التاريخ والكمية والتفاصيل. **الإنفاذ:** `CancelAsync` يرفض `Posted` قبل أي قراءة/كتابة/معاملة بالرسالة الموحّدة «لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع شراء (كامل أو جزئي)» (وللمبيعات: «مرتجع بيع» — `G6`) — والخدمة الحقيقية والـMock بنفس النص الحرفي · زر الإلغاء وبند قائمة السياق للمسودة فقط في القائمة ولا يظهر في المحرر للمُرحَّل · المسودة كما هي (`RULE-004` يمنع الحذف النهائي). **خارج القاعدة:** إلغاء المرتجعات · السندات · التسويات/الجرد/التحويلات/الرصيد الافتتاحي. **التنفيذ:** الشراء `G5` · المبيعات `G6` — `PurchaseService.CancelAsync` · `MockPurchaseInvoiceDesktopService.CancelAsync` · `frmListPurchases` · `frmAddUpdatePurchaseInvoice` |

## 4. Sales Price Enforcement
| Rule | Description |
|------|-------------|
| BR-050 | If `PreventBelowRetailPrice` is ON → reject sale if `UnitPrice < ProductUnit.SalePrice` (the registered retail price on `ProductUnits`; `ProductPrices` no longer exists in V1 — `TASK-021`). |
| BR-051 | If `AllowBelowCostSale` is OFF → reject sale if `UnitPrice < AvgCost`. |

## 5. Costing

| Rule | Description |
|------|-------------|
| BR-084 | COGS uses `AverageCost` (weighted average) — NOT `PurchaseCost`. |

## 6. WinForms UI Rules
| Rule | Description |
|------|-------------|
| BR-140 | Validate on click with `MessageBox.Show` (Arabic). |
| BR-142 | Editors open modally via `ShowDialog()`. |
| BR-143 | No MVVM binding or `INotifyDataErrorInfo`. Extract data manually from controls. |

## 7. General Database Constraints
| Rule | Description |
|------|-------------|
| BR-130 | ALL FKs use `DeleteBehavior.Restrict` — no cascade. |
| BR-131 | `WarehouseStocks.Quantity` has `CHECK (Quantity >= 0)`. |

## 8. Inventory — Units, Display & Deduction

> **قرار المالك (2026-11-23).** القواعد التفصيلية المقيسة في `docs/Inventory.md` §12.3 و§12.9؛ والقواعد الملزمة `RULE-N206`…`N211` في `AGENTS.md` §2.7.

### 8.1 عرض الكميات — التفكيك الهرمي

| Rule | Description |
|------|-------------|
| BR-200 | **العرض تفكيك هرمي بباقي القسمة، لا قسمة نسبية.** يُقرأ الرصيد من `WarehouseStocks.Quantity` (بالوحدة الأساسية) **فقط** — ممنوع حسابه من `InventoryTransactionLines`. تُرتَّب وحدات الصنف من **أكبر `Factor` إلى أصغره** (الوحدة الأساسية `Factor = 1` آخراً)، ثم: `عدد = ⌊المتبقي ÷ Factor⌋` و`المتبقي = المتبقي mod Factor`، حتى تنتهي السلسلة. مثال: `55` بوحدات `كرتون=24 · باكت=6 · حبة=1` ⇒ **`2 كرتون و 1 باكت و 1 حبة`** — وليس `2.291 كرتون` |
| BR-201 | **المستويات الصفرية تُحذف** من النص (لا «0 كرتون»)، ويُفصل بين الأجزاء بـ«و» بلا «و» قبل الأول. والرصيد `0` يُعرض **`0` + اسم الوحدة الأساسية** (لا نص فارغ). والمستوى الأخير يقبل **كسوراً** في وحدات الوزن/الطول (`2 كرتون و 1.5 كيلو`) — الكسر صحيح هناك ولا يُقرَّب إلى صفر |
| BR-202 | **`Factor <= 0` يُستبعد من السلّم** (لا قسمة على صفر)، وإن لم توجد وحدات معرَّفة يُعرض الرصيد الخام + اسم الوحدة الأساسية. ولا يُقرَّب أي مستوى بـ`Math.Round` — الباقي يُعرض بدقة `clsFormat.Quantity` |
| BR-203 | **نطاق الاستخدام:** شاشات الجرد والقوائم والتقارير (أرصدة المخزون · الدفعات · حركة صنف · الجرد). **ممنوع** استخدامه في شاشات الإدخال (تُظهر الوحدة كما أدخلها المستخدم) ولا في شبكة سطور البيع (تُظهر الوحدة المباعة). والعرض النسبي (`55 ÷ 24 = 2.291`) **لا يُستخدم** لكمية يقرأها التاجر؛ يجوز في تلميح/عمود ثانوي فقط |
| BR-204 | **البيت الواحد إلزامي (`RULE-N169`/`RULE-N171`):** الخوارزمية تُكتب **مرة واحدة** في `SalesSystem.Desktop/Helpers/QuantityBreakdownHelper.cs` وتُستهلك من كل شاشة/تقرير — **ممنوع** تكرارها داخل أي `frm*.cs` ولا في أي `Mock`. أي شاشة تحتاج تنسيقاً مختلفاً توسّع الـHelper لا تنسخه. — ✅ **مُنفَّذ** (2026-11-23، `TASK-041`): الـHelper موجود ويستهلكه `frmProductSelection` (عمود «المتاح» + ترويسة الوحدات) |

### 8.2 الخصم من المخزون

| Rule | Description |
|------|-------------|
| BR-210 | **ترتيب الخصم ملزم:** فحص الكفاية `ValidateStockAsync` **قبل** المعاملة ⇒ `DecreaseStockAsync` على `WarehouseStocks` ⇒ `DeductFromBatchesAsync` على `InventoryBatches` (FIFO/FEFO) ⇒ `InventoryTransactions` + `Lines` ⇒ حفظ واحد. **كمية سطر البيع بالوحدة الأساسية أصلاً فلا تُضرب في `Factor`** — الضرب في `Factor` يخص الإدخال وحده (`BR-200` عكسياً) |
| BR-211 | **اختيار الدفعة (قرار المالك 2026-12-23):** المرشِّح `QuantityRemaining > 0` وحده؛ **FEFO تلقائياً** إذا كانت أي دفعة متبقية للصنف في المستودع تحمل `ExpiryDate` — الترتيب: `ExpiryDate` تصاعدياً (وبلا تاريخ آخراً) ثم `Id`؛ وإلا **FIFO** بـ`Id` — بلا شرط إعداد؛ والنقص ⇒ رفض عربي بلا كتابة |
| BR-212 | **تكلفة سطر البيع من الدفعات:** `UnitCost` = متوسط تكلفة الدفعات المسحوبة مرجَّحاً بالكمية، و`ProfitAmount = LineTotal − (Quantity × UnitCost)`. **الحالة: مُنفَّذ** (`TASK-036` — `SalesService.CreateAsync/PostAsync` يكتبهما من `InventoryBatchAllocation.UnitCost` المرجَّح) — `docs/Inventory.md` §12.5 بند 10 |
| BR-213 | **الرصيد الجديد يُنشأ بالكمية لا بصفر:** أي مسار يزيد رصيداً لا يوجد له صف بعد، يُنشئ الصف **بالكمية نفسها** (`Create(warehouseId, productId, quantity)`). وممنوع إنشاء الصف بـ`0` ثم الاعتماد على فرع «موجود» — لأن الكمية تُفقد كاملة. **الحالة: عيب مقيس مفتوح (Blocker)** في `InventoryService.IncreaseStockAsync` — `docs/Inventory.md` §12.5 بند 12 · `RULE-N212` |
| BR-214 | **كل مسار خصم يفحص الكفاية قبل المعاملة ويقرأ `Result`:** `ValidateStockAsync` قبل فتح المعاملة، ونتيجة `DecreaseStockAsync` تُقرأ وتُرفض عربياً عند الفشل. **الحالة: مُنفَّذ** — `TASK-037` (المرتجعات) و`TASK-042` (ترحيل مرتجع البيع) — `docs/Inventory.md` §12.5 بندا 11 و16 |
| BR-215 | **المعاملة تتراجع عند `Result.Failure`:** أي مغلّف معاملات يفحص نتيجة العملية ويتراجع إذا كانت فاشلة، ولا يعتمد على الاستثناء وحده — وإلا بقي ما كُتب قبل الفشل (فاتورة مرحَّلة برسالة خطأ). **الحالة: عيب مقيس مُصلَح** (`TASK-039` · `RULE-N213` · `docs/Inventory.md` §12.5 بند 15) |
| BR-216 | **سجل الحركة يُربَط بأبيه قبل الحفظ:** سطر الحركة يُنشأ بمعرّف أب `0` ويُربَط بالـnavigation، والمفتاح يُسنَد عند الحفظ. ممنوع اشتراط معرّف أب محفوظ مسبقاً، وممنوع حفظ وسيط داخل الخدمة (`TASK-038` · `RULE-N214` · `docs/Inventory.md` §12.5 بند 14) |
| BR-217 | **كمية تسوية المخزون = الفعلي − المتوقع (موقّعة، لكل الأنواع):** «المتوقع» رصيد قبل التسوية و«الفعلي» بعد الجرد؛ موجب ⇒ زيادة بدفعة، سالب ⇒ خصم، صفر ⇒ لا حركة؛ والإلغاء يعكس نفس الفرق. البيت الواحد `InventoryAdjustmentQuantity.SignedDelta` (`Common/Helpers/`) يستهلكه BLL والـMock والشاشة. **الحالة: مُنفَّذ** (`TASK-053` + `TASK-055`، 2026-12-15) — `RULE-N225` · `docs/Inventory.md` §12.5 بند 19 |
