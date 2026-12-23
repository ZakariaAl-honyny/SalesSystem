# TASK-079 — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView وإزالة الترقيم الوهمي

| الحقل | القيمة |
|---|---|
| `ID` · `الحجم` · `المرحلة` | `TASK-079` · **L** · `—` (UI فقط — Desktop: `*.Designer.cs` + `*.cs`) |
| `الحالة` | **`awaiting-owner`** — 53/62 مطابق/منجز (19 مطابق أصلاً + 34 موجة UI W1–W4) · 9 عقود ⛔ بانتظار قرار/موافقة المالك (`RULE-N177`) · مرفوع على `origin/master` حتى `820b55e` · البناء **0 Error(s) / 91 Warning(s)** · **المراجعة المستقلة أُغلقت (جولة 6): 0 Blocker · 0 Major مفتوح** — 2 Major + 3 Minor أُغلقت في `820b55e` · ملاحظات مؤجَّلة للمالك (4) |
| `الوكيل المالك` · `التاريخ` | EMP-008 (منسق المهام — سجلات فقط) · فريق التنفيذ عبر EMP-001 (وكيل واحد لكل شاشة — `RULE-N156`) · `2026-12-23` |
| `أثر قاعدة البيانات` | **لا شيء** — ممنوع مسّ الهيكل (`RULE-N198`). وإن كشف الجرد أن الـDTO/الاستعلام لا يحمل `Id` ⇒ تُعزل الحالة وتُعرض على المالك كشريحة مستقلة قبل أي مساس بالباك-إند (`RULE-N177`) |
| `ملف التتبع` | `docs/TASKS/TASK-079-grid-id-manifest.md` (`RULE-N202`) |

**الهدف:** إظهار عمود «الرقم» = **المفتاح الأساسي من قاعدة البيانات (`Id`)** في كل شبكات `DataGridView` التي تعرض صفوف سجلات/كيانات، وإزالة كل ترقيم وهمي مشتق من `RowIndex+1` أو عدّاد محلي.

## القرارات المعتمدة من المالك (نصها الحرفي — 2026-12-23)

1. **النطاق:** «شاشات البيانات + التقارير (موصى به)» — كل الشاشات التي تعرض سجلات/كيانات + التقارير التي تعرض صفوف كيانات. **تُستثنى بسبب موثَّق:** شاشات الإعدادات (ألوان النظام: `frmChangeSystemColorsSettings`) والنسخ الاحتياطي (`frmBackup`) لعدم وجود كيان قاعدة بيانات لها، ورقم صف مصدر Excel في شاشتي الاستيراد (`frmImportProductsExcel` · `frmImportOpeningStockExcel`).
2. **إزالة الترقيم الوهمي:** «إزالتها واستبدالها بعمود «الرقم» = DB ID» — تُزال أعمدة الترقيم الوهمي (`#` من `RowIndex+1` في `frmAddUpdateSalesInvoice` · `م`/`LineNo` في `frmPOS` · `م`/`RowNum` في `frmOpeningStock`).
3. **سطور المستندات غير المحفوظة:** «رقم الصنف (ProductId) دائماً + رقم السطر (LineId) عند وجوده».
4. **اعتماد التوثيق وملفات الوكلاء — نصّه الحرفي (2026-12-23):** «نقوم بتعديل التوثيق وتعديله في جميع ملفات النظام وملفات الـ AI من أجل أنهم يعتمدوها لأن هذا واقعي وشفت فيه أرقامه في السوق. هذا يستخدمون كذا يعني، يستخدم الـID تبع القواعد البيانات» — اعتماد قاعدة عرض ID قاعدة البيانات في التوثيق وملفات الوكلاء (`RULE-N254` — `AGENTS.md` §2.51)، وسُجِّلت في 8 ملفات توثيق/وكلاء (انظر الجولة 2 أدناه).

## المعيار الموحد (قابل للتحقق)

