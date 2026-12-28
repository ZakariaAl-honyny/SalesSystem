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

public partial class frmDailySalesReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "المبيعات اليومية";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmDailySalesReport(IServiceProvider serviceProvider)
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

    private async void frmDailySalesReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل المبيعات اليومية");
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
            // نهاية اليوم شاملة: SalesReportService.GetDailySalesSummaryAsync يطبّع الحد الأعلى عبر ReportDateRange.EndExclusive(to) = to.Date.AddDays(1) ويقارن InvoiceDate < الحد، فقيمة EndOfDay تطابقه ولا تُسقط اليوم الأخير.
            var result = await _serviceProvider.GetRequiredService<ISalesReportDesktopService>().GetDailySalesSummaryAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));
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
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل المبيعات اليومية"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<DailySalesSummaryDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var total = list.Sum(x => x.TotalAmount);
        var net = list.Sum(x => x.NetAmount);
        // RULE-N179 — كل عدد ومبلغ من البيت الواحد clsFormat
        lblSummary.Text = $"عدد الأيام: {clsFormat.Number(list.Count)} | الإجمالي: {clsFormat.Money(total)} | الصافي: {clsFormat.Money(net)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        SetHeader("Date", "التاريخ"); SetHeader("InvoiceCount", "عدد الفواتير"); SetHeader("TotalAmount", "الإجمالي");
        SetHeader("DiscountAmount", "الخصم"); SetHeader("NetAmount", "الصافي");

        // G6-F6 — ترتيب ثابت للأعمدة الظاهرة بعد كل ربط (AutoGenerateColumns = true يعيد توليد الأعمدة مع كل إسناد مصدر؛ 0 = أول اليمين في RTL).
        var order = new[] { "Date", "InvoiceCount", "TotalAmount", "DiscountAmount", "NetAmount" };
        for (int i = 0; i < order.Length; i++)
        {
            if (dgvReport.Columns.Contains(order[i])) dgvReport.Columns[order[i]].DisplayIndex = i;
        }

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "TotalAmount", "DiscountAmount", "NetAmount");
        // التاريخ بصيغة النظام الحيّة (يوم/شهر/سنة) بدل عرض DateTime الخام مع وقت اليوم.
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"مبيعات_يومية_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "المبيعات اليومية", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير المبيعات اليومية"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
            Log.Error(ex, "خطأ في تحديث المبيعات اليومية");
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
            Log.Error(ex, "خطأ في تصدير المبيعات اليومية");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

