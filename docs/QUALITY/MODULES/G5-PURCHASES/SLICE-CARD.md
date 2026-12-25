# G5 — المشتريات وإدخال البضاعة

- **الترتيب:** 5 من 9 · **الاعتمادية:** G2, G3, G4 · **الحالة:** `Planned`
- **الشاشات الفعلية (3 + 2 تقرير):** `frmAddUpdatePurchaseInvoice`, `frmListPurchases`, `frmPurchaseInvoiceSelection`
- **التقارير الأساسية:** `frmPurchasesReport`, `frmPurchasesBySupplierReport`

## حالات الاختبار المرتبطة (`TC-G5-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G5-001` | إنشاء/تعديل مسودة شراء وحساب المجاميع (`decimal(18,2)`/`(18,3)`) | Unit + Manual | Not Run |
| `TC-G5-002` | ترحيل شراء: زيادة الرصيد + إنشاء دفعة + `ExpiryDate` إلزامي (`RULE-N217`) | Integration + Manual | Not Run |
| `TC-G5-003` | إلغاء فاتورة شراء وعكس الدفعة/الرصيد ومنع التعديل بعد الترحيل | Integration + Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
