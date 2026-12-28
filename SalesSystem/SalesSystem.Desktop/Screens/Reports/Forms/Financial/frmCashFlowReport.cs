using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Controls.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmCashFlowReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "تقرير التدفقات النقدية";

    // صف مكتوب للشبكة — بدل الأنواع المجهولة داخل List<object> التي لا يولّد معها DataGridView أعمدة.
    private sealed record CashFlowRow(string Category, decimal Amount);

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    private IReadOnlyList<CashBoxDto> _cashBoxes = new List<CashBoxDto>();

    // يمنع إعادة التحميل أثناء تعبئة قائمة الصناديق (SelectedIndexChanged الناتج عن التعبئة).
    private bool _suppressCashBoxReload;

    public frmCashFlowReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        // النطاق الافتراضي المعتمد: آخر شهر حتى اليوم (نمط بقية التقارير).
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;

        // RULE-N59 — تصفية الصندوق فورية: اختيار الصندوق يعيد تحميل التقرير.
        cmbCashBox.SelectedIndexChanged += cmbCashBox_SelectedIndexChanged;

        this.Load += frm_Load;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frm_Load(object? sender, EventArgs e)
    {
        try
        {
            await LoadCashBoxesAsync();
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل تقرير التدفقات النقدية");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير.");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        _ = ExportToExcelAsync();
    }

    private async Task LoadCashBoxesAsync()
    {
        try
        {
            var cbResult = await _serviceProvider.GetRequiredService<ICashBoxDesktopService>().GetAllAsync(true);
            if (cbResult.IsSuccess)
            {
                _cashBoxes = cbResult.Value ?? Array.Empty<CashBoxDto>();
                _suppressCashBoxReload = true;
                try
                {
                    cmbCashBox.Items.Clear();
                    cmbCashBox.Items.Add(new ComboBoxItem { Text = "جميع الصناديق", Value = null });
                    foreach (var cb in _cashBoxes)
                    {
                        cmbCashBox.Items.Add(new ComboBoxItem { Text = $"{cb.Name} ({cb.Id})", Value = cb.Id });
                    }
                    cmbCashBox.SelectedIndex = 0;
                }
                finally
                {
                    _suppressCashBoxReload = false;
                }
            }
            else
            {
                clsDialogs.Error(cbResult.Error ?? "حدث خطأ في تحميل قائمة الصناديق");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل قائمة الصناديق");
            clsDialogs.Error("حدث خطأ أثناء تحميل قائمة الصناديق.");
        }
    }

    private void cmbCashBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressCashBoxReload) return;
        _ = LoadReportAsync();   // LoadReportAsync يحمي نفسه بـ try/catch/finally
    }

    private int? GetSelectedCashBoxId()
    {
        if (cmbCashBox.SelectedItem is ComboBoxItem item && item.Value is not null)
        {
            return item.Value switch
            {
                int iid => iid,
                short sid => sid,
                _ => null
            };
        }
        return null;
    }

    private async Task LoadReportAsync()
    {
        // RULE-N169 — حكم نطاق التاريخ من بيته الواحد clsValidation، والرفض بصيغة عربية واحدة.
        if (!clsValidation.IsDateRangeValid(dtpFrom.Value, dtpTo.Value))
        {
            clsDialogs.Warning(clsValidation.DateRangeErrorMessage);
            return;
        }

        try
        {
            ShowLoading(true);
            int? cashBoxId = GetSelectedCashBoxId();
            var result = await _serviceProvider.GetRequiredService<IFinancialReportDesktopService>().GetCashFlowReportAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), cashBoxId, default);
            if (result.IsSuccess && result.Value != null)
            {
                var allItems = new List<CashFlowRow>();
                allItems.Add(new CashFlowRow("الرصيد الافتتاحي", result.Value.OpeningBalance));
                foreach (var item in result.Value.IncomeItems)
                    allItems.Add(new CashFlowRow($"دخل: {item.Category}", item.Amount));
                foreach (var item in result.Value.ExpenseItems)
                    allItems.Add(new CashFlowRow($"مصروف: {item.Category}", -item.Amount));
                allItems.Add(new CashFlowRow("صافي التدفق", result.Value.NetCashFlow));
                allItems.Add(new CashFlowRow("الرصيد الختامي", result.Value.ClosingBalance));
                _bindingSource.DataSource = allItems;
                UpdateSummary(result.Value, allItems.Count);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error ?? "تعذر تحميل تقرير التدفقات النقدية"); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل تقرير التدفقات النقدية"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(CashFlowReportDto report, int recordCount)
    {
        // RULE-N61 — عدّاد السطور يُحدَّث فعلاً بدل بقاء «0»؛ والمجاميع من الـDTO المحسوبة في المصدر.
        lblRecordsCount.Text = clsFormat.Number(recordCount);
        lblSummary.Text = $"الإيرادات: {clsFormat.Money(report.TotalIncome)} | المصروفات: {clsFormat.Money(report.TotalExpense)} | صافي: {clsFormat.Money(report.NetCashFlow)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        SetHeader("Category", "التصنيف"); SetHeader("Amount", "المبلغ");
        GridFormatHelper.ApplyColumn(dgvReport, "Amount", GridFormatKind.Money);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"تدفقات_نقدية_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "تقرير التدفقات النقدية", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير تقرير التدفقات النقدية"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}

