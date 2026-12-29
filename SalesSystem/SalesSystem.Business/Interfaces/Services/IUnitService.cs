using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface IUnitService
{
    Result<UnitDto> GetById(int id);
    Result<PagedResult<UnitDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false);
    Result<UnitDto> Create(CreateUnitRequest request);
    Result<UnitDto> Update(int id, UpdateUnitRequest request);
    Result Delete(int id);
    Result PermanentDelete(int id);
    Result Reactivate(int id);
}
