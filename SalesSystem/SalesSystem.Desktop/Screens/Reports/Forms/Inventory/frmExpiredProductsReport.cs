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
        // عرض «الأيام» نصاً مفهوماً: «منتهي منذ N يوم» / «ينتهي خلال N يوم».
        dgvReport.CellFormatting += dgvReport_CellFormatting;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmExpiredProductsReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل تقرير المنتجات منتهية الصلاحية");
        }
    }

    private void dgvReport_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (e.ColumnIndex >= dgvReport.Columns.Count) return;
        if (!string.Equals(dgvReport.Columns[e.ColumnIndex].Name, "DaysExpired", StringComparison.Ordinal)) return;
        if (e.Value is not int days) return;

        e.Value = days switch
        {
            > 0 => $"منتهي منذ {clsFormat.Number(days)} يوم",
            < 0 => $"ينتهي خلال {clsFormat.Number(-days)} يوم",
            _ => "ينتهي اليوم"
        };
        e.FormattingApplied = true;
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
            else { clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير."); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل المنتجات منتهية الصلاحية"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<ExpiredProductDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        // قرار المالك 2026-12-28: سطر لكل دفعة منتهية بمستودعها وكمية الدفعة المتبقية.
        var totalStock = list.Sum(x => x.CurrentStock);
        lblSummary.Text = $"عدد الدفعات المنتهية: {clsFormat.Number(list.Count)} | إجمالي الكمية المتبقية: {clsFormat.Quantity(totalStock)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        SetHeader("ProductName", "المنتج"); SetHeader("CategoryName", "التصنيف"); SetHeader("WarehouseName", "المستودع");
        SetHeader("CurrentStock", "الكمية المتبقية (الدفعة)"); SetHeader("ExpirationDate", "تاريخ الانتهاء"); SetHeader("DaysExpired", "الأيام المنتهية / المتبقية");
        // بعد F3 (سطر لكل دفعة منتهية): عرض مفتاحي الدفعة والمستودع إن أعادهما العقد (RULE-N254).
        if (dgvReport.Columns.Contains("BatchId")) SetHeader("BatchId", "رقم الدفعة");
        if (dgvReport.Columns.Contains("WarehouseId")) SetHeader("WarehouseId", "رقم المستودع");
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
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"منتجات_منتهية_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "المنتجات منتهية الصلاحية", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير المنتجات منتهية الصلاحية"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير المنتجات منتهية الصلاحية");
        }
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        try
        {
            await ExportToExcelAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تصدير المنتجات منتهية الصلاحية");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

