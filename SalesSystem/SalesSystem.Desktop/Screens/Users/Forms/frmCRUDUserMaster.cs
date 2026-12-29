using System.Data;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Screens.Users.Forms;

/// <summary>
/// شاشة موحّدة (Master Form) لإدارة المستخدمين.
/// تجمع: بحث مباشر + شبكة + نموذج إدخال/تعديل في شاشة واحدة،
/// وتعتمد على <c>_editId</c> (null = إضافة، &gt; 0 = تعديل).
/// </summary>
public partial class frmCRUDUserMaster : Form
{
    private readonly IServiceProvider _serviceProvider;

    private IUserDesktopService UserService => _serviceProvider.GetRequiredService<IUserDesktopService>();
    private ISessionService SessionService => _serviceProvider.GetRequiredService<ISessionService>();
    private int CurrentUserId => SessionService.Current?.UserId ?? 0;

    // ── State ────────────────────────────────────────────────────────────────
    private readonly Dictionary<int, UserDto> _usersById = new();
    private DataTable _usersTable = new();
    private DataView _usersView = new();

    /// <summary>null = إضافة مستخدم جديد، &gt; 0 = تعديل مستخدم قائم.</summary>
    private int? _editId;

    /// <summary>يمنع تكرار نداء «إعادة التنشيط» أثناء تنفيذ العملية (RULE-N92).</summary>
    private bool _reactivateBusy;

    /// <summary>
    /// قفل عملية كتابة جارية (حفظ/تعطيل): يمنع إرسال طلبين متتاليين ويُعطّل أزرار الوضع
    /// عبر <see cref="_ApplyModeState"/> وحدها — لا تُضبط حالة أي زر داخل المعالجات (RULE-N150).
    /// </summary>
    private bool _busy;

    /// <summary>
    /// حالة الشاشة (آلة الحالة): تبدأ دائماً بوضع العرض <see cref="EntryMode.Browsing"/>
    /// حيث كل حقول الإدخال **معطّلة**، ولا تُفعَّل إلا بزر «جديد» أو باختيار سجل من الشبكة (RULE-N149).
    /// </summary>
    private EntryMode _mode = EntryMode.Browsing;

    /// <summary>نص شريط العنوان الأساسي، تُضاف إليه لاحقة الوضع الحالي.</summary>
    private const string FormTitle = "(( إدارة المستخدمين ))";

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
    private frmCRUDUserMaster()
    {
        InitializeComponent();
    }

    public frmCRUDUserMaster(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
        // RULE-N191 — Enter داخل لوحة المحرر (pnlFields) يتبع ترتيب العرض (صفاً صفاً من اليمين لليسار)
        // ثم يُسلِّم التركيز لزر الوضع بلا تنفيذ. الحقول خارج النطاق (البحث/التصفية) تحتفظ بسلوك SelectNextControl.
        KeyboardHelper.WireEnterAsTab(pnlFields, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // الأزرق الفاتح للحقل النشط — RULE-N54b
        KeyboardHelper.WireArrowNavigation(this); // أسهم RTL: يمين=رجوع، يسار=تالي

        // أزرار الوضع (إضافة/تعديل/حذف) و«مسح التصفية» تتغير حالة تفعيلها حسب السجل المحدد،
        // لذا نحتاج مظهراً رمادياً واضحاً عند التعطيل.
        KeyboardHelper.WireButtonDisabledVisual(btnSave, btnEdit, btnDelete, btnReactivate, btnResetPassword, btnClearFilters); // RULE-N43

        // الاختصارات الموحّدة (RULE-N47): F2 جديد · F5 تحديث · Delete تعطيل · Esc مسح التصفية/إلغاء.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Delete, _GlobalDelete),
            (Keys.Escape, _GlobalEscape));

        // Enter = الزر الأساسي للوضع الحالي: عرض ⇒ «جديد» · إضافة ⇒ «إضافة/حفظ» · تعديل ⇒ «تعديل» (RULE-N147).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180..N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + الرسالة + ومضة رفض تعود إلى لون المصمّم
        // عند مغادرة حقل مطلوب فارغ. ترتيب الاستدعاء إلزامي: **بعد** WireFocusHighlight أعلاه.
        // الشاشة تُعلن القواعد فقط — لا أيقونة ولا لون ولا استعادة خلفية هنا (RULE-N169…RULE-N172).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtUserName, "اسم المستخدم مطلوب"));

        // RULE-N60: «الحالة: الكل» افتراضياً (البحث النصي يبحث في الاسم والرقم مباشرة).
        cbStatus.SelectedIndex = 0;
        FilterPanelHelper.Attach(this, _serviceProvider);

        // RULE-N149: الشاشة تفتح في وضع العرض — الحقول معطّلة من أول لحظة (حتى قبل Load).
        _ApplyModeState();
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
        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        _ResetForm();
    }

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى إعداداتها الافتراضية (RULE-N148):
    /// أدوات التصفية ← المستخدمون ← المحرر ووضع العرض.
    /// «مسح التصفية» وحده هو الذي يمسح التصفية دون إعادة تحميل.
    /// </summary>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            _ClearFilterInputs();          // التصفية تعود للافتراضي
            await _LoadUsersAsync();       // إعادة قراءة المستخدمين (يعيد تطبيق التصفية والملخّص)
            _ResetForm();                  // تفريغ المحرر + وضع العرض + الحقول معطّلة
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث بيانات المستخدمين");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>زر الخروج: إغلاق شاشة إدارة المستخدمين.</summary>
    private void btnClose_Click(object? sender, EventArgs e) => Close();

