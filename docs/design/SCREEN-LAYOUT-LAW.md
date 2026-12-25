# قانون توحيد تصميم الشاشات — SCREEN-LAYOUT-LAW

> **العنوان:** مواصفة توحيد تصميم الشاشات في نظام إدارة المبيعات (Unified Screen Layout Law).
> **التاريخ:** 2026-12-23.
> **الحالة:** مسودة مواصفة — **المرحلة 0 فقط** (وثيقة تصميم · بلا أي تعديل شاشات أو كود منتج) — **بانتظار اعتماد المالك**.
> **المرجع:** `AGENTS.md` §2.52 (`RULE-N255`) · قرار المالك (2026-12-23) · **سجل الجرد موجود:** `docs/TASKS/TASK-080-screen-layout-manifest.md` — **72 شاشة: 44 مطابق + 28 فجوة** (التوزيع: `DOC 7` · `LIST 10` · `MASTER 11` · `DIALOG 11` · `REPORT 26` · `SPECIAL 7`).
> **المؤلف:** `EMP-003` — مصمم تجربة/واجهة المستخدم (`docs/design/**`).
> **العلاقة بـ`AGENTS.md`:** `AGENTS.md §2.52` يحمل **القاعدة** ويُحيل إلى هذه الوثيقة؛ وهذه الوثيقة هي **المرجع العددي والقالبي الوحيد** — لا تُنسخ قيمها الرقمية في `AGENTS.md` ولا في أي وثيقة أخرى (`RULE-N169`/`RULE-N174`).

---

## 1. الغاية والنطاق

### 1.1 الغاية

**تصميم موحّد متوقّع في كل شاشات النظام:** المستخدم يتعلّم النظام **مرة واحدة** ولا يتعلّم كل شاشة من جديد. كل شاشة تعرض الكتل بالترتيب نفسه، والأوامر في المكان نفسه، والألوان والخطوط والحالات نفسها — فينتقل المستخدم من شاشة إلى أخرى وهو يعرف مسبقاً أين يجد «الأوامر» وأين يجد «التصفية» وأين يجد «البيانات» و«الإجماليات».

### 1.2 النطاق

| داخل النطاق | خارج النطاق |
|---|---|
| **كل `frm*`** في `SalesSystem.Desktop/Screens/**` — بما فيها المستندات والقوائم والماسترات والتقارير والحوارات والمنتقيات والنوافذ المساعدة | منطق العمل والباك-إند (`Business/**` · `DataAccess/**` · `Models/**` · `DTO/**` · `Services/**`) |
| `ctrlDashboard` كنمط **مكوّن** (`UserControl`) يُبنى عليه في لوحة التحكم | تغيير سلوك الأزرار أو أسماء العناصر أو الأحداث المُستهلكة |
| ترتيب المناطق · الحاويات القياسية · ترتيب الأزرار (RTL) · الخط واللون برموزهما · الحالات · الاختصارات | إضافة/حذف وظيفة أو زر أو حقل — **ممنوع** في هذه الموجة |
| النوافذ المساعدة `ctrl*Card` / `ctrl*CardWithFilter` من حيث **مبدأ المكوّن** | تعديل `.Designer.cs` أو `.resx` أو Helpers (`ThemePalette`/`GreenThemeHelper`/`KeyboardHelper`…) — **ممنوع قبل اعتماد المالك** |
| | إنشاء اختبارات آلية أو تشغيل التطبيق (`RULE-N115`/`RULE-N117`) |

> **مبدأ حاكم:** هذه الوثيقة **لا تغيّر سلوكاً ولا وظيفة** — تُوحّد **الشكل والترتيب والتسمية والحاويات** فقط.

---

## 2. العائلات الست (أكواد ثابتة)

عائلة الشاشة تُحدَّد من **وظيفتها** لا من اسمها؛ وكل `frm*` جدي أو معدَّل **يُعلن عائلته** في تقرير تسليمه وفي سجل الجرد، ويطابق قالبها.

| الكود | العائلة | التعريف | أمثلة من سجل الجرد (`TASK-080`) |
|---|---|---|---|
| **`DOC`** | مستندات الإدخال/الحركة | شاشة تُدخل مستنداً بسطور وتُرحّله (فاتورة · مرتجع · تسوية · رصيد افتتاحي · استيراد) | `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmOpeningStock` · `frmAddUpdateInventoryAdjustment` · `frmImportOpeningStockExcel` · `frmImportProductsExcel` · `frmPOS` ¹ (7) |
| **`LIST`** | القوائم والعرض | شاشة عرض سجلات وتصفيتها وتنفيذ أوامر جماعية عليها | `frmListSales` · `frmListPurchases` · `frmListReturns` · `frmListCashBoxTransactions` · `frmListSupplierPayments` · `frmListInventoryTransactions` · `frmListInventoryBatches` · `frmListInventoryAdjustments` · `frmCustomerStatement` · `frmInventoryFifo` (10) |
| **`MASTER`** | البيانات الأساسية المدمجة | شاشة واحدة تجمع المحرر + الشبكة (نمط `frm*Master` — `RULE-N100`) | `frmCRUDCProductMaster` · `frmCRUDCustomerMaster` · `frmCRUDCSupplierMaster` · `frmCRUDCategoryMaster` · `frmCRUDUnitMaster` · `frmCRUDWarehouseMaster` · `frmCRUDCashBoxMaster` · `frmCRUDUserMaster` · `frmCRUDCProductUnitMaster` · `frmCRUDCExpensesMaster` · `frmCRUDCustomerReceiptsMaster` (11) |
| **`REPORT`** | التقارير | شاشة قراءة تقرير واحد + تصدير + تنقل (`RULE-N70`…`N78`) | `frmSalesReport` · `frmSalesByCustomerReport` · `frmPurchasesReport` · `frmStockBalanceReport` · `frmAccountStatementReport` · `frmCashBoxSummaryReport` · `frmAgingReport` … (**26 تقريراً**) |
| **`DIALOG`** | الحوارات والمنتقيات | نافذة مختارة/حوار إدخال قصير تُغلق بالاختيار أو الإلغاء | `frmCustomerSelection` · `frmSupplierSelection` · `frmProductSelection` · `frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection` · `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmShowSupplierCard` · `frmSupplierPaymentDialog` · `frmPasswordChange` (11) |
| **`SPECIAL`** | هيكلية/دخول/لوحة تحكم/إعدادات/معاينة طباعة | قشرة التطبيق · الدخول · لوحة التحكم · الإعدادات/الأدوات · معاينة طباعة الملصق | `frmLogin` · `frmMain` · `frmDashboard` · `frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings` · `frmInventoryBarcode` (7) |

> **¹** `frmPOS` تنتمي إلى `DOC` (مستند بيع بسطور وإجماليات وترحيل) وتضيف كتلتها الخاصة «أوامر البيع» (`gbSalesCommands`) أدناه — التفصيل في §4.1-ب.
> **المكوّنات:** `ctrlDashboard` مكوّن (`UserControl`) داخل `frmDashboard` — يُذكر كنمط مكوّن ولا يُعدّ صفاً في جرد الـ`72` (`frm*` فقط). و`ctrlCustomerCardWithFilter`/`ctrlSupplierCardWithFilter` مكوّنات مضيفة داخل `frmFindCustomer`/`frmFindSupplier` (`DIALOG`) كما في الجرد.
> **مصدر التصنيف:** **سجل الجرد `docs/TASKS/TASK-080-screen-layout-manifest.md` (§0.2 و§2) هو الحاكم** — أمثلة هذا الجدول مطابقة له حرفياً (72 = 7 `DOC` + 10 `LIST` + 11 `MASTER` + 11 `DIALOG` + 26 `REPORT` + 7 `SPECIAL` = 44 مطابق + 28 فجوة). **لا تُنسخ جداول الجرد هنا** (`RULE-N169`/`RULE-N174`).
> **ملاحظة:** الشاشات قد تحمل الاسم `frmCRUD*Master` (المستودع فيه `frmCustomerMaster` قديماً صار `frmCRUDCustomerMaster`)؛ **العائلة حكمها الوظيفة لا البادئة** وبحكم الجرد.

