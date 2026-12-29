using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISalesReturnDesktopService
{
    Result<IReadOnlyList<SalesReturnDto>> GetAll(string? search = null, DateTime? from = null, DateTime? to = null, int? customerId = null, bool includeInactive = false);
    Result<SalesReturnDto> GetById(int id);
    Result<SalesReturnDto> Create(CreateSalesReturnRequest r); Result Post(int id); Result Cancel(int id);
}
