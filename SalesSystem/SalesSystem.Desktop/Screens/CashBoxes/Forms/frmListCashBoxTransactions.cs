using System.ComponentModel;
using System.Data;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.CashDocuments.Forms;
using SalesSystem.Desktop.Screens.Purchases.Forms;
using SalesSystem.Desktop.Screens.Sales.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Responses;
using InvoiceStatus = SalesSystem.Common.Enums.InvoiceStatus;

namespace SalesSystem.Desktop.Screens.CashBoxes.Forms;

/// <summary>
/// شاشة حركات الصندوق (قائمة) — WinForms كلاسيكي، ومنطق الشاشة في المعالجات (RULE-N109).
/// البنية (§2.34): العنوان ← أوامر الشاشة ← بحث وتصفية ← الملخص ← الشبكة ← شريط الأسفل.
/// التصفية كاملة داخل <c>gbFilter</c> وفورية (RULE-N56…N63)، والبحث النصي عبر
/// <see cref="RowFilterHelper"/> على أعمدة معروفة فقط (RULE-N24/N60).
/// <para>
/// G8-N2: الحركات تُقرأ من المصدر الموحّد <c>ICashBoxDesktopService.GetMovementsAsync</c>
/// (نفس <c>CashMovementCalculator</c> الذي يحسب منه <c>CashBoxService.GetBalanceAsync</c>) —
/// والرصيد الجاري يُحسب على تسلسل المجموعة الكاملة حتى اليوم قبل أي تصفية، و«الرصيد» في
/// شريط الملخص = رصيد المجموعة الكاملة (لا المُصفَّاة).
/// </para>
/// </summary>
public partial class frmCashBoxTransactions : Form
{
    /// <summary>
    /// سعة رقم المستند داخل مفتاح الترتيب الرقمي: كل نوع مستند يأخذ نطاقاً مستقلاً
    /// (<c>رقم المستند &lt; 1,000,000,000</c>)، فلا يتقاطع نوعان في المفتاح نفسه.
    /// </summary>
    private const long DocumentSortSpan = 1_000_000_000L;

    /// <summary>اتجاه الحركة: 1 = وارد إلى الصندوق · -1 = صادر من الصندوق.</summary>
    private const int DirectionIn = 1;
    private const int DirectionOut = -1;

    /// <summary>حالة الملغاة من تعداد InvoiceStatus (RULE-019) — لا رقم سحري في شروط التصفية.</summary>
    private const byte CancelledStatus = (byte)InvoiceStatus.Cancelled;

    private readonly IServiceProvider _serviceProvider;

    /// <summary>جدول الحركات الموحّد — مصدر التصفية والعرض (الرصيد الجاري محسوب قبل التصفية).</summary>
    private DataTable? _movements;

    /// <summary>رصيد المجموعة الكاملة (لا المُصفَّاة) — مجموع صافي كل الحركات حتى اليوم.</summary>
    private decimal _groupBalance;

    /// <summary>يمنع التصفية الفورية أثناء التهيئة الأولية (RULE-N59).</summary>
    private bool _isInitializing = true;

    /// <summary>حارس تحميل واحد: يمنع نداءين متوازيين للصناديق أو الحركات.</summary>
    private bool _isBusy;

    private List<CashBoxDto> _cashBoxes = new();

    /// <summary>
    /// النطاق الزمني الافتراضي (بداية الشهر الحالي ← اليوم) — يُلتقط عند الإنشاء ليعيده
    /// «مسح التصفية» بلا إعادة تحميل، ولتُقارن به حالة تفعيل الزر (RULE-N148).
    /// </summary>
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    /// <summary>RULE-N04: الخدمات عبر خصائص مطبوعة النوع.</summary>
    private ICashBoxDesktopService CashBoxService => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private ISalesInvoiceDesktopService SalesInvoiceService => _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>();
    private IPurchaseInvoiceDesktopService PurchaseInvoiceService => _serviceProvider.GetRequiredService<IPurchaseInvoiceDesktopService>();
    private ISalesReturnDesktopService SalesReturnService => _serviceProvider.GetRequiredService<ISalesReturnDesktopService>();
    private IPurchaseReturnDesktopService PurchaseReturnService => _serviceProvider.GetRequiredService<IPurchaseReturnDesktopService>();