---

## 3. القالب العام الموحّد (المبادئ الخمسة)

1. **`lblMode` أولاً دائماً:** شريط عنوان أخضر أعلى الشاشة (`Dock = Top` · `TextAlign = MiddleCenter`) يعرض اسم الشاشة/وضعها («فاتورة بيع جديدة» · «دليل الأصناف» …).
2. **`gbToolbar` «أوامر الشاشة» ثانياً دائماً:** صندوق مجموعة يحتضن `flpToolbar` (اتجاه RTL) بكل أزرار الشاشة — **حتى في الحوارات والمنتقيات** (قرار المالك 2026-12-23).
3. **الأوامر أعلى الشاشة بلا استثناء وظيفي:** **ممنوع** شريط أزرار تنفيذ أسفل أي شاشة (`pnlFooter`/`pnlButtons` في الأسفل = مخالفة).
4. **المحتوى بعد الأوامر:** البيانات ← الإدخال ← الشبكة ← الإجماليات/الملخص، ثم — في `LIST` وحدها — `pnlFooter` للتلميح/الحالة **بلا أزرار**.
5. **الحاويات القياسية بأسمائها:** `tlpRoot` + `pnlContent` · `lblMode` · `gbToolbar` + `flpToolbar` · `pnlFilters`/`gbFilter` · `pnlSummary` · `pnlGrid` · `pnlFooter` (تلميح فقط) · و`gbFooter`/`gbSummary`/`gbHeader` أسماء قديمة تُوحَّد عند أول مساس.

---

## 4. قالب كل عائلة (ترتيب المناطق من أعلى إلى أسفل)

### 4.1 عائلة `DOC` — مستندات الإدخال/الحركة

**المرجع البصري المعتمد:** `frmAddUpdateSalesInvoice`.

```text
┌─────────────────────────────────────────────────────────────┐
│ lblMode  («فاتورة بيع جديدة» — أخضر، Tahoma 14/16 Bold)     │  ← شريط عنوان
├─────────────────────────────────────────────────────────────┤
│ gbToolbar «أوامر الشاشة»                                   │  ← flpToolbar (سياق RTL)
│ [نمط:بيع|مرتجع] [جديد] [حفظ وترحيل] [طباعة] [تحذيري/إلغاء] [إغلاق] │
├─────────────────────────────────────────────────────────────┤
│ gbInvoiceInfo / gbInfo / gbHeader «بيانات الفاتورة/المستند» │  ← بيانات الرأس
├─────────────────────────────────────────────────────────────┤
│ gbEntry «إضافة صنف/سطر» (pnlEntry)                         │  ← إدخال السطر
├─────────────────────────────────────────────────────────────┤
│ gbItems «الأصناف/السطور»                                  │  ← المحتوى الرئيسي
│  ├─ pnlItemActions / flpItemActions  («شريط أوامر السطور»)   │
│  └─ dgvItems / dgvLines (شبكة السطور — RULE-N22a)          │
├─────────────────────────────────────────────────────────────┤
│ gbTotals «الإجماليات» (+ lblQuickInfo إن وُجدت)           │  ← الإجماليات/الملخص
└─────────────────────────────────────────────────────────────┘
        ── لا شريط أزرار في الأسفل — الأوامر في gbToolbar فقط ──
```

| # | المنطقة | الاسم القياسي | ملاحظات إلزامية |
|---|---|---|---|
| 1 | شريط العنوان | `lblMode` | `Dock = Top` · `TextAlign = MiddleCenter` · لون `HeaderBarColor` ونص `HeaderTextColor` |
| 2 | أوامر الشاشة | `gbToolbar` + `flpToolbar` | نص الصندوق «أوامر الشاشة» (ويُقبل العنوان الوظيفي: «أوامر الفاتورة/المستند/التسوية» — يُوحَّد إلى «أوامر الشاشة» عند أول مساس) · `WrapContents = false` |
| 3 | بيانات الرأس | `gbInvoiceInfo` / `gbInfo` / `gbHeader` | صندوق واحد ببيانات المستند (عميل · مخزن · تاريخ · نوع الدفع …) |
| 4 | إدخال السطر | `gbEntry` + `pnlEntry` | حقول السطر الواحد (باركود · كمية · سعر · خصم …) |
| 5 | المحتوى الرئيسي | `gbItems` + `pnlItemActions`/`flpItemActions` + `dgvItems` | شريط أوامر السطور **داخل** `gbItems` أعلى الشبكة (`Dock = Top`) — لا أسفلها |
| 6 | الإجماليات | `gbTotals` (+ `lblQuickInfo`) | `Dock = Bottom` داخل المحتوى — **إجماليات لا أزرار** |
| — | **ممنوع** | شريط أزرار سفلي | الأزرار كلها في `flpToolbar` **فقط** |

**4.1-ب) النمط الفرعي `frmPOS` (داخل `DOC`):** الترتيب نفسه: `lblMode` ← `gbToolbar` «أوامر الشاشة» ← `pnlHeader` (`lblInvoiceInfo`) ← `gbSalesCommands` «أوامر البيع» (كتلة أوامر البيع الخاصة بالسلة) ← `gbCustomerPayment` ← `gbCart` (السلة) + `pnlLine` (إدخال السطر) ← `gbTotals` «الإجماليات». **لا أزرار في الأسفل.**

**4.1-ج) النمط الفرعي «استيراد من Excel» (`frmImportProductsExcel` · `frmImportOpeningStockExcel`):** `lblMode` ← `gbToolbar` «أوامر الشاشة» ← `gbFile` ← `gbOptions` ← `pnlFilters`/`gbFilter` ← `pnlSummary` ← `gbPreview` (شبكة المعاينة). نفس المبدأ (الأوامر أعلى).

---

### 4.2 عائلة `LIST` — القوائم

```text
┌─────────────────────────────────────────────────────────────┐
│ lblMode  (شريط عنوان أخضر — Tahoma 14/15 Bold)              │
├─────────────────────────────────────────────────────────────┤
│ gbToolbar «أوامر الشاشة» → flpToolbar                         │
│ [جديد/إضافة] [عرض/تعديل] [ترحيل] [تحديث] [تحذيري/إلغاء] [خروج] │
├─────────────────────────────────────────────────────────────┤
│ pnlFilters                                                  │
│  └─ gbFilter «بحث وتصفية» (cbFilterBy + txtFilterValue …)   │
│       + btnClearFilters «مسح التصفية»                       │
│  └─ btnToggleFilters «إخفاء/إظهار التصفية» (حافة)          │
├─────────────────────────────────────────────────────────────┤
│ pnlSummary → gbSummary «ملخص النتائج» (العدد + الإجماليات N2) │
├─────────────────────────────────────────────────────────────┤
│ pnlGrid → gbGrid → dgv… (الشبكة — ReadOnly · FullRowSelect)  │
├─────────────────────────────────────────────────────────────┤
│ pnlFooter → gbFooter «تلميحات الاستخدام» (lblHint — Tahoma 9) │  ← تلميح/حالة فقط
└─────────────────────────────────────────────────────────────┘
        ── pnlFooter بلا أي أزرار إطلاقاً ──
```

