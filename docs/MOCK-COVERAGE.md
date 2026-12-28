# MOCK-COVERAGE — سجل تغطية الوضع التجريبي (Single Source of Truth)

> **المرجع الملزم:** `AGENTS.md` §2.16 (الوضع التجريبي) · §2.37 (`RULE-N165`…`RULE-N168` مرحلتا التسليم · **`RULE-N173`…`RULE-N178`** تغطية الوضع التجريبي وقفل الباك-إند).
> **مالك التصديق:** وكيل `mock-qa` (سجل `.opencode/agents/mock-qa.md`) — **قراءة فقط**: يفحص ويُصدر الحكم، ولا يعدّل ملفاً ولا يبني ولا يُشغّل التطبيق.
> **مالك التحديث:** الـOrchestrator مع الموجة التي تغيّر أي `Mock*DesktopService` أو أي تسجيل في فرع Mock داخل `Program.cs`.
> **النسخة:** 2.0 — 2026-11-18 — تنظيف سجل المحاسبة: أُزيل صفّا العقدين المحاسبيين وقسم «إزالة الوحدة المحاسبية» وفجواته `ف-AC-*` (الكود غير موجود في المستودع منذ 2026-11-17) · وإعادة قياس الأعداد: **31 عقد بيانات · 31 `Mock*DesktopService` · 31 تسجيلاً في فرع Mock · 29 في فرع Direct** (عقدان Mock-only by design) — قياس 2026-11-18.
> **قياس محدَّث (2026-12-28 — `TASK-092` · `IProfitByCustomerReportDesktopService` — بعد Stage B):** **36** واجهة `I*` في `Services/Interfaces/` · **32 عقد بيانات** (+4 عقود تحتية: `IEventBus` · `ISessionService` · `INavigationService` · `INotificationService`) · **32** `Mock*DesktopService` · **32** تسجيلاً في فرع Mock · **32** في فرع Direct (كان **31** في Stage A — صار للعقد `IProfitByCustomerReportDesktopService` فرع `Direct` بـ`DirectProfitByCustomerReportService` — `Program.cs:145` · Stage B 2026-12-28 بموافقة مالك مكتوبة) — التفصيل في §3 و§8.
> **وضع التشغيل الافتراضي (2026-12-28 — قرار المالك):** **الوضع الافتراضي الآن حقيقي** — `UseMockData = false` في `SalesSystem.Desktop/appsettings.json` (قاعدة `SalesSystem_V1_Test`) بعد إغلاق الشريحة الأخيرة `G9` والانتقال إلى دورة اختبار الوضع الحقيقي من `G1` (`TASK-093`) · **سجل المحاكاة يبقى مرجعاً**، والرجوع إلى الوضع التجريبي بتبديل المفتاح فقط (`UseMockData = true`) — انظر §2.

---

## 1) ما الذي يصدّقه هذا السجل؟

**القاعدة (`RULE-N173`):** كل عقد بيانات `I<Entity>DesktopService` في `SalesSystem.Desktop/Services/Interfaces/` **يجب** أن يكون له:

| الشرط | الدليل المادي |
|---|---|
| تنفيذ وهمي `Mock<Entity>DesktopService` | ملف في `SalesSystem.Desktop/Services/Mock/` يطابق اسم العقد |
| تسجيل في فرع Mock | `services.AddTransient<I<Entity>DesktopService, Mock<Entity>DesktopService>();` داخل `if (appSettings.UseMockData)` في `Program.cs` — أو سطر «Mock-only by design» صريح |
| بيانات أولية (seeds) عربية | `MockData.cs` أو `Mock*Data.cs` — سجلات تُرى فعلاً في الشبكة |
| تكافؤ الرفض (`RULE-N167`) | `Result.Failure` بالعربية للحالات التي سترفضها BLL لاحقاً |
| تشغيل بلا قاعدة بيانات | `UseMockData = true` في `SalesSystem.Desktop/appsettings.json` |

**استثناء وحيد مسموح:** العقود التحتية والخِدمية التي لا تملك شاشة بيانات ولا تحفظ شيئاً — `IEventBus` · `ISessionService` · `INavigationService` · `INotificationService` · عقود الطباعة (`IInvoicePrinter` · `IReceiptPrinter`). وأي عقد بيانات آخر بلا Mock = **فجوة تغطية** تُغلق فجوته قبل تسليم الشاشة لمراجعة UI & UX.

> **ملاحظة (2026-11-14):** `IDialogService`/`DialogService` حُذفا (لا مستهلكين — كل الحوارات عبر `clsDialogs`)، فلم يبقَ في قائمة العقود التحتية إلا ما هو حيّ فعلاً.

---

## ملاحظة نطاق

> **V1 = الحلقة التشغيلية فقط** (بيع → خصم مخزون → صندوق): كل عقد في هذا السجل تشغيلي وله شاشة. أي وحدة خارج الحلقة ليست عقداً ولا صفاً هنا.

---

## 2) تشغيل الوضع التجريبي لمراجعة UI & UX (خطوات المالك)

```powershell
# 1) تأكيد الوضع التجريبي
#    SalesSystem/SalesSystem.Desktop/appsettings.json  ←  "UseMockData": true

# 2) بناء الحل (بدون قاعدة بيانات، بدون سيرفر)
cd SalesSystem
dotnet build .\SalesSystem.slnx

# 3) تشغيل التطبيق — اختر الحساب من القائمة واكتب كلمة المرور التجريبية 123456
#    عنوان النافذة يظهر وفيه: «وضع التجربة (Mock)» — هذا دليل الوضع
```

- **لا قاعدة بيانات ولا اتصال مطلوب** في هذا الوضع.
- كل ما يُحفظ في هذا الوضع **في الذاكرة فقط** ويضيع بإغلاق التطبيق.
- أي شاشة ترفض الحفظ لا تعتمد على قاعدة بيانات — الرفض من `Mock*DesktopService` بتكافؤ مع BLL (`RULE-N167`).

---

## 3) مصفوفة التغطية — العقود (32 عقد بيانات)

> **قاعدة العدّ:** «عدد الرفض» = كل نداءات `.Failure(` داخل ملف الـMock (قراءة فعلية `Select-String`/regex، 2026-11-14). العمود الأخير يذكر ما ينقص لبلوغ تكافؤ `RULE-N167` — والفجوة تُغلق في الـMock فقط، بلا باك-إند (`RULE-N176`).

