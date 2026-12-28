# TASK-093 · S02-G2 (`PRODUCTS-AND-MASTER`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S02-G2` — `G2-PRODUCTS-AND-MASTER` |
| النوع | فحص كود (قراءة فقط) + موجة إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`awaiting-owner`** — بانتظار اختبار المالك اليدوي (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. الشاشات السبع (النطاق — مُبلَّغ)

`frmCRUDCategoryMaster` · `frmCRUDUnitMaster` · `frmCRUDWarehouseMaster` · `frmCRUDCProductMaster` · `frmCRUDCProductUnitMaster` · `frmImportProductsExcel` · `frmProductSelection`

## 2. الفحص — 5 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false`)

| الفحص | المجال | الحكم | Blocker | Major | Minor |
|---|---|---|---|---|---|
| A | التصنيفات / الوحدات / المستودعات | `PASS WITH NOTES` | 0 | 2 | 11 |
| B | `frmCRUDCProductMaster` + `ProductService` | `FAIL` | **1** | 2 | 7 |
| C | `frmCRUDCProductUnitMaster` + `ProductUnitService` | `PASS WITH NOTES` | 0 | 2 | 6 |
| D | `frmImportProductsExcel` + `ProductImportService` | `FAIL` | **1** | 3 | 11 |
| E | `frmProductSelection` + القواعد العابرة | `PASS WITH NOTES` | 0 | 1 | 5 |
| **الإجمالي** | **2 FAIL · 3 PASS WITH NOTES** | | **2** | **10** | **40** |

## 3. أبرز العيوب (Blocker / Major — مُبلَّغة، بلا نسخ كود)

| # | الشدّة | العيب | الفحص |
|---|---|---|---|
| 1 | Blocker | `ProductService.MapToDto` لا يمرّر `CurrentStock` ولا `Include` لـ`WarehouseStocks` ⇒ كل الأصناف مخزونها **0** | B |
| 2 | Blocker | أعمدة `dgvPreview` في `frmImportProductsExcel.Designer.cs` مُعلَنة بلا إنشاء/إضافة مع `AutoGenerateColumns=false` ⇒ شبكة معاينة بلا أعمدة | D |
| 3 | Major | لا فحص لتكرار اسم الصنف (فرع `DuplicateEntry` ميت) | B |
| 4 | Major | تسلسل الإنشاء غير ذرّي + `Success` بعد تحذير فشل الوحدة (و`DuplicateBarcode` غير مُعاد) | B |
| 5 | Major | لا فحص تكرار `(ProductId, UnitId)` في الخدمة | C |
| 6 | Major | حذف الوحدة الأساسية غير محمي في الخدمة/الكيان | C |
| 7 | Major | تعطيل مخزن فيه مخزون/افتراضي غير محجوب | A |
| 8 | Major | منطق `IsActive` داخل `DirectCategoryService` بحفظين غير ذرّيين | A |
| 9 | Major | `ProductImportService` مسار ميت (صفر مستدعين · كامن: `trackExpiry:false` · بلا فحص باركود · `catch` داخل المعاملة) | D |

## 4. موجات الإصلاح (تعديل فقط — `RULE-N270` · 5 وكلاء متوازون بملفات منفصلة)

> قوائم الملفات المغلقة لا تُنسخ في السجل (`RULE-N174`) — مصدرها بطاقة التوجيه/أمر التنفيذ؛ العمود أدناه وصفي مختصر (الأعداد من التكليف).

| الموجة | المجموعة | الملفات (وصف) | أهم إصلاح |
|---|---|---|---|
| `G2-F1` | Backend | 8 ملفات — 5 خدمات BLL + `Product.cs` + `ProductCategoryRequests.cs` + `DirectCategoryService.cs` | `CurrentStock`/`WarehouseStocks` · تكرار الاسم والباركود · حراسة حذف الوحدة الأساسية · تعطيل المخزن · ذرّية `IsActive` |
| `G2-F2` | شاشات التصنيفات/الوحدات/المستودعات | 3 ملفات | معالجة Major فحص A + الملاحظات |
| `G2-F3` | شاشتا الأصناف ووحدات الصنف | 2 ملف | معالجة Major فحص B/C + الملاحظات |
| `G2-F4` | الاستيراد + `ExcelTemplateStyleHelper` | 3 ملفات | إنشاء/إضافة أعمدة `dgvPreview` + معالجة Major فحص D |
| `G2-F5` | المنتقي | 2 ملف | معالجة Major فحص E + الملاحظات |

## 5. المراجعة المستقلة (5 مراجعين)

| الموجة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| `F1` | `FAIL` | 0 / 1 / 5m | Major: `category.Update` قبل فحص «مرتبط بأصناف» ⇒ `ChangeTracker` معلّق |
| `F2` | `PASS WITH NOTES` | 0 / 0 / 4m | — |
| `F3` | `PASS WITH NOTES` | 0 / 0 / 3m | — |
| `F4` | `FAIL` | 0 / 1 / 4m | Major توثيقي: تعليق `WriteHeaderRow` يصف سلوكاً لم يعد موجوداً |
| `F5` | `PASS WITH NOTES` | 0 / 0 / 4m | — |
| **الإجمالي** | | **0 / 2 / 20m** | |

## 6. موجة الملاحظات `R1–R5` (كلها أُصلحت)

| الملاحظة | الموجة | ما أُصلح |
|---|---|---|
| `R1` | `F1` | نقل الفحص قبل `Update` · `FirstOrDefaultIgnoreFiltersAsync` · حارس افتراضي في `PermanentDeleteAsync` · حارس تعطيل وحدة · `catch` عام · حارس وحدة أساسية موجودة |
| `R2` | `F2` | مسح كل أعلام `_ValidateFieldLengths` · حذف `_editId` المكرر |
| `R3` | `F3` | استعادة المؤشر السابق · `async void` لمعالجي الحفظ · إعادة الكومبو + `Info` |
| `R4` | `F4` | تصحيح التعليقين · ثابت `GeneratedBarcodeMessage` · `_LooksLikeExampleRow` |
| `R5` | `F5` | نقل سطر `Cursor` داخل `try` |

- **مراجعة تفاضلية بعدها:** `PASS WITH NOTES` — `0 B · 0 M · 4 m` · ثم تنظيف سطرين في `frmCRUDCProductMaster` (حذف كتلة اختيار أولى بلا أثر · نص `Info` يراعي الفراغ).

## 7. الأدلة (مُبلَّغة — لا أمر تنفيذ في جلسة EMP-008 · `RULE-N196`)

- البناء المركزي الواحد `--no-incremental` بمجلد مؤثرات مشترك `ss-artifacts`: **`0 Error(s) / 85 Warning(s)`** — انخفاض 17 عن **102** السابقة (التفسير: حقول أعمدة `dgvPreview` السبعة عشر كانت `CS0169` بلا استخدام فزال التحذير).
- الاختبارات بعد البناء (`--no-build`): **`Failed: 0 · Passed: 185 · Total: 185`**.
- أُعيد البناء بعد تنظيف السطرين بنفس الأرقام: **`0 Errors / 85 Warnings` · `185/185`**.

## 8. ملاحظات مؤجّلة مقصودة (Minor — لا تُغلق الشريحة)

1. `ProductImportService` مسار ميت (تنظيف/أرشفة بقرار مستقل — `RULE-N102`).
2. لا معاملة تجمع إنشاء الصنف + وحدته الأساسية (تعافٍ أفضل-جهد في الاستيراد).
3. أعمدة التدقيق «أنشأه/آخر تعديل» فارغة (اسم المستخدم لا يُمرَّر — عابر لـ`G2`).
4. `txtSearch_KeyPress` باقٍ في 8 شاشات أخرى.
5. `btnSetDefault_Click` بلا حارس نشاط (دفاع بعمق).
6. `frmCRUDCategoryMaster.Designer.cs` حقول أعمدة ميتة.
7. `frmCRUDUserMaster`/`frmCRUDCashBoxMaster`/`frmCRUDCProductUnitMaster` بلا احتياط تصفية بعد إعادة التنشيط.
8. تسميات `lblCode` في مصمّمات الثلاثة.
9. عناوين مفاتيح في تقريرين (`frmStockBalanceReport:144` · `frmSalesByCategoryReport:77`).
10. تحذير `MultipleCollectionIncludeWarning` في `ProductService.GetAllAsync` (أداء).
11. تكرار اسم الصنف عبر `AnyAsync` المفلتر لا يشمل المعطّل (لا فهرس فريد).
12. `WarehouseService.PermanentDeleteAsync` بلا `catch` عام.
13. نص تحذير `frmProductSelection` «غير محدّثة» بعد صيرورة الكميات 0 (قرار مالك).
14. `_EnrichBreakdownAsync` تسلسلي حتى 300 نداء (أداء).
15. توافق Mock: الـMocks لا تطبّق الرفضات الجديدة (`RULE-N231`).
16. `clsDialogs.Warning` في التصنيفات مقابل رفض داخلي في الشقيقتين (قائم).
17. تحذيرات `CS8618/CS8600` قائمة في ملفات الشاشات (غير مانعة).
18. سجل `docs/QUALITY/**` (ملك وكيل آخر — لم يُسجَّل بعد).

## 9. الخطوة التالية

- **اختبار المالك اليدوي لـ`G2`:** `docs/QUALITY/MODULES/G2-PRODUCTS-AND-MASTER/MANUAL-CHECKLIST.md` **فارغ** (مقيس سابقاً: 8 أسطر جدول بلا بنود) ⇒ القائمة المشتقة (MEL) من محادثة المدير.
- ثم `commit`/`push` (بياناته يضيفها المدير بعد الرفع — لا `git` في جلسة EMP-008).
- **لا انتقال إلى `G3` قبل نتيجة المالك.**

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S02-G2` — `awaiting-owner` (بانتظار اختبار المالك اليدوي).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز فحص الكود (5 فحوصات) + موجات الإصلاح `G2-F1–F5` و`G2-R1–R5` + مراجعة مستقلة + إعادة مراجعة تفاضلية + بناء/اختبارات خضراء (مُبلَّغة) · بقي: اختبار المالك اليدوي + `commit`/`push`.
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `docs/TASKS/TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** لم يُنفَّذ بعد (يُضاف بعد الرفع — يضيفه المدير).
- **الفحوص والبناء:** بناء `--no-incremental` = `0 Error(s) / 85 Warning(s)` · اختبارات `185/185` (مُبلَّغة) · مراجعات مستقلة 5 (نتائجها في §5) + مراجعة تفاضلية (`0/0/4m`).
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **لم يُنفَّذ — بانتظار** (القائمة فارغة؛ MEL في محادثة المدير).
- **قرارات المالك الحرفية + التاريخ:** لا قرارات مالك جديدة في هذه الشريحة (نُقل المُبلَّغ فقط — 2026-12-28).
- **الفجوات المؤجلة:** §8 (ثماني عشرة ملاحظة Minor مقصودة).
- **تحذيرات للمحادثة التالية:** `MANUAL-CHECKLIST.md` فارغ ⇒ استخدم MEL · لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك + اعتماد رفع مكتوب · لا انتقال إلى `G3` قبل نتيجة المالك.
- **الخطوة التالية المقترحة:** اختبار المالك اليدوي لـ`G2` ثم `commit`/`push` ثم الانتقال إلى `G3`.
