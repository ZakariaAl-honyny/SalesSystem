# فهرس الأرشيف (ARCHIVE-INDEX)

> يملكه `EMP-007` — أمين الأرشيف والتوثيق. كل صف = نسخة أرشيفية بتاريخ وسبب ومسار أصل ومسار نسخة ومرجع.

## 2026-12-28 — حزمة `dead-code-2026-12-28` (أرشفة الشاشات القديمة الثلاث بـ`git mv` واستبدالها بالشاشة العامة الموحّدة `frmCashDocumentsMaster` — قرار المالك · `TASK-084` Stage B)

- **التاريخ:** 2026-12-28
- **السبب:** قرار المالك 2026-12-28 — استُبدلت الشاشات القديمة الثلاث `frmCRUDCustomerReceiptsMaster` (سندات القبض) · `frmCRUDSupplierPaymentsMaster` (سندات صرف الموردين) · `frmCRUDCExpensesMaster` (المصروفات) بالشاشة العامة الموحّدة `frmCashDocumentsMaster` في `SalesSystem.Desktop/Screens/CashDocuments/Forms/` (`TASK-084` Stage B) — نصّ المالك: «أرشف الشاشات القديمة واحذف ملفاتها من المشروع وأرشفها».
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 9 ملفات (3 شاشات × `.cs` + `.Designer.cs` + `.resx`).
- **الطريقة:** **`git mv`** من `SalesSystem/SalesSystem.Desktop/Screens/<Module>/Forms/` إلى `docs/archive/dead-code-2026-12-28/<Module>/Forms/` — نقل يحفظ تاريخ Git بلا حذف نهائي للسجل (`RULE-N202`/`RULE-N004`).
- **البديل المعتمد:** `frmCashDocumentsMaster` (`SalesSystem.Desktop/Screens/CashDocuments/Forms/`) — تركيبات: «عميل + قبض» · «مورد + صرف» · «صندوق + صرف» (كان يُسمّى «مصروف»).
- **حالة المراجع:** أُزيلت كل المراجع البرمجية للشاشات الثلاث قبل النقل (`Program.cs` DI · `frmMain.cs` · `frmListCashBoxTransactions.cs`) — لا مراجع متبقية في `SalesSystem/**` (تحقّق EMP-007 بالقراءة فقط: 0 نتيجة للشاشات الثلاث · 23 نتيجة لـ`frmCashDocumentsMaster`).
- **ملاحظتان:** (1) `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` يحمل تعديلاً سابقاً غير مودَع (إصلاح احتساب المتاح — `TASK-086` §16) نُقل سليماً كما هو. (2) مسار النسخة هنا `<Module>/Forms/` ولا يحاكي `SalesSystem.Desktop/...` (نقل مباشر بـ`git mv` — خلافاً للحزم السابقة).

| # | الشاشة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-28/`) |
|---|---|---|---|---|
| 1 | `frmCRUDCustomerReceiptsMaster` | `.cs` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` |
| 2 | `frmCRUDCustomerReceiptsMaster` | `.Designer.cs` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.Designer.cs` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.Designer.cs` |
| 3 | `frmCRUDCustomerReceiptsMaster` | `.resx` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.resx` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.resx` |
| 4 | `frmCRUDSupplierPaymentsMaster` | `.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` |
| 5 | `frmCRUDSupplierPaymentsMaster` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` |
| 6 | `frmCRUDSupplierPaymentsMaster` | `.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.resx` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.resx` |
| 7 | `frmCRUDCExpensesMaster` | `.cs` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.cs` | `Expenses/Forms/frmCRUDCExpensesMaster.cs` |
| 8 | `frmCRUDCExpensesMaster` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.Designer.cs` | `Expenses/Forms/frmCRUDCExpensesMaster.Designer.cs` |
| 9 | `frmCRUDCExpensesMaster` | `.resx` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.resx` | `Expenses/Forms/frmCRUDCExpensesMaster.resx` |

- **دليل الحزمة:** `docs/archive/dead-code-2026-12-28/README.md` (وفيه طريقة الرجوع `git mv` عكسي + إعادة تسجيل DI/القائمة — بلا `reset`/`--force`).
- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-28 — «أرشفة الشاشات القديمة الثلاث (9 ملفات — `git mv`) واستبدالها بالشاشة العامة الموحّدة `frmCashDocumentsMaster` — `TASK-084` Stage B — قرار المالك».

