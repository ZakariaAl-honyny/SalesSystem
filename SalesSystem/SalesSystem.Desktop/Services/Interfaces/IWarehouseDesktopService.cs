using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IWarehouseDesktopService
{
    Result<IReadOnlyList<WarehouseDto>> GetAll(bool includeInactive = false);
    Result<WarehouseDto> GetById(int id);
    Result<IReadOnlyList<WarehouseStockDto>> GetStock(int warehouseId);
    Result<WarehouseDto> Create(CreateWarehouseRequest r);
    Result<WarehouseDto> Update(int id, UpdateWarehouseRequest r);
    Result SetDefault(int id);
    Result Reactivate(int id);
}
