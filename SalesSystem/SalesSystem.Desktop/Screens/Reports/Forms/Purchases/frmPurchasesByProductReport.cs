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

public partial class frmPurchasesByProductReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "المشتريات حسب المنتج";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmPurchasesByProductReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        // R5c — العدّاد = عدد الصفوف (صنف × وحدة) بينما الملخص «عدد المنتجات» = أصناف مميزة ⇒ توضيح التسمية.
        label1.Text = "عدد الصفوف (صنف × وحدة):";
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmPurchasesByProductReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "حدث خطأ في تحميل تقرير المشتريات حسب المنتج");
        }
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
            var result = await _serviceProvider.GetRequiredService<IPurchaseReportDesktopService>().GetPurchasesByProductAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();      // قائمة واحدة للشبكة والملخص معاً (RULE-N61)
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير.");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل المشتريات حسب المنتج"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<PurchasesByProductDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var total = list.Sum(x => x.TotalCost);
        // G5-F9b (D-1): التجميع بالصنف + الوحدة ⇒ الصف قد يتكرر للصنف نفسه بوحدات مختلفة،
        // فالعدّ المعروض = أصناف مميزة (ProductId) لا عدد الصفوف (RULE-N61).
        var distinctProducts = list.Select(x => x.ProductId).Distinct().Count();
        lblSummary.Text = $"عدد المنتجات: {clsFormat.Number(distinctProducts)} | التكلفة الإجمالية: {clsFormat.Money(total)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // RULE-N254 (§2.51) — «رقم الصنف» = ProductId من قاعدة البيانات: أول عمود من اليمين — من البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف");

        SetHeader("ProductName", "اسم المنتج"); SetHeader("Quantity", "الكمية");
        // G5-F9b (D-1) — عمود «الوحدة» من عقد التقرير (UnitName) + «رقم الوحدة» (ProductUnitId) بعنوان عربي.
        SetHeader("UnitName", "الوحدة"); SetHeader("ProductUnitId", "رقم الوحدة");
        SetHeader("TotalCost", "التكلفة");
        GridFormatHelper.ApplyColumn(dgvReport, "Quantity", GridFormatKind.Quantity);
        GridFormatHelper.ApplyColumn(dgvReport, "TotalCost", GridFormatKind.Money);

        // ترتيب الأعمدة ثابت بعد كل ربط (AutoGenerateColumns = true يعيد توليد الأعمدة مع كل إسناد مصدر).
        SetColumnOrder("ProductId", 0);
        SetColumnOrder("ProductName", 1);
        SetColumnOrder("Quantity", 2);
        SetColumnOrder("UnitName", 3);
        SetColumnOrder("ProductUnitId", 4);
        SetColumnOrder("TotalCost", 5);
    }

    private void SetColumnOrder(string col, int index)
    {
        if (!dgvReport.Columns.Contains(col) || index < 0 || index >= dgvReport.Columns.Count) return;
        var column = dgvReport.Columns[col];
        if (column.DisplayIndex != index) column.DisplayIndex = index;
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"مشتريات_حسب_المنتج_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "المشتريات حسب المنتج", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير المشتريات حسب المنتج"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحديث المشتريات حسب المنتج");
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
            // ExportToExcelAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تصدير المشتريات حسب المنتج");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

