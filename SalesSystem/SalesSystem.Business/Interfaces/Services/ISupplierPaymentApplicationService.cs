using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface ISupplierPaymentApplicationService
{
    Result<List<SupplierPaymentApplicationDto>> GetAll(int? supplierPaymentId, int? purchaseInvoiceId);
    Result<SupplierPaymentApplicationDto> GetById(int id);
    Result<SupplierPaymentApplicationDto> Create(CreateSupplierPaymentApplicationRequest request);
    Result Delete(int id);
}
