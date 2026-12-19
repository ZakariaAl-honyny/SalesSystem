# TASK-040 — معاملة متداخلة: `CreateAsync` ينادي `PostAsync` داخل معاملته (Blocker)

| الحقل | القيمة |
|---|---|
| الحجم | **S** — ملفان · إعادة ترتيب تنفيذ داخلي · بلا تغيير عقد · بلا هيكل |
| الأولوية | 🔴 **Blocker** — كان يُفقد مسودة الفاتورة بعد `RULE-N213` |
| المرحلة | Stage B — موافقة المالك المكتوبة (2026-11-23) |
| الحالة | ✅ **منفَّذ — بناء 0 Errors** |

## 1. الهدف
الترحيل التلقائي (`AutoPostInvoices` / `PurchaseAutoPost`) يجب أن يجري **بعد** إغلاق معاملة الحفظ، لا داخلها.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | `SalesService.CreateAsync` يفتح `ExecuteTransactionAsync` ثم ينادي `PostAsync` داخلها | `SalesService.cs:105` · النداء كان `209` |
| 2 | `PostAsync` يفتح معاملة ثانية على نفس `DbContext` ⇒ `InvalidOperationException` | `SalesService.cs:464` |
| 3 | الاستثناء كان يُبتلع في `catch (Exception)` ويُعيد `Failure` | `SalesService.cs:222-226` |
| 4 | قبل `RULE-N213` كان المغلّف يُودِع ⇒ المسودة تبقى (برسالة خطأ)؛ بعده صار **يتراجع** ⇒ المسودة تُفقد | `UnitOfWork.cs:146-154` |
| 5 | الإعداد افتراضيه `true` والمسار حيّ | `SalesService.cs:205` · `frmAddUpdateSalesInvoice.cs:3165` |
| 6 | **العيب نفسه في المشتريات** | `PurchaseService.cs:103` (المعاملة) · النداء كان `180` · `PurchaseAutoPost` افتراضيه `true` |

## 3. داخل النطاق (قائمة مغلقة)
1. `Business/Services/SalesService.cs` — `CreateAsync` + تدوير `ProfitAmount` لمنزلتين.
2. `Business/Services/PurchaseService.cs` — `CreateAsync` فقط.

## 4. خارج النطاق
`CreateAndPostAsync` (بلا معاملة أصلاً · سليم) · `PostAsync` · `CancelAsync` · `Models/**` · `DataAccess/**` · `DTO/**` · أي شاشة · `docs/**`.

## 5. التغيير
- المعاملة تُغلق عند نهاية الحفظ، والـauto-post **بعدها**؛ فشل الترحيل يُعيد **المسودة المُودَعة** (لا `Failure`).
- `SetProfitAmount(Math.Round(…, 2, AwayFromZero))`.

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `await PostAsync` داخل لامدا `ExecuteTransactionAsync` في الملفين = **0**.
- مسح بقية الخدمات: لا نداء خدمة تفتح معاملة من داخل معاملة.

## 7. التحقق اليدوي (للمالك)
فاتورة بيع صحيحة مع `AutoPostInvoices = true` ⇒ تُرحَّل مرة واحدة بلا خطأ. وفاتورة بكمية أكبر من الرصيد ⇒ رسالة عربية **والمسودة تبقى** في `frmListSales`.

## 8. الأدلة
الفروق · القياسات · مخرج البناء.
