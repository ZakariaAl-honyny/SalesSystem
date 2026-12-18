# TASK-066 — إصلاح بقية أخطاء الكود — الشاشات والـMock

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-066` |
| العنوان | إصلاح بقية أخطاء الكود — الشاشات والـMock (R-1 · R-2 · R-12 · R-14) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** + **البناء النهائي 0 Errors / 112 Warning(s)** + **مراجعة نهائية مستقلة 0 Blocker · 0 Major · 1 Minor وثائقي** («مقبول مع ملاحظات») — **بانتظار اختبار/اعتماد المالك** (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `PLANNED` |
| الأولوية | عالية |
| الحساسية | حساس (اختيار صندوق في سندات الصرف وفواتير الشراء · بذور المحاكاة) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-18 |
| آخر تحديث | 2026-12-18 |
| مسار المخرج | تقرير تسليم في المحادثة لـEMP-001 — يُسجَّل في `docs/reports/TASK-056-formula-review-register.md` §4/§7 و`TASK-066` §11 عبر EMP-008 |

## 1. الهدف / المشكلة
استكمال الإصلاحات المعتمدة `R-1`…`R-15` على جهة الواجهة والمحاكاة: اختيار الصندوق وإرسال `CashBoxId` في `frmSupplierPaymentDialog` و`frmAddUpdatePurchaseInvoice` وإرسال `SupplierInvoiceNo`، تنظيف الدوال الميتة في عقد تقارير المبيعات، وإصلاح بذور المحاكاة (فجوات بذور المحاكاة الموثّقة في `TASK-062` — `CashBoxId` غير فارغ للفواتير النقدية/المختلطة · اتساق السندات/الدفعات مع الأرصدة · `UnitCost` للبذور إن أمكن) مع تكافؤ الـMock مع تغييرات `R-1`/`R-2`.

## 2. المدخلات والمراجع والملفات المسموحة (قائمة مغلقة مبدئية)
- المدخلات/المراجع:
  - `docs/reports/TASK-056-formula-review-register.md` §7 (`R-1`…`R-15` + فجوات بذور المحاكاة)
  - `docs/TASKS/TASK-065-remaining-defects-backend.md` (الباك-إند — تعتمد عليه الواجهة في العقود)
  - `docs/TASKS/TASK-062-fix-report-mocks-parity.md` (سياق تكافؤ الـMock)
  - `AGENTS.md` §2.8/§2.12 · §2.16/§2.37 (`RULE-N167`) · §2.21 · §2.36…§2.40
- الملفات المسموح لـ`EMP-004` بقراءتها/تعديلها (قائمة مغلقة **مبدئية** — تُوسَّع عبر `EMP-008` بتعديل مسجَّل بعد قياس الوكيل):
  - **الشاشات:** `frmSupplierPaymentDialog.cs` (+Designer) — اختيار الصندوق وإرسال `CashBoxId` + عرض `Status`/`CashBoxId` إن لزم · `frmAddUpdatePurchaseInvoice.cs` (+Designer) — اختيار الصندوق وإرسال `CashBoxId` + `SupplierInvoiceNo` · `frmListSupplierPayments.cs` (+Designer) عند اللزوم
  - **عقد تقارير المبيعات:** `Services/Interfaces/ISalesReportDesktopService.cs` وأي `Direct`/`Mock` ينكسر بحذف العضوين الميتين (`R-12`)
  - **الـMock والبذور:** `Services/Mock/MockSupplierPaymentDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockPurchasesData.cs` · `MockRequestsData.cs`/`MockData.cs` (بذور الفواتير/السندات/الدفعات — بعد القياس) · `MockSalesReportDesktopService.cs` (R-12/R-14 عند اللزوم)
  - **إضافات سُجِّلت لإغلاق النطاق بعد التسليم:** `Services/Mock/MockSupplierPaymentsData.cs` · `MockCashBoxReportDesktopService.cs` · `MockFinancialReportDesktopService.cs` · `MockData.cs` · ملفات `*.Designer.cs` للشاشات المعدَّلة (`frmSupplierPaymentDialog` · `frmAddUpdatePurchaseInvoice` · `frmListSupplierPayments`)
> أي ملف خارج هذه القائمة ممنوع. أي توسيع يُطلب من EMP-008 عبر EMP-001 ويُسجَّل في البطاقة قبل التنفيذ.

## 3. نطاق العمل (القائمة المعتمدة)
- **`R-1` (واجهة):** اختيار الصندوق في `frmSupplierPaymentDialog` وإرسال `CashBoxId` + عرض `Status`/`CashBoxId` إن لزم.
- **`R-2` (واجهة):** اختيار الصندوق في `frmAddUpdatePurchaseInvoice` وإرسال `CashBoxId` + `SupplierInvoiceNo`.
- **`R-12` (واجهة):** حذف/تنظيف الدوال الميتة إن لزم في `ISalesReportDesktopService` وما يتبعها.
- **`R-14` (بذور المحاكاة):** `CashBoxId` غير فارغ للفواتير النقدية/المختلطة · اتساق السندات/الدفعات مع الأرصدة · `UnitCost` للبذور إن أمكن.
- **تكافؤ الـMock** مع تغييرات `R-1`/`R-2` (بما فيها رفض/قبول `Status`/`CashBoxId` — `RULE-N167`).
> **قيد حاكم:** لا تعديل `Business/**`/`Models/**`/`DataAccess/**` — أي نقص في عقد `TASK-065` يُبلَّغ لـEMP-001.
> لا إعادة تصميم شاشة ولا تغيير تخطيط/ألوان غير مطلوب.

## 4. مخرج العمل المطلوب (المسار)
- تعديلات داخل الملفات المغلقة فقط
- تقرير تسليم في المحادثة لـEMP-001: صف لكل `R-n` (مُصلَح / مؤجَّل) · البذور المعدَّلة · ما لم يُتحقق منه
- EMP-008 يسجّل التقرير في سجل المراجعة §4 و`TASK-066` §11

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem.Business/**` · `Models/**` · `DataAccess/**` · `DTO/**` · `Migrations/**` (`TASK-065`/`EMP-005`)
- `SalesSystem.Tests/**` وأي اختبار آلي (`RULE-N115`)
- تشغيل التطبيق (المالك وحده — `RULE-N117`)
- أي ميزة جديدة أو إعادة تصميم أو إصلاح جانبي
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001)
- `git add/commit/push` بلا موافقة مالك مكتوبة

## 6. معايير القبول القابلة للتحقق
- [ ] `frmSupplierPaymentDialog` تُرسل `CashBoxId` المختار وتُظهر `Status`/`CashBoxId` إن لزم
- [ ] `frmAddUpdatePurchaseInvoice` تُرسل `CashBoxId` المختار و`SupplierInvoiceNo`
- [ ] `ISalesReportDesktopService` صار خالياً من العضوين الميتين وما يتبعهما من Direct/Mock
- [ ] بذور المحاكاة: صفر فاتورة نقدية/مختلطة بلا `CashBoxId` · السندات/الدفعات متسقة مع الأرصدة · `UnitCost` مضبوط للبذور إن أمكن
- [ ] الـMock متكافئ مع تغييرات `R-1`/`R-2`
- [ ] بناء `dotnet build .\SalesSystem.slnx` = **0 Errors** (ينفّذه المسؤول عن أمر البناء حسب صلاحيته — وإلا يُبلَّغ للمالك)
- [ ] **0 Blocker** في مراجعة `EMP-006` المستقلة
- [ ] صفر ملفات خارج القائمة المغلقة (§2) وسجل التسليم يذكر الأدلة
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب)

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط |
| هل المهمة حساسة؟ | حساس — صندوق/سند صرف/فاتورة شراء وبذور |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للمتخصص المسؤول حسب بطاقته |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-18
> **نص قرار المالك (اقتباس حرفي):** «نفذ» (أمر المالك بإنشاء `TASK-063`…`TASK-066` وسجل القرارات `D-08` و`R-1`…`R-15` — سجل المراجعة §7)
> **نطاق القرار:** `R-1` و`R-2` و`R-12` و`R-14` على الواجهة والـMock + تكافؤ Mock مع تغييرات `R-1`/`R-2`.
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-18 | — | `PLANNED` | EMP-008 | إنشاء البطاقة بأمر المالك «نفذ» (2026-12-18) واعتماد EMP-001 |
| 2026-12-18 | `PLANNED` | `AWAITING_OWNER_APPROVAL` | EMP-008 | التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي (0B/0M/12 مغلق) — **البناء واختبار المالك معلّقان** |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-18 | تنفيذ وإغلاق ملاحظات المراجعة (موجات 3/4) | EMP-004 + مراجعة EMP-006 | ✅ أُغلقت كل الـMajor/Minor — تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** | Minor خارج البنود متبقٍ: صيغة ألوان موروثة في مصمّم شراء (سُجِّل في سجل المراجعة §7) · البناء واختبار المالك معلّقان |
| 2026-12-18 | إغلاق Minor #1 (خارج البنود — باك-إند) | backend-architect + مراجعة `code-reviewer` مستقلة | ✅ فشل `ReserveAsync(InventoryTransaction)` الصامت أُغلق في الباك-إند — 5 خدمات/10 مواضع (`PurchaseReturnService` · `InventoryAdjustmentService` · `SalesService` · `PurchaseService` · `SalesReturnService`) · مراجعة مستقلة **0B/0M/0m** + Security Pass **0/0/0** | **بلا تغيير في هذه البطاقة** (`EMP-004` لم يُلمس) · Minor الباقٍ مفتوح: صيغة ألوان موروثة في مصمّم شراء · البناء واختبار المالك معلّقان |

| 2026-12-18 | تنظيف إحالات إزالة `R-13` (Desktop/Mock) | EMP-008 (توثيق) · `EMP-004` (`ui-agent`) | ✅ ضمن قرار المالك (2026-12-18) بتأجيل ميزة الجرد/التحويل المخزني (Mock فقط) و`frmInventory` إلى V2 وإزالتها من V1: نُظِّفت قائمة `frmMain` (إزالة عنصر `msbtnInventory` و`ApplyStageGate`) في `frmMain.cs`/`frmMain.Designer.cs` · أُزيلت تسجيلات DI لعقدين + 7 نماذج من `Program.cs` · أُزيلت بذور Stocktakings/WarehouseTransfers من `MockInventoryData.cs` و`MockStockLedger.cs` (5 ملفات إجمالاً) | ⏳ **بانتظار حذف الملفات الـ25 من القرص والبناء/اختبار المالك** (`docs/team/BUILD-POLICY.md` · مربوطة في `docs/team/README.md`) · ملاحظة غير حاجزة: تعليق في `frmProductSelection.cs:64` ما زال يذكر `frmInventory` (خارج القائمة المغلقة) · **حالة البطاقة بلا تغيير** (`AWAITING_OWNER_APPROVAL` · القانونية `in-progress`) |
| 2026-12-18 | التحقق النهائي — الحذف والبناء والمراجعة المستقلة | EMP-008 (توثيق) · `code-reviewer` مستقل | ✅ حُذفت **43 ملفاً** (`Deleted: 43 files`: 18 `TASK-057` + 25 `R-13`) · البناء النهائي **0 Errors / 112 Warning(s)** · مراجعة نهائية مستقلة **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ 0 Error(s) · 112 Warning(s) (exit 0) · بناء 1 (1 Error CS0117 في `MockReportDesktopService.cs(216)`) أُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · إصلاحات Minor كودية في 5 ملفات: `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · الأرشيفان مكتملان: 18 `docs/archive/dead-code-2026-12-18/` + 25 `docs/archive/deferred-v2-2026-12-18/` · **الحالة القانونية في `INDEX.md`: `awaiting-owner`** — **بانتظار اختبار/اعتماد المالك** |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | `TASK-066` (شاشات/بذور Mock + سند الصرف) — سُلِّمت مع موجة `TASK-063`…`TASK-066` · مراجعتان مستقلتان (0B/3M/6m و0B/2M/8m) · أُغلقت كل الـMajor/Minor · تحقق `EMP-006` النهائي **0B/0M/12 مغلق** |
| الملفات المتغيرة | الشاشات والـMock كما في §2 + **إضافات سُجِّلت في §2:** `MockSupplierPaymentsData.cs` · `MockCashBoxReportDesktopService.cs` · `MockFinancialReportDesktopService.cs` · `MockData.cs` · ملفات `*.Designer.cs` |
| ما تم التحقق منه (بالأمر/المخرج) | مراجعات `EMP-006` (قراءة فقط) — لا مخرج بناء من EMP-008 |
| ما لم يُتحقق منه | **البناء لم يُشغَّل بعد** (معلّق) · **اختبار المالك** · اعتماد المالك النهائي |
| المخاطر / العوائق المفتوحة | Minor خارج البنود: صيغة ألوان موروثة في مصمّم شراء (سجل المراجعة §7) · البناء معلّق · **تحديث 2026-12-18:** Minor #1 (فشل `ReserveAsync` الصامت) أُغلق في الباك-إند بواسطة `backend-architect` (5 خدمات/10 مواضع) بانتظار البناء/اختبار المالك — لا يخصّ هذه البطاقة · Minor صيغة الألوان الموروثة في مصمّم الشراء **يبقى مفتوحاً** |
| رابط/مرجع تقرير QA (إن وُجد) | تحقق `EMP-006` النهائي — 0B/0M/12 مغلق |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-056-formula-review-register.md` |
| تحديث إضافي — 2026-12-18 (إغلاق Minor #1) | Minor #1 (فشل `ReserveAsync(InventoryTransaction)` الصامت) أُغلق في الباك-إند بواسطة `backend-architect` — 5 خدمات/10 مواضع (`PurchaseReturnService` · `InventoryAdjustmentService` · `SalesService` · `PurchaseService` · `SalesReturnService`) · مراجعة `code-reviewer` مستقلة: **0B/0M/0m** + Security Pass **0/0/0** · بانتظار البناء/اختبار المالك · **يبقى مفتوحاً:** Minor صيغة الألوان الموروثة في مصمّم الشراء · لا تغيير في حالة البطاقة (`AWAITING_OWNER_APPROVAL` · القانونية في `INDEX.md`: `in-progress`) |
| تحديث إضافي — 2026-12-18 (`R-13`) | ضمن قرار المالك بتأجيل الجرد/التحويل المخزني (Mock فقط) و`frmInventory` إلى V2 وإزالتهما من V1: `ui-agent` (`EMP-004`) نظّف 5 ملفات — `frmMain.cs`/`frmMain.Designer.cs` (إزالة عنصر القائمة `msbtnInventory` و`ApplyStageGate`) · `Program.cs` (إزالة تسجيل DI لعقدين + 7 نماذج) · `MockInventoryData.cs`/`MockStockLedger.cs` (إزالة بذور Stocktakings/WarehouseTransfers وتحديث تعليقات XML) · أُرشفت 25 ملفاً بواسطة `EMP-007` في `docs/archive/deferred-v2-2026-12-18/` (+ `README` · `ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md`) · **لا حذف من القرص بعد** — إجراء المالك: حذف 43 ملفاً (25 `R-13` + 18 `TASK-057`) ثم البناء/الاختبار (`docs/team/BUILD-POLICY.md` · مربوطة في `docs/team/README.md`) · ملاحظة غير حاجزة: تعليق في `frmProductSelection.cs:64` ما زال يذكر `frmInventory` (خارج القائمة المغلقة) · **لا تغيير في حالة البطاقة** (`AWAITING_OWNER_APPROVAL` · القانونية في `INDEX.md`: `in-progress`) |
| تحديث إضافي — 2026-12-18 (التحقق النهائي: الحذف والبناء والمراجعة) | حُذفت **43 ملفاً** من القرص (`Deleted: 43 files`: 18 `TASK-057` + 25 `R-13`) · الأرشيفان مكتملان: 18 ملفاً `docs/archive/dead-code-2026-12-18/` + 25 ملفاً `docs/archive/deferred-v2-2026-12-18/` · **البناء النهائي بعد كل التعديلات:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 112 Warning(s)** (exit 0) · بناء 1 (قبل الإصلاح): 1 Error CS0117 `MockReportDesktopService.cs(216)` — أُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · **مراجعة نهائية مستقلة (`code-reviewer`):** **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · إصلاحات Minor كودية (5 ملفات): `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · **دَين توثيقي غير حاجز (للمالك/الـOrchestrator — ليس عيب كود ولا يمنع commit):** `docs/MOCK-COVERAGE.md:111,115,127,162` قديم (95 شاشة / 33 عقداً / صفوف R-13 / `frmPurchaseCurrency` / `IStocktaking`/`IWarehouseTransfer` — صلاحية كتابة الملف فارغة) · `AGENTS.md` §2.20/§9 أعداد وإدراج `RULE-N226`/`RULE-N227` · `.opencode/agents/implement-agent.md:94` · `docs/Inventory.md:880` · أعداد F-005/F-007/`MangeSubaggentsAndTracProgress.md` · سياسات موثَّقة: `docs/team/BUILD-POLICY.md` (+§0) · `docs/team/READY-FOR-TEST-POLICY.md` · `docs/team/README.md` · إصلاح prompt `agent-maintainer` + السماح الضيق `dotnet build *` في `orchestrator.md`/`implement-agent.md` · **الحالة:** `AWAITING_OWNER_APPROVAL` (`INDEX.md`: `awaiting-owner`) — **بانتظار اختبار/اعتماد المالك — لا تغيير إلى مغلقة** |

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- المصدر (الباك-إند): `docs/TASKS/TASK-065-remaining-defects-backend.md`
- سياق الـMock: `docs/TASKS/TASK-062-fix-report-mocks-parity.md`
- السجل: `docs/reports/TASK-056-formula-review-register.md` (§7 `R-1`…`R-15`)
