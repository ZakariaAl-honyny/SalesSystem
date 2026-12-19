# TASK-032 — توحيد تعداد حركة المخزون + ترحيل الرصيد الافتتاحي بنوع `OpeningBalance`

> **رقم المهمة في المستودع `TASK-032` = «TASK-01» في محادثة المالك (2026-11-23).**
> سلسلة المالك: `TASK-01` (هذه) → `TASK-02` (Opening Stock: وحدات + معاملة ذرية) → `TASK-03` (بقايا المحاسبة) → `TASK-04` (`frmMain`).
> الترقيم هنا تسلسلي في `docs/TASKS/INDEX.md` ولا يُعاد استخدام أرقام المحادثة.

| الحقل | القيمة |
|---|---|
| الحجم | **M** — 5 ملفات · سلوك واحد · بلا تغيير عقد (`I*DesktopService`) · بلا تغيير هيكل قاعدة بيانات |
| المرحلة | Stage B مباشرة — **لا مسار بيانات جديد**؛ إصلاح سلوك قائم في وحدة مغطاة (`RULE-N165` لا ينطبق) |
| فتح | 2026-11-23 |
| الحالة | 🔄 مفتوحة — W1 (وكيلان متوازيان) |

## 1. الهدف
تعداد حركة واحد لا اثنان، وترحيل «بضاعة أول المدة» يُسجَّل بنوع الحركة **`OpeningBalance` (10)** لا «تسوية» (8).

## 2. القياس قبل الكتابة (`RULE-N195`) — النتائج الحقيقية
| # | ما قاله الملخّص المُلصَق | ما قاسه المستودع |
|---|---|---|
| 1 | `MovementType` في `SalesSystem.Models` | ❌ **غير صحيح** — هو في `SalesSystem.DTO/Enums/CoreEnums.cs` |
| 2 | `MovementType` «ينقصه `OpeningBalance`» فقط | ❌ **أخطر من ذلك**: ترقيمه **متعارض كلياً** مع `InventoryTransactionType` — `SaleOut=2` مقابل `PurchaseReturn=2` · `SaleReturnIn=3` مقابل `Sale=3` · `PurchaseReturnOut=4` مقابل `SaleReturn=4` · `Adjustment=7` مقابل `Count=7`. «إضافة الناقص بنفس الأرقام» **مستحيلة** — تحتاج إعادة ترقيم تُفسد المعنى |
| 3 | هل `MovementType` (DTO) مستهلك؟ | **صفر مستهلك** — لا `SaleOut`/`PurchaseIn`/`SaleReturnIn`/`PurchaseReturnOut` في أي ملف، ولا متغيّر من نوعه |
| 4 | التعداد الحيّ | `InventoryTransactionType` (`Common/Enums`) = **12 قيمة كاملة** بما فيها `OpeningBalance = 10`، وهو نوع `InventoryTransaction.MovementType` المُحوَّل إلى `tinyint` |
| 5 | عيب الرصيد الافتتاحي | **مؤكَّد بالقراءة**: `frmOpeningStock` ← `AdjustmentApi.CreateAsync(AdjustmentType: 1)` ← `InventoryAdjustmentService.PostAsync` يكتب `InventoryTransactionType.Adjustment` (8) ونصّه «تسوية مخزون». و`InventoryAdjustmentType` لا يحمل `Opening` أصلاً (Addition=1 · Deduction=2 · Correction=3) |
| 6 | تعارض التوثيق | `docs/database-schema.md` §5 يقول `AdjustmentType: Opening=1 · Increase=2 · Shortage=3 · Damage=4` بينما الكود Addition/Deduction/Correction 1/2/3 |
| 7 | قيد قاعدة البيانات | **لا `CHECK` على `AdjustmentType`** ⇒ إضافة قيمة 4 آمنة بلا هيكل وبلا ترحيل |

## 3. داخل النطاق (قائمة مغلقة)
| الملف | التغيير |
|---|---|
| `SalesSystem/SalesSystem.Common/Enums/InventoryAdjustmentType.cs` | إضافة `Opening = 4` (**إضافة فقط — لا إعادة ترقيم**) |
| `SalesSystem/SalesSystem.Business/Services/InventoryAdjustmentService.cs` | `PostAsync`/`CancelAsync`: فرع `Opening` = زيادة · نوع الحركة `OpeningBalance` (10) + نص «رصيد افتتاحي» · `GetAdjustmentTypeName` |
| `SalesSystem/SalesSystem.DTO/Enums/CoreEnums.cs` | حذف تعداد `MovementType` (7 قيم · صفر مستهلك) — يبقى `InventoryTransactionType` البيت الواحد |
| `SalesSystem/SalesSystem.Desktop/Screens/Inventory/Forms/frmOpeningStock.cs` | `AdjustmentType: 1 // Opening` ← الثابت `(byte)InventoryAdjustmentType.Opening` |
| `SalesSystem/SalesSystem.Desktop/Services/Mock/MockInventoryAdjustmentDesktopService.cs` | اسم «رصيد افتتاحي» + أثر `Opening` = زيادة (`RULE-N167` تكافؤ) |

## 4. خارج النطاق
`Models/**` · `DataAccess/Configurations/**` · `Migrations/**` · `Seeders/**` · أي `I*DesktopService` · بقية الشاشات · `frmMain` · طبقة المحاسبة (مهمة `TASK-03` لاحقاً) · إعادة ترقيم `InventoryAdjustmentType` (يفسد صفوفاً قائمة) · إضافة `MovementType` إلى أي شاشة.

## 5. الأدلة
- أوامر القياس: `grep MovementType` (113 نتيجة) · `grep SaleOut|PurchaseIn|SaleReturnIn|PurchaseReturnOut` (صفر) · `grep AdjustmentType` في `InventoryAdjustmentConfiguration.cs` (لا `CHECK`).
- فجوة تكافؤ مفتوحة (خارج هذه المهمة): `MockInventoryAdjustmentDesktopService.PostAsync` **لا يُنشئ سجل حركة** للتسوية — فالحركة لا تظهر في `frmListInventoryTransactions` في وضع التجربة.
