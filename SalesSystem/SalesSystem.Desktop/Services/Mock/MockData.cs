using SalesSystem.DTO;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية مشتركة لاختبار واجهة المستخدم بدون API أو قاعدة بيانات.
/// </summary>
internal static class MockData
{
    // ═══════════════════════════════════════════════
    // العملاء — Customers
    // ═══════════════════════════════════════════════
    // ⚠️ قاعدة الرصيد (مصدر حقيقة واحد = المستندات): CurrentBalance لعميل = مجموع
    // RemainingAmount لفواتير البيع **المرحّلة فقط** (Status == 2) الخاصة به — نفس
    // ما يحسبه تقرير الأعمار (MockReportDesktopService.BuildAgingRow) وما تعرضه لوحة
    // التحكم (TotalReceivables).
    // المسودة (1001 · 1004 · 1006) والملغاة (1003) لا تُحتسب لأنها ليست استحقاقاً بعد:
    //   1 عميل نقدي                → لا فواتير = 0 (يقابل DefaultCashCustomerId في DbSeeder = 1)
    //   2 أحمد محمد علي            → 1007 متبقي 17,500 − سند قبض مرحّل 17,500 = 0
    //   3 شركة النور للتجارة       → 1002 متبقي 175,000 − مرتجع بيع مرحّل 50,000 − سند قبض مرحّل 125,000 = 0
    //   4 مؤسسة اليمن الحديثة      → لا فاتورة مرحّلة (1004 مسودة) = 0
    //   5 محمد عبدالرحمن السالمي   → 1005 متبقي 32,500 − 20,000 مدفوع مع الفاتورة = 12,500
    //   6 عبدالله حسن المقطري      → لا فاتورة مرحّلة (1003 ملغاة) = 0
    //   7 محلات البدر              → لا فاتورة مرحّلة (1006 مسودة) = 0
    //   8 سالم أحمد باوزير         → لا فواتير = 0
    // R-14 (TASK-066): الفواتير المُرحّلة تحمل CashBoxId (1005 مختلط مدفوع 20,000 · 1002 و1007 آجل بدفع 0)،
    // والمدفوع مع الفاتورة (1002 · 1007) = 0 لأن التحصيل جاء بسندي القبض المرحّلين — فلا رصيد سالب في المحاكاة.
    // TASK-070 (Minor #6): 1001 · 1002 · 1007 كانت «نقدي» بدفع 0 وهو مخالف لقاعدة «نقدي = دفع كامل» فصارت «آجل».
    // ممنوع تعديل هذه القيم وحدها: أي تغيير هنا يجب أن يقابله مستند مرحّل بنفس المتبقي.
    public static List<CustomerDto> Customers { get; } = new()
    {
        // 1 عميل نقدي — يقابل العميل النقدي الافتراضي المزروع في القاعدة (DefaultCashCustomerId · DbSeeder)
        new CustomerDto(1, "عميل نقدي", null, null, null, 0m, true, null, "بيع نقدي", 0m),
        new CustomerDto(2, "أحمد محمد علي", "777123456", "ahmed@email.com",
            "شارع الزبيري - صنعاء", 500000m, true, null, null, 0m),
        new CustomerDto(3, "شركة النور للتجارة", "777987654", "alnoor@trade.com",
            "شارع الستين - صنعاء", 2000000m, true, null, "عميل جملة", 0m),
        new CustomerDto(4, "مؤسسة اليمن الحديثة", "733456789", null,
            "شارع تعز - عدن", 1000000m, true, null, null, 0m),
        new CustomerDto(5, "محمد عبدالرحمن السالمي", "771234567", null,
            "حجة - ميدي", 200000m, true, null, null, 12500m),
        new CustomerDto(6, "عبدالله حسن المقطري", "778889990", null,
            "ذمار - شارع جمال", 0m, true, null, null, 0m),
        new CustomerDto(7, "محلات البدر للمواد الغذائية", "775556667", "albadr@food.com",
            "إب - شارع الحرية", 3000000m, true, null, "جملة", 0m),
        new CustomerDto(8, "سالم أحمد باوزير", "770001112", null,
            "الحديدة - شارع الصيادلة", 0m, false, null, "معطل", 0m)
    };

