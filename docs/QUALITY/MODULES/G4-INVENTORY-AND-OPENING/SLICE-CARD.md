# G4 — الرصيد الافتتاحي والمخزون الأساسي

- **الترتيب:** 4 من 9 · **الاعتمادية:** G2 · **الحالة:** `Owner Approved`
- **الشاشات الفعلية (6 + 2 تقرير):** `frmOpeningStock`, `frmImportOpeningStockExcel`, `frmListInventoryBatches`, `frmListInventoryTransactions`, `frmInventoryFifo`, `frmInventoryBarcode`
- **التقارير الأساسية:** `frmStockBalanceReport`, `frmInventoryReport`

## حالات الاختبار المرتبطة (`TC-G4-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G4-001` | الثابت الذهبي `WarehouseStocks == SUM(InventoryBatches.QuantityRemaining)` (`RULE-N206`) | Integration | Not Run |
| `TC-G4-002` | إدخال رصيد افتتاحي لصنف جديد بالوحدة الأساسية (`RULE-N207`/`N212`) + `ExpiryDate` (`RULE-N217`) | Integration + Manual | Not Run |
| `TC-G4-003` | استيراد رصيد افتتاحي من Excel ومعاينة الأخطاء | Manual | Not Run |
| `TC-G4-004` | تطابق `frmStockBalanceReport` و`frmInventoryReport` بالتفكيك الهرمي (`RULE-N208`) | Manual | Not Run |

## قرارات المالك (2026-12-26)
- **G4-04 مُلغى — بلاغ خاطئ:** `frmOpeningStock` تعرض سعر التكلفة فقط وهو الصحيح — لا تعديل على `frmOpeningStock` ولا `PriceOptionHelper`؛ و**بند تحقق المبيعات (تجزئة + جملة) يُسجَّل في بطاقة G6**.
- **G4-05:** إبقاء `frmListInventoryBatches` و`frmInventoryFifo` — لا حذف ولا أرشفة.
- **فلتر الحركة:** ثلاثة `RadioButton` — «الكل» (افتراضي) · «الوارد فقط» · «الصادر فقط».

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

| Issue ID | الشاشة | الخطورة | الحالة |
|---|---|---|---|
| `ISS-014` | `frmImportOpeningStockExcel + frmListInventory{Batches,Transactions}` | Minor | `Closed` |
| `ISS-015` | `ExcelTemplateStyleHelper.cs` | Major | `Closed` |
| `ISS-016` | 6 شاشات Designer (`PlaceholderText`) | Minor | `Closed` |
| `ISS-017` | `frmListInventoryTransactions` | Minor | `Closed` |

## بوابة الإغلاق
- [x] `dotnet build` (0 Errors) · [x] اختبارات آلية (92/92) · [x] `code-reviewer` `PASS` (0 Blocker · 0 Major) · [x] اختبار المالك اليدوي (2026-12-26 — ✅ 6/6)
- اختبار المالك اليدوي: ✅ مقبول — 6/6 (2026-12-26)
