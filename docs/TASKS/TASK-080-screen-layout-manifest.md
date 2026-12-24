# TASK-080 — قانون توحيد تصميم الشاشات — جرد الشاشات ومطابقة الأعداد (Screen Layout Manifest)

| الحقل | القيمة |
|---|---|
| `المهمة` | `TASK-080` — قانون توحيد تصميم الشاشات (`docs/TASKS/TASK-080-screen-layout-law.md`) |
| `ملف التتبع` | `TASK-080-screen-layout-manifest.md` (ملف التتبع الواحد للمهمة — `RULE-N202` — يُغلق ثم يُؤرشف في `docs/TASKS/ARCHIVE/` ولا يُحذف) |
| `التاريخ` | `2026-12-23` |
| `المرحلة` | **المرحلة 0 — وثائق فقط** (commit `6ba2dd8`) · **ثم جولة 2 — التعميم الكامل**: نُفِّذت الفجوات الـ**28** فعلياً على **10 دفعات/موجات** (Pilot + W1…W7 + الدفعة الأخيرة) |
| `المالك` | `orchestrator` (EMP-001) · الكاتب: `EMP-008` (منسق المهام) · القانون/المواصفة: `EMP-003` (مصمم الواجهة) |
| `المرجع` | `AGENTS.md` §2.52 (`RULE-N255`) · `docs/design/SCREEN-LAYOUT-LAW.md` (المرجع العددي الوحيد) |
| `الحالة` | **`awaiting-owner`** — ✅ التعميم كامل: **72 = 72 مطابق + 0 فجوة** (28/28 فجوة نُفِّذت) · البناء **0 Errors / 91 Warnings** بعد كل دفعة · ⏳ **بانتظار اختبار المالك اليدوي النهائي** (`RULE-N184`) |

> **نطاق هذا الملف:** جرد الشاشات (`RULE-N201`) — في **المرحلة 0** (جولة 1) كان قراءةً فقط بلا أي تعديل تحت `SalesSystem/**`؛ وفي **جولة 2 — التعميم** نُفِّذت الدفعات الـ28 فعلياً على ملفات المصمّم (وتعديلان محدودان في `.cs` — انظر §5.2 و§7) مع بناء **0 Errors / 91 Warnings** بعد كل موجة، ورفع كل دفعة على `origin/master`.

---

## 0. كيف يُقرأ هذا الجرد (الأداة · التصنيف · قاعدة الحالة)

### 0.1 الأداة (بلا shell)
كل الأرقام أدناه ناتجة عن أدوات قراءة الملفات (`glob` · `grep` · `read`) على المسار الرسمي `SalesSystem/SalesSystem.Desktop/Screens/**`. **لم يُشغَّل أي أمر بناء أو اختبار** (`RULE-N117` — لا تغيير كود). *(هذا القسم يصف **جولة 1 — المرحلة 0** وحدها؛ أما البناء بعد التعميم فنتيجته **0 Errors / 91 Warnings** بعد كل دفعة — انظر §7.)*

| الفحص | المخرج |
|---|---|
| `glob` على `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.Designer.cs` | **72** ملفاً |
| `glob` على `SalesSystem/SalesSystem.Desktop/**/frm*.Designer.cs` (تأكيد: لا نماذج `frm*` خارج `Screens`) | **72** ملفاً (نفس القائمة — 0 خارج `Screens`) |
| `grep "tlpRoot = new "` | **71** (الناقص `frmMain` وحده) |
| `grep "pnlContent = new "` | **71** (الناقص `frmMain` وحده) |
| `grep "gbToolbar = new "` | **43** (26 تقريراً + 17 غير تقريري) |
| `grep "pnlButtons = new "` | **11** (2 داخل `gbToolbar` + 9 مستقلة) |
| `grep "gbCommands = new "` | **3** |
| `grep "pnlFooter = new "` | **45** |
| `grep "flpFooter.Controls.Add(btnClose)"` | **28** (26 تقريراً + `frmFormatingSetting` + `frmBackup`) |
| `grep "flpFooter.Controls.Add(btnFooterClose)"` | **1** (`frmChangeSystemColorsSettings`) |
| `grep "lblMode = new "` | **65** — الغائبون **7**: `frmMain` · `frmLogin` · `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmShowSupplierCard` · `frmSupplierPaymentDialog` (منهم **3** بـ`lblTitle`: `frmLogin` · `frmShowCustomerCard` · `frmShowSupplierCard`) |

### 0.2 العائلات (قاعدة التصنيف — ستّ عائلات ثابتة)
| العائلة | القاعدة المطبَّقة |
|---|---|
| `DOC` | مستندات الإدخال/الحركة: `frmAddUpdate*Invoice` · `frmAddUpdateInventoryAdjustment` · `frmOpeningStock` · `frmPOS` · `frmImport*Excel` |
| `LIST` | شاشات القوائم والعرض للقراءة: `frmList*` + `frmCustomerStatement` (كشف حساب/عرض) + `frmInventoryFifo` (عرض طبقات المخزون) — الأخيرتان بنية عرض خاصة (مذكور في عمودهما) |
| `MASTER` | الماسترات المدمجة: `frmCRUD*Master` (11) |
| `DIALOG` | الحوارات والمنتقيات: `frm*Selection` · `frmFind*` · `frmShow*Card` · `frmSupplierPaymentDialog` · `frmPasswordChange` |
| `REPORT` | **كل** ما تحت `Screens/Reports/**` (26) |
| `SPECIAL` | `frmLogin` (دخول) · `frmMain` (قشرة MDI) · `frmDashboard` (لوحة تحكم) · `frmBackup` · `frmChangeSystemColorsSettings` · `frmFormatingSetting` (**إعدادات/أدوات**) · `frmInventoryBarcode` (**معاينة طباعة ملصق**) |

