# TASK-032 — إزالة `Products.MinSalePrice` (عمود ميت بلا مستهلك)

| الحقل | القيمة |
|---|---|
| `ID` | `TASK-032` |
| `الحجم` | **S** — ملفان في الكود (كيان + تهيئة) + مراجعة 4 شاشات أصناف وإصلاح عيوبها · صفر تغيير عقد |
| `المرحلة` | `—` (إزالة هيكل/عمود بأمر مالك مكتوب — لا شاشة جديدة ولا حفظ حقيقي) |
| `الحالة` | **منفَّذ في الكود + ترحيل المالك مولَّد — بانتظار تشغيل الترحيل وبناء المالك واختياره** |
| `التاريخ` | `2026-11-21` · تحديث `2026-12-15` |
| `الموكلون` | `database-engineer` (كيان + تهيئة) · `explore` (تدقيق 4 شاشات) · `ui-agent` ×6 (إصلاح عيوب الشاشات + الـMock + إغلاق ملاحظات المراجعة) · `code-reviewer` ×1 (مراجعة + تحقق) · `Orchestrator` (السجلات) |

## أمر المالك (حرفياً)

1. «I want to remove MinSalePrice column from all Product Table C:\Users\ALlahabi\Desktop\Sales Management System\SalesSystem\SalesSystem.DataAccess\Configurations\ProductConfiguration.cs and review @docs/database-schema.md update code» — 2026-11-21
2. «and also update all Product code C:\Users\ALlahabi\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\Screens\Products\ use many subagents for work fast» — 2026-11-21

## القياس قبل التنفيذ (`RULE-N195`)

| ما قيس (بالأمر) | النتيجة |
|---|---|
| `MinSalePrice` في `SalesSystem/**` (قبل التعديل) | **9 مواضع في 6 ملفات** — `Models/Product.cs` (3) · `Configurations/ProductConfiguration.cs` (1) · `Migrations/` (3 ملفات مُولَّدة) · `docs/database-schema.md` (1) |
| `minSalePrice` في `Business/**` | **صفر استدعاء يمرّر قيمة** — `ProductService.CreateAsync/UpdateAsync` و`ProductImportService` تنادي `Product.Create/Update` بـ**وسائط مسمّاة** |
| مستهلك في `DTO/**` أو `Desktop/**` | **صفر** — لا حقل في `ProductDto` ولا في `Create/UpdateProductRequest` |
| فرض «أدنى سعر بيع» في مسار البيع | **صفر** — العمود **لا يُقرأ في أي مسار** بعد كتابته عند الإنشاء |
| تعريف العمود | `decimal(18,2) NOT NULL DEFAULT 0` في `ProductConfiguration` |

**الخلاصة المقيسة:** العمود **ميت بالكامل** — يُكتب ولا يُقرأ ⇒ إزالته **صفر أثر سلوكي**.

## التصميم المعتمد

| الطبقة | القرار | الحالة |
|---|---|---|
| `Models/Product.cs` | إزالة الخاصية `MinSalePrice` + وسيط `minSalePrice` من `Create` و`Update` + فحص `if (minSalePrice < 0)` + الإسناد | ✅ منفَّذ |
| `DataAccess/Configurations/ProductConfiguration.cs` | إزالة سطر `builder.Property(p => p.MinSalePrice)…` — الملف بلا تغيير آخر | ✅ منفَّذ |
| `DTO` · `Direct` | **لا مساس** — صفر مرجع (مقيس) | — |
| `Services/Mock/MockProductDesktopService.cs` | `ResolveBarcodeAsync` عند «غير موجود» يُرجع `ErrorCodes.NotFound` (سطر 81) — تكافؤ مع `ProductUnitService` | ✅ منفَّذ |
| `DataAccess/Migrations/**` | **المالك وحده** (`RULE-N216`) — ولّد `20261121062951_RemoveProductMinPirceColumn.cs` (`DropColumn MinSalePrice` + `Down` يعيدها `DEFAULT 0`) | ✅ عند المالك |
| `Screens/Products/**` | تدقيق مقيس لكل شاشة ثم إصلاح العيوب المُثبتة داخل ملفات الشاشة نفسها + إغلاق ملاحظات المراجعة | ✅ أُنجز |
| `docs/database-schema.md` | §3.2 `Products`: 15 عموداً بدل 16 · سطر في §11 · تصحيح ادعاء «صفر ملف ترحيل» | ⚠️ **محجوب صلاحياً** — الكتابة على الملف مرفوضة في جلسة الـOrchestrator |

