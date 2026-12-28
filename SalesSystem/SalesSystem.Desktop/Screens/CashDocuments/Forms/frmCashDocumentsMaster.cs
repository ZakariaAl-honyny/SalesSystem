using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Screens.CashDocuments.Controls;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;
using InvoiceStatus = SalesSystem.Common.Enums.InvoiceStatus;

namespace SalesSystem.Desktop.Screens.CashDocuments.Forms;

/// <summary>
/// الشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-084</c> · Stage A محاكاة):
/// النموذج النهائي المعتمد (2026-12-28): شاشة واحدة بخمس تركيبات فعّالة + تركيبة معطّلة، تُختار من
/// مجموعتَي <c>radio</c> مستقلتين — الطرف (عميل | مورد | صندوق) والعملية (قبض | صرف) — كل زوج
/// داخل <c>Panel</c> مستقل فلا تندمج المجموعتان:
/// <list type="bullet">
/// <item><b>T1</b> عميل + قبض = سند قبض عميل (<c>ctrlCustomerReceiptEditor</c>).</item>
/// <item><b>T2</b> مورد + صرف = سند صرف مورد (<c>ctrlSupplierPaymentEditor</c> — يُرحَّل فور الحفظ، بلا زر ترحيل).</item>
/// <item><b>T3</b> عميل + صرف = عكس سند قبض (<c>ctrlReversalEditor</c> — Stage A).</item>
/// <item><b>T4</b> مورد + قبض = عكس سند صرف (<c>ctrlReversalEditor</c> — Stage A).</item>
/// <item><b>T5</b> صندوق + صرف = مصروف (<c>ctrlExpenseEditor</c> — الصندوق هو الطرف ولا طريقة دفع).</item>
/// <item><b>T6</b> صندوق + قبض = معطَّل مؤقتاً: يُحوَّل تلقائياً إلى «صرف» وتُعطَّل «قبض» + رسالة ظاهرة.</item>
/// </list>
/// <para>
/// <b>الشل غلاف خفيف (<c>TASK-089</c> المرحلة 3):</b> <c>pnlFields</c> حاوية تُضاف إليها عناصر المحرّرات
/// الأربعة وقت التشغيل (ملك الشل: الاختيار + الشبكة + التصفية + دورة الحفظ/الترحيل/الإلغاء والوضع).
/// </para>
/// <para>
/// <b>الافتراضي عند الفتح:</b> T1 (عميل + قبض) — والشبكة تعرض مستندات التركيبة المختارة فقط
/// (معتمد س-2) مرشّحةً بالطرف المختار.
/// </para>
/// <para>
/// <b>آلة الحالة (<c>RULE-N150</c>):</b> <see cref="EntryMode"/> + <c>_ApplyModeState()</c> مركزية
/// تُستدعى بعد كل انتقال، و<see cref="CashDocumentKind"/> + <c>_ApplyKindLayout()</c> لعناصر التركيبة.
/// </para>
/// <para>
/// <b>حدّ الأخطاء واحد (<c>RULE-N205</c>):</b> <c>try/catch</c> في معالجات <c>async void</c> فقط
/// (استثناءها يُسقط التطبيق — <c>RULE-N25</c>)، ورسائل <c>Result</c> تُعرض عربية في مكانها.
/// </para>
/// </summary>
public partial class frmCashDocumentsMaster : Form
{
    private readonly IServiceProvider _serviceProvider = null!;

    // TASK-089 (Pilot T5) — عنصر محرّر المصروف (Ctrl) يُحلّ من DI — RULE-N02/N03/N67.
    private readonly ctrlExpenseEditor? _expenseEditor;

    // TASK-089 (المرحلة 2-أ — T1) — عنصر محرّر سند قبض العميل (Ctrl) يُحلّ من DI — RULE-N02/N03/N67.
    private readonly ctrlCustomerReceiptEditor? _customerReceiptEditor;

    // TASK-089 (المرحلة 2-ب — T2) — عنصر محرّر سند صرف المورد (Ctrl) يُحلّ من DI — RULE-N02/N03/N67.
    private readonly ctrlSupplierPaymentEditor? _supplierPaymentEditor;

    // TASK-089 (المرحلة 2-ج — T3/T4) — عنصـرا محرّر عكس السند (نسختان من DI: T3 عميل+صرف · T4 مورد+قبض).
    private readonly ctrlReversalEditor? _customerReversalEditor;
    private readonly ctrlReversalEditor? _supplierReversalEditor;

    // ── الخدمات عبر خصائص مطبوعة النوع (RULE-N03/RULE-N04) ────────────────────
    private ICashDocumentsDesktopService CashDocumentsService => _serviceProvider.GetRequiredService<ICashDocumentsDesktopService>();
    private ICashBoxReportDesktopService CashBoxReportService => _serviceProvider.GetRequiredService<ICashBoxReportDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    // ── الحالة ────────────────────────────────────────────────────────────────
    /// <summary>التركيبة الحالية (T1…T5) — الافتراضي T1 (عميل + قبض) معتمد س-4.</summary>
    private CashDocumentKind _kind = CashDocumentKind.CustomerReceipt;

    /// <summary>كل مستندات التركيبة الحالية كما وردت من الخدمة (مصدر التصفية والملخّص).</summary>
    private readonly List<CashDocumentDto> _allDocuments = new();

    /// <summary>نتيجة التصفية الحالية — ما تعرضه الشبكة.</summary>
    private List<CashDocumentDto> _filteredDocuments = new();

    /// <summary>null = لا مستند محمَّل في المحرر.</summary>
    private int? _editId;

    /// <summary>حالة المستند المحمَّل — أساس حظر التعديل/الإلغاء لغير المسودة.</summary>
    private byte _loadedStatus = StatusDraft;
    private string _loadedStatusName = string.Empty;

    /// <summary>كتم معالجة مجموعة «نوع الربط» أثناء المزامنة البرمجية (الافتراضي «ربط بفاتورة»).</summary>
    private bool _suppressLinkMode;

    /// <summary>تعليق التصفية الفورية أثناء التهيئة وإعادة الضبط البرمجية (RULE-N59).</summary>
    private bool _isInitializing = true;

    /// <summary>حارس انشغال واحد — يمنع التداخل أثناء أي انتظار.</summary>
    private bool _isSaving;

    /// <summary>كتم معالجة الـradio أثناء المزامنة البرمجية للتركيبة.</summary>
    private bool _suppressKindChange;

    /// <summary>هل انتهى التحميل الأول للبيانات؟</summary>
    private bool _dataLoaded;

    /// <summary>معرّف المستند المطلوب تحديده بعد الفتح من شاشة أخرى (مثل حركات الصندوق) — يُطبَّق بعد التحميل.</summary>
    private int? _pendingSelectId;

    /// <summary>المدى الافتراضي وقت الإنشاء — يعيده «مسح التصفية» و«تحديث» (RULE-N148).</summary>
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    private EntryMode _mode = EntryMode.Browsing;

    private const byte StatusDraft = (byte)InvoiceStatus.Draft;
    private const byte StatusPosted = (byte)InvoiceStatus.Posted;
    private const byte StatusCancelled = (byte)InvoiceStatus.Cancelled;

    private const string CashBoxReceiptUnavailableMessage = "إيراد نقدي للصندوق — غير متاح حالياً";

    /// <summary>أوضاع الشاشة — آلة الحالة الواحدة (RULE-N150).</summary>
    private enum EntryMode
    {
        /// <summary>وضع العرض: كل الحقول معطّلة، والمتاح «جديد» فقط (RULE-N149).</summary>
        Browsing,

        /// <summary>إضافة مستند جديد: الحقول مفعّلة والحفظ متاح.</summary>
        Adding,

        /// <summary>مستند محمَّل من الشبكة: تعديل إن كان مسودة (لغير T2)، وعرض فقط للمُرحَّل/الملغي.</summary>
        Editing
    }

    private bool IsCustomerParty => _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.CustomerReceiptReversal;
    private bool IsCustomerReceipt => _kind == CashDocumentKind.CustomerReceipt;
    private bool IsReversal => _kind is CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal;
    private bool IsSupplierPayment => _kind == CashDocumentKind.SupplierPayment;
    private bool IsExpense => _kind == CashDocumentKind.Expense;

    /// <summary>T3/T4 — عنصر عكس السند المفعّل حسب التركيبة (RULE-N169…N172).</summary>
    private ctrlReversalEditor? ActiveReversalEditor => _kind switch
    {
        CashDocumentKind.CustomerReceiptReversal => _customerReversalEditor,
        CashDocumentKind.SupplierPaymentReversal => _supplierReversalEditor,
        _ => null
    };

    /// <summary>T5 — قفل العرض للمصروف المحمَّل يأتي من عنصر المصروف عبر العقد (RULE-N169…N172).</summary>
    private bool IsExpenseEditLocked => IsExpense && _expenseEditor is not null && _expenseEditor.IsEditLocked;

    /// <summary>رقم المصروف الظاهر لرسائل T5 — من عنصر المصروف عبر العقد.</summary>
    private string ExpenseNumberText => _expenseEditor?.DocumentNumberText ?? string.Empty;

    /// <summary>رقم السند الظاهر لرسائل T1–T4 — من عنصر سند القبض لـT1 ومن عنصر سند الصرف لـT2 ومن عنصر العكس لـT3/T4.</summary>
    private string DocumentNumberText => IsCustomerReceipt && _customerReceiptEditor is not null
        ? _customerReceiptEditor.DocumentNumberText
        : IsSupplierPayment && _supplierPaymentEditor is not null
            ? _supplierPaymentEditor.DocumentNumberText
            : IsReversal && ActiveReversalEditor is not null
                ? ActiveReversalEditor.DocumentNumberText
                : string.Empty;

    /// <summary>المبلغ الفعّال لرسائل T1/T3/T4 — من عنصر سند القبض أو عنصر عكس السند عبر العقد.</summary>
    private decimal ActiveAmountValue => IsCustomerReceipt && _customerReceiptEditor is not null
        ? _customerReceiptEditor.Amount
        : IsReversal && ActiveReversalEditor is not null
            ? ActiveReversalEditor.Amount
            : 0m;

    /// <summary>التركيبتان اللتان تُعرض فيهما مجموعة «نوع الربط»: T1 (عميل+قبض) وT2 (مورد+صرف) — R-14-2.</summary>
    private bool IsLinkKind => _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.SupplierPayment;

    /// <summary>منشئ التصميم — لمصمّم Visual Studio فقط (بلا خدمات DI).</summary>
    private frmCashDocumentsMaster()
    {
        InitializeComponent();
        _kind = CashDocumentKind.CustomerReceipt;
    }

