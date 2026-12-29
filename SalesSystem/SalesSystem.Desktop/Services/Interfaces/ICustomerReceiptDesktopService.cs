using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICustomerReceiptDesktopService
{
    Result<IReadOnlyList<CustomerReceiptDto>> GetAll();
    Result<CustomerReceiptDto> GetById(int id);
    Result<CustomerReceiptDto> Create(CreateCustomerReceiptRequest request);
    Result<CustomerReceiptDto> Update(int id, UpdateCustomerReceiptRequest request);
    Result Post(int id);
    Result<CustomerReceiptDto> AddApplication(int receiptId, AddReceiptApplicationRequest request);
    Result Cancel(int id);
}
