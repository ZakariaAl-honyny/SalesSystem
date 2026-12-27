using SalesSystem.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ICashBoxDesktopService
{
    Task<Result<IReadOnlyList<CashBoxDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<Result<CashBoxDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<CashBoxDto>> CreateAsync(CreateCashBoxRequest request, CancellationToken ct = default);
    Task<Result<CashBoxDto>> UpdateAsync(int id, UpdateCashBoxRequest request, CancellationToken ct = default);
    Task<Result> DeactivateAsync(int id, CancellationToken ct = default);
    Task<Result> TransferAsync(CashTransferRequest request, CancellationToken ct = default);
    Task<Result> ReactivateAsync(int id, CancellationToken ct = default);

    // G8-N2 — حركات الصندوق التفصيلية من المصدر الموحّد (RULE-N167/N173: الـMock بنفس الشكل)
    Task<Result<IReadOnlyList<CashBoxMovementDto>>> GetMovementsAsync(
        int cashBoxId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
}
