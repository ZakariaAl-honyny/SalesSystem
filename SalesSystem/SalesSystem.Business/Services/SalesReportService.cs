using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Services;

public class SalesReportService : ISalesReportService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<SalesReportService> _logger;

    public SalesReportService(IUnitOfWork uow, ILogger<SalesReportService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<Result<List<SalesByCustomerDto>>> GetSalesByCustomerAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesByCustomerDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales by customer from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            // G6-F2 (M2) · القيد المعلن: لا تخصم هذه المبيعات مرتجعات البيع (نفس قيد GetProfitByCustomerAsync).
            // العميل بفلتر HasQueryFilter(IsActive) ⇒ المعطَّل كان يسقط من Include فيظهر «عميل نقدي»/«غير معروف».
            // نقرأ الفواتير (نفس فلتر الحالة والتاريخ) ثم نجلب أسماء العملاء بـIgnoreQueryFilters — معرّفات النتيجة فقط.
            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);

            var neededCustomerIds = invoices.Select(si => si.CustomerId).ToHashSet();
            var customerNames = neededCustomerIds.Count == 0
                ? new Dictionary<int, string>()
                : (await _uow.Customers.ToListAsync(
                        c => neededCustomerIds.Contains(c.Id), null, ct, ignoreQueryFilters: true))
                    .ToDictionary(c => c.Id, c => c.Name);

            // TASK-086 §16: المدفوع/المتبقي الفعليان = المخزَّن + تخصيصات سندات القبض المرحّلة (نظير المشتريات).
            var postedAppliedByInvoice = await CustomerReceiptApplicationCalculator
                .GetPostedAppliedByInvoiceAsync(_uow, invoices.Select(si => si.Id).ToList(), ct);

            var rows = invoices.Select(si =>
            {
                var applied = postedAppliedByInvoice.GetValueOrDefault(si.Id, 0m);
                return new
                {
                    si.CustomerId,
                    CustomerName = customerNames.TryGetValue(si.CustomerId, out var customerName)
                        && !string.IsNullOrWhiteSpace(customerName)
                        ? customerName
                        : "غير معروف",
                    si.NetTotal,
                    PaidAmount = CustomerReceiptApplicationCalculator.EffectivePaid(si.PaidAmount, applied),
                    RemainingAmount = CustomerReceiptApplicationCalculator.EffectiveRemaining(si.NetTotal, si.PaidAmount, applied)
                };
            }).ToList();

            var grouped = rows
                .GroupBy(r => new { r.CustomerId, r.CustomerName })
                .Select(g => new SalesByCustomerDto(
                    g.Key.CustomerId,
                    g.Key.CustomerName,
                    g.Count(),
                    FinancialRounding.Money(g.Sum(r => r.NetTotal)),
                    FinancialRounding.Money(g.Sum(r => r.PaidAmount)),
                    FinancialRounding.Money(g.Sum(r => r.RemainingAmount))
                ))
                .OrderByDescending(dto => dto.TotalAmount)
                .ToList();

            return Result<List<SalesByCustomerDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales by customer report");
            return Result<List<SalesByCustomerDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المبيعات حسب العميل");
        }
    }

    // TASK-092 Stage B — تقرير «الربح حسب العميل» (نفس مجموعة GetSalesByCustomerAsync حرفياً:
    // فواتير بيع Posted فقط خلال [from.Date, EndExclusive(to)) — بلا خصم مرتجعات، مطابقةً للمبيعات حسب العميل).
    public async Task<Result<List<ProfitByCustomerDto>>> GetProfitByCustomerAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<ProfitByCustomerDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting profit by customer from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            // G6-F2 (M2): اسم العميل بـIgnoreQueryFilters — المعطَّل كان يسقط من Include فيظهر «عميل نقدي»/«غير معروف».
            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);

            var neededCustomerIds = invoices.Select(si => si.CustomerId).ToHashSet();
            var customerNames = neededCustomerIds.Count == 0
                ? new Dictionary<int, string>()
                : (await _uow.Customers.ToListAsync(
                        c => neededCustomerIds.Contains(c.Id), null, ct, ignoreQueryFilters: true))
                    .ToDictionary(c => c.Id, c => c.Name);

            // التكلفة = Σ(الكمية × UnitCost) لسطور فواتير نفس المجموعة — UnitCost يكتبه SalesService.PostAsync
            // من متوسط تكلفة الدفعات المسحوبة (RULE-N211). استعلام السطور بمعرّفات الفواتير كما GetSalesTrendsAsync.
            var invoiceIds = invoices.Select(si => si.Id).ToList();
            var costByInvoice = new Dictionary<int, decimal>();
            if (invoiceIds.Count > 0)
            {
                var invoiceLines = await _uow.SalesInvoiceLines.ToListAsync(
                    item => invoiceIds.Contains(item.SalesInvoiceId),
                    ct: ct);
                costByInvoice = invoiceLines
                    .GroupBy(item => item.SalesInvoiceId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(item => item.Quantity * item.UnitCost));
            }

            var rows = invoices.Select(si => new
            {
                si.CustomerId,
                CustomerName = customerNames.TryGetValue(si.CustomerId, out var customerName)
                    && !string.IsNullOrWhiteSpace(customerName)
                    ? customerName
                    : "غير معروف",
                si.NetTotal,
                Cost = costByInvoice.GetValueOrDefault(si.Id, 0m)
            }).ToList();

            var grouped = rows
                .GroupBy(r => new { r.CustomerId, r.CustomerName })
                .Select(g =>
                {
                    var totalSales = FinancialRounding.Money(g.Sum(r => r.NetTotal));
                    var totalCost = FinancialRounding.Money(g.Sum(r => r.Cost));
                    var totalProfit = FinancialRounding.Money(totalSales - totalCost);

                    return new ProfitByCustomerDto(
                        g.Key.CustomerId,
                        g.Key.CustomerName,
                        g.Count(),
                        totalSales,
                        totalCost,
                        totalProfit,
                        ProfitMarginPercent(totalSales, totalProfit));
                })
                .OrderByDescending(dto => dto.TotalProfit)
                .ThenByDescending(dto => dto.TotalSales)
                .ToList();

            return Result<List<ProfitByCustomerDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating profit by customer report");
            return Result<List<ProfitByCustomerDto>>.Failure("حدث خطأ أثناء إنشاء تقرير الربح حسب العميل");
        }
    }

    /// <summary>
    /// هامش الربح نسبة مئوية على مقياس 0..100 — <c>الربح ÷ المبيعات × 100</c> بتقريب AwayFromZero لمنزلتين،
    /// و0 عند انعدام المبيعات (RULE-N172 · TASK-092 — البيت الواحد داخل خدمة تقارير المبيعات).
    /// </summary>
    public static decimal ProfitMarginPercent(decimal totalSales, decimal totalProfit)
        => totalSales > 0
            ? Math.Round(totalProfit / totalSales * 100, 2, MidpointRounding.AwayFromZero)
            : 0m;

    public async Task<Result<List<SalesByProductDto>>> GetSalesByProductAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesByProductDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales by product from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            // G6-F2 (M2/M3) · القيد المعلن: لا تخصم هذه المبيعات مرتجعات البيع (نفس قيد GetProfitByCustomerAsync) — بلا تغيير سلوك.
            var invoiceItems = await _uow.SalesInvoiceLines.ToListAsync(
                item => item.SalesInvoice!.Status == InvoiceStatus.Posted
                     && item.SalesInvoice!.InvoiceDate >= fromDate
                     && item.SalesInvoice!.InvoiceDate < toExclusive,
                q => q.Include(item => item.SalesInvoice!),
                ct);

            var grouped = new List<SalesByProductDto>();
            if (invoiceItems.Count > 0)
            {
                // G6-F2 (M2): اسم الوحدة من ProductUnits→Units — الفلتر على Units فقط (ProductUnit بلا فلتر IsActive)
                // ونقرأ Units بـIgnoreFilters حتى لا تسقط وحدة معطّلة فيظهر «غير معروف» (نمط PurchaseReportService:113-125).
                // G9-F1 (أداء): قراءة الوحدات المطلوبة فقط بدل تحميل ProductUnits وUnits بالكامل (مع ignoreQueryFilters).
                var neededProductUnitIds = invoiceItems.Select(item => item.ProductUnitId).ToHashSet();
                var productUnits = await _uow.ProductUnits.ToListAsync(
                    pu => neededProductUnitIds.Contains(pu.Id),
                    ignoreQueryFilters: true,
                    ct: ct);
                var neededUnitIds = productUnits.Select(pu => pu.UnitId).ToHashSet();
                var unitNames = neededUnitIds.Count == 0
                    ? new Dictionary<short, string>()
                    : (await _uow.Units.ToListAsync(
                            u => neededUnitIds.Contains(u.Id),
                            ignoreQueryFilters: true,
                            ct: ct))
                        .ToDictionary(u => u.Id, u => u.Name);
                var unitNameByProductUnitId = productUnits
                    .ToDictionary(
                        pu => pu.Id,
                        pu => unitNames.TryGetValue(pu.UnitId, out var unitName) && !string.IsNullOrWhiteSpace(unitName)
                            ? unitName
                            : "غير معروف");

                // G6-F2 (M2): اسم الصنف بـIgnoreFilters (صنف معطّل كان يسقط من Include فيظهر «غير معروف») — استعلام واحد للأصناف المطلوبة فقط
                var neededProductIds = invoiceItems.Select(item => item.ProductId).ToHashSet();
                var productNames = (await _uow.Products.ToListAsync(
                        p => neededProductIds.Contains(p.Id),
                        ignoreQueryFilters: true,
                        ct: ct))
                    .ToDictionary(p => p.Id, p => p.Name);

                // G6-F2 (M3 — قرار المالك في G5 «تجميع بالصنف + الوحدة»): التجميع بمفتاح (ProductId + ProductUnitId)
                // فلا تُخلط كميات وحدات إدخال مختلفة (RULE-N207/N208).
                grouped = invoiceItems
                    .GroupBy(item => new
                    {
                        item.ProductId,
                        ProductName = productNames.TryGetValue(item.ProductId, out var productName) && !string.IsNullOrWhiteSpace(productName)
                            ? productName
                            : "غير معروف",
                        item.ProductUnitId,
                        UnitName = unitNameByProductUnitId.TryGetValue(item.ProductUnitId, out var name) ? name : "غير معروف"
                    })
                    .AsEnumerable()
                    .Select(g =>
                    {
                        var totalAmount = FinancialRounding.Money(g.Sum(item => item.LineTotal));
                        // F-17/F-18 (D-01): التكلفة من سطور الفواتير المرحّلة (الكمية × UnitCost) والربح = الإجمالي − التكلفة
                        var totalCost = FinancialRounding.Money(g.Sum(item => item.Quantity * item.UnitCost));
                        var totalProfit = FinancialRounding.Money(totalAmount - totalCost);
                        var quantity = FinancialRounding.Quantity(g.Sum(item => item.Quantity));
                        var profitMargin = ProfitMarginPercent(totalAmount, totalProfit);

                        return new SalesByProductDto(
                            g.Key.ProductId,
                            g.Key.ProductName,
                            quantity,
                            totalAmount,
                            totalCost,
                            totalProfit,
                            profitMargin
                        )
                        {
                            ProductUnitId = g.Key.ProductUnitId,
                            UnitName = g.Key.UnitName
                        };
                    })
                    .OrderByDescending(dto => dto.TotalAmount)
                    .ToList();
            }

            return Result<List<SalesByProductDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales by product report");
            return Result<List<SalesByProductDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المبيعات حسب المنتج");
        }
    }

    public async Task<Result<List<SalesByCategoryDto>>> GetSalesByCategoryAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesByCategoryDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales by category from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            // G9-F1 (Major): فلتر IsActive على Product/ProductCategory كان يُسقط المعطَّل من Include
            // فيظهر كل سطر لصنف/تصنيف معطَّل «غير مصنف» (CategoryId = 0) ⇒ إجماليات تصنيف خاطئة.
            // النمط المعتمد في هذا الملف: Include(SalesInvoice) فقط + قواميس بالمعرّفات المطلوبة عبر ignoreQueryFilters
            // (نفس GetSalesByCustomerAsync و GetSalesByProductAsync).
            var invoiceItems = await _uow.SalesInvoiceLines.ToListAsync(
                item => item.SalesInvoice!.Status == InvoiceStatus.Posted
                     && item.SalesInvoice!.InvoiceDate >= fromDate
                     && item.SalesInvoice!.InvoiceDate < toExclusive,
                q => q.Include(item => item.SalesInvoice!),
                ct);

            var grouped = new List<SalesByCategoryDto>();
            if (invoiceItems.Count > 0)
            {
                var neededProductIds = invoiceItems.Select(item => item.ProductId).ToHashSet();
                var categoryIdByProductId = (await _uow.Products.ToListAsync(
                        p => neededProductIds.Contains(p.Id),
                        ignoreQueryFilters: true,
                        ct: ct))
                    .ToDictionary(p => p.Id, p => p.CategoryId);

                var neededCategoryIds = categoryIdByProductId.Values.ToHashSet();
                var categoryNames = neededCategoryIds.Count == 0
                    ? new Dictionary<int, string>()
                    : (await _uow.ProductCategories.ToListAsync(
                            c => neededCategoryIds.Contains(c.Id),
                            ignoreQueryFilters: true,
                            ct: ct))
                        .ToDictionary(c => c.Id, c => c.Name);

                var categorized = invoiceItems
                    .Select(item => new
                    {
                        item.SalesInvoiceId,
                        item.LineTotal,
                        CategoryId = categoryIdByProductId.TryGetValue(item.ProductId, out var categoryId)
                            ? categoryId
                            : 0
                    })
                    .ToList();

                grouped = categorized
                    .Where(row => row.CategoryId > 0)
                    .GroupBy(row => row.CategoryId)
                    .Select(g => new SalesByCategoryDto(
                        g.Key,
                        categoryNames.TryGetValue(g.Key, out var categoryName) && !string.IsNullOrWhiteSpace(categoryName)
                            ? categoryName
                            : "غير معروف",
                        g.Select(item => item.SalesInvoiceId).Distinct().Count(),
                        FinancialRounding.Money(g.Sum(item => item.LineTotal))
                    ))
                    .OrderByDescending(dto => dto.TotalAmount)
                    .ToList();

                // Include uncategorized items (حالة احتياطية فقط: ProductId بلا صف تصنيف فعلاً — CategoryId إلزامي)
                var uncategorizedItems = categorized.Where(row => row.CategoryId <= 0).ToList();
                if (uncategorizedItems.Count > 0)
                {
                    grouped.Add(new SalesByCategoryDto(
                        0, "غير مصنف",
                        uncategorizedItems.Select(item => item.SalesInvoiceId).Distinct().Count(),
                        FinancialRounding.Money(uncategorizedItems.Sum(item => item.LineTotal))
                    ));
                }
            }

            return Result<List<SalesByCategoryDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales by category report");
            return Result<List<SalesByCategoryDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المبيعات حسب التصنيف");
        }
    }

    public async Task<Result<List<DailySalesSummaryDto>>> GetDailySalesSummaryAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<DailySalesSummaryDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting daily sales summary from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);

            // F-19 (D-07-4): الخصم يُطرح مرة واحدة — الإجمالي قبل الخصم = NetTotal + DiscountAmount، الصافي = NetTotal
            var grouped = invoices
                .GroupBy(si => si.InvoiceDate.Date)
                .Select(g => new DailySalesSummaryDto(
                    g.Key,
                    g.Count(),
                    FinancialRounding.Money(g.Sum(si => si.NetTotal + si.DiscountAmount)),
                    FinancialRounding.Money(g.Sum(si => si.DiscountAmount)),
                    FinancialRounding.Money(g.Sum(si => si.NetTotal))
                ))
                .OrderBy(dto => dto.Date)
                .ToList();

            return Result<List<DailySalesSummaryDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating daily sales summary");
            return Result<List<DailySalesSummaryDto>>.Failure("حدث خطأ أثناء إنشاء ملخص المبيعات اليومي");
        }
    }

    public async Task<Result<List<SalesTrendDto>>> GetSalesTrendsAsync(DateTime from, DateTime to, string groupBy, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesTrendDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales trends from {From} to {To} grouped by {GroupBy}", from, to, groupBy);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);

            // Get items for cost calculation — F-18: التكلفة الفعلية من السطور (الكمية × UnitCost) بدل 0 ثابت
            var invoiceIds = invoices.Select(i => i.Id).ToList();
            var items = await _uow.SalesInvoiceLines.ToListAsync(
                item => invoiceIds.Contains(item.SalesInvoiceId),
                ct: ct);
            var itemCostsByInvoice = items
                .GroupBy(item => item.SalesInvoiceId)
                .ToDictionary(
                    g => g.Key,
                    g => FinancialRounding.Money(g.Sum(item => item.Quantity * item.UnitCost)));

            Func<DateTime, string> keySelector = groupBy?.ToLower() switch
            {
                "monthly" or "month" => dt => dt.ToString("yyyy-MM"),
                "quarterly" or "quarter" => dt => $"{dt.Year}-Q{(dt.Month - 1) / 3 + 1}",
                "yearly" or "year" => dt => dt.ToString("yyyy"),
                _ => dt => dt.ToString("yyyy-MM")
            };

            var grouped = invoices
                .GroupBy(si => keySelector(si.InvoiceDate))
                .Select(g =>
                {
                    var totalSales = FinancialRounding.Money(g.Sum(si => si.NetTotal));
                    var totalCost = FinancialRounding.Money(g.Sum(si => itemCostsByInvoice.GetValueOrDefault(si.Id, 0m)));
                    var totalProfit = FinancialRounding.Money(totalSales - totalCost);
                    var profitMargin = ProfitMarginPercent(totalSales, totalProfit);

                    return new SalesTrendDto(g.Key, totalSales, totalCost, totalProfit, profitMargin);
                })
                .OrderBy(dto => dto.Period)
                .ToList();

            return Result<List<SalesTrendDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales trends");
            return Result<List<SalesTrendDto>>.Failure("حدث خطأ أثناء إنشاء اتجاهات المبيعات");
        }
    }

    public async Task<Result<List<SalesByUserDto>>> GetSalesByUserAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesByUserDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales by user from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                ct: ct);

            var grouped = invoices
                .Where(si => !string.IsNullOrEmpty(si.CreatedByUserName))
                .GroupBy(si => si.CreatedByUserName)
                .Select(g => new SalesByUserDto(
                    g.Key ?? "غير معروف",
                    g.Count(),
                    g.Sum(si => si.NetTotal)
                ))
                .OrderByDescending(dto => dto.TotalAmount)
                .ToList();

            return Result<List<SalesByUserDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating sales by user report");
            return Result<List<SalesByUserDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المبيعات حسب المستخدم");
        }
    }
}
