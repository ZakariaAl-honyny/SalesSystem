# حالات اختبار المجموعة G5-PURCHASES

> المرجع: \SLICE-CARD.md\ · كود الاختبارات الآلية في \SalesSystem/SalesSystem.Tests/\.

| Test ID | النوع | الوصف | الحالة | آخر نتيجة |
|---|---|---|---|---|
| `TC-G5-001` | Unit + Manual | إنشاء/تعديل مسودة شراء وحساب المجاميع (`decimal(18,2)`/`(18,3)`) | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي ✅ ضمن قائمة G5 (16/16 · 2026-12-26) |
| `TC-G5-002` | Integration + Manual | ترحيل شراء: زيادة الرصيد + إنشاء دفعة + `ExpiryDate` إلزامي (`RULE-N217`) | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي ✅ ضمن قائمة G5 (16/16 · 2026-12-26) |
| `TC-G5-003` | Integration + Manual | إلغاء فاتورة شراء وعكس الدفعة/الرصيد ومنع التعديل بعد الترحيل | Not Run | تكامل آلي بلا مزوّد EF — التحقق اليدوي ✅ ضمن قائمة G5 (16/16 · 2026-12-26) |
| `Suite` | Unit | مجموعة `SalesSystem.Tests` (92 سابقة + 16 G5 الجديدة: `WeightedAverageCostAccumulatorTests` 8 · `EffectiveExpiryDateTests` 6 · `PurchaseReportDtoTests` 2) | `Passed` | `108/108` · 0 Failed · 0 Skipped (`--no-build` · 414 ms) |

