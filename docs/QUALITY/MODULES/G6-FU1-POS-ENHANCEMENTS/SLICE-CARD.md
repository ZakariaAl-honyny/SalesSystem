# G6-FU1 — تحسينات نقطة البيع + حذف «رقم السطر» + تأكيد الإغلاق

- **الحالة:** `Owner Approved` · **الاعتمادية:** G6 (`2d1cbe2` محلي) · **الطبقة:** UI فقط
- **الشاشات/الأهداف:** `frmPOS` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` + بيت جديد `Helpers/UnsavedChangesHelper.cs`

## قرارات المالك (2026-12-27)
- «frmPOS نقطة البيع… نوضح الاختيار الافتراضي للعميل النقدي… نعمل checkbox يتم اختيار عميل نقدي بشكل افتراضي» ⇒ `chkCashCustomer` («عميل نقدي» — مفعّل افتراضياً · داخل `flpCustomer`).
- «توضيح سعر التجزئة يعني بيبيعوا بسعر التجزئة فقط» ⇒ `colUnitPrice.HeaderText` «سعر التجزئة» + تلميح الشبكة/العمود (POS يبيع بـ`SalePrice` وحده أصلاً).
- «عمل إشعار تأكيد قبل الحفظ والترحيل. يكون سريع، إنتر إنتر» ⇒ `ConfirmSaleBeforeSave()` بـ`clsDialogs.ConfirmEdit(message, "تأكيد البيع")` (افتراضي «نعم» — Enter Enter) للمسار الطبيعي فقط بعد `ValidateBeforeSave` وقبل `_isBusy` (النص: عدد الأصناف + الإجمالي + نوع الدفع).
- «في مشكلة في شاشة المبيعات اللي هي رقم السطر. ما نحتاج رقم السطر… نحذف رقم السطر هذا اللي موجود في نهاية الـ DataGridView» ⇒ حذف `colLineId` (+ `dataGridViewCellStyle55`) من `frmAddUpdateSalesInvoice.Designer.cs` وإزالة فرع `CellFormatting` من `.cs` — `dgvItems` 10 أعمدة، بقي «رقم الصنف» و`LineId` في الموديل و`gbEntry.Text`.
- «عملية الخروج أو إغلاق الشاشة… لازم يكون فيه هناك رسالة تأكيد أن البيانات سيتم فقدها… رسالة تأكيد قبل إغلاق الشاشة يعني وإلغاء التعديل» ⇒ بيت واحد `UnsavedChangesHelper.Attach(Form, Func<bool>, string?, string?)` — `FormClosing` + `clsDialogs.Confirm` (افتراضي «لا») · توصيل مرة واحدة عبر `ConditionalWeakTable` · تخطّي `CloseReason.WindowsShutDown`/`ApplicationExitCall` · تسجيل فشل-open `Serilog.Log.Warning`.

## المنفَّذ
- **POS (`frmPOS.cs` + Designer):** `chkCashCustomer` — مفعّل: عميل نقدي (`Id=0`) + عرض اسمه + تعطيل «اختيار عميل»؛ إلغاؤه يفرّغ الحقل ويفعّل المنتقي؛ اختيار عميل حقيقي يُلغي الخيار تحت حارس؛ «آجل/مختلط» يُلغي الخيار ويُعطّل المربع ويطلب عميلاً؛ تراجع منتقي العميل يعيد الخيار؛ «جديد» يعيده · توضيح «سعر التجزئة» · `ConfirmSaleBeforeSave()` · `UnsavedChangesHelper.Attach(this, () => _cart.Count > 0, "توجد سلة غير محفوظة — سيتم فقدانها عند إغلاق الشاشة. هل تريد المتابعة؟")` وحذف الحوار المكرر من `btnClose_Click`.
- **حذف «رقم السطر»:** `frmAddUpdateSalesInvoice.Designer.cs` + `.cs` (الباقي كما هو).
- **تأكيد الإغلاق:** `Helpers/UnsavedChangesHelper.cs` (جديد) + `clsDialogs.ConfirmEdit(message, title)` (overload جديد) — مُستهلك في `frmAddUpdateSalesInvoice` (بصمة مسودة بلا رقم المستند + إدخال لوحة الإدخال النصف مكتمل · Esc بلا سؤالين · بلا سؤال بعد الحفظ/الترحيل/إلغاء المرتجع) · `frmAddUpdatePurchaseInvoice` (نفس النمط) · `frmPOS`.
- **إصلاحات من المراجعة:** حارس `chkCashCustomer` المزدوج (معالج + `Enabled` في `UpdateButtonState`) + حارس `PaymentEntryHelper.HasRealCustomer` في `ValidateBeforeSave` · تحديث شريط المعلومات وتوحيد مصدر `btnPickCustomer.Enabled` · `ResetForm` يستدعي `ResetEntryState` (إزالة تنبيه كاذب بعد «تعديل سطر ← جديد») · `CustomerRequiredMessage` ثابت واحد.

## الملفات (قائمة مغلقة)
- `SalesSystem/SalesSystem.Desktop/Helpers/UnsavedChangesHelper.cs` (جديد)
- `SalesSystem/SalesSystem.Desktop/Global Classes/clsDialogs.cs` (overload `ConfirmEdit(message, title)`)
- `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/POS/frmPOS.cs` + `frmPOS.Designer.cs`
- `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Sales/frmAddUpdateSalesInvoice.cs` + `frmAddUpdateSalesInvoice.Designer.cs`
- `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs`

> **تعديلات مالك يدوية معزولة (خارج هذه المهمة — لا تُرفع معها):** `.gitignore` · حذف `docs/Screenshot (480).png` · تصميم POS: نقل `btnPickCustomer` لـ`flpWarehouse` ومعالجان فارغان `flpPayment_Paint`/`flpCashBox_Paint`.

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-060` | `frmPOS` | Major | `Closed` | منع تفعيل «عميل نقدي» أثناء «آجل/مختلط» + حارس `HasRealCustomer` (`RULE-N167`/`RULE-N172`) |
| `ISS-061` | `frmPOS` | Minor | `Closed` | `UpdateInvoiceInfoLabel()` عند تبديل «عميل نقدي» |
| `ISS-062` | `frmPOS` | Minor | `Closed` | إعادة «عميل نقدي» بعد إلغاء المنتقي |
| `ISS-063` | `frmPOS` | Minor | `Closed` | استبدال إسناد `btnPickCustomer.Enabled` المكرر بـ`UpdateButtonState()` |
| `ISS-064` | `UnsavedChangesHelper` | Minor (+ أمن س-1/س-2) | `Closed` | `ConditionalWeakTable.TryAdd` + تخطّي إغلاق النظام + `Serilog.Log.Warning` |
| `ISS-065` | `frmAddUpdateSalesInvoice` | Minor | `Closed` | بصمة «متسخ» تغطي إدخال لوحة الإدخال النصف مكتمل |
| `ISS-066` | `frmAddUpdateSalesInvoice` | Minor | `Closed` | `ResetForm` يستدعي `ResetEntryState()` |
| `ISS-067` | `frmPOS` | Minor | `Closed` | ثابت `CustomerRequiredMessage` |
| `ISS-068` | `frmPOS` | Minor | `Deferred` | `_isBusy` لا يحرس `FormClosing` — دَين سابق موثَّق للعلم |
| `ISS-069` | `frmAddUpdateSalesInvoice` | Minor | `Deferred` | باركود غير مُحلَّل يبقى بعد الحفظ (اختياري: تفريغ) |