| # | العقد | الوحدة | التنفيذ الوهمي | بيانات أولية (seeds) | التسجيل | الحكم | ما ينقص |
|---|---|---|---|---|---|---|---|
| 2 | `IAuthDesktopService` | Login / Users | `MockAuthDesktopService` (16) | `MockSecurityData` (**6** حسابات + كلمة المرور التجريبية `123456`) | فرع Mock | `مؤهل للمراجعة` | تحديث 2026-12-24: رسائل رفض الدخول صريحة لكل حالة + رمز تقني (NOT_FOUND · UNAUTHORIZED · ACCOUNT_LOCKED · FORBIDDEN · VALIDATION_ERROR) راجع §8؛ وAuthService الحقيقي ما زال مقفلاً برسائله الأقدم — بند متابعة عند فتحه بموافقة مكتوبة |
| 3 | `IBackupDesktopService` | Users (`frmBackup`) | `MockBackupDesktopService` (6) | `MockBackupData` (6 نسخ بالاصطلاح + اسم قديم) | فرع Mock | `مؤهل للمراجعة` | 3 رفض دفاعية لا تصلها الواجهة (لا خطوة رفض في `frmBackup`) |
| 4 | `IBranchDesktopService` | Users | `MockBranchDesktopService` (0 — قراءة) | قائمة داخل الملف | فرع Mock | `مؤهل للمراجعة` | — |
| 5 | `ICashBoxDesktopService` | CashBoxes | `MockCashBoxDesktopService` (4) | `MockData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | رفض تكرار اسم الصندوق |
| 6 | `ICashBoxReportDesktopService` | Reports / CashBox | `MockCashBoxReportDesktopService` (0 — قراءة) | `MockData` + `MockCustomerReceiptsData` + `MockExpensesData` | فرع Mock | `مؤهل للمراجعة` | — |
| 7 | `ICategoryDesktopService` | Categories | `MockCategoryDesktopService` (5) | `MockLookupsData` | فرع Mock | `مؤهل للمراجعة` | — |
| 8 | `ICustomerDesktopService` | Customers | `MockCustomerDesktopService` (4) | `MockData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | رفض تكرار الاسم/الهاتف في `CreateAsync` |
| 9 | `ICustomerReceiptDesktopService` | CustomerReceipts | `MockCustomerReceiptDesktopService` (7) | `MockCustomerReceiptsData` + `MockData` | فرع Mock | `مؤهل للمراجعة` | — |
| 10 | `IDashboardDesktopService` | Dashboard | `MockDashboardDesktopService` (0 — قراءة) | 4 ملفات بيانات | فرع Mock | `مؤهل للمراجعة` | — |
| 11 | `IEmployeeDesktopService` | Employees | `MockEmployeeDesktopService` (4) | `MockEmployeesData` | Mock-only by design | `مؤهل جزئياً — تكافؤ الرفض ناقص` | رفض الحقول الإلزامية/التكرار لا «غير موجود» فقط |
| 12 | `IExpenseDesktopService` | Expenses | `MockExpenseDesktopService` (9) | `MockExpensesData` + `MockData` + `MockAccountsData` | فرع Mock | `مؤهل للمراجعة` | — |
| 13 | `IFinancialReportDesktopService` | Reports / Financial | `MockFinancialReportDesktopService` (21 — قراءة) | 8 ملفات بيانات | فرع Mock | `مؤهل للمراجعة` | — |
| 14 | `IFormatSettingsDesktopService` | Settings | `MockFormatSettingsDesktopService` (5) | افتراضيات `clsFormat` | فرع Mock + فرع Direct (`Stage B` 2026-11-15) | `مؤهل للمراجعة` | — |
| 15 | `IInventoryAdjustmentDesktopService` | Inventory | `MockInventoryAdjustmentDesktopService` (17) | `MockInventoryData` + `MockData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` (شهادة `mock-qa` 2026-11-18 — `frmOpeningStock` TASK-013) | `ف-OPS-1` لا «المستودع مطلوب» في `CreateAsync` · `ف-OPS-2` لا رفض `ProductUnitId ≤ 0`/غير موجود ولا `UnitCost < 0` في `AddLineAsync` (غير قابلة للوصول من `frmOpeningStock`) · `ف-OPS-3` الحركة تُسجَّل بلا مخزن المستند · ✅ **(2026-11-23، `TASK-045`)** تحويل `× Factor` · دفعة لكل سطر زيادة بالوحدة الأساسية · رفض إلغاء بلا دفعة أصلية أو بعد استهلاكها · `ف-OPS-4` سطر الحركة في الـMock ما زال `BatchNo = null` (تحسين لاحق) · ✅ **(2026-12-14، `TASK-046`)** تاريخ انتهاء السطر يمرّ كاملاً: الطلب ← السطر ← الأثر ← `InboundBatch` ← `InventoryBatchDto.ExpiryDate` · رفض ترحيل زيادة `TrackExpiry = true` بلا تاريخ بنص BLL حرفياً · دفعة `ADJ-ADJ-2026-001-1` ومسودة `ADJ-2026-003` متّسقتان · **الحكم يبقى `مؤهل جزئياً`** حتى `ف-OPS-1..4` و`ف-8`/`ف-9` |
| 16 | `IInventoryBatchDesktopService` | Inventory | `MockInventoryBatchDesktopService` (9) | `MockInventoryData` + `MockData` | فرع Mock | `مؤهل للمراجعة` | — (تدقيق `mock-qa` 2026-11-15: حقول إلزامية · كمية `0` · تكرار رقم الدفعة كلها مرفوضة) |
| 17 | `IInventoryDesktopService` | Inventory | `MockInventoryDesktopService` (5) | `MockData` | فرع Mock | `مؤهل للمراجعة` | لا شاشة تكتب مخزوناً عبر هذا العقد (ف-3 مغلقة) |
| 19 | `IProductDesktopService` | Products | `MockProductDesktopService` (12) | `MockData` + `MockLookupsData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | رفض تكرار الباركود/الاسم في `CreateAsync` |
| 20 | `IPurchaseInvoiceDesktopService` | Purchases | `MockPurchaseInvoiceDesktopService` (9) | `MockPurchasesData` + `MockData` + `MockSuppliersData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | كمية `0` · المدفوع > الإجمالي · مخزون سالب · TASK-081: القيم الفعلية (المدفوع/المتبقي) تُحسب عند القراءة عبر MockSupplierPaymentsData · ف-4-ب (المشتريات): MockPurchaseInvoiceDesktopService.CancelAsync حارسا المرتجعات/السندات المرحّلة — أُغلقت 2026-12-24 |
| 21 | `IPurchaseReportDesktopService` | Reports / Purchases | `MockPurchaseReportDesktopService` (2 — قراءة) | `MockPurchasesData` + `MockData` + `MockSuppliersData` | فرع Mock | `مؤهل للمراجعة` | — (TASK-081: GetPurchasesBySupplierAsync يعرض المدفوع/المتبقي الفعليين) |
| 22 | `IPurchaseReturnDesktopService` | Returns | `MockPurchaseReturnDesktopService` (6) | `MockReturnsData` + `MockData` + `MockSuppliersData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | كمية `0` · إرجاع أكبر من المشترى |
| 23 | `IReportDesktopService` | Reports | `MockReportDesktopService` (19 — قراءة) | 7 ملفات بيانات | فرع Mock | `مؤهل للمراجعة` | — |
| 24 | `ISalesInvoiceDesktopService` | Sales / POS | `MockSalesInvoiceDesktopService` (9) | `MockData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | كمية `0` · المدفوع > الإجمالي · مخزون سالب · بنود فارغة |
| 25 | `ISalesReportDesktopService` | Reports / Sales | `MockSalesReportDesktopService` (6 — قراءة) | `MockData` + `MockLookupsData` | فرع Mock | `مؤهل للمراجعة` | — |
| 26 | `ISalesReturnDesktopService` | Returns | `MockSalesReturnDesktopService` (6) | `MockReturnsData` + `MockData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | كمية `0` · إرجاع أكبر من المبيع |
| 27 | `ISettingsDesktopService` | Settings / Invoices | `MockSettingsDesktopService` (0) | قيم داخلية | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | دالتا الكتابة تعيدان النجاح دائماً (لا شاشة تستهلكهما) |
| 28 | `ISupplierDesktopService` | Suppliers | `MockSupplierDesktopService` (4) | `MockSuppliersData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | رفض تكرار الاسم |
| 29 | `ISupplierPaymentDesktopService` | Payments | `MockSupplierPaymentDesktopService` (3) | `MockSupplierPaymentsData` + `MockSuppliersData` + `MockPurchasesData` + `MockData` | فرع Mock | `مؤهل للمراجعة` | — (شهادة `mock-qa` 2026-12-24 — `TASK-081`: المدفوع/المتبقي الفعليان من البيت الواحد `MockSupplierPaymentsData.EffectivePaid/EffectiveRemaining` = المخزَّن عند الإنشاء + سندات الصرف المرحّلة؛ الإلغاء يحوّل الحالة ويُبقي رقم الفاتورة بلا أثر نقدي؛ التكرار يشمل الملغى؛ لا سقف لسند غير مرتبط؛ الرفض العربي كامل. الباك-إند: موافقة مكتوبة في §7 (2026-12-24 — نطاق TASK-081 فقط)) |
| 30 | `IThemeColorDesktopService` | Settings | `MockThemeColorDesktopService` (4) | افتراضيات `ThemePalette` | فرع Mock + فرع Direct (`Stage B` 2026-11-15) | `مؤهل للمراجعة` | — (القاعدة في `ThemePalette.ValidateAll` — `RULE-N172`) |
| 31 | `IUnitDesktopService` | Units | `MockUnitDesktopService` (6) | `MockLookupsData` | فرع Mock | `مؤهل للمراجعة` | — |
| 32 | `IUserDesktopService` | Users | `MockUserDesktopService` (7) | `MockSecurityData` | فرع Mock | `مؤهل جزئياً — تكافؤ الرفض ناقص` | لا رفض «اسم مستخدم مطلوب» في `CreateAsync`/`UpdateAsync`، و`Password` يتجاهله الـMock ⇒ كلمة المرور المكتوبة في `frmUserMaster` لا تعمل في الدخول (ف-6) |
| 33 | `IWarehouseDesktopService` | Warehouses / Inventory | `MockWarehouseDesktopService` (13) | `MockData` | فرع Mock | `مؤهل للمراجعة` | — (تدقيق `mock-qa` 2026-11-15: تكرار الاسم مرفوض في `Create`/`Update` + حماية التعطيل) |
| 34 | `IProfitByCustomerReportDesktopService` | Reports / Sales (`frmProfitByCustomerReport`) | `MockProfitByCustomerReportDesktopService` (1 — قراءة) | `MockData.Invoices` (15 فاتورة: 11 مُرحَّلة · 3 مسودات · 1 ملغاة — 7 عملاء · تواريخ نسبية `Today-10`…`Today`) + `MockData.ProductUnits.CostPrice` (`R-14`) عبر `MockSalesReportDesktopService.GetSalesByCustomerAsync` | فرعا Mock + Direct — **Stage B 2026-12-28**: `Program.cs:106` (Mock) · `Program.cs:145` (`DirectProfitByCustomerReportService` — فرع `else`) | `مؤهل للمراجعة` | — (شهادة `mock-qa` 2026-12-28 — `TASK-092` Stage A: المبيعات/عدد الفواتير/الأسماء تُستهلك من `MockSalesReportDesktopService.GetSalesByCustomerAsync` (بيت واحد للتجميع والتصفية الزمنية — `RULE-N169`) · التكلفة = مجموع (كمية سطر البيع × التكلفة من السطر أو `ProductUnits.CostPrice`) لسطور الفواتير المُرحَّلة خلال النطاق · الربح = إجمالي المبيعات − التكلفة · الهامش = الربح ÷ المبيعات × 100 (مقياس 0..100) · رفض عربي واحد: نطاق معكوس («تاريخ البداية يجب أن يكون قبل تاريخ النهاية») + حارس `clsValidation.IsDateRangeValid` في الشاشة · ~~**الباك-إند مقفل**: لا فرع Direct ولا `Business/**` ولا `RULE-N211` قبل موافقة مكتوبة على Stage B~~ — **Stage B نُفِّذ 2026-12-28 بموافقة مالك مكتوبة مسجَّلة في `TASK-092 §9`**: فرع `Direct` مُسجَّل مع بقاء Mock (`RULE-N168`) · `RULE-N211` كان **مُصلَحاً أصلاً (`TASK-036` — `SalesService.cs:580-581`)** ولا حاجة إلى إصلاحه هنا) |

