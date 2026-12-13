# جدول المهام (Tasks Index)

> **المصدر الوحيد** لحالة المهام. الحالة تُحدَّث هنا في نفس الموجة التي تُغلق فيها المهمة (`RULE-N174`).
> **المصدر الوحيد لحالة المهام والميزات معاً (2026-12-13).** `docs/FEATURES/INDEX.md` بيانات تعريفية فقط (بلا عمود حالة) — وأي حالة فيه نسخة قديمة.
> **مفردات الحالة القانونية (7 قيم، لا غيرها):** `open` (مسجَّلة ولم تبدأ) · `in-progress` (العمل جارٍ) · `built` (الكود مكتمل وبناء 0 Errors — بلا مراجعة) · `reviewed` (مراجعة الكود أُغلقت — لم تُسلَّم للمالك) · `awaiting-owner` (مُسلَّمة و/أو إجراء مالك معلَّق: اختبار · موافقة · إسقاط هيكل) · `closed` (مُنجزة ومقبولة نهائياً) · `dropped` (سقطت بقرار).
> **الرمز القانوني هو ما يُقرأ آلياً، والنص العربي بعده نص السجل نفسه** — لا يُعاد كتابته ولا يُحذف منه دليل.
> **إعادة تسمية (2026-11-20):** أي سجل مؤرخ قبل هذا التاريخ يذكر `frmProductMaster` يقصد الملف/الصنف الذي صار **`frmCRUDCProductMaster`** (بحرف `C` بعد `CRUD`) — السجلات التاريخية لا تُعاد كتابتها.

