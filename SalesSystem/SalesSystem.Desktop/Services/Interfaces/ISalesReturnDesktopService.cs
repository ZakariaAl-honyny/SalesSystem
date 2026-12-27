using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;

namespace SalesSystem.Desktop.Services.Interfaces;

public interface ISalesReturnDesktopService
{
    Task<Result<IReadOnlyList<SalesReturnDto>>> GetAllAsync(string? search = null, DateTime? from = null, DateTime? to = null, int? customerId = null, bool includeInactive = false, CancellationToken ct = default);
    Task<Result<SalesReturnDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<SalesReturnDto>> CreateAsync(CreateSalesReturnRequest r, CancellationToken ct = default); Task<Result> PostAsync(int id, CancellationToken ct = default); Task<Result> CancelAsync(int id, CancellationToken ct = default);
}
