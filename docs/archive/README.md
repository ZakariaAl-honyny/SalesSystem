# مجلد الأرشيف (docs/archive) — نطاق EMP-007

> **المالك الوحيد للكتابة:** `EMP-007` — أمين الأرشيف والتوثيق (Archive & Documentation Officer).
> **الدور:** `.opencode/agents/archive-documentation-officer.md` (فعّال — أُنشئ الملف وسُجّل بموافقة المالك 2026-12-17).
> **المرجع:** `AGENTS.md` §2.44 · `docs/team/ROLES-REGISTER.md` · `docs/team/WORKFLOW.md`

## 1. الغرض من المجلد

حفظ **ذاكرة النظام**: نسخ أرشيفية كاملة للملفات والسجلات المستبدلة أو المغلقة، بتاريخ وسبب ومسار أصل، بحيث يمكن تتبع أي قرار أو نسخة قديمة دون حذف أي شيء. الأرشيف إلزامي؛ **الحذف ممنوع على جميع الموظفين**.

## 2. القواعد الإلزامية

1. **الحذف ممنوع:** لا يُحذف أي ملف/سجل/بطاقة/وثيقة/نسخة قديمة — لا من EMP-007 ولا من أي موظف آخر. الأرشيف هو البديل الوحيد.
2. **الأرشفة إلزامية:** عند إغلاق مهمة (`DONE`) أو استبدال وثيقة/سجل جوهري أو صدور قرار مالك/EMP-001 موثق بالأرشفة ⇒ تُنشأ نسخة أرشيفية كاملة المحتوى.
3. **تاريخ + سبب + مسار أصل:** كل نسخة أرشيفية تُوسم وتُفهرس بالتاريخ (`YYYY-MM-DD`) والسبب (إغلاق مهمة · استبدال/تحديث · قرار مالك · إلخ) ومسار الملف الأصلي ومرجع القرار (بطاقة/اقتباس).
4. **لا فقد ولا تشويه:** تُحفظ النسخة بمحتواها الكامل كما كان؛ لا تُختصر ولا تُعاد صياغتها. بيانات الأرشيف (التاريخ/السبب/الأصل) توضع في الفهرس/مسار الأرشيف لا بتعديل محتوى النسخة.
5. **الأصل يبقى:** EMP-007 ينسخ إلى `docs/archive/` ولا يحذف الأصل؛ أي إزالة من المجلد النشط لا يقوم بها إلا المالك أو من يفوضه كتابةً بعد وجود النسخة الأرشيفية الموثقة.
6. **قيد `CHANGELOG`:** كل أرشفة تُسجَّل في `docs/CHANGELOG.md` (التاريخ · الوصف · السبب · المرجع · مسار النسخة) — إلزامي.
7. **رفض الحذف:** أي طلب حذف يُرفض ويُصعَّد إلى EMP-001/المالك.

## 3. التسمية والتنظيم المقترح

```text
docs/archive/
├── README.md                      ← هذا الملف (قواعد الأرشيف)
├── ARCHIVE-INDEX.md               ← فهرس الأرشيف (تاريخ · سبب · مسار الأصل · مسار النسخة · المرجع) — يحدّثه EMP-007
├── acounts.md                     ← ملف تاريخي قائم — مرجع فقط (انظر §5)
└── YYYY-MM-DD/
    └── <مسار/الأصل أو اسم الملف>  ← نسخة أرشيفية واضحة المصدر
```

- لكل أرشفة: أنشئ نسخة تحت `docs/archive/YYYY-MM-DD/...` بمسار يحاكي الأصل أو باسم واضح لا يلتبس، وأضف صفاً في `ARCHIVE-INDEX.md` (أو الفهرس المعتمد) يحمل: التاريخ · السبب · مسار الأصل · مسار النسخة · المرجع/القرار · الموظف المنفّذ (EMP-007).
- فهرس الأرشيف اختياري الشكل لكنه إلزامي القيمة: يجب أن يسمح بالعثور على أي أصل مؤرشف وتاريخه وسببه من غير تخمين.
- لا تُعدَّل النسخ المؤرشفة لاحقاً؛ أي تحديث يتم بنسخة جديدة بتاريخ جديد وسبب جديد، ويُشار إلى السابقة.

## 4. العلاقة بالأرشيف القائم للمهام (`docs/TASKS/ARCHIVE/`)

