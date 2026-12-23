# TASK-074 — قاعدة FEFO/FIFO: FEFO تلقائياً عند وجود تاريخ انتهاء على أي دفعة متبقية وإلا FIFO بـId — بلا شرط EnableFefo

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-074` |
| العنوان | قاعدة FEFO/FIFO: FEFO تلقائياً عند وجود تاريخ انتهاء على أي دفعة متبقية وإلا FIFO بـId — بلا شرط EnableFefo |
| الحجم | `M` — طبقات: Backend (Common + Business) + Mock + توثيق؛ 3 ملفات كود (+ تنسيق المحاكاة) + 4 مصادر توثيق + البطاقة/التقرير. السبب: العمق الخلفي/الوهمي بسيط (دالة ترتيب واحدة)، والتوثيق واسع لكنه نصّي فقط، فلم يبلغ `L` |
| الطبقة | **Backend (Common + Business) + Mock parity + توثيق — بلا UI وبلا شاشات في هذه المهمة** |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — ✅ التنفيذ والبناء والمراجعة (0B/0M/0m) · ⏳ بانتظار اختبار المالك وموافقته على الرفع (`RULE-N232`/`RULE-N244`) — الحالة القانونية في `INDEX.md`: `awaiting-owner` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` — الحالة القديمة: `in-progress` |
| الأولوية | عادية/عالية (حركة مخزون) |
| الحساسية | **حسّاسة** — قاعدة صرف الدفعات وحركة المخزون (`RULE-N206`/`RULE-N210`) — **بلا تغيير هيكل وبلا Migration** (`RULE-N198`/`RULE-N216`) |
| الموظف الأساسي | `EMP-005` — `backend-architect` للـCommon/Business + `EMP-004` — `ui-agent` للمحاكاة (موافقة المالك 2026-12-23 على تعديل `MockStockLedger`) |
| المراجع المستقل | `EMP-006` — `code-reviewer` + Security Pass (قراءة فقط) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | ملفات القائمة المغلقة (§2) + تقرير التقدم/التسليم `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` + تسجيل في `§11` و`docs/TASKS/INDEX.md` عبر EMP-008 |

