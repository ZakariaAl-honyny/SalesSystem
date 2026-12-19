# TASK-039 — المعاملة تُودَع عند إرجاع `Result.Failure` بدل التراجع (Blocker)

| الحقل | القيمة |
|---|---|
| الحجم | **S** — ملف واحد · سطر شرط واحد · بلا تغيير عقد · بلا هيكل |
| الأولوية | 🔴 **Blocker** — أي فشل داخل ترحيل يُبقي كتابة جزئية في القاعدة |
| المرحلة | Stage B — بموافقة المالك المكتوبة (2026-11-23) |
| الحالة | 🔄 مفتوحة |

## 1. الهدف
`ExecuteTransactionAsync<TResult>` يجب أن **يتراجع** إذا أعادت العملية `Result` فاشلاً، لا أن يُودِع.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | المغلّف ينفّذ `op()` ثم `CommitAsync` **بلا فحص** النتيجة | `DataAccess/UnitOfWork.cs:146-148` |
| 2 | التراجع يحدث فقط عند **استثناء** | `UnitOfWork.cs:150-154` |
| 3 | الخدمات تُعيد `Failure` بدل الرمي (نمط `Result` الإلزامي — `RULE-006`) | `SalesService.cs:485,505,576,596,601` وغيرها |
| 4 | المستند يُحفظ **داخل** المعاملة قبل خطوات لاحقة قد تفشل | `SalesService.cs:468-469` ثم 474+ |
| 5 | نطاق استخدام المغلّف | **40** موضعاً في **12** خدمة (مقيس: 38 صريحاً + 2 مستنتج النوع؛ والتحميل غير العام في `StoreSettingsService` لا يُعيد قيمة) |

**الأثر:** بيع يفشل في الخصم أو الحد الائتماني يترك الفاتورة `Posted` والمخزون مخصوماً جزئياً مع رسالة فشل — أي كسر `RULE-203`/§2.3 بلا اكتشاف.

## 3. داخل النطاق (قائمة مغلقة)
`SalesSystem/SalesSystem.DataAccess/UnitOfWork.cs` — الدالة العامة `ExecuteTransactionAsync<TResult>` فقط.

## 4. خارج النطاق
`Business/**` (لا خدمة تُعدَّل) · `Models/**` · `Configurations/**` · `Migrations/**` · `DTO/**` · الشاشات · `docs/**`.

## 5. التغيير
```csharp
var result = await op();
if (result is SalesSystem.DTO.Common.Result failed && !failed.IsSuccess)
{
    await transaction.RollbackAsync(token);
    _context.ChangeTracker.Clear();
    return result;
}
await transaction.CommitAsync(token);
```

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `grep "ChangeTracker.Clear"` = 1 داخل فرع الفشل · مسار الاستثناء كما هو.

## 7. التحقق اليدوي (للمالك)
بيع بكمية أكبر من الرصيد ⇒ رسالة عربية، والفاتورة **لا** تصير مرحَّلة، والرصيد لا يتغيّر. ثم بيع صحيح ⇒ يُودَع طبيعياً.

## 8. الأدلة المطلوبة
الفرق · مسح للاستخدامات · مخرج البناء.
