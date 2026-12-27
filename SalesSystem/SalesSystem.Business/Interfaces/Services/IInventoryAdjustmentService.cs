using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Business.Interfaces.Services;

public interface IInventoryAdjustmentService
{
    Task<Result<List<InventoryAdjustmentDto>>> GetAllAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<Result<InventoryAdjustmentDto>> GetByIdAsync(int id, CancellationToken ct);
    Task<Result<InventoryAdjustmentDto>> CreateAsync(CreateInventoryAdjustmentRequest request, int userId, CancellationToken ct);
    Task<Result<InventoryAdjustmentDto>> AddLineAsync(int adjustmentId, AddInventoryAdjustmentLineRequest request, CancellationToken ct);
    Task<Result<InventoryAdjustmentDto>> PostAsync(int id, int userId, CancellationToken ct);
    Task<Result> CancelAsync(int id, CancellationToken ct);
}