    // ── Form Load ─────────────────────────────────────────────────────────────

    private async void frmUserMaster_Load(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            await _LoadUsersAsync();
            _ResetForm();
            ApplyGreenTheme(); // RULE-N50 — آخر خطوة في مسار التحميل
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل شاشة المستخدمين");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستدعى أخيراً بعد ThemeHelper ليردّ الألوان.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvUsers);
        lblSummary.ForeColor = GreenThemeHelper.TextStrong;   // RULE-N53

        // RULE-N134/RULE-N92: لون زر «إعادة تنشيط» من ثوابت الثيم فقط عندما يكون مفعّلاً؛
        // عند التعطيل يحتفظ بمظهر التعطيل الرمادي الموحّد (RULE-N43).
        if (btnReactivate.Enabled)
            btnReactivate.BackColor = GreenThemeHelper.ActionInfoBackground;
        else
        {
            btnReactivate.BackColor = GreenThemeHelper.DisabledBack;
            btnReactivate.ForeColor = GreenThemeHelper.DisabledFore;
        }

        // RULE-N22 — شبكة عرض: السلوك تعلنه الشاشة نفسها (ApplyGrid لا يلمسه)
        dgvUsers.ReadOnly = true;
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.MultiSelect = false;

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }

    // ── Data Loading ──────────────────────────────────────────────────────────

    private async Task _LoadUsersAsync()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("UserName", typeof(string));
        table.Columns.Add("IsLocked", typeof(bool));
        table.Columns.Add("IsActive", typeof(bool));
        table.Columns.Add("MustChangePassword", typeof(bool));   // عمود تصفية فقط (غير معروض في الشبكة)
        table.Columns.Add("CreatedByUserName", typeof(string));
        table.Columns.Add("UpdatedByUserName", typeof(string));

