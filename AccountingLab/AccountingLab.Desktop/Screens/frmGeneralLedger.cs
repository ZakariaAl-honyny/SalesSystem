using AccountingLab.Business.DTOs;
using AccountingLab.Business.Interfaces;
using AccountingLab.Desktop.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace AccountingLab.Desktop.Screens;

/// <summary>
/// شاشة دفتر الأستاذ — كشف حساب لحساب فرعي نشط خلال فترة (من القيود المرحّلة فقط).
/// </summary>
public partial class frmGeneralLedger : Form
{
    private readonly IServiceProvider _serviceProvider;

    private IGeneralLedgerService GeneralLedgerService => _serviceProvider.GetRequiredService<IGeneralLedgerService>();
    private IAccountService AccountService => _serviceProvider.GetRequiredService<IAccountService>();

    public frmGeneralLedger(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
    }

    private async void frmGeneralLedger_Load(object? sender, EventArgs e)
    {
        UiHelper.ApplyForm(this);
        UiHelper.StyleGrid(dgvStatement);
        UiHelper.StylePrimaryButton(btnShow);

        try
        {
            var today = DateTime.Today;
            dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
            dtpTo.Value = today;

            await LoadAccountsAsync();

            if (cboAccount.Items.Count > 0)
                await LoadStatementAsync();
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل شاشة دفتر الأستاذ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadAccountsAsync()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await AccountService.GetAllAsync();
            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر تحميل الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var accounts = result.Value
                .Where(a => a.IsLeaf && a.IsActive)
                .OrderBy(a => a.AccountCode, StringComparer.Ordinal)
                .ToList();

            if (accounts.Count == 0)
            {
                cboAccount.DataSource = null;
                btnShow.Enabled = false;
                lblAccountInfo.Text = "الحساب: —";
                lblMessage.Text = "لا توجد حسابات فرعية نشطة لعرض كشف حسابها";
                return;
            }

            cboAccount.DisplayMember = nameof(AccountDto.DisplayName);
            cboAccount.ValueMember = nameof(AccountDto.Id);
            cboAccount.DataSource = accounts;
            cboAccount.SelectedIndex = 0;
            btnShow.Enabled = true;
            lblMessage.Text = string.Empty;
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task LoadStatementAsync()
    {
        if (cboAccount.SelectedItem is not AccountDto account)
            return;

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await GeneralLedgerService.GetAccountStatementAsync(account.Id, dtpFrom.Value.Date, dtpTo.Value.Date);

            if (!result.IsSuccess || result.Value == null)
            {
                MessageBox.Show(this, result.Error ?? "تعذر تحميل كشف الحساب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplyStatement(result.Value);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر تحميل كشف الحساب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void ApplyStatement(AccountStatementReportDto report)
    {
        dgvStatement.Rows.Clear();

        foreach (var row in report.Rows)
        {
            var description = string.IsNullOrWhiteSpace(row.LineDescription)
                ? row.Description
                : string.IsNullOrWhiteSpace(row.Description)
                    ? row.LineDescription
                    : $"{row.Description} — {row.LineDescription}";

            dgvStatement.Rows.Add(
                row.EntryDate.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture),
                row.EntryNumber,
                description,
                UiHelper.FormatAmount(row.Debit),
                UiHelper.FormatAmount(row.Credit),
                UiHelper.FormatAmount(row.RunningDebit),
                UiHelper.FormatAmount(row.RunningCredit));
        }

        dgvStatement.ClearSelection();

        lblAccountInfo.Text = $"الحساب: {report.AccountCode} - {report.AccountName}";
        lblOpening.Text = $"رصيد افتتاحي: مدين {UiHelper.FormatAmount(report.OpeningDebit)} / دائن {UiHelper.FormatAmount(report.OpeningCredit)}";
        lblPeriod.Text = $"حركة الفترة: مدين {UiHelper.FormatAmount(report.PeriodDebit)} / دائن {UiHelper.FormatAmount(report.PeriodCredit)}";
        lblClosing.Text = $"رصيد ختامي: مدين {UiHelper.FormatAmount(report.ClosingDebit)} / دائن {UiHelper.FormatAmount(report.ClosingCredit)}";
        lblMessage.Text = report.Rows.Count == 0 ? "لا توجد حركات لهذا الحساب في الفترة" : string.Empty;
    }

    private async void btnShow_Click(object? sender, EventArgs e)
    {
        await LoadStatementAsync();
    }
}
