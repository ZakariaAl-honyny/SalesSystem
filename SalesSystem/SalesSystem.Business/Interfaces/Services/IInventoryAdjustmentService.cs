using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface IInventoryAdjustmentService
{
    Result<List<InventoryAdjustmentDto>> GetAll(bool includeInactive = false);
    Result<InventoryAdjustmentDto> GetById(int id);
    Result<InventoryAdjustmentDto> Create(CreateInventoryAdjustmentRequest request, int userId);
    Result<InventoryAdjustmentDto> AddLine(int adjustmentId, AddInventoryAdjustmentLineRequest request);
    Result<InventoryAdjustmentDto> Post(int id, int userId);
    Result Cancel(int id);
}
