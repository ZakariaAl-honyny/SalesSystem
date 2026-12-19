# TASK-034 — الرصيد الافتتاحي: تحويل الوحدة الأساسية + إنشاء الدفعة

> **`TASK-034` في المستودع = «TASK-02» في محادثة المالك (2026-11-23).**
> السلسلة: `TASK-033` (= TASK-01) ✅ مغلقة · **هذه (`TASK-034` = TASK-02)** · ثم TASK-03 (بقايا المحاسبة) · ثم TASK-04 (`frmMain`).

| الحقل | القيمة |
|---|---|
| الحجم | **L** — سلوك مالي/مخزني · 3 ملفات (خدمة + `.cs` + `.Designer.cs`) · بلا تغيير عقد · **بلا تغيير هيكل** |
| المرحلة | Stage B — إصلاح عيب مُثبت في وحدة مغطاة، بموافقة المالك المكتوبة (2026-11-23، §7 في `MOCK-COVERAGE.md`) |
| الحالة | ✅ **مبني 0 Errors** (2026-11-23) — بانتظار اختبار المالك · **تكافؤ الـMock شريحة لاحقة** (لم يُنفَّذ في هذه الموجة) |

## 1. الهدف
إدخال رصيد افتتاحي بوحدة كبرى (كرتون `Factor=12`) يجب أن يُسجّل **24** في `WarehouseStocks` و**دفعة** في `InventoryBatches` بتكلفة **الوحدة الأساسية** — لا `2` وبلا دفعة كما اليوم.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة | الملف |
|---|---|---|
| 1 | الحفظ **ذرّي بالفعل** عبر `IUnitOfWork.ExecuteTransactionAsync` | `InventoryAdjustmentService.PostAsync` |
| 2 | `IncreaseStockAsync` **لا تحوّل** بـ`Factor` ولا تُنشئ دفعة وتتجاهل `unitCost` | `InventoryService.cs:72-93` |
| 3 | `InventoryAdjustmentLines` **بلا** `ExpiryDate`/`BatchNo` ⇒ الدفعة تُنشأ بصلاحية `null` | `database-schema.md` §5.6 |
| 4 | `WarehouseStocks` محميّ بفهرس فريد `(WarehouseId, ProductId)` ⇒ سطران لنفس الصنف يحتاجان **تجميعاً** قبل الـupsert | `WarehouseStockConfiguration.cs:23` |
| 5 | `_uow.InventoryBatches` موجود ومُستهلك في `InventoryBatchService` | `InventoryBatchService.cs:97` |
| 6 | `InventoryBatch.Create(batchNo, productId, warehouseId, quantityReceived, unitCost, …)` | `Models/InventoryBatch.cs:102` |

## 3. داخل النطاق (قائمة مغلقة)
| الملف | التغيير |
|---|---|
| `SalesSystem.Business/Services/InventoryAdjustmentService.cs` | تحويل كل كميات التسوية إلى الوحدة الأساسية · إنشاء دفعة لكل زيادة · تجميع الزيادة لكل صنف قبل `IncreaseStockAsync` · رفض `Factor <= 0` |
| `SalesSystem.Desktop/Services/Mock/MockInventoryAdjustmentDesktopService.cs` | تكافؤ: تحويل بـ`Factor` + إنشاء دفعة عند الزيادة |
| `SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` | إظهار «الكمية بالوحدة الأساسية» في شبكة السطور |

## 4. خارج النطاق
`Models/**` · `DataAccess/**` · `Migrations/**` · `Seeders/**` · أي `I*DesktopService` · `InventoryService.IncreaseStockAsync` نفسها (تُستهلك كما هي) · **استهلاك الدفعات عند الخصم** (مؤجَّل — بند 7 في `Inventory.md` §12.5) · `ExpiryDate` على سطر التسوية (مؤجَّل — بند 8) · المحاسبة.

## 5. القواعد الإلزامية
```text
BaseQuantity = InputQuantity × ProductUnits.Factor
BaseUnitCost = round(InputUnitCost ÷ ProductUnits.Factor, 2, AwayFromZero)
```
- `InventoryTransactionLines`: تُحفظ **الكمية والتكلفة المدخلة** (توثيق السند) + `BatchNo` الناتج.
- `InventoryBatches`: `QuantityReceived = QuantityRemaining = BaseQuantity` · `UnitCost = BaseUnitCost` · `IsClosed = false`.
- `WarehouseStocks`: `+= BaseQuantity` — **مرة واحدة لكل (مخزن، صنف)** بعد تجميع السطور.
- `Factor <= 0` ⇒ `Result.Failure` عربية، ولا كتابة.
