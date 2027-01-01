using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Business.Requests;
using AccountingLab.Data;
using AccountingLab.Domain;
using AccountingLab.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Business.Services;

public class JournalEntryService : IJournalEntryService
{
    private const string NumberPrefix = "JE-";

    private readonly IDbContextFactory<AccountingDbContext> _factory;

    public JournalEntryService(IDbContextFactory<AccountingDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<IReadOnlyList<JournalEntryListItemDto>>> GetAllAsync(string? search = null, JournalEntryStatus? status = null, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var query = db.JournalEntries.AsNoTracking().AsQueryable();

            var term = search?.Trim();
            if (!string.IsNullOrEmpty(term))
                query = query.Where(e => e.EntryNumber.Contains(term) || e.Description.Contains(term));

            if (status.HasValue)
                query = query.Where(e => e.Status == status.Value);

            if (from.HasValue)
            {
                var fromDate = from.Value.Date;
                query = query.Where(e => e.EntryDate >= fromDate);
            }

            if (to.HasValue)
            {
                // "إلى" شامل اليوم كله.
                var toExclusive = to.Value.Date.AddDays(1);
                query = query.Where(e => e.EntryDate < toExclusive);
            }

            // الأسطر محمّلة لحساب مجموع المدين والدائن.
            var entries = await query
                .Include(e => e.Lines)
                .OrderByDescending(e => e.EntryDate)
                .ThenByDescending(e => e.EntryNumber)
                .ToListAsync(ct);

            var items = entries.Select(e => new JournalEntryListItemDto
            {
                Id = e.Id,
                EntryNumber = e.EntryNumber,
                EntryDate = e.EntryDate,
                Description = e.Description,
                EntryType = e.EntryType,
                Status = e.Status,
                TotalDebit = e.TotalDebit,
                TotalCredit = e.TotalCredit
            }).ToList();

            return Result<IReadOnlyList<JournalEntryListItemDto>>.Success(items);
        }
        catch (Exception)
        {
            return Result<IReadOnlyList<JournalEntryListItemDto>>.Failure("تعذر تحميل القيود");
        }
    }