## أثر الهيكل (Schema impact) — `RULE-N198` / `RULE-N216`

إزالة **من الكود** فقط. الترحيل وُلِّد من المالك: `20261121062951_RemoveProductMinPirceColumn` (يحذف `Products.MinSalePrice`).

```sql
-- للمالك وحده، بعد نسخة احتياطية كاملة
ALTER TABLE [Products] DROP COLUMN [MinSalePrice];
-- رجوع:
-- ALTER TABLE [Products] ADD [MinSalePrice] decimal(18,2) NOT NULL CONSTRAINT [DF_Products_MinSalePrice] DEFAULT (0);
```

## تدقيق شاشات الأصناف الأربع (مقيس — `explore`، قراءة فقط)

| الشاشة | عيوب التدقيق | Blocker | Major | Minor | الحالة 2026-12-15 |
|---|---|---|---|---|---|
| `frmCRUDCProductMaster` | 5 | 0 | 2 | 3 | ✅ أُصلحت الخمسة |
| `frmCRUDCProductUnitMaster` | 2 | 0 | 1 | 1 | ✅ أُصلحت (كانت على القرص) |
| `frmImportProductsExcel` | 3 | 0 | 1 | 2 | ✅ أُصلحت (الـMajor كان مُصلحاً أصلاً) |
| `frmProductSelection` | 4 | 1 | 1 | 2 | ✅ أُصلحت + 4 ملاحظات مراجعة |
| **الإجمالي** | **14** | **1** | **5** | **8** | |

- **صفر مرجع** لـ`MinSalePrice`/`TaxAmount`/`TaxNumber`/`ProductPrices` في الشاشات الأربع (مقيس).
- **فرق مفتوح مُبلَّغ (ليس من هذه الشاشات):** `MockProductDesktopService.GetByBarcodeAsync` يُرجع فشلاً بلا رمز، مقابل `ProductService.GetByBarcodeAsync` (`ValidationError` للفارغ · `NotFound` لغير الموجود) — **صفر شاشة تستدعيها اليوم**، يُصلح في شريحة مستقلة عند أول مستهلك.

## المراجعة المستقلة (`code-reviewer`، قراءة فقط — 2026-12-15)

**الحكم الأول:** CHANGES REQUESTED — 0 Blocker · 3 Major · 5 Minor · **Security Pass: NOT TRIGGERED**.
- **Major منها 2 خارج الشريحة** (تعديلات قائمة من جولات أخرى في الشجرة: تلوين `grpMainUnit`/`pnlButtons` في مصمّم الرئيسية، وعمودا «أنشأه/آخر تعديل» في شبكة الوحدات) — **لم تُمسّ**.
- **Major 1 + Minor 5,6,7,8** تخص الشريحة → أُغلقت في موجة ثانية (وكيلان متوازيان):
  1. `frmProductSelection`: ملكية `Enter` للشبكتين — `AcceptButton = _PrimaryActionButton()` في المُنشئ (83) + `_WireGridEnterOwnership()` (84، 115-120: `Enter ⇒ AcceptButton = null` · `Leave ⇒ AcceptButton = _PrimaryActionButton()`) بنمط `frmInventory.cs:120-123,154-161`.
  5. `frmProductSelection`: بناء جدول الأصناف وربط الشبكة والملخص داخل فرع `IsSuccess` وحده (فشل التحميل يُبقي الصفوف السابقة) + `_unitsByProduct.Clear()` عند نجاح التحميل (195).
  6. `frmProductSelection`: `IsSuccess && Value == null` في الوحدات يُعامل كفشل (`_unitsLoadFailed = true` + رسالة عربية).
  7. حراسة `DataView` بلا جدول في `_ApplyFilter` بالشاشتين: `frmCRUDCProductMaster.cs:446` و`frmCRUDCProductUnitMaster.cs:403` (`?.Table is null` بدل `is null`).
- **ملاحظات مؤجلة مُعلنة:** (أ) مصمّمات أُعيد تسلسلها بصيغة `Color.FromArgb` المختصرة (`frmImportProductsExcel.Designer.cs` · `frmCRUDCProductUnitMaster.Designer.cs`) — من جولة أخرى، مخالفة `RULE-N204` قائمة تُعالج في موجتها؛ (ب) `_unitsByProduct` كان كاشاً قديماً — أُغلق في البند 5.
- **تحقق ثانٍ (متابعة المراجع):** يُسجَّل نتيجته عند وروده.

