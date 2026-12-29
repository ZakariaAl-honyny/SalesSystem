using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IUnitDesktopService
{
    Result<IReadOnlyList<UnitDto>> GetAll(bool includeInactive = false);
    Result<UnitDto> GetById(int id);
    Result<UnitDto> Create(CreateUnitRequest r);
    Result<UnitDto> Update(int id, UpdateUnitRequest r);
    Result Delete(int id);
    Result Reactivate(int id);
}
