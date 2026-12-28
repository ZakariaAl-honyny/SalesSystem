using SalesSystem.DTO;

namespace SalesSystem.Desktop.Services.Mock;

/// <summary>
/// بيانات تجريبية لفواتير المشتريات — مستوحاة من INITIAL_PURCHASE_INVOICES في واجهة الويب.
/// </summary>
internal static class MockPurchasesData
{
    // ═══════════════════════════════════════════════
    // فواتير المشتريات — Purchase Invoices
    // ═══════════════════════════════════════════════
    private static List<PurchaseInvoiceDto> _purchases = CreateSeedPurchases();
    public static List<PurchaseInvoiceDto> Purchases => _purchases;

    /// <summary>
    /// G5-04 — إعداد الترحيل التلقائي لفواتير الشراء في وضع المحاكاة، نظير مفتاح
    /// <c>PurchaseAutoPost</c> في <c>SystemSettings</c> (DbSeeder: <c>"true"</c>).
    /// لا يوجد المفتاح في مصدر إعدادات المحاكاة الحالي (<c>MockSettingsDesktopService</c>) فبيتُه هنا،
    /// والافتراضي <c>true</c> كما البذرة الحقيقية — يستهلكه <c>MockPurchaseInvoiceDesktopService.CreateAsync</c>.
    /// </summary>
    public static bool PurchaseAutoPost { get; set; } = true;

    private static List<PurchaseInvoiceDto> CreateSeedPurchases()
    {
        return new List<PurchaseInvoiceDto>
        {
            // فاتورة 1: مرحّل — مجموعة هائل سعيد — آجل — لم تُدفع
            // (Minor #8 — TASK-062: كانت مسودة بينما مرتجع الشراء 2001 مرحّل عليها ويشير إليها،
            //  وحركات/دفعات المخزون المزروعة (شاي · حليب · PurchaseInvoiceId = 1) تفترض استلامها —
            //  أصبحت «مرحّل» لتتسق مع المرتجع المرحّل ومخزون البذور معاً)
            CreatePurchase(
                id: 1, invoiceNo: 5001, supplierId: 2,
                supplierName: "مجموعة هائل سعيد أنعم وشركاه",
                whId: 1, whName: "المخزن الرئيسي",
                date: new DateOnly(2026, 8, 25), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "توريد دفعة مواد غذائية أولية للشهر",
                supplierInvoiceNo: "HSA-INV-9921",
                lines: new[]
                {
                    (1, 1, "شاي ليبتون 250غ",    1, "قطعة",  50m, 1200m),
                    (2, 2, "زيت نباتي 1 لتر",     2, "زجاجة", 40m, 1500m)
                }),

            // فاتورة 2: مرحل — شركة مياه حدة — نقدي — مدفوعة بالكامل
            // R-14 (TASK-066): الفاتورة النقدية المُرحّلة تحمل CashBoxId (الصندوق الرئيسي) لتظهر في حركة/ملخص الصندوق.
            CreatePurchase(
                id: 2, invoiceNo: 5002, supplierId: 3,
                supplierName: "شركة مياه ومشروبات حدة المحدودة",
                whId: 2, whName: "مخزن المعرض",
                date: new DateOnly(2026, 8, 28), payType: 1, status: 2,
                paid: 19000m, disc: 1000m, other: 0m,
                notes: "شراء نقدي من مصنع مياه حدة مع خصم تشجيعي",
                supplierInvoiceNo: "HADA-664",
                cashBoxId: 1,
                lines: new[]
                {
                    (3, 6, "معجون طماطم 400غ", 6, "علبة", 100m, 200m)
                }),

            // فاتورة 3: مرحل — شركة الكبوس — آجل — لم تُدفع
            CreatePurchase(
                id: 3, invoiceNo: 5003, supplierId: 5,
                supplierName: "شركة الكبوس للتجارة والصناعة",
                whId: 1, whName: "المخزن الرئيسي",
                date: new DateOnly(2026, 8, 30), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "شاي الكبوس الممتاز توريد آجل",
                supplierInvoiceNo: "KAB-8832",
                lines: new[]
                {
                    (4, 7, "تونا معلبة 185غ", 7, "علبة", 30m, 1750m)
                }),

            // فاتورة 4: ملغية — مؤسسة التضامن — آجل — لم تُدفع
            // G5-03 — بذرة «ملغاة» لاختبار فلتر الحالة «ملغاة» بعد أن صار «الكل» يستبعد الملغاة
            // (نظير PurchaseService.GetAllAsync). لا تدخل في أي رصيد أو تقرير (كل الحسابات تشترط Status == Posted).
            CreatePurchase(
                id: 4, invoiceNo: 5006, supplierId: 4,
                supplierName: "مؤسسة التضامن لتجارة المواد الغذائية",
                whId: 1, whName: "المخزن الرئيسي",
                date: new DateOnly(2026, 8, 27), payType: 2, status: 3,
                paid: 0m, disc: 0m, other: 0m,
                notes: "فاتورة شراء ملغية — لا تدخل في الأرصدة (RULE-004)",
                supplierInvoiceNo: "TDM-4471",
                lines: new[]
                {
                    (5, 5, "دقيق فاخر 2 كغ", 5, "كيس", 20m, 1100m)
                }),

            // ═══ بذور تغطية شاشة اختيار فواتير الشراء (بلاغ المالك 2026-12-28): فاتورة مُرحَّلة آجلة لكل مورد ═══
            // مُضافة فقط (لا مساس بأي فاتورة قائمة) — بلا سندات صرف مرتبطة ⇒ المتبقي الفعلي = صافي الفاتورة.

            // فاتورة 5: مرحل — المورد الافتراضي في النظام — آجل — لم تُدفع (26,500)
            CreatePurchase(
                id: 5, invoiceNo: 5007, supplierId: 1,
                supplierName: "المورد الافتراضي في النظام",
                whId: 1, whName: "المخزن الرئيسي",
                date: DateOnly.FromDateTime(DateTime.Today.AddDays(-1)), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "توريد آجل — تغطية شاشة اختيار فواتير الشراء",
                supplierInvoiceNo: "DEF-1001",
                lines: new[]
                {
                    (6, 6, "معجون طماطم 400غ", 6, "علبة", 50m,  200m),
                    (7, 5, "دقيق فاخر 2 كغ",   5, "كيس",  15m, 1100m)
                }),

            // فاتورة 6: مرحل — شركة مياه ومشروبات حدة المحدودة — آجل — لم تُدفع (35,000)
            CreatePurchase(
                id: 6, invoiceNo: 5008, supplierId: 3,
                supplierName: "شركة مياه ومشروبات حدة المحدودة",
                whId: 1, whName: "المخزن الرئيسي",
                date: DateOnly.FromDateTime(DateTime.Today.AddDays(-2)), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "توريد آجل — تغطية شاشة اختيار فواتير الشراء",
                supplierInvoiceNo: "HADA-665",
                lines: new[]
                {
                    (8, 7, "تونا معلبة 185غ", 7, "علبة", 20m, 1750m)
                }),

            // فاتورة 7: مرحل — مؤسسة التضامن لتجارة المواد الغذائية — آجل — لم تُدفع (39,500)
            CreatePurchase(
                id: 7, invoiceNo: 5009, supplierId: 4,
                supplierName: "مؤسسة التضامن لتجارة المواد الغذائية",
                whId: 1, whName: "المخزن الرئيسي",
                date: DateOnly.FromDateTime(DateTime.Today.AddDays(-3)), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "توريد آجل — تغطية شاشة اختيار فواتير الشراء",
                supplierInvoiceNo: "TDM-4472",
                lines: new[]
                {
                    (9,  5, "دقيق فاخر 2 كغ",  5, "كيس",   25m, 1100m),
                    (10, 1, "شاي ليبتون 250غ", 1, "قطعة",  10m, 1200m)
                }),

            // فاتورة 8: مرحل — مؤسسة الحمادي للتوريدات الغذائية (مورد غير نشط) — آجل — لم تُدفع (21,000)
            CreatePurchase(
                id: 8, invoiceNo: 5010, supplierId: 6,
                supplierName: "مؤسسة الحمادي للتوريدات الغذائية",
                whId: 1, whName: "المخزن الرئيسي",
                date: DateOnly.FromDateTime(DateTime.Today.AddDays(-4)), payType: 2, status: 2,
                paid: 0m, disc: 0m, other: 0m,
                notes: "توريد آجل — تغطية شاشة اختيار فواتير الشراء",
                supplierInvoiceNo: "HMD-2210",
                lines: new[]
                {
                    (11, 6, "معجون طماطم 400غ",  6, "علبة",  30m,  200m),
                    (12, 2, "زيت نباتي 1 لتر",   2, "زجاجة", 10m, 1500m)
                })
        };
    }

