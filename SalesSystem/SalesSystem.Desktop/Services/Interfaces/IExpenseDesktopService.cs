using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface IExpenseDesktopService
{
    Result<IReadOnlyList<ExpenseDto>> GetAll(string? search = null, DateTime? from = null, DateTime? to = null, bool includeInactive = false);
    Result<ExpenseDto> GetById(int id);
    Result<ExpenseDto> Create(CreateExpenseRequest request);
    Result<ExpenseDto> Update(int id, UpdateExpenseRequest request);
    Result Delete(int id);
    Result<ExpenseDto> Post(int id);
    Result<ExpenseDto> Cancel(int id);
}
