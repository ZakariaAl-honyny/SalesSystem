using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmProfitByCustomerReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;

    // TASK-092 — العقد الجديد IProfitByCustomerReportDesktopService (Stage A محاكاة):
    // لكل عميل: إجمالي المبيعات · التكلفة · الربح · هامش الربح — بلا اختراع ربح محلي.
    public string GetReportName() => "الربح حسب العميل";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmProfitByCustomerReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private void frmProfitByCustomerReport_Load(object sender, EventArgs e)
    {
        _ = LoadReportAsync();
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
            var result = await _serviceProvider.GetRequiredService<IProfitByCustomerReportDesktopService>().GetProfitByCustomerAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));
            if (result.IsSuccess && result.Value != null)
            {
                _bindingSource.DataSource = result.Value.ToList();
                UpdateSummary(result.Value.ToList());
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error!); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل الربح حسب العميل"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally
        {
            ShowLoading(false);
        }
    }

    private void UpdateSummary(List<ProfitByCustomerDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }

        var sales = list.Sum(x => x.TotalSales);
        var cost = list.Sum(x => x.TotalCost);
        var profit = list.Sum(x => x.TotalProfit);
        // RULE-N179 — كل مبلغ من البيت الواحد clsFormat
        lblSummary.Text = $"إجمالي المبيعات: {clsFormat.Money(sales)} | التكلفة: {clsFormat.Money(cost)} | الربح: {clsFormat.Money(profit)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // RULE-N254 (§2.51 · TASK-079): مفتاح العميل يُعرض عبر البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "CustomerId", "رقم العميل");

        SetHeader("CustomerName", "اسم العميل"); SetHeader("InvoiceCount", "عدد الفواتير");
        SetHeader("TotalSales", "إجمالي المبيعات"); SetHeader("TotalCost", "التكلفة");
        SetHeader("TotalProfit", "الربح"); SetHeader("ProfitMargin", "هامش الربح %");
        GridFormatHelper.ApplyColumn(dgvReport, "InvoiceCount", GridFormatKind.Number);
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "TotalSales", "TotalCost", "TotalProfit");
        // ProfitMargin نسبة على مقياس 0..100 (الربح ÷ المبيعات × 100) — «Ratio» لا «Money» ولا «Percent»
        // لأن نمط النسبة في clsFormat هو "P" و.NET تضربه بـ100 مرة ثانية.
        GridFormatHelper.ApplyColumn(dgvReport, "ProfitMargin", GridFormatKind.Ratio);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"ربح_حسب_العميل_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "الربح حسب العميل", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير الربح حسب العميل"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        _ = ExportToExcelAsync();
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

