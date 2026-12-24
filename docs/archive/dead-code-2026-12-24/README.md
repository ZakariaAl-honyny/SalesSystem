# حزمة `dead-code-2026-12-24` — أرشفة شاشتَي مدفوعات الموردين القديمتين قبل إزالتهما من المشروع

- **التاريخ:** 2026-12-24
- **الموظف المنفّذ:** `EMP-007` — أمين الأرشيف والتوثيق (Archive & Documentation Officer).
- **السبب:** قرار المالك 2026-12-24 — اعتماد الشاشة المدمجة الجديدة `frmCRUDSupplierPaymentsMaster` واستبدالها بالقديمتين: شاشة القائمة `frmListSupplierPayments` وحوار سند الصرف `frmSupplierPaymentDialog`؛ فتُؤرشف الشاشتان بملفاتهما الستة **قبل** إزالتهما من المشروع (الأرشفة تسبق الإزالة — لا حذف من EMP-007).
- **الحالة وقت الأرشفة:** نسخ أرشيفية كاملة المحتوى (6 ملفات) — **لم يُحذف أي ملف من EMP-007 ولم يُعدَّل أي أصل**؛ إزالة المصدر من `SalesSystem/**` يقوم بها المتخصص المنفّذ (`implementation specialist`) **بعد** انتهاء الأرشفة.
- **مساحة الاسم في النسخ الأصلية:** `SalesSystem.Desktop.Screens.Payments.Forms` (لا تُغيَّر في النسخ الأرشيفية — تُحفظ كما هي).

## 1. المحتوى (6 ملفات)

| # | الملف | مسار الأصل (تحت `SalesSystem/`) | مسار النسخة (تحت `docs/archive/dead-code-2026-12-24/`) |
|---|---|---|---|
| 1 | `frmListSupplierPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.cs` |
| 2 | `frmListSupplierPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.Designer.cs` |
| 3 | `frmListSupplierPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmListSupplierPayments.resx` |
| 4 | `frmSupplierPaymentDialog.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.cs` |
| 5 | `frmSupplierPaymentDialog.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.Designer.cs` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.Designer.cs` |
| 6 | `frmSupplierPaymentDialog.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.resx` | `SalesSystem.Desktop/Screens/Payments/Forms/frmSupplierPaymentDialog.resx` |

- **الشاشتان المؤرشفتان:** `frmListSupplierPayments` (قائمة «المدفوعات للموردين» — 3 ملفات) · `frmSupplierPaymentDialog` (حوار «سند صرف مورد» — 3 ملفات).
- **البديل المعتمد:** `frmCRUDSupplierPaymentsMaster` (الشاشة المدمجة الجديدة في `SalesSystem.Desktop/Screens/Payments/Forms/` — اعتماد المالك 2026-12-24).
- **لا تغيير في الكود:** نُسخ المحتوى حرفياً كما هو (UTF-8) بلا أي تعديل على أي سطر.

## 2. الفهرس والقيد

- **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` — قسم «2026-12-24 — حزمة `dead-code-2026-12-24`» (أعلى الملف — 6 صفوف).
- **قيد `CHANGELOG`:** `docs/CHANGELOG.md` — 2026-12-24 — «أرشفة شاشتَي مدفوعات الموردين القديمتين `frmListSupplierPayments` و`frmSupplierPaymentDialog` (6 ملفات) قبل إزالتهما من المشروع — قرار المالك: استبدالهما بالشاشة المدمجة `frmCRUDSupplierPaymentsMaster`».
- **قراءة الحزمة:** `docs/archive/README.md` §8 (حزم الأرشيف).
- **الحالة:** أرشفة مسبقة فقط — الأصول الستة لا تزال في مكانها تحت `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/` وقت إنشاء الحزمة؛ إزالتها من `SalesSystem/**` مسؤولية المتخصص المنفّذ بعد الأرشفة.

## 3. القواعد

- لا تُعدَّل النسخ الأرشيفية لاحقاً؛ أي تحديث يُنشأ بنسخة جديدة بتاريخ جديد وسبب جديد مع الإشارة إلى هذه.
- الحذف ممنوع على EMP-007 — الأرشفة هي البديل الوحيد.
- الأصل لا يُمسّ من EMP-007 (لا تعديل ولا حذف) — الإزالة من المجلد النشط تتم بواسطة المتخصص المنفّذ.
