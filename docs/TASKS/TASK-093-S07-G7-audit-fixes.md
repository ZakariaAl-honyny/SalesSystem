# TASK-093 · S07-G7 (`ADJUSTMENTS-AND-RETURNS`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S07-G7` — `G7-ADJUSTMENTS-AND-RETURNS` |
| النوع | فحص كود (قراءة فقط) + موجات إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — اعتماد المالك نتيجة اختبار G7 ✅ (2026-12-28) — بدأت شريحة `S08-G8` (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (3 شاشات + 6 تقارير + مسار الخدمات — حسب التكليف · مُبلَّغ)

- **الشاشات الثلاث:** `frmAddUpdateInventoryAdjustment` · `frmListInventoryAdjustments` · `frmListReturns`.
- **التقارير الستة:** `frmReturnsReport` · `frmDetailedStockLedgerReport` · `frmProductMovementReport` · `frmWarehouseMovementReport` · `frmLowStockReport` · `frmExpiredProductsReport`.
- **مسار الخدمات المغذّي:** `InventoryAdjustmentService` · `FifoAllocationService` · `PurchaseReturnService` · `SalesReturnService` · `IReturnServices` · `ReportService` · `ReportRepository` · `ReportDtos` · `Models/PurchaseReturn`.
- **المكبدات (4) + ملحق معلن:**
  - مكبدات: `MockInventoryAdjustmentDesktopService` · `MockPurchaseReturnDesktopService` · `MockSalesReturnDesktopService` · `MockReportDesktopService`.
  - **ملحق معلن:** `frmListInventoryTransactions.Designer.cs` (نص `cbMovementType`).
- **خارج النطاق:** أي كود · `docs/QUALITY/**` · `INDEX`/`ACTIVE` · `git` (في جلسة EMP-008).

## 2. الفحص — 6 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmAddUpdateInventoryAdjustment` | `FAIL` | 0 | 5 | 3 |
| B | `frmListInventoryAdjustments` + `frmListReturns` | `FAIL` | 0 | 2 | 12 |
| C | باك-إند التسويات + `FifoAllocationService` | `FAIL` | 0 | 3 | 6 |
| D | باك-إند المرتجعات + `GetReturnsReportAsync` | `FAIL` | 0 | 3 | 8 |
| E | تقارير G7 الستة | `FAIL` | 0 | 5 | 12 |
| F | المسح الشامل + الأمان | `PASS WITH NOTES` | 0 | 1 | 3 |
| **الإجمالي** | | | **0** | **19 موضعاً (17 فريدة)** | **44 موضعاً** |

- **الأمان `0/0/0`** في `A`/`B`/`F` (وفي كل الفحوصات).
- **DI: 0 ناقص** · **`RULE-N254`: 0 (صفر ترقيم وهمي)** · **`RULE-N179`: 0** · **`RULE-N193`: 18/18 ثنائي** · **`MessageBox`/`ex.Message`: 0** · **`RULE-N264`: مطابق**.

## 3. قرارات المالك الثلاثة (2026-12-28 — الحرفية)

1. **«سطر لكل دفعة منتهية بمستودعها (موصى به)»** — تقرير المنتهية: سطر لكل `InventoryBatch` + `WarehouseName` حقيقي + الكمية = `QuantityRemaining` + `DaysExpired` بالإشارة الدلالية + حقلا `WarehouseId`/`BatchId`.
2. **«إتاحة إلغاء المسودة من قائمة التسويات (موصى به)»** — زر «🚫 إلغاء المسودة» + بند سياق للمسودة فقط (`CancelAsync` يدعمها).
3. **«تأجيل بديل التقريب»** — توزيع مبلغ المرتجع الجزئي يبقى كما هو (مؤجَّل).

## 4. موجات الإصلاح (تعديل فقط `RULE-N270` · مُبلَّغة)

| الموجة | الوكيل | أهم إصلاح |
|---|---|---|
| `G7-F1` | (باك-إند التسويات + `FifoAllocationService`) | `EnsureExpiryForIncreaseAsync` بـ`FirstOrDefaultIgnoreFiltersAsync` · `GetAllAsync` بـ`ignoreQueryFilters: true` مع استبعاد الملغاة الصريح · `PostAsync`/`AddLineAsync` قراءة `IgnoreFilters` + «التسوية ملغاة — لا يمكن ترحيلها»/«لا يمكن إضافة سطر لتسوية ملغاة» · تجميع الكميات لكل `ProductId` قبل `ValidateStockAsync` · تاريخ الخصم `null` في الحركة · `inventoryAdjustmentLineId`/`isOpeningBatch` للدفعة الاحتياطية عند الإلغاء · `CreateAsync`: `Enum.IsDefined` + وجود المخزن + `createdByUserName` · أسماء `AddLineAsync` بـ`IgnoreFilters` · `FifoAllocationService` قراءة الصنف/المخزن بـ`IgnoreFilters`. |
| `G7-F2` | (باك-إند المرتجعات) | حارس الانتهاء في `CancelAsync` محصور بـ`isPosted` · 3 قراءات `IgnoreFilters` + رسائل الحالة (شراء) · تقليص التضمينات · بحث اسم الطرف بـ`IgnoreFilters` · رفض عدم تطابق الطرف مع الفاتورة الأصلية (`CreateAsync`) · تجميع `ValidateStockAsync` · `WeightedAverageCostAccumulator` في مرتجع البيع · حذف `GetReturnedQuantitiesByInvoiceAsync` (0 مستهلك) · `PurchaseReturn` → `DateTime.Today`. |
| `G7-F3` | (تقارير G7 Repo/Service/DTO) | إزالة الملاحات المفلترة من 7 دوال (`GetStockReportAsync` · `GetLowStockReportAsync` · `GetProductMovementsReportAsync` · `GetWarehouseMovementsAsync` · `GetStockBalanceReportAsync` · `GetDashboardSummaryAsync` · `GetReturnsReportAsync`) بقواميس `IgnoreQueryFilters` + «غير معروف» · تقرير المنتهية = سطر لكل دفعة (قرار المالك) + `WarehouseId`/`BatchId` · بيت `GetInventoryReferenceTypeArabic` (3 تقارير) · `ReturnReason` الفارغ ⇒ `Notes` · `DetailedStockLedgerDto.ProductName` · شرط النواقص `Quantity <= ReorderLevel && ReorderLevel > 0` صريحاً (يشمل صنفاً معطَّلاً — تغيير مقصود موثَّق). |
| `G7-F4` | (محرر التسوية) | `dgvLines.Enter/Leave` يُعيد ضبط `AcceptButton` (`RULE-N153`) · كتابة `LineId` بعد `AddLineAsync` + إعادة تحميل عند الفشل الجزئي + `_EnsureSavedAsync` يُعيد `reloaded` · مخازن `includeInactive` للمستند المحفوظ + حذف سطر `Text` الميت · رفض تكلفة سالبة · حقول الإدخال بـ`PriceOptionHelper.FormatPrice` (`"0.###"`) · `MaximizeBox`/`MinimizeBox` · `Warning` لرفوضات الخدمة و`Error` للاستثناءات · حذف `lblLinesCount_Click` · غلاف آمن لـ`LoadAdjustment` · `_ResetEntry()` بعد التحميل. |
| `G7-F5` | (القائمتان) | `CellMouseDown` بالنقر يمين للمرتجعات · `includeInactive: true` دائماً والتصفية في الذاكرة للتسويات + تعطيل `cbStatus` عند «الملغاة فقط» · **«🚫 إلغاء المسودة»** (قرار المالك) + `Delete` موجَّه + «↩️ إلغاء الترحيل» · `tsmiOpen.Enabled` يُزامَن · ثوابت `InvoiceStatus`/`InventoryCountStatus` · `MaximizeBox`/`MinimizeBox` · حذف `gbFilter_Enter` الفارغ · `_isBusy` + عدم تفريغ الشبكة عند الفشل · `Warning` بدل `Error` · `lblRecordsCount` 65px · خط الحالة في المصمّم · `chkIncludeCancelled` أداة تصفية · إزالة عرض قائمة السياق المزدوج · تقديم «الملغاة فقط». |
| `G7-F6` | (واجهة التقارير الستة) | نطاق تاريخ حركة المنتج في المُنشئ (`Today`/`-1 شهر`) وحذف المجمَّد · الدفتر: «اسم الصنف» + `ReferenceNo` ← «رقم حركة المخزون» · المنتهية: «منتهي منذ/ينتهي خلال» + «الكمية المتبقية (الدفعة)» + تسميات شرطية · `cmbReturnType` `SelectedIndex=0` + حدث · `using var` ×6 · `Error ??` ×6 · `MaximizeBox`/`MinimizeBox` ×3 · تسمية `ll` ×4 · «أقل من أو تساوي الحد الأدنى» · حذف `SetHeader(UnitName)` الميت · إخفاء `pnlReportNav` (`ISS-126`) · معالجات async محمية. |
| `G7-F7` | (Mock — استثناء معلن `RULE-N231`) | نصوص الحالة الجديدة للتسويات · رسائل المرتجعات · نموذج «سطر لكل دفعة» + `WarehouseId`/`BatchId` + `ProductName` + تعريب المراجع. |
| `G7-R1` | (المراجعة التفاضلية — باك-إند+Mock) | حارس انتهاء إلغاء `MockPurchaseReturn` محصور بـ`Status == 2` (الـM) · `GetProductUnitsAsync` أسماء وحدات بـ`IgnoreQueryFilters` (`GetUnitNamesAsync`) · `MovementType` في حركة المنتج معرَّب · نصوص نوع الحركة في الـMock (4 قيم) · ترتيب الدفتر في الـMock (`TransactionId`/`LineId`) · `InventoryAdjustmentService:295` بـ`IgnoreFilters` · `"Warehouse"` في تضمينات `AddLineAsync` · تعليق `ignoreQueryFilters`. |
| `G7-R1` (ملحق) | (ملحق) | ترتيب `GetMovementsAsync` في الـMock (`OrderByDescending(Date).ThenBy(TransactionId).ThenBy(LineId)`) + `CreateAsync` يُمرّر اسم المخزن لـ`MapToDto` (وسيط اختياري رابع). |
| `G7-R2` | (المراجعة التفاضلية — واجهة) | **تصفير `LineId` لكل الصفوف في فرع إلغاء الرأس اليتيم (الـM)** · `F5` = `btnRefresh.PerformClick()` · إشعار «السطور غير المحفوظة أُسقطت» بعد فشل جزئي · `result.Value is not null` في حركة المنتج · `clsFormat.Number` لأيام «منتهي منذ/ينتهي خلال» · ثابت `DraftStatus` في المحرر. |
| `G7-R2` (ملحق) | (ملحق) | `cbMovementType` «استلام داخلي» ← «إيراد داخلي» (`frmListInventoryTransactions.Designer.cs`). |

### المراجعتان المستقلتان التفاضليتان (بعد البناء الأول · مُبلَّغة)

| المراجعة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| باك-إند | `PASS WITH NOTES` | 0 / 1 / 8m | الـM = حارس انتهاء إلغاء `MockPurchaseReturn` غير محصور بـ`Status == 2` ⇒ صار `G7-R1` |
| واجهة | `FAIL` | 0 / 1 / 4m | الـM = `LineId` لا يُصفَّر في فرع إلغاء الرأس اليتيم ⇒ صار `G7-R2` |
| **الأمان (كلتاهما)** | `0 / 0 / 0` | — | — |

## 5. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي أول (بعد `F1–F7`):** **`0 Error(s) / 78 Warning(s)`** · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`**.
- **بناء مركزي نهائي (بعد `R1`/`R2` والملحقين):** **`0 Error(s) / 77 Warning(s)`** (زمن `00:01:29.54`) · اختبارات **`Passed: 185 · Failed: 0 · Skipped: 0 · Total: 185`** (1s).
- **تحذيرات معلومة (سابقة لا تمنع الإغلاق):** `SalesReturnService.cs:777` `CS8604` (قائم من G6) · `frmAddUpdateSalesInvoice.cs:3869` `CS8602` · `GridFormatHelper` ×5 · `frmCustomerStatement` ×6 · `CS8618` حقول `_serviceProvider` في عدة ماسترات · `CS0169` حقول مصمّم ميتة · `CA1416`.

## 6. ملاحظات مؤجّلة مقصودة / خارج النطاق

- **بديل تقريب الاسترداد الجزئي — مؤجَّل بقرار المالك** (قرار #3 — §3).
- `MovementType` في حركة المستودع/الدفتر صار عربياً من الـRepo — خريطة `frmProductMovementReport:180-196` المحلية بقيت (fallback). `InventoryTransactionDtos.cs:33` نص «استلام داخلي» (Major نص — لم يُمسّ) · `InventoryMovementHelper.cs:13` تعليق قديم.
- `GetCustomerBalancesReportAsync`/`GetSupplierBalancesReportAsync` يقرآن العملاء/الموردين بالفلتر (صنف جديد — G9) · `GetSalesByCategoryAsync` (G9).
- `MockReportDesktopService.GetMovementsAsync` ترتيب داخل اليوم (`Date` بلا وقت) — Minor · `InventoryAdjustmentService.CreateAsync` يعيد `MapToDto` بعد ملء اسم المخزن (انتهى) · تقرير النواقص واللوحة يقرآن المخزون/الأصناف للذاكرة (أداء — Minor).
- `docs/QUALITY/**` لم تُسجَّل (وكيل آخر) · **لا ترحيل جديد لهذه الشريحة.**

## 7. الخطوة التالية

- **نتيجة اختبار المالك لـ`G7` (2026-12-28):** **✅ مُقبل** — **نصّه الحرفي:** «✅ قائمة اختبارك اليدوي — G7 (ADJUSTMENTS-AND-RETURNS · الوضع الحقيقي · SalesSystem_V1_Test) شريحة سابعة ننتقل إلى الشريحة الثامنة» — الحالة صارت `owner-accepted`.
- **بدأت شريحة `G8` (`CASHBOX-RECEIPTS-PAYMENTS`)** — `S08-G8` — بانتظار فحصها/اختبارها.

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S07-G7` — `G7-ADJUSTMENTS-AND-RETURNS` — **`owner-accepted`** (اعتماد المالك 2026-12-28 · بدأت `S08-G8`).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز الفحص (6 فحوصات · `0 B · 19 M (17 فريدة) · 44 m`) + قرارات المالك الثلاثة + موجات الإصلاح `G7-F1–F7` و`G7-R1`/`G7-R2` والملحقين + مراجعتان مستقلتان تفاضليتان (`باك-إند 0/1/8m` · `واجهة 0/1/4m` · الأمان `0/0/0`) + بناء/اختبارات خضراء (مُبلَّغة) · **والاعتماد:** اعتمد المالك نتيجة اختبار `G7` ✅ (2026-12-28) ⇒ الحالة `owner-accepted` · **وبقي:** الرفع (كوميتات مستقلة — بياناته بعد الرفع) والانتقال إلى `G8`.
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** يُضاف بعد الرفع — لا `git` في جلسة EMP-008 · الفرع `master`.
- **الفحوص والبناء:** بناء مركزي أول (بعد `F1–F7`) `0 Error(s) / 78 Warning(s)` · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` · بناء مركزي نهائي (بعد `R1`/`R2` والملحقين) `0 Error(s) / 77 Warning(s)` (00:01:29.54) · اختبارات `Passed: 185 · Failed: 0 · Skipped: 0 · Total: 185` (1s) — مُبلَّغة · تحذيرات معلومة سابقة `CS8604`/`CS8602`/`GridFormatHelper`/`frmCustomerStatement`/`CS8618`/`CS0169`/`CA1416` لا تمنع الإغلاق.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **اعتمد المالك نتيجة `G7` ✅ — 2026-12-28** — **نصّه الحرفي:** «✅ قائمة اختبارك اليدوي — G7 (ADJUSTMENTS-AND-RETURNS · الوضع الحقيقي · SalesSystem_V1_Test) شريحة سابعة ننتقل إلى الشريحة الثامنة» — **لم يُسجَّل تنفيذ القائمة بنداً ببند** (النصّ المقتبس أعلاه هو المُسجَّل وحده).
- **قرارات المالك الحرفية + التاريخ (2026-12-28):** «سطر لكل دفعة منتهية بمستودعها (موصى به)» · «إتاحة إلغاء المسودة من قائمة التسويات (موصى به)» · «تأجيل بديل التقريب».
- **الفجوات المؤجلة:** §6 (ملاحظات Minor مقصودة + بديل تقريب الاسترداد الجزئي مؤجَّل بقرار المالك · لا ترحيل جديد لهذه الشريحة).
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر) · كل تعديل لاحق = commit مستقل (`RULE-N233`) · تحذير `SalesReturnService.cs:777` `CS8604` قائم من G6 ومُبلَّغ فقط · `InventoryTransactionDtos.cs:33` نص «استلام داخلي» لم يُمسّ (Major نص — خارج النطاق) · **اعتمد المالك `G7` (2026-12-28) ⇒ بدأت `G8` (`CASHBOX-RECEIPTS-PAYMENTS`).**
- **الخطوة التالية المقترحة:** شريحة `S08-G8` (`CASHBOX-RECEIPTS-PAYMENTS`).
