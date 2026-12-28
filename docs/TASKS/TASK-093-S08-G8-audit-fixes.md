# TASK-093 · S08-G8 (`CASHBOX-RECEIPTS-PAYMENTS`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S08-G8` — `G8-CASHBOX-RECEIPTS-PAYMENTS` |
| النوع | فحص كود (قراءة فقط) + موجات إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — اعتماد المالك نتيجة اختبار G8 ✅ (2026-12-28) — نصّه الحرفي «انتهيت الان» — لم تُسجَّل نتيجة بند-ببند (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (شاشات + 6 تقارير + مسار الخدمات — حسب التكليف · مُبلَّغ)

- **الشاشة العامة:** `frmCashDocumentsMaster` + المحرّرات الأربعة (`ctrlExpenseEditor` · `ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor`) + `ICashDocumentEditor` + `CashDocumentEditorBase`.
- **شاشتا الصندوق:** `frmCRUDCashBoxMaster` · `frmListCashBoxTransactions` + `frmCustomerStatement`.
- **تقارير G8 الستة:** `frmCashBoxSummaryReport` · `frmDailyClosureReport` · `frmCashReversalsReport` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport` · `frmAgingReport`.
- **الخدمات/الموديلات:** `ExpenseService` · `CustomerReceiptService` · `SupplierPaymentService` · `SupplierPaymentApplicationService` · `CashReversalService` · `CashBoxService` · `CashBoxReportService` · `ReportService` · `ReportRepository` · `PartyBalanceCalculator` · `Expense.cs` · DTOs (`SupplierPaymentDtos` · `CashReversalDtos` · `Responses/ExpenseDto` · `Responses/CustomerReceiptDto` · `Responses/CashBoxDto` · `Responses/CashBoxMovementDto` · `Responses/SupplierPaymentApplicationDto` · `ReportDtos`) · `Direct*` wrappers · Interfaces.
- **المكبدات (7 + ملحق):**
  - مكبدات: `MockCashDocumentsDesktopService` · `MockExpenseDesktopService` · `MockCustomerReceiptDesktopService` · `MockSupplierPaymentDesktopService` · `MockCashBoxDesktopService` · `MockCashBoxReportDesktopService` · `MockReportDesktopService`.
  - **ملحق:** `MockSalesInvoiceDesktopService` + `MockPurchaseInvoiceDesktopService`.
- **خارج النطاق:** أي كود · `docs/QUALITY/**` · `INDEX`/`ACTIVE` · `git` (في جلسة EMP-008).

## 2. الفحص — 6 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmCashDocumentsMaster` (الشل) | `PASS WITH NOTES` | 0 | 3 | 8 |
| B | المحرّرات الأربعة + `CashDocumentEditorBase` | `PASS WITH NOTES` | 0 | 1 | 7 |
| C | باك-إند المستندات النقدية | `FAIL` | 0 | 5 | 7 |
| D | باك-إند تقارير G8 | `FAIL` | 0 | 4 | 3 |
| E | شاشات G8 الأخرى + واجهة التقارير | `FAIL` | 0 | 1 | 10 |
| F | المكبدات + DI + المسح الشامل + الأمان | `PASS WITH NOTES` | 0 | 0 | 8 |
| **الإجمالي** | | | **0** | **14** | **43** |

- **الأمان `0/0/0`** في كل الفحوص.
- **DI:** 12/12 شاشة/عقد + 6/6 عقود G8 في **فرعَي** `UseMockData` (`Program.cs`).
- **`RULE-N254`: 0 مخالفة** · **`RULE-N179`: 0** · **`RULE-N193`:** 4/4 محرّرات `WireEnterAsTab` ثنائي (وعيب `AcceptButton` على شبكة `frmListCashBoxTransactions` اكتشفه الفحص E وأُصلح) · **`RULE-N148`** سليم · **`RULE-N264`** مطابق (بذور 1/1/1/1 + `ThirdPartyId = null` في 4/4 + حقول ID الرمادية) · **`RULE-N268`** 6 اشتراكات `DataBack` بلا إعادة تحميل · **`MessageBox`/`ex.Message` = 0** · `cbFilterBy` = 0.

## 3. قرارات المالك (2026-12-28 — الحرفية)

1. **«يعني يكون فيه اسم شعار تحذير. سوف يتم، هل تسمح بحساب المنتهي بالسالب يعني إشعار»** — رصيد الصندوق السالب: **إشعار تحذير/تأكيد** (`clsDialogs.Confirm` افتراضه «لا») قبل أي عملية تجعله سالباً؛ يُسمح عند الموافقة؛ فشل قراءة الرصيد لا يحجب (أُنجز في `_ConfirmCashBoxBalanceAllowsAsync` داخل الشل).
2. **«إضافة الاشتراط إلى BLL (موصى به)»** — اشتراط بيان المصروف «بيان العملية مطلوب.» في `Expense.Create/Update`.
3. **«تأجيلهما إلى TASK-090 (موصى به)»** — تأجيل منطق العمل المكرر في `DirectCashDocumentsService` + الخدمة الميتة `SupplierPaymentApplicationService` إلى `TASK-090`.
4. **«توحيد الدلالة: طرح العكس من TotalPayments (موصى به)»** — `GetCustomerBalancesReportAsync` (مثل المورد).
5. **«إضافة الفحص إلى CashBoxService (موصى به)»** — «اسم الصندوق مستخدم بالفعل» + `ErrorCodes.DuplicateEntry`.
6. **«مقصود — ابقِه (موصى به)»** — إبقاء قفل radio T1–T5 بعد تحديد سطر.

**قرار الترحيل:** «أُولِّد وأُشغِّل الترحيل الآن (موصى به)» — المالك يولّد ويشغّل ترحيل `CashReversals` + الأعمدة الستة (`ThirdPartyId`/`ThirdPartyKind` على `CustomerReceipts`/`SupplierPayments`/`Expenses`) — **لم يُبلَّغ إنجازه بعد** (`RULE-N216`).

## 4. موجات الإصلاح (تعديل فقط `RULE-N270` · مُبلَّغة)

| الموجة | الوكيل | أهم إصلاح |
|---|---|---|
| `G8-F1a` | (باك-إند المستندات النقدية — Expense/CustomerReceipt/SupplierPayment) | تاريخ `Expense` `.Date` بدل `ToUniversalTime()` · اشتراط البيان «بيان العملية مطلوب.» · `FirstOrDefaultIgnoreFiltersAsync` + حارس «ملغي بالفعل.» في `ExpenseService.Update/Post` و`SupplierPaymentService.Update/Post` · `ExpenseService.DeleteAsync` داخل `ExecuteTransactionAsync` · بيوت أسماء الطرف/الصندوق عبر `ignoreQueryFilters` (`GetCashBoxNamesAsync`/`GetCustomerNamesAsync`) · حرّاس `SupplierPaymentService.CreateAsync` («الصندوق مطلوب.» / «الصندوق غير موجود» / «طريقة الدفع غير صالحة») + `DateTime.Today`. |
| `G8-F1b` | (CashBox/CashReversal + Direct) | `CashBoxService.GetBalanceAsync/GetMovementsAsync` بـ`FirstOrDefaultIgnoreFiltersAsync` · فحص تكرار اسم الصندوق في `Create/Update` · `CashReversalService` يرفض «الفاتورة المرتبطة بالسند الأصلي غير صالحة للعكس.» بدل التجاهل الصامت. (بندا `DirectSupplierPaymentService` و`DirectCashBoxService.TransferAsync` **لم يُنفَّذا** — يحتاجان تغيير واجهة/عقد.) |
| `G8-F2` | (تقارير G8) | `IgnoreQueryFilters` لأرصدة العملاء والموردين · `TotalPayments` للعميل صافياً (المقبوض − العكس) · `CashBoxReportService` قراءة الصناديق بلا فلتر `IsActive` + تصحيح التعليق · `ReportService` رفض `partyType` غير المعروف · `PartyBalanceCalculator` قراءة كل الأطراف للأعمار. |
| `G8-F3` | (الشل `frmCashDocumentsMaster`) | `CellMouseDown` · تفريغ الشبكة/الملخص وإعادة التحميل عند تبديل التركيبة (`_ReloadThenStartNewSafe`) + تصفير `_pendingSelectId` · `UnsavedChangesHelper.Attach` + `Close()` وحيد · `_isSaving` في `cmsEdit_Click` · «الملغاة فقط» تسبق `cbStatus` · `SortMode=NotSortable` (10 أعمدة) · `Warning` ×3 · `ConfirmEdit` · ثوابت `InvoiceStatus` · توسيع المدى لبيت واحد (`_WidenRangeToInclude`) · مسح التصفية بعد نجاح التحميل · **إشعار الرصيد السالب** (`_ConfirmCashBoxBalanceAllowsAsync` — يقرأ `ICashBoxReportDesktopService.GetCashBoxSummaryAsync(DateTime.Today).NetBalance`، إشارات `_CashEffect` مطابقة لـ`CashMovementCalculator`). |
| `G8-F4` | (المحرّرات الأربعة) | عرض سند العكس المُرحَّل/الملغي بمبلغه الصحيح (`excludeReversalId: document.Id` بلا شرط · بلا قصّ في `applyAmount:false` · «مستنفدة» للمسودة فقط) · إزالة سقف `_defaultAmountMaximum` عن المبلغ المحمَّل · لقطة `_loadedInvoiceId`/`_loadedOriginalId` عند فشل القراءة · `ApplyEditorEnabled()` في `SetLinkMode` · ثوابت `InvoiceStatus`/`PaymentMethod` · حذف ذكر الطرف الثالث من تعليق `ctrlExpenseEditor` · حارس `IsDisposed`. |
| `G8-F5a` | (شاشتا الصندوق) | `dgvTransactions.Enter/Leave` يعيدان `AcceptButton` (**`Enter` يفتح المستند لا «تحديث»**) · `_isBusy` + تحميل واحد · `RowFilterHelper.DateRange` · ثابت `CancelledStatus` · حذف المعالج الفارغ `chkDefaultCashBox_CheckedChanged` · **8 أعمدة معلنة في المصمّم** («الرقم» = `DocId`) · حذف 4 حقول ميتة في `frmCRUDCashBoxMaster.Designer.cs` · `clsDialogs.Warning` ×3. |
| `G8-F5b` | (تقارير G8 الستة) | `result.Value is not null` + `Error ??` · `SaveFileDialog` بـ`using var` + `ShowDialog(this)` ×6 · تسمية «جارٍ التحميل...» في `loadingPanel` ×4 · `ApplyForm`/`ApplyReferenceLook` آخر عبارتين في `frmCashReversalsReport`. |
| `G8-F6` | (المكبدات) | نص «المبلغ يجب أن يكون أكبر من الصفر.» · «بيان العملية مطلوب.» · حرّاس الصندوق في مكبد المصروف · `ValidateExpenseCashBox` → «الصندوق مطلوب.» · إزالة `CashBoxName` من البحث · مواءمة `partyType` والأعمار. |
| `G8-F1a-ملحق` | (ملحق) | إضافة `notes: "بيان اختبار"` لـ`CreateExpense` في `SalesSystem.Tests/G8/G8DocumentStateRulesTests.cs` (منع فشل 3 اختبارات) + حارس وجود الصندوق في `ExpenseService.UpdateAsync`. |
| `G8-F6-ملحق` | (ملحق) | إزالة فلتر `IsActive` من أطراف الأعمار في `MockReportDesktopService` + قبول `partyType` كـBLL («Customers»/«Suppliers» فقط + نص الرفض نفسه). |
| `G8-R1` | (تكافؤ Mock) | «المصروف ملغي بالفعل.» · حرّاس سند الصرف الثلاثة · `DateTime.Today` · رفض العكس «الفاتورة المرتبطة بالسند الأصلي غير صالحة للعكس.» في الـMock · `_NameExists` بفلتر `IsActive` وترتيب BLL · `IsActive` في حرّاس الصندوق. |
| `G8-R1-ملحق` | (ملحق) | `MockCustomerReceiptDesktopService` (`&& b.IsActive` في الإنشاء/التعديل) · `MockSalesInvoiceDesktopService:441-444` و`MockPurchaseInvoiceDesktopService:568-572` (`&& c.IsActive`). |
| `G8-R2` | (واجهة) | حارس `_isSaving` في `rbKind_CheckedChanged` · عدم قصّ المبلغ المحمَّل فوق 1e8 في `SetSelectedInvoice(null)`/`ClearOriginal` (الثلاثة) · إرخاء التصفية غير التاريخية عند فشل تحديد السطر (`_RelaxNonDateFilters`) · `e.Handled/SuppressKeyPress` قبل `_OpenSelectedDocument()`. |

### المراجعتان المستقلتان التفاضليتان (بعد البناء الأول · مُبلَّغة)

| المراجعة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| باك-إند + Mock | `PASS WITH NOTES` | 0 / 0 / 6m | كلها تكافؤ Mock↔BLL ⇒ صارت `G8-R1` |
| واجهة | `PASS WITH NOTES` | 0 / 0 / 4m | صارت `G8-R2` |
| **الأمان (كلتاهما)** | `0 / 0 / 0` | — | — |

## 5. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي أول (بعد `F1a–F6` والملحقين):** **`0 Error(s) / 75 Warning(s)`** · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`** (703 ms).
- **بناء مركزي نهائي (بعد `R1`/`R2` والملحق):** **`0 Error(s) / 75 Warning(s)`** (زمن `00:00:42.11`) · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`** (731 ms).
- **تحذيرات معلومة سابقة:** `CS8618`/`CS8602`/`CS8604`/`CS8600`/`CS0169`/`CA1416` (منها `GridFormatHelper` ×5 · `ReportUiStandardizer:948` · `frmAddUpdateSalesInvoice:3869` · `frmCustomerStatement` ×6 · `SalesReturnService:777` · `CashBoxService:94,138`).

## 6. ملاحظات مؤجّلة مقصودة / خارج النطاق

- **`TASK-090` (بقرار المالك):** منطق العمل المكرر في `DirectCashDocumentsService` + الخدمة الميتة `SupplierPaymentApplicationService` (بلا تحقق/معاملة و0 مستهلكين).
- لم يُنفَّذ (يحتاج تغيير واجهة/عقد): `DirectSupplierPaymentService` ترشيح المورد في الذاكرة (لا معرّف مورد في `GetAllAsync`) · `DirectCashBoxService.TransferAsync` نص ثابت (`TransferAsync` غير معلن في `ICashBoxService`) · `MoneyText` بتنسيق `InvariantCulture` (لا بيت تنسيق في BLL).
- ملاحظات Minor أُبلغت ولم تُصلَح (خارج البنود): `_ResetForm` fire-and-forget · `CustomerBalanceReportDto.TotalPayments => 0m` ثابت في DTO · `CreditReceiptService` `Include("SalesInvoice")` المفلتر لأرقام فواتير التخصيصات · `_LoadDocumentsAsync`/`_FillFormAsync` يعرضان رفض القراءة بـ`Error` · معادلة الرصيد في بيتين (`ReportRepository` و`PartyBalanceCalculator`) · `frmListCashBoxTransactions` تنسيق `FromArgb` القصير (دَين `RULE-N204`) · `ICashBoxDesktopService.GetBalanceAsync` غير معلَن (استُعمل `ICashBoxReportDesktopService.GetCashBoxSummaryAsync`) · التحقق من الرصيد يستخدم `DateTime.Today` دائماً.
- `docs/QUALITY/**` لم تُسجَّل (وكيل آخر) · **الترحيل معلّق على المالك** (`CashReversals` + 6 أعمدة NULL) — الوضع الحقيقي لا يعمل كاملاً في G8 قبل تطبيقه — **تحديث (2026-12-28): لم يُثبَت تنفيذه بالقياس — لا ملف Migration جديد (`Migrations/` 4 ترحيلات)؛ إن نُفِّذ بSQL مباشر من المالك يُسجَّل لاحقاً.**
- لا تغيير في الهيكل (بلا Migration من أي وكيل — `RULE-N216`).

## 7. الخطوة التالية

- **الرفع** (كوميتات مستقلة) ثم **قائمة اختبار المالك اليدوي للوضع الحقيقي** بعد ترحيله، ثم `G9` (`REPORTS-AND-RELEASE`) بعد قبول المالك.
- **نتيجة اختبار المالك لـ`G8` (2026-12-28):** **✅ مُقبل** — **نصّه الحرفي:** «انتهيت الان» — الحالة صارت `owner-accepted` — **لم تُسجَّل نتيجة بند-ببند** (`RULE-N196`) — ثم اكتملت شريحة `S09-G9` واعتمدها المالك أيضاً، وأُغلقت الدورة `TASK-093`.

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S08-G8` — `G8-CASHBOX-RECEIPTS-PAYMENTS` — **`owner-accepted`** — اعتماد المالك نتيجة اختبار G8 ✅ (2026-12-28) — نصّه الحرفي «انتهيت الان» — لم تُسجَّل نتيجة بند-ببند (ليست `closed`/`done`).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز الفحص (6 فحوصات · `0 B · 14 M · 43 m` · الأمان `0/0/0`) + قرارات المالك الستة + قرار الترحيل + موجات الإصلاح `G8-F1a`/`G8-F1b`/`G8-F2`/`G8-F3`/`G8-F4`/`G8-F5a`/`G8-F5b`/`G8-F6` و`G8-R1`/`G8-R2` والملاحق (`F1a-ملحق` · `F6-ملحق` · `R1-ملحق`) + مراجعتان مستقلتان تفاضليتان (`باك-إند+Mock 0/0/6m` · `واجهة 0/0/4m` · الأمان `0/0/0`) + بناء/اختبارات خضراء (مُبلَّغة) · **والاعتماد:** اعتمد المالك نتيجة اختبار `G8` ✅ (2026-12-28 — نصّه الحرفي: «انتهيت الان») ⇒ الحالة `owner-accepted` · **وبقي:** الترحيل (لم يُثبَت — لا ملف Migration جديد بالقياس) والرفع (كوميتات مستقلة — بياناته بعد الرفع).
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** يُضاف بعد الرفع — لا `git` في جلسة EMP-008 · الفرع `master`.
- **الفحوص والبناء:** بناء مركزي أول (بعد `F1a–F6` والملحقين) `0 Error(s) / 75 Warning(s)` · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` (703 ms) · بناء مركزي نهائي (بعد `R1`/`R2` والملحق) `0 Error(s) / 75 Warning(s)` (00:00:42.11) · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` (731 ms) — مُبلَّغة · تحذيرات معلومة سابقة `CS8618`/`CS8602`/`CS8604`/`CS8600`/`CS0169`/`CA1416` (منها `GridFormatHelper` ×5 · `ReportUiStandardizer:948` · `frmAddUpdateSalesInvoice:3869` · `frmCustomerStatement` ×6 · `SalesReturnService:777` · `CashBoxService:94,138`) لا تمنع الإغلاق.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **اعتمد المالك النتيجة — نصّه الحرفي «انتهيت الان» (2026-12-28) — لم تُسجَّل نتيجة بند-ببند** (النصّ المقتبس أعلاه هو المُسجَّل وحده · `RULE-N196`).
- **قرارات المالك الحرفية + التاريخ (2026-12-28):** «يعني يكون فيه اسم شعار تحذير. سوف يتم، هل تسمح بحساب المنتهي بالسالب يعني إشعار» · «إضافة الاشتراط إلى BLL (موصى به)» · «تأجيلهما إلى TASK-090 (موصى به)» · «توحيد الدلالة: طرح العكس من TotalPayments (موصى به)» · «إضافة الفحص إلى CashBoxService (موصى به)» · «مقصود — ابقِه (موصى به)» · **قرار الترحيل:** «أُولِّد وأُشغِّل الترحيل الآن (موصى به)» — لم يُبلَّغ إنجازه بعد.
- **الفجوات المؤجلة:** §6 (`TASK-090` بقرار المالك · بندان يحتاجان تغيير واجهة/عقد لم يُنفَّذا · Minor أُبلغت ولم تُصلَح · `docs/QUALITY/**` لم تُسجَّل · الترحيل معلّق على المالك).
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب · **الترحيل معلّق على المالك** (`CashReversals` + 6 أعمدة NULL) — الوضع الحقيقي لا يعمل كاملاً في G8 قبل تطبيقه (**لم يُثبَت تنفيذه بالقياس — 2026-12-28**) · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر) · كل تعديل لاحق = commit مستقل (`RULE-N233`) · بندا `DirectSupplierPaymentService` و`DirectCashBoxService.TransferAsync` لم يُنفَّذا (يحتاجان تغيير واجهة/عقد) · بلا Migration من أي وكيل (`RULE-N216`) · **اعتمد المالك `G8` (2026-12-28 — «انتهيت الان») ⇒ `owner-accepted`.**
- **الخطوة التالية المقترحة:** — (اكتملت الدورة: اعتمد المالك `G8` و`G9` نصّه الحرفي «انتهيت الان» 2026-12-28 وأُغلقت `TASK-093` · الترحيل: لم يُثبَت — لا ملف Migration جديد بالقياس؛ إن نُفِّذ بSQL مباشر من المالك يُسجَّل لاحقاً).
