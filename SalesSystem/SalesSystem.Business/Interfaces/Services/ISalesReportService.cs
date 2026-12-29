using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for sales-related reports (Phase 31).
/// </summary>
public interface ISalesReportService
{
    /// <summary>
    /// Gets sales grouped by customer.
    /// </summary>
    Result<List<SalesByCustomerDto>> GetSalesByCustomer(DateTime from, DateTime to);

    /// <summary>
    /// Gets profit broken down by customer (TASK-092 — إجمالي المبيعات · التكلفة · الربح · هامش الربح).
    /// </summary>
    Result<List<ProfitByCustomerDto>> GetProfitByCustomer(DateTime from, DateTime to);

    /// <summary>
    /// Gets sales grouped by product with profit analysis.
    /// </summary>
    Result<List<SalesByProductDto>> GetSalesByProduct(DateTime from, DateTime to);

    /// <summary>
    /// Gets sales grouped by product category.
    /// </summary>
    Result<List<SalesByCategoryDto>> GetSalesByCategory(DateTime from, DateTime to);

    /// <summary>
    /// Gets daily sales summary for a date range.
    /// </summary>
    Result<List<DailySalesSummaryDto>> GetDailySalesSummary(DateTime from, DateTime to);

    /// <summary>
    /// Gets sales trends grouped by period (monthly, quarterly).
    /// </summary>
    Result<List<SalesTrendDto>> GetSalesTrends(DateTime from, DateTime to, string groupBy);

    /// <summary>
    /// Gets sales grouped by user (who created the invoice).
    /// </summary>
    Result<List<SalesByUserDto>> GetSalesByUser(DateTime from, DateTime to);
}
