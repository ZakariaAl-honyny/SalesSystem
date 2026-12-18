# TASK-064 — توحيد أرقام المستندات DocumentSequence — الشاشات والـMock

| الحقل | القيمة |
|---|---|
| رقم المهمة | `TASK-064` |
| العنوان | توحيد أرقام المستندات DocumentSequence — الشاشات والـMock |
| الحالة الحالية | `AWAITING_OWNER_APPROVAL` — التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** — **البناء واختبار المالك معلّقان** (الحالة القانونية في `INDEX.md`: `in-progress`) |
| الحالة القديمة المقابلة | `in-progress` (مؤقتاً — يبقى `in-progress` في `INDEX.md` حتى البناء/الاعتماد) |
| الحالة السابقة | `PLANNED` |
| الأولوية | عالية |
| الحساسية | حساس (حقول أرقام مستندات قابلة للتعديل عند الإنشاء · عقد Desktop جديد) |
| الموظف الأساسي | `EMP-004` — مطوّر سطح المكتب (`ui-agent`) |
| المراجع المستقل | `EMP-006` — مراجعة قراءة فقط بعد التسليم |
| منسق البطاقة (الكاتب) | `EMP-008` — منسق المهام |
| تاريخ الإنشاء | 2026-12-18 |
| آخر تحديث | 2026-12-18 |
| مسار المخرج | تقرير تسليم في المحادثة لـEMP-001 — يُسجَّل في `docs/reports/TASK-056-formula-review-register.md` §4 و`TASK-064` §11 عبر EMP-008 |

## 1. الهدف / المشكلة
إتاحة الترقيم الموحّد `D-08` في الواجهة: حقل رقم مستند قابل للتعديل عند الإنشاء فقط (للقراءة عند المرحّل/الملغي)، يُحمَّل بـ`PeekNextAsync` عند «جديد» ويُثبَّت بـ`ReserveAsync` عند الحفظ عبر الباك-إند (`TASK-063`)، مع عقد Desktop جديد وMock متكافئ وتحديث شاشات المستندات المتأثرة.

## 2. المدخلات والمراجع والملفات المسموحة (قائمة مغلقة مبدئية)
- المدخلات/المراجع:
  - `docs/reports/TASK-056-formula-review-register.md` §7 (`D-08`)
  - `docs/TASKS/TASK-063-document-sequence-backend.md` (الباك-إند — **تعتمد هذه البطاقة على اكتماله**)
  - `AGENTS.md` §2.8/§2.12 · §2.21 · §2.36…§2.40 · `RULE-N167` (تكافؤ Mock)
- الملفات المسموح لـ`EMP-004` بقراءتها/تعديلها (قائمة مغلقة **مبدئية** — تُوسَّع عبر `EMP-008` بتعديل مسجَّل بعد قياس الوكيل):
  - **Desktop/Services:** `Services/Interfaces/IDocumentSequenceDesktopService.cs` (جديد) · `Services/Direct/DirectDocumentSequenceService.cs` (جديد) · `Services/Mock/MockDocumentSequenceDesktopService.cs` (جديد)
  - `SalesSystem/SalesSystem.Desktop/Program.cs` — تسجيل الخدمة الجديدة في الفرعين فقط
  - `SalesSystem/SalesSystem.Desktop/Helpers/DocumentNumberHelper.cs` (جديد: تحقق رقم صحيح > 0 · تحميل `Peek` عند جديد · ReadOnly حسب الوضع)
  - **الشاشات:** `frmAddUpdateSalesInvoice.cs` (+Designer) — حقل قابل للتعديل بدل `lblInvoiceNo` للفاتورة والمرتجع · `frmAddUpdatePurchaseInvoice.cs` (+Designer) — الفاتورة والمرتجع · `frmCRUDCustomerReceiptsMaster.cs` (+Designer — `txtReceiptNo`) · `frmCRUDCExpensesMaster.cs` (+Designer — `txtExpenseNo`) · `frmAddUpdateInventoryAdjustment.cs` (+Designer) · `frmOpeningStock.cs` (+Designer) عند اللزوم · `frmSupplierPaymentDialog.cs` (+Designer) · `frmListSupplierPayments.cs` (+Designer)
  - **Mock المتأثرة:** `Services/Mock/MockSalesInvoiceDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockSalesReturnDesktopService.cs` · `MockPurchaseReturnDesktopService.cs` · `MockCustomerReceiptDesktopService.cs` · `MockSupplierPaymentDesktopService.cs` · `MockExpenseDesktopService.cs` · `MockInventoryAdjustmentDesktopService.cs` · `MockStocktakingDesktopService.cs` (عند اللزوم) — بحسب ما يثبته القياس
  - **إضافات سُجِّلت لإغلاق النطاق بعد التسليم:** `Services/Direct/DirectDocumentSequenceService.cs` (كان مدرجاً) · ملفات `*.Designer.cs` للشاشات المعدَّلة (`frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmCRUDCustomerReceiptsMaster` · `frmCRUDCExpensesMaster` · `frmAddUpdateInventoryAdjustment` · `frmOpeningStock` · `frmSupplierPaymentDialog` · `frmListSupplierPayments`) · `Services/Mock/MockSupplierPaymentsData.cs`