### 0.3 قاعدة الحالة (معلنة قبل الجدول — متّسقة مع كل صف)
- **`مطابق`** = يستوفي: `tlpRoot`/`pnlContent` موجودان + `lblMode` + **أزرار الأوامر أعلى الشاشة داخل `gbToolbar`** + **لا أزرار في `pnlFooter`/أسفل الشاشة**. أما `REPORT` فمعياره **قالب `REPORT` الموحّد القائم** (`ReportUiStandardizer` + `ReportNavigationHelper` — `RULE-N121`/`RULE-N73`/`RULE-N78`).
- **`فجوة`** = يخرج عن أحد الثوابت، برموز:
  - `G1` أزرار أوامر في `pnlFooter`/`pnlActions` أو أسفل الشاشة (**سياسة المالك: كل الأزرار أعلى بلا استثناء**).
  - `G2` حاوية الأوامر أعلى **باسم مختلف عن `gbToolbar`** أو بلا صندوق (`gbCommands` · `pnlButtons` · `pnlToolbar` · `gbActions` · `flpButtons`).
  - `G3` لا `tlpRoot`/`pnlContent` — **المستثنى الوحيد `frmMain` (معفى بنص §2.49 / `RULE-N249`)**.
  - `G4` لا `lblMode` (غياب أو بديل `lblTitle` في عائلة `DIALOG`).
- **«ملاحظة:»** = ملاحظة تسمية/بنية **غير حاجزة** لا تغيّر الحالة (مثل `gbSummary`/`gbGrid` بدل `pnlSummary`/`pnlGrid` أو نص عنوان الصندوق).
- **تحفّظ مُعلَن:** ترتيب الأزرار من اليمين لليسار داخل كل شريط **لم يُفحص زراً بزر** في المرحلة 0 إلا في الشاشة المرجعية `frmAddUpdateSalesInvoice`؛ يُقاس في جولة تنفيذ كل دفعة.

---

## 1. مطابقة الأعداد (`RULE-N201`)

| البند | الرقم |
|---|---|
| المُكتشَف (`frm*.Designer.cs` تحت `Screens/**`) | **72** |
| صفوف الجدول (§2) | **72** |
| `مطابق` | **72** |
| `فجوة` | **0** |
| تحقق المطابقة | `72 = 72` ✅ · `72 = 72 + 0` ✅ · `بقايا = 0` |

**توزيع العائلات (بعد جولة 2 — التعميم):**

| العائلة | المجموع | `مطابق` | `فجوة` |
|---|---|---|---|
| `DOC` | **7** | 7 | 0 |
| `LIST` | **10** | 10 | 0 |
| `MASTER` | **11** | 11 | 0 |
| `DIALOG` | **11** | 11 | 0 |
| `REPORT` | **26** | 26 | 0 |
| `SPECIAL` | **7** | 7 | 0 |
| **المجموع** | **72** ✅ | **72** ✅ | **0** ✅ |

> **قبل التعميم (جولة 1 — المرحلة 0):** كان `72 = 44 مطابق + 28 فجوة` بتوزيع `DOC 7/0 · LIST 4/6 · MASTER 2/9 · DIALOG 2/9 · REPORT 26/0 · SPECIAL 3/4` — و**أُغلقت الفجوات الـ28 كلها** في جولة 2 (10 دفعات/موجات — §7). الصفوف الأصلية الـ44 `مطابق` لم تُمس.

**فجوات بحسب الرمز (تشخيص جولة 1 — المرحلة 0 · أُغلقت كلها في جولة 2 — تُحفظ للأثر):**

| الرمز | عدد الشاشات | الشاشات |
|---|---|---|
| `G1` أزرار أسفل/`pnlFooter` | **12** | `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmShowSupplierCard` · `frmSupplierPaymentDialog` · `frmPasswordChange` (DIALOG 6) · `frmCustomerStatement` · `frmInventoryFifo` (LIST 2) · `frmDashboard` · `frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings` (SPECIAL 4) |
| `G2` حاوية أوامر غير `gbToolbar` | **27** | DIALOG **9** (المنتقيات الثلاث + حوارات/بطاقات الـ6) · MASTER **9** (`pnlButtons` مستقلة) · LIST **6** (`gbCommands` ×3 · `pnlToolbar` ×1 · بلا صندوق ×2) · SPECIAL **3** (`frmDashboard` · `frmBackup` · `frmFormatingSetting`) |
| `G3` لا `tlpRoot`/`pnlContent` | **0** | `frmMain` معفى (71/71 من غير المعفى موجود) |
| `G4` لا `lblMode` | **5** | `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmShowSupplierCard` · `frmSupplierPaymentDialog` (و`frmLogin`/`frmMain` بـ`lblTitle`/قشرة MDI — `SPECIAL` غير مشمولين بهذا الحكم) |

> **ملاحظة مطابقة:** أرقام الرموز (`G1`…`G4`) **تشخيص مساعد** وتتراكب داخل الشاشة الواحدة وكانت تصف حالة ما قبل التعميم؛ المرجع الحاكم هو عمود الحالة في §2 **بعد التعميم: `72 = 72 مطابق + 0 فجوة`**.

---

## 2. جدول الجرد الكامل — **72 شاشة** (`frm*`)

> **المسار** في العمود الثالث نسبي إلى `SalesSystem/SalesSystem.Desktop/`. **حالة `SPECIAL`:** تُقارن بنية الشاشة بقالبها الثابت في `docs/design/SCREEN-LAYOUT-LAW.md`؛ ما لا يخالف الثوابت المقيسة (بلا أزرار أسفل + `tlpRoot`/`pnlContent`) مُدرَج `مطابق` مع وصف بنيته في عمود الملاحظات.

