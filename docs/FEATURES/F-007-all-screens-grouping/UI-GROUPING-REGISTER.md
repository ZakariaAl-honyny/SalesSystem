# UI-GROUPING-REGISTER — سجل تجميع كل شاشات النظام في صناديق `GroupBox` مُعنونة

> **المصدر الوحيد لحقيقة «هل الشاشة مُجمَّعة أم لا»** — كسابقة `docs/MOCK-COVERAGE.md` (`RULE-N174`).
> **تاريخ القياس:** 2026-12-15 · **عدد النماذج المقيسة:** **87** نموذج `frm*`.
> **طريقة القياس (بأمر على الملفات — `RULE-N195`/`RULE-N196`):**
> `glob **/frm*.Designer.cs` (87 ملفاً) · `grep '= new GroupBox\(\);'` · `grep '^\s*(gb\w+|grp\w+|group\w+|pnlGrid|pnlSummary)\.Text = "'` (**237** سطر عنوان) · `grep '^\s*(pnl\w+|tab\w+|split\w+|grp\w+|group\w+)\.Controls\.Add\((gb\w+|grp\w+|group\w+|pnlGrid|pnlSummary)\);'` (**147** علاقة احتواء) · `grep 'ClientSize = new Size'`.
> **قيد تشغيلي في هذه الجولة:** الوكلاء الفرعيون متوقفون مؤقتاً بحدّ الاستخدام الأسبوعي، وصلاحية `shell` مرفوضة؛ فاستُكمل كل القياس بالقراءة المباشرة و`grep`/`glob` على الملفات. **لم يُنفَّذ بناء** (لا كود تغيّر أصلاً) ولا تحقق بصري وقت التشغيل — كل ما يلي مقيس من المصمّمات.

---

## 1) كيف يُقرأ هذا السجل

| العمود | المعنى |
|---|---|
| `الحالة` | `مُجمَّعة بالكامل` · `مُجمَّعة جزئياً` · `غير مُجمَّعة` · `مُعفاة` |
| `الصناديق` | كل `GroupBox` موجود فعلاً في المصمّم: الاسم + عنوانه العربي حرفياً |
| `العارية` | اللوحات التي لا صندوق يحوطها (وفيها كتلة وظيفية) |

**معجم الحالات:**

| الحالة | التعريف |
|---|---|
| **مُجمَّعة بالكامل** | كل كتلة وظيفية موجودة في الشاشة (أوامر · بيانات/محرر · شبكة/محتوى · ملخص · تلميحات) داخل `GroupBox` مُعنون. |
| **مُجمَّعة جزئياً** | بعض الكتل داخل صناديق وبعضها عارٍ. |
| **غير مُجمَّعة** | لا صندوق غير `gbFilter` (أو لا صندوق أصلاً). |
| **مُعفاة** | نافذة طباعة/معاينة · هيكل/مستضيف يستضيف مكوّناً مُجمَّعاً · أداة (آلة حاسبة). |

**قواعد التصنيف (من `AGENTS.md §2.34` و`F-007/DECISIONS.md`):**
1. `gbFilter` «بحث وتصفية» = صندوق التصفية ⇒ التصفية **مُجمَّعة** دائماً، و`pnlFilters` يبقى عارياً عمداً (`FilterPanelHelper` يربطه بالاسم).
2. شريط العنوان (`lblMode`/`lblTitle`/`pnlHeader`) معفى (`RULE-N137`).
3. شريط الأسفل `pnlFooter` الذي يحمل أزراراً فقط معفى (`RULE-N137`)؛ يحسب ككتلة فقط إذا حمل إجماليات أو تلميحات.
4. شريط الملخص العدّادي (بلا مبالغ) يُقبل عارياً (`F-007/D-11`).
5. الاسم ليس النوع: `pnlGrid` و`pnlSummary` في `frmListInventoryAdjustments` و`frmListInventoryTransactions` معلنان **`GroupBox`** (`D-12`)، وفي `frmListInventoryBatches` `pnlGrid` صندوق و`pnlSummary` لوحة.
6. **مصدر الحقيقة هو المصمّم:** لا تجميع وقت التشغيل — `new GroupBox(` في `Helpers/` = **0** مطابقة، و`ctrlCrudToolbar` (معرَّف) **غير مستخدم في أي شاشة** (0 مرجع في المصمّمات).

