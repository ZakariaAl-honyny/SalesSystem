using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IPurchaseReportDesktopService
{
    Result<IReadOnlyList<PurchasesBySupplierDto>> GetPurchasesBySupplier(DateTime from, DateTime to);
    Result<IReadOnlyList<PurchasesByProductDto>> GetPurchasesByProduct(DateTime from, DateTime to);
}
