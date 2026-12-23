# PROGRESS — TASK-074: قاعدة FEFO/FIFO (FEFO تلقائياً عند وجود تاريخ انتهاء وإلا FIFO بـ`Id` — بلا شرط `EnableFefo`)

| الحقل | القيمة |
|---|---|
| المهمة | `TASK-074` — `docs/TASKS/TASK-074-fefo-fifo-policy.md` |
| التاريخ | 2026-12-23 |
| المُعِد | `EMP-008` — منسق المهام (Task Coordinator) |
| الحالة | `awaiting-owner` (`AWAITING_OWNER_APPROVAL` في البطاقة) |
| الحجم / الطبقات | `M` — Backend (`Common` + `Business`) + Mock parity + توثيق — بلا UI وبلا شاشات في هذه المهمة |
| الحساسية | **حسّاسة** — قاعدة صرف الدفعات وحركة المخزون (`RULE-N206`/`RULE-N210`) — **بلا هيكل وبلا ترحيل** (`RULE-N198`/`RULE-N216`) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. الملخص (حقائق مسجَّلة)
اكتمل تنفيذ قاعدة FEFO/FIFO في **بيت واحد** جديد `FefoFifoOrder` (`SalesSystem.Common/Helpers`)، ويستهلكه الباك-إند (`FifoAllocationService`) والمحاكاة (`MockStockLedger`) بلا نسخة ثانية. **القاعدة:** FEFO تلقائياً إذا كانت **أي** دفعة متبقية (`QuantityRemaining > 0`) للصنف تحمل `ExpiryDate` (الأقرب انتهاءً أولاً، وغير المؤرّخة آخراً ثم `Id`)، وإلا FIFO بـ`Id` — **بلا شرط إعداد**. أُزيل `case "EnableFefo":` من `StoreSettingsService` وحُدِّثت أربعة مصادر توثيق. البناء **0 Errors / 91 Warning(s)** والمراجعة المستقلة **0B/0M/0m** مفتوحة (Minor #4 مؤجَّل صريحاً) وSecurity Pass **0/0/0** — وبقيت **اختبار المالك وموافقته على الرفع** (`RULE-N232`/`RULE-N244`).

## 2. الحقائق والأدلة

### 2.1 التنفيذ
- `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs` (جديد): `UsesFefo<T>` + `OrderForDispatch<T>` يعيد `(bool UsesFefo, List<T> Batches)`؛ FEFO بترتيب `.OrderBy(b => expiryDate(b).HasValue ? 0 : 1).ThenBy(b => expiryDate(b)).ThenBy(id)` (بلا تاريخ آخراً بعلَم صريح — لا قيمة حراسة) وإلا FIFO بـ`Id` — بلا شرط إعداد.
- `SalesSystem/SalesSystem.Business/Services/FifoAllocationService.cs`: يستهلك `FefoFifoOrder.OrderForDispatch` (**نداء واحد**) وأُزيلت تبعية `ISystemSettingsRepository`/`EnableFefo` — كانت تعديلاً قائماً غير مرفوع وأُكمل.
- `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs`: حُذف `case "EnableFefo":` فقط.
- `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs`: `ConsumeBatches` يستهلك نفس `FefoFifoOrder` (تكافؤ `RULE-N167` — لا نسخة ثانية من المنطق `RULE-N172`).
- **التوثيق المحدَّث:** `AGENTS.md` (`RULE-N210`) · `docs/BUSINESS-RULES.md` (`BR-211`) · `docs/Inventory.md` (§12.8 صف 2026-12-23 + §12.9 (أ) مرجع `FifoAllocationService.cs:108-215` + (ب) كتلة القاعدة + مراجع أسطر محدثة) · `docs/database-schema.md` (البند 6 + قسم «تكلفة FIFO / FEFO» 824–828).
- **الصلاحية:** `.opencode/agents/agent-maintainer.md` — أُضيفت ثلاثة أسطر `edit allow` لـ`docs/BUSINESS-RULES.md` · `docs/Inventory.md` · `docs/database-schema.md` بموافقة مالك مكتوبة 2026-12-23 (§4).

### 2.2 البناء (نفّذه EMP-001، من `SalesSystem`)
الأمر:
```
dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1
```
المخرج: **0 Error(s) / 91 Warning(s)** (بعد الإصلاحات النهائية).

### 2.3 الفحوص النصية
- `EnableFefo` = **0** في: `AGENTS.md` · `docs/BUSINESS-RULES.md` · `docs/Inventory.md` · `docs/database-schema.md` · `FifoAllocationService.cs` · `StoreSettingsService.cs`.
- `EnableFefo` باقٍ فقط في `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs:46` (بذرة المفتاح — **لم تُلمس** لوجود تعديل `TASK-070` غير المرفوع؛ قرار المالك: يبقى خاملاً غير مقروء ويُزال لاحقاً بشريحة مستقلة بعد رفع `TASK-070`) وفي وصف بطاقة المهمة/`INDEX`.

### 2.4 المراجعة المستقلة (`code-reviewer` + Security Pass — `EMP-006`، قراءة فقط)
| الجولة | التاريخ | النتيجة | ملاحظات |
|---|---|---|---|
| الجولة 1 | 2026-12-23 | **0 Blocker · 0 Major · 4 Minor** | #1 قيمة الحراسة `DateOnly.MaxValue` · #2 حساب `UsesFefo` مرتين · #3 قسم FIFO في `docs/database-schema.md` 824–828 · #4 تعليق `IFifoAllocationService.GetBatchBreakdownAsync` وترتيب `frmInventoryFifo` |
| إغلاق #1/#2/#3 + إعادة بناء | 2026-12-23 | **0 Errors / 91 Warning(s)** | تعديل `FefoFifoOrder`/`FifoAllocationService`/`MockStockLedger` + `database-schema.md` 824–828 |
| إعادة تحقق تفاضلية | 2026-12-23 | **0 Blocker · 0 Major · 0 Minor مفتوحة** | **Minor #4 مؤجَّل صراحةً** إلى شريحة `frmInventoryFifo` المستقلة |
| Security Pass | 2026-12-23 | **0 Blocker · 0 Major · 0 Minor** | لا مساس بالمصادقة/الأسرار/الحذف/الهيكل/الترحيلات؛ الثابت الذهبي محفوظ قراءةً (`RULE-N206`) |

## 3. جدول الملفات المتغيرة
| # | الملف | النوع | التغيير |
|---|---|---|---|
| 1 | `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs` | كود — جديد | بيت واحد للقاعدة: `UsesFefo<T>` + `OrderForDispatch<T>` |
| 2 | `SalesSystem/SalesSystem.Business/Services/FifoAllocationService.cs` | كود | يستهلك `FefoFifoOrder.OrderForDispatch` (نداء واحد) + أُزيلت تبعية `ISystemSettingsRepository`/`EnableFefo` |
| 3 | `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs` | كود | حُذف `case "EnableFefo":` فقط |
| 4 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs` | كود (Mock) | `ConsumeBatches` يستهلك نفس `FefoFifoOrder` (تكافؤ `RULE-N167`) |
| 5 | `AGENTS.md` | توثيق | `RULE-N210` بالقاعدة الجديدة بلا شرط `EnableFefo` |
| 6 | `docs/BUSINESS-RULES.md` | توثيق | `BR-211` بالقاعدة الجديدة |
| 7 | `docs/Inventory.md` | توثيق | §12.8 صف 2026-12-23 + §12.9 (أ) مرجع `FifoAllocationService.cs:108-215` + (ب) كتلة القاعدة + مراجع أسطر محدثة |
| 8 | `docs/database-schema.md` | توثيق | البند 6 + قسم «تكلفة FIFO / FEFO» 824–828 |
| 9 | `.opencode/agents/agent-maintainer.md` | صلاحية | ثلاثة أسطر `edit allow` للثلاثة ملفات التوثيق — بموافقة مالك مكتوبة 2026-12-23 |
| 10 | `docs/TASKS/TASK-074-fefo-fifo-policy.md` | سجل (بطاقة) | الحالة `AWAITING_OWNER_APPROVAL` · §2 بند 12 · §6 معايير · §8 موافقات · §9/§10/§11/§14 |
| 11 | `docs/TASKS/INDEX.md` | سجل (فهرس) | **صف `TASK-074` فقط** → `awaiting-owner` بملخص نهائي مقيس — صفوف `TASK-069`/`070`/`072` لم تُلمس |
| 12 | `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` | تقرير — جديد | هذا التقرير |

> **الإجمالي:** **11 ملفاً متغيراً** (الكود 4 · التوثيق 4 · الصلاحية 1 · البطاقة 1 · صف `INDEX` 1) **+ التقرير الجديد** = 12 ملفاً — **ولا ملف خارج القائمة المغلقة** إلا التوسيع المعلَن بموافقة المالك (`.opencode/agents/agent-maintainer.md` — §2 بند 12).

## 4. القرارات والموافقات (المالك — 2026-12-23)
| # | القرار/الموافقة | الاقتباس/النص | الحالة |
|---|---|---|---|
| 1 | القاعدة الجديدة: FEFO تلقائياً بلا شرط إعداد | «FEFO وعلى حسب إذا كان له تاريخ انتهاء المنتج… إذا ما كان ليش تاريخ انتهاء يعني فرست إن، فرست آوت… إذا فيه تاريخ انتهاء، الأول…» + اختيار «باك-إند في البيت الواحد (موصى به)» | ✅ مسجَّل في البطاقة §8 |
| 2 | إصلاح المحاكاة ضمن المهمة | موافقة المالك على التعديلات (2026-12-23) — `MockStockLedger.cs` يستدعي نفس `FefoFifoOrder` | ✅ منفَّذ |
| 3 | تأجيل شاشة `frmInventoryFifo` لشريحة مستقلة | قرار المالك 2026-12-23 — (§12 من البطاقة) | ⏳ مؤجَّل |
| 4 | حذف `case "EnableFefo":` من `StoreSettingsService` الآن وإبقاء بذرة `DbSeeder` كما هي مؤقتاً | قرار المالك 2026-12-23 — يُزال سطر البذرة بعد رفع `TASK-070` | ✅ منفَّذ |
| 5 | الموافقة على صياغات القوانين والتعديلات | موافقة المالك 2026-12-23 — `AGENTS.md` (`RULE-N210`) · `BR-211` · `Inventory.md` · `database-schema.md` | ✅ منفَّذ |
| 6 | توسيع صلاحية `agent-maintainer` للثلاثة ملفات توثيق | **اقتباس حرفي:** «موافق: وسّع صلاحية agent-maintainer للثلاثة (موصى به)» | ✅ منفَّذ (ثلاثة أسطر `edit allow`) |
| 7 | اختبار المالك والموافقة على الرفع (`commit/push`) | **لم تصدر بعد** — بانتظار الاختبار والموافقة (`RULE-N232`/`RULE-N244`) | ⏳ معلَّق |

## 5. المؤجَّل والمفتوح
1. **شريحة `frmInventoryFifo` المستقلة:** ترتيب الطبقات بـ`Id` + عمود «أولوية الصرف» + نص المصمّم «عند تفعيل FEFO» + تعليق `IFifoAllocationService.GetBatchBreakdownAsync` (**Minor #4**) — تُنفَّذ بعد رفع التعديل غير المرفوع في الملف، وبموافقة المالك، وبنفس القاعدة عبر `FefoFifoOrder`.
2. **سطر بذرة `EnableFefo` في `DbSeeder.cs:46`:** باقٍ خاملاً غير مقروء مؤقتاً — يُزال بشريحة مستقلة بعد رفع `TASK-070`.
3. **اختبار المالك اليدوي** (قائمة §6 أدناه) — لم يُنفَّذ بعد.
4. **موافقة الرفع (`commit/push`)** — لم تُطلب بعد؛ `RULE-N232`/`RULE-N244` مع `RULE-N233` (كومِت واحد مستقل قابل للتراجع).
5. **ملاحظة INDEX:** `docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072` غير المرفوعة.

## 6. قائمة الاختبار اليدوي (المالك — `RULE-N116`/`RULE-N119`)
| # | الشاشة | الخطوة | النتيجة المتوقعة |
|---|---|---|---|
| 1 | البيع (`frmAddUpdateSalesInvoice` أو `frmPOS`) + `frmListInventoryBatches` | صنف له دفعتان متبقيتان بتاريخَي انتهاء مختلفين (مثلاً 2027-01-01 و2027-06-01) ⇒ بيع كمية | تُستهلك **الدفعة الأقرب انتهاءً أولاً** (`2027-01-01`) وتنقص `QuantityRemaining` لها — FEFO |
| 2 | البيع + `frmListInventoryBatches` | صنف بلا أي تاريخ انتهاء على أي دفعة متبقية (`NULL`) ⇒ بيع كمية | يُستهلك **أقدم `Id`** أولاً — FIFO بـ`Id` |
| 3 | البيع + `frmListInventoryBatches` | صنف بدفعات مختلطة (بعضها بتاريخ انتهاء وبعضها `NULL`) ⇒ بيع كمية تكفي لدفعة فأكثر | **المؤرّخة أولاً** بترتيب أقرب انتهاء، **ثم غير المؤرّخة** بـ`Id` |
| 4 | البيع | محاولة بيع كمية **أكبر من المتاح** | رسالة الرفض العربية نفسها **وبلا خصم صافٍ** — لا تتغير `WarehouseStocks.Quantity` ولا `InventoryBatches.QuantityRemaining` |
| 5 | إعدادات (`SystemSettings`) + البيع | ضبط `EnableFefo = false` أو **غياب المفتاح** ثم بيع صنف بفواتير مؤرّخة | **FEFO يعمل كما هو** — لا يتغير الترتيب (القاعدة بلا شرط إعداد) |
| 6 | فحص مخزون/قاعدة (`docs/Inventory.md` §12.6) | بعد البيع في البندين 1–3 | `QuantityRemaining` صحيح، و`WarehouseStocks.Quantity == SUM(InventoryBatches.QuantityRemaining)` لكل `(WarehouseId, ProductId)` — **الثابت الذهبي `RULE-N206`** |
| 7 | **وضع التجربة** (`UseMockData = true`) — البيع/POS | بيع صنف بدفعات مؤرّخة | **الدفعة الأقرب انتهاءً تنقص** أولاً — تكافؤ المحاكاة (`RULE-N167`) |

> **ملاحظة الرفع:** `docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072` غير المرفوعة؛ عند الـ`commit` يُلتقط **صف `TASK-074` وحده** (لا `git add -A`) وبعد موافقة المالك الصريحة (`RULE-N232`/`RULE-N244`) — كومِت واحد مستقل قابل للتراجع بـ`git revert` (`RULE-N233`).

**لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)**

> **المسار الرسمي الذي عملت فيه:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — لم يُنفَّذ أي `git add`/`commit`/`push` ولا بناء ولا اختبار من EMP-008.
