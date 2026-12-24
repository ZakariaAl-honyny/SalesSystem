# TASK-082 — S01 — سندات صرف الموردين (`frmCRUDSupplierPaymentsMaster`)

> سجل الشريحة **S01** التابع للسجل الرئيسي `docs/TASKS/TASK-082-pre-release-audit.md` — صفحة واحدة (وفق `AGENTS.md` §2.53 · `RULE-N257`/`RULE-N258`).
> **الوضع:** `AUDIT` — شريحة واحدة/محادثة.

| الحقل | القيمة |
|---|---|
| الشريحة | `S01` — سندات صرف الموردين |
| الشاشة | `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` (+ `.Designer.cs`/`.resx`) |
| النوع | **L** — شريحة فحص واحدة في محادثة واحدة |
| خط الأساس | commit `4508079` — الفرع `master` |
| المسار الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |
| الحالة | `DONE` (المقابلة: `closed`) |
| الحكم النهائي | **مقبول — 0 Blocker · 0 Major مفتوح** (Minor موثقة) + بناء `0 Error(s) / 123 Warning(s)` + `code-reviewer` مقبول 0/0/0 + `mock-qa` مؤهل للمراجعة |
| اختبار المالك اليدوي | اجتاز اختبار المالك اليدوي للخطوات الـ7 (2026-12-24) — لا اختبار آلي |
| commit | `4736691` — `fix(S01): audit supplier payments screen and fix UI/DTO/Mock gaps` (الفرع `master` — مرفوع إلى `origin`) |
| تاريخ التوثيق | 2026-12-24 |
| كاتب السجل | `EMP-008` — منسق المهام |

## 1. الهدف

فحص شريحة **سندات صرف الموردين** من الألف إلى الياء — الشاشة `frmCRUDSupplierPaymentsMaster` بكل عملياتها: إنشاء · ربط فاتورة الشراء · إلغاء · قائمة/تصفية · منتقي · أثر مالي/تقارير · Mock — وتوثيق العيوب والإصلاحات والبناء والمراجعة النهائية، تمهيداً لاختبار المالك اليدوي ثم الرفع.

## 2. النطاق والقائمة المغلقة