## 2026-12-24 — حزمة `dead-code-2026-12-24` (أرشفة شاشتَي مدفوعات الموردين القديمتين قبل إزالتهما — قرار المالك)

- **التاريخ:** 2026-12-24
- **السبب:** قرار المالك 2026-12-24 — اعتماد الشاشة المدمجة الجديدة `frmCRUDSupplierPaymentsMaster` واستبدال القديمتين بها: شاشة القائمة `frmListSupplierPayments` وحوار سند الصرف `frmSupplierPaymentDialog`؛ فتُؤرشف الشاشتان بملفاتهما الستة **قبل** إزالتهما من المشروع.
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 6 ملفات (شاشتان × `.cs` + `.Designer.cs` + `.resx`).
- **ملاحظة:** نسخ كاملة المحتوى تحت `docs/archive/dead-code-2026-12-24/` بمسار يحاكي الأصل تحت `SalesSystem.Desktop/`؛ الأرشفة سبقت الإزالة (EMP-007 لا يحذف ولا يعدّل الأصل) — إزالة المصدر من `SalesSystem/**` يقوم بها المتخصص المنفّذ بعد الأرشفة.
- **الحالة وقت القيد (2026-12-24):** أرشفة مسبقة — الأصول الستة لا تزال في `SalesSystem.Desktop/Screens/Payments/Forms/` وقت إنشاء الحزمة.

| # | الشاشة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-24/`) |
|---|---|---|---|---|
| 1 | `frmListSupplierPayments` | `.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.cs` |
| 2 | `frmListSupplierPayments` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.Designer.cs` |
| 3 | `frmListSupplierPayments` | `.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.resx` |
| 4 | `frmSupplierPaymentDialog` | `.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.cs` |
| 5 | `frmSupplierPaymentDialog` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.Designer.cs` |
| 6 | `frmSupplierPaymentDialog` | `.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.resx` |

- **دليل الحزمة:** `docs/archive/dead-code-2026-12-24/README.md`.
- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-24 — «أرشفة شاشتَي مدفوعات الموردين القديمتين `frmListSupplierPayments` و`frmSupplierPaymentDialog` (6 ملفات) قبل إزالتهما من المشروع — قرار المالك: استبدالهما بالشاشة المدمجة `frmCRUDSupplierPaymentsMaster`».

## 2026-12-23 — حزمة `dead-code-2026-12-23` (أرشفة شاشة frmCalculator قبل إزالتها — قرار المالك)

- **التاريخ:** 2026-12-23
- **السبب:** استبدال شاشة الآلة الحاسبة الداخلية `frmCalculator` بأداة **آلة حاسبة ويندوز** تُفتح من «الأدوات ← الآلة الحاسبة» في `frmMain` عبر `calc.exe` — قرار المالك 2026-12-23؛ فتُؤرشف الشاشة بملفاتها الثلاثة قبل إزالتها من المشروع.
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 3 ملفات (`frmCalculator` × `.cs` + `.Designer.cs` + `.resx`).
- **ملاحظة:** نسخ كاملة المحتوى تحت `docs/archive/dead-code-2026-12-23/` بمسار يحاكي الأصل تحت `SalesSystem.Desktop/`؛ الأرشفة سبقت الإزالة (EMP-007 لا يحذف).
- **الحالة وقت القيد (2026-12-23):** أرشفة مسبقة — الأصول الثلاثة كانت لا تزال في `SalesSystem.Desktop/Screens/Tools/Forms/` · `Program.cs:354` كان يسجّل `frmCalculator` في DI · `frmMain.cs:423` كان يفتح `frmCalculator` · لا ذكر لـ`calc.exe` في الكود آنذاك. **[مُتجاوَز بالتحديث أدناه]**
- **تحديث 2026-12-23 — الأصل أُزيل من `SalesSystem/**` بعد الأرشفة:** نُقلت الملفات الثلاثة فعلياً إلى `docs/archive/dead-code-2026-12-23/SalesSystem.Desktop/Screens/Tools/Forms/` وحُذف المصدر من `SalesSystem.Desktop/Screens/Tools/Forms/` (المجلد خالٍ منها) — **النسخة الأرشيفية هي المرجع الوحيد**. `Program.cs` لم يعد يسجّل `frmCalculator` ولا يستورد `Screens.Tools.Forms` · `frmMain.msbtnCalculator_Click` يفتح `calc.exe` عبر `Process.Start(new ProcessStartInfo("calc.exe") { UseShellExecute = true })` مع `try/catch` و`Log.Error` و`clsDialogs.Error` برسالة عربية.
- **البناء بعد الإزالة (2026-12-23):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) · 91 Warning(s)** (مخرَج البناء من تقرير التنفيذ؛ تحقّق EMP-007 بالقراءة فقط — لم أُعِد البناء بنفسي).