---

## 2) الأعداد (مطابقة `RULE-N201`)

| الحالة | العدد |
|---|---|
| مُجمَّعة بالكامل | **51** |
| مُجمَّعة جزئياً | **9** |
| غير مُجمَّعة | **15** |
| مُعفاة | **12** |
| **المجموع** | **51 + 9 + 15 + 12 = 87** ✅ |

- فيها صندوق غير `gbFilter` (51 كامل + 9 جزئي): **60**.
- فيها `gbFilter` وحدها: **14** · بلا أي صندوق: **1** (`frmCustomerStatement`).
- من 87: **26** تقريراً · **5** نوافذ طباعة · **7** هياكل/مستضيفات/أداة.

> **تصحيح مسبق مسجَّل (`RULE-N195`):** العدد السابق في خطة `F-007` كان **85** نموذجاً (2026-11-20). القياس اليوم **87** لأن شاشتين أُضيفتا بعدهما: **`frmFindSupplier`** و**`frmShowSupplierCard`** (نظيرتا `frmFindCustomer`/`frmShowCustomerCard`). كما تغيّر عرض `frmInventoryFifo` من 951 إلى 1173، وبعمود `ClientSize` أدناه القيم المقيسة اليوم.

---

## 3) الماسترات (11)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 1 | `frmCRUDCustomerMaster` | 1432×894 | **مُجمَّعة بالكامل** | `gbEditor` «بيانات العميل» (داخل `pnlFields`) · `gbToolbar` «أوامر العملية» · `gbFilter` «بحث وتصفية» · `gbSummary` «الإجماليات» (داخل `pnlSummary`) · `gbGrid` «قائمة العملاء» (داخل `pnlGrid`) | — | `pnlButtons` داخل `gbToolbar` · عنوان `gbToolbar` «أوامر العملية» (المرجع «أوامر الشاشة») |
| 2 | `frmCRUDCSupplierMaster` | 1432×878 | **مُجمَّعة بالكامل** | `gbEditor` «بيانات المورد» · `gbToolbar` «أوامر العملية» · `gbFilter` «بحث وتصفية» · `gbSummary` «الإجماليات» · `gbGrid` «قائمة الموردين» | — | `gbSummary` ارتفاعه 48 (عيب قصّ مسجَّل سابقاً في تدقيق `F-007`) |
| 3 | `frmCRUDCProductMaster` | 1432×746 | **مُجمَّعة جزئياً** | `grpMainUnit` «الوحدة الرئيسية» (داخل `pnlFields`) · `gbFilter` «محرك البحث» | `pnlButtons` · `pnlGrid` · `pnlSummary` · بقية حقول `pnlFields` | **مانع تغليف:** `pnlFields` تحتوي `grpMainUnit` ⇒ أي صندوق حولها = صندوق داخل صندوق (`RULE-N137`) · `gbFilter` عنوانها «محرك البحث» لا «بحث وتصفية» · الشاشة التجريبية (`RULE-N184`/§2.39) |
| 4 | `frmCRUDCProductUnitMaster` | 1200×780 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | — |
| 5 | `frmCRUDCategoryMaster` | 1024×700 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | — |
| 6 | `frmCRUDUnitMaster` | 1040×744 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | — |
| 7 | `frmCRUDWarehouseMaster` | 1432×800 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | — |
| 8 | `frmCRUDCashBoxMaster` | 1432×820 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | — |
| 9 | `frmCRUDUserMaster` | 1432×782 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlFields` · `pnlGrid` · `pnlSummary` | **تصحيح قاعدة:** ليست «مُجمَّعة بالكامل» — القياس **1 صندوق فقط** (`gbFilter`) · `pnlSummary` شريط عدّاد (32 بكسل) |
| 10 | `frmCRUDCExpensesMaster` | 1432×780 | **مُجمَّعة جزئياً** | `gbDocument` «بيانات المصروف» (داخل `pnlFields`) · `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlGrid` · `pnlSummary` | — |
| 11 | `frmCRUDCustomerReceiptsMaster` | 1432×800 | **مُجمَّعة جزئياً** | `gbDocument` «بيانات السند» + `gbAmount` «المبلغ والبيان» (داخل `pnlFields`) · `gbFilter` «بحث وتصفية» | `pnlButtons` · `pnlGrid` · `pnlSummary` | — |

---

## 4) القوائم (10)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 12 | `frmListSales` | 1584×861 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbSummary` «ملخص النتائج» · `gbFooter` «تلميحات الاستخدام» · `gbGrid` «فواتير البيع» | — | `F-006` منفَّذة (`f2a873a`) |
| 13 | `frmListPurchases` | 1584×861 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbSummary` «ملخص النتائج» · `gbGrid` «فواتير الشراء» | — | `F-006` — بلا شريط سفلي |
| 14 | `frmListReturns` | 1564×861 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbSummary` «ملخص النتائج» · `gbFooter` «تلميحات الاستخدام» · `gbGrid` «المرتجعات» (يحتضن `tabReturns`) | — | `F-006` منفَّذة |
| 15 | `frmListPayments` | 1200×703 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `tabPayments` · `pnlSummary` | عيب سابق مسجَّل: زرّا الإضافة عند `x=1906` في لوحة 1186 (خارج حدود النافذة) |
| 16 | `frmListSupplierPayments` | 1200×703 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` | — |
| 17 | `frmListCashBoxTransactions` | 1320×728 | **مُجمَّعة جزئياً** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» | `pnlGrid` · `pnlSummary` · `pnlFooter` | `pnlSummary` مرساة **أعلى** (`Top`) — مخالف لترتيب `§2.34` (ملاحظة سابقة) |
| 18 | `frmInventoryList` | 1360×780 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` | — |
| 19 | `frmListInventoryAdjustments` | 1564×783 | **مُجمَّعة بالكامل** | `gbCommands` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `pnlGrid` **`GroupBox`** «البيانات» · `pnlSummary` **`GroupBox`** «الإجماليات» | — | عنوانان يحتاجان تصحيحاً (`D-13`): `pnlGrid` → «تسويات المخزون» · `pnlSummary` → «ملخص النتائج» |
| 20 | `frmListInventoryBatches` | 1564×840 | **مُجمَّعة جزئياً** | `gbCommands` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `pnlGrid` **`GroupBox`** «البيانات» | `pnlSummary` (لوحة `Panel`!) | `pnlSummary.Text = "الإجماليات"` على `Panel` ⇒ لا يُرسم إطلاقاً · عنوان `pnlGrid` «البيانات» |
| 21 | `frmListInventoryTransactions` | 1564×783 | **مُجمَّعة بالكامل** | `gbCommands` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `pnlGrid` **`GroupBox`** «البيانات» · `pnlSummary` **`GroupBox`** «الإجماليات» | — | عنوانان يحتاجان تصحيحاً (`D-13`): `pnlGrid` → «حركات المخزون» · `pnlSummary` → «ملخص النتائج» |