    public frmCashBoxTransactions(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        _LoadStatusOptions();   // نصوص الحالة من البيت الواحد — مرة واحدة في المُنشئ (RULE-N169)

        // RULE-N148: النطاق الافتراضي (بداية الشهر الحالي ← اليوم) يُلتقط عند الإنشاء،
        // ليعيده «مسح التصفية» بلا إعادة تحميل ولتُقارن به حالة تفعيل الزر.
        var today = DateTime.Today;
        _defaultFrom = new DateTime(today.Year, today.Month, 1);
        _defaultTo = today;

        // RULE-N95 — الستة من KeyboardHelper معاً في المُنشئ.
        // RULE-N191 / RULE-N193 — كل حقول الإدخال في هذه الشاشة داخل gbFilter (الصندوق ·
        // البحث المباشر · الحالة · من · إلى)، فـ Enter داخلها يمشي بترتيب العرض صفاً صفاً ثم يُسلِّم
        // **تركيزاً بلا تنفيذ** إلى زر الوضع الأساسي. نداء واحد فقط — لا نداء أحادي ثانٍ.
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);                                  // RULE-N41
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));  // RULE-N46
        KeyboardHelper.WireArrowNavigation(this);                                   // RULE-N45
        KeyboardHelper.WireButtonDisabledVisual(btnRefresh, btnClose, btnClearFilters); // RULE-N43
        KeyboardHelper.WireGlobalShortcuts(this,                                    // RULE-N47
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Escape, _GlobalEscape));

        _SetupToolTips();
        _SetupGridColumns();
        _ClearFilterInputs();
        _UpdateClearFiltersState();

        // RULE-N147 — Enter = الزر الأساسي للوضع الحالي، ويُقرأ عند كل ضغطة لا مرة واحدة
        // (شاشة قوائم/عرض بلا آلة حالة إدخال — RULE-N101). Enter على الشبكة يبقى «فتح المستند»
        // (RULE-N153): الشبكة مكان إدخال سريع/تنفيذ سطرها، فلا تُنفَّذ فيها أزرار الشاشة.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        // RULE-N153 — Enter داخل الشبكة لا ينقر «تحديث» بل يفتح المستند المحدد:
        // يُفرَّغ AcceptButton عند دخول الشبكة ويُعاد عند مغادرتها (نمط frmListInventoryTransactions).
        dgvTransactions.Enter += (_, _) => AcceptButton = null;
        dgvTransactions.Leave += (_, _) => AcceptButton = _PrimaryActionButton();

        // RULE-N63 — يتبنّى زر btnToggleFilters المُعلَن في المصمّم ويوصّل F9 والحالة المحفوظة.
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── الزر الأساسي للوضع ─────────────────────────────────────────────────────

    /// <summary>
    /// الزر الأساسي للوضع الحالي (RULE-N147) — يُقرأ **عند كل ضغطة** لا مرة واحدة، فيتبع التركيز
    /// ووضع الشاشة تلقائياً. الشاشة قائمة/عرض للقراءة فقط (RULE-N101): لا «جديد» ولا «حفظ» ولا
    /// آلة حالة إدخال، فالأمر الوحيد ذو المعنى هنا هو «تحديث» (وهو <c>AcceptButton</c> القائم
    /// منذ قبل الهجرة — فلا يتغيّر سلوك قائم، §2.21 بند 20).
    /// <para>
    /// يُعيد <c>null</c> عندما يكون المؤشر داخل الشبكة: Enter هناك = «فتح المستند المحدد» (RULE-N153)،
    /// فيمنع <c>null</c> تنفيذ «تحديث» أو نقل التركيز خارج الشبكة.
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvTransactions.ContainsFocus) return null;

        return btnRefresh;
    }

    // ── الثيم والتلميحات ────────────────────────────────────────────────────────

    /// <summary>
    /// الثيم الأخضر (RULE-N50…RULE-N53): يبدأ بـ ThemeHelper وينتهي بـ GreenThemeHelper.Apply
    /// **كآخر سطر**، والقيم النهائية مطابقة حرفياً لِما في *.Designer.cs (RULE-N134/N140…N144).
    /// </summary>
    private void ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);
        ThemeHelper.ApplyButtonStyle(btnRefresh, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnClose, ThemeHelper.ButtonType.Danger);

        // شكل المصمّم يبقى؛ الخط/الحشوة/المقاس من البيت المركزي (ButtonAutoSizeHelper عبر GreenThemeHelper.Apply — RULE-N169…N172).
        foreach (var btn in new[] { btnRefresh, btnClose })
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
        }

        // أزرار النطاقات السريعة داخل gbFilter — نمط ثانوي صغير (RULE-N57).
        ThemeHelper.ApplyButtonStyle(btnRangeToday, ThemeHelper.ButtonType.Secondary);
        ThemeHelper.ApplyButtonStyle(btnRangeMonth, ThemeHelper.ButtonType.Secondary);
        ThemeHelper.ApplyButtonStyle(btnRange30, ThemeHelper.ButtonType.Secondary);

        foreach (var btn in new[] { btnRangeToday, btnRangeMonth, btnRange30 })
        {
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Popup;
        }

        GreenThemeHelper.ApplyHeader(lblMode);                  // RULE-N53
        GreenThemeHelper.ApplyGrid(dgvTransactions);            // RULE-N51/N52
        lblSummary.ForeColor = GreenThemeHelper.TextStrong;
        lblRecordsCount.ForeColor = GreenThemeHelper.TextStrong;

        // RULE-N22 — شبكة عرض: السلوك تعلنه الشاشة نفسها (ApplyGrid لا يلمسه).
        dgvTransactions.ReadOnly = true;
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.MultiSelect = false;

        GreenThemeHelper.Apply(this);                           // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>تلميحات الأزرار وأدوات التصفية مع اختصاراتها (RULE-N47).</summary>
    private void _SetupToolTips()
    {
        toolTip1.SetToolTip(btnRefresh, "تحديث حركات الصندوق (F5)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        toolTip1.SetToolTip(cmbCashBox, "اختر الصندوق لعرض حركاته");
        toolTip1.SetToolTip(txtFilterValue, "بحث مباشر: رقم المستند · النوع · البيان · الحالة — التصفية فورية (Esc يمسحها)");
        toolTip1.SetToolTip(cbStatus, "تصفية بالحالة: مسودة / مرحل / ملغي");
        toolTip1.SetToolTip(dtpFrom, "بداية النطاق الزمني");
        toolTip1.SetToolTip(dtpTo, "نهاية النطاق الزمني");
        toolTip1.SetToolTip(btnRangeToday, "حركات اليوم فقط");
        toolTip1.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
        toolTip1.SetToolTip(btnRange30, "آخر 30 يوماً");
        toolTip1.SetToolTip(chkOnlyCancelled, "إظهار الحركات الملغاة فقط");
        toolTip1.SetToolTip(chkShowInactive, "إظهار الحركات غير النشطة أيضاً");
        toolTip1.SetToolTip(dgvTransactions, "Enter يفتح المستند · زر الفأرة الأيمن قائمة الإجراءات");
    }

    // ── الشبكة ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// الأعمدة معلنة في المصمّم (RULE-N145 · «الرقم» = DocId أولاً — RULE-N254)؛ وهنا تُطبَّق
    /// صيغ العرض الحيّة من البيت الواحد <see cref="clsFormat"/> فقط (RULE-N169/N172).
    /// </summary>
    private void _SetupGridColumns()
    {
        dgvTransactions.AutoGenerateColumns = false;

        foreach (DataGridViewColumn column in dgvTransactions.Columns)
        {
            switch (column.DataPropertyName)
            {
                case "Amount":
                case "RunningBalance":
                    column.DefaultCellStyle.Format = clsFormat.MoneyPattern;
                    break;
                case "MovementDate":
                    column.DefaultCellStyle.Format = clsFormat.Get(clsFormat.DateShortPattern);
                    break;
            }
        }
    }

    // ── التحميل ────────────────────────────────────────────────────────────────

    private async void frmCashBoxTransactions_Load(object sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            ApplyUiTheme();   // RULE-N50 — الأخير في مسار التحميل
            await _LoadCashBoxesAsync();
            _UpdateClearFiltersState();   // RULE-N148 — حالة زر «مسح التصفية» بعد التحميل
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحميل شاشة حركات الصندوق");
            clsDialogs.Error("تعذر تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    private async Task _LoadCashBoxesAsync()
    {
        if (_isBusy) return;
        _isBusy = true;
        Cursor = Cursors.WaitCursor;

        int cashBoxIdToLoad = 0;
        bool emptyState = false;

        try
        {
            // الصندوق المعروض يُحفظ قبل إعادة بناء القائمة ليعود بعد التحديث (RULE-N148).
            int previousCashBoxId = cmbCashBox.SelectedValue is int previous ? previous : 0;

            var result = await CashBoxService.GetAllAsync();

            if (result.IsSuccess && result.Value != null)
            {
                _cashBoxes = result.Value.Where(b => b.IsActive).ToList();

                _isInitializing = true;
                try
                {
                    // RULE-N169: البيت الواحد للاختيار الافتراضي + مربع «افتراضي» — الفتح الأول (بلا اختيار
                    // سابق) يختار الصندوق الافتراضي ويقفل القائمة بالمربع؛ ومع اختيار سابق يُحترم الاختيار (RULE-N148).
                    await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
                        _serviceProvider, chkDefaultCashBox, cmbCashBox, _cashBoxes,
                        isNewDocument: previousCashBoxId <= 0);

                    if (previousCashBoxId > 0)
                        cmbCashBox.SelectedValue = previousCashBoxId;
                }
                finally
                {
                    _isInitializing = false;
                }

                if (cmbCashBox.SelectedValue is int cashBoxId && cashBoxId > 0)
                    cashBoxIdToLoad = cashBoxId;
                else
                    emptyState = true;
            }
            else
            {
                emptyState = true;
                clsDialogs.Error(result.Error ?? "فشل في تحميل قائمة الصناديق.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحميل صناديق شاشة الحركات");
            clsDialogs.Error("تعذر تحميل قائمة الصناديق. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed) Cursor = Cursors.Default;
        }

        // تحميل الحركات مرة واحدة بعد تحرير الحارس (يمنع النداء المتوازي مع حدث تبديل الصندوق).
        if (cashBoxIdToLoad > 0)
            await _LoadMovementsAsync(cashBoxIdToLoad);
        else if (emptyState)
            _ShowEmptyState();
    }

    /// <summary>
    /// G8-N2: يحمّل حركات الصندوق من المصدر الموحّد <see cref="ICashBoxDesktopService.GetMovementsAsync"/>
    /// (نفس حركات <c>CashMovementCalculator</c> التي يحسب منها <c>CashBoxService.GetBalanceAsync</c>) —
    /// المجموعة الكاملة حتى اليوم (<c>to = DateTime.Today</c>) مرة واحدة، ثم يُحسب الرصيد الجاري على
    /// تسلسلها الزمني قبل أي تصفية، وتُطبَّق التصفية للعرض فقط.
    /// </summary>
    private async Task _LoadMovementsAsync(int cashBoxId)
    {
        if (_isBusy) return;
        _isBusy = true;
        Cursor = Cursors.WaitCursor;
        btnRefresh.Enabled = false;

        try
        {
            var result = await CashBoxService.GetMovementsAsync(cashBoxId, from: null, to: DateTime.Today);

            if (!result.IsSuccess || result.Value is null)
            {
                _ShowEmptyState();
                clsDialogs.Error(result.Error ?? "فشل في تحميل حركات الصندوق.");
                return;
            }

            // التسلسل الزمني الموحّد (التاريخ ثم نوع المستند ثم رقم المستند — نفس ترتيب المصدر الموحّد).
            var movements = result.Value
                .OrderBy(m => m.Date)
                .ThenBy(m => (int)m.DocumentKind)
                .ThenBy(m => m.DocumentId)
                .ToList();

            var table = CreateMovementsTable();
            decimal running = 0m;

            foreach (var movement in movements)
            {
                decimal amount = movement.CashIn != 0m ? movement.CashIn : movement.CashOut;
                int direction = movement.CashIn != 0m ? DirectionIn : DirectionOut;

                // الرصيد الجاري على تسلسل المجموعة الكاملة قبل التصفية.
                running += direction * amount;

                table.Rows.Add(
                    movement.DocumentId,
                    (int)movement.DocumentKind,
                    movement.DocumentNo.ToString(),
                    movement.Group,
                    direction,
                    amount,
                    running,
                    movement.Notes ?? string.Empty,
                    (int)movement.Status,
                    DocumentTextHelper.StatusText(movement.Status),
                    movement.Date,
                    true,
                    movement.Status == CancelledStatus,
                    _DocumentSortSequence(movement.DocumentKind, movement.DocumentId));
            }

            // رصيد المجموعة الكاملة حتى اليوم = رصيد CashBoxService.GetBalanceAsync لنفس الصندوق.
            _groupBalance = running;
            _movements = table;
            _ApplyFilter();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر بناء حركات الصندوق {CashBoxId}", cashBoxId);
            clsDialogs.Error("تعذر تحميل حركات الصندوق. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
            {
                btnRefresh.Enabled = true;
                Cursor = Cursors.Default;
            }
        }
    }

    /// <summary>جدول الحركات الموحّد — أعمدة ثابتة معروفة (RULE-N60).</summary>
    private static DataTable CreateMovementsTable()
    {
        var table = new DataTable();
        table.Columns.Add("DocId", typeof(int));
        table.Columns.Add("DocKind", typeof(int));
        table.Columns.Add("DocNo", typeof(string));
        table.Columns.Add("Type", typeof(string));
        table.Columns.Add("Direction", typeof(int));
        table.Columns.Add("Amount", typeof(decimal));
        table.Columns.Add("RunningBalance", typeof(decimal));
        table.Columns.Add("Description", typeof(string));
        table.Columns.Add("Status", typeof(int));
        table.Columns.Add("StatusName", typeof(string));
        table.Columns.Add("MovementDate", typeof(DateTime));
        table.Columns.Add("IsActive", typeof(bool));
        table.Columns.Add("IsCancelled", typeof(bool));

        // عمود الترتيب الرقمي (غير معروض في الشبكة، وآخر عمود لأن أعمدة الجدول تُملأ
        // بترتيبها): رقم المستند نصّي في `DocNo`، والترتيب النصّي يقلب ترتيب اليوم الواحد
        // («10» قبل «9») فيُكتب الرصيد الجاري على السطر الخطأ. المفتاح رقمي ثابت
        // و`DocNo` يبقى معروضاً كما هو.
        table.Columns.Add("SortSeq", typeof(long));

        return table;
    }

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى الافتراضي (RULE-N148):
    /// أدوات التصفية ← قائمة الصناديق ← الحركات ← الملخص والتحديد. ليس مسحاً للتصفية وحدها.
    /// </summary>
    private async Task _RefreshAsync()
    {
        if (IsDisposed) return;

        _ClearFilterInputs();          // التصفية تعود للافتراضي
        await _LoadCashBoxesAsync();   // قائمة الصناديق + الحركات (ويعيد التصفية والملخص من البيانات المُعاد تحميلها)
        _UpdateClearFiltersState();
    }

    // ── التصفية الفورية (RULE-N56…N61) ─────────────────────────────────────────

    /// <summary>
    /// يبني تعبير التصفية: النطاق الزمني + الحالة + الملغاة فقط + إخفاء غير النشط + البحث المباشر.
    /// اسم العمود ثابت، والقيمة النصية تُهرَّب عبر <see cref="RowFilterHelper.Text"/> (RULE-N24/N60).
    /// </summary>
    private string _BuildFilterExpression()
    {
        var conditions = new List<string>();

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;

        // RULE-N169: النطاق الزمني عبر البيت الواحد RowFilterHelper (يهمل الوقت ويبادل الطرفين
        // وينسّق التاريخ بثقافة ثابتة — لا صيغة عرض محلية تعتمد ثقافة الجهاز).
        conditions.Add(RowFilterHelper.DateRange("MovementDate", from, to));

        if (cbStatus.SelectedIndex > 0)
            conditions.Add($"Status = {cbStatus.SelectedIndex}");

        if (chkOnlyCancelled.Checked)
            conditions.Add("IsCancelled = true");

        // الحركات الملغاة تُستثنى عادةً من «النشط»: عند طلب الملغاة لا نُسقطها بشرط النشاط.
        bool requestingCancelled = chkOnlyCancelled.Checked || cbStatus.SelectedIndex == CancelledStatus;
        if (!chkShowInactive.Checked && !requestingCancelled)
            conditions.Add("IsActive = true");

        // G8-01 / L-07 — البحث المباشر متعدد الأعمدة (نفس أعمدة «تصفية بـ» السابقة: كل الحقول).
        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
            conditions.Add(RowFilterHelper.Text(text, "DocNo", "Description", "Type", "StatusName"));

        return string.Join(" AND ", conditions);
    }

    private void _ApplyFilter()
    {
        var table = _movements;
        if (table == null || dgvTransactions.IsDisposed)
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
            Serilog.Log.Error(ex, "تعذر تطبيق تصفية حركات الصندوق — أُبقيت التصفية السابقة كما هي");
        }

        // الترتيب: التاريخ أولاً ثم المفتاح الرقمي — لا `DocNo` النصّي، وإلا انقلب
        // ترتيب حركات اليوم نفسه فيُكتب الرصيد الجاري على السطر الخطأ.
        // الرصيد الجاري محسوب مسبقاً على تسلسل المجموعة الكاملة قبل التصفية (G8-N2) —
        // فلا يُعاد حسابه على المجموعة المُصفَّاة.
        view.Sort = "MovementDate ASC, SortSeq ASC";

        dgvTransactions.DataSource = view;

        decimal inflow = 0m;
        decimal outflow = 0m;

        foreach (DataRowView rowView in view)
        {
            DataRow row = rowView.Row;
            decimal amount = row["Amount"] is decimal value ? value : 0m;
            int direction = row["Direction"] is int dir ? dir : 0;

            if (direction == DirectionIn) inflow += amount;
            else if (direction == DirectionOut) outflow += amount;
        }

        // الأعداد والمبالغ من البيت الواحد clsFormat — لا ToString() ولا صيغة مكرّرة (RULE-N169).
        // «الرصيد» = رصيد المجموعة الكاملة (لا المُصفَّاة) — يطابق CashBoxService.GetBalanceAsync (G8-N2).
        lblRecordsCount.Text = clsFormat.Number(view.Count);
        lblSummary.Text =
            $"المعروض: {clsFormat.Number(view.Count)} من {clsFormat.Number(table.Rows.Count)} — "
            + $"الوارد: {clsFormat.Money(inflow)} · الصادر: {clsFormat.Money(outflow)} · الرصيد: {clsFormat.Money(_groupBalance)}";

        lblEmpty.Visible = view.Count == 0;
        if (lblEmpty.Visible) lblEmpty.BringToFront();

        _UpdateClearFiltersState();   // RULE-N148 — بعد كل تطبيق تصفية
    }

    /// <summary>يعيد الشاشة إلى «لا بيانات» بعد اختفاء الصندوق أو فشل تحميل الحركات.</summary>
    private void _ShowEmptyState()
    {
        _movements = null;
        _groupBalance = 0m;

        if (dgvTransactions.IsDisposed) return;

        dgvTransactions.DataSource = null;
        lblRecordsCount.Text = clsFormat.Number(0);
        lblSummary.Text =
            $"المعروض: {clsFormat.Number(0)} من {clsFormat.Number(0)} — "
            + $"الوارد: {clsFormat.Money(0m)} · الصادر: {clsFormat.Money(0m)} · الرصيد: {clsFormat.Money(0m)}";
        lblEmpty.Visible = true;
        lblEmpty.BringToFront();
    }

    /// <summary>
    /// مفتاح ترتيب **رقمي** للمستند: `(رتبة نوع المستند × السعة) + رقم المستند`.
    /// رقم المستند في <c>DocNo</c> نصّي (يُعرض كما هو)، والترتيب النصّي يقلب ترتيب
    /// اليوم الواحد («10» قبل «9») فيُكتب الرصيد الجاري على السطر الخطأ — لذا
    /// يُرتَّب بـ<c>SortSeq</c>. الترتيب داخل اليوم هو نفسه ترتيب المصدر الموحّد:
    /// نوع المستند ثم رقم المستند.
    /// </summary>
    private static long _DocumentSortSequence(CashMovementDocumentKind documentKind, int documentId)
        => (long)documentKind * DocumentSortSpan + documentId;

    // ── أدوات التصفية ──────────────────────────────────────────────────────────

    /// <summary>
    /// «مسح التصفية» — يمسح **أدوات التصفية فقط** بلا أي إعادة تحميل (RULE-N148):
    /// نص البحث · «الحالة» إلى الفهرس الافتراضي · مربعات الاختيار · النطاق الزمني الافتراضي.
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
        => _ClearAllFilters();   // يمسح ثم يُعيد التركيز إلى حقل التصفية (RULE-N148)

    /// <summary>
    /// خيارات تصفية الحالة: «الكل» عنصر محايد محلي (ليس نص حالة)، وبقية النصوص من البيت الواحد
    /// <see cref="DocumentTextHelper.StatusOptions"/> فلا تُكرَّر في الشاشة (RULE-N169/RULE-N172).
    /// الترتيب «الكل» ثم 1 (مسودة) · 2 (مرحل) · 3 (ملغي)، فيبقى <c>cbStatus.SelectedIndex</c>
    /// مساوياً لقيمة الحالة الرقمية في شرط التصفية (RULE-N60).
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
    /// تفريغ أدوات التصفية وحدها بلا تطبيق ولا إعادة تحميل (RULE-N148).
    /// النطاق الزمني يعود إلى القيم الملتقطة عند إنشاء الشاشة، لا إلى «اليوم» المتحرك.
    /// </summary>
    private void _ClearFilterInputs()
    {
        // منع المعالجات من إعادة تطبيق التصفية أثناء إرجاع القيم إلى الافتراضي.
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();
            cbStatus.SelectedIndex = 0;
            chkOnlyCancelled.Checked = false;
            chkShowInactive.Checked = false;
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = false;
        }
    }

    /// <summary>Esc: مسح كل التصفية إن كان المؤشر داخل صندوق التصفية، وإلا إغلاق الشاشة.</summary>
    private void _GlobalEscape()
    {
        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        Close();
    }

    /// <summary>يمسح كل أدوات التصفية ويعيد الشبكة إلى حالتها الافتراضية — بلا إعادة تحميل (RULE-N148).</summary>
    private void _ClearAllFilters()
    {
        _ClearFilterInputs();
        _ApplyFilter();
        _UpdateClearFiltersState();
        txtFilterValue.Focus();
    }

    /// <summary>RULE-N43 + RULE-N148: زر «مسح التصفية» مفعّل فقط عند وجود تصفية تختلف عن الافتراضي.</summary>
    private void _UpdateClearFiltersState()
    {
        if (btnClearFilters is null) return;

        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || cbStatus.SelectedIndex != 0
            || chkOnlyCancelled.Checked
            || chkShowInactive.Checked
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    private void _SetDateRange(DateTime from, DateTime to)
    {
        _isInitializing = true;
        try
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
        }
        finally
        {
            _isInitializing = false;
        }

        _ApplyFilter();
    }

    // ── الأحداث ────────────────────────────────────────────────────────────────

    private async void cmbCashBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;

        try
        {
            if (cmbCashBox.SelectedValue is int cashBoxId && cashBoxId > 0)
            {
                await _LoadMovementsAsync(cashBoxId);
                return;
            }

            _ShowEmptyState();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تبديل الصندوق في شاشة الحركات");
            clsDialogs.Error("تعذر تحميل حركات الصندوق. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل كاملة لبيانات الشاشة، لا مسحٌ للتصفية وحدها (RULE-N148).
    /// </summary>
    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            await _RefreshAsync();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تحديث حركات الصندوق");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private void txtFilterValue_TextChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void dtpTo_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void chkOnlyCancelled_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void chkShowInactive_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        _ApplyFilter();
    }

    private void btnRangeToday_Click(object sender, EventArgs e)
        => _SetDateRange(DateTime.Today, DateTime.Today);

    private void btnRangeMonth_Click(object sender, EventArgs e)
    {
        var today = DateTime.Today;
        _SetDateRange(new DateTime(today.Year, today.Month, 1), today);
    }

    private void btnRange30_Click(object sender, EventArgs e)
        => _SetDateRange(DateTime.Today.AddDays(-29), DateTime.Today);

    // ── قائمة السياق والإجراءات ────────────────────────────────────────────────

    private void cmsTransactions_Opening(object sender, CancelEventArgs e)
    {
        bool hasRow = _GetSelectedRow() is not null;
        bool hasCashBox = cmbCashBox.SelectedValue is int cashBoxId && cashBoxId > 0;

        tsmiOpenDocument.Enabled = hasRow;
        tsmiExport.Enabled = dgvTransactions.Rows.Count > 0;
        tsmiRefresh.Enabled = hasCashBox;
    }

    private void tsmiRefresh_Click(object sender, EventArgs e)
        => btnRefresh.PerformClick();   // مسار تحديث واحد (RULE-N148)

    private void tsmiExport_Click(object sender, EventArgs e)
        => _ExportToExcel();

    private void tsmiOpenDocument_Click(object sender, EventArgs e)
        => _OpenSelectedDocument();

    private void dgvTransactions_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None) return;

        // G8-R2 (Minor #4) — إعلان استهلاك المفتاح قبل الفتح حتى لا يتسرّب Enter لأي معالج آخر.
        e.Handled = true;
        e.SuppressKeyPress = true;

        _OpenSelectedDocument();
    }

    /// <summary>
    /// يفتح مستند الحركة المحددة بحسب <see cref="CashMovementDocumentKind"/> (بلا مقارنة نص عربي —
    /// RULE-N60) عبر <c>clsGlobal._OpenForm</c> (RULE-N132): شاشات المستندات المدمجة تُحدَّد بسجلها،
    /// ومحرّرات الفواتير/المرتجعات تُحمَّل ببياناتها ثم تُفتح.
    /// </summary>
    private async void _OpenSelectedDocument()
    {
        DataRowView? selected = _GetSelectedRow();
        if (selected is null) return;

        DataRow row = selected.Row;
        int docId = row["DocId"] is int id ? id : 0;
        int docKindValue = row["DocKind"] is int kind ? kind : 0;

        if (docId <= 0) return;

        var docKind = (CashMovementDocumentKind)docKindValue;

        try
        {
            switch (docKind)
            {
                case CashMovementDocumentKind.SalesInvoice:
                {
                    var result = await SalesInvoiceService.GetByIdAsync(docId);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات فاتورة البيع.");
                        return;
                    }

                    var form = _serviceProvider.GetRequiredService<frmAddUpdateSalesInvoice>();
                    form.LoadData(result.Value);
                    clsGlobal._OpenForm(form);
                    break;
                }
                case CashMovementDocumentKind.CustomerReceipt:
                    _OpenCashDocument(CashDocumentKind.CustomerReceipt, docId);
                    break;
                case CashMovementDocumentKind.SupplierPayment:
                    _OpenCashDocument(CashDocumentKind.SupplierPayment, docId);
                    break;
                case CashMovementDocumentKind.Expense:
                    _OpenCashDocument(CashDocumentKind.Expense, docId);
                    break;
                case CashMovementDocumentKind.PurchaseInvoice:
                {
                    var result = await PurchaseInvoiceService.GetByIdAsync(docId);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات فاتورة الشراء.");
                        return;
                    }

                    var form = _serviceProvider.GetRequiredService<frmAddUpdatePurchaseInvoice>();
                    form.LoadData(result.Value);
                    clsGlobal._OpenForm(form);
                    break;
                }
                case CashMovementDocumentKind.SalesReturn:
                {
                    var result = await SalesReturnService.GetByIdAsync(docId);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات مرتجع البيع.");
                        return;
                    }

                    var form = _serviceProvider.GetRequiredService<frmAddUpdateSalesInvoice>();
                    form.LoadAsReturn(result.Value);
                    clsGlobal._OpenForm(form);
                    break;
                }
                case CashMovementDocumentKind.PurchaseReturn:
                {
                    var result = await PurchaseReturnService.GetByIdAsync(docId);
                    if (!result.IsSuccess || result.Value is null)
                    {
                        clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات مرتجع الشراء.");
                        return;
                    }

                    var form = _serviceProvider.GetRequiredService<frmAddUpdatePurchaseInvoice>();
                    form.LoadAsReturn(result.Value);
                    clsGlobal._OpenForm(form);
                    break;
                }
                case CashMovementDocumentKind.CustomerReceiptReversal:
                case CashMovementDocumentKind.SupplierPaymentReversal:
                {
                    // TASK-088: سندات العكس المرحّلة (T3/T4) — تُفتح الشاشة العامة للسندات النقدية
                    // على تركيبة العكس نفسها (تُعاد تنشيط النسخة المفتوحة وتُبدَّل تركيبتها بعد تأكيد — RULE-N133).
                    var reversalKind = docKind == CashMovementDocumentKind.CustomerReceiptReversal
                        ? CashDocumentKind.CustomerReceiptReversal
                        : CashDocumentKind.SupplierPaymentReversal;

                    _OpenCashDocument(reversalKind, docId);
                    break;
                }
                default:
                    return;
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر فتح مستند الحركة {DocKind}/{DocId}", docKind, docId);
            clsDialogs.Error("تعذر فتح المستند. يرجى إعادة المحاولة.");
            return;
        }

        _ = _RefreshMovementsAsync();   // المستند قد تغيّر — تُعاد الحركات (بلا مسح تصفية ولا إعادة تحميل كامل)
    }

    /// <summary>
    /// يفتح الشاشة العامة للسندات النقدية <c>frmCashDocumentsMaster</c> على التركيبة المطلوبة ويحدّد السند —
    /// تُعاد تنشيط النسخة المفتوحة وتُبدَّل تركيبتها بعد تأكيد عند وجود غير محفوظ (RULE-N133).
    /// </summary>
    private void _OpenCashDocument(CashDocumentKind kind, int docId)
    {
        var form = _serviceProvider.GetRequiredService<frmCashDocumentsMaster>();
        if (clsGlobal._OpenForm(form) is not frmCashDocumentsMaster liveForm)
        {
            form.Dispose();
            clsDialogs.Error("تعذر فتح شاشة السندات النقدية. يرجى إعادة المحاولة.");
            return;
        }

        if (ReferenceEquals(liveForm, form))
        {
            // نسخة جديدة عُرضت للتوّ: تُضبط على التركيبة المطلوبة (الاستدعاء بعد العرض يعيد تحميل القائمة).
            liveForm.StartNewDocument(kind);
            liveForm.SelectDocument(docId);
        }
        else
        {
            // نسخة مفتوحة مسبقاً: نُشِّطت في _OpenForm، وتُبدَّل تركيبتها بعد تأكيد عند وجود غير محفوظ.
            if (liveForm.TryStartNewDocument(kind))
                liveForm.SelectDocument(docId);
            form.Dispose();
        }
    }

    /// <summary>إعادة قراءة حركات الصندوق المعروض فقط — تُستخدم بعد إغلاق مستند، بلا لمس أدوات التصفية.</summary>
    private async Task _RefreshMovementsAsync()
    {
        if (IsDisposed) return;

        if (cmbCashBox.SelectedValue is int cashBoxId && cashBoxId > 0)
            await _LoadMovementsAsync(cashBoxId);
        else
            _ShowEmptyState();
    }

    private DataRowView? _GetSelectedRow()
        => dgvTransactions.CurrentRow?.DataBoundItem as DataRowView;

    /// <summary>تصدير المعروض إلى Excel عبر الأداة الموحّدة (RULE-N112).</summary>
    private void _ExportToExcel()
    {
        try
        {
            if (dgvTransactions.Rows.Count == 0)
            {
                clsDialogs.Warning("لا توجد بيانات معروضة للتصدير.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"حركات_الصندوق_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                Title = "تصدير حركات الصندوق إلى Excel"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;
            ExportHelper.ExportToExcel(dgvTransactions, "حركات الصندوق", dialog.FileName);

            clsDialogs.Success("تم تصدير البيانات بنجاح.");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تصدير حركات الصندوق إلى Excel");
            clsDialogs.Error("تعذر تصدير البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }
}