- **عمود أول من اليمين بعنوان «الرقم»** = المفتاح الأساسي من قاعدة البيانات (`Id`) — **للقراءة فقط** · عرض ≈ **60–70** بكسل · توسيط.
- **سطور المستندات:** عمود «رقم الصنف» = `ProductId` **دائماً** + عمود «رقم السطر» = `LineId` **عند وجوده**.
- **التقارير:** إزالة إخفاء أعمدة المفاتيح الحقيقية (`Id` · `ProductId` · `CustomerId` · `SupplierId` · `InvoiceId`…) وعرضها.
- **ممنوع** اشتقاق المعرّف من `RowIndex+1` أو عدّاد محلي.
- **لا تعديل على قاعدة البيانات** (`RULE-N198`) ولا على الباك-إند/الـMock إلا إذا كشف الجرد أن الـDTO/الاستعلام لا يحمل `Id` ⇒ تُعزل الحالة وتُعرض على المالك كشريحة مستقلة قبل لمس الباك-إند (`RULE-N177`).
- **لا اختبارات آلية** (`RULE-N115`) — الاختبار مسؤولية المالك.

## المراحل

| المرحلة | الوصف | الحالة |
|---|---|---|
| **P0 — الجرد** | جرد آلي كامل لكل شبكات المشروع في `docs/TASKS/TASK-079-grid-id-manifest.md` مع مطابقة أعداد (`المُكتشَف = داخل + معفى`) | ✅ **مكتمل (2026-12-23):** 61 شاشة · 67 شبكة · 67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى · عند إغلاق P0: منجز 2 · متبقٍ 41 (32 UI + 9 عقد) · بقايا 0 — **والآن (جولة 5): منجز 53 · متبقٍ 9 عقود** — التفصيل §10 في ملف التتبع |
| **P1 — Pilot قوائم** | `frmListSales` (إضافة عمود «الرقم» = `inv.Id`) | ✅ مُنفَّذ ومبني (0 Errors) — مرفوع `bf67841` — ⏳ اختبار المالك اليدوي (`RULE-N184`) |
| **P2 — Pilot سطور** | `frmOpeningStock` (إزالة «م» + إضافة «رقم الصنف» = `ProductId`) | ✅ مُنفَّذ ومبني (0 Errors) — مرفوع `bf67841` — ⏳ اختبار المالك اليدوي (`RULE-N184`) |
| **P3 — التعميم** | موجات ≤ 4 وكلاء **بعد شهادة المالك للـPilot**: (أ) الماسترات (ب) القوائم والمنتقيات (ج) شبكات السطور (د) التقارير | ✅ **نطاق UI مكتمل (2026-12-23) — موجات W1–W4:** `b5dc7d8` (14 ملفاً) · `8fe50f1` · `59c8f86` · `299ca95` (بيت واحد `ShowKeyColumn`) — البناء **0 Errors / 91 Warning(s)** بعد كل موجة · **53/62 مطابق/منجز** · يبقى **9 عقود** ⛔ بانتظار قرار/موافقة المالك (`RULE-N177`) · ✅ **جولة 6:** إغلاق ملاحظات المراجعة في `820b55e` — البناء **0 Error(s) / 91 Warning(s)** |
| **P4 — الإغلاق** | أعداد مطابقة (`المُكتشَف = داخل + معفى` و`داخل = مُنجَز + متبقٍ`) + مراجعة تفاضلية (`RULE-N250`) + تقرير | 🔄 الأعداد مطابقة (`67 = داخل 62 + معفى 5` · `داخل 62 = 53 منجز + 9 عقود` · بقايا 0) · الرفع حتى `820b55e` · ✅ **المراجعة المستقلة أُغلقت (جولة 6): «مقبول مع ملاحظات» — 0 Blocker · 2 Major · 5 Minor** ⇒ أُغلق الـMajor (2) + 3 Minor في `820b55e` · ⏳ ينتظر قرار المالك على العقود الـ9 + 4 ملاحظات مؤجَّلة |

## خارج النطاق (ممنوع بالاسم)