**الخلاصة (قياس 2026-12-28 — بعد Stage B لعقد `IProfitByCustomerReportDesktopService` · `TASK-092`):** **36** واجهة `I*` في `Services/Interfaces/` · منها **32 عقد بيانات** (المستثنى 4 عقود تحتية: `IEventBus` · `ISessionService` · `INavigationService` · `INotificationService`) · **32** عقداً له `Mock*DesktopService` — **32 ملفاً** في `Services/Mock/` يطابقها · **32** مسجَّلاً داخل `if (appSettings.UseMockData)` · **32** في فرع `Direct` (عقد واحد Mock-only by design — `IEmployeeDesktopService` · والعقد `IProfitByCustomerReportDesktopService` صار بفرعين: Mock `Program.cs:106` + Direct `Program.cs:145` — Stage B 2026-12-28) · **48** ملفاً في `Services/Mock/` = **32** `Mock*DesktopService` + `MockAuthService` (غير قابل للحل في وضع التجربة — مرشَّح للحذف) + **11** `Mock*Data.cs` + `MockData.cs` + **3** مساعدات محاكاة (`MockStockLedger` · `MockSalesReturnLineLinks` · `MockInvoiceMath`).

> **الحكم الإجمالي للسجل: `مؤهل جزئياً — تكافؤ الرفض ناقص`** — **20** عقداً `مؤهل للمراجعة` و**12** `مؤهل جزئياً` و**0** `غير مؤهل`. لم يبقَ عقد يمنع مراجعة المالك (بوابة 0c)، لكن **الباك-إند مقفل لكل الوحدات** لسببين: نقص التكافؤ في 12 عقداً، و**سجل الموافقات المكتوبة الفارغ** (§7) — `RULE-N177`.

> **تصحيح مؤرَّخ (2026-12-28):** عبارة «سجل الموافقات المكتوبة الفارغ» أعلاه **تاريخية** — لم تعد صحيحة: §7 يحمل الآن **6 صفوف** موافقات مكتوبة (آخرها **2026-12-28** — `TASK-092` Stage B لعقد `IProfitByCustomerReportDesktopService`) · **ويبقى الباك-إند مقفلاً لبقية الوحدات** (`RULE-N177`): فُتح فقط ما نصّت عليه كل موافقة.

---

## 4) دليل مراجعة المالك — الوحدات والشاشات (21 وحدة + الهيكل)

> لكل صف: افتح الشاشة من `frmMain` في وضع التجربة، ثم نفّذ خطوات القسم 5. الشاشات بين قوسين هي ملفات `frm*` الفعلية.