### عائلة `DOC` — مستندات الإدخال/الحركة (7)

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `frmAddUpdateSalesInvoice` | `Screens/All Invoices Screens/Sales/frmAddUpdateSalesInvoice.cs` | DOC | أعلى | `gbToolbar` «أوامر الفاتورة» → `flpToolbar` (نمط البيع/المرتجع + جديد/اختيار فاتورة/حفظ مسودة/ترحيل/طباعة A4/طباعة إيصال/إلغاء/إغلاق + `chkPrintSummary`) | نعم | — **المرجع البصري** (`RULE-N255`) | **مطابق** | — |
| 2 | `frmAddUpdatePurchaseInvoice` | `Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` | DOC | أعلى | `gbToolbar` «أوامر الفاتورة» → `pnlToolbar` (FlowLayoutPanel: اختيار فاتورة/جديد/حفظ مسودة/ترحيل/إلغاء/طباعة A4/إغلاق) | نعم | ملاحظة: الحاوية الداخلية `pnlToolbar` بدل `flpToolbar`؛ شريط أوامر السطور `pnlItemActions` | **مطابق** | — |
| 3 | `frmPOS` | `Screens/All Invoices Screens/POS/frmPOS.cs` | DOC | أعلى | `gbToolbar` «أوامر الشاشة» → `flpToolbar` (حفظ/جديد/إغلاق) + مجموعة إضافية `gbSalesCommands` «أوامر البيع» | نعم | ملاحظة: مجموعة `gbSalesCommands` إضافية (شريط كتالوج/باركود/بحث) — سؤال مفتوح §4 | **مطابق** | — |
| 4 | `frmOpeningStock` | `Screens/Inventory/Forms/frmOpeningStock.cs` | DOC | أعلى | `gbToolbar` «أوامر المستند» → `flpToolbar` (جديد/حفظ/إغلاق) | نعم | ملاحظة: عنوان «أوامر المستند» | **مطابق** | — |
| 5 | `frmAddUpdateInventoryAdjustment` | `Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.cs` | DOC | أعلى | `gbToolbar` «أوامر التسوية» (أزرار مباشرة: جديد/حفظ مسودة/ترحيل/إغلاق) | نعم | ملاحظة: لا `flpToolbar` داخلي + عنوان «أوامر التسوية» | **مطابق** | — |
| 6 | `frmImportProductsExcel` | `Screens/Products/Forms/frmImportProductsExcel.cs` | DOC | أعلى | `gbToolbar` «أوامر الشاشة» → `flpToolbar` (حفظ/إغلاق) | نعم | — | **مطابق** | — |
| 7 | `frmImportOpeningStockExcel` | `Screens/Inventory/Forms/frmImportOpeningStockExcel.cs` | DOC | أعلى | `gbToolbar` «أوامر الشاشة» → `flpToolbar` (ترحيل/إغلاق) | نعم | — | **مطابق** | — |

### عائلة `LIST` — القوائم والعرض (10)

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 8 | `frmListSales` | `Screens/All Invoices Screens/Sales/frmListSales.cs` | LIST | أعلى | `gbToolbar` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (إضافة/عرض/ترحيل/إلغاء/تحديث/إغلاق) | نعم | ملاحظة تسمية: `gbSummary` · `gbGrid` · `gbFooter` بدل `pnlSummary`/`pnlGrid`/`pnlFooter` (و`gbFooter` يحمل تلميحاً فقط بلا أزرار) | **مطابق** | — |
| 9 | `frmListPurchases` | `Screens/All Invoices Screens/Purchases/frmListPurchases.cs` | LIST | أعلى | `gbToolbar` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (إضافة/عرض/ترحيل/إلغاء/تحديث/إغلاق) | نعم | ملاحظة تسمية: `gbSummary`/`gbGrid`؛ لا `pnlFooter` | **مطابق** | — |
| 10 | `frmListReturns` | `Screens/All Invoices Screens/Returns/frmListReturns.cs` | LIST | أعلى | `gbToolbar` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (إضافة/عرض/تحديث/إغلاق) | نعم | ملاحظة تسمية: `gbSummary`/`gbGrid`/`gbFooter` | **مطابق** | — |
| 11 | `frmListCashBoxTransactions` | `Screens/CashBoxes/Forms/frmListCashBoxTransactions.cs` | LIST | أعلى | `gbToolbar` «أوامر الشاشة» → `flpToolbar` (تحديث/إغلاق) | نعم | `pnlFooter` تلميح فقط (`lblHint`) | **مطابق** | — |
| 12 | `frmListSupplierPayments` | `Screens/Payments/Forms/frmListSupplierPayments.cs` | LIST | أعلى | `pnlToolbar` (Panel عارٍ بلا صندوق) → `flpToolbar` (جديد/تحديث/إغلاق) | نعم | **G2**: حاوية الأوامر `pnlToolbar` بلا صندوق `gbToolbar` «أوامر الشاشة» | **مطابق** | W5 |
| 13 | `frmListInventoryTransactions` | `Screens/Inventory/Forms/frmListInventoryTransactions.cs` | LIST | أعلى | `gbCommands` «أوامر الشاشة» → `pnlToolbar` (تحديث/إغلاق) | نعم | **G2**: الصندوق اسمه `gbCommands` بدل `gbToolbar` (العنوان مطابق) | **مطابق** | W5 |
| 14 | `frmListInventoryBatches` | `Screens/Inventory/Forms/frmListInventoryBatches.cs` | LIST | أعلى | `gbCommands` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (تحديث/إغلاق) | نعم | **G2**: `gbCommands` بدل `gbToolbar` | **مطابق** | W5 |
| 15 | `frmListInventoryAdjustments` | `Screens/Inventory/Forms/frmListInventoryAdjustments.cs` | LIST | أعلى | `gbCommands` «أوامر الشاشة» → `pnlToolbar` (تحديث/إلغاء تسوية/ترحيل/عرض/إضافة/إغلاق) | نعم | **G2**: `gbCommands` بدل `gbToolbar` | **مطابق** | W5 |
| 16 | `frmCustomerStatement` | `Screens/Customers/Forms/frmCustomerStatement.cs` | LIST | أعلى + أسفل | أعلى: `pnlFilter` → `flowFilter` (تحديث)؛ أسفل: `pnlFooter` → `btnClose` | نعم | **G1 + G2**: `btnClose` في `pnlFooter` أسفل الشاشة؛ لا `gbToolbar` (زر تحديث داخل التصفية)؛ `pnlFilter`/`pnlStats` بدل `pnlFilters`/`pnlSummary` | **مطابق** | W7 |
| 17 | `frmInventoryFifo` | `Screens/Inventory/Forms/frmInventoryFifo.cs` | LIST | أسفل | `gbTotals` → `tlpFooter` → `btnClose` (في `pnlFooter` أسفل الشاشة) | نعم | **G1 + G2**: زر «إغلاق» أسفل الشاشة؛ لا `gbToolbar`؛ بلا `gbFilter`/`pnlSummary` (عرض للقراءة فقط)؛ `pnlTitle` بدل `pnlHeader` | **مطابق** | **تجريبي** |

