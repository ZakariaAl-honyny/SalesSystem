# TASK-083 — تعميم «عرض المحتوى يتبع عرض النموذج»: صيغة أعمدة `tlpRoot` الجديدة على 69 مصمّماً

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-083` |
| العنوان | تعميم صيغة أعمدة `tlpRoot` في `*.Designer.cs` (`Absolute 0` / `Percent 100` / `Absolute 0`) + `pnlContent.Location=(0,0)` و`pnlContent.Size = ClientSize` على 69 مصمّماً (بعد شهادة النموذج التجريبي `frmCRUDSupplierPaymentsMaster`) |
| الحالة الحالية | ✅ **مغلقة** — `DONE` (`closed`) · مؤرشفة: `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` (النقل `git mv` ينفّذه المالك) |
| الحالة القديمة المقابلة | `closed` (كانت `awaiting-owner` قبل الإغلاق) |
| الحالة السابقة | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) |
| الأولوية | عالية (تتبّع تعميم موجة جارية — `RULE-N202`) |
| الحساسية | عادي (ملفات مصمّمات تصميم فقط — بلا قاعدة بيانات ولا أمان ولا أسرار ولا كود منطق) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`): **وكيل واحد لكل دفعة ≤ 4 مصمّمات** (`RULE-N156`/`RULE-N157`/`RULE-N219`) — بتفويض من `EMP-001` |
| المراجع المستقل | `EMP-006` — عند الحاجة: فحص مطابقة الأعداد (صفر ملف `.cs`، عدد المصمّمات المعدَّلة = الجرد) / لا ينطبق للاختبار |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-24 |
| آخر تحديث | 2026-12-24 |
| مسار المخرج | `SalesSystem/SalesSystem.Desktop/Screens/**/*.Designer.cs` (قائمة مغلقة — 69 ملفاً) · هذا السجل `docs/TASKS/TASK-083-content-width-follows-form.md` |

> **ملخص النتيجة (2026-12-24 — جولة اكتمال التنفيذ):** كل الدفعات **18/18** نُفِّذت محلياً على **69 مصمّماً** (`*.Designer.cs`) — صيغة الأعمدة الجديدة `Absolute 0F` / `Percent 100F` / `Absolute 0F` — **بقايا النمط القديم في أعمدة `tlpRoot` = 0** (`grep` على `Screens/**/*.Designer.cs`) · التحقق العددي (`git diff --numstat`): **69 ملفاً = 3+/3− لكل ملف** عدا خصوصية `All Invoices Screens/Sales/frmAddUpdateSalesInvoice.Designer.cs` = **5+/5−** (`pnlContent.Location (28,0)→(0,0)` و`Size (1845,889)→(1900,889)` + 3 أسطر الأعمدة) · **صفر ملف مصمّم خارج الـ69** · البناء النهائي `--no-incremental` ⇒ **0 Error(s) · 123 Warning(s)** (تحذيرات قائمة) · الوثائق المحدَّثة: `AGENTS.md` §2.49 · `docs/design/SCREEN-LAYOUT-LAW.md` (4 مواضع) · هذا السجل · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · **العمل غير مرفوع بعد** — ⏳ بانتظار اختبار المالك اليدوي (عيّنة) وموافقته على الرفع (`RULE-N232`/`RULE-N244`). الحالة: `AWAITING_OWNER_APPROVAL` / `awaiting-owner`.

> **جولة الإغلاق (2026-12-24 — `EMP-008`):** ✅ **مغلقة** (`DONE` · `closed`) — شهادة المالك الختامية: «مقبول — أغلق وأرشف وارفع البقية» (2026-12-24) · الكومِتات: التجربة `77d843a` + التعميم `d996609` (**مرفوعان إلى `origin/master`**) · البناء النهائي `--no-incremental`: **0 Error(s) · 123 Warning(s)** · الجرد: 69 مصمّماً 3+/3− (عدا `frmAddUpdateSalesInvoice.Designer.cs` 5+/5−) · صفر ملف خارج الـ69 · بقايا أعمدة `tlpRoot` القديمة = **0** · **المراجعة المستقلة التفاضلية (`code-reviewer`) على الكومِت `d996609`: PASS — 0 Blocker · 0 Major · 1 Minor** (الـMinor الحسابي صُحِّح في هذا السجل) · الأرشفة: `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` (`git mv` ينفّذه المالك — `RULE-N202`).

