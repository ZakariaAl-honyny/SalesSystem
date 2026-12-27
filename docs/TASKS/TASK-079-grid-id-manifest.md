# TASK-079 — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView — تتبع الوكلاء والتقدّم

| الحقل | القيمة |
|---|---|
| `المهمة` | `TASK-079` — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView وإزالة الترقيم الوهمي (`docs/TASKS/TASK-079-grid-database-id-display.md`) |
| `ملف التتبع` | `TASK-079-grid-id-manifest.md` (واحد لهذه المهمة وحدها — يُغلق ثم يُؤرشف في `docs/TASKS/ARCHIVE/` ولا يُحذف) |
| `التاريخ` | `2026-12-23` |
| `الحجم / النوع` | `L` · تعديل شامل لواجهة Desktop (`*.Designer.cs` + `*.cs`) — بلا باك-إند ولا هيكل |
| `المرحلة` | `—` (UI فقط — لا Stage A/B) |
| `المالك` | `orchestrator` (EMP-001) · الكاتب: EMP-008 (منسق المهام) |
| `الحالة` | **`awaiting-owner`** — **59/59 مطابق/منجز** · **فجوة عقد متبقية: 0** · **9 معفى بسبب موثّق** (5 «لا كيان قاعدة بيانات» + 4 «تجميع بلا كيان» — قرار المالك/المدير 2026-12-27) · **جولة 7 (موجة `FU` — FU7/FU8 — 2026-12-27):** المُكتشَف **68** شبكة في **61** شاشة (`68 = 59 داخل + 9 معفى` · `59 = 59 منجز + 0 متبقٍ`) · البناء **0 Error(s) / 103 Warning(s)** · الاختبارات الآلية **116/116** · اختبار المالك اليدوي **لم يُنفَّذ بعد** · كومِتات `FU` المحلية **غير مرفوعة (`no push`)** — آخر مرفوع على `origin/master` = **`820b55e`** (جولة 6) · **📜 تاريخ الجولات 1–6 (2026-12-23 — لا يُقرأ كحالة حالية):** كانت الأعداد `67 = 62 داخل + 5 معفى` · `53/62` · `9 عقود` ⛔ · المراجعة المستقلة أُغلقت (جولة 6) في `820b55e` · 4 ملاحظات مؤجَّلة للمالك |

## الأعداد

> **الأعداد الحالية (جولة 7 — 2026-12-27 · موجة `FU`):** `المُكتشَف 68 = داخل 59 + معفى 9` · `داخل 59 = 54 مطابق + 5 مُصلَح (3 FU7 · 2 FU8) + 0 متبقٍ` · `فجوة العقود = 0` · `بقايا = 0` — التفصيل في §11.

| المُكتشَف | داخل | معفى | مُنجَز | متبقٍ | بقايا |
|---|---|---|---|---|---|
| **68** | **59** (54 مطابق + 3 مُصلَح FU7 + 2 مُصلَح FU8) | **9** (5 «لا كيان قاعدة بيانات» + 4 «تجميع بلا كيان») | **59** | **0** | **0** |

> **ملاحظة:** البيانات أدناه (جولة 5/6 وما قبلها) **تاريخية للجولات 1–6** (2026-12-23 · كانت `67 = 62 + 5` · `62 = 53 + 9`) ولا تُقرأ كحالة حالية — الحالة الحالية هي الجدول أعلاه (جولة 7 — 2026-12-27).

**جولة 5 — 2026-12-23 (تاريخي — للجولات 1–6):**

| المُكتشَف | داخل | معفى | مُنجَز | متبقٍ | بقايا |
|---|---|---|---|---|---|
| **67** | **62** (53 مطابق/منجز = 19 مطابق أصلاً + 34 تغيير UI · + 9 يحتاج عقد/DTO) | **5** | **53** (19 أصلي + 34 UI — موجات W1–W4) | **9** (عقود DTO/استعلام فقط) | **0** |

> **قيد الجرد (P0 — مكتمل 2026-12-23 — تاريخي للجولات 1–6):** الأعداد أعلاه **مقيسة** من فحص قراءة الكود (61 شاشة · 67 شبكة `DataGridView`) وتُقرأ بمطابقة `RULE-N201`: `المُكتشَف (67) = داخل (62) + معفى (5)` · `داخل (62) = مُنجَز (53) + متبقٍ (9)` — التفصيل الكامل في §10. (كانت الأعداد المؤقتة 0 قبل P0.)
>
> **الأعداد المحدَّثة (جولة 5 — 2026-12-23):** `المُكتشَف (67) = داخل (62) + معفى (5)` · `داخل (62) = مُنجَز (53: 19 أصلي + 34 UI بموجات W1–W4) + متبقٍ (9 عقود DTO/استعلام)` · `بقايا = 0`. المتبقي الـ9 تتطلب **قرار/موافقة مالك مستقلة** (`RULE-N177`) — تفصيلها في §10.3، والموجات المنفَّذة في §10.6.
>
> **جولة 6 — 2026-12-23:** **الأعداد كما هي بلا تغيير** — `67 = 62 + 5` · `62 = 53 + 9` · `بقايا = 0`. ما جرى في الجولة 6 إغلاقُ ملاحظات المراجعة المستقلة في الكومِت `820b55e` (تفصيلها §7 و§9).

## 1. النطاق — داخل (قائمة مغلقة)

> **القائمة النهائية أُغلقت بجرد P0 (2026-12-23):** انظر §10 — 61 شاشة · 67 شبكة. المرشحات المبدئية أدناه محفوظة كسجل إنشاء.

| # | الملف / الشاشة | العمل المطلوب |
|---|---|---|
| 1 | `frmListSales` (Pilot P1) | إضافة عمود «الرقم» = `inv.Id` (أول من اليمين · للقراءة فقط · ≈60–70 بكسل · توسيط) |
| 2 | `frmOpeningStock` (Pilot P2) | إزالة عمود «م»/`RowNum` + إضافة «رقم الصنف» = `ProductId` (و«رقم السطر» = `LineId` عند وجوده) |
| 3 | `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` | قوائم/منتقيات — عمود «الرقم» = DB `Id` / إزالة الترقيم الوهمي |
| 4 | `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListSupplierPayments` · `frmListCashBoxTransactions` · `frmCustomerStatement` | العمود نفسه وفق المعيار |
| 5 | `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmPOS` · `frmAddUpdateInventoryAdjustment` · `frmInventoryFifo` | شبكات سطور المستندات — «رقم الصنف» دائماً + «رقم السطر» عند وجوده · إزالة `RowIndex+1`/`LineNo`/`RowNum` |
| 6 | تقارير `Screens/Reports/**` (حسب الجرد) | إزالة إخفاء أعمدة المفاتيح الحقيقية وعرضها |
| 7 | `docs/TASKS/TASK-079-grid-database-id-display.md` · `docs/TASKS/TASK-079-grid-id-manifest.md` · `docs/TASKS/INDEX.md` | سجلات المهمة والجرد والفهرس (EMP-008) |

## 2. النطاق — خارج (ممنوع بالاسم)

- `Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` · `Services/Mock/**` · `MockData` · `Migrations/**` · `Seeders/**` — إلا بشريحة مستقلة معتمدة من المالك إن نقص `Id` في عقد/DTO (`RULE-N177`).
- **شاشات معفاة بأمر المالك:** `frmChangeSystemColorsSettings` · `frmBackup` (لا كيان قاعدة بيانات) · `frmImportProductsExcel` · `frmImportOpeningStockExcel` (رقم صف مصدر Excel).
- ملفات ذات تعديلات غير مرفوعة لمهام أخرى (تُعزل — `RULE-N252`): **جولة 5 — 7 ملفات** مصمّمات/resx في الشجرة ليست من تعديلات `TASK-079`: `frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs` — **لم تُلمس في كومِتات `TASK-079`**. (سجل سابق: `frmAddUpdateInventoryAdjustment.Designer.cs` خرج منها برفعه في `6e0c78f`.)
- `AGENTS.md` · `.opencode/**` · `opencode.json` · كود منتج خارج قائمة P0 · قاعدة البيانات/الترحيلات (`RULE-N198` · `RULE-N216`).
- اختبارات آلية / `dotnet test` / `dotnet run` (`RULE-N115` · `RULE-N117`).