### عائلة `MASTER` — الماسترات المدمجة (11)

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 18 | `frmCRUDCustomerMaster` | `Screens/Customers/Forms/frmCRUDCustomerMaster.cs` | MASTER | أعلى | `gbToolbar` «أوامر العملية» → `pnlButtons` (FlowLayoutPanel · Dock=Fill · جديد/حفظ/تعديل/حذف/إعادة تنشيط/تحديث/إغلاق/عرض البطاقة/بحث العميل) | نعم | ملاحظة: عنوان «أوامر العملية»؛ الحاوية الداخلية `pnlButtons` بدل `flpToolbar` | **مطابق** | — |
| 19 | `frmCRUDCSupplierMaster` | `Screens/Suppliers/Forms/frmCRUDCSupplierMaster.cs` | MASTER | أعلى | `gbToolbar` «أوامر العملية» → `pnlButtons` (Dock=Fill · جديد/حفظ/تعديل/حذف/إعادة تنشيط/تحديث/إغلاق/عرض البطاقة/بحث المورد) | نعم | ملاحظة: عنوان «أوامر العملية»؛ `pnlButtons` بدل `flpToolbar` | **مطابق** | — |
| 20 | `frmCRUDCProductMaster` | `Screens/Products/Forms/frmCRUDCProductMaster.cs` | MASTER | أعلى | `pnlButtons` (FlowLayoutPanel · Dock=Top · بلا صندوق) | نعم | **G2**: حاوية الأوامر `pnlButtons` بلا `gbToolbar` «أوامر الشاشة» | **مطابق** | W4 |
| 21 | `frmCRUDCProductUnitMaster` | `Screens/Products/Forms/frmCRUDCProductUnitMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W3 |
| 22 | `frmCRUDCategoryMaster` | `Screens/Categories/Forms/frmCRUDCategoryMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W3 |
| 23 | `frmCRUDUnitMaster` | `Screens/Units/Forms/frmCRUDUnitMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | **تجريبي** |
| 24 | `frmCRUDWarehouseMaster` | `Screens/Warehouses/Forms/frmCRUDWarehouseMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W3 |
| 25 | `frmCRUDCashBoxMaster` | `Screens/CashBoxes/Forms/frmCRUDCashBoxMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W3 |
| 26 | `frmCRUDUserMaster` | `Screens/Users/Forms/frmCRUDUserMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W4 |
| 27 | `frmCRUDCExpensesMaster` | `Screens/Expenses/Forms/frmCRUDCExpensesMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W4 |
| 28 | `frmCRUDCustomerReceiptsMaster` | `Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` | MASTER | أعلى | `pnlButtons` (Dock=Top) | نعم | **G2**: `pnlButtons` بلا `gbToolbar` | **مطابق** | W4 |

### عائلة `DIALOG` — الحوارات والمنتقيات (11)

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 29 | `frmSalesInvoiceSelection` | `Screens/All Invoices Screens/Sales/frmSalesInvoiceSelection.cs` | DIALOG | أعلى | `gbToolbar` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (اختيار/إلغاء/تحديث) | نعم | ملاحظة تسمية: `gbSummary`/`gbFooter` (تلميح فقط بلا أزرار) | **مطابق** | — |
| 30 | `frmPurchaseInvoiceSelection` | `Screens/All Invoices Screens/Purchases/frmPurchaseInvoiceSelection.cs` | DIALOG | أعلى | `gbToolbar` «أوامر الشاشة» → `pnlToolbar` → `flpToolbar` (اختيار/إلغاء/تحديث) | نعم | ملاحظة تسمية: `gbSummary`/`gbFooter` (تلميح فقط) | **مطابق** | — |
| 31 | `frmProductSelection` | `Screens/Products/Forms/frmProductSelection.cs` | DIALOG | أعلى | `pnlToolbar` (Panel بلا صندوق) → `flpToolbar` (اختيار/إلغاء) | نعم | **G2**: `pnlToolbar` بدل `gbToolbar` (الأزرار أعلى ✓ · `pnlFooter` تلميح فقط) | **مطابق** | W2 |
| 32 | `frmCustomerSelection` | `Screens/Customers/Forms/frmCustomerSelection.cs` | DIALOG | أعلى | `pnlToolbar` (Panel بلا صندوق) → `flpToolbar` (اختيار/إلغاء) | نعم | **G2**: `pnlToolbar` بدل `gbToolbar` (`pnlFooter` تلميح فقط) | **مطابق** | W2 |
| 33 | `frmSupplierSelection` | `Screens/Suppliers/Forms/frmSupplierSelection.cs` | DIALOG | أعلى | `pnlToolbar` (Panel بلا صندوق) → `flpToolbar` (اختيار/إلغاء) | نعم | **G2**: `pnlToolbar` بدل `gbToolbar` (`pnlFooter` تلميح فقط) | **مطابق** | W2 |
| 34 | `frmFindCustomer` | `Screens/Customers/Forms/frmFindCustomer.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `btnSelect` + `btnClose` | نعم | **G1 + G2 + G4**: زرّان أسفل الشاشة؛ لا `gbToolbar`؛ لا `lblMode` (مضيف `ctrlCustomerCardWithFilter1`) | **مطابق** | W1 |
| 35 | `frmShowCustomerCard` | `Screens/Customers/Forms/frmShowCustomerCard.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `btnEdit` + `btnClose` | نعم | **G1 + G2 + G4**: زرّان أسفل الشاشة؛ لا `gbToolbar`؛ `lblTitle` بدل `lblMode` | **مطابق** | W1 |
| 36 | `frmFindSupplier` | `Screens/Suppliers/Forms/frmFindSupplier.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `btnSelect` + `btnClose` | نعم | **G1 + G2 + G4**: زرّان أسفل الشاشة؛ لا `gbToolbar`؛ لا `lblMode` (مضيف `ctrlSupplierCardWithFilter1`) | **مطابق** | W1 |
| 37 | `frmShowSupplierCard` | `Screens/Suppliers/Forms/frmShowSupplierCard.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `btnEdit` + `btnClose` | نعم | **G1 + G2 + G4**: زرّان أسفل الشاشة؛ لا `gbToolbar`؛ `lblTitle` بدل `lblMode` | **مطابق** | W2 |
| 38 | `frmSupplierPaymentDialog` | `Screens/Payments/Forms/frmSupplierPaymentDialog.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `flpButtons` (حفظ/جديد/إلغاء) | نعم | **G1 + G2 + G4**: الأزرار الثلاثة أسفل الشاشة؛ لا `gbToolbar`؛ لا `lblMode` ولا `lblTitle` | **مطابق** | W1 |
| 39 | `frmPasswordChange` | `Screens/Users/Forms/frmPasswordChange.cs` | DIALOG | أسفل | `pnlFooter` (Dock=Bottom) → `btnSave` + `btnClose` | نعم | **G1 + G2**: الزرّان أسفل الشاشة؛ لا `gbToolbar` (لديه `lblMode` ✓) | **مطابق** | **تجريبي** |

