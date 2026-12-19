# TASK-036 — تكلفة سطر البيع وربحه من الدفعات (`UnitCost` / `ProfitAmount`)

| الحقل | القيمة |
|---|---|
| الحجم | **M** — ملف واحد · بلا تغيير عقد · بلا تغيير هيكل · **يمسّ الربح** |
| الأولوية | 🟠 بعد `TASK-034` (يحتاج دفعات موجودة ليقرأ تكلفتها) |
| المرحلة | Stage B — بموافقة المالك المكتوبة (2026-11-23) |
| الحالة | ✅ **مبني 0 Errors** (2026-11-23) — بانتظار اختبار المالك |

## 1. الهدف
الربح المعروض في فاتورة البيع يجب أن يكون `LineTotal − (Quantity × التكلفة الحقيقية للدفعات المسحوبة)`، لا كامل مبلغ البيع.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | `SalesInvoiceLine.SetUnitCost(decimal)` و`SetProfitAmount(decimal)` معلنان ويقبلان سالباً في الربح | `Models/SalesInvoiceLine.cs:86-96` |
| 2 | **صفر مستهلك** لهما في الحل كله ⇒ العمودان = 0 في القاعدة | `grep "SetUnitCost\|SetProfitAmount"` = موضعا التعريف فقط |
| 3 | `DeductFromBatchesAsync` يعيد `List<InventoryBatchAllocation>` فيها `BatchId` · `Quantity` · `UnitCost` | `Interfaces/Services/IFifoAllocationService.cs:72-77` |
| 4 | التخصيصات محفوظة لكل سطر في `fifoAllocationsPerItem[item.Id]` قبل بناء الحركة | `SalesService.cs:490-509` |
| 5 | `invoice.Items` نوعها `List<SalesInvoiceLine>` ⇒ الدوال متاحة | `Models/SalesInvoice.cs:34` |
| 6 | كمية سطر البيع **بالوحدة الأساسية أصلاً** (لا تُضرب في `Factor`) | `SalesService.cs:457` |

## 3. داخل النطاق (قائمة مغلقة)
`SalesSystem/SalesSystem.Business/Services/SalesService.cs` — داخل `PostAsync` فقط، في النطاق بعد حلقة `DeductFromBatchesAsync` وقبل/أثناء بناء الحركة.

## 4. خارج النطاق
`Models/**` (الدوال معلنة) · `DataAccess/**` · `Migrations/**` · `FifoAllocationService.cs` · `SalesReturnService.cs` · أي شاشة · أي تقرير · `docs/**`.

## 5. القاعدة
```text
لكل سطر:  UnitCost = Σ(allocation.Quantity × allocation.UnitCost) ÷ Σ(allocation.Quantity)
          ProfitAmount = LineTotal − (Quantity × UnitCost)
```
- استخدم `InventoryBatchAllocation.UnitCost` **المرجَّح** — لا تُعِد قراءة الدفعات من القاعدة.
- استخدم `item.SetUnitCost(...)` و`item.SetProfitAmount(...)` — لا تكتب الخصائص مباشرة.
- إن لم توجد تخصيصات للسطر (`allocations.Count == 0` أو `ΣQuantity == 0`) ⇒ **اترك العمودين كما هما (0)** ولا تقسم على صفر.
- لا تُغيِّر ترتيب الخطوات ولا رسالة عربية قائمة.

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- بعد بيع تجريبي: استعلام §12.9(هـ) الأول في `docs/Inventory.md` لا يُرجع سطوراً بتكلفة صفر.
- `UnitCost` ≤ `UnitPrice` في الحالة الطبيعية (تحذير البيع بأقل من التكلفة يبقى تحذيراً).

## 7. التحقق اليدوي (للمالك)
صنف تكلفته من الرصيد الافتتاحي 10، بِعه بـ 15، الكمية 2 ⇒ `ProfitAmount = 30 − 20 = 10`، و`UnitCost = 10`.

## 8. الأدلة المطلوبة
الملف · الأسطر · `git diff` · مخرج البناء.
