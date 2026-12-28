using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Controls.Common;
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

    private IReadOnlyList<WarehouseDto> _warehouses = new List<WarehouseDto>();

    // يمنع إعادة التحميل أثناء تعبئة قائمة المستودعات (SelectedIndexChanged الناتج عن التعبئة).
    private bool _suppressWarehouseReload;

    public frmWarehouseMovementReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);

        // RULE-N59 — تصفية المستودع فورية: اختيار المستودع يعيد تحميل التقرير.
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;

        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmWarehouseMovementReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadWarehousesAsync();
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // الدوال الداخلية تلتقط أخطاءها وتعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل تقرير حركات المستودع");
        }
    }

    private async Task LoadWarehousesAsync()
    {
        try
        {
            var whResult = await _serviceProvider.GetRequiredService<IWarehouseDesktopService>().GetAllAsync(true);
            if (whResult.IsSuccess)
            {
                _warehouses = whResult.Value;
                _suppressWarehouseReload = true;
                try
                {
                    cmbWarehouse.Items.Clear();
                    cmbWarehouse.Items.Add(new ComboBoxItem { Text = "جميع المستودعات", Value = null });
                    foreach (var wh in _warehouses)
                    {
                        cmbWarehouse.Items.Add(new ComboBoxItem { Text = $"{wh.Name} ({wh.Id})", Value = wh.Id });
                    }
                    cmbWarehouse.SelectedIndex = 0;
                }
                finally
                {
                    _suppressWarehouseReload = false;
                }
            }
            else
            {
                clsDialogs.Error(whResult.Error ?? "حدث خطأ في تحميل قائمة المستودعات");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل قائمة المستودعات");
            clsDialogs.Error("حدث خطأ أثناء تحميل قائمة المستودعات.");
        }
    }

    private async void cmbWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressWarehouseReload) return;
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير حركات المستودع بعد تغيير المستودع");
        }
    }

    private int? GetSelectedWarehouseId()
    {
        if (cmbWarehouse.SelectedItem is ComboBoxItem item && item.Value is not null)
        {
            // WarehouseDto.Id نوعه short (يُعبَّأ boxed short) — و«as int?» كان يعيد null دائماً فيُتجاهل الفلتر.
            return item.Value switch
            {
                short sid => sid,
                int iid => iid,
                _ => null
            };
        }
        return null;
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
            int? warehouseId = GetSelectedWarehouseId();
            // نهاية اليوم شاملة: ReportRepository.GetWarehouseMovementsAsync يطبّع الحد الأعلى حصرياً عبر EndOfDayExclusive(to) = to.Date.AddDays(1) ويقارن CreatedAt < الحد، فقيمة EndOfDay تطابقه ولا تُسقط حركات اليوم الأخير.
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetWarehouseMovementsAsync(warehouseId, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير."); }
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
        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المرجع» مفتاحا قاعدة البيانات: أول عمودين من اليمين — من البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف", 0);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ReferenceId", "رقم المرجع", 1);

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "QuantityChange", "QuantityBefore", "QuantityAfter");
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"حركات_المستودع_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "حركات المستودع", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير حركات المستودع"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
            Log.Error(ex, "خطأ في تحديث تقرير حركات المستودع");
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
            Log.Error(ex, "خطأ في تصدير تقرير حركات المستودع");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}