- بروتوكول `docs/TASKS/ARCHIVE/` القائم (نقل/أرشفة بطاقات المهام المغلقة وفهرستها بلا حذف) يبقى كما هو ضمن `docs/TASKS/**`، ويتولاه EMP-008 وفق القواعد القائمة؛ ولا يُحذف منه شيء ولا تُعاد تسمية البطاقات القديمة.
- EMP-007 يوثّق في `docs/CHANGELOG.md` و`docs/archive/` عند الحاجة، ولا يكتب داخل `docs/TASKS/**` (نطاق EMP-008).

## 5. ملاحظة الملف التاريخي `docs/archive/acounts.md`

- الملف الموجود `docs/archive/acounts.md` **مرجع تاريخي فقط** — يُحفظ كما هو ولا يُعدَّل ولا يُحذف ولا يُعتمد كوثيقة تشغيل حالية. أي أرشفة جديدة تُضاف كملفات/فهرس منفصلة ولا تستبدله ولا تمسّه.

## 6. ما لا يُفعل

- لا حذف ولا نقل بلا قرار؛ لا تعديل/حذف `docs/archive/acounts.md` ولا أي ملف تاريخي قائم بلا مسوغ موثق/قرار مالك.
- لا كتابة خارج `docs/archive/**` و`docs/CHANGELOG.md`؛ لا كود ولا بطاقات مهام ولا سجلات فريق ولا `.opencode/**` ولا `AGENTS.md`.
- لا أسرار أو بيانات اعتماد أو بيانات عملاء حساسة في الأرشيف/الفهرس/CHANGELOG.
- لا موافقة نهائية باسم المالك؛ لا اختبارات آلية ولا تشغيل تطبيق ولا ترحيلات ولا `git add/commit/push`.

## 7. العلاقة بالمهام

- أعمال الأرشيف تُنفَّذ ضمن بطاقات مهام (`docs/TASKS/`) أو تكليف موثق من EMP-001/المالك؛ الموظف الأساسي `EMP-007`، والملفات المسموحة المغلقة في البطاقة هي الحد الأقصى.
- عند استلام بطاقة: يقرأ EMP-007 البطاقة + بروفايله + `ROLES-REGISTER.md` + `WORKFLOW.md` + `docs/archive/README.md`، ينشئ النسخة الأرشيفية + قيد CHANGELOG داخل نطاقه، ثم يعيد تقرير تسليم (ما أُنجز · الملفات · ما تم التحقق منه · ما لم يُتحقق منه · المخاطر/الملاحظات).
- أي طلب حذف أو حاجة لملف خارج نطاقه ⇒ توقف وارفض الحذف وصعّد إلى EMP-001 ثم المالك.

## 8. حزم الأرشيف (Archive Packs)

### 2026-12-18 — `dead-code-2026-12-18` (أرشفة 6 شاشات ميتة — TASK-057)

- **التاريخ:** 2026-12-18
- **السبب:** إزالة الكود الميت من الواجهة (`TASK-057` — المرحلة أ: الأرشفة المسبقة) بأمر المالك 2026-12-18.
- **العدد:** **18 ملفاً** (6 شاشات × `.cs` + `.Designer.cs` + `.resx`) — نسخ كاملة من الأصل قبل أي إزالة.
- **المسار:** `docs/archive/dead-code-2026-12-18/<المسار النسبي نفسه بعد SalesSystem/>` — الأصل باقٍ في مكانه ولم يُحذف أي ملف.
- **الشاشات:** `frmSupplierStatement` · `frmPurchaseItem` · `frmPurchaseItemInfo` · `frmPurchaseDiscount` · `frmPurchaseOtherDetails` (تحت `Screens/Purchases/Forms/`) · `frmPurchaseInvoicePrint` (تحت `Screens/All Invoices Screens/Purchases/`).
- **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` · القيد: `docs/CHANGELOG.md` (2026-12-18).

### 2026-12-18 — `deferred-v2-2026-12-18` (أرشفة ميزة الجرد الفعلي والتحويل المخزني وشاشة المخزون — تأجيل إلى V2)

- **التاريخ:** 2026-12-18
- **السبب:** قرار المالك (MVP أدنى) — تأجيل محاضر الجرد الفعلي وسندات التحويل المخزني وشاشة نظرة عامة المخزون `frmInventory` (تنفيذ Mock فقط — لا خدمات BLL/DB في V1) إلى V2 وإخراجها من V1؛ الأرشفة قبل الإزالة.
- **العدد:** **25 ملفاً** (7 شاشات × `.cs` + `.Designer.cs` + `.resx` = 21 · عقدا Desktop = 2 · تنفيذا Mock = 2).
- **المسار:** `docs/archive/deferred-v2-2026-12-18/<المسار النسبي نفسه بعد SalesSystem/>` — الأصل باقٍ في مكانه ولم يُحذف أي ملف؛ إزالة الأصل من المجلد النشط يقوم بها المالك وحده.
- **الأصناف:** `frmInventory` · `frmStocktakingNew` · `frmWarehouseTransferNew` · `frmStocktakingPrint` · `frmStocktakingPrintAdjustment` · `frmStocktakingPrintCard` · `frmWarehouseTransferPrint` (تحت `Screens/Inventory/Forms/`) · `IStocktakingDesktopService` · `IWarehouseTransferDesktopService` (تحت `Services/Interfaces/`) · `MockStocktakingDesktopService` · `MockWarehouseTransferDesktopService` (تحت `Services/Mock/`).
- **دليل الحزمة:** `docs/archive/deferred-v2-2026-12-18/README.md` · **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` (25 صفاً) · **القيد:** `docs/CHANGELOG.md` (2026-12-18).

