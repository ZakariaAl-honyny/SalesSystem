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

public partial class frmWarehouseMovementReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "حركات المستودع";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmWarehouseMovementReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
        ReportNavigationHelper.Attach(this, _serviceProvider);
    }

    private async void frmWarehouseMovementReport_Load(object sender, EventArgs e)
    {
        await LoadReportAsync();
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
            // نهاية اليوم شاملة: ReportRepository.GetWarehouseMovementsAsync يطبّع الحد الأعلى حصرياً عبر EndOfDayExclusive(to) = to.Date.AddDays(1) ويقارن CreatedAt < الحد، فقيمة EndOfDay تطابقه ولا تُسقط حركات اليوم الأخير.
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetWarehouseMovementsAsync(null, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error!); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل حركات المستودع"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<WarehouseMovementReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var totalChange = list.Sum(x => x.QuantityChange);
        lblSummary.Text = $"عدد الحركات: {clsFormat.Number(list.Count)} | إجمالي التغيير: {clsFormat.Quantity(totalChange)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        SetHeader("Date", "التاريخ"); SetHeader("ProductName", "المنتج"); SetHeader("WarehouseName", "المستودع");
        SetHeader("MovementType", "نوع الحركة"); SetHeader("QuantityChange", "التغيير");
        SetHeader("QuantityBefore", "قبل"); SetHeader("QuantityAfter", "بعد"); SetHeader("ReferenceType", "المرجع");
        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المرجع» مفتاحا قاعدة البيانات: أول عمودين من اليمين ولا يُخفيان.
        int displayIndex = 0;
        if (dgvReport.Columns.Contains("ProductId"))
        {
            var colProductId = dgvReport.Columns["ProductId"];
            colProductId.Visible = true;
            colProductId.DisplayIndex = displayIndex++;
            colProductId.MinimumWidth = 60;
            colProductId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (dgvReport.Columns.Contains("ReferenceId"))
        {
            var colReferenceId = dgvReport.Columns["ReferenceId"];
            colReferenceId.Visible = true;
            colReferenceId.DisplayIndex = displayIndex;
            colReferenceId.MinimumWidth = 60;
            colReferenceId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        SetHeader("ProductId", "رقم الصنف");
        SetHeader("ReferenceId", "رقم المرجع");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "QuantityChange", "QuantityBefore", "QuantityAfter");
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"حركات_المستودع_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "حركات المستودع", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير حركات المستودع"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
