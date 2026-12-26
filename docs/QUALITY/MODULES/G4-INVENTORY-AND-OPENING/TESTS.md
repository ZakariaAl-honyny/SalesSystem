# حالات اختبار المجموعة G4-INVENTORY-AND-OPENING

> المرجع: \SLICE-CARD.md\ · كود الاختبارات الآلية في \SalesSystem/SalesSystem.Tests/\.

| Test ID | النوع | الوصف | الحالة | آخر نتيجة |
|---|---|---|---|---|
| `TC-G4-001` | Integration | الثابت الذهبي `WarehouseStocks == SUM(InventoryBatches.QuantityRemaining)` (`RULE-N206`) | Not Run | بانتظار المالك |
| `TC-G4-002` | Integration + Manual | إدخال رصيد افتتاحي لصنف جديد بالوحدة الأساسية (`RULE-N207`/`N212`) + `ExpiryDate` (`RULE-N217`) | Not Run | بانتظار المالك |
| `TC-G4-003` | Manual | استيراد رصيد افتتاحي من Excel ومعاينة الأخطاء | Not Run | بانتظار المالك |
| `TC-G4-004` | Manual | تطابق `frmStockBalanceReport` و`frmInventoryReport` بالتفكيك الهرمي (`RULE-N208`) | Not Run | بانتظار المالك |
| `Suite` | Unit | مجموعة `SalesSystem.Tests` القائمة | `Passed` | `92/92` (`--no-build` · 305 ms) |