### عائلة `REPORT` — التقارير (26)

> **القالب الموحّد القائم (`RULE-N121`/`RULE-N73`/`RULE-N78`):** كل التقارير الـ26 تستوفي البنية نفسها: `pnlContent` → `pnlReportRoot` + `loadingPanel` + `pnlReportNav`، وداخل `pnlReportRoot`: `pnlToolbar` → `gbToolbar` «أوامر التقرير» → `flpToolbar` (تحديث/تصدير Excel) أعلى، ثم `gbFilter` (19 تقريراً فقط)، ثم `pnlSummary`/الشبكة، ثم `pnlFooter` → `flpFooter` → `btnClose` أسفل (جزء من القالب القائم). **الحالة الموحّدة `مطابق` (قالب `REPORT`)** — ولا أُعيد تقييمها على قواعد العائلات الأخرى.

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 40 | `frmSalesReport` | `Screens/Reports/Forms/Sales/frmSalesReport.cs` | REPORT | أعلى (+ إغلاق أسفل بقالب التقارير) | `gbToolbar` «أوامر التقرير» → `flpToolbar` (تحديث/تصدير) داخل `pnlToolbar` · `btnClose` في `pnlFooter` | نعم | — (قالب `REPORT`) · `gbFilter` ✓ | **مطابق** | — |
| 41 | `frmSalesByProductReport` | `Screens/Reports/Forms/Sales/frmSalesByProductReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 42 | `frmSalesByCustomerReport` | `Screens/Reports/Forms/Sales/frmSalesByCustomerReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 43 | `frmSalesByCategoryReport` | `Screens/Reports/Forms/Sales/frmSalesByCategoryReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 44 | `frmReturnsReport` | `Screens/Reports/Forms/Sales/frmReturnsReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 45 | `frmProfitByCustomerReport` | `Screens/Reports/Forms/Sales/frmProfitByCustomerReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 46 | `frmProductProfitabilityReport` | `Screens/Reports/Forms/Sales/frmProductProfitabilityReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 47 | `frmDailySalesReport` | `Screens/Reports/Forms/Sales/frmDailySalesReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 48 | `frmPurchasesReport` | `Screens/Reports/Forms/Purchases/frmPurchasesReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 49 | `frmPurchasesBySupplierReport` | `Screens/Reports/Forms/Purchases/frmPurchasesBySupplierReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 50 | `frmPurchasesByProductReport` | `Screens/Reports/Forms/Purchases/frmPurchasesByProductReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 51 | `frmWarehouseMovementReport` | `Screens/Reports/Forms/Inventory/frmWarehouseMovementReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 52 | `frmStockBalanceReport` | `Screens/Reports/Forms/Inventory/frmStockBalanceReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — (قالب `REPORT`) · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 53 | `frmProductMovementReport` | `Screens/Reports/Forms/Inventory/frmProductMovementReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 54 | `frmLowStockReport` | `Screens/Reports/Forms/Inventory/frmLowStockReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 55 | `frmInventoryReport` | `Screens/Reports/Forms/Inventory/frmInventoryReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 56 | `frmExpiredProductsReport` | `Screens/Reports/Forms/Inventory/frmExpiredProductsReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 57 | `frmDetailedStockLedgerReport` | `Screens/Reports/Forms/Inventory/frmDetailedStockLedgerReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 58 | `frmIncomeStatementReport` | `Screens/Reports/Forms/Financial/frmIncomeStatementReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 59 | `frmCashFlowReport` | `Screens/Reports/Forms/Financial/frmCashFlowReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 60 | `frmAccountStatementReport` | `Screens/Reports/Forms/Financial/frmAccountStatementReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ (الشاشة المرجعية لقالب التقارير) | **مطابق** | — |
| 61 | `frmSupplierBalanceReport` | `Screens/Reports/Forms/CustomersSuppliers/frmSupplierBalanceReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 62 | `frmCustomerBalanceReport` | `Screens/Reports/Forms/CustomersSuppliers/frmCustomerBalanceReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · `gbFilter` ✓ | **مطابق** | — |
| 63 | `frmAgingReport` | `Screens/Reports/Forms/CustomersSuppliers/frmAgingReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 64 | `frmDailyClosureReport` | `Screens/Reports/Forms/CashBox/frmDailyClosureReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |
| 65 | `frmCashBoxSummaryReport` | `Screens/Reports/Forms/CashBox/frmCashBoxSummaryReport.cs` | REPORT | أعلى (+ إغلاق أسفل) | كما أعلاه | نعم | — · ملاحظة: بلا `gbFilter` | **مطابق** | — |

