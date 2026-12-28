# TASK-093 · S05-G5 (`PURCHASES`) — فحص الكود الحقيقي + موجة الإصلاح قبل الاختبار اليدوي

| الحقل | القيمة |
|---|---|
| المهمة الأم | `TASK-093` — دورة اختبار الوضع الحقيقي `G1` → `G9` (`docs/TASKS/TASK-093-real-mode-verification-cycle.md`) |
| الشريحة | `S05-G5` — `G5-PURCHASES` |
| النوع | فحص كود (قراءة فقط) + موجات إصلاح (تعديل فقط — لا بناء من الوكلاء · `RULE-N270`) |
| الحالة | **`owner-accepted`** — اختبار المالك اليدوي نُفِّذ ✅ موفق (2026-12-28) والرفع تمّ (ليست `closed`/`done`) |
| التاريخ | 2026-12-28 |
| الكاتب | `EMP-008` — منسق المهام (توثيق فقط — نقل مُبلَّغ من EMP-001، لا أمر تنفيذ/بناء في جلسة EMP-008) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. النطاق (3 شاشات + 3 تقارير + مسار الخدمات — حسب `SLICE-CARD` G5 · مُبلَّغ)

- **الشاشات الثلاث:** `frmAddUpdatePurchaseInvoice` · `frmListPurchases` · `frmPurchaseInvoiceSelection`.
- **التقارير الثلاثة:** `frmPurchasesReport` · `frmPurchasesBySupplierReport` · `frmPurchasesByProductReport`.
- **مسار الخدمات المغذّي:** `PurchaseService` · `PurchaseReturnService` · `PurchaseReportService` · `IReturnServices` · `Direct*`/`Mock*` · `CreatePurchaseInvoiceRequest` · `ReportDtos` · `ReportRepository` · `ctrlDashboard` (للاشتراك في الرسائل).
- **خارج النطاق:** أي كود · `docs/QUALITY/**` · `INDEX`/`ACTIVE` · `git` (في جلسة EMP-008) — وعيوب `G6` المُبلَّغة تخصّ شريحتها (§6).

## 2. الفحص — 5 فحوصات قراءة فقط (2026-12-28 · الوضع الحقيقي `UseMockData=false` · مُبلَّغ)

| الفحص | المجال | الحكم | B | M | m |
|---|---|---|---|---|---|
| A | `frmAddUpdatePurchaseInvoice` | `PASS WITH NOTES` | 0 | 0 | 8 |
| B | `frmListPurchases` + `frmPurchaseInvoiceSelection` | `FAIL` | 0 | 1 | 11 |
| C | باك-إند الشراء/المرتجع + DTO | `PASS WITH NOTES` | 0 | 3 | 10 |
| D | تقارير المشتريات الثلاثة | `PASS WITH NOTES` | 0 | 1 | 9 |
| E | المسح الشامل (DI 15/15 · `RULE-N254` 7/7 · `RULE-N264` · الأمان 0/0/0) | `PASS WITH NOTES` | 0 | 0 | 4 |
| **الإجمالي** | **1 FAIL · 4 PASS WITH NOTES** | | **0** | **5** | **42** |

## 3. أبرز عيوب الفحص (5 Majors — مُبلَّغة، بلا نسخ كود)

1. **B-1:** «مسح التصفية» في `frmListPurchases` لا يُعيد التحميل بعد نطاق زمني (`wasServerFiltered`) ⇒ شبكة بنطاق قديم (`RULE-N148`).
2. **C-1:** `PurchaseReturnService.MapToDto` — `UnitCost = Amount` (إجمالي السطر لا تكلفة الوحدة) ⇒ مسودة مرتجع بتكلفة/إجماليات مضخّمة.
3. **C-2:** `PurchaseService` — قراءة `TrackExpiry` من مسار مفلتَر (`IsActive`) ⇒ صنف معطَّل يُمحى تاريخه ويُكتب `null` (`RULE-N217`).
4. **C-3:** `PurchaseAutoPost=true` ⇒ «حفظ مسودة» يُرحّل فعلاً بلا تأكيد ولا `StockChangedMessage` — **قرار المالك:** «مسودة حقيقية دائماً».
5. **D-1:** `frmPurchasesByProductReport` يجمع كميات بوحدات إدخال مختلفة («كرتون 12 + 3 حبات = 15») — **قرار المالك:** «تجميع بالصنف + الوحدة».

## 4. موجات الإصلاح (18 موجة · تعديل فقط `RULE-N270` · مُبلَّغة) — `F1…F9b` = 10 · `R1…R4` = 4 · `R5a/b/c` = 3 · إصلاح بناء = 1