        try
        {
            var result = await UserService.GetAllAsync();

            if (result.IsSuccess && result.Value != null)
            {
                // لا تُفرَّغ الذاكرة ولا يُستبدل العرض إلا عند نجاح التحميل — فشل التحميل يترك الاختيار
                // والمحرّر والشبكة على حالهم (لا تُسند شبكة فارغة).
                _usersById.Clear();

                foreach (var u in result.Value)
                {
                    _usersById[u.Id] = u;
                    table.Rows.Add(
                        u.Id,
                        u.UserName,
                        u.IsLocked,
                        u.IsActive,
                        u.MustChangePassword,
                        u.CreatedByUserName ?? "",
                        u.UpdatedByUserName ?? "");
                }

                _usersTable = table;
                _usersView = new DataView(_usersTable);
                dgvUsers.DataSource = _usersView;
                _ApplyGridHeaders();
                _ApplyFilter();   // يشمل تلوين الأسطر + شريط الملخص (RULE-N61)
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة المستخدمين.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل قائمة المستخدمين");
            clsDialogs.Error("تعذر تحميل قائمة المستخدمين. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// عناوين أعمدة الشبكة بالعربية.
    /// لا يعتمد على <c>DataColumn.Caption</c>، بل تُضبط <c>HeaderText</c> صراحةً
    /// لكل عمود ظاهر بعد إسناد <c>DataSource</c>.
    /// </summary>
    private void _ApplyGridHeaders()
    {
        foreach (DataGridViewColumn column in dgvUsers.Columns)
        {
            column.HeaderText = column.DataPropertyName switch
            {
                "Id" => "رقم المستخدم",
                "UserName" => "اسم المستخدم",
                "IsLocked" => "مقفل",
                "IsActive" => "نشط",
                "MustChangePassword" => "ملزم بتغيير كلمة المرور",
                "CreatedByUserName" => "أنشأه",
                "UpdatedByUserName" => "آخر تعديل",
                _ => column.HeaderText
            };
        }

        // عمود التصفية الداخلي MustChangePassword لا يُعرض في الشبكة (يبقى في DataTable للتصفية والملخص).
        if (dgvUsers.Columns["MustChangePassword"] is { } mustChangePasswordColumn)
            mustChangePasswordColumn.Visible = false;
    }

    private void _ApplyRowColoring()
    {
        GridRowHelper.ApplyInactiveRowStyle(dgvUsers, "IsActive");

        // المستخدم المقفل (نشط لكن مقفل) يُميَّز بلون تحذير من الثيم — قاعدة خاصة بهذه الشاشة وليست «سجل غير نشط»
        foreach (DataGridViewRow row in dgvUsers.Rows)
        {
            if (row.IsNewRow) continue;
            if (!GridRowHelper.GetBool(row, "IsActive", true)) continue;
            if (!GridRowHelper.GetBool(row, "IsLocked")) continue;

            row.DefaultCellStyle.BackColor = GreenThemeHelper.StatusWarningBack;
            row.DefaultCellStyle.ForeColor = GreenThemeHelper.StatusWarning;
        }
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

    private void chkOnlyLocked_CheckedChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void chkOnlyMustChangePassword_CheckedChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e) => _ApplyFilter();

    /// <summary>Enter يطبّق التصفية فوراً · Esc يمسح كل أدوات التصفية (RULE-N59).</summary>
    private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            _ApplyFilter();
            e.Handled = true;
            e.SuppressKeyPress = true;   // لا رنّة ويندوز ولا تنفيذ الزر الافتراضي مع Enter (RULE-N191/RULE-N193)
        }
        else if (e.KeyCode == Keys.Escape)
        {
            _ClearAllFilters();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    /// <summary>
    /// يمنع إدخال علامات الترقيم (مثل ' و % و [ ]) التي تفسد فلتر البحث DataView.RowFilter.
    /// </summary>
    private void txtSearch_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsPunctuation(e.KeyChar))
        {
            e.Handled = true;
            clsInputFeedback.ShowRejectTooltip(txtSearch, "لا يُسمح بإدخال علامات الترقيم.");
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

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تحميل) — تُستهلك من «مسح التصفية» و«تحديث».</summary>
    private void _ClearFilterInputs()
    {
        txtSearch.Clear();
        cbStatus.SelectedIndex = 0;
        chkShowInactive.Checked = false;
        chkOnlyLocked.Checked = false;
        chkOnlyMustChangePassword.Checked = false;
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
            || cbStatus.SelectedIndex > 0
            || chkShowInactive.Checked
            || chkOnlyLocked.Checked
            || chkOnlyMustChangePassword.Checked;
    }

    /// <summary>
    /// التصفية الفورية (RULE-N59/N60): كل الشروط تُبنى من أسماء أعمدة معروفة،
    /// والاختيار يُقرأ بالمؤشر لا بالنص العربي، والقيمة تُهرَّب قبل بنائها في RowFilter.
    /// </summary>
    private void _ApplyFilter()
    {
        if (_usersView is null || _usersView.Table is null) return;
        if (txtSearch is null || cbStatus is null
            || chkShowInactive is null || chkOnlyLocked is null || chkOnlyMustChangePassword is null)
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

        // ── البحث النصي: يبحث مباشرةً في اسم المستخدم أو رقمه دون إلزام تبديل القائمة ──
        if (text.Length > 0)
        {
            var escaped = RowFilterHelper.Escape(text);
            conditions.Add($"({RowFilterHelper.Like("UserName", text)} OR CONVERT(Id, 'System.String') LIKE '{escaped}%')");
        }

        // ── مربعات الاختيار: المقفلون / الملزمون بتغيير كلمة المرور ──
        if (chkOnlyLocked.Checked)
            conditions.Add("IsLocked = true");

        if (chkOnlyMustChangePassword.Checked)
            conditions.Add("MustChangePassword = true");

        // RULE-N60: القيمة مُهرَّبة، وإن فشل بناء الصيغة تُترك التصفية السابقة كما هي (لا سقوط إلى «بلا تصفية»).
        try
        {
            _usersView.RowFilter = conditions.Count > 0 ? string.Join(" AND ", conditions) : "";
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تطبيق تصفية دليل المستخدمين — أُبقيت التصفية السابقة كما هي");
        }

        _ApplyRowColoring();
        _UpdateSummary();
        _UpdateClearFiltersState();   // RULE-N148: زر «مسح التصفية» يتبع وجود تصفية نشطة
    }

    /// <summary>
    /// شريط الملخص (RULE-N61): المعروض من الإجمالي + النشط/المعطّل/المقفلون،
    /// ويُعاد حسابه بعد كل تصفية وكل تحميل.
    /// </summary>
    private void _UpdateSummary()
    {
        if (lblSummary is null || _usersView?.Table is null) return;

        int total = _usersTable.Rows.Count;
        int shown = _usersView.Count;

        int active = 0, inactive = 0, locked = 0;

        foreach (DataRowView row in _usersView)
        {
            if (row["IsActive"] is bool isActive && isActive) active++;
            else inactive++;

            if (row["IsLocked"] is bool isLocked && isLocked) locked++;
        }

        // الأعداد تُنسَّق من البيت الواحد clsFormat.Number — لا ToString() ولا إدراج خام (RULE-N169)
        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — "
            + $"نشط: {clsFormat.Number(active)} · معطّل: {clsFormat.Number(inactive)} · مقفلون: {clsFormat.Number(locked)}";

        // «لا توجد بيانات» يُعلن في شريط الملخص بدل إضافة صف وهمي إلى الشبكة
        // (الصف الوهمي يُفسد التصدير والتصفية — RULE-N22 / RULE-N61).
        if (shown == 0) lblSummary.Text += " — لا توجد بيانات مطابقة";
    }

    // ── Grid Selection ────────────────────────────────────────────────────────

    private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        try
        {
            if (e.RowIndex < 0) return;
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is not DataRowView row) return;
            if (row["Id"] is not int id || id <= 0) return;

            _FillForm(id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار مستخدم من الشبكة");
            clsDialogs.Error("تعذر عرض بيانات المستخدم المحدد. يرجى إعادة المحاولة.");
        }
    }

    private void _FillForm(int userId)
    {
        if (!_usersById.TryGetValue(userId, out var u)) return;

        _editId = userId;
        _mode = EntryMode.Editing;   // RULE-N151: اختيار سجل من الشبكة = وضع التعديل

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);   // RULE-N183: العلامات تُرفع مع مسح مزوّد الأخطاء — لا نسخة محلية للحكم

        txtId.Text = userId.ToString();

        // UpdateUserRequest لا يحتوي على اسم المستخدم → الاسم للقراءة فقط في وضع التعديل.
        txtUserName.Text = u.UserName;

        // كلمة المرور الافتراضية للقراءة فقط — تظهر «111» دائماً بلا نجوم (TASK-094) ولا تُرسل في أي طلب.
        txtPassword.Text = DefaultCredentials.DefaultPassword;

        chkIsLocked.Checked = u.IsLocked;
        chkIsActive.Checked = u.IsActive;
        chkMustChangePassword.Checked = u.MustChangePassword;

        // بعد التعبئة: تفعيل الحقول + ضبط الأزرار + شريط الوضع (RULE-N150).
        _ApplyModeState();
    }

