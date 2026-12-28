using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Products.Forms;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmReturnsReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "تقرير المرتجعات";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    /// <summary>الصنف المختار للتصفية — null يعني «جميع الأصناف».</summary>
    private ProductDto? _selectedProduct;

    public frmReturnsReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        // نوع المرتجع: القيمة الافتراضية «الكل» (0) + تغيير النوع يعيد تحميل التقرير فوراً.
        cmbReturnType.SelectedIndex = 0;
        cmbReturnType.SelectedIndexChanged += cmbReturnType_SelectedIndexChanged;
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmReturnsReport_Load(object sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            // LoadReportAsync يلتقط الأخطاء ويعرضها — الحارس هنا للسجل فقط منعاً لتكرار الرسالة (D-8).
            Log.Error(ex, "خطأ في تحميل تقرير المرتجعات");
        }
    }

    private async void cmbReturnType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير المرتجعات بعد تغيير نوع المرتجع");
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
            string? returnType = cmbReturnType.SelectedIndex switch { 1 => "Sales", 2 => "Purchases", _ => null };
            int? productId = _selectedProduct?.Id;
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetReturnsReportAsync(returnType, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), productId, default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير."); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل تقرير المرتجعات"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<ReturnsReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0) { lblSummary.Text = "لا توجد بيانات"; return; }

        // RULE-N179 — العدد والمبلغ من بيتهما الواحد clsFormat، والإجمالي المالي جزء من شريط الإجماليات
        var total = list.Sum(x => x.Amount);
        lblSummary.Text = $"عدد المرتجعات: {clsFormat.Number(list.Count)} | الإجمالي: {clsFormat.Money(total)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        // RULE-N254 (§2.51) — مفاتيح قاعدة البيانات «الرقم» و«رقم الطرف» و«رقم الصنف»: أول ثلاثة أعمدة من اليمين (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ReturnId", "الرقم", 0);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "PartyId", "رقم الطرف", 1);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف", 2);
        SetHeader("ReturnNo", "رقم المرتجع"); SetHeader("Date", "التاريخ"); SetHeader("Type", "النوع");
        SetHeader("PartyName", "الطرف"); SetHeader("ProductName", "المنتج"); SetHeader("Quantity", "الكمية");
        SetHeader("Amount", "المبلغ"); SetHeader("Reason", "السبب"); SetHeader("Status", "الحالة");
        GridFormatHelper.ApplyColumn(dgvReport, "Quantity", GridFormatKind.Quantity);
        GridFormatHelper.ApplyColumn(dgvReport, "Amount", GridFormatKind.Money);
        // التاريخ بصيغة النظام الحيّة (يوم/شهر/سنة) بدل عرض DateTime الخام مع وقت اليوم.
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"تقرير_المرتجعات_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "تقرير المرتجعات", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير تقرير المرتجعات"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);

    /// <summary>
    /// «اختيار صنف» — يفتح منتقي الأصناف القائم بالبحث للتصفية على صنف واحد.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يعيد تحميل التقرير بالصنف المحدد.
    /// </summary>
    private void btnPickProduct_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();
            // تصفية فقط: لا تحذير مخزن على الشاشة ولا تأكيد رصيد صفري.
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
            Log.Error(ex, "فشل فتح قائمة الأصناف في تقرير المرتجعات");
            clsDialogs.Error("تعذر فتح قائمة الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>«عرض الكل» — يلغي تصفية الصنف ويعيد تحميل التقرير لكل الأصناف.</summary>
    private async void btnShowAllProducts_Click(object? sender, EventArgs e)
    {
        if (_selectedProduct is null) return;

        _selectedProduct = null;
        _UpdateProductDisplay();
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير المرتجعات بعد عرض جميع الأصناف");
        }
    }

    /// <summary>يعرض الصنف المختار في التسمية المقروءة — «جميع الأصناف» عند عدم الاختيار.</summary>
    private void _UpdateProductDisplay()
    {
        lblSelectedProduct.Text = _selectedProduct is null
            ? "جميع الأصناف"
            : string.IsNullOrWhiteSpace(_selectedProduct.Name)
                ? $"صنف #{_selectedProduct.Id}"
                : _selectedProduct.Name;
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير المرتجعات");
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
            Log.Error(ex, "خطأ في تصدير تقرير المرتجعات");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}
