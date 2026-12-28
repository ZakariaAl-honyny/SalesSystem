# TASK-090 — استخراج الدوال المكرّرة من عناصر `CashDocuments/Controls` إلى بيوتها الواحدة (`RULE-N172`)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-090` |
| العنوان | استخراج الدوال المكرّرة من عناصر `CashDocuments/Controls` إلى بيوتها الواحدة (`RULE-N172`) |
| الحالة الحالية | `OPEN` |
| الحالة القديمة المقابلة | `open` |
| الحالة السابقة | — |
| الأولوية | عادية — إعادة هيكلة بلا تغيير سلوك (استخراج إلى بيوتها الواحدة) |
| الحساسية | عادي — إعادة هيكلة بلا تغيير سلوك · ملاحظة `RULE-N218`: `GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية) — تُحفظ القيم كما هي |
| الموظف الأساسي | يُثبَّت عند التفويض — `EMP-004` (`ui-agent` / desktop-developer) — وكيل منفِّذ واحد للقائمة المغلقة كاملة (`RULE-N265`) |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) — مراجعة مستقلة بعد التنفيذ |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-28 |
| آخر تحديث | 2026-12-28 |
| مسار المخرج | هذه البطاقة `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` + صف `TASK-090` في `docs/TASKS/INDEX.md` — والتنفيذ لاحقاً: بيوت الدوال المكرّرة في `Helpers/` + تحويل العناصر الأربعة للاستهلاك (انظر §2 و§4) |
| مسار التشغيل | **شات مستقل Brief-First** (`RULE-N239`) — Plan → تنفيذ → بناء 0 Errors → مراجعة مستقلة → اختبار المالك — **ولا يُنفَّذ قبل اختبار المالك لـ`TASK-089`** (اعتمادية محفوظة بقرار المالك) |

> **حالة الطلب:** **مسجَّل فقط** (`OPEN`) — لا كود ولا تعديل قبل بطاقة التوجيه (`RULE-N228`) والاعتماد الإجرائي من EMP-001 وتفويض موظف أساسي واحد — **وبعد اختبار المالك لـ`TASK-089`**.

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
- **بند 3 — بيت رابط الطرف الثالث:** استخراج `BindThirdPartyOptions` / `SetThirdPartySelection` / `TryGetSelectedId` إلى بيت واحد معلن في `Helpers/` (المقترح `DefaultSelectionHelper.cs` أو ملف Helper مستقل).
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

- [ ] صف `TASK-090` مسجَّل في `docs/TASKS/INDEX.md` بعد `TASK-089` بالسكيمة القائمة (`open`) بلا مسّ أي صف آخر.
- [ ] البطاقة تستوفي حقول `docs/team/TASK-CARD-TEMPLATE.md` (الهدف · المدخلات المغلقة · النطاق · المخرج · خارج النطاق · معايير القبول · المراجعة والموافقة · القرار الحرفي · سجل الحالة).
- [ ] بيت واحد معلن لدوال طرق الدفع (`BindPaymentMethods` / `SelectPaymentMethod` / `GetSelectedPaymentMethod` — المقترح `PaymentMethodOptions` في `Helpers/DocumentTextHelper.cs`).
- [ ] بيت واحد معلن لدوال رابط الطرف الثالث (`BindThirdPartyOptions` / `SetThirdPartySelection` / `TryGetSelectedId` — في `Helpers/`).
- [ ] العناصر الأربعة (`ctrlCustomerReceiptEditor` · `ctrlSupplierPaymentEditor` · `ctrlReversalEditor` · `ctrlExpenseEditor`) تستهلك البيوت — `grep` على أسماء الدوال في `Screens/CashDocuments/**` = مواضع استهلاك فقط (صفر جسم دالة محلي — `RULE-N172`).
- [ ] لا تغيير سلوك: `BuildSaveRequest.PaymentMethod` والقيم المختارة كما هي · اختبار المالك اليدوي للعناصر الأربعة بعد `TASK-089` وإعادة اختبارها بعد الترحيل.
- [ ] بناء `0 Errors` من الوكيل المنفِّذ (`RULE-N265`) + الاختبارات الآلية **173/173** + مراجعة مستقلة `code-reviewer` + قائمة اختبار يدوي عربية (`RULE-N116`) + سطر القياس «قراءات: N · بحث: M · بناء: K» (`RULE-N266`).
- [ ] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب).

## 7. المراجعة والموافقة

| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — `code-reviewer` (قراءة فقط) بعد التنفيذ — لأن العيب مصدره مراجعة سابقة، والتحقق يقيس `grep` = 0 نسخة محلية (`RULE-N172`) |
| هل المهمة حساسة؟ | عادي — إعادة هيكلة بلا تغيير سلوك · تُراقب `RULE-N218` لأن `GetSelectedPaymentMethod` يغذّي `BuildSaveRequest.PaymentMethod` (بيانات مالية) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار المالك اليدوي للعناصر الأربعة (قبل البدء لـ`TASK-089` وبعد الترحيل) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اختبار المالك اليدوي + موافقته النهائية |
| هل يُسمح بأمر shell؟ | نعم عند التنفيذ — `dotnet build`/`dotnet test` فقط للوكيل المنفِّذ المخوَّل (`RULE-N265`) |
| هل يُسمح بـcommit/push؟ | لا — لا `commit` ولا `push` بلا سؤال المالك وموافقته (`RULE-N232`/`RULE-N244`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)

> **التاريخ:** 2026-12-28
> **نص قرار المالك (اقتباس حرفي):** «شريحة تالية مستقلة»
> **نطاق القرار:** تأجيل البند الـMajor المتبقي من مراجعة `code-reviewer` لـ`TASK-089` (ازدواج الدوال المكرّرة في عناصر `CashDocuments/Controls` — `RULE-N172`) إلى شريحة تالية مستقلة (`TASK-090`) — **ولا تُنفَّذ قبل اختبار المالك لـ`TASK-089`** (قرار مالك محفوظ).
> **سجّله:** EMP-008 (من رسالة EMP-001 الناقلة)

## 9. سجل الحالة والتغييرات

| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-28 | — | `OPEN` | EMP-008 | إنشاء البطاقة (بقرار المالك 2026-12-28 — §8) + صف `TASK-090` في `docs/TASKS/INDEX.md` |
|  |  |  |  |  |

## 10. سجل المراجعة والاعتماد

| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
|  |  |  |  |  |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)

| البند | المحتوى |
|---|---|
| ما أُنجز | تسجيل الطلب: بطاقة `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` + صف `TASK-090` في `docs/TASKS/INDEX.md` + تحديث حالة `TASK-089` إلى `awaiting-owner` |
| الملفات المتغيرة | `docs/TASKS/TASK-090-single-home-payment-thirdparty-bindings.md` (جديد) · `docs/TASKS/TASK-089-split-cash-documents-to-usercontrols.md` (إضافة الـLOG §13 + الحالة) · `docs/TASKS/INDEX.md` (صف `TASK-090` مضاف + صف `TASK-089` محدَّث) |
| ما تم التحقق منه (بالأمر/المخرج) | قراءة `INDEX.md` (آخر رقم مستخدم `TASK-089`) → `TASK-090` أول رقم حر · تأكيد وجود الملفات المقيسة: العناصر الأربعة تحت `SalesSystem/SalesSystem.Desktop/Screens/CashDocuments/Controls/` (`ctrlCustomerReceiptEditor.cs` · `ctrlSupplierPaymentEditor.cs` · `ctrlReversalEditor.cs` · `ctrlExpenseEditor.cs`) · `Helpers/DocumentTextHelper.cs` · `Helpers/DefaultSelectionHelper.cs` |
| ما لم يُتحقق منه | أرقام أسطر النسخ المكرّرة داخل العناصر الأربعة (تُقاس عند البدء — `RULE-N195`) · البيت النهائي المختار لدوال الطرف الثالث — يُثبَّت في بطاقة التوجيه |
| المخاطر / العوائق المفتوحة | الاعتمادية: لا تنفيذ قبل اختبار المالك لـ`TASK-089` · عدم تغيير السلوك المالي (`BuildSaveRequest.PaymentMethod`) — يُتحقق منه بالاختبار اليدوي + الاختبارات الآلية |
| رابط/مرجع تقرير QA (إن وُجد) | يُملأ عند المراجعة |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (تقرير التسليم) |

## 12. ملاحظات وروابط

- بطاقات ذات صلة: `TASK-089` (المصدر — مراجعة `code-reviewer`: 0 Blocker · 1 Major · 5 Minor) · `TASK-084` (سندات العكس — أصل الشاشة العامة `frmCashDocumentsMaster`).
- قواعد حاكمة: `RULE-N169`/`RULE-N170`/`RULE-N171`/`RULE-N172` (المكان الواحد · ابحث قبل أن تكتب · معيار التعديل الواحد · سقف التكرار) · `RULE-N112` (إعادة الاستخدام أولاً) · `RULE-N231` (المكبدات لا تُعدَّل افتراضياً) · `RULE-N218` (الخطر يعلو على الحجم) · `RULE-N265` (الوكيل المنفِّذ يبني بنفسه) · `RULE-N239`…`RULE-N242` (شات مستقل Brief-First · Plan → Pilot → تعميم) · `RULE-N253` (رؤوس أقلام الخطة).
- الحجم المقترح: **M** · الحساسية: **عادي** (إعادة هيكلة بلا تغيير سلوك) · الاعتمادية: `TASK-089`.
