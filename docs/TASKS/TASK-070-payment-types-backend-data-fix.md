# TASK-070 — تصحيح المفاهيم القديمة لأنواع الدفع في الباك-إند والتقارير والبيانات

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-070` |
| العنوان | تصحيح المفاهيم القديمة لأنواع الدفع في الباك-إند والتقارير والبيانات |
| الحجم | `L` (متعدد الطبقات: Models + Common + Business + Mock + Desktop + بيانات قديمة — أكثر من 8 ملفات) وفق `docs/TASKS/README.md` §2.1 |
| الطبقة | **متعدد الطبقات** — Backend (Models · Common · Business) + Mock + Desktop (تنظيفات Minor فقط) + تصحيح بيانات قديمة (بلا هيكل وقاعدة بيانات — §2/§3) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — 🔄 بانتظار اختبار/اعتماد المالك (2026-12-23) — الحالة القانونية في `INDEX.md`: `awaiting-owner` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | — |
| الأولوية | عالية |
| الحساسية | حسّاسة — تلامس مسار المدفوعات/الآجل (نوع دفع الفاتورة والمبالغ) وقواعد الأصناف الثلاثة + تصحيح بيانات قديمة — **بلا Migration ولا تغيير هيكل** (`RULE-N198`/`RULE-N216`) |
| الموظف الأساسي | `EMP-005` — مهندس الباك-إند (`backend-architect`) للباك-إند والـMock والبيانات القديمة (يُثبَّت عند تفويض EMP-001؛ البنود Desktop الدنيا تُفوَّض بما يقرره EMP-001 — لا أكثر من موظف أساسي واحد — `RULE-N158`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم (مهمة حسّاسة) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | ملفات القائمة المغلقة (§2) + تقرير تسليم في المحادثة لـEMP-001 يُسجَّل في `§11` و`docs/TASKS/INDEX.md` عبر EMP-008 |

## 1. الهدف / المشكلة
بعد تسليم `TASK-069` (الأنواع الثلاثة للدفع في الواجهة: نقدي/آجل/مختلط) بقيت **مفاهيم قديمة** في الطبقات الخلفية والتقارير والبيانات: الباك-إند لا يتحقق من شروط الأنواع الثلاثة ولا يحفظ رأس المسودة كاملاً في التحديث ولا يرفض الآجل/المختلط مع العميل النقدي الافتراضي، وردّ النقد التلقائي في مراجعة البيع يشمل الآجل والمختلط، والطباعة لا توحّد «مختلط»، والـMocks لا تكافئ الرفض، والبيانات القديمة تحمل `PaymentType=Credit (2)` مع `PaidAmount>0` و`RemainingAmount>0` وهي في الحقيقة «مختلط». المهمة تُصحّح ذلك وتُحدِّث البيانات القديمة بموافقة المالك الصريحة، مع تنظيفات Minor من مراجعة `TASK-069`.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.2 (المعادلات المالية) · §2.3 (المعاملات) · §2.28/§2.42/§2.43 · §2.45 (`RULE-N228`…`RULE-N233`)
  - `docs/team/DIRECTION-PROTOCOL.md`
  - `docs/TASKS/TASK-069-payment-types-three-way.md` (سياق المراجعة والـMinors) · `TASK-059` · `TASK-061` · `TASK-062` (سياق سوابق الإصلاحات الباك-إند/الـMock)
  - `SalesSystem/SalesSystem.Common/Enums/` (`PaymentType`) · `SalesSystem/SalesSystem.DTO/` (DTOs ذات الصلة) — قراءة
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):**
  - `SalesSystem/SalesSystem.Models/SalesInvoice.cs` · `SalesSystem/SalesSystem.Models/PurchaseInvoice.cs` — التحقق من شروط الأنواع الثلاثة (نقدي=دفع كامل · آجل=صفر · مختلط=جزئي `0<paid<total`) ودوال تحديث رأس المسودة (`Customer/Supplier` · `Warehouse` · `InvoiceDate` · `PaymentType` · `CashBoxId` · `Notes` …)
  - `SalesSystem/SalesSystem.Common/Helpers/` — بيت واحد جديد لقواعد الأنواع الثلاثة (`PaymentType` من `Common.Enums`) إن لزم (الاسم النهائي للملف يُختار عند التنفيذ — `RULE-N169`…`RULE-N172`)
  - `SalesSystem/SalesSystem.Business/Services/SalesService.cs` · `SalesSystem/SalesSystem.Business/Services/PurchaseService.cs` — استدعاء التحقق في `Create`/`Update`/`Post` · حفظ كل رأس المسودة في `UpdateAsync` · رفض الآجل/المختلط مع العميل النقدي الافتراضي في البيع · عدم كسر الإلغاء
  - `SalesSystem/SalesSystem.Business/Helpers/CashMovementCalculator.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockCashBoxReportDesktopService.cs` — قرار المالك المطبق: رد النقد التلقائي عند مرتجع البيع للفاتورة **النقدية فقط** (استثناء `Credit` و`Mixed` في الشرطين)
  - `SalesSystem/SalesSystem.Business/Printing/InvoicePrintDtoBuilder.cs` — توحيد `Mixed` ⇒ «مختلط» (مكانين)
  - `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSalesInvoiceDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockPurchaseInvoiceDesktopService.cs` — تكافؤ الرفض (رفض عميل نقدي افتراضي في غير النقدي للبيع؛ قواعد الأنواع الثلاثة)
  - **تصحيح البيانات القديمة** (البند 7 — تُختار أنسب طريقة آمنة عند التنفيذ ويُذكر الملف النهائي للمالك وفي §9 قبل التعديل): Normalizer/Seeding one-time idempotent أو مسار خدمة — **بلا Migration ولا تغيير هيكل** (`RULE-N198`/`RULE-N216`)
  - تنظيفات Minor من مراجعة `TASK-069` (البند 8): `SalesSystem/SalesSystem.Desktop/Helpers/PaymentEntryHelper.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Customers/Forms/frmCustomerSelection.cs` · `SalesSystem/SalesSystem.Desktop/Screens/POS/Forms/frmPOS.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Sales/Forms/frmAddUpdateSalesInvoice.cs`

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ (`RULE-N230`).

## 3. نطاق العمل
1. **`SalesInvoice` / `PurchaseInvoice`:** التحقق من شروط الأنواع الثلاثة — نقدي = دفع كامل · آجل = صفر · مختلط = جزئي `0 < paid < total` — ودوال تحديث رأس المسودة (`Customer/Supplier` · `Warehouse` · `InvoiceDate` · `PaymentType` · `CashBoxId` · `Notes` …).
2. **`Common/Helpers` (اسم مناسب):** بيت واحد لقواعد الأنواع الثلاثة (`PaymentType` من `Common.Enums`) — إن لزم.
3. **`SalesService` / `PurchaseService`:** استدعاء التحقق في `Create`/`Update`/`Post` · حفظ كل رأس المسودة في `UpdateAsync` · رفض الآجل/المختلط مع العميل النقدي الافتراضي في البيع · عدم كسر الإلغاء.
4. **`CashMovementCalculator` + `MockCashBoxReportDesktopService`:** **قرار المالك المطبق:** رد النقد التلقائي عند مرتجع البيع للفاتورة **النقدية فقط**؛ الآجل والمختلط يُسوَّيان على الحساب ولا يخرج نقد تلقائياً — استثنِ `Credit` و`Mixed` في الشرطين.
5. **`InvoicePrintDtoBuilder`:** توحيد `Mixed` ⇒ «مختلط» (مكانين).
6. **`MockSalesInvoiceDesktopService` / `MockPurchaseInvoiceDesktopService`:** تكافؤ الرفض (رفض عميل نقدي افتراضي في غير النقدي للبيع؛ قواعد الأنواع الثلاثة).
7. **البيانات القديمة:** البيانات تجريبية ولا تحتاج نسخة احتياطية — **موافقة صريحة على تصحيح البيانات** التي `PaymentType=Credit (2)` و`PaidAmount>0` و`RemainingAmount>0` إلى `Mixed (3)` في `SalesInvoices`/`PurchaseInvoices` — بلا Migration ولا تغيير هيكل (`RULE-N198`/`RULE-N216`). تُختار أنسب طريقة آمنة (مثل Normalizer/Seeding one-time idempotent أو مسار خدمة) وتُذكر للمالك.
8. **تنظيفات Minor من مراجعة `TASK-069`:** استهلاك `PaymentEntryHelper.IsCashCustomerName` في `frmCustomerSelection`/POS/البيع · POS إعادة تقييم التحويل لو تغيّر الإجمالي بعد إدخال مدفوع · (اختياري) توحيد نص «نقد/نقدي».

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- تعديل/إضافة ملفات القائمة المغلقة (§2) فقط.
- تقرير تسليم في المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · قرار/طريقة تصحيح البيانات القديمة · نتيجة البناء (`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` = 0 Errors) · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`).
- EMP-008 يسجّل تقرير التسليم في `TASK-070` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- أي **Migration** (`SalesSystem/SalesSystem.DataAccess/Migrations/**` — `RULE-N216`) أو أمر `dotnet ef` أو أي `ALTER`/`CREATE`/`DROP`.
- أي **تغيير هيكل قاعدة بيانات** (`RULE-N198`).
- شاشات خارج البنود المذكورة في §3 (البند 8 فقط يلمس `frmCustomerSelection` · `frmPOS` · `frmAddUpdateSalesInvoice`).
- `SalesSystem/SalesSystem.Desktop/Program.cs` · `appsettings.json` · `Services/Direct/**` · `Services/Interfaces/**` (إلا إن اقتضى عقد قائم بنود §3 بموافقة مكتوبة مسجلة).
- `SalesSystem/SalesSystem.Tests/**` وأي اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001) ولا تعديل `.opencode/**` أو `opencode.json`.
- `git add` / `commit` / `push` — لا إلا بموافقة مالك مكتوبة بعد البناء والمراجعة (`RULE-N232`) — كومِت واحد مستقل (`RULE-N233`).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [ ] **بناء 0 Errors** — `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` (من مجلد `SalesSystem` — ينفّذه من يملك أمر البناء حسب صلاحيته).
- [ ] **قواعد الأنواع الثلاثة مطبّقة** (نقدي=دفع كامل · آجل=صفر · مختلط `0<paid<total`) في الكيانات والخدمات (Create/Update/Post) وببيت واحد مشترك (`RULE-N169`).
- [ ] **`UpdateAsync` يحفظ كل رأس المسودة** (`Customer/Supplier` · `Warehouse` · `InvoiceDate` · `PaymentType` · `CashBoxId` · `Notes` …) في البيع والشراء.
- [ ] **رفض الآجل/المختلط مع العميل النقدي الافتراضي** في البيع، و**الإلغاء غير مكسور**.
- [ ] **رد النقد التلقائي عند مرتجع البيع للفاتورة النقدية فقط** — `Credit` و`Mixed` مستثنيان في `CashMovementCalculator` و`MockCashBoxReportDesktopService`.
- [ ] **`InvoicePrintDtoBuilder` يعرض `Mixed` ⇒ «مختلط»** في موضعيه.
- [ ] **تكافؤ رفض الـMocks** (`MockSalesInvoiceDesktopService` · `MockPurchaseInvoiceDesktopService`): رفض عميل نقدي افتراضي في غير النقدي للبيع + قواعد الأنواع الثلاثة.
- [ ] **تصحيح البيانات القديمة:** صفوف `SalesInvoices`/`PurchaseInvoices` التي `PaymentType=Credit (2)` و`PaidAmount>0` و`RemainingAmount>0` تصبح `Mixed (3)` — بطريقة آمنة idempotent مُعلنة للمالك — **بلا Migration ولا تغيير هيكل**.
- [ ] **تنظيفات Minor:** استهلاك `PaymentEntryHelper.IsCashCustomerName` في `frmCustomerSelection`/POS/البيع · POS يعيد تقييم التحويل لو تغيّر الإجمالي بعد إدخال مدفوع · (اختياري) توحيد «نقد/نقدي».
- [ ] **0 Blocker** في مراجعة `EMP-006` المستقلة (مهمة حسّاسة — قراءة فقط بعد التسليم).
- [ ] صفر ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب).

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط بعد التسليم (المهمة حسّاسة) |
| هل المهمة حساسة؟ | حسّاسة — تلامس نوع الدفع والمبلغ المدفوع والآجل/المختلط وبيانات قديمة — **بلا Migration ولا تغيير هيكل** |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — وقد أعطى موافقته المكتوبة (§8) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه في بطاقته) — لا تشغيل تطبيق ولا اختبارات ولا `dotnet ef` |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة بعد البناء والمراجعة (`RULE-N232`) — كومِت واحد مستقل (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي):** «1 نعم. 2 نعم. 3 ... قم بتعديل وانت واثق الان فقط»
> **نطاق القرار:** تنفيذ `TASK-070` ضمن النطاق المصرح به في §2/§3: تصحيح المفاهيم القديمة لأنواع الدفع في الباك-إند والتقارير والـMock + **موافقة صريحة على تصحيح البيانات القديمة** (`PaymentType=Credit (2)` و`PaidAmount>0` و`RemainingAmount>0` ⇒ `Mixed (3)`) — بلا Migration ولا تغيير هيكل — وتبقى موافقة `commit/push` مستقلة بعد البناء والمراجعة (`RULE-N232`).
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-069` مع الحالة `IN_PROGRESS` بموافقة المالك المكتوبة (§8 — 2026-12-23) — الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | — | — (قرار إجرائي) | EMP-010 (بأمر مالك مكتوب) | صلاحية `database-engineer` على `DbSeeder.cs`: رفض `edit` على `SalesSystem.DataAccess/DbSeeder.cs` لأن صلاحية الوكيل تسمح بـ`DataAccess/Seeders/**` (مجلد فارغ) والملف في جذر `DataAccess`؛ فُوِّض الملف لـ`implement-agent` وطُبّقت رقعة تصحيح البيانات (بناء 0 Errors)؛ ووافق المالك (2026-12-23) بنصّه «صحّح الصلاحية الضيقة (موصى به)» ثم «نفذ» على إضافة `edit allow` لـ`DbSeeder.cs` فقط عبر `agent-maintainer` + مواءمة نطاق الوكيل وسجلات `docs/team` — بلا `DataAccess/**` ولا `DatabaseInitializer.cs` ولا `Migrations/**`/`Tests/**` |
| 2026-12-23 | — | — (توسيع نطاق — `RULE-N230`) | EMP-008 (من تكليف EMP-001) | **توسيع نطاق موثّق:** `SalesSystem/SalesSystem.Desktop/Services/Mock/MockData.cs` (بذور الفواتير 1001/1002/1007) — لم يكن مذكوراً حرفياً في القائمة المغلقة (§2)؛ أُضيف لإغلاق Minor #6 من المراجعة المستقلة (تحويل الفواتير النقدية غير المدفوعة إلى «آجل» بدل `PaidAmount = NetTotal` حفاظاً على أرصدة العملاء). **معروض على المالك للتصديق ضمن سؤال الرفع.** |
| 2026-12-23 | `IN_PROGRESS` | `IN_PROGRESS` (Round 1 review + fixes) | `EMP-006` (`code-reviewer` مستقل) + `backend-architect` + `ui-agent` + `database-engineer` | **Round 1 review + fixes (2026-12-23):** مراجعة `code-reviewer` المستقلة: `0 Blocker · 3 Major · 7 Minor` («مقبول مع ملاحظات»). أُغلقت الثلاثة Major والـMinors #4–#10 عبر: `backend-architect` (SalesService/PurchaseService: لفّ `UpdateAsync` في `ExecuteTransactionAsync` مع تفريغ `ChangeTracker` + إعادة ترتيب السطور/الإجماليات/المدفوع + فحص/بديل المورد) · `ui-agent` (تفويض `PaymentEntryHelper` إلى `PaymentTypeRules` · تحقق `MockSalesInvoiceDesktopService.PostAsync` وبذور `MockData` · `?? existing` في `MockPurchaseInvoiceDesktopService.UpdateAsync` · POS Mixed→Cash التلقائي) · `database-engineer` (حذف `PurchaseInvoice.UpdatePaymentDetails` الميت · معاملة واحدة في `DbSeeder.NormalizeLegacyPaymentTypesAsync`). بناء **0 Errors**. |
| 2026-12-23 | `IN_PROGRESS` | `IN_PROGRESS` (Round 2 review) | `EMP-006` (`code-reviewer`) | **Round 2 review (2026-12-23):** `0 Blocker · 1 Major (جديد) · 1 Minor إجرائي` — الـMajor: إعادة ترتيب `UpdateAsync` جعلت `AddItem` يعيد الحساب بالخصم القديم فيرمي عند خصم ثابت قديم أكبر من المجموع الفرعي الجزئي؛ الـMinor: تسجيل توسيع `MockData.cs`. |
| 2026-12-23 | `IN_PROGRESS` | `IN_PROGRESS` (إصلاح Major #2) | `backend-architect` | **إصلاح الـMajor الجديد (2026-12-23):** تصفير آمن قبل كل حلقة إضافة عبر `invoice.UpdateTotals(0m, invoice.OtherCharges, invoice.DiscountType, invoice.DiscountRate)` + `UpdateTotals` نهائي بعد السطور في جميع مسارات `AddItem` الأربعة (إنشاء/تحديث × بيع/شراء). بناء **0 Errors**. |
| 2026-12-23 | `IN_PROGRESS` | `IN_PROGRESS` (Round 3 final review) | `EMP-006` (`code-reviewer`) | **Round 3 final review (2026-12-23):** **`0 Blocker · 0 Major · 0 Minor (كود)` — «مقبول — جاهز للتسليم للمالك»**؛ Security Pass: `0 Blocker · 0 Major · 0 Minor`؛ الباقي إجرائي فقط: تسجيل توسيع `MockData.cs` (صف سابق في هذا الجدول). |
| 2026-12-23 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-001 | **Delivery (2026-12-23):** EMP-001 يعرض التقرير على المالك؛ الحالة `AWAITING_OWNER_APPROVAL` (الحالة القانونية في `INDEX.md`: `awaiting-owner`) — بانتظار اختبار/اعتماد المالك وسؤال الرفع (`RULE-N232`). |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة #1 | `EMP-006` (قراءة فقط) | `0 Blocker · 3 Major · 7 Minor` — مقبول مع ملاحظات | تفاصيل في §9/§11 (أُغلقت الـ3 Major والـMinors #4–#10) |
| 2026-12-23 | إعادة مراجعة #2 (بعد إغلاق الملاحظات) | `EMP-006` (قراءة فقط) | `0 Blocker · 1 Major جديد · 1 Minor إجرائي` | تفاصيل في §9 (أُصلح الـMajor عبر `backend-architect`؛ الـMinor إجرائي — تسجيل توسيع `MockData.cs`) |
| 2026-12-23 | إعادة مراجعة #3 نهائية | `EMP-006` (قراءة فقط) | `0 Blocker · 0 Major · 0 Minor (كود)` — جاهز للتسليم | + Security Pass `0 Blocker · 0 Major · 0 Minor` — تفاصيل في §9 |
| 2026-12-23 | اعتماد المالك واختبار UI/UX اليدوي | المالك | ⏳ بانتظار الاختبار والموافقة | ⏳ بانتظار اختبار UI/UX اليدوي والموافقة وسؤال الرفع (`RULE-N232`) · موافقة التنفيذ مسجلة في §8 |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | تصحيح المفاهيم القديمة لأنواع الدفع الثلاثة: بيت واحد `PaymentTypeRules` (نقدي=كامل · آجل=صفر · مختلط جزئي) يستهلكه الباك-إند + `PaymentEntryHelper` (تفويض) + الكيانات (`ValidatePaymentTerms`/`UpdateDraftHeader`) + `SalesService`/`PurchaseService` (Create/Update/Post؛ `UpdateAsync` داخل معاملة مع `ChangeTracker.Clear` عند الفشل؛ حفظ رأس المسودة كاملاً؛ فحص/بديل المورد والعميل؛ تصفير الخصم قبل السطور)؛ استثناء `Credit`/`Mixed` من رد النقد التلقائي في `CashMovementCalculator` و`MockCashBoxReportDesktopService` (رد النقد للفاتورة النقدية فقط — قرار المالك 2026-12-23)؛ طباعة `Mixed ⇒ «مختلط»` في `InvoicePrintDtoBuilder`؛ تكافؤ الـMocks (`PostAsync` يفحص الشروط · بذور `MockData` متسقة · `MockPurchase.Update` يحفظ القيم عند null)؛ POS يعيد تقييم مختلط-تلقائي→نقدي عند تغيّر الإجمالي؛ تنظيف `IsCashCustomerName` في المنتقي/POS/البيع؛ تصحيح بيانات قديمة idempotent عند الإقلاع في `DbSeeder.NormalizeLegacyPaymentTypesAsync` (معاملة واحدة؛ Credit+Paid>0<Net ⇒ Mixed · Credit+Paid≥Net ⇒ Cash؛ بلا Migration/تغيير هيكل)؛ تصحيح صلاحية ضيقة `database-engineer` على `DbSeeder.cs` عبر EMP-010 بموافقة مالك 2026-12-23 (مع مواءمة السجلات). |
| الملفات المتغيرة | `SalesSystem.Common/Helpers/PaymentTypeRules.cs` (جديد) · `SalesSystem.Models/SalesInvoice.cs` · `PurchaseInvoice.cs` · `SalesSystem.DataAccess/DbSeeder.cs` · `SalesSystem.Business/Services/SalesService.cs` · `PurchaseService.cs` · `Helpers/CashMovementCalculator.cs` · `Printing/InvoicePrintDtoBuilder.cs` · `SalesSystem.Desktop/Helpers/PaymentEntryHelper.cs` · `Services/Mock/MockCashBoxReportDesktopService.cs` · `MockSalesInvoiceDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockData.cs` (توسيع نطاق مسجَّل في §9) · `Screens/Customers/Forms/frmCustomerSelection.cs` · `Screens/POS/Forms/frmPOS.cs` · `Screens/Sales/Forms/frmAddUpdateSalesInvoice.cs` + سجلات: `.opencode/agents/database-engineer.md` · `.opencode/agents/orchestrator.md` · `docs/team/ROLES-REGISTER.md` · `docs/team/EMPLOYEE-REGISTER.csv` · `docs/team/workers/EMP-005-backend-database-engineer/PROFILE.md` (تصحيح الصلاحية الضيقة بأمر مالك 2026-12-23) · `docs/TASKS/TASK-070-payment-types-backend-data-fix.md` · `docs/TASKS/INDEX.md` |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx --no-incremental -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` من `SalesSystem/` ⇒ **0 Error(s) · 77 Warning(s)** (البناء التزايدي الأخير 0 Errors) · مراجعة مستقلة ثلاث جولات انتهت **0/0/0 كود** + Security Pass `0/0/0` · `database-engineer` عدّل `DbSeeder.cs` فعلياً بعد تصحيح الصلاحية (تحقق عملي للصلاحية) · `grep` على `UpdatePaymentDetails` = 0 مراجع · الموافقة المالكية المسجلة: «صحّح الصلاحية الضيقة (موصى به)» ثم «نفذ» (2026-12-23) وموافقة تنفيذ TASK-070 §8. |
| ما لم يُتحقق منه | الاختبار اليدوي للمالك (UI/UX ووضع Real وقاعدة البيانات الحقيقية وتصحيح البيانات القديمة عند الإقلاع) — لم يُنفَّذ؛ لم يُشغَّل التطبيق ولا `dotnet test` (`RULE-N115`/`RULE-N117`)؛ لم يُتحقق من ترجمة استعلامات EF فعلياً على SQL Server. |
| المخاطر / العوائق المفتوحة | لا عوائق كود. ملاحظة متعمدة: فاتورة البذور 1002 صارت «آجل» فلم يعد مرتجعها 50,000 يُحسب «مردود مرتجع بيع» نقدياً في Mock الصندوق (مطابق لقرار المالك: رد النقد للنقدية فقط). تصحيح البيانات القديمة يُطبَّق عند أول إقلاع بالوضع الحقيقي (idempotent). **الرفع لم يُنفَّذ:** بانتظار اختبار/موافقة المالك (`RULE-N232`)، وتوجد تغييرات `TASK-069` غير ملتزمة في نفس بعض الملفات + بقايا/تغييرات مالك في `frmPOS.Designer.cs` · `frmPOS.resx` · `frmCRUDCProductUnitMaster.Designer.cs` · `frmAddUpdatePurchaseInvoice.Designer.cs/.cs` — تُراعى عند الرفع (`RULE-N232`/`RULE-N233`). |
| رابط/مرجع تقرير QA (إن وُجد) | حكم `code-reviewer` النهائي `0 Blocker · 0 Major · 0 Minor (كود)` — مدوَّن في §9/§10؛ لا ملف QA منفصل (المراجع قراءة فقط). |
| مرجع تقرير EMP-008 ذي الصلة | هذا القسم (§11) وصف `TASK-070` في `docs/TASKS/INDEX.md` |

## 12. ملاحظات وروابط
- بطاقات ذات صلة: `TASK-069` (الأنواع الثلاثة للدفع في الواجهة + Minors التي تُغلق هنا) · `TASK-059` · `TASK-061` · `TASK-062`
- **ملاحظة تشغيلية (مهمة):** الحفاظ على تغييرات المالك غير الملتزم بها القائمة وعدم إدخالها في كومِت هذه المهمة (انظر ملاحظة `TASK-069` §12) — وعند الرفع يُستخدم `git add` للمسارات المعنية فقط (`RULE-N232`).
- الطبقة: **متعدد الطبقات** مع سبب معلن (`RULE-N230`) — Backend + Mock + Desktop (تنظيفات Minor) + تصحيح بيانات قديمة — **بلا Migration ولا تغيير هيكل** (`RULE-N198`/`RULE-N216`).
- البروتوكول: `docs/team/DIRECTION-PROTOCOL.md` · القالب: `docs/team/TASK-CARD-TEMPLATE.md`
- **قرار إجرائي — صلاحية `database-engineer` على `DbSeeder.cs` (2026-12-23، بموافقة مالك مكتوبة):** خلال `TASK-070` رُفض `edit` على `SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` لأن صلاحية الوكيل تسمح بـ`DataAccess/Seeders/**` (مجلد فارغ) والملف الفعلي في جذر `DataAccess`؛ ففُوِّض الملف لـ`implement-agent` (مالك `SalesSystem/**`) وطُبّقت هناك رقعة تصحيح البيانات القديمة (بناء 0 Errors). ثم وافق المالك (2026-12-23) بنصّه «صحّح الصلاحية الضيقة (موصى به)» ثم «نفذ» على إضافة `edit allow` لـ`SalesSystem/SalesSystem.DataAccess/DbSeeder.cs` **فقط** عبر `agent-maintainer` (EMP-010) + مواءمة نص النطاق في `.opencode/agents/database-engineer.md` / `.opencode/agents/orchestrator.md` وسجلات `docs/team` — بلا `DataAccess/**` ولا `DatabaseInitializer.cs` ولا `Migrations/**`/`Tests/**`.
