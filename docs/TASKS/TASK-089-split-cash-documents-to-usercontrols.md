# TASK-089 — تقسيم الشاشة العامة إلى UserControls (`ctrl*`) — فصل المسؤوليات (Separation of Concerns)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-089` |
| العنوان | تقسيم الشاشة العامة إلى UserControls (`ctrl*`) — فصل المسؤوليات (Separation of Concerns) |
| الحالة الحالية | `CLOSED` |
| الحالة القديمة المقابلة | `closed` |
| الحالة السابقة | `AWAITING_OWNER_APPROVAL` |
| الأولوية | عادية — إعادة هيكلة واجهة وتنظيم كود (السلوك المالي لا يتغير) |
| الحساسية | عادي — واجهة/فصل كود فقط (لا تغيير في منطق الحسابات/العقود) · ملاحظة `RULE-N218`: الشاشة تمسّ مستندات مالية، فأي مساس بالعقود يرفع الضوابط |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-004` (`ui-agent` / desktop-developer) — **عنصر `ctrl*` واحد لكل وكيل** (`RULE-N156`) · التنفيذ الموجي وفق المراحل (§3) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) عند الحاجة · `mock-qa` عند مساس الـMock |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-28 |
| آخر تحديث | 2026-12-28 |
| مسار المخرج | هذه البطاقة `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` + صف `TASK-089` في `docs/TASKS/INDEX.md` — والتنفيذ لاحقاً: `frmCashDocumentsMaster` Shell + `ICashDocumentEditor` + 4 عناصر `ctrl*` (انظر §2 و§4) |
| مسار التشغيل | **شات مستقل Brief-First** (`RULE-N239`) — Plan → Pilot (`ctrlExpenseEditor` T5) → اختبار المالك → تعميم العناصر الثلاثة الباقية (T1 · T2 · T3/T4) · لا يُنفَّذ داخل شات `TASK-084`/G8 |

> **حالة الطلب:** **مسجَّل فقط** (`OPEN`) — لا كود ولا تعديل قبل بطاقة التوجيه (`RULE-N228`) والاعتماد الإجرائي من EMP-001 وتفويض موظف أساسي واحد.

## 1. الهدف / المشكلة

**نصّ المالك الحرفي (2026-12-28):**
> «الشاشات كلهم بدل ما هن شاشات Forms نخليهن User Controls… ونغير النمط حقهن عن طريق الـRadio Buttons… ونظهر ونخفيها على حسب الخيار ونفصل الكود… نعمل separation of concerns — ما يكون الكود كله في شاشة واحدة… نعمل خطة التقسيم هذه في داخل الـUser Controls ونستخدمها في الشاشة»

**وجوابه على النطاق:** «النطاق: نبدأ بالشاشة العامة فقط الآن».
**وجوابه على التوقيت:** «الآن — بعد كومِت حفظ محلي لحالة G8 (موصى به)» — والكومِت أُنشئ: `f8c614b`.

**المشكلة:** الشاشة العامة `frmCashDocumentsMaster` (5 حالات: عميل+قبض · مورد+صرف · عكس قبض T3 · عكس صرف T4 · صندوق+صرف «مصروف» T5) تحمل اليوم كل المنطق في ملف شاشة واحد (`frmCashDocumentsMaster.cs` + المصمّم): يظهر/يخفي الحقول بحسب مجموعات الـRadio Buttons الثلاث، ويربط الحفظ/التحميل/التحقق لكل الأنواع — فيتضخّم الملف ويصعب صيانته وتعديل حالة دون غيرها.

**المطلوب (المعمار المتفق عليه):**
1. **`frmCashDocumentsMaster` = Shell (قشرة):** مجموعات الـradio الثلاثة (الطرف/العملية/نوع الربط) · `gbToolbar` · الشبكة · `pnlSummary` · `gbFilter` — **يربط ولا يعرف تفاصيل المستند**؛ يعرض/يخفي الـcontrol المناسب بحسب الخيار المختار.
2. **عقد موحّد `ICashDocumentEditor` + أساس `CashDocumentEditorBase : UserControl`:**
   - `Kind` (نوع المستند)
   - `LoadDocument(dto)` · `BuildSaveRequest()` · `Validate()` · `IsDirty` · `ResetNew()` · `SetEditable(bool)`
   - أحداث: `TotalsChanged` · `DirtyChanged`
3. **4 عناصر `ctrl*` (`RULE-N67`)** — كلٌّ بمصمّمه وكوده:
   - `ctrlCustomerReceiptEditor` — T1 (عميل + قبض)
   - `ctrlSupplierPaymentEditor` — T2 (مورد + صرف)
   - `ctrlReversalEditor` — T3/T4 (عكس قبض / عكس صرف — باتجاه)
   - `ctrlExpenseEditor` — T5 (صندوق + صرف «مصروف»)
4. **المشتركات تبقى بيوتاً واحدة:** `AutoNotesHelper` · `RequiredFieldHelper` · `DefaultSelectionHelper` · `LiveTafqeetHelper` · `clsDialogs`/`clsFormat` (`RULE-N169`/`RULE-N172`).
5. **DI:** `AddTransient` لكل `ctrl*` + **مُنشئ فارغ للمصمّم** + `Attach(IServiceProvider)` (نمط `RULE-N03` موثّق).
6. **قواعد إلزامية:**
   - كل عنصر يُعلَن في `*.Designer.cs` (`RULE-N145`) — لا عناصر دائمة تُبنى وقت التشغيل.
   - ألوان حرفية بصيغة `Convert.ToInt32` في المصمّمات (`RULE-N134`/`RULE-N140`/`RULE-N204`).
   - `RULE-N191` — `Enter` يمشي بترتيب العرض داخل الـcontrol ثم يُسلِّم لزر الوضع.
   - **لا حذف للكود القديم قبل شهادة بديله** (كل حالة تُرحَّل ثم تُشهد ثم يُحذف كودها القديم).
   - **`frmCashDocumentsMaster` يبقى `frm*`** بقواعد §2.49 (`tlpRoot`/`pnlContent` · `FixedSingle` · التوسيط) — التقسيم داخلي إلى `ctrl*`.

**المراحل (خطة التنفيذ):**
- **المرحلة 0 — مواصفة التقسيم:** العقد/الحدود/جدول نقل الحقول والأزرار والمنطق من الشاشة إلى العناصر الأربعة (تُعرض رؤوس أقلام الخطة — `RULE-N253`).
- **المرحلة 1 — Pilot `ctrlExpenseEditor` (T5 — الأبسط):** Stage A + اختبار المالك اليدوي — لا تعميم قبل الشهادة (`RULE-N184`).
- **المرحلة 2 — T1 ثم T2 ثم T3/T4:** **control لكل وكيل** (`RULE-N156` — لا يُقسَّم الـcontrol على وكيلين).
- **المرحلة 3 — تنظيف الـShell:** إزالة الكود القديم من `frmCashDocumentsMaster` بعد شهادة البدايل + مراجعة مستقلة + تشغيل الاختبارات الآلية (≥ 173 اختباراً — حسب ما ورد في التكليف) + بناء `0 Errors`.

**لماذا الآن:** قرار المالك (2026-12-28) بالبدء بالشاشة العامة فقط الآن، بعد كومِت حفظ حالة G8 `f8c614b`، لتقليل تضخّم الشاشة وتفصيلها إلى مسؤوليات مستقلة.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- المدخلات/المراجع (قراءة):
  - `AGENTS.md` — `RULE-N01`…`RULE-N12` (نمط الواجهة وDI) · `RULE-N67` (`ctrl*` تسجيل DI) · `RULE-N145` (العناصر مُعلَنة في المصمّم) · `RULE-N134`/`RULE-N140`/`RULE-N204` (الألوان والمصمّم = التشغيل) · `RULE-N156` (مهمة ثقيلة = وكيل واحد لكل عنصر) · `RULE-N169`/`RULE-N172` (المكان الواحد) · `RULE-N184` (لا تعميم قبل شهادة Pilot) · `RULE-N191` (Enter وترتيب العرض) · `RULE-N228`/`RULE-N229`/`RULE-N230`/`RULE-N231`/`RULE-N232`/`RULE-N233` (بطاقة التوجيه · السؤال السريع · حدود الطبقات · المكبدات · الرفع) · `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N239`…`RULE-N242` (شات مستقل Brief-First · Plan → Pilot → تعميم) · `RULE-N253` (رؤوس أقلام الخطة) · `RULE-N265` (وكيل منفِّذ واحد يبني بنفسه) · `RULE-N266`/`RULE-N267` (القراءة الاقتصادية · إبلاغ الملاحظات).
  - `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md` · `docs/TASKS/INDEX.md` · `docs/TASKS/TASK-084-reversal-documents.md` (سياق الشاشة العامة `frmCashDocumentsMaster`).
- **الملفات المرشَّحة للتنفيذ (قائمة مغلقة مبدئية — تُثبَّت في بطاقة التوجيه عند البدء):**
  - **الشاشة العامة (Shell — تُعدَّل):**
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/frmCashDocumentsMaster.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/frmCashDocumentsMaster.Designer.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Forms/frmCashDocumentsMaster.resx` (عند لزومه)
  - **العناصر الأربعة `ctrl*` (جديدة — يُثبَّت مسارها الدقيق في بطاقة التوجيه — المقترح `Screens/CashDocuments/Controls/`):**
    - `ctrlCustomerReceiptEditor` (T1) · `ctrlSupplierPaymentEditor` (T2) · `ctrlReversalEditor` (T3/T4) · `ctrlExpenseEditor` (T5) — كلٌّ بملفاته `*.cs` + `*.Designer.cs` (+ `.resx` عند الحاجة)
    - العقد/الأساس: `ICashDocumentEditor` + `CashDocumentEditorBase` (ملف/ملفان مستقلان)
  - **التسجيل (DI):** `SalesSystem/SalesSystem.Desktop/Program.cs` — أسطر `AddTransient` للعناصر الأربعة (`RULE-N67`) — **بأقل تعديل ممكن**.
  - **قراءة فقط (لا تُعدَّل إلا لضرورة العقد وبموافقة مالك صريحة — `RULE-N231`):**
    - `SalesSystem/SalesSystem.Desktop/Services/Interfaces/ICashDocumentsDesktopService.cs`
    - `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectCashDocumentsService.cs`
    - `SalesSystem/SalesSystem.Desktop/Services/Mock/MockCashDocumentsDesktopService.cs` · `MockCashDocumentsData.cs`
  - **توثيق:** `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` (تحديث الحالة — `EMP-008`).

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل

- **بند 1 — المرحلة 0 (مواصفة التقسيم):** تحديد العقد `ICashDocumentEditor`/`CashDocumentEditorBase` وحدوده، وجدول نقل كل حقل/زر/منطق من `frmCashDocumentsMaster` إلى العناصر الأربعة (`T5` ثم `T1` ثم `T2` ثم `T3/T4`) — تُعرض رؤوس أقلام الخطة للمالك قبل بدء التنفيذ (`RULE-N253`).
- **بند 2 — المرحلة 1 (Pilot `ctrlExpenseEditor` — T5):** أبسط element أولاً — Stage A + اختبار المالك اليدوي — **لا تعميم قبل الشهادة** (`RULE-N184`).
- **بند 3 — المرحلة 2 (التعميم على العناصر الثلاثة الباقية):** `ctrlCustomerReceiptEditor` (T1) ثم `ctrlSupplierPaymentEditor` (T2) ثم `ctrlReversalEditor` (T3/T4) — **control لكل وكيل** (`RULE-N156`) — بولات ≤ 4 وكلاء/موجة (`RULE-N159`).
- **بند 4 — المرحلة 3 (تنظيف الـShell):** حذف الكود القديم من `frmCashDocumentsMaster` **فقط بعد شهادة بديله** · ربط الـShell بالعقد والعناصر · مراجعة مستقلة (`code-reviewer`) · تشغيل الاختبارات الآلية (≥ 173 اختباراً بحسب التكليف) · بناء `0 Errors`.
- **بند 5 — الالتزام بالقواعد الملزمة:** كل عنصر مُعلَن في `.Designer.cs` (`RULE-N145`) · الألوان الحرفية (`RULE-N134`/`RULE-N140`/`RULE-N204`) · `RULE-N191` (Enter داخل الـcontrol) · `RULE-N169`/`RULE-N172` (المشتركات تبقى بيوتاً واحدة — لا نسخ) · `RULE-N67` (DI) · `RULE-N03` (مُنشئ فارغ + `Attach(IServiceProvider)`).
- **بند 6 — الإغلاق:** تقرير تسليم (الملفات · السطور · `TASK-089` · ⚠️ · «قراءات: N · بحث: M · بناء: K») + تحديث الحالة = `EMP-008` بعد إبلاغ EMP-001/المالك · `commit` مستقل بعد موافقة المالك (`RULE-N232`/`RULE-N233`/`RULE-N244`).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. **السلوك المالي لا يتغير**: منطق الحسابات/العقود (`ICashDocumentsDesktopService` · `DirectCashDocumentsService` · الـMock) لا يُمسّ إلا لضرورة العقد وبموافقة مالك صريحة. **خارج النطاق: بقية شاشات النظام الآن** (تُترك لمرحلة لاحقة بقرار مالك).

