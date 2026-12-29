using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IPurchaseInvoiceDesktopService
{
    Result<IReadOnlyList<PurchaseInvoiceDto>> GetAll(string? search = null, DateTime? from = null, DateTime? to = null, byte? status = null);
    Result<PurchaseInvoiceDto> GetById(int id);
    Result<PurchaseInvoiceDto> Create(CreatePurchaseInvoiceRequest r);
    Result<PurchaseInvoiceDto> Update(int id, CreatePurchaseInvoiceRequest r);
    Result Post(int id);
    Result Cancel(int id);
}
