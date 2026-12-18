# TASK-057 — إزالة الكود الميت من الواجهة (المرحلة الأولى — MVP V1)

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-057` |
| العنوان | إزالة الكود الميت من الواجهة: 6 شاشات ميتة + أسطر DI + نص الطباعة + مرشّحات Desktop مُقاسة |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — حُذفت الملفات الـ43 من القرص (`Deleted: 43 files` — 18 لهذه المهمة + 25 لـ`R-13`) · البناء النهائي **0 Errors / 112 Warning(s)** · المراجعة النهائية المستقلة **0 Blocker · 0 Major · 1 Minor وثائقي** («مقبول مع ملاحظات») — **بانتظار اختبار/اعتماد المالك** |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` |
| الأولوية | عالية |
| الحساسية | حساس (حذف كود — الأرشفة إلزامية أولاً؛ لا حذف من الموظفين) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) · والأرشفة المسبقة عبر `EMP-007` — أمين الأرشيف والتوثيق |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط للتأكد من صفر إحالة مكسورة |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-18 |
| آخر تحديث | 2026-12-18 |
| مسار المخرج | تقرير تسليم في المحادثة لـEMP-001 + تحديث `TASK-056`/`TASK-057` عبر EMP-008 · أرشيف `docs/archive/` عبر EMP-007 |

## 1. الهدف / المشكلة
بأمر المالك (2026-12-18 — §8): إزالة الكود الميت من الواجهة أولاً، قبل مراجعة المعادلات. الكود الميت المقصود: شاشات لا يفتحها أي مسار + أسطر DI لها + نص طباعة محاسبي متبقٍ + مرشّحات Desktop من `TASK-026` §3 بعد إعادة قياسها.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع:
  - `docs/TASKS/TASK-026-dead-backend-code-audit.md` §3 (مرشّحات Desktop — تُعاد قياسها قبل الحذف)
  - `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md` (البطاقة الأم)
  - `AGENTS.md` §2.44 (منع الحذف · الأرشفة) · §2.28 (`RULE-N100`…`N104`)
