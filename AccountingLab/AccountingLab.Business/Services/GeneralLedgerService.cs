using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Data;
using AccountingLab.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Business.Services;

/// <summary>
/// دفتر الأستاذ: كشف حساب لحساب واحد (رصيد افتتاحي + حركات الفترة + رصيد ختامي)
/// محسوب من القيود المرحّلة فقط.
/// </summary>
public class GeneralLedgerService : IGeneralLedgerService
{
    private readonly IDbContextFactory<AccountingDbContext> _factory;

    public GeneralLedgerService(IDbContextFactory<AccountingDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<AccountStatementReportDto>> GetAccountStatementAsync(int accountId, DateTime fromDate, DateTime toDate, CancellationToken ct = default)
    {
        try
        {
            if (accountId <= 0)
                return Result<AccountStatementReportDto>.Failure("يجب اختيار الحساب");
            if (fromDate == default || toDate == default)
                return Result<AccountStatementReportDto>.Failure("تاريخ البداية وتاريخ النهاية مطلوبان");

            var from = fromDate.Date;
            var to = toDate.Date;

            if (from > to)
                return Result<AccountStatementReportDto>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            await using var db = await _factory.CreateDbContextAsync(ct);

            var account = await db.Accounts.AsNoTracking()
                .Where(a => a.Id == accountId)
                .Select(a => new { a.Id, a.AccountCode, a.NameAr })
                .FirstOrDefaultAsync(ct);

            if (account == null)
                return Result<AccountStatementReportDto>.Failure("الحساب غير موجود");

            // القيود المرحّلة فقط — القيد الملغى أثره قائم عبر قيده العكسي المرحّل.
            var lines = await db.JournalEntryLines.AsNoTracking()
                .Where(l => l.AccountId == accountId)
                .Where(l => l.JournalEntry!.Status == JournalEntryStatus.Posted)
                .Where(l => l.JournalEntry!.EntryDate <= to)
                .Select(l => new
                {
                    l.Id,
                    l.Debit,
                    l.Credit,
                    LineDescription = l.Description,
                    EntryDate = l.JournalEntry!.EntryDate,
                    l.JournalEntry!.EntryNumber,
                    EntryDescription = l.JournalEntry!.Description
                })
                .ToListAsync(ct);

            var opening = 0m;
            var periodLines = new List<LineRow>(lines.Count);

            foreach (var line in lines)
            {
                if (line.EntryDate < from)
                {
                    // صافي (مدين − دائن) لما قبل الفترة.
                    opening += line.Debit - line.Credit;
                }
                else
                {
                    periodLines.Add(new LineRow(
                        line.Id,
                        new AccountStatementRowDto
                        {
                            EntryDate = line.EntryDate,
                            EntryNumber = line.EntryNumber,
                            Description = line.EntryDescription,
                            LineDescription = line.LineDescription,
                            Debit = line.Debit,
                            Credit = line.Credit
                        }));
                }
            }

            var rows = new List<AccountStatementRowDto>(periodLines.Count);
            var running = opening;

            foreach (var item in periodLines
                .OrderBy(x => x.Row.EntryDate)
                .ThenBy(x => x.Row.EntryNumber, StringComparer.Ordinal)
                .ThenBy(x => x.LineId))
            {
                running += item.Row.Debit - item.Row.Credit;
                item.Row.RunningBalance = running;
                rows.Add(item.Row);
            }

            var report = new AccountStatementReportDto
            {
                AccountId = account.Id,
                AccountCode = account.AccountCode,
                AccountName = account.NameAr,
                FromDate = from,
                ToDate = to,
                OpeningBalance = opening,
                Rows = rows
            };

            return Result<AccountStatementReportDto>.Success(report);
        }
        catch (Exception)
        {
            return Result<AccountStatementReportDto>.Failure("تعذر تحميل كشف الحساب");
        }
    }

    private sealed record LineRow(int LineId, AccountStatementRowDto Row);
}
