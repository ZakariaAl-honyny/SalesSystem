# حالات اختبار المجموعة G7-ADJUSTMENTS-AND-RETURNS

> المرجع: `SLICE-CARD.md` · كود الاختبارات الآلية في `SalesSystem/SalesSystem.Tests/`.

| Test ID | النوع | الوصف | الحالة | آخر نتيجة |
|---|---|---|---|---|
| `TC-G7-001` | Unit | تسوية مخزون بالفرق الموقّع `Actual - Expected` (`RULE-N225`) — `InventoryAdjustmentQuantity.SignedDelta` + حكم الفرق الصفري في `InventoryAdjustmentLine.Create` | `Passed` | `6/6` اختبارات G7 الجديدة ناجحة (ضمن `116/116` · 0 Failed · 0 Skipped) |
| `TC-G7-001` | Integration | تسوية على القاعدة الحقيقية ← تطابق `WarehouseStocks == SUM(InventoryBatches.QuantityRemaining)` | `✅ معتمد من المالك (2026-12-27)` | تكامل آلي بلا مزوّد EF — غُطّي باختبار المالك اليدوي (`MANUAL-CHECKLIST.md`) |
| `TC-G7-002` | Integration + Manual | مرتجع بيع/شراء (كلي وجزئي) ومنع تجاوز الكمية المباعة/المشتراة | `✅ معتمد من المالك (2026-12-27)` | غُطّي باختبار المالك اليدوي (`MANUAL-CHECKLIST.md`) |
| `TC-G7-003` | Integration + Manual | إلغاء التسوية/المرتجع وعكس الأثر بدقة | `✅ معتمد من المالك (2026-12-27)` | غُطّي باختبار المالك اليدوي (`MANUAL-CHECKLIST.md`) |
| `Suite` | Unit | مجموعة `SalesSystem.Tests` — 110 سابقة + 6 اختبارات G7 الجديدة (الموجة 5) | `Passed` | `116/116` · 0 Failed · 0 Skipped (`--no-build`) |

## الاختبارات الآلية الجديدة (6 اختبارات — `Unit`)

| # | الملف | الاختبار | ما يثبته |
|---|---|---|---|
| 1 | `SalesSystem/SalesSystem.Tests/Models/InventoryAdjustmentLineTests.cs` | `Create_WhenActualEqualsExpected_ThrowsDomainExceptionWithUnifiedMessage` | الفرق الصفري يُرفض برسالة موحّدة: «الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى» |
| 2 | `SalesSystem/SalesSystem.Tests/Models/InventoryAdjustmentLineTests.cs` | `Create_WhenActualGreaterThanExpected_CreatesIncreaseLine` | قبول الزيادة (`Actual > Expected`) مع حفظ الكميات والتكلفة |
| 3 | `SalesSystem/SalesSystem.Tests/Models/InventoryAdjustmentLineTests.cs` | `Create_WhenActualLessThanExpected_CreatesDecreaseLine` | قبول النقص (`Actual < Expected`) مع حفظ الكميات |
| 4 | `SalesSystem/SalesSystem.Tests/Helpers/InventoryAdjustmentQuantityTests.cs` | `SignedDelta_WhenActualGreaterThanExpected_ReturnsPositiveIncrease` | `SignedDelta` موجب للزيادة (`+3.5`) |
| 5 | `SalesSystem/SalesSystem.Tests/Helpers/InventoryAdjustmentQuantityTests.cs` | `SignedDelta_WhenActualLessThanExpected_ReturnsNegativeShortage` | `SignedDelta` سالب للنقص (`-4`) |
| 6 | `SalesSystem/SalesSystem.Tests/Helpers/InventoryAdjustmentQuantityTests.cs` | `SignedDelta_WhenActualEqualsExpected_ReturnsZero` | `SignedDelta` = 0 عند التساوي |

> **ملاحظة:** اختبارات التكامل الآلية (قاعدة البيانات الحقيقية) غير منفَّذة لغياب مزوّد EF في مشروع الاختبارات — يُغطَّى أثر الترحيل/الإلغاء/الكميات باختبار المالك اليدوي (`MANUAL-CHECKLIST.md` — 10 خطوات). **النتيجة (2026-12-27):** اختبار المالك اليدوي **✅ معتمد من المالك (2026-12-27)** — `TC-G7-001` (Integration) و`TC-G7-002` و`TC-G7-003` مغطّاة باختباره اليدوي · الحالة `Closed`.
