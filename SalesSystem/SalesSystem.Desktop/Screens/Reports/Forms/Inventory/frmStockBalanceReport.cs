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

public partial class frmStockBalanceReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "رصيد المخزون";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmStockBalanceReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
        ReportNavigationHelper.Attach(this, _serviceProvider);
    }

    private void frmStockBalanceReport_Load(object sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        try
        {
            ShowLoading(true);
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetStockBalanceAsync(null, default);
            if (result.IsSuccess && result.Value != null)
            {
                _bindingSource.DataSource = result.Value.ToList();
                UpdateSummary(result.Value.ToList());
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error!); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل رصيد المخزون"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<StockBalanceReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var value = list.Sum(x => x.TotalValue);
        lblSummary.Text = $"عدد الأصناف: {clsFormat.Number(list.Count)} | القيمة الإجمالية: {clsFormat.Money(value)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // عمود منطقي (IsLowStock) لا يُعرض: حالته تُقرأ من «حالة الرصيد» (RULE-N28).
        var hides = new[] { "IsLowStock" };
        foreach (var h in hides)
        {
            if (dgvReport.Columns.Contains(h)) dgvReport.Columns[h].Visible = false;
        }

        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المخزن» مفتاحا قاعدة البيانات: أول عمودين من اليمين ولا يُخفيان.
        int displayIndex = 0;
        if (dgvReport.Columns.Contains("ProductId"))
        {
            var colProductId = dgvReport.Columns["ProductId"];
            colProductId.Visible = true;
            colProductId.DisplayIndex = displayIndex++;
            colProductId.MinimumWidth = 60;
            colProductId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (dgvReport.Columns.Contains("WarehouseId"))
        {
            var colWarehouseId = dgvReport.Columns["WarehouseId"];
            colWarehouseId.Visible = true;
            colWarehouseId.DisplayIndex = displayIndex;
            colWarehouseId.MinimumWidth = 60;
            colWarehouseId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        SetHeader("ProductId", "رقم الصنف");
        SetHeader("WarehouseId", "رقم المخزن");
        SetHeader("ProductName", "المنتج"); SetHeader("CategoryName", "التصنيف"); SetHeader("WarehouseName", "المستودع");
        SetHeader("CurrentStock", "الكمية"); SetHeader("ReorderLevel", "حد إعادة الطلب"); SetHeader("Cost", "التكلفة"); SetHeader("TotalValue", "القيمة");
        SetHeader("BalanceStatus", "حالة الرصيد");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "CurrentStock", "ReorderLevel");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "Cost", "TotalValue");
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"رصيد_المخزون_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "رصيد المخزون", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير رصيد المخزون"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
