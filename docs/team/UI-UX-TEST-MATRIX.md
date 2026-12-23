# مصفوفة اختبار الشاشات (UI/UX & DB CRUD Test Matrix)

> **الغرض:** سجل واحد لكل شاشة في النظام: هل اختُبرت على **Mock UI & UX** (بلا قاعدة بيانات)؟ وهل اختُبرت **CRUD** على قاعدة البيانات الحقيقية؟ — مع آخر كومِت وملاحظات.
> **المرجع:** `docs/team/RELEASE-OPERATING-MODEL.md` (الخطة المشروحة) · `AGENTS.md` §2.45 (`RULE-N232` · `RULE-N233`) · `docs/team/DIRECTION-PROTOCOL.md`.
> **طريقة الاستخدام:** بعد كل اختبار يدوي للمالك يُحدَّث صف الشاشة: الحالة + آخر commit (hash قصير) + ملاحظات. أي إصلاح يُرفع بكومِت واحد مستقل (`RULE-N233`) يُكتب رقمه هنا.
> **المسار الرسمي:** `C:\Users\ALlahabi\OneDrive\Desktop\Sales Management System`.

## رموز الحالة

| الرمز | المعنى |
|---|---|
| ⬜ | لم يبدأ |
| 🔄 | قيد الاختبار |
| ✅ | معتمدة (اجتاز المالك الاختبار اليدوي) |
| ⚠️ | مشكلة مسجّلة (انظر الملاحظات — لا تُعتبر معتمدة) |

- **حالة Mock UI & UX:** الاختبار في وضع `UseMockData = true` (شكل/سلوك/رسائل عربية بلا قاعدة بيانات).
- **حالة DB CRUD:** الاختبار في وضع `UseMockData = false` (إضافة/تعديل/حذف أو تعطيل/ترحيل على القاعدة الحقيقية).

---

## قاعدة فحص ثابتة لكل شاشة (RULE-N254 · AGENTS.md §2.51)

كل شبكة `DataGridView` تعرض كياناً حقيقياً يجب أن يُظهر عمودها الأول من اليمين «الرقم» = المفتاح الأساسي من قاعدة البيانات (Id)، بلا ترقيم وهمي مشتق من ترتيب الصف (`RowIndex + 1` / `LineNo` / `RowNum`). وسطور المستندات تعرض «رقم الصنف» = ProductId دائماً، و«رقم السطر» = LineId عند وجوده.

---

## المصفوفة

