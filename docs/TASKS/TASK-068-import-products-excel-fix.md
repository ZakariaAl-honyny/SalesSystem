# TASK-068 — إصلاح شاشة استيراد الأصناف من Excel (عدم الفتح + تحديث قالب وطريقة الإدخال + دعم الرصيد الافتتاحي)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-068` |
| العنوان | إصلاح شاشة استيراد الأصناف من Excel (عدم الفتح + تحديث قالب وطريقة الإدخال + دعم الرصيد الافتتاحي) |
| الحجم | `M` (3 ملفات: شاشة + مصمّم + مساعد مشترك — والحساسية ترفعها إلى `M` وفق `docs/TASKS/README.md` §2.1) |
| الطبقة | **UI فقط** — بلا باك-إند · بلا Mock · بلا Models/DataAccess/Business/Program.cs/Migrations |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — ✅ التنفيذ + البناء (**0 Error(s) / 77 Warning(s)**) + المراجعة المستقلة (0 Blocker · 1 Major · 9 Minor + Security Pass 0B/0M/1m ← أُغلقت الملاحظات) — ⏳ **بانتظار اختبار/اعتماد المالك وموافقة الرفع** (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | حساسة — تلامس مسار إنشاء أصناف وترحيل بضاعة أول المدة عبر العقود المكتبية القائمة (`IProductDesktopService` · `IInventoryAdjustmentDesktopService` · `IWarehouseDesktopService`) — بلا تعديل باك-إند — وموافقة المالك قبل commit/push |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) لملفّي الشاشة (`Screens/Products/Forms/frmImportProductsExcel.cs` + `frmImportProductsExcel.Designer.cs`) · و`EMP-005` (`implement-agent`) لملف المساعد المشترك (`Global Classes/clsInputFeedback.cs`) — مالك واحد لكل ملف (`RULE-N158`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم (مهمة حساسة) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-22 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Global Classes/clsInputFeedback.cs` + تقرير تسليم في المحادثة لـEMP-001 يُسجَّل في `docs/TASKS/TASK-068-import-products-excel-fix.md` §11 و`docs/TASKS/INDEX.md` عبر EMP-008 |

## 1. الهدف / المشكلة
إصلاح شاشة استيراد الأصناف من Excel (`frmImportProductsExcel`) ومشكلة عدم فتحها في مصمم Visual Studio، وتنظيف بيت التلميحات المشترك (`clsInputFeedback`) من تسريب مستمعي الإغلاق، وتحديث قالب الاستيراد وطريقة الإدخال إلى حقول الصنف والوحدة الأساسية الحالية مع دعم كامل للرصيد الافتتاحي — **بلا أي تعديل على الباك-إند** (الاعتماد على العقود المكتبية القائمة فقط).

### المشكلات الثلاث (المقيسة/المُبلَّغة)
1. **عدم الفتح في المصمّم:** شاشة `frmImportProductsExcel` لا تفتح في مصمم Visual Studio (لا يوجد مُنشئ تصميم بلا وسائط — parameterless).
2. **`ObjectDisposedException` متكرر:** تلميحات `clsInputFeedback` المشتركة لا تُنظَّف عند إغلاق النموذج فتُطلق `ObjectDisposedException` متكرراً بعد رفض حقل مطلوب وإغلاق الشاشة.
3. **قالب وطريقة إدخال قديمان:** أعمدة بترتيب ثابت، حقول ثابتة (`Description="استيراد Excel"` · `ReorderLevel=10` · `TrackExpiry=false`)، حظر كامل عند وجود كمية افتتاحية > 0، عدم فحص تكرار الباركود بعد الاكتمال، أرقام خاطئة تُحوَّل صمتاً إلى صفر، غياب تنسيق المعاينة، غياب `gbFilter` القياسي.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.8 (Desktop WinForms) · §2.12 (UI Conventions) · §2.18 (Keyboard & Focus) · §2.19 (Palette) · §2.21 (New Form DoD) · §2.22 (Filter Group Standard) · §2.27 (Mandatory Helpers) · §2.28 · §2.30 (Code Doctrine) · §2.34 (Layout Order & Grouping) · §2.35 (Runtime == Design Colours) · §2.36 (Entry Mode Standard) · §2.38/§2.39 (Required Field Feedback + Pilot Gate) · §2.45 (Direction & Quick Question Protocol) — وتحديداً `RULE-N204` (صيغة الألوان `Convert.ToInt32` في المصمّم)
  - `docs/team/DIRECTION-PROTOCOL.md`
  - `docs/TASKS/TASK-067-screen-code-review-sweep.md` · `docs/TASKS/TASK-031-remove-product-barcode.md` · `docs/TASKS/TASK-021-remove-productprices-v1.md` · `docs/TASKS/TASK-032-remove-minsaleprice.md` (سياق تاريخ الشاشة)
  - العقود المكتبية القائمة (قراءة فقط — بلا تعديل): `IProductDesktopService` · `IInventoryAdjustmentDesktopService` · `IWarehouseDesktopService` · `IProductCategoryDesktopService`/`IUnitDesktopService` (حسب ما تستهلكه الشاشة حالياً) وDTOs الخاصة بها
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  - `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.cs` ← `EMP-004` (`ui-agent`)
  - `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.Designer.cs` ← `EMP-004` (`ui-agent`)
  - `SalesSystem/SalesSystem.Desktop/Global Classes/clsInputFeedback.cs` ← `EMP-005` (`implement-agent`)

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل
- **عدم فتح المصمّم:** إضافة مُنشئ تصميم خاص بلا وسائط (parameterless) وضبط المصمّم وفق `RULE-N204` (صيغة `Color.FromArgb(Convert.ToInt32(…), …)`) وإعادة `MaximizeBox = false`.
- **تنظيف `clsInputFeedback`:** إصلاح تنظيف التلميحات والمؤقّتات المشتركة عند `control.Disposed` (إلغاء الاشتراكات/المؤقّتات عند إغلاق النموذج) لمنع `ObjectDisposedException` بعد رفض حقل مطلوب وإغلاق الشاشة.
- **قالب Excel وأعمدة المعاينة/التحقق:** تحديث القالب والأعمدة إلى حقول الصنف والوحدة الأساسية الحالية:
  - الاسم · التصنيف · الوحدة الأساسية · باركود الوحدة · سعر التكلفة · سعر التجزئة · سعر الجملة · الخصم المسموح · نقطة إعادة الطلب · الصنف ينتهي؟ · نقطة التنبيه بالانتهاء · العنوان في المخزن · الاسم الأجنبي · ملاحظات · الكمية الافتتاحية · تاريخ الانتهاء
  - قراءة الرؤوس **بالاسم** (لا بالترتيب الثابت) مع دعم أسماء القالب القديمة.
- **دعم كامل للرصيد الافتتاحي:** اختيار مخزن في الشاشة (إلزامي عند وجود كمية > 0) وتاريخ انتهاء إلزامي عند `TrackExpiry`، ثم إنشاء وترحيل تسوية «بضاعة أول المدة» عبر `IInventoryAdjustmentDesktopService` و`IWarehouseDesktopService` **القائمين** — وإزالة الحظر الحالي `_openingStockBlocked`.
- **القواعد (رفض عربي بلا كتابة):** رفض التصنيف غير المسجل · رفض اسم الصنف المكرر في الملف أو الموجود بالنظام (استيراد إضافة فقط) · رفض الوحدة غير المسجلة · رفض الباركود المستخدم لوحدة أخرى.
- **إصلاح أخطاء الحفظ والتحقق:** عدم تحويل القيم غير الرقمية إلى صفر · فحص تكرار الباركود داخل الملف · `_SetBusy` موحّد · تأكيد قبل الاعتماد · عدم إعادة إرسال الصفوف الناجحة · تعطيل الصنف تلقائياً إن فشلت وحدته بعد إنشائه.
- **تحسين الواجهة:** `gbFilter` قياسي (`cbFilterBy` + `txtFilterValue` + `cbStatus` + `btnClearFilters` + `btnToggleFilters`) · شريط ملخص (`pnlSummary`) · تنسيق أعمدة الشبكة بـ `GridFormatHelper` · ToolTip اختصارات الأزرار · تحديث `lblMode` بالمراحل.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. النطاق **UI فقط** — أي نقص في عقد مكتبي قائم يُبلَّغ لـEMP-001 ولا يُعدَّل.

## 4. مخرج العمل المطلوب (المسار)
- تعديل الملفات الثلاثة المغلقة (§2) فقط.
- تقرير تسليم في المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · نتيجة البناء (`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` = 0 Errors) · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`).
- EMP-008 يسجّل تقرير التسليم في `TASK-068` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.Business/**` · `SalesSystem/SalesSystem.DataAccess/**` · `SalesSystem/SalesSystem.Models/**` · `SalesSystem/SalesSystem.DTO/**` · `SalesSystem/SalesSystem.Common/**`
- `SalesSystem/SalesSystem.Desktop/Services/**` (بما فيها `Mock/**` و`Direct/**` و`Interfaces/**`) · `SalesSystem/SalesSystem.Desktop/Program.cs`
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` (`RULE-N216`) — أي إنشاء/تعديل/حذف ترحيل أو أمر `dotnet ef` ممنوع على الوكلاء
- أي شاشة أخرى أو Control أو Helper آخر غير الملفات المغلقة
- `SalesSystem/SalesSystem.Tests/**` وأي اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`)
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001) ولا تعديل `.opencode/**` أو `opencode.json`
- `git add` / `commit` / `push` (لا إلا بموافقة مالك مكتوبة مسجَّلة في §8 أولاً)
- أي عمل غير مذكور في §3

## 6. معايير القبول القابلة للتحقق
> **حالة التسليم:** التنفيذ مكتمل كودياً · البناء **0 Errors / 77 Warning(s)** · مراجعة مستقلة **0 Blocker** مع إغلاق الـMajor وكل الـMinor · **يبقى التحقق التشغيلي (فتح المصمّم + الاختبار اليدوي) مسؤولية المالك** — `AGENTS.md §2.31`.
- [x] **بناء 0 Errors** — `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 77 Warning(s)** (مُقاس من المدير بعد الموجة الأولى وبعد إصلاح ملاحظات المراجعة).
- [ ] **شاشة `frmImportProductsExcel` تفتح في مصمم Visual Studio** — التسليم: أُضيف مُنشئ تصميم parameterless + إصلاح المصمّم (`RULE-N204` · `MaximizeBox=false` · `txtFilePath.TabStop=false` · `gbFilter` بلون `(170,220,170)`) — **لم يُتحقق فعلياً بفتحها في مصمّم VS** (يبقى للمالك).
- [ ] **لا `ObjectDisposedException`** عند إغلاق الشاشة بعد رفض حقل مطلوب — التسليم: أُصلح تنظيف `clsInputFeedback` عند `control.Disposed` — **التحقق التشغيلي بيد المالك**.
- [x] **قالب Excel بالحقول الجديدة** — 16 رأساً + ورقة تعليمات + قراءة بالرأس مع aliases للقالب القديم (يشمل الاسم · التصنيف · الوحدة الأساسية · باركود الوحدة · التكلفة · التجزئة · الجملة · الخصم المسموح · نقطة إعادة الطلب · الصنف ينتهي؟ · نقطة التنبيه بالانتهاء · العنوان في المخزن · الاسم الأجنبي · ملاحظات · الكمية الافتتاحية · تاريخ الانتهاء).
- [x] **استيراد صف كامل** يُنشئ الصنف ووحدته الأساسية وأسعاره؛ وإن حمل كمية > 0 يُنشئ ويرحّل **تسوية «بضاعة أول المدة»** (`Opening`) بالمخزن المختار (الإلزامي عند وجود كمية > 0) وتاريخ الانتهاء إلزامي عند `TrackExpiry` — عبر `IInventoryAdjustmentDesktopService` و`IWarehouseDesktopService` القائمين — مع حذف الحظر القديم `_openingStockBlocked` وإزالة القيم الثابتة القديمة (`Description`/`ReorderLevel=10`/`TrackExpiry=false`).
- [x] **رفض الصفوف المخالفة عربياً دون كتابة:** تحقق كامل (اسم/تصنيف/وحدة/باركود · أرقام غير رقمية · قيم سالبة · تواريخ · تكرار داخل الملف وضد النظام · الباركود المستخدم لوحدة أخرى).
- [x] **إصلاحات الحفظ والتحقق:** لا تحويل صامت للقيم غير الرقمية إلى صفر (قراءة النص العشري الصريحة) · فحص تكرار الباركود داخل الملف · `_SetBusy`/`_UpdateButtonsState` موحّد · تأكيد قبل الاعتماد · عدم إعادة إرسال الصفوف الناجحة · تعطيل الصنف تلقائياً إن فشلت وحدته بعد إنشائه.
- [x] **تحسينات الواجهة:** `gbFilter` قياسي (`cbFilterBy` + `txtFilterValue` + `cbStatus` بخيارات 3 + `btnClearFilters` + `btnToggleFilters`) + `FilterPanelHelper` · شريط ملخص مع `incompleteCount` المصحَّح · تنسيق أعمدة الشبكة بـ `GridFormatHelper` وتنسيق `TrackExpiry` («نعم/لا») · ToolTip اختصارات · تحديث `lblMode` بالمراحل.
- [x] **0 Blocker** في مراجعة `EMP-006` المستقلة — الجولة الأولى **0 Blocker · 1 Major · 9 Minor** + Security Pass **0B/0M/1 Minor** ← أُصلح الـMajor (الإغلاق التلقائي عبر `closeAfterSuccess` بعد `finally`) وكل الـMinor (لون `gbFilter` · نص `incompleteCount` · `_HasOpeningQuantity` للصالح فقط · حفظ المخزن المختار · توحيد الرفض على «خطأ» و`cbStatus` 3 خيارات · فحص المرشّح ضد باركودات المعاينة · `TabStop=false` · تنسيق `TrackExpiry` · قراءة النص العشري الصريحة) · قيد عدم الذرّية سُجِّل كملاحظة معروفة فقط.
- [x] صفر ملفات خارج القائمة المغلقة (§2) — المتغير 3 ملفات فقط، وسجل التسليم يذكر الأدلة. (ملاحظة: ملفات معدّلة سابقة/خارجية في working tree ليست من هذه المهمة: `frmAddUpdatePurchaseInvoice.cs/.Designer.cs/.resx` · `frmPOS.Designer.cs` · `frmCRUDCProductUnitMaster.Designer.cs`.)
- [x] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push — **commit/push لم يُنفَّذ، بانتظار موافقة المالك (`RULE-N232`)**.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط بعد التسليم (المهمة حساسة) |
| هل المهمة حساسة؟ | حساسة — تلامس مسار إنشاء أصناف وترحيل بضاعة أول المدة عبر العقود المكتبية القائمة (بلا تعديل باك-إند) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه في بطاقته) — لا تشغيل تطبيق ولا اختبارات ولا `dotnet ef` |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> لا اقتباس مالك مسجَّل بعد في هذه البطاقة — أُنشئت بتكليف EMP-001 (2026-12-22) واكتمل التنفيذ والبناء والمراجعة (2026-12-23).
> ⏳ **بانتظار:** اختبار المالك اليدوي واعتماده · وموافقته الكتابية المؤرخة قبل أي `commit/push` (سؤال «هل انتهينا؟ هل نرفع الآن؟» وفق `RULE-N232`) — **لا تُسجَّل موافقة قبل ورودها**.

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-22 | — | `OPEN` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-067` (تكليف EMP-001) |
| 2026-12-22 | `OPEN` | `PLANNED` | EMP-008 | استيفاء الحقول الكاملة + القائمة المغلقة (3 ملفات) + خارج النطاق + معايير القبول |
| 2026-12-22 | `PLANNED` | `IN_PROGRESS` | EMP-008 | بدء التنفيذ فوراً بتكليف EMP-001 — `EMP-004` (`ui-agent`) لملفّي الشاشة و`EMP-005` (`implement-agent`) لملف `clsInputFeedback.cs` (الحالة القانونية في `INDEX.md`: `in-progress`) |
| 2026-12-23 | `IN_PROGRESS` | `NEEDS_REVIEW` | EMP-008 | اكتمل التنفيذ والبناء (**0 Error(s) / 77 Warning(s)**) وسُلِّم للمراجعة المستقلة (`EMP-006`) |
| 2026-12-23 | `NEEDS_REVIEW` | `AWAITING_OWNER_APPROVAL` | EMP-008 | مراجعة مستقلة: **0 Blocker · 1 Major · 9 Minor** + Security Pass **0B/0M/1 Minor** ← أُصلح الـMajor وكل الـMinor وأُعيد البناء **0 Error(s) / 77 Warning(s)** · بانتظار اختبار/اعتماد المالك وموافقة الرفع (الحالة القانونية في `INDEX.md`: `awaiting-owner`) |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة (قراءة فقط) | `code-reviewer` (`EMP-006`) | **0 Blocker · 1 Major · 9 Minor** + Security Pass **0B/0M/1 Minor** | القيد الأمني: عدم الذرّية بين الصنف/الوحدة/تسوية أول المدة — قيد عقود مكتبية قائمة |
| 2026-12-23 | إغلاق ملاحظات المراجعة | فريق التنفيذ (`EMP-004` + `EMP-005`) | ✅ أُصلح الـMajor (الإغلاق التلقائي عبر `closeAfterSuccess` بعد `finally`) وكل الـMinor (لون `gbFilter` · نص `incompleteCount` · `_HasOpeningQuantity` للصالح فقط · حفظ المخزن المختار · توحيد الرفض على «خطأ» و`cbStatus` 3 خيارات · فحص المرشّح ضد باركودات المعاينة · `TabStop=false` · تنسيق `TrackExpiry` · قراءة النص العشري الصريحة) · البناء بعدها **0 Error(s) / 77 Warning(s)** | قيد عدم الذرّية سُجِّل كملاحظة معروفة فقط (الحل الجذري عقد مكتبي واحد بمعاملة — باك-إند، شريحة مستقلة بموافقة مالك) · ⏳ بانتظار اختبار/اعتماد المالك |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | إضافة مُنشئ تصميم parameterless + إصلاح المصمّم (`RULE-N204` · `MaximizeBox=false` · `txtFilePath.TabStop=false` · `gbFilter` بلون `(170,220,170)`) · إصلاح تنظيف `clsInputFeedback` عند `Disposed` لمنع `ObjectDisposedException` · قالب Excel جديد بـ16 رأساً + ورقة تعليمات وقراءة بالرأس مع aliases للقالب القديم · تحقق كامل (اسم/تصنيف/وحدة/باركود/أرقام غير رقمية/قيم سالبة/تواريخ/تكرار داخل الملف وضد النظام) · دعم الرصيد الافتتاحي عبر `IInventoryAdjustmentDesktopService` بنوع `Opening` مع اختيار مخزن وتاريخ انتهاء إلزامي عند `TrackExpiry` وكمية > 0 · حذف الحظر القديم · إزالة القيم الثابتة القديمة · `_SetBusy`/`_UpdateButtonsState` موحّد · `GridFormatHelper` وتنسيق `TrackExpiry` («نعم/لا») · `gbFilter` قياسي (`cbFilterBy`/`txtFilterValue`/`cbStatus`/`btnClearFilters`/`btnToggleFilters`) + `FilterPanelHelper` |
| الملفات المتغيرة | 3 ملفات ضمن القائمة المغلقة (§2) فقط: `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Products/Forms/frmImportProductsExcel.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Global Classes/clsInputFeedback.cs` — لا شيء خارجها لهذه المهمة |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 77 Warning(s)** (مُقاس من المدير: بعد الموجة الأولى 0/77 وبعد إصلاح ملاحظات المراجعة أُعيد البناء 0/77) · مراجعة مستقلة (`EMP-006`): 0B/1M/9m + Security Pass 0B/0M/1m ← أُغلقت الملاحظات عدا قيد عدم الذرّية |
| ما لم يُتحقق منه | فتح الشاشة فعلياً في مصمّم Visual Studio · اختبار يدوي للمالك · تشغيل التطبيق (الاختبار اليدوي مسؤولية المالك — `AGENTS.md §2.31`) · **commit/push لم يُنفَّذ** — بانتظار موافقة المالك (`RULE-N232`) |
| المخاطر / العوائق المفتوحة | إنشاء الصنف + وحدته + تسوية أول المدة **3 نداءات خدمات مستقلة غير ذرّية**؛ يُعوَّض الفشل بتعطيل الصنف/إلغاء مسودة التسوية، والحل الجذري عقد مكتبي واحد بمعاملة (باك-إند — شريحة مستقلة بموافقة مالك) · ملاحظة: ملفات معدّلة سابقة/خارجية في working tree ليست من هذه المهمة: `frmAddUpdatePurchaseInvoice.cs/.Designer.cs/.resx` · `frmPOS.Designer.cs` · `frmCRUDCProductUnitMaster.Designer.cs` — لا تُدرج ضمن نطاق `TASK-068` |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة `code-reviewer` (`EMP-006`) المستقلة — الجولة الأولى 0B/1M/9m + Security Pass 0B/0M/1m |
| مرجع تقرير EMP-008 ذي الصلة | — (هذه البطاقة) |

## 12. ملاحظات وروابط
- بطاقات ذات صلة: `TASK-067` (جولة مراجعة كود الشاشات — يشمل `frmImportProductsExcel` في B2) · `TASK-031` (إزالة `Products.Barcode` وسلوك باركود الوحدة) · `TASK-021` (إزالة `ProductPrices`) · `TASK-032` (إزالة `MinSalePrice`)
- حجم `M` وفق `docs/TASKS/README.md` §2.1: 3 ملفات (≤ 8) لكن الحساسية (أصناف + رصيد افتتاحي) ترفع الحجم إلى `M` على الأقل.
- الطبقة: **UI فقط** — القراءة من العقود المكتبية القائمة (`I*DesktopService`) بلا أي تعديل باك-إند.
- ملكية الملفات (`RULE-N158`): `EMP-004` لملفّي `frmImportProductsExcel.cs`/`.Designer.cs` · `EMP-005` لملف `Global Classes/clsInputFeedback.cs`.
- البروتوكول: `docs/team/DIRECTION-PROTOCOL.md` · القالب: `docs/team/TASK-CARD-TEMPLATE.md`
