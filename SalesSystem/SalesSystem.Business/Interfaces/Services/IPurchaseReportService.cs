using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for purchase-related reports (Phase 31).
/// </summary>
public interface IPurchaseReportService
{
    /// <summary>
    /// Gets purchases grouped by supplier.
    /// </summary>
    Result<List<PurchasesBySupplierDto>> GetPurchasesBySupplier(DateTime from, DateTime to);

    /// <summary>
    /// Gets purchases grouped by product with cost analysis.
    /// </summary>
    Result<List<PurchasesByProductDto>> GetPurchasesByProduct(DateTime from, DateTime to);

    /// <summary>
    /// Gets purchase trends grouped by period (monthly, quarterly).
    /// </summary>
    Result<List<PurchaseTrendDto>> GetPurchaseTrends(DateTime from, DateTime to, string groupBy);
}
