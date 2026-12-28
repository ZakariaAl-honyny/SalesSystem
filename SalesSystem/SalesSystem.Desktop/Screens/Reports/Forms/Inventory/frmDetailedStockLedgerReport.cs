using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Controls.Common;
using SalesSystem.Desktop.Products.Forms;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmDetailedStockLedgerReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "دفتر الأستاذ التفصيلي للمخزون";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    private ProductDto? _selectedProduct;
    private IReadOnlyList<WarehouseDto> _warehouses = new List<WarehouseDto>();
    private bool _suppressWarehouseReload;

    public frmDetailedStockLedgerReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        _UpdateProductDisplay();
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmDetailedStockLedgerReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadWarehousesAsync();
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // الدوال الداخلية تلتقط أخطاءها وتعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل دفتر الأستاذ التفصيلي للمخزون");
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
            Log.Error(ex, "خطأ في تحديث دفتر الأستاذ التفصيلي بعد تغيير المستودع");
        }
    }

    private int? GetSelectedWarehouseId()
    {
        if (cmbWarehouse.SelectedItem is ComboBoxItem item && item.Value is not null)
        {
            return item.Value switch
            {
                short sid => sid,
                int iid => iid,
                _ => null
            };
        }
        return null;
    }

    private void btnPickProduct_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();
            dialog.ShowWarehouseWarning = false;
            dialog.ConfirmZeroStock = false;

            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            ProductDto? picked = null;
            dialog.DataBack += (_, d) => picked = d.Product;

            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not ProductDto product)
                return;

            _selectedProduct = product;
            _UpdateProductDisplay();

            _ = LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة الأصناف في دفتر الأستاذ التفصيلي للمخزون");
            clsDialogs.Error("تعذر فتح قائمة الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    private async void btnShowAllProducts_Click(object? sender, EventArgs e)
    {
        _selectedProduct = null;
        _UpdateProductDisplay();
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث دفتر الأستاذ التفصيلي بعد عرض جميع الأصناف");
        }
    }

    private void _UpdateProductDisplay()
    {
        lblSelectedProduct.Text = _selectedProduct is null
            ? "جميع الأصناف"
            : string.IsNullOrWhiteSpace(_selectedProduct.Name)
                ? $"صنف #{_selectedProduct.Id}"
                : _selectedProduct.Name;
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
            // نهاية اليوم شاملة: ReportRepository.GetDetailedStockLedgerAsync يطبّع الحد الأعلى حصرياً عبر EndOfDayExclusive(to) = to.Date.AddDays(1) ويقارن CreatedAt < الحد، فقيمة EndOfDay تطابقه ولا تُسقط حركات اليوم الأخير.
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetDetailedStockLedgerAsync(_selectedProduct?.Id, GetSelectedWarehouseId(), dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير."); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل دفتر الأستاذ التفصيلي"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<DetailedStockLedgerDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }
        var netChange = list.Sum(x => x.QuantityChange);
        lblSummary.Text = $"عدد الحركات: {clsFormat.Number(list.Count)} | صافي التغيير: {clsFormat.Quantity(netChange)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المرجع» مفتاحا قاعدة البيانات: أول عمودين من اليمين (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف", 0);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ReferenceId", "رقم المرجع", 1);
        // ProductName حقل F3 الجديد (يكتمل اسم الصنف في دفتر الأستاذ) — إن غاب العمود يتجاهله SetHeader بصمت.
        SetHeader("Date", "التاريخ"); SetHeader("ProductName", "اسم الصنف"); SetHeader("ReferenceNo", "رقم حركة المخزون"); SetHeader("ReferenceType", "نوع المرجع");
        SetHeader("MovementType", "نوع الحركة"); SetHeader("QuantityBefore", "قبل"); SetHeader("QuantityChange", "التغيير");
        SetHeader("QuantityAfter", "بعد"); SetHeader("UnitCost", "التكلفة"); SetHeader("TotalCost", "الإجمالي"); SetHeader("CreatedBy", "أنشأه");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "QuantityBefore", "QuantityChange", "QuantityAfter");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "UnitCost", "TotalCost");
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"دفتر_الأستاذ_المخزون_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "دفتر الأستاذ التفصيلي", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير دفتر الأستاذ التفصيلي"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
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
            Log.Error(ex, "خطأ في تحديث دفتر الأستاذ التفصيلي");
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
            Log.Error(ex, "خطأ في تصدير دفتر الأستاذ التفصيلي");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}

