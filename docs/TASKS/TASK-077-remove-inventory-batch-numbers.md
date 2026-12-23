# TASK-077 — إزالة رقم الدفعة/رقم التشغيلة بالكامل (اعتماد على ID)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-077` |
| العنوان | إزالة رقم الدفعة/رقم التشغيلة بالكامل (اعتماد على ID) — UI + Backend + Mock + توثيق |
| الحجم | `L` — متعدد الطبقات (Models · DTO · Common · DataAccess DbContext/Configurations/Seeder · Business · Mock · Desktop شاشتان · توثيق)؛ السبب: تغيير عقد دفعات المخزون وحذف `BatchNo`/`SupplierBatchNo` + حذف `InventoryTransactionLines.BatchNo` النصي + **جدول ربط جديد `InventoryTransactionLineBatches`** + إضافة FK اختياريين على `InventoryBatches` |
| الطبقة | **متعدد الطبقات (بلا Stage A/B)** — `Models/**` · `DTO/**` · `Common/**` · `DataAccess/SalesDbContext.cs` + `DataAccess/Configurations/**` + `DataAccess/DbSeeder.cs` · `Business/**` · `Desktop/Services/{Interfaces,Direct,Mock}/**` · `Desktop/Screens/Inventory/Forms/frmListInventoryBatches.*` و`frmInventoryFifo.*` · `docs/database-schema.md` · `docs/Inventory.md` · `AGENTS.md` (نص `RULE-N210`/`RULE-N207` — بموافقة المالك) — بموافقة المالك المكتوبة (§8) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — 🔄 جولة 3 — بُني (0 Errors / 91 Warning) ورُوجع (0 Blocker · 1 Major · 8 Minor؛ أُغلق الـMajor والـMinor #5/#7) — ⏳ الترحيل للمالك (`RULE-N216`) + اختبار المالك + الرفع بانتظار موافقته |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` (جولة 2) |
| الأولوية | عالية (قرار مالك — تبسيط الدفعات بالاعتماد على الـID) |
| الحساسية | **حساسة** — مخزون + هيكل بيانات (إزالة أعمدة/فهرس + إضافة FK اختياريين + جدول جديد) — بموافقة مالك مكتوبة (§8) |
| الموظف الأساسي | (يُثبت عند التفويض — EMP-001) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) عند الحاجة |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | الملفات المغلقة (§2) + تحديث `docs/database-schema.md` و`docs/Inventory.md` (+ `AGENTS.md` بموافقة المالك) + سجل التسليم (§11) |

## 1. الهدف / المشكلة
رقم الدفعة/رقم التشغيلة (`InventoryBatches.BatchNo` و`SupplierBatchNo`) حقلان مُتكرِّران لا يحتاجهما النظام بعد اعتماد المعرّف `Id` مرجعاً وحيداً للدفعة. الهدف: **إزالتهما نهائياً** من الكيان والـDTO والتهيئة والبذرة والـBLL والـMock وشاشتي `frmListInventoryBatches` و`frmInventoryFifo`، وربط الدفعات بسطور المستندات عبر **FK اختياريين** (`InventoryAdjustmentLineId` و`SalesReturnLineId`) على `InventoryBatches`، وحذف `DocumentSequenceKeys.InventoryBatch`، وتحديث التوثيق (`docs/database-schema.md` · `docs/Inventory.md`).

**قرار المالك بعد الاستيضاح (2026-12-23 — §8، يحلّ محلّ بند «إبقاء `InventoryTransactionLines.BatchNo`»):** «الأرقام صحيحة مش نص… عبارة عن أرقام دفعات مثل 1 2 3» ⇒ **يُحذف عمود `InventoryTransactionLines.BatchNo` النصي نهائياً** (ومن `InventoryTransactionLineDto` و`CreateInventoryTransactionLineRequest`)، وتُخزَّن ربط الدفعات **كأرقام صحيحة فقط** عبر **جدول ربط جديد `InventoryTransactionLineBatches`**:
- `Id int PK` · `InventoryTransactionLineId int FK → InventoryTransactionLines(Id)` · `InventoryBatchId int FK → InventoryBatches(Id)` · `Quantity decimal(18,3)` + CHECK `Quantity > 0`.
- عند الخصم: كل تخصيص `(BatchId, Quantity)` يُسجَّل صفاً في جدول الربط؛ وعند الإلغاء تُقرأ الصفوف ويُعاد `IncreaseRemaining(Quantity)` على `InventoryBatches` بالـ`Id` مباشرة.
- **`InventoryBatches.Id` هو «رقم الدفعة» الوحيد (1, 2, 3…).**