- **داخل الشريحة (فحص):** `frmCRUDSupplierPaymentsMaster` (`.cs` · `.Designer.cs` · `.resx`) · عقد `ISupplierPaymentDesktopService` · `MockSupplierPaymentDesktopService`/`MockSupplierPaymentsData` · `SupplierPaymentDtos` · BLL `SupplierPaymentService` · DataAccess/التقارير المرتبطة · تسجيل DI في `Program.cs`.
- **الملفات المعدَّلة فعلياً (4 ملفات فقط — القائمة المغلقة للإصلاح):**
  1. `SalesSystem/SalesSystem.DTO/SupplierPaymentDtos.cs`
  2. `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.cs`
  3. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSupplierPaymentsData.cs`
  4. `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSupplierPaymentDesktopService.cs`
- **خارج النطاق:** أي ملف آخر (بند `B-01`/`B-02` باك-إند خارج تفويض UI/DTO/Mock — لم يُلمس) · `docs/MOCK-COVERAGE.md` · `docs/TASKS/INDEX.md` · `AGENTS.md` · `.opencode/**` · الترحيلات · الاختبارات الآلية.

## 3. نتائج الفحص

- **`code-reviewer`** (قراءة فقط) — فحص ساكن للشريحة وكشف العيوب `S01-01`…`S01-10` + `G-01`/`G-02` + ملاحظتي الباك-إند `B-01`/`B-02`.
- **`mock-qa`** (قراءة فقط) — تدقيق تغطية الـMock وتكافؤ الرفض ومدى البذور؛ الملاحظات المتبقية `S01-M1`…`S01-M4`.
- **تحقق المدير** — BLL/DataAccess/التقارير المرتبطة + تسجيل DI.

## 4. جدول العيوب وحالتها

| المعرّف | الخطورة | الوصف | الحالة |
|---|---|---|---|
| `S01-01` | Major | `SupplierPaymentDto.PaymentTypeDisplay` خاطئة | ✅ أُصلحت (حُذفت) |
| `S01-02` / `G-01` | Major | بذور Mock خارج المدى الافتراضي | ✅ أُصلحت (تواريخ نسبية داخل الشهر الحالي) |
| `S01-03` | Major | سباقات `async` في الشاشة | ✅ أُصلحت (حارس `_isSaving` موحّد) |
| `S01-04` | Minor | ازدواج فحص رقم السند | ✅ أُصلحت (بقي في `btnSave_Click`) |
| `S01-05` | Minor | `SetError` محلي للمورد | ✅ أُصلحت (حُذف) |
| `S01-06` | Minor | فشل Load يترك الحقول مفعّلة | ✅ أُصلحت (`_ApplyModeState()` في `finally`) |
| `S01-07` | Minor | `Normalize` يقلب `Status` | ✅ أُصلحت (يملأ `StatusName` فقط من `DocumentTextHelper.StatusText`) |
| `S01-08` | Minor | `GridFormat` ميت | ✅ أُصلحت (حُذف `ApplyColumn` الميت) |
| `S01-09` | Minor | فحص `_allPayments` بدل `_filteredPayments` | ✅ أُصلحت (`_ReloadAndSelectAsync` يفحص `_filteredPayments`) |
| `S01-10` | Minor | `UtcNow` | موثّق — أُبقي كما هو (Minor متبقٍ `S01-M3`) |
| `G-02` | Minor | لا بذرة لسند ملغى/مرتبط | ✅ أُصلحت (سند ملغى 2002 + ربط 2001 بفاتورة 5001) |
| `B-01` | Minor (باك-إند) | لا تحقق صندوق في BLL | ⏳ مؤجّل — باك-إند خارج تفويض UI/DTO/Mock |
| `B-02` | Minor (باك-إند) | حذف الصندوق لا يرى السندات الملغاة | ⏳ مؤجّل — باك-إند خارج تفويض UI/DTO/Mock |
| `G-03` | Minor | توحيد نص الحالة عبر الطبقات («مرحّل/مرحل») | ⏳ مؤجّل — مهمة مستقلة |

> **الملاحظات المتبقية من `mock-qa` (Minor — غير حاجزة):** `S01-M1` عدّ حالات الرفض (12 حارساً + 2 catch) · `S01-M2` قبول مورد/صندوق غير نشط في Mock · `S01-M3` `UtcNow` · `S01-M4` فرق نص «مرحّل/مرحل».

## 5. الإصلاحات والملفات (4 ملفات)

| # | الملف | التغيير |
|---|---|---|
| 1 | `SalesSystem/SalesSystem.DTO/SupplierPaymentDtos.cs` | حذف `PaymentTypeDisplay` (`S01-01`) |
| 2 | `SalesSystem/SalesSystem.Desktop/Screens/Payments/Forms/frmCRUDSupplierPaymentsMaster.cs` | حارس `_isSaving` موحّد (Load/Refresh/GridClick/Save/Cancel) · إزالة ازدواج فحص رقم السند (بقي في `btnSave_Click`) · حذف `SetError` المحلي للمورد · `_ApplyModeState()` في `finally` التحميل · حذف `ApplyColumn` الميت · `_ReloadAndSelectAsync` يفحص `_filteredPayments` |
| 3 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSupplierPaymentsData.cs` | تواريخ نسبية داخل الشهر الحالي (`DaysAgo` مقصوصة عند بداية الشهر) · سند ملغى `2002` (مورد 4، 15,000) · ربط سند `2001` بفاتورة `5001` (`Id=1`) دون تغيير إجمالي السندات/رصيد المورد · تحديث التعليقات |
| 4 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockSupplierPaymentDesktopService.cs` | `Normalize` يملأ `StatusName` فقط من `DocumentTextHelper.StatusText` دون قلب `Status` · لا تغيير في نصوص الحالة/الرفض/`UtcNow` |

**أرقام البذور بعد الإصلاح:**

| البند | القيمة |
|---|---|
| السندات | 4 — `2001` مرحّل مرتبط بفاتورة `5001` (45,000) · `2002` ملغى (15,000) · `2004` مرحّل (45,000) · `2005` مرحّل اليوم (20,000) |
| إجمالي المرحّل | 110,000 |
| رصيد المورد 1 | 10,000 |
| رصيد المورد 4 | 7,500 |
| فاتورة 5001 | مدفوع 45,000 / متبقي 75,000 |
| رقم السند التالي | 2006 |

## 6. البناء والتحقق

- **أمر البناء** (من مجلد `SalesSystem` تحت المسار الرسمي):
  `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal`
- **النتيجة:** **0 Error(s) / 123 Warning(s)**.
- **DI متحقق:** `Program.cs:113` (Mock) · `:148` (Direct) · `:217-218` (BLL) · `:325` (الشاشة).

## 7. المراجعة النهائية

| المراجع | الحكم |
|---|---|
| `code-reviewer` | **مقبول — 0 Blocker · 0 Major · 0 Minor** + Security Pass 0/0/0 |
| `mock-qa` | **مؤهل للمراجعة (Mock-ready)** — مع ملاحظات Minor متبقية `S01-M1`…`S01-M4` |

**الحكم النهائي للشريحة:** `0 Blocker · 0 Major مفتوح` + بناء 0 Errors (مع Minor مؤجلة موثقة أعلاه).

## 8. المخاطر / المؤجل

- `B-01` (لا تحقق صندوق في BLL) و`B-02` (حذف الصندوق لا يرى السندات الملغاة) — **باك-إند** خارج تفويض UI/DTO/Mock.
- `S01-M1`…`S01-M4` — Minor متبقية في الـMock/النص.
- `G-03` — توحيد نص الحالة عبر الطبقات.
- **فجوتان في تعليمات الوكلاء:** (1) DI في القائمة المغلقة · (2) شرط مدى تواريخ البذور — إضافة إلى **بروتوكول بطاقة تحديد المهمة وبطاقة مراجعة الرفع** — كلها مؤجلة لمهمة مستقلة عبر `agent-maintainer` بعد S01.

## 9. قائمة الاختبار اليدوي (عربية — مسؤولية المالك)

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | افتح `frmCRUDSupplierPaymentsMaster` (وضع Mock) | ظهور السندات الأربعة: 2001 مرتبط بفاتورة 5001 (45,000) · 2002 ملغى (15,000) · 2004 (45,000) · 2005 بتاريخ اليوم (20,000) |
| 2 | راجع أرقام الملخص والأرصدة | إجمالي المرحّل 110,000 · رصيد المورد 1 = 10,000 · المورد 4 = 7,500 · فاتورة 5001: مدفوع 45,000 / متبقي 75,000 · رقم السند التالي 2006 |
| 3 | أنشئ سند صرف جديد (مورد + صندوق + مبلغ) واربطه بفاتورة شراء ثم احفظه | حفظ ناجح برسالة عربية · ظهور السند بالرقم 2006 · تحديث الشبكة والملخص والأرصدة |
| 4 | ألغِ سنداً مرحّلاً | تحوّل حالته إلى «ملغى» وظهوره ضمن السندات مع عكس أثره في الملخص/الرصيد |
| 5 | جرّب الرفض: حفظ بلا مورد/صندوق/مبلغ (أو برقم سند مكرر) | رسالة عربية واضحة + بقاء التركيز على الحقل الناقص / منع التكرار |
| 6 | استخدم التصفية (`cbFilterBy` + البحث) ثم «مسح التصفية» ثم «تحديث» | تصفية فورية · مسح التصفية يعيد الشبكة بلا إعادة تحميل · «تحديث» يعيد التحميل ووضع العرض |
| 7 | افتح منتقي المورد/الفاتورة واختر عنصراً | عودة الاختيار للشاشة بشكل صحيح بلا تكرار أو سباق تحديث |

> **نتيجة الاختبار اليدوي (2026-12-24):** اجتاز المالك الخطوات الـ7 كلها — نصّه: «تم الاختبار اليدوي الآن كل شيء تمام» — **لا اختبار آلي** (`RULE-N115`/`RULE-N117`). والملاحظات المؤجلة (`B-01`/`B-02` · `S01-M1`…`S01-M4` · `G-03` · فجوتا التعليمات/البروتوكول لمهمة مستقلة) تبقى كما هي في §4 و§8.

## 10. الحالة وسجل التغييرات

| التاريخ | الحالة | بواسطة | السبب / المرجع |
|---|---|---|---|
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) | EMP-008 | اكتمال فحص S01 + إصلاحات الـ4 ملفات + بناء 0 Errors + مراجعة نهائية مقبولة — بانتظار موافقة المالك على الاختبار اليدوي والرفع (`commit`: `—`) |
| 2026-12-24 | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) → `DONE` (`closed`) | EMP-008 | نجاح اختبار المالك اليدوي للخطوات الـ7 («تم الاختبار اليدوي الآن كل شيء تمام») + رفع الإصلاح — `commit`: `4736691` (`fix(S01): audit supplier payments screen and fix UI/DTO/Mock gaps`، الفرع `master` مرفوع إلى `origin`) — الحكم النهائي: `0 Blocker · 0 Major مفتوح` + بناء `0 Error(s) / 123 Warning(s)` |

## 11. ملاحظات وروابط

- السجل الرئيسي: `docs/TASKS/TASK-082-pre-release-audit.md` · مؤشر العمل النشط: `docs/TASKS/ACTIVE.md`.
- المرجع القانوني: `AGENTS.md` §2.53 (`RULE-N256`…`RULE-N258`) — أحالة لا نسخ.

> **لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**