- `SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `Services/Direct/**` · `Migrations/**` · `Seeders/**` (للمالك — `RULE-N216`) — إلا بشريحة مستقلة معتمدة من المالك إن نقص `Id` في عقد/DTO (`RULE-N177`).
- `Services/Mock/**` و`MockData` (خارج النطاق الافتراضي — `RULE-N231`).
- **الشاشات المعفاة بأمر المالك:** `frmChangeSystemColorsSettings` · `frmBackup` · `frmImportProductsExcel` · `frmImportOpeningStockExcel` (رقم صف مصدر Excel).
- `AGENTS.md` · `.opencode/**` · `opencode.json` · صلاحيات.
- تعديل قاعدة البيانات أو ترحيلات أو أوامر `dotnet ef` (`RULE-N198` · `RULE-N216`).
- اختبارات آلية أو `dotnet test`/`dotnet run` (`RULE-N115` · `RULE-N117`).

## الشاشات المرشحة للموجات (مبدئي — يُضبط بجرد P0)

| النوع | الشاشات |
|---|---|
| قوائم ومنتقيات وسطور مستندات | `frmListSales` · `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListSupplierPayments` · `frmListCashBoxTransactions` · `frmCustomerStatement` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmPOS` · `frmOpeningStock` · `frmAddUpdateInventoryAdjustment` · `frmInventoryFifo` |
| تقارير | حسب الجرد (الملفات التقاريرية التي تعرض صفوف كيانات) |
| ماسترات مطابقة أصلاً | تحقق فقط (تُعدّ خارج/مطابق في الجرد لا داخل التعديل) |

## ملفات العمل (تُغلق نهائياً في جرد P0)

- `docs/TASKS/TASK-079-grid-database-id-display.md` (هذا السجل).
- `docs/TASKS/TASK-079-grid-id-manifest.md` (ملف التتبع والجرد — `RULE-N202` · النمط `_BIG-TASK-TRACKER-TEMPLATE.md`).
- `docs/TASKS/INDEX.md` (صف `TASK-079` + صف ملف التتبع).
- **ملفات الكود:** `*.Designer.cs` + `*.cs` لكل شاشة **تُدرج في قائمة مفتوحة بالمهمة بعد P0** (وكيل واحد لكل شاشة — `RULE-N156` · دفعات ≤ 4 ملفات مصمّم لكل وكيل — `RULE-N157`).
- **ملاحظة تعايش (`RULE-N252`) — جولة 5:** **7 ملفات** مصمّمات/resx في الشجرة ليست من تعديلات هذه المهمة (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs`) — **لم تُلمس في كومِتات `TASK-079`**.

## معيار القبول

- [x] P0: `docs/TASKS/TASK-079-grid-id-manifest.md` مملوء بمطابقة أعداد (`المُكتشَف = داخل + معفى`) وقائمة ملفات مغلقة لكل شبكة (`*.Designer.cs`/`*.cs`) مع حالة كل شبكة.
- [x] P1: `frmListSales` يعرض عموداً أول من اليمين بعنوان «الرقم» = `Id` (للقراءة فقط · 60–70 بكسل · توسيط) وبناء **0 Errors** — مرفوع `bf67841`.
- [x] P2: `frmOpeningStock` أزال عمود «م» وأضاف «رقم الصنف» = `ProductId` (وسطر `LineId` عند وجوده) وبناء **0 Errors** — مرفوع `bf67841`.
- [x] P3 — **نطاق UI مكتمل**: 34 شبكة UI مُنجَزة بموجات W1–W4 (53/62 مطابق/منجز · عمود «الرقم» = DB `Id` · إزالة الترقيم الوهمي · التقارير تعرض مفاتيحها الحقيقية عبر بيت واحد `ShowKeyColumn`) — يبقى **9 عقود** ⛔ بانتظار قرار/موافقة المالك (`RULE-N177`).
- [ ] P4: الإغلاق النهائي — الأعداد مطابقة (`67 = داخل 62 + معفى 5` · `داخل 62 = 53 منجز + 9 عقود`) · الرفع حتى `820b55e` · ✅ المراجعة المستقلة أُغلقت (`0B/0M` مفتوح — جولة 6) · ⏳ ينتظر قرار المالك على العقود الـ9 + الملاحظات المؤجَّلة الأربع + التقرير النهائي (`RULE-N232`/`RULE-N233`/`RULE-N244`).
- [ ] صفر تعديل خارج النطاق (`git status` نظيف من ملفات أخرى) وصفر مسّ لقاعدة البيانات أو الباك-إند.

## أمر التحقق (عند تغيّر كود)

```powershell
dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal
```

من مجلد `SalesSystem` تحت المسار الرسمي: `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem`.

## الاختبار اليدوي (مسؤولية المالك — `RULE-N116`)

- [ ] P1: افتح `frmListSales` ⇒ العمود الأول من اليمين «الرقم» يعرض `Id` من قاعدة البيانات (وليس تسلسل صفوف)، `ReadOnly`، وتأكد أن التمرير/الفرز لا يغيّره.
- [ ] P2: افتح `frmOpeningStock` ⇒ لا يوجد عمود «م»؛ يوجد «رقم الصنف» = `ProductId` ويظهر «رقم السطر» عند الحفظ (`LineId`).
- [ ] رفض/حدّي: إضافة سطر جديد قبل الحفظ ⇒ «رقم الصنف» يظهر، و«رقم السطر» لا يظهر (لأنه غير محفوظ بعد) — ولا يُشتق أي رقم من ترتيب الصف.
- [ ] P3: لكل شاشة/تقرير في النطاق ⇒ لا ترقيم وهمي (`#`/`م` مشتق) ولا عمود مفتاح مخفي في التقارير.

## المخاطر والتذكيرات

- **تعايش الشجرة (`RULE-N252`):** تعديلات غير مرفوعة لمهام أخرى — تعزل عند الـcommit ولا تُلمس.
- **الحساسية:** عرض «الرقم» تغيير بصري فقط — بلا هيكل ولا منطق مالي/مخزني؛ أي شاشة لا يحمل نموذجها/استعلامها `Id` ⇒ عزل وحالة مستقلة تُعرض على المالك قبل الباك-إند (`RULE-N177`).
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

## السجل (append-only)

> الجولة 1 (إنشاء السجل وملف التتبع والفهرس) موثّقة في `docs/TASKS/TASK-079-grid-id-manifest.md` §9.

### جولة 2 — 2026-12-23

- **الشريحة P1 — Pilot قوائم (`frmListSales`):** أُضيف عمود «الرقم» = `inv.Id` **أول اليمين** (للقراءة فقط · ≈60–70 بكسل · توسيط) في `frmListSales.Designer.cs` + `frmListSales.cs`.
- **الشريحة P2 — Pilot سطور (`frmOpeningStock`):** أُزيل عمود «م» الوهمي (`RowNum`/`colRowNum`/`rowNumber`) واستُبدل بأول عمود «رقم الصنف» = `ProductId` (`frmOpeningStock.cs`).
- **البناء (0 Errors):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` من مجلد `SalesSystem` تحت المسار الرسمي ⇒ **0 Error(s) / 91 Warning(s)**.
- **تسجيل القاعدة في التوثيق وملفات الوكلاء (8 ملفات — `RULE-N254` · `AGENTS.md` §2.51):** `AGENTS.md` (§2.51 + `RULE-N254` + §2.21 بند 33 + §4 FORBIDDEN) · `.opencode/agents/ui-agent.md` · `.opencode/agents/implement-agent.md` · `.opencode/agents/code-reviewer.md` · `.opencode/agents/orchestrator.md` · `docs/prompts/ROLE-PROMPTS.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/UI-UX-TEST-MATRIX.md`.
- **موافقة المالك (2026-12-23 — نصّها الحرفي):** «نقوم بتعديل التوثيق وتعديله في جميع ملفات النظام وملفات الـ AI من أجل أنهم يعتمدوها لأن هذا واقعي وشفت فيه أرقامه في السوق. هذا يستخدمون كذا يعني، يستخدم الـID تبع القواعد البيانات» — اعتماد قاعدة عرض ID قاعدة البيانات في التوثيق وملفات الوكلاء (`RULE-N254`).
- **الحالة:** الشريحتان **مبنيتان بانتظار اختبار المالك اليدوي** قبل بدء التعميم (بوابة `RULE-N184`) — **لم يُنفَّذ commit/push** (`RULE-N232`).
- **الجرد الكامل P0:** قيد الاستكمال — لم تُغيَّر الأعداد المؤقتة (تبقى 0 مع ملاحظة «قيد الجرد» في `docs/TASKS/TASK-079-grid-id-manifest.md` §الأعداد و§9).
- **ملاحظة تعايش (`RULE-N252`):** ملفات الشجرة غير المرفوعة من مهام أخرى (`frmAddUpdateInventoryAdjustment.Designer.cs` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs/.resx`) **لا تُلمس ولا تدخل في كومِت TASK-079**.
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 3 — 2026-12-23

- **P0 الجرد مكتمل (مقيس):** 61 شاشة · 67 شبكة — `67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى` · منجز 2 (P1/P2) · متبقٍ 41 (32 UI + 9 عقد) · بقايا 0 — التفصيل الكامل (جداول المطابق/التغيير/العقد/المعفى + الموجات المقترحة W1/W2) في `docs/TASKS/TASK-079-grid-id-manifest.md` §10، والأعداد في §الأعداد.
- **الحالة:** تبقى `in-progress` (P1/P2 مبنيان بانتظار اختبار المالك · P3 لم يبدأ) — **لم يُنفَّذ commit/push** (`RULE-N232`) · لم يتغيّر كود (البناء السابق 0 Errors / 91 Warning(s)).
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 4 — 2026-12-23

- **الرفع إلى `origin/master` (نطاق `16fc171..6e0c78f` — 3 كومِتات مستقلة `RULE-N233`):**
  1. `afd5c4c` — `docs: adopt database ID display law for DataGridViews (RULE-N254 · TASK-079)` — *14 ملفاً* (وفق بيان الرفع): `AGENTS.md` (§2.51 + `RULE-N254` + §2.21 بند 33 + §4 FORBIDDEN) · ملفات الوكلاء الأربعة (`ui-agent` · `implement-agent` · `code-reviewer` · `orchestrator`) · `docs/prompts/ROLE-PROMPTS.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/team/UI-UX-TEST-MATRIX.md` · `docs/GOVERNANCE/PROJECT-STANDARDS.md` (P-20) · `docs/CHANGELOG.md` · سجلا `TASK-079` · صف `TASK-079` في `docs/TASKS/INDEX.md`.
     - **ملاحظة دقة (`RULE-N196`):** بيان الرفع ذكر **14** ملفاً والقائمة المسرودة أعلاه **13** بنداً — يُحسم بالأمر `git show --stat afd5c4c` عند أول مساس (لم يُشغَّل أي أمر من EMP-008).
  2. `bf67841` — `fix(sales,inventory): show database ID columns in grid views (RULE-N254 · TASK-079)` — `frmListSales.Designer.cs` · `frmListSales.cs` · `frmOpeningStock.cs`.
  3. `6e0c78f` — `style(inventory): unify adjustment line-entry row with sales entry layout` — `frmAddUpdateInventoryAdjustment.Designer.cs` (مهمة سابقة أُنجزت ووافق المالك على رفعها).
- **الحالة:** `origin/master` = `6e0c78f` · المحلي = `origin/master` · البناء **0 Error(s) / 91 Warning(s)** · المهمة تبقى **`in-progress`** — P1/P2 (`frmListSales` · `frmOpeningStock`) مرفوعان وبانتظار اختبار المالك اليدوي (بوابة `RULE-N184`) · **P3 التعميم على بقية الشاشات لم يبدأ بعد** (32 شبكة UI + 9 عقود).
- **ملاحظة متبقية (`RULE-N252`):** **3 ملفات قديمة** في الشجرة غير مرفوعة ولم تكن من عمل `TASK-079` — `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` — عُزلت عن الكومِتات وبانتظار قرار المالك. (أما `frmAddUpdateInventoryAdjustment.Designer.cs` فخرج من قائمة التعايش برفعه في `6e0c78f`.)
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 5 — 2026-12-23

- **اكتمال موجات الـUI الأربع (بعد الشريحتين التجريبيتين P1/P2 — الأربع كومِتات على `origin/master`):**
  - **W1 — كومِت `b5dc7d8`** — *14 ملفاً*: `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` · `frmListPurchases` · `frmListReturns` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmProductSelection/dgvUnits` · `frmListSupplierPayments` · `frmListCashBoxTransactions` — البناء **0 Error(s) / 91 Warning(s)**.
  - **W2 — كومِت `8fe50f1`** — `InvoiceLineItem.LineId` + `frmAddUpdateSalesInvoice` (إزالة «#» ⇒ «رقم السطر» = `LineId`) · `frmPOS` («رقم الصنف» = `ProductId` بدل «م»/`LineNo`) · `frmInventoryFifo` («الرقم» = `batch.Id` بدل `LayerNo`) · `frmAddUpdateInventoryAdjustment` («رقم السطر» = `LineId`) · `frmCustomerStatement` («الرقم» = `Id` المستند الأصلي) — البناء **0 Error(s) / 91 Warning(s)**.
  - **W3 — كومِت `59c8f86`** — `frmAddUpdatePurchaseInvoice` («رقم السطر» = `LineId` + «رقم الصنف» = `ProductId`) + **12 تقريراً** (مبيعات/مشتريات/مخزون) تُظهر أعمدة مفاتيح قاعدة البيانات — البناء **0 Error(s) / 91 Warning(s)**.
  - **W4 — كومِت `299ca95`** — بيت واحد `Helpers/ReportUiStandardizer.ShowKeyColumn` (`RULE-N169`…`RULE-N172`) + توحيد **16 تقريراً** على استدعائه + آخر 4 تقارير (`frmInventoryReport` · `frmExpiredProductsReport` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport`) — البناء **0 Error(s) / 91 Warning(s)**.
- **التحقق (`grep` على `Screens/**/*.cs`):** `RowIndex + 1|colRowNum|colLineNo|LayerNo|LineNo|RowNum` = **0 مخالفة** — المتبقي فقط `row.RowNumber()` في شاشتي استيراد Excel المعفيتين + تعليق واحد في `frmAddUpdateSalesInvoice.Designer.cs` · و`ShowKeyColumn` مستدعاة في **16 تقريراً**.
- **الأعداد المحدَّثة:** `المُكتشَف 67 = داخل 62 (53 مطابق/منجز = 19 أصلي + 34 UI) + 9 عقود ⛔` · معفى **5** ➖ · مُنجَز **53** · متبقٍ **9** (عقود DTO/استعلام فقط — تتطلب قرار/موافقة مالك مستقلة `RULE-N177`) · بقايا **0**.
- **تصحيح ملاحظة §10.3 (كما رصده وكيل W3):** `StockReportDto` **لا يوجد فيه** `WarehouseId`، بينما **`StockBalanceReportDto` فيه `WarehouseId`**.
- **ملاحظة شجرية (`RULE-N252`):** **7 ملفات** مصمّمات/resx في الشجرة ليست من تعديلات هذه المهمة (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs` · `frmAddUpdatePurchaseInvoice.resx` · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs` · `frmListInventoryBatches.resx` · `frmImportProductsExcel.Designer.cs`) — لم تُلمس في كومِتات `TASK-079`.
- **الحالة:** **`awaiting-owner`** — 53/62 مطابق/منجز · 9 عقود بانتظار موافقة مالك (`RULE-N177`) · مرفوع على `origin/master` حتى `299ca95` · البناء **0 Errors / 91 Warning(s)**.
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

### جولة 6 — 2026-12-23

- **المراجعة المستقلة (`code-reviewer`) على الشريحة حتى `299ca95`:** الحكم **«مقبول مع ملاحظات» — 0 Blocker · 2 Major · 5 Minor** — نصّها الكامل في تقرير المراجعة؛ وأثبتت المراجعة أن `ShowKeyColumn` مستدعاة **18 مرة في 16 تقريراً** وأن أسماء المفاتيح كلها موجودة بالـDTO. **Security Pass غير مُشغَّل** (لا مساس بالأمن).
  - **Major (2) — أُغلقا في `820b55e`:** إظهار معرّف بند الفاتورة الأصلية في «رقم السطر» عند تعبئة مرتجع جديد من فاتورة مختارة في شاشتَي البيع والشراء.
  - **Minor (5):** (1) `rowIndex + 1` في عنوان محرر فاتورة البيع — **مُغلق** · (2) ترتيب عمودَي «رقم السطر/رقم الصنف» في `dgvItems` — **مؤجَّل لقرار المالك** · (3) خروج صامت في `ShowKeyColumn` عند غياب العمود — **مُغلق** (`Serilog.Log.Warning`) · (4) بند إخفاء ميت `WarehouseId` في `frmInventoryReport` — **مُغلق** (أُزيل) + تكرار «الرقم»/«رقم الفاتورة» في تقريرَي المبيعات والمشتريات — **مؤجَّل لقرار المالك** · (5) أولوية الصرف في FIFO — **مؤجَّل** (`DispatchPriority` حقل عمل — أولوية صرف لا معرّف) · وملاحظة ترقيم ترتيبي في رسائل تحقق فاتورة البيع/الشراء **ليست عرض معرّف** (شريحة مستقلة إن رغب المالك).
- **الإصلاحات المغلقة — الكومِت `820b55e`** (مرفوع على `origin/master`):
  - إزالة إسناد `LineId = item.Id` في مسارَي «مرتجع جديد من فاتورة مختارة» (مع إبقاء `_sourceLines`/`_sourcePurchaseLines`).
  - استبدال `rowIndex + 1` في عنوان محرر فاتورة البيع بـ`LineId` عند وجوده أو بلا رقم.
  - `Serilog.Log.Warning` في `ShowKeyColumn` عند غياب العمود (بدل الخروج الصامت).
  - إزالة `"WarehouseId"` الميت من قائمة مخفيات `frmInventoryReport`.
  - **البناء:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)**.
- **ملاحظات مؤجَّلة/للمالك (4):** (1) ترتيب عمودَي «رقم السطر/رقم الصنف» في `frmAddUpdateSalesInvoice.Designer.cs` — أُبقي الترتيب القائم حفاظاً على عمود الحذف والباركود ويحتاج قرار مالك · (2) تكرار عمودَي «الرقم» و«رقم الفاتورة» في `frmSalesReport`/`frmPurchasesReport` — قرار مالك · (3) `DispatchPriority` في FIFO بقي حقل عمل (أولوية صرف لا معرّف) · (4) أرقام ترتيبية في رسائل تحقق شاشتَي الفاتورة (ليست معرّف عرض — شريحة مستقلة إن رغب المالك).
- **الأعداد كما هي (لا تغيير):** `المُكتشَف 67 = داخل 62 (53 مطابق/منجز = 19 أصلي + 34 UI) + 9 عقود ⛔` · معفى **5** ➖ · مُنجَز **53** · متبقٍ **9** · بقايا **0**.
- **الحالة:** **`awaiting-owner`** — **المراجعة أُغلقت (`0B/0M` مفتوح)** · الكومِت `820b55e` · 53/62 · 9 عقود بانتظار موافقة المالك (`RULE-N177`) · البناء **0 Error(s) / 91 Warning(s)**.
- **الملفات (جولة 6):** `docs/TASKS/TASK-079-grid-database-id-display.md` · `docs/TASKS/TASK-079-grid-id-manifest.md` · `docs/TASKS/INDEX.md` — **ولا ملف خارج `docs/TASKS/**`**.
- **لا اختبارات آلية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).
