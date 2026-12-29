using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISupplierPaymentDesktopService
{
    Result<IReadOnlyList<SupplierPaymentDto>> GetAll(int? supplierId = null, DateTime? from = null, DateTime? to = null);
    Result<SupplierPaymentDto> Create(CreateSupplierPaymentRequest r);
    Result Cancel(int id);
}
