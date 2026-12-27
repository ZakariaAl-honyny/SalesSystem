# G6 — المبيعات ونقطة البيع (POS)

- **الترتيب:** 6 من 9 · **الاعتمادية:** G2, G3, G4 · **الحالة:** `Owner Approved`
- **الشاشات الفعلية (4 + 3 تقارير):** `frmAddUpdateSalesInvoice`, `frmListSales`, `frmSalesInvoiceSelection`, `frmPOS`
- **التقارير الأساسية:** `frmSalesReport`, `frmDailySalesReport`, `frmProductProfitabilityReport`

## حالات الاختبار المرتبطة (`TC-G6-*`)
| Test ID | الوصف | النوع | الحالة |
|---|---|---|---|
| `TC-G6-001` | إنشاء/تعديل مسودة بيع وإدخال أصناف/باركود ومجاميع (`LineTotal`/`NetTotal`) | Unit + Manual | Not Run |
| `TC-G6-002` | ترحيل بيع: خصم FIFO/FEFO (`RULE-N210`) ورفض كمية أكبر من الرصيد | Integration + Manual | Not Run |
| `TC-G6-003` | احتساب تكلفة السطر والربح من الدفعات (`RULE-N211`) وتطابق تقرير الربحية | Integration + Manual | Not Run |
| `TC-G6-004` | إلغاء مسودة بيع + رفض إلغاء فاتورة بيع مُرحَّلة (العكس بمرتجع بيع) | Integration + Manual | Not Run |
| `TC-G6-005` | بند تحقق المبيعات (تجزئة + جملة): تغيير وضع البيع يبدّل سعر الصنف المعروض/المحتسب ويُحسب `LineTotal` بالسعر الصحيح | Manual | Not Run |

> `TC-G6-005` مصدره قرار المالك 2026-12-26 (إلغاء `G4-04` وتحويل بند تحقق المبيعات إلى بطاقة G6).

> **قاعدة 2026-12-26 تُطبَّق على المبيعات عند G6 (قرار المالك — `RULE-N263` · `BR-034` · `ISS-037`):** `SalesService.CancelAsync` يرفض المُرحَّلة بالرسالة «لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)» · زر الإلغاء في `frmListSales` للمسودة فقط وفي `frmAddUpdateSalesInvoice` لا يظهر للمُرحَّل · الصف `TC-G6-004` يُحدَّث في G6 إلى: «إلغاء مسودة بيع + رفض إلغاء فاتورة بيع مُرحَّلة (العكس بمرتجع بيع)».

## العيوب المرتبطة (`ISS-*`)
*(مرجع `docs/QUALITY/ISSUES-REGISTER.md` — التفاصيل الكاملة هناك)*

| Issue ID | الشاشة / الملف | الخطورة | الحالة | الخطاف |
|---|---|---|---|---|
| `ISS-038` | `SalesService.CancelAsync` | Blocker | `Closed` | قراءة ما بعد الحفظ بالفلتر العام (`L-24`) |
| `ISS-039` | `SalesReturnService.CancelAsync` | Blocker | `Closed` | نفس نمط القراءة بعد الحفظ |
| `ISS-040` | `SalesService.CancelAsync` | Major | `Closed` | لا إلغاء للمُرحَّل (`RULE-N263`) |
| `ISS-041` | `MockSalesInvoiceDesktopService.CancelAsync` | Major | `Closed` | حارس الإلغاء بالنص الحرفي + نوع القيد `SaleReturn` |
| `ISS-042` | `frmListSales` | Major | `Closed` | زر/بند الإلغاء للمسودة فقط + `Info` الإرشاد |
| `ISS-043` | `frmAddUpdateSalesInvoice` | Major | `Closed` | إخفاء زر الإلغاء للمُرحَّل |
| `ISS-044` | `SalesService.GetByIdAsync` | Major | `Closed` | الملغاة قابلة للقراءة (`IgnoreFilters`) |
| `ISS-045` | `SalesService.GetAllAsync` + Mock | Major | `Closed` | فلتر «ملغاة»/«الكل» |
| `ISS-046` | `SalesService.GetAllAsync` + Mock | Major | `Closed` | البحث الرقمي `Id`/`InvoiceNo` + بحث Mock شامل |
| `ISS-047` | `SalesReportDto` + `ReportRepository` + Mock | Major | `Closed` | `InvoiceNo` الحقيقي (`RULE-N254`) · `SalesReportDtoTests` |
| `ISS-048` | `MockSalesInvoiceDesktopService.CreateAsync` + `MockData` | Major | `Closed` | `SalesAutoPost` (تكافؤ G5-04) |
| `ISS-049` | `frmListSales` | Major | `Closed` | `Enter` في البحث لا يفتح مستنداً جديداً (`RULE-N193`) |
| `ISS-050` | `frmListSales` | Minor | `Closed` | حذف `cbFilterBy` + بحث مباشر + `PlaceholderText` (`L-07`/`L-21`) |
| `ISS-051` | `frmSalesInvoiceSelection` | Minor | `Closed` | `PlaceholderText` للبحث (`L-21`) |
| `ISS-052` | `frmListSales` | Minor | `Closed` | مزامنة بنود قائمة السياق مع الأزرار (`L-28`) |
| `ISS-053` | `frmAddUpdateSalesInvoice` | Minor | `Closed` | `Visible = Enabled` لزر إلغاء المرتجع |
| `ISS-054` | `frmPOS` | Minor | `Deferred` | `ExpiryDate: null` — يحتاج قرار مالك (`RULE-N235`) |
| `ISS-055` | `frmPOS` + `frmAddUpdateSalesInvoice` | Minor | `Deferred` | تكرار التقريب المالي (`RULE-N172`) — عائلة `ISS-034` |
| `ISS-056` | `MockSalesInvoiceDesktopService.GetAllAsync` | Minor | `Deferred` | بحث رقمي جزئي في Mock مقابل دقيق في الحقيقي (مع G5) |
| `ISS-057` | 4 مواضع | Minor | `Deferred` | نص الرفض الموحّد في 4 مواضع (`RULE-N171`) |
| `ISS-058` | `SalesService.CancelAsync` | Minor | `Deferred` | تعليق الفرع الميت (`L-28`) — شريحة تنظيف |
| `ISS-059` | `frmListSales.txtFilterValue_KeyPress` | Minor | `Deferred` | فرع `Enter` الميت بعد `WireEnterAsTab` الثنائي (موروث من G5) |