| الوحدة | عدد الشاشات | الشاشات | عقود البيانات | الحكم |
|---|---|---|---|---|
| CashBoxes | 2 | `frmCashBoxMaster` · `frmCashBoxTransactions` | `ICashBoxDesktopService` | ⚠️ جزئي — تكافؤ الرفض |
| Categories | 1 | `frmCategoryMaster` | `ICategoryDesktopService` | ✅ مؤهل |
| CustomerReceipts | 1 | `frmCustomerReceiptsMaster` (مدمجة — `F-004` 2026-11-18) | `ICustomerReceiptDesktopService` | ✅ مؤهل |
| Customers | 3 | `frmCustomerMaster` · `frmCustomerSelection` · `frmCustomerStatement` | `ICustomerDesktopService` | ⚠️ جزئي — تكافؤ الرفض |
| Dashboard | 1 | `frmDashboard` (+ `ctrlDashboard`) | `IDashboardDesktopService` | ✅ مؤهل |
| Employees | 1 | `frmEmployeeMaster` | `IEmployeeDesktopService` | ⚠️ جزئي — تكافؤ الرفض (Mock-only) |
| Expenses | 1 | `frmExpensesMaster` (مدمجة — `F-004` 2026-11-18) | `IExpenseDesktopService` | ✅ مؤهل |
| Inventory | 16 | `frmInventory` · `frmInventoryList` · `frmInventoryAddProduct` · `frmInventoryBarcode` · `frmInventoryFifo` · `frmListInventoryTransactions` · `frmListInventoryBatches` · `frmListInventoryAdjustments` · `frmAddUpdateInventoryAdjustment` · `frmOpeningStock` · `frmWarehouseTransferNew` · `frmStocktakingNew` + 4 نوافذ طباعة | `IInventoryDesktopService` · `IInventoryBatchDesktopService` · `IInventoryAdjustmentDesktopService` · `IWarehouseDesktopService` | ⚠️ جزئي — `IInventoryBatch` و`IWarehouse` بلا رفض تكرار |
| Payments | 1 | `frmCRUDSupplierPaymentsMaster` (مدمجة — نمط MASTER) | `ISupplierPaymentDesktopService` | ✅ مؤهل |
| POS | 1 | `frmPOS` | `IProductDesktopService` · `ISalesInvoiceDesktopService` · `ICustomerDesktopService` · `IWarehouseDesktopService` · `ICashBoxDesktopService` | ⚠️ جزئي — تكافؤ الرفض |
| Products | 4 | `frmCRUDCProductMaster` · `frmProductUnitMaster` · `frmProductSelection` · `frmImportProductsExcel` | `IProductDesktopService` | ⚠️ جزئي — تكرار الباركود |
| Purchases | 9 — **الحيّة منها 2** | `frmListPurchases` · `frmPurchaseInvoice` · **+ 7 نماذج ميتة** (`frmPurchaseItem` · `frmPurchaseItemInfo` · `frmPurchaseCurrency` · `frmPurchaseDiscount` · `frmPurchaseOtherDetails` · `frmPurchaseInvoicePrint` · `frmSupplierStatement` — تدقيق `D-03`: صفر مستدعٍ، مرجع `Program.cs` فقط) | `IPurchaseInvoiceDesktopService` · `ISupplierDesktopService` | ⚠️ جزئي — كمية `0` · مدفوع > إجمالي |
| Reports | 31 | 31 تقريراً في ستة مجلدات تصنيفية (`Sales/` · `Purchases/` · `Inventory/` · `Financial/` · `CustomersSuppliers/` · `CashBox/`) | ستة عقود تقارير (منها `IProfitByCustomerReportDesktopService` — `TASK-092` 2026-12-28) | ✅ مؤهل (قراءة فقط) |
| Returns | 2 | `frmListReturns` + المحرّران الموحّدان (`frmAddUpdateSalesInvoice` بوضع «مرتجع بيع» — `TASK-017` · `frmAddUpdatePurchaseInvoice` بوضع «مرتجع شراء» — `TASK-018`) — `frmSalesReturn` و`frmPurchaseReturn` حُذفتا | `ISalesReturnDesktopService` · `IPurchaseReturnDesktopService` | ⚠️ جزئي — تكافؤ الرفض |
| Sales | 2 | `frmListSales` · `frmAddUpdateSalesInvoice` | `ISalesInvoiceDesktopService` | ⚠️ جزئي — كمية `0` · مدفوع > إجمالي |
| Settings | 2 | `frmChangeSystemColorsSettings` · `frmFormatingSetting` | `IThemeColorDesktopService` · `IFormatSettingsDesktopService` | ✅ مؤهل (المرحلة أ) |
| Suppliers | 2 | `frmSupplierMaster` · `frmSupplierSelection` | `ISupplierDesktopService` | ⚠️ جزئي — تكافؤ الرفض |
| Tools | 1 | `frmCalculator` | — (لا مسار بيانات) | لا ينطبق |
| Units | 1 | `frmUnitMaster` | `IUnitDesktopService` | ✅ مؤهل |
| Users | 3 | `frmUserMaster` · `frmPasswordChange` · `frmBackup` | `IUserDesktopService` · `IBranchDesktopService` · `IAuthDesktopService` · `IBackupDesktopService` | ⚠️ جزئي — تكافؤ الرفض (`IUserDesktopService` — ف-6) · و`frmBackup` و`frmPasswordChange` مؤهلان |
| Warehouses | 1 | `frmWarehouseMaster` | `IWarehouseDesktopService` | ⚠️ جزئي — تكرار الاسم |
| الهيكل (root) | 2 | `frmLogin` · `frmMain` | `IAuthDesktopService` | ✅ مؤهل — الدخول بالحساب + `123456` (`MockAuthDesktopService`) |

**الإجمالي (عدّ فعلي):** **95 نموذج `frm*`** في `Screens/**` (منها 31 تقريراً) · **89** ذات مسار بيانات، منها **89** تُفتح وتُحفظ بلا قاعدة بيانات و**0** غير مؤهلة · **6** بلا مسار بيانات (`frmCalculator` + خمس نوافذ طباعة/معاينة: `frmStocktakingPrint` · `frmStocktakingPrintAdjustment` · `frmStocktakingPrintCard` · `frmWarehouseTransferPrint` · `frmPurchaseInvoicePrint`).

---

## 5) قائمة مراجعة UI & UX التي ينفّذها المالك (لكل وحدة)

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | شغّل التطبيق بـ`UseMockData = true`، اختر الحساب من القائمة واكتب `123456` (الحسابات: `admin` · `cashier1` · `accountant1` · `warehouse1` · `locked_test`) | تدخل `frmMain` وعنوانها يحوي «وضع التجربة (Mock)» · `locked_test` يُرفض بحكم القفل |
| 2 | افتح شاشة الدليل/الماستر في الوحدة | تُفتح في **وضع العرض**، الحقول معطّلة، `lblMode` = «وضع العرض» |
| 3 | اضغط «جديد» (أو `F2`) | الحقول تُفعّل وتُفرَّغ، `lblMode` = «إضافة … جديد»، «حفظ» مفعّل |
| 4 | احفظ بلا تعبئة حقل إلزامي | رفض عربي من الـMock (تكافؤ `RULE-N167`) — لا استثناء صامت |
| 5 | أدخل سجلاً صحيحاً واحفظ | يظهر في الشبكة فوراً، السطر يُحدَّد، `lblMode` = «تعديل …: <الاسم>» |
| 6 | كرّر نفس الكود/الباركود | رفض عربي «مكرر» — لا سطر ثانٍ |
| 7 | جرّب `Enter`/`Tab`/الأسهم داخل الحقول | التنقل يعمل، القيمة الحالية تُحدَّد، الحقل النشط يتلوّن، لا يقفز خارج الشاشة |
| 8 | جرّب `F5` ثم «مسح التصفية» | `F5` يعيد تحميل كل شيء ويُرجع وضع العرض · «مسح التصفية» يمسح التصفية فقط بلا إعادة تحميل |
| 9 | في شاشة مستند (فاتورة/سند/مستند مخزون): أضف سطراً بكمية `0` ثم احفظ | رفض عربي (كمية صفر) |
| 10 | في شاشة دفع: أدخل مبلغاً أكبر من المتبقي | رفض عربي (المبلغ > المتبقي) — إن نجح فالسجل ناقص التكافؤ (بند ف-4) (ف-4 مغلقة — TASK-081 2026-12-24) |
| 11 | عطّل سجلاً ثم أعد تنشيطه | الدورة تعمل، السطر يُحدَّد، رسالة عربية |
| 12 | افتح تقريراً من «التقارير» في وضع التجربة | يعرض بيانات تجريبية بلا قاعدة بيانات، وزر التصدير يعمل |

> **تحذير مقصود (2026-11-14):** الخطوتان **4** و**6** و**9** و**10** **ستفشل حالياً** في شاشات البيع والشراء والمرتجعات وسند الصرف والماسترات المعلَّمة `مؤهل جزئياً — تكافؤ الرفض ناقص` (§3) — لأن الـMock لا يرفض بعدُ: كمية `0` · المدفوع > الإجمالي · الباركود/الاسم المكرر · الإفراط في الإرجاع. هذا **نقص تكافؤ معلن** (بند ف-5) لا عيب في الشاشة: كل رفض يمرّ اليوم سُيغلق في موجة تكافؤ داخل الـMock وحدها، بلا باك-إند. الخطوتان **3** و**5** و**8** و**11** صالحة في كل الوحدات لتقييم UI & UX الآن.

---

## 6) الفجوات المفتوحة (تُغلق بوكيل واحد لكل ملف — `RULE-N158`)

