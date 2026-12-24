# TASK-082 — S07: سندات القبض — frmCRUDCustomerReceiptsMaster

> سجل الشريحة **S07** التابع للسجل الرئيسي `docs/TASKS/TASK-082-pre-release-audit.md` — صفحة واحدة إلى صفحتين (وفق `AGENTS.md` §2.53 · `RULE-N256`…`RULE-N258`).
> **الوضع:** `AUDIT` — شريحة واحدة/محادثة · **بلا اختبارات آلية** (`RULE-N115`/`RULE-N117`) · **بلا تعديل هيكل/ترحيل** (`RULE-N216`).

| الحقل | القيمة |
|---|---|
| الشريحة | `S07` — سندات القبض (`frmCRUDCustomerReceiptsMaster`) |
| المهمة الأم | `TASK-082` |
| النوع | **M** |
| الحالة | `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) — بانتظار اختبار المالك اليدوي |
| النطاق | إنشاء · تعديل مسودة · ترحيل · تخصيص للفواتير · إلغاء · قائمة وتصفية · وضع تجريبي (Mock) |
| الحكم النهائي | **مقبول — 0 Blocker · 0 Major · 0 Minor مفتوح** |
| شهادة `mock-qa` | **مؤهل للمراجعة (Mock-ready)** |
| البناء | **`0 Error(s) / 123 Warning(s)`** |
| commit | `—` (لم يُرفع بعد) |
| التاريخ | 2026-12-24 |
| شجرة العمل | Worktree مستقل من `master` عند `f6a9d52`: `C:\Users\ALlahabi\.local\share\opencode\worktree\284ce5\s07-customer-receipts-audit` |
| المشروع الرسمي | `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System` |

## 1. الهدف

فحص شريحة **سندات القبض** من الألف إلى الياء — الشاشة `frmCRUDCustomerReceiptsMaster` بكل عملياتها: الإنشاء · تعديل المسودة · الترحيل · تخصيص السند للفواتير · الإلغاء · القائمة والتصفية · الوضع التجريبي — وتوثيق العيوب والإصلاحات والبناء والمراجعة النهائية، تمهيداً لاختبار المالك اليدوي ثم سؤال الرفع.

## 2. الملفات المتغيرة (12 ملفاً — القائمة المغلقة)

| # | الملف | # | الملف |
|---|---|---|---|
| 1 | `SalesSystem/SalesSystem.DTO/Requests/CustomerReceiptRequests.cs` | 7 | `SalesSystem/SalesSystem.Desktop/Services/Direct/DirectCustomerReceiptService.cs` |
| 2 | `SalesSystem/SalesSystem.Models/CustomerReceipt.cs` | 8 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockCustomerReceiptDesktopService.cs` |
| 3 | `SalesSystem/SalesSystem.Business/Interfaces/Services/ICustomerReceiptService.cs` | 9 | `SalesSystem/SalesSystem.Desktop/Services/Mock/MockCustomerReceiptsData.cs` |
| 4 | `SalesSystem/SalesSystem.Business/Services/CustomerReceiptService.cs` | 10 | `SalesSystem/SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.cs` |
| 5 | `SalesSystem/SalesSystem.DataAccess/Configurations/CustomerReceiptConfiguration.cs` | 11 | `SalesSystem/SalesSystem.Desktop/Screens/CustomerReceipts/Forms/frmCRUDCustomerReceiptsMaster.Designer.cs` |
| 6 | `SalesSystem/SalesSystem.Desktop/Services/Interfaces/ICustomerReceiptDesktopService.cs` | 12 | `SalesSystem/SalesSystem.Desktop/Screens/CashBoxes/Forms/frmListCashBoxTransactions.cs` — سطر واحد بموافقة المالك: `GetAllAsync()` بدل `includeInactive: true` |

**خارج النطاق:** `docs/MOCK-COVERAGE.md` · `docs/TASKS/INDEX.md` · `docs/TASKS/ACTIVE.md` · `AGENTS.md` · `.opencode/**` · الترحيلات · الاختبارات الآلية.

## 3. ملخص الفحص الأول

- **`code-reviewer`:** `0 Blocker · 8 Major · 12 Minor`.
- **Security Pass:** `0 Blocker · 1 Major (مكرر D-06) · 1 Minor`.
- **`mock-qa`:** `مؤهل جزئياً — تكافؤ الرفض ناقص`.

