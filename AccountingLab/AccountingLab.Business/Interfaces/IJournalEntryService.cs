using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Requests;
using AccountingLab.Domain.Enums;

namespace AccountingLab.Business.Interfaces;

public interface IJournalEntryService
{
    Task<Result<IReadOnlyList<JournalEntryListItemDto>>> GetAllAsync(string? search = null, JournalEntryStatus? status = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default);
    Task<Result<JournalEntryDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<JournalEntryDto>> CreateAsync(CreateJournalEntryRequest request, CancellationToken ct = default);
    Task<Result<JournalEntryDto>> UpdateAsync(int id, UpdateJournalEntryRequest request, CancellationToken ct = default);
    Task<Result<JournalEntryDto>> PostAsync(int id, CancellationToken ct = default);
    Task<Result<JournalEntryDto>> CancelAsync(int id, CancellationToken ct = default);
    Task<Result> DeleteDraftAsync(int id, CancellationToken ct = default);
}