| البند | الفجوة | الملف/الموضع | المالك المقترح | الحالة |
|---|---|---|---|---|
| ف-1 | ✅ **مغلقة (موجة Auth/Backup 2026-11-14):** `MockAuthDesktopService` يطبّق `IAuthDesktopService` بالكامل (دخول + تغييرا كلمة المرور)، مسجَّل في فرع Mock، ويستهلك `MockSecurityData` (5 حسابات + كلمة مرور تجريبية `123456`)، ويرفض: اسم مستخدم فارغ/غير موجود · حساب مقفل · حساب معطّل · كلمة مرور فارغة/خاطئة · قفل بعد 5 محاولات · كلمة حالية فارغة/خاطئة · جديدة فارغة/قصيرة/مطابقة للحالية · تأكيد غير متطابق — كلها عربية، والنجاح يخزّن الكلمة الجديدة و`MustChangePassword = false` | `Services/Mock/MockAuthDesktopService.cs` · `MockSecurityData.cs` · `Program.cs` (فرعا Mock/Real) | — | ✅ **مغلقة** |
| ف-2 | ✅ **مغلقة (موجة Auth/Backup 2026-11-14):** `MockBackupDesktopService` + `MockBackupData` (6 أسماء بالاصطلاح الرسمي عبر `BackupFileNameHelper` + اسم قديم) مسجَّل في فرع Mock — `frmBackup` تُفتح وتُنشئ وتستعيد بلا قاعدة بيانات. رفض «يجب تحديد ملف النسخة الاحتياطية.» مطابق حرفياً لحرّاس `DirectBackupService` | `Services/Mock/MockBackupDesktopService.cs` · `MockBackupData.cs` · `Program.cs` | `ui-agent` | ✅ **مغلقة** |
| ف-3 | **مغلقة بالتدقيق (2026-11-14):** `MockInventoryDesktopService` فيه 5 رفض، ولا شاشة تكتب مخزوناً عبر هذا العقد (`frmAddUpdateSalesInvoice` · `frmProductSelection` · `frmListInventoryTransactions` تقرأ فقط، و`frmOpeningStock` يحفظ عبر `IInventoryAdjustmentDesktopService`) | `Services/Mock/MockInventoryDesktopService.cs` | — | ✅ **مغلقة** |
| ف-4 | `MockSupplierPaymentDesktopService`: لا رفض «المدفوع > المتبقي»، و`CancelAsync` **تحذف السند** بدل حالة إلغاء (`RULE-004`)، و`PostAsync`/`CancelAsync` خارج الواجهة | `Services/Mock/MockSupplierPaymentDesktopService.cs` | `ui-agent` | ✅ **مغلقة (شهادة `mock-qa` 2026-12-24 — `TASK-081`):** الرفض العربي كامل (المبلغ/المورد/الفاتورة/المتبقي الفعلي/الصندوق/الرقم ≤0/المكرر) · `CancelAsync` يُبقي السند «ملغي» ويحفظ `PurchaseInvoiceId` ولا يمسّ الفاتورة · لا أثر نقدي · الفاتورة تُختار مجدداً |
| ف-4-ب | ✅ **مغلقة (2026-12-24 — `TASK-081`):** `MockPurchaseInvoiceDesktopService.CancelAsync` يرفض إلغاء فاتورة عليها مرتجع شراء مرحّل أو سند صرف مرحّل مرتبط بنصّي BLL حرفياً | `Services/Mock/MockPurchaseInvoiceDesktopService.cs` | `ui-agent` | ✅ **مغلقة** |
| ف-5 | **تكافؤ الرفض ناقص في 12 عقداً** — التفصيل عمود «ما ينقص» في §3 (البيع/الشراء/المرتجعات: كمية `0` · مدفوع > الإجمالي · مخزون سالب · إفراط في الإرجاع؛ والماسترات: تكرار الباركود/الاسم/الهاتف) | ملفات `Services/Mock/Mock*DesktopService.cs` المعلَّمة `مؤهل جزئياً` | `ui-agent` (وكيل واحد لكل ملف) | **مفتوح — موجة تكافؤ** |
| ف-6 | `MockUserDesktopService`: `CreateAsync` لا يرفض اسماً فارغاً، و`CreateAsync`/`UpdateAsync` **يتجاهلان `Password`** — فحقل كلمة المرور في `frmUserMaster` يُحفظ بلا أثر ويعمل الدخول بالافتراضية `123456`؛ ورسالة `ResetPasswordAsync` تذكر «(12345678)» وهي قيمة لا وجود لها | `Services/Mock/MockUserDesktopService.cs` · `Screens/Users/Forms/frmUserMaster.cs` | `ui-agent` | **مفتوح — تكافؤ (مجمِّد لحكم Users الكامل)** |
| ف-7 | **انحراف سجل:** عقدان مسجَّلان في فرع Mock بلا صف في §3 (`IStocktakingDesktopService` · `IWarehouseTransferDesktopService`) وصفّان لِعقدين لم يعودا موجودين (`IBranchDesktopService` · `IEmployeeDesktopService`)، ومراجع أسطر قديمة | `docs/MOCK-COVERAGE.md` §3 · `Program.cs` | الـOrchestrator (السجل) + `mock-qa` لكل عقد | **مفتوح — انحراف سجل** |
| ف-8 | **الشراء في الوضع التجريبي لا يُنشئ دفعات إطلاقاً:** `MockPurchaseInvoiceDesktopService.PostAsync` يحرّك الرصيد بـ`MockStockLedger.Apply` وحده ⇒ `MockInventoryData.Batches` لا تستقبل دفعة شراء، فتاريخ الانتهاء على سطر الشراء لا يُخزَّن في أي دفعة تجريبية (RULE-N206/RULE-N217) — يقاس في QA بفتح `frmListInventoryBatches` بعد ترحيل شراء | `Services/Mock/MockPurchaseInvoiceDesktopService.cs` (+`MockStockLedger`) | `implement-agent` (Mock فقط) | **مفتوح — شريحة مستقلة** |
| ف-9 | **انحراف دلالة الكمية بين الـMock وBLL في التسويات:** الـMock يستخدم الفرق (`actual − expected`) في الإضافة/الرصيد الافتتاحي/الخصم، وBLL يستخدم `ActualQuantity` كاملاً فيهما ويحتفظ بالفرق للتصحيح وحده. مقيس: إضافة `expected = actual = 5` ⇒ BLL يرفض بلا تاريخ ويُنشئ دفعة 5، والـMock يقبل بلا دفعة · تصحيح بفرق صفر ⇒ BLL يُرحّل بلا حركة والـMock يرفض. **الحكم على BLL قرار مالك** (باك-إند مجمَّد) | `Business/Services/InventoryAdjustmentService.cs` · `Services/Mock/MockInventoryAdjustmentDesktopService.cs` | المالك (قرار) ثم `backend-architect`/`implement-agent` | **مفتوح — قرار مالك** |
| ف-10 | `ADJ-2026-003` سطر معجون الطماطم المزروع كان بلا تاريخ انتهاء فصار غير قابل للترحيل ولا للإصلاح من الشاشة (شبكة قراءة فقط) | `Services/Mock/MockInventoryData.cs` | `implement-agent` | ✅ **مغلقة (2026-12-14 — `TASK-046`):** السطر صار `ExpiryDate = 2027-06-30` والمسودة قابلة للترحيل |

> **قاعدة:** فجوة `RULE-N173` لا تُغلق بتعديل الشاشة — تُغلق بإضافة الـMock/seeds/التسجيل/التكافؤ، ولا يُعلن أي module «مؤهلاً» في هذا السجل قبل ذلك، و**لا يُلمس باك-إند الوحدة** أثناء إغلاق فجوته (`RULE-N177`/`RULE-N178`).

---

## 7) قفل الباك-إند وبوابة الفتح (`RULE-N177`/`RULE-N178`)

**القاعدة (على مستوى النظام كله — 2026-11-14):** لا يُعدَّل باك-إند أي وحدة قبل أن تخرج من هذه الدورة بالترتيب.

```text
(1) تغطية Mock كاملة      Mock*DesktopService + seeds عربية + تسجيل في فرع Mock + تكافؤ رفض
        ↓
(2) مراجعة المالك          بناء الـMock يُسلَّم ← المالك يفتح الشاشات ويحفظ بلا قاعدة بيانات
        ↓
(3) موافقة مكتوبة          تاريخ + نص المالك صريح («موافق على الباك-إند») — يُسجَّل هنا وفي تقرير التسليم
        ↓
(4) الباك-إند يُفتح        Models → DataAccess (ترحيل) → Business (BLL/DTO) → Services/Direct + فرع DI الحقيقي
```

