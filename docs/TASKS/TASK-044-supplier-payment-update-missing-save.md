# TASK-044 — `SupplierPaymentService.UpdateAsync` بلا `SaveChangesAsync` في مسار السند المرحَّل

| الحقل | القيمة |
|---|---|
| الحجم | **S** — ملف واحد · فرع واحد |
| المرحلة | Stage B — موافقة المالك 2026-11-23 |
| الحالة | ✅ **منفَّذ — بانتظار البناء** · **عيب كامن غير مرئي اليوم** (`RULE-N196`): الفرع داخل `Status == Posted` بينما `SupplierPayment.Update` يرمي عند `Status != Draft`، والعقد `ISupplierPaymentDesktopService` لا يعرّض `UpdateAsync` (`T-39`) ⇒ صفر مسار واجهة |

## 1. الهدف
تعديل سند صرف يجب أن يُحفظ داخل معاملته، لا أن يبقى معلّقاً حتى عملية لاحقة (أو يضيع).

## 2. القياس
| # | الحقيقة | الدليل |
|---|---|---|
| 1 | فرع «سند مرحَّل بتغيير مبلغ» يعيد `Success` داخل `ExecuteTransactionAsync` بلا حفظ | `SupplierPaymentService.cs:~150-166` |
| 2 | المعاملة بلا حفظ ⇒ تُودَع بلا تعديل ⇒ يضيع التغيير | `UnitOfWork.cs:146-158` |

## 3. داخل النطاق
`Business/Services/SupplierPaymentService.cs` — `UpdateAsync` فقط.

## 4. معيار الاكتمال
- `dotnet build` = 0 Errors.
- لا `Success` بعد تعديل كيان بلا `SaveChangesAsync` داخل اللامدا.

## 5. التحقق اليدوي
عدّل سنداً غير مرحَّل ⇒ يظهر محفوظاً بعد إعادة فتح الشاشة · عدّل مرحَّلاً ⇒ يُحفظ · الإلغاء كما هو.