    /// <summary>معرّف العميل النقدي الافتراضي في بيانات التجربة (يقابل DefaultCashCustomerId في DbSeeder = 1).</summary>
    public const int DefaultCashCustomerId = 1;

    // ═══════════════════════════════════════════════
    // المخازن — Warehouses
    // ═══════════════════════════════════════════════
    public static List<WarehouseDto> Warehouses { get; } = new()
    {
        new WarehouseDto(1, "المخزن الرئيسي", "01-234567", "شارع الستين - صنعاء", "المخزن الرئيسي للمحل", true),
        new WarehouseDto(2, "مخزن المعرض", "01-765432", "شارع الزبيري - صنعاء", "مخزن معرض العرض", true),
        new WarehouseDto(3, "مخزن الفرع - عدن", null, "عدن - المنصورة", "مخزن فرع عدن", true)
    };

    // ═══════════════════════════════════════════════
    // الصناديق النقدية — Cash Boxes
    // ═══════════════════════════════════════════════
    public static List<CashBoxDto> CashBoxes { get; } = new()
    {
        // Id, Name, Description, IsActive — الهوية تطابق DbSeeder: الصندوق الرئيسي = 1
        new CashBoxDto(
            1, "الصندوق الرئيسي",
            "الصندوق النقدي الافتراضي للمنشأة", true),
        new CashBoxDto(
            2, "صندوق المعرض",
            "صندوق نقطة البيع في المعرض", true)
    };

    // ═══════════════════════════════════════════════
    // المنتجات — Products
    // ═══════════════════════════════════════════════
    // معرّفات المجموعات تطابق MockLookupsData.Categories (1..8) حتى تظهر «مجموعة الصنف» صحيحة.
    // لا باركود على الصنف: الباركود لكل وحدة في ProductUnits، وProductDto.Barcode قيمة مشتقة (TASK-031).
    // الأصناف 11–13 مضافة خصيصاً لاختبار آلة الحالة والتصفية في دليل الأصناف:
    //   11 = صنف معطّل (اختبار «إعادة التنشيط» + «عرض غير النشط»)
    //   12 = صنف نافد (اختبار «النافد فقط»)
    //   13 = صنف تحت حد الطلب (اختبار «تحت حد الطلب»)
    public static List<ProductDto> Products { get; } = new()
    {
        new ProductDto(1,  "شاي ليبتون 250غ",          1, "مشروبات ومياه",   null,  10m, false, null, true, CurrentStock: 240m),
        new ProductDto(2,  "زيت نباتي 1 لتر",          4, "مواد غذائية",     null,  20m, false, null, true, CurrentStock:  80m),
        new ProductDto(3,  "أرز بسمتي 5 كغ",           4, "مواد غذائية",     null,  15m, false, null, true, CurrentStock:  60m),
        new ProductDto(4,  "سكر أبيض 1 كغ",            4, "مواد غذائية",     null,  25m, false, null, true, CurrentStock: 480m),
        new ProductDto(5,  "دقيق فاخر 2 كغ",           4, "مواد غذائية",     null,  10m, false, null, true, CurrentStock: 120m),
        new ProductDto(6,  "معجون طماطم 400غ",         5, "معلبات",          null,  30m, true,  null, true, CurrentStock:  90m),
        new ProductDto(7,  "تونا معلبة 185غ",          5, "معلبات",          null,  20m, true,  null, true, CurrentStock:  45m),
        new ProductDto(8,  "حليب مجفف 900غ",           2, "منتجات ألبان",    null,  10m, true,  null, true, CurrentStock:  30m),
        new ProductDto(9,  "مناديل ورقية 150 ورقة",    6, "منظفات",          null,  50m, false, null, true, CurrentStock: 200m),
        new ProductDto(10, "صابون غسيل 1 كغ",          6, "منظفات",          null,  30m, false, null, true, CurrentStock:  75m),

        // ── أصناف الاختبار ──
        new ProductDto(11, "بسكويت شاي 100غ",          3, "حلويات وبسكويتات", "صنف معطّل لاختبار إعادة التنشيط", 15m, false, null, false, CurrentStock: 40m),
        new ProductDto(12, "مياه معدنية 1.5 لتر",      1, "مشروبات ومياه",   "صنف نافد لاختبار تصفية النافد",   30m, false, null, true,  CurrentStock:  0m),
        new ProductDto(13, "عصير برتقال 1 لتر",        1, "مشروبات ومياه",   "صنف تحت حد الطلب",                20m, true,  null, true,  CurrentStock:  8m)
    };

