using System.Data;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common.Enums;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

public partial class frmListInventoryAdjustments : Form
{
    /// <summary>RULE-N46: لون الحقل النشط الموحّد.</summary>
    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    private readonly IServiceProvider _serviceProvider;

    private DataTable _adjustmentsTable = new();
    private DataView _adjustmentsView = new();
    private DataView _displayView = new();
    private InventoryAdjustmentDto? _selectedAdjustment;

    // ── حالة التسوية كما يخزّنها العمود الخفي «Status» — ثوابت من تعداد InventoryCountStatus بدل الأرقام (G7-F5) ──
    private const string StatusColumn = "Status";
    private const byte AdjustmentDraft = (byte)InventoryCountStatus.Draft;
    private const byte AdjustmentPosted = (byte)InventoryCountStatus.Posted;
    private const byte AdjustmentCancelled = (byte)InventoryCountStatus.Cancelled;

    // يبدأ true حتى لا تنطلق تصفية من داخل المنشئ قبل اكتمال تهيئة أدوات التصفية.
    private bool _isInitializing = true;

    // G7-F5: حارس انشغال حول await (تحميل · ترحيل · إلغاء) — يمنع النداء المزدوج/المتداخل.
    private bool _isBusy;

    /// <summary>RULE-N148: المدى الزمني الافتراضي وقت الإنشاء («هذا الشهر») — يعيده «مسح التصفية» و«تحديث».</summary>
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    public frmListInventoryAdjustments(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        // RULE-N148 — القيم الافتراضية لأدوات التصفية تُلتقط وقت الإنشاء: من أول الشهر الحالي حتى اليوم.
        var today = DateTime.Today;
        _defaultFrom = new DateTime(today.Year, today.Month, 1);
        _defaultTo = today;

        InitializeComponent();
        txtFilterValue.PlaceholderText = "ابحث برقم التسوية أو المستودع أو السبب...";   // G7-M3 — بحث مباشر بلا حقل اختيار
        _LoadStatusOptions();   // نصوص الحالة من البيت الواحد — مرة واحدة في المُنشئ (RULE-N169)

        // RULE-N40…N46 — تنقل وتحديد وتظليل وأسهم RTL.
        // RULE-N191/N193: نطاق التصفية بترتيب العرض فلا يبتلع AcceptButton ضغطة Enter بزر «تسوية جديدة».
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);
        KeyboardHelper.WireArrowNavigation(this);

        // RULE-N43 — الأزرار المعطّلة تظهر رمادية باهتة (ومسح التصفية معطّل ما لم توجد تصفية نشطة).
        KeyboardHelper.WireButtonDisabledVisual(btnAdd, btnView, btnPost, btnCancelAdjustment, btnCancelDraft, btnRefresh, btnClearFilters);

