using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Business.Interfaces.Services;

public interface IPurchaseService
{
    Result<PurchaseInvoiceDto> Create(CreatePurchaseInvoiceRequest request, int userId);
    Result<PurchaseInvoiceDto> Post(int id, int userId);
    Result<PurchaseInvoiceDto> Cancel(int id, int userId);
    Result<PurchaseInvoiceDto> GetById(int id);
    Result<PurchaseInvoiceDto> Update(int id, UpdatePurchaseInvoiceRequest request, int userId);
    Result<PagedResult<PurchaseInvoiceDto>> GetAll(
        int? supplierId, 
        int? status, 
        string? search = null, 
        DateTime? from = null, 
        DateTime? to = null, 
        int page = 1, 
        int pageSize = 10, 
        bool includeInactive = false);

    /// <summary>
    /// Updates the attachment path for a purchase invoice.
    /// </summary>
    Result<PurchaseInvoiceDto> SetAttachment(int id, string filePath);
}
