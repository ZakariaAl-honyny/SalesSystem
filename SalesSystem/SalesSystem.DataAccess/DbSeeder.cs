using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Models;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using System.Linq;

namespace SalesSystem.DataAccess;

public static class DbSeeder
{
    public static async Task SeedAsync(SalesDbContext db, ILogger? logger = null, CancellationToken ct = default)
    {
        await NormalizeLegacyPaymentTypesAsync(db, logger, ct);

        if (!await db.Set<ProductCategory>().AnyAsync(ct))
        {
            db.Set<ProductCategory>().AddRange(
                ProductCategory.Create("عام", description: "التصنيف الافتراضي لجميع المنتجات"),
                ProductCategory.Create("مواد غذائية"),
                ProductCategory.Create("مشروبات"),
                ProductCategory.Create("منظفات")
            );
            logger?.LogInformation("Seeded default product category 'عام' and 3 base categories.");
        }

        // RULE-N264 — معرّفات الافتراضيات تُقرأ من الكيان المُنشأ فعلاً بعد الحفظ (لا "1" حرفياً)
        var defaultCashCustomerId = 1;
        if (!await db.Customers.AnyAsync(ct))
        {
            var defaultCustomer = Customer.Create(
                name: "عميل نقدي"
            );
            db.Customers.Add(defaultCustomer);
            await db.SaveChangesAsync(ct);
            defaultCashCustomerId = defaultCustomer.Id;
            logger?.LogInformation("Seeded default customer.");
        }
        else
        {
            // قاعدة غير فارغة — أول معرّف حقيقي قائم بدل الثابت "1"
            defaultCashCustomerId = await db.Customers.OrderBy(c => c.Id).Select(c => c.Id).FirstAsync(ct);
        }

        var defaultCashSupplierId = 1;
        if (!await db.Suppliers.AnyAsync(ct))
        {
            var defaultSupplier = Supplier.Create(
                name: "المورد الافتراضي في النظام"
            );
            db.Suppliers.Add(defaultSupplier);
            await db.SaveChangesAsync(ct);
            defaultCashSupplierId = defaultSupplier.Id;
            logger?.LogInformation("Seeded default supplier.");
        }
        else
        {
            defaultCashSupplierId = await db.Suppliers.OrderBy(s => s.Id).Select(s => s.Id).FirstAsync(ct);
        }

        // ─── Default CashBox ────────
        var defaultCashBoxId = 1;
        if (!await db.CashBoxes.AnyAsync(ct))
        {
            var defaultCashBox = CashBox.Create(
                name: "الصندوق الرئيسي",
                description: "الصندوق النقدي الافتراضي للمنشأة"
            );
            db.CashBoxes.Add(defaultCashBox);
            await db.SaveChangesAsync(ct);
            defaultCashBoxId = defaultCashBox.Id;
            logger?.LogInformation("Seeded default CashBox 'الصندوق الرئيسي'.");
        }
        else
        {
            defaultCashBoxId = await db.CashBoxes.OrderBy(c => c.Id).Select(c => c.Id).FirstAsync(ct);
        }

        // ─── Default Warehouse (must be before early return) ────────
        var defaultWarehouseId = 1;
        if (!await db.Warehouses.AnyAsync(ct))
        {
            var defaultWarehouse = Warehouse.Create(
                name: "المخزن الرئيسي"
            );
            db.Warehouses.Add(defaultWarehouse);
            await db.SaveChangesAsync(ct);
            defaultWarehouseId = defaultWarehouse.Id;
            logger?.LogInformation("Seeded default Warehouse 'المخزن الرئيسي'.");
        }
        else
        {
            defaultWarehouseId = await db.Warehouses.OrderBy(w => w.Id).Select(w => w.Id).FirstAsync(ct);
        }

        if (!await db.SystemSettings.AnyAsync(ct))
        {
            var settings = new List<SystemSetting>
            {
                SystemSetting.Create("AllowNegativeStock", "false", settingType: 4, category: "Inventory", displayName: "السماح بالمخزون السالب", description: "السماح بجعل كمية المخزون أقل من صفر"),
                SystemSetting.Create("EnableFefo", "false", settingType: 4, category: "Inventory", displayName: "استخدام FEFO", description: "استخدام طريقة الصادر أولاً حسب تاريخ الانتهاء"),
                SystemSetting.Create("StockAlertDays", "5", settingType: 2, category: "Inventory", displayName: "تحذير المخزون (أيام)", description: "عدد الأيام للتحذير قبل نفاد المخزون"),
                SystemSetting.Create("AutoPostInvoices", "true", settingType: 4, category: "Sales", displayName: "الترحيل التلقائي", description: "ترحيل فاتورة البيع مباشرة عند الحفظ"),
                SystemSetting.Create("AllowDrafts", "true", settingType: 4, category: "Sales", displayName: "السماح بالمسودات", description: "السماح بحفظ فاتورة البيع كمسودة"),
                SystemSetting.Create("ShowProfitInInvoice", "true", settingType: 4, category: "Sales", displayName: "إظهار الربح", description: "إظهار هامش الربح في شاشة البيع"),
                SystemSetting.Create("PreventBelowRetailPrice", "false", settingType: 4, category: "Sales", displayName: "منع البيع أقل من السعر", description: "منع البيع بسعر أقل من السعر الرسمي"),
                SystemSetting.Create("AllowBelowCostSale", "true", settingType: 4, category: "Sales", displayName: "البيع أقل من التكلفة", description: "السماح بالبيع بسعر أقل من التكلفة مع تحذير"),
                SystemSetting.Create("DefaultCashCustomerId", defaultCashCustomerId.ToString(), settingType: 2, category: "Sales", displayName: "العميل النقدي", description: "العميل الافتراضي لمبيعات النقد"),
                SystemSetting.Create("PurchaseAutoPost", "true", settingType: 4, category: "Purchases", displayName: "ترحيل المشتريات تلقائياً", description: "ترحيل فاتورة الشراء مباشرة عند الحفظ"),
                SystemSetting.Create("DefaultCashSupplierId", defaultCashSupplierId.ToString(), settingType: 2, category: "Purchases", displayName: "المورد النقدي", description: "المورد الافتراضي لمشتريات النقد"),

                SystemSetting.Create("AutoGenerateBarcode", "true", settingType: 4, category: "Barcode", displayName: "توليد باركود تلقائي", description: "توليد باركود تلقائي للمنتجات الجديدة"),

                SystemSetting.Create("PaperSize", "A4", settingType: 1, category: "Print", displayName: "حجم الورق", description: "حجم الورق الافتراضي للطباعة"),
                SystemSetting.Create("PrintCopies", "1", settingType: 2, category: "Print", displayName: "عدد النسخ", description: "عدد نسخ الطباعة الافتراضية"),
                SystemSetting.Create("ShowBalanceOnPrint", "true", settingType: 4, category: "Print", displayName: "إظهار الرصيد", description: "إظهار رصيد الحساب في الفاتورة المطبوعة"),
                SystemSetting.Create("PrintSignature", "false", settingType: 4, category: "Print", displayName: "طباعة التوقيع", description: "طباعة التوقيع في أسفل الفاتورة"),
                SystemSetting.Create("ShowExpiryInInvoices", "false", settingType: 4, category: "Sales", displayName: "إظهار تاريخ الانتهاء", description: "إظهار تاريخ انتهاء الصلاحية في الفاتورة"),
                SystemSetting.Create("ShowLogo", "true", settingType: 4, category: "Print", displayName: "إظهار الشعار", description: "إظهار شعار المتجر في الفواتير المطبوعة"),
                SystemSetting.Create("FooterNote", "", settingType: 1, category: "Print", displayName: "ملاحظة في التذييل", description: "نص يظهر في تذييل جميع الفواتير المطبوعة"),
                SystemSetting.Create("LowStockAlert", "true", settingType: 4, category: "Notifications", displayName: "تنبيه المخزون المنخفض", description: "تفعيل التنبيه عند انخفاض المخزون عن الحد الأدنى"),
                SystemSetting.Create("ExpiryAlert", "true", settingType: 4, category: "Notifications", displayName: "تنبيه تواريخ الانتهاء", description: "تفعيل التنبيه عند اقتراب تاريخ انتهاء المنتجات"),
                SystemSetting.Create("ExpiryAlertDays", "30", settingType: 2, category: "Notifications", displayName: "أيام تنبيه الانتهاء", description: "عدد الأيام قبل تاريخ الانتهاء لإرسال التنبيه"),
                SystemSetting.Create("CreditLimitAlert", "true", settingType: 4, category: "Notifications", displayName: "تنبيه الحد الائتماني", description: "تفعيل التنبيه عند تجاوز الحد الائتماني للعميل"),
                // ─── New Settings (v4.10.7+) ─────────────────────────────
                // Inventory
                SystemSetting.Create("DefaultWarehouse", defaultWarehouseId.ToString(), settingType: 2, category: "Inventory", displayName: "المخزن الافتراضي", description: "معرف المخزن الافتراضي للمعاملات"),
                SystemSetting.Create("DefaultCashBox", defaultCashBoxId.ToString(), settingType: 2, category: "CashBox", displayName: "الصندوق الافتراضي", description: "معرف الصندوق الافتراضي للمعاملات"),
                // Sales
                SystemSetting.Create("AutoPrintAfterPosting", "false", settingType: 4, category: "Sales", displayName: "طباعة تلقائية بعد الترحيل", description: "طباعة الفاتورة تلقائياً بعد الترحيل"),
                // Purchases
                SystemSetting.Create("RequireBatchOnPurchase", "false", settingType: 4, category: "Purchases", displayName: "إلزام رقم التشغيلة عند الشراء", description: "إجبار إدخال رقم التشغيلة عند إنشاء فاتورة شراء"),
                SystemSetting.Create("RequireExpiryOnPurchase", "false", settingType: 4, category: "Purchases", displayName: "إلزام تاريخ الانتهاء عند الشراء", description: "إجبار إدخال تاريخ انتهاء الصلاحية عند إنشاء فاتورة شراء"),
                // Barcode
                SystemSetting.Create("AllowDuplicateBarcode", "false", settingType: 4, category: "Barcode", displayName: "السماح بالباركود المكرر", description: "السماح بوجود باركود مكرر لمنتجات مختلفة"),
                // General
                SystemSetting.Create("EnableAttachments", "true", settingType: 4, category: "General", displayName: "تفعيل المرفقات", description: "إظهار وإخفاء ميزة إرفاق الملفات في الفواتير"),
                // Security — رمز الدخول الرقمي (MVP) لشاشة تسجيل الدخول في الوضع الحقيقي
                SystemSetting.Create("AdminPin", "1234", settingType: 1, category: "Security", displayName: "رمز دخول المدير", description: "رمز الدخول الرقمي (PIN) الخاص بالمدير في شاشة تسجيل الدخول"),
                // Print
                SystemSetting.Create("PrintBarcode", "false", settingType: 4, category: "Print", displayName: "طباعة الباركود", description: "طباعة باركود المنتج على الفاتورة"),
                SystemSetting.Create("PrintQRCode", "false", settingType: 4, category: "Print", displayName: "طباعة رمز QR", description: "طباعة رمز QR على الفاتورة"),
                SystemSetting.Create("PrintCompanyAddress", "true", settingType: 4, category: "Print", displayName: "طباعة عنوان الشركة", description: "طباعة عنوان الشركة في الفواتير المطبوعة"),
                // Notifications
                SystemSetting.Create("EnableNotifications", "true", settingType: 4, category: "Notifications", displayName: "تفعيل التنبيهات", description: "التشغيل/إيقاف تشغيل نظام التنبيهات بالكامل"),
                // CashBox
                SystemSetting.Create("AllowNegativeCash", "false", settingType: 4, category: "CashBox", displayName: "السماح بالرصيد السالب للصندوق", description: "السماح بجعل رصيد الصندوق النقدي أقل من صفر"),
            };
            db.SystemSettings.AddRange(settings);
            // حفظ فوري — لا تُترك الإعدادات معلّقة في المتتبِّع فيضيعها أي return لاحق على قاعدة غير فارغة
            await db.SaveChangesAsync(ct);
            logger?.LogInformation("Seeded {Count} SystemSettings key-value pairs.", settings.Count);
        }

        if (!await db.Set<SystemSetting>().AnyAsync(s => s.SettingKey == "Store.Name", ct))
        {
            var storeSettings = new List<SystemSetting>
            {
                SystemSetting.Create("Store.Name", "متجري", settingType: 1, category: "Store"),
                SystemSetting.Create("Store.Phone", "", settingType: 1, category: "Store"),
                SystemSetting.Create("Store.Address", "", settingType: 1, category: "Store"),
                SystemSetting.Create("Store.LogoPath", "", settingType: 1, category: "Store"),
                SystemSetting.Create("Store.Email", "", settingType: 1, category: "Store"),
                SystemSetting.Create("Store.EnableStockAlerts", "true", settingType: 4, category: "Store"),
                SystemSetting.Create("Store.AllowNegativeStock", "false", settingType: 4, category: "Store"),
                SystemSetting.Create("Store.SignaturePath", "", settingType: 1, category: "Store"),
            };
            db.Set<SystemSetting>().AddRange(storeSettings);
            // حفظ فوري — نفس السبب: لا تُفقد إعدادات المتجر على قاعدة غير فارغة
            await db.SaveChangesAsync(ct);
            logger?.LogInformation("Seeded Store settings into SystemSettings.");
        }

        // ProductCategories — التصنيفات الأربعة (عام + الثلاثة) تُزرع في الكتلة الأولى أعلى الملف

        if (await db.Users.AnyAsync(ct))
        {
            logger?.LogInformation("Database already seeded. Skipping...");
            return;
        }

        string adminPasswordHash = BCrypt.Net.BCrypt.HashPassword(User.DefaultPassword, workFactor: 12);
        var adminUser = User.CreateWithPassword(
            userName: "admin",
            passwordHash: adminPasswordHash,
            mustChangePassword: true
        );
        db.Users.Add(adminUser);
        await db.SaveChangesAsync(ct);
        logger?.LogInformation("Created admin user 'admin'.");

        var unitPiece = Unit.Create(name: "حبة", symbol: "pcs", isSystem: false);
        var unitKg = Unit.Create(name: "كيلو", symbol: "kg", isSystem: false);
        var unitLiter = Unit.Create(name: "لتر", symbol: "ltr", isSystem: false);
        var unitMeter = Unit.Create(name: "متر", symbol: "m", isSystem: false);
        var unitCarton = Unit.Create(name: "كرتون", symbol: "ctn", isSystem: false);
        var unitBox = Unit.Create(name: "علبة", symbol: "box", isSystem: false);
        var unitGram = Unit.Create(name: "جرام", symbol: "g", isSystem: false);
        db.Units.AddRange(unitPiece, unitKg, unitLiter, unitMeter, unitCarton, unitBox, unitGram);
        await db.SaveChangesAsync(ct);
        logger?.LogInformation("Seeded {Count} base units of measure.", 7);

        // D-08 — المفاتيح الموحّدة من البيت الواحد SalesSystem.Common.DocumentSequenceKeys (D-08):
        // كل المفاتيح تُنشأ بقيمة أولية 1.
        foreach (var sequenceKey in DocumentSequenceKeys.All)
            db.DocumentSequences.Add(DocumentSequence.Create(sequenceKey));

        var productsWithoutUnits = await db.Products
            .Where(p => !db.ProductUnits.Any(pu => pu.ProductId == p.Id))
            .ToListAsync(ct);

        foreach (var product in productsWithoutUnits)
        {
            var baseUnit = ProductUnit.CreateBaseUnit(product.Id, unitPiece.Id);
            baseUnit.UpdatePricing(barcode: null, salePrice: 100m, wholesalePrice: null, costPrice: 0m, maxDiscountAmount: null);
            db.ProductUnits.Add(baseUnit);
        }

        if (productsWithoutUnits.Any())
            logger?.LogInformation("Seeded base ProductUnits for {Count} products", productsWithoutUnits.Count);

        await db.SaveChangesAsync(ct);

        logger?.LogInformation("Seed data completed successfully.");
    }