| الحالة في §3 | معنى قفل الباك-إند | ما يُسمح فوراً |
|---|---|---|
| `مؤهل للمراجعة` بلا موافقة مكتوبة | **مقفل**: لا `Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` · ترحيل · seeder | إصلاحات UI/UX داخل الـMock · إصلاحات بناء (بند الاستثناءات في `RULE-N178`) |
| `مؤهل للمراجعة` + موافقة مكتوبة مؤرَّخة | **مفتوح** — Stage B مسموح للوحدة نفسها فقط | 4 موجات Stage B بالترتيب |
| `مؤهل جزئياً — تكافؤ الرفض ناقص` | **مقفل** حتى يُغلق نقص التكافؤ أو يقبل المالك النقص كتابةً — **ويبقى شرط الموافقة المكتوبة المؤرَّخة على سلوك الـMock واجباً** (الصف الأول) | إصلاح تكافؤ الرفض في `Mock*` |
| `غير مؤهل — فجوة تغطية` | **مجمَّد الباك-إند**: لا `Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` ولا ترحيل — الحظر على الباك-إند لا على إغلاق التغطية | إغلاق الفجوة فقط (Mock/seeds/تسجيل/تكافؤ) |

**سجل الموافقات المكتوبة (Stage B):**

| التاريخ | الوحدة | نص المالك الحرفي | ما راجعه | نطاق الباك-إند المفتوح |
|---|---|---|---|---|
| 2026-11-15 | Settings — `frmChangeSystemColorsSettings` · `frmFormatingSetting` | «write real code for frm*Settings» ثم «must do this work» | شاشتا الإعدادات في وضع التجربة — `IThemeColorDesktopService` و`IFormatSettingsDesktopService`، كلاهما `مؤهل للمراجعة` في §3 | `Services/Direct/DirectThemeColorService` · `DirectFormatSettingsService` · فرع DI الحقيقي + تحميل التفضيلات عند الإقلاع. **لا نموذج ولا ترحيل:** التخزين في `SystemSettings` القائم عبر `IStoreSettingsService` |
| 2026-11-15 | Reports (`IReport` · `IFinancialReport` · `ISalesReport`) · Categories · Settings (`ISettingsDesktopService`) | «fix all» | إغلاق الحقول الناقصة في `Services/Direct/**` (P-04…P-08) — كل هذه العقود `مؤهل للمراجعة` في §3، ومراجعة المالك لسلوكها جرى في جولة الـMock | `Services/Direct/DirectReportService` · `DirectFinancialReportService` · `DirectSalesReportService` · `DirectCategoryService` · `DirectSettingsService` — **بلا تغيير عقد ولا ترحيل** |
| 2026-11-23 | Inventory — تكافؤ `IInventoryAdjustmentDesktopService` | «use subagents for work fast» (متابعة موجة المخزون) | تحويل الوحدة الأساسية + دفعة لكل سطر زيادة + رفض الإلغاء بلا دفعة في **الوضع التجريبي** ليماثل الحقيقي (`RULE-N167`)؛ والحكم **يبقى** `مؤهل جزئياً — تكافؤ الرفض ناقص` حتى إغلاق `ف-OPS-1..4` — طلب الوكيل ألّا يُرفع بلا شهادة | `Desktop/Services/Mock/MockInventoryAdjustmentDesktopService.cs` · `MockStockLedger.cs` — **صفر باك-إند · صفر عقد · صفر هيكل** |
| 2026-11-23 | Inventory — `IInventoryService` (زيادة الرصيد) + `IInventoryAdjustmentDesktopService` | «if we can start to Update and implementation in project code we now at step 1 and we must to finish in order review and register this details before we start» | المالك أمر بالتنفيذ على مراحل مرتّبة **بعد** تسجيل التفاصيل؛ والقياس أثبت عيبين في المسار نفسه: `IncreaseStockAsync` يُنشئ الرصيد **بصفر** (`docs/Inventory.md` §12.5 بند 12) و`PostAsync` لا يحوّل بـ`Factor` ولا يُنشئ دفعة (بندا 4/5) ⇒ الموافقة **مقيَّدة بهذين الإصلاحين** ولا ترفع حكم `مؤهل جزئياً — تكافؤ الرفض ناقص` | `Business/Services/{InventoryService,InventoryAdjustmentService}.cs` · تكافؤ `Mock*` · عمود عرض في `frmOpeningStock` — **بلا نموذج · بلا ترحيل · بلا تغيير هيكل** |
| 2026-12-24 | Payments + Purchases (`TASK-081` — `ISupplierPaymentDesktopService` · `IPurchaseInvoiceDesktopService` · تقرير المشتريات) | «المهمة: تصحيح منطق (Logic) شاشة سندات صرف الموردين الجديدة `frmCRUDSupplierPaymentsMaster` وما يرتبط بها في الباك-إند والـMock، بعد مراجعة مستقلة بـ`code-reviewer`، وإغلاق جميع العيوب، ثم تحديث التوثيق القديم، دون أي commit/push قبل سؤال المالك.» ثم «1 نعم» (DeleteAsync ⇒ CancelAsync) و«2 نعم» (commit واحد) و«3 نفذ الان» | شهادة `mock-qa` لوحدة سندات صرف الموردين `مؤهل للمراجعة` (ف-4 مغلقة) + مراجعة `code-reviewer` الجولة الثانية `PASS` (0B/0M) + Security Pass | `Business/Helpers/SupplierPaymentApplicationCalculator.cs` (جديد) · `Business/Services/{SupplierPaymentService,PurchaseService,PurchaseReportService,SupplierPaymentApplicationService}.cs` · `DataAccess/Repositories/ReportRepository.cs` (`GetPurchasesReportAsync` فقط) · `Services/Mock/*` — **بلا نموذج · بلا ترحيل · بلا تغيير هيكل** |
| 2026-12-28 | Reports / Sales — `IProfitByCustomerReportDesktopService` (`frmProfitByCustomerReport` — `TASK-092`) | «الاختبار اليدوي اللي فوق مقبض جاهز … ابدأ نفذ رقم اثنين» (النص الحرفي وسياقه في `docs/TASKS/TASK-092-profit-by-customer-contract.md §9`) | تقرير «الربح حسب العميل» في وضع المحاكاة — حكم §3 `مؤهل للمراجعة` (شهادة `mock-qa` 2026-12-28) · `ISS-125` صار `Awaiting Manual Verification` (لم يُغلق — بانتظار تحقق المالك) | BLL `GetProfitByCustomerAsync` (`ISalesReportService`/`SalesReportService`) + `DirectProfitByCustomerReportService` + فرع Direct في `Program.cs:145` (مع بقاء Mock في `Program.cs:106`) — **بلا نموذج · بلا ترحيل · بلا تغيير هيكل** · `RULE-N211` مُصلَح أصلاً في `TASK-036` (`SalesService.cs:580-581`) — ليس جزءاً من الإصلاح · المرجع: `TASK-092 §9` و§11 |

> **الموافقة لا تفتح إلا وحدتها:** بقية الوحدات تبقى مقفلة الباك-إند (`RULE-N177`/`RULE-N178`)، وتُقيَّد كل موافقة هنا بالشكل: `التاريخ · الوحدة · نص المالك الحرفي · ما راجعه`.

