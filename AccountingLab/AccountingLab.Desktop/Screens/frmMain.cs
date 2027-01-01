using AccountingLab.Desktop.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace AccountingLab.Desktop.Screens;

public partial class frmMain : Form
{
    private readonly IServiceProvider _serviceProvider;

    public frmMain(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        InitializeComponent();
        UiHelper.ApplyForm(this);
        UiHelper.StylePrimaryButton(btnAccounts);
        UiHelper.StylePrimaryButton(btnEntries);
        UiHelper.StylePrimaryButton(btnTrial);
        UiHelper.StylePrimaryButton(btnGeneralLedger);

        // الشاشة الرئيسية فيها أزرار كبيرة، فنجعل خطها أكبر من خط الأزرار العادية.
        var mainButtonFont = new Font("Tahoma", 12F, FontStyle.Bold);
        btnAccounts.Font = mainButtonFont;
        btnEntries.Font = mainButtonFont;
        btnTrial.Font = mainButtonFont;
        btnGeneralLedger.Font = mainButtonFont;
    }

    private void btnAccounts_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _serviceProvider.GetRequiredService<frmAccounts>();
            form.ShowDialog(this);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر فتح شاشة شجرة الحسابات", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnEntries_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _serviceProvider.GetRequiredService<frmJournalEntries>();
            form.ShowDialog(this);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر فتح شاشة القيود اليومية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTrial_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _serviceProvider.GetRequiredService<frmTrialBalance>();
            form.ShowDialog(this);
        }
        catch (Exception)
        {
            MessageBox.Show("تعذر فتح شاشة ميزان المراجعة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGeneralLedger_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = _serviceProvider.GetRequiredService<frmGeneralLedger>();
            form.ShowDialog(this);
        }
        catch (Exception)
        {
            MessageBox.Show(this, "تعذر فتح شاشة دفتر الأستاذ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
