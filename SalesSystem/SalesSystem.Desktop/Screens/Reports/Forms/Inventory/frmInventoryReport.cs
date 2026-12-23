using Serilog;
using SalesSystem.DTO;
using SalesSystem.Desktop.Controls.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmInventoryReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "تقرير المخزون";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    private IReadOnlyList<WarehouseDto> _warehouses = new List<WarehouseDto>();

    // يمنع إعادة التحميل أثناء تعبئة قائمة المستودعات (SelectedIndexChanged الناتج عن التعبئة).
    private bool _suppressWarehouseReload;

    public frmInventoryReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        this.RightToLeft = RightToLeft.Yes;
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;

        // RULE-N59 — تصفية المستودع فورية: اختيار المستودع يعيد تحميل التقرير.
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;

        this.Load += async (s, e) =>
        {
            await LoadWarehousesAsync();
            await LoadReportAsync();
        };
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
        ReportNavigationHelper.Attach(this, _serviceProvider);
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
                        cmbWarehouse.Items.Add(new ComboBoxItem { Text = wh.Name, Value = wh.Id });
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

    private async Task LoadReportAsync()
    {
        try
        {
            ShowLoading(true);
            int? warehouseId = GetSelectedWarehouseId();
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetStockReportAsync(warehouseId);

            if (result.IsSuccess)
            {
                var list = result.Value!.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else
            {
                clsDialogs.Error(result.Error!);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تحميل تقرير المخزون");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            ShowLoading(false);
        }
    }

    private void cmbWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressWarehouseReload) return;
        _ = LoadReportAsync();   // LoadReportAsync يحمي نفسه بـ try/catch/finally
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

    private void UpdateSummary(List<StockReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);

        if (list.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            return;
        }

        var totalQty = list.Sum(x => x.CurrentStock);
        var lowStockCount = list.Count(x => x.CurrentStock < x.ReorderLevel);

        lblSummary.Text = $"عدد الأصناف: {clsFormat.Number(list.Count)} | إجمالي الكمية: {clsFormat.Quantity(totalQty)} | أقل من الحد الأدنى: {clsFormat.Number(lowStockCount)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // أعمدة داخلية وفارغة لا تُعرض: «كود المنتج» يعيده الـDTO بقيمة null دائماً
        // (RULE-N28 — لا يظهر للمستخدم عمود إنجليزي ولا عمود فارغ بلا معنى).
        // RULE-N254: «رقم الصنف» = ProductId من قاعدة البيانات يُعرض أولاً عبر ShowKeyColumn.
        var hides = new[] { "WarehouseId", "ProductCode" };
        foreach (var h in hides)
        {
            if (dgvReport.Columns.Contains(h)) dgvReport.Columns[h].Visible = false;
        }

        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف");

        SetHeader("ProductName", "اسم المنتج");
        SetHeader("CategoryName", "التصنيف");
        SetHeader("UnitName", "الوحدة");
        SetHeader("WarehouseName", "المستودع");
        SetHeader("CurrentStock", "الكمية");
        SetHeader("ReorderLevel", "الحد الأدنى");
        SetHeader("PurchasePrice", "سعر الشراء");
        SetHeader("TotalValue", "قيمة المخزون");

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "CurrentStock", "ReorderLevel");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "PurchasePrice", "TotalValue");

        // الكمية أقل من الحد الأدنى تُلوَّن حمراء — من البيت الواحد بدل معالج تلوين محلي (RULE-N169).
        GridFormatHelper.ApplyBalanceColouring(dgvReport, "CurrentStock", "ReorderLevel");
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (_bindingSource.DataSource is not List<StockReportDto> data || data.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"تقرير_المخزون_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "تقرير المخزون", dialog.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تصدير تقرير المخزون إلى Excel");
            clsDialogs.Error("حدث خطأ أثناء التصدير. تم تسجيل التفاصيل للدعم الفني.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
