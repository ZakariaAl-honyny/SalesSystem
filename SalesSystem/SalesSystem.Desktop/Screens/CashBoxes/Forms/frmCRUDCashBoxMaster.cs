using System.Data;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Screens.CashBoxes.Forms;

/// <summary>
/// شاشة موحّدة (Master Form) لدليل الصناديق.
/// تجمع: بحث مباشر + شبكة + نموذج إدخال/تعديل في شاشة واحدة،
/// وتعتمد على <c>_editId</c> (null = إضافة، &gt; 0 = تعديل).
/// </summary>
public partial class frmCRUDCashBoxMaster : Form
{
    private readonly IServiceProvider _serviceProvider;

    private ICashBoxDesktopService CashBoxService => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();

    // ── State ────────────────────────────────────────────────────────────────
    private readonly Dictionary<int, CashBoxDto> _cashBoxesById = new();
    private DataTable _cashBoxesTable = new();
    private DataView _cashBoxesView = new();

    /// <summary>هل آخر تحميل ناجح ضمّ السجلات المعطّلة (حسب أدوات التصفية لحظة التحميل)؟</summary>
    private bool _loadedIncludeInactive;

    /// <summary>null = إضافة صندوق جديد، &gt; 0 = تعديل صندوق قائم.</summary>
    private int? _editId;

    /// <summary>
    /// حالة الشاشة (آلة الحالة): تبدأ دائماً بوضع العرض <see cref="EntryMode.Browsing"/>
    /// حيث كل حقول الإدخال **معطّلة**، ولا تُفعَّل إلا بزر «جديد» أو باختيار سجل من الشبكة (RULE-N149).
    /// </summary>
    private EntryMode _mode = EntryMode.Browsing;

    /// <summary>
    /// حجز عملية «إعادة تنشيط» جارية (RULE-N92): يمنع النقر المزدوج ويُعطّل الزر أثناء التنفيذ.
    /// </summary>
    private bool _reactivateBusy;

    /// <summary>
    /// قفل عملية كتابة جارية (حفظ/تعطيل): يمنع إرسال طلبين متتاليين ويُعطّل أزرار الوضع
    /// عبر <see cref="_ApplyModeState"/> وحدها — لا تُضبط حالة أي زر داخل المعالجات (RULE-N150).
    /// </summary>
    private bool _busy;

    /// <summary>نص شريط العنوان الأساسي، تُضاف إليه لاحقة الوضع الحالي.</summary>
    private const string FormTitle = "(( دليل الصناديق ))";

    /// <summary>يمنع انطلاق التصفية أثناء تهيئة أدوات التصفية في المُنشئ/التحميل/المسح (G8-N3).</summary>
    private bool _isInitializing = true;

    /// <summary>أوضاع شاشة الإدخال — آلة الحالة التي تحكم تفعيل الحقول والأزرار (RULE-N150).</summary>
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
    private frmCRUDCashBoxMaster()
    {
        InitializeComponent();
    }