    public frmCashDocumentsMaster(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;

        // TASK-089 (Pilot T5) — عنصر المصروف يُحلّ من DI ويُوصَل بالخدمات؛ إضافته إلى pnlFields
        // بعد توصيل لوحة مفاتيح الشل حتى يبقى كل عنصر بنطاقه الخاص (RULE-N191) ولا يتكرر التوصيل.
        _expenseEditor = _serviceProvider.GetRequiredService<ctrlExpenseEditor>();
        _expenseEditor.Attach(_serviceProvider);

        // TASK-089 (المرحلة 2-أ — T1) — عنصر سند قبض العميل يُحلّ من DI ويُوصَل بالخدمات؛ تغيّر الطرف
        // يُعيد ترشيح الشبكة بالطرف المختار (معتمد س-2) — الشبكة ملك الشل.
        _customerReceiptEditor = _serviceProvider.GetRequiredService<ctrlCustomerReceiptEditor>();
        _customerReceiptEditor.Attach(_serviceProvider);
        _customerReceiptEditor.PartyChanged += (_, _) => { if (IsCustomerReceipt) _ApplyFilter(); };

        // TASK-089 (المرحلة 2-ب — T2) — عنصر سند صرف المورد يُحلّ من DI ويُوصَل بالخدمات؛ تغيّر الطرف
        // يُعيد ترشيح الشبكة بالطرف المختار (معتمد س-2) — الشبكة ملك الشل.
        _supplierPaymentEditor = _serviceProvider.GetRequiredService<ctrlSupplierPaymentEditor>();
        _supplierPaymentEditor.Attach(_serviceProvider);
        _supplierPaymentEditor.PartyChanged += (_, _) => { if (IsSupplierPayment) _ApplyFilter(); };

        // TASK-089 (المرحلة 2-ج — T3/T4) — عنصرا عكس السند (نسختان من نفس النوع) يُحلّان من DI ويُهيّأ الاتجاه
        // قبل الوصل ثم يُوصَلان بالخدمات؛ تغيّر الطرف يُعيد ترشيح الشبكة بالطرف المختار (معتمد س-2).
        _customerReversalEditor = _serviceProvider.GetRequiredService<ctrlReversalEditor>();
        _customerReversalEditor.Configure(CashDocumentKind.CustomerReceiptReversal);
        _customerReversalEditor.Attach(_serviceProvider);
        _customerReversalEditor.PartyChanged += (_, _) => { if (_kind == CashDocumentKind.CustomerReceiptReversal) _ApplyFilter(); };

        _supplierReversalEditor = _serviceProvider.GetRequiredService<ctrlReversalEditor>();
        _supplierReversalEditor.Configure(CashDocumentKind.SupplierPaymentReversal);
        _supplierReversalEditor.Attach(_serviceProvider);
        _supplierReversalEditor.PartyChanged += (_, _) => { if (_kind == CashDocumentKind.SupplierPaymentReversal) _ApplyFilter(); };

        // تصفية افتراضية = هذا الشهر حتى اليوم (RULE-N59) — تُبنى قبل توصيل معالجات القيم.
        _defaultFrom = _StartOfCurrentMonth();
        _defaultTo = DateTime.Today;
        _LoadStatusOptions();
        _SetDateRange(_defaultFrom, _defaultTo);
        _isInitializing = false;

        // عناصر التركيبة الافتراضية (T1 — عميل + قبض) قبل أول تطبيق لحالة الوضع.
        _ApplyKindLayout();
        _ApplyModeState();

        // حقل التصفية خارج نطاق WireEnterAsTab(pnlFields, …): Enter يطبّق التصفية وEsc يمسحها (RULE-N59/N193).
        txtFilterValue.PreviewKeyDown += txtFilterValue_PreviewKeyDown;
        txtFilterValue.KeyDown += txtFilterValue_KeyDown;

        KeyboardHelper.WireSelectAllOnFocus(this);                                                    // RULE-N41
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46/RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                                     // RULE-N45

        // مظهر التعطيل الموحّد للأزرار (RULE-N43/RULE-N154).
        KeyboardHelper.WireButtonDisabledVisual(
            btnSave, btnEdit, btnPost, btnCancelDocument, btnClearFilters);

        // الاختصارات الموحّدة (RULE-N47): F2 جديد · F3 عرض/تحرير · F4 ترحيل · F5 تحديث · Delete إلغاء · Esc.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F3, () => { if (btnEdit.Enabled) btnEdit.PerformClick(); else cmsEdit.PerformClick(); }
        ),
            (Keys.F4, () => { if (btnPost.Enabled) btnPost.PerformClick(); }
        ),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Delete, () => { if (btnCancelDocument.Enabled) btnCancelDocument.PerformClick(); }
        ),
            (Keys.Escape, _GlobalEscape));

        // Enter = الزر الأساسي للوضع الحالي (RULE-N147).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // الثيم الأخضر آخر كتلة (RULE-N50) — قبل توصيل التصفية.
        ApplyUiTheme();

        // طيّ/إظهار صندوق التصفية (RULE-N63) — يتبنّى btnToggleFilters المُعلَن في المصمّم (RULE-N145).
        FilterPanelHelper.Attach(this, _serviceProvider);

        // TASK-089 (Pilot T5) — عنصر المصروف داخل حاوية pnlFields (Dock=Fill) ويظهر فقط في T5.
        _expenseEditor.Dock = DockStyle.Fill;
        pnlFields.Controls.Add(_expenseEditor);
        _expenseEditor.Visible = IsExpense;

        // TASK-089 (المرحلة 2-أ — T1) — عنصر سند القبض داخل حاوية pnlFields (Dock=Fill) ويظهر فقط في T1.
        _customerReceiptEditor.Dock = DockStyle.Fill;
        pnlFields.Controls.Add(_customerReceiptEditor);
        _customerReceiptEditor.Visible = IsCustomerReceipt;
        if (IsCustomerReceipt) _customerReceiptEditor.BringToFront();

        // TASK-089 (المرحلة 2-ب — T2) — عنصر سند صرف المورد داخل حاوية pnlFields (Dock=Fill) ويظهر فقط في T2.
        _supplierPaymentEditor.Dock = DockStyle.Fill;
        pnlFields.Controls.Add(_supplierPaymentEditor);
        _supplierPaymentEditor.Visible = IsSupplierPayment;
        if (IsSupplierPayment) _supplierPaymentEditor.BringToFront();

        // TASK-089 (المرحلة 2-ج — T3/T4) — عنصرا عكس السند داخل حاوية pnlFields (Dock=Fill) ويظهر أحدهما فقط.
        if (_customerReversalEditor is not null)
        {
            _customerReversalEditor.Dock = DockStyle.Fill;
            pnlFields.Controls.Add(_customerReversalEditor);
            _customerReversalEditor.Visible = _kind == CashDocumentKind.CustomerReceiptReversal;
            if (_customerReversalEditor.Visible) _customerReversalEditor.BringToFront();
        }

        if (_supplierReversalEditor is not null)
        {
            _supplierReversalEditor.Dock = DockStyle.Fill;
            pnlFields.Controls.Add(_supplierReversalEditor);
            _supplierReversalEditor.Visible = _kind == CashDocumentKind.SupplierPaymentReversal;
            if (_supplierReversalEditor.Visible) _supplierReversalEditor.BringToFront();
        }

        // لا إغلاق (X/Alt+F4) أثناء الحفظ/التحميل الجاري (_isSaving): يُلغى الإغلاق صامتاً قبل حوار
        // الحارس — ترتيب الاشتراك مقصود (الحارس قبل Attach، وAttach يعود فوراً عند e.Cancel).
        FormClosing += (_, e) =>
        {
            if (_isSaving) e.Cancel = true;
        };

        // RULE-N25 — حارس الإغلاق مع بيانات غير محفوظة (البيت الواحد: UnsavedChangesHelper)
        // يغطي X · Alt+F4 · زر الإغلاق · Esc — فلا يُفقد الإدخال بلا تأكيد.
        UnsavedChangesHelper.Attach(this, _HasUnsavedChanges);
    }

    // ── نقاط الدخول من القائمة (RULE-N132/N133) ─────────────────────────────────

    /// <summary>
    /// تفتح الشاشة على التركيبة المطلوبة في وضع العرض (RULE-N149) — تُستدعى من <c>frmMain</c>
    /// قبل العرض أو على نموذج مفتوح (تُعاد تنشيطه). لا تأكيد هنا: الطلب صريح من المستخدم.
    /// </summary>
    public void StartNewDocument(CashDocumentKind kind)
    {
        if (_kind == kind)
        {
            _ResetForm();
        }
        else
        {
            _SwitchKind(kind);
        }

        if (_dataLoaded)
            _ReloadDocumentsSafe();
    }

    /// <summary>
    /// تبدأ التركيبة المطلوبة **بتأكيد** عند وجود بيانات غير محفوظة — تُرجع <c>false</c>
    /// إذا رفض المستخدم فلا يمسّ المستدعي شيئاً (RULE-N133).
    /// </summary>
    public bool TryStartNewDocument(CashDocumentKind kind)
    {
        if (_HasUnsavedChanges()
            && !clsDialogs.Confirm("لديك بيانات غير محفوظة في المستند الحالي — هل تريد تبديل النوع وإلغاء ما أدخلته؟"))
            return false;

        StartNewDocument(kind);
        return true;
    }

    /// <summary>
    /// يطلب تحديد مستند بالمعرّف بعد الفتح من شاشة أخرى (مثل حركات الصندوق) — نفس نمط
    /// <c>SelectRecord</c> في شاشات السندات القائمة: إن كانت البيانات محمَّلة ولا يوجد تحميل جارٍ
    /// يُحدَّد السطر فوراً، وإلا يُحفظ الطلب ويُطبَّق بعد انتهاء التحميل. المعرّف غير الموجب يُتجاهل.
    /// </summary>
    public void SelectDocument(int documentId)
    {
        if (documentId <= 0) return;

        _pendingSelectId = documentId;

        if (_dataLoaded && !_isSaving) _ApplyPendingSelectionSafe();
    }

    /// <summary>غلاف <c>async void</c> محمي لحدّ الخطأ الواحد (RULE-N25).</summary>
    private async void _ApplyPendingSelectionSafe()
    {
        try
        {
            await _ApplyPendingSelectionAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تطبيق التحديد المطلوب في شاشة السندات النقدية");
            clsDialogs.Error("تعذر عرض بيانات المستند المحدد. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// يطبّق التحديد المطلوب على البيانات المحمَّلة — نفس ما يفعله نقر المستخدم على السطر
    /// (<see cref="_FillFormAsync"/>). السجل غير الموجود لا يُظهر رسالة: التنقّل لا يُفشل الشاشة.
    /// </summary>
    private async Task _ApplyPendingSelectionAsync()
    {
        if (_pendingSelectId is not int documentId) return;

        _pendingSelectId = null;

        var document = _allDocuments.FirstOrDefault(d => d.Id == documentId);
        if (document is null) return;

        _WidenRangeToInclude(documentId);

        await _FillFormAsync(documentId);
    }

    /// <summary>
    /// لو أخفت التصفية الحالية المستند (مدى تاريخي أضيق) يُوسَّع المدى ليشمل تاريخ المستند فيظهر السطر
    /// (RULE-N151) — بيت واحد يستخدمه التحديد المطلوب وبعد الحفظ/الترحيل/الإلغاء (RULE-N169…N172).
    /// </summary>
    private void _WidenRangeToInclude(int documentId)
    {
        var document = _allDocuments.FirstOrDefault(d => d.Id == documentId);
        if (document is null) return;

        if (_filteredDocuments.All(d => d.Id != documentId))
        {
            bool wasInitializing = _isInitializing;
            _isInitializing = true;
            try
            {
                if (document.DocumentDate.Date < dtpFrom.Value.Date) dtpFrom.Value = document.DocumentDate.Date;
                if (document.DocumentDate.Date > dtpTo.Value.Date) dtpTo.Value = document.DocumentDate.Date;
            }
            finally
            {
                _isInitializing = wasInitializing;
            }

            _ApplyFilter();
        }

        // G8-R2 (Minor #3) — قد يبقى المستند مخفياً بفلتر غير تاريخي (نص البحث · الحالة · «الملغاة فقط» ·
        // ترشيح الطرف) بعد توسيع المدى ⇒ تُرخى هذه الأدوات مرة واحدة بلا حوار ويُعاد التصفية فيظهر السطر.
        if (_filteredDocuments.All(d => d.Id != documentId) && _RelaxNonDateFilters(document))
            _ApplyFilter();
    }

    /// <summary>
    /// G8-R2 (Minor #3) — إرخاء أدوات التصفية غير التاريخية مرة واحدة لإظهار المستند المطلوب:
    /// نص البحث · «الملغاة فقط» · قائمة الحالة · ترشيح الطرف (إن كان يخفي المستند). تُرجع true إن أُرخی شيء.
    /// </summary>
    private bool _RelaxNonDateFilters(CashDocumentDto document)
    {
        bool relaxed = false;

        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            if (!string.IsNullOrWhiteSpace(txtFilterValue.Text))
            {
                txtFilterValue.Clear();
                relaxed = true;
            }

            if (chkOnlyCancelled.Checked)
            {
                chkOnlyCancelled.Checked = false;
                relaxed = true;
            }

            cbStatus.Enabled = true;
            if (cbStatus.SelectedIndex > 0)
            {
                cbStatus.SelectedIndex = 0;
                relaxed = true;
            }
        }
        finally
        {
            _isInitializing = wasInitializing;
        }

        // ترشيح الطرف مفروض من عنصر التركيبة النشط: إن كان يخفي المستند يُصفَّر العنصر (يعيد التحميل تعبئته).
        int partyFilterId = _CurrentPartyFilterId();
        if (!IsExpense && partyFilterId > 0 && document.PartyId != partyFilterId)
        {
            if (IsCustomerReceipt) _ = _customerReceiptEditor?.LoadDocumentAsync(null);
            else if (IsSupplierPayment) _ = _supplierPaymentEditor?.LoadDocumentAsync(null);
            else if (IsReversal) _ = ActiveReversalEditor?.LoadDocumentAsync(null);
            relaxed = true;
        }

        return relaxed;
    }

    /// <summary>
    /// ترشيح الطرف (معتمد س-2): في T1 الطرف المختار يحمله عنصر سند القبض عبر العقد، وفي T3/T4 عنصر
    /// عكس السند — وفي T5 لا طرف للمصروف فلا ترشيح طرف (R-11-9). بيت واحد (RULE-N169…RULE-N172).
    /// </summary>
    private int _CurrentPartyFilterId()
    {
        if (IsCustomerReceipt && _customerReceiptEditor is not null)
            return _customerReceiptEditor.PartyId;

        if (IsSupplierPayment && _supplierPaymentEditor is not null)
            return _supplierPaymentEditor.PartyId;

        if (IsReversal && ActiveReversalEditor is not null)
            return ActiveReversalEditor.PartyId;

        return 0;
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

    private async void frmCashDocumentsMaster_Load(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            _ApplyKindLayout();
            await _LoadLookupsAsync();
            await _LoadDocumentsAsync();
            _ResetForm();

            _dataLoaded = true;
            if (_pendingSelectId.HasValue) _ApplyPendingSelectionSafe();
            ApplyUiTheme();   // RULE-N50 — آخر خطوة في مسار التحميل
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل شاشة السندات النقدية");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>«تحديث» (F5) — إعادة تحميل كل بيانات الشاشة وإرجاعها لافتراضياتها (RULE-N148).</summary>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        if (!_ConfirmDiscardUnsavedChanges())
            return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            // التصفية تُمسح بعد نجاح التحميلين فقط — فلا تُفقد مدخلات المستخدم إن فشل التحديث.
            await _LoadLookupsAsync();
            await _LoadDocumentsAsync();
            _ClearFilterInputs();
            _ApplyFilter();
            _ResetForm();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث شاشة السندات النقدية");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تحميل القوائم المرجعية لعناصر المحرّرات الأربعة عبر العقد (RULE-N169…N172).</summary>
    private async Task _LoadLookupsAsync()
    {
        // T5 — عنصر المصروف يملك قوائمه المرجعية (صناديق) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_expenseEditor is not null)
            await _expenseEditor.InitializeAsync();

        // T1 — عنصر سند القبض يملك قوائمه المرجعية (صناديق) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_customerReceiptEditor is not null)
            await _customerReceiptEditor.InitializeAsync();

        // T2 — عنصر سند صرف المورد يملك قوائمه المرجعية (صناديق) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_supplierPaymentEditor is not null)
            await _supplierPaymentEditor.InitializeAsync();

        // T3/T4 — عنصرا عكس السند يملكان قوائمهما المرجعية (صناديق).
        if (_customerReversalEditor is not null)
            await _customerReversalEditor.InitializeAsync();

        if (_supplierReversalEditor is not null)
            await _supplierReversalEditor.InitializeAsync();
    }

    /// <summary>قراءة مستندات التركيبة الحالية من الخدمة ثم تطبيق التصفية (بلا تفريغ الذاكرة قبل النجاح).</summary>
    private async Task _LoadDocumentsAsync()
    {
        try
        {
            var result = await CashDocumentsService.GetAllAsync(_kind);

            if (result.IsSuccess && result.Value is not null)
            {
                _allDocuments.Clear();
                _allDocuments.AddRange(result.Value);
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل المستندات.");
            }
        }
        finally
        {
            _ApplyFilter();
        }
    }

    /// <summary>غلاف <c>async void</c> محمي لإعادة تحميل المستندات بعد تبديل التركيبة (RULE-N25).</summary>
    private async void _ReloadDocumentsSafe()
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _LoadDocumentsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تحميل مستندات الشاشة النقدية ({Kind})", _kind);
            clsDialogs.Error("تعذر تحميل البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
            if (_pendingSelectId.HasValue) _ApplyPendingSelectionSafe();
        }
    }

    // ── خيارات الحالة ──────────────────────────────────────────────────────────

    /// <summary>RULE-N60: خيارات الحالة من البيت الواحد <see cref="DocumentTextHelper.StatusOptions"/>.</summary>
    private void _LoadStatusOptions()
    {
        cbStatus.Items.Clear();
        cbStatus.Items.Add("الكل");

        foreach (var option in DocumentTextHelper.StatusOptions)
            cbStatus.Items.Add(option.Text);

        cbStatus.SelectedIndex = 0;
    }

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

    // ── تبديل التركيبة (مجموعتا الـradio) ─────────────────────────────────────

    /// <summary>مزامنة الـradio مع <see cref="_kind"/> بلا تشغيل معالجات التبديل.</summary>
    private void _SyncRadios()
    {
        _suppressKindChange = true;
        try
        {
            // الطرف: عميل | مورد | صندوق — و«صندوق» = T5 (مصروف) والعملية «صرف» (النموذج النهائي 2026-12-28).
            if (IsExpense)
            {
                rbPartyCashBox.Checked = true;
            }
            else
            {
                rbPartyCustomer.Checked = IsCustomerParty;
                rbPartySupplier.Checked = !IsCustomerParty;
                rbPartyCashBox.Checked = false;
            }

            bool receipt = _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.SupplierPaymentReversal;
            bool payment = _kind is CashDocumentKind.SupplierPayment
                or CashDocumentKind.CustomerReceiptReversal
                or CashDocumentKind.Expense;
            rbOpReceipt.Checked = receipt;
            rbOpPayment.Checked = payment;
        }
        finally
        {
            _suppressKindChange = false;
        }
    }

    /// <summary>
    /// قراءة التركيبة من حالة الـradio: الطرف (عميل | مورد | صندوق) × العملية (قبض | صرف).
    /// «صندوق» ⇒ T5 (مصروف) لأن العملية تُحوَّل تلقائياً إلى «صرف» في المعالج (T6 معطّل).
    /// </summary>
    private CashDocumentKind _ReadKindFromRadios()
    {
        if (rbPartyCashBox.Checked)
            return CashDocumentKind.Expense;

        bool customer = rbPartyCustomer.Checked;
        bool receipt = rbOpReceipt.Checked;

        if (customer)
            return receipt ? CashDocumentKind.CustomerReceipt : CashDocumentKind.CustomerReceiptReversal;

        return receipt ? CashDocumentKind.SupplierPaymentReversal : CashDocumentKind.SupplierPayment;
    }

    private void rbKind_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressKindChange || _isInitializing) return;

        // G8-R2 (Minor #1) — أثناء الحفظ/التحميل الجاري لا تبديل نوع: تُعاد الـradio إلى التركيبة الحالية
        // فلا تتبدّل التركيبة وتفرغ الشبكة بينما العملية الجارية تقرأ تركيباً آخر.
        if (_isSaving)
        {
            _SyncRadios();
            return;
        }

        // مجموعة الراديو ترفع الحدث لكل زرّي المجموعة: نتعامل مع الزر الذي أصبح محدداً فقط.
        if (sender is RadioButton { Checked: false }) return;

        // T6 — «صندوق + قبض» معطَّل مؤقتاً: إن اختار المستخدم «قبض» مع «صندوق» يُرفض بنفس الرسالة (R-13).
        if (rbPartyCashBox.Checked && rbOpReceipt.Checked && ReferenceEquals(sender, rbOpReceipt))
        {
            clsDialogs.Warning(CashBoxReceiptUnavailableMessage);
            _SyncRadios();
            return;
        }

        // عند اختيار «صندوق» تُحوَّل العملية تلقائياً إلى «صرف» (R-13 · §3).
        bool needsAutoPayment = rbPartyCashBox.Checked && rbOpReceipt.Checked;

        var newKind = _ReadKindFromRadios();
        if (!needsAutoPayment && newKind == _kind) return;

        if (_mode == EntryMode.Editing)
        {
            _SyncRadios();
            return;
        }

        bool wasAdding = _mode == EntryMode.Adding;

        if (_HasUnsavedChanges()
            && !clsDialogs.Confirm("لديك بيانات غير محفوظة في المستند الحالي — هل تريد تبديل النوع وإلغاء ما أدخلته؟"))
        {
            _SyncRadios();
            return;
        }

        if (needsAutoPayment) _SwitchToPaymentOperation();

        _SwitchKind(newKind);

        if (wasAdding)
            _ReloadThenStartNewSafe();
        else
            _ReloadDocumentsSafe();
    }

    /// <summary>تحويل العملية برمجياً إلى «صرف» بلا إطلاق معالج التبديل (مع «صندوق» ⇒ T5).</summary>
    private void _SwitchToPaymentOperation()
    {
        _suppressKindChange = true;
        try
        {
            rbOpPayment.Checked = true;
        }
        finally
        {
            _suppressKindChange = false;
        }
    }

    /// <summary>
    /// تبديل التركيبة: تفريغ الشبكة والملخص فوراً + تحديث الحقول/الأقسام/الأعمدة + تفريغ المحرر
    /// (<c>RULE-N150</c>) — وتحويل <c>_pendingSelectId</c> صفراً فلا يُطبَّق تحديد من التركيبة السابقة.
    /// </summary>
    private void _SwitchKind(CashDocumentKind kind)
    {
        if (_kind == kind) return;

        _kind = kind;
        _pendingSelectId = null;
        _allDocuments.Clear();
        _filteredDocuments = new List<CashDocumentDto>();

        // تفريغ الشبكة والملخص فوراً — لا سطور/إجماليات من التركيبة السابقة.
        _PopulateGrid();
        _UpdateSummary();
        _UpdateClearFiltersState();

        _ApplyKindLayout();
        _ResetForm();
    }

    /// <summary>
    /// تطبيق شكل التركيبة الحالية: مجموعتا الـradio · إظهار عنصر المحرّر المفعّل وإخفاء الباقي ·
    /// مجموعة «نوع الربط» · أزرار الأوامر · أعمدة الشبكة · النصوص الإرشادية · ارتفاع لوحة الحقول.
    /// </summary>
    private void _ApplyKindLayout()
    {
        _SyncRadios();

        bool customer = IsCustomerParty;
        bool reversal = IsReversal;
        bool supplierPayment = IsSupplierPayment;
        bool expense = IsExpense;

        // T6 معطّل: «قبض» يُعطَّل عند «صندوق» وتظهر رسالة «غير متاح حالياً» (R-13).
        lblNoPartyHint.Visible = expense;

        // TASK-089 (Pilot T5 + المرحلة 2-أ T1 + 2-ب T2 + 2-ج T3/T4) — حاوية pnlFields تُظهر عنصر التركيبة
        // المفعّل وحده وتخفى الباقي (RULE-N134/N140 — نفس المواضع الحرفية في مصمّم العنصر).
        if (_customerReceiptEditor is not null)
        {
            _customerReceiptEditor.Visible = IsCustomerReceipt;
            if (IsCustomerReceipt)
            {
                _customerReceiptEditor.BringToFront();
                _customerReceiptEditor.SetLinkMode(rbLinkInvoice.Checked);
            }
        }
        if (_supplierPaymentEditor is not null)
        {
            _supplierPaymentEditor.Visible = IsSupplierPayment;
            if (IsSupplierPayment)
            {
                _supplierPaymentEditor.BringToFront();
                _supplierPaymentEditor.SetLinkMode(rbLinkInvoice.Checked);
            }
        }
        if (_expenseEditor is not null)
        {
            _expenseEditor.Visible = expense;
            if (expense) _expenseEditor.BringToFront();
        }

        // TASK-089 (المرحلة 2-ج — T3/T4) — عنصر عكس السند الظاهر حسب التركيبة (T3 = نسخة العميل · T4 = نسخة المورد).
        if (_customerReversalEditor is not null)
        {
            _customerReversalEditor.Visible = _kind == CashDocumentKind.CustomerReceiptReversal;
            if (_customerReversalEditor.Visible) _customerReversalEditor.BringToFront();
        }
        if (_supplierReversalEditor is not null)
        {
            _supplierReversalEditor.Visible = _kind == CashDocumentKind.SupplierPaymentReversal;
            if (_supplierReversalEditor.Visible) _supplierReversalEditor.BringToFront();
        }

        // مجموعة «نوع الربط» ظاهرة في T1/T2 فقط (إخفاء لا تعطيل في الباقي — R-14-2).
        _ApplyLinkLayout();

        // زرّ الترحيل غير موجود في T2 (الحفظ يُرحّل فوراً — R-1) · زرّ «تعديل» في T5 فقط (§9.1).
        btnPost.Visible = !supplierPayment;
        btnEdit.Visible = expense;

        btnCancelDocument.Text = supplierPayment ? "↺ إلغاء السند" : "🚫 إلغاء المستند";
        cmsCancelDocument.Text = btnCancelDocument.Text;
        cmsPost.Visible = !supplierPayment;

        // الشبكة: أعمدة T5 تُخفي الطرف وطريقة الدفع والمستند الأصلي، وعنوان «رقم السند» ⇒ «رقم المصروف».
        colParty.Visible = !expense;
        colPaymentMethod.Visible = !expense;
        colOriginalDocumentNo.Visible = reversal;
        colParty.HeaderText = customer ? "العميل" : "المورد";
        colDocumentNo.HeaderText = expense ? "رقم المصروف" : "رقم السند";
        colNotes.HeaderText = expense ? "البيان" : "ملاحظات";
        _ApplyColumnsOrder(expense);

        lblEmptyState.Text = _kind switch
        {
            CashDocumentKind.CustomerReceipt => "لا توجد سندات قبض مطابقة للمعايير الحالية",
            CashDocumentKind.SupplierPayment => "لا توجد سندات صرف مطابقة للمعايير الحالية",
            CashDocumentKind.CustomerReceiptReversal => "لا توجد مستندات عكس لسندات القبض مطابقة للمعايير الحالية",
            CashDocumentKind.SupplierPaymentReversal => "لا توجد مستندات عكس لسندات الصرف مطابقة للمعايير الحالية",
            _ => "لا توجد مصروفات مطابقة للمعايير الحالية"
        };

        txtFilterValue.PlaceholderText = _kind switch
        {
            CashDocumentKind.CustomerReceipt => "ابحث: العميل · رقم السند · البيان · المبلغ",
            CashDocumentKind.SupplierPayment => "ابحث: المورد · رقم السند · البيان · المبلغ",
            CashDocumentKind.CustomerReceiptReversal => "ابحث: العميل · رقم السند · الأصل · البيان",
            CashDocumentKind.SupplierPaymentReversal => "ابحث: المورد · رقم السند · الأصل · البيان",
            _ => "ابحث: رقم المصروف · البيان · الصندوق · المبلغ"
        };

        // ارتفاع لوحة الحقول من العنصر المفعّل (310 · 350 · 468 — مقيس) والشبكة تأخذ الباقي (Dock = Fill).
        pnlFields.Height = _kind switch
        {
            CashDocumentKind.CustomerReceipt => _customerReceiptEditor?.PreferredHeight ?? 310,
            CashDocumentKind.SupplierPayment => _supplierPaymentEditor?.PreferredHeight ?? 350,
            CashDocumentKind.CustomerReceiptReversal => _customerReversalEditor?.PreferredHeight ?? 468,
            CashDocumentKind.SupplierPaymentReversal => _supplierReversalEditor?.PreferredHeight ?? 468,
            _ => _expenseEditor?.PreferredHeight ?? 310
        };

        pnlContent.PerformLayout();
    }

    /// <summary>
    /// ترتيب أعمدة الشبكة (من اليمين ← اليسار) لكل تركيبة — «الرقم» = <c>Id</c> أولاً (RULE-N254).
    /// </summary>
    private void _ApplyColumnsOrder(bool expense)
    {
        if (expense)
        {
            colId.DisplayIndex = 0;
            colDocumentNo.DisplayIndex = 1;
            colDate.DisplayIndex = 2;
            colCashBox.DisplayIndex = 3;
            colNotes.DisplayIndex = 4;
            colAmount.DisplayIndex = 5;
            colStatus.DisplayIndex = 6;
            colParty.DisplayIndex = 7;
            colPaymentMethod.DisplayIndex = 8;
            colOriginalDocumentNo.DisplayIndex = 9;
            return;
        }

        colId.DisplayIndex = 0;
        colDocumentNo.DisplayIndex = 1;
        colDate.DisplayIndex = 2;
        colParty.DisplayIndex = 3;
        colCashBox.DisplayIndex = 4;
        colAmount.DisplayIndex = 5;
        colPaymentMethod.DisplayIndex = 6;
        colStatus.DisplayIndex = 7;
        colOriginalDocumentNo.DisplayIndex = 8;
        colNotes.DisplayIndex = 9;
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

    private void chkOnlyCancelled_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isInitializing) return;

        // «الملغاة فقط» تتقدّم على «الحالة» ⇒ تُعطَّل قائمة الحالة ما دامت مفعّلة وتُعاد عند الإلغاء.
        cbStatus.Enabled = !chkOnlyCancelled.Checked;

        _ApplyFilter();
    }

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

    /// <summary>RULE-N56…N60: تصفية فورية — الحالة + النطاق + الملغاة فقط + الطرف المختار + البحث النصي.</summary>
    private void _ApplyFilter()
    {
        if (_isInitializing) return;

        IEnumerable<CashDocumentDto> query = _allDocuments;

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;
        if (from > to)
            (from, to) = (to, from);

        query = query.Where(d => d.DocumentDate.Date >= from && d.DocumentDate.Date <= to);

        // «الملغاة فقط» تتقدّم على «الحالة» (تُعطَّل قائمة الحالة ما دامت مفعّلة) — لا اجتماع بالـAND.
        if (chkOnlyCancelled.Checked)
        {
            query = query.Where(d => d.Status == StatusCancelled);
        }
        else
        {
            byte? status = _GetStatusFilter();
            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);
        }

        // معتمد س-2: الشبكة مرشّحة بالطرف المختار — وفي T5 لا طرف للمصروف فلا ترشيح طرف (R-11-9).
        int partyFilterId = _CurrentPartyFilterId();
        if (!IsExpense && partyFilterId > 0)
            query = query.Where(d => d.PartyId == partyFilterId);

        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
        {
            query = query.Where(d =>
                (d.PartyName ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.PartyDisplay ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.DocumentNo ?? string.Empty).Contains(text, StringComparison.Ordinal)
                || (d.OriginalDocumentNo ?? string.Empty).Contains(text, StringComparison.Ordinal)
                || (d.CashBoxDisplay ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.CashBoxName ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.Notes ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || _MatchesAmount(d.Amount, text));
        }

        _filteredDocuments = query.ToList();
        _PopulateGrid();
        _UpdateSummary();
        _UpdateClearFiltersState();
    }

    /// <summary>مطابقة المبلغ داخل البحث المباشر عبر قارئ الأرقام الواحد <c>clsFormat.TryParseMoney</c>.</summary>
    private static bool _MatchesAmount(decimal amount, string text)
    {
        if (clsFormat.TryParseMoney(text, out decimal parsed))
            return amount == parsed;

        return clsFormat.Money(amount).Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>«مسح التصفية» — يمسح أدوات التصفية فقط بلا إعادة تحميل وبلا لمس المحرر (RULE-N148).</summary>
    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        _ClearAllFilters();
        txtFilterValue.Focus();
    }

    private void _ClearFilterInputs()
    {
        bool wasInitializing = _isInitializing;
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();
            chkOnlyCancelled.Checked = false;
            cbStatus.Enabled = true;
            cbStatus.SelectedIndex = 0;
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

    /// <summary>RULE-N47: Esc داخل صندوق التصفية = مسحها، وخارجه = إعادة الشاشة لوضع العرض/الإغلاق.</summary>
    private void _GlobalEscape()
    {
        if (gbFilter.ContainsFocus)
        {
            _ClearAllFilters();
            return;
        }

        if (_mode == EntryMode.Browsing)
        {
            if (btnClose.Enabled) Close();
            return;
        }

        if (!_ConfirmDiscardUnsavedChanges())
            return;

        _ResetForm();
    }

    // ── الشبكة ────────────────────────────────────────────────────────────────

    private void _PopulateGrid()
    {
        dgvMain.Rows.Clear();

        foreach (var doc in _filteredDocuments)
        {
            int rowIndex = dgvMain.Rows.Add(
                doc.Id,
                doc.DocumentNo,
                clsFormat.DateToDayMonthYear(doc.DocumentDate),
                doc.PartyDisplay,
                doc.CashBoxDisplay,
                clsFormat.Money(doc.Amount),
                doc.PaymentMethodName,
                doc.StatusName,
                doc.OriginalDocumentNo ?? string.Empty,
                doc.Notes ?? string.Empty);

            // الربط بالمعرّف لا بترتيب السطر — القراءة من Tag لا من أسماء أعمدة منطقية (RULE-N179).
            dgvMain.Rows[rowIndex].Tag = doc.Id;
        }

        _UpdateEmptyState();
    }

    private void _UpdateEmptyState()
    {
        if (lblEmptyState is null) return;

        bool isEmpty = _filteredDocuments.Count == 0;

        lblEmptyState.Visible = isEmpty;
        if (isEmpty) lblEmptyState.BringToFront();
    }

    /// <summary>RULE-N61: شريط الملخص — المعروض من الكل + إجمالي المبالغ (بلا الملغاة).</summary>
    private void _UpdateSummary()
    {
        int shown = _filteredDocuments.Count;
        decimal total = _filteredDocuments
            .Where(d => d.Status != StatusCancelled)
            .Sum(d => d.Amount);

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(_allDocuments.Count)}"
            + $" — إجمالي المبالغ: {clsFormat.Money(total)}";
    }

    private void _SelectGridRow(int documentId)
    {
        foreach (DataGridViewRow row in dgvMain.Rows)
        {
            if (row.Tag is not int rowId || rowId != documentId) continue;

            row.Selected = true;
            if (GridRowHelper.Cell(row, "colDocumentNo") is { } cell) dgvMain.CurrentCell = cell;
            break;
        }
    }

    /// <summary>
    /// Major #4 — بعد رفض فقدان التغييرات غير المحفوظة: يُعاد تحديد السطر المحمَّل في المحرر،
    /// وإن لم يكن هناك سطر محمَّل (وضع الإضافة) يُمسح التحديد فلا يبقى سطرٌ مضلِّلٌ محدَّداً.
    /// </summary>
    private void _RestoreLoadedSelection()
    {
        if (_editId is int editId)
        {
            _SelectGridRow(editId);
            return;
        }

        dgvMain.ClearSelection();
    }

    private async void dgvMain_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_isSaving) return;
        if (e.RowIndex < 0) return;
        if (dgvMain.Rows[e.RowIndex].Tag is not int documentId || documentId <= 0) return;

        // Major #4 — لا يُمحى ما أدخله المستخدم بلا تأكيد؛ الرفض يُعيد تحديد السطر المحمَّل.
        if (!_ConfirmDiscardUnsavedChanges())
        {
            _RestoreLoadedSelection();
            return;
        }

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _FillFormAsync(documentId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار مستند نقدي من الشبكة {DocumentId}", documentId);
            clsDialogs.Error("تعذر عرض بيانات المستند المحدد. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>RULE-N23: النقر الأيمن يحدّد سطر المستند أولاً — فتعمل قائمة السياق على السطر المُشار إليه لا السابق.</summary>
    private void dgvMain_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right || e.RowIndex < 0) return;

        int columnIndex = e.ColumnIndex >= 0 ? e.ColumnIndex : 0;
        dgvMain.ClearSelection();
        dgvMain.Rows[e.RowIndex].Selected = true;
        dgvMain.CurrentCell = dgvMain.Rows[e.RowIndex].Cells[columnIndex];
    }

    private void dgvMain_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (_isSaving) return;
        if (e.RowIndex < 0) return;

        if (btnSave.Enabled)
        {
            if (IsExpense) _expenseEditor?.FocusFirstField();
            else if (IsCustomerReceipt) _customerReceiptEditor?.FocusFirstField();
            else if (IsSupplierPayment) _supplierPaymentEditor?.FocusFirstField();
            else if (IsReversal) ActiveReversalEditor?.FocusFirstField();
        }
        else if (btnEdit.Enabled) btnEdit.Focus();
        else if (btnPost.Enabled) btnPost.Focus();
    }

    // ── تحميل السجل في المحرر ─────────────────────────────────────────────────

    private async Task _FillFormAsync(int documentId)
    {
        var result = await CashDocumentsService.GetByIdAsync(_kind, documentId);

        if (!result.IsSuccess || result.Value is null)
        {
            clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات المستند المحدد.");
            return;
        }

        await _ApplyDocumentToEditorAsync(result.Value);
        _SelectGridRow(documentId);
    }

    private async Task _ApplyDocumentToEditorAsync(CashDocumentDto doc)
    {
        // T5 — حقول المصروف وقفل عرضه في عنصره عبر العقد (RULE-N169…N172).
        if (IsExpense)
        {
            await _ApplyExpenseDocumentAsync(doc);
            return;
        }

        // TASK-089 (المرحلة 2-أ — T1): حقول سند القبض وربط فاتورته في عنصره عبر العقد (RULE-N169…N172).
        if (IsCustomerReceipt)
        {
            await _ApplyCustomerReceiptDocumentAsync(doc);
            return;
        }

        // TASK-089 (المرحلة 2-ب — T2): حقول سند صرف المورد وربط فاتورة الشراء في عنصره عبر العقد (RULE-N169…N172).
        if (IsSupplierPayment && _supplierPaymentEditor is not null)
        {
            await _ApplySupplierPaymentDocumentAsync(doc);
            return;
        }

        // TASK-089 (المرحلة 2-ج — T3/T4): حقول عكس السند ومستنده الأصلي وفاتورة التخصيص في عنصره عبر العقد (RULE-N169…N172).
        if (IsReversal && ActiveReversalEditor is not null)
        {
            await _ApplyReversalDocumentAsync(doc);
        }
    }

    /// <summary>
    /// تحميل مستند T5 في عنصره: حالة الشل (المعرّف/الحالة/الوضع) + حقول العنصر وقفل عرضه عبر العقد.
    /// </summary>
    private async Task _ApplyExpenseDocumentAsync(CashDocumentDto doc)
    {
        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);

        _mode = EntryMode.Editing;
        var loadTask = _expenseEditor!.LoadDocumentAsync(doc);
        _ApplyModeState();   // تعطيل المحرر قبل أي انتظار
        await loadTask;
    }

    /// <summary>
    /// تحميل مستند T1 في عنصره: حالة الشل (المعرّف/الحالة/الوضع) + نوع الربط في الـradio + حقول العنصر
    /// وربط فاتورة المبيعات المحفوظة (كما كان فرع T1 في <see cref="_ApplyDocumentToEditorAsync"/>).
    /// </summary>
    private async Task _ApplyCustomerReceiptDocumentAsync(CashDocumentDto doc)
    {
        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);

        // T1 — الفاتورة المرتبطة المحفوظة: أول تخصيص فعّال للسند (R-18-4 — سند ↔ فاتورة واحدة).
        int? linkedSalesInvoiceId = doc.Applications?.FirstOrDefault(a => a.IsActive)?.SalesInvoiceId;

        // نوع الربط المحفوظ في T1 (مقفل في التعديل/العرض — §9.2): مربوط إن وُجد ربط، وإلا «مبلغ مفتوح».
        _SetLinkMode(linkedSalesInvoiceId is not null);

        _mode = EntryMode.Editing;
        var loadTask = _customerReceiptEditor!.LoadDocumentAsync(doc);
        _ApplyModeState();   // تعطيل المحرر قبل أي انتظار
        await loadTask;
    }

    /// <summary>
    /// تحميل مستند T2 في عنصره: حالة الشل (المعرّف/الحالة/الوضع) + نوع الربط في الـradio + حقول العنصر
    /// وربط فاتورة الشراء المحفوظة (كما كان فرع T2 في <see cref="_ApplyDocumentToEditorAsync"/>).
    /// </summary>
    private async Task _ApplySupplierPaymentDocumentAsync(CashDocumentDto doc)
    {
        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);

        // نوع الربط المحفوظ في T2 (مقفل في التعديل/العرض — §9.2): مربوط إن وُجد ربط، وإلا «مبلغ مفتوح».
        _SetLinkMode(doc.PurchaseInvoiceId is not null);

        _mode = EntryMode.Editing;
        var loadTask = _supplierPaymentEditor!.LoadDocumentAsync(doc);
        _ApplyModeState();   // تعطيل المحرر قبل أي انتظار
        await loadTask;
    }

    /// <summary>
    /// تحميل مستند عكس السند (T3/T4) في عنصره: حالة الشل (المعرّف/الحالة/الوضع) + حقول العنصر
    /// والمستند الأصلي وفاتورة التخصيص كما كانت فروع T3/T4 في <see cref="_ApplyDocumentToEditorAsync"/>.
    /// </summary>
    private async Task _ApplyReversalDocumentAsync(CashDocumentDto doc)
    {
        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);

        _mode = EntryMode.Editing;
        var loadTask = ActiveReversalEditor!.LoadDocumentAsync(doc);
        _ApplyModeState();   // تعطيل المحرر قبل أي انتظار
        await loadTask;
    }

    // ── مجموعة «نوع الربط» (T1/T2 — R-14) ─────────────────────────────────────

    /// <summary>مزامنة مجموعة «نوع الربط» برمجياً بلا إطلاق المعالج (الافتراضي «ربط بفاتورة»).</summary>
    private void _SetLinkMode(bool invoiceMode)
    {
        _suppressLinkMode = true;
        try
        {
            rbLinkInvoice.Checked = invoiceMode;
            rbLinkOpen.Checked = !invoiceMode;
        }
        finally
        {
            _suppressLinkMode = false;
        }
    }

    private void rbLinkMode_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressLinkMode || _suppressKindChange || _isInitializing) return;
        if (sender is RadioButton { Checked: false }) return;

        // T1 — العنصر يبلَّغ بنوع الربط (إظهار/إخفاء صف الفاتورة + علامة البيان) — الـradio ملك الشل (§2.6).
        if (IsCustomerReceipt) _customerReceiptEditor?.SetLinkMode(rbLinkInvoice.Checked);

        // T2 — العنصر يبلَّغ بنوع الربط (إظهار/إخفاء صف الفاتورة + علامة البيان) — الـradio ملك الشل (§2.6).
        if (IsSupplierPayment) _supplierPaymentEditor?.SetLinkMode(rbLinkInvoice.Checked);

        _ApplyLinkLayout();
        _ApplyModeState();
    }

    /// <summary>
    /// تطبيق شكل «نوع الربط»: المجموعة ظاهرة في T1/T2 فقط (إخفاء لا تعطيل في الباقي — R-14-2).
    /// </summary>
    private void _ApplyLinkLayout()
    {
        pnlLinkMode.Visible = IsLinkKind;
    }

    // ── آلة الحالة (RULE-N150) ────────────────────────────────────────────────

    /// <summary>
    /// آلة الحالة المركزية: تفعيل/تعطيل حقول المحرر والـradio، وحالة كل زر، ونص شريط الوضع،
    /// و<see cref="Form.AcceptButton"/>. تُستدعى بعد **كل** انتقال.
    /// </summary>
    private void _ApplyModeState()
    {
        bool editingSession = _mode != EntryMode.Browsing;

        // T5: المصروف المحمَّل يبدأ للعرض فقط حتى يُضغط «✏️ تعديل» (تصميم §9.0).
        bool expenseLocked = IsExpense && _mode == EntryMode.Editing && IsExpenseEditLocked;

        // سند قابل للتحرير: إضافة جديدة، أو تعديل مسودة (T1 · T3 · T4 · T5 — T2 لا يُعدَّل).
        bool editable = _mode == EntryMode.Adding
            || (_mode == EntryMode.Editing && _loadedStatus == StatusDraft && !IsSupplierPayment && !expenseLocked);

        if (!editingSession)   // وضع العرض: لا علامات على حقول معطّلة
        {
            if (IsExpense) _expenseEditor?.ClearValidation();
            if (IsCustomerReceipt) _customerReceiptEditor?.ClearValidation();
            if (IsSupplierPayment) _supplierPaymentEditor?.ClearValidation();
            if (IsReversal) ActiveReversalEditor?.ClearValidation();
        }

        // مجموعتا الـradio: مفعّلتان في العرض/الإضافة، ومقفلتان على تركيبة المستند المحمَّل.
        // الطرف ثلاثة خيارات (عميل | مورد | صندوق) والعملية (قبض | صرف) فقط — النموذج النهائي 2026-12-28.
        // وعند «صندوق» يُعطَّل «قبض» (T6) بمظهر التعطيل الموحّد (RULE-N154) وتظهر lblNoPartyHint.
        bool radiosEnabled = _mode != EntryMode.Editing;
        bool cashBoxSelected = rbPartyCashBox.Checked;
        rbPartyCustomer.Enabled = radiosEnabled;
        rbPartySupplier.Enabled = radiosEnabled;
        rbPartyCashBox.Enabled = radiosEnabled;
        rbOpReceipt.Enabled = radiosEnabled && !cashBoxSelected;
        rbOpPayment.Enabled = radiosEnabled;
        rbLinkInvoice.Enabled = radiosEnabled;
        rbLinkOpen.Enabled = radiosEnabled;
        lblNoPartyHint.Visible = cashBoxSelected;

        _SetEditorEnabled(editable);
        _ApplyLinkLayout();

        // D-08 — رقم المستند (أو رقم المصروف في T5) قابل للتعديل في «جديد/إضافة» فقط؛ المحفوظ للقراءة فقط.
        if (IsExpense)
            _expenseEditor?.SetNumberEditable(_mode == EntryMode.Adding);
        else if (IsCustomerReceipt)
            _customerReceiptEditor?.SetNumberEditable(_mode == EntryMode.Adding);
        else if (IsSupplierPayment)
            _supplierPaymentEditor?.SetNumberEditable(_mode == EntryMode.Adding);
        else if (IsReversal)
            ActiveReversalEditor?.SetNumberEditable(_mode == EntryMode.Adding);

        btnNew.Enabled = true;
        btnRefresh.Enabled = true;
        btnClose.Enabled = true;
        btnSave.Enabled = editable;
        btnEdit.Enabled = IsExpense && _mode == EntryMode.Editing && expenseLocked && _loadedStatus == StatusDraft;
        btnPost.Enabled = _editId is not null && _loadedStatus == StatusDraft && !IsSupplierPayment;
        btnCancelDocument.Enabled = _editId is not null && _loadedStatus == StatusDraft;
        btnNew.TabStop = !editable;

        btnSave.Text = _mode == EntryMode.Adding ? "💾 إضافة" : "💾 حفظ";

        _UpdateModeHeader();                     // RULE-N44
        AcceptButton = _PrimaryActionButton();   // RULE-N147
    }

    /// <summary>
    /// الزر الأساسي للوضع الحالي (RULE-N147): عرض ⇒ «جديد» · إضافة ⇒ «حفظ» ·
    /// تعديل مسودة ⇒ «حفظ» · مصروف مسودة للعرض (T5) ⇒ «تعديل» · مستند غير قابل للتعديل ⇒ <c>null</c>.
    /// </summary>
    private Button? _PrimaryActionButton() => _mode switch
    {
        EntryMode.Adding => btnSave,
        EntryMode.Editing when IsExpense && IsExpenseEditLocked && _loadedStatus == StatusDraft => btnEdit,
        EntryMode.Editing => (_loadedStatus == StatusDraft && !IsSupplierPayment) ? btnSave : null,
        _ => btnNew
    };

    private void _SetEditorEnabled(bool enabled)
    {
        // TASK-089 (Pilot T5) — تفعيل حقول المصروف يملكه عنصره عبر SetEditable(bool) (RULE-N150).
        if (IsExpense)
        {
            _expenseEditor?.SetEditable(enabled);
            return;
        }

        // TASK-089 (المرحلة 2-أ — T1) — تفعيل حقول سند القبض (بقفل الطرف عند الربط/التعديل) يملكه عنصره.
        if (IsCustomerReceipt)
        {
            _customerReceiptEditor?.SetEditable(enabled);
            return;
        }

        // TASK-089 (المرحلة 2-ب — T2) — تفعيل حقول سند صرف المورد (بقفل الطرف عند الربط/التعديل) يملكه عنصره.
        if (IsSupplierPayment)
        {
            _supplierPaymentEditor?.SetEditable(enabled);
            return;
        }

        // TASK-089 (المرحلة 2-ج — T3/T4) — تفعيل حقول عكس السند (بقفل الصندوق والأصل في التعديل — R-20) يملكه عنصره.
        if (IsReversal && ActiveReversalEditor is not null)
        {
            ActiveReversalEditor.SetEditable(enabled);
        }
    }

    /// <summary>شريط الوضع (RULE-N44): اسم التركيبة + الوضع الحالي (تصميم §2).</summary>
    private void _UpdateModeHeader()
    {
        string title = _kind switch
        {
            CashDocumentKind.CustomerReceipt => "سند قبض عميل",
            CashDocumentKind.SupplierPayment => "سند صرف مورد",
            CashDocumentKind.CustomerReceiptReversal => "عكس سند قبض — صرف لعميل",
            CashDocumentKind.SupplierPaymentReversal => "عكس سند صرف — قبض من مورد",
            _ => "مصروف"
        };

        if (_mode == EntryMode.Adding)
        {
            lblMode.Text = IsReversal ? $"{title} (جديد)" : $"{title} — إضافة جديد";
            return;
        }

        if (_mode == EntryMode.Editing)
        {
            string statusName = string.IsNullOrWhiteSpace(_loadedStatusName)
                ? DocumentTextHelper.StatusText(_loadedStatus)
                : _loadedStatusName;

            if (_loadedStatus == StatusDraft && !IsSupplierPayment)
            {
                lblMode.Text = _kind switch
                {
                    CashDocumentKind.CustomerReceipt => $"تعديل {title} رقم {DocumentNumberText}",
                    CashDocumentKind.CustomerReceiptReversal => $"تعديل عكس سند قبض رقم {DocumentNumberText}",
                    CashDocumentKind.SupplierPaymentReversal => $"تعديل عكس سند صرف رقم {DocumentNumberText}",
                    // T5 — ثلاثة نصوص لوضع المصروف (تصميم §2): عرض/إضافة/تعديل.
                    CashDocumentKind.Expense => IsExpenseEditLocked
                        ? $"مصروف — عرض مصروف رقم {ExpenseNumberText} — {statusName}"
                        : $"تعديل مصروف رقم {ExpenseNumberText}",
                    _ => $"{title} — عرض سند رقم {DocumentNumberText} — {statusName} (غير قابل للتعديل)"
                };
                return;
            }

            lblMode.Text = IsExpense
                ? $"مصروف — عرض مصروف رقم {ExpenseNumberText} — {statusName} (غير قابل للتعديل)"
                : $"{title} — عرض سند رقم {DocumentNumberText} — {statusName} (غير قابل للتعديل)";
            return;
        }

        lblMode.Text = $"{title} — وضع العرض";
    }

    // ── إعادة الضبط / مستند جديد ──────────────────────────────────────────────

    /// <summary>إعادة الشاشة إلى وضع العرض الافتراضي: تفريغ المحرر + تعطيل الحقول (RULE-N149).</summary>
    private void _ResetForm()
    {
        // TASK-089 (Pilot T5) — إعادة ضبط عنصر المصروف عبر العقد (ينفّذها متزامنةً).
        if (IsExpense) _ = _expenseEditor?.LoadDocumentAsync(null);

        // TASK-089 (المرحلة 2-أ — T1) — إعادة ضبط عنصر سند القبض عبر العقد (ينفّذها متزامنةً).
        if (IsCustomerReceipt) _ = _customerReceiptEditor?.LoadDocumentAsync(null);

        // TASK-089 (المرحلة 2-ب — T2) — إعادة ضبط عنصر سند صرف المورد عبر العقد (ينفّذها متزامنةً).
        if (IsSupplierPayment) _ = _supplierPaymentEditor?.LoadDocumentAsync(null);

        // TASK-089 (المرحلة 2-ج — T3/T4) — إعادة ضبط عنصر عكس السند عبر العقد (ينفّذها متزامنةً).
        if (IsReversal) _ = ActiveReversalEditor?.LoadDocumentAsync(null);

        _editId = null;
        _mode = EntryMode.Browsing;
        _loadedStatus = StatusDraft;
        _loadedStatusName = string.Empty;

        // R-14-3: عند فتح T1/T2 (أو العودة إليهما) يعود الافتراضي «ربط بفاتورة».
        _SetLinkMode(true);
        if (IsCustomerReceipt) _customerReceiptEditor?.SetLinkMode(true);
        if (IsSupplierPayment) _supplierPaymentEditor?.SetLinkMode(true);

        dgvMain.ClearSelection();

        _ApplyModeState();
        btnNew.Focus();
    }

    private void _StartNewEntry()
    {
        _ResetForm();

        _mode = EntryMode.Adding;
        // T5 — تفريغ/افتراضيات عنصر المصروف يملكها العنصر (RULE-N150).
        if (IsExpense) _expenseEditor?.ResetNew();
        // T1 — تفريغ/افتراضيات عنصر سند القبض يملكها العنصر (RULE-N150).
        if (IsCustomerReceipt) _customerReceiptEditor?.ResetNew();
        // T2 — تفريغ/افتراضيات عنصر سند صرف المورد يملكها العنصر (RULE-N150).
        if (IsSupplierPayment) _supplierPaymentEditor?.ResetNew();
        // T3/T4 — تفريغ/افتراضيات عنصر عكس السند يملكها العنصر (RULE-N150).
        if (IsReversal) ActiveReversalEditor?.ResetNew();
        _ApplyModeState();
    }

    private async void _StartNewEntrySafe()
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _BeginNewEntryAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تجهيز مستند نقدي جديد ({Kind})", _kind);
            clsDialogs.Error("تعذر تجهيز مستند جديد. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تفريغ المحرر لمستند جديد + جلب الرقم التالي + تركيز أول حقل (RULE-N191).</summary>
    private async Task _BeginNewEntryAsync()
    {
        _StartNewEntry();
        await _LoadNextNumberAsync();

        // أول حقل في ترتيب العرض لكل تركيبة (RULE-N191): T5 = التاريخ · غيرها = منتقي الطرف.
        if (IsExpense)
        {
            _expenseEditor?.FocusFirstField();
        }
        else if (IsCustomerReceipt)
        {
            _customerReceiptEditor?.FocusFirstField();
        }
        else if (IsSupplierPayment)
        {
            _supplierPaymentEditor?.FocusFirstField();
        }
        else if (IsReversal && ActiveReversalEditor is not null)
        {
            ActiveReversalEditor.FocusFirstField();
        }
    }

    /// <summary>
    /// بعد تبديل التركيبة في وضع الإضافة: إعادة تحميل مستندات التركيبة الجديدة ثم تفريغ المحرر
    /// لمستند جديد (RULE-N25 — غلاف async void محمي).
    /// </summary>
    private async void _ReloadThenStartNewSafe()
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _LoadDocumentsAsync();
            await _BeginNewEntryAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تبديل نوع المستند في وضع الإضافة ({Kind})", _kind);
            clsDialogs.Error("تعذر تحميل البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    private async Task _LoadNextNumberAsync()
    {
        // T5 — رقم المصروف حقل في عنصر المصروف (RULE-N169…N172).
        if (IsExpense)
        {
            if (_expenseEditor is not null)
                await _expenseEditor.LoadNextNumberAsync();
            return;
        }

        // T1 — رقم السند حقل في عنصر سند القبض (RULE-N169…N172).
        if (IsCustomerReceipt)
        {
            if (_customerReceiptEditor is not null)
                await _customerReceiptEditor.LoadNextNumberAsync();
            return;
        }

        // T2 — رقم السند حقل في عنصر سند صرف المورد (RULE-N169…N172).
        if (IsSupplierPayment)
        {
            if (_supplierPaymentEditor is not null)
                await _supplierPaymentEditor.LoadNextNumberAsync();
            return;
        }

        // T3/T4 — رقم السند حقل في عنصر عكس السند (RULE-N169…N172).
        if (IsReversal && ActiveReversalEditor is not null)
        {
            await ActiveReversalEditor.LoadNextNumberAsync();
        }
    }

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntrySafe();

    /// <summary>
    /// «✏️ تعديل» (T5 فقط — تصميم §9.1): يحوّل المصروف المسودة المحمَّل من عرضٍ للقراءة
    /// إلى تحرير (تفعيل الحقول + زر الحفظ) — بآلة الحالة المركزية نفسها (<c>RULE-N150</c>).
    /// </summary>
    private void btnEdit_Click(object? sender, EventArgs e)
    {
        if (_isSaving || !IsExpense || _mode != EntryMode.Editing) return;
        if (_editId is null || _loadedStatus != StatusDraft || !IsExpenseEditLocked) return;

        // TASK-089 (Pilot T5) — فتح التحرير في عنصر المصروف ثم آلة الحالة المركزية (RULE-N150).
        _expenseEditor!.BeginEdit();
        _ApplyModeState();

        // أول حقل قابل للتحرير في ترتيب العرض (RULE-N191) = التاريخ.
        _expenseEditor.FocusFirstField();
    }

    // الإغلاق يمرّ عبر حارس UnsavedChangesHelper (FormClosing) — لا سؤال مزدوج هنا.
    private void btnClose_Click(object? sender, EventArgs e) => Close();

    // ── الحفظ (التركيبتان القائمتان + العكس) ──────────────────────────────────

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_isSaving || _mode == EntryMode.Browsing) return;

        bool isNew = _mode == EntryMode.Adding;

        if (!isNew && (_loadedStatus != StatusDraft || IsSupplierPayment))
        {
            clsDialogs.Warning(IsExpense
                ? "لا يمكن تعديل مصروف غير مسودة — يمكن تعديل المصروفات المسودة فقط"
                : "لا يمكن حفظ هذا المستند — المستند المُرحَّل يُعكس بمستند عكس.");
            return;
        }

        if (!_ValidateEditor()) return;

        if (!_TryReadDocumentNumber(isNew, out _)) return;

        if (!isNew && !clsDialogs.ConfirmEdit(
                IsExpense
                    ? $"هل تريد حفظ تعديلات المصروف رقم {ExpenseNumberText}؟"
                    : $"هل تريد حفظ تعديلات السند رقم {DocumentNumberText}؟",
                "تأكيد التعديل"))
            return;

        // تأكيد الصرف (T2): الحفظ يُرحّل السند فوراً (R-1) — القيم من عنصر سند الصرف عبر العقد (RULE-N169…N172).
        if (IsSupplierPayment)
        {
            var supplierPaymentEditor = _supplierPaymentEditor!;
            string? linkedInvoiceNo = supplierPaymentEditor.LinkedInvoiceNo;
            string confirmMessage = string.IsNullOrWhiteSpace(linkedInvoiceNo)
                ? $"هل أنت متأكد من حفظ وترحيل سند صرف بمبلغ {clsFormat.Money(supplierPaymentEditor.Amount)} للمورد «{supplierPaymentEditor.PartyDisplay}»؟"
                : $"هل أنت متأكد من حفظ وترحيل سند صرف بمبلغ {clsFormat.Money(supplierPaymentEditor.Amount)} للمورد «{supplierPaymentEditor.PartyDisplay}» مرتبط بفاتورة الشراء رقم {linkedInvoiceNo}؟";

            if (!clsDialogs.Confirm(confirmMessage, "تأكيد حفظ سند الصرف"))
                return;
        }

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        btnSave.Enabled = false;

        try
        {
            // الطلب يبنيه عنصر التركيبة عبر العقد (RULE-N169…N172 — بلا منطق حقول في الشل).
            CashDocumentSaveRequest request = IsExpense
                ? _expenseEditor!.BuildSaveRequest(_editId)
                : IsCustomerReceipt
                ? _customerReceiptEditor!.BuildSaveRequest(_editId)
                : IsSupplierPayment
                ? _supplierPaymentEditor!.BuildSaveRequest(_editId)
                : ActiveReversalEditor!.BuildSaveRequest(_editId);

            // قرار المالك (G8-F3): تحذير رصيد الصندوق السالب قبل أي عملية نقدية فورية —
            // «إضافة» سند الصرف (T2) تُرحَّل فور الحفظ (R-1) فتُخصم من الصندوق الآن.
            if (isNew && IsSupplierPayment
                && !await _ConfirmCashBoxBalanceAllowsAsync(
                    request.CashBoxId, _CashEffect(request.Kind, request.Amount)))
                return;

            var result = isNew
                ? await CashDocumentsService.CreateAsync(request)
                : await CashDocumentsService.UpdateAsync(request);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Warning(result.Error ?? "تعذر حفظ المستند.");
                return;
            }

            clsDialogs.Success(_SaveSuccessMessage(isNew));

            if (IsSupplierPayment)
                EventBus.Publish(new SupplierPaymentChangedMessage(result.Value.Id));

            await _ReloadAndSelectBrowsingAsync(result.Value.Id);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ مستند نقدي ({Kind})", _kind);
            clsDialogs.Error("تعذر حفظ المستند. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    private string _SaveSuccessMessage(bool isNew)
    {
        if (IsSupplierPayment)
            return "تم حفظ وترحيل سند الصرف بنجاح.";

        if (IsExpense)
            return isNew ? "تم حفظ المصروف بنجاح." : "تم تحديث المصروف بنجاح.";

        if (IsReversal)
            return isNew ? "تم حفظ مسودة مستند العكس بنجاح." : "تم تحديث مسودة مستند العكس بنجاح.";

        return isNew ? "تم حفظ سند القبض بنجاح." : "تم تحديث سند القبض بنجاح.";
    }

    /// <summary>قراءة رقم السند (أو رقم المصروف في T5) في وضع الإضافة (رقم صحيح &gt; 0 — والرفض النهائي في الخدمة).</summary>
    private bool _TryReadDocumentNumber(bool isNew, out int? enteredNo)
    {
        // T5 — رقم المصروف في عنصر المصروف (نفس الرسائل والتحقق — RULE-N169…N172).
        if (IsExpense)
            return _expenseEditor!.TryReadDocumentNumber(isNew, out enteredNo);

        // T1 — رقم السند في عنصر سند القبض (نفس الرسائل والتحقق — RULE-N169…N172).
        if (IsCustomerReceipt)
            return _customerReceiptEditor!.TryReadDocumentNumber(isNew, out enteredNo);

        // T2 — رقم السند في عنصر سند صرف المورد (نفس الرسائل والتحقق — RULE-N169…N172).
        if (IsSupplierPayment)
            return _supplierPaymentEditor!.TryReadDocumentNumber(isNew, out enteredNo);

        // T3/T4 — رقم السند في عنصر عكس السند (نفس الرسائل والتحقق — RULE-N169…N172).
        if (IsReversal && ActiveReversalEditor is not null)
            return ActiveReversalEditor.TryReadDocumentNumber(isNew, out enteredNo);

        enteredNo = null;
        return true;
    }

    /// <summary>
    /// تحقق المحرر عبر عقد العنصر المفعّل (RULE-N169…N172): كل عنصر يملك تحقق حقوله بنفسه.
    /// </summary>
    private bool _ValidateEditor()
    {
        // T5 — التحقق كله في عنصر المصروف عبر العقد: الصندوق · البيان · المبلغ > صفر.
        if (IsExpense)
        {
            var failures = _expenseEditor!.Validate();
            return failures.Count == 0;
        }

        // T1 — التحقق كله في عنصر سند القبض عبر العقد: الصندوق · البيان (مفتوح) ·
        // العميل · المبلغ > صفر · الفاتورة المرتبطة وسقفها.
        if (IsCustomerReceipt)
        {
            var failures = _customerReceiptEditor!.Validate();
            return failures.Count == 0;
        }

        // T2 — التحقق كله في عنصر سند صرف المورد عبر العقد: الصندوق · البيان (مفتوح) ·
        // المورد · المبلغ > صفر · الفاتورة المرتبطة وسقفها.
        if (IsSupplierPayment)
        {
            if (_supplierPaymentEditor is null) return false;
            var failures = _supplierPaymentEditor.Validate();
            return failures.Count == 0;
        }

        // T3/T4 — التحقق كله في عنصر عكس السند عبر العقد: الصندوق · الطرف · المبلغ > صفر ·
        // المستند الأصلي والمتبقي القابل للعكس · الفاتورة المرتبطة وسقفها (R-20).
        if (IsReversal)
        {
            var editor = ActiveReversalEditor;
            if (editor is null) return false;
            var failures = editor.Validate();
            return failures.Count == 0;
        }

        return false;
    }

    // ── الترحيل والإلغاء ──────────────────────────────────────────────────────

    private async void btnPost_Click(object? sender, EventArgs e)
    {
        if (_isSaving || IsSupplierPayment) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning("يرجى اختيار سند من القائمة أولاً.");
            return;
        }

        if (_loadedStatus != StatusDraft)
        {
            clsDialogs.Warning(IsExpense ? "فقط المصروفات المسودة يمكن ترحيلها." : "لا يمكن ترحيل السند إلا في حالة مسودة.");
            return;
        }

        // T5 — نص تأكيد المصروف الموحّد: «هل أنت متأكد من ترحيل المصروف رقم "…"؟» (R-11-5).
        string confirmMessage = IsExpense
            ? $"هل أنت متأكد من ترحيل المصروف رقم \"{ExpenseNumberText}\"؟"
            : $"هل تريد ترحيل السند رقم {DocumentNumberText} بمبلغ {clsFormat.Money(ActiveAmountValue)}؟ لا يمكن التراجع بعد الترحيل — التصحيح يكون بعكس السند.";

        if (!clsDialogs.Confirm(confirmMessage, "تأكيد الترحيل"))
            return;

        // قرار المالك (G8-F3): تحذير رصيد الصندوق السالب قبل الترحيل (إشعار/تأكيد — لا منع صلب).
        var documentToPost = _allDocuments.FirstOrDefault(d => d.Id == id);
        if (documentToPost is not null
            && !await _ConfirmCashBoxBalanceAllowsAsync(
                documentToPost.CashBoxId ?? 0, _CashEffect(_kind, documentToPost.Amount)))
            return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        btnPost.Enabled = false;

        try
        {
            var result = await CashDocumentsService.PostAsync(_kind, id);

            if (result.IsSuccess)
            {
                clsDialogs.Success(IsExpense
                    ? "تم ترحيل المصروف بنجاح."
                    : IsReversal ? "تم ترحيل السند بنجاح." : "تم ترحيل سند القبض بنجاح.");
                await _ReloadAndSelectBrowsingAsync(id);
            }
            else
            {
                clsDialogs.Warning(result.Error ?? "لم يتم ترحيل السند.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء ترحيل المستند النقدي ({Kind}) {DocumentId}", _kind, id);
            clsDialogs.Error("تعذر ترحيل السند. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    private string _CancelPostedMessage() => _kind switch
    {
        CashDocumentKind.CustomerReceipt => "لا يمكن إلغاء سند قبض مُرحَّل — يجب عكسه بمستند عكس",
        CashDocumentKind.SupplierPayment => "لا يمكن إلغاء سند صرف مُرحَّل — يجب عكسه بمستند عكس",
        CashDocumentKind.Expense => "لا يمكن إلغاء مصروف مُرحَّل — يجب عكسه بمستند عكس",
        _ => "لا يمكن إلغاء مستند عكس مُرحَّل — المستندات العاكسة لا تُلغى بعد الترحيل."
    };

    private async void btnCancelDocument_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;

        if (_editId is not int id)
        {
            clsDialogs.Warning(IsExpense ? "يرجى اختيار مصروف من القائمة أولاً." : "يرجى اختيار سند من القائمة أولاً.");
            return;
        }

        if (_loadedStatus == StatusCancelled)
        {
            clsDialogs.Warning(IsExpense ? "المصروف ملغي بالفعل." : "السند ملغي بالفعل.");
            return;
        }

        // G8 (RULE-N263): المرحّل ممنوع إلغاؤه — يُعكس بمستند عكس (نفس نص الخدمة).
        if (_loadedStatus == StatusPosted)
        {
            clsDialogs.Warning(_CancelPostedMessage());
            return;
        }

        // T5 — نص تأكيد المصروف الموحّد: «هل أنت متأكد من إلغاء المصروف رقم "…"؟» (R-11-7).
        string confirmMessage = IsExpense
            ? $"هل أنت متأكد من إلغاء المصروف رقم \"{ExpenseNumberText}\"؟"
            : $"هل تريد إلغاء السند رقم {DocumentNumberText}؟";

        if (!clsDialogs.Confirm(confirmMessage, "تأكيد الإلغاء"))
            return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        btnCancelDocument.Enabled = false;

        try
        {
            var result = await CashDocumentsService.CancelAsync(_kind, id);

            if (result.IsSuccess)
            {
                clsDialogs.Success(IsExpense ? "تم إلغاء المصروف بنجاح." : "تم إلغاء المستند بنجاح.");
                if (IsSupplierPayment)
                    EventBus.Publish(new SupplierPaymentChangedMessage(id));

                await _ReloadAndSelectBrowsingAsync(id);
            }
            else
            {
                clsDialogs.Warning(result.Error ?? "لم يتم إلغاء المستند.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إلغاء المستند النقدي ({Kind}) {DocumentId}", _kind, id);
            clsDialogs.Error("تعذر إلغاء المستند. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            _ApplyModeState();
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تحديث تلقائي بعد أي كتابة ناجحة: إعادة قراءة الشبكة + العودة لوضع العرض + تحديد السطر (RULE-N151).</summary>
    private async Task _ReloadAndSelectBrowsingAsync(int documentId)
    {
        await _LoadDocumentsAsync();
        _ResetForm();
        _WidenRangeToInclude(documentId);
        _SelectGridRow(documentId);
    }

    // ── قرار المالك (G8-F3): إشعار رصيد الصندوق السالب ─────────────────────────

    /// <summary>
    /// الأثر النقدي الموقّع على الصندوق لنوع المستند (قرار المالك G8-F3): القبض وعكس الصرف زيادة ·
    /// الصرف والمصروف وعكس القبض خصم — نفس اتجاهات <c>CashMovementCalculator</c>.
    /// </summary>
    private static decimal _CashEffect(CashDocumentKind kind, decimal amount) => kind switch
    {
        CashDocumentKind.CustomerReceipt => amount,
        CashDocumentKind.SupplierPaymentReversal => amount,
        CashDocumentKind.SupplierPayment => -amount,
        CashDocumentKind.CustomerReceiptReversal => -amount,
        CashDocumentKind.Expense => -amount,
        _ => 0m
    };

    /// <summary>
    /// قرار المالك (G8-F3): قبل أي عملية تجعل رصيد الصندوق سالباً يُقرأ الرصيد الحالي (ملخص الصناديق
    /// حتى اليوم — <c>ICashBoxReportDesktopService</c>) ويُحسب الرصيد بعد العملية؛ إن صار سالباً
    /// يظهر تحذير تأكيد (افتراضه «لا») — ولا يُمنع صلباً بعد الموافقة.
    /// فشل قراءة الرصيد لا يحجب العملية (فشل-open — إشعار لا منع).
    /// </summary>
    private async Task<bool> _ConfirmCashBoxBalanceAllowsAsync(int cashBoxId, decimal cashDelta)
    {
        if (cashBoxId <= 0 || cashDelta == 0m) return true;

        decimal currentBalance;
        try
        {
            var summaryResult = await CashBoxReportService.GetCashBoxSummaryAsync(DateTime.Today);
            if (!summaryResult.IsSuccess || summaryResult.Value is null) return true;

            var box = summaryResult.Value.FirstOrDefault(b => b.CashBoxId == cashBoxId);
            if (box is null) return true;

            currentBalance = box.NetBalance;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر قراءة رصيد الصندوق {CashBoxId} لفحص الرصيد السالب", cashBoxId);
            return true;
        }

        decimal afterBalance = currentBalance + cashDelta;
        if (afterBalance >= 0m) return true;

        return clsDialogs.Confirm(
            $"تحذير: رصيد الصندوق بعد هذه العملية سيصبح سالباً (الرصيد الحالي {clsFormat.Money(currentBalance)} · بعد العملية {clsFormat.Money(afterBalance)}) — هل تسمح بالمتابعة؟",
            "تحذير — رصيد الصندوق");
    }

    // ── قائمة السياق (RULE-N23) ───────────────────────────────────────────────

    private async void cmsEdit_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (dgvMain.CurrentRow?.Tag is not int documentId || documentId <= 0) return;

        // Major #4 — حارس التغييرات غير المحفوظة (نفس حارس الشاشة عند التحديث/الإغلاق/تبديل النوع).
        if (!_ConfirmDiscardUnsavedChanges())
        {
            _RestoreLoadedSelection();
            return;
        }

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            await _FillFormAsync(documentId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إعادة تحميل المستند المحدد {DocumentId}", documentId);
            clsDialogs.Error("تعذر تحميل بيانات المستند المحدد. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    private void cmsPost_Click(object? sender, EventArgs e)
    {
        if (btnPost.Enabled) btnPost.PerformClick();
    }

    private void cmsCancelDocument_Click(object? sender, EventArgs e)
    {
        if (btnCancelDocument.Enabled) btnCancelDocument.PerformClick();
    }

    private void cmsRefresh_Click(object? sender, EventArgs e) => btnRefresh.PerformClick();

    /// <summary>
    /// «↩ عكس السند» (R-04-12 — معتمد س-3): على سطر مُرحَّل في T1/T2 فقط — يفتح تركيبة العكس
    /// (T1 ⇒ T3 · T2 ⇒ T4) بوضع الإضافة والمستند الأصلي مختاراً مسبقاً وسقف المبلغ = متبقيه.
    /// </summary>
    private async void cmsReverse_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (IsReversal) return;
        if (_kind is not (CashDocumentKind.CustomerReceipt or CashDocumentKind.SupplierPayment)) return;

        if (dgvMain.CurrentRow?.Tag is not int documentId || documentId <= 0) return;

        var document = _allDocuments.FirstOrDefault(d => d.Id == documentId);
        if (document is null || document.Status != StatusPosted) return;

        if (!_ConfirmDiscardUnsavedChanges())
            return;

        var reversalKind = _kind == CashDocumentKind.CustomerReceipt
            ? CashDocumentKind.CustomerReceiptReversal
            : CashDocumentKind.SupplierPaymentReversal;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            var sourcesResult = await CashDocumentsService.GetReversalSourcesAsync(reversalKind, document.PartyId);

            if (!sourcesResult.IsSuccess || sourcesResult.Value is null)
            {
                clsDialogs.Error(sourcesResult.Error ?? "تعذر التحقق من إمكانية عكس المستند.");
                return;
            }

            var source = sourcesResult.Value.FirstOrDefault(s => s.OriginalId == document.Id);
            if (source is null)
            {
                clsDialogs.Warning("لا يمكن عكس هذا المستند — إما أنه غير مُرحَّل أو استُنفد المبلغ القابل للعكس.");
                return;
            }

            _SwitchKind(reversalKind);
            await _LoadDocumentsAsync();

            _mode = EntryMode.Adding;
            _ApplyModeState();

            // TASK-089 (المرحلة 2-ج — T3/T4) — اختيار الطرف وتطبيق المستند الأصلي ومن يركّز الخطوة التالية
            // (اختيار الفاتورة عند تعدد التخصيصات — R-20 — وإلا زر المستند الأصلي) ملك عنصر العكس عبر العقد.
            var reversalEditor = ActiveReversalEditor;
            if (reversalEditor is not null)
            {
                await reversalEditor.ApplyReversalSourceAsync(document.PartyId, document.PartyName, source);
            }

            _ApplyModeState();
            await _LoadNextNumberAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء بدء عكس المستند {DocumentId}", documentId);
            clsDialogs.Error("تعذر بدء عكس السند. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>القائمة لا تُعرض بلا سطر محدد، وعناصرها تُزامَن مع أزرار الشاشة (RULE-N43).</summary>
    private void cmsRows_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        var row = dgvMain.CurrentRow;

        if (row is null || dgvMain.SelectedRows.Count == 0)
        {
            e.Cancel = true;
            return;
        }

        bool hasDocument = row.Tag is int;
        bool canReverse = false;
        bool reversibleKind = _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.SupplierPayment;

        if (hasDocument && reversibleKind && row.Tag is int rowId)
        {
            var doc = _allDocuments.FirstOrDefault(d => d.Id == rowId);
            canReverse = doc is not null && doc.Status == StatusPosted;
        }

        cmsEdit.Enabled = hasDocument;
        cmsPost.Visible = !IsSupplierPayment;
        cmsPost.Enabled = btnPost.Enabled;
        cmsReverse.Visible = reversibleKind;   // T1/T2 فقط — لا عكس للعاكس ولا للمصروف (T5)
        cmsReverse.Enabled = canReverse;
        cmsCancelDocument.Enabled = btnCancelDocument.Enabled;
        cmsRefresh.Enabled = btnRefresh.Enabled;
    }

    // ── حارس البيانات غير المحفوظة (R-01) ─────────────────────────────────────

    /// <summary>
    /// R-01 — نص تأكيد واحد لحارس «بيانات غير محفوظة»: يُرجع <c>true</c> إن لم توجد تغييرات
    /// أو وافق المستخدم على فقدانها، و<c>false</c> إن رفض (فلا يُمحى ما أدخله).
    /// </summary>
    private bool _ConfirmDiscardUnsavedChanges()
        => !_HasUnsavedChanges() || clsDialogs.Confirm("لديك بيانات غير محفوظة — هل تريد تجاهلها؟");

    private bool _HasUnsavedChanges()
    {
        if (_mode == EntryMode.Browsing) return false;

        // T5 — حارس «بيانات غير محفوظة» للمصروف يقرأ IsDirty من عنصر المصروف (RULE-N169…N172).
        if (IsExpense)
            return _expenseEditor is not null && _expenseEditor.IsDirty;

        // T1 — حارس «بيانات غير محفوظة» لسند القبض يقرأ IsDirty من عنصره (RULE-N169…N172).
        if (IsCustomerReceipt)
            return _customerReceiptEditor is not null && _customerReceiptEditor.IsDirty;

        // T2 — حارس «بيانات غير محفوظة» لسند صرف المورد يقرأ IsDirty من عنصره (RULE-N169…N172).
        if (IsSupplierPayment)
            return _supplierPaymentEditor is not null && _supplierPaymentEditor.IsDirty;

        // T3/T4 — حارس «بيانات غير محفوظة» لعكس السند يقرأ IsDirty من عنصره (RULE-N169…N172).
        if (IsReversal)
            return ActiveReversalEditor is not null && ActiveReversalEditor.IsDirty;

        return false;
    }
}
