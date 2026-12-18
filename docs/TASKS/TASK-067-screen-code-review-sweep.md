# TASK-067 — جولة مراجعة كود الشاشات الكاملة (B1 + B2) وإصلاحاتها

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-067` |
| العنوان | جولة مراجعة كود الشاشات الكاملة (B1 + B2) وإصلاحاتها |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — المراجعة (6 مراجعين · موجتان B1/B2) أُغلقت · **كل الـBlockers والـMajor مغلقة** · البناء **0 Errors / 73 Warning(s)** (exit 0) · **بانتظار اختبار/اعتماد المالك** (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | حساس — شاشات البيع/الشراء/المرتجعات/المخزون/الماسترات/التقارير/الإعدادات/الأدوات (مراجعة قراءة فقط + إصلاحات) |
| المالك | `EMP-001` — الـOrchestrator |
| المنفّذون | `ui-agent` (EMP-004) · `backend-architect` (EMP-005) · `database-engineer` (EMP-005) · `implement-agent` |
| المراجع المستقل | `code-reviewer` (EMP-006) — قراءة فقط · 6 مراجعين على موجتين |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-18 |
| آخر تحديث | 2026-12-18 |
| مسار المخرج | تسجيل الجولة في `docs/TASKS/INDEX.md` + `docs/reports/TASK-056-formula-review-register.md` §4/§8 عبر EMP-008 |

## 1. الهدف / المشكلة
إتمام مراجعة كود **بقية شاشات النظام** التي لم تشملها `TASK-056`…`TASK-066`، عبر مراجعة قراءة فقط (`code-reviewer`) على موجتين (B1 + B2)، وإصلاح ما يظهر من Blockers/Majors/Minors، وتوثيق المؤجَّل غير الحاجز، وبناء الحل للتحقق من الترجمة — قبل تسليم الجولة لاختبار/اعتماد المالك.

## 2. النطاق (الشاشات المتبقية بعد `TASK-056`…`TASK-066`)
- **B1 — المخزون:** شاشات `Screens/Inventory/**` (بعد إزالة المؤجَّل `R-13`: `frmInventory` · `frmStocktakingNew` · `frmWarehouseTransferNew` ومتعلقاتها) — `frmOpeningStock` · `frmAddUpdateInventoryAdjustment` · `frmListInventoryAdjustments` · `frmListInventoryTransactions` · `frmListInventoryBatches` · `frmInventoryFifo` · `frmInventoryBarcode` · `frmInventoryList` ونوافذ الطباعة.
- **B1 — البيع/نقطة البيع/المرتجعات:** قوائم البيع والمرتجعات (`frmListSales` · `frmListReturns`) وشاشة `frmAddUpdateSalesInvoice` (وضعا البيع والمرتجع) و`frmPOS` وما يتبعها.
- **B1 — المشتريات/سندات القبض/المصروفات/دفعات الموردين:** `frmListPurchases` · `frmAddUpdatePurchaseInvoice` (وضعا الشراء والمرتجع) · `frmCRUDCustomerReceiptsMaster` · `frmCRUDCExpensesMaster` · `frmListSupplierPayments` · `frmSupplierPaymentDialog` · `frmListPayments`.
- **B1 — الماسترات/الدخول/الرئيسية/اللوحة/النسخ الاحتياطي/كلمة المرور:** شاشات `frm*Master` · `frmLogin` · `frmMain` · `frmDashboard`/`ctrlDashboard` · `frmBackup` · `frmPasswordChange`.
- **B2 — التقارير الـ31:** مجلدات `Sales/` · `Purchases/` · `Inventory/` (المجموعة الأولى — 18 نموذجاً) + `Financial/` · `CustomersSuppliers/` · `CashBox/`.
- **B2 — الإعدادات/المالية/الصندوق/العملاء والموردون/الاستيراد/المنتقيات:** `frmChangeSystemColorsSettings` · `frmFormatingSetting` · شاشات الصندوق والمالية · شاشات العملاء والموردون · `frmImportProductsExcel` · المنتقيات (`frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection` ومنتقيا الفواتير).

## 3. نتائج المراجعة (قراءة فقط — `code-reviewer` · 6 مراجعين على موجتين)

| الموجة/المجموعة | Blocker | Major | Minor | الإغلاق |
|---|---|---|---|---|
| **B1 — المخزون** | 1 | 6 | 9 | أُصلح **1B + 6M + 4m** · **مؤجَّل 5m** (حراسات `FormClosing` في `frmOpeningStock`/`frmAddUpdateInventoryAdjustment` · ترتيب عرض FEFO · خريطة نوع الحركة المشتركة · تصفية drill-down · بند `scope disposal` — ثبت أن التخلص من الـ`scope` موجود أصلاً) |
| **B1 — البيع/POS** | 1 | 7 | 4 | **أُصلحت كلها** (1B + 7M + 4m) |
| **B1 — المشتريات/سندات القبض/المصروفات/دفعات الموردين** | 2 | 7 | 12 | **أُصلحت كلها** عدا **m12** (فتح نموذج مكرَّر — موثَّق غير حاجز) · `InvoiceLineItem.PropertyChanged` وتكافؤ حالة `Posted` في `MockPurchaseReturnDesktopService` أُصلحا في متابعة لاحقة |
| **B1 — الماسترات/النظام** | 0 | 4 | 11 (+ 2 Minor أمنية) | **كل الـMajor أُصلحت** · Minors أُصلحت: **m1 · m2 · m3 · m5 · m6 · m7 · m8 · m10 · m11** · الأمني **S2** أُصلح · **مؤجَّل:** **m4** (معالجة الأزرار أثناء الانشغال/الحالة) · **m9** (مسار `ResetPassword` الميت — قرار مالك) · **S1** (الحذف النهائي لوحدة الصنف — قرار مالك) |
| **B2 — تقارير الواجهة — المجموعة 1 (البيع/الشراء/المخزون — 18)** | 0 | 3 | 9 | أُصلحت **3 Major + m1 · m2 · m3 · m4 · m5 · m8** · **m9** (فيض `EndOfDay`) أُصلح في `clsValidation` · **مؤجَّل:** **m6** (خريطة نوع الحركة المشتركة) · **m7** (توطين `ReferenceType`) |
| **B2 — الإعدادات/المالية/الصندوق/العملاء والموردون/الاستيراد/المنتقيات** | 0 | 6 | 6 | **أُصلحت كلها** (6M + 6m) |
| **الإجمالي** | **4** | **33** | **51 (+2 أمنية)** | **4B + 33M + 42m مغلقة** · **11m مؤجَّلة/موثَّقة غير حاجزة** (تفصيلها في §5) |

> المراجعة كانت **قراءة فقط** — والإصلاحات نُفِّذت عبر `ui-agent`/`backend-architect`/`database-engineer`/`implement-agent` ثم بُنيت الحل (§4).

## 4. البناء والتحقق
- **البناء بعد كل الإصلاحات:**
  `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts`
  ⇒ **0 Error(s) · 73 Warning(s)** (exit 0).
- **لا اختبار آلي / لا تشغيل تطبيق من الوكلاء** (`RULE-N115`/`RULE-N117`) — الاختبار التشغيلي للمالك وحده.
- **ملاحظة شجرة العمل:** `appsettings.json` مضبوط على `UseMockData=true` في شجرة العمل **لجولة Mock QA الخاصة بالمالك** — **ليس جزءاً من commit إصلاحات المصدر** إلا إذا قرّر المالك ذلك.

## 5. المؤجَّل والملاحظات المفتوحة (موثَّقة — غير حاجزة)
- **B1 — المخزون (5 Minor):** حراسات `FormClosing` في `frmOpeningStock`/`frmAddUpdateInventoryAdjustment` · ترتيب عرض FEFO · خريطة نوع الحركة المشتركة · تصفية drill-down · بند `scope disposal` (ثبت أنه موجود أصلاً — لا إصلاح مطلوب).
- **B1 — المشتريات (1 Minor):** **m12** — فتح نموذج مكرَّر.
- **B1 — الماسترات/النظام:** **m4** (معالجة الأزرار أثناء الانشغال/الحالة) · **m9** (`ResetPassword` — مسار ميت) و**Security S1** (الحذف النهائي لوحدة الصنف) — كلاهما قرار مالك.
- **B2 — تقارير الواجهة:** **m6** (خريطة نوع الحركة المشتركة) · **m7** (توطين `ReferenceType`).
- **لا Blockers ولا Majors مفتوحة.**

## 6. معايير القبول / الحالة
- [x] مراجعة قراءة فقط لكل مجموعات الشاشات المتبقية (6 مراجعين على موجتين B1/B2)
- [x] إغلاق كل الـBlockers (4) والـMajor (33)
- [x] توثيق الـMinors المؤجَّلة (11) كغير حاجزة
- [x] بناء الحل: **0 Error(s) / 73 Warning(s)** (exit 0)
- [ ] **اختبار المالك اليدوي** (بما فيه جولة Mock QA مع `UseMockData=true`)
- [ ] **اعتماد المالك** قبل `DONE` / commit (لا يُضاف `appsettings.json` إلى commit إصلاحات المصدر إلا بقرار المالك)

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` (قراءة فقط) · 6 مراجعين على موجتين |
| هل المهمة حساسة؟ | نعم |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بـcommit/push؟ | لا — توقّف العمل عند هذه البطاقة بلا commit/push |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> لا اقتباس موافقة مالك جديد في هذه الجولة — **بانتظار اختبار/اعتماد المالك**.
> **القرارات المفتوحة المطلوبة من المالك:** `m9` (`ResetPassword` مسار ميت) · `Security S1` (الحذف النهائي لوحدة الصنف) · مصير `appsettings.json` (`UseMockData=true`) في commit المصدر.

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-18 | — | `IN_PROGRESS` | EMP-008 | بدء الجولة على الشاشات المتبقية بعد `TASK-056`…`TASK-066` (موجتان B1 + B2) |
| 2026-12-18 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتملت المراجعة (6 مراجعين) والإصلاحات والبناء (**0 Errors / 73 Warning(s)**) — **بانتظار اختبار/اعتماد المالك** (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| 2026-12-18 | `AWAITING_OWNER_APPROVAL` | `AWAITING_OWNER_APPROVAL` (بلا تغيير) | EMP-008 | نُفِّذت موجة تنظيف قائمة `frmMain` (D1–D5) بموافقة المالك «نفذ الان» (2026-12-18) عبر `ui-agent` (EMP-004) + `archive-documentation-officer` (EMP-007) · البناء النهائي **0 Errors / 73 Warning(s)** · بانتظار اختبار المالك — التفاصيل في §10.2 |
| 2026-12-18 | `AWAITING_OWNER_APPROVAL` | `AWAITING_OWNER_APPROVAL` (بلا تغيير) | EMP-008 | اكتمل تنفيذ الحذف (الملفات الستة + مجلد `Accounting` القديم) بموافقة المالك «عدل الصلاحيات» ثم «نفّذ الحذف» (2026-12-18) عبر `implement-agent` بعد تعديل صلاحيات ضيق عبر `agent-maintainer` (EMP-010) · البناء بعد الحذف **0 Error(s) · 73 Warning(s)** · بانتظار اختبار المالك — التفاصيل في ملحق §10.2 |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-18 | الموجة B1 (4 مجموعات) | `code-reviewer` (EMP-006) | المخزون 1B/6M/9m · البيع/POS 1B/7M/4m · المشتريات/سندات/مصروفات/دفعات 2B/7M/12m · الماسترات/النظام 0B/4M/11m (+2 أمنية) | تفاصيل الإغلاق والمؤجَّل في §3/§5 |
| 2026-12-18 | الموجة B2 (مجموعتان) | `code-reviewer` (EMP-006) | تقارير الواجهة (18) 0B/3M/9m · الإعدادات/المالية/الصندوق/العملاء والموردون/الاستيراد/المنتقيات 0B/6M/6m | تفاصيل الإغلاق والمؤجَّل في §3/§5 |

### 10.1 ملحق مراجعة `frmMain` (إضافة — 2026-12-18)

| البند | المحتوى |
|---|---|
| المراجعة المستقلة | `code-reviewer` (قراءة فقط) على `frmMain.cs` + `frmMain.Designer.cs` (و`Program.cs` كدليل): **0 Blocker · 1 Major · 10 Minor** + Security Pass **0/0/1** |
| تأكيدات المراجعة | **صفر** عنصر قائمة أو إحالة إلى `msbtnChartOfAccounts`/`msbtnJournalEntries`/`msbtnEmployees`/`msbtnInventory` أو أي شاشة محاسبية/موظفين مُزالة · كل معالجات القائمة تُحيل إلى نماذج موجودة ومسجَّلة في DI |
| الإصلاحات المنفَّذة (`ui-agent`) | تصحيح تعليق MVP الخاطئ (النسخ الاحتياطي ظاهر) · حذف 3 عناصر ميتة مخفية (`msbtnSettings` · `msbtnCompanySettings` · `msbtnUpdateCheck`) + معالجاتها الفارغة + مدخلات المصمّم · توحيد `OpenSalesDocument`/`OpenPurchaseDocument` في helper واحد · استعادة `Normal`+`BringToFront` عند رفض مستند جديد · معالجة نتيجة `_OpenForm` الفارغة (`null`) برسالة عربية · حذف `errorProvider1` غير المستخدم · حذف `using` غير مستخدم · تصحيح تعليق مصمّم مضلّل · حذف `WireEnterAsTab` بلا أثر (no-op) في هيكل MDI · إضافة `SessionManager.Clear()` عند تسجيل الخروج |
| المؤجَّل (قرار/اختبار المالك) | موضع «المدفوعات» تحت المبيعات أم الخزينة · اختبار سلوك `AutoSize` عند استعادة نافذة MDI · فحص تسجيل الخروج يدوياً |
| البناء النهائي بعد إصلاحات `frmMain` | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 85 Warning(s)** (كما ورد في تشغيل incremental كامل — فرق عن 73 Warning(s) في §4 غير مُعاد قياسه من EMP-008) |

### 10.2 موجة تنظيف قائمة `frmMain` (D1–D5) — 2026-12-18

> **موافقة المالك (2026-12-18):** راجع المالك المقترح D1–D5 لتنظيف القائمة الرئيسية وأجاب: «نفذ الان» — ونُفِّذت الموجة عبر `ui-agent` (EMP-004) + `archive-documentation-officer` (EMP-007).

| البند | المحتوى |
|---|---|
| الموافقة | موافقة/قرار المالك 2026-12-18 — بعد مراجعة مقترح تنظيف القائمة الرئيسية (D1–D5) قال: «نفذ الان» |
| المنفّذون | `ui-agent` (EMP-004) للتنفيذ + `archive-documentation-officer` (EMP-007) للأرشفة |
| **D1** — إزالة «المدفوعات» | حُذف عنصر القائمة «المدفوعات» (`msbtnManagePayments` → `frmListPayments`، مكرّر لـ`frmCRUDCustomerReceiptsMaster` + `frmListSupplierPayments`) · أُرشفت نسخ ملفاته الثلاثة · أُزيل تسجيله من DI في `Program.cs` |
| **D2** — إزالة «حركة مخزون» | حُذف العنصر «حركة مخزون» (`msbtnInventoryMovement` → `frmInventoryList`، متداخل مع `frmListInventoryTransactions` المُبقى) · أُرشفت نسخ ملفاته الثلاثة · أُزيل تسجيله من DI في `Program.cs` |
| **D3** — تسمية المرتجعات | أُعيدت تسمية نص `msbtnReturnsList` إلى «قائمة المرتجعات (بيع وشراء)» |
| **D4** — دمج «ملف» في «إعدادات الحساب» | أُزيل `msFile` / `msbtnExit` / `msbtnExit_Click` · و`msAccoutSettings` يضم الآن «تغيير كلمة المرور» + فاصل + «تسجيل الخروج» |
| **D5** — توحيد التسميات | توحيد تسميات «البيانات» · «التقارير» · «الأدوات» · حذف `ApplyMenuState()` الفارغة الميتة وموضعي استدعائها · إبقاء «المنتجات» قائمةً عليا مستقلة |
| الملفات المعدَّلة (3) | `SalesSystem/SalesSystem.Desktop/Screens/frmMain.cs` · `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Program.cs` (سطرا DI فقط محذوفان) |
| الأرشيف | `docs/archive/deferred-v2-2026-12-18/` — 6 ملفات جديدة (3 لكل شاشة، بنسخ مطابقة لـ`SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/` و`SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/`)، الحزمة 25 → 31 ملفاً · `README.md` §5 · `ARCHIVE-INDEX.md` قسم 2026-12-18 (6 صفوف) · `docs/archive/README.md` §8 · `docs/CHANGELOG.md` قيد جديد أعلى الملف · ملاحظة: الملفات الأصلية للمصدرين في `SalesSystem/**` باقية على القرص — حذفها للمالك وحده |
| البناء (بتشغيل الـOrchestrator — النهائي) | من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 73 Warning(s)** — تشغيل incremental (عدد التحذيرات غير قابل للمقارنة بين التشغيلات · البوابة = 0 Errors) · ملاحظة: بناء وسيط أبلغ 86 تحذيراً منها CS0649 على `msbtnChangePassword` (بلا تهيئة) → أُصلح بإعادة `msbtnChangePassword = new ToolStripMenuItem();` · لا ادعاء نجاح اختبارات يدوية ولا اختبارات آلية مكتوبة |
| المتبقي / المفتوح | اختبار المالك اليدوي لـ`frmMain` (قائمة التحقق المكوَّنة من 10 صفوف في تقرير التسليم) · حذف الملفات الأصلية للشاشتين المؤرشفتين للمالك وحده · `appsettings.json` (`UseMockData=true`) تعديل مالك غير مُودَع ولم يُمسّ · commit/push لم يُنفَّذ بعد (بانتظار موافقة المالك) · الحالة تبقى `awaiting-owner` |

#### ملحق §10.2 — تنفيذ الحذف (2026-12-18)

> **موافقات المالك المكتوبة (2026-12-18):** «عدل الصلاحيات وبعد ذلك قلي ايش الخطوة التالي» ثم «نفّذ الحذف».

| البند | المحتوى |
|---|---|
| الموافقة | موافقتان مالك مكتوبتان (2026-12-18): «عدل الصلاحيات وبعد ذلك قلي ايش الخطوة التالي» ثم «نفّذ الحذف» |
| تعديل الصلاحيات | عبر `agent-maintainer` (EMP-010): `.opencode/agents/implement-agent.md` الأسطر 13–15 — إضافة **3 أنماط shell ضيقة** فقط: `Remove-Item *frmListPayments*` · `Remove-Item *frmInventoryList*` · `Remove-Item *OneDrive*Reports*Forms*Accounting*` · لا تغيير أي صلاحية أخرى ولا تعديل على `docs/team` |
| التنفيذ (عبر `implement-agent`) | 3 أوامر — كلّ منها exit code 0 بلا مخرج: **(1)** حذف من المستودع الصحيح `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/`: `frmListPayments.cs` · `frmListPayments.Designer.cs` · `frmListPayments.resx` · **(2)** حذف من `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/`: `frmInventoryList.cs` · `frmInventoryList.Designer.cs` · `frmInventoryList.resx` · **(3)** حذف مجلد النسخة القديمة البائتة `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System\SalesSystem\SalesSystem.Desktop\Screens\Reports\Forms\Accounting` (`-Recurse`) — ملاحظة: مجلدَا `Screens\Accounting` و`Screens\Employees` في نسخة OneDrive البائتة كانا قد حُذفا سابقاً بواسطة المالك (`git status D`)؛ والمالك أفاد أن لا نسخة OneDrive مستخدمة بعد الآن |
| التحقق بعد الحذف | `glob` على النمط `SalesSystem/SalesSystem.Desktop/Screens/{Payments/Forms/frmListPayments*,Inventory/Forms/frmInventoryList*}` ⇒ **No files found** · `grep` على `SalesSystem/**/*.cs` عن `frmListPayments\|frmInventoryList` ⇒ **No matches found** |
| البناء (بتشغيل الـOrchestrator — بعد الحذف) | من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 73 Warning(s)** — تشغيل incremental (عدد التحذيرات غير قابل للمقارنة بين التشغيلات · البوابة = 0 Errors · الزمن 48.22s) |
| الأرشيف | يبقى المرجع: `docs/archive/deferred-v2-2026-12-18/SalesSystem.Desktop/Screens/{Payments,Inventory}/Forms/...` (6 ملفات · الحزمة 25 → 31) |
| المتبقي / المفتوح | اختبار المالك اليدوي لـ`frmMain` · commit/push بانتظار موافقة منفصلة من المالك · الحالة تبقى `awaiting-owner` · لا اختبارات آلية مكتوبة/مشغّلة (`RULE-N115`/`RULE-N117`) · **الخطوة الاختيارية 5 (DocumentSequenceKeys WarehouseTransfer/Stocktaking + DbSeeder) لم تُنفَّذ** — بانتظار قرار المالك |

#### ملحق §10.2 — إزالة مفاتيح التسلسل المؤجَّلة إلى V2 (الخطوة الاختيارية 5) — 2026-12-18

> **موافقة المالك (2026-12-18):** «3 قم بأزالة» — نُفِّذت الخطوة الاختيارية 5 عبر `implement-agent` بعد أن كانت مسجَّلة «لم تُنفَّذ».

| البند | المحتوى |
|---|---|
| الموافقة | موافقة المالك 2026-12-18 — الاقتباس الحرفي: «3 قم بأزالة» (إزالة مفاتيح التسلسل المؤجَّلة إلى V2 من مشروع MVP النشط) |
| التنفيذ (عبر `implement-agent`) | **`SalesSystem/SalesSystem.Common/DocumentSequenceKeys.cs`:** حُذف الثابتان `WarehouseTransfer` و`Stocktaking` وحُذفا من `All` (المصفوفة الآن **10** مفاتيح؛ الباقي بلا تغيير) · **`SalesSystem/SalesSystem.DataAccess/DbSeeder.cs`:** حُذف `[DocumentSequenceKeys.WarehouseTransfer] = 0` و`[DocumentSequenceKeys.Stocktaking] = 0` من `SyncDocumentSequencesAsync` مع سطري تعليق V2 الخاصين بهما · أُعيدت صياغة تعليق `D-08` فوق حلقة `foreach` على `DocumentSequenceKeys.All` لإزالة ذكر مفتاحي V2 · منطق صفوف `DocumentSequences` القائمة بلا تغيير (لا يحذف صفوفاً قديمة) |
| التحقق | `grep` في `SalesSystem/**/*.cs` عن `WarehouseTransfer\|Stocktaking` ⇒ **0 matches** |
| البناء (بتشغيل الـOrchestrator — بعد التغيير) | من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 85 Warning(s)** — تشغيل incremental (عدد التحذيرات غير قابل للمقارنة بين التشغيلات · البوابة = 0 Errors) |
| توضيح على البند المتبقي | **الخطوة الاختيارية 5 — المسجَّلة سابقاً «لم تُنفَّذ — بانتظار قرار المالك» في ملحق §10.2 أعلاه وفي §11 وفي §4 بالسجل — صارت الآن مُنفَّذة** بموافقة المالك أعلاه؛ الصفوف التاريخية أعلاه تبقى كما هي ولا تُعاد كتابتها · صفوف `DocumentSequences` القديمة في قاعدة البيانات لا تُحذف (منطق المزامنة لا يحذف) |
| المتبقي / المفتوح | اختبار المالك اليدوي · commit/push قيد التنفيذ بموافقة المالك · الحالة تبقى `awaiting-owner` · لا اختبارات آلية مكتوبة/مشغّلة (`RULE-N115`/`RULE-N117`) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | جولة مراجعة الشاشات الكاملة (B1 + B2) بـ6 مراجعين قراءة فقط + إصلاحاتها: **4B/33M/42m مغلقة** · 11m موثَّقة غير حاجزة |
| الملفات المتغيرة | تقتصر على الشاشات/الـMock/الخدمات التي طالتها الإصلاحات وفق تقارير المنفّذين (تفاصيلها في تقارير التسليم الأصلية) — **لا وثيقة قائمة مغلقة مسجَّلة في هذه البطاقة** |
| ما تم التحقق منه (بالأمر/المخرج) | البناء: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 73 Warning(s)** (exit 0) |
| ما لم يُتحقق منه | **اختبار المالك اليدوي** (بما فيه Mock QA) · **اعتماد المالك** · مراجعة EMP-008 لمحتوى الإصلاحات (سُجِّلت من إبلاغ EMP-001) |
| المخاطر / العوائق المفتوحة | 11 Minor مؤجَّلة/موثَّقة غير حاجزة (§5) · قرارا مالك: `m9` · `Security S1` · `appsettings.json` (`UseMockData=true`) ليس جزءاً من commit المصدر إلا بقرار المالك |
| ملحق `frmMain` — المراجعة | `code-reviewer` مستقل على `frmMain.cs` + `frmMain.Designer.cs` (بـ`Program.cs` دليل): **0 Blocker · 1 Major · 10 Minor** + Security Pass **0/0/1** · تأكيد صفر إحالات لشاشات/عناصر محاسبية أو موظفين مُزالة، وكل معالجات القائمة لنماذج موجودة ومسجَّلة في DI |
| ملحق `frmMain` — الإصلاحات | عبر `ui-agent`: تصحيح تعليق MVP (النسخ الاحتياطي ظاهر) · حذف `msbtnSettings`/`msbtnCompanySettings`/`msbtnUpdateCheck` ومعالجاتها ومدخلات المصمّم · توحيد `OpenSalesDocument`/`OpenPurchaseDocument` · استعادة `Normal`+`BringToFront` عند رفض الجديد · معالجة `_OpenForm == null` برسالة عربية · حذف `errorProvider1` و`using` غير المستخدم · تصحيح تعليق مصمّم · حذف `WireEnterAsTab` بلا أثر في هيكل MDI · `SessionManager.Clear()` عند الخروج |
| ملحق `frmMain` — البناء | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 85 Warning(s)** (تقرير المنفّذ — تشغيل incremental كامل) |
| ملحق `frmMain` — المؤجَّل | موضع «المدفوعات» (المبيعات أم الخزينة) · اختبار `AutoSize` عند استعادة MDI · فحص تسجيل الخروج — كلها قرار/اختبار المالك |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعات `code-reviewer` (B1 + B2 + ملحق `frmMain`) |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-056-formula-review-register.md` §4/§8 |
| موجة تنظيف القائمة (D1–D5) — المراجع/الموافقة | موافقة المالك 2026-12-18 على مقترح التنظيف D1–D5 — «نفذ الان» · تنفيذ عبر `ui-agent` (EMP-004) + أرشفة عبر `archive-documentation-officer` (EMP-007) · التفاصيل في §10.2 |
| موجة تنظيف القائمة (D1–D5) — الملفات المتغيرة (3) | `SalesSystem/SalesSystem.Desktop/Screens/frmMain.cs` · `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Program.cs` (سطرا DI فقط) — إضافة إلى أرشيف `docs/archive/deferred-v2-2026-12-18/` (6 ملفات · الحزمة 25 → 31) |
| موجة تنظيف القائمة (D1–D5) — ما تم التحقق منه (بالأمر/المخرج) | البناء من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 73 Warning(s)** (تشغيل incremental — عدد التحذيرات غير قابل للمقارنة · البوابة = 0 Errors) — بتشغيل الـOrchestrator · ملاحظة: بناء وسيط أبلغ 86 تحذيراً منها CS0649 على `msbtnChangePassword` فأُصلح بإعادة `msbtnChangePassword = new ToolStripMenuItem();` |
| موجة تنظيف القائمة (D1–D5) — ما لم يُتحقق منه | اختبار المالك اليدوي لـ`frmMain` (قائمة التحقق المكوَّنة من 10 صفوف: ترتيب القائمة · غياب «المدفوعات» · غياب «حركة مخزون» · فتح المرتجعات · محتويات إعدادات الحساب · فتح تغيير كلمة المرور كنمطية · تسجيل الخروج · التسميات · لاحقة وضع التجربة · ألوان الثيم) · لا اختبار آلي مكتوب (`RULE-N115`) · لم يُتحقق EMP-008 من محتوى الكود (سُجِّل من إبلاغ EMP-001) · لا ادعاء بنجاح اختبارات يدوية |
| موجة تنظيف القائمة (D1–D5) — المخاطر/المتبقي | حذف الملفات الأصلية للشاشتين المؤرشفتين (`frmListPayments` · `frmInventoryList`) للمالك وحده · `appsettings.json` (`UseMockData=true`) تعديل مالك غير مُودَع ولم يُمسّ · commit/push لم يُنفَّذ بعد (بانتظار موافقة المالك) · الحالة تبقى `awaiting-owner` |
| ملحق تنفيذ الحذف (2026-12-18) — النتيجة | بموافقة المالك «عدل الصلاحيات» ثم «نفّذ الحذف» (2026-12-18): عُدِّلت 3 أنماط shell ضيقة في `.opencode/agents/implement-agent.md` (الأسطر 13–15) عبر `agent-maintainer` (EMP-010) · نفّذ `implement-agent` 3 أوامر (exit code 0 بلا مخرج): حذف 3 ملفات `frmListPayments*` من `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/` · حذف 3 ملفات `frmInventoryList*` من `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/` · حذف مجلد OneDrive البائت `…\Screens\Reports\Forms\Accounting` (`-Recurse`) · التحقق: `glob` ⇒ **No files found** · `grep` على `SalesSystem/**/*.cs` ⇒ **No matches found** · الأرشيف يبقى المرجع (6 ملفات · الحزمة 25 → 31) · التفاصيل في ملحق §10.2 |
| ملحق تنفيذ الحذف (2026-12-18) — البناء والمتبقي | من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 73 Warning(s)** (incremental · 48.22s · البوابة = 0 Errors) · **المتبقي:** اختبار المالك اليدوي لـ`frmMain` · commit/push بانتظار موافقة منفصلة من المالك · الحالة تبقى `awaiting-owner` · لا اختبارات آلية مكتوبة/مشغّلة · الخطوة الاختيارية 5 (DocumentSequenceKeys WarehouseTransfer/Stocktaking + DbSeeder) لم تُنفَّذ — بانتظار قرار المالك |
| ملحق إزالة مفاتيح V2 (الخطوة الاختيارية 5 — 2026-12-18) — النتيجة | بموافقة المالك 2026-12-18 «3 قم بأزالة» ونُفِّذت عبر `implement-agent`: `SalesSystem/SalesSystem.Common/DocumentSequenceKeys.cs` — حُذف `WarehouseTransfer` و`Stocktaking` من الثوابت ومن `All` (المصفوفة الآن **10** مفاتيح؛ الباقي بلا تغيير) · `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` — حُذف `[DocumentSequenceKeys.WarehouseTransfer] = 0` و`[DocumentSequenceKeys.Stocktaking] = 0` من `SyncDocumentSequencesAsync` مع سطري تعليق V2، وأُعيدت صياغة تعليق `D-08` فوق حلقة `DocumentSequenceKeys.All` لإزالة ذكر مفتاحي V2 · منطق صفوف `DocumentSequences` القائمة بلا تغيير (لا يحذف صفوفاً قديمة) · **الخطوة الاختيارية 5 صارت مُنفَّذة** (كانت مسجَّلة «لم تُنفَّذ» في الملحق أعلاه — الصفوف التاريخية لم تُعد كتابتها) |
| ملحق إزالة مفاتيح V2 (الخطوة الاختيارية 5 — 2026-12-18) — التحقق والبناء والمتبقي | **التحقق:** `grep` في `SalesSystem/**/*.cs` عن `WarehouseTransfer\|Stocktaking` ⇒ **0 matches** · **البناء:** من `SalesSystem/`: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 85 Warning(s)** (incremental · البوابة = 0 Errors · عدد التحذيرات غير قابل للمقارنة بين التشغيلات) · **المتبقي:** اختبار المالك اليدوي · commit/push قيد التنفيذ بموافقة المالك · الحالة تبقى `awaiting-owner` · لا اختبارات آلية مكتوبة/مشغّلة |

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- الجولة السابقة: `TASK-056`…`TASK-066` (تسلسل `docs/TASKS/INDEX.md`)
- السجل: `docs/reports/TASK-056-formula-review-register.md` (§4 · §8)
