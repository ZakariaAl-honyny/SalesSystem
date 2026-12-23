# تقرير تقدم/تسليم TASK-076 — دفعات المخزون: فلتر نوع تاريخ الانتهاء + ترتيب FEFO/FIFO + توحيد اسم الشاشة

| الحقل | القيمة |
|---|---|
| المهمة | `TASK-076` |
| التاريخ | 2026-12-23 |
| المُعِد | `EMP-008` — منسق المهام والتقارير |
| الحالة | `closed` (`CLOSED`) — ✅ اعتماد المالك النهائي بعد اختبار يدوي ناجح (2026-12-23) · الكومِت `ec1f617` مرفوع على `origin/master` (`dbecf31..ec1f617`) |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |
| البطاقة | `docs/TASKS/TASK-076-batches-expiry-filter-fefo.md` |

## 1. ملخص
اكتملت شريحة `TASK-076`: توسيع `frmListInventoryBatches` فقط (UI فقط) بفلتر «تاريخ الانتهاء» (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) وترتيب تلقائي FEFO/FIFO عبر البيت الواحد `FefoFifoOrder` وتوحيد الاسم «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» في الشاشة وعنصر القائمة — دون مساس بـ`frmInventoryFifo` ولا بأي طبقة خلفية/محاكاة/هيكل. البناء **0 Errors / 91 Warning(s)** والمراجعة المستقلة **مقبول (0 Blocker · 0 Major · 2 Minor مؤجَّلان)**. أُقرّ الكومِت `ec1f617` ورُفع إلى `origin/master` (`dbecf31..ec1f617`)، ثم أكّد المالك الاختبار اليدوي الناجح والاعتماد النهائي (2026-12-23) — المهمة الآن **مغلقة (`CLOSED`)**.

