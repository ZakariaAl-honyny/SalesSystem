# TASK-007 — فصل وحدة `Users` عن بقية الجداول (تجزئة النظام إلى وحدات صغيرة)

> **قرار المالك (2026-11-17) — نصّه الحرفي:**
> 1. «انا اريد ان اسوي حركه تجعل من النظام مثل الوحدات الصغيرة انا اريد ان افصل جدول المستخدمين عن بقيت الجدول الاخرى لا ان يرتبط بالمعرف لكي نجزء النظام إلى وحدات صغير منفصلة واسجل اسم المستخدم الحالي من على الوجهات كنص»
> 2. «nvarchart» (تأكيد نوع العمود: `nvarchar`)
> 3. «remove CreatedByUserId and UpdateByUserId and repllase by CreatedByUserName and UpdateByUserName for all system frist update docs/database-schema.md»

**الحالة:** 🔄 مفتوحة — الوثيقة محدَّثة (الخطوة المطلوبة أولاً)، والتنفيذ على موجات.
**النوع:** L (system-wide · 3 طبقات · > 8 ملفات) ⇒ ملف تتبع واحد (`RULE-N202`).
**الوثيقة المرجعية:** `docs/database-schema.md` §2 (القرار + الترتيب الملزم) + §11 (سجل تغييرات الهيكل) — **محدَّثة**.

---

## 0) القرار النهائي (استبدال لا إضافة)

`Users` **وحدة مستقلة**: لا مفتاح أجنبي إليها، ولا عمود معرّف مستخدم في أي جدول آخر.

| يُضاف | يُزال نهائياً |
|---|---|
| `CreatedByUserName` `nvarchar(100) null` | `CreatedByUserId` `int` |
| `UpdatedByUserName` `nvarchar(100) null` | `UpdatedByUserId` `int` |
| `ReviewedByUserName` (`JournalEntries`) | `ReviewedByUserId` |
| `ClosedByUserName` (`FiscalPeriods` — V2) | `ClosedByUserId` |
| `CashierUserName` (`CashBoxes`) | `CashierUserId` |
| `UserName` (`AuditLogs` · `SystemLogs`) | `UserId` |

**المصدر:** جلسة الواجهة `ISessionService.Current.UserName` — لا كتابة يدوية، ولا قراءة من `Users` عند العرض.
**الدلالة:** لقطة تاريخية — إعادة تسمية مستخدم لا تُعيد كتابة الصفوف القديمة.

### ترتيب التنفيذ الملزم (`RULE-N198`)

1. نسخة احتياطية كاملة للقاعدة.
2. ترحيل (1): **إضافة** أعمدة الأسماء.
3. **تعبئة رجعية** من `Users.UserName` بمطابقة المعرّف (على الأعمدة الجديدة فقط).
4. **تحويل** الكتابة والقراءة إلى النص فقط — مع بقاء الأعمدة الرقمية حتى تصبح الإشارات صفراً.
5. ترحيل (2): **إزالة** الأعمدة الرقمية بعد التحقق.

> **ممنوع:** `ALTER COLUMN` · إعادة تسمية · `DROP` قبل الخطوات 1–4 · تنفيذ 2 و5 في ترحيل واحد.

---

## 1) قياس الأساس (بالأمر — `RULE-N195`/`N196`)

| البند | الرقم |
|---|---|
| كيانات `SalesSystem.Models` | **40** (6 `AuditableEntity` · 9 `ActivatableEntity` · 10 `DocumentEntity` · 13 `Entity` · 2 `LongEntity`) |
| كيانات ذات حقول تدقيق | **25** |
| مواضع `CreatedByUserId\|UpdatedByUserId` في الحل | **1,556** (DataAccess 1,325 · Models 105 · Business 88 · Desktop 30 · Common 4 · DTO 4) |
| استدعاءات `SetCreatedBy(`/`SetUpdatedBy(` | **51** في **26** ملفاً |
| مفاتيح أجنبية فعلية إلى `Users` في EF | **3** (`AuditLogs.UserId` · `SystemLogs.UserId` · `JournalEntries.ReviewedByUserId`) |
| مفاتيح أجنبية إلى `Users` في الـsnapshot | **0** — الأعمدة الرقمية أعمدة عادية لا FKs |
| صفوف `Users(Id)` في الوثيقة قبل/بعد | 11 ← **0** |
| صفوف أعمدة الهوية النصية في الوثيقة | **68** موضع `nvarchar(100)` · `CreatedByUserName` 30 · `UpdatedByUserName` 26 |

