# TASK-081 — سندات صرف الموردين: الشاشة الموحّدة `frmCRUDSupplierPaymentsMaster` + إصلاح منطق التخصيص/الإلغاء + تقرير المشتريات

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-081` |
| العنوان | سندات صرف الموردين — الشاشة الموحّدة `frmCRUDSupplierPaymentsMaster` + إصلاح منطق التخصيص/الإلغاء + تقرير المشتريات (TASK-081) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | **حساس** — مالية/فواتير/سندات (ضوابط مرتفعة) — **بلا تعديل هيكل قاعدة بيانات ولا ترحيلات** |
| الموظف الأساسي | `backend-architect` (الباك-إند) · `ui-agent` (Mock + التحقق الشاشة) · `implement-agent` (`ReportRepository`) — كلٌّ داخل طبقه |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) · `mock-qa` (قراءة فقط — تصديق تغطية الوضع التجريبي) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-24 |
| آخر تحديث | 2026-12-24 |
| مسار المخرج | `docs/TASKS/TASK-081-supplier-payments-master-logic-fix.md` (هذه البطاقة) + الملفات المعدَّدة (§4) + صف `TASK-081` في `docs/TASKS/INDEX.md` |

> **ملخص النتيجة (2026-12-24):** أُغلقت عيوب المراجعة الأولى والثانية (`B1`/`B2` Blocker · `M1`/`M2`/`M3`/`m4` · Major #1/#2/#3 + ف-4-ب · Minor) — البناء النهائي **0 Error(s) · 123 Warning(s)** · مراجعة `code-reviewer` الجولة الثانية (النهائية) **PASS — 0 Blocker · 0 Major · 3 Minor (قديمة/خارج النطاق) · 3 Nit** + Security Pass **0/0/0** · تصديق `mock-qa` لوحدة سندات صرف الموردين **`مؤهل للمراجعة`** (`ف-4` مغلقة — 2026-12-24 — TASK-081) · ⏳ بانتظار اختبار/اعتماد المالك والرفع (`RULE-N232`/`RULE-N244`). الحالة تبقى `AWAITING_OWNER_APPROVAL` / `awaiting-owner`.

## 1. الهدف / المشكلة

تصحيح منطق (Logic) شاشة سندات صرف الموردين الجديدة `frmCRUDSupplierPaymentsMaster` وما يرتبط بها في الباك-إند والـMock، بعد مراجعة مستقلة بـ`code-reviewer`، وإغلاق جميع العيوب، ثم تحديث التوثيق القديم، دون أي commit/push قبل سؤال المالك.

**جوهر العيب المركزي (B1/B2 — احتساب مزدوج):** `SupplierPaymentService.CreateAsync` كان يزيد `PurchaseInvoice.PaidAmount` بمبلغ السند المرتبط، بينما `PartyBalanceCalculator`/`CashMovementCalculator` يخصمان السندات مرة أخرى (رصيد 200 بدل 600؛ صندوق مختلط 1000 بدل 700). الإصلاح: `PaidAmount`/`RemainingAmount` المخزَّنان = «المدفوع عند إنشاء الفاتورة فقط»؛ والقيم الفعلية = المخزَّن + مجموع `SupplierPaymentApplications.AppliedAmount` للسندات `Posted` فقط عبر بيت واحد جديد `Business/Helpers/SupplierPaymentApplicationCalculator.cs` — يستهلكه `PurchaseService.GetByIdAsync/GetAllAsync` و`SupplierPaymentService.CreateAsync` (التحقق من المتبقي الفعلي) و`PurchaseReportService.GetPurchasesBySupplierAsync`.

**الطلب/المرجع:** أمر المهمة الصادر عن المالك (نصّه الحرفي في §8) — الحساسية مالية/فواتير/سندات، وبلا مسّ لهيكل قاعدة البيانات أو ترحيلات (`RULE-N198`/`RULE-N216`).

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- المدخلات/المراجع: `AGENTS.md` (منها `RULE-N169`…`RULE-N172` · `RULE-N198` · `RULE-N213` · `RULE-N216` · `RULE-N230`/`RULE-N231`) · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/MOCK-COVERAGE.md` · `docs/team/DIRECTION-PROTOCOL.md`.
- الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة — وفق ما ورد في تقرير المهمة):
  - **Business:** `Helpers/SupplierPaymentApplicationCalculator.cs` (جديد) · `Services/SupplierPaymentService.cs` · `Services/PurchaseService.cs` · `Services/PurchaseReportService.cs` · `Services/SupplierPaymentApplicationService.cs` · `Helpers/PartyBalanceCalculator.cs` (تعليق)
  - **DataAccess:** `Repositories/ReportRepository.cs` (`GetPurchasesReportAsync` فقط — توسيع نطاق بموافقة المالك §8)
  - **Desktop:** `Services/Mock/MockSupplierPaymentsData.cs` · `MockSupplierPaymentDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockPurchaseReportDesktopService.cs` · `MockReportDesktopService.cs` (`GetPurchasesAsync` فقط — توسيع نطاق بموافقة المالك §8)
  - **حزمة الشاشة الموحّدة (غير المرفوعة بعد — تُرفع في الكومِت نفسه):** `Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.{cs,Designer.cs,resx}` + حذف الستة القديمة + `Program.cs` + `frmMain.cs` + `DocumentTextHelper.cs` + `ISupplierPaymentDesktopService.cs` + `DirectSupplierPaymentService.cs` + `frmPurchaseInvoiceSelection.cs/.Designer.cs`
  - **التوثيق:** `docs/TASKS/TASK-081-supplier-payments-master-logic-fix.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` (صف `TASK-081` فقط)

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-001/المالك وتُسجَّل في §9 قبل التنفيذ (`RULE-N230`/`RULE-N229`). **المكبدات (`Services/Mock/**`) لم تُعدَّل افتراضياً — عُدِّلت لأنها جزء من نطاق هذه المهمة وتكافؤها مطلوب (§8) (`RULE-N231`).**

