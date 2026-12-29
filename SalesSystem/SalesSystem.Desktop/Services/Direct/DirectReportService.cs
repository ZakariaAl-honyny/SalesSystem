using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using BizInterfaces = SalesSystem.Business.Interfaces.Services;

namespace SalesSystem.Desktop.Services.Direct;

/// <summary>
/// غلاف مباشر لتقارير المبيعات والمخزون — يستدعي خدمات طبقة الأعمال داخل نفس العملية.
/// </summary>
public class DirectReportService : IReportDesktopService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public DirectReportService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public async Task<Result<IReadOnlyList<SalesReportDto>>> GetSalesAsync(
        DateTime? from = null, DateTime? to = null, int? customerId = null, CancellationToken ct = default)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة تقرير المبيعات حسب العميل (SalesReportDto بلا CustomerId) — رفض صريح بدل تجاهل صامت
            if (customerId.HasValue)
                return Result<IReadOnlyList<SalesReportDto>>.Failure("تصفية تقرير المبيعات حسب العميل غير مدعومة حالياً");

            // F-15: BLL يتطلب تواريخ غير فارغة — افتراضات آمنة بلا DateTime.MaxValue (يتجنب Overflow في AddDays)
            var effectiveFrom = from ?? new DateTime(2000, 1, 1);
            var effectiveTo = to ?? DateTime.Today;

            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetSalesReportAsync(null, effectiveFrom, effectiveTo, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<SalesReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<SalesReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<SalesReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المبيعات");
        }
    }

    public async Task<Result<IReadOnlyList<PurchaseReportDto>>> GetPurchasesAsync(
        DateTime? from = null, DateTime? to = null, int? supplierId = null, CancellationToken ct = default)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة تقرير المشتريات حسب المورد — رفض صريح بدل تجاهل صامت
            if (supplierId.HasValue)
                return Result<IReadOnlyList<PurchaseReportDto>>.Failure("تصفية تقرير المشتريات حسب المورد غير مدعومة حالياً");

            // F-15: افتراضات آمنة بلا DateTime.MaxValue
            var effectiveFrom = from ?? new DateTime(2000, 1, 1);
            var effectiveTo = to ?? DateTime.Today;

            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetPurchasesReportAsync(null, effectiveFrom, effectiveTo, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<PurchaseReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<PurchaseReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<PurchaseReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المشتريات");
        }
    }

    public async Task<Result<IReadOnlyList<StockReportDto>>> GetStockReportAsync(
        int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetStockReportAsync(warehouseId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<StockReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<StockReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<StockReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المخزون");
        }
    }

    public async Task<Result<IReadOnlyList<CustomerBalanceReportDto>>> GetCustomerBalancesAsync(
        int? customerId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetCustomerBalancesReportAsync(customerId, ct);
                if (!r.IsSuccess)
                    return Result<IReadOnlyList<CustomerBalanceReportDto>>.Failure(r.Error!, r.ErrorCode);

                // F-08: الحقول الجديدة تُقرأ من DTO الموسّع (Phone/GroupName/CreditLimit) وحالة الرصيد من بيته الواحد
                var items = r.Value!
                    .Select(x => new CustomerBalanceReportDto(
                        PartyId: x.CustomerId,
                        Name: x.CustomerName,
                        Phone: x.Phone,
                        GroupName: x.GroupName,
                        CurrentBalance: x.CurrentBalance,
                        CreditLimit: x.CreditLimit,
                        BalanceStatus: x.BalanceStatus))
                    .ToList();

                return Result<IReadOnlyList<CustomerBalanceReportDto>>.Success(items);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<CustomerBalanceReportDto>>.Failure("حدث خطأ أثناء جلب أرصدة العملاء");
        }
    }

    public async Task<Result<IReadOnlyList<SupplierBalanceReportDto>>> GetSupplierBalancesAsync(
        int? supplierId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetSupplierBalancesReportAsync(supplierId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<SupplierBalanceReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<SupplierBalanceReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<SupplierBalanceReportDto>>.Failure("حدث خطأ أثناء جلب أرصدة الموردين");
        }
    }

    public async Task<Result<IReadOnlyList<ProductMovementReportDto>>> GetMovementsAsync(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null,
        CancellationToken ct = default)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة حركة المنتج حسب المستودع — رفض صريح بدل تجاهل صامت
            if (warehouseId.HasValue)
                return Result<IReadOnlyList<ProductMovementReportDto>>.Failure("تصفية تقرير حركة المنتج حسب المستودع غير مدعومة حالياً");

            // F-15: المرور كما هو — null = كل الأصناف، والقيمة <= 0 يرفضها BLL برسالة عربية
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetProductMovementsReportAsync(productId, from, to, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<ProductMovementReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<ProductMovementReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ProductMovementReportDto>>.Failure("حدث خطأ أثناء جلب تقرير حركة المنتجات");
        }
    }

    public async Task<Result<IReadOnlyList<LowStockReportDto>>> GetLowStockAsync(int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetLowStockReportAsync(warehouseId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<LowStockReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<LowStockReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<LowStockReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المخزون المنخفض");
        }
    }

    public async Task<Result<IReadOnlyList<ExpiredProductDto>>> GetExpiredProductsAsync(
        int thresholdDays = 0, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetExpiredProductsReportAsync(thresholdDays, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<ExpiredProductDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<ExpiredProductDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ExpiredProductDto>>.Failure("حدث خطأ أثناء جلب تقرير المنتجات منتهية الصلاحية");
        }
    }

    public async Task<Result<IReadOnlyList<StockBalanceReportDto>>> GetStockBalanceAsync(
        int? warehouseId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetStockBalanceReportAsync(warehouseId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<StockBalanceReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<StockBalanceReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<StockBalanceReportDto>>.Failure("حدث خطأ أثناء جلب تقرير أرصدة المخزون");
        }
    }

    public async Task<Result<IReadOnlyList<WarehouseMovementReportDto>>> GetWarehouseMovementsAsync(
        int? warehouseId = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetWarehouseMovementsAsync(warehouseId, from, to, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<WarehouseMovementReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure("حدث خطأ أثناء جلب تقرير حركة المستودعات");
        }
    }

    public async Task<Result<IReadOnlyList<DetailedStockLedgerDto>>> GetDetailedStockLedgerAsync(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null,
        CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetDetailedStockLedgerAsync(productId, warehouseId, from, to, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<DetailedStockLedgerDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure("حدث خطأ أثناء جلب دفتر حركة المخزون التفصيلي");
        }
    }

    public async Task<Result<IReadOnlyList<ReturnsReportDto>>> GetReturnsReportAsync(
        string? returnType = null, DateTime? from = null, DateTime? to = null, int? productId = null,
        CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetReturnsReportAsync(returnType, from, to, productId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<ReturnsReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<ReturnsReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ReturnsReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المرتجعات");
        }
    }

    public async Task<Result<IReadOnlyList<AgingReportDto>>> GetAgingReportAsync(
        string partyType = "Customers", int? partyId = null, CancellationToken ct = default)
    {
        try
        {
            return await ScopedServiceRunner.RunAsync(_scopeFactory, async sp =>
            {
                var reports = sp.GetRequiredService<BizInterfaces.IReportService>();
                var r = await reports.GetAgingReportAsync(partyType, partyId, ct);
                return r.IsSuccess
                    ? Result<IReadOnlyList<AgingReportDto>>.Success(r.Value!.ToList())
                    : Result<IReadOnlyList<AgingReportDto>>.Failure(r.Error!, r.ErrorCode);
            });
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<AgingReportDto>>.Failure("حدث خطأ أثناء جلب تقرير الأعمار");
        }
    }
}