> **مؤجَّل:** `ISS-068` · `ISS-069`.

## جولات المراجعة
- **الجولة 1 — `code-reviewer`:** FAIL — 0 Blocker · 1 Major · 6 Minor (الأمن مُشغَّل: 0/0/2m).
- **جولة إصلاح (3 ملفات):** حارس `chkCashCustomer` المزدوج (معالج + `Enabled` في `UpdateButtonState`) + حارس `PaymentEntryHelper.HasRealCustomer` في `ValidateBeforeSave` · تحديث شريط المعلومات (`UpdateInvoiceInfoLabel`) وتوحيد مصدر `btnPickCustomer.Enabled` · حارس توصيل/تسجيل في `UnsavedChangesHelper` + بصمة الإدخال النصف مكتمل + `ResetEntryState` من `ResetForm` + ثابت `CustomerRequiredMessage`.
- **إعادة مراجعة تفاضلية — `code-reviewer`:** PASS — 0 Blocker · 0 Major · 2 Minor (الأمن 0/0/0).
- **إغلاق الـMinorين:** `ResetEntryState` + `CustomerRequiredMessage` (`ISS-066`/`ISS-067`).

## البناء والاختبارات
- `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s)**.
- `dotnet test --no-build` ⇒ **110/110** (لا اختبارات آلية جديدة في هذه المهمة).
- اختبار المالك: ✅ معتمد (2026-12-27 — «هل انتهينا؟ هل نرفع الآن؟ نعم نعم»)

## بوابة الإغلاق
- [x] بناء `0 Error(s)`
- [x] اختبارات آلية `110/110`
- [x] `code-reviewer` `PASS` — 0 Blocker · 0 Major (2 Minor أُغلقا)
- [x] اختبار المالك اليدوي (2026-12-27 — ✅ إقرار المالك بالإنهاء والرفع)
- إقرار المالك: «هل انتهينا؟ هل نرفع الآن؟ نعم نعم» (2026-12-27) — رفع عادي

## خارج النطاق / للعلم
- شبكة سطور `frmSalesInvoiceSelection` ما زالت تعرض «رقم السطر» — تُحدَّث عند أول مساس بها.
- باقي شاشات المستندات (رصيد افتتاحي · تسوية · جرد · تحويل مخزني · سندات) لم تُزوَّد بحارس `FormClosing` بعد — تُطلب على دفعات إن رغب المالك.
- `frmPOS` expiry/تقريب (`ISS-054`/`ISS-055` من G6) — مؤجَّل كما هو.
- حالة git: كومِت حفظ محلي `2d1cbe2` لـ G6 + تعديلات G6-FU1 في شجرة العمل (غير مرفوعة) + تعديلات مالك يدوية معزولة لا تُرفع مع المهمة.

> **ملاحظة مؤرخة — تحديث GX-IDENTITY (2026-12-27):** خيار «عميل نقدي» صار يحمل المعرّف الحقيقي 1 (لا 0) ويظهر في حقل الرقم بجواره · قائمتا المخزن/الصندوق تعرضان «الاسم (الرقم) — افتراضي» — التفاصيل في `docs/QUALITY/MODULES/GX-IDENTITY/SLICE-CARD.md` (`RULE-N264`).