---

## 2) خطة الموجات (بناء أخضر بعد كل موجة — `RULE-N159`)

| الموجة | الوكيل | الملفات (مغلقة) | لماذا |
|---|---|---|---|
| ✅ W1 | `backend-architect` | `Common/AuditableEntity.cs` · `Common/ICurrentUserProvider.cs` (جديد) | إضافة خصائص الاسم + عقد المستخدم الحالي — **تمّت، البناء 0 أخطاء** |
| ✅ W1b | `fast-agent` | `Models/AuditLog.cs` · `SystemLog.cs` · `InventoryAdjustment.cs` · `InventoryTransaction.cs` | إضافة `UserName`/`CreatedByUserName` — **تمّت** |
| 🔄 W2 | `backend-architect` | `Common/AuditableEntity.cs` | تحميل `SetCreatedBy(string?)`/`SetUpdatedBy(string?)` بجانب overload الرقمي (بناء يبقى أخضر) |
| 🔄 W2 | `implement-agent` | `Desktop/Services/SessionManager.cs` + ملف جديد `Desktop/Services/DesktopCurrentUserProvider.cs` + `Desktop/Program.cs` | تنفيذ `ICurrentUserProvider` من الجلسة وتسجيله |
| 🔄 W2 | `database-engineer` | `DataAccess/Configurations/**` | ربط أعمدة الأسماء (`HasMaxLength(100)`) بلا حذف بعد |
| ⏳ W3 | `implement-agent` (المسار السريع) ×2 | `Models/**` — تحويل بارامترات المصانع إلى `string? createdByUserName` (دفعتان ≤ 8 ملفات) | إزالة الاعتماد على المعرّف |
| ⏳ W3 | `backend-architect` ×2 | `Business/Services/**` — تمرير `_currentUser.UserName` عبر `ICurrentUserProvider` | مصدر الاسم |
| ⏳ W4 | `database-engineer` | ترحيل (1) إضافة + تعبئة رجعية | قاعدة البيانات |
| 🔄 W5 | `backend-architect` ×4 | `DTO/**` (12 عقداً) + `Business/Services/**` (11 خدمة) + `Services/Direct/DirectCategoryService.cs` | **2026-11-20 — الجولة 4:** إضافة `CreatedByUserName`/`UpdatedByUserName` إلى العقود وتمريرها من الخرائط |
| ⏳ W6 | `database-engineer` | `Common/AuditableEntity.cs` (حذف الخصائص الرقمية) + ترحيل (2) إزالة | الإزالة النهائية |
| 🔄 W7 | `ui-agent` ×11 | 11 شاشة ماستر — عمودا «أنشأه» و«آخر تعديل» | **2026-11-20 — الجولة 4:** وكيل واحد لكل شاشة |
| ⏳ R | `code-reviewer` · `implement-agent` | مراجعة واحدة + قائمة اختبار عربية | بوابات الإغلاق |

---

## 3) خارج النطاق

- أي تغيير مالي/مخزني/محاسبي — هذا تغيير هوية تدقيق فقط.
- `SalesSystem.Tests/**` (ملك المالك — `RULE-N115`).
- أي صلاحيات أو أدوار (§2.29).
- `ALTER COLUMN` · إعادة تسمية · `DROP` قبل الخطوة 4.

---

## 4) سجل الجولات

### الجولة 3 — 2026-11-17 · W2–W6 + إعادة توليد الهجرات (قياس نهائي)

**المنفَّذ على موجات (كل موجة ≤ 4 وكلاء · البناء أخضر بعد كل موجة):**

