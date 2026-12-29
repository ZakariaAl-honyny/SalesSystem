using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICustomerDesktopService
{
    Result<IReadOnlyList<CustomerDto>> GetAll(string? search = null, bool includeInactive = false);
    Result<CustomerDto> GetById(int id);
    Result<CustomerDto> Create(CreateCustomerRequest r);
    Result<CustomerDto> Update(int id, UpdateCustomerRequest r);
    Result Deactivate(int id);
    Result Reactivate(int id);
}
