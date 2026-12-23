# TASK-069 — أنواع الدفع الثلاثة (نقدي/آجل/مختلط) وتفاعل الشاشات مع اختيار العميل

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-069` |
| العنوان | أنواع الدفع الثلاثة (نقدي/آجل/مختلط) وتفاعل الشاشات مع اختيار العميل |
| الحجم | `L` — خمس شاشات (+ مصمّماتها) + مساعد مشترك + تحقق Mock محتمل (أكثر من 8 ملفات) وفق `docs/TASKS/README.md` §2.1 |
| الطبقة | **UI/Mock/Desktop + تقارير كشف الحساب** — بلا تعديل Backend/Business/Models/DTO/DataAccess/Migrations إلا بموافقة مالك منفصلة مكتوبة (`RULE-N230` · `RULE-N177`/`RULE-N231`) |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — ✅ التسليم مرفوع · مراجعة مستقلة «مقبول مع ملاحظات» (0 Blocker · 0 Major · 6 Minor) · البناء 0 Errors / 65 Warning(s) · ⏳ بانتظار اختبار/اعتماد المالك وموافقة الرفع (`RULE-N232`) — الحالة القانونية في `INDEX.md`: `awaiting-owner` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | حسّاسة — تلامس مسار المدفوعات/الآجل (نوع دفع الفاتورة والمبلغ المدفوع وأثر الحساب) — لا تغيير هيكل ولا ترحيل |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) للشاشات والمساعد المشترك (يُثبَّت عند التفويض؛ لا أكثر من موظف أساسي واحد — `RULE-N158`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم (مهمة حسّاسة) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | الشاشات والمساعد المشترك (§2) + تقرير تسليم في المحادثة لـEMP-001 يُسجَّل في `§11` و`docs/TASKS/INDEX.md` عبر EMP-008 |

## 1. الهدف / المشكلة
اعتماد **ثلاثة أنواع دفع مستقلة** في شاشات البيع والشراء ونقطة البيع:
- **نقدي** — دفع كامل المبلغ الآن.
- **آجل** — بدون دفع الآن، كامل المبلغ على حساب العميل/المورد.
- **مختلط** — جزء نقدي الآن والباقي على الحساب.

وإلغاء أي دمج سابق بين «آجل» و«مختلط»، مع تفاعل الشاشات مع اختيار العميل (فتح المنتقي عند غياب عميل حقيقي للآجل/المختلط، واستبعاد العميل النقدي من المنتقي)، وتوحيد عرض/تسمية الأنواع في كشف الحساب والطباعة. **بلا أي تعديل على الباك-إند** (استهلاك العقود المكتبية القائمة فقط).

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.8 · §2.12 · §2.18 · §2.21 · §2.22 · §2.27 · §2.30 · §2.34 · §2.35 · §2.36 · §2.45 (`RULE-N228`…`RULE-N233`)
  - `docs/team/DIRECTION-PROTOCOL.md`
  - `docs/TASKS/TASK-060-fix-sales-purchase-return-screens.md` · `docs/TASKS/TASK-064-document-sequence-screens.md` · `docs/TASKS/TASK-066-remaining-defects-desktop.md` · `docs/TASKS/TASK-068-import-products-excel-fix.md` (سياق وسوابق)
  - العقود المكتبية القائمة (قراءة فقط — بلا تعديل): `ISalesInvoiceDesktopService` · `IPurchaseInvoiceDesktopService` · `ICustomerDesktopService` · `IDocumentSequenceDesktopService`/ما يوفّر Peek لرقم الفاتورة · DTOs ذات الصلة (`PaymentType` · `PaymentTypeDisplay` · `SalesInvoiceDto` · `PurchaseInvoiceDto`)
- **الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة — تُثبَّت/تُغلق عند التفويض قبل أول تعديل):**
  - `SalesSystem/SalesSystem.Desktop/Screens/Sales/Forms/frmAddUpdateSalesInvoice.cs` (+`.Designer.cs`/`.resx` إن لزم)
  - `SalesSystem/SalesSystem.Desktop/Screens/POS/Forms/frmPOS.cs` (+`.Designer.cs`/`.resx` إن لزم)
  - `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` (+`.Designer.cs`/`.resx` إن لزم)
  - `SalesSystem/SalesSystem.Desktop/Screens/Customers/Forms/frmCustomerSelection.cs` (+`.Designer.cs`/`.resx` إن لزم)
  - `SalesSystem/SalesSystem.Desktop/Screens/Customers/Forms/frmCustomerStatement.cs` (+`.Designer.cs`/`.resx` إن لزم)
  - مساعد مشترك **جديد** لسلوك نوع الدفع واختيار العميل في البيت الواحد: `SalesSystem/SalesSystem.Desktop/Helpers/` (الاسم النهائي للملف يُختار عند التنفيذ والمكان `Helpers/` واحد — `RULE-N169`…`RULE-N172`)
  - **Mock validation إن لزم فقط** (وبموافقة المالك المذكورة في البطاقة — `RULE-N231`): `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSalesInvoiceDesktopService.cs` · `SalesSystem/SalesSystem.Desktop/Services/Mock/MockPurchaseInvoiceDesktopService.cs`

> أي ملف خارج هذه القائمة **ممنوع**. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§9) قبل التنفيذ (`RULE-N230`).

## 3. نطاق العمل
- **الأنواع الثلاثة مستقلة:** نقدي (دفع كامل) · آجل (بدون دفع الآن، كامل المبلغ على الحساب) · مختلط (جزء نقدي الآن والباقي على الحساب) — وإلغاء أي دمج سابق بين آجل ومختلط.
- **التفاعل مع اختيار العميل (البيع وPOS):** عند اختيار «آجل» أو «مختلط» بدون عميل حقيقي تُفتح `frmCustomerSelection` تلقائياً؛ والإلغاء يعيد النوع السابق/نقدي. وفي `frmCustomerSelection` يُستبعد العميل النقدي عند اختيار عميل للآجل/المختلط.
- **قواعد المبالغ (البيع/POS/الشراء):** عند اختيار «آجل» وإدخال مبلغ جزئي يتحول إلى «مختلط» مع تنبيه وشرح؛ وإدخال كامل المبلغ يحوّل النوع إلى «نقدي» مع تنبيه. شاشة الشراء تطبّق نفس قواعد المبالغ **دون اختيار عميل** (المورد إلزامي أصلاً).
- **POS:** عرض رقم الفاتورة للقراءة فقط (Peek من تسلسل `SalesInvoice`) وتحديثه عند «جديد»/بعد الحفظ.
- **الملاحظات التقاريرية:** `PaymentTypeDisplay` يعرض النقدي/آجل/مختلط، والطباعة تُوحَّد على «مختلط»، و`frmCustomerStatement` يدخل «المختلط» في الأعمار مع توحيد التسمية.
- **المساعد المشترك:** سلوك نوع الدفع واختيار العميل في بيت واحد (`Helpers/`) يُستهلك من الشاشات بلا تكرار (`RULE-N169`…`RULE-N172`).

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة. أي حاجة لتعديل `Business/**` · `Models/**` · `DTO/**` · `DataAccess/**` (بما فيه `PaymentTypeDisplay`) تُترك **لشريحة مستقلة بموافقة مالك مكتوبة** وقفل الباك-إند القائم (`RULE-N177`) ولا تُنفَّذ هنا.

## 4. مخرج العمل المطلوب (المسار)
- تعديل ملفات القائمة المغلقة (§2) فقط.
- تقرير تسليم في المحادثة لـEMP-001 يتضمن: ما أُنجز · الملفات المتغيرة · نتيجة البناء (`dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` = 0 Errors) · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (جدول: الشاشة · الخطوة · النتيجة المتوقعة — `RULE-N116`/`RULE-N119`).
- EMP-008 يسجّل تقرير التسليم في `TASK-069` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem/SalesSystem.Business/**` · `SalesSystem/SalesSystem.DataAccess/**` (بما فيه `Configurations/**`) · `SalesSystem/SalesSystem.Models/**` · `SalesSystem/SalesSystem.DTO/**` · `SalesSystem/SalesSystem.Common/**`
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` (`RULE-N216`) — أي إنشاء/تعديل/حذف ترحيل أو أمر `dotnet ef` ممنوع على الوكلاء
- `SalesSystem/SalesSystem.Desktop/Program.cs` و`appsettings.json` و`Services/Direct/**` و`Services/Interfaces/**`
- `Services/Mock/**` خارج التحقق المحدد في §2 (`RULE-N231` — لا تُعدَّل المكبدات «احتياطاً»)
- `SalesSystem/SalesSystem.Tests/**` وأي اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`)
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001) ولا تعديل `.opencode/**` أو `opencode.json`
- `git add` / `commit` / `push` — لا إلا بموافقة مالك مكتوبة بعد البناء والمراجعة (`RULE-N232`)
- **التغييرات المالكية غير الملتزم بها** — يجب الحفاظ عليها وعدم إدخالها في كومِت هذه المهمة: `SalesSystem/SalesSystem.Desktop/Global Classes/clsInputFeedback.cs` · `SalesSystem/SalesSystem.Desktop/Screens/POS/Forms/frmPOS.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs`/`.Designer.cs`/`.resx` · بعض ملفات `Products` · ملفات `TASK-068`
- أي عمل غير مذكور في §3

## 6. معايير القبول القابلة للتحقق
- [ ] **بناء 0 Errors** — `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` (من مجلد `SalesSystem` — ينفّذه من يملك أمر البناء حسب صلاحيته).
- [ ] **ثلاثة أنواع دفع مستقلة** في البيع/POS/الشراء: نقدي (دفع كامل) · آجل (بدون دفع الآن، كامل المبلغ على الحساب) · مختلط (جزء نقدي والباقي على الحساب) — بلا دمج بين آجل ومختلط.
- [ ] **اختيار العميل (البيع وPOS):** اختيار «آجل» أو «مختلط» بدون عميل حقيقي يفتح `frmCustomerSelection` تلقائياً؛ إلغاء المنتقي يعيد النوع السابق/نقدي.
- [ ] **استبعاد العميل النقدي** في `frmCustomerSelection` عند اختيار عميل للآجل/المختلط.
- [ ] **قواعد المبالغ:** آجل + مبلغ جزئي ⇒ «مختلط» مع تنبيه وشرح · آجل + كامل المبلغ ⇒ «نقدي» مع تنبيه · تطبيق نفس القواعد في شاشة الشراء دون اختيار عميل (المورد إلزامي أصلاً).
- [ ] **POS:** عرض رقم الفاتورة للقراءة فقط (Peek من تسلسل `SalesInvoice`) وتحديثه عند «جديد»/بعد الحفظ.
- [ ] **كشف الحساب والطباعة:** `PaymentTypeDisplay` يعرض النقدي/آجل/مختلط · الطباعة تُوحَّد على «مختلط» · `frmCustomerStatement` يدخل «المختلط» في الأعمار بتسمية موحدة.
- [ ] **البيت الواحد (`RULE-N169`…`N172`):** سلوك نوع الدفع واختيار العميل في مساعد مشترك واحد بلا نسخ داخل الشاشات.
- [ ] **0 Blocker** في مراجعة `EMP-006` المستقلة (مهمة حسّاسة — قراءة فقط بعد التسليم).
- [ ] صفر ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة، ولم تُدخل تغييرات المالك غير الملتزم بها في كومِت هذه المهمة.
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب).

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط بعد التسليم (المهمة حسّاسة) |
| هل المهمة حساسة؟ | حسّاسة — تلامس نوع الدفع والمبلغ المدفوع وأثر الآجل/المختلط على حساب العميل — بلا تعديل باك-إند ولا هيكل |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه في بطاقته) — لا تشغيل تطبيق ولا اختبارات ولا `dotnet ef` |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة بعد البناء والمراجعة (`RULE-N232`) — كومِت واحد مستقل (`RULE-N233`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي):** «نفذ»
> **نطاق القرار:** بدء تنفيذ `TASK-069` (الأنواع الثلاثة للدفع وتفاعل الشاشات مع اختيار العميل) ضمن النطاق المغلقة في §2/§3 — بلا تعديل باك-إند، وتبقى موافقة `commit/push` مستقلة بعد البناء والمراجعة (`RULE-N232`).
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `OPEN` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-068` (تكليف EMP-001) |
| 2026-12-23 | `OPEN` | `PLANNED` | EMP-008 | استيفاء الحقول الكاملة + القائمة المغلقة + خارج النطاق + معايير القبول |
| 2026-12-23 | `PLANNED` | `IN_PROGRESS` | EMP-008 | موافقة المالك «نفذ» (2026-12-23) — بدء التنفيذ (الحالة القانونية في `INDEX.md`: `in-progress`) |
| 2026-12-23 | `IN_PROGRESS` | `NEEDS_REVIEW` | EMP-008 | تسليم EMP-004 — البناء 0 Errors / 65 Warning(s) · مرفوع لمراجعة `EMP-006` المستقلة |
| 2026-12-23 | `NEEDS_REVIEW` | `AWAITING_OWNER_APPROVAL` | EMP-008 | مراجعة مستقلة «مقبول مع ملاحظات» — 0 Blocker · 0 Major · 6 Minor — الحالة القانونية في `INDEX.md`: `awaiting-owner` |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة بعد التسليم | `EMP-006` (قراءة فقط) | **0 Blocker · 0 Major · 6 Minor** — «مقبول مع ملاحظات» | بعد إصلاح 3 Major (الكتابة الطبيعية للتحويل · تداخل زر مختلط مع تسمية الصندوق في مصمّم البيع · تحقق الإجمالي صفر في `PaymentEntryHelper`) + Minor المرتجع. البناء `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` = 0 Errors / 65 Warning(s) (incremental). تقرير المراجعة في المحادثة |
| — | اعتماد المالك | المالك | — | ⏳ بانتظار الاختبار اليدوي والاعتماد وموافقة `commit/push` (`RULE-N232`) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | ثلاثة أنواع دفع مستقلة (نقدي/آجل/مختلط) في البيع وPOS والشراء · مساعد واحد للقواعد والنصوص والتحقق والتحويل واختيار العميل · فتح `frmCustomerSelection` تلقائياً عند آجل/مختلط بلا عميل حقيقي (مع استبعاد «عميل نقدي») وإلغاء المنتقي يرجع النوع السابق · تحويل تلقائي آجل+جزئي⇒مختلط وآجل+كامل⇒نقدي مع تنبيه (وأُصلح ليعمل بالكتابة الطبيعية عبر علم `_autoConvertedCreditToMixed`) · POS يعرض رقم الفاتورة للقراءة فقط (Peek) ويعرض رقم المسودة المعلّقة · كشف الحساب يدخل المختلط في الأعمار · Mock validation موحّد عبر الـHelper |
| الملفات المتغيرة | **جديد:** `SalesSystem/SalesSystem.Desktop/Helpers/PaymentEntryHelper.cs` · **معدّل:** `Screens/Customers/Forms/frmCustomerSelection.cs` · `Screens/Customers/Forms/frmCustomerStatement.cs` · `Screens/Sales/Forms/frmAddUpdateSalesInvoice.cs` و`.Designer.cs` · `Screens/POS/Forms/frmPOS.cs` و`.Designer.cs` (مع تغييرات مالك سابقة محفوظة) · `Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` و`.Designer.cs` (مع تغييرات مالك سابقة محفوظة) · `Services/Mock/MockSalesInvoiceDesktopService.cs` و`MockPurchaseInvoiceDesktopService.cs` |
| ما تم التحقق منه (بالأمر/المخرج) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ← **0 Errors · 65 Warning(s)** (incremental) · مراجعة مستقلة `EMP-006`: **0 Blocker · 0 Major · 6 Minor** — «مقبول مع ملاحظات» (بعد إصلاح 3 Major + Minor المرتجع) · لا اختبارات آلية/تطبيق |
| ما لم يُتحقق منه | الاختبار اليدوي للمالك (بانتظار الاختبار والاعتماد) · التحقق البصري لصف الدفع في POS (من الـMinors) · تثبيت استبعاد تغييرات المالك غير الملتزم بها من الكومِت عند الرفع |
| المخاطر / العوائق المفتوحة | **Minors الستة الباقية (غير حاجزة):** MockSales لا يستبعد عميل نقدي بمعرّف حقيقي · تكرار فحص اسم عميل نقدي في بعض المواضع رغم وجود `IsCashCustomerName` · فواتير قديمة Credit+مدفوع جزئي تُحمَّل كما هي ثم يرفضها التحقق عند الحفظ · تحقق بصري لصف الدفع في POS · تسمية «نقد» مقابل «نقدي» · حالة نادرة إدخال مدفوع قبل أن يصبح الإجمالي >0. **خارج النطاق/متبقٍ:** `SalesSystem.Business/Printing/InvoicePrintDtoBuilder.cs` ما زال يعرض Mixed كـ«نقدي + آجل» (Business محمي بقفل الباك-إند) · `SalesService.UpdateAsync`/`PurchaseService.UpdateAsync` لا يحفظان تغيير `PaymentType` في المسودة (شريحة Backend مستقلة بموافقة) · `CashMovementCalculator`/`MockCashBoxReport` يعاملان Mixed في مردودات المرتجعات كما كان (قرار مالك مطلوب). **ملاحظة إلزامية:** توجد تغييرات مالك غير ملتزم بها سابقة في نفس بعض الملفات (`frmPOS.Designer.cs` · `frmAddUpdatePurchaseInvoice.cs`/`.Designer.cs` · `.resx` · `clsInputFeedback.cs` · ملفات Products · TASK-068 · INDEX) — **يجب ألا تُدرج في كومِت TASK-069**؛ الرفع يتطلب موافقة المالك بعد الاختبار (`RULE-N232`) |
| رابط/مرجع تقرير QA (إن وُجد) | مراجعة مستقلة `EMP-006` (قراءة فقط) — تقريرها في المحادثة (2026-12-23): «مقبول مع ملاحظات» — 0B/0M/6m |
| مرجع تقرير EMP-008 ذي الصلة | هذا القسم (§11) والتحديث في `docs/TASKS/INDEX.md` — صف `TASK-069` |

## 12. ملاحظات وروابط
- بطاقات ذات صلة: `TASK-060` (شاشات البيع/الشراء) · `TASK-064` (أرقام المستندات — Peek التسلسل) · `TASK-066` (إصلاحات Desktop) · `TASK-068` (تغييرات مالك غير ملتزم بها تتعايش مع هذا العمل)
- **ملاحظة تشغيلية (مهمة):** توجد تغييرات مالك غير ملتزم بها في `clsInputFeedback.cs` و`frmPOS.Designer.cs` و`frmAddUpdatePurchaseInvoice.cs`/`.Designer.cs`/`.resx` وبعض ملفات `Products` و`TASK-068` — **تُحفظ ولا تُدخل في كومِت هذه المهمة**؛ عند الرفع يُستخدم `git add` للمسارات المعنية فقط (`RULE-N232`).
- الطبقة: **UI/Mock/Desktop + كشف الحساب** — أي تعديل على `Business/Models/DTO/DataAccess` (`PaymentTypeDisplay` ونحوه) يُترك لشريحة مستقلة بموافقة مكتوبة وقفل الباك-إند (`RULE-N177`).
- `RULE-N231`: المكبدات (`Services/Mock/**`) لا تُعدَّل إلا إن منع خطأٌ البناء/التشغيل أو بأمر مالك صريح — ويُذكر ذلك في البطاقة قبل التعديل.
- الشاشة المرجعية للثيم والتنقل: `frmCRUDCProductMaster` (§2.21/§2.27) — والبروتوكول: `docs/team/DIRECTION-PROTOCOL.md` · القالب: `docs/team/TASK-CARD-TEMPLATE.md`
