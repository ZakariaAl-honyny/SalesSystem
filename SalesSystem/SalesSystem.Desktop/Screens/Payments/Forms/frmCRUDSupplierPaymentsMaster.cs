using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Screens.Purchases.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.Payments.Forms;

/// <summary>
/// شاشة سندات صرف الموردين المدمجة (<c>frm*Master</c>) — النمط المُشهَد
/// (<c>RULE-N100</c>/<c>RULE-N104</c> · §2.52 MASTER): محرر المستند + <c>gbFilter</c>
/// + <c>pnlSummary</c> + شبكة القائمة في شاشة واحدة.
/// <para>
/// <b>العقد كما هو (<c>D-04</c>):</b> <c>ISupplierPaymentDesktopService</c> —
/// <c>GetAllAsync</c> · <c>CreateAsync</c> · <c>CancelAsync</c>. <b>لا <c>UpdateAsync</c></b>
/// ⇒ لا تعديل ولا حذف: الإنشاء يُرحّل السند فوراً (R-1) والإلغاء هو بديل الحذف (<c>RULE-004</c>).
/// </para>
/// <para>
/// <b>آلة الحالة (<c>RULE-N150</c>):</b> <see cref="EntryMode"/> + <c>_ApplyModeState()</c>
/// مركزية تُستدعى بعد كل انتقال. الحقول معطّلة في وضع العرض (<c>RULE-N149</c>)، والسند
/// المحمَّل <b>للعرض فقط</b> (غير قابل للتعديل) والإلغاء وحده متاح ما لم يكن ملغى.
/// </para>
/// <para>
/// <b>حدّ الأخطاء واحد (<c>RULE-N205</c>):</b> <c>try/catch</c> في معالجات <c>async void</c>
/// فقط (استثناءها يُسقط التطبيق — <c>RULE-N25</c>)، ورسائل <c>Result</c> تُعرض عربية في مكانها.
/// </para>
/// </summary>
public partial class frmCRUDSupplierPaymentsMaster : Form
{
    private readonly IServiceProvider _serviceProvider = null!;

    // ── الخدمات عبر خصائص مطبوعة النوع (RULE-N03/RULE-N04) ────────────────────
    private ISupplierPaymentDesktopService PaymentService => _serviceProvider.GetRequiredService<ISupplierPaymentDesktopService>();
    private ICashBoxDesktopService CashBoxService => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private IDocumentSequenceDesktopService DocumentSequenceService => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();
    private IPurchaseInvoiceDesktopService PurchaseService => _serviceProvider.GetRequiredService<IPurchaseInvoiceDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    // ── الحالة ────────────────────────────────────────────────────────────────
    /// <summary>كل السندات كما وردت من الخدمة (مصدر التصفية والملخّص).</summary>
    private readonly List<SupplierPaymentDto> _allPayments = new();

    /// <summary>نتيجة التصفية الحالية — ما تعرضه الشبكة.</summary>
    private List<SupplierPaymentDto> _filteredPayments = new();

    /// <summary>قائمة الصناديق النشطة المحمَّلة.</summary>
    private List<CashBoxDto> _cashBoxes = new();

    /// <summary>المورد المختار لسند الصرف — من منتقي الموردين <c>frmSupplierSelection</c> (0 = لا اختيار).</summary>
    private int _selectedSupplierId;
    private string _selectedSupplierName = string.Empty;

    /// <summary>null = لا سند محمَّل في المحرر.</summary>
    private int? _editId;

    /// <summary>الفاتورة المرتبطة المختارة من المنتقي — null = بلا ربط (اختياري).</summary>
    private PurchaseInvoiceDto? _selectedInvoice;

    /// <summary>حالة السند المحمَّل — أساس حظر الإلغاء للملغي.</summary>
    private byte _loadedStatus = StatusDraft;

    /// <summary>نص حالة السند المحمَّل كما ورد من الخدمة — يُستهلك في شريط الوضع (توحيد الصياغة).</summary>
    private string _loadedStatusName = string.Empty;

    /// <summary>تعليق التصفية الفورية أثناء التهيئة وإعادة الضبط البرمجية (RULE-N59).</summary>
    private bool _isInitializing = true;

    /// <summary>حارس انشغال واحد (S01-03): يشمل الحفظ والإلغاء والتحديث وتحميل الصف — يمنع التداخل أثناء أي انتظار.</summary>
    private bool _isSaving;

    /// <summary>معرّف السند المطلوب تحديده عند الفتح من شاشة أخرى (تنقّل — RULE-N132).</summary>
    private int? _pendingSelectId;

    /// <summary>هل انتهى التحميل الأول للبيانات؟ أساس تطبيق التحديد المطلوب فوراً أو بعده.</summary>
    private bool _dataLoaded;

    /// <summary>المدى الافتراضي وقت الإنشاء — يعيده «مسح التصفية» و«تحديث» (RULE-N148).</summary>
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    /// <summary>سقف حقل المبلغ الأصلي من المصمّم — يُستعاد في «إعادة الضبط» فلا يبقى موسّعاً من سند محفوظ.</summary>
    private readonly decimal _defaultAmountMaximum;

    private EntryMode _mode = EntryMode.Browsing;

    private const string FormTitle = "(( سندات صرف الموردين ))";

    private const byte StatusDraft = 1;
    private const byte StatusPosted = 2;
    private const byte StatusCancelled = 3;

    /// <summary>أوضاع الشاشة — آلة الحالة الواحدة (RULE-N150).</summary>
    private enum EntryMode
    {
        /// <summary>وضع العرض: كل الحقول معطّلة، والمتاح «جديد» فقط (RULE-N149).</summary>
        Browsing,

        /// <summary>إضافة سند جديد: الحقول مفعّلة والحفظ متاح.</summary>
        Adding,

        /// <summary>سند محمَّل من الشبكة: للعرض فقط (العقد لا يحمل تحديثاً — الإنشاء يُرحّل فوراً).</summary>
        Editing
    }

    /// <summary>منشئ التصميم — لمصمّم Visual Studio فقط (بلا خدمات DI).</summary>
    private frmCRUDSupplierPaymentsMaster()
    {
        InitializeComponent();
        _defaultAmountMaximum = numAmount.Maximum;
    }

