# TASK-046 — تاريخ انتهاء كل دفعة حسب «الصنف ينتهي؟»

| الحقل | القيمة |
|---|---|
| الحجم | **L** — 3 طبقات (Models/DTO/BLL) + 3 شاشات + Mock + هيكل (عمودان) |
| المرحلة | Stage B — بطلب المالك 2026-11-23 + موافقة هيكل مكتوبة |
| الهيكل | ✅ **موافق عليه** — عمودان `date NULL` (`RULE-N198` البند 2) |
| الترحيل | ⛔ **لا يكتبه وكيل** — المالك يولّده ويشغّله (`RULE-N216`) |
| الحالة | 🔄 **مفتوحة — تنفيذ جارٍ** |

## 0. الموافقات المكتوبة (نصّ المالك الحرفي — `RULE-N166`/`RULE-N198`)
| # | التاريخ | نصّ المالك | ما يُغطّيه |
|---|---|---|---|
| 1 | 2026-11-23 | «we must set ExpiryDate for each and every Batch of any Product depending on if this product expired or not … frmOpeningStock.cs and … frmAddUpdatePurchaseInvoice.cs like as … frmAddUpdateSalesInvoice.cs and any screen needs to set ExpiryDate» + «use subagents for work fast» | **السلوك** المطلوب |
| 2 | 2026-11-23 | «**نعم — أضف العمودين (موصى به)**» (جواب سؤال الموافقة الهيكلية) | **الهيكل**: `PurchaseInvoiceLines.ExpiryDate` + `InventoryAdjustmentLines.ExpiryDate` — `date NULL` زيادة آمنة فقط |
| 3 | 2026-11-23 | «I will create and do everything about migration you just update code. this is my work register this at ai file like Agents.md» | **الترحيل للمالك وحده** ⇒ `RULE-N216` في `AGENTS.md` §2.42 + بند في §4 FORBIDDEN |
| 4 | 2026-11-23 | «**إلزامي إذا «ينتهي؟ = نعم» فقط (موصى به)**» | **قاعدة الإلزام**: `Product.TrackExpiry = true` ⇒ تاريخ مطلوب · `false` ⇒ الحقل معطّل/مخفي والدفعة `NULL` |

## 1. طلب المالك (نصّه)
> «we must set ExpiryDate for each and every Batch of any Product depending on if this product expired or not» — في `frmOpeningStock.cs` و`frmAddUpdatePurchaseInvoice.cs` «like as» `frmAddUpdateSalesInvoice.cs` «and any screen needs to set ExpiryDate».

## 2. القياس (`RULE-N195`) — مقيس على الملفات لا من الذاكرة
| # | الحقيقة | الدليل |
|---|---|---|
| 1 | `Product.TrackExpiry` («الصنف ينتهي؟») موجود ومعروض | `Models/Product.cs:40` · `frmCRUDCProductMaster.Designer.cs:278` |
| 2 | `InventoryBatch.ExpiryDate` (`date NULL`) + فهرس `IX_InventoryBatches_ExpiryDate` | `Models/InventoryBatch.cs:50` · `InventoryBatchConfiguration.cs:49,103` |
| 3 | `SalesInvoiceLine.ExpiryDate` (`date NULL`) + واجهة سطر في شاشة البيع | `Models/SalesInvoiceLine.cs:20,56,63` · `SalesInvoiceConfiguration.cs:70` · `frmAddUpdateSalesInvoice.cs:1818-1892,2567` |
| 4 | `InventoryTransactionLine.ExpiryDate` (`date NULL`) | `Models/InventoryTransactionLine.cs:39,89` |
| 5 | **`PurchaseInvoiceLine` بلا `ExpiryDate`** (12 عموداً) | `Models/PurchaseInvoiceLine.cs` كامل · `docs/database-schema.md:654-670` |
| 6 | **`InventoryAdjustmentLine` بلا `ExpiryDate`** (6 أعمدة) | `Models/InventoryAdjustmentLine.cs` كامل · `docs/database-schema.md:492-502` |
| 7 | `AddPurchaseBatchesAsync` **يقبل** `DateOnly? expiryDate` | `IFifoAllocationService.cs:17-26` · `FifoAllocationService.cs:35-44` |
| 8 | الشراء يمرّر `expiryDate: null` فرضاً | `PurchaseService.cs:479-480` |
| 9 | التسوية/الرصيد الافتتاحي يمرّر `null` فرضاً (موضعان) | `InventoryAdjustmentService.cs:192,218` |
| 10 | شاشة الشراء تبني أعمدة الشبكة وقت التشغيل (لا عمود انتهاء) | `frmAddUpdatePurchaseInvoice.cs:685-694` |
| 11 | `frmOpeningStock` ثمانية أعمدة في المصمّم (لا انتهاء) | `frmOpeningStock.Designer.cs:45-52` |
| 12 | `frmAddUpdateInventoryAdjustment` شبكة للقراءة فقط تُبنى بـ`_MakeColumn` | `frmAddUpdateInventoryAdjustment.cs:168` |

