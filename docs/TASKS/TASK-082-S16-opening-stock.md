# TASK-082 — S16 — الرصيد الافتتاحي (`frmOpeningStock` + `frmImportOpeningStockExcel`)

> سجل الشريحة **S16** التابع للسجل الرئيسي `docs/TASKS/TASK-082-pre-release-audit.md` — صفحة واحدة (وفق `AGENTS.md` §2.53 · `RULE-N256`…`RULE-N258`).
> **الوضع:** `AUDIT` — شريحة واحدة/محادثة؛ مراجعات أولية قراءة فقط ثم إصلاحات Blocker+Major بموافقة المالك فقط (حارس «الرصيد الافتتاحي لصنف له رصيد قائم» الموحّد أُقرّه المالك).

| الحقل | القيمة |
|---|---|
| الشريحة | `S16` — الرصيد الافتتاحي |
| الشاشات | `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` (+ `.Designer.cs`/`.resx`) · `frmImportOpeningStockExcel.cs` (+ `.Designer.cs`/`.resx`) |
| النوع | **L** — شريحة فحص واحدة في محادثة واحدة |
| خط الأساس | commit `8adb797` — الفرع `master` (الفحص الأول كان على `f6a9d52`؛ ثم تقدّم `master` إلى `8adb797` — `feat(ui): auto-size all buttons to their text` — فأُعيد تطبيق إصلاحات S16 الثمانية نفسها نظيفاً على `8adb797` مع الحفاظ على تغييرات أزرار `master` وإعادة تشغيل البناء؛ بلا `--force` وبلا `rebase`، والشجرة الرئيسية لم تُلمس) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — لم يُعدَّل |
| Worktree مستقل نهائي | `C:\Users\ALlahabi\.local\share\opencode\worktree\284ce5\s16-opening-stock-final` (على `8adb797`) |
| الحالة | `AWAITING_OWNER_APPROVAL` (المقابلة: `awaiting-owner`) — المالك وافق على الرفع الاستثنائي العاجل لكن الاختبار اليدوي لم يُنفَّذ بعد |
| الحكم النهائي | **0 Blocker · 0 Major مفتوح** (Minors مؤجلة موثقة) + بناء `0 Error(s) / 110 Warning(s)` + `code-reviewer` PASS + `mock-qa` مؤهل للمراجعة |
| اختبار المالك اليدوي | **لم يُنفَّذ بعد** — بانتظار المالك (الخطوات الـ7 في §9) |
| commit | `8af1662` (commit إصلاحات S16 على `origin/master`) + `06389fe` (merge `fed1d80` into S16) + **commit التوثيق الحالي (هذا الـcommit الذي يحمل هذا السجل — هاشه يُقرأ من `git log -1 -- docs/TASKS/TASK-082-S16-opening-stock.md`؛ لا يمكن للـcommit أن يحتوي هاشه ذاتياً)**. ملاحظة: `1db40ef` نسخة worktree سابقة غير مرفوعة (تجاوزتها إعادة التطبيق على `8adb797` ثم الدمج `06389fe`). |
| تاريخ التوثيق | 2026-12-24 |
| كاتب السجل | `EMP-008` — منسق المهام |

## 1. الهدف

فحص شريحة **الرصيد الافتتاحي** من الألف إلى الياء — الشاشتان `frmOpeningStock` (الإدخال اليدوي) و`frmImportOpeningStockExcel` (الاستيراد من قالب Excel): الإنشاء · الحفظ · الترحيل · الإلغاء · التحقق من الكمية/تاريخ الانتهاء · السطور والشبكة · الأثر المخزني والدفعات · تسجيل DI · الـMock — وتوثيق العيوب والإصلاحات والبناء والمراجعة النهائية، تمهيداً لاختبار المالك اليدوي ثم الرفع.

## 2. النطاق والقائمة المغلقة