## 2. الحقائق والأدلة
### 2.1 التنفيذ (3 ملفات كود فقط)
1. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.Designer.cs` — `lblExpiryPresence` («تاريخ الانتهاء:») و`cbExpiryPresence` (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) داخل `gbFilter`؛ تحديث `lblMode.Text` و`Text` إلى «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» (`RULE-N145`/`RULE-N204`).
2. `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.cs` — تصفية فورية (`ExpiryDate <> '-'` / `= '-'`)، إعادة الفلتر إلى «الكل» في `_ClearFilterInputs`، دخول في `_UpdateClearFiltersState`، ترتيب تلقائي عبر `FefoFifoOrder.OrderForDispatch(allBatches, b => b.ExpiryDate, b => b.Id)` قبل `_BuildBatchesTable`، معالج `cbExpiryPresence_SelectedIndexChanged` وتلميح (`RULE-N169`/`RULE-N172`).
3. `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` — `msbtnInventoryBatches.Text = "دفعات المخزون — أولوية الصرف (FEFO/FIFO)"`.

### 2.2 البناء (نفّذه الـOrchestrator من `SalesSystem`)
```
dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal -m:1
```
⇒ **0 Error(s) / 91 Warning(s)**

### 2.3 المراجعة المستقلة (`EMP-006` — `code-reviewer`، قراءة فقط)
**مقبول — 0 Blocker · 0 Major · 2 Minor:**
- **Minor #1 (UX، مؤجَّل معلَن):** الجمع بين «بلا تاريخ انتهاء» ونطاق التاريخ أو «المنتهية فقط»/«قاربت الانتهاء» يعطي شبكة فارغة (AND منطقي صحيح لكنه محيّر) — قرار المعالجة لاحقاً للمالك.
- **Minor #2 (تجميلي، مؤجَّل):** تعليق XML لـ`_ClearFilterInputs` لا يذكر الفلتر الجديد.

**تحقّقات المراجعة:** العناصر معلنة في المصمّم (`RULE-N145`) · ألوان `Convert.ToInt32` (`RULE-N204`) · الإحداثيات لا تتداخل (64..264 · 268..378 · `btnClearFilters` 457..) · التعبير من `SelectedIndex` والثابت `NoExpiryToken` فقط · الترتيب يستدعي البيت الواحد `FefoFifoOrder` فعلاً · الاسم في المواضع الثلاثة فقط · لا مساس بـ`frmInventoryFifo` ولا بملفات أخرى.
**Security Pass:** غير مُشغَّل (UI فقط — بلا مصادقة/أسرار/حذف/هيكل).

## 3. جدول الملفات المتغيرة
| # | المسار | النوع | ملاحظة |
|---|---|---|---|
| 1 | `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.Designer.cs` | تعديل | عنصران داخل `gbFilter` + الاسم الموحّد |
| 2 | `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmListInventoryBatches.cs` | تعديل | الفلتر الفوري + `FefoFifoOrder` + التلميح |
| 3 | `SalesSystem/SalesSystem.Desktop/Screens/frmMain.Designer.cs` | تعديل | نص عنصر القائمة `msbtnInventoryBatches` |
| 4 | `docs/TASKS/TASK-076-batches-expiry-filter-fefo.md` | تعديل | حالة `AWAITING_OWNER_APPROVAL` + §6/§9/§10/§11/§13 |
| 5 | `docs/TASKS/INDEX.md` | تعديل | صف `TASK-076` فقط (لا صف آخر) |
| 6 | `docs/reports/PROGRESS-TASK-076-batches-expiry-filter-2026-12-23.md` | جديد | هذا التقرير |

## 4. قرارات المالك المعتمدة (2026-12-23 — اقتباس حرفي)
- «وسّع frmListInventoryBatches فقط الآن (موصى به)»
- «فلتر قائمة + فرز تلقائي حسب الانتهاء (موصى به)»
- «دفعات المخزون — أولوية الصرف (FEFO/FIFO) (موصى به)»
- مع قرار سابق: FEFO تلقائياً بلا شرط إعداد (`RULE-N210` — `TASK-074`).

## 5. المؤجَّل / المفتوح
- **Minor #1** (UX): تعارض فلاتر «بلا تاريخ» مع نطاق التاريخ/حالة الانتهاء — لقرار المالك.
- **Minor #2** (تجميلي): تعليق XML لـ`_ClearFilterInputs`.
- **اختبار المالك اليدوي** (§6) — ✅ أُجري ونجح (2026-12-23) — انظر §8.
- **موافقة الرفع** (`RULE-N232`/`RULE-N244`) — ✅ أُقرّ الرفع ونُفِّذ: الكومِت `ec1f617` مرفوع على `origin/master` — انظر §8.
- **`frmInventoryFifo`** — مؤجَّلة لشريحة مستقلة، لم تُلمس.
- **عزل INDEX:** `docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072`/`075` غير المرفوعة — لا تُضاف مع `TASK-076`؛ يُلتقط صف `TASK-076` وحده عند الكومِت (`RULE-N233`).

## 6. قائمة الاختبار اليدوي (للمالك)
| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | فتح شاشة «دفعات المخزون — أولوية الصرف (FEFO/FIFO)» | الفلتر «تاريخ الانتهاء» يعرض «الكل» افتراضياً؛ الترتيب يبدأ بالأقرب انتهاءً (`حليب مجفف 900غ` 2026-06-01) وينتهي ببلا تاريخ |
| 2 | اختيار «لها تاريخ انتهاء» | تختفي الدفعات بلا تاريخ (`TISS-2026-Q1` مناديل · `ADJ-ADJ-2026-001-1` سكر) |
| 3 | اختيار «بلا تاريخ انتهاء» | تظهر الدفعات بلا تاريخ فقط (`مناديل` و`سكر`) مرتبة بـ`Id` |
| 4 | «مسح التصفية» (`Esc`) | يعيد الفلتر «الكل» والنتائج كاملة |
| 5 | اختيار صنف «شاي ليبتون 250غ» | يظهر `KBS-2025-01` (2026-12-31) قبل `KBS-2026-03` (2027-06-30) |
| 6 | بيع 10 من «شاي ليبتون 250غ» | تنقص `KBS-2025-01` إلى 35 (ترتيب FEFO صحيح) |
| 7 | فحص الرصيد بعد البيع | `WarehouseStocks == SUM(QuantityRemaining)` (`RULE-N206`) |

## 7. ملاحظة الرفع
`docs/TASKS/INDEX.md` يحمل صفوف `TASK-069`/`070`/`072`/`075` غير المرفوعة؛ عند موافقة المالك على الرفع يُلتقط صف `TASK-076` **وحده** (`git add` للمسارات المعنية فقط — لا `git add -A` ولا `--force`) وبكومِت واحد مستقل قابل للتراجع (`RULE-N233`/`RULE-N244`).
**تحديث (2026-12-23):** نُفِّذ العزل المعتمد (`RULE-N240`) — الكومِت `ec1f617` يضم 6 ملفات (3 كود + بطاقة `TASK-076` + هذا التقرير + صف `TASK-076` في `INDEX.md` فقط) وقد رُفع إلى `origin/master`؛ صفوف `TASK-069`/`070`/`072`/`075` لا تزال غير مرفوعة كما هي (§8).

## 8. اختبار المالك والاعتماد والرفع (2026-12-23)
| البند | المحتوى |
|---|---|
| نص قرار/اعتماد المالك (اقتباس حرفي) | «ارفع الان لقد قمت بالاختبار اليدوي، وهو تمام. كل شيء شغال الحمد لله» |
| نتيجة الاختبار اليدوي | ✅ ناجح — نفّذه المالك على قائمته (§6) وأقرّه |
| الكومِت | `ec1f617` — `feat(desktop): add expiry filter and FEFO/FIFO ordering to batches screen (TASK-076)` |
| نطاق الرفع | `origin/master` — `dbecf31..ec1f617` (6 ملفات: 3 كود + البطاقة + التقرير + صف `TASK-076` في `INDEX.md`) |
| حالة التزامن | `master...origin/master` متزامن — `git push origin master` أعاد `Everything up-to-date` |
| الاعتماد النهائي | ✅ مقبول — المهمة مغلقة (`CLOSED`) |
| المؤجَّل الباقي | Minor #1 (تعارض فلاتر «بلا تاريخ» UX — قرار المالك: **أجّله**) · Minor #2 (تجميلي: تعليق XML لـ`_ClearFilterInputs`) — يبقيان مؤجَّلين |

**لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)**
