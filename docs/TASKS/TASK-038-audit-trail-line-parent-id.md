# TASK-038 — سجل الحركة يُنشأ بمعرّف أب = 0 فيرمي في كل مسار ترحيل (Blocker)

| الحقل | القيمة |
|---|---|
| الحجم | **S** — كيانان + حذف استثناءين مؤقتين · بلا تغيير عقد · بلا هيكل |
| الأولوية | 🔴 **Blocker** — يمنع ترحيل **كل** مستند (بيع · شراء · مرتجع · تسوية) |
| المرحلة | Stage B — بموافقة المالك المكتوبة (2026-11-23) |
| الحالة | 🔄 مفتوحة |

## 1. الهدف
إنشاء سطر حركة مخزون قبل حفظ رأسه يجب ألا يرمي — يُسنَد `InventoryTransactionId` من الأب عبر الـnavigation عند الحفظ.

## 2. القياس قبل الكتابة (`RULE-N195`)
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | `InventoryTransactionLine.Create` يرمي إذا كان معرّف الأب `<= 0` | `Models/InventoryTransactionLine.cs:60-61` |
| 2 | `InventoryTransaction.AddLine` يضيف للقائمة فقط ولا يربط الـnavigation | `Models/InventoryTransaction.cs:102-107` |
| 3 | مسارات الترحيل تبني الرأس في الذاكرة (`Id = 0`) ثم تُنشئ سطوره | `SalesService.cs:548,709` · `PurchaseService.cs:424,576` · `SalesReturnService.cs:251,401` · `PurchaseReturnService.cs:250,343` · `InventoryAdjustmentService.cs:270,416` · `InventoryService.cs:203` = **11 موضعاً في 6 خدمات** |
| 4 | العلاقة مُعرَّفة في EF فتصلح المفتاح الأجنبي عند الحفظ إذا رُبط الـnavigation | `Configurations/InventoryTransactionConfiguration.cs:70-73` |

**الأثر المركّب:** الترحيل يحفظ المستند ويخصم المخزون **ثم** يرمي عند سجل الحركة ⇒ `catch` يُعيد `Result.Failure` ⇒ وبسبب `TASK-039` تُودَع المعاملة ⇒ مستند «مرحَّل» برسالة خطأ للمستخدم.

## 3. داخل النطاق (قائمة مغلقة)
1. `Models/InventoryTransactionLine.cs` — حارس `Create` + `AttachTo`.
2. `Models/InventoryTransaction.cs` — `AddLine` يربط الأب.
3. `Business/Services/InventoryAdjustmentService.cs` — حذف `SaveChangesAsync` الوسيطين المؤقتين فقط.

## 4. خارج النطاق
`DataAccess/**` · `DTO/**` · بقية الخدمات · أي شاشة · `docs/**`.

## 5. التغيير
- `if (inventoryTransactionId < 0) throw new DomainException("رقم المعاملة غير صالح.");` + توثيق أن `0` يُسنَد من الأب.
- `internal void AttachTo(InventoryTransaction parent)` يضبط `InventoryTransaction`.
- `AddLine`: `line.AttachTo(this);` قبل `_lines.Add(line);`.

## 6. معيار الاكتمال
- `dotnet build` = **0 Errors**.
- `grep "inventoryTransactionId < 0"` = 1 · `grep "AttachTo"` ≥ 2 · لا وجود لـ`inventoryTransactionId <= 0`.

## 7. التحقق اليدوي (للمالك)
ترحيل رصيد افتتاحي ⇒ ينجح، ويُكتب سطر حركة بـ`InventoryTransactionId` يساوي معرّف الرأس. ثم فاتورة بيع ⇒ تنجح.

## 8. الأدلة المطلوبة
الملفات · الفروق · مخرج البناء.