## 1. الهدف / المشكلة
سحبُ حافة النموذج في مصمّم Visual Studio لم يكن يوسّع المحتوى (`pnlContent`) لأن `tlpRoot` كان أوسطُ أعمدته `Absolute` = عرض النموذج الأصلي وأطرافه `Percent 50`، فيبقى المحتوى بحجمه الأصلي. قرّر المالك (2026-12-24 — `AGENTS.md` §2.49 `RULE-N248`) أن تكون **صيغة المصمّم** في كل `frm*` (عدا `frmMain` قشرة MDI):
`tlpRoot` = ثلاثة أعمدة **`Absolute 0` / `Percent 100` / `Absolute 0`** + `pnlContent.Location = (0,0)` و`pnlContent.Size = ClientSize` — فيتبع عرض المحتوى عرض النموذج في المصمّم بخطوة واحدة.
**وقت التشغيل لا تغيير في الكود:** `WindowLayoutHelper.Apply` يحوّل الأعمدة إلى `Percent 50` / `Absolute = form.ClientSize.Width` / `Percent 50` للتوسيط عند التكبير (`WindowLayoutHelper.ResolveContentWidth` يسقط إلى `ClientSize.Width` لأن الأوسط ليس `Absolute`) — فلا يُلمس `Helpers/**` ولا `*.cs`.

**النموذج التجريبي المشهود (خارج الجرد):** `frmCRUDSupplierPaymentsMaster` — الكومِت `77d843a` مرفوع على `origin/master` — البناء **0 Error(s)** — شهادة المالك 100% (2026-12-24) ثم أمر التعميم (§8). بعد الشهادة تُعمَّم الصيغة على **69 مصمّماً** متبقياً.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع: `AGENTS.md` §2.49 (`RULE-N247`…`RULE-N249` · صيغة المصمّم `RULE-N248`) · `AGENTS.md` §2.53 (`RULE-N256`…`RULE-N258`) · `SalesSystem.Desktop/Helpers/WindowLayoutHelper.cs` (قراءة فقط — لا يُعدَّل) · `Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` (النموذج المشهود) · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/TASK-CARD-TEMPLATE.md`.
- الملفات المسموح بتعديلها (قائمة مغلقة — كلها تحت `SalesSystem/SalesSystem.Desktop/Screens/` وبامتداد `.Designer.cs`؛ **لا `.cs` ولا `.resx`**):

| الدفعة | الموجة | المصمّمات (18 دفعة · 5 موجات — 69 ملفاً) |
|---|---|---|
| ب1 | 1 | `Warehouses/Forms/frmCRUDWarehouseMaster` · `Users/Forms/frmCRUDUserMaster` · `Customers/Forms/frmCRUDCustomerMaster` · `Suppliers/Forms/frmCRUDCSupplierMaster` |
| ب2 | 1 | `Units/Forms/frmCRUDUnitMaster` · `Categories/Forms/frmCRUDCategoryMaster` · `CashBoxes/Forms/frmCRUDCashBoxMaster` · `Expenses/Forms/frmCRUDCExpensesMaster` |
| ب3 | 1 | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster` · `Products/Forms/frmCRUDCProductMaster` · `Products/Forms/frmCRUDCProductUnitMaster` · `Products/Forms/frmProductSelection` |
| ب4 | 1 | `Customers/Forms/frmCustomerSelection` · `Suppliers/Forms/frmSupplierSelection` · `Customers/Forms/frmCustomerStatement` · `Customers/Forms/frmShowCustomerCard` |
| ب5 | 2 | `Customers/Forms/frmFindCustomer` · `Suppliers/Forms/frmFindSupplier` · `Suppliers/Forms/frmShowSupplierCard` · `Dashboard/Forms/frmDashboard` |
| ب6 | 2 | `Users/Forms/frmPasswordChange` · `Screens/frmLogin` · `Settings/Forms/frmFormatingSetting` · `Settings/Forms/frmChangeSystemColorsSettings` |
| ب7 | 2 | `Settings/Forms/frmBackup` · `CashBoxes/Forms/frmListCashBoxTransactions` · `Products/Forms/frmImportProductsExcel` · `Inventory/Forms/frmImportOpeningStockExcel` |
| ب8 | 2 | `Inventory/Forms/frmOpeningStock` · `Inventory/Forms/frmAddUpdateInventoryAdjustment` · `Inventory/Forms/frmListInventoryTransactions` · `Inventory/Forms/frmListInventoryBatches` |
| ب9 | 3 | `Inventory/Forms/frmListInventoryAdjustments` · `Inventory/Forms/frmInventoryFifo` · `Inventory/Forms/frmInventoryBarcode` · `All Invoices Screens/POS/frmPOS` |
| ب10 | 3 | `All Invoices Screens/Sales/frmListSales` · `All Invoices Screens/Sales/frmSalesInvoiceSelection` · `All Invoices Screens/Purchases/frmListPurchases` · `All Invoices Screens/Purchases/frmPurchaseInvoiceSelection` |
| ب11 | 3 | `All Invoices Screens/Sales/frmAddUpdateSalesInvoice` **(خصوصية: `pnlContent.Location (28,0)→(0,0)` و`pnlContent.Size (1845,889)→(1900,889)` = `ClientSize`)** · `All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice` · `All Invoices Screens/Returns/frmListReturns` |
| ب12 | 3 | `Reports/Forms/Sales/frmSalesReport` · `frmSalesByProductReport` · `frmSalesByCustomerReport` · `frmSalesByCategoryReport` |
| ب13 | 4 | `Reports/Forms/Sales/frmProfitByCustomerReport` · `frmProductProfitabilityReport` · `frmDailySalesReport` · `frmReturnsReport` |
| ب14 | 4 | `Reports/Forms/Purchases/frmPurchasesReport` · `frmPurchasesBySupplierReport` · `frmPurchasesByProductReport` · `Reports/Forms/Inventory/frmInventoryReport` |
| ب15 | 4 | `Reports/Forms/Inventory/frmWarehouseMovementReport` · `frmStockBalanceReport` · `frmProductMovementReport` · `frmLowStockReport` |
| ب16 | 4 | `Reports/Forms/Inventory/frmExpiredProductsReport` · `frmDetailedStockLedgerReport` · `Reports/Forms/CustomersSuppliers/frmSupplierBalanceReport` · `frmCustomerBalanceReport` |
| ب17 | 5 | `Reports/Forms/CustomersSuppliers/frmAgingReport` · `Reports/Forms/CashBox/frmDailyClosureReport` · `frmCashBoxSummaryReport` · `Reports/Forms/Financial/frmAccountStatementReport` |
| ب18 | 5 | `Reports/Forms/Financial/frmIncomeStatementReport` · `frmCashFlowReport` |