| ID | المهمة | الحجم | المرحلة | الحالة | التاريخ | الملف |
|---|---|---|---|---|---|---|
| `TASK-001` | طبقة الحوكمة: معايير عامة + تجميد الهيكل + سجلات المهام والميزات | L | وثائق | **closed** — ✅ مغلقة | 2026-11-16 | `TASK-001-governance-layer.md` |
| `TASK-002` | لوحة الألوان عبر أربعة أجيال: محايد → أزرق → تدرّج → **العودة الكاملة للأخضر الأصلي (بلا تدرّج)** + ملكية أزرار اللوحة | M | — | **closed** — ✅ منفّذ بقرار المالك (الجيل الرابع) | 2026-11-16 | `TASK-002-palette-blue-pilot.md` |
| `TASK-003` | فصل المعايير إلى طبقتين (عام لأي مشروع + خاص بهذا المشروع) + ملف نصوص أدوار العمل | M | وثائق | **closed** — ✅ مغلقة | 2026-11-16 | `TASK-003-standards-two-layers.md` |
| `TASK-004` | توصيل حزمة المعايير بكل وكيل: قسم `Standards pack` في 11 برومبتاً + `AGENTS.md` §10/§2.41 | S | تكوين الوكلاء | **closed** — ✅ مغلقة | 2026-11-16 | `TASK-004-standards-pack-wiring.md` |
| `TASK-005` | بروتوكول أرشفة ملفات تتبع المهام الكبيرة عند الإغلاق (`ARCHIVE/` — أرشفة لا حذف) | S | وثائق | **closed** — ✅ مغلقة | 2026-11-16 | `TASK-005-archive-protocol.md` |
| `TASK-006` | فهرس ذاكرة المهام: صف لكل سجل + **فهرس عكسي بالملف/المنطقة** — «الفهرس قبل الكود» | S | وثائق/تكوين وكلاء | **closed** — ✅ مغلقة | 2026-11-16 | `TASK-006-archive-index.md` |
| `TASK-008` | حقول دليل الحسابات الهرمية: `NormalBalance` + `AllowCostCenter` (زيادة آمنة) + السمات المشتقة + قواعد الشجرة — **بلا عمود عملة** | L | وثائق/هيكل | **dropped** — ⛔ **سقطت بسقوط الوحدة** — كودها (`AccountService`/`AccountCategoryHelper`/`frmAccounts`) حُذف مع إزالة المحاسبة (`TASK-011` §13) · **مؤرشفة 2026-11-18** | 2026-11-17 | `ARCHIVE/TASK-008-accounts-hierarchy-fields.md` |
| `TASK-011` | إخراج الوحدة المحاسبية من V1 إلى V2 (**Schema V3**): نقل 6 جداول (`Accounts` · `JournalEntries` · `JournalEntryLines` · `ReceiptVouchers` · `PaymentVouchers` · `SystemAccountMappings`) وبقاء `CashBoxes` و`Expenses` (تشغيليان) | L | وثائق + إزالة كود | **awaiting-owner** — ✅ **إزالة الكود منفَّذة 2026-11-17** — 84 حذفاً · 72 تعديلاً · بناء 0 أخطاء · 34 جدولاً · صفر ملف ترحيل. ⏸ إسقاط الأعمدة/الجداول على القاعدة الحيّة **للمالك** | 2026-11-17 | `TASK-011-schema-v3-accounting-deferred.md` |
| `TASK-012` | تطبيق شكل `frmCRUDCProductMaster` على المنتقيات الثلاث (`frmProductSelection` · `frmCustomerSelection` · `frmSupplierSelection`): `lblMode` + `pnlButtons` + `gbFilter` + `pnlSummary` + `pnlGrid` بإرساء `Dock` · ألوان الجيل الرابع · صيغة `RULE-N204` | L | `—` (واجهة فقط) | **in-progress** — 🔄 مفتوحة — ثلاثة وكلاء متوازين، وكيل واحد لكل شاشة | 2026-11-18 | `TASK-012-selection-screens-restyle.md` |
| `TASK-013` | إعادة بناء `frmOpeningStock` بنمط `frmAddUpdateSalesInvoice`: لوحة إدخال باركود + إدخال سريع (Enter يعود للباركود) + شبكة قراءة فقط تُعدَّل من اللوحة + إجماليات وتفقيط + تحقق `RequiredFieldHelper`/`clsValidation` + ترحيل ثم مستند جديد | L | `—` (واجهة فقط — بلا باك-إند) | **reviewed** — ✅ مكتملة — بناء 0 Errors · مراجعة واحدة (0 Blocker) بعد إغلاق 1 Major · `mock-qa`: جزئي | 2026-11-18 | `TASK-013-opening-stock-invoice-ux.md` |
| `TASK-014` | صندوق «إضافة صنف» فوق الشبكة في `frmPurchaseInvoice` · `frmSalesReturn` · `frmPurchaseReturn` بنمط `frmAddUpdateSalesInvoice`: باركود ⇒ كمية ⇒ سعر ⇒ خصم ⇒ Enter يُضيف السطر ويعيد المؤشر إلى الباركود (`+1` عند إعادة مسح نفس الصنف) + **بيت واحد `Controls/Common/ctrlLineEntryPanel` (UserControl)** — حُذف `Helpers/LineEntryPanelHelper.cs` بأمر المالك «write code at one Place» (الهدف حُدِّث 2026-11-18 — `F-004/D-10`: المستران لم يعودا موجودين) | L | `—` (واجهة فقط — بلا باك-إند) | **built** — ✅ مكتملة — بناء **0 Errors** · المكوّن + الشاشات الثلاث · متبقٍ: ترحيل `frmAddUpdateSalesInvoice` إلى المكوّن | 2026-11-18 | `TASK-014-line-entry-panel-purchases-returns.md` |
| `TASK-015` | تنقّل المنتقيات الثلاث: تركيز تلقائي على حقل التصفية عند الفتح · **↓** ينقل المؤشر إلى الشبكة ويمشي الأسطر · **Enter** يُثبِّت الاختيار — ببيت واحد في `KeyboardHelper.WireSearchToGrid` | S/M | `—` (واجهة فقط) | **in-progress** — 🔄 مفتوحة | 2026-11-18 | `TASK-015-selection-keyboard-nav.md` |
| `TASK-016` | شاشتا اختيار الفاتورة (`frmSalesInvoiceSelection` · `frmPurchaseInvoiceSelection`): قائمة فواتير بمنقّحات + بيانات الفاتورة الكاملة (رأس + سطور) + اختيارها لبناء مرتجع — على هيكل `frmListSales` · بلا باك-إند | M | `—` (واجهة فقط) | **in-progress** — 🔄 مفتوحة — الشاشتان مبنيّتان؛ **ربط زر المرتجع مؤجَّل (W2)** | 2026-11-18 | `TASK-016-invoice-selection-dialogs.md` |
| `TASK-017` | **شاشة مستند بيع واحدة بوضعين**: `frmAddUpdateSalesInvoice` + زرّا اختيار «فاتورة بيع»/«مرتجع بيع» · حقول البيع تُخفى في وضع المرتجع · الحفظ/الترحيل/الإلغاء عبر `ISalesReturnDesktopService` في وضع المرتجع · «اختيار فاتورة» يعود في وضع المرتجع · **حذف `frmSalesReturn`** وإعادة توجيه `frmListReturns` و`frmMain` | L | `—` (واجهة فقط — العقدان قائمان) | **reviewed** — ✅ مكتملة — موجة 1 (الشاشة) + موجة 2 (الحذف وإعادة التوجيه) + موجة 3 (إغلاق Major × 2 من المراجعة) · بناء **0 Errors** | 2026-11-18 | `TASK-017-sales-document-two-modes.md` |
| `TASK-018` | **شاشة مستند شراء واحدة بوضعين**: `frmAddUpdatePurchaseInvoice` + زرّا اختيار «فاتورة شراء»/«مرتجع شراء» + `btnPickInvoice` في وضع المرتجع · **حذف `frmPurchaseReturn`** وإعادة توجيه `frmListReturns` و`frmMain` و`Program.cs` | L | `—` (واجهة فقط) | **awaiting-owner** — ✅ مكتملة — موجة B (الشاشة) + موجة C (الحذف وإعادة التوجيه) · بناء **0 Errors** · ⏳ بانتظار اختبار المالك | 2026-11-18 | `TASK-018-purchase-document-two-modes.md` |
| `TASK-024` | **سجل إغلاق «إزالة كل كود المحاسبة»** — جرد مقيس لكل أثر لفظي/برمجي باقٍ في `SalesSystem/**`: **119 سطراً في 38 ملفاً**، منها **6 أسطر في 5 ملفات بقايا حقيقية**، و**112 سطراً مبرَّر** بسببه، + 4 قرارات مالك | S | `—` (تنظيف · لا أثر هيكلي) | **awaiting-owner** — 🔄 مفتوحة — `W0` (توثيق + `database-schema.md` 34→33) و`W1`/`W2` (6 أسطر) مُنفَّذة · `W3`/`W4` بانتظار قرار المالك | 2026-11-20 | `TASK-024-accounting-code-final-registry.md` |
| `TASK-026` | **مراجعة الكود الميت في الباك-إند** — جرد مقيس لكل نوع بلا مستهلك خارجي (652 ملفاً · 750 نوعاً · 141 مرشَّحاً) وحذف **34 نوعاً + عضو enum** من `DTO`/`Common`/`DataAccess`/`Business` + إعادة كتابة `AGENTS.md` §3 بأمر القياس (22 → 16 تعداداً) | M | `—` (تنظيف · لا أثر هيكلي) | **built** — ✅ مكتملة التنفيذ — 20 ملفاً محذوفاً · 5 ملفات جراحية · بناء **0 Errors / 112 Warning(s)** · `ToTable` **33** · موجة Desktop مؤجَّلة | 2026-11-20 | `TASK-026-dead-backend-code-audit.md` |
| `TASK-027` | **تشغيل الوضع الحقيقي للاختبار** — قياس يثبت أن `SalesSystemDb` القائمة لا تصلح للوضع الحقيقي (**49 عموداً ناقصاً** · خط الأساس معلَّق · **4 فواتير حقيقية** لا تُمسّ)، والتحويل إلى قاعدة اختبار جديدة `SalesSystem_V1_Test` تنشئها الهجرة الجديدة ويزرعها `DbSeeder` | S | `—` (إعداد فقط · صفر هيكل على القواعد القائمة) | **awaiting-owner** — 🔄 مفتوحة — `UseMockData = false` · القاعدة الجديدة · بناء **0 Errors / 112 Warning(s)** · بانتظار اختبار المالك | 2026-11-20 | `TASK-027-real-mode-backend-test.md` |
| `TASK-028` | **نص اتصال واحد للمشروع كله + إزالة نمط المصنع** — أربعة قرّاء للنص صاروا واحداً: `appsettings.json` ← `ConnectionStrings:DefaultConnection` عبر بيت واحد `ConnectionStringProvider` · **حُذف** `SalesDbContextFactory` و`SecureDbContextFactory` · `SalesDbContext` يهيّئ نفسه (`OnConfiguring` + مُنشئ بلا وسائط) · إصلاح `IBackupService` الذي كان غير قابل للحلّ في الوضع الحقيقي | S | `—` (إعداد · صفر هيكل · صفر ترحيل) | **built** — ✅ مكتملة التنفيذ — بناء **0 Errors / 112 Warning(s)** · `dotnet ef dbcontext info` في **مساري البدء** ⇒ `Database name: SalesSystem_V1_Test` · صفر `SALESSYSTEM_DB_CONNECTION` · صفر `Server=.` في الكود | 2026-11-20 | `TASK-028-single-connection-string.md` |
| `TASK-039` | **المعاملة تتراجع عند `Result.Failure` (Blocker)** — `ExecuteTransactionAsync<TResult>` يفحص النتيجة ويتراجع + `ChangeTracker.Clear()`؛ 40 موضعاً في 12 خدمة | S | `—` (بلا هيكل) | **built** — ✅ مكتملة — بناء **0 Errors / 112 Warning(s)** | 2026-11-23 | `TASK-039-transaction-rollback-on-result-failure.md` |
| `TASK-040` | **معاملة متداخلة في `CreateAsync` (Blocker)** — الترحيل التلقائي صار بعد إغلاق المعاملة في البيع والشراء؛ + تدوير `ProfitAmount` لمنزلتين (`RULE-N215`) | S | `—` (بلا هيكل) | **built** — ✅ مكتملة — بناء **0 Errors / 112 Warning(s)** | 2026-11-23 | `TASK-040-nested-transaction-autopost.md` |
| `TASK-041` | **منتقي الأصناف: الكمية بالتفكيك الهرمي + تحقّق بدل المنع** — `QuantityBreakdownHelper` (بيت واحد، `BR-200`…`BR-204`) · عمود «المتاح» نصّي هرمي · نافذة تحقّق «هل تريد المتابعة؟» بدل الحجب | M | `—` (بلا هيكل · بلا تغيير عقد) | **awaiting-owner** — ✅ مكتملة — بناء **0 Errors / 112 Warning(s)** · ⏳ بانتظار اختبار المالك | 2026-11-23 | `TASK-041-product-selection-quantity-breakdown.md` |
| `TASK-042` | **نتائج ترحيل مرتجع البيع غير مقروءة (بند 16)** — الزيادة/الدفعة الاحتياطية/الرجوع للدفعة تُقرأ وتُرفض عربياً | S | `—` | **built** — ✅ مكتملة — بناء **0 Errors** | 2026-11-23 | `TASK-042-sales-return-post-unchecked-results.md` |
| `TASK-043` | **`InventoryService.CreateTransactionAsync` يتجاهل نتائج الحركة اليدوية** | S | `—` | **built** — ✅ مكتملة — بناء **0 Errors** | 2026-11-23 | `TASK-043-inventory-transaction-result-checks.md` |
| `TASK-044` | **`SupplierPaymentService.UpdateAsync` بلا `SaveChangesAsync`** — عيب كامن (الفرع غير قابل للوصول: حارس الكيان يرفض تعديل المرحَّل، والعقد لا يعرّض `UpdateAsync`) | S | `—` | **built** — ✅ مكتملة — بناء **0 Errors** · **لا أثر مرئي اليوم** | 2026-11-23 | `TASK-044-supplier-payment-update-missing-save.md` |
| `TASK-045` | **تكافؤ الـMock للرصيد الافتتاحي** — `× Factor` + دفعة + عكس عند الإلغاء (بند 9) | M | `—` (Mock فقط) | **awaiting-owner** — ✅ مكتملة — بناء **0 Errors** · ⏳ بانتظار اختبار المالك | 2026-11-23 | `TASK-045-mock-inventory-parity-batches.md` |
| `TASK-046` | **تاريخ انتهاء الدفعة حسب «الصنف ينتهي؟»** (`RULE-N217`) — عمودان `date NULL` بموافقة هيكل مكتوبة · تمرير على سطر الشراء/التسوية · إلزام عند `TrackExpiry` · 3 شاشات · تكافؤ Mock · **الترحيل للمالك وحده** (`RULE-N216`) | **L** | **✅ موافق عليه** — `PurchaseInvoiceLines.ExpiryDate` + `InventoryAdjustmentLines.ExpiryDate` (`date NULL`، زيادة آمنة) | **in-progress** — 🔄 مفتوحة — W1 جارية | 2026-11-23 | `TASK-046-batch-expiry-date.md` |
| `TASK-038` | **سجل الحركة بمعرّف أب = 0 (Blocker)** — `Create` يقبل 0 + `AddLine` يربط الـnavigation؛ 11 موضعاً في 6 خدمات تُصلَح من الكيان | S | `—` (بلا هيكل) | **in-progress** — 🔄 مفتوحة (2026-11-23) | 2026-11-23 | `TASK-038-audit-trail-line-parent-id.md` |
| `TASK-035` | **`IncreaseStockAsync` يُنشئ الرصيد بالكمية لا بصفر (Blocker)** — سطر واحد `Create(…, quantity)` يُصلح **7 مستدعين**؛ أول إدخال لأي (مخزن، صنف) كان يُسجَّل 0 | S | `—` (بلا هيكل · بلا ترحيل) | **awaiting-owner** — ✅ مكتملة — بناء **0 Errors / 112 Warning(s)** · ⏳ بانتظار اختبار المالك | 2026-11-23 | `TASK-035-increase-stock-first-insert.md` |
| `TASK-034` | **الرصيد الافتتاحي: تحويل الوحدة الأساسية + إنشاء الدفعة + التكلفة الأساسية** — `BaseQuantity = Input × Factor` · `BaseUnitCost = round(Input ÷ Factor, 2)` · دفعة لكل زيادة · تجميع الزيادة لكل صنف · رفض `Factor <= 0` · تكافؤ Mock · عمود «الكمية الأساسية» | M | `—` (بلا هيكل · بلا ترحيل) | **in-progress** — 🔄 مفتوحة (2026-11-23) | 2026-11-23 | `TASK-034-opening-stock-units-batches.md` |
| `TASK-033` | **توحيد تعداد حركة المخزون + ترحيل الرصيد الافتتاحي بنوع `OpeningBalance`** — حذف تعداد `MovementType` المتعارض (صفر مستهلك) · `InventoryAdjustmentType.Opening = 4` (إضافة بلا إعادة ترقيم) · `PostAsync`/`CancelAsync` يكتبان الحركة نوع 10 ونصاً عربياً · `frmOpeningStock` يرسل الثابت لا الرقم `1` · تكافؤ الـMock (نوع + مخزن + رقم المستند) · `frmAddUpdateInventoryAdjustment` يعرض النوع الرابع | M | `—` (سلوك قائم · بلا تغيير هيكل · بلا ترحيل) | **awaiting-owner** — ✅ مكتملة — بناء **0 Errors / 106 Warning(s)** · مراجعة واحدة (0 Blocker · 2 Major أُغلقا · 3 Minor: 2 أُغلقا و1 مؤجَّل) · ⏳ بانتظار اختبار المالك | 2026-11-23 | `TASK-033-inventory-movement-type-unification.md` |