**الاستنتاج المقيس:** انتهاء الصلاحية لا يُفقد في الشاشة — الشاشة لا تملك حقلاً، والخدمة تمرّره `null` قسراً. **بلا عمودين على مستندَي الشراء والتسوية، كل دفعة تبقى `NULL`.**

## 3. سلّم البدائل (`RULE-N198` البند 3)
| الدرجة | البديل | الحكم |
|---|---|---|
| 1 | عمود قائم | ❌ لا يوجد أي عمود يحمل تاريخاً على السطرين |
| 2 | `SystemSettings` | ❌ قيمة واحدة لكل النظام — لا تحمل تاريخاً لكل سطر/دفعة |
| 3 | جدول جديد | ⚠️ يعمل لكنه أثقل (جدول + FK + حفظ + قراءة) — ليس الأصغر |
| 4 | **عمود جديد `NULL`** | ✅ **الأصغر والآمن** — زيادة فقط، والصفوف القائمة تبقى `NULL` |
| 5 | الرفض المُبلَّغ | — |

## 4. المقترح الهيكلي (زيادة آمنة فقط — بلا `DROP`/`ALTER COLUMN`/إعادة تسمية)
```sql
ALTER TABLE [PurchaseInvoiceLines]     ADD [ExpiryDate] date NULL;
ALTER TABLE [InventoryAdjustmentLines] ADD [ExpiryDate] date NULL;
```
- صفوف قائمة ⇒ `NULL` (لا كسر إدخال، لا تعبئة قسرية، لا `UPDATE` جماعي).
- لا فهرس (اختياري: فهرس غير فريد لاحقاً إن احتجناه للتقارير).
- خطة الرجوع: `ALTER TABLE … DROP COLUMN` بقرار المالك (لا تُنفَّذ إلا بموافقته).

## 5. النطاق (بعد الموافقة)
| الطبقة | العمل |
|---|---|
| Models | `PurchaseInvoiceLine.ExpiryDate` + `SetExpiryDate` · `InventoryAdjustmentLine.ExpiryDate` + وسيط في `Create` |
| Configurations | `HasColumnType("date")` للعمودين (بلا فهرس) |
| DTO | سطر طلب/عرض الشراء + سطر التسوية |
| BLL | `PurchaseService.PostAsync` يمرّر `item.ExpiryDate` · `InventoryAdjustmentService` يمرّر `line.ExpiryDate` · **إلزام** عندما `Product.TrackExpiry = true` برفض عربي |
| Desktop | `frmAddUpdatePurchaseInvoice` + `frmOpeningStock` + `frmAddUpdateInventoryAdjustment`: عمود + `DateTimePicker` (نمط `dtpLineExpiry` في شاشة البيع) · إلزام/إخفاء حسب «الصنف ينتهي؟» |
| Mock | تمرير التاريخ إلى `MockStockLedger.InboundBatch` (تكافؤ `RULE-N167`) |
| Migration | بيد المالك — لا يُشغّلها أي وكيل |

## 6. معيار الاكتمال
- `dotnet build` = 0 Errors.
- كل دفعة ناتجة عن شراء/رصيد افتتاحي/تسوية لصنف «ينتهي؟ = نعم» تحمل `ExpiryDate` غير `NULL`.
- صنف «ينتهي؟ = لا» ⇒ الحقل غير مطلوب والدفعة `NULL` (أو بتاريخ إن أدخله المستخدم — حسب قرار المالك).
- الاستعلام §12.6 (الثابت الذهبي) يبقى 0 صفوف.

