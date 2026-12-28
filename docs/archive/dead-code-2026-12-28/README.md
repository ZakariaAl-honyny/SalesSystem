# حزمة `dead-code-2026-12-28` — أرشفة الشاشات القديمة الثلاث بالاستبدال بالشاشة العامة الموحّدة `frmCashDocumentsMaster`

- **التاريخ:** 2026-12-28
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق (Archive & Documentation Officer).
- **السبب:** قرار المالك 2026-12-28 — استُبدلت الشاشات القديمة الثلاث (`frmCRUDCustomerReceiptsMaster` · `frmCRUDSupplierPaymentsMaster` · `frmCRUDCExpensesMaster`) بالشاشة العامة الموحّدة `frmCashDocumentsMaster` في `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/` (`TASK-084` Stage B) — نصّ المالك: «أرشف الشاشات القديمة واحذف ملفاتها من المشروع وأرشفها» (أرشفة بلا حذف نهائي للسجل — `RULE-N202`/`RULE-N004`).
- **الطريقة:** **`git mv`** — نقل يحفظ تاريخ Git لكل ملف (بلا حذف نهائي للسجل) من `SalesSystem/SalesSystem.Desktop/Screens/...` إلى هذه الحزمة؛ لا نسخ يدوي ولا إعادة كتابة محتوى — الملفات التسعة منقولة كما هي.
- **الحالة وقت الأرشفة:** النقل مكتمل والملفات التسعة داخل الحزمة — **والنسخ الأرشيفية هي المرجع الوحيد** للشاشات الثلاث بعد إزالتها من المشروع.
- **حالة المراجع البرمجية:** أُزيلت كل المراجع البرمجية للشاشات الثلاث **قبل** النقل (`Program.cs` DI · `frmMain.cs` الدرع القديم · `frmListCashBoxTransactions.cs`) — لا مراجع متبقية في `SalesSystem/**` (تحقّق EMP-007 بالقراءة فقط: البحث عن أسماء الشاشات الثلاث تحت `SalesSystem/**` = **0** نتيجة · البحث عن `frmCashDocumentsMaster` = **23** نتيجة تشمل `Program.cs:325` و`frmMain.cs:321-327` و`frmListCashBoxTransactions.cs:882-888`).
- **مساحة الاسم في النسخ الأصلية:** `SalesSystem.Desktop.Screens.<Module>.Forms` — تُحفظ كما هي في النسخ الأرشيفية ولا تُعدَّل.

## 1. المحتوى (9 ملفات — 3 شاشات × `.cs` + `.Designer.cs` + `.resx`)