    /// <summary>
    /// مساعد لإنشاء فاتورة مشتريات مع التحقق من صحة الحسابات المالية.
    /// </summary>
    private static PurchaseInvoiceDto CreatePurchase(
        int id, int invoiceNo, int supplierId, string supplierName,
        int whId, string whName, DateOnly date, byte payType, byte status,
        decimal paid, decimal disc, decimal other, string? notes,
        string? supplierInvoiceNo,
        (int lineId, int productId, string productName, int unitId, string unitName, decimal qty, decimal cost)[] lines,
        int? cashBoxId = null)
    {
        var items = lines.Select(l =>
        {
            decimal lineTotal = l.qty * l.cost;
            // ISS-094 — RULE-N217: صنف «ينتهي؟ = نعم» يستلزم تاريخ انتهاء على سطر فاتورة الشراء الأصلية
            // (تاريخ نسبي +6 أشهر غير منتهٍ)، و«ينتهي؟ = لا» يبقى null.
            DateTime? expiryDate = MockData.Products.FirstOrDefault(p => p.Id == l.productId)?.TrackExpiry == true
                ? DateTime.Today.AddMonths(6)
                : null;
            return new PurchaseInvoiceLineDto(
                Id: l.lineId, ProductId: l.productId, ProductName: l.productName,
                ProductUnitId: l.unitId, ProductUnitName: l.unitName,
                Quantity: l.qty, UnitPrice: l.cost, LineTotal: lineTotal,
                LandedUnitCost: l.cost,
                DiscountType: 0,
                DiscountRate: null,
                DiscountAmount: 0m,
                AdditionalFeesAmount: 0m,
                ExpiryDate: expiryDate);
        }).ToList();

        decimal subTotal = items.Sum(i => i.LineTotal);
        decimal netTotal = subTotal - disc + other;
        decimal remaining = netTotal - paid;

        return new PurchaseInvoiceDto(
            Id: id, InvoiceNo: invoiceNo,
            SupplierId: supplierId, SupplierName: supplierName,
            WarehouseId: whId, WarehouseName: whName,
            InvoiceDate: date, PaymentType: payType,
            SubTotal: subTotal, DiscountAmount: disc,
            DiscountType: 0, DiscountRate: null, OtherCharges: other,
            NetTotal: netTotal, PaidAmount: paid, RemainingAmount: remaining,
            Notes: notes, SupplierInvoiceNo: supplierInvoiceNo,
            AttachmentPath: null, Status: status,
            CashBoxId: cashBoxId, Items: items);
    }
}