---

## 5) المنتقيات (5)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 22 | `frmSalesInvoiceSelection` | 1200×900 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbSummary` «ملخص النتائج» · `gbFooter` «تلميحات الاستخدام» · `gbInvoices` «فواتير البيع» · `gbLines` «سطور الفاتورة» (كلاهما داخل `pnlGrid`) | — | `F-006` |
| 23 | `frmPurchaseInvoiceSelection` | 1200×860 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbSummary` «ملخص النتائج» · `gbFooter` «تلميحات الاستخدام» · `gbInvoices` «فواتير الشراء» · `gbLines` «سطور الفاتورة» | — | `F-006` |
| 24 | `frmCustomerSelection` | 940×680 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` · `pnlFooter` | — |
| 25 | `frmSupplierSelection` | 940×680 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` · `pnlFooter` | — |
| 26 | `frmProductSelection` | 1000×820 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` · `pnlFooter` | عيب سابق: `dgvUnits` = 160 مع `dgvProducts` ثابت 240 |

---

## 6) المستندات والمحررات (9)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 27 | `frmAddUpdateSalesInvoice` | 1845×889 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الفاتورة» · `gbInvoiceInfo` «بيانات الفاتورة» · `gbEntry` «إضافة صنف» · `gbItems` «الأصناف» · `gbTotals` «الإجماليات» | — | **المرجع** (`§2.34`) |
| 28 | `frmAddUpdatePurchaseInvoice` | 1600×889 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الفاتورة» · `gbInvoiceInfo` «بيانات الفاتورة» · `gbItems` «الأصناف» · `gbTotals` «الإجماليات» + `ctrlLineEntry` الذي يحمل `gbEntry` «إضافة صنف» | — | `lblQuickInfo` شريط حالة · صندوق الإدخال داخل المكوّن `ctrlLineEntryPanel` |
| 29 | `frmPOS` | 1322×900 | **مُجمَّعة جزئياً** | `gbSalesCommands` «أوامر البيع» · `gbCustomerPayment` «العميل والدفع» · `gbCart` «سلة الأصناف» · `gbTotals` «الإجماليات» | `pnlActions` | عند تغليف `pnlActions` يُسمّى «إجراءات الفاتورة» لا «أوامر البيع» (تعارض عناوين — `D-13`) |
| 30 | `frmOpeningStock` | 1600×800 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر المستند» · `gbInfo` «بيانات المستند» · `gbEntry` «إدخال صنف» · `gbItems` «الأصناف» · `gbTotals` «الإجماليات» | — | — |
| 31 | `frmStocktakingNew` | 1012×700 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر المحضر» · `grpHeader` «بيانات المحضر» · `grpCommittee` «لجنة الجرد» · `gbItems` «أصناف الجرد — أدخل الكمية الفعلية» · `grpTotals` «ملخص الجرد» | — | — |
| 32 | `frmAddUpdateInventoryAdjustment` | 1360×780 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر التسوية» · `groupHeader` «بيانات التسوية» · `groupLines` «أصناف التسوية» · `gbTotals` «الإجماليات» | — | أسماء المجموعتين بصيغة `group*` لا `gb*` |
| 33 | `frmWarehouseTransferNew` | 880×700 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر السند» · `grpHeader` «بيانات السند» · `gbItems` «الأصناف المحوّلة» | `pnlFooter` (أزرار فقط — معفى) | — |
| 34 | `frmInventoryBarcode` | 649×700 | **مُجمَّعة بالكامل** | `gbToolbar` «أوامر الملصق» · `gbInfo` «بيانات الملصق» · `gbPreview` «معاينة الملصق» | — | — |
| 35 | `frmInventoryFifo` | 1173×620 | **مُجمَّعة بالكامل** | `gbInfo` «بيانات الصنف» (داخل `pnlInfo`) · `gbGrid` «طبقات المخزون مرتبة بأولوية الصرف» · `gbTotals` «الإجماليات» (داخل `pnlFooter`) | — | — |