        // RULE-N47 — F2 جديد · F3 عرض · F4 ترحيل · F5 تحديث · Delete إلغاء (مسودة/مرحّل حسب حالة السطر) · Esc مسح/خروج.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnAdd.PerformClick()),
            (Keys.F3, () => { if (btnView.Enabled) btnView.PerformClick(); }),
            (Keys.F4, () => { if (btnPost.Enabled) btnPost.PerformClick(); }),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Delete, () =>
            {
                if (!dgvAdjustments.ContainsFocus)
                    return;

                // G7-F5: Delete يوجّه للإجراء المناسب لحالة السطر — إلغاء المسودة أو إلغاء الترحيل.
                byte status = _SelectedRowStatus();
                if (status == AdjustmentDraft)
                    _CancelDraft();
                else if (status == AdjustmentPosted)
                    _CancelAdjustment();
            }),
            (Keys.Escape, _GlobalEscape));

        // RULE-N147: Enter = الزر الأساسي للشاشة («تسوية جديدة») خارج حقول الإدخال.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        _SetupToolTips();
        ApplyUiTheme();
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    /// <summary>RULE-N147: الزر الأساسي لهذه الشاشة — «تسوية جديدة» (ثابت، بلا آلة إدخال — RULE-N101).</summary>
    private Button? _PrimaryActionButton() => btnAdd;

    /// <summary>RULE-N04 — الخدمة تُحل من الحاوية ولا تُنشأ يدوياً.</summary>
    private IInventoryAdjustmentDesktopService DesktopService
        => _serviceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>();

    // ── المظهر ─────────────────────────────────────────────────────────────────────

    /// <summary>RULE-N47 — تلميح لكل زر مع اختصاره.</summary>
    private void _SetupToolTips()
    {
        toolTip1.SetToolTip(btnAdd, "تسوية مخزون جديدة (F2)");
        toolTip1.SetToolTip(btnView, "عرض تفاصيل التسوية المحددة (F3)");
        toolTip1.SetToolTip(btnPost, "ترحيل التسوية المحددة (مسودة فقط) (F4)");
        toolTip1.SetToolTip(btnCancelDraft, "إلغاء التسوية المسودة المحددة بلا عكس مخزون (Delete)");
        toolTip1.SetToolTip(btnCancelAdjustment, "إلغاء ترحيل التسوية المحددة — المرحّلة فقط (Delete)");
        toolTip1.SetToolTip(btnRefresh, "تحديث القائمة من الخدمة (F5)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة");
        toolTip1.SetToolTip(txtFilterValue, "اكتب لتصفية فورية: رقم التسوية · المستودع · السبب — Esc يمسح");
        toolTip1.SetToolTip(cbStatus, "تصفية حسب حالة التسوية");
        toolTip1.SetToolTip(dtpFrom, "بداية النطاق الزمني لتاريخ الإنشاء");
        toolTip1.SetToolTip(dtpTo, "نهاية النطاق الزمني لتاريخ الإنشاء");
        toolTip1.SetToolTip(btnRangeToday, "تسويات اليوم فقط");
        toolTip1.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
        toolTip1.SetToolTip(btnRange30, "آخر 30 يوماً");
        toolTip1.SetToolTip(chkOnlyCancelled, "إظهار التسويات الملغاة فقط");
        toolTip1.SetToolTip(chkIncludeCancelled, "إظهار التسويات الملغاة ضمن القائمة (تُمسح مع «مسح التصفية»)");
    }

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N54) — الترتيب إلزامي.</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);      // RULE-N53
        GreenThemeHelper.ApplyGrid(dgvAdjustments); // RULE-N51

        // RULE-N22: سلوك شبكة العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه (RULE-N52).
        dgvAdjustments.ReadOnly = true;
        dgvAdjustments.AllowUserToAddRows = false;
        dgvAdjustments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAdjustments.MultiSelect = false;

        GreenThemeHelper.Apply(this);               // ← الأخير دائماً (RULE-N50)
    }

    // ── Grid Setup ─────────────────────────────────────────────────────────────────

    private DataGridViewColumn _MakeColumn(string name, string header, int fill, int min)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = name,
            MinimumWidth = min,
            FillWeight = fill,
            ReadOnly = true,
        };
    }

    private void _SetupGridColumns()
    {
        // RULE-N22/N179 — الأعمدة معلنة أدناه؛ AutoGenerateColumns يمنع ظهور الأعمدة الداخلية
        // (CreatedAtKey / Status) كأعمدة إضافية في الشبكة ويكون آمناً على إعادة التهيئة (F5).
        dgvAdjustments.AutoGenerateColumns = false;
        dgvAdjustments.Columns.Clear();

        // RULE-N254: العمود الأول من اليمين = معرّف قاعدة البيانات («الرقم») — لا ترقيم وهمي.
        dgvAdjustments.Columns.Add(_MakeColumn("Id", "الرقم", 5, 60));
        dgvAdjustments.Columns.Add(_MakeColumn("AdjustmentNo", "رقم التسوية", 8, 100));
        dgvAdjustments.Columns.Add(_MakeColumn("WarehouseName", "المستودع", 12, 130));
        dgvAdjustments.Columns.Add(_MakeColumn("AdjustmentTypeName", "نوع التسوية", 10, 100));
        dgvAdjustments.Columns.Add(_MakeColumn("StatusName", "الحالة", 8, 80));
        dgvAdjustments.Columns.Add(_MakeColumn("Reason", "السبب", 15, 150));
        dgvAdjustments.Columns.Add(_MakeColumn("CreatedAt", "تاريخ الإنشاء", 12, 130));

        // RULE-N179 — التاريخ يُعرض بالصيغة الحيّة من البيت الواحد (لا صيغة مكتوبة في الشاشة).
        GridFormatHelper.ApplyColumn(dgvAdjustments, "CreatedAt", GridFormatKind.DateLong);
    }

    // ── Data Loading ───────────────────────────────────────────────────────────────

    /// <summary>RULE-N25/N26: معالج async void مع try/catch و WaitCursor واستعادته في finally.</summary>
    private async void _RefreshList()
    {
        if (_isBusy)
            return;

        _isBusy = true;
        Cursor = dgvAdjustments.Cursor = Cursors.WaitCursor;
        btnRefresh.Enabled = false;

        try
        {
            // G7-F5: تُحمَّل الملغاة دائماً من الخدمة (includeInactive: true) وتُصفّى في الذاكرة —
            // الخدمة تستبعد الملغاة افتراضياً (Status == 3) فكانت «الملغاة فقط» تُعيد صفراً دائماً.
            var result = await DesktopService.GetAllAsync(includeInactive: true);

            if (!result.IsSuccess)
            {
                // G7-F5: لا تُفرِغ الشبكة عند الفشل — تُترك البيانات المعروضة سابقاً كما هي.
                clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل قائمة التسويات");
                return;
            }

            var table = _CreateTable();

            if (result.Value is { Count: > 0 })
            {
                foreach (var a in result.Value)
                {
                    table.Rows.Add(
                        a.Id,
                        a.AdjustmentNo,
                        a.WarehouseName ?? "",
                        a.AdjustmentTypeName ?? "",
                        a.StatusName ?? "",
                        a.Reason ?? "",
                        a.CreatedAt,
                        // مفتاح النطاق الزمني يُخزَّن بصيغة ثابتة قابلة للمقارنة النصية مع DateRangeText
                        // (yyyy-MM-dd …) بدل نص العرض المحلي dd/MM/yyyy — وإلا أُقصيت كل النتائج.
                        a.CreatedAt.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        a.Status);
                }
            }

            _adjustmentsTable = table;
            _adjustmentsView = new DataView(_adjustmentsTable);
            dgvAdjustments.DataSource = _adjustmentsView;
            _ApplyFilter();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة تسويات المخزون في شاشة القائمة");
            clsDialogs.Error("تعذر تحميل قائمة تسويات المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
            {
                btnRefresh.Enabled = true;
                Cursor = dgvAdjustments.Cursor = Cursors.Default;
            }
        }
    }

    /// <summary>جدول الذاكرة: الأعمدة المعروضة + عمود الحالة الخفي اللازم للتصفية والملخص.</summary>
    private static DataTable _CreateTable()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("AdjustmentNo", typeof(string));
        table.Columns.Add("WarehouseName", typeof(string));
        table.Columns.Add("AdjustmentTypeName", typeof(string));
        table.Columns.Add("StatusName", typeof(string));
        table.Columns.Add("Reason", typeof(string));
        table.Columns.Add("CreatedAt", typeof(DateTime)); // يُعرض بالصيغة الحيّة (GridFormatHelper.DateLong)
        table.Columns.Add("CreatedAtKey", typeof(string)); // "yyyy-MM-dd HH:mm" — مفتاح النطاق الزمني القابل للمقارنة
        table.Columns.Add("Status", typeof(int));         // InventoryCountStatus: مسودة · مرحّل · ملغى (لا يُعرض)
        return table;
    }

    private void _ReloadForm()
    {
        _SetupGridColumns();
        _RefreshList();
    }

    // ── التصفية الفورية (RULE-N56…N61) ─────────────────────────────────────────────

    /// <summary>
    /// التصفية الفورية بالحالة + «الملغاة فقط» + النطاق الزمني + بحث مباشر بلا حقل اختيار.
    /// لا يوجد زر بحث (RULE-N59)، والمقارنة بالحالة رقمياً لا بالنص العربي (RULE-N60).
    /// </summary>
    private void _ApplyFilter()
    {
        if (_isInitializing || _adjustmentsView.Table is null)
            return;

        var parts = new List<string>();

        // 1) الحالة (G7-F5): «الملغاة فقط» تتقدّم على قائمة الحالة؛ ثم الحالة المختارة؛
        //    وإلا فإن لم يُطلب «عرض الملغاة» تُخفى الملغاة من العرض المحلي.
        byte? status = _GetStatusFilterValue();
        if (chkOnlyCancelled.Checked)
            parts.Add(RowFilterHelper.EqualsNumber(StatusColumn, AdjustmentCancelled));
        else if (status.HasValue)
            parts.Add(RowFilterHelper.EqualsNumber(StatusColumn, status.Value));
        else if (!chkIncludeCancelled.Checked)
            parts.Add($"Status <> {((byte)AdjustmentCancelled).ToString(CultureInfo.InvariantCulture)}");

        // 2) النطاق الزمني على تاريخ الإنشاء (نطاق معكوس = يُبادَل طرفاه داخل الأداة).
        //    عمود "CreatedAtKey" النصي هو مفتاح المقارنة، وعمود "CreatedAt" يُعرض بالصيغة الحيّة فقط.
        parts.Add(RowFilterHelper.DateRangeText("CreatedAtKey", dtpFrom.Value, dtpTo.Value, exclusiveEnd: true));

        // نحفظ رقم التسوية المحدد (المفتاح الحقيقي «Id» من قاعدة البيانات) قبل أي تصفية،
        // سواء أكانت تصفية RowFilter وحدها (الحالة/التاريخ/الملغاة فقط) أم أُعيد الربط لعرض البحث.
        int? selectedId = _SelectedAdjustmentId();

        try
        {
            _adjustmentsView.RowFilter = RowFilterHelper.Build(parts);
        }
        catch (Exception ex)
        {
            // صيغة غير صالحة: تُترك التصفية السابقة كما هي — إسقاطها إلى «بلا تصفية»
            // يعرض كل السجلات ويُوهم بأنها نتيجة التصفية المطلوبة.
            Serilog.Log.Error(ex, "تعذر تطبيق تصفية تسويات المخزون — أُبقيت التصفية السابقة كما هي");
        }

        // 3) البحث المباشر (G7-M3 · RULE-N59/N60): بلا حقل اختيار — رقم التسوية · المستودع · السبب ·
        //    الحالة · الرقم، بمقارنة OrdinalIgnoreCase وبلا DataView.RowFilter لإدخال المستخدم.
        _displayView = _BuildSearchView(txtFilterValue.Text.Trim());

        // إعادة الربط فقط عند تغيّر العرض — تصفية الحالة/التاريخ وحدها تكتفي بتغيير RowFilter.
        if (!ReferenceEquals(dgvAdjustments.DataSource, _displayView))
            dgvAdjustments.DataSource = _displayView;

        // m-5: إعادة تحديد السطر نفسه بعد كل مسار (RowFilter وحده أو إعادة الربط) إن بقي ظاهراً؛
        // وإن اختفى من العرض المُصفّى فلا يُحدَّد أي سطر آخر.
        if (selectedId is int id)
            _ReselectById(id);

        _UpdateSummary();
        _UpdateButtonsState();
        _UpdateClearFiltersState();   // RULE-N148 — حالة زر «مسح التصفية» بعد كل تطبيق تصفية
    }

    /// <summary>
    /// البحث المباشر (G7-M3 · RULE-N59/N60): يطابق رقم التسوية · المستودع · السبب · الحالة · الرقم
    /// بمقارنة <see cref="StringComparison.OrdinalIgnoreCase"/> على أعمدة معروفة من الجدول (بلا نص مستخدم في RowFilter).
    /// بلا نص بحث يُعيد عرض الحالة/التاريخ نفسه؛ وإلا يعيد عرضاً جديداً فوق نسخة من نفس الجدول.
    /// </summary>
    private DataView _BuildSearchView(string text)
    {
        if (text.Length == 0)
            return _adjustmentsView;

        var filtered = _adjustmentsTable.Clone();

        foreach (DataRowView row in _adjustmentsView)
        {
            string id = Convert.ToString(row["Id"], CultureInfo.InvariantCulture) ?? string.Empty;
            string adjustmentNo = Convert.ToString(row["AdjustmentNo"], CultureInfo.InvariantCulture) ?? string.Empty;
            string warehouseName = Convert.ToString(row["WarehouseName"], CultureInfo.InvariantCulture) ?? string.Empty;
            string reason = Convert.ToString(row["Reason"], CultureInfo.InvariantCulture) ?? string.Empty;
            string statusName = Convert.ToString(row["StatusName"], CultureInfo.InvariantCulture) ?? string.Empty;

            bool matches =
                id == text
                || adjustmentNo.Contains(text, StringComparison.OrdinalIgnoreCase)
                || warehouseName.Contains(text, StringComparison.OrdinalIgnoreCase)
                || reason.Contains(text, StringComparison.OrdinalIgnoreCase)
                || statusName.Contains(text, StringComparison.OrdinalIgnoreCase);

            if (matches)
                filtered.ImportRow(row.Row);
        }

        return filtered.DefaultView;
    }

    /// <summary>m-5 — رقم التسوية المحدد حالياً (المفتاح الحقيقي «Id» من قاعدة البيانات) أو null.</summary>
    private int? _SelectedAdjustmentId()
    {
        if (dgvAdjustments.SelectedRows.Count == 0)
            return null;

        return dgvAdjustments.SelectedRows[0].DataBoundItem is DataRowView drv
               && drv.Row.Table.Columns.Contains("Id")
            ? Convert.ToInt32(drv["Id"], CultureInfo.InvariantCulture)
            : null;
    }

    /// <summary>m-5 — إعادة تحديد السطر نفسه بعد التصفية (RowFilter وحده أو إعادة الربط) إن بقي ظاهراً في العرض المُصفّى؛ وإن اختفى فلا يُحدَّد سطر آخر.</summary>
    private void _ReselectById(int id)
    {
        foreach (DataGridViewRow row in dgvAdjustments.Rows)
        {
            if (row.DataBoundItem is not DataRowView drv
                || !drv.Row.Table.Columns.Contains("Id")
                || Convert.ToInt32(drv["Id"], CultureInfo.InvariantCulture) != id)
                continue;

            row.Selected = true;
            break;
        }
    }

    /// <summary>قيمة الحالة المختارة — null = الكل.</summary>
    private byte? _GetStatusFilterValue()
    {
        if (cbStatus.SelectedIndex <= 0)
            return null;

        // فهرس القائمة = قيمة InventoryCountStatus (1 مسودة · 2 مرحّل · 3 ملغى) — RULE-N60.
        return (byte)cbStatus.SelectedIndex;
    }

    /// <summary>RULE-N61: شريط الملخص — المعروض من الكل + عدّاد كل حالة.</summary>
    private void _UpdateSummary()
    {
        int draft = 0, posted = 0, cancelled = 0;

        foreach (DataRowView row in _displayView)
        {
            switch (Convert.ToInt32(row["Status"]))
            {
                case AdjustmentDraft: draft++; break;
                case AdjustmentPosted: posted++; break;
                case AdjustmentCancelled: cancelled++; break;
            }
        }

        int shown = _displayView.Count;
        int total = _adjustmentsTable.Rows.Count;

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — مسودات: {clsFormat.Number(draft)} · مُرحَّلة: {clsFormat.Number(posted)} · ملغاة: {clsFormat.Number(cancelled)}";

        lblRecordsCount.Text = clsFormat.Number(shown);

        // سطر «لا توجد بيانات» — طبقة نصية فوق الشبكة عند فراغ النتيجة (RULE-N22).
        bool empty = shown == 0;
        lblEmpty.Visible = empty;

        if (empty)
            lblEmpty.BringToFront();
    }

    /// <summary>RULE-N43: كل زر إجراء مفعّل فقط حين تنطبق حالته على السطر المحدد (لا «أي سطر»).</summary>
    private void _UpdateButtonsState()
    {
        bool hasSelection = dgvAdjustments.SelectedRows.Count > 0;
        byte status = hasSelection ? _SelectedRowStatus() : (byte)0;

        btnView.Enabled = hasSelection;
        btnPost.Enabled = status == AdjustmentDraft;                   // الترحيل: المسودة فقط
        btnCancelDraft.Enabled = status == AdjustmentDraft;            // إلغاء المسودة: المسودة فقط (G7-F5)
        btnCancelAdjustment.Enabled = status == AdjustmentPosted;      // إلغاء الترحيل: المرحّل فقط

        // قائمة السياق تنفّذ نفس الإجراءات ⇒ تخضع لنفس آلة الحالة (لا ترحيل/إلغاء من سطر غير مطابق).
        tsmiView.Enabled = btnView.Enabled;
        tsmiPost.Enabled = btnPost.Enabled;
        tsmiCancelDraft.Enabled = btnCancelDraft.Enabled;
        tsmiCancel.Enabled = btnCancelAdjustment.Enabled;
    }

    /// <summary>
    /// حالة السطر المحدد من العمود الخفي <c>Status</c> (<see cref="InventoryCountStatus"/>:
    /// مسودة · مرحّل · ملغى) — قراءة محلية بلا نداء خدمة، فتتحدث الأزرار فور تغيير التحديد.
    /// </summary>
    private byte _SelectedRowStatus()
    {
        if (dgvAdjustments.SelectedRows.Count == 0)
            return 0;

        return dgvAdjustments.SelectedRows[0].DataBoundItem is DataRowView drv
               && drv.Row.Table.Columns.Contains(StatusColumn)
            ? Convert.ToByte(drv[StatusColumn])
            : (byte)0;
    }

    // ── Selection ──────────────────────────────────────────────────────────────────

    private async Task _SelectAdjustmentAsync()
    {
        _selectedAdjustment = null;

        if (dgvAdjustments.SelectedRows.Count == 0)
            return;

        var row = dgvAdjustments.SelectedRows[0];
        if (row.DataBoundItem is not DataRowView drv)
            return;

        int id = Convert.ToInt32(drv["Id"]);
        var result = await DesktopService.GetByIdAsync(id);
        _selectedAdjustment = result.IsSuccess ? result.Value : null;
    }

    // ── Actions ────────────────────────────────────────────────────────────────────

    private void _AddAdjustment()
    {
        var editor = _serviceProvider.GetRequiredService<frmAddUpdateInventoryAdjustment>();
        _OpenEditor(editor);
    }

    private async void _ViewDetails()
    {
        try
        {
            if (dgvAdjustments.SelectedRows.Count == 0)
                return;

            Cursor = Cursors.WaitCursor;
            await _SelectAdjustmentAsync();

            if (_selectedAdjustment is null)
            {
                clsDialogs.Warning("تعذر قراءة تفاصيل التسوية المحددة. يرجى تحديث القائمة والمحاولة مرة أخرى.");
                return;
            }

            var editor = _serviceProvider.GetRequiredService<frmAddUpdateInventoryAdjustment>();
            editor.LoadAdjustment(_selectedAdjustment.Id);
            _OpenEditor(editor);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل فتح تفاصيل تسوية المخزون من شاشة القائمة");
            clsDialogs.Error("تعذر فتح تفاصيل التسوية. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// G7-4أ (RULE-N132 — البيت الواحد): فتح المحرّر غير نمطي عبر <see cref="clsGlobal._OpenForm"/>،
    /// وإعادة قراءة القائمة عند إغلاقه (بدل الحوار النمطي). إن كانت نسخة المحرّر مفتوحة
    /// أصلاً فتُنشَّط بلا إغلاق قادم ⇒ تُحدَّث القائمة الآن (RULE-N133).
    /// </summary>
    private void _OpenEditor(Form editor)
    {
        editor.FormClosed -= _OnEditorClosed;
        editor.FormClosed += _OnEditorClosed;

        // m-3: _OpenForm يُعيد النسخة الحيّة فعلاً (القائمة المُنشَّطة أو النموذج الذي عُرض للتوّ أو null).
        var shown = clsGlobal._OpenForm(editor);

        // نسخة مفتوحة أُعيد تنشيطها بدل فتح هذه ⇒ لا إغلاق قادم لها، فتُحدَّث القائمة الآن.
        if (!ReferenceEquals(shown, editor))
            _ReloadForm();
    }

    /// <summary>إعادة قراءة القائمة بعد إغلاق المحرّر حتى لا تعرض الشاشة بيانات قديمة.</summary>
    private void _OnEditorClosed(object? sender, FormClosedEventArgs e)
    {
        if (sender is Form form)
            form.FormClosed -= _OnEditorClosed;

        if (!IsDisposed)
            _ReloadForm();
    }

    private async void _PostAdjustment()
    {
        if (_isBusy || dgvAdjustments.SelectedRows.Count == 0)
            return;

        var reload = false;
        _isBusy = true;
        Cursor = Cursors.WaitCursor;

        try
        {
            await _SelectAdjustmentAsync();

            if (_selectedAdjustment is null)
            {
                clsDialogs.Warning("تعذر قراءة التسوية المحددة. يرجى تحديث القائمة والمحاولة مرة أخرى.");
                return;
            }

            // رسالة واحدة صريحة بدل الصمت حين لا تنطبق حالة السطر على الترحيل (RULE-N43)
            if (_selectedAdjustment.Status != AdjustmentDraft)
            {
                clsDialogs.Warning("لا يمكن ترحيل هذه التسوية: الترحيل متاح للمسودات فقط.");
                return;
            }

            if (!clsDialogs.Confirm("هل أنت متأكد من ترحيل تسوية المخزون؟"))
                return;

            var result = await DesktopService.PostAsync(_selectedAdjustment.Id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم ترحيل تسوية المخزون بنجاح");
                reload = true;
            }
            else
            {
                // G7-F5: رفض عمل BLL رسالة تحذير عربية (لا «خطأ» تقني) — Error يبقى للاستثناء.
                clsDialogs.Warning(result.Error ?? "تعذر ترحيل تسوية المخزون. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل تسوية المخزون {AdjustmentId} من شاشة القائمة", _selectedAdjustment?.Id);
            clsDialogs.Error("تعذر ترحيل تسوية المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }

        if (reload && !IsDisposed)
            _ReloadForm();
    }

    private async void _CancelAdjustment()
    {
        if (_isBusy || dgvAdjustments.SelectedRows.Count == 0)
            return;

        var reload = false;
        _isBusy = true;
        Cursor = Cursors.WaitCursor;

        try
        {
            await _SelectAdjustmentAsync();

            if (_selectedAdjustment is null)
            {
                clsDialogs.Warning("تعذر قراءة التسوية المحددة. يرجى تحديث القائمة والمحاولة مرة أخرى.");
                return;
            }

            // رسالة واحدة صريحة بدل الصمت حين لا تنطبق حالة السطر على الإلغاء (RULE-N43)
            if (_selectedAdjustment.Status != AdjustmentPosted)
            {
                clsDialogs.Warning("لا يمكن إلغاء هذه التسوية: الإلغاء متاح للتسويات المرحّلة فقط.");
                return;
            }

            if (!clsDialogs.Confirm("هل أنت متأكد من إلغاء تسوية المخزون؟ لا يمكن التراجع عن هذا الإجراء."))
                return;

            var result = await DesktopService.CancelAsync(_selectedAdjustment.Id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم إلغاء تسوية المخزون بنجاح");
                reload = true;
            }
            else
            {
                // G7-F5: رفض عمل BLL رسالة تحذير عربية (لا «خطأ» تقني) — Error يبقى للاستثناء.
                clsDialogs.Warning(result.Error ?? "تعذر إلغاء تسوية المخزون. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء تسوية المخزون {AdjustmentId} من شاشة القائمة", _selectedAdjustment?.Id);
            clsDialogs.Error("تعذر إلغاء تسوية المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }

        if (reload && !IsDisposed)
            _ReloadForm();
    }

    /// <summary>
    /// G7-F5 (قرار المالك 2026-12-28): «إلغاء المسودة» — للمسودة فقط (<see cref="AdjustmentDraft"/>).
    /// <c>InventoryAdjustmentService.CancelAsync</c> يدعمها أصلاً (تعكس المخزون فقط إذا كانت مُرحَّلة).
    /// </summary>
    private async void _CancelDraft()
    {
        if (_isBusy || dgvAdjustments.SelectedRows.Count == 0)
            return;

        var reload = false;
        _isBusy = true;
        Cursor = Cursors.WaitCursor;

        try
        {
            await _SelectAdjustmentAsync();

            if (_selectedAdjustment is null)
            {
                clsDialogs.Warning("تعذر قراءة التسوية المحددة. يرجى تحديث القائمة والمحاولة مرة أخرى.");
                return;
            }

            // حارس واجهة مكافئ لرفض الخدمة: الإلغاء للمسودة فقط من هذا الإجراء (المرحّلة لها «إلغاء الترحيل»).
            if (_selectedAdjustment.Status != AdjustmentDraft)
            {
                clsDialogs.Warning("لا يمكن إلغاء المسودة: هذا الإجراء متاح للتسويات المسودة فقط.");
                return;
            }

            if (!clsDialogs.Confirm($"هل أنت متأكد من إلغاء المسودة رقم {_selectedAdjustment.AdjustmentNo}؟ لا يمكن التراجع عن هذا الإجراء."))
                return;

            var result = await DesktopService.CancelAsync(_selectedAdjustment.Id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم إلغاء المسودة بنجاح");
                reload = true;
            }
            else
            {
                clsDialogs.Warning(result.Error ?? "تعذر إلغاء المسودة. يرجى المحاولة مرة أخرى.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء مسودة تسوية المخزون {AdjustmentId} من شاشة القائمة", _selectedAdjustment?.Id);
            clsDialogs.Error("تعذر إلغاء المسودة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }

        if (reload && !IsDisposed)
            _ReloadForm();
    }

    // ── Form Events ────────────────────────────────────────────────────────────────

    private void frmListInventoryAdjustments_Load(object sender, EventArgs e)
    {
        _isInitializing = true;
        try
        {
            _ClearFilterInputs();   // التصفية تبدأ على القيم الافتراضية — بما فيها «عرض الملغاة» (RULE-N148)
        }
        finally
        {
            _isInitializing = false;
        }

        _ReloadForm();
        _UpdateClearFiltersState();   // RULE-N148 — الشاشة تُفتح على التصفية الافتراضية ⇒ الزر معطّل
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        _AddAdjustment();
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        _ViewDetails();
    }

    private void btnPost_Click(object sender, EventArgs e)
    {
        _PostAdjustment();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        _CancelAdjustment();
    }

    private void btnCancelDraft_Click(object sender, EventArgs e)
    {
        _CancelDraft();
    }

    private void btnRefresh_Click(object sender, EventArgs e)
    {
        _FullRefresh();
    }

    /// <summary>
    /// RULE-N148: «تحديث» (F5) = إعادة تحميل **كاملة**: تصفية افتراضية ← نطاق التحميل الافتراضي
    /// ← إعادة قراءة الشبكة من الخدمة ← ملخص وتحديد افتراضي.
    /// وليس بديلاً عن «مسح التصفية» الذي يمسح أدوات التصفية وحدها بلا إعادة تحميل.
    /// (هذه الشاشة لا تحتوي دليل مستودعات في المحرر — المستودع عمود عرض يأتي جاهزاً من الخدمة.)
    /// </summary>
    private void _FullRefresh()
    {
        if (_isInitializing)
            return;

        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            _ClearFilterInputs();   // أدوات التصفية تعود للافتراضي — بما فيها «عرض الملغاة»
        }
        finally
        {
            _isInitializing = wasInitializing;
        }

        _selectedAdjustment = null;      // التحديد يعود إلى الافتراضي
        dgvAdjustments.ClearSelection();

        _ReloadForm();                   // إعادة قراءة البيانات ثم تطبيق التصفية والملخص
        _UpdateClearFiltersState();
    }

    // ── أحداث التصفية الفورية ──────────────────────────────────────────────────────

    private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void txtFilterValue_TextChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void dtpTo_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void chkOnlyCancelled_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        // G7-F5: «الملغاة فقط» تتقدّم على «الحالة» بصمت ⇒ تُعطَّل قائمة الحالة ما دامت مفعّلة وتُعاد عند الإلغاء.
        cbStatus.Enabled = !chkOnlyCancelled.Checked;

        // الملغاة تُحمَّل دائماً من الخدمة (includeInactive: true) ⇒ التصفية في الذاكرة بلا إعادة تحميل.
        _ApplyFilter();
    }

    private void chkIncludeCancelled_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        // G7-F5: «عرض الملغاة» صار أداة تصفية في الذاكرة (الملغاة تُحمَّل دائماً) — يُمسح مع «مسح التصفية».
        _ApplyFilter();
    }

    private void btnRangeToday_Click(object sender, EventArgs e)
    {
        _SetDateRange(DateTime.Today, DateTime.Today);
    }

    private void btnRangeMonth_Click(object sender, EventArgs e)
    {
        _SetDateRangeThisMonth();
    }

    private void btnRange30_Click(object sender, EventArgs e)
    {
        _SetDateRange(DateTime.Today.AddDays(-29), DateTime.Today);
    }

    // ── أدوات التصفية ──────────────────────────────────────────────────────────────

    /// <summary>يضبط النطاق بلا إطلاق أحداث وسيطة ثم يُصفّي مرة واحدة.</summary>
    private void _SetDateRange(DateTime from, DateTime to)
    {
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }

        _ApplyFilter();
    }

    /// <summary>«هذا الشهر» = من أول الشهر الحالي حتى اليوم (الافتراضي ومسح Esc).</summary>
    private void _SetDateRangeThisMonth()
    {
        _SetDateRange(_defaultFrom, _defaultTo);
    }

    /// <summary>
    /// «مسح التصفية» — يمسح **أدوات التصفية فقط** ويعيد الشبكة إلى وضعها الافتراضي،
    /// بلا إعادة تحميل ولا لمس للبيانات (RULE-N148). «تحديث» هو المسؤول عن إعادة التحميل.
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        _ClearAllFilters();
        txtFilterValue.Focus();
    }

    /// <summary>
    /// خيارات تصفية الحالة: «الكل» عنصر محايد محلي (ليس نص حالة)، وبقية النصوص من البيت الواحد
    /// <see cref="DocumentTextHelper.StatusOptions"/> فلا تُكرَّر في الشاشة (RULE-N169/RULE-N172).
    /// الترتيب «الكل» ثم 1 (مسودة) · 2 (مرحل) · 3 (ملغي)، فيبقى <c>cbStatus.SelectedIndex</c>
    /// مساوياً لقيمة الحالة الرقمية في التصفية (RULE-N60).
    /// </summary>
    private void _LoadStatusOptions()
    {
        cbStatus.Items.Clear();
        cbStatus.Items.Add("الكل");   // عنصر محايد محلي — ليس نص حالة

        foreach (var option in DocumentTextHelper.StatusOptions)
            cbStatus.Items.Add(option.Text);

        cbStatus.SelectedIndex = 0;   // الافتراضي: «الكل» (بلا تغيير)
    }

    /// <summary>
    /// تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح التصفية» و«تحديث» (RULE-N148).
    /// G7-F5: «عرض الملغاة» صار أداة تصفية في الذاكرة (الملغاة تُحمَّل دائماً) ⇒ يُعاد ضبطه هنا
    /// ويدخل في حالة زر «مسح التصفية».
    /// </summary>
    private void _ClearFilterInputs()
    {
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();                 // البحث المباشر يُمسح كاملاً (G7-M3)
            cbStatus.SelectedIndex = 0;             // «الكل»
            cbStatus.Enabled = true;                // G7-F5: تُعاد قائمة الحالة مفعّلة بعد تفريغ «الملغاة فقط»
            chkOnlyCancelled.Checked = false;       // «الملغاة فقط»
            chkIncludeCancelled.Checked = false;    // «عرض الملغاة» (G7-F5)
            dtpFrom.Value = _defaultFrom;           // النطاق الافتراضي (هذا الشهر)
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
    }

    /// <summary>يمسح كل أدوات التصفية ويعيد الشبكة إلى حالتها الافتراضية بلا إعادة تحميل (RULE-N148).</summary>
    private void _ClearAllFilters()
    {
        _ClearFilterInputs();
        _ApplyFilter();
        txtFilterValue.Focus();
    }

    /// <summary>
    /// Esc — RULE-N59/RULE-N47: المؤشر داخل صندوق التصفية (<c>gbFilter</c> وحقوله) ⇒ مسح كل أدوات التصفية
    /// بلا إعادة تحميل (RULE-N148)؛ وخارجها ⇒ إغلاق الشاشة (Esc خروج).
    /// </summary>
    private void _GlobalEscape()
    {
        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        Close();
    }

    /// <summary>RULE-N43/RULE-N148: زر «مسح التصفية» مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            cbStatus.SelectedIndex > 0
            || chkOnlyCancelled.Checked
            || chkIncludeCancelled.Checked
            || !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    // ── الشبكة وقائمة السياق ───────────────────────────────────────────────────────

    private void dgvAdjustments_SelectionChanged(object sender, EventArgs e)
    {
        _UpdateButtonsState();
    }

    private void dgvAdjustments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        _ViewDetails();
    }

    private void dgvAdjustments_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
    {
        // RULE-N23 (G7-F5): النقر الأيمن يحدّد سطر التسوية أولاً حتى تعمل بنود قائمة السياق عليه.
        if (e.Button != MouseButtons.Right || e.RowIndex < 0)
            return;

        dgvAdjustments.CurrentCell = dgvAdjustments.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
    }

    private void contextMenuStrip_Opening(object sender, System.ComponentModel.CancelEventArgs e)
    {
        _UpdateButtonsState();
    }

    private void tsmiView_Click(object sender, EventArgs e)
    {
        _ViewDetails();
    }

    private void tsmiPost_Click(object sender, EventArgs e)
    {
        _PostAdjustment();
    }

    private void tsmiCancelDraft_Click(object sender, EventArgs e)
    {
        _CancelDraft();
    }

    private void tsmiCancel_Click(object sender, EventArgs e)
    {
        _CancelAdjustment();
    }
}
