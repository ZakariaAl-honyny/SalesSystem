using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface ISalesService
{
    Result<SalesInvoiceDto> Create(CreateSalesInvoiceRequest request, int userId);
    Result<SalesInvoiceDto> Post(int id, int userId);
    Result<SalesInvoiceDto> Post(int id, PostSalesInvoiceRequest request, int userId);
    Result<SalesInvoiceDto> Cancel(int id, int userId);
    Result<SalesInvoiceDto> GetById(int id);
    Result<SalesInvoiceDto> Update(int id, UpdateSalesInvoiceRequest request, int userId);
    Result<PagedResult<SalesInvoiceDto>> GetAll(
        int? customerId, 
        int? status, 
        string? search = null, 
        DateTime? from = null, 
        DateTime? to = null, 
        int page = 1, 
        int pageSize = 10, 
        bool includeInactive = false);
}