## 3. نطاق العمل

- **بند 1 — الطبقات:** Business + DataAccess (قراءة فقط لتقرير المشتريات) + Desktop (Mock + شاشة/منتقي فاتورة — ضمن حزمة الشاشة الموحّدة `frmCRUDSupplierPaymentsMaster`) + توثيق.
- **بند 2 — الموظفون:** `backend-architect` (الباك-إند) · `ui-agent` (Mock + التحقق الشاشة) · `implement-agent` (`ReportRepository`) · `code-reviewer` و`mock-qa` (قراءة فقط) · `task-coordinator`/`archive-documentation-officer`/`agent-maintainer` (توثيق).
- **بند 3 — إغلاق العيوب (المراجعة الأولى والثانية):** التفصيل الكامل في §13 (العيوب المُغلقة).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. **لا تعديل هيكل قاعدة بيانات ولا ترحيلات.**

## 4. مخرج العمل المطلوب (المسار)

- بطاقة `docs/TASKS/TASK-081-supplier-payments-master-logic-fix.md` (هذا الملف — وفق `docs/team/TASK-CARD-TEMPLATE.md`).
- صف `TASK-081` في `docs/TASKS/INDEX.md` (بعد صف `TASK-080` — بلا مسّ أي صف آخر).
- الملفات المعدَّدة (للتوثيق — القائمة في §2):
  - **Business:** `Helpers/SupplierPaymentApplicationCalculator.cs` (جديد) · `Services/SupplierPaymentService.cs` · `Services/PurchaseService.cs` · `Services/PurchaseReportService.cs` · `Services/SupplierPaymentApplicationService.cs` · `Helpers/PartyBalanceCalculator.cs` (تعليق)
  - **DataAccess:** `Repositories/ReportRepository.cs` (`GetPurchasesReportAsync` فقط — توسيع معتمد)
  - **Desktop:** `Services/Mock/MockSupplierPaymentsData.cs` · `MockSupplierPaymentDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockPurchaseReportDesktopService.cs` · `MockReportDesktopService.cs` (`GetPurchasesAsync` فقط — توسيع معتمد)
  - **حزمة الشاشة الموحّدة غير المرفوعة بعد (تُرفع في الكومِت نفسه):** `Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.{cs,Designer.cs,resx}` + حذف الستة القديمة + `Program.cs` + `frmMain.cs` + `DocumentTextHelper.cs` + `ISupplierPaymentDesktopService.cs` + `DirectSupplierPaymentService.cs` + `frmPurchaseInvoiceSelection.cs/.Designer.cs`

