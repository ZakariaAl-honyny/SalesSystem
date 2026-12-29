using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface ICustomerService
{
    Result<CustomerDto> GetById(int id);
    Result<PagedResult<CustomerDto>> GetAll(string? search, int page, int pageSize, bool includeInactive = false);
    Result<CustomerDto> Create(CreateCustomerRequest request, int userId);
    Result<CustomerDto> Update(int id, UpdateCustomerRequest request, int userId);
    Result Delete(int id, int userId);
    Result PermanentDelete(int id, int userId);
    Result Reactivate(int id);
    Result<PagedResult<CustomerBalanceReportDto>> GetCustomerBalanceReport(int page, int pageSize, string? search = null);
    Result<PagedResult<CustomerAgingReportDto>> GetCustomerAgingReport(int page, int pageSize);
}
