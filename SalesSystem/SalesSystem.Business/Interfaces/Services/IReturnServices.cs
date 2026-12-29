using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface ISalesReturnService
{
    Result<SalesReturnDto> Create(CreateSalesReturnRequest request, int userId);
    Result<SalesReturnDto> GetById(int id);
    Result<PagedResult<SalesReturnDto>> GetAll(int? customerId, int page, int pageSize, bool includeInactive = false, string? search = null, DateTime? from = null, DateTime? to = null);
    Result<SalesReturnDto> Post(int id, int userId);
    Result<SalesReturnDto> Post(int id, PostSalesReturnRequest request, int userId);
    Result<SalesReturnDto> Cancel(int id, int userId);
}

public interface IPurchaseReturnService
{
    Result<PurchaseReturnDto> Create(CreatePurchaseReturnRequest request, int userId);
    Result<PurchaseReturnDto> GetById(int id);
    Result<PagedResult<PurchaseReturnDto>> GetAll(int? supplierId, int page, int pageSize, bool includeInactive = false, string? search = null, DateTime? from = null, DateTime? to = null);
    Result<PurchaseReturnDto> Post(int id, int userId);
    Result<PurchaseReturnDto> Cancel(int id, int userId);
}
