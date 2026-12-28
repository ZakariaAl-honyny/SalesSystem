using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using System.Data;
using Serilog;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Screens.Customers.Forms;

/// <summary>
/// منتقي العميل — شاشة اختيار للقراءة تُفتح نمطياً وتُرجع <see cref="SelectedCustomer"/>
/// مع <see cref="DialogResult.OK"/> (RULE-N09 · RULE-N100).
/// </summary>
public partial class frmCustomerSelection : Form
{
    private readonly IServiceProvider? _serviceProvider;

    private DataTable? _customersTable;
    private DataView? _customersView;
    private bool _loadingBusy;   // حارس إعادة الدخول على التحميل (F5/Load/قائمة السياق)

    // TASK-069: وضع «اختيار عميل للبيع الآجل أو المختلط» — يُفعَّل عبر ConfigureForDeferredSale قبل ShowDialog.
    private bool _deferredSaleMode;
    private const string DeferredSaleTitle = "اختيار عميل للبيع الآجل أو المختلط";
    private const string DeferredSaleHint =
        "اختر حساب العميل الذي سيُسجَّل عليه باقي الفاتورة (بعد الدفعة النقدية إن وُجدت). ↓ انتقال إلى القائمة · Enter اختيار · Esc إلغاء · F5 تحديث";

    /// <summary>سجلات الخدمة الحقيقية — مصدر <see cref="SelectedCustomer"/> (لا يُبنى العميل من نص الشبكة).</summary>
    private readonly List<CustomerDto> _customers = [];

    /// <summary>العميل المختار — العقد الذي تقرأه الشاشات المستدعية (لا يُغيَّر).</summary>
    public CustomerDto? SelectedCustomer { get; private set; }

    /// <summary>RULE-N268 — حدث إرجاع الاختيار: يُطلق بالعميل المحمَّل كاملاً قبل إغلاق الحوار بـ<c>OK</c> (الخاصية <see cref="SelectedCustomer"/> باقية للتوافق الرجعي).</summary>
    public event DataBackEventHandler<CustomerDto>? DataBack;

    private ICustomerDesktopService Service
        => _serviceProvider!.GetRequiredService<ICustomerDesktopService>();