    public async Task<Result<JournalEntryDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var entry = await db.JournalEntries.AsNoTracking()
                .Include(e => e.Lines)
                    .ThenInclude(l => l.Account)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entry == null)
                return Result<JournalEntryDto>.Failure("القيد غير موجود");

            return Result<JournalEntryDto>.Success(ToDto(entry));
        }
        catch (Exception)
        {
            return Result<JournalEntryDto>.Failure("تعذر تحميل القيد");
        }
    }

    public async Task<Result<JournalEntryDto>> CreateAsync(CreateJournalEntryRequest request, CancellationToken ct = default)
    {
        try
        {
            if (request == null)
                return Result<JournalEntryDto>.Failure("طلب إنشاء القيد مطلوب");

            await using var db = await _factory.CreateDbContextAsync(ct);

            var lines = request.Lines ?? new List<JournalEntryLineRequest>();

            var validation = await ValidateLinesAsync(db, lines, ct);
            if (!validation.IsSuccess)
                return Result<JournalEntryDto>.Failure(validation.Error!);

            var entryNumber = await GenerateEntryNumberAsync(db, ct);

            // المسودة قد تكون غير متوازنة — التوازن شرط في الترحيل فقط.
            var entry = JournalEntry.Create(entryNumber, request.EntryDate, request.Description, request.EntryType);

            foreach (var line in lines)
                entry.AddLine(line.AccountId, line.Debit, line.Credit, line.Description);

            db.JournalEntries.Add(entry);
            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(entry.Id, ct);
        }
        catch (DomainException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<JournalEntryDto>.Failure("تعذر إنشاء القيد");
        }
    }

    public async Task<Result<JournalEntryDto>> UpdateAsync(int id, UpdateJournalEntryRequest request, CancellationToken ct = default)
    {
        try
        {
            if (request == null)
                return Result<JournalEntryDto>.Failure("طلب تعديل القيد مطلوب");

            await using var db = await _factory.CreateDbContextAsync(ct);

            var entry = await db.JournalEntries
                .Include(e => e.Lines)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entry == null)
                return Result<JournalEntryDto>.Failure("القيد غير موجود");

            var lines = request.Lines ?? new List<JournalEntryLineRequest>();

            var validation = await ValidateLinesAsync(db, lines, ct);
            if (!validation.IsSuccess)
                return Result<JournalEntryDto>.Failure(validation.Error!);

            // الكيان يرفض التعديل إن لم يكن القيد مسودة.
            entry.UpdateHeader(request.EntryDate, request.Description, request.EntryType);
            entry.ClearLines();
            foreach (var line in lines)
                entry.AddLine(line.AccountId, line.Debit, line.Credit, line.Description);

            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(entry.Id, ct);
        }
        catch (DomainException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<JournalEntryDto>.Failure("تعذر تعديل القيد");
        }
    }

    public async Task<Result<JournalEntryDto>> PostAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var entry = await db.JournalEntries
                .Include(e => e.Lines)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entry == null)
                return Result<JournalEntryDto>.Failure("القيد غير موجود");

            // إعادة التحقق عند الترحيل: قد يكون حساب تغيّر (عُطّل أو صار رئيسياً) بعد إنشاء المسودة.
            var validation = await ValidateAccountsAsync(db, entry.Lines.Select(l => l.AccountId).Distinct().ToList(), ct);
            if (!validation.IsSuccess)
                return Result<JournalEntryDto>.Failure(validation.Error!);

            entry.Post();
            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(entry.Id, ct);
        }
        catch (DomainException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<JournalEntryDto>.Failure("تعذر ترحيل القيد");
        }
    }

    public async Task<Result<JournalEntryDto>> CancelAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);
            await using var transaction = await db.Database.BeginTransactionAsync(ct);

            var original = await db.JournalEntries
                .Include(e => e.Lines)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (original == null)
                return Result<JournalEntryDto>.Failure("القيد غير موجود");

            if (original.Status != JournalEntryStatus.Posted)
                return Result<JournalEntryDto>.Failure("لا يمكن إلغاء إلا قيد مرحّل");

            // الإلغاء = قيد عكسي مرحّل تلقائياً (قلب المدين والدائن) — لا حذف ولا تعديل على قيد مرحّل.
            var reversalNumber = await GenerateEntryNumberAsync(db, ct);
            var reversal = JournalEntry.Create(
                reversalNumber,
                original.EntryDate,
                $"قيد عكسي للقيد {original.EntryNumber}",
                JournalEntryType.Manual);

            foreach (var line in original.Lines)
                reversal.AddLine(line.AccountId, line.Credit, line.Debit, line.Description);

            reversal.Post();

            db.JournalEntries.Add(reversal);
            await db.SaveChangesAsync(ct);

            original.Cancel(reversal.Id);
            await db.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return await GetByIdAsync(original.Id, ct);
        }
        catch (DomainException ex)
        {
            return Result<JournalEntryDto>.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result<JournalEntryDto>.Failure("تعذر إلغاء القيد");
        }
    }

    public async Task<Result> DeleteDraftAsync(int id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _factory.CreateDbContextAsync(ct);

            var entry = await db.JournalEntries
                .Include(e => e.Lines)
                .FirstOrDefaultAsync(e => e.Id == id, ct);

            if (entry == null)
                return Result.Failure("القيد غير موجود");

            if (entry.Status != JournalEntryStatus.Draft)
                return Result.Failure("لا يمكن حذف إلا قيد مسودة");

            db.JournalEntryLines.RemoveRange(entry.Lines);
            db.JournalEntries.Remove(entry);
            await db.SaveChangesAsync(ct);

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
        catch (Exception)
        {
            return Result.Failure("تعذر حذف القيد");
        }
    }

    /// <summary>
    /// التحقق من كل حساب في الأسطر: موجود · نشط · فرعي (الترحيل على الحسابات الفرعية فقط).
    /// </summary>
    private static async Task<Result> ValidateLinesAsync(AccountingDbContext db, List<JournalEntryLineRequest> lines, CancellationToken ct)
    {
        foreach (var line in lines)
        {
            if (line == null)
                return Result.Failure("سطر القيد مطلوب");
        }

        var accountIds = lines
            .Select(l => l.AccountId)
            .Distinct()
            .ToList();

        return await ValidateAccountsAsync(db, accountIds, ct);
    }

    /// <summary>
    /// التحقق من مجموعة حسابات: موجودة · نشطة · فرعية — يُستخدم عند الإنشاء/التعديل وعند الترحيل.
    /// </summary>
    private static async Task<Result> ValidateAccountsAsync(AccountingDbContext db, IReadOnlyList<int> accountIds, CancellationToken ct)
    {
        if (accountIds.Count == 0)
            return Result.Success();

        var accounts = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, ct);

        foreach (var accountId in accountIds)
        {
            if (!accounts.TryGetValue(accountId, out var account))
                return Result.Failure("الحساب غير موجود");
            if (!account.IsActive)
                return Result.Failure($"الحساب {account.AccountCode} معطّل");
            if (!account.IsLeaf)
                return Result.Failure($"الحساب {account.AccountCode} رئيسي ولا يُرحَّل عليه");
        }

        return Result.Success();
    }

    /// <summary>
    /// رقم القيد تسلسلي تلقائي بالتنسيق JE-000001.
    /// </summary>
    private static async Task<string> GenerateEntryNumberAsync(AccountingDbContext db, CancellationToken ct)
    {
        var numbers = await db.JournalEntries.AsNoTracking()
            .Select(e => e.EntryNumber)
            .ToListAsync(ct);

        var max = 0;
        foreach (var number in numbers)
        {
            if (string.IsNullOrWhiteSpace(number))
                continue;

            var text = number.Trim();
            var dash = text.LastIndexOf('-');
            if (dash >= 0 && dash < text.Length - 1)
                text = text[(dash + 1)..];

            if (int.TryParse(text, out var parsed) && parsed > max)
                max = parsed;
        }

        return $"{NumberPrefix}{max + 1:000000}";
    }

    private static JournalEntryDto ToDto(JournalEntry entry) => new()
    {
        Id = entry.Id,
        EntryNumber = entry.EntryNumber,
        EntryDate = entry.EntryDate,
        Description = entry.Description,
        EntryType = entry.EntryType,
        Status = entry.Status,
        PostedAt = entry.PostedAt,
        ReversedByEntryId = entry.ReversedByEntryId,
        TotalDebit = entry.TotalDebit,
        TotalCredit = entry.TotalCredit,
        Lines = entry.Lines
            .OrderBy(l => l.Id)
            .Select(l => new JournalEntryLineDto
            {
                Id = l.Id,
                AccountId = l.AccountId,
                AccountCode = l.Account?.AccountCode ?? string.Empty,
                AccountName = l.Account?.NameAr ?? string.Empty,
                Debit = l.Debit,
                Credit = l.Credit,
                Description = l.Description
            }).ToList()
    };
}
