using System.Data;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common.Helpers;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Screens.Customers.Forms;

/// <summary>
/// النموذج المرجعي (Master Form) لدليل العملاء.
/// يجمع: بحث فوري + شبكة + نموذج إدخال/تعديل في شاشة واحدة،
/// ويعتمد على <c>_editId</c> (null = إضافة، &gt; 0 = تعديل).
/// </summary>
public partial class frmCRUDCustomerMaster : Form
{
    private readonly IServiceProvider _serviceProvider;

    private ICustomerDesktopService CustomerService => _serviceProvider.GetRequiredService<ICustomerDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    // ── State ────────────────────────────────────────────────────────────────
    private readonly Dictionary<int, CustomerDto> _customersById = new();
    private DataTable _customersTable = new();
    private DataView _customersView = new();

    /// <summary>null = إضافة عميل جديد، &gt; 0 = تعديل عميل قائم.</summary>
    private int? _editId;

    /// <summary>هل يوجد إجراء غير متزامن قيد التنفيذ؟ (يمنع تكرار النقر ويُعطّل أزرار الإجراءات مؤقتاً).</summary>
    private bool _actionButtonsBusy;

    /// <summary>هل قراءة قائمة العملاء قيد التنفيذ؟ (حارس إعادة الدخول لزر «تحديث» — F5).</summary>
    private bool _isLoadingCustomers;

    /// <summary>
    /// حالة الشاشة (آلة الحالة): تبدأ دائماً بوضع العرض <see cref="EntryMode.Browsing"/>
    /// حيث كل حقول الإدخال **معطّلة**، ولا تُفعَّل إلا بزر «جديد» أو باختيار سجل من الشبكة (RULE-N149).
    /// </summary>
    private EntryMode _mode = EntryMode.Browsing;

    /// <summary>نص شريط العنوان الأساسي، تُضاف إليه لاحقة الوضع الحالي.</summary>
    private const string FormTitle = "(( دليل العملاء ))";

    /// <summary>أوضاع شاشة الإدخال — آلة الحالة التي تحكم تفعيل الحقول والأزرار (RULE-N43/RULE-N44).</summary>
    private enum EntryMode
    {
        /// <summary>عرض فقط: كل حقول الإدخال معطّلة حتى يضغط المستخدم «جديد» أو يحدّد سجلاً (RULE-N149).</summary>
        Browsing,

        /// <summary>إضافة سجل جديد: الحقول مفعّلة وزر «إضافة» متاح فقط.</summary>
        Adding,

        /// <summary>تعديل سجل محدد: الحقول مفعّلة وأزرار «تعديل/حذف» متاحة.</summary>
        Editing
    }

    /// <summary>منشئ التصميم — يستخدمه مصمم Visual Studio فقط (بدون خدمات DI).</summary>
    private frmCRUDCustomerMaster()
    {
        InitializeComponent();
    }

    public frmCRUDCustomerMaster(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
        // RULE-N191 — Enter داخل لوحة المحرر يتبع ترتيب العرض (صفاً صفاً من اليمين لليسار) ثم يُسلِّم التركيز لزر الوضع.
        KeyboardHelper.WireEnterAsTab(pnlFields, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // لون الحقل النشط حيّاً من اللوحة (RULE-N46 + RULE-N54b)
        KeyboardHelper.WireArrowNavigation(this); // أسهم RTL: يمين=رجوع، يسار=تالي

        // أزرار الوضع (إضافة/تعديل/حذف/إعادة تنشيط/مسح التصفية) تتغير حالة تفعيلها،
        // لذا نحتاج مظهراً رمادياً واضحاً عند التعطيل — ومنها «بطاقة» و«بحث عن عميل» (F-002).
        KeyboardHelper.WireButtonDisabledVisual(btnSave, btnEdit, btnDelete, btnReactivate, btnClearFilters,
            btnShowCard, btnFindCustomer); // RULE-N43

        // الاختصارات الموحّدة (RULE-N47): F2 جديد · F5 تحديث · Delete تعطيل · Esc إلغاء/مسح التصفية.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Delete, _GlobalDelete),
            (Keys.Escape, _GlobalEscape));

        // Enter = الزر الأساسي للوضع الحالي: عرض ⇒ «جديد» · إضافة ⇒ «إضافة/حفظ» · تعديل ⇒ «تعديل» (RULE-N147).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + ومضة رفض عند مغادرة حقل مطلوب فارغ.
        // ملاحظة إلزامية (RULE-N183): هذا الاستدعاء بعد WireFocusHighlight أعلاه لأن ترتيب اشتراك Leave يحسم مَن يرسم الخلفية أخيراً.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtName, "اسم العميل مطلوب"));

        // RULE-N97: التفقيط الحيّ (تلميح) على الحقل المالي — حد الائتمان.
        LiveTafqeetHelper.Attach(liveTip,
            (numCreditLimit, "حد الائتمان", LiveTafqeetHelper.ReadMode.Money));

        // RULE-N60: أدوات التصفية تُقرأ بالمؤشر — «الحالة: الكل» و«تصفية بـ: الاسم» افتراضياً.
        cbStatus.SelectedIndex = 0;
        // البحث المباشر يشمل الاسم والهاتف والبريد ورقم العميل معاً (L-07)

        // RULE-N63/RULE-N145: يتبنّى btnToggleFilters المُعلَن في المصمّم — آخر سطر دائماً.
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── Global Shortcuts ──────────────────────────────────────────────────────

    /// <summary>Delete: تعطيل السجل المحدد — يُتجاهل أثناء الكتابة داخل أي حقل إدخال.</summary>
    private void _GlobalDelete()
    {
        if (KeyboardHelper.IsTextInputFocused(this)) return;
        if (btnDelete.Enabled) btnDelete.PerformClick();
    }

    /// <summary>Esc: مسح كل التصفية إن كان المؤشر داخل صندوق التصفية، وإلا إلغاء النموذج (RULE-N47).</summary>
    private void _GlobalEscape()
    {
        if (_actionButtonsBusy || _isLoadingCustomers) return;   // لا يُفرَّغ المحرر بـEsc أثناء حفظ/حذف/إعادة تنشيط/تحميل جارٍ

        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        _ResetForm();
    }

    // ── Theme ─────────────────────────────────────────────────────────────────

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستدعى أخيراً بعد ThemeHelper ليردّ الألوان.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvCustomers);
        lblSummary.ForeColor = GreenThemeHelper.TextStrong;   // RULE-N53