| الموجة | الوكيل | الملفات (وصف) | أهم إصلاح |
|---|---|---|---|
| `G5-F1` | implement-agent | `ReportDtos` · `ReportRepository` | `PurchaseReportDto.SupplierId` + تعبئته في `ReportRepository.GetPurchasesReportAsync` |
| `G5-F2` | backend-architect | `PurchaseService` · `PurchaseReturnService` · `PurchaseReportService` · `IReturnServices` · `CreatePurchaseInvoiceRequest` · `ReportDtos`/`ReportRepository` | 14 بنداً: C-1 `UnitCost = Amount/Quantity` · C-2 `IgnoreFilters` لـ`TrackExpiry` (موضعان) · C-5 «ملغاة بالفعل» حيّ · C-6 حقنان محذوفان · C-7 `ResolvePurchaseDefaultsAsync` + `short.TryParse` · C-8 إزالة `try/catch` الداخلي · C-9 فحص مبكر للأصناف/المورد/الصندوق · C-10 `DateTime.Today` · C-11 `SubTotal = TotalAmount` · C-12 `SetProportionalAmounts` داخل المعاملة · C-13/E-2 تمرير `search/from/to` · D-2/D-3/D-4 |
| `G5-F3` | ui-agent | `frmAddUpdatePurchaseInvoice.cs/.Designer.cs` | A-2 `??` · A-4 ثلاثة معالجات `async void` محمية · A-3 `_unknownTrackExpiry` · A-6 Maximize/Minimize · A-7 `FullRowSelect` موحَّد · A-8 «إلغاء المرتجع» |
| `G5-F4` | ui-agent | `frmListPurchases.cs/.Designer.cs` | 8 بنود B-1…B-7 + «الكل (بدون الملغاة)» + تعطيل `cbStatus` |
| `G5-F5` | ui-agent | `frmPurchaseInvoiceSelection.cs/.Designer.cs` | `DataBack` داخل `try/catch` · debounce 280ms + عدم تكرار نافذة الخطأ · تلميح `btnClearFilters` |
| `G5-F6` | ui-agent | تقارير المشتريات الثلاثة | «رقم المورد» في `frmPurchasesReport` + ترتيب ثابت · `ToList()` مرة واحدة · `Error ??` · `async/await` للمعالجات · توحيد «🔄 تحديث» · `using var SaveFileDialog` |
| `G5-F7` | ui-agent | `ctrlDashboard` | الاشتراك في `PurchaseReturnChangedMessage` (وإلغاؤه في `Dispose`) |
| `G5-F8` | (موجة قرار المالك) | `CreatePurchaseInvoiceRequest` · `PurchaseService` · `frmAddUpdatePurchaseInvoice` · `Mock*` | **قرار المالك (2026-12-28):** «مسودة حقيقية دائماً» ⇒ `CreatePurchaseInvoiceRequest.SaveAsDraft` + شرط `!request.SaveAsDraft && PurchaseAutoPost` + الشاشة `SaveAsDraft = !post` + رسالة «تم حفظ المسودة بنجاح.» + تكافؤ الـMock (استثناء معلن `RULE-N231`/`RULE-N167`) |
| `G5-F9a` | موجات قرار المالك | `ReportDtos` · `PurchaseReportService` | **قرار المالك (2026-12-28):** «تجميع بالصنف + الوحدة» ⇒ DTO `PurchasesByProductDto.ProductUnitId` + `UnitName` · التجميع بـ`(ProductId, ProductUnitId)` · أسماء الوحدات بـ`ToListIgnoreFiltersAsync` |
| `G5-F9b` | (موجة قرار المالك) | `frmPurchasesByProductReport` | عمودا «الوحدة»/«رقم الوحدة» · «عدد المنتجات» = أصناف مميزة |
| `G5-R1…R4` | موجة ملاحظات | R1 المحرر · R2 التقارير · R3 المنتقي+القائمة · R4 أسماء الأصناف | R1: `??` · تنظيف `_unknownTrackExpiry` · تصفير الكاش · تعليق — R2: `Error ??` · `Load` محمية — R3: `_lastListError = null` + حارس `_isInitializing` — R4: أسماء الأصناف بـ`IgnoreQueryFilters` (`PurchaseReportService`) |
| `G5-R5a` | موجة ملاحظات | باك-إند الشراء/المرتجع | أسماء المورد/المخزن/الصنف/الوحدة عبر `IgnoreQueryFilters` + فحص `Items` في `UpdateAsync` + تقريب `Sum` + تعليقان |
| `G5-R5b` | موجة ملاحظات | `ReportRepository` · `Mock*` | `ReportRepository` أسماء الموردين · تكافؤ Mock: الرفضان الجديدان + «ملغاة» + `SupplierId` + `ProductUnitId`/`UnitName` |
| `G5-R5c` | موجة ملاحظات | المحرر/القائمة/تقرير المورد | `ResolveEntryExpiryDate` لا يُلفّق تاريخ اليوم لـ«غير معروف» · Maximize/Minimize للقائمة · تسمية «عدد الصفوف (صنف × وحدة):» · `DisplayIndex` لتقرير المورد |
| إصلاح بناء | موجات لاحقة | `PurchaseReturnService.cs` · `PurchaseService.cs` | إصلاح `CS0173` (توحيد `(int)w.Id` في الملفين + إغلاق `CS8604`) |

