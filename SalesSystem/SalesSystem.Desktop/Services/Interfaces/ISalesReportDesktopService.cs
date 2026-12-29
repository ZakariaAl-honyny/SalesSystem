using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISalesReportDesktopService
{
    Result<IReadOnlyList<SalesByCustomerDto>> GetSalesByCustomer(DateTime from, DateTime to);
    Result<IReadOnlyList<SalesByProductDto>> GetSalesByProduct(DateTime from, DateTime to);
    Result<IReadOnlyList<SalesByCategoryDto>> GetSalesByCategory(DateTime from, DateTime to);
    Result<IReadOnlyList<DailySalesSummaryDto>> GetDailySalesSummary(DateTime from, DateTime to);
}
