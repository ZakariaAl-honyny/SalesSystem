using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;
namespace SalesSystem.Business.Services;

/// <summary>
/// Thread-safe document sequence generator (D-08).
/// Schema: DocumentType (unique key) + NextNumber (int).
/// Numbers are plain integers (1, 2, 3...) — no prefix/year formatting.
/// </summary>
public class DocumentSequenceService : IDocumentSequenceService
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<DocumentSequenceService> _logger;
    private static readonly SemaphoreSlim _lock = new(1, 1);

    public DocumentSequenceService(IUnitOfWork uow, ILogger<DocumentSequenceService> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    /// <summary>
    /// Reads the next sequence number without consuming it. Returns 1 when the row does not exist.
    /// </summary>
    public async Task<Result<int>> PeekNextAsync(string key, CancellationToken ct = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(key))
                return Result<int>.Failure("نوع المستند مطلوب");

            var sequence = await _uow.DocumentSequences
                .FirstOrDefaultAsync(s => s.DocumentType == key, ct);

            return Result<int>.Success(sequence?.NextNumber ?? 1);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error peeking next number for sequence {Key}", key);
            return Result<int>.Failure("حدث خطأ أثناء قراءة الرقم المتسلسل");
        }
    }

    /// <summary>
    /// Reserves a document number for the given key. Does NOT call SaveChangesAsync —
    /// the caller saves the sequence with the document inside its own transaction (D-08).
    /// </summary>
    public async Task<Result<int>> ReserveAsync(string key, int? requestedNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(key))
            return Result<int>.Failure("نوع المستند مطلوب");
        if (requestedNumber.HasValue && requestedNumber.Value <= 0)
            return Result<int>.Failure("رقم المستند يجب أن يكون أكبر من الصفر");

        await _lock.WaitAsync(ct);
        try
        {
            var sequence = await _uow.DocumentSequences
                .FirstOrDefaultAsync(s => s.DocumentType == key, ct);

            if (sequence == null)
            {
                sequence = DocumentSequence.Create(key);
                await _uow.DocumentSequences.AddAsync(sequence, ct);
            }

            var chosen = requestedNumber ?? sequence.NextNumber;
            var newNext = Math.Max(sequence.NextNumber, chosen + 1);
            if (sequence.NextNumber != newNext)
                sequence.SetNextNumber(newNext);

            _logger.LogInformation("Reserved sequence int {Number} for {Key} (NextNumber={Next})",
                chosen, key, sequence.NextNumber);

            return Result<int>.Success(chosen);
        }
        catch (DomainException ex)
        {
            return Result<int>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reserving sequence number for {Key}", key);
            return Result<int>.Failure("حدث خطأ أثناء توليد الرقم المتسلسل");
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <summary>
    /// Gets all document sequences for admin management.
    /// </summary>
    public async Task<Result<List<DocumentSequenceDto>>> GetAllAsync(CancellationToken ct)
    {
        try
        {
            var sequences = await _uow.DocumentSequences.ToListAsync(ct);
            var dtos = sequences
                .OrderByDescending(s => s.Id)
                .Select(s => new DocumentSequenceDto(s.Id, s.DocumentType, s.NextNumber))
                .ToList();
            return Result<List<DocumentSequenceDto>>.Success(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving document sequences");
            return Result<List<DocumentSequenceDto>>.Failure("حدث خطأ أثناء استرجاع تسلسل المستندات");
        }
    }

    /// <summary>
    /// Updates the next number for a document sequence (manual reset).
    /// Thread-safe via SemaphoreSlim.
    /// </summary>
    public async Task<Result<DocumentSequenceDto>> UpdateSequenceAsync(int id, int nextNumber, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var sequence = await _uow.DocumentSequences.GetByIdAsync(id, ct);
            if (sequence == null)
                return Result<DocumentSequenceDto>.Failure("تسلسل المستند غير موجود", ErrorCodes.NotFound);

            sequence.SetNextNumber(nextNumber);
            await _uow.SaveChangesAsync(ct);

            _logger.LogInformation("Document sequence {Id} ({Type}) updated. New NextNumber: {Next}",
                id, sequence.DocumentType, nextNumber);

            return Result<DocumentSequenceDto>.Success(
                new DocumentSequenceDto(sequence.Id, sequence.DocumentType, sequence.NextNumber));
        }
        catch (DomainException ex)
        {
            return Result<DocumentSequenceDto>.Failure(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating document sequence {Id}", id);
            return Result<DocumentSequenceDto>.Failure("حدث خطأ أثناء تحديث تسلسل المستند");
        }
        finally
        {
            _lock.Release();
        }
    }
}
