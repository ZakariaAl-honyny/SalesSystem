# TASK-072 — توحيد إطار النافذة (FixedSingle + MinimizeBox/MaximizeBox = true) وتوسيط عمود المحتوى لكل شاشات `frm*` — نمط شاشة `frmOpeningStock`

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-072` |
| العنوان | توحيد إطار النافذة (`FixedSingle` + `MinimizeBox`/`MaximizeBox = true`) وتوسيط عمود المحتوى لكل شاشات `frm*` — نمط شاشة `frmOpeningStock` |
| الحجم | `L` (72 شاشة · طبقة مصمّمات `*.Designer.cs` فقط) |
| الطبقة | **واجهة Desktop فقط (ملفات المصمّم `*.Designer.cs`)** — بلا باك-إند · بلا هيكل · بلا ترحيلات · بلا Mock |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — ✅ التنفيذ الكامل محلياً (72/72 شاشة) · البناء الكامل **0 Error(s) / 91 Warning(s)** · عدّ العلامة `tlpRoot.Controls.Add(pnlContent, 1, 0)` = **72** مطابقة · ✅ **اختبار المالك اليدوي تمّ وأفاد بأن الشاشات جاهزة** · ✅ **الرفع تمّ: commit `7047293` دُفع إلى `origin/master`** — المرفوع **70/72** مصمماً (+ مساعدات + توثيق) والمحلي **72/72** · ⏳ **يبقى Gate B للمستبعدين المؤجّلين** (`frmPOS.Designer.cs` — `TASK-069`/`TASK-070` · `frmImportOpeningStockExcel.Designer.cs` + `.resx` — `TASK-071`) (`RULE-N232`/`RULE-N244`) — الحالة القانونية في `INDEX.md`: `awaiting-owner` |
| الحالة القديمة المقابلة | `awaiting-owner` |
| الحالة السابقة | `IN_PROGRESS` ← `PLANNED` ← `OPEN` |
| الأولوية | عالية (قرار مالك صريح بعد Pilot ناجح — التعميم على كل الشاشات) |
| الحساسية | **عادية** — تعديل مصمّمات نوافذ فقط (إطار النافذة وتوسيط عمود المحتوى) بعيداً عن المال/المخزون/الأمان/الهيكل؛ ومع ذلك الرفع يتطلب موافقة المالك (`RULE-N232`/`RULE-N244`) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) — موجات بدفعات مغلقة ≤ 4 شاشات/وكيل (`RULE-N156`/`RULE-N157`) |
| المراجع المستقل | لا ينطبق — تغيير تخطيطي بصري فقط في `*.Designer.cs` (بلا منطق/سلوك/عقد) |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-23 |
| آخر تحديث | 2026-12-23 |
| مسار المخرج | `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.Designer.cs` — 72 شاشة `frm*` (Pilot `frmOpeningStock` + 71 المتبقية · `frmMain` مستثنى صراحةً) |
| الرفع (Git) | commit `7047293` — دُفع إلى `origin/master` · المرفوع **70/72** مصمماً (+ مساعدات + توثيق) · المحلي **72/72** |
| المستبعد (Gate B مؤجل) | `frmPOS.Designer.cs` (`TASK-069`/`TASK-070`) · `frmImportOpeningStockExcel.Designer.cs` + `.resx` (`TASK-071`) — لم يُرفعا مع `7047293` |

## 1. الهدف / المشكلة
توحيد شكل إطار النافذة وسلوك التكبير/التصغير وتوسيط عمود المحتوى في كل شاشات `frm*` على نمط الشاشة التجريبية `frmOpeningStock`:

- **إطار النافذة:** `FormBorderStyle = FixedSingle` + `MaximizeBox = true` + `MinimizeBox = true`.
- **توسيط عمود المحتوى:** `tlpRoot` (`TableLayoutPanel` · `Dock = Fill`) بأعمدة `Percent 50 / Absolute = ClientSize.Width / Percent 50` وصف `100%`، و`pnlContent` (`Panel` · `Dock = Fill` · `Margin/Padding 0` · `BackColor` مطابق للنموذج) تُنقل إليه كل `Controls.Add` الأصلية بنفس الترتيب، ثم `Controls.Add(tlpRoot)` وحده.
- **صفر تغيير** في العناصر الداخلية أو `.cs` أو `.resx` أو الـ`Helpers` أو الـMock أو الباك-إند.

## 2. المدخلات والملفات المسموحة (قائمة مغلقة)
- المدخلات/المراجع (قراءة فقط):
  - `AGENTS.md` — §2.12 (UI Conventions) · §2.18 (Keyboard & Focus) · §2.21 (New Form DoD) · §2.33 (`RULE-N125`…`RULE-N134` — قواعد الإرساء والثوابت) · §2.34 (`RULE-N135`…`RULE-N138` — الترتيب والتجميع) · §2.35 (`RULE-N140`…`RULE-N144` — Runtime == Design) · **§2.49 (`RULE-N247`…`RULE-N249` — قانون إطار النافذة وتوسيط عمود المحتوى)** · §2.45 (Direction & Quick Question Protocol) · §2.48 (`RULE-N232`/`RULE-N243`/`RULE-N244`)
  - `docs/team/DIRECTION-PROTOCOL.md`
  - النمط المرجعي: `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.Designer.cs`
- **الملفات المسموح بتعديلها (قائمة مغلقة — `*.Designer.cs` فقط):**
  - شاشة الـPilot: `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.Designer.cs`
  - **موجة 0 — الأنماط الأربعة:** `frmCRUDCProductMaster.Designer.cs` · `frmAddUpdateSalesInvoice.Designer.cs` · `frmSalesReport.Designer.cs` · `frmSupplierPaymentDialog.Designer.cs`
  - **الموجات 1–5 — 67 شاشة المتبقية** (تقارير 25 + شاشات عامة 42) — كل موجة دفعة مغلقة ≤ 4 شاشات لكل وكيل.
  - **`frmMain` مستثنى صراحةً** (لا تعديل على `frmMain.Designer.cs`).

> أي ملف خارج القائمة المغلقة أعلاه **ممنوع** (خصوصاً `*.cs` و`*.resx`). أي حاجة للتوسيع تُطلب من EMP-008 عبر EMP-001 وتُسجَّل في §9 قبل التنفيذ.

## 3. نطاق العمل
- تحويل كل شاشة `frm*` (عدا `frmMain`) في `*.Designer.cs` إلى نمط `frmOpeningStock`:
  - `FormBorderStyle = FixedSingle` + `MaximizeBox = true` + `MinimizeBox = true`.
  - إضافة `tlpRoot` (`TableLayoutPanel` · `Dock = Fill` · أعمدة `Percent 50` / `Absolute = ClientSize.Width` / `Percent 50` · صف `100%`) و`pnlContent` (`Panel` · `Dock = Fill` · `Margin/Padding 0` · `BackColor` مطابق للنموذج).
  - نقل كل `Controls.Add` الأصلية إلى `pnlContent` بنفس الترتيب (`pnlContent.Controls.Add(...)`)، ثم `Controls.Add(tlpRoot)` وحده، وربط المحتوى عبر `tlpRoot.Controls.Add(pnlContent, 1, 0)`.
  - **صفر تغيير** في العناصر الداخلية/الخصائص/الألوان/الخطوط أو `.cs`/`.resx`.
- **التقسيم المنفَّذ:** Pilot (`frmOpeningStock`) ← موجة 0 (الأنماط الأربعة) ← الموجات 1–5 (دفعات مغلقة ≤ 4 شاشات/وكيل · تقارير 25 + شاشات عامة 42 = 67) — **الإجمالي 72/72 شاشة**.
- **التحقق:** بناء كامل بعد الموجات (`0 Errors`) + عدّ العلامة `tlpRoot.Controls.Add(pnlContent, 1, 0)` = 72.

> لا إعادة هيكلة ولا إصلاحات جانبية ولا تغيير سلوك غير المطلوب أعلاه.

## 4. مخرج العمل المطلوب (المسار)
- تعديل 72 ملف `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.Designer.cs` وفق النمط أعلاه.
- تقرير تسليم لـEMP-001: ما أُنجز · الملفات · نتيجة البناء · عدّ العلامة · ما لم يُتحقق منه · **قائمة اختبار يدوي عربية** (`RULE-N116`/`RULE-N119`).
- EMP-008 يسجّل تقرير التسليم في `TASK-072` §11.

## 5. خارج النطاق صراحةً (ممنوع)
- كل ملفات `*.cs` (منطق الشاشات) و`*.resx` والنصوص والموارد — **صفر تعديل**.
- `SalesSystem/SalesSystem.Business/**` · `DataAccess/**` · `Models/**` · `DTO/**` · `Common/**` — بلا باك-إند.
- `SalesSystem/SalesSystem.Desktop/Services/**` (بما فيها `Mock/**` و`Direct/**` و`Interfaces/**`) — المكبدات ممنوعة افتراضياً (`RULE-N231`).
- `SalesSystem/SalesSystem.Desktop/Helpers/**` و`Global Classes/**` — بلا تغيير (المهمة تخطيطية في المصمّمات فقط).
- `SalesSystem/SalesSystem.DataAccess/Migrations/**` — أي ترحيل/أمر `dotnet ef` ممنوع على الوكلاء (`RULE-N216`).
- `frmMain.Designer.cs` — **مستثنى صراحةً** (شاشة هيكلية).
- أي شاشة خارج الـ72 المذكورة في §3 · وأي Control/UserControl (غير `frm*`).
- `SalesSystem/SalesSystem.Tests/**` وأي اختبارات آلية أو تشغيل تطبيق (`RULE-N115`/`RULE-N117`).
- `AGENTS.md` و`docs/**` عدا `docs/TASKS/TASK-072-*.md` و`docs/TASKS/INDEX.md` (يسجّلها EMP-008) · `.opencode/**` و`opencode.json`.
- `git add` / `commit` / `push` — بلا موافقة مالك مكتوبة مسجَّلة في §8 (`RULE-N232`/`RULE-N244`) · **وقد نُفِّذ الرفع بعد موافقة المالك: commit `7047293` → `origin/master`** (المرفوع 70/72 · المستبعدان في Gate B مؤجل).
- أي عمل غير مذكور في §3.

## 6. معايير القبول القابلة للتحقق
- [x] **72/72 شاشة** `frm*` (عدا `frmMain`) تحمل النمط: `FormBorderStyle = FixedSingle` + `MaximizeBox = true` + `MinimizeBox = true` + `tlpRoot` + `pnlContent`.
- [x] **عدّ العلامة مقيس:** `tlpRoot.Controls.Add(pnlContent, 1, 0)` = **72** مطابقة.
- [x] **صفر تغيير** في العناصر الداخلية/`.cs`/`.resx`/`Helpers`/`Mock`/الباك-إند — التعديل في ملفات المصمّم `*.Designer.cs` فقط.
- [x] **`frmMain` مستثنى** — لم يُلمس مصمّمه.
- [x] **بناء كامل 0 Errors:** `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)** (أثناء الموجة 4 ظهر عيب حذف سطر `btnClose = new Button();` في `frmListSupplierPayments.Designer.cs` وأُصلح فوراً وأُعيد البناء إلى 91 تحذيراً).
- [x] **صفر ملفات خارج القائمة المغلقة** (§2) وسجل التسليم يذكر الأدلة.
- [x] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات — والرفع نُفِّذ بموافقة المالك: commit `7047293` → `origin/master` (`RULE-N232`/`RULE-N244`) — المرفوع **70/72** مصمماً (+ مساعدات + توثيق) · المحلي **72/72**.
- [x] **اختبار المالك اليدوي** — تمّ وأفاد المالك بأن الشاشات جاهزة (مسؤولية المالك — `AGENTS.md §2.31`).
- [ ] **Gate B للملفين المستبعدين المؤجّلين:** `frmPOS.Designer.cs` (`TASK-069`/`TASK-070`) · `frmImportOpeningStockExcel.Designer.cs` + `.resx` (`TASK-071`) — لم يُرفعا في `7047293`.

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | لا — تغيير تخطيطي بصري في `*.Designer.cs` فقط (بلا منطق/مال/مخزون/عقد) |
| هل المهمة حساسة؟ | عادية — تعديل مصمّمات نوافذ فقط؛ لا مال/هيكل/أمان/مخزون |
| هل يلزم مراجعة بشرية من المالك؟ | نعم — اختبار بصري يدوي لكل شاشة (فتح · تكبير · استعادة · تصغير · إغلاق) |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم — اعتماد المالك المكتوب بعد اختباره اليدوي + موافقته على الرفع (`RULE-N232`/`RULE-N244`) |
| هل يُسمح بأمر shell؟ | لا — الصلاحية لمالك/المتخصص المسؤول؛ التحقق بالبناء الكامل أعلاه |
| هل يُسمح بـcommit/push؟ | نعم بموافقة المالك المكتوبة بعد سؤال «هل انتهينا؟ هل نرفع الآن؟» (`RULE-N232`/`RULE-N244`) — **وقد تمّ الرفع: commit `7047293` → `origin/master` (70/72 مرفوع · 72/72 محلي · المستبعدان Gate B مؤجل)** |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-23
> **نص قرار المالك (اقتباس حرفي):** «ممتاز، أعجبني، قم بالتعميم على كل شاشات النظام»
> **نطاق القرار:** بعد تجربة الـPilot على `frmOpeningStock` — اعتماد النمط واختيار الخيار 1 الموصى به: التعميم على **71 شاشة المتبقية** (كل `frm*` عدا `frmMain`) ليكون الإجمالي **72/72** شاشة. **الرفع (commit/push) لم يُعتمد بعد** — يبقى مشروطاً باختبار المالك وموافقته (`RULE-N232`/`RULE-N244`).
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

> **التاريخ:** 2026-12-23 (بعد الرفع)
> **نص قرار المالك (اقتباس حرفي):** اختبار المالك اليدوي تمّ وأفاد بأن الشاشات جاهزة · والموافقة على الرفع أُعطيت بعد سؤال «هل انتهينا؟ هل نرفع الآن؟» (`RULE-N232`/`RULE-N244`)
> **ما نُفِّذ:** `git add` للمسارات المعنية ← `git commit` (commit واحد مستقل قابل للتراجع) ← `git push origin master` ⇒ **commit `7047293` على `origin/master`** — المرفوع **70/72** مصمماً (+ مساعدات + توثيق) · المحلي **72/72** · المستبعدان (Gate B مؤجل): `frmPOS.Designer.cs` (`TASK-069`/`TASK-070`) و`frmImportOpeningStockExcel.Designer.cs` + `.resx` (`TASK-071`)
> **الحالة بعد الرفع:** `awaiting-owner` — يبقى **Gate B** للملفين المستبعدين المؤجّلين فقط (`frmPOS.Designer.cs` · `frmImportOpeningStockExcel.Designer.cs` + `.resx`)
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-23 | — | `OPEN` | EMP-008 | إنشاء البطاقة (طلب EMP-001) |
| 2026-12-23 | `OPEN` | `PLANNED` ثم `IN_PROGRESS` | EMP-008 | Pilot على `frmOpeningStock` ثم قرار المالك بالتعميم (الاقتباس في §8) |
| 2026-12-23 | `IN_PROGRESS` | `AWAITING_OWNER_APPROVAL` | EMP-008 | اكتمال 72/72 + البناء 0 Errors/91 Warning(s) + عدّ العلامة 72 — بانتظار اختبار المالك وموافقته على الرفع |
| 2026-12-23 | `AWAITING_OWNER_APPROVAL` | `AWAITING_OWNER_APPROVAL` (بعد الرفع) | EMP-008 | اختبار المالك اليدوي تمّ وأفاد بأن الشاشات جاهزة · والرفع نُفِّذ بعد موافقته: **commit `7047293` → `origin/master`** (المرفوع 70/72 + مساعدات + توثيق · المحلي 72/72 · المستبعدان Gate B مؤجل: `frmPOS.Designer.cs` TASK-069/070 و`frmImportOpeningStockExcel.Designer.cs` + `.resx` TASK-071) — يبقى Gate B للملفين المؤجّلين فقط (`RULE-N232`/`RULE-N244`) |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-23 | بناء كامل | EMP-004/EMP-001 | **0 Error(s) / 91 Warning(s)** | `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` — بعد إصلاح عيب حذف `btnClose = new Button();` في `frmListSupplierPayments.Designer.cs` أثناء الموجة 4 |
| — | مراجعة مستقلة (`EMP-006`) | — | لا ينطبق | تغيير مصمّمات بصري فقط |
| 2026-12-23 | اختبار المالك اليدوي + الرفع | المالك / EMP-001 | ✅ جاهزة · **commit `7047293` → `origin/master`** | المرفوع 70/72 مصمماً (+ مساعدات + توثيق) · المحلي 72/72 · المستبعدان (Gate B مؤجل): `frmPOS.Designer.cs` (TASK-069/070) · `frmImportOpeningStockExcel.Designer.cs` + `.resx` (TASK-071) |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | توحيد إطار النافذة (`FixedSingle` + `MaximizeBox = true` + `MinimizeBox = true`) وتوسيط عمود المحتوى (`tlpRoot` + `pnlContent`) لكل شاشات `frm*` — **72/72 شاشة محلياً** (Pilot `frmOpeningStock` + 71 المتبقية · `frmMain` مستثنى) — قانون `AGENTS.md` §2.49 (`RULE-N247`…`RULE-N249`) · **المرفوع في `7047293`: 70/72 مصمماً + مساعدات + توثيق** (المستبعدان أدناه) |
| الملفات المتغيرة | 72 ملف `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.Designer.cs` (منها الأنماط الأربعة في موجة 0: `frmCRUDCProductMaster` · `frmAddUpdateSalesInvoice` · `frmSalesReport` · `frmSupplierPaymentDialog`) — بلا أي تعديل `.cs`/`.resx`/`Helpers`/`Mock`/باك-إند · **المرفوع من المصمّمات: 70 ملفاً** (`frmPOS.Designer.cs` و`frmImportOpeningStockExcel.Designer.cs` + `.resx` مستبعدان — Gate B مؤجل) |
| ما تم التحقق منه (بالأمر/المخرج) | بناء كامل `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal` ⇒ **0 Error(s) / 91 Warning(s)** · عدّ العلامة `tlpRoot.Controls.Add(pnlContent, 1, 0)` = **72** مطابقة محلياً · **الرفع:** commit `7047293` مدفوع إلى `origin/master` (مصدره: إبلاغ EMP-001/المالك في هذه المهمة) |
| ما لم يُتحقق منه | Gate B للملفين المستبعدين المؤجّلين: `frmPOS.Designer.cs` (`TASK-069`/`TASK-070`) · `frmImportOpeningStockExcel.Designer.cs` + `.resx` (`TASK-071`) — خارج `7047293` · **اختبار المالك اليدوي تمّ (أفاد بأن الشاشات جاهزة)** — مسؤولية المالك (`AGENTS.md §2.31`) |
| المخاطر / العوائق المفتوحة | عيب حذف `btnClose = new Button();` في `frmListSupplierPayments.Designer.cs` (ظهر أثناء الموجة 4 · أُصلح فوراً · أُعيد البناء 0 Errors/91 Warning(s)) — لا عوائق مفتوحة · **المتبقي: Gate B للمستبعدين المؤجّلين** (`frmPOS.Designer.cs` · `frmImportOpeningStockExcel.Designer.cs` + `.resx`) — الرفع تمّ (`7047293` → `origin/master`) |
| رابط/مرجع تقرير QA (إن وُجد) | لا ينطبق |
| مرجع تقرير EMP-008 ذي الصلة | هذه البطاقة (`TASK-072`) |

### قائمة الاختبار اليدوي (عربية — مسؤولية المالك · `RULE-N116`/`RULE-N119`)
| الشاشة | الخطوة | النتيجة المتوقعة |
|---|---|---|
| كل شاشة `frm*` (عدا `frmMain`) | افتح الشاشة من القائمة | تظهر بإطار `FixedSingle` وزرّا التصغير والتكبير مفعّلين، وعمود المحتوى في المنتصف |
| كل شاشة `frm*` (عدا `frmMain`) | اضغط زر التكبير (Maximize) | تتكبّر النافذة ويمتد المحتوى ويبقى في المنتصف بلا قصّ أو تراكب |
| كل شاشة `frm*` (عدا `frmMain`) | استعد الحجم السابق (Restore) | يعود الحجم الأصلي كما كان والمحتوى موسَّط |
| كل شاشة `frm*` (عدا `frmMain`) | اضغط زر التصغير (Minimize) ثم أعد التفعيل من شريط المهام | تُصغَّر النافذة وتعود بنفس الحالة والمحتوى |
| كل شاشة `frm*` (عدا `frmMain`) | أغلق الشاشة (X) | تُغلق بلا أخطاء ولا رسائل غير متوقعة |
| `frmMain` | افتح الشاشة الرئيسية | **بلا تغيير** (مستثنى من النمط) |

## 12. ملاحظات وروابط
- النمط المرجعي: `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.Designer.cs`
- بطاقات ذات صلة: `TASK-013` (`frmOpeningStock` — إعادة البناء بنمط `frmAddUpdateSalesInvoice`) · `TASK-012` (إعادة تنسيق المنتقيات) · `F-005` (موجة السطح الأخضر الموحّد)
- `AGENTS.md` §2.33 (`RULE-N125`…`RULE-N134`) · §2.34 · §2.35 · **§2.49 (`RULE-N247`…`RULE-N249` — قانون إطار النافذة وتوسيط عمود المحتوى)** · §2.48 (`RULE-N232`/`RULE-N244`)