| # | الشاشة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-23/`) |
|---|---|---|---|---|
| 1 | `frmCalculator` | `.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.cs` |
| 2 | `frmCalculator` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.Designer.cs` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.Designer.cs` |
| 3 | `frmCalculator` | `.resx` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.resx` | `SalesSystem.Desktop/Screens/Tools/Forms/frmCalculator.resx` |

- **دليل الحزمة:** `docs/archive/dead-code-2026-12-23/README.md`.
- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-23 — «أرشفة شاشة `frmCalculator` وإزالتها من المشروع واستبدالها بآلة حاسبة ويندوز (قرار المالك)».

## 2026-12-18 — حزمة `dead-code-2026-12-18` (TASK-057 · المرحلة أ: الأرشفة المسبقة)

- **التاريخ:** 2026-12-18
- **السبب:** إزالة الكود الميت من الواجهة — 6 شاشات ميتة بملفاتها — بأمر المالك 2026-12-18 (بطاقة `TASK-057`).
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 18 ملفاً (6 شاشات × `.cs` + `.Designer.cs` + `.resx`).
- **ملاحظة:** نسخ كاملة المحتوى؛ الأصل باقٍ في مكانه ولم يُحذف شيء في هذه المرحلة (`EMP-004` مسؤول عن الإزالة بعد تأكيد انتهاء الأرشفة).

| # | الشاشة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-18/`) |
|---|---|---|---|---|
| 1 | `frmSupplierStatement` | `.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.cs` |
| 2 | `frmSupplierStatement` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.Designer.cs` |
| 3 | `frmSupplierStatement` | `.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmSupplierStatement.resx` |
| 4 | `frmPurchaseItem` | `.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.cs` |
| 5 | `frmPurchaseItem` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.Designer.cs` |
| 6 | `frmPurchaseItem` | `.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItem.resx` |
| 7 | `frmPurchaseItemInfo` | `.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.cs` |
| 8 | `frmPurchaseItemInfo` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.Designer.cs` |
| 9 | `frmPurchaseItemInfo` | `.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseItemInfo.resx` |
| 10 | `frmPurchaseDiscount` | `.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.cs` |
| 11 | `frmPurchaseDiscount` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.Designer.cs` |
| 12 | `frmPurchaseDiscount` | `.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseDiscount.resx` |
| 13 | `frmPurchaseOtherDetails` | `.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.cs` |
| 14 | `frmPurchaseOtherDetails` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.Designer.cs` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.Designer.cs` |
| 15 | `frmPurchaseOtherDetails` | `.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.resx` | `SalesSystem.Desktop/Screens/Purchases/Forms/frmPurchaseOtherDetails.resx` |
| 16 | `frmPurchaseInvoicePrint` | `.cs` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.cs` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.cs` |
| 17 | `frmPurchaseInvoicePrint` | `.Designer.cs` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.Designer.cs` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.Designer.cs` |
| 18 | `frmPurchaseInvoicePrint` | `.resx` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.resx` | `SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmPurchaseInvoicePrint.resx` |

- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-18 — «أرشفة 6 شاشات ميتة بملفاتها (18 ملفاً) قبل إزالتها من المشروع — TASK-057 — أمر المالك 2026-12-18».

## 2026-12-18 — حزمة `deferred-v2-2026-12-18` (تأجيل الجرد الفعلي والتحويل المخزني وشاشة المخزون إلى V2 — قرار المالك)

- **التاريخ:** 2026-12-18
- **السبب:** قرار المالك 2026-12-18 — **MVP أدنى**: تأجيل ميزة محاضر الجرد الفعلي وسندات التحويل المخزني (تنفيذ Mock فقط — لا خدمات BLL/DB في V1) مع شاشة نظرة عامة المخزون `frmInventory` (Mock فقط) إلى V2 وإخراجها من V1 — أرشفة قبل الإزالة.
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 25 ملفاً (7 شاشات × `.cs` + `.Designer.cs` + `.resx` = 21 · عقدا Desktop = 2 · تنفيذا Mock = 2).
- **ملاحظة:** نسخ كاملة المحتوى تحت `docs/archive/deferred-v2-2026-12-18/` بمسار يحاكي الأصل تحت `SalesSystem.Desktop/`؛ لم يُحذف أي ملف — إزالة الأصل من المجلد النشط يقوم بها المالك وحده.

| # | العنصر | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/deferred-v2-2026-12-18/`) |
|---|---|---|---|---|
| 1 | `frmInventory` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.cs` |
| 2 | `frmInventory` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.Designer.cs` |
| 3 | `frmInventory` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventory.resx` |
| 4 | `frmStocktakingNew` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.cs` |
| 5 | `frmStocktakingNew` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.Designer.cs` |
| 6 | `frmStocktakingNew` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingNew.resx` |
| 7 | `frmWarehouseTransferNew` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.cs` |
| 8 | `frmWarehouseTransferNew` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.Designer.cs` |
| 9 | `frmWarehouseTransferNew` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferNew.resx` |
| 10 | `frmStocktakingPrint` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.cs` |
| 11 | `frmStocktakingPrint` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.Designer.cs` |
| 12 | `frmStocktakingPrint` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrint.resx` |
| 13 | `frmStocktakingPrintAdjustment` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.cs` |
| 14 | `frmStocktakingPrintAdjustment` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.Designer.cs` |
| 15 | `frmStocktakingPrintAdjustment` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintAdjustment.resx` |
| 16 | `frmStocktakingPrintCard` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.cs` |
| 17 | `frmStocktakingPrintCard` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.Designer.cs` |
| 18 | `frmStocktakingPrintCard` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmStocktakingPrintCard.resx` |
| 19 | `frmWarehouseTransferPrint` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.cs` |
| 20 | `frmWarehouseTransferPrint` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.Designer.cs` |
| 21 | `frmWarehouseTransferPrint` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmWarehouseTransferPrint.resx` |
| 22 | `IStocktakingDesktopService` | `.cs` | `SalesSystem.Desktop/Services/Interfaces/IStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IStocktakingDesktopService.cs` |
| 23 | `IWarehouseTransferDesktopService` | `.cs` | `SalesSystem.Desktop/Services/Interfaces/IWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Interfaces/IWarehouseTransferDesktopService.cs` |
| 24 | `MockStocktakingDesktopService` | `.cs` | `SalesSystem.Desktop/Services/Mock/MockStocktakingDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockStocktakingDesktopService.cs` |
| 25 | `MockWarehouseTransferDesktopService` | `.cs` | `SalesSystem.Desktop/Services/Mock/MockWarehouseTransferDesktopService.cs` | `SalesSystem.Desktop/Services/Mock/MockWarehouseTransferDesktopService.cs` |

- **دليل الحزمة:** `docs/archive/deferred-v2-2026-12-18/README.md`.
- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-18 — «أرشفة 25 ملفاً (7 شاشات + عقدا Desktop + تنفيذا Mock) قبل إزالتها من المشروع — قرار المالك: MVP أدنى — تأجيل الجرد الفعلي والتحويل المخزني وشاشة المخزون إلى V2».

## 2026-12-18 — إضافة إلى حزمة `deferred-v2-2026-12-18` (تنظيف قائمة `frmMain` — D1/D2)

- **التاريخ:** 2026-12-18
- **السبب:** موافقة المالك 2026-12-18 («نفذ الان») على تنظيف قائمة `frmMain` — **D1**: إزالة شاشة المدفوعات المكررة `frmListPayments` («إدارة المقبوضات والمدفوعات» بتبويبَي مقبوضات العملاء ومدفوعات الموردين — مكررة مع `frmCRUDCustomerReceiptsMaster` + `frmListSupplierPayments`) · **D2**: إزالة شاشة حركة المخزون المتداخلة `frmInventoryList` (متداخلة مع `frmListInventoryTransactions` المحتفَظ بها) — الأرشفة المسبقة قبل إزالة مراجع القائمة وDI (ينفّذها `ui-agent`).
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق.
- **عدد الملفات:** 6 ملفات (شاشتان × `.cs` + `.Designer.cs` + `.resx`) — تُضاف إلى 25 ملفاً قائماً في الحزمة (الإجمالي 25 → 31).
- **ملاحظة:** نسخ كاملة المحتوى تحت `docs/archive/deferred-v2-2026-12-18/` بمسار يحاكي الأصل تحت `SalesSystem.Desktop/`؛ الأصل باقٍ في مكانه ولم يُحذف أي ملف — إزالة الأصل من المجلد النشط يقوم بها المالك وحده.

| # | العنصر | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/deferred-v2-2026-12-18/`) |
|---|---|---|---|---|
| 1 | `frmListPayments` | `.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.cs` |
| 2 | `frmListPayments` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.Designer.cs` |
| 3 | `frmListPayments` | `.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListPayments.resx` |
| 4 | `frmInventoryList` | `.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.cs` |
| 5 | `frmInventoryList` | `.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.Designer.cs` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.Designer.cs` |
| 6 | `frmInventoryList` | `.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.resx` | `SalesSystem.Desktop/Screens/Inventory/Forms/frmInventoryList.resx` |

