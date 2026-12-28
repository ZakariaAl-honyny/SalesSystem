using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;

namespace SalesSystem.Desktop.Screens.Purchases.Forms;

/// <summary>
/// منتقي فاتورة شراء (TASK-016): قائمة الفواتير + **بيانات الفاتورة الكاملة** (رأس + سطور)
/// ثم «اختيار» يُعيد الفاتورة إلى شاشة مرتجع الشراء لتعبئتها.
/// <para>
/// لا مسار بيانات جديد: العقدان القائمان يكفيان (<c>GetAllAsync</c> للقائمة و<c>GetByIdAsync</c>
/// للسطور) — فلا `Business/**` ولا `DataAccess/**` ولا `Services/**` (RULE-N165 مستثنى).
/// </para>
/// <para>
/// ولا حساب مالي هنا: كل مبلغ يُعرض من الـDTO عبر <see cref="clsFormat"/> — لا جمع ولا طرح
/// ولا تصفية محلية على مهمة مالية (التصفية كلها في الخدمة).
/// </para>
/// </summary>
public partial class frmPurchaseInvoiceSelection : Form
{
    /// <summary>عنصر قائمة الحالة: قيمة رقمية (byte?) + نص عربي — لا ربط بالـ SelectedIndex.</summary>
    private sealed record StatusOption(byte? Value, string Text);

    private const string NoInvoiceSelectedText = "لم تُحدَّد فاتورة";
    private const string PaymentModeTitle = "اختيار فاتورة لسداد المورد";

    // حالات فاتورة الشراء (RULE-019) — ثوابت بدل الأرقام الصريحة.
    private const byte DraftStatus = 1;
    private const byte PostedStatus = 2;
    private const byte CancelledStatus = 3;

    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    private readonly Dictionary<int, PurchaseInvoiceDto> _invoicesById = new();
    private List<PurchaseInvoiceDto> _invoices = new();

    private DateTime _defaultFrom;
    private DateTime _defaultTo;

    // ── وضع «سداد المورد» (TASK — منتقي فاتورة لسداد الموردين) ─────────────────
    // الوضع الافتراضي (مرتجع الشراء) لا يتغيّر: التصفية والتحقق وسلوك الاختيار كما هي.
    private bool _supplierPaymentMode;
    private int _supplierFilterId;
    private string? _supplierName;

    /// <summary>آخر فاتورة اختيرت في وضع السداد — تُستخدم لاستعادة الاختيار عند إعادة الفتح.</summary>
    private static int? _lastSelectedInvoiceId;

    /// <summary>مورد آخر فاتورة محفوظة في <see cref="_lastSelectedInvoiceId"/> — يمنع تسرّب الاختيار بين الموردين.</summary>
    private static int? _lastSelectedInvoiceSupplierId;

    private CancellationTokenSource? _listCts;
    private CancellationTokenSource? _detailCts;

    // B-10: مهلة قصيرة قبل استدعاء الخدمة مع كل حرف (يُحرَّر المؤقّت مع components في Dispose).
    private const int SearchDebounceMilliseconds = 280;
    private System.Windows.Forms.Timer? _searchDebounceTimer;

    // B-10: لا تتكرّر نافذة الخطأ لنفس السبب مع كل ضغطة حرف.
    private string? _lastListError;

    private IServiceProvider? _serviceProvider;

    /// <summary>الفاتورة الكاملة (بالسطور) بعد <c>GetByIdAsync</c> — هي ما يُعاد للمستدعي.</summary>
    private PurchaseInvoiceDto? _detailInvoice;
    private int? _detailInvoiceId;

    private int? _selectedInvoiceId;

    // يبدأ true حتى لا ينطلق أي تحميل من داخل المنشئ قبل اكتمال تهيئة أدوات التصفية.
    private bool _isInitializing = true;

    // أثناء إعادة تعبئة الشبكة تتغيّر الخلية الحالية عشرات المرات — فلا نطلب تفاصيل
    // إلا مرة واحدة بعد استقرار التحديد (بدل سلسلة نداءات تُلغى إحداها الأخرى).
    private bool _populating;

    /// <summary>الفاتورة المختارة كاملةً (رأس + سطور) — تُقرأ من شاشة المرتجع بعد <c>DialogResult.OK</c>.</summary>
    public PurchaseInvoiceDto? SelectedInvoice { get; private set; }