## جولات المراجعة
- **الجولة 1 — `code-reviewer`:** FAIL — 0 Blocker · 1 Major · 6 Minor (الأمن مُشغَّل: 0/0/0).
- **جولة إصلاح (3 ملفات):** تثبيت نمط G5 لِـ`Enter` · `Visible = Enabled` للمرتجع · مطابقة `Id` في البحث · ثوابت حالة في Mock.
- **إعادة مراجعة تفاضلية — `code-reviewer`:** PASS — 0 Blocker · 0 Major · 1 Minor (فرع `Enter` الميت في `txtFilterValue_KeyPress` — موروث حرفياً من مرجع G5).

## مؤجَّل معتمد (2026-12-26)
- `ISS-054` — سطور POS ترسل `ExpiryDate: null` بينما المحرر يملأ للمنتهي أقرب تاريخ/اليوم (`RULE-N235`) — يحتاج قرار مالك وتوسيع نطاق.
- `ISS-055` — تكرار التقريب المالي (`Math.Round(…,2,AwayFromZero)` ×8 في `frmPOS` + `RoundMoney` محلي في المحرر) — بيت واحد مقترح (عائلة `ISS-034`).
- `ISS-056` — بحث رقمي جزئي في المحاكاة (`InvoiceNo.Contains`) مقابل دقيق في الحقيقي — مشترك مع `MockPurchaseInvoiceDesktopService` ⇒ يُوحَّد في شريحة واحدة.
- `ISS-057` — نص الرفض الموحّد مكتوب حرفياً في 4 مواضع (BLL · Mock · شاشتان) — دَين خفيف؛ يُستخرج لثابت واحد لاحقاً.
- `ISS-058` — فرع عكس المُرحَّل الميت في `SalesService.CancelAsync` — يُنظَّف في شريحة تنظيف.
- `ISS-059` — فرع `Enter` في `txtFilterValue_KeyPress` صار غير قابل للوصول بعد `WireEnterAsTab` الثنائي — تنظيف اختياري.

## بوابة الإغلاق
- [x] `dotnet build` 0 Error(s)
- [x] اختبارات آلية 110/110 (`Passed` · 0 Failed · 0 Skipped)
- [x] `code-reviewer` `PASS` — 0 Blocker · 0 Major · 1 Minor (فرع `Enter` الميت — موروث من G5؛ الأمن `0/0/0`)
- [x] اختبار المالك اليدوي (2026-12-27 — ✅ إقرار المالك بالإنهاء والرفع)
- إقرار المالك: «هل انتهينا؟ هل نرفع الآن؟ نعم نعم» (2026-12-27) — رفع عادي

> **ملاحظة مؤرخة — تحديث GX-IDENTITY (2026-12-27):** POS يعرض حقل رقم العميل (1 لـ«عميل نقدي») ويرسل المعرّف الحقيقي · المخزن/الصندوق في POS «الاسم (الرقم) — افتراضي» · محرر البيع يُسند «عميل نقدي» بمعرّفه لنقدي ويعرض رقمه · أُعيد ترقيم بذور المحاكاة (نقدي=1 · التجريبيون 2..8 · مورد افتراضي=1) — التفاصيل في `docs/QUALITY/MODULES/GX-IDENTITY/SLICE-CARD.md` (`RULE-N264`).