- الملفات المسموح لـ`EMP-004` بقراءتها/تعديلها (قائمة مغلقة):
  - الشاشات الميتة الست (ملفات `.cs` + `.Designer.cs` + `.resx` لكل منها حيث وُجدت):
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmSupplierStatement.*`
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPurchaseItem.*`
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPurchaseItemInfo.*`
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPurchaseDiscount.*`
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPurchaseOtherDetails.*`
    - `SalesSystem/SalesSystem.Desktop/Screens/**/frmPurchaseInvoicePrint.*`
  - `SalesSystem/SalesSystem.Desktop/Program.cs` — **أسطر DI الخاصة بالشاشات المذكورة فقط** (لا تعديل آخر)
  - `SalesSystem/SalesSystem.Desktop/Screens/**/frmStocktakingPrintAdjustment.Designer.cs` — استبدال نص «توقيع المحاسب» بـ«توقيع المسؤول» فقط
  - مرشّحات Desktop من `TASK-026` §3 التي تثبت إعادة قياسها أنها بلا مستهلك — **تُضاف إلى هذه القائمة بتعديل مسجَّل عبر EMP-008 قبل لمسها** (تُسمّى بالمسارات بعد القياس)
> أي ملف خارج هذه القائمة ممنوع. أي توسيع يُطلب من EMP-008 عبر EMP-001 ويُسجَّل في البطاقة قبل التنفيذ.

## 3. نطاق العمل
- **أ) الأرشفة المسبقة (`EMP-007` — أولاً وبترتيب إلزامي):**
  1. نقل/أرشفة نسخة من كل ملف مستهدف إلى `docs/archive/` (دون فقد أي سجل — `AGENTS.md` §2.44)
  2. قيد في `docs/CHANGELOG.md` يذكر الملفات المؤرشفة وتاريخها وسببها (أمر المالك 2026-12-18)
- **ب) الإزالة من المشروع (`EMP-004` — بعد تأكيد EMP-007 انتهاء الأرشفة):**
  1. إزالة 6 شاشات ميتة من `SalesSystem.Desktop` (المشروع + مراجعها)
  2. إزالة أسطر التسجيل المقابلة لها من `Program.cs` (ولا يُمسّ أي تسجيل آخر)
  3. `frmStocktakingPrintAdjustment.Designer.cs`: «توقيع المحاسب» ⟶ «توقيع المسؤول»
  4. إعادة قياس مرشّحات Desktop من `TASK-026` §3 (بحث الإحالات) ثم إزالة المؤكَّد ميتاً منها فقط بعد تسجيلها في القائمة المغلقة
  5. التأكد من صفر إحالة متبقية للأسماء الست في `SalesSystem/**` (بحث نصي يُذكر مخرجه)
> **ملاحظة حاكمة:** الحذف ممنوع على الموظفين كإجراء مباشر — الأرشفة عبر `EMP-007` + قيد `docs/CHANGELOG.md` **أولاً**، ثم الإزالة من المشروع بأمر المالك المكتوب في §8. لا تُوسَّع الإزالة لتشمل أي ملف غير مُقاس.
> لا إعادة هيكلة ولا إصلاحات جانبية ولا تغيير سلوك.

## 4. مخرج العمل المطلوب (المسار)
- أرشيف `docs/archive/` عبر `EMP-007` + قيد `docs/CHANGELOG.md`
- تقرير تسليم في المحادثة لـEMP-001 (يحدّثه EMP-008 في سجل `TASK-057` وسجل المراجعة): قائمة الملفات المؤرشفة/المُزالة · نتيجة إعادة القياس · مخرج بحث الإحالات · نتيجة البناء
- تحديث `docs/reports/TASK-056-formula-review-register.md` §4 (سجل الإصلاحات والموجات) عبر EMP-008

## 5. خارج النطاق صراحةً (ممنوع)
- أي تعديل وظيفي أو إصلاح معادلات أو تغيير سلوك (تلك `TASK-058` وما يتبعها)
- `SalesSystem.Business/**` · `DataAccess/**` · `Models/**` · `DTO/**` · `Migrations/**` (`RULE-N216`) · `SalesSystem.Tests/**` (`RULE-N115`)
- أي ملف في `docs/**` للوكلاء (EMP-007 يكتب `docs/archive/**` و`CHANGELOG.md` فقط حسب دوره)
- أي اختبار آلي أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`)
- `git add` / `commit` / `push` بلا موافقة مالك مكتوبة

## 6. معايير القبول القابل للتحقق
- [ ] كل ملف محذوف له نسخة مؤرشفة في `docs/archive/` وقيد في `docs/CHANGELOG.md` **قبل** الإزالة
- [ ] 6 شاشات ميتة أُزيلت من المشروع وأسطر DI المقابلة لها أُزيلت من `Program.cs` (ولا تعديل في أسطر أخرى)
- [ ] نص `frmStocktakingPrintAdjustment.Designer.cs` صار «توقيع المسؤول» وصفر ذكر لـ«توقيع المحاسب»
- [ ] مرشّحات Desktop من `TASK-026` §3 أُعيد قياسها؛ صفر ملف أُزيل بلا قياس مسجَّل
- [ ] صفر إحالة متبقية لأسماء الشاشات الست في `SalesSystem/**` (مخرج البحث مذكور في التقرير)
- [ ] بناء `dotnet build .\SalesSystem.slnx` = **0 Errors** (ينفّذه المتخصص المسؤول)
- [ ] صفر ملفات خارج القائمة المغلقة (§2)
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب)

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — تأكيد صفر إحالة مكسورة وعدم وجود أثر سلوكي |
| هل المهمة حساسة؟ | حساس — حذف كود (الأرشفة المسبقة إلزامية) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — أمر المالك المكتوب 2026-12-18 مسجَّل في §8 |
| هل يُسمح بأمر shell؟ | لا لـEMP-008 · `dotnet build` فقط للمتخصص المسؤول حسب بطاقته |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-18
> **نص قرار المالك (اقتباس حرفي):** «أريد أحذف جميع الأشياء المتعلقة بالمحاسبة من المشروع في الوقت الحالي»
> «الآن قم أولا بإزالة الكود الميت، الأكواد الميتة. وقم باختبار يعني مثلاً الآن، قم باختبار رحلة العميل...»
> **نطاق القرار:** إزالة الكود الميت المتبقي أولاً (الشاشات الست الميتة وأسطر DI ومرشّحات Desktop المُقاسة) — مع بقاء منع الحذف المباشر على الموظفين: أرشفة عبر `EMP-007` + `docs/CHANGELOG.md` ثم الإزالة بأمر المالك.
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-18 | — | `PLANNED` | EMP-008 | إنشاء البطاقة باعتماد إجرائي من EMP-001 (طلب المالك 2026-12-18) — جاهزة للتفويض |
| 2026-12-18 | `PLANNED` | `IN_PROGRESS` | EMP-008 | اكتمال المرحلة أ (أرشفة EMP-007) وتفويض المرحلة ب إلى `EMP-004` (إبلاغ EMP-001) |
| 2026-12-18 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-008 | حُذفت 43 ملفاً من القرص (`Deleted: 43 files`) · البناء النهائي **0 Errors / 112 Warning(s)** · المراجعة النهائية المستقلة **0 Blocker · 0 Major · 1 Minor وثائقي** («مقبول مع ملاحظات») — **بانتظار اختبار/اعتماد المالك** (إبلاغ EMP-001) |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-18 | المرحلة أ — الأرشفة المسبقة | EMP-007 | ✅ مكتملة | أرخفت نسخ 18 ملفاً في `docs/archive/dead-code-2026-12-18/` + `docs/archive/ARCHIVE-INDEX.md` + قسم `§8` في `docs/archive/README.md` + قيد بتاريخ 2026-12-18 أعلى `docs/CHANGELOG.md` · لم يُلمس أي كود |
| 2026-12-18 | المرحلة ب — الإزالة من المشروع | EMP-004 | 🔄 جارية (مفوَّضة) | إزالة الشاشات الست + أسطر DI في `Program.cs` + استبدال «توقيع المحاسب» بـ«توقيع المسؤول» + تحقق بناء — بانتظار التسليم |
| 2026-12-18 | المرحلة ب — تعديلات جزئية | EMP-004 | 🔄 جزئية | عُدِّل `Program.cs` (حذف 6 أسطر DI + تعليق يتيم) و`frmStocktakingPrintAdjustment.Designer.cs` («توقيع المسؤول») — **الحذف الفعلي للملفات الـ18 والبناء معلّقان على أمر المالك** (لا shell للوكلاء) |
| 2026-12-18 | تحديث تحقق — الملفات الـ18 لا تزال على القرص | EMP-008 | ⏳ بانتظار إجراء المالك | تحقق بالقراءة (glob): 6 شاشات × 3 ملفات (`.cs` · `.Designer.cs` · `.resx`) = **18 ملفاً** لا تزال موجودة تحت `Screens/Purchases/Forms` و`Screens/All Invoices Screens/Purchases` — **الحذف الفعلي يتطلب أمر المالك** (الوكلاء بلا shell/صلاحية حذف) · البناء لم يُشغَّل بعد · **الحالة بلا تغيير** (`IN_PROGRESS`) |

| 2026-12-18 | التحقق النهائي — الحذف والبناء والمراجعة المستقلة | EMP-008 (توثيق) · `code-reviewer` مستقل | ✅ حُذفت **43 ملفاً** (`Deleted: 43 files`: 18 هذه المهمة + 25 `R-13`) وتحقّق الغياب (`frmInventory.cs` · `frmSupplierStatement.cs` · `frmStocktakingNew.cs` · الخدمات/الـMock) · البناء النهائي **0 Errors / 112 Warning(s)** · مراجعة `code-reviewer` النهائية **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ 0 Error(s) · 112 Warning(s) (exit 0) · الأرشيفان مكتملان: 18 ملفاً `docs/archive/dead-code-2026-12-18/` + 25 ملفاً `docs/archive/deferred-v2-2026-12-18/` · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · بناء 1 كان 1 Error CS0117 في `MockReportDesktopService.cs(216)` وأُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · إصلاحات Minor كودية في 5 ملفات: `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · **دَين توثيقي غير حاجز (للمالك/الـOrchestrator — ليس عيب كود ولا يمنع commit):** `docs/MOCK-COVERAGE.md:111,115,127,162` قديم (صلاحية كتابته فارغة) · `AGENTS.md` §2.20/§9 + `RULE-N226`/`RULE-N227` · `.opencode/agents/implement-agent.md:94` · `docs/Inventory.md:880` · أعداد F-005/F-007/`MangeSubaggentsAndTracProgress.md` · سياسات: `docs/team/BUILD-POLICY.md` (+§0) · `docs/team/READY-FOR-TEST-POLICY.md` · `docs/team/README.md` · **بانتظار اختبار/اعتماد المالك** — لا تغيير إلى مغلقة |
| 2026-12-18 | تحديث — قائمة الحذف المعلّقة صارت 43 ملفاً (`R-13`) | EMP-008 (توثيق) · أرشفة `EMP-007` | ⏳ بانتظار إجراء المالك | قرار المالك (2026-12-18) بتأجيل ميزة الجرد/التحويل المخزني (Mock فقط) و`frmInventory` إلى V2 وإزالتها من V1: أُرشفت 25 ملفاً إضافياً في `docs/archive/deferred-v2-2026-12-18/` (+ `README` · `ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md`) · **قائمة الحذف الفعلي المعلّقة على المالك = 43 ملفاً** (18 ملفاً لهذه المهمة + 25 ملفاً لـ`R-13`) · البناء لم يُشغَّل بعد · سياسة البناء في `docs/team/BUILD-POLICY.md` (+ `docs/team/README.md`) · **الحالة بلا تغيير** (`IN_PROGRESS` · القانونية `in-progress`) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | **المرحلة أ (EMP-007):** أرشفة نسخ 18 ملفاً + `ARCHIVE-INDEX.md` + `README.md` §8 + قيد `CHANGELOG.md` (2026-12-18). **المرحلة ب (EMP-004):** عُدِّل `Program.cs` (حذف 6 أسطر DI + تعليق يتيم) و`frmStocktakingPrintAdjustment.Designer.cs` («توقيع المسؤول») — **الحذف الفعلي للملفات الـ18 والبناء معلّقان على أمر المالك** (لا shell للوكلاء) |
| الملفات المتغيرة | `docs/archive/dead-code-2026-12-18/` (18 ملفاً) · `docs/archive/ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md` (سجلات EMP-007) · `SalesSystem/SalesSystem.Desktop/Program.cs` (6 أسطر DI + تعليق يتيم) · `SalesSystem/SalesSystem.Desktop/Screens/**/frmStocktakingPrintAdjustment.Designer.cs` (EMP-004) |
| ما تم التحقق منه (بالأمر/المخرج) | لم يُقرأ مخرج أمر — التسجيل من إبلاغ EMP-001 |
| ما لم يُتحقق منه | الحذف الفعلي للملفات الـ18 · نتيجة البناء (معلّقان على تنفيذ المالك — الوكلاء بلا shell) · مراجعة EMP-006 بعد التسليم |
| المخاطر / العوائق المفتوحة | **الحذف الفعلي للملفات الـ18 والبناء معلّقان على تنفيذ المالك (الوكلاء بلا shell)** — لم تُغيّر الحالة بلا أمر |
| رابط/مرجع تقرير QA (إن وُجد) | بانتظار مراجعة EMP-006 بعد التسليم |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-056-formula-review-register.md` |
| تحديث إضافي — 2026-12-18 (حذف الملفات الـ18 معلّق على المالك) | الملفات الـ18 (6 شاشات ميتة × `.cs`/`.Designer.cs`/`.resx`) **لا تزال موجودة على القرص** (تحقق قراءة `glob` — `Screens/Purchases/Forms` و`Screens/All Invoices Screens/Purchases`) · **إجراء المالك المطلوب:** تشغيل أمر الحذف الفعلي للملفات الـ18 ثم البناء — الوكلاء بلا shell/صلاحية حذف · **البناء لم يُشغَّل بعد** · لا تغيير في حالة البطاقة (`IN_PROGRESS`) |
| تحديث إضافي — 2026-12-18 (`R-13` — قائمة الحذف 43 ملفاً) | قرار المالك بتأجيل ميزة الجرد/التحويل المخزني (Mock فقط) و`frmInventory` إلى V2 وإزالتها من V1: `EMP-007` أرشف 25 ملفاً إضافياً في `docs/archive/deferred-v2-2026-12-18/` (+ `README` · `ARCHIVE-INDEX.md` · `docs/archive/README.md` · `docs/CHANGELOG.md`) · `ui-agent` نظّف الإحالات في 5 ملفات (`Program.cs` · `frmMain.cs` · `frmMain.Designer.cs` · `MockInventoryData.cs` · `MockStockLedger.cs`) · **إجراء المالك المعلَّق: حذف 43 ملفاً من القرص (18 ملفاً لهذه المهمة + 25 ملفاً لـ`R-13`) ثم `dotnet build .\SalesSystem.slnx` والاختبار** · **لم يُشغَّل البناء بعد** · **سياسة البناء الجديدة** في `docs/team/BUILD-POLICY.md` (مربوطة في `docs/team/README.md`): تُطلب موافقة المالك مرة واحدة في نهاية المهمة/الموجة لا لكل تعديل صغير، والوكلاء لا يشغّلون البناء · لا تغيير في حالة البطاقة (`IN_PROGRESS` · القانونية `in-progress`) |
| تحديث إضافي — 2026-12-18 (التحقق النهائي: الحذف والبناء والمراجعة) | حُذفت **43 ملفاً** من القرص (`Deleted: 43 files`: 18 لهذه المهمة + 25 لـ`R-13`) وتحقّق الغياب (`frmInventory.cs` · `frmSupplierStatement.cs` · `frmStocktakingNew.cs` · الخدمات/الـMock) · الأرشيفان مكتملان: 18 ملفاً `docs/archive/dead-code-2026-12-18/` + 25 ملفاً `docs/archive/deferred-v2-2026-12-18/` · **البناء النهائي بعد كل التعديلات:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s) · 112 Warning(s)** (exit 0) · بناء 1 (قبل الإصلاح): 1 Error CS0117 `MockReportDesktopService.cs(216)` — أُصلح عبر `ui-agent` إلى `CustomerFinancialBalanceDto.ResolveBalanceStatus` · **مراجعة نهائية مستقلة (`code-reviewer`):** **0 Blocker · 0 Major · 1 Minor وثائقي (غير كودي)** — «مقبول مع ملاحظات» · Security Pass **0/0/0** · **Blocker سابق (`frmPurchaseCurrency`) مرفوض بدليل git:** محذوف في commit خط الأساس `6fcf4b1` (2026-11-17) قبل `TASK-056`؛ `git ls-files`/`git status` فارغ · إصلاحات Minor كودية (5 ملفات): `frmProductSelection.cs:62-64` · `frmMain.cs:240` · `MockReportDesktopService.cs:216` (`Money(c.CreditLimit)`) · `InventoryService.cs:16-20` · `DbSeeder.cs:175,221-223` · **دَين توثيقي غير حاجز (للمالك/الـOrchestrator — ليس عيب كود ولا يمنع commit):** `docs/MOCK-COVERAGE.md:111,115,127,162` قديم (95 شاشة / 33 عقداً / صفوف R-13 / `frmPurchaseCurrency` / `IStocktaking`/`IWarehouseTransfer` — صلاحية كتابة الملف فارغة) · `AGENTS.md` §2.20/§9 أعداد وإدراج `RULE-N226`/`RULE-N227` · `.opencode/agents/implement-agent.md:94` · `docs/Inventory.md:880` · أعداد F-005/F-007/`MangeSubaggentsAndTracProgress.md` · سياسات موثَّقة: `docs/team/BUILD-POLICY.md` (+§0) · `docs/team/READY-FOR-TEST-POLICY.md` · `docs/team/README.md` · إصلاح prompt `agent-maintainer` + السماح الضيق `dotnet build *` في `orchestrator.md`/`implement-agent.md` · **الحالة:** `AWAITING_OWNER_APPROVAL` (`INDEX.md`: `awaiting-owner`) — **بانتظار اختبار/اعتماد المالك — لا تغيير إلى مغلقة** |

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- أختها: `docs/TASKS/TASK-058-formula-audit-customer-journey.md`
- `docs/TASKS/TASK-026-dead-backend-code-audit.md` (موجة Desktop المؤجَّلة + §3)
- `docs/TASKS/TASK-024-accounting-code-final-registry.md` (بقايا المحاسبة)