| # | الشاشة | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-28/`) |
|---|---|---|---|---|
| 1 | `frmCRUDCustomerReceiptsMaster` | `frmCRUDCustomerReceiptsMaster.cs` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` |
| 2 | `frmCRUDCustomerReceiptsMaster` | `frmCRUDCustomerReceiptsMaster.Designer.cs` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.Designer.cs` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.Designer.cs` |
| 3 | `frmCRUDCustomerReceiptsMaster` | `frmCRUDCustomerReceiptsMaster.resx` | `SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.resx` | `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.resx` |
| 4 | `frmCRUDSupplierPaymentsMaster` | `frmCRUDSupplierPaymentsMaster.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` |
| 5 | `frmCRUDSupplierPaymentsMaster` | `frmCRUDSupplierPaymentsMaster.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.Designer.cs` |
| 6 | `frmCRUDSupplierPaymentsMaster` | `frmCRUDSupplierPaymentsMaster.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.resx` | `Payments/Forms/frmCRUDSupplierPaymentsMaster.resx` |
| 7 | `frmCRUDCExpensesMaster` | `frmCRUDCExpensesMaster.cs` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.cs` | `Expenses/Forms/frmCRUDCExpensesMaster.cs` |
| 8 | `frmCRUDCExpensesMaster` | `frmCRUDCExpensesMaster.Designer.cs` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.Designer.cs` | `Expenses/Forms/frmCRUDCExpensesMaster.Designer.cs` |
| 9 | `frmCRUDCExpensesMaster` | `frmCRUDCExpensesMaster.resx` | `SalesSystem.Desktop/Screens/Expenses/Forms/frmCRUDCExpensesMaster.resx` | `Expenses/Forms/frmCRUDCExpensesMaster.resx` |

- **الشاشات الثلاث المؤرشفة:** `frmCRUDCustomerReceiptsMaster` (سندات القبض — 3 ملفات) · `frmCRUDSupplierPaymentsMaster` (سندات صرف الموردين — 3 ملفات) · `frmCRUDCExpensesMaster` (المصروفات — 3 ملفات).
- **ملاحظة المسار:** خلافاً للحزم السابقة (التي كان مسار النسخة فيها يحاكي `SalesSystem.Desktop/...`)، مسار النسخة هنا `docs/archive/dead-code-2026-12-28/<Module>/Forms/<الملف>` — نتيجة النقل المباشر بـ`git mv` من `SalesSystem/SalesSystem.Desktop/Screens/<Module>/Forms/`.

## 2. البديل المعتمد

- **`frmCashDocumentsMaster`** — الشاشة العامة الموحّدة للسندات النقدية في `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/` (`frmCashDocumentsMaster.cs` · `.Designer.cs` · `.resx`) — أعتمدها المالك ودخلت Stage B ضمن `TASK-084` (قرار المالك 2026-12-28).
- **تغطيتها للشاشات الثلاث:** تركيب «عميل + قبض» = بديل `frmCRUDCustomerReceiptsMaster` · تركيب «مورد + صرف» = بديل `frmCRUDSupplierPaymentsMaster` · تركيب «صندوق + صرف» (كان يُسمّى «مصروف») = بديل `frmCRUDCExpensesMaster` (انظر `docs/product/REQ-cash-documents-master.md` — البند 4 والبند R-11-11).
- **المراجع الجديدة:** `Program.cs:325` (`services.AddTransient<frmCashDocumentsMaster>()`) · `frmMain.cs:321-327` (فتح الشاشة العامة بالتركيبة المطلوبة) · `frmListCashBoxTransactions.cs:882-888` (فتح الشاشة العامة على السند المحدد).
- **الخدمات القائمة لم تُمسّ:** الأرشيف يخصّ **الشاشات** فقط؛ عقود الخدمات (سندات القبض · صرف الموردين · المصروفات · الـMock) باقية في المشروع وتستهلكها الشاشة العامة.

## 3. طريقة الرجوع (Rollback)

إن لزم التراجع بقرار من المالك (`RULE-N232`/`RULE-N244`):

1. **إعادة الملفات بـ`git mv` عكسي:** من `docs/archive/dead-code-2026-12-28/<Module>/Forms/<الملف>` إلى `SalesSystem/SalesSystem.Desktop/Screens/<Module>/Forms/<الملف>` للملفات التسعة (جدول §1).
2. **إعادة تسجيل DI/القائمة** من كومِت الأرشفة (الكومِت الذي أزال المراجع البرمجية): إعادة سطر `frmCRUDCustomerReceiptsMaster` / `frmCRUDSupplierPaymentsMaster` / `frmCRUDCExpensesMaster` في `Program.cs` DI، وإعادة بندَي القائمة في `frmMain.cs` والدرع القديم في `frmListCashBoxTransactions.cs` — إما بـ`git revert` للكومِت المحدد أو بإعادة إدخال الأسطر يدوياً من فرق الكومِت.
3. **بلا `reset`/`--force`/`clean`:** ممنوع أي أمر Git مدمّر — التراجع بـ`git revert` أو `git mv` مع كومِت جديد، وبأمر المالك فقط (`RULE-N233`).
4. **بعد الرجوع:** بناء `dotnet build .\SalesSystem.slnx` بـ`0 Errors` من مجلد `SalesSystem` بالمسار الرسمي + إزالة/تعديل أي استدعاء جديد لـ`frmCashDocumentsMaster` يقع في تعارض.

> ملاحظة: الرجوع **قرار مالك** — لا يُنفَّذ تلقائياً، ولا يقوم به EMP-007 (بلا shell ولا git).

## 4. ملاحظة الملف المعدَّل

- **`CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs`** في الأرشيف يحمل تعديلاً سابقاً **غير مودَع** (إصلاح احتساب المتاح للفاتورة — `TASK-086` §16) — **نُقل سليماً كما هو** بـ`git mv` (السطران 735–736 في النسخة المؤرشفة يحملان أثر التعديل: «التخصيصات المرحّلة تُخصم أصلاً من "المتبقي الفعّال" القادم من قراءة الفاتورة (TASK-086 §16) فلا تُحسب مرتين في "المتاح" للفاتورة في القائمة»).
- **الأثر:** هذا التعديل محفوظ في الأرشيف بالكامل ولم يُفقد بالنقل؛ وبقية الملفات التسعة منقولة بلا تعديل محتوى.

## 5. الفهرس والقيد

- **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` — قسم «2026-12-28 — حزمة `dead-code-2026-12-28`» (أعلى الملف — 9 صفوف) + **الفهرس العكسي** (ملف → الحزمة).
- **قيد `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-28 — «أرشفة الشاشات القديمة الثلاث وأرشفتها بالاستبدال بالشاشة العامة الموحّدة `frmCashDocumentsMaster` (9 ملفات — `git mv` — TASK-084 Stage B)».
- **قراءة الحزمة:** `docs/archive/README.md` §8 (حزم الأرشيف).

## 6. القواعد

- لا تُعدَّل النسخ الأرشيفية لاحقاً؛ أي تحديث يُنشأ بنسخة جديدة بتاريخ جديد وسبب جديد مع الإشارة إلى هذه.
- الحذف ممنوع على EMP-007 — الأرشفة هي البديل الوحيد (`RULE-N004`/`RULE-N202`).
- نقل الملفات تمّ بـ`git mv` بأمر المالك (يحفظ تاريخ Git) — وليس حذفاً نهائياً للسجل.
- لا كتابة خارج `docs/archive/**` و`docs/CHANGELOG.md` من EMP-007 — ولا مسّ بكود التطبيق.