> أي ملف خارج هذه القائمة ممنوع. أي توسيع يُطلب من EMP-008 عبر EMP-001 ويُسجَّل في البطاقة قبل التنفيذ.

## 3. نطاق العمل
- **`IDocumentSequenceDesktopService` + `Direct`/`Mock` + DI (`Program.cs`)** — `PeekNextAsync` و`ReserveAsync`/الحفظ عبر الطلب وفق عقد `TASK-063`.
- **`DocumentNumberHelper` في `Helpers/`** (بيت واحد — `RULE-N169`/`N172`): تحقق رقم صحيح > 0 · تحميل `Peek` عند «جديد» · `ReadOnly` حسب الوضع (قابل للتعديل عند الإنشاء فقط).
- **تحديث الشاشات:**
  - `frmAddUpdateSalesInvoice` — إضافة حقل قابل للتعديل بدل `lblInvoiceNo` (للفاتورة والمرتجع)
  - `frmAddUpdatePurchaseInvoice` — الفاتورة والمرتجع
  - `frmCRUDCustomerReceiptsMaster` — `txtReceiptNo`
  - `frmCRUDCExpensesMaster` — `txtExpenseNo`
  - `frmAddUpdateInventoryAdjustment` · `frmOpeningStock` عند اللزوم
  - `frmSupplierPaymentDialog` / `frmListSupplierPayments`
- **تحديث Mocks لكل الخدمات المتأثرة** بالعقد نفسه (تكافؤ الرفض — `RULE-N167`).
- **العرض للقراءة فقط** لأرقام المستندات المرحّلة/الملغاة.
> **قيد حاكم:** لا تعديل `Business/**`/`Models/**`/`DataAccess/**` — إن ظهر نقص في عقد `TASK-063` يُبلَّغ لـEMP-001.
> **قيد:** `D-08` إداري مؤقت — يُوسم بذلك في التقرير حتى اعتماد المالك النهائي.

## 4. مخرج العمل المطلوب (المسار)
- تعديلات داخل الملفات المغلقة فقط
- تقرير تسليم في المحادثة لـEMP-001: قائمة الشاشات/الحقول · توقيع العقد · ما لم يُتحقق منه
- EMP-008 يسجّل التقرير في سجل المراجعة §4 و`TASK-064` §11

## 5. خارج النطاق صراحةً (ممنوع)
- `SalesSystem.Business/**` · `Models/**` · `DataAccess/**` · `DTO/**` · `Migrations/**` (ملك `TASK-063`/`EMP-005`)
- `SalesSystem.Tests/**` وأي اختبار آلي (`RULE-N115`)
- تشغيل التطبيق (المالك وحده — `RULE-N117`)
- أي ميزة جديدة أو إعادة تصميم أو إصلاح جانبي
- `AGENTS.md` و`docs/**` (الفروق تُبلَّغ لـEMP-008/EMP-001)
- `git add/commit/push` بلا موافقة مالك مكتوبة

## 6. معايير القبول القابلة للتحقق
- [ ] `IDocumentSequenceDesktopService` + `Direct` + `Mock` مسجّلة في `Program.cs` في الفرعين (`RULE-N10`)
- [ ] `DocumentNumberHelper` هو البيت الواحد للتحقق/`Peek`/`ReadOnly` — لا نسخ داخل الشاشات
- [ ] كل شاشة مذكورة تُحمّل الرقم المتوقع عند «جديد» (بلا استهلاك) وتُرسل الرقم المُدخل عند الحفظ
- [ ] الرقم قابل للتعديل عند الإنشاء فقط، وللقراءة فقط عند المرحّل/الملغي؛ ورفض رقم غير صحيح/≤ 0 برسالة عربية
- [ ] Mocks متأثرة محدَّثة ومتكافئة مع العقد والرفض
- [ ] بناء `dotnet build .\SalesSystem.slnx` = **0 Errors** (ينفّذه المسؤول عن أمر البناء حسب صلاحيته — وإلا يُبلَّغ للمالك)
- [ ] **0 Blocker** في مراجعة `EMP-006` المستقلة
- [ ] صفر ملفات خارج القائمة المغلقة (§2) وسجل التسليم يذكر الأدلة
- [ ] لم تُشغَّل اختبارات آلية/تطبيق، ولا ترحيلات، ولا commit/push (إلا بتفويض مالك مكتوب)

