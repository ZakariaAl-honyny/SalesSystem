using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICashBoxDesktopService
{
    Result<IReadOnlyList<CashBoxDto>> GetAll(bool includeInactive = false);
    Result<CashBoxDto> GetById(int id);
    Result<CashBoxDto> Create(CreateCashBoxRequest request);
    Result<CashBoxDto> Update(int id, UpdateCashBoxRequest request);
    Result Deactivate(int id);
    Result Transfer(CashTransferRequest request);
    Result Reactivate(int id);

    // G8-N2 — حركات الصندوق التفصيلية من المصدر الموحّد (RULE-N167/N173: الـMock بنفس الشكل)
    Result<IReadOnlyList<CashBoxMovementDto>> GetMovements(
        int cashBoxId, DateTime? from = null, DateTime? to = null);
}