### عائلة `SPECIAL` — الشاشات الهيكلية/الدخول/لوحة التحكم/الإعدادات/معاينات الطباعة (7)

| # | الشاشة / الملف | المسار | العائلة | مكان الأزرار | حاوية الأوامر الحالية | `tlpRoot`/`pnlContent` | الفجوات المختصرة | الحالة | الدفعة المقترحة |
|---|---|---|---|---|---|---|---|---|---|
| 66 | `frmLogin` | `Screens/frmLogin.cs` | SPECIAL (دخول) | داخل `gbLogin` (لا شريط سفلي) | `gbLogin` يحتوي `btnLogin` (لا `gbToolbar`) | نعم | قالب شاشة الدخول: `lblTitle` + `gbLogin` + `lblError` — بلا أزرار أسفل | **مطابق** | — |
| 67 | `frmMain` | `Screens/frmMain.cs` | SPECIAL (قشرة MDI) | مفقود (قائمة علوية فقط) | `msMainMenu` (`MenuStrip`) — لا حاوية أوامر | **لا** (`tlpRoot`/`pnlContent` غائبان) | **معفى** بنص §2.49 (`RULE-N249`) — قشرة MDI بقائمة رئيسية بلا أزرار ولا شريط أوامر | **مطابق (معفى)** | — |
| 68 | `frmDashboard` | `Screens/Dashboard/Forms/frmDashboard.cs` | SPECIAL (لوحة تحكم) | أسفل | `pnlContent` → `btnClose` (Dock=Bottom) | نعم | **G1 + G2**: زر «إغلاق» أسفل الشاشة؛ لا `gbToolbar` (لديه `lblMode` ✓ و`pnlHost` مضيف `ctrlDashboard`) | **مطابق** | W6 |
| 69 | `frmBackup` | `Screens/Settings/Forms/frmBackup.cs` | SPECIAL (إعدادات/أدوات) | أعلى + أسفل | أعلى: `pnlToolbar` → `gbActions` → `flpActions` (إنشاء نسخة/استعادة/تحديث)؛ أسفل: `pnlFooter` → `flpFooter` → `btnClose` | نعم | **G1 + G2**: حاوية الأوامر `gbActions` داخل `pnlToolbar` بدل `gbToolbar`؛ `btnClose` أسفل الشاشة | **مطابق** | W6 |
| 70 | `frmFormatingSetting` | `Screens/Settings/Forms/frmFormatingSetting.cs` | SPECIAL (إعدادات/أدوات) | أسفل | `pnlFooter` → `flpFooter` (حفظ/استعادة الافتراضي/إغلاق) | نعم | **G1 + G2**: كل الأزرار أسفل الشاشة؛ لا `gbToolbar` أعلى | **مطابق** | W6 |
| 71 | `frmChangeSystemColorsSettings` | `Screens/Settings/Forms/frmChangeSystemColorsSettings.cs` | SPECIAL (إعدادات/أدوات) | أعلى + أسفل | أعلى: `gbToolbar` «أوامر الشاشة» → `flpToolbar` (حفظ/استعادة/التقاط لون/أفضل اقتراح/تحديث/إغلاق)؛ أسفل: `pnlFooter` → `flpFooter` → `btnFooterClose` | نعم | **G1**: زر إغلاق ثانٍ أسفل الشاشة (`btnFooterClose`) مع وجود `btnClose` أعلى | **مطابق** | W6 |
| 72 | `frmInventoryBarcode` | `Screens/Inventory/Forms/frmInventoryBarcode.cs` | SPECIAL (معاينة طباعة ملصق) | أعلى | `gbToolbar` «أوامر الملصق» (أزرار مباشرة: طباعة/إغلاق) | نعم | قالب معاينة/طباعة · ملاحظة: عنوان «أوامر الملصق» ولا `flpToolbar` داخلي | **مطابق** | — |

---

## 3. ملاحظات تسمية/بنية غير حاجزة (لا تُغيّر الحالة — تُقيَّم مع قرارات المالك §4)

| # | الملاحظة | الشاشات |
|---|---|---|
| 1 | الملخص/الشبكة/التذييل بأسماء `gbSummary` · `gbGrid` · `gbFooter` بدل `pnlSummary` · `pnlGrid` · `pnlFooter` | `frmListSales` · `frmListReturns` · `frmListPurchases` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` |
| 2 | الحاوية الداخلية لأزرار الصندوق `pnlToolbar` (Panel) بدل `flpToolbar` | `frmListSales` · `frmListReturns` · `frmListPurchases` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmAddUpdatePurchaseInvoice` (FlowLayoutPanel باسم `pnlToolbar`) + ملفوفة داخل `gbToolbar` |
| 3 | الحاوية الداخلية `pnlButtons` (Dock=Fill) داخل `gbToolbar` بدل `flpToolbar` | `frmCRUDCustomerMaster` · `frmCRUDCSupplierMaster` |
| 4 | نص عنوان `gbToolbar` يتنوّع: «أوامر الشاشة» (10) · «أوامر التقرير» (26) · «أوامر الفاتورة» (2 — ومنها **الشاشة المرجعية**) · «أوامر العملية» (2) · «أوامر المستند» (1) · «أوامر التسوية» (1) · «أوامر الملصق» (1) = **43** | توزيع كامل مقيس بـ`grep` على `gbToolbar.Text` |
| 5 | مجموعة أوامر فرعية إضافية `gbSalesCommands` «أوامر البيع» تحت `gbToolbar` (شريط كتالوج/باركود/بحث) | `frmPOS` |
| 6 | شريط أوامر سطور المستند `pnlItemActions` (إضافة/تعديل/حذف/إلغاء سطر) — شريط فرعي لا حاوية أوامر شاشة | `frmAddUpdatePurchaseInvoice` |
| 7 | لا `flpToolbar` داخلي — الأزرار مباشرة داخل `gbToolbar` | `frmAddUpdateInventoryAdjustment` · `frmInventoryBarcode` |
| 8 | بنية عرض خاصة: `pnlTitle` بدل `pnlHeader` · بلا `gbFilter`/`pnlSummary` · `gbTotals` في التذييل بدل `pnlSummary` | `frmInventoryFifo` · `frmCustomerStatement` (`pnlFilter`/`pnlStats`/`splitMain`) |

