using System.Data;

namespace SalesSystem.DTO;

// ═══════════════════════════════════════════════════════
// Phase 31 — Sales Reports
// ═══════════════════════════════════════════════════════

/// <summary>
/// Sales grouped by customer.
/// </summary>
public record SalesByCustomerDto(
    int CustomerId,
    string CustomerName,
    int InvoiceCount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal DueAmount);

/// <summary>
/// Sales grouped by product with profit analysis.
/// </summary>
public record SalesByProductDto(
    int ProductId,
    string ProductName,
    decimal Quantity,
    decimal TotalAmount,
    decimal TotalCost,
    decimal TotalProfit,
    decimal ProfitMargin)
{
    /// <summary>G6-F2: وحدة الإدخال لسطر البيع — التجميع (صنف + وحدة) فلا تُخلط كميات وحدات مختلفة.</summary>
    public int ProductUnitId { get; set; }

    /// <summary>G6-F2: اسم وحدة الإدخال من جدول Units — «غير معروف» عند الفقد.</summary>
    public string UnitName { get; set; } = string.Empty;
}

/// <summary>
/// Sales grouped by product category.
/// </summary>
public record SalesByCategoryDto(
    int CategoryId,
    string CategoryName,
    int InvoiceCount,
    decimal TotalAmount);

/// <summary>
/// Daily sales summary.
/// </summary>
public record DailySalesSummaryDto(
    DateTime Date,
    int InvoiceCount,
    decimal TotalAmount,
    decimal DiscountAmount,
    decimal NetAmount);

/// <summary>
/// Sales trend across periods.
/// </summary>
public record SalesTrendDto(
    string Period,
    decimal TotalSales,
    decimal TotalCost,
    decimal TotalProfit,
    decimal ProfitMargin);

/// <summary>
/// Sales grouped by user (who created the invoice).
/// </summary>
public record SalesByUserDto(
    string UserName,
    int InvoiceCount,
    decimal TotalAmount);

// ═══════════════════════════════════════════════════════
// Phase 31 — Purchase Reports
// ═══════════════════════════════════════════════════════

/// <summary>
/// Purchases grouped by supplier.
/// </summary>
public record PurchasesBySupplierDto(
    int SupplierId,
    string SupplierName,
    int InvoiceCount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal DueAmount);

/// <summary>
/// Purchases grouped by product.
/// </summary>
public record PurchasesByProductDto(
    int ProductId,
    string ProductName,
    decimal Quantity,
    decimal TotalCost)
{
    /// <summary>G5-F9a: وحدة الإدخال لسطر الشراء — التجميع (صنف + وحدة) فلا تُخلط كميات وحدات مختلفة.</summary>
    public int ProductUnitId { get; set; }

    /// <summary>G5-F9a: اسم وحدة الإدخال من جدول Units — «غير معروف» عند الفقد.</summary>
    public string UnitName { get; set; } = string.Empty;
}

/// <summary>
/// Purchase trend across periods.
/// </summary>
public record PurchaseTrendDto(
    string Period,
    decimal TotalAmount,
    decimal TotalCost);

// ═══════════════════════════════════════════════════════
// Phase 31 — Cash Box Reports
// ═══════════════════════════════════════════════════════

/// <summary>
/// Cash box summary — per-box balance snapshot used by frmCashBoxSummaryReport.
/// </summary>
public record CashBoxSummaryDto(
    int CashBoxId,
    string CashBoxName,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal NetBalance);

// ═══════════════════════════════════════════════════════
// Phase 31 — User Activity & Login Reports
// ═══════════════════════════════════════════════════════

/// <summary>
/// User activity audit trail entry.
/// </summary>
public record UserActivityReportDto(
    int UserId,
    string UserName,
    DateTime Timestamp,
    string Action,
    string EntityType,
    int? EntityId,
    string? Details);

/// <summary>
/// Login history entry.
/// </summary>
public record LoginHistoryDto(
    int UserId,
    string UserName,
    DateTime LoginTime,
    bool IsSuccess,
    string? FailureReason);

/// <summary>
/// Summary of audit trail actions per user.
/// </summary>
public record AuditTrailSummaryDto(
    DateTime Timestamp,
    string UserName,
    string Action,
    string EntityType,
    string? EntityId,
    string? Details);

// ═══════════════════════════════════════════════════════
// Phase 31 — Report Export
// ═══════════════════════════════════════════════════════

/// <summary>
/// Result of a report export operation.
/// </summary>
public record ReportExportResult(
    byte[] FileContent,
    string FileName,
    string ContentType);

