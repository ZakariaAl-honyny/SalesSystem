# حزمة `deferred-v2-2026-12-18` — تأجيل الجرد الفعلي والتحويل المخزني وشاشة المخزون (Mock فقط) إلى V2

- **التاريخ:** 2026-12-18
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق (Archive & Documentation Officer).
- **المرجع:** قرار المالك 2026-12-18 — **MVP أدنى**: تأجيل ميزة **محاضر الجرد الفعلي (Stocktaking)** و**سندات التحويل المخزني (Warehouse Transfer)** — ومعها شاشة نظرة عامة المخزون **`frmInventory`** — إلى إصدار لاحق (**V2**) وإخراجها من V1.
- **الحالة:** نسخ أرشيفية كاملة المحتوى — **لم يُحذف أي ملف**؛ إزالة الأصل من المجلد النشط يقوم بها **المالك وحده** بعد هذه النسخ (الحذف ممنوع على EMP-007).

## 1. السبب

- الميزة في V1 هي **Mock فقط**: لا توجد لها خدمات BLL ولا جداول/خدمات قاعدة بيانات في V1 — تنفيذها الوحيد هو `MockStocktakingDesktopService` و`MockWarehouseTransferDesktopService`، وشاشة `frmInventory` (نظرة عامة المخزون) تعمل في وضع التجربة فقط حتى اعتماد الباك-إند.
- بقرار المالك (2026-12-18) — **MVP أدنى** — تُؤجَّل هذه الميزة (الشاشات + عقدا `I*DesktopService` + تنفيذا `Mock*DesktopService`) إلى **V2** وتُخرَج من V1.
- الأرشفة تسبق أي إزالة: تُحفظ نسخة كاملة المحتوى لكل ملف حتى يمكن تتبّع القرار واستعادة الميزة في V2 دون فقد شيء.

## 2. ما تمّ تأجيله (7 شاشات + عقدان + تنفيذان وهميان = 25 ملفاً)

| # | المنطقة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/deferred-v2-2026-12-18/`) |
|---|---|---|---|---|
| 1 | `Screens/Inventory/Forms/` | `frmInventory.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.cs` |
| 2 | `Screens/Inventory/Forms/` | `frmInventory.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.Designer.cs` |
| 3 | `Screens/Inventory/Forms/` | `frmInventory.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.resx` |
| 4 | `Screens/Inventory/Forms/` | `frmStocktakingNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.cs` |
| 5 | `Screens/Inventory/Forms/` | `frmStocktakingNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.Designer.cs` |
| 6 | `Screens/Inventory/Forms/` | `frmStocktakingNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.resx` |
| 7 | `Screens/Inventory/Forms/` | `frmWarehouseTransferNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.cs` |
| 8 | `Screens/Inventory/Forms/` | `frmWarehouseTransferNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.Designer.cs` |
| 9 | `Screens/Inventory/Forms/` | `frmWarehouseTransferNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.resx` |
| 10 | `Screens/Inventory/Forms/` | `frmStocktakingPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.cs` |
| 11 | `Screens/Inventory/Forms/` | `frmStocktakingPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.Designer.cs` |
| 12 | `Screens/Inventory/Forms/` | `frmStocktakingPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.resx` |
| 13 | `Screens/Inventory/Forms/` | `frmStocktakingPrintAdjustment.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.cs` |
| 14 | `Screens/Inventory/Forms/` | `frmStocktakingPrintAdjustment.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.Designer.cs` |
| 15 | `Screens/Inventory/Forms/` | `frmStocktakingPrintAdjustment.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.resx` |
| 16 | `Screens/Inventory/Forms/` | `frmStocktakingPrintCard.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.cs` |
| 17 | `Screens/Inventory/Forms/` | `frmStocktakingPrintCard.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.Designer.cs` |
| 18 | `Screens/Inventory/Forms/` | `frmStocktakingPrintCard.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.resx` |
| 19 | `Screens/Inventory/Forms/` | `frmWarehouseTransferPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.cs` |
| 20 | `Screens/Inventory/Forms/` | `frmWarehouseTransferPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.Designer.cs` |
| 21 | `Screens/Inventory/Forms/` | `frmWarehouseTransferPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.resx` |
| 22 | `Services/Interfaces/` | `IStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IStocktakingDesktopService.cs` |
| 23 | `Services/Interfaces/` | `IWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IWarehouseTransferDesktopService.cs` |
| 24 | `Services/Mock/` | `MockStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockStocktakingDesktopService.cs` |
| 25 | `Services/Mock/` | `MockWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockWarehouseTransferDesktopService.cs` |

**الإجمالي:** **25 ملفاً** = 7 شاشات × (`.cs` + `.Designer.cs` + `.resx`) = 21 · عقدا `I*DesktopService` = 2 · تنفيذا `Mock*DesktopService` = 2.

## 3. قاعدة النسخ والأصل

- كل نسخة أرشيفية أعلاه **كاملة المحتوى** ومطابقة للأصل الذي قُرئ منه وقت الأرشفة (2026-12-18) — لا اختصار ولا إعادة صياغة ولا تعديل للمحتوى.
- **الأصل باقٍ في مكانه ولم يُحذف أي ملف** من `SalesSystem/**` في هذه المرحلة.
- **إزالة الأصل من المجلد النشط يقوم بها المالك وحده** (أمر المالك 2026-12-18: «You cannot delete source files — the owner deletes them after archiving»).
- لا تُعدَّل هذه النسخ لاحقاً؛ أي تحديث يتم بنسخة جديدة بتاريخ جديد وسبب جديد ويُشار إلى السابقة.

## 4. الفهرس والقيد

- **فهرس الأرشيف:** `docs/archive/ARCHIVE-INDEX.md` — قسم 2026-12-18 بحزمة `deferred-v2-2026-12-18` (25 صفاً).
- **دليل حزم الأرشيف:** `docs/archive/README.md` §8.
- **قيد التغيير:** `docs/CHANGELOG.md` — مدخل 2026-12-18 (أعلى الملف) — أرشفة 25 ملفاً قبل الإزالة بقرار المالك (MVP أدنى — تأجيل إلى V2).

## 5. إضافة 2026-12-18 — أرشفة شاشتي `frmListPayments` و`frmInventoryList` (تنظيف قائمة `frmMain` — D1/D2، أمر المالك)

- **التاريخ:** 2026-12-18
- **السبب:** موافقة المالك 2026-12-18 («نفذ الان») على خطة تنظيف قائمة `frmMain` — **D1**: إزالة شاشة المدفوعات المكررة `frmListPayments` («إدارة المقبوضات والمدفوعات» بتبويبَي مقبوضات العملاء ومدفوعات الموردين — مكررة مع `frmCRUDCustomerReceiptsMaster` + `frmListSupplierPayments`) · **D2**: إزالة شاشة حركة المخزون المتداخلة `frmInventoryList` (متداخلة مع `frmListInventoryTransactions` المحتفَظ بها) — الأرشفة المسبقة قبل إزالة المراجع من القائمة وDI.
- **العدد:** **6 ملفات** (شاشتان × `.cs` + `.Designer.cs` + `.resx`) — نسخ كاملة المحتوى مطابقة للأصل وقت الأرشفة.
- **إجمالي الحزمة:** 25 → **31 ملفاً** (الإضافة لا تستبدل شيئاً من الـ25 القائمة).
- **المسار:** `docs/archive/deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Payments/Forms/` و`.../SalesSystem.Desktop/Screens/Inventory/Forms/` — الأصل باقٍ في مكانه ولم يُحذف أي ملف؛ إزالة الأصل من المجلد النشط يقوم بها المالك وحده بعد الأرشفة.

| # | المنطقة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/deferred-v2-2026-12-18/`) |
|---|---|---|---|---|
| 26 | `Screens/Payments/Forms/` | `frmListPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.cs` |
| 27 | `Screens/Payments/Forms/` | `frmListPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.Designer.cs` |
| 28 | `Screens/Payments/Forms/` | `frmListPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.resx` |
| 29 | `Screens/Inventory/Forms/` | `frmInventoryList.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.cs` |
| 30 | `Screens/Inventory/Forms/` | `frmInventoryList.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.Designer.cs` |
| 31 | `Screens/Inventory/Forms/` | `frmInventoryList.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.resx` |

- **الإشارات إلى القائمة/DI:** إزالة مراجع `frmListPayments` و`frmInventoryList` من قائمة `frmMain` و`Program.cs` مسؤولية `ui-agent` ولا تُنفَّذ من `EMP-007`.
- **الفهرس:** `docs/archive/ARCHIVE-INDEX.md` (قسم 2026-12-18 — إضافة إلى حزمة `deferred-v2-2026-12-18` · 6 صفوف) · **القيد:** `docs/CHANGELOG.md` (2026-12-18).
- **تحديث 2026-12-18:** أُزيلت الأصول الستة من `SalesSystem/**` بأمر المالك («نفّذ الحذف») عبر `implement-agent` — الأرشيف هو النسخة المرجعية الوحيدة.
