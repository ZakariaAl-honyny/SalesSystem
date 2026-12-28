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

public partial class frmSalesReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "تقرير المبيعات";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    public frmSalesReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;

        // القيم الابتدائية للفترة كانت تُضبط في تهيئة التبويب — تبقى كما هي.
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);

        this.Load += async (s, e) =>
        {
            try
            {
                await LoadReportAsync();
            }
            catch (Exception ex)
            {
                // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
                Log.Error(ex, "خطأ في تحميل تقرير المبيعات");
            }
        };

        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحديث تقرير المبيعات");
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
            Log.Error(ex, "خطأ في تصدير تقرير المبيعات");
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
            // نهاية اليوم شاملة: ReportRepository.GetSalesReportAsync يطبّع الحد الأعلى حصرياً عبر EndOfDayExclusive(to) = to.Date.AddDays(1) ويقارن InvoiceDate < الحد (حد آمن عند DateTime.MaxValue)، فقيمة EndOfDay تطابقه ولا تُسقط اليوم الأخير.
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetSalesAsync(dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));

            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل تقرير المبيعات");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            ShowLoading(false);
        }
    }

    private void UpdateSummary(List<SalesReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);

        if (list.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            return;
        }

        var totalSales = list.Sum(x => x.TotalAmount);
        var totalPaid = list.Sum(x => x.PaidAmount);
        var totalDue = list.Sum(x => x.DueAmount);

        lblSummary.Text = $"عدد الفواتير: {clsFormat.Number(list.Count)} | إجمالي المبيعات: {clsFormat.Money(totalSales)} | المدفوع: {clsFormat.Money(totalPaid)} | المتبقي: {clsFormat.Money(totalDue)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // الأعمدة التقنية المحسوبة وحدها تبقى مخفية في التقرير المالي (SubTotal · DiscountAmount).
        // RULE-N254 (§2.51 · TASK-079): مفتاح قاعدة البيانات يُعرض عبر البيت الواحد (RULE-N169).
        var hides = new[] { "SubTotal", "DiscountAmount" };
        foreach (var h in hides)
        {
            if (dgvReport.Columns.Contains(h)) dgvReport.Columns[h].Visible = false;
        }

        ReportUiStandardizer.ShowKeyColumn(dgvReport, "Id", "الرقم");
        // G6-F6 (RULE-N254): «رقم العميل» = CustomerId عمود مفتاح حقيقي يُعرض بجانب «العميل» — نظير «رقم المورد» في frmPurchasesReport (D-5).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "CustomerId", "رقم العميل");
        SetHeader("InvoiceNo", "رقم الفاتورة");
        SetHeader("InvoiceDate", "التاريخ");
        SetHeader("CustomerName", "العميل");
        SetHeader("TotalAmount", "الإجمالي");
        SetHeader("PaidAmount", "المدفوع");
        SetHeader("DueAmount", "المتبقي");

        // G6-F6 / D-5 — ترتيب ثابت للأعمدة الظاهرة بعد كل ربط (0 = أول اليمين في RTL).
        var order = new[] { "Id", "InvoiceNo", "CustomerId", "InvoiceDate", "CustomerName", "TotalAmount", "PaidAmount", "DueAmount" };
        for (int i = 0; i < order.Length; i++)
        {
            if (dgvReport.Columns.Contains(order[i])) dgvReport.Columns[order[i]].DisplayIndex = i;
        }

        foreach (var col in new[] { "TotalAmount", "PaidAmount", "DueAmount" })
        {
            if (dgvReport.Columns.Contains(col))
            {
                GridFormatHelper.ApplyColumn(dgvReport, col, GridFormatKind.Money);
                dgvReport.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        if (dgvReport.Columns.Contains("InvoiceDate"))
            GridFormatHelper.ApplyColumn(dgvReport, "InvoiceDate", GridFormatKind.DateShort);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (_bindingSource.DataSource is not List<SalesReportDto> data || data.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"تقرير_المبيعات_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "تقرير المبيعات", dialog.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تصدير تقرير المبيعات إلى Excel");
            clsDialogs.Error("حدث خطأ أثناء التصدير. تم تسجيل التفاصيل للدعم الفني.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