## الجولات

### الجولة 1 — 2026-11-21
- **الموجة 1** (متوازية): `database-engineer` أزال `MinSalePrice` من `Models/Product.cs` و`ProductConfiguration.cs` · `explore` أنتج تدقيق الشاشات الأربع (14 عيباً).
- **تحقق:** `MinSale` في الملفين = **0** · صفر استدعاء يمرّر `minSalePrice`.
- **الموجة 2:** فشلت الجلسات الأربع بحد الاستخدام الأسبوعي للنموذج.

### الجولة 2 — 2026-12-15 (إعادة القياس)
- `MinSalePrice` غائب من `Models/**` و`Configurations/**` (المتبقي في `Migrations/**` فقط) · المالك ولّد `20261121062951_RemoveProductMinPirceColumn.cs` · `frmCRUDCProductUnitMaster` مُصلح على القرص.
- أُعيد إطلاق ثلاثة `ui-agent` متوازين.

### الجولة 3 — 2026-12-15 (اكتمال الوكلاء)
- **`frmCRUDCProductMaster` — 5 إصلاحات:**
  1. `txtMainUnitBarcode_KeyDown`: الإضافة السريعة فقط عند `ErrorCodes.NotFound` (1412)؛ أي رمز آخر ⇒ `clsDialogs.Error` + التركيز يبقى في الباركود.
  2. `DecimalPlaces = 2` على `numMainUnitCostPrice` (399) · `numMainUnitSalePrice` (418) · `numMainUnitMaxDiscount` (454).
  3. `DecimalPlaces = 3` على `numReorderLevel` (266).
  4. `UpdateProductRequest` يمرّر `current?.ImagePath` (1036) بدل `null` (`CreateProductRequest` بقي `null` — سليم).
  5. فشل `_LoadProductsAsync` يُبقي صفوف الشبكة (إعادة البناء/الربط داخل فرع النجاح).
- **`frmImportProductsExcel`:** الـMajor كان مُصلحاً أصلاً (`ErrorCodes.NotFound` وحده = باركود حرّ — 382) · حُذف `dgvPreview_CellValueChanged` الميت ووصله + `ReadOnly = true` على أعمدة المعاينة العشرة + إزالة معامل `manualEdit`.
- **`MockProductDesktopService.ResolveBarcodeAsync`:** «غير موجود» يحمل الآن `ErrorCodes.NotFound` (81) — تكافؤ مع الحقيقي.
- **`frmProductSelection`:** `WireEnterAsTab(gbFilter, _PrimaryActionButton)` (66) محل الأحادي · `_PrimaryActionButton()` تُعيد `null` داخل الشبكتين · `_productsById.Clear()`/`_stockByProduct.Clear()`/`_units.Clear()` داخل فروع النجاح · `_unitsLoadFailed` يُضبط في `catch` ويُعاد ضبطه في الخروج المبكر · مسار خروج مبكر `_unitsProductId == productId`.

### الجولة 4 — 2026-12-15 (المراجعة + إغلاق ملاحظاتها)
- المراجعة المستقلة = CHANGES REQUESTED (0 Blocker · 3 Major · 5 Minor؛ اثنان من الـMajor خارج الشريحة).
- أُغلقت ملاحظات الشريحة: ملكية `Enter` للشبكتين (83-84 · 115-120) · جدول الأصناف داخل فرع النجاح + `_unitsByProduct.Clear()` (195) · `Value == null` كفشل في الوحدات · حراسة `?.Table is null` في `_ApplyFilter` بالشاشتين (446 · 403).
- **لم يُشغَّل `dotnet build`** — `shell` مرفوضة في جلسة الـOrchestrator (`RULE-N117` يمنع الوكلاء من البناء) ⇒ **البناء على المالك**: `dotnet build .\SalesSystem.slnx` (المتوقَّع 0 Errors).
- **`docs/database-schema.md` لم يُحدَّث من الجلسة** (الكتابة على الملف مرفوضة): الفروق المطلوبة — سطر 303 (`الأعمدة: 16` ⇒ **15**) · سطر 10/39/889/920 (ادعاء «صفر ملف ترحيل» صار غير صحيح: 9 ملفات) · سطر في §11 لـ`MinSalePrice` · صف في §9.
