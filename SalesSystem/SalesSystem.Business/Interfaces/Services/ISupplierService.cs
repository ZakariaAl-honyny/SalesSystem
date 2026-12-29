using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface ISupplierService
{
    Result<SupplierDto> GetById(int id);
    Result<PagedResult<SupplierDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false);
    Result<SupplierDto> Create(CreateSupplierRequest request, int userId);
    Result<SupplierDto> Update(int id, UpdateSupplierRequest request, int userId);
    Result Delete(int id, int userId);
    Result PermanentDelete(int id, int userId);
    Result Reactivate(int id);
}