    // ── Mode / Reset (RULE-N149 … RULE-N152) ──────────────────────────────────

    /// <summary>
    /// آلة الحالة المركزية للشاشة: تفعيل/تعطيل حقول الإدخال، وحالة كل زر، ونص شريط الوضع،
    /// والزر الافتراضي (Enter). تُستدعى بعد **كل** انتقال حالة:
    /// تحميل · «جديد» · اختيار سجل · حفظ ناجح · حذف · «تحديث» · Esc (RULE-N150).
    /// </summary>
    private void _ApplyModeState()
    {
        bool editingSession = _mode != EntryMode.Browsing;

        if (!editingSession) RequiredFieldHelper.Clear(this);   // وضع العرض: لا علامات مطلوبة على حقول معطّلة (RULE-N183)

        _SetEditorEnabled(editingSession);

        // اسم المستخدم غير قابل للتعديل بعد الإنشاء (UpdateUserRequest لا يحتوي عليه).
        txtUserName.ReadOnly = _mode == EntryMode.Editing;

        // «يجب تغيير كلمة المرور» للقراءة فقط في كل الأوضاع.
        chkMustChangePassword.Enabled = false;

        // كلمة المرور للقراءة فقط وخارج حقول المحرر في كل الأوضاع — لا تُفعَّل ولا تُعدَّل من الشاشة (TASK-094).
        txtPassword.ReadOnly = true;
        txtPassword.TabStop = false;

        // في وضع الإضافة يُنشأ المستخدم نشطاً وبلا قفل — فتُعطَّل خانة «نشط/مقفل» (قيمتهما الافتراضية).
        if (_mode == EntryMode.Adding)
        {
            chkIsLocked.Enabled = false;
            chkIsActive.Enabled = false;
        }

        // آلة حالة الأزرار (RULE-N43): «جديد/حفظ» في الإضافة، «تعديل» عند وجود سجل محدد،
        // و«تعطيل» للسجل **النشط** فقط (RULE-N92: لا يُعطَّل سجل معطّل أصلاً).
        btnNew.Enabled = true;
        btnRefresh.Enabled = true;
        btnClose.Enabled = true;
        btnSave.Enabled = _mode == EntryMode.Adding && !_busy;
        btnEdit.Enabled = _mode == EntryMode.Editing && !_busy;
        btnDelete.Enabled = _mode == EntryMode.Editing && _SelectedIsActive() && !_busy;
        btnResetPassword.Enabled = _mode == EntryMode.Editing && _editId.HasValue && !_busy;
        btnResetPassword.BackColor = btnResetPassword.Enabled
            ? GreenThemeHelper.StatusWarningBack
            : GreenThemeHelper.DisabledBack;
        btnResetPassword.ForeColor = btnResetPassword.Enabled
            ? GreenThemeHelper.TextStrong
            : GreenThemeHelper.DisabledFore;

        _UpdateReactivateButton();   // RULE-N92: إعادة التنشيط للسجل المعطّل فقط

        _UpdateModeHeader();         // RULE-N44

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

    /// <summary>
    /// آلة حالة زر «إعادة تنشيط» (RULE-N92): مفعّل فقط في وضع التعديل عندما يكون السجل المحدد
    /// **غير نشط**، ومعطّل عند عدم وجود تحديد أو كون السجل نشطاً أو أثناء عملية جارية.
    /// </summary>
    private void _UpdateReactivateButton()
    {
        bool isInactive = _mode == EntryMode.Editing
                          && _editId.HasValue
                          && !_SelectedIsActive();

        btnReactivate.Enabled = isInactive && !_reactivateBusy && !_busy;   // RULE-N92
        btnReactivate.BackColor = btnReactivate.Enabled
            ? GreenThemeHelper.ActionInfoBackground
            : GreenThemeHelper.DisabledBack;
        btnReactivate.ForeColor = btnReactivate.Enabled
            ? GreenThemeHelper.HeaderForeground
            : GreenThemeHelper.DisabledFore;
    }

    /// <summary>هل السجل المحدد في المحرّر نشط؟ (يُقرأ من النسخة المحفوظة لا من حالة النموذج).</summary>
    private bool _SelectedIsActive()
        => _editId is int id
           && _usersById.TryGetValue(id, out var user)
           && user.IsActive;

    /// <summary>حقول المحرر التي تُعطَّل في وضع العرض وتُفعَّل عند «جديد» أو عند تحديد سجل.</summary>
    private Control[] _EditorInputs() => new Control[]
    {
        txtUserName, chkIsLocked, chkIsActive
    };

    /// <summary>تفعيل أو تعطيل كل حقول المحرر دفعة واحدة (txtId يبقى للقراءة دائماً).</summary>
    private void _SetEditorEnabled(bool enabled)
    {
        foreach (var input in _EditorInputs())
            input.Enabled = enabled;
    }

    /// <summary>
    /// شريط الوضع (RULE-N44): «وضع العرض» افتراضياً · «إضافة مستخدم جديد» · «تعديل مستخدم: &lt;الاسم&gt;».
    /// </summary>
    private void _UpdateModeHeader()
    {
        lblMode.Text = _mode switch
        {
            EntryMode.Adding => $"{FormTitle} — إضافة مستخدم جديد",
            EntryMode.Editing => $"{FormTitle} — تعديل مستخدم: {txtUserName.Text.Trim()}",
            _ => $"{FormTitle} — وضع العرض"
        };
    }

    /// <summary>
    /// إعادة الشاشة إلى **وضع العرض** (الحالة الافتراضية): تفريغ الحقول، تعطيل كل حقول الإدخال،
    /// وإتاحة زر «جديد» فقط (RULE-N149).
    /// </summary>
    private void _ResetForm()
    {
        _editId = null;
        _mode = EntryMode.Browsing;

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);   // RULE-N183: مسار إعادة الضبط يرفع علامات الحقول المطلوبة

        txtId.Clear();
        txtUserName.Clear();
        txtUserName.ReadOnly = false;
        txtPassword.Text = DefaultCredentials.DefaultPassword;   // لا يُفرَّغ أبداً — القيمة الافتراضية للقراءة فقط (TASK-094)

        chkIsLocked.Checked = false;
        chkIsActive.Checked = true;
        chkMustChangePassword.Checked = false;

        dgvUsers.ClearSelection();

        _ApplyModeState();   // الحقول معطّلة + «جديد» فقط + شريط الوضع = وضع العرض
        btnNew.Focus();
    }

