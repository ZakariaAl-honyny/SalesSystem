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

            var invoices = await _uow.SalesInvoices.ToListAsync(
                si => si.Status == InvoiceStatus.Posted && si.InvoiceDate >= fromDate && si.InvoiceDate < toExclusive,
                q => q.Include(si => si.Customer),
                ct);

            // TASK-086 §16: المدفوع/المتبقي الفعليان = المخزَّن + تخصيصات سندات القبض المرحّلة (نظير المشتريات).
            var postedAppliedByInvoice = await CustomerReceiptApplicationCalculator
                .GetPostedAppliedByInvoiceAsync(_uow, invoices.Select(si => si.Id).ToList(), ct);

            var grouped = invoices
                .GroupBy(si => new { si.CustomerId, CustomerName = si.Customer?.Name ?? "عميل نقدي" })
                .Select(g => new SalesByCustomerDto(
                    g.Key.CustomerId,
                    g.Key.CustomerName,
                    g.Count(),
                    g.Sum(si => si.NetTotal),
                    g.Sum(si => CustomerReceiptApplicationCalculator.EffectivePaid(
                        si.PaidAmount, postedAppliedByInvoice.GetValueOrDefault(si.Id, 0m))),
                    g.Sum(si => CustomerReceiptApplicationCalculator.EffectiveRemaining(
                        si.NetTotal, si.PaidAmount, postedAppliedByInvoice.GetValueOrDefault(si.Id, 0m)))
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

    public async Task<Result<List<SalesByProductDto>>> GetSalesByProductAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<SalesByProductDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting sales by product from {From} to {To}", from, to);

            var fromDate = ReportDateRange.StartDate(from);
            var toExclusive = ReportDateRange.EndExclusive(to);

            var invoiceItems = await _uow.SalesInvoiceLines.ToListAsync(
                item => item.SalesInvoice!.Status == InvoiceStatus.Posted
                     && item.SalesInvoice!.InvoiceDate >= fromDate
                     && item.SalesInvoice!.InvoiceDate < toExclusive,
                q => q.Include(item => item.SalesInvoice!).Include(item => item.Product),
                ct);

            var grouped = invoiceItems
                .GroupBy(item => new { item.ProductId, ProductName = item.Product != null ? item.Product.Name : "غير معروف" })
                .AsEnumerable()
                .Select(g =>
                {
                    var totalAmount = FinancialRounding.Money(g.Sum(item => item.LineTotal));
                    // F-17/F-18 (D-01): التكلفة من سطور الفواتير المرحّلة (الكمية × UnitCost) والربح = الإجمالي − التكلفة
                    var totalCost = FinancialRounding.Money(g.Sum(item => item.Quantity * item.UnitCost));
                    var totalProfit = FinancialRounding.Money(totalAmount - totalCost);
                    var quantity = g.Sum(item => item.Quantity);
                    var profitMargin = totalAmount > 0
                        ? Math.Round(totalProfit / totalAmount * 100, 2, MidpointRounding.AwayFromZero)
                        : 0;

                    return new SalesByProductDto(
                        g.Key.ProductId,
                        g.Key.ProductName,
                        quantity,
                        totalAmount,
                        totalCost,
                        totalProfit,
                        profitMargin
                    );
                })
                .OrderByDescending(dto => dto.TotalAmount)
                .ToList();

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

            var invoiceItems = await _uow.SalesInvoiceLines.ToListAsync(
                item => item.SalesInvoice!.Status == InvoiceStatus.Posted
                     && item.SalesInvoice!.InvoiceDate >= fromDate
                     && item.SalesInvoice!.InvoiceDate < toExclusive,
                q => q.Include(item => item.SalesInvoice!)
                      .Include(item => item.Product)
                      .ThenInclude(p => p!.ProductCategory),
                ct);

            var grouped = invoiceItems
                .Where(item => item.Product?.ProductCategory != null)
                .GroupBy(item => new { item.Product!.ProductCategory!.Id, item.Product.ProductCategory.Name })
                .Select(g => new SalesByCategoryDto(
                    g.Key.Id,
                    g.Key.Name,
                    g.Select(item => item.SalesInvoiceId).Distinct().Count(),
                    g.Sum(item => item.LineTotal)
                ))
                .OrderByDescending(dto => dto.TotalAmount)
                .ToList();

            // Include uncategorized items
            var uncategorizedItems = invoiceItems.Where(item => item.Product?.ProductCategory == null).ToList();
            if (uncategorizedItems.Count > 0)
            {
                grouped.Add(new SalesByCategoryDto(
                    0, "غير مصنف",
                    uncategorizedItems.Select(item => item.SalesInvoiceId).Distinct().Count(),
                    uncategorizedItems.Sum(item => item.LineTotal)
                ));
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
                    var profitMargin = totalSales > 0
                        ? Math.Round(totalProfit / totalSales * 100, 2, MidpointRounding.AwayFromZero)
                        : 0;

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