    // ═══════════════════════════════════════════════
    // وحدات المنتجات — Product Units
    // ═══════════════════════════════════════════════
    public static List<ProductUnitDto> ProductUnits { get; } = new()
    {
        // Id, ProductId, UnitId, UnitName, ConversionFactor, IsBaseUnit,
        // Barcode, SalePrice, WholesalePrice, CostPrice, MaxDiscountAmount
        new ProductUnitDto(1,  1,  1, "قطعة",  1m, true,
            "6200000000011", 150m, 140m, 120m, 10m),
        new ProductUnitDto(2,  2,  1, "زجاجة", 1m, true,
            "6200000000028",  80m, null,  65m, null),
        new ProductUnitDto(3,  3,  1, "كيس",   1m, true,
            null,             60m, 55m,  50m,  5m),
        new ProductUnitDto(4,  4,  1, "كيس",   1m, true,
            null,            200m, null, 180m, null),
        new ProductUnitDto(5,  5,  1, "كيس",   1m, true,
            "6200000000059", 120m, 115m, 105m, null),
        new ProductUnitDto(6,  6,  1, "علبة",  1m, true,
            null,             90m, null,  75m, null),
        new ProductUnitDto(7,  7,  1, "علبة",  1m, true,
            null,             45m, null,  38m, null),
        new ProductUnitDto(8,  8,  1, "علبة",  1m, true,
            null,             30m, null,  25m, null),
        new ProductUnitDto(9,  9,  1, "علبة",  1m, true,
            null,            200m, null, 170m, null),
        new ProductUnitDto(10, 10, 1, "كيس",   1m, true,
            null,             75m, null,  62m, null),

        // ── وحدات الكرتون — لاختبار الأحجام المتعددة والتحقق من المتاح لكل وحدة ──
        new ProductUnitDto(11, 1,  2, "كرتون", 12m, false,
            "6200000001111", 1700m, 1650m, 1400m, 50m),
        new ProductUnitDto(12, 4,  2, "كرتون", 24m, false,
            "6200000004411", 4500m, 4400m, 4000m, 100m),
        new ProductUnitDto(13, 9,  2, "كرتون", 10m, false,
            "6200000009911", 1800m, 1750m, 1600m, 40m),

        // ── وحدات الأصناف المضافة للاختبار (11 معطّل · 12 نافد · 13 تحت حد الطلب) ──
        new ProductUnitDto(14, 11, 5, "علبة", 1m, true,
            "6200000011011",  50m, null,  40m, null),
        new ProductUnitDto(15, 12, 1, "حبة",  1m, true,
            "6200000012018",  25m, null,  18m, null),
        new ProductUnitDto(16, 13, 1, "حبة",  1m, true,
            "6200000013015",  60m, null,  45m, null)
    };

    // ═══════════════════════════════════════════════
    // فواتير البيع — Sales Invoices
    // ═══════════════════════════════════════════════
    private static List<SalesInvoiceDto> _invoices = CreateSeedInvoices();
    public static List<SalesInvoiceDto> Invoices => _invoices;