> كل الصفوف أعلاه تحت `SalesSystem/SalesSystem.Desktop/Screens/` وبامتداد `.Designer.cs`. أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من `EMP-008` عبر `EMP-001` وتُسجَّل في سجل التغييرات قبل التنفيذ.
> **خارج الجرد صراحةً:** `Screens/frmMain.Designer.cs` (قشرة MDI — معفى بنص `RULE-N247`) · `Screens/Dashboard/Controls/ctrlDashboard.Designer.cs` و`Screens/*/Controls/ctrl*.Designer.cs` (عناصر تحكم لا نماذج `frm*`) · `Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` (النموذج المشهود — منجز في `77d843a`).

## 3. نطاق العمل
- بند 1: في كل مصمّم من الجرد المغلق (69 ملفاً): تغيير أنماط أعمدة `tlpRoot.ColumnStyles` الثلاثة إلى `Absolute 0` / `Percent 100` / `Absolute 0` (بدل `Percent 50` / `Absolute = ClientSize.Width` / `Percent 50`).
- بند 2: ضبط `pnlContent.Location = new Point(0, 0)` و`pnlContent.Size = new Size(<ClientSize.Width>, <ClientSize.Height>)` (قيمة النموذج نفسه في المصمّم) مع `Dock = Fill` القائم.
- بند 3: **لا شيء غير ذلك** — بلا أي تغيير في عنصر داخلي أو إحداثياته أو ألوانه أو نصوصه أو أحداثه أو `Anchor` (`RULE-N249`)، ولا في `*.cs` أو `*.resx`.
- > **التنفيذ:** `ui-agent` — **دفعة ≤ 4 مصمّمات لكل وكيل** (`RULE-N157`)، **موجة ≤ 4 وكلاء**، وبناء **0 Error(s)** بعد كل موجة؛ `EMP-001` ينسّق ويرفع؛ `EMP-008` يحدّث هذا السجل (لوحة الموجات §11).
> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- `docs/TASKS/TASK-083-content-width-follows-form.md` — هذا السجل (الملف الواحد للمهمة — `RULE-N202`).
- `SalesSystem/SalesSystem.Desktop/Screens/**/*.Designer.cs` — 69 ملفاً وفق الجدول في §2 (دُفعات ≤ 4).
- `docs/TASKS/INDEX.md` — صف `TASK-083` فقط (وفي جدول ملفات التتبع صفها).
- `docs/TASKS/ACTIVE.md` — سطر مؤشر «المهمة الكبيرة الجارية» فقط دون حذف مؤشر `TASK-082`.