### صفوف أُضيفت في S1 (2026-12-13) — كانت ملفاتها على القرص بلا صف

| ID | المهمة | الحجم | المرحلة | الحالة | التاريخ | الملف |
|---|---|---|---|---|---|---|
| `TASK-007` | فصل وحدة `Users` عن بقية الجداول — لا FK إلى `Users`، وهوية المنفّذ نصاً `nvarchar(100)` | L | وثائق + تنفيذ | **in-progress** — 🔄 مفتوحة — الوثيقة محدَّثة (الخطوة الأولى) · التنفيذ على موجات | 2026-11-17 | `TASK-007-users-module-decoupling.md` |
| `TASK-019` | إزالة كل سطح الضريبة من V1 — 7 أعمدة/خصائص + سطح DTO + 7 مفاتيح `SystemSettings` + `frmVatReport` + الطباعة | L | إزالة ميزة | **in-progress** — 🔄 مفتوحة — قيد التنفيذ (موجة بعد موجة) · القاعدة الحيّة لا تُمسّ | 2026-11-18 | `TASK-019-remove-tax-from-mvp-v1.md` |
| `TASK-020` | إزالة كل بقايا المحاسبة من V1 — تحقّق بالقياس + تنظيف توثيقي (صفر كود محاسبي) | S/M | `—` (تنظيف) | **awaiting-owner** — ✅ مغلقة تقنياً (جولتان) · ⏸ إسقاط بقايا الهيكل على القاعدة الحيّة للمالك | 2026-11-18 | `TASK-020-remove-accounting-residue-v1.md` |
| `TASK-021` | إزالة جدول `ProductPrices` وكوده — مصدر السعر الوحيد `ProductUnit` | L | `—` (إزالة مسار) | **awaiting-owner** — ✅ الكود مغلق (بناء 0 Errors · `ToTable` 34→33) · ⏳ اختبار المالك · الجدول باقٍ على القاعدة (`RULE-N198`) | 2026-11-18 | `TASK-021-remove-productprices-v1.md` |
| `TASK-022` | مطابقة محرّر فاتورة الشراء لبنية فاتورة البيع — `gbEntry` + ترتيب المكوّنات + `lblQuickInfo` | M | `—` (واجهة فقط) | **awaiting-owner** — ✅ منفَّذة · المراجعة أُغلقت · ⏳ اختبار المالك | 2026-11-20 | `TASK-022-invoice-entry-groupbox-purchase.md` |
| `TASK-023` | تنظيم شاشات الفواتير في `Screens/All Invoices Screens/` — 27 ملفاً (9 شاشات) بنقل ميكانيكي | M | `—` (تنظيم ملفات) | **awaiting-owner** — ✅ منفَّذة (بلا تعديل محتوى · الـ`namespace` كما هو) · ⏳ اختبار المالك | 2026-11-20 | `TASK-023-invoice-screens-folder.md` |
| `TASK-025` | فيض شريط «أوامر الفاتورة» في `frmAddUpdatePurchaseInvoice` — `btnClose` و`btnRemoveItem` خارج الشريط | S | `—` | **open** — مسجَّلة ولم تُنفَّذ | 2026-11-20 | `TASK-025-purchase-invoice-toolbar-overflow.md` |
| `TASK-029` | وصف التصنيف لا يُحفظ في القاعدة (`frmCRUDCategoryMaster`) | S | `—` (إصلاح عيب) | **awaiting-owner** — ✅ منفَّذة (بناء 0 Errors · مراجعة واحدة) · ⏳ اختبار المالك | 2026-11-20 | `TASK-029-category-description-not-saved.md` |
| `TASK-030` | باركود الوحدة الرئيسية لا يصل إلى `ProductUnits` عند التعديل | S | `—` (إصلاح عيب) | **awaiting-owner** — ✅ منفَّذة (بناء 0 Errors · مراجعة واحدة) · ⏳ اختبار المالك | 2026-11-20 | `TASK-030-main-unit-barcode-not-saved-to-product-unit.md` |
| `TASK-031` | الباركود على وحدة الصنف وحدها — إزالة `Products.Barcode` (18 ملفاً) | L | `—` (إزالة هيكل بأمر مالك) | **awaiting-owner** — ✅ منفَّذ في الكود (0 Errors) · ⏳ اختبار المالك وموافقة إسقاط العمود | 2026-11-20 | `TASK-031-remove-product-barcode.md` |
| `TASK-032` | إزالة `Products.MinSalePrice` — عمود ميت بلا مستهلك | S | `—` (إزالة عمود بأمر مالك) | **awaiting-owner** — ✅ منفَّذ في الكود · ⏳ إسقاط العمود من القاعدة الحيّة (المالك · `RULE-N198`) | 2026-11-21 | `TASK-032-remove-minsaleprice.md` |
| `TASK-036` | تكلفة سطر البيع وربحه من الدفعات (`UnitCost`/`ProfitAmount`) | M | Stage B | **awaiting-owner** — ✅ مبني 0 Errors (2026-11-23) · ⏳ اختبار المالك | 2026-11-23 | `TASK-036-sale-line-cost-from-batches.md` |
| `TASK-037` | فحص كفاية المخزون قبل الخصم في مساري المرتجع | S | Stage B | **awaiting-owner** — ✅ مبني 0 Errors (2026-11-23) · ⏳ اختبار المالك | 2026-11-23 | `TASK-037-validate-before-decrease.md` |

