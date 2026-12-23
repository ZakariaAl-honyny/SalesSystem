# TASK-079 — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView — تتبع الوكلاء والتقدّم

| الحقل | القيمة |
|---|---|
| `المهمة` | `TASK-079` — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView وإزالة الترقيم الوهمي (`docs/TASKS/TASK-079-grid-database-id-display.md`) |
| `ملف التتبع` | `TASK-079-grid-id-manifest.md` (واحد لهذه المهمة وحدها — يُغلق ثم يُؤرشف في `docs/TASKS/ARCHIVE/` ولا يُحذف) |
| `التاريخ` | `2026-12-23` |
| `الحجم / النوع` | `L` · تعديل شامل لواجهة Desktop (`*.Designer.cs` + `*.cs`) — بلا باك-إند ولا هيكل |
| `المرحلة` | `—` (UI فقط — لا Stage A/B) |
| `المالك` | `orchestrator` (EMP-001) · الكاتب: EMP-008 (منسق المهام) |
| `الحالة` | قيد التنفيذ — **P0 الجرد مكتمل (مقيس 2026-12-23: 61 شاشة · 67 شبكة — انظر §10)** · P1/P2 **مرفوعان (`bf67841`) بانتظار اختبار المالك اليدوي** (بوابة `RULE-N184`) · P3 لم يبدأ (32 تغيير UI + 9 عقد) · ✅ الكومِتات مرفوعة: `afd5c4c` · `bf67841` · `6e0c78f` — `origin/master` = `6e0c78f` (جولة 4) |

## الأعداد

| المُكتشَف | داخل | معفى | مُنجَز | متبقٍ | بقايا |
|---|---|---|---|---|---|
| **67** | **62** (19 مطابق + 34 يحتاج تغيير UI + 9 يحتاج عقد/DTO) | **5** | **2** (Pilot P1/P2 من أصل 34 تغيير UI) | **41** (32 تغيير UI + 9 عقد) | **0** |