    public frmCRUDCashBoxMaster(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
        // RULE-N191 — Enter داخل لوحة المحرر يتبع ترتيب العرض (صفاً صفاً من اليمين لليسار) ثم يُسلِّم التركيز لزر الوضع.
        KeyboardHelper.WireEnterAsTab(pnlFields, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // الأزرق الفاتح للحقل النشط
        KeyboardHelper.WireArrowNavigation(this); // أسهم RTL: يمين=رجوع، يسار=تالي

        // RULE-N180..N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + ومضة رفض عند مغادرة حقل مطلوب فارغ.
        // ترتيب إلزامي: بعد WireFocusHighlight (أعلاه) لأن ترتيب اشتراك Leave يحسم مَن يرسم الخلفية أخيراً.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtName, "اسم الصندوق مطلوب"));

        // أزرار الوضع (إضافة/تعديل/حذف/مسح التصفية) تتغير حالة تفعيلها حسب السجل المحدد،
        // لذا نحتاج مظهراً رمادياً واضحاً عند التعطيل (RULE-N43).
        KeyboardHelper.WireButtonDisabledVisual(btnSave, btnEdit, btnDelete, btnReactivate, btnRefresh, btnClearFilters);

        // الاختصارات الموحّدة (RULE-N47): F2 جديد · F5 تحديث · Delete تعطيل · Esc إلغاء/مسح التصفية.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Delete, _GlobalDelete),
            (Keys.Escape, _GlobalEscape));

        // Enter = الزر الأساسي للوضع الحالي: عرض ⇒ «جديد» · إضافة ⇒ «إضافة» · تعديل ⇒ «تعديل» (RULE-N147).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N60: أدوات التصفية تُقرأ بالمؤشر — «الحالة: الكل» افتراضياً (G8-01: بحث مباشر بلا «تصفية بـ»).
        cbStatus.SelectedIndex = 0;
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── Global Shortcuts ──────────────────────────────────────────────────────

    /// <summary>Delete: تعطيل السجل المحدد — يُتجاهل أثناء الكتابة داخل أي حقل إدخال.</summary>
    private void _GlobalDelete()
    {
        if (KeyboardHelper.IsTextInputFocused(this)) return;   // بيت واحد — لا نسخة محلية (RULE-N169)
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
    /// أدوات التصفية ← قائمة الصناديق ← المحرر ووضع العرض.
    /// </summary>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            _ClearFilterInputs();          // التصفية تعود للافتراضي
            await _LoadCashBoxesAsync();   // إعادة قراءة الصناديق (يعيد تطبيق التصفية والملخّص)
            _ResetForm();                  // تفريغ المحرر + وضع العرض + الحقول معطّلة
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

    /// <summary>زر الخروج: إغلاق شاشة دليل الصناديق.</summary>
    private void btnClose_Click(object? sender, EventArgs e) => Close();

    // ── Form Load ─────────────────────────────────────────────────────────────

    private async void frmCRUDCashBoxMaster_Load(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            await _LoadCashBoxesAsync();
            _ResetForm();
            ApplyGreenTheme(); // RULE-N50 — آخر خطوة في مسار التحميل
            _isInitializing = false;   // من هنا تصبح التصفية حيّة (G8-N3)
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل دليل الصناديق");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isInitializing = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستدعى أخيراً بعد ThemeHelper ليردّ الألوان.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvCashBoxes);

        // RULE-N22 — شبكة عرض: السلوك تعلنه الشاشة نفسها (ApplyGrid لا يلمسه)
        dgvCashBoxes.ReadOnly = true;
        dgvCashBoxes.AllowUserToAddRows = false;
        dgvCashBoxes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCashBoxes.MultiSelect = false;

        lblSummary.ForeColor = GreenThemeHelper.TextStrong;   // RULE-N53

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }

    // ── Data Loading ──────────────────────────────────────────────────────────

    private async Task _LoadCashBoxesAsync()
    {
        // includeInactive يُمرَّر من الخدمة وفق «إظهار غير النشط» أو تصفية «معطّل» (حتى لا تُفرغ الشبكة).
        bool includeInactive = chkShowInactive.Checked || cbStatus.SelectedIndex == 2;

        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("IsActive", typeof(bool));

        try
        {
            var result = await CashBoxService.GetAllAsync(includeInactive);

            if (result.IsSuccess && result.Value != null)
            {
                // لا تُفرَّغ الذاكرة عند فشل التحميل: المحرر قد يمسك سجلاً محدداً (RULE-N92).
                _cashBoxesById.Clear();
                _loadedIncludeInactive = includeInactive;

                foreach (var c in result.Value)
                {
                    _cashBoxesById[c.Id] = c;
                    table.Rows.Add(
                        c.Id,
                        c.Name,
                        c.Description ?? "",
                        c.IsActive);
                }
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة الصناديق.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل قائمة الصناديق");
            clsDialogs.Error("تعذر تحميل قائمة الصناديق. يرجى إعادة المحاولة.");
        }
        finally
        {
            _cashBoxesTable = table;
            _cashBoxesView = new DataView(_cashBoxesTable);
            dgvCashBoxes.DataSource = _cashBoxesView;
            _ApplyGridHeaders();
            _ApplyFilter();
            _ApplyRowColoring();
        }
    }

    /// <summary>
    /// عناوين أعمدة الشبكة بالعربية.
    /// لا يعتمد DataGridView على <c>DataColumn.Caption</c> عند الربط بـ <see cref="DataView"/>،
    /// لذا تُضبط <c>HeaderText</c> صراحةً بعد إسناد <c>DataSource</c>.
    /// </summary>
    private void _ApplyGridHeaders()
    {
        foreach (DataGridViewColumn column in dgvCashBoxes.Columns)
        {
            column.HeaderText = column.DataPropertyName switch
            {
                "Id" => "رقم الصندوق",
                "Name" => "اسم الصندوق",
                "Description" => "الوصف",
                "IsActive" => "نشط",
                _ => column.HeaderText
            };
        }
    }

    private void _ApplyRowColoring()
    {
        GridRowHelper.ApplyInactiveRowStyle(dgvCashBoxes, "IsActive");
    }

    // ── Search / Filter (DataView.RowFilter) ──────────────────────────────────

    private void txtSearch_TextChanged(object? sender, EventArgs e) => _ApplyFilter();

    private async void chkShowInactive_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isInitializing) return;

        try
        {
            await _ApplyFilterWithInactiveReloadAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث عرض الصناديق");
            clsDialogs.Error("تعذر تحديث عرض الصناديق. يرجى إعادة المحاولة.");
        }
    }

    private async void cbStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isInitializing) return;