## 3. لوحة الوكلاء

| # | الوكيل | الملفات المسندة | الحالة | الدليل | بدأ | انتهى |
|---|---|---|---|---|---|---|
| W0 | `EMP-008` | السجلات + الجرد P0 | ✅ | الجرد مكتمل — 61 شاشة · 67 شبكة · المطابقة 67 = 19 + 34 + 9 + 5 · منجز 2 · متبقٍ 41 · بقايا 0 (§10) | 2026-12-23 | 2026-12-23 |
| W1 | فريق التنفيذ (Pilot P1) | `frmListSales.Designer.cs` + `frmListSales.cs` — عمود «الرقم» = `inv.Id` أول اليمين | ✅ | بناء **0 Error(s) / 91 Warning(s)** (§6) — ⏳ بانتظار اختبار المالك | 2026-12-23 | 2026-12-23 |
| W2 | فريق التنفيذ (Pilot P2) | `frmOpeningStock.cs` — إزالة عمود «م» الوهمي + «رقم الصنف» = `ProductId` | ✅ | بناء **0 Error(s) / 91 Warning(s)** (§6) — ⏳ بانتظار اختبار المالك | 2026-12-23 | 2026-12-23 |
| W3 | فريق التنفيذ — موجة **W1** | 14 ملفاً: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmProductSelection/dgvUnits` · `frmListSupplierPayments` · `frmListCashBoxTransactions` | ✅ | كومِت `b5dc7d8` · بناء **0 Error(s) / 91 Warning(s)** (§6) | 2026-12-23 | 2026-12-23 |
| W4 | فريق التنفيذ — موجة **W2** | `InvoiceLineItem.LineId` + `frmAddUpdateSalesInvoice` (إزالة «#» ⇒ «رقم السطر» = `LineId`) · `frmPOS` («رقم الصنف» = `ProductId` بدل «م»/`LineNo`) · `frmInventoryFifo` («الرقم» = `batch.Id` بدل `LayerNo`) · `frmAddUpdateInventoryAdjustment` («رقم السطر» = `LineId`) · `frmCustomerStatement` («الرقم» = `Id` المستند الأصلي) | ✅ | كومِت `8fe50f1` · بناء **0 Error(s) / 91 Warning(s)** (§6) | 2026-12-23 | 2026-12-23 |
| W5 | فريق التنفيذ — موجة **W3** | `frmAddUpdatePurchaseInvoice` («رقم السطر» = `LineId` + «رقم الصنف» = `ProductId`) + **12 تقريراً** (مبيعات/مشتريات/مخزون) تُظهر أعمدة مفاتيح قاعدة البيانات | ✅ | كومِت `59c8f86` · بناء **0 Error(s) / 91 Warning(s)** (§6) | 2026-12-23 | 2026-12-23 |
| W6 | فريق التنفيذ — موجة **W4** | بيت واحد `Helpers/ReportUiStandardizer.ShowKeyColumn` (`RULE-N169`…`RULE-N172`) + توحيد **16 تقريراً** على استدعائه + آخر 4 تقارير (`frmInventoryReport` · `frmExpiredProductsReport` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport`) | ✅ | كومِت `299ca95` · بناء **0 Error(s) / 91 Warning(s)** · `ShowKeyColumn` مستدعاة في **16 تقريراً** (§6) | 2026-12-23 | 2026-12-23 |
| W7 | <بعد قرار المالك> | 9 عقود DTO/استعلام (§10.3) | ⛔ | بانتظار قرار/موافقة مالك مستقلة (`RULE-N177`) — لا تُلمس قبلها | | |
| W8 | `code-reviewer` (EMP-006) — مراجعة مستقلة | الشريحة حتى `299ca95` | ✅ | «مقبول مع ملاحظات» — **0 Blocker · 2 Major · 5 Minor** · `ShowKeyColumn` مستدعاة **18 مرة في 16 تقريراً** · Security Pass غير مُشغَّل (§7) | 2026-12-23 | 2026-12-23 |
| W9 | فريق التنفيذ — إغلاق ملاحظات المراجعة | مسارا المرتجع الجديد من فاتورة مختارة (بيع/شراء) · عنوان محرر فاتورة البيع · `ShowKeyColumn` · مخفيات `frmInventoryReport` | ✅ | كومِت `820b55e` · بناء **0 Error(s) / 91 Warning(s)** · أُغلق 2 Major + 3 Minor · 4 ملاحظات مؤجَّلة للمالك (§7) | 2026-12-23 | 2026-12-23 |

> الحالات: ⬜ لم يبدأ · 🔄 يعمل · ✅ أُنجز ودليله مسجَّل · ⛔ متوقف (العائق في §8)

## 4. جرد الملفات

| # | الملف | القرار | الحالة | الدليل | الكومِت |
|---|---|---|---|---|---|
| 1 | **جرد P0 الكامل — 61 شاشة · 67 شبكة** (القوائم المغلقة في §10) | داخل (62) + معفى (5) | ✅ | 19 مطابق · 34 تغيير UI (**كلها مُنجَزة** بموجات W1–W4) · 9 عقود ⛔ · 5 معفى — بناء 0 Errors / 91 Warning(s) | كومِتات الموجات: `b5dc7d8` · `8fe50f1` · `59c8f86` · `299ca95` |
| 2 | `frmChangeSystemColorsSettings` | معفى — لا كيان قاعدة بيانات | ⬛ | أمر المالك 2026-12-23 | — |
| 3 | `frmBackup` | معفى — لا كيان قاعدة بيانات | ⬛ | أمر المالك 2026-12-23 | — |
| 4 | `frmImportProductsExcel` · `frmImportOpeningStockExcel` | معفى — رقم صف مصدر Excel | ⬛ | أمر المالك 2026-12-23 | — |
| 5 | `frmListSales` (`frmListSales.Designer.cs` + `frmListSales.cs`) — **Pilot P1** | داخل | ✅ | أُضيف عمود «الرقم» = `inv.Id` أول اليمين · بناء 0 Error(s) / 91 Warning(s) | `bf67841` |
| 6 | `frmOpeningStock` (`frmOpeningStock.cs`) — **Pilot P2** | داخل | ✅ | أُزيل عمود «م» الوهمي (`RowNum`/`colRowNum`/`rowNumber`) واستُبدل بأول عمود «رقم الصنف» = `ProductId` · بناء 0 Error(s) / 91 Warning(s) | `bf67841` |
| 7 | **الكومِتات المرفوعة لـ`TASK-079`** (جولة 4 — 2026-12-23، نطاق `16fc171..6e0c78f`) | داخل | ✅ | `afd5c4c` (توثيق القاعدة `RULE-N254` — 14 ملفاً وفق بيان الرفع) · `bf67841` (`frmListSales.Designer.cs` + `frmListSales.cs` + `frmOpeningStock.cs`) · `6e0c78f` (`frmAddUpdateInventoryAdjustment.Designer.cs` — مهمة سابقة أُنجزت ووافق المالك على رفعها) | `origin/master` = `6e0c78f` · المحلي = `origin/master` |
| 8 | **موجات الـUI الأربع (W1–W4)** — 34 شبكة UI المغلقة في §10.2 | داخل | ✅ | W1 `b5dc7d8` (14 ملفاً) · W2 `8fe50f1` · W3 `59c8f86` · W4 `299ca95` — كل موجة ببناء **0 Error(s) / 91 Warning(s)** · التحقق: `grep "RowIndex + 1\|colRowNum\|colLineNo\|LayerNo\|LineNo\|RowNum"` في `Screens/**/*.cs` = **0 مخالفة** (المتبقي: `row.RowNumber()` في شاشتي الاستيراد المعفيتين + تعليق واحد في `frmAddUpdateSalesInvoice.Designer.cs`) · `ShowKeyColumn` مستدعاة في **16 تقريراً** (§6 · §10.6) | `origin/master` حتى `299ca95` |
| 9 | **العقود الـ9** (§10.3) — شبكات تحتاج عقد/DTO | داخل — لكن **خارج UI** (عقد/DTO) | ⛔ | متبقٍ **9** — تتطلب قرار/موافقة مالك مستقلة قبل أي مساس بالباك-إند (`RULE-N177`) | — |
| 10 | **كومِت إغلاق ملاحظات المراجعة (جولة 6)** | داخل | ✅ | `820b55e` — إزالة `LineId = item.Id` في مسارَي المرتجع الجديد · عنوان محرر فاتورة البيع بلا `rowIndex + 1` · `Serilog.Log.Warning` في `ShowKeyColumn` · إزالة `"WarehouseId"` الميت — بناء **0 Error(s) / 91 Warning(s)** | `820b55e` |