| الخطوة | الناتج |
|---|---|
| `AuditableEntity` | `CreatedByUserName` · `UpdatedByUserName` فقط — **حُذف** `CreatedByUserId` · `UpdatedByUserId` وحمولتا `SetCreatedBy(int?)`/`SetUpdatedBy(int?)` |
| نماذج المصانع (24 ملفاً) | حُذف بارامتر المعرّف الرقمي من كل مصنع · بقي `string? createdByUserName` |
| Business (18+ ملفاً) | حُذفت وسائط المعرّف من كل نداء مصنع ومن `SetCreatedBy/SetUpdatedBy(int)` |
| `ICurrentUserProvider` + `DesktopCurrentUserProvider` | العقد + تنفيذه من `ISessionService` + تسجيله Singleton في `Program.cs` |
| `SalesDbContext` | ختم مركزي في `SaveChanges`/`SaveChangesAsync` (كيانـات `AuditableEntity` + الأربعة اليدوية) |
| `JournalEntry` | ~~`ReviewedByUserId` + تنقّل `ReviewedByUser` ⇒ `ReviewedByUserName` · `Post(string?)` · `Cancel()`~~ — **ملغى: الكيان لم يعد موجوداً** (أُخرج مع الوحدة المحاسبية 2026-11-17 — `TASK-011` §13؛ صفر مرجع 2026-11-18) |
| DTOs | `InventoryAdjustmentDto` · `InventoryTransactionDto` · `JournalEntryListDto` · `JournalEntryDetailDto` · `SalesByUserDto` ⇒ أسماء نصية |
| الهجرات | **حُذفت 37 ملفاً** وأُعيد التوليد: `20261117085853_InitialCreate` — **40 جدولاً** · `CreatedByUserName` 27 · `UpdatedByUserName` 25 · `ReviewedByUserName` 1 · **صفر** عمود رقمي |

**القياس النهائي (بالأمر):**

| البند | الرقم |
|---|---|
| `dotnet build --no-incremental` | **0 Errors · 118 Warnings** (= خط الأساس) |
| معرّفات التدقيق الرقمية في `Common` · `Models` · `DTO` · `DataAccess/Repositories` · `Desktop/Services` · `Screens` | **0** في كل منها |
| قراءات خاصية `*.CreatedByUserId` في `Business` | **0** |
| `Business` | **50** — أسماء بارامترات `int createdByUserId` في توقيعات خدمات BLL (لا تُخزَّن ولا تُقرأ — دَين تسمية فقط) |
| `DataAccess/Configurations` | **2** — تعليقان فقط |
| أعمدة الأسماء في الـsnapshot | **53** |

**لم يُنفَّذ بقرار المالك:** تطبيق الهجرات على قاعدة البيانات — المالك يتولاها.

### الجولة 4 — 2026-11-20 · W5 + W7 (عرض اسم المنفّذ وحفظه في كل شاشات الماستر الـ11)

**أمر المالك (2026-11-20) — نصّه الحرفي:** «and also show at DGV and save at database with data current UserName when add & update for all»
**قراراته في نفس الجلسة:** (1) النطاق = **11 شاشة ماستر** (لا كل شاشات النظام) · (2) عمودان: **«أنشأه»** و**«آخر تعديل»** · (3) الشجرة المتسخة (≈90 ملفاً من `TASK-027/028` وموجات المصمّمات) **لا تُمسّ**، ويُلتزم فقط بملفات هذه المهمة.

**ما هو منفَّذ أصلاً (بالقياس):** الحفظ في القاعدة يعمل — `SalesDbContext.StampAuditUserNames()` في `SaveChanges`/`SaveChangesAsync` يختم `CreatedByUserName` عند الإضافة و`UpdatedByUserName` عند التعديل من `DesktopCurrentUserProvider` (singleton ← `ISessionService`). **الفجوة كانت العرض فقط:** العقود لا تحمل الاسمين، والشبكات لا تعرضهما.

**جرد الملفات المُغلَق (51 ملف كود + سجل واحد — `RULE-N201`):**

