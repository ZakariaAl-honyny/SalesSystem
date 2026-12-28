# TASK-093 · S03-G3 (`CUSTOMERS-AND-SUPPLIERS`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S03-G3` — `G3-CUSTOMERS-AND-SUPPLIERS` |
| النوع | فحص كود (قراءة فقط) + موجة إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — اختبار المالك ✅ 2026-12-28 (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق — 9 شاشات وعناصرها (مُبلَّغ)

- **العملاء:** `frmCRUDCustomerMaster` · `frmCustomerSelection` · `frmCustomerStatement` · `frmFindCustomer` · `frmShowCustomerCard` (+ `ctrlCustomerCard` · `ctrlCustomerCardWithFilter`)
- **الموردون:** `frmCRUDCSupplierMaster` · `frmFindSupplier` · `frmShowSupplierCard` · `frmSupplierSelection` (+ `ctrlSupplierCard` · `ctrlSupplierCardWithFilter`)
- **الباك-إند:** `CustomerService` · `SupplierService` + الواجهتان المكتبيتان + `Direct*` المقابلتان
- **المستهلكان:** `Helpers/PaymentEntryHelper.cs` · `Global Classes/clsValidation.cs`

## 2. الفحص — 5 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false`)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmCRUDCustomerMaster` + `CustomerService` | `FAIL` | 0 | 5 | 8 |
| B | `frmCRUDCSupplierMaster` + `SupplierService` | `FAIL` | 0 | 2 | 9 |
| C | المنتقيان + `Direct`/الواجهات + المستدعون (`RULE-N268`) | `PASS WITH NOTES` | 0 | 1 | 6 |
| D | `frmFindCustomer`/`frmShowCustomerCard`/`frmCustomerStatement` + عناصر العملاء | `FAIL` | 0 | 6 | 16 |
| E | نظائر المورد + المسح الشامل + هوية الافتراضيات (`RULE-N264`) | `PASS WITH NOTES` | 0 | 0 | 4 |
| **الإجمالي** | **3 FAIL · 2 PASS WITH NOTES** | | **0** | **14** | **43** |

## 3. أبرز العيوب (Majors — 14 · مُبلَّغة، بلا نسخ كود)

1. **لا فحص تكرار** لاسم العميل/المورد في `BLL` ⇒ فرع `DuplicateEntry` في الشاشتين **ميت**.
2. `CustomerService.DeleteAsync` **بلا `try/catch`** ⇒ استثناء الحفظ يترك `ChangeTracker` معلّقاً.
3. **فخّ `isActive=false`** عند غياب الكاش في شاشة العميل: «تعديل» يرسل `IsActive:false` ⇒ **تعطيل صامت** لعميل حيّ.
4. فلتر «تجاوز حد الائتمان» في الشاشتين **بلا شرط `CreditLimit > 0`** (والمعيار `<= 0` = بلا حد).
5. **لا `MaxLength` ولا فحص أطوال** مقابل أعمدة القاعدة.
6. **`_ValidateCreditLimit` / فحص السالب ميت** (`Minimum` الافتراضي 0) في المورد والعميل (`PILOT-1`).
7. **ترتيب `pnlGrid.Controls.Add` معكوس** في `frmSupplierSelection.Designer.cs` ⇒ `lblNoData` لا تظهر (`RULE-N125`).
8. **كشف الحساب `frmCustomerStatement`:** إعادة بناء محلية تُغفل **سندات العكس ⇒ رصيد خاطئ** · استدعاء `MockCashBoxReportDesktopService.SalesReturnNetAmount` **من مسار الإنتاج** · فشل التحميل **لا يوقف الكشف** (تعليق يكذب) · «تحديث/`F5`» يحسب من **لقطات قديمة** (`RULE-N148`) · «تحليل أعمار الديون» قاعدة ثانية تخالف الموحّدة.

## 4. موجات الإصلاح (تعديل فقط — `RULE-N270` · وكلاء متوازون بملفات منفصلة)

> قوائم الملفات المغلقة لا تُنسخ في السجل (`RULE-N174`) — مصدرها بطاقة التوجيه/أمر التنفيذ؛ العمود أدناه وصفي مختصر (من التكليف).

| الموجة | الملفات (وصف) | أهم إصلاح |
|---|---|---|
| `G3-F1` (`backend-architect`) | `CustomerService.cs` · `SupplierService.cs` | تكرار الاسم بـ`DuplicateEntry` (بعد `Trim`) · `ValidationError` في `DomainException` · `try/catch` في `DeleteAsync` (يمرّ بمسار `RULE-N213`) · `catch` عام في `PermanentDeleteAsync` |
| `G3-F1b` (`implement-agent` — بعد رفض صلاحية `Models/**` على backend) | `Models/Customer.cs` · `Models/Supplier.cs` | `if (paymentTermDays.HasValue)` · `if (commercialRegisterNo != null) … Trim()` (منع المسح الصامت) |
| `G3-F2` (ui) | `frmCRUDCustomerMaster.cs/.Designer.cs` | فخّ `isActive` (جلب `GetByIdAsync` + افتراضي `true` + `hasMemoryRecord`) · حد الائتمان بـ`CreditLimit > 0` · `MaxLength` + `_ValidateFieldLengths` + تحقق هاتف/بريد · حذف الفحص الميت · حراس busy/`F5`/`btnDelete` · حذف حجب الترقيم في البحث · 68 موضع ألوان `RULE-N204` |
| `G3-F3` (ui) | `frmCRUDCSupplierMaster.cs/.Designer.cs` | حذف `_ValidateCreditLimit` الميت · حراس `_actionButtonsBusy` · الجدول يبقى عند الفشل · `CreditLimit > 0` · حذف حجب الترقيم · `MaxLength` + تحقق · حذف `CellContentClick` الميت · اختيار مورد خارج التصفية |
| `G3-F4` (ui) | `frmCustomerSelection.*` · `frmSupplierSelection.*` · `Helpers/PaymentEntryHelper.cs` | **ترتيب `Controls.Add` في منتقي المورد** · حارس `_loadingBusy` · إزالة حقول/سطور ميتة · ألوان + `MaximizeBox/MinimizeBox` · `Dispose` الجداول · `PaymentEntryHelper` → `DataBack` + `using` (`RULE-N268`) |
| `G3-F5` (ui) | `frmCustomerStatement.cs/.Designer.cs` | **إعادة البناء على البيت الموحّد** `GetAccountStatementAsync` (سندات العكس + رصيد صحيح) وحذف الجمع المحلي واستدعاء الـMock · معالجة فشل صادقة · `F5` يعيد القراءة · التقادم عبر `GetAgingReportAsync` (5 شرائح) · صيغة الألوان + خط عريض مخزَّن + نطاق معكوس · `try/catch` للـ`Load` · `ApplyGreenTheme` في المُنشئ |
| `G3-F6` (ui) | `ctrlCustomerCardWithFilter.*` · `ctrlSupplierCardWithFilter.*` · `frmShowCustomerCard.cs` · `frmShowSupplierCard.cs/.Designer.cs` | ألوان `RULE-N204` (22 موضعاً) · `RULE-N133` (فحص `OpenForms` قبل `GetRequiredService` في 4 مواضع) · `RULE-N264` في `_BuildDisplay` («الاسم (الرقم) — الهاتف») · «آخر طلب يفوز» + `btnReload` يعيد البطاقة (العميل) · حذف `lblTitle` الميت (المورد) |

## 5. المراجعات المستقلة (6 مراجعين)

| الموجة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| `F1` | `PASS WITH NOTES` | 0 / 0 / 3m | — |
| `F2` | `FAIL` | 0 / **1** / 6m | Major: `clsValidation.IsPhone` الصارم يحجب تعديل أي سجل بهاتف منسّق — وبذور المشروع نفسها بهذا النسق |
| `F3` | `FAIL` | 0 / **2** / 5m | نفس الـMajor + حارس `btnRefresh_Click` ميت |
| `F4` | `PASS WITH NOTES` | 0 / 0 / 1m | — |
| `F5` | `FAIL` | 0 / **1** / 8m | Major: سباق إسقاط التحديث بعد التحوّل إلى `async` |
| `F6` | `PASS WITH NOTES` | 0 / 0 / 5m | — |
| **الإجمالي** | | **0 B · 4 M · 28 m** | |

## 6. موجة الملاحظات `G3-R0…R6` (7 موجات · كلها أُصلحت · مُبلَّغة)

- **`R0`** (`implement-agent` بعد رفض صلاحية `Global Classes` على `ui-agent`): `clsValidation.IsPhone` يتسامح مع المسافات/الشرطات/الأقواس ثم يطابق 7–15 رقماً.
- **`R1`:** `Trim` الاسم قبل فحص التكرار · استثناء `OperationCanceledException` من الـ`catch` العام (4 مواضع).
- **`R2`:** `btnClose.Enabled = !_actionButtonsBusy` · حذف `gbEditor_Enter` · تصحيح تعليق `Minimum` · `btnSave/Edit` بـ`async void` · تحذير عند فشل `GetByIdAsync`.
- **`R3`:** ضبط `_actionButtonsBusy` في `btnRefresh_Click` · مسار المعطّل في `btnFindSupplier` · `ShowRejectTooltip` · `Minimum = 0` صريح · `Info` عند `_SelectGridRow=false`.
- **`R4`:** `Cursor` داخل `try` في المنتقيين.
- **`R5`:** `_refreshPending` · رسالة فشل التقادم · «حتى تاريخ اليوم» · `PartyId` فقط · «الرقم» في التفاصيل · خطوط المصمّم `10F/10 Bold` · حذف `flowFilter_Paint` · نطاق معكوس بلا حوارات.
- **`R6`:** `_pendingCt` · كتم الإبلاغ المتجاوَز · حارس `_isSearching` في `btnReload_Click` (العنصرين) · إحالة `RULE-N53`.
- **مراجعة تفاضلية بعدها:** `PASS WITH NOTES` — `0 B · 0 M · 3 m` · ثم تنظيف سطرين: `btnClose` في شاشة المورد + حارس `_globalEscape` أثناء العمل في الشاشتين.

## 7. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- البناء المركزي الواحد `--no-incremental` بمجلد مؤثرات مشترك `ss-artifacts`: **`0 Error(s) / 81 Warning(s)`** — انخفاض **4** عن **85** السابقة.
- الاختبارات بعد البناء (`--no-build`): **`Failed: 0 · Passed: 185 · Skipped: 0 · Total: 185`**.
- أُعيد البناء بعد تنظيف السطرين بنفس الأرقام: **`0 Errors / 81 Warnings` · `185/185`**.

## 8. ملاحظات مؤجّلة مقصودة (Minor — لا تُغلق الشريحة)

1. تكرار `_ValidateFieldLengths` في 4 شاشات و`_ValidateContactFormats` في 2 (دَين `RULE-N172` — بيت واحد مستقبلاً).
2. فحص التكرار بـ`AnyAsync` المفلتر (يطابق الأشقاء)؛ إعادة استخدام اسم سجل معطَّل مسموحة و`ReactivateAsync` بلا فحص تكرار.
3. `OperationCanceledException` في بقية `catch (Exception)` العامة في الخدمتين.
4. `phone/email/address/notes` في `Update`: إسناد غير مشروط (الشاشات ترسلها دائماً).
5. Mock لا يعيد `ErrorCodes.DuplicateEntry` (`RULE-N231`).
6. بطاقة المورد: لا «آخر طلب يفوز» ولا إعادة قراءة البطاقة عند التحديث (عدم تناظر مع العميل — سلوك مرئي).
7. `frmShowCustomerCard` ما زال فيه `lblTitle` ميت (مصمّمه خارج القائمة).
8. كشف الحساب: أعمدة الشبكتين غير معلنة في المصمّم (`m-3` مؤجَّل) · لا تصدير Excel للكشف (ميزة) · التقادم حتى اليوم لا حتى `to` (موثَّق بلافتة).
9. كشف عميل معطَّل غير متاح من المنتقي (المنتقي يعرض النشط فقط).
10. فلتر «عليه مديونية» `<> 0` يشمل الدائن (قرار مالك مؤجَّل `m5`).
11. الصف يظهر بيانات قديمة لحظياً حتى انتهاء إعادة التوليد (`M-1` residual).
12. `_ResetForm` يركّز `btnNew` وهو معطَّل مؤقتاً (نفس سلوك مسار الحذف).
13. شاشة المورد بلا `_isLoadingSuppliers`.
14. تحذيرات `CS8618/CS8602` قائمة في ملفات الشاشات (غير مانعة).
15. `docs/QUALITY/**` (ملك وكيل آخر — لم تُسجَّل بعد).
- **لا ترحيل جديد لهذه الشريحة** — الترحيل المعلَّق للمالك يخصّ `G8` (`CashReversals` + `ThirdPartyId`/`ThirdPartyKind`).

## 9. الخطوة التالية

- **نتيجة اختبار المالك اليدوي:** ✅ مُقبل — 2026-12-28 (نص المالك حرفياً: «اختبرت G3 ✅ — ابدأ G4 الآن») — الشريحة صارت **`owner-accepted`** وأمر المالك ببدء `G4` (`INVENTORY-AND-OPENING`).
- **اختبار المالك اليدوي لـ`G3`:** `docs/QUALITY/MODULES/G3-CUSTOMERS-AND-SUPPLIERS/MANUAL-CHECKLIST.md` **فارغ** (8 أسطر بلا بنود) ⇒ القائمة المشتقة (MEL) من محادثة المدير.
- ثم `commit`/`push` (بياناته يضيفها المدير بعد الرفع — لا `git` في جلسة EMP-008). *(مُحدَّث: نُفِّذ — انظر بطاقة التسليم)*
- **لا انتقال إلى `G4` قبل نتيجة المالك.** *(تحقق: نتيجة المالك 2026-12-28 ✅ وطلب بدء `G4`)*

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S03-G3` — `owner-accepted` — اختبار المالك ✅ 2026-12-28.
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز فحص الكود (5 فحوصات) + موجات الإصلاح `G3-F1–F6` (و`F1b`) و`G3-R0–R6` + مراجعة مستقلة (6 مراجعين) + مراجعة تفاضلية + بناء/اختبارات خضراء (مُبلَّغة) · بقي: اختبار المالك اليدوي + `commit`/`push` *(اختبار المالك ✅ مُقبل — 2026-12-28 · بقي `commit`/`push`)* *(مُحدَّث: نُفِّذ — انظر بطاقة التسليم)*.
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `docs/TASKS/TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** `master` · 8 كوميتات: `0a24bed` · `7a1d638` · `bd8f2af` · `51997a8` · `53e4fd0` · `107a32a` · `6ff0476` · `adbf2a4` — `push`: `67e4393..adbf2a4` (`master -> master` · local == origin) *(سابق: لم يُنفَّذ بعد — محفوظ للسجل)*.
- **ملفات لم تُرفع (معزولة — مُبلَّغة من EMP-001):** `.gitignore` · `V2_Archive/README.md` · `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx` · `V2_Archive/Version 14/`.
- **الفحوص والبناء:** بناء `--no-incremental` = `0 Error(s) / 81 Warning(s)` · اختبارات `185/185` (مُبلَّغة) · مراجعات مستقلة 6 (نتائجها في §5) + مراجعة تفاضلية (`0/0/3m`).
- **اختبار المالك اليدوي (الخطوات + النتيجة):** ✅ مُقبل — 2026-12-28 (نص المالك حرفياً: «اختبرت G3 ✅ — ابدأ G4 الآن»).
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **لم يُنفَّذ — بانتظار** (القائمة فارغة؛ MEL في محادثة المدير) *(سابق — قبل اختبار المالك المُقبل في 2026-12-28 أعلاه)*.
- **قرارات المالك الحرفية + التاريخ:** لا قرارات مالك جديدة في هذه الشريحة (نُقل المُبلَّغ فقط — 2026-12-28) · **نتيجة اختبار المالك (نقل EMP-001 · 2026-12-28 · اقتباس حرفي):** «اختبرت G3 ✅ — ابدأ G4 الآن».
- **الفجوات المؤجلة:** §8 (خمس عشرة ملاحظة Minor مقصودة).
- **تحذيرات للمحادثة التالية:** `MANUAL-CHECKLIST.md` فارغ ⇒ استخدم MEL · لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك + اعتماد رفع مكتوب · لا انتقال إلى `G4` قبل نتيجة المالك *(تاريخي — محسوم: اختبار المالك ✅ 2026-12-28 وأمر ببدء G4)* · الترحيل المعلَّق للمالك يخصّ `G8` ولا مسّ من الوكلاء (`RULE-N216`).
- **الخطوة التالية المقترحة:** اختبار المالك اليدوي لـ`G3` ثم `commit`/`push` ثم الانتقال إلى `G4`. *(مُحدَّث — 2026-12-28: الاختبار ✅ مُقبل ⇒ التالي: `commit`/`push` ثم بدء `G4` (`INVENTORY-AND-OPENING`) بأمر المالك)* *(مُحدَّث: نُفِّذ — انظر بطاقة التسليم)*.
