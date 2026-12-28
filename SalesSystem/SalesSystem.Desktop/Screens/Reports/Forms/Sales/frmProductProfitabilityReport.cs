using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmProductProfitabilityReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "أرباح الأصناف";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmProductProfitabilityReport(IServiceProvider serviceProvider)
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

    private async void frmProductProfitabilityReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل أرباح الأصناف");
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
            var result = await _serviceProvider.GetRequiredService<ISalesReportDesktopService>().GetSalesByProductAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));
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
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل أرباح الأصناف"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally {
            ShowLoading(false);
        }
    }

    private void UpdateSummary(List<SalesByProductDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var sales = list.Sum(x => x.TotalAmount);
        var profit = list.Sum(x => x.TotalProfit);
        // RULE-N179 — كل مبلغ من البيت الواحد clsFormat
        lblSummary.Text = $"إجمالي المبيعات: {clsFormat.Money(sales)} | صافي الربح: {clsFormat.Money(profit)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // RULE-N254 (§2.51 · TASK-079): مفتاح الصنف يُعرض عبر البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف");

        SetHeader("ProductName", "المنتج"); SetHeader("Quantity", "الكمية");
        // G6-F6 / G5-F9b (D-1) — التجميع بالصنف + الوحدة: «الوحدة» من عقد التقرير (UnitName) + «رقم الوحدة» (ProductUnitId) للربط.
        SetHeader("UnitName", "الوحدة"); SetHeader("ProductUnitId", "رقم الوحدة");
        SetHeader("TotalAmount", "المبيعات");
        SetHeader("TotalCost", "التكلفة"); SetHeader("TotalProfit", "الربح"); SetHeader("ProfitMargin", "نسبة الربح");

        // ترتيب الأعمدة ثابت بعد كل ربط (AutoGenerateColumns = true يعيد توليد الأعمدة مع كل إسناد مصدر؛ 0 = أول اليمين في RTL).
        var order = new[] { "ProductId", "ProductName", "Quantity", "UnitName", "ProductUnitId", "TotalAmount", "TotalCost", "TotalProfit", "ProfitMargin" };
        for (int i = 0; i < order.Length; i++)
        {
            if (dgvReport.Columns.Contains(order[i])) dgvReport.Columns[order[i]].DisplayIndex = i;
        }

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "Quantity");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "TotalAmount", "TotalCost", "TotalProfit");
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
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"أرباح_الأصناف_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "أرباح الأصناف", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير أرباح الأصناف"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
            Log.Error(ex, "خطأ في تحديث أرباح الأصناف");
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
            Log.Error(ex, "خطأ في تصدير أرباح الأصناف");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