- **داخل الشريحة (فحص):** الشاشتان `frmOpeningStock` و`frmImportOpeningStockExcel` (`.cs` · `.Designer.cs` · `.resx`) · مسار `InventoryAdjustmentType.Opening` من الشاشة حتى BLL (`InventoryAdjustmentService` · `IInventoryAdjustmentService`) والـ`DirectInventoryAdjustmentService` · الـMock (`MockInventoryAdjustmentDesktopService` · `MockStockLedger` · `MockWarehouseDesktopService`) · تسجيل DI في `Program.cs` · الأثر المخزني/الدفعات/المستند.
- **الملفات المعدَّلة فعلياً (8 ملفات فقط — القائمة المغلقة للإصلاح؛ 377 إضافة/64 حذفاً في الـworktree الأول، وبعد إعادة التطبيق على `8adb797` نفس التغييرات الوظيفية الثمانية؛ إجمالي الـdiff قد يختلف قليلاً بسبب خط الأساس):**
  1. `SalesSystem/SalesSystem.Business/Interfaces/Services/IInventoryAdjustmentService.cs`
  2. `SalesSystem/SalesSystem.Business/Services/InventoryAdjustmentService.cs`
  3. `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectInventoryAdjustmentService.cs`
  4. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.Designer.cs`
  5. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs`
  6. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockInventoryAdjustmentDesktopService.cs`
  7. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs`
  8. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockWarehouseDesktopService.cs`
- **خارج النطاق:** `docs/TASKS/TASK-082-pre-release-audit.md` · `ACTIVE.md` · `INDEX.md` — **لم تُعدَّل عن قصد** بأمر المالك الحالي (الكاتب الواحد لشات التجميع — `RULE-N261`) · `docs/MOCK-COVERAGE.md` · `AGENTS.md` · `.opencode/**` · الترحيلات · الاختبارات الآلية · أي شاشة/ملف خارج القائمة المغلقة.

## 3. نتائج الفحص

- **`code-reviewer`** (قراءة فقط، الفحص الأول): **FAIL — 1 Blocker / 5 Major / 6 Minor**.
- **`mock-qa`** (قراءة فقط، الفحص الأول): **«مؤهل جزئياً — تكافؤ الرفض ناقص»**.
- **إصلاحات بموافقة المالك** على ملفات القائمة المغلقة أعلاه (Blocker + Major فقط).
- **المراجعة النهائية بعد الإصلاحات** (على نفس الرقعة الوظيفية): `code-reviewer` **PASS — 0 Blocker / 0 Major مفتوح** (Minor جديد `S16-17`) · `mock-qa` **«مؤهل للمراجعة (Mock-ready)»** لشريحة S16.
- **ملاحظة `RULE-N250` (المراجعة التفاضلية):** محتوى الإصلاح لم يتغيّر؛ أُعيد تطبيقه على `8adb797` وأُعيد التحقق من البناء.

## 4. جدول العيوب وحالتها

| المعرّف | الخطورة | الوصف | الحالة |
|---|---|---|---|
| `S16-01` | Blocker | عيب حاجز في الشريحة (أغلقه إصلاح الملفات الثمانية — انظر §5) | ✅ أُصلح |
| `S16-02`…`S16-08` | Major (5) | عيوب Major: `PostAsync` يعيد `Result<int>` بدل الـDTO (أُصلح `IInventoryAdjustmentService` + `InventoryAdjustmentService`) · `Direct` كان يستدعي `GetById` ثانياً بعد نجاح الترحيل فيُظهر فشلاً كاذباً · شبكة المعاينة في `frmImportOpeningStockExcel` بلا أعمدة معرَّفة · حفظ السطر أثناء التعديل/سطر جديد معلّق في `frmOpeningStock` · لا حارس ضد رصيد افتتاحي مكرر على صنف له رصيد قائم في نفس المستودع (الباك-إند والـMock والشاشة) · وحدات المنتج غير صالحة تُتجاهل صامتة أو `Factor<=0` · فحص الاستحقاق في الـMock يعتمد `HasSufficientStock` العام بدل رصيد الدفعات لكل مستودع | ✅ أُصلحت كلها (التفصيل في §5) |
| `S16-09` | Minor | إعادة اختيار الانتهاء تُصفَّر عند إعادة تحميل نفس السطر المعدَّل | ⏳ مؤجّل |
| `S16-10` | Minor | فشل قراءة الصنف العابر قد يمحو تاريخ الانتهاء المحفوظ | ⏳ مؤجّل |
| `S16-11` | Minor | استثناء بعد نجاح الترحيل يعرض فشلاً (لا راية `posted`) | ⏳ مؤجّل |
| `S16-12` | Minor | BLL لا يقولب `line.ExpiryDate` بـ`Product.TrackExpiry` | ⏳ مؤجّل |
| `S16-13` | Minor | سطر تدقيق الحركة في الـMock يختلف عن BLL | ⏳ مؤجّل |
| `S16-14` | Minor | `Mock.CreateAsync` يقبل `WarehouseId<=0` | ⏳ مؤجّل |
| `S16-15` | Minor | الـMock أشدّ في صفر-الفرق وفرق صياغة الرفض/دلالات `GetAll` | ⏳ مؤجّل |
| `S16-16` | Minor | فجوات بذور/تواريخ تسوية ثابتة قديمة (شريحة `S17` — قوائم لا شاشات S16) | ⏳ مؤجّل (خارج نطاق S16) |
| `S16-17` | Minor | ازدواج دالة التحقق المسبق للوحدات في BLL بين `PostAsync`/`CancelAsync` | ⏳ مؤجّل |

> **تحفّظ متبقٍ (caveat):** `MockStockLedger.Apply` لا يزال يحدّث `MockData.Products.CurrentStock` العام لصالح وحدات أخرى؛ مسار S16 يستخدم دفعات كل مستودع (`RemainingQuantity`)، والإبقاء على التبسيط العام خارج S16.

## 5. الإصلاحات والملفات (8 ملفات)

| # | الملف | التغيير |
|---|---|---|
| 1 | `SalesSystem/SalesSystem.Business/Interfaces/Services/IInventoryAdjustmentService.cs` | `PostAsync` يعيد `Result<InventoryAdjustmentDto>` |
| 2 | `SalesSystem/SalesSystem.Business/Services/InventoryAdjustmentService.cs` | `Post` يعيد الـDTO بعد المعاملة مع `Warehouse` + `Lines` · `S16-03` التحقق من كل `ProductUnits` قبل أي كتابة في `Post`/`Cancel` (بلا `continue` صامت) مع `Factor<=0` · `S16-05` حارس الرصيد الافتتاحي فقط للفرق الموجب ضد `WarehouseStocks.Quantity>0` قبل أي كتابة |
| 3 | `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectInventoryAdjustmentService.cs` | `PostAsync` يفوّض إلى BLL مباشرة بلا `GetById` ثانٍ — يمنع فشلاً كاذباً بعد نجاح الترحيل |
| 4 | `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmImportOpeningStockExcel.Designer.cs` | 13 عموداً لشبكة `dgvPreview` أُنشئت/أُضيفت (`colRowNo` أولاً من اليمين — استثناء رقم صف Excel وفق `RULE-N254` — ثم `colStatus` · `colName` · `colCategory` · `colUnit` · `colFactor` · `colQty` · `colBaseQty` · `colUnitCost` · `colLineTotal` · `colExpiryDate` · `colCurrentStock` · `colMessage`)، و`DataPropertyName` يطابق `_dtPreview`، و`AutoSizeColumnsMode=Fill`، و`ReadOnly`؛ مع الحفاظ على تغييرات `AutoSize/Padding/MaximumSize` للأزرار القادمة من `master` |
| 5 | `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` | `S16-04` منع الحفظ أثناء تعديل سطر محمَّل (`_editingProductId>0`) أو سطر جديد معلّق · `S16-05` فحص تعارض الرصيد القائم لكل مستودع قبل الحفظ عبر `WarehouseApi.GetStockAsync` داخل حارس `_isSaving` القائم بعد التأكيد وقبل إنشاء المسودة، برسالة تحذير عربية تسرد حتى 10 تعارضات، وفشل الخدمة يمنع الحفظ، مع إعادة المؤشر في `finally` |
| 6 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockInventoryAdjustmentDesktopService.cs` | `AddLineAsync` يرفض `Expected/Actual/UnitCost` السالبة و`ProductUnitId` غير الصالح/المفقود · `_TryBuildBaseEffects` يفشل عند الوحدة المفقودة (بلا تخطٍّ صامت) · حارس الرصيد الافتتاحي عبر `RemainingQuantity` لكل مستودع من الدفعات · `Post`/`Cancel` يستخدمان `RemainingQuantity` لكل مستودع بدل `HasSufficientStock` العام |
| 7 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs` | بيت واحد `internal static RemainingQuantity(productId, warehouseId)` يجمع `Batches.QuantityRemaining` |
| 8 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockWarehouseDesktopService.cs` | `GetStockAsync` الكمية لكل (مستودع، صنف) من `MockStockLedger.RemainingQuantity` لا من `p.CurrentStock` العام |

## 6. البناء والتحقق

- **أمر البناء** (نفّذه المدير في الـworktree النهائي من مجلد `SalesSystem`):
  `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal`
- **النتيجة:** **0 Error(s) / 110 Warning(s)**.
- **DI متحقق** (`Program.cs`): `IInventoryAdjustmentDesktopService` Mock `:100` / Real `:135` · `IProduct` `:103` / `:138` · `IWarehouse` `:119` / `:154` · `ICategory` `:93` / `:128` · `IUnit` `:117` / `:152` · `ISettings` `:111` / `:146` · BLL `IInventoryAdjustmentService -> InventoryAdjustmentService` `:201` · الشاشات: `frmOpeningStock` `:311` · `frmImportOpeningStockExcel` `:312` · `frmProductSelection` `:331`.

## 7. المراجعة النهائية

| المراجع | الحكم |
|---|---|
| `code-reviewer` | **PASS — 0 Blocker · 0 Major مفتوح** (Minor جديد `S16-17`) |
| `mock-qa` | **مؤهل للمراجعة (Mock-ready)** لشريحة S16 |

**الحكم النهائي للشريحة:** `0 Blocker · 0 Major مفتوح` + بناء 0 Errors (مع Minors مؤجلة موثقة أعلاه).

## 8. المخاطر / المؤجل

- Minors المؤجلة `S16-09`…`S16-15` و`S16-17` — موثقة في §4.
- `S16-16` — بذور/تواريخ تسوية قديمة (شريحة `S17` — قوائم، خارج شاشتي S16).
- تحفّظ `MockStockLedger.Apply` العام لـ`MockData.Products.CurrentStock` — مُبقى كما هو لبقية الوحدات (مسار S16 يعتمد دفعات كل مستودع).

## 9. قائمة الاختبار اليدوي (عربية — مسؤولية المالك)

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | تنزيل قالب Mock لكل مستودع | صفوف صحيحة بلا رصيد من مستودعات أخرى |
| 2 | استيراد القالب في `frmImportOpeningStockExcel` | شبكة المعاينة تعرض الأعمدة الـ13 · الصفوف الصالحة تُقبل · صف خاطئ (كمية سالبة أو انتهاء مفقود لصنف `TrackExpiry`) يُرفض ويُعطَّل الترحيل |
| 3 | تصحيح وإعادة استيراد ثم ترحيل | نجاح + ظهور رقم المستند + تحديث الرصيد/الدفعة |
| 4 | `frmOpeningStock` مستند يدوي جديد لصنف بلا رصيد (+ تاريخ انتهاء إن `TrackExpiry`) | ظهور «رقم الصنف»/الإجماليات، نجاح الحفظ/الترحيل وإعادة تصفير الشاشة |
| 5 | تعديل سطر محمَّل ثم الضغط على حفظ بلا تحديث | تحذير عربي مانع للحفظ |
| 6 | محاولة رصيد افتتاحي (يدوي + استيراد) لصنف له رصيد قائم في نفس المستودع | رفض عربي في كليهما بلا تغيير رصيد أو دفعة |
| 7 | استيراد بـ`ProductId+Unit` مكرر أو وحدة غير صالحة | رفض الصفوف وتعطيل الترحيل |

> **نتيجة الاختبار اليدوي:** **لم يُنفَّذ بعد** — بانتظار المالك. والرفع الاستثنائي العاجل وافق عليه المالك، لكن الاختبار اليدوي ما زال مطلوباً لإغلاق الشريحة (`RULE-N262`: لا `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب). **لا اختبار آلي** (`RULE-N115`/`RULE-N117`).

## 10. الحالة وسجل التغييرات

| التاريخ | الحالة | بواسطة | السبب / المرجع |
|---|---|---|---|
| 2026-12-24 | — (فحص) | EMP-008 | نتائج الفحص الأول: `code-reviewer` FAIL 1 Blocker / 5 Major / 6 Minor · `mock-qa` «مؤهل جزئياً — تكافؤ الرفض ناقص» |
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | EMP-008 | إصلاحات الـ8 ملفات (Blocker+Major بموافقة المالك) + بناء 0 Errors + مراجعة نهائية PASS/مؤهل + بانتظار اختبار المالك والرفع (`commit`: `—`) |
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | EMP-008 | تنويه: تقدّم `master` إلى `8adb797` (تغيير خصائص أزرار `frmImportOpeningStockExcel.Designer.cs`) فأُعيد تطبيق إصلاحات S16 الثمانية نظيفاً على `8adb797` مع الحفاظ على تغييرات `master` وإعادة تشغيل البناء (0 Error(s) / 110 Warning(s)) — بلا `--force`/`rebase`، الشجرة الرئيسية لم تُلمس (`commit`: `—`) |
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | EMP-008 | تحديث توثيقي فقط: إضافة **بطاقة التسليم البشري** (§12 — `RULE-N262`) وتحديث حقل `commit` (`8af1662` + `06389fe` + commit التوثيق الحالي؛ `1db40ef` نسخة سابقة غير مرفوعة) — رفع عادي بموافقة المالك («أوافق على رفع عادي الآن»)؛ الحالة تبقى `awaiting-owner` لأن اختبار المالك اليدوي لم يُنفَّذ بعد |

## 11. ملاحظات وروابط

- السجل الرئيسي: `docs/TASKS/TASK-082-pre-release-audit.md` · مؤشر العمل النشط: `docs/TASKS/ACTIVE.md` · الفهرس: `docs/TASKS/INDEX.md` — **لم تُعدَّل عن قصد** وفق أمر المالك الحالي (شات الشريحة يكتب ملف شريحته فقط — `RULE-N261`).
- المرجع القانوني: `AGENTS.md` §2.53 (`RULE-N256`…`RULE-N258`) · و`AGENTS.md` §2.45 / `docs/team/DIRECTION-PROTOCOL.md` §2.3 (فحص DI وتواريخ الـMock) — **أحالة لا نسخ**.

## 12. بطاقة التسليم البشري (Handoff Card — RULE-N262)

| الحقل | القيمة |
|---|---|
| الشريحة والحالة | `S16 — الرصيد الافتتاحي (frmOpeningStock + frmImportOpeningStockExcel)` · `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) — بانتظار اختبار المالك اليدوي، لم تُغلق. |
| مسار التشغيل المختار | شات AUDIT مستقل للشريحة S16 داخل Worktree مستقل؛ لا قراءة لأي شريحة أخرى (`RULE-N261`)؛ التوثيق المركزي خارج النطاق. |
| ما أُنجز / ما بقي | **أُنجز:** فحص Blocker+Major وإصلاح 8 ملفات + بناء `0 Errors / 110 Warning(s)` + مراجعة `PASS` (0/0) + `mock-qa` «مؤهل للمراجعة» + commit `8af1662` + دمج `origin` (`fed1d80`/S07) `06389fe` + دفع `origin/master` + بطاقة التسليم والتوثيق. **بقي:** اختبار المالك اليدوي (7 خطوات — §9)؛ ثم شات التجميع يحدّث السجل الرئيسي/`ACTIVE`/`INDEX` ويُغلق بعد اعتماد المالك. |
| الملفات والمالك (قائمة مغلقة) | 8 ملفات الإصلاح: `IInventoryAdjustmentService` · `InventoryAdjustmentService` · `DirectInventoryAdjustmentService` (المالك: `backend-architect`) · `frmImportOpeningStockExcel.Designer.cs` · `frmOpeningStock.cs` (المالك: `ui-agent`) · `MockInventoryAdjustmentDesktopService.cs` · `MockStockLedger.cs` · `MockWarehouseDesktopService.cs` (المالك: `ui-agent`) + سجل `docs/TASKS/TASK-082-S16-opening-stock.md` (المالك: `task-coordinator`) + مراجعون قراءة فقط (`code-reviewer` · `mock-qa`) + `agent-maintainer` لعمليات Git المصرح بها. لا ملفات أخرى. |
| commit / الفرع / Worktree | `8af1662` (إصلاح S16 — أصل الإصلاح على `origin/master` عبر merge `06389fe`) · merge `06389fe` (parents: `8af1662` + `fed1d80`) · commit التوثيق الحالي (هذا السجل — الهاش يُقرأ من `git log -1 -- docs/TASKS/TASK-082-S16-opening-stock.md`) · `1db40ef` نسخة سابقة غير مرفوعة · الفرع البعيد `origin/master` · Worktree `C:\Users\ALlahabi\.local\share\opencode\worktree\284ce5\s16-opening-stock-final` · المسار الرسمي `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` لم يُعدَّل. |
| الفحوص والبناء | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 110 Warning(s)** بعد إعادة التطبيق على `8adb797` وبعد الدمج `06389fe` · `code-reviewer`: **PASS — 0 Blocker · 0 Major مفتوح** (Minor `S16-17`) · `mock-qa`: **«مؤهل للمراجعة»** · فحص DI: العقود/الخدمة/الشاشتان مسجّلة في `Program.cs` (التفصيل §6). لا اختبارات آلية. |
| اختبار المالك اليدوي | **لم يُنفَّذ بعد** — الخطوات السبع في §9 بانتظار المالك. |
| قرارات المالك الحرفية + التاريخ (2026-12-24) | «الحرجة والكبار (موصى به)» · «نعم — حارس موحّد (موصى به)» · «ارفع استثنائي عاجل الآن» · «وسّع صلاحية git merge مؤقتاً (موصى به)» (ثم أُعيدت الصلاحية كما كانت) · «أوافق على رفع عادي الآن» (لتوثيق بطاقة التسليم). |
| الفجوات المؤجلة | `S16-09`…`S16-17` (Minor موثقة في §4) + تحفّظ `MockStockLedger.Apply` العالمي على `MockData.Products.CurrentStock` لبقية الوحدات (مسار S16 يعتمد دفعات كل مستودع). |
| تحذيرات للمحادثة التالية | لا تُعد فتح ما مرّ `PASS` (`RULE-N250`) · لا `done`/`closed` قبل اختبار المالك اليدوي واعتماد التجميع (`RULE-N262`) · أي تحديث للسجل الرئيسي/`ACTIVE`/`INDEX`/`MOCK-COVERAGE` عبر شات التجميع لا شات الشريحة (`RULE-N261`) · `1db40ef` محلي سابق غير منشور ولا يُعتمد. |
| الخطوة التالية المقترحة | نفّذ المالك الخطوات السبع (§9) في وضع Mock وسجّل النتيجة؛ ثم شات التجميع يحدّث صف S16/`ACTIVE`/`INDEX` ويقرر الإغلاق بعد الاعتماد. |

> **لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**