## الميزات (F) — الحالة الرسمية هنا وحدها

> نُقلت الحالات من `docs/FEATURES/INDEX.md` في S1 (2026-12-13). الفهرس هناك بيانات تعريفية فقط بلا عمود حالة (`RULE-N174`).
> **تصحيح مقيس:** `F-001` كانت «بانتظار شهادة المالك» — وهي **مشهودة 100%** بنص شهادة المالك في `AGENTS.md` §2.39 (2026-11-16، «now great … apply it on all system scrrens»)، فالتعميم هو العمل الجاري.

| ID | الميزة | الحجم | المرحلة | الحالة | آخر جولة | المجلد |
|---|---|---|---|---|---|---|
| `F-001` | تغذية الحقل المطلوب + تنقل `Enter` (الشاشة التجريبية `frmCRUDCProductMaster` ثم التعميم على 94 نموذجاً) | L | `—` (تحسين) | **in-progress** — ✅ الشاشة التجريبية مشهودة 100% (2026-11-16) · التعميم جارٍ | جولة 1 — 2026-11-16 | `F-001-pilot-required-field/` |
| `F-002` | بطاقات الكيانات وأدوات البحث (`ctrl*Card` · `ctrl*CardWithFilter` · `frmShow*Card` · `frmFind*`) — وحدة واحدة في كل مرة | L | `—` (واجهة فقط) | **in-progress** — `Customers` ✅ (بطاقة · تصفية باقتراحات · قائمة الزر الأيمن) · التالي `Suppliers` | جولة 4 — 2026-11-17 | `F-002-entity-cards/` |
| `F-003` | شجرة دليل الحسابات (`ctrlTreeOfAccounts` + `frmAccountsTree`) | L | `A` (Mock · واجهة) | **dropped** — ⛔ سقطت مع إزالة الوحدة المحاسبية · **مؤرشفة 2026-11-18** | جولة 1 — 2026-11-17 | `ARCHIVE/F-003-accounts-tree/` |
| `F-004` | تحويل شاشات المستندات إلى `frm*Master` — `Expenses` + `CustomerReceipts` مدمجتان · المرتجعات رُجِّعت إلى الفصل (`D-10`) | L | `—` (واجهة فقط) | **awaiting-owner** — ✅ منفَّذ (0 Errors · مراجعتان) · ⏳ اختبار المالك | جولة 2 — 2026-11-18 | `F-004-document-master-screens/` |
| `F-005` | موجة السطح الأخضر الموحّد + الحقول البيضاء — كل مصمّم على الشاشة المرجعية `frmCRUDCProductMaster` | L | `—` (واجهة فقط) | **in-progress** — W1: 8 مصمّمات `frmCRUD*Master` · ⏳ شهادة المالك البصرية قبل 77 مصمّماً | 2026-11-19 | `F-005-green-surface-sweep/` |
| `F-006` | تجميع شاشات الفواتير في صناديق مجموعة مُعنونة — 5 شاشات | L | `—` (واجهة فقط) | **awaiting-owner** — ✅ الشاشات الخمس مُجمَّعة (21 صندوقاً · 0 تغيير `.cs`/`.resx` · 0 Errors) · ⏳ شهادة المالك البصرية قبل المرحلة 2 | جولة 1 — 2026-11-20 | `F-006-invoice-list-grouping/` |
| `F-007` | تجميع كل شاشات النظام في صناديق مجموعة مُعنونة — إكمال `F-006` | L | `—` (واجهة فقط) | **open** — مخطَّطة (نسخة 2 بعد تدقيق رباعي) · تنتظر شهادة `F-006` وقرار `D-11` | جولة 2 (تدقيق) — 2026-11-20 | `F-007-all-screens-grouping/` |