| المجموعة | العدد | الملفات |
|---|---|---|
| `DTO` | 12 | `CustomerDtos` · `SupplierDtos` · `ProductDtos` · `CategoryDtos` · `UnitDtos` · `WarehouseDtos` · `Responses/CashBoxDto` · `Responses/CustomerReceiptDto` · `Responses/ExpenseDto` · `Responses/ProductCategoryDto` · `Responses/ProductUnitDto` · `UserDtos` |
| `Business/Services` | 11 | `CustomerService` · `SupplierService` · `ProductService` · `ProductUnitService` · `ProductCategoryService` · `UnitService` · `WarehouseService` · `CashBoxService` · `UserService` · `ExpenseService` · `CustomerReceiptService` |
| `Services/Direct` | 1 | `DirectCategoryService` (خريطة `ProductCategoryDto` ← `CategoryDto`) |
| `Services/Mock` | 10 | `MockCustomer` · `MockSupplier` · `MockProduct` · `MockCategory` · `MockUnit` · `MockWarehouse` · `MockCashBox` · `MockUser` · `MockExpense` · `MockCustomerReceipt` |
| بيانات Mock الأولية | 6 | `MockData` · `MockLookupsData` · `MockSuppliersData` · `MockExpensesData` · `MockCustomerReceiptsData` · `MockSecurityData` |
| `Screens/**` (`.cs` فقط) | 11 | `frmCRUDCustomerMaster` · `frmCRUDCSupplierMaster` · `frmCRUDCProductMaster` · `frmCRUDCProductUnitMaster` · `frmCRUDCategoryMaster` · `frmCRUDUnitMaster` · `frmCRUDWarehouseMaster` · `frmCRUDCashBoxMaster` · `frmCRUDUserMaster` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` |
| **المجموع** | **51** | 12 + 11 + 1 + 10 + 6 + 11 |

**العقد الملزم:** تُضاف الخاصيتان **اختياريتان في نهاية** كل record بقيم افتراضية `null` — فلا ينكسر أي مُنشئ موجود (Mock/بذور/اختبارات المالك):
`string? CreatedByUserName = null, string? UpdatedByUserName = null`

**الموجات (≤ 4 وكلاء · بناء أخضر بعد كل موجة — `RULE-N159`):**

| الموجة | الوكلاء | الملفات |
|---|---|---|
| W4-A | 4 × `backend-architect` | 12 عقداً + 11 خدمة + `DirectCategoryService` |
| W4-B | 4 × `ui-agent` | 10 خدمات Mock + 6 ملفات بذور (حقن `ICurrentUserProvider` وختم الاسم في الإضافة/التعديل) |
| W4-C1..C3 | 11 × `ui-agent` (4+4+3) | 11 شاشة ماستر (`.cs` فقط — لا `.Designer.cs`) |
| W4-R | `code-reviewer` + `implement-agent` | مراجعة واحدة + قائمة اختبار عربية |

**البوابات:** لا تغيير هيكل (`RULE-N198`) · لا ترحيل · لا `Models/**` · لا `DataAccess/**` · لا `Helpers/**` · لا `.Designer.cs` · لا `Program.cs`. موثّق قرار المالك أعلاه كموافقة السلوك (تاريخ + نص)، والعرض يُراجع بعد التسليم.

### ⏸ توقف مؤقت — 2026-11-20 18:31 (تصادم جلستين على نفس الشجرة)

**السبب المقيس:** جلسة أخرى تعمل على **`TASK-030`/`TASK-031`** في نفس مجلد العمل:
- `HEAD` تحرّك أثناء جلستنا: `50a1635` ← **`b93494f`** «fix(products): persist the base-unit barcode on edit (TASK-030)» في **18:10:10**.
- الجلسة الأخرى **نشطة**: كتبت `Business/Services/ProductService.cs` في **18:29:59**، وسلسلتها غير الملتزمة تشمل `Models/Product.cs` · `ProductConfiguration` · `ProductRequests` · `ProductImportService` · `MockProductDesktopService` · `MockData` · `MockSalesInvoiceDesktopService`.
- **قرار المالك:** التوقف حتى تُلتزم `TASK-031` (لا عمل في الشجرة المشتركة حتى إشعار).

**ما أُنجز وتحقّق قبل التوقف:**

| الموجة | الحالة | الدليل |
|---|---|---|
| W4-A — 12 عقداً + 11 خدمة + `DirectCategoryService` | ✅ | `dotnet build` = **0 Errors · 112 Warning(s)** |
| W4-B — 10 خدمات Mock + 6 ملفات بذور (حقن `ICurrentUserProvider` + ختم الاسم) | ✅ | `dotnet build` = **0 Errors · 112 Warning(s)** |
| W4-C1 — 4 شاشات: `frmCRUDCustomerMaster` · `frmCRUDCSupplierMaster` · `frmCRUDCProductMaster` · `frmCRUDCProductUnitMaster` | ✅ منفَّذة | بوابة البناء محجوبة مؤقتاً بتصادم الجلسة |
| W4-C2/C3 — 7 شاشات متبقية | ⏳ | `Category` · `Unit` · `Warehouse` · `CashBox` · `User` · `Expenses` · `CustomerReceipts` |
| W4-R — مراجعة + قائمة اختبار + التزام | ⏳ | بعد استقرار الشجرة |

**إفصاح إلزامي (خطأ في التقدير من الـOrchestrator):** عند اكتشاف تعديلات `TASK-031` ظُنّت لأول مرة تجاوزاً خارج النطاق، فأُعيدت **7 ملفات** إلى `HEAD` (`Product.cs` · `ProductRequests` · `ProductConfiguration` · `ProductImportService` · `MockSalesInvoiceDesktopService` · `MockProductDesktopService` · `MockData`) وحُذف الملف غير المتعقَّب `docs/TASKS/TASK-031-remove-product-barcode.md`. الجلسة الأخرى أعادت الكتابة بعدها (`ProductService.cs` 18:29:59). **صفر commits من هذه الجلسة.**

**تنبيه عند الالتزام من الجلسة الأخرى:** الشجرة تحتوي أيضاً ملفات هذه المهمة (12 DTO · 11 Business · 10 Mock · 6 بذور · 4 شاشات · `TASK-007`). يجب أن تُلتزم **بالمسارات المسمّاة فقط**، لا `git add -A`، وإلا دخلت أعمال هذه المهمة في التزام `TASK-031`.

**خطة الاستئناف (بالترتيب):**
1. `git log -1 --format="%h %ci %s"` — التأكد من ظهور التزام `TASK-031` فوق `b93494f`.
2. `git status --porcelain` — صفر ملفات `TASK-030/031` في الشجرة.
3. `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=…` — **0 Errors**.
4. إعادة تطبيق اسمين تدقيقيين على مسار الباركود إن لزم بعد التزام `TASK-031` (خصوصاً `ProductService.MapToDto` و`MockProductDesktopService`/`MockData`) — **بعد** الاستقرار فقط.
5. W4-C2 (4 وكلاء) ثم W4-C3 (3 وكلاء) ← بناء بعد كل موجة.
6. `code-reviewer` + `implement-agent` ← ثم تحديث هذا السجل + الالتزام بمسارات المهمة وحدها.


`docs/database-schema.md` أُعيد تحريره بالكامل للهدف الجديد: §1.2 تسلسل الوراثة بالأسماء النصية · §1.6 حدّ الوحدة · §2 القرار + الترتيب الخمسي + نص الموافقة · §4 ملاحظة أن أعمدة الهوية هدف لا snapshot · §10 انحراف 7 محدَّث · §11 سجل تغييرات الهيكل. **قياس بعد التحرير:** `Users(Id)` = **0** · `nvarchar(100)` = **68** · `CreatedByUserName` = **30** · `UpdatedByUserName` = **26**.

### الجولة 2 — 2026-11-17 · W1 + W1b
`AuditableEntity` نال `CreatedByUserName`/`UpdatedByUserName` + overload اختياري · `ICurrentUserProvider` جديد · الأربعة كيانات اليدوية نالت حقول الاسم + بارامتراً اختيارياً. **البناء:** `dotnet build .\SalesSystem.slnx` = **0 Errors · 0 Warnings**.

---

## 5) معيار الإغلاق

1. `dotnet build .\SalesSystem.slnx` = **0 Errors**.
2. صفر إشارة إلى `CreatedByUserId`/`UpdatedByUserId` في الحل (عدا سجل الهجرة التاريخي).
3. ترحيلان فقط: إضافة + تعبئة، ثم إزالة — وقراءة SQL المولَّد (صفر `ALTER COLUMN`).
4. الوثيقة مطابقة للـsnapshot بعد التنفيذ.
5. مراجعة واحدة + قائمة اختبار يدوي عربية.

---

### الجولة 4 — 2026-11-20/21 · أعمدة «أنشأه» / «آخر تعديل» في 11 شاشة دليل (منجزة، بانتظار الالتزام)

**النطاق المنفَّذ:** عرض اسم المستخدم الحالي في شبكة كل شاشة دليل + حفظه في القاعدة عند الإضافة والتعديل — 11 شاشة.

| الطبقة | العدد | التفصيل |
|---|---|---|
| DTO | 12 | وسيطان اختياريان أخيران: `string? CreatedByUserName = null, string? UpdatedByUserName = null` |
| BLL | 11 | سطرا تمرير في `MapToDto` فقط — بلا منطق جديد |
| Direct | 1 | `DirectCategoryService` (الغلاف الوحيد من نوعه في الموجة) |
| Mock | 10 + 6 بذور | ختم من `SalesSystem.Common.ICurrentUserProvider` (نفس مصدر `SalesDbContext.StampAuditUserNames`) + أسماء عربية في البذور |
| الشاشات | 11 | العمودان مضافان في بناء `DataTable`/الصفوف + عنوانان عربيان — إضافي فقط بلا حذف أو إعادة ترتيب أي عمود قائم |

**الحفظ في القاعدة:** لم يُكتب كود جديد — `SalesDbContext.StampAuditUserNames()` (الميزة 74–200) يختم الأسماء من الجلسة على كل `AuditableEntity` عند الإضافة/التعديل. قياس القاعدة الحيّة `SalesSystem_V1_Test`: **22** عموداً باسم `CreatedByUserName` و**20** باسم `UpdatedByUserName`.

**عيبان سابقان أُصلحا في الطريق (ليسا من هذه الموجة):** مصمّما `frmCRUDCExpensesMaster` و`frmCRUDCustomerReceiptsMaster` فقدا **كل** كتلة أعمدة الشبكة (`Columns.AddRange` = 0) في موجتي الثيم/إعادة التسمية ⇒ كانت `Rows.Add` ترمي عند كل تحميل. أُعيدت الأعمدة الأصلية حرفياً من `0a5fb2b` و`bbe5e8b^` + العمودان الجديدان، والعدد مطابق (**9 = 9** و**10 = 10**).

**عزل التنفيذ (قرار مالك):** العمل نُفِّذ في **worktree معزول** `task/audit-usernames` من `b93494f` لأن جلسة أخرى كانت تكتب على نفس الملفات في الشجرة الرئيسية وتُبطل البناء. **الشجرة الرئيسية لم تُمسّ**، وعمل `TASK-030/031` فيها كما هو. لقطة عمله محفوظة في `C:\Users\ALlahabi\AppData\Local\Temp\opencode\task031-park-20261120-190716`.

**الأدلة:** `dotnet build .\SalesSystem.slnx` في الشريط = **0 Errors · 80 Warning(s)** · مخرج التشغيل للاختبار: `ss-artifacts-wt\bin\SalesSystem.Desktop\debug\SalesSystem.Desktop.exe`.

**ملف إضافي مُبرَّر (خارج جرد الـ51):** `Screens/CashBoxes/Forms/frmListCashBoxTransactions.cs` — إصلاح ترجمة لا سلوك: إعادة التسمية في `fa97956` أبطلت `frmExpensesMaster`، وشجرة الأب لا تُترجَم بدونه (`frmCRUDCExpensesMaster` + `SelectRecord`). يُسجَّل بالاسم ويُعدّ الملف **52** في الجرد (`RULE-N178` الاستثناء أ).

**مراجعة `code-reviewer` (2026-11-21):** الحكم **APPROVED WITH NOTES — 0 Blocker · 0 Major · 4 Minor**، وأُغلقت الأربعة: جدول الجولة صُحّح (BLL 11 + Direct 1) · `MockProductDesktopService` لم يعد يختم `UpdatedByUserName` على الإدراج (مطابقة `SalesDbContext`: لا ختم للمُعدِّل عند الإضافة) · `PostAsync`/`CancelAsync` في `MockExpense` و`MockCustomerReceipt` تختمان المُعدِّل كما يفعل الوضع الحقيقي · الملف الـ52 سُجِّل أعلاه. **قياس المراجع:** الأعمدة المعلنة في المصمّمين المرمّمين = قيم `Rows.Add` (**9=9** و**10=10**) · صفر `MessageBox` · صفر `.resx`/`Program.cs`/`Models/**`/`DataAccess/**` · صفر `Cells["..."]` · صفر تغيير مالي/مخزني.

**المتبقي:** دمج الفرع في `master` بعد استقرار شجرة المالك (تحمل ~150 ملفاً غير ملتزم من جلسة أخرى).