## 1. الهدف / المشكلة
القاعدة الجديدة المطلوبة: **FEFO تلقائياً** إذا كانت **أي** دفعة متبقية (`QuantityRemaining > 0`) للصنف في المستودع تحمل `ExpiryDate` — الترتيب: `ExpiryDate` تصاعدياً (وبلا تاريخ آخراً) ثم `Id`؛ وإلا **FIFO بـ`Id`** — **بلا شرط إعداد**. كانت القاعدة السابقة تشترط `EnableFefo = true`؛ وأُزيلت البوابة من الباك-إند (تعديل قائم غير مرفوع في `FifoAllocationService.cs`) لكن المحاكاة والتوثيق ما زالا على القديم. المهمة توحّد القاعدة في بيت واحد وتوائم المحاكاة والتوثيق وتزيل المفتاح من `StoreSettingsService`.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة نهائية)
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  1. `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs` (جديد — بيت واحد للقاعدة)
  2. `SalesSystem/SalesSystem.Business/Services/FifoAllocationService.cs` (يستهلك الـHelper)
  3. `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs` (حذف `case "EnableFefo":`)
  4. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs` (`ConsumeBatches` يستهلك نفس الـHelper — تكافؤ `RULE-N167`)
  5. `AGENTS.md` (`RULE-N210`)
  6. `docs/BUSINESS-RULES.md` (`BR-211`)
  7. `docs/Inventory.md` (§12.9 (أ) مرجع الأسطر + (ب) قاعدة الاختيار + §12.8 سجل تغيير)
  8. `docs/database-schema.md` (البند 6 · سطر ~407)
  9. `docs/TASKS/TASK-074-fefo-fifo-policy.md` (هذه البطاقة)
  10. `docs/TASKS/INDEX.md` (صف `TASK-074`)
  11. `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` (تقرير التقدم/التسليم — أُنشئ 2026-12-23)
  12. `.opencode/agents/agent-maintainer.md` (توسيع صلاحية الكتابة لثلاثة ملفات توثيق — **بموافقة مالك مكتوبة 2026-12-23** — §8)

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ (`RULE-N230`).

## 3. نطاق العمل
1. **`FefoFifoOrder` (بيت واحد جديد في `Common/Helpers`):** قاعدة `FefoFifoOrder` (`UsesFefo` + `OrderForDispatch`) — FEFO تلقائياً إذا وُجدت أي دفعة متبقية بتاريخ انتهاء (`ExpiryDate` تصاعدياً ثم `Id`)؛ وإلا FIFO بـ`Id`؛ بلا شرط `EnableFefo`.
2. **`FifoAllocationService.cs`:** يستهلك الـHelper (بلا بوّابة إعداد، بلا نسخة ثانية من المنطق — `RULE-N169`/`RULE-N172`).
3. **`StoreSettingsService.cs`:** حذف `case "EnableFefo":` (المفتاح لم يعد مقروءاً).
4. **`MockStockLedger.cs`:** `ConsumeBatches` يستهلك نفس الـHelper (تكافؤ `RULE-N167` — لا نسخة ثانية من الترتيب).
5. **التوثيق:** تحديث `AGENTS.md` (`RULE-N210`) · `docs/BUSINESS-RULES.md` (`BR-211`) · `docs/Inventory.md` (§12.9 (أ)/(ب) + §12.8) · `docs/database-schema.md` (البند 6 · سطر ~407) — كلها تذكر القاعدة الجديدة بلا شرط `EnableFefo` في التوزيع.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- تعديل/إضافة ملفات القائمة المغلقة (§2) فقط.
- تقرير التقدم/التسليم في `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` + المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · نتيجة البناء · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`) + سطر: «لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)».
- EMP-008 يسجّل تقرير التسليم في `TASK-074` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` · أمر `dotnet ef` · أي `ALTER`/`CREATE`/`DROP` (`RULE-N216`) · أي تغيير هيكل (`RULE-N198`).
- `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` — يحمل تعديل `TASK-070` غير المرفوع (يُزال سطر بذرة `EnableFefo` لاحقاً بشريحة مستقلة بعد رفعه).
- `SalesSystem/SalesSystem.Desktop/Screens/.../frmInventoryFifo.cs` و`frmInventoryFifo.Designer.cs` (شريحة مستقلة مؤجلة بعد رفع تعديل المهمة الأخرى في الملف — §12).
- `SalesSystem/SalesSystem.Desktop/Program.cs` · `SalesSystem/SalesSystem.Business/Interfaces/Services/IFifoAllocationService.cs` (إلا إن اقتضى عقد قائم بنود §3 بموافقة مكتوبة مسجلة).
- `SalesSystem/SalesSystem.Desktop/Services/Mock/MockInventoryData` (أي بيانات أولية/مخزون تجريبي) · `SalesSystem/SalesSystem.Tests/**` · أي اختبار آلي أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- ملفات مهام أخرى غير مرفوعة (`TASK-069`/`070`/`071`/`072` وما شابه).
- `git add -A` و`--force` وخلط المهام في كومِت واحد (`RULE-N232`/`RULE-N233`).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [x] قاعدة FEFO/FIFO مطبّقة في `FifoAllocationService.cs` ومُثبتة قراءةً (تستهلك `FefoFifoOrder` — نداء واحد).
- [x] `RULE-N210` + `BR-211` + `docs/Inventory.md` §12.9 + `docs/database-schema.md` لا تذكر شرط `EnableFefo` في التوزيع وتذكر القاعدة الجديدة (`grep` = 0 للعبارات القديمة).
- [x] المحاكاة `MockStockLedger.cs` تطبّق نفس قاعدة الترتيب (لا نسخة ثانية من المنطق — `RULE-N172`).
- [x] مفتاح `EnableFefo`: أُزيل من `StoreSettingsService.cs`؛ `DbSeeder.cs` يُترك مؤقتاً ويُسجَّل قرار إبقاء المفتاح خاملاً غير مقروء، ويُزال لاحقاً بعد رفع `TASK-070`.
- [x] **بناء 0 Errors** بالأمر: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`) ⇒ **0 Error(s) / 91 Warning(s)**.
- [x] مراجعة مستقلة `code-reviewer` (`EMP-006`) + Security Pass على الشريحة الحسّاسة — **0 Blocker · 0 Major · 0 Minor مفتوحة** (Minor #4 مؤجَّل صراحةً إلى شريحة `frmInventoryFifo` — §12).
- [x] سجل المهمة + `INDEX` + تقرير `PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` + قائمة اختبار يدوي عربية + سطر «لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)».
- [ ] كومِت واحد مستقل لـFEFO بمسارات محددة فقط + سؤال المالك عن الرفع (`RULE-N232`/`RULE-N244`).
- [x] لم تُلمس أي ملفات خارج القائمة المغلقة (§2) — الاستثناء الوحيد توسيع معلَن بموافقة مالك مكتوبة (`.opencode/agents/agent-maintainer.md` — §2 بند 12)؛ وسجل التسليم يذكر الأدلة.
- [x] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بموافقة مالك مكتوبة).
- [ ] اختبار المالك اليدوي وموافقته على الرفع (`RULE-N232`/`RULE-N244`) — لم يُنفَّذ بعد.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — الشريحة حسّاسة (قاعدة صرف الدفعات وحركة المخزون) · `code-reviewer` + Security Pass (قراءة فقط) |
| هل المهمة حساسة؟ | حسّاسة — قاعدة صرف الدفعات وحركة المخزون (`RULE-N206`/`RULE-N210`) · **بلا تغيير هيكل وبلا Migration** (`RULE-N198`/`RULE-N216`) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — والمالك أعطى موافقته على الصياغات والتعديلات (2026-12-23، §8) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه في بطاقته) — لا تشغيل تطبيق ولا اختبارات ولا `dotnet ef` |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة بعد البناء والمراجعة (`RULE-N232`/`RULE-N244`) — كومِت واحد مستقل (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي):** «FEFO وعلى حسب إذا كان له تاريخ انتهاء المنتج… إذا ما كان ليش تاريخ انتهاء يعني فرست إن، فرست آوت… إذا فيه تاريخ انتهاء، الأول…» + اختياره «باك-إند في البيت الواحد (موصى به)» + موافقته على الصياغات والتعديلات (2026-12-23): إصلاح المحاكاة ضمن المهمة · تأجيل شاشة `frmInventoryFifo` لشريحة مستقلة · حذف `case "EnableFefo":` من `StoreSettingsService` الآن وإبقاء بذرة `DbSeeder` كما هي مؤقتاً.
> **نطاق القرار:** توحيد قاعدة FEFO/FIFO في بيت واحد (`FefoFifoOrder`) واستهلاكها في الباك-إند (`FifoAllocationService`) والمحاكاة (`MockStockLedger`) وتحديث التوثيق ذي الصلة (`RULE-N210` · `BR-211` · `docs/Inventory.md` §12.9 · `docs/database-schema.md`) — بلا UI وبلا شاشات في هذه المهمة، وبلا هيكل/ترحيل — وتبقى موافقة `commit/push` مستقلة بعد البناء والمراجعة (`RULE-N232`/`RULE-N244`).
> **موافقات إضافية (2026-12-23):**
> - **(أ) الموافقة على صياغات القوانين والتعديلات:** اعتماد نصوص القاعدة الجديدة في `AGENTS.md` (`RULE-N210`) و`docs/BUSINESS-RULES.md` (`BR-211`) و`docs/Inventory.md` (§12.8 + §12.9) و`docs/database-schema.md` — بلا شرط `EnableFefo` في التوزيع.
> - **(ب) توسيع صلاحية `agent-maintainer` للثلاثة ملفات توثيق — اقتباس حرفي:** «موافق: وسّع صلاحية agent-maintainer للثلاثة (موصى به)» — أُضيفت ثلاثة أسطر `edit allow` لـ`docs/BUSINESS-RULES.md` · `docs/Inventory.md` · `docs/database-schema.md` في `.opencode/agents/agent-maintainer.md`.
> - **(ج) قرار إبقاء مفتاح `EnableFefo` في `DbSeeder.cs:46` خاملاً غير مقروء مؤقتاً:** لا يُلمس `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` لوجود تعديل `TASK-070` غير المرفوع؛ ويُزال سطر البذرة بشريحة مستقلة بعد رفع `TASK-070` (الفحص: `EnableFefo` = 0 في `AGENTS.md` والتوثيق والخدمتين و`MockStockLedger`، والموضع الوحيد الباقٍ `DbSeeder.cs:46`).
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-073` بالحالة `IN_PROGRESS` بقرار المالك 2026-12-23 (§8) — الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتمال التنفيذ + البناء **0 Errors / 91 Warning(s)** + المراجعة المستقلة **0B/0M/0m** (Minor #4 مؤجَّل صريحاً) + Security Pass **0/0/0** — الحالة القديمة المقابلة: `awaiting-owner` — بانتظار اختبار المالك وموافقته على الرفع (`RULE-N232`/`RULE-N244`) — المصدر: تقرير EMP-001 في المحادثة + `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة — الجولة 1 | `EMP-006` — `code-reviewer` (قراءة فقط) | **0 Blocker · 0 Major · 4 Minor** | الـMinor: #1 قيمة الحراسة `DateOnly.MaxValue` · #2 حساب `UsesFefo` مرتين · #3 قسم FIFO في `docs/database-schema.md` (824–828) · #4 تعليق `IFifoAllocationService.GetBatchBreakdownAsync` + ترتيب `frmInventoryFifo` (قائم قبل الشريحة) |
| 2026-12-23 | إغلاق #1/#2/#3 + إعادة بناء | EMP-001/المنفّذ + `dotnet build` | **0 Errors / 91 Warning(s)** | تعديل `FefoFifoOrder`/`FifoAllocationService`/`MockStockLedger` + `docs/database-schema.md` 824–828 |
| 2026-12-23 | إعادة تحقق تفاضلية | `EMP-006` — `code-reviewer` | **0 Blocker · 0 Major · 0 Minor مفتوحة** | **Minor #4 مؤجَّل صراحةً** إلى شريحة `frmInventoryFifo` المستقلة (§12) |
| 2026-12-23 | Security Pass | `EMP-006` (Security Pass مدمَج) | **0 Blocker · 0 Major · 0 Minor** | لا مساس بالمصادقة/الأسرار/الحذف/الهيكل/الترحيلات؛ الثابت الذهبي محفوظ قراءةً (`RULE-N206`) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | (1) بيت واحد جديد `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs`: `UsesFefo<T>` + `OrderForDispatch<T>` يعيد `(bool UsesFefo, List<T> Batches)`؛ FEFO عند وجود أي `ExpiryDate` بترتيب `.OrderBy(b => expiryDate(b).HasValue ? 0 : 1).ThenBy(b => expiryDate(b)).ThenBy(id)` (بلا تاريخ آخراً بعلَم صريح — لا قيمة حراسة) وإلا FIFO بـ`Id` — بلا شرط إعداد. (2) `FifoAllocationService.cs` يستهلك `FefoFifoOrder.OrderForDispatch` (نداء واحد) وأُزيلت تبعية `ISystemSettingsRepository`/`EnableFefo` (كانت تعديلاً قائماً غير مرفوع وأُكمل). (3) `StoreSettingsService.cs`: حُذف `case "EnableFefo":` فقط. (4) `MockStockLedger.cs`: `ConsumeBatches` يستهلك نفس `FefoFifoOrder` (تكافؤ `RULE-N167`، لا نسخة ثانية — `RULE-N172`). (5) تحديث التوثيق: `AGENTS.md` (`RULE-N210`) · `docs/BUSINESS-RULES.md` (`BR-211`) · `docs/Inventory.md` (§12.8 صف 2026-12-23 + §12.9 (أ) مرجع `FifoAllocationService.cs:108-215` + (ب) كتلة القاعدة + مراجع أسطر محدثة) · `docs/database-schema.md` (البند 6 + قسم «تكلفة FIFO / FEFO» 824–828). (6) `.opencode/agents/agent-maintainer.md`: ثلاثة أسطر `edit allow` للثلاثة ملفات توثيق بموافقة مالك مكتوبة 2026-12-23. |
| الملفات المتغيرة | **الكود (4):** `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs` (جديد) · `SalesSystem/SalesSystem.Business/Services/FifoAllocationService.cs` · `SalesSystem/SalesSystem.Business/Services/StoreSettingsService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockStockLedger.cs` · **التوثيق (4):** `AGENTS.md` · `docs/BUSINESS-RULES.md` · `docs/Inventory.md` · `docs/database-schema.md` · **الصلاحية (1):** `.opencode/agents/agent-maintainer.md` · **السجل/التقرير (3):** `docs/TASKS/TASK-074-fefo-fifo-policy.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` (صف `TASK-074` فقط) · `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` (جديد) |
| ما تم التحقق منه (بالأمر/المخرج) | **البناء (EMP-001، من `SalesSystem`):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` ⇒ **0 Error(s) / 91 Warning(s)** (بعد الإصلاحات النهائية). **الفحوص النصية:** `EnableFefo` = **0** في `AGENTS.md` · `docs/BUSINESS-RULES.md` · `docs/Inventory.md` · `docs/database-schema.md` · `FifoAllocationService.cs` · `StoreSettingsService.cs`؛ وباقٍ فقط في `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs:46` (بذرة المفتاح — **لم تُلمس** بقرار المالك) وفي وصف البطاقة/INDEX. **المراجعة:** الجولة 1 `0B/0M/4m` ← إغلاق #1/#2/#3 + البناء `0/91` ← إعادة تحقق تفاضلية `0B/0M/0m` مفتوحة (#4 مؤجَّل) · **Security Pass `0/0/0`**. |
| ما لم يُتحقق منه | **اختبار المالك اليدوي** (قائمة الاختبار في التقرير `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` §6 — لم يُنفَّذ بعد) · **الاختبارات الآلية ممنوعة على الوكلاء** (`RULE-N115`/`RULE-N117`) · **تطبيق قاعدة البيانات الحقيقية غير معنيّ** — لا هيكل ولا ترحيل (`RULE-N198`/`RULE-N216`) · `commit/push` لم يُنفَّذ (بانتظار موافقة المالك — `RULE-N232`/`RULE-N244`). |
| المخاطر / العوائق المفتوحة | (1) **Minor #4 مؤجَّل صراحةً** إلى شريحة `frmInventoryFifo` المستقلة: تعليق `IFifoAllocationService.GetBatchBreakdownAsync` وترتيب الطبقات بـ`Id`/نص «أولوية الصرف»/«عند تفعيل FEFO» (§12). (2) **`EnableFefo` باقٍ في `DbSeeder.cs:46`** خاملاً غير مقروء مؤقتاً — يُزال بشريحة مستقلة بعد رفع `TASK-070`. (3) **`docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072` غير المرفوعة** — عند الـcommit يُلتقط صف `TASK-074` وحده (لا `git add -A`). |
| رابط/مرجع تقرير QA (إن وُجد) | تقرير `EMP-006` (`code-reviewer` + Security Pass — قراءة فقط) في المحادثة — لا تقرير `mock-qa` منفصل مطلوب لهذه الشريحة |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/PROGRESS-TASK-074-fefo-fifo-2026-12-23.md` |

## 12. الشريحة المؤجلة
- **`frmInventoryFifo` (ترتيب الطبقات بـ`Id` وعرض «أولوية الصرف» ونص المصمّم «عند تفعيل FEFO»)** — تُنفَّذ بشريحة مستقلة بعد رفع التعديل غير المرفوع للمهمة الأخرى في الملف الذي يملكه المالك/الوكيل، وبموافقة المالك، وبنفس القاعدة عبر `FefoFifoOrder` (بلا نسخة ثانية من المنطق — `RULE-N172`).

## 13. قيد INDEX
- ملاحظة: `docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072` غير المرفوعة، وأن صف `TASK-074` يجب أن يُدرج **دون المساس بها**.

## 14. سجل الجولات (Round Log)
| الجولة | التاريخ | ما جرى | النتيجة/الدليل |
|---|---|---|---|
| 1 — التنفيذ + البناء | 2026-12-23 | `FefoFifoOrder` (بيت واحد) · استهلاكه في `FifoAllocationService.cs` (نداء واحد، أُزيلت تبعية `ISystemSettingsRepository`/`EnableFefo`) و`MockStockLedger.cs` (`ConsumeBatches`) · حذف `case "EnableFefo":` من `StoreSettingsService.cs` · تحديث التوثيق الأربعة (`AGENTS.md` · `BR-211` · `Inventory.md` §12.9/§12.8 · `database-schema.md`) · توسيع صلاحية `agent-maintainer` للثلاثة (موافقة مالك مكتوبة) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`) ⇒ **0 Error(s) / 91 Warning(s)** · فحص نصي: `EnableFefo` = 0 في المصادر الستة، وباقٍ فقط `DbSeeder.cs:46` (غير ملموس بقرار المالك) |
| 2 — المراجعة المستقلة (جولة 1) | 2026-12-23 | `code-reviewer` (`EMP-006`، قراءة فقط) على الشريحة الحسّاسة | **0 Blocker · 0 Major · 4 Minor** (#1 قيمة الحراسة `DateOnly.MaxValue` · #2 حساب `UsesFefo` مرتين · #3 قسم FIFO في `database-schema.md` 824–828 · #4 تعليق `IFifoAllocationService.GetBatchBreakdownAsync` وترتيب `frmInventoryFifo`) |
| 3 — الإصلاحات + إعادة التحقق التفاضلية + Security | 2026-12-23 | إغلاق #1/#2/#3 (`FefoFifoOrder`/`FifoAllocationService`/`MockStockLedger` + `database-schema.md` 824–828) · إعادة البناء · إعادة تحقق تفاضلية · Security Pass | بناء **0 Error(s) / 91 Warning(s)** · إعادة تحقق **0 Blocker · 0 Major · 0 Minor مفتوحة** — **Minor #4 مؤجَّل صراحةً** إلى شريحة `frmInventoryFifo` (§12) · Security Pass **0/0/0** |
