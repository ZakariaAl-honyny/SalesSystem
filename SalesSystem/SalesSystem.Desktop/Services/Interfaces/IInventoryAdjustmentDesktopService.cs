using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IInventoryAdjustmentDesktopService
{
    Result<IReadOnlyList<InventoryAdjustmentDto>> GetAll(bool includeInactive = false);
    Result<InventoryAdjustmentDto> GetById(int id);
    Result<InventoryAdjustmentDto> Create(CreateInventoryAdjustmentRequest request);
    Result<InventoryAdjustmentDto> Post(int id);
    Result Cancel(int id);
    Result<InventoryAdjustmentDto> AddLine(int id, AddInventoryAdjustmentLineRequest request);
}
