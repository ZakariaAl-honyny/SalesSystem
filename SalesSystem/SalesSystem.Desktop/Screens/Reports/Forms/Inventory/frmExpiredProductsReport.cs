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

public partial class frmExpiredProductsReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "المنتجات منتهية الصلاحية";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmExpiredProductsReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmExpiredProductsReport_Load(object sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        // RULE-N229/المعيار: «خلال عدد أيام» — 0 = المنتهي حتى اليوم، 30 = ما ينتهي خلال 30 يوماً.
        var rawDays = txtThresholdDays.Text?.Trim();
        if (string.IsNullOrEmpty(rawDays)) rawDays = "0";
        if (!int.TryParse(rawDays, out int thresholdDays) || thresholdDays < 0)
        {
            clsDialogs.Warning("يرجى إدخال عدد أيام صحيح (0 أو أكثر)");
            return;
        }

        try
        {
            ShowLoading(true);
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetExpiredProductsAsync(thresholdDays, default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error!); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل المنتجات منتهية الصلاحية"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<ExpiredProductDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var totalStock = list.Sum(x => x.CurrentStock);
        lblSummary.Text = $"عدد المنتجات منتهية الصلاحية: {clsFormat.Number(list.Count)} | إجمالي الكمية: {clsFormat.Quantity(totalStock)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        SetHeader("ProductName", "المنتج"); SetHeader("CategoryName", "التصنيف"); SetHeader("WarehouseName", "المستودع");
        SetHeader("CurrentStock", "الكمية"); SetHeader("ExpirationDate", "تاريخ الانتهاء"); SetHeader("DaysExpired", "الأيام المنتهية");
        // RULE-N254: «رقم الصنف» = ProductId من قاعدة البيانات يُعرض أولاً (ReadOnly · توسيط · عرض أدنى).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "CurrentStock");
        GridFormatHelper.ApplyColumn(dgvReport, "ExpirationDate", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"منتجات_منتهية_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "المنتجات منتهية الصلاحية", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير المنتجات منتهية الصلاحية"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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