| # | المنطقة | الاسم القياسي | ملاحظات إلزامية |
|---|---|---|---|
| 1 | العنوان | `lblMode` (داخل `pnlHeader` أو مباشر) | لون `HeaderBarColor` · نص `HeaderTextColor` |
| 2 | أوامر الشاشة | `gbToolbar` («أوامر الشاشة») + `flpToolbar` | الأزرار كلها هنا — بما فيها «تحديث» و«خروج» |
| 3 | التصفية | `pnlFilters` + `gbFilter` («بحث وتصفية») + `btnToggleFilters` + `btnClearFilters` | `RULE-N56`…`N63` · `RULE-N148` (فصل «مسح التصفية» عن «تحديث») |
| 4 | الملخص | `pnlSummary` (+ `gbSummary`) | عدد النتائج والإجماليات `N2` |
| 5 | الشبكة | `pnlGrid` (+ `gbGrid`) | عمود «الرقم» = `Id` (`RULE-N254`) |
| 6 | التذييل | `pnlFooter` (+ `gbFooter`) | **تلميح/حالة فقط** (`lblHint`) — **ممنوع أزرار** |

---

### 4.3 عائلة `MASTER` — البيانات الأساسية المدمجة

```text
┌─────────────────────────────────────────────────────────────┐
│ lblMode  («(( دليل الأصناف ))» — أخضر)                      │
├─────────────────────────────────────────────────────────────┤
│ pnlFields  (كتلة حقول البيانات — المحرر)                    │
│   حقول التحرير (الوضع: عرض/إضافة/تعديل — RULE-N149…N152)   │
├─────────────────────────────────────────────────────────────┤
│ gbToolbar «أوامر الشاشة» (حاليًا pnlButtons ثم يُوحَّد)         │
│ [جديد] [حفظ] [تعديل] [حذف] [إعادة تنشيط] [تحديث] [وحدات…] [إغلاق] │
├─────────────────────────────────────────────────────────────┤
│ pnlFilters → gbFilter «بحث وتصفية/محرك البحث»               │
│   + btnClearFilters + btnToggleFilters                      │
├─────────────────────────────────────────────────────────────┤
│ pnlSummary (عدد النتائج)                                    │
├─────────────────────────────────────────────────────────────┤
│ pnlGrid → dgv… (الشبكة — عمود «الرقم» = Id)                  │
└─────────────────────────────────────────────────────────────┘
```

| # | المنطقة | الاسم القياسي | ملاحظات إلزامية |
|---|---|---|---|
| 1 | العنوان | `lblMode` | لون `HeaderBarColor` · نص `HeaderTextColor` |
| 2 | كتلة الحقول | `pnlFields` | الحقول تبدأ **معطّلة** في وضع العرض (`RULE-N149`) |
| 3 | أوامر الشاشة | `gbToolbar` + `flpToolbar` («أوامر الشاشة») | الحالي `pnlButtons` (`FlowLayoutPanel`) و`gbToolbar` بعنوان «أوامر العملية» في بعض الشاشات — يُوحَّد الاسم والعنوان عند أول مساس |
| 4 | التصفية | `gbFilter` (داخل `pnlFilters`) | «بحث وتصفية» / «محرك البحث» — التسمية المعتمدة: «بحث وتصفية» |
| 5 | الملخص | `pnlSummary` | عدد النتائج |
| 6 | الشبكة | `pnlGrid` + `dgv*` | عمود «الرقم» = `Id` (`RULE-N254`) |

> **ملاحظة `RULE-N100`:** عائلة `MASTER` شاشة مدمجة واحدة — لا `frmAddUpdate*` ولا `frmList*` موازية لها.

---

### 4.4 عائلة `REPORT` — التقارير

**القالب الموحّد القائم — لا يُخترع نمط جديد** (`RULE-N121` · `RULE-N73` · `RULE-N78` · `RULE-N146`):

```text
┌─────────────────────────────────────────────────────────────┐
│ pnlHeader → lblMode  (تقارير …)                             │
├─────────────────────────────────────────────────────────────┤
│ pnlToolbar → gbToolbar «أوامر التقرير» → flpToolbar          │
│   [تحديث (F5)] [تصدير Excel]  (+ أزرار التقرير الخاصة)        │
├─────────────────────────────────────────────────────────────┤
│ pnlFilters → gbFilter «بحث وتصفية»                          │
├─────────────────────────────────────────────────────────────┤
│ pnlGrid → gbGrid → dgvReport (شبكة التقرير)                 │
├─────────────────────────────────────────────────────────────┤
│ pnlSummary → gbSummary «الإجماليات»                         │
├─────────────────────────────────────────────────────────────┤
│ pnlFooter  (زر «إغلاق» القائم)                               │
├─────────────────────────────────────────────────────────────┤
│ pnlReportNav «تقارير هذه المجموعة:» ▾ + btnNavAllReports    │  ← شريط التنقل
└─────────────────────────────────────────────────────────────┘
```

| # | المنطقة | الاسم القياسي | ملاحظات إلزامية |
|---|---|---|---|
| 1 | العنوان | `lblMode` (داخل `pnlHeader`) | `TextStrong`/`HeaderBarColor` — كما في القالب القائم |
| 2 | أوامر التقرير | `gbToolbar` «أوامر التقرير» + `flpToolbar` | **التسمية «أوامر التقرير» معتمدة في التقارير** (استثناء تسمية مقصود من «أوامر الشاشة») |
| 3 | التصفية | `pnlFilters` + `gbFilter` | **19 تقريراً بـ`gbFilter`** · **7 بلا كتلة تصفية** (`frmStockBalanceReport` · `frmLowStockReport` · `frmExpiredProductsReport` · `frmSupplierBalanceReport` · `frmAgingReport` · `frmDailyClosureReport` · `frmCashBoxSummaryReport`) — كما هي (مقيس في `TASK-080`) |
| 4 | الشبكة | `pnlGrid` + `gbGrid` | عمود المفتاح الحقيقي معروض (`RULE-N254`) |
| 5 | الإجماليات | `pnlSummary` + `gbSummary` | — |
| 6 | التنقل | `pnlReportNav` + `flpReportNav` + `btnNavAllReports` | **مُعلَن في المصمّم** (`RULE-N78a`/`RULE-N146`) |

> **إلزام:** التقارير تُوحَّد حصراً عبر `ReportUiStandardizer.ApplyForm` + `ReportNavigationHelper.Attach` — **ممنوع** تعديل قالبها يدوياً أو اختراع ترتيب موازٍ.

---

### 4.5 عائلة `DIALOG` — الحوارات والمنتقيات (لا استثناء)

**قرار المالك (2026-12-23): لا استثناء للحوارات والمنتقيات — أزرارها في الأعلى مثل بقية الشاشات.**

```text
┌─────────────────────────────────────────────────────────────┐
│ lblMode («اختيار عميل» — أخضر · Tahoma 14 Bold)            │
├─────────────────────────────────────────────────────────────┤
│ gbToolbar «أوامر الشاشة» → flpToolbar                        │
│ [تحديد/حفظ (أساسي — يمينًا)] … [إلغاء/إغلاق (يسارًا)]        │
├─────────────────────────────────────────────────────────────┤
│ المحتوى:                                                    │
│   · منتقي: pnlFilters/gbFilter ← pnlSummary ← pnlGrid        │
│   · حوار إدخال قصير: كتلة الحقول/الخيارات                    │
│                                                             │
└─────────────────────────────────────────────────────────────┘
        ── ممنوع pnlFooter بأزرار في الأسفل ──
```

