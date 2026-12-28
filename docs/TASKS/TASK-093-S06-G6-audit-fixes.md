# TASK-093 · S06-G6 (`SALES-AND-POS`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S06-G6` — `G6-SALES-AND-POS` |
| النوع | فحص كود (قراءة فقط) + موجات إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`awaiting-owner`** — بانتظار اختبار المالك اليدوي (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (4 شاشات + 3 تقارير + مسار الخدمات — حسب `SLICE-CARD` G6 · مُبلَّغ)

- **الشاشات الأربع:** `frmAddUpdateSalesInvoice` · `frmListSales` · `frmSalesInvoiceSelection` · `frmPOS`.
- **التقارير الثلاثة:** `frmSalesReport` · `frmDailySalesReport` · `frmProductProfitabilityReport`.
- **مسار الخدمات المغذّي:** `SalesService` · `SalesReturnService` · `SalesReportService` · `IReturnServices` · `DirectSalesReturnService` · `CreateSalesInvoiceRequest` · `ReportDtos` · `ReportRepository` · `Models/SalesInvoice` + `SalesReturn` · `ctrlDashboard` (للاشتراك في الرسائل).
- **المكبدات (4) + إصلاح صنف من G5:**
  - مكبدات: `MockSalesInvoiceDesktopService` · `MockSalesReturnDesktopService` · `MockSalesReportDesktopService` · `MockPOSDesktopService` (بحسب ما سُمّي في التكليف — 4 مكوّنات).
  - **إصلاح صنف من G5 (مرشَّح / مُبلَّغ):** `PurchaseService` · `PurchaseReturnService` · `ExpenseService` · `InventoryAdjustmentService` — `AnyIgnoreFiltersAsync` لرقم المستند · `frmPurchaseInvoiceSelection` · تلميح `frmListPurchases.Designer.cs`.
- **خارج النطاق:** أي كود · `docs/QUALITY/**` · `INDEX`/`ACTIVE` · `git` (في جلسة EMP-008).

## 2. الفحص — 6 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmAddUpdateSalesInvoice` | `FAIL` | 0 | 4 | 9 |
| B | `frmListSales` + `frmSalesInvoiceSelection` | `FAIL` | 0 | 4 | 8 |
| C | باك-إند المبيعات/المرتجعات + DTO + `ReportRepository` | `FAIL` | 0 | 9 | 12 |
| D | `frmPOS` | `FAIL` | 0 | 2 | 6 |
| E | تقارير المبيعات الثلاثة | `FAIL` | 0 | 4 | 11 |
| F | المسح الشامل + الأمان | `FAIL` | 0 | 1 | 2 |
| **الإجمالي** | **6 FAIL** | | **0** | **24 موضعاً (20 فريدة)** | **48 موضعاً** |

- **الأمان `0/0/0`** في `A`/`B`/`F`.
- **DI: 0 ناقص** · **`RULE-N254`: صفر ترقيم وهمي** · **`RULE-N179`: صفر** · **`RULE-N263`: مطبَّق بالنص الحرفي**.

## 3. قرارات المالك الثلاثة (2026-12-28 — الحرفية)

1. **«مسودة حقيقية دائماً (موصى به)»** — لحفظ مسودة فاتورة البيع (`SaveAsDraft` · `AllowDrafts=false` يمنع المسودة لا البيع المباشر).
2. **«POS يجلب أقرب تاريخ انتهاء من الدفعات (موصى به)»** — لِـ`ISS-054`.
3. **«إخفاء/تعطيل الحقل والعميل في وضع المرتجع (موصى به)»** — حقل/عمود الانتهاء وزر اختيار العميل في وضع «مرتجع بيع».

## 4. موجات الإصلاح (تعديل فقط `RULE-N270` · مُبلَّغة)

| الموجة | الوكيل | أهم إصلاح |
|---|---|---|
| `G6-F1` | (باك-إند) | `SaveAsDraft` + حرس `AllowDrafts` للمسودة فقط + `!SaveAsDraft && autoPost` · فحص `Items` المبكر (إنشاء/تعديل) · فحص وجود العميل/الصندوق · قراءة العميل عند الترحيل بـ`IgnoreFilters` · `SalesNameLookup`/`BuildNameLookupAsync` (Customers/Warehouses/CashBoxes/Products/ProductUnits+Unit بـ`IgnoreQueryFilters`) + إضافة الـ`CashBox` (كان غائباً عن Include) · حد التاريخ `.Date` · `AnyIgnoreFiltersAsync` لرقم الفاتورة · `CancelAsync` يقرأ بـ`IgnoreFilters` · `SalesReturnService`: بحث/نطاق `GetAllAsync(search, from, to)` · `SetProportionalAmounts` داخل المعاملة · حارس الانتهاء لـ`Posted` فقط + `AllowNegativeStock` · `AddBatchAllocation` · رسالة الفاتورة الأصلية الملغاة · `SalesInvoice`/`SalesReturn` → `DateTime.Today`. |
| `G6-F2` | (تقارير البيع BLL/DTO/Repo) | `SalesReportDto.CustomerId` · `SalesByProductDto.ProductUnitId`/`UnitName` · `GetSalesReportAsync` أسماء العملاء بـ`IgnoreQueryFilters` + «غير معروف» + `CustomerId` · `SalesReportService` (أسماء معطَّل بـ`IgnoreQueryFilters` · التجميع بـ`(ProductId, ProductUnitId)` · `FinancialRounding` · قيد المرتجعات المعلن) — يشمل `GetSalesByCustomerAsync`/`GetProfitByCustomerAsync`. |
| `G6-F3` | (المحرر) | `SaveAsDraft = !post` + «تم حفظ المسودة بنجاح.» · نمط `TrackExpiry` «غير معروفة» (`_unknownTrackExpiry`/`IsTrackExpiryUnknown`/`ResolveEntryExpiryDate`) · حارس `_isSaving` أمام `F12`/`Ctrl+S`/`Ctrl+Enter` · وضع المرتجع: إخفاء/تعطيل حقل الانتهاء+`colExpiry`+تعطيل `btnPickCustomer` · F3 محروس في وضع العرض · نص «🚫 إلغاء المرتجع» · `MaximizeBox`/`MinimizeBox` · حذف `_allProducts` · F3 داخل الشبكة يلفّق «اليوم» · «فاتورة جديدة» تسأل عن اللوحة نصف المدخلة · إزالة `try/catch` الداخليين · نشر `StockChangedMessage` بعد الترحيل. |
| `G6-F3b` | (ملحق) | `UpdateUIState` — `btnPost` يبقى مفعّلاً لمسودة مرتجع محفوظة (`returnDraftPostable`) مع `!_isSaving` في شرطي التمكين. |
| `G6-F4` | (القائمة+المنتقي) | المنتقي `WireEnterAsTab(gbFilter, _PrimaryActionButton)` ثنائي + `WireModeEnter` + `AcceptButton` (`RULE-N193`) · `CellMouseDown` بالنقر يمين للاثنين · بحث المبلغ رقمياً (`clsFormat.TryParseMoney`) · `clsFormat.Number` للعدّاد · ثوابت `InvoiceStatus` · حذف فرع `Enter` الميت (`ISS-059`) · `MaximizeBox`/`MinimizeBox` · `_UpdateClearFiltersState` (`_ClearAllFilters` + معالجَي التاريخ + `_SetDateRange`) · debounce 280ms + `_lastListError` · `btnRefresh` المنتقي يُرجع الافتراضي + `F5` يتبعه · `_isBusy` · تصحيح نصوص «مسح التصفية». |
| `G6-F5` | (POS) | `numPaid` يُقرَّب عند الإسناد (`AwayFromZero`) · `CartLine.LineTotal` مقرَّب منزلتين مطابقاً للكيان · `ResolveExpiryDatesForCartAsync` (عبر `IInventoryBatchDesktopService.GetByProductAsync` + كاش + «غير معروفة» بلا تلفيق) · `FormClosing` يحترم `_isBusy` (`ISS-068`) · `MaximizeBox`/`MinimizeBox` · حذف 3 معالجات فارغة + اشتراكاتها · تعطيل `cbWarehouse`/`cbCashBox` أثناء `_isBusy`. |
| `G6-F6` | (التقارير+لوحة التحكم) | «رقم العميل» + `DisplayIndex` كامل في `frmSalesReport` · تسمية `ll` في `loadingPanel` (Daily) + `DisplayIndex` · عمودا «الوحدة»/«رقم الوحدة» + `MaximizeBox`/`MinimizeBox` + `FlowDirection`/`WrapContents` (الربحية) · `Error ??` · `using var SaveFileDialog` · `ToList()` مرة · معالجات async محمية · `ctrlDashboard` اشترك في `SalesReturnChangedMessage` + إلغاء في `Dispose`. |
| `G6-F7` | (مكوّنات — استثناء معلن `RULE-N231`) | تكافؤ `SaveAsDraft`/`AllowDrafts` · `Items` أولاً · رفضا العميل/الصندوق · «الفاتورة ملغاة بالفعل» · حد التاريخ `.Date` · `CustomerId` · التجميع بالوحدة + `UnitName` · بحث/نطاق المرتجع · حارس الفاتورة الأصلية الملغاة. |
| `G6-R1` | (ملاحظات المراجعة — باك-إند+مكوّنات) | صنف `AnyIgnoreFiltersAsync` لرقم المستند في 5 مواضع (`SalesReturnService` · `PurchaseService` · `PurchaseReturnService` · `ExpenseService` · `InventoryAdjustmentService`؛ و`CustomerReceiptService` بلا فلتر فلا يطابق) · `AllowDrafts` (`!allowDrafts && (SaveAsDraft || !autoPost)`) حقيقياً وMock · حارس انتهاء إلغاء المرتجع في الـMock للمُرحَّل فقط · قراءة `PostCoreAsync`/`CreateAsync` بـ`IgnoreFilters` أحاديث «ملغى/الفاتورة الأصلية ملغاة» · `SalesService.PostAsync` رفض «الفاتورة ملغاة بالفعل» · توحيد لفظ الـMock ونوع الحركة `Sale`. |
| `G6-R2` | (ملحق) | `finally` `SaveInvoiceAsync` بـ`UpdateUIState()` محروس `IsDisposed` · `FormClosing` يحرس `_isSaving` (قبل `Attach`) · علم `_expiryDateTouched` لفرع «غير معروفة» · تعليق POS · `F5` للمنتقي = `btnRefresh.PerformClick()` · `_UpdateClearFiltersState` لمعالجَي التاريخ ولِـ`_SetDateRange` · `WireModeEnter`+`AcceptButton` لمنتقي فاتورة الشراء + `F5` بالاتساق · تلميح `frmListPurchases.Designer.cs:499`. |

### المراجعتان المستقلتان التفاضليتان (بعد البناء الأول · مُبلَّغة)

| المراجعة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| باك-إند | `PASS WITH NOTES` | 0 / 1 / 7m | الـM = صنف `AnyAsync` المفلتر ⇒ صار §`G6-R1` |
| واجهة | `PASS WITH NOTES` | 0 / 0 / 6m | — |
| **الأمان (كلتاهما)** | `0 / 0 / 0` | — | — |

## 5. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي أول (بعد `F1–F7` + `F3b`):** **`0 Error(s) / 82 Warning(s)`** · اختبارات **`Failed: 0 · Passed: 185 · Total: 185`**.
- **انقطاع صلاحية `shell`:** رُفض `dotnet` في **6 محاولات عبر 5 وكلاء** (`implement-agent` ×4 جلسات · `backend-architect` · `agent-maintainer`) — و`git` كان يعمل. عاد البناء عبر **`ui-agent`**: **`0 Error(s) / 82 Warning(s)`** · اختبارات **`Passed: 185, Failed: 0, Skipped: 0, Total: 185`** (المدة `1s`) — بعد موجتي `R1`/`R2` والملحق.
- **تحذير جديد مرصود (خط الأساس `81 → 82`):** `SalesReturnService.cs` (~758/765) `CS8604` — لم يُحدَّد سببه بالقراءة (لم يُصلَح) — يبقى مُسجَّلاً.

## 6. ملاحظات مؤجّلة مقصودة / خارج النطاق

- صيغة الألوان المختصرة (`RULE-N204`) في مصمّمات `G6` (`frmProductProfitabilityReport.Designer.cs` …) — موجة مزامنة مستقلة.
- `ISS-055` (توحيد التقريب في `Common/Helpers`) · `ISS-058` (كتلة عكس المُرحَّل الميتة ~90 سطراً) · `ISS-056`/`ISS-057` (دَين تكافؤ/نص الرفض) — كما هي.
- `C-m13` (لا تطبيع `TrackExpiry` في `SalesService` للبيع) · `PostSalesInvoiceRequest.CashBoxId` بلا أثر · خدمات محقونة غير مستعملة في `SalesService`/`SalesReturnService` · تكرار `BuildNameLookupAsync` بين الخدمات (مرشَّح `Business/Helpers`) · بحث الاسم عبر نويات مفلترة (`SalesService.cs`/`SalesReturnService.cs`/`PurchaseReturnService.cs`) — مؤجَّلة.
- `DirectReportService` يرفض صراحةً فلتر «العميل» في تقرير المبيعات (قرار قديم `F-14` — لا `customerId` في BLL) — بقي كما هو (ميزة جديدة `RULE-N199`).
- `GetSalesByCategoryAsync` أسماء مفلترة (`G9`) · `frmSalesByProductReport` لا يستهلك `UnitName` (`G9`) · `GetReturnsReportAsync` مفلتر (سُجِّل لشريحة `G7`).
- `SalesReturnService.cs` تحذير `CS8604` مُبلَّغ فقط.
- `docs/QUALITY/**` لم تُسجَّل (وكيل آخر) · **لا ترحيل جديد لهذه الشريحة**.

## 7. الخطوة التالية

- الرفع (كوميتات مستقلة) ثم اختبار المالك اليدوي (القائمة تُسلَّم من محادثة المدير).
- **بدء `G7` جارٍ بالفعل بعد إقرار المالك.**

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S06-G6` — `G6-SALES-AND-POS` — **`awaiting-owner`** (بانتظار اختبار المالك اليدوي — 2026-12-28).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز الفحص (6 فحوصات · `0 B · 24 M (20 فريدة) · 48 m`) + قرارات المالك الثلاثة + موجات الإصلاح `G6-F1–F7` و`G6-F3b` و`G6-R1–R2` + مراجعتان مستقلتان تفاضليتان (`باك-إند 0/1/7m` · `واجهة 0/0/6m` · الأمان `0/0/0`) + بناء/اختبارات خضراء (مُبلَّغة) · **وبقي:** الرفع (كوميتات مستقلة) ثم اختبار المالك اليدوي.
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** يُضاف بعد الرفع — لا `git` في جلسة EMP-008 · الفرع `master`.
- **الفحوص والبناء:** بناء مركزي أول (بعد `F1–F7` + `F3b`) `0 Error(s) / 82 Warning(s)` · اختبارات `Failed: 0 · Passed: 185 · Total: 185` · بعد `R1`/`R2` والملحق عبر `ui-agent`: `0 Error(s) / 82 Warning(s)` · اختبارات `Passed: 185, Failed: 0, Skipped: 0, Total: 185` (1s) — مُبلَّغة · تحذير جديد `CS8604` في `SalesReturnService.cs` (خط الأساس `81 → 82`) مُسجَّل.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **لم يُنفَّذ — بانتظار** (القائمة تُسلَّم من محادثة المدير).
- **قرارات المالك الحرفية + التاريخ (2026-12-28):** «مسودة حقيقية دائماً (موصى به)» · «POS يجلب أقرب تاريخ انتهاء من الدفعات (موصى به)» · «إخفاء/تعطيل الحقل والعميل في وضع المرتجع (موصى به)».
- **الفجوات المؤجلة:** §6 (ملاحظات Minor مقصودة + تحذير `CS8604` مُبلَّغ · لا ترحيل جديد لهذه الشريحة).
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب · **انقطاع صلاحية `shell`** رُفض `dotnet` في 6 محاولات عبر 5 وكلاء (`implement-agent` ×4 جلسات · `backend-architect` · `agent-maintainer`) وعاد البناء عبر `ui-agent` · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر) · كل تعديل لاحق = commit مستقل (`RULE-N233`) · بدء `G7` جارٍ بالفعل بعد إقرار المالك.
- **الخطوة التالية المقترحة:** اختبار المالك لـ`G6` ثم اعتمادها.