---

## 4. أسئلة مفتوحة للمالك (قرار مطلوب — لا افتراض صامت `RULE-N229`)

| # | السؤال | الاقتراح (موصى به) | البديل |
|---|---|---|---|
| 1 | **نص عنوان `gbToolbar`:** هل يبقى حسب العائلة/الشاشة («أوامر الفاتورة» · «أوامر المستند» · «أوامر التقرير» …) أم يوحَّد نصاً إلى «أوامر الشاشة»؟ | يبقى وصفياً حسب العائلة — **الشاشة المرجعية نفسها** تستخدم «أوامر الفاتورة» | توحيد النص حرفياً إلى «أوامر الشاشة» في 43 صندوقاً |
| 2 | **بقية أسماء الحاويات** (`gbSummary`/`gbGrid`/`gbFooter` · `pnlToolbar`/`pnlButtons` الداخلية): هل تُوحَّد في موجة تسمية مستقلة؟ | تُترك الآن (تغييرها يمسّ الكود الخلفي لكل شاشة) وتُوحَّد في موجة لاحقة اختيارية | توحيدها ضمن دفعات التنفيذ نفسها |
| 3 | **تقارير `REPORT`:** زر «إغلاق» في `pnlFooter` أسفل الشاشة جزء من قالب `ReportUiStandardizer` القائم — يبقى؟ | يبقى — `REPORT` مستثنى بقالبه القائم (`RULE-N121`) | نقله لأعلى يحتاج تعديل `ReportUiStandardizer` (شريحة مستقلة) |
| 4 | **`frmDashboard`:** زر «إغلاق» (Dock=Bottom) — يُنقل أعلى مع `gbToolbar`؟ | نعم كما بقية `SPECIAL` (سياسة «كل الأزرار أعلى») | استثناء لوحة التحكم (تظل قشرة بعنصر إغلاق سفلي) |
| 5 | **`frmPOS`:** مجموعة `gbSalesCommands` «أوامر البيع» تحت `gbToolbar` — تبقى؟ | تبقى كحاوية أدوات بيع فرعية (ليست أزرار أوامر شاشة: باركود/بحث/تصنيف) | دمج أدواتها في `gbToolbar` |

---

## 5. الدفعات المنفَّذة (≤ 4 شاشات لكل وكيل · `RULE-N157`) + الشاشات التجريبية

> **الحالة: نُفِّذت في جولة 2 — التعميم.** كل دفعة رُفعت على `origin/master` بـcommit مستقل قابل للتراجع (`RULE-N233`) بعد بناء **0 Errors / 91 Warnings** (`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --nologo -v:minimal`). **شاشة واحدة = وكيل واحد** (`RULE-N156`). **لم يُشغَّل أي اختبار آلي — اختبار المالك اليدوي بانتظار** (`RULE-N115`/`RULE-N117`).

### 5.1 الشاشة التجريبية المعتمدة (`Pilot`)
| # | الشاشة | العائلة | النتيجة |
|---|---|---|---|
| 1 | `frmPasswordChange` | DIALOG | ✅ مُنفَّذة — commit `12a4117` (الأصغر حجماً: حوار بزرّين أسفل الشاشة و`lblMode` موجود ⇒ اختبار مباشر لقرار المالك «لا استثناء للحوارات — الأزرار أعلى») |

> المرشحتان الأخريان في جولة 1 (`frmCRUDUnitMaster` · `frmInventoryFifo`) نُفِّذتا في **الدفعة الأخيرة** — commit `ef7cf34`.