### 3.1 العيوب الكبرى التي أُغلقت

| المعرّف | العيب | الإصلاح |
|---|---|---|
| M01 | مرشّح الاستعلام يخفي الملغى | أُزيل `HasQueryFilter` |
| M02 | تاريخ السند يُهمل | أُضيف `ReceiptDate` للطلب + تاريخ محلي `.Date` بلا UTC |
| M03 | الـBLL يسمح بتخفيض المبلغ تحت التخصيصات | حارس في `CustomerReceipt.Update` |
| M04 | تكافؤ الرصيد | أُزيل فحص رصيد الـMock الخاطئ؛ البيع المقدّم مسموح |
| M05 | `IsActive` للتخصيصات `false` في BLL | صار `true` + `InvoiceNo` من `Applications.SalesInvoice` |
| M06 | حذف نهائي `DeleteAsync` في BLL | أُزيل من العقد والتنفيذ — `RULE-004` |
| M07 | تواريخ بذور Mock ثابتة (سبتمبر) | صارت نسبية `WithinThisMonth` داخل الشهر الحالي |
| M08 | فحص تكرار رقم السند مع الفهرس الفريد | صار يرى الملغى بعد إزالة الفلتر + رسالة عربية |
| M09 | التخصيص غير موجود في العقد/Direct/Mock/الشاشة | أُضيف `AddApplicationAsync` + `gbAllocations`/`dgvAllocations` + تحميل فواتير العميل عبر `ISalesInvoiceDesktopService` + عدّاد متاح |
| M10 | حرّاس الحقول الإلزامية/الوجود في Mock | أُضيفت مع تكافؤ الرسائل |

### 3.2 الـMinor المغلقة

`includeInactive` أُزيل من `GetAllAsync` · `IsActive` للسند `true` في BLL · حذف معالج `gbDocument_Enter` الميت · `userId` (يثبته `DbContext.StampAuditUserNames` — ليس عيباً) · انتظار `DocumentNumberHelper.LoadNextAsync` · اختصارات F3/F4/Delete وتلميحات · `txtNotes` `MaxLength=500` · `UtcNow` → تاريخ محلي · `Esc` يؤكد قبل فقد التعديلات · `Direct.PostAsync` يعيد `Result` بلا إعادة قراءة · تعليق البذور · اختيار طريقة الدفع `cmbPaymentMethod` من `DocumentTextHelper.PaymentMethodOptions` · سند مسودة `1006` مخصّص لاختبار الحدّ · صيغة ألوان `RULE-N204` للأسطر الجديدة · تعليق رأس العقد · إعادة قراءة DTO بعد Create/Update لملء الأسماء · ترتيب رفض `UpdateAsync` موحّد (الحالة `Draft` أولاً).

## 4. التحقق والبناء

- **أمر البناء** (من مجلد `SalesSystem` تحت المسار الرسمي):
  `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts --no-incremental --nologo -v:minimal`
- **النتيجة:** `123 Warning(s) / 0 Error(s)`.
- **فحوص AUDIT:**
  - **DI مستوفى:** `Program.cs` — Mock `:95` · Direct `:130` · BLL `:195` · الشاشة `:322` · `ISalesInvoiceDesktopService` `:108/:143` · `IDocumentSequenceDesktopService` `:97/:132`.
  - **تواريخ بذور Mock مستوفاة:** `WithinThisMonth` + `DateTime.Today` داخل [بداية الشهر الحالي ← اليوم].

## 5. المراجعة النهائية

| المراجع | الحكم |
|---|---|
| `code-reviewer` (بعد إصلاح الـMajor ثم بعد إغلاق الـ5 Minor) | **`0 Blocker · 0 Major · 0 Minor مفتوح`** |
| Security Pass (سابق) | `0 Blocker · 0 Major · 0 Minor` |
| `mock-qa` (بعد الإصلاح) | **مؤهل للمراجعة (Mock-ready)** |

## 6. ملاحظات وديون (غير مانعة)

