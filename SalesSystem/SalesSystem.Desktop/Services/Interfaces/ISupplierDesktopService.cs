using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISupplierDesktopService
{
    Result<IReadOnlyList<SupplierDto>> GetAll(string? search = null, bool includeInactive = false);
    Result<SupplierDto> GetById(int id);
    Result<SupplierDto> Create(CreateSupplierRequest r);
    Result<SupplierDto> Update(int id, UpdateSupplierRequest r);
    Result Deactivate(int id);
    Result Reactivate(int id);
}