---

## 7) المخزون (1)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 36 | `frmInventory` | 1360×780 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `tabMain` · `pnlSummary` | — |

---

## 8) الحوارات (6)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 37 | `frmPurchaseDiscount` | 500×520 | **مُجمَّعة بالكامل** | `grpDiscount` «بيانات الخصم» · `grpSummary` «الإجماليات» (داخل `pnlBody`) | `pnlFooter` (أزرار فقط — معفى) | — |
| 38 | `frmPurchaseItem` | 560×600 | **مُجمَّعة بالكامل** | `gbItemData` «بيانات صنف الشراء» (داخل `pnlBody`) | `pnlFooter` (أزرار فقط — معفى) | — |
| 39 | `frmPurchaseItemInfo` | 700×640 | **مُجمَّعة بالكامل** | `gbProductInfo` «بيانات الصنف» · `gbCosts` «أسعار الشراء المقترحة» · `gbHistory` «سجل المشتريات السابقة» | `pnlFooter` (أزرار فقط — معفى) | — |
| 40 | `frmPurchaseOtherDetails` | 540×600 | **مُجمَّعة بالكامل** | `gbCosts` «التكاليف الإضافية» · `gbTotal` «الإجماليات» · `gbNotes` «ملاحظات فاتورة الشراء» (داخل `pnlBody`) | `pnlFooter` (أزرار فقط — معفى) | — |
| 41 | `frmSupplierPaymentDialog` | 640×492 | **مُجمَّعة بالكامل** | `gbPaymentInfo` «بيانات السند» | `pnlFooter` (أزرار فقط — معفى) | — |
| 42 | `frmPasswordChange` | 620×410 | **مُجمَّعة بالكامل** | `gbPassword` «بيانات كلمة المرور» | `pnlFooter` (أزرار فقط — معفى) | `ClientSize == MinimumSize` · `lblError` بموضع مطلق · مستثنى من أي صندوق إضافي (`F-007/D-17`) |

