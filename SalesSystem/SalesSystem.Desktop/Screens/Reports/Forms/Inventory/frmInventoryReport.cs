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

    private const string BreakdownColumnName = "StockBreakdown";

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

        this.Load += frmInventoryReport_Load;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmInventoryReport_Load(object? sender, EventArgs e)
    {
        try
        {
            await LoadWarehousesAsync();
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل شاشة تقرير المخزون");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة.");
        }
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

    private async Task LoadReportAsync()
    {
        try
        {
            ShowLoading(true);
            int? warehouseId = GetSelectedWarehouseId();
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetStockReportAsync(warehouseId);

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

        // لا يُجمع CurrentStock عبر أصناف بوحدات مختلفة — العدد المعروض = عدد الأصناف (ProductId) لا عدد السطور.
        var productCount = list.Select(x => x.ProductId).Distinct().Count();
        var lowStockCount = list.Count(x => x.CurrentStock < x.ReorderLevel);

        lblSummary.Text = $"عدد الأصناف: {clsFormat.Number(productCount)} | أقل من الحد الأدنى: {clsFormat.Number(lowStockCount)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // أعمدة داخلية وفارغة لا تُعرض: «كود المنتج» يعيده الـDTO بقيمة null دائماً
        // (RULE-N28 — لا يظهر للمستخدم عمود إنجليزي ولا عمود فارغ بلا معنى).
        // RULE-N254: «رقم الصنف» = ProductId من قاعدة البيانات يُعرض أولاً عبر ShowKeyColumn.
        // عمودا UnitLevels/BaseUnitName تقنيان للتفكيك الهرمي (RULE-N208) فلا يُعرضان كعمودين خامّين.
        var hides = new[] { "ProductCode", "UnitLevels", "BaseUnitName" };
        foreach (var h in hides)
        {
            if (dgvReport.Columns.Contains(h)) dgvReport.Columns[h].Visible = false;
        }

        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المخزن» مفتاحا قاعدة البيانات أول اليمين — بنمط شقيق frmStockBalanceReport.
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف", 0);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "WarehouseId", "رقم المخزن", 1);

        SetHeader("ProductName", "اسم المنتج");
        SetHeader("CategoryName", "التصنيف");
        SetHeader("UnitName", "الوحدة");
        SetHeader("WarehouseName", "المستودع");
        SetHeader("CurrentStock", "الكمية الأساسية");
        SetHeader("ReorderLevel", "الحد الأدنى");
        SetHeader("PurchasePrice", "التكلفة");
        SetHeader("TotalValue", "قيمة المخزون");

        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity, "CurrentStock", "ReorderLevel");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "PurchasePrice", "TotalValue");

        // الكمية أقل من الحد الأدنى تُلوَّن حمراء — من البيت الواحد بدل معالج تلوين محلي (RULE-N169).
        GridFormatHelper.ApplyBalanceColouring(dgvReport, "CurrentStock", "ReorderLevel");

        BindBreakdownColumn();
    }

    /// <summary>
    /// RULE-N208 — عمود «الكمية» نصّي بالتفكيك الهرمي عبر <see cref="QuantityBreakdownHelper"/> وحده
    /// (لا خوارزمية محلية — RULE-N172). عمود غير مرتبط (Unbound) تُكتب قيمته في <c>Cell.Value</c>
    /// فيُصدَّره <c>ExportHelper</c> كما يُعرض (يقرأ Value لا FormattedValue)، ويبقى <c>CurrentStock</c>
    /// الرقمي للتنسيق والتلوين والعدّ الداخلي بلا مساس.
    /// </summary>
    private void BindBreakdownColumn()
    {
        if (!dgvReport.Columns.Contains("CurrentStock")) return;

        var qtyColumn = dgvReport.Columns["CurrentStock"];
        if (qtyColumn is null) return;

        bool isNew = !dgvReport.Columns.Contains(BreakdownColumnName);
        DataGridViewColumn breakdown;
        if (isNew)
        {
            breakdown = new DataGridViewTextBoxColumn
            {
                Name = BreakdownColumnName,
                HeaderText = "الكمية",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            dgvReport.Columns.Add(breakdown);
        }
        else
        {
            breakdown = dgvReport.Columns[BreakdownColumnName]!;
            breakdown.HeaderText = "الكمية";
        }

        // M-1: موضع «الكمية» يُضبط في كل استدعاء (لا في isNew وحده) — بعد إعادة توليد الأعمدة
        // يعود العمود اليدوي ملاصقاً لـ«الكمية الأساسية» فلا ينزاح ترتيبه بين أول تحميل وما بعده.
        if (qtyColumn.DisplayIndex >= 0)
        {
            if (breakdown.DisplayIndex > qtyColumn.DisplayIndex)
                breakdown.DisplayIndex = qtyColumn.DisplayIndex;
            else if (breakdown.DisplayIndex < qtyColumn.DisplayIndex - 1)
                breakdown.DisplayIndex = qtyColumn.DisplayIndex - 1;
        }

        foreach (DataGridViewRow row in dgvReport.Rows)
        {
            if (row.DataBoundItem is not StockReportDto item) continue;
            row.Cells[BreakdownColumnName].Value = QuantityBreakdownHelper.Describe(
                item.CurrentStock,
                item.BaseUnitName,
                item.UnitLevels?.Select(l => new QuantityBreakdownLevel(l.Factor, l.Name)));
        }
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
            using var dialog = new SaveFileDialog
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