- أسطر الألوان القديمة في المصمّم على النمط المختصر — **دَين سابق** (الأسطر الجديدة فقط التزمت `RULE-N204`).
- `docs/MOCK-COVERAGE.md` يحتاج تحديثاً لاحقاً: تصحيح اسم الشاشة إلى `frmCRUDCustomerReceiptsMaster` + ملاحظة إعادة اعتماد S07 (2026-12-24) — لم يُعدَّل هنا لأن التوثيق المسموح لهذه الشريحة ملفها فقط.
- `CustomerReceipts` لا موافقة مكتوبة في §7 — **الباك-إند مجمّد وفق `RULE-N177`**.
- ملاحظات `mock-qa` غير المانعة: اختلاف أسماء الصندوق في بذور Mock عن `MockData` (فرق عرض) · `AllocatedTotalOf` في Mock بلا فلتر `IsActive` (لا فرق حالياً) · التحقق من EF reread والعرض البصري/التفاعل يحتاج اختبار المالك.

## 7. قائمة الاختبار اليدوي (عربية — وضع التجربة بلا قاعدة بيانات)

| # | الخطوة | النتيجة المتوقعة |
|---|---|---|
| 1 | افتح شاشة سندات القبض من القائمة (وضع التجربة) | تفتح بوضع العرض والحقول معطّلة، الشبكة تعرض 6 سندات داخل الشهر الحالي (`1001`/`1002` مرحّل · `1003`/`1005`/`1006` مسودة · `1004` ملغي) والملخص صحيح، والمفعّل «جديد/تحديث/خروج» فقط |
| 2 | «جديد» (`F2`) ثم «حفظ» بلا اختيار عميل/صندوق وبمبلغ 0 | رفض عربي فوري «يرجى اختيار العميل.»/«يرجى اختيار الصندوق.» مع ✗ وومضة، و«المبلغ يجب أن يكون أكبر من صفر.» ولا يُحفظ شيء |
| 3 | جديد ← العميل «شركة النور للتجارة» ← الصندوق ← المبلغ 10000 ← طريقة الدفع «شيك» ← «إضافة» | نجاح، السند الجديد مسودة ومحدَّد في الشبكة، شريط الوضع «تعديل سند قبض رقم: …»، وطريقة الدفع تظهر «شيك» |
| 4 | على سند مسودة جديد/`1006`: اختر فاتورة من «الفاتورة» وأدخل مبلغ تخصيص ثم «➕ تخصيص»؛ وجرّب مبلغاً يتجاوز مبلغ السند أو متبقي الفاتورة | الأول نجاح وظهور السطر في شبكة التخصيصات وتحديث «المخصص/غير المخصص»، والمتجاوز يُرفض برسالة عربية مناسبة |
| 5 | «ترحيل» (`F4`) ثم تأكيد؛ ثم «إلغاء المستند» (`Delete`) ثم تأكيد | بعد الترحيل الحالة «مرحّل» والحقول للعرض فقط ولا حفظ/تخصيص؛ وبعد الإلغاء الحالة «ملغي» ولا يمكن ترحيله/تعديله ويبقى ظاهراً عند التصفية «ملغي» |
| 6 | جرّب رقم سند مكرر (`1001`) في «جديد»؛ وجرّب تعديل/تخصيص سند مرحّل | رفض «رقم السند مستخدم بالفعل»؛ والتعديل/التخصيص على المرحّل ممنوع/معطّل |
| 7 | بدّل «الحالة» (الكل/مسودة/مرحّل/ملغي) وفعّل «غير المخصصة فقط» واكتب تصفية برقم السند/العميل/المبلغ، ثم `F5` ثم «مسح التصفية» | تصفية فورية (المرحّل 2، الملغى 1)، `F5` يعيد التحميل والافتراضيات، و«مسح التصفية» يمسح الأدوات فقط ويعيد النطاق الشهري |

## 8. الحالة الختامية

- **الحالة:** `AWAITING_OWNER_APPROVAL` (`awaiting-owner`) — **بانتظار اختبار المالك اليدوي ثم سؤال الرفع** (`RULE-N232`/`RULE-N244`).
- **السجل الرئيسي:** `docs/TASKS/TASK-082-pre-release-audit.md` · **مؤشر العمل النشط:** `docs/TASKS/ACTIVE.md`.
- **المرجع القانوني:** `AGENTS.md` §2.53 (`RULE-N256`…`RULE-N258`) — أحالة لا نسخ.

> **لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31).**
> **الحالة: بانتظار اختبار المالك اليدوي ثم سؤال الرفع (`RULE-N232`/`RULE-N244`).**