---

## 9) الإعدادات (2) والاستيراد والنسخ الاحتياطي والدخول (3)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 43 | `frmChangeSystemColorsSettings` | 1200×820 | **مُجمَّعة جزئياً** | `gbToolbar` «أوامر الشاشة» · `gbFilter` «بحث وتصفية» · `gbColors` «الألوان» · `gbPreview` «معاينة فورية» | `pnlSummary` · `pnlFooter` | — |
| 44 | `frmFormatingSetting` | 1180×854 | **مُجمَّعة جزئياً** | `gbNumbers` «المبالغ والأرقام» · `gbDates` «التواريخ» · `gbPreview` «معاينة فورية» | `pnlSummary` · `pnlFooter` | — |
| 45 | `frmImportProductsExcel` | 1000×660 | **مُجمَّعة جزئياً** | `gbFile` «ملف الاستيراد» · `gbOptions` «خيارات الاستيراد» · `gbPreview` «معاينة الصفوف» | `pnlSummary` · `pnlFooter` | — |
| 46 | `frmBackup` | 1100×776 | **مُجمَّعة بالكامل** | `gbActions` «أوامر النسخ الاحتياطي» (داخل `pnlToolbar`) · `gbFilter` «بحث وتصفية» · `gbBackups` «النسخ الاحتياطية المتاحة» (داخل `pnlGrid`) · `gbSummary` «الإجماليات» (داخل `pnlSummary`) | — | عنوان `gbSummary` «الإجماليات» على ملخص بلا إجماليات (`D-13`) |
| 47 | `frmLogin` | 686×470 | **مُجمَّعة بالكامل** | `gbLogin` «تسجيل الدخول» | — | الكتلة الوظيفية الوحيدة |

---

## 10) الكشوف (2)

| # | الشاشة | ClientSize | الحالة | الصناديق (الاسم + العنوان) | العارية | ملاحظات |
|---|---|---|---|---|---|---|
| 48 | `frmCustomerStatement` | 880×640 | **غير مُجمَّعة** | — (بلا أي صندوق) | `pnlFilter` (لا `pnlFilters` ولا `gbFilter`!) · `pnlStats` · `splitMain` · `pnlFooter` | الاسم في المصمّم `pnlFilter` لا `pnlFilters` · `SplitContainer` · عيب سابق: `dgvAging` = 92 بكسل |
| 49 | `frmSupplierStatement` | 1180×716 | **غير مُجمَّعة** | `gbFilter` «بحث وتصفية» | `pnlToolbar` · `pnlGrid` · `pnlSummary` | — |

---

## 11) التقارير (26) — مُجمَّعة بالكامل

كل التقارير تستخدم البنية نفسها (توحيد `ReportUiStandardizer` — `RULE-N121`):
`gbToolbar` «أوامر التقرير» · `gbGrid` «بيانات التقرير» · `gbSummary` «الإجماليات» · و`gbFilter` «بحث وتصفية» حيث وُجدت تصفية.
الكل `ClientSize = 1200×738`.

