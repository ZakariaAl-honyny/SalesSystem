# خارطة رحلة المستخدم وجرد MVP الفعلي (`G1`–`G9`)

> **المصدر:** جرد مباشر لجميع شاشات `SalesSystem/SalesSystem.Desktop/Screens/**/frm*.cs` الفعلية (**71 شاشة**: 45 تشغيلية + 26 تقارير).  
> **منهجية العمل:** مجموعة وظيفية واحدة بالتتابع (`docs/GOVERNANCE/GIT-BRANCH-WORKFLOW.md`). داخل كل مجموعة نُكمل UI/UX + المنطق + الخدمات + البيانات + Mock + الاختبارات قبل الانتقال.

## 1. مجموعات العمل المتتالية حسب رحلة المستخدم

| الترتيب | المجموعة الوظيفية | الشاشات الأساسية (`frm*`) | الاعتمادية | التقارير الأساسية المضمّنة |
|---|---|---|---|---|
| **G1** | الدخول والتهيئة والمستخدمون | `frmLogin`, `frmMain`, `frmDashboard`, `frmCRUDUserMaster`, `frmPasswordChange`, `frmFormatingSetting`, `frmChangeSystemColorsSettings`, `frmBackup` | — | — |
| **G2** | البيانات المرجعية والأصناف | `frmCRUDCategoryMaster`, `frmCRUDUnitMaster`, `frmCRUDWarehouseMaster`, `frmCRUDCProductMaster`, `frmCRUDCProductUnitMaster`, `frmImportProductsExcel`, `frmProductSelection` | G1 | — |
| **G3** | العملاء والموردون | `frmCRUDCustomerMaster` (+ Card/Find/Selection), `frmCRUDCSupplierMaster` (+ Card/Find/Selection) | G1 | — |
| **G4** | الرصيد الافتتاحي والمخزون الأساسي | `frmOpeningStock`, `frmImportOpeningStockExcel`, `frmListInventoryBatches`, `frmListInventoryTransactions`, `frmInventoryFifo`, `frmInventoryBarcode` | G2 | `frmStockBalanceReport`, `frmInventoryReport` |
| **G5** | المشتريات وإدخال البضاعة | `frmAddUpdatePurchaseInvoice`, `frmListPurchases`, `frmPurchaseInvoiceSelection` | G2, G3, G4 | `frmPurchasesReport`, `frmPurchasesBySupplierReport` |
| **G6** | المبيعات ونقطة البيع | `frmAddUpdateSalesInvoice`, `frmListSales`, `frmSalesInvoiceSelection`, `frmPOS` | G2, G3, G4 | `frmSalesReport`, `frmDailySalesReport`, `frmProductProfitabilityReport` |
| **G7** | التسويات المخزنية والمرتجعات | `frmAddUpdateInventoryAdjustment`, `frmListInventoryAdjustments`, `frmListReturns` | G4, G5, G6 | `frmReturnsReport`, `frmDetailedStockLedgerReport`, `frmProductMovementReport`, `frmWarehouseMovementReport`, `frmLowStockReport`, `frmExpiredProductsReport` |
| **G8** | الصناديق والمصروفات وسندات القبض والصرف | `frmCRUDCashBoxMaster`, `frmListCashBoxTransactions`, `frmCRUDCExpensesMaster`, `frmCRUDCustomerReceiptsMaster`, `frmCRUDSupplierPaymentsMaster`, `frmCustomerStatement` | G3, G5, G6 | `frmCashBoxSummaryReport`, `frmDailyClosureReport`, `frmCustomerBalanceReport`, `frmSupplierBalanceReport`, `frmAgingReport` |
| **G9** | التقارير التحليلية والمالية وجاهزية الإصدار | `frmAccountStatementReport`, `frmCashFlowReport`, `frmIncomeStatementReport`, `frmSalesBy*`, `frmPurchasesByProductReport`, `frmProfitByCustomerReport` + Regression شامل | G1–G8 | بوابة `REL-001` |

## 2. وحدات خارج نطاق MVP الحالي (لا تُنشأ لها ملفات تفصيلية الآن)

- المحاسبة العامة (دليل حسابات / قيود يومية / ميزان مراجعة).
- البنوك والشيكات والحوالات البنكية.
- **تنبيه:** الشرائح التاريخية (`S01`, `S02`, `S07`, `S10`, `S16`) كانت معرفات لتدقيق سابق وليست بالضرورة ترتيب تطوير المنتج.