    /// <summary>
    /// G6-M9 — إعداد الترحيل التلقائي لفواتير البيع في وضع المحاكاة، نظير مفتاح
    /// <c>AutoPostInvoices</c> في <c>SystemSettings</c> (DbSeeder: <c>"true"</c>).
    /// نظير <c>MockPurchasesData.PurchaseAutoPost</c> (G5-04) — الافتراضي <c>true</c> كما البذرة الحقيقية،
    /// يستهلكه <c>MockSalesInvoiceDesktopService.CreateAsync</c>.
    /// </summary>
    public static bool SalesAutoPost { get; set; } = true;

    private static List<SalesInvoiceDto> CreateSeedInvoices()
    {
        return new List<SalesInvoiceDto>
        {
            // فاتورة 1: مسودة — أحمد محمد — بدون خصم — آجل (لم تُدفع؛ كانت «نقدي» بدفع 0 — TASK-070 Minor #6)
            CreateInvoice(
                id: 1, invoiceNo: 1001, custId: 2, custName: "أحمد محمد علي",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-5),
                payType: 2, status: 1, paid: 0m, disc: 0m, other: 0m, notes: null,
                lines: new[]
                {
                    (1, 1, "شاي ليبتون 250غ",  5m,  500m,  1),
                    (2, 2, "زيت نباتي 1 لتر",   3m, 1500m,  2),
                    (3, 4, "سكر أبيض 1 كغ",   10m,  800m,  4)
                }),

            // فاتورة 2: مرحل — شركة النور — بدون خصم — آجل (TASK-070 Minor #6) — محصّلة بسند القبض 1002 (125,000 بعد مرتجع البيع 50,000)
            CreateInvoice(
                id: 2, invoiceNo: 1002, custId: 3, custName: "شركة النور للتجارة",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-3),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m, notes: "بيع جملة", cashBoxId: 1,
                lines: new[]
                {
                    (4, 3, "أرز بسمتي 5 كغ",    20m, 3500m,  3),
                    (5, 6, "معجون طماطم 400غ",  50m,  600m,  6),
                    (6, 7, "تونا معلبة 185غ",   30m, 1000m,  7),
                    (7, 8, "حليب مجفف 900غ",    10m, 4500m,  8)
                }),