    /// <summary>RULE-N268 — حدث إرجاع الاختيار: يُطلق بفاتورة الشراء المحمَّلة كاملةً قبل إغلاق الحوار بـ<c>OK</c> (الخاصية <see cref="SelectedInvoice"/> باقية للتوافق الرجعي).</summary>
    public event DataBackEventHandler<PurchaseInvoiceDto>? DataBack;

    private IPurchaseInvoiceDesktopService PurchaseApi =>
        _serviceProvider!.GetRequiredService<IPurchaseInvoiceDesktopService>();

    /// <summary>مُنشئ التصميم — بلا حاوية خدمات (يفتح في مصمّم VS فقط).</summary>
    private frmPurchaseInvoiceSelection()
    {
        _defaultFrom = DateTime.Today.AddMonths(-12);
        _defaultTo = DateTime.Today;

        InitializeComponent();

        // B-10: مؤقّت مهلة البحث — يُسجَّل في components فيُحرَّر مع النموذج بلا تسريب.
        _searchDebounceTimer = new System.Windows.Forms.Timer(components) { Interval = SearchDebounceMilliseconds };
        _searchDebounceTimer.Tick += _SearchDebounceTimer_Tick;

        _InitializeKeyboard();
        _LoadStatusOptions();
    }

    public frmPurchaseInvoiceSelection(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;

        // RULE-N63/RULE-N145: يتبنّى btnToggleFilters المُعلَن في المصمّم ويوصِّل طيّ التصفية + F9
        // وحفظ الحالة. آخر سطر في المُنشئ العام.
        FilterPanelHelper.Attach(this, serviceProvider);
    }

    /// <summary>
    /// وضع «سداد المورد» (يُستدعى قبل <see cref="Form.ShowDialog()"/>): يقصر القائمة على فواتير
    /// المورد المحدد، ويوسّع المدى الافتراضي إلى 5 سنوات حتى لا تُخفى الفواتير القديمة غير المسددة،
    /// ويغيّر قواعد الاختيار إلى «فاتورة شراء مُرحّلة وعليها متبقٍّ». الوضع الافتراضي (مرتجع الشراء)
    /// لا يتأثر إن لم يُستدعَ هذا التهيئة.
    /// </summary>
    public void ConfigureForSupplierPayment(int supplierId, string? supplierName = null)
    {
        _supplierPaymentMode = true;
        _supplierFilterId = supplierId;
        _supplierName = string.IsNullOrWhiteSpace(supplierName) ? null : supplierName.Trim();

        // لا يتسرّب آخر اختيار من مورد لآخر: يُصفَّر عند تغيّر المورد ويُسجَّل المورد الحالي.
        if (_lastSelectedInvoiceSupplierId != supplierId)
            _lastSelectedInvoiceId = null;
        _lastSelectedInvoiceSupplierId = supplierId;

        // مدى افتراضي أوسع في هذا الوضع (5 سنوات) — يُقرأ في Load وفي «مسح التصفية».
        _defaultFrom = DateTime.Today.AddYears(-5);
        _defaultTo = DateTime.Today;

        lblMode.Text = _supplierName is null
            ? PaymentModeTitle
            : $"{PaymentModeTitle} — {_supplierName}";
        Text = PaymentModeTitle;

        // عناصر واجهة خاصة بوضع السداد (لا تُلمس نصوص الوضع الافتراضي — مرتجع الشراء).
        btnViewInvoice.Visible = true;
        tooltip.SetToolTip(btnSelect, "اختيار الفاتورة المحددة لسداد المورد (Enter)");
        lblHint.Text = "سطر مزدوج النقر أو Enter للاختيار · F5 تحديث · Esc إلغاء";

        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
    }

    // ── التهيئة ────────────────────────────────────────────────────────────────

    /// <summary>RULE-N147: الزر الأساسي لهذه الشاشة — «اختيار» (يبقى على زرّه ولا يُستدعى تلقائياً من حقول التصفية).</summary>
    private Button? _PrimaryActionButton() => btnSelect;

