using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IPurchaseReturnDesktopService
{
    Result<IReadOnlyList<PurchaseReturnDto>> GetAll(string? search = null, DateTime? from = null, DateTime? to = null, int? supplierId = null, bool includeInactive = false);
    Result<PurchaseReturnDto> GetById(int id);
    Result<PurchaseReturnDto> Create(CreatePurchaseReturnRequest r); Result Post(int id); Result Cancel(int id);
}
