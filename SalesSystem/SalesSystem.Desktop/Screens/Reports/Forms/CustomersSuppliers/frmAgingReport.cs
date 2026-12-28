using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Common;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmAgingReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "تقرير الأعمار المدينة";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    // الطرف المختار للتصفية — 0 يعني «جميع العملاء» أو «جميع الموردين» حسب نوع الطرف.
    private int _selectedPartyId;
    private string _selectedPartyName = string.Empty;

    // حارس تهيئة: يمنع معالج تغيير نوع الطرف من إطلاق أي تحميل أثناء InitializeComponent.
    private bool _suppressPartyReload = true;

    public frmAgingReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        if (cmbPartyType.SelectedIndex < 0) cmbPartyType.SelectedIndex = 0;
        _suppressPartyReload = false;
        _UpdatePartyDisplay();
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private async void frmAgingReport_Load(object sender, EventArgs e)
    {
        await LoadReportAsync();
    }

    /// <summary>يُعيد نوع الطرف المطلوب من الخدمة: "Customers" أو "Suppliers".</summary>
    private string SelectedPartyType => cmbPartyType.SelectedIndex == 1 ? "Suppliers" : "Customers";

    /// <summary>يعرض الطرف المختار في التسمية المقروءة — «جميع العملاء/جميع الموردين» عند عدم الاختيار.</summary>
    private void _UpdatePartyDisplay()
    {
        bool hasParty = _selectedPartyId > 0;

        lblSelectedParty.Text = hasParty
            ? (string.IsNullOrWhiteSpace(_selectedPartyName) ? $"#{_selectedPartyId}" : _selectedPartyName)
            : (SelectedPartyType == "Suppliers" ? "جميع الموردين" : "جميع العملاء");

        // RULE-N254 — رقم الطرف من قاعدة البيانات بجوار اسمه، ويُصفَّر عند «جميع العملاء/الموردين».
        txtPartyId.Text = hasParty ? _selectedPartyId.ToString() : string.Empty;
    }

    /// <summary>تغيير نوع الطرف يُبطل الاختيار السابق (عميل ≠ مورد) ويُعيد تحميل التقرير للنوع الجديد.</summary>
    private void cmbPartyType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressPartyReload) return;

        _selectedPartyId = 0;
        _selectedPartyName = string.Empty;
        _UpdatePartyDisplay();
        _ = LoadReportAsync();
    }

    /// <summary>
    /// «اختيار الطرف» — يفتح منتقي العميل <see cref="frmCustomerSelection"/> أو منتقي المورد
    /// <see cref="frmSupplierSelection"/> حسب نوع الطرف المحدد. الإلغاء يترك الحالة كما هي،
    /// والاختيار يعيد تحميل التقرير للطرف المحدد فقط.
    /// </summary>
    private async void btnPickParty_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            if (SelectedPartyType == "Customers")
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
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة اختيار الطرف في تقرير الأعمار المدينة");
            clsDialogs.Error("تعذر فتح قائمة الطرف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>«عرض الكل» — يُلغي تصفية الطرف ويعيد التقرير إلى جميع أطراف النوع المحدد.</summary>
    private void btnShowAllParties_Click(object? sender, EventArgs e)
    {
        _selectedPartyId = 0;
        _selectedPartyName = string.Empty;
        _UpdatePartyDisplay();
        _ = LoadReportAsync();
    }

    private async Task LoadReportAsync()
    {
        try
        {
            ShowLoading(true);
            string partyType = SelectedPartyType;
            int? partyId = _selectedPartyId > 0 ? _selectedPartyId : (int?)null;
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetAgingReportAsync(partyType, partyId, default);
            if (result.IsSuccess && result.Value != null)
            {
                var list = result.Value.ToList();
                _bindingSource.DataSource = list;
                UpdateSummary(list);
                FormatGrid();
            }
            else { clsDialogs.Error(result.Error ?? "تعذّر تحميل التقرير."); }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تحميل تقرير الأعمار المدينة"); clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل التقرير."); }
        finally { ShowLoading(false); }
    }

    private void UpdateSummary(List<AgingReportDto> list)
    {
        // RULE-N169 — العدّ بصيغة البيت الواحد (clsFormat) لا بـ ToString() محلي.
        lblRecordsCount.Text = clsFormat.Number(list.Count);
    }

    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;
        // RULE-N254 (§2.51) + G8-08 — «الرقم» = PartyId (المفتاح الموحّد للطرف من قاعدة البيانات) أول اليمين — من البيت الواحد (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "PartyId", "الرقم", 0);
        SetHeader("Name", "الاسم"); SetHeader("TotalBalance", "الرصيد الكلي"); SetHeader("Current", "الحالي");
        SetHeader("Days1To30", "1-30 يوم"); SetHeader("Days31To60", "31-60 يوم"); SetHeader("Days61To90", "61-90 يوم");
        SetHeader("Days90Plus", "أكثر من 90"); SetHeader("TotalDue", "المستحق");
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Money,
            "TotalBalance", "Current", "Days1To30", "Days31To60", "Days61To90", "Days90Plus", "TotalDue");
    }

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0) { clsDialogs.Warning("لا توجد بيانات للتصدير"); return; }
        try
        {
            using var dlg = new SaveFileDialog { Filter = "Excel Files (*.xlsx)|*.xlsx", FileName = $"الأعمار_المدينة_{DateTime.Now:yyyyMMdd}.xlsx" };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "تقرير الأعمار المدينة", dlg.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex) { Log.Error(ex, "خطأ في تصدير تقرير الأعمار المدينة"); clsDialogs.Error("حدث خطأ أثناء التصدير."); }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);

    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        _ = LoadReportAsync();
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        _ = ExportToExcelAsync();
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}