## 5. خارج النطاق صراحةً (ممنوع)

- **هيكل قاعدة البيانات والترحيلات:** أي `DROP`/`ALTER`/إعادة تسمية/تغيير نوع · `SalesSystem.DataAccess/Migrations/**` · `dotnet ef` (`RULE-N198`/`RULE-N216`) — **لا تعديل هيكل ولا ترحيل في هذه المهمة**.
- **الخدمات الثلاث الأخرى بنفس نمط `CancelAsync`** (`SalesService` · `SalesReturnService` · `PurchaseReturnService`): **لا تُصلَح في TASK-081** — قرار المالك: أصلح `PurchaseService` فقط وسجّل الثلاثة (§8) — انظر §14.
- اختبارات آلية / `dotnet test` / `dotnet run` (`RULE-N115`/`RULE-N117`).
- `git add` / `commit` / `push` بلا موافقة المالك الصريحة (`RULE-N232`/`RULE-N233`/`RULE-N244`) — الكومِت واحد مستقل بعد الموافقة.
- حذف أو إعادة كتابة أي سجل قائم في `docs/**` أو إعادة ترقيم أي بطاقة.
- `docs/CHANGELOG.md` · `docs/archive/**` · `docs/team/**` · `.opencode/**` · `opencode.json` (خارج نطاق EMP-008).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [x] `B1`/`B2` مغلقان: `PaidAmount/RemainingAmount` المخزَّنان = «المدفوع عند إنشاء الفاتورة فقط»، والقيم الفعلية تُحسب عبر البيت الواحد `Business/Helpers/SupplierPaymentApplicationCalculator.cs` (`المخزَّن + مجموع SupplierPaymentApplications.AppliedAmount` للسندات `Posted` فقط) — بلا احتساب مزدوج.
- [x] `M1` مغلق: فحص تكرار رقم السند بـ`AnyIgnoreFiltersAsync` (يشمل السند الملغى — الفهرس الفريد `IX_SupplierPayments_PaymentNo` يغطيه) ⇒ رسالة «رقم سند الصرف مستخدم بالفعل» بلا استثناء SQL.
- [x] `M2` مغلق: `CancelAsync` لم يعد يحذف `SupplierPaymentApplications` ولا يعدّل الفاتورة (`payment.Cancel()` فقط) + قراءة السند بـ`FirstOrDefaultIgnoreFiltersAsync` («سند الصرف ملغي بالفعل.») + `DeleteAsync` تفويضاً إلى `CancelAsync` (لا حذف فعلي).
- [x] `M3` مغلق: حُذف سقف الـMock للسداد غير المرتبط (تكافؤ مع BLL) — بقي سقف الفاتورة المرتبطة على المتبقي الفعلي.
- [x] `m4` مغلق: `MockSupplierPaymentsData.EffectivePaid/EffectiveRemaining` (بيت واحد) + `MockPurchaseInvoiceDesktopService` يعرض القيم الفعلية في `GetAll/GetById/Create/Update` دون مسّ `MockPurchasesData` + `MockPurchaseReportDesktopService` يستخدمها.
- [x] Major #1 مغلق: `ReportRepository.GetPurchasesReportAsync` + `MockReportDesktopService.GetPurchasesAsync` يعرضان المدفوع/المتبقي الفعليين (توسيع نطاق بموافقة المالك).
- [x] Major #2 + ف-4-ب مغلق: `MockPurchaseInvoiceDesktopService.CancelAsync` أضاف حارسَي BLL حرفياً («لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.» + «لا يمكن إلغاء فاتورة تم سداد جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.»).
- [x] Major #3 مغلق: `PurchaseService.CancelAsync` يقرأ بـ`FirstOrDefaultIgnoreFiltersAsync` ويعيد `MapToDto(cancelled, 0m)` (كان يقرأ عبر مرشّح الاستعلام فيرجع Failure ويتراجع الإلغاء بـ`RULE-N213`).
- [x] Minor مغلقة: `GetByIdAsync` (SupplierPaymentService) بـ`IgnoreFilters` · `SupplierPaymentApplicationService.DeleteAsync` يرفض الحذف برسالة «لا يمكن حذف تخصيص الدفعة — التخصيص سجل تاريخي يُحفظ عند إلغاء السند.» · رسالة الفاتورة الملغاة في Mock «فاتورة الشراء غير موجودة» · إزالة `Include("Items")` الزائد.
- [x] البناء النهائي **0 Error(s) · 123 Warning(s)** (كان 124 قبل حذف الشاشتين القديمتين؛ لا تحذير جديد من الملفات المعدَّلة).
- [x] مراجعة `code-reviewer` الجولة الثانية (النهائية): **PASS — 0 Blocker · 0 Major · 3 Minor (قديمة/خارج النطاق) · 3 Nit** · Security Pass: **0 Blocker · 0 Major · 0 Minor**.
- [x] تصديق `mock-qa` لوحدة سندات صرف الموردين: **`مؤهل للمراجعة`** — `ف-4` مغلقة (2026-12-24 — TASK-081).
- [ ] ⏳ اختبار المالك اليدوي (§15) واعتماده والموافقة على الرفع (`RULE-N232`/`RULE-N244`).
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | **نعم** — `code-reviewer` (جولتان) + `mock-qa` لتصديق التغطية — حساسية المالية والسندات واستحقاق `ف-4` |
| هل المهمة حساسة؟ | **حساس** — مدفوعات/مال · فواتير/سندات · تعديل منطق التراكم على `PaidAmount`/`RemainingAmount` · **لا قاعدة بيانات/هيكل ولا ترحيلات** (`RULE-N198`/`RULE-N216` محفوظان) |
| هل يلزم مراجعة بشرية من المالك؟ | **نعم** — اختبار المالك اليدوي (§15) قبل أي إغلاق |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | **نعم** — اعتماد المالك المكتوب بعد الاختبار اليدوي + موافقته على الرفع |
| هل يُسمح بأمر shell؟ | لا — EMP-008 بلا shell؛ البناء نُفِّذ من مسار المهمة بأمر `dotnet build` الموثَّق في §12 |
| هل يُسمح بـcommit/push؟ | **لا افتراضياً** — بعد موافقة المالك: **commit واحد مستقل** لكل الملفات المعنية (§4) (`RULE-N232` · `RULE-N233` · `RULE-N244`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-24
> **أمر المهمة (اقتباس حرفي):** «المهمة: تصحيح منطق (Logic) شاشة سندات صرف الموردين الجديدة `frmCRUDSupplierPaymentsMaster` وما يرتبط بها في الباك-إند والـMock، بعد مراجعة مستقلة بـ`code-reviewer`، وإغلاق جميع العيوب، ثم تحديث التوثيق القديم، دون أي commit/push قبل سؤال المالك.»
> **نطاق القرار:** تصحيح المنطق في الباك-إند والـMock + إغلاق عيوب المراجعة + تحديث التوثيق — والالتزام بعدم أي commit/push قبل سؤال المالك.

### قرارات المالك المكتوبة الفرعية (تواريخ 2026-12-24)

| # | القرار | الاقتباس الحرفي | الأثر |
|---|---|---|---|
| 1 | `DeleteAsync` | «1 نعم» | تفويضه إلى `CancelAsync` (لا حذف فعلي) |
| 2 | الكومِت | «2 نعم» | **commit واحد مستقل** (`RULE-N233`) |
| 3 | التنفيذ | «3 نفذ الان» | بدء التنفيذ بعد الاعتماد |
| 4 | توسيع نطاق تقرير المشتريات | «نعم — أوسّع وأصلحهما (موصى به)» | `ReportRepository.GetPurchasesReportAsync` + `MockReportDesktopService.GetPurchasesAsync` |
| 5 | عيب `CancelAsync` في الخدمات الثلاث الأخرى (`SalesService`/`SalesReturnService`/`PurchaseReturnService`) | «لا — أصلح PurchaseService فقط وسجّل الثلاثة (موصى به)» | أُصلح `PurchaseService` فقط، وسُجِّلت الثلاثة للدفعة التالية (§14) |

> **سجّله:** `EMP-008` (من تكليف/قرارات المالك الموثّقة في مسار المهمة)

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-24 | — | `IN_PROGRESS` | `EMP-008` | إنشاء البطاقة وبدء العمل بأمر المالك («3 نفذ الان» — §8) |
| 2026-12-24 | `IN_PROGRESS` | `CHANGES_REQUESTED` (مقابلها القديم `reviewed`) | `EMP-008` | مراجعة `code-reviewer` الجولة الأولى: `CHANGES_REQUESTED` — 0 Blocker · 3 Major · 6 Minor · 2 Nit |
| 2026-12-24 | `CHANGES_REQUESTED` | `AWAITING_OWNER_APPROVAL` (مقابلها القديم `awaiting-owner`) | `EMP-008` | إغلاق العيوب + مراجعة الجولة الثانية **PASS** + تصديق `mock-qa` **`مؤهل للمراجعة`** · ⏳ بانتظار اختبار/اعتماد المالك والرفع |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-24 | مراجعة الكود — الجولة الأولى | `code-reviewer` | `CHANGES_REQUESTED` — 0 Blocker · 3 Major · 6 Minor · 2 Nit | كلها وردت في ملخص المهمة (§13) |
| 2026-12-24 | مراجعة الكود — الجولة الثانية (النهائية) | `code-reviewer` | **PASS — 0 Blocker · 0 Major · 3 Minor (قديمة/خارج النطاق) · 3 Nit** · Security Pass: 0 Blocker · 0 Major · 0 Minor | الأدلة في §12 |
| 2026-12-24 | تصديق تغطية الوضع التجريبي | `mock-qa` | **`مؤهل للمراجعة`** — `ف-4` مغلقة | وحدة سندات صرف الموردين — TASK-081 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | إغلاق `B1`/`B2` (الاحتساب المزدوج) عبر بيت واحد `SupplierPaymentApplicationCalculator` · `M1` · `M2` · `M3` · `m4` · Major #1/#2/#3 + ف-4-ب · Minor · تصديق `mock-qa` (`مؤهل للمراجعة` — `ف-4` مغلقة) — التفصيل §13 |
| الملفات المتغيرة | Business: `Helpers/SupplierPaymentApplicationCalculator.cs` (جديد) · `Services/SupplierPaymentService.cs` · `Services/PurchaseService.cs` · `Services/PurchaseReportService.cs` · `Services/SupplierPaymentApplicationService.cs` · `Helpers/PartyBalanceCalculator.cs` (تعليق) · DataAccess: `Repositories/ReportRepository.cs` (`GetPurchasesReportAsync` فقط — توسيع معتمد) · Desktop: `Services/Mock/MockSupplierPaymentsData.cs` · `MockSupplierPaymentDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockPurchaseReportDesktopService.cs` · `MockReportDesktopService.cs` (`GetPurchasesAsync` فقط — توسيع معتمد) + حزمة الشاشة الموحّدة غير المرفوعة بعد (`frmCRUDSupplierPaymentsMaster` + حذف الستة القديمة + `Program.cs` + `frmMain.cs` + `DocumentTextHelper.cs` + `ISupplierPaymentDesktopService.cs` + `DirectSupplierPaymentService.cs` + `frmPurchaseInvoiceSelection.cs/.Designer.cs`) — تُرفع في الكومِت نفسه |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) · 123 Warning(s)** (كان 124 قبل حذف الشاشتين القديمتين؛ لا تحذير جديد من الملفات المعدَّلة) · مراجعة `code-reviewer` الجولة الثانية: PASS `0B/0M` · Security Pass `0/0/0` · `mock-qa`: `مؤهل للمراجعة` |
| ما لم يُتحقق منه | الاختبار اليدوي للمالك (§15) — لم يُنفَّذ بعد · لم يُشغَّل أي اختبار آلي |
| المخاطر / العوائق المفتوحة | العيوب المسجَّلة خارج TASK-081 (§14): 3 خدمات بنفس نمط `CancelAsync` · 3 Minor قديمة · Nit |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة `code-reviewer` (جولتان) — PASS نهائي · تصديق `mock-qa` — `مؤهل للمراجعة` |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (§13 · §14 · §15) وصفحة `docs/TASKS/INDEX.md` |

