namespace AccountingLab.Business.DTOs;

/// <summary>
/// سطر في كشف حساب: حركة قيد مرحّل على الحساب مع الرصيد الجاري التراكمي.
/// </summary>
public class AccountStatementRowDto
{
    public DateTime EntryDate { get; set; }
    public string EntryNumber { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? LineDescription { get; set; }
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }

    /// <summary>
    /// الرصيد الجاري التراكمي: موجب = مدين، سالب = دائن.
    /// </summary>
    public decimal RunningBalance { get; set; }

    public decimal RunningDebit => RunningBalance > 0m ? RunningBalance : 0m;
    public decimal RunningCredit => RunningBalance < 0m ? -RunningBalance : 0m;
}

/// <summary>
/// تقرير كشف حساب لحساب واحد خلال فترة: رصيد افتتاحي + حركات + رصيد ختامي.
/// </summary>
public class AccountStatementReportDto
{
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    /// <summary>
    /// صافي (مدين − دائن) لما قبل الفترة: موجب = مدين، سالب = دائن.
    /// </summary>
    public decimal OpeningBalance { get; set; }

    public decimal OpeningDebit => OpeningBalance > 0m ? OpeningBalance : 0m;
    public decimal OpeningCredit => OpeningBalance < 0m ? -OpeningBalance : 0m;

    public List<AccountStatementRowDto> Rows { get; set; } = new();

    public decimal PeriodDebit => Rows.Sum(r => r.Debit);
    public decimal PeriodCredit => Rows.Sum(r => r.Credit);

    public decimal ClosingBalance => OpeningBalance + PeriodDebit - PeriodCredit;

    public decimal ClosingDebit => ClosingBalance > 0m ? ClosingBalance : 0m;
    public decimal ClosingCredit => ClosingBalance < 0m ? -ClosingBalance : 0m;
}