| # | الشاشة | حالة Mock UI & UX | حالة DB CRUD | آخر commit | ملاحظات |
|---|---|---|---|---|---|
| 1 | دخول — `frmLogin` | ⬜ | ⬜ | — | — |
| 2 | الرئيسية — `frmMain` | ⬜ | ⬜ | — | — |
| 3 | لوحة التحكم — `frmDashboard` | ⬜ | ⬜ | — | — |
| 4 | الأصناف — `frmCRUDCProductMaster` | ⬜ | ⬜ | — | الشاشة التجريبية المرجعية |
| 5 | وحدات الأصناف — `frmCRUDCProductUnitMaster` | ⬜ | ⬜ | — | — |
| 6 | منتقي الأصناف — `frmProductSelection` | ⬜ | ⬜ | — | — |
| 7 | استيراد الأصناف Excel — `frmImportProductsExcel` | ⬜ | ⬜ | — | — |
| 8 | العملاء — `frmCRUDCustomerMaster` | ⬜ | ⬜ | — | — |
| 9 | منتقي العملاء — `frmCustomerSelection` | ⬜ | ⬜ | — | — |
| 10 | كشف حساب عميل — `frmCustomerStatement` | ⬜ | ⬜ | — | — |
| 11 | بحث عميل — `frmFindCustomer` | ⬜ | ⬜ | — | — |
| 12 | بطاقة عميل — `frmShowCustomerCard` | ⬜ | ⬜ | — | — |
| 13 | الموردون — `frmCRUDCSupplierMaster` | ⬜ | ⬜ | — | — |
| 14 | منتقي الموردين — `frmSupplierSelection` | ⬜ | ⬜ | — | — |
| 15 | بحث مورد — `frmFindSupplier` | ⬜ | ⬜ | — | — |
| 16 | بطاقة مورد — `frmShowSupplierCard` | ⬜ | ⬜ | — | — |
| 17 | الفئات — `frmCRUDCategoryMaster` | ⬜ | ⬜ | — | — |
| 18 | الوحدات — `frmCRUDUnitMaster` | ⬜ | ⬜ | — | — |
| 19 | المستودعات — `frmCRUDWarehouseMaster` | ⬜ | ⬜ | — | — |
| 20 | الصناديق — `frmCRUDCashBoxMaster` | ⬜ | ⬜ | — | — |
| 21 | حركات الصندوق — `frmListCashBoxTransactions` | ⬜ | ⬜ | — | — |
| 22 | المستخدمون — `frmCRUDUserMaster` | ⬜ | ⬜ | — | — |
| 23 | تغيير كلمة المرور — `frmPasswordChange` | ⬜ | ⬜ | — | — |
| 24 | النسخ الاحتياطي — `frmBackup` | ⬜ | ⬜ | — | نُقلت إلى `Screens/Settings/Forms/` — 2026-12-23 |
| 25 | المشتريات — `frmListPurchases` / `frmAddUpdatePurchaseInvoice` | ⬜ | ⬜ | — | — |
| 26 | منتقي فاتورة الشراء — `frmPurchaseInvoiceSelection` | ⬜ | ⬜ | — | — |
| 27 | المبيعات — `frmListSales` / `frmAddUpdateSalesInvoice` | ⬜ | ⬜ | — | — |
| 28 | منتقي فاتورة البيع — `frmSalesInvoiceSelection` | ⬜ | ⬜ | — | — |
| 29 | نقطة البيع — `frmPOS` | ⬜ | ⬜ | — | — |
| 30 | المرتجعات — `frmListReturns` | ⬜ | ⬜ | — | — |
| 31 | سندات القبض — `frmCRUDCustomerReceiptsMaster` | ⬜ | ⬜ | — | — |
| 32 | سندات صرف الموردين — `frmListSupplierPayments` / `frmSupplierPaymentDialog` | ⬜ | ⬜ | — | — |
| 33 | المصروفات — `frmCRUDCExpensesMaster` | ⬜ | ⬜ | — | — |
| 34 | الرصيد الافتتاحي — `frmOpeningStock` | ⬜ | ⬜ | — | — |
| 35 | حركات المخزون — `frmListInventoryTransactions` | ⬜ | ⬜ | — | — |
| 36 | دفعات المخزون — `frmListInventoryBatches` | ⬜ | ⬜ | — | — |
| 37 | تسويات المخزون — `frmListInventoryAdjustments` / `frmAddUpdateInventoryAdjustment` | ⬜ | ⬜ | — | — |
| 38 | FIFO — `frmInventoryFifo` | ⬜ | ⬜ | — | — |
| 39 | باركود المخزون — `frmInventoryBarcode` | ⬜ | ⬜ | — | — |
| 40 | التقارير — `Screens/Reports/Forms/**` | ⬜ | ⬜ | — | تُعدّ وتُسجَّل شاشةً شاشة عند بدء اختبارها |
| 41 | الإعدادات — `frmChangeSystemColorsSettings` / `frmFormatingSetting` | ⬜ | ⬜ | — | — |
| 42 | الأدوات — آلة حاسبة ويندوز (`calc.exe`) | ⬜ | ⬜ | — | أداة نظام — أُزيلت شاشة `frmCalculator` وأُرشفت 2026-12-23 |

> **ملاحظة قياس (2026-12-22):** الصفوف أعلاه مأخوذة من شجرة الشاشات الفعلية (`glob` على `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.cs`) — ولا يُدرج في المصفوفة إلا اسم شاشة موجود فعلاً في الشجرة.

---

## سجل الاختبارات

| التاريخ | الشاشة | النتيجة | commit | ملاحظة المالك |
|---|---|---|---|---|
| — | — | — | — | — |