    public frmCustomerSelection()
    {
        InitializeComponent();

        // RULE-N40…RULE-N46 — تنقل وتحديد وتظليل الحقل النشط والأسهم.
        KeyboardHelper.WireEnterAsTab(this);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));   // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                    // RULE-N45
        KeyboardHelper.WireSearchToGrid(txtSearch, dgvCustomers);                    // ↓ من البحث إلى الشبكة

        // RULE-N43: «تحديد» معطّل بلا سطر محدد، و«مسح التصفية» معطّل ما لم توجد تصفية نشطة
        // (RULE-N148) — رماديان باهتان عند التعطيل.
        KeyboardHelper.WireButtonDisabledVisual(btnSelect, btnClearFilters);

        // RULE-N47: F5 تحديث. Enter/Esc يُديرهما AcceptButton/CancelButton ومعالج الشبكة — بلا تكرار.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F5, () => _LoadCustomers()));

        _UpdateButtonsState();
    }

    public frmCustomerSelection(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;

        // RULE-N63/RULE-N145: يتبنّى btnToggleFilters المُعلَن في المصمّم ويوصِّل طيّ التصفية + F9
        // وحفظ الحالة. آخر سطر في المُنشئ العام — الأداة null-safe (بلا حاوية يُلغى الحفظ فقط).
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    /// <summary>
    /// يُفعّل وضع «اختيار عميل للبيع الآجل أو المختلط» (TASK-069): عنوان وتلميح توضيحيان
    /// واستبعاد «عميل نقدي» من القائمة — يُستدعى قبل ShowDialog، ولا يغيّر السلوك الافتراضي إن لم يُستدعَ.
    /// </summary>
    public void ConfigureForDeferredSale()
    {
        _deferredSaleMode = true;
        _ApplyDeferredSaleTexts();
    }

    /// <summary>يطبّق عنوان/تلميح وضع الآجل المخزنين — بلا تأثير في الوضع الافتراضي.</summary>
    private void _ApplyDeferredSaleTexts()
    {
        if (!_deferredSaleMode) return;

        Text = DeferredSaleTitle;
        lblMode.Text = DeferredSaleTitle;
        lblHint.Text = DeferredSaleHint;
    }

    private void frmCustomerSelection_Load(object sender, EventArgs e)
    {
        _LoadCustomers();
        _ApplyDeferredSaleTexts();
        ApplyGreenTheme();

        // بعد الربط والثيم: ضبط ActiveControl هنا هو المسار الموثوق لبدء المؤشر في حقل التصفية،
        // لأن أول DataSource يُلغي أي تركيز سابق. الكتابة مقصودة — التحذير الموثَّق يخصّ **قراءة**
        // Form.ActiveControl كحارس (تُرجع الحاوية لا الحقل)، لا إسنادها.
        ActiveControl = txtSearch;   // المؤشر جاهز في حقل التصفية عند الفتح
        txtSearch.Focus();
    }

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — ينتهي بـ Apply(this) دائماً.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);                        // RULE-N53 — شريط العنوان
        GreenThemeHelper.ApplyGrid(dgvCustomers);
        lblRecordsCount.ForeColor = GreenThemeHelper.TextStrong;      // RULE-N53 — شريط الملخّص

        // RULE-N22/RULE-N52: سلوك شبكة العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvCustomers.ReadOnly = true;
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── التحميل ───────────────────────────────────────────────────────────────

    private async void _LoadCustomers()
    {
        if (_serviceProvider is null || _loadingBusy) return;
        _loadingBusy = true;

        try
        {
            Cursor = dgvCustomers.Cursor = Cursors.WaitCursor;
            var result = await Service.GetAllAsync();

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة العملاء. يرجى المحاولة مرة أخرى.");
                return;
            }

            _customers.Clear();

            // TASK-069: وضع البيع الآجل/المختلط يستبعد «عميل نقدي» — يُطبَّق على كل تحميل/F5.
            // TASK-070 (Minor): الحكم من البيت الواحد PaymentEntryHelper.IsCashCustomerName (RULE-N172).
            IEnumerable<CustomerDto> customers = result.Value;
            if (_deferredSaleMode)
                customers = customers.Where(c => !PaymentEntryHelper.IsCashCustomerName(c.Name));

            _customers.AddRange(customers);

            // تحرير الجداول السابقة قبل إعادة البناء: DataSource أولاً ثم العرض ثم الجدول.
            dgvCustomers.DataSource = null;
            _customersView?.Dispose();
            _customersView = null;
            _customersTable?.Dispose();
            _customersTable = null;

            _customersTable = new DataTable();
            _customersTable.Columns.Add("Id", typeof(int)).Caption = "رقم العميل";
            _customersTable.Columns.Add("Name", typeof(string)).Caption = "اسم العميل";
            _customersTable.Columns.Add("Phone", typeof(string)).Caption = "رقم الهاتف";
            _customersTable.Columns.Add("Email", typeof(string)).Caption = "البريد الإلكتروني";

            foreach (var c in _customers)
                _customersTable.Rows.Add(c.Id, c.Name, c.Phone ?? string.Empty, c.Email ?? string.Empty);

            _customersView = new DataView(_customersTable);
            dgvCustomers.DataSource = _customersView;

            // تعريب عناوين الأعمدة ضماناً لعدم ظهور أسماء الحقول الإنجليزية (L-20)
            if (dgvCustomers.Columns.Contains("Id")) dgvCustomers.Columns["Id"]!.HeaderText = "رقم العميل";
            if (dgvCustomers.Columns.Contains("Name")) dgvCustomers.Columns["Name"]!.HeaderText = "اسم العميل";
            if (dgvCustomers.Columns.Contains("Phone")) dgvCustomers.Columns["Phone"]!.HeaderText = "رقم الهاتف";
            if (dgvCustomers.Columns.Contains("Email")) dgvCustomers.Columns["Email"]!.HeaderText = "البريد الإلكتروني";

            _ApplyFilter();   // يحترم نص البحث المكتوب قبل التحديث
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل قائمة العملاء");
            clsDialogs.Error("تعذر تحميل قائمة العملاء. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            _loadingBusy = false;
            Cursor = dgvCustomers.Cursor = Cursors.Default;
            _UpdateButtonsState();
        }
    }

    // ── البحث الفوري (RULE-N24/RULE-N59/RULE-N60) ────────────────────────────

    private void txtSearch_TextChanged(object sender, EventArgs e) => _ApplyFilter();

    /// <summary>Enter في حقل البحث = اختيار أفضل نتيجة فوراً (RULE-N42/RULE-N47).</summary>
    private void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;
        _SelectCurrent();
    }

    /// <summary>
    /// التصفية الفورية (RULE-N59) + عدّ النتائج (RULE-N61) + آلة حالة «مسح التصفية» (RULE-N148).
    /// لا تُعيد التحميل ولا تلمس التحديد — تعمل على <see cref="_customersView"/> القائم.
    /// </summary>
    private void _ApplyFilter()
    {
        // RULE-N148: مفعّل فقط عند وجود تصفية نشطة — يُحدَّث في كل تغيير وقبل أي خروج مبكر.
        btnClearFilters.Enabled = !string.IsNullOrWhiteSpace(txtSearch.Text);

        if (_customersView is null)
        {
            lblRecordsCount.Text = $"النتائج: {clsFormat.Number(0)}";
            return;
        }

        string search = txtSearch.Text.Trim();

        // القيمة تُهرَّب عبر RowFilterHelper — لا إدراج خام في RowFilter.
        _customersView.RowFilter = string.IsNullOrEmpty(search)
            ? string.Empty
            : RowFilterHelper.Like("Name", search) + " OR " + RowFilterHelper.Like("Phone", search);

        lblNoData.Visible = _customersView.Count == 0;
        lblRecordsCount.Text = $"النتائج: {clsFormat.Number(_customersView.Count)}";
        _UpdateButtonsState();
    }

    /// <summary>
    /// «مسح التصفية» يمسح أداة التصفية وحدها ثم يُعيد التصفية فوراً (RULE-N148):
    /// بلا إعادة تحميل للبيانات وبلا تغيير للسطر المحدد — الاحترام الكامل لباقي حالة الشاشة.
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        if (txtSearch.TextLength == 0) return;

        txtSearch.Clear();   // TextChanged ⇒ _ApplyFilter (تصفية فورية بلا تحميل)
        txtSearch.Focus();
    }

    // ── الاختيار ─────────────────────────────────────────────────────────────

    private void dgvCustomers_SelectionChanged(object sender, EventArgs e) => _UpdateButtonsState();

    private void dgvCustomers_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;   // يمنع تنفيذ AcceptButton مرة ثانية
        _SelectCurrent();
    }

    private void dgvCustomers_DoubleClick(object sender, EventArgs e) => _SelectCurrent();

    private void btnSelect_Click(object sender, EventArgs e) => _SelectCurrent();

    /// <summary>آلة حالة الأزرار (RULE-N43).</summary>
    private void _UpdateButtonsState()
    {
        btnSelect.Enabled = dgvCustomers.CurrentRow is not null && dgvCustomers.Rows.Count > 0;
    }

    /// <summary>
    /// يُرجع <c>CustomerDto</c> الحقيقي القادم من الخدمة — لا نسخة مبنيّة من نص الشبكة،
    /// فيبقى حدّ الدين والرصيد كما هي في قاعدة البيانات.
    /// </summary>
    private void _SelectCurrent()
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is not DataRowView row) return;

        if (row["Id"] is not int id || id <= 0) return;

        // لا يُبنى العميل من نص الشبكة: لو غاب سجل الخدمة نرفض التحديد برسالة عربية صريحة (لا نجاح كاذب).
        CustomerDto? customer = _customers.Find(c => c.Id == id);
        if (customer is null)
        {
            clsDialogs.Warning("تعذر جلب بيانات العميل المحدد. حدّث القائمة (F5) ثم أعد المحاولة.");
            return;
        }

        SelectedCustomer = customer;
        DataBack?.Invoke(this, customer);   // RULE-N268 — الكائن المحمَّل كاملاً قبل الإغلاق

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── Context Menu (RULE-N23) ───────────────────────────────────────────────

    /// <summary>
    /// «اختيار» من قائمة السياق تستدعي نفس زر «تحديد» (نفس مسار النقر المزدوج/Enter)
    /// ولا تُنفَّذ إن كان الزر معطّلاً — بلا أي منطق مكرر (RULE-N23).
    /// </summary>
    private void cmsSelect_Click(object? sender, EventArgs e)
    {
        if (btnSelect.Enabled) btnSelect.PerformClick();
    }

    /// <summary>«تحديث» من قائمة السياق تستدعي نفس معالج F5 الموجود في الشاشة (RULE-N23/RULE-N47).</summary>
    private void cmsRefresh_Click(object? sender, EventArgs e) => _LoadCustomers();

    /// <summary>تُلغى القائمة عند عدم وجود سطر محدد في الشبكة (RULE-N23).</summary>
    private void cmsRows_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (dgvCustomers.CurrentRow?.DataBoundItem is not DataRowView)
        {
            e.Cancel = true;
            return;
        }

        cmsSelect.Enabled = btnSelect.Enabled;
    }
}
