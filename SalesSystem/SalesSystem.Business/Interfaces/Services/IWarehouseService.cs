using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface IWarehouseService
{
    Result<WarehouseDto> GetById(int id);
    Result<PagedResult<WarehouseDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false);
    Result<WarehouseDto> Create(CreateWarehouseRequest request);
    Result<WarehouseDto> Update(int id, UpdateWarehouseRequest request);
    Result Delete(int id);
    Result PermanentDelete(int id);
    Result SetDefault(int id);
    Result Reactivate(int id);
}