// ═══════════════════════════════════════════════════════
// Phase 31 — Report DataTable Helper
// ═══════════════════════════════════════════════════════

public static class ReportDataTableHelper
{
    public static DataTable ToDataTable<T>(
        this List<T> items,
        Dictionary<string, string>? columnHeaders = null)
    {
        var table = new DataTable();
        if (items == null || items.Count == 0)
            return table;

        var props = typeof(T).GetProperties();
        var usedColumnNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var columnNameByProperty = new Dictionary<string, string>(); // prop.Name -> unique actual column name

        foreach (var prop in props)
        {
            var displayName = columnHeaders?.GetValueOrDefault(prop.Name) ?? prop.Name;
            if (string.IsNullOrWhiteSpace(displayName))
                displayName = prop.Name;

            var uniqueName = MakeUniqueColumnName(displayName, usedColumnNames);
            columnNameByProperty[prop.Name] = uniqueName;

            var type = prop.PropertyType;
            if (Nullable.GetUnderlyingType(type) is { } underlyingType)
                type = underlyingType;

            var colType = type switch
            {
                { } t when t == typeof(decimal) || t == typeof(int) || t == typeof(long) => typeof(decimal),
                { } t when t == typeof(DateTime) => typeof(DateTime),
                { } t when t == typeof(bool) => typeof(bool),
                { } t when t == typeof(byte) => typeof(byte),
                _ => typeof(string)
            };

            table.Columns.Add(uniqueName, colType);
        }

        foreach (var item in items)
        {
            var row = table.NewRow();
            foreach (var prop in props)
            {
                var columnName = columnNameByProperty[prop.Name];
                var value = prop.GetValue(item);
                row[columnName] = value ?? DBNull.Value;
            }
            table.Rows.Add(row);
        }

        return table;
    }

    /// <summary>
    /// R-8: returns a unique display column name (appending _2, _3, ... when the same display
    /// name appears more than once) so DataTable never throws DuplicateNameException.
    /// </summary>
    private static string MakeUniqueColumnName(string baseName, HashSet<string> usedColumnNames)
    {
        if (usedColumnNames.Add(baseName))
            return baseName;

        var suffix = 2;
        string candidate;
        do
        {
            candidate = $"{baseName}_{suffix++}";
        }
        while (!usedColumnNames.Add(candidate));

        return candidate;
    }
}

// ═══════════════════════════════════════════════════════
// Operational Reports DTOs
// ═══════════════════════════════════════════════════════

public record SalesReportDto(
    DateTime InvoiceDate,
    int Id,
    int InvoiceNo,
    string CustomerName,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal DueAmount
)
{
    /// <summary>G6-F2 (RULE-N254): رقم العميل الحقيقي (SalesInvoices.CustomerId) — نظير PurchaseReportDto.SupplierId.</summary>
    public int CustomerId { get; set; }
}

public record PurchaseReportDto(
    DateTime InvoiceDate,
    int Id,
    int InvoiceNo,
    string SupplierName,
    decimal SubTotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    decimal PaidAmount,
    decimal DueAmount
)
{
    /// <summary>D-5 / RULE-N254: رقم المورد الحقيقي (PurchaseInvoices.SupplierId) — إضافة بأثر رجعي آمن (لا تكسر البناء الموضعي).</summary>
    public int SupplierId { get; set; }
}

/// <summary>مستوى وحدة صنف (معامل التحويل + اسم الوحدة) — G4: تفكيك الكمية يُبنى في الشاشة لا في الباك-إند.</summary>
public record ReportUnitLevelDto(decimal Factor, string Name);

public record StockReportDto(
    int ProductId,
    string ProductName,
    string CategoryName,
    string UnitName,
    string WarehouseName,
    decimal CurrentStock,
    decimal ReorderLevel,
    decimal PurchasePrice,
    decimal TotalValue,
    // G4 — حقول اختيارية مضافة بأمان في آخر الوسائط (لا تكسر استدعاءات MockReportDesktopService القائمة):
    short WarehouseId = 0,
    IReadOnlyList<ReportUnitLevelDto>? UnitLevels = null,
    string? BaseUnitName = null
)
{
    // Backward-compatible properties
    public string? ProductCode => null;
}

