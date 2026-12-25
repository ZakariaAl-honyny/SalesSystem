# G7 — التسويات المخزنية والمرتجعات

- **الترتيب:** 7 من 9 · **الاعتمادية:** G4, G5, G6 · **الحالة:** `Planned`
- **الشاشات الفعلية (3 + 6 تقارير):** `frmAddUpdateInventoryAdjustment`, `frmListInventoryAdjustments`, `frmListReturns`
- **التقارير الأساسية:** `frmReturnsReport`, `frmDetailedStockLedgerReport`, `frmProductMovementReport`, `frmWarehouseMovementReport`, `frmLowStockReport`, `frmExpiredProductsReport`

## حالات الاختبار المرتبطة (`TC-G7-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G7-001` | تسوية مخزون بالفرق الموقّع `Actual - Expected` (`RULE-N225`) | Unit + Integration | Not Run |
| `TC-G7-002` | مرتجع بيع/شراء (كلي وجزئي) ومنع تجاوز الكمية المباعة/المشتراة | Integration + Manual | Not Run |
| `TC-G7-003` | إلغاء التسوية/المرتجع وعكس الأثر بدقة | Integration + Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
