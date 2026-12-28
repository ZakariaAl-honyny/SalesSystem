using System.Data;
using Serilog;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Responses;
using Microsoft.Extensions.DependencyInjection;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

/// <summary>
/// تقرير سندات العكس (<c>TASK-088</c> · Stage A — محاكاة): قائمة سندات العكس المرحّلة/المسودة/الملغاة
/// (T3 عكس سند قبض عميل · T4 عكس سند صرف مورد) من العقد القائم
/// <see cref="ICashDocumentsDesktopService"/> (<c>GetAllAsync</c>) بلا عقد جديد.
/// <para>
/// بحث مباشر + تصفية فورية (الاتجاه · الحالة · من/إلى تاريخ) عبر <see cref="RowFilterHelper"/>
/// على أعمدة معروفة فقط (<c>RULE-N24</c>/<c>RULE-N60</c>) · عمود «الرقم» = المفتاح الأساسي
/// <c>Id</c> (<c>RULE-N254</c>) · تصدير Excel عبر <see cref="ExportHelper"/> (<c>RULE-N121</c>).
/// </para>
/// <para>
/// <b>الوضعان:</b> <see cref="ICashDocumentsDesktopService"/> مسجَّل في فرعَي الوضع الحقيقي والمحاكاة معاً —
/// وإن لم تُسجَّل الخدمة (فرع نادر) تُعرض رسالة عربية واضحة بلا كسر الشاشة.
/// </para>
/// </summary>
public partial class frmCashReversalsReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "سندات العكس";

    // نصوص الاتجاه (تطابق ألفاظ الشاشة العامة للسندات النقدية — frmCashDocumentsMaster).
    private const string DirectionCustomerReceiptReversal = "عكس سند قبض عميل";
    private const string DirectionSupplierPaymentReversal = "عكس سند صرف مورد";

    private readonly IServiceProvider _serviceProvider;

    private DataTable? _table;
    private DateTime _defaultFrom;
    private DateTime _defaultTo;
    private bool _isInitializing = true;

    public frmCashReversalsReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        var today = DateTime.Today;
        _defaultFrom = new DateTime(today.Year, today.Month, 1);
        _defaultTo = today;

        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;

        _LoadDirectionOptions();
        _LoadStatusOptions();
        _ClearFilterInputs();

        // RULE-N191 — Enter يمشي بترتيب العرض داخل النموذج ثم يسلّم التركيز لزر «تحديث» بلا تنفيذ.
        // نداء واحد ثنائي الوسيط قبل ReportUiStandardizer (الذي يوصّل الأحادي المحمي من الازدواج).
        KeyboardHelper.WireEnterAsTab(this, () => btnRefresh);
        KeyboardHelper.WireButtonDisabledVisual(btnClearFilters);   // RULE-N43

        // RULE-N63 — يتبنّى زر btnToggleFilters المُعلَن في المصمّم ويوصّل F9 والحالة المحفوظة.
        FilterPanelHelper.Attach(this, _serviceProvider);

        _isInitializing = false;
        _UpdateClearFiltersState();

        // (1) الهيكل + الثيم الأخضر ثم (2) مظهر الشاشة المرجعية — يبقيان آخر عبارتين دائماً (RULE-N73).
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private void frmCashReversalsReport_Load(object sender, EventArgs e)
    {
        // بلا async void: لا استثناء غير ملحوظ يصل إلى Application.ThreadException (نمط التقارير المرجعي).
        _ = LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        try
        {
            ShowLoading(true);

            var service = _serviceProvider.GetService<ICashDocumentsDesktopService>();
            if (service is null)
            {
                _ShowUnavailable();
                return;
            }

            var receiptReversals = await service.GetAllAsync(CashDocumentKind.CustomerReceiptReversal);
            if (!receiptReversals.IsSuccess)
            {
                clsDialogs.Error(receiptReversals.Error ?? "تعذر تحميل سندات عكس القبض");
                return;
            }

            var paymentReversals = await service.GetAllAsync(CashDocumentKind.SupplierPaymentReversal);
            if (!paymentReversals.IsSuccess)
            {
                clsDialogs.Error(paymentReversals.Error ?? "تعذر تحميل سندات عكس الصرف");
                return;
            }

            _BuildTable(
                receiptReversals.Value ?? Array.Empty<CashDocumentDto>(),
                paymentReversals.Value ?? Array.Empty<CashDocumentDto>());

            FormatGrid();
            _ApplyFilter();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل تقرير سندات العكس");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير.");
        }
        finally
        {
            ShowLoading(false);
        }
    }

    /// <summary>الخدمة غير مسجَّلة (فرع نادر — العقد مسجَّل في الوضعين) ⇒ رسالة عربية واضحة بلا كسر.</summary>
    private void _ShowUnavailable()
    {
        _table = null;
        dgvReport.DataSource = null;
        lblRecordsCount.Text = clsFormat.Number(0);
        lblSummary.Text = "تعذر تحميل سندات العكس — الخدمة غير متاحة.";
        lblMode.Text = "سندات العكس — الخدمة غير متاحة";
        clsDialogs.Info("خدمة سندات العكس غير متاحة حالياً.");
    }

    // ═══════════════════════════════════════════════
    // بناء جدول العرض (أعمدة ثابتة معروفة — RULE-N60)
    // ═══════════════════════════════════════════════

    private void _BuildTable(
        IReadOnlyList<CashDocumentDto> receiptReversals,
        IReadOnlyList<CashDocumentDto> paymentReversals)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("DocumentNo", typeof(string));
        table.Columns.Add("DocumentDate", typeof(DateTime));
        table.Columns.Add("DirectionKind", typeof(int));
        table.Columns.Add("Direction", typeof(string));
        table.Columns.Add("PartyDisplay", typeof(string));
        table.Columns.Add("OriginalDocumentNo", typeof(string));
        table.Columns.Add("InvoiceNo", typeof(string));
        table.Columns.Add("ThirdPartyDisplay", typeof(string));
        table.Columns.Add("Amount", typeof(decimal));
        table.Columns.Add("Status", typeof(int));
        table.Columns.Add("StatusName", typeof(string));
        table.Columns.Add("Notes", typeof(string));

        foreach (var document in receiptReversals)
            _AddRow(table, document, DirectionCustomerReceiptReversal);

        foreach (var document in paymentReversals)
            _AddRow(table, document, DirectionSupplierPaymentReversal);

        _table = table;
        dgvReport.DataSource = table.DefaultView;
    }

    private static void _AddRow(DataTable table, CashDocumentDto document, string direction)
    {
        table.Rows.Add(
            document.Id,
            document.DocumentNo ?? string.Empty,
            document.DocumentDate.Date,
            (int)document.Kind,
            direction,
            document.PartyDisplay ?? document.PartyName ?? string.Empty,
            document.OriginalDocumentNo ?? string.Empty,
            document.ReversalInvoiceNo ?? string.Empty,
            document.ThirdPartyDisplay ?? string.Empty,
            document.Amount,
            document.Status,
            string.IsNullOrWhiteSpace(document.StatusName)
                ? DocumentTextHelper.StatusText(document.Status)
                : document.StatusName,
            document.Notes ?? string.Empty);
    }

    // ═══════════════════════════════════════════════
    // تنسيق الشبكة والملخص
    // ═══════════════════════════════════════════════

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        foreach (var hidden in new[] { "DirectionKind", "Status" })
        {
            if (dgvReport.Columns.Contains(hidden))
                dgvReport.Columns[hidden].Visible = false;
        }

        // RULE-N254 (§2.51) — «الرقم» = المفتاح الأساسي (Id) أول عمود من اليمين — من البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "Id", "الرقم");

        SetHeader("DocumentNo", "رقم السند");
        SetHeader("DocumentDate", "التاريخ");
        SetHeader("Direction", "الاتجاه");
        SetHeader("PartyDisplay", "الطرف");
        SetHeader("OriginalDocumentNo", "رقم السند الأصلي");
        SetHeader("InvoiceNo", "الفاتورة");
        SetHeader("ThirdPartyDisplay", "الطرف الثالث");
        SetHeader("Amount", "المبلغ");
        SetHeader("StatusName", "الحالة");
        SetHeader("Notes", "البيان");

        GridFormatHelper.ApplyColumn(dgvReport, "Amount", GridFormatKind.Money);
        GridFormatHelper.ApplyColumn(dgvReport, "DocumentDate", GridFormatKind.DateShort);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    // ═══════════════════════════════════════════════
    // التصفية الفورية (RULE-N56…N61 · RULE-N24/N60)
    // ═══════════════════════════════════════════════

    private void _LoadDirectionOptions()
    {
        cbDirection.Items.Clear();
        cbDirection.Items.Add("الكل");
        cbDirection.Items.Add(DirectionCustomerReceiptReversal);
        cbDirection.Items.Add(DirectionSupplierPaymentReversal);
        cbDirection.SelectedIndex = 0;
    }

    /// <summary>
    /// خيارات الحالة: «الكل» عنصر محايد محلي، وبقية النصوص من البيت الواحد
    /// <see cref="DocumentTextHelper.StatusOptions"/> — فيبقى <c>cbStatus.SelectedIndex</c>
    /// مساوياً لقيمة الحالة الرقمية في شرط التصفية (RULE-N60).
    /// </summary>
    private void _LoadStatusOptions()
    {
        cbStatus.Items.Clear();
        cbStatus.Items.Add("الكل");
        foreach (var option in DocumentTextHelper.StatusOptions)
            cbStatus.Items.Add(option.Text);
        cbStatus.SelectedIndex = 0;
    }

    private string _BuildFilterExpression()
    {
        var conditions = new List<string>();

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;
        if (from > to) (from, to) = (to, from);

        // النطاق الزمني على عمود DateTime (القيم بلا وقت) — عبر البيت الواحد RowFilterHelper.
        conditions.Add(RowFilterHelper.DateRange("DocumentDate", from, to));

        if (cbDirection.SelectedIndex > 0)
        {
            int kind = cbDirection.SelectedIndex == 1
                ? (int)CashDocumentKind.CustomerReceiptReversal
                : (int)CashDocumentKind.SupplierPaymentReversal;
            conditions.Add(RowFilterHelper.EqualsNumber("DirectionKind", kind));
        }

        if (cbStatus.SelectedIndex > 0)
            conditions.Add(RowFilterHelper.EqualsNumber("Status", cbStatus.SelectedIndex));

        string text = txtSearch.Text.Trim();
        if (text.Length > 0)
        {
            conditions.Add(RowFilterHelper.Text(
                text, "DocumentNo", "PartyDisplay", "Notes", "OriginalDocumentNo", "ThirdPartyDisplay"));
        }

        return RowFilterHelper.Build(conditions);
    }

    private void _ApplyFilter()
    {
        if (_isInitializing) return;

        var table = _table;
        if (table is null)
        {
            _UpdateClearFiltersState();
            return;
        }

        var view = table.DefaultView;

        // RULE-N60: القيمة مُهرَّبة، وإن فشل بناء الصيغة تُترك التصفية السابقة كما هي (لا سقوط إلى «بلا تصفية»).
        try
        {
            view.RowFilter = _BuildFilterExpression();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تطبيق تصفية سندات العكس — أُبقيت التصفية السابقة كما هي");
        }

        view.Sort = "DocumentDate ASC, DirectionKind ASC, Id ASC";
        dgvReport.DataSource = view;

        decimal total = 0m;
        foreach (DataRowView rowView in view)
        {
            if (rowView.Row["Amount"] is decimal amount)
                total += amount;
        }

        lblRecordsCount.Text = clsFormat.Number(view.Count);
        lblSummary.Text = $"إجمالي المبالغ: {clsFormat.Money(total)}";

        _UpdateClearFiltersState();
    }

    // ── أدوات التصفية ──────────────────────────────────────────────────────────

    private void txtSearch_TextChanged(object? sender, EventArgs e) => _ApplyFilter();
    private void cbDirection_SelectedIndexChanged(object? sender, EventArgs e) => _ApplyFilter();
    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e) => _ApplyFilter();
    private void dtpFrom_ValueChanged(object? sender, EventArgs e) => _ApplyFilter();
    private void dtpTo_ValueChanged(object? sender, EventArgs e) => _ApplyFilter();

    /// <summary>RULE-N148: «مسح التصفية» يمسح أدوات التصفية فقط بلا إعادة تحميل.</summary>
    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearFilterInputs();
        _ApplyFilter();
        txtSearch.Focus();
    }

    /// <summary>تفريغ أدوات التصفية وحدها إلى الافتراضي (بلا تطبيق) — RULE-N148.</summary>
    private void _ClearFilterInputs()
    {
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            txtSearch.Clear();
            cbDirection.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
    }

    /// <summary>RULE-N43: زر «مسح التصفية» مفعّل فقط عند وجود تصفية تختلف عن الوضع الافتراضي.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtSearch.Text)
            || cbDirection.SelectedIndex > 0
            || cbStatus.SelectedIndex > 0
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    // ═══════════════════════════════════════════════
    // أوامر التقرير
    // ═══════════════════════════════════════════════

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private void cmsRefresh_Click(object? sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        _ = ExportToExcelAsync();
    }

    private void cmsExport_Click(object? sender, EventArgs e)
    {
        _ = ExportToExcelAsync();
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"سندات_العكس_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "سندات العكس", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تصدير تقرير سندات العكس");
            clsDialogs.Error("حدث خطأ أثناء التصدير.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}
