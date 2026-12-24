using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Business.Helpers;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Common.Enums;

namespace SalesSystem.Business.Services;

public class PurchaseReportService : IPurchaseReportService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<PurchaseReportService> _logger;

    public PurchaseReportService(IUnitOfWork uow, ILogger<PurchaseReportService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    public async Task<Result<List<PurchasesBySupplierDto>>> GetPurchasesBySupplierAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchasesBySupplierDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchases by supplier from {From} to {To}", from, to);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            var invoices = await _uow.PurchaseInvoices.ToListAsync(
                pi => pi.Status == InvoiceStatus.Posted && pi.InvoiceDate >= fromDateOnly && pi.InvoiceDate <= toDateOnly,
                q => q.Include(pi => pi.Supplier),
                ct);

            // B1/B2: القيم الفعلية = المخزَّن عند الإنشاء + تخصيصات سندات الصرف المرحّلة (استعلام واحد)
            var postedAppliedByInvoice = await SupplierPaymentApplicationCalculator
                .GetPostedAppliedByInvoiceAsync(_uow, invoices.Select(pi => pi.Id).ToList(), ct);

            var rows = invoices.Select(pi =>
            {
                var applied = postedAppliedByInvoice.GetValueOrDefault(pi.Id, 0m);
                return new
                {
                    pi.SupplierId,
                    SupplierName = pi.Supplier?.Name ?? "مورد",
                    pi.NetTotal,
                    PaidAmount = SupplierPaymentApplicationCalculator.EffectivePaid(pi.PaidAmount, applied),
                    RemainingAmount = SupplierPaymentApplicationCalculator.EffectiveRemaining(pi.NetTotal, pi.PaidAmount, applied)
                };
            }).ToList();

            var grouped = rows
                .GroupBy(r => new { r.SupplierId, r.SupplierName })
                .Select(g => new PurchasesBySupplierDto(
                    g.Key.SupplierId,
                    g.Key.SupplierName,
                    g.Count(),
                    g.Sum(r => r.NetTotal),
                    g.Sum(r => r.PaidAmount),
                    g.Sum(r => r.RemainingAmount)
                ))
                .OrderByDescending(dto => dto.TotalAmount)
                .ToList();

            return Result<List<PurchasesBySupplierDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating purchases by supplier report");
            return Result<List<PurchasesBySupplierDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المشتريات حسب المورد");
        }
    }

    public async Task<Result<List<PurchasesByProductDto>>> GetPurchasesByProductAsync(DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchasesByProductDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchases by product from {From} to {To}", from, to);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            var invoiceItems = await _uow.PurchaseInvoiceLines.ToListAsync(
                item => item.PurchaseInvoice!.Status == InvoiceStatus.Posted
                     && item.PurchaseInvoice!.InvoiceDate >= fromDateOnly
                     && item.PurchaseInvoice!.InvoiceDate <= toDateOnly,
                q => q.Include(item => item.PurchaseInvoice).Include(item => item.Product),
                ct);

            var grouped = invoiceItems
                .GroupBy(item => new { item.ProductId, ProductName = item.Product != null ? item.Product.Name : "غير معروف" })
                .Select(g => new PurchasesByProductDto(
                    g.Key.ProductId,
                    g.Key.ProductName,
                    g.Sum(item => item.Quantity),
                    g.Sum(item => item.LineTotal)
                ))
                .OrderByDescending(dto => dto.TotalCost)
                .ToList();

            return Result<List<PurchasesByProductDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating purchases by product report");
            return Result<List<PurchasesByProductDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المشتريات حسب المنتج");
        }
    }

    public async Task<Result<List<PurchaseTrendDto>>> GetPurchaseTrendsAsync(DateTime from, DateTime to, string groupBy, CancellationToken ct)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchaseTrendDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchase trends from {From} to {To} grouped by {GroupBy}", from, to, groupBy);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            var invoices = await _uow.PurchaseInvoices.ToListAsync(
                pi => pi.Status == InvoiceStatus.Posted && pi.InvoiceDate >= fromDateOnly && pi.InvoiceDate <= toDateOnly,
                ct: ct);

            // F-20: التكلفة الفعلية للفترة = Σ (كمية سطور الشراء × LandedUnitCost) بدل تكرار NetTotal
            var invoiceIds = invoices.Select(pi => pi.Id).ToList();
            var items = await _uow.PurchaseInvoiceLines.ToListAsync(
                item => invoiceIds.Contains(item.PurchaseInvoiceId),
                ct: ct);
            var costByInvoice = items
                .GroupBy(item => item.PurchaseInvoiceId)
                .ToDictionary(
                    g => g.Key,
                    g => FinancialRounding.Money(g.Sum(line => line.Quantity * line.LandedUnitCost)));

            Func<DateOnly, string> keySelector = groupBy?.ToLower() switch
            {
                "monthly" or "month" => dt => dt.ToString("yyyy-MM"),
                "quarterly" or "quarter" => dt => $"{dt.Year}-Q{(dt.Month - 1) / 3 + 1}",
                "yearly" or "year" => dt => dt.ToString("yyyy"),
                _ => dt => dt.ToString("yyyy-MM")
            };

            var grouped = invoices
                .GroupBy(pi => keySelector(pi.InvoiceDate))
                .Select(g => new PurchaseTrendDto(
                    g.Key,
                    FinancialRounding.Money(g.Sum(pi => pi.NetTotal)),
                    FinancialRounding.Money(g.Sum(pi => costByInvoice.GetValueOrDefault(pi.Id, 0m)))
                ))
                .OrderBy(dto => dto.Period)
                .ToList();

            return Result<List<PurchaseTrendDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating purchase trends");
            return Result<List<PurchaseTrendDto>>.Failure("حدث خطأ أثناء إنشاء اتجاهات المشتريات");
        }
    }
}