| # | المنطقة | الاسم القياسي | ملاحظات إلزامية |
|---|---|---|---|
| 1 | العنوان | `lblMode` (+ `pnlHeader`) | لون `HeaderBarColor` · نص `HeaderTextColor` |
| 2 | أوامر الشاشة | `gbToolbar` «أوامر الشاشة» + `flpToolbar` | **أعلى الشاشة** — الزر الأساسي (تحديد/حفظ) يميناً ثم الإلغاء/الإغلاق يساراً |
| 3 | المحتوى | حسب النوع: `gbFilter`/`pnlSummary`/`pnlGrid` للمنتقي · كتلة حقول للحوار | لا تتجاوز بصرياً — نافذة قصيرة |
| — | **ممنوع** | `pnlFooter` بأزرار · `flpButtons` أسفل | الحالي `pnlFooter` في `frmSupplierPaymentDialog`/`frmFindCustomer`/`frmFindSupplier`/`frmShowCustomerCard`/`frmShowSupplierCard`/`frmPasswordChange` يحمل أزراراً أسفل — **يُنقل إلى `gbToolbar` أعلى** عند التطبيق (فجوة `G1` في الجرد) |

---

### 4.6 عائلة `SPECIAL` — هيكلية / دخول / لوحة تحكم / إعدادات وأدوات / معاينة طباعة

لأن هذه الشاشات خارجة عن تدفّق البيانات العادي (قشرة MDI · مصادقة · مكوّن لوحة · شاشات إعدادات · معاينة طباعة)، لها **قوالب ثابتة موثّقة** — وكل شاشة `SPECIAL` **تطابق قالبها الثابت**، **ولا يوجد استثناء من مبدأ «الأوامر أعلى» (`RULE-N255`)**. أي زر إغلاق/طباعة/حفظ في شاشة `SPECIAL` **يُوضع في «أوامر الشاشة» (`gbToolbar` + `flpToolbar`) أعلى الشاشة عند أول مساس بها**؛ ووجود أي زر أسفل الشاشة (`pnlFooter`/`pnlActions`/`Dock = Bottom`) يُعدّه سجل الجرد **فجوة `G1`** تُغلق في دفعاتها (`W6`).

| الشاشة (كما في الجرد) | القالب الثابت | ملاحظة الحالة في `TASK-080` |
|---|---|---|
| **`frmLogin`** | `lblTitle` (Tahoma 18 Bold · `HeaderBarColor` · MiddleCenter) ← `gbLogin` «تسجيل الدخول» ← `lblMockHint` (وضع التجربة) ← زر «دخول» داخل `gbLogin` — لا شريط سفلي | `مطابق` — شاشة دخول بلا شريط أدوات ولا بيانات، وزر واحد داخل صندوق الدخول |
| **`frmMain`** | `MenuStrip` «Main Menu» (المنتجات · المخزون · المشتريات · المبيعات · الخزينة · البيانات · الأدوات · التقارير · الإعدادات · إعدادات الحساب) + منطقة MDI (نماذج فرعية) — **معفى** من `tlpRoot`/`pnlContent` بنص §2.49 (`RULE-N249`) | `مطابق (معفى)` — قشرة التطبيق (Shell) ليست شاشة بيانات |
| **`frmDashboard` + `ctrlDashboard`** | `lblMode` «لوحة المعلومات» ← `gbToolbar` «أوامر الشاشة» **أعلى** (زر «إغلاق/تحديث») ← `pnlHost` (`ctrlDashboard` بـ`Dock = Fill`) — وداخل المكوّن `gbCommands` «أوامر اللوحة» أعلى ثم بطاقات الإحصاءات | `فجوة G1+G2` — حاليًا `btnClose` أسفل وبلا `gbToolbar` (`W6`) |
| **شاشات الإعدادات/الأدوات** (`frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings`) | `lblMode` ← `gbToolbar` «أوامر الشاشة» **أعلى** (حفظ/استعادة/إنشاء نسخة/استعادة نسخة/إغلاق) ← المحتوى (كتل الإعدادات/الرسائل) — **بلا أزرار أسفل** | `فجوة G1/G2` — أدواتها/إغلاقها أسفل الشاشة أو في `gbActions`/`gbFooter` (`W6`)؛ لا يُقبل زر إغلاق مكرر |
| **`frmInventoryBarcode`** (معاينة/طباعة ملصق) | `lblMode` ← `gbToolbar` «أوامر الشاشة» أعلى (طباعة/إغلاق) ← معاينة الملصق/الشبكة | `مطابق` — عنوان حالي «أوامر الملصق» ويُوحَّد العنوان عند أول مساس |

> **قاعدة `SPECIAL`:** لا «استثناء مؤقت» ولا «تأجيل» لزر سفلي — **أي زر أسفل الشاشة = فجوة `G1`** تُسجَّل في الجرد وتُنقل إلى «أوامر الشاشة» أعلى عند أول مساس بصريح `RULE-N255`.
> **معاينات الطباعة (`frmStocktakingPrint*`):** **غير موجودة في المستودع الحالي** (فُحصت `SalesSystem.Desktop/**/*Print*` فلم تُوجد نوافذ `frm*Print*.cs` — الطباعة تجري عبر `Printing/Core` و`Printing/Models`). إن أُنشئت مستقبلاً فتخضع لقالب `SPECIAL` أعلاه: `lblMode` ← «أوامر الشاشة» أعلى (طباعة/معاينة/إغلاق) ← المعاينة.

---

## 5. القواعد المشتركة الإلزامية

### 5.1 الحاويات القياسية وأسماؤها

| الحاوية | الاسم القياسي | الدور | ملاحظات |
|---|---|---|---|
| جذر التوسيط | `tlpRoot` | `TableLayoutPanel` · 3 أعمدة **`Absolute 0` / `Percent 100` / `Absolute 0`** في `*.Designer.cs` (فسحب حافة النموذج في مصمّم VS يوسّع/يضيّق المحتوى مباشرة) · صف واحد `Percent 100` · **وقت التشغيل:** `WindowLayoutHelper.Apply` (بلا تغيير في الكود) يقرأ `form.ClientSize.Width` ويضبط الأعمدة على `Percent 50` / `Absolute = ClientSize.Width` / `Percent 50` ⇒ التوسيط بمسافتين متساويتين عند تكبير النافذة | `RULE-N248` (المعدَّل) · `Margin/Padding = 0` |
| حاوية المحتوى | `pnlContent` | `Panel` · `Dock = Fill` داخل العمود الأوسط · `Margin = Padding = 0` · `Location = (0,0)` · `Size = ClientSize` · خلفية = خلفية النموذج | `RULE-N248` (المعدَّل) |
| شريط العنوان | `lblMode` | عنوان الشاشة/وضعها | `Dock = Top` أو داخل `pnlHeader` |
| أوامر الشاشة | `gbToolbar` + `flpToolbar` | كل أزرار الشاشة | «أوامر الشاشة» (وفي التقارير «أوامر التقرير») |
| التصفية | `pnlFilters` + `gbFilter` | «بحث وتصفية» + `btnToggleFilters` + `btnClearFilters` | `RULE-N56`…`N63` · `RULE-N148` |
| الملخص | `pnlSummary` | عدد/إجماليات | `RULE-N61` |
| الشبكة | `pnlGrid` | شبكة البيانات | `RULE-N22` (و`N22a` لشبكات السطور) |
| التذييل | `pnlFooter` | تلميح/حالة فقط | **بلا أزرار** |

