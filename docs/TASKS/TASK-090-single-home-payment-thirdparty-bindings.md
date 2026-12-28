# TASK-090 — استخراج الدوال المكرّرة من عناصر `CashDocuments/Controls` إلى بيوتها الواحدة (`RULE-N172`)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-090` |
| العنوان | استخراج الدوال المكرّرة من عناصر `CashDocuments/Controls` إلى بيوتها الواحدة (`RULE-N172`) |
| الحالة الحالية | `CLOSED` (`closed`) — أُغلقت بقرار المالك 2026-12-28 (جولة الإغلاق في §9) |
| الحالة القديمة المقابلة | `closed` |
| الحالة السابقة | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) |
| الأولوية | عادية — إعادة هيكلة بلا تغيير سلوك (استخراج إلى بيوتها الواحدة) |
| الحساسية | عادي — إعادة هيكلة بلا تغيير سلوك · ملاحظة `RULE-N218`: `GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية) — تُحفظ القيم كما هي |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-004` (`ui-agent` / desktop-developer) — وكيل منفِّذ واحد للقائمة المغلقة كاملة (`RULE-N265`) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) — مراجعة مستقلة بعد التنفيذ |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-28 |
| آخر تحديث | 2026-12-28 |
| مسار المخرج | هذه البطاقة `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` + صف `TASK-090` في `docs/TASKS/INDEX.md` — والتنفيذ لاحقاً: بيوت الدوال المكرّرة في `Helpers/` + تحويل العناصر الأربعة للاستهلاك (انظر §2 و§4) |
| مسار التشغيل | **شات مستقل Brief-First** (`RULE-N239`) — Plan → تنفيذ → بناء 0 Errors → مراجعة مستقلة → اختبار المالك — **ولا يُنفَّذ قبل اختبار المالك لـ`TASK-089`** (اعتمادية محفوظة بقرار المالك) |

> **حالة الطلب:** **التنفيذ والمراجعة تمّا — بانتظار اختبار المالك اليدوي فقط** (`awaiting-owner` · `AWAITING_OWNER_APPROVAL`) — بناء **0 Errors** (102 تحذيراً قائماً — لا تحذير جديد من الملفات) · اختبارات **173/173** · مراجعة `code-reviewer`: **`PASS WITH NOTES` — 0 Blocker · 0 Major · 5 Minor** · **لا يوقف المرحلة التالية (تقارير G9) — `RULE-N269`** · التفصيل في §9–§12 · **الإغلاق (2026-12-28):** أُغلقت بقرار المالك ضمن إغلاق الشريحة الأخيرة والانتقال إلى اختبار الوضع الحقيقي من `G1` (`TASK-093`) — **لم تُسجَّل نتيجة بند-ببند للقائمة اليدوية** (لا ادّعاء نجاح يدوي — `RULE-N196`) · انظر §9.

## 1. الهدف / المشكلة

**المصدر:** البند الـ**Major** المتبقي من مراجعة `code-reviewer` لـ`TASK-089` (حكم: `0 Blocker · 1 Major · 5 Minor` — أُصلحت الخمسة الصغرى · الـ**Major** أُجّل بقرار المالك 2026-12-28: «شريحة تالية مستقلة»).

