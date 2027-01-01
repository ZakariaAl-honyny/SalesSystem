using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Desktop.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace AccountingLab.Desktop.Screens;

/// <summary>
/// شاشة ميزان المراجعة: أرصدة افتتاحية وحركة الفترة وأرصدة ختامية لكل حساب (من القيود المرحّلة فقط).
/// </summary>
public partial class frmTrialBalance : Form
{
    private static readonly Color BalancedColor = Color.FromArgb(14, 110, 90);
    private static readonly Color UnbalancedColor = Color.FromArgb(192, 0, 0);
    private static readonly Color NeutralColor = Color.FromArgb(60, 60, 60);

    private readonly IServiceProvider _serviceProvider;

    private bool _suppressFilter;

    private ITrialBalanceService TrialBalanceService => _serviceProvider.GetRequiredService<ITrialBalanceService>();

    public frmTrialBalance(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private async void frmTrialBalance_Load(object? sender, EventArgs e)
    {
        UiHelper.ApplyForm(this);
        UiHelper.StyleGrid(dgvTrial);
        UiHelper.StylePrimaryButton(btnShow);

        _suppressFilter = true;
        try
        {
            var today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;
        }
        finally
        {
            _suppressFilter = false;
        }

        await LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await TrialBalanceService.GetAsync(dtpFrom.Value.Date, dtpTo.Value.Date);

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر تحميل ميزان المراجعة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplyReport(result.Value);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل ميزان المراجعة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ApplyReport(TrialBalanceReportDto report)
    {
        dgvTrial.Rows.Clear();

        foreach (var row in report.Rows)
        {
            dgvTrial.Rows.Add(
                row.AccountCode,
                row.AccountName,
                FormatAmount(row.OpeningDebit),
                FormatAmount(row.OpeningCredit),
                FormatAmount(row.PeriodDebit),
                FormatAmount(row.PeriodCredit),
                FormatAmount(row.ClosingDebit),
                FormatAmount(row.ClosingCredit));
        }

        dgvTrial.ClearSelection();

        if (report.Rows.Count == 0)
        {
            lblTotals.Text = "لا توجد حركات في هذه الفترة";
            lblBalanced.Text = "—";
            lblBalanced.ForeColor = NeutralColor;
            return;
        }

        lblTotals.Text =
            $"الإجمالي — افتتاحي: مدين {FormatAmount(report.TotalOpeningDebit)} / دائن {FormatAmount(report.TotalOpeningCredit)}" +
            $" · حركة: مدين {FormatAmount(report.TotalPeriodDebit)} / دائن {FormatAmount(report.TotalPeriodCredit)}" +
            $" · ختامي: مدين {FormatAmount(report.TotalClosingDebit)} / دائن {FormatAmount(report.TotalClosingCredit)}";

        if (report.TotalClosingDebit == report.TotalClosingCredit)
        {
            lblBalanced.Text = "متوازن ✓";
            lblBalanced.ForeColor = BalancedColor;
        }
        else
        {
            lblBalanced.Text = "غير متوازن ✗";
            lblBalanced.ForeColor = UnbalancedColor;
        }
    }

    private async void btnShow_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private async void dtpFrom_ValueChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadReportAsync();
    }

    private async void dtpTo_ValueChanged(object? sender, EventArgs e)
    {
        if (_suppressFilter)
            return;

        await LoadReportAsync();
    }

    private static string FormatAmount(decimal value) => value.ToString("N2", CultureInfo.InvariantCulture);
}
