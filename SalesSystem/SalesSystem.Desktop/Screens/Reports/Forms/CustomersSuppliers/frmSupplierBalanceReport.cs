using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Suppliers.Forms;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmSupplierBalanceReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "كشف حساب موردين";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    // المورد المختار للتصفية — null يعني «جميع الموردين».
    private SupplierDto? _selectedSupplier;

    // رقم جيل التحميل: يمنع نتائج نداء قديم من الكتابة فوق أحدث اختيار أو إخفاء مؤشر التحميل (RULE-N25).
    private int _loadGeneration;

    public frmSupplierBalanceReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        this.RightToLeft = RightToLeft.Yes;
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;

        _UpdateSupplierDisplay();

        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        await LoadReportAsync();
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    private void btnRefresh_Click(object? sender, EventArgs e) => _ = LoadReportAsync();

    private void btnExport_Click(object? sender, EventArgs e) => _ = ExportToExcelAsync();

    /// <summary>
    /// «اختيار مورد» — يفتح منتقي الموردين القائم <see cref="frmSupplierSelection"/> نمطياً.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يعيد تحميل التقرير للمورد المحدد فقط.
    /// </summary>
    private async void btnPickSupplier_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            SupplierDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not SupplierDto supplier)
                return;

            _selectedSupplier = supplier;
            _UpdateSupplierDisplay();

            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة الموردين في تقرير أرصدة الموردين");
            clsDialogs.Error("تعذر فتح قائمة الموردين. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>«عرض الكل» — يُلغي تصفية المورد ويعيد التقرير إلى كل الموردين.</summary>
    private void btnShowAllSuppliers_Click(object? sender, EventArgs e)
    {
        if (_selectedSupplier is null) return;

        _selectedSupplier = null;
        _UpdateSupplierDisplay();

        _ = LoadReportAsync();
    }

    /// <summary>يعرض المورد المختار في التسمية المقروءة — «جميع الموردين» عند عدم الاختيار.</summary>
    private void _UpdateSupplierDisplay()
    {
        lblSelectedSupplier.Text = _selectedSupplier switch
        {
            null => "جميع الموردين",
            var supplier when !string.IsNullOrWhiteSpace(supplier.Name) => supplier.Name,
            var supplier => $"#{supplier.Id}"
        };

        // RULE-N254 — رقم المورد من قاعدة البيانات بجوار اسمه، ويُصفَّر عند «جميع الموردين».
        txtSupplierId.Text = _selectedSupplier is { Id: > 0 } selected
            ? selected.Id.ToString()
            : string.Empty;
    }

    private async Task LoadReportAsync()
    {
        int generation = ++_loadGeneration;

        try
        {
            ShowLoading(true);
            int? supplierId = GetSelectedSupplierId();
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetSupplierBalancesAsync(supplierId);

            // اختيار أحدث سبق هذا النداء ⇒ تُهمل النتيجة القديمة ولا تمسّ الشبكة (RULE-N25).
            if (generation != _loadGeneration) return;

            if (result.IsSuccess && result.Value is not null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل التقرير.");
            }
        }
        catch (Exception ex)
        {
            if (generation != _loadGeneration) return;

            Log.Error(ex, "خطأ في تحميل تقرير أرصدة الموردين");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            // مؤشر التحميل يملكه أحدث نداء وحده؛ النداء الأقدم لا يخفيه قبل اكتمال الأحدث.
            if (generation == _loadGeneration) ShowLoading(false);
        }
    }

    private int? GetSelectedSupplierId() => _selectedSupplier?.Id;

    private void UpdateSummary(List<SupplierBalanceReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            return;
        }

        var totalBalance = list.Sum(x => x.CurrentBalance);
        lblSummary.Text = $"عدد الموردين: {clsFormat.Number(list.Count)} | الرصيد الكلي: {clsFormat.Money(totalBalance)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // RULE-N254 + G8-08: «الرقم» = PartyId (المفتاح الموحّد المشتق من SupplierId) يُعرض أولاً،
        // ويُخفى عمود SupplierId القديم حتى لا يتكرر الرقم في عمودين.
        // G8-N5: حُذف عمود «كود المورد» المشتق من المعرّف (كان نسخة ثانية من «الرقم»).
        if (dgvReport.Columns.Contains("SupplierId")) dgvReport.Columns["SupplierId"].Visible = false;
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "PartyId", "الرقم");

        SetHeader("SupplierName", "اسم المورد");
        SetHeader("OpeningBalance", "الرصيد الافتتاحي");
        SetHeader("TotalPurchases", "إجمالي المشتريات");
        SetHeader("TotalReturns", "إجمالي المرتجعات");
        SetHeader("TotalPayments", "إجمالي المدفوعات");
        SetHeader("TotalDebit", "إجمالي المدين");
        SetHeader("CurrentBalance", "الرصيد الحالي");

        // كل أعمدة المال في SupplierBalanceReportDto تُنسَّق — وإلا ظهرت TotalReturns/TotalDebit كسلسلة كسور خام.
        foreach (var col in new[] { "OpeningBalance", "TotalPurchases", "TotalReturns", "TotalPayments", "TotalDebit", "CurrentBalance" })
        {
            if (dgvReport.Columns.Contains(col))
            {
                GridFormatHelper.ApplyColumn(dgvReport, col, GridFormatKind.Money);
                dgvReport.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        // سالب أحمر وموجب أخضر — من البيت الواحد بدل معالج تلوين محلي (RULE-N169).
        GridFormatHelper.ApplyBalanceColouring(dgvReport, "CurrentBalance");
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (_bindingSource.DataSource is not List<SupplierBalanceReportDto> data || data.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"كشف_حساب_موردين_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "كشف حساب موردين", dialog.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تصدير تقرير أرصدة الموردين إلى Excel");
            clsDialogs.Error("حدث خطأ أثناء التصدير. تم تسجيل التفاصيل للدعم الفني.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