    /// <summary>
    /// بدء إدخال مستخدم جديد (زر «جديد» / F2): تفريغ الحقول ثم **تفعيلها** وتحويل شريط الوضع
    /// إلى «إضافة مستخدم جديد» (RULE-N151).
    /// </summary>
    private void _StartNewEntry()
    {
        _ResetForm();

        _mode = EntryMode.Adding;
        _ApplyModeState();

        txtUserName.Focus();
    }

    // ── Validation ────────────────────────────────────────────────────────────
    // تحقق الحقول المطلوبة صار في البيت الواحد RequiredFieldHelper (RULE-N169…RULE-N172):
    // القواعد تُعلَن في المُنشئ عبر Attach، ويُستهلك Validate/FirstMissing/Clear — لا نسخة محلية هنا.

    // ── Buttons ───────────────────────────────────────────────────────────────

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntry();

    /// <summary>زر الإضافة: يُضيف مستخدماً جديداً دائماً (لا يعتمد على الاختيار في الشبكة).</summary>
    private void btnSave_Click(object? sender, EventArgs e) => _ = _SaveAsync(edit: false);

    /// <summary>زر التعديل: يُحدّث المستخدم المحدد فقط.</summary>
    private void btnEdit_Click(object? sender, EventArgs e) => _ = _SaveAsync(edit: true);