- **دليل الحزمة:** `docs/archive/deferred-v2-2026-12-18/README.md` (§5 — الإضافة).
- **القيد في `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-18 — «أرشفة 6 ملفات (شاشتا `frmListPayments` و`frmInventoryList` بملفاتهما) قبل إزالتهما من قائمة `frmMain` — تنظيف القائمة D1/D2 — أمر المالك».
- **تحديث 2026-12-18:** أُزيلت الأصول الستة من `SalesSystem/**` بأمر المالك («نفّذ الحذف») عبر `implement-agent` — الأرشيف هو النسخة المرجعية الوحيدة؛ البناء بعد الحذف **0 Error(s) · 73 Warning(s)** (incremental).

---

## الفهرس العكسي — الملف/الشاشة ← الحزمة

> ابحث هنا **باسم الملف/الشاشة** أولاً للعثور على حزمته ونسخته الأرشيفية مباشرة (`RULE-N202` — الفهرس قبل مسح الكود).
> كل شاشة = 3 ملفات (`.cs` · `.Designer.cs` · `.resx`) في المجلد المذكور ما لم يُذكر غير ذلك.

| الملف / الشاشة | الحزمة (القسم أعلاه) | مسار النسخة (تحت `docs/archive/`) |
|---|---|---|
| `frmCRUDCustomerReceiptsMaster.*` | `dead-code-2026-12-28` | `dead-code-2026-12-28/CustomerReceipts/Forms/` |
| `frmCRUDSupplierPaymentsMaster.*` | `dead-code-2026-12-28` | `dead-code-2026-12-28/Payments/Forms/` |
| `frmCRUDCExpensesMaster.*` | `dead-code-2026-12-28` | `dead-code-2026-12-28/Expenses/Forms/` |
| `frmListSupplierPayments.*` | `dead-code-2026-12-24` | `dead-code-2026-12-24/SalesSystem.Desktop/Screens/Payments/Forms/` |
| `frmSupplierPaymentDialog.*` | `dead-code-2026-12-24` | `dead-code-2026-12-24/SalesSystem.Desktop/Screens/Payments/Forms/` |
| `frmCalculator.*` | `dead-code-2026-12-23` | `dead-code-2026-12-23/SalesSystem.Desktop/Screens/Tools/Forms/` |
| `frmSupplierStatement.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/Purchases/Forms/` |
| `frmPurchaseItem.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/Purchases/Forms/` |
| `frmPurchaseItemInfo.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/Purchases/Forms/` |
| `frmPurchaseDiscount.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/Purchases/Forms/` |
| `frmPurchaseOtherDetails.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/Purchases/Forms/` |
| `frmPurchaseInvoicePrint.*` | `dead-code-2026-12-18` | `dead-code-2026-12-18/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/` |
| `frmInventory.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmInventoryList.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmStocktakingNew.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmWarehouseTransferNew.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmStocktakingPrint.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmStocktakingPrintAdjustment.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmStocktakingPrintCard.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmWarehouseTransferPrint.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Inventory/Forms/` |
| `frmListPayments.*` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/Payments/Forms/` |
| `IStocktakingDesktopService.cs` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Services/Interfaces/` |
| `IWarehouseTransferDesktopService.cs` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Services/Interfaces/` |
| `MockStocktakingDesktopService.cs` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Services/Mock/` |
| `MockWarehouseTransferDesktopService.cs` | `deferred-v2-2026-12-18` | `deferred-v2-2026-12-18/SalesSystem.Desktop/Services/Mock/` |
