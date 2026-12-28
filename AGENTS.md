# AGENTS.md — Sales Management System (v5.0.0 — 2-Tier WinForms Edition)
# READ THIS FILE FIRST — BEFORE WRITING ANY CODE
# Platform: .NET 8 (net8.0 / net8.0-windows) | 2-Tier Architecture
# Code doctrine: Classic WinForms (NO MVVM) · Simple N-Layer (NO Clean Architecture) · No API layer · Reusable Helpers — one home per shared behaviour (`Helpers/` · `Global Classes/` · `Common/Helpers/`) — see §2.30 (`RULE-N169`…`N172`)
# WinForms Desktop + Business Logic Layer + SQL Server (no HTTP/API layer)

---

## 1. Project Overview

A local desktop sales management system for small retail shops.

**Solution Structure (7 Projects):**

```text
SalesSystem/
├── SalesSystem.Common/       ← Base entities + Enums (18) + Exceptions
├── SalesSystem.Models/       ← Domain entities/Models (~54 entities)
├── SalesSystem.DTO/          ← DTOs + Requests + Responses + Result<T>
├── SalesSystem.DataAccess/   ← EF Core + DbContext + Repositories + Migrations
├── SalesSystem.Business/     ← Business Logic Services (57 services)
├── SalesSystem.Desktop/      ← WinForms Desktop (frm* forms)
└── SalesSystem.Tests/        ← Tests
```

> **No API project.** The former `SalesSystem.API/` (ASP.NET Core + Controllers + Validators) has been removed. The solution is 2-Tier: the Desktop host calls BLL services in-process.

**Data Flow (NEVER break this chain):**

```text
Desktop (WinForms) → BLL Services → DataAccess (EF Core) → SQL Server
```

The Desktop never accesses the database directly (no `DbContext`/EF/SQL in the Desktop project); it always calls Business Layer services in-process.

**Mock mode (UI-first testing):** when `AppSettings.UseMockData = true`, each `I*DesktopService` is implemented by a `Mock*DesktopService` (in `Services/Mock/`) backed by in-memory `MockData` — no database required. When `false`, the same interface is implemented by a `Direct*Service` (in `Services/Direct/`) that calls the BLL in-process.

---

## 2. CONSTITUTION — Non-Negotiable Rules

### 2.1 Money and Quantity Types

| RULE | WHAT TO DO | WHAT NOT TO DO |
|------|-----------|----------------|
| RULE-001 | Use `decimal(18,2)` for ALL money | NEVER use `float`, `double`, `real`, or SQL `money` |
| RULE-002 | Use `decimal(18,3)` for ALL quantities | NEVER use `int` for quantities |
| RULE-009 | Use `decimal` in SQL Server | NEVER use `float`, `real`, or `money` in SQL |

### 2.2 Financial Formulas

```csharp
// Sales LineTotal — compute inside SalesInvoiceLine entity
LineTotal = (Quantity * UnitPrice) - DiscountAmount;

// Purchase LineTotal — compute inside PurchaseInvoiceLine entity
LineTotal = (Quantity * UnitPrice) - DiscountAmount;

// Invoice totals — compute inside Invoice entity
SubTotal    = Items.Sum(i => i.LineTotal);
NetTotal    = SubTotal - InvoiceDiscount + OtherCharges;
RemainingAmount = NetTotal - PaidAmount;
```

### 2.3 Database Transactions

ALL financial operations inside `BeginTransactionAsync`. Use `IUnitOfWork` for multi-table atomicity.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N213 | **المعاملة تتراجع عند `Result.Failure` لا عند الاستثناء وحده (Blocker مُصلَح — 2026-11-23):** `IUnitOfWork.ExecuteTransactionAsync<TResult>` كان ينفّذ `op()` ثم `CommitAsync` **بلا فحص النتيجة**، فالتراجع يحدث عند الاستثناء فقط؛ وبما أن كل خدمة تُعيد `Result.Failure` بدل الرمي (`RULE-006`) فكان كل `return Failure` داخل معاملة **يُودِع** ما كُتب قبلها (فاتورة مرحَّلة برسالة فشل · خصم مخزون بلا مستند مكتمل). **القاعدة:** المغلّف يفحص `result is Result failed && !failed.IsSuccess` ⇒ `RollbackAsync` + `ChangeTracker.Clear()` ثم يُعيد النتيجة كما هي؛ والاستثناء يبقى على مساره. **ممنوع** ترميم ذلك بإضافة `try/catch` أو `throw` في كل خدمة (`RULE-N205`) — الإصلاح في المغلّف الواحد. مسجَّل `TASK-039` · `docs/Inventory.md` §12.5 بند 15 |
| RULE-N215 | **ممنوع استدعاء خدمة تفتح معاملة من داخل `ExecuteTransactionAsync`:** `BeginTransactionAsync` على نفس `DbContext` يرمي عند وجود معاملة مفتوحة ⇒ فيتحوّل المسار إلى `Failure` (وبعد `RULE-N213` يتراجع كل ما كُتب). **القاعدة:** أي خطوة تُنفَّذ «بعد الحفظ» (الترحيل التلقائي · الطباعة · الإشعار) تعمل **بعد** إغلاق المعاملة بمعاملتها الخاصة — لا داخلها. الأثر المُكتشف: `SalesService.CreateAsync` و`PurchaseService.CreateAsync` كانا ينادِيان `PostAsync` داخل معاملتهما (`TASK-040`). والخدمات البدائية (`InventoryService` · `FifoAllocationService` · `DocumentSequenceService` · `ProductCostService` · `PricingService`) **لا تفتح معاملة** فاستدعاؤها داخل معاملة سليم |

### 2.4 Invoice Lifecycle

```text
Draft (1) → Posted (2) → Cancelled (3)
```

| RULE | DIRECTIVE |
|------|-----------|
| RULE-004 | NO hard delete for invoices — use `Status = Cancelled` — **ملاحظة (قرار المالك 2026-12-26):** `Cancelled` صار للمسودة فقط؛ الفاتورة المُرحَّلة (بيعاً/شراءً) لا تُلغى وتُعكس بمرتجع (`RULE-N263`) — و`Cancelled` يبقى للفواتير القديمة الملغاة قبل القاعدة وللمسودات |
| RULE-019 | Invoice states: Draft=1, Posted=2, Cancelled=3 — **ملاحظة (قرار المالك 2026-12-26):** الانتقال `Posted → Cancelled` ممنوع للبيع والشراء بعد القاعدة (`RULE-N263`)؛ الإلغاء من `Draft` فقط |
| RULE-N263 | **الفاتورة المُرحَّلة لا تُلغى (بيعاً وشراءً) — تُعكس بمرتجع بيع/شراء كامل أو جزئي يحدّد كمية المرتجع وبياناته (قرار المالك 2026-12-26):** نصّ القرار: «الفواتير التي تم ترحيلها يجب أن تُعكس عن طريق المرتجع… لا يمكن إلغاء الفواتير المُرحَّلة… مرتجع كامل أو مرتجع جزئي… ويحدد كمية المرتجع بالضبط… عمم على كل النظام» — ثم اختار المالك: «فواتير البيع والشراء فقط» · «إزالة زر الإلغاء + رفض في الخدمة» · «المسودة تبقى كما هي» · «الشراء في G5 والمبيعات في G6». **السبب:** الإلغاء بلا بيانات؛ المرتجع يؤرشف التاريخ والكمية والتفاصيل. **الإنفاذ (ثلاثي):** (1) `CancelAsync` يرفض `Posted` بالرسالة الموحّدة **«لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع شراء (كامل أو جزئي)»** (وللمبيعات «مرتجع بيع» — `G6`) **قبل أي قراءة/كتابة/معاملة** — والرفض في الخدمة الحقيقية والـMock بنفس النص الحرفي (`RULE-N167`) · (2) زر الإلغاء وبند قائمة السياق **للمسودة فقط** في شاشة القائمة، و**لا يظهر** في المحرر للمُرحَّل · (3) **المسودة تبقى كما هي** (`RULE-004` لا يزال يمنع الحذف النهائي للمستند). **خارج القاعدة (بقيت كما هي):** إلغاء المرتجعات · التسويات/الجرد/التحويلات/الرصيد الافتتاحي *(تحديث 2026-12-27: خرجت السندات والمصروفات من الاستثناء — تُمنع إلغاء المُرحَّل وتُعكس بمستند عكس — انظر التعديل أعلاه؛ وبقيت المرتجعات والتسويات/الجرد/التحويلات/الرصيد الافتتاحي كما هي)*. **التنفيذ:** الشراء في `G5` والمبيعات في `G6`. **مرجع التنفيذ:** `PurchaseService.CancelAsync` · `MockPurchaseInvoiceDesktopService.CancelAsync` · `frmListPurchases` · `frmAddUpdatePurchaseInvoice`. **تعديل (قرار المالك 2026-12-27 — نصّه: «المرحل ممنوع إلغاؤه. يتم عكسه» · «المرحل ممنوع إلغاؤه — يتم عكسه بعكس العملية لأرشفة البيانات»):** يمتد منع الإلغاء إلى **السندات (سند القبض · سند الصرف) والمصروفات** — المستند المُرحَّل لا يُلغى؛ يُعكس **بمستند عكس** (`TASK-084`: اتجاهان — عملية صرف تعكس سند قبض العميل · عملية قبض تعكس سند صرف المورد · يُختار بـradio buttons في شاشة واحدة · Stage A ثم موافقة ثم Stage B · الترحيل للمالك `RULE-N216`). **الإنفاذ (ثلاثي):** (1) `CancelAsync`/`DeleteAsync` في `CustomerReceiptService` · `SupplierPaymentService` · `ExpenseService` ترفض المُرحَّل **قبل أي معاملة** بالنصوص: «لا يمكن إلغاء سند قبض مُرحَّل — يجب عكسه بمستند عكس» · «لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس» · «لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس» — والنصوص نفسها حرفياً في الـMock (`RULE-N167`) · (2) زرّ «إلغاء المستند» وبند قائمة السياق **للمسودة فقط** في الشاشات الثلاث · (3) الملغى يبقى مرفوضاً («… ملغي بالفعل.»). **ملاحظة مقيسة:** سند الصرف يُنشأ مُرحَّلاً دائماً (R-1) ⇒ لا إلغاء له إطلاقاً حتى يُبنى المستند العاكس — بقرار المالك «نبقي كما هو». **والمستند العاكس أول شريحة بعد إغلاق G8.** |

### 2.5 Result Pattern

| RULE | DIRECTIVE |
|------|-----------|
| RULE-006 | ALL service methods return `Result<T>` or `Result` |

**Result<T> pattern (in SalesSystem.DTO.Common):**
```csharp
public class Result<T> : Result
{
    public T? Value { get; private set; }
    public static Result<T> Success(T value) => new Result<T> { IsSuccess = true, Value = value };
    public static new Result<T> Failure(string error, string? errorCode = null) => new Result<T> { IsSuccess = false, Error = error, ErrorCode = errorCode };
}
```

### 2.6 Architecture Boundaries

| RULE | DO THIS | DON'T DO THIS |
|------|---------|---------------|
| RULE-007 | Desktop screens call the BLL in-process — through a `Direct*Service` wrapper, never `HttpClient` | Desktop NEVER touches `DbContext`/EF/SQL directly |
| RULE-022 | `Direct*Service` wrappers translate DTOs only — all business logic lives in BLL services | `Direct*Service` NEVER contains business logic |
| RULE-024 | Use `IUnitOfWork` for multi-table ops | NEVER use raw DbContext in Services |

### 2.7 Stock Integrity

`WarehouseStocks.Quantity` has `CHECK (Quantity >= 0)`. Record EVERY stock change in `InventoryTransactions`.

**القواعد الأربع الإلزامية للمخزون (مصدر الحقيقة الكامل: `docs/Inventory.md` §12 — لا تُنسخ أرقامه هنا):**

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N206 | **الثابت الذهبي:** لكل `(WarehouseId, ProductId)` يجب أن يكون `WarehouseStocks.Quantity == SUM(InventoryBatches.QuantityRemaining)`. أي اختلاف = **عيب في الكود** لا في البيانات، ويُكتشف باستعلام `docs/Inventory.md` §12.6. وممنوع أي مسار يزيد الرصيد **بلا** إنشاء دفعة، أو يخصمه **بلا** استهلاك الدفعات (FIFO/FEFO) |
| RULE-N207 | **الوحدة الأساسية إلزامية في التخزين:** `WarehouseStocks` و`InventoryBatches` تُخزَّن **بالوحدة الأساسية فقط** — `BaseQuantity = InputQuantity × ProductUnits.Factor` و`BaseUnitCost = round(InputUnitCost ÷ Factor, 2, AwayFromZero)`. أما `InventoryTransactionLines` فتحفظ **الكمية والتكلفة كما أدخلها المستخدم** + `ProductUnitId` (توثيق السند). `Factor <= 0` ⇒ رفض عربي بلا كتابة |
| RULE-N208 | **العرض عكس الإدخال — تفكيك هرمي:** القراءة من `WarehouseStocks.Quantity` (لا من سطور الحركات) ثم القسمة على `Factor`؛ وفي شاشات الجرد والتقارير يُعرض **تفكيكاً هرمياً بباقي القسمة** من أكبر `Factor` إلى أصغره (قرار المالك 2026-11-23: `2 كرتون و1 باكت و1 حبة` بدل `2.291 كرتون`) |
| RULE-N209 | **المستند هو السبب الوحيد للحركة:** لا شاشة تكتب في `WarehouseStocks`/`InventoryBatches`/`InventoryTransactions` مباشرة — الكتابة تحدث عند **ترحيل مستند** (فاتورة · مرتجع · تسوية/رصيد افتتاحي) داخل معاملة واحدة، والمستند يحمل `AdjustmentType`/`MovementType` الصحيحين من التعدادات المعتمدة (`§3`) |
| RULE-N210 | **ترتيب الخصم ملزم ومقيس:** داخل معاملة واحدة — (0) `ValidateStockAsync` **قبل** المعاملة ⇒ (1) `DecreaseStockAsync` على `WarehouseStocks` ⇒ (2) `DeductFromBatchesAsync` على `InventoryBatches` ⇒ (3) `InventoryTransactions` + `Lines` ⇒ (4) حفظ واحد. **كمية سطر البيع بالوحدة الأساسية أصلاً فلا تُضرب في `Factor`** — الضرب في `Factor` يخص **الإدخال** (رصيد افتتاحي · شراء · إضافة) وحده. **FIFO/FEFO (قرار المالك 2026-12-23):** **FEFO تلقائياً** إذا كانت أي دفعة متبقية (`QuantityRemaining > 0`) للصنف في المستودع تحمل `ExpiryDate` — الترتيب: `ExpiryDate` تصاعدياً (والدفعات بلا تاريخ **آخراً**) ثم `Id`؛ وإلا **FIFO** بـ`Id`. **بلا شرط إعداد** — المرشِّح `QuantityRemaining > 0` وحده. وربط سطر الحركة بدفعاته **في جدول `InventoryTransactionLineBatches`** (`InventoryBatchId int` + `Quantity decimal(18,3)` — أرقام صحيحة لا نص؛ حُذف `InventoryTransactionLines.BatchNo` النصي نهائياً و`InventoryBatches.BatchNo`/`SupplierBatchNo` — `TASK-077` 2026-12-23)، و**`InventoryBatches.Id` هو رقم الدفعة الوحيد (1, 2, 3…)**، والاستعادة بالـ`Id` عند الإلغاء، وإلغاء الزيادة عبر `InventoryBatches.InventoryAdjustmentLineId`/`SalesReturnLineId`. المرجع المقيس: `docs/Inventory.md` §12.9 |
| RULE-N211 | **تكلفة سطر البيع تُكتب من الدفعات — هدف غير منفَّذ (عيب مفتوح مسجَّل):** `SalesInvoiceLine.SetUnitCost`/`SetProfitAmount` معلنان و**صفر مستهلك** ⇒ `UnitCost` و`ProfitAmount` = **0** في القاعدة والتقارير، فالربح المعروض = كامل مبلغ البيع. القاعدة لأي مسار بيع/مرتجع: تكلفة السطر = `InventoryBatchAllocation.UnitCost` المرجَّح للكمية المسحوبة، والربح = `LineTotal − (Quantity × UnitCost)`. **الإصلاح شريحة مستقلة** (`docs/Inventory.md` §12.5 بند 10) ولا يُنفَّذ ضمن توثيق أو ضمن مسار آخر · **تصحيح مؤرَّخ (2026-12-28 — `TASK-092` Stage B):** **مُصلَح فعلياً في `TASK-036`** — `SetUnitCost`/`SetProfitAmount` (`SalesInvoiceLine.cs:109,116`) **مستهلكان في `SalesService.cs:580-581`** (متوسط مرجّح من `InventoryBatchAllocation.UnitCost`) · تحقّق `2026-12-28` أثناء `TASK-092` Stage B (`docs/Inventory.md` §12.5 بند 10 ✅ مُغلق — `TASK-036`) — **النص التاريخي أعلاه قديم ولا يُبنى عليه** |
| RULE-N212 | **الزيادة على رصيد غير موجود تُنشئه بالكمية لا بصفر — عيب مقيس مفتوح (Blocker):** `InventoryService.IncreaseStockAsync` عند `stock == null` ينشئ `WarehouseStock.Create(warehouseId, productId, **0**)` **ولا ينادي `IncreaseQuantity`** (فهو في فرع `else`) ⇒ **أول** إدخال لأي (مخزن، صنف) يُسجَّل **0** وتضيع الكمية كاملة (رصيد افتتاحي · شراء · مرتجع بيع · إضافة تسوية). **القاعدة لأي مسار:** الصف الجديد يُنشأ **بالكمية نفسها** (`Create(w, p, quantity)`) — وممنوع `Create(…, 0)` متبوعاً بعدم زيادة. ونطاق الأثر مقيس: **موضع إنشاء واحد** (`InventoryService.cs:82`) و**7 مستدعين** — فالإصلاح سطر واحد يُصلح الجميع. مسجَّل في `docs/Inventory.md` §12.5 بند 12 |
| RULE-N214 | **سجل الحركة يُربَط بأبيه في الكيان لا في الخدمات (Blocker مُصلَح — 2026-11-23):** `InventoryTransaction` يُنشأ في الذاكرة (`Id = 0`) ثم تُضاف سطوره قبل الحفظ، وكان `InventoryTransactionLine.Create` يشترط `inventoryTransactionId > 0` فيرمي **في كل مسار ترحيل** (11 موضعاً في 6 خدمات) بعد أن يكون المستند قد حُفظ والمخزون خُصم. **القاعدة:** `Create` يقبل `0` (ويرفض السالب)، و`InventoryTransaction.AddLine` يستدعي `line.AttachTo(this)` فيسند EF المفتاح الأجنبي من الـnavigation عند الحفظ (`InventoryTransactionConfiguration.cs:70-73`). **ممنوع** حلّها بحفظ وسيط داخل كل خدمة (`RULE-N171`) — البيت الواحد هو الكيان. مسجَّل `TASK-038` · `docs/Inventory.md` §12.5 بند 14 |
| RULE-N217 | **تاريخ انتهاء الدفعة مشروط بحقل «الصنف ينتهي؟» — والدفعة لا تُنشأ بلا تاريخه (قرار المالك 2026-11-23):** (`Product.TrackExpiry` = المصدر **الوحيد** للحكم، وهو معروض في `frmCRUDCProductMaster`.) **كل دفعة** ناتجة عن **مستند إدخال** — فاتورة شراء · رصيد افتتاحي · تسوية إضافة/تصحيح موجب · دفعة احتياطية في مرتجع — تحمل `InventoryBatch.ExpiryDate` **من سطر المستند**. **عند `TrackExpiry = true`:** التاريخ **إلزامي**، ويُرفض ترحيل المستند بلا تاريخ برسالة عربية واحدة، **ولا تُكتب دفعة ولا رصيد**. **وعند `TrackExpiry = false`:** الدفعة `NULL` والحقل معطّل/مخفي. **المكان الواحد للقيمة على سطر المستند:** `PurchaseInvoiceLines.ExpiryDate` و`InventoryAdjustmentLines.ExpiryDate` (`date NULL` — أُضيفا 2026-11-23 بموافقة هيكل مكتوبة)، وتُمرَّر حصراً عبر `IFifoAllocationService.AddPurchaseBatchesAsync(expiryDate: …)`. **ممنوع** `expiryDate: null` مفروض في أي مسار إدخال (القياس قبل الإصلاح: `PurchaseService.cs:480` و`InventoryAdjustmentService.cs:192,218`). و**FEFO** (`RULE-N210`) لا تعمل على دفعة بلا تاريخ ⇒ هذا الحقل هو مُدخلها. مسجَّل `TASK-046` |
| RULE-N225 | **كمية الحركة في تسوية المخزون = الفعلي − المتوقع (موقّعة) لكل الأنواع (قرار المالك 2026-12-15 — `TASK-053`):** «المتوقع» رصيد مسجَّل قبل التسوية و«الفعلي» بعد الجرد — `delta = Actual − Expected`؛ `delta > 0` ⇒ زيادة (دفعة واحدة + تاريخ انتهاء إلزامي لصنف ينتهي — `RULE-N217`) · `delta < 0` ⇒ خصم بـ`|delta|` · `delta == 0` ⇒ لا حركة. **البيت الواحد `InventoryAdjustmentQuantity.SignedDelta`** في `SalesSystem.Common/Helpers/` — يستهلكه `InventoryAdjustmentService.PostAsync/CancelAsync` والـMock وشاشة التسوية؛ **ممنوع** نسخ المعادلة في أي ملف (`RULE-N172`). **والإلغاء يعكس نفس `delta` الموقّع.** مسجَّل `TASK-053` + `TASK-055` |

### 2.8 Desktop WinForms Patterns (2-Tier)

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N01 | ALL WinForms use `frm*` naming convention — NEVER `*View` or `*Window` |
| RULE-N02 | Forms are resolved via DI (`Program.ServiceProvider.GetRequiredService<T>()`) — NEVER `new frmXxx()` |
| RULE-N03 | Forms receive `IServiceProvider` via constructor injection and resolve services with `_serviceProvider.GetRequiredService<T>()` |
| RULE-N04 | Resolved services are exposed as typed properties (e.g., `private ICustomerDesktopService DesktopService => _serviceProvider.GetRequiredService<ICustomerDesktopService>();`) |
| RULE-N05 | `I*DesktopService` interfaces live in `Services/Interfaces/`; real implementations (`Direct*Service`) live in `Services/Direct/`, mock implementations (`Mock*DesktopService`) in `Services/Mock/` |
| RULE-N06 | `Direct*Service` classes call BLL services in-process via constructor injection (e.g. `SalesSystem.Business.Interfaces.Services.ICustomerService`) — NEVER `HttpClient`, never HTTP |
| RULE-N07 | Global exception handlers in `Program.cs`: `Application.ThreadException` + `AppDomain.CurrentDomain.UnhandledException` |
| RULE-N08 | User feedback follows `docs/GOVERNANCE/USER-MESSAGING-POLICY.md` (`clsInputFeedback.ShowRejectTooltip` inline for fields · contextual for business rules · `clsDialogs.Error` for technical errors · `clsDialogs.Success` after every successful user operation). Direct `MessageBox.Show` outside `Global Classes/clsDialogs.cs` is forbidden (`RULE-N169`) |
| RULE-N09 | Forms are shown modally via `ShowDialog()` — NEVER non-modal for data-entry screens |
| RULE-N10 | Every `I*DesktopService` interface is registered in the `Program.cs` DI container — mapped to `Mock*DesktopService` (mock mode) or `Direct*Service` (real mode) |

**Service Resolution Pattern:**
```csharp
// SalesSystem.Desktop/Screens/Customers/Forms/frmAddUpdateCustomer.cs
public partial class frmAddUpdateCustomer : Form
{
    private readonly IServiceProvider _serviceProvider;

    public frmAddUpdateCustomer(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private ICustomerDesktopService DesktopService
        => _serviceProvider.GetRequiredService<ICustomerDesktopService>();
}
```

**Program.cs DI Registration:**
```csharp
// DataAccess + Business Logic (2-Tier: Desktop calls BLL in-process)
services.AddDbContext<SalesDbContext>(options =>
    options.UseSqlServer(context.Configuration.GetConnectionString("DefaultConnection")));
services.AddScoped<IUnitOfWork, UnitOfWork>();
services.AddScoped<BizInterfaces.ICustomerService, BizServices.CustomerService>();
// ... all BLL services

// Mock / Real service toggle (switch UseMockData in appsettings.json)
if (appSettings.UseMockData)
{
    services.AddTransient<ICustomerDesktopService, MockCustomerDesktopService>();
    services.AddTransient<IProductDesktopService, MockProductDesktopService>();
    services.AddTransient<IWarehouseDesktopService, MockWarehouseDesktopService>();
    services.AddTransient<ISalesInvoiceDesktopService, MockSalesInvoiceDesktopService>();
    services.AddTransient<ISettingsDesktopService, MockSettingsDesktopService>();
    services.AddScoped<BizInterfaces.IAuthService, MockAuthService>();
}
else
{
    services.AddTransient<ICustomerDesktopService, DirectCustomerService>();
    services.AddTransient<IProductDesktopService, DirectProductService>();
    services.AddTransient<IWarehouseDesktopService, DirectWarehouseService>();
    services.AddTransient<ISalesInvoiceDesktopService, DirectSalesInvoiceService>();
    services.AddTransient<ISettingsDesktopService, DirectSettingsService>();
    services.AddScoped<BizInterfaces.IAuthService, BizServices.AuthService>();
}

// Forms
services.AddTransient<frmLogin>();
services.AddTransient<frmMain>();
// ... all forms
```

### 2.9 Direct BLL Pattern

There are no HTTP controllers, no routes, no JWT policies to configure for data screens. The Desktop communicates with the backend through thin `Direct*Service` wrappers.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N11 | `Direct*Service` implements the `I*DesktopService` interface and delegates to a single BLL service — no business logic of its own |
| RULE-N12 | `Direct*Service` returns the BLL's `Result<T>` unchanged (or maps paged results to the interface's shape) — never rewraps error messages |
| RULE-N13 | Every method passes `CancellationToken` through and supplies the current `UserId` from `ISessionService.Current?.UserId` where the BLL requires it |
| RULE-N14 | Exceptions never escape a `Direct*Service` — BLL returns `Result<T>`; unexpected exceptions are returned as `Result.Failure` with an Arabic message |
| RULE-N15 | FluentValidation (where used) lives in the BLL/validators — there is no API pipeline to run it |

### 2.10 Entity Base Classes

| Class | Id | CreatedAt | CreatedByUserId | UpdatedAt | UpdatedByUserId | IsActive | Status |
|-------|----|-----------|-----------------|-----------|-----------------|----------|--------|
| **Entity** | int PK | — | — | — | — | — | — |
| **AuditableEntity** | int PK | datetime2 | int null | datetime2 null | int null | — | — |
| **ActivatableEntity** | int PK | datetime2 | int null | datetime2 null | int null | bit default 1 | — |
| **DocumentEntity** | int PK | datetime2 | int null | datetime2 null | int null | — | tinyint |
| **LongEntity** | bigint PK | — | — | — | — | — | — |

### 2.11 NuGet Packages

القائمة أدناه مقروءة من ملفات `.csproj` الفعلية (تحقّق: `Select-String -Path *.csproj -Pattern "PackageReference"`).

| Package | Version | Project |
|---------|---------|---------|
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.0 | DataAccess |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.0 | DataAccess |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.0 | DataAccess |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.10 | Desktop (تصميم/هجرات) |
| `Microsoft.EntityFrameworkCore` | 10.0.0 | Business |
| `Microsoft.Extensions.Hosting` | 10.0.0 | Business |
| `Microsoft.Extensions.Hosting` | 10.0.7 | Desktop |
| `Microsoft.Extensions.Logging.Abstractions` | 10.0.0 | Common |
| `FluentValidation` | 11.3.0 | Business |
| `BCrypt.Net-Next` | 4.0.3 | Business · DataAccess |
| `Microsoft.AspNetCore.DataProtection` | 10.0.10 | DataAccess |
| `ClosedXML` | 0.105.0 | DataAccess · Desktop (Excel export) |
| `QuestPDF` | 2024.3.0 | DataAccess (A4 PDF) |
| `System.Drawing.Common` | 10.0.0 | DataAccess |
| `Serilog` | 4.3.1 | Desktop |
| `Serilog.Sinks.File` | 7.0.0 | Desktop |
| `xunit` · `xunit.runner.visualstudio` · `Microsoft.NET.Test.Sdk` · `coverlet.collector` | 2.9.3 · 3.1.4 · 17.14.1 · 6.0.4 | Tests |
| `Microsoft.Extensions.Http` | 10.0.7 | DataAccess — ⚠️ مرجع ميت — يُزال (`RULE-N123`) |
| `Serilog.AspNetCore` | 10.0.0 | DataAccess — ⚠️ مرجع ميت — يُزال (`RULE-N123`) |

> حُذفت مع مشروع الـ API خمس حزم: `FluentValidation.AspNetCore`، `Microsoft.AspNetCore.Authentication.JwtBearer`، `Swashbuckle.AspNetCore`، `Microsoft.Extensions.Hosting.WindowsServices`، `Serilog.Sinks.EventLog`.
> **تنبيه:** `Serilog.AspNetCore` و`Microsoft.Extensions.Http` **لا تزالان معلنتين في `SalesSystem.DataAccess.csproj` ولا يستخدمهما أي كود** — مرجع ميت يُزال عند أول مساس بالملف (`RULE-N123`). كذلك `System.Text.Json` و`SixLabors.ImageSharp` لم تعودا مرجعيتين في أي مشروع، وأُزيلت صفوفهما من الجدول.

### 2.12 WinForms UI Conventions

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N20 | ALL forms use `RightToLeft = Yes` and `RightToLeftLayout = true` for Arabic UI |
| RULE-N21 | ALL forms use `Tahoma` font family |
| RULE-N22 | DataGridView with `AllowUserToAddRows = false`, `ReadOnly = true`, `SelectionMode = FullRowSelect` |
| RULE-N22a | استثناء موثّق ومقصود: شبكة إدخال سطور الفاتورة `dgvItems` في `frmAddUpdateSalesInvoice` تستخدم `AllowUserToAddRows = true` و `SelectionMode = CellSelect` وتحريراً داخل الخلية (إدخال مباشر بالباركود/التحرير السريع) | `RULE-N22` تبقى إلزامية لكل شبكات العرض والقوائم والتقارير؛ الاستثناء لا يُعمَّم على أي شبكة أخرى |
| RULE-N23 | ContextMenuStrip on DataGridView for row operations — 🔄 14 شبكة من 77 شبكة حتى الآن؛ إلزامية لشاشات القوائم والمستندات، وليست شرط إغلاق لكل شاشة عرض |
| RULE-N24 | نمط التصفية: `cbFilterBy` + `txtFilterValue` **داخل `gbFilter`** (§2.22) مع تصفية فورية؛ وبناء `DataView.RowFilter` حصراً عبر `RowFilterHelper.Like/Escape` على أعمدة معروفة (`Name`/`Barcode`/`Phone`) — ممنوع إدراج قيمة المستخدم خاماً أو المقارنة بنص عربي مباشر (`RULE-N60`) |
| RULE-N25 | Loading data: `async void` handlers with try/catch and `clsDialogs.Error` on unexpected technical error (see `docs/GOVERNANCE/USER-MESSAGING-POLICY.md`; never raw `MessageBox.Show`) |
| RULE-N26 | Cursor feedback: `Cursor = Cursors.WaitCursor` before async operations, restore in finally |
| RULE-N27 | Form pattern: Header label (lblMode, Dock=Top, colored) + Filter bar + DataGridView + Footer buttons |
| RULE-N28 | All user-facing messages in Arabic |
| RULE-N29 | Error messages: log once where the original exception is caught (BLL logs & returns safe Arabic message + technical `ErrorCode` so UI calls `clsDialogs.Error(msg)` without re-logging; UI-caught exception calls `clsDialogs.Error(ex, msg)`). Never expose `ex.Message` or secrets |
| RULE-N30 | Forms handle dispose pattern: `components?.Dispose()` in `Dispose(bool)` |

> **إلزامي:** أي نموذج جديد (أو نموذج يُعاد بناؤه) يجب أن يجتاز قائمة الإلزام في §2.21 قبل اعتباره مكتملاً.

### 2.13 المستخدمون (Users) — مصادقة MVP + الصلاحيات مؤجلة إلى V2 (§2.29)

النظام في MVP أحادي المستخدم: مصادقة واحدة (دخول + كلمة سر) بلا نظام صلاحيات. الشاشات: `frmUserMaster` (الدليل المدمج) + `frmPasswordChange` + `frmBackup` (في `Screens/Settings/Forms/` منذ 2026-12-23).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N35 | ✅ مطبَّق — `User.Create()` is passwordless — `MustChangePassword = true` by default |
| RULE-N36 | ✅ مطبَّق — Password hashing via BCrypt (work factor 12) in service layer (`UserService`/`AuthService`) |
| RULE-N37 | ✅ مطبَّق — Lockout after 5 failed login attempts (`LoginAttempts >= 5 → IsLocked = true`) |

**🔒 مؤجل إلى V2 — أُزيل من الكود:**

`RULE-N31`…`RULE-N34` (الأدوار والصلاحيات) **لم تُنفَّذ ولم تبقَ في الكود**: لا يوجد `PermissionsMask` على `User`، ولا كيان `Role` في `SalesSystem.Models`، ولا شاشة `frmRoles` (ولا أي زر/فحص `HasPermission` في الشاشات) — وهذا متوافق مع §2.29 (`RULE-N105`). يبقى `UserRole` في `SalesSystem.Common.Enums` **كوسم جلسة فقط**: `frmLogin` يضبط `Admin`/`Observer` في `UserSession.Role`، ويُستهلك في `NavigationItem.MinRole` وعرض لوحة التحكم — لا في أي فحص صلاحيات.

### 2.14 Desktop Service Interface Pattern (`I*DesktopService` → `Direct*Service`)

العقد يُسمّى `I<Entity>DesktopService` — لا علاقة له بأي HTTP؛ هو واجهة الطبقة المكتبية فوق BLL. التنفيذ الحقيقي `Direct*Service` غلاف رقيق فوق BLL (ليس HTTP).

```csharp
// Interface (Services/Interfaces/)
public interface IUserDesktopService
{
    Task<Result<List<UserDto>>> GetAllAsync();
    Task<Result<UserDto>> GetByIdAsync(int id);
    Task<Result<UserDto>> CreateAsync(CreateUserRequest request);
    Task<Result<UserDto>> UpdateAsync(int id, UpdateUserRequest request);
    Task<Result> DeleteAsync(int id);
    Task<Result> ResetPasswordAsync(int id, ResetPasswordRequest request);
}
```

```csharp
// Implementation (Services/Direct/) — calls the BLL in-process
using SalesSystem.Desktop.Services.Interfaces;
using ISessionService = SalesSystem.Desktop.Services.Interfaces.ISessionService;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

public class DirectCustomerService : ICustomerDesktopService
{
    private readonly BizInterfaces.ICustomerService _bll;
    private readonly ISessionService _session;

    public DirectCustomerService(BizInterfaces.ICustomerService bll, ISessionService session)
    {
        _bll = bll;
        _session = session;
    }

    private int UserId => _session.Current?.UserId ?? 0;

    public async Task<Result<IReadOnlyList<CustomerDto>>> GetAllAsync(
        string? search = null, bool includeInactive = false, CancellationToken ct = default)
    {
        try
        {
            // PagedResult<CustomerDto> → IReadOnlyList<CustomerDto>
            var r = await _bll.GetAllAsync(search, 1, int.MaxValue, includeInactive, ct);
            return r.IsSuccess
                ? Result<IReadOnlyList<CustomerDto>>.Success(r.Value!.Items.ToList())
                : Result<IReadOnlyList<CustomerDto>>.Failure(r.Error ?? "تعذر تحميل قائمة العملاء", r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<CustomerDto>>.Failure("تعذر تحميل قائمة العملاء");
        }
    }

    public Task<Result<CustomerDto>> GetByIdAsync(int id, CancellationToken ct = default)
        => _bll.GetByIdAsync(id, ct);

    public Task<Result<CustomerDto>> CreateAsync(CreateCustomerRequest r, CancellationToken ct = default)
        => _bll.CreateAsync(r, UserId, ct);

    public Task<Result<CustomerDto>> UpdateAsync(int id, UpdateCustomerRequest r, CancellationToken ct = default)
        => _bll.UpdateAsync(id, r, UserId, ct);

    public Task<Result> DeactivateAsync(int id, CancellationToken ct = default)
        => _bll.DeleteAsync(id, UserId, ct);

    public Task<Result> ReactivateAsync(int id, CancellationToken ct = default)
        => _bll.ReactivateAsync(id, ct);
}
```

> كل عضو في الـ wrapper مُغلَّف بـ try/catch يُعيد `Result.Failure` برسالة عربية (`RULE-N14`).
>
> BLL interfaces live in `SalesSystem.Business.Interfaces.Services` (Aliased as `BizInterfaces`). Implementations are registered as `Scoped` BLL services in `Program.cs`.

### 2.16 Mock Data / UI-First Testing

The Desktop app supports a mock-data mode so the UI can be built and tested without a database.

| Aspect | Detail |
|--------|--------|
| Flag | `AppSettings.UseMockData` in `SalesSystem.Desktop/appsettings.json` (default `true`) |
| Mock implementations | `SalesSystem.Desktop/Services/Mock/` (43 ملفاً) — `MockAuthService` plus mock implementations of the `I*DesktopService` interfaces (`MockCustomerDesktopService`, `MockProductDesktopService`, `MockWarehouseDesktopService`, `MockSalesInvoiceDesktopService`, `MockSettingsDesktopService`, `MockDashboardDesktopService` — `RULE-N68`) and the five report mocks (`MockSalesReportDesktopService`, `MockPurchaseReportDesktopService`, `MockFinancialReportDesktopService`, `MockCashBoxReportDesktopService`, `MockReportDesktopService` — `RULE-N75`) مع `MockData` مشترك في الذاكرة |
| Switching | Set `UseMockData` to `true` (mock) or `false` (real BLL/DB) in `appsettings.json`; `Program.cs` maps each `I*DesktopService` to `Mock*DesktopService` or `Direct*Service` at startup |
| Indicator | `frmMain` appends `وضع التجربة (Mock)` to the title bar when mock mode is active |
| Login | In mock mode, log in with a seeded account picked from the ComboBox and its demo password (`123456`) — no database required. A wrong password, a locked user and an inactive user are refused with Arabic messages; the login screen refuses an empty password locally |

**Workflow rule:** Test UI/UX with mock data **before** wiring the real BLL (UI-first). Mock mode requires no database and no server running.

**Two-stage law (binding — `RULE-N165`…`N168` in §2.37):** every new screen or feature with a data path is delivered in **Stage A (mock)** and handed to the owner as the **UI & UX QA round** — `frm*` + `I*DesktopService` + `Mock*DesktopService` + in-memory seeds, `UseMockData = true`, no `Business/**`, no `DataAccess/**`, no `Services/Direct/**`, no migration, no real save. **Stage B (real backend + DB save) starts only after the owner's explicit written approval** of the Stage A result. Mock login/credentials and seeded demo data exist only so the owner can review behaviour; they are not a substitute for the approval gate.

**Mock coverage gate (binding — `RULE-N173`…`RULE-N176` in §2.37):** every module must be openable **and saveable** in mock mode with **no database** before the owner is asked to review it — a `Mock<Entity>DesktopService` for each data contract, registered in the `UseMockData` branch of `Program.cs`, backed by in-memory Arabic seeds covering the happy path, a rejection case and the money/stock effect. **`docs/MOCK-COVERAGE.md` is the single source of truth** for that coverage (module × contract × mock × seeds × parity × verdict); no screen, brief, or section of this file repeats its numbers (`RULE-N169`/`RULE-N174`). The `mock-qa` agent certifies it (read-only) and its verdict is **gate 0c** before any Stage A handover to the owner.

**System-wide, not only new screens (`RULE-N177`/`RULE-N178`):** **no one edits a module's backend** (`Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` · migrations · seeders) **until that module's mock coverage is certified and the owner has approved its mock behaviour in writing.** Order is fixed for every module — old or new: *close the mock coverage → hand the mock build to the owner for UI & UX → record the written approval → only then touch the backend.* A module with `غير مؤهل — فجوة تغطية` is **backend-frozen** until its coverage row in `docs/MOCK-COVERAGE.md` turns green.

### 2.17 مراحل التنفيذ (Phases)

خطة تطوير الواجهة تُنفَّذ على ثلاث مراحل، ولكل مرحلة معيار إغلاق قابل للتحقق:

| المرحلة | النطاق | معيار الإغلاق | الحالة |
|---|---|---|---|
| أ — الدين المعماري | إغلاق `RULE-N05`/`RULE-N06` بالكامل: كل شاشة في `Desktop/Screens/**` تتحدث مع BLL **فقط** عبر `I*DesktopService` → `Direct*Service` | `grep -r "SalesSystem.Business" SalesSystem/SalesSystem.Desktop/Screens` = **0 نتائج**، و`HttpClient` = 0، و`dotnet build` = 0 أخطاء | ✅ **مغلقة** — `SalesSystem.Business` في `Screens` = 0، و`ViewModel\|HttpClient` في المشروع كله = 0 |
| ب — UX دليل الأصناف | `frmCRUDCProductMaster` + `frmProductUnitMaster`: مؤشر وضع، آلة حالة الأزرار، تنقل لوحة المفاتيح، شبكة أغنى، تحقق دقيق | البنود B1–B11 من خطة التحسين منفَّذة ومُختبرة يدوياً | ✅ **مغلقة** — الشاشتان موجودتان ومكتملتان (هما النمط المرجعي في §2.22) |
| ج — شاشة فاتورة البيع | تثبيت استثناء `RULE-N22a` + تحسينات متقدمة (تفقيط حيّ داخل تحرير الخلية عبر `EditingControlShowing`) | الاستثناء موثّق هنا + الشاشة تعمل بوضعي Mock/Real | ✅ **مغلقة** — `RULE-N22a` موثّق ونشط، و`frmAddUpdateSalesInvoice` هي الشاشة المرجعية للتفقيط الحيّ |

> **قاعدة:** لا تُفتح مرحلة جديدة قبل إغلاق سابقتها، ولا يُعاد فتح مرحلة مغلقة إلا بقرار صريح من المالك.

### 2.18 معيار لوحة المفاتيح والتركيز (Keyboard & Focus Standard)

كل شاشة إدخال/دليل (Master) يجب أن تلتزم بهذه القواعد، وتُستدعى الأدوات من `KeyboardHelper` وليس بكود مكرر داخل الشاشة:

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N40 | كل شاشة إدخال تستدعي الأربعة معاً في المُنشئ: `WireEnterAsTab` + `WireSelectAllOnFocus` + `WireFocusHighlight` + `WireArrowNavigation` — الاستثناء الوحيد: شاشات العرض للقراءة فقط |
| RULE-N41 | **تحديد القيمة الحالية:** عند دخول المؤشر إلى أي حقل نصي/رقمي تُحدَّد قيمته بالكامل، ويجب أن يعمل ذلك **بالفأرة وبلوحة المفاتيح معاً** (النقر بالفأرة يجب أن يحدد القيمة أيضاً، دون إلغاء إمكانية وضع المؤشر أو تحديد جزء بالسحب) |
| RULE-N42 | `Enter` في حقل الباركود = بحث فوري: إن كان الباركود مسجّلاً يُحمَّل السجل للتعديل ويُحدَّد سطره في الشبكة؛ وإن كان جديداً يبقى الكود في الحقل وينتقل المؤشر إلى حقل الاسم (إدخال سريع بالسكانر) |
| RULE-N43 | آلة حالة الأزرار: «جديد/حفظ» مفعّلان في وضع الإضافة، و«تعديل/حذف» مفعّلان فقط عند وجود سجل محدد؛ ومعطّلة = رمادية بنص باهت (`WireButtonDisabledVisual`) وليس فقط `Enabled = false` |
| RULE-N44 | مؤشر الوضع إلزامي: `lblMode` أعلى الشاشة يوضّح «إضافة … جديد» أو «تعديل …: <الاسم>»، ويتحدث مع كل تغيير للحالة |
| RULE-N45 | أسهم RTL بين الحقول: يمين/أعلى = الحقل السابق، يسار/أسفل = الحقل التالي؛ ولا تُطبَّق على `ComboBox` ولا `DataGridView` حتى تحتفظ بسلوكها الأصلي |
| RULE-N46 | لون الحقل النشط = **نفس لون التحديد** — مفتاح واحد `ThemePalette.SelectionRowColor` (قرار المالك 2026-11-15، افتراضه `#FFFFB4` = `(255,255,180)`) يُقرأ **حيّاً**: تُمرَّر الشاشة `ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)` فيلتقط الـHelper القيمة الحيّة عند كل دخول (`RULE-N54b`)، ويُعاد اللون الأصلي عند `Leave` |
| RULE-N47 | اختصارات موحّدة للشاشات: `F2` = جديد، `F5` = تحديث، `Esc` = إلغاء الحقل/مسحه — وتظهر في `ToolTip` لكل زر |
| RULE-N147 | **Enter = الزر الأساسي للوضع الحالي:** وضع العرض ⇒ «جديد» · وضع الإضافة ⇒ «إضافة/حفظ» · وضع التعديل ⇒ «تعديل». التوصيل حصراً عبر `KeyboardHelper.WireModeEnter(this, _PrimaryActionButton)` في المُنشئ + `AcceptButton = _PrimaryActionButton()` داخل `_ApplyModeState()` — و`Enter` داخل حقل إدخال يبقى «الحقل التالي» (`RULE-N40`)، وعلى زر/مربع اختيار يبقى تنفيذ العنصر نفسه. الشاشة المرجعية: `frmCRUDCProductMaster` — ✅ منفّذ في **26/26** شاشة تصفية (2026-11-14) |
| RULE-N153 | **Enter داخل شبكة السطور لا يُنفِّذ الزر الأساسي أبداً:** في شاشات المستندات (فواتير · مرتجعات · تسويات · جرد · تحويل · بضاعة أول المدة · POS) الشبكة هي مكان الإدخال السريع بـ`Enter`، فتُعيد `_PrimaryActionButton()` قيمة `null` عند `ContainsFocus`/`IsCurrentCellInEditMode` للشبكة، ويُفرَّغ `AcceptButton` عند دخول الشبكة ويُعاد عند `Leave` — وممنوع ترحيل/حفظ مستند من داخل شبكة السطور، والترحيل المالي يبقى على زرّه و`F4` + تأكيد صريح |
| RULE-N191 | **Enter يمشي بترتيب العرض ثم يُسلِّم لزر الوضع:** داخل نطاق لوحة المحرر ينتقل `Enter` حقلاً بحقل **كما يراه المستخدم** — صفاً صفاً من الأعلى إلى الأسفل، وفي كل صف من اليمين إلى اليسار في RTL — قياساً بإحداثيات الشاشة (`PointToScreen`) لا بـ`TabIndex`؛ وبعد آخر حقل **يُركِّز** زر الوضع الأساسي (`_PrimaryActionButton()`: جديد/إضافة/تعديل) **بلا تنفيذ**، فلا حفظ بـ`Enter` وحده. التوصيل حصراً `KeyboardHelper.WireEnterAsTab(scope, primaryButton)`، والحقول خارج النطاق (البحث/التصفية) تحتفظ بسلوك `SelectNextControl`، ومربع القائمة المنسدلة المفتوح يملك `Enter` (يُثبّت العنصر ويُغلق القائمة)، وحقل خارج السلسلة (`TabStop=false`) ينتقل إلى التالي في ترتيب العرض. **⚠️ شرط بقاء السلوك حيّاً:** `Enter` يجب أن يُعلَن مفتاح إدخال في `PreviewKeyDown` على الحقل **وعلى أبنائه الداخلية**، وإلا ابتلعه `AcceptButton` قبل وصوله إلى `KeyDown` (`RULE-N193`). الشاشة التجريبية الوحيدة: `frmCRUDCProductMaster` (`pnlFields`) — 🔄 بانتظار شهادة المالك، ولا تعميم قبلها (`RULE-N184`)، **وتستدعي الشاشة إحدى الواجهتين لا الاثنتين** (الحارس يمنع الاشتراك المزدوج لكن «الأول يفوز» صامتاً) · **والخطوة لا تُنفَّذ من حقل مطلوب فارغ:** يبقى التركيز عليه مع ✗ والرسالة والومضة (`RULE-N194`) |

---

### 2.19 لوحة ألوان النظام الموحّدة (System Palette) — إلزامية لكل الشاشات

**قرار المالك (2026-11-16) — اللوحة المحايدة المهنية بدل الأخضر المتقارب:** كانت خلفية الشاشة والحاويات وصناديق المجموعات وأشرطة العنوان بدرجات متقاربة من الأخضر، فاندمجت العناصر وضاع التباين وأُجهدت العين. اللوحة الرسمية الآن **محايدة مهنية تُعطي عمقاً بصرياً**: خلفية الشاشة **رمادية فاتحة** `(240,242,245)` · الحاويات والأشرطة وصناديق المجموعات **بيضاء** لتبرز الحقول · رؤوس الشبكة **فحمية داكنة** `(52,58,64)` · والتحديد **بيج فاتح** `#FFF3CD`. والهوية الخضراء بقيت في **شريط العنوان (زمردي `16,150,96`) وأزرار الإجراءات الأساسية والـ Branding فقط**.

مصدر القيم الوحيد للشاشات هو `GreenThemeHelper` (في `SalesSystem.Desktop/Helpers/` — **اسمه تاريخي ولا يُعاد تسميته**: 95 مستهلكاً بلا مكسب بصري)، وقيمه الحيّة تُقرأ من `ThemePalette` (RULE-N54a)، وممنوع تكرار قيم الألوان داخل أي شاشة. **تغيير اللوحة مستقبلاً يُكلَّف ملفاً واحداً** — البروتوكول في §2.40 (`RULE-N188`…`RULE-N190`).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N50 | كل شاشة تستدعي `GreenThemeHelper.Apply(this)` **كآخر خطوة** في تهيئة المظهر (بعد `ThemeHelper.ApplyMainFormStyle`/`ApplyButtonStyle`)، لأن `ThemeHelper` يفرض خلفية بيضاء وخط `Segoe UI` فيمحو الأخضر |
| RULE-N51 | كل `DataGridView` تُطبَّق عليها `GreenThemeHelper.ApplyGrid(dgv)` — رؤوس بلون `GridHeaderColor` `(14,165,103)` بنص أبيض، وخلفية `GridBackgroundColor` `(220,240,220)`، وأسطر متبادلة `GridAlternateRowColor` `(245,252,245)`، وخطوط `GridLineColor` `(205,225,205)`. `ThemeHelper.ApplyDataGridViewStyle` **ممنوعة** بعدها (تفرض رؤوساً رمادية `(248,249,250)` فتمحو الثيم) |
| RULE-N51a | **الثيم لا يمحو ألوان المصمّم.** `GreenThemeHelper.Apply` لا يُعيد تلوين حاوية (`Panel` · `FlowLayoutPanel` · `TableLayoutPanel` · `GroupBox`) في ثلاث حالات: (1) **ورثت** خلفية أبيها لأن المصمّم لم يضبط لها لوناً (Ambient)، (2) كانت معطّلة، (3) لوّنها المصمّم بلونٍ خاص خارج لوحة الثيم. التلوين التلقائي مقصور على حاوية لوّنها المصمّم صراحةً بأحد ألوان الثيم. السبب: فرض `BarBackground`/`GroupBackground` على حاوية ورثت الأخضر يحوّل الشاشة وقت التشغيل إلى رمادي باهت بخلاف المصمّم (`RULE-N134`/`RULE-N139`) |
| RULE-N52 | `ApplyGrid` لا تلمس `ReadOnly` ولا `SelectionMode` ولا `AllowUserToAddRows` ولا `DataSource` — كل شبكة تعلن سلوكها بنفسها حسب `RULE-N22`/`RULE-N22a` |
| RULE-N53 | لون شريط العنوان (`lblMode`/`lblTitle`) يُطبَّق بـ `GreenThemeHelper.ApplyHeader(label)` — **لون واحد مسطّح** من مفتاح `ThemePalette.HeaderBarColor` (أخضر `(14,165,103)` بنص أبيض — الجيل الرابع 2026-11-16؛ ولا تدرّج: مفاتيح التدرّج أُزيلت بقرار المالك)، والنص الداكن للنصوص المهمة هو `GreenThemeHelper.TextStrong` `(14,82,52)` |
| RULE-N54 | ممنوع كتابة قيم ألوان الثيم الأخضر كأرقام داخل الشاشات — تُستهلك من ثوابت `GreenThemeHelper` فقط؛ وأي لون جديد يُضاف هناك لا في الشاشة — ويجب أن تظهر نفس القيم في `*.Designer.cs` بقيم حرفية مطابقة (انظر `RULE-N134`): المصمّم = وقت التشغيل — وتطابق الاتجاهين (المصمّم = التشغيل) معيار مستقل في §2.35 (`RULE-N140`…`N144`). |
| RULE-N54a | **اللوحة القابلة للتخصيص (2026-11-14 — المرحلة أ):** `GreenThemeHelper`/`ThemeHelper` تبقى **الواجهة الوحيدة** التي تستهلكها الشاشات (نفس الأسماء ونفس النوع `Color`)، لكن قيمها تُقرأ وقت العرض من `ThemePalette` (في `Helpers/`) — **24 لوناً** في ست مجموعات (الشاشة الرئيسية · الأزرار · الصناديق والأشرطة · الشبكة · **التحديد والحقل النشط** · حالات العرض) قابلة للتعديل من `frmChangeSystemColorsSettings`. افتراضيات `ThemePalette` هي نفس القيم الحرفية التي تحملها المصمّمات، فيبقى «المصمّم = التشغيل» صحيحاً على اللوحة الافتراضية (`RULE-N134`/`RULE-N140`) — و**كل قيمة افتراضية سابقة** تُسجَّل في `ThemePalette.RetiredDefaults` فتبقى «لون ثيم» يُعاد تلوينه وقت التشغيل، فلا يلزم مسّ 95 مصمّماً في كل تغيير لاحق (`RULE-N189`/§2.40). **إلزامي:** ممنوع أن تكرّر أي شاشة/خدمة قائمة المفاتيح أو التسميات أو المجموعات أو الافتراضيات — تُستهلك من `ThemePalette.Definitions` وثوابت `ThemePalette.*` فقط؛ وممنوع كتابة قيمة لون جديدة خارج `ThemePalette` (`RULE-N112`). `ThemePalette.ApplyToOpenForms()` هي الطريقة **الوحيدة** لتطبيق تغيير الألوان على الشاشات المفتوحة (بلا إغلاق ولا إعادة إنشاء)، وتُستدعى بعد نجاح الحفظ/الاستعادة فقط. **وعند الإقلاع تُطبَّق اللوحة المحفوظة عبر `ThemePalette.TryApplyStored` لا عبر `TryApplyAll` الصارم**: `ValidateAll` يشترط **كل** مفتاح، فإضافة مفتاح جديد (مثل `rejectBackgroundColor` في 2026-11-16) كانت ستُسقط كل لوحة محفوظة سابقة وتُرجع ألوان المالك للافتراضيات صامتة — و`TryApplyStored` يبني الافتراضيات ثم يُركّب المحفوظ (المفاتيح المعروفة فقط، والقيم غير القابلة للقراءة تُتجاهل) ثم يستدعي `TryApplyAll` نفسه ذرّياً؛ وصرامة الحفظ تبقى على `ValidateAll` (`RULE-N167`). وتبقى `RULE-N51a`/`RULE-N139` ساريَين: لا تُلوَّن حاوية Ambient ولا حاوية بلون مخصّص — التلوين مقصور على ما يحمل لون ثيم حيّاً أو افتراضياً أو سبق أن طبّقته اللوحة |
| RULE-N54b | **التحديد والحقل النشط لون نظامي واحد لا لون محلي (قرار المالك 2026-11-15):** مفتاح واحد `ThemePalette.SelectionRowColor` (افتراضه الحالي `(255,255,180)` بيج فاتح — والحالات السابقة `#FFF3CD` و`#BAE6FD` متقاعدتان في `RetiredDefaults`) يخدم الاستخدامين معاً — `GreenThemeHelper.ApplyGrid` يبثّه على `DefaultCellStyle.SelectionBackColor` و`ColumnHeadersDefaultCellStyle.SelectionBackColor` لكل شبكة، و`KeyboardHelper.WireFocusHighlight` يقرأه **حيّاً** عند كل دخول حقل ويعيد تلوين الحقل المركَّز الحالي عبر `RefreshFocusHighlight` من `ThemePalette.ApplyToOpenForms` بلا إغلاق الشاشة. **`ActiveFieldColor` مُلغى نهائياً** — لا ثابت مرادف ولا مفتاح ثانٍ ولا صف ثانٍ في شاشة الألوان. **ممنوع:** كتابة `Color.FromArgb(0xD6,0xE4,0xF0)` أو `(255,243,205)` داخل أي شاشة أو خدمة، وممنوع `BackColor`/`SelectionBackColor` محلي لأي شبكة أو حقل نشط |
| RULE-N54c | **الاقتراح الذكي لا يُكرَّر حكمه:** منطق اقتراح الألوان وقواعد التباين يعيش مرة واحدة في `ColorSuggestionHelper` (الاقتراح · السلم · الأفضل · القبول) فوق `ThemePalette.ContrastRatio`/`MinimumContrastFor`/`ContrastPartnerColor`. أي شاشة/خدمة تحتاج حكماً على لون تستهلك هذه الدوال — وممنوع نسخ معادلة WCAG أو خريطة الألوان الشريكة أو عتبات التباين في شاشة أو في تنفيذ Mock (`RULE-N169`…`RULE-N172`)، وممنوع أن تقترح الأداة لوناً يمكن أن يرفضه الحفظ (المقترَحات مُتحقَّق منها مسبقاً — `RULE-N167`) |
| RULE-N154 | **مظهر التعطيل موحّد كالأزرار المعطّلة (لكل الشاشات):** كل عنصر إدخال معطّل — `TextBox` · `MaskedTextBox` · `ComboBox` · `NumericUpDown` · `DateTimePicker` · `Button` — يأخذ خلفية `GreenThemeHelper.DisabledBack` = `Color.FromArgb(224, 224, 224)` ونصاً `DisabledFore` = `Color.FromArgb(150, 150, 150)` **تلقائياً** عبر `KeyboardHelper.WireDisabledVisuals` الذي يستدعيه `GreenThemeHelper.Apply` (آخر سطر ثيم في كل شاشة) — فلا يُكتب لون تعطيل داخل أي شاشة ولا يُكرَّر (`RULE-N112`)، ويُعاد لون المصمّم حرفياً فور التفعيل؛ و`CheckBox`/`RadioButton` يُباهت نصّهما فقط بلا مسحة رمادية خلف النص. لونا التعطيل **لونا حالة** لا لونا تصميم: لا يُعلنان في `*.Designer.cs` (الاستثناء الوحيد على `RULE-N134`) لأنهما يُطبَّقان فقط ما دام `Enabled == false` |

**قيم لوحة ألوان النظام الافتراضية — الجيل الرابع: العودة إلى الأخضر الأصلي (قرار المالك 2026-11-16: «return to green color the color and remove grident of blue color»، وبعد سؤاله اختار «الأخضر الأصلي الكامل»؛ 24 لوناً في ست مجموعات · `ThemePalette.RetiredDefaults` = 53 زوجاً يحفظ الجيلين المحايد والأزرق + التدرّج الملغى):**

> **تاريخ الألواح (لا يُنسى — `RULE-N189`):** الجيل الأول أخضر (هو المُعاد الآن) → الجيل الثاني محايد مهني → الجيل الثالث أزرق «المحاسب سوفت» + تدرّج شريط العنوان → **الجيل الرابع: عودة كاملة للأخضر الأصلي وإزالة التدرّج (2026-11-16)**. كل قيم الأجيال الملغاة في `RetiredDefaults`، فأي مصمّم يحمل قيمة قديمة يُعاد تلوينه وقت التشغيل بلا مسّ ملفه. **القيم أدناه مستخرجة حرفياً من `git show 3da957c:…/ThemePalette.cs` لا من الذاكرة (`RULE-N195`)** — وفي `3da957c` بقيت مصمّمات الـ95 على نفس القيم الحرفية، فـ**المصمّم = التشغيل الآن في كل الشاشات بلا استثناء** (`RULE-N134`).

| العنصر | القيمة |
|---|---|
| خلفية النموذج | `Color.FromArgb(170, 220, 170)` — أخضر فاتح |
| شريط العنوان | `Color.FromArgb(14, 165, 103)` — أخضر زمردي **مسطّح** (لا تدرّج) + نص أبيض — تباين **3.18** (≥ 3.0 للنص الكبير) |
| صناديق المجموعات | `Color.FromArgb(235, 245, 235)` |
| أشرطة الأدوات/الإجراءات | `Color.FromArgb(235, 240, 235)` |
| أزرار الإجراءات (7) | جديد وتوسيع `(13,110,253)` · حفظ `(25,135,84)` · حذف `(220,53,69)` · إلغاء/إغلاق `(108,117,125)` · معلومات/تصدير `(23,162,184)` · تحذير/تعديل `(255,193,7)` **بنص داكن `(30,41,59)`** لأن الأبيض عليه **1.9** غير مقروء · ثانوي `(248,249,250)` بنص داكن |
| خلفية الشبكة | `Color.FromArgb(220, 240, 220)` · خطوط `(205, 225, 205)` · أسطر متبادلة `(245, 252, 245)` · خلفية الخلية `Color.White` |
| رؤوس الأعمدة | `(14, 165, 103)` أخضر + نص أبيض، Tahoma 10 Bold — تباين **3.18** |
| التحديد والحقل النشط (سطر الشبكة + تظليل التركيز) | `Color.FromArgb(255, 255, 180)` بيج فاتح — مفتاح واحد `ThemePalette.SelectionRowColor` عبر `GreenThemeHelper.ApplyGrid` و`KeyboardHelper.WireFocusHighlight` حيّاً (`RULE-N54b` / `RULE-N46`) — تباين مع نص الخلية **14.85** |
| نص مميّز | `Color.FromArgb(14, 82, 52)` أخضر داكن — تباين مع خلفية النموذج **5.95** |
| نص خلايا الشبكة | `Color.FromArgb(33, 37, 41)` — تباين مع الأبيض **15.43** |
| عنصر معطّل (حقل أو زر) | خلفية `Color.FromArgb(224, 224, 224)` + نص `Color.FromArgb(150, 150, 150)` — من `DisabledBack`/`DisabledFore` عبر `KeyboardHelper.WireDisabledVisuals` (`RULE-N154`) — تباين **2.24** |
| سطر سجل غير نشط (شبكات الدليل) | خلفية `Color.FromArgb(238, 238, 238)` + نص `Color.FromArgb(110, 112, 116)` — من `InactiveRowBack`/`InactiveRowFore` عبر `GridRowHelper.ApplyInactiveRowStyle` (`RULE-N169`/`RULE-N179`) |
| حقل مطلوب **ناقص** (حالة خطأ) | **ومضة رفض** — خلفية `Color.FromArgb(255, 220, 220)` لمدة **200 مللي ثانية** ثم تعود **لون المصمّم تلقائياً**، مع أيقونة ✗ وتلميح منبثق بالرسالة وصوت تنبيه. اللون من `ThemePalette.RejectBackgroundColor` عبر `GreenThemeHelper.RejectBackground` ويُستهلك حصراً في `clsInputFeedback.ShowRejectTooltip` — **لا يُصبغ أي حقل بلون ثابت**. **لون حالة لا لون تصميم: لا يُعلَن في `*.Designer.cs`** (استثناء `RULE-N154`) — الطريقة هي طريقة **كلمة المرور في `frmLogin`** حرفياً (قرار المالك 2026-11-16: «مثل كلمة المرور في شاشة الدخول — أيقونة ورسالة») (`RULE-N182` / `PILOT-8`/`PILOT-9`) |

**منشأ القيم (`RULE-N195`/`N196`) — لا من الذاكرة: القيم مستخرجة من تاريخ الملف نفسه، وعدّها في المصمّمات مقيس بالأمر:**

| القيمة | منشأها | عدّها في `*.Designer.cs` (95 ملفاً) |
|---|---|---|
| الجدول كله (24 قيمة) | `git show 3da957c:SalesSystem/SalesSystem.Desktop/Helpers/ThemePalette.cs` — حالة الملف قبل كل موجات الألوان | — |
| `14,165,103` (شريط + رؤوس) | نفس المصدر | **426** موضعاً في **90** ملفاً |
| `14,82,52` (نص مميّز) | نفس المصدر | **776** في **89** ملفاً |
| `235,240,235` (أشرطة) | نفس المصدر | **571** |
| `220,240,220` (خلفية الشبكة) | نفس المصدر | **91** |
| `255,255,180` (التحديد) | نفس المصدر | **83** |
| الجيلان الملغيان + التدرّج | `ThemePalette.RetiredDefaults` — **53** زوجاً (حُذفت منه ثلاثة أزواج بيضاء لأنها تلوّن مساحات بيضاء مقصودة) | صفر مرجع لـ«تدرّج الشريط» في الحل كله |

> **الأثر المقيس:** بعد العودة، **المصمّم = التشغيل في 95/95 مصمّماً بلا مسّ أي ملف** — لأن المصمّمات بقيت على القيم الخضراء الأصلية طوال موجات الأزرق (الاستثناء الوحيد `frmCRUDCProductMaster` أُعيدت مزامنته). لا استثناء على `RULE-N134` بعد اليوم.

**انحرافات مقصودة ومقيسة (كل واحدة بسبها — لا انحراف صامت):**

| # | انحراف | السبب المقيس |
|---|---|---|
| 1 | **التدرّج أُزيل بقرار المالك (2026-11-16):** الشريط لون واحد مسطّح `(14,165,103)`، ومفاتيح `headerBarGradient*` الثلاثة و`ApplyHeaderGradient` **حُذفت من الكود نهائياً** (لا مفتاح ميت ولا قاعدة ميتة) | «return to green color … and remove grident of blue color» — والاستثناء السابق على `RULE-N134` (المصمّم = محطة البداية) **سقط معه**، فعاد المصمّم = التشغيل |
| 2 | نص الشريط الأبيض على `(14,165,103)` يقيس **3.18** — فوق حد 3.0 للنص الكبير وتحت 4.5 لنص عادي | الشريط `Tahoma 14 Bold` في الماسترات ⇒ 3.0 هو الحدّ الصحيح؛ وشاشتان بـ`12 Bold` (`frmPOS` · `frmFormatingSetting`) تبقى عند 3.18 — ملاحظة قديمة في اللوحة الخضراء الأصلية لا عيب جديد، تُذكر للمالك عند أول مساس بهما |
| 3 | زر التحذير `(255,193,7)` بنص **داكن** `(30,41,59)` لا أبيض | الأبيض عليه يقيس **1.9** (غير مقروء) والداكن **8.31** — عيب مقروئية لا اختيار ذوق (`PAL-6b`) |
| 4 | خلفية الشاشة والصناديق والشبكة كلها درجات أخضر متقاربة | **قرار المالك الصريح** «الأخضر الأصلي الكامل» بعد تجربة المحايد والأزرق — يُسجَّل كخيار مالك لا كعيب، وأي شكوى ازدحام لاحقة تُحال إلى هذا القرار وتُعالج بتعديل قيمة واحدة من شاشة الألوان بلا كود |

---

### 2.20 مصفوفة تعميم الميزات (Feature Rollout Matrix)

الميزات التالية إلزامية في كل شاشة، وتُعمَّم على المراحل التالية. أي شاشة تُنشأ أو تُعدَّل يجب أن تخرج وقد التزمت بكل الميزات المعلّمة «إلزامي».

| # | الميزة | المرجع | الحالة | ملاحظات |
|---|---|---|---|---|
| 1 | تنقل لوحة المفاتيح (Enter/Tab + أسهم RTL + تحديد القيمة + تظليل الحقل) | `RULE-N40`…`RULE-N47` + `KeyboardHelper` | 🔄 تعميم جارٍ | ✅ **2026-11-13 (عدّ فعلي): 55 من 93 نموذجاً `frm*` تستدعي الستة كاملة** (`WireEnterAsTab` + `WireSelectAllOnFocus` + `WireFocusHighlight` + `WireArrowNavigation` + `WireButtonDisabledVisual` + `WireGlobalShortcuts`) — والعدّ لكل دالة على حدة: `WireArrowNavigation` في **55** · `WireButtonDisabledVisual` في **56** · `WireSelectAllOnFocus` و`WireFocusHighlight` في **56** · `WireEnterAsTab` في **57** · `WireGlobalShortcuts` في **61**. المتبقي من الشاشات الملزمة (62 نموذجاً غير تقريري): `frmLogin` (5 من 6 — بلا `WireArrowNavigation`) · `frmMain` (شاشة هيكلية) · 5 نوافذ طباعة (`frmStocktakingPrint` · `frmStocktakingPrintCard` · `frmStocktakingPrintAdjustment` · `frmWarehouseTransferPrint` · `frmPurchaseInvoicePrint`) تستدعي `WireGlobalShortcuts` فقط. و**31 تقريراً** بلا استدعاء لأنها معفاة (`RULE-N121`) · 🔄 **2026-11-16 (عدّ فعلي بعد دمج موجة اللوحة): 59 موضع استدعاء `WireEnterAsTab` في `Screens/**` = 58 أحادي الوسيط + 1 ثنائي** (`frmCRUDCProductMaster.cs:85` وحده — `RULE-N191`، بانتظار شهادة المالك `RULE-N184`). و**40 شاشة تضبط `AcceptButton`** (59 موضع إسناد) ⇒ `Enter` فيها كان ينقر زر الوضع ولا يصل إلى `KeyDown` (`RULE-N193`) — الإصلاح في البيت الواحد والتعميم مؤجل للشهادة |
| 2 | لوحة ألوان النظام في وقت التشغيل (الجيل الرابع — العودة إلى الأخضر الأصلي — §2.19) | `RULE-N50`…`RULE-N54` + `GreenThemeHelper` | 🔄 تعميم جارٍ | `frmAddUpdateSalesInvoice` هي الشاشة المرجعية — ومنها **مطابقة المصمّم**: كل شاشة تُظهر نفس الألوان في المصمّم ووقت التشغيل (`RULE-N134`). ✅ **2026-11-13 (عدّ فعلي): `GreenThemeHelper.Apply(this)` في 62 من 62 نموذجاً غير تقريري** (93 نموذجاً − 31 تقريراً) بما فيها نوافذ الطباعة، وفي `ctrlDashboard` كذلك · `ApplyGrid` في **53** موضعاً · و**31 تقريراً** تُوحَّد بـ`ReportUiStandardizer.ApplyForm` (31/31) لا بالثيم المباشر (`RULE-N121`) · `SystemColors.Control` غائب عن كل المصمّمات إلا موضعاً واحداً في `frmMain.Designer`. ✅ **2026-11-14: مظهر التعطيل موحّد كالأزرار المعطّلة في الشاشات كلها تلقائياً** — `GreenThemeHelper.DisabledBack/DisabledFore` + `KeyboardHelper.WireDisabledVisuals` المستدعى من `GreenThemeHelper.Apply` (RULE-N154) · ✅ **2026-11-16 (الجيل الرابع — قرار المالك «return to green … and remove grident of blue color»):** عادت **24** قيمة افتراضية إلى الأخضر الأصلي (مستخرجة من `git show 3da957c`)، وحُذف التدرّج الأزرق بمفاتيحه ورسمه، و`RetiredDefaults` = **53** زوجاً يحفظ الجيلين المحايد والأزرق · **المصمّم = التشغيل الآن في 95/95 مصمّماً بلا مسّ أي ملف** (الاستثناء الوحيد `frmCRUDCProductMaster` أُعيدت مزامنته) · **وأُغلقت ثغرة ملكية الأزرار:** `ThemePalette.ButtonKeyFor` + استدعاء من `GreenThemeHelper.Apply(Form)` ⇒ الأزرار تتبع اللوحة عند **كل فتح شاشة** |
| 3 | التفقيط الحيّ كتلميح (ToolTip) على الحقول الرقمية | `LiveTafqeetHelper` | 🔄 تعميم جارٍ | ✅ **2026-11-13 (عدّ فعلي): 22 نموذجاً تستدعي `LiveTafqeetHelper.Attach`** (كانت 6 قبل الموجة) — `frmAddUpdateSalesInvoice` · `frmPOS` · `frmListExpenses` · `frmAddUpdateExpense` · `frmEmployeeMaster` · `frmCustomerMaster` · `frmSupplierMaster` · `frmSupplierStatement` · `frmAddUpdateCustomerReceipt` · `frmSupplierPaymentDialog` · `frmAddUpdateInventoryAdjustment` · `frmOpeningStock` · `frmPurchaseInvoice` · `frmPurchaseItem` · `frmPurchaseCurrency` · `frmPurchaseDiscount` · `frmPurchaseOtherDetails` · `frmWarehouseTransferNew` · `frmStocktakingNew` · `frmCashBoxTransactions`. **العدد الحالي يُعاد قياسه عند أول مساس بالبند** (`RULE-N120`) |
| 4 | شبكة الدليل: بحث فوري + نقر مزدوج + ContextMenu | `RULE-N23` + `RULE-N24` | 🔄 تعميم جارٍ | النمط المرجعي `frmCRUDCProductMaster` — ✅ **2026-11-13 (عدّ فعلي): 83 شبكة `DataGridView` في 76 مصمّماً** (52 شبكة في 45 مصمّماً غير تقريري + 31 شبكة تقريرية)، و`ContextMenuStrip` معلن ومُسنَد في **33 مصمّماً غير تقريري** (33 من 45). المتبقي **12 شاشة شبكة بلا `ContextMenuStrip`**: `frmCRUDCProductMaster` · `frmProductUnitMaster` · `frmPOS` · `frmPurchaseInvoice` · `frmPurchaseReturn` · `frmSalesReturn` · `frmImportProductsExcel` · `frmInventoryAddProduct` · `frmStocktakingPrintCard` · والمنتقيات الثلاث `frmCustomerSelection` · `frmProductSelection` · `frmSupplierSelection` — والتقارير لا تحتاجه (شاشات عرض `RULE-N121`) |
| 5 | مؤشر الوضع + آلة حالة الأزرار | `RULE-N43`/`RULE-N44` | 🔄 تعميم جارٍ | ✅ **2026-11-13 (عدّ فعلي): `WireButtonDisabledVisual` في 56 نموذجاً** (كانت 23) — أي كل الشاشات ذات الستة كاملة (55) + `frmLogin` · و`lblMode` معلن في **47 من 63 مصمّماً غير تقريري** (المتبقي: النوافذ المساعدة والمنتقيات وشاشات الطباعة) |
| 6 | صندوق التصفية الموحّد `gbFilter` + تصفية فورية + مربعات اختيار + شريط ملخص | `RULE-N56`…`N63` | 🔄 تعميم جارٍ | ✅ **2026-11-13 (عدّ فعلي): 26 شاشة غير تقريرية فيها `gbFilter` + `pnlSummary` + `btnToggleFilters` معاً — تعادل تام 26/26: كل شاشة تُعلن `gbFilter` تُعلن `btnToggleFilters` في المصمّم (`RULE-N145`)، وصفر شاشة ناقصة** · `gbFilter` معلن في **54 مصمّماً** (26 غير تقريري + 28 تقريراً) · `pnlSummary` في **59** (28 غير تقريري + 31 تقريراً) · `chkShowInactive` في **12 مصمّماً**. النمطان المرجعيان: `frmListSales` و`frmCRUDCProductMaster`. المتبقي **19 شاشة شبكة بلا `gbFilter`**: منها مستندات/محررات (`frmAddUpdateSalesInvoice` · `frmPurchaseInvoice` · `frmPurchaseReturn` · `frmSalesReturn` · `frmPOS` · `frmOpeningStock` · `frmStocktakingNew` · `frmWarehouseTransferNew` · `frmAddUpdateInventoryAdjustment` · `frmImportProductsExcel` · `frmInventoryAddProduct`) ومنتقيات ونوافذ مساعدة (`frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection` · `frmCustomerStatement` · `frmPurchaseItemInfo` · `frmInventoryFifo` · `frmStocktakingPrintCard` · `frmBackup`) — ✅ **2026-11-14: 26/26 شاشة تصفية تُعلن `btnClearFilters` في المصمّم** ويُفصل «مسح التصفية» عن «تحديث» (RULE-N148) |
| 7 | لوحة التحكم كمكوّن `ctrlDashboard` قابل للتضمين | `RULE-N64`…`N69` | ✅ منفّذ | `Screens/Dashboard/Controls/ctrlDashboard` + غلاف `frmDashboard` + `DirectDashboardService`/`MockDashboardDesktopService` + `IEventBus` |
| 8 | تقرير واحد لكل شاشة + تصنيفات قائمة التقارير | `RULE-N70`…`N76` | ✅ منفّذ | **31 تقريراً** في `Screens/Reports/Forms/**` موزّعة على ستة مجلدات تصنيفية (المبيعات · المشتريات · المخزون · المالية · العملاء والموردون · الصندوق)، نموذج واحد لكل تقرير + تنقل داخلي بـ `ReportNavigationHelper` + خمسة `Mock*ReportDesktopService` |
| 9 | نقطة بيع متجر تجزئة بنمط `frmAddUpdateSalesInvoice` | `RULE-N80`…`N85` | ✅ منفّذ | `frmPOS` (1371 سطراً) + شبكة `dgvCart` + خمس خدمات Desktop (منتج · فاتورة بيع · عميل · مستودع · صندوق) |
| 10 | دورة «تعطيل → إظهار غير النشط → إعادة تنشيط» | `RULE-N90`…`N94` | 🔄 بدأ | ✅ **2026-11-13 (عدّ فعلي): ثلاثة كيانات مكتملة الخدمة والزر — العميل (`frmCustomerMaster`) والصنف (`frmCRUDCProductMaster`) والمورد (`frmSupplierMaster`)**: `ReactivateAsync` معرَّضة في `ICustomerDesktopService` و`IProductDesktopService` و`ISupplierDesktopService` فقط، وزر `btnReactivate` معلن في المصمّمات الثلاثة · `chkShowInactive` معلن في **12 مصمّماً**. المتبقي: الفئات · الوحدات · المستودعات · الصناديق · المصروفات · المستخدمون — ✅ **2026-11-14: اكتمل التعميم 9/9** — أُضيف `ReactivateAsync` إلى `IUnitService`/`IWarehouseService`/`IUserService` في BLL (وإلى `I*DesktopService` + `Direct*Service` + `Mock*DesktopService` للفئة/الوحدة/المخزن/الصندوق/المستخدم/الموظف) وزر «↺ إعادة تنشيط» في `frmCategoryMaster` · `frmUnitMaster` · `frmWarehouseMaster` · `frmCashBoxMaster` · `frmUserMaster` · `frmEmployeeMaster` · وأُصلح `DirectUserService.GetAllAsync` (كان يعيد النشطين فقط في الوضع الحقيقي فتُقطع الدورة) |
| 11 | ترتيب وتجميع أجزاء الشاشة (عنوان · أوامر · تصفية · محتوى · إجماليات · أسفل) | `RULE-N135`…`N138` | 🔄 بدأ | الشاشة النموذج المنفَّذة: `frmAccountStatementReport` — وبقية الشاشات عند أول مساس بها · ✅ **التقارير الـ31 كلها محقَّقة (2026-11-13، عدّ فعلي): `pnlReportRoot` معلن في 31/31 و`pnlReportNav` في 31/31، بستة صفوف + كتل معنونة («أوامر التقرير» · «بحث وتصفية» · «بيانات التقرير» · «الإجماليات» · الأسفل) — 28 تقريراً بـ`gbFilter` و3 بلا كتلة تصفية (`frmExpiredProductsReport` · `frmLowStockReport` · `frmStockBalanceReport`)، وصفر صندوق داخل صندوق وصفر صندوق فارغ** · الشاشات غير التقريرية: **128 صندوق مجموعة في 63 مصمّماً**، منها **25** مصمّماً فيه كتلة «بحث وتصفية» معنونة و**21** فيه كتلة «أوامر» — والباقي يُطبَّق عند أول مساس بالشاشة |
| 12 | تطابق ألوان التشغيل مع المصمّم (بلا رمادي · حقول بيضاء · الشاشة المرجعية `frmCRUDCProductMaster`) | `RULE-N140`…`N144` | 🔄 بدأ | ✅ **التقارير (2026-11-13، عدّ فعلي): 47/47 حقل إدخال في مصمّمات التقارير الـ31 بخلفية `Color.White` وخط `Tahoma` — صفر استثناء، و`SystemColors.Control` = 0** · الشاشات غير التقريرية: **62/62 تستدعي `GreenThemeHelper.Apply(this)`** و`SystemColors.Control` غائب عنها كلها (موضع واحد فقط في `frmMain.Designer`)، لكن **193 من 280 حقل إدخال (69%) فقط تُعلن `Color.White` صريحاً في المصمّم** — أي **87 حقلاً** تتلوّن وقت التشغيل فقط (معظمها `TextBox` في الماسترات: `frmCRUDCProductMaster` 12 حقلاً · `frmListSales` · `frmListReturns` · `frmListPurchases` · `frmPurchaseItem` · `frmEmployeeMaster` …). **البند مفتوح** ويُغلق شاشة بشاشة (`RULE-N143`) |
| 13 | وضع الإدخال: الحقول معطّلة افتراضياً + آلة حالة `Browsing/Adding/Editing` + تحديث تلقائي بعد الحفظ/الحذف | `RULE-N149`…`N152` | ✅ **2026-11-14: مكتملة 10/10** — `frmCRUDCProductMaster` (المرجع) + `frmCategoryMaster` · `frmUnitMaster` · `frmWarehouseMaster` · `frmCashBoxMaster` · `frmUserMaster` · `frmEmployeeMaster` · `frmSupplierMaster` · `frmCustomerMaster` · `frmProductUnitMaster` — كلها بـ`EntryMode` + `_ApplyModeState` + تحديث تلقائي + `btnClearFilters` |
| 14 | ألوان النظام قابلة للتخصيص من مكان واحد (`frmChangeSystemColorsSettings` + `ThemePalette`) | `RULE-N54a` + `RULE-N54b` + `RULE-N54c` + §2.19 | ✅ **المرحلة أ (Mock) 2026-11-14 + المرحلة ب (باك-إند حقيقي) 2026-11-15 بموافقة المالك المكتوبة**: **24 لوناً في ست مجموعات** («التحديد والحقل النشط» فيه لون واحد يخدم تحديد السطر وتظليل الحقل — 2026-11-15 · وعادت اللوحة أخضر أصلياً في الجيل الرابع 2026-11-16 بعد تجربة المحايد والأزرق، والتدرّج الأزرق حُذف) · `ThemePalette.Definitions` مصدر وحيد · `GreenThemeHelper`/`ThemeHelper` خصائص تمرير · `ApplyToOpenForms` تُعيد تلوين المفتوح فوراً (بما فيه الحقل المركَّز عبر `KeyboardHelper.RefreshFocusHighlight`) · `ApplyGrid` يبثّ لون السطر المحدد على كل شبكة · `ColorSuggestionHelper` (اقتراح/سلم/أفضل/قبول فوق `ThemePalette.ContrastRatio`) · `IThemeColorDesktopService` + `MockThemeColorDesktopService` (رفض عربي + تحقق تباين WCAG بلا نسخة ثانية من القواعد) · **المرحلة ب محقَّقة (`RULE-N166` موافقة 2026-11-15):** `DirectThemeColorService` يحفظ المجموعة في جدول `SystemSettings` القائم عبر `IStoreSettingsService` — بلا كيان جديد ولا ترحيل · `ThemePalette.ValidateAll`/`TryApplyAll` هما بيت التحقق والتطبيق الذرّي (نُقلا من الـMock — `RULE-N172`) · المحفوظ يُطبَّق عند الإقلاع قبل شاشة الدخول (`Program.cs`) · كلا الفرعين مسجَّلان في DI (`RULE-N168`) |
| 15 | **طبقة الكود المشترك `Global Classes/`** (بيت واحد يُستهلك من كل الشاشات — `RULE-N169`…`N172`) | `RULE-N169`…`N172` + §2.30 | 🔄 **2026-11-14**: الخمسة مكتوبة/مُعاد بناؤها في بيتها الواحد — `clsGlobal` (فتح نماذج آمن) · `clsFormat` (`Money`/`Quantity`/`Number`/`Percent`/`DateToShort`/`DateToLong`/`TryParse*`) · `clsDialogs` (Info/Success/Warning/Error/Error(ex,msg)/Confirm/ConfirmEdit بعناوين عربية ثابتة + حمولات `(message, title)` بعنوان مخصص + Serilog) · `clsValidation` (تحقق) · `clsInputFeedback` (تلميح رفض/معلومة/نجاح بلا تسريب مؤقّتات) — و`clsValidatoin` القديم حُذف (صفر مستهلكين). **اكتمل الاستهلاك (2026-11-14، الجولة الثالثة): 732 موضعاً حُوِّل في الجولة الثانية + 51 موضعاً متبقياً حُوِّل الآن** (24 في `frmChangeSystemColorsSettings` · 10 في `frmFormatingSetting` · 5 في `Program.cs` · 2 في `frmMain` · **9 تأكيدات «تعديل» افتراضها «نعم» عبر `clsDialogs.ConfirmEdit` الجديد** الذي حقن الافتراض «نعم» بدل `MessageBoxDefaultButton.Button1` المتناثر · 1 في `frmImportProductsExcel` بعنوانه الشرطي) — **فلم يبقَ في الحل كله أي `MessageBox.Show` خارج البيت الواحد**؛ الاستدعاءان الوحيدان هما بدالتا `Show`/`Ask` الخاصتان داخل `clsDialogs.cs` نفسه، وهذا مقصود بقرار المالك (`RULE-N169`). وحُذف `IDialogService`/`DialogService` (واجهة بلا مستهلكين كانت تكرّر عنوان «تأكيد» وتتجاهل `title`). **صفر شاشة تستدعي `MessageBox` مباشرة**، و`MessageBoxButtons`/`MessageBoxIcon`/`MessageBoxDefaultButton`/`MessageBoxOptions` لا تُذكر إلا في البيت الواحد |
| 16 | إعدادات التنسيق من مكان واحد (`frmFormatingSetting` + `clsFormat`) | `RULE-N169`…`N172` + §2.30 | ✅ **المرحلة أ (Mock) 2026-11-14 + المرحلة ب (باك-إند حقيقي) 2026-11-15 بموافقة المالك المكتوبة**: **10 إعدادات في مجموعتين** («المبالغ والأرقام»: منازل المبالغ 0 · الكميات 1 · الأعداد 0 · النسب 0 — **قرار المالك 2026-12-28 (دورة التحقق الحقيقية `TASK-093`): افتراضيات منازل التنسيق في `clsFormat` تبقى كما في الكود 0/1/0/0** · فاصل الآلاف · فاصل الكسر · أرقام عربية ٠-٩ — و«التواريخ»: صيغتا `dd/MMM/yyyy` و`dd/MM/yyyy` و`dd/MM/yyyy HH:mm`) · **`clsFormat` هو البيت الواحد**: `Definitions` + القيم الحيّة + `Validate`/`ValidateAll` + `TryApplyAll` (ذرّي: الدفعة كاملة أو لا شيء) + المنسّقات · **معاينة فورية بالمسودة** عبر نفس المنسّقات (لا صيغة مكرّرة في الشاشة) · `IFormatSettingsDesktopService` + `MockFormatSettingsDesktopService` (رفض عربي: مفتاح مفقود/غير معروف · منازل خارج 0–4 · «,» مع فاصل الآلاف · صيغة تاريخ غير صالحة) — **المرحلة ب محقَّقة (`RULE-N166` موافقة 2026-11-15):** `DirectFormatSettingsService` يحفظ المفاتيح العشرة في `SystemSettings` عبر `IStoreSettingsService` (بلا كيان ولا ترحيل) · التحقق من `clsFormat.ValidateAll` والتطبيق الذرّي من `clsFormat.TryApplyAll` بعد نجاح الحفظ فقط · التفضيلات تُطبَّق عند الإقلاع قبل شاشة الدخول · كلا الفرعين مسجَّلان في DI (`RULE-N168`) · **تحسين تجربة الإدخال (2026-11-14، بقرار المالك):** حُوِّلت كل عناصر الإدخال إلى **قوائم اختيار وأزرار اختيار** — أربعة `ComboBox` للمنازل («0 — بلا كسور» … «4 — أربع منازل») · زوجا `RadioButton` («نعم»/«لا») لفاصل الآلاف والأرقام العربية، **كل زوج داخل `Panel` مستقل** حتى لا يندمج الزوجان في مجموعة راديو واحدة · قائمة فاصل الكسر بتسمية ودّية («نقطة (.) — مثال: 1,234.56») · ثلاثة `ComboBox` قابلة للكتابة لصيغ التواريخ من `AllowedValues` المُختارة (الافتراضي أولاً) مع بقاء `_IsValidPattern` للصيغة المكتوبة · **مفردات الخيارات في البيت الواحد `clsFormat.Options` + `FormatOption`** (لا نص خيار ولا مدى `0..4` ولا صيغة تاريخ داخل الشاشة) — صفر منطق تحقق في الشاشة، والرفض العربي يبقى من `ValidateAll` وحده؛ نتيجة المراجعة: 0 Blocker · 0 Major |
| 17 | **تغطية الوضع التجريبي لكل الوحدات** — كل عقد بيانات له `Mock*DesktopService` + بيانات أولية عربية + تسجيل في فرع Mock، فيُفتح كل module ويُحفظ بلا قاعدة بيانات لمراجعة UI & UX | `RULE-N173`…`N178` + `docs/MOCK-COVERAGE.md` | 🔄 **2026-11-14 (تدقيق `mock-qa` بعد موجة Auth/Backup):** المصفوفة الكاملة (33 عقداً · `Mock*` · seeds · التسجيل · تكافؤ الرفض · الحكم لكل وحدة) والفجوات ودليل المراجعة في **`docs/MOCK-COVERAGE.md` وحده — لا تُنسخ أرقامه هنا** (`RULE-N169`/`RULE-N174`). **لا عقد `غير مؤهل` بعد اليوم** — `IAuthDesktopService` و`IBackupDesktopService` صارا `مؤهل للمراجعة` بدخول `MockAuthDesktopService` و`MockBackupDesktopService`، فـ**كل شاشة قابلة لمراجعة المالك** (بوابة 0c)؛ وبقيت فجوة تكافؤ واحدة مجمِّدة لحكم Users الكامل (`IUserDesktopService` — ف-6) و**الباك-إند مقفل لكل الوحدات** لغياب الموافقة المكتوبة (`RULE-N177`/`RULE-N178`). ويشهد بالحكم وكيل `mock-qa` (قراءة فقط) وحكمه **بوابة 0c** قبل تسليم أي شاشة للمالك |
| 18 | **تغذية الحقل المطلوب حيّاً** — أيقونة ✗ + **رسالة** + **ومضة رفض** تعود إلى لون المصمّم (طريقة كلمة المرور في `frmLogin`) عند مغادرة حقل مطلوب فارغ، وتزول فور صحّة القيمة | `RULE-N180`…`N183` + `RULE-N194` + `RULE-N184`…`N187` + `RequiredFieldHelper` + `clsInputFeedback` | 🔄 **تجريبي — بانتظار شهادة المالك (§2.39)** | **2026-11-16:** الشاشة التجريبية `frmCRUDCProductMaster` وحدها. البيت الواحد `Helpers/RequiredFieldHelper.cs` (`Attach`/`Validate`/`FirstMissing`/`Clear` + `RequiredField`) — **صفر `BackColor` وصفر لون داخله**؛ ولون الرفض واحد في النظام كله من `ThemePalette.RejectBackgroundColor` عبر `clsInputFeedback`، و`errorProvider` مُتبنّى من المصمّم. **بوابة `RULE-N184`:** لا تعميم على **28 شاشة · 187 موضع `SetError`** قبل شهادة 100%. **عيوب `PILOT-1…9`** وُجدت وأُصلحت فيها (حكم «مطلوب» في 3 بيوت · `_ValidateForm` ميتة · علامة واحدة تنتقل مع Enter · التوافق الرجعي للوحة) · **`PILOT-14` (2026-11-16):** الحقل المطلوب الفارغ **يحجب `Enter`** فيبقى المؤشر عليه مع ✗ والرسالة والومضة (`RULE-N194`)

**مراحل التعميم:**

| المرحلة | الشاشات | معيار الإغلاق |
|---|---|---|
| P1 — الشاشات اليومية | `frmListSales`, `frmAddUpdateSalesInvoice`, `frmCRUDCProductMaster`, `frmProductUnitMaster`, `frmProductSelection`, `frmListPurchases`, `frmPurchaseInvoice`, `frmListReturns`, `frmSalesReturn`, `frmPurchaseReturn` | كل شاشة: ثيم أخضر + تنقل كامل + شبكة خضراء + تجربة يدوية |
| P2 — البيانات الأساسية | Categories, Units, Customers, Suppliers, Warehouses, CashBoxes, Employees, Users, Expenses, Payments, CustomerReceipts | كما أعلاه |
| P3 — التقارير والمخزون والباقي | `Screens/Reports/Forms/**` (31 تقريراً في ستة مجلدات تصنيفية), `Screens/Inventory/**` (16), Dashboard, POS, Tools, Login | كما أعلاه، مع مراعاة أن شاشات التقارير تُعفى من بنود لوحة المفاتيح و`gbFilter` (`RULE-N121`) وشاشات الطباعة/المعاينة تُعفى من تعبئة النماذج |

> **قاعدة:** تُنفَّذ المراحل بالترتيب P1 → P2 → P3، ولا تُعتبر الشاشة «مكتملة» حتى تلتزم بالميزات 1 و2 أعلاه.

> **موجة تعميم 2026-11-13:** رُحِّلت **62 شاشة** (كل النماذج غير التقريرية من أصل 93 نموذجاً `frm*` في `Screens/**`) إلى معيار §2.21/§2.27 مع الالتزام بـ§2.34 (الترتيب والتجميع) و§2.35 (التشغيل = المصمّم): **62/62** تستدعي `GreenThemeHelper.Apply(this)` · **55** تستدعي الستة كاملة من `KeyboardHelper` و**56** تستدعي `WireButtonDisabledVisual` · **22** تستدعي `LiveTafqeetHelper.Attach` · **26/26** شاشة تصفية تُعلن `gbFilter` + `pnlSummary` + `btnToggleFilters` في المصمّم (تعادل تام · `RULE-N145`) · **33 من 45** شاشة شبكة تُعلن `ContextMenuStrip` (`RULE-N23`) · **3** ماسترات أتمّت دورة إعادة التنشيط (عميل · صنف · مورد) · و**31/31** تقريراً موحَّدة بـ`ReportUiStandardizer` + `ReportNavigationHelper` + `pnlReportNav` معلن في المصمّم.
>
> **البنود المفتوحة (لم تُنفَّذ فعلاً):** دورة إعادة التنشيط في الماسترات التي لا تعرّض `ReactivateAsync` (الفئات · الوحدات · المستودعات · الصناديق · المصروفات · المستخدمون) · **87 حقلاً من 280** لا يُعلن لوناً أبيض في المصمّم (`RULE-N143`) · **12 شاشة شبكة** بلا `ContextMenuStrip` · **19 شاشة شبكة** بلا `gbFilter` · **7 نماذج** لا تستدعي الستة كاملة (`frmLogin` · `frmMain` · 5 نوافذ طباعة) · توحيد ألوان الحالة الدلالية كثوابت في `GreenThemeHelper`.
>
> **✅ مغلق (2026-11-13):** المجلد `Screens/Dashboard/Froms` أُعيدت تسميته إلى `Forms` (نقل خالص بلا تغيير محتوى ولا `namespace` — الـ`namespace` كان أصلاً `SalesSystem.Desktop.Screens.Dashboard.Forms`) — `RULE-N124` **مُغلَق**، ولم يبقَ منه بند مفتوح.

---

### 2.21 قائمة الإلزام لكل نموذج جديد (New Form Definition of Done)

أي نموذج جديد `frm*` — أو نموذج يُعاد بناؤه بالكامل — **لا يُعتبر مكتملاً** حتى يجتاز هذه القائمة بالكامل. تُراجَع قبل تسليم أي مهمة تُنشئ أو تعيد بناء شاشة، وتُذكر نتائجها في تقرير التسليم.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N55 | إنشاء نموذج بدون استيفاء بنود §2.21 يُعدّ عملاً غير مكتمل ويُرفض في المراجعة — بلا استثناء إلا شاشات المعاينة/الطباعة للقراءة فقط |
| RULE-N79 | هيكلان مرجعيان فقط للشاشات: (أ) مستند/قائمة = `pnlHeader`+`pnlToolbar`+`pnlFilters`+`pnlSummary`+`pnlGrid`+`pnlFooter` (ب) `frm*Master` مدمجة = محرر + `gbFilter` + `pnlSummary` + `pnlGrid` — و`lblMode` إلزامي في الحالتين — والترتيب والتجميع داخل هذه الهياكل كما في §2.34 (`RULE-N135`…`N138`) |

| # | البند | المرجع | كيف يُتحقق |
|---|------|--------|-------------|
| 1 | الاسم `frm*` والوراثة من `Form` | RULE-N01 | اسم الملف والصنف |
| 2 | حقن `IServiceProvider` في المُنشئ وعدم استخدام `new frmXxx()` | RULE-N02/N03 | المُنشئ + `Program.cs` |
| 3 | تسجيل النموذج في حاوية DI داخل `Program.cs` | RULE-N10 | `services.AddTransient<frmXxx>();` |
| 4 | كل الخدمات عبر `I*DesktopService` فقط — لا `DbContext` ولا `SalesSystem.Business` ولا `HttpClient` | RULE-N05/N06 | `grep "SalesSystem.Business\|HttpClient"` = 0 |
| 5 | `RightToLeft = Yes` + `RightToLeftLayout = true` + خط `Tahoma` | RULE-N20/N21 | المصمّم + `ApplyUiTheme` |
| 6 | الهيكل المرجعي (RULE-N79): شاشة مستند/قائمة = `pnlHeader`(`lblMode`) + `pnlToolbar` + `pnlFilters`/`gbFilter` + `pnlSummary` + `pnlGrid` + `pnlFooter` · شاشة `frm*Master` مدمجة = لوحة المحرر + `gbFilter` + `pnlSummary` + `pnlGrid` (بلا شريط أدوات منفصل) — و`lblMode` إلزامي في الحالتين | RULE-N79 | جدول العناصر في تقرير التسليم |
| 7 | كل الستة من `KeyboardHelper` في المُنشئ (تنقل + تحديد + تظليل + أسهم + أزرار + اختصارات) | = البند 23 (RULE-N95) | نص الاستدعاء |
| 8 | تحديد القيمة الحالية يعمل بالفأرة وبلوحة المفاتيح | RULE-N41 | سلوك `KeyboardHelper` (تلقائي عند استدعاء البند 7) |
| 9 | أسهم RTL: يمين/أعلى = السابق، يسار/أسفل = التالي | RULE-N45 | سلوك `KeyboardHelper` |
| 10 | تظليل الحقل النشط = لون التحديد نفسه (`#FFF3CD` — مفتاح `ThemePalette.SelectionRowColor` حيّاً) | RULE-N46 + RULE-N54b | معامل `WireFocusHighlight` (يُمرَّر `ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)` لا مفتاحاً نصياً) |
| 11 | مؤشر الوضع `lblMode` يتحدث مع كل تغيير حالة (إضافة/تعديل) | RULE-N44 | `_UpdateModeHeader()` |
| 12 | آلة حالة الأزرار + `WireButtonDisabledVisual` | RULE-N43 | `_UpdateButtonsState()` |
| 13 | **لوحة الألوان**: `GreenThemeHelper.ApplyHeader(lblMode)` + `GreenThemeHelper.ApplyGrid(dgv)` لكل شبكة + `GreenThemeHelper.Apply(this)` **كآخر سطر** في `ApplyUiTheme()` | RULE-N50…N54 + §2.19 | نهاية `ApplyUiTheme` |
| 14 | الشبكة: `ReadOnly = true` + `AllowUserToAddRows = false` + `SelectionMode = FullRowSelect` + `ContextMenuStrip` + بحث فوري + نقر مزدوج + سطر «لا توجد بيانات» | RULE-N22/N23/N24 | خصائص الشبكة + الأحداث |
| 15 | التفقيط الحيّ إلزامي في شاشات إدخال المال (فواتير · POS · قيود · حسابات · مصروفات · سندات) عبر `LiveTafqeetHelper.Attach(liveTip, …)` — 6 شاشات منفّذة حتى الآن | §2.20 بند 3 + `RULE-N97` | نص `Attach` |
| 16 | `ToolTip` لكل زر يتضمن اختصاره، واختصارات `F2` جديد · `F3` عرض/تعديل · `F4` ترحيل · `F5` تحديث · `Delete` إلغاء · `Esc` خروج | RULE-N47 | `WireGlobalShortcuts` |
| 17 | تحقق بـ `errorProvider` + رسائل عربية + **لا** `ex.Message` للمستخدم (Serilog فقط) — وتغذية الحقل المطلوب عند مغادرته: أيقونة ✗ + خلفية `SelectionRowColor` معاً عبر `RequiredFieldHelper` (`RULE-N180`…`N183`) | RULE-N28/N29 + RULE-N180/N181 + FORBIDDEN | `grep "ex.Message"` = 0 · `grep "RequiredFieldHelper.Attach"` في الشاشة + صفر لون رفض محلي |
| 18 | `async void` مع `try/catch` + `Cursor.WaitCursor` واستعادته في `finally` + `CancellationToken` | RULE-N25/N26 | مراجعة المعالجات |
| 19 | المال `decimal` وعرضه `N2`، الكميات `decimal(18,3)` | RULE-001/RULE-002 | أنواع الخصائص |
| 20 | عدم كسر أي سلوك قائم: تُحفظ أسماء العناصر والأحداث المُستدعاة من خارج الشاشة | — | `git diff` محدود |
| 21 | صندوق تصفية موحّد `gbFilter` بأدوات التصفية القياسية والتصفية الفورية | `RULE-N56`…`N63` | عناصر `gbFilter` في المُصمّم — شاشات التقارير تُعفى من `gbFilter` لأنها تُوحَّد بـ `ReportUiStandardizer` (`RULE-N121`) |
| 22 | شريط ملخص (`pnlSummary`) يعدّ النتائج والإجماليات `N2` بعد كل تصفية | `RULE-N61` | `_UpdateSummary()` |
| 23 | كل الشاشات تستدعي الستة من `KeyboardHelper` (تنقل + تحديد + تظليل + أسهم + أزرار + اختصارات) | `RULE-N95` | grep على `WireArrowNavigation` في كل `frm*.cs` |
| 24 | الثيم الأخضر مطبَّق على الشاشة وكل شبكاتها | `RULE-N96` | `ApplyGrid` + آخر سطر `Apply(this)` |
| 25 | زر «إعادة تنشيط» يعمل على السطر غير النشط فقط | `RULE-N90`…`N94` | تجربة يدوية: عطّل ثم أعد التنشيط |
| 26 | كل التصفية داخل `gbFilter` بلا استثناء | `RULE-N56`…`N63` | عناصر `gbFilter` في المُصمّم — شاشات التقارير تُعفى من `gbFilter` لأنها تُوحَّد بـ `ReportUiStandardizer` (`RULE-N121`) |
| 27 | النمط الصحيح للشاشة: بيانات أساسية ⇒ `frm*Master` مدمج · مستند ⇒ `frmList*` + `frmAddUpdate*` | `RULE-N100`…`N104` | لا يوجد `frmAddUpdate*`/`frmList*` لكيان له Master |
| 28 | لا يُضاف أي بند من §2.29 (صلاحيات/نطاق DI/الموظفون المُخزَّنون) إلى MVP | `RULE-N105`…`N108` | مراجعة القائمة قبل كل تسليم |
| 29 | **المصمّم = وقت التشغيل:** كل لون/خط يطبّقه وقت التشغيل على عنصر موجود في المصمّم مُعلَن بقيمة حرفية مطابقة في `*.Designer.cs`، ووقت التشغيل لا يُعيد تلوين أي سطح لوّنه المصمّم | `RULE-N134` + `RULE-N139` + `RULE-N51a` | افتح النموذج في مصمّم VS وقارنه بالتشغيل (أخضر الشريط/الشبكة/الأزرار/التسميات) + `grep Color.FromArgb` في المصمّم مقابل ثوابت `GreenThemeHelper`، وتأكد أن اللوحات وصناديق المجموعة والتصفية والملخّص تحتفظ بلون المصمّم، وأن كل **عنصر دائم** تراه وقت التشغيل (زر «إخفاء/إظهار التصفية» · شرائط · حقول) موجود في المصمّم ولا يُبنى وقت التشغيل فقط (`RULE-N145`) + شريط تنقل التقارير (`pnlReportNav`) ظاهر في المصمّم لا وقت التشغيل فقط (`RULE-N146`) — ✅ **رُحِّلت شاشات الإدخال والقوائم والماسترات في 2026-11-13:** 62/62 تستدعي `GreenThemeHelper.Apply(this)` · 26/26 شاشة تصفية تُعلن `btnToggleFilters` في المصمّم · `SystemColors.Control` = 0 (موضع واحد في `frmMain.Designer`) · 31/31 تقريراً `pnlReportNav` معلن — **مع بقاء ما لم يُمسّ:** 87 حقلاً من 280 بلا لون أبيض معلن في المصمّم · 12 شاشة شبكة بلا `ContextMenuStrip` · 19 شاشة شبكة بلا `gbFilter` |
| 30 | **الترتيب والتجميع:** الكتل بالترتيب الثابت وكل كتلة داخل صندوق مجموعة بعنوان | `RULE-N135`…`N138` | جدول العناصر في تقرير التسليم + فتح الشاشة وعدّ الصناديق والعناوين من أعلى لأسفل |
| 31 | **الألوان: التشغيل = المصمّم بلا رمادي** — لا عنصر على `SystemColors.Control`/الافتراضي، والحقول بيضاء، وألوان الشاشة من ثوابت `GreenThemeHelper` | `RULE-N140`…`N144` | صورة للمصمّم مقابل صورة للتشغيل لنفس الشاشة + `grep SystemColors.Control` في المصمّم = 0 + جدول الألوان في تقرير التسليم |
| 32 | **لا تكرار — المكان الواحد:** كل سلوك/دالة مشتركة يستهلكها الشاشة من بيتها المعلن (`Helpers/` · `Global Classes/` · `Common/Helpers/` · `Business/Helpers/`) ولا نسخة ثانية داخل `frm*.cs`، وأي سلوك جديد ذُكر بيته في تقرير التسليم | `RULE-N169`…`N172` | `grep` على اسم السلوك في `Screens/**` = مواضع استهلاك فقط (بلا جسم دالة مكرّر) + جدول «بيوت الكود المشترك» في تقرير التسليم |
| 33 | **عرض معرّف قاعدة البيانات:** كل `DataGridView` تعرض كياناً حقيقياً تُظهر العمود الأول من اليمين بعنوان «الرقم» = المفتاح الأساسي من قاعدة البيانات (`Id`)، ولا ترقيم وهمي مشتق من ترتيب الصف | §2.51 · `RULE-N254` | وجود عمود «الرقم» موصولاً بالـ`Id` + `grep` على `RowIndex + 1` / `LineNo =` / `RowNum =` = 0 في الشبكات المعدَّلة |

**الهيكل المرجعي للمُنشئ وشريط المظهر:**

```csharp
public frmNewScreen(IServiceProvider serviceProvider)
{
    _serviceProvider = serviceProvider;
    InitializeComponent();

    // RULE-N40…N46 — تنقل وتحديد وتظليل الحقل النشط
    KeyboardHelper.WireEnterAsTab(this);
    KeyboardHelper.WireSelectAllOnFocus(this);
    KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N54b — لون حيّ من اللوحة
    KeyboardHelper.WireArrowNavigation(this);
    KeyboardHelper.WireButtonDisabledVisual(btnSave, btnEdit, btnDelete);   // RULE-N43
    KeyboardHelper.WireGlobalShortcuts(this,                                 // RULE-N47
        (Keys.F2, btnNew.PerformClick),
        (Keys.F5, () => _RefreshAsync()));

    ApplyUiTheme();   // RULE-N50 — ينتهي بالثيم الأخضر
}

private void ApplyUiTheme()
{
    ThemeHelper.ApplyMainFormStyle(this);
    ThemeHelper.ApplyButtonStyle(btnSave, ThemeHelper.ButtonType.Primary);
    ThemeHelper.ApplyButtonStyle(btnDelete, ThemeHelper.ButtonType.Danger);
    // … بقية الأزرار

    GreenThemeHelper.ApplyHeader(lblMode);
    GreenThemeHelper.ApplyGrid(dgvMain);          // RULE-N51/N52 — لا يلمس ReadOnly/SelectionMode
    GreenThemeHelper.Apply(this);                 // ← الأخير دائماً (RULE-N50)
}
```

> **تذكير:** `ThemeHelper` يفرض خلفية بيضاء وخط `Segoe UI`؛ لذلك أي استدعاء للثيم الأخضر قبله سيُمحى. الثيم الأخضر آخر سطر — بلا استثناء.

---

### 2.22 معيار التصفية الموحّد (Filter Group Standard)

كل شاشة قائمة أو دليل تعرض بيانات تُصفّى داخل صندوق مجموعة واحد اسمه `gbFilter`، ولا يُسمح بأدوات تصفية متناثرة في الشاشة. النمطان المرجعيان: `frmListSales` و `frmCRUDCProductMaster`.

| RULE | DIRECTIVE |
|---|---|
| RULE-N56 | كل شاشة قائمة/دليل تحتوي `pnlFilters` (`Dock = Top`، ارتفاع 96–120) وبداخلها `gbFilter` (`GroupBox`، النص «بحث وتصفية»، `Dock = Fill`، `Padding = 8`) |
| RULE-N57 | ترتيب عناصر `gbFilter` من اليمين إلى اليسار ثابت: (1) `cbFilterBy` + `txtFilterValue` (2) `cbStatus` (3) `dtpFrom` + `dtpTo` + أزرار النطاقات السريعة (4) صفّ ثانٍ لمربعات الاختيار |
| RULE-N58 | مربعات الاختيار القياسية بأسماء ثابتة: `chkShowInactive` (إظهار غير النشط) · `chkOnlyDue` (غير المسددة فقط — الشاشات المالية) · `chkOnlyCancelled` (الملغاة فقط) · `chkOnlyOutOfStock` (النافد فقط — المخزون) |
| RULE-N59 | التصفية **فورية**: تُطبَّق عند `TextChanged` و`CheckedChanged` و`SelectedIndexChanged` — لا يوجد زر «بحث»؛ `Enter` يطبّق فوراً، `Esc` يمسح كل أدوات التصفية، `F5` يحدّث |
| RULE-N60 | التصفية بـ`SelectedIndex` لا بمقارنة نص عربي، والبحث النصي على أعمدة معروفة (`Name`/`Barcode`/`Phone`…) لا على `DataView.RowFilter` المبني من إدخال المستخدم مباشرة |
| RULE-N61 | شريط `pnlSummary` يعرض عدد النتائج والإجماليات (`N2`) ويُعاد حسابه بعد كل تصفية |
| RULE-N62 | أي فلتر جديد يُضاف داخل `gbFilter` فقط — ممنوع أزرار/حقول تصفية خارجها |
| RULE-N63 | زر `btnToggleFilters` («إخفاء/إظهار التصفية») يطوي `pnlFilters` إلى ارتفاع 34 للحصول على مساحة أكبر للشبكة، ويُحفظ حالته في `SystemSettings` بمفتاح `UI.FiltersCollapsed` — ✅ منفّذ عبر `FilterPanelHelper.Attach` (`F9` + تلميح + حالة محفوظة)، والزر **مُعلَن في `*.Designer.cs`** ويتبنّاه الـHelper (`RULE-N145`) — ✅ **26/26 شاشة تصفية (2026-11-14)** |
| RULE-N148 | **فصل «مسح التصفية» عن «تحديث»:** زر `btnClearFilters` («مسح التصفية» · `Tahoma 9 Bold` · `GreenThemeHelper.ActionNeutralBackground` · **داخل `gbFilter`** · معطّل ما لم توجد تصفية نشطة — `RULE-N43`) يمسح **أدوات التصفية فقط** ويعيد الشبكة إلى وضعها الافتراضي **بلا أي إعادة تحميل** ولا لمس للمحرر؛ وزر `btnRefresh` (`F5`) يبقى هو المسؤول عن **إعادة تحميل كل بيانات الشاشة** (الدلائل + الشبكة) و**إرجاع المحرر وكل الإعدادات إلى الافتراضي** (تصفية فارغة · وضع العرض · حقول معطّلة). ممنوع توحيدهما في زر واحد أو استخدام «تحديث» لمسح التصفية فقط. الشاشة المرجعية: `frmCRUDCProductMaster` — ✅ منفّذ في **26/26** شاشة تصفية (2026-11-14) |

**مخطط عناصر `gbFilter`:**

| العنصر | النوع | الموضع داخل `gbFilter` |
|---|---|---|
| `label2` «تصفية بـ:» + `cbFilterBy` | ComboBox | الصف الأول — أقصى اليمين |
| `txtFilterValue` | TextBox | الصف الأول — يسار `cbFilterBy` |
| `label1` «الحالة:» + `cbStatus` | ComboBox | الصف الأول |
| `label3` «من:» + `dtpFrom` · `label4` «إلى:» + `dtpTo` | DateTimePicker | الصف الأول |
| `btnRangeToday` «اليوم» · `btnRangeMonth` «هذا الشهر» · `btnRange30` «آخر 30 يوماً» | Button (Tahoma 9 Bold) | الصف الثاني — يمين |
| `chkShowInactive` · `chkOnlyDue` · `chkOnlyCancelled` · `chkOnlyOutOfStock` | CheckBox | الصف الثاني — يسار |
| `btnClearFilters` «مسح التصفية» | Button (Tahoma 9 Bold · `ActionNeutralBackground`) | بجانب مربعات الاختيار — معطّل ما لم توجد تصفية نشطة (`RULE-N148`) — ✅ **2026-11-18 (`TASK-012` · الالتزام `fe6f9b8`):** المنتقيات الثلاث (`frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection`) أُعيد تنسيقها على شكل `frmCRUDCProductMaster` وصارت تُعلن `gbFilter` + `pnlSummary` + `btnToggleFilters` + `lblMode` + `ContextMenuStrip` بتخطيط `Dock` وألوان الجيل الرابع. **العدّ المقيس بعد الموجة (95 مصمّماً):** `gbFilter` **57** · `btnToggleFilters` **32** · `pnlSummary` **61** · `lblMode` **78** · `ContextMenuStrip` **41** — الأعداد هنا **خام مقيسة** ولا تعني تعادلاً بين `gbFilter` و`btnToggleFilters` (تقارير كثيرة تُعلن الأول بلا الثاني) |
| `btnToggleFilters` | Button | الصف الثاني — أقصى اليسار |

> **تعميم:** يُطبّق المعيار على المراحل P1 → P2 → P3 المذكورة في §2.20، وتُعدّ الشاشة غير مكتملة إن كانت أدوات تصفيتها خارج `gbFilter`.

---

### 2.23 معيار لوحة التحكم كـ UserControl (Dashboard Control Standard)

لوحة التحكم **مكوّن قابل للتضمين** وليست نموذجاً؛ تُبنى مرة واحدة وتُستهلك في أي حاوية.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N64 | لوحة التحكم تُبنى كـ `UserControl` باسم `ctrlDashboard` في `SalesSystem.Desktop/Screens/Dashboard/Controls/` — ممنوع بناؤها كـ `Form` |
| RULE-N65 | `ctrlDashboard` يستقبل `IServiceProvider` في المُنشئ ويحل خدماته بـ `GetRequiredService<T>()`؛ يعمل بلا تعديل داخل `frmDashboard` وداخل `frmMain` |
| RULE-N66 | `frmDashboard` يبقى غلافاً رقيقاً: `ctrlDashboard` بـ `Dock = Fill` + زر إغلاق فقط، ولا منطق تحميل فيه |
| RULE-N67 | كل `UserControl` جديد يأخذ بادئة `ctrl*` ويُسجَّل في حاوية DI (`services.AddTransient<ctrlXxx>();`) |
| RULE-N68 | `ctrlDashboard` يعمل في وضعي Mock/Real: يجب وجود `MockDashboardDesktopService` مسجَّل في فرع Mock حسب `RULE-N10` |
| RULE-N69 | `ctrlDashboard` ينتهي بـ `GreenThemeHelper.Apply(this)` ويستمع لرسائل `EventBus` ليُحدّث أرقامه دون إعادة فتح |

---

### 2.24 معيار التقارير وقائمة التقارير (Reports Standard)

**تقرير واحد = شاشة واحدة.** لا نماذج بتُبويبات تقارير متعددة.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N70 | كل تقرير شاشة `frm*Report` مستقلة تعرض تقريراً **واحداً** فقط؛ نموذج التُبويبات المتعددة (`frmReports`) يُلغى دوره ولا يُضاف تقرير إليه |
| RULE-N71 | كل تقرير يُسجَّل في DI ويُفتح من **عنصر قائمة واحد** في `frmMain` — لا تكرار ولا شاشة يتيمة |
| RULE-N72 | قائمة «التقارير» تُقسَّم إلى قوائم فرعية ثابتة: **المبيعات** · **المشتريات** · **المخزون** · **المالية** · **العملاء والموردون** · **الصندوق** — كل تصنيف `ToolStripMenuItem` يحتوي تقاريره فقط (كان التصنيف الرابع **«المحاسبة والمالية»** حتى 2026-11-17، وصار **«التقارير المالية»** بعد إزالة الوحدة المحاسبية — `TASK-011` §13) |
| RULE-N73 | كل تقرير يستوفي §2.21 **عدا بنود لوحة المفاتيح والتصفية**؛ يُوحَّد مظهره وسلوكه حصراً عبر `ReportUiStandardizer.ApplyForm(this)` + `ReportNavigationHelper.Attach(this, _serviceProvider)` كآخر سطرين في المُنشئ، مع تصدير Excel عبر `IExportableReport` (`RULE-N121`) |
| RULE-N74 | تُنظَّم ملفات التقارير في `Screens/Reports/Forms/` داخل **ستة مجلدات تصنيفية** تعكس قوائم `RULE-N72`: `Sales/` (8) · `Purchases/` (3) · `Inventory/` (7) · `Financial/` (**3** — `frmIncomeStatementReport` · `frmCashFlowReport` · `frmAccountStatementReport`) · `CustomersSuppliers/` (3) · `CashBox/` (2) — والمجلد كان اسمه `Accounting/` حتى **2026-11-17** ثم أُعيدت تسميته `Financial/` بعد إخراج الوحدة المحاسبية (`TASK-011` §13)؛ والمجلد الذي يوضع فيه التقرير يُحدَّد بتصنيفه في القائمة (`frmMain` / `ReportNavigationHelper.Catalog`)؛ و`namespace` كل تقرير يبقى `SalesSystem.Desktop.Screens.Reports.Forms` **ولا يُشتق من المجلد** (تسمية متعمَّدة — نقل الملفات لا ينعكس على `frmMain` ولا `Program.cs` ولا `Catalog` ولا تسجيلات DI، فلا «يُصحَّح» أحد الـ namespace ليطابق المجلد)؛ وإضافة تقرير = وضع ملفاته الثلاثة (`frm*.cs` + `frm*.Designer.cs` + `frm*.resx`) في مجلد تصنيفه ثم تسجيله في DI و`frmMain` و`Catalog` — والتصنيف يجب أن يملك مجلداً، ولا مجلد علوي جديد بلا تصنيف قائمة |
| RULE-N75 | كل `I*ReportDesktopService` تحتاج تنفيذاً وهمياً `Mock*ReportDesktopService` وإلا انكسر وضع التجربة |
| RULE-N76 | لا يُعتبر التصنيف مكتملاً حتى تصل كل تقاريره من القائمة في نقرتين على الأكثر |
| RULE-N77 | لا يوجد مجلد `Tabs` للتقارير: كل تقرير **نموذج واحد** `frm*Report` بملفَي `.cs` + `.Designer.cs` ومنطقه داخله — ممنوع `UserControl` وسيط لكل تقرير، وممنوع إبقاء تاب ميت بلا مرجع |
| RULE-N78 | التنقل بين التقارير يكون **بأزرار داخل النموذج** عبر `ReportNavigationHelper.Attach(this, _serviceProvider)` (سطر واحد كآخر سطر في المُنشئ) — ممنوع `TabControl` وممنوع تكرار شريط الأزرار داخل أي تقرير — والنقر يفتح التقرير الهدف في **نموذج جديد** عبر النمط المعتمد `clsGlobal._OpenForm` (نموذج فرعي MDI غير نمطي، مع إعادة تنشيط نافذة مفتوحة بدل تكرارها) **ولا يُغلق التقرير الحالي** — والتقارير شاشات قراءة فيُسمح بالفتح غير النمطي، و`RULE-N09` تخص شاشات الإدخال حصراً — **⚠️ تصحيح مؤرَّخ (2026-12-28 — `ISS-126` · قرار المالك «أ) تصحيح القاعدة وتأجيل الشريط»):** النص أعلاه **تاريخي**؛ المقيس: **لا صنف `ReportNavigationHelper` في `Desktop/Helpers/**` (0 مراجع)** ولا استدعاء `Attach` فعّال في التقارير. **الإلزام النافذ:** التقارير تُفتح من **قائمة `frmMain`** (`RULE-N71`) · **وشريط التنقل داخل التقرير مؤجَّل تحسيناً لاحقاً** بقرار المالك 2026-12-28 ولا يُطالب به كشرط إغلاق · وأي فتح لنموذج من داخل نموذج يبقى عبر `clsGlobal._OpenForm` (`RULE-N132`) |
| RULE-N78a | شريط تنقل التقارير (`pnlReportNav` · `lblNavCaption` · `flpReportNav` · `btnNavAllReports`) **يُعلَن في `*.Designer.cs`** لكل `frm*Report` بقيم `GreenThemeHelper` الحرفية، ويتبنّاه `ReportNavigationHelper` بالاسم ويضيف أزرار التصنيفات فقط وقت التشغيل — فلا يغيب الشريط عن المصمّم (`RULE-N146` / `RULE-N145`). ✅ **مغلقة (2026-11-13): الشريط مُعلَن في مصمّمات التقارير الـ31 كلها (31/31)** — `Controls.Add(pnlReportNav)` هو آخر `Controls.Add` في كل مصمّم، و`ClientSize` كبُر 58 فقط، وصفر `SetChildIndex` وصفر مراجع `Helpers` داخل المصمّمات، والقالب `frmAccountStatementReport` — **⚠️ تصحيح مؤرَّخ (2026-12-28 — `ISS-126` · قرار المالك «أ) تصحيح القاعدة وتأجيل الشريط»):** «31/31» أعلاه **لا يطابق الواقع المقيس** — `pnlReportNav` معلن في **2/30 مصمّم تقرير فقط** (`frmProductMovementReport` · `frmAccountStatementReport`)، والـ`ReportNavigationHelper` الذي يتبنّاه **غير موجود** (0 مراجع) ⇒ **الشريط و`ReportNavigationHelper.Attach` غير نشطين**، والالتزام بهذا السطر **مؤجَّل تحسيناً لاحقاً** بقرار المالك 2026-12-28 · و`RULE-N146` تبقى مرجعاً للشريط متى أُعيد تنشيطه في شريحة تحسين مستقلة |

> **ملاحظة مؤرَّخة (2026-12-28) — قسم «التنقل بين التقارير» (`ISS-126`):** بناءً على قياس المراجعة (`0` مراجع للصنف · `pnlReportNav` في `2/30` مصمّم) واختيار المالك **«أ) تصحيح القاعدة وتأجيل الشريط»**: (1) النصان التاريخيان لـ`RULE-N78` و`RULE-N78a` أعلاه **يبقيان للسجل** ولا يُعاد كتابتهما؛ (2) **الإلزام النافذ:** فتح التقارير من قائمة `frmMain` (`RULE-N71`/`RULE-N72`)، **وشريط التنقل داخل التقرير مؤجَّل تحسيناً لاحقاً**؛ (3) تُسجَّل `ISS-126` **`Closed`** في `docs/QUALITY/ISSUES-REGISTER.md` بإحالة إلى هذا التصحيح.

---

### 2.25 معيار نقطة البيع (POS Standard)

`frmPOS` شاشة بيع سريعة لمتجر تجزئة: الأصناف تُعرض للاختيار السريع، والهدف إتمام البيع في أقل عدد خطوات. الشاشة تعليمية/عملية ولا تُضاف إليها وحدات أو شاشات فرعية غير مطلوبة.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N80 | `frmPOS` تُبنى على نمط `frmAddUpdateSalesInvoice`: باركود → شبكة سطور → مجاميع → دفع → ترحيل |
| RULE-N81 | الشاشة تعتمد الاختيار السريع للأصناف: أزرار/قائمة أصناف + حقل باركود، والتركيز على أقل عدد نقرات لإتمام البيع — ولا تُضاف أي وحدة أو تبويب أو خطوة لا يطلبها البيع السريع |
| RULE-N82 | تعمل بوضعي Mock/Real عبر الخمس خدمات المستخدمة فعلياً: `IProductDesktopService` + `ISalesInvoiceDesktopService` + `ICustomerDesktopService` + `IWarehouseDesktopService` + `ICashBoxDesktopService` (+ `IEventBus` للتحديث) — لا وصول مباشر لأي طبقة أخرى |
| RULE-N83 | شبكة سطور POS هي الاستثناء الثاني المسموح لـ `RULE-N22a` — اسمها `dgvCart` في `frmPOS` (مع `dgvItems` في `frmAddUpdateSalesInvoice`)، ولا يُعمَّم على غيرها |
| RULE-N84 | كل بيع يُرحَّل كـ `SalesInvoice` بحالة `Posted` داخل `BeginTransactionAsync` مع خصم المخزون وتسجيل `InventoryTransactions` |
| RULE-N85 | بعد الحفظ لا تُغلق الشاشة: تُفرَّغ السلة وتُعاد التهيئة لبيع جديد ويبقى التركيز على حقل الباركود |

---

### 2.26 ثابت إعادة التنشيط (Reactivation Invariant)

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N90 | كل كيان يرث `ActivatableEntity` يجب أن يدعم الدورة كاملة: تعطيل → إظهار غير النشط → إعادة تنشيط — ✅ **مكتمل 2026-11-14 لكل كيانات التنشيط التسعة**: العميل · الصنف · المورد · الفئة · الوحدة · المخزن · الصندوق · المستخدم (+ الموظف في وضع التجربة) — كلها تعرّض `ReactivateAsync` في `I*DesktopService` و`Direct*Service` و`Mock*DesktopService`، وفي شاشتها زر «↺ إعادة تنشيط» مفعّل على السطر المعطّل فقط (`RULE-N92`/`RULE-N122`) |
| RULE-N91 | كل `I*DesktopService` لكيان قابل للتعطيل يعرّض `ReactivateAsync` ويُسندها للـ BLL — لا منطق في الـ wrapper (`RULE-N11`) |
| RULE-N92 | شاشة الدليل تُظهر زر «إعادة تنشيط» مفعّلاً على السطر **غير النشط فقط**، ومعطّلاً على النشط (`RULE-N43`) |
| RULE-N93 | إعادة التنشيط تُنفَّذ داخل معاملة، وتُستخدم `IgnoreQueryFilters` للوصول للسجل المعطَّل |
| RULE-N94 | اختبار القبول الإلزامي لكل كيان: «عطّل → أعد التنشيط» يجب أن ينجح، ويُحدَّد السطر بعد التحديث، والرسالة عربية |

---

### 2.27 اعتماد الـ Helpers إلزامياً (Mandatory Helpers)

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N95 | كل شاشة إدخال/دليل تستدعي من `KeyboardHelper` الستة معاً: `WireEnterAsTab` + `WireSelectAllOnFocus` + `WireFocusHighlight` + `WireArrowNavigation` + `WireButtonDisabledVisual` + `WireGlobalShortcuts` — بلا استثناء |
| RULE-N96 | كل `DataGridView` تأخذ `GreenThemeHelper.ApplyGrid(dgv)`، وكل شاشة تنتهي بـ `GreenThemeHelper.Apply(this)` كآخر سطر — بلا استثناء |
| RULE-N97 | كل حقل مالي/رقمي يأخذ تلميح التفقيط الحيّ عبر `LiveTafqeetHelper.Attach` |
| RULE-N98 | ممنوع تكرار كود التنقل أو الألوان أو الاختصارات داخل الشاشة؛ أي سلوك ناقص يُضاف إلى الـ Helper أولاً ثم يُستهلك من كل الشاشات |
| RULE-N99 | شاشة لا تجتاز §2.27 تُعدّ غير مكتملة وتُرفض في المراجعة |

**مرجع الـ Helpers (المصدر الوحيد):**

| Helper | الملف | الوظائف المستهلكة |
|---|---|---|
| `KeyboardHelper` | `SalesSystem.Desktop/Helpers/KeyboardHelper.cs` | `WireEnterAsTab` · **`WireEnterAsTab(scope, primaryButton)`** (ترتيب العرض + التسليم لزر الوضع — `RULE-N191`) · `WireSelectAllOnFocus` · `WireFocusHighlight` · `WireArrowNavigation` · `WireEnterToClick` · `WireButtonDisabledVisual` · `WireGlobalShortcuts` · `WireModeEnter` · `WireDisabledVisual` · `WireDisabledVisuals` (Enter = الزر الأساسي للوضع — `RULE-N147`) |
| `GreenThemeHelper` | `SalesSystem.Desktop/Helpers/GreenThemeHelper.cs` | `Apply` · `ApplyHeader` · `ApplyGrid` · `TextStrong` · `DisabledBack` · `DisabledFore` (`RULE-N154`) · `InactiveRowBack` · `InactiveRowFore` (ألوان «سجل غير نشط» — تُستهلك عبر `GridRowHelper` فقط) |
| `LiveTafqeetHelper` | `SalesSystem.Desktop/Helpers/LiveTafqeetHelper.cs` | `Attach` (تلميح التفقيط الحيّ) |
| `ThemeHelper` | `SalesSystem.Desktop/Helpers/ThemeHelper.cs` | `ApplyMainFormStyle` · `ApplyButtonStyle` (يُستدعى **قبل** الثيم الأخضر) |
| `RowFilterHelper` | `SalesSystem.Desktop/Helpers/RowFilterHelper.cs` | `Escape` · `Like` (تهريب قيمة التصفية وبناء `RowFilter` آمن — `RULE-N24`/`RULE-N60`) |
| `GridRowHelper` | `SalesSystem.Desktop/Helpers/GridRowHelper.cs` | `Cell` · `Value` · `GetBool` · `TryGetInt` · `GetDecimal` · `GetText` (قراءة خلية بالاسم **المنطقي**: العمود بالاسم ثم `DataPropertyName`، بلا استثناء) · `ApplyInactiveRowStyle` (ترميم السطر ثم تلوين غير النشط — `RULE-N169`/`RULE-N179`) |
| `ReportNavigationHelper` | `SalesSystem.Desktop/Helpers/ReportNavigationHelper.cs` | `Attach` (شريط تنقل التقارير داخل النموذج — `RULE-N78`) |
| `ReportUiStandardizer` | `SalesSystem.Desktop/Helpers/ReportUiStandardizer.cs` | `Apply` · `ApplyForm` (توحيد مظهر شاشات التقارير — `RULE-N121`) |
| `ExportHelper` | `SalesSystem.Desktop/Helpers/ExportHelper.cs` | `ExportToExcel` · `ExportToCsv` (التصدير الموحّد للشبكات) |
| `ArabicNumberToWords` | `SalesSystem.Desktop/Helpers/ArabicNumberToWords.cs` | `ToWords` (التفقيط: مبلغ + عملة + كسر) |
| `FilterPanelHelper` | `SalesSystem.Desktop/Helpers/FilterPanelHelper.cs` | `Attach` (يتبنّى زر `btnToggleFilters` المُعلَن في المصمّم ويُوصِّل طيّ التصفية + `F9` + حفظ الحالة — `RULE-N63`/`RULE-N145`) |
| `RequiredFieldHelper` | `SalesSystem.Desktop/Helpers/RequiredFieldHelper.cs` | `Attach` · `Validate` · `Clear` + `RequiredField` (الحقل · الرسالة العربية · شرط التفعيل) · **`BlocksEnterNavigation`** (الحقل المطلوب الفارغ يحجب `Enter` ويُبقى التركيز عليه — `RULE-N194`) — أيقونة ✗ **و**خلفية `SelectionRowColor` معاً لحقل مطلوب فارغ، وتزول فور صحّة القيمة (`RULE-N180`…`N183`) |
| `NavigationOptions` | `SalesSystem.Desktop/Helpers/NavigationOptions.cs` | **البيت الواحد لقيم التنقل الافتراضية** (`RULE-N192`): `EnterFollowsDisplayOrder` · `EnterExitsToModeButton` · `RowBandTolerancePixels` · `ResetToDefaults` — تُقرأ حيّة عند كل ضغطة، يستهلكها `KeyboardHelper.WireEnterAsTab(scope, primaryButton)` حصراً، و**ممنوع أن تقرأها أو تضبطها أي شاشة** |
| `WindowLayoutOptions` | `SalesSystem.Desktop/Helpers/WindowLayoutOptions.cs` | **البيت الواحد لسياسة إطار النافذة وتوسيط عمود المحتوى** (`RULE-N192` · §2.49): `BorderStyle` · `MaximizeBox` · `MinimizeBox` · `CenterContent` · `RootControlName` (`tlpRoot`) · `ContentControlName` (`pnlContent`) · `OuterColumnPercent` · `ExcludedFormNames` (`frmMain`) · `IsExcluded` · `ResetToDefaults` — تُقرأ حيّة عند كل تطبيق، يستهلكها `WindowLayoutHelper.Apply(form)` حصراً، و**ممنوع أن تقرأها أو تضبطها أي شاشة** |
| `WindowLayoutHelper` | `SalesSystem.Desktop/Helpers/WindowLayoutHelper.cs` | `Apply(form)` — تطبيق إطار النافذة وتوسيط عمود المحتوى على كل نموذج بلا إنشاء أي عنصر (العناصر المُعلنة في المصمّم فقط)، ويُستدعى **مرة واحدة** من `GreenThemeHelper.Apply(Form)`، ويقرأ قيمه من `WindowLayoutOptions` (`§2.49`) |

**بيوت الكود المشترك الأخرى (لا تُنسخ محتوياتها — `RULE-N169`…`N172`، التفصيل في §2.30):**

| البيت | الاستهلاك |
|---|---|
| `SalesSystem.Desktop/Global Classes/` | `clsGlobal._OpenForm(form)` لفتح أي نموذج من داخل نموذج (بدل `ShowDialog`/`Show` المخصّص — `RULE-N132`) · `clsFormat.Money/Quantity/Number/Percent/DateToShort/DateToLong/TryParseMoney/TryParseQuantity` لكل تنسيق رقمي/تاريخي · `clsDialogs.Info/Success/Warning/Error/Error(ex,msg)/Confirm/ConfirmEdit` لكل رسالة `MessageBox` (العناوين العربية الموحّدة · حمولات `(message, title)` بعنوان مخصص · `Confirm` افتراضه «لا» و`ConfirmEdit` افتراضه «نعم») — **الملف الوحيد في الحل المسموح له بمناداة `MessageBox`** · `clsValidation.ValidateEmail/IsRequired/IsDigits/IsPhone/IsPositiveDecimal/TryParseDecimal` · `clsInputFeedback.ShowRejectTooltip/ShowInfoTooltip/ShowSuccessTooltip` |
| `SalesSystem.Common/Helpers/` | `Guard` · `StringExtensions` · `DateTimeExtensions` · `FileHelper` — أدوات محايدة لأي طبقة |

**سطر الإلزام في كل مُنشئ شاشة:**

```csharp
KeyboardHelper.WireEnterAsTab(this);
KeyboardHelper.WireSelectAllOnFocus(this);
KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
KeyboardHelper.WireArrowNavigation(this);                                  // RULE-N45
KeyboardHelper.WireButtonDisabledVisual(btnSave, btnEdit, btnDelete);      // RULE-N43
KeyboardHelper.WireGlobalShortcuts(this, (Keys.F2, btnNew.PerformClick), (Keys.F5, () => _RefreshAsync())); // RULE-N47
```

---

### 2.28 نمط الشاشات: Master مدمج مقابل Add/List منفصل

قاعدة تصميم إلزامية تمنع تكرار الشاشات وتوحّد تجربة المستخدم.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N100 | شاشات **البيانات الأساسية** (الأصناف · العملاء · الموردون · الفئات · الوحدات · المستودعات · الصناديق · المستخدمون · الموظفون · وحدات الأصناف) تُبنى **شاشة واحدة مدمجة** باسم `frm*Master` تجمع القائمة + المحرر + أدوات الإجراءات في شاشة واحدة — ولا يُنشأ لها `frmAddUpdate*` ولا `frmList*` منفصل |
| RULE-N101 | شاشات **المستندات والحركات** (فاتورة بيع · فاتورة شراء · مرتجع بيع · مرتجع شراء · سند قبض · سند صرف · تسوية مخزون · تحويل مخزني) تبقى **منفصلة**: `frmList*` للعرض والتصفية + `frmAddUpdate*` للإدخال والتحرير — ولا تُدمج الآن. **استثناء موثَّق (قرار المالك 2026-11-18، `F-004`):** `Expenses` و`CustomerReceipts` فقط دُمجتا في `frm*Master` بأمره. **والمرتجعات رُجِّعت إلى الفصل في اليوم نفسه بأمره** («Returns UI & UX the same like … frmAddUpdateSalesInvoice & frmListSales not like frm*Master») — فلا استثناء عليها |
| RULE-N102 | أي `frmAddUpdateXxx` أو `frmListXxx` قديم يخص كياناً له `frmXxxMaster` يُعدّ **كوداً ميتاً**: يُحذف من المشروع ومن تسجيلات DI — لا يُبقى للتوافق ولا يُذكر في القوائم |
| RULE-N103 | لا يُنشأ `frm*Master` لكيان مستندي، ولا تُدمج شاشة مستند قبل قرار معماري صريح من المالك — القاعدة الافتراضية هي الفصل. **القرار المعماري الصريح (`F-004`، 2026-11-18) مسجَّل في `docs/FEATURES/F-004-document-master-screens/DECISIONS.md`** — نصّه: «Returns & Expenses & CustomerReceipts Convert to frm*Master scrren like frmCRUDCProductMaster» + اختيار «Two Masters (sales + purchase)»، **ثم عدله المالك في اليوم نفسه (`D-10`):** المرتجعات تعود إلى الفصل بنمط `frmAddUpdateSalesInvoice` + `frmListSales` — فالمدمج الآن **`Expenses` و`CustomerReceipts` فقط** |
| RULE-N104 | الشاشة المدمجة `frm*Master` تستوفي §2.21 كاملاً + `gbFilter` (§2.22) + الستة من `KeyboardHelper` (§2.27) + الثيم الأخضر (§2.19) — لا استثناء |

**أمثلة مرجعية (إلزامية):**

| الكيان | النمط | الشاشة المرجعية |
|---|---|---|
| الصنف | مدمج | `frmCRUDCProductMaster` |
| العميل | مدمج | `frmCustomerMaster` |
| المورد | مدمج | `frmSupplierMaster` |
| فاتورة البيع | منفصل | `frmListSales` + `frmAddUpdateSalesInvoice` |
| فاتورة الشراء | منفصل | `frmListPurchases` + `frmAddUpdatePurchaseInvoice` |

---

### 2.29 المؤجل إلى V2 (Deferred Register) — لا يُعدّ نقصاً في MVP

هذه البنود **مؤجلة بقرار المالك**، ولا تُرفع كملاحظات نقص أو ثغرات في مراجعات MVP، ولا يُعمل عليها دون قرار صريح جديد.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N105 | **لا نظام صلاحيات في MVP.** النظام أحادي المستخدم: حساب أدمن واحد بصلاحيات كاملة (`AGENTS.md §1`). ممنوع إضافة شاشة أدوار، أو فحص `PermissionsMask`/`HasPermission` داخل الشاشات، أو تعريض `PermissionsMask` في `LoginResponse` — كل ذلك مؤجل إلى V2 |
| RULE-N106 | **نطاق DI واحد لعمر التطبيق مقبول في MVP** (يُنشأ مرة في `Program.cs` قبل شاشة الدخول). لا يُعاد هيكلته إلى «نطاق لكل عملية» قبل V2، لأن الاستخدام أحادي المستخدم ومتسلسل |
| RULE-N107 | أي مراجعة أمنية أو مراجعة كود تُبلغ عن هذين البندين تُغلق بإحالة إلى هذا القسم، لا بإصلاح |
| RULE-N108 | إضافة أي بند إلى هذا القسم تتطلب قراراً صريحاً من المالك يُدوَّن هنا مع تاريخه |

**سجل المؤجل:**

| # | البند | القرار | البديل المعتمد في MVP | الحالة |
|---|------|--------|------------------------|--------|
| 1 | الأدوار والصلاحيات (`PermissionsMask`، `RULE-N31`…`N34`) | مؤجل — مستخدم واحد بصلاحيات كاملة | كل الشاشات متاحة للأدمن؛ لا فحص صلاحيات (المصادقة `RULE-N35`…`N37` مطبَّقة — §2.13) | 🔒 V2 |
| 2 | نطاق DI لكل عملية (بدل نطاق واحد لعمر التطبيق) | مؤجل | نطاق واحد مُنشأ في `Program.cs` | 🔒 V2 |
| 3 | وحدة الموظفين كوحدة مُخزَّنة (لا جدول `Employees` في MVP) | مؤجل — موجودة كواجهة تجريبية | `MockEmployeeDesktopService` في وضع التجربة | 🔒 V2 |
| 4 | وحدات **العملات · الضرائب · البنوك · شاشة الإعدادات** (لا كيان ولا خدمة ولا شاشة) | **مؤجل بقرار المالك (2026-11-12)** — غير مطلوب في MVP. **والضريبة أُزيلت من V1 بالكامل (قرار المالك 2026-11-18 — `TASK-019`):** لا عمود ضريبة في أي جدول، ولا حقل DTO، ولا مفاتيح `SystemSettings` ضريبية، ولا `frmVatReport` | **لا ضريبة في V1 إطلاقاً** — `NetTotal = SubTotal − DiscountAmount + OtherCharges`؛ الإعدادات تُقرأ من `SystemSettings` بلا شاشة (تُدار بذراع البذور/الخدمة) | 🔒 V2 |
| 5 | **إعدادات التنسيق** (منازل المبالغ/الكميات/الأعداد/النسب · فاصل الآلاف وفاصل الكسر · الأرقام العربية · صيغ التواريخ) | **قرار المالك (2026-11-14): مطلوبة الآن — شاشة `frmFormatingSetting`، المرحلة أ (Mock) فقط؛ لا BLL/DB قبل موافقته المكتوبة (`RULE-N166`)**. ولا يفتح هذا البند شاشة إعدادات عامة (يبقى بند 4 مؤجلاً) | `clsFormat` هو البيت الواحد للتعريفات والقيم الحيّة والتحقق والمنسّقات؛ القيم في الذاكرة فقط في المرحلة أ | 🔄 المرحلة أ |
| 6 | **وحدة المحاسبة كاملة** — دليل حسابات · قيود يومية · سندات قبض/صرف يدوية · خرائط الحسابات · البنوك · مراكز التكلفة · قوائم مالية | **مؤجل إلى V2 (قرار المالك 2026-11-17)** — نصّه: «remove accounting from MVP v1» · «remove these to v2: … شجرة الحسابات (`Accounts`) · قيود اليومية (`JournalEntries` و `JournalEntryLines`) · سندات القبض والصرف اليدوية (`ReceiptVouchers`, `PaymentVouchers`) · حسابات البنوك ومراكز التكلفة وأرباح وخسائر الميزانية · جداول الربط المحاسبي (`SystemAccountMappings`)» | **الصندوق والمصروفات فقط (تشغيلي)** · **رصيد العميل/المورّد من فواتيره** | 🔒 V2 |

> **ملاحظة (2026-11-12):** غياب `Currencies`/`Taxes`/`Banks`/`frmSettings` **ليس نقصاً في MVP** — قرار مالك مسجّل في السجل أعلاه (بند 4). أي مراجعة تُبلغ عنه تُغلق بإحالة إلى هنا (`RULE-N107`).
> **ملاحظة (2026-11-14):** `frmFormatingSetting` **ليست** `frmSettings` العامة — هي شاشة تنسيق الأرقام والتواريخ فقط (بند 5)، وحفظها الحقيقي مؤجل للمرحلة ب.
> **ملاحظة (2026-11-17 — V3):** الوحدة المحاسبية أُخرجت من V1 (V1 = **33** جدولاً بعد إزالة `ProductPrices` — `TASK-021`)، والجداول المؤجلة في `docs/database-schema-v2-deferred.md`. **إزالة الكود نُفِّذت بالكامل (2026-11-17 — `TASK-011` §13، وأُغلقت بقاياها 2026-11-18 — `TASK-020` §5):** صفر مرجع محاسبي في `SalesSystem/**` والبناء 0 أخطاء. **أما إسقاط بقايا الهيكل على القاعدة الحيّة فيبقى للمالك** بموافقة `DROP` مكتوبة (`RULE-N198`)، وكل الترحيلات أُزيلت بأمره («and remove all migrations») فيولّدها هو.
> **ملاحظة (2026-11-18 — إزالة الضريبة):** أُزيل **كل سطح ضريبي** من V1 بأمر المالك (`TASK-019`): **7 أعمدة/خصائص** (`SalesInvoices.TaxAmount` · `PurchaseInvoices.TaxAmount` · `SalesReturns.ReturnedTaxAmount` · `PurchaseReturns.ReturnedTaxAmount` · `Customers.TaxNumber` · `Suppliers.TaxNumber` · `CompanySettings.TaxNumber`) + سطح `DTO` كامل + **7 مفاتيح `SystemSettings`** + تقرير الضريبة (`frmVatReport`) + سطح الطباعة. البناء **0 أخطاء**. **لم يُنفَّذ أي `DROP`** — كل عمود محذوف كان `NULL` أو `HasDefaultValue(0m)` فالإدراج على القاعدة القائمة سليم، وإسقاطه يبقى للمالك (`RULE-N198`).

---

### 2.30 عقيدة الكود: WinForms كلاسيكي + N-Layer بسيط (Code Doctrine) — إلزامي

النظام **WinForms كلاسيكي** بطبقات N-Layer بسيطة. الهدف: كود قصير، واضح، بلا تجريدات زائدة، ويُعاد استخدامه من مكان واحد.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N109 | **الواجهة كلاسيكية:** منطق الشاشة في معالجات الأحداث داخل `frm*.cs` (code-behind). ممنوع MVVM: لا أصناف `*ViewModel`، ولا `RelayCommand`/`ICommand` مخصّص، ولا أطر ربط (ReactiveUI / CommunityToolkit.Mvvm / Prism). الاستثناء الوحيد المسموح: `INotifyPropertyChanged` على صنف سطر واحد داخل `BindingList<T>` لأن `DataGridView` يحتاجه لتحديث `LineTotal` — ويُسمّى الصنف باسم الكيان (`InvoiceLineItem`) لا `*ViewModel` |
| RULE-N110 | **الباك-إند N-Layer بسيط:** الطبقات هي `Common` · `Models` · `DTO` · `DataAccess` · `Business` · `Desktop`. ممنوع Clean Architecture: لا مجلدات `Domain`/`Application`/`Infrastructure`/`UseCases`، ولا MediatR/CQRS/Handlers، ولا AutoMapper Profiles، ولا Specification Pattern، ولا مستودعات عامة إضافية فوق `IUnitOfWork` القائم، ولا واجهات تُضاف بلا سلوك مقابل |
| RULE-N111 | **لا طبقة API إطلاقاً:** لا `HttpClient`، لا `System.Net.Http`، لا Controllers، ولا تسلسل JSON في مسار البيانات. التسمية المعتمدة: عقد الشاشة `I<Entity>DesktopService` · التنفيذ الحقيقي `Direct<Entity>Service` (يستدعي BLL داخل العملية) · التنفيذ الوهمي `Mock<Entity>DesktopService` |
| RULE-N112 | **إعادة الاستخدام أولاً:** كل لون/خط/تنقل/اختصار/تفقيط/تهريب فلترة يعيش في `SalesSystem.Desktop/Helpers/` فقط. أي سلوك مشترك جديد يُضاف إلى Helper أولاً ثم تُستهلكه الشاشات — وممنوع نسخه داخل شاشة (`RULE-N98`) |
| RULE-N113 | **بوابة البساطة:** الحل الأصغر القابل للقراءة هو الصحيح. إن تطلّب الطلب أكثر من 3 تجريدات جديدة (واجهة + مصنع + وسيط…) توقّف وأبلغ المدير بسبب الحاجة الفعلية قبل الكتابة |
| RULE-N114 | **الملفات المشتركة تُعدَّل من مكان واحد:** `Program.cs` و`appsettings.json` وملف الحل ومشروع `.csproj` يملكها وكيل واحد فقط في كل مهمة — البقية تُبلّغ المدير بالحاجة ولا تعدّلها |
| RULE-N169 | **قانون المكان الواحد (Single Home) — قرار المالك 2026-11-14:** كل دالة/سلوك/قيمة تُستخدم في أكثر من موضع **تعيش في مكان واحد مُعلَن مرة واحدة** ويستهلكها كل من يحتاجها؛ ويُحرَّم إنشاء نسخة ثانية منها في أي ملف آخر. صياغة المالك: «كود نظيف قابل لإعادة الاستخدام وسهل الصيانة — يُكتب في مكان واحد ويُستهلك في النظام كله، فتُعدّله مرة واحدة بسرعة وبأقل وقت وأقل أخطاء». بيوت الكود المشترك في الجدول أدناه هي **الوجهة الوحيدة** لأي كود مشترك جديد (`RULE-N112` تبقى سارية) |
| RULE-N170 | **ابحث قبل أن تكتب:** قبل كتابة أي دالة مساعدة يبحث الوكيل بالترتيب في `Desktop/Helpers/` ← `Desktop/Global Classes/` ← `Common/Helpers/` ← `Business/Helpers/` (وبـ`grep` على اسم السلوك)؛ فإن وُجدت **يستهلكها أو يوسّعها في بيتها**، وإن لم تُوجد يكتبها في بيتها الصحيح **مرة واحدة** ثم يستهلكها. ممنوع كتابة النسخة الأولى داخل شاشة بنيّة «نقلها لاحقاً» |
| RULE-N171 | **معيار التعديل الواحد (One Edit Rule):** أي تعديل على سلوك مشترك يجب أن يتم في **ملف واحد** ويسري تلقائياً على كل من يستهلكه؛ وإذا استلزم التعديل لمس أكثر من ملف شاشة ⇒ فالسّلوك ليس في مكان واحد ⇒ **يُنقل إلى بيته الواحد أولاً** ثم يُنفَّذ التعديل — وممنوع «إصلاح» نفس السلوك في عدة شاشات |
| RULE-N172 | **سقف التكرار:** نسختان لسلوك مالي/تحقّقي، أو ثلاث نسخ لأي سلوك آخر = مخالفة تُستخرج إلى بيتها الواحد في نفس الموجة، وتُرفض الشاشة/المهمة إن بقيت مكرّرة (`RULE-N55`). مراجعة الكود (بوابة `§2.37`) تفحص التكرار قبل القبول (RULE-N161) |
| RULE-N192 | **قيم السلوك المشترك تُغيَّر من مكان واحد — قرار المالك 2026-11-16:** كل سلوك مشترك قابل للتخصيص يعلن **قيمه الافتراضية وقابلات ضبطه** كأعضاء مُسمّاة في **بيته الواحد** (نفس نمط `ThemePalette` للألوان و`clsFormat` للتنسيق و`NavigationOptions` للتنقل) — **ممنوع** رقم/قيمة حرفية داخل منطق الـHelper، وممنوع أن تعرف أي شاشة هذه القيم أو تضبطها. تُقرأ **حيّة عند الاستخدام** (لا مرة واحدة عند الإقلاع) فتغيير سطر واحد يسري على كل المستهلكين بلا لمس شاشة ولا إعادة بناء منطق. وأي سلوك مشترك جديد يُكتب بهذا الشكل من أول مرة، حتى يمكن لاحقاً إظهاره في شاشة إعدادات **بلا تعديل أي شاشة مستهلكة**. صياغة المالك: «نضع Helper لتغيير الافتراضي من مكان واحد — وقت أقل وتكلفة تطوير أقل» |
| RULE-N205 | **`catch` واحد عند حدّ الخطأ — لا `try/catch` في كل مكان (قرار المالك 2026-11-17، نصّه: «try to do not use try/catch every where because is slow code»):** المعالجة تعيش **مرة واحدة عند الحدّ** الذي يرى الاستثناء فعلاً: معالج `async void` (لأن استثناءه غير المُلتقط يُسقِط التطبيق — `RULE-N25`) · دالة `async Task` **عامة** يناديها الخارج · غلاف `Direct*Service` (`RULE-N14`). ويُحذف **كل** `catch` داخلي يكرّر حارساً خارجياً في السلسلة نفسها، أو يبتلع الخطأ بلا رسالة عربية للمستخدم، أو يلفّ كتلة متزامنة لا ترمي (`int.TryParse`/تنسيق/قراءة خاصية). ويبقى `finally` لإعادة الحالة (مؤشر الانتظار · أعلام `_busy`/`_isSearching`) لأن `catch` لا علاقة له بها. **توضيح فني يُسجَّل مع القاعدة:** `try/catch` **لا يكلّف شيئاً في المسار السعيد** (لا مسح لمكدّس الاستدعاء قبل `throw`) ⇒ فهذه **قاعدة بنية** (حدّ واحد · بلا بلع · بلا تكرار) لا تحسين أداء دقيق، والاستثناءات لا تُستخدم للتحقق المتوقع. **ممنوع** حذف حارس `async void` بحجة السرعة — إسقاط التطبيق أغلى من أي `try`. |
| RULE-N173 | **تغطية الوضع التجريبي قاعدة نظامية (`Mock coverage`):** كل عقد بيانات `I<Entity>DesktopService` في `Desktop/Services/Interfaces/` يجب أن يملك (1) تنفيذاً وهمياً `Mock<Entity>DesktopService` في `Desktop/Services/Mock/` يطبّق **نفس** الواجهة، (2) تسجيلاً في فرع `if (appSettings.UseMockData)` داخل `Program.cs` (أو سطر «Mock-only by design» صريح)، (3) بيانات أولية عربية في `MockData.cs`/`Mock*Data.cs` تملأ كل شبكة تعرضها الشاشة (مسار سعيد + حالة رفض + أثر مالي/مخزني)، و(4) `UseMockData = true`. **الاستثناء الوحيد** العقود التحتية/الطباعة التي لا شاشة بيانات لها: `IEventBus` · `ISessionService` · `INavigationService` · `INotificationService` · عقود الطباعة. أي عقد بلا Mock = **فجوة تغطية** ⇒ وحدته **غير مؤهلة للمراجعة** ولا تُسلَّم للمالك بحال |
| RULE-N174 | **السجل هو المصدر الوحيد للحقيقة (`docs/MOCK-COVERAGE.md`):** يحمل مصفوفة (الوحدة · العقد · `Mock*` · التسجيل في فرع Mock · البيانات الأولية · تكافؤ الرفض · الحكم) + دليل مراجعة المالك + الفجوات المفتوحة + بروتوكول التحديث. يُحدَّث في نفس الموجة التي تمسّ أي `Mock*DesktopService` أو `Mock*Data` أو فرع الـMock في `Program.cs`. **ممنوع نسخ أرقامه** في شاشة أو في هذا الملف أو في حزمة عمل (brief) — يُستهلك بالمرجع (`RULE-N169`/`RULE-N171`) |
| RULE-N175 | **`mock-qa` هو المُصدِّق الوحيد:** مسجَّل في `.opencode/agents/mock-qa.md` (`mode: subagent` · **قراءة فقط**: `edit` مرفوض في كل المسارات · `dotnet build`/`dotnet test`/`dotnet run` مرفوضة). يُصدر: الحكم (`مؤهل للمراجعة` / `مؤهل جزئياً — تكافؤ الرفض ناقص` / `غير مؤهل — فجوة تغطية`) + جدول الفجوات مع مالك كل ملف + **دليل مراجعة عربي** (`#` · الشاشة · الخطوة · النتيجة المتوقعة) + فروق السجل التي على الـOrchestrator تحديثها. **لا يصلح شيئاً ولا يبني ولا يُشغّل**. وحكمه **بوابة 0c**: لا تسليم Stage A للمالك قبل `مؤهل للمراجعة` |
| RULE-N176 | **عمل التغطية يبقى داخل Stage A:** `UseMockData` يبقى `true` ويُسجَّل `Mock*` فقط، والفجوة تُغلق بإضافة (تنفيذ وهمي · بيانات أولية · تسجيل · تكافؤ رفض) — **لا** بإسناد فرع الـMock إلى `Direct*`، ولا بتمكين حفظ حقيقي (`RULE-N168`). كل فجوة يُصلحها **مالك ملفها**: `ui-agent` (شاشة + عقد + Mock) أو `implement-agent` (المسار السريع — سطر DI/`using`)، **ولا يصلحها المُصدِّق أبداً** |
| RULE-N177 | **قفل الباك-إند حتى شهادة التغطية — على مستوى النظام كله (قرار المالك 2026-11-14):** أي تعديل على باك-إند وحدة (`SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `Services/Direct/**` · `Migrations/**` · `Seeders/**` · `.csproj` الخاص بها) **ممنوع** ما لم يكن للوحدة في `docs/MOCK-COVERAGE.md` حكم **`مؤهل للمراجعة`** (أو `مؤهل جزئياً` مع قبول مكتوب من المالك للنقص المحدد) **و**موافقة المالك المكتوبة على سلوك الـMock (تاريخ + نص). الترتيب ملزم لكل وحدة — قديمة كانت أو جديدة: **(1)** إغلاق تغطية الـMock ⇒ **(2)** تسليم بناء الـMock للمالك لمراجعة UI & UX ⇒ **(3)** تسجيل الموافقة المكتوبة ⇒ **(4)** فقط الآن يُلمس الباك-إند. الاختبار الفعلي للسلوك يسبق كتابة تخزينه — فلا تُكتب BLL/EF/ترحيل لسلوك لم يراجعه المالك بعد. وتُفحص هذه القاعدة كبوابة **0d** في §8 من `docs/prompts/ORCHESTRATOR.md` |
| RULE-N178 | **الوحدة المجمّدة والوحدة المفتوحة:** الوحدة التي حكمها `غير مؤهل — فجوة تغطية` **مجمَّدة الباك-إند**؛ لا يُفتح عمل عليها ويُوجَّه الطلب إلى إغلاق فجوتها أولاً (بيانات أولية · تنفيذ وهمي · تسجيل · تكافؤ رفض). القاعدة **لا تُعيد فتح وحدة مغلقة** ولا تُلغي عملاً مكتملاً، بل تحكم **التغيير التالي**: أي مساس بباك-إند وحدة مغلقة يتطلب أن يمرّ التغيير نفسه بالدورة (Mock ⇒ مراجعة المالك ⇒ موافقة ⇒ باك-إند). والاستثناءات الوحيدة: (أ) إصلاح خطأ بناء يمنع الترجمة (`RULE-N159`) بلا تغيير سلوك، (ب) إصلاح أمني عاجل يُبلَّغ للمالك قبل التنفيذ، (ج) تصحيح يفرضه `AGENTS.md` نفسه (تسمية/ديون معمارية) بلا تغيير سلوك مالي. كل استثناء يُدوَّن في تقرير التسليم باسمه وسببه |

**بيوت الكود المشترك (المكان الواحد — لا تُنسخ محتوياتها):**

| البيت | ماذا يعيش فيه | نماذج قائمة |
|---|---|---|
| `SalesSystem.Desktop/Helpers/` | سلوك واجهة/عرض مشترك: ثيم · تنقل · تصفية · تفقيط · تصدير · توحيد التقارير · **تغذية الحقول المطلوبة** · **إطار النافذة وتوسيط عمود المحتوى** (§2.49) | `GreenThemeHelper` · `KeyboardHelper` · `ThemePalette` · `LiveTafqeetHelper` · `RowFilterHelper` · `FilterPanelHelper` · `ExportHelper` · `ReportUiStandardizer` · `ReportNavigationHelper` · `ColorSuggestionHelper` · `RequiredFieldHelper` · **`NavigationOptions`** · **`WindowLayoutOptions`** · **`WindowLayoutHelper`** |
| `SalesSystem.Desktop/Global Classes/` | أدوات عامة صغيرة بصيغة `cls*` (namespace `SalesSystem.Desktop.GlobalClasses`) — **نمط المالك المرجعي**: `clsGlobal` (فتح النماذج) · `clsFormat` (كل تنسيق رقمي/تاريخي **+ تعريفات إعدادات التنسيق وقيمها الحيّة والتحقق منها**: `Definitions` · `Get/Snapshot/TrySet/TryApplyAll` · `Validate/ValidateAll` · `ResetToDefaults` · **`Options`/`FormatOption`** (مفردات القوائم وتسمياتها العربية: المنازل · نعم/لا · الفواصل · صيغ التواريخ)) · `clsDialogs` (كل رسالة `MessageBox` في النظام — **الملف الوحيد المسموح له بمناداة `MessageBox`**: `Info`/`Success`/`Warning`/`Error`/`Error(ex,msg)`/`Confirm` (افتراضي «لا»)/`ConfirmEdit` (افتراضي «نعم») + حمولات `(message, title)`) · `clsValidation` (التحقق) · `clsInputFeedback` (تغذية الرفض/النجاح البصرية) — **لا تُنسخ أعضاؤها إلى أي شاشة** |
| `SalesSystem.Common/Helpers/` | أدوات محايدة لا تعرف الواجهة ولا قاعدة البيانات، مشتركة بين كل الطبقات | `Guard` · `StringExtensions` · `DateTimeExtensions` · `FileHelper` |
| `SalesSystem.Business/Helpers/` | حسابات العمل المشتركة بين الخدمات | حسابات المجاميع · التقريب |
| `SalesSystem.DTO/Common/` | عقود النتائج | `Result` · `Result<T>` |

**مصادر الحقيقة للـ Helpers (لا تُكرَّر قيمها):** `GreenThemeHelper` (كل ألوان النظام) · `KeyboardHelper` (التنقل/التحديد/التظليل/الأسهم/الأزرار/الاختصارات) · `NavigationOptions` (**قيم التنقل الافتراضية الحيّة — تُغيَّر من مكان واحد** `RULE-N192`) · `WindowLayoutOptions` (**سياسة إطار النافذة وتوسيط عمود المحتوى الحيّة — تُغيَّر من مكان واحد** `RULE-N192` · §2.49، يستهلكها `WindowLayoutHelper.Apply(form)` من `GreenThemeHelper.Apply(Form)`) · `RequiredFieldHelper` (تغذية الحقل المطلوب: أيقونة ✗ + خلفية `SelectionRowColor` معاً — `RULE-N180`…`N183`) · `LiveTafqeetHelper` (التفقيط الحيّ) · `RowFilterHelper` (تهريب قيم التصفية) · `ThemeHelper` (تنسيق النموذج/الزر الأساسي، يُستدعى قبل الثيم الأخضر) · `ReportUiStandardizer` (توحيد شاشات التقارير) · `clsGlobal`/`clsFormat`/`clsDialogs`/`clsValidation`/`clsInputFeedback` (أدوات `Global Classes/` العامة) · `Common/Helpers/` (`Guard`/`StringExtensions`/`DateTimeExtensions`/`FileHelper`).

---

### 2.31 مسؤولية الاختبار (Testing Responsibility) — سياسة 2026-12-25 (`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`)

> **مصدر الحقيقة الوحيد:** `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` · **سياسة Git:** `docs/GOVERNANCE/GIT-BRANCH-WORKFLOW.md` · **سجلات الجودة التراكمية:** `docs/QUALITY/` · **التعلّم التراكمي الإلزامي قبل كل شريحة/ميزة:** `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md` (اقرأه وطبّق دروسه استباقيًا في كل شريحة وميزة جديدة، وأضف إليه كل عيب/ملاحظة جديدة بعد الاختبار اليدوي — ويبقى البيت الواحد لكل سلوك مشترك `RULE-N169`…`N172` ملزمًا).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N115 | **يُسمح فقط للوكيلَين المخوّلَين (`backend-architect` و`implement-agent`)** بكتابة وتعديل اختبارات الوحدة والتكامل في `SalesSystem/SalesSystem.Tests/**` ضمن نطاق المهمة (`Test Set`) وفي بيئة معزولة. `code-reviewer` و`mock-qa` قراءة فقط، و`ui-agent` بلا Shell حاليًا |
| RULE-N116 | **كل تسليم يؤثر على واجهة/سلوك مرئي ينتهي بملخص رؤوس أقلام + سؤال سريع (`L-14`)** («هل أعطيك الآن قائمة الاختبار اليدوي، أم لديك ملاحظة أو جزء معين تريد فحصه أو تعديله أولاً؟»)، ثم قائمة اختبار يدوي عربية (الشاشة · الخطوة · النتيجة المتوقعة) تغطي المسار السعيد + حالات الرفض + الأثر المالي/المخزني، وينفّذها المالك بنفسه |
| RULE-N116a | **مراجعة وتصفير ملف الأخطاء (`L-13`):** يُسجَّل كل استثناء **مرة واحدة فقط** في الطبقة التي تمسكه (`BLL` / `Direct*Service` / `Form` — `O-008`). عند إغلاق كل شريحة يُراجع ملف Serilog، تُصلَح أسباب أي أخطاء، ثم يُؤرشف/يُصفَّر قبل الشريحة التالية |
| RULE-N116b | **وكيل التخطيط المخصص (`.opencode/agents/planner.md`):** يُستخدم بدل وكيل التخطيط الافتراضي العام في OpenCode لإعداد خطط الشرائح المتتابعة برؤوس أقلام واضحة مع قراءة `SLICE-LESSONS-LEARNED.md` استباقيًا وسؤال اعتماد المالك قبل التنفيذ عبر `orchestrator` |
| RULE-N117 | **ممنوع تشغيل أو فتح تطبيق Windows Forms بأي وسيلة من أي وكيل.** يبني `orchestrator` الحل مرة واحدة (`dotnet build`)، ثم يشغّل الوكيل المخوّل (`backend-architect` / `implement-agent`) الاختبارات المستهدفة عبر `dotnet test --no-build` — ممنوع قاعدة الإنتاج، وMigrations للمالك وحده (`RULE-N216`) |
| RULE-N118 | يراجع `code-reviewer` جودة الاختبارات الآلية المطلوبة ونتائجها الموثقة **دون كتابتها أو تشغيلها**؛ ويجوز له الإبلاغ عن نقص تغطية مطلوبة في بطاقة المهمة |
| RULE-N119 | ملف تسليم يتطلب اختبارًا يدويًا ولا يحتوي قائمة اختبار يدوي يُعدّ ناقصاً ويُرفض |

---

### 2.32 قواعد نظافة الواجهة والتوثيق (UI Housekeeping)

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N120 | مصفوفة §2.20 وجدول §2.17 وحالات §9 تُحدَّث عند إغلاق كل شاشة/مرحلة — يُمنع بقاء «⬜ لم يبدأ» على ما هو منفّذ |
| RULE-N121 | شاشات `frm*Report` للقراءة فقط تُدار حصراً بـ `ReportUiStandardizer.ApplyForm` + `ReportNavigationHelper.Attach` + `IExportableReport`، وتُعفى من بنود لوحة المفاتيح الستة و`gbFilter` |
| RULE-N122 | كل كيان يرث `ActivatableEntity` جديد يجب أن يخرج بـ `ReactivateAsync` في الواجهة وBLL **وزر إعادة تنشيط في شاشته** — لا يُغلق الكيان دون الدورة كاملة |
| RULE-N123 | لا تبقى مراجع NuGet ميتة (مُعلنة وغير مستخدمة) — تُزال عند أول مساس بملف `.csproj` المعني |
| RULE-N124 | أسماء مجلدات الشاشات تُكتب `Forms` — أي مجلد مكتوب `Froms` يُصحَّح عند أول مساس بمحتواه |

---

### 2.33 سجل الأخطاء الشائعة في WinForms (WinForms Pitfall Register) — إلزامي

هذه أخطاء وقعت فعلاً في هذا المستودع وكلِّفت دورات مراجعة، ويجب فحصها قبل أي عمل تخطيط/ثيم — كل صف أدناه قاعدة مُلزمة لا نصيحة.

| RULE | الخطأ الشائع | القاعدة الملزمة | كيف يُكتشف |
|------|-------------|----------------|------------|
| RULE-N125 | **ترتيب الإرساء (Dock) بعد إضافة عنصر مراسٍ** — إعادة دفع أبٍ `Dock=Fill` إلى آخر مجموعة `Controls` بعد إضافة شريط `Dock=Bottom` تقلب ترتيب الإرساء فيغطي الشريط الصف السفلي (أخفى `btnClose` في 31 شاشة تقرير) | WinForms يُرسي الأبناء **من آخر المجموعة إلى أولها**؛ لا تُعِد ترتيب `Controls` لعنصر `Dock != None` — اترك الترتيب الطبيعي `[العنصر الأمامي(0) … العنصر المراسي المضاف(آخر)]` ويُرسى الشريط أولاً ثم يتقلّص الأب الممتد فوقه | افتح الشاشة وتحقق أن عناصر الصف السفلي (`pnlFooter`/`btnClose`) ظاهرة فوق أي شريط مثبّت |
| RULE-N126 | **`Anchor` يُحسب نسبةً إلى الأب** — نقل عنصر إلى حاوية جديدة مع إبقاء `Anchor` القديم يُعيد تموضعه عشوائياً | كل Reparent يبدأ بـ`control.Anchor = AnchorStyles.Top \| AnchorStyles.Left` (أو `Dock = Fill` للشبكات) قبل `destination.Controls.Add(control)` | ابحث عن `Controls.Add(` على عنصر منقول وتأكد أن `Anchor` أُلغي |
| RULE-N127 | **ترتيب التدفّق في `FlowLayoutPanel` بـRTL** — أول عنصر يُضاف يُرسم في أقصى اليمين؛ وفرز عناصر مطلقة الموضع بـ`Top` فقط يضع العنوان على يسار حقله بدل يمينه (فوارق 4–9 بكسل بين عنوان المصمّم وحقله) | رتّب عناصر التصفية بترتيب **بصري**: تجميع الصفوف بسماحية رأسية ≥ 12 بكسل ثم `Left` تنازلياً داخل كل صف، وأضف العنوان قبل حقله | افتح تقريراً متعدد الفلاتر وتحقق أن كل عنوان ملتصق بحقله من اليمين |
| RULE-N128 | **مرجع إلى ثابت Helper داخل `InitializeComponent`** — المصمّم لا يستوفي التعبير فيُعيد كتابته لوناً حرفياً (`Color.FromArgb`) عند أول تعديل، فيعود تكرار قيم الثيم | ملفات `*.Designer.cs` لا تُشير إلى أي عضو في `Helpers/` — الألوان تُطبَّق وقت التشغيل من الـHelper (`RULE-N54`/`RULE-N112`) | `Select-String -Path *.Designer.cs -Pattern "GreenThemeHelper\|ThemeHelper"` = 0 |
| RULE-N129 | **إعادة تلوين الطبقات الشفافة** — مشي الثيم يعيد رسم `Panel` شفاف (`BackColor.A < 255`) فيصبح معتماً ويغطي المحتوى (لوحة «جارٍ التحميل») | أي عنصر `BackColor.A < 255` لا يُعاد تلوينه إطلاقاً؛ الطبقات الشفافة تُترك كما هي | افتح شاشة أثناء التحميل وتحقق أن الطبقة شفافة فوق المحتوى |
| RULE-N130 | **عنصر معلن وغير مضاف** — حقل مُعرَّف ومُهيَّأ في المصمّم لكن `Controls.Add(x)` مفقود (مثل `label1` في `frmAccountStatementReport`) فيبدو الكود سليماً ويضيع العنصر | أي عنصر جديد يُتحقَّق بوجود سطر `Controls.Add` له، لا بالاكتفاء بتعريف الحقل؛ والعناصر الميتة تُزال عند أول مساس بالملف | `grep "Controls.Add("` مقابل قائمة الحقول في نفس `InitializeComponent` |
| RULE-N131 | **إغلاق Lambda خاطئ** — إنهاء اشتراك حدث بـ`});` بدل `};` يكسر البناء (`CS1002`/`CS1513`) | `+= (s, e) => { … };` — القوس الزائد ممنوع ما لم تُفتح مجموعة صريحة (`Action(( ) => …)`) | `dotnet build` = 0 أخطاء قبل أي تقرير تسليم |
| RULE-N132 | **فتح تقرير بـ`ShowDialog` ثم إغلاق الشاشة الحالية** — خطأ وقع فعلاً في `ReportNavigationHelper`: الضغط على زر تقرير كان يستبدل الشاشة ويغلقها بعد إغلاق الهدف، بخلاف `frmMain` الذي يفتح التقارير كنماذج فرعية MDI غير نمطية | أي فتح لنموذج من داخل نموذج آخر يمرّ عبر **`clsGlobal._OpenForm`** (نمط البيت الواحد) — لا `ShowDialog` ولا `Show()` مخصّص ولا إغلاق للنموذج الحالي؛ الاستثناء الوحيد: شاشات الإدخال النمطية بند `RULE-N09` | ابحث في الشاشة عن `ShowDialog\|\.Close()` بعد فتح نموذج، وقارن سلوك الزر بسلوك نفس التقرير من `frmMain` |
| RULE-N133 | **التحقق من التكرار بعد إنشاء نسخة جديدة** — فحص `Application.OpenForms` بعد `GetService` يعني أن النسخة المُنشأة حديثاً تُهمَل وتتسرّب | افحص وجود نافذة مفتوحة بالاسم **قبل** إنشاء/حلّ النسخة (`ServiceProvider.GetService`)، ثم فعّلها؛ وإن لم توجد → أنشئ وافتح عبر `_OpenForm` | اقرأ ترتيب السطور: `GetService` يجب أن يكون **بعد** حلقة `Application.OpenForms` |
| RULE-N134 | **مصمّم الشاشة لا يُظهر ألوان وقت التشغيل** — التنسيق كله يُطبَّق وقت التشغيل من `GreenThemeHelper`، فيُفتح النموذج في مصمّم Visual Studio أبيض/رمادياً بينما التطبيق أخضر، فيظن المطوّر أن الشاشة بلا ثيم | كل لون يطبّقه وقت التشغيل على عنصر موجود في المصمّم **يُعلَن أيضاً بقيمة حرفية في `*.Designer.cs` مطابقة تماماً لثابت `GreenThemeHelper`** (نفس أرقام `Color.FromArgb`) — فيتساوى المصمّم والتشغيل؛ وممنوع استدعاء أي عضو من `Helpers/` داخل المصمّم (`RULE-N128` يبقى سارياً)؛ وأي اختلاف بين القيمة الحرفية وثابت الـHelper يُعدّ عيباً يُصحَّح لصالح الثابت؛ والعناصر التي تُبنى وقت التشغيل فقط (`pnlReportRoot` وشل التقارير · طبقة التحميل الشفافة) لا تُمثَّل في المصمّم وهذا مقبول **بشرط ألا تكون عناصر دائمة**: كل زر/شريط/حقل دائم يُعلَن في المصمّم (`RULE-N145`) — وسريانها **على مستوى النظام كله**: كل `frm*` وكل `ctrl*` UserControl في `SalesSystem.Desktop` (شاشات الإدخال والقوائم والتقارير ولوحات التحكم والنوافذ الحوارية) — لا استثناء ولا «مرحلة تجريبية»؛ وأي شاشة تُنشأ أو تُعدَّل تخرج وفي مصمّمها نفس ألوان وقت تشغيلها، وإلا فهي غير مكتملة (RULE-N55) | افتح النموذج في مصمّم VS وقارنه بالتشغيل: شريط العنوان والشبكة والأزرار والتسميات يجب أن تكون بنفس الأخضر؛ و`grep Color.FromArgb` في المصمّم يجب أن يطابق قيم `GreenThemeHelper` |
| RULE-N139 | **الثيم يمحو ألوان المصمّم — الشاشة تصبح رمادية وقت التشغيل** — `GreenThemeHelper.Apply` كان يفرض `BarBackground`/`GroupBackground` على **كل** `Panel`/`GroupBox`، فتُفقد الخلفية الخضراء الموروثة من النموذج ويظهر المحرر والتصفية والشبكة والملخّص بدرجات رمادية باهتة، بينما المصمّم (Ambient) يبدو أخضر أنيقاً | **وقت التشغيل يلتزم حرفياً بألوان المصمّم:** الحاوية التي لم يضبط المصمّم لها خلفية (Ambient) **تُترك** فترث لون الأب؛ والحاوية التي لوّنها المصمّم بلون خاص **تُترك** بلونها؛ والتلوين التلقائي مقصور على الألوان المعلنة من لوحة الثيم (`RULE-N51a`). وأي فرق بين المصمّم والتشغيل في أي سطح = عيب يُصلَح **لصالح المصمّم** لا لصالح الـHelper. ويُمنع «إصلاح» الفرق بتغميق المصمّم — القاعدة: المصمّم هو المرجع البصري | افتح الشاشة وقارنها بالمصمّم على مستوى **كل سطح** لا شريط العنوان فقط: النموذج · لوحات الإدخال · صناديق المجموعة · شريط الأدوات · صندوق التصفية · شريط الملخص · شبكة البيانات (رؤوس/خلايا/تحديد) · الأزرار · التسميات |
| RULE-N145 | **عنصر يُبنى وقت التشغيل فقط لا يظهر في المصمّم («غير واضح» في المصمّم)** — `FilterPanelHelper` كان يُنشئ زر «إخفاء/إظهار التصفية» (`btnToggleFilters`) **وقت التشغيل فقط**، فلا وجود له في `*.Designer.cs`: لوحة التصفية تظهر في المصمّم بلا زرها، وأي تعديل لاحق في المصمّم يُعيد ترتيب/يمحو الزر من التخطيط، ويظن المطوّر أن الشاشة ناقصة أو أن التصفية لا تُطوى | **كل عنصر دائم في الشاشة يُعلَن في `*.Designer.cs`** (زر · شريط · حقل · تسمية) بقيم حرفية مطابقة لِما يُطبَّق وقت التشغيل (`RULE-N134`)، **وممنوع إنشاء عنصر دائم من داخل Helper**. أدوات الـHelpers **تتبنّى** العنصر المعلَن بالاسم (`FindControl`) وتُوصِّل سلوكه فقط (نقرة · اختصار · تلميح · حالة محفوظة)، وإنشاء عنصر وقت التشغيل يبقى **بديلاً احتياطياً** للشاشات التي لم تُرحَّل بعد. وعليه `FilterPanelHelper.Attach` يوصِّل زر `btnToggleFilters` المعلَن في المصمّم ولا يتخطّاه | افتح النموذج في مصمّم VS وعدّ العناصر: كل زر/شريط تراه وقت التشغيل يجب أن تراه في المصمّم بنفس اللون والموضع؛ و`grep "new Button\|new Label\|new Panel\|new CheckBox"` داخل `Helpers/` مقابل وجود العنصر بنفس الاسم في `*.Designer.cs` للشاشة المعنية |
| RULE-N146 | أزرار فتح التقارير لا تظهر في المصمّم — شريط تنقل التقارير (`pnlReportNav` · `lblNavCaption` «تقارير هذه المجموعة:» · `flpReportNav` · `btnNavAllReports` «كل التقارير ▾») يُبنى **وقت التشغيل فقط** في `ReportNavigationHelper`، فيفتح المطوّر `*.Designer.cs` لتقرير فلا يرى شريطاً ولا أزراراً ولا يستطيع ضبط موضعها أو التحقق منها | شريط التنقل يُعلَن في المصمّم: `pnlReportNav` (`Dock = Bottom` · ارتفاع 58 · `BarBackground`) بداخله `lblNavCaption` («تقارير هذه المجموعة:» · `Tahoma 9 Bold` · `TextStrong`) و`flpReportNav` (`Dock = Fill`) و`btnNavAllReports` («كل التقارير ▾» · `GroupBackground` · `UseVisualStyleBackColor = false`)، و`ReportNavigationHelper` **يتبنّى** هذه العناصر بالاسم ويُنشئ **أزرار التصنيفات فقط** وقت التشغيل (`RULE-N145`) — وممنوع أن يظهر شريط التنقل لأول مرة عند التشغيل | افتح أي `frm*Report` في مصمّم VS: يجب أن ترى شريط التنقل وأزراره أسفل الشاشة فوق زر «إغلاق»؛ و`grep "new Panel\|new Button\|new Label" Helpers/ReportNavigationHelper.cs` = 0 لعناصر الشريط الدائمة |
| RULE-N179 | **قراءة خلية بالاسم المنطقي ترمي فيسقط تحميل الشاشة** — `row.Cells["IsActive"]` / `Cells["Id"]` / `Cells["Name"]` رمت `ArgumentException: Column named IsActive cannot be found` داخل `frmCashBoxMaster._ApplyRowColoring()` فأظهرت الشاشة «فشل تحميل البيانات» (سجل 2026-11-15)، لأن فهرس `DataGridViewCellCollection` النصي يطابق **`Name`** العمود لا `DataPropertyName` — والمصمّمات ذات `AutoGenerateColumns = false` تسمّي الأعمدة `colIsActive` | **ممنوع `Cells["<اسم حقل منطقي>"]` في أي شاشة:** القراءة عبر `GridRowHelper` فقط (`Cell` · `GetBool` · `TryGetInt`) والتلوين عبر `GridRowHelper.ApplyInactiveRowStyle` — وتُعاد وراثة نمط السطر (`Color.Empty` / `Font = null`) قبل الحكم، فلا يبقى لون سطر بعد إعادة تنشيطه | `Select-String -Path Screens/**/*.cs -Pattern 'Cells\["'` = صفر باسم حقل بيانات (المتبقي أسماء أعمدة مصمَّمة مثل `colNameAr`/`ColType` أو فهارس رقمية) · صفر `Color.MistyRose`/`Color.DarkRed`/`LemonChiffon` في الماسترات |
| RULE-N193 | **`AcceptButton` يبتلع `Enter` قبل وصوله إلى `KeyDown`** — أثبت مصدر الإطار (2026-11-16) أن `Control.PreProcessControlMessageInternal` يرفع `PreviewKeyDown` أولاً، ثم `PreProcessMessage` ينادي `ProcessDialogKey`، و`Form.ProcessDialogKey` عند `Enter` ينفّذ `PerformClick` على الزر الافتراضي ويعيد `true` **قبل** أن يُرفع `KeyDown`؛ و`TextBoxBase.IsInputKey` لا يعيد `true` لـ`Enter` قط. فالنتيجة: في كل شاشة تضبط `AcceptButton` كان `Enter` داخل أي حقل **ينقر زر الوضع** ولا يُنفَّذ أي معالج `KeyDown` للحقل — وهذا سبب عيب `RULE-N147`/`RULE-N153` | **أي معالجة لـ`Enter` داخل حقل يجب أن تُعلِنه مفتاح إدخال** في `PreviewKeyDown` (`e.IsInputKey = true`) — على الحقل **وعلى أبنائه الداخلية** للعناصر المركّبة (`NumericUpDown` يضع التركيز في `_upDownEdit` فيُرفع `PreviewKeyDown` هناك لا على الأب) — قبل الاعتماد على `KeyDown` — والبديل الخاطئ تفريغ `AcceptButton` (يفقد الزر مظهره الافتراضي). والحل الوحيد المسموح هو البيت الواحد: `KeyboardHelper.WireEnterAsTab(scope, primaryButton)` | `grep "PreviewKeyDown" Helpers/KeyboardHelper.cs` ≥ 1 · وأي شاشة تريد `Enter` داخل حقل يجب أن تمرّ عبر الواجهة ثنائية الوسيط — والعدد المقيس 2026-11-16: **40 شاشة تضبط `AcceptButton`** (59 موضع إسناد) و**58 موضع استدعاء أحادي الوسيط** = الكتلة المتأثرة التي تنتظر التعميم بعد شهادة الشاشة التجريبية |

> **قرار المالك (2026-11-13): «ما يظهر في المصمّم هو ما يظهر وقت التشغيل» (`runtime == design time`) — قاعدة قائمة على مستوى النظام كله:** تشمل **كل** شاشات `SalesSystem.Desktop` (`frm*` و`ctrl*`)، وهي **شرط قبول دائم** في §2.21 بند 29، لا تجربة محدودة بشاشة واحدة. الشاشة النموذج المرجعي المنفَّذ: `frmAccountStatementReport` — وبقية الشاشات تُطابق عند أول مساس بها.

**قاعدة التسليم:** لا يُسلَّم عمل تخطيط/ثيم قبل تشغيل فحص البناء (RULE-N131) وفحص واحد على الأقل للبنود N125–N130 في الشاشة المتأثرة، ويُذكر البند المختبَر في تقرير التسليم.

---

### 2.34 معيار ترتيب وتجميع أجزاء الشاشة (Layout Order & Grouping Standard) — إلزامي

ترتيب وتجميع أجزاء الشاشة كما في الشاشة المرجعية `frmAddUpdateSalesInvoice` هو المعيار الملزم لكل شاشة في النظام كله، للحصول على نفس تجربة الاستخدام في كل مكان.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N135 | الترتيب الرأسي الثابت: العنوان ← أوامر الشاشة ← معايير البحث/التصفية ← المحتوى الرئيسي ← الإجماليات/الملخص ← شريط الأسفل — لا يُقدَّم بند على بند ولا تُضاف كتلة بينها. |
| RULE-N136 | كل كتلة في البنود 2–5 داخل `GroupBox` بعنوان عربي قصير: «أوامر التقرير» · «بحث وتصفية» · «بيانات التقرير» · «الإجماليات» (والمكافئات في شاشات الإدخال: «أوامر الفاتورة» · «بيانات …» · «الأصناف» · «الإجماليات») — والعنوان/الألوان من `GreenThemeHelper` (`TextStrong` + `GroupBackground`) وخط `Tahoma 10 Bold`. |
| RULE-N137 | ممنوع: صندوق داخل صندوق، صندوق فارغ، كتلة بلا صندوق (عدا شريط العنوان وشريط الأسفل)، أو ترتيب مختلف بين شاشتين لنفس النوع. |
| RULE-N138 | السريان على مستوى النظام كله: كل `frm*` و`ctrl*` (إدخال · قوائم · تقارير · لوحات تحكم · حوارات)؛ الشاشة الجديدة تخرج ملتزمة، والقائمة تُطبَّق عند أول مساس بها؛ والمخالفة = شاشة غير مكتملة (`RULE-N55`). |

> **الشاشة المرجعية:** frmAddUpdateSalesInvoice (‏gbToolbar · gbInvoiceInfo · gbEntry · gbItems · gbTotals) — والقياس بالتجربة اليدوية: افتح الشاشة وتحقق من الصندوق والعنوان لكل كتلة ومن الترتيب أعلاه.

> **حالة التعميم (مقيسة 2026-11-16 ثم 2026-11-20 — `RULE-N120`):** **229** صندوق مجموعة في **74** مصمّماً من **85** `frm*` · **11** بلا صندوق (5 نوافذ طباعة · `frmMain` · `frmDashboard` · `frmCalculator` · `frmFindCustomer` · `frmShowCustomerCard` · `frmCustomerStatement`) · التقارير الـ**26** تُوحَّد بأربعة صناديق عبر `ReportUiStandardizer` (`RULE-N121`).
> **`F-006` (2026-11-20):** شاشات الفواتير الخمس (قوائم البيع/الشراء/المرتجعات + منتقيا فاتورتي البيع والشراء) خرجت مُجمَّعة على المرجع — 21 صندوقاً جديداً · **0** تغيير في `.cs`/`.resx` · بناء **0 Errors** · بانتظار شهادة المالك البصرية قبل المرحلة 2 (بقية الوحدات).
> **قياس يُصحّح البروتوكول:** كروم `GroupBox` (Padding `(6,4,6,4)` + عنوان `Tahoma 10 Bold`) يحجز **25–34** بكسل لا 22 ⇒ ارتفاع الصندوق = ارتفاع المحتوى المرئي المطلوب + الكروم، ويُحسب من المحتوى المتاح داخل النموذج لا من ارتفاع اللوحة القديمة؛ وإلا نزلت الشبكة تحت الحد المقروء (`F-006/D-07`).

---

### 2.35 معيار تطابق ألوان وقت التشغيل مع المصمّم (Runtime == Design Colours) — إلزامي

قرار المالك: المظهر المصمّم هو الهدف — تعرض الشاشة وقت التشغيل شكلها المصمّم بالضبط ولا تظهر رمادية أبداً.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N140 | ألوان وقت التشغيل = ألوان المصمّم حرفياً: كل لون مؤلَّف في `*.Designer.cs` (`Form.BackColor` · الصناديق · الألواح · التسميات · الأزرار · حقول الإدخال · الشبكة) يظهر في التشغيل بنفس القيمة؛ وأي اختلاف بينهما عيب يُصحَّح لصالح المصمّم (`RULE-N134` تسري في الاتجاهين). |
| RULE-N141 | ممنوع الظهور الرمادي: لا يُترك أي عنصر على `SystemColors.Control` أو `Control.DefaultBackColor` أو `BackColor` غير معلن، ولا `UseVisualStyleBackColor = true`/`FlatStyle = System` على أزرار وحقول داخل شاشة ثيمها أخضر — الشاشة التي تظهر رمادية في التشغيل شاشة غير مكتملة (`RULE-N55`). |
| RULE-N142 | لا يُعيد أي Helper كتابة لون مؤلَّف بقيمة أخرى: `GreenThemeHelper.Apply`/`Walk`/`ApplyGrid` تطبّق ثوابت الثيم على العناصر **غير المؤلَّفة** فقط، وتحترم القيمة الحرفية الموجودة في المصمّم؛ والقيم حصراً من `GreenThemeHelper` (ممنوع لون جديد) — وأي تعارض يُحسم لصالح المصمّم ثم يُوحَّد في الـHelper. |
| RULE-N143 | حقول الإدخال موحّدة: `ComboBox`/`TextBox`/`NumericUpDown`/`DateTimePicker` بخلفية `Color.White` وخط `Tahoma` في المصمّم وفي التشغيل معاً — كما في الشاشة المرجعية `frmCRUDCProductMaster` (`cmbCategory`/`cmbMainUnit`). — ✅ محقَّق في التقارير الـ31 (2026-11-13): **47/47** حقل إدخال أبيض + `Tahoma`، بصفر استثناء (فحص `grep` على `*.Designer.cs`) |
| RULE-N144 | الشاشة المرجعية للألوان هي `frmCRUDCProductMaster` وملف مصمّمها: أي شاشة تُنشأ أو تُعدَّل تُطابق ألوانها ألوان هذه الشاشة حرفياً (الشريط الأخضر · الألواح · الصناديق · الأزرار السبعة · الحقول البيضاء · الشبكة الخضراء)، والمخالفة تُرفض في المراجعة. |

> **التحقق:** افتح الشاشة في مصمّم VS وصوّرها، ثم شغّلها وصوّرها — يجب أن تتطابق الصورتان لوناً وتخطيطاً؛ وأي فرق (خصوصاً الرمادي) عيب، لا اختيار تصميمي.

---

### 2.36 معيار وضع الإدخال (Entry Mode Standard) — إلزامي لشاشات `frm*Master`

شاشة الدليل المدمجة تفتح في **وضع عرض** لا في وضع إدخال: الحقول معطّلة حتى يطلب المستخدم الإضافة أو يختار سجلاً. الشاشة المرجعية: `frmCRUDCProductMaster`.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N149 | الشاشة تبدأ في **وضع العرض** (`Browsing`): كل حقول الإدخال **معطّلة**، والمفعّل فقط «جديد/تحديث/خروج»، و`lblMode` = «وضع العرض» — لا حقول مفتوحة بلا سبب عند فتح الشاشة |
| RULE-N150 | آلة حالة **واحدة** `EntryMode { Browsing, Adding, Editing }` + دالة مركزية `_ApplyModeState()` تُستدعى بعد **كل** انتقال (تحميل · جديد · اختيار سطر · حفظ · حذف · إعادة تنشيط · تحديث · Esc) — وممنوع تعيين `btn*.Enabled` أو `input.Enabled` متفرقاً داخل المعالجات |
| RULE-N151 | «جديد»/`F2` ⇒ `Adding` (تفريغ + تفعيل + «إضافة … جديد») · اختيار سطر ⇒ `Editing` (تعبئة + تفعيل + «تعديل …: <الاسم>») · وبعد الحفظ/الحذف/إعادة التنشيط **تحديث تلقائي** للشبكة والمحرر والشريط مع إبقاء السطر المحدد (بلا إعادة فتح الشاشة) |
| RULE-N152 | الأزرار المعطّلة تُرسم بـ `WireButtonDisabledVisual` (رمادية بنص باهت) وليس `Enabled = false` فقط، و`Enter`/`AcceptButton` يتبعان الوضع (`RULE-N147`)، ومظهر التعطيل موحّد كالأزرار المعطّلة (`RULE-N154`) |

> **قاعدة:** أي `frm*Master` لا تلتزم بـ§2.36 تُعدّ غير مكتملة (`RULE-N55`)، وتُنفَّذ شاشة بشاشة — وكيل واحد لكل شاشة. ✅ **مكتمل 10/10 ماسترات (2026-11-14)**.

---

### 2.37 Agent Orchestration & Task Partitioning — mandatory

The **Orchestrator** is the only agent that partitions work; an agent never delegates to another agent. This section is the **partitioning law**. The operative playbook — brief templates per agent, quality gates, the two-stage mock-first gate, the scenario map, the commit protocol, the anti-patterns — lives in `docs/prompts/ORCHESTRATOR.md` and is written in English for best agent comprehension.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N155 | **The unit of delegation is a slice — never a file, never "all screens":** **execution level S0–S3 is decided first** per `RULE-N218` (§2.43); S0/S1 do not require an S/M/L classification or a task file unless a `RULE-N219` criterion applies. For S2/S3 delegated slices, every slice is sized **S/M/L** (table below) *before* delegation, and the **number of agents is decided by the size**, not by convenience. A delegated delivery without a written size classification is incomplete |
| RULE-N156 | **Heavy work ⇒ one agent per screen (no exception):** rebuilding a screen · an `EntryMode` state machine · converting to a Master screen · a UX wave — each screen is its own slice owned by one agent that reads its designer + code-behind in full. Never put two heavy screens in one agent even if they look similar, and never split one screen across two agents (designer + code-behind are a single contract) |
| RULE-N157 | **Small-fix batches (S-Batches):** an identical touch on many screens ⇒ **one agent per batch**, max **8 files (up to 4 screens × their two files)**; the batch must be **literally identical in pattern** and its files listed in a **closed list**. Any file that needs judgement (behaviour · money · grid · contract) leaves the batch and gets its own agent. "Inspect the screens and fix them" is forbidden |
| RULE-N158 | **One owner per file:** a file belongs to exactly one agent per wave; parallelism is allowed only across **fully disjoint** file sets. Shared files (`Program.cs` · `appsettings.json` · any `.csproj` · `SalesSystem.slnx` · `AGENTS.md` · `docs/**`) have **one named owner** in the brief; everyone else reports the need and does not edit (`RULE-N114`) |
| RULE-N159 | **Waves and builds:** max **4 agents per wave**; agents **never build and never run** — the Orchestrator runs `dotnet build` after every wave. Inside **Stage B** a slice is built in **DB → BLL → Desktop** order (never build a layer before the contract of the layer beneath it); **Stage A is UI-first** by `RULE-N165`. **تعديل (2026-12-27 — `RULE-N265` · §2.56):** الوكيل المنفِّذ المخوَّل (`implement-agent` · `ui-agent`) يملك `shell` لـ`dotnet build *` و`dotnet test *` — **يبني ما كتبه هو فقط** بعد تعديله ويُصلح أخطاء ترجمته داخل قائمته المغلقة حتى 0 Errors، والمدير لا يبني. **تعديل (2026-12-27 — قرار المالك: «نشتغل بشكل المهام: بدل ما تكون متتالية تكون متوازية إذا مش متعارضة — نظام العمل الجديد»):** الموجات **المستقلة ملفّياً داخل الشريحة نفسها** تُنفَّذ **متوازية** لا متتابعة — بشرط: (1) لا تقاطع ملفات (`RULE-N158`) · (2) ≤ 4 وكلاء متوازين (سقف هذه القاعدة) · (3) **`-p:ArtifactsPath` منفصل لكل وكيل** (`…\ss-artifacts-<agent>`) فلا يصطدم بناءٌ ببناء · (4) قائمة محظورة بأسماء ملفات الوكيل الآخر في بريف كل وكيل · (5) الموجات المعتمدة على مخرجات غيرها (الاختبارات الآلية · التوثيق · الاعتماد) تبقى بعد اكتمال ما تعتمد عليه · (6) كل وكيل يبني بنفسه ويبلغ 0 Errors (`RULE-N265`) والمدير يتحقق من `git status --short` بعد كل تقرير · (7) أي توسيع نطاق ⇒ سؤال سريع (`RULE-N229`) ولا يُبرَّر بالتوازي · (8) الكومِت واحد في الإغلاق بعد اعتماد المالك (`RULE-N233`). والمدير يستقبل التقارير كما تصل ولا ينتظر الترتيب. **أول تطبيق مقيس (G8 — 2026-12-27):** الموجة 3 والموجة 4 بمجلدي مؤثرات منفصلين وقوائم محظورة متبادلة. **تعديل (قرار المالك 2026-12-28 — نصّه: «يمكنك إطلاق الموجات للمهمة الحالية أو الشريحة الحالية بشكل متوازي إذا كان ما فيش تعارض بينهم. الذي فيها تعارض تأجلها»):** يُطلق الـOrchestrator موجات المهمة/الشريحة الجارية **بالتوازي كلما لم يوجد تعارض بينها**؛ و**ما فيه تعارض يُؤجَّل** ويُرتَّب بعد ما يتعارض معه (معيار التعارض: تقاطع الملفات `RULE-N158` · اعتمادية طبقة · تعديل نفس العقد). **التفصيل:** `docs/team/DIRECTION-PROTOCOL.md` § «العمل المتوازي داخل الشريحة». **تعديل (قرار المالك 2026-12-28):** يُبقي الـOrchestrator الوكلاء **مشغولين بالتوازي دائماً** ما دامت الملفات غير متعارضة؛ و**سقف «أربعة وكلاء في الموجة» لا يبقى حداً صارماً عند عدم التعارض** — يجوز تشغيل **أكثر من أربعة وكلاء متوازين حسب القدرة** إذا كانت مجموعات الملفات منفصلة تماماً (`RULE-N158`) وبقيت الشروط القائمة (مجلد مؤثرات منفصل لكل وكيل · قائمة محظورة · كل وكيل يبني بنفسه · المتعارض يُؤجَّل)؛ و**المدير مسؤول عن إدارة العملية كاملةً** — التوزيع والتنسيق والتحقق والمراجعة. **تعديل (2026-12-28 — `RULE-N270` · §2.56):** أُلغي البناء الذاتي لكل وكيل؛ **البناء مركزي متسلسل واحد** بعد استلام كل تقارير الموجة — انظر `RULE-N270`. |
| RULE-N160 | **Mandatory brief template for S2/S3 delegated slices (all fields, no exception):** Goal (one sentence) · **Stage** (A = mock/UI & UX QA · B = real — and a Stage B brief quotes the owner's approval with its date) · In scope (explicit paths) · **Out of scope** (what must not be touched, by name) · Contract (names/signatures) · Definition of done (verifiable output) · **Mock parity** (Stage A: the refusals the mock must enforce) · Validation ("do not build — the Orchestrator builds · no tests") · Report back + an **Arabic manual-test checklist** at the end. **S1** one-specialist work uses the compact brief (Goal · In scope · Out of scope · Done when · Validation · Report back) per `RULE-N220`; **S0** needs no brief (`RULE-N218`) |
| RULE-N161 | **Failure and escalation:** an agent failing twice on the same file ⇒ the Orchestrator stops, splits smaller, or does it itself; an agent touching a file outside its scope ⇒ **its diff is rejected** and the brief is reissued with tighter bounds; a request needing more than 3 new abstractions ⇒ stop and escalate to the owner (`RULE-N113`) |
| RULE-N162 | **Commit gates scale by level and risk (`RULE-N218`/`RULE-N219`):** owner approval for `git add`, commit and push is **always** required (existing Git rule), no agent commits or pushes on its own. **S0/S1:** inspect the diff, build if product code changed, zero out-of-scope files, and a record only if one exists; independent review only if sensitive. **S2/S3 or sensitive — all gates apply:** (1) the **stage gate is honoured** — no Stage B file (BLL · DTO beyond the contract · EF · migration · `Direct*Service`) is committed before the owner's recorded approval (`RULE-N166`) (2) a green build with **0 Errors** (3) **one code review** of the finished slice — not of every file (4) zero out-of-scope files in `git status` (5) `AGENTS.md` updated (§2.20 · §2.37 · §9) when a status changes (`RULE-N120`) (6) an Arabic manual-test checklist in the delivery (`RULE-N119`) (7) a clean tree and `local == origin` after the push |
| RULE-N163 | **The scenario map is binding:** the ready-made partition decision for every recurring scenario (one screen · N screens · a full slice · red build · review · printing · report · docs) lives in `docs/prompts/ORCHESTRATOR.md` §9 — read it before partitioning, and never invent a new split when a matching scenario exists |
| RULE-N164 | **The Orchestrator playbook is an operative reference:** `docs/prompts/ORCHESTRATOR.md` (S/M/L sizing · partition algorithm · file ownership · brief templates · waves · quality gates · scenario map · commit protocol · report shape · anti-patterns) is read first by any agent taking the Orchestrator role, and is updated in the same wave as any change to this section. The role is **registered as the `orchestrator` agent** in `.opencode/agents/orchestrator.md` (`mode: primary` · its prompt embeds this law and points to that file · `edit` is denied everywhere except `AGENTS.md` / `docs/**` / `opencode.json`, and `dotnet test` is denied) |
| RULE-N165 | **Mock-first delivery order — every new screen or feature with a data path is proven in a mock sandbox *before* the production code is touched, and delivered in two stages. Stage A is the owner's UI & UX QA round.** **Stage A (mock · UI & UX QA):** `frm*` + designer + the contract `I<Entity>DesktopService` + `Mock<Entity>DesktopService` + in-memory `MockData` seeds, `UseMockData = true`, build **0 Errors**, then handed to the owner to click through on his machine. Stage A **never** writes `SalesSystem.Business/**`, `SalesSystem.DataAccess/**`, `SalesSystem.Models/**`, `Services/Direct/**`, a migration, or any real save path. **Stage B (real):** entity/config/migration → BLL → `Direct<Entity>Service` → real DB save → DI swap, in that order (`RULE-N159`). The point is to **protect the working production code**: the feature is designed, rejected and reworked in the mock sandbox first, so the real files are edited once, reviewed once and broken never |
| RULE-N166 | **Owner approval gate — Stage B starts only on an explicit written approval.** After reviewing Stage A the owner must say it plainly (e.g. «موافق على الباك-إند» / "approved — start the backend"); silence, a bug-fix request, a review of another slice, or a general "looks fine" is **not** approval. The approval (**date + the owner's exact wording**) is recorded in the delivery report *before* the first Stage B file is written, and any behaviour change to Stage A afterwards requires **re-approval**. An agent whose brief carries no recorded approval must refuse Stage B and report back (`RULE-N161`) |
| RULE-N167 | **Mock parity — the mock must behave like the future backend.** `Mock<Entity>DesktopService` mirrors the exact final contract and enforces the refusals the BLL will enforce (required fields · duplicates · quantity 0 · paid > total · editing a `Posted` invoice · negative stock · missing permissions-equivalent checks) returning Arabic `Result.Failure` messages, and its seeds cover the happy path, the rejection path and the money/stock effect. A stub that always returns success is **rejected in review** — it makes the owner's manual checklist meaningless (`RULE-N116`) |
| RULE-N168 | **Never ship a broken mode.** Stage A registers only `Mock*` and leaves `UseMockData = true`; Stage B adds `Direct*` and keeps **both** branches registered (`RULE-N10`). No commit may leave `UseMockData = false` pointing at a missing or empty real path, and the real-mode branch is verified only in Stage B's checklist |

**Why the stage gate exists:** the owner tests the **feature itself** — UI & UX on his own machine with mock data — **before any production file is touched**. The current working code, schema and database are never at risk while the feature is still being shaped: a rejected Stage A costs a mock edit, not a rollback, a migration or a half-broken build. Result: **fewer edits to real files, one review instead of many, fewer errors, and a safe place to try new features.**

**Size classification and agent count (read before every delegation):**

| Size | Definition | Mandatory split | Repo example |
|---|---|---|---|
| **S — small patch** | ≤ 8 files · **identical** edit · no logic, no money | one batch, one agent (up to 4 screens) | add `WireModeEnter` to a screen · fix a `using` · a button outside `Padding` |
| **M — medium change** | one screen (designer + code-behind) with no contract change · or two files in one layer | one agent per screen (+ one service agent if the contract changes) | new button + handler + designer block + state machine · fix `gbFilter` geometry |
| **L — full screen / slice** | rebuild a screen · or a full service slice (Entity + Config + Migration + DTO + BLL + Direct + Mock + UI) | **one agent per screen**, sequential across layers · **Stage A (mock) first, Stage B only after approval** (`RULE-N165`/`N166`) | a new `frm*Master` · an entity reactivation cycle · a new report · `ctrlDashboard` |

**Forbidden delegation patterns (rejected in review):** two agents on one screen · two agents on `Program.cs` · an agent that builds, runs the app, or writes automated tests · an agent editing `AGENTS.md` or `docs/**` · a brief without an out-of-scope list · a brief without a closed file list · "fix all screens" · fixing a layer defect inside another layer (route it to the file owner) · **writing BLL/EF/migration/`Direct*Service` for a slice whose Stage A has not been approved** (`RULE-N166`) · **a Stage B brief that does not quote the owner's approval verbatim with its date** · **declaring a module reviewable without mock coverage** (`RULE-N173`) · **handing a Stage A screen to the owner without the `mock-qa` verdict `مؤهل للمراجعة`** (`RULE-N175`) · **"fixing" a mock gap by pointing the mock branch at a `Direct*` service** (`RULE-N176`) · **touching any module's backend (`Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` · migrations · seeders) while its `docs/MOCK-COVERAGE.md` verdict is not `مؤهل للمراجعة` or its written owner approval is missing** (`RULE-N177`) · **starting work on a `غير مؤهل — فجوة تغطية` module instead of routing it to close its coverage gap first** (`RULE-N178`) · **propagating any shared behaviour/pattern/fix to a second screen before its pilot screen is certified 100%** (`RULE-N184`…`RULE-N187`) — a "pilot + rollout" wave in one breath is rejected, and a pilot with a known open defect is not certified · **إضافة أي شاشة/جدول/خدمة محاسبية إلى V1** (V3 decision 2026-11-17).

---

### 2.38 معيار تغذية الحقل المطلوب (Required Field Feedback) — إلزامي

**قرار المالك (2026-11-16):** يجب أن يفهم المستخدم **في اللحظة نفسها** أن الحقل به خطأ **وأن الشاشة ما زالت تفاعلية** — لا صندوق خطأ يعطّل العمل. والمرجع الذي حدّده المالك هو **حقل كلمة المرور في `frmLogin`**: **أيقونة ✗ + رسالة + ومضة رفض قصيرة تعود إلى لون المصمّم تلقائياً**. لذلك عند مغادرة حقل مطلوب فارغ: `errorProvider.SetError` (أيقونة + رسالة) **و** `clsInputFeedback.ShowRejectTooltip` (ومضة `RejectBackgroundColor` + تلميح بالرسالة + صوت) — **ولا يُترك أي حقل ملوّناً**، فالتظليل الأصفر `SelectionRowColor` يبقى للحقل النشط وحده (`RULE-N182`).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N180 | **الإشارتان معاً في التقييم نفسه (مرجع المالك: كلمة المرور في `frmLogin`):** عند مغادرة حقل مطلوب فارغ (Enter/Tab/فأرة) أو عند محاولة الحفظ، يُضبط `errorProvider.SetError(field, "<رسالة عربية>")` **و** `clsInputFeedback.ShowRejectTooltip(field, "<الرسالة نفسها>")` في **نفس** التقييم — أيقونة + رسالة ظاهرة + ومضة قصيرة + صوت تنبيه. **ممنوع:** إظهار الأيقونة بلا رسالة، أو ترك الحقل ملوّناً بعد الومضة، أو كتابة `BackColor` من الـHelper. وتزول الإشارتان **فوراً** في اللحظة التي تصبح القيمة صحيحة (أثناء الكتابة/الاختيار، بلا انتظار مغادرة الحقل) |
| RULE-N181 | **البيت الواحد `Helpers/RequiredFieldHelper.cs`:** كل سلوك التغذية (متى يُقيَّم · كيف يُحكم على «فارغ» · الأيقونة والرسالة · ومضة الرفض واستدعاء بيتها) يعيش هناك **مرة واحدة** — والـHelper **لا يملك أي لون ولا أي استعادة خلفية**: الومضة واستعادة لون المصمّم ملك `clsInputFeedback`، والمفتاح ملك `ThemePalette.RejectBackgroundColor`. الشاشة **تُعلن قواعدها فقط**: `RequiredFieldHelper.Attach(this, errorProvider, new(txtName, "…"), …)` — وممنوع في `frm*.cs` أي `SetError` لهذا الغرض، أو أي لون رفض، أو أي استعادة خلفية (`RULE-N169`…`RULE-N172`) |
| RULE-N182 | **لون رفض واحد في النظام كله ومصدره اللوحة:** `ThemePalette.RejectBackgroundColor` (`#F8D7DA` = (248,215,218) افتراضياً — والحالة السابقة `#FFDCDC` متقاعدة في `RetiredDefaults`) يُقرأ **حيّاً** ويُستهلك **فقط** عبر `GreenThemeHelper.RejectBackground` ← `clsInputFeedback.ShowRejectTooltip` (**98 موضعاً تنفيذياً في 34 ملفاً**: 32 شاشة + `MoneyTextBox` + `RequiredFieldHelper`). و**`RequiredFieldHelper` لا يكتب `BackColor` إطلاقاً** (صفر لون داخله) لأن الومضة تُعيد لون المصمّم تلقائياً — فلا أحمر عالق ولا صراع مع تظليل الحقل النشط (`SelectionRowColor`). ولون الرفض **حالة** لا تصميم ⇒ لا يُعلَن في أي مصمّم (استثناء `RULE-N154`)؛ ويُتبنّى `errorProvider` **المُعلَن في `*.Designer.cs`** ولا يُنشأ وقت التشغيل (`RULE-N145`) |
| RULE-N183 | **الحقل المعطّل لا يُوسَم أبداً** (`RULE-N154` يملك مظهر التعطيل)، و**ترتيب الاستدعاء ملزم:** `RequiredFieldHelper.Attach` يأتي **بعد** `KeyboardHelper.WireFocusHighlight` في المُنشئ (كلاهما يعالج `Leave`، والاشتراك المتأخر لـ`RequiredFieldHelper` يضمن أن ومضة الرفض تُرسم **فوق** لون التركيز ثم يُستعاد آخر لون — فلا يبقى أحمر عالقاً)، و`RequiredFieldHelper.Clear(this)` يُستدعى مع كل `errorProvider.Clear()` في مسار إعادة الضبط ومع الانتقال إلى وضع العرض |
| RULE-N194 | **الحقل المطلوب الفارغ لا يُغادَر بـ`Enter` — الحكم قبل النقل (بلاغ المالك 2026-11-16):** نقل التركيز يُطلق `Leave` **بعد** أن يكون المؤشر قد غادر الحقل، فتظهر أيقونة ✗ والرسالة والومضة على الحقل السابق وقد قفز المؤشر إلى التالي — وهي الشكوى الحرفية للمالك. الحكم يُسأل **قبل** النقل حصراً من البيت الواحد `RequiredFieldHelper.BlocksEnterNavigation(field)` (نفس تقييم `Leave` عبر `Evaluate` — **لا حكم «فارغ» ثانٍ ولا مفهوم «مطلوب» داخل `KeyboardHelper`**، `RULE-N172`)، ويُستهلك من فرع `KeyboardHelper.WireEnterAsTab(scope, primaryButton)` **بعد** معالجات الشاشة (`if (e.Handled) return`) و**بعد** حارس القائمة المنسدلة المفتوحة، فيبقى التركيز على الحقل مع ✗ + الرسالة + الومضة، ويُضبط `SuppressKeyPress` فلا رنّة ويندوز. **`Tab`/`Shift+Tab` والفأرة لا تُحجب** (الحجب لـ`Enter` وحده)، والقاعدة غير السارية (`When` = `false`) والحقل المعطّل لا يحجبان، وأي استثناء ⇒ **لا حجب** (فشل مفتوح فلا تتجمّد الشاشة). الشاشة **لا تستدعيه ولا تعرف عنه شيئاً** — تُعلن قواعدها في `Attach` فقط | `grep "BlocksEnterNavigation" Screens/**` = **0** · استهلاك واحد داخل `KeyboardHelper` · `Enter` على حقل مطلوب فارغ في `frmCRUDCProductMaster` يُبقي المؤشر مع ✗ والومضة (وكان ينتقل قبل الإصلاح) |

> **الحالة (2026-11-16):** 🔄 **مطبَّق على `frmCRUDCProductMaster` وحدها** كنموذج للمراجعة، بقرار المالك («جرّب `frmProductMaster` أولاً وأراجع النتيجة» — الاسم آنذاك). **قياس تعداد `errorProvider.SetError` في `Screens/**/Forms/*.cs`: 187 موضعاً في 28 شاشة** (بعد إزالة الـ12 موضعاً من الشاشة التجريبية؛ كان **199 / 28** عند بداية الموجة، و**182 / 27** باستثناء `frmPasswordChange` لأن تحقق كلمة السر ليس تحقق حقول بيانات) — كلها تتحقق **عند الحفظ فقط** ولا واحدة منها تُغذّي الحقل عند مغادرته. **دَينُ التكرار المقيس في بقية الشاشات:** `_FocusFirstMissingField` في **9** شاشات · `_RequiredFieldsValid` في **4** · `_ValidateForm` في **20** ⇒ التعميم **شريحة لكل شاشة** (`RULE-N156`)، وليس «إصلاح كل الشاشات» (`RULE-N157`). **ولا تعميم قبل بوابة §2.39** (`RULE-N184`). **تعارض ظاهري مع `RULE-N172` محسوم هنا:** النسخ الموجودة في تلك الشاشات **دَين سابق** مسجَّل `T-81`، و`§2.39` تُجمّده حتى الشهادة — فالقاعدة تحكم **ما نكتبه الآن** (ومنه أُسقطت ثلاث نسخ من الشاشة التجريبية)، ولا تُلزم بإصلاح 33 نسخة قبل الشهادة.

---

### 2.39 بوابة الشاشة التجريبية (Pilot Screen Gate) — إلزامي

**قرار المالك (2026-11-16):** «قبل أن نطبّق أي كود على كل شاشات النظام يجب أن نختبره في مكان واحد — شاشة واحدة — ونتأكد أنه يعمل **100% بلا مشاكل**». أي سلوك أو إصلاح يُقصد تعميمه يبدأ **بشاشة تجريبية واحدة مُسمّاة**، وتُبحث عيوبها وتُصلح **هناك**، ولا تلمس أي شاشة ثانية قبل الشهادة.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N184 | **لا تعميم قبل شهادة شاشة واحدة:** أي سلوك/إصلاح/نمط يُقصد تعميمه على أكثر من شاشة يُطبَّق أولاً على **شاشة تجريبية واحدة** تُسمّى في الطلب، وتبقى بقية الشاشات **بلا مساس** حتى الشهادة. الترتيب الملزم: **(1)** تطبيق على الشاشة التجريبية → **(2)** البحث عن عيوبها وإصلاحها **فيها** → **(3)** قائمة تحقق يدوي + **تأكيد المالك 100%** → **(4)** تعميم شريحة لكل شاشة (`RULE-N156`/`RULE-N157`). و«أصلح كل الشاشات» أو «جرّب شاشة ثم عمّم في نفس الموجة» **مرفوضان** |
| RULE-N185 | **معنى «100%» — ستة شروط مجتمعة:** (1) `dotnet build --no-incremental` = **0 أخطاء** (2) **صفر تحذير جديد** مقارنة بالمثيلات المميَّزة قبل الموجة (3) **صفر عيب معروف مفتوح** على الشاشة التجريبية (4) بنود §2.21 المنطبقة عليها مستوفاة (5) الشاشة **تستهلك البيت الواحد ولا تحمل نسخة ثانية من الحكم** (`RULE-N172`) — نسخة ثانية ولو كانت غير قابلة للتنفيذ تُعدّ عيباً (6) قائمة تحقق يدوي بمخرجات مطابقة وعلامة ✅ من المالك. سقوط أي شرط ⇒ **غير مشهودة** ولا يُعمَّم |
| RULE-N186 | **العيوب تُصلح في الشاشة التجريبية أولاً ولا تُعمَّم معها:** كل عيب يُكتشف فيها — قبل الشهادة أو بعد التعميم — يُصلح **هناك** ويُعاد التحقق، ويُرقَّم `PILOT-n` ويُسجَّل في `docs/SHARED-HOME-REGISTER.md`. وممنوع ترحيل إصلاح إلى بقية الشاشات قبل أن تخرج الشاشة التجريبية نظيفة |
| RULE-N187 | **الشاشة التجريبية تُعلَن في كل brief تعميم** بالاسم (Goal + «مرجع الشكل الهدف»)، و**حالة §2.20** تبقى «🔄 تجريبي — بانتظار شهادة المالك» ثم تُصبح «✅ معمَّم» **بعد** الشهادة فقط؛ وممنوع ادعاء التعميم قبلها (`RULE-N120`) |

> **الشاشة التجريبية الحالية (§2.38 / `RequiredFieldHelper`):** `frmCRUDCProductMaster` — **غير مشهودة بعد**، فيُمنع لمس الشاشات الـ28 الأخرى. **سجل `PILOT` لهذه الموجة (كلها وُجدت وأُصلحت في الشاشة التجريبية نفسها):** `PILOT-1` فحص `numReorderLevel < 0` ميت (Minimum لم يُضبط = 0) · `PILOT-2` حكم «مطلوب» في **ثلاثة** بيوت (`_RequiredFieldsValid` + `_FocusFirstMissingField` + الـHelper) ⇒ أُسقط إلى البيت الواحد وأُضيف `FirstMissing` · `PILOT-3` حارس مجموعة ميت بعد `_ValidateForm` · `PILOT-4` `_ValidateForm` كلها ميتة (وتحذيرها «يرجى تصحيح الأخطاء» لم يظهر قط) ⇒ حُذفت. **قياس ما بعد الإصلاح:** `_RequiredFieldsValid` = 0 · `_FocusFirstMissingField` = 0 · `_ValidateForm` = 0 · `SetError` برسالة عربية في الشاشة = **0** · `RequiredFieldHelper` = 5 مواضع استهلاك.

> **الشاشة التجريبية الحالية (§2.18 / `RULE-N191` + `RULE-N192`):** `frmCRUDCProductMaster` — **غير مشهودة بعد**. **سجل `PILOT` لموجة Enter (2026-11-16):** `PILOT-10` **حامل البلوكر** — `Enter` داخل أي حقل في الشاشة **لم يكن يصل إلى `KeyDown`** لأن `AcceptButton` (مضبوط في `_ApplyModeState` في كل وضع) ينقره `Form.ProcessDialogKey` قبل رفع الحدث (`RULE-N193`، إثبات من مصدر إطار العمل) ⇒ صار يُعلَن مفتاح إدخال في `PreviewKeyDown` على الحقل وعلى أبنائه الداخلية · `PILOT-11` ترتيب التنقل كان يتبع `TabIndex` **لا ترتيب العرض** (المجموعة تُزار ككتلة واحدة فتقطع الصفوف) ⇒ صار يقيس `PointToScreen` صفاً صفاً ويُسلِّم آخر حقل لزر الوضع تركيزاً بلا تنفيذ · `PILOT-12` `Enter` كان يدور إلى أول حقل بعد الأخير (`wrap`) فلا يُبلغ الزر ⇒ صار التسليم لزر الوضع (`EnterExitsToModeButton`) · `PILOT-13` معالجا `Enter` في الشاشة (`txtMainUnitBarcode` `RULE-N42` · `txtSearch` `RULE-N59`) كانا **ميتين** بنفس السبب ⇒ صارا حيَّين، وأُضيف `if (e.Handled) return;` حتى لا يُنفَّذا **مع** نقل التركيز. **قياس هذه الموجة:** 59 موضع استدعاء `WireEnterAsTab` (58 + 1) · 40 شاشة تضبط `AcceptButton` · `NavigationOptions` = 0 مرجع داخل `Screens/**` · `Math.Max(8` = 0 داخل `KeyboardHelper`.

> **الشاشة التجريبية الحالية (§2.38 / `RULE-N194`) — بلاغ المالك التالي (2026-11-16):** «the required faild is empty prevent Enter Naviation because the user press enter and the Input errror and message will show but the curcer aleady moved to the next faild». **`PILOT-14`:** نقل التركيز كان يسبق تقييم `Leave` ⇒ الأيقونة والومضة تظهر على الحقل الذي غادره المؤشر للتوّ ⇒ أُضيف `RequiredFieldHelper.BlocksEnterNavigation` (نفس تقييم `Leave` حرفياً عبر `Evaluate`) ويُسأل **قبل** النقل من فرع `WireEnterAsTab(scope, primaryButton)` وحده: الحقل المطلوب الفارغ **يبقى محفوظ التركيز** مع ✗ + الرسالة + الومضة. **قياس ما بعد الإصلاح:** `BlocksEnterNavigation` = موضعان (تعريف + استهلاك واحد) · مراجعها في `Screens/**` = **0** · حكم «فارغ» في `KeyboardHelper` = **0** · `Tab`/الفأرة غير محجوبين عمداً.

> **`PILOT-16` — عيب في الشاشة التجريبية نفسها، مكتشف بالقياس لا بالبلاغ (2026-11-16):** قِيس `frmCRUDCProductMaster` عند `HEAD` قبل موجة تعميم فوجد **1,403 سطراً** ويحمل نسخة محلية `private bool _IsTextInputFocused()` (قائمة 16 عنصراً) يستدعيها `_GlobalDelete` — أي أن إصلاح `PILOT-15` كان **قد ضاع** في حادثة استرجاع الشجرة (`git checkout` على `Screens/**`). **الإصلاح:** `KeyboardHelper.IsTextInputFocused(this)` وحذف الدالة المحلية ⇒ **1,385** سطراً · النسخ المحلية في الشجرة = **0** · `_FocusFirstMissingField` = **0** · `_RequiredFieldsValid` = **0**. **الدرس:** **المرجع يُقاس قبل كل موجة** ولا يُفترض سليماً؛ و«مكتمل» رقم يُنتجه أمر، لا ذاكرة.

> **شهادة المالك وتفويض التعميم (2026-11-16) — نصّها الحرفي:** «now great, all changed on frmProductMaster apply it on all system scrrens. each and every scrren you sweap one subagent for each scrren … and do not forgat and form. and also register this stratijy for manage big tasks.» ⇒ **الشاشة التجريبية مشهودة 100%** بشروط `RULE-N185`، وانفكّت بوابة `RULE-N184`، والتعميم مفتوح على **94 نموذجاً** بمواصفة `docs/MangeSubaggentsAndTracProgress.md` و**وكيل واحد لكل شاشة** (`RULE-N202`). *(الاسم في الاقتباس هو اسم الملف آنذاك؛ صار `frmCRUDCProductMaster` في 2026-11-20 — انظر ملاحظة إعادة التسمية أدناه.)*

> **إعادة تسمية الشاشة التجريبية (2026-11-20):** الملف والصنف `frmProductMaster` صار **`frmCRUDCProductMaster`** (لاحظ حرف `C` بعد `CRUD` — الاسم المقيس على القرص). كل الإشارات العاملة في هذا الملف وفي الأدلة الحيّة استُبدلت؛ وكل **سجل تاريخي** مؤرخ قبل هذا التاريخ (في `docs/TASKS/` و`docs/TASKS/ARCHIVE/`) يحتفظ بالاسم القديم **عن قصد** ولا يُعاد كتابته. خريطة القراءة لأي وكيل: `frmProductMaster` (قديم) = `frmCRUDCProductMaster` (حالي).

### 2.40 تغيير لوحة ألوان النظام من مكان واحد (Palette Change Protocol) — إلزامي

**قرار المالك (2026-11-16):** «نريد أن نغيّر الألوان مستقبلاً من مكان واحد، وأن يكلّفنا وقتاً وتطويراً أقل». القاعدة الحاكمة: **تغيير اللوحة يُكلَّف ملفاً واحداً** (`ThemePalette.cs`) ويستلزم خطوة ثانية منضبطة، ولا يبدأ بسحب 95 مصمّماً.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N188 | **الافتراضيات في بيت واحد فقط:** كل قيمة افتراضية جديدة تُكتب في `ThemePalette.AllDefinitions` وحدها — ممنوع كتابتها في شاشة أو خدمة أو `Mock` أو مصمّم (`RULE-N112`/`RULE-N169`). الشاشات تستهلك `GreenThemeHelper.*`، و`ThemeHelper` يُعيد التوجيه لا النسخ. وتغيير اللوحة **لا يحتاج** مسّ أي شاشة أو `Direct*`/`Mock*` أو باك-إند |
| RULE-N189 | **تاريخ الافتراضيات المتقاعدة (`RetiredDefaults`):** عند كل تغيير افتراضي، تُضاف قيمته **القديمة** إلى `ThemePalette.RetiredDefaults` (مفتاح + لون) قبل أو مع التغيير — لأن `GreenThemeHelper.IsThemeColor`/`IsPaletteOwnedColor` تعتمد على مطابقة «لون مصمّم = افتراضي شحنه النظام» لتُعيد تلوين الحاويات والشبكات. **بلا هذه الخطوة:** المصمّمات القديمة تُعامَل كألوان مخصّصة فلا يُعاد تلوينها ⇒ شاشة مختلطة (خلفية جديدة + صناديق قديمة). **وممنوع حذف أي مُدخل متقاعد** ما دامت شاشة تحمله |
| RULE-N190 | **البروتوكول الملزم (أربع خطوات) والتكلفة المقيسة:** **(1)** عدّل القيم في `AllDefinitions` · **(2)** أضف القديم إلى `RetiredDefaults` · **(3)** `dotnet build` = **0 Errors** + تحقّق أن كل زوج تباين ما زال فوق حده (`ContrastRules` لا يُعدَّل لتمرير لون) · **(4)** سلّم للمالك في **وضع التجربة** لمراجعة الشكل. **مزامنة المصمّمات ليست شرطاً لصحّة وقت التشغيل** (يكفلها `RetiredDefaults`) بل لـ**معاينة المصمّم** فقط (`RULE-N134`/`RULE-N140`) ⇒ تُنفَّذ **شريحة مستقلة** بموافقة المالك، دفعات ≤ **8 ملفات** لكل وكيل (`RULE-N157`)، بشرط تحقّق آلي: صفر بقايا للقيم المتقاعدة في الملف + عدد القيم الجديدة = المتوقّع |
| RULE-N204 | **صيغة الألوان في ملفات المصمّم = `Convert.ToInt32` (قرار المالك 2026-11-16 — نصّه: «no I do not mean this I Mean use `Convert.32Int()` for parsing istead of this `((int)(((byte)(58))))`»):** كل لون يُكتب في `*.Designer.cs` بهذه الصيغة حصراً: `System.Drawing.Color.FromArgb(Convert.ToInt32(52), Convert.ToInt32(58), Convert.ToInt32(64))` — وللون ذي الشفافية **أربعة** وسائط بنفس النمط، وكل لون مسمّى بالشكل المؤهَّل `System.Drawing.Color.White`. **ممنوعان:** الشكل المختصر `Color.FromArgb(52, 58, 64)`، وشكل التحويل الصريح `Color.FromArgb(((int)(((byte)(52)))), …)`. **السبب:** `Convert.ToInt32` تُقرأ كرقم واحد بلا ضجيج أقواس فتبقى المصمّمات قابلة للقراءة والبحث الرقمي، **والقيمة الرقمية هي المرجع** — تغيير **تمثيل فقط** بلا أي تغيير سلوك، و«المصمّم = التشغيل» (`RULE-N134`/`N140`) يبقى قائماً بالقيمة نفسها. والصيغة المختصرة تبقى مسموحة في `frm*.cs` (الكود) لأن المصمّم لا يمسّها. **القياس بعد التطبيق (2026-11-16، مُعاد قياسه بعد الجيل الرابع):** **95** مصمّماً · **2,583** استدعاء `FromArgb` · **7,780** `Convert.ToInt32(` · **2,225** لوناً مسمّى مؤهَّلاً · **0** شكل مختصر · **0** شكل `((int)(((byte)` — **وتصحيحان مقيسان على عبارات سابقة:** (1) «0 قيمة متقاعدة باقية» **غير صحيحة**؛ (2) العدّ الأول كان **باطلاً** لأنه حسب **القيم الحيّة أيضاً** (الجيل الأخضر مُدرَج في `RetiredDefaults` لأنه تقاعد في الجيلين المحايد والأزرق) فأعطى **1,621** موضعاً. **القاعدة الملزمة للعدّ:** تُحسب **القيم المتقاعدة وغير الحيّة** فقط (23 قيمة) ⇒ النتيجة الصحيحة **795** موضعاً في **95** مصمّماً (**310** في **31** مصمّم تقرير · **485** في **64** غير تقريري): `16,150,96` **346** · `222,226,230` **179** · `240,242,245` **98** · `52,58,64` **86** · `255,243,205` **85** · `30,41,59` **1**. وهي دَين **`PAL-5`** المفتوح، **مستقل عن هذه القاعدة** لأن هذه القاعدة تحكم **الصيغة** لا القيمة، ويُغلق في موجات مزامنة المصمّمات (`§2.40` الخطوة 4: دفعات ≤ 8 ملفات لكل وكيل بنفس شرط التحقق: صفر بقايا قيمة متقاعدة في الملف) |

**التكلفة المقيسة لموجة 2026-11-16 (13 قيمة افتراضية):**

| البند | الرقم |
|---|---|
| الملفات الحرفية التي تحمل قيماً متقاعدة (`*.Designer.cs`) | **2,553** موضعاً في **95** ملفاً |
| القيم المتقاعدة في المصمّمات بحسب المفتاح | `14,82,52` 778 · `235,240,235` 572 · `14,165,103` 429 (**دوران مختلفان: شريط عنوان + رؤوس أعمدة**) · `235,245,235` 311 · `205,225,205` 109 · `170,220,170` 97 · `220,240,220` 92 · `255,255,180` 84 · `245,252,245` 81 |
| قيم لا تُعلَن في المصمّمات أصلاً (لونا الحالة) | `disabledBack` · `disabledFore` · `rejectBackground` (`RULE-N154`/`RULE-N182`) |
| الشاشة التجريبية المعتمدة | `frmCRUDCProductMaster` (11 قيمة لونية فقط في مصمّمها) |

**الموجة الثانية — الجيل الثالث «المحاسب سوفت» (أزرق، 2026-11-16) — مقيسة في نفس التشغيل:**

| البند | الرقم |
|---|---|
| القيم الافتراضية المتغيّرة | **18** من 24 (بقي 6: أبيض الأسطح والصناديق والأشرطة وخلفية الخلية ونص الشريط ونص رؤوس الشبكة · ولون الرفض) |
| `RetiredDefaults` بعد الموجة | **35** زوجاً (13 أخضر + 17 محايد + 5 تصحيحات مطابقة) — صفر زوج مكرّر (مفتاح+قيمة) |
| مصمّمات تحمل قيماً متقاعدة الآن (قياس `*.Designer.cs` عبر 26 قيمة) | **91** من **95** · **3,294** موضعاً — منها **341** `33,37,41` · **774** `14,82,52` · **570** `235,240,235` · **423** `14,165,103` · **308** `235,245,235` · **146** `108,117,125` · **95** `170,220,170` · **90** `220,240,220` |
| المصمّمات المزامَنة | **1** (`frmCRUDCProductMaster` — **29** سطراً لونياً: 13 سطحاً + 10 أزرار + 6 تصحيحات + 4 تصحيحات إضافية) |
| ألوان الأزرار المتقاعدة في المصمّمات | `13,110,253` **13** · `25,135,84` **30** · `220,53,69` **31** · `108,117,125` **146** · `23,162,184` **72** · `255,193,7` **2** · `248,249,250` **65** |

**الموجة الثالثة — تدرّج شريط العنوان (2026-11-16) — ⛔ مُلغاة بالكامل: أُزيل التدرّج ومفاتيحه في الجيل الرابع في اليوم نفسه (سجل تاريخي مقيس):**

| البند | الرقم |
|---|---|
| مفاتيح جديدة | **3** (`headerBarGradientStartColor` `#0A4B8C` · `headerBarGradientMidColor` `#026CB6` · `headerBarGradientEndColor` `#0288D1`) في مجموعة «الشاشة الرئيسية» ⇒ `AllDefinitions` **27** · `ContrastRules` **18** زوجاً (12 + 6: ثلاثة أزواج في الاتجاهين تحمي النص الأبيض على المحطات الثلاث — لأن حفظ محطة فاتحة يجعل الشريط أبيض-على-أبيض) · `RetiredDefaults` **35** بلا تغيير (المفاتيح جديدة فلم تتقاعد قيمة) |
| مصمّمات مُسَّت | **0** — التدرّج لا يُكتب في `*.Designer.cs`؛ المصمّم يبقى على محطة البداية `(10,75,140)` (الاستثناء الموثَّق على `RULE-N134` في §2.19) |
| الشاشات التي وصلها التدرّج | **91** من **95** مصمّماً تحت `Screens/**` (79 `lblMode` + 12 `lblTitle`، منها **31** تقريراً) + `ctrlDashboard` — بنفس مجموعة الأهداف التي كان `ApplyHeader` يلوّنها قبل الموجة، فتغيّر **الملء** لا **المجموعة** |
| `Color.FromArgb` في `GreenThemeHelper.cs` | **24** موضعاً كلها ألوان حالة (Status/Inactive) سابقة — **صفر** أُضيف في هذه الموجة (المحطات الثلاث من `ThemePalette` وحدها) |
| كلفة تغيير التدرّج مستقبلاً | ملف واحد (`ThemePalette.cs`) أو شاشة الألوان — **صفر مصمّم** |

**الموجة الرابعة — الجيل الرابع: العودة إلى الأخضر الأصلي وإزالة التدرّج (2026-11-16، قرار المالك «return to green color the color and remove grident of blue color» ثم اختياره «الأخضر الأصلي الكامل») — مقيسة في نفس التشغيل:**

| البند | الرقم |
|---|---|
| القيم الافتراضية المُعادة | **24** كلها إلى الأخضر الأصلي، مستخرجة من `git show 3da957c:…ThemePalette.cs` لا من الذاكرة (`RULE-N195`) |
| مفاتيح/قواعد محذوفة | **3** مفاتيح تدرّج + **3** صفوف تعريف + **6** قواعد تباين ⇒ `AllDefinitions` **24** · `ContrastRules` **12** · صفر ذكر لكلمة `Gradient` في `ThemePalette.cs` و`GreenThemeHelper.cs` (والحل كله) |
| `RetiredDefaults` | **35 → 53** زوجاً (18 قيمة من الجيل الأزرق بعد إسقاط ثلاثة أزواج بيضاء في المراجعة — الأبيض المتقاعد كان يُصبغ 27 مساحة بيضاء مقصودة في 8 شاشات) — صفر زوج مكرّر · لا زوج قديم حُذف |
| `Color.FromArgb` في `GreenThemeHelper.cs` | **24** — لم يزد ولم ينقص (نفس ألوان الحالة السابقة) |
| مصمّمات مُسَّت | **1** (`frmCRUDCProductMaster` أُعيدت مزامنته إلى القيم الخضراء الحرفية — `RULE-N134`) والباقي **94** بقيت على القيم الخضراء طوال الموجات ⇒ **المصمّم = التشغيل في 95/95 بلا استثناء** |
| كلفة العودة | ملفان للكود + مصمّم واحد + تعليق — **صفر** ترحيل وصفر قاعدة بيانات |

> **قاعدة جديدة وُلدت من هذه الموجة (`RULE-N189` كانت ناقصة لأزرار):** هذه أول موجة تُقاعد **مفاتيح أزرار** (الجيلان السابقان قاعدا حاويات وشبكات فقط). القياس أثبت أن `GreenThemeHelper.Walk` **لا حالة `Button` فيه** و`ThemeHelper.ApplyButtonStyle` = **صفر استدعاء في `Screens/**`** ⇒ زر بلا إعادة تلوين وقت التشغيل، و`RepaintThemeButton` كان يستشير `PreviousLive` وحده ولا يعرف القيم المتقاعدة ⇒ **زر بلون افتراضي متقاعد كان يبقى مجمّداً للأبد في 91 مصمّماً**. الإصلاح في البيت الواحد: `ThemePalette.ButtonKeyFor` (حيّ ← افتراضي مشحون ← آخر قيمة طُبّقت ← متقاعد، والمخصّص = `null` فلا يُمسّ) + استدعاء واحد من `GreenThemeHelper.Apply(Form)` ⇒ **الأزرار تتبع اللوحة عند كل فتح شاشة**، لا بعد «حفظ الألوان» فقط.

> **مصيدة موثّقة (تُبلَّغ للمالك في كل تغيير لوحة):** في **الوضع الحقيقي** تُقرأ لوحة **محفوظة** من `SystemSettings` عند الإقلاع (`Program.cs` ← `ThemePalette.TryApplyStored`) و**تتغلّب على الافتراضيات الجديدة**. فمن حفظ ألواناً سابقاً لن يرى التغيير حتى يضغط «استعادة الافتراضيات» مرة واحدة في `frmChangeSystemColorsSettings`. **وضع التجربة (`UseMockData = true`) لا يقرأ المحفوظ** فيرى الافتراضيات الجديدة مباشرة.

---

### 2.41 المعايير العامة لأي مشروع (General Project Standards) — إلزامي

**قرار المالك (2026-11-16):** «معايير عامة تُنفَّذ في أي مشروع، ومعايير خاصة بكل مشروع، وملف لكل مهمة يرجع إليه كل وكيل — والملفات ليست رفاهية بل جزء من المشروع». القاعدة الحاكمة: **الذاكرة ملفات لا Context** — ما لا يُكتب في ملف لا وجود له عند الوكيل التالي.
البروتوكولات التفصيلية في `docs/GOVERNANCE/` (فهرسها `README.md`) — **والمعايير بطبقتين (`RULE-N203`):** `GENERAL-STANDARDS.md` (قانون عام **يُنسخ كما هو لأي مشروع** — G-01…G-15) و`PROJECT-STANDARDS.md` (قيم هذا المشروع وحدها — P-01…P-19) والخريطة بينهما في `STANDARDS.md` · الأدوار في `ROLES.md` ونصوصها الجاهزة في `docs/prompts/ROLE-PROMPTS.md` · تصنيف الملفات في `FILE-CLASSIFICATION.md` · وسجل **كل** أوامر الذكاء الاصطناعي في `docs/prompts/README.md` — **ولا يُنسخ نص أي منها هنا** (`RULE-N169`/`RULE-N174`).
**والقراءة ليست اختيارية ولا تُبلَّغ شفهياً:** كل ملف من ملفات الوكلاء السبعة في `.opencode/agents/*.md` يحمل قسم `Reading policy` واحداً بالسياسة نفسها — `AGENTS.md` **محمَّل مسبقاً في الجلسة الرئيسية فلا يُعاد قراءته بلا داعٍ**، ثم سجل المهمة أو طلب المالك، ثم **ملفات الهدف نفسها**، ثم **مرجع مجال واحد** عند الحاجة فقط؛ وتُفتح المراجع الإضافية حين تفرض قاعدة أو اعتمادية أو خطراً ذلك. **ممنوع** إلزام كل وكيل بقراءة كل فهرس (مهام · أرشيف · ميزات) أو حزمة الحوكمة كاملة قبل كل مهمة (`RULE-N158`/`RULE-N197`/`RULE-N203`). والوكيل يُعيد فروقه في تقريره ولا يكتب في `docs/**`.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N195 | **القياس قبل الكتابة:** لا يُكتب سطر لمنطق لم يُقَس — هل الملف موجود؟ كم سطره؟ هل الصنف/العضو معلن؟ هل العيب في **كم** موضعاً؟ محلّه `docs/GOVERNANCE/EVIDENCE.md` §6. مقدّمة كاذبة (مثل «هذا الملف فارغ») تُبلَّغ بصراحة وتُعاد صياغة المهمة إلى مراجعة عيب — ولا يُكلَّف وكيل بإعادة إنشاء ملف قائم |
| RULE-N196 | **الدليل لا الادعاء:** كل رقم/حكم/إصلاح في أي تقرير تقرنه **الأمر** و**مخرجه**؛ الجمل «تم»/«يعمل»/«كل»/«غالباً» ممنوعة بلا رقم (`EVIDENCE.md` §2)، و«لم أتحقق» مقبولة ومطلوبة مع الأمر الذي يحسم السؤال. ويُقاس **الصنف لا الحالة**: عيب مُثبت في شاشة = صنف يُعدّ قبل الإغلاق (`§4` خطوة 9b) |
| RULE-N197 | **سجل لكل مهمة تُستوفى فيها شروط السجل — ويُقرأ قبلها:** المهمة التي تستوفي شرطاً من `RULE-N219` (§2.43) — بما فيها S2/S3 — ⇒ `docs/TASKS/TASK-NNN-<slug>.md` · المهمة الكبيرة/الميزة الجديدة ⇒ `docs/FEATURES/F-NNN-<slug>/` بخمسة ملفات (`README` · `BRIEF` · `PLAN` · `DECISIONS` · `LOG`) و`MANIFEST.md` للمواحج الشاملة. يُقرأ **قبل أول سطر** ويُضاف إليه **قبل آخر سطر** (الجولات إضافية فقط، لا تُحذف). **كاتب واحد: الـOrchestrator** (`RULE-N158`) والوكلاء يقرأون ويُعيدون الفروق في تقاريرهم. **لا كومِت بلا سجل مُحدَّث عند وجود سجل** (بوابة 0e في المستوى/الخطر المناسبين) — S0/S1 بلا سجل لا يحتاجان هذه البوابة (`RULE-N218`/`RULE-N219`) |
| RULE-N199 | **MVP أولاً:** لا ميزة خارج «الحلقة الأساسية» (إدخال · مستند يعمل من أوله لآخره · مخزون صحيح · قيد · تقرير تحقّق) قبل أن تكتمل الحلقة **100%**. الفكرة الجديدة **لا تُرفض — تُسجَّل** مؤجلة بسببها في `docs/TASKS/INDEX.md`، ولا تُبنى قبل قرار مالك (`§2.29` يبقى سجل المؤجل الرسمي) |
| RULE-N200 | **الصلاحيات والأمان المتقدّم آخراً — لا أساسيات الحماية:** شاشة الأدوار · `PermissionsMask` · تعدد الحسابات · سجل تدقيق متقدّم = **آخر ما يُفكَّر فيه** (`§2.29`)، ويبقى حساب مدير واحد أثناء MVP. **لكن ما لا يُؤجَّل أبداً:** كلمة السر مُهشَّرة · لا حذف نهائي · لا أسرار في الكود · لا استعلام من نص المستخدم · معاملة واحدة للعمليات المالية. أي مراجعة تُبلغ عن بند مؤجل تُغلق بإحالة إلى `§2.29` (`RULE-N107`) |
| RULE-N201 | **الموجة الشاملة لا «تنسى» ملفاً:** أي تعديل على النظام كله يمرّ بسبع خطوات (`docs/GOVERNANCE/SYSTEM-SWEEP.md`): جرد **بأمر** في `MANIFEST.md` · فرز (داخل/معفى **بسبب**) · دفعات ≤ 8 ملفات · دليل لكل دفعة · **مطابقة أعداد** (`المُكتشَف = داخل + معفى` و`داخل = مُنجَز + متبقٍ`) · فحص بقايا = 0 · إغلاق بالأعداد الثلاثة. **كلمة «كل» ممنوعة في تقرير بلا هذه الأعداد والأمر** — والمطابقة غير المطابقة **مانع إغلاق** |
| RULE-N202 | **ملف تتبع واحد لكل مهمة كبيرة:** أي مهمة على مستوى النظام (**≥ 3 طبقات** أو **> 8 ملفات** أو **عدة وكلاء متوازين**) لها **ملف تتبع واحد** باسمها بنمط `MangeSubaggentsAndTracProgress.md` يحمل: النطاق (داخل مغلق / خارج بالاسم) · لوحة الوكلاء (من يفعل ماذا الآن) · جرد كل ملف وحالته · الأدلة · المراجعة · الموافقات والعوائق · الأعداد · سجل جولات إضافي. يُحدَّث من الـOrchestrator **لحظياً** لا في نهاية الموجة، ويقرأه كل وكيل قبل عمله. **مهمة واحدة لكل ملف، وملف واحد لكل مهمة — يُغلق ثم يُؤرشف في `docs/TASKS/ARCHIVE/` بـ`git mv` ولا يُحذف أبداً** (سجل مراجعة تلك المهمة + دليل موافقاتها؛ الخطوات الست في `docs/TASKS/ARCHIVE/README.md`) — **والأرشيف مفهرس في `docs/TASKS/ARCHIVE/INDEX.md`:** صف لكل سجل مغلق/مؤرشف + **فهرس عكسي بالملف/المنطقة**، يُقرأ **قبل** أي مسح للكود — فمهمة حالية على ملف تقرأ ذاكرته من صفه بدل قراءة النظام كله. النمط: `docs/TASKS/_BIG-TASK-TRACKER-TEMPLATE.md` · البروتوكول: `docs/GOVERNANCE/BIG-TASK-TRACKING.md`. **والفتح تلقائي:** `docs/TASKS/ACTIVE.md` مؤشر ثابت يقرؤه **كل وكيل من برومبته قبل أي ملف**؛ يضبطه الـOrchestrator عند الفتح ويعيده إلى «لا توجد مهمة كبيرة مفتوحة» عند الإغلاق — فلا ينتظر وكيلٌ أن يُبلَّغ. والبدء الجاهز: `docs/prompts/P-005-big-task-kickoff.md` |
| RULE-N203 | **المعيار بطبقتين — ونص الدور ملف مسجَّل:** كل معيار يُكتب في **واحد** من ملفين لا ثالث لهما: (1) `docs/GOVERNANCE/GENERAL-STANDARDS.md` إن كان صالحاً **لأي مشروع** — بلا اسم منتج ولا لغة برمجة ولا قيمة خاصة، فيُنسخ كما هو؛ (2) `docs/GOVERNANCE/PROJECT-STANDARDS.md` إن كان **قيمة خاصة بهذا المشروع** — وكل صف يحمل مرجع `AGENTS.md` ولا ينسخ نصه. وممنوع خلط الطبقتين في ملف واحد (الخلط يمنع إعادة الاستخدام ويُنتج قانوناً لا يُنسخ). و**نص كل دور** يعيش في `docs/prompts/ROLE-PROMPTS.md` (الطبقة العامة — 11 دوراً + القالب العشري) وفي `.opencode/agents/*.md` (النسخة المرتبطة بالمشروع `S-01`…`S-11`)؛ وممنوع اختراع نص دور داخل رسالة شات، وممنوع أن يكتب دورٌ خارج `May write` المعلنة. والخريطة (عام ↔ هذا المشروع ↔ البوابة) في `docs/GOVERNANCE/STANDARDS.md` — **وكل معيار بلا فحص = نصيحة لا تُنفَّذ** |

> **النفاذ:** لا يُفوّض الـOrchestrator وكيلاً في S2/S3 أو عند تحقق شرط سجل (`RULE-N219`) بلا ملف مهمة/ميزة مفتوح، ولا يقبل تقريراً بلا ذيل الأدلة (`docs/prompts/P-004-evidence-report.md`). S0/S1 بلا سجل تنفّذ مباشرة أو بوكيل متخصص واحد بموجب `RULE-N218`/`RULE-N220`. والوكلاء يقرأون `AGENTS.md` ← سجل مهمتهم إن وُجد ← ملف موضوعهم فقط — لا المشروع كله ولا الذاكرة.

---

### 2.42 قانون تجميد هيكل قاعدة البيانات (Database Schema Freeze Law) — إلزامي

**قرار المالك (2026-11-16):** «الكود هو من يجب أن يتكيّف مع القاعدة، وليس العكس» — في القاعدة **بيانات عميل حقيقي في السوق**، فأي مسّ للهيكل خطر على العمل لا على الكود فقط.
**البروتوكول الكامل + قالب الموافقة + سلّم البدائل + خطة الرجوع:** `docs/GOVERNANCE/SCHEMA-FREEZE.md` — **ولا يُنسخ نصه هنا** (`RULE-N174`).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N198 | **(1) ممنوع نهائياً:** `DROP` · إعادة تسمية جدول/عمود · تغيير نوع بيانات أو تضييق طول · إزالة `FK`/`CHECK`/فهرس قائم · `CASCADE DELETE` · `UPDATE` جماعي يعيد كتابة قيم قائمة. **(2) المسموح حصراً — زيادة آمنة بموافقة مالك مكتوبة ومؤرّخة:** جدول جديد كلياً · عمود جديد `NULL`/`DEFAULT` · فهرس غير فريد · `CHECK` لا يرفض صفاً قائماً. **(3) سلّم البدائل قبل أي طلب:** عمود قائم ← جدول `SystemSettings` (سابقة مقيسة: الألوان والتنسيق) ← جدول جديد ← عمود جديد ← الرفض المُبلَّغ بالبديل الأقرب. **(4) التنفيذ:** موافقة مكتوبة في ملف المهمة + `database-engineer` للكيان والتهيئة **فقط** — **ولا يكتب ملف ترحيل أبداً** (`RULE-N216`): الترحيل يولّده ويشغّله **المالك وحده** + خطة رجوع مذكورة في التقرير. **(5) وكيل يقترح تعديل هيكل «لتسهيل الكود» ⇒ عمله مرفوض** ويُعاد بسلّم البدائل. **(6) العلاقة بقفل الباك-إند (`RULE-N177`):** موافقة السلوك **≠** موافقة الهيكل — موافقتان منفصلتان، والترتيب: تغطية Mock ⇒ موافقة سلوك ⇒ موافقة هيكل ⇒ ترحيل إضافي واحد |
| RULE-N216 | **الترحيلات ملك المالك وحده — الوكلاء يحدّثون الكود فقط (قرار المالك 2026-11-23، نصّه الحرفي: «I will create and do everything about migration you just update code. this is my work register this at ai file like Agents.md»):** **ممنوع على أي وكيل** — بما فيهم `database-engineer` والـOrchestrator — إنشاء أو تعديل أو حذف أي ملف في `SalesSystem.DataAccess/Migrations/**`، ولا تشغيل `dotnet ef migrations add` ولا `dotnet ef database update` ولا أي `ALTER`/`CREATE`/`DROP` على القاعدة. **ما يفعله الوكيل:** يحدّث `SalesSystem.Models/**` + `SalesSystem.DataAccess/Configurations/**` ليطابقا العمود الموافق عليه، ويذكر في تقريره **جدول التغيير الحرفي** (الجدول · العمود · النوع · Nullability) والتأثير على القاعدة. **والمالك** يولّد الترحيل ويشغّله، ثم يسلّم النتيجة. **نتيجة ملزمة على كل تسليم هيكلي:** يُصرَّح صراحةً أن **الميزة لا تعمل قبل تطبيق المالك للترحيل** — فلا يجوز وصف شريحة تعتمد على عمود جديد بأنها «جاهزة للاستخدام» قبل ذلك (`RULE-N196`). القاعدة تحكم كل الأعمدة/الجداول القادمة، وهي تعزيز لـ`RULE-N198` البند (4) لا استبدال له |

---

### 2.43 سياسة التنفيذ التكيفي والتكلفة (Adaptive & Cost-Efficient AI Factory) — إلزامي (`TASK-054`)

**قرار المالك (2026-12-14):** «ليس كل طلب يستحق دورة هندسية كاملة» — المدير يصنّف كل طلب أولاً ثم يختار **أخفّ مسار يحقق الجودة المطلوبة**، و**الخطر يعلو على الحجم**: تعديل سطر واحد في المصادقة/المال/المخزون/الهيكل/الأسرار يأخذ ضوابط أعلى. هذه السياسة تعزّز §2.37 ولا تلغي أي قاعدة قائمة؛ التفصيل التشغيلي في `docs/prompts/ORCHESTRATOR.md` §3.0.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N218 | **تصنيف إلزامي قبل التنفيذ — أربعة مستويات S0–S3:** **(S0 — تافه):** تصحيح كلمة/سطر أو سطرين · تسمية/مرجع/تفصيلة توثيقية ⇒ تنفيذ مباشر من الـOrchestrator إن سمحت صلاحياته؛ لا وكيل فرعي · لا ملف مهمة · لا خطة رسمية · لا مراجعة مستقلة؛ افحص الـ`diff` وأكّد التغيير المقصود. **(S1 — صغير):** تغيير دالة معزولة · قاعدة تحقق بسيطة · تعديل واجهة محدود · إصلاح عيب معزول ⇒ تنفيذ مباشر إن سُمح أو **وكيل متخصص واحد**؛ لا سجل مهمة إلزامي ولا خطة رسمية؛ مراجعة ذاتية/تحقق متناسب + فحص يدوي قصير عند التأثير على المستخدم. **(S2 — متوسط):** ميزة على عدة ملفات مترابطة · تغيير عبر طبقتين · اعتمادية/تكامل ⇒ خطة تنفيذ مختصرة · المتخصصون اللازمون فقط · سجل مهمة فقط عند تحقق شرط من `RULE-N219` · مراجعة مستقلة عند وجود خطر تكامل/انحدار · تعليمات اختبار يدوي. **(S3 — كبير/معقد):** ميزة كبرى · سير عمل جديد · تغيير معماري عابر للطبقات · وحدة مالية/مخزنية/تقريرية جوهرية ⇒ سجل مهمة إلزامي + خطة منظمة + تفويض تخصصي + مراجعة مستقلة + قائمة اختبار يدوي + كل بوابات موافقة المالك. **تجاوز الخطر:** الأمان/كلمات المرور/الجلسات/الصلاحيات · الحسابات المالية/المدفوعات/الأرصدة/القيود · كميات المخزون/حركاته · هيكل قاعدة البيانات/سلامة البيانات/الترحيلات · الأسرار/سلاسل الاتصال/النسخ الاحتياطي/البيانات الحساسة · العمليات المدمّرة/الإصدار الإنتاجي ⇒ **ترفع الضوابط تلقائياً** (مراجعة أمنية/مجالية مستقلة وموافقة مالك عند اللزوم) مهما صغر الـ`diff` — وممنوع تخفيض الضوابط لأن التغيير سطر واحد |
| RULE-N219 | **معايير إنشاء ملف المهمة — لا سجل إلزامي لكل تغيير:** يُنشأ سجل `docs/TASKS/TASK-NNN` أو `docs/FEATURES/F-NNN/` **فقط** عند تحقق شرط واحد على الأقل: (1) تنفيذ على مراحل متعددة · (2) عدة وكلاء يحتاجون تنسيقاً مستمراً · (3) العمل يمتد عبر جلسات متعددة · (4) اعتماديات/معايير قبول تحتاج تتبّعاً · (5) المالك يجب أن يوافق على مرحلة محددة · (6) تغيير يحتاج أثر تدقيق رسمي. غير ذلك ⇒ يُنفَّذ بلا إنشاء ملف مهمة، وممنوع إنشاء سجلات فارغة أو خطط مكررة أو وثائق إدارية لمجرد توثيق تغيير تافه. و`RULE-N197`/بوابة 0e تسريان **عند وجود سجل** ولا تفرضان سجلاً لـS0/S1 |
| RULE-N220 | **تفويض انتقائي ومراجعة متناسبة:** لا استدعاء وكلاء فرعيين للتغييرات التافهة · متخصص واحد للمهام الصغيرة المعزولة · عدة متخصصين فقط عند اختلاف المسؤوليات فعلاً · الـOrchestrator يبقى مسؤولاً عن التنسيق والحالة النهائية · فصل التنفيذ عن المراجعة المستقلة عند وجوب الفصل · `mock-qa` تبقى وكيل شهادة Stage A الشرطي (`RULE-N175`). **المراجعة:** S0 فحص الـ`diff` · S1 مراجعة ذاتية وتحقق متناسب · S2 مراجعة مستقلة عند تبرير التكامل/الخطر · S3 مراجعة مستقلة إلزامية · التغيير الحساس مراجعة أمنية/مجالية مستقلة مهما كان حجمه. ممنوع ادعاء نجاح الاختبارات اليدوية إلا إذا نفّذها المالك فعلاً؛ الاختبارات الآلية تخضع لـ`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` (`RULE-N115`/`RULE-N117`) |
| RULE-N221 | **سلطة التعديل المباشر للـOrchestrator — ضمن الصلاحيات القائمة فقط:** يجوز له تصحيح أخطاء توثيق صغيرة · إصلاح مراجع/تسميات بسيطة · تغييرات محدودة منخفضة الخطر مفهومة تماماً · تغييرات تنفيذية صغيرة معزولة **فقط إذا أجازتها صلاحياته الحالية**. **ممنوع توسيع الصلاحيات صامتاً:** إن منعت الصلاحية تعديلاً مطلوباً يحدّد الـOrchestrator الصلاحية الدقيقة ويطلب أضيق تفويض لازم — ولا يفترضه. وممنوع استخدام التعديل المباشر لتجاوز موافقة المالك أو بوابة المرحلة أو تجميد الهيكل أو مسؤوليات المتخصصين. **الوضع الحالي (2026-12-14):** `docs/**` مسموح؛ `AGENTS.md`/`opencode.json`/`.opencode/agents/*` تحتاج موافقة (`ask`)؛ `SalesSystem/**` ممنوع ⇒ إصلاحات S0/S1 في كود المنتج تُفوَّض لمتخصص واحد ما لم يصرّح المالك بتغيير صلاحية ضيق منفصل |
| RULE-N222 | **قواعد التعديل الأدنى والقراءة المركّزة وتشخيص العيب:** **(أ) الحد الأدنى من التعديل:** احفظ الكود والتنسيق القائمين · عدّل فقط الدالة/القسم المتأثر · لا تُعِد كتابة ملف كامل بلا ضرورة · لا تغيّر سلوكاً غير متعلق · احفظ تعديلات المالك القائمة · وضّح سبب أي توسيع قبل التوسع؛ ومراجعة `git diff` موجزة كافية للتغييرات الصغيرة ما لم تكن حساسة. **(ب) القراءة المركّزة:** اقرأ فقط التعليمات المحمّلة + وصف/سجل المهمة الحالية (إن وُجد) + ملفات الهدف المحددة + مرجع مجال واحد عند الحاجة؛ ممنوع مسح المستودع كله افتراضياً أو قراءة كل الفهارس/السجلات التاريخية/إعادة فتح الملفات أو كل تنفيذات طبقة عندما يكفي مثال واحد؛ وعند غموض الهدف ابحث بحثاً ضيقاً ثم **توقف عند كفاية الدليل**؛ وممنوع ادعاء توفير بالتوكنات بلا قياس (`RULE-N195`/`RULE-N196`). **(ج) تشخيص العيب المستهدف:** استخدم بنية بلاغ مختصرة (وصف المشكلة · خطوات إعادة الإنتاج الدقيقة · السلوك المتوقع · السلوك الفعلي · رسالة الخطأ/السجل · الشاشة/الملفات المعروفة إن وُجدت)؛ وفي العيوب الصغيرة افحص الموضع المُبلَّغ أولاً وتتبّع الكود المتعلق مباشرة فقط وحدّد السبب الجذري قبل التعديل ثم عدّل أصغر قسم وافحص الـ`diff`؛ ممنوع تحقيق شامل بلا دليل يوجّه لموضع محدد، وإن نقصت معلومات الإعادة اطلب فقط الحد الأدنى اللازم |
| RULE-N223 | **التوثيق وإعادة استخدام المعرفة والوعي بالتكلفة:** التوثيق بحسب القيمة — التصحيحات التافهة بلا تحديث دائم إلا عند الحاجة؛ الميزات المعنوية تحدّث وثيقة الميزة القائمة؛ القرارات المهمة تُسجَّل في موضعها القائم مع السبب؛ العيوب المتكررة تُسجَّل بجذرها ووقايتها؛ وممنوع تكرار سجلات المهام أو إعادة وصف القاعدة نفسها. **النماذج/التكلفة:** ممنوع تغيير معرّفات النماذج أو الأوضاع أو الاشتراكات أو إعدادات نماذج الوكلاء في هذه السياسة. يُسجَّل لقياس مستقبلي: تعقيد المهمة · عدد الوكلاء المستدعين · عدد الملفات المقروءة · جولات المراجعة · إعادة العمل · الاستهلاك التقريبي إن توفر · جودة النتيجة. لا يُفترض أن أغلى نموذج مطلوب لكل مهمة، وممنوع ادعاء نسب توفير من التقديرات. **مكتبة البرومبتات/المهارات:** افحص البنية القائمة أولاً؛ أنشئ برومبتاً/مهارة قابلة لإعادة الاستخدام فقط إذا كان سير العمل متكرراً ومستقر المتطلبات ويقلل تكرار السياق/التعليمات وله مالك وغرض واضحان؛ فضّل عدداً صغيراً من التدفقات عالية القيمة · لا ملف لكل مهمة · ولا إحياء لأصول Spec Kit أو الوكلاء المتقاعدين |
| RULE-N224 | **الحوكمة المحفوظة — هذه السياسة لا تتجاوز:** `RULE-N216` — الترحيلات ملك المالك وحده ولا `dotnet ef` ولا يمس أي وكيل `Migrations/**` · موافقة المالك على `git add`/commit/push وقواعد Git المدمّرة القائمة · موافقة المالك على القرارات الحساسة والإصدار الإنتاجي · بوابة Stage A/B وشهادات الوضع التجريبي (`RULE-N165`…`RULE-N178`) · حدود الصلاحيات القائمة · معمارية المنتج ومعايير الكود (`AGENTS.md` §2.30) والاختبار اليدوي فقط · **المجلس التحليلي الانتقائي** يُستخدم فقط عند استيفاء معايير الحوكمة (مهندس الحل · ناقد مستقل · منظور المستخدم/الأعمال · قرار الـOrchestrator؛ بلا خلاف مصطنع ولا عيوب مُختلقة، مع تمييز الحقائق المتحققة من الافتراضات والمجهول، وتحديد الجولات، وممنوع للمهام الروتينية/التغييرات التافهة) · حفظ كل تعديلات المالك القائمة |

---

### 2.44 نظام الشركة المصغّرة — جسر التوافق (Team System Bridge) — 2026-12-17

**قرار المالك (2026-12-17):** أُعتمد نظام «شركة مصغّرة» من عشرة موظفين (EMP-001…EMP-010) يعمل كطبقة تنسيق وتوثيق **فوق** الحوكمة القائمة — ليس بديلاً عنها ولا معدّلاً لها. هذا القسم هو **جسر التوافق** بين النظام الجديد والقانون القائم، وتفاصيله التشغيلية في `docs/team/` (التي أُنشئت مع هذا القسم).

**خريطة الموظفين → ملفات الوكلاء ونطاقات الكتابة:**

| الموظف | الاسم/الدور | ملف الوكيل | صلاحية الكتابة |
|---|---|---|---|
| `EMP-001` | Orchestrator (المدير) — **قراءة للملفات (`edit deny`) + أوامر Git العادية فقط بموافقة المالك** | `.opencode/agents/orchestrator.md` | **لا كتابة ملفات**؛ أوامر `git status/diff/log/show/add/commit/push` فقط + استدعاء `agent-maintainer` — يفوّض ويحكم |
| `EMP-002` | محلل المنتج (product-analyst) | `.opencode/agents/product-analyst.md` | `docs/product/**` |
| `EMP-003` | مصمم الواجهة (ui-ux-designer) | `.opencode/agents/ui-ux-designer.md` | `docs/design/**` |
| `EMP-004` | مطوّر سطح المكتب (desktop-developer) = `ui-agent` | `.opencode/agents/ui-agent.md` | `Screens/**` · `Services/Mock/**` (كما هو قائماً) |
| `EMP-005` | مهندس الباك-إند وقاعدة البيانات = `backend-architect` + `database-engineer` | `.opencode/agents/backend-architect.md` · `.opencode/agents/database-engineer.md` | كما هو قائماً (بلا ترحيلات) |
| `EMP-006` | مهندس ضمان الجودة = `code-reviewer` + `mock-qa` — **مراجعة قراءة فقط** | `.opencode/agents/code-reviewer.md` · `.opencode/agents/mock-qa.md` | لا شيء (تقرير فقط — بلا اختبارات آلية) |
| `EMP-007` | أمين الأرشيف والتوثيق (archive-documentation-officer) | `.opencode/agents/archive-documentation-officer.md` | `docs/archive/**` · `docs/CHANGELOG.md` |
| `EMP-008` | منسق المهام (task-coordinator) | `.opencode/agents/task-coordinator.md` | `docs/TASKS/**` · `docs/reports/**` |
| `EMP-009` | مراجع الأدوار والتحسين (employee-improvement-reviewer) | `.opencode/agents/employee-improvement-reviewer.md` | `docs/team/**` |
| `EMP-010` | مطوّر وصيانة الوكلاء والموظفين (agent-maintainer) | `.opencode/agents/agent-maintainer.md` | `.opencode/agents/**` · `docs/team/**` · `docs/prompts/README.md` · `docs/prompts/ROLE-PROMPTS.md` · أوامر Git العادية فقط |

**الأثر على الـOrchestrator (EMP-001):** الكتابة على الملفات ممنوعة (`edit deny`)، ويُسمح له بأوامر Git العادية فقط (`git status/diff/log/show/add/commit/push`) **بموافقة مالك مكتوبة** وباستدعاء `agent-maintainer`، ولا يشغّل `dotnet build/run/test` ولا `dotnet ef`. هذا **يلغي/يقيّد أي تعليم أقدم** يطالبه بالكتابة المباشرة في `docs/**` أو تشغيل `dotnet build` بنفسه: كتابة الوثائق والسجلات وتعديل الوكلاء/الصلاحيات تُنفَّذ عبر `agent-maintainer` (EMP-010) أو الكتّاب المختصين (`task-coordinator` EMP-008 · `archive-documentation-officer` EMP-007 · `employee-improvement-reviewer` EMP-009) حسب الجدول؛ **وأوامر البناء تُطلب من المالك أو من المتخصص المسؤول** ولا ينفّذها المدير.

**الملفات والأدوار الجديدة:** ستة وكلاء جدد (`product-analyst` · `ui-ux-designer` · `archive-documentation-officer` · `task-coordinator` · `employee-improvement-reviewer` · `agent-maintainer`) مسجّلون `S-12`…`S-17` في `docs/prompts/README.md`، مع خريطة EMP في `docs/team/README.md` ونصوص الأدوار في `docs/prompts/ROLE-PROMPTS.md` §5.1. المجلدات الجديدة: `docs/team/` · `docs/product/` · `docs/design/` · `docs/qa/` · `docs/reports/` · `docs/archive/README.md`.

**الحوكمة القائمة محفوظة بالكامل — هذا الجسر لا يلغيها:** `RULE-N115`/`RULE-N117` (الاختبارات الآلية للمخوّلَين فقط ومنع WinForms وقاعدة الإنتاج) · `RULE-N216` (الترحيلات ملك المالك وحده ولا `dotnet ef` ولا مسّ `Migrations/**`) · `RULE-N158`/`RULE-N197` (كاتب واحد لكل ملف وسجل لكل مهمة عند وجوده) · `RULE-N203` (نص الدور ملف مسجَّل) · منع الحذف النهائي · موافقة المالك على المهام الحساسة · بوابة Stage A/B عند انطباقها · قواعد المنتج والمعمارية في هذا الملف.

**بروتوكول بطاقة المهمة والحالات:** قالب بطاقة المهمة في `docs/team/TASK-CARD-TEMPLATE.md`، وبطاقات المهام تعيش في `docs/TASKS/` القائم (`docs/tasks` = `docs/TASKS` على Windows — المجلد واحد). ربط الحالات الجديد بالحالات القائمة: `OPEN` ↔ `open` · `PLANNED` ↔ `open` (مخططة) · `IN_PROGRESS` ↔ `in-progress` · `NEEDS_REVIEW` ↔ `built` · `CHANGES_REQUESTED` ↔ `reviewed` (بطلب تعديل) · `AWAITING_OWNER_APPROVAL` ↔ `awaiting-owner` · `DONE` ↔ `closed`.

**منع الحذف:** ممنوع حذف أي ملف أو سجل — القديم يُؤرشف في `docs/archive/` أو `docs/TASKS/ARCHIVE/` ويُفهرس، ولا يُمسح. **الموافقة النهائية للمالك** على كل عمل حساس أو تغيير سلوك أو إغلاق.

**إنشاء الموظفين وتحسين الأدوار:** أي موظف جديد أو تعديل جوهري في دور قائم يتطلب **موافقة مالك مكتوبة** قبل التنفيذ، ثم تسجيله في `docs/team/EMPLOYEE-REGISTER.csv` + `docs/team/ROLES-REGISTER.md` + ملف تعريف العامل + سجل الأوامر `docs/prompts/README.md` (`RULE-N203`)؛ الكتابة على ملفات الوكلاء والصلاحيات والسجلات تُنفَّذ عبر `agent-maintainer` (EMP-010). مراجعة الأدوار الدورية من `employee-improvement-reviewer` (EMP-009) مقترحات مكتوبة فقط ولا تعدّل أدواراً بلا موافقة.

**الأسبقية عند التعارض:** هذا الجسر يحكم **سير عمل الفريق وتوزيع الكتابة** حيث يخالف تعليمات تنسيق أقدم؛ أما **قواعد المنتج والمعمارية والمالية والأمنية في `AGENTS.md` فتبقى ملزمة** ولا يخفّفها أي بند في نظام الشركة المصغّرة. وعند أي غموض أو عائق: **توقّف وأبلِغ المالك** ولا تجتهد في تجاوز قانون.

### 2.45 بروتوكول الفريق — التوجيه والسؤال السريع (Direction & Quick Question Protocol) — 2026-12-22

**قرار المالك (2026-12-22):** يعمل فريق الذكاء الاصطناعي كفريق عمل واحد يتعاون ويتناقش في المحادثة مع المالك: قبل أي تعديل تُعرض **بطاقة توجيه** تحدد الطبقة والملفات والمسؤوليات، وأي غموض يُحوَّل إلى **سؤال سريع** بخيارات واقتراح. لا يبدأ أي عمل بلا توجيه واضح، ولا تُعدَّل المكبدات افتراضيًا، وبعد الإنجاز يُرفع العمل إلى GitHub.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N228 | **بطاقة التوجيه إلزامية قبل أي تعديل (Direction Card):** يعرض المدير في المحادثة بطاقة توجيه مكتوبة قبل أول تعديل: (1) الطبقة (UI فقط · Backend فقط · تحليل/مكبدات · متعدد مع السبب) (2) الشاشة/الهدف (3) **قائمة مغلقة** بالملفات المسموحة (4) خارج النطاق الممنوع (5) المسؤوليات ومن ينفّذ (6) معيار القبول (7) أمر التحقق (`dotnet build ...` عند تغيّر كود) (8) الإغلاق (`git add` مسارات محددة ← `commit` ← `push origin master`). إن كان الطلب واضحًا 100% يبدأ التنفيذ بعد عرض البطاقة؛ وإن كان فيه أي غموض في الطبقة/الشاشة/السلوك/النطاق **لا يبدأ** حتى يُسأل السؤال السريع ويُجاب. |
| RULE-N229 | **السؤال السريع بالخيارات (Quick Question):** عند أي غموض — أو عند الحاجة لتوسيع النطاق/الخروج من الطبقة وسط العمل — يسأل المدير سؤالًا سريعًا بأداة الخيارات: عنوان قصير + سؤال واضح + **2–4 خيارات**، **الخيار الأول هو الاقتراح «(موصى به)» مع سبب مختصر**، ويُذكر رأي المدير صراحةً («رأيي: …»)، مع إتاحة الخيار الحر «اكتب رأيك». إن اختار المالك رأيًا مخصصًا وما زال غامضًا يُسأل مرة ثانية (بحد أقصى جولتان) ثم تُعرض خلاصة الفهم للتأكيد. **ممنوع الافتراض الصامت أو بدء العمل قبل وضوح الإجابة.** |
| RULE-N230 | **حدود الطبقات ومسؤولياتها (Layer Boundaries):** **UI فقط:** `SalesSystem.Desktop/Screens/**` · `Controls/**` · `Helpers/**` — وممنوع Business/DataAccess/Models/DTO/Services/Mock/Program.cs/Migrations. **Backend فقط:** `SalesSystem.Business/**` · `DTO/**` · `Common/**` · `Models/**` · `DataAccess/Configurations/**` (حسب المهمة) — وممنوع الشاشات/Controls/Helpers/Mock. **تحليل/مكبدات:** `Services/Mock/**` و`MockData` فقط. **تحليل فقط:** قراءة وتقرير بلا تعديل. كل وكيل يعمل داخل الطبقة المحددة في البطاقة فقط، ولا يقرأ/يعدّل ملفات طبقة أخرى إلا بضرورة معلنة في البطاقة وبموافقة المالك؛ وأي حاجة لتوسيع النطاق ⇒ توقّف وسؤال سريع (RULE-N229). |
| RULE-N231 | **المكبدات (Mock) لا تُعدَّل افتراضيًا:** `SalesSystem.Desktop/Services/Mock/**` وملفات `MockData` **خارج النطاق الافتراضي** لكل مهمة UI/Backend. لا تُعدَّل إلا في واحدة من: (1) مهمة تحليل/مكبدات محددة في البطاقة، (2) طلب مالك صريح، (3) خطأ يمنع البناء/التشغيل ولا يُحل بدونها — وفي الحالة (3) تُذكر في البطاقة ويُطلب موافقة المالك أولًا. لا تُعدَّل المكبدات «احتياطًا» ولا في كل مهمة. (هذا لا يلغي بوابات Stage A/B وتغطية Mock القائمة `RULE-N165`…`RULE-N178`.) |
| RULE-N232 | **إغلاق المهمة والرفع إلى GitHub — بموافقة المالك بعد كل مهمة (قرار المالك 2026-12-22):** بعد إتمام المهمة/الإصلاح (وبناء `dotnet build` بـ**0 Errors** إن تغيّر كود) يعرض المدير ملخصًا ثم **يسأل المالك: «هل انتهينا؟ هل نرفع الآن؟»** (سؤال سريع بخيارات: نعم ارفع · لا أكمل تعديل · تراجع) — **ولا ينفّذ commit/push إلا بعد موافقة المالك**. عند الموافقة: `git add` للمسارات المعنية **فقط** ← `git commit` ← `git push origin master`؛ ممنوع `git add -A` وممنوع `--force`. **أُلغي الرفع التلقائي بلا سؤال (الموافقة المطلقة 2026-12-19)** واستُبدل بهذا التأكيد لكل مهمة. ويُختم التقرير بالمسار الرسمي + ما تغيّر + نتائج الاختبارات الآلية (إن انطبقت) + خطوات إعادة الاختبار (`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`). |
| RULE-N233 | **كومِت واحد لكل إصلاح/مهمة قابل للتراجع (Atomic Revertible Commit — قرار المالك 2026-12-22):** كل إصلاح أو مهمة منتهية = **commit واحد مستقل** برسالة واضحة تصف الشاشة/المشكلة والتغيير؛ ممنوع خلط إصلاحين أو طبقتين في كومِت واحد بلا بطاقة متعددة معلنة. الهدف: إذا ظهر خطأ في شاشة بعد الرفع يُلغى تعديلها بـ`git revert <hash>` دون التأثير على غيره. **ممنوع** أي أمر Git مدمّر (`reset --hard` · `clean` · `restore` · `rebase` · `--force`)؛ التراجع يكون بـ`git revert` فقط وبأمر المالك. |
| RULE-N253 | **رؤوس أقلام الخطة التنفيذية إلزامية (قرار المالك 2026-12-23 — `TASK-078`):** كل خطة تنفيذية تُختم إلزامياً بـ**رؤوس أقلام** — ملخص مختصر **سطر لكل بند** (ما الذي سيُنفَّذ) — يعرضه المدير على المالك **قبل** التحويل إلى وكيل التنفيذ، ويعتمدها المالك؛ فلا يُقرأ التفصيل الطويل قبل الرفع. القالب: الهدف · الملفات المغلقة · خارج النطاق · المسؤول · معيار القبول · أمر التحقق · الإغلاق. التفصيل والقالب في `docs/team/DIRECTION-PROTOCOL.md` (§ رؤوس أقلام الخطة التنفيذية). |

> **التفصيل والقوالب والمثال:** `docs/team/DIRECTION-PROTOCOL.md` (ومنها **رؤوس أقلام الخطة التنفيذية** الإلزامية — `RULE-N253`) · **القاعدة الحاكمة:** هذه السياسة تعزّز `AGENTS.md` ولا تلغي أي بوابة قائمة (`RULE-N115`/`N117` · `RULE-N216` · `RULE-N198` · `RULE-N177`/`N178` · Stage A/B · موافقة المالك المسبقة للرفع · منع الحذف) · **خطة الإصدار والاختبار:** `docs/team/RELEASE-OPERATING-MODEL.md` (Mock UI/UX أولًا ثم DB CRUD ثم تثبيت الإصدار) · **مصفوفة الاختبار:** `docs/team/UI-UX-TEST-MATRIX.md`.

---

### 2.46 قانون تاريخ انتهاء الصلاحية وقوالب Excel الموحّدة (Expiry UX & Excel Template Law) — 2026-12-23

**قرار المالك (2026-12-23):** «الصنف ينتهي؟ نعم/لا» يُحدَّد **مرة واحدة** في شاشة الأصناف اليدوية؛ شاشات البيع/الشراء تقرأ البيانات المحفوظة للصنف وتُفعِّل حقل التاريخ تلقائياً بلا سؤال «نعم/لا». وقوالب Excel للاستيراد تعمل كشاشة إدخال موحّدة: قوائم منسدلة وتحقق حقول وحماية للخلايا المقفلة.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N234 | **تعريف الانتهاء في شاشة الأصناف وحدها:** الحقل «الصنف ينتهي؟» في `frmCRUDCProductMaster` عنصر **ComboBox «نعم/لا»** (وليس CheckBox) — الحفظ/التحميل/التصفير كلها من الاختيار، ومصدر الحقيقة الوحيد لكل الشاشات هو `Product.TrackExpiry` المحفوظ في قاعدة البيانات. لا يُسأل المستخدم عن «ينتهي؟» في أي شاشة حركة |
| RULE-N235 | **البيع والشراء — تفعيل تلقائي بلا «نعم/لا» (`frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice`):** `DateTimePicker` بلا `ShowCheckBox`؛ يُفعَّل تلقائياً إذا كان `Product.TrackExpiry = true` (ويُحفظ تاريخه؛ في البيع يُملأ بأقرب تاريخ انتهاء للدفعات إن وُجد وإلا اليوم) ويُعطَّل ويُحفظ `null` إذا `false`. لا كومبو «نعم/لا» ولا CheckBox في شاشات الحركات. حالة الصنف تُقرأ مرة واحدة لكل معرّف صنف وتُكاش (`ProductService.GetByIdAsync` عبر العقد المكتبي القائم) |
| RULE-N236 | **الإدخال المخزني اليدوي (`frmOpeningStock` · `frmAddUpdateInventoryAdjustment`):** ComboBox «هل ينتهي؟» (نعم/لا) بجوار `DateTimePicker` بلا `ShowCheckBox`: لصنف `TrackExpiry = false` الكومبو معطَّل ويثبَّت على «لا» والتاريخ معطَّل؛ ولصنف `true` اختيار «نعم» يفعّل التاريخ و«لا» يعطّله. في التسوية التاريخ إلزامي فقط لسطر الزيادة (`SignedDelta > 0`)؛ وفي بضاعة أول المدة إلزامي لصنف «ينتهي؟=نعم». حالة التفعيل تُدار من دالة مركزية واحدة في كل شاشة |
| RULE-N237 | **قوالب Excel موحّدة عبر البيت الواحد `SalesSystem.Desktop/Helpers/ExcelTemplateStyleHelper.cs`:** كل قالب استيراد (قالب الأصناف في `frmImportProductsExcel` وقالب الأرصدة الافتتاحية في `frmImportOpeningStockExcel`) يحتوي ورقة **«القيم المتاحة»** (جدول لكل عمود: العمود · إلزامي؟ · القيم المتاحة/الصيغة المقبولة · مثال صحيح · أخطاء تُرفض + قائمتا التصنيفات والوحدات المسجلة حالياً وقت تنزيل القالب + ملاحظة إعادة التنزيل)، وقوائم **Data Validation** منسدلة (التصنيف/الوحدة الأساسية/الصنف ينتهي؟ نعم-لا)، وتحقق أرقام (≥ 0 للأسعار/الخصم/نقطة إعادة الطلب والكمية والتكلفة؛ عدد صحيح 0–32767 لنقطة التنبيه بالانتهاء) وتحقق تاريخ لعمود تاريخ الانتهاء |
| RULE-N238 | **حماية حقول القالب للقراءة فقط مثل شاشة الإدخال:** `ProtectSheetWithEditableRange` تُقفل ورقة Excel كاملة وتفتح فقط نطاق الإدخال المسموح: في **قالب الأصناف** صفوف البيانات 4–203 × الأعمدة الـ14 (العنوان/المثال/الرؤوس/التعليمات/القيم المتاحة مقفلة)؛ وفي **قالب الأرصدة الافتتاحية** أعمدة **الكمية الافتتاحية · تكلفة الوحدة · تاريخ الانتهاء** فقط لصفوف البيانات — أما **اسم الصنف** والتصنيف والوحدة والباركود ومعامل التحويل و«الصنف ينتهي؟» والرصيد الحالي والعمودان المخفيان (`ProductId`/`ProductUnitId`) فمقفلة للقراءة فقط (وتُكتب تعبئة آلياً من النظام). قوالب/شاشات جديدة تستهلك `ExcelTemplateStyleHelper` ولا تكرّر التنسيق/التحقق/الحماية (`RULE-N169`…`RULE-N172`) |

> **صياغة صحيحة للخلية:** اسم الحقل في شاشة الأصناف هو **«الصنف ينتهي؟»** فقط (نعم/لا) ولا يُكتب بأي صيغة أخرى. **التحقق:** حالتا البناء في 2026-12-23: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)** (لا تحذير جديد من الملفات المعدَّلة). المراجع العملية: `ExcelTemplateStyleHelper.cs` · `frmImportProductsExcel.cs` · `frmImportOpeningStockExcel.cs` · `frmCRUDCProductMaster.cs` · `frmAddUpdateSalesInvoice.cs` · `frmAddUpdatePurchaseInvoice.cs` · `frmOpeningStock.cs` · `frmAddUpdateInventoryAdjustment.cs`.

> **الحالة:** مطبَّق ومُتحقَّق بالبناء في 2026-12-23 (بانتظار اختبار المالك اليدوي — انظر `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`).

---

### 2.47 قانون عزل المهمة الجديدة وبروتوكول Brief-First & Chat-per-Task — 2026-12-23

**قرار المالك (2026-12-23):** «أي مهمة جديدة تصل أثناء مهمة أخرى لا تنفَّذ في نفس الشات؛ المدير يصدر برومبتاً كاملاً مفصلاً للمهمة الجديدة (الهدف والملفات وكل شيء)، والمالك يفتح شاتاً جديداً يبدأ بـ Plan ثم تنفيذ تدريجي على شاشة تجريبية واحدة — اختبار المالك — ثم يُعتمد النمط كقالب/قانون ويُعمَّم على بقية الشاشات».

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N239 | **مهمة جديدة أثناء مهمة مفتوحة ⇒ شات مستقل Brief-First:** لا تُنفَّذ المهمة الجديدة في شات المهمة الجارية ولا تُخلط معها في نفس التعديل/الـcommit. المدير (EMP-001) يُصدر لها **برومبت تنفيذ كاملاً مفصلاً** قبل أي عمل: الهدف · الطبقة · قائمة الملفات المغلقة · خارج النطاق · المسؤولية · معيار القبول · أمر التحقق · قائمة الاختبار اليدوي · بروتوكول الإغلاق — ويسلّمه للمالك ليفتح به شاتاً جديداً |
| RULE-N240 | **لا تداخل بين المهام ولا على الملفات المشتركة:** لا يبدأ تنفيذ المهمة الجديدة قبل إغلاق/رفع المهمة السابقة، خصوصاً إذا تقاطعتا في ملف واحد. أي ملف يحتوي تغييرات مهمتين غير مرفوعتين يُفصَل قبل الـcommit (لا `git add` يخلط مهمتين) — و`commit` واحد مستقل لكل مهمة قابل للتراجع (`RULE-N233`) |
| RULE-N241 | **دورة المهمة الجديدة إلزامية (Plan → Pilot → تعميم):** يبدأ الشات الجديد بـ **Plan** يُعرض على المالك ويعتمد أولاً؛ ثم تنفيذ **Pilot على شاشة/شريحة واحدة** بقائمة ملفات مغلقة؛ ثم **اختبار المالك اليدوي**؛ وإن كان ممتازاً يُعتمد النمط **قالباً/قانوناً** مُسجَّلاً في `AGENTS.md` (عبر `agent-maintainer`) ثم يُعمَّم على بقية الشاشات على **موجات ≤ 4 وكلاء** (ملف مغلق لكل شاشة) مع بناء وتحقق بعد كل موجة |
| RULE-N242 | **الرفع والتوثيق:** كل مهمة تُرفع بـcommit مستقل بعد اختبار المالك وموافقته الصريحة (`RULE-N232`)؛ كل تعديل معياري يُسجَّل في مكانه الصحيح (§/قاعدة جديدة في `AGENTS.md` + `docs/team/DIRECTION-PROTOCOL.md`) فور إقراره حتى لا يُنسى؛ ولا تُغلق المهمة قبل تقرير نهائي بالمسار الرسمي وقائمة الاختبار اليدوي |

> **ملاحظة:** هذا القانون يحكم **سير العمل وتوزيع الشاتات** ولا يغيّر أي قاعدة منتج/معمارية/مالية/أمنية قائمة (`RULE-N115`/`N117` · `N216` · `N198` · Stage A/B)؛ ويُقرأ مع `RULE-N228`…`RULE-N233` و`docs/team/DIRECTION-PROTOCOL.md`.

---

### 2.48 قانون نوع الرفع وتكرار الدفع وسؤال المالك قبل أي إجراء — 2026-12-23

**قرار المالك (2026-12-23):** «اسألني قبل أي إجراء/خيار. عدّل نظام تطوير الموظفين: اسأل عن **نوع الرفع** — هل هو رفع استثنائي ويُرفع الآن أم لا؟ وفي أغلب الأوقات يُرفع رفعاً عادياً؛ إذا أمرت بتعديلات ترفعها، وإذا رفعت مرة أولى واختبرت ثم عدّلت ورفعت مرة ثانية فهذا طبيعي — عدة مرات رفع عادي.»

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N243 | **اسأل المالك قبل أي إجراء أو خيار غير محسوم:** أي عمل تنفيذي/قرار له أكثر من وجه أو أثر (رفع · دمج · حذف/أرشفة · توسيع نطاق · تغيير سلوك · اختيار طريقة) يُسأل المالك أولاً بسؤال سريع بخيارات واضحة (2–4 خيارات · الأول موصى به مع السبب + خيار حر) ولا يُفترض الجواب صامتاً (`RULE-N229` تبقى سارية) |
| RULE-N244 | **سؤال نوع الرفع إلزامي قبل كل `commit/push`:** يسأل المدير المالك صراحةً: «هل نرفع الآن؟ وهل الرفع **عادي** أم **استثنائي عاجل الآن** أم **لا ترفع الآن**؟» — ويبيّن الملفات والالتزامات ونتيجة البناء/الاختبار؛ لا `commit` ولا `push` بلا جواب المالك |
| RULE-N245 | **تعدد الرفعات أمر طبيعي:** يجوز رفع عدة commits/pushes لنفس المهمة أو لدفعات متتالية بعد اختبار المالك/موافقته (مثال: رفع أول ← اختبار ← تعديل بسيط ← رفع ثانٍ ...) ولا يُعدّ ذلك استثناءً يحتاج تبريراً. كل رفعة تبقى **commit مستقلاً قابلاً للتراجع بـ`git revert`**، وممنوع `--force`/`git add -A`/خلط المهام بلا إذن. «الاستثنائي» هو الرفع بلا اختبار/بلا سؤال أو خلط عدة مهام في رفعة واحدة |
| RULE-N246 | **كومِت الحفظ التلقائي (Checkpoint Commit) واستمرار العمل بلا سؤال متكرر (قرار المالك 2026-12-23):** قبل الاستمرار في أي تعديلات جديدة على ملفات العمل، يُنشئ المدير **commit حفظ** للتعديلات المكتملة/المُتحقَّق منها (بناء 0 Errors إن تغيّر كود) ويستكمل العمل؛ ويجوز له **دفعها (push عادي إلى master)** دون سؤال المالك في كل مرة **إذا لم يوجد تعارض/تداخل مع مهمة أخرى**. يُسأل المالك فقط في الحالات غير الروتينية: (1) وجود تعارض في الملفات أو مهمة جديدة/تقاطع مهام، (2) تغيير نطاق/سلوك أو خيار غير محسوم، (3) طلب اختبار/اعتماد نهائي من المالك، (4) عملية حسّاسة أو مدمّرة. في هذه الحالات الاستثنائية يُطبَّق `RULE-N244` (سؤال نوع الرفع: عادي/استثنائي/لا ترفع). يبقى ممنوعاً `--force` و`git add -A` وخلط المهام، وكل commit مستقل قابل للتراجع (`RULE-N233`) |

> **ملاحظة:** هذا القانون يعزّز `RULE-N232`/`RULE-N233` و`RULE-N239`…`RULE-N242` ولا يلغي أي بوابة (`RULE-N115`/`N117` · `N216` · `N198` · Stage A/B). متى ما أمر المالك بتعديلات ثم أكّد الرفع، يُرفع فوراً بـcommit مستقل؛ وتكرار ذلك مسموح ومعتاد.

---

### 2.49 قانون إطار النافذة وتوسيط عمود المحتوى (Window Chrome & Centered Content Law) — 2026-12-23

**قرار المالك (2026-12-23):** بعد تجربة نمط `frmOpeningStock` والإعجاب به، يُعتمد النمط **معياراً موحداً لكل `frm*`**: إطار نافذة ثابت (`FixedSingle`) بأزرار التصغير/التكبير، وعمود محتوى مُوسَّط أفقياً بعرضه الأصلي مع مساحتين فارغتين متساويتين على الجانبين.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N247 | **إطار النافذة لكل نموذج `frm*`:** كل نموذج `frm*` (عدا `frmMain` قشرة MDI) يُعلن في `*.Designer.cs`: `FormBorderStyle = FormBorderStyle.FixedSingle` + `MaximizeBox = true` + `MinimizeBox = true` — بلا استثناء |
| RULE-N248 | **توسيط عمود المحتوى:** حاوية `TableLayoutPanel` باسم `tlpRoot` (`Dock = Fill`؛ ثلاثة أعمدة **`Absolute 0` / `Percent 100` / `Absolute 0`**؛ صف واحد `Percent 100`) وبداخلها `Panel` باسم `pnlContent` (`Dock = Fill` · `Location = (0,0)` و`Size = ClientSize` في المصمّم · `Margin = Padding = 0` · `BackColor` = خلفية النموذج بنفس الصيغة الحرفية)؛ تُنقل إلى `pnlContent` كل عناصر المستوى الأعلى الأصلية **بنفس ترتيب `Controls.Add`**، ويبقى `Controls.Add(tlpRoot)` وحده في النموذج — مع الحفاظ على `SuspendLayout`/`ResumeLayout`/`PerformLayout`. **قرار المالك 2026-12-24 — صيغة المصمّم:** الأعمدة `Absolute 0` / `Percent 100` / `Absolute 0` (بدل `Percent 50` / `Absolute` = `ClientSize.Width` / `Percent 50`) حتى يوسّع سحبُ حافة النموذج في مصمّم VS المحتوىَ (`pnlContent`) مباشرة بخطوة واحدة. **وقت التشغيل:** `WindowLayoutHelper.Apply` يحوّل الأعمدة إلى `Percent 50` / `Absolute = form.ClientSize.Width` / `Percent 50` للتوسيط عند تكبير النافذة (الكود لم يتغيّر — `ResolveContentWidth` يسقط إلى `ClientSize.Width` لأن الأوسط ليس `Absolute`) |
| RULE-N249 | **ممنوع تغيير أي عنصر داخلي:** لا إحداثيات ولا أحجام ولا ألوان ولا خطوط ولا نصوص ولا أحداث ولا `Anchor` لأي عنصر داخلي في موجة النمط، وممنوع المساس بـ`*.cs`/`*.resx`/`Helpers/**`/`Services/Mock/**`/الباك-إند — النطاق ملفا المصمّم للنموذج فقط. الشاشة المرجعية المعتمدة: `frmOpeningStock` · الاستثناء الوحيد: `frmMain` (قشرة MDI) |

> **التنفيذ والتحقق:** التعديل النمطي يُنفَّذ عبر `ui-agent` بدفعات **≤ 4 شاشات لكل وكيل** (`RULE-N157`)، وبعد كل موجة `dotnet build` بمخرج **0 Errors**. النماذج الأصغر من العرض الأصلي تُوسَّط بعرضها الأصلي (هوامش متساوية)؛ وما دون العرض الأصلي يُقصّ جانبيها (قيد قائم). **الدليل المقيس (2026-12-23):** بناء **0 Errors / 91 Warning(s)** و**72/72 نموذجاً** منفَّذاً على النمط محلياً (اثنان منهما مؤجلان Gate B: `frmPOS.Designer.cs` و`frmImportOpeningStockExcel.Designer.cs`) · **70/72** في commit `7047293` · والتوسيط يُدار مركزياً عبر §2.49 + `WindowLayoutOptions`/`WindowLayoutHelper` (الخيار 1) ويشمل التقارير الـ26 بعد إصلاح `ReportUiStandardizer`.

> **الحالة/التاريخ (2026-12-24):** قرار المالك 2026-12-24 بصيغة أعمدة المصمّم `Absolute 0` / `Percent 100` / `Absolute 0` · التجربة المشهودة: `frmCRUDSupplierPaymentsMaster` (commit `77d843a`) · التعميم الجاري على **69 مصمّماً** في **18 دفعة** (السجل: `docs/TASKS/TASK-083-content-width-follows-form.md`).

---

### 2.50 قانون المراجعة التفاضلية وإعادة فحص الصنف (Delta Review Law) — 2026-12-23

**قرار المالك (2026-12-23):** «ما ثبت سليمًا 100% في مراجعة سابقة لا يُعاد من الصفر؛ وعند كشف عيب في عقد/نمط مشترك يُعاد فحص صنفه فقط + فحص آلي شامل، لا مراجعة الكل».

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N250 | **المراجعة بعد التعديل تفاضلية:** ما حصل على مراجعة سليمة (`PASS` / `0 Blocker · 0 Major`) لا يُعاد فتحه ولا مراجعته من الصفر ما لم يُلمس ملفه أو يتغير عقد/Helper يعتمد عليه؛ يُكتفى بفحص «هل تغيّر؟» (`git diff`/بحث/أمر) وبالاختبار المتناسب |
| RULE-N251 | **عيب العقد/النمط يُفحص كصنف:** إذا كشفت المراجعة عيباً في نمط أو عقد مشترك (مثل Helpers تفترض أن العناصر أبناء مباشرون بينما النمط الجديد يضعها داخل `pnlContent`)، فيُحصر **كل المستهلكين/الملفات المتأثرة بالصنف** ويُصلَح ويُتحقق منهم ككتلة واحدة + عينة ممثلة لكل نمط؛ لا يُكتفى بموضع واحد ولا تُفتح كل الشاشات من الصفر |
| RULE-N252 | **المراجعة النهائية = ثلاث طبقات:** (1) فحص آلي لكل الملفات المتغيرة مقابل النمط/القاعدة (أعداد مطابقة 100%) (2) تدقيق/إصلاح مركّز للفئات المتأثرة فقط (مثل التقارير + Helpers) مع إعادة بناء 0 Errors (3) عيّنة اختبار يدوي من كل نمط. **الملفات المختلطة/المعدَّلة لمهام أخرى لا تُراجع ولا تُصلح ضمن هذه المهمة؛ تُعزل عن الـcommit وتُبلَّغ للمالك** |

> **المرجع:** نشأ من مراجعة `TASK-072` (2026-12-23) التي التقطت Blocker في Helpers التقارير بعد 72/72 تعديل ناجح شكلياً.

---

### 2.51 قانون عرض معرّف قاعدة البيانات في شبكات البيانات — لا ترقيم وهمي (Database ID in DataGridView Law) — 2026-12-23

**قرار المالك (2026-12-23):** «لازم ننزل الرقم الآي دي… من أجل أن الرقم في الداتا جريد فيو يكون الآي دي من قواعد البيانات… ما نستخدمش آي دي عشوائي لترقيم الصفوف… ويتم عرض الـ ID جنب بيانات المنتج… مطبق في كل الشاشات» — قرار واقعي مبني على أرقام السوق: المستخدم يعتمد على معرّف قاعدة البيانات (`TASK-079`).

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N254 | **عمود «الرقم» = المفتاح الأساسي من قاعدة البيانات في كل `DataGridView` تعرض كياناً حقيقياً:** العمود الأول من اليمين (أول عمود في `Columns.AddRange`/`Columns.Add`) بعنوان «الرقم» — أو «رقم الصنف»/«رقم السطر» في شبكات السطور — `ReadOnly` · عرض 55–70 بكسل · توسيط · وقيمته من `Dto.Id` / `DataTable["Id"]` / `ProductId` القادمة من قاعدة البيانات (وفي الـMock من البذور ذات المعرّفات). **ممنوع** اشتقاق المعرّف من ترتيب الصف: `e.RowIndex + 1` · `LineNo = i + 1` · `RowNum = ++rowNumber` · `LayerNo` تسلسلي · أي عدّاد محلي. **سطور المستندات غير المحفوظة:** «رقم الصنف» = `ProductId` دائماً + «رقم السطر» = `LineId` عند وجوده. **التقارير:** لا تُخفى أعمدة المفاتيح الحقيقية (`Id` · `ProductId` · `CustomerId` · `SupplierId` · `InvoiceId` · `ReferenceId` …) بل تُعرض بجانب البيانات. **المستثنيات بسبب موثّق فقط:** شاشة ألوان النظام (`frmChangeSystemColorsSettings`) وشاشة النسخ الاحتياطي (`frmBackup`) لعدم وجود كيان قاعدة بيانات، ورقم صف مصدر Excel في شاشات الاستيراد (`frmImportProductsExcel` · `frmImportOpeningStockExcel`). **السريان:** كل شاشة جديدة تخرج ملتزمة؛ الشاشات القائمة تُرحَّل بالجولات وفق `TASK-079` والجرد `docs/TASKS/TASK-079-grid-id-manifest.md`؛ ومخالفة هذه القاعدة في شبكة معدَّلة = شاشة غير مكتملة (`RULE-N55`). |

> **المرجع:** `TASK-079` · الشاشتان التجريبيتان: `frmListSales` (عمود «الرقم» = `inv.Id`) و`frmOpeningStock` (إزالة «م» + «رقم الصنف» = `ProductId`).

> **تحديث (قرار المالك 2026-12-27 — G6-FU1):** شاشة فاتورة البيع (`frmAddUpdateSalesInvoice`) تُظهر «رقم الصنف» فقط — حُذف عمود «رقم السطر» (`colLineId`) من `dgvItems` فلا يُطلب عرضه في شبكات السطور؛ و`LineId` يبقى في الموديل للربط والإرجاع. (شبكة سطور `frmSalesInvoiceSelection` لم تُمس بعد — تُحدَّث عند أول مساس بها.)

---

### 2.52 قانون توحيد تصميم الشاشات (Unified Screen Layout Law) — 2026-12-23

**قرار المالك (2026-12-23):** توحيد تصميم الشاشات في النظام كله على عيّنة واحدة متوقّعة — ترتيب الكتل والحاويات والأزرار — حتى يتعلّم المستخدم النظام مرة واحدة، ولا استثناء للحوارات والمنتقيات. **التفصيل العددي والقوالب الكاملة في `docs/design/SCREEN-LAYOUT-LAW.md` وحده — لا تُنسخ قيمه الرقمية هنا (`RULE-N169`/`RULE-N174`).**

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N255 | **كل شاشات النظام تتبع عيّنةً واحدة متوقّعة في ترتيب الكتل والأزرار والحاويات، فالمستخدم يتعلّم النظام مرة واحدة. العائلات الثابتة (ستة) والقوالب الملزمة (من أعلى لأسفل):** **`DOC`** (مستندات الإدخال/الحركة): `lblMode` ← `gbToolbar` «أوامر الشاشة» (`flpToolbar`) ← بيانات الرأس ← إدخال السطر ← شبكة السطور + شريط أوامر السطور ← الإجماليات/الملخص — **بلا أزرار في أسفل الشاشة**. · **`LIST`** (شاشات القوائم): `lblMode` ← `gbToolbar` «أوامر الشاشة» ← `pnlFilters`/`gbFilter` (بحث وتصفية + `btnToggleFilters` + `btnClearFilters`) ← `pnlSummary` ← `pnlGrid` ← `pnlFooter` تلميح/حالة فقط بلا أزرار. · **`MASTER`** (البيانات الأساسية المدمجة): `lblMode` ← حقول البيانات ← `gbToolbar`/شريط «أوامر الشاشة» (جديد/حفظ/تعديل/حذف/إعادة تنشيط/تحديث/طباعة/إغلاق) ← `gbFilter` ← `pnlSummary` ← `pnlGrid`. · **`REPORT`** (التقارير): القالب الموحّد القائم عبر `ReportUiStandardizer` + `ReportNavigationHelper` (`RULE-N121` و`RULE-N73`/`N78`). · **`DIALOG`** (الحوارات والمنتقيات): `lblMode` ← المحتوى ← **«أوامر الشاشة» في الأعلى أيضًا** — **قرار المالك 2026-12-23: لا استثناء للحوارات والمنتقيات؛ أزرارها أعلى الشاشة مثل الجميع، وممنوع شريط أزرار سفلي.** · **`SPECIAL`** (شاشات هيكلية/دخول/لوحة تحكم/معاينات طباعة): ترتيبها الثابت الموصوف في `docs/design/SCREEN-LAYOUT-LAW.md` — لا اجتهاد لكل شاشة. **ثوابت إلزامية:** أسماء الحاويات القياسية (`tlpRoot`/`pnlContent` · `lblMode` · `gbToolbar` + `flpToolbar` · `pnlFilters`/`gbFilter` · `pnlSummary` · `pnlGrid`) · ترتيب الأزرار من اليمين لليسار ثابت: (اختيار النمط/النوع إن وُجد) ← الإجراء الأساسي (جديد ثم حفظ/ترحيل) ← الثانوي (طباعة/خيارات) ← الإجراء التحذيري/الإلغاء ← **إغلاق أقصى اليسار** · الألوان والخطوط والمقاسات والحشوات من `ThemePalette`/`GreenThemeHelper` وملف المواصفة حصراً (`RULE-N169`…`RULE-N172`) · نفس اختصارات `KeyboardHelper` · ممنوع صندوق داخل صندوق أو حاوية فارغة (`RULE-N137`) · وممنوع أزرار تنفيذ في أسفل أي شاشة. **الإنفاذ:** كل شاشة `frm*` جديدة أو معدَّلة تُعلن عائلتها وتطابق قالبها؛ المخالفة = شاشة غير مكتملة (`RULE-N55`) وتُرفض في المراجعة. جرد المطابقة في `docs/TASKS/TASK-080-screen-layout-manifest.md`. |

> **المرجع العددي الوحيد:** `docs/design/SCREEN-LAYOUT-LAW.md` (لا تُنسخ قيمه الرقمية في `AGENTS.md` — `RULE-N169`/`RULE-N174`) · **الجرد:** `docs/TASKS/TASK-080-screen-layout-manifest.md`.

> **التاريخ والقرار:** 2026-12-23 — قرار المالك بتوحيد التصميم في النظام كله على عيّنة واحدة، **ولا استثناء للحوارات والمنتقيات — أزرارها في الأعلى**.

---

### 2.53 قانون الفحص المُجزَّأ قبل الإطلاق (Sliced Release Audit Law) — 2026-12-24 (النطاق: `RULE-N256`…`RULE-N258` · `RULE-N261` · `RULE-N262`)

**قرار المالك (2026-12-24):** «افتح شاشة، ابدأ محادثة جديدة، خطّط لأول جزئية فقط» — لا تُخطَّط ولا تُقرأ إلا **شريحة واحدة** في المحادثة: للسرعة والدقة، وأقل وقت، وأقل تكلفة، وبلا تحميل السياق فوق طاقته.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N256 | **شريحة الفحص:** شريحة = **شاشة واحدة بجميع عملياتها** (إنشاء · تعديل · حفظ · ترحيل · إلغاء · حذف/أرشفة · عرض/بحث/تصفية · طباعة/تصدير) من الشاشة حتى `BLL` و`DataAccess` والمعاملة والتقارير المتأثرة والـMock. الشاشات الضخمة (محرر الفاتورة) تُقسَّم **شريحتين متتاليتين** (إنشاء/حفظ/ترحيل ثم إلغاء/قائمة/طباعة). **محادثة واحدة لكل شريحة**، ولا انتقال للتالية قبل إغلاق الحالية. الشاشات الصغيرة/تقارير القراءة فقط يجوز جمع **2–4** في شريحة واحدة (`RULE-N157`) |
| RULE-N257 | **دورة الشريحة الملزمة:** (1) بطاقة توجيه + رؤوس أقلام **للشريحة فقط** (`RULE-N228` · `RULE-N253`) (2) قراءة الملفات المغلقة للشريحة فقط + صف الشريحة في السجل الرئيسي (3) فحص ساكن مستقل عبر `code-reviewer` (+ `mock-qa` عند مساس Mock) (4) عرض العيوب؛ أي إصلاح يحتاج موافقة المالك (5) بناء **0 Errors** إن تغيّر كود (6) مراجعة نهائية (7) قائمة اختبار يدوي عربية (**3–7 خطوات**) يعتمدها المالك (8) سجل شريحة قصير + تحديث **صف واحد** في السجل الرئيسي و`ACTIVE.md` (9) `commit` مستقل بعد سؤال الرفع (`RULE-N232`/`RULE-N244`). **ما لم يُطلب لا يُقرأ ولا يُحلَّل ولا يُخطَّط له** |
| RULE-N258 | **ذاكرة خفيفة وحدود القراءة:** ممنوع قراءة/تحليل أي شريحة مستقبلية أو ملف خارج القائمة المغلقة إلا تبعية معلنة في البطاقة؛ وممنوع مسح المستودع كله. السجل الرئيسي `docs/TASKS/TASK-082-pre-release-audit.md` يحمل **أسماء الشرائح وحالتها فقط** (`scheduled`/`current`/`done`) + مؤشر الشريحة الحالية + صف واحد يُحدَّث عند الإغلاق؛ وسجل كل شريحة **صفحة واحدة** `docs/TASKS/TASK-082-Sxx-<slug>.md`. لا نسخ كود ولا تكرار حقائق (`RULE-N174`). `docs/TASKS/ACTIVE.md` يشير إلى **الشريحة الحالية فقط**. وما مرّ `PASS` لا يُعاد فتحه (`RULE-N250`) |
| RULE-N261 | **مسارات تشغيل برنامج الفحص — ثلاثة + سؤال اختيار (قرار المالك 2026-12-24):** في بداية حملة الفحص (بعد الموافقة على بدء الحملة) يُسأل المالك سؤالاً سريعاً بخيارات 2–4: (1) شات واحد متتابع على مراحل · (2) **شات لكل شريحة + شات تجميع منفصل (موصى به — الافتراضي عند عدم الجواب)** · (3) شاتات متوازية عبر Worktrees للشرائح غير المتداخلة (≤ 4 في الموجة) · (4) مسار مخصص. يُسجَّل اختيار المالك **حرفياً مع التاريخ** في `docs/TASKS/TASK-082-pre-release-audit.md` ويُنسخ في مقدمة برومبت كل شات جديد. **استثناء المسار 1** مضبوط على `RULE-N256` («محادثة واحدة لكل شريحة») بموافقة المالك المعلنة، ولا انتقال لشريحة تالية إلا بعد إغلاق الحالية. **الكاتب الواحد (Single Writer):** في المسارين 2/3 شات الشريحة يكتب/يقرأ ملف شريحته فقط `docs/TASKS/TASK-082-Sxx-<slug>.md` ولا يعدّل السجل الرئيسي `TASK-082-pre-release-audit.md` ولا `ACTIVE.md` ولا `INDEX.md` ولا يجمع سجلات غيره — **وشات التجميع المستقل وحده** يعدّل المركزية بعد اكتمال الدفعة ودمج/اعتماد الـcommits. **التوازي** للشرائح **غير المتقاطعة ملفات/شاشات فقط** (المتقاطعة مثل `S02`/`S03`/`S04` على `frmAddUpdateSalesInvoice` و`S10`/`S11`/`S12` على `frmAddUpdatePurchaseInvoice` متتابعة إلزاماً). التفصيل في `docs/team/DIRECTION-PROTOCOL.md` §2.4. **حدّ الموجة:** لا تُفتح شاتات كل الشرائح المتبقية معاً؛ ≤ 4 شرائح غير متقاطعة لكل موجة، ولا تُبدأ الموجة التالية قبل اختبار الدفعة السابقة (أو awaiting-owner بقرار المالك) ودمج/اعتماد الـcommits وتجميع الدفعة. |
| RULE-N262 | **بطاقة التسليم البشري وملف ملخص الدفعة (قرار المالك 2026-12-24):** كل سجل شريحة `docs/TASKS/TASK-082-Sxx-<slug>.md` يُختم بـ**بطاقة التسليم البشري (Handoff Card)** بالحقول الإلزامية: الشريحة والحالة · مسار التشغيل المختار · ما أُنجز/ما بقي · الملفات والمالك (قائمة مغلقة) · `commit`/الفرع/Worktree · الفحوص والبناء · اختبار المالك اليدوي (الخطوات + النتيجة) · قرارات المالك الحرفية + التاريخ · الفجوات المؤجلة · تحذيرات للمحادثة التالية · الخطوة التالية المقترحة — وأي إنسان أو وكيل جديد يجب أن يتابع الشريحة **من ملفها + بطاقتها وحدها بلا قراءة محادثات سابقة**؛ **الشريحة بلا بطاقة تسليم = غير مكتملة التوثيق**. وملف ملخص الدفعة `docs/TASKS/TASK-082-BATCH-<n>-summary.md` (يكتبه **شات التجميع فقط**) يحمل جدول الشرائح (الحالة/الحكم/`commit`/نتيجة الاختبار) + الفجوات المفتوحة + قائمة اختبار E2E مجمعة + ترتيب الموجة التالية. **والتجميع لا يعلن `closed`/`done`** بلا اختبار مالك يدوي + اعتماد رفع مكتوب. **الرفع الاستثنائي العاجل قبل الاختبار:** يُسجَّل بالتاريخ، وتبقى الشريحة `awaiting-owner` ولا تُعلن `closed/done`، والتجميع يسجّل الاختبار «لم يُنفَّذ — بانتظار»؛ وأي إصلاح لاحق = commit مستقل. القالب في `docs/team/DIRECTION-PROTOCOL.md` §2.4 |

> **بوابات الإطلاق:** كل شريحة `0 Blocker · 0 Major مفتوح` + بناء `0 Errors` (إن تغيّر كود) + اختبار المالك اليدوي ✅ + سجل مُحدَّث. **والبوابة النهائية بعد آخر شريحة:** جميع الشرائح `done` مطابقة لجرد الإطلاق + `0 Blocker · 0 Major` مفتوح في السجل كله + قرار موثّق لكل Minor مؤجَّل + بناء نهائي `--no-incremental` بـ`0 Errors` + شجرة نظيفة `local == origin` + تقرير جاهزية وموافقة المالك. **تُرفق نتائج الاختبارات الآلية المخوّلة حيث تنطبق** (`docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`).

---

### 2.54 أوضاع جلسات العمل (Session Modes) — 2026-12-24

**قرار المالك (2026-12-24):** كل محادثة تعمل في **وضع واحد معلَن** يحدد ماذا تقرأ وماذا تكتب وما بواباتها.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N259 | **إعلان الوضع:** كل محادثة تبدأ بسطر `الوضع: <PLAN \| AUDIT \| PROJECT \| UI-FIX \| DOCS>`. إن غاب الوضع أو كان الطلب غامضاً ⇒ المدير يسأل سؤالاً سريعاً بخيارات (`RULE-N229`) قبل أي قراءة أو تعديل. **الافتراضي عند عدم الجواب = `PLAN`** (قراءة فقط). ممنوع خلط وضعين في محادثة واحدة أو في `commit` واحد؛ وطلب وضع مختلف ⇒ **محادثة جديدة** (`RULE-N239`) |
| RULE-N260 | **جدول الأوضاع (المصدر الوحيد — جدول):** **`PLAN`** — تخطيط/تحليل فقط: بلا تعديل ولا بناء ولا commit. · **`AUDIT`** — الفحص المُجزَّأ وفق §2.53: شريحة واحدة/محادثة؛ مراجعون قراءة فقط؛ إصلاح بعد موافقة المالك؛ سجل شريحة قصير + commit. · **`PROJECT`** — مهمة/ميزة/تعديلات معلقة متعددة الطبقات أو تحضير الإصدار: قائمة ملفات مغلقة + بوابات Stage A/B للميزات الجديدة + مراجعة/`mock-qa`/بناء + سجل `TASK-NNN`. · **`UI-FIX`** — تعديل بسيط على شاشة/واجهة فقط (`Screens/**` · `Helpers/**` — بلا باك-إند ولا Mock إلا بطلب صريح؛ S0/S1 بلا سجل مهمة؛ بناء + commit). · **`DOCS`** — توثيق/أرشيف/سجلات فقط بلا كود |

> **توسيع النطاق:** أي توسيع نطاق داخل الوضع ⇒ سؤال سريع (`RULE-N229`). وأي وضع جديد يحتاج قرار مالك مكتوباً (`RULE-N108`).

---

### 2.55 قانون هوية الافتراضيات وعرض المعرّف (Default Identity & ID Display Law) — 2026-12-27

**قرار المالك (2026-12-27 — `GX-IDENTITY`):** «نحتاج الرقم الـID حقه اللي في قواعد البيانات… نعمل عرض للـID… جنب الاسم… من أجل إن إحنا نربطه الحساب النقدي» · «المحاكاة يجب أن تكون واقعية… لازم نحفظ لو ما نختار أي عميل، نحفظ الـID ونعرضه على الشاشة قدام المستخدم… رقمه واحد… نحطه جنب الاسم حق التكست بوكس صغير… ونستخدمه في الربط في جميع الشاشات… حتى المحاكاة تكون نفس الحقيقة، نفس قواعد البيانات وID والأسماء وكل شيء… لازم يكون مطابق» · «الصناديق إذا كانت المشكلة هذه في الصناديق أو المخازن… إحنا بنتعامل برقم الـID في قواعد البيانات. إيش يعمل لنا الاسم» · «اعتمد… وعمم هذا القاعدة على كل الشاشات… على كل القواعد… كل الحاجات المشابهة… في جميع أنحاء النظام».

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N264 | **الافتراضي النقدي يُرسل بمعرّفه الحقيقي من قاعدة البيانات لا بـ0:** يُقرأ من `SystemSettings` عبر البيت الواحد `DefaultSelectionHelper` (`DefaultCashCustomerId` · `DefaultCashSupplierId` · `DefaultWarehouse` · `DefaultCashBox`) ويُسند في الشاشة ويُرسل في الطلب؛ **0 حالة رجوع فقط عند تعذّر القراءة** (والخدمة تحلّه شبكة أمان — لا يُهمَل الافتراضي في شاشة قادرة على قراءته). **والافتراضي للنقدي فقط:** يُمسح عند التحويل إلى «آجل/مختلط» (بلا مسّ طرف حقيقي مختار) ويُعاد عند الرجوع للنقدي — **بما في ذلك التحويل التلقائي المكتوم للنوع**، فيُعاد الإسناد صراحةً في نهايته. **عرض المعرّف إلزامي:** كل شاشة تعرض عميلاً/مورداً/مخزناً/صندوقاً تُظهر **رقم قاعدة البيانات** مع الاسم — حقل صغير قراءة فقط رمادي (`L-05`: `ReadOnly` + `Enabled = false` + `SystemColors.Control` + `TabStop = false`) بجوار الاسم يُحدَّث من بيت العرض الواحد ويُصفَّر عند الفراغ (`txtCustomerId` · `txtSupplierId` · `txtPartyId`)، والقوائم/الفلاتر بصيغة **«الاسم (الرقم)»** (نفس `DefaultSelectionHelper` — `ApplyWarehouseDefaultAsync` · `ApplyCashBoxDefaultAsync`). **والمحاكاة تطابق هوية القاعدة:** هوية الافتراضيات في المحاكاة = `DbSeeder`: «عميل نقدي» = **1** (والبقية 2..8) · «المورد الافتراضي في النظام» = **1** (والبقية 2..6) · «المخزن الرئيسي» = **1** · «الصندوق الرئيسي» = **1**؛ والمفاتيح معلنة في `MockSettingsDesktopService` (`DefaultCashCustomerId = "1"` · `DefaultCashSupplierId = "1"`) و`MockData.DefaultCashCustomerId = 1` · `MockSuppliersData.DefaultCashSupplierId = 1`؛ وبيانات العرض التجريبية تبقى بعد ذلك (`RULE-N173`). **التعميم:** كل شاشة جديدة أو معدَّلة تخرج ملتزمة، والمخالفة = شاشة غير مكتملة (`RULE-N55`). **مرجع التنفيذ:** `GX-IDENTITY` (2026-12-27) — `docs/QUALITY/MODULES/GX-IDENTITY/SLICE-CARD.md` |

> **المرجع:** `docs/QUALITY/MODULES/GX-IDENTITY/` (SLICE-CARD · ISSUES · TESTS · MANUAL-CHECKLIST) · **البيت الواحد:** `Helpers/DefaultSelectionHelper.cs` · **الدروس:** `L-32` (الافتراضي المتحرك بين أنواع الدفع) و`L-33` (المعرّف الحقيقي وعرضه) — `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md` · **العلاقة بـ§2.51:** `RULE-N254` تحكم عرض الـ`Id` في **شبكات البيانات**، وهذه القاعدة تحكم عرضه في **حقول الطرف/المخزن/الصندوق والفلاتر** وربط الافتراضي بمعرّفه الحقيقي.

---

### 2.56 قانون التنفيذ المغلق بوكيل واحد والبناء الذاتي (Single-Agent Closed Package & Self-Build Law) — 2026-12-27

**قرار المالك (2026-12-27):** «نختصر… بعد ما يخلص التعديل يعمل بيلد سريع ويحل المشاكل… المهمة يتم توكيلها من وكيل إلى وكيل… بدل هذا نعمل له صلاحية وينفذ المهمة كاملة ويرد النتيجة النهائية… مشكلة كبيرة… يقعد وقت طويل ويستهلك الاشتراك. شوف حل».

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N265 | **قائمة مغلقة = وكيل منفِّذ واحد ينفّذها كاملة ويبني ويصلح بنفسه:** (أ) إن كانت كل ملفات الحزمة داخل صلاحيات وكيل واحد ⇒ **وكيل واحد** ينفّذها كلها ولا تُقسَّم على وكلاء متعددين ولا تُوكَّل من وكيل إلى وكيل؛ التقسيم يبقى فقط لإلغاء تقاطع ملفات (`RULE-N158`) أو لمراجعة مستقلة (`RULE-N161`). (ب) الوكيل المنفِّذ المخوَّل (`implement-agent` · `ui-agent`) يملك `shell` لـ`dotnet build *` و`dotnet test *` — **يبني بعد تعديله بنفسه ويُصلح أخطاء ترجمته داخل قائمته المغلقة حتى 0 Errors** قبل التسليم (فلا ينتظر بناء المدير). (ج) `RULE-N159` تُقرأ معدَّلة: البناء الواحد لكل موجة يقوم به المنفِّذ المخوَّل، والمدير لا يبني. **تعديل تاريخي (2026-12-28 — `RULE-N270`):** أُلغي البناء الذاتي المتوازي — انظر `RULE-N270`؛ يبقى (أ) وكيل واحد للقائمة المغلقة و(د) المحفوظات كما هي. (د) **محفوظ:** `git` بموافقة المالك عبر المدير/`agent-maintainer` · `Migrations/**` ملك المالك (`RULE-N216`) · منع WinForms وقاعدة الإنتاج (`RULE-N117`) · المراجعة المستقلة لغير المنفِّذ · تطبيق `RULE-N158` عند تقاطع الملفات. (هـ) **السبب المقيس (2026-12-27 — G7):** توكيل متسلسل بين 3 وكلاء + استدعاء البناء من المالك = 4 جلسات لمهمة واحدة (وقت واستهلاك اشتراك). **التنفيذ:** قسم «Full-package execution & self-build» في `.opencode/agents/implement-agent.md` و`.opencode/agents/ui-agent.md` |
| RULE-N266 | **القراءة الاقتصادية — اقرأ ما تحتاجه فقط (قرار المالك 2026-12-27):** ملفات القائمة المغلقة فقط + مرجعَي توقيع كحدّ أقصى (`grep`) · ملف > 400 سطر ⇒ `grep` ثم `read` بمقطع (`offset/limit`) ولا تُقرأ الملفات كاملة · لا `glob`/بحث في المستودع إلا بنصّ البريف · `SLICE-LESSONS-LEARNED` يُقرأ بسطر موضوعه فقط ولا تُفتح `docs/**` إلا بمرجع محدّد · تجميع القراءات في جولة واحدة بلا إعادة قراءة · توقّف عند كفاية الدليل · **سطر قياس إلزامي في كل تقرير وكيل: «قراءات: N · بحث: M · بناء: K»** · ولا تُلغي `RULE-N195` (الحدّ الأدنى الكافي). القسم في `.opencode/agents/implement-agent.md` و`ui-agent.md`: «Economic reading». |
| RULE-N267 | **أبلِغ بما ترى — لا صمت عن مشكلة ملاحَظة (قرار المالك 2026-12-27):** أي وكيل يلاحظ عيباً/تعارضاً/عائقاً/بطءً (داخل نطاقه أو خارجه) يذكره في قسم ثابت بتقريره «⚠️ مشاكل ملاحَظة» (الملف:السطر · الشدّة · الأثر · إصلاح مقترح) — خارج قائمته لا يُصلح فقط يُبلِّغ · داخل قائمته وما يمنع البناء/التشغيل يصلح بأقل تعديل ويُبلِغ · «رأيت ولم أبلّغ» = نقص تسليم · والمدير يعرض كل ملاحظة على المالك فوراً بخيارات وإصلاح مقترح ويسجّلها في `docs/QUALITY/WORKFLOW-ISSUES.md`. |
| RULE-N270 | **لا بناء متوازٍ — البناء مركزي متسلسل واحد (قرار المالك الدائم — 2026-12-28 · `TASK-093`):** «هذه المشكلة بشكل نهائي يعني يكون نظام العمل هكذا» — (1) **الوكلاء المنفّذون يعدّلون فقط** داخل قائمتهم المغلقة ويسلّمون تقاريرهم **بلا `dotnet build` ولا `dotnet test`**. (2) بعد استلام **كل** تقارير الموجة يُنفَّذ **بناء واحد متسلسل وحيد** بمجلد مؤثرات مشترك واحد (`…\Temp\opencode\ss-artifacts`) — **ممنوع بناءان متوازيان في أي لحظة** وممنوع `ArtifactsPath` متعدد لكل وكيل. (3) أخطاء الترجمة تُوجَّه إلى **وكيل واحد** بقائمة ملفات مغلقة يصلحها ثم يُعاد **بناء واحد**. (4) `dotnet test --no-build` يُشغَّل **بعد** البناء فقط وبالتسلسل. (5) **السبب المقيس (2026-12-28 — G1):** 5 بناءات متوازية بـ`ArtifactsPath` منفصلة أملأت القرص `C:` ⇒ `MSB3027`/`MSB3021` وفشل نسخ مخرجات Desktop وتأخير الموجة. **تاريخ القرار:** 2026-12-28. |

> **المرجع:** `docs/team/DIRECTION-PROTOCOL.md` (§ التنفيذ المغلق بوكيل واحد والبناء الذاتي) · **العلاقة بـ`RULE-N159`:** النص الأصلي يبقى مرجع الموجات (≤ 4 وكلاء/موجة) والتعديل يخصّ **مَن يبني** فقط.
> **P-03 (2026-12-27):** لا تُسلَّم الحزمة المغلقة لوكيل يفتقر صلاحية جزء من ملفاتها — تُوجَّه لوكيل يملك القائمة كاملة (`implement-agent`) من أول مرة بدل توكيل متسلسل.
> **P-01 (2026-12-27):** تعديل `.opencode/agents/**` أو `AGENTS.md` يكون **آخر خطوة** في الجلسة أو في جلسة مستقلة (لأن تعديل ملفات الوكلاء قد يُعيد ربط الجلسة الجارية ويعيدها لدور قراءة فقط)؛ وبعد التعديل يُنبَّه المالك: «أعِد ربط الجلسة/افتح جلسة orchestrator».
> **سجل مشاكل نظام العمل:** `docs/QUALITY/WORKFLOW-ISSUES.md` (`WF-*`).

---

### 2.57 قانون DataBack — إرجاع الاختيار عبر Event/Delegation بلا إعادة تحميل — 2026-12-28 (`RULE‑N268`)

**قرار المالك (2026-12-28):** «…يحتاجون يوصلون البيانات للشاشة… بدون ما يرجع يحمّل البيانات من جديد… نحط الكود في الـUserControl وبقية الكود في الفورم… حطّهم كقوانين عمل… نعمم على الوكلاء» — وبأمر كتابة التوثيق: «توثيق توثيق التفاصيل هذه، علشان ما ننساها… الوكلاء والموظفين يقدروا يعرفوا المعايير هذه… نضبط يلا، نعمم بشكل على الوكلاء».

**المنشأ (مقيس من مرجع المالك `V2_Archive/Version 14/DVLD_System`):**
- `People/frmFindPerson.cs:16-19,29` — `public delegate void DataBackEventHandler(object sender, int? PersonID); public event DataBackEventHandler DataBack;` + `DataBack?.Invoke(this, id)` عند الاختيار (ونفسه `frmAddUpdatePerson.cs:267` · `Users/frmAddUpdateUser.cs:147` · `frmAddNewLocalDrivingLicenseApplication.cs:225`).
- `People/Controls/ctrlPersonCardWithFilter.cs:14-20,110-112,140-151` — المنتقي **يشترك** `frm1.DataBack += DataBackEvent; frm1.ShowDialog();` ← يحمّل مرة واحدة ← **يرفع حدثاً ثانياً بالكائن المحمَّل**: `public event EventHandler<clsPerson> OnPersonSelected;` … `OnPersonSelected?.Invoke(this, PersonInfo)` · ويعرّض `PersonInfo/PersonID` (`:53-60`).
- الطالب: `Users/frmAddUpdateUser.cs:290-294` `ctrlPersonCardWithFilter1.OnPersonSelected += …` — **يستقبل الكائن جاهزاً بلا استعلام ثانٍ**.

**الحالة لدينا (مقيس):** المنتقيات تُرجع عبر **خاصية** بعد `ShowDialog` فقط: `frmCustomerSelection.cs:32` (`SelectedCustomer`) ونظائرها `SelectedSupplier`/`SelectedProduct`/`SelectedInvoice` · والمستدعون: `frmCashDocumentsMaster.cs:2055-2058, 2069-2076, 2567-2581` · `frmAddUpdateSalesInvoice.cs:1523-1533` · ومواضع إعادة قراءة بالخدمة للكائن (مثال `frmAddUpdateSalesInvoice.cs:3150` `_productApi.GetByIdAsync(...)`) تُفحص عند التطبيق.

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N268 | **المنتقي يُرجع الكائن المحمَّل عبر `DataBack` — بلا إعادة تحميل (قرار المالك 2026-12-28):** (1) **كل شاشة اختيار/منتقي** (عميل · مورد · صنف · فاتورة بيع/شراء · مخزن · صندوق …) تُعلن **حدث `DataBack`** من نوع موحّد **`DataBackEventHandler<T>`** (قيمة الحدث = **الكائن المحمَّل كاملاً DTO** لا مجرد `Id`) وتُطلقه **عند الاختيار وقبل إغلاق الحوار** (مع `DialogResult.OK`). (2) **الشاشة/العنصر الطالب يشترك في الحدث قبل `ShowDialog`** ويستهلك الكائن الوارد للتعبئة/الحساب (المتبقي · السقف · السعر · الاسم/المعرّف…) — **ممنوع إعادة قراءة الكائن المختار** من الخدمة (`GetByIdAsync` ونحوه). (3) **استعلام مساند واحد فقط** عند الحاجة لتبعية **غير محمَّلة أصلاً** (مثل «تخصيصات مسودات الغير») — بلا إعادة تحميل الكائن. (4) **شاشات الإضافة/التعديل التي تُفتح من منتقٍ** (مثل إضافة عميل/مورد) تُرجع الكائن المختار عبر **نفس الحدث** — فيُستهلك بلا قراءة ثانية. (5) **البيت الواحد للحدث:** `DataBackEventHandler<T>` في `SalesSystem.Desktop/Helpers/SelectionEvents.cs` — **ممنوع** أن يعرّف كل منتقٍ مفوّضه الخاص (`RULE-N169`/`RULE-N172`). (6) **توافق رجعي:** الخاصية `SelectedX` تبقى مؤقتاً حتى يُحوَّل كل مستدعيها ثم تُوسم/تُزال (`RULE-N102`). (7) **الحكم:** أي منتقٍ جديد يُصمَّم بالحدث من أول مرة؛ وأي مساس بمنتقٍ قائم يُحوّل مستدعيه؛ **المخالفة = شاشة غير مكتملة** (`RULE-N55`). (8) **الاشتراك البرمجي قبل `ShowDialog`** (لا اشتراك في المصمّم لأحداث المنتقيات — لتفادي التكرار/الإنشاء في المصمّم) — العنصر `ctrl*` (`RULE-N67`) يعرّض نفس الحدث للـShell. (9) **المرجع:** `DVLD_System` (`V2_Archive/Version 14/`) — النمط المقيس أعلاه. |

> **ذيل/إحالة:** يُقرأ قبل أي عمل على منتقٍ أو شاشة اختيار. · **المرجع:** `docs/team/DIRECTION-PROTOCOL.md` (§ قوانين العمل الجديدة — DataBack) · **الدرس:** `L-37` في `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md`.

---

### 2.58 قانون التنفيذ التلقائي — لا سؤال إلا في الحسّاس جداً (قرار المالك 2026-12-28 — `RULE-N269`)

**قرار المالك (2026-12-28) — نصّه الحرفي:** «نعم وايضا الآن أنا معي تصحيح واقتراح. يعني شوف كنفذ المصابه. دائما نفذه بشكل تلقائي. لا تسألني إلا في الأمور الحساسة. لأنك أنت دائما تقعد تسأل تسأل وتوقف. وأنا أرجع أقعد أقعد أقعد أراجع قدام الشات. وفي أي حاجة أخرى مشغول بها. في الأمور الحساسة جدا يعني. تلقائيا نفذ المصابه».

| RULE | DIRECTIVE |
|------|-----------|
| RULE-N269 | **التنفيذ التلقائي بلا توقّف لسؤال روتيني (قرار المالك 2026-12-28):** بعد اعتماد المالك خطةً/طلباً واضحاً يكمل الوكيل المنفّذ (والـOrchestrator) المهمة **من أولها لآخرها بلا توقّف ولا سؤال روتيني** — ويشمل ذلك **الرفع التلقائي**: بعد التحقق (بناء `0 Errors` إن تغيّر كود + اختبارات ناجحة + عزل ملفات المالك/المهام الأخرى) ينفّذ `git add` لمسارات المهمة **فقط** ← `commit` **واحد مستقل** (`RULE-N233`) ← `git push origin master` — **بلا انتظار سؤال «هل انتهينا؟ هل نرفع الآن؟»**؛ وبذلك تُستثنى `RULE-N232` و`RULE-N244` في العمل غير الحسّاس (وممنوع `git add -A`/`git add .` وممنوع `--force` وأي أمر Git مدمّر — `RULE-N233`). **يُسأل المالك — سؤال واحد مُجمَّع بخيارات (`RULE-N229`) — في الحسّاس جداً فقط:** الأمان/المصادقة/كلمات المرور/الأسرار · تغيير **سلوك أو قيم** مالية/مخزنية (التعديل المحافظ للسلوك لا يُسأل) · هيكل قاعدة البيانات والترحيلات (`RULE-N198`/`RULE-N216` تبقى للمالك) · الحذف/العمليات المدمّرة (`RULE-N233` — لا Git مدمّر) · توسيع نطاق أو تغيير سلوك غير مطلوب · غموض جوهري يمنع التنفيذ · قرار منتج/مالك جديد. **محفوظ:** الاختبار اليدوي والاعتماد النهائي يبقيان على المالك (`RULE-N117`) — لكن لا يُسأل المالك عن خطوات روتينية (كومِت/رفع عادي · تحديث وثائق/سجلات · متابعة المراحل المعتمدة) ولا يُوقَف العمل عليها؛ و`RULE-N266`/`RULE-N195`/`RULE-N196`/`RULE-N267` تبقى سارية. **سؤال «هل انتهينا؟ هل نرفع الآن؟» لا يُطرح في العمل الروتيني بعد اليوم** (قرار المالك 2026-12-28). |

> **ذيل/إحالة:** يُقرأ قبل أي إغلاق/رفع. · **المرجع:** `docs/team/DIRECTION-PROTOCOL.md` (§ الإغلاق والرفع · § قوانين العمل الجديدة — التنفيذ التلقائي) · **الدرس:** `L-38` في `docs/GOVERNANCE/SLICE-LESSONS-LEARNED.md`.

---

## 3. Enums

> **مقيس 2026-11-20 (`RULE-N195`):** **16** تعداداً في المستودع، مأخوذة حرفياً من ملفات الإعلان — لا من الذاكرة. لا يُضاف تعداد غير معلن هنا، ولا يبقى هنا تعداد محذوف.

```csharp
// ── Common/Enums ────────────────────────────────────────────────
public enum InvoiceStatus : byte { Draft = 1, Posted = 2, Cancelled = 3 }
public enum PaymentType : byte { Cash = 1, Credit = 2, Mixed = 3 }
public enum SaleMode : byte { Retail = 1, Wholesale = 2 }
public enum PaymentMethod : byte { Cash = 1, Cheque = 2, BankTransfer = 3, CreditCard = 4 }
public enum DiscountType : byte { Amount = 0, Percentage = 1 }
public enum DeleteStrategy { Cancel = 0, Deactivate = 1, Permanent = 2 }
public enum AdjustmentType : byte { Surplus = 1, Shortage = 2 }
public enum InventoryAdjustmentType : byte { Addition = 1, Deduction = 2, Correction = 3, Opening = 4 }
public enum InventoryCountStatus : byte { Draft = 1, Posted = 2, Cancelled = 3 }
public enum InventoryTransactionType : byte { Purchase = 1, PurchaseReturn = 2, Sale = 3, SaleReturn = 4, TransferOut = 5, TransferIn = 6, Count = 7, Adjustment = 8, Damage = 9, OpeningBalance = 10, InternalIssue = 11, InternalReceipt = 12 }
public enum InventoryReferenceType : byte { PurchaseInvoice = 1, SalesInvoice = 2, PurchaseReturn = 3, SalesReturn = 4, Transfer = 5, Count = 6, Adjustment = 7 }
public enum UserRole : byte { Admin = 1, Manager = 2, Treasurer = 4, Cashier = 5, WarehouseSupervisor = 6, SalesEmployee = 7, Observer = 8 }

// ── DTO/Enums (عقد الأسلاك) ─────────────────────────────────────
// تعداد الحركة الوحيد هو InventoryTransactionType (أعلاه) — لا تعداد MovementType ثانٍ (أُزيل 2026-11-23 — TASK-033)
public enum InvoiceTypePrint : byte { Sales = 1, Purchase = 2, SalesReturn = 3, PurchaseReturn = 4, Test = 5 }
public enum ImportMode : byte { Insert = 1, Update = 2 }
```

> **⚠️ `UserRole` — القيمة `3` محجوزة ولا يُعاد ترقيمها.** `Accountant = 3` أُزيل بقرار المالك (2026-11-20، `TASK-026`) من `Common/Enums/UserRole.cs` ومن `DTO/Enums/CoreEnums.cs`؛ بقيت القيم الأخرى صريحة كما هي حتى لا تتغيّر دلالة أي صف محفوظ. `UserRole` **وسم جلسة فقط** (`§2.13`)، وتُستهلك منه `Admin`/`Manager` فقط في `UserSession`.
>
> **تعداد محلي في طبقة الواجهة (لا يُدرج في العقد):** `NotificationType` (`Success`/`Error`/`Warning`) في `Desktop/Models/Notification.cs` · `ImportMode` عقدي في `DTO`.
>
> **تكرار قائم مسجَّل (`RULE-N172`، دَين لا يُصلَح الآن):** خمسة تعدادات معلنة مرتين — `InvoiceStatus` · `PaymentType` · `SaleMode` · `DiscountType` · `UserRole` — في `Common/Enums` و`DTO/Enums/CoreEnums.cs`. أي مساس بها مستقبلاً يُوحِّدها في بيت واحد. **و`MovementType` خرج من القائمة نهائياً (أُزيل 2026-11-23 — `TASK-033`):** كان ترقيمه متعارضاً كلياً مع `InventoryTransactionType` (`SaleOut=2` مقابل `PurchaseReturn=2` · `Adjustment=7` مقابل `Count=7`) وصفر مستهلك — فأي إضافة إليه كانت ستُفسد دلالة العمود `tinyint`.

**تعدادات أُزيلت من المستودع (لا تُذكر كأنها موجودة):**

| التعداد | تاريخ الإزالة | السبب |
|---|---|---|
| `CostingMethod` · `DistributionMethod` · `PriceLevel` · `UnitType` · `WarehouseType` · `StockIssueReason` | 2026-11-20 | صفر مستهلك — `TASK-026` |
| `CashTransactionType` | 2026-11-20 | بقية من عصر المحاسبة (لا `CashTransactions` في V1) — `TASK-026` |
| `MovementType` (في `DTO/Enums/CoreEnums.cs`) | 2026-11-23 | صفر مستهلك **و**ترقيم متعارض مع `InventoryTransactionType` على نفس عمود `InventoryTransactions.MovementType` — البيت الواحد هو `InventoryTransactionType` (`TASK-033`) |
| `StockAdjustmentType` · `ChequeStatus` · `SettingsType` | قبل 2026-11-20 | كانت مذكورة هنا بلا إعلان مقابل — استُبدلت بـ`InventoryAdjustmentType` وأُزيلت مع تبسيط V1 |

---

## 4. FORBIDDEN — Never Do These

```text
❌ float / double / real for money or quantity
❌ varchar (always use nvarchar for Arabic-supporting text)
❌ Console.WriteLine (use Serilog)
❌ Direct DB from Desktop
❌ Desktop calling HttpClient / any HTTP endpoint — always call BLL services in-process
❌ Business logic in `Direct*Service` wrappers (they delegate to BLL only)
❌ Throwing exceptions from Services (use Result<T>)
❌ Hard-deleting invoices or users
❌ Editing a Posted invoice
❌ Cascade delete on any FK
❌ new frmXxx() — always resolve from DI
❌ Resolving services outside DI (no `new frmXxx()`, no manual `new` of services)
❌ Async void handlers without try/catch
❌ English user-facing messages (must be Arabic)
❌ Showing exception details directly to users
❌ MVVM: أي صنف `*ViewModel` أو `ICommand`/`RelayCommand` أو إطار ربط (RULE-N109)
❌ Clean Architecture: Domain/Application/Infrastructure/UseCases/MediatR/CQRS/AutoMapper (RULE-N110)
❌ `HttpClient` / `System.Net.Http` / أي نقطة HTTP — التسمية `I*DesktopService` (RULE-N111)
❌ نسخ لون/خط/اختصار/تنقل داخل شاشة بدل استخدام Helpers (RULE-N112)
❌ كتابة دالة/سلوك مشترك داخل شاشة أو نسخه في ملف ثانٍ بدل بيته الواحد (`Helpers/` · `Global Classes/` · `Common/Helpers/` · `Business/Helpers/`) — ولا «إصلاح» نفس السلوك في عدة شاشات (RULE-N169…RULE-N172)
❌ تشغيل أو فتح تطبيق Windows Forms بأي وسيلة من أي وكيل، أو استخدام قاعدة الإنتاج للاختبار، أو كتابة/تشغيل اختبارات آلية خارج المخوّلَين (`backend-architect` / `implement-agent`) و`Test Set` (`RULE-N115`/`RULE-N117` · `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md`)
❌ `MessageBox.Show` أو أي صندوق رسالة خارج `Global Classes/clsDialogs.cs` — البيت الواحد لكل حوار (RULE-N169)
❌ تعديل باك-إند أي وحدة (`Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` · `Migrations/**` · `Seeders/**`) قبل شهادة تغطية الـMock **وموافقة المالك المكتوبة** — حتى في الوحدات القديمة المغلقة (RULE-N177/RULE-N178)
❌ تغيير قيمة افتراضية في لوحة الألوان دون تسجيل قيمتها القديمة في `ThemePalette.RetiredDefaults` (RULE-N189) — يُنتج شاشات مختلطة
❌ كتابة قيمة لون افتراضية خارج `ThemePalette.AllDefinitions` (شاشة · خدمة · `Mock` · مصمّم) — تغيير الألوان مستقبلاً من مكان واحد (RULE-N188)
❌ تعديل هيكل قاعدة البيانات القائم (`DROP` · إعادة تسمية جدول/عمود · تغيير نوع بيانات · تضييق طول · إزالة `FK`/`CHECK`/فهرس · `CASCADE DELETE` · `UPDATE` جماعي يعيد كتابة قيم) — القاعدة تتكيّف مع الكود لا العكس، والزيادة الآمنة وحدها بموافقة مالك مكتوبة (RULE-N198 / AGENTS.md §2.42)
❌ إنشاء أو تعديل أي ملف في `SalesSystem.DataAccess/Migrations/**`، أو تشغيل `dotnet ef migrations add|database update`، أو تنفيذ أي `ALTER`/`CREATE`/`DROP` على القاعدة — **الترحيل عمل المالك وحده**، والوكيل يحدّث `Models/**` + `Configurations/**` ويسلّم جدول التغيير الحرفي (RULE-N216)
❌ ادعاء بلا دليل: «تم / يعمل / كل / غالباً» في تقرير بلا **أمر** و**مخرج** — ولا «كل الملفات» بلا الأعداد الثلاثة ومطابقتها (RULE-N196 / RULE-N201)
❌ كومِت بلا ملف مهمة/ميزة محدَّث **عند وجود سجل** (S2/S3 أو شرط `RULE-N219`)، أو تفويض وكيل بلا ملف مهمة مفتوح عندما يكون مطلوباً (RULE-N197)
❌ بناء شاشة أو خدمة أو كيان محاسبي جديد داخل V1 (دليل حسابات · قيود يومية · سندات قبض/صرف يدوية · خرائط حسابات) — الوحدة مؤجلة إلى V2 بقرار المالك 2026-11-17
❌ أي عمود/حقل/مفتاح إعداد ضريبي في V1 — لا `TaxAmount` ولا `TaxNumber` ولا `TaxRate` ولا `TaxId` ولا `frmVatReport` (أُزيلت نهائياً بأمر المالك 2026-11-18 — `TASK-019`)؛ `NetTotal = SubTotal - DiscountAmount + OtherCharges`
❌ ترقيم صفوف DataGridView بمعرّف وهمي مشتق من الترتيب (e.RowIndex + 1 · LineNo = i + 1 · RowNum = ++rowNumber · LayerNo) أو إخفاء مفتاح قاعدة البيانات في التقارير — العمود الأول «الرقم» = Id الحقيقي من قاعدة البيانات (RULE-N254 / §2.51)
❌ إرسال 0/قيمة رمزية لطرف افتراضي (عميل نقدي/مورد افتراضي) بدل معرّفه الحقيقي من قاعدة البيانات، أو عرض اسم طرف/مخزن/صندوق بلا رقمه (حقل ID صغير · «الاسم (الرقم)»)، أو إبقاء الافتراضي بعد التحويل إلى «آجل/مختلط» — أو هوية محاكاة تخالف `DbSeeder` (RULE-N264 / §2.55)
❌ تقسيم قائمة مغلقة داخل صلاحيات وكيل واحد على عدة وكلاء أو توكيلها وكيلاً بوكيل بلا تقاطع ملفات (RULE-N265 / §2.56)
❌ قراءة ملف كامل (> 400 سطر) أو مسح المستودع أو فتح docs كاملة بلا نصّ بريف عند كفاية مقطع/بحث (RULE-N266 / §2.56)
❌ كتمان عيب/تعارض/عائق لاحظته في تقرير التسليم — «رأيت ولم أبلّغ» (RULE-N267 / §2.56)
❌ بناء متوازٍ من عدة وكلاء أو أكثر من بناء في آنٍ واحد — البناء مركزي متسلسل واحد (RULE-N270 / §2.56)
```

---

## 5. Solution Build

```powershell
# Build entire solution (from SalesSystem directory)
dotnet build .\SalesSystem.slnx

# Build individual projects
dotnet build .\SalesSystem.Desktop\SalesSystem.Desktop.csproj
dotnet build .\SalesSystem.Business\SalesSystem.Business.csproj
dotnet build .\SalesSystem.DataAccess\SalesSystem.DataAccess.csproj
```

---

## 6. Desktop ↔ BLL Service Convention

There is no HTTP surface. Each Desktop data screen talks to the BLL through one `I*DesktopService` interface:

- Interface: `Services/Interfaces/I<Entity>DesktopService.cs`
- Real implementation: `Services/Direct/Direct<Entity>Service.cs` → calls `Business.Interfaces.Services.I<Entity>Service`
- Mock implementation: `Services/Mock/Mock<Entity>DesktopService.cs` → in-memory `MockData`
- Return type: always `Result` / `Result<T>` — never raw values, never exceptions
- Registration: `Program.cs` maps the interface to the mock or direct implementation based on `AppSettings.UseMockData`

---

## 7. Common Helpers (SalesSystem.Common.Helpers)

| Class | Description |
|-------|-------------|
| `Guard` | Guard clauses for input validation — exception-style (fail-fast) and Result-style (business rules) |
| `StringExtensions` | Extension methods for string: `Truncate`, `HasValue`, `ToNullIfEmpty`, `DefaultIfEmpty`, `IsNullOrWhiteSpace` |
| `DateTimeExtensions` | Extension methods for DateTime: `StartOfWeek`, `EndOfWeek`, `StartOfMonth`, `EndOfMonth`, `IsWeekend`, `IsFriday`, `IsSaturday` |
| `FileHelper` | File I/O utilities: read/write/delete files, ensure directories, sanitize file names |

---

## 8. Project File Map

Solution root: `SalesSystem/`

```text
SalesSystem.slnx
├── SalesSystem.Common/               ← Base entities + Enums + Exceptions + Helpers
│   ├── BaseEntity.cs, AuditableEntity.cs, ActivatableEntity.cs, DocumentEntity.cs, LongEntity.cs
│   ├── Enums/                        ← All 22+ enums (InvoiceStatus, PaymentType, etc.)
│   ├── Exceptions/                   ← DomainException, etc.
│   └── Helpers/                      ← Guard, StringExtensions, DateTimeExtensions, FileHelper
│
├── SalesSystem.Models/               ← ~48 domain entities (Product, Customer, SalesInvoice, etc.)
│   └── Accounting/                   ← Account, JournalEntry, JournalEntryLine, etc.
│
├── SalesSystem.DTO/                  ← DTOs + Request/Response models + Result<T>
│   └── Common/Result.cs              ← Result<T> pattern used by ALL services
│
├── SalesSystem.DataAccess/           ← EF Core + SQL Server
│   ├── SalesDbContext.cs             ← Single DbContext
│   ├── UnitOfWork.cs                 ← IUnitOfWork implementation
│   ├── Configurations/               ← Fluent API entity configs
│   ├── Repositories/                 ← Repository implementations
│   ├── Migrations/                   ← EF Core migrations
│   ├── Seeders/                      ← DbSeeder + seed data
│   ├── Security/                     ← DPAPI, password hashing
│   ├── Printing/                     ← QuestPDF print services
│   └── Services/                     ← Data-layer services
│
├── SalesSystem.Business/             ← Business Logic Layer
│   ├── Interfaces/                   ← Business service interfaces
│   │   └── Services/                 ← ICustomerService, ISalesService, IProductService, etc. (BizInterfaces alias)
│   ├── Services/                     ← Service implementations
│   ├── Accounting/                   ← Journal entry automation
│   ├── Helpers/                      ← Business calculation helpers
│   └── Printing/                     ← Print business logic
│
├── SalesSystem.Desktop/              ← WinForms Desktop Client
│   ├── Program.cs                    ← DI container, entry point
│   ├── Screens/                      ← module folders (All Invoices Screens, Products, Customers, Inventory, Reports, Settings, Tools, Users, …)
│   │   ├── All Invoices Screens/     ← كل شاشات الفواتير — الـnamespace يبقى كما هو: SalesSystem.Desktop.Screens.<Module>.Forms (لا يُشتق من المجلد)
│   │   │   ├── Sales/                ← frmAddUpdateSalesInvoice · frmListSales · frmSalesInvoiceSelection
│   │   │   ├── Purchases/            ← frmAddUpdatePurchaseInvoice · frmListPurchases · frmPurchaseInvoiceSelection
│   │   │   ├── Returns/              ← frmListReturns
│   │   │   └── POS/                  ← frmPOS
│   │   ├── Settings/Forms/           ← frmChangeSystemColorsSettings · frmFormatingSetting · frmBackup (نُقلت من Users/Forms — 2026-12-23 · namespace: SalesSystem.Desktop.Screens.Settings.Forms)
│   │   ├── Tools/                    ← أدوات frmMain — بلا frmCalculator (أُزيلت 2026-12-23: أداة الآلة الحاسبة تُفتح من ويندوز عبر calc.exe)
│   │   ├── Products/                 ← frm* forms for products
│   │   ├── Customers/                ← frm* forms for customers
│   │   └── ... (بقية الوحدات: CashBoxes · Categories · Inventory · Reports · Users · …)
│   ├── Services/                     ← Service implementations
│   │   ├── Direct/                   ← Direct*Service wrappers (I*DesktopService → BLL)
│   │   ├── Interfaces/               ← I*DesktopService interfaces
│   │   └── Mock/                     ← Mock*DesktopService + MockData (in-memory, no DB)
│   ├── Controls/                     ← Custom WinForms controls
│   ├── Helpers/                      ← Desktop utility classes
│   ├── Models/                       ← Desktop-specific models (InvoiceLineItem, UserSession, NavigationItem, Notification, SalesLineDto)
│   ├── Printing/                     ← Desktop print handling
│   └── Configuration/                ← App configuration (AppSettings.cs)
│
└── SalesSystem.Tests/                ← Unit tests for Common/Helpers only (owner-owned)
```

---

## 9. Current Module Status

| Module | Status | Desktop Screens | Business | DB |
|--------|--------|-----------------|----------|----|
| Users | ✅ Done | `frmUserMaster`, `frmPasswordChange` | ✅ `UserService` · `AuthService` | ✅ `Users` |
| Roles & Permissions | 🔒 V2 (§2.29) | — (لا `frmRoles`) | — | — (لا كيان `Role`/`PermissionsMask`) |
| Employees | 🔄 Mock فقط | `frmEmployeeMaster` | ❌ لا خدمة BLL | ❌ لا كيان `Employee` |
| Settings | 🔒 V2 (قرار المالك — §2.29 بند 4) | — (لا شاشة — §2.29 بند 4) · **يُستثنى:** `frmBackup` صار في `Screens/Settings/Forms/` (نُقلت من `Users/Forms/` — 2026-12-23، وزر «النسخ الاحتياطي» باقٍ تحت قائمة «الإعدادات») | ✅ `CompanySettingsService` · `StoreSettingsService` | ✅ `SystemSettings` |
| Currencies | 🔒 V2 (قرار المالك — §2.29 بند 4) | — (لا `frmCurrencies`) | ❌ | ❌ |
| Accounting (دليل الحسابات · القيود · السندات اليدوية) | 🔒 **V2 — لا كود في V1** (أُزيل 2026-11-17 · أُغلقت بقاياه 2026-11-18 — `TASK-011` §13 · `TASK-020` §5) | — (لا شاشة) | — (لا خدمة) | — (كتالوج الموديل **33** جدولاً · التصميم في `docs/database-schema-v2-deferred.md`) |
| Customers | ✅ Done | `frmCustomerMaster`, `frmCustomerSelection`, `frmCustomerStatement` | ✅ `CustomerService` | ✅ `Customers` |
| Suppliers | ✅ Done | `frmSupplierMaster`, `frmSupplierSelection` | ✅ `SupplierService` | ✅ `Suppliers` |
| Categories | ✅ Done | `frmCategoryMaster` | ✅ `ProductCategoryService` | ✅ `ProductCategories` |
| Units | ✅ Done | `frmUnitMaster` | ✅ `UnitService` | ✅ `Units` |
| Taxes | 🔒 V2 (قرار المالك — §2.29 بند 4) | — (لا `frmTaxes`) | ❌ | ❌ |
| Warehouses | ✅ Done | `frmWarehouseMaster` | ✅ `WarehouseService` | ✅ `Warehouses` |
| Products | ✅ Done | `frmCRUDCProductMaster`, `frmProductUnitMaster`, `frmProductSelection`, `frmImportProductsExcel` | ✅ `ProductService` · `ProductUnitService` · `ProductImportService` | ✅ `Products` · `ProductUnits` |
| CashBoxes | ✅ Done | `frmCashBoxMaster`, `frmCashBoxTransactions` | ✅ `CashBoxService` | ✅ `CashBoxes` |
| Banks | 🔒 V2 (قرار المالك — §2.29 بند 4) | — (لا `frmBanks`) | ❌ | ❌ |
| Purchases | ✅ Done | `frmListPurchases`, `frmAddUpdatePurchaseInvoice` (**شاشة مستند شراء واحدة بوضعين** منذ 2026-11-18 — `TASK-018`: زرّا اختيار «فاتورة شراء»/«مرتجع شراء» + `btnPickInvoice` في وضع المرتجع) | ✅ `PurchaseService` | ✅ `PurchaseInvoices` |
| Sales | ✅ Done | `frmListSales`, `frmAddUpdateSalesInvoice` (**شاشة مستند بيع واحدة بوضعين** منذ 2026-11-18 — `TASK-017`: زرّا اختيار «فاتورة بيع»/«مرتجع بيع» داخل `flpToolbar` و`SalesDocumentMode` في `Models/`؛ «فاتورة بيع» يُفتح بـ`OpenScreen<T>()` كما كان) | ✅ `SalesService` | ✅ `SalesInvoices` |
| Sales Returns | ✅ Done | **`frmAddUpdateSalesInvoice` في وضع «مرتجع بيع»** (وضع `SaleReturn` — `TASK-017`) + `frmListReturns` للعرض. **`frmSalesReturn` حُذفت نهائياً 2026-11-18** (`RULE-N102`): لا محرّر ثانٍ — الحفظ `ISalesReturnDesktopService.CreateAsync` والترحيل `PostAsync` من الشاشة نفسها | ✅ `SalesReturnService` | ✅ `SalesReturns` |
| Purchase Returns | ✅ Done | **`frmAddUpdatePurchaseInvoice` في وضع «مرتجع شراء»** (`PurchaseDocumentMode.PurchaseReturn` — `TASK-018`) + `frmListReturns`. **`frmPurchaseReturn` حُذفت نهائياً 2026-11-18** (`RULE-N102`) — الحفظ `IPurchaseReturnDesktopService.CreateAsync` والترحيل `PostAsync` من الشاشة نفسها | ✅ `PurchaseReturnService` | ✅ `PurchaseReturns` |
| Receipts (سندات القبض) | ✅ Done | **`frmCustomerReceiptsMaster`** (شاشة مدمجة — `F-004` 2026-11-18؛ حلّت `frmListCustomerReceipts` + `frmAddUpdateCustomerReceipt` المحذوفتين) | ✅ `CustomerReceiptService` | ✅ `CustomerReceipts` |
| Payments (سندات الصرف) | ✅ Done | `frmCRUDSupplierPaymentsMaster` (مدمجة — 2026-12-24؛ استبدلت `frmListSupplierPayments` و`frmSupplierPaymentDialog` المؤرشفتين في `docs/archive/dead-code-2026-12-24/`، و`frmListPayments` أُزيلت سابقاً 2026-12-18 — `docs/archive/deferred-v2-2026-12-18/`) | ✅ `SupplierPaymentService` · `PaymentVoucherService` | ✅ `SupplierPayments` |
| Reports | ✅ Done | **31** نموذج `frm*Report` في `Screens/Reports/Forms/` داخل ستة مجلدات تصنيفية (`Sales/`, `Purchases/`, `Inventory/`, `Financial/`, `CustomersSuppliers/`, `CashBox/`) | ✅ 5 خدمات تقارير (+ Mocks) | ✅ (تقرأ من الجداول القائمة) — ✅ **محقَّق (2026-11-13): 31/31** هيكل مرجعي + تجميع معنون · شريط تنقل معلَن في المصمّم · `loadingPanel` + `ShowLoading` بـ`finally` · تصدير عبر `ExportHelper` (صفر `ClosedXML` محلي) · **47/47** حقل إدخال أبيض `Tahoma` · صفر `SystemColors` وصفر مراجع `Helpers` في المصمّمات · حارس تصدير قائم على عدد الصفوف 31/31 (لا ملف برؤوس فقط) · كميات `N3` ومبالغ `N2` · `ShowLoading` موحّد 31/31 (يُعيد المقدمة + مؤشر الانتظار + `finally`) · صفر `ex.Message` للمستخدم |
| Dashboard | ✅ Done | `frmDashboard` (غلاف) + `ctrlDashboard` — كلاهما مسجَّل في DI (`services.AddTransient<frmDashboard>()` و`services.AddTransient<...ctrlDashboard>()` حسب `RULE-N67`) ويُفتح من `frmMain` | ✅ `DirectDashboardService`/`MockDashboardDesktopService` | ✅ (إحصاءات فوق الجداول القائمة) |
| Inventory (Transfers/Adjustments) | ✅ Done | **15 نموذجاً في `Screens/Inventory/` — كلها مسجَّلة في DI (15/15)**: `frmInventory`, `frmInventoryList`, `frmInventoryBarcode`, `frmInventoryFifo`, `frmListInventoryTransactions`, `frmListInventoryBatches`, `frmListInventoryAdjustments`, `frmAddUpdateInventoryAdjustment`, `frmOpeningStock`, `frmWarehouseTransferNew`, `frmStocktakingNew` + نوافذ الطباعة (`frmStocktakingPrint`, `frmStocktakingPrintAdjustment`, `frmStocktakingPrintCard`, `frmWarehouseTransferPrint`) — **10 تُفتح من قائمة `frmMain`** و5 نوافذ فرعية (محرر التسوية `frmAddUpdateInventoryAdjustment` · 4 نوافذ طباعة) تُفتح من شاشاتها. **حُذفت `frmInventoryAddProduct` (2026-11-15)** لأنها نسخة ميتة لا يفتحها أحد ووظيفتها في `frmCRUDCProductMaster`/`frmOpeningStock` (`RULE-N102`). تحقّق 2026-11-13: `frmStocktakingNew` · `frmWarehouseTransferNew` · `frmInventoryFifo` · `frmInventoryBarcode` مسجَّلة وتُفتح من القائمة | ✅ `InventoryService` · `InventoryBatchService` · `InventoryAdjustmentService` | ✅ `InventoryTransactions` · `InventoryBatches` · `InventoryAdjustments` |
| Expenses | ✅ Done | **`frmExpensesMaster`** (شاشة مدمجة — `F-004` 2026-11-18؛ حلّت `frmListExpenses` + `frmAddUpdateExpense` المحذوفتين) | ✅ `ExpenseService` | ✅ `Expense` (عبر `ExpenseConfiguration`) |
| POS | ✅ Done | `frmPOS` (1371 سطراً) | ✅ `SalesService` (نفس مسار الفاتورة) | ✅ `SalesInvoices` |
| Accounting Engine | 🔒 **V2 — لا كود في V1** (2026-11-17 · بقاياه 2026-11-18) | — (لا ترحيل آلي) | — | — |
| Printing | ✅ Done | نوافذ طباعة داخلية (فاتورة شراء/مخزون) | ✅ `Business/Printing` · `DataAccess/Printing` (QuestPDF) | ✅ |
| System Colors (Theme) | ✅ Stage A + Stage B — 2026-11-15 · ✅ **الجيل الرابع — أخضر أصلي 2026-11-16** | `frmChangeSystemColorsSettings` + `ThemePalette` (**24 لوناً في ست مجموعات** — التحديد والحقل النشط لون واحد `(255,255,180)` + `ColorSuggestionHelper` للاقتراح الذكي) — مسجَّلة في DI وتُفتح من «الإعدادات ← ألوان النظام» · **2026-11-16:** جرّب المالك المحايد ثم الأزرق و«المحاسب سوفت» + تدرّج الشريط، ثم قرّر **العودة الكاملة للأخضر الأصلي وإزالة التدرّج** (§2.19) · `RetiredDefaults` = **53** زوجاً يحفظ كل ما جُرِّب ⇒ وقت التشغيل صحيح في 95/95 مصمّماً بلا مسّها | ✅ `IStoreSettingsService` القائم (بلا خدمة BLL جديدة) + `DirectThemeColorService` | ✅ حفظ حقيقي في `SystemSettings` (فارغ/ترحيل: لا) — يُطبَّق عند الإقلاع |
| Formatting Settings | ✅ Stage A + Stage B — 2026-11-15 | `frmFormatingSetting` (**10 إعدادات في مجموعتين** + معاينة فورية بالمسودة) + `clsFormat` (البيت الواحد: `Definitions`/القيم الحيّة/`Validate`/`ValidateAll`/`TryApplyAll`/المنسّقات) — مسجَّلة في DI وتُفتح من «الإعدادات ← إعدادات التنسيق» | ✅ `IStoreSettingsService` القائم (بلا خدمة BLL جديدة) + `DirectFormatSettingsService` | ✅ حفظ حقيقي في `SystemSettings` (بلا كيان/ترحيل) — يُطبَّق عند الإقلاع |

> **أداة الآلة الحاسبة (2026-12-23):** تُفتح من «الأدوات ← الآلة الحاسبة» عبر `calc.exe` من ويندوز (`Process.Start` بـ`UseShellExecute`) — أُزيلت شاشة `frmCalculator` من المشروع وأُرشفت في `docs/archive/dead-code-2026-12-23/`.

> The former `API` column was removed — there is no HTTP/API layer; every module's Desktop layer goes straight to Business.
>
> **قاعدة:** كل صف في هذا الجدول يُتحقَّق من وجود نموذجه فعلياً في `Screens/<Module>/` قبل ادّعاء «Done» — أسماء لا وجود لها (`frmUsers`, `frmRoles`, `frmSettings`, `frmCurrencies`, `frmTaxes`, `frmBanks`, `frmCategories`, `frmProducts`, `frmWarehouses`, `frmCashBoxes`, `frmSuppliers`, `frmCustomers`, `frmUnits`, `frmSales`, `frmReturns`, `frmReceipts`, `frmPayments`) أُزيلت أو استُبدلت بالاسم الحقيقي (`frm*Master`).
>
> **تحقّق 2026-11-13 (DI + القائمة):** **93 نموذجاً `frm*` آنذاك** في `Screens/**` — كلها مسجَّلة في حاوية DI داخل `Program.cs` (93/93؛ منها ما بالاسم المؤهَّل `Products.Forms.frmProductSelection`) — و`ctrlDashboard` مسجَّل أيضاً (`RULE-N67`). **العدد الحالي 94 نموذجاً `frm*`** (95 بعد الارتفاع بشاشتين، ثم أُزيلت `frmCalculator` في 2026-12-23)، ويُعاد التحقق من اكتمال تسجيل DI والتقاط الفرق في الموجة القادمة (`RULE-N120`). والشاشات التي جرى التحقق منها مسجَّلة في DI وتُفتح من `frmMain` عبر `OpenScreen<T>()`: `frmStocktakingNew` · `frmWarehouseTransferNew` · `frmInventoryFifo` · `frmInventoryBarcode` · `frmImportProductsExcel`.

> **تغطية الوضع التجريبي (2026-11-14 — تدقيق `mock-qa` بعد موجة Auth/Backup):** المصفوفة الكاملة والحكم لكل عقد وكل وحدة والفجوات ودليل المراجعة في **`docs/MOCK-COVERAGE.md` — لا تُنسخ أرقامه هنا** (`RULE-N169`/`RULE-N174`). الحكم الإجمالي **`مؤهل جزئياً — تكافؤ الرفض ناقص`** (كثير من الـMocks لا يرفض بعدُ كمية `0`/المدفوع > الإجمالي/التكرار)، و**لا عقد `غير مؤهل` بعد اليوم**: `IAuthDesktopService` و`IBackupDesktopService` صارا `مؤهل للمراجعة` بدخول `MockAuthDesktopService` و`MockBackupDesktopService`، والإصلاح يبقى داخل الـMock وحده بلا باك-إند (`RULE-N176`).

> **قفل الباك-إند (`RULE-N177`/`RULE-N178`) — 2026-11-14:** لا يُمسّ باك-إند أي وحدة قبل شهادة تغطيتها في `docs/MOCK-COVERAGE.md` **وموافقة المالك المكتوبة** على سلوك الـMock. وبما أن سجل الموافقات في `docs/MOCK-COVERAGE.md` §7 **فارغ (0 موافقات)**، فـ**الباك-إند مقفل لكل الوحدات الآن** رغم إغلاق فجوتي `frmBackup` و`IAuthDesktopService` (`RULE-N177`). الوحدات المغلقة لا تُعاد فتحها بهذه القاعدة: هي تحكم **التغيير التالي** لا العمل المكتمل (`RULE-N178`).

---

## 10. AI Agent Context Guide

### File Priority (read in this order)

| Priority | File | What it contains |
|----------|------|------------------|
| 1 (MUST) | `AGENTS.md` | Architecture, rules, patterns, enums, forbidden list |
| 1a (MUST before delegating) | `docs/prompts/ORCHESTRATOR.md` | **Agent orchestration law (English):** S/M/L sizing · partition algorithm · one-owner-per-file · brief templates per agent · waves and build gates · quality gates · scenario map · commit protocol · report shape · anti-patterns |
| 1b (MUST before any Stage A handover) | `docs/MOCK-COVERAGE.md` | **Mock coverage registry (single source of truth — `RULE-N174`):** 33 data contracts × `Mock*DesktopService` × mock-DI registration × seed source × parity refusals × verdict · the owner's Arabic UI & UX runbook · open coverage gaps and the file owner of each · update protocol. The `mock-qa` agent certifies it (`RULE-N175`) |
| 1c (on demand — when the task needs a domain protocol) | `docs/GOVERNANCE/README.md` | **Governance index:** which file answers which question · **the two standard layers — `GENERAL-STANDARDS.md` (G-01…G-15, valid in any project, copyable as-is) and `PROJECT-STANDARDS.md` (P-01…P-19, this project only, each row citing this file)** and their crosswalk (`STANDARDS.md`) · role definitions (`ROLES.md`) and the canonical role texts (`docs/prompts/ROLE-PROMPTS.md` §3) · file classification · the evidence protocol (`EVIDENCE.md`) · the DB schema freeze (`SCHEMA-FREEZE.md`) · the system-sweep manifest (`SYSTEM-SWEEP.md`). §2.41/§2.42 hold the law; these files hold the protocol. **The prompt carries the path, not the table** — `RULE-N203`; open one file only when the task needs it |
| 1d (MUST before a big task / new feature) | `docs/TASKS/INDEX.md` + `docs/FEATURES/INDEX.md` + **`docs/TASKS/ARCHIVE/INDEX.md`** | **Task & feature memory:** the file of the task being worked on and every previous round of the feature it touches — read them **before** the first line and append a round **before** the last one (`RULE-N197`). **Archive-first:** search the archive index **by file/area name** before reading any code — a matching row tells you which closed record already holds that file's decisions, approvals and known defects, so a current task reads one record instead of sweeping the system (`RULE-N202`). Never restart a feature from zero |
| 1e (MUST before writing a brief) | `docs/prompts/README.md` | **Prompt registry:** every system prompt (**7 agents** — 6 roles + conditional `mock-qa`) + the playbooks (`O-01`…`O-03`) + the ready-to-paste prompts `P-001`…`P-005` — an unregistered prompt may not be used in a delivery (`RULE-N203` rule 5) |
| 2 | `docs/CONSTITUTION.md` | Financial formulas, transaction protocol, non-negotiable rules |
| 3 | `docs/BUSINESS-RULES.md` | Domain-specific business logic rules |
| 4 | `docs/database-schema.md` | **V3** — SQL table definitions, CHECK constraints, indexes (**33 tables = V1 MVP only**) · the deferred tables live in `docs/database-schema-v2-deferred.md` (design reference only — no code) · version map: **V1 (MVP, 33) → V2 (deferred) → V3 (this revision)** |
| 4b | `docs/Inventory.md` | **مرجع المخزون الوحيد** (`RULE-N206`…`N214`): دور كل جدول · الثابت الذهبي · قاعدة الوحدة الأساسية في الاتجاهين + التفكيك الهرمي · مسار الرصيد الافتتاحي · **مسار الخصم FIFO/FEFO وترتيبه المقيس (§12.9)** · سجل العيوب المقيسة وحالتها · استعلامات التحقق في SQL · مرجع التعدادات. **يُقرأ قبل أي عمل على المخزون، ولا تُنسخ أرقامه في أي ملف** (`RULE-N174`) |
| 5 | `docs/PRD-MVP.md` | Full product requirements (reference only — very large) |

### Reference Code (for pattern examples)

`SalesSystem/SalesManagement/` — Owner's own WinForms code for reference on UI patterns.
This is NOT part of the solution build. Use it to understand how the owner writes WinForms code.

### Architecture (NEVER violate)

```text
Desktop (WinForms)  →  BLL Services  →  DataAccess (EF Core)  →  SQL Server

 frm* forms          Result<T>            IUnitOfWork          decimal(18,2)/(18,3)
 GetRequiredService  All logic here       Fluent API           CHECK constraints
 DI resolved         No exceptions        Repositories
     ↓
 I*DesktopService  →  Direct*Service (Services/Direct/)  or  Mock*DesktopService (Services/Mock/)
```

No HTTP, no controllers, no JSON serialization on the data path. If you find yourself importing `System.Net.Http`, you are in the wrong layer.
