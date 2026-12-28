using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmAccountStatementReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "كشف حساب الطرف";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();
    private readonly ToolTip _summaryTip = new() { InitialDelay = 300, AutoPopDelay = 8000 };
    private readonly ToolTip _buttonTip = new() { InitialDelay = 300, AutoPopDelay = 8000 };
    private readonly ErrorProvider _errorProvider = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink, RightToLeft = true };

    private int _selectedPartyId;
    private string _selectedPartyName = string.Empty;

    public frmAccountStatementReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        // النطاق الافتراضي المعتمد: آخر شهر حتى اليوم (نمط بقية التقارير).
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        components ??= new System.ComponentModel.Container();
        components.Add(_summaryTip);
        components.Add(_buttonTip);
        components.Add(_errorProvider);
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;
        _errorProvider.ContainerControl = this;
        cmbPartyType.SelectedIndex = 0;
        _buttonTip.SetToolTip(btnRefresh, "تحديث (F5)");
        _buttonTip.SetToolTip(btnExport, "تصدير إلى Excel (Ctrl+E)");
        _buttonTip.SetToolTip(btnClose, "إغلاق (Esc)");
        _UpdatePartyDisplay();
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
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

    /// <summary>
    /// «اختيار طرف» — يفتح منتقي العميل <see cref="frmCustomerSelection"/> أو منتقي المورد
    /// <see cref="frmSupplierSelection"/> حسب نوع الطرف المحدد. الإلغاء يترك الاختيار السابق كما هو،
    /// والاختيار يعيد تحميل كشف الحساب للطرف المختار.
    /// </summary>
    private void btnPickParty_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            if (cmbPartyType.SelectedIndex == 0)
            {
                using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();
                // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
                CustomerDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;
                if (dialog.ShowDialog(this) != DialogResult.OK || picked is not CustomerDto customer)
                    return;

                _selectedPartyId = customer.Id;
                _selectedPartyName = customer.Name ?? string.Empty;
            }
            else
            {
                using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();
                // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
                SupplierDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;
                if (dialog.ShowDialog(this) != DialogResult.OK || picked is not SupplierDto supplier)
                    return;

                _selectedPartyId = supplier.Id;
                _selectedPartyName = supplier.Name ?? string.Empty;
            }

            _UpdatePartyDisplay();
            _errorProvider.SetError(btnPickParty, string.Empty);
            _ = LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة اختيار الطرف في كشف حساب الطرف");
            clsDialogs.Error("تعذر فتح قائمة الطرف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>يعرض الطرف المختار في التسمية المقروءة — «— اختر طرفاً —» عند عدم الاختيار.</summary>
    private void _UpdatePartyDisplay()
    {
        bool hasParty = _selectedPartyId > 0;

        lblSelectedParty.Text = hasParty
            ? (string.IsNullOrWhiteSpace(_selectedPartyName) ? $"طرف #{_selectedPartyId}" : _selectedPartyName)
            : "— اختر طرفاً —";

        // RULE-N254 — رقم الطرف من قاعدة البيانات بجوار اسمه، ويُصفَّر عند عدم الاختيار.
        txtPartyId.Text = hasParty ? _selectedPartyId.ToString() : string.Empty;

        _buttonTip.SetToolTip(btnPickParty, "اختيار الطرف (عميل أو مورد) من قائمة البحث");
        _buttonTip.SetToolTip(lblSelectedParty, hasParty ? lblSelectedParty.Text : "الطرف المختار لكشف الحساب — لم يُختر طرف بعد");
        _buttonTip.SetToolTip(txtPartyId, "رقم الطرف في قاعدة البيانات");
    }

    /// <summary>
    /// تغيير نوع الطرف يُبطل الاختيار السابق (عميل ≠ مورد) فيُصفَّر الاختيار وتُفرَّغ الشبكة
    /// بلا تحميل تلقائي — فلا تبقى حركات طرف آخر معروضة تحت النوع الجديد.
    /// </summary>
    private void cmbPartyType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _selectedPartyId = 0;
        _selectedPartyName = string.Empty;
        _UpdatePartyDisplay();
        _errorProvider.SetError(btnPickParty, string.Empty);
        _bindingSource.DataSource = null;
        lblSummary.Text = "اختر الطرف ثم اضغط تحديث";
        lblRecordsCount.Text = "عدد الحركات: 0";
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
            var partyId = _selectedPartyId;
            if (partyId <= 0)
            {
                _errorProvider.SetError(btnPickParty, "يرجى اختيار الطرف أولاً");
                lblSummary.Text = "يرجى اختيار الطرف أولاً";
                clsDialogs.Warning("يرجى اختيار الطرف أولاً.");
                return;
            }
            IReadOnlyList<AccountStatementDto>? list = null;
            if (cmbPartyType.SelectedIndex == 0)
            {
                // نهاية اليوم شاملة: PartyBalanceCalculator (كشف العميل) يقارن date.Date بـ to.Date (شامل اليوم) — وReportDateRange.EndExclusive يحوّل نهاية اليوم إلى بداية اليوم التالي حصراً في المسارات الأخرى.
                var result = await _serviceProvider.GetRequiredService<IFinancialReportDesktopService>().GetAccountStatementAsync(partyId, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), default);
                if (result.IsSuccess && result.Value is not null) list = result.Value;
                else { clsDialogs.Error(result.Error ?? "تعذر تحميل التقرير."); return; }
            }
            else
            {
                // نهاية اليوم شاملة: PartyBalanceCalculator (كشف المورد) يحوّل to.Date إلى DateOnly ويقارن DateOnly شاملاً اليوم — وReportDateRange.EndExclusive في المسارات الأخرى.
                var result = await _serviceProvider.GetRequiredService<IFinancialReportDesktopService>().GetSupplierStatementAsync(partyId, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value), default);
                if (result.IsSuccess && result.Value is not null) list = result.Value;
                else { clsDialogs.Error(result.Error ?? "تعذر تحميل التقرير."); return; }
            }
            if (list != null)
            {
                var rows = list.ToList();
                _bindingSource.DataSource = rows;
                UpdateSummary(rows);
                FormatGrid();
                _errorProvider.SetError(btnPickParty, string.Empty);
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل كشف حساب الطرف"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<AccountStatementDto> list)
    {
        if (list.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            lblRecordsCount.Text = "عدد الحركات: 0";
            _summaryTip.SetToolTip(lblSummary, string.Empty);
            return;
        }

        var debit = list.Sum(x => x.Debit);
        var credit = list.Sum(x => x.Credit);

        // الرصيد الختامي = رصيد آخر حركة كما تحسبه الخدمة (عميل: مدين−دائن · مورد: دائن−مدين).
        // لا تُكرَّر قاعدة إشارة طبيعة الحساب داخل الشاشة، وإلا خالف الملخّص شبكة السطور في كشف المورد
        // (RULE-N169 — الملخّص من نفس مصدر أرقام الشبكة لا من قاعدة ثانية).
        var balance = list[^1].Balance;

        lblRecordsCount.Text = $"عدد الحركات: {clsFormat.Number(list.Count)}";
        lblSummary.Text = $"مدين: {clsFormat.Money(debit)}    |    دائن: {clsFormat.Money(credit)}    |    الرصيد: {clsFormat.Money(balance)}";

        try { _summaryTip.SetToolTip(lblSummary, "الرصيد تفقيطاً: " + ArabicNumberToWords.ToWords(balance)); }
        catch (Exception ex) { Log.Error(ex, "خطأ في تفقيط رصيد كشف حساب الطرف"); }
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        // RULE-N254 (§2.51) — «رقم المرجع» = ReferenceId (مفتاح المستند من قاعدة البيانات) أول اليمين — من البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ReferenceId", "رقم المرجع", 0);
        SetHeader("Date", "التاريخ"); SetHeader("Description", "البيان"); SetHeader("ReferenceNumber", "رقم المستند");
        SetHeader("Debit", "مدين"); SetHeader("Credit", "دائن"); SetHeader("Balance", "الرصيد");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money, "Debit", "Credit", "Balance");
        // عمود التاريخ من البيت الواحد أيضاً — وإلا عُرض بصيغة ثقافة الجهاز لا بصيغة clsFormat (RULE-N169).
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateShort);
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return Task.CompletedTask; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"كشف_حساب_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "كشف حساب", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير كشف حساب"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
        return Task.CompletedTask;
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);
}

