using AccountingLab.Business.Common;
using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Data;
using AccountingLab.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace AccountingLab.Business.Services;

public class TrialBalanceService : ITrialBalanceService
{
    private readonly IDbContextFactory<AccountingDbContext> _factory;

    public TrialBalanceService(IDbContextFactory<AccountingDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<Result<TrialBalanceReportDto>> GetAsync(DateTime fromDate, DateTime toDate, CancellationToken ct = default)
    {
        try
        {
            if (fromDate.Date > toDate.Date)
                return Result<TrialBalanceReportDto>.Failure("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");

            var from = fromDate.Date;
            var to = toDate.Date;

            await using var db = await _factory.CreateDbContextAsync(ct);

            // ميزان المراجعة يُحسب من القيود المرحّلة فقط — القيد الملغى أثره قائم عبر قيده العكسي المرحّل.
            var lines = await db.JournalEntryLines.AsNoTracking()
                .Where(l => l.JournalEntry!.Status == JournalEntryStatus.Posted)
                .Where(l => l.JournalEntry!.EntryDate <= to)
                .Select(l => new
                {
                    l.AccountId,
                    l.Debit,
                    l.Credit,
                    l.JournalEntry!.EntryDate
                })
                .ToListAsync(ct);

            var accounts = await db.Accounts.AsNoTracking()
                .Select(a => new { a.Id, a.AccountCode, a.NameAr })
                .ToListAsync(ct);

            var byAccount = lines.GroupBy(l => l.AccountId).ToDictionary(g => g.Key, g => g.ToList());

            var rows = new List<TrialBalanceRowDto>();

            foreach (var account in accounts.OrderBy(a => a.AccountCode, StringComparer.Ordinal))
            {
                var openingDebit = 0m;
                var openingCredit = 0m;
                var periodDebit = 0m;
                var periodCredit = 0m;
                var closingDebit = 0m;
                var closingCredit = 0m;

                if (byAccount.TryGetValue(account.Id, out var accountLines))
                {
                    var beforeNet = 0m;   // صافي ما قبل الفترة = الافتتاحي
                    var debitSum = 0m;
                    var creditSum = 0m;

                    foreach (var line in accountLines)
                    {
                        if (line.EntryDate < from)
                        {
                            beforeNet += line.Debit - line.Credit;
                        }
                        else if (line.EntryDate <= to)
                        {
                            debitSum += line.Debit;
                            creditSum += line.Credit;
                        }
                    }

                    // الرصيد يظهر في عمود المدين إن كان موجباً وفي عمود الدائن إن كان سالباً — والصفر لا يُعرض.
                    if (beforeNet > 0m)
                        openingDebit = beforeNet;
                    else if (beforeNet < 0m)
                        openingCredit = -beforeNet;

                    periodDebit = debitSum;
                    periodCredit = creditSum;

                    var closingNet = beforeNet + debitSum - creditSum;
                    if (closingNet > 0m)
                        closingDebit = closingNet;
                    else if (closingNet < 0m)
                        closingCredit = -closingNet;
                }

                var hasAmount = openingDebit != 0m || openingCredit != 0m
                    || periodDebit != 0m || periodCredit != 0m
                    || closingDebit != 0m || closingCredit != 0m;
                if (!hasAmount)
                    continue;

                rows.Add(new TrialBalanceRowDto
                {
                    AccountCode = account.AccountCode,
                    AccountName = account.NameAr,
                    OpeningDebit = openingDebit,
                    OpeningCredit = openingCredit,
                    PeriodDebit = periodDebit,
                    PeriodCredit = periodCredit,
                    ClosingDebit = closingDebit,
                    ClosingCredit = closingCredit
                });
            }

            var report = new TrialBalanceReportDto
            {
                FromDate = from,
                ToDate = to,
                Rows = rows
            };

            return Result<TrialBalanceReportDto>.Success(report);
        }
        catch (Exception)
        {
            return Result<TrialBalanceReportDto>.Failure("تعذر تحميل ميزان المراجعة");
        }
    }
}