### المراجعتان المستقلتان التفاضليتان (بعد البناء الأول · مُبلَّغة)

| المراجعة | الحكم | B / M / m | ملاحظة |
|---|---|---|---|
| باك-إند | `PASS WITH NOTES` | 0 / 1 / 7m | Major: صنف «غير معروف» بسبب الفلاتر (`Supplier`/`Warehouse`) — `RULE-N251` ⇒ أُصلح في `R5a`/`R5b` |
| واجهة | `PASS WITH NOTES` | 0 / 0 / 4m | — |
| **الأمان (كلتاهما)** | `0 / 0 / 0` | — | — |

## 5. الأدلة (مُبلَّغة — لا أمر في جلسة EMP-008 · `RULE-N196`)

- **بناء مركزي أول بعد موجات `F`/`R`:** **`0 Error(s) / 83 Warning(s)`** · اختبارات **`Failed: 0 · Passed: 185 · Total: 185`**.
- **بناء مركزي بعد `R5`:** **فشل `2 Error(s)`** (`CS0173` في `PurchaseReturnService.cs:840` و`PurchaseService.cs:848`) ⇒ أُصلح.
- **بناء مركزي نهائي:** **`0 Error(s) / 81 Warning(s)`** (خط الأساس) · اختبارات **`Failed: 0 · Passed: 185 · Skipped: 0 · Total: 185`** (المدة 712 ms).

## 6. ملاحظات مؤجّلة مقصودة (Minor — لا تُغلق الشريحة)

