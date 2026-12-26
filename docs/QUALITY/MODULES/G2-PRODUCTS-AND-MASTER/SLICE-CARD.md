# G2 — البيانات المرجعية والأصناف

- **الترتيب:** 2 من 9 · **الاعتمادية:** G1 · **الحالة:** `Owner Approved`
- **الشاشات الفعلية (7):** `frmCRUDCategoryMaster`, `frmCRUDUnitMaster`, `frmCRUDWarehouseMaster`, `frmCRUDCProductMaster`, `frmCRUDCProductUnitMaster`, `frmImportProductsExcel`, `frmProductSelection`

## حالات الاختبار المرتبطة (`TC-G2-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G2-001` | CRUD التصنيفات والوحدات والمستودعات (منع التكرار والحقول المطلوبة) | Unit + Manual | Not Run |
| `TC-G2-002` | تعريف الصنف ووحداته ومعامل التحويل (`Factor > 0` — `RULE-N207`) | Unit + Manual | Not Run |
| `TC-G2-003` | استيراد الأصناف من Excel (نتيجة `clsDialogs.Success` واحدة للدفعة) | Integration + Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [x] `dotnet build` ناجح · [x] اختبارات آلية ناجحة · [x] مراجعة الكود والـBLL `PASS` · [x] اختبار المالك اليدوي
