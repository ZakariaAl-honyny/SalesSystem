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

public partial class frmSalesByProductReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "المبيعات حسب المنتج";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmSalesByProductReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;

        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);

        this.Load += async (s, e) => await LoadReportAsync();
        // G9-F3 (R5c) — الصفوف هي (صنف × وحدة) ⇒ تسمية العدّاد توضّح ذلك (مثل frmPurchasesByProductReport).
        label1.Text = "عدد الصفوف (صنف × وحدة):";
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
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
                _bindingSource.DataSource = result.Value.ToList();
                UpdateSummary(result.Value.ToList());
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error!); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل المبيعات حسب المنتج"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<SalesByProductDto> list)
    {
        // العدّاد في تسميته label1 «عدد الصفوف (صنف × وحدة):» — كان يبقى على «0» من المصمّم فيكذب على الشاشة.
        lblRecordsCount.Text = clsFormat.Number(list.Count);

        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var total = list.Sum(x => x.TotalAmount);
        var profit = list.Sum(x => x.TotalProfit);
        // G9-F3 (R5c) — التجميع بالصنف + الوحدة ⇒ العدّ = أصناف مميزة (ProductId) لا عدد الصفوف (مثل frmPurchasesByProductReport).
        var distinctProducts = list.Select(x => x.ProductId).Distinct().Count();
        // RULE-N179 — كل عدد ومبلغ من البيت الواحد clsFormat
        lblSummary.Text = $"عدد المنتجات: {clsFormat.Number(distinctProducts)} | الإجمالي: {clsFormat.Money(total)} | الربح: {clsFormat.Money(profit)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // RULE-N254 (§2.51 · TASK-079): مفتاح الصنف يُعرض عبر البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف");
        SetHeader("ProductName", "اسم المنتج"); SetHeader("Quantity", "الكمية");
        // G9-F3 (R5c) — عمود «الوحدة» من عقد التقرير (UnitName) + «رقم الوحدة» (ProductUnitId) بعنوان عربي.
        SetHeader("UnitName", "الوحدة"); SetHeader("ProductUnitId", "رقم الوحدة");
        SetHeader("TotalAmount", "إجمالي المبيعات");
        SetHeader("TotalCost", "التكلفة"); SetHeader("TotalProfit", "الربح"); SetHeader("ProfitMargin", "نسبة الربح %");

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "Quantity");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "TotalAmount", "TotalCost", "TotalProfit");
        // ProfitMargin نسبة على مقياس 0..100 (الربح ÷ المبيعات × 100) — «Ratio» لا «Money» ولا «Percent»
        // لأن نمط النسبة في clsFormat هو "P" و.NET تضربه بـ100 مرة ثانية.
        GridFormatHelper.ApplyColumn(dgvReport, "ProfitMargin", GridFormatKind.Ratio);

        // ترتيب الأعمدة ثابت بعد كل ربط (AutoGenerateColumns = true يعيد توليد الأعمدة مع كل إسناد مصدر)
        // — بنفس ترتيب frmPurchasesByProductReport.
        SetColumnOrder("ProductId", 0);
        SetColumnOrder("ProductName", 1);
        SetColumnOrder("Quantity", 2);
        SetColumnOrder("UnitName", 3);
        SetColumnOrder("ProductUnitId", 4);
        SetColumnOrder("TotalAmount", 5);
        SetColumnOrder("TotalCost", 6);
        SetColumnOrder("TotalProfit", 7);
        SetColumnOrder("ProfitMargin", 8);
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
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"مبيعات_حسب_المنتج_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "المبيعات حسب المنتج", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير المبيعات حسب المنتج"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