**الترحيلات للمالك وحده** (`RULE-N216`) — الوكلاء لا يولّدون ولا يشغّلون ترحيلاً.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- **المدخلات/المراجع:** `AGENTS.md` (`RULE-N206`…`RULE-N217` · `RULE-N169`…`RULE-N172` · `RULE-N198` · `RULE-N216` · `RULE-N230`) · `docs/Inventory.md` · `docs/database-schema.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/TASKS/TASK-046-batch-expiry-date.md` · `docs/TASKS/TASK-074-fefo-fifo-policy.md`.
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  1. `SalesSystem/SalesSystem.Models/InventoryBatch.cs` — إزالة `BatchNo` و`SupplierBatchNo` + إضافة `InventoryAdjustmentLineId` و`SalesReturnLineId` (FK اختياريان) وتحديث `Create`/الطرق المرتبطة.
  2. `SalesSystem/SalesSystem.Models/InventoryTransactionLine.cs` — إزالة خاصية `BatchNo` النصية وربط التخصيصات (`InventoryTransactionLineBatch`).
  3. **`SalesSystem/SalesSystem.Models/InventoryTransactionLineBatch.cs` (جديد)** — كيان الربط: `Id` · `InventoryTransactionLineId` · `InventoryBatchId` · `Quantity` (`decimal(18,3)`).
  4. `SalesSystem/SalesSystem.Models/InventoryAdjustmentLine.cs` و`SalesSystem/SalesSystem.Models/SalesReturn.cs` — العلاقة العكسية إن لزمت (قراءة/إضافة Navigation فقط).
  5. `SalesSystem/SalesSystem.DataAccess/SalesDbContext.cs` — إضافة `DbSet<InventoryTransactionLineBatch>`.
  6. `SalesSystem/SalesSystem.DataAccess/Configurations/InventoryBatchConfiguration.cs` — إزالة تهيئة/فهرس `BatchNo` و`SupplierBatchNo` (`IX_InventoryBatches_BatchNo`) + تهيئة علاقتي الـFK الاختياريين.
  7. `SalesSystem/SalesSystem.DataAccess/Configurations/InventoryTransactionLineConfiguration.cs` — إزالة تهيئة `BatchNo` النصي (إن وُجدت) وربط التخصيصات.
  8. **`SalesSystem/SalesSystem.DataAccess/Configurations/InventoryTransactionLineBatchConfiguration.cs` (جديد)** — الجدول والمفاتيح الأجنبية و`CHECK (Quantity > 0)` والفهارس.
  9. `SalesSystem/SalesSystem.DataAccess/Configurations/{InventoryAdjustmentLineConfiguration,SalesReturnConfiguration}.cs` (أيّهما موجود) — العلاقة العكسية إن لزمت.
  10. `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` — إزالة تسلسل `DocumentSequenceKeys.InventoryBatch` (مقيس مبدئياً: السطران 228–229) وأي بذرة `BatchNo`.
  11. `SalesSystem/SalesSystem.DTO/Responses/InventoryBatchDto.cs` — إزالة `BatchNo` و`SupplierBatchNo` وإضافة الحقلين الجديدين (وإن وُجد `id`).
  12. `SalesSystem/SalesSystem.DTO/Requests/InventoryBatchRequests.cs` — إزالة الحقلين من الطلبات وإضافة الحقلين الجديدين.
  13. `SalesSystem/SalesSystem.DTO/FifoLayerDto.cs` — مراجعة `BatchNo` واستبداله بمرجع `Id`/`BatchId` أو إزالته.
  14. `SalesSystem/SalesSystem.DTO/InventoryTransactionDtos.cs` — إزالة `BatchNo` من `InventoryTransactionLineDto` و`CreateInventoryTransactionLineRequest` + إضافة تمثيل تخصيصات الدفعات `(InventoryBatchId, Quantity)` إن لزم للعملاء.
  15. `SalesSystem/SalesSystem.DTO/Requests/WarehouseRequests.cs` — إزالة أي `BatchNo` نصي إن وُجد.
  16. `SalesSystem/SalesSystem.Common/DocumentSequenceKeys.cs` — حذف `InventoryBatch` من الثوابت ومن `All`/قائمة المفاتيح المعرَّفة.
  17. `SalesSystem/SalesSystem.Business/Services/FifoAllocationService.cs` — إيقاف توليد `BatchNo` (`DocumentSequenceKeys.InventoryBatch`) وتمرير `InventoryAdjustmentLineId`/`SalesReturnLineId` + إرجاع تخصيصات `(BatchId, Quantity)`.
  18. `SalesSystem/SalesSystem.Business/Interfaces/Services/IFifoAllocationService.cs` — تحديث التوقيع.
  19. `SalesSystem/SalesSystem.Business/Services/InventoryBatchService.cs` — إزالة `BatchNo`/`SupplierBatchNo` من `MapToDto` (مقيس مبدئياً: 82–95).
  20. `SalesSystem/SalesSystem.Business/Services/InventoryAdjustmentService.cs` — تمرير `InventoryAdjustmentLineId` عند إنشاء/ربط الدفعة.
  21. `SalesSystem/SalesSystem.Business/Services/SalesReturnService.cs` — استبدال مطابقة الدفعة بـ`BatchNo` بمطابقة `Id`/`SalesReturnLineId` وربط التخصيصات (مقيس مبدئياً: 303–550).
  22. `SalesSystem/SalesSystem.Business/Services/PurchaseService.cs` — استخدام `Id` بدل `BatchNo` في الرسالة/السجل (مقيس مبدئياً: 640–641).
  23. `SalesSystem/SalesSystem.Business/Services/PurchaseReturnService.cs` — النقاط التي تفترض `BatchNo` (مقيس مبدئياً: 353–540+).
  24. `SalesSystem/SalesSystem.Business/Services/SalesService.cs` — كتابة تخصيصات الدفعات صفوفاً في `InventoryTransactionLineBatches` عند الخصم بدل نص `batchId:qty` في `InventoryTransactionLines.BatchNo`، وقراءتها عند الإلغاء لإرجاع الكمية (`IncreaseRemaining(Quantity)` على `InventoryBatches` بالـ`Id`) (مقيس مبدئياً: 560–703).
  25. `SalesSystem/SalesSystem.Business/Services/InventoryService.cs` — كل مسار ينشئ/يقرأ دفعة/سطر حركة ويلمس `BatchNo`/`SupplierBatchNo` ويُنشئ تخصيصات الربط.
  26. `SalesSystem/SalesSystem.Business/Services/ProductCostService.cs` — أي قراءة/إسناد يعتمد `BatchNo` النصي أو `BatchNo` الدفعة.
  27. `SalesSystem/SalesSystem.Desktop/Services/Interfaces/IInventoryBatchDesktopService.cs` — تحديث العقد.
  28. `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectInventoryBatchService.cs` — تحديث المنفّذ.
  29. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs` — إزالة `BatchNo`/`SupplierBatchNo` للدفعات والاعتماد على `Id` ومحاكاة تخصيصات الربط (مقيس مبدئياً: 62–411).
  30. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockPurchaseInvoiceDesktopService.cs` — إزالة توليد `BatchNo` (مقيس مبدئياً: 354).
  31. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockInventoryBatchDesktopService.cs` — إزالة الحقلين/الاعتماد على `Id`.
  32. بقية ملفات `SalesSystem/SalesSystem.Desktop/Services/Mock/**` التي تذكر `BatchNo`/`SupplierBatchNo` للدفعات (تُحصر بالبحث قبل التعديل وتُسجَّل في §12).
  33. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.cs` + `.Designer.cs` (+ `.resx` إن وُجد نص عمود) — إزالة عمود/حقل رقم الدفعة.
  34. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryFifo.cs` + `.Designer.cs` — إزالة ما يعرض `BatchNo` والاعتماد على `Id`.
  35. `docs/database-schema.md` — إزالة عمودَي `InventoryBatches.BatchNo`/`SupplierBatchNo` وفهرسهما و`InventoryTransactionLines.BatchNo` النصي، وإضافة `InventoryAdjustmentLineId`/`SalesReturnLineId` (FK اختياريان) وجدول `InventoryTransactionLineBatches` ووصفه.
  36. `docs/Inventory.md` — تحديث مرجع الدفعات (لا رقم دفعة — الاعتماد على `Id`؛ ربط التخصيصات بجدول `InventoryTransactionLineBatches`).
  37. `AGENTS.md` — تحديث نص `RULE-N210`/`RULE-N207` إن ذكر `BatchNo` النصي/`batchId:qty` (بموافقة المالك المعلنة في البطاقة).
  38. `docs/TASKS/TASK-077-remove-inventory-batch-numbers.md` (هذه البطاقة).
  39. `docs/TASKS/INDEX.md` (صف `TASK-077` فقط).
  40. `docs/reports/PROGRESS-TASK-077-remove-inventory-batch-numbers-2026-12-23.md` (تقرير التسليم — لاحقاً).
- > أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ (`RULE-N230`).

## 3. نطاق العمل
1. **الكيان والتهيئة (`InventoryBatches`):** حذف `BatchNo` و`SupplierBatchNo` (العمودان + الفهرس `IX_InventoryBatches_BatchNo`) وإضافة `InventoryAdjustmentLineId` و`SalesReturnLineId` كـ`int?` (FK اختياريان إلى `InventoryAdjustmentLines`/`SalesReturnLines`) مع تهيئة العلاقة.
2. **جدول الربط الجديد `InventoryTransactionLineBatches`:** كيان + `DbSet` + تهيئة + `CHECK (Quantity > 0)` (`Id` · `InventoryTransactionLineId` FK · `InventoryBatchId` FK · `Quantity decimal(18,3)`).
3. **`InventoryTransactionLines.BatchNo` النصي يُحذف نهائياً** من الكيان والـDTO/الطلبات والتهيئة والـBLL والـMock — لا يبقى ترميز `batchId:qty` في أي عمود نصي.
4. **DTO/الطلبات:** إزالة الحقلين من `InventoryBatchDto`/`InventoryBatchRequests` وإضافة الحقلين الجديدين؛ ومراجعة `FifoLayerDto.BatchNo`؛ وتحديث `InventoryTransactionDtos`/`WarehouseRequests`.
5. **التسلسل:** حذف `DocumentSequenceKeys.InventoryBatch` وإزالة استدعائه من `FifoAllocationService` (موضعان) ومن `DbSeeder` ومن أي موضع آخر بالبحث.
6. **الباك-إند (BLL):** إنشاء الدفعات بلا رقم دفعة، وربطها بسطر التسوية/مرتجع البيع عبر المعرّف (`InventoryAdjustmentLineId`/`SalesReturnLineId`)؛ تحويل كل مطابقة/رسالة كانت تستعمل `BatchNo` إلى `Id`؛ **عند الخصم** تسجيل كل تخصيص `(BatchId, Quantity)` صفاً في `InventoryTransactionLineBatches`؛ **عند الإلغاء** قراءة الصفوف و`IncreaseRemaining(Quantity)` على `InventoryBatches` بالـ`Id` مباشرة.
7. **«رقم الدفعة»:** هو `InventoryBatches.Id` وحده (1, 2, 3…) — لا عمود نصي بديل.
8. **الـMock (تكافؤ مع الباك-إند):** إزالة الحقلين من مخزن الدفعات الوهمي، والاعتماد على `Id`، ومحاكاة تخصيصات الربط `(BatchId, Quantity)`، والحفاظ على تكافؤ الرفض/الأثر المخزني (`RULE-N167`/`RULE-N173`).
9. **الشاشتان:** `frmListInventoryBatches` و`frmInventoryFifo` — إزالة عمود/حقول رقم الدفعة والاعتماد على المعرّف.
10. **التوثيق:** تحديث `docs/database-schema.md` و`docs/Inventory.md` وفق التغيير (+ `AGENTS.md` بموافقة المالك إن ذكر `BatchNo` النصي).
11. **الترحيل:** لا يُكتب ولا يُشغَّل بواسطة أي وكيل — **المالك يولّده ويشغّله** بعد تسليم جدول التغيير الحرفي (`RULE-N216`).
> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- تعديل/إضافة ملفات القائمة المغلقة (§2) فقط.
- **جدول التغيير الحرفي للهيكل** في تقرير التسليم (الجدول · العمود · النوع · Nullability · الفهرس · الـCHECK) ليعتمد عليه المالك في الترحيل (`RULE-N216`) — ويشمل الجدول الجديد `InventoryTransactionLineBatches` وحذف `InventoryTransactionLines.BatchNo`.
- تقرير التسليم في `docs/reports/PROGRESS-TASK-077-remove-inventory-batch-numbers-2026-12-23.md` + تحديث `docs/TASKS/INDEX.md` (صف واحد) + سجل التسليم (§11) + **قائمة اختبار يدوي عربية** (§12) + سطر: «لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)».

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` · أمر `dotnet ef` · أي `ALTER`/`CREATE`/`DROP` على القاعدة (`RULE-N216`).
- `SalesSystem/SalesSystem.Tests/**` · أي اختبار آلي أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- أرقام الفواتير/السندات (`DocumentSequenceKeys` الأخرى) — لا تُمس.
- بقية الوحدات/الشاشات غير المذكورة في §2.
- ملفات مهام أخرى غير مرفوعة — لا تُخلط في كومِت واحد (`RULE-N233`/`RULE-N240`).
- `git add -A` و`--force` وأي أمر Git يخالف `RULE-N232`/`RULE-N233`/`RULE-N244`.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [ ] `InventoryBatches.BatchNo` و`SupplierBatchNo` محذوفان من الكيان + الـDTO + التهيئة + البذرة + الـBLL + الـMock + الشاشتين (بحث = 0 خارج `Migrations/**`).
- [ ] `InventoryAdjustmentLineId` و`SalesReturnLineId` مضافان كـ`int?` (FK اختياريان) في `InventoryBatch` والتهيئة مع العلاقة، ومُمرَّران عند إنشاء الدفعة من مسار التسوية/مرتجع البيع.
- [ ] **`InventoryTransactionLines.BatchNo` النصي محذوف** من الكيان + `InventoryTransactionLineDto` + `CreateInventoryTransactionLineRequest` + التهيئة + `SalesService`/الـMock (بحث = 0 خارج `Migrations/**`).
- [ ] **جدول `InventoryTransactionLineBatches`** (كيان + `DbSet` + تهيئة + `CHECK (Quantity > 0)`) مضاف بـ`Id` · `InventoryTransactionLineId` FK → `InventoryTransactionLines(Id)` · `InventoryBatchId` FK → `InventoryBatches(Id)` · `Quantity decimal(18,3)`.
- [ ] **عند الخصم** (بيع/POS/مرتجع) كل تخصيص `(BatchId, Quantity)` يُسجَّل صفاً في `InventoryTransactionLineBatches`؛ و**عند الإلغاء** تُقرأ الصفوف ويُعاد `IncreaseRemaining(Quantity)` على `InventoryBatches` بالـ`Id` مباشرة.
- [ ] `DocumentSequenceKeys.InventoryBatch` محذوف ولا استدعاء له (بما فيه `FifoAllocationService` و`DbSeeder`).
- [ ] `frmListInventoryBatches` و`frmInventoryFifo` لا تعرضان «رقم الدفعة» وتعتمدان `Id`.
- [ ] `docs/database-schema.md` و`docs/Inventory.md` محدَّثان (إزالة العمودين/الفهرس + إزالة `BatchNo` النصي + إضافة الحقلين + جدول الربط + مرجع الاعتماد على `Id`)، و`AGENTS.md` عند الحاجة بموافقة المالك.
- [ ] **بناء 0 Errors** بالأمر: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`).
- [ ] لم يُلمس `Migrations/**` ولم يُشغَّل `dotnet ef` (`RULE-N216`) — وجدول التغيير الحرفي مُسلَّم للمالك.
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] مراجعة مستقلة `code-reviewer` (قراءة فقط) — حسب الحساسية (§7).
- [ ] **لا يعمل التغيير على القاعدة الحيّة قبل تطبيق المالك للترحيل** — يُذكر صراحةً في تقرير التسليم (`RULE-N216`).
- [ ] قائمة الاختبار اليدوي (§12) مسجَّلة في تقرير التسليم (`RULE-N119`).

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — قراءة فقط (`code-reviewer`) — المهمة حساسة (مخزون/هيكل) |
| هل المهمة حساسة؟ | **نعم** — مخزون · هيكل بيانات (إزالة أعمدة/فهرس + إضافة FK اختياريين + جدول جديد) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — الاعتماد النهائي للمالك + توليد وتشغيل الترحيل |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — موافقة مسجَّلة (§8) + اعتماد نهائي بعد الاختبار |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه) — لا `dotnet ef` ولا اختبارات ولا تشغيل تطبيق |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة بعد الاعتماد (`RULE-N232`/`RULE-N244`) — كومِت واحد مستقل (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي — الجولة 1):** «نعم نفذ الان» · «اخترت الموصى به…عدل الباك اند والكل. افحص وعدل حتى المخطط قواعد البيانات إذا كان فيه. في قواعد البيانات والمكاب داتا حدث كامل. اشتغل عليها كامل»
> **نص قرار المالك (اقتباس حرفي — الجولة 2 بعد الاستيضاح، 2026-12-23):** «الأرقام صحيحة مش نص… عبارة عن أرقام دفعات مثل 1 2 3» + اختياره من السؤال السريع: «جدول ربط صغير بأرقام صحيحة (موصى به)».
> **نطاق القرار:** إزالة رقم الدفعة/رقم التشغيلة بالكامل والاعتماد على `Id` · تعديل الباك-إند وكل الطبقات في مهمة واحدة (بلا Stage A/B) · مراجعة وتعديل مخطط قاعدة البيانات (`docs/database-schema.md` والكيان/التهيئة) · تحديث قاعدة البيانات والمك-داتا كاملاً · إضافة FK اختياريين (`InventoryAdjustmentLineId` · `SalesReturnLineId`) · حذف `DocumentSequenceKeys.InventoryBatch` · **حذف `InventoryTransactionLines.BatchNo` النصي نهائياً (ومن `InventoryTransactionLineDto` و`CreateInventoryTransactionLineRequest`) وإضافة جدول الربط `InventoryTransactionLineBatches` (`Id` · `InventoryTransactionLineId` FK · `InventoryBatchId` FK · `Quantity decimal(18,3)` CHECK `Quantity > 0`) — وهذا يحلّ محلّ بند «إبقاء `InventoryTransactionLines.BatchNo` ترميزاً داخلياً»** · `InventoryBatches.Id` هو «رقم الدفعة» الوحيد (1, 2, 3…). **الترحيلات يولّدها ويشغّلها المالك وحده (`RULE-N216`).**
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-076` بالحالة `IN_PROGRESS` بموافقة المالك المكتوبة (§8) — الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | `IN_PROGRESS` (جولة 1) | `IN_PROGRESS` (جولة 2) | EMP-008 | تحديث نطاق البطاقة بقرار المالك بعد الاستيضاح (§8): حذف `InventoryTransactionLines.BatchNo` النصي + جدول الربط `InventoryTransactionLineBatches` — القائمة المغلقة (§2) والنطاق (§3) ومعايير القبول (§6) حُدِّثت وفق القرار |
| 2026-12-23 | `IN_PROGRESS` (جولة 2) | `AWAITING_OWNER_APPROVAL` | EMP-008 | جولة 3 — البناء 0 Errors / 91 Warning (مرتان قبل وبعد الإصلاحات) + المراجعة المستقلة `EMP-006` (`0 Blocker · 1 Major · 8 Minor` + Security Pass) وإغلاق الـMajor والـMinor #5/#7 — الحالة القانونية في `INDEX.md`: `awaiting-owner`؛ ⏳ الترحيل للمالك (`RULE-N216`) + اختبار المالك + الرفع بموافقته |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة (قراءة فقط) | `EMP-006` — `code-reviewer` | `0 Blocker · 1 Major · 8 Minor` + Security Pass مُشغَّل (`0/1/2` — نفس الـMajor) | الـMajor أُغلق بحارس في `SalesService.CancelAsync` **قبل أي كتابة**؛ أُغلق Minor #5 (`EnsureExpiryForIncreaseAsync` في المسار الاحتياطي لـ`InventoryAdjustmentService.CancelAsync`) وMinor #7 (حذف تعليق `BatchNo` من `MockInventoryData.cs`)؛ الباقي (#2 · #3/#4 · #6 · #8 · #9) مقبول/مؤجَّل وموثَّق — التفصيل في §13 جولة 3 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | **جولة 3 (منفَّذة):** حذف `InventoryBatches.BatchNo`/`SupplierBatchNo` + FK اختياريان (`InventoryAdjustmentLineId` · `SalesReturnLineId`) · حذف `InventoryTransactionLines.BatchNo` النصي · جدول الربط الجديد `InventoryTransactionLineBatches` (`Quantity decimal(18,3)` CHECK `> 0`) · إزالة `DocumentSequenceKeys.InventoryBatch` · تحديث BLL/الـMock/الشاشتين/التوثيق · إغلاق الـMajor (حارس `SalesService.CancelAsync`) والـMinor #5 و#7 |
| الملفات المتغيرة | **Models:** `InventoryBatch.cs` · `InventoryTransactionLine.cs` · `InventoryTransactionLineBatch.cs` (جديد) (+ Navigation في `InventoryAdjustmentLine.cs`/`SalesReturn.cs` إن لزم) · **DataAccess:** `SalesDbContext.cs` · `Configurations/InventoryBatchConfiguration.cs` · `Configurations/InventoryTransactionLineConfiguration.cs` · `Configurations/InventoryTransactionLineBatchConfiguration.cs` (جديد) · `DbSeeder.cs` · **DTO:** `Responses/InventoryBatchDto.cs` · `Requests/InventoryBatchRequests.cs` · `FifoLayerDto.cs` · `InventoryTransactionDtos.cs` · `Requests/WarehouseRequests.cs` · **Common:** `DocumentSequenceKeys.cs` · **Business:** `FifoAllocationService.cs` · `IFifoAllocationService.cs` · `InventoryBatchService.cs` · `InventoryAdjustmentService.cs` · `SalesReturnService.cs` · `SalesService.cs` · `PurchaseService.cs` · `PurchaseReturnService.cs` · `InventoryService.cs` · `ProductCostService.cs` · **Desktop/Mock:** `MockStockLedger.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockInventoryBatchDesktopService.cs` · `MockInventoryData.cs` + بقية ملفات Mock المذكورة لـ`BatchNo` · **UI:** `frmListInventoryBatches.*` · `frmInventoryFifo.*` · **Docs:** `docs/database-schema.md` · `docs/Inventory.md` · `AGENTS.md` (§2.7 `RULE-N210`) |
| ما تم التحقق منه (بالأمر/المخرج) | **البناء (مرتان — قبل الإصلاحات وبعدها):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)** (من `SalesSystem`). **المراجعة المستقلة `EMP-006`:** `0 Blocker · 1 Major · 8 Minor` + Security Pass مُشغَّل (`0/1/2`) ثم أُغلق الـMajor وMinor #5 و#7. **لم يُلمس `Migrations/**` ولم يُشغَّل `dotnet ef`** (`RULE-N216`) |
| ما لم يُتحقق منه | **الترحيل — للمالك وحده** (`RULE-N216`) · **اختبار المالك اليدوي** (`RULE-N116`/`RULE-N119`) · تحديث `docs/MOCK-COVERAGE.md` (تعذّر على الوكلاء: صلاحية `edit docs/MOCK-COVERAGE.md` مرفوضة لـ`agent-maintainer` — بند مفتوح للمالك) · الاعتماد النهائي `DONE` · الرفع |
| المخاطر / العوائق المفتوحة | (1) **التغيير لا يعمل على القاعدة الحيّة قبل ترحيل المالك** (`RULE-N216`). (2) **بيانات قديمة في `InventoryTransactionLines.BatchNo`**: أي مستند مرحَّل قبل الترحيل يحتاج تحويل بياناته إلى صفوف `InventoryTransactionLineBatches` **قبل إسقاط العمود** — وإلا يرفض الحارس الجديد إلغاء تلك المستندات برسالة عربية آمنة (يمنع كسر `RULE-N206` الصامت). (3) **ملفات مختلطة بتعديلات غير مرفوعة لمهام أخرى** يجب عزلها/عزلها عند الـcommit (`RULE-N240`): `PurchaseService.cs` · `SalesService.cs` · `DbSeeder.cs` · `frmInventoryFifo.cs` · `MockPurchaseInvoiceDesktopService.cs`. (4) بند مفتوح: `docs/MOCK-COVERAGE.md` لم يُحدَّث (صلاحيات). (5) بند مفتوح للمالك: نص إعداد `RequireBatchOnPurchase` قديم (خارج النطاق — Minor #8) |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة مستقلة `EMP-006` — `0 Blocker · 1 Major · 8 Minor` + Security Pass (`0/1/2`) — نفس الـMajor |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/PROGRESS-TASK-077-remove-inventory-batch-numbers-2026-12-23.md` |

## 12. ملاحظات وروابط — قائمة الاختبار اليدوي المقترحة (للمالك)
**ملاحظات أثر مقيسة مبدئياً (بحث قراءة فقط — 2026-12-23):**
- `InventoryBatch.cs` يحمل `SupplierBatchNo` (و`BatchNo`)، و`InventoryBatchConfiguration.cs` يهيّئهما ويهيّئ الفهرس `IX_InventoryBatches_BatchNo`، و`InventoryBatchDto.cs`/`InventoryBatchRequests.cs` يعرضانهما.
- `FifoAllocationService.cs` يستدعي `DocumentSequenceKeys.InventoryBatch` (موضعان)، و`DbSeeder.cs` يسلسل الدفعات بـ`BatchNo`.
- `SalesReturnService.cs` يطابق الدفعة بـ`BatchNo` عبر `returnBatchNos`/`postedBatchNosByKey`.
- `MockStockLedger.cs`/`MockPurchaseInvoiceDesktopService.cs` يولّدان `BatchNo` للدفعات الوهمية.
- `SalesService.cs` يكتب `batchId:qty` في `BatchNo` على سطور الحركة — **يُحذف هذا العمود** وفق قرار الجولة 2 ويحلّ محلّه `InventoryTransactionLineBatches`.
> الأعداد أعلاه أوّلية للقراءة فقط؛ تُعاد الحصر بالبحث قبل التعديل وتُسجَّل في تقرير التسليم (`RULE-N195`).

**قائمة الاختبار اليدوي المحدَّثة (للمالك — بعد تطبيق الترحيل؛ `RULE-N116`/`RULE-N119`):**
1. فتح `frmListInventoryBatches` ⇒ لا عمود «رقم الدفعة/رقم التشغيلة»، والدفعات تُعرض/تُعرَّف بالمعرّف (`Id` = 1, 2, 3…) — والتصفية والتفاصيل والتصدير تعمل.
2. فتح `frmInventoryFifo` ⇒ لا إشارة لـ`BatchNo`، والطبقات تُربط بالدفعة بالمعرّف — والتصفية والتفاصيل والتصدير تعمل.
3. **بعد ترحيل المالك:** فحص القاعدة ⇒ `InventoryBatches` بلا `BatchNo`/`SupplierBatchNo` وبعمودَي FK الاختياريين `InventoryAdjustmentLineId`/`SalesReturnLineId`؛ `InventoryTransactionLines` بلا عمود `BatchNo`؛ وجود `InventoryTransactionLineBatches` مع `CHECK (Quantity > 0)` والفهارس (ومنها `IX_InventoryBatches_InventoryAdjustmentLineId` · `IX_InventoryBatches_SalesReturnLineId`).
4. فاتورة بيع/نقطة بيع ⇒ تنقص الدفعة الصحيحة (FEFO/FIFO) ويُسجَّل صف في `InventoryTransactionLineBatches` لكل تخصيص `(InventoryBatchId, Quantity)`؛ ثم **إلغاء الفاتورة** ⇒ تُقرأ الصفوف ويُعاد `IncreaseRemaining(Quantity)` للدفعة نفسها بالـ`Id`.
5. **إلغاء فاتورة بيع مرحَّلة قبل الترحيل** (بلا تخصيصات) ⇒ يُرفض برسالة عربية آمنة («سجل استهلاك دفعات هذه الفاتورة غير متوفر لإعادة الكمية — لا يمكن إلغاؤها بأمان» / «الدفعة الأصلية لهذه الفاتورة غير موجودة — لا يمكن إلغاؤها بأمان») ولا يُكتب أي تغيير.
6. تسوية مخزون بزيادة ⇒ تُنشأ دفعة جديدة مرتبطة بـ`InventoryAdjustmentLineId` بلا رقم دفعة؛ وتسوية نقص ⇒ تخصم الدفعات؛ **وإلغاء كل منهما** يعكس الأثر (والمسار الاحتياطي للزيادة يمرّ بـ`EnsureExpiryForIncreaseAsync` — `RULE-N217`).
7. مرتجع بيع ومردود شراء (إنشاء ثم إلغاء) ⇒ الدفعات تُربط بالـ`Id`/`SalesReturnLineId` بلا رقم دفعة، والأثر المخزني يُعكس صحيحاً.
8. فاتورة شراء ثم إلغاء ⇒ لا رسالة/سجل يعتمد على «رقم الدفعة» (يعتمد `Id`).
9. **الثابت الذهبي (`RULE-N206`):** استعلام التحقق في `docs/Inventory.md` §12.6 ⇒ `WarehouseStocks.Quantity == SUM(InventoryBatches.QuantityRemaining)` = **0 فروقات** بعد كل السيناريوهات أعلاه.

> **لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**

- **بطاقات ذات صلة:** `TASK-046` (تاريخ انتهاء الدفعة — `RULE-N217`) · `TASK-074` (FEFO/FIFO — `RULE-N210`) · `TASK-053`/`TASK-055` (تسوية المخزون — `RULE-N225`) · `RULE-N216` (الترحيلات للمالك).

## 13. سجل الجولات (Round Log)
| الجولة | التاريخ | ما جرى | النتيجة/الدليل |
|---|---|---|---|
| 1 — بدء التنفيذ | 2026-12-23 | مخطط الأثر المبدئي (الدفعات/الحقول/المستهلكون) + قرار الإبقاء على `InventoryTransactionLines.BatchNo` كترميز استهلاك داخلي `batchId:qty` | قيد العمل — لم يُبنَ بعد |
| 2 — قرار المالك بعد الاستيضاح | 2026-12-23 | **قرار المالك بعد الاستيضاح:** «الأرقام صحيحة مش نص… عبارة عن أرقام دفعات مثل 1 2 3» + اختياره «جدول ربط صغير بأرقام صحيحة (موصى به)». **التصميم الجديد:** (أ) **حذف `InventoryTransactionLines.BatchNo` النصي نهائياً** ومن `InventoryTransactionLineDto` و`CreateInventoryTransactionLineRequest`. (ب) **جدول ربط جديد `InventoryTransactionLineBatches`:** `Id int PK` · `InventoryTransactionLineId int FK → InventoryTransactionLines(Id)` · `InventoryBatchId int FK → InventoryBatches(Id)` · `Quantity decimal(18,3)` + CHECK `Quantity > 0`. (ج) على `InventoryBatches`: حذف `BatchNo` و`SupplierBatchNo`؛ وإضافة `InventoryAdjustmentLineId int NULL` FK → `InventoryAdjustmentLines(Id)` و`SalesReturnLineId int NULL` FK → `SalesReturnLines(Id)` (لأن الدفعة الجديدة لا Id لها قبل الحفظ). (د) **عند الخصم:** كل تخصيص `(BatchId, Quantity)` يُسجَّل صفاً في جدول الربط. (هـ) **عند الإلغاء:** تُقرأ الصفوف ويُعاد `IncreaseRemaining(Quantity)` على `InventoryBatches` بالـ`Id` مباشرة. (و) `InventoryBatches.Id` هو «رقم الدفعة» الوحيد (1, 2, 3…). **والتحديثات المترتبة:** القائمة المغلقة (§2) تشمل `Models/InventoryBatch.cs` · `Models/InventoryTransactionLine.cs` · **`Models/InventoryTransactionLineBatch.cs` (جديد)** · `DataAccess/SalesDbContext.cs` · `Configurations/InventoryBatchConfiguration.cs` · `Configurations/InventoryTransactionLineConfiguration.cs` · **`Configurations/InventoryTransactionLineBatchConfiguration.cs` (جديد)** · `DataAccess/DbSeeder.cs` · `DTO/Responses/InventoryBatchDto.cs` · `DTO/Requests/InventoryBatchRequests.cs` · `DTO/FifoLayerDto.cs` · `DTO/InventoryTransactionDtos.cs` · `DTO/Requests/WarehouseRequests.cs` · `Common/DocumentSequenceKeys.cs` · Business (FIFO interfaces/services · المبيعات · الشراء · المرتجعات · التسويات · `InventoryService` · `InventoryBatchService` · `ProductCostService`) · الشاشتان · ملفات Mock · `docs/database-schema.md` · `docs/Inventory.md` · `AGENTS.md` (بموافقة المالك — نص `RULE-N210`/`RULE-N207` إن ذكر `BatchNo` النصي). والترحيلات تبقى للمالك وحده (`RULE-N216`) | قيد العمل — مجموع `L` (أُضيف كيان وتهيئة جديدان) — لم يُبنَ بعد |

| 3 — البناء والمراجعة والإغلاق | 2026-12-23 | **البناء (مرتان — قبل الإصلاحات وبعدها):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)**. **المراجعة المستقلة (`EMP-006`):** `0 Blocker · 1 Major · 8 Minor` + Security Pass مُشغَّل (`0/1/2` — نفس الـMajor). **إغلاق الـMajor:** في `SalesService.CancelAsync` أُضيف حارس **قبل أي كتابة** يرفض إلغاء فاتورة بيع إذا كانت الحركة الأصلية غائبة/بلا سطور/أي سطر بلا `BatchAllocations` أو أي دفعة مفقودة — رسالة عربية «سجل استهلاك دفعات هذه الفاتورة غير متوفر لإعادة الكمية — لا يمكن إلغاؤها بأمان» / «الدفعة الأصلية لهذه الفاتورة غير موجودة — لا يمكن إلغاؤها بأمان» (منع كسر `RULE-N206` الصامت، يخص المستندات المرحّلة قبل الترحيل). **إغلاق Minor #5:** `InventoryAdjustmentService.CancelAsync` المسار الاحتياطي يستدعي `EnsureExpiryForIncreaseAsync` قبل إنشاء الدفعة (`RULE-N217`). **إغلاق Minor #7:** حُذف تعليق `BatchNo` القديم من `MockInventoryData.cs`. **Minor مقبولة/مؤجلة:** #2 عدم إضافة `InventoryAdjustmentLineId`/`SalesReturnLineId` إلى الـDTO (غير مستهلكين، قرار موثَّق) · #3/#4 رفض إلغاء مستندات ما قبل الترحيل برسالة عربية آمنة (موثَّق) · #6 سطور الحركة العكسية لا تُسجّل تخصيصات (لا أثر وظيفي — المستند الملغى لا يُلغى ثانية) · #8 إعداد `RequireBatchOnPurchase` نصّه قديم (خارج النطاق — يبقى بنداً مفتوحاً للمالك) · #9 إضافة الفهرسَين التلقائيَين إلى جدول التغيير. **ملاحظات تسليم:** `docs/MOCK-COVERAGE.md` لم يُحدَّث (صلاحية `edit docs/MOCK-COVERAGE.md` مرفوضة لـ`agent-maintainer` — بند مفتوح للمالك) · **ملفات مختلطة بتعديلات غير مرفوعة لمهام أخرى** يجب عزلها/الانتباه لها عند الـcommit (`RULE-N240`): `PurchaseService.cs` · `SalesService.cs` · `DbSeeder.cs` · `frmInventoryFifo.cs` · `MockPurchaseInvoiceDesktopService.cs` | ✅ **بناء 0 Errors / 91 Warning** · **مراجعة 0 Blocker · 1 Major · 8 Minor** مع إغلاق الـMajor والـMinor #5/#7 · **⏳ الترحيل للمالك (`RULE-N216`) + اختبار المالك + الرفع بانتظار موافقته** — الحالة `AWAITING_OWNER_APPROVAL` |

**جدول تغييرات قاعدة البيانات المتوقعة (للمالك — بعد الموافقة وتوليد الترحيل):**

| # | الجدول | نوع التغيير | العمود/التفصيل | النوع | Nullability / القيد |
|---|---|---|---|---|---|
| 1 | `InventoryBatches` | حذف عمود | `BatchNo` | — | — |
| 2 | `InventoryBatches` | حذف عمود | `SupplierBatchNo` | — | — |
| 3 | `InventoryBatches` | حذف فهرس | `IX_InventoryBatches_BatchNo` | — | — |
| 4 | `InventoryBatches` | إضافة عمود + FK | `InventoryAdjustmentLineId` → `InventoryAdjustmentLines(Id)` | `int` | `NULL` (اختياري) |
| 5 | `InventoryBatches` | إضافة عمود + FK | `SalesReturnLineId` → `SalesReturnLines(Id)` | `int` | `NULL` (اختياري) |
| 6 | `InventoryTransactionLines` | حذف عمود | `BatchNo` (النصي — `batchId:qty`) | — | — |
| 7 | `InventoryTransactionLineBatches` | **جدول جديد** | `Id` (PK) | `int` | `NOT NULL` |
| 8 | `InventoryTransactionLineBatches` | **جدول جديد** | `InventoryTransactionLineId` → FK `InventoryTransactionLines(Id)` | `int` | `NOT NULL` |
| 9 | `InventoryTransactionLineBatches` | **جدول جديد** | `InventoryBatchId` → FK `InventoryBatches(Id)` | `int` | `NOT NULL` |
| 10 | `InventoryTransactionLineBatches` | **جدول جديد** | `Quantity` | `decimal(18,3)` | `NOT NULL` + `CHECK (Quantity > 0)` |
| 11 | `InventoryBatches` | فهرس (يولّده EF للـFK) | `IX_InventoryBatches_InventoryAdjustmentLineId` على `InventoryAdjustmentLineId` | — | تلقائي مع FK (بند Minor #9) |
| 12 | `InventoryBatches` | فهرس (يولّده EF للـFK) | `IX_InventoryBatches_SalesReturnLineId` على `SalesReturnLineId` | — | تلقائي مع FK (بند Minor #9) |

> **تنبيه:** الأعمدة المحذوفة (1–3، 6) تغيير هيكل مُعطِّل — لا يعمل التغيير على القاعدة الحيّة قبل أن يولّد المالك الترحيل ويشغّله (`RULE-N216`/`RULE-N198`). أي أثر على بيانات قائمة يُقيَّم من المالك قبل التنفيذ.
>
> **⚠️ بيانات قديمة — قبل إسقاط العمود (6):** إذا وُجدت بيانات في `InventoryTransactionLines.BatchNo` (ترميز `batchId:qty` لمستندات مرحَّلة سابقاً) فيجب **تحويلها إلى صفوف في `InventoryTransactionLineBatches` قبل إسقاط العمود** — أو **قبول رفض إلغاء تلك المستندات القديمة** برسالة عربية آمنة (الحارس الجديد في `SalesService.CancelAsync` يمنع النجاح الكاذب وكسر `RULE-N206` الصامت).
