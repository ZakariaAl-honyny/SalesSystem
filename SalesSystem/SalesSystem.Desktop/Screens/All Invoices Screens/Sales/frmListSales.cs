using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Desktop.GlobalClasses;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Helpers;
using InvoiceStatus = SalesSystem.Common.Enums.InvoiceStatus;

namespace SalesSystem.Desktop.Screens.Sales.Forms;

public partial class frmListSales : Form
{
    /// <summary>عنصر قائمة الحالة: قيمة رقمية (byte?) + نص عربي — لا ربط بالـ SelectedIndex.</summary>
    private sealed record StatusOption(byte? Value, string Text);

    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    // حالات فاتورة البيع (RULE-019) — ثوابت من تعداد InvoiceStatus بدل الأرقام الصريحة (G6-F4).
    private const byte DraftStatus = (byte)InvoiceStatus.Draft;
    private const byte PostedStatus = (byte)InvoiceStatus.Posted;
    private const byte CancelledStatus = (byte)InvoiceStatus.Cancelled;

    private readonly IServiceProvider _serviceProvider;
    private ISalesInvoiceDesktopService _salesApi => _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>();

    private readonly Dictionary<int, SalesInvoiceDto> _invoicesById = new();
    private List<SalesInvoiceDto> _allInvoices = new();
    private List<SalesInvoiceDto> _filteredInvoices = new();
    private CancellationTokenSource? _refreshCts;

    private int? _selectedInvoiceId;

    // النطاق الزمني الافتراضي للشاشة — يُحفظ مرة واحدة ويُعاد إليه عند «مسح التصفية»/«تحديث» (RULE-N148).
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    // يبدأ true حتى لا ينطلق أي تحميل من داخل المنشئ قبل اكتمال تهيئة الفلاتر.
    private bool _isInitializing = true;
    private bool _toolbarStyled;

    // حارس انشغال حول await (ترحيل/إلغاء) — يمنع النداء المزدوج بالنقر المتكرر.
    private bool _isBusy;

    public frmListSales(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _defaultFrom = DateTime.Today.AddMonths(-1);
        _defaultTo = DateTime.Today;
        InitializeComponent();
        _InitializeKeyboard();
        _ApplyUiTheme();
        _LoadStatusOptions();
        _WireShortcuts();

        // RULE-N147 — Enter = الزر الأساسي للشاشة («فاتورة جديدة»): الأساسي ثابت لا يتغير.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── Initialisation ─────────────────────────────────────────────────────────

    /// <summary>RULE-N147: الزر الأساسي لهذه الشاشة — «فاتورة جديدة» (ثابت، بلا آلة إدخال — RULE-N101).</summary>
    private Button? _PrimaryActionButton() => btnAdd;

    /// <summary>RULE-N40: الأربعة معاً — Enter/Tab + تحديد القيمة + تظليل الحقل + أسهم RTL.</summary>
    private void _InitializeKeyboard()
    {
        // RULE-N191/N193: نطاق التصفية بترتيب العرض فلا يبتلع AcceptButton ضغطة Enter بزر «فاتورة جديدة».
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);
        KeyboardHelper.WireArrowNavigation(this);
    }

    /// <summary>الثيم الأخضر — يُطبَّق كآخر خطوة (RULE-N50) مع تثبيت سلوك شبكة العرض (RULE-N22).</summary>
    private void _ApplyUiTheme()
    {
        if (!_toolbarStyled)
        {
            _StyleToolbar();
            _toolbarStyled = true;
        }

        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvSales);

        // خط عمود الحالة يُضبط مرة واحدة على العمود — بدل إنشاء Font داخل كل CellFormatting
        // (كان كل رسم خانة يُنشئ خطاً جديداً = تراكم مقابض GDI بلا تحرير).
        if (dgvSales.Columns.Contains(colStatus.Name))
            colStatus.DefaultCellStyle.Font = new Font("Tahoma", 10F, FontStyle.Bold);

