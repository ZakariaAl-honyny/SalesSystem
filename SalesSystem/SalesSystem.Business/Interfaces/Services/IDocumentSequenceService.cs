using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

public interface IDocumentSequenceService
{
    /// <summary>
    /// Reads the next sequence number without consuming it (used by the "New" screen — D-08).
    /// Returns 1 when the sequence row does not exist yet.
    /// </summary>
    Task<Result<int>> PeekNextAsync(string key, CancellationToken ct = default);

    /// <summary>
    /// Reserves a document number inside the caller's transaction (D-08):
    /// uses <paramref name="requestedNumber"/> when supplied (must be &gt; 0), otherwise the next sequence number;
    /// raises NextNumber = max(NextNumber, chosen + 1). Does NOT save changes — the caller persists
    /// the sequence together with the document inside its own transaction. Creates the row when missing.
    /// </summary>
    Task<Result<int>> ReserveAsync(string key, int? requestedNumber, CancellationToken ct = default);

    /// <summary>
    /// Gets all document sequences for admin management.
    /// </summary>
    Task<Result<List<DocumentSequenceDto>>> GetAllAsync(CancellationToken ct);

    /// <summary>
    /// Updates the next number for a document sequence (manual reset).
    /// </summary>
    Task<Result<DocumentSequenceDto>> UpdateSequenceAsync(int id, int nextNumber, CancellationToken ct);
}