## 12. ملاحظات وروابط والأدلة المقيسة

**الأدلة المقيسة:**

- **البناء النهائي:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) · 123 Warning(s)** (كان 124 قبل حذف الشاشتين القديمتين؛ لا تحذير جديد من الملفات المعدَّلة).
- **مراجعة `code-reviewer` الجولة الأولى:** `CHANGES_REQUESTED` — 0 Blocker · 3 Major · 6 Minor · 2 Nit.
- **مراجعة `code-reviewer` الجولة الثانية (النهائية):** **PASS — 0 Blocker · 0 Major · 3 Minor (قديمة/خارج النطاق) · 3 Nit** · Security Pass مُشغَّل: 0 Blocker · 0 Major · 0 Minor.
- **تصديق `mock-qa` لوحدة سندات صرف الموردين:** **`مؤهل للمراجعة`** — `ف-4` مغلقة (2026-12-24 — TASK-081).

**المسار الرسمي:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` — مجلد البناء: `SalesSystem` تحت المسار الرسمي.

**روابط وسجلات ذات صلة:** `docs/MOCK-COVERAGE.md` · `docs/TASKS/INDEX.md` · `AGENTS.md` §2.3 (`RULE-N213`) · §2.42 (`RULE-N198`/`RULE-N216`) · §2.45 (`RULE-N228`…`RULE-N233`).

**ملاحظة ختامية إلزامية:** لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).

## 13. العيوب المُغلقة (المراجعة الأولى والثانية)

| # | التصنيف | العيب قبل الإصلاح | الإصلاح |
|---|---|---|---|
| `B1`/`B2` | **Blocker** | احتساب مزدوج: `SupplierPaymentService.CreateAsync` كان يزيد `PurchaseInvoice.PaidAmount` بمبلغ السند المرتبط بينما `PartyBalanceCalculator`/`CashMovementCalculator` يخصمان السندات مرة أخرى (رصيد 200 بدل 600؛ صندوق مختلط 1000 بدل 700) | `PaidAmount/RemainingAmount` المخزَّنان = «المدفوع عند إنشاء الفاتورة فقط»؛ القيم الفعلية = المخزَّن + مجموع `SupplierPaymentApplications.AppliedAmount` للسندات `Posted` فقط عبر بيت واحد جديد `Business/Helpers/SupplierPaymentApplicationCalculator.cs` — يستهلكه `PurchaseService.GetByIdAsync/GetAllAsync` و`SupplierPaymentService.CreateAsync` (التحقق من المتبقي الفعلي) و`PurchaseReportService.GetPurchasesBySupplierAsync` |
| `M1` | Major | تكرار رقم السند لا يشمل السند الملغى (الفهرس الفريد يغطيه فيظهر استثناء SQL) | فحص التكرار بـ`AnyIgnoreFiltersAsync` ⇒ رسالة «رقم سند الصرف مستخدم بالفعل» بلا استثناء SQL |
| `M2` | Major | `CancelAsync` يحذف `SupplierPaymentApplications` ويعدّل الفاتورة | `payment.Cancel()` فقط (استبقاء السجل التاريخي، ورقم الفاتورة يظل ظاهراً على السند الملغي) + قراءة السند بـ`FirstOrDefaultIgnoreFiltersAsync` (`سند الصرف ملغي بالفعل.`) + `DeleteAsync` تفويضاً إلى `CancelAsync` (لا حذف فعلي) |
| `M3` | Major (تكافؤ) | سقف الـMock للسداد غير المرتبط يخالف BLL | حُذف سقف الـMock للسداد غير المرتبط (تكافؤ مع BLL) — بقي سقف الفاتورة المرتبطة على المتبقي الفعلي |
| `m4` | Minor | قيم المدفوع/المتبقي في Mock غير موحّدة | `MockSupplierPaymentsData.EffectivePaid/EffectiveRemaining` (بيت واحد) + `MockPurchaseInvoiceDesktopService` يعرض القيم الفعلية في `GetAll/GetById/Create/Update` دون مسّ `MockPurchasesData` + `MockPurchaseReportDesktopService` يستخدمها |
| Major #1 | Major | تقرير المشتريات لا يعرض المدفوع/المتبقي الفعليين | `ReportRepository.GetPurchasesReportAsync` (DataAccess) + `MockReportDesktopService.GetPurchasesAsync` يعرضان المدفوع/المتبقي الفعليين (توسيع نطاق بموافقة المالك) |
| Major #2 + ف-4-ب | Major | `MockPurchaseInvoiceDesktopService.CancelAsync` لا يطبّق حارسَي BLL | أضاف حارسَي BLL حرفياً: «لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.» + «لا يمكن إلغاء فاتورة تم سداد جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.» |
| Major #3 | Major | `PurchaseService.CancelAsync` يقرأ `GetByIdAsync` بعد الإلغاء عبر مرشّح الاستعلام (`Status != Cancelled`) فيرجع Failure ويتراجع كل الإلغاء (`RULE-N213`) | يقرأ بـ`FirstOrDefaultIgnoreFiltersAsync` ويعيد `MapToDto(cancelled, 0m)` |
| Minor | Minor | `GetByIdAsync` (SupplierPaymentService) بلا `IgnoreFilters` · `SupplierPaymentApplicationService.DeleteAsync` يحذف فعلياً · رسالة الفاتورة الملغاة في Mock · `Include("Items")` زائد في استعلام التحقق | القراءة بـ`IgnoreFilters` · رفض الحذف برسالة «لا يمكن حذف تخصيص الدفعة — التخصيص سجل تاريخي يُحفظ عند إلغاء السند.» · رسالة «فاتورة الشراء غير موجودة» · إزالة `Include("Items")` الزائد |

## 14. العيوب المسجَّلة المفتوحة (خارج TASK-081 — مؤجَّلة)

- **3 خدمات بها نفس نمط `return await GetByIdAsync(...)` بعد `Cancel()`** (يُسبب تراجع الإلغاء بـ`RULE-N213`): `SalesService.cs:767` · `SalesReturnService.cs:529` · `PurchaseReturnService.cs:608` — مؤجَّلة للدفعة التالية بقرار المالك (أُصلح `PurchaseService` فقط).
- **Minor قديمة:**
  - `SupplierPaymentService.CreateAsync` بلا فحص وجود `CashBoxId` صريح (FK فقط) بينما Mock يرفض «الصندوق غير موجود».
  - `SupplierPayment.AddApplication` يشترط `Draft` (يحتاج تعديل `Models`).
- **Nit:**
  - محاذاة رقم التسلسل التلقائي عند اصطدامه بسند ملغي.
  - `UpdateAsync` غير قابل للوصول.

## 15. الاختبار اليدوي (مسؤولية المالك — `RULE-N116`)

| # | الشاشة / الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | فاتورة شراء آجلة 1000 (Paid 0) + سند صرف مورد مرتبط 400 | الفاتورة (المنتقي/القائمة/تقرير المشتريات) المدفوع 400 والمتبقي 600 · رصيد المورد 600 · التقادم 600 · كشف الحساب 600 (سطر دفعة واحدة) · الصندوق خروج 400 فقط |
| 2 | سند ثانٍ على نفس الفاتورة بمبلغ 601 | رفض «المبلغ أكبر من المتبقي في الفاتورة» |
| 3 | إلغاء السند | الفاتورة 0/1000 · الرصيد 1000 · السند يبقى «ملغي» ويظهر رقم فاتورته · لا أثر نقدي · الفاتورة تعود قابلة للاختيار في المنتقي |
| 4 | فاتورة مختلطة Net 1000 Paid 400 عند الإنشاء (صندوق A) + سداد مرتبط 300 (صندوق B) | تدفق نقدي 400 من A بتاريخ الفاتورة + 300 من B بتاريخ السند (لا 1000) |
| 5 | إنشاء سند برقم موجود لسند ملغي سابق | «رقم سند الصرف مستخدم بالفعل» (بلا استثناء SQL) |
| 6 | محاولة إلغاء سند ملغي بالفعل | «سند الصرف ملغي بالفعل.» |
| 7 | محاولة إلغاء فاتورة شراء عليها سند صرف مرحّل | «لا يمكن إلغاء فاتورة تم سداد جزء من قيمتها. استخدم مرتجع بدلاً من الإلغاء.»؛ وبعد إلغاء السند يعود مسموحاً (إن لم توجد مرتجعات/استهلاك) |
| 8 | إلغاء فاتورة شراء عليها مرتجع شراء مرحّل | «لا يمكن إلغاء فاتورة عليها مرتجعات مسجلة. استخدم إلغاء المرتجع أولاً.» |
| 9 | محاولة حذف تخصيص دفعة | «لا يمكن حذف تخصيص الدفعة — التخصيص سجل تاريخي يُحفظ عند إلغاء السند.» |
| 10 | سداد غير مرتبط بأي فاتورة بمبلغ كبير | يُقبل (لا سقف) |

**لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**