    /// <summary>
    /// حفظ المستخدم: <paramref name="edit"/> = false → إضافة جديدة، true → تعديل السجل المحدد (<c>_editId</c>).
    /// </summary>
    private async Task _SaveAsync(bool edit)
    {
        if (_busy) return;

        // التعديل بدون سجل محدد لا معنى له.
        if (edit && _editId is null) return;

        // الحقول المطلوبة: الحكم والعَلم في البيت الواحد RequiredFieldHelper (RULE-N172/RULE-N184) —
        // يُوسَم **كل** ناقص (أيقونة ✗ + ومضة الرفض) ثم ينتقل المؤشر إلى أوله، والأزرار تبقى مفعّلة.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        // حارس تعطيل المستخدم الحالي: لا يُسمح بإلغاء «حساب نشط» لنفسه.
        if (edit && _editId == CurrentUserId && !chkIsActive.Checked)
        {
            clsDialogs.Warning("لا يمكن تعطيل حساب المستخدم الحالي.");
            return;
        }

        // رسالة تأكيد قبل التعديل (مثل رسالة تأكيد الحذف).
        if (edit)
        {
            string editName = txtUserName.Text.Trim();
            if (!clsDialogs.ConfirmEdit($"هل أنت متأكد من تعديل المستخدم \"{editName}\"؟"))
                return;
        }

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _ApplyModeState();   // تعطيل أزرار الوضع أثناء العملية (المصدر الوحيد لحالة الأزرار)

        try
        {
            string userName = txtUserName.Text.Trim();

            Result<UserDto> result;

            if (edit)
            {
                // UpdateUserRequest لا يحتوي على اسم المستخدم ولا كلمة المرور (TASK-094) —
                // التعديل لا يغيّر كلمة المرور إطلاقاً.
                // تنبيه: لا يُمرَّر DefaultCashBoxId = null — الحقل غير معروض في هذه الشاشة،
                // وتمرير null كان يمحو الصندوق الافتراضي المحفوظ صامتاً (فقد بيانات — RULE-N167).
                int? defaultCashBoxId = _usersById.TryGetValue(_editId!.Value, out var existing)
                    ? existing.DefaultCashBoxId
                    : null;

                var request = new UpdateUserRequest(
                    chkIsLocked.Checked,
                    chkIsActive.Checked,
                    DefaultCashBoxId: defaultCashBoxId);

                result = await UserService.UpdateAsync(_editId!.Value, request);
            }
            else
            {
                // CreateUserRequest بلا كلمة مرور (TASK-094) — الخدمة تهشّر الافتراضية
                // وتُلزم تغييرها عند أول دخول.
                var request = new CreateUserRequest(
                    userName,
                    DefaultCashBoxId: null);

                result = await UserService.CreateAsync(request);
            }

            if (result.IsSuccess && result.Value != null)
            {
                string successMessage = edit
                    ? "تم تعديل المستخدم بنجاح."
                    : $"تمت إضافة المستخدم بنجاح. كلمة المرور الافتراضية {DefaultCredentials.DefaultPassword} — يجب تغييرها عند أول دخول.";
                clsDialogs.Success(successMessage);

                // بعد الحفظ الناجح (إضافة أو تعديل): يصبح السجل محفوظاً ومحدداً → وضع التعديل،
                // ثم تحديث القائمة وإعادة تعبئة الحقول من البيانات المحفوظة (تحديث تلقائي — RULE-N151).
                _editId = result.Value.Id;
                _mode = EntryMode.Editing;

                await _LoadUsersAsync();
                _FillForm(result.Value.Id);   // يعبّئ الحقول ويضبط الأزرار وشريط الوضع
                _ApplyModeState();            // ضمان الحالة حتى لو لم يُعثر على السطر
                _SelectGridRow(result.Value.Id);
            }
            else if (result.ErrorCode is ErrorCodes.ValidationError or ErrorCodes.DuplicateEntry)
            {
                string msg = string.IsNullOrWhiteSpace(result.Error) ? "تعذر حفظ المستخدم." : result.Error!;
                clsInputFeedback.ShowRejectTooltip(txtUserName, msg);
                txtUserName.Focus();
            }
            else
            {
                string saveError = string.IsNullOrWhiteSpace(result.Error) ? "تعذر حفظ المستخدم." : result.Error!;
                clsDialogs.Warning($"لم يتم حفظ المستخدم.\n{saveError}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ المستخدم");
            clsDialogs.Error("حدث خطأ أثناء الحفظ. يرجى إعادة المحاولة.");
        }
        finally
        {
            // استعادة الحالة الكاملة (حقول + أزرار + شريط الوضع) حسب الوضع الحالي للنموذج.
            _busy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار مستخدم من القائمة أولاً.");
            return;
        }

        // حارس حذف المستخدم الحالي: لا يُعطَّل/يُحذف حساب المستخدم الجالس على الجلسة.
        if (id == CurrentUserId)
        {
            clsDialogs.Warning("لا يمكن حذف حساب المستخدم الحالي.");
            return;
        }

        string userName = txtUserName.Text.Trim();

        if (!clsDialogs.Confirm($"هل أنت متأكد من حذف (تعطيل) المستخدم \"{userName}\"؟"))
            return;

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _ApplyModeState();   // تعطيل أزرار الوضع أثناء العملية (RULE-N150)

        try
        {
            var result = await UserService.DeleteAsync(id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم تعطيل المستخدم بنجاح.");

                // بعد الحذف: الرجوع إلى وضع العرض (الحقول معطّلة) ثم تحديث القائمة تلقائياً،
                // ويبقى السطر المعطّل محدداً إن كان معروضاً (RULE-N151).
                await _LoadUsersAsync();
                _ResetForm();
                _SelectGridRow(id);
            }
            else
            {
                string deleteError = string.IsNullOrWhiteSpace(result.Error) ? "تعذر تعطيل المستخدم." : result.Error!;
                clsDialogs.Warning($"لم يتم تعطيل المستخدم.\n{deleteError}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تعطيل المستخدم {UserId}", id);
            clsDialogs.Error("حدث خطأ أثناء الحذف. يرجى إعادة المحاولة.");
        }
        finally
        {
            // بعد الحذف الناجح يعود النموذج إلى وضع العرض → «جديد» فقط هو المتاح.
            _busy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    private async void btnResetPassword_Click(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (_editId is not int id || !_usersById.TryGetValue(id, out var user))
        {
            clsDialogs.Warning("يرجى اختيار مستخدم من القائمة أولاً.");
            return;
        }

        if (!clsDialogs.Confirm($"هل تريد إعادة تعيين كلمة مرور المستخدم \"{user.UserName}\" إلى الافتراضية ({DefaultCredentials.DefaultPassword})؟\nسيُطلب منه تغييرها تلقائياً عند أول تسجيل دخول."))
            return;

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _ApplyModeState();

        try
        {
            var result = await UserService.ResetPasswordAsync(id);
            if (result.IsSuccess)
            {
                Log.Information("تمت إعادة تعيين كلمة المرور للمستخدم {UserId}", id);
                await _LoadUsersAsync();
                _editId = id;
                _mode = EntryMode.Editing;
                _FillForm(id);
                _SelectGridRow(id);
                clsDialogs.Success(result.Value?.Message ?? $"أُعيدت كلمة المرور إلى الافتراضية ({DefaultCredentials.DefaultPassword}) — يجب تغييرها عند أول دخول.");
            }
            else
            {
                clsDialogs.Warning(result.Error ?? "تعذر إعادة تعيين كلمة المرور.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تعيين كلمة المرور للمستخدم {UserId}", id);
            clsDialogs.Error("حدث خطأ أثناء إعادة تعيين كلمة المرور. يرجى إعادة المحاولة.");
        }
        finally
        {
            _busy = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// إعادة تنشيط المستخدم المعطَّل (RULE-N90…RULE-N94): الزر مفعّل فقط على سجل غير نشط،
    /// والتنفيذ داخل الخدمة (BLL) بحفظ واحد، ويُلغى قفل الحساب مع إعادة التنشيط.
    /// </summary>
    private async void btnReactivate_Click(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار مستخدم معطّل من القائمة أولاً.");
            return;
        }

        if (!_usersById.TryGetValue(id, out var user))
        {
            clsDialogs.Warning("تعذر العثور على بيانات المستخدم المحدد. يرجى تحديث القائمة.");
            return;
        }

        if (user.IsActive)
        {
            clsDialogs.Warning("المستخدم المحدد نشط بالفعل.");
            _UpdateReactivateButton();
            return;
        }

        if (_reactivateBusy) return;

        if (!clsDialogs.Confirm($"هل تريد إعادة تنشيط المستخدم \"{user.UserName}\"؟"))
            return;

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _reactivateBusy = true;
        _UpdateReactivateButton();

        try
        {
            var result = await UserService.ReactivateAsync(id);

            if (result.IsSuccess)
            {
                Log.Information("أُعيد تنشيط المستخدم {UserId} بنجاح", id);

                await _LoadUsersAsync();

                // RULE-N94: يبقى السطر المُعاد تنشيطه محدداً، وتُعاد تعبئة الحقول من البيانات
                // المحدَّثة في وضع التعديل (تحديث تلقائي) — فتظهر حالة «نشط» والقفل ملغى.
                _editId = id;
                _mode = EntryMode.Editing;
                _FillForm(id);        // يعبّئ الحقول ويضبط الأزرار وشريط الوضع
                _SelectGridRow(id);

                clsDialogs.Success("تم إعادة تنشيط المستخدم بنجاح وإلغاء قفل الحساب إن كان مقفلاً.");
            }
            else
            {
                Log.Warning("تعذر إعادة تنشيط المستخدم {UserId}. السبب: {Error}", id, result.Error);

                string reactivateError = string.IsNullOrWhiteSpace(result.Error) ? "تعذر إعادة تنشيط المستخدم." : result.Error!;
                clsDialogs.Warning($"تعذر إعادة تنشيط المستخدم.\n{reactivateError}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تنشيط المستخدم {UserId}", id);
            clsDialogs.Error("حدث خطأ أثناء إعادة التنشيط. يرجى إعادة المحاولة.");
        }
        finally
        {
            _busy = false;
            _reactivateBusy = false;
            _ApplyModeState();   // السجل نشط بعد إعادة التنشيط → زر إعادة التنشيط معطّل (RULE-N92)
            Cursor = Cursors.Default;
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void _SelectGridRow(int userId)
    {
        foreach (DataGridViewRow row in dgvUsers.Rows)
        {
            if (row.DataBoundItem is not DataRowView dataRow) continue;

            if (dataRow["Id"] is int id && id == userId)
            {
                row.Selected = true;
                dgvUsers.CurrentCell = row.Cells[0];
                break;
            }
        }
    }

    // ── Context Menu / Double click (RULE-N23) ────────────────────────────────

    /// <summary>النقر المزدوج على السطر = تحميل بياناته في المحرّر (نفس مسار النقر المفرد).</summary>
    private void dgvUsers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        dgvUsers_CellClick(sender, e);
    }

    /// <summary>
    /// حالة بنود قائمة السياق قبل ظهورها (RULE-N23): بنود التعديل/التعطيل تُفعَّل فقط عند
    /// وجود سطر محدد، وتتبع آلة حالة الأزرار نفسها (RULE-N43) بلا منطق مكرر.
    /// </summary>
    private void cmsGrid_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        bool hasRow = dgvUsers.CurrentRow?.DataBoundItem is DataRowView;

        mnuEdit.Enabled = hasRow;
        mnuDeactivate.Enabled = hasRow && btnDelete.Enabled;
        mnuRefresh.Enabled = btnRefresh.Enabled;
        mnuExport.Enabled = dgvUsers.Rows.Count > 0;
    }

    /// <summary>تعديل السطر المحدد = تحميله في المحرّر ثم نقل المؤشر إلى أول حقل.</summary>
    private void mnuEdit_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow is not DataGridViewRow row) return;

        dgvUsers_CellClick(dgvUsers, new DataGridViewCellEventArgs(0, row.Index));
        txtUserName.Focus();
    }

    /// <summary>تعطيل السطر المحدد — يستدعي معالج زر الحذف القائم (بلا منطق مكرر).</summary>
    private void mnuDeactivate_Click(object? sender, EventArgs e) => btnDelete.PerformClick();

    /// <summary>تحديث البيانات — يستدعي معالج زر التحديث القائم.</summary>
    private void mnuRefresh_Click(object? sender, EventArgs e) => btnRefresh.PerformClick();

    /// <summary>تصدير الشبكة المعروضة إلى Excel عبر <see cref="ExportHelper"/> (RULE-N112).</summary>
    private void mnuExport_Click(object? sender, EventArgs e) => _ExportGridToExcel();

    private void _ExportGridToExcel()
    {
        try
        {
            if (dgvUsers.Rows.Count == 0)
            {
                clsDialogs.Warning("لا توجد بيانات معروضة للتصدير.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"المستخدمون_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                Title = "تصدير قائمة المستخدمين إلى Excel"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            ExportHelper.ExportToExcel(dgvUsers, "المستخدمون", dialog.FileName);

            clsDialogs.Success("تم تصدير البيانات بنجاح.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تصدير قائمة المستخدمين إلى Excel");
            clsDialogs.Error("تعذر تصدير البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
