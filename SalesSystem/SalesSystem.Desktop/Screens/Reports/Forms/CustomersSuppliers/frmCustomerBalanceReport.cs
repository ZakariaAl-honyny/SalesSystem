using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmCustomerBalanceReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "كشف حساب عملاء";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    // العميل المختار للتصفية — null يعني «جميع العملاء».
    private CustomerDto? _selectedCustomer;

    // رقم جيل التحميل: يمنع نتائج نداء قديم من الكتابة فوق أحدث اختيار أو إخفاء مؤشر التحميل (RULE-N25).
    private int _loadGeneration;

    public frmCustomerBalanceReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        this.RightToLeft = RightToLeft.Yes;
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;

        _UpdateCustomerDisplay();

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
    /// «اختيار عميل» — يفتح منتقي العملاء القائم <see cref="frmCustomerSelection"/> نمطياً.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يعيد تحميل التقرير للعميل المحدد فقط.
    /// </summary>
    private async void btnPickCustomer_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            CustomerDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not CustomerDto customer)
                return;

            _selectedCustomer = customer;
            _UpdateCustomerDisplay();

            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة العملاء في تقرير أرصدة العملاء");
            clsDialogs.Error("تعذر فتح قائمة العملاء. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>«كل العملاء» — يُلغي تصفية العميل ويعيد التقرير إلى كل العملاء.</summary>
    private void btnShowAllCustomers_Click(object? sender, EventArgs e)
    {
        if (_selectedCustomer is null) return;

        _selectedCustomer = null;
        _UpdateCustomerDisplay();

        _ = LoadReportAsync();
    }

    /// <summary>يعرض العميل المختار في التسمية المقروءة — «جميع العملاء» عند عدم الاختيار.</summary>
    private void _UpdateCustomerDisplay()
    {
        lblSelectedCustomer.Text = _selectedCustomer switch
        {
            null => "جميع العملاء",
            var customer when !string.IsNullOrWhiteSpace(customer.Name) => customer.Name,
            var customer => $"#{customer.Id}"
        };

        // RULE-N254 — رقم العميل من قاعدة البيانات بجوار اسمه، ويُصفَّر عند «جميع العملاء».
        txtCustomerId.Text = _selectedCustomer is { Id: > 0 } selected
            ? selected.Id.ToString()
            : string.Empty;
    }

    private async Task LoadReportAsync()
    {
        int generation = ++_loadGeneration;

        try
        {
            ShowLoading(true);
            int? customerId = GetSelectedCustomerId();
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetCustomerBalancesAsync(customerId);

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

            Log.Error(ex, "حدث خطأ في تحميل تقرير أرصدة العملاء");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            // مؤشر التحميل يملكه أحدث نداء وحده؛ النداء الأقدم لا يخفيه قبل اكتمال الأحدث.
            if (generation == _loadGeneration) ShowLoading(false);
        }
    }

    private int? GetSelectedCustomerId() => _selectedCustomer?.Id;

    private void UpdateSummary(List<CustomerBalanceReportDto> list)
    {
        lblRecordsCount.Text = clsFormat.Number(list.Count);
        if (list.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            return;
        }

        // الرصيد الحالي فقط مبلغ حقيقي في CustomerBalanceReportDto؛
        // OpeningBalance/TotalSales/TotalPayments خصائص توافق قديم تُعيد 0m دائماً،
        // فجمعها كان يُظهر «0.00» كإجمالي مبيعات/مدفوعات (رقم كاذب).
        var totalBalance = list.Sum(x => x.CurrentBalance);

        lblSummary.Text = $"عدد العملاء: {clsFormat.Number(list.Count)} | إجمالي الرصيد الحالي: {clsFormat.Money(totalBalance)}";
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // أسماء الحقول كما في CustomerBalanceReportDto (المعرّف الموحّد PartyId — G8-08)،
        // وتُخفى الأعمدة المكرّرة والقيم الثابتة صفراً بدل عرضها كأرقام حقيقية.
        // RULE-N254: «الرقم» = PartyId من قاعدة البيانات يُعرض أولاً عبر ShowKeyColumn.
        // G8-N5: حُذف عمود «كود العميل» المشتق من المعرّف (كان نسخة ثانية من «الرقم»).
        var hides = new[] { "Phone", "Name", "OpeningBalance", "TotalSales", "TotalPayments" };
        foreach (var h in hides)
        {
            if (dgvReport.Columns.Contains(h)) dgvReport.Columns[h].Visible = false;
        }

        ReportUiStandardizer.ShowKeyColumn(dgvReport, "PartyId", "الرقم");

        SetHeader("CustomerName", "اسم العميل");
        SetHeader("GroupName", "المجموعة");
        SetHeader("CreditLimit", "حد الائتمان");
        SetHeader("CurrentBalance", "الرصيد الحالي");
        SetHeader("BalanceStatus", "حالة الرصيد");

        foreach (var col in new[] { "CreditLimit", "CurrentBalance" })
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
        if (_bindingSource.DataSource is not List<CustomerBalanceReportDto> data || data.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"كشف_حساب_عملاء_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "كشف حساب عملاء", dialog.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تصدير تقرير أرصدة العملاء إلى Excel");
            clsDialogs.Error("حدث خطأ أثناء التصدير. تم تسجيل التفاصيل للدعم الفني.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