    /// <summary>RULE-N40…RULE-N47 + RULE-N95: الستة كاملة + ↓ من البحث إلى القائمة (منتقي).</summary>
    private void _InitializeKeyboard()
    {
        // RULE-N191/N193: نطاق التصفية بترتيب العرض فلا يبتلع AcceptButton ضغطة Enter باختيار فاتورة غير مقصودة.
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);   // RULE-N46 + RULE-N54b — لون الحقل النشط حيّاً
        KeyboardHelper.WireArrowNavigation(this);              // RULE-N45
        KeyboardHelper.WireButtonDisabledVisual(btnSelect, btnViewInvoice, btnClearFilters);   // RULE-N43
        // RULE-N47/N148: F5 تحديث — نفس زر «تحديث» (RESET كامل: التصفية ← التحديد ← القائمة ← السطور).
        KeyboardHelper.WireGlobalShortcuts(this,               // RULE-N47 — Esc يملكه CancelButton
            (Keys.F5, () => btnRefresh.PerformClick()));

        // RULE-N147/N193 (RULE-N251 — نقل صنف G6-F4 من شقيقة المبيعات frmSalesInvoiceSelection):
        // Enter = الزر الأساسي للشاشة («اختيار»)، وAcceptButton يُسند صراحةً لأن WireEnterAsTab يُعلن
        // Enter مفتاح إدخال على حقول gbFilter فلا يبتلعه AcceptButton باختيار فاتورة غير مقصودة.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        KeyboardHelper.WireSearchToGrid(txtSearch, dgvInvoices);
    }

    /// <summary>
    /// قائمة الحالة: «الكل» (null) ثم قيم enum الحقيقية 1/2/3 من البيت الواحد
    /// <see cref="DocumentTextHelper.StatusOptions"/> — لا تُكتب الأزواج في الشاشة (RULE-N169).
    /// </summary>
    private void _LoadStatusOptions()
    {
        var options = new List<StatusOption> { new(null, "الكل") };   // العنصر المحايد محلّي — ليس نص حالة

        foreach (var (value, text) in DocumentTextHelper.StatusOptions)
            options.Add(new(value, text));

        cbStatus.DisplayMember = nameof(StatusOption.Text);
        cbStatus.ValueMember = nameof(StatusOption.Value);
        cbStatus.DataSource = options;
        cbStatus.SelectedIndex = 0;
    }

    /// <summary>الثيم (RULE-N50…RULE-N53): الشبكتان + الملخص، ثم <c>Apply(this)</c> آخر سطر.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvInvoices);
        GreenThemeHelper.ApplyGrid(dgvLines);

        lblRecordsCount.ForeColor = GreenThemeHelper.TextStrong;      // RULE-N53
        lblInvoiceSummary.ForeColor = GreenThemeHelper.TextStrong;

        // RULE-N22/RULE-N52: سلوك الشبكتين تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvInvoices.ReadOnly = true;
        dgvInvoices.AllowUserToAddRows = false;
        dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvInvoices.MultiSelect = false;
        dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        dgvLines.ReadOnly = true;
        dgvLines.AllowUserToAddRows = false;
        dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLines.MultiSelect = false;
        dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── تحميل القائمة ──────────────────────────────────────────────────────────

    /// <summary>
    /// قراءة القائمة من الخدمة بالمعايير الحالية (لا تصفية محلية — TASK-016 §5.2)،
    /// مع إلغاء أي قراءة سابقة لم تكتمل حتى لا يتغلّب ردٌّ قديم على الأحدث.
    /// </summary>
    private async void _RefreshInvoicesList()
    {
        if (_isInitializing || _serviceProvider is null)
            return;

        // B-10: أي قراءة مباشرة (زر/فلتر آخر) تُلغي مهلة البحث المعلّقة فلا تتكرر القراءة.
        _searchDebounceTimer?.Stop();

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;

        // حماية النطاق: لا ننادي الخدمة إذا كان النطاق معكوساً.
        if (from > to)
        {
            clsDialogs.Warning("تاريخ البداية «من» يجب أن يكون قبل تاريخ النهاية «إلى» أو مساوياً له.");
            return;
        }

        _listCts?.Cancel();
        _listCts?.Dispose();
        _listCts = new CancellationTokenSource();
        CancellationToken ct = _listCts.Token;

        Cursor = Cursors.WaitCursor;
        var loaded = new List<PurchaseInvoiceDto>();
        bool succeeded = false;

        try
        {
            byte? status = cbStatus.SelectedValue as byte?;
            string? search = string.IsNullOrWhiteSpace(txtSearch.Text) ? null : txtSearch.Text.Trim();

            // «إلى» حدّ شامل في العقد والتنفيذين (`InvoiceDate <= to`) — فلا يُزاد يوماً.
            var result = await PurchaseApi.GetAllAsync(search, from, to, status, ct);

            if (ct.IsCancellationRequested)
                return;

            if (result.IsSuccess && result.Value != null)
            {
                loaded = result.Value.ToList();

                // وضع سداد المورد: الخدمة لا تقبل تصفية بمورد — تُصفّى القائمة هنا على مورد السند
                // (كل الحالات تبقى ظاهرة؛ التحقق من صلاحية الاختيار في مكانه).
                if (_supplierPaymentMode)
                    loaded = loaded.Where(i => i.SupplierId == _supplierFilterId).ToList();

                succeeded = true;
                _lastListError = null;
            }
            else
            {
                _ShowListErrorOnce(result.Error ?? "تعذر تحميل فواتير الشراء. يرجى إعادة المحاولة.");
            }
        }
        catch (OperationCanceledException)
        {
            return;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة فواتير الشراء في شاشة اختيار الفاتورة");

            if (!ct.IsCancellationRequested)
            {
                _ShowListErrorOnce("تعذر تحميل فواتير الشراء. يرجى إعادة المحاولة.");
            }
            return;
        }
        finally
        {
            if (!IsDisposed && _listCts != null && _listCts.Token == ct)
                Cursor = Cursors.Default;
        }

        if (ct.IsCancellationRequested || IsDisposed || !succeeded)
            return;

        _invoices = loaded;
        _PopulateInvoicesGrid();
    }

    /// <summary>B-10: نافذة خطأ واحدة لكل سبب — لا تتكرر مع كل ضغطة حرف.</summary>
    private void _ShowListErrorOnce(string message)
    {
        if (string.Equals(_lastListError, message, StringComparison.Ordinal))
            return;

        _lastListError = message;
        clsDialogs.Error(message);
    }

    /// <summary>B-10: انتهاء مهلة البحث — قراءة واحدة بعد توقف الكتابة.</summary>
    private void _SearchDebounceTimer_Tick(object? sender, EventArgs e)
    {
        _searchDebounceTimer?.Stop();
        _RefreshInvoicesList();
    }

    private void _PopulateInvoicesGrid()
    {
        int? keepSelectionId = _selectedInvoiceId;

        // وضع السداد: استعادة آخر فاتورة اختيرت لهذا المورد (إن لم يكن هناك تحديد حالي وما زالت في القائمة).
        if (_supplierPaymentMode && keepSelectionId is null && _lastSelectedInvoiceSupplierId == _supplierFilterId)
            keepSelectionId = _lastSelectedInvoiceId;

        _populating = true;
        try
        {
            dgvInvoices.Rows.Clear();
            _invoicesById.Clear();

            foreach (var inv in _invoices)
            {
                int rowIndex = dgvInvoices.Rows.Add(
                    inv.Id,
                    inv.InvoiceNo,
                    clsFormat.DateToShort(inv.InvoiceDate.ToDateTime(TimeOnly.MinValue)),
                    inv.SupplierName ?? string.Empty,
                    inv.PaymentTypeDisplay,
                    clsFormat.Money(inv.TotalAmount),
                    clsFormat.Money(inv.PaidAmount),
                    clsFormat.Money(inv.DueAmount),
                    DocumentTextHelper.StatusText(inv.Status));

                var row = dgvInvoices.Rows[rowIndex];

                // RULE: الربط بالمعرّف لا بترتيب السطر.
                row.Tag = inv.Id;
                _invoicesById[inv.Id] = inv;

                // تلوين خفيف لكامل السطر حسب الحالة — وتصفير صريح للسطر السليم
                // حتى لا يبقى لون سطر سابق على سطر معاد استخدامه.
                row.DefaultCellStyle.BackColor = inv.Status switch
                {
                    CancelledStatus => GreenThemeHelper.StatusDangerBack,
                    DraftStatus => GreenThemeHelper.StatusWarningBack,
                    _ => Color.Empty
                };
            }

            // إبقاء حارس التعبئة فعّالاً أثناء استعادة التحديد حتى لا يُطلق SelectionChanged نداء تفاصيل مكرراً
            // (RULE-N169: نداء واحد بعد استقرار التحديد في نهاية هذا المعالج).
            _RestoreSelection(keepSelectionId);
        }
        finally
        {
            _populating = false;
        }

        lblRecordsCount.Text = $"النتائج: {clsFormat.Number(_invoices.Count)}";

        lblNoData.Visible = _invoices.Count == 0;
        if (lblNoData.Visible)
            lblNoData.BringToFront();

        _UpdateActionButtons();
        _UpdateClearFiltersState();
        _LoadInvoiceDetailsAsync(_GetSelectedInvoice()?.Id);   // تفاصيل واحدة بعد استقرار التحديد
    }

    /// <summary>يعيد التحديد على نفس الفاتورة (بالمعرّف) بعد إعادة تعبئة الشبكة.</summary>
    private void _RestoreSelection(int? invoiceId)
    {
        if (dgvInvoices.Rows.Count == 0)
        {
            _selectedInvoiceId = null;
            _ClearDetails();
            return;
        }

        int targetRow = 0;

        if (invoiceId.HasValue)
        {
            foreach (DataGridViewRow row in dgvInvoices.Rows)
            {
                if (row.Tag is int id && id == invoiceId.Value)
                {
                    targetRow = row.Index;
                    break;
                }
            }
        }

        dgvInvoices.ClearSelection();
        var target = dgvInvoices.Rows[targetRow];
        if (dgvInvoices.Columns.Contains("colInvNo"))
            dgvInvoices.CurrentCell = target.Cells["colInvNo"];
        target.Selected = true;
    }

    // ── بيانات الفاتورة المحددة (الرأس + السطور) ───────────────────────────────

    /// <summary>
    /// نداء <c>GetByIdAsync</c> واحد يعطي الفاتورة كاملة بسطورها (TASK-016 §5.3).
    /// فشله ⇒ رسالة عربية والقائمة تبقى كما هي بلا مسح.
    /// </summary>
    private async void _LoadInvoiceDetailsAsync(int? invoiceId)
    {
        _detailCts?.Cancel();
        _detailCts?.Dispose();
        _detailCts = null;

        if (!invoiceId.HasValue || invoiceId.Value <= 0 || _serviceProvider is null)
        {
            _ClearDetails();
            return;
        }

        var cts = new CancellationTokenSource();
        _detailCts = cts;
        CancellationToken ct = cts.Token;

        Cursor = Cursors.WaitCursor;

        try
        {
            var result = await PurchaseApi.GetByIdAsync(invoiceId.Value, ct);

            if (ct.IsCancellationRequested || IsDisposed)
                return;

            if (!result.IsSuccess || result.Value is null)
            {
                _ClearDetails();
                clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات الفاتورة المحددة. يرجى إعادة المحاولة.");
                return;
            }

            _detailInvoice = result.Value;
            _detailInvoiceId = result.Value.Id;
            _ShowInvoiceDetails(result.Value);
        }
        catch (OperationCanceledException)
        {
            // اختيار أحدث ألغى هذا النداء — لا رسالة.
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل تفاصيل فاتورة الشراء {InvoiceId} في شاشة الاختيار", invoiceId.Value);

            if (!ct.IsCancellationRequested && !IsDisposed)
                clsDialogs.Error("تعذر تحميل بيانات الفاتورة المحددة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed && ReferenceEquals(_detailCts, cts))
                Cursor = Cursors.Default;
        }
    }

    /// <summary>ملء شبكة السطور + رأس الفاتورة — عرض فقط من الـDTO بلا أي حساب.</summary>
    private void _ShowInvoiceDetails(PurchaseInvoiceDto invoice)
    {
        lblInvoiceSummary.Text =
            $"فاتورة رقم {invoice.InvoiceNo}"
            + $" · {clsFormat.DateToShort(invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue))}"
            + $" · {invoice.SupplierName}"
            + $" · نوع الدفع: {invoice.PaymentTypeDisplay}"
            + $" · الإجمالي: {clsFormat.Money(invoice.TotalAmount)}"
            + $" · المدفوع: {clsFormat.Money(invoice.PaidAmount)}"
            + $" · المتبقي: {clsFormat.Money(invoice.DueAmount)}"
            + $" · الحالة: {DocumentTextHelper.StatusText(invoice.Status)}";

        dgvLines.Rows.Clear();

        var items = invoice.Items;

        if (items is null)
            return;

        foreach (var line in items)
        {
            dgvLines.Rows.Add(
                line.ProductId,                 // colLineProductId — «رقم الصنف» = ProductId (RULE-N254)
                line.ProductName,
                clsFormat.Quantity(line.Quantity),
                clsFormat.Money(line.LandedUnitCost),   // سعر التكلفة الواصل — العضو الحقيقي في الـDTO
                clsFormat.Money(line.DiscountAmount),
                clsFormat.Money(line.LineTotal));
        }
    }

    /// <summary>يمسح تفاصيل الفاتورة المحددة (لا تُمسّ القائمة).</summary>
    private void _ClearDetails()
    {
        _detailInvoice = null;
        _detailInvoiceId = null;

        dgvLines.Rows.Clear();
        lblInvoiceSummary.Text = NoInvoiceSelectedText;
    }

    // ── المساعدات ──────────────────────────────────────────────────────────────

    /// <summary>يحلّ الفاتورة المحددة عبر معرّفها المحفوظ في Row.Tag (لا بترتيب السطر).</summary>
    private PurchaseInvoiceDto? _GetSelectedInvoice()
    {
        if (dgvInvoices.CurrentRow?.Tag is not int invoiceId)
            return null;

        return _invoicesById.TryGetValue(invoiceId, out var invoice) ? invoice : null;
    }

    /// <summary>
    /// قاعدة أهلية الاختيار: فاتورة شراء مُرحّلة (Posted) في كل المسارات — لا مسودة ولا ملغاة
    /// (ورسائل الرفض عند النقر تبقى كما هي في <see cref="btnSelect_Click"/>)؛
    /// وفي وضع سداد المورد يلزم أيضاً وجود متبقٍّ موجب.
    /// </summary>
    private bool _IsInvoiceSelectable(PurchaseInvoiceDto? invoice)
    {
        if (invoice is null)
            return false;

        if (invoice.Status != PostedStatus)
            return false;

        return !_supplierPaymentMode || invoice.RemainingAmount > 0m;
    }

    /// <summary>RULE-N43: «اختيار» مفعّل حسب أهلية الفاتورة المحددة، و«عرض/تعديل» عند وجود تحديد.</summary>
    private void _UpdateActionButtons()
    {
        var invoice = _GetSelectedInvoice();

        btnSelect.Enabled = _IsInvoiceSelectable(invoice);
        btnViewInvoice.Enabled = invoice is not null;
    }

    /// <summary>RULE-N148/RULE-N43: «مسح التصفية» مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtSearch.Text)
            || cbStatus.SelectedIndex > 0
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل).</summary>
    private void _ResetFilterInputs()
    {
        txtSearch.Clear();
        if (cbStatus.Items.Count > 0)
            cbStatus.SelectedIndex = 0;   // «الكل»

        dtpFrom.Value = _defaultFrom;
        dtpTo.Value = _defaultTo;
    }

    /// <summary>
    /// «مسح التصفية» (RULE-N148): يعيد أدوات التصفية إلى افتراضها ويعيد الشبكة إلى وضعها
    /// الافتراضي — **بلا** إعادة تحميل كاملة للشاشة (لا دلائل ولا حفظ التحديد ولا وضع عرض)،
    /// ولكن بنداء قراءة واحد بالمعايير الافتراضية، لأن التصفية على الخدمة لا في الشاشة.
    /// </summary>
    private void _ClearAllFilters()
    {
        _isInitializing = true;
        try
        {
            _ResetFilterInputs();
        }
        finally
        {
            _isInitializing = false;
        }

        _UpdateClearFiltersState();
        _lastListError = null;   // مسح التصفية إجراء مستخدم صريح ⇒ يُسمح بعرض الخطأ القائم مرة أخرى
        _RefreshInvoicesList();
    }

    // ── الأحداث ────────────────────────────────────────────────────────────────

    private void frmPurchaseInvoiceSelection_Load(object? sender, EventArgs e)
    {
        _isInitializing = true;
        try
        {
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
            cbStatus.SelectedIndex = 0;
            txtSearch.Clear();
        }
        finally
        {
            _isInitializing = false;
        }

        ApplyGreenTheme();
        _UpdateClearFiltersState();
        _UpdateActionButtons();
        _RefreshInvoicesList();

        // المؤشر يبدأ في البحث (TASK-016 §9 — ثم ↓ إلى القائمة ثم Enter اختيار).
        ActiveControl = txtSearch;
        txtSearch.Focus();
    }

    private void btnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    /// <summary>
    /// «اختيار» — يرفض الفاتورة الملغاة برسالة عربية (RULE-N167)، ويُعيد الفاتورة **بسطورها**
    /// (يُكمِل بالسطور من <c>GetByIdAsync</c> إن لم تكن محمّلة بعد) ثم يُغلق بـ <c>OK</c>.
    /// </summary>
    private async void btnSelect_Click(object? sender, EventArgs e)
    {
        var invoice = _GetSelectedInvoice();

        if (invoice is null)
        {
            clsDialogs.Warning("اختر فاتورة من القائمة أولاً.");
            return;
        }

        if (_supplierPaymentMode)
        {
            // وضع سداد المورد: لا سداد إلا لفاتورة شراء مُرحّلة وعليها مبلغ متبقٍّ.
            if (invoice.Status != PostedStatus)
            {
                clsDialogs.Warning("لا يمكن سداد إلا فاتورة شراء مُرحّلة. اختر فاتورة مُرحّلة.");
                return;
            }

            if (invoice.RemainingAmount <= 0m)
            {
                clsDialogs.Warning("هذه الفاتورة مدفوعة بالكامل ولا يوجد مبلغ متبقٍّ لسدادها.");
                return;
            }
        }
        // الوضع الافتراضي (مرتجع الشراء): لا مرتجع إلا من فاتورة شراء مُرحَّلة (Posted — RULE-019): لا مسودة ولا ملغاة.
        else if (invoice.Status != PostedStatus)
        {
            clsDialogs.Warning("لا يمكن إنشاء مرتجع إلا من فاتورة شراء مُرحَّلة. اختر فاتورة مُرحَّلة.");
            return;
        }

        if (_detailInvoice is null || _detailInvoiceId != invoice.Id)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var result = await PurchaseApi.GetByIdAsync(invoice.Id);

                if (!result.IsSuccess || result.Value is null)
                {
                    clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات الفاتورة المختارة. يرجى إعادة المحاولة.");
                    return;
                }

                _detailInvoice = result.Value;
                _detailInvoiceId = result.Value.Id;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "فشل تحميل فاتورة الشراء المختارة {InvoiceId} قبل إرجاعها", invoice.Id);
                clsDialogs.Error("تعذر تحميل بيانات الفاتورة المختارة. يرجى إعادة المحاولة.");
                return;
            }
            finally
            {
                if (!IsDisposed)
                    Cursor = Cursors.Default;
            }
        }

        // B-9: استثناء مشترك في معالج الاستقبال لا يُسقط التطبيق (RULE-N25).
        try
        {
            SelectedInvoice = _detailInvoice;
            if (_detailInvoice is not null)
                DataBack?.Invoke(this, _detailInvoice);   // RULE-N268 — الكائن المحمَّل كاملاً قبل الإغلاق

            // «آخر اختيار» خاص بوضع السداد فقط — لا يُكتب في وضع مرتجع الشراء.
            if (_supplierPaymentMode)
            {
                _lastSelectedInvoiceId = invoice.Id;
                _lastSelectedInvoiceSupplierId = _supplierFilterId;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إرجاع فاتورة الشراء المختارة {InvoiceId} إلى الشاشة الطالبة", invoice.Id);
            if (!IsDisposed)
                clsDialogs.Error("تعذر إرجاع الفاتورة المحددة إلى الشاشة الطالبة. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// «عرض / تعديل الفاتورة»: يفتح شاشة فاتورة الشراء الموحّدة على الفاتورة المحددة
    /// (<c>LoadData</c> — المُرحّلة تُفتح للعرض فقط حسب منطق الشاشة نفسها)، ثم يُعيد تحميل
    /// القائمة بعد الإغلاق مع الحفاظ على التحديد لتظهر أي تعديلات/ترحيل/سداد.
    /// </summary>
    private async void btnViewInvoice_Click(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var invoice = _GetSelectedInvoice();
            if (invoice is null || _serviceProvider is null)
                return;

            PurchaseInvoiceDto? full = _detailInvoice is not null && _detailInvoiceId == invoice.Id
                ? _detailInvoice
                : null;

            if (full is null)
            {
                var result = await PurchaseApi.GetByIdAsync(invoice.Id);

                if (!result.IsSuccess || result.Value is null)
                {
                    clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات الفاتورة المحددة. يرجى إعادة المحاولة.");
                    return;
                }

                full = result.Value;
                _detailInvoice = full;
                _detailInvoiceId = full.Id;
            }

            using var editor = _serviceProvider.GetRequiredService<frmAddUpdatePurchaseInvoice>();
            editor.LoadData(full);
            editor.ShowDialog(this);

            if (IsDisposed)
                return;

            _RefreshInvoicesList();
            _UpdateActionButtons();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل فتح شاشة فاتورة الشراء من شاشة اختيار الفاتورة");
            if (!IsDisposed)
                clsDialogs.Error("تعذر فتح شاشة الفاتورة المحددة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى إعداداتها الافتراضية
    /// (RULE-N148): أدوات التصفية ← الفاتورة المحددة ← القائمة ← السطور.
    /// وليس بديلاً عن «مسح التصفية».
    /// </summary>
    private void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _isInitializing = true;
        try
        {
            _ResetFilterInputs();
        }
        finally
        {
            _isInitializing = false;
        }

        _selectedInvoiceId = null;
        _ClearDetails();
        _UpdateClearFiltersState();
        _lastListError = null;   // تحديث صريح بطلب المستخدم ⇒ يُسمح بعرض الخطأ مرة أخرى إن تكرر
        _RefreshInvoicesList();
    }

    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearAllFilters();
        txtSearch.Focus();
    }

    // ── أحداث التصفية ──────────────────────────────────────────────────────────

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _UpdateClearFiltersState();

        // B-10: مهلة قصيرة بدل نداء الخادم مع كل حرف (تُعاد من أولها مع كل ضغطة).
        if (_searchDebounceTimer is null)
        {
            _RefreshInvoicesList();
            return;
        }

        _searchDebounceTimer.Stop();
        _searchDebounceTimer.Start();
    }

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _RefreshInvoicesList();
    }

    private void dtpFrom_ValueChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _RefreshInvoicesList();
    }

    private void dtpTo_ValueChanged(object? sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _RefreshInvoicesList();
    }

    // ── أحداث الشبكة ───────────────────────────────────────────────────────────

    private void dgvInvoices_SelectionChanged(object? sender, EventArgs e)
    {
        var invoice = _GetSelectedInvoice();
        _selectedInvoiceId = invoice?.Id;

        _UpdateActionButtons();

        // أثناء التعبئة لا نطلب التفاصيل — تُطلب مرة واحدة في نهاية _PopulateInvoicesGrid.
        if (_populating)
            return;

        _UpdateClearFiltersState();
        _LoadInvoiceDetailsAsync(invoice?.Id);
    }

    private void dgvInvoices_DoubleClick(object? sender, EventArgs e)
    {
        if (btnSelect.Enabled)
            btnSelect.PerformClick();
    }

    // ── قائمة السياق (RULE-N23) ────────────────────────────────────────────────

    private void cmsRows_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_GetSelectedInvoice() is null)
        {
            e.Cancel = true;
            return;
        }

        cmsSelect.Enabled = btnSelect.Enabled;
    }

    private void cmsSelect_Click(object? sender, EventArgs e)
    {
        if (btnSelect.Enabled)
            btnSelect.PerformClick();
    }

    private void cmsRefresh_Click(object? sender, EventArgs e) => btnRefresh_Click(sender, e);

    // ── الإغلاق ─────────────────────────────────────────────────────────────────

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (_searchDebounceTimer is not null)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Tick -= _SearchDebounceTimer_Tick;
        }

        _listCts?.Cancel();
        _listCts?.Dispose();
        _listCts = null;

        _detailCts?.Cancel();
        _detailCts?.Dispose();
        _detailCts = null;

        base.OnFormClosed(e);
    }
}