**ملاحظات القفل:**
- **ملاحظة (2026-12-28 — `TASK-092` Stage B · `IProfitByCustomerReportDesktopService`):** العقد **فُتح Stage B بموافقة مالك مكتوبة مسجَّلة 2026-12-28 في §7 من هذا السجل وفي `TASK-092 §9`** ⇒ أُضيف `DirectProfitByCustomerReportService` (`Services/Direct/`) ومُسجَّل في فرع `else` (`Program.cs:145`) مع بقاء `MockProfitByCustomerReportDesktopService` في فرع `if (appSettings.UseMockData)` (`Program.cs:106`) — **فرعان مسجَّلان** (`RULE-N168`). `RULE-N211` **مُصلَح أصلاً (`TASK-036` — `SalesService.cs:580-581`)** فلا حاجة إلى إصلاحه هنا (تصحيح مؤرَّخ 2026-12-28). `ISS-125` ما زال `Awaiting Manual Verification` (لم يُغلق) بانتظار تحقق المالك في المحاكاة والوضع الحقيقي. النطاق المفتوح = العقد/وحدته فقط؛ **بقية الوحدات تبقى مقفلة الباك-إند** (`RULE-N177`).
- *(تاريخي — صُحِّح 2026-12-28)* **ملاحظة (2026-12-28 — `TASK-092` Stage A · `IProfitByCustomerReportDesktopService`):** العقد الجديد **مجمَّد الباك-إند** — لا `Business/**` · لا `DataAccess/**` · لا `Models/**` · لا `Services/Direct/**` · لا فرع DI حقيقي · ولا إصلاح `RULE-N211` — قبل **موافقة مالك مكتوبة مؤرَّخة** على Stage B (`RULE-N166`/`RULE-N177`). `MockProfitByCustomerReportDesktopService` مسجَّل في فرع `if (appSettings.UseMockData)` فقط (`Program.cs:106`). حكم `mock-qa` (2026-12-28): `مؤهل للمراجعة` (بوابة 0c) · وموافقة المالك 2026-12-28 («أ) عقد ربح حقيقي») كانت على **فتح `TASK-092`** لا على Stage B · و`ISS-125` يبقى `In Progress` حتى اختبار المالك والموافقة المكتوبة.
- القفل **لا يُعيد فتح وحدة مغلقة** ولا يُلغي عملاً مكتملاً؛ يحكم **التغيير التالي** على وحدتها (`RULE-N178`).
- **لا وحدة مجمَّدة تغطيةً بعد 2026-11-14:** ف-1 وف-2 مغلقتان و**0** عقد `غير مؤهل` ⇒ كل الشاشات قابلة لمراجعة المالك (بوابة 0c). **والباك-إند مقفل لبقية الوحدات**؛ سجل الموافقات المكتوبة صار يحمل صفوفاً (آخرها `TASK-092` — 2026-12-28 لعقد `IProfitByCustomerReportDesktopService` · وقبلها `TASK-081` — 2026-12-24 لنطاق سندات صرف الموردين/المشتريات المذكور فيه فقط) — وما لم يُذكر فيه يبقى مقفلاً — ويُضاف شرط إغلاق ف-6 (أو قبول مكتوب بالنقص) قبل رفع `IUserDesktopService` إلى `مؤهل للمراجعة`.
- صف `IAuthDesktopService` في §3 حكمه الآن **`مؤهل للمراجعة`** (كان `غير مؤهل`) — ولا يُقلب الحكم إلا بتدقيق `mock-qa`؛ بوابة 0c وقفل الباك-إند يقرآن المفردات الثلاث فقط (`RULE-N175`).
- الاستثناءات الثلاثة المنصوصة في `RULE-N178` (خطأ بناء يمنع الترجمة · أمن عاجل معلَّن للمالك · تصحيح يفرضه `AGENTS.md` بلا تغيير سلوك مالي) تُدوَّن في تقرير التسليم.
- **قاعدة الفحص للـOrchestrator:** أي حزمة عمل (brief) تحمل ملفاً من `Business/**` · `DataAccess/**` · `Models/**` · `Services/Direct/**` تُرفض ما لم تذكر حكم هذا السجل للوحدة + نص الموافقة وتاريخها (`RULE-N160`/`RULE-N177`) — وهذه هي **بوابة 0d** في `docs/prompts/ORCHESTRATOR.md` §8.

---

## 8) بروتوكول التحديث

**تحديث 2026-12-28 (إغلاق الشريحة الأخيرة `G9` والانتقال إلى الوضع الحقيقي — قرار المالك):** `appsettings.json` صار **`UseMockData = false`** (الوضع الحقيقي — قاعدة `SalesSystem_V1_Test`) · **الوضع الافتراضي للتشغيل الآن حقيقي**، **وسجل المحاكاة هذا يبقى مرجعاً** والرجوع إلى الوضع التجريبي بتبديل المفتاح فقط (`UseMockData = true` · §2) · `ISS-125` أُغلق `Closed` بقرار المالك 2026-12-28 («نغلق كل التفاصيل هذه» · [ISSUES-REGISTER.md](../QUALITY/ISSUES-REGISTER.md): `0` مفتوح · `101` مغلق · `30` مؤجَّل) · دورة الاختبار الجديدة على الوضع الحقيقي تبدأ من `G1` ضمن `TASK-093` · ⏳ **ترحيل المالك معلّق** (`CashReversals` + 6 أعمدة NULL — `RULE-N216`).

**تحديث 2026-12-28 (`TASK-092` — Stage B لعقد «الربح حسب العميل»):** `IProfitByCustomerReportDesktopService` صار **فرعان مسجَّلان** — `MockProfitByCustomerReportDesktopService` (`Program.cs:106`) + `DirectProfitByCustomerReportService` (`Program.cs:145`) — بموافقة مالك مكتوبة مسجَّلة 2026-12-28 في `TASK-092 §9` (`RULE-N166`/`RULE-N168`). الباك-إند: `GetProfitByCustomerAsync` في BLL + غلاف `Direct*` (بلا نموذج/ترحيل/هيكل) · بناء `0 Errors` · اختبارات `185/185` (173+12) · مراجعة `code-reviewer`: `PASS WITH NOTES` (0 Blocker · 0 Major · 8 Minor) · Security `0/0/0` · `mock-qa`: `مؤهل للمراجعة`. **`RULE-N211` كان مُصلَحاً أصلاً (`TASK-036` — `SalesService.cs:580-581`)** — لم يُفتح لأجله شيء (تصحيح مؤرَّخ 2026-12-28). الأعداد بعد Stage B: **36** واجهة `I*` · **32** عقد بيانات · **32** `Mock*DesktopService` · **32** في فرع Mock · **32** في فرع Direct (كانت 31). و`ISS-125` صار `Awaiting Manual Verification` (لم يُغلق — بانتظار تحقق المالك · [ISSUES-REGISTER.md](../QUALITY/ISSUES-REGISTER.md)). **القيود المعلنة:** فواتير ما قبل `TASK-036` تكلفتها 0 ⇒ ربحها كامل المبيعات · المرتجعات لا تُخصم (نفس قاعدة `GetSalesByCustomerAsync`/المحاكاة) · الاختبارات الآلية تحرس الدوال النقية لا مسار الاستعلام.

**تحديث 2026-12-28 (`TASK-092` — تصديق `mock-qa` لعقد «الربح حسب العميل» — Stage A):** إضافة `IProfitByCustomerReportDesktopService` (`Services/Interfaces/` — جديد) ⇒ `MockProfitByCustomerReportDesktopService` يطبّق نفس الواجهة، مسجَّل في فرع `if (appSettings.UseMockData)` فقط (`Program.cs:106`) — **لا فرع Direct** (Stage A — الباك-إند مقفل `RULE-N177` حتى موافقة مكتوبة على Stage B). حكم `mock-qa`: `مؤهل للمراجعة` — لا فجوات مانعة. المصدر: `MockData.Invoices` (15 فاتورة: 11 مُرحَّلة · 3 مسودات · 1 ملغاة — 7 عملاء · تواريخ نسبية `Today-10`…`Today`) + `MockData.ProductUnits.CostPrice` (`R-14`) عبر `MockSalesReportDesktopService.GetSalesByCustomerAsync` · رفض عربي واحد (نطاق معكوس) + حارس `clsValidation` في الشاشة. الأعداد بعد الإضافة: **36** واجهة `I*` في `Services/Interfaces/` · **32** عقد بيانات (+4 عقود تحتية) · **32** `Mock*DesktopService` · **32** مسجَّلاً في فرع Mock · **31** في فرع Direct. و`ISS-125` يبقى `In Progress` (الملاحظة في `docs/QUALITY/ISSUES-REGISTER.md`).

**تحديث 2026-12-24 (`TASK-081` — تصديق `mock-qa` لوحدة سندات صرف الموردين):** `ISupplierPaymentDesktopService` ⇒ `مؤهل للمراجعة` (ف-4 مغلقة) · القيم الفعلية للمدفوع/المتبقي تُحسب من سندات الصرف المرحّلة المرتبطة عبر `MockSupplierPaymentsData` · الإلغاء يحوّل الحالة ويُبقي `PurchaseInvoiceId` ولا يمسّ الفاتورة · ف-4-ب مغلقة بحارسَي الإلغاء في `MockPurchaseInvoiceDesktopService` · التقرير العام وتقرير المشتريات يعرضان القيم الفعلية · الباك-إند مُرخَّص بهذه المهمة بموافقة المالك المكتوبة في §7 — ولا يُفتح لغيره.