### 2026-12-18 — إضافة إلى حزمة `deferred-v2-2026-12-18` (تنظيف قائمة `frmMain` — D1/D2)

- **التاريخ:** 2026-12-18
- **السبب:** موافقة المالك 2026-12-18 («نفذ الان») على تنظيف قائمة `frmMain` — إزالة شاشة المدفوعات المكررة `frmListPayments` (D1) وشاشة حركة المخزون المتداخلة `frmInventoryList` (D2) بعد أرشفتهما.
- **العدد:** **6 ملفات** (شاشتان × `.cs` + `.Designer.cs` + `.resx`) — تُضاف إلى الحزمة القائمة (25 → **31 ملفاً**).
- **المسار:** `docs/archive/deferred-v2-2026-12-18/` — الأصل باقٍ في مكانه ولم يُحذف أي ملف؛ إزالة الأصل من المجلد النشط يقوم بها المالك وحده، وإزالة مراجع القائمة/DI مسؤولية `ui-agent`.
- **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` (قسم 2026-12-18 — إضافة إلى `deferred-v2-2026-12-18` · 6 صفوف) · **القيد:** `docs/CHANGELOG.md` (2026-12-18).
- **تحديث 2026-12-18:** أُزيلت الأصول الستة من `SalesSystem/**` بأمر المالك («نفّذ الحذف») عبر `implement-agent` — الأرشيف هو النسخة المرجعية الوحيدة؛ البناء بعد الحذف 0 Error(s) · 73 Warning(s) (incremental).

### 2026-12-23 — dead-code-2026-12-23 (أرشفة frmCalculator قبل الإزالة)

- **التاريخ:** 2026-12-23
- **السبب:** قرار المالك 2026-12-23 — استبدال شاشة الآلة الحاسبة الداخلية `frmCalculator` بآلة حاسبة ويندوز تُفتح من «الأدوات ← الآلة الحاسبة» في `frmMain` عبر `calc.exe`؛ فتُؤرشف الشاشة قبل إزالتها من المشروع.
- **العدد:** **3 ملفات** — `frmCalculator.cs` · `frmCalculator.Designer.cs` · `frmCalculator.resx` (نسخ كاملة المحتوى).
- **المسار:** `docs/archive/dead-code-2026-12-23/SalesSystem.Desktop/Screens/Tools/Forms/` (مسار يحاكي الأصل تحت `SalesSystem.Desktop/`). الأرشفة سبقت الإزالة (EMP-007 لا يحذف).
- **الحالة وقت القيد (2026-12-23):** أرشفة مسبقة — الأصول الثلاثة كانت لا تزال في `SalesSystem.Desktop/Screens/Tools/Forms/`، و`frmCalculator` كان مسجّلاً في DI (`Program.cs:354`) ومفتوحاً من `frmMain.cs:423`، ولا ذكر لـ`calc.exe` في الكود آنذاك. **[مُتجاوَز بالتحديث أدناه]**
- **تحديث 2026-12-23 — الأصل أُزيل من المشروع بعد الأرشفة:** نُقلت الملفات الثلاثة فعلياً إلى الحزمة وحُذف المصدر من `SalesSystem.Desktop/Screens/Tools/Forms/` — **النسخة الأرشيفية هي المرجع الوحيد**؛ `Program.cs` لم يعد يسجّل `frmCalculator` · `frmMain.msbtnCalculator_Click` يفتح `calc.exe` عبر `ProcessStartInfo` مع `UseShellExecute = true` (و`try/catch` + `Log.Error` + `clsDialogs.Error` برسالة عربية) — أداة «الأدوات ← الآلة الحاسبة» الآن **آلة حاسبة ويندوز**.
- **البناء بعد الإزالة (2026-12-23):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) · 91 Warning(s)** (مخرَج البناء من تقرير التنفيذ — لم أُعِد البناء بنفسي).
- **دليل الحزمة:** `docs/archive/dead-code-2026-12-23/README.md` · **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` (أعلى الملف — 3 صفوف) · **القيد:** `docs/CHANGELOG.md` (2026-12-23).

### 2026-12-24 — `dead-code-2026-12-24` (أرشفة شاشتَي مدفوعات الموردين القديمتين قبل الإزالة)

- **التاريخ:** 2026-12-24
- **السبب:** قرار المالك 2026-12-24 — اعتماد الشاشة المدمجة الجديدة `frmCRUDSupplierPaymentsMaster` واستبدال القديمتين بها: شاشة القائمة `frmListSupplierPayments` وحوار سند الصرف `frmSupplierPaymentDialog`؛ فتُؤرشف الشاشتان بملفاتهما الستة **قبل** إزالتهما من المشروع.
- **العدد:** **6 ملفات** — `frmListSupplierPayments.cs` · `frmListSupplierPayments.Designer.cs` · `frmListSupplierPayments.resx` · `frmSupplierPaymentDialog.cs` · `frmSupplierPaymentDialog.Designer.cs` · `frmSupplierPaymentDialog.resx` (نسخ كاملة المحتوى).
- **المسار:** `docs/archive/dead-code-2026-12-24/SalesSystem.Desktop/Screens/Payments/Forms/` (مسار يحاكي الأصل تحت `SalesSystem.Desktop/`).
- **الحالة وقت القيد (2026-12-24):** أرشفة مسبقة — الأصول الستة لا تزال في `SalesSystem.Desktop/Screens/Payments/Forms/`؛ EMP-007 لا يحذف ولا يعدّل الأصل — إزالة المصدر من `SalesSystem/**` يقوم بها المتخصص المنفّذ **بعد** الأرشفة.
- **دليل الحزمة:** `docs/archive/dead-code-2026-12-24/README.md` · **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` (أعلى الملف — 6 صفوف) · **القيد:** `docs/CHANGELOG.md` (2026-12-24).

### 2026-12-28 — `dead-code-2026-12-28` (أرشفة الشاشات القديمة الثلاث بـ`git mv` — استبدالها بالشاشة العامة `frmCashDocumentsMaster`)

- **التاريخ:** 2026-12-28
- **السبب:** قرار المالك 2026-12-28 — «أرشف الشاشات القديمة واحذف ملفاتها من المشروع وأرشفها» — بعد استبدال الشاشات الثلاث القديمة `frmCRUDCustomerReceiptsMaster` (سندات القبض) · `frmCRUDSupplierPaymentsMaster` (سندات صرف الموردين) · `frmCRUDCExpensesMaster` (المصروفات) بالشاشة العامة الموحّدة `frmCashDocumentsMaster` (`TASK-084` Stage B).
- **العدد:** **9 ملفات** — 3 شاشات × `.cs` + `.Designer.cs` + `.resx` (نقل `git mv` يحفظ تاريخ Git — بلا حذف نهائي للسجل).
- **المسار:** `docs/archive/dead-code-2026-12-28/<Module>/Forms/` (`CustomerReceipts/Forms/` · `Payments/Forms/` · `Expenses/Forms/`) — من `SalesSystem.Desktop/Screens/<Module>/Forms/`.
- **حالة المراجع:** أُزيلت كل المراجع البرمجية للشاشات الثلاث قبل النقل (`Program.cs` DI · `frmMain.cs` · `frmListCashBoxTransactions.cs`) — لا مراجع متبقية في `SalesSystem/**`.
- **ملاحظة:** `CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` يحمل تعديلاً سابقاً غير مودَع (إصلاح احتساب المتاح — `TASK-086` §16) نُقل سليماً.
- **دليل الحزمة:** `docs/archive/dead-code-2026-12-28/README.md` · **الفهرس التفصيلي:** `docs/archive/ARCHIVE-INDEX.md` (أعلى الملف — 9 صفوف + الفهرس العكسي) · **القيد:** `docs/CHANGELOG.md` (2026-12-28).