> **حالة (2026-12-24):** النمط الجديد (`Absolute 0` / `Percent 100` / `Absolute 0`) مشهود بالتجربة `frmCRUDSupplierPaymentsMaster` (كومِت `77d843a`)، والتعميم جارٍ على **69 مصمّماً** في **18 دفعة** — السجل `docs/TASKS/TASK-083-content-width-follows-form.md`.

### 5.2 ترتيب الأزرار من اليمين إلى اليسار (RTL)

داخل `flpToolbar` (مع `RightToLeft = Yes` فالزر **المُضاف أولاً يظهر أقصى اليمين**):

```text
(يمين) اختيار النمط/النوع  ←  الإجراء الأساسي (جديد ثم حفظ/ترحيل)  ←  الثانوي (طباعة/خيارات)  ←  التحذيري/الإلغاء  ←  إغلاق (أقصى اليسار)
```

| الرتبة (يمين → يسار) | المجموعة | أمثلة مقيسة | لون الخلفية (المفتاح) |
|---|---|---|---|
| 1 | اختيار النمط/النوع (إن وُجد) | `rbtnModeSale`/`rbtnModeReturn` · `lblDocMode` | شفاف/`FormBackground` |
| 2 | الإجراء الأساسي | `btnNew` «جديد (F2)» ثم `btnSave`/`btnPost` «حفظ وترحيل (F4)» | `BtnAddNewButtonColor` ثم `BtnSaveButtonColor` |
| 3 | الإجراء الثانوي | «طباعة A4» · «تحديد» في المنتقي | `BtnInfoButtonColor` أو `BtnSecondaryButtonColor` |
| 4 | الإجراء التحذيري/الإلغاء | «إلغاء الفاتورة» · «حذف» · «إلغاء» | `BtnDeleteButtonColor` / `BtnWarningButtonColor` |
| 5 | إغلاق/خروج | `btnClose` «إغلاق (Esc)» / «خروج» | `BtnCancelButtonColor` (**أقصى اليسار دائماً**) |

- نص الزر **عربي** ويحمل اختصاره بين قوسين عند وجود اختصار (`RULE-N28` · `RULE-N47`).
- الأزرار المعطّلة تُرسم بمظهر التعطيل الموحّد (`DisabledBackColor`/`DisabledForeColor` · `RULE-N154`) لا `Enabled = false` وحده.
- **لا يُعاد ترتيب الأزرار داخل شاشة قديمة بلا سبب** — يُوحَّد عند أول مساس بها.

### 5.3 رموز الألوان (بأسماء الخصائص فقط — بلا أرقام)

| الغرض | مصدر اللون (اسم الخاصية) |
|---|---|
| خلفية النموذج/المحتوى | `GreenThemeHelper.FormBackground` (`ThemePalette.FrmMainColor`) |
| شريط العنوان | `GreenThemeHelper.HeaderBackground` (`ThemePalette.HeaderBarColor`) ونصه `HeaderForeground` (`HeaderTextColor`) |
| صناديق المجموعات | `GreenThemeHelper.GroupBackground` (`ThemePalette.GroupBoxColor`) |
| أشرطة الأدوات/الحاويات | `GreenThemeHelper.BarBackground` (`ThemePalette.BarBackgroundColor`) |
| نص مميّز | `GreenThemeHelper.TextStrong` (`ThemePalette.TextStrongColor`) |
| الشبكة | `GreenThemeHelper.GridBackground` · `GridLine` · `GridAlternate` · `GridHeaderColor` · `GridCellBackgroundColor` · `GridCellTextColor` |
| التحديد والحقل النشط | `GreenThemeHelper.SelectionBack` (`ThemePalette.SelectionRowColor`) |
| ألوان الأزرار | `ThemePalette.BtnAddNewButtonColor` · `BtnSaveButtonColor` · `BtnDeleteButtonColor` · `BtnCancelButtonColor` · `BtnInfoButtonColor` · `BtnWarningButtonColor` · `BtnSecondaryButtonColor` |
| تعطيل | `GreenThemeHelper.DisabledBack` · `DisabledFore` (`DisabledBackColor`/`DisabledForeColor`) |
| رفض الحقل المطلوب | `GreenThemeHelper.RejectBackground` (`ThemePalette.RejectBackgroundColor`) |
| سجل غير نشط | `GreenThemeHelper.InactiveRowBack` · `InactiveRowFore` |

> **ممنوع** كتابة قيمة لون رقمية في هذه الوثيقة أو في الشاشات أو إنشاء مفتاح لون جديد — أي تغيير لوحة من `ThemePalette` وحده (`RULE-N188` · `RULE-N189` · `RULE-N50`…`N54`).

### 5.4 الخط والحقول والمحاذاة (RTL)

| البند | القاعدة |
|---|---|
| اتجاه الشاشة | `RightToLeft = Yes` + `RightToLeftLayout = true` (`RULE-N20`) |
| الخط | `Tahoma` (`RULE-N21`) — العنوان `Bold` · الحقول/الشبكة `Regular` |
| حقول الإدخال | خلفية `Color.White` + `Tahoma` في المصمّم والتشغيل معاً (`RULE-N143`) |
| محاذاة عنوان الحقل | العنوان **يمين الحقل** (RTL) ملتصق به — ترتيب الحقول من اليمين لليسار |
| النصوص في الأزرار/العناوين | عربية — بلا إنجليزية للمستخدم (`RULE-N28`) |

### 5.5 الحالات الإلزامية لكل شاشة

| الحالة | ما يراه المستخدم |
|---|---|
| فارغ/لا بيانات | شبكة بسطر «لا توجد بيانات» أو رسالة عربية واضحة (لا شبكة صامتة) |
| تحميل | مؤشر انتظار (`Cursor = WaitCursor`) + تعطيل الأوامر أثناء التحميل (`RULE-N26`) |
| خطأ/رفض | رسالة `clsDialogs` عربية + `errorProvider` — بلا `ex.Message` للمستخدم (`RULE-N28`/`N29`) |
| حقل مطلوب ناقص | أيقونة ✗ + رسالة + ومضة رفض تعود للون المصمّم (`RULE-N180`…`N183`) |
| عنصر معطّل | مظهر التعطيل الموحّد (`RULE-N154`) |
| سجل غير نشط | تلوين `InactiveRowBack`/`InactiveRowFore` عبر `GridRowHelper` (`RULE-N79`/`N179`) |
| نجاح | رسالة تأكيد عربية قبل/بعد الحفظ/الترحيل |

### 5.6 الشبكات وعمود «الرقم» (`RULE-N254`)

- **عمود «الرقم» = المفتاح الأساسي من قاعدة البيانات** (`Id`) أول عمود من اليمين — **ممنوع** الترقيم المشتق من ترتيب الصف (`e.RowIndex + 1` · `LineNo = i + 1` · `RowNum`).
- شبكات السطور: «رقم الصنف» = `ProductId` + «رقم السطر» = `LineId` إن وُجد.
- الاستثناءات الموثّقة فقط: `frmChangeSystemColorsSettings` · `frmBackup` · ورقم صف Excel في شاشات الاستيراد.
- `ReadOnly = true` + `AllowUserToAddRows = false` + `SelectionMode = FullRowSelect` (`RULE-N22`) — إلا شبكات سطور المستند/السلة (`dgvItems` · `dgvCart` · `RULE-N22a`/`RULE-N83`).

### 5.7 الاختصارات المعتادة (حسب الشاشة — عبر `KeyboardHelper`)

