namespace AccountingLab.Business.DTOs;

public class TrialBalanceRowDto
{
    public string AccountCode { get; set; } = string.Empty;
    public string AccountName { get; set; } = string.Empty;
    public decimal OpeningDebit { get; set; }
    public decimal OpeningCredit { get; set; }
    public decimal PeriodDebit { get; set; }
    public decimal PeriodCredit { get; set; }
    public decimal ClosingDebit { get; set; }
    public decimal ClosingCredit { get; set; }
}

public class TrialBalanceReportDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public List<TrialBalanceRowDto> Rows { get; set; } = new();

    public decimal TotalOpeningDebit => Rows.Sum(r => r.OpeningDebit);
    public decimal TotalOpeningCredit => Rows.Sum(r => r.OpeningCredit);
    public decimal TotalPeriodDebit => Rows.Sum(r => r.PeriodDebit);
    public decimal TotalPeriodCredit => Rows.Sum(r => r.PeriodCredit);
    public decimal TotalClosingDebit => Rows.Sum(r => r.ClosingDebit);
    public decimal TotalClosingCredit => Rows.Sum(r => r.ClosingCredit);
}