| المجموعة | العدد | التقارير | ملاحظة |
|---|---|---|---|
| المبيعات | 8 | `frmSalesReport` · `frmSalesByProductReport` · `frmSalesByCustomerReport` · `frmSalesByCategoryReport` · `frmReturnsReport` · `frmProfitByCustomerReport` · `frmProductProfitabilityReport` · `frmDailySalesReport` | كلها 4 صناديق |
| المشتريات | 3 | `frmPurchasesReport` · `frmPurchasesBySupplierReport` · `frmPurchasesByProductReport` | كلها 4 صناديق |
| المخزون | 7 | `frmDetailedStockLedgerReport` · `frmInventoryReport` · `frmProductMovementReport` · `frmWarehouseMovementReport` (4 صناديق) · `frmExpiredProductsReport` · `frmLowStockReport` · `frmStockBalanceReport` (3 صناديق بلا `gbFilter`) | — |
| المالية | 3 | `frmAccountStatementReport` · `frmCashFlowReport` · `frmIncomeStatementReport` | كلها 4 صناديق |
| العملاء والموردون | 3 | `frmCustomerBalanceReport` (4 صناديق) · `frmAgingReport` · `frmSupplierBalanceReport` (3 بلا `gbFilter`) | — |
| الصندوق | 2 | `frmCashBoxSummaryReport` · `frmDailyClosureReport` | 3 صناديق بلا `gbFilter` |

**العدد:** 8+3+7+3+3+2 = **26** ✅ — **الحالة للجميع: مُجمَّعة بالكامل**.

---

## 12) نوافذ الطباعة/المعاينة (5) — مُعفاة

| الشاشة | ClientSize | السبب |
|---|---|---|
| `frmPurchaseInvoicePrint` | 440×556 | نافذة طباعة للقراءة فقط |
| `frmStocktakingPrint` | 599×628 | نافذة طباعة |
| `frmStocktakingPrintAdjustment` | 593×545 | نافذة طباعة |
| `frmStocktakingPrintCard` | 575×581 | نافذة طباعة |
| `frmWarehouseTransferPrint` | 630×528 | نافذة طباعة |

بنيتها الموحّدة: `pnlHeader` · `pnlPreviewCard` · `pnlFooter` — بلا `GroupBox` (مستثناة بقرار `F-007/D-16`).

---

## 13) الهياكل والمستضيفات والأداة (7) — مُعفاة

| الشاشة | ClientSize | السبب | المكوّن المستضاف |
|---|---|---|---|
| `frmMain` | 1378×944 | هيكل القائمة الرئيسية (`MenuStrip`) | — |
| `frmDashboard` | 1275×655 | غلاف يستضيف `ctrlDashboard` (المكوّن له 3 صناديق) | `ctrlDashboard` |
| `frmCalculator` | 320×448 | أداة حاسبة بسيطة | — |
| `frmFindCustomer` | 940×660 | مستضيف بحث العميل | `ctrlCustomerCardWithFilter1` (فيه `gbFilters`) |
| `frmShowCustomerCard` | 940×620 | مستضيف بطاقة العميل | `ctrlCustomerCard1` (`gbIdentity` + `gbStatus`) |
| `frmFindSupplier` | 940×660 | مستضيف بحث المورّد — **شاشة جديدة بعد آخر جرد** | `ctrlSupplierCardWithFilter1` (`gbFilters`) |
| `frmShowSupplierCard` | 940×620 | مستضيف بطاقة المورّد — **شاشة جديدة بعد آخر جرد** | `ctrlSupplierCard1` (`gbIdentity` + `gbStatus`) |

---

## 14) المكوّنات (`UserControl`) — خارج عدّ الـ87

| المكوّن | الصناديق | الحالة |
|---|---|---|
| `ctrlDashboard` | `gbCommands` «أوامر اللوحة» · `gbIndicators` «مؤشرات اليوم» · `gbDetails` «ملخص الأرقام» | مُجمَّع بالكامل |
| `ctrlCustomerCard` | `gbIdentity` «بيانات العميل» · `gbStatus` «الحالة» | مُجمَّع |
| `ctrlCustomerCardWithFilter` | `gbFilters` «بحث وتصفية» | صندوق تصفية |
| `ctrlSupplierCard` | `gbIdentity` «بيانات المورد» · `gbStatus` «الحالة» | مُجمَّع |
| `ctrlSupplierCardWithFilter` | `gbFilters` «بحث وتصفية» | صندوق تصفية |
| `ctrlLineEntryPanel` | `gbEntry` «إضافة صنف» | مُجمَّع (يستخدمه `frmAddUpdatePurchaseInvoice`) |
| `ctrlCrudToolbar` | — (بلا `GroupBox`) | **غير مستخدم في أي شاشة** (0 مرجع) |