## 7. التحقق اليدوي
شراء صنف ينتهي بلا تاريخ ⇒ رفض عربي ولا دفعة · بتاريخ ⇒ دفعة تحمله · رصيد افتتاحي كذلك · صنف لا ينتهي ⇒ بلا مطالبة · `frmExpiredProductsReport`/`frmListInventoryBatches` تعرض التاريخ · FEFO تعمل على الدفعات الجديدة.

## 8. سجل التنفيذ (2026-11-23)
| الجولة | المُنفَّذ | الملفات | الحالة |
|---|---|---|---|
| W1 | `database-engineer` — العمودان + `SetExpiryDate` + `Create(..., expiryDate = null)` | `Models/PurchaseInvoiceLine.cs` · `Models/InventoryAdjustmentLine.cs` · `Configurations/{PurchaseInvoice,InventoryAdjustment}Configuration.cs` | ✅ **4 ملفات · بلا ترحيل** |
| W1 | `backend-architect` — عقد الشراء + الحارس + تمرير التاريخ | `DTO/Requests/CreatePurchaseInvoiceRequest.cs` · `DTO/PurchaseInvoiceDtos.cs` · `Business/Services/PurchaseService.cs` | ✅ |
| W1 | `backend-architect` — عقد التسوية + `EnsureExpiryForIncreaseAsync` + تمرير التاريخ (موضعان) + سطر الحركة | `DTO/Requests/InventoryAdjustmentRequests.cs` · `DTO/Responses/InventoryAdjustmentDto.cs` · `Business/Services/InventoryAdjustmentService.cs` | ✅ |
| W1 | `backend-architect` — دفعة المرتجع الاحتياطية ترث تاريخ سطر البيع | `Business/Services/SalesReturnService.cs` | ✅ |
| W1 | **الجذر** — `AddPurchaseBatchesAsync` كان يُسقط `expiryDate` | `Business/Services/FifoAllocationService.cs` (+1 سطر) | ✅ `Inventory.md` §12.5 بند 18 |
| W2 | `ui-agent` — `TracksExpiry` + `EnsureExpiry` + بيت واحد لظهور الحقل | `Controls/Common/ctrlLineEntryPanel.cs` | ✅ |
| W2 | `ui-agent` — عمود «الانتهاء» + كاش `TrackExpiry` + الحفظ + إعادة التحميل + حارس الوضع | `Screens/All Invoices Screens/Purchases/frmAddUpdatePurchaseInvoice.cs` | ✅ |
| W2 | `ui-agent` — حقل + عمود + حارس + كاش | `Screens/Inventory/Forms/frmOpeningStock.{cs,Designer.cs}` | ✅ |
| W2 | `ui-agent` — حقل + عمود + حارس + استعادة | `Screens/Inventory/Forms/frmAddUpdateInventoryAdjustment.{cs,Designer.cs}` | ✅ |
| W2 | البيت الواحد للتحويل `DateTime? → DateOnly?` + إزالة 6 نسخ مكرّرة | `Common/Helpers/DateTimeExtensions.cs` · `PurchaseService.cs` · `InventoryAdjustmentService.cs` · `SalesReturnService.cs` · `SupplierPaymentService.cs` | ✅ **1 تصريح · 0 نسخة** |
| W3 | تكافؤ Mock (دفعة تحمل التاريخ + رفض عربي) | `Services/Mock/MockStockLedger.cs` · `MockInventoryAdjustmentDesktopService.cs` · `MockPurchaseInvoiceDesktopService.cs` · `MockPurchasesData.cs` | 🔄 جارية |

**البناء:** `dotnet build .\SalesSystem.slnx --no-incremental` ⇒ **0 Errors / 113 Warning(s)** · التحذير الجديد **واحد** (`frmAddUpdateInventoryAdjustment.cs:239` CS8602) ويُصلَح في W3.

**بواقي مفتوحة:** `PurchaseReturnService.cs:315` (إلغاء مرتجع شراء يعيد الدفعة بـ`expiryDate: null` — قرار صريح بيد المالك) · `TryIncrementExisting` في المسح السريع (يزيد الكمية بلا المرور على حقل الانتهاء) · **الترحيل لم يُنشأ ولم يُشغَّل — للمالك (`RULE-N216`)**.

