# TASK-071 — فصل الأرصدة الافتتاحية عن استيراد الأصناف + شاشة استيراد أرصدة افتتاحية من Excel + Sub-menu المخزون

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-071` |
| العنوان | فصل الأرصدة الافتتاحية عن استيراد الأصناف + شاشة استيراد أرصدة افتتاحية من Excel + Sub-menu المخزون |
| الحجم | `L` (شريحتان متتاليتان: استيراد الأصناف + شاشة جديدة وقائمة المخزون) |
| الطبقة | **واجهة Desktop فقط** — بلا باك-إند · بلا هيكل · بلا ترحيلات · بلا Mock |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — ✅ اكتملت الشريحتان (أ) و(ب) · البناء **0 Errors / 78 Warning(s)** (بعد الشريحتين وبعد إصلاح 7 ملاحظات وبعد إغلاق الـ3 Minor الأخيرة) · المراجعة المستقلة: جولة 1 **0B/2M/5m** + Security **0B/0M/0m** ← أُصلحت الـ7 ← جولة تحقق **0B/0M/3m** ← أُغلقت الـ3 (grep = 0 نسخ محلية) · تصديق `mock-qa` (قراءة فقط): **`مؤهل للمراجعة (Mock-ready)`** · ⏳ **بانتظار اختبار/اعتماد المالك وموافقته على الرفع** (`RULE-N232`) — لا موافقة/رفع مسجَّل (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | حساسة — تلامس مسار كميات مخزون/تسوية «بضاعة أول المدة» عبر العقود المكتبية القائمة فقط (`IInventoryAdjustmentDesktopService` · `IInventoryAdjustmentLine`/DTOs · `IProductDesktopService` · `IWarehouseDesktopService` · `IProductUnitDesktopService` حسب ما هو قائم) — بلا تعديل باك-إند — وموافقة المالك المكتوبة قبل commit/push (`RULE-N232`) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) — شريحتان متتاليتان بوكيل مستقل لكل شاشة (`RULE-N156`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم (مهمة حساسة) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | الشريحة أ: `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.cs` + `.Designer.cs` + **جديد** `SalesSystem/SalesSystem.Desktop/Helpers/ExcelTemplateStyleHelper.cs` + **جديد** `SalesSystem/SalesSystem.Desktop/Helpers/ExcelCellReadHelper.cs` + **جديد** `SalesSystem/SalesSystem.Desktop/Helpers/InventoryAdjustmentDraftHelper.cs` + `SalesSystem/SalesSystem.Desktop/Helpers/ExportHelper.cs` (توحيد بناء صيغ Excel) · الشريحة ب: **جديد** `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.cs` + `.Designer.cs` + `SalesSystem/SalesSystem.Desktop/Screens/frmMain.cs` + `.Designer.cs` + `SalesSystem/SalesSystem.Desktop/Program.cs` (تسجيل النموذج في DI only) + استهلاك البيتين في `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` و`frmAddUpdateInventoryAdjustment.cs` |

## 1. الهدف / المشكلة
الخلط بين بيانات الأصناف والرصيد الافتتاحي في شاشة واحدة (`frmImportProductsExcel`) يجعل عملية الاستيراد غير ذرّية ويرفع مخاطر البيانات (إنشاء صنف ثم فشل ترحيل التسوية أو العكس). الهدف الفصل بين المسؤوليتين:

1. **`frmImportProductsExcel` للأصناف فقط:** إزالة أعمدة/منطق الكمية الافتتاحية وتاريخ الانتهاء والمخزن وترحيل التسوية منها، وتحديث القالب بـ**صف شرح + صف مثال + رأس أخضر**، وقراءة الرؤوس **بالاسم** مع تجاهل صفوف الشرح/المثال برمجياً.
2. **شاشة جديدة مستقلة `frmImportOpeningStockExcel`:** تنزيل ملف Excel مُعبّأ بالأصناف المفلترة ووحداتها، ثم استيراد الكميات الافتتاحية بأي وحدة (وحدة واحدة أو أكثر لنفس الصنف تُجمع بالأساسي) مع تكلفة وتاريخ انتهاء إلزامي عند `TrackExpiry` وكمية > 0، معاينة/تحقق عربي، ثم ترحيل **مستند تسوية `Opening` واحد** للمخزن المختار عبر `IInventoryAdjustmentDesktopService` وإلغاء المسودة عند أي فشل (بلا أثر جزئي).
3. **`frmMain`:** تحويل بند المخزون إلى **Sub-menu «بضاعة أول المدة»** فيه: «إدخال رصيد افتتاحي (يدوي)» → `frmOpeningStock` · «استيراد أرصدة افتتاحية من Excel» → `frmImportOpeningStockExcel`، مع تسجيل النموذج الجديد في DI.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.7 (سلامة المخزون — `RULE-N207` · `RULE-N209` · `RULE-N213` · `RULE-N217` · `RULE-N225`) · §2.12 (UI Conventions) · §2.18 (Keyboard & Focus) · §2.19 (Palette) · §2.21 (New Form DoD) · §2.27 (Mandatory Helpers) · §2.30 (`RULE-N169`…`RULE-N172` — المكان الواحد) · §2.33 (`RULE-N204` — صيغة `Convert.ToInt32` في المصمّم) · §2.34 (Layout Order & Grouping) · §2.35 (Runtime == Design) · §2.45 (Direction & Quick Question Protocol)
  - `docs/team/DIRECTION-PROTOCOL.md`
  - `docs/TASKS/TASK-068-import-products-excel-fix.md` · `docs/TASKS/TASK-034-opening-stock-units-batches.md` · `docs/TASKS/TASK-033-inventory-movement-type-unification.md` · `docs/TASKS/TASK-045-mock-inventory-parity-batches.md` · `docs/TASKS/TASK-046-batch-expiry-date.md` (سياق الرصيد الافتتاحي والدفعات)
  - العقود المكتبية القائمة (قراءة فقط — بلا تعديل): `IInventoryAdjustmentDesktopService` · `IProductDesktopService` · `IProductUnitDesktopService` · `IWarehouseDesktopService` (حسب ما تستهلكه الشاشات فعلاً) وDTOs/الطلبات الخاصة بها
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  - **الشريحة أ — استيراد الأصناف (وكيل مستقل):**
    - `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.Designer.cs`
    - **جديد:** `SalesSystem/SalesSystem.Desktop/Helpers/ExcelTemplateStyleHelper.cs` (بيت واحد لتنسيق قوالب Excel الخضراء المشترك — ويشمل توحيد صيغ تنسيق أرقام/تاريخ Excel ومنع بقائها حرفية في الشاشتين — Minor #6)
  - **الشريحة ب — الشاشة الجديدة + القائمة (وكيل مستقل):**
    - **جديد:** `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.cs`
    - **جديد:** `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.Designer.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/frmMain.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs`
    - `SalesSystem/SalesSystem.Desktop/Program.cs` (**تسجيل النموذج في DI only**)
  - **توسيع معتمد من المدير بعد المراجعة المستقلة (جولة إصلاح الـMajor #1 و#2 وMinor #6 — `RULE-N172`):**
    - **جديد:** `SalesSystem/SalesSystem.Desktop/Helpers/ExcelCellReadHelper.cs` — بيت قراءة خلايا Excel المشترك بين شاشتي الاستيراد (`ReadText` · `ReadDecimal` + `PlainDecimalStyles` · `ReadDate` · `TryReadPositiveInt` · `TryReadTrackExpiry` · `IsRowEmpty` · `NormalizeForCompare` + توحيد `_DecimalOf`/`_TextOf`/`_RejectPreviewRow`/`_ReadHeaderMap`) لإنهاء تكرار Major #1.
    - **جديد:** `SalesSystem/SalesSystem.Desktop/Helpers/InventoryAdjustmentDraftHelper.cs` — بيت إلغاء مسودة التسوية بهدوء (`CancelDraftQuietlyAsync` يعيد `bool`) لإنهاء النسخة الثالثة Major #2.
    - **تعديل إضافي داخل النطاق (بلا تغيير سلوك):** `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` و`SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.cs` — استهلاك بيت إلغاء المسودة وحذف النسخ المحلية.
    - **معدّل (جولة تحقق Minor — توحيد بناء صيغ Excel):** `SalesSystem/SalesSystem.Desktop/Helpers/ExportHelper.cs` — توحيد بناء صيغ Excel (N2) بحيث لا تبقى نسخة حرفية في الشاشتين.

> **القائمة المغلقة النهائية (الملفات الملموسة فعلياً — 13 ملفاً):**
> - **جديد (5):** `Helpers/ExcelTemplateStyleHelper.cs` · `Helpers/ExcelCellReadHelper.cs` · `Helpers/InventoryAdjustmentDraftHelper.cs` · `Screens/Inventory/Forms/frmImportOpeningStockExcel.cs` + `.Designer.cs`.
> - **معدّل (8):** `Helpers/ExcelTemplateStyleHelper.cs` (أُضيف له توحيد صيغ تنسيق الأرقام/التواريخ — Minor #6) · `Helpers/ExportHelper.cs` (توحيد بناء صيغ Excel — N2) · `Screens/Products/Forms/frmImportProductsExcel.cs` + `.Designer.cs` · `Screens/frmMain.cs` + `.Designer.cs` · `Program.cs` (سطر تسجيل DI فقط) · `Screens/Inventory/Forms/frmOpeningStock.cs` · `Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.cs`.

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل
### الشريحة أ — `frmImportProductsExcel` (الأصناف فقط)
- إزالة أعمدة/منطق **الكمية الافتتاحية** و**تاريخ الانتهاء** و**المخزن** و**ترحيل التسوية** من الشاشة وقالبها (تبقى مسؤولية الشاشة الجديدة `frmImportOpeningStockExcel`).
- تحديث قالب Excel: **صف شرح + صف مثال + رأس أخضر** — والرأس يُقرأ **بالاسم**، ويُتجاهل برمجياً صف الشرح وصف المثال فلا يُستورد المثال.
- إخراج تنسيق القالب الأخضر المشترك إلى البيت الواحد الجديد `Helpers/ExcelTemplateStyleHelper.cs` (`RULE-N169`…`RULE-N172`).

### الشريحة ب — `frmImportOpeningStockExcel` + القائمة
- **تنزيل ملف Excel:** مُعبّأ مسبقاً بالأصناف المفلترة (حسب تصفية الشاشة) ووحداتها (وحدة أساسية ووحدات أخرى) ليقوم المستخدم بتعبئة الكميات.
- **الاستيراد:** كميات افتتاحية بأي وحدة — وحدات متعددة لنفس الصنف تُجمع **بالوحدة الأساسية** (`RULE-N207`)؛ التكلفة وتاريخ الانتهاء إلزاميان عند `TrackExpiry` (`RULE-N217`)، والكمية > 0.
- **معاينة/تحقق عربي:** رفض واضح بالعربية لأي صف مخالف بلا كتابة.
- **الترحيل:** مستند تسوية **`Opening` واحد** للمخزن المختار عبر `IInventoryAdjustmentDesktopService` (كمية/فرق موقّع وفق `RULE-N225` و`RULE-N213`)، و**إلغاء المسودة عند أي فشل** فلا أثر جزئي.
- **`frmMain`:** تحويل بند المخزون إلى Sub-menu «بضاعة أول المدة» وفيه: «إدخال رصيد افتتاحي (يدوي)» → `frmOpeningStock` · «استيراد أرصدة افتتاحية من Excel» → `frmImportOpeningStockExcel`.
- **`Program.cs`:** تسجيل `frmImportOpeningStockExcel` في DI فقط (`RULE-N10`).
- **جولة إصلاح ملاحظات المراجعة المستقلة (توسيع معتمد من المدير — §2/§9):**
  - `ExcelCellReadHelper.cs`: بيت واحد لقراءة خلايا Excel يستهلكه الستيرادان وينهي تكرار Major #1 (`RULE-N172`).
  - `InventoryAdjustmentDraftHelper.cs`: بيت واحد لإلغاء مسودة التسوية بهدوء يستهلكه المستدعون الثلاثة (ومنهم `frmOpeningStock.cs` و`frmAddUpdateInventoryAdjustment.cs` — استهلاك وحذف النسخ المحلية بلا تغيير سلوك) وينهي Major #2.
  - `ExcelTemplateStyleHelper.cs`: توحيد صيغ تنسيق أرقام/تاريخ Excel ومنع بقائها حرفية في الشاشتين — Minor #6.
  - إغلاق الـMinor الباقية: (3) تصفير كاش رصيد المخزن عند فشل التحميل · (4) تمييز فشل `_GetUnitsAsync` عن «بلا وحدات» · (5) إبلاغ رقم المسودة عند فشل إلغائها · (7) عدم إعلان «لم يُرحَّل» إذا نجح `Post` ثم حدث استثناء في بناء الرسالة.
  - **جولة تحقق (3 Minor أُغلقت):** (أ) إبلاغ رقم المسودة `AdjustmentNo` بدل `Id` في التنبيه · (ب) توحيد بناء صيغ Excel مع `Helpers/ExportHelper.cs` (N2) · (ج) توحيد `_DecimalOf`/`_TextOf`/`_RejectPreviewRow`/`_ReadHeaderMap` في `ExcelCellReadHelper.cs` (grep = 0 نسخ محلية).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. النطاق **واجهة Desktop فقط** — أي نقص في عقد مكتبي قائم يُبلَّغ لـEMP-001 ولا يُعدَّل. القاعدة الحاكمة للمكان الواحد: `ExcelTemplateStyleHelper.cs` بيت واحد لتنسيق القوالب يستهلكه القالبان، و`ExcelCellReadHelper.cs` بيت قراءة الخلايا، و`InventoryAdjustmentDraftHelper.cs` بيت إلغاء المسودة.

## 4. مخرج العمل المطلوب (المسار)
- الشريحة أ: تعديل ملفّي `frmImportProductsExcel` + إنشاء `Helpers/ExcelTemplateStyleHelper.cs`.
- الشريحة ب: إنشاء `frmImportOpeningStockExcel.cs` + `.Designer.cs` · تعديل `frmMain.cs` + `.Designer.cs` · سطر تسجيل في `Program.cs`.
- تقرير تسليم في المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · نتيجة البناء (`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` = **0 Errors**) · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`).
- EMP-008 يسجّل تقرير التسليم في `TASK-071` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.Business/**` · `SalesSystem/SalesSystem.DataAccess/**` · `SalesSystem/SalesSystem.Models/**` · `SalesSystem/SalesSystem.DTO/**` · `SalesSystem/SalesSystem.Common/**`
- `SalesSystem/SalesSystem.Desktop/Services/**` (بما فيها `Mock/**` و`Direct/**` و`Interfaces/**`) — المكبدات ممنوعة افتراضياً (`RULE-N231`)
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` (`RULE-N216`) — أي إنشاء/تعديل/حذف ترحيل أو أمر `dotnet ef` ممنوع على الوكلاء
- أي شاشة أخرى غير المذكورة في §2 — (`frmOpeningStock` و`frmAddUpdateInventoryAdjustment` مسموحان **فقط** لاستهلاك بيت إلغاء المسودة وحذف النسخ المحلية بلا تغيير سلوك) · أي Control أو Helper آخر غير الملفات المغلقة في §2 (بما فيها `Helpers/ExportHelper.cs` المسموح **فقط** لتوحيد بناء صيغ Excel — N2)
- `docs/MOCK-COVERAGE.md` — ملاحظات `mock-qa` المسجَّلة للتحديث لاحقاً بيد مالكها (لم تُعدَّل في هذه المهمة)
- `SalesSystem/SalesSystem.Tests/**` وأي اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`)
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001) ولا تعديل `.opencode/**` أو `opencode.json`
- `git add` / `commit` / `push` — بلا موافقة مالك مكتوبة مسجَّلة في §8 أولاً (`RULE-N232`/`RULE-N233`)
- أي عمل غير مذكور في §3

## 6. معايير القبول القابلة للتحقق
> **حالة التسليم:** التنفيذ والبناء والمراجعات وتصديق `mock-qa` مكتملة · **يبقى التحقق التشغيلي (الاختبار اليدوي) واعتماد المالك وموافقة الرفع مسؤولية المالك** (`AGENTS.md §2.31` · `RULE-N232`).
- [x] **بناء 0 Errors** — `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Errors / 78 Warning(s)** — بعد الشريحتين · بعد إصلاح 7 ملاحظات · وبعد إغلاق الـ3 Minor الأخيرة.
- [x] **شاشة الأصناف بلا أثر للرصيد الافتتاحي:** `frmImportProductsExcel` وقالبها خاليان من الكمية الافتتاحية/تاريخ الانتهاء/المخزن/ترحيل التسوية.
- [x] **قالب الأصناف بشرح ومثال ورأس أخضر** — وقراءة الرؤوس بالاسم، و**لا يُستورد صف المثال** (يُتجاهل برمجياً).
- [x] **الملف الثاني (`frmImportOpeningStockExcel`) يُملأ بالأصناف المفلترة ووحداتها** عند التنزيل.
- [x] **الوحدات المتعددة لنفس الصنف تُجمع بالوحدة الأساسية** (`RULE-N207`).
- [x] **تاريخ الانتهاء إلزامي** عند `Product.TrackExpiry = true` (`RULE-N217`) والكمية > 0.
- [x] **الترحيل تسوية `Opening` واحدة** بالمخزن المختار عبر `IInventoryAdjustmentDesktopService`، **ولا أثر جزئي عند الفشل** (إلغاء المسودة عند أي خطأ — `RULE-N209`/`RULE-N213`/`RULE-N225`) — وإبلاغ رقم المسودة `AdjustmentNo` عند فشل الإلغاء.
- [x] **القائمة تعرض البندين** تحت Sub-menu «بضاعة أول المدة»: «إدخال رصيد افتتاحي (يدوي)» → `frmOpeningStock` و«استيراد أرصدة افتتاحية من Excel» → `frmImportOpeningStockExcel` + تسجيل DI للنموذج الجديد.
- [x] **قواعد المكان الواحد والألوان:** `ExcelTemplateStyleHelper.cs` بيت تنسيق القوالب · `ExcelCellReadHelper.cs` بيت قراءة خلايا Excel · `InventoryAdjustmentDraftHelper.cs` بيت إلغاء مسودة التسوية · `ExportHelper.cs` توحيد بناء صيغ Excel (N2) (`RULE-N169`…`RULE-N172`) · ألوان المصمّم بصيغة `RULE-N204` · التطابق مع الشاشة المرجعية.
- [x] **إغلاق ملاحظات المراجعة السبع (2M/5m):** (1) قراءة خلايا Excel من بيت واحد · (2) إلغاء مسودة التسوية من بيت واحد بلا نسخة محلية في الشاشات الثلاث · (3) تصفير كاش رصيد المخزن عند فشل التحميل · (4) تمييز فشل `_GetUnitsAsync` عن «بلا وحدات» · (5) إبلاغ رقم المسودة عند فشل إلغائها · (6) لا صيغة تنسيق رقم/تاريخ حرفية في شاشتين · (7) نجاح `Post` ثم استثناء في بناء الرسالة لا يُعلن «لم يُرحَّل».
- [x] **إغلاق الـ3 Minor من جولة التحقق:** رقم المسودة `AdjustmentNo` بدل `Id` في التنبيه · توحيد بناء صيغ Excel مع `ExportHelper` (N2) · توحيد `_DecimalOf`/`_TextOf`/`_RejectPreviewRow`/`_ReadHeaderMap` في `ExcelCellReadHelper` (grep = 0 نسخ محلية).
- [x] **0 Blocker** في مراجعة `EMP-006` المستقلة (مهمة حساسة): جولة 1 `0B/2M/5m` + Security `0B/0M/0m` ← أُصلحت الـ7 ← جولة تحقق `0B/0M/3m` ← أُغلقت الـ3 · **تصديق `mock-qa` (قراءة فقط): `مؤهل للمراجعة (Mock-ready)`** · قائمة الاختبار اليدوي العربي مسؤولية المالك (`RULE-N116`/`RULE-N119`).
- [x] صفر ملفات خارج القائمة المغلقة النهائية (§2)، وسجل التسليم يذكر الأدلة.
- [x] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push — **بانتظار موافقة المالك (`RULE-N232`)**.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط بعد التسليم (المهمة حساسة) |
| هل المهمة حساسة؟ | حساسة — مسار كميات مخزون/تسوية «بضاعة أول المدة» (عبر العقود المكتبية القائمة بلا تعديل باك-إند) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اعتماد مالك مكتوب مؤرخ قبل `DONE` وقبل أي `commit/push` (`RULE-N232`) |
| هل يُسمح بأمر shell؟ | لا — إلا أمر البناء `dotnet build` للتحقق (إن كان الموظف من يملكه) |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً (`RULE-N232` · كومِت واحد مستقل = مهمة/إصلاح — `RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> لا اقتباس مالك مسجَّل بعد في هذه البطاقة — أُنشئت بتكليف EMP-001 (2026-12-23)، واكتملت جولات التنفيذ والإصلاح والتحقق وتصديق `mock-qa` (0 Blocker · 0 Major مفتوح).
> ⏳ **بانتظار:** اختبار المالك اليدوي واعتماده · وموافقته الكتابية المؤرخة قبل أي `commit/push` (سؤال «هل انتهينا؟ هل نرفع الآن؟» وفق `RULE-N232`) — **لا تُسجَّل موافقة قبل ورودها**. الحالة `AWAITING_OWNER_APPROVAL` / `awaiting-owner`.

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `OPEN` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-070` (تكليف EMP-001) |
| 2026-12-23 | `OPEN` | `PLANNED` | EMP-008 | استيفاء الحقول الكاملة + القائمة المغلقة + خارج النطاق + معايير القبول |
| 2026-12-23 | `PLANNED` | `IN_PROGRESS` | EMP-008 | بدء التنفيذ بتكليف EMP-001 — شريحتان متتاليتان بوكيل مستقل لكل شاشة (`RULE-N156`) · الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | `IN_PROGRESS` | `IN_PROGRESS` (بلا انتقال) | EMP-008 | اكتملت الشريحتان (أ) و(ب) والبناء **0 Errors / 78 Warning(s)** · المراجعة المستقلة (قراءة فقط): **0 Blocker · 2 Major · 5 Minor** + Security Pass **0B/0M/0m** · توسيع القائمة المغلقة (قرار المدير): `ExcelCellReadHelper.cs` + `InventoryAdjustmentDraftHelper.cs` + استهلاك البيت في `frmOpeningStock.cs` و`frmAddUpdateInventoryAdjustment.cs` + `ExcelTemplateStyleHelper.cs` (Minor #6) · **جولة إصلاح الملاحظات قيد التنفيذ** · الحالة تبقى `IN_PROGRESS` في `INDEX.md` — لا موافقة مالك ولا رفع |
| 2026-12-23 | `IN_PROGRESS` | `NEEDS_REVIEW` | EMP-008 | أُصلحت ملاحظات المراجعة السبع كلها (بيتا `ExcelCellReadHelper`/`InventoryAdjustmentDraftHelper` + إصلاحات الـMinor) والبناء **0 Errors / 78 Warning(s)** ← جولة تحقق مستقلة: **0 Blocker · 0 Major · 3 Minor** ← أُغلقت الـ3 الأخيرة (`AdjustmentNo` بدل `Id` · توحيد بناء صيغ Excel مع `ExportHelper` — N2 · توحيد `_DecimalOf`/`_TextOf`/`_RejectPreviewRow`/`_ReadHeaderMap` في `ExcelCellReadHelper` · grep = 0 نسخ محلية) والبناء **0 Errors / 78 Warning(s)** · تصديق `mock-qa` (قراءة فقط): **`مؤهل للمراجعة (Mock-ready)`** |
| 2026-12-23 | `NEEDS_REVIEW` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتملت جولات الإصلاح والتحقق والتصديق (0 Blocker · 0 Major مفتوح) · ⏳ بانتظار اختبار/اعتماد المالك وموافقته على الرفع (`RULE-N232`) — لا موافقة مالك مسجَّلة ولا commit/push · الحالة القانونية في `INDEX.md`: `awaiting-owner` |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة للشريحتين (أ) و(ب) — قراءة فقط | مراجع مستقل (`EMP-006` — قراءة فقط) | **0 Blocker · 2 Major · 5 Minor** + Security Pass **0B/0M/0m** | **Major (1):** تكرار قراءة خلايا Excel بين شاشتي الاستيراد ⇒ بيت واحد `Helpers/ExcelCellReadHelper.cs` (`ReadText` · `ReadDecimal` + `PlainDecimalStyles` · `ReadDate` · `TryReadPositiveInt` · `TryReadTrackExpiry` · `IsRowEmpty` · `NormalizeForCompare`) — `RULE-N172` · **Major (2):** `_CancelDraftQuietlyAsync` نسخة ثالثة ⇒ بيت واحد `Helpers/InventoryAdjustmentDraftHelper.cs` (`CancelDraftQuietlyAsync` يعيد `bool`) وحذف النسخ المحلية من `frmOpeningStock.cs` و`frmAddUpdateInventoryAdjustment.cs` بلا تغيير سلوك — `RULE-N172` · **Minor (3):** عدم تصفير كاش رصيد المخزن عند فشل التحميل · **Minor (4):** `_GetUnitsAsync` يخلط فشل الخدمة مع «بلا وحدات» · **Minor (5):** فشل إلغاء المسودة لا يُبلَّغ برقمها · **Minor (6):** صيغ تنسيق رقم/تاريخ حرفية في شاشتين ⇒ توحيدها في `ExcelTemplateStyleHelper.cs` · **Minor (7):** نجاح `Post` ثم استثناء في بناء الرسالة قد يُعلن «لم يُرحَّل» |
| 2026-12-23 | قرار المدير على توسيع النطاق | `EMP-001` (المدير) — سجّله `EMP-008` | ✅ اعتماد توسيع القائمة المغلقة لإغلاق الـ2M والـMinor المحددة | أُضيف إلى §2 (قائمة مغلقة): `Helpers/ExcelCellReadHelper.cs` (جديد) · `Helpers/InventoryAdjustmentDraftHelper.cs` (جديد) · تعديل إضافي داخل النطاق بلا تغيير سلوك: `frmOpeningStock.cs` و`frmAddUpdateInventoryAdjustment.cs` · و`ExcelTemplateStyleHelper.cs` يشمل توحيد صيغ تنسيق أرقام/تاريخ Excel · **بلا أي مساس بباك-إند أو Mock أو ترحيلات** · **لا موافقة مالك ولا commit/push مسجَّل** |
| 2026-12-23 | جولة إصلاح الملاحظات السبع | `EMP-004` (`ui-agent`) | ✅ أُصلحت الـ7 كلها — البناء **0 Errors / 78 Warning(s)** | بيتا `ExcelCellReadHelper`/`InventoryAdjustmentDraftHelper` + إصلاحات الـMinor (كاش رصيد المخزن · فشل خدمة الوحدات · رقم المسودة · صيغ التنسيق · حماية رسالة النجاح بعد `Post`) |
| 2026-12-23 | جولة تحقق مستقلة (قراءة فقط) | مراجع مستقل (`EMP-006` — قراءة فقط) | **0 Blocker · 0 Major · 3 Minor** | (أ) رقم المسودة `AdjustmentNo` بدل `Id` في التنبيه · (ب) توحيد بناء صيغ Excel مع `ExportHelper` (N2) · (ج) توحيد `_DecimalOf`/`_TextOf`/`_RejectPreviewRow`/`_ReadHeaderMap` في `ExcelCellReadHelper` |
| 2026-12-23 | إغلاق الـ3 Minor الأخيرة | `EMP-004` (`ui-agent`) | ✅ أُغلقت الـ3 — البناء **0 Errors / 78 Warning(s)** · grep = 0 نسخ محلية | أُضيف `Helpers/ExportHelper.cs` إلى القائمة المغلقة (توحيد بناء صيغ Excel — N2) |
| 2026-12-23 | تصديق `mock-qa` (قراءة فقط) | `mock-qa` (`EMP-006`) | ✅ **`مؤهل للمراجعة (Mock-ready)`** | للشاشة الجديدة ومسارها الكامل في وضع `UseMockData=true` (العقود الأربعة لها Mock مسجّل في فرع Mock · البذور كافية · صفر فجوة جديدة) · **ملاحظات لسجل `docs/MOCK-COVERAGE.md` تُحدَّث لاحقاً بيد مالكها (لا تُعدَّل هنا):** `ف-WH-1` (Mock `GetStockAsync` يعيد `CurrentStock` العالمي لكل المخازن ولا يقرأ الدفعات) · تحديث صفوف Inventory/Products لقائمة العقود والشاشات · مراجعة نص `IProductDesktopService` · عدّ النماذج +1 · صف `frmInventoryAddProduct` الميت |
| 2026-12-23 | حالة الاعتماد | — | ⏳ بانتظار المالك | لا موافقة مالك مسجَّلة ولا commit/push — الاختبار اليدوي والاعتماد وموافقة الرفع للمالك (`RULE-N232`) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | **الشريحتان (أ + ب) مكتملتان + جولتا الإصلاح والتحقق والتصديق:** (أ) `frmImportProductsExcel` للأصناف فقط (بلا كمية افتتاحية/تاريخ انتهاء/مخزن/ترحيل تسوية) + قالب Excel بشرح ومثال ورأس أخضر وقراءة رؤوس بالاسم مع تجاهل المثال + بيت `Helpers/ExcelTemplateStyleHelper.cs` · (ب) `frmImportOpeningStockExcel` (تنزيل ملف بالأصناف المفلترة ووحداتها · استيراد كميات بأي وحدة مع جمعها بالأساسي · تكلفة وتاريخ انتهاء إلزاميان عند `TrackExpiry` وكمية > 0 · معاينة/تحقق عربي · ترحيل تسوية `Opening` واحدة بالمخزن المختار وإلغاء المسودة عند الفشل) + `frmMain` Sub-menu «بضاعة أول المدة» بالبندين + تسجيل DI · **الإصلاحات:** بيت `Helpers/ExcelCellReadHelper.cs` · بيت `Helpers/InventoryAdjustmentDraftHelper.cs` (استهلاكه في `frmOpeningStock.cs`/`frmAddUpdateInventoryAdjustment.cs` بلا تغيير سلوك) · توحيد بناء صيغ Excel مع `Helpers/ExportHelper.cs` (N2) · إغلاق الـ2 Major والـ5 Minor والـ3 Minor من جولة التحقق (0 Blocker · 0 Major مفتوح) · تصديق `mock-qa`: `مؤهل للمراجعة (Mock-ready)` |
| الملفات المتغيرة | **القائمة المغلقة النهائية (الملفات الملموسة فعلياً):** جديد — `Helpers/ExcelCellReadHelper.cs` · `Helpers/InventoryAdjustmentDraftHelper.cs` · `Screens/Inventory/Forms/frmImportOpeningStockExcel.cs` + `.Designer.cs` (و`Helpers/ExcelTemplateStyleHelper.cs` جديد في الشريحة أ) · معدّل — `Helpers/ExcelTemplateStyleHelper.cs` · `Helpers/ExportHelper.cs` (توحيد بناء صيغ Excel — N2) · `Screens/Products/Forms/frmImportProductsExcel.cs` + `.Designer.cs` · `Screens/frmMain.cs` + `.Designer.cs` · `Program.cs` (سطر تسجيل DI فقط) · `Screens/Inventory/Forms/frmOpeningStock.cs` · `Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.cs` |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Errors / 78 Warning(s)** — بعد الشريحتين · بعد إصلاح الـ7 · وبعد إغلاق الـ3 Minor الأخيرة · جولة تحقق مستقلة **0 Blocker · 0 Major · 3 Minor** ← أُغلقت الـ3 (grep = 0 نسخ محلية) · تصديق `mock-qa` (قراءة فقط): **`مؤهل للمراجعة (Mock-ready)`** |
| ما لم يُتحقق منه | الاختبار اليدوي للمالك (`AGENTS.md §2.31`) · اعتماد المالك · **commit/push لم يُنفَّذ** — بانتظار موافقة المالك (`RULE-N232`) |
| المخاطر / العوائق المفتوحة | صفر Blocker وصفر Major مفتوح · ملاحظات `docs/MOCK-COVERAGE.md` مؤجَّلة لمالكها (`ف-WH-1` · تحديث صفوف Inventory/Products · مراجعة نص `IProductDesktopService` · عدّ النماذج +1 · صف `frmInventoryAddProduct` الميت) · لا موافقة مالك ولا رفع مسجَّل |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة مستقلة (قراءة فقط): جولة 1 `0B/2M/5m` + Security `0B/0M/0m` ← جولة تحقق `0B/0M/3m` ← أُغلقت الـ3 · تصديق `mock-qa`: `مؤهل للمراجعة (Mock-ready)` |
| مرجع تقرير EMP-008 ذي الصلة | — (هذه البطاقة) |

## 12. ملاحظات وروابط
- بطاقات ذات صلة: `TASK-068` (إصلاح استيراد الأصناف مع دعم الرصيد الافتتاحي — الأصل الذي تفصله هذه البطاقة) · `TASK-034` (الرصيد الافتتاحي: التحويل للوحدة الأساسية والدفعة والتكلفة) · `TASK-033` (نوع الحركة `OpeningBalance` و`InventoryAdjustmentType.Opening`) · `TASK-046` (تاريخ انتهاء الدفعة حسب «الصنف ينتهي؟» — `RULE-N217`) · `TASK-053`/`TASK-055` (`InventoryAdjustmentQuantity.SignedDelta` — `RULE-N225`) · `TASK-013` (إعادة بناء `frmOpeningStock`)
- الطبقة: **واجهة Desktop فقط** — القراءة من العقود المكتبية القائمة (`I*DesktopService`) بلا أي تعديل باك-إند.
- ملكية الملفات (`RULE-N158`): الشريحة أ بوكيل مستقل، والشريحة ب بوكيل مستقل متتالٍ — لا توازي على نفس الملف.
- بيوت الكود المشترك (`RULE-N169`…`RULE-N172`): `Helpers/ExcelTemplateStyleHelper.cs` (تنسيق قوالب Excel الأخضر + صيغ تنسيق الأرقام/التواريخ) · `Helpers/ExcelCellReadHelper.cs` (قراءة خلايا Excel) · `Helpers/InventoryAdjustmentDraftHelper.cs` (إلغاء مسودة التسوية بهدوء) · `Helpers/ExportHelper.cs` (توحيد بناء صيغ Excel — N2) — مضافة إلى القائمة المغلقة بعد المراجعة المستقلة وجولة التحقق (2026-12-23).
- **ملاحظات `docs/MOCK-COVERAGE.md` المؤجَّلة لمالكها (لم تُعدَّل هنا — خارج النطاق):** `ف-WH-1` (Mock `GetStockAsync` يعيد `CurrentStock` العالمي لكل المخازن ولا يقرأ الدفعات) · تحديث صفوف Inventory/Products لقائمة العقود والشاشات · مراجعة نص `IProductDesktopService` · عدّ النماذج +1 · صف `frmInventoryAddProduct` الميت.
- البروتوكول: `docs/team/DIRECTION-PROTOCOL.md` · القالب: `docs/team/TASK-CARD-TEMPLATE.md`
