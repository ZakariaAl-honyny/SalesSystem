# G8 — الصناديق والمصروفات وسندات القبض والصرف

- **الترتيب:** 8 من 9 · **الاعتمادية:** G3, G5, G6 · **الحالة:** `Planned`
- **الشاشات الفعلية (6 + 5 تقارير):** `frmCRUDCashBoxMaster`, `frmListCashBoxTransactions`, `frmCRUDCExpensesMaster`, `frmCRUDCustomerReceiptsMaster`, `frmCRUDSupplierPaymentsMaster`, `frmCustomerStatement`
- **التقارير الأساسية:** `frmCashBoxSummaryReport`, `frmDailyClosureReport`, `frmCustomerBalanceReport`, `frmSupplierBalanceReport`, `frmAgingReport`

## حالات الاختبار المرتبطة (`TC-G8-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G8-001` | سند قبض عميل + تخصيص + أثر الرصيد والصندوق + الإلغاء | Integration + Manual | Not Run |
| `TC-G8-002` | سند صرف مورد + تخصيص + أثر الرصيد والصندوق + الإلغاء | Integration + Manual | Not Run |
| `TC-G8-003` | المصروفات وحركات الصندوق والإقفال اليومي وأرصدة العملاء/الموردين | Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