        // RULE-N22/RULE-N52: سلوك شبكة العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvCustomers.ReadOnly = true;
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── Validation ────────────────────────────────────────────────────────────

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى إعداداتها الافتراضية (RULE-N148):
    /// أدوات التصفية ← الدلائل (لا توجد قوائم مساندة في هذه الشاشة) ← العملاء ← المحرر ووضع العرض.
    /// </summary>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        // حارس إعادة الدخول (F5): لا تحديث أثناء إجراء غير متزامن أو تحميل جارٍ — خروج صامت.
        if (_actionButtonsBusy || _isLoadingCustomers) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            _ClearFilterInputs();        // التصفية تعود للافتراضي
            await _LoadCustomersAsync(); // إعادة قراءة العملاء (يعيد تطبيق التصفية والملخّص)
            _ResetForm();                // تفريغ المحرر + وضع العرض + الحقول معطّلة
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث البيانات");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ── Form Load ─────────────────────────────────────────────────────────────

    private async void frmCustomerMaster_Load(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            await _LoadCustomersAsync();
            _ResetForm();
            ApplyGreenTheme();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل دليل العملاء");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ── Data Loading ──────────────────────────────────────────────────────────

    private async Task _LoadCustomersAsync()
    {
        _isLoadingCustomers = true;

        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Phone", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("CreditLimit", typeof(decimal));
        table.Columns.Add("CurrentBalance", typeof(decimal));
        table.Columns.Add("IsActive", typeof(bool));
        table.Columns.Add("CreatedByUserName", typeof(string));
        table.Columns.Add("UpdatedByUserName", typeof(string));

        try
        {
            var result = await CustomerService.GetAllAsync(includeInactive: true);

            if (result.IsSuccess && result.Value != null)
            {
                // RULE-N90/N92: تُستبدل الذاكرة المحلية **بعد** نجاح القراءة فقط. مسحها قبل التحقق
                // من النتيجة كان يُفقد حالة التنشيط الحقيقية عند فشل التحميل، فيقرأ «تعديل» اللاحق
                // IsActive = false (لأن السجل لم يبقَ في الذاكرة) ويُعطّل العميل صامتاً.
                _customersById.Clear();

                foreach (var c in result.Value)
                {
                    _customersById[c.Id] = c;
                    table.Rows.Add(
                        c.Id,
                        c.Name,
                        c.Phone ?? "",
                        c.Email ?? "",
                        c.CreditLimit,
                        c.CurrentBalance,
                        c.IsActive,
                        c.CreatedByUserName ?? "",
                        c.UpdatedByUserName ?? "");
                }

                // فشل القراءة لا يُفرّغ الشبكة: الجدول والربط يُستبدلان في فرع النجاح فقط،
                // فيبقى الجدول السابق مع _customersById القديمة (حالة متسقة) عند الفشل.
                _customersTable = table;
                _customersView = new DataView(_customersTable);
                dgvCustomers.DataSource = _customersView;
                _ApplyGridHeaders();
                _ApplyFilter();
                _ApplyRowColoring();
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة العملاء.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل قائمة العملاء");
            clsDialogs.Error("تعذر تحميل قائمة العملاء. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isLoadingCustomers = false;
        }
    }

    /// <summary>
    /// عناوين أعمدة الشبكة بالعربية.
    /// لا تُعرض <c>DataColumn.Caption</c> عند الربط بـ <see cref="DataView"/>،
    /// لذا تُضبط <c>HeaderText</c> صراحةً لكل عمود ظاهر بعد إسناد <c>DataSource</c>.
    /// </summary>
    private void _ApplyGridHeaders()
    {
        foreach (DataGridViewColumn column in dgvCustomers.Columns)
        {
            column.HeaderText = column.DataPropertyName switch
            {
                "Id" => "رقم العميل",
                "Name" => "اسم العميل",
                "Phone" => "الهاتف",
                "Email" => "البريد",
                "CreditLimit" => "حد الائتمان",
                "IsActive" => "نشط",
                "CreatedByUserName" => "أنشأه",
                "UpdatedByUserName" => "آخر تعديل",
                _ => column.HeaderText
            };
        }

        // عمود الرصيد الحالي: يُستخدم في التصفية والملخص فقط ولا يُعرض في الشبكة (RULE-N60).
        if (dgvCustomers.Columns["CurrentBalance"] is { } balanceColumn)
        {
            balanceColumn.HeaderText = "الرصيد الحالي";
            balanceColumn.Visible = false;
        }

        // حد الائتمان مبلغ مالي ⇒ نمط المبالغ الحيّ من البيت الواحد (لا صيغة مكتوبة يدوياً — RULE-N169).
        if (dgvCustomers.Columns["CreditLimit"] is { } creditLimitColumn)
            creditLimitColumn.DefaultCellStyle.Format = clsFormat.MoneyPattern;
    }

    private void _ApplyRowColoring()
    {
        GridRowHelper.ApplyInactiveRowStyle(dgvCustomers, "IsActive");
    }

    // ── Search / Filter (DataView.RowFilter) ──────────────────────────────────

    private void txtSearch_TextChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void chkShowInactive_CheckedChanged(object? sender, EventArgs e)
    {
        if (chkShowInactive.Checked && cbStatus is not null && cbStatus.SelectedIndex != 0)
        {
            cbStatus.SelectedIndex = 0; // «الكل» تلقائياً ليظهر غير النشط فوراً (L-15)
            return;
        }

        _ApplyFilter();
    }

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void chkOnlyWithBalance_CheckedChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void chkOnlyOverLimit_CheckedChanged(object? sender, EventArgs e) => _ApplyFilter();

    /// <summary>Enter يطبّق التصفية فوراً · Esc يمسح كل أدوات التصفية (RULE-N59).</summary>
    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            _ApplyFilter();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
        else if (e.KeyCode == Keys.Escape)
        {
            _ClearAllFilters();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    /// <summary>
    /// «مسح التصفية» — يمسح **أدوات التصفية فقط** ويعيد الشبكة إلى وضعها الافتراضي،
    /// بلا إعادة تحميل ولا لمس للمحرر (RULE-N148). «تحديث» هو المسؤول عن إعادة تحميل البيانات.
    /// </summary>
    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearAllFilters();
        txtSearch.Focus();
    }

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح التصفية» و«تحديث».</summary>
    private void _ClearFilterInputs()
    {
        txtSearch.Clear();
        cbStatus.SelectedIndex = 0;
        chkShowInactive.Checked = false;
        chkOnlyWithBalance.Checked = false;
        chkOnlyOverLimit.Checked = false;
    }

    /// <summary>يمسح كل أدوات التصفية ويعيد الشبكة إلى حالتها الافتراضية (RULE-N59).</summary>
    private void _ClearAllFilters()
    {
        _ClearFilterInputs();

        _ApplyFilter();
    }

    /// <summary>RULE-N43: زر «مسح التصفية» مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtSearch.Text)
            || cbStatus.SelectedIndex != 0
            || chkShowInactive.Checked
            || chkOnlyWithBalance.Checked
            || chkOnlyOverLimit.Checked;
    }

    /// <summary>
    /// التصفية الفورية (RULE-N59/N60): كل الحالات تُبنى من أسماء أعمدة معروفة،
    /// والاختيار يُقرأ بالمؤشر لا بالنص العربي، والقيمة تُهرَّب قبل بنائها في RowFilter.
    /// </summary>
    private void _ApplyFilter()
    {
        if (_customersView is null || _customersView.Table is null) return;
        if (txtSearch is null || cbStatus is null
            || chkShowInactive is null || chkOnlyWithBalance is null || chkOnlyOverLimit is null)
            return;

        string text = txtSearch.Text.Trim();

        var conditions = new List<string>();

        // ── الحالة: الكل / نشط / معطّل (cbStatus بالمؤشر) ──
        switch (cbStatus.SelectedIndex)
        {
            case 1: // نشط
                conditions.Add("IsActive = true");
                break;

            case 2: // معطّل — يُظهر المعطّل حتى لو لم يُفعَّل «عرض غير النشط»
                conditions.Add("IsActive = false");
                break;

            default: // الكل — يبقى «عرض غير النشط» هو الحاكم كما كان
                if (!chkShowInactive.Checked)
                    conditions.Add("IsActive = true");
                break;
        }

        // ── البحث النصي المباشر: الاسم أو الهاتف أو البريد أو الرقم (L-07) ──
        if (text.Length > 0)
            conditions.Add("(" + RowFilterHelper.Like("Name", text)
                           + " OR " + RowFilterHelper.Like("Phone", text)
                           + " OR " + RowFilterHelper.Like("Email", text)
                           + " OR CONVERT(Id, 'System.String') LIKE '%" + RowFilterHelper.Escape(text) + "%')");

        // ── مربعات الاختيار المالية ──
        if (chkOnlyWithBalance.Checked)
            conditions.Add("CurrentBalance <> 0");

        if (chkOnlyOverLimit.Checked)
            // «تجاوز حد الائتمان» = ذو حد فعلي (CreditLimit > 0) ورصيد مدين (CurrentBalance > 0) يتجاوزه
            // — نفس معنى CustomerDto.HasCreditLimit و CustomerFinancialBalanceDto.ResolveBalanceStatus.
            conditions.Add("CurrentBalance > 0 AND CreditLimit > 0 AND CurrentBalance > CreditLimit");

        // RULE-N60: القيمة مُهرَّبة، وإن فشل بناء الصيغة تُترك التصفية السابقة كما هي (لا سقوط إلى «بلا تصفية»).
        try
        {
            _customersView.RowFilter = conditions.Count > 0 ? string.Join(" AND ", conditions) : "";
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تطبيق تصفية دليل العملاء — أُبقيت التصفية السابقة كما هي");
        }

        _ApplyRowColoring();
        _UpdateSummary();
        _UpdateClearFiltersState();   // RULE-N43: حالة «مسح التصفية» تتبع وجود تصفية نشطة
        _ToggleEmptyState();
    }

    /// <summary>
    /// شريط الملخص (RULE-N61): المعروض من الإجمالي + النشط/المعطّل + إجمالي المديونية
    /// + عدد المتجاوزين لحدّ الائتمان، ويُعاد حسابه بعد كل تصفية وكل تحميل.
    /// </summary>
    private void _UpdateSummary()
    {
        if (lblSummary is null || _customersView?.Table is null) return;

        int total = _customersTable.Rows.Count;
        int shown = _customersView.Count;

        int active = 0, inactive = 0, overLimit = 0;
        decimal balance = 0m;

        foreach (DataRowView row in _customersView)
        {
            if (row["IsActive"] is bool isActive && isActive) active++;
            else inactive++;

            decimal current = _AsDecimal(row["CurrentBalance"]);
            if (current != 0m) balance += current;

            // «تجاوز حد الائتمان» = رصيد مدين (CurrentBalance > 0) + حد فعلي (CreditLimit > 0) وتجاوزه
            // (نفس قاعدة CustomerDto.HasCreditLimit / ResolveBalanceStatus — بلا عملاء بلا حد).
            decimal creditLimit = _AsDecimal(row["CreditLimit"]);
            if (current > 0m && creditLimit > 0m && current > creditLimit) overLimit++;
        }

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — نشط: {clsFormat.Number(active)} · معطّل: {clsFormat.Number(inactive)} · " +
            $"المديونية: {clsFormat.Money(balance)} · تجاوزوا الحد: {clsFormat.Number(overLimit)}";
    }

    private static decimal _AsDecimal(object? value) => value is decimal d ? d : 0m;

    // ── Grid Selection ────────────────────────────────────────────────────────

    private async void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        try
        {
            if (e.RowIndex < 0) return;
            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is not DataRowView row) return;
            if (row["Id"] is not int id || id <= 0) return;

            await _FillFormAsync(id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار عميل من الشبكة");
            clsDialogs.Error("تعذر عرض بيانات العميل المحدد. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// RULE-N23: يتم تحديد السطر بالنقر بالزر الأيمن قبل فتح قائمة السياق.
    /// تعبئة المحرر تتم مرة واحدة عبر <c>CellClick</c> (النقر الأيمن يرفعه أيضاً) فلا نداء مزدوج لـ <c>_FillFormAsync</c>.
    /// </summary>
    private void dgvCustomers_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

        try
        {
            dgvCustomers.CurrentCell = dgvCustomers.Rows[e.RowIndex].Cells[e.ColumnIndex];
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديد عميل من الشبكة بالزر الأيمن");
        }
    }

    /// <summary>RULE-N23: النقر المزدوج ينقل المؤشر إلى أول حقل قابل للتعديل في السجل المحدد.</summary>
    private void dgvCustomers_DoubleClick(object? sender, EventArgs e)
    {
        if (_editId is null) return;

        txtName.Focus();
        txtName.SelectAll();
    }

    // ── Context Menu (RULE-N23) ───────────────────────────────────────────────

    /// <summary>RULE-N23: عناصر القائمة تستدعي نفس أزرار الشاشة — لا منطق مكرر.</summary>
    private void cmsEdit_Click(object? sender, EventArgs e)
    {
        if (btnEdit.Enabled) btnEdit.PerformClick();
    }

    private void cmsDelete_Click(object? sender, EventArgs e)
    {
        if (btnDelete.Enabled) btnDelete.PerformClick();
    }

    private void cmsReactivate_Click(object? sender, EventArgs e)
    {
        if (btnReactivate.Enabled) btnReactivate.PerformClick();
    }

    private void cmsRefresh_Click(object? sender, EventArgs e) => btnRefresh.PerformClick();

    /// <summary>F-002: «بطاقة العميل» من قائمة السياق = نفس زر «بطاقة» — مسار واحد بلا تكرار (RULE-N169).</summary>
    private void cmsShowCard_Click(object? sender, EventArgs e) => btnShowCard.PerformClick();

    /// <summary>F-002: «بحث وتصفية عن عميل» من قائمة السياق = نفس زرّه — مسار واحد بلا تكرار (RULE-N169).</summary>
    private void cmsFindCustomer_Click(object? sender, EventArgs e) => btnFindCustomer.PerformClick();

    private void cmsExport_Click(object? sender, EventArgs e) => _ExportGridToExcel();

    /// <summary>
    /// حالة عناصر القائمة عند الفتح (RULE-N43/RULE-N92): تُقرأ من السطر الحالي في الشبكة
    /// — التعديل لسجل محدد، والتعطيل للنشط فقط، وإعادة التنشيط للمعطّل فقط.
    /// </summary>
    private void cmsGrid_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        bool hasRow = dgvCustomers.CurrentRow?.DataBoundItem is DataRowView;

        bool isActive = hasRow
            && GridRowHelper.GetBool(dgvCustomers.CurrentRow, "IsActive");

        cmsEdit.Enabled = hasRow;
        cmsDelete.Enabled = hasRow && isActive;
        cmsReactivate.Enabled = hasRow && !isActive;
        cmsRefresh.Enabled = true;
        cmsExport.Enabled = _customersView is { Count: > 0 };

        // F-002: «بطاقة العميل» مثل زر «بطاقة» (تعرض السجل المحدد) و«بحث وتصفية عن عميل» مثل زرّه
        // (منتقٍ مستقل) — الحالة تُقرأ من الزرّين ولا تُكرَّر (RULE-N169 / RULE-N150).
        cmsShowCard.Enabled = btnShowCard.Enabled;
        cmsFindCustomer.Enabled = btnFindCustomer.Enabled;
    }

    /// <summary>تصدير الشبكة الحالية إلى Excel عبر <see cref="ExportHelper"/> الموحّد.</summary>
    private void _ExportGridToExcel()
    {
        if (_customersView is null || _customersView.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "ملف Excel (*.xlsx)|*.xlsx",
            FileName = $"دليل العملاء {DateTime.Now:yyyy-MM-dd}.xlsx",
            Title = "تصدير دليل العملاء"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            ExportHelper.ExportToExcel(dgvCustomers, "العملاء", dialog.FileName);

            clsDialogs.Success("تم تصدير البيانات بنجاح.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تصدير دليل العملاء إلى Excel");
            clsDialogs.Error("تعذر تصدير البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>RULE-N22: سطر «لا توجد بيانات» يُعرض فوق الشبكة عند فراغ نتيجة التصفية.</summary>
    private void _ToggleEmptyState()
    {
        if (lblEmptyState is null) return;

        bool isEmpty = _customersView?.Table is null || _customersView.Count == 0;

        lblEmptyState.Visible = isEmpty;

        if (isEmpty) lblEmptyState.BringToFront();
    }

    private async Task _FillFormAsync(int customerId)
    {
        bool inMemory = _customersById.TryGetValue(customerId, out var c);
        bool loadFailed = false;

        // تحديث البيانات من الخدمة، مع الاعتماد على الذاكرة المحلية عند التعذر.
        // عند غياب المدخل عن الذاكرة (مثلاً فشل إعادة التحميل بعد حفظ ناجح) نعتمد على النسخة
        // الحقيقية من الخدمة ونبني الحالة منها — لا عودة مبكرة تُترك المحرر على حالة قديمة.
        try
        {
            var fresh = await CustomerService.GetByIdAsync(customerId);
            if (fresh.IsSuccess && fresh.Value != null)
                c = fresh.Value;
            else
                loadFailed = true;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تحديث بيانات العميل {CustomerId} من الخدمة", customerId);
            loadFailed = true;
        }

        // فشل الجلب مع غياب الكاش: لا صمت — رسالة للمستخدم قبل الخروج حتى لا يبقى المحرر على سجل سابق.
        if (loadFailed && !inMemory)
        {
            clsDialogs.Warning("تعذر تحميل بيانات العميل من الخدمة. يرجى التحديث والمحاولة مرة أخرى.");
            return;
        }

        if (c is null) return;

        _FillEditorFrom(c);
    }

    /// <summary>
    /// RULE-N268 — تعبئة المحرر من الكائن المحمَّل الوارد (بلا قراءة ثانية من الخدمة):
    /// يضبط وضع التعديل ويضمن وجود السجل في الذاكرة المحلية ثم يملأ الحقول ويطبّق آلة الحالة.
    /// </summary>
    private void _FillEditorFrom(CustomerDto c)
    {
        _editId = c.Id;
        _mode = EntryMode.Editing;   // RULE-N44: اختيار سجل من الشبكة = وضع التعديل

        // ضمان أن حالة التنشيط المحسوبة للأزرار مأخوذة من أحدث نسخة من السجل.
        _customersById[c.Id] = c;

        txtId.Text = c.Id.ToString();
        txtName.Text = c.Name;
        txtPhone.Text = c.Phone ?? "";
        txtEmail.Text = c.Email ?? "";
        txtAddress.Text = c.Address ?? "";
        numCreditLimit.Value = NumericInputHelper.Clamp(numCreditLimit, c.CreditLimit);
        txtNotes.Text = c.Notes ?? "";

        // بعد تعبئة الحقول: تفعيلها + ضبط الأزرار + تحديث شريط الوضع (حالة واحدة مركزية).
        _ApplyModeState();
    }

    // ── Actions state (RULE-N43 / RULE-N44 / RULE-N92 / RULE-N150) ─────────────

    /// <summary>
    /// آلة الحالة المركزية للشاشة: تفعيل/تعطيل حقول الإدخال، وحالة كل زر، ونص شريط الوضع، والزر الافتراضي.
    /// تُستدعى بعد **كل** انتقال حالة: تحميل · «جديد» · اختيار سجل · حفظ ناجح · تعطيل · إعادة تنشيط ·
    /// «تحديث» · Esc (RULE-N150) — ولا تُضبط حالة أي زر أو حقل خارجها.
    /// </summary>
    private void _ApplyModeState()
    {
        bool editingSession = _mode != EntryMode.Browsing;

        if (!editingSession) RequiredFieldHelper.Clear(this);   // وضع العرض: لا علامات على حقول معطّلة

        _SetEditorEnabled(editingSession);

        bool hasSelection = _editId.HasValue;
        // لا زر إجراء على سجل غائب عن الذاكرة: التعديل/التعطيل/إعادة التنشيط تتطلب مدخلاً حقيقياً.
        bool hasMemoryRecord = false;
        bool isActive = false;
        if (hasSelection && _customersById.TryGetValue(_editId!.Value, out var customer))
        {
            hasMemoryRecord = true;
            isActive = customer.IsActive;
        }

        // آلة حالة الأزرار (RULE-N43): «جديد/تحديث/خروج» · «إضافة» في وضع الإضافة فقط ·
        // «تعديل/تعطيل» عند وجود سجل محدد نشط · «إعادة تنشيط» للسجل المعطّل فقط (RULE-N92) —
        // وكلها تتعطّل مؤقتاً أثناء إجراء غير متزامن (_actionButtonsBusy).
        btnNew.Enabled = !_actionButtonsBusy;
        btnRefresh.Enabled = !_actionButtonsBusy;
        btnClose.Enabled = !_actionButtonsBusy;

        btnSave.Enabled = _mode == EntryMode.Adding && !_actionButtonsBusy;
        btnEdit.Enabled = _mode == EntryMode.Editing && hasMemoryRecord && !_actionButtonsBusy;
        btnDelete.Enabled = _mode == EntryMode.Editing && hasMemoryRecord && isActive && !_actionButtonsBusy;
        btnReactivate.Enabled = _mode == EntryMode.Editing && hasMemoryRecord && !isActive && !_actionButtonsBusy;

        // F-002: «بطاقة» تحتاج سجلاً محدداً — التفعيل هنا وحده (RULE-N150: لا يُضبط Enabled في معالج).
        btnShowCard.Enabled = hasSelection && !_actionButtonsBusy;

        // F-002: «بحث عن عميل» متاح دائماً ما لم يكن هناك إجراء غير متزامن جارٍ.
        btnFindCustomer.Enabled = !_actionButtonsBusy;

        _UpdateModeHeader();   // RULE-N44

        // RULE-N147: Enter يُنفِّذ الزر الأساسي للوضع الحالي (ويُبرزه كزر افتراضي للشاشة).
        AcceptButton = _PrimaryActionButton();
    }

    /// <summary>
    /// الزر الأساسي للوضع الحالي (RULE-N147): عرض ⇒ «جديد» · إضافة ⇒ «إضافة/حفظ» · تعديل ⇒ «تعديل».
    /// يُقرأ عند كل ضغطة Enter وعند كل انتقال حالة.
    /// </summary>
    private Button? _PrimaryActionButton() => _mode switch
    {
        EntryMode.Adding => btnSave,
        EntryMode.Editing => btnEdit,
        _ => btnNew
    };

    /// <summary>حقول المحرر التي تُعطَّل في وضع العرض وتُفعَّل عند «جديد» أو عند تحديد سجل.</summary>
    private Control[] _EditorInputs() => new Control[]
    {
        txtName, txtPhone, txtEmail, txtAddress, txtNotes, numCreditLimit
    };

    /// <summary>تفعيل أو تعطيل كل حقول المحرر دفعة واحدة (txtId يبقى للقراءة دائماً).</summary>
    private void _SetEditorEnabled(bool enabled)
    {
        foreach (var input in _EditorInputs())
            input.Enabled = enabled;
    }

    /// <summary>
    /// شريط الوضع (RULE-N44): «وضع العرض» افتراضياً · «إضافة عميل جديد» · «تعديل عميل: &lt;الاسم&gt;».
    /// </summary>
    private void _UpdateModeHeader()
    {
        lblMode.Text = _mode switch
        {
            EntryMode.Adding => $"{FormTitle} — إضافة عميل جديد",
            EntryMode.Editing => $"{FormTitle} — تعديل عميل: {txtName.Text.Trim()}",
            _ => $"{FormTitle} — وضع العرض"
        };
    }

    // ── Reset / New entry ─────────────────────────────────────────────────────

    /// <summary>
    /// إعادة الشاشة إلى **وضع العرض** (الحالة الافتراضية): تفريغ الحقول، تعطيل كل حقول الإدخال،
    /// وإتاحة «جديد/تحديث/خروج» فقط (RULE-N149).
    /// </summary>
    private void _ResetForm()
    {
        _editId = null;
        _mode = EntryMode.Browsing;

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);   // وضع العرض: لا علامة مطلوب على حقل معطّل

        txtId.Clear();
        txtName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        txtNotes.Clear();
        numCreditLimit.Value = 0;

        dgvCustomers.ClearSelection();

        _ApplyModeState();   // الحقول معطّلة + «جديد/تحديث/خروج» فقط + شريط الوضع = وضع العرض
        btnNew.Focus();
    }

    /// <summary>
    /// بدء إدخال عميل جديد (زر «جديد» / F2): تفريغ الحقول ثم **تفعيلها** وتحويل شريط الوضع
    /// إلى «إضافة عميل جديد» (RULE-N151).
    /// </summary>
    private void _StartNewEntry()
    {
        _ResetForm();

        _mode = EntryMode.Adding;
        _ApplyModeState();

        txtName.Focus();
    }

    // ── Validation (قواعد المدى — «مطلوب/فارغ» في البيت الواحد) ──────────────

    /// <summary>
    /// فحص أطوال الحقول مقابل أطوال أعمدة قاعدة البيانات (CustomerConfiguration):
    /// الاسم 200 · الهاتف 20 · البريد 100 · العنوان 500 · الملاحظات 1000.
    /// نمط G2: امسح الأعلام أولاً، ثم وسّم كل مخالف برسالة عربية، والتركيز على أول مخالف.
    /// </summary>
    private bool _ValidateFieldLengths()
    {
        // امسح أعلام الأطوال القديمة أولاً حتى لا تبقى علامة معلّقة على حقل آخر عند أول مخالفة.
        errorProvider.SetError(txtName, "");
        errorProvider.SetError(txtPhone, "");
        errorProvider.SetError(txtEmail, "");
        errorProvider.SetError(txtAddress, "");
        errorProvider.SetError(txtNotes, "");

        Control? firstInvalid = null;

        if (txtName.Text.Trim().Length > 200)
        {
            errorProvider.SetError(txtName, "اسم العميل أطول من المسموح (200 حرف)");
            firstInvalid = txtName;
        }

        if (txtPhone.Text.Trim().Length > 20)
        {
            errorProvider.SetError(txtPhone, "هاتف العميل أطول من المسموح (20 حرفاً)");
            firstInvalid ??= txtPhone;
        }

        if (txtEmail.Text.Trim().Length > 100)
        {
            errorProvider.SetError(txtEmail, "بريد العميل أطول من المسموح (100 حرف)");
            firstInvalid ??= txtEmail;
        }

        if (txtAddress.Text.Trim().Length > 500)
        {
            errorProvider.SetError(txtAddress, "عنوان العميل أطول من المسموح (500 حرف)");
            firstInvalid ??= txtAddress;
        }

        if (txtNotes.Text.Trim().Length > 1000)
        {
            errorProvider.SetError(txtNotes, "ملاحظات العميل أطول من المسموح (1000 حرف)");
            firstInvalid ??= txtNotes;
        }

        if (firstInvalid is not null)
        {
            firstInvalid.Focus();
            return false;
        }

        return true;
    }

    /// <summary>
    /// تحقق ناعم من صيغة الهاتف والبريد عند الحفظ فقط (لا يحجب الكتابة):
    /// بيت التحقق الواحد <see cref="clsValidation"/> — الحقول الفارغة معفاة (اختيارية).
    /// </summary>
    private bool _ValidateContactFormats()
    {
        errorProvider.SetError(txtPhone, "");
        errorProvider.SetError(txtEmail, "");

        string? phoneError = null;
        string? emailError = null;

        string phone = txtPhone.Text.Trim();
        if (phone.Length > 0 && !clsValidation.IsPhone(phone))
        {
            phoneError = "صيغة هاتف العميل غير صحيحة (7 إلى 15 رقماً مع + اختيارية)";
            errorProvider.SetError(txtPhone, phoneError);
        }

        string email = txtEmail.Text.Trim();
        if (email.Length > 0 && !clsValidation.ValidateEmail(email))
        {
            emailError = "صيغة بريد العميل غير صحيحة";
            errorProvider.SetError(txtEmail, emailError);
        }

        if (phoneError is not null)
        {
            clsInputFeedback.ShowRejectTooltip(txtPhone, phoneError);
            txtPhone.Focus();
            return false;
        }

        if (emailError is not null)
        {
            clsInputFeedback.ShowRejectTooltip(txtEmail, emailError);
            txtEmail.Focus();
            return false;
        }

        return true;
    }

    /// <summary>
    /// فحص **المدى** — فحص السالب على حد الائتمان أُزيل لأنه ميت (PILOT-1): القيمة الدنيا
    /// للعداد <c>numCreditLimit.Minimum</c> هي الافتراضي 0 للنوع (المصمّم لا يُسندها) فتمنع السالب أصلاً فلا يتحقق الشرط أبداً.
    /// حكم «مطلوب/فارغ» ليس هنا — بيته <see cref="RequiredFieldHelper"/> (RULE-N172/RULE-N184).
    /// </summary>
    private bool _RangeRulesValid()
    {
        errorProvider.SetError(numCreditLimit, "");
        return true;
    }

    // ── Buttons ───────────────────────────────────────────────────────────────

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntry();

    /// <summary>
    /// «بطاقة» (F-002): يعرض بطاقة العميل المحدد في نافذة مستقلة.
    /// النموذج يُحلّ من DI (RULE-N02) ويُفتح عبر البيت الواحد <see cref="clsGlobal._OpenForm"/>
    /// (RULE-N132) بعد تحميل بيانات العميل — فلا منطق عرض داخل شاشة الدليل.
    /// </summary>
    private async void btnShowCard_Click(object? sender, EventArgs e)
    {
        if (_editId is not int id) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            // RULE-N133: تُفحص النافذة المفتوحة **قبل** إنشاء نسخة جديدة — لأن _OpenForm يفعّل
            // الموجود بالاسم ولا يعرض الجديدة، فكانت النقرة الثانية على عميل آخر تُظهر البطاقة القديمة.
            var existing = Application.OpenForms.OfType<frmShowCustomerCard>().FirstOrDefault();
            if (existing is { IsDisposed: false })
            {
                await existing.LoadCustomerAsync(id);
                existing.Activate();
                existing.BringToFront();
                return;
            }

            var card = _serviceProvider.GetRequiredService<frmShowCustomerCard>();
            await card.LoadCustomerAsync(id);
            clsGlobal._OpenForm(card);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح بطاقة العميل {CustomerId}", id);
            clsDialogs.Error("تعذر فتح بطاقة العميل. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// «بحث عن عميل» (F-002): منتقي <b>نمطي</b> — <c>ShowDialog(this)</c> هو نمط المنتقيات في المشروع
    /// (<c>frmOpeningStock</c> · <c>frmCustomerSelection</c>) و<b>RULE-N09</b> لشاشات الإدخال النمطية،
    /// لا <c>clsGlobal._OpenForm</c>. ثم يُحدَّد العميل المختار عبر الكائن المحمَّل الوارد من <c>DataBack</c>
    /// (RULE-N268): <c>_FillEditorFrom</c> (تعبئة المحرر + وضع التعديل) ثم <c>_SelectGridRow</c> (إبراز السطر).
    /// </summary>
    private void btnFindCustomer_Click(object? sender, EventArgs e)
    {
        try
        {
            var dialog = _serviceProvider.GetRequiredService<frmFindCustomer>();

            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل إغلاق الحوار: لا قراءة ثانية من الخدمة.
            CustomerDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;

            // المنتقي يملك مؤشره الخاص: لا يُترك WaitCursor على التطبيق كله أثناء نافذة نمطية.
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is null)
                return;

            int customerId = picked.Id;

            Cursor = Cursors.WaitCursor;
            _FillEditorFrom(picked);
            _SelectGridRow(customerId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء البحث عن عميل وتحديده في الشبكة");
            clsDialogs.Error("تعذر تحديد العميل المختار. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>زر الخروج: إغلاق شاشة دليل العملاء.</summary>
    private void btnClose_Click(object? sender, EventArgs e) => Close();

    /// <summary>زر الإضافة: يُضيف عميلاً جديداً دائماً (لا يعتمد على الاختيار في الشبكة).</summary>
    private async void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            await _SaveAsync(edit: false);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء إضافة العميل");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>زر التعديل: يُحدّث العميل المحدد فقط.</summary>
    private async void btnEdit_Click(object? sender, EventArgs e)
    {
        try
        {
            await _SaveAsync(edit: true);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تعديل العميل");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// حفظ العميل: <paramref name="edit"/> = false → إضافة جديدة، true → تعديل السجل المحدد (<c>_editId</c>).
    /// </summary>
    private async Task _SaveAsync(bool edit)
    {
        if (_actionButtonsBusy) return;

        // التعديل بدون سجل محدد لا معنى له.
        if (edit && _editId is null) return;

        // الحقول المطلوبة: الحكم والعَلم في البيت الواحد RequiredFieldHelper (RULE-N172/RULE-N184) —
        // يُوسَم **كل** ناقص (أيقونة ✗ + ومضة) ثم ينتقل المؤشر إلى أوله، والأزرار تبقى مفعّلة.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        // أطوال الحقول مقابل أطوال أعمدة قاعدة البيانات (CustomerConfiguration) — قبل نداء الخدمة.
        if (!_ValidateFieldLengths()) return;

        // تحقق ناعم من صيغة الهاتف والبريد (عند الحفظ فقط — لا يحجب الكتابة).
        if (!_ValidateContactFormats()) return;

        // قواعد المدى (ليست «مطلوب» ولا تُكرَّر في البيت الواحد).
        if (!_RangeRulesValid()) return;

        // رسالة تأكيد قبل التعديل (مثل رسالة تأكيد الحذف).
        if (edit)
        {
            string editName = txtName.Text.Trim();
            if (!clsDialogs.ConfirmEdit($"هل أنت متأكد من تعديل العميل \"{editName}\"؟"))
                return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            _actionButtonsBusy = true;
            _ApplyModeState();   // تعطيل مؤقت لكل أزرار الإجراءات أثناء الحفظ

            string name = txtName.Text.Trim();
            string? phone = txtPhone.Text?.Trim().ToNullIfEmpty();
            string? email = txtEmail.Text?.Trim().ToNullIfEmpty();
            string? address = txtAddress.Text?.Trim().ToNullIfEmpty();
            string? notes = txtNotes.Text?.Trim().ToNullIfEmpty();
            decimal creditLimit = numCreditLimit.Value;

            Result<CustomerDto> result;

            if (edit)
            {
                int id = _editId!.Value;

                // الحفاظ على حالة التنشيط الحالية للعميل أثناء التعديل (RULE-N90/N92):
                // عميل معطّل لا يُعاد تنشيطه صامتاً بفعل الحفظ — إعادة التنشيط بزرها فقط.
                // وعند غياب المدخل عن الذاكرة (فشل إعادة التحميل) الافتراضي true لا false
                // فلا يُعطَّل عميل حيّ صامتاً (لا تعطيل بلا طلب).
                bool isActive = !_customersById.TryGetValue(id, out var current) || current.IsActive;

                var request = new UpdateCustomerRequest(
                    name,
                    phone,
                    email,
                    address,
                    Notes: notes,
                    CreditLimit: creditLimit,
                    IsActive: isActive);

                result = await CustomerService.UpdateAsync(id, request);
            }
            else
            {
                var request = new CreateCustomerRequest(
                    name,
                    phone,
                    email,
                    address,
                    Notes: notes,
                    CreditLimit: creditLimit);

                result = await CustomerService.CreateAsync(request);
            }

            if (result.IsSuccess && result.Value != null)
            {
                EventBus.Publish(new CustomerChangedMessage(result.Value.Id));

                clsDialogs.Success(edit ? "تم تعديل العميل بنجاح." : "تمت إضافة العميل بنجاح.");

                // بعد الحفظ الناجح (إضافة أو تعديل): يصبح السجل محفوظاً ومحدداً → وضع التعديل،
                // ثم تحديث القائمة وإعادة تعبئة الحقول من البيانات المحفوظة (تحديث تلقائي بعد الحفظ).
                _editId = result.Value.Id;
                _mode = EntryMode.Editing;

                await _LoadCustomersAsync();
                await _FillFormAsync(result.Value.Id);   // يعبّئ الحقول ويضبط الأزرار وشريط الوضع
                _ApplyModeState();                       // ضمان الحالة حتى لو لم يُعثر على السطر
                _SelectGridRow(result.Value.Id);
            }
            else if (result.ErrorCode is ErrorCodes.ValidationError or ErrorCodes.DuplicateEntry)
            {
                clsInputFeedback.ShowRejectTooltip(txtName, result.Error ?? "يرجى مراجعة بيانات العميل.");
                txtName.Focus();
            }
            else
            {
                clsDialogs.Error($"لم يتم حفظ العميل.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ العميل");
            clsDialogs.Error("حدث خطأ أثناء الحفظ. يرجى إعادة المحاولة.");
        }
        finally
        {
            // استعادة الحالة الكاملة (حقول + أزرار + شريط الوضع) حسب الوضع الحالي للنموذج.
            _actionButtonsBusy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_actionButtonsBusy) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار عميل من القائمة أولاً.");
            return;
        }

        string name = txtName.Text.Trim();

        if (!clsDialogs.Confirm($"هل أنت متأكد من حذف (تعطيل) العميل \"{name}\"؟"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _actionButtonsBusy = true;
            _ApplyModeState();

            var result = await CustomerService.DeactivateAsync(id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم تعطيل العميل بنجاح.");

                EventBus.Publish(new CustomerChangedMessage(id));

                // بعد التعطيل: الرجوع إلى وضع العرض (الحقول معطّلة) ثم تحديث القائمة تلقائياً.
                _ResetForm();
                await _LoadCustomersAsync();
                _ApplyModeState();   // يضمن بقاء الحقول معطّلة بعد إعادة التحميل
            }
            else
            {
                clsDialogs.Error($"لم يتم تعطيل العميل.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تعطيل العميل {CustomerId}", id);
            clsDialogs.Error("حدث خطأ أثناء الحذف. يرجى إعادة المحاولة.");
        }
        finally
        {
            // بعد التعطيل الناجح يعود النموذج إلى وضع العرض → «جديد» فقط هو المتاح.
            _actionButtonsBusy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// إعادة تنشيط العميل المعطَّل (RULE-N90…RULE-N94):
    /// الزر مفعّل فقط على سطر غير نشط، والتنفيذ داخل الخدمة (BLL) داخل معاملة.
    /// </summary>
    private async void btnReactivate_Click(object? sender, EventArgs e)
    {
        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار عميل معطّل من القائمة أولاً.");
            return;
        }

        if (!_customersById.TryGetValue(id, out var customer))
        {
            clsDialogs.Warning("تعذر العثور على بيانات العميل المحدد. يرجى تحديث القائمة.");
            return;
        }

        if (customer.IsActive)
        {
            clsDialogs.Warning("العميل المحدد نشط بالفعل.");
            _ApplyModeState();
            return;
        }

        if (_actionButtonsBusy) return;

        if (!clsDialogs.Confirm($"هل تريد إعادة تنشيط العميل \"{customer.Name}\"؟"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            _actionButtonsBusy = true;
            _ApplyModeState();

            var result = await CustomerService.ReactivateAsync(id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم إعادة تنشيط العميل بنجاح.");

                EventBus.Publish(new CustomerChangedMessage(id));

                await _LoadCustomersAsync();

                // RULE-N94: يبقى السطر المُعاد تنشيطه محدداً في الشبكة (يعود لونه أبيض ويُفعَّل زر التعطيل)
                // مع إعادة تعبئة الحقول من البيانات المحدَّثة في وضع التعديل (تحديث تلقائي).
                _editId = id;
                await _FillFormAsync(id);
                if (!_SelectGridRow(id))
                {
                    // التصفية الحالية تخفي السجل بعد إعادة تنشيطه → نوسّعها ليظهر السطر ويبقى محدداً.
                    cbStatus.SelectedIndex = 0;
                    chkShowInactive.Checked = true;
                    _ApplyFilter();
                    _SelectGridRow(id);
                }
                _ApplyModeState();   // السجل نشط بعد إعادة التنشيط → زر إعادة التنشيط معطّل
            }
            else
            {
                clsDialogs.Error($"تعذر إعادة تنشيط العميل.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تنشيط العميل {CustomerId}", id);
            clsDialogs.Error("حدث خطأ أثناء إعادة التنشيط. يرجى إعادة المحاولة.");
        }
        finally
        {
            _actionButtonsBusy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private bool _SelectGridRow(int customerId)
    {
        foreach (DataGridViewRow row in dgvCustomers.Rows)
        {
            if (GridRowHelper.TryGetInt(row, "Id", out var id) && id == customerId)
            {
                row.Selected = true;
                if (GridRowHelper.Cell(row, "Name") is { } nameCell) dgvCustomers.CurrentCell = nameCell;

                // RULE-N94: يبقى السطر المتأثر مرئياً بعد التحديث التلقائي.
                if (row.Visible) dgvCustomers.FirstDisplayedScrollingRowIndex = row.Index;
                return true;
            }
        }

        return false;
    }
}
