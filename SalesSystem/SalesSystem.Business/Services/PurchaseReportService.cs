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

    public Result<List<PurchasesBySupplierDto>> GetPurchasesBySupplier(DateTime from, DateTime to)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchasesBySupplierDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchases by supplier from {From} to {To}", from, to);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            // G5-R5a (RULE-N251): المورد بفلتر HasQueryFilter(IsActive) ⇒ المعطَّل كان يسقط من Include فيظهر «غير معروف».
            // نقرأ الفواتير (نفس فلتر الحالة والتاريخ) ثم نجلب اسم المورد بـIgnoreQueryFilters — استعلام واحد للمعرّفات المطلوبة فقط.
            var invoices = _uow.PurchaseInvoices.ToList(
                pi => pi.Status == InvoiceStatus.Posted && pi.InvoiceDate >= fromDateOnly && pi.InvoiceDate <= toDateOnly);

            var neededSupplierIds = invoices.Select(pi => pi.SupplierId).ToHashSet();
            var supplierNames = neededSupplierIds.Count == 0
                ? new Dictionary<int, string>()
                : (_uow.Suppliers.ToList(
                        s => neededSupplierIds.Contains(s.Id), null, ignoreQueryFilters: true))
                    .ToDictionary(s => s.Id, s => s.Name);

            // B1/B2: القيم الفعلية = المخزَّن عند الإنشاء + صافي تخصيصات سندات الصرف المرحّلة بعد العكوس المرحّلة
            // (استعلام الفواتير أعلاه + استعلامان داخل SupplierPaymentApplicationCalculator: التخصيصات ثم العكوس)
            var postedAppliedByInvoice = SupplierPaymentApplicationCalculator
                .GetPostedAppliedByInvoice(_uow, invoices.Select(pi => pi.Id).ToList());

            var rows = invoices.Select(pi =>
            {
                var applied = postedAppliedByInvoice.GetValueOrDefault(pi.Id, 0m);
                return new
                {
                    pi.SupplierId,
                    SupplierName = supplierNames.TryGetValue(pi.SupplierId, out var supplierName)
                        && !string.IsNullOrWhiteSpace(supplierName)
                        ? supplierName
                        : "غير معروف",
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
                    FinancialRounding.Money(g.Sum(r => r.NetTotal)),
                    FinancialRounding.Money(g.Sum(r => r.PaidAmount)),
                    FinancialRounding.Money(g.Sum(r => r.RemainingAmount))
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

    public Result<List<PurchasesByProductDto>> GetPurchasesByProduct(DateTime from, DateTime to)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchasesByProductDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchases by product from {From} to {To}", from, to);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            var invoiceItems = _uow.PurchaseInvoiceLines.ToList(
                item => item.PurchaseInvoice!.Status == InvoiceStatus.Posted
                     && item.PurchaseInvoice!.InvoiceDate >= fromDateOnly
                     && item.PurchaseInvoice!.InvoiceDate <= toDateOnly,
                q => q.Include(item => item.PurchaseInvoice));

            var grouped = new List<PurchasesByProductDto>();
            if (invoiceItems.Count > 0)
            {
                // G5-F9a: اسم الوحدة من ProductUnits→Units — الفلتر على Units فقط (ProductUnit بلا فلتر IsActive)
                // ونقرأ Units بـIgnoreFilters حتى لا تسقط وحدة معطّلة فيظهر «غير معروف»
                // G9-F1 (أداء): قراءة الوحدات المطلوبة فقط بدل تحميل ProductUnits وUnits بالكامل (مع ignoreQueryFilters).
                var neededProductUnitIds = invoiceItems.Select(item => item.ProductUnitId).ToHashSet();
                var productUnits = _uow.ProductUnits.ToList(
                    pu => neededProductUnitIds.Contains(pu.Id),
                    ignoreQueryFilters: true);
                var neededUnitIds = productUnits.Select(pu => pu.UnitId).ToHashSet();
                var unitNames = neededUnitIds.Count == 0
                    ? new Dictionary<short, string>()
                    : (_uow.Units.ToList(
                            u => neededUnitIds.Contains(u.Id),
                            ignoreQueryFilters: true))
                        .ToDictionary(u => u.Id, u => u.Name);
                var unitNameByProductUnitId = productUnits
                    .ToDictionary(
                        pu => pu.Id,
                        pu => unitNames.TryGetValue(pu.UnitId, out var unitName) && !string.IsNullOrWhiteSpace(unitName)
                            ? unitName
                            : "غير معروف");

                // G5-R4: اسم الصنف بـIgnoreFilters (صنف معطّل كان يسقط من Include فيظهر «غير معروف») — استعلام واحد للأصناف المطلوبة فقط
                var neededProductIds = invoiceItems.Select(item => item.ProductId).ToHashSet();
                var productNames = (_uow.Products.ToList(
                        p => neededProductIds.Contains(p.Id),
                        ignoreQueryFilters: true))
                    .ToDictionary(p => p.Id, p => p.Name);

                // G5-F9a: التجميع بمفتاح (ProductId + ProductUnitId) — كل سطر = صنف بوحدة إدخال واحدة (RULE-N207/N208)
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
                    .Select(g => new PurchasesByProductDto(
                        g.Key.ProductId,
                        g.Key.ProductName,
                        FinancialRounding.Quantity(g.Sum(item => item.Quantity)),
                        FinancialRounding.Money(g.Sum(item => item.LineTotal))
                    )
                    {
                        ProductUnitId = g.Key.ProductUnitId,
                        UnitName = g.Key.UnitName
                    })
                    .OrderByDescending(dto => dto.TotalCost)
                    .ToList();
            }

            return Result<List<PurchasesByProductDto>>.Success(grouped);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating purchases by product report");
            return Result<List<PurchasesByProductDto>>.Failure("حدث خطأ أثناء إنشاء تقرير المشتريات حسب المنتج");
        }
    }

    public Result<List<PurchaseTrendDto>> GetPurchaseTrends(DateTime from, DateTime to, string groupBy)
    {
        try
        {
            if (!ReportDateRange.IsValid(from, to))
                return Result<List<PurchaseTrendDto>>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            _logger.LogInformation("Getting purchase trends from {From} to {To} grouped by {GroupBy}", from, to, groupBy);

            var fromDateOnly = ReportDateRange.ToDateOnly(from);
            var toDateOnly = ReportDateRange.ToDateOnly(to);

            var invoices = _uow.PurchaseInvoices.ToList(
                pi => pi.Status == InvoiceStatus.Posted && pi.InvoiceDate >= fromDateOnly && pi.InvoiceDate <= toDateOnly);

            // F-20: التكلفة الفعلية للفترة = Σ (كمية سطور الشراء × LandedUnitCost) بدل تكرار NetTotal
            var invoiceIds = invoices.Select(pi => pi.Id).ToList();
            var items = _uow.PurchaseInvoiceLines.ToList(
                item => invoiceIds.Contains(item.PurchaseInvoiceId));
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