        // RULE-N22/RULE-N52: السلوك تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvSales.ReadOnly = true;
        dgvSales.AllowUserToAddRows = false;
        dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSales.MultiSelect = false;
        dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        emptyState.BringToFront(); // طبقة «لا توجد بيانات» فوق الشبكة
        GreenThemeHelper.Apply(this); // LAST (RULE-N50)
    }

    /// <summary>تنسيق أزرار شريط الأدوات + التلميحات، مرة واحدة فقط.</summary>
    private void _StyleToolbar()
    {
        ThemeHelper.ApplyButtonStyle(btnAdd, ThemeHelper.ButtonType.Primary);
        ThemeHelper.ApplyButtonStyle(btnView, ThemeHelper.ButtonType.Secondary);
        ThemeHelper.ApplyButtonStyle(btnPost, ThemeHelper.ButtonType.Success);
        ThemeHelper.ApplyButtonStyle(btnCancel, ThemeHelper.ButtonType.Danger);
        ThemeHelper.ApplyButtonStyle(btnRefresh, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnClose, ThemeHelper.ButtonType.Neutral);

        foreach (var btn in new[] { btnAdd, btnView, btnPost, btnCancel, btnRefresh, btnClose })
        {
            btn.UseVisualStyleBackColor = false; // يُظهر لون الثيم بدل ألوان النظام
            btn.Margin = new Padding(4, 0, 4, 0);
        }

        // النص الأبيض للأزرار الملوّنة فقط (RULE-N21: Tahoma).
        btnAdd.ForeColor = Color.White;
        btnPost.ForeColor = Color.White;
        btnCancel.ForeColor = Color.White;

        toolTip1.SetToolTip(btnAdd, "فاتورة جديدة (F2)");
        toolTip1.SetToolTip(btnView, "عرض أو تعديل الفاتورة المحددة (F3)");
        toolTip1.SetToolTip(btnPost, "ترحيل الفاتورة المحددة (F4)");
        // G6 — RULE-N263: الإلغاء للمسودة فقط — الفاتورة المُرحَّلة تُعكس بمرتجع بيع.
        toolTip1.SetToolTip(btnCancel, "إلغاء المسودة المحددة (Delete) — الفاتورة المُرحَّلة تُعكس بمرتجع بيع");
        toolTip1.SetToolTip(btnRefresh, "تحديث القائمة (F5)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة");

        // أزرار النطاقات السريعة — صف ثانٍ داخل صندوق البحث.
        ThemeHelper.ApplyButtonStyle(btnRange30, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnRangeMonth, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnRangeToday, ThemeHelper.ButtonType.Neutral);

        btnRange30.UseVisualStyleBackColor = false;
        btnRangeMonth.UseVisualStyleBackColor = false;
        btnRangeToday.UseVisualStyleBackColor = false;

        toolTip1.SetToolTip(btnRangeToday, "تصفية فواتير اليوم فقط");
        toolTip1.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
        toolTip1.SetToolTip(btnRange30, "آخر 30 يوماً");
        // G6-m1 — البحث المباشر: نفس الأعمدة المبحوث عنها فعلاً في _ApplyFilters.
        toolTip1.SetToolTip(txtFilterValue, "ابحث برقم الفاتورة أو اسم العميل أو الحالة أو المبلغ (Enter يطبّق · Esc يمسح)");

        // RULE-N43: الأزرار المعطّلة تظهر رمادية باهتة وليس مجرّد Enabled = false.
        KeyboardHelper.WireButtonDisabledVisual(btnView, btnPost, btnCancel, btnClearFilters);
    }

    /// <summary>قائمة الحالة: «الكل» (null) ثم قيم enum الحقيقية 1/2/3 من البيت الواحد (RULE-N169).</summary>
    private void _LoadStatusOptions()
    {
        var options = new List<StatusOption>
        {
            new(null, "الكل")   // عنصر محايد محلي — ليس نص حالة
        };

        // أزواج (القيمة ↔ النص) من DocumentTextHelper.StatusOptions — لا تُكتب في الشاشة.
        foreach (var (value, text) in DocumentTextHelper.StatusOptions)
            options.Add(new(value, text));

        cbStatus.DisplayMember = nameof(StatusOption.Text);
        cbStatus.ValueMember = nameof(StatusOption.Value);
        cbStatus.DataSource = options;
        cbStatus.SelectedIndex = 0;
    }

    /// <summary>RULE-N47: اختصارات موحّدة F2/F3/F4/Delete/F5/Esc.</summary>
    private void _WireShortcuts()
    {
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnAdd.PerformClick()),
            (Keys.F3, () => { if (btnView.Enabled) btnView.PerformClick(); }),
            (Keys.F4, () => { if (btnPost.Enabled) btnPost.PerformClick(); }),
            (Keys.Delete, () =>
            {
                if (dgvSales.ContainsFocus && btnCancel.Enabled)
                    btnCancel.PerformClick();
            }),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Escape, _GlobalEscape));
    }

    /// <summary>
    /// Esc — RULE-N59: المؤشر داخل صندوق التصفية ⇒ مسح كل أدوات التصفية وإعادة القراءة بالنطاق الافتراضي (RULE-N148)؛
    /// وخارجها ⇒ إغلاق الشاشة (RULE-N47 — Esc خروج).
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

    /// <summary>
    /// «مسح التصفية» — يمسح أدوات التصفية ويعيد الشبكة إلى نطاقها الافتراضي؛
    /// التصفية تُقرأ من الخدمة (نطاق/حالة) فتُعاد القراءة دائماً كما في الشقيقة frmListPurchases (RULE-N148).
    /// </summary>
    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearAllFilters();
        txtFilterValue.Focus();
    }

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح» و«تحديث» (RULE-N148).</summary>
    private void _ClearFilterInputs()
    {
        txtFilterValue.Clear();
        if (cbStatus.Items.Count > 0)
            cbStatus.SelectedIndex = 0;        // «الكل»
        chkOnlyDue.Checked = false;
        dtpFrom.Value = _defaultFrom;           // النطاق الافتراضي (من تاريخ الإنشاء)
        dtpTo.Value = _defaultTo;
    }

    /// <summary>يمسح كل أدوات التصفية ويعيد الشبكة إلى حالتها الافتراضية (RULE-N59).</summary>
    private void _ClearAllFilters()
    {
        _isInitializing = true;
        try
        {
            _ClearFilterInputs();
        }
        finally
        {
            _isInitializing = false;
        }

        _UpdateClearFiltersState();
        // النطاق والحالة يُطبَّقان في استعلام الخدمة (لا تصفية محلية) ⇒ إعادة القراءة بالإعدادات الافتراضية
        _RefreshSalesList();
    }

    /// <summary>RULE-N148/RULE-N43: زر «مسح التصفية» مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || cbStatus.SelectedIndex > 0
            || chkOnlyDue.Checked
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    // ── Data Loading ───────────────────────────────────────────────────────────

    private async void _RefreshSalesList()
    {
        if (_isInitializing)
            return;

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;

        // حماية النطاق: لا ننادي الخدمة إذا كان النطاق معكوساً.
        if (from > to)
        {
            clsDialogs.Warning("تاريخ البداية «من» يجب أن يكون قبل تاريخ النهاية «إلى» أو مساوياً له.");
            return;
        }

        _refreshCts?.Cancel();
        _refreshCts?.Dispose();
        _refreshCts = new CancellationTokenSource();
        CancellationToken ct = _refreshCts.Token;

        Cursor = Cursors.WaitCursor;
        var loaded = new List<SalesInvoiceDto>();
        bool succeeded = false;

        try
        {
            byte? status = cbStatus.SelectedValue as byte?;

            var result = await _salesApi.GetAllAsync(null, from, to, status, ct);

            if (ct.IsCancellationRequested)
                return;

            if (result.IsSuccess && result.Value != null)
            {
                loaded = result.Value.ToList();
                succeeded = true;
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل فواتير البيع. يرجى إعادة المحاولة.");
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة فواتير البيع في شاشة دليل المبيعات");

            if (!ct.IsCancellationRequested)
            {
                clsDialogs.Error("تعذر تحميل فواتير البيع. يرجى إعادة المحاولة.");
            }
            return;
        }
        finally
        {
            if (!IsDisposed && _refreshCts != null && _refreshCts.Token == ct)
                Cursor = Cursors.Default;
        }

        if (ct.IsCancellationRequested || IsDisposed)
            return;

        // فشل القراءة لا يمسح القائمة المعروضة — تبقى البيانات السابقة والشبكة كما هي
        if (!succeeded)
            return;

        _allInvoices = loaded;
        _ApplyFilters();
    }

    private void _ReloadForm() => _RefreshSalesList();

    // ── Filtering & Grid ───────────────────────────────────────────────────────

    /// <summary>يطبّق التصفية النشطة (نص + «غير المسددة فقط») على القائمة الكاملة.</summary>
    private void _ApplyFilters()
    {
        IEnumerable<SalesInvoiceDto> query = _allInvoices;

        string text = txtFilterValue.Text.Trim();

        // G6-m1 (L-07 · L-21): بحث مباشر واحد بلا cbFilterBy — رقم الفاتورة · اسم العميل · الحالة · المبلغ
        // (بلا تمييز حالة أحرف، والمبلغ بنفس دلالة الشقيقة frmListPurchases: نص العرض + القيمة الرقمية).
        if (text.Length > 0)
        {
            bool hasAmount = clsFormat.TryParseMoney(text, out decimal amount);
            query = query.Where(i =>
                i.Id.ToString() == text ||
                i.InvoiceNo.ToString().Contains(text, StringComparison.OrdinalIgnoreCase) ||
                DocumentTextHelper.CashCustomerNameOr(i.CustomerName).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                DocumentTextHelper.StatusText(i.Status).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                clsFormat.Money(i.TotalAmount).Contains(text, StringComparison.OrdinalIgnoreCase) ||
                (hasAmount && i.TotalAmount == amount));
        }

        if (chkOnlyDue.Checked)
            query = query.Where(i => i.DueAmount > 0);

        _filteredInvoices = query.ToList();
        _PopulateGrid();
        _UpdateRecordsCount();
        _UpdateClearFiltersState();   // RULE-N148: حالة زر «مسح التصفية» تتبع التصفية النشطة
    }

    private void _PopulateGrid()
    {
        int? keepSelectionId = _selectedInvoiceId;

        dgvSales.Rows.Clear();
        _invoicesById.Clear();

        foreach (var inv in _filteredInvoices)
        {
            int rowIndex = dgvSales.Rows.Add(
                inv.Id,
                inv.InvoiceNo,
                clsFormat.DateToShort(inv.InvoiceDate),
                DocumentTextHelper.CashCustomerNameOr(inv.CustomerName),
                clsFormat.Money(inv.TotalAmount),
                clsFormat.Money(inv.PaidAmount),
                clsFormat.Money(inv.DueAmount),
                DocumentTextHelper.StatusText(inv.Status),
                inv.Notes ?? string.Empty);

            var row = dgvSales.Rows[rowIndex];

            // RULE: الربط بالمعرّف لا بترتيب السطر.
            row.Tag = inv.Id;
            _invoicesById[inv.Id] = inv;

            // تلوين خفيف لكامل السطر حسب حالة الفاتورة.
            switch (inv.Status)
            {
                case CancelledStatus: // ملغي
                    row.DefaultCellStyle.BackColor = GreenThemeHelper.StatusDangerBack;
                    break;
                case DraftStatus: // مسودة
                    row.DefaultCellStyle.BackColor = GreenThemeHelper.StatusWarningBack;
                    break;
                default: // مُرحَّل/سليم — تصفير صريح حتى لا يبقى لون سطر سابق على سطر معاد استخدامه
                    row.DefaultCellStyle.BackColor = Color.Empty;
                    break;
            }
        }

        emptyState.Visible = _filteredInvoices.Count == 0;
        emptyState.BringToFront();

        _RestoreSelection(keepSelectionId);
        _UpdateActionButtons();
    }

    /// <summary>يعيد التحديد على نفس الفاتورة (بالمعرّف) بعد إعادة تعبئة الشبكة.</summary>
    private void _RestoreSelection(int? invoiceId)
    {
        if (dgvSales.Rows.Count == 0)
        {
            _selectedInvoiceId = null;
            return;
        }

        int targetRow = 0;

        if (invoiceId.HasValue)
        {
            foreach (DataGridViewRow row in dgvSales.Rows)
            {
                if (row.Tag is int id && id == invoiceId.Value)
                {
                    targetRow = row.Index;
                    break;
                }
            }
        }

        dgvSales.ClearSelection();
        var target = dgvSales.Rows[targetRow];
        dgvSales.CurrentCell = target.Cells[0];
        target.Selected = true;
    }

    /// <summary>RULE-N43: آلة حالة الأزرار على أساس الفاتورة المحددة وحالتها.</summary>
    private void _UpdateActionButtons()
    {
        var inv = _GetSelectedInvoice();
        bool hasSelection = inv != null;

        btnView.Enabled = hasSelection;
        btnPost.Enabled = hasSelection && inv!.Status == DraftStatus;
        // G6 — قاعدة المالك 2026-12-26 (RULE-N263): الفاتورة المُرحَّلة لا تُلغى — الإلغاء للمسودة فقط (DraftStatus — RULE-019).
        btnCancel.Enabled = hasSelection && inv!.Status == DraftStatus;

        // G6-m3 — بنود قائمة السياق تُعطَّل مع الأزرار (لا «نقر صامت» على بند معطّل).
        tsmiView.Enabled = btnView.Enabled;
        tsmiPost.Enabled = btnPost.Enabled;
        tsmiCancel.Enabled = btnCancel.Enabled;
    }

    /// <summary>ملخص القائمة المصفّاة: العدد + الإجمالي + المدفوع + المتبقي.</summary>
    private void _UpdateRecordsCount()
    {
        decimal total = 0m;
        decimal paid = 0m;
        decimal due = 0m;

        foreach (var inv in _filteredInvoices)
        {
            total += inv.TotalAmount;
            paid += inv.PaidAmount;
            due += inv.DueAmount;
        }

        lblRecordsCount.Text = clsFormat.Number(_filteredInvoices.Count);
        lblTotalAmount.Text = clsFormat.Money(total);
        lblTotalPaid.Text = clsFormat.Money(paid);
        lblTotalDue.Text = clsFormat.Money(due);
    }

    // ── Helpers ────────────────────────────────────────────────────────────────

    /// <summary>يحلّ الفاتورة المحددة عبر معرّفها المحفوظ في Row.Tag (لا بترتيب السطر).</summary>
    private SalesInvoiceDto? _GetSelectedInvoice()
    {
        if (dgvSales.CurrentRow?.Tag is not int invoiceId)
            return null;

        return _invoicesById.TryGetValue(invoiceId, out var invoice) ? invoice : null;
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

        _UpdateClearFiltersState();   // RULE-N148: حالة «مسح التصفية» تتبع التاريخ حتى لو رُفض النطاق/فشلت القراءة
        _RefreshSalesList();
    }

    private void _OpenForm(Form form)
    {
        // clsGlobal._OpenForm يفتح النموذج غير نمطي (Show) ⇒ إعادة القراءة تجري عند إغلاقه،
        // لا فور فتحه (كانت القائمة تُصفَّر قبل أن يتمكّن المستخدم من الحفظ فتبقى بيانات قديمة حتى F5).
        form.FormClosed -= _OnEditorClosed;
        form.FormClosed += _OnEditorClosed;

        clsGlobal._OpenForm(form);

        // نسخة مفتوحة أُعيد تنشيطها بدل فتح هذه ⇒ لا إغلاق قادم لها، فتُحدَّث القائمة الآن.
        if (!form.Visible)
            _ReloadForm();
    }

    /// <summary>إعادة قراءة القائمة بعد إغلاق المحرر حتى لا تعرض الشاشة بيانات قديمة.</summary>
    private void _OnEditorClosed(object? sender, FormClosedEventArgs e)
    {
        if (sender is Form form)
            form.FormClosed -= _OnEditorClosed;

        if (!IsDisposed)
            _ReloadForm();
    }

    private async void _PostSelectedAsync()
    {
        if (_isBusy)
            return;

        var inv = _GetSelectedInvoice();
        if (inv == null)
            return;

        if (inv.Status != DraftStatus)
        {
            clsDialogs.Warning("يمكن ترحيل الفواتير المسودة فقط.");
            return;
        }

        if (!clsDialogs.Confirm($"هل تريد ترحيل الفاتورة رقم {inv.InvoiceNo}؟"))
            return;

        _isBusy = true;
        Cursor = Cursors.WaitCursor;
        try
        {
            var res = await _salesApi.PostAsync(inv.Id);

            if (res.IsSuccess)
            {
                clsDialogs.Success("تم الترحيل بنجاح.");
                _RefreshSalesList();
            }
            else
            {
                clsDialogs.Error(res.Error ?? "تعذر ترحيل الفاتورة. يرجى إعادة المحاولة.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل ترحيل فاتورة البيع {InvoiceId} من شاشة الدليل", inv.Id);
            clsDialogs.Error("تعذر ترحيل الفاتورة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    private async void _CancelSelectedAsync()
    {
        if (_isBusy)
            return;

        var inv = _GetSelectedInvoice();
        if (inv == null)
            return;

        if (inv.Status == CancelledStatus)
        {
            clsDialogs.Warning("الفاتورة ملغية بالفعل.");
            return;
        }

        // G6 — قاعدة المالك 2026-12-26 (RULE-N263): الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع بيع كامل أو جزئي.
        // حارس واجهة مكافئ لرفض الخدمة (لو نُقر الزر برمجياً على غير مسودة).
        if (inv.Status == PostedStatus)
        {
            clsDialogs.Info("لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)");
            return;
        }

        if (!clsDialogs.Confirm($"هل تريد إلغاء الفاتورة رقم {inv.InvoiceNo}؟"))
            return;

        _isBusy = true;
        Cursor = Cursors.WaitCursor;
        try
        {
            var res = await _salesApi.CancelAsync(inv.Id);

            if (res.IsSuccess)
            {
                clsDialogs.Success("تم إلغاء الفاتورة بنجاح.");
                _RefreshSalesList();
            }
            else
            {
                clsDialogs.Error(res.Error ?? "تعذر إلغاء الفاتورة. يرجى إعادة المحاولة.");
            }
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إلغاء فاتورة البيع {InvoiceId} من شاشة الدليل", inv.Id);
            clsDialogs.Error("تعذر إلغاء الفاتورة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isBusy = false;
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _refreshCts?.Cancel();
        _refreshCts?.Dispose();
        _refreshCts = null;
        base.OnFormClosed(e);
    }

    // ── Form Events ────────────────────────────────────────────────────────────

    private void frmListSales_Load(object sender, EventArgs e)
    {
        _isInitializing = true;
        try
        {
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
            cbStatus.SelectedIndex = 0;
        }
        finally
        {
            _isInitializing = false;
        }

        _ApplyUiTheme();
        _UpdateClearFiltersState();   // RULE-N148: الشاشة تُفتح على التصفية الافتراضية ⇒ الزر معطّل
        _RefreshSalesList();
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى إعداداتها الافتراضية (RULE-N148):
    /// أدوات التصفية ← أدلة الشاشة (قائمة الحالة) ← الفواتير ← الملخص والتحديد.
    /// وليس بديلاً عن «مسح التصفية» الذي يمسح أدوات التصفية ويعيد القراءة بالنطاق الافتراضي.
    /// </summary>
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _isInitializing = true;
        try
        {
            _ClearFilterInputs();   // التصفية تعود للافتراضي
            _LoadStatusOptions();   // إعادة بناء دليل الحالة (قد تتغيّر إعداداته)
        }
        finally
        {
            _isInitializing = false;
        }

        _selectedInvoiceId = null;  // التحديد يعود إلى الافتراضي
        _RefreshSalesList();        // إعادة قراءة الفواتير (تطبّق التصفية والملخص)
    }

    // ── Filter Events ──────────────────────────────────────────────────────────

    private void txtFilterValue_TextChanged(object sender, EventArgs e)
    {
        _ApplyFilters();
    }

    private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _RefreshSalesList();
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _UpdateClearFiltersState();   // RULE-N148: حالة زر «مسح التصفية» تتبع التاريخ حتى لو رُفض النطاق
        _RefreshSalesList();
    }

    private void dtpTo_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _UpdateClearFiltersState();   // RULE-N148: حالة زر «مسح التصفية» تتبع التاريخ حتى لو رُفض النطاق
        _RefreshSalesList();
    }

    private void chkOnlyDue_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilters();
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

    // ── Grid Events ────────────────────────────────────────────────────────────

    private void dgvSales_SelectionChanged(object? sender, EventArgs e)
    {
        _selectedInvoiceId = _GetSelectedInvoice()?.Id;
        _UpdateActionButtons();
    }

    private void dgvSales_DoubleClick(object sender, EventArgs e)
    {
        if (_GetSelectedInvoice() != null)
            btnView.PerformClick();
    }

    private void dgvSales_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        var statusColumn = dgvSales.Columns["colStatus"];
        if (statusColumn == null || e.ColumnIndex != statusColumn.Index || e.Value == null)
            return;

        // RULE-N171/N172: المقارنة بالحالة الرقمية (PostedStatus · CancelledStatus — RULE-019) لا بنص عربي،
        // والنص المعروض نفسه يأتي من البيت الواحد DocumentTextHelper في _PopulateGrid.
        byte status = 0;
        if (e.RowIndex >= 0
            && dgvSales.Rows[e.RowIndex].Tag is int invoiceId
            && _invoicesById.TryGetValue(invoiceId, out var invoice))
        {
            status = invoice.Status;
        }

        e.CellStyle.ForeColor = status switch
        {
            PostedStatus => GreenThemeHelper.StatusSuccess,
            CancelledStatus => GreenThemeHelper.StatusDanger,
            _ => GreenThemeHelper.StatusInfo
        };
    }

    private void dgvSales_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
    {
        // RULE-N23: النقر الأيمن يحدّد سطر الفاتورة أولاً حتى تعمل بنود قائمة السياق عليه.
        if (e.Button != MouseButtons.Right || e.RowIndex < 0)
            return;

        dgvSales.CurrentCell = dgvSales.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
    }

    // ── Context Menu ───────────────────────────────────────────────────────────

    private void ctxMenu_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        => _UpdateActionButtons();

    private void tsmiView_Click(object? sender, EventArgs e) => btnView.PerformClick();

    private void tsmiPost_Click(object? sender, EventArgs e) => btnPost.PerformClick();

    private void tsmiCancel_Click(object? sender, EventArgs e) => btnCancel.PerformClick();

    private void tsmiCopyInvoiceNo_Click(object? sender, EventArgs e)
    {
        var inv = _GetSelectedInvoice();
        if (inv == null)
            return;

        try
        {
            Clipboard.SetText(inv.InvoiceNo.ToString());
            clsDialogs.Success("تم نسخ رقم الفاتورة إلى الحافظة.");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر نسخ رقم الفاتورة {InvoiceNo} إلى الحافظة", inv.InvoiceNo);
            clsDialogs.Error("تعذر النسخ إلى الحافظة.");
        }
    }

    // ── Toolbar Events ─────────────────────────────────────────────────────────

    private void btnAdd_Click(object sender, EventArgs e)
    {
        var editor = _serviceProvider.GetRequiredService<frmAddUpdateSalesInvoice>();
        editor.LoadData(null);
        _OpenForm(editor);
    }

    private void btnView_Click(object sender, EventArgs e)
    {
        var inv = _GetSelectedInvoice();
        if (inv == null)
            return;

        var editor = _serviceProvider.GetRequiredService<frmAddUpdateSalesInvoice>();
        editor.LoadData(inv);
        _OpenForm(editor);
    }

    private void btnPost_Click(object sender, EventArgs e) => _PostSelectedAsync();

    private void btnCancel_Click(object sender, EventArgs e) => _CancelSelectedAsync();
}