public record CustomerFinancialBalanceDto(
    int CustomerId,
    string CustomerName,
    decimal OpeningBalance,
    decimal TotalSales,
    decimal TotalReturns,
    decimal TotalPayments,
    decimal TotalCredit,
    decimal CurrentBalance,
    // حقول اختيارية مضافة بأمان (F-08 — لا تكسر بناء 8 وسائط القائم):
    string? Phone = null,
    string? GroupName = null,
    decimal CreditLimit = 0m
)
{
    /// <summary>
    /// حالة الرصيد الموحّدة (RULE-N169): تجاوز الحد عند رصيد > 0 وحد > 0 وتجاوز الحد؛
    /// وإلا مدين/دائن/متوازن. المصدر الواحد لهذا المعنى في البيت الواحد — يستهلكه DirectReportService وCustomerService.
    /// </summary>
    public string BalanceStatus => ResolveBalanceStatus(CurrentBalance, CreditLimit);

    public static string ResolveBalanceStatus(decimal currentBalance, decimal creditLimit)
        => currentBalance > 0m && creditLimit > 0m && currentBalance > creditLimit
            ? "تجاوز الحد الائتماني"
            : currentBalance > 0m ? "مدين"
            : currentBalance < 0m ? "دائن"
            : "متوازن";
}

public record SupplierBalanceReportDto(
    int SupplierId,
    string SupplierName,
    decimal OpeningBalance,
    decimal TotalPurchases,
    decimal TotalReturns,
    decimal TotalPayments,
    decimal TotalDebit,
    decimal CurrentBalance
)
{
    // G8-08: المفتاح الموحّد لمفتاح الطرف في تقارير الأرصدة والأعمار = PartyId (RULE-N169).
    // أُبقي المُنشئ باسم SupplierId كما هو (ReportRepository خارج قائمة هذه الموجة يستخدم الوسيط المُسمّى)،
    // وPartyId هو الاسم الصريح الذي تستهلكه الشاشات والـDirectReportService.
    public int PartyId => SupplierId;
}

public record ProductMovementReportDto(
    DateTime Date,
    string WarehouseName,
    string MovementType,
    string ReferenceNo,
    decimal QuantityChange,
    decimal QuantityAfter,
    int ProductId = 0,
    int ReferenceId = 0
);

/// <summary>
/// سطر تقرير «المنتجات المنتهية/قريبة الانتهاء» — G7-F3 (قرار المالك 2026-12-28):
/// سطر لكل <b>دفعة</b> منتهية بمستودعها (لا تجميع بالصنف).
/// <para>
/// <b>CurrentStock</b> = <c>InventoryBatches.QuantityRemaining</c> للدفعة بعينها (لا مجموع رصيد الصنف).<br/>
/// <b>WarehouseName</b> = اسم المستودع الحقيقي للدفعة (يُقرأ بـIgnoreQueryFilters — ليس null).<br/>
/// <b>DaysExpired</b> إشارته دلالية: موجب = منتهي منذ N يوماً · 0 = ينتهي اليوم (لم ينتهِ بعد) ·
/// سالب = لم ينتهِ بعد وينتهي خلال |N| يوماً (قريب من الانتهاء).
/// </para>
/// </summary>
public record ExpiredProductDto(
    int ProductId,
    string ProductName,
    string? CategoryName,
    string? WarehouseName,
    decimal CurrentStock,
    DateTime ExpirationDate,
    int DaysExpired,
    // G7-F3 — أُضيفت في آخر الوسائط بقيم افتراضية آمنة (RULE-N254: عرض رقم المستودع/الدفعة)
    short WarehouseId = 0,
    int BatchId = 0);

public record StockBalanceReportDto(
    int ProductId,
    string ProductName,
    string? CategoryName,
    int WarehouseId,
    string WarehouseName,
    decimal CurrentStock,
    decimal ReorderLevel,
    decimal Cost,
    decimal TotalValue,
    // G4 — حقول اختيارية مضافة بأمان في آخر الوسائط (لا تكسر استدعاءات MockReportDesktopService القائمة):
    IReadOnlyList<ReportUnitLevelDto>? UnitLevels = null,
    string? BaseUnitName = null
)
{
    public string BalanceStatus => CurrentStock < ReorderLevel ? "منخفض" : "طبيعي";
    public bool IsLowStock => CurrentStock < ReorderLevel;
}

public record WarehouseMovementReportDto(
    DateTime Date,
    int ProductId,
    string ProductName,
    string WarehouseName,
    string MovementType,
    decimal QuantityChange,
    decimal QuantityBefore,
    decimal QuantityAfter,
    string? ReferenceType,
    int? ReferenceId
);