    /// <summary>
    /// D-08 — مزامنة <c>DocumentSequences.NextNumber</c> مع أقصى رقم موجود فعلاً في جدول المستند المقابل.
    /// آمنة في كل إقلاع (idempotent): لا تخفّض أي قيمة أبداً — ترفعها فقط إلى <c>max + 1</c> عند
    /// <c>NextNumber &lt;= max</c>، وتنشئ الصف المفقود بـ<c>NextNumber = max &gt; 0 ? max + 1 : 1</c>.
    /// لا تحذف الصفوف القديمة بأسماء قديمة (مثل Transfer / CustomerPayment) — تُترك كما هي.
    /// تحسب الأقصى مع <c>IgnoreQueryFilters</c> لأن المستندات الملغاة ما زالت تشغل أرقامها الفريدة.
    /// </summary>
    public static async Task SyncDocumentSequencesAsync(SalesDbContext db, ILogger? logger = null, CancellationToken ct = default)
    {
        var maxima = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            [DocumentSequenceKeys.SalesInvoice] = await db.SalesInvoices.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.InvoiceNo, ct) ?? 0,
            [DocumentSequenceKeys.PurchaseInvoice] = await db.PurchaseInvoices.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.InvoiceNo, ct) ?? 0,
            [DocumentSequenceKeys.SalesReturn] = await db.SalesReturns.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.ReturnNo, ct) ?? 0,
            [DocumentSequenceKeys.PurchaseReturn] = await db.PurchaseReturns.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.ReturnNo, ct) ?? 0,
            [DocumentSequenceKeys.CustomerReceipt] = await db.CustomerReceipts.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.ReceiptNo, ct) ?? 0,
            [DocumentSequenceKeys.SupplierPayment] = await db.SupplierPayments.IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.PaymentNo, ct) ?? 0,
            [DocumentSequenceKeys.Expense] = await db.Set<Expense>().IgnoreQueryFilters().AsNoTracking()
                .MaxAsync(x => (int?)x.ExpenseNo, ct) ?? 0,
            [DocumentSequenceKeys.InventoryAdjustment] = await MaxNumericStringAsync(
                db.InventoryAdjustments.IgnoreQueryFilters().AsNoTracking().Select(x => x.AdjustmentNo), ct),
            [DocumentSequenceKeys.InventoryTransaction] = await MaxNumericStringAsync(
                db.InventoryTransactions.AsNoTracking().Select(x => x.TransactionNo), ct),
        };

        var existing = await db.DocumentSequences.ToListAsync(ct);
        var byType = new Dictionary<string, DocumentSequence>(StringComparer.Ordinal);
        foreach (var seq in existing)
            byType[seq.DocumentType] = seq;

        var changed = 0;
        foreach (var (key, max) in maxima)
        {
            var target = max > 0 ? max + 1 : 1;

            if (!byType.TryGetValue(key, out var sequence))
            {
                sequence = DocumentSequence.Create(key);
                if (target > 1)
                    sequence.SetNextNumber(target);
                db.DocumentSequences.Add(sequence);
                changed++;
            }
            else if (sequence.NextNumber <= max)
            {
                // رفع فقط — لا تخفيض أبداً
                sequence.SetNextNumber(target);
                changed++;
            }
        }

        if (changed > 0)
        {
            await db.SaveChangesAsync(ct);
            logger?.LogInformation("Synchronized {Count} DocumentSequences from document maxima.", changed);
        }
    }

    /// <summary>
    /// TASK-070 — تصحيح المفاهيم القديمة: كل فاتورة محفوظة سابقاً بنوع Credit (2) ومدفوع > 0
    /// تُصحَّح إلى Mixed (3) إن كان المدفوع جزئياً، أو إلى Cash (1) إن كان كاملاً.
    /// idempotent: التشغيل التالي لا يجد صفوفاً — بلا Migration وبلا تغيير هيكل (موافقة المالك §8).
    /// </summary>
    private static async Task NormalizeLegacyPaymentTypesAsync(SalesDbContext db, ILogger? logger, CancellationToken ct = default)
    {
        // TASK-070 (review Minor #10) — المعالجة الأربع في معاملة واحدة حتى لا يترك فشلٌ في المنتصف تطبيعاً جزئياً
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var salesToMixed = await db.SalesInvoices.IgnoreQueryFilters()
            .Where(i => i.PaymentType == PaymentType.Credit && i.PaidAmount > 0m && i.PaidAmount < i.NetTotal)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.PaymentType, PaymentType.Mixed), ct);

        var salesToCash = await db.SalesInvoices.IgnoreQueryFilters()
            .Where(i => i.PaymentType == PaymentType.Credit && i.PaidAmount > 0m && i.PaidAmount >= i.NetTotal)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.PaymentType, PaymentType.Cash), ct);

        var purchasesToMixed = await db.PurchaseInvoices.IgnoreQueryFilters()
            .Where(i => i.PaymentType == PaymentType.Credit && i.PaidAmount > 0m && i.PaidAmount < i.NetTotal)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.PaymentType, PaymentType.Mixed), ct);

        var purchasesToCash = await db.PurchaseInvoices.IgnoreQueryFilters()
            .Where(i => i.PaymentType == PaymentType.Credit && i.PaidAmount > 0m && i.PaidAmount >= i.NetTotal)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.PaymentType, PaymentType.Cash), ct);

        await transaction.CommitAsync(ct);

        var fixedToMixed = salesToMixed + purchasesToMixed;
        var fixedToCash = salesToCash + purchasesToCash;
        if (fixedToMixed > 0 || fixedToCash > 0)
        {
            logger?.LogWarning(
                "TASK-070 — Corrected legacy payment types: Credit→Mixed {ToMixed} (Sales {SalesMixed}, Purchases {PurchasesMixed}) · Credit→Cash {ToCash} (Sales {SalesCash}, Purchases {PurchasesCash}).",
                fixedToMixed, salesToMixed, purchasesToMixed, fixedToCash, salesToCash, purchasesToCash);
        }
    }

    private static async Task<int> MaxNumericStringAsync(IQueryable<string> values, CancellationToken ct)
    {
        var list = await values.ToListAsync(ct);
        var max = 0;
        foreach (var value in list)
        {
            if (int.TryParse(value?.Trim(), System.Globalization.NumberStyles.Integer,
                    System.Globalization.CultureInfo.InvariantCulture, out var number) && number > max)
                max = number;
        }
        return max;
    }
}
