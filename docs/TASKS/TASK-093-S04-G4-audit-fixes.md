# TASK-093 · S04-G4 (`INVENTORY-AND-OPENING`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S04-G4` — `G4-INVENTORY-AND-OPENING` |
| النوع | فحص كود (قراءة فقط) + موجة إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — نتيجة اختبار المالك اليدوي ✅ مقبولة (2026-12-28) — بدأت شريحة `S05-G5` (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (6 شاشات + تقريران — حسب `SLICE-CARD` G4 · مُبلَّغ)

- **الشاشات الست:** `frmOpeningStock` · `frmImportOpeningStockExcel` · `frmListInventoryBatches` · `frmListInventoryTransactions` · `frmInventoryFifo` · `frmInventoryBarcode`.
- **التقريران:** `frmStockBalanceReport` · `frmInventoryReport`.
- **مسار الخدمات المغذّي:** `InventoryAdjustmentService` · `InventoryService` · `InventoryBatchService` · `FifoAllocationService` · `InventoryAdjustmentQuantity` · `FefoFifoOrder` · `Direct*` والواجهات المقابلة · `ExcelTemplateStyleHelper`/`ExcelCellReadHelper` · `ReportDtos`/`ReportRepository` (لعقد التقارير).
- **خارج النطاق:** `frmListInventoryAdjustments` و`frmAddUpdateInventoryAdjustment` (شريحة `G7`) · `frmLowStockReport` ومسار `GetLowStockReportAsync`.

## 2. الفحص — 5 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmOpeningStock` + مسار الرصيد الافتتاحي/الخصم (`RULE-N206…N212/N217/N225`) | `PASS WITH NOTES` | 0 | 1 | 8 |
| B | `frmImportOpeningStockExcel` + القالب (`RULE-N237/N238`) | `PASS WITH NOTES` | 0 | 0 | 8 |
| C | شاشات العرض الأربع (`Batches` · `Transactions` · `Fifo` · `Barcode`) | `FAIL` | 0 | 8 | 12 |
| D | تقريرا المخزون (`RULE-N208` · `TC-G4-004` · `RULE-N254`) | `FAIL` | 0 | 2 | 7 |
| E | المسح الشامل (DI · `RULE-N264` · `RULE-N254` · `RULE-N204` · كود ميت) | `PASS WITH NOTES` | 0 | 0 | 19 |
| **الإجمالي** | **2 FAIL · 3 PASS WITH NOTES** | | **0** | **11** | **54** |

## 3. أبرز عيوب الفحص (11 Major — مُبلَّغة، بلا نسخ كود)

1. فرع الخصم في `InventoryAdjustmentService.PostAsync` **لا ينادي `ValidateStockAsync` قبل المعاملة** (`RULE-N210`).
2. `GetAllTransactionsAsync` **بلا `Include(Lines)`** ⇒ الكمية `0.000` وتصفية «الوارد/الصادر» تُفرغ الشبكة.
3. **`ProductUnitName = null`** في `MapTransactionToDto` ⇒ بحث الصنف والتفاصيل معطوبان.
4. `GetMovementsAsync` **يتجاهل `productId`**.
5. العقد **بلا نطاق تاريخ** · التنبيه يكذب · `dtpFrom`/`dtpTo` لا يعيدان التحميل.
6. `frmInventoryFifo` **ترتيب محلي `OrderBy(Id)`** بدل `FefoFifoOrder` ⇒ «التالية للصرف» خطأ.
7. `AcceptButton = btnRefresh` + `WireEnterAsTab(this)` ⇒ `Enter` في حقل التصفية **يمحو التصفية ويعيد التحميل**.
8. **لا تفكيك هرمي للكميات** في الشاشات الأربع والتقريرين (`RULE-N208`).
9. `_SignedQuantity` **يجمع كميات سطور بوحدات مختلفة**.
10. `WarehouseId` **غائب** من `StockReportDto`/`frmInventoryReport` (`RULE-N254`).
- **إجمالي الـMajors: 11** (القائمة أعلاه أبرزها — توزيعها على الفحوصات في §2 مُبلَّغ).

> **ملاحظة مهمة (مقيسة ومُبلَّغة):** `RULE-N212` **مُصلَح فعلاً في الكود** (`InventoryService.cs:84` يُنشئ الرصيد بالكمية لا بصفر) — نص `AGENTS.md §2.7` وسجل `docs/Inventory.md` **متأخّران عن الكود** (انحراف توثيقي مُبلَّغ).

## 4. موجات الإصلاح (10 موجات متوازية — ملفات منفصلة · تعديل فقط `RULE-N270` · مُبلَّغة)

| الموجة | الوكيل | الملفات (وصف) | أهم إصلاح |
|---|---|---|---|
| `G4-F1` | backend-architect | `InventoryService.cs` · `IInventoryService.cs` · `InventoryAdjustmentService.cs` · `IInventoryDesktopService.cs` · `DirectInventoryService.cs` | تحقق `ValidateStockAsync` مسبق لسطور الخصم · `Include("Lines.ProductUnit.Unit")` · `ProductUnitName` · `productId` · إضافة `from`/`to` للعقدين والترشيح قبل الترقيم |
| `G4-F1m` | implement-agent | `MockInventoryDesktopService.cs` | مطابقة التوقيع + ترشيح زمني في الذاكرة (`RULE-N231` استثناء البناء) |
| `G4-F2` | ui-agent | `frmListInventoryTransactions.cs/.Designer.cs` + جديد `Helpers/InventoryMovementHelper.cs` | نداء `from/to` + حارس إعادة دخول + إعادة تحميل بالتاريخ + حذف التصفية المحلية + الكمية متعددة الوحدات + الاتجاه من النوع + الملخص يعدّ الحركات + حذف `KeyPress` الميت + «الرقم» في التفاصيل |
| `G4-F3` | ui-agent | `frmListInventoryBatches.cs/.Designer.cs` | `WireEnterAsTab(gbFilter, _PrimaryActionButton)` + `WireModeEnter` + `AcceptButton = _PrimaryActionButton()` (Enter لا يمحو التصفية) · تفكيك هرمي بكاش وحدات لكل صنف + عمود نصي · الرقمي مخفي · «عدد الأصناف» بدل جمع الكميات · `RowFilterHelper.DateRangeText` · فشل `RowFilter` يُبقي التصفية · «رقم الدفعة» في التفاصيل · عرض «رقم» 60 |
| `G4-F4` | ui-agent | `frmInventoryFifo.cs` | `FefoFifoOrder.OrderForDispatch` بدل الترتيب المحلي · «التالية للصرف» و«الأولوية» للدفعات المتاحة فقط · شارة FEFO/FIFO · تفكيك هرمي + عمود نصي · الإجمالي بالتفكيك · `RowPrePaint` يعيد وراثة النمط · `DataError` يسجّل |
| `G4-F5` | implement-agent | `DTO/ReportDtos.cs` · `DataAccess/Repositories/ReportRepository.cs` | `ReportUnitLevelDto(Factor, Name)` + `WarehouseId`/`UnitLevels`/`BaseUnitName` بإضافات في آخر الوسائط بقيم افتراضية (بلا كسر الـMock) + تعبئة في التقريرين + `BuildUnitLevels` |
| `G4-F6` | ui-agent | `frmStockBalanceReport.cs` · `frmInventoryReport.cs` | عمود «الكمية» نصّي غير مرتبط عبر `QuantityBreakdownHelper` (والرقمي «الكمية الأساسية» يبقى) · «رقم المخزن» عبر `ShowKeyColumn` · «عدد الأصناف» · «التكلفة» بدل «سعر الشراء» · `async void Load` بـ`try/catch` · `SaveFileDialog` بـ`using` |
| `G4-F7` | ui-agent | `frmOpeningStock.cs` | حذف المعالج الميت · رسالة «اختر المخزن» بدل الخروج الصامت · `using` للمنتقي · تقريب الكمية الأساسية المعروضة |
| `G4-F8` | ui-agent | `frmImportOpeningStockExcel.cs/.Designer.cs` | تقريب المعاينة · عمود «رقم الصنف» في المعاينة · حذف `gbFilter_Enter` · تقليص `MinimumWidth` (المجموع 1080 ≤ 1199) · تنبيه تأكيدي عند اختلاف اسم المخزن في القالب |
| `G4-F9` | ui-agent | `frmInventoryBarcode.cs/.Designer.cs` | حذف معالجين ميتين · حذف الحارس غير القابل للوصول · إزالة `SetError` المزدوج · تسمية «الاسم (الرقم)» |

## 5. المراجعات المستقلة (6 مراجعين بعد البناء الأول · مُبلَّغة)

| المراجع | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| `RA` | `PASS WITH NOTES` | 0 / 0 / 6m | — |
| `RB` | `FAIL` | 0 / **1** / 6m | Major: اتجاه 7/8 «من إشارة المجموع» باطل في الوضع الحقيقي — `Math.Abs(delta)` في الترحيل والإلغاء والسطر يرفض ≤ 0 ⇒ كل تسويات النقص «وارد» |
| `RC` | `FAIL` | 0 / **1** / 9m | Major: `CancelButton = btnClose` + `Esc → _ClearAllFilters` ⇒ `Esc` يُغلق الشاشة بدل مسح التصفية |
| `RD` | `PASS WITH NOTES` | 0 / 0 / 5m | — |
| `RE` | `PASS WITH NOTES` | 0 / **1** / 5m | Major: `DisplayIndex` لعمود «الكمية» يُضبط مرة واحدة فقط فينزاح بعد أي إعادة ربط |
| `RF` | `PASS WITH NOTES` | 0 / 0 / 6m | — |
| **الإجمالي** | | **0 B · 3 M · 37 m** | |

## 6. موجة الملاحظات `G4-R1…R5` (5 موجات · كلها أُصلحت · مُبلَّغة)

- **`R1` (الحركات + الـHelper):** حذف فرع الإشارة و`DirectionOf(byte, decimal?)` ⇒ **7/8 محايد دائماً** + عدّ «محايد» للملخص + `_PrimaryActionButton` يعيد `null` عند الشبكة + ترميم `wasInitializing` + `try/catch` لأزرار النطاق + الفشل لا يستبدل الصفوف + حذف `DirectionLabel` الميت + `ct` للتفاصيل.
- **`R2` (الدفعات):** تجاوز `ProcessDialogKey` بنمط `frmBackup` + حارس `_escapeInProgress` ⇒ `Esc` يمسح التصفية ولا يُغلق · حذف `KeyPress` وربطه · `dgvBatches.Enter/Leave ⇒ AcceptButton` · تسجيل فشل الوحدات وعزل استثنائها · تنبيه «القائمة ناقصة» عند فشل أصناف · تصحيح التعليق · `SortMode = NotSortable` لكل الأعمدة · توسيط «رقم».
- **`R3` (التقريران):** إعادة ضبط `DisplayIndex` في كل `FormatGrid` + «عدد الأصناف» `Distinct(ProductId)` + `Error ?? "…"` + `ToList()` مرة واحدة.
- **`R4` (FIFO):** `usesFefo` من الدفعات **المتبقية** فقط (`FefoFifoOrder.UsesFefo(orderedLayers.Where(b => !b.IsFullyConsumed), …)`).
- **`R5` (افتتاحي/استيراد/باركود):** حرس باركود فارغ قبل `ResolveBarcodeAsync` + `DefaultSelectionHelper.EnsureWarehouseSelected` + `using` محصور بـ`ShowDialog` + تصحيح تعليق `ProductId`.
- **مراجعة تفاضلية بعدها:** `PASS WITH NOTES` — **0 B · 0 M · 6 m**.

### موجة التنظيف اللاحقة للرفع `G4-R6…R11` (6 تعديلات · ملفات منفصلة · مُبلَّغة)
- **المنشأ:** بعد الرفع الأول (`push: adbf2a4..42702f9` · 9 كوميتات) وبطلب المالك «أصلح كل المشاكل قبل الاختبار الحقيقي» أُضيفت موجة تنظيف أخيرة: `G4-R6` (`frmInventoryFifo.cs/.Designer.cs`): `AutoEllipsis` + تلميح لـ«إجمالي الكمية المتبقية» · تصحيح نصوص المصمّم القديمة (`lblNote` · تلميح `dgvLayers` · «0» بدل «0.000») · `G4-R7` (`frmListInventoryTransactions.cs`): `dgvTransactions.Enter/Leave ⇒ AcceptButton` (نمط شاشة الدفعات) · `G4-R8` (`frmListInventoryBatches.cs/.Designer.cs`): `AllowUserToOrderColumns = false` + تثبيته بعد `Columns.Clear()` · فشل الصنف المحدد يعرض الرسالة ثم `return` بلا استبدال الشبكة · `G4-R9` (`frmImportOpeningStockExcel.cs/.Designer.cs`): توسيع `colMessage` (105→136 · `FillWeight` 14) بتقليص مقابل (مجموع `Width` = 1199 · `MinimumWidth` = 1080) + `ShowCellToolTips = true` + معالج `CellToolTipTextNeeded` لخلية «الملاحظة» وحدها · `G4-R10` (`frmInventoryBarcode.cs`): `lblMode` ورسالة الطباعة بصيغة «الاسم (الرقم)» · `G4-R11` (`DTO/Responses/InventoryBatchDto.cs`): `IsExpired` بـ`DateTime.Today` المحلي بدل `UtcNow` (grep: لا مستهلك يعتمد على UTC).
- **ملاحظة إضافية:** `FifoAllocationService.cs:262` يستعمل `DateTime.UtcNow` في `BatchStockInfo.IsExpired` (عضو مستقل — Minor مُسجَّل مؤجَّل).

## 7. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي متسلسل واحد** `--no-incremental` بمجلد مؤثرات مشترك `ss-artifacts`: **`0 Error(s) / 81 Warning(s)`** — مرتين: بعد موجات `F` وبعد موجات `R` — **لا زيادة تحذيرات**.
- **الاختبارات** بعد البناء (`--no-build`): **`Failed: 0 · Passed: 185 · Skipped: 0 · Total: 185`** — المرتان.
- **بعد موجتي `R6…R11` (مُبلَّغة):** بناء مركزي متسلسل واحد `--no-incremental` بمجلد مؤثرات مشترك `ss-artifacts`: **`0 Error(s) / 81 Warning(s)`** — في المرات الثلاث (بعد `F` · بعد `R` · بعد `R6…R11`) · اختبارات `--no-build`: **`Failed: 0 · Passed: 185 · Skipped: 0 · Total: 185`**.

## 8. ملاحظات مؤجّلة مقصودة (Minor — لا تُغلق الشريحة)

صيغة ألوان المصمّمات المختصرة (243 موضعاً في 6 ملفات · `RULE-N204`) · تكرار تحميل المخازن بين التقريرين (~50 سطراً) · تعريف «منخفض» في 4 بيوت (`<` مقابل `<= && > 0`) · «غير مصنف» مقابل فراغ · قراءتان لتكلفة الوحدة الأساسية · `ExportHelper` يقرأ `Value` لا `FormattedValue` · تكرار `BindBreakdownColumn` (~35 سطراً ×2) · الـMock لا يملأ الحقول الجديدة (`RULE-N231`) · `OrderForDispatch` يعيد علم `UsesFefo` من كل المجموعة (Helper مشترك) · «التالية للصرف» عبر كل المستودعات لا لكل مستودع · نصوص مصمّم FIFO قديمة تُستبدل وقت التشغيل · `lblTotalQtyValue` عرض 214 قد يُقتطع · `_product` يُسند قبل `await` · عمود «الملاحظة» في الاستيراد ضيق (~105) بلا تلميح · `F5`→تنزيل القالب في الاستيراد · رسم الباركود التوليدي · `lblMode`/رسالة الطباعة في شاشة الباركود بلا رقم · حرس الوحدات `IsActive` (اسم وحدة معطَّلة قديماً = «غير معروف») · تطبيع `page/pageSize` في الـMock لا BLL · `CreatedAt` UTC مقابل حدود محلية · `AddDays(1)` على أقصى سنة · الفحص المسبق لكل سطر لا تراكمياً (التراجع آمن) · تكرار عبارة «المخزون غير كافٍ» · معامل `isOpeningBatch` غير المستهلك في `FifoAllocationService` · مفتاح إقران إلغاء التخصيصات بلا معرّف السطر · `InventoryBatchDto.IsExpired` بـ`UtcNow` مقابل `DateTime.Today` · عمود «الكمية المستلمة» بلا تفكيك · تحميل الدفعات بلا `CancellationToken` (50 نداء) · `AllowUserToOrderColumns = true` في الدفعات · `AcceptButton` في شاشة الحركات بلا تفريغ عند الشبكة (نمط `frmListSales`) · مسار الفشل في الدفعات يستبدل الشبكة بجدول فارغ · `txtBarcode` صامت حين الملصق جاهز · `ShowRejectTooltip` المحلي للباركود · **`frmListCashBoxTransactions`** يحمل نفس عيب `Esc` (خارج النطاق — `G8`) · **انحراف توثيقي:** `AGENTS.md §2.7 RULE-N212` يصف عيباً مُصلَحاً في الكود · `docs/Inventory.md §12.5` بندان (#7 و#14) متأخّران عن الكود · تحذيرات `CS8601/CS8602/CS8618` قائمة في ملفات الشريحة (غير مانعة) · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر).
- **لا ترحيل جديد لهذه الشريحة** — الترحيل المعلَّق للمالك يخصّ `G8`.

## 9. الخطوة التالية

- **اختبار المالك اليدوي لـ`G4`:** `docs/QUALITY/MODULES/G4-INVENTORY-AND-OPENING/MANUAL-CHECKLIST.md` يحمل بنود الجولة السابقة (2026-12-26) — القائمة المشتقة الجديدة (MEL) تُسلَّم من محادثة المدير.
- ثم `commit`/`push` (بياناته يضيفها المدير بعد الرفع — لا `git` في جلسة EMP-008).
- **لا انتقال إلى `G5` قبل نتيجة المالك.**
- **نتيجة اختبار المالك لـ`G4` (2026-12-28):** **✅ مقبولة** — **نصّه الحرفي:** «بعد نجاح G4 ✅ ننتقل إلى G5 (PURCHASES) — لا قبلها.» (2026-12-28) — الحالة صارت `owner-accepted` وبدأت شريحة `S05-G5`.

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S04-G4` — `INVENTORY-AND-OPENING` — **`owner-accepted`** (2026-12-28).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز فحص الكود (5 فحوصات · `0 B · 11 M · 54 m`) + 10 موجات إصلاح `G4-F1–F9` و`F1m` + 6 مراجعات مستقلة (`0 B · 3 M · 37 m`) + موجات `G4-R1–R5` + مراجعة تفاضلية (`0 B · 0 M · 6 m`) + بناء/اختبارات خضراء (مُبلَّغة) · **والرفع تمّ والاختبار اليدوي مُقبل** (2026-12-28).
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** `master` · `push: adbf2a4..42702f9` (9 كوميتات) ثم `42702f9..08a2e53` (كوميتا التنظيف `437fbb8` · `08a2e53`) · `local == origin` · المعزول الخمسة لم تُرفع (`.gitignore` · `V2_Archive/README.md` · `docs/Screenshot (480).png` · `CashDocumentEditorBase.resx` · `V2_Archive/Version 14/`).
- **الفحوص والبناء:** بناء `--no-incremental` = `0 Error(s) / 81 Warning(s)` (مرتان) · اختبارات `185/185` (مُبلَّغة) · 6 مراجعات مستقلة + مراجعة تفاضلية (`0/0/6m`).
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **✅ مُقبل** — نصّ المالك الحرفي: «بعد نجاح G4 ✅ ننتقل إلى G5 (PURCHASES) — لا قبلها.» (2026-12-28).
- **قرارات المالك الحرفية + التاريخ:** «بعد نجاح G4 ✅ ننتقل إلى G5 (PURCHASES) — لا قبلها.» (2026-12-28) — نتيجة اختبار المالك لـ`G4` مقبولة وانتقال إلى `G5`.
- **الفجوات المؤجلة:** §8 (ملاحظات Minor مقصودة — لا تُغلق الشريحة) · لا ترحيل جديد لهذه الشريحة.
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب · لا انتقال إلى `G5` قبل نتيجة المالك · `MANUAL-CHECKLIST.md` يحمل بنود 2026-12-26 والقائمة المشتقة الجديدة (MEL) تُسلَّم من محادثة المدير · الانحراف التوثيقي لـ`RULE-N212`/`docs/Inventory.md` مُبلَّغ ولم يُصحَّح (خارج النطاق) · عيب `Esc` في `frmListCashBoxTransactions` خارج النطاق (شريحة `G8`) · الترحيل المعلَّق للمالك يخصّ `G8` ولا مسّ من الوكلاء (`RULE-N216`).
- **الخطوة التالية المقترحة:** بدء `S05-G5` (`PURCHASES`) — الدورة نفسها.