- صيغة الألوان المختصرة في مصمّمات `G5` (`RULE-N204` · 188 موضعاً — موجة مزامنة مستقلة).
- `ToString("0.###")` (`ISS-034` مؤجَّل).
- كتلة عكس المُرحَّل الميتة في `CancelAsync` (~90 سطراً — تنظيف مستقلة).
- تكرار `BuildNameLookupAsync` في 3 ملفات (مرشَّح `Business/Helpers`).
- بحث الاسم عبر نويات مفلترة (`PurchaseService.cs:90-94` · `PurchaseReturnService.cs:80`).
- `PurchaseReportService.cs:116-118` يجلب كل الوحدات.
- نسخة ثانية من معادلة المدفوع الفعلي (`ReportRepository.cs:151-192`).
- فرق ترتيب رفض بسيط بين الـMock والحقيقي.
- «الاسم (الرقم)» داخل شبكات القوائم (B-12 — صنف عام مؤجَّل لقرار مالك).
- فرق `label1` في مصمّم `frmPurchasesByProductReport.Designer.cs:446` مقابل التشغيل.
- **خارج `G5` — يُسجَّل لـ`G6`:** `frmAddUpdateSalesInvoice.cs:3154-3176` (`TrackExpiry` فشل ⇒ `false`) · `ReportRepository.GetSalesReportAsync` (فلتر `Customer` ⇒ «عميل نقدي») · `frmListSales.cs:458` بلا `clsFormat.Number` · لا `SaleReturnChangedMessage`.
- `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر).
- **لا ترحيل جديد لهذه الشريحة.**

## 7. الخطوة التالية

- ~~اختبار المالك اليدوي لـ`G5`~~ — **نُفِّذ — ✅ موفق (2026-12-28)** (§8).
- ~~`commit`/`push`~~ — **رُفعت** (`08a2e53..b098f08` · 9 كوميتات · `master` · `local == origin`) (§8).
- **التالي:** `G6` (`SALES-AND-POS`) — بنص المالك الحرفي: «بعد نجاح G5 ✅ ننتقل إلى G6 (SALES-AND-POS) — لا قبلها.»

## 8. قبول المالك والرفع (2026-12-28)

- **نتيجة اختبار المالك اليدوي لـ`G5` (2026-12-28):** **نُفِّذ — ✅ موفق** ⇒ الحالة صارت **`owner-accepted`**.
- **نص المالك الحرفي:** «بعد نجاح G5 ✅ ننتقل إلى G6 (SALES-AND-POS) — لا قبلها.»
- **الكوميتات المرفوعة:** المدى **`08a2e53..b098f08`** — **9 كوميتات** على الفرع `master` · **`local == origin`**:

| # | الكوميت | المحتوى |
|---|---|---|
| 1 | `1fdb287` | باك-إند (8 ملفات) |
| 2 | `00a595b` | مكبدات (3) |
| 3 | `763de50` | المحرر (2) |
| 4 | `5ae1233` | القائمة (2) |
| 5 | `74a7f07` | المنتقي (2) |
| 6 | `b766061` | التقارير (4) |
| 7 | `7308307` | لوحة التحكم (1) |
| 8 | `5d5b5cb` | توثيق (2) |
| 9 | `b098f08` | قبول G4 (ملف واحد) |

## بطاقة التسليم البشري (Handoff Card)

- **الشريحة والحالة:** `S05-G5` — `G5-PURCHASES` — **`owner-accepted`** (2026-12-28).
- **مسار التشغيل المختار:** شريحة واحدة/محادثة (`RULE-N256` · `RULE-N261`).
- **ما أُنجز / ما بقي:** أُنجز الفحص (5 فحوصات · `0 B · 5 M · 42 m`) + موجات الإصلاح `G5-F1–F9b` و`G5-R1–R5c` + إصلاح البناء (`CS0173`) + مراجعتان مستقلتان تفاضليتان (`باك-إند 0/1/7m` · `واجهة 0/0/4m` · الأمان `0/0/0`) + بناء/اختبارات خضراء (مُبلَّغة) · **وبقي:** ~~اختبار المالك اليدوي ثم `commit`/`push`~~ — **تمّا:** الاختبار ✅ موفق والرفع تمّ (§8).
- **الملفات والمالك (قائمة مغلقة):** هذا السجل + صف في `TASK-093-real-mode-verification-cycle.md` (EMP-008) · ملفات الإصلاح يملكها الوكيل المنفِّذ في موجاتها (§4) · `docs/QUALITY/**` لوكيل آخر.
- **commit / الفرع / Worktree:** `08a2e53..b098f08` (**9 كوميتات**: `1fdb287` باك-إند 8 ملفات · `00a595b` مكبدات 3 · `763de50` المحرر 2 · `5ae1233` القائمة 2 · `74a7f07` المنتقي 2 · `b766061` التقارير 4 · `7308307` لوحة التحكم 1 · `5d5b5cb` توثيق 2 · `b098f08` قبول G4 ملف واحد) · الفرع `master` · **`local == origin`**.
- **الفحوص والبناء:** بناء مركزي أول `0 Error(s) / 83 Warning(s)` · بناء بعد `R5` فشل `2 Error(s)` (`CS0173`) ⇒ أُصلح · بناء نهائي `0 Error(s) / 81 Warning(s)` · اختبارات `Failed: 0 · Passed: 185 · Skipped: 0 · Total: 185` (712 ms) — مُبلَّغة.
- **اختبار المالك اليدوي (الخطوات + النتيجة):** **نُفِّذ — ✅ موفق** (2026-12-28).
- **قرارات المالك الحرفية + التاريخ (2026-12-28):** «مسودة حقيقية دائماً (موصى به)» · «تجميع بالصنف + الوحدة (موصى به)» · قبول `G5`: «بعد نجاح G5 ✅ ننتقل إلى G6 (SALES-AND-POS) — لا قبلها.»
- **الفجوات المؤجلة:** §6 (ملاحظات Minor مقصودة — لا تُغلق الشريحة) · لا ترحيل جديد لهذه الشريحة.
- **تحذيرات للمحادثة التالية:** لا تُغلق الشريحة `closed`/`done` بلا اختبار مالك يدوي + اعتماد رفع مكتوب (**الاختبار نُفِّذ ✅ موفق والرفع تمّ — §8**) · `G5` مقبولة والانتقال إلى `G6` متاح بقرار المالك (§8) · عيوب `G6` المُبلَّغة في §6 تخصّ شريحة `G6` · `docs/QUALITY/**` لم تُسجَّل بعد (ملك وكيل آخر) · كل تعديل لاحق = commit مستقل (`RULE-N233`).
- **الخطوة التالية المقترحة:** بدء `G6` (`SALES-AND-POS`) — بنص المالك: «بعد نجاح G5 ✅ ننتقل إلى G6 (SALES-AND-POS) — لا قبلها.»
