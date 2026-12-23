# TASK-075 — الافتراضي التلقائي للمخزن/الصندوق + جدار الحماية الثاني

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-075` |
| العنوان | الافتراضي التلقائي للمخزن/الصندوق + جدار الحماية الثاني |
| الحجم | `L` — هيلبر واحد + إعدادات (`SystemSettings`) + شاشتا ماستر + 9 شاشات حركة + محاكاة إعدادات. السبب: العدد الكبير من الشاشات (11 شاشة) مع أن التغيير في كل شاشة نمطي (استدعاء الـHelper) |
| الطبقة | **UI + إعدادات** — `Desktop/Helpers/**` + `Desktop/Screens/**` + `Desktop/Services/Mock/MockSettingsDesktopService.cs` + تحقق/بذرة الإعداد (`StoreSettingsService` · `DbSeeder`) — **بلا** `Models/**` · `DTO/**` · `Migrations/**` — والاستثناء الوحيد المعلن في البطاقة (`RULE-N230`): ملفا الإعداد (`StoreSettingsService.cs` · `DbSeeder.cs`) للتحقق/البذرة فقط |
| الحالة الحالية | `NEEDS_REVIEW` — ✅ منفَّذ (2026-12-23) — بانتظار اختبار المالك اليدوي قبل الرفع — الحالة القانونية في `INDEX.md`: `built` |
| الحالة القديمة المقابلة | `built` |
| الحالة السابقة | `IN_PROGRESS` (`in-progress`) |
| الأولوية | عادية/عالية (تجربة استخدام + حارس سلامة إدخال) |
| الحساسية | عادي — واجهة وإعدادات · **بلا تغيير هيكل وبلا Migration** (`RULE-N198`/`RULE-N216`) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) (يُثبت عند التفويض؛ لا أكثر من موظف أساسي واحد) |
| المراجع المستقل | `EMP-006` — `code-reviewer` عند الحاجة (قراءة فقط) / لا ينطبق |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | ملفات القائمة المغلقة (§2) + تقرير تسليم `docs/reports/TASK-075-default-selection-delivery.md` + تسجيل في `§11` و`docs/TASKS/INDEX.md` عبر EMP-008 |

## 1. الهدف / المشكلة
الشاشات التي تحتاج مخزناً/صندوقاً كانت تبدأ فارغة أو بالعنصر النائب، فيختار المستخدم يدوياً في كل مرة أو يحفظ بلا اختيار. الهدف:
1. **هيلبر واحد (بيت واحد — `RULE-N169`)** في `Helpers/DefaultSelectionHelper.cs`: قيم `DefaultSelectionOptions` + `ApplyWarehouseDefaultAsync` / `ApplyCashBoxDefaultAsync` (يعرضان الاختيار بعرض **«الاسم (الرقم) — افتراضي»**) + `EnsureWarehouseSelected` (الحارس).
2. **حفظ `DefaultCashBox` كمفتاح إعداد في `SystemSettings`** — تحقق في `StoreSettingsService` + بذرة في `DbSeeder` (مفتاح `DefaultWarehouse` قائم بالفعل في `StoreSettingsService.cs` و`DbSeeder.cs`).
3. **شاشتا الماستر** `frmCRUDWarehouseMaster` / `frmCRUDCashBoxMaster` تعرضان «الافتراضي ✓» وتعيّنان الرقم.
4. **تطبيق الافتراضي والحارس** على شاشات: `frmAddUpdateSalesInvoice`، `frmAddUpdatePurchaseInvoice`، `frmOpeningStock`، `frmImportOpeningStockExcel`، `frmAddUpdateInventoryAdjustment`، `frmCRUDCExpensesMaster`، `frmCRUDCustomerReceiptsMaster`، `frmSupplierPaymentDialog`، `frmListCashBoxTransactions`.
5. **`MockSettingsDesktopService`** يحفظ المفتاحين في الذاكرة (اليوم يعيد `Success` فارغاً ولا يقرأ/يكتب المفتاحين).
6. **استثناء**: `frmInventoryFifo` وفلاتر التقارير — لا تُلمس.
7. **جدار الحماية الثاني**: `EnsureWarehouseSelected` يمنع فتح منتقي الأصناف عند غياب مخزن محدد، مع إشعار عربي («لم تقم بتحديد المخزن…») وتركيز يعود إلى `cmbWarehouse`.

> **تعديل بقرار المالك (2026-12-23):** البند 3 أعلاه **أُلغي** — شاشتا الماستر (`frmCRUDWarehouseMaster` · `frmCRUDCashBoxMaster`) **رُجِّعتا كما كانتا** بلا عمود «الافتراضي ✓» ولا زر تعيين جديد؛ الماستر للإضافة/العرض فقط، والافتراضي محلّه الكومبو بوكس في شاشات الإدخال.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- **المدخلات/المراجع:** الملفات المذكورة أدناه + `AGENTS.md` §2.30 (`RULE-N169`…`RULE-N172`) و§2.45 (`RULE-N228`…`RULE-N233`).
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  1. `SalesSystem/SalesSystem.Desktop/Helpers/DefaultSelectionHelper.cs` (**جديد** — بيت واحد)
  2. `SalesSystem/SalesSystem.Desktop/Screens/Warehouses/Forms/frmCRUDWarehouseMaster.cs` (+ `.Designer.cs` إن لزم العرض في المصمّم — `RULE-N145`)
  3. `SalesSystem/SalesSystem.Desktop/Screens/CashBoxes/Forms/frmCRUDCashBoxMaster.cs` (+ `.Designer.cs` إن لزم العرض في المصمّم — `RULE-N145`)
  4. `SalesSystem/SalesSystem.Desktop/Screens/Sales/Forms/frmAddUpdateSalesInvoice.cs`
  5. `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs`
  6. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs`
  7. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.cs`
  8. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.cs`
  9. `SalesSystem/SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.cs`
  10. `SalesSystem/SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs`
  11. `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.cs`
  12. `SalesSystem/SalesSystem.Desktop/Screens/CashBoxes/Forms/frmListCashBoxTransactions.cs`
  13. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSettingsDesktopService.cs`
  14. `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs` (تحقق `DefaultCashBox` فقط)
  15. `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` (بذرة/تحقق المفتاحين فقط)
  16. `docs/TASKS/TASK-075-default-selection-guard.md` (هذه البطاقة)
  17. `docs/TASKS/INDEX.md` (صف `TASK-075`)
  18. `docs/reports/TASK-075-default-selection-delivery.md` (تقرير التسليم — يُنشأ لاحقاً)

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ (`RULE-N230`).

## 3. نطاق العمل
1. **`DefaultSelectionHelper.cs` (جديد — بيت واحد):** `DefaultSelectionOptions` (المفاتيح `DefaultWarehouse`/`DefaultCashBox` + العرض + الرسائل) · `ApplyWarehouseDefaultAsync` · `ApplyCashBoxDefaultAsync` (العرض «الاسم (الرقم) — افتراضي») · `EnsureWarehouseSelected` (الحارس). **ممنوع** نسخة ثانية من العرض/الرسالة في أي شاشة (`RULE-N172`).
2. **الإعدادات:** تحقق `DefaultCashBox` في `StoreSettingsService` (رقم موجب — مطابق لنمط `DefaultWarehouse`) وبذرة المفتاح في `DbSeeder` — **صفر تغيير هيكل/ترحيل** (`RULE-N198`/`RULE-N216`).
3. **شاشتا الماستر:** `frmCRUDWarehouseMaster` (فيها اليوم `btnSetDefault` ينادي `WarehouseService.SetDefaultAsync`) و`frmCRUDCashBoxMaster` — عرض «الافتراضي ✓» وتعيين الرقم.
4. **الشاشات التسع:** استدعاء الـHelper عند التحميل (اختيار تلقائي للافتراضي) + الحارس `EnsureWarehouseSelected` قبل فتح منتقي الأصناف (في شاشات الفواتير) — بلا لمس منطق الحفظ ولا العقود.
5. **`MockSettingsDesktopService`:** حفظ/قراءة المفتاحين في ذاكرة (لا `return Success` فارغ).
6. **استثناء صريح:** `frmInventoryFifo` وفلاتر التقارير — لا تُلمس.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- تعديل/إضافة ملفات القائمة المغلقة (§2) فقط.
- تقرير تسليم في `docs/reports/TASK-075-default-selection-delivery.md` + المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · نتيجة البناء · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`) + سطر: «لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)».
- EMP-008 يسجّل تقرير التسليم في `TASK-075` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` · أمر `dotnet ef` · أي `ALTER`/`CREATE`/`DROP` (`RULE-N216`) · أي تغيير هيكل (`RULE-N198`).
- `SalesSystem/SalesSystem.Models/**` · `SalesSystem/SalesSystem.DTO/**` · **`WarehouseDto.IsDefault`** · شاشة إعدادات جديدة.
- `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryFifo.cs` (+ `.Designer.cs`) — مستثنى (`TASK-074` §12).
- شاشات فلاتر التقارير (`Screens/Reports/**`) — مستثناة.
- `SalesSystem/SalesSystem.Desktop/Program.cs` · `SalesSystem.Tests/**` · أي اختبار آلي أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- ملفات مهام أخرى غير مرفوعة (`TASK-069`/`070`/`071`/`072`/`074` وما شابه) — لا تُخلط في الكومِت (`RULE-N233`/`RULE-N240`).
- `git add -A` و`--force` وخلط المهام في كومِت واحد.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [ ] **بناء 0 Errors** بالأمر: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`).
- [ ] العرض «الاسم (الرقم) — افتراضي» يظهر عند الاختيار التلقائي للمخزن/الصندوق.
- [ ] الاختيار التلقائي يعمل في الشاشات التسع المذكورة (§3 بند 4).
- [ ] عند غياب المخزن (كل المخازن معطّلة): إشعار «لم تقم بتحديد المخزن…» + التركيز يعود إلى `cmbWarehouse` + **لا يُفتح المنتقي** (`EnsureWarehouseSelected`).
- [ ] «الافتراضي ✓» يظهر في `frmCRUDWarehouseMaster`/`frmCRUDCashBoxMaster` وينتقل عند تغيير الافتراضي، والفتح التالي يختاره.
- [ ] `MockSettingsDesktopService` يحفظ/يقرأ `DefaultWarehouse` و`DefaultCashBox` في الذاكرة.
- [ ] لا نسخة ثانية من العرض/الرسالة/الحكم في أي شاشة (`RULE-N172` — `grep` = 0 للنسخ المحلية).
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بموافقة مالك مكتوبة — `RULE-N232`/`RULE-N244`).
- [ ] قائمة الاختبار اليدوي (§14) مسجَّلة في تقرير التسليم (`RULE-N119`).

> **ملاحظة (قرار المالك المعدّل — 2026-12-23):** بند «الافتراضي ✓» في `frmCRUDWarehouseMaster`/`frmCRUDCashBoxMaster` **أُلغي** — رُجِّعت الشاشتان كما كانتا — ويُستبدل عمله بسلوك «مربع افتراضي» في شاشات الإدخال التسع (§15).

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم عند الحاجة — مراجعة قراءة فقط للتغييرات عبر 11 شاشة |
| هل المهمة حساسة؟ | عادي — واجهة وإعدادات · **بلا تغيير هيكل وبلا Migration** (`RULE-N198`/`RULE-N216`) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار يدوي للقائمة (§14) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اختبار المالك + موافقته على الرفع |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه في بطاقته) — لا تشغيل تطبيق ولا اختبارات ولا `dotnet ef` |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة بعد البناء والاختبار (`RULE-N232`/`RULE-N244`) — كومِت واحد مستقل (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** —
> **نص قرار المالك (اقتباس حرفي):** — (لم يُسجَّل اقتباس حرفي في هذا التكليف؛ يُستكمل من EMP-001/المالك عند توفره)
> **نطاق القرار:** —
> **سجّله:** EMP-008

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-074` (`TASK-075` — لا مرجع له في المستودع) بالحالة المفتوحة (`in-progress`) بحسب التكليف — الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | `IN_PROGRESS` | `NEEDS_REVIEW` | EMP-008 | تسجيل التسليم (§11 · §15): التنفيذ مكتمل — بناء **0 Errors / 91 Warning(s)** · **لم يُنفَّذ commit/push** — بانتظار اختبار المالك اليدوي وموافقته على الرفع (`RULE-N232`/`RULE-N244`) |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
|  |  |  |  |  |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | 1. **`Helpers/DefaultSelectionHelper.cs` (جديد — بيت واحد):** `DefaultSelectionOptions` · `WarehouseOption`/`CashBoxOption` · `ApplyWarehouseDefaultAsync`/`ApplyCashBoxDefaultAsync` · `ReadDefaultWarehouseIdAsync`/`ReadDefaultCashBoxIdAsync` · `EnsureWarehouseSelected` · `BindWarehouseDefaultToggleAsync`/`BindCashBoxDefaultToggleAsync` · `ApplyToggleEnabled` · `ReapplyDefaultState`.<br>2. **`Services/Mock/MockSettingsDesktopService.cs`:** قاموس ذاكرة يحفظ `DefaultWarehouse`/`DefaultCashBox` (قيم مبدئية `"1"`).<br>3. **الإعدادات:** `Business/Services/StoreSettingsService.cs` تحقق `case "DefaultCashBox"` (رقم موجب) + `DataAccess/DbSeeder.cs` بذرة `DefaultCashBox = "1"` — **بلا هيكل ولا ترحيل** (`RULE-N216`).<br>4. **شاشات الإدخال (التسع — مربع «افتراضي» في المصمّم + ربط بالهيلبر + الحارس الثاني للمخزن):** `frmOpeningStock` · `frmImportOpeningStockExcel` · `frmAddUpdateInventoryAdjustment` · `frmAddUpdateSalesInvoice` (مخزن+صندوق، الحارس أول `OpenProductSelectionPopupAsync`) · `frmAddUpdatePurchaseInvoice` (مخزن+صندوق، الحارس أول `PickProductAsync`) · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmSupplierPaymentDialog` · `frmListCashBoxTransactions`.<br>5. **سلوك مربع «افتراضي» (قرار المالك 2026-12-23):** محدَّد = قائمة معطّلة على الافتراضي · إلغاؤه = تفعيل وتصفير · إعادته = قفل على الافتراضي أو تفريغ وتعطيل إن لا افتراضي.<br>6. **قرار المالك المعدّل (2026-12-23):** شاشتا الماستر (`frmCRUDWarehouseMaster` · `frmCRUDCashBoxMaster`) **رُجِّعتا** كما كانتا بلا عمود «الافتراضي ✓» ولا زر تعيين جديد — الماستر للإضافة/العرض فقط، والافتراضي محلّه الكومبو بوكس في شاشات الإدخال.<br>7. **استثناءات مقصودة:** `frmInventoryFifo` (لا حارس ولا رسالة) · فلاتر التقارير. |
| الملفات المتغيرة | 1. `SalesSystem/SalesSystem.Desktop/Helpers/DefaultSelectionHelper.cs` (**جديد**)<br>2. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSettingsDesktopService.cs`<br>3. `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs`<br>4. `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs`<br>5. شاشات الإدخال التسع (`.cs` + `.Designer.cs` لكل منها): `frmOpeningStock` · `frmImportOpeningStockExcel` · `frmAddUpdateInventoryAdjustment` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmSupplierPaymentDialog` · `frmListCashBoxTransactions`<br>6. `docs/TASKS/TASK-075-default-selection-guard.md` · `docs/TASKS/INDEX.md` |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` من `SalesSystem` ⇒ **0 Error(s) · 91 Warning(s)** (آخر تشغيل بعد نهاية الموجتين أ وب) |
| ما لم يُتحقق منه | اختبار المالك اليدوي (§14) لم يُنفَّذ بعد · **لم يُنفَّذ commit/push بعد** (بانتظار المالك — `RULE-N232`/`RULE-N244`) · لا اختبارات آلية (`RULE-N115`/`RULE-N117`) · لا مراجعة QA (`EMP-006`) مسجَّلة في هذه البطاقة |
| المخاطر / العوائق المفتوحة | ملفا `DbSeeder.cs` و`StoreSettingsService.cs` يحملان تعديلات مهام أخرى غير مرفوعة ⇒ تُعزل مسارات الكومِت لهذه المهمة ولا تُخلط (`RULE-N233`/`RULE-N240`/`RULE-N252`) · `TASK-073` بلا صف في `INDEX.md` (فجوة قديمة مُبلَّغ عنها — خارج النطاق) |
| رابط/مرجع تقرير QA (إن وُجد) | — (لا مراجعة QA مسجَّلة بعد) |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-075-default-selection-delivery.md` (مُدرج في §2 — لم يُنشأ بعد) |

## 12. ملاحظات وروابط
- **مقيس قراءةً (2026-12-23):**
  - `Helpers/DefaultSelectionHelper.cs` **غير موجود** حالياً (هيلبر جديد).
  - `frmCRUDWarehouseMaster` يحمل `btnSetDefault` («⭐ تعيين كمخزن افتراضي») وينادي `WarehouseService.SetDefaultAsync(id)` — بينما `frmCRUDCashBoxMaster` بلا زر افتراضي.
  - `StoreSettingsService.cs` يحتوي أصلاً تحقق `DefaultWarehouse` و`DefaultCashBox` (رقم موجب ≥ 1)، و`DbSeeder.cs` يزرع المفتاحين (`DefaultWarehouse`/`DefaultCashBox` بقيمة `"1"`).
  - `MockSettingsDesktopService` لا يعرف المفتاحين (يعيد `Success` فارغاً في `UpdateSystemSettingsAsync`) .
- **تعارض/تداخل ملفات:** `DbSeeder.cs` و`StoreSettingsService.cs` يحملان تعديلات مهام أخرى غير مرفوعة — تُعزل مسارات الكومِت لهذه المهمة ولا تُخلط (`RULE-N233`/`RULE-N240`/`RULE-N252`).
- **`TASK-073`** (ملف على القرص `docs/TASKS/TASK-073-review-window-layout-delta.md`) **بلا صف في `INDEX.md`** — فجوة فهرس قديمة، أُبلِّغ عنها EMP-001 ولم تُعالج في هذه البطاقة (خارج النطاق).
- **بطاقات ذات صلة:** `TASK-071` (استيراد الأرصدة الافتتاحية — `frmImportOpeningStockExcel`) · `TASK-074` (FEFO/FIFO — `frmInventoryFifo` مستثنى) · `TASK-072` (§2.49 إطار النافذة).
- **قرار المالك المعدّل (2026-12-23):** شاشتا الماستر **رُجِّعتا** كما كانتا (بلا عمود «الافتراضي ✓» ولا زر تعيين جديد)، والافتراضي يُدار من «مربع افتراضي» في شاشات الإدخال التسع.
- **حالة الرفع:** **لم يُنفَّذ commit/push بعد** — بانتظار اختبار المالك اليدوي وموافقته (`RULE-N232`/`RULE-N244`).

## 13. قيد INDEX
- صف `TASK-075` يُدرج في جدول المهام الرئيسي دون المساس بأي صف قائم — ونقطة الإدراج بعد صف `TASK-074`.

## 14. قائمة الاختبار اليدوي (للمالك — `RULE-N116`/`RULE-N119`)
| # | الشاشة | الخطوة | النتيجة المتوقعة |
|---|---|---|---|
| 1 | `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` | فتح فاتورة جديدة | المخزن والصندوق مختاران تلقائياً وبعرض «الاسم (الرقم) — افتراضي» |
| 2 | شاشات الإدخال التسع | مربع «افتراضي» | محدَّد ⇒ قائمة معطّلة على الافتراضي · إلغاؤه ⇒ تفعيل وتصفير · إعادته ⇒ قفل على الافتراضي أو تفريغ وتعطيل إن لا افتراضي |
| 3 | `frmAddUpdateSalesInvoice` | تعطيل كل المخازن ثم `F4`/اختيار صنف | إشعار «لم تقم بتحديد المخزن…» والتركيز يعود إلى `cmbWarehouse` ولا يُفتح المنتقي |
| 4 | `frmOpeningStock` · `frmImportOpeningStockExcel` | فتح الشاشة | يبدآن بالمخزن الافتراضي لا بالعنصر النائب |
| 5 | `frmInventoryFifo` | فتح الشاشة | تعمل بلا رسالة مخزن (مستثناة) |
| 6 | `frmCRUDWarehouseMaster` · `frmCRUDCashBoxMaster` | فتح الشاشة | بلا عمود «الافتراضي ✓» ولا زر تعيين جديد (رُجِّعت كما كانت — قرار المالك المعدّل 2026-12-23) |

## 15. سجل الجولات
| الجولة | التاريخ | الملخص | البناء | commit/push |
|---|---|---|---|---|
| 1 (أ + ب) | 2026-12-23 | تنفيذ البيت الواحد + الإعدادات/البذرة + شاشات الإدخال التسع + رجوع شاشتي الماستر بقرار المالك المعدّل | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` من `SalesSystem` ⇒ **0 Error(s) · 91 Warning(s)** (آخر تشغيل بعد نهاية الموجتين أ وب) | **لم يُنفَّذ** — بانتظار اختبار المالك اليدوي وموافقته على الرفع (`RULE-N232`/`RULE-N244`) |
| 2 — إصلاحات المراجعة | 2026-12-23 | مراجعة `code-reviewer`: **0 Blocker · 4 Major · 12 Minor** (حكم أولي «مرفوض») ⇒ أُصلحت الأربعة الكبرى + صغرى لصيقة (9 إصلاحات — التفصيل أدناه) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` من `SalesSystem` ⇒ **0 Error(s) · 91 Warning(s)** (بعد الإصلاحات) | **لم يُنفَّذ** — بانتظار اختبار المالك وموافقته (`RULE-N232`/`RULE-N244`) |

### تفصيل جولة 2 (2026-12-23)
- **المراجعة:** `code-reviewer` ⇒ **0 Blocker · 4 Major · 12 Minor** — حكم أولي «مرفوض»، ثم أُصلحت الأربعة الكبرى + صغرى لصيقة.
- **الإصلاحات المنفَّذة (9):**
  1. `DefaultSelectionHelper.OnToggleChanged`: عند غياب افتراضي نشط (`DefaultActiveIndex < 0`) لا تُقبل حالة «مربع محدد + قائمة معطّلة وفارغة» — يُعاد المربع غير محدد وتبقى القائمة مفعّلة فارغة (يمنع تجاوز `RequiredFieldHelper` وتُبقي الحارس قادراً على التركيز).
  2. `EnsureWarehouseSelected`: حارس null + تحويل دفاعي لا يرمي (بدل `Convert.ToInt32`).
  3. `BindAndApplySelection` عند `applySelection == false`: لا اختيار سابق/null/DBNull ⇒ `SelectedIndex = -1`.
  4. `WarehouseMessageHelper`: تحديث التعليق ليعكس دور الحارس الثاني (النص لم يتغير).
  5. `MockSettingsDesktopService.UpdateSystemSettingsAsync`: تكافؤ رفض `DefaultWarehouse`/`DefaultCashBox` (رقم موجب، بنصّي الخدمة).
  6. `frmAddUpdateInventoryAdjustment`: `btnNew_Click` يستخدم `ReapplyDefaultState(chkDefaultWarehouse)` · `_LoadWarehousesAsync` بـ`isNewDocument: _adjustmentId is null`.
  7. `frmSupplierPaymentDialog`: لفّ `cmbCashBox` + `chkDefaultCashBox` في `Panel pnlCashBoxDefault` داخل خلية `tlpInfo(1,5)` (إزالة التراكب) · `_LoadCashBoxesAsync` بـ`isNewDocument: !_documentStarted` · `_RefreshAsync` يستدعي `_ApplyStartedState()`.
  8. `frmAddUpdatePurchaseInvoice._RefreshAsync`: حفظ قفل «افتراضي» في المستند الجديد واستعادة الاختيار اليدوي إن لم يكن مقفولاً.
  9. `frmAddUpdateSalesInvoice`: `BindInvoice` تُصفّر قائمة الصندوق عند فاتورة بلا `CashBoxId` · `btnRefreshCatalog_Click` تحفظ حالة القفل/الاختيار اليدوي في فاتورة جديدة.
- **ملاحظات Minor مؤجلة (غير مانعة):** قراءة مزدوجة للإعدادات · تكرار الرسالة في `frmImportOpeningStockExcel` · سلوك `frmListCashBoxTransactions` عند التحديث (يُلغى القفل مع احترام الاختيار) · دقة وصف بعض بنود البطاقة/`INDEX` (نقل `WarehouseMessageHelper` إلى القائمة المغلقة).
- **commit/push:** لم يُنفَّذ بعد (بانتظار اختبار المالك وموافقته — `RULE-N232`/`RULE-N244`).