## 7. المراجعة والموافقة
| السؤال | القيمة |
|---|---|
| هل يلزم QA مستقل (`EMP-006`)؟ | نعم — مراجعة قراءة فقط |
| هل المهمة حساسة؟ | حساس — أرقام مستندات مالية/مخزنية في الواجهة |
| هل يلزم مراجعة بشرية من المالك؟ | نعم |
| هل يلزم اعتماد مالك مكتوب قبل `DONE`؟ | نعم |
| هل يُسمح بأمر shell؟ | `dotnet build` فقط للمتخصص المسؤول حسب بطاقته |
| هل يُسمح بـcommit/push؟ | لا (افتراضياً) — موافقة المالك المكتوبة مطلوبة أولاً |

## 8. قرار المالك / الاقتباس الحرفي (عند وجود قرار أو موافقة)
> **التاريخ:** 2026-12-18
> **نص قرار المالك (اقتباس حرفي):** «نفذ» (أمر المالك بإنشاء `TASK-063`…`TASK-066` وسجل القرارات `D-08` و`R-1`…`R-15` — سجل المراجعة §7)
> **نطاق القرار:** توحيد أرقام المستندات `DocumentSequence` وفق `D-08` في الشاشات والـMock (حقل قابل للتعديل عند الإنشاء فقط · `Peek` عند جديد · `Reserve` عند الحفظ).
> **سجّله:** EMP-008 (من رسالة المالك/EMP-001)

## 9. سجل الحالة والتغييرات
| التاريخ | من | إلى | بواسطة | السبب / المرجع |
|---|---|---|---|---|
| 2026-12-18 | — | `PLANNED` | EMP-008 | إنشاء البطاقة بأمر المالك «نفذ» (2026-12-18) — تعتمد على اكتمال `TASK-063` |
| 2026-12-18 | `PLANNED` | `AWAITING_OWNER_APPROVAL` | EMP-008 | التسليم مُنجَز + مراجعتان مستقلتان + تحقق `EMP-006` النهائي (0B/0M/12 مغلق) — **البناء واختبار المالك معلّقان** |

## 10. سجل المراجعة والاعتماد
| التاريخ | المرحلة | الفاعل | النتيجة | ملاحظات / مرجع التقرير |
|---|---|---|---|---|
| 2026-12-18 | تنفيذ وإغلاق ملاحظات المراجعة (موجات 3/4) | EMP-004 + مراجعة EMP-006 | ✅ أُغلقت كل الـMajor/Minor — تحقق `EMP-006` النهائي **0 Blocker / 0 Major / 12 مغلق** | Minorان متبقيان خارج البنود سُجِّلا في سجل المراجعة §7 · البناء واختبار المالك معلّقان |

## 11. سجل التسليم (يُحدَّث من تقرير الموظف)
| البند | المحتوى |
|---|---|
| ما أُنجز | `TASK-064` (شاشات/خدمة Desktop/Mock للترقيم الموحّد) — سُلِّمت مع موجة `TASK-063`…`TASK-066` · مراجعتان مستقلتان (0B/3M/6m و0B/2M/8m) · أُغلقت كل الـMajor/Minor · تحقق `EMP-006` النهائي **0B/0M/12 مغلق** |
| الملفات المتغيرة | الشاشات والخدمة/الـMock كما في §2 + **إضافات سُجِّلت في §2:** `DirectDocumentSequenceService.cs` · ملفات `*.Designer.cs` المعدَّلة · `MockSupplierPaymentsData.cs` |
| ما تم التحقق منه (بالأمر/المخرج) | مراجعات `EMP-006` (قراءة فقط) — لا مخرج بناء من EMP-008 |
| ما لم يُتحقق منه | **البناء لم يُشغَّل بعد** (معلّق) · **اختبار المالك** · اعتماد المالك النهائي لـ`D-08` |
| المخاطر / العوائق المفتوحة | Minorان متبقيان خارج البنود (سجل المراجعة §7) · البناء معلّق |
| رابط/مرجع تقرير QA (إن وُجد) | تحقق `EMP-006` النهائي — 0B/0M/12 مغلق |
| مرجع تقرير EMP-008 ذي الصلة | `docs/reports/TASK-056-formula-review-register.md` |

## 12. ملاحظات وروابط
- البطاقة الأم: `docs/TASKS/TASK-056-mvp-formula-review-and-fixes.md`
- المصدر (الباك-إند): `docs/TASKS/TASK-063-document-sequence-backend.md`
- السجل: `docs/reports/TASK-056-formula-review-register.md` (§7 `D-08`)
