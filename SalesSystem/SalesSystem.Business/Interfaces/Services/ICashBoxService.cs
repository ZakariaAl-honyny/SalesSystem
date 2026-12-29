using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

/// <summary>
/// Service for managing cash boxes — CRUD operations and balance queries.
/// Balance is computed from operational documents: sales, receipts, payments, and expenses.
/// </summary>
public interface ICashBoxService
{
    // Cash Box CRUD
    Result<List<CashBoxDto>> GetAll(bool includeInactive = false);
    Result<CashBoxDto> GetById(int id);
    Result<CashBoxDto> Create(CreateCashBoxRequest request, int userId);
    Result<CashBoxDto> Update(int id, UpdateCashBoxRequest request, int userId);
    Result Deactivate(int id);
    Result PermanentDelete(int id);
    Result Restore(int id);

    // Balance query
    Result<decimal> GetBalance(int cashBoxId);

    // G8-N2 — حركات الصندوق التفصيلية من نفس مصدر الرصيد الموحّد (CashMovementCalculator)
    Result<IReadOnlyList<CashBoxMovementDto>> GetMovements(
        int cashBoxId, DateTime? from = null, DateTime? to = null);
}
