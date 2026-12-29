using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISalesInvoiceDesktopService
{
    Result<IReadOnlyList<SalesInvoiceDto>> GetAll(string? search = null, DateTime? from = null, DateTime? to = null, byte? status = null);
    Result<SalesInvoiceDto> GetById(int id);
    Result<SalesInvoiceDto> Create(CreateSalesInvoiceRequest r);
    Result<SalesInvoiceDto> Update(int id, CreateSalesInvoiceRequest r);
    Result Post(int id);
    Result Cancel(int id);
}