| الاختصار | الوظيفة | المرجع |
|---|---|---|
| `F2` | جديد | `RULE-N47` |
| `F3` | عرض/تعديل (القوائم) | `RULE-N47` |
| `F4` | حفظ وترحيل (المستندات) | `RULE-N47`/`RULE-N153` |
| `F5` | تحديث | `RULE-N47` |
| `Delete` | إلغاء/حذف (مع تأكيد) | `RULE-N47` |
| `Esc` | إلغاء الحقل / إغلاق | `RULE-N47` |
| `F9` | إخفاء/إظهار التصفية | `RULE-N63` |
| `Enter` | التالي / تنفيذ الزر الأساسي حسب وضع الشاشة | `RULE-N147`/`RULE-N191`/`RULE-N194` |

> التوصيل حصراً عبر `KeyboardHelper` (`WireEnterAsTab` · `WireSelectAllOnFocus` · `WireFocusHighlight` · `WireArrowNavigation` · `WireButtonDisabledVisual` · `WireGlobalShortcuts` · `WireModeEnter`) — وممنوع تكرار الاختصارات أو ألوان التظليل داخل الشاشة (`RULE-N112`/`RULE-N98`).

### 5.8 الممنوعات (تُرفض في المراجعة)

| # | ممنوع | السبب |
|---|---|---|
| 1 | صندوق داخل صندوق أو صندوق فارغ | `RULE-N137` |
| 2 | شريط أزرار تنفيذ أسفل أي شاشة (بما فيها `DIALOG` و`SPECIAL`) | قرار المالك 2026-12-23 (`RULE-N255`) |
| 3 | أزرار متفرقة خارج `gbToolbar`/`flpToolbar` (إلا أزرار سياق الشبكة) | §2 و§5.1 |
| 4 | قيم لونية رقمية في المصمّم خارج `ThemePalette`/`GreenThemeHelper` | `RULE-N50`…`N54` |
| 5 | ترقيم صفوف بمعرّف وهمي أو إخفاء مفتاح قاعدة البيانات | `RULE-N254` |
| 6 | تغيير أسماء العناصر/الأحداث/المنطق في موجة التوحيد | `RULE-N55` · §7 |
| 7 | إلزام الحوارات بقالب مختلف | قرار المالك: لا استثناء |

---

## 6. المواصفة العددية للقيم المشتركة (جدول مرجعي)

> **القيم أدناه مقيسة من ملفات `*.Designer.cs` الفعلية** (المصدر مذكور لكل صف). ما لا يوجد له رقم موحّد في المستودع مُوسَم **«مقترح للاعتماد»** — ولا يُطبَّق قبل اعتماد المالك.
> **ملاحظة وحدات:** جميع القيم بالبكسل (`px`) — `Size.Width × Size.Height` و`Padding`/`Margin` بصيغة `(يسار, أعلى, يمين, أسفل)`.

| العنصر | النطاق المقيس | القيمة الموحّدة المقترحة | المصدر (ملفات) |
|---|---|---|---|
| **`lblMode` — الارتفاع** | 30–56 | **42** (مقترح للاعتماد) | `frmOpeningStock` 42 · `frmAddUpdateSalesInvoice` 39 · `frmImportOpeningStockExcel`/`frmImportProductsExcel` 48 · `frmListSales`/`frmCustomerSelection` 56 · `frmCRUDCProductMaster` 50 · `frmPOS` 30 |
| **`lblMode` — الخط** | Tahoma 12–16 Bold | **Tahoma 14 Bold** (مقترح للاعتماد) | `frmOpeningStock`/`frmCRUDCProductMaster`/`frmCustomerSelection` 14 · `frmListSales` 15 · `frmAddUpdateSalesInvoice` 16 · `frmPOS` 12 |
| **`lblMode` — المحاذاة/الإرساء** | — | `MiddleCenter` · `Dock = Top` (أو داخل `pnlHeader` بـ`Fill`) | كل المصمّمات المقيسة |
| **`gbToolbar` — الارتفاع** | 82–86 | **83** (مقترح للاعتماد) | `frmAddUpdateSalesInvoice` 83 · `frmOpeningStock` 83 · `frmImport*` 83 · `frmPOS` 85 · `frmListSales` 86 · التقرير 82 (`frmSalesReport`) |
| **`gbToolbar` — Padding** | `(6,4,6,4)` · `(8,2,8,4)` | **`(6,4,6,4)`** | `frmImport*`/`frmListSales` `(6,4,6,4)` · `frmSalesReport` `(8,2,8,4)` · `frmAddUpdateSalesInvoice`/`frmOpeningStock` بلا Padding صريح |
| **`gbToolbar` — Font** | Tahoma 10 Bold | **Tahoma 10 Bold** | كل المصمّمات المقيسة |
| **`flpToolbar` — Padding** | `(6,0,6,0)` · `(6,4,6,4)` · `(10)` | **`(6,0,6,0)`** (مقترح للاعتماد) | `frmAddUpdateSalesInvoice`/`frmPOS`/`frmImport*` `(6,0,6,0)` · `frmOpeningStock` `(6,4,6,4)` · `frmListSales`/`frmCustomerSelection` `(10)` |
| **`flpToolbar` — الارتفاع** | 50–64 | **52** (مقترح للاعتماد) | `frmAddUpdateSalesInvoice`/`frmPOS`/`frmOpeningStock` 52 · `frmImport*` 50 · `frmListSales`/`frmCustomerSelection` 64 |
| **الأزرار — الارتفاع** | 35–46 | **40** (مقترح للاعتماد) | `frmListSales` 40 · `frmCustomerSelection` 40 · `frmAddUpdateSalesInvoice` 36 · `frmOpeningStock` 36 · `frmCRUDCProductMaster` 35 · `frmImport*` 44 · `frmPOS` 46 |
| **الأزرار — العرض** | 80–231 | حسب النص (`MinimumSize ≥ 100 × 35`) | `frmAddUpdateSalesInvoice` 80–204 · `frmListSales` 140–174 · `frmCustomerSelection` 118 · `frmOpeningStock` 150–206 · `frmImport*` 149–210 · `frmCRUDCProductMaster` 128 · `frmPOS` 148–231 |
| **الأزرار — Margin** | `(6,4,6,4)` | **`(6,4,6,4)`** | `frmOpeningStock` (الوحيد الذي يعلن Margin صريحاً) |
| **الأزرار — Font** | Tahoma 10 Bold | **Tahoma 10 Bold** | كل المصمّمات المقيسة |
| **`gbFilter` — Padding** | `(8)` · `(10)` | **`(8)`** (مقترح للاعتماد) | `frmCRUDCProductMaster`/`frmCustomerSelection` `(8)` · `frmListSales` `(10)` · `frmSalesReport` `(8)` |
| **`gbFilter` — الارتفاع** | 102–120 | حسب الصفوف (صف واحد ≈ 102 · صفان ≈ 110–120) | `frmListSales` 102 (داخل `pnlFilters` 110) · `frmCRUDCProductMaster` 104 · `frmCustomerSelection` 102 (داخل 110) · `frmSalesReport` 120 |
| **`pnlFilters` — الارتفاع/Padding** | 110 · `(6,4,6,4)` | **110** · `(6,4,6,4)` | `frmListSales`/`frmCustomerSelection` |
| **`pnlSummary` — الارتفاع** | 32–46 | **46** (قوائم/حوارات) · **32** (ماسترات) | `frmListSales`/`frmCustomerSelection` 46 · `frmCRUDCProductMaster` 32 (تقارير: صف 68 في `pnlReportRoot`) |
| **`pnlFooter` — الارتفاع** | 58 | **58** | `frmListSales`/`frmCustomerSelection` |
| **`pnlFooter` — الخط** | Tahoma 9 Regular | **Tahoma 9 Regular** | `lblHint` في `frmListSales` |
| **`pnlButtons` (ماستر) — الارتفاع/Padding** | 60 · `(10)` | **60** · `(10)` ثم يُوحَّد إلى `gbToolbar` | `frmCRUDCProductMaster` |
| **`pnlContent`/`tlpRoot`** | `*.Designer.cs`: 3 أعمدة **`Absolute 0` / `Percent 100` / `Absolute 0`** · صف 100% · `pnlContent` `Dock = Fill` · `Location = (0,0)` · `Size = ClientSize` · Margin/Padding 0 · **وقت التشغيل:** `WindowLayoutHelper.Apply` ⇒ `Percent 50` / `Absolute = ClientSize.Width` / `Percent 50` | **ثابت** | `frmOpeningStock` · `frmListSales` · `frmCRUDCProductMaster` · `frmPOS` · `frmImport*` · `frmCRUDSupplierPaymentsMaster` |
| **`gbInvoiceInfo` / `gbInfo` / بيانات الرأس** | 86–175 | حسب عدد الحقول (صف واحد ≈ 86 · عدة صفوف ≈ 175) | `frmOpeningStock` `gbInfo` 86 · `frmAddUpdateSalesInvoice` `gbInvoiceInfo` 175 |
| **`gbItems`/`gbTotals` (DOC)** | `gbItems` 319–332 · `gbTotals` 76–107 | حسب المتاح | `frmAddUpdateSalesInvoice` `gbItems` 319/`gbTotals` 107 · `frmOpeningStock` `gbItems` 332/`gbTotals` 96 · `frmPOS` `gbTotals` 76 |
| **`pnlItemActions` «شريط أوامر السطور»** | 52 · `flpItemActions` Padding `(6)` | **52** · `(6)` | `frmAddUpdateSalesInvoice` |
| **`pnlReportRoot` — الصفوف** | 46 / 82 / 120 / % / 68 / 56 | **ثابت (قالب التقارير)** | `frmSalesReport` |

