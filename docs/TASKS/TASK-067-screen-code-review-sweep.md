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

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- الجولة السابقة: `TASK-056`…`TASK-066` (تسلسل `docs/TASKS/INDEX.md`)
- السجل: `docs/reports/TASK-056-formula-review-register.md` (§4 · §8)