---

## 15) الفجوات المفتوحة (ملخص تنفيذي)

| الفئة | الشاشات |
|---|---|
| **غير مُجمَّعة — 15** | 6 ماسترات (`ProductUnit` · `Category` · `Unit` · `Warehouse` · `CashBox` · `User`) · 3 قوائم (`ListPayments` · `ListSupplierPayments` · `InventoryList`) · 3 منتقيات (`CustomerSelection` · `SupplierSelection` · `ProductSelection`) · `frmInventory` · كشفان (`CustomerStatement` · `SupplierStatement`) |
| **مُجمَّعة جزئياً — 9** | `CRUDCProductMaster` · `CRUDCExpensesMaster` · `CRUDCustomerReceiptsMaster` · `ListCashBoxTransactions` · `ListInventoryBatches` · `POS` · `ChangeSystemColorsSettings` · `FormatingSetting` · `ImportProductsExcel` |
| **عناوين تحتاج تصحيحاً (`D-13`)** | `frmCRUDCustomerMaster`/`frmCRUDCSupplierMaster` («أوامر العملية» → «أوامر الشاشة» · «الإجماليات» → «ملخص النتائج») · `frmListInventoryAdjustments`/`frmListInventoryTransactions` («البيانات» → اسم الكيان · «الإجماليات» → «ملخص النتائج») · `frmListInventoryBatches` · `frmBackup` («الإجماليات» بلا إجماليات) · `frmCRUDCProductMaster` (`gbFilter` «محرك البحث») |
| **موانع تغليف (صندوق داخل صندوق)** | `frmCRUDCProductMaster` (`grpMainUnit` داخل `pnlFields`) · `frmCRUDCExpensesMaster` و`frmCRUDCustomerReceiptsMaster` (`gbDocument`/`gbAmount` داخل `pnlFields`) — الاحتضان مسموح للوحات التي لا تحتوي صندوقاً |
| **مستثنى بقرار** | `frmPasswordChange` (`D-17`) |

**مطابقة الفجوات مع خطة `F-007`:** الجرد الحالي أضاف شاشتين مُعفاتين (`frmFindSupplier` · `frmShowSupplierCard`) — لم تغيّر أي فئة من فئات الخطة.

---

## 16) ما لم يُتحقق منه (صراحة — `RULE-N196`)

| البند | الحالة |
|---|---|
| بناء الحل | **لم يُنفَّذ** — لم يتغيّر أي كود في هذا الجرد |
| الفحص البصري وقت التشغيل | **لم يُنفَّذ** — لا شاشة افتُتحت |
| قصّ الكروم الفعلي | **لم يُقَس** — ينتظر شهادة `F-006` وفحص `R-0` |
| ارتفاع الشبكة بعد التجميع | **لم يُعَد حسابه** لكل شاشة هنا — مرجعه `F-007/MANIFEST.md` + قرار `D-11` |
| صحة تسجيل الشاشتين الجديدتين في `Program.cs` | **لم يُفحص** في هذه الجولة (خارج نطاق سجل التجميع) |

---

## 17) بروتوكول التحديث

1. أي شاشة تُجمَّع (أو تُعدَّل صناديقها) ⇒ يُحدَّث صفها هنا **في نفس الموجة**.
2. الحالة لا تُرفع إلى «مُجمَّعة بالكامل» إلا بعد: `dotnet build` = 0 Errors + مراجعة + شهادة بصرية (`F-007/REVIEW.md`).
3. كل رقم في هذا السجل يُقاس بأمر في نفس الجولة، ويُذكر الأمر في التقرير (`RULE-N196`).
4. لا تُنسخ أعداد هذا السجل في ملف آخر — يُستهلك بالمرجع (`RULE-N174`).
