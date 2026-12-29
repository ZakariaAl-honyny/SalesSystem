using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICategoryDesktopService
{
    Result<IReadOnlyList<CategoryDto>> GetAll(bool includeInactive = false);
    Result<CategoryDto> Create(CreateCategoryRequest r);
    Result<CategoryDto> Update(int id, UpdateCategoryRequest r);
    Result Delete(int id);
    Result Reactivate(int id);
}
