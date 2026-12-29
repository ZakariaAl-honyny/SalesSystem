using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IInventoryBatchDesktopService
{
    Result<IReadOnlyList<InventoryBatchDto>> GetByProduct(int productId, int? warehouseId = null);
    Result<InventoryBatchDto> GetById(int id);
    Result<InventoryBatchDto> Create(CreateInventoryBatchRequest request);
    Result Deactivate(int id);
}