public record LowStockReportDto(
    int     ProductId,
    string  ProductName,
    string? CategoryName,
    string  WarehouseName,
    decimal CurrentRetailQty,
    decimal ReorderLevelRetailQty,
    decimal DeficitRetailQty,
    decimal SuggestedWholesaleBoxes,
    decimal SuggestedRetailRemainder,
    string  WholesaleUnitName,
    string  RetailUnitName,
    decimal ConversionFactor
)
{
    // Backward-compatible properties
    public string? ProductCode => null;
    public string UnitName => RetailUnitName;
    public decimal Quantity => CurrentRetailQty;
    public decimal ReorderLevel => ReorderLevelRetailQty;
}

// Financial Reports DTOs
public record IncomeStatementDto(
    string Category,
    string Description,
    decimal Amount);

public record CashFlowItemDto(
    string Category,
    decimal Amount);

public record CashFlowReportDto(
    decimal OpeningBalance,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal NetCashFlow,
    decimal ClosingBalance,
    List<CashFlowItemDto> IncomeItems,
    List<CashFlowItemDto> ExpenseItems);

// ═══════════════════════════════════════════════════════
// Phase 23 — Customer Reports DTOs
// ═══════════════════════════════════════════════════════

public record CustomerBalanceReportDto(
    // G8-08: المفتاح الموحّد لمفتاح الطرف في تقارير الأرصدة والأعمار = PartyId (RULE-N169).
    int PartyId,
    string Name,
    string? Phone,
    string? GroupName,
    decimal CurrentBalance,
    decimal CreditLimit,
    string BalanceStatus
)
{
    // G8-N5: حُذف CustomerCode المشتق من المعرّف (نسخة ثانية من «الرقم») — لا كود طرف مستقل في القاعدة.
    // Backward-compatible properties
    public string CustomerName => Name;
    public decimal OpeningBalance => 0m;
    public decimal TotalSales => 0m;
    public decimal TotalPayments => 0m;
}

public record CustomerAgingReportDto(
    // G8-08: المفتاح الموحّد لمفتاح الطرف في تقارير الأرصدة والأعمار = PartyId (RULE-N169).
    int PartyId,
    string Name,
    string? Phone,
    decimal CurrentBalance,
    string AgingBucket,
    DateTime CalculationDate
);

// ═══════════════════════════════════════════════════════
// 7 New Report DTOs
// ═══════════════════════════════════════════════════════

/// <summary>
/// Detailed stock ledger entry — shows inventory movements with full audit trail.
/// </summary>
public record DetailedStockLedgerDto(
    DateTime Date,
    string ReferenceNo,
    string ReferenceType,
    string MovementType,
    decimal QuantityBefore,
    decimal QuantityChange,
    decimal QuantityAfter,
    decimal UnitCost,
    decimal TotalCost,
    string? CreatedBy,
    int ProductId = 0,
    int ReferenceId = 0,
    // G7-F3 / E-M5 — اسم الصنف (يُقرأ بـIgnoreQueryFilters) ليعرضه عمود «اسم الصنف» في الشاشة
    string? ProductName = null);

/// <summary>
/// Product profitability — sales revenue vs COGS per product.
/// </summary>
public record ProductProfitabilityDto(
    string ProductName,
    string? Category,
    decimal TotalSoldQty,
    decimal TotalSalesAmount,
    decimal TotalCOGS,
    decimal GrossProfit,
    decimal ProfitMargin);

/// <summary>
/// Profit broken down by customer (TASK-092 — Stage A mock contract).
/// </summary>
public record ProfitByCustomerDto(
    int CustomerId,
    string CustomerName,
    int InvoiceCount,
    decimal TotalSales,
    decimal TotalCost,
    decimal TotalProfit,
    decimal ProfitMargin);

/// <summary>
/// Combined sales/purchase returns report.
/// </summary>
public record ReturnsReportDto(
    string ReturnNo,
    DateTime Date,
    string Type,
    string? PartyName,
    string? ProductName,
    decimal Quantity,
    decimal Amount,
    string? Reason,
    string Status,
    int ReturnId = 0,
    int PartyId = 0,
    int ProductId = 0);

/// <summary>
/// Aging report — customer/supplier balance aging buckets.
/// </summary>
public record AgingReportDto(
    string Name,
    decimal TotalBalance,
    decimal Current,
    decimal Days1To30,
    decimal Days31To60,
    decimal Days61To90,
    decimal Days90Plus,
    decimal TotalDue,
    int PartyId = 0);
