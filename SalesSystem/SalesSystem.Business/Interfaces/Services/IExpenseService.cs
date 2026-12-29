using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface IExpenseService
{
    Result<ExpenseDto> Create(CreateExpenseRequest request, int userId);
    Result<ExpenseDto> GetById(int id);
    Result<PagedResult<ExpenseDto>> GetAll(string? search, DateTime? from, DateTime? to, int page, int pageSize, bool includeInactive = false);
    Result<ExpenseDto> Update(int id, UpdateExpenseRequest request, int userId);
    Result Delete(int id);
    Result<ExpenseDto> Post(int id, int userId);
    Result<ExpenseDto> Cancel(int id);
}