## ملفات تتبع المهام الكبيرة (`RULE-N202`)

> ملف واحد لكل مهمة كبيرة — يُسجَّل هنا بصف، **وعند الإغلاق يُغلق ثم يُؤرشف في `docs/TASKS/ARCHIVE/` بـ`git mv` — لا يُحذف أبداً** (`RULE-N202` · `docs/TASKS/ARCHIVE/README.md`).
> النمط: `docs/TASKS/_BIG-TASK-TRACKER-TEMPLATE.md` · البروتوكول: `docs/GOVERNANCE/BIG-TASK-TRACKING.md`.

| المهمة | ملف التتبع | الحالة | الأعداد (مُنجَز/داخل) |
|---|---|---|---|
| فصل وحدة `Users` (لا FK · هوية نصية) | `TASK-007-users-module-decoupling.md` | 🔄 | — |
| حقول دليل الحسابات الهرمية (`TASK-008`) | `ARCHIVE/TASK-008-accounts-hierarchy-fields.md` | ⛔ سقطت مع إزالة الوحدة · مؤرشفة | — |
| <اسم المهمة> | `<path>` | ⬜ / 🔄 / ✅ | <0/0> |

### مؤرشفة (`docs/TASKS/ARCHIVE/` — تُقرأ ولا تُحذف)