> **قاعدة القراءة:** كل رقم بلا وسم «مقترح للاعتماد» هو **قيمة موجودة فعلاً في المصدر المذكور**؛ والأرقام الموسومة «مقترح للاعتماد» هي **توصية توحيد** تنتظر قرار المالك قبل أن تصبح ملزمة.

---

## 7. الفجوات المعروفة الآن (أمثلة لا حصر)

> **الجرد الكامل والتفصيلي (شاشة × شاشة × فجوة × حالة):** `docs/TASKS/TASK-080-screen-layout-manifest.md` — **السجل موجود ومكتمل (72 شاشة: 44 مطابق + 28 فجوة؛ التوزيع: `DOC 7` · `LIST 10` · `MASTER 11` · `DIALOG 11` · `REPORT 26` · `SPECIAL 7`)** — يُعدّه `EMP-008` (منسق المهام) ويُحدَّث مع كل موجة. **لا تُنسخ جداول الجرد هنا** — هذا القسم **أمثلة مقيسة من المصمّمات** فقط.

| # | الفجوة | أمثلة مقيسة | الاتجاه عند التطبيق |
|---|---|---|---|
| 1 | **اختلاف أسماء صندوق الأوامر (`G2` في الجرد)** | `gbToolbar` (`frmAddUpdateSalesInvoice` · `frmListSales` · `frmPOS` · `frmImport*`) · `gbCommands` (`frmListInventoryBatches` · `frmListInventoryTransactions` · `frmListInventoryAdjustments`) · `gbActions` (`frmBackup`) · `pnlToolbar` بلا صندوق (`frmCustomerSelection` · `frmSupplierSelection` · `frmProductSelection` · `frmListSupplierPayments`) · `pnlButtons` (`frmCRUDCProductMaster` — `FlowLayoutPanel` بلا صندوق) | توحيد الاسم إلى `gbToolbar` + `flpToolbar` عند أول مساس |
| 2 | **اختلاف عناوين صندوق الأوامر** | «أوامر الفاتورة» · «أوامر المستند» · «أوامر التسوية» · «أوامر العملية» (`frmCRUDCustomerMaster` · `frmCRUDCSupplierMaster`) · «أوامر الملصق» (`frmInventoryBarcode`) · «أوامر الشاشة» · «أوامر التقرير» (تقارير) | العنوان المعتمد: **«أوامر الشاشة»** (والتقارير «أوامر التقرير» قائمة) |
| 3 | **أزرار أسفل الشاشة (`G1` في الجرد — 12 شاشة)** | `DIALOG`: `frmSupplierPaymentDialog` (Height 74 · `flpButtons`) · `frmFindCustomer` · `frmFindSupplier` · `frmShowCustomerCard` · `frmShowSupplierCard` · `frmPasswordChange` · `LIST`: `frmCustomerStatement` · `frmInventoryFifo` · `SPECIAL`: `frmDashboard` · `frmBackup` · `frmFormatingSetting` · `frmChangeSystemColorsSettings` | تُنقل الأوامر إلى `gbToolbar` أعلى — `pnlFooter` تلميح/حالة فقط (بلا استثناء) |
| 4 | **منتقيات بلا `gbToolbar`** | `frmCustomerSelection` · `frmSupplierSelection` · `frmProductSelection` فيها `pnlToolbar` + `flpToolbar` أعلى بلا صندوق مجموعة `gbToolbar` | تُغلَّف بـ`gbToolbar` «أوامر الشاشة» |
| 5 | **اختلاف ارتفاع/خط `lblMode`** | 30 (`frmPOS`) · 39 (`frmAddUpdateSalesInvoice`) · 42 (`frmOpeningStock`) · 48 (`frmImport*`) · 50 (`frmCRUDCProductMaster`) · 56 (`frmListSales`/`frmCustomerSelection`) — والخط 12–16 Bold | القيمة الموحّدة المقترحة في §6 (مقترح للاعتماد) |
| 6 | **اختلاف Padding/ارتفاع الأزرار** | 35–46 ارتفاع · `flpToolbar` `(6,0,6,0)`/`(6,4,6,4)`/`(10)` | §6 (مقترح للاعتماد) |
| 7 | **اختلاف تسمية `gbFilter`** | «بحث وتصفية» (الأغلب) · «محرك البحث» (`frmCRUDCProductMaster`) | «بحث وتصفية» |
| 8 | **شاشات `SPECIAL` بأزرار سفلية (`G1`)** | `frmDashboard` `btnClose` أسفل · `frmBackup` `btnClose` أسفل + `gbActions` · `frmFormatingSetting` كل الأزرار أسفل · `frmChangeSystemColorsSettings` زر إغلاق ثانٍ أسفل (`btnFooterClose`) | قالب `SPECIAL` الموثّق في §4.6 — تُنقل إلى «أوامر الشاشة» أعلى (`W6`) |
| 9 | **`frmPOS`** | `lblMode` 12 Bold (30px) · `gbToolbar` 85 · أزرار 46 · `gbSalesCommands` إضافي | قالب `DOC` الفرعي §4.1-ب (مطابق في الجرد) |
| 10 | **`SPECIAL` مطابق بحسب القالب** | `frmLogin` · `frmInventoryBarcode` (`مطابق`) · `frmMain` (`مطابق (معفى)` بنص §2.49) | لا عمل — يُراجع مع أول مساس |