**تحديث 2026-12-24 (رسائل رفض الدخول — Mock/UI فقط):** `MockAuthDesktopService.LoginAsync` يُعيد رسائل عربية صريحة ورمزاً لكل حالة: اسم مستخدم فارغ ⇒ «اسم المستخدم مطلوب.»/`VALIDATION_ERROR` · غير موجود ⇒ «اسم المستخدم غير موجود.»/`NOT_FOUND` · مقفل ⇒ «الحساب مقفل بسبب تكرار محاولات الدخول الخاطئة — راجع مسؤول النظام.»/`ACCOUNT_LOCKED` · معطّل ⇒ «الحساب معطّل — لا يمكن تسجيل الدخول.»/`FORBIDDEN` · كلمة مرور خاطئة ⇒ «كلمة المرور غير صحيحة.»/`UNAUTHORIZED` (والمحاولة التي تبلغ الحد الأقصى تُقفل وتُبلَّغ برسالة القفل و`ACCOUNT_LOCKED`). و`frmLogin` يعرض الرسالة في `lblError` والرمز في `lblErrorCode` الجديد («رمز الخطأ: <CODE>»، مخفي لأخطاء الإدخال المحلية) ويوجّه الأيقونة/الومضة/التركيز إلى `cmbUsers` لحالات الحساب وإلى `txtPassword` لخطأ كلمة المرور، ويُغلق زر «🚪 خروج (Esc)» بمسار `Close()` نفسه. **صفر تغيير باك-إند/عقد/هيكل** — `SalesSystem.Business/Services/AuthService.cs` يبقى مقفلاً ورسائله أقدم (فرق Mock↔Real معروف — بند متابعة عند موافقة مكتوبة). الحكم في §3 لم يتغير (`مؤهل للمراجعة`).

**تحديث 2026-11-15 (Stage B — وحدة الإعدادات فقط):** `IThemeColorDesktopService` و`IFormatSettingsDesktopService` خرجا من «Mock-only by design» إلى **فرعين مسجَّلين**: `Mock*` داخل `if (appSettings.UseMockData)` و`Direct*` في `else` (`DirectThemeColorService` · `DirectFormatSettingsService`) — بموافقة المالك المكتوبة في §7 (2026-11-15). الحفظ الحقيقي في جدول `SystemSettings` القائم عبر `IStoreSettingsService` **بلا كيان جديد ولا ترحيل**، والتحقق/التطبيق في بيتهما الواحد (`ThemePalette.ValidateAll`/`TryApplyAll` · `clsFormat.ValidateAll`/`TryApplyAll`). أحكام §3 لم تتغيّر (`مؤهل للمراجعة`)، و**بقية الوحدات ما زالت مقفلة الباك-إند** — الموافقة لا تُعمَّم (`RULE-N177`/`RULE-N178`).

0. **تحديث 2026-11-14 (الموجة الثانية — إغلاق تكافؤ الرفض):** أُغلقت الفجوات `ف-4` و`ف-6`…`ف-19` داخل الـMock وحده (`RULE-N176`)، وصار أعلى هذا الملف (§1–§7) **مرجعاً تاريخياً** لما قبل الموجة. الحقائق المعتمدة الآن:
   - **33 عقداً · 33 `Mock*DesktopService` · 30 مسجَّلاً في فرع `UseMockData` + 3 «Mock-only by design» · 0 مسجَّل في فرع Direct دائماً · 33/33 ببيانات أولية.**
   - **تكافؤ الرفض: كامل في 30 · لا ينطبق/قراءة فقط في 3 · ناقص في 0.** الفجوات المغلقة: فاتورة البيع والشراء (بنود فارغة · كمية `0` · سعر `0` · مدفوع > الإجمالي · مخزون سالب · تعديل/ترحيل مرحلة) · المرتجعان (كمية `0` · إرجاع > المُباع/المشترى) · سند القبض (مبلغ `0` · مبلغ > المتبقي · تخصيص > المبلغ) · المصروف (مبلغ `0`/سالب · بيان مفقود) · تسوية المخزون (بلا بنود · كمية `0` · خصم > الرصيد) · دفعة المخزون (حقول إلزامية · كمية `0` · رقم دفعة مكرر) · سداد المورد (مبلغ `0` · > المتبقي · ترحيل/إلغاء مزدوج · **`CancelAsync` يُبقي السند بحالة ملغى — `RULE-004`**) · الماسترات الخمسة (تكرار الاسم/الباركود/الهاتف).
   - **أثر المخزون في المحاكاة صار صحيح الدورة:** لا حركة عند الحفظ (مسودة) · الخصم/الإضافة عند **الترحيل** · العكس عند **إلغاء مستند مرحّل** — لفواتير البيع والشراء والمرتجعين. الثابت: *الرصيد يعكس المستندات المرحّلة وغير الملغاة فقط.*
   - **`MockAuthDesktopService`** مطابق لـ`§2.16` بعد تحديثه: حساب مزروع + كلمة `123456` · رفض كلمة خاطئة/مقفل/معطّل برسائل عربية · `MockSecurityData` صار **6** حسابات (أُضيف `inactive_test` ليكون رفض «معطّل» قابلاً للتجربة).
   - **الحكم الإجمالي لم يُرفع إلى `مؤهل للمراجعة`** لأنه يشترط شهادة `mock-qa` جديدة على الشيفرة بعد الموجة — وتلك بوابة 0c قبل تسليم Stage A.
   - **الباك-إند مقفل كما هو** (`RULE-N177`): §7 ما زال **0 موافقات مكتوبة**.

1. أي موجة تُضيف/تعدّل `Mock*DesktopService` أو `Mock*Data` أو فرع Mock في `Program.cs` ⇒ تُحدَّث **هذا الملف** في نفس الموجة (`RULE-N174`).
2. الحكم لا يُكتب يدوياً بالحدس: `mock-qa` يفحص ويُصدره، والـOrchestrator ينسخه إلى الجدول ويذكر تاريخ الفحص.
3. الموافقة المكتوبة على الباك-إند تُسجَّل في §7 (تاريخ + نص المالك) **قبل** أول ملف Stage B، ولا يُفتح Stage B بدونهما (`RULE-N177`).
4. لا تُنسخ أرقام هذا السجل داخل `AGENTS.md` أو داخل أي شاشة — يُستهلك بالمرجع (`RULE-N169`).

---

# 9) خارج نطاق V1 — سجلات محفوظة لا صفوف

> سجل الإزالة التاريخي (نصّ أمر المالك · جرد الملفات المحذوفة · أحكام العقود التي خرجت من V1) محفوظ في `docs/TASKS/TASK-011-schema-v3-accounting-deferred.md` §13 — **ولا يُنسخ هنا** (`RULE-N174`). وبعد تنظيف 2026-11-18: **لا صف ولا عقد ولا `Mock*` في هذا السجل لأي وحدة خارج V1** — كل ما هنا تشغيلي وله شاشة.

> **ملاحظة تكافؤ باقية الصلاحية (V1):** `MockCashBoxDesktopService.TransferAsync` كان يُرجع `Result.Success()` بلا أي أثر مالي (**نجاح مُلفَّق**) ⇒ صار يرفض بنفس نص الوضع الحقيقي حرفياً (`RULE-N167`/`RULE-N168`).

> ⚠️ **بند تغطية مفتوح (`OPEN-7` في `TASK-011` §13.4):** `MockFinancialReportDesktopService` أُعيد بناؤه من البذور التشغيلية ولم يُصادق عليه `mock-qa` بعد — **قبل أي تسليم Stage A جديد للمالك** يلزم حكم `مؤهل للمراجعة` على الـ31 عقداً (بوابة 0c — `RULE-N175`).
