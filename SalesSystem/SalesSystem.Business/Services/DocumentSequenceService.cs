using Microsoft.Extensions.Logging;
using SalesSystem.Business.Interfaces;
using SalesSystem.Business.Interfaces.Services;
using SalesSystem.DTO.Common;
using SalesSystem.DTO;
using SalesSystem.Models;
using SalesSystem.Common.Exceptions;
namespace SalesSystem.Business.Services;

/// <summary>
/// Concurrency-safe document sequence generator (D-08).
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
    public Result<int> PeekNext(string key)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(key))
                return Result<int>.Failure("نوع المستند مطلوب");

            var sequence = _uow.DocumentSequences
                .FirstOrDefault(s => s.DocumentType == key);

            return Result<int>.Success(sequence?.NextNumber ?? 1);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error peeking next number for sequence {Key}", key);
            return Result<int>.Failure("حدث خطأ أثناء قراءة الرقم المتسلسل");
        }
    }

    /// <summary>
    /// Reserves a document number for the given key. Does NOT call SaveChanges —
    /// the caller saves the sequence with the document inside its own transaction (D-08).
    /// </summary>
    public Result<int> Reserve(string key, int? requestedNumber)
    {
        if (string.IsNullOrWhiteSpace(key))
            return Result<int>.Failure("نوع المستند مطلوب");
        if (requestedNumber.HasValue && requestedNumber.Value <= 0)
            return Result<int>.Failure("رقم المستند يجب أن يكون أكبر من الصفر");

        _lock.Wait();
        try
        {
            var sequence = _uow.DocumentSequences
                .FirstOrDefault(s => s.DocumentType == key);

            if (sequence == null)
            {
                sequence = DocumentSequence.Create(key);
                _uow.DocumentSequences.Add(sequence);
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
    public Result<List<DocumentSequenceDto>> GetAll()
    {
        try
        {
            var sequences = _uow.DocumentSequences.ToList();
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
    /// Concurrency-safe via SemaphoreSlim.
    /// </summary>
    public Result<DocumentSequenceDto> UpdateSequence(int id, int nextNumber)
    {
        _lock.Wait();
        try
        {
            var sequence = _uow.DocumentSequences.GetById(id);
            if (sequence == null)
                return Result<DocumentSequenceDto>.Failure("تسلسل المستند غير موجود", ErrorCodes.NotFound);

            sequence.SetNextNumber(nextNumber);
            _uow.SaveChanges();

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
