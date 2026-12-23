# TASK-079 — عرض الرقم (ID قاعدة البيانات) في كل شبكات DataGridView وإزالة الترقيم الوهمي

| الحقل | القيمة |
|---|---|
| `ID` · `الحجم` · `المرحلة` | `TASK-079` · **L** · `—` (UI فقط — Desktop: `*.Designer.cs` + `*.cs`) |
| `الحالة` | `in-progress` (وفق مفردات `docs/TASKS/INDEX.md` — العمل جارٍ) |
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
| **P0 — الجرد** | جرد آلي كامل لكل شبكات المشروع في `docs/TASKS/TASK-079-grid-id-manifest.md` مع مطابقة أعداد (`المُكتشَف = داخل + معفى`) | ✅ **مكتمل (2026-12-23):** 61 شاشة · 67 شبكة · 67 = 19 مطابق + 34 تغيير UI + 9 عقد + 5 معفى · منجز 2 · متبقٍ 41 (32 UI + 9 عقد) · بقايا 0 — التفصيل §10 في ملف التتبع |
| **P1 — Pilot قوائم** | `frmListSales` (إضافة عمود «الرقم» = `inv.Id`) | ✅ مُنفَّذ ومبني (0 Errors) — ⏳ بانتظار اختبار المالك اليدوي قبل بدء التعميم (`RULE-N184`) |
| **P2 — Pilot سطور** | `frmOpeningStock` (إزالة «م» + إضافة «رقم الصنف» = `ProductId`) | ✅ مُنفَّذ ومبني (0 Errors) — ⏳ بانتظار اختبار المالك اليدوي قبل بدء التعميم (`RULE-N184`) |
| **P3 — التعميم** | موجات ≤ 4 وكلاء **بعد شهادة المالك للـPilot**: (أ) الماسترات (ب) القوائم والمنتقيات (ج) شبكات السطور (د) التقارير | ⬜ بعد شهادة الـPilot |
| **P4 — الإغلاق** | أعداد مطابقة (`المُكتشَف = داخل + معفى` و`داخل = مُنجَز + متبقٍ`) + مراجعة تفاضلية (`RULE-N250`) + تقرير | ⬜ |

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
- **ملاحظة تعايش (`RULE-N252`):** توجد تعديلات غير مرفوعة في الشجرة (`frmAddUpdateInventoryAdjustment.Designer.cs` من مهمة ترتيب صف الإدخال السابقة · `frmImportOpeningStockExcel.Designer.cs` · `frmListInventoryBatches.Designer.cs/.resx`) — **لا تُلمس ولا تدخل في commits TASK-079**.

## معيار القبول

- [x] P0: `docs/TASKS/TASK-079-grid-id-manifest.md` مملوء بمطابقة أعداد (`المُكتشَف = داخل + معفى`) وقائمة ملفات مغلقة لكل شبكة (`*.Designer.cs`/`*.cs`) مع حالة كل شبكة.
- [ ] P1: `frmListSales` يعرض عموداً أول من اليمين بعنوان «الرقم» = `Id` (للقراءة فقط · 60–70 بكسل · توسيط) وبناء **0 Errors**.
- [ ] P2: `frmOpeningStock` أزال عمود «م» وأضاف «رقم الصنف» = `ProductId` (وسطر `LineId` عند وجوده) وبناء **0 Errors**.
- [ ] P3: كل شبكة داخل النطاق ملتزمة بالمعيار الموحد (عمود «الرقم» = DB `Id` · إزالة الترقيم الوهمي · التقارير تعرض مفاتيحها الحقيقية) — بعد شهادة المالك للـPilot.
- [ ] P4: أعداد مطابقة + مراجعة تفاضلية + تقرير بالمسار الرسمي + رفع بـcommit مستقل بعد موافقة المالك (`RULE-N232`/`RULE-N233`/`RULE-N244`).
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
