# G3 — العملاء والموردون

- **الترتيب:** 3 من 9 · **الاعتمادية:** G1 · **الحالة:** `Planned`
- **الشاشات الفعلية (9):**
  - العملاء: `frmCRUDCustomerMaster`, `frmCustomerSelection`, `frmCustomerStatement`, `frmFindCustomer`, `frmShowCustomerCard`
  - الموردون: `frmCRUDCSupplierMaster`, `frmFindSupplier`, `frmShowSupplierCard`, `frmSupplierSelection`

## حالات الاختبار المرتبطة (`TC-G3-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G3-001` | CRUD العملاء (شاشة مرجعية) + منع التكرار + التحقق Inline | Unit + Manual | Not Run |
| `TC-G3-002` | CRUD الموردين (تعميم ما ثبت اشتراكه فقط) | Unit + Manual | Not Run |
| `TC-G3-003` | البحث والمنتقي وبطاقة العميل/المورد | Manual | Not Run |

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
