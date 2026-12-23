# TASK-076 — دفعات المخزون: فلتر نوع تاريخ الانتهاء + ترتيب FEFO/FIFO + توحيد اسم الشاشة

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-076` |
| العنوان | دفعات المخزون: فلتر نوع تاريخ الانتهاء + ترتيب FEFO/FIFO + توحيد اسم الشاشة |
| الحجم | `M` — شاشة واحدة (code-behind + مصمّم) + نص عنصر قائمة + سجل/تقرير؛ السبب: منطق تصفية/فرز بسيط بلا عقد أو بيانات |
| الطبقة | **UI فقط** — `Screens/Inventory/Forms/frmListInventoryBatches.*` + `frmMain.Designer.cs` — بلا Backend/Mock/Models/DTO/DataAccess/Migrations (`RULE-N230`) |
| الحالة الحالية | `CLOSED` — ✅ التنفيذ والبناء 0 Errors/91 Warnings · مراجعة مستقلة مقبولة 0B/0M/2m (مؤجَّلان) · ✅ اختبار المالك اليدوي ناجح واعتماده النهائي (2026-12-23) · ✅ الرفع `ec1f617` على `origin/master` — الحالة القانونية في `INDEX.md`: `closed` |
| الحالة القديمة المقابلة | `closed` |
| الحالة السابقة | `AWAITING_OWNER_APPROVAL` |
| الأولوية | عادية |
| الحساسية | عادية — واجهة عرض فقط (بلا مال/مخزون مباشر/أمان/هيكل) |
| الموظف الأساسي | `EMP-004` — `ui-agent` |
| المراجع المستقل | `EMP-006` — `code-reviewer` (قراءة فقط) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | الملفات المغلقة (§2) + تقرير تسليم لاحقاً + تحديث §11 وINDEX عبر EMP-008 |

## 1. الهدف / المشكلة
بعد قاعدة FEFO/FIFO (`TASK-074` — `RULE-N210`) صارت الحاجة لعرض الدفعات مرتبة حسب أولوية الصرف مع تمييز الدفعات التي لها تاريخ انتهاء وتلك التي بلا تاريخ — بدل شاشة ثانية. قرار المالك (2026-12-23): توسيع `frmListInventoryBatches` فقط الآن، وإبقاء `frmInventoryFifo` مؤجلة كما هي.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع: `docs/team/TASK-CARD-TEMPLATE.md` · `docs/TASKS/TASK-074-fefo-fifo-policy.md` · `AGENTS.md` (`RULE-N210` · `RULE-N230`) · `SalesSystem/SalesSystem.Common/Helpers/FefoFifoOrder.cs` (قراءة/استدعاء فقط).
- الملفات المسموح بقراءتها/تعديلها (قائمة مغلقة):
  1. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.Designer.cs` — عنصران داخل `gbFilter`: `lblExpiryPresence` («تاريخ الانتهاء:») و`cbExpiryPresence` (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) + تحديث `lblMode.Text` و`Text` إلى «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» (`RULE-N145`/`RULE-N204`).
  2. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.cs` — ربط الفلتر فورياً في `_ApplyFilter` (`ExpiryDate <> '-'` / `= '-'`) وإعادته في `_ClearFilterInputs` وإدخاله في `_UpdateClearFiltersState` + ترتيب تلقائي عبر `FefoFifoOrder.OrderForDispatch(allBatches, b => b.ExpiryDate, b => b.Id)` قبل `_BuildBatchesTable` + تلميح الفلتر.
  3. `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` — نص عنصر القائمة `msbtnInventoryBatches.Text` إلى «دفعات المخزون — أولوية الصرف (FEFO/FIFO)».
  4. `docs/TASKS/TASK-076-batches-expiry-filter-fefo.md` (هذه البطاقة).
  5. `docs/TASKS/INDEX.md` (صف `TASK-076` فقط).
  6. `docs/reports/PROGRESS-TASK-076-batches-expiry-filter-2026-12-23.md` (تقرير التسليم — لاحقاً).
> أي ملف خارج هذه القائمة ممنوع. أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في سجل التغييرات (§8) قبل التنفيذ.

## 3. نطاق العمل
- فلتر نوع تاريخ الانتهاء في `frmListInventoryBatches` (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) بتصفية فورية وإرجاع في «مسح التصفية».
- الترتيب التلقائي FEFO/FIFO للدفعات المعروضة عبر البيت الواحد `FefoFifoOrder` (`RULE-N169`/`RULE-N172`).
- توحيد الاسم «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» في الشاشة و`lblMode` وعنصر القائمة.
- بلا أي تغيير على `frmInventoryFifo` أو الباك-إند/المحاكاة/الهيكل.
> لا إعادة هيكلة ولا إصلاحات جانبية ولا تحسينات غير مطلوبة.

## 4. مخرج العمل المطلوب (المسار)
- تعديل/إضافة ملفات القائمة المغلقة (§2) فقط.
- تقرير التسليم في `docs/reports/PROGRESS-TASK-076-batches-expiry-filter-2026-12-23.md` + تحديث `docs/TASKS/INDEX.md` (صف واحد) + سجل التسليم (§10).

## 5. خارج النطاق صراحةً (ممنوع)
- `frmInventoryFifo.cs` / `frmInventoryFifo.Designer.cs` (مؤجل لشريحة مستقلة — §12).
- `SalesSystem/SalesSystem.Business/**` · `Models/**` · `DTO/**` · `DataAccess/**` · `Migrations/**` · `Services/Mock/**` · `Program.cs` · `frmMain.cs`.
- أي ملف لمهام أخرى غير مرفوعة · `git add -A` · `--force`.
- اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [x] الفلتر «تاريخ الانتهاء» يعرض (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) فورياً، و«مسح التصفية» يعيده «الكل» (`RULE-N148`).
- [x] الترتيب الافتراضي للعرض: الأقرب انتهاءً أولاً، وبلا تاريخ آخراً، ثم `Id` — عبر البيت الواحد `FefoFifoOrder` (`RULE-N169`/`RULE-N172`).
- [x] الاسم «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» في `Text` و`lblMode.Text` وعنصر القائمة.
- [x] لا مساس بـ`frmInventoryFifo` ولا بأي ملف خارج القائمة المغلقة.
- [x] البناء **0 Errors** بالأمر: `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`) ⇒ **0 Error(s) / 91 Warning(s)**.
- [x] مراجعة مستقلة `code-reviewer` (قراءة فقط) — لا Blocker: **0 Blocker · 0 Major · 2 Minor** (مؤجَّلان).
- [x] سجل التسليم + INDEX + تقرير + قائمة اختبار يدوي عربية + سطر «لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)».
- [x] كومِت واحد مستقل بعد موافقة المالك وسؤاله عن الرفع (`RULE-N232`/`RULE-N244`) — الكومِت `ec1f617` (`feat(desktop): add expiry filter and FEFO/FIFO ordering to batches screen (TASK-076)`) مرفوع إلى `origin/master` (`dbecf31..ec1f617`).
- [x] لم تُلمس أي ملفات خارج القائمة المغلقة (§2)، وسجل التسليم يذكر الأدلة.
- [x] اختبار المالك اليدوي وموافقته على الرفع (`RULE-N232`/`RULE-N244`) — ناجح: «ارفع الان لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله» (2026-12-23).

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — قراءة فقط (`code-reviewer`) |
| هل المهمة حساسة؟ | عادية — واجهة عرض فقط (بلا مال/مخزون مباشر/أمان/هيكل) |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — الاعتماد النهائي للمالك |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للتحقق (لمن يملكه) |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — لا commit/push بلا موافقة المالك (`RULE-N232`/`RULE-N244`) |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي):** «وسّع frmListInventoryBatches فقط الآن (موصى به)» · «فلتر قائمة + فرز تلقائي حسب الانتهاء (موصى به)» · «دفعات المخزون — أولوية الصرف (FEFO/FIFO) (موصى به)»
> **نطاق القرار:** توسيع `frmListInventoryBatches` فقط (فلتر نوع تاريخ الانتهاء + ترتيب تلقائي FEFO/FIFO + توحيد الاسم) وإبقاء `frmInventoryFifo` مؤجلة — مع قرار سابق: FEFO تلقائياً بلا شرط إعداد (`RULE-N210` — TASK-074).
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)
>
> **اعتماد وإغلاق (2026-12-23) — اقتباس حرفي:** «ارفع الان لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله»
> **نطاق الاعتماد:** الاعتماد النهائي وإغلاق المهمة + الموافقة على الرفع العادي (الكومِت `ec1f617` مرفوع على `origin/master` — `dbecf31..ec1f617`؛ `git push origin master` أعاد `Everything up-to-date` بعد الدفع).
> **سجّله:** EMP-008 (من تكليف EMP-001 في المحادثة)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `IN_PROGRESS` | EMP-008 | إنشاء البطاقة بأول رقم حر بعد `TASK-075` بالحالة `IN_PROGRESS` بقرار المالك 2026-12-23 (§8) — الحالة القانونية في `INDEX.md`: `in-progress` |
| 2026-12-23 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتمال التنفيذ والبناء **0 Errors / 91 Warning(s)** والمراجعة المستقلة **0 Blocker · 0 Major · 2 Minor** (Minor #1/#2 مؤجَّلان) — بانتظار اختبار المالك وموافقة الرفع (`RULE-N232`/`RULE-N244`) — الحالة القديمة المقابلة: `awaiting-owner` |
| 2026-12-23 | `AWAITING_OWNER_APPROVAL` | `CLOSED` | EMP-008 | اختبار المالك اليدوي ناجح («لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله») + الكومِت `ec1f617` مرفوع على `origin/master` — إغلاق المهمة — الحالة القديمة المقابلة: `closed` |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | مراجعة مستقلة | `EMP-006` — `code-reviewer` (قراءة فقط) | **0 Blocker · 0 Major · 2 Minor (مقبول)** | Minor #1: تعارض فلاتر «بلا تاريخ» مع نطاق/حالة → مؤجَّل لقرار المالك · Minor #2: تعليق تجميلي (`_ClearFilterInputs` XML لا يذكر الفلتر الجديد) |
| 2026-12-23 | اعتماد المالك بعد الاختبار اليدوي | المالك | **مقبول — مغلقة** | اقتباس المالك: «ارفع الان لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله» · الكومِت `ec1f617` مرفوع على `origin/master` |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | (1) `frmListInventoryBatches.Designer.cs`: عنصران داخل `gbFilter` — `lblExpiryPresence` («تاريخ الانتهاء:») و`cbExpiryPresence` (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) + تحديث `lblMode.Text` و`Text` إلى «دفعات المخزون — أولوية الصرف (FEFO/FIFO)». (2) `frmListInventoryBatches.cs`: تصفية فورية (`ExpiryDate <> '-'` / `= '-'`) وإعادة الفلتر إلى «الكل» في `_ClearFilterInputs` وإدخاله في `_UpdateClearFiltersState` + ترتيب تلقائي عبر `FefoFifoOrder.OrderForDispatch(allBatches, b => b.ExpiryDate, b => b.Id)` قبل `_BuildBatchesTable` + معالج `cbExpiryPresence_SelectedIndexChanged` وتلميح. (3) `frmMain.Designer.cs`: `msbtnInventoryBatches.Text = "دفعات المخزون — أولوية الصرف (FEFO/FIFO)"`. |
| الملفات المتغيرة | **الكود (3):** `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.Designer.cs` · `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.cs` · `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` · **السجل/التقرير (3):** `docs/TASKS/TASK-076-batches-expiry-filter-fefo.md` (هذه البطاقة) · `docs/TASKS/INDEX.md` (صف `TASK-076` فقط) · `docs/reports/PROGRESS-TASK-076-batches-expiry-filter-2026-12-23.md` (جديد) |
| ما تم التحقق منه (بالأمر/المخرج) | **البناء (نفّذه الـOrchestrator من `SalesSystem`):** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` ⇒ **0 Error(s) / 91 Warning(s)**. **المراجعة المستقلة (`code-reviewer` — قراءة فقط):** **0 Blocker · 0 Major · 2 Minor** (مقبول): العناصر معلنة في المصمّم (`RULE-N145`) · ألوان `Convert.ToInt32` (`RULE-N204`) · الإحداثيات لا تتداخل (64..264 · 268..378 · btnClearFilters 457..) · التعبير من `SelectedIndex` والثابت `NoExpiryToken` فقط · الترتيب يستدعي البيت الواحد `FefoFifoOrder` فعلاً · الاسم في المواضع الثلاثة فقط · لا مساس بـ`frmInventoryFifo` ولا ملفات أخرى. Security Pass غير مُشغَّل (UI فقط، بلا مصادقة/أسرار/حذف/هيكل). |
| ما لم يُتحقق منه | **اختبار المالك اليدوي — تحقّق ونجح (2026-12-23)** · يبقى مؤجَّلاً فقط: Minor #1 (UX — قرار المالك: أجّله) وMinor #2 (تجميلي) · الاختبارات الآلية ممنوعة على الوكلاء (`RULE-N115`/`RULE-N117`) · `commit/push` — نُفِّذ: الكومِت `ec1f617` مرفوع على `origin/master` (`dbecf31..ec1f617`). |
| الرفع (الكومِت) | الكومِت `ec1f617` — `feat(desktop): add expiry filter and FEFO/FIFO ordering to batches screen (TASK-076)` — 6 ملفات (3 كود + بطاقة `TASK-076` + تقرير `PROGRESS-TASK-076` + صف `TASK-076` في `INDEX.md`) · مرفوع إلى `origin/master` (`dbecf31..ec1f617`) · `git push origin master` أعاد `Everything up-to-date` (الفرع متزامن). |
| المخاطر / العوائق المفتوحة | (1) Minor #1 (UX، مؤجَّل معلَن): الجمع بين «بلا تاريخ انتهاء» ونطاق التاريخ أو «المنتهية فقط»/«قاربت الانتهاء» يعطي شبكة فارغة (AND منطقي صحيح لكنه محيّر) — قرار المعالجة لاحقاً للمالك. (2) Minor #2 (تجميلي، مؤجَّل): تعليق XML لـ`_ClearFilterInputs` لا يذكر الفلتر الجديد. (3) `docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072`/`075` غير المرفوعة — عند الـcommit يُلتقط صف `TASK-076` وحده (لا `git add -A`). |
| رابط/مرجع تقرير QA (إن وُجد) | تقرير `EMP-006` (`code-reviewer` — قراءة فقط) في المحادثة — حكم: مقبول 0B/0M/2m · لا `mock-qa` مطلوب (بلا Mock/عقد) |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/PROGRESS-TASK-076-batches-expiry-filter-2026-12-23.md` |

## 12. ملاحظات وروابط — قائمة الاختبار اليدوي المقترحة (للمالك) والمؤجَّل
**قائمة الاختبار اليدوي المقترحة (للمالك):**
1. فتح شاشة «دفعات المخزون — أولوية الصرف (FEFO/FIFO)»: الفلتر «تاريخ الانتهاء» يعرض الكل افتراضياً والترتيب يبدأ بالأقرب انتهاءً (`حليب مجفف 900غ` 2026-06-01) وينتهي ببلا تاريخ.
2. اختيار «لها تاريخ انتهاء» ⇒ تختفي الدفعات بلا تاريخ (`TISS-2026-Q1` مناديل، `ADJ-ADJ-2026-001-1` سكر).
3. اختيار «بلا تاريخ انتهاء» ⇒ تظهر الدفعات بلا تاريخ فقط (`مناديل` و`سكر`) مرتبة بـ`Id`.
4. «مسح التصفية» (`Esc`) يعيد الفلتر «الكل» والنتائج كاملة.
5. اختيار صنف «شاي ليبتون 250غ» يظهر `KBS-2025-01` (2026-12-31) قبل `KBS-2026-03` (2027-06-30).
6. بيع 10 من «شاي ليبتون 250غ» ⇒ تنقص `KBS-2025-01` إلى 35 (ترتيب FEFO صحيح).
7. بعد البيع: `WarehouseStocks == SUM(QuantityRemaining)` (`RULE-N206`).

> **لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**

**مؤجَّل (§12 سابقاً):** شاشة/ملفات `frmInventoryFifo` (`frmInventoryFifo.cs`/`.Designer.cs`) — لا تُلمس في هذه المهمة.

- بطاقات ذات صلة: `TASK-074` (قاعدة FEFO/FIFO — `RULE-N210`) · `RULE-N148`/`RULE-N169`/`RULE-N172`/`RULE-N230` (`AGENTS.md`).

## 13. سجل الجولات (Round Log)
| الجولة | التاريخ | ما جرى | النتيجة/الدليل |
|---|---|---|---|
| 1 — التنفيذ + البناء | 2026-12-23 | `frmListInventoryBatches.Designer.cs` (`lblExpiryPresence` + `cbExpiryPresence` داخل `gbFilter` + الاسم الموحّد) · `frmListInventoryBatches.cs` (فلتر فوري + «مسح التصفية» + `_UpdateClearFiltersState` + `FefoFifoOrder.OrderForDispatch` قبل `_BuildBatchesTable` + المعالج والتلميح) · `frmMain.Designer.cs` (`msbtnInventoryBatches.Text`) | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1` (من `SalesSystem`) ⇒ **0 Error(s) / 91 Warning(s)** |
| 2 — المراجعة المستقلة (قراءة فقط) | 2026-12-23 | `EMP-006` — `code-reviewer` على 3 ملفات الكود | **مقبول — 0 Blocker · 0 Major · 2 Minor** (مؤجَّلان: #1 تعارض فلاتر «بلا تاريخ» UX لقرار المالك · #2 تعليق تجميلي) · Security Pass غير مُشغَّل (UI فقط) |
| 3 — اختبار المالك والاعتماد والرفع | 2026-12-23 | اختبار المالك اليدوي ناجح («ارفع الان لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله») · الكومِت `ec1f617` مرفوع على `origin/master` (`dbecf31..ec1f617`) | **مغلقة `CLOSED`** — اعتماد المالك النهائي · `git push origin master` ⇒ `Everything up-to-date` (متزامن) · Minor #1/#2 يبقيان مؤجَّلين |
