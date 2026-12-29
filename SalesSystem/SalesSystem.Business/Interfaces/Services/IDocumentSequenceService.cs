using SalesSystem.DTO.Common;
using SalesSystem.DTO;

namespace SalesSystem.Business.Interfaces.Services;

public interface IDocumentSequenceService
{
    /// <summary>
    /// Reads the next sequence number without consuming it (used by the "New" screen — D-08).
    /// Returns 1 when the sequence row does not exist yet.
    /// </summary>
    Result<int> PeekNext(string key);

    /// <summary>
    /// Reserves a document number inside the caller's transaction (D-08):
    /// uses <paramref name="requestedNumber"/> when supplied (must be &gt; 0), otherwise the next sequence number;
    /// raises NextNumber = max(NextNumber, chosen + 1). Does NOT save changes — the caller persists
    /// the sequence together with the document inside its own transaction. Creates the row when missing.
    /// </summary>
    Result<int> Reserve(string key, int? requestedNumber);

    /// <summary>
    /// Gets all document sequences for admin management.
    /// </summary>
    Result<List<DocumentSequenceDto>> GetAll();

    /// <summary>
    /// Updates the next number for a document sequence (manual reset).
    /// </summary>
    Result<DocumentSequenceDto> UpdateSequence(int id, int nextNumber);
}