    public frmCRUDSupplierPaymentsMaster(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;

        // تصفية افتراضية = هذا الشهر حتى اليوم (RULE-N59) — تُبنى قبل توصيل معالجات القيم.
        _defaultFrom = _StartOfCurrentMonth();
        _defaultTo = DateTime.Today;
        _LoadStatusOptions();
        _BindPaymentMethods();
        _SetDateRange(_defaultFrom, _defaultTo);
        _isInitializing = false;

        // حقل التصفية خارج نطاق WireEnterAsTab(pnlFields, …): Enter يطبّق التصفية وEsc يمسحها (RULE-N59/N193).
        txtFilterValue.PreviewKeyDown += txtFilterValue_PreviewKeyDown;
        txtFilterValue.KeyDown += txtFilterValue_KeyDown;

        // RULE-N191/RULE-N193 — Enter داخل لوحة المحرر يمشي بترتيب العرض ثم يُسلِّم التركيز
        // لزر الوضع الحالي بلا تنفيذ. الاستدعاء **ثنائي الوسيط** حصراً.
        KeyboardHelper.WireEnterAsTab(pnlFields, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);                                                    // RULE-N41
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46/RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                                     // RULE-N45

        // مظهر التعطيل الموحّد للأزرار (RULE-N43/RULE-N154).
        KeyboardHelper.WireButtonDisabledVisual(btnSave, btnCancelDocument, btnClearFilters, btnPickSupplier, btnPickInvoice, btnClearInvoice);

        // الاختصارات الموحّدة (RULE-N47): F2 جديد · F5 تحديث · Esc إلغاء/مسح التصفية.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Escape, _GlobalEscape));

        // Enter = الزر الأساسي للوضع الحالي (RULE-N147).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180…N183 — الحقول المطلوبة تُعلَن هنا فقط، والتقييم/الأيقونة/الومضة في البيت الواحد.
        // ترتيب الاستدعاء ملزم: **بعد** WireFocusHighlight (RULE-N183).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtPaymentNo, "يرجى إدخال رقم السند."),
            new RequiredField(txtSelectedSupplier, "يرجى اختيار المورد."),
            new RequiredField(cmbCashBox, "يرجى اختيار الصندوق."));

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip, (numAmount, "المبلغ", LiveTafqeetHelper.ReadMode.Money));

        // الثيم الأخضر آخر كتلة (RULE-N50) — بعد RequiredFieldHelper (RULE-N183) وقبل توصيل التصفية.
        ApplyUiTheme();

        // طيّ/إظهار صندوق التصفية (RULE-N63) — يتبنّى btnToggleFilters المُعلَن في المصمّم (RULE-N145).
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── التنقّل من شاشة أخرى (RULE-N132 — تُفتح الشاشة داخل النافذة لا نمطياً) ──

    /// <summary>
    /// يطلب تحديد سند صرف بالمعرّف عند فتح الشاشة من شاشة أخرى (مثل حركات الصندوق):
    /// إن كانت البيانات محمَّلة يُحدَّد السطر فوراً، وإلا يُحفظ الطلب ويُطبَّق بعد انتهاء التحميل الأول.
    /// التحديد يفعل ما يفعله نقر المستخدم تماماً — تعبئة المحرر وضبط الوضع (عرض فقط — العقد لا يحمل تحديثاً).
    /// المعرّف غير الموجب يُتجاهل (نفس نمط <c>frmCRUDCustomerReceiptsMaster.SelectRecord</c>).
    /// </summary>
    public void SelectRecord(int id)
    {
        if (id <= 0) return;

        _pendingSelectId = id;

        if (_dataLoaded) _ApplyPendingSelectionSafe();
    }

    /// <summary>غلاف <c>async void</c> محمي لحدّ الخطأ الواحد (RULE-N25) لتطبيق التحديد المطلوب بعد اكتمال التحميل.</summary>
    private async void _ApplyPendingSelectionSafe()
    {
        try
        {
            await _ApplyPendingSelectionAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تطبيق التحديد المطلوب في شاشة سندات صرف الموردين");
            clsDialogs.Error("تعذر عرض بيانات السند المحدد. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// يطبّق التحديد المطلوب على البيانات المحمَّلة. السجل غير الموجود لا يُظهر رسالة:
    /// التنقّل لا يُفشل الشاشة، والمستخدم يرى القائمة كما هي.
    /// </summary>
    private async Task _ApplyPendingSelectionAsync()
    {
        if (_pendingSelectId is not int id) return;

        _pendingSelectId = null;

        if (_allPayments.FirstOrDefault(p => p.Id == id) is not { } payment) return;

        _SelectGridRow(id);                         // نفس السطر الذي يحدده نقر المستخدم (RULE-N179)
        await _ApplyPaymentToEditorAsync(payment);  // تعبئة المحرر + ضبط الوضع
    }

    // ── الثيم ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// الثيم الأخضر (RULE-N50…RULE-N54): كل قيمة هنا مُعلَنة حرفياً في <c>*.Designer.cs</c>
    /// بالقيمة نفسها (RULE-N134/RULE-N140) — و<see cref="GreenThemeHelper.Apply(Form)"/> **آخر سطر**.
    /// </summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvMain);
        lblSummary.ForeColor = GreenThemeHelper.TextStrong;   // RULE-N53

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── التحميل ───────────────────────────────────────────────────────────────

    private async void frmCRUDSupplierPaymentsMaster_Load(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _LoadLookupsAsync();
            await _LoadPaymentsAsync();
            _ResetForm();

            _dataLoaded = true;          // من هنا يمكن تحديد سند مطلوب من شاشة أخرى
            await _ApplyPendingSelectionAsync();    // تنقّل من شاشة أخرى (RULE-N132)

            ApplyUiTheme();   // RULE-N50 — آخر خطوة في مسار التحميل
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل شاشة سندات صرف الموردين");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();   // S01-06 — فشل التحميل يترك الشاشة في وضع العرض وحقولها معطّلة
            Cursor = Cursors.Default;
        }
    }

    /// <summary>«تحديث» (F5) — إعادة تحميل كل بيانات الشاشة وإرجاعها لافتراضياتها (RULE-N148).</summary>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            _ClearFilterInputs();          // التصفية تعود للافتراضي
            await _LoadLookupsAsync();     // الصناديق قد تتغيّر من شاشاتها
            await _LoadPaymentsAsync();    // إعادة قراءة السندات (يعيد التصفية والملخّص)
            _ResetForm();                  // تفريغ المحرر + وضع العرض + الحقول معطّلة
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث شاشة سندات صرف الموردين");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تحميل قائمة الصناديق (النشطة فقط) وربطها بالكائنات لا بالنصوص.</summary>
    private async Task _LoadLookupsAsync()
    {
        var cashBoxes = await CashBoxService.GetAllAsync();

        if (cashBoxes.IsSuccess && cashBoxes.Value is not null)
        {
            _cashBoxes = cashBoxes.Value.Where(b => b.IsActive).ToList();
            await _BindCashBoxesAsync();
        }
        else
        {
            clsDialogs.Error(cashBoxes.Error ?? "تعذر تحميل قائمة الصناديق.");
        }
    }

    /// <summary>
    /// ربط الصناديق عبر البيت الواحد <see cref="DefaultSelectionHelper"/> (RULE-N169/N172):
    /// عرض «الاسم (الرقم) — افتراضي» + ربط مربع «افتراضي» (سند جديد ⇒ المربع محدد والقائمة مقفلة
    /// على الصندوق الافتراضي النشط) — لا ربط محلي ولا قائمة مجهولة.
    /// </summary>
    private async Task _BindCashBoxesAsync()
    {
        await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
            _serviceProvider, chkDefaultCashBox, cmbCashBox, _cashBoxes, isNewDocument: true);
    }

    /// <summary>
    /// قراءة السندات من الخدمة. لا تُفرَّغ الذاكرة إلا في فرع النجاح (RULE: لا تفريغ قبل <c>IsSuccess</c>).
    /// </summary>
    private async Task _LoadPaymentsAsync()
    {
        try
        {
            var result = await PaymentService.GetAllAsync();

            if (result.IsSuccess && result.Value is not null)
            {
                _allPayments.Clear();
                _allPayments.AddRange(result.Value);
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل سندات صرف الموردين.");
            }
        }
        finally
        {
            _ApplyFilter();
        }
    }

    // ── خيارات الحالة وطرق الدفع ───────────────────────────────────────────────

    /// <summary>
    /// RULE-N60: خيارات الحالة من البيت الواحد <see cref="DocumentTextHelper.StatusOptions"/> —
    /// والعنصر المحايد «الكل» وحده محلّي لأنه ليس نص حالة.
    /// </summary>
    private void _LoadStatusOptions()
    {
        cbStatus.Items.Clear();
        cbStatus.Items.Add("الكل");

        foreach (var option in DocumentTextHelper.StatusOptions)
            cbStatus.Items.Add(option.Text);

        cbStatus.SelectedIndex = 0;
    }

    /// <summary>
    /// طرق الدفع من البيت الواحد <see cref="DocumentTextHelper.PaymentMethodOptions"/> — تُربط
    /// بقائمة منسدلة (عرض = النص · قيمة = الرقم) بدل تكرار النصوص في الشاشة (RULE-N169…N172).
    /// </summary>
    private void _BindPaymentMethods()
    {
        cmbPaymentMethod.DisplayMember = "Text";
        cmbPaymentMethod.ValueMember = "Value";
        cmbPaymentMethod.DataSource = DocumentTextHelper.PaymentMethodOptions
            .Select(o => new { Value = o.Value, Text = o.Text })
            .ToList();
        cmbPaymentMethod.SelectedIndex = 0;
    }

    /// <summary>قيمة الحالة المختارة (تُقرأ من البيت الواحد لا من ترتيب العنصر) — null = الكل.</summary>
    private byte? _GetStatusFilter()
    {
        int index = cbStatus.SelectedIndex;
        if (index <= 0 || index > DocumentTextHelper.StatusOptions.Count) return null;

        return DocumentTextHelper.StatusOptions[index - 1].Value;
    }

    private static DateTime _StartOfCurrentMonth()
    {
        var today = DateTime.Today;
        return new DateTime(today.Year, today.Month, 1);
    }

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
    }

    // ── التصفية (فورية — بلا زر بحث) ──────────────────────────────────────────

    private void txtFilterValue_TextChanged(object? sender, EventArgs e) => _ApplyFilter();

    /// <summary>RULE-N193 — Enter في حقل التصفية مفتاح إدخال كي يصل KeyDown ولا ينفّذ AcceptButton.</summary>
    private void txtFilterValue_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && e.Modifiers == Keys.None)
            e.IsInputKey = true;
    }

    /// <summary>RULE-N59: Enter يطبّق التصفية فوراً · Esc يمسح كل أدوات التصفية.</summary>
    private void txtFilterValue_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && e.Modifiers == Keys.None)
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

    private void cbStatus_SelectedIndexChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void dtpFrom_ValueChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void dtpTo_ValueChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void chkOnlyCancelled_CheckedChanged(object? sender, EventArgs e) => _ApplyFilter();

    private void btnRangeToday_Click(object? sender, EventArgs e)
    {
        _SetDateRange(DateTime.Today, DateTime.Today);
        _ApplyFilter();
    }

    private void btnRangeMonth_Click(object? sender, EventArgs e)
    {
        _SetDateRange(_StartOfCurrentMonth(), DateTime.Today);
        _ApplyFilter();
    }

    private void btnRange30_Click(object? sender, EventArgs e)
    {
        _SetDateRange(DateTime.Today.AddDays(-29), DateTime.Today);
        _ApplyFilter();
    }

    /// <summary>RULE-N56…N60: تصفية فورية — الحالة + النطاق + الملغاة فقط + البحث النصي.</summary>
    private void _ApplyFilter()
    {
        if (_isInitializing) return;

        IEnumerable<SupplierPaymentDto> query = _allPayments;

        byte? status = _GetStatusFilter();
        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        // نطاق التاريخ شامل اليوم، ويُبدَّل الطرفان بدل إظهار رسالة مع كل تغيير (RULE-N59).
        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;
        if (from > to)
            (from, to) = (to, from);

        var fromDate = DateOnly.FromDateTime(from);
        var toDate = DateOnly.FromDateTime(to);
        query = query.Where(p => p.PaymentDate >= fromDate && p.PaymentDate <= toDate);

        if (chkOnlyCancelled.Checked)
            query = query.Where(p => p.Status == StatusCancelled);

        // G8-01 / L-07 — بحث مباشر متعدد الأعمدة (بلا قائمة اختيار العمود):
        // المورد · رقم السند · البيان · المبلغ معاً.
        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
        {
            query = query.Where(p =>
                (p.SupplierName ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (p.PaymentNo ?? string.Empty).Contains(text, StringComparison.Ordinal)
                || (p.Notes ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || _MatchesAmount(p.Amount, text));
        }

        _filteredPayments = query.ToList();
        _PopulateGrid();
        _UpdateSummary();
        _UpdateClearFiltersState();
    }

    /// <summary>
    /// مطابقة المبلغ داخل البحث المباشر: قراءة النص بقارئ الأرقام الواحد <c>clsFormat.TryParseMoney</c>
    /// (يتكفّل بالفاصل الحيّ والأرقام العربية) — لا طرح فواصل يدوياً ولا <c>decimal.TryParse</c> محلي (RULE-N169).
    /// </summary>
    private static bool _MatchesAmount(decimal amount, string text)
    {
        if (clsFormat.TryParseMoney(text, out decimal parsed))
            return amount == parsed;

        return clsFormat.Money(amount).Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// «مسح التصفية» — يمسح **أدوات التصفية فقط** ويعيد الشبكة لوضعها الافتراضي بلا إعادة تحميل
    /// وبلا لمس المحرر (RULE-N148). «تحديث» هو المسؤول عن إعادة تحميل البيانات.
    /// </summary>
    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearAllFilters();
        txtFilterValue.Focus();
    }

    /// <summary>تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح» و«تحديث».</summary>
    private void _ClearFilterInputs()
    {
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();
            cbStatus.SelectedIndex = 0;
            chkOnlyCancelled.Checked = false;
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
    }

    private void _ClearAllFilters()
    {
        _ClearFilterInputs();
        _ApplyFilter();
    }

    /// <summary>RULE-N43/RULE-N148: زر «مسح التصفية» مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            cbStatus.SelectedIndex > 0
            || chkOnlyCancelled.Checked
            || !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    /// <summary>RULE-N47 + RULE-N59: Esc داخل صندوق التصفية = مسحها، وخارجه = إعادة الشاشة لوضع العرض.</summary>
    private void _GlobalEscape()
    {
        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        _ResetForm();
    }

    // ── الشبكة ────────────────────────────────────────────────────────────────

    private void _PopulateGrid()
    {
        dgvMain.Rows.Clear();

        foreach (var payment in _filteredPayments)
        {
            int rowIndex = dgvMain.Rows.Add(
                payment.Id,
                payment.PaymentNo,
                clsFormat.DateToDayMonthYear(payment.PaymentDate.ToDateTime(TimeOnly.MinValue)),
                payment.SupplierName ?? string.Empty,
                _CashBoxName(payment.CashBoxId),
                clsFormat.Money(payment.Amount),
                DocumentTextHelper.PaymentMethodText(payment.PaymentMethod),
                payment.StatusName ?? DocumentTextHelper.StatusText(payment.Status),
                payment.Notes ?? string.Empty);

            // الربط بالمعرّف لا بترتيب السطر — القراءة من Tag لا من أسماء أعمدة منطقية (RULE-N179).
            dgvMain.Rows[rowIndex].Tag = payment.Id;
        }

        _UpdateEmptyState();
    }

    /// <summary>اسم الصندوق من القائمة المحمَّلة — <c>SupplierPaymentDto</c> لا يحمل اسم الصندوق.</summary>
    private string _CashBoxName(int? cashBoxId)
    {
        if (cashBoxId is not int id) return string.Empty;

        return _cashBoxes.FirstOrDefault(b => b.Id == id)?.Name ?? $"صندوق #{id}";
    }

    /// <summary>RULE-N22: «لا توجد بيانات» يُعلن فوق الشبكة عند فراغ نتيجة التصفية.</summary>
    private void _UpdateEmptyState()
    {
        if (lblEmptyState is null) return;

        bool isEmpty = _filteredPayments.Count == 0;

        lblEmptyState.Visible = isEmpty;
        if (isEmpty) lblEmptyState.BringToFront();
    }

    /// <summary>RULE-N61: شريط الملخص — المعروض/الإجمالي/الملغى.</summary>
    private void _UpdateSummary()
    {
        int shown = _filteredPayments.Count;
        decimal total = _filteredPayments.Where(p => p.Status != StatusCancelled).Sum(p => p.Amount);
        int cancelled = _filteredPayments.Count(p => p.Status == StatusCancelled);

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(_allPayments.Count)}"
            + $" — الإجمالي: {clsFormat.Money(total)}";

        if (cancelled > 0) lblSummary.Text += $" · ملغى: {clsFormat.Number(cancelled)}";
        if (shown == 0) lblSummary.Text += " — لا توجد بيانات مطابقة";
    }

    /// <summary>تحديد سطر السجل بعد التحديث التلقائي — بلا قراءة خلية باسم حقل منطقي (RULE-N179).</summary>
    private void _SelectGridRow(int paymentId)
    {
        foreach (DataGridViewRow row in dgvMain.Rows)
        {
            if (row.Tag is not int rowId || rowId != paymentId) continue;

            row.Selected = true;
            if (GridRowHelper.Cell(row, "colPaymentNo") is { } cell) dgvMain.CurrentCell = cell;
            break;
        }
    }

    private async void dgvMain_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_isSaving) return;
        if (e.RowIndex < 0) return;
        if (dgvMain.Rows[e.RowIndex].Tag is not int paymentId || paymentId <= 0) return;
        if (_allPayments.FirstOrDefault(p => p.Id == paymentId) is not { } payment) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _ApplyPaymentToEditorAsync(payment);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار سند صرف من الشبكة {PaymentId}", paymentId);
            clsDialogs.Error("تعذر عرض بيانات السند المحدد. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    // ── تحميل السجل في المحرر ─────────────────────────────────────────────────

    private async Task _ApplyPaymentToEditorAsync(SupplierPaymentDto payment)
    {
        // لا تبقى علامة تحقق/خطأ من محرر سابق على الحقول المعاد تعبئتها.
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _editId = payment.Id;
        _loadedStatus = payment.Status;
        _loadedStatusName = payment.StatusName ?? DocumentTextHelper.StatusText(payment.Status);

        _SetSelectedInvoice(null);
        DocumentNumberHelper.ShowStored(txtPaymentNo, payment.PaymentNo);
        dtpDate.Value = payment.PaymentDate.ToDateTime(TimeOnly.MinValue);
        _SetSelectedSupplier(payment.SupplierId, payment.SupplierName);
        _SelectCashBox(payment.CashBoxId);
        _SelectPaymentMethod(payment.PaymentMethod);
        // سقف الحقل من المصمّم لا يكفي لمبلغ محفوظ أكبر: نوسّعه قبل الإسناد بدل قصّه بصمت.
        if (numAmount.Maximum < payment.Amount)
            numAmount.Maximum = payment.Amount;
        numAmount.Value = NumericInputHelper.Clamp(numAmount, payment.Amount);
        txtNotes.Text = payment.Notes ?? string.Empty;

        _mode = EntryMode.Editing;   // RULE-N44: اختيار سند = وضع العرض (غير قابل للتعديل)
        _UpdateAmountValue();
        _ApplyModeState();           // تعطيل المحرر قبل انتظار الفاتورة (لا نافذة تفاعل أثناء الانتظار)

        if (payment.PurchaseInvoiceId is not int invoiceId)
            return;

        var invRes = await PurchaseService.GetByIdAsync(invoiceId);

        // سباق النقر السريع بين سطرين: لا تُستكمل التعبئة إن تحوّل المحرر إلى سند آخر.
        if (_editId != payment.Id) return;

        if (invRes.IsSuccess && invRes.Value is not null)
        {
            // عرض فقط: لا نستبدل مبلغ السند المحفوظ بمتبقي الفاتورة (applyAmount: false).
            _SetSelectedInvoice(invRes.Value, applyAmount: false);
        }
        else
        {
            // فاتورة محذوفة/غير متاحة: عرض بديل بلا حجب العرض (لا رسالة خطأ تعطّل الشاشة).
            Log.Warning("تعذر تحميل الفاتورة المرتبطة {InvoiceId} لسند الصرف {PaymentId}: {Error}",
                invoiceId, payment.Id, invRes.Error);
            _selectedInvoice = null;
            txtSelectedInvoice.Text = $"فاتورة #{invoiceId}";
            lblInvoiceDetails.Text = "—";
        }
    }

    /// <summary>
    /// يعرض الفاتورة المختارة في الحقل المقروء <c>txtSelectedInvoice</c> + سطر التفاصيل
    /// <c>lblInvoiceDetails</c>، وعند الاختيار الجديد يملأ المبلغ تلقائياً بمتبقي الفاتورة
    /// (<paramref name="applyAmount"/> = false للعرض فقط — لا يمسّ مبلغ سند محفوظ).
    /// </summary>
    private void _SetSelectedInvoice(PurchaseInvoiceDto? invoice, bool applyAmount = true)
    {
        _selectedInvoice = invoice;

        if (invoice is null)
        {
            txtSelectedInvoice.Clear();
            lblInvoiceDetails.Text = "—";
            return;
        }

        txtSelectedInvoice.Text = $"فاتورة رقم {invoice.InvoiceNo} — {invoice.SupplierName}";
        lblInvoiceDetails.Text =
            $"التاريخ: {clsFormat.DateToShort(invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue))}"
            + $" · الإجمالي: {clsFormat.Money(invoice.TotalAmount)}"
            + $" · المدفوع: {clsFormat.Money(invoice.PaidAmount)}"
            + $" · المتبقي: {clsFormat.Money(invoice.RemainingAmount)}"
            + $" · الحالة: {DocumentTextHelper.StatusText(invoice.Status)}";

        if (!applyAmount)
            return;

        // ملء المبلغ بمتبقي الفاتورة (مع توسيع السقف إن لزم بدل قصّه بصمت).
        if (numAmount.Maximum < invoice.RemainingAmount)
            numAmount.Maximum = invoice.RemainingAmount;
        numAmount.Value = NumericInputHelper.Clamp(numAmount, invoice.RemainingAmount);
        _UpdateAmountValue();
        errorProvider.SetError(numAmount, string.Empty);
    }

    /// <summary>
    /// يعرض المورد المختار في الحقل المقروء <c>txtSelectedSupplier</c> (اسم) ورقمه في <c>txtSupplierId</c> (معرّف قاعدة البيانات).
    /// المعرّف غير الموجب أو التبديل إلى مورد آخر يفرّغ الفاتورة المرتبطة — لا يبقى ربط مورد سابق.
    /// </summary>
    private void _SetSelectedSupplier(int id, string? name)
    {
        if (id > 0)
        {
            if (id != _selectedSupplierId)
                _SetSelectedInvoice(null);

            _selectedSupplierId = id;
            _selectedSupplierName = string.IsNullOrWhiteSpace(name) ? $"مورد #{id}" : name.Trim();
        }
        else
        {
            _selectedSupplierId = 0;
            _selectedSupplierName = string.Empty;
            _SetSelectedInvoice(null);
        }

        txtSelectedSupplier.Text = _selectedSupplierName;
        txtSupplierId.Text = _selectedSupplierId > 0 ? _selectedSupplierId.ToString() : string.Empty;
    }

    private void _SelectCashBox(int? cashBoxId)
    {
        // سند محفوظ: تحرير قفل «افتراضي» أولاً (المربع غير محدد والقائمة مفعّلة) ثم تُعيَّن قيمة السند.
        chkDefaultCashBox.Checked = false;

        if (cashBoxId is not int id)
        {
            cmbCashBox.SelectedIndex = -1;
            return;
        }

        cmbCashBox.SelectedValue = id;

        if (cmbCashBox.SelectedValue is not int selected || selected != id)
            cmbCashBox.SelectedIndex = -1;
    }

    private void _SelectPaymentMethod(byte paymentMethod)
    {
        cmbPaymentMethod.SelectedValue = paymentMethod;

        if (cmbPaymentMethod.SelectedIndex < 0 && cmbPaymentMethod.Items.Count > 0)
            cmbPaymentMethod.SelectedIndex = 0;
    }

    private byte _GetSelectedPaymentMethod()
    {
        switch (cmbPaymentMethod.SelectedValue)
        {
            case byte b when b > 0:
                return b;
            case short s when s > 0 && s <= byte.MaxValue:
                return (byte)s;
            case int i when i > 0 && i <= byte.MaxValue:
                return (byte)i;
            case long l when l > 0 && l <= byte.MaxValue:
                return (byte)l;
            default:
                return (byte)1;
        }
    }

    /// <summary>إجمالي السند بصيغة <c>N2</c> (RULE-001) — القراءة عبر <c>clsFormat</c> لا تنسيق محلي.</summary>
    private void _UpdateAmountValue() => lblAmountValue.Text = clsFormat.Money(numAmount.Value);

    private void numAmount_ValueChanged(object? sender, EventArgs e) => _UpdateAmountValue();

    // ── آلة الحالة (RULE-N150) ────────────────────────────────────────────────

    /// <summary>
    /// آلة الحالة المركزية: تفعيل/تعطيل حقول المحرر، وحالة كل زر، ونص شريط الوضع،
    /// و<see cref="Form.AcceptButton"/>. تُستدعى بعد **كل** انتقال: تحميل · جديد · اختيار سند ·
    /// حفظ · إلغاء · تحديث · Esc — ولا يُضبط <c>Enabled</c> متفرقاً في المعالجات.
    /// </summary>
    private void _ApplyModeState()
    {
        bool editingSession = _mode != EntryMode.Browsing;
        bool editable = _mode == EntryMode.Adding;

        if (!editingSession) RequiredFieldHelper.Clear(this);   // وضع العرض: لا علامات على حقول معطّلة

        _SetEditorEnabled(editable);

        // D-08 — رقم السند قابل للتعديل في «جديد/إضافة» فقط؛ السند المحفوظ للقراءة فقط.
        DocumentNumberHelper.SetEditable(txtPaymentNo, _mode == EntryMode.Adding);

        btnNew.Enabled = true;
        btnRefresh.Enabled = true;
        btnClose.Enabled = true;
        btnSave.Enabled = editable;
        // G8 (قرار المالك 2026-12-27): إلغاء المستند للمسودة فقط — المرحّل يُعكس بمستند عكس والملغى لا يُلغى ثانية
        btnCancelDocument.Enabled = _editId is not null && _loadedStatus == StatusDraft;
        btnNew.TabStop = !editable;   // في وضع الإضافة: التالي بعد آخر حقل هو الزر الأساسي «حفظ»

        btnSave.Text = _mode == EntryMode.Adding ? "💾 إضافة" : "💾 حفظ";

        _UpdateModeHeader();                     // RULE-N44
        AcceptButton = _PrimaryActionButton();   // RULE-N147
    }

    /// <summary>
    /// الزر الأساسي للوضع الحالي (RULE-N147): عرض ⇒ «جديد» · إضافة ⇒ «حفظ» ·
    /// عرض سند محفوظ ⇒ <c>null</c> (لا حفظ على سند غير قابل للتعديل).
    /// </summary>
    private Button? _PrimaryActionButton() => _mode switch
    {
        EntryMode.Adding => btnSave,
        EntryMode.Editing => null,
        _ => btnNew
    };

    /// <summary>حقول المحرر التي تُعطَّل في وضع العرض وتُفعَّل في وضع الإضافة.</summary>
    private Control[] _EditorInputs() => new Control[]
    {
        dtpDate, txtSelectedSupplier, btnPickSupplier, cmbPaymentMethod, numAmount, txtNotes
    };

    private void _SetEditorEnabled(bool enabled)
    {
        txtPaymentNo.Enabled = enabled;

        foreach (var input in _EditorInputs())
            input.Enabled = enabled;

        // RULE-N169 — حالة مربع «افتراضي» وقائمة الصندوق معاً عبر البيت الواحد DefaultSelectionHelper
        // (المربع محدد ⇒ القائمة معطّلة دائماً، وغير محدد ⇒ تتبع تفعيل المحرر).
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultCashBox, cmbCashBox, enabled);

        // الفاتورة المرتبطة: «اختيار فاتورة» في وضع الإضافة وبعد اختيار المورد فقط،
        // و«تفريغ الربط» في وضع الإضافة وبعد وجود فاتورة مرتبطة فقط.
        btnPickInvoice.Enabled = enabled && _selectedSupplierId > 0;
        btnClearInvoice.Enabled = enabled && _selectedInvoice is not null;
    }

    /// <summary>شريط الوضع (RULE-N44): وضع العرض · سند جديد · عرض سند رقم … (غير قابل للتعديل).</summary>
    private void _UpdateModeHeader()
    {
        lblMode.Text = _mode switch
        {
            EntryMode.Adding => $"{FormTitle} — سند صرف جديد",
            EntryMode.Editing
                => $"{FormTitle} — عرض سند صرف رقم: {txtPaymentNo.Text} — {_loadedStatusName} (غير قابل للتعديل)",
            _ => $"{FormTitle} — وضع العرض"
        };
    }

    // ── إعادة الضبط / سند جديد ────────────────────────────────────────────────

    /// <summary>إعادة الشاشة إلى وضع العرض الافتراضي: تفريغ المحرر + تعطيل الحقول (RULE-N149).</summary>
    private void _ResetForm()
    {
        numAmount.Maximum = _defaultAmountMaximum;   // يُستعاد السقف الأصلي قبل تصفير القيم

        _editId = null;
        _mode = EntryMode.Browsing;
        _loadedStatus = StatusDraft;
        _loadedStatusName = string.Empty;

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        txtPaymentNo.Clear();
        DocumentNumberHelper.SetEditable(txtPaymentNo, false);
        dtpDate.Value = DateTime.Today;
        numAmount.Value = 0m;
        txtNotes.Clear();
        _SelectPaymentMethod(1);

        _SetSelectedInvoice(null);
        _SetSelectedSupplier(0, null);

        // سند جديد/إعادة ضبط: حالة «جديد» من آخر ربط عبر البيت الواحد (المربع محدد والقائمة مقفلة
        // على الصندوق الافتراضي النشط إن وُجد — RULE-N169) بدل التصفير اليدوي.
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);

        _UpdateAmountValue();
        dgvMain.ClearSelection();

        _ApplyModeState();   // الحقول معطّلة + «جديد» فقط + شريط الوضع = وضع العرض
        btnNew.Focus();
    }

    /// <summary>بدء سند جديد (زر «جديد» / F2): تفريغ ثم تفعيل الحقول (RULE-N149).</summary>
    private void _StartNewEntry()
    {
        if (_isSaving) return;

        _ResetForm();

        _mode = EntryMode.Adding;
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox, fieldsEnabled: true);
        _ApplyModeState();

        // D-08 — سند جديد: يُعرض الرقم التالي بلا استهلاك (PeekNext) في حقل قابل للتعديل.
        txtPaymentNo.Clear();
        _ = DocumentNumberHelper.LoadNextAsync(txtPaymentNo, DocumentSequenceService, DocumentSequenceKeys.SupplierPayment);

        btnPickSupplier.Focus();
    }

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntry();

    /// <summary>
    /// «اختيار مورد» — يفتح منتقي الموردين <see cref="frmSupplierSelection"/> المحلول من الحاوية
    /// (RULE-N02) بالبحث. الإلغاء يترك الاختيار الحالي كما هو، والاختيار يعرض اسم المورد في
    /// الحقل المقروء ويرفع علامة «مطلوب» عنه ويُفعّل زر «اختيار فاتورة». متاح في وضع الإضافة فقط.
    /// </summary>
    private void btnPickSupplier_Click(object? sender, EventArgs e)
    {
        if (_mode != EntryMode.Adding) return;

        try
        {
            using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();

            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedSupplier is not SupplierDto supplier)
                return;

            _SetSelectedSupplier(supplier.Id, supplier.Name);
            _ApplyModeState();   // أهلية «اختيار فاتورة» تتغيّر باختيار المورد (RULE-N150)

            // انتقال مباشر إلى الخطوة التالية: اختيار الفاتورة (Enter/Space يفتح المنتقي).
            btnPickInvoice.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح قائمة الموردين في شاشة سندات صرف الموردين");
            clsDialogs.Error("تعذر فتح قائمة الموردين. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// «اختيار فاتورة» — يفتح منتقي فواتير الشراء في وضع «سداد المورد» (فواتير المورد المحدد،
    /// الاختيار لفاتورة مُرحّلة عليها متبقٍّ فقط — القواعد في المنتقي نفسه). متاح في وضع الإضافة
    /// وبعد اختيار المورد، ويملأ المبلغ بمتبقي الفاتورة عبر <see cref="_SetSelectedInvoice"/>.
    /// </summary>
    private void btnPickInvoice_Click(object? sender, EventArgs e)
    {
        if (_mode != EntryMode.Adding) return;

        if (_selectedSupplierId <= 0)
        {
            clsDialogs.Warning("يرجى اختيار المورد أولاً.");
            btnPickSupplier.Focus();
            return;
        }

        Cursor = Cursors.WaitCursor;
        try
        {
            using var dialog = _serviceProvider.GetRequiredService<frmPurchaseInvoiceSelection>();
            dialog.ConfigureForSupplierPayment(_selectedSupplierId, _selectedSupplierName);

            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedInvoice is not { } invoice)
                return;

            _SetSelectedInvoice(invoice);
            _ApplyModeState();   // «تفريغ الربط» يتاح بعد وجود فاتورة مرتبطة

            // انتقال مباشر إلى المبلغ وتحديد قيمته بالكامل: الكتابة تستبدلها أو Enter يكمل.
            numAmount.Focus();
            numAmount.Select(0, numAmount.Text.Length);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح قائمة اختيار فاتورة الشراء في شاشة سندات صرف الموردين");
            clsDialogs.Error("تعذر فتح قائمة فواتير الشراء. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>«تفريغ الربط» — يفكّ ارتباط الفاتورة ويترك المبلغ كما هو (وضع الإضافة فقط).</summary>
    private void btnClearInvoice_Click(object? sender, EventArgs e)
    {
        if (_mode != EntryMode.Adding) return;

        _SetSelectedInvoice(null);
        _ApplyModeState();

        if (btnPickInvoice.Enabled)
            btnPickInvoice.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();

    // ── الحفظ (إضافة فقط — الإنشاء يُرحّل السند فوراً R-1) ─────────────────────

    /// <summary>
    /// حفظ سند جديد: <c>CreateAsync</c> (يُنشئ السند مرحّلاً — R-1). قواعد المال والتحقق:
    /// الحقول المطلوبة في البيت الواحد <see cref="RequiredFieldHelper"/>، وقاعدة «المبلغ &gt; صفر»
    /// ورقم السند في مكانها هنا (ليست حكم «مطلوب» — RULE-N172).
    /// </summary>
    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_mode != EntryMode.Adding || _isSaving) return;

        if (!_ValidateEditor()) return;

        if (_TryGetSelectedId(cmbCashBox) is not int cashBoxId) return;   // الرسالة ظهرت من RequiredFieldHelper
        if (_selectedSupplierId <= 0) return;

        if (!DocumentNumberHelper.TryGetNumber(txtPaymentNo, out int paymentNo, out string numberError))
        {
            errorProvider.SetError(txtPaymentNo, numberError);
            clsInputFeedback.ShowRejectTooltip(txtPaymentNo, numberError, liveTip);
            clsDialogs.Warning(numberError);
            txtPaymentNo.Focus();
            return;
        }

        errorProvider.SetError(txtPaymentNo, string.Empty);

        int? invoiceId = _selectedInvoice?.Id;
        byte paymentMethod = _GetSelectedPaymentMethod();
        decimal amount = numAmount.Value;
        string? notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

        // تأكيد المالك قبل الحفظ/الترحيل — لا تتغيّر أي حالة قبل الموافقة (RULE-N169: البيت الواحد clsDialogs).
        string confirmMessage = _selectedInvoice is null
            ? $"هل أنت متأكد من حفظ وترحيل سند صرف بمبلغ {clsFormat.Money(amount)} للمورد «{_selectedSupplierName}»؟"
            : $"هل أنت متأكد من حفظ وترحيل سند صرف بمبلغ {clsFormat.Money(amount)} للمورد «{_selectedSupplierName}» مرتبط بفاتورة الشراء رقم {_selectedInvoice.InvoiceNo}؟";

        if (!clsDialogs.Confirm(confirmMessage, "تأكيد حفظ سند الصرف"))
            return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        btnSave.Enabled = false;

        try
        {
            var request = new CreateSupplierPaymentRequest(
                _selectedSupplierId,
                amount,
                (SalesSystem.DTO.Enums.PaymentMethod)paymentMethod,
                dtpDate.Value,
                invoiceId,
                cashBoxId,
                notes,
                paymentNo);

            var created = await PaymentService.CreateAsync(request);

            if (created.IsSuccess && created.Value is not null)
            {
                clsDialogs.Success("تم حفظ وترحيل سند الصرف بنجاح.");
                EventBus.Publish(new SupplierPaymentChangedMessage(created.Value.Id));
                await _ReloadAndSelectAsync(created.Value.Id);
            }
            else
            {
                clsDialogs.Error(created.Error ?? "تعذر حفظ سند الصرف.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ سند صرف الموردين");
            clsDialogs.Error("تعذر حفظ سند الصرف. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// تحقق المحرر: (1) الحقول المطلوبة من البيت الواحد، (2) قاعدة المال «المبلغ &gt; صفر»,
    /// (3) صلاحية الفاتورة المرتبطة وسقف المبلغ. رقم السند يُفحص مرة واحدة في <c>btnSave_Click</c> (S01-04).
    /// </summary>
    private bool _ValidateEditor()
    {
        bool isValid = RequiredFieldHelper.Validate(this);

        if (!isValid && RequiredFieldHelper.FirstMissing(this) is { } firstMissing)
            firstMissing.Focus();

        // قاعدة المال (RULE-001) — ليست حكم «مطلوب»، فلا تُعلَن في RequiredFieldHelper (RULE-N172).
        if (numAmount.Value <= 0m)
        {
            errorProvider.SetError(numAmount, "المبلغ يجب أن يكون أكبر من صفر.");
            clsInputFeedback.ShowRejectTooltip(numAmount, "المبلغ يجب أن يكون أكبر من صفر.", liveTip);

            if (isValid) numAmount.Focus();
            isValid = false;
        }
        else
        {
            errorProvider.SetError(numAmount, string.Empty);
        }

        // الفاتورة المرتبطة: حارس دفاعي (المورد/الترحيل) + سقف المبلغ = متبقي الفاتورة.
        if (_selectedInvoice is not null)
        {
            if (_selectedInvoice.SupplierId != _selectedSupplierId || _selectedInvoice.Status != StatusPosted)
            {
                clsDialogs.Warning("الفاتورة المرتبطة لا تصلح لهذا المورد أو غير مُرحّلة. يرجى إعادة اختيار الفاتورة.");
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
            }
            else if (numAmount.Value > _selectedInvoice.RemainingAmount)
            {
                string remainingError =
                    $"المبلغ أكبر من المتبقي في الفاتورة ({clsFormat.Money(_selectedInvoice.RemainingAmount)}).";
                errorProvider.SetError(numAmount, remainingError);
                clsInputFeedback.ShowRejectTooltip(numAmount, remainingError, liveTip);

                if (isValid) numAmount.Focus();
                isValid = false;
            }
        }

        return isValid;
    }

    // ── إلغاء المستند ──────────────────────────────────────────────────────────

    /// <summary>إلغاء السند عبر العقد — بديل الحذف (العقد لا يحمل <c>DeleteAsync</c> — RULE-004).</summary>
    private async void btnCancelDocument_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار سند من القائمة أولاً.");
            return;
        }

        if (_loadedStatus == StatusCancelled)
        {
            clsDialogs.Warning("السند ملغي بالفعل.");
            return;
        }

        // G8 (قرار المالك 2026-12-27): المرحّل ممنوع إلغاؤه — حارس الشاشة قبل نداء الخدمة (نفس نص الخدمة)
        if (_loadedStatus == StatusPosted)
        {
            clsDialogs.Warning("لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس");
            return;
        }

        if (!clsDialogs.Confirm($"هل أنت متأكد من إلغاء سند الصرف رقم {txtPaymentNo.Text}؟"))
            return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        btnCancelDocument.Enabled = false;

        try
        {
            var result = await PaymentService.CancelAsync(id);

            if (result.IsSuccess)
            {
                clsDialogs.Success("تم إلغاء سند الصرف بنجاح.");
                EventBus.Publish(new SupplierPaymentChangedMessage(id));
                await _ReloadAndSelectAsync(id);
            }
            else
            {
                clsDialogs.Error($"لم يتم إلغاء سند الصرف.\n{result.Error}");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إلغاء سند الصرف {PaymentId}", id);
            clsDialogs.Error("تعذر إلغاء سند الصرف. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تحديث تلقائي بعد أي كتابة ناجحة: إعادة قراءة الشبكة + إعادة تعبئة المحرر + تحديد السطر.</summary>
    private async Task _ReloadAndSelectAsync(int paymentId)
    {
        await _LoadPaymentsAsync();

        if (_filteredPayments.FirstOrDefault(p => p.Id == paymentId) is not { } payment)
        {
            // السند لم يعد ضمن النتائج (مثلاً أُخفي بفلتر التصفية) — لا تبقى حالة محرر/زر إلغاء قديمة.
            _ResetForm();
            return;
        }

        await _ApplyPaymentToEditorAsync(payment);
        _SelectGridRow(paymentId);
        _ApplyModeState();
    }

    // ── قائمة السياق (RULE-N23) ───────────────────────────────────────────────

    private void cmsCancelDocument_Click(object? sender, EventArgs e)
    {
        if (btnCancelDocument.Enabled) btnCancelDocument.PerformClick();
    }

    private void cmsRefresh_Click(object? sender, EventArgs e) => btnRefresh.PerformClick();

    /// <summary>القائمة لا تُعرض بلا سطر محدد، وعناصرها تُزامَن مع أزرار الشاشة (RULE-N43).</summary>
    private void cmsRows_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        var row = dgvMain.CurrentRow;

        if (row is null || dgvMain.SelectedRows.Count == 0)
        {
            e.Cancel = true;
            return;
        }

        cmsCancelDocument.Enabled = btnCancelDocument.Enabled;
        cmsRefresh.Enabled = btnRefresh.Enabled;
    }

    // ── أدوات ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// معرّف العنصر المختار في قائمة منسدلة (بلا تحويل صريح قد يرمي على معرّف <c>short</c>).
    /// </summary>
    private static int? _TryGetSelectedId(ComboBox combo) => combo.SelectedValue switch
    {
        int id => id > 0 ? id : null,
        short shortId => shortId > 0 ? shortId : null,
        byte byteId => byteId > 0 ? byteId : null,
        long longId when longId > 0 && longId <= int.MaxValue => (int)longId,
        _ => null
    };
}