> **ملاحظة دقة:** الأمثلة أعلاه **تطابق سجل الجرد `TASK-080`** (أرقام `G1`/`G2` والتوزيع مأخوذة منه) — وأي تعارض بين هذا القسم والجرد يُحسم **للجرد** ثم يُصحَّح هنا.

---

## 8. بوابة القبول والتحقق

### 8.1 معايير القبول (لا تُقبل شاشة إلا بها)

| # | المعيار | كيف يُتحقق |
|---|---|---|
| 1 | **البنية البصرية والترتيب** حسب قالب عائلتها (§4) | فتح الشاشة وعدّ الكتل من أعلى لأسفل + مقارنتها بالقالب |
| 2 | **الحاويات القياسية بأسمائها** (`tlpRoot` · `pnlContent` · `lblMode` · `gbToolbar`+`flpToolbar` · `gbFilter` · `pnlSummary` · `pnlGrid` · `pnlFooter` تلميح فقط) | قراءة `*.Designer.cs` + المصمّم |
| 3 | **ترتيب الأزرار RTL** (§5.2) وقيم اللون بمفاتيحها (§5.3) وخط `Tahoma` وحقول بيضاء (§5.4) | مقارنة الشاشة بالمرجع `frmAddUpdateSalesInvoice` |
| 4 | **لا تغيير منطق ولا أسماء أزرار/عناصر/أحداث/نصوص وظيفية** — توحيد شكل وترتيب فقط | `git diff` محدود + مراجعة |
| 5 | **بناء 0 Errors** بعد كل موجة إن تغيّر كود | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` |
| 6 | **`RULE-N55`/`N137`** (لا صندوق داخل صندوق/فارغ · لا أزرار سفلية) و**`RULE-N254`** (عمود «الرقم» = `Id`) عند انطباقهما | فحص المصمّم + الشبكة |
| 7 | **اختبار المالك اليدوي** (المسار السعيد + الحالات + عدم كسر سلوك) | قائمة الاختبار اليدوي في تقرير التسليم (`RULE-N116`/`N119`) |

> **سياسة الاختبارات:** `docs/GOVERNANCE/TESTING-AND-QUALITY-POLICY.md` (`backend-architect`/`implement-agent` للاختبارات الآلية المخوّلة، والمالك وحده لاختبار واجهة WinForms).

### 8.2 مراحل التنفيذ (بعد اعتماد المالك)

| المرحلة | العمل | المخرج | البوابة |
|---|---|---|---|
| **0 — مواصفة (الحالية)** | هذه الوثيقة + سجل الجرد `TASK-080` (موجود — 72 شاشة: 44 مطابق + 28 فجوة) | `docs/design/SCREEN-LAYOUT-LAW.md` + `docs/TASKS/TASK-080-screen-layout-manifest.md` | **اعتماد المالك** |
| **1 — الشاشة التجريبية** | تطبيق القالب على **شاشة تجريبية واحدة** (المرجع `frmAddUpdateSalesInvoice` — تُعلَن في brief الموجة) حتى 100% | شاشة واحدة مطابقة + قائمة اختبار يدوي | **شهادة المالك 100%** (`RULE-N184`) |
| **2 — الموجات** | تعميم على بقية الشاشات **بموجات ≤ 4 وكلاء** (`RULE-N157`/`N156`) — ملف مغلق لكل شاشة · بناء 0 Errors بعد كل موجة | دفعات مكتملة + تحديث الجرد | إغلاق كل موجة بموافقة المالك (`RULE-N232`/`N241`) |
| **3 — التوثيق والإغلاق** | تحديث `AGENTS.md §2.52`/الجرد + commit مستقل لكل موجة + تقرير بالمسار الرسمي | `AGENTS.md` محدَّث + `local == origin` | موافقة المالك على الرفع |

**قواعد ملزمة لكل الموجات:**
- **لا تعميم قبل شهادة الشاشة التجريبية** (`RULE-N184`) — ولا «إصلاح كل الشاشات» في شريحة واحدة.
- **كل شاشة شريحة مستقلة بوكيل واحد** (`RULE-N156`) — ملفاتها المغلقة: `frm*.cs` (عند الحاجة فقط) + `frm*.Designer.cs`، و**بلا** `.resx`/`Helpers/**`/`Services/**`/الباك-إند.
- **المرجع البصري محفوظ:** `frmAddUpdateSalesInvoice`؛ لا يُعاد ترتيب أزرارها الدلالية ولا حذف كتلتها.
- **أي غموض وسط العمل ⇒ توقف وسؤال المالك** (`RULE-N229`/`RULE-N243`).

---

## 9. الأسئلة المفتوحة وقرارات المالك

| # | السؤال/القرار | الحالة |
|---|---|---|
| 1 | اعتماد القيم الموسومة **«مقترح للاعتماد»** في §6 (ارتفاع `lblMode` 42 · خط 14 Bold · `gbToolbar` 83 · `flpToolbar` Padding `(6,0,6,0)` وارتفاع 52 · الأزرار 40 وMargin `(6,4,6,4)` · `gbFilter` Padding 8) | **بانتظار قرار المالك** |
| 2 | عنوان صندوق الأوامر: توحيده إلى «أوامر الشاشة» لكل الشاشات (وإبقاء «أوامر التقرير» للتقارير) | **مقترح** — بانتظار التأكيد |
| 3 | الشاشة التجريبية لموجة التطبيق: الجرد اقترح `frmPasswordChange` (DIALOG) · `frmCRUDUnitMaster` (MASTER) · `frmInventoryFifo` (LIST) — تأكيد المالك | **بانتظار قرار المالك** |
| 4 | نقل أزرار `SPECIAL`/`DIALOG`/`LIST` السفلية (`G1` — 12 شاشة) إلى «أوامر الشاشة» أعلى | **محسوم بـ`RULE-N255`** — التنفيذ في الموجات بعد الاعتماد |
| 5 | `frmPOS`: عائلة `DOC` — **مطابق لتصنيف الجرد** | **مثبَّت في الجرد** |
| 6 | شاشات `SPECIAL` المعفاة/المطابقة (`frmLogin` · `frmMain` معفى · `frmInventoryBarcode`) — إبقاء قالبها الثابت | **مطابق للجرد** — يُراجع عند أول مساس |

---

## 10. الإحالات

- `AGENTS.md §2.52` (`RULE-N255`) — قانون توحيد تصميم الشاشات (القاعدة المختصرة · يحيل إلى هنا).
- `AGENTS.md §2.34` (`RULE-N135`…`N138`) — ترتيب وتجميع أجزاء الشاشة (الأساس القائم).
- `AGENTS.md §2.49` (`RULE-N247`…`N249`) — إطار النافذة وتوسيط عمود المحتوى (`tlpRoot`/`pnlContent`).
- `AGENTS.md §2.51` (`RULE-N254`) — عرض معرّف قاعدة البيانات في الشبكات.
- `AGENTS.md §2.19`/§2.40 — لوحة الألوان وقواعد التغيير (المصدر: `ThemePalette`/`GreenThemeHelper`).
- `docs/TASKS/TASK-080-screen-layout-manifest.md` — سجل الجرد التفصيلي الموجود (EMP-008 — 72 شاشة: 44 مطابق + 28 فجوة؛ المصدر الحاكم لتصنيف العائلات وأرقام `G1`…`G4`).
- `docs/design/README.md` — قواعد مجلد التصميم (`EMP-003`).

---

*لم يُكتب أي كود منتج ولا أي اختبار آلي في هذه المرحلة (المرحلة 0 = وثيقة تصميم فقط).*
