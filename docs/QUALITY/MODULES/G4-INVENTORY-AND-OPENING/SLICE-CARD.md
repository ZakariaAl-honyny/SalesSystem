# G4 — الرصيد الافتتاحي والمخزون الأساسي

- **الترتيب:** 4 من 9 · **الاعتمادية:** G2 · **الحالة:** `Planned`
- **الشاشات الفعلية (6 + 2 تقرير):** `frmOpeningStock`, `frmImportOpeningStockExcel`, `frmListInventoryBatches`, `frmListInventoryTransactions`, `frmInventoryFifo`, `frmInventoryBarcode`
- **التقارير الأساسية:** `frmStockBalanceReport`, `frmInventoryReport`

## حالات الاختبار المرتبطة (`TC-G4-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G4-001` | الثابت الذهبي `WarehouseStocks == SUM(InventoryBatches.QuantityRemaining)` (`RULE-N206`) | Integration | Not Run |
| `TC-G4-002` | إدخال رصيد افتتاحي لصنف جديد بالوحدة الأساسية (`RULE-N207`/`N212`) + `ExpiryDate` (`RULE-N217`) | Integration + Manual | Not Run |
| `TC-G4-003` | استيراد رصيد افتتاحي من Excel ومعاينة الأخطاء | Manual | Not Run |
| `TC-G4-004` | تطابق `frmStockBalanceReport` و`frmInventoryReport` بالتفكيك الهرمي (`RULE-N208`) | Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