            // فاتورة 3: ملغية — عبدالله المقطري
            CreateInvoice(
                id: 3, invoiceNo: 1003, custId: 6, custName: "عبدالله حسن المقطري",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-10),
                payType: 2, status: 3, paid: 0m, disc: 0m, other: 0m, notes: "فاتورة ملغية",
                lines: new[]
                {
                    (8,  9, "مناديل ورقية 150 ورقة", 10m, 500m, 9),
                    (9, 10, "صابون غسيل 1 كغ",         5m, 700m, 10)
                }),

            // فاتورة 4: مسودة — مؤسسة اليمن الحديثة — خصم 5000 — لم تُدفع
            CreateInvoice(
                id: 4, invoiceNo: 1004, custId: 4, custName: "مؤسسة اليمن الحديثة",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-1),
                payType: 2, status: 1, paid: 0m, disc: 5000m, other: 0m, notes: null,
                lines: new[]
                {
                    (10, 1, "شاي ليبتون 250غ",  100m, 500m, 1),
                    (11, 5, "دقيق فاخر 2 كغ",    40m, 1200m, 5),
                    (12, 4, "سكر أبيض 1 كغ",     60m,  800m, 4)
                }),

            // فاتورة 5: مرحل — محمد السالمي — بدون خصم — مدفوعة جزئياً
            CreateInvoice(
                id: 5, invoiceNo: 1005, custId: 5, custName: "محمد عبدالرحمن السالمي",
                whId: 2, whName: "مخزن المعرض", date: DateTime.Today.AddDays(-2),
                payType: 3, status: 2, paid: 20000m, disc: 0m, other: 0m, notes: null, cashBoxId: 2,
                lines: new[]
                {
                    (13, 2, "زيت نباتي 1 لتر", 10m, 1500m, 2),
                    (14, 3, "أرز بسمتي 5 كغ",   5m, 3500m, 3)
                }),

            // فاتورة 6: مسودة — محلات البدر — بدون خصم — لم تُدفع
            CreateInvoice(
                id: 6, invoiceNo: 1006, custId: 7, custName: "محلات البدر للمواد الغذائية",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today,
                payType: 2, status: 1, paid: 0m, disc: 0m, other: 0m, notes: null,
                lines: new[]
                {
                    (15, 6, "معجون طماطم 400غ", 200m, 600m,  6),
                    (16, 7, "تونا معلبة 185غ",  100m, 1000m, 7)
                }),

            // فاتورة 7: مرحل — أحمد محمد — آجل (TASK-070 Minor #6) — محصّلة بسند القبض 1001
            CreateInvoice(
                id: 7, invoiceNo: 1007, custId: 2, custName: "أحمد محمد علي",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today,
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m, notes: null, cashBoxId: 1,
                lines: new[]
                {
                    (17, 1, "شاي ليبتون 250غ",           20m, 500m, 1),
                    (18, 9, "مناديل ورقية 150 ورقة",    15m, 500m, 9)
                }),

            // ═══ بذور تغطية شاشة اختيار فواتير البيع (بلاغ المالك 2026-12-28): فاتورة مُرحَّلة آجلة لكل عميل ═══
            // مُضافة فقط (لا مساس بأي فاتورة قائمة) — بلا سندات قبض مرتبطة ⇒ المتبقي الفعلي = صافي الفاتورة.

            // فاتورة 8: مرحل — عميل نقدي — آجل — لم تُدفع (13,000)
            CreateInvoice(
                id: 8, invoiceNo: 1008, custId: 1, custName: "عميل نقدي",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-6),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (19, 1, "شاي ليبتون 250غ", 10m, 500m, 1),
                    (20, 4, "سكر أبيض 1 كغ",   10m, 800m, 4)
                }),

            // فاتورة 9: مرحل — أحمد محمد علي — آجل — لم تُدفع (16,000)
            CreateInvoice(
                id: 9, invoiceNo: 1009, custId: 2, custName: "أحمد محمد علي",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-5),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (21, 2, "زيت نباتي 1 لتر",  6m, 1500m, 2),
                    (22, 3, "أرز بسمتي 5 كغ",   2m, 3500m, 3)
                }),

            // فاتورة 10: مرحل — شركة النور للتجارة — آجل — لم تُدفع (63,000)
            CreateInvoice(
                id: 10, invoiceNo: 1010, custId: 3, custName: "شركة النور للتجارة",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-4),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع جملة آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (23, 3, "أرز بسمتي 5 كغ",    10m, 3500m, 3),
                    (24, 6, "معجون طماطم 400غ",  20m,  600m, 6),
                    (25, 4, "سكر أبيض 1 كغ",     20m,  800m, 4)
                }),

            // فاتورة 11: مرحل — مؤسسة اليمن الحديثة — آجل — لم تُدفع (58,000)
            CreateInvoice(
                id: 11, invoiceNo: 1011, custId: 4, custName: "مؤسسة اليمن الحديثة",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-3),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (26, 1, "شاي ليبتون 250غ",   20m,  500m, 1),
                    (27, 5, "دقيق فاخر 2 كغ",    20m, 1200m, 5),
                    (28, 4, "سكر أبيض 1 كغ",     30m,  800m, 4)
                }),

            // فاتورة 12: مرحل — محمد عبدالرحمن السالمي — آجل — لم تُدفع (14,500)
            CreateInvoice(
                id: 12, invoiceNo: 1012, custId: 5, custName: "محمد عبدالرحمن السالمي",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-2),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (29, 2, "زيت نباتي 1 لتر",  5m, 1500m, 2),
                    (30, 3, "أرز بسمتي 5 كغ",   2m, 3500m, 3)
                }),

            // فاتورة 13: مرحل — عبدالله حسن المقطري — آجل — لم تُدفع (4,100)
            CreateInvoice(
                id: 13, invoiceNo: 1013, custId: 6, custName: "عبدالله حسن المقطري",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-1),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (31, 9,  "مناديل ورقية 150 ورقة", 4m, 500m, 9),
                    (32, 10, "صابون غسيل 1 كغ",       3m, 700m, 10)
                }),

            // فاتورة 14: مرحل — محلات البدر للمواد الغذائية — آجل — لم تُدفع (60,500)
            CreateInvoice(
                id: 14, invoiceNo: 1014, custId: 7, custName: "محلات البدر للمواد الغذائية",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today,
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع جملة آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (33, 6, "معجون طماطم 400غ", 30m,  600m, 6),
                    (34, 7, "تونا معلبة 185غ",  20m, 1000m, 7),
                    (35, 8, "حليب مجفف 900غ",    5m, 4500m, 8)
                }),

            // فاتورة 15: مرحل — سالم أحمد باوزير (عميل غير نشط) — آجل — لم تُدفع (11,000)
            CreateInvoice(
                id: 15, invoiceNo: 1015, custId: 8, custName: "سالم أحمد باوزير",
                whId: 1, whName: "المخزن الرئيسي", date: DateTime.Today.AddDays(-1),
                payType: 2, status: 2, paid: 0m, disc: 0m, other: 0m,
                notes: "بيع آجل — تغطية شاشة اختيار الفواتير", cashBoxId: 1,
                lines: new[]
                {
                    (36, 8, "حليب مجفف 900غ",  2m, 4500m, 8),
                    (37, 1, "شاي ليبتون 250غ", 4m,  500m, 1)
                })
        };
    }

    /// <summary>
    /// مساعد لإنشاء فاتورة بيع مع التحقق من صحة الحسابات المالية.
    /// </summary>
    private static SalesInvoiceDto CreateInvoice(
        int id, int invoiceNo, int custId, string custName,
        int whId, string whName, DateTime date, byte payType, byte status,
        decimal paid, decimal disc, decimal other, string? notes,
        (int lineId, int productId, string productName, decimal qty, decimal price, int unitId)[] lines,
        int? cashBoxId = null)
    {
        var items = lines.Select(l =>
        {
            decimal lineTotal = l.qty * l.price;
            // R-14: تكلفة الوحدة من بيانات التجربة (ProductUnits.CostPrice) كي لا تسقط تقارير التكلفة إلى سعر افتراضي.
            decimal unitCost = ProductUnits.FirstOrDefault(u => u.Id == l.unitId)?.CostPrice ?? 0m;
            // ISS-094 — RULE-N217: صنف «ينتهي؟ = نعم» يستلزم تاريخ انتهاء على سطر الفاتورة الأصلية
            // (تاريخ نسبي +6 أشهر غير منتهٍ)، و«ينتهي؟ = لا» يبقى null.
            DateTime? expiryDate = Products.FirstOrDefault(p => p.Id == l.productId)?.TrackExpiry == true
                ? DateTime.Today.AddMonths(6)
                : null;
            return new SalesInvoiceLineDto(
                Id: l.lineId, ProductId: l.productId, ProductName: l.productName,
                Quantity: l.qty, UnitPrice: l.price, LineTotal: lineTotal,
                ProductUnitId: l.unitId,
                UnitCost: unitCost,
                ExpiryDate: expiryDate);
        }).ToList();

        decimal subTotal = items.Sum(i => i.LineTotal);
        decimal netTotal = subTotal - disc + other;
        decimal remaining = netTotal - paid;

        string? cashBoxName = cashBoxId is int boxId
            ? CashBoxes.FirstOrDefault(b => b.Id == boxId)?.Name
            : null;

        return new SalesInvoiceDto(
            Id: id, InvoiceNo: invoiceNo, CustomerId: custId, CustomerName: custName,
            WarehouseId: whId, WarehouseName: whName, InvoiceDate: date,
            PaymentType: payType, SubTotal: subTotal, DiscountAmount: disc,
            DiscountType: 0, DiscountRate: null, OtherCharges: other,
            NetTotal: netTotal, PaidAmount: paid, RemainingAmount: remaining,
            Notes: notes, Status: status,
            CashBoxId: cashBoxId, CashBoxName: cashBoxName, Items: items);
    }
}