## 4. مخرج العمل المطلوب (المسار)

- **المرحلة الأولى (هذه البطاقة — منجزة):** `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` + صف `TASK-089` في `docs/TASKS/INDEX.md`.
- **المرحلة الثانية (عند البدء — شات مستقل Brief-First):** بطاقة التوجيه (`RULE-N228`) + رؤوس أقلام الخطة (`RULE-N253`) ← مواصفة التقسيم (المرحلة 0) ← Pilot `ctrlExpenseEditor` (T5) + اختبار المالك ← تعميم T1 ثم T2 ثم T3/T4 ← تنظيف الـShell + مراجعة + بناء `0 Errors` (≥ 173 اختباراً آلياً).
- **الملفات المرافقة المتوقّعة:** 4 عناصر `ctrl*` (`*.cs` + `*.Designer.cs` ± `.resx`) + ملف العقد/الأساس + تعديلات `frmCashDocumentsMaster` + أسطر DI في `Program.cs`.

## 5. خارج النطاق صراحةً (ممنوع)

- **بقية شاشات النظام الآن** (`Screens/**` غير `CashDocuments` — تُترك لمرحلة لاحقة بقرار مالك).
- **الـBLL / DataAccess / Models / DTO / Migrations** (`SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `SalesSystem.DTO/**` · `SalesSystem.DataAccess/Migrations/**` — `RULE-N216`/`RULE-N198`).
- **تعديل منطق الحسابات/العقود** (`ICashDocumentsDesktopService.cs` · `DirectCashDocumentsService.cs` · `MockCashDocumentsDesktopService.cs` · `MockCashDocumentsData.cs`) إلا لضرورة العقد وبموافقة مالك صريحة — والمكبدات لا تُعدَّل افتراضياً (`RULE-N231`).
- **حذف أي كود قديم قبل شهادة بديله** · حذف أو إعادة تسمية أي سجل قديم.
- تشغيل/فتح WinForms (`RULE-N117`) · `git add/commit/push` بلا موافقة مالك مكتوبة (`RULE-N232`/`RULE-N244`).
- تعديل `AGENTS.md` أو `.opencode/**` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [ ] صف `TASK-089` مسجَّل في `docs/TASKS/INDEX.md` بعد `TASK-088` بالسكيمة القائمة (`open`) بلا مسّ أي صف آخر.
- [ ] البطاقة تستوفي حقول `docs/team/TASK-CARD-TEMPLATE.md` (الهدف · المدخلات المغلقة · النطاق · المخرج · خارج النطاق · معايير القبول · المراجعة والموافقة · القرار الحرفي · سجل الحالة).
- [ ] يوجد عقد موحّد `ICashDocumentEditor` + `CashDocumentEditorBase` بالأعضاء المعلنة (`Kind` · `LoadDocument` · `BuildSaveRequest` · `Validate` · `IsDirty` · `ResetNew` · `SetEditable` · `TotalsChanged` · `DirtyChanged`).
- [ ] أربعة عناصر `ctrl*` — كلٌّ بمصمّمه وكوده (`ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor`) — مسجَّلة في DI (`Ctrl*` `AddTransient`) · مُنشئ فارغ + `Attach(IServiceProvider)` · كل عنصر مُعلَن في `.Designer.cs` (`RULE-N145`) وألوانه الحرفية `Convert.ToInt32` (`RULE-N204`).
- [ ] `frmCashDocumentsMaster` صار Shell يربط ولا يعرف تفاصيل المستند: يظهر ويخفي الـcontrol بحسب الـRadio Buttons (5 حالات: T1 · T2 · T3 · T4 · T5) — والحالات الخمس تعمل كما كانت (السلوك المالي لا يتغير).
- [ ] البيت الواحد محفوظ (`RULE-N169`/`RULE-N172`): `AutoNotesHelper` · `RequiredFieldHelper` · `DefaultSelectionHelper` · `LiveTafqeetHelper` · `clsDialogs`/`clsFormat` — صفر نسخ محلية منها في أي من العناصر الأربعة.
- [ ] Pilot `ctrlExpenseEditor` مشهود باختبار المالك اليدوي (`RULE-N184`) قبل تعميم العناصر الثلاثة الباقية — وعنصر لكل وكيل (`RULE-N156`).
- [ ] لا يُحذف الكود القديم من `frmCashDocumentsMaster` إلا بعد شهادة بديله · `RULE-N191` (Enter داخل الـcontrol ثم التسليم لزر الوضع) محفوظ.
- [ ] بناء `0 Errors` من الوكيل المنفِّذ (`RULE-N265`) + مراجعة مستقلة `code-reviewer` + الاختبارات الآلية (≥ 173 اختباراً) + قائمة اختبار يدوي عربية (3–7 خطوات — `RULE-N116`) + سطر القياس «قراءات: N · بحث: M · بناء: K» (`RULE-N266`).
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` عند تنظيف الـShell/المراجعة النهائية · و`mock-qa` إن مُسَّ الـMock |
| هل المهمة حساسة؟ | عادي — واجهة/فصل كود (السلوك المالي لا يتغير) · تُراقب `RULE-N218` عند أي مساس بالعقود |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — رؤوس أقلام الخطة (`RULE-N253`) + اختبار Pilot `ctrlExpenseEditor` (`RULE-N184`) + اختبار الحالات الخمس بعد التعميم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اختبار المالك اليدوي + موافقته النهائية |
| هل يُسمح بأمر shell؟ | نعم عند التنفيذ — `dotnet build`/`dotnet test` فقط للوكيل المنفِّذ المخوَّل (`RULE-N265`) |
| هل يُسمح بـcommit/push؟ | لا — لا `commit` ولا `push` بلا سؤال المالك وموافقته (`RULE-N232`/`RULE-N244`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي):** «الشاشات كلهم بدل ما هن شاشات Forms نخليهن User Controls… ونغير النمط حقهن عن طريق الـRadio Buttons… ونظهر ونخفيها على حسب الخيار ونفصل الكود… نعمل separation of concerns — ما يكون الكود كله في شاشة واحدة… نعمل خطة التقسيم هذه في داخل الـUser Controls ونستخدمها في الشاشة»
> **النطاق (جواب المالك على سؤال النطاق):** «النطاق: نبدأ بالشاشة العامة فقط الآن»
> **التوقيت (جواب المالك على سؤال التوقيت):** «الآن — بعد كومِت حفظ محلي لحالة G8 (موصى به)» — والكومِت أُنشئ: `f8c614b`.
> **نطاق القرار:** تقسيم الشاشة العامة `frmCashDocumentsMaster` فقط (5 حالات: عميل+قبض · مورد+صرف · عكس قبض T3 · عكس صرف T4 · صندوق+صرف «مصروف» T5) إلى Shell + 4 عناصر `ctrl*` بعقد موحّد — **لا بقية شاشات النظام الآن** (مرحلة لاحقة بقرار مالك).
> **سجّله:** EMP-008 (من رسالة EMP-001 الناقلة)

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-28 | — | `OPEN` | EMP-008 | إنشاء البطاقة (بقرار المالك 2026-12-28 — §8) + صف `TASK-089` في `docs/TASKS/INDEX.md` |
| 2026-12-28 | `OPEN` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتمال التنفيذ — المراحل 1→3 (العناصر الأربعة + تنظيف الشل 3,758 → 2,080 سطراً · المصمّم 1,957 → 1,125 · 53 عنصراً محذوفاً) · الكومِتات المرفوعة `1936947` · `2b74043` · `7caf12b` · مراجعة `code-reviewer`: 0 Blocker · 1 Major · 5 Minor (أُصلحت الخمسة الصغرى — الـMajor نُقل إلى `TASK-090` بقرار المالك: «شريحة تالية مستقلة») · بناء 0 Errors · اختبارات 173/173 · ⏳ **بانتظار اختبار المالك اليدوي للعناصر الأربعة** (لم يُنفَّذ بعد) — التفصيل في الـLOG §13 |
| 2026-12-28 | `AWAITING_OWNER_APPROVAL` | `CLOSED` (`closed` · `DONE`) | EMP-008 | **إغلاق بعد نجاح اختبار المالك اليدوي للعناصر الأربعة — نصّه الحرفي (2026-12-28): «قمت بالاختبار اليدوي، كل شيء تمام»** · يشمل الإغلاق: المراحل 1→3 + حذف «الطرف الثالث» (`cmbThirdParty`/`colThirdParty` — الكومِت `4defda3`) + `txtInvoiceId` (`TASK-085` — الكومِت `6fee50a`) + إصلاح `_loadedInvoiceId` · الأدلة: بناء **0 Errors** (102 تحذيراً قائماً) · اختبارات **173/173** · الكومِتات المرفوعة: `1936947` · `2b74043` · `7caf12b` · `81e35ac` · `4defda3` · `6fee50a` (و`master @ 801d149` تحديث `planner.md` — ليس من G8) · **انفكّ حجز `TASK-090`** (المتبقّي `open` — بانتظار شات مستقل) · **ملاحظة:** G8 معتمدة على المحاكاة — الوضع الحقيقي بانتظار ترحيل المالك (`RULE-N216`) |
|  |  |  |  |  |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-28 | مراجعة الكود بعد التنفيذ | `EMP-006` — `code-reviewer` (قراءة فقط) | **0 Blocker · 1 Major · 5 Minor** — Security Pass `0/0/0` · أُصلحت الـ5 الصغرى · الـMajor (ازدواج الدوال المكرّرة — `RULE-N172`) نُقل إلى `TASK-090` بقرار المالك 2026-12-28 | تقرير المراجعة — ملخصه في الـLOG (§13) |
|  |  |  |  |  |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | تسجيل الطلب: بطاقة `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` + صف `TASK-089` في `docs/TASKS/INDEX.md` |
| الملفات المتغيرة | `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` (جديد) · `docs/TASKS/INDEX.md` (صف واحد مضاف) |
| ما تم التحقق منه (بالأمر/المخرج) | قراءة `INDEX.md` (آخر رقم مستخدم `TASK-088`) → `TASK-089` أول رقم حر · تأكيد وجود ملفات الشاشة: `Screens/CashDocuments/Forms/frmCashDocumentsMaster.{cs,Designer.cs,resx}` · تأكيد العقود: `Services/Interfaces/ICashDocumentsDesktopService.cs` · `Services/Direct/DirectCashDocumentsService.cs` · `Services/Mock/MockCashDocumentsDesktopService.cs` · `MockCashDocumentsData.cs` · مجلد `Controls/` القائم لبيتَي `ctrl*` (`RULE-N67`) |
| ما لم يُتحقق منه | أحجام وتفاصيل سطور `frmCashDocumentsMaster.cs` قبل التقسيم — تُقاس في المرحلة 0 · مسار العناصر الأربعة النهائي — يُثبَّت في بطاقة التوجيه |
| المخاطر / العوائق المفتوحة | تفاوض نطاق «بقية الشاشات» — مؤجَّل بقرار مالك · عدم تغيير السلوك المالي أثناء النقل — يُتحقق منه باختبار المالك للحالات الخمس + الاختبارات الآلية |
| رابط/مرجع تقرير QA (إن وُجد) | يُملأ عند المراجعة |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (تقرير التسليم) |

## 12. ملاحظات وروابط

- بطاقات ذات صلة: `TASK-084` (سندات العكس — أصل الشاشة العامة `frmCashDocumentsMaster`) · `TASK-086` (ربط الفاتورة وتعبئة المتبقي — T1/T2) · `TASK-087` (البيان التلقائي — `AutoNotesHelper`) · `TASK-088` (تقارير التفاصيل الجديدة).
- قواعد حاكمة: `RULE-N67` (`ctrl*` في DI) · `RULE-N145` (العناصر مُعلَنة في المصمّم) · `RULE-N156` (control لكل وكيل) · `RULE-N169`/`RULE-N172` (المكان الواحد) · `RULE-N184` (بوابة Pilot) · `RULE-N191` (Enter وترتيب العرض) · `RULE-N204` (صيغة الألوان `Convert.ToInt32`) · `RULE-N239` (شات مستقل Brief-First) · `RULE-N253` (رؤوس أقلام الخطة) · `RULE-N265` (الوكيل المنفِّذ يبني بنفسه).
- الكومِت المرجعي للتوقيت: `f8c614b` (حالة G8 قبل البدء).

## 13. سجل الجولات (LOG)

| الجولة | التاريخ | ما جرى | النتيجة / الدليل |
|---|---|---|---|
| 1 — المراحل 1→3 (التنفيذ) | 2026-12-28 | إكمال المراحل 1→3 دفعةً بعد دفعة: `ctrlExpenseEditor` (T5) · `ctrlCustomerReceiptEditor` (T1) · `ctrlSupplierPaymentEditor` (T2) · `ctrlReversalEditor` (T3/T4) · ثم **تنظيف الشل** `frmCashDocumentsMaster`: **3,758 → 2,080 سطراً** · المصمّم **1,957 → 1,125** · **53 عنصراً محذوفاً** | الكومِتات المرفوعة: `1936947` (2A — T1 + قاعدة غير مجرّدة للمصمّم) · `2b74043` (2B — T2) · `7caf12b` (2C+3 — T3/T4 + التنظيف + إصلاحات المراجعة) · البناء **0 Errors** · الاختبارات الآلية **173/173** |
| 2 — المراجعة المستقلة | 2026-12-28 | `EMP-006` — `code-reviewer` (قراءة فقط) | **0 Blocker · 1 Major · 5 Minor** · Security Pass **`0/0/0`** · أُصلحت الـ5 الصغرى · **الـMajor** (ازدواج الدوال المكرّرة — `RULE-N172`: `BindPaymentMethods`/`SelectPaymentMethod`/`GetSelectedPaymentMethod` 3 نسخ · `BindThirdPartyOptions`/`SetThirdPartySelection`/`TryGetSelectedId` 4 نسخ) ⇒ **نُقل إلى `TASK-090`** بقرار المالك 2026-12-28: «شريحة تالية مستقلة» |
| 3 — الحالة والتسليم | 2026-12-28 | تحديث الحالة إلى `awaiting-owner` (`AWAITING_OWNER_APPROVAL`) — `master @ 81e35ac` (مرفوع) | ⏳ **اختبار المالك اليدوي للعناصر الأربعة لم يُنفَّذ بعد** (مجدول للغد) · لا `closed`/`done` قبل اختبار المالك + اعتماد الرفع |
