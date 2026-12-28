using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Screens.CashDocuments.Controls;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Screens.Purchases.Forms;
using SalesSystem.Desktop.Screens.Sales.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.CashDocuments.Forms;

/// <summary>
/// الشاشة العامة للسندات النقدية (<c>frmCashDocumentsMaster</c> — <c>TASK-084</c> · Stage A محاكاة):
/// النموذج النهائي المعتمد (2026-12-28): شاشة واحدة بخمس تركيبات فعّالة + تركيبة معطّلة، تُختار من
/// مجموعتَي <c>radio</c> مستقلتين — الطرف (عميل | مورد | صندوق) والعملية (قبض | صرف) — كل زوج
/// داخل <c>Panel</c> مستقل فلا تندمج المجموعتان:
/// <list type="bullet">
/// <item><b>T1</b> عميل + قبض = سند قبض عميل (المسار القائم).</item>
/// <item><b>T2</b> مورد + صرف = سند صرف مورد (المسار القائم — يُرحَّل فور الحفظ، بلا زر ترحيل).</item>
/// <item><b>T3</b> عميل + صرف = عكس سند قبض (Stage A).</item>
/// <item><b>T4</b> مورد + قبض = عكس سند صرف (Stage A).</item>
/// <item><b>T5</b> صندوق + صرف = مصروف (المصدر <c>IExpenseDesktopService</c> — الصندوق هو الطرف ولا طريقة دفع).</item>
/// <item><b>T6</b> صندوق + قبض = معطَّل مؤقتاً: يُحوَّل تلقائياً إلى «صرف» وتُعطَّل «قبض» + رسالة ظاهرة.</item>
/// </list>
/// <para>
/// <b>«طرف ثالث (اختياري)» (قرار المالك 2026-12-28):</b> <c>cmbThirdParty</c> ظاهر ومفعَّل دائماً
/// في كل التراكيب — اختياري بلا شرط (حُذف شيك بوكس «ربط طرف ثالث» القديم)؛ قائمة موحّدة
/// عملاء + موردون بصيغة «الاسم (الرقم)»؛ ويُحفظ في <c>ThirdPartyId</c>/<c>ThirdPartyDisplay</c> إن اختير.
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

    // ── الخدمات عبر خصائص مطبوعة النوع (RULE-N03/RULE-N04) ────────────────────
    private ICashDocumentsDesktopService CashDocumentsService => _serviceProvider.GetRequiredService<ICashDocumentsDesktopService>();
    private ICashBoxDesktopService CashBoxService => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private ISalesInvoiceDesktopService SalesInvoiceService => _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>();
    private IPurchaseInvoiceDesktopService PurchaseService => _serviceProvider.GetRequiredService<IPurchaseInvoiceDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    // ── الحالة ────────────────────────────────────────────────────────────────
    /// <summary>التركيبة الحالية (T1…T5) — الافتراضي T1 (عميل + قبض) معتمد س-4.</summary>
    private CashDocumentKind _kind = CashDocumentKind.CustomerReceipt;

    /// <summary>كل مستندات التركيبة الحالية كما وردت من الخدمة (مصدر التصفية والملخّص).</summary>
    private readonly List<CashDocumentDto> _allDocuments = new();

    /// <summary>نتيجة التصفية الحالية — ما تعرضه الشبكة.</summary>
    private List<CashDocumentDto> _filteredDocuments = new();

    /// <summary>قائمة الصناديق النشطة المحمَّلة.</summary>
    private List<CashBoxDto> _cashBoxes = new();

    /// <summary>قائمة المستندات الأصلية القابلة للعكس (تُبنى عند فتح قائمة الاختيار).</summary>
    private readonly List<CashReversalSourceDto> _originalOptions = new();

    /// <summary>خيارات «الطرف الثالث» الموحّدة (عملاء + موردون) — R-12.</summary>
    private readonly List<CashThirdPartyOptionDto> _thirdPartyOptions = new();

    /// <summary>كتم أحداث «الطرف الثالث» أثناء المزامنة البرمجية.</summary>
    private bool _suppressThirdPartyEvents;

    /// <summary>لقطة ربط الطرف الثالث للسند المحمَّل — أساس حارس «بيانات غير محفوظة».</summary>
    private int? _loadedThirdPartyId;

    /// <summary>الطرف المختار — من منتقي العملاء/الموردين (0 = لا اختيار).</summary>
    private int _selectedPartyId;
    private string _selectedPartyName = string.Empty;

    /// <summary>null = لا مستند محمَّل في المحرر.</summary>
    private int? _editId;

    /// <summary>حالة المستند المحمَّل — أساس حظر التعديل/الإلغاء لغير المسودة.</summary>
    private byte _loadedStatus = StatusDraft;
    private string _loadedStatusName = string.Empty;

    // لقطة السند المحمَّل — أساس حارس «بيانات غير محفوظة» (R-01/R-01 إغلاق وتحديث).
    private decimal _loadedAmount;
    private string? _loadedNotes;
    private int? _loadedCashBoxId;
    private byte _loadedPaymentMethod = 1;
    private int? _loadedInvoiceId;
    private int? _loadedOriginalId;
    private int? _loadedRevInvoiceId;
    private DateTime _loadedDate;

    /// <summary>
    /// T5 — المصروف المحمَّل يُفتح أولاً للعرض فقط (نقرة السطر)، وزر «✏️ تعديل» يفتح التحرير
    /// (نفس سلوك شاشة المصروفات القائمة — تصميم §9.0).
    /// </summary>
    private bool _expenseEditLocked;

    /// <summary>الفاتورة المرتبطة المختارة في T1 (مبيعات) وT2 (مشتريات) — نمط «ربط بفاتورة» (TASK-086).</summary>
    private LinkedInvoiceInfo? _selectedInvoice;

    /// <summary>علم داخلي (R-19): نص البيان الحالي تلقائي غير معدَّل يدوياً — يُطفأ عند أول تعديل/حذف يدوي.</summary>
    private bool _notesAuto = true;

    /// <summary>عمق كتم معالجات البيان أثناء الكتابة البرمجية (تحميل مستند · توليد تلقائي · إعادة ضبط).</summary>
    private int _suppressAutoNotes;

    /// <summary>كتم معالجة مجموعة «نوع الربط» أثناء المزامنة البرمجية (الافتراضي «ربط بفاتورة»).</summary>
    private bool _suppressLinkMode;

    /// <summary>المستند الأصلي المختار في T3/T4.</summary>
    private CashReversalSourceDto? _original;

    /// <summary>خيارات فواتير السند الأصلي المخصَّص عليها — «العكس المرتبط بالفاتورة» (R-20 · قرار المالك 2026-12-28).</summary>
    private readonly List<CashReversalInvoiceDto> _revInvoiceOptions = new();

    /// <summary>الفاتورة المختارة للعكس المرتبط (null = لا تخصيص أو لم تُختَر بعد).</summary>
    private CashReversalInvoiceDto? _revInvoice;

    /// <summary>الفاتورة المحفوظة لهذه المسودة استُنفدت بعكوس أخرى (ليست ضمن <see cref="_revInvoiceOptions"/>) — Minor #13.</summary>
    private bool _revInvoiceExhausted;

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

    /// <summary>سقف حقل المبلغ الأصلي من المصمّم — يُستعاد في «إعادة الضبط».</summary>
    private readonly decimal _defaultAmountMaximum;

    /// <summary>الصندوق المختار تلقائياً عند بدء الإضافة — مرجع حارس «تغييرات غير محفوظة» في وضع الإضافة (Minor #14-ب).</summary>
    private int? _addingDefaultCashBoxId;

    private EntryMode _mode = EntryMode.Browsing;

    private const byte StatusDraft = 1;
    private const byte StatusPosted = 2;
    private const byte StatusCancelled = 3;

    private const string DefaultOriginalSummary = "الأصلي: 0.00 — المُعكَس سابقاً: 0.00 — المتبقي القابل للعكس: 0.00";
    private const string DefaultOriginalCount = "عدد العكوس: 0";
    private const string DefaultRevInvoiceCap = "سقف العكس: 0.00";
    private const string RevInvoiceRequiredMessage = "يرجى اختيار الفاتورة المرتبطة بالسند الأصلي.";
    private const string CashBoxReceiptUnavailableMessage = "إيراد نقدي للصندوق — غير متاح حالياً";

    // Minor #2 — سند العكس المحفوظ: الصندوق والمستند الأصلي لا يتغيران بعد الحفظ (نفس قيد BLL/الـMock — RULE-N167).
    private const string ReversalSourceLockedDraftHint =
        "الصندوق/المستند الأصلي غير قابلين للتغيير بعد الحفظ — ألغِ المسودة وأنشئ عكساً جديداً";
    private const string ReversalSourceLockedHint = "الصندوق/المستند الأصلي غير قابلين للتغيير بعد الحفظ";

    // ── خانة «الطرف الثالث» (اختيارية — بلا CheckBox) ─────────────────────────
    private static readonly Point DefaultThirdPartyComboLocation = new(230, 50);
    private static readonly Size DefaultThirdPartyComboSize = new(310, 32);
    private static readonly Point ExpenseThirdPartyComboLocation = new(10, 54);
    private static readonly Size ExpenseThirdPartyComboSize = new(220, 32);
    // T2: صف الفاتورة المرتبطة يشغل يسار الصف 1 ⇒ خانة مستقلة أسفل الصندوق في gbDocument (استثناء §5.4).
    private static readonly Point SupplierPaymentThirdPartyComboLocation = new(230, 306);
    private const int DefaultGbDocumentHeight = 304;
    private const int SupplierPaymentGbDocumentHeight = 344;
    private const int SupplierPaymentFieldsHeight = 350;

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

    /// <summary>
    /// الفاتورة المرتبطة الموحّدة (TASK-086 — T1 مبيعات · T2 مشتريات): <see cref="Remaining"/> هو
    /// المتبقي الفعلي المتاح للتحصيل/السداد، و<see cref="InvoiceNo"/> رقم الفاتورة الظاهر (Q-2 محسوم).
    /// </summary>
    private sealed record LinkedInvoiceInfo(
        int Id,
        int PartyId,
        string PartyName,
        string InvoiceNo,
        DateTime Date,
        decimal Total,
        decimal Paid,
        decimal Remaining,
        byte Status,
        bool IsPurchase);

    private bool IsCustomerParty => _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.CustomerReceiptReversal;
    private bool IsCustomerReceipt => _kind == CashDocumentKind.CustomerReceipt;
    private bool IsReversal => _kind is CashDocumentKind.CustomerReceiptReversal or CashDocumentKind.SupplierPaymentReversal;
    private bool IsSupplierPayment => _kind == CashDocumentKind.SupplierPayment;
    private bool IsExpense => _kind == CashDocumentKind.Expense;

    /// <summary>T5 — قفل العرض للمصروف المحمَّل يأتي من عنصر المصروف عبر العقد (RULE-N169…N172).</summary>
    private bool IsExpenseEditLocked => IsExpense && _expenseEditor is not null
        ? _expenseEditor.IsEditLocked
        : _expenseEditLocked;

    /// <summary>رقم المستند الظاهر لرسائل T5 — من عنصر المصروف لا من حقل الشل المخفي.</summary>
    private string ExpenseNumberText => _expenseEditor?.DocumentNumberText ?? txtExpenseNo.Text;

    /// <summary>رقم السند الظاهر لرسائل T1–T4 — من عنصر سند القبض لـT1 ومن عنصر سند الصرف لـT2 ومن حقل الشل لغيرها.</summary>
    private string DocumentNumberText => IsCustomerReceipt && _customerReceiptEditor is not null
        ? _customerReceiptEditor.DocumentNumberText
        : IsSupplierPayment && _supplierPaymentEditor is not null
            ? _supplierPaymentEditor.DocumentNumberText
            : txtDocumentNo.Text;

    /// <summary>المبلغ الفعّال لرسائل T1 — من عنصر سند القبض، ولغيرها من حقل الشل.</summary>
    private decimal ActiveAmountValue => IsCustomerReceipt && _customerReceiptEditor is not null
        ? _customerReceiptEditor.Amount
        : numAmount.Value;

    /// <summary>التركيبتان اللتان تُعرض فيهما مجموعة «نوع الربط»: T1 (عميل+قبض) وT2 (مورد+صرف) — R-14-2.</summary>
    private bool IsLinkKind => _kind is CashDocumentKind.CustomerReceipt or CashDocumentKind.SupplierPayment;

    /// <summary>نمط «ربط بفاتورة» (الافتراضي في T1/T2).</summary>
    private bool IsLinkInvoiceMode => IsLinkKind && rbLinkInvoice.Checked;

    /// <summary>نمط «مبلغ مفتوح (بدون ربط)» — البيان فيه إلزامي (R-16-2).</summary>
    private bool IsOpenLinkMode => IsLinkKind && rbLinkOpen.Checked;

    /// <summary>حقل رقم المستند الظاهر للتركيبة: «رقم السند» لـT1–T4 · «رقم المصروف» لـT5.</summary>
    private TextBox _NumberBox => IsExpense ? txtExpenseNo : txtDocumentNo;

    // ── مواضع T1–T4 من المصمّم (تُستعاد عند العودة من T5 — RULE-N140) ─────────────
    private static readonly Point DefaultDateLabelLocation = new(897, 174);
    private static readonly Point DefaultDateLocation = new(522, 200);
    private static readonly Size DefaultDateSize = new(452, 32);
    private static readonly Point DefaultCashBoxLabelLocation = new(635, 108);
    private static readonly Point DefaultCashBoxReqLocation = new(610, 108);
    private static readonly Point DefaultCashBoxLocation = new(186, 134);
    private static readonly Size DefaultCashBoxSize = new(550, 32);
    private static readonly Point DefaultCashBoxToggleLocation = new(68, 137);
    private static readonly Point DefaultNotesLabelLocation = new(1340, 235);
    private static readonly Point DefaultNotesLocation = new(54, 261);
    private static readonly Size DefaultNotesSize = new(1388, 38);

    // ── مواضع T5 (ترتيب العرض §5.3: التاريخ ← الصندوق ← «افتراضي» ← المبلغ ← البيان) ──
    private static readonly Point ExpenseDateLabelLocation = new(985, 24);
    private static readonly Point ExpenseDateLocation = new(760, 50);
    private static readonly Size ExpenseDateSize = new(300, 32);
    private static readonly Point ExpenseCashBoxLabelLocation = new(499, 24);
    private static readonly Point ExpenseCashBoxReqLocation = new(477, 24);
    private static readonly Point ExpenseCashBoxLocation = new(360, 50);
    private static readonly Size ExpenseCashBoxSize = new(240, 32);
    private static readonly Point ExpenseCashBoxToggleLocation = new(240, 53);
    private static readonly Point ExpenseNotesLabelLocation = new(1300, 174);
    private static readonly Point ExpenseNotesLocation = new(54, 200);
    private static readonly Size ExpenseNotesSize = new(1388, 60);

    /// <summary>منشئ التصميم — لمصمّم Visual Studio فقط (بلا خدمات DI).</summary>
    private frmCashDocumentsMaster()
    {
        InitializeComponent();
        _defaultAmountMaximum = numAmount.Maximum;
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

        // تصفية افتراضية = هذا الشهر حتى اليوم (RULE-N59) — تُبنى قبل توصيل معالجات القيم.
        _defaultFrom = _StartOfCurrentMonth();
        _defaultTo = DateTime.Today;
        _LoadStatusOptions();
        _BindPaymentMethods();
        _SetDateRange(_defaultFrom, _defaultTo);
        _isInitializing = false;

        // عناصر التركيبة الافتراضية (T1 — عميل + قبض) قبل أول تطبيق لحالة الوضع.
        _ApplyKindLayout();
        _ApplyModeState();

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
        KeyboardHelper.WireButtonDisabledVisual(
            btnSave, btnEdit, btnPost, btnCancelDocument, btnClearFilters,
            btnPickParty, btnPickOriginal, btnPickRevInvoice, btnPickInvoice, btnClearInvoice);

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

        // RULE-N180…N183 — الحقول المطلوبة تُعلَن هنا فقط، والتقييم/الأيقونة/الومضة في البيت الواحد.
        // ترتيب الاستدعاء ملزم: **بعد** WireFocusHighlight (RULE-N183).
        // الطرف ورقم السند والمستند الأصلي رسائلهم تتغيّر بحسب التركيبة ⇒ تُقيَّم في _ValidateEditor
        // بنفس التغذية (errorProvider + clsInputFeedback) — لا رسالة «مطلوب» ثانية في متغيّر محلي.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbCashBox, "يرجى اختيار الصندوق."),
            // البيان إلزامي في T5 (مصروف — R-11-2) وفي «مبلغ مفتوح (بدون ربط)» (T1/T2 — R-16-2 · R-19-4).
            // قاعدة واحدة للحقل نفسه (الـHelper يقبل قاعدة واحدة لكل حقل) ورسالة واحدة معتمدة (TASK-086 §11.4 M-L-2).
            new RequiredField(txtNotes, "بيان العملية مطلوب.", () => IsExpense || IsOpenLinkMode));

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip,
            (numAmount, "المبلغ", LiveTafqeetHelper.ReadMode.Money));

        // الثيم الأخضر آخر كتلة (RULE-N50) — بعد RequiredFieldHelper (RULE-N183) وقبل توصيل التصفية.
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

        // لو أخفته التصفية الحالية (مدى تاريخي أضيق) يُوسَّع المدى ليشمل تاريخ المستند فيظهر السطر (RULE-N151).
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

        await _FillFormAsync(documentId);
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
            _ClearFilterInputs();
            await _LoadLookupsAsync();
            await _LoadDocumentsAsync();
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

    /// <summary>تحميل قائمة الصناديق (النشطة فقط) وخيارات «الطرف الثالث» الموحّدة.</summary>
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

        // R-12 — قائمة موحّدة (عملاء + موردون) بصيغة «الاسم (الرقم)» (RULE-N264).
        var thirdParty = await CashDocumentsService.GetThirdPartyOptionsAsync();

        if (thirdParty.IsSuccess && thirdParty.Value is not null)
        {
            _thirdPartyOptions.Clear();
            _thirdPartyOptions.AddRange(thirdParty.Value);
            _BindThirdPartyOptions();
        }
        else
        {
            clsDialogs.Error(thirdParty.Error ?? "تعذر تحميل قائمة الأطراف.");
        }

        // T5 — عنصر المصروف يملك قوائمه المرجعية (صناديق + طرف ثالث) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_expenseEditor is not null)
            await _expenseEditor.InitializeAsync();

        // T1 — عنصر سند القبض يملك قوائمه المرجعية (صناديق + طرف ثالث) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_customerReceiptEditor is not null)
            await _customerReceiptEditor.InitializeAsync();

        // T2 — عنصر سند صرف المورد يملك قوائمه المرجعية (صناديق + طرف ثالث) ويُعاد تحميلها مع تحميل الشاشة/تحديثها.
        if (_supplierPaymentEditor is not null)
            await _supplierPaymentEditor.InitializeAsync();
    }

    /// <summary>ربط قائمة «الطرف الثالث»: DisplayMember/ValueMember قبل DataSource (قاعدة WinForms).</summary>
    private void _BindThirdPartyOptions()
    {
        cmbThirdParty.DisplayMember = nameof(CashThirdPartyOptionDto.Display);
        cmbThirdParty.ValueMember = nameof(CashThirdPartyOptionDto.Key);
        cmbThirdParty.DataSource = null;
        cmbThirdParty.DataSource = _thirdPartyOptions;
        cmbThirdParty.SelectedIndex = -1;
    }

    /// <summary>الطرف الثالث المختار (اختياري — بلا شرط) — يُرسل ضمن طلب الحفظ إن اختير فقط.</summary>
    private CashThirdPartyOptionDto? _SelectedThirdParty =>
        cmbThirdParty.SelectedItem as CashThirdPartyOptionDto;

    /// <summary>
    /// يعكس الطرف الثالث المحفوظ للمستند المحمَّل إلى الكومبو (RULE-N264 — «الاسم (الرقم)»).
    /// القيمة المحفوظة غير الموجودة في القائمة الحالية (طرف غير نشط مثلاً) تُعرض كما هي بلا فقد.
    /// </summary>
    private void _SetThirdPartySelection(int? thirdPartyId, string? thirdPartyDisplay)
    {
        _suppressThirdPartyEvents = true;
        try
        {
            if (thirdPartyId is not int tpId || tpId <= 0)
            {
                cmbThirdParty.SelectedIndex = -1;
            }
            else
            {
                string? display = string.IsNullOrWhiteSpace(thirdPartyDisplay) ? null : thirdPartyDisplay.Trim();

                var match = _thirdPartyOptions.FirstOrDefault(o => o.Id == tpId
                    && (display is null || string.Equals(o.Display, display, StringComparison.Ordinal)));

                if (match is null)
                {
                    match = new CashThirdPartyOptionDto(0, tpId, false, display ?? $"#{tpId}");
                    _thirdPartyOptions.Add(match);
                    _BindThirdPartyOptions();
                }

                int index = _thirdPartyOptions.IndexOf(match);
                cmbThirdParty.SelectedIndex = index >= 0 ? index : -1;
            }
        }
        finally
        {
            _suppressThirdPartyEvents = false;
        }
    }

    private void cmbThirdParty_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressThirdPartyEvents) return;

        if (cmbThirdParty.SelectedItem is not null)
            errorProvider.SetError(cmbThirdParty, string.Empty);
    }

    /// <summary>
    /// ربط الصناديق عبر البيت الواحد <see cref="DefaultSelectionHelper"/> (RULE-N169/N172):
    /// عرض «الاسم (الرقم) — افتراضي» + ربط مربع «افتراضي».
    /// </summary>
    private async Task _BindCashBoxesAsync()
    {
        await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
            _serviceProvider, chkDefaultCashBox, cmbCashBox, _cashBoxes, isNewDocument: true);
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

    // ── خيارات الحالة وطرق الدفع ───────────────────────────────────────────────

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

    /// <summary>طرق الدفع من البيت الواحد <see cref="DocumentTextHelper.PaymentMethodOptions"/>.</summary>
    private void _BindPaymentMethods()
    {
        cmbPaymentMethod.DisplayMember = "Text";
        cmbPaymentMethod.ValueMember = "Value";
        cmbPaymentMethod.DataSource = DocumentTextHelper.PaymentMethodOptions
            .Select(o => new { o.Value, o.Text })
            .ToList();
        cmbPaymentMethod.SelectedIndex = 0;
    }

    private void _SelectPaymentMethod(byte value)
    {
        byte target = value == 0 ? (byte)1 : value;

        cmbPaymentMethod.SelectedValue = target;
        if (_TryGetSelectedId(cmbPaymentMethod) == target) return;

        for (int i = 0; i < DocumentTextHelper.PaymentMethodOptions.Count; i++)
        {
            if (DocumentTextHelper.PaymentMethodOptions[i].Value != target) continue;
            if (i < cmbPaymentMethod.Items.Count) cmbPaymentMethod.SelectedIndex = i;
            return;
        }

        if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;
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
            _StartNewEntrySafe();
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

    /// <summary>تبديل التركيبة: تحديث الحقول/الأقسام/الأعمدة + تفريغ الشبكة والمحرر (RULE-N150).</summary>
    private void _SwitchKind(CashDocumentKind kind)
    {
        if (_kind == kind) return;

        _kind = kind;
        _allDocuments.Clear();
        _filteredDocuments = new List<CashDocumentDto>();
        _ApplyKindLayout();
        _ResetForm();
    }

    /// <summary>
    /// تطبيق شكل التركيبة الحالية: مجموعتا الـradio · عناوين الطرف والمبلغ والصندوق · إظهار/إخفاء
    /// الأقسام الخاصة (التخصيصات T1 · الفاتورة المرتبطة T2 · المستند الأصلي T3/T4) · أعمدة الشبكة ·
    /// النصوص الإرشادية · ارتفاع لوحة الحقول. وفي T5 تُخفى حقول الطرف وطريقة الدفع ورقم السند
    /// والأقسام الثلاثة، وتظهر حقول المصروف وحدها (تصميم §5.3/§6.4).
    /// </summary>
    private void _ApplyKindLayout()
    {
        _SyncRadios();

        bool customer = IsCustomerParty;
        bool reversal = IsReversal;
        bool supplierPayment = IsSupplierPayment;
        bool expense = IsExpense;

        lblParty.Text = customer ? "العميل:" : "المورد:";
        btnPickParty.Text = customer ? "✅ اختيار عميل" : "✅ اختيار مورد";
        txtSelectedParty.PlaceholderText = customer ? "— اختر عميلاً —" : "— اختر مورداً —";

        gbDocument.Text = _kind switch
        {
            CashDocumentKind.CustomerReceipt => "بيانات سند القبض",
            CashDocumentKind.SupplierPayment => "بيانات سند الصرف",
            CashDocumentKind.CustomerReceiptReversal => "بيانات عكس سند القبض",
            CashDocumentKind.SupplierPaymentReversal => "بيانات عكس سند الصرف",
            _ => "بيانات المصروف"
        };

        lblAmount.Text = reversal ? "مبلغ العكس:" : "المبلغ:";

        // حقول الطرف — مخفية في T5 (المصروف بلا طرف — R-11-9).
        lblParty.Visible = !expense;
        lblPartyReq.Visible = !expense;
        tlpPartyPicker.Visible = !expense;

        // T6 معطّل: «قبض» يُعطَّل عند «صندوق» وتظهر رسالة «غير متاح حالياً» (R-13).
        lblNoPartyHint.Visible = expense;

        // «طرف ثالث (اختياري)» ظاهر دائماً — اختياري بلا CheckBox ولا تفعيل مشروط.
        cmbThirdParty.Visible = true;

        // طريقة الدفع ورقم السند — مخفيان في T5 (يُستبدل رقم السند بـ«رقم المصروف»).
        lblPaymentMethod.Visible = !expense;
        cmbPaymentMethod.Visible = !expense;
        lblDocumentNo.Visible = !expense;
        txtDocumentNo.Visible = !expense;

        // حقول المصروف وحدها (T5 — §5.3): رقم المصروف · صافي المبلغ · الحالة · علامة البيان.
        lblExpenseNo.Visible = expense;
        txtExpenseNo.Visible = expense;
        lblNetTotal.Visible = expense;
        lblNetTotalValue.Visible = expense;
        lblExpenseStatus.Visible = expense;
        lblStatusValue.Visible = expense;
        lblAmountValue.Visible = !expense;
        lblNotes.Text = expense ? "البيان / ملاحظات:" : "البيان:";
        _ApplyFieldsLayout(expense, supplierPayment);

        // TASK-089 (Pilot T5 + المرحلة 2-أ T1) — في T5 يُخفى صندوق حقول الشل ويُظهر عنصر المصروف،
        // وفي T1 يُخفى صندوق حقول الشل ويُظهر عنصر سند القبض في نفس الحاوية (RULE-N134/N140 — نفس
        // المواضع الحرفية في مصمّم العنصر)؛ T2–T4 بلا تغيير.
        gbDocument.Visible = !expense && !IsCustomerReceipt && !IsSupplierPayment;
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

        // مجموعة «نوع الربط» + صف الفاتورة المرتبطة + علامة إلزام البيان (TASK-086 — T1/T2 فقط).
        _ApplyLinkLayout();

        // القسم الخاص بالنوع — T5 بلا أقسام خاصة (§6.4).
        gbOriginalDocument.Visible = reversal;
        _ApplyRevInvoiceVisibility();   // R-20 — صف «الفاتورة (التخصيص)» داخل gbOriginalDocument (T3/T4 فقط)

        // زرّ الترحيل غير موجود في T2 (الحفظ يُرحّل فوراً — R-1) · زرّ «تعديل» في T5 فقط (§9.1).
        btnPost.Visible = !supplierPayment;
        btnEdit.Visible = expense;

        btnCancelDocument.Text = supplierPayment ? "↺ إلغاء السند" : "🚫 إلغاء المستند";
        cmsCancelDocument.Text = btnCancelDocument.Text;
        cmsPost.Visible = !supplierPayment;

        // الشبكة: أعمدة T5 تُخفي الطرف وطريقة الدفع والمستند الأصلي، وعنوان «رقم السند» ⇒ «رقم المصروف».
        // وعمود «طرف ثالث (اختياري)» ظاهر في التراكيب الخمس (جديد 2026-12-28 — §7/§7.1.1).
        colParty.Visible = !expense;
        colThirdParty.Visible = true;
        colPaymentMethod.Visible = !expense;
        colOriginalDocumentNo.Visible = reversal;
        colParty.HeaderText = customer ? "العميل" : "المورد";
        colThirdParty.HeaderText = "طرف ثالث (اختياري)";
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

        // ارتفاع صندوق البيانات: في T2 يزيد صفاً مستقلاً لخانة «الطرف الثالث» (§5.4 — استثناء معلن).
        gbDocument.Height = supplierPayment ? SupplierPaymentGbDocumentHeight : DefaultGbDocumentHeight;

        // ارتفاع لوحة الحقول حسب القسم الظاهر تحتها — الشبكة تأخذ الباقي (Dock = Fill).
        // T1 = 310 (أُلغيت شبكة التخصيص — د‑15 · §6.1) — الشبكة الوحيدة في T1 هي dgvMain.
        // T3/T4 = 468 (ارتفع gbOriginalDocument إلى 150 لصفّ «الفاتورة (التخصيص)» — د‑16 · §6.3.1).
        pnlFields.Height = _kind switch
        {
            CashDocumentKind.CustomerReceipt => 310,
            CashDocumentKind.SupplierPayment => SupplierPaymentFieldsHeight,
            CashDocumentKind.CustomerReceiptReversal => 468,
            CashDocumentKind.SupplierPaymentReversal => 468,
            _ => 310
        };

        pnlContent.PerformLayout();
    }

    /// <summary>
    /// ترتيب أعمدة الشبكة (من اليمين ← اليسار) لكل تركيبة — «الرقم» = <c>Id</c> أولاً (RULE-N254)
    /// و«طرف ثالث (اختياري)» بعد الطرف في T1–T4 وبعد الصندوق في T5 (تصميم §7.1/§7.1.1).
    /// </summary>
    private void _ApplyColumnsOrder(bool expense)
    {
        if (expense)
        {
            colId.DisplayIndex = 0;
            colDocumentNo.DisplayIndex = 1;
            colDate.DisplayIndex = 2;
            colCashBox.DisplayIndex = 3;
            colThirdParty.DisplayIndex = 4;
            colNotes.DisplayIndex = 5;
            colAmount.DisplayIndex = 6;
            colStatus.DisplayIndex = 7;
            colParty.DisplayIndex = 8;
            colPaymentMethod.DisplayIndex = 9;
            colOriginalDocumentNo.DisplayIndex = 10;
            return;
        }

        colId.DisplayIndex = 0;
        colDocumentNo.DisplayIndex = 1;
        colDate.DisplayIndex = 2;
        colParty.DisplayIndex = 3;
        colThirdParty.DisplayIndex = 4;
        colCashBox.DisplayIndex = 5;
        colAmount.DisplayIndex = 6;
        colPaymentMethod.DisplayIndex = 7;
        colStatus.DisplayIndex = 8;
        colOriginalDocumentNo.DisplayIndex = 9;
        colNotes.DisplayIndex = 10;
    }

    /// <summary>
    /// ترتيب حقول <c>gbDocument</c> بصرياً (<c>RULE-N191</c> — <c>Enter</c> يمشي بترتيب العرض):
    /// T1–T4 على مواضع المصمّم حرفياً، وT5 على ترتيب التصميم §5.3
    /// («التاريخ ← الصندوق ← افتراضي ← المبلغ ← البيان») مع <c>TabIndex</c> 0…4 —
    /// وتُستعاد مواضع المصمّم عند العودة إلى T1–T4 (<c>RULE-N140</c>).
    /// </summary>
    private void _ApplyFieldsLayout(bool expense, bool supplierPayment)
    {
        if (expense)
        {
            lblDate.Location = ExpenseDateLabelLocation;
            dtpDate.Location = ExpenseDateLocation;
            dtpDate.Size = ExpenseDateSize;
            lblCashBox.Location = ExpenseCashBoxLabelLocation;
            lblCashBoxReq.Location = ExpenseCashBoxReqLocation;
            cmbCashBox.Location = ExpenseCashBoxLocation;
            cmbCashBox.Size = ExpenseCashBoxSize;
            chkDefaultCashBox.Location = ExpenseCashBoxToggleLocation;
            lblNotes.Location = ExpenseNotesLabelLocation;
            txtNotes.Location = ExpenseNotesLocation;
            txtNotes.Size = ExpenseNotesSize;

            // T5 — خانة «الطرف الثالث» في أعلى gbDocument يساراً (حقول المصروف تبدأ يميناً — §5.3/§5.4).
            cmbThirdParty.Location = ExpenseThirdPartyComboLocation;
            cmbThirdParty.Size = ExpenseThirdPartyComboSize;

            cmbThirdParty.TabIndex = 1;
            dtpDate.TabIndex = 2;
            cmbCashBox.TabIndex = 3;
            chkDefaultCashBox.TabIndex = 4;
            numAmount.TabIndex = 5;
            txtNotes.TabIndex = 6;
            return;
        }

        lblDate.Location = DefaultDateLabelLocation;
        dtpDate.Location = DefaultDateLocation;
        dtpDate.Size = DefaultDateSize;
        lblCashBox.Location = DefaultCashBoxLabelLocation;
        lblCashBoxReq.Location = DefaultCashBoxReqLocation;
        cmbCashBox.Location = DefaultCashBoxLocation;
        cmbCashBox.Size = DefaultCashBoxSize;
        chkDefaultCashBox.Location = DefaultCashBoxToggleLocation;
        lblNotes.Location = DefaultNotesLabelLocation;
        txtNotes.Location = DefaultNotesLocation;
        txtNotes.Size = DefaultNotesSize;

        cmbThirdParty.Location = supplierPayment
            ? SupplierPaymentThirdPartyComboLocation
            : DefaultThirdPartyComboLocation;
        cmbThirdParty.Size = DefaultThirdPartyComboSize;

        if (supplierPayment)
        {
            // T2 — صف الفاتورة المرتبطة يشغل يسار الصف 1 ⇒ خانة «الطرف الثالث» صف مستقل أسفل النص (§5.4).
            btnPickInvoice.TabIndex = 1;
            btnClearInvoice.TabIndex = 2;
            numAmount.TabIndex = 3;
            cmbCashBox.TabIndex = 4;
            chkDefaultCashBox.TabIndex = 5;
            cmbPaymentMethod.TabIndex = 6;
            dtpDate.TabIndex = 7;
            txtDocumentNo.TabIndex = 8;
            txtNotes.TabIndex = 9;
            cmbThirdParty.TabIndex = 10;
            return;
        }

        // T1/T3/T4 — الترتيب (ج) §5.2: «الطرف الثالث» ثم صف الفاتورة (T1 مربوط) ثم المبلغ فالصندوق…
        cmbThirdParty.TabIndex = 2;
        btnPickInvoice.TabIndex = 3;
        btnClearInvoice.TabIndex = 4;
        numAmount.TabIndex = 5;
        cmbCashBox.TabIndex = 6;
        chkDefaultCashBox.TabIndex = 7;
        cmbPaymentMethod.TabIndex = 8;
        dtpDate.TabIndex = 9;
        txtDocumentNo.TabIndex = 10;
        txtNotes.TabIndex = 11;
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

    /// <summary>RULE-N56…N60: تصفية فورية — الحالة + النطاق + الملغاة فقط + الطرف المختار + البحث النصي.</summary>
    private void _ApplyFilter()
    {
        if (_isInitializing) return;

        IEnumerable<CashDocumentDto> query = _allDocuments;

        byte? status = _GetStatusFilter();
        if (status.HasValue)
            query = query.Where(d => d.Status == status.Value);

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;
        if (from > to)
            (from, to) = (to, from);

        query = query.Where(d => d.DocumentDate.Date >= from && d.DocumentDate.Date <= to);

        if (chkOnlyCancelled.Checked)
            query = query.Where(d => d.Status == StatusCancelled);

        // معتمد س-2: الشبكة مرشّحة بالطرف المختار — وفي T5 لا طرف للمصروف فلا ترشيح طرف (R-11-9).
        // وفي T1 الطرف المختار يحمله عنصر سند القبض عبر العقد (RULE-N169…N172).
        int partyFilterId = IsCustomerReceipt && _customerReceiptEditor is not null
            ? _customerReceiptEditor.PartyId
            : IsSupplierPayment && _supplierPaymentEditor is not null
                ? _supplierPaymentEditor.PartyId
                : _selectedPartyId;
        if (!IsExpense && partyFilterId > 0)
            query = query.Where(d => d.PartyId == partyFilterId);

        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
        {
            query = query.Where(d =>
                (d.PartyName ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.PartyDisplay ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                || (d.ThirdPartyDisplay ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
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
                string.IsNullOrWhiteSpace(doc.ThirdPartyDisplay) ? "—" : doc.ThirdPartyDisplay,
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

    private void dgvMain_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (btnSave.Enabled)
        {
            if (IsExpense) _expenseEditor?.FocusFirstField();
            else if (IsCustomerReceipt) _customerReceiptEditor?.FocusFirstField();
            else if (IsSupplierPayment) _supplierPaymentEditor?.FocusFirstField();
            else numAmount.Focus();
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

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        // كتم توليد البيان التلقائي أثناء التحميل: يبقى بيان المستند المحفوظ كما هو (تصميم §14.3).
        _suppressAutoNotes++;
        try
        {
            _editId = doc.Id;
            _loadedStatus = doc.Status;
            _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);
            _loadedAmount = doc.Amount;
            _loadedNotes = doc.Notes;
            _loadedCashBoxId = doc.CashBoxId;
            _loadedPaymentMethod = doc.PaymentMethod;
            _loadedInvoiceId = doc.PurchaseInvoiceId;
            _loadedOriginalId = doc.OriginalDocumentId;
            _loadedRevInvoiceId = doc.ReversalInvoiceId;
            _loadedDate = doc.DocumentDate.Date;
            _loadedThirdPartyId = doc.ThirdPartyId is int tpId && tpId > 0 ? tpId : null;
            _expenseEditLocked = IsExpense;   // T5: المصروف المحمَّل يُفتح للعرض ثم «✏️ تعديل» يفتح التحرير

            // T1 — الفاتورة المرتبطة المحفوظة: أول تخصيص فعّال للسند (R-18-4 — سند ↔ فاتورة واحدة).
            int? linkedSalesInvoiceId = _kind == CashDocumentKind.CustomerReceipt
                ? doc.Applications?.FirstOrDefault(a => a.IsActive)?.SalesInvoiceId
                : null;

            // نوع الربط المحفوظ في T1/T2 (مقفل في التعديل/العرض — §9.2): مربوط إن وُجد ربط، وإلا «مبلغ مفتوح».
            _SetLinkMode(!IsLinkKind || (_kind == CashDocumentKind.SupplierPayment
                ? doc.PurchaseInvoiceId is not null
                : linkedSalesInvoiceId is not null));

            DocumentNumberHelper.ShowStored(_NumberBox, doc.DocumentNo);
            _SetThirdPartySelection(_loadedThirdPartyId, doc.ThirdPartyDisplay);
            dtpDate.Value = doc.DocumentDate.Date;
            _SetSelectedParty(doc.PartyId, doc.PartyName);
            _SelectCashBox(doc.CashBoxId);
            // سقف الحقل من المصمّم لا يكفي لمبلغ محفوظ أكبر: نوسّعه قبل الإسناد بدل قصّه بصمت.
            if (numAmount.Maximum < doc.Amount)
                numAmount.Maximum = doc.Amount;
            numAmount.Value = NumericInputHelper.Clamp(numAmount, doc.Amount);
            SetNotesTextSilently(doc.Notes ?? string.Empty);
            _SelectPaymentMethod(doc.PaymentMethod);
            lblStatusValue.Text = _loadedStatusName;

            // TASK-089 (Pilot T5) — تعبئة عنصر المصروف وقفل عرضه عبر العقد (RULE-N169…N172).
            if (IsExpense)
                await _expenseEditor!.LoadDocumentAsync(doc);

            _SetSelectedInvoice(null);
            _ClearOriginal();

            _mode = EntryMode.Editing;
            _UpdateAmountValue();
            _ApplyModeState();   // تعطيل المحرر قبل أي انتظار

            // الفاتورة المرتبطة (T2 — فاتورة شراء · عرض فقط).
            if (IsSupplierPayment && doc.PurchaseInvoiceId is int invoiceId)
            {
                var invRes = await PurchaseService.GetByIdAsync(invoiceId);

                if (_editId != doc.Id) return;   // سباق النقر السريع بين سطرين

                if (invRes.IsSuccess && invRes.Value is not null)
                {
                    _SetSelectedInvoice(BuildPurchaseLinked(invRes.Value), applyAmount: false);
                }
                else
                {
                    Log.Warning("تعذر تحميل الفاتورة المرتبطة {InvoiceId} لسند الصرف {DocumentId}: {Error}",
                        invoiceId, doc.Id, invRes.Error);
                    _selectedInvoice = null;
                    txtSelectedInvoice.Text = $"فاتورة #{invoiceId}";
                    lblInvoiceDetails.Text = "—";
                }
            }

            // الفاتورة المرتبطة (T1 — فاتورة مبيعات · عرض مسودة قابلة للتحرير).
            if (_kind == CashDocumentKind.CustomerReceipt && linkedSalesInvoiceId is int salesInvoiceId)
            {
                var invRes = await SalesInvoiceService.GetByIdAsync(salesInvoiceId);

                if (_editId != doc.Id) return;

                if (invRes.IsSuccess && invRes.Value is not null)
                {
                    // المتاح = المتبقي الفعّال القادم من القراءة (بعد خصم تخصيصات السندات المرحّلة)
                    // − تخصيصات سندات القبض المسودة الأخرى (تُستبعد تخصيصات السند الجاري تعديله).
                    decimal available = invRes.Value.RemainingAmount
                        - _DraftAppliedToInvoice(salesInvoiceId, excludeReceiptId: doc.Id);
                    _SetSelectedInvoice(BuildSalesLinked(invRes.Value, Math.Max(0m, available)), applyAmount: false);
                }
                else
                {
                    Log.Warning("تعذر تحميل فاتورة المبيعات المرتبطة {InvoiceId} لسند القبض {DocumentId}: {Error}",
                        salesInvoiceId, doc.Id, invRes.Error);
                    _selectedInvoice = null;
                    txtSelectedInvoice.Text = $"فاتورة #{salesInvoiceId}";
                    lblInvoiceDetails.Text = "—";
                }
            }

            // المستند الأصلي (T3/T4).
            if (IsReversal && doc.OriginalDocumentId is int originalId)
            {
                var sourceRes = await CashDocumentsService.GetReversalSourceAsync(_kind, originalId, excludeReversalId: doc.Id);

                if (_editId != doc.Id) return;

                if (sourceRes.IsSuccess && sourceRes.Value is not null)
                {
                    // R-20 — مسودة العكس الجاري تعديلها تُستثنى من المحجوز عند حساب القابل للعكس على الفاتورة.
                    await _ApplyOriginalAsync(sourceRes.Value, applyAmount: false,
                        excludeReversalId: doc.Status == StatusDraft ? doc.Id : null);

                    if (_editId != doc.Id) return;

                    if (numAmount.Value > doc.Amount) numAmount.Value = doc.Amount;

                    // الفاتورة المرتبطة المحفوظة (R-20 — «العكس المرتبط بالفاتورة»).
                    if (doc.ReversalInvoiceId is int revInvoiceId)
                    {
                        var savedInvoice = _revInvoiceOptions.FirstOrDefault(v => v.InvoiceId == revInvoiceId);
                        if (savedInvoice is not null)
                        {
                            _SetRevInvoice(savedInvoice, applyAmount: false);
                        }
                        else if (_revInvoice is null)
                        {
                            // Minor #13 — الفاتورة المحفوظة لم تعد قابلة للعكس (استُنفدت بعكوس أخرى):
                            // تُعرض للعلم بحالة «مستنفدة»، ويمنعها _ValidateEditor برسالة عربية واضحة لها مخرج.
                            _revInvoiceExhausted = true;
                            txtRevInvoice.Text =
                                $"فاتورة رقم {doc.ReversalInvoiceNo ?? revInvoiceId.ToString(CultureInfo.InvariantCulture)} — {_selectedPartyName} — مستنفدة (غير قابلة للعكس)";
                            txtRevInvoiceId.Text = revInvoiceId.ToString(CultureInfo.InvariantCulture);
                            lblRevInvoiceCap.Text = CapText(Math.Max(0m, _original?.ReversibleRemaining ?? 0m));
                            _ApplyRevInvoiceVisibility();
                        }
                    }

                    // Minor #13 — المستنفدة أُسقطت من الاختيار الفعّال ⇒ لا يُعدّ المستند المحمَّل «معدَّلاً» فور تحميله.
                    _loadedRevInvoiceId = _revInvoice?.InvoiceId
                        ?? (_revInvoiceExhausted ? null : doc.ReversalInvoiceId);
                    _ApplyModeState();   // تفعيل/تعطيل btnPickRevInvoice حسب حالة الصف المحمَّل
                }
                else
                {
                    _original = null;
                    _revInvoice = null;
                    _revInvoiceOptions.Clear();
                    txtOriginalNo.Text = doc.OriginalDocumentNo ?? string.Empty;
                    txtOriginalId.Text = originalId.ToString(CultureInfo.InvariantCulture);
                    lblOriginalSummary.Text = "—";
                    lblOriginalCount.Text = DefaultOriginalCount;
                    _ApplyRevInvoiceVisibility();
                    Log.Warning("تعذر تحميل المستند الأصلي {OriginalId} للمستند العاكس {DocumentId}: {Error}",
                        originalId, doc.Id, sourceRes.Error);
                }
            }

            // R-19-3: البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق التركيبة (وإلا فتعديل المستخدم محفوظ).
            _notesAuto = !string.IsNullOrWhiteSpace(_loadedNotes)
                && string.Equals(_loadedNotes.Trim(), _BuildAutoNote(), StringComparison.Ordinal);
        }
        finally
        {
            _suppressAutoNotes--;
        }
    }

    /// <summary>
    /// تحميل مستند T1 في عنصره: حالة الشل (المعرّف/الحالة/الوضع) + نوع الربط في الـradio + حقول العنصر
    /// وربط فاتورة المبيعات المحفوظة (كما كان فرع T1 في <see cref="_ApplyDocumentToEditorAsync"/>).
    /// </summary>
    private async Task _ApplyCustomerReceiptDocumentAsync(CashDocumentDto doc)
    {
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);
        _expenseEditLocked = false;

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
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _editId = doc.Id;
        _loadedStatus = doc.Status;
        _loadedStatusName = doc.StatusName ?? DocumentTextHelper.StatusText(doc.Status);
        _expenseEditLocked = false;

        // نوع الربط المحفوظ في T2 (مقفل في التعديل/العرض — §9.2): مربوط إن وُجد ربط، وإلا «مبلغ مفتوح».
        _SetLinkMode(doc.PurchaseInvoiceId is not null);

        _mode = EntryMode.Editing;
        var loadTask = _supplierPaymentEditor!.LoadDocumentAsync(doc);
        _ApplyModeState();   // تعطيل المحرر قبل أي انتظار
        await loadTask;
    }

    // ── الطرف المختار ─────────────────────────────────────────────────────────

    /// <summary>
    /// يعرض الطرف المختار في الحقل المقروء <c>txtSelectedParty</c> ورقمه في <c>txtPartyId</c> (RULE-N264).
    /// تبديل الطرف يفرّغ الفاتورة المرتبطة والمستند الأصلي — لا يبقى ربط طرف سابق.
    /// </summary>
    private void _SetSelectedParty(int id, string? name)
    {
        if (id > 0)
        {
            if (id != _selectedPartyId)
            {
                _SetSelectedInvoice(null);
                if (IsReversal) _ClearOriginal();
            }

            _selectedPartyId = id;
            _selectedPartyName = string.IsNullOrWhiteSpace(name)
                ? $"{(IsCustomerParty ? "عميل" : "مورد")} #{id}"
                : name.Trim();
        }
        else
        {
            _selectedPartyId = 0;
            _selectedPartyName = string.Empty;
            _SetSelectedInvoice(null);
            if (IsReversal) _ClearOriginal();
        }

        txtSelectedParty.Text = _selectedPartyName;
        txtPartyId.Text = _selectedPartyId > 0
            ? _selectedPartyId.ToString(CultureInfo.InvariantCulture)
            : string.Empty;

        _ApplyFilter();
        _RefreshAutoNotes();   // R-19-3 — طرف جديد = إعادة توليد البيان التلقائي (ما دام لم يُحرَّر يدوياً)
    }

    private void _SelectCashBox(int? cashBoxId)
    {
        // مستند محفوظ: تحرير قفل «افتراضي» أولاً (المربع غير محدد والقائمة مفعّلة) ثم تُعيَّن قيمة المستند.
        chkDefaultCashBox.Checked = false;

        if (cashBoxId is not int id)
        {
            cmbCashBox.SelectedIndex = -1;
            _RefreshAutoNotes();
            return;
        }

        cmbCashBox.SelectedValue = id;

        if (cmbCashBox.SelectedValue is not int selected || selected != id)
            cmbCashBox.SelectedIndex = -1;

        _RefreshAutoNotes();   // T5 — اسم الصندوق جزء من صيغة بيان المصروف (§14.1 صف 5)
    }

    private void _UpdateAmountValue()
    {
        lblAmountValue.Text = clsFormat.Money(numAmount.Value);
        lblNetTotalValue.Text = clsFormat.Money(numAmount.Value);   // T5 — «صافي المبلغ»
    }

    private void numAmount_ValueChanged(object? sender, EventArgs e)
    {
        _UpdateAmountValue();
        _RefreshAutoNotes();   // R-19-3 — تغيّر المبلغ = إعادة توليد البيان التلقائي (ما دام تلقائياً)
    }

    // ── المستند الأصلي (T3/T4) ─────────────────────────────────────────────────

    private void _ClearOriginal()
    {
        _original = null;
        _originalOptions.Clear();
        txtOriginalNo.Clear();
        txtOriginalId.Clear();
        lblOriginalSummary.Text = DefaultOriginalSummary;
        lblOriginalCount.Text = DefaultOriginalCount;
        numAmount.Maximum = _defaultAmountMaximum;
        errorProvider.SetError(btnPickOriginal, string.Empty);
        _ClearRevInvoice();
        _RefreshAutoNotes();
    }

    /// <summary>
    /// R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»: يطبّق السند الأصلي المختار
    /// (القراءة المالية + السقف العام) ثم يجلب فواتير السند الأصلي المخصَّص عليها:
    /// فاتورة واحدة ⇒ تُملأ تلقائياً · أكثر من تخصيص ⇒ الصف ظاهر فارغ + زر «📄 اختيار الفاتورة» ·
    /// بلا تخصيص (مبلغ مفتوح / تخصيص مستنفد) ⇒ الصف مخفي («إخفاء لا تعطيل» — §6.5).
    /// </summary>
    private async Task _ApplyOriginalAsync(
        CashReversalSourceDto source, bool applyAmount = true, int? excludeReversalId = null)
    {
        _original = source;
        _revInvoice = null;
        _revInvoiceExhausted = false;
        _revInvoiceOptions.Clear();

        txtOriginalNo.Text = source.DocumentNo;
        txtOriginalId.Text = source.OriginalId.ToString(CultureInfo.InvariantCulture);
        lblOriginalSummary.Text =
            $"الأصلي: {clsFormat.Money(source.OriginalAmount)}"
            + $" — المُعكَس سابقاً: {clsFormat.Money(source.ReversedAmount)}"
            + $" — المتبقي القابل للعكس: {clsFormat.Money(source.ReversibleRemaining)}";
        lblOriginalCount.Text = $"عدد العكوس: {clsFormat.Number(source.ReversalCount)}";

        // سقف المبلغ العام = المتبقي القابل للعكس من السند الأصلي (R-04-4).
        decimal cap = Math.Max(0m, source.ReversibleRemaining);
        if (numAmount.Value > cap)
            numAmount.Value = cap;
        numAmount.Maximum = cap;
        if (applyAmount && cap > 0m)
            numAmount.Value = cap;

        _UpdateAmountValue();
        errorProvider.SetError(btnPickOriginal, string.Empty);

        var invoiceResult = await CashDocumentsService.GetReversalInvoicesAsync(
            _kind, source.OriginalId, excludeReversalId);

        if (invoiceResult.IsSuccess && invoiceResult.Value is { Count: > 0 })
        {
            _revInvoiceOptions.AddRange(invoiceResult.Value);
            lblRevInvoiceCap.Text = CapText(cap);

            // فاتورة واحدة فقط ⇒ تُختار تلقائياً (لا خيار للمستخدم — يختفي زر الاختيار).
            if (_revInvoiceOptions.Count == 1)
                _SetRevInvoice(_revInvoiceOptions[0], applyAmount);
        }
        else if (!invoiceResult.IsSuccess)
        {
            Log.Warning("تعذر تحميل فواتير المستند الأصلي {OriginalId} للعكس ({Kind}): {Error}",
                source.OriginalId, _kind, invoiceResult.Error);
        }

        _ApplyRevInvoiceVisibility();
        _RefreshAutoNotes();   // R-19 · R-20-7 — صيغة العكس (مع رقم الفاتورة إن اختيرت)
    }

    // ── صف «الفاتورة (التخصيص)» (R-20 · تصميم §6.3.1) ──────────────────────────

    private static string CapText(decimal cap) => $"سقف العكس: {clsFormat.Money(cap)}";

    private void _ClearRevInvoice()
    {
        _revInvoice = null;
        _revInvoiceExhausted = false;
        _revInvoiceOptions.Clear();
        txtRevInvoice.Clear();
        txtRevInvoiceId.Clear();
        lblRevInvoiceCap.Text = DefaultRevInvoiceCap;
        errorProvider.SetError(btnPickRevInvoice, string.Empty);
        _ApplyRevInvoiceVisibility();
    }

    /// <summary>«إخفاء لا تعطيل» (§6.5): الصف يظهر فقط في T3/T4 مع أصل مختار له تخصيص قابل للعكس.</summary>
    private void _ApplyRevInvoiceVisibility()
    {
        // Minor #13 — تُعرض الفاتورة المحفوظة المستنفدة للعلم حتى لو لم يبقَ خيار متاح.
        bool rowVisible = IsReversal && _original is not null
            && (_revInvoiceOptions.Count > 0 || _revInvoiceExhausted);

        lblRevInvoice.Visible = rowVisible;
        lblRevInvoiceReq.Visible = rowVisible;
        txtRevInvoice.Visible = rowVisible;
        txtRevInvoiceId.Visible = rowVisible;
        btnPickRevInvoice.Visible = rowVisible && _revInvoiceOptions.Count > 1;
        lblRevInvoiceCap.Visible = rowVisible;
    }

    /// <summary>
    /// يعرض الفاتورة المختارة في السطر الملخّص: «فاتورة رقم {#} — {الطرف} · المخصّص: {…:N2} · القابل للعكس: {…:N2}»
    /// (<c>{#}</c> = <c>InvoiceNo</c> — Q-2) + رقمها في <c>txtRevInvoiceId</c>، ويضبط السقف الفعّال
    /// = min(متبقي السند الأصلي، القابل للعكس على الفاتورة) — R-20-3.
    /// </summary>
    private void _SetRevInvoice(CashReversalInvoiceDto? invoice, bool applyAmount = true)
    {
        _revInvoice = invoice;
        if (invoice is not null) _revInvoiceExhausted = false;   // اختيار فاتورة متاحة يُبطل حالة «المستنفدة» (Minor #13)

        if (invoice is null)
        {
            txtRevInvoice.Clear();
            txtRevInvoiceId.Clear();
            lblRevInvoiceCap.Text = CapText(Math.Max(0m, _original?.ReversibleRemaining ?? 0m));
            errorProvider.SetError(btnPickRevInvoice, string.Empty);
            _ApplyRevInvoiceVisibility();
            _RefreshAutoNotes();
            return;
        }

        txtRevInvoice.Text =
            $"فاتورة رقم {invoice.InvoiceNo} — {_selectedPartyName}"
            + $" · المخصّص: {clsFormat.Money(invoice.Allocated)}"
            + $" · القابل للعكس: {clsFormat.Money(invoice.Reversible)}";
        txtRevInvoiceId.Text = invoice.InvoiceId.ToString(CultureInfo.InvariantCulture);

        decimal originalCap = Math.Max(0m, _original?.ReversibleRemaining ?? invoice.Reversible);
        decimal cap = Math.Min(originalCap, Math.Max(0m, invoice.Reversible));
        lblRevInvoiceCap.Text = CapText(cap);

        if (applyAmount)
        {
            if (numAmount.Value > cap) numAmount.Value = cap;
            numAmount.Maximum = Math.Max(cap, numAmount.Minimum);
            numAmount.Value = NumericInputHelper.Clamp(numAmount, cap);
            _UpdateAmountValue();
            errorProvider.SetError(numAmount, string.Empty);
        }
        else
        {
            // تحميل مستند محفوظ: لا يُغيَّر المبلغ المحمَّل — السقف يستوعبه للعرض (الحارس في _ValidateEditor).
            decimal safeMax = Math.Max(cap, numAmount.Value);
            if (safeMax >= numAmount.Minimum)
                numAmount.Maximum = safeMax;
        }

        errorProvider.SetError(btnPickRevInvoice, string.Empty);
        _ApplyRevInvoiceVisibility();
        _RefreshAutoNotes();
    }

    /// <summary>«📄 اختيار الفاتورة» — يظهر فقط عند تعدد تخصيصات السند الأصلي (§6.3.1).</summary>
    private void btnPickRevInvoice_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (!IsReversal || _mode == EntryMode.Browsing) return;

        if (_original is null)
        {
            clsDialogs.Warning("يرجى اختيار المستند الأصلي أولاً.");
            btnPickOriginal.Focus();
            return;
        }

        if (_revInvoiceOptions.Count <= 1) return;

        cmsOriginal.Items.Clear();

        foreach (var invoice in _revInvoiceOptions)
        {
            string text =
                $"{invoice.InvoiceNo} — {clsFormat.DateToShort(invoice.InvoiceDate)}"
                + $" — المخصّص: {clsFormat.Money(invoice.Allocated)}"
                + $" — المُعكَس سابقاً: {clsFormat.Money(invoice.Reversed)}"
                + $" — القابل للعكس: {clsFormat.Money(invoice.Reversible)}";
            var item = new ToolStripMenuItem(text) { Tag = invoice };
            item.Click += cmsRevInvoiceItem_Click;
            cmsOriginal.Items.Add(item);
        }

        if (cmsOriginal.Items.Count > 0)
            cmsOriginal.Show(btnPickRevInvoice, new Point(0, btnPickRevInvoice.Height));
    }

    private void cmsRevInvoiceItem_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem { Tag: CashReversalInvoiceDto invoice }) return;

        _SetRevInvoice(invoice);
        _ApplyModeState();

        if (numAmount.Enabled)
        {
            numAmount.Focus();
            numAmount.Select(0, numAmount.Text.Length);
        }
    }

    private async void btnPickOriginal_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (!IsReversal || _mode == EntryMode.Browsing) return;

        if (_selectedPartyId <= 0)
        {
            clsDialogs.Warning(IsCustomerParty ? "يرجى اختيار العميل أولاً." : "يرجى اختيار المورد أولاً.");
            btnPickParty.Focus();
            return;
        }

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
        {
            var result = await CashDocumentsService.GetReversalSourcesAsync(_kind, _selectedPartyId);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل المستندات القابلة للعكس.");
                return;
            }

            if (result.Value.Count == 0)
            {
                clsDialogs.Warning("لا توجد مستندات مُرحَّلة قابلة للعكس لهذا الطرف.");
                return;
            }

            _originalOptions.Clear();
            _originalOptions.AddRange(result.Value);
            _ShowOriginalMenu();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل المستندات الأصلية القابلة للعكس ({Kind})", _kind);
            clsDialogs.Error("تعذر فتح قائمة المستندات الأصلية. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;
        }
    }

    /// <summary>قائمة منسدلة على زر الاختيار — عنصر لكل مستند أصلي: الرقم · التاريخ · المتبقي القابل للعكس.</summary>
    private void _ShowOriginalMenu()
    {
        cmsOriginal.Items.Clear();

        foreach (var source in _originalOptions)
        {
            string text =
                $"{source.DocumentNo} — {clsFormat.DateToShort(source.DocumentDate)} — المتبقي: {clsFormat.Money(source.ReversibleRemaining)}";
            var item = new ToolStripMenuItem(text) { Tag = source };
            item.Click += cmsOriginalItem_Click;
            cmsOriginal.Items.Add(item);
        }

        if (cmsOriginal.Items.Count > 0)
            cmsOriginal.Show(btnPickOriginal, new Point(0, btnPickOriginal.Height));
    }

    private async void cmsOriginalItem_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem { Tag: CashReversalSourceDto source }) return;

        try
        {
            await _ApplyOriginalAsync(source);
            _ApplyModeState();

            // تعدد تخصيصات الأصل ⇒ الخطوة التالية الإلزامية هي اختيار الفاتورة (§6.3.1 حدث 2).
            if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled)
            {
                btnPickRevInvoice.Focus();
            }
            else if (numAmount.Enabled)
            {
                numAmount.Focus();
                numAmount.Select(0, numAmount.Text.Length);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تطبيق المستند الأصلي المختار ({Kind})", _kind);
            clsDialogs.Error("تعذر تطبيق المستند الأصلي المختار. يرجى إعادة المحاولة.");
        }
    }

    // ── الفاتورة المرتبطة (T1 · T2 — «ربط بفاتورة» — TASK-086 §3.1) ───────────

    private static LinkedInvoiceInfo BuildPurchaseLinked(PurchaseInvoiceDto invoice) => new(
        Id: invoice.Id,
        PartyId: invoice.SupplierId,
        PartyName: invoice.SupplierName ?? string.Empty,
        InvoiceNo: invoice.InvoiceNo.ToString(CultureInfo.InvariantCulture),
        Date: invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue),
        Total: invoice.NetTotal,
        Paid: invoice.PaidAmount,
        Remaining: invoice.RemainingAmount,
        Status: invoice.Status,
        IsPurchase: true);

    private static LinkedInvoiceInfo BuildSalesLinked(SalesInvoiceDto invoice, decimal available) => new(
        Id: invoice.Id,
        PartyId: invoice.CustomerId,
        PartyName: invoice.CustomerName ?? string.Empty,
        InvoiceNo: invoice.InvoiceNo.ToString(CultureInfo.InvariantCulture),
        Date: invoice.InvoiceDate,
        Total: invoice.NetTotal,
        Paid: invoice.PaidAmount,
        Remaining: available,
        Status: invoice.Status,
        IsPurchase: false);

    private void _SetSelectedInvoice(LinkedInvoiceInfo? invoice, bool applyAmount = true)
    {
        _selectedInvoice = invoice;

        if (invoice is null)
        {
            txtSelectedInvoice.Clear();
            lblInvoiceDetails.Text = "—";
            errorProvider.SetError(btnPickInvoice, string.Empty);
            numAmount.Maximum = _defaultAmountMaximum;   // إلغاء الربط/التبديل للمفتوح ⇒ السقف العام
            _RefreshAutoNotes();
            return;
        }

        // سطر ملخّص واحد (تصميم §3.1): «فاتورة رقم {#} — {الطرف} · المتبقي: {…:N2}» — {#} = InvoiceNo.
        txtSelectedInvoice.Text =
            $"فاتورة رقم {invoice.InvoiceNo} — {invoice.PartyName} · المتبقي: {clsFormat.Money(invoice.Remaining)}";
        lblInvoiceDetails.Text =
            $"التاريخ: {clsFormat.DateToShort(invoice.Date)}"
            + $" · الإجمالي: {clsFormat.Money(invoice.Total)}"
            + $" · المدفوع: {clsFormat.Money(invoice.Paid)}"
            + $" · المتبقي: {clsFormat.Money(invoice.Remaining)}"
            + $" · الحالة: {DocumentTextHelper.StatusText(invoice.Status)}";

        if (applyAmount)
        {
            // R-15-2/R-15-3: تعبئة المبلغ = المتبقي · السقف = المتبقي (قابل للتعديل لأقل فقط).
            numAmount.Maximum = invoice.Remaining > 0m ? Math.Min(invoice.Remaining, _defaultAmountMaximum) : _defaultAmountMaximum;
            numAmount.Value = NumericInputHelper.Clamp(numAmount, invoice.Remaining);
            _UpdateAmountValue();
            errorProvider.SetError(numAmount, string.Empty);
        }
        else
        {
            // تحميل مستند محفوظ: السقف = المتبقي دون تغيير المبلغ المحمَّل.
            decimal cap = Math.Max(invoice.Remaining, numAmount.Value);
            numAmount.Maximum = Math.Min(cap, _defaultAmountMaximum);
        }

        errorProvider.SetError(btnPickInvoice, string.Empty);
        _RefreshAutoNotes();
    }

    private void btnPickInvoice_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (!IsLinkKind || !IsLinkInvoiceMode) return;
        if (!_CanEditInvoiceLink) return;

        if (_selectedPartyId <= 0)
        {
            clsDialogs.Warning(IsCustomerParty ? "يرجى اختيار العميل أولاً." : "يرجى اختيار المورد أولاً.");
            btnPickParty.Focus();
            return;
        }

        Cursor = Cursors.WaitCursor;
        try
        {
            if (IsSupplierPayment)
                _PickPurchaseInvoice();
            else
                _PickSalesInvoice();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح قائمة اختيار الفاتورة المرتبطة ({Kind})", _kind);
            clsDialogs.Error(IsSupplierPayment
                ? "تعذر فتح قائمة فواتير الشراء. يرجى إعادة المحاولة."
                : "تعذر فتح قائمة فواتير البيع. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>اختيار الفاتورة مسموح في الإضافة، وفي تعديل مسودة T1 (لا تعديل لـT2 — R-1).</summary>
    private bool _CanEditInvoiceLink =>
        _mode == EntryMode.Adding
        || (_mode == EntryMode.Editing && _kind == CashDocumentKind.CustomerReceipt && _loadedStatus == StatusDraft);

    private void _PickPurchaseInvoice()
    {
        using var dialog = _serviceProvider.GetRequiredService<frmPurchaseInvoiceSelection>();
        dialog.ConfigureForSupplierPayment(_selectedPartyId, _selectedPartyName);

        PurchaseInvoiceDto? picked = null;
        dialog.DataBack += (_, value) => picked = value;

        if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } invoice)
            return;

        _SetSelectedInvoice(BuildPurchaseLinked(invoice));
        _ApplyModeState();
        _ApplyLinkLayout();

        numAmount.Focus();
        numAmount.Select(0, numAmount.Text.Length);
    }

    private void _PickSalesInvoice()
    {
        // شاشة اختيار الفاتورة القائمة — تهيئة «تحصيل سند قبض» تقصر القائمة على عميل السند فقط.
        using var dialog = _serviceProvider.GetRequiredService<frmSalesInvoiceSelection>();
        dialog.ConfigureForCustomerReceipt(_selectedPartyId, _selectedPartyName);

        SalesInvoiceDto? picked = null;
        dialog.DataBack += (_, value) => picked = value;

        if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } invoice)
            return;

        if (invoice.CustomerId != _selectedPartyId)
        {
            clsDialogs.Warning("فاتورة المبيعات لا تنتمي إلى عميل سند القبض.");
            return;
        }

        if (invoice.Status != StatusPosted)
        {
            clsDialogs.Warning("لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة");
            return;
        }

        // R-15-4 الدفع المتعدد: المتاح = المتبقي الفعّال القادم من القراءة (بعد خصم تخصيصات السندات المرحّلة)
        // − تخصيصات سندات القبض المسودة الأخرى (تستثني المسودة الجاري تعديلها).
        decimal available = invoice.RemainingAmount - _DraftAppliedToInvoice(invoice.Id, excludeReceiptId: _editId);
        if (available <= 0m)
        {
            clsDialogs.Warning("لا يوجد متبقٍّ على الفاتورة المختارة.");
            return;
        }

        _SetSelectedInvoice(BuildSalesLinked(invoice, available));
        _ApplyModeState();
        _ApplyLinkLayout();

        numAmount.Focus();
        numAmount.Select(0, numAmount.Text.Length);
    }

    private void btnClearInvoice_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;
        if (!IsLinkKind || !IsLinkInvoiceMode) return;
        if (!_CanEditInvoiceLink) return;

        // R-17-2 · Q-3: مسح الفاتورة المختارة وإعادة السقف العام والبيان التلقائي (إن لم يُحرَّر يدوياً).
        _SetSelectedInvoice(null);
        _ApplyModeState();
        _ApplyLinkLayout();

        if (btnPickInvoice.Enabled)
            btnPickInvoice.Focus();
    }

    /// <summary>
    /// إجمالي المبالغ المخصّصة على فاتورة عبر سندات القبض **المسودة** (غير المرحّلة وغير الملغاة) —
    /// التخصيصات المرحّلة تُخصم أصلاً من «المتبقي الفعّال» القادم من قراءة الفاتورة (TASK-086 §16).
    /// </summary>
    private decimal _DraftAppliedToInvoice(int invoiceId, int? excludeReceiptId = null)
    {
        decimal total = 0m;

        foreach (var doc in _allDocuments)
        {
            if (doc.Status != StatusDraft || doc.Applications is null) continue;
            if (excludeReceiptId is int excludedId && doc.Id == excludedId) continue;

            foreach (var app in doc.Applications)
            {
                if (app.SalesInvoiceId == invoiceId && app.IsActive)
                    total += app.AppliedAmount;
            }
        }

        return total;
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

        // «مبلغ مفتوح (بدون ربط)» ⇒ يُلغى ربط الفاتورة ويُرفع السقف ويبقى المبلغ كما أدخله المستخدم (R-14-5 · A-10).
        if (rbLinkOpen.Checked)
            _SetSelectedInvoice(null);

        // T1 — العنصر يبلَّغ بنوع الربط (إظهار/إخفاء صف الفاتورة + علامة البيان) — الـradio ملك الشل (§2.6).
        if (IsCustomerReceipt) _customerReceiptEditor?.SetLinkMode(rbLinkInvoice.Checked);

        // T2 — العنصر يبلَّغ بنوع الربط (إظهار/إخفاء صف الفاتورة + علامة البيان) — الـradio ملك الشل (§2.6).
        if (IsSupplierPayment) _supplierPaymentEditor?.SetLinkMode(rbLinkInvoice.Checked);

        errorProvider.SetError(btnPickInvoice, string.Empty);
        _ApplyLinkLayout();
        _ApplyModeState();
        _RefreshAutoNotes();
    }

    /// <summary>
    /// تطبيق شكل «نوع الربط»: المجموعة ظاهرة في T1/T2 فقط (إخفاء لا تعطيل في الباقي — R-14-2)،
    /// وصف الفاتورة يظهر في «ربط بفاتورة» ويُخفى في «مبلغ مفتوح» (§6.5)، وعلامة البيان الإلزامي «*».
    /// </summary>
    private void _ApplyLinkLayout()
    {
        bool linkKind = IsLinkKind;
        pnlLinkMode.Visible = linkKind;

        bool invoiceRowVisible = linkKind && rbLinkInvoice.Checked;
        lblInvoice.Visible = invoiceRowVisible;
        txtSelectedInvoice.Visible = invoiceRowVisible;
        btnPickInvoice.Visible = invoiceRowVisible;
        btnClearInvoice.Visible = invoiceRowVisible;
        lblInvoiceDetails.Visible = invoiceRowVisible;

        lblNotesReq.Visible = IsExpense || IsOpenLinkMode;
        toolTip.SetToolTip(txtNotes, IsExpense
            ? "بيان المصروف (إلزامي)"
            : IsOpenLinkMode ? "بيان العملية (إلزامي)" : "بيان المستند (اختياري)");
    }

    // ── البيان التلقائي في كل الحالات (R-19 · تصميم §14) ──────────────────────

    /// <summary>كتب نص البيان برمجياً بلا اعتباره تعديلاً يدوياً (RULE-N169 — لا نص صيغة داخل الشاشة).</summary>
    private void SetNotesTextSilently(string text)
    {
        _suppressAutoNotes++;
        try
        {
            if (!string.Equals(txtNotes.Text, text, StringComparison.Ordinal))
                txtNotes.Text = text;
        }
        finally
        {
            _suppressAutoNotes--;
        }
    }

    /// <summary>تعديل يدوي (كتابة/حذف) ⇒ يُطفأ علم التلقائي ولا يُمحى نص المستخدم بعدها أبداً (R-19-2).</summary>
    private void txtNotes_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressAutoNotes > 0) return;
        _notesAuto = false;
    }

    /// <summary>إعادة توليد البيان التلقائي ما دام العلم فعّالاً (R-19-3).</summary>
    private void _RefreshAutoNotes()
    {
        if (_suppressAutoNotes > 0 || !_notesAuto) return;
        SetNotesTextSilently(_BuildAutoNote());
    }

    /// <summary>النص التلقائي المطابق للتركيبة الحالية — الصيغ السبع في البيت الواحد <see cref="AutoNotesHelper"/>.</summary>
    private string _BuildAutoNote()
    {
        decimal amount = numAmount.Value;
        if (amount <= 0m) return string.Empty;

        if (IsExpense)
        {
            string? cashBoxName = (cmbCashBox.SelectedItem as CashBoxOption)?.Name ?? cmbCashBox.Text?.Trim();
            return string.IsNullOrWhiteSpace(cashBoxName)
                ? string.Empty
                : AutoNotesHelper.Expense(cashBoxName, amount);
        }

        if (IsReversal)
        {
            if (_original is null || _selectedPartyId <= 0) return string.Empty;

            // R-20-7 · §14.1.1 (صفّا 8–9): مع فاتورة السند الأصلي تُضاف «الفاتورة {#}» (InvoiceNo) إلى الصيغة.
            string? invoiceNo = _revInvoice?.InvoiceNo;

            return _kind == CashDocumentKind.CustomerReceiptReversal
                ? AutoNotesHelper.ReceiptReversal(_selectedPartyName, amount, _original.DocumentNo, invoiceNo)
                : AutoNotesHelper.PaymentReversal(_selectedPartyName, amount, _original.DocumentNo, invoiceNo);
        }

        if (IsLinkKind)
        {
            if (_selectedPartyId <= 0) return string.Empty;

            string? invoiceNo = IsLinkInvoiceMode && _selectedInvoice is not null
                ? _selectedInvoice.InvoiceNo
                : null;

            return _kind == CashDocumentKind.CustomerReceipt
                ? AutoNotesHelper.CustomerReceipt(_selectedPartyName, amount, invoiceNo)
                : AutoNotesHelper.SupplierPayment(_selectedPartyName, amount, invoiceNo);
        }

        return string.Empty;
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
            RequiredFieldHelper.Clear(this);
            if (IsExpense) _expenseEditor?.ClearValidation();
            if (IsCustomerReceipt) _customerReceiptEditor?.ClearValidation();
            if (IsSupplierPayment) _supplierPaymentEditor?.ClearValidation();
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
        else
            DocumentNumberHelper.SetEditable(_NumberBox, _mode == EntryMode.Adding);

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

        bool editing = _mode == EntryMode.Editing;

        // TASK-086 §15.2: عند الربط بفاتورة يُقفل منتقي الطرف (الطرف يُعبَّأ من الفاتورة — يُفتح بـ«إلغاء الربط»).
        bool linkedToInvoice = IsLinkInvoiceMode && _selectedInvoice is not null;

        // عقد التعديل لا يحمل الطرف ولا التاريخ ⇒ يُقفلان في التعديل (مقيس في القبض).
        // وفي T5 (المصروف) يحمل عقد التعديل التاريخ ⇒ التاريخ يبقى قابلاً للتحرير.
        txtSelectedParty.Enabled = enabled && !editing && !linkedToInvoice;
        btnPickParty.Enabled = enabled && !editing && !linkedToInvoice;
        dtpDate.Enabled = enabled && !(editing && !IsExpense);
        numAmount.Enabled = enabled;
        cmbPaymentMethod.Enabled = enabled;
        txtNotes.Enabled = enabled;

        // Minor #2 — سند العكس المحفوظ: الصندوق والمستند الأصلي مقفولان في التعديل (نفس قيد BLL
        // CashReversalService.UpdateAsync والـMock، وبنفس نصوص الرفض — RULE-N167) مع تلميح موجز.
        bool reversalSourceLocked = editing && IsReversal;
        string reversalLockedHint = _loadedStatus == StatusDraft
            ? ReversalSourceLockedDraftHint
            : ReversalSourceLockedHint;

        // RULE-N169 — حالة مربع «افتراضي» وقائمة الصندوق معاً عبر البيت الواحد DefaultSelectionHelper.
        DefaultSelectionHelper.ApplyToggleEnabled(
            chkDefaultCashBox, cmbCashBox, enabled && !reversalSourceLocked);
        toolTip.SetToolTip(cmbCashBox, reversalSourceLocked
            ? reversalLockedHint
            : "الصندوق الذي يُخصم منه/إليه المبلغ (إلزامي)");

        // الفاتورة المرتبطة (T1 · T2 — نمط «ربط بفاتورة» فقط): بعد اختيار الطرف · والتفريغ بعد وجود ربط.
        bool invoiceLinkActive = enabled && IsLinkInvoiceMode;
        btnPickInvoice.Enabled = invoiceLinkActive && _selectedPartyId > 0;
        btnClearInvoice.Enabled = invoiceLinkActive && _selectedInvoice is not null;

        btnPickOriginal.Enabled = enabled && IsReversal && !reversalSourceLocked;
        toolTip.SetToolTip(btnPickOriginal, reversalSourceLocked
            ? reversalLockedHint
            : "سندات الطرف المُرحّلة التي لها متبقٍّ قابل للعكس");
        btnPickRevInvoice.Enabled = enabled && IsReversal && _original is not null && _revInvoiceOptions.Count > 1;

        // «طرف ثالث (اختياري)» يتبع تفعيل المحرر فقط — بلا شرط CheckBox ولا تفعيل مشروط.
        cmbThirdParty.Enabled = enabled;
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
        numAmount.Maximum = _defaultAmountMaximum;

        // TASK-089 (Pilot T5) — إعادة ضبط عنصر المصروف عبر العقد (ينفّذها متزامنةً).
        if (IsExpense) _ = _expenseEditor?.LoadDocumentAsync(null);

        // TASK-089 (المرحلة 2-أ — T1) — إعادة ضبط عنصر سند القبض عبر العقد (ينفّذها متزامنةً).
        if (IsCustomerReceipt) _ = _customerReceiptEditor?.LoadDocumentAsync(null);

        // TASK-089 (المرحلة 2-ب — T2) — إعادة ضبط عنصر سند صرف المورد عبر العقد (ينفّذها متزامنةً).
        if (IsSupplierPayment) _ = _supplierPaymentEditor?.LoadDocumentAsync(null);

        _editId = null;
        _mode = EntryMode.Browsing;
        _loadedStatus = StatusDraft;
        _loadedStatusName = string.Empty;
        _loadedAmount = 0m;
        _loadedNotes = null;
        _loadedCashBoxId = null;
        _loadedPaymentMethod = 1;
        _loadedInvoiceId = null;
        _loadedOriginalId = null;
        _loadedRevInvoiceId = null;
        _loadedDate = DateTime.Today;
        _loadedThirdPartyId = null;
        _expenseEditLocked = false;

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _SetThirdPartySelection(null, null);
        txtDocumentNo.Clear();
        txtExpenseNo.Clear();
        DocumentNumberHelper.SetEditable(txtDocumentNo, false);
        DocumentNumberHelper.SetEditable(txtExpenseNo, false);
        lblStatusValue.Text = "—";
        dtpDate.Value = DateTime.Today;
        numAmount.Value = 0m;
        SetNotesTextSilently(string.Empty);
        _notesAuto = true;   // إعادة الضبط/جديد: البيان تلقائي من جديد (R-19)
        _SelectPaymentMethod(1);

        _SetSelectedInvoice(null);
        _ClearOriginal();

        // R-14-3: عند فتح T1/T2 (أو العودة إليهما) يعود الافتراضي «ربط بفاتورة».
        _SetLinkMode(true);
        if (IsCustomerReceipt) _customerReceiptEditor?.SetLinkMode(true);
        if (IsSupplierPayment) _supplierPaymentEditor?.SetLinkMode(true);

        _SetSelectedParty(0, null);

        // مستند جديد/إعادة ضبط: حالة «جديد» من آخر ربط عبر البيت الواحد (RULE-N169).
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
        _addingDefaultCashBoxId = _TryGetSelectedId(cmbCashBox);

        _UpdateAmountValue();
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
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox, fieldsEnabled: true);
        _addingDefaultCashBoxId = _TryGetSelectedId(cmbCashBox);
        _ApplyModeState();
        _NumberBox.Clear();
    }

    private async void _StartNewEntrySafe()
    {
        if (_isSaving) return;

        Cursor = Cursors.WaitCursor;
        _isSaving = true;
        try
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
            else
            {
                btnPickParty.Focus();
            }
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

        var result = await CashDocumentsService.GetNextNumberAsync(_kind);

        if (result.IsSuccess && result.Value > 0
            && !_NumberBox.IsDisposed && string.IsNullOrWhiteSpace(_NumberBox.Text))
        {
            _NumberBox.Text = result.Value.ToString(CultureInfo.InvariantCulture);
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
        _expenseEditLocked = false;
        _ApplyModeState();

        // أول حقل قابل للتحرير في ترتيب العرض (RULE-N191) = التاريخ.
        _expenseEditor.FocusFirstField();
    }

    /// <summary>«اختيار العميل/المورد» — يفتح منتقي الطرف المحلول من الحاوية (RULE-N02).</summary>
    private void btnPickParty_Click(object? sender, EventArgs e)
    {
        if (_mode != EntryMode.Adding) return;

        try
        {
            if (IsCustomerParty)
            {
                using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();

                CustomerDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;

                if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } customer)
                    return;

                _SetSelectedParty(customer.Id, customer.Name);
            }
            else
            {
                using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();

                SupplierDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;

                if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } supplier)
                    return;

                _SetSelectedParty(supplier.Id, supplier.Name);
            }

            errorProvider.SetError(txtSelectedParty, string.Empty);
            _ApplyModeState();

            if (IsLinkInvoiceMode)
            {
                // T1/T2 — أول حقل بعد الطرف في ترتيب العرض هو زر اختيار الفاتورة (§5.2).
                btnPickInvoice.Focus();
            }
            else if (IsReversal)
            {
                btnPickOriginal.Focus();
            }
            else
            {
                numAmount.Focus();
                numAmount.Select(0, numAmount.Text.Length);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح منتقي الطرف في شاشة السندات النقدية");
            clsDialogs.Error("تعذر فتح قائمة الاختيار. يرجى إعادة المحاولة.");
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        if (!_ConfirmDiscardUnsavedChanges())
            return;

        Close();
    }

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

        int shellCashBoxId = 0;
        if (!IsExpense && !IsCustomerReceipt && !IsSupplierPayment)
        {
            if (_TryGetSelectedId(cmbCashBox) is not int cashBoxId) return;
            shellCashBoxId = cashBoxId;
        }

        if (!_TryReadDocumentNumber(isNew, out int? enteredNo)) return;

        if (!isNew && !clsDialogs.Confirm(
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
            // T5 (مصروف): الطلب يبنيه عنصر المصروف عبر العقد (RULE-N169…N172 — بلا طرف ولا طريقة دفع).
            // «ربط طرف ثالث» (R-12): حقل توثيقي اختياري لكل التراكيب — يُرسل بمعرّفه الحقيقي ونصّه.
            CashDocumentSaveRequest request = IsExpense
                ? _expenseEditor!.BuildSaveRequest(_editId)
                : IsCustomerReceipt
                ? _customerReceiptEditor!.BuildSaveRequest(_editId)
                : IsSupplierPayment
                ? _supplierPaymentEditor!.BuildSaveRequest(_editId)
                : new CashDocumentSaveRequest(
                    Kind: _kind,
                    Id: _editId,
                    PartyId: _selectedPartyId,
                    CashBoxId: shellCashBoxId,
                    Amount: numAmount.Value,
                    PaymentMethod: _GetSelectedPaymentMethod(),
                    DocumentDate: dtpDate.Value.Date,
                    DocumentNo: enteredNo,
                    Notes: string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
                    PurchaseInvoiceId: IsSupplierPayment && IsLinkInvoiceMode ? _selectedInvoice?.Id : null,
                    OriginalDocumentId: _original?.OriginalId,
                    ThirdPartyId: _SelectedThirdParty?.Id,
                    ThirdPartyDisplay: _SelectedThirdParty?.Display,
                    LinkedInvoiceId: _kind == CashDocumentKind.CustomerReceipt && IsLinkInvoiceMode ? _selectedInvoice?.Id : null,
                    ReversalInvoiceId: IsReversal ? _revInvoice?.InvoiceId : null);

            var result = isNew
                ? await CashDocumentsService.CreateAsync(request)
                : await CashDocumentsService.UpdateAsync(request);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Error(result.Error ?? "تعذر حفظ المستند.");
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

        enteredNo = null;
        TextBox numberBox = _NumberBox;

        if (!isNew)
        {
            errorProvider.SetError(numberBox, string.Empty);
            return true;
        }

        if (IsSupplierPayment && string.IsNullOrWhiteSpace(numberBox.Text))
        {
            const string required = "يرجى إدخال رقم السند.";
            errorProvider.SetError(numberBox, required);
            clsInputFeedback.ShowRejectTooltip(numberBox, required, toolTip);
            clsDialogs.Warning(required);
            numberBox.Focus();
            return false;
        }

        if (!DocumentNumberHelper.TryGetNumber(numberBox, out int number, out string numberError))
        {
            errorProvider.SetError(numberBox, numberError);
            clsInputFeedback.ShowRejectTooltip(numberBox, numberError, toolTip);
            clsDialogs.Warning(numberError);
            numberBox.Focus();
            return false;
        }

        errorProvider.SetError(numberBox, string.Empty);
        enteredNo = number;
        return true;
    }

    /// <summary>
    /// تحقق المحرر: (1) الحقول المطلوبة من البيت الواحد (الصندوق)، (2) الطرف (رسالة بحسب التركيبة)،
    /// (3) قاعدة المال «المبلغ &gt; صفر»، (4) المستند الأصلي والمتبقي القابل للعكس (T3/T4)،
    /// (5) صلاحية الفاتورة المرتبطة وسقف المبلغ (T2).
    /// </summary>
    private bool _ValidateEditor()
    {
        // T5 — التحقق كله في عنصر المصروف عبر العقد (RULE-N169…N172): الصندوق · البيان · المبلغ > صفر.
        if (IsExpense)
        {
            var failures = _expenseEditor!.Validate();
            return failures.Count == 0;
        }

        // T1 — التحقق كله في عنصر سند القبض عبر العقد (RULE-N169…N172): الصندوق · البيان (مفتوح) ·
        // العميل · المبلغ > صفر · الفاتورة المرتبطة وسقفها.
        if (IsCustomerReceipt)
        {
            var failures = _customerReceiptEditor!.Validate();
            return failures.Count == 0;
        }

        // T2 — التحقق كله في عنصر سند صرف المورد عبر العقد (RULE-N169…N172): الصندوق · البيان (مفتوح) ·
        // المورد · المبلغ > صفر · الفاتورة المرتبطة وسقفها.
        if (IsSupplierPayment && _supplierPaymentEditor is not null)
        {
            var failures = _supplierPaymentEditor.Validate();
            return failures.Count == 0;
        }

        bool isValid = RequiredFieldHelper.Validate(this);

        if (!isValid && RequiredFieldHelper.FirstMissing(this) is { } firstMissing)
            firstMissing.Focus();

        if (IsExpense)
        {
            // T5 — المصروف بلا طرف (R-11-9): لا تحقق طرف. والبيان الإلزامي من البيت الواحد RequiredFieldHelper.
            errorProvider.SetError(txtSelectedParty, string.Empty);
        }
        else if (_selectedPartyId <= 0)
        {
            string partyMessage = IsCustomerParty ? "يرجى اختيار العميل." : "يرجى اختيار المورد.";
            errorProvider.SetError(txtSelectedParty, partyMessage);
            clsInputFeedback.ShowRejectTooltip(txtSelectedParty, partyMessage, toolTip);
            if (isValid) btnPickParty.Focus();
            isValid = false;
        }
        else
        {
            errorProvider.SetError(txtSelectedParty, string.Empty);
        }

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

        // المستند الأصلي (T3/T4).
        if (IsReversal)
        {
            if (_original is null)
            {
                const string originalRequired = "يرجى اختيار المستند الأصلي.";
                errorProvider.SetError(btnPickOriginal, originalRequired);
                clsInputFeedback.ShowRejectTooltip(btnPickOriginal, originalRequired, toolTip);
                if (isValid) btnPickOriginal.Focus();
                isValid = false;
            }
            else if (numAmount.Value > _original.ReversibleRemaining)
            {
                string remainingError =
                    $"المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: {clsFormat.Money(_original.ReversibleRemaining)}).";
                errorProvider.SetError(numAmount, remainingError);
                clsInputFeedback.ShowRejectTooltip(numAmount, remainingError, liveTip);
                if (isValid) numAmount.Focus();
                isValid = false;
            }
            else
            {
                errorProvider.SetError(btnPickOriginal, string.Empty);
            }

            // R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»:
            // إن كان للسند الأصلي تخصيص قابل للعكس ⇒ اختيار الفاتورة إلزامي + سقف المخصّص عليها.
            if (_original is not null)
            {
                if (_revInvoiceExhausted && _revInvoice is null)
                {
                    // Minor #13 — الفاتورة المحفوظة استُنفدت بعكوس أخرى: رسالة واضحة ولها مخرج
                    // (اختيار فاتورة أخرى من المتاح · تعديل المبلغ · إلغاء المسودة وإنشاء عكس جديد).
                    string exhaustedError =
                        "الفاتورة المرتبطة بهذا العكس استُنفدت (غير قابلة للعكس) — اختر فاتورة أخرى من المتاح إن وُجدت، أو ألغِ المسودة وأنشئ عكساً جديداً.";
                    errorProvider.SetError(btnPickRevInvoice, exhaustedError);
                    clsInputFeedback.ShowRejectTooltip(btnPickRevInvoice, exhaustedError, toolTip);
                    if (isValid)
                    {
                        if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled) btnPickRevInvoice.Focus();
                        else numAmount.Focus();
                    }
                    isValid = false;
                }
                else if (_revInvoiceOptions.Count > 0 && _revInvoice is null)
                {
                    errorProvider.SetError(btnPickRevInvoice, RevInvoiceRequiredMessage);
                    clsInputFeedback.ShowRejectTooltip(btnPickRevInvoice, RevInvoiceRequiredMessage, toolTip);
                    if (isValid) btnPickRevInvoice.Focus();
                    isValid = false;
                }
                else if (_revInvoice is not null
                    && numAmount.Value <= _original.ReversibleRemaining
                    && numAmount.Value > _revInvoice.Reversible)
                {
                    string invoiceError =
                        $"المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: {clsFormat.Money(_revInvoice.Reversible)}).";
                    errorProvider.SetError(numAmount, invoiceError);
                    clsInputFeedback.ShowRejectTooltip(numAmount, invoiceError, liveTip);
                    if (isValid) numAmount.Focus();
                    isValid = false;
                }
                else
                {
                    errorProvider.SetError(btnPickRevInvoice, string.Empty);
                }
            }
        }

        // الفاتورة المرتبطة (T1 · T2 — نمط «ربط بفاتورة»): اختيار إلزامي (R-15-1) + حارس دفاعي
        // (الطرف/الترحيل) + سقف المبلغ = المتبقي (R-15-3 · R-15-7).
        if (IsLinkKind && IsLinkInvoiceMode)
        {
            if (_selectedInvoice is null)
            {
                const string invoiceRequired = "يرجى اختيار الفاتورة.";
                errorProvider.SetError(btnPickInvoice, invoiceRequired);
                clsInputFeedback.ShowRejectTooltip(btnPickInvoice, invoiceRequired, toolTip);
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
            }
            else if (_selectedInvoice.PartyId != _selectedPartyId)
            {
                clsDialogs.Warning(IsCustomerParty
                    ? "فاتورة المبيعات لا تنتمي إلى عميل سند القبض."
                    : "الفاتورة المرتبطة لا تصلح لهذا المورد أو غير مُرحّلة. يرجى إعادة اختيار الفاتورة.");
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
            }
            else if (_selectedInvoice.Status != StatusPosted)
            {
                clsDialogs.Warning(IsCustomerParty
                    ? "لا يمكن التخصيص إلا لفاتورة مبيعات مرحّلة"
                    : "الفاتورة المرتبطة لا تصلح لهذا المورد أو غير مُرحّلة. يرجى إعادة اختيار الفاتورة.");
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
            }
            else if (numAmount.Value > _selectedInvoice.Remaining)
            {
                // T1 — النص الموحّد (R-15-3) · T2 — النص القائم كما هو.
                string remainingError = IsCustomerParty
                    ? $"المبلغ أكبر من المتبقي في الفاتورة (المتبقي: {clsFormat.Money(_selectedInvoice.Remaining)})."
                    : $"المبلغ أكبر من المتبقي في الفاتورة ({clsFormat.Money(_selectedInvoice.Remaining)}).";
                errorProvider.SetError(numAmount, remainingError);
                clsInputFeedback.ShowRejectTooltip(numAmount, remainingError, liveTip);
                if (isValid) numAmount.Focus();
                isValid = false;
            }
            else
            {
                errorProvider.SetError(btnPickInvoice, string.Empty);
            }
        }

        // «طرف ثالث (اختياري)»: حقل اختياري بلا تحقق إلزامي — يُمسح أي خطأ سابق عليه فقط.
        errorProvider.SetError(cmbThirdParty, string.Empty);

        return isValid;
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
                clsDialogs.Error(result.Error ?? "لم يتم ترحيل السند.");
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
                clsDialogs.Error(result.Error ?? "لم يتم إلغاء المستند.");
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
        _SelectGridRow(documentId);
    }

    // ── قائمة السياق (RULE-N23) ───────────────────────────────────────────────

    private async void cmsEdit_Click(object? sender, EventArgs e)
    {
        if (dgvMain.CurrentRow?.Tag is not int documentId || documentId <= 0) return;

        // Major #4 — حارس التغييرات غير المحفوظة (نفس حارس الشاشة عند التحديث/الإغلاق/تبديل النوع).
        if (!_ConfirmDiscardUnsavedChanges())
        {
            _RestoreLoadedSelection();
            return;
        }

        Cursor = Cursors.WaitCursor;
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
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox, fieldsEnabled: true);
            _ApplyModeState();

            _SetSelectedParty(document.PartyId, document.PartyName);
            await _ApplyOriginalAsync(source);
            _ApplyModeState();

            await _LoadNextNumberAsync();
            if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled)
                btnPickRevInvoice.Focus();   // R-20 — تعدد التخصيصات: اختيار الفاتورة هو الخطوة الإلزامية التالية
            else
                btnPickOriginal.Focus();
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

        if (_mode == EntryMode.Adding)
        {
            return _selectedPartyId > 0
                || numAmount.Value > 0m
                || !string.IsNullOrWhiteSpace(txtNotes.Text)
                || _selectedInvoice is not null
                || _original is not null
                || _SelectedThirdParty is not null
                // Minor #14-ب — الصندوق/التاريخ/طريقة الدفع مقابل القيم الافتراضية التي تُهيّئها «جديد» (بلا إفزاع كاذب).
                || _TryGetSelectedId(cmbCashBox) != _addingDefaultCashBoxId
                || dtpDate.Value.Date != DateTime.Today
                || _GetSelectedPaymentMethod() != 1;
        }

        if (_loadedStatus != StatusDraft || IsSupplierPayment) return false;

        return numAmount.Value != _loadedAmount
            || !string.Equals(txtNotes.Text.Trim(), _loadedNotes ?? string.Empty, StringComparison.Ordinal)
            || _TryGetSelectedId(cmbCashBox) != _loadedCashBoxId
            || (!IsExpense && _GetSelectedPaymentMethod() != _loadedPaymentMethod)
            || (IsExpense && dtpDate.Value.Date != _loadedDate.Date)
            || _selectedInvoice?.Id != _loadedInvoiceId
            || _original?.OriginalId != _loadedOriginalId
            || _revInvoice?.InvoiceId != _loadedRevInvoiceId
            || _SelectedThirdParty?.Id != _loadedThirdPartyId;
    }

    // ── أدوات ─────────────────────────────────────────────────────────────────

    /// <summary>معرّف العنصر المختار في قائمة منسدلة (بلا تحويل صريح قد يرمي على معرّف <c>short</c>).</summary>
    private static int? _TryGetSelectedId(ComboBox combo) => combo.SelectedValue switch
    {
        int id => id > 0 ? id : null,
        short shortId => shortId > 0 ? shortId : null,
        byte byteId => byteId > 0 ? byteId : null,
        long longId when longId is > 0 and <= int.MaxValue => (int)longId,
        _ => null
    };

    private void gbFilter_Enter(object sender, EventArgs e)
    {

    }

    private void gbDocument_Enter(object sender, EventArgs e)
    {

    }
}