        try
        {
            await _ApplyFilterWithInactiveReloadAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث عرض الصناديق");
            clsDialogs.Error("تعذر تحديث عرض الصناديق. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// إن طلبت أدوات التصفية السجلات المعطّلة ولم تكن محمَّلة تُعاد القراءة من الخدمة
    /// بـ<c>includeInactive</c>، وإلا تُطبَّق التصفية الفورية على المحمَّل (RULE-N59).
    /// </summary>
    private async Task _ApplyFilterWithInactiveReloadAsync()
    {
        bool needsInactive = chkShowInactive.Checked || cbStatus.SelectedIndex == 2;

        if (needsInactive && !_loadedIncludeInactive)
            await _LoadCashBoxesAsync();
        else
            _ApplyFilter();
    }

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

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح» و«تحديث».</summary>
    private void _ClearFilterInputs()
    {
        // G8-N3: لا تُطلق المعالجات (reload/تصفية) أثناء إرجاع القيم إلى الافتراضي —
        // ثم يُطبَّق «_ApplyFilter» مرة واحدة في «_ClearAllFilters» فيطابق الملخص المعروض.
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            txtSearch.Clear();
            cbStatus.SelectedIndex = 0;
            chkShowInactive.Checked = false;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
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
            || chkShowInactive.Checked;
    }

    /// <summary>
    /// التصفية الفورية (RULE-N59/N60): كل الحالات تُبنى من أسماء أعمدة معروفة،
    /// والاختيار يُقرأ بالمؤشر لا بالنص العربي، والقيمة تُهرَّب قبل بنائها في RowFilter.
    /// </summary>
    private void _ApplyFilter()
    {
        if (_cashBoxesView is null || _cashBoxesView.Table is null) return;
        if (txtSearch is null || cbStatus is null || chkShowInactive is null)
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

        // ── البحث المباشر (G8-01 / L-07): الاسم أو الرقم معاً — نفس أعمدة «تصفية بـ» السابقة ──
        if (text.Length > 0)
            conditions.Add(RowFilterHelper.Text(text, "Name", "CONVERT(Id, 'System.String')"));

        // RULE-N60: القيمة مُهرَّبة، وإن فشل بناء الصيغة تُترك التصفية السابقة كما هي (لا سقوط إلى «بلا تصفية»).
        try
        {
            _cashBoxesView.RowFilter = conditions.Count > 0 ? string.Join(" AND ", conditions) : "";
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تطبيق تصفية دليل الصناديق — أُبقيت التصفية السابقة كما هي");
        }

        _ApplyRowColoring();
        _UpdateSummary();
        _UpdateClearFiltersState();
    }

    /// <summary>
    /// شريط الملخص (RULE-N61): المعروض من الإجمالي + النشط/المعطّل،
    /// ويُعاد حسابه بعد كل تصفية وكل تحميل.
    /// ملاحظة: `CashBoxDto` لا يحمل رصيداً، لذا لا يُعرض «إجمالي الأرصدة» هنا.
    /// </summary>
    private void _UpdateSummary()
    {
        if (lblSummary is null || _cashBoxesView?.Table is null) return;

        int total = _cashBoxesTable.Rows.Count;
        int shown = _cashBoxesView.Count;

        int active = 0, inactive = 0;

        foreach (DataRowView row in _cashBoxesView)
        {
            if (row["IsActive"] is bool isActive && isActive) active++;
            else inactive++;
        }

        // الأعداد تُنسَّق من البيت الواحد clsFormat.Number — لا ToString() ولا إدراج خام (RULE-N169)
        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — "
            + $"نشط: {clsFormat.Number(active)} · معطّل: {clsFormat.Number(inactive)}";

        // «لا توجد بيانات» يُعلن في شريط الملخص بدل إضافة صف وهمي إلى الشبكة
        // (الصف الوهمي يُفسد التصدير والتصفية — RULE-N22 / RULE-N61).
        if (shown == 0) lblSummary.Text += " — لا توجد بيانات مطابقة";
    }

    // ── Grid Selection ────────────────────────────────────────────────────────

    private void dgvCashBoxes_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        try
        {
            if (e.RowIndex < 0) return;
            if (dgvCashBoxes.Rows[e.RowIndex].DataBoundItem is not DataRowView row) return;
            if (row["Id"] is not int id || id <= 0) return;

            _FillForm(id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار صندوق من الشبكة");
            clsDialogs.Error("تعذر عرض بيانات الصندوق المحدد. يرجى إعادة المحاولة.");
        }
    }

    private void _FillForm(int cashBoxId)
    {
        if (!_cashBoxesById.TryGetValue(cashBoxId, out var c)) return;

        _editId = cashBoxId;
        _mode = EntryMode.Editing;   // RULE-N151: اختيار سجل من الشبكة = وضع التعديل

        RequiredFieldHelper.Clear(this);   // البيت الواحد (RULE-N169) — لا SetError محلي

        txtCode.Text = cashBoxId.ToString();
        txtName.Text = c.Name;
        txtDescription.Text = c.Description ?? "";

        // بعد تعبئة الحقول: تفعيلها + ضبط الأزرار + تحديث شريط الوضع.
        _ApplyModeState();
    }

    // ── Mode / Reset ──────────────────────────────────────────────────────────

    /// <summary>
    /// آلة الحالة المركزية للشاشة (RULE-N150): تفعيل/تعطيل حقول الإدخال، وحالة كل زر، ونص شريط الوضع،
    /// والزر الأساسي لـ Enter. تُستدعى بعد **كل** انتقال حالة:
    /// تحميل · «جديد» · اختيار سجل · حفظ ناجح · حذف · إلغاء · «تحديث».
    /// </summary>
    private void _ApplyModeState()
    {
        bool editingSession = _mode != EntryMode.Browsing;

        if (!editingSession) RequiredFieldHelper.Clear(this);   // وضع العرض: لا علامات مطلوبة على حقول معطّلة

        _SetEditorEnabled(editingSession);

        // آلة حالة الأزرار (RULE-N43): «إضافة» في الإضافة، «تعديل» عند وجود سجل محدد،
        // و«تعطيل» للسجل **النشط** فقط (RULE-N92: لا يُعطَّل سجل معطّل أصلاً).
        btnNew.Enabled = true;
        btnRefresh.Enabled = true;
        btnClose.Enabled = true;
        btnSave.Enabled = _mode == EntryMode.Adding && !_busy;
        btnEdit.Enabled = _mode == EntryMode.Editing && !_busy;
        btnDelete.Enabled = _mode == EntryMode.Editing && _SelectedIsActive() && !_busy;

        _UpdateReactivateButton();   // RULE-N92: إعادة التنشيط للسجل المعطّل المحدد فقط

        _UpdateModeHeader();         // RULE-N44

        // RULE-N147: Enter يُنفِّذ الزر الأساسي للوضع الحالي (ويُبرزه كزر افتراضي للشاشة).
        AcceptButton = _PrimaryActionButton();
    }

    /// <summary>
    /// آلة حالة زر «إعادة تنشيط» (RULE-N92): مفعّل **فقط** في وضع التعديل عند تحديد سجل
    /// غير نشط، ومعطّل عند عدم وجود تحديد أو كون السجل نشطاً أو أثناء عملية جارية.
    /// </summary>
    private void _UpdateReactivateButton()
    {
        bool hasSelection = _mode == EntryMode.Editing && _editId is > 0;

        btnReactivate.Enabled = hasSelection && !_SelectedIsActive() && !_reactivateBusy;   // RULE-N92
    }

    /// <summary>هل السجل المحدد في المحرّر نشط؟ (يُقرأ من النسخة المحفوظة لا من نص الحقل).</summary>
    private bool _SelectedIsActive()
        => _editId is int id
           && _cashBoxesById.TryGetValue(id, out var cashBox)
           && cashBox.IsActive;

    /// <summary>
    /// الزر الأساسي للوضع الحالي (RULE-N147): عرض ⇒ «جديد» · إضافة ⇒ «إضافة» · تعديل ⇒ «تعديل».
    /// يُقرأ عند كل ضغطة Enter وعند كل انتقال حالة.
    /// </summary>
    private Button? _PrimaryActionButton() => _mode switch
    {
        EntryMode.Browsing => btnNew,
        EntryMode.Adding => btnSave,
        EntryMode.Editing => btnEdit,
        _ => null
    };

    /// <summary>حقول المحرر التي تُعطَّل في وضع العرض وتُفعَّل عند «جديد» أو عند تحديد سجل.</summary>
    private Control[] _EditorInputs() => new Control[]
    {
        txtName, txtDescription
    };

    /// <summary>تفعيل أو تعطيل كل حقول المحرر دفعة واحدة (txtCode يبقى للقراءة دائماً).</summary>
    private void _SetEditorEnabled(bool enabled)
    {
        foreach (var input in _EditorInputs())
            input.Enabled = enabled;
    }

    /// <summary>
    /// شريط الوضع (RULE-N44): «وضع العرض» افتراضياً · «إضافة صندوق جديد» · «تعديل صندوق: &lt;الاسم&gt;».
    /// </summary>
    private void _UpdateModeHeader()
    {
        lblMode.Text = _mode switch
        {
            EntryMode.Adding => $"{FormTitle} — إضافة صندوق جديد",
            EntryMode.Editing => $"{FormTitle} — تعديل صندوق: {txtName.Text.Trim()}",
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

        RequiredFieldHelper.Clear(this);   // البيت الواحد (RULE-N169)

        txtCode.Clear();
        txtName.Clear();
        txtDescription.Clear();

        dgvCashBoxes.ClearSelection();

        _ApplyModeState();   // الحقول معطّلة + «جديد» فقط + شريط الوضع = وضع العرض
        btnNew.Focus();
    }

    /// <summary>
    /// بدء إدخال صندوق جديد (زر «جديد» / F2): تفريغ الحقول ثم **تفعيلها** وتحويل شريط الوضع
    /// إلى «إضافة صندوق جديد» (RULE-N151).
    /// </summary>
    private void _StartNewEntry()
    {
        _ResetForm();

        _mode = EntryMode.Adding;
        _ApplyModeState();

        txtName.Focus();
    }

    // ── Buttons ───────────────────────────────────────────────────────────────

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntry();

    /// <summary>زر الإضافة: يُضيف صندوقاً جديداً دائماً (لا يعتمد على الاختيار في الشبكة).</summary>
    private void btnSave_Click(object? sender, EventArgs e) => _ = _SaveAsync(edit: false);

    /// <summary>زر التعديل: يُحدّث الصندوق المحدد فقط.</summary>
    private void btnEdit_Click(object? sender, EventArgs e) => _ = _SaveAsync(edit: true);

    /// <summary>
    /// حفظ الصندوق: <paramref name="edit"/> = false → إضافة جديدة، true → تعديل السجل المحدد (<c>_editId</c>).
    /// </summary>
    private async Task _SaveAsync(bool edit)
    {
        if (_busy) return;

        // التعديل بدون سجل محدد لا معنى له.
        if (edit && _editId is null) return;

        // الحقول المطلوبة: الحكم والعَلم في البيت الواحد RequiredFieldHelper (RULE-N172/RULE-N184) —
        // يُوسَم **كل** ناقص (أيقونة ✗ + ومضة رفض) ثم ينتقل المؤشر إلى أوله، والأزرار تبقى مفعّلة.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        // رسالة تأكيد قبل التعديل (مثل رسالة تأكيد الحذف).
        if (edit)
        {
            string editName = txtName.Text.Trim();
            if (!clsDialogs.ConfirmEdit($"هل أنت متأكد من تعديل الصندوق \"{editName}\"؟"))
                return;
        }

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _ApplyModeState();   // تعطيل أزرار الوضع أثناء العملية (المصدر الوحيد لحالة الأزرار)

        try
        {
            string name = txtName.Text.Trim();
            string? description = string.IsNullOrWhiteSpace(txtDescription.Text)
                ? null
                : txtDescription.Text.Trim();

            Result<CashBoxDto> result;

            if (edit)
            {
                var request = new UpdateCashBoxRequest(name, description);
                result = await CashBoxService.UpdateAsync(_editId!.Value, request);
            }
            else
            {
                var request = new CreateCashBoxRequest(name, Description: description);
                result = await CashBoxService.CreateAsync(request);
            }

            if (result.IsSuccess && result.Value != null)
            {
                clsDialogs.Success(edit ? "تم تعديل الصندوق بنجاح." : "تمت إضافة الصندوق بنجاح.");

                // بعد الحفظ الناجح (إضافة أو تعديل): يصبح السجل محفوظاً ومحدداً → وضع التعديل،
                // ثم تحديث القائمة وإعادة تعبئة الحقول من البيانات المحفوظة (تحديث تلقائي — RULE-N151).
                _editId = result.Value.Id;
                _mode = EntryMode.Editing;

                await _LoadCashBoxesAsync();
                _FillForm(result.Value.Id);   // يعبّئ الحقول ويضبط الأزرار وشريط الوضع
                _ApplyModeState();            // ضمان الحالة حتى لو لم يُعثر على السطر
                _SelectGridRow(result.Value.Id);
            }
            else
            {
                clsDialogs.Warning($"لم يتم حفظ الصندوق.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ الصندوق");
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
            clsDialogs.Warning("يرجى اختيار صندوق من القائمة أولاً.");
            return;
        }

        string name = txtName.Text.Trim();

        if (!clsDialogs.Confirm($"هل أنت متأكد من حذف (تعطيل) الصندوق \"{name}\"؟"))
            return;

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _ApplyModeState();   // تعطيل أزرار الوضع أثناء العملية (RULE-N150)

        try
        {
            var result = await CashBoxService.DeactivateAsync(id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم تعطيل الصندوق بنجاح.");

                // بعد الحذف: الرجوع إلى وضع العرض (الحقول معطّلة) ثم تحديث القائمة تلقائياً.
                _ResetForm();
                await _LoadCashBoxesAsync();
                _ApplyModeState();   // يضمن بقاء الحقول معطّلة بعد إعادة التحميل
            }
            else
            {
                clsDialogs.Warning($"لم يتم تعطيل الصندوق.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تعطيل الصندوق {CashBoxId}", id);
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

    /// <summary>
    /// إعادة تنشيط صندوق معطَّل (RULE-N90…RULE-N94): الزر مفعّل فقط على سطر غير نشط،
    /// والخدمة تُنفِّذ الدورة كاملة داخل معاملة واحدة.
    /// </summary>
    private async void btnReactivate_Click(object? sender, EventArgs e)
    {
        if (_busy) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار صندوق معطّل من القائمة أولاً.");
            return;
        }

        if (!_cashBoxesById.TryGetValue(id, out var cashBox))
        {
            clsDialogs.Warning("تعذر العثور على بيانات الصندوق المحدد. يرجى تحديث القائمة.");
            return;
        }

        if (cashBox.IsActive)
        {
            clsDialogs.Warning("الصندوق المحدد نشط بالفعل.");
            _UpdateReactivateButton();
            return;
        }

        if (_reactivateBusy) return;

        if (!clsDialogs.Confirm($"هل تريد إعادة تنشيط الصندوق \"{cashBox.Name}\"؟"))
            return;

        Cursor = Cursors.WaitCursor;
        _busy = true;
        _reactivateBusy = true;
        _UpdateReactivateButton();

        try
        {
            var result = await CashBoxService.ReactivateAsync(id);

            if (result.IsSuccess)
            {
                Log.Information("أُعيد تنشيط الصندوق {CashBoxId} ({CashBoxName}) بنجاح", id, cashBox.Name);

                clsDialogs.Success("تم إعادة تنشيط الصندوق بنجاح.");

                // بعد إعادة التنشيط يصبح السجل نشطاً؛ فلتر «معطّل» كان سيخفيه، فنعيده إلى «الكل»
                // كي يبقى السطر محدَّداً بعد إعادة التحميل (RULE-N94).
                if (cbStatus.SelectedIndex == 2) cbStatus.SelectedIndex = 0;

                await _LoadCashBoxesAsync();

                // تحديث تلقائي: إعادة تعبئة المحرر + إبقاء السطر محدَّداً + ضبط الأزرار (RULE-N151).
                _editId = id;
                _FillForm(id);
                _SelectGridRow(id);
                _ApplyModeState();   // السجل نشط بعد إعادة التنشيط → زر إعادة التنشيط معطّل
            }
            else
            {
                Log.Warning("تعذر إعادة تنشيط الصندوق {CashBoxId}. السبب: {Error}", id, result.Error);

                clsDialogs.Warning($"تعذر إعادة تنشيط الصندوق.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تنشيط الصندوق {CashBoxId}", id);
            clsDialogs.Error("حدث خطأ أثناء إعادة التنشيط. يرجى إعادة المحاولة.");
        }
        finally
        {
            _busy = false;
            _reactivateBusy = false;
            _ApplyModeState();   // يُعيد ضبط زر إعادة التنشيط وحالة بقية الأزرار والحقول
            Cursor = Cursors.Default;
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private void _SelectGridRow(int cashBoxId)
    {
        foreach (DataGridViewRow row in dgvCashBoxes.Rows)
        {
            if (GridRowHelper.TryGetInt(row, "Id", out var id) && id == cashBoxId)
            {
                row.Selected = true;
                if (GridRowHelper.Cell(row, "Name") is { } nameCell) dgvCashBoxes.CurrentCell = nameCell;
                break;
            }
        }
    }

    // ── Context Menu / Double click (RULE-N23) ────────────────────────────────

    /// <summary>النقر المزدوج على السطر = تحميل بياناته في المحرّر (نفس مسار النقر المفرد).</summary>
    private void dgvCashBoxes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        dgvCashBoxes_CellClick(sender, e);
    }

    /// <summary>
    /// حالة بنود قائمة السياق قبل ظهورها (RULE-N23): بنود التعديل/التعطيل تُفعَّل فقط عند
    /// وجود سطر محدد، وتتبع آلة حالة الأزرار نفسها (RULE-N43) بلا منطق مكرر.
    /// </summary>
    private void cmsGrid_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        bool hasRow = dgvCashBoxes.CurrentRow?.DataBoundItem is DataRowView;

        mnuEdit.Enabled = hasRow;
        mnuDeactivate.Enabled = hasRow && btnDelete.Enabled;
        mnuRefresh.Enabled = btnRefresh.Enabled;
        mnuExport.Enabled = dgvCashBoxes.Rows.Count > 0;
    }

    /// <summary>تعديل السطر المحدد = تحميله في المحرّر ثم نقل المؤشر إلى أول حقل.</summary>
    private void mnuEdit_Click(object? sender, EventArgs e)
    {
        if (dgvCashBoxes.CurrentRow is not DataGridViewRow row) return;

        dgvCashBoxes_CellClick(dgvCashBoxes, new DataGridViewCellEventArgs(0, row.Index));
        txtName.Focus();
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
            if (dgvCashBoxes.Rows.Count == 0)
            {
                clsDialogs.Warning("لا توجد بيانات معروضة للتصدير.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"دليل_الصناديق_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                Title = "تصدير دليل الصناديق إلى Excel"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            ExportHelper.ExportToExcel(dgvCashBoxes, "الصناديق", dialog.FileName);

            clsDialogs.Success("تم تصدير البيانات بنجاح.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تصدير دليل الصناديق إلى Excel");
            clsDialogs.Error("تعذر تصدير البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
