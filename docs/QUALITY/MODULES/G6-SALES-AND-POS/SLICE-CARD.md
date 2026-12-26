# G6 — المبيعات ونقطة البيع (POS)

- **الترتيب:** 6 من 9 · **الاعتمادية:** G2, G3, G4 · **الحالة:** `Planned`
- **الشاشات الفعلية (4 + 3 تقارير):** `frmAddUpdateSalesInvoice`, `frmListSales`, `frmSalesInvoiceSelection`, `frmPOS`
- **التقارير الأساسية:** `frmSalesReport`, `frmDailySalesReport`, `frmProductProfitabilityReport`

## حالات الاختبار المرتبطة (`TC-G6-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G6-001` | إنشاء/تعديل مسودة بيع وإدخال أصناف/باركود ومجاميع (`LineTotal`/`NetTotal`) | Unit + Manual | Not Run |
| `TC-G6-002` | ترحيل بيع: خصم FIFO/FEFO (`RULE-N210`) ورفض كمية أكبر من الرصيد | Integration + Manual | Not Run |
| `TC-G6-003` | احتساب تكلفة السطر والربح من الدفعات (`RULE-N211`) وتطابق تقرير الربحية | Integration + Manual | Not Run |
| `TC-G6-004` | إلغاء فاتورة بيع واستعادة الدفعات بـ`Id` ومنع التكرار | Integration + Manual | Not Run |
| `TC-G6-005` | بند تحقق المبيعات (تجزئة + جملة): تغيير وضع البيع يبدّل سعر الصنف المعروض/المحتسب ويُحسب `LineTotal` بالسعر الصحيح | Manual | Not Run |

> `TC-G6-005` مصدره قرار المالك 2026-12-26 (إلغاء `G4-04` وتحويل بند تحقق المبيعات إلى بطاقة G6).

> **قاعدة 2026-12-26 تُطبَّق على المبيعات عند G6 (قرار المالك — `RULE-N263` · `BR-034` · `ISS-037`):** `SalesService.CancelAsync` يرفض المُرحَّلة بالرسالة «لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)» · زر الإلغاء في `frmListSales` للمسودة فقط وفي `frmAddUpdateSalesInvoice` لا يظهر للمُرحَّل · الصف `TC-G6-004` يُحدَّث في G6 إلى: «إلغاء مسودة بيع + رفض إلغاء فاتورة بيع مُرحَّلة (العكس بمرتجع بيع)».

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md`)*

## بوابة الإغلاق
- [ ] `dotnet build` ناجح · [ ] اختبارات آلية ناجحة · [ ] `code-reviewer` `PASS` · [ ] اختبار المالك اليدوي