## 8. جولة 2026-12-14 — إغلاق تكافؤ الـMock (Stage B)

### القياس قبل الموجة
| # | الحقيقة المقيسة | الدليل |
|---|---|---|
| 1 | المسار الحقيقي مكتمل: الشراء يمرّر `item.ExpiryDate` في **5** مواضع | `PurchaseService.cs:165,261,340,451,495-501` |
| 2 | التسوية/الافتتاحي يمرّران `line.ExpiryDate` + `EnsureExpiryForIncreaseAsync` | `InventoryAdjustmentService.cs:191,199,222,230,484-494` |
| 3 | الشاشات الثلاث ترسل التاريخ | `frmAddUpdatePurchaseInvoice.cs:594` · `frmOpeningStock.cs:767,1156` · `frmAddUpdateInventoryAdjustment.cs:257,801` |
| 4 | **الفجوة الحيّة:** الـMock لا ينقل التاريخ — `InboundBatch` بلا حقل، و`RecordIncreaseBatches` يكتب `ExpiryDate: null` | `MockStockLedger.cs:53-58,191` |

### ما نُفِّذ (Mock فقط — صفر باك-إند وصفر هيكل)
| الملف | التغيير |
|---|---|
| `MockStockLedger.cs` | `InboundBatch` + `DateOnly? ExpiryDate` · `RecordIncreaseBatches` يكتبه في `InventoryBatchDto` |
| `MockInventoryAdjustmentDesktopService.cs` | `ExpiryDate` من الطلب ← السطر ← `_BaseLineEffect` ← `InboundBatch` · رفض `TrackExpiry = true` بلا تاريخ بنص BLL حرفياً قبل أي كتابة |
| `MockInventoryData.cs` | دفعة `ADJ-ADJ-2026-001-1` (سكر · 3 · 800) لتُلغى التسوية المزروعة بأمان · تاريخ `2027-06-30` لسطر المسودة `ADJ-2026-003` |

### المراجعة المستقلة
`0 Blocker / 0 Major / 6 Minor` — أُغلقت: اسم البيت في تعليق رقم الدفعة · ادعاء `RULE-N206` · إرجاع سلوك «الرصيد الافتتاحي = الفرق المطلق» · إضافة الجرد إلى خريطة الفجوات · مدى `NextBatchId (1..7)`. **مؤجَّل:** تكلفة سطر الحركة (800 مقابل 180) — توثيقي.

### Blocker محوَّل (خارج الشريحة — لم يُلمس)
مسار التسوية الحقيقي يحرّك `ActualQuantity` بينما الشاشة والـMock يستخدمان الفرق ⇒ إفراط بمقدار المتوقع. **`TASK-053` مفتوحة بقرار مالك** — لا يُصلَح الـMock ليقلّد عيباً.

### البناء
`Build succeeded · 0 Error(s) · 105 Warning(s)` — بناء كامل بعد إغلاق كل ملاحظات المراجعة.

### قائمة الاختبار اليدوي
| # | الشاشة | الخطوة | النتيجة المتوقعة |
|---|---|---|---|
| 1 | الرصيد الافتتاحي/التسوية (Mock) | صنف «ينتهي؟ = نعم» · زيادة بلا تاريخ · ترحيل | رفض عربي بنص BLL · لا رصيد ولا دفعة |
| 2 | نفسها | نفس السطر بتاريخ | نجاح · الدفعة تحمل التاريخ |
| 3 | نفسها | صنف «ينتهي؟ = لا» بلا تاريخ | نجاح · دفعة بلا تاريخ |
| 4 | `frmListInventoryAdjustments` | إلغاء `ADJ-2026-001` | ينجح · تُغلق الدفعة بلا FIFO |
| 5 | نفسها | ترحيل المسودة `ADJ-2026-003` | ينجح · دفعة معجون الطماطم بتاريخ `2027-06-30` |

**الترحيل للمالك:** العمودان `PurchaseInvoiceLines.ExpiryDate` و`InventoryAdjustmentLines.ExpiryDate` لا يعملان على القاعدة الحيّة قبل توليد الترحيل وتشغيله بيد المالك (`RULE-N216`).

لم يُكتب أي اختبار آلي — الاختبار مسؤولية المالك (AGENTS.md §2.31)