### 5.2 الموجات المنفَّذة (28 فجوة على 9 دفعات + Pilot = 10 دفعات)
| الدفعة | العائلة | الشاشات | العدد | الالتزام (commit) | الحالة |
|---|---|---|---|---|---|
| **Pilot** | DIALOG | `frmPasswordChange` | **1** | `12a4117` | ✅ مُنفَّذة |
| **W1** | DIALOG (أزرار أسفل) | `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmSupplierPaymentDialog` | **4** | `54e3b76` | ✅ مُنفَّذة — نقل الأزرار من `pnlFooter` إلى `gbToolbar` أعلى + إضافة `lblMode` حيث يغيب |
| **W2** | DIALOG | `frmShowSupplierCard` · `frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection` | **4** | `c3e88ff` | ✅ مُنفَّذة |
| **W3** | MASTER | `frmCRUDCategoryMaster` · `frmCRUDCashBoxMaster` · `frmCRUDWarehouseMaster` · `frmCRUDCProductUnitMaster` | **4** | `1559edb` | ✅ مُنفَّذة |
| **W4** | MASTER | `frmCRUDCProductMaster` · `frmCRUDUserMaster` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` | **4** | `b5af3fd` | ✅ مُنفَّذة |
| **W5** | LIST | `frmListSupplierPayments` · `frmListInventoryTransactions` · `frmListInventoryBatches` · `frmListInventoryAdjustments` | **4** | `98654cd` | ✅ مُنفَّذة |
| **W6** | SPECIAL (إعدادات/لوحة تحكم) | `frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings` · `frmDashboard` | **4** | `10087f5` | ✅ مُنفَّذة — شملت تعديلات `.cs` محدودة: `frmBackup.cs` سطر واحد (`gbActions` → `gbToolbar`)؛ `frmChangeSystemColorsSettings.cs` سطران حُذفا لـ`btnFooterClose` |
| **W7** | LIST (بنية عرض خاصة) | `frmCustomerStatement` | **1** | `cc85a48` | ✅ مُنفَّذة |
| **الدفعة الأخيرة** | MASTER + LIST | `frmCRUDUnitMaster` · `frmInventoryFifo` | **2** | `ef7cf34` | ✅ مُنفَّذة |

> **المجموع:** `1 + 4 + 4 + 4 + 4 + 4 + 4 + 1 + 2 = 28` = مجموع الفجوات في جولة 1 ✅ · **72 = 72 مطابق + 0 فجوة** · الصفوف الـ**44** التي كانت `مطابق` لم تُمس. **المرحلة 0 (قانون + مواصفة + جرد):** commit `6ba2dd8`.

---

## 6. ما لم يُتحقق منه في المرحلة 0 (إفصاح صريح)

1. **ترتيب الأزرار من اليمين لليسار** داخل كل شريط: لم يُفحص زراً بزر إلا في الشاشة المرجعية `frmAddUpdateSalesInvoice` (نمط البيع/المرتجع ← جديد ← اختيار فاتورة ← حفظ مسودة ← ترحيل ← طباعة ← إلغاء ← إغلاق أقصى اليسار) — يُقاس في جولة كل دفعة.
2. **استيفاء `SPECIAL` لقالبها الثابت** يُراجَع مقابل `docs/design/SCREEN-LAYOUT-LAW.md` (يكتبه وكيل الموجة الآخر)؛ الحالة هنا تعني «لا يخالف الثوابت المقيسة».
3. **وجود `gbFilter`/`pnlSummary`/`pnlGrid`** لم يُفحص لكل شاشة صفاً صفاً (فُحص للتقارير الـ26 فقط: `gbFilter` في 19 وبلا `gbFilter` في 7).
4. **البناء:** لم يُعَد تشغيله في المرحلة 0 (صفر تغيير كود — `RULE-N117`)؛ أما في جولة 2 — التعميم فشُغِّل `dotnet build` بعد **كل دفعة** ونتيجته **0 Errors / 91 Warnings** (تحذيرات قائمة سابقاً). **الاختبار اليدوي لم يُنفَّذ — بانتظار المالك** (لم يُشغَّل أي اختبار آلي — `RULE-N115`/`RULE-N117`).
5. **ترتيب الأزرار من اليمين لليسار بعد التعميم** — يُراجَع في اختبار المالك اليدوي النهائي (لم يُشغَّل أي اختبار آلي).
5. **`G1`/`G2` في §1 أرقام تشخيصية متداخلة (تشخيص جولة 1 قبل التعميم)** — الحاكم هو عمود الحالة في §2: `72 = 72 مطابق + 0 فجوة` بعد جولة 2 — التعميم.

---

## 7. سجل الجولات (يُضاف ولا يُحذف)

| الجولة | التاريخ | الفاعل | العمل | الدليل |
|---|---|---|---|---|
| جولة 1 — المرحلة 0 | 2026-12-23 | `EMP-008` | قانون §2.52 (`RULE-N255`) + مواصفة `docs/design/SCREEN-LAYOUT-LAW.md` (وكيل الموجة الآخر) + بطاقة `TASK-080` + هذا الجرد (72 شاشة) + صف `INDEX` | `glob Screens/**/frm*.Designer.cs` = 72 · `72 = 72` · `72 = 44 مطابق + 28 فجوة` · توزيع العائلات `7+10+11+11+26+7 = 72` |
| جولة 2 — التعميم · تثبيت المرحلة 0 | 2026-12-24 | `EMP-001` · `ui-agent` | تثبيت المرحلة 0 (قانون + مواصفة + جرد) | commit `6ba2dd8` |
| جولة 2 — التعميم · Pilot | 2026-12-24 | `EMP-001` · `ui-agent` | `frmPasswordChange` (DIALOG) | commit `12a4117` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W1 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmSupplierPaymentDialog` (4) | commit `54e3b76` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W2 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmShowSupplierCard` · `frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection` (4) | commit `c3e88ff` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W3 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmCRUDCategoryMaster` · `frmCRUDCashBoxMaster` · `frmCRUDWarehouseMaster` · `frmCRUDCProductUnitMaster` (4) | commit `1559edb` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W4 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmCRUDCProductMaster` · `frmCRUDUserMaster` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` (4) | commit `b5af3fd` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W5 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmListSupplierPayments` · `frmListInventoryTransactions` · `frmListInventoryBatches` · `frmListInventoryAdjustments` (4) | commit `98654cd` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W6 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings` · `frmDashboard` (4) — شملت تعديلات `.cs` محدودة: `frmBackup.cs` سطر واحد (`gbActions→gbToolbar`)؛ `frmChangeSystemColorsSettings.cs` سطران حُذفا لـ`btnFooterClose` | commit `10087f5` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · W7 | 2026-12-24 | `EMP-001` · `ui-agent` | `frmCustomerStatement` (1) | commit `cc85a48` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · الدفعة الأخيرة | 2026-12-24 | `EMP-001` · `ui-agent` | `frmCRUDUnitMaster` · `frmInventoryFifo` (2) | commit `ef7cf34` · البناء **0 Errors / 91 Warnings** |
| جولة 2 — التعميم · الحالة النهائية | 2026-12-24 | — | **الأعداد النهائية:** `1+4+4+4+4+4+4+1+2 = 28` فجوة نُفِّذت · **`72 = 72 مطابق + 0 فجوة`** · توزيع العائلات: `DOC 7/0 · LIST 10/0 · MASTER 11/0 · DIALOG 11/0 · REPORT 26/0 · SPECIAL 7/0` · الصفوف الـ44 `مطابق` الأصلية لم تُمس · كل الدفعات مرفوعة على `origin/master` | البناء بعد كل دفعة: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --nologo -v:minimal` ⇒ **0 Errors / 91 Warnings** · **لم يُشغَّل أي اختبار آلي** — ⏳ **اختبار المالك اليدوي بانتظار** (`RULE-N115`/`RULE-N117`) · الحالة تبقى `awaiting-owner` |