**المشكلة (التفصيل المقيس من تقرير المراجع):**
1. **`BindPaymentMethods` / `SelectPaymentMethod` / `GetSelectedPaymentMethod` — منسوخة 3 مرات:**
   - T1: `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlCustomerReceiptEditor.cs`
   - T2: `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlSupplierPaymentEditor.cs`
   - T3/T4: `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlReversalEditor.cs`
   - **و`GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية).**
2. **`BindThirdPartyOptions` / `SetThirdPartySelection` (و`TryGetSelectedId`) — 4 نسخ:**
   - في العناصر الثلاثة أعلاه + T5: `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlExpenseEditor.cs`

**التوجيه المقترح (يُثبَّت في بطاقة التوجيه عند البدء):**
- بيت `PaymentMethodOptions` في `SalesSystem/SalesSystem.Desktop/Helpers/DocumentTextHelper.cs` للدوال الثلاث الأولى (طريقة الدفع).
- بيت في `Helpers/` (مثلاً `DefaultSelectionHelper`) لرابط الطرف الثالث (`BindThirdPartyOptions` / `SetThirdPartySelection` / `TryGetSelectedId`).
- ثم **تحويل العناصر الأربعة للاستهلاك** — صفر نسخة محلية (`RULE-N169`…`RULE-N172`).

**لماذا الآن:** إغلاق البند الـMajor المتبقي من مراجعة `TASK-089` كشريحة مستقلة — بعد اختبار المالك لـ`TASK-089` (قرار المالك 2026-12-28 — §8).

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)

- المدخلات/المراجع (قراءة):
  - `AGENTS.md` — `RULE-N169`/`RULE-N170`/`RULE-N171`/`RULE-N172` (المكان الواحد · ابحث قبل أن تكتب · معيار التعديل الواحد · سقف التكرار) · `RULE-N112` (إعادة الاستخدام أولاً) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N265` (وكيل منفِّذ واحد يبني بنفسه) · `RULE-N266`/`RULE-N267` (القراءة الاقتصادية · إبلاغ الملاحظات) · `RULE-N239`…`RULE-N242` (شات مستقل Brief-First · Plan → Pilot → تعميم) · `RULE-N253` (رؤوس أقلام الخطة) · `RULE-N195`/`RULE-N196` (القياس والدليل).
  - `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` (المصدر — المراجعة §13) · `docs/TASKS/INDEX.md` · `docs/team/TASK-CARD-TEMPLATE.md` · `docs/team/DIRECTION-PROTOCOL.md`.