> **قيد الجرد (P0 — مكتمل 2026-12-23):** الأعداد أعلاه **مقيسة** من فحص قراءة الكود (61 شاشة · 67 شبكة `DataGridView`) وتُقرأ بمطابقة `RULE-N201`: `المُكتشَف (67) = داخل (62) + معفى (5)` · `داخل (62) = مطابق (19) + مُنجَز (2) + متبقٍ (41: 32 تغيير UI + 9 عقد)` — التفصيل الكامل في §10. (كانت الأعداد المؤقتة 0 قبل P0.)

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
- ملفات ذات تعديلات غير مرفوعة لمهام أخرى (تُعزل — `RULE-N252`): `frmAddUpdateInventoryAdjustment.Designer.cs` (جزئياً) · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs/.resx`.
- `AGENTS.md` · `.opencode/**` · `opencode.json` · كود منتج خارج قائمة P0 · قاعدة البيانات/الترحيلات (`RULE-N198` · `RULE-N216`).
- اختبارات آلية / `dotnet test` / `dotnet run` (`RULE-N115` · `RULE-N117`).

## 3. لوحة الوكلاء

| # | الوكيل | الملفات المسندة | الحالة | الدليل | بدأ | انتهى |
|---|---|---|---|---|---|---|
| W0 | `EMP-008` | السجلات + الجرد P0 | ✅ | الجرد مكتمل — 61 شاشة · 67 شبكة · المطابقة 67 = 19 + 34 + 9 + 5 · منجز 2 · متبقٍ 41 · بقايا 0 (§10) | 2026-12-23 | 2026-12-23 |
| W1 | فريق التنفيذ (Pilot P1) | `frmListSales.Designer.cs` + `frmListSales.cs` — عمود «الرقم» = `inv.Id` أول اليمين | ✅ | بناء **0 Error(s) / 91 Warning(s)** (§6) — ⏳ بانتظار اختبار المالك | 2026-12-23 | 2026-12-23 |
| W2 | فريق التنفيذ (Pilot P2) | `frmOpeningStock.cs` — إزالة عمود «م» الوهمي + «رقم الصنف» = `ProductId` | ✅ | بناء **0 Error(s) / 91 Warning(s)** (§6) — ⏳ بانتظار اختبار المالك | 2026-12-23 | 2026-12-23 |
| W3 | <بعد الجرد> | <شاشة/شاشتان> | ⬜ | — | | |

> الحالات: ⬜ لم يبدأ · 🔄 يعمل · ✅ أُنجز ودليله مسجَّل · ⛔ متوقف (العائق في §8)

## 4. جرد الملفات

| # | الملف | القرار | الحالة | الدليل | الكومِت |
|---|---|---|---|---|---|
| 1 | **جرد P0 الكامل — 61 شاشة · 67 شبكة** (القوائم المغلقة في §10) | داخل (62) + معفى (5) | 🔄 | 19 مطابق · 34 تغيير UI (منها 2 مُنجَزان: P1/P2) · 9 عقد · 5 معفى — بناء 0 Errors / 91 Warning(s) | — (لم يُنفَّذ commit — `RULE-N232`) |
| 2 | `frmChangeSystemColorsSettings` | معفى — لا كيان قاعدة بيانات | ⬛ | أمر المالك 2026-12-23 | — |
| 3 | `frmBackup` | معفى — لا كيان قاعدة بيانات | ⬛ | أمر المالك 2026-12-23 | — |
| 4 | `frmImportProductsExcel` · `frmImportOpeningStockExcel` | معفى — رقم صف مصدر Excel | ⬛ | أمر المالك 2026-12-23 | — |
| 5 | `frmListSales` (`frmListSales.Designer.cs` + `frmListSales.cs`) — **Pilot P1** | داخل | ✅ | أُضيف عمود «الرقم» = `inv.Id` أول اليمين · بناء 0 Error(s) / 91 Warning(s) · ⏳ اختبار المالك | — (لم يُنفَّذ commit — `RULE-N232`) |
| 6 | `frmOpeningStock` (`frmOpeningStock.cs`) — **Pilot P2** | داخل | ✅ | أُزيل عمود «م» الوهمي (`RowNum`/`colRowNum`/`rowNumber`) واستُبدل بأول عمود «رقم الصنف» = `ProductId` · بناء 0 Error(s) / 91 Warning(s) · ⏳ اختبار المالك | — (لم يُنفَّذ commit — `RULE-N232`) |
| 7 | **الكومِتات المرفوعة لـ`TASK-079`** (جولة 4 — 2026-12-23، نطاق `16fc171..6e0c78f`) | داخل | ✅ | `afd5c4c` (توثيق القاعدة `RULE-N254` — 14 ملفاً وفق بيان الرفع) · `bf67841` (`frmListSales.Designer.cs` + `frmListSales.cs` + `frmOpeningStock.cs`) · `6e0c78f` (`frmAddUpdateInventoryAdjustment.Designer.cs` — مهمة سابقة أُنجزت ووافق المالك على رفعها) | `origin/master` = `6e0c78f` · المحلي = `origin/master` |

## 5. العقود وأثر قاعدة البيانات

| العقد / الهيكل | التغيير | الموافقة |
|---|---|---|
| 9 شبكات تحتاج عقد/DTO (قائمة §10) | **لا تغيير في هذه المهمة** — نقص `Id` في `ReturnsReportDto` · `DailySalesSummaryDto` · `ProductMovementReportDto` · `DetailedStockLedgerDto` · `AgingReportDto` · `IncomeStatementDto` · قائمة `{Category, Amount}` · `AccountStatementDto` · تجميع أعمار محلي — **تُعزل كحالة مستقلة للمالك قبل أي مساس بالباك-إند** (`RULE-N177`) | 🔒 معلّقة بانتظار موافقة مالك مستقلة |
| نواقص عقد جزئية | `InventoryAdjustmentLineDto` بلا `ProductId` (فقط `ProductUnitId`) · `InvoiceLineItem` بلا `Id` (`LineId` متاح من السطور المحمَّلة فقط) · `StockReportDto` بلا `WarehouseId` (و`frmInventoryReport` يخفي `WarehouseId` بلا أثر) — لا تمنع إكمال شبكات UI | 🔒 تُعرض على المالك كشريحة مستقلة |

## 6. الأدلة

| ما قِيس | القيمة | الأمر | المخرج |
|---|---|---|---|
| جرد شبكات `DataGridView` (P0) | **61 شاشة · 67 شبكة** — مطابقة 67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى | فحص قراءة الكود (جرد P0 — 2026-12-23، §10) | مطابقة كاملة · المنجز 2 · المتبقي 41 (32 UI + 9 عقد) · بقايا 0 |
| البناء (P1 + P2 + التوثيق) | **0 Error(s) / 91 Warning(s)** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` (من مجلد `SalesSystem` تحت المسار الرسمي) | `0 Error(s) / 91 Warning(s)` |
| التوثيق وملفات الوكلاء (RULE-N254) | **8 ملفات** | — (تسجيل قاعدة §2.51 في 2026-12-23) | `AGENTS.md` (§2.51 + `RULE-N254` + §2.21 بند 33 + §4 FORBIDDEN) · `.opencode/agents/ui-agent.md` · `.opencode/agents/implement-agent.md` · `.opencode/agents/code-reviewer.md` · `.opencode/agents/orchestrator.md` · `docs/prompts/ROLE-PROMPTS.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/UI-UX-TEST-MATRIX.md` |
| الرفع (جولة 4 — 2026-12-23) | **3 كومِتات** على `origin/master` (نطاق `16fc171..6e0c78f`) | — (بيان الرفع؛ لم يُشغَّل أمر من EMP-008) | `afd5c4c` (`docs: adopt database ID display law…`, 14 ملفاً) · `bf67841` (`fix(sales,inventory): show database ID columns in grid views`) · `6e0c78f` (`style(inventory): unify adjustment line-entry row…`) — `origin/master` = `6e0c78f` |

## 7. المراجعة

| المراجع | الحكم | ملاحظات مغلقة | ملاحظات مؤجلة |
|---|---|---|---|
| `code-reviewer` | ⬜ | — | — |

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

---

## 10. جرد P0 الكامل (مقيس 2026-12-23)

> **المصدر:** فحص قراءة الكود لكل شبكات `DataGridView` — **61 شاشة · 67 شبكة** · **المطابقة:** `67 = 62 داخل + 5 معفى` · `داخل 62 = 19 مطابق + 34 يحتاج تغيير UI + 9 يحتاج عقد/DTO` · `المنجَز 2 (Pilot P1/P2) + المتبقي 41 (32 UI + 9 عقد)` · **بقايا 0**.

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

### 10.2 🔧 يحتاج تغيير واجهة فقط (34 شبكة — بيانات الـ`Id` متاحة أصلاً)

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

**نواقص عقد جزئية (لا تمنع الإكمال):** `InventoryAdjustmentLineDto` بلا `ProductId` (فقط `ProductUnitId`) ⇒ «رقم الصنف» في `frmAddUpdateInventoryAdjustment` يتطلب إضافة `ProductId` للعقد/الاستعلام · `InvoiceLineItem` بلا `Id` (`LineId` متاح من السطور المحمَّلة فقط) · `StockReportDto` بلا `WarehouseId` بينما `frmInventoryReport` يخفي `WarehouseId` بلا أثر.

### 10.4 ➖ معفى بسبب موثّق (`RULE-N254`) (5 شبكات)

| # | الشاشة / الشبكة | سبب الإعفاء |
|---|---|---|
| 1 | `frmChangeSystemColorsSettings/dgvColors` | تعريفات ألوان — لا كيان قاعدة بيانات |
| 2 | `frmChangeSystemColorsSettings/dgvPreview` | معاينة ألوان — لا كيان قاعدة بيانات |
| 3 | `frmBackup/dgvBackups` | ملفات نسخ احتياطي — لا كيان قاعدة بيانات |
| 4 | `frmImportProductsExcel/dgvPreview` | رقم صف مصدر Excel |
| 5 | `frmImportOpeningStockExcel/dgvPreview` | رقم صف مصدر Excel |

### 10.5 الموجات المقترحة (P3) — بعد شهادة المالك للـPilot

| الموجة | النطاق | ملاحظة |
|---|---|---|
| W1/W2 (أ) | الماسترات والمنتقيات: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmProductSelection/dgvUnits` | إصلاحات UI متبقية — ≤ 4 وكلاء لكل موجة |
| (ب) | قوائم الفواتير والمنتقيات: `frmListPurchases` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmListReturns` | كما أعلاه |
| (ج) | شبكات السطور والـPOS: `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmPOS` · `frmInventoryFifo` · `frmAddUpdateInventoryAdjustment` | كما أعلاه |
| (د) | القوائم المالية/المخزون: `frmListCashBoxTransactions` · `frmListSupplierPayments` · `frmCustomerStatement` | كما أعلاه |
| (هـ) | التقارير (16 تقريراً) | على موجات ≤ 4 وكلاء |
| (و) | العقد الـ9 | بعد موافقة/إصلاح مستقل بقفل الباك-إند (`RULE-N177`) |
