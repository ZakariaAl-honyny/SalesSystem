using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface ISupplierPaymentService
{
    Result<SupplierPaymentDto> Create(CreateSupplierPaymentRequest request, int userId);
    Result<PagedResult<SupplierPaymentDto>> GetAll(string? search, DateTime? from, DateTime? to, int page, int pageSize);
    Result<SupplierPaymentDto> GetById(int id);
    Result<SupplierPaymentDto> Update(int id, UpdateSupplierPaymentRequest request, int userId);
    Result Post(int id, int userId);
    Result Cancel(int id, int userId);
    Result Delete(int id, int userId);
}
