# TASK-065 — إصلاح بقية أخطاء الكود R-1…R-15 — الباك-إند والبيانات

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-065` |
| العنوان | إصلاح بقية أخطاء الكود R-1…R-15 — الباك-إند والبيانات |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** + **البناء النهائي 0 Errors / 112 Warning(s)** + **مراجعة نهائية مستقلة 0 Blocker · 0 Major · 1 Minor وثائقي** («مقبول مع ملاحظات») — **بانتظار اختبار/اعتماد المالك** (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `PLANNED` |
| الأولوية | عالية |
| الحساسية | حساس (سندات صرف · فواتير شراء · دفعات · بذور بيانات · تخصيصات) |
| الموظف الأساسي | `EMP-005` — مهندس الباك-إند وقاعدة البيانات (`backend-architect` + `database-engineer`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-18 |
| آخر تحديث | 2026-12-18 |
| مسار المخرج | تقرير تسليم في المحادثة لـEMP-001 — يُسجَّل في `docs/reports/TASK-056-formula-review-register.md` §4/§7 و`TASK-065` §11 عبر EMP-008 |

## 1. الهدف / المشكلة
إغلاق ما تبقّى من عيوب الكود المقيسة في تقرير الفحص (`R-1`…`R-15`) المعتمدة للإصلاح بقرار إداري مؤقت من `EMP-001` (سجل المراجعة §7 — أمر المالك «نفذ» 2026-12-18)، في طبقات الباك-إند والبيانات، وتفادي إعادة العيوب نفسها في جولة الاختبار القادمة.

## 2. المدخلات والمراجع والملفات المسموحة (قائمة مغلقة مبدئية)
- المدخلات/المراجع:
  - `docs/reports/TASK-056-formula-review-register.md` §7 (`R-1`…`R-15`)
  - `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md` (الأم) · تقرير الفحص الذي وردت فيه `R-1`…`R-15` (مصدر `EMP-006`/EMP-001)
  - `AGENTS.md` §2.2 · §2.3 · §2.7 · §2.30 · §2.37
- الملفات المسموح لـ`EMP-005` بقراءتها/تعديلها (قائمة مغلقة **مبدئية** — تُوسَّع عبر `EMP-008` بتعديل مسجَّل بعد قياس الوكيل):
  - **Business/Services:** `SupplierPaymentService.cs` · `CustomerReceiptService.cs` · `PurchaseService.cs` · `SalesService.cs` · `SalesReportService.cs` · `InventoryBatchService.cs` · `InventoryService.cs` · `InventoryAdjustmentService.cs` · `PurchaseReturnService.cs` · `ProductService.cs` (R-7) · أي خدمة يثبت القياس مساسها
  - **Business/Interfaces:** `IProductService.cs` · `ISalesReportDesktopService` المقابلة إن كانت في Business/Desktop interfaces → `TASK-066` — أي واجهة تنكسر بالقياس
  - **Models/DTO:** `PurchaseInvoice.cs` · `SupplierPayment` DTO/request (`Status`/`CashBoxId`) · أي DTO/كيان يثبت القياس مساسه (`R-1` · `R-2` · `R-12`)
  - **DataAccess:** `ReportDataTableHelper` (R-8) · `DbSeeder`/`DatabaseInitializer` (R-14 إن كان البذور في الباك-إند) · أي مستودع يثبت القياس مساسه
> أي ملف خارج هذه القائمة ممنوع. أي توسيع يُطلب من EMP-008 عبر EMP-001 ويُسجَّل في البطاقة قبل التنفيذ.

## 3. نطاق العمل (القائمة المعتمدة)
- **`R-1`** — سندات صرف الموردين: إضافة `Status`/`CashBoxId` إلى DTO + جعل الإنشاء `Posted` + تمرير `CashBoxId`.
- **`R-2`** — `CashBoxId`/`SupplierInvoiceNo` في طلب/خدمة فاتورة الشراء (`PurchaseInvoice`) + method في Model إن لزم.
- **`R-3`** — منع `CreateAsync`/`DeactivateAsync` المباشر في `InventoryBatchService`.
- **`R-4`** — تجميع كميات نفس الصنف قبل `IncreaseStockAsync`.
- **`R-5`** — تحقق `AddApplicationAsync` (تخصيص سند القبض).
- **`R-6`** — إزالة `CreateAndPostAsync` الميتة أو إصلاحها.
- **`R-7`** — إزالة `NotImplementedException` من `ProductService`/`IProductService`.
- **`R-8`** — تفريد أعمدة `ReportDataTableHelper`.
- **`R-9`** — فلتر `Status` للـ`CustomerReceiptApplications` في إلغاء فاتورة البيع.
- **`R-10`** — تنظيف فرع تعديل سند صرف مرحّل.
- **`R-11`** — تطبيع `DiscountRate` في `PurchaseReturn`.
- **`R-12`** — إزالة عضوي `ISalesReportDesktopService` الميتين (الجزء الخاص بالباك-إند إن وُجد؛ الباقي `TASK-066`).
- **`R-13`** — **قرار المالك (2026-12-18): تأجيل إلى V2 — إزالة من V1** (الميزة كانت Mock فقط بلا Stage B): أُرشفة 25 ملفاً في `docs/archive/deferred-v2-2026-12-18/` + تنظيف الإحالات في 5 ملفات (`Program.cs` · `frmMain.cs` · `frmMain.Designer.cs` · `MockInventoryData.cs` · `MockStockLedger.cs`) بواسطة `EMP-007`/`EMP-004` · **بانتظار حذف الملفات الـ25 من القرص والبناء/اختبار المالك** (المالك وحده — `docs/team/BUILD-POLICY.md`) — لا تغيير في حالة البطاقة. (كانت: فجوة نطاق حتى قرار المالك.)
- **`R-14`** — إصلاح بذور المحاكاة (`CashBoxId` غير فارغ للفواتير النقدية/المختلطة · اتساق السندات/الدفعات مع الأرصدة · `UnitCost` للبذور إن أمكن) — الجزء الباك-إند/البذور إن وُجد في نطاقه، والباقي `TASK-066`.
- **`R-15`** — ديون تُسجَّل للتوثيق (بلا إصلاح).
> أي بند كشف الفحص أنه أوسع من القائمة يُبلَّغ كطلب توسيع منفصل ولا يُنفَّذ هنا.
> **قيد حاكم:** لا تغيير هيكل ولا ترحيلات (`RULE-N216`/`RULE-N198`) — أي حاجة هيكلية تُبلَّغ للمالك.
> **قيد:** احترام المعاملات (`RULE-N213`/`N215`) و`Result` بلا استثناءات (`RULE-N006`).

## 4. مخرج العمل المطلوب (المسار)
- تعديلات داخل الملفات المغلقة فقط
- تقرير تسليم في المحادثة لـEMP-001: صف لكل `R-n` (مُصلَح / مؤجَّل / يحتاج توسيع) · الأدلة · ما لم يُتحقق منه
- EMP-008 يسجّل التقرير في سجل المراجعة §4 و`TASK-065` §11

## 5. خارج النطاق صراحةً (ممنوع)
- الشاشات والـMock (`Screens/**` · `Services/Mock/**`) — `TASK-066` (`EMP-004`)
- `R-13` بلا قرار مالك
- أي ترحيل أو `Migrations/**` أو `dotnet ef` أو أمر قاعدة بيانات (`RULE-N216`/`RULE-N198`)
- `SalesSystem.Tests/**` وأي اختبار آلي (`RULE-N115`)
- تشغيل التطبيق (المالك وحده — `RULE-N117`)
- أي ميزة جديدة أو إعادة هيكلة أو إصلاح جانبي
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001)
- `git add/commit/push` بلا موافقة مالك مكتوبة

## 6. معايير القبول القابلة للتحقق
- [ ] كل بند `R-1`…`R-12` و`R-14` إما **مُصلَح** أو موثَّق كطلب توسيع/قرار مالك؛ `R-13` مسجَّل كفجوة نطاق؛ `R-15` مسجَّل للتوثيق
- [ ] `R-1`: إنشاء سند صرف المورد يخرج `Posted` ومربوطاً بـ`CashBoxId`، وDTO يحمل `Status`/`CashBoxId`
- [ ] `R-2`: فاتورة الشراء تقبل/تربط `CashBoxId` و`SupplierInvoiceNo`
- [ ] `R-3`: لا مسار مباشر خارجي لـ`CreateAsync`/`DeactivateAsync` في `InventoryBatchService`
- [ ] `R-7`: صفر `NotImplementedException` في `ProductService`/`IProductService`
- [ ] بناء `dotnet build .\SalesSystem.slnx` = **0 Errors** (ينفّذه المسؤول عن أمر البناء حسب صلاحيته — وإلا يُبلَّغ للمالك)
- [ ] **0 Blocker** في مراجعة `EMP-006` المستقلة
- [ ] صفر ملفات خارج القائمة المغلقة (§2) وسجل التسليم يذكر الأدلة
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب)

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط |
| هل المهمة حساسة؟ | حساس — سندات صرف/فواتير شراء/دفعات/بذور بيانات |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اعتماد `R-1`…`R-15` النهائي |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للمتخصص المسؤول حسب بطاقته |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-18
> **نص قرار المالك (اقتباس حرفي):** «نفذ» (أمر المالك بإنشاء `TASK-063`…`TASK-066` وسجل القرارات `D-08` و`R-1`…`R-15` — سجل المراجعة §7)
> **نطاق القرار:** `R-1`…`R-15` معتمدة للإصلاح بما ورد في تقرير الفحص (سندات صرف الموردين تُرحَّل وتُربط بصندوق · فواتير الشراء تُربط بصندوق · منع إنشاء/حذف الدفعات المباشر · تجميع الزيادة · تحقق تخصيص سند القبض · إزالة/إصلاح `CreateAndPostAsync` · إزالة `NotImplementedException` · تفريد أعمدة `DataTable` · فلتر حالة السند في حارس الإلغاء · تنظيف تعديل سند الصرف المرحّل · تطبيع `DiscountRate` · إزالة عضوي تقارير المبيعات الميتين · `R-13` كفجوة نطاق حتى قرار المالك · إصلاح بذور المحاكاة `R-14` · ديون `R-15` للتوثيق).
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-18 | — | `PLANNED` | EMP-008 | إنشاء البطاقة بأمر المالك «نفذ» (2026-12-18) واعتماد EMP-001 — `R-1`…`R-15` |
| 2026-12-18 | `PLANNED` | `AWAITING_OWNER_APPROVAL` | EMP-008 | التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي (0B/0M/12 مغلق) — **البناء واختبار المالك معلّقان** |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-18 | تنفيذ وإغلاق ملاحظات المراجعة (موجات 3/4) | EMP-005 + مراجعة EMP-006 | ✅ أُغلقت كل الـMajor/Minor — تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** | `R-1`…`R-12` صارت «مُصلَح — بانتظار البناء/اختبار المالك» (سجل المراجعة §7) · Minorان متبقيان خارج البنود سُجِّلا في §7 · البناء واختبار المالك معلّقان |
| 2026-12-18 | إغلاق Minor #1 (خارج البنود) — فشل `ReserveAsync(InventoryTransaction)` الصامت | backend-architect + مراجعة `code-reviewer` مستقلة | ✅ مُصلَح في 5 خدمات/10 مواضع: `PurchaseReturnService` · `InventoryAdjustmentService` · `SalesService` · `PurchaseService` · `SalesReturnService` — مراجعة مستقلة **0 Blocker · 0 Major · 0 Minor** + Security Pass **0/0/0** | بانتظار البناء/اختبار المالك — **الحالة بلا تغيير** (`AWAITING_OWNER_APPROVAL` · القانونية في `INDEX.md`: `in-progress`) · سجل المراجعة §7 Minor #1 |
| 2026-12-18 | قرار المالك `R-13` — تأجيل إلى V2 وإزالة من V1 | `EMP-008` (توثيق) · أرشفة `EMP-007` · تنظيف `EMP-004` (`ui-agent`) | ✅ القرار موثَّق: ميزة الجرد/التحويل المخزني (Mock فقط) و`frmInventory` مؤجَّلة إلى V2 — لا Stage B · أُرشفت 25 ملفاً في `docs/archive/deferred-v2-2026-12-18/` (+ `README` · `ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md`) · نُظِّفت الإحالات في 5 ملفات: `Program.cs` · `frmMain.cs` · `frmMain.Designer.cs` · `MockInventoryData.cs` · `MockStockLedger.cs` | ⏳ **بانتظار حذف الملفات الـ25 من القرص ثم البناء/اختبار المالك** (المالك وحده — `docs/team/BUILD-POLICY.md` · مربوطة في `docs/team/README.md`) · ملاحظة غير حاجزة: تعليق في `frmProductSelection.cs:64` ما زال يذكر `frmInventory` (خارج القائمة المغلقة) · **حالة البطاقة بلا تغيير** (`AWAITING_OWNER_APPROVAL` · القانونية `in-progress`) |
| 2026-12-18 | التحقق النهائي — الحذف والبناء والمراجعة المستقلة | EMP-008 (توثيق) · `code-reviewer` مستقل | ✅ حُذفت **43 ملفاً** (`Deleted: 43 files`: 18 `TASK-057` + 25 `R-13`) · البناء النهائي **0 Errors / 112 Warning(s)** · مراجعة نهائية مستقلة **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ 0 Error(s) · 112 Warning(s) (exit 0) · بناء 1 (1 Error CS0117 في `MockReportDesktopService.cs(216)`) أُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · إصلاحات Minor كودية في 5 ملفات: `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · الأرشيفان مكتملان: 18 `docs/archive/dead-code-2026-12-18/` + 25 `docs/archive/deferred-v2-2026-12-18/` · **الحالة القانونية في `INDEX.md`: `awaiting-owner`** — **بانتظار اختبار/اعتماد المالك** |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | `TASK-065` (إصلاحات `R-1`…`R-12` backend/نماذج/بيانات) — سُلِّمت مع موجة `TASK-063`…`TASK-066` · مراجعتان مستقلتان (0B/3M/6m و0B/2M/8m) · أُغلقت كل الـMajor/Minor · تحقق `EMP-006` النهائي **0B/0M/12 مغلق** |
| الملفات المتغيرة | الخدمات/النماذج/البيانات كما في §2 (كما ورد في إبلاغ EMP-001) — **لا إضافات خارج القائمة المغلقة المبدئية (§2)** |
| ما تم التحقق منه (بالأمر/المخرج) | مراجعات `EMP-006` (قراءة فقط) — لا مخرج بناء من EMP-008 |
| ما لم يُتحقق منه | **البناء لم يُشغَّل بعد** (معلّق) · **اختبار المالك** · اعتماد المالك النهائي |
| المخاطر / العوائق المفتوحة | `R-13` فجوة نطاق بانتظار قرار مالك · `R-15` ديون موثقة · Minorان متبقيان خارج البنود — **أشهرهما: فشل تسلسل الحركة الصامت في `PurchaseReturnService`/`InventoryAdjustmentService` عند فشل `ReserveAsync` للحركة** (سجل المراجعة §7) · البناء معلّق |
| رابط/مرجع تقرير QA (إن وُجد) | تحقق `EMP-006` النهائي — 0B/0M/12 مغلق |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-056-formula-review-register.md` |
| تحديث إضافي — 2026-12-18 (إغلاق Minor #1) | أُصلح فشل `ReserveAsync(InventoryTransaction)` الصامت (Minor #1 خارج البنود — سجل المراجعة §7) في 5 خدمات/10 مواضع: `PurchaseReturnService` · `InventoryAdjustmentService` · `SalesService` · `PurchaseService` · `SalesReturnService` · مراجعة `code-reviewer` مستقلة: **0 Blocker · 0 Major · 0 Minor** + Security Pass **0/0/0** · **البناء واختبار المالك لا يزالان معلّقين** — لا تغيير في حالة البطاقة (`AWAITING_OWNER_APPROVAL` · القانونية في `INDEX.md`: `in-progress`) |
| تحديث إضافي — 2026-12-18 (`R-13`) | قرار المالك (2026-12-18): **تأجيل ميزة الجرد/التحويل المخزني (Mock فقط) و`frmInventory` إلى V2 — إزالة من V1** (لا Stage B) · أُرشيف 25 ملفاً بواسطة `EMP-007` في `docs/archive/deferred-v2-2026-12-18/` (+ `README` · `ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md`) · تنظيف الإحالات بواسطة `ui-agent` في 5 ملفات: `Program.cs` · `frmMain.cs` · `frmMain.Designer.cs` · `MockInventoryData.cs` · `MockStockLedger.cs` · **لا حذف من القرص بعد:** حذف الملفات الـ25 والبناء/الاختبار معلّقان على المالك (`docs/team/BUILD-POLICY.md` · مربوطة في `docs/team/README.md`) · ملاحظة غير حاجزة: تعليق في `frmProductSelection.cs:64` ما زال يذكر `frmInventory` (خارج القائمة المغلقة) · **لا تغيير في حالة البطاقة** (`AWAITING_OWNER_APPROVAL` · القانونية في `INDEX.md`: `in-progress`) |
| تحديث إضافي — 2026-12-18 (التحقق النهائي: الحذف والبناء والمراجعة) | حُذفت **43 ملفاً** من القرص (`Deleted: 43 files`: 18 `TASK-057` + 25 `R-13`) · الأرشيفان مكتملان: 18 ملفاً `docs/archive/dead-code-2026-12-18/` + 25 ملفاً `docs/archive/deferred-v2-2026-12-18/` · **البناء النهائي بعد كل التعديلات:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 112 Warning(s)** (exit 0) · بناء 1 (قبل الإصلاح): 1 Error CS0117 `MockReportDesktopService.cs(216)` — أُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · **مراجعة نهائية مستقلة (`code-reviewer`):** **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · إصلاحات Minor كودية (5 ملفات): `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · **دَين توثيقي غير حاجز (للمالك/الـOrchestrator — ليس عيب كود ولا يمنع commit):** `docs/MOCK-COVERAGE.md:111,115,127,162` قديم (95 شاشة / 33 عقداً / صفوف R-13 / `frmPurchaseCurrency` / `IStocktaking`/`IWarehouseTransfer` — صلاحية كتابة الملف فارغة) · `AGENTS.md` §2.20/§9 أعداد وإدراج `RULE-N226`/`RULE-N227` · `.opencode/agents/implement-agent.md:94` · `docs/Inventory.md:880` · أعداد F-005/F-007/`MangeSubaggentsAndTracProgress.md` · سياسات موثَّقة: `docs/team/BUILD-POLICY.md` (+§0) · `docs/team/READY-FOR-TEST-POLICY.md` · `docs/team/README.md` · إصلاح prompt `agent-maintainer` + السماح الضيق `dotnet build *` في `orchestrator.md`/`implement-agent.md` · **الحالة:** `AWAITING_OWNER_APPROVAL` (`INDEX.md`: `awaiting-owner`) — **بانتظار اختبار/اعتماد المالك — لا تغيير إلى مغلقة** |

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- الشقيقة: `docs/TASKS/TASK-066-remaining-defects-desktop.md` (الشاشات والـMock)
- السجل: `docs/reports/TASK-056-formula-review-register.md` (§7 `R-1`…`R-15`)