> **ملاحظة (جولة 7 — 2026-12-27):** جدول هذا القسم **سجل تاريخي للجولات 1–6** — صفّه 9 («العقود الـ9 · متبقٍ 9») **أُغلق في جولة 7** ⇒ `0 متبقٍ` (5 مُصلَحة: 3 G7 + 2 FU8 · 4 صارت معفاة — §11.4) · الأعداد الحالية: `68 = 59 داخل + 9 معفى` (§11).

## 5. العقود وأثر قاعدة البيانات

| العقد / الهيكل | التغيير | الموافقة |
|---|---|---|
| 9 شبكات تحتاج عقد/DTO (قائمة §10) | **لا تغيير في هذه المهمة** — نقص `Id` في `ReturnsReportDto` · `DailySalesSummaryDto` · `ProductMovementReportDto` · `DetailedStockLedgerDto` · `AgingReportDto` · `IncomeStatementDto` · قائمة `{Category, Amount}` · `AccountStatementDto` · تجميع أعمار محلي — **تُعزل كحالة مستقلة للمالك قبل أي مساس بالباك-إند** (`RULE-N177`) | 🔒 معلّقة بانتظار موافقة مالك مستقلة |
| نواقص عقد جزئية | `InventoryAdjustmentLineDto` بلا `ProductId` (فقط `ProductUnitId`) · `InvoiceLineItem` بلا `Id` (`LineId` متاح من السطور المحمَّلة فقط — وأُضيف `LineId` في W2) · **تصحيح (جولة 5 — كما رصده وكيل W3):** `StockReportDto` **لا يوجد فيه** `WarehouseId`، بينما **`StockBalanceReportDto` فيه `WarehouseId`** — لا تمنع إكمال شبكات UI | 🔒 تُعرض على المالك كشريحة مستقلة |

## 6. الأدلة

| ما قِيس | القيمة | الأمر | المخرج |
|---|---|---|---|
| جرد شبكات `DataGridView` (P0) | **61 شاشة · 67 شبكة** — مطابقة 67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى | فحص قراءة الكود (جرد P0 — 2026-12-23، §10) | مطابقة كاملة · المنجز 2 · المتبقي 41 (32 UI + 9 عقد) · بقايا 0 |
| البناء (P1 + P2 + التوثيق) | **0 Error(s) / 91 Warning(s)** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` (من مجلد `SalesSystem` تحت المسار الرسمي) | `0 Error(s) / 91 Warning(s)` |
| التوثيق وملفات الوكلاء (RULE-N254) | **8 ملفات** | — (تسجيل قاعدة §2.51 في 2026-12-23) | `AGENTS.md` (§2.51 + `RULE-N254` + §2.21 بند 33 + §4 FORBIDDEN) · `.opencode/agents/ui-agent.md` · `.opencode/agents/implement-agent.md` · `.opencode/agents/code-reviewer.md` · `.opencode/agents/orchestrator.md` · `docs/prompts/ROLE-PROMPTS.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/UI-UX-TEST-MATRIX.md` |
| الرفع (جولة 4 — 2026-12-23) | **3 كومِتات** على `origin/master` (نطاق `16fc171..6e0c78f`) | — (بيان الرفع؛ لم يُشغَّل أمر من EMP-008) | `afd5c4c` (`docs: adopt database ID display law…`, 14 ملفاً) · `bf67841` (`fix(sales,inventory): show database ID columns in grid views`) · `6e0c78f` (`style(inventory): unify adjustment line-entry row…`) — `origin/master` = `6e0c78f` |
| موجات الـUI الأربع (جولة 5 — 2026-12-23) | **4 كومِتات** — `b5dc7d8` · `8fe50f1` · `59c8f86` · `299ca95` | — (بيان الرفع؛ لم يُشغَّل أمر من EMP-008) | كل موجة ببناء **0 Error(s) / 91 Warning(s)** — `origin/master` = `299ca95` (§10.6) |
| التحقق من إزالة الترقيم الوهمي (جولة 5) | **0 مخالفة** | `grep "RowIndex + 1\|colRowNum\|colLineNo\|LayerNo\|LineNo\|RowNum"` في `Screens/**/*.cs` | المتبقي: `row.RowNumber()` في شاشتي استيراد Excel المعفيتين + تعليق واحد في `frmAddUpdateSalesInvoice.Designer.cs` |
| بيت واحد لعرض مفاتيح التقارير (جولة 5) | `ShowKeyColumn` مستدعاة في **16 تقريراً** | `Helpers/ReportUiStandardizer.ShowKeyColumn` — `RULE-N169`…`RULE-N172` | — |
| المراجعة المستقلة (جولة 6 — 2026-12-23) | **مقبول مع ملاحظات — 0 Blocker · 2 Major · 5 Minor** | تقرير `code-reviewer` على الشريحة حتى `299ca95` (لم يُشغَّل أي أمر من EMP-008) | `ShowKeyColumn` مستدعاة **18 مرة في 16 تقريراً** · أسماء المفاتيح كلها موجودة بالـDTO · Security Pass غير مُشغَّل (لا مساس بالأمن) |
| بناء ما بعد إغلاق الملاحظات (جولة 6) | **0 Error(s) / 91 Warning(s)** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` (من مجلد `SalesSystem` تحت المسار الرسمي) | `0 Error(s) / 91 Warning(s)` بعد الكومِت `820b55e` |

## 7. المراجعة

| المراجع | الحكم | ملاحظات مغلقة | ملاحظات مؤجلة |
|---|---|---|---|
| `code-reviewer` (EMP-006) — الشريحة حتى `299ca95` (جولة 6 — 2026-12-23) | ✅ **مقبول مع ملاحظات — 0 Blocker · 2 Major · 5 Minor** (نصّها الكامل في تقرير المراجعة) · `ShowKeyColumn` مستدعاة **18 مرة في 16 تقريراً** وأسماء المفاتيح كلها موجودة بالـDTO · **Security Pass غير مُشغَّل** (لا مساس بالأمن) | **2 Major** في `820b55e`: إزالة إسناد `LineId = item.Id` في مسارَي «مرتجع جديد من فاتورة مختارة» (بيع/شراء) مع إبقاء `_sourceLines`/`_sourcePurchaseLines` — لم يكن يظهر معرّف بند الفاتورة الأصلية في «رقم السطر» · **3 Minor** في `820b55e`: استبدال `rowIndex + 1` في عنوان محرر فاتورة البيع بـ`LineId` عند وجوده أو بلا رقم · `Serilog.Log.Warning` في `ShowKeyColumn` عند غياب العمود (بدل الخروج الصامت) · إزالة `"WarehouseId"` الميت من مخفيات `frmInventoryReport` | **4 ملاحظات مؤجَّلة/للمالك:** (1) ترتيب عمودَي «رقم السطر/رقم الصنف» في `frmAddUpdateSalesInvoice.Designer.cs` — أُبقي الترتيب القائم حفاظاً على عمود الحذف والباركود ويحتاج قرار مالك · (2) تكرار عمودَي «الرقم» و«رقم الفاتورة» في `frmSalesReport`/`frmPurchasesReport` — قرار مالك · (3) `DispatchPriority` في FIFO بقي حقل عمل (أولوية صرف لا معرّف) · (4) أرقام ترتيبية في رسائل تحقق شاشتَي الفاتورة (ليست معرّف عرض — شريحة مستقلة إن رغب المالك) |

## 8. الموافقات والعوائق

