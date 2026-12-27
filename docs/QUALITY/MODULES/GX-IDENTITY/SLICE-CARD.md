# GX-IDENTITY — هوية المحاكاة الحقيقية + المعرّف الحقيقي للافتراضي + عرض الـID عبر الشاشات

- **الحالة:** `Owner Approved` · **التاريخ:** 2026-12-27 · **الطبقة:** UI + Mock (لا باك-إند)
- **الاعتمادية:** G5 · G6 · G6-FU1 (`2d1cbe2` محلي)
- **القاعدة المُعتمدة:** `AGENTS.md` §2.55 · `RULE-N264`
- **الشاشات/الأهداف:** `frmPOS` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmCRUDCustomerReceiptsMaster` · `frmCRUDSupplierPaymentsMaster` · `frmCustomerStatement` · 4 تقارير طرف (`frmCustomerBalanceReport` · `frmSupplierBalanceReport` · `frmAgingReport` · `frmAccountStatementReport`) · 5 فلاتر مخزون (`frmWarehouseMovementReport` · `frmStockBalanceReport` · `frmLowStockReport` · `frmDetailedStockLedgerReport` · `frmInventoryReport`) · فلتر الصندوق في `frmCashFlowReport` · `Helpers/DefaultSelectionHelper.cs` · `Services/Mock/**` (بيانات وإعدادات) · `Program.cs`/`appsettings.json` لم يُمسّا

## قرارات المالك (2026-12-27) — نصّها الحرفي (مجزوء)
- «تمام العميلة النقدي هذا الذي قمت باختياره… نحتاج الرقم الـID حقه اللي في قواعد البيانات… نعمل عرض للـID… في بعض الأنظمة يتم عرض حق العميل… جنب الاسم… يستخدموا الرقم الـID… من أجل إن إحنا نربطه الحساب النقدي…»
- «المحاكاة يجب أن تكون واقعية… كيف نعني نحفظ الـID ولو ما نختار أي شيء؟… لازم نحفظ لو ما نختار أي عميل، نحفظ الـID ونعرضه على الشاشة قدام المستخدم… رقمه واحد… نحطه جنب الاسم حق التكست بوكس صغير… ونستخدمه في الربط في جميع الشاشات… حتى المحاكاة تكون نفس الحقيقة، نفس قواعد البيانات وID والأسماء وكل شيء… لازم يكون مطابق…»
- «وأيضاً… الصناديق إذا كانت المشكلة هذه في الصناديق أو المخازن… إحنا بنتعامل برقم الـID في قواعد البيانات. إيش يعمل لنا الاسم»
- «اعتمد… وعمم هذا القاعدة على كل الشاشات… على كل القواعد… كل الحاجات المشابهة… في جميع أنحاء النظام».

## ما نُفِّذ (ثلاثة محاور)
1. **مواءمة هوية المحاكاة مع الحقيقة:** «عميل نقدي» = Id **1** (البقية 2..8) · `MockData.DefaultCashCustomerId = 1` · «المورد الافتراضي في النظام» = Id **1** (البقية 2..6) · `MockSuppliersData.DefaultCashSupplierId = 1` · `MockSettingsDesktopService` فيه `DefaultCashCustomerId="1"` و`DefaultCashSupplierId="1"` + تحقق ≥0 بنص `قيمة '{key}' يجب أن تكون رقماً صحيحاً موجباً` (مطابق `StoreSettingsService`) · بذور Mock (فواتير بيع 1001–1007 · سندات قبض · مرتجعات بيع/شراء · فواتير شراء 5001–5006 · سندات صرف) أُعيد ربطها وفق الجدول · `MockPurchaseInvoiceDesktopService.ResolveSupplierId` يطبّق الافتراضي للنقدي فقط (الآجل/المختلط بلا مورد ⇒ «المورد مطلوب.»).
2. **الافتراضي الحقيقي في الشاشات (لا 0):** `DefaultSelectionHelper` أضاف `CashCustomerSettingKey`/`CashSupplierSettingKey` (خاصيتان `{get;set;}` تُعادان في `ResetToDefaults`) + `ReadDefaultCashCustomerIdAsync`/`ReadDefaultCashSupplierIdAsync` (بلا رمي · `null` عند الفشل · 0 حالة رجوع فقط). الشاشات تقرأ الإعداد مرة عند التحميل وتُسند الافتراضي للنقدي: `frmPOS` (`_ApplyDefaultCashCustomer`) · `frmAddUpdateSalesInvoice` (`ResetForm` نقدي + تبديل النوع نقدي · يُمسح عند آجل/مختلط إن كان «عميل نقدي» بلا مسّ عميل حقيقي) · `frmAddUpdatePurchaseInvoice` (`_ApplyDefaultCashSupplierIfNone` · يُمسح عند آجل/مختلط · يُعاد عند الرجوع للنقدي بما فيه التحويل التلقائي المكتوم `_ConvertCreditOnPaidEdit`). `HasRealCustomer` لم يتغير (المعرّف 1 + اسم «عميل نقدي» = ليس عميلاً حقيقياً).
3. **عرض الـID + المخزن/الصندوق «الاسم (الرقم)»:** حقل صغير قراءة فقط رمادي (`L-05`) `txtCustomerId`/`txtSupplierId`/`txtPartyId` في: `frmPOS` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmCRUDCustomerReceiptsMaster` · `frmCRUDSupplierPaymentsMaster` · `frmCustomerStatement` · `frmCustomerBalanceReport` · `frmSupplierBalanceReport` · `frmAgingReport` · `frmAccountStatementReport` — يُحدَّث من مكان واحد ويُصفَّر عند الفراغ. و`frmPOS` صار يربط `cbWarehouse`/`cbCashBox` عبر `ApplyWarehouseDefaultAsync`/`ApplyCashBoxDefaultAsync` ⇒ «الاسم (الرقم) — افتراضي» (كان `DisplayMember = Name` بالفجوة) · و5 فلاتر مخزون + فلتر الصندوق في `frmCashFlowReport` صارت «الاسم (الرقم)».

## الملفات (مجموعة العمل — بالعناوين العامة)
| المجموعة | المضمون |
|---|---|
| Mock | `MockData` · `MockSuppliersData` · `MockSettingsDesktopService` · `MockPurchaseInvoiceDesktopService` · `MockSalesInvoiceDesktopService` · بذور السندات/المرتجعات/الفواتير — إعادة هوية وربط + تكافؤ |
| Helpers | `Helpers/DefaultSelectionHelper.cs` (مفاتيح العميل/المورد النقدي + قراءتُهما) |
| شاشات | `frmPOS` · `frmAddUpdateSalesInvoice` · `frmAddUpdatePurchaseInvoice` · `frmCRUDCustomerReceiptsMaster` · `frmCRUDSupplierPaymentsMaster` · `frmCustomerStatement` (+ مصمّماتها) |
| تقارير | 4 تقارير طرف + 5 فلاتر مخزون + فلتر صندوق `frmCashFlowReport` (+ مصمّماتها) |

> العدد الإجمالي كما ورد في تقرير التنفيذ: **نحو 45 ملفاً** (لم يُعَد عدّه في هذا التوثيق).

## العيوب المرتبطة (`ISS-070`…`ISS-077`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-070` | `frmAddUpdatePurchaseInvoice` | Major | `Closed` | المورد الافتراضي يبقى بعد «آجل/مختلط» — يُمسح عند `RequiresParty` ويُعاد عند النقدي |
| `ISS-071` | 4 تقارير طرف + 5 فلاتر مخزون | Major | `Closed` | بقايا «الاسم بلا رقم» — حقل ID صغير + «الاسم (الرقم)» |
| `ISS-072` | `frmPOS` + `frmAddUpdateSalesInvoice` | Minor | `Closed` | تعليقات قديمة تصف «المعرّف 0» |
| `ISS-073` | `MockSettingsDesktopService` | Minor | `Closed` | نص رفض المفاتيح يخالف `StoreSettingsService` |
| `ISS-074` | `frmCustomerStatement.Designer` | Minor | `Closed` | سمات `txtCustomerId` بلا توحيد (`L-05`) |
| `ISS-075` | `DefaultSelectionHelper` | Minor | `Closed` | مفتاحا النقدي `const` → `{get;set;}` + `ResetToDefaults` |
| `ISS-076` | `frmAddUpdatePurchaseInvoice` | Minor | `Closed` | التحويل التلقائي المكتوم لا يعيد المورد الافتراضي |
| `ISS-077` | `frmCashFlowReport` | Minor | `Closed` | فلتر الصندوق بلا رقم |

## جولات المراجعة
- **الجولة 1 — `code-reviewer`:** FAIL — 0 Blocker · 2 Major · 4 Minor (الأمن «لا ينطبق»).
- **جولة إصلاح (4 وكلاء · 19 ملفاً):** مسح/إعادة إسناد الافتراضي بين أنواع الدفع · حقل ID صغير جماعي + «الاسم (الرقم)» في التقارير والفلاتر · تحديث التعليقات · توحيد نص الرفض في `MockSettingsDesktopService` · توحيد سمات `txtCustomerId` · `ResetToDefaults` لمفاتيح النقدي.
- **الجولة 2 — إعادة مراجعة تفاضلية (`code-reviewer`):** PASS — 0 Blocker · 0 Major · 2 Minor (N1 التحويل التلقائي المكتوم لا يعيد الافتراضي · N2 فلتر صندوق `frmCashFlowReport` بلا رقم).
- **إغلاق الـMinorين:** سطران + سطر (`_ConvertCreditOnPaidEdit` + «الاسم (الرقم)» في `frmCashFlowReport`) ⇒ `ISS-076` · `ISS-077`.

## البناء والاختبارات
- `dotnet build .\SalesSystem.slnx -p:ArtifactsPath=C:\Users\ALlahabi\AppData\Local\Temp\opencode\ss-artifacts` ⇒ **0 Error(s)**.
- `dotnet test --no-build` ⇒ **110/110** (قبل إغلاق الـMinorين الأخيرين — لا اختبارات آلية جديدة في هذه المهمة؛ يُعاد تشغيل المجموعة بالتوازي).
- اختبار المالك: ✅ معتمد (2026-12-27 — «هل انتهينا؟ هل نرفع الآن؟ نعم نعم»)

## بوابة الإغلاق
- [x] بناء `0 Error(s)`
- [x] اختبارات آلية `110/110`
- [x] `code-reviewer` `PASS` — 0 Blocker · 0 Major (2 Minor أُغلقا)
- [x] اختبار المالك اليدوي (2026-12-27 — ✅ إقرار المالك بالإنهاء والرفع)
- إقرار المالك: «هل انتهينا؟ هل نرفع الآن؟ نعم نعم» (2026-12-27) — رفع عادي

## خارج النطاق / للعلم
- **لا تغيير باك-إند** في هذه الشريحة؛ الخدمة تحلّ `0` كشبكة أمان (لا يُرسل 0 من شاشة قادرة على قراءة الإعداد).
- **بيانات QA التجريبية باقية بعد الافتراضيات** (RULE-N173): الفواتير/السندات/المرتجعات التجريبية لم تُحذف — أُعيد ترقيم هوية الافتراضيات والربط فقط.
- تجديد ملاحظة `AGENTS.md` §2.51: «رقم السطر» أُزيل من `frmAddUpdateSalesInvoice` (G6-FU1).
- حالة git: كومِت حفظ محلي `2d1cbe2` (G6) + G6-FU1 + GX-IDENTITY **غير مرفوعة** + تعديلات مالك يدوية معزولة (`.gitignore` · حذف `docs/Screenshot (480).png` · تصميم POS).