> **فهرس الذاكرة أولاً:** `docs/TASKS/ARCHIVE/INDEX.md` — صف لكل سجل + **فهرس عكسي بالملف/المنطقة**. أي مهمة حالية تبحث باسم الملف هناك قبل أن تقرأ الكود (`RULE-N202`).

| المهمة | الملف المؤرشف | تاريخ الإغلاق | ما يبقى فيها |
|---|---|---|---|
| `TASK-008` حقول دليل الحسابات الهرمية | `ARCHIVE/TASK-008-accounts-hierarchy-fields.md` | 2026-11-18 | التعريف الكامل لإعادة البناء في V2 |
| `TASK-009` شريط محرر الحسابات | `ARCHIVE/TASK-009-accounts-editor-toolbar.md` | 2026-11-18 | تعريف واجهة سقطت مع الوحدة |
| `TASK-010` محرر الحسابات المضمَّن | `ARCHIVE/TASK-010-accounts-editor-inline.md` | 2026-11-18 | تعريف واجهة سقطت مع الوحدة |
| `F-003` شجرة دليل الحسابات | `ARCHIVE/F-003-accounts-tree/` | 2026-11-18 | تصميم الشجرة لإعادة البناء في V2 |
| <اسم المهمة> | `ARCHIVE/<name>.md` | <YYYY-MM-DD> | الموافقات · الجرد · الأدلة · الجولات |

## منتظرة (مسجَّلة كي لا تُنسى)

| # | المطلب | السبب | المرجع |
|---|---|---|---|
| 1 | تصحيح أرقام `AGENTS.md` §2.20 عن `WireEnterAsTab`/`AcceptButton` (65 · 66 ملفاً مقابل 59 · 40) | القياس الحالي يخالف النص | `F-001/LOG.md` |
| 2 | نقل ملفات `docs/` القديمة إلى تصنيفها (يحتاج بحث مراجع أولاً) | كل نقل بلا بحث يكسر إحالة | `docs/GOVERNANCE/FILE-CLASSIFICATION.md` |

## كيف تُضاف مهمة

1. انسخ `TASK-000-TEMPLATE.md` إلى `TASK-NNN-<slug>.md` (رقم تسلسلي، لا يُعاد استخدامه).
2. املأ الرأس + الهدف + خارج النطاق + الملفات **قبل** أول Brief.
3. أضف صفاً هنا (ID · المهمة · الحجم · المرحلة · الحالة · التاريخ · الملف).
4. لا تنسخ تفاصيل المهمة هنا — الحالة فقط.