| # | النوع | النص / الوصف | التاريخ |
|---|---|---|---|
| A1 | موافقة مالك | «شاشات البيانات + التقارير (موصى به)» — نطاق | 2026-12-23 |
| A2 | موافقة مالك | «إزالتها واستبدالها بعمود «الرقم» = DB ID» | 2026-12-23 |
| A3 | موافقة مالك | «رقم الصنف (ProductId) دائماً + رقم السطر (LineId) عند وجوده» | 2026-12-23 |
| A4 | موافقة مالك — اعتماد التوثيق (`RULE-N254`) | «نقوم بتعديل التوثيق وتعديله في جميع ملفات النظام وملفات الـ AI من أجل أنهم يعتمدوها لأن هذا واقعي وشفت فيه أرقامه في السوق. هذا يستخدمون كذا يعني، يستخدم الـID تبع القواعد البيانات» — اعتماد قاعدة عرض ID قاعدة البيانات في التوثيق وملفات الوكلاء (`AGENTS.md` §2.51) | 2026-12-23 |
| B1 | قيد تعايش | تعديلات غير مرفوعة في الشجرة لمهام أخرى تُعزل ولا تدخل في commits TASK-079 (`RULE-N252`) | 2026-12-23 |
| A5 | رفع منفَّذ بموافقة المالك (ملخص — النص الحرفي للموافقة لم يُنقل في هذا السجل) | 3 كومِتات مرفوعة على `origin/master` في نطاق `16fc171..6e0c78f`: `afd5c4c` · `bf67841` · `6e0c78f` (`RULE-N232`/`RULE-N233`/`RULE-N244`) | 2026-12-23 |
| B2 | ملاحظة متبقية (`RULE-N252`) | **3 ملفات قديمة** في الشجرة غير مرفوعة ولم تكن من عمل `TASK-079` — `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` — عُزلت وبانتظار قرار المالك (و`frmAddUpdateInventoryAdjustment.Designer.cs` خرج منها برفعه في `6e0c78f`) | 2026-12-23 |
| A6 | رفع منفَّذ بموافقة المالك (ملخص — النص الحرفي للموافقة لم يُنقل في هذا السجل) | 4 كومِتات لموجات الـUI الأربع على `origin/master`: `b5dc7d8` · `8fe50f1` · `59c8f86` · `299ca95` (`RULE-N232`/`RULE-N233`/`RULE-N244`) | 2026-12-23 |
| B3 | ملاحظة شجرية (`RULE-N252`) | **7 ملفات** مصمّمات/resx في الشجرة ليست من تعديلات هذه المهمة (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs`) — **لم تُلمس في كومِتات `TASK-079`** | 2026-12-23 |
| B4 | متبقٍّ بانتظار المالك | **9 شبكات** تحتاج عقد/DTO (§10.3) — لا تُلمس قبل قرار/موافقة مالك مستقلة (`RULE-N177`) | 2026-12-23 |
| A7 | رفع منفَّذ بموافقة المالك (ملخص — النص الحرفي للموافقة لم يُنقل في هذا السجل) | كومِت إغلاق ملاحظات المراجعة **`820b55e`** على `origin/master` (`RULE-N232`/`RULE-N233`/`RULE-N244`) | 2026-12-23 |
| B5 | ملاحظات مؤجَّلة للمالك (من المراجعة المستقلة — جولة 6) | 4 ملاحظات: ترتيب عمودَي «رقم السطر/رقم الصنف» في `frmAddUpdateSalesInvoice.Designer.cs` · تكرار «الرقم»/«رقم الفاتورة» في `frmSalesReport`/`frmPurchasesReport` · `DispatchPriority` في FIFO (أولوية صرف لا معرّف) · أرقام ترتيبية في رسائل تحقق شاشتَي الفاتورة (ليست معرّف عرض) | 2026-12-23 |

> **ملاحظة (جولة 7 — 2026-12-27):** الصف `B4` **تاريخي للجولات 1–6** — العقود الـ9 أُغلقت في جولة 7 (5 مُصلَحة + 4 صارت معفاة) ⇒ `0 متبقٍ` · **قرار المالك/المدير 2026-12-27:** إعفاء 4 شبكات «تجميع بلا كيان» (`frmDailySalesReport` · `frmIncomeStatementReport` · `frmCashFlowReport` · `frmCustomerStatement/dgvAging`) — التفصيل في §11.

## 9. السجل (append-only)

### جولة 1 — 2026-12-23

- **ما جرى:** إنشاء سجل المهمة `TASK-079-grid-database-id-display.md` + ملف التتبع هذا + صف في `docs/TASKS/INDEX.md` بحالة `in-progress` (`RULE-N197` · `RULE-N202`).
- **القرارات المنقولة:** نطاق المالك (شاشات البيانات + التقارير · استثناءات موثقة) · إزالة الترقيم الوهمي واستبداله بعمود «الرقم» = DB `Id` · سطور المستندات (ProductId دائماً + LineId عند وجوده).
- **الملفات:** `docs/TASKS/TASK-079-grid-database-id-display.md` · `docs/TASKS/TASK-079-grid-id-manifest.md` · `docs/TASKS/INDEX.md`.
- **على الجولة القادمة:** تنفيذ **P0 (الجرد الآلي)** وملء §4 والأعداد بمطابقة `المُكتشَف = داخل + معفى`، ثم Pilot P1 (`frmListSales`) وPilot P2 (`frmOpeningStock`) وانتظار اختبار المالك قبل أي تعميم (`RULE-N184`…`RULE-N187` ذات الصلة).
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 2 — 2026-12-23

- **ما جرى:** تنفيذ **Pilot P1** (`frmListSales` — أُضيف عمود «الرقم» = `inv.Id` أول اليمين في `frmListSales.Designer.cs` + `frmListSales.cs`) و**Pilot P2** (`frmOpeningStock` — أُزيل عمود «م» الوهمي `RowNum`/`colRowNum`/`rowNumber` واستُبدل بأول عمود «رقم الصنف» = `ProductId` في `frmOpeningStock.cs`).
- **البناء:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` من مجلد `SalesSystem` تحت المسار الرسمي ⇒ **0 Error(s) / 91 Warning(s)**.
- **الموافقة الجديدة:** A4 (§8) — اعتماد المالك 2026-12-23 لنصّ «… يستخدم الـID تبع القواعد البيانات» وتعديل التوثيق وملفات الـ AI (`RULE-N254` — `AGENTS.md` §2.51) في **8 ملفات** (§6).
- **الحالة:** الشريحتان **مبنيتان بانتظار اختبار المالك اليدوي** قبل بدء التعميم (بوابة `RULE-N184`) — **لم يُنفَّذ commit/push** (`RULE-N232`).
- **P0:** الجرد الكامل قيد الاستكمال — أعداد P0 المؤقتة (0) لم تُغيَّر.
- **تعايش الشجرة (`RULE-N252`):** ملفات غير مرفوعة لمهام أخرى (`frmAddUpdateInventoryAdjustment.Designer.cs` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs/.resx`) لا تُلمس ولا تدخل في كومِت TASK-079.
- **على الجولة القادمة:** اختبار المالك اليدوي للـPilot ثم — بعد شهادته — بدء P3 (موجات ≤ 4 وكلاء) واستكمال P0.

### جولة 3 — 2026-12-23

- **ما جرى:** **اكتمال جرد P0** — مسح قراءة الكود لكل شبكات `DataGridView`: **61 شاشة · 67 شبكة** · المطابقة: **67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى** · المنجز **2** (Pilot P1 `frmListSales` + Pilot P2 `frmOpeningStock` من أصل 34 تغيير UI) · المتبقي **41** (32 تغيير UI + 9 عقد) · بقايا **0** (§10).
- **الملفات:** `docs/TASKS/TASK-079-grid-id-manifest.md` (الأعداد + §4/§5/§6 + §10 الجديد + هذا السجل) · `docs/TASKS/INDEX.md` (صفّا `TASK-079`).
- **البناء:** لم يتغيّر كود — البناء السابق يبقى **0 Error(s) / 91 Warning(s)** · **لم يُنفَّذ commit/push** (`RULE-N232`).
- **الحالة:** P0 ✅ مكتمل · P1/P2 ✅ مبنيان بانتظار اختبار المالك · P3 ⬜ لم يبدأ (الموجات المقترحة W1/W2 في §10 بند 5).
- **على الجولة القادمة:** اختبار المالك اليدوي للـPilot ثم شهادته (`RULE-N184`) ثم بدء موجات P3 (≤ 4 وكلاء لكل موجة) — والعقد الـ9 تُعزل لموافقة مستقلة (`RULE-N177`).

### جولة 4 — 2026-12-23

- **الرفع إلى `origin/master` (نطاق `16fc171..6e0c78f` — 3 كومِتات مستقلة `RULE-N233`):** `afd5c4c` `docs: adopt database ID display law for DataGridViews (RULE-N254 · TASK-079)` — 14 ملفاً وفق بيان الرفع (`AGENTS.md` §2.51 + `RULE-N254` + §2.21 بند 33 + §4 FORBIDDEN · ملفات الوكلاء الأربعة · `docs/prompts/ROLE-PROMPTS.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/UI-UX-TEST-MATRIX.md` · `docs/GOVERNANCE/PROJECT-STANDARDS.md` P-20 · `docs/CHANGELOG.md` · سجلا `TASK-079` · `docs/TASKS/INDEX.md`) · `bf67841` `fix(sales,inventory): show database ID columns in grid views (RULE-N254 · TASK-079)` (`frmListSales.Designer.cs` · `frmListSales.cs` · `frmOpeningStock.cs`) · `6e0c78f` `style(inventory): unify adjustment line-entry row with sales entry layout` (`frmAddUpdateInventoryAdjustment.Designer.cs` — مهمة سابقة أُنجزت ووافق المالك على رفعها).
- **ملاحظة دقة (`RULE-N196`):** بيان الرفع ذكر **14** ملفاً والقائمة المسرودة **13** بنداً — يُحسم بـ`git show --stat afd5c4c` (لم يُشغَّل أي أمر من EMP-008).
- **الحالة:** `origin/master` = `6e0c78f` · المحلي = `origin/master` · البناء **0 Error(s) / 91 Warning(s)** · المهمة تبقى **`in-progress`** — P1/P2 مرفوعان بانتظار اختبار المالك اليدوي · **P3 التعميم لم يبدأ** (32 شبكة UI + 9 عقود).
- **تعايش الشجرة المتبقي (`RULE-N252`):** **3 ملفات قديمة** غير مرفوعة ولم تكن من عمل `TASK-079` — `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` — بانتظار قرار المالك (و`frmAddUpdateInventoryAdjustment.Designer.cs` خرج منها برفعه في `6e0c78f`).
- **على الجولة القادمة:** اختبار المالك اليدوي للـPilot ثم قراره ببدء موجات P3.

### جولة 5 — 2026-12-23

- **ما جرى:** **اكتمال موجات الـUI الأربع (W1–W4)** بعد الشريحتين التجريبيتين P1/P2 — كلها مرفوعة على `origin/master`:
  - **W1 — `b5dc7d8`** — *14 ملفاً*: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmProductSelection/dgvUnits` · `frmListSupplierPayments` · `frmListCashBoxTransactions` — البناء **0 Error(s) / 91 Warning(s)**.
  - **W2 — `8fe50f1`** — `InvoiceLineItem.LineId` + `frmAddUpdateSalesInvoice` (إزالة «#» ⇒ «رقم السطر» = `LineId`) · `frmPOS` («رقم الصنف» = `ProductId` بدل «م»/`LineNo`) · `frmInventoryFifo` («الرقم» = `batch.Id` بدل `LayerNo`) · `frmAddUpdateInventoryAdjustment` («رقم السطر» = `LineId`) · `frmCustomerStatement` («الرقم» = `Id` المستند الأصلي) — البناء **0 Error(s) / 91 Warning(s)**.
  - **W3 — `59c8f86`** — `frmAddUpdatePurchaseInvoice` («رقم السطر» = `LineId` + «رقم الصنف» = `ProductId`) + **12 تقريراً** (مبيعات/مشتريات/مخزون) تُظهر أعمدة مفاتيح قاعدة البيانات — البناء **0 Error(s) / 91 Warning(s)**.
  - **W4 — `299ca95`** — بيت واحد `Helpers/ReportUiStandardizer.ShowKeyColumn` (`RULE-N169`…`RULE-N172`) + توحيد **16 تقريراً** على استدعائه + آخر 4 تقارير (`frmInventoryReport` · `frmExpiredProductsReport` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport`) — البناء **0 Error(s) / 91 Warning(s)**.
- **التحقق:** `grep "RowIndex + 1|colRowNum|colLineNo|LayerNo|LineNo|RowNum"` في `Screens/**/*.cs` = **0 مخالفة** (المتبقي: `row.RowNumber()` في شاشتي استيراد Excel المعفيتين + تعليق واحد في `frmAddUpdateSalesInvoice.Designer.cs`) · `ShowKeyColumn` مستدعاة في **16 تقريراً** (§6).
- **الأعداد المحدَّثة:** `المُكتشَف 67 = داخل 62 (53 مطابق/منجز = 19 أصلي + 34 UI) + 9 عقود ⛔` · معفى **5** ➖ · مُنجَز **53** · متبقٍ **9** (عقود DTO/استعلام فقط — تتطلب قرار/موافقة مالك مستقلة `RULE-N177`) · بقايا **0** (§الأعداد).
- **تصحيح ملاحظة §10.3 (كما رصده وكيل W3):** `StockReportDto` **لا يوجد فيه** `WarehouseId`، بينما **`StockBalanceReportDto` فيه `WarehouseId`**.
- **ملاحظة شجرية (`RULE-N252`):** **7 ملفات** مصمّمات/resx في الشجرة ليست من تعديلات هذه المهمة (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs`) — لم تُلمس في كومِتات `TASK-079` (§8 B3).
- **الحالة:** **`awaiting-owner`** — 53/62 مطابق/منجز · 9 عقود بانتظار موافقة مالك (`RULE-N177`) · مرفوع على `origin/master` حتى `299ca95` · البناء **0 Errors / 91 Warning(s)**.
- **الملفات:** `docs/TASKS/TASK-079-grid-id-manifest.md` (الأعداد + §2/§3/§4/§5/§6/§8 + §10.6 الجديد + هذا السجل) · `docs/TASKS/TASK-079-grid-database-id-display.md` · `docs/TASKS/INDEX.md`.
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 6 — 2026-12-23

- **ما جرى:** **المراجعة المستقلة (`code-reviewer`) على الشريحة حتى `299ca95` أُغلقت** — الحكم **«مقبول مع ملاحظات» — 0 Blocker · 2 Major · 5 Minor** (نصّها الكامل في تقرير المراجعة) · `ShowKeyColumn` مستدعاة **18 مرة في 16 تقريراً** وأسماء المفاتيح كلها موجودة بالـDTO · **Security Pass غير مُشغَّل** (لا مساس بالأمن) (§7).
- **الملاحظات المغلقة — في الكومِت `820b55e` (مرفوع على `origin/master`):**
  1. **Major (2):** إزالة إسناد `LineId = item.Id` في مسارَي «مرتجع جديد من فاتورة مختارة» (شاشتا البيع والشراء) — كان يُظهر معرّف بند الفاتورة الأصلية في «رقم السطر» — مع إبقاء `_sourceLines`/`_sourcePurchaseLines`.
  2. **Minor:** `rowIndex + 1` في عنوان محرر فاتورة البيع ⇒ `LineId` عند وجوده أو بلا رقم · `Serilog.Log.Warning` في `ShowKeyColumn` عند غياب العمود · إزالة `"WarehouseId"` الميت من مخفيات `frmInventoryReport`.
- **الملاحظات المؤجَّلة/للمالك (4):** (1) ترتيب عمودَي «رقم السطر/رقم الصنف» في `frmAddUpdateSalesInvoice.Designer.cs` — أُبقي الترتيب القائم حفاظاً على عمود الحذف والباركود ويحتاج قرار مالك · (2) تكرار عمودَي «الرقم» و«رقم الفاتورة» في `frmSalesReport`/`frmPurchasesReport` — قرار مالك · (3) `DispatchPriority` في FIFO بقي حقل عمل (أولوية صرف لا معرّف) · (4) أرقام ترتيبية في رسائل تحقق شاشتَي الفاتورة (ليست معرّف عرض — شريحة مستقلة إن رغب المالك).
- **البناء:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` من مجلد `SalesSystem` تحت المسار الرسمي ⇒ **0 Error(s) / 91 Warning(s)**.
- **الأعداد كما هي (لا تغيير):** `المُكتشَف 67 = داخل 62 + معفى 5` · `داخل 62 = 53 مطابق/منجز + 9 عقود ⛔` · بقايا **0**.
- **الملفات:** `docs/TASKS/TASK-079-grid-id-manifest.md` (الرأس + §3/§4/§6/§7/§8 + هذا السجل) · `docs/TASKS/TASK-079-grid-database-id-display.md` · `docs/TASKS/INDEX.md` — **ولا ملف خارج `docs/TASKS/**`**.
- **الحالة:** **`awaiting-owner`** — **المراجعة أُغلقت (`0B/0M` مفتوح)** · الكومِت `820b55e` · **53/62** · 9 عقود بانتظار موافقة المالك (`RULE-N177`) · البناء **0 Error(s) / 91 Warning(s)**.
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 7 — 2026-12-27 (موجة `FU` — FU7/FU8 · إغلاق فجوة العقود)

- **ما جرى:** إعادة جرد مقيسة (2026-12-27) لشبكات `DataGridView`: **68 شبكة في 61 شاشة** (كان 67 في 61 — الشبكة الزائدة: `frmCRUDCustomerReceiptsMaster/dgvAllocations` — مطابقة أصلاً `colAllocId`).
- **الأعداد النهائية:** `المُكتشَف 68 = داخل 59 + معفى 9` · `داخل 59 = مطابق/مُصلَح 59 + متبقٍ 0` · `بقايا 0`.
  - مطابق 54 (53 مطابق/منجز سابقًا + 1 الشبكة الزائدة).
  - **مُصلَح FU7 (3):** `frmCashBoxSummaryReport` · `frmDailyClosureReport` — عمود «الرقم» = `CashBoxId` عبر `ShowKeyColumn` · `frmAddUpdateSalesInvoice/dgvItems` — «رقم الصنف» أولًا (مُنقّل).
  - **مُصلَح FU8 (2):** `frmAccountStatementReport` — «رقم المرجع» = `ReferenceId` · `frmAgingReport` — «رقم الطرف» = `PartyId`.
  - **معفى 9:** 5 «لا كيان قاعدة بيانات» + **4 «تجميع بلا كيان»** (`frmDailySalesReport` — التاريخ · `frmIncomeStatementReport` — التصنيف · `frmCashFlowReport` — التصنيف · `frmCustomerStatement/dgvAging` — شريحة الأعمار) — **قرار المالك/المدير 2026-12-27**.
- **إغلاق فجوة العقود الـ9 (كانت §10.3):** **3 بـG7** (`frmReturnsReport` · `frmProductMovementReport` · `frmDetailedStockLedgerReport`) · **2 بـFU8** (`frmAccountStatementReport` · `frmAgingReport`) · **4 صارت معفاة** ⇒ **متبقٍ 0**.
- **تصحيح دقة (`RULE-N196`):** بيان الموجة ذكر «6 فجوات أُغلقت» — والمقيس من القائمة: **5 مُصلَحة** (3 G7 + 2 FU8) + **4 صارت معفاة** = **9** ⇒ `متبقٍ 0`.
- **التحقق (مقيس 2026-12-27):** `grep "RowNumber\(\)|RowIndex \+ 1"` في `Screens/**/*.cs` ⇒ 0 `RowIndex + 1` · 10 مواضع `RowNumber()` في `frmImportOpeningStockExcel.cs` (4) و`frmImportProductsExcel.cs` (6) المعفيتين فقط · `ShowKeyColumn` مستدعاة **29 مرة في 23 تقريرًا**.
- **البناء والاختبار:** بناء كامل بعد FU8 ⇒ **0 Error(s) / 103 Warning(s)** · الاختبارات الآلية **116/116** · اختبار المالك اليدوي **لم يُنفَّذ بعد** · **لا رفع (`no push`)**.
- **الملفات:** `docs/TASKS/TASK-079-grid-id-manifest.md` (هذا التحديث — الرأس + §الأعداد + هذا السجل + §11) · `docs/QUALITY/ROUND-2026-12-27-FU.md` (جديد — مرجع جولة التوثيق) · `docs/QUALITY/WORKFLOW-ISSUES.md` (`WF-007` · `WF-008`) — **ولا ملف خارج ذلك**.
- **لا اختبارات آلية جديدة:** 116/116 هي الاختبارات القائمة (AGENTS.md §2.31).

---

## 10. جرد P0 الكامل (مقيس 2026-12-23)

> **📜 تاريخي (الجولات 1–6 — 2026-12-23):** أرقام هذا القسم (`67 شبكة` · `67 = 62 داخل + 5 معفى` · `9 عقود ⛔`) صحيحة لتاريخها فقط — **الحالة الحالية (جولة 7 — 2026-12-27): `68 = 59 داخل + 9 معفى` · `متبقٍ 0` — انظر §11**. و`§10.3` (العقود الـ9) **أُغلقت كلها**: 3 بـG7 · 2 بـFU8 · 4 صارت معفاة.

> **المصدر:** فحص قراءة الكود لكل شبكات `DataGridView` — **61 شاشة · 67 شبكة** · **المطابقة:** `67 = 62 داخل + 5 معفى` · `داخل 62 = 19 مطابق + 34 تغيير UI + 9 يحتاج عقد/DTO` · **بعد موجات W1–W4 (جولة 5):** `المنجَز 53 (19 أصلي + 34 UI) + المتبقي 9 (عقود فقط)` · **بقايا 0**.

### 10.1 ✅ مطابق (19 شبكة — 17 غير تقريرية + 2 تقرير)

| # | الشاشة / الشبكة | ملاحظة |
|---|---|---|
| 1 | `frmCRUDWarehouseMaster/dgvWarehouses` | مطابق |
| 2 | `frmCRUDUnitMaster/dgvUnits` | مطابق |
| 3 | `frmCRUDUserMaster/dgvUsers` | مطابق |
| 4 | `frmCRUDCSupplierMaster/dgvSuppliers` | مطابق |
| 5 | `frmCRUDCustomerMaster/dgvCustomers` | مطابق |
| 6 | `frmCRUDCProductMaster/dgvProducts` | مطابق |
| 7 | `frmCRUDCProductUnitMaster/dgvUnits` | مطابق |
| 8 | `frmCRUDCategoryMaster/dgvCategories` | مطابق |
| 9 | `frmCRUDCashBoxMaster/dgvCashBoxes` | مطابق |
| 10 | `frmProductSelection/dgvProducts` | مطابق |
| 11 | `frmCustomerSelection/dgvCustomers` | مطابق |
| 12 | `frmSupplierSelection/dgvSuppliers` | مطابق |
| 13 | `frmListSales/dgvSales` | **P1 منفَّذ** |
| 14 | `frmOpeningStock/dgvLines` | **P2 منفَّذ** |
| 15 | `frmListInventoryTransactions/dgvTransactions` | مطابق |
| 16 | `frmListInventoryBatches/dgvBatches` | مطابق |
| 17 | `frmListInventoryAdjustments/dgvAdjustments` | مطابق |
| 18 | `frmDailyClosureReport/dgvReport` | يعرض `CashBoxId` تلقائياً — توصية عنوان عربي «الرقم» |
| 19 | `frmCashBoxSummaryReport/dgvReport` | مثلها (يعرض `CashBoxId` تلقائياً) |

### 10.2 🔧 يحتاج تغيير واجهة فقط (34 شبكة — بيانات الـ`Id` متاحة أصلاً) — ✅ مُنجَزة كلها بموجات W1–W4 (انظر §10.6)

| # | الشاشة / الشبكة | العمل المطلوب |
|---|---|---|
| 1 | `frmCRUDCExpensesMaster/dgvMain` | إظهار `colId` المخفي أولاً بعنوان «الرقم» |
| 2 | `frmCRUDCustomerReceiptsMaster/dgvMain` | إضافة «الرقم» = `receipt.Id` |
| 3 | `frmProductSelection/dgvUnits` | إظهار `colUnitId` المخفي «الرقم» (`ProductUnit.Id`) |
| 4 | `frmAddUpdateSalesInvoice/dgvItems` | **إزالة `colRowNum` «#» (`e.RowIndex + 1`)** واستبداله بـ«رقم السطر» = `LineId` عند وجوده مع إبقاء «رقم الصنف» = `ProductId` |
| 5 | `frmSalesInvoiceSelection/dgvInvoices` | إظهار `colInvId` المخفي «الرقم» |
| 6 | `frmSalesInvoiceSelection/dgvLines` | إضافة «رقم السطر» = `line.Id` + «رقم الصنف» = `line.ProductId` |
| 7 | `frmListPurchases/dgvPurchases` | إضافة «الرقم» = `inv.Id` |
| 8 | `frmAddUpdatePurchaseInvoice/dgvItems` | إضافة «رقم الصنف» = `ProductId` + «رقم السطر» = `LineId` عند وجوده (`_sourcePurchaseLines`) |
| 9 | `frmPurchaseInvoiceSelection/dgvInvoices` | إظهار `colInvId` «الرقم» |
| 10 | `frmPurchaseInvoiceSelection/dgvLines` | إضافة «رقم السطر» = `line.Id` + «رقم الصنف» = `line.ProductId` |
| 11 | `frmListReturns/dgvSales` | «الرقم» = `r.Id` |
| 12 | `frmListReturns/dgvPurchases` | «الرقم» = `r.Id` |
| 13 | `frmPOS/dgvCart` | **إزالة `colLineNo` «م» (`LineNo`)** واستبداله بـ«رقم الصنف» = `ProductId` |
| 14 | `frmInventoryFifo/dgvLayers` | **إزالة `LayerNo`** واستبداله بـ«الرقم» = `batch.Id` |
| 15 | `frmAddUpdateInventoryAdjustment/dgvLines` | إضافة «رقم السطر» = `LineId` (و«رقم الصنف» = `ProductId` غير موجود بالعقد — انظر بند العقد أدناه) |
| 16 | `frmListCashBoxTransactions/dgvTransactions` | «الرقم» = `DocId` |
| 17 | `frmListSupplierPayments/dgvSupplierPayments` | «الرقم» = `Id` |
| 18 | `frmCustomerStatement/dgvStatement` | إضافة `Id` إلى `StatementMovement` المحلي من المصادر (`inv.Id`/`ret.Id`/`receipt.Id`) وعرض «الرقم» (صف الرصيد الافتتاحي بلا `Id`) |
| 19 | `frmSalesReport` (تقرير) | إظهار `Id` |
| 20 | `frmSalesByProductReport` (تقرير) | `ProductId` |
| 21 | `frmSalesByCustomerReport` (تقرير) | `CustomerId` |
| 22 | `frmSalesByCategoryReport` (تقرير) | `CategoryId` |
| 23 | `frmProfitByCustomerReport` (تقرير) | `CustomerId` |
| 24 | `frmProductProfitabilityReport` (تقرير) | `ProductId` |
| 25 | `frmPurchasesReport` (تقرير) | `Id` |
| 26 | `frmPurchasesBySupplierReport` (تقرير) | `SupplierId` |
| 27 | `frmPurchasesByProductReport` (تقرير) | `ProductId` |
| 28 | `frmWarehouseMovementReport` (تقرير) | `ProductId` + `ReferenceId` |
| 29 | `frmStockBalanceReport` (تقرير) | `ProductId` + `WarehouseId` مع إبقاء `IsLowStock` مخفياً |
| 30 | `frmLowStockReport` (تقرير) | `ProductId` |
| 31 | `frmInventoryReport` (تقرير) | `ProductId` |
| 32 | `frmExpiredProductsReport` (تقرير) | `ProductId` |
| 33 | `frmCustomerBalanceReport` (تقرير) | `Id` |
| 34 | `frmSupplierBalanceReport` (تقرير) | `SupplierId` |

### 10.3 ⛔ يحتاج عقد/DTO — خارج UI (`RULE-N177`) (9 شبكات)

| # | الشاشة / الشبكة | الناقص في العقد |
|---|---|---|
| 1 | `frmReturnsReport` | `ReturnsReportDto` بلا `Id` |
| 2 | `frmDailySalesReport` | `DailySalesSummaryDto` بلا `Id` |
| 3 | `frmProductMovementReport` | `ProductMovementReportDto` بلا `Id` |
| 4 | `frmDetailedStockLedgerReport` | `DetailedStockLedgerDto` بلا `Id` |
| 5 | `frmAgingReport` | `AgingReportDto` بلا `Id` |
| 6 | `frmIncomeStatementReport` | `IncomeStatementDto` بلا `Id` |
| 7 | `frmCashFlowReport` | قائمة مجهولة `{Category, Amount}` |
| 8 | `frmAccountStatementReport` | `AccountStatementDto` بلا `Id` |
| 9 | `frmCustomerStatement/dgvAging` | تجميع أعمار محلي بلا `Id` |

**نواقص عقد جزئية (لا تمنع الإكمال):** `InventoryAdjustmentLineDto` بلا `ProductId` (فقط `ProductUnitId`) ⇒ «رقم الصنف» في `frmAddUpdateInventoryAdjustment` يتطلب إضافة `ProductId` للعقد/الاستعلام · `InvoiceLineItem` بلا `Id` (`LineId` متاح من السطور المحمَّلة فقط — وأُضيف `LineId` في W2) · **تصحيح (جولة 5 — كما رصده وكيل W3):** `StockReportDto` **لا يوجد فيه** `WarehouseId`، بينما **`StockBalanceReportDto` فيه `WarehouseId`** (فيُعرض بجانب `ProductId` ويبقى `IsLowStock` مخفياً).

### 10.4 ➖ معفى بسبب موثّق (`RULE-N254`) (5 شبكات)

| # | الشاشة / الشبكة | سبب الإعفاء |
|---|---|---|
| 1 | `frmChangeSystemColorsSettings/dgvColors` | تعريفات ألوان — لا كيان قاعدة بيانات |
| 2 | `frmChangeSystemColorsSettings/dgvPreview` | معاينة ألوان — لا كيان قاعدة بيانات |
| 3 | `frmBackup/dgvBackups` | ملفات نسخ احتياطي — لا كيان قاعدة بيانات |
| 4 | `frmImportProductsExcel/dgvPreview` | رقم صف مصدر Excel |
| 5 | `frmImportOpeningStockExcel/dgvPreview` | رقم صف مصدر Excel |

### 10.5 الموجات المقترحة (P3) — بعد شهادة المالك للـPilot — ✅ نُفِّذت في جولة 5 (انظر §10.6)

| الموجة | النطاق | ملاحظة |
|---|---|---|
| W1/W2 (أ) | الماسترات والمنتقيات: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmProductSelection/dgvUnits` | إصلاحات UI متبقية — ≤ 4 وكلاء لكل موجة |
| (ب) | قوائم الفواتير والمنتقيات: `frmListPurchases` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmListReturns` | كما أعلاه |
| (ج) | شبكات السطور والـPOS: `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmPOS` · `frmInventoryFifo` · `frmAddUpdateInventoryAdjustment` | كما أعلاه |
| (د) | القوائم المالية/المخزون: `frmListCashBoxTransactions` · `frmListSupplierPayments` · `frmCustomerStatement` | كما أعلاه |
| (هـ) | التقارير (16 تقريراً) | على موجات ≤ 4 وكلاء |
| (و) | العقد الـ9 | بعد موافقة/إصلاح مستقل بقفل الباك-إند (`RULE-N177`) |

### 10.6 الموجات المنفَّذة — W1–W4 (جولة 5 · 2026-12-23)

| الموجة | الكومِت | النطاق | البناء |
|---|---|---|---|
| **W1** | `b5dc7d8` | 14 ملفاً: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmProductSelection/dgvUnits` · `frmListSupplierPayments` · `frmListCashBoxTransactions` | **0 Error(s) / 91 Warning(s)** |
| **W2** | `8fe50f1` | `InvoiceLineItem.LineId` + `frmAddUpdateSalesInvoice` (إزالة «#» ⇒ «رقم السطر» = `LineId`) · `frmPOS` («رقم الصنف» = `ProductId` بدل «م»/`LineNo`) · `frmInventoryFifo` («الرقم» = `batch.Id` بدل `LayerNo`) · `frmAddUpdateInventoryAdjustment` («رقم السطر» = `LineId`) · `frmCustomerStatement` («الرقم» = `Id` المستند الأصلي) | **0 Error(s) / 91 Warning(s)** |
| **W3** | `59c8f86` | `frmAddUpdatePurchaseInvoice` («رقم السطر» = `LineId` + «رقم الصنف» = `ProductId`) + **12 تقريراً** (مبيعات/مشتريات/مخزون) تُظهر أعمدة مفاتيح قاعدة البيانات | **0 Error(s) / 91 Warning(s)** |
| **W4** | `299ca95` | بيت واحد `Helpers/ReportUiStandardizer.ShowKeyColumn` (`RULE-N169`…`RULE-N172`) + توحيد **16 تقريراً** على استدعائه + آخر 4 تقارير (`frmInventoryReport` · `frmExpiredProductsReport` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport`) | **0 Error(s) / 91 Warning(s)** |

> **التحقق:** `grep "RowIndex + 1|colRowNum|colLineNo|LayerNo|LineNo|RowNum"` في `Screens/**/*.cs` = **0 مخالفة** — المتبقي فقط `row.RowNumber()` في شاشتي استيراد Excel المعفيتين + تعليق واحد في `frmAddUpdateSalesInvoice.Designer.cs` · و`ShowKeyColumn` مستدعاة في **16 تقريراً**.

> **المتبقي (9):** شبكات §10.3 وحدها (عقود DTO/استعلام) — تتطلب قرار/موافقة مالك مستقلة (`RULE-N177`).

> **ملاحظة شجرية (`RULE-N252`):** 7 ملفات مصمّمات/resx في الشجرة ليست من تعديلات هذه المهمة (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs`) — لم تُلمس في كومِتات `TASK-079`.

---

## 11. جولة 7 — جرد مطبَّق بعد موجة FU (2026-12-27)

> **المصدر:** إعادة جرد مقيسة 2026-12-27 بعد موجة `FU` (FU7/FU8 + G7) — مرجع الجولة: `docs/QUALITY/ROUND-2026-12-27-FU.md` (§3 جرد `FU7`/`FU8` + §6 ملحق جولة 7).

### 11.1 الأعداد النهائية — المطابقة (`RULE-N201`)

| البند | القيمة |
|---|---|
| **الشبكات / الشاشات** | **68 شبكة في 61 شاشة** (كان 67 في 61 — الشبكة الزائدة: `frmCRUDCustomerReceiptsMaster/dgvAllocations` — مطابقة أصلاً `colAllocId`) |
| **المطابقة** | `68 = داخل 59 + معفى 9` |
| **داخل 59** | `54 مطابق + 5 مُصلَح (3 FU7 · 2 FU8) + 0 متبقٍ` |
| **فجوة العقود** | **0** (كانت 9 — §10.3) |
| **بقايا** | **0** |

**الأعداد الثلاثة:**

```text
المُكتشَف 68 = داخل 59 + معفى 9
داخل 59 = 54 مطابق + 5 مُصلَح (3 FU7 · 2 FU8) + 0 متبقٍ
فجوة العقود = 0 · بقايا = 0
```

### 11.2 المُصلَح (5 شبكات)

| # | الشبكة | المُصلَح | الموجة |
|---|---|---|---|
| 1 | `frmCashBoxSummaryReport/dgvReport` | عمود «الرقم» = `CashBoxId` عبر `ShowKeyColumn` | FU7 |
| 2 | `frmDailyClosureReport/dgvReport` | عمود «الرقم» = `CashBoxId` عبر `ShowKeyColumn` | FU7 |
| 3 | `frmAddUpdateSalesInvoice/dgvItems` | «رقم الصنف» = `ProductId` **مُنقّل إلى أول عمود** (زر الحذف بجواره) | FU7 |
| 4 | `frmAccountStatementReport` | «رقم المرجع» = `ReferenceId` | FU8 |
| 5 | `frmAgingReport` | «رقم الطرف» = `PartyId` | FU8 |

### 11.3 المعفى بسبب موثّق (9 شبكات)

**أ) 5 «لا كيان قاعدة بيانات»** (§10.4 القائم):

| # | الشبكة | سبب الإعفاء |
|---|---|---|
| 1 | `frmChangeSystemColorsSettings/dgvColors` | ألوان النظام — `SystemSettings` (مفتاح/قيمة) |
| 2 | `frmChangeSystemColorsSettings/dgvPreview` | معاينة ألوان — لا كيان قاعدة بيانات |
| 3 | `frmBackup/dgvBackups` | النسخ الاحتياطي — ملفات `.bak` |
| 4 | `frmImportProductsExcel/dgvPreview` | معاينة Excel — صفوف ملف |
| 5 | `frmImportOpeningStockExcel/dgvPreview` | معاينة Excel — صفوف ملف |

**ب) 4 «تجميع بلا كيان»** — قرار المالك/المدير 2026-12-27 (الهوية الطبيعية = التاريخ/التصنيف/الفترة لا `Id`):

| # | الشبكة | سبب الإعفاء (التجميع/الهوية الطبيعية) |
|---|---|---|
| 1 | `frmDailySalesReport` | التجميع بالتاريخ |
| 2 | `frmIncomeStatementReport` | التجميع بالتصنيف |
| 3 | `frmCashFlowReport` | التجميع بالتصنيف |
| 4 | `frmCustomerStatement/dgvAging` | شريحة الأعمار (تجميع) |

### 11.4 إغلاق فجوة العقود الـ9 (كانت §10.3)

| # | كان في §10.3 | المصير | الأداة |
|---|---|---|---|
| 1 | `frmReturnsReport` | ✅ أُغلقت | G7 |
| 2 | `frmProductMovementReport` | ✅ أُغلقت | G7 |
| 3 | `frmDetailedStockLedgerReport` | ✅ أُغلقت | G7 |
| 4 | `frmAccountStatementReport` | ✅ أُغلقت | FU8 |
| 5 | `frmAgingReport` | ✅ أُغلقت | FU8 |
| 6 | `frmDailySalesReport` | ➖ صارت معفاة (تجميع بالتاريخ) | قرار المالك/المدير 2026-12-27 |
| 7 | `frmIncomeStatementReport` | ➖ صارت معفاة (تجميع بالتصنيف) | قرار المالك/المدير 2026-12-27 |
| 8 | `frmCashFlowReport` | ➖ صارت معفاة (تجميع بالتصنيف) | قرار المالك/المدير 2026-12-27 |
| 9 | `frmCustomerStatement/dgvAging` | ➖ صارت معفاة (شريحة الأعمار) | قرار المالك/المدير 2026-12-27 |

**المحصلة:** `3 (G7) + 2 (FU8) = 5 مُصلَحة` + `4 صارت معفاة` = **9** ⇒ **`متبقٍ 0`**.

> **تصحيح (`RULE-N196`):** أي عبارة تقول «**6 فجوات أُغلقت**» غير دقيقة — المقيس من القائمة: **5 مُصلَحة** (3 G7 · 2 FU8) + **4 صارت معفاة** = 9 ⇒ 0 متبقٍ.

### 11.5 التحقق والبناء

| ما قِيس | القيمة |
|---|---|
| `grep "RowNumber\(\)\|RowIndex \+ 1"` في `Screens/**/*.cs` | **0** `RowIndex + 1` · **10** مواضع `RowNumber()` في معاينتَي Excel المعفيتين فقط (`frmImportOpeningStockExcel.cs` 4 · `frmImportProductsExcel.cs` 6) |
| `ShowKeyColumn` | **29 استدعاءً في 23 تقريرًا** |
| البناء بعد FU8 | **0 Error(s) / 103 Warning(s)** (بناء كامل) |
| الاختبارات الآلية | **116/116** (القائمة — لا اختبار جديد لهذه المهمة) |
| اختبار المالك اليدوي | **لم يُنفَّذ بعد** |
| الرفع | **لا رفع (`no push`)** — كومِتات `FU` محلية · آخر مرفوع على `origin/master` = `820b55e` |

> **لا اختبارات آلية جديدة:** لم يُكتب أي اختبار آلي في `TASK-079` — الاختبار مسؤولية المالك (AGENTS.md §2.31).
