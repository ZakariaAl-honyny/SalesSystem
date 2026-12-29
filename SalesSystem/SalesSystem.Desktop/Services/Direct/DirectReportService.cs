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
    private readonly BizInterfaces.IReportService _bll;

    public DirectReportService(BizInterfaces.IReportService bll)
    {
        _bll = bll;
    }

    public Result<IReadOnlyList<SalesReportDto>> GetSales(
        DateTime? from = null, DateTime? to = null, int? customerId = null)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة تقرير المبيعات حسب العميل (SalesReportDto بلا CustomerId) — رفض صريح بدل تجاهل صامت
            if (customerId.HasValue)
                return Result<IReadOnlyList<SalesReportDto>>.Failure("تصفية تقرير المبيعات حسب العميل غير مدعومة حالياً");

            // F-15: BLL يتطلب تواريخ غير فارغة — افتراضات آمنة بلا DateTime.MaxValue (يتجنب Overflow في AddDays)
            var effectiveFrom = from ?? new DateTime(2000, 1, 1);
            var effectiveTo = to ?? DateTime.Today;

            var r = _bll.GetSalesReport(null, effectiveFrom, effectiveTo);
            return r.IsSuccess
                ? Result<IReadOnlyList<SalesReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<SalesReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<SalesReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المبيعات");
        }
    }

    public Result<IReadOnlyList<PurchaseReportDto>> GetPurchases(
        DateTime? from = null, DateTime? to = null, int? supplierId = null)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة تقرير المشتريات حسب المورد — رفض صريح بدل تجاهل صامت
            if (supplierId.HasValue)
                return Result<IReadOnlyList<PurchaseReportDto>>.Failure("تصفية تقرير المشتريات حسب المورد غير مدعومة حالياً");

            // F-15: افتراضات آمنة بلا DateTime.MaxValue
            var effectiveFrom = from ?? new DateTime(2000, 1, 1);
            var effectiveTo = to ?? DateTime.Today;

            var r = _bll.GetPurchasesReport(null, effectiveFrom, effectiveTo);
            return r.IsSuccess
                ? Result<IReadOnlyList<PurchaseReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<PurchaseReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<PurchaseReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المشتريات");
        }
    }

    public Result<IReadOnlyList<StockReportDto>> GetStockReport(
        int? warehouseId = null)
    {
        try
        {
            var r = _bll.GetStockReport(warehouseId);
            return r.IsSuccess
                ? Result<IReadOnlyList<StockReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<StockReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<StockReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المخزون");
        }
    }

    public Result<IReadOnlyList<CustomerBalanceReportDto>> GetCustomerBalances(
        int? customerId = null)
    {
        try
        {
            var r = _bll.GetCustomerBalancesReport(customerId);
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
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<CustomerBalanceReportDto>>.Failure("حدث خطأ أثناء جلب أرصدة العملاء");
        }
    }

    public Result<IReadOnlyList<SupplierBalanceReportDto>> GetSupplierBalances(
        int? supplierId = null)
    {
        try
        {
            var r = _bll.GetSupplierBalancesReport(supplierId);
            return r.IsSuccess
                ? Result<IReadOnlyList<SupplierBalanceReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<SupplierBalanceReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<SupplierBalanceReportDto>>.Failure("حدث خطأ أثناء جلب أرصدة الموردين");
        }
    }

    public Result<IReadOnlyList<ProductMovementReportDto>> GetMovements(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            // F-14: BLL لا يدعم فلترة حركة المنتج حسب المستودع — رفض صريح بدل تجاهل صامت
            if (warehouseId.HasValue)
                return Result<IReadOnlyList<ProductMovementReportDto>>.Failure("تصفية تقرير حركة المنتج حسب المستودع غير مدعومة حالياً");

            // F-15: المرور كما هو — null = كل الأصناف، والقيمة <= 0 يرفضها BLL برسالة عربية
            var r = _bll.GetProductMovementsReport(productId, from, to);
            return r.IsSuccess
                ? Result<IReadOnlyList<ProductMovementReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<ProductMovementReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ProductMovementReportDto>>.Failure("حدث خطأ أثناء جلب تقرير حركة المنتجات");
        }
    }

    public Result<IReadOnlyList<LowStockReportDto>> GetLowStock(int? warehouseId = null)
    {
        try
        {
            var r = _bll.GetLowStockReport(warehouseId);
            return r.IsSuccess
                ? Result<IReadOnlyList<LowStockReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<LowStockReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<LowStockReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المخزون المنخفض");
        }
    }

    public Result<IReadOnlyList<ExpiredProductDto>> GetExpiredProducts(
        int thresholdDays = 0)
    {
        try
        {
            var r = _bll.GetExpiredProductsReport(thresholdDays);
            return r.IsSuccess
                ? Result<IReadOnlyList<ExpiredProductDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<ExpiredProductDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ExpiredProductDto>>.Failure("حدث خطأ أثناء جلب تقرير المنتجات منتهية الصلاحية");
        }
    }

    public Result<IReadOnlyList<StockBalanceReportDto>> GetStockBalance(
        int? warehouseId = null)
    {
        try
        {
            var r = _bll.GetStockBalanceReport(warehouseId);
            return r.IsSuccess
                ? Result<IReadOnlyList<StockBalanceReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<StockBalanceReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<StockBalanceReportDto>>.Failure("حدث خطأ أثناء جلب تقرير أرصدة المخزون");
        }
    }

    public Result<IReadOnlyList<WarehouseMovementReportDto>> GetWarehouseMovements(
        int? warehouseId = null, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            var r = _bll.GetWarehouseMovements(warehouseId, from, to);
            return r.IsSuccess
                ? Result<IReadOnlyList<WarehouseMovementReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<WarehouseMovementReportDto>>.Failure("حدث خطأ أثناء جلب تقرير حركة المستودعات");
        }
    }

    public Result<IReadOnlyList<DetailedStockLedgerDto>> GetDetailedStockLedger(
        int? productId = null, int? warehouseId = null, DateTime? from = null, DateTime? to = null)
    {
        try
        {
            var r = _bll.GetDetailedStockLedger(productId, warehouseId, from, to);
            return r.IsSuccess
                ? Result<IReadOnlyList<DetailedStockLedgerDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<DetailedStockLedgerDto>>.Failure("حدث خطأ أثناء جلب دفتر حركة المخزون التفصيلي");
        }
    }

    public Result<IReadOnlyList<ReturnsReportDto>> GetReturnsReport(
        string? returnType = null, DateTime? from = null, DateTime? to = null, int? productId = null)
    {
        try
        {
            var r = _bll.GetReturnsReport(returnType, from, to, productId);
            return r.IsSuccess
                ? Result<IReadOnlyList<ReturnsReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<ReturnsReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<ReturnsReportDto>>.Failure("حدث خطأ أثناء جلب تقرير المرتجعات");
        }
    }

    public Result<IReadOnlyList<AgingReportDto>> GetAgingReport(
        string partyType = "Customers", int? partyId = null)
    {
        try
        {
            var r = _bll.GetAgingReport(partyType, partyId);
            return r.IsSuccess
                ? Result<IReadOnlyList<AgingReportDto>>.Success(r.Value!.ToList())
                : Result<IReadOnlyList<AgingReportDto>>.Failure(r.Error!, r.ErrorCode);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<AgingReportDto>>.Failure("حدث خطأ أثناء جلب تقرير الأعمار");
        }
    }
}