## 5. خارج النطاق صراحةً (ممنوع)
- أي `*.cs` (code-behind) لأي شاشة — **صفر تعديل سلوك**.
- `SalesSystem.Desktop/Helpers/**` — و`WindowLayoutHelper`/`WindowLayoutOptions` لا يحتاجان تعديلاً (وقت التشغيل يتحول تلقائياً).
- `SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `SalesSystem.DTO/**` · `SalesSystem.Common/**` · `Services/Direct/**` · `Services/Mock/**` · `Migrations/**` · `Seeders/**` · `Program.cs` · `appsettings.json` · أي `.csproj` · `SalesSystem.slnx`.
- `*.resx` · أي شاشة جديدة · `frmMain` · `ctrl*`.
- اختبارات آلية / `dotnet test` / `dotnet run` (`RULE-N115` · `RULE-N117`).
- `git add` / `commit` / `push` بلا سؤال المالك وموافقته (`RULE-N232`/`RULE-N244`) · `--force` · `git add -A` · خلط هذه المهمة بمهمة أخرى في كومِت واحد (`RULE-N233`).
- حذف/إعادة تسمية أي سجل قائم، أو تعديل أي ملف تحت `docs/**` خارج `docs/TASKS/**`.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [x] كل مصمّمات الجرد الـ**69** صارت بأعمدة `Absolute 0` / `Percent 100` / `Absolute 0` و`pnlContent.Location (0,0)` و`Size = ClientSize` (العدد = 69، ويُثبَت بالقياس: `grep "ColumnStyle(SizeType.Absolute, 0F)"` في المصمّمات = 69×2 + النموذج المشهود). — ✅ **مقيس (2026-12-24):** 69/69 منفَّذة محلياً · بقايا النمط القديم في أعمدة `tlpRoot` = **0** · `git diff --numstat` = **68 ملفاً × 3+/3−** + خصوصية `frmAddUpdateSalesInvoice.Designer.cs` = **5+/5−** (= 69 ملفاً).
- [x] صفر تعديل على أي `*.cs` أو `*.resx` أو `Helpers/**` أو أي ملف خارج القائمة المغلقة (§2). — ✅ صفر ملف مصمّم خارج الـ69 (`git diff --numstat`).
- [x] بناء **0 Error(s)** بعد كل موجة: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` من مجلد `SalesSystem`. — ✅ البناء النهائي (`--no-incremental --nologo -v:minimal -clp:ErrorsOnly`) ⇒ **0 Error(s) · 123 Warning(s)** (تحذيرات قائمة).
- [x] كل موجة ≤ 4 وكل دفعة ≤ 4 مصمّمات، وكل دفعة لها كومِت مستقل قابل للتراجع (`RULE-N233`). — ✅ **مقبول بالإغلاق (2026-12-24):** الدفعات نُفِّذت على **18 دفعة · 5 موجات** (≤ 4 مصمّمات/دفعة · ≤ 4 وكلاء/موجة) والأثر مرفوع في كومِتين مستقلين قابلين للتراجع: التجربة `77d843a` + التعميم `d996609` على `origin/master`.
- [x] عيّنة اختبار المالك اليدوي (فتح مصمّم VS لشاشة/أكثر وسحب حافة النموذج ⇒ المحتوى يتوسّع) ✅ + تشغيل النماذج في الوضع التجريبي بلا تغيير سلوك. — ✅ **شهادة المالك الختامية (2026-12-24):** «مقبول — أغلق وأرشف وارفع البقية» (شهادة قبول اختبار المهمة).
- [x] لم تُشغَّل اختبارات آلية ولا ترحيلات، ولا commit/push إلا بعد سؤال المالك وموافقته (`RULE-N234`…`N244` — يُسأل نوع الرفع). — ✅ لم يُرفع أي شيء بعد (بلا commit/push لهذه المهمة — بانتظار قرار المالك) → ✅ **الآن:** رُفع الكومِتان `77d843a` (التجربة) + `d996609` (التعميم) إلى `origin/master` بموافقة المالك (2026-12-24) — بلا اختبارات آلية ولا ترحيلات.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | لا — السبب: تغيير أنماط تخطيط في مصمّمات فقط بلا كود منطق؛ مراجعة مطابقة الأعداد اختيارية |
| هل المهمة حساسة؟ | عادي — واجهة فقط (`.Designer.cs`) · بلا قاعدة بيانات/أمان/مال/مخزون/أسرار |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار المالك `frmCRUDSupplierPaymentsMaster` تمّ وشهد 100% (2026-12-24)، ثم اختبار عيّنة بعد التعميم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — إغلاق المهمة يتطلب شهادة المالك بعد اختبار العيّنة وموافقته على الرفع |
| هل يُسمح بأمر shell؟ | لا (`EMP-008` بلا shell — القياس بأدوات القراءة `glob`/`grep`/`read`؛ البناء للـ`EMP-001`/المالك) |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — بعد سؤال المالك: **كومِت مستقل لكل دفعة** (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-24
> **نص قرار المالك (اقتباس حرفي):** «نعم شهدت — ابدأ التعميم»
> **نطاق القرار:** شهادة النموذج التجريبي `frmCRUDSupplierPaymentsMaster` (الكومِت `77d843a` · بناء 0 Error(s)) والموافقة على تعميم صيغة أعمدة `tlpRoot` الجديدة (`Absolute 0` / `Percent 100` / `Absolute 0` + `pnlContent (0,0) / Size = ClientSize`) على بقية **69 مصمّماً** بدفعات ≤ 4 شاشات/وكيل وموجات ≤ 4 وكلاء، ببناء 0 Error(s) بعد كل موجة، بلا مسّ `*.cs`/`Helpers/**`.
> **سجّله:** `EMP-008` (من تكليف `EMP-001`)
> **قرار القانون:** `AGENTS.md` §2.49 — `RULE-N248` (صيغة المصمّم — 2026-12-24).

> **إغلاق المهمة — قرار المالك (2026-12-24):**
> **نص قرار المالك (اقتباس حرفي):** «مقبول — أغلق وأرشف وارفع البقية»
> **نطاق القرار:** قبول نتيجة اختبار المهمة (شهادة قبول) وإغلاق `TASK-083` وأرشفة سجلها (`docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md`) ورفع بقية العمل — الكومِتات `77d843a` (التجربة) + `d996609` (التعميم) على `origin/master`.
> **سجّله:** `EMP-008` (من تكليف `EMP-001`)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-24 | — | `OPEN` | `EMP-008` | فتح السجل بأمر `EMP-001` (إثر شهادة النموذج `frmCRUDSupplierPaymentsMaster` — `77d843a`) |
| 2026-12-24 | `OPEN` | `IN_PROGRESS` | `EMP-008` | قرار المالك «نعم شهدت — ابدأ التعميم» (2026-12-24) — الموجة 0 (توثيق) ثم الموجات 1–5 |
| 2026-12-24 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | `EMP-008` | **جولة اكتمال التنفيذ:** كل الدفعات **18/18** نُفِّذت على **69 مصمّماً** (صيغة `Absolute 0F` / `Percent 100F` / `Absolute 0F`) · بقايا 0 · `git diff --numstat` = 68 ملفاً × 3+/3− + خصوصية `frmAddUpdateSalesInvoice.Designer.cs` 5+/5− (= 69 ملفاً) · صفر ملف خارج الـ69 · البناء النهائي `--no-incremental` ⇒ **0 Error(s) · 123 Warning(s)** · الوثائق المحدَّثة: `AGENTS.md` §2.49 · `docs/design/SCREEN-LAYOUT-LAW.md` (4 مواضع) · `INDEX.md` · `ACTIVE.md` · **العمل غير مرفوع بعد** — ⏳ بانتظار اختبار المالك اليدوي (عيّنة) وموافقته على الرفع (`RULE-N232`/`RULE-N244`) — المصدر: تقرير `EMP-001` |
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | `✅ مغلقة` — `DONE` (`closed`) | `EMP-008` | **جولة إغلاق:** شهادة المالك الختامية «مقبول — أغلق وأرشف وارفع البقية» (2026-12-24) · الكومِتات: التجربة `77d843a` + التعميم `d996609` (مرفوعان إلى `origin/master`) · البناء النهائي `--no-incremental` = **0 Error(s) · 123 Warning(s)** · الجرد: 69 مصمّماً 3+/3− (عدا `frmAddUpdateSalesInvoice.Designer.cs` 5+/5−) · صفر ملف خارج الـ69 · بقايا أعمدة `tlpRoot` القديمة = **0** · **المراجعة المستقلة التفاضلية (`code-reviewer`) على الكومِت `d996609`: PASS — 0 Blocker · 0 Major · 1 Minor** (الـMinor الحسابي صُحِّح في هذا السجل) · **مطابقة الأعداد الثلاثة (`RULE-N201`):** `المُكتشَف = 69` = `داخل 69` + `معفى 0` · `داخل 69` = `مُنجَز 69` + `متبقٍ 0` · `بقايا = 0` · الأرشفة: `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` (النقل `git mv` ينفّذه المالك — ليس في صلاحية `EMP-008`) — المصدر: تكليف `EMP-001` |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-24 | النموذج التجريبي (`frmCRUDSupplierPaymentsMaster`) | المالك | ✅ **مشهود 100%** | الكومِت `77d843a` مرفوع على `origin/master` · البناء 0 Error(s) · ثم أمر «ابدأ التعميم» |
| 2026-12-24 | اكتمال التعميم (69 مصمّماً · 18/18 دفعة) | `EMP-001` (تقرير المدير) / `EMP-008` (توثيق) | ⏳ **بانتظار اختبار المالك وموافقته على الرفع** | البناء النهائي **0 Error(s) · 123 Warning(s)** · بقايا 0 · لا عيّنة اختبار بعد · لا commit/push بعد · **ملاحظة للعلم فقط:** `frmCRUDSupplierPaymentsMaster.Designer.cs` (المشهود والمرفوع في `77d843a`) يحمل الآن تعديل مالك لاحق غير مرفوع: `lblInvoiceDetails.Location (53,81)→(54,81)` و`Size (1247,18)→(832,18)` — خارج نطاق هذه المهمة |
| 2026-12-24 | **إغلاق المهمة** | المالك | ✅ **مقبول — أغلق وأرشف وارفع البقية** | شهادة قبول اختبار المهمة · الكومِتات `77d843a` (التجربة) + `d996609` (التعميم) على `origin/master` · **المراجعة المستقلة التفاضلية (`code-reviewer`) على الكومِت `d996609`: PASS — 0 Blocker · 0 Major · 1 Minor** (الـMinor الحسابي صُحِّح في هذا السجل) · الأرشفة: `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` |
| 2026-12-24 | **المراجعة المستقلة التفاضلية على الكومِت `d996609`** | `EMP-006` (`code-reviewer`) | ✅ **PASS — 0 Blocker · 0 Major · 1 Minor** | النطاق 74 ملفاً = 69 مصمّماً + 5 وثائق · صفر `.cs`/`Helpers`/Mock/باك-إند/`Migrations` · القانون والوثيقة والكود متسقان · بقايا 0 · Security Pass غير مُشطَّل (تخطيط فقط) · الـMinor الوحيد: خطأ حسابي في النص (67/69 × 3+/3−) — **المقيس بـ`git show --numstat d996609`: 68 ملفاً 3+/3− + ملف واحد 5+/5− (`All Invoices Screens/Sales/frmAddUpdateSalesInvoice.Designer.cs`) = 69** — صُحِّح في هذا السجل وفي `docs/TASKS/INDEX.md` |

## 11. لوحة الموجات والدفعات (الحالة)

| الموجة | الدفعات | المصمّمات | الحالة (مقيسة — 2026-12-24 · جولة اكتمال التنفيذ) |
|---|---|---|---|
| Pilot (خارج الجرد) | — | `frmCRUDSupplierPaymentsMaster` | ✅ مشهود 100% · `77d843a` على `origin/master` |
| **0 — التوثيق** | — | هذا السجل + صف `INDEX.md` + سطر `ACTIVE.md` | ✅ منجزة — الوثائق محدَّثة (`AGENTS.md` §2.49 · `docs/design/SCREEN-LAYOUT-LAW.md` 4 مواضع · هذا السجل · `INDEX.md` · `ACTIVE.md`) |
| 1 | ب1 · ب2 · ب3 · ب4 | 16 | ✅ **منفَّذة محلياً (16/16)** — ب1 (4) · ب2 (4) · ب3 (4) · ب4 (4) |
| 2 | ب5 · ب6 · ب7 · ب8 | 16 | ✅ **منفَّذة محلياً (16/16)** — ب5 (4) · ب6 (4) · ب7 (4) · ب8 (4) |
| 3 | ب9 · ب10 · ب11 · ب12 | 15 (ب11 = 3) | ✅ **منفَّذة محلياً (15/15)** — ب9 (4) · ب10 (4) · ب11 (3 — خصوصية `frmAddUpdateSalesInvoice` 5+/5−) · ب12 (4) |
| 4 | ب13 · ب14 · ب15 · ب16 | 16 | ✅ **منفَّذة محلياً (16/16)** — ب13 (4) · ب14 (4) · ب15 (4) · ب16 (4) |
| 5 | ب17 · ب18 | 6 (ب18 = 2) | ✅ **منفَّذة محلياً (6/6)** — ب17 (4) · ب18 (2) |

**المطابقة (`RULE-N201`):** `المُكتشَف = 69` (الجرد المغلق) = `18 دفعة` (`16×4 + 1×3 + 1×2`) · `الموجات = 5` (`16 + 16 + 15 + 16 + 6 = 69`) · `المُنجَز = 69/69` (كل الدفعات 18/18) · `المتبقي = 0`.

**مطابقة الأعداد الثلاثة (بوابة الإغلاق — `RULE-N201` · 2026-12-24):** `المُكتشَف = 69` = `داخل 69` + `معفى 0` (المعفى المنصوص عليه في §2: `frmMain` قشرة MDI · `ctrl*` عناصر تحكم · النموذج المشهود `frmCRUDSupplierPaymentsMaster`) · `داخل 69` = `مُنجَز 69` + `متبقٍ 0` · **فحص البقايا = 0** (بقايا أعمدة `tlpRoot` القديمة في `Screens/**/*.Designer.cs`) · `الكومِتات = 2` (التجربة `77d843a` + التعميم `d996609` — كلاهما على `origin/master`).

**أعداد التحقق المقيسة (2026-12-24 — من تقرير `EMP-001`):**
| البند | القياس |
|---|---|
| عدد المصمّمات المعدَّلة | **69** ملف `*.Designer.cs` (كل الجرد) — الدفعات **18/18** |
| `git diff --numstat` | **69 ملفاً = 68 ملفاً × 3+/3− + ملف واحد 5+/5−** · الاستثناء الوحيد: `All Invoices Screens/Sales/frmAddUpdateSalesInvoice.Designer.cs` = **5+/5−** (`pnlContent.Location (28,0)→(0,0)` و`Size (1845,889)→(1900,889)` + 3 أسطر الأعمدة) |
| ملفات مصمّمات خارج الـ69 | **0** |
| بقايا النمط القديم في أعمدة `tlpRoot` (`Screens/**/*.Designer.cs`) | **0** (`grep`) |
| البناء النهائي (`--no-incremental`) | **0 Error(s) · 123 Warning(s)** (تحذيرات قائمة) |
| مصمّمات صُحِّحت إضافياً أثناء التعميم | `frmAddUpdateSalesInvoice` فقط (المذكور أعلاه) |
| للعلم فقط (خارج النطاق) | `Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` (المشهود والمرفوع في `77d843a`) يحمل الآن تعديل مالك لاحق **غير مرفوع**: `lblInvoiceDetails.Location (53,81)→(54,81)` و`Size (1247,18)→(832,18)` |

**أمر التحقق (النهائي — يُنفَّذ من مجلد `SalesSystem`):**
```powershell
dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -clp:ErrorsOnly
```
المتوقَّع: **0 Error(s)** · المقيس: **0 Error(s) · 123 Warning(s)** (تحذيرات قائمة).

**حالة الرفع (2026-12-24):** ⏳ **لم يُرفع بعد** — 69 مصمّماً + الوثائق في الشجرة المحلية · لا `git add`/`commit`/`push` — بانتظار اختبار المالك اليدوي (عيّنة) وموافقته على الرفع (`RULE-N232`/`RULE-N244`).

**تحديث الإغلاق (2026-12-24):** ✅ **رُفع** — الكومِتان `77d843a` (التجربة) + `d996609` (التعميم) على `origin/master` بشهادة المالك الختامية «مقبول — أغلق وأرشف وارفع البقية» · الملف يُنقل إلى `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` بـ`git mv` (ينفّذه المالك — `RULE-N202`).

## 12. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | ✅ **كل الدفعات 18/18 (69 مصمّماً)** على صيغة أعمدة `tlpRoot` الجديدة `Absolute 0F` / `Percent 100F` / `Absolute 0F` (+ `pnlContent.Location=(0,0)` و`Size = ClientSize` بخصوصية `frmAddUpdateSalesInvoice`) · توثيق محدَّث: `AGENTS.md` §2.49 (`RULE-N248` + سطر الحالة) · `docs/design/SCREEN-LAYOUT-LAW.md` (4 مواضع) · هذا السجل · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · **العمل غير مرفوع** — ⏳ بانتظار اختبار المالك وموافقته على الرفع (`awaiting-owner`) |
| الملفات المتغيرة | 69 مصمّم `*.Designer.cs` (قائمة §2 المغلقة — كلها تحت `SalesSystem/SalesSystem.Desktop/Screens/`) · `AGENTS.md` §2.49 · `docs/design/SCREEN-LAYOUT-LAW.md` · `docs/TASKS/TASK-083-content-width-follows-form.md` · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` — **صفر `*.cs`/`*.resx`/`Helpers/**`/باك-إند** |
| ما تم التحقق منه (بالأمر/المخرج) | `git diff --numstat` ⇒ 69 ملف مصمّم = 68 ملفاً 3+/3− + ملف واحد 5+/5− (`frmAddUpdateSalesInvoice.Designer.cs`) · صفر ملف مصمّم خارج الـ69 · `grep` على `Screens/**/*.Designer.cs` لبقايا النمط القديم في أعمدة `tlpRoot` ⇒ **0** · `dotnet build .\SalesSystem.slnx … --no-incremental --nologo -v:minimal -clp:ErrorsOnly` ⇒ **0 Error(s) · 123 Warning(s)** · (قياس فتح السجل سابقاً: `glob Screens/**/*.Designer.cs` ⇒ 76 ملفاً = 71 `frm*` + 5 `ctrl*`) |
| ما لم يُتحقق منه | (1) اختبار المالك اليدوي للعيّنة (فتح مصمّم VS وسحب حافة النموذج ⇒ اتساع المحتوى) — **لم يُنفَّذ بعد**. (2) تشغيل النماذج في الوضع التجريبي — لم يُنفَّذ. (3) لا كومِتات بعد (الرفع لكل دفعة/للمهمة بانتظار موافقة المالك — `RULE-N244`: يُسأل نوع الرفع: عادي/استثنائي/لا ترفع). → ✅ **تحديث الإغلاق (2026-12-24):** شهد المالك قبول المهمة («مقبول — أغلق وأرشف وارفع البقية») ورُفع الكومِتان `77d843a` (التجربة) + `d996609` (التعميم) على `origin/master`. |
| المخاطر / العوائق المفتوحة | (1) `frmAddUpdateSalesInvoice` خصوصية 5+/5− — تستحق فحصاً بصرياً في اختبار المالك. (2) `frmCRUDSupplierPaymentsMaster.Designer.cs` يحمل تعديل مالك لاحق غير مرفوع (`lblInvoiceDetails`) — للعلم ولا يُلمس في هذه المهمة (`RULE-N250`/`RULE-N252`). (3) `frmPOS` و`frmImportOpeningStockExcel` كانا مؤجلين Gate B في `TASK-072` — أُدرجا ونُفِّذا في هذه الموجة، لا أثر متوقّع. (4) بعد الموافقة: كل دفعة/كومِت مستقل قابل للتراجع (`RULE-N233`) وممنوع `git add -A`/`--force`. |
| رابط/مرجع تقرير QA (إن وُجد) | لا QA مستقل (تغيير أنماط مصمّمات فقط) |
| مرجع تقرير EMP-008 ذي الصلة | هذا السجل (§11 لوحة الموجات · §12 سجل التسليم) |
| إغلاق المهمة (2026-12-24) | ✅ **مغلقة** — شهادة المالك «مقبول — أغلق وأرشف وارفع البقية» · الكومِتات `77d843a` + `d996609` على `origin/master` · البناء **0 Error(s) · 123 Warning(s)** · بقايا 0 · **المراجعة المستقلة التفاضلية (`code-reviewer`) على الكومِت `d996609`: PASS — 0 Blocker · 0 Major · 1 Minor** (الـMinor الحسابي صُحِّح في هذا السجل) · الفهرس: `docs/TASKS/INDEX.md` (صف `TASK-083` = `closed` + صف الأرشيف) · `docs/TASKS/ACTIVE.md` (لا مهمة كبيرة مفتوحة) · `docs/TASKS/ARCHIVE/INDEX.md` (§2 + §3) · المسار الأرشيفي: `docs/TASKS/ARCHIVE/TASK-083-content-width-follows-form.md` (`git mv` للمالك) |

## 13. ملاحظات وروابط
- `AGENTS.md` §2.49 — `RULE-N247`…`RULE-N249` وصيغة المصمّم `RULE-N248` (2026-12-24) · §2.53 (`RULE-N256`…`RULE-N258` — شريحة/ذاكرة خفيفة) · §2.45 (`RULE-N228`…`RULE-N233` — بطاقة التوجيه والإغلاق والرفع).
- بطاقات ذات صلة: `TASK-072` (توحيد إطار النافذة وتوسيط عمود المحتوى — `tlpRoot`/`pnlContent` أُنشئا فيها) · `TASK-080` (قانون توحيد تصميم الشاشات — `RULE-N255`) · `TASK-081` (سجل سندات صرف الموردين — منه الشاشة التي جرت عليها التجربة).
- `SalesSystem/SalesSystem.Desktop/Helpers/WindowLayoutHelper.cs` — وقت التشغيل (قراءة فقط — لا يُعدَّل).