- **الملفات المرشَّحة للتنفيذ (قائمة مغلقة مبدئية — تُثبَّت في بطاقة التوجيه عند البدء):**
  - **العناصر الأربعة `ctrl*` (تُعدَّل — `.cs` فقط):**
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlCustomerReceiptEditor.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlSupplierPaymentEditor.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlReversalEditor.cs`
    - `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlExpenseEditor.cs`
  - **بيوت الدوال المكرّرة (تُعدَّل/تُضاف — حسب ما تثبّته بطاقة التوجيه):**
    - `SalesSystem/SalesSystem.Desktop/Helpers/DocumentTextHelper.cs` (بيت `PaymentMethodOptions` المقترح — طرق الدفع)
    - `SalesSystem/SalesSystem.Desktop/Helpers/DefaultSelectionHelper.cs` (بيت رابط الطرف الثالث المقترح — أو ملف Helper مستقل يُثبَّت في بطاقة التوجيه)
  - **توثيق:** `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` (تحديث الحالة — `EMP-008`).

> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ.

## 3. نطاق العمل

- **بند 1 — قياس الدوال المكرّرة بالأمر:** أسماء/مواضع النسخ المكرّرة في العناصر الأربعة (أرقام الأسطر تُقاس عند البدء — `RULE-N195`).
- **بند 2 — بيت `PaymentMethodOptions`:** استخراج `BindPaymentMethods` / `SelectPaymentMethod` / `GetSelectedPaymentMethod` إلى بيت واحد معلن في `Helpers/` (المقترح `DocumentTextHelper.cs`) — `RULE-N169`…`RULE-N172`.
- **بند 3 — بيت رابط الطرف الثالث (تصحَّح عند التنفيذ):** **`BindThirdPartyOptions` / `SetThirdPartySelection` صارا بلا موضوع** لأن الكومبو/العمود (`cmbThirdParty`/`colThirdParty`) أُزيلا في الكومِت `4defda3` (قياس: صفر نسخة متبقية) ⇒ لا بيت لهما · و**`TryGetSelectedId`** (كان 4 نسخ) أُخرج إلى بيت مستقل **`SalesSystem/SalesSystem.Desktop/Helpers/ComboBoxSelectionHelper.cs`** (ملف جديد — وليس `DefaultSelectionHelper.cs`) · `GetThirdPartyOptionsAsync` في العقود لم يُمَس.
- **بند 4 — تحويل العناصر الأربعة للاستهلاك:** حذف النسخ المحلية من `ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor` واستهلاك البيوت — **بلا تغيير سلوك** (القيم المحفوظة عبر `BuildSaveRequest.PaymentMethod` كما هي).
- **بند 5 — التحقق:** بناء `0 Errors` + الاختبارات الآلية (173/173 حسب ما ورد في `TASK-089`) + مراجعة مستقلة `code-reviewer` + قائمة اختبار يدوي عربية للعناصر الأربعة (`RULE-N116`).
- **بند 6 — الإغلاق:** تقرير تسليم (الملفات · السطور · `TASK-090` · ⚠️ · «قراءات: N · بحث: M · بناء: K») + تحديث الحالة = `EMP-008` بعد إبلاغ EMP-001/المالك · `commit` مستقل بعد موافقة المالك (`RULE-N232`/`RULE-N233`/`RULE-N244`).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. **السلوك المالي لا يتغير.**

## 4. مخرج العمل المطلوب (المسار)

- **المرحلة الأولى (هذه البطاقة — منجزة):** `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` + صف `TASK-090` في `docs/TASKS/INDEX.md`.
- **المرحلة الثانية (عند البدء — شات مستقل Brief-First):** بطاقة التوجيه (`RULE-N228`) + رؤوس أقلام الخطة (`RULE-N253`) ← قياس النسخ ← بيوت `Helpers/` ← تحويل العناصر الأربعة للاستهلاك ← بناء `0 Errors` + اختبارات 173/173 ← مراجعة مستقلة ← اختبار المالك.
- **الملفات المرافقة المتوقّعة:** تعديلات `.cs` في العناصر الأربعة + ملف/ملفات Helper البيوت.

## 5. خارج النطاق صراحةً (ممنوع)

- **`frmCashDocumentsMaster`** (الشل) · `ICashDocumentEditor` · `CashDocumentEditorBase` — لا تُلمس في هذه المهمة (إلا بضرورة عقد معلنة وموافقة مالك صريحة).
- **مصمّمات العناصر (`*.Designer.cs`) وسلوك الواجهة** — لا تغيير سلوك ولا تخطيط.
- **`SalesSystem.Business/**` · `SalesSystem.DataAccess/**` · `SalesSystem.Models/**` · `SalesSystem.DTO/**` · `SalesSystem.DataAccess/Migrations/**`** (`RULE-N216`/`RULE-N198`).
- **المكبدات (`Services/Mock/**` · `MockCashDocumentsData.cs`)** — لا تُعدَّل افتراضياً (`RULE-N231`).
- **بقية شاشات النظام** (`Screens/**` غير `CashDocuments/Controls`).
- **التنفيذ قبل اختبار المالك لـ`TASK-089`** (اعتمادية محفوظة بقرار المالك).
- تشغيل/فتح WinForms (`RULE-N117`) · `git add/commit/push` بلا موافقة مالك مكتوبة (`RULE-N232`/`RULE-N244`).
- تعديل `AGENTS.md` أو `.opencode/**` أو `docs/**` خارج `docs/TASKS/**` و`docs/reports/**`.
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق

- [x] صف `TASK-090` مسجَّل في `docs/TASKS/INDEX.md` بعد `TASK-089` بالسكيمة القائمة (`open` → `awaiting-owner`) بلا مسّ أي صف آخر.
- [x] البطاقة تستوفي حقول `docs/team/TASK-CARD-TEMPLATE.md` (الهدف · المدخلات المغلقة · النطاق · المخرج · خارج النطاق · معايير القبول · المراجعة والموافقة · القرار الحرفي · سجل الحالة).
- [x] بيت واحد معلن لدوال طرق الدفع: `BindPaymentMethods(ComboBox)` · `SelectPaymentMethod(ComboBox, byte)` · `GetSelectedPaymentMethod(ComboBox)` في `SalesSystem/SalesSystem.Desktop/Helpers/DocumentTextHelper.cs` — منقولة حرفياً من 3 نسخ متطابقة 100%.
- [x] بيت واحد لدوال رابط الطرف الثالث (بعد التصحيح): `BindThirdPartyOptions`/`SetThirdPartySelection` بلا موضوع (أُزيل الكومبو/العمود في `4defda3` — صفر نسخة متبقية) · و`TryGetSelectedId` في `SalesSystem/SalesSystem.Desktop/Helpers/ComboBoxSelectionHelper.cs` (جديد — من 4 نسخ) · `GetThirdPartyOptionsAsync` في العقود لم يُمَس.
- [x] العناصر الأربعة (`ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor`) استهلكت البيوت وحُذفت نسخها المحلية — `grep` التعريفات المحلية في `Screens/CashDocuments/**` = **0** (`RULE-N172`).
- [ ] لا تغيير سلوك: `BuildSaveRequest.PaymentMethod`/`CashBoxId` بنفس التعبيرات والقيم الافتراضية `1` — **مُتحقَّق بالمراجعة والاختبارات الآلية (173/173)** · ⏳ **اختبار المالك اليدوي للعناصر الأربعة معلَّق** (قائمة عربية أعدّها الوكيل المنفِّذ).
- [x] بناء `0 Errors` من الوكيل المنفِّذ (`RULE-N265`: 102 تحذيراً قائماً — لا تحذير جديد من الملفات) + الاختبارات الآلية **173/173** + مراجعة مستقلة `code-reviewer` (`PASS WITH NOTES` — 0B/0M/5m) + قائمة اختبار يدوي عربية (`RULE-N116`) + القياس المُبلَّغ: بناء `0` · اختبارات `173/173` (أعداد «قراءات/بحث» من تقرير الوكيل المنفِّذ لم تُنقل في المعطيات).
- [x] لم تُلمس أي ملفات خارج القائمة المغلقة (§2) — 6 ملفات (العناصر الأربعة + `DocumentTextHelper.cs` + `ComboBoxSelectionHelper.cs` الجديد) · ملاحظة: `CashDocumentEditorBase.resx` غير المتعقَّب **خارج النطاق ويُعزل عن الكومِت**.
- [x] لم يُشغَّل التطبيق ولا ترحيلات ولا `commit`/`push` من الوكيل المنفِّذ (الرفع التلقائي للمدير بموجب `RULE-N269`).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` (قراءة فقط) بعد التنفيذ — لأن العيب مصدره مراجعة سابقة، والتحقق يقيس `grep` = 0 نسخة محلية (`RULE-N172`) |
| هل المهمة حساسة؟ | عادي — إعادة هيكلة بلا تغيير سلوك · تُراقب `RULE-N218` لأن `GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار المالك اليدوي للعناصر الأربعة (قبل البدء لـ`TASK-089` وبعد الترحيل) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اختبار المالك اليدوي + موافقته النهائية |
| هل يُسمح بأمر shell؟ | نعم عند التنفيذ — `dotnet build`/`dotnet test` فقط للوكيل المنفِّذ المخوَّل (`RULE-N265`) |
| هل يُسمح بـcommit/push؟ | لا من الوكيل المنفِّذ · **المدير يرفع تلقائياً بموجب `RULE-N269`** (قرار المالك 2026-12-28 — §8): `git add` لمسارات المهمة فقط ← `commit` واحد مستقل (`RULE-N233`) ← `push origin master` · ممنوع `git add -A`/`--force` |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي):** «شريحة تالية مستقلة»
> **نطاق القرار:** تأجيل البند الـMajor المتبقي من مراجعة `code-reviewer` لـ`TASK-089` (ازدواج الدوال المكرّرة في عناصر `CashDocuments/Controls` — `RULE-N172`) إلى شريحة تالية مستقلة (`TASK-090`) — **ولا تُنفَّذ قبل اختبار المالك لـ`TASK-089`** (قرار مالك محفوظ).
> **سجّله:** EMP-008 (من رسالة EMP-001 الناقلة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي):** «نفّذ المرحلة 3 — TASK-090»
> **نطاق القرار:** بدء تنفيذ `TASK-090` (المرحلة 3 — نقل الدوال المكرّرة إلى بيوتها الواحدة) بعد انفكاك الاعتمادية باختبار المالك لـ`TASK-089` (نصّه: «قمت بالاختبار اليدوي، كل شيء تمام» — 2026-12-28).
> **سياسة الرفع (قرار المالك 2026-12-28 — `RULE-N269`):** التنفيذ التلقائي بلا توقّف لسؤال روتيني — **الرفع التلقائي**: `git add` لمسارات المهمة فقط ← `commit` واحد مستقل قابل للتراجع (`RULE-N233`) ← `push origin master` بلا انتظار سؤال «هل انتهينا؟ هل نرفع الآن؟» · ولا يُسأل المالك إلا في **الحسّاس جداً** (أمان/مصادقة/أسرار · تغيير سلوك أو قيم مالية/مخزنية · هيكل القاعدة والترحيلات · الحذف/العمليات المدمّرة · توسيع النطاق · غموض جوهري) · والاختبار اليدوي والاعتماد النهائي يبقيان على المالك.
> **سجّله:** EMP-008 (من رسالة EMP-001 الناقلة)

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-28 | — | `OPEN` | EMP-008 | إنشاء البطاقة (بقرار المالك 2026-12-28 — §8) + صف `TASK-090` في `docs/TASKS/INDEX.md` |
| 2026-12-28 | `OPEN` | `AWAITING_OWNER_APPROVAL` | EMP-008 | **اكتمال التنفيذ والمراجعة المستقلة — بانتظار اختبار المالك اليدوي فقط** · 6 ملفات: `Helpers/DocumentTextHelper.cs` (طرق الدفع الثلاث) + `Helpers/ComboBoxSelectionHelper.cs` (جديد — `TryGetSelectedId`) + العناصر الأربعة (`ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor`) · صفر تغيير سلوك (`BuildSaveRequest.PaymentMethod`/`CashBoxId` بنفس التعبيرات والقيم الافتراضية `1`) · البناء **0 Errors** (102 تحذيراً قائماً — لا تحذير جديد من الملفات) · اختبارات **173/173** · `grep` التعريفات المحلية في `CashDocuments/**` = **0** · مراجعة `code-reviewer`: **`PASS WITH NOTES` — 0 Blocker · 0 Major · 5 Minor** (أُصلح #1 و#2 · #3 مؤجَّل `RULE-N231` · #4 خارج النطاق يُعزل عن الكومِت · #5 مقبول) · **تصحيح:** بند رابط الطرف الثالث بلا موضوع (`4defda3` — صفر نسخة متبقية) · **لا يوقف G9 — `RULE-N269`** · التفصيل في §10–§12 |
| 2026-12-28 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | `CLOSED` (`closed`) | EMP-008 (بقرار المالك — نقله EMP-001) | **إغلاق الشريحة الأخيرة والانتقال إلى اختبار الوضع الحقيقي من `G1`** — **نص قرار المالك الحرفي (2026-12-28):** «تمام الآن أنا أبغى … نغلق الشريحة الأخيرة ونغيرها للوضع الحقيقي بدل ما أضع الموك أب داتا. فنقوم بنصلح، نخليك هذا نغلق كل التفاصيل هذه، نبدأ من الاختبار من جديد يعني من الشريحة الأولى بس يعني على الوضع الحقيقي. نفتح شاشة محادثة جديدة» (وسبق أن قال: «الاختبار اليدوي اللي فوق مقبض جاهز») · **السبب:** إغلاق الشريحة الأخيرة وفتح دورة اختبار الوضع الحقيقي `TASK-093` (`UseMockData = false` · قاعدة `SalesSystem_V1_Test`) من `G1` · **الأدلة:** بناء **0 Errors** (102 تحذيراً قائماً — لا تحذير جديد من الملفات) · اختبارات **173/173** · مراجعة `code-reviewer`: `PASS WITH NOTES` — 0B/0M/5m · **ملاحظة صريحة:** لم تُسجَّل نتيجة بند-ببند للقائمة اليدوية — لا ادّعاء نجاح يدوي (`RULE-N196`) · البطاقة الجديدة: `docs/TASKS/TASK-093-real-mode-verification-cycle.md` |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-28 | مراجعة الكود بعد التنفيذ | `EMP-006` — `code-reviewer` (قراءة فقط) | **`PASS WITH NOTES` — 0 Blocker · 0 Major · 5 Minor** · Security Pass غير مطلوب (لا مسّ مصادقة/أسرار/حذف) | **Minor #1** ترويسة `DocumentTextHelper` (تعارض توثيقي) — **أُصلحت** · **#2** سطر فارغ زائد نهاية `ctrlExpenseEditor.cs` — **أُصلح** · **#3** `MockCustomerReceiptDesktopService.PaymentMethodNameOf` (خريطة أسماء رابعة، افتراضيها «نقدي» بدل «غير معروف») — **مؤجَّل** خارج النطاق (`RULE-N231`) · **#4** `CashDocumentEditorBase.resx` غير المتعقَّب — خارج النطاق (يُعزل عن الكومِت) · **#5** لا تغطية آلية لدوال Desktop (مشروع الاختبار لا يشير إلى `Desktop`) — **مقبول لشريحة نقل** |
| 2026-12-28 | اختبار المالك اليدوي | المالك | ⏳ **لم يُنفَّذ بعد — بانتظار** | قائمة يدوية عربية أعدّها الوكيل المنفِّذ: فتح مستند جديد/تعديل في سند القبض/الصرف/العاكس/المصروف · تغيير طريقة الدفع/الصندوق والحفظ · إفراغ القائمة ⇒ افتراضي `1` · **لا يوقف G9 (`RULE-N269`)** |
| 2026-12-28 | اختبار المالك اليدوي | المالك | ⏳ **لم يُنفَّذ بعد — بانتظار** | قائمة يدوية عربية أعدّها الوكيل المنفِّذ: فتح مستند جديد/تعديل في سند القبض/الصرف/العاكس/المصروف · تغيير طريقة الدفع/الصندوق والحفظ · إفراغ القائمة ⇒ افتراضي `1` · **لا يوقف G9 (`RULE-N269`)** |
| 2026-12-28 | إغلاق الشريحة بقرار المالك | المالك (نقل EMP-001 · سجّل EMP-008) | **`closed`** — إغلاق الشريحة الأخيرة والانتقال إلى اختبار الوضع الحقيقي من `G1` | **لم تُسجَّل نتيجة بند-ببند للقائمة اليدوية** — لا ادّعاء نجاح يدوي (`RULE-N196`) · النص الحرفي في §9 · الدورة الجديدة: `TASK-093` |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | **(أ)** تسجيل الطلب: بطاقة `TASK-090` + صف `TASK-090` في `docs/TASKS/INDEX.md` · **(ب) التنفيذ (`ui-agent` — 6 ملفات):** استخراج الدوال المكرّرة إلى بيوتها الواحدة (`RULE-N169`…`RULE-N172`): `BindPaymentMethods(ComboBox)` · `SelectPaymentMethod(ComboBox, byte)` · `GetSelectedPaymentMethod(ComboBox)` (3 نسخ متطابقة 100%) ← `Helpers/DocumentTextHelper.cs` · `TryGetSelectedId(ComboBox)` (4 نسخ) ← `Helpers/ComboBoxSelectionHelper.cs` (جديد) · العناصر الأربعة استهلكت البيوت وحُذفت نسخها المحلية · **صفر تغيير سلوك** (`BuildSaveRequest.PaymentMethod`/`CashBoxId` بنفس التعبيرات والقيم الافتراضية `1`) · **(ج)** مراجعة مستقلة `code-reviewer`: `PASS WITH NOTES` (0B/0M/5m) |
| الملفات المتغيرة | **تنفيذ (6):** `SalesSystem/SalesSystem.Desktop/Helpers/DocumentTextHelper.cs` · `SalesSystem/SalesSystem.Desktop/Helpers/ComboBoxSelectionHelper.cs` (جديد) · `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/ctrlCustomerReceiptEditor.cs` · `.../ctrlSupplierPaymentEditor.cs` · `.../ctrlReversalEditor.cs` · `.../ctrlExpenseEditor.cs` · **توثيق:** هذه البطاقة · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` |
| ما تم التحقق منه (بالأمر/المخرج) | بناء **0 Errors** (102 تحذيراً قائماً — لا تحذير جديد من الملفات) · اختبارات آلية **173/173** · `grep` التعريفات المحلية في `CashDocuments/**` = **0** · `BuildSaveRequest.PaymentMethod`/`CashBoxId` بنفس التعبيرات والقيم الافتراضية `1` · `GetThirdPartyOptionsAsync` في العقود لم يُمَس · قياس إزالة الطرف الثالث في `4defda3` (صفر نسخة متبقية) · مراجعة `code-reviewer` `PASS WITH NOTES` (0B/0M/5m) — ملخصها في §10 |
| ما لم يُتحقق منه | **اختبار المالك اليدوي** (معلَّق — قائمة عربية جاهزة) · أعداد «قراءات/بحث» من تقرير الوكيل المنفِّذ لم تُنقل في المعطيات (بناء = `0` مُثبت) |
| المخاطر / العوائق المفتوحة | #3 خريطة أسماء طرق دفع رابعة في `MockCustomerReceiptDesktopService.PaymentMethodNameOf` (مؤجَّل — `RULE-N231`) · #4 `CashDocumentEditorBase.resx` غير المتعقَّب (خارج النطاق — يُعزل عن الكومِت) · #5 لا تغطية آلية لطبقة Desktop (مقبول لشريحة نقل) · `GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية) — التطابق مُتحقَّق بالمراجعة والاختبارات الآلية واليدوي معلَّق |
| الكومِت | **لم يُنشأ بعد** — المدير يرفع تلقائياً (`RULE-N269`) بـ**commit واحد مستقل** (`RULE-N233`) · يُسجَّل رقمه هنا عند الرفع (وليس قبل ذلك) |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة `EMP-006` — `code-reviewer`: **`PASS WITH NOTES` — 0 Blocker · 0 Major · 5 Minor** (ملخصها في §10) |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (تقرير التسليم) |

## 12. ملاحظات وروابط

- بطاقات ذات صلة: `TASK-089` (المصدر — مراجعة `code-reviewer`: 0 Blocker · 1 Major · 5 Minor) · `TASK-084` (سندات العكس — أصل الشاشة العامة `frmCashDocumentsMaster`).
- قواعد حاكمة: `RULE-N169`/`RULE-N170`/`RULE-N171`/`RULE-N172` (المكان الواحد · ابحث قبل أن تكتب · معيار التعديل الواحد · سقف التكرار) · `RULE-N112` (إعادة الاستخدام أولاً) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N265` (الوكيل المنفِّذ يبني بنفسه) · `RULE-N239`…`RULE-N242` (شات مستقل Brief-First · Plan → Pilot → تعميم) · `RULE-N253` (رؤوس أقلام الخطة).
- الحجم المقترح: **M** · الحساسية: **عادي** (إعادة هيكلة بلا تغيير سلوك) · الاعتمادية: `TASK-089` (**انفكّت** 2026-12-28).
- **ملاحظات متابعة (من المراجعة المستقلة — لم تُعالج في هذه الشريحة):**
  - **#3 — خريطة أسماء طرق الدفع الرابعة:** `MockCustomerReceiptDesktopService.PaymentMethodNameOf` — خريطة أسماء رابعة لطرق الدفع افتراضيها «نقدي» بدل «غير معروف» — **مؤجَّلة** (المكبدات خارج النطاق — `RULE-N231`) · تُعالَج في شريحة Mock مستقلة عند أول مساس بها.
  - **#5 — لا تغطية آلية لدوال Desktop:** مشروع الاختبار (`SalesSystem.Tests`) لا يشير إلى `SalesSystem.Desktop` — **مقبول** لشريحة نقل صفر تغيير سلوك · تُعاد مراجعة التغطية عند إضافة اختبارات لطبقة Desktop.
  - **#4 — `CashDocumentEditorBase.resx` غير المتعقَّب:** خارج النطاق — يُعزل عن كومِت هذه المهمة عند الرفع (لا يُضاف إلى `git add`).
- **تصحيح نطاق موثَّق:** بند «بيت رابط الطرف الثالث» (`BindThirdPartyOptions`/`SetThirdPartySelection`) **صار بلا موضوع** بعد إزالة الكومبو/العمود (`4defda3` — صفر نسخة متبقية) ⇒ صحَّح وصف البطاقة في جولة 2026-12-28 ولا يُطلب له بيت · و`TryGetSelectedId` أُخرج إلى `Helpers/ComboBoxSelectionHelper.cs` (وليس `DefaultSelectionHelper.cs`).
