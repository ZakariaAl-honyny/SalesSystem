using Serilog;
using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.Common.Enums;
using SalesSystem.Desktop.Controls.Common;
using SalesSystem.Desktop.Models;

using System.ComponentModel;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Printing;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Products.Forms;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Screens.Sales.Forms;

public partial class frmAddUpdateSalesInvoice : Form
{
    // ── DI ───────────────────────────────────────────────────────────
    private readonly IServiceProvider _serviceProvider;

    // ── Data ─────────────────────────────────────────────────────────
    private SalesInvoiceDto? _invoice;
    private BindingList<InvoiceLineItem> _lines = new();
    private Dictionary<int, List<ProductUnitDto>> _productUnitsCache = new();
    private List<CashBoxDto> _cashBoxes = new();
    private bool _isUpdating;
    private Guid? _editingLineKey = null;
    private InvoiceLineItem? _editingOriginalItem = null;
    private bool _suppressUnitPrice;                 // يمنع معالج تغيير الوحدة من مسح/تغيير سعر السطر أثناء التعبئة البرمجية
    private bool _isFillingUnitPriceChoices;         // حارس التعبئة البرمجية لقيم كومبو السعر (لا يُغيّر السعر المحفوظ أثناء التعبئة)
    private bool _inlineGridEditingEnabled = true;   // السماح بالتحرير المباشر داخل dgvItems (الافتراضي: مسموح)

    // ── تاريخ انتهاء السطر — يُقرأ تلقائياً من «هل الصنف ينتهي؟» المحفوظ في بيانات الصنف (RULE-N217) ──
    /// <summary>
    /// كاش «هل الصنف ينتهي؟» (<c>ProductDto.TrackExpiry</c>) لكل معرّف صنف — يُقرأ مرة واحدة عند الحاجة.
    /// فشل القراءة لا يُسجَّل «لا ينتهي» بل حالة «غير معروفة» في <see cref="_unknownTrackExpiry"/> (A-3).
    /// </summary>
    private readonly Dictionary<int, bool> _trackExpiryByProduct = new();

    /// <summary>حالة «هل الصنف ينتهي؟ غير معروفة» (A-3): فشل قراءة الصنف — يُترك حقل الانتهاء مفعّلاً والحكم للخدمة.</summary>
    private readonly HashSet<int> _unknownTrackExpiry = new();

    /// <summary>هل صنف لوحة الإدخال الحالي مسجَّل «ينتهي؟ = نعم»؟</summary>
    private bool _entryTracksExpiry;

    /// <summary>
    /// هل لمس المستخدم منتقي تاريخ الانتهاء يدوياً في السطر الحالي؟ يُرفع في
    /// <see cref="dtpLineExpiry_ValueChanged"/> ويُصفَّر عند بدء سطر/تعديل سطر (تعبئة برمجية) —
    /// في حالة «ينتهي؟ غير معروفة» (A-3) تُقدَّم قيمة المستخدم على تاريخ السطر المحفوظ.
    /// </summary>
    private bool _expiryDateTouched;

    /// <summary>حارس «حفظ جارٍ» (G6-F3 M3): يمنع تكرار الحفظ عبر F12 / Ctrl+S / Ctrl+Enter خلال الـawait.</summary>
    private bool _isSaving;

    // ── رصيد المستودع الحالي بالوحدات الأساسية (productId → qty) ──
    private readonly Dictionary<int, decimal> _warehouseStockBase = new();
    private int _warehouseStockForWarehouseId = -1;   // -1 = غير محمّل
    private bool _warehouseStockAvailable;            // false = تعذّر التحقق ⇒ اسمح

    // ── Task 1/2/3/4 state ───────────────────────────────────────────
    private int _stockLookupToken;                // حارس التسابق (race guard) لاستعلام المخزون
    private int _expiryLookupToken;               // حارس التسابق (race guard) لاستعلام أقرب تاريخ انتهاء

    // ── حالة تحرير الشبكة المباشر (snapshot كامل + حارس إعادة دخول) ──
    private Guid? _gridEditLineKey;
    private InvoiceLineItem? _gridEditSnapshot;
    private bool _isApplyingGridEdit;

    // ── وضع المستند (TASK-017) — الشاشة نفسها لفاتورة البيع ومرتجع البيع ──
    private SalesDocumentMode _documentMode = SalesDocumentMode.Sale;
    private bool _documentStarted;                // هل بدأ المستخدم مستنداً (زر «فاتورة جديدة») أو حُمِّل مستند محفوظ؟ false = وضع العرض (RULE-N149)
    private SalesReturnDto? _returnDoc;           // المرتجع المحمَّل/المُنشأ في وضع المرتجع
    private int? _createdReturnId;                // يمنع إنشاء مرتجع ثانٍ عند إعادة محاولة الترحيل
    private bool _isApplyingMode;                 // حارس إعادة الدخول على معالجات زرّي الوضع

    // ── أنواع الدفع الثلاثة (TASK-069) — نقدي · آجل · مختلط ──
    private SalesSystem.DTO.Enums.PaymentType _lastPaymentType = SalesSystem.DTO.Enums.PaymentType.Cash;
    private bool _suppressPaymentTypeEvents;      // حارس عدم إعادة الدخول على معالجات نوع الدفع/المدفوع
    private bool _autoConvertedCreditToMixed;     // «مختلط» الحالي نتج تلقائياً من «آجل» لا اختياراً يدوياً

    // ── مرجع الفاتورة الأصلية في وضع المرتجع (F-10-1) — معرّف الفاتورة والعميل ومعرّف كل بند أصلي،
    //    مربوطة بـ LineKey (لا بالفهرس) فتبقى صحيحة بعد الحذف/إعادة الترتيب/تحرير السطر نفسه.
    private int? _sourceInvoiceId;
    private int? _sourceCustomerId;
    private readonly Dictionary<Guid, (int LineId, int ProductId)> _sourceLines = new();

    // ── العميل المختار (نمط «حقل قراءة + زر اختيار»): مصدر الحقيقة للحفظ والتحقق ──
    //    يُملأ عبر _SetSelectedCustomer فقط (زر اختيار · ربط مستند · تصفير نموذج).
    private int _selectedCustomerId;
    private string _selectedCustomerName = string.Empty;
    private int _defaultCashCustomerId;   // معرّف العميل النقدي الافتراضي من الإعدادات (0 = غير متاح ⇒ السلوك القديم)

    // ── البيان التلقائي (TASK-087 — الموجة 2 · البيت الواحد AutoNotesHelper · RULE-N169/N172) ──
    /// <summary>
    /// هل نصّ <c>txtNotes</c> ما زال مولَّداً من سياق المستند (الوضع + العميل + عدد الأصناف + الإجمالي)؟
    /// يبقى <c>true</c> حتى يحرّره المستخدم يدوياً (كتابة/حذف) فلا يُمحى تعديله بعدها أبداً.
    /// </summary>
    private bool _notesAuto = true;

    /// <summary>يُكتَم أثناء الإسناد البرمجي للنص التلقائي فلا يُعدّ تعديلاً يدوياً (نمط الموجة 1).</summary>
    private int _suppressAutoNotes;

    // ── حارس الإغلاق مع بيانات غير محفوظة (RULE-N25 · بيت UnsavedChangesHelper) ──
    /// <summary>بصمة حالة المستند بعد آخر تحميل/حفظ/تصفير — يقارنها <see cref="HasUnsavedChanges"/>.</summary>
    private string _savedSignature = string.Empty;

    /// <summary>وضع المستند الحالي — يقرأه المستدعي عند الحاجة (TASK-017).</summary>
    public SalesDocumentMode DocumentMode => _documentMode;

    /// <summary>
    /// المستند مقفل للتحرير:
    /// فاتورة بيع ⇒ مرتّحلة/ملغاة (السلوك القائم حرفياً)،
    /// مرتجع بيع ⇒ أي مرتجع محفوظ (العقد بلا <c>UpdateAsync</c> فلا تحرير بعد الإنشاء).
    /// </summary>
    private bool IsLocked => _documentMode == SalesDocumentMode.SaleReturn
        ? _returnDoc != null
        : _invoice != null && _invoice.Status is 2 or 3;

    /// <summary>
    /// هل بيانات المستند قابلة للتحرير؟ فاتورة البيع: جديدة أو مسودة. المرتجع: جديد فقط.
    /// </summary>
    private bool IsEditable => _documentMode == SalesDocumentMode.SaleReturn
        ? _returnDoc == null
        : _invoice == null || _invoice.Status == (byte)InvoiceStatus.Draft;

    // ── حارس الإغلاق مع بيانات غير محفوظة (RULE-N25 · RULE-N169…N172) ──
    /// <summary>
    /// بصمة نصية مختصرة لكل ما قد يفقده المستخدم عند الإغلاق (رأس المستند + السطور) —
    /// **لا تشمل رقم المستند** لأنه يُملأ لا-متزامن عند «جديد» فيولّد «متسخاً» كاذباً.
    /// </summary>
    private string BuildDraftSignature()
    {
        var sb = new StringBuilder();
        sb.Append(_documentMode).Append('|')
          .Append(_sourceInvoiceId?.ToString() ?? string.Empty).Append('|')
          .Append(_selectedCustomerId).Append('|')
          .Append(cmbWarehouse.SelectedValue?.ToString() ?? string.Empty).Append('|')
          .Append(dtpDate.Value.Date.ToString("yyyyMMdd")).Append('|')
          .Append(SelectedPaymentType).Append('|')
          .Append(cmbCashBox.SelectedValue?.ToString() ?? string.Empty).Append('|')
          .Append(cmbDiscountType.SelectedIndex).Append('|')
          .Append(numInvoiceDiscount.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
          .Append(txtPaid.DecimalValue.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
          .Append(txtExpenses.Text).Append('|')
          .Append(txtNotes.Text.Trim());

        foreach (var line in _lines.Where(l => l.ProductId > 0))
        {
            sb.Append("||")
              .Append(line.ProductId).Append('|')
              .Append(line.ProductUnitId).Append('|')
              .Append(line.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
              .Append(line.UnitPrice.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
              .Append(line.DiscountAmount.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
              .Append(line.ExpiryDate?.Date.ToString("yyyyMMdd") ?? string.Empty);
        }

        return sb.ToString();
    }

    /// <summary>يحفظ البصمة الحالية خطَّ أساس: يُستدعى بعد كل تحميل/ربط/تصفير/حفظ ناجح.</summary>
    private void CaptureSavedSignature() => _savedSignature = BuildDraftSignature();

    /// <summary>هل يوجد ما يُفقد عند الإغلاق؟ (مستند قابل للتحرير + تعديل غير محفوظ أو سطر/إدخال قيد التحرير).</summary>
    private bool HasUnsavedChanges()
        => IsEditable && (_editingLineKey.HasValue
            || cmbUnit.Tag != null                                  // صنف محمَّل في لوحة الإدخال ولم يُضَف بعد
            || !string.IsNullOrWhiteSpace(txtBarcode.Text)          // باركود نصف مُدخل في لوحة الإدخال
            || !string.Equals(BuildDraftSignature(), _savedSignature, StringComparison.Ordinal));

    // ── Lazy Service Accessors ──────────────────────────────────────
    private ISalesInvoiceDesktopService _salesApi => _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>();
    private ISalesReturnDesktopService _returnApi => _serviceProvider.GetRequiredService<ISalesReturnDesktopService>();
    private IProductDesktopService _productApi => _serviceProvider.GetRequiredService<IProductDesktopService>();
    private IWarehouseDesktopService _warehouseApi => _serviceProvider.GetRequiredService<IWarehouseDesktopService>();
    private IInvoicePrinter _invoicePrinter => _serviceProvider.GetRequiredService<IInvoicePrinter>();
    private IReceiptPrinter _receiptPrinter => _serviceProvider.GetRequiredService<IReceiptPrinter>();
    private ISettingsDesktopService _settingsApi => _serviceProvider.GetRequiredService<ISettingsDesktopService>();
    private IInventoryDesktopService _inventoryApi => _serviceProvider.GetRequiredService<IInventoryDesktopService>();
    private IInventoryBatchDesktopService _inventoryBatchApi => _serviceProvider.GetRequiredService<IInventoryBatchDesktopService>();
    private ICashBoxDesktopService _cashBoxApi => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private IDocumentSequenceDesktopService _documentSequenceApi => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    /// <summary>مفتاح تسلسل المستند الحالي (D-08): فاتورة بيع أو مرتجع بيع حسب الوضع.</summary>
    private string CurrentSequenceKey => _documentMode == SalesDocumentMode.SaleReturn
        ? DocumentSequenceKeys.SalesReturn
        : DocumentSequenceKeys.SalesInvoice;

    // ═════════════════════════════════════════════════════════════════
    //  CONSTRUCTOR
    // ═════════════════════════════════════════════════════════════════

    public frmAddUpdateSalesInvoice(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        KeyPreview = true;
        KeyDown += frmAddUpdateSalesInvoice_KeyDown;

        // RULE-N193 — معالجات الشاشة تُوصَّل **قبل** توصيل Enter (RULE-N191): المعالج الخاص بالحقل
        // (باركود RULE-N42 · كمية/سعر/خصم · تاريخ انتهاء) يستهلك Enter ويُعلن e.Handled، فيرى محرّك
        // التنقل الحقل مستهلكاً ولا ينقل التركيز أيضاً (وإلا نُفِّذ الأمران بضغطة واحدة). الأولوية للأول.
        WireEvents();

        // تنقل لوحة المفاتيح الموحّد (RULE-N40…RULE-N47).
        // RULE-N191 — Enter داخل رأس الفاتورة (gbInvoiceInfo) يمشي بترتيب العرض حقلاً بحقل، وبعد آخر
        // حقل يُركِّز زر الوضع (حفظ كمسودة) بلا تنفيذ. حقول لوحة الإدخال (pnlEntry) وشبكة الأصناف
        // خارج النطاق فتبقى على سلوكها: Enter = بحث باركود/إدخال سطر (RULE-N42 / RULE-N22a).
        KeyboardHelper.WireEnterAsTab(gbInvoiceInfo, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));   // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                    // RULE-N45 — أسهم RTL

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + رسالة عربية + ومضة رفض تعود
        // إلى لون المصمّم تلقائياً. إلزامي: **بعد** WireFocusHighlight (ترتيب Leave يحسم مَن يرسم
        // الخلفية أخيراً) و**قبل** الثيم. الشاشة تُعلن قواعدها فقط — لا أيقونة ولا لون هنا.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtSelectedCustomer, "البيع الآجل أو المختلط يتطلب اختيار عميل",
                When: () => _documentMode == SalesDocumentMode.Sale
                    && (rbtnPaymentTypeCredit.Checked || rbtnPaymentTypeMixed.Checked)),
            new RequiredField(cmbWarehouse, "يجب اختيار المستودع"));

        ApplyUiTheme();          // RULE-N50 — ينتهي بالثيم الأخضر حصراً
        ApplyGridBehaviour();    // RULE-N22a/N52 — سلوك شبكة السطور تعلنه الشاشة

        // RULE-N43 — آلة حالة الأزرار (بعد تثبيت ألوان المصمّم ليسجّل اللون السليم للاستعادة).
        KeyboardHelper.WireButtonDisabledVisual(
            btnSaveDraft, btnPost, btnCancelInvoice, btnCancelLine,
            btnAddLine, btnEditRow, btnDeleteRow, btnRefreshCatalog, btnToggleGridEdit, btnPrintA4, btnPrintReceipt,
            btnPickInvoice, btnPickCustomer);

        // RULE-N47 — اختصارات الشاشة (F4 = حفظ وترحيل ولا يُسحب من حقول الإدخال ولا الشبكة؛
        // منتقي الأصناف على F3 في ProcessCmdKey — ولا معالج F4 لحقل الباركود بعد استهلاك ProductEntryHelper).
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),          // جديد
            (Keys.F4, HandlePostShortcut),                   // حفظ وترحيل
            (Keys.F5, () => btnRefreshCatalog.PerformClick()),// تحديث بيانات الأصناف
            (Keys.Delete, HandleCancelInvoiceShortcut),       // إلغاء الفاتورة
            (Keys.Escape, HandleEscapeShortcut));             // خروج

        // RULE-N147 — Enter = الزر الأساسي للوضع الحالي (داخل حقل إدخال = الحقل التالي — RULE-N40،
        // وداخل شبكة الأصناف يبقى Enter لإدخال السطر — RULE-N22a).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        _SyncAcceptButton();   // الزر الافتراضي الابتدائي = الزر الأساسي الحالي

        dgvItems.AutoGenerateColumns = false;
        dgvItems.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvItems.DataSource = _lines;

        // ترتيب أعمدة التحرير الآمنة داخل الشبكة (وحدة, كمية, سعر, خصم)
        // الباركود وتاريخ الانتهاء للقراءة فقط داخل الشبكة — يُعدَّلان من لوحة الإدخال + زر «تعديل».
        EditableDgvColumns = new[]
        {
            colUnit.Index, colQuantity.Index, colUnitPrice.Index, colDiscount.Index
        };

        // Enable DoubleBuffered for flicker-free rendering
        typeof(DataGridView).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(dgvItems, true, null);

        // ISS-068 — لا إغلاق (X/Alt+F4) أثناء الحفظ (_isSaving): يُلغى الإغلاق صامتاً قبل حوار
        // UnsavedChangesHelper — ترتيب الاشتراك مقصود (الحارس قبل Attach، وAttach يعود فوراً عند e.Cancel).
        FormClosing += (_, e) =>
        {
            if (_isSaving) e.Cancel = true;
        };

        // RULE-N25 — حارس الإغلاق مع بيانات غير محفوظة (البيت الواحد: UnsavedChangesHelper).
        UnsavedChangesHelper.Attach(this, HasUnsavedChanges);
    }

    // ═════════════════════════════════════════════════════════════════
    //  WIRE EVENTS (Designer handles button/value events; we add keyboard/DGV)
    // ═════════════════════════════════════════════════════════════════

    private void WireEvents()
    {
        // Entry Panel keyboard navigation
        // RULE-N42/N169 — حقل الباركود يستهلك البيت الواحد ProductEntryHelper (Enter فارغ ⇒ المنتقي ·
        // باركود ⇒ حلّ الوحدة المسحوبة ثم تطبيق الصنف). يُوصَّل **قبل** WireEnterAsTab حتى يسبق معالج
        // التنقل العام (e.Handled = true)، والـHelper يدير busy/Cursor. تفريغ الحقل بعد النجاح يبقى في
        // موضعه الواحد (ClearEntryPanel عبر ResetEntryState) كما كان — لا تغيير مرئي.
        ProductEntryHelper.Attach(txtBarcode, _serviceProvider, OpenProductSelectionPopupAsync,
            (product, scannedUnit) => FillProductDetails(product, scannedUnit), tooltip);
        cmbUnit.KeyDown += cmbUnit_KeyDown;
        txtQuantity.KeyDown += txtQuantity_KeyDown;
        cmbUnitPrice.KeyDown += cmbUnitPrice_KeyDown;
        txtLineDiscount.KeyDown += txtLineDiscount_KeyDown;
        dtpLineExpiry.KeyDown += dtpLineExpiry_KeyDown;
        dtpLineExpiry.ValueChanged += dtpLineExpiry_ValueChanged;   // A-3 — تتبّع لمسة المستخدم على التاريخ

        // Live recalc
        txtQuantity.TextChanged += RecalculateLineTotal;
        cmbUnitPrice.TextChanged += RecalculateLineTotal;
        txtLineDiscount.TextChanged += RecalculateLineTotal;

        // Numeric validation for discount
        txtLineDiscount.KeyPress += NumericTextBox_KeyPress;

        // Select-all on Enter
        txtBarcode.Enter += NumericTextBox_Enter;
        txtQuantity.Enter += NumericTextBox_Enter;
        cmbUnitPrice.Enter += NumericTextBox_Enter;
        txtLineDiscount.Enter += NumericTextBox_Enter;
        txtPaid.Enter += NumericTextBox_Enter;
        //txtBankAmount.Enter += NumericTextBox_Enter;
        txtExpenses.Enter += NumericTextBox_Enter;
        txtNotes.Enter += NumericTextBox_Enter;
        numInvoiceDiscount.Enter += NumericTextBox_Enter;

        // TASK-087 — البيان التلقائي: أي تعديل يدوي على الملاحظات (كتابة/حذف) يُطفئ العلم فلا يُمحى نص المستخدم،
        // وتغيّر سياق المستند (العميل/الأصناف/الإجمالي/الوضع) يُعيد التوليد ما دام النص تلقائياً.
        txtNotes.TextChanged += txtNotes_TextChanged;

        // رأس الفاتورة (txtSelectedCustomer/btnPickCustomer · cmbWarehouse · cmbCashBox · dtpDate · txtNotes) **لا** يُوصَّل هنا:
        // Enter فيه يملكه البيت الواحد KeyboardHelper.WireEnterAsTab(gbInvoiceInfo, …) بترتيب العرض (RULE-N191).
        // توصيله ثانياً كان يُنفِّذ التنقل مرتين (أو يمحو ترتيب العرض بـ SelectNextControl حسب TabIndex).
        // الحقول خارج نطاق الرأس (الخصم · المصاريف · المدفوع) تُبقي سلوكها الحالي حرفياً.
        cmbDiscountType.KeyDown += FieldEnter_KeyDown;
        //cmbPaymentType.KeyDown += FieldEnter_KeyDown;
        //cmbBank.KeyDown += FieldEnter_KeyDown;
        //cmbDiscountType.KeyDown += FieldEnter_KeyDown;
        numInvoiceDiscount.KeyDown += FieldEnter_KeyDown;

        // DGV events (Inline Editing)
        dgvItems.CellBeginEdit += dgvItems_CellBeginEdit;
        dgvItems.CellEndEdit += dgvItems_CellEndEdit;
        dgvItems.EditingControlShowing += dgvItems_EditingControlShowing;
        dgvItems.CellEnter += dgvItems_CellEnter;
        dgvItems.UserDeletedRow += (s, e) => CalculateTotals();
        dgvItems.KeyDown += dgvItems_KeyDown;
        dgvItems.DataError += (s, e) => e.ThrowException = false;
        dgvItems.CellFormatting += dgvItems_CellFormatting;
        dgvItems.CellClick += dgvItems_CellClick;
        dgvItems.CellDoubleClick += dgvItems_CellDoubleClick;

        // RULE-N147 — لا يبقى Enter مرتبطاً بزر الحفظ ما دام التركيز داخل شبكة الأصناف (RULE-N22a).
        dgvItems.Enter += (s, e) => _SyncAcceptButton();
        dgvItems.Leave += (s, e) => _SyncAcceptButton();

        // Context Menu
        tsmiEditRow.Click += (s, e) => { if (dgvItems.CurrentRow?.Index >= 0 && dgvItems.CurrentRow.Index < _lines.Count) LoadRowForEditing(dgvItems.CurrentRow.Index); };
        tsmiCancelEdit.Click += (s, e) => CancelEdit();
        tsmiDeleteRow.Click += (s, e) => { if (dgvItems.CurrentRow?.Index >= 0) DeleteSelectedRow(); };

        // Discount type changed — مبلغ / نسبة
        cmbDiscountType.SelectedIndexChanged += cmbDiscountType_SelectedIndexChanged;
        if (cmbDiscountType.SelectedIndex < 0) cmbDiscountType.SelectedIndex = 0; // "مبلغ" (default)

        // Expenses numeric validation
        txtExpenses.KeyPress += NumericTextBox_KeyPress;

        // Payment area — Enter triggers next field
        txtPaid.KeyDown += FieldEnter_KeyDown;
        //txtBankAmount.KeyDown += FieldEnter_KeyDown;

        // ── أنواع الدفع الثلاثة (TASK-069): الأحداث · التلميحات · التحويل التلقائي عند تعديل المدفوع ──
        rbtnPaymentTypeCash.CheckedChanged += PaymentType_CheckedChanged;
        rbtnPaymentTypeCredit.CheckedChanged += PaymentType_CheckedChanged;
        rbtnPaymentTypeMixed.CheckedChanged += PaymentType_CheckedChanged;
        txtPaid.TextChanged += txtPaid_TextChanged_PaymentTypeConversion;

        toolTip1.SetToolTip(rbtnPaymentTypeCash, PaymentEntryHelper.HintText(SalesSystem.DTO.Enums.PaymentType.Cash));
        toolTip1.SetToolTip(rbtnPaymentTypeCredit, PaymentEntryHelper.HintText(SalesSystem.DTO.Enums.PaymentType.Credit));
        toolTip1.SetToolTip(rbtnPaymentTypeMixed, PaymentEntryHelper.HintText(SalesSystem.DTO.Enums.PaymentType.Mixed));

        // Notes / date — داخل نطاق رأس الفاتورة ⇒ Enter فيهما يملكه KeyboardHelper (RULE-N191) لا هذه المعالجات.

        // ── المتاح في المخزون (لكل وحدة) — عند تغيير الوحدة أو المستودع ──
        cmbUnit.SelectedIndexChanged += cmbUnit_SelectedIndexChanged;
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged_RefreshAvailable;

        // ── تفقيط حيّ (RULE-N97): كل حقول المال في الشاشة ──
        // (المدفوع · الخصم · المصاريف · خصم السطر · السعر · الكمية)
        // الإجمالي والمتبقي حقول عرض (lblTafqitValue / lblQuickInfo) لا إدخال ⇒ يُفقيطان نصاً في CalculateTotals.
        LiveTafqeetHelper.Attach(
            liveTip,
            (txtQuantity, "الكمية", LiveTafqeetHelper.ReadMode.Quantity),
            (cmbUnitPrice, "السعر", LiveTafqeetHelper.ReadMode.Money),
            (txtLineDiscount, "خصم السطر", LiveTafqeetHelper.ReadMode.Money),
            (txtPaid, "المدفوع", LiveTafqeetHelper.ReadMode.Money),
            (txtExpenses, "المصاريف", LiveTafqeetHelper.ReadMode.Money),
            (numInvoiceDiscount, "الخصم", LiveTafqeetHelper.ReadMode.Money));
    }

    // ═════════════════════════════════════════════════════════════════
    //  FORM LIFECYCLE
    // ═════════════════════════════════════════════════════════════════

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
    }

    protected override async void OnLoad(EventArgs e)
    {
        try
        {
            base.OnLoad(e);
            Cursor = Cursors.WaitCursor;

            await LoadLookups();
            _defaultCashCustomerId = await DefaultSelectionHelper.ReadDefaultCashCustomerIdAsync(_serviceProvider) ?? 0;

            if (_documentMode == SalesDocumentMode.SaleReturn)
            {
                // وضع المرتجع: الربط يحدث هنا مثل مسار الفاتورة — المستدعي يمرّر المستند قبل ShowDialog.
                if (_returnDoc != null)
                {
                    BindReturn();
                    await LoadAllUnitsForLinesAsync();
                }
                else
                {
                    ResetForm(loadNextNumber: false);   // فتح الشاشة ليس ضغط «جديد» — لا يُولَّد رقم
                }
            }
            else if (_invoice != null)
            {
                BindInvoice();
                // انتظار حلّ الوحدات ومعاملات التحويل قبل تمكين التحرير (يمنع حفظ كمية بمعامل 1 خطأً)
                await LoadAllUnitsForLinesAsync();
            }
            else
            {
                ResetForm(loadNextNumber: false);       // فتح الشاشة ليس ضغط «جديد» — لا يُولَّد رقم
            }

            UpdateUIState();
            CalculateTotals();

            if (IsEditable && !_documentStarted)
            {
                btnNew.Focus();   // وضع العرض: الحقول معطّلة حتى «فاتورة جديدة»
            }
            else if (IsEditable)
            {
                txtBarcode.Focus();
            }
            else
            {
                btnClose.Focus();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل الشاشة");
            clsDialogs.Error("حدث خطأ أثناء تحميل الشاشة. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
            // خطّ الأساس بعد اكتمال التحميل والربط — فلا تنبيه كاذب عند الإغلاق بلا تعديل (RULE-N25).
            CaptureSavedSignature();
        }
    }

    public void LoadData(SalesInvoiceDto? invoice)
    {
        // TASK-017 — نسخة معاد استخدامها من الحاوية لا يجوز أن تبقى في وضع المرتجع.
        _documentMode = SalesDocumentMode.Sale;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();

        _invoice = invoice;
        _documentStarted = invoice is not null;   // المستند المحفوظ مُبتدأ (قابل للتحرير إن كان مسودة)
        ApplyUiTheme();
        _ApplyDocumentMode();  // الراديو + رؤية الحقول + العنوان + الحالة + الإجماليات
        _SyncAcceptButton();   // RULE-N147 — الزر الافتراضي يتبع وضع الفاتورة المحمَّلة
    }

    /// <summary>
    /// يفتح الشاشة في وضع «مرتجع بيع» على المستند المطلوب (أو على مرتجع جديد حين يكون <c>null</c>).
    /// يُستدعى من <c>frmListReturns</c> و<c>frmMain</c> **قبل** إظهار النموذج — والربط يحدث في <see cref="OnLoad"/>.
    /// </summary>
    public void LoadAsReturn(SalesReturnDto? salesReturn)
    {
        _documentMode = SalesDocumentMode.SaleReturn;
        _returnDoc = salesReturn;
        _documentStarted = salesReturn is not null;   // المرتجع المحفوظ مُبتدأ ومقفل؛ الفتح الجديد يبدأ بوضع العرض
        _invoice = null;
        _createdReturnId = salesReturn?.Id;
        ClearReturnSource();
        _sourceInvoiceId = salesReturn?.SalesInvoiceId;

        ApplyUiTheme();
        _ApplyDocumentMode();
        _SyncAcceptButton();
    }

    /// <summary>
    /// يفتح الشاشة على مستند جديد بالوضع المطلوب — يُستدعى من القائمة (مرتجع مبيعات) قبل العرض أو على نموذج مفتوح.
    /// لا تأكيد هنا: الطلب صريح من المستخدم، والتحرير غير المحفوظ يخصّ مستنداً آخر يبدأ من جديد.
    /// يُفتح في «وضع العرض» (RULE-N149): الحقول مغلقة حتى يضغط المستخدم «فاتورة جديدة».
    /// </summary>
    public void StartNewDocument(SalesDocumentMode mode)
    {
        _invoice = null;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();
        _documentMode = mode;
        _documentStarted = false;   // فتح الشاشة على مستند جديد = وضع العرض حتى يضغط «فاتورة جديدة»

        ResetForm(loadNextNumber: false);   // فتح الشاشة ليس ضغط «جديد» — الرقم يُحمَّل من زر «فاتورة جديدة»
        _ApplyDocumentMode();   // الراديو + رؤية الحقول + العنوان + الحالة + الإجماليات
        UpdateUIState();
        CalculateTotals();
        CaptureSavedSignature();

        if (IsHandleCreated)
            txtBarcode.Focus();
    }

    /// <summary>
    /// يبدأ مستنداً جديداً بالوضع المطلوب **بتأكيد** عند وجود مستند محمَّل أو سطور غير محفوظة.
    /// يُرجع false إذا رفض المستخدم، فلا يستدعي المستدعي <see cref="StartNewDocument"/> ولا يمسّ شيئاً.
    /// </summary>
    public bool TryStartNewDocument(SalesDocumentMode mode)
    {
        bool hasDocument = _invoice is not null || _returnDoc is not null;
        bool hasLines = _lines.Any(l => l.ProductId > 0);
        if ((hasDocument || hasLines) &&
            !clsDialogs.Confirm("سيبدأ مستند جديد وسيتم فقدان غير المحفوظ. هل تريد المتابعة؟"))
            return false;

        StartNewDocument(mode);
        return true;
    }

    /// <summary>
    /// يصفّر مرجع الفاتورة الأصلية في وضع المرتجع (F-10-1): الفاتورة · العميل · خريطة السطر الأصلي.
    /// يُستدعى عند بدء مستند جديد أو تبديل الوضع — فلا يبقى مرجع فاتورة سابقة على مستند آخر.
    /// </summary>
    private void ClearReturnSource()
    {
        _sourceInvoiceId = null;
        _sourceCustomerId = null;
        _sourceLines.Clear();
    }

    // ═════════════════════════════════════════════════════════════════
    //  DOCUMENT MODE (TASK-017) — زرّا اختيار: فاتورة بيع / مرتجع بيع
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// حقول البيع التي لا معنى لها في المرتجع (لا صندوق ولا نوع دفع ولا مدفوعاً ولا خصم ترويسة ولا نفقات
    /// ولا طباعة فاتورة) — تُخفى في وضع المرتجع وتظهر في وضع الفاتورة (RULE-N167: الواجهة لا تكذب).
    /// </summary>
    private Control[] SaleOnlyControls => new Control[]
    {
        lblCashBox, cmbCashBox, chkDefaultCashBox, lblPaymentType, rbtnPaymentTypeCash, rbtnPaymentTypeCredit, rbtnPaymentTypeMixed,
        lblPaid, txtPaid, lblExpensesLabel, txtExpenses, label1, numInvoiceDiscount, cmbDiscountType,
        btnPrintA4, btnPrintReceipt, chkPrintSummary
    };

    /// <summary>
    /// يطبّق الوضع الحالي كاملاً: زرّا الاختيار ← إظهار/إخفاء الحقول ← العنوان ← الحالة ← الإجماليات.
    /// كل انتقال يمرّ من هنا وحده (RULE-N150) فلا تتنازع الحالة بين المعالجات.
    /// </summary>
    private void _ApplyDocumentMode()
    {
        _isApplyingMode = true;
        try
        {
            rbtnModeSale.Checked = _documentMode == SalesDocumentMode.Sale;
            rbtnModeReturn.Checked = _documentMode == SalesDocumentMode.SaleReturn;
        }
        finally
        {
            _isApplyingMode = false;
        }

        bool isReturn = _documentMode == SalesDocumentMode.SaleReturn;
        foreach (var control in SaleOnlyControls)
            control.Visible = !isReturn;

        UpdateModeHeader();
        UpdateUIState();
        CalculateTotals();
    }

    /// <summary>
    /// عنوان الشاشة وشريط الوضع يتبعان المستند النشط في الوضع الحالي —
    /// وعند فتح الشاشة بلا مستند مُبتدأ يعرض الشريط «وضع العرض» (RULE-N149) بينما يبقى عنوان النافذة كما هو.
    /// </summary>
    private void UpdateModeHeader()
    {
        if (_documentMode == SalesDocumentMode.SaleReturn)
        {
            lblMode.Text = _returnDoc != null
                ? $"مرتجع بيع - {_returnDoc.ReturnNo}"
                : _documentStarted ? "مرتجع بيع جديد" : "وضع العرض";
            Text = _returnDoc == null ? "مرتجع بيع جديد" : $"مرتجع بيع - {_returnDoc.ReturnNo}";
            return;
        }

        lblMode.Text = _invoice != null
            ? $"فاتورة بيع - {_invoice.InvoiceNo}"
            : _documentStarted ? "فاتورة بيع جديدة" : "وضع العرض";
        Text = "فاتورة بيع";
    }

    /// <summary>
    /// تبديل نوع المستند من زرّي الاختيار. مستند قائم أو سطور غير محفوظة ⇒ تأكيد عربي،
    /// والإلغاء يُعيد الاختيار السابق ولا يفقد سطراً.
    /// </summary>
    private void DocumentMode_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isApplyingMode) return;

        var requested = rbtnModeReturn.Checked ? SalesDocumentMode.SaleReturn : SalesDocumentMode.Sale;
        if (requested == _documentMode) return;

        bool holdsDocument = _invoice != null || _returnDoc != null;
        bool holdsLines = _lines.Any(l => l.ProductId > 0);
        if ((holdsDocument || holdsLines) &&
            !clsDialogs.Confirm("تغيير نوع المستند سيبدأ مستنداً جديداً ويفقد غير المحفوظ. هل تريد المتابعة؟"))
        {
            _ApplyDocumentMode();   // إعادة الاختيار إلى الوضع القائم
            return;
        }

        _invoice = null;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();
        _documentMode = requested;
        _documentStarted = false;   // تبديل الوضع يبدأ بوضع العرض — الرقم والمستند من «فاتورة جديدة»

        if (dgvItems.IsCurrentCellInEditMode) dgvItems.CancelEdit();   // لا تبقى خلية قيد التحرير على سطور ستُمسح
        ResetEntryState();   // يُصفّر _editingLineKey ولوحة الإدخال — حالة التعديل لا تُورَّث للوضع الجديد
        ResetForm(loadNextNumber: false);   // تبديل الوضع لا يولّد رقماً — المستخدم يضغط «فاتورة جديدة»
        _ApplyDocumentMode();   // إظهار/إخفاء حقول الوضع + العنوان + الحالة + الإجماليات
        CaptureSavedSignature();   // خطّ أساس للمستند الجديد بعد تبديل الوضع (RULE-N25)
        txtBarcode.Focus();
    }

    /// <summary>
    /// «اختيار فاتورة» (وضع المرتجع وحده): يفتح منتقي فواتير البيع المحفوظة ويعبّئ رأس المرتجع
    /// وسطوره من الفاتورة المختارة. السطور الحالية تُستبدل بعد تأكيد عربي، ثم تُحلّ وحدات الأصناف
    /// ومعاملات التحويل قبل التمكين — فلا يُحفظ سطر بمعامل ١ خطأً (نفس شرط <see cref="BindInvoice"/>).
    /// </summary>
    private async void btnPickInvoice_Click(object? sender, EventArgs e)
    {
        try
        {
            // الزر يظهر في المرتجع القابل للتحرير وحده (UpdateUIState) — والحارس هنا للسطور المحفوظة.
            if (!IsEditable) return;

            if (_lines.Any(l => l.ProductId > 0) &&
                !clsDialogs.Confirm("لديك سطور في المرتجع — سيتم استبدالها ببيانات الفاتورة. هل تريد المتابعة؟"))
                return;

            Cursor = Cursors.WaitCursor;

            var dialog = _serviceProvider.GetRequiredService<frmSalesInvoiceSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            SalesInvoiceDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } invoice) return;

            _isUpdating = true;
            try
            {
                // الرأس من الفاتورة المختارة — CustomerId من الفاتورة نفسها (والافتراضي النقدي = DefaultCashCustomerId من الإعدادات (1) — و0 حالة رجوع فقط عند تعذّر القراءة)
                _SetSelectedCustomer(invoice.CustomerId, invoice.CustomerName);
                // الفاتورة المختارة تحمل مخزنها المحفوظ — يُلغى قفل «افتراضي» أولاً فلا يبقى الكومبو مقفلاً
                // على المخزن الافتراضي بدل مخزن الفاتورة المختارة.
                chkDefaultWarehouse.Checked = false;
                if (cmbWarehouse.Items.Count > 0)
                    cmbWarehouse.SelectedValue = Convert.ToInt16(invoice.WarehouseId);   // WarehouseDto.Id = short

                // ── مرجع الفاتورة الأصلية (F-10-1): معرّف الفاتورة والعميل وخريطة كل سطر لبنده الأصلي ──
                _sourceInvoiceId = invoice.Id;
                _sourceCustomerId = invoice.CustomerId > 0 ? invoice.CustomerId : null;
                _sourceLines.Clear();

                _lines.Clear();
                foreach (var item in invoice.Items)
                {
                    var line = new InvoiceLineItem
                    {
                        // RULE-N254 (TASK-079): سطر مرتجع جديد غير محفوظ ⇒ LineId يبقى 0 («رقم السطر» فارغ)
                        // ولا يُعرض معرّف بند الفاتورة الأصلية — مرجعه يُحفظ في _sourceLines وحدها (SalesInvoiceLineId).
                        ProductId = item.ProductId,
                        ProductCode = item.ProductCode ?? string.Empty,
                        ProductName = item.ProductName,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        UnitName = item.UnitName ?? string.Empty,   // يُحلّ من كاش الوحدات أدناه
                        ProductUnitId = item.ProductUnitId,
                        ConversionFactor = 1m,                      // يُصحَّح عند تحميل الوحدات
                        Barcode = item.ProductCode ?? string.Empty,
                        DiscountAmount = item.DiscountAmount,
                        ExpiryDate = item.ExpiryDate
                    };
                    _lines.Add(line);
                    if (item.Id > 0) _sourceLines[line.LineKey] = (item.Id, item.ProductId);
                }

                errorProvider.SetError(btnPickInvoice, string.Empty);
            }
            finally
            {
                _isUpdating = false;
            }

            // حلّ وحدات الأصناف ومعاملات التحويل قبل أي حفظ (LEP-1: لا سقوط إلى الوحدة ١)
            await LoadAllUnitsForLinesAsync();

            errorProvider.SetError(dgvItems, string.Empty);
            UpdateUIState();
            CalculateTotals();
            if (txtBarcode.Enabled) txtBarcode.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تعبئة مرتجع البيع من الفاتورة المختارة");
            clsDialogs.Error("تعذر تعبئة المرتجع من الفاتورة المختارة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  STYLES
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// تهيئة المظهر (RULE-N50): <see cref="ThemeHelper"/> يفرض خلفية بيضاء وخط Segoe UI،
    /// ثم يُفرض الثيم الأخضر <b>آخر خطوة حصراً</b> ليردّ ألوان المصمّم.
    /// وألوان المصمّم هي المرجع البصري — تُلتقط قبل ThemeHelper ثم تُعاد حرفياً (RULE-N134/N139/N140).
    /// </summary>
    private void ApplyUiTheme()
    {
        // (1) ألوان المصمّم حرفياً — تُلتقط قبل أن يفرض ThemeHelper أبيض/Segoe UI.
        var designerLook = new Dictionary<Button, (Color Back, Color Fore)>();
        foreach (var btn in ActionButtons)
            designerLook[btn] = (btn.BackColor, btn.ForeColor);

        // (2) ThemeHelper — أبيض/Segoe UI، ويُستدعى قبل الثيم الأخضر دائماً.
        ThemeHelper.ApplyMainFormStyle(this);
        UpdateModeHeader();

        ThemeHelper.ApplyButtonStyle(btnSaveDraft, ThemeHelper.ButtonType.Primary);
        ThemeHelper.ApplyButtonStyle(btnPost, ThemeHelper.ButtonType.Success);
        ThemeHelper.ApplyButtonStyle(btnCancelInvoice, ThemeHelper.ButtonType.Danger);
        ThemeHelper.ApplyButtonStyle(btnClose, ThemeHelper.ButtonType.Neutral);

        // (3) استعادة ألوان المصمّم على أزرار الشاشة؛ الخط/الحشوة/المقاس من Fit المركزي
        //     (ButtonAutoSizeHelper عبر GreenThemeHelper.Apply — RULE-N169…N172).
        foreach (var btn in ActionButtons)
        {
            btn.UseVisualStyleBackColor = false;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = designerLook[btn].Back;
            btn.ForeColor = designerLook[btn].Fore;
        }

        // (4) الثيم الأخضر — آخر خطوة حصراً (RULE-N50).
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvItems);
        GreenThemeHelper.Apply(this);
    }

    /// <summary>أزرار الشاشة (شريطا الأوامر) — مصدر واحد لتوحيد الشكل وحفظ ألوان المصمّم.</summary>
    private Button[] ActionButtons => new[]
    {
        btnNew, btnPickInvoice, btnSaveDraft, btnPost, btnPrintA4, btnPrintReceipt,
        btnCancelInvoice, btnClose,
        btnAddLine, btnEditRow, btnDeleteRow, btnRefreshCatalog, btnCancelLine, btnToggleGridEdit
    };

    /// <summary>
    /// سلوك شبكة الأصناف (RULE-N22a / RULE-N52): المساعد <see cref="GreenThemeHelper.ApplyGrid"/>
    /// لا يلمس <c>SelectionMode</c> ولا <c>MultiSelect</c> — الشاشة تُعلن سلوكها هنا:
    /// تحرير مباشر لأعمدة آمنة فقط (وحدة · كمية · سعر · خصم)، والباركود وتاريخ الانتهاء للقراءة فقط
    /// (يُعدَّلان من لوحة الإدخال + زر «تعديل»)، وإضافة السطور من لوحة الإدخال وزر «إضافة» فقط.
    /// </summary>
    private void ApplyGridBehaviour()
    {
        dgvItems.MultiSelect = false;
        dgvItems.SelectionMode = DataGridViewSelectionMode.CellSelect;   // تحرير داخل الخلية
        dgvItems.AllowUserToAddRows = false;                              // الإضافة عبر لوحة الإدخال وزر «إضافة» فقط
        colBarcode.ReadOnly = true;                                       // الباركود يُعدَّل من لوحة الإدخال + زر «تعديل»
        colExpiry.ReadOnly = true;                                        // تاريخ الانتهاء يُعدَّل من لوحة الإدخال + زر «تعديل»
    }

    // ═════════════════════════════════════════════════════════════════
    //  DATA LOADING
    // ═════════════════════════════════════════════════════════════════

    private async Task LoadLookups()
    {
        try
        {
            // Customers — لم تبقَ قائمة عملاء في الشاشة: العميل يُختار من منتقي العملاء (فريم الاختيار)
            // عبر btnPickCustomer ويُعرض في txtSelectedCustomer (نمط «حقل قراءة + زر اختيار»).

            // Warehouses — العرض «الاسم (الرقم) — افتراضي» والاختيار التلقائي وقفل مربع «افتراضي»
            // عبر البيت الواحد DefaultSelectionHelper (RULE-N169…RULE-N172):
            // فاتورة/مرتجع جديد ⇒ الافتراضي النشط (أو أول مخزن نشط عند غيابه)، والمستند المحفوظ لا يُغيّر
            // اختياره هنا (تضبطه BindInvoice/BindReturn).
            var warehouseRes = await _warehouseApi.GetAllAsync(includeInactive: true);
            if (!warehouseRes.IsSuccess || warehouseRes.Value == null)
                throw new InvalidOperationException(warehouseRes.Error ?? "فشل تحميل قائمة المستودعات");
            await DefaultSelectionHelper.BindWarehouseDefaultToggleAsync(
                _serviceProvider, chkDefaultWarehouse, cmbWarehouse,
                warehouseRes.Value.ToList(), isNewDocument: _invoice == null && _returnDoc == null);

            // الصناديق (نشطة فقط) — تُستخدم لتحديد صندوق قبض الفاتورة
            var cashBoxRes = await _cashBoxApi.GetAllAsync(default);
            if (cashBoxRes.IsSuccess && cashBoxRes.Value != null)
            {
                _cashBoxes = cashBoxRes.Value.Where(c => c.IsActive).ToList();
                await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
                    _serviceProvider, chkDefaultCashBox, cmbCashBox, _cashBoxes,
                    isNewDocument: _invoice == null && _returnDoc == null);
            }
            else
            {
                Log.Warning("تعذر تحميل قائمة الصناديق: {Error}", cashBoxRes.Error);
            }

            // تغيير المستودع ⇒ إعادة قراءة أرصدة المستودع الجديد
            // (إلغاء الاشتراك أولاً حتى لا يتكرر عند إعادة تحميل القوائم من زر "تحديث بيانات الأصناف")
            cmbWarehouse.SelectedIndexChanged -= cmbWarehouse_SelectedIndexChanged;
            cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل القوائم");
            clsDialogs.Error("حدث خطأ أثناء تحميل البيانات. يرجى المحاولة مرة أخرى.");
        }
    }

    private async Task<List<ProductUnitDto>> LoadProductUnitsAsync(int productId)
    {
        if (_productUnitsCache.TryGetValue(productId, out var cached))
            return cached;

        try
        {
            // وحدات المنتج عبر واجهة Desktop (IProductDesktopService) — تعمل في الوضع الحقيقي ووضع التجربة
            var unitsResult = await _productApi.GetProductUnitsAsync(productId, default);
            if (unitsResult.IsSuccess && unitsResult.Value != null)
            {
                var units = unitsResult.Value.ToList();
                _productUnitsCache[productId] = units;
                return units;
            }

            // قائمة وحدات فارغة = حالة بيانات حقيقية (منتج بلا وحدات) — ليست خطأ
            Log.Warning("لا توجد وحدات للمنتج {ProductId}: {Error}", productId, unitsResult.Error);
            return [];
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "خطأ في تحميل وحدات المنتج {ProductId}", productId);
            return [];
        }
    }

    /// <summary>
    /// Loads product units and picks the best default:
    /// preferred unit id → base unit → first available.
    /// </summary>
    private async Task<(List<ProductUnitDto> Units, ProductUnitDto? Selected)> GetUnitsWithDefaultAsync(
        int productId, int preferredUnitId = 0, string? preferredUnitName = null)
    {
        var units = await LoadProductUnitsAsync(productId);
        var selected =
            (preferredUnitId > 0 ? units.FirstOrDefault(u => u.Id == preferredUnitId) : null)
            ?? (preferredUnitName != null ? units.FirstOrDefault(u => u.UnitName == preferredUnitName) : null)
            ?? units.FirstOrDefault(u => u.IsBaseUnit)
            ?? units.FirstOrDefault();
        return (units, selected);
    }

    /// <summary>
    /// Standard duplicate-product warning used by all entry paths.
    /// </summary>
    private void WarnDuplicateProduct()
        => clsDialogs.Warning("هذا المنتج مضاف مسبقاً للقائمة.");

    /// <summary>
    /// معامل تحويل الوحدة المختارة في لوحة الإدخال إلى الوحدة الأساسية (1 عند عدم التحديد).
    /// </summary>
    private decimal GetSelectedConversionFactor()
        => cmbUnit.SelectedItem is ProductUnitDto dto && dto.ConversionFactor > 0m
            ? dto.ConversionFactor
            : 1m;

    /// <summary>
    /// يضمن تحميل أرصدة المستودع المختار مرة واحدة ويعيد false عند تعذّر التحقق.
    /// </summary>
    private async Task<bool> EnsureWarehouseStockAsync(int warehouseId, CancellationToken ct = default)
    {
        if (warehouseId <= 0) return false;
        if (_warehouseStockForWarehouseId == warehouseId) return _warehouseStockAvailable;

        try
        {
            var res = await _inventoryApi.GetStockByWarehouseAsync(warehouseId, ct);
            _warehouseStockBase.Clear();

            if (res.IsSuccess && res.Value != null)
            {
                foreach (var dto in res.Value)
                    _warehouseStockBase[dto.ProductId] = dto.Quantity;

                _warehouseStockForWarehouseId = warehouseId;
                _warehouseStockAvailable = true;
                return true;
            }

            Log.Warning("تعذر تحميل أرصدة المستودع {WarehouseId}: {Error}", warehouseId, res.Error);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تحميل أرصدة المستودع {WarehouseId}", warehouseId);
            _warehouseStockBase.Clear();
        }

        _warehouseStockForWarehouseId = warehouseId;
        _warehouseStockAvailable = false;
        return false;
    }

    /// <summary>
    /// تقييم نقّي واحد لكفاية المخزون من كاش أرصدة المستودع المختار — يستهلكه المسار غير المتزامن
    /// (<see cref="IsStockSufficientAsync"/>) والمسار المتزامن (تحرير الخلية <see cref="IsStockSufficientSync"/>)
    /// فلا تتكرر المعادلة في موضعين (RULE-N172).
    /// يُرجع false عندما يتعذّر التقييم (وضع المرتجع · كمية ≤ 0 · مستودع غير صالح · كاش غير محمَّل)
    /// فيسمح المستدعي بالمرور — الخادم يحكم عند الترحيل.
    /// </summary>
    private bool TryEvaluateStock(
        int productId, decimal newQty, decimal newConversionFactor, Guid? excludeLineKey,
        out bool sufficient, out decimal neededBase, out decimal availableBase, out decimal availableInUnit)
    {
        sufficient = true;
        neededBase = 0m;
        availableBase = 0m;
        availableInUnit = 0m;

        // وضع المرتجع: المرتجع **يزيد** المخزون، ففحص كفاية البيع كان سيمنع إرجاع صنف رصيده صفر.
        if (_documentMode == SalesDocumentMode.SaleReturn) return false;
        if (newQty <= 0) return false;
        if (newConversionFactor <= 0m) newConversionFactor = 1m;
        if (cmbWarehouse.SelectedValue is not short wid || wid <= 0) return false;
        if (_warehouseStockForWarehouseId != wid || !_warehouseStockAvailable) return false;

        decimal otherBase = _lines
            .Where(l => l.ProductId == productId
                && (excludeLineKey == null || l.LineKey != excludeLineKey.Value))
            .Sum(l => l.Quantity * (l.ConversionFactor > 0m ? l.ConversionFactor : 1m));

        neededBase = otherBase + (newQty * newConversionFactor);

        if (!_warehouseStockBase.TryGetValue(productId, out availableBase))
        {
            sufficient = true;
            return true;
        }

        availableInUnit = availableBase / newConversionFactor;
        sufficient = neededBase <= availableBase;
        return true;
    }

    private static string BuildInsufficientStockMessage(
        decimal newQty, decimal availableBase, decimal neededBase, decimal availableInUnit)
        => "الكمية غير كافية في المخزون." +
           $"\nالمتاح بالوحدة المختارة: {clsFormat.Quantity(availableInUnit)} — المطلوب: {clsFormat.Quantity(newQty)}" +
           $"\nالمتاح بالوحدة الأساسية: {clsFormat.Quantity(availableBase)} — المطلوب: {clsFormat.Quantity(neededBase)}";

    /// <summary>
    /// التحقق من كفاية المخزون بوحدات أساسية (مسار لوحة الإدخال غير المتزامن):
    ///   neededBase = Σ(كميات السطور الأخرى لنفس المنتج × معامل تحويلها) + (الكمية الجديدة × معامل تحويلها)
    /// ويُقارن بالرصيد المخزني الأساسي للمستودع (من أرصدة IInventoryDesktopService.GetStockByWarehouseAsync).
    /// يُرجع true (السماح) عند تعذّر التحقق — الخادم يحكم عند الترحيل.
    /// </summary>
    private async Task<bool> IsStockSufficientAsync(
        int productId, decimal newQty, decimal newConversionFactor, Guid? excludeLineKey = null)
    {
        if (_documentMode == SalesDocumentMode.SaleReturn) return true;
        if (newQty <= 0) return true;
        if (newConversionFactor <= 0m) newConversionFactor = 1m;
        if (cmbWarehouse.SelectedValue is not short wid || wid <= 0) return true;

        if (!await EnsureWarehouseStockAsync(wid)) return true; // can't verify here — server decides at posting

        if (!TryEvaluateStock(productId, newQty, newConversionFactor, excludeLineKey,
                out bool sufficient, out decimal neededBase, out decimal availableBase, out decimal availableInUnit))
            return true;

        if (sufficient) return true;

        clsDialogs.Warning(BuildInsufficientStockMessage(newQty, availableBase, neededBase, availableInUnit));
        return false;
    }

    /// <summary>
    /// فحص كفاية المخزون المتزامن لتحرير الخلية (لا ينتظر الشبكة): يقرأ الكاش المحمَّل للمستودع المختار فقط
    /// وعند عدم توفّره يسمح بالمرور (الخادم يحكم عند الترحيل). يعيد false مع رسالة عربية عند النقص.
    /// </summary>
    private bool IsStockSufficientSync(
        int productId, decimal newQty, decimal newConversionFactor, Guid? excludeLineKey, out string failureMessage)
    {
        failureMessage = string.Empty;

        if (!TryEvaluateStock(productId, newQty, newConversionFactor, excludeLineKey,
                out bool sufficient, out decimal neededBase, out decimal availableBase, out decimal availableInUnit))
            return true;

        if (sufficient) return true;

        failureMessage = BuildInsufficientStockMessage(newQty, availableBase, neededBase, availableInUnit);
        return false;
    }

    // ═════════════════════════════════════════════════════════════════
    //  INVOICE BINDING
    // ═════════════════════════════════════════════════════════════════

    private void BindInvoice()
    {
        _documentStarted = true;   // المستند المحفوظ مُبتدأ — لا يُقفل بمنطق «لم تبدأ»
        _isUpdating = true;
        lblMode.Text = $"فاتورة بيع - {_invoice!.InvoiceNo}";
        DocumentNumberHelper.ShowStored(txtInvoiceNo, _invoice.InvoiceNo);
        dtpDate.Value = _invoice.InvoiceDate;
        _SetSelectedCustomer(_invoice.CustomerId, _invoice.CustomerName);
        // فاتورة محفوظة: يُلغى قفل «افتراضي» أولاً فيبقى الكومبو مفعّلاً على مخزن/صندوق المستند
        chkDefaultWarehouse.Checked = false;
        cmbWarehouse.SelectedValue = Convert.ToInt16(_invoice.WarehouseId);
        // مبدأ «المستند المحفوظ = قيمته المحفوظة»: بلا صندوق محفوظ تبقى القائمة بلا اختيار
        // (لا أول عنصر تلقائياً من WinForms).
        chkDefaultCashBox.Checked = false;
        if (_invoice.CashBoxId is int cashBoxId && cashBoxId > 0)
            cmbCashBox.SelectedValue = cashBoxId;
        else
            cmbCashBox.SelectedIndex = -1;

        // نوع الدفع يُستعاد بدقّة (TASK-069): 1=نقدي · 2=آجل · 3=مختلط — وغير المعروف ⇒ نقدي.
        // يُستعاد تحت حارس فلا تُفتح نافذة منتقي العميل أثناء التحميل (RULE-N167: الواجهة لا تكذب).
        var savedPaymentType = _invoice.PaymentType switch
        {
            (byte)SalesSystem.DTO.Enums.PaymentType.Cash => SalesSystem.DTO.Enums.PaymentType.Cash,
            (byte)SalesSystem.DTO.Enums.PaymentType.Credit => SalesSystem.DTO.Enums.PaymentType.Credit,
            (byte)SalesSystem.DTO.Enums.PaymentType.Mixed => SalesSystem.DTO.Enums.PaymentType.Mixed,
            _ => SalesSystem.DTO.Enums.PaymentType.Cash
        };
        SetPaymentTypeChecked(savedPaymentType);
        _lastPaymentType = savedPaymentType;
        _autoConvertedCreditToMixed = false;

        // Restore discount type (مبلغ / نسبة) then its value
        var discType = (SalesSystem.DTO.Enums.DiscountType)_invoice.DiscountType;
        bool isPercentage = discType == SalesSystem.DTO.Enums.DiscountType.Percentage;
        cmbDiscountType.SelectedIndex = isPercentage ? 1 : 0;
        numInvoiceDiscount.Value = Math.Clamp(
            isPercentage ? (_invoice.DiscountRate ?? 0m) : _invoice.DiscountAmount,
            numInvoiceDiscount.Minimum, numInvoiceDiscount.Maximum);

        // المبلغ المدفوع كما هو محفوظ — لكل أنواع الدفع (نقدي · آجل · مختلط).
        // لا يُصفَّر للآجل: الفاتورة الآجلة قد تكون مدفوعة جزئياً، وتصفيرها يفقد المبلغ
        // ويكتب صفراً عند الحفظ التالي.
        txtPaid.Text = clsFormat.Money(_invoice.PaidAmount);

        txtExpenses.Text = clsFormat.Money(_invoice.OtherCharges);
        // TASK-087 — يُحمَّل البيان المحفوظ كما هو بلا اعتباره تعديلاً يدوياً (ثم يُقاس مطابقته للصيغة أدناه).
        SetNotesTextSilently(_invoice.Notes ?? string.Empty);

        // Build lines with ProductUnitId for correct unit restore
        _lines.Clear();
        foreach (var item in _invoice.Items)
        {
            _lines.Add(new InvoiceLineItem
            {
                LineId = item.Id,   // RULE-N254 (TASK-079): «رقم السطر» = LineId من قاعدة البيانات (0 للحفظ الجديد)
                ProductId = item.ProductId,
                ProductCode = item.ProductCode ?? "",
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                UnitName = "", // will be loaded async
                ProductUnitId = item.ProductUnitId,
                ConversionFactor = 1m, // يُصحَّح عند تحميل الوحدات (LoadAllUnitsForLinesAsync)
                Barcode = item.ProductCode ?? "",
                DiscountAmount = item.DiscountAmount, // خصم السطر (مبلغ) — يعيد إجمالي السطر كما حُفظ
                ExpiryDate = item.ExpiryDate          // تاريخ انتهاء السطر (اختياري)
            });
        }
        CalculateTotals();

        // TASK-087 — البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق المستند (وإلا فهو تعديل مستخدم محفوظ).
        _notesAuto = !string.IsNullOrWhiteSpace(_invoice!.Notes)
            && string.Equals(_invoice.Notes!.Trim(), _BuildAutoNote(), StringComparison.Ordinal);

        // تحميل الوحدات ومعاملات التحويل لا يتم هنا — يستدعيه المستدعي وينتظره
        // (LoadAllUnitsForLinesAsync) قبل تمكين التحرير، حتى لا يُحفظ سطر بمعامل 1 خطأً.
        _isUpdating = false;
        CaptureSavedSignature();
    }

    /// <summary>
    /// ربط مرتجع بيع محمَّل بالشاشة (نظير <see cref="BindInvoice"/>). الـDTO لا يحمل كود الصنف ولا اسم
    /// الوحدة، فيبقيان فارغين ويُحلّان من كاش الوحدات في <see cref="LoadAllUnitsForLinesAsync"/>.
    /// </summary>
    private void BindReturn()
    {
        _documentStarted = true;   // المرتجع المحفوظ مُبتدأ — لا يُقفل بمنطق «لم تبدأ»
        _isUpdating = true;

        UpdateModeHeader();
        ClearReturnSource();
        _sourceInvoiceId = _returnDoc!.SalesInvoiceId;
        _sourceCustomerId = _returnDoc.CustomerId > 0 ? _returnDoc.CustomerId : null;
        DocumentNumberHelper.ShowStored(txtInvoiceNo, _returnDoc.ReturnNo);
        dtpDate.Value = _returnDoc.ReturnDate;
        _SetSelectedCustomer(_returnDoc.CustomerId, _returnDoc.CustomerName);
        // مرتجع محفوظ: يُلغى قفل «افتراضي» أولاً فيبقى الكومبو مفعّلاً على مخزن المرتجع
        chkDefaultWarehouse.Checked = false;
        if (cmbWarehouse.Items.Count > 0)
            cmbWarehouse.SelectedValue = Convert.ToInt16(_returnDoc.WarehouseId);
        // TASK-087 — يُحمَّل البيان المحفوظ كما هو بلا اعتباره تعديلاً يدوياً.
        SetNotesTextSilently(_returnDoc.Notes ?? string.Empty);

        _lines.Clear();
        foreach (var item in _returnDoc.Items)
        {
            _lines.Add(new InvoiceLineItem
            {
                LineId = item.Id,   // RULE-N254 (TASK-079): «رقم السطر» = LineId لسطر المرتجع المحفوظ
                ProductId = item.ProductId,
                ProductCode = string.Empty,   // غير موجود في SalesReturnItemDto
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                UnitName = string.Empty,      // غير موجود في SalesReturnItemDto — يُحلّ من كاش الوحدات
                ProductUnitId = item.ProductUnitId,
                ConversionFactor = 1m,
                Barcode = string.Empty,
                DiscountAmount = item.DiscountAmount,
                ExpiryDate = null
            });
        }

        // TASK-087 — البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق المستند (وإلا فهو تعديل مستخدم محفوظ).
        _notesAuto = !string.IsNullOrWhiteSpace(_returnDoc!.Notes)
            && string.Equals(_returnDoc.Notes!.Trim(), _BuildAutoNote(), StringComparison.Ordinal);

        _isUpdating = false;
        CalculateTotals();
        CaptureSavedSignature();
    }

    private async Task LoadAllUnitsForLinesAsync()
    {
        foreach (var line in _lines.Where(l => l.ProductId > 0))
        {
            // حلّ الوحدة المحفوظة (by id ثم by name ثم الأساسية) وتثبيت معامل التحويل
            var (_, savedUnit) = await GetUnitsWithDefaultAsync(line.ProductId, line.ProductUnitId, line.UnitName);
            if (savedUnit == null) continue;

            if (string.IsNullOrEmpty(line.UnitName))
                line.UnitName = savedUnit.UnitName ?? "";
            if (line.ProductUnitId <= 0)
                line.ProductUnitId = savedUnit.Id;

            line.ConversionFactor = savedUnit.ConversionFactor > 0m ? savedUnit.ConversionFactor : 1m;
        }

        // جهّز خلايا الوحدة لكل الصفوف (متزامن) بعد حلّ الوحدات — فلا انتظار داخل بدء التحرير.
        for (int i = 0; i < _lines.Count && i < dgvItems.Rows.Count; i++)
        {
            var line = _lines[i];
            if (line.ProductId <= 0) continue;
            if (_productUnitsCache.TryGetValue(line.ProductId, out var units))
                PrepareUnitComboCell(i, units, line.UnitName);
        }

        dgvItems.Refresh();
    }

    /// <summary>
    /// يجهّز قائمة وحدات خلية العمود <c>colUnit</c> متزامناً من كاش وحدات الصنف ويعيّن قيمتها الحالية
    /// إن كانت ضمن القائمة. البيت الواحد لتجهيز خلية الوحدة (يستهلكه تحميل السطور وبدء التحرير و<b>ApplyProductToDgvRowAsync</b>).
    /// </summary>
    private void PrepareUnitComboCell(int rowIndex, IReadOnlyList<ProductUnitDto> units, string? unitName)
    {
        if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count) return;
        if (dgvItems.Rows[rowIndex].Cells[colUnit.Index] is not DataGridViewComboBoxCell comboCell) return;

        var unitNames = units
            .Select(u => u.UnitName ?? string.Empty)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct()
            .ToList();

        bool previousGuard = _isApplyingGridEdit;
        _isApplyingGridEdit = true;
        try
        {
            comboCell.DataSource = unitNames;
            if (!string.IsNullOrEmpty(unitName) && unitNames.Contains(unitName))
                comboCell.Value = unitName;
        }
        finally
        {
            _isApplyingGridEdit = previousGuard;
        }
    }

    private void ResetForm(bool loadNextNumber = false)
    {
        // إعادة قراءة أرصدة المستودع عند إعادة تحميل البيانات
        _warehouseStockForWarehouseId = -1;
        _warehouseStockBase.Clear();

        // مستند جديد ⇒ كاش «هل الصنف ينتهي؟» يبدأ فارغاً (تناظراً مع شاشة المشتريات) فلا تُقرأ قيمة
        // قديمة أو حالة «غير معروفة» سابقة (يُعاد ملؤه عند اختيار صنف أو تحميل مسودة).
        _trackExpiryByProduct.Clear();
        _unknownTrackExpiry.Clear();

        bool isReturn = _documentMode == SalesDocumentMode.SaleReturn;

        // مرتجع جديد: لا مستند مُنشأ ولا معرّف محفوظ ولا مرجع فاتورة سابقة (يبدأ من الصفر)
        if (isReturn)
        {
            _returnDoc = null;
            _createdReturnId = null;
            ClearReturnSource();
        }

        UpdateModeHeader();
        // D-08 — الرقم يُحمَّل فقط عند الضغط على «فاتورة جديدة» (loadNextNumber == true) بلا استهلاك (PeekNext).
        // فتح الشاشة أو تبديل الوضع لا يولّد رقماً: الحقل يبقى فارغاً وقابلاً للكتابة اليدوية.
        txtInvoiceNo.Clear();
        if (loadNextNumber)
        {
            _ = DocumentNumberHelper.LoadNextAsync(txtInvoiceNo, _documentSequenceApi, CurrentSequenceKey);
        }
        dtpDate.Value = DateTime.Now;
        _ClearSelectedCustomer();

        // المستودع: إعادة حالة «مستند جديد» من آخر ربط عبر البيت الواحد DefaultSelectionHelper
        // (المخزن الافتراضي من إعدادات النظام، أو أول مخزن نشط عند غيابه — RULE-N169…RULE-N172).
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultWarehouse);

        // حقول البيع (نوع الدفع · الصندوق · الخصم · المدفوع · المصاريف) مخفية في وضع المرتجع — لا تُعاد تهيئتها.
        if (!isReturn)
        {
            // نوع الدفع يعود إلى «نقدي» في الفاتورة الجديدة — لا يورّث نوع الفاتورة السابقة المحمَّلة.
            SetPaymentTypeChecked(SalesSystem.DTO.Enums.PaymentType.Cash);
            _lastPaymentType = SalesSystem.DTO.Enums.PaymentType.Cash;
            _autoConvertedCreditToMixed = false;
            _ApplyDefaultCashCustomerIfNone();   // بيع نقدي بلا اختيار ⇒ العميل النقدي بمعرّفه الحقيقي

            // الصندوق: إعادة حالة «مستند جديد» من آخر ربط (الصندوق الافتراضي من إعدادات النظام،
            // أو أول صندوق نشط عند غيابه) — عبر البيت الواحد DefaultSelectionHelper.
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);

            // الخصم: النوع الافتراضي "مبلغ" ثم تصفير القيمة
            cmbDiscountType.SelectedIndex = 0;
            numInvoiceDiscount.Value = 0;

            txtPaid.Text = "0";
            txtExpenses.Text = "0";
        }

        _lines.Clear();

        // TASK-087 — «جديد»: البيان تلقائي من جديد (لا تعديل مستخدم سابق) — يُملأ من السياق عند إعادة الحساب.
        SetNotesTextSilently(string.Empty);
        _notesAuto = true;
        lblLineTotal.Text = clsFormat.Money(0m);
        lblTafqitValue.Text = string.Empty;
        // حالته الكاملة لا اللوحة وحدها: يُصفّر تعديل السطر (_editingLineKey/_editingOriginalItem)
        // ويعيد btnAddLine/gbEntry/btnCancelLine لحالة الإضافة — فلا يبقى «متسخاً» بعد «جديد» (RULE-N25).
        ResetEntryState();

        // فاتورة جديدة تبدأ بلا أي علامة «مطلوب» موروثة من محاولة حفظ سابقة (RULE-N183).
        RequiredFieldHelper.Clear(this);
        CaptureSavedSignature();
    }

    /// <summary>
    /// يضبط العميل المختار (مصدر الحقيقة الوحيد للحفظ والتحقق) ويعكس اسمه في الحقل المقروء
    /// <see cref="txtSelectedCustomer"/> — تغيير النص يُزيل علامة «مطلوب» فوراً عبر
    /// <see cref="RequiredFieldHelper"/> (RULE-N180…RULE-N183). المعرّف 0 أو أقل = بلا عميل.
    /// </summary>
    private void _SetSelectedCustomer(int id, string? name)
    {
        _selectedCustomerId = id > 0 ? id : 0;
        _selectedCustomerName = _selectedCustomerId > 0
            ? (string.IsNullOrWhiteSpace(name) ? $"عميل #{_selectedCustomerId}" : name!)
            : string.Empty;
        txtSelectedCustomer.Text = _selectedCustomerName;   // TextChanged → RequiredFieldHelper live unmark
        txtCustomerId.Text = _selectedCustomerId > 0 ? _selectedCustomerId.ToString() : string.Empty;
        _RefreshAutoNotes();   // TASK-087 — تغيّر العميل ⇒ إعادة توليد البيان التلقائي (ما دام تلقائياً)
    }

    /// <summary>
    /// يُسند العميل النقدي الافتراضي بمعرّفه الحقيقي من الإعدادات فقط عند عدم وجود عميل مختار
    /// (<c>RULE-N169</c>…<c>RULE-N172</c>). الاسم يبقى «عميل نقدي» كي يميّزه
    /// <see cref="PaymentEntryHelper.HasRealCustomer"/> عن أي عميل حقيقي.
    /// </summary>
    private void _ApplyDefaultCashCustomerIfNone()
    {
        if (_selectedCustomerId <= 0 && _defaultCashCustomerId > 0)
            _SetSelectedCustomer(_defaultCashCustomerId, DocumentTextHelper.CashCustomerName);
    }

    /// <summary>يُفرغ العميل المختار — فاتورة نقدية بلا عميل يُسجَّل حسابها «عميل نقدي» في الباك-إند.</summary>
    private void _ClearSelectedCustomer() => _SetSelectedCustomer(0, null);

    /// <summary>
    /// «✅ اختيار عميل» — يفتح منتقي العملاء القائم <see cref="frmCustomerSelection"/> من الحاوية (DI)
    /// مع البحث الفوري. الإلغاء يترك الاختيار الحالي كما هو. الاختيار يضبط العميل المختار فقط.
    /// </summary>
    private void btnPickCustomer_Click(object? sender, EventArgs e)
    {
        try
        {
            // G6-F3 M4 — في وضع المرتجع العميل يُشتق من الفاتورة الأصلية فلا اختيار يدوي (الزر معطّل أيضاً في UpdateUIState).
            if (_documentMode == SalesDocumentMode.SaleReturn) return;

            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            CustomerDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not CustomerDto customer)
                return;

            bool wasUpdating = _isUpdating;
            _isUpdating = true;
            try
            {
                _SetSelectedCustomer(customer.Id, customer.Name);
            }
            finally
            {
                _isUpdating = wasUpdating;
            }

            errorProvider.SetError(txtSelectedCustomer, string.Empty);
            RequiredFieldHelper.Clear(this);
            _RefreshAutoNotes();   // TASK-087 — الاختيار جرى تحت حارس _isUpdating ⇒ التوليد هنا بعد رفعه
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح قائمة العملاء في شاشة فاتورة البيع");
            clsDialogs.Error("تعذر فتح قائمة العملاء. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  ENTRY PANEL — BARCODE LOOKUP
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// باركود السطر = باركود الوحدة التي سُجِّل عليها السطر (<c>ProductUnits.Barcode</c> — المصدر الوحيد)، وإلا فراغ.
    /// لا ارتداد إلى باركود الصنف: باركود الصنف يخص <b>الوحدة الأساسية</b>، وطبعه على سطر بوحدة أخرى
    /// يطبع باركود وحدةٍ غير وحدة السطر — ولهذا تقع البدائل الصحيحة على فراغ لا على باركود آخر.
    /// لا يُخترع باركود ولا يبقى باركود وحدةٍ بعد تغيير وحدة السطر — الباركود يتبع الوحدة دائماً.
    /// </summary>
    private static string LineBarcodeFor(ProductUnitDto? unit)
        => !string.IsNullOrWhiteSpace(unit?.Barcode) ? unit!.Barcode! : string.Empty;

    /// <summary>
    /// يملأ كومبو السعر (قابل للكتابة) بقيم الأسعار من وحدة الصنف عبر البيت الواحد <see cref="PriceOptionHelper"/>
    /// (RULE-N169/N172 — لا شرط جملة ولا تنسيق سعر داخل الشاشة):
    /// التجزئة أولاً دائماً، ثم الجملة فقط إذا كانت أصغر تماماً من التجزئة.
    /// <para>
    /// <c>setRetailPrice = true</c> (وحدة مختارة/تغيير الوحدة): يختار التجزئة (أول قيمة) ويضع نصها في الحقل؛
    /// وحدة بلا قيم ⇒ قائمة فارغة وسعر «0» (نفس سلوك الوحدة بلا سعر القائم).
    /// <c>setRetailPrice = false</c> (تحميل سطر محفوظ): يحدّد القيمة المطابقة إن وُجدت ولا يغيّر سعر السطر المحفوظ.
    /// </para>
    /// </summary>
    private void FillUnitPriceChoices(ProductUnitDto? unit, bool setRetailPrice, decimal? savedPrice = null)
    {
        var values = PriceOptionHelper.BuildPriceValues(unit);

        _isFillingUnitPriceChoices = true;
        cmbUnitPrice.BeginUpdate();
        try
        {
            cmbUnitPrice.Items.Clear();

            foreach (decimal value in values)
                cmbUnitPrice.Items.Add(PriceOptionHelper.FormatPrice(value));

            if (values.Count == 0)
            {
                cmbUnitPrice.SelectedIndex = -1;
                if (setRetailPrice) cmbUnitPrice.Text = "0";
                return;
            }

            if (setRetailPrice)
            {
                cmbUnitPrice.SelectedIndex = 0;          // التجزئة أولاً — السعر الافتراضي للوحدة المختارة
                cmbUnitPrice.Text = PriceOptionHelper.FormatPrice(values[0]);
                return;
            }

            if (savedPrice is decimal saved)
            {
                string savedText = PriceOptionHelper.FormatPrice(saved);
                int matchIndex = -1;
                for (int i = 0; i < cmbUnitPrice.Items.Count; i++)
                {
                    if (string.Equals(cmbUnitPrice.Items[i]?.ToString(), savedText, StringComparison.Ordinal))
                    {
                        matchIndex = i;
                        break;
                    }
                }
                cmbUnitPrice.SelectedIndex = matchIndex;
                cmbUnitPrice.Text = savedText;           // لا يُغيَّر سعر السطر المحفوظ
            }
            else
            {
                cmbUnitPrice.SelectedIndex = -1;
            }
        }
        finally
        {
            cmbUnitPrice.EndUpdate();
            _isFillingUnitPriceChoices = false;
        }
    }

    /// <summary>
    /// تحديد نص حقل السعر كاملاً (ComboBox قابل للكتابة — لا يملك SelectAll على نمط TextBox).
    /// </summary>
    private void SelectAllUnitPriceText()
    {
        if (!cmbUnitPrice.IsHandleCreated) return;
        cmbUnitPrice.Focus();
        cmbUnitPrice.SelectionStart = 0;
        cmbUnitPrice.SelectionLength = cmbUnitPrice.Text.Length;
    }

    private async Task FillProductDetails(ProductDto product, ProductUnitDto? preferredUnit = null)
    {
        try
        {
            if (!_editingLineKey.HasValue && IsDuplicateProduct(product.Id))
            {
                WarnDuplicateProduct();
                txtBarcode.Clear();
                txtBarcode.Focus();
                return;
            }

            // Load units (الوحدة المختارة في نافذة البحث أولاً، ثم الوحدة الأساسية)
            var (units, baseUnit) = await GetUnitsWithDefaultAsync(product.Id);
            var unitToSelect =
                (preferredUnit != null ? units.FirstOrDefault(u => u.Id == preferredUnit.Id) : null)
                ?? baseUnit;

            // Display product name
            lblProductName.Text = product.Name;
            txtItemCode.Text = product.Id.ToString();

            // Store product ID in tag (before DataSource → avoids stale availability lookups)
            cmbUnit.Tag = product.Id;

            // Populate unit combo — الحارس يمنع معالج الوحدة من مسح/تغيير السعر أثناء التعبئة البرمجية
            _suppressUnitPrice = true;
            try
            {
                cmbUnit.DisplayMember = "UnitName";
                cmbUnit.ValueMember = "Id";
                cmbUnit.DataSource = new List<ProductUnitDto>(units);
                if (unitToSelect != null)
                    cmbUnit.SelectedValue = unitToSelect.Id; // يحرّك معالج تغيير الوحدة ⇒ تحديث المتاح/السعر
            }
            finally
            {
                _suppressUnitPrice = false;
            }

            // قيم كومبو السعر (تجزئة أولاً ثم الجملة إن كانت أصغر) للوحدة المختارة — التجزئة افتراضياً
            // (الوحدة المختارة في المنتقي/المسح إن وُجدت، وإلا الوحدة الأساسية)
            FillUnitPriceChoices(unitToSelect, setRetailPrice: true);

            // Pre-fill defaults for new rows
            if (!_editingLineKey.HasValue)
            {
                txtQuantity.Text = "1";
            }

            // «هل الصنف ينتهي؟» من بيانات الصنف المحفوظة — يفعّل حقل التاريخ تلقائياً بلا سؤال (RULE-N217)
            _trackExpiryByProduct[product.Id] = product.TrackExpiry;
            _unknownTrackExpiry.Remove(product.Id);   // صارت القيمة معروفة — تزول حالة «غير معروفة»
            _entryTracksExpiry = _documentMode == SalesDocumentMode.Sale && product.TrackExpiry;
            dtpLineExpiry.Enabled = _entryTracksExpiry;
            dtpLineExpiry.Value = DateTime.Today;
            _expiryDateTouched = false;   // A-3 — تعبئة برمجية عند اختيار الصنف لا لمسة مستخدم

            // عرض المتاح في المخزون للوحدة المختارة
            _ = RefreshAvailableStockAsync();

            // Focus unit combo
            cmbUnit.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحميل بيانات المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private async Task OpenProductSelectionPopupAsync()
    {
        // G6-F3 Minor 5 — لا يُفتح منتقي الأصناف في وضع العرض ولا على مستند مقفل/غير قابل للتحرير (F3 لا يُنتج شيئاً حينها).
        if (!_documentStarted || !IsEditable) return;

        // الحارس الثاني (TASK-075): لا يُفتح منتقي الأصناف بلا مخزن محدد — إشعار عربي + تركيز على المستودع
        // عبر البيت الواحد DefaultSelectionHelper. يغطي زر اختيار الصنف و F3 والباركود غير المسجّل.
        if (!DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse)) return;

        // ثبّت أي تحرير خلية جارٍ قبل فتح نافذة الاختيار (CellEndEdit متزامن)
        if (dgvItems.IsCurrentCellInEditMode) dgvItems.EndEdit();

        var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();
        if (cmbWarehouse.SelectedValue is short wid)
            dialog.WarehouseId = wid;

        // RULE-N268 — الكائن المحمَّل والوحدة المختارة (قد تكون null) يصلان عبر DataBack قبل الإغلاق فيُستهلكان بلا إعادة قراءة.
        ProductDto? picked = null;
        ProductUnitDto? pickedUnit = null;
        dialog.DataBack += (_, d) => { picked = d.Product; pickedUnit = d.Unit; };

        if (dialog.ShowDialog(this) != DialogResult.OK || picked is null)
        {
            // If we had a DGV return position, restore focus there even if cancelled
            ReturnFocusToDgvIfPending();
            return;
        }

        var product = picked;

        // If invoked from DGV (F3 while on a DGV cell), apply product to that DGV row
        if (_dgvSearchReturnRow >= 0 && _dgvSearchReturnRow < dgvItems.Rows.Count)
        {
            await ApplyProductToDgvRowAsync(_dgvSearchReturnRow, product, pickedUnit);
            _dgvSearchReturnCol = -1;
            _dgvSearchReturnRow = -1;
            return;
        }

        // Otherwise, apply to Quick Input bar
        if (!_editingLineKey.HasValue && IsDuplicateProduct(product.Id))
        {
            WarnDuplicateProduct();
            return;
        }

        await FillProductDetails(product, pickedUnit);
    }

    private void ReturnFocusToDgvIfPending()
    {
        if (_dgvSearchReturnRow >= 0 && _dgvSearchReturnRow < dgvItems.Rows.Count
            && _dgvSearchReturnCol >= 0 && _dgvSearchReturnCol < dgvItems.Columns.Count)
        {
            dgvItems.CurrentCell = dgvItems[_dgvSearchReturnCol, _dgvSearchReturnRow];
        }
        _dgvSearchReturnCol = -1;
        _dgvSearchReturnRow = -1;
    }

    // ═════════════════════════════════════════════════════════════════
    //  ENTRY PANEL — NAVIGATION
    // ═════════════════════════════════════════════════════════════════

    private void cmbUnit_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;                    // RULE-N191 — استهلك Enter فلا ينقله محرّك التنقل أيضاً
            e.SuppressKeyPress = true;

            if (cmbUnit.Tag == null || Convert.ToInt32(cmbUnit.Tag) <= 0)
            {
                clsDialogs.Warning("الرجاء اختيار منتج أولاً (امسح الباركود ثم Enter — أو F3 لقائمة الأصناف).");
                txtBarcode.Focus();
                return;
            }

            if (cmbUnit.SelectedValue == null || Convert.ToInt32(cmbUnit.SelectedValue) <= 0)
            {
                clsDialogs.Warning("الرجاء اختيار وحدة للمنتج.");
                cmbUnit.Focus();
                return;
            }

            txtQuantity.Focus();
            BeginInvoke(() => txtQuantity.SelectAll());
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            CancelEdit();
        }
    }

    private void txtQuantity_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;                    // RULE-N191 — استهلك Enter فلا ينقله محرّك التنقل أيضاً
            e.SuppressKeyPress = true;
            if (!clsValidation.IsPositiveDecimal(txtQuantity.Text))   // GAP-08b — بيت التحقق الواحد (RULE-N169)
            {
                clsDialogs.Warning("الرجاء إدخال كمية صحيحة (أكبر من صفر).");
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return;
            }
            SelectAllUnitPriceText();
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            CancelEdit();
        }
    }

    private void cmbUnitPrice_KeyDown(object? sender, KeyEventArgs e)
    {
        // التعبئة البرمجية جارية، أو القائمة المنسدلة مفتوحة: Enter والأسهم ملكها (اختيار العنصر وإغلاق القائمة)
        if (_isFillingUnitPriceChoices || cmbUnitPrice.DroppedDown) return;

        if (e.KeyCode is Keys.Up or Keys.Down)
        {
            if (cmbUnitPrice.Items.Count == 0) return;

            int index = cmbUnitPrice.SelectedIndex;
            if (e.KeyCode == Keys.Down)
                index = index < 0 || index >= cmbUnitPrice.Items.Count - 1 ? 0 : index + 1;
            else
                index = index <= 0 ? cmbUnitPrice.Items.Count - 1 : index - 1;

            cmbUnitPrice.SelectedIndex = index;      // يحدّث Text ⇒ TextChanged يعيد حساب إجمالي السطر
            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;                    // RULE-N191 — استهلك Enter فلا ينقله محرّك التنقل أيضاً
            e.SuppressKeyPress = true;
            if (!clsValidation.TryParseDecimal(cmbUnitPrice.Text, out decimal price) || price < 0)
            {
                clsDialogs.Warning("الرجاء إدخال سعر صحيح.");
                SelectAllUnitPriceText();
                return;
            }
            // Move to discount field
            txtLineDiscount.Focus();
            BeginInvoke(() => txtLineDiscount.SelectAll());
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.SuppressKeyPress = true;
            CancelEdit();
        }
    }

    private async void txtLineDiscount_KeyDown(object? sender, KeyEventArgs e)
    {
        try
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;               // RULE-N191 — استهلك Enter فلا ينقله محرّك التنقل أيضاً
                e.SuppressKeyPress = true;

                // الحقل المعطّل لا يستقبل تركيزاً ⇒ يُثبَّت السطر مباشرةً من حقل الخصم.
                if (!dtpLineExpiry.Enabled)
                {
                    await AddOrUpdateRowAsync();
                    return;
                }

                dtpLineExpiry.Focus();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CancelEdit();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع في معالجة مفتاح حقل الخصم");
            Cursor = Cursors.Default;
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// Enter على تاريخ الانتهاء ⇒ إضافة/تعديل السطر، و Escape ⇒ إلغاء التحرير.
    /// </summary>
    private async void dtpLineExpiry_KeyDown(object? sender, KeyEventArgs e)
    {
        try
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;                // RULE-N153 — Enter في لوحة الإدخال يضيف السطر ولا ينقله محرّك التنقل
                e.SuppressKeyPress = true;
                await AddOrUpdateRowAsync();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CancelEdit();
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع في معالجة مفتاح تاريخ الانتهاء");
            Cursor = Cursors.Default;
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>A-3 — لمسة المستخدم على تاريخ الانتهاء: التعبئة البرمجية تُصفَّر بعد الإسناد فلا تُعدّ لمسة.</summary>
    private void dtpLineExpiry_ValueChanged(object? sender, EventArgs e)
        => _expiryDateTouched = true;

    // ═════════════════════════════════════════════════════════════════
    //  ENTRY PANEL — RECALC / ADD / UPDATE / CANCEL
    // ═════════════════════════════════════════════════════════════════

    private bool IsDuplicateProduct(int productId, Guid? excludeKey = null)
        => _lines.Any(l => l.ProductId == productId && (!excludeKey.HasValue || l.LineKey != excludeKey.Value));

    private void ResetEntryState()
    {
        _editingLineKey = null;
        _editingOriginalItem = null;
        tsmiCancelEdit.Enabled = false;
        ClearEntryPanel();
        dgvItems.Refresh(); // تحديث عرض تاريخ الانتهاء/الخصم بعد التعديل (الخصائص لا تُطلق إشعارًا)
        foreach (DataGridViewRow r in dgvItems.Rows)
            r.DefaultCellStyle.BackColor = Color.White;
        btnAddLine.Text = "➕ إضافة";
        btnAddLine.BackColor = ThemeHelper.Success;    // حالة الإضافة — نفس لون المصمّم (RULE-N134)
        btnCancelLine.Enabled = false;
        gbEntry.Text = "إضافة صنف";
    }

    private void RecalculateLineTotal(object? sender, EventArgs? e)
    {
        decimal qty = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal q) ? q : 0m;
        decimal price = clsValidation.TryParseDecimal(cmbUnitPrice.Text, out decimal p) ? p : 0m;
        decimal discount = clsValidation.TryParseDecimal(txtLineDiscount.Text, out decimal d) ? d : 0m;
        decimal total = (qty * price) - discount;
        if (total < 0m) total = 0m;
        lblLineTotal.Text = clsFormat.Money(total);
    }

    private async void btnAddLine_Click(object? sender, EventArgs? e)
    {
        try
        {
            await AddOrUpdateRowAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في إضافة/تعديل السطر");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private void btnCancelLine_Click(object? sender, EventArgs? e)
    {
        CancelEdit();
    }

    /// <summary>
    /// تبديل السماح بالتحرير المباشر داخل شبكة الأصناف (منع/سماح) — لا يغيّر حالة المستند
    /// ولا يمسّ لوحة الإدخال ولا زر «تعديل».
    /// </summary>
    private void btnToggleGridEdit_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsLocked || !IsEditable) return;

            // إنهاء أي تحرير جارٍ قبل القفل/التبديل
            if (dgvItems.IsCurrentCellInEditMode)
                dgvItems.EndEdit();

            _inlineGridEditingEnabled = !_inlineGridEditingEnabled;
            UpdateUIState();

            if (dgvItems.CanFocus)
                dgvItems.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تبديل السماح بالتحرير داخل شبكة الأصناف");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// "تعديل" — يحمّل السطر المحدد في شبكة الأصناف إلى لوحة الإدخال للتحرير.
    /// </summary>
    private void btnEditRow_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsLocked)
            {
                clsDialogs.Info("الفاتورة مقفلة (مرحّلة أو ملغاة) — لا يمكن تعديل الأصناف.");
                return;
            }

            int rowIndex = dgvItems.CurrentRow?.Index ?? -1;
            if (rowIndex < 0 || rowIndex >= _lines.Count)
            {
                clsDialogs.Info("اختر سطراً من الجدول أولاً.");
                return;
            }

            LoadRowForEditing(rowIndex);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تعديل السطر المحدد");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// "حذف" — يحذف السطر المحدد من قائمة أصناف الفاتورة بعد تأكيد.
    /// </summary>
    private void btnDeleteRow_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsLocked)
            {
                clsDialogs.Info("الفاتورة مقفلة (مرحّلة أو ملغاة) — لا يمكن تعديل الأصناف.");
                return;
            }

            if (dgvItems.CurrentRow is null || _lines.Count == 0)
            {
                clsDialogs.Info("اختر سطراً من الجدول أولاً.");
                return;
            }

            DeleteSelectedRow();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في حذف السطر المحدد");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// "تحديث بيانات الأصناف" — يعيد تحميل القوائم والأسعار وأرصدة المستودع (مسح الكاش).
    /// </summary>
    private async void btnRefreshCatalog_Click(object? sender, EventArgs e)
    {
        try
        {
            if (IsLocked) return;

            Cursor = Cursors.WaitCursor;

            _productUnitsCache.Clear();
            _warehouseStockForWarehouseId = -1;
            _warehouseStockBase.Clear();

            // حفظ اختيار المستخدم قبل إعادة الربط (فاتورة جديدة): LoadLookups يعيد الربط بـisNewDocument=true
            // فيمحو الاختيار اليدوي أو إلغاء «افتراضي» — يُعاد كما كان بعد التحديث.
            bool wasDefaultLocked = chkDefaultWarehouse.Checked;
            bool wasCashBoxDefaultLocked = chkDefaultCashBox.Checked;
            short warehouseIdBefore = cmbWarehouse.SelectedValue is short savedWarehouseId ? savedWarehouseId : (short)0;
            int cashBoxIdBefore = cmbCashBox.SelectedValue is int savedCashBoxId ? savedCashBoxId : 0;

            await LoadLookups();                 // إعادة تحميل المستودعات والصناديق

            // إعادة تطبيق اختيارات الفاتورة المفتوحة بعد إعادة تحميل القوائم (مسودة قيد التعديل)
            // (العميل المختار في _selectedCustomerId/_selectedCustomerName فلا يتأثر بإعادة تحميل القوائم)
            if (_invoice != null)
            {
                // فاتورة محفوظة: يُلغى قفل «افتراضي» أولاً فيبقى الكومبو مفعّلاً على قيم المستند
                chkDefaultWarehouse.Checked = false;
                if (cmbWarehouse.DataSource != null && _invoice.WarehouseId > 0)
                    cmbWarehouse.SelectedValue = Convert.ToInt16(_invoice.WarehouseId);
                chkDefaultCashBox.Checked = false;
                if (cmbCashBox.DataSource != null && _invoice.CashBoxId is int cbId && cbId > 0)
                    cmbCashBox.SelectedValue = cbId;
            }
            else
            {
                // فاتورة جديدة: إن لم يكن «افتراضي» مقفلاً قبل التحديث تُعاد اختيارات المستخدم كما كانت
                // (بما فيها «بلا اختيار»)؛ وإن كان مقفلاً يبقى ما ضبطه الربط (الافتراضي المحفوظ).
                if (!wasDefaultLocked)
                {
                    chkDefaultWarehouse.Checked = false;   // يُبقي الكومبو مفعّلاً
                    if (warehouseIdBefore > 0)
                        cmbWarehouse.SelectedValue = Convert.ToInt16(warehouseIdBefore);
                    else
                        cmbWarehouse.SelectedIndex = -1;
                }

                if (!wasCashBoxDefaultLocked)
                {
                    chkDefaultCashBox.Checked = false;     // يُبقي الكومبو مفعّلاً
                    if (cashBoxIdBefore > 0)
                        cmbCashBox.SelectedValue = cashBoxIdBefore;
                    else
                        cmbCashBox.SelectedIndex = -1;
                }
            }

            await RefreshAvailableStockAsync();  // إعادة قراءة رصيد المستودع الحالي

            dgvItems.Refresh();
            clsDialogs.Success("تم تحديث بيانات الأصناف والأرصدة.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث بيانات الأصناف");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task AddOrUpdateRowAsync()
    {
        if (IsLocked)
        {
            clsDialogs.Info("الفاتورة مقفلة (مرحّلة أو ملغاة) — لا يمكن تعديل الأصناف.");
            return;
        }

        if (!ValidateEntryFields()) return;

        int productId = Convert.ToInt32(cmbUnit.Tag!);
        int productUnitId = Convert.ToInt32(cmbUnit.SelectedValue!);
        // القراءة من بيت التحقق نفسه الذي حكم في ValidateEntryFields (RULE-N169) —
        // فلا يمرّ حقل قرأه محرّك التحقق ويرفضه decimal.Parse بلغة أخرى.
        decimal quantity = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal parsedQty) ? parsedQty : 0m;
        decimal unitPrice = clsValidation.TryParseDecimal(cmbUnitPrice.Text, out decimal up) ? up : 0m;
        decimal lineDiscount = clsValidation.TryParseDecimal(txtLineDiscount.Text, out decimal ld) ? ld : 0m;
        decimal conversionFactor = GetSelectedConversionFactor();
        // باركود السطر = باركود الوحدة المختارة في لوحة الإدخال (ProductUnits.Barcode)، لا نص الباركود
        // الممسوح: المسح يختار وحدةً ثم قد يغيّرها المستخدم، فتبقى هوية السطر تابعة لوحدته المسجَّلة.
        string barcode = LineBarcodeFor(cmbUnit.SelectedItem as ProductUnitDto);
        string productName = lblProductName.Text;
        string unitName = cmbUnit.Text;
        var editingLine = _editingLineKey.HasValue
            ? _lines.FirstOrDefault(l => l.LineKey == _editingLineKey.Value)
            : null;
        DateTime? lineExpiry = ResolveEntryExpiryDate(productId, editingLine);

        // خصم السطر لا يتجاوز قيمة السطر (الكمية × السعر) — نفس تقييد شبكة الأصناف.
        // بدونه يُعرض إجمالي السطر مقصوصاً عند الصفر بينما يُرسل إجمالي سالب (شاشة ≠ محفوظ).
        decimal lineMaxDiscount = Math.Max(0m, quantity * unitPrice);
        if (lineDiscount > lineMaxDiscount)
        {
            lineDiscount = lineMaxDiscount;
            txtLineDiscount.Text = lineDiscount.ToString("G");   // يُعيد حساب المعروض عبر TextChanged
            clsDialogs.Info(
                $"لا يمكن أن يتجاوز خصم السطر قيمة السطر ({clsFormat.Money(lineMaxDiscount)}).\n" +
                $"تم تقييد الخصم إلى {clsFormat.Money(lineMaxDiscount)}.");
        }

        // ── MERGE QUANTITY: if product already exists, add qty to existing row ──
        if (!_editingLineKey.HasValue)
        {
            var existingRow = _lines.FirstOrDefault(l => l.ProductId == productId && l.ProductUnitId == productUnitId);
            if (existingRow != null)
            {
                decimal newQty = existingRow.Quantity + quantity;
                existingRow.ConversionFactor = conversionFactor;
                if (!await IsStockSufficientAsync(productId, newQty, conversionFactor, existingRow.LineKey))
                {
                    txtQuantity.Focus();
                    txtQuantity.SelectAll();
                    return;
                }
                existingRow.Quantity = newQty;
                // الخصم لا يتجاوز قيمة السطر بعد الدمج (الكمية المدمجة × السعر)
                if (lineDiscount > 0m)
                    existingRow.DiscountAmount = Math.Min(lineDiscount, Math.Max(0m, newQty * existingRow.UnitPrice));
                // A-3: «غير معروفة» ⇒ لا يُمحى تاريخ سطر قائم؛ ووضع المرتجع: التاريخ من سطر الفاتورة الأصلية لا من الشاشة.
                if (_documentMode == SalesDocumentMode.Sale && !IsTrackExpiryUnknown(productId))
                    existingRow.ExpiryDate = lineExpiry;
                ResetEntryState();
                CalculateTotals();
                txtBarcode.Focus();
                return;
            }
        }

        // ── Early stock validation (وحدات أساسية) ──
        if (!await IsStockSufficientAsync(productId, quantity, conversionFactor, _editingLineKey))
        {
            txtQuantity.Focus();
            txtQuantity.SelectAll();
            return;
        }

        if (_editingLineKey.HasValue)
        {
            // ── Update existing row ──
            var row = _lines.FirstOrDefault(l => l.LineKey == _editingLineKey.Value);
            if (row != null)
            {
                row.ProductId = productId;
                row.ProductCode = barcode;
                row.Barcode = barcode;
                row.ProductName = productName;
                row.UnitName = unitName;
                row.ProductUnitId = productUnitId;
                row.ConversionFactor = conversionFactor;
                row.Quantity = quantity;
                row.UnitPrice = unitPrice;
                row.DiscountAmount = lineDiscount;
                if (_documentMode == SalesDocumentMode.Sale) row.ExpiryDate = lineExpiry;
            }
        }
        else
        {
            // ── Add new row ──
            _lines.Add(new InvoiceLineItem
            {
                ProductId = productId,
                ProductCode = barcode,
                Barcode = barcode,
                ProductName = productName,
                UnitName = unitName,
                ProductUnitId = productUnitId,
                ConversionFactor = conversionFactor,
                Quantity = quantity,
                UnitPrice = unitPrice,
                DiscountAmount = lineDiscount,
                ExpiryDate = lineExpiry
            });
        }

        ResetEntryState();
        CalculateTotals();
        txtBarcode.Focus();
    }

    private void CancelEdit()
    {
        if (_editingLineKey.HasValue && _editingOriginalItem != null)
        {
            var row = _lines.FirstOrDefault(l => l.LineKey == _editingLineKey.Value);
            if (row != null)
            {
                // Restore original item
                row.ProductId = _editingOriginalItem.ProductId;
                row.ProductCode = _editingOriginalItem.ProductCode;
                row.Barcode = _editingOriginalItem.Barcode;
                row.ProductName = _editingOriginalItem.ProductName;
                row.UnitName = _editingOriginalItem.UnitName;
                row.ProductUnitId = _editingOriginalItem.ProductUnitId;
                row.ConversionFactor = _editingOriginalItem.ConversionFactor;
                row.Quantity = _editingOriginalItem.Quantity;
                row.UnitPrice = _editingOriginalItem.UnitPrice;
                row.DiscountAmount = _editingOriginalItem.DiscountAmount;
                row.ExpiryDate = _editingOriginalItem.ExpiryDate;
                row.LineId = _editingOriginalItem.LineId;   // RULE-N254: يُحفظ LineId المحفوظ عند إلغاء التعديل
            }
        }

        ResetEntryState();
        txtBarcode.Focus();
    }

    private void ClearEntryPanel()
    {
        txtBarcode.Clear();
        txtItemCode.Text = string.Empty;
        lblProductName.Text = "";
        cmbUnit.DataSource = null;
        cmbUnit.Tag = null;
        _isFillingUnitPriceChoices = true;
        try
        {
            cmbUnitPrice.Items.Clear();
            cmbUnitPrice.SelectedIndex = -1;
            cmbUnitPrice.Text = string.Empty;
        }
        finally
        {
            _isFillingUnitPriceChoices = false;
        }
        txtQuantity.Text = "1";
        txtLineDiscount.Text = "0";
        lblLineTotal.Text = clsFormat.Money(0m);

        // تاريخ الانتهاء: يُفعَّل تلقائياً لصنف «ينتهي؟ = نعم» فقط (غير محدد افتراضياً)
        _entryTracksExpiry = false;
        dtpLineExpiry.Value = DateTime.Today;
        dtpLineExpiry.Enabled = false;
        _expiryDateTouched = false;   // A-3 — تعبئة برمجية (سطر جديد/تصفير) لا لمسة مستخدم

        // إلغاء أي استعلام مخزون جارٍ + إعادة ضبط نص المتاح
        _stockLookupToken++;
        _expiryLookupToken++;
        if (lblAvailable != null) lblAvailable.Text = "المتوفر في المخزن: —";

        // تفقيط حيّ — إخفاء التلميح عند بدء سطر جديد
        liveTip?.Hide(pnlEntry);
    }

    private bool ValidateEntryFields()
    {
        if (cmbUnit.Tag == null || Convert.ToInt32(cmbUnit.Tag) <= 0)
        {
            clsDialogs.Warning("الرجاء اختيار منتج أولاً (امسح الباركود ثم Enter — أو F3 لقائمة الأصناف).");
            txtBarcode.Focus();
            return false;
        }

        if (cmbUnit.SelectedValue == null || Convert.ToInt32(cmbUnit.SelectedValue) <= 0)
        {
            clsDialogs.Warning("الرجاء اختيار الوحدة.");
            cmbUnit.Focus();
            return false;
        }

        if (!clsValidation.IsPositiveDecimal(txtQuantity.Text))   // GAP-08b — بيت التحقق الواحد (RULE-N169)
        {
            clsDialogs.Warning("الرجاء إدخال كمية صحيحة (أكبر من صفر).");
            txtQuantity.Focus();
            txtQuantity.SelectAll();
            return false;
        }

        if (!clsValidation.TryParseDecimal(cmbUnitPrice.Text, out decimal price) || price < 0)
        {
            clsDialogs.Warning("الرجاء إدخال سعر صحيح.");
            SelectAllUnitPriceText();
            return false;
        }

        return true;
    }

    // ═════════════════════════════════════════════════════════════════
    //  ENTRY PANEL — AUTO SELECT
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// Selects the current value when a field receives focus —
    /// typing overwrites immediately instead of appending.
    /// </summary>
    private void NumericTextBox_Enter(object? sender, EventArgs e)
    {
        switch (sender)
        {
            case TextBox txt:
                BeginInvoke(() => txt.SelectAll());
                break;
            case NumericUpDown num:
                BeginInvoke(() => num.Select(0, num.Text.Length));
                break;
            case ComboBox cmb:
                BeginInvoke(() => cmb.SelectAll());
                break;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  DGV — INLINE EDITING & EVENTS
    // ═════════════════════════════════════════════════════════════════

    private void dgvItems_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        try
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvItems.Rows.Count) return;

            // الفاتورة مقفلة (مرحّلة/ملغاة) — منع أي تحرير
            if (IsLocked)
            {
                e.Cancel = true;
                return;
            }

            if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvItems.Columns.Count) { e.Cancel = true; return; }
            if (_isApplyingGridEdit) { e.Cancel = true; return; }

            // التحرير المباشر مقصور على الأعمدة الآمنة (وحدة · كمية · سعر · خصم)
            if (!EditableDgvColumns.Contains(e.ColumnIndex)) { e.Cancel = true; return; }
            if (e.RowIndex >= _lines.Count) { e.Cancel = true; return; }

            var line = _lines[e.RowIndex];

            // snapshot كامل للسطر قبل أي تعديل — لأي فشل تحقق لاحق
            _gridEditLineKey = line.LineKey;
            _gridEditSnapshot = line.Clone();

            // خلية الوحدة: جهّز قائمتها من الكاش المحمّل فقط (متزامن — بلا انتظار)
            if (e.ColumnIndex == colUnit.Index && line.ProductId > 0
                && _productUnitsCache.TryGetValue(line.ProductId, out var units))
            {
                PrepareUnitComboCell(e.RowIndex, units, line.UnitName);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء بدء تحرير خلية في شبكة الأصناف");
            e.Cancel = true;
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private void dgvItems_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (dgvItems.CurrentCell == null) return;

        if (dgvItems.CurrentCell.ColumnIndex == colUnit.Index)
        {
            if (e.Control is ComboBox cmb)
            {
                cmb.FlatStyle = FlatStyle.Flat;
                cmb.DropDownStyle = ComboBoxStyle.DropDownList;
                cmb.BackColor = GreenThemeHelper.SelectionBack; // خلفية الخلية النشطة أثناء التحرير (RULE-N54)
            }
        }
        else if (dgvItems.CurrentCell.ColumnIndex == colQuantity.Index
              || dgvItems.CurrentCell.ColumnIndex == colUnitPrice.Index
              || dgvItems.CurrentCell.ColumnIndex == colDiscount.Index)
        {
            if (e.Control is TextBox txt)
            {
                txt.KeyPress -= NumericTextBox_KeyPress;
                txt.KeyPress += NumericTextBox_KeyPress;
            }
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  تاريخ الانتهاء داخل الشبكة — للعرض فقط (يُعدَّل من لوحة الإدخال + زر «تعديل»)
    // ═════════════════════════════════════════════════════════════════

    private const string ExpiryDateFormat = "yyyy/MM/dd";

    private async Task ApplyProductToDgvRowAsync(int rowIndex, ProductDto product, ProductUnitDto? preferredUnit = null)
    {
        // Check duplicate: skip if editing the same row that already has this product
        if (rowIndex >= _lines.Count || _lines[rowIndex].ProductId != product.Id)
        {
            if (IsDuplicateProduct(product.Id, rowIndex < _lines.Count ? _lines[rowIndex].LineKey : null))
            {
                WarnDuplicateProduct();
                return;
            }
        }

        var (units, baseUnit) = await GetUnitsWithDefaultAsync(product.Id);

        // ── الوحدة المختارة في نافذة البحث (إن وُجدت) وإلا الوحدة الأساسية ──
        var preferred = preferredUnit != null ? units.FirstOrDefault(u => u.Id == preferredUnit.Id) : null;
        var chosenUnit = preferred ?? baseUnit;

        // ── Early stock validation (وحدات أساسية) — includes the row's CURRENT quantity ──
        decimal existingQty = rowIndex < _lines.Count ? _lines[rowIndex].Quantity : 0m;
        decimal requestedQty = existingQty > 0 ? existingQty : 1m;
        Guid? excludeKey = rowIndex < _lines.Count ? _lines[rowIndex].LineKey : null;
        decimal conversionFactor = chosenUnit != null && chosenUnit.ConversionFactor > 0m ? chosenUnit.ConversionFactor : 1m;

        if (!await IsStockSufficientAsync(product.Id, requestedQty, conversionFactor, excludeKey))
            return;

        InvoiceLineItem line;
        if (rowIndex < _lines.Count)
        {
            line = _lines[rowIndex];
        }
        else
        {
            line = new InvoiceLineItem();
            _lines.Add(line);
        }

        line.ProductId = product.Id;
        // باركود السطر يتبع الوحدة المسجَّلة عليه (المسموحة أو المختارة) لا باركود الوحدة الأساسية
        string lineBarcode = LineBarcodeFor(chosenUnit);
        line.ProductCode = lineBarcode;
        line.Barcode = lineBarcode;
        line.ProductName = product.Name;
        line.UnitName = chosenUnit?.UnitName ?? product.UnitName ?? "";
        line.ProductUnitId = chosenUnit?.Id ?? 0;
        line.ConversionFactor = conversionFactor;
        line.UnitPrice = chosenUnit is { SalePrice: > 0m } ? chosenUnit.SalePrice : 0m;   // السعر الحالي للوحدة المختارة
        if (line.Quantity <= 0) line.Quantity = 1m;

        if (_documentMode == SalesDocumentMode.SaleReturn)
        {
            // G6-F3 M4 — وضع المرتجع: تاريخ الانتهاء يُؤخذ من سطر الفاتورة الأصلية ولا يُملأ من الشاشة.
            line.ExpiryDate = null;
        }
        else
        {
            // أقرب تاريخ انتهاء ساري لدفعات الصنف في المستودع المختار — لصنف «ينتهي؟ = نعم» فقط (RULE-N217)
            _trackExpiryByProduct[product.Id] = product.TrackExpiry;
            _unknownTrackExpiry.Remove(product.Id);   // صارت القيمة معروفة — تزول حالة «غير معروفة»
            DateOnly? nearestExpiryForProduct = product.TrackExpiry
                ? await GetNearestExpiryDateAsync(product.Id)
                : null;
            // RULE-N235 — صنف «ينتهي؟ = نعم» بلا دفعة سارية بتاريخ ⇒ اليوم (كما مسارَي الإدخال الآخرَين).
            line.ExpiryDate = product.TrackExpiry
                ? (nearestExpiryForProduct?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today)
                : (DateTime?)null;
        }

        // Set combo cell data source AND selected value (متزامن من الكاش المحمَّل)
        if (rowIndex < dgvItems.Rows.Count)
            PrepareUnitComboCell(rowIndex, units, line.UnitName);

        CalculateTotals();
    }

    /// <summary>
    /// إنهاء تحرير خلية في شبكة الأصناف — متزامن (لا انتظار): يقرأ السطر عبر <see cref="_gridEditLineKey"/>،
    /// يبني الحالة الجديدة من snapshot + قيمة الخلية المحرَّرة، يتحقق (وحدة · كمية · سعر · خصم · مخزون من كاش
    /// أرصدة المستودع)، ثم يثبّت النموذج أو يُرجِع الحالة الأصلية كاملة ويعرض رسالة عربية واحدة.
    /// </summary>
    private void dgvItems_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (_isApplyingGridEdit) return;

        var snapshot = _gridEditSnapshot;
        var lineKey = _gridEditLineKey;
        _gridEditSnapshot = null;
        _gridEditLineKey = null;

        if (snapshot == null || !lineKey.HasValue) return;

        try
        {
            if (IsLocked) return; // الفاتورة مقفلة — لا تحرير
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            int colIndex = e.ColumnIndex;
            if (!EditableDgvColumns.Contains(colIndex)) return;

            var line = _lines.FirstOrDefault(l => l.LineKey == lineKey.Value);
            if (line == null) return;

            int rowIndex = _lines.IndexOf(line);
            if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count) return;

            var cell = dgvItems.Rows[rowIndex].Cells[colIndex];
            var candidate = snapshot.Clone();
            string? failureMessage = null;
            bool stockRelevantChange = false;

            if (colIndex == colUnit.Index)
            {
                string unitName = cell.Value?.ToString() ?? string.Empty;
                if (string.Equals(unitName, snapshot.UnitName ?? string.Empty, StringComparison.Ordinal))
                {
                    // لم تتغيّر الوحدة — لا حاجة لفحص جديد
                }
                else if (!_productUnitsCache.TryGetValue(candidate.ProductId, out var units) || units.Count == 0)
                {
                    failureMessage = "تعذر التحقق من وحدات الصنف — أعد اختيار الوحدة.";
                }
                else
                {
                    var matched = units.FirstOrDefault(u => string.Equals(u.UnitName, unitName, StringComparison.Ordinal));
                    if (matched == null)
                    {
                        failureMessage = $"الوحدة «{unitName}» غير موجودة لهذا الصنف.";
                    }
                    else
                    {
                        candidate.UnitName = matched.UnitName;
                        candidate.ProductUnitId = matched.Id;
                        candidate.ConversionFactor = matched.ConversionFactor > 0m ? matched.ConversionFactor : 1m;
                        candidate.UnitPrice = matched.SalePrice > 0m ? matched.SalePrice : 0m;
                        stockRelevantChange = true;
                    }
                }
            }
            else if (colIndex == colQuantity.Index)
            {
                if (!TryReadCellDecimal(cell.Value, out decimal qty) || qty <= 0m)
                {
                    failureMessage = "الكمية يجب أن تكون أكبر من صفر.";
                }
                else
                {
                    candidate.Quantity = qty;
                    stockRelevantChange = qty != snapshot.Quantity;
                }
            }
            else if (colIndex == colUnitPrice.Index)
            {
                if (!TryReadCellDecimal(cell.Value, out decimal price) || price < 0m)
                    failureMessage = "الرجاء إدخال سعر صحيح.";
                else
                    candidate.UnitPrice = price;
            }
            else if (colIndex == colDiscount.Index)
            {
                if (!TryReadCellDecimal(cell.Value, out decimal discount) || discount < 0m)
                    failureMessage = "قيمة الخصم غير صحيحة. يجب أن تكون رقماً أكبر من أو يساوي صفر.";
                else
                    candidate.DiscountAmount = discount;
            }

            // فحص المخزون (متزامن من كاش أرصدة المستودع) عند تغيّر الكمية أو الوحدة فقط
            if (failureMessage == null && stockRelevantChange
                && !IsStockSufficientSync(candidate.ProductId, candidate.Quantity,
                        candidate.ConversionFactor, candidate.LineKey, out string stockMessage))
            {
                failureMessage = stockMessage;
            }

            string? infoMessage = null;
            string discountTooltip = string.Empty;

            if (failureMessage == null)
            {
                decimal maxDiscount = Math.Max(0m, candidate.Quantity * candidate.UnitPrice);
                if (candidate.DiscountAmount > maxDiscount)
                {
                    candidate.DiscountAmount = maxDiscount;
                    discountTooltip = $"تم تقييد الخصم إلى {clsFormat.Money(maxDiscount)} (الكمية × السعر)";
                    infoMessage = $"لا يمكن أن يتجاوز الخصم قيمة السطر ({clsFormat.Money(maxDiscount)}).\nتم تقييد الخصم إلى {clsFormat.Money(maxDiscount)}.";
                }
            }

            if (failureMessage != null)
            {
                CopyLineValues(line, snapshot);
                ApplyModelToGridRow(rowIndex, line);
                SetDiscountCellTooltip(rowIndex, string.Empty);
                CalculateTotals();
                clsDialogs.Warning(failureMessage);
                return;
            }

            CopyLineValues(line, candidate);
            ApplyModelToGridRow(rowIndex, line);
            SetDiscountCellTooltip(rowIndex, discountTooltip);
            CalculateTotals();
            if (infoMessage != null) clsDialogs.Info(infoMessage);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في إنهاء تحرير خلية الفاتورة");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>نسخ كل حقول السطر (المربوطة وغير المربوطة) — البيت الواحد لاسترجاع snapshot أو تثبيت حالة ناجحة.</summary>
    private static void CopyLineValues(InvoiceLineItem target, InvoiceLineItem source)
    {
        target.LineId = source.LineId;   // RULE-N254: معرّف السطر من قاعدة البيانات (0 للجديد) لا يُفقد عند التحرير/الاسترجاع
        target.ProductId = source.ProductId;
        target.ProductCode = source.ProductCode;
        target.Barcode = source.Barcode;
        target.ProductName = source.ProductName;
        target.UnitName = source.UnitName;
        target.ProductUnitId = source.ProductUnitId;
        target.ConversionFactor = source.ConversionFactor;
        target.Quantity = source.Quantity;
        target.UnitPrice = source.UnitPrice;
        target.UnitCost = source.UnitCost;
        target.DiscountAmount = source.DiscountAmount;
        target.ExpiryDate = source.ExpiryDate;
    }

    /// <summary>يعيد تعبئة خلايا الصف من نموذج السطر تحت حارس إعادة الدخول.</summary>
    private void ApplyModelToGridRow(int rowIndex, InvoiceLineItem line)
    {
        if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count) return;

        bool previousGuard = _isApplyingGridEdit;
        _isApplyingGridEdit = true;
        try
        {
            var row = dgvItems.Rows[rowIndex];
            row.Cells[colBarcode.Index].Value = line.Barcode;
            row.Cells[colQuantity.Index].Value = line.Quantity;
            row.Cells[colUnitPrice.Index].Value = line.UnitPrice;
            row.Cells[colDiscount.Index].Value = line.DiscountAmount;
            row.Cells[colLineTotal.Index].Value = line.LineTotal;
            row.Cells[colExpiry.Index].Value = line.ExpiryDate;

            if (_productUnitsCache.TryGetValue(line.ProductId, out var units))
                PrepareUnitComboCell(rowIndex, units, line.UnitName);
        }
        finally
        {
            _isApplyingGridEdit = previousGuard;
        }
    }

    private void SetDiscountCellTooltip(int rowIndex, string text)
    {
        if (rowIndex < 0 || rowIndex >= dgvItems.Rows.Count) return;
        dgvItems.Rows[rowIndex].Cells[colDiscount.Index].ToolTipText = text;
    }

    /// <summary>قراءة رقم من قيمة خلية: الأرقام المباشرة تُقرأ كما هي، والنص يمرّ ببيت القراءة الواحد.</summary>
    private static bool TryReadCellDecimal(object? value, out decimal result)
    {
        result = 0m;
        if (value is null or DBNull) return false;
        if (value is decimal dec) { result = dec; return true; }
        if (value is int i) { result = i; return true; }
        if (value is long l) { result = l; return true; }
        if (value is short s) { result = s; return true; }
        if (value is double dbl) { result = (decimal)dbl; return true; }
        if (value is float fl) { result = (decimal)fl; return true; }
        return clsValidation.TryParseDecimal(value.ToString(), out result);
    }

    private void dgvItems_KeyDown(object? sender, KeyEventArgs e)
    {
        if (IsLocked) return;

        if (e.KeyCode == Keys.Delete && dgvItems.CurrentRow != null && !dgvItems.IsCurrentCellInEditMode && dgvItems.CurrentRow.Index >= 0 && dgvItems.CurrentRow.Index < _lines.Count)
        {
            e.SuppressKeyPress = true;
            DeleteSelectedRow();
        }
    }

    private void dgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colDelete.Index && e.RowIndex >= 0)
        {
            e.Value = GetTrashIcon();
            e.FormattingApplied = true;
        }
        else if (e.ColumnIndex == colUnit.Index && e.RowIndex >= 0 && e.RowIndex < _lines.Count)
        {
            // Display UnitName from model since we removed DataPropertyName
            e.Value = _lines[e.RowIndex].UnitName ?? "";
            e.FormattingApplied = true;
        }
        else if (e.ColumnIndex == colExpiry.Index && e.RowIndex >= 0)
        {
            // تاريخ الانتهاء: yyyy/MM/dd — و"‏—" عند عدم تحديد تاريخ
            var expiry = e.RowIndex < _lines.Count
                ? _lines[e.RowIndex].ExpiryDate
                : (DateTime?)null;

            e.Value = expiry.HasValue ? expiry.Value.ToString(ExpiryDateFormat) : "—";
            e.FormattingApplied = true;
        }
    }

    private static Image? _trashIcon;
    private static Image GetTrashIcon()
    {
        if (_trashIcon != null) return _trashIcon;

        var bmp = new Bitmap(20, 20);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pen = new Pen(ThemeHelper.Danger, 2f);   // نفس لون أزرار الحذف (RULE-N54)

        float cx = 10, top = 3, bot = 17;
        float lidW = 7, lidH = 2;

        g.DrawLine(pen, cx - lidW, top + lidH, cx + lidW, top + lidH);
        g.DrawRectangle(pen, cx - lidW + 1, top + lidH, (lidW * 2) - 2, bot - top - lidH);
        g.DrawLine(pen, cx - 3, top + lidH + 3, cx - 3, bot - 2);
        g.DrawLine(pen, cx, top + lidH + 3, cx, bot - 2);
        g.DrawLine(pen, cx + 3, top + lidH + 3, cx + 3, bot - 2);

        _trashIcon = bmp;
        return _trashIcon;
    }

    private void dgvItems_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (IsLocked) return; // الفاتورة مقفلة — لا حذف
        if (e.RowIndex < 0 || e.ColumnIndex != colDelete.Index) return;
        if (e.RowIndex >= _lines.Count) return;
        if (dgvItems.IsCurrentCellInEditMode) return;

        bool wasEditing = _editingLineKey == _lines[e.RowIndex].LineKey;
        _lines.RemoveAt(e.RowIndex);
        if (wasEditing) ResetEntryState();
        CalculateTotals();
    }

    private void dgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (IsLocked) return; // الفاتورة مقفلة
        if (e.RowIndex < 0 || e.RowIndex >= _lines.Count) return;
        if (dgvItems.IsCurrentCellInEditMode) return;

        LoadRowForEditing(e.RowIndex);
    }

    private void dgvItems_CellEnter(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var col = dgvItems.Columns[e.ColumnIndex];
        if (col == null || col.ReadOnly) return;

        // Auto-select all text when entering TextBox cells
        // EditMode=EditOnEnter already handles entering edit mode
        if (dgvItems.EditingControl is TextBox txt)
        {
            BeginInvoke(() => txt.SelectAll());
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  DGV KEYBOARD NAVIGATION ENGINE
    //  Editable order: Unit → Quantity → Price → Discount → Quick Input Barcode
    //  (يُبنى في المُنشئ من فهارس الأعمدة الفعلية — لا فهارس ثابتة)
    // ═════════════════════════════════════════════════════════════════

    private int[] EditableDgvColumns = Array.Empty<int>();
    private int _dgvSearchReturnCol = -1;
    private int _dgvSearchReturnRow = -1;

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // ── Global shortcuts ──
        if (keyData == Keys.F1)
        {
            txtBarcode.Focus();
            BeginInvoke(() => txtBarcode.SelectAll());
            return true;
        }

        if (keyData == Keys.F3)
        {
            // If focused on DGV, store position to return after search
            if (dgvItems.Focused && dgvItems.CurrentCell != null)
            {
                _dgvSearchReturnCol = dgvItems.CurrentCell.ColumnIndex;
                _dgvSearchReturnRow = dgvItems.CurrentCell.RowIndex;
            }
            else
            {
                _dgvSearchReturnCol = -1;
                _dgvSearchReturnRow = -1;
            }
            _ = OpenProductSelectionPopupAsync();
            return true;
        }

        if (keyData == Keys.F5)
        {
            // F5 = تحديث بيانات الأصناف — يُنفَّذ عبر الاختصار الموحّد (RULE-N47)
            // (كان سابقاً ينقل التركيز إلى «المدفوع» — أُزيل لصالح معيار الاختصارات).
            return base.ProcessCmdKey(ref msg, keyData);
        }

        if (keyData == Keys.F12)
        {
            _ = SaveInvoiceAsync(false);
            return true;
        }

        // ── F2: Start editing current DGV cell ──
        if (keyData == Keys.F2 && dgvItems.Focused && dgvItems.CurrentCell != null)
        {
            var col = dgvItems.Columns[dgvItems.CurrentCell.ColumnIndex];
            if (col != null && !col.ReadOnly)
            {
                dgvItems.BeginEdit(false);
                if (dgvItems.EditingControl is TextBox txt)
                    BeginInvoke(() => txt.SelectAll());
            }
            return true;
        }

        // ── Esc: Cancel DGV inline edit ──
        if (keyData == Keys.Escape && dgvItems.Focused && dgvItems.IsCurrentCellInEditMode)
        {
            dgvItems.CancelEdit();
            return true;
        }

        // ── Esc: Cancel entry panel edit mode ──
        if (keyData == Keys.Escape && _editingLineKey.HasValue)
        {
            CancelEdit();
            return true;
        }

        // ── Enter: DGV keyboard navigation engine ──
        if (keyData == Keys.Enter && dgvItems.Focused && dgvItems.CurrentCell != null)
        {
            int col = dgvItems.CurrentCell.ColumnIndex;
            int row = dgvItems.CurrentCell.RowIndex;
            if (row < 0) return base.ProcessCmdKey(ref msg, keyData);

            // Commit any active edit first
            if (dgvItems.IsCurrentCellInEditMode)
                dgvItems.EndEdit();

            // Find position of current column in the editable columns array
            int posInEditable = Array.IndexOf(EditableDgvColumns, col);

            if (posInEditable < 0)
            {
                // On a ReadOnly column — jump to first editable column of same row
                dgvItems.CurrentCell = dgvItems[EditableDgvColumns[0], row];
                return true;
            }

            // Move to next editable column in the same row
            if (posInEditable < EditableDgvColumns.Length - 1)
            {
                dgvItems.CurrentCell = dgvItems[EditableDgvColumns[posInEditable + 1], row];
            }
            else
            {
                // Was on last editable column (Price) → go back to Quick Input Barcode
                txtBarcode.Focus();
                BeginInvoke(() => txtBarcode.SelectAll());
            }
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// تمرير شبكة الأصناف بعجلة الماوس حتى لو لم تكن الشبكة هي العنصر النشط.
    /// (عندما تكون الشبكة نشطة تصل الرسالة إليها مباشرةً فلا تحدث مضاعفة.)
    /// </summary>
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        try
        {
            if (dgvItems is { IsDisposed: false, Visible: true } grid
                && grid.RowCount > 1
                && grid.ClientRectangle.Contains(grid.PointToClient(Cursor.Position)))
            {
                int lines = SystemInformation.MouseWheelScrollLines;
                if (lines <= 0) lines = 3;

                int notches = e.Delta / SystemInformation.MouseWheelScrollDelta;
                if (notches == 0) notches = e.Delta > 0 ? 1 : -1;

                int current = grid.FirstDisplayedScrollingRowIndex;
                if (current < 0) current = 0;

                int target = Math.Clamp(current - (notches * lines), 0, grid.RowCount - 1);
                if (target != grid.FirstDisplayedScrollingRowIndex)
                    grid.FirstDisplayedScrollingRowIndex = target;

                return; // تم التعامل مع العجلة داخل الشبكة
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تمرير شبكة الأصناف بعجلة الماوس");
        }

        base.OnMouseWheel(e);
    }

    private async void LoadRowForEditing(int rowIndex)
    {
        try
        {
            if (IsLocked) return; // الفاتورة مقفلة — لا تعديل
            if (rowIndex < 0 || rowIndex >= _lines.Count) return;

            Cursor = Cursors.WaitCursor;

            var row = _lines[rowIndex];
            int productId = row.ProductId;
            string productName = row.ProductName ?? "";
            string barcode = row.Barcode ?? row.ProductCode ?? "";

            _editingOriginalItem = row.Clone();
            _editingLineKey = row.LineKey;

            // Load units (prefer saved unit id, then saved unit name)
            var (units, selectedUnit) = await GetUnitsWithDefaultAsync(productId, row.ProductUnitId, row.UnitName);

            // Fill entry panel
            txtBarcode.Text = barcode;
            lblProductName.Text = productName;
            txtItemCode.Text = productId.ToString();
            cmbUnit.Tag = productId; // قبل DataSource — يمنع استعلام مخزون قديم

            _suppressUnitPrice = true;
            try
            {
                cmbUnit.DisplayMember = "UnitName";
                cmbUnit.ValueMember = "Id";
                cmbUnit.DataSource = new List<ProductUnitDto>(units);
                if (selectedUnit != null)
                    cmbUnit.SelectedValue = selectedUnit.Id;
                else if (units.Count > 0)
                    cmbUnit.SelectedIndex = 0;
            }
            finally
            {
                _suppressUnitPrice = false;
            }

            txtQuantity.Text = row.Quantity.ToString("G");
            FillUnitPriceChoices(selectedUnit ?? cmbUnit.SelectedItem as ProductUnitDto,
                setRetailPrice: false, savedPrice: row.UnitPrice);   // يحدّد القيمة المطابقة دون تغيير السعر المحفوظ
            txtLineDiscount.Text = row.DiscountAmount.ToString("G");

            // تاريخ انتهاء السطر — كاش «هل الصنف ينتهي؟» مرة واحدة (A-3: فشل القراءة = «غير معروفة» فلا يُعطَّل الحقل ولا يُمحى التاريخ)
            await CacheTrackExpiryAsync(productId);
            dtpLineExpiry.Value = row.ExpiryDate ?? DateTime.Today;
            _entryTracksExpiry = EntryTracksExpiryFor(productId);
            dtpLineExpiry.Enabled = _entryTracksExpiry && _documentMode == SalesDocumentMode.Sale;
            _expiryDateTouched = false;   // A-3 — بدء تعديل سطر محفوظ: القيمة المحفوظة لا لمسة مستخدم بعد

            RecalculateLineTotal(null, null);

            // تحديث المتاح في المخزون للوحدة المحفوظة
            _ = RefreshAvailableStockAsync();

            // Set editing mode
            btnAddLine.Text = "✏️ تعديل";
            btnAddLine.BackColor = ThemeHelper.Warning;    // وضع التعديل — نفس لون المصمّم (RULE-N134)
            btnCancelLine.Enabled = true;
            tsmiCancelEdit.Enabled = true;
            gbEntry.Text = row.LineId > 0
                ? $"تعديل السطر {row.LineId} — {productName}"
                : $"تعديل السطر — {productName}";   // RULE-N254: لا رقم مشتق من ترتيب الصف

            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                r.DefaultCellStyle.BackColor = Color.White;
            }
            dgvItems.Rows[rowIndex].DefaultCellStyle.BackColor = GreenThemeHelper.SelectionBack;

            txtBarcode.Focus();
            txtBarcode.SelectAll();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل السطر رقم {RowIndex} للتحرير", rowIndex);
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void DeleteSelectedRow()
    {
        if (IsLocked) return; // الفاتورة مقفلة — لا حذف
        if (dgvItems.CurrentRow?.DataBoundItem is not InvoiceLineItem line)
            return;

        if (!clsDialogs.Confirm("هل أنت متأكد من حذف هذا الصنف من الفاتورة؟")) return;

        bool wasEditing = _editingLineKey == line.LineKey;
        _lines.Remove(line);

        if (wasEditing)
        {
            ResetEntryState();
        }

        CalculateTotals();
    }

    // ═════════════════════════════════════════════════════════════════
    //  BUTTON HANDLERS (Designer wires these to Click)
    // ═════════════════════════════════════════════════════════════════

    private async void btnSaveDraft_Click(object? sender, EventArgs e) => await SaveInvoiceAsync(false);
    private async void btnPost_Click(object? sender, EventArgs e) => await SaveInvoiceAsync(true);

    private async void btnCancelInvoice_Click(object? sender, EventArgs e)
    {
        // TASK-017 — الإلغاء يتبع وضع المستند: المرتجع بعقده (_returnApi.CancelAsync).
        if (_documentMode == SalesDocumentMode.SaleReturn)
        {
            await CancelReturnAsync();
            return;
        }

        // G6 — قاعدة المالك 2026-12-26 (RULE-N263): لا تُلغى فاتورة المبيعات المُرحَّلة — تُعكس بمرتجع بيع
        // (كامل أو جزئي). حارس واجهة مكافئ لرفض الخدمة (الزر مخفي في وضع الفاتورة؛ الحارس للنقر البرمجي/الاختصار).
        clsDialogs.Info("لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع بيع (كامل أو جزئي)");
    }

    private async void btnPrintA4_Click(object? sender, EventArgs e)
        => await PrintInvoiceAsync(_invoicePrinter, "A4", summary: chkPrintSummary.Checked);

    private async void btnPrintReceipt_Click(object? sender, EventArgs e)
        => await PrintInvoiceAsync(_receiptPrinter, "القصيرة");

    /// <summary>
    /// طباعة الفاتورة. عندما يكون الطابعة A4 (IInvoicePrinter) وخيار "طباعة فاتورة إجمالية" مفعّلاً
    /// تُطبع نسخة إجمالية مختصرة، وإلا تُطبع المعاينة العادية. الإيصال القصير لا يدعم النسخة الإجمالية.
    /// </summary>
    private async Task PrintInvoiceAsync(IPrinterService printer, string label, bool summary = false)
    {
        if (_invoice == null) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var settingsRes = await _settingsApi.GetSettingsAsync();
            if (!settingsRes.IsSuccess)
            {
                clsDialogs.Error("فشل تحميل إعدادات الطباعة: " + settingsRes.Error);
                return;
            }

            // إعدادات المتجر تأتي dynamic من واجهة Desktop (StoreSettingsDto في الوضع الحقيقي،
            // ExpandoObject في وضع التجربة) — تُوحَّد إلى StoreSettingsDto قبل الطباعة.
            object? settingsValue = settingsRes.Value;
            var storeSettings = settingsValue as StoreSettingsDto ?? ToStoreSettings(settingsValue);

            var storeInfo = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDto(storeSettings);
            var printInvoice = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDto(_invoice);
            var printItems = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDtos(_invoice.Items);
            var printTotals = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToTotalsPrintDto(_invoice);

            if (summary && printer is IInvoicePrinter invoicePrinter)
            {
                // نسخة إجمالية مختصرة (بدون تفاصيل السطور)
                invoicePrinter.PrintSummaryPreview(printInvoice, printItems, printTotals, storeInfo);
                return;
            }

            printer.PrintPreview(printInvoice, printItems, printTotals, storeInfo);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في طباعة الفاتورة {Label}", label);
            clsDialogs.Error("حدث خطأ أثناء الطباعة. تم تسجيل التفاصيل في السجل.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// يوحّد إعدادات المتجر القادمة من واجهة Desktop إلى <see cref="StoreSettingsDto"/>
    /// (الوضع الحقيقي يعيد StoreSettingsDto، ووضع التجربة يعيد كائنًا ديناميكيًا).
    /// </summary>
    private static StoreSettingsDto ToStoreSettings(object? value)
    {
        if (value is StoreSettingsDto dto) return dto;

        if (value is IDictionary<string, object?> map)
        {
            object? Raw(string key) => map.TryGetValue(key, out var v) ? v : null;
            string? Text(string key) => Raw(key) as string;
            bool Flag(string key) => Raw(key) is bool b && b;
            int Count(string key, int fallback) => Raw(key) is int i ? i : fallback;

            return new StoreSettingsDto(
                Id: 0,
                StoreName: Text("storeName") ?? string.Empty,
                Phone: Text("phone"),
                Address: Text("address"),
                LogoPath: Text("logoPath"),
                Email: Text("email"),
                EnableStockAlerts: Flag("enableStockAlerts"),
                AllowNegativeStock: Flag("allowNegativeStock"),
                InvoicePrefix: Text("invoicePrefix") ?? string.Empty,
                BackupPath: Text("backupPath"),
                BackupScheduleTime: Text("backupScheduleTime"),
                BackupRetentionDays: Count("backupRetentionDays", 30),
                UpdateServerUrl: Text("updateServerUrl"),
                SignaturePath: Text("signaturePath"));
        }

        return new StoreSettingsDto(0, string.Empty, null, null, null, null,
            false, false, string.Empty);
    }

    private void btnClose_Click(object? sender, EventArgs e) => this.Close();

    // ═════════════════════════════════════════════════════════════════
    //  NEW INVOICE / SALES RETURN
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// "فاتورة جديدة" — يتأكد من عدم فقدان سطور غير محفوظة ثم يبدأ فاتورة/مرتجعاً فارغاً في الوضع الحالي.
    /// </summary>
    private void btnNew_Click(object? sender, EventArgs e)
    {
        try
        {
            if (!ConfirmDiscardUnsavedLines()) return;

            _invoice = null;
            _returnDoc = null;
            _createdReturnId = null;
            _documentStarted = true;            // بدء المستند فعلياً — هنا فقط تُفتح الحقول ويُحمَّل الرقم
            ResetForm(loadNextNumber: true);   // هنا فقط يُحمَّل الرقم التالي الحقيقي من التسلسل
            UpdateUIState();
            CalculateTotals();

            txtBarcode.Focus();
            txtBarcode.SelectAll();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء بدء مستند بيع جديد");
            clsDialogs.Error(_documentMode == SalesDocumentMode.SaleReturn
                ? "حدث خطأ أثناء بدء مرتجع جديد. يرجى المحاولة مرة أخرى."
                : "حدث خطأ أثناء بدء فاتورة جديدة. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>
    /// تأكيد بدء مستند جديد عند وجود سطور غير محفوظة.
    /// </summary>
    private bool ConfirmDiscardUnsavedLines()
    {
        // G6-F3 Minor 10 — الحكم موحّد مع حارس الإغلاق HasUnsavedChanges: سطور محفوظة في الشبكة
        // أو صنف محمَّل نصفياً/باركود في لوحة الإدخال لم يُضَف بعد.
        bool hasPendingEntry = _editingLineKey.HasValue
            || cmbUnit.Tag != null
            || !string.IsNullOrWhiteSpace(txtBarcode.Text);

        if (!_lines.Any(l => l.ProductId > 0) && !hasPendingEntry) return true;

        return clsDialogs.Confirm(_documentMode == SalesDocumentMode.SaleReturn
            ? "هل تريد بدء مرتجع جديد؟ سيتم فقدان البيانات غير المحفوظة."
            : "هل تريد بدء فاتورة جديدة؟ سيتم فقدان البيانات غير المحفوظة.");
    }

    // ═════════════════════════════════════════════════════════════════
    //  المتاح في المخزون (لكل وحدة) — TASK 2
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يحدّث lblAvailable من رصيد المستودع (وحدات أساسية) بعد قسمته على معامل تحويل الوحدة المختارة،
    /// ويضم بجانبه أقرب تاريخ انتهاء ساري لدفعات الصنف في المستودع المختار.
    /// مثال: "المتوفر في المخزن: 12 كرتون (144 حبة) | أقرب انتهاء: 2027/01/01" — ويتجاهل النتائج القديمة (race guard).
    /// </summary>
    private async Task RefreshAvailableStockAsync()
    {
        if (lblAvailable == null || IsDisposed) return;

        int productId = cmbUnit.Tag != null ? Convert.ToInt32(cmbUnit.Tag) : 0;
        if (productId <= 0 || cmbWarehouse.SelectedValue is not short wid || wid <= 0)
        {
            _expiryLookupToken++;
            lblAvailable.Text = "المتوفر في المخزن: —";
            return;
        }

        decimal factor = GetSelectedConversionFactor();
        string unitName = (cmbUnit.SelectedItem as ProductUnitDto)?.UnitName ?? string.Empty;
        if (string.IsNullOrWhiteSpace(unitName)) unitName = cmbUnit.Text;

        string baseUnitName = "الوحدة الأساسية";
        if (_productUnitsCache.TryGetValue(productId, out var units))
            baseUnitName = units.FirstOrDefault(u => u.IsBaseUnit)?.UnitName ?? baseUnitName;

        int token = ++_stockLookupToken;
        int expiryToken = ++_expiryLookupToken;

        // أقرب تاريخ انتهاء ساري للصنف في المستودع المختار — لا يكسر مسار الإدخال عند فشله.
        DateOnly? nearestExpiry = await GetNearestExpiryDateAsync(productId);
        string expirySuffix = nearestExpiry.HasValue
            ? $" | أقرب انتهاء: {nearestExpiry.Value.ToString(ExpiryDateFormat, System.Globalization.CultureInfo.InvariantCulture)}"
            : " | بلا تاريخ انتهاء";

        // رصيد المستودع بالوحدات الأساسية — يُحمَّل مرة واحدة لكل مستودع
        if (!await EnsureWarehouseStockAsync(wid))
        {
            if (token == _stockLookupToken)
            {
                lblAvailable.Text = "المتوفر في المخزن: —" + expirySuffix;
                ApplyAutoEntryExpiry(nearestExpiry, productId, expiryToken);
            }
            return;
        }
        if (!_warehouseStockBase.TryGetValue(productId, out decimal baseQty))
        {
            if (token == _stockLookupToken)
            {
                lblAvailable.Text = "المتوفر في المخزن: —" + expirySuffix;
                ApplyAutoEntryExpiry(nearestExpiry, productId, expiryToken);
            }
            return;
        }

        // ── تجاهل نتيجة قديمة (تغيّر المنتج/المستودع أثناء الاستعلام) ──
        if (token != _stockLookupToken) return;
        if (cmbUnit.Tag == null || Convert.ToInt32(cmbUnit.Tag) != productId) return;

        decimal inUnit = factor > 0m ? baseQty / factor : baseQty;
        string unitLabel = string.IsNullOrWhiteSpace(unitName) ? baseUnitName : unitName.Trim();
        lblAvailable.Text = $"المتوفر في المخزن: {clsFormat.Quantity(inUnit)} {unitLabel} ({clsFormat.Quantity(baseQty)} {baseUnitName}){expirySuffix}";
        ApplyAutoEntryExpiry(nearestExpiry, productId, expiryToken);
    }

    /// <summary>
    /// أقرب تاريخ انتهاء ساري (غير منتهٍ) لدفعات الصنف ذات رصيد متبقٍ في المستودع المختار
    /// (<c>cmbWarehouse.SelectedValue</c>) — النداء الفاشل يُسجَّل تحذيراً ويُعيد <c>null</c> فلا يكسر الإدخال.
    /// </summary>
    private async Task<DateOnly?> GetNearestExpiryDateAsync(int productId)
    {
        try
        {
            if (productId <= 0 || cmbWarehouse.SelectedValue is not short wid || wid <= 0) return null;

            var result = await _inventoryBatchApi.GetByProductAsync(productId, wid);
            if (!result.IsSuccess || result.Value is null)
            {
                Log.Warning("تعذر جلب دفعات الصنف {ProductId} من المستودع {WarehouseId}: {Error}",
                    productId, wid, result.Error);
                return null;
            }

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            DateOnly? nearest = null;
            foreach (var batch in result.Value)
            {
                if (batch.WarehouseId != wid) continue;
                if (batch.QuantityRemaining <= 0m) continue;
                if (!batch.ExpiryDate.HasValue) continue;

                DateOnly expiry = batch.ExpiryDate.Value;
                if (expiry < today) continue;                       // منتهي — لا يُحتسب

                if (nearest is null || expiry < nearest.Value) nearest = expiry;
            }

            return nearest;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر جلب أقرب تاريخ انتهاء للصنف {ProductId}", productId);
            return null;
        }
    }

    /// <summary>
    /// يحفظ «هل الصنف ينتهي؟» (<c>ProductDto.TrackExpiry</c>) لمعرّف صنف **مرة واحدة** — لا نداء متكرّر ولا
    /// <c>Task.WhenAll</c>. فشل القراءة لا يكسر الشاشة **ولا يُسجَّل «لا ينتهي»**: يُسجَّل في
    /// <see cref="_unknownTrackExpiry"/> (A-3) فلا يُعطَّل حقل الانتهاء ولا يُمحى تاريخ محفوظ.
    /// </summary>
    private async Task CacheTrackExpiryAsync(int productId)
    {
        if (productId <= 0 || _trackExpiryByProduct.ContainsKey(productId) || _unknownTrackExpiry.Contains(productId)) return;

        var result = await _productApi.GetByIdAsync(productId, default);
        if (result.IsSuccess && result.Value is not null)
        {
            _trackExpiryByProduct[productId] = result.Value.TrackExpiry;
            _unknownTrackExpiry.Remove(productId);
        }
        else
        {
            Log.Warning("تعذر قراءة «هل الصنف ينتهي؟» للصنف {ProductId}: {Error}", productId, result.Error);
            // فشل القراءة = «غير معروفة» لا «لا ينتهي» (A-3): لا يُعطَّل حقل الانتهاء ولا يُمحى تاريخ محفوظ.
            _unknownTrackExpiry.Add(productId);
        }
    }

    /// <summary>هل الصنف مسجَّل «ينتهي؟ = نعم» بحسب الكاش؟ (غير موجود في الكاش ⇒ false).</summary>
    private bool TrackExpiryFor(int productId)
        => productId > 0
        && _trackExpiryByProduct.TryGetValue(productId, out bool tracksExpiry)
        && tracksExpiry;

    /// <summary>حالة «غير معروفة» (A-3): فشل قراءة الصنف — لا نعرف هل ينتهي أم لا.</summary>
    private bool IsTrackExpiryUnknown(int productId)
        => productId > 0
           && !_trackExpiryByProduct.ContainsKey(productId)
           && _unknownTrackExpiry.Contains(productId);

    /// <summary>
    /// هل يُفعَّل حقل الانتهاء للصنف؟ المعروف «ينتهي؟ = نعم» أو «غير معروفة» (A-3) ⇒ true،
    /// فيبقى الحقل مفعّلاً ولا يُمحى تاريخ مدخل والحكم للخدمة.
    /// </summary>
    private bool EntryTracksExpiryFor(int productId)
    {
        if (_trackExpiryByProduct.TryGetValue(productId, out bool tracksExpiry)) return tracksExpiry;
        return IsTrackExpiryUnknown(productId);
    }

    /// <summary>
    /// تاريخ الانتهاء الذي يُكتب في السطر: المعروف «ينتهي؟ = نعم» ⇒ قيمة الحقل، «لا» ⇒ null؛
    /// وحالة «غير معروفة» (A-3) ⇒ لا يُلفَّق تاريخ اليوم — يبقى تاريخ السطر المحفوظ إن وُجد وإلا null
    /// والحكم للخدمة. وفي وضع المرتجع لا يُكتب تاريخ من الشاشة (المصدر الوحيد سطر الفاتورة الأصلية).
    /// </summary>
    private DateTime? ResolveEntryExpiryDate(int productId, InvoiceLineItem? editingLine)
    {
        if (_documentMode == SalesDocumentMode.SaleReturn) return null;

        if (_trackExpiryByProduct.TryGetValue(productId, out bool tracksExpiry))
            return tracksExpiry ? dtpLineExpiry.Value.Date : (DateTime?)null;

        // «غير معروفة» (A-3): لمسة المستخدم على الحقل تُقدَّم على التاريخ المحفوظ؛ وإن لم يلمسه
        // يبقى تاريخ السطر المحفوظ (أو null) — بلا تلفيق تاريخ اليوم.
        if (_expiryDateTouched) return dtpLineExpiry.Value.Date;
        return editingLine?.ExpiryDate;
    }

    /// <summary>
    /// تعبئة حقل «تاريخ الانتهاء» تلقائياً للسطر الجديد فقط (لا يمسّ تاريخ سطر محفوظ أثناء التعديل)،
    /// مع احترام حارس التسابق وعدم التعديل أثناء التعبئة البرمجية (<see cref="_isUpdating"/>).
    /// </summary>
    private void ApplyAutoEntryExpiry(DateOnly? nearestExpiry, int productId, int expiryToken)
    {
        if (expiryToken != _expiryLookupToken) return;
        if (_isUpdating) return;
        if (_editingLineKey.HasValue) return;
        if (cmbUnit.Tag == null || Convert.ToInt32(cmbUnit.Tag) != productId) return;

        // «هل الصنف ينتهي؟» من الكاش (يُملأ عند اختيار الصنف) — صنف لا ينتهي لا يُعبَّأ له تاريخ أبداً
        bool tracksExpiry = TrackExpiryFor(productId);
        bool unknownTrackExpiry = IsTrackExpiryUnknown(productId);
        _entryTracksExpiry = EntryTracksExpiryFor(productId) && _documentMode == SalesDocumentMode.Sale;

        if (unknownTrackExpiry)
        {
            // A-3: «غير معروفة» ⇒ يُترك الحقل مفعّلاً بلا لفق تاريخ «اليوم» ولا محو تاريخ سطر محفوظ، والحكم للخدمة.
            dtpLineExpiry.Enabled = _entryTracksExpiry;
            return;
        }

        if (tracksExpiry)
        {
            dtpLineExpiry.Enabled = _entryTracksExpiry;
            dtpLineExpiry.Value = nearestExpiry.HasValue
                ? nearestExpiry.Value.ToDateTime(TimeOnly.MinValue)
                : DateTime.Today;
            _expiryDateTouched = false;   // تعبئة تلقائية لا لمسة مستخدم
        }
        else
        {
            dtpLineExpiry.Enabled = false;
            dtpLineExpiry.Value = DateTime.Today;
            _expiryDateTouched = false;   // تعبئة تلقائية لا لمسة مستخدم
        }
    }

    private async void cmbUnit_SelectedIndexChanged(object? sender, EventArgs e)
    {
        try
        {
            if (IsDisposed) return;

            if (!_suppressUnitPrice && cmbUnit.SelectedItem is ProductUnitDto unit)
                FillUnitPriceChoices(unit, setRetailPrice: true);   // قيم الوحدة الجديدة + عودة للتجزئة

            if (_isUpdating) return;
            await RefreshAvailableStockAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث المتاح في المخزون بعد تغيير الوحدة");
        }
    }

    private async void cmbWarehouse_SelectedIndexChanged_RefreshAvailable(object? sender, EventArgs e)
    {
        try
        {
            if (_isUpdating || IsDisposed) return;
            await RefreshAvailableStockAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحديث المتاح في المخزون بعد تغيير المستودع");
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  SAVE LOGIC (PRESERVED)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// يحلّ وحدة السطر فعلياً: المخزّنة في السطر، ثم من كاش وحدات الصنف بالاسم، ثم أول وحدة.
    /// يعيد <c>0</c> عند تعذّر الحل.
    /// </summary>
    /// <remarks>
    /// <b>LEP-1 (TASK-017 D-8):</b> هذا هو البيت الواحد لحلّ الوحدة في الشاشة — وكان مسار الحفظ
    /// يسقط صامتاً إلى الوحدة رقم ١ عند غياب وحدة السطر، فيُسجَّل السطر بوحدة صنف آخر. الآن لا يوجد
    /// سقوط إلى الوحدة ١ إطلاقاً: تعذّر الحل ⇒ رفض عربي يُسمّي السطر في <see cref="_ValidateLineUnits"/>.
    /// </remarks>
    private int ResolveLineProductUnitId(InvoiceLineItem line)
    {
        if (line.ProductUnitId > 0) return line.ProductUnitId;

        if (_productUnitsCache.TryGetValue(line.ProductId, out var units))
        {
            var match = units.FirstOrDefault(u => u.UnitName == line.UnitName) ?? units.FirstOrDefault();
            if (match != null) return match.Id;
        }

        return 0;
    }

    /// <summary>
    /// بوابة الوحدة قبل أي حفظ (فاتورة أو مرتجع): كل سطر مُسنَد لصنف يجب أن تُحلّ وحدته،
    /// وإلا يُرفض برسالة عربية تُسمّي رقم السطر — ولا يُرسَل الطلب بوحدة مخترعة.
    /// </summary>
    private bool _ValidateLineUnits()
    {
        for (int i = 0; i < _lines.Count; i++)
        {
            var line = _lines[i];
            if (line.ProductId <= 0 || ResolveLineProductUnitId(line) > 0) continue;

            string unitMessage = $"السطر {i + 1}: لم تُحدَّد وحدة الصنف — أعد اختياره من لوحة الإضافة.";
            errorProvider.SetError(dgvItems, unitMessage);
            clsInputFeedback.ShowRejectTooltip(dgvItems, unitMessage, tooltip);
            dgvItems.Focus();
            clsDialogs.Warning(unitMessage);
            return false;
        }

        return true;
    }

    /// <summary>
    /// قواعد **النطاق** فقط — المال · المخزون · القفل: لا حكم «حقل مطلوب فارغ» هنا إطلاقاً
    /// (ذلك ملك <see cref="RequiredFieldHelper"/> وحده — RULE-N172): العميل والمستودع يُعلنان في
    /// <c>RequiredFieldHelper.Attach</c> بالمُنشئ ويُقيَّمان قبل هذه الدالة في <see cref="SaveInvoiceAsync"/>.
    /// <para>
    /// <b>قواعد النطاق</b>: وجود سطر واحد على الأقل · كمية &gt; 0 للسطر · سعر غير سالب ·
    /// خصم الفاتورة ≤ الإجمالي · قواعد أنواع الدفع الثلاثة (نقدي/آجل/مختلط) والعميل الحقيقي
    /// للآجل/المختلط عبر البيت الواحد <see cref="PaymentEntryHelper"/> (TASK-069). وحكم «الوحدة» صار في
    /// <see cref="_ValidateLineUnits"/> (LEP-1) ويُقيَّم قبلها. والترحيل يحرسه
    /// <see cref="IsLocked"/> قبلها في <see cref="SaveInvoiceAsync"/> (فاتورة مرحّلة/ملغاة لا تُحفظ).
    /// </para>
    /// </summary>
    private bool _ValidateRangeRules()
    {
        var errors = new List<string>();

        // Must have at least one product
        if (!_lines.Any(l => l.ProductId > 0))
        {
            errorProvider.SetError(dgvItems, "لم يتم إضافة أي منتج إلى الفاتورة");
            clsInputFeedback.ShowRejectTooltip(dgvItems, "لم يتم إضافة أي منتج إلى الفاتورة", tooltip);   // GAP-08b
            dgvItems.Focus();
            clsDialogs.Warning("أضف منتج واحد على الأقل");
            return false;
        }

        // Validate each line
        foreach (var line in _lines.Where(l => l.ProductId > 0))
        {
            if (line.Quantity <= 0)
                errors.Add($"الكمية يجب أن تكون أكبر من صفر ({line.ProductName})");
            if (line.UnitPrice < 0)
                errors.Add($"السعر لا يمكن أن يكون سالباً ({line.ProductName})");
            // الوحدة لم تعد تُفحص هنا: حكمها الواحد في _ValidateLineUnits (LEP-1) — يُسمّي رقم السطر
            // ويسبق هذه الدالة، فلا تتكرّر رسالتان لحالة واحدة (RULE-N172).
        }

        // Discount validation — يُحوَّل الخصم إلى مبلغ قبل المقارنة (يحترم مبلغ/نسبة)
        decimal subTotal = _lines.Where(l => l.ProductId > 0).Sum(l => l.LineTotal);
        decimal discountVal = ResolveInvoiceDiscount(subTotal).Amount;
        if (discountVal > subTotal && subTotal > 0)
            errors.Add("مبلغ الخصم لا يمكن أن يتجاوز إجمالي الفاتورة");

        // خصم النسبة (F-09-2): النموذج (TASK-059) يقبل النسبة 0..100 — و0 مقبولة وتُعامل كلا خصم،
        // فمنع الواجهة مقصور على ما يرفضه النموذج: نسبة > 100.
        if (cmbDiscountType.SelectedIndex == 1 && numInvoiceDiscount.Value > 100m)
        {
            errorProvider.SetError(numInvoiceDiscount, "نسبة الخصم يجب أن تكون بين 0 و 100");
            clsInputFeedback.ShowRejectTooltip(numInvoiceDiscount, "نسبة الخصم يجب أن تكون بين 0 و 100", tooltip);
            numInvoiceDiscount.Focus();
            errors.Add("نسبة الخصم يجب أن تكون بين 0 و 100.");
        }

        // ── Payment validation (TASK-069 — أنواع الدفع الثلاثة: نقدي · آجل · مختلط) ──
        // القاعدة الواحدة في البيت الواحد PaymentEntryHelper فلا تتكرّر هنا (RULE-N172).
        var paymentType = SelectedPaymentType;
        decimal totalPaid = txtPaid.DecimalValue;

        // Real invoice total (expenses) — shared threshold with server guard
        decimal totalAmount = ComputeTotalAmount();

        // العميل الحقيقي مطلوب فقط في الآجل/المختلط — «عميل نقدي» و«--- اختر عميل ---» مرفوضان.
        if (PaymentEntryHelper.RequiresParty(paymentType)
            && !PaymentEntryHelper.HasRealCustomer(_selectedCustomerId, _selectedCustomerName))
        {
            const string customerMessage = "البيع الآجل أو المختلط يتطلب اختيار عميل حقيقي (غير «عميل نقدي»).";
            errorProvider.SetError(txtSelectedCustomer, customerMessage);
            clsInputFeedback.ShowRejectTooltip(txtSelectedCustomer, customerMessage, tooltip);
            txtSelectedCustomer.Focus();
            errors.Add(customerMessage);
        }

        string? paymentError = PaymentEntryHelper.ValidatePaymentAmount(paymentType, totalPaid, totalAmount, isPurchase: false);
        if (paymentError is not null)
        {
            errorProvider.SetError(txtPaid, paymentError);
            clsInputFeedback.ShowRejectTooltip(txtPaid, paymentError, tooltip);
            txtPaid.Focus();
            errors.Add(paymentError);
        }

        if (errors.Count > 0)
        {
            clsDialogs.Warning(string.Join("\n", errors));
            return false;
        }

        return true;
    }

    // ── أنواع الدفع الثلاثة (TASK-069) ──
    private SalesSystem.DTO.Enums.PaymentType SelectedPaymentType
        => rbtnPaymentTypeCash.Checked ? SalesSystem.DTO.Enums.PaymentType.Cash
         : rbtnPaymentTypeCredit.Checked ? SalesSystem.DTO.Enums.PaymentType.Credit
         : rbtnPaymentTypeMixed.Checked ? SalesSystem.DTO.Enums.PaymentType.Mixed
         : SalesSystem.DTO.Enums.PaymentType.Cash;

    private void SetPaymentTypeChecked(SalesSystem.DTO.Enums.PaymentType type)
    {
        bool previous = _suppressPaymentTypeEvents;
        _suppressPaymentTypeEvents = true;
        try
        {
            rbtnPaymentTypeCash.Checked = type == SalesSystem.DTO.Enums.PaymentType.Cash;
            rbtnPaymentTypeCredit.Checked = type == SalesSystem.DTO.Enums.PaymentType.Credit;
            rbtnPaymentTypeMixed.Checked = type == SalesSystem.DTO.Enums.PaymentType.Mixed;
        }
        finally
        {
            _suppressPaymentTypeEvents = previous;
        }

        _lastPaymentType = type;
    }

    private void SetPaidTextSilently(string text)
    {
        bool previous = _suppressPaymentTypeEvents;
        _suppressPaymentTypeEvents = true;
        try
        {
            txtPaid.Text = text;
        }
        finally
        {
            _suppressPaymentTypeEvents = previous;
        }
    }

    private void PaymentType_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressPaymentTypeEvents || _isUpdating) return;
        if (sender is not RadioButton radio || !radio.Checked) return;
        if (_documentMode != SalesDocumentMode.Sale) return;
        if (!_documentStarted || !IsEditable) return;

        var requested = radio == rbtnPaymentTypeCash ? SalesSystem.DTO.Enums.PaymentType.Cash
            : radio == rbtnPaymentTypeCredit ? SalesSystem.DTO.Enums.PaymentType.Credit
            : SalesSystem.DTO.Enums.PaymentType.Mixed;

        if (requested == _lastPaymentType) return;

        _autoConvertedCreditToMixed = false;   // تغيير يدوي حقيقي ⇒ لا تحويل تلقائي لاحقاً

        var previousType = _lastPaymentType;
        string previousPaidText = txtPaid.Text;

        errorProvider.SetError(txtPaid, string.Empty);

        // درس L-31: عند التحويل إلى «آجل/مختلط» يُفرَّغ العميل النقدي (بمعرّفه الحقيقي) كي يعمل
        // حارس HasRealCustomer ومربع RequiredField بدل أن يبقى المعرّف الافتراضي في الطلب.
        bool currentIsCashCustomer = PaymentEntryHelper.IsCashCustomerName(_selectedCustomerName)
            || (_defaultCashCustomerId > 0 && _selectedCustomerId == _defaultCashCustomerId);
        if (PaymentEntryHelper.RequiresParty(requested) && currentIsCashCustomer)
            _ClearSelectedCustomer();

        if (requested == SalesSystem.DTO.Enums.PaymentType.Credit)
        {
            // آجل = بلا دفع الآن
            SetPaidTextSilently(clsFormat.Money(0m));
            _lastPaymentType = SalesSystem.DTO.Enums.PaymentType.Credit;
        }
        else if (requested == SalesSystem.DTO.Enums.PaymentType.Mixed)
        {
            _lastPaymentType = SalesSystem.DTO.Enums.PaymentType.Mixed;
        }
        else
        {
            _lastPaymentType = SalesSystem.DTO.Enums.PaymentType.Cash;
        }

        if (PaymentEntryHelper.RequiresParty(requested)
            && !PaymentEntryHelper.HasRealCustomer(_selectedCustomerId, _selectedCustomerName))
        {
            var picked = PaymentEntryHelper.PickCustomerForDeferredSale(_serviceProvider, this);
            if (picked is null)
            {
                SetPaymentTypeChecked(previousType);
                SetPaidTextSilently(previousPaidText);
                _autoConvertedCreditToMixed = false;
                if (!PaymentEntryHelper.RequiresParty(previousType))
                    _ApplyDefaultCashCustomerIfNone();   // رجوع إلى نقدي ⇒ العميل النقدي بمعرّفه الحقيقي
                clsDialogs.Info("لم يتم اختيار عميل؛ تم الرجوع إلى نوع الدفع السابق.", "نوع الدفع");
                CalculateTotals();
                return;
            }

            errorProvider.SetError(txtSelectedCustomer, string.Empty);
            RequiredFieldHelper.Clear(this);
            bool wasUpdating = _isUpdating;
            _isUpdating = true;
            try
            {
                _SetSelectedCustomer(picked.Id, picked.Name);
            }
            finally
            {
                _isUpdating = wasUpdating;
            }
            errorProvider.SetError(txtSelectedCustomer, string.Empty);
            _lastPaymentType = requested;
        }
        else if (PaymentEntryHelper.RequiresParty(requested))
        {
            errorProvider.SetError(txtSelectedCustomer, string.Empty);
        }

        if (requested == SalesSystem.DTO.Enums.PaymentType.Cash)
            _ApplyDefaultCashCustomerIfNone();   // تحويل إلى نقدي بلا عميل ⇒ العميل النقدي بمعرّفه الحقيقي

        if (requested == SalesSystem.DTO.Enums.PaymentType.Mixed)
        {
            decimal total = ComputeTotalAmount();
            decimal paid = txtPaid.DecimalValue;
            if (paid <= 0m || paid >= total)
            {
                SetPaidTextSilently(clsFormat.Money(0m));
            }
            txtPaid.Focus();
            txtPaid.SelectAll();
        }
        else if (requested == SalesSystem.DTO.Enums.PaymentType.Credit)
        {
            txtPaid.Focus();
            txtPaid.SelectAll();
        }

        CalculateTotals();
    }

    private void txtPaid_TextChanged_PaymentTypeConversion(object? sender, EventArgs e)
    {
        if (_suppressPaymentTypeEvents || _isUpdating) return;
        if (_documentMode != SalesDocumentMode.Sale) return;
        if (!_documentStarted || !IsEditable) return;

        var current = SelectedPaymentType;
        decimal total = ComputeTotalAmount();
        decimal paid = txtPaid.DecimalValue;
        var newType = current;

        if (current == SalesSystem.DTO.Enums.PaymentType.Credit && paid > 0m)
        {
            newType = PaymentEntryHelper.ResolveAfterPaidEdit(
                SalesSystem.DTO.Enums.PaymentType.Credit, paid, total);
            if (newType != current)
                _autoConvertedCreditToMixed = newType == SalesSystem.DTO.Enums.PaymentType.Mixed;
        }
        else if (current == SalesSystem.DTO.Enums.PaymentType.Mixed
            && _autoConvertedCreditToMixed
            && total > 0m && paid >= total)
        {
            // «مختلط» الناتج تلقائياً يكتمل دفعه ⇒ «نقدي»؛ والمختار يدوياً لا يتحول.
            newType = SalesSystem.DTO.Enums.PaymentType.Cash;
            _autoConvertedCreditToMixed = false;
        }

        if (newType == current) return;

        SetPaymentTypeChecked(newType);
        clsDialogs.Info(PaymentEntryHelper.ConversionMessage(newType), "تحويل نوع الدفع");
        errorProvider.SetError(txtPaid, string.Empty);
        CalculateTotals();
    }

    /// <summary>إعلام بقية الشاشات بتغيّر مخزون أصناف الفاتورة بعد الترحيل (تناظراً مع شاشة المشتريات).</summary>
    private void PublishStockChangedForLines()
    {
        try
        {
            foreach (var productId in _lines.Where(l => l.ProductId > 0).Select(l => l.ProductId).Distinct())
                EventBus.Publish(new StockChangedMessage(productId));
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر نشر حدث تغيير المخزون لأصناف فاتورة البيع");
        }
    }

    private async Task SaveInvoiceAsync(bool post)
    {
        // حارس «وضع العرض» (RULE-N149): Ctrl+Enter / Ctrl+S / F12 تستدعي الدالة مباشرة رغم تعطيل الزرّين —
        // فلا حفظ لمستند لم يبدأه المستخدم بزر «فاتورة جديدة» ولا لمستند محفوظ لم يُربط.
        if (!_documentStarted) return;

        // G6-F3 M3 — حارس «حفظ جارٍ»: لا تُنفَّذ F12 / Ctrl+S / Ctrl+Enter مرتين خلال الحفظ فتتكرر الفاتورة/الرقم التسلسلي.
        if (_isSaving) return;

        // TASK-017 — الشاشة نفسها لمستندين: وضع المرتجع يذهب إلى مساره الخاص ولا يلمس مسار الفاتورة.
        if (_documentMode == SalesDocumentMode.SaleReturn)
        {
            await SaveReturnAsync(post);
            return;
        }

        // ثبّت أي تحرير خلية جارٍ قبل التحقق (CellEndEdit متزامن الآن)
        if (dgvItems.IsCurrentCellInEditMode) dgvItems.EndEdit();

        // ── ما قبل الحفظ (تحقق + تأكيد) داخل حارس: المستدعي async void فلا يجوز تسريب استثناء ──
        int enteredInvoiceNo = 0;
        try
        {
            errorProvider.Clear();

            // الفاتورة مقفلة (مرحّلة/ملغاة) — لا حفظ ولا ترحيل
            if (IsLocked)
            {
                clsDialogs.Info("الفاتورة مقفلة (مرحّلة أو ملغاة) — لا يمكن تعديلها أو ترحيلها مرة أخرى.");
                return;
            }

            // (1) الحقول المطلوبة — الحكم والعَلم في البيت الواحد RequiredFieldHelper (RULE-N172/RULE-N184):
            //     يُوسَم كل ناقص (أيقونة ✗ + ومضة رفض) ثم ينتقل المؤشر إلى أوله.
            if (!RequiredFieldHelper.Validate(this))
            {
                if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
                return;
            }

            // (1ب) وحدة كل سطر — لا سقوط صامت إلى الوحدة 1 (LEP-1 / TASK-017 D-8).
            if (!_ValidateLineUnits()) return;

            // (2) قواعد النطاق (المال · المخزون · القفل) — باقية حرفياً في _ValidateRangeRules.
            if (!_ValidateRangeRules()) return;

            // (2ب) رقم المستند (D-08) — رقم صحيح أكبر من الصفر قبل الإرسال (الرفض النهائي في الخدمة).
            if (!DocumentNumberHelper.TryGetNumber(txtInvoiceNo, out enteredInvoiceNo, out string invoiceNoError))
            {
                clsDialogs.Warning(invoiceNoError);
                txtInvoiceNo.Focus();
                return;
            }

            if (post && !clsDialogs.Confirm("هل أنت متأكد من ترحيل الفاتورة؟ لا يمكن تعديلها بعد الترحيل."))
                return;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء التحقق من فاتورة البيع قبل الحفظ");
            clsDialogs.Error("تعذر التحقق من بيانات الفاتورة. يرجى إعادة المحاولة.");
            return;
        }

        btnSaveDraft.Enabled = btnPost.Enabled = false;
        _isSaving = true;
        try
        {
            Cursor = Cursors.WaitCursor;

            var items = _lines.Where(l => l.ProductId > 0).Select(l =>
            {
                // الوحدة تُحلّ من البيت الواحد ResolveLineProductUnitId — ووجودها محقَّق مسبقاً في
                // _ValidateLineUnits، فلا سقوط صامت إلى الوحدة 1 (LEP-1 / TASK-017 D-8).
                int productUnitId = ResolveLineProductUnitId(l);

                // خصم السطر: النوع مبلغ ⇒ DiscountRate يحمل قيمة الخصم (كما في SalesInvoiceLine)
                return new CreateSalesInvoiceLineRequest(
                    l.ProductId,
                    l.Quantity,
                    l.UnitPrice,
                    productUnitId,
                    SalesSystem.DTO.Enums.DiscountType.Amount,
                    l.DiscountAmount > 0m ? l.DiscountAmount : (decimal?)null,
                    l.ExpiryDate);
            }).ToList();

            if (items.Count == 0)
            {
                clsDialogs.Warning("لا توجد منتجات صالحة للحفظ.");
                return;
            }

            decimal subTotal = _lines.Where(l => l.ProductId > 0).Sum(x => x.LineTotal);

            // F-09-2 — الخصم يُرسل بعقد الكيان: نسبة ⇒ DiscountType.Percentage + DiscountRate وبلا مبلغ ثابت
            // (الكيان يطبّع DiscountAmount إلى 0 مع النسبة — والنسبة 0 مقبولة)، ومبلغ ⇒ DiscountAmount الصحيح + DiscountRate = null.
            // ResolveInvoiceDiscount يبقى لمجاميع العرض/التحقق في الشاشة فقط (ComputeTotalAmount/CalculateTotals).
            var discount = ResolveInvoiceDiscount(subTotal);
            var discountType = discount.Type;
            bool isPercentageDiscount = discountType == SalesSystem.DTO.Enums.DiscountType.Percentage;
            decimal requestDiscountAmount = isPercentageDiscount ? 0m : discount.Amount;
            decimal? requestDiscountRate = isPercentageDiscount ? discount.Rate : null;

            // ── Shared header values (used by both create & update) ──
            int warehouseId = Convert.ToInt32(cmbWarehouse.SelectedValue ?? 0);
            int customerId = _selectedCustomerId;
            int? cashBoxId = cmbCashBox.SelectedIndex >= 0
                && cmbCashBox.SelectedValue is int selectedCashBoxId
                && selectedCashBoxId > 0
                    ? (int?)selectedCashBoxId
                    : null;
            var paymentType = SelectedPaymentType;
            decimal paidAmount = txtPaid.DecimalValue;
            decimal expenses = clsValidation.TryParseDecimal(txtExpenses.Text, out decimal exp2) ? exp2 : 0m;
            string notes = txtNotes.Text;

            // ── Create or Update? ──
            int invoiceId;
            bool isUpdate = _invoice != null && _invoice.Id > 0;

            // طلب واحد للإنشاء والتعديل — واجهة Desktop تستخدم CreateSalesInvoiceRequest في الحالتين
            var createRequest = new CreateSalesInvoiceRequest(
                WarehouseId: warehouseId,
                InvoiceNo: enteredInvoiceNo,
                CustomerId: customerId,
                CashBoxId: cashBoxId,
                InvoiceDate: dtpDate.Value,
                PaymentType: paymentType,
                DiscountAmount: requestDiscountAmount,
                OtherCharges: expenses,
                PaidAmount: paidAmount,
                Notes: notes,
                Items: items,
                DiscountType: discountType,
                DiscountRate: requestDiscountRate)
            {
                // G6-F3 M1 — «مسودة حقيقية دائماً» (قرار المالك 2026-12-28): زر المسودة (post=false)
                // لا يُرحَّل تلقائياً في الخدمة؛ والترحيل بزر الترحيل (post=true).
                SaveAsDraft = !post
            };

            if (isUpdate)
            {
                var updateResult = await _salesApi.UpdateAsync(_invoice!.Id, createRequest, default);
                if (!updateResult.IsSuccess)
                {
                    clsDialogs.Error(updateResult.Error ?? "فشل تعديل الفاتورة");
                    return;
                }
                invoiceId = _invoice.Id;
                _invoice = updateResult.Value;
            }
            else
            {
                var createResult = await _salesApi.CreateAsync(createRequest, default);
                if (!createResult.IsSuccess)
                {
                    clsDialogs.Error(createResult.Error ?? "فشل إنشاء الفاتورة");
                    return;
                }
                invoiceId = createResult.Value!.Id;
                _invoice = createResult.Value;
            }

            // ── Post if requested ──
            if (post)
            {
                // AutoPostInvoices may have already posted during CreateAsync —
                // only post when the invoice is still a Draft (avoids double-post error)
                bool alreadyPosted = _invoice != null && _invoice.Status != (byte)InvoiceStatus.Draft;

                if (alreadyPosted)
                {
                    clsDialogs.Success(isUpdate ? "تم تعديل وترحيل الفاتورة بنجاح" : "تم إنشاء وترحيل الفاتورة بنجاح");
                    PublishStockChangedForLines();   // Minor 12 — تناظراً مع المشتريات
                }
                else
                {
                    var postResult = await _salesApi.PostAsync(invoiceId, default);
                    if (!postResult.IsSuccess)
                    {
                        clsDialogs.Warning($"تم الحفظ كمسودة ولكن فشل الترحيل: {postResult.Error}");
                        // Refresh state from server — the invoice may still be a draft
                        var fresh = await _salesApi.GetByIdAsync(invoiceId, default);
                        if (fresh.IsSuccess) _invoice = fresh.Value;
                    }
                    else
                    {
                        // PostAsync يعيد Result (بلا قيمة) — نعيد تحميل الفاتورة لتحديث الحالة
                        // (المرحّل ⇒ IsLocked = true فيُقفل التعديل تلقائياً)
                        var posted = await _salesApi.GetByIdAsync(invoiceId, default);
                        if (posted.IsSuccess && posted.Value != null)
                        {
                            _invoice = posted.Value;
                        }
                        else
                        {
                            // الترحيل نجح على الخادم لكن تعذّر تحديث الحالة محلياً — لا نقفل الشاشة بشكل خاطئ
                            clsDialogs.Warning("تم ترحيل الفاتورة، لكن تعذر تحديث حالتها. أعد فتح الفاتورة من قائمة السجلات.");
                        }

                        clsDialogs.Success(isUpdate ? "تم تعديل وترحيل الفاتورة بنجاح" : "تم إنشاء وترحيل الفاتورة بنجاح");
                        PublishStockChangedForLines();   // Minor 12 — تناظراً مع المشتريات
                    }
                }
            }
            else
            {
                // G6-F3 M1 — SaveAsDraft = true ⇒ مسودة حقيقية بلا ترحيل تلقائي في الخدمة
                clsDialogs.Success("تم حفظ المسودة بنجاح.");
            }

            // Update UI — stay open for further editing
            try { EventBus.Publish(new SaleInvoiceChangedMessage(invoiceId)); }
            catch (Exception ex) { Log.Warning(ex, "تعذر نشر حدث تغيير فاتورة البيع {InvoiceId}", invoiceId); }

            DocumentNumberHelper.ShowStored(txtInvoiceNo, _invoice.InvoiceNo);
            UpdateUIState();
            CaptureSavedSignature();   // حفظ ناجح ⇒ خطّ أساس جديد فلا يسأل الإغلاق عن فقدان محفوظ (RULE-N25)
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ الفاتورة");
            clsDialogs.Error("حدث خطأ أثناء الحفظ. تم تسجيل التفاصيل في السجل.");
        }
        finally
        {
            _isSaving = false;
            // G6-F4 — لا تمكين أعمى للزرّين: الحالة تُحسب من UpdateUIState (قفل/وضع مرتجع/فحص IsDisposed).
            if (!IsDisposed)
            {
                UpdateUIState();
                _SyncAcceptButton();   // RULE-N147 — يُعاد ربط Enter بالزر الأساسي بعد انتهاء الحفظ
            }
            Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  RETURN MODE — حفظ/ترحيل/إلغاء مرتجع البيع (TASK-017)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// قواعد النطاق في وضع المرتجع: سطر مُسنَد لصنف واحد على الأقل · وحدة محدَّدة لكل سطر (LEP-1) ·
    /// كمية &gt; 0 · سعر غير سالب. لا خصم ترويسة ولا ضرائب ولا نفقات ولا مدفوعاً — لا وجود لها في عقد المرتجع.
    /// </summary>
    private bool _ValidateReturnRules()
    {
        // مرجع الفاتورة الأصلية إلزامي عند إنشاء مرتجع جديد فقط (F-10-1): المرتجع المحفوظ (مسودة)
        // يُرحَّل ببياناته المخزّنة ولا يُعاد بناء طلبه.
        bool requiresSourceLink = _createdReturnId is null;

        if (requiresSourceLink)
        {
            if (_sourceInvoiceId is not int sourceInvoiceId || sourceInvoiceId <= 0)
            {
                const string invoiceMessage = "اختر الفاتورة الأصلية أولاً عبر زر «اختيار فاتورة» — لا يُقبل مرتجع بلا فاتورة أصلية.";
                errorProvider.SetError(btnPickInvoice, invoiceMessage);
                clsInputFeedback.ShowRejectTooltip(btnPickInvoice, invoiceMessage, tooltip);
                btnPickInvoice.Focus();
                clsDialogs.Warning(invoiceMessage);
                return false;
            }

            errorProvider.SetError(btnPickInvoice, string.Empty);
        }

        if (!_lines.Any(l => l.ProductId > 0))
        {
            const string itemsMessage = "لم يتم إضافة أي صنف إلى المرتجع";
            errorProvider.SetError(dgvItems, itemsMessage);
            clsInputFeedback.ShowRejectTooltip(dgvItems, itemsMessage, tooltip);
            dgvItems.Focus();
            clsDialogs.Warning("أضف صنفاً واحداً على الأقل للمرتجع");
            return false;
        }

        errorProvider.SetError(dgvItems, string.Empty);

        if (!_ValidateLineUnits()) return false;

        foreach (var line in _lines.Where(l => l.ProductId > 0))
        {
            string? message = line.Quantity <= 0
                ? $"الكمية يجب أن تكون أكبر من صفر ({line.ProductName})"
                : line.UnitPrice < 0
                    ? $"سعر الوحدة لا يمكن أن يكون سالباً ({line.ProductName})"
                    : null;

            if (message == null) continue;

            errorProvider.SetError(dgvItems, message);
            clsInputFeedback.ShowRejectTooltip(dgvItems, message, tooltip);
            dgvItems.Focus();
            clsDialogs.Warning(message);
            return false;
        }

        // كل سطر يجب أن يرتبط ببند في الفاتورة الأصلية (F-10-1): لا سطر بلا SalesInvoiceLineId صحيح،
        // ولا سطر عُدِّل صنفه بعد الاختيار فيشير لبند أصلي لصنف آخر.
        if (requiresSourceLink)
        {
            foreach (var line in _lines.Where(l => l.ProductId > 0))
            {
                if (_sourceLines.TryGetValue(line.LineKey, out var source) && source.LineId > 0 && source.ProductId == line.ProductId)
                    continue;

                string lineMessage = $"السطر «{line.ProductName}» لا يرتبط ببند في الفاتورة الأصلية — احذفه أو أعد اختيار الفاتورة الأصلية.";
                errorProvider.SetError(dgvItems, lineMessage);
                clsInputFeedback.ShowRejectTooltip(dgvItems, lineMessage, tooltip);
                dgvItems.Focus();
                clsDialogs.Warning(lineMessage);
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// حفظ/ترحيل مرتجع البيع. لا <c>UpdateAsync</c> في العقد ⇒ المرتجع يُنشأ مرة واحدة ويُرحَّل بمعرّفه
    /// (<see cref="_createdReturnId"/> يمنع مستنداً ثانياً عند إعادة محاولة الترحيل)، ثم تُغلق الشاشة
    /// بـ<see cref="DialogResult.OK"/> كما كانت شاشة المرتجع تفعل.
    /// </summary>
    private async Task SaveReturnAsync(bool post)
    {
        // حارس «وضع العرض» (RULE-N149): لا حفظ/ترحيل قبل بدء المرتجع بزر «فاتورة جديدة» أو تحميل مستند محفوظ.
        if (!_documentStarted) return;

        // G6-F3 M3 — حارس «حفظ جارٍ»: لا يُنفَّذ الحفظ/الترحيل مرتين خلال الـawait (F12 · Ctrl+S · Ctrl+Enter).
        if (_isSaving) return;

        // ثبّت أي تحرير خلية جارٍ قبل التحقق (CellEndEdit متزامن الآن)
        if (dgvItems.IsCurrentCellInEditMode) dgvItems.EndEdit();

        // ── (0) حالة المستند: مرحَّل/ملغي ⇒ لا شيء؛ مسودة محفوظة ⇒ «ترحيل» فقط ──
        if (_returnDoc != null && _returnDoc.Status != (byte)InvoiceStatus.Draft)
        {
            clsDialogs.Info("المرتجع مرحّل أو ملغي — لا يمكن تعديله أو ترحيله مرة أخرى.");
            return;
        }

        if (!post && _returnDoc != null)
        {
            clsDialogs.Info("المرتجع محفوظ كمسودة ولا يقبل التعديل — استخدم «ترحيل» لترحيله.");
            return;
        }

        // ── (1)-(3) تحقق + تأكيد الترحيل — داخل حارس واحد عند حدّ الخطأ (RULE-N205) ──
        int enteredReturnNo = 0;
        try
        {
            errorProvider.Clear();

            if (!RequiredFieldHelper.Validate(this))
            {
                if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
                return;
            }

            if (!_ValidateReturnRules()) return;

            // رقم المرتجع (D-08) — عند الإنشاء فقط رقم صحيح أكبر من الصفر (المرتجع المحفوظ يحمل رقمه).
            if (_createdReturnId is null
                && !DocumentNumberHelper.TryGetNumber(txtInvoiceNo, out enteredReturnNo, out string returnNoError))
            {
                clsDialogs.Warning(returnNoError);
                txtInvoiceNo.Focus();
                return;
            }

            if (post && !clsDialogs.Confirm("ترحيل المرتجع؟ سيتم زيادة المخزون وتقليل رصيد العميل."))
                return;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء التحقق من مرتجع البيع قبل الحفظ");
            clsDialogs.Error("تعذر التحقق من بيانات المرتجع. يرجى إعادة المحاولة.");
            return;
        }

        btnSaveDraft.Enabled = btnPost.Enabled = false;
        _isSaving = true;
        try
        {
            Cursor = Cursors.WaitCursor;

            // (4) لا مستند مكرر: إن نجح الإنشاء سابقاً وفشل الترحيل، تُرحَّل المسودة نفسها.
            int documentId;
            if (_createdReturnId is int existingReturnId)
            {
                documentId = existingReturnId;
            }
            else
            {
                // F-10-1 — كل بند يحمل معرّف بنده الأصلي في الفاتورة الأصلية (مربوط بـ LineKey)،
                // والكمية بوحدة السطر كما هي، والمبلغ إجمالي السطر المحسوب من نفس القيم المُرسَلة.
                var items = _lines.Where(l => l.ProductId > 0).Select(l => new ReturnItemRequest(
                    SalesInvoiceLineId: _sourceLines.TryGetValue(l.LineKey, out var source) ? source.LineId : 0,
                    ProductId: l.ProductId,
                    ProductUnitId: ResolveLineProductUnitId(l),   // لا سقوط إلى الوحدة 1 (LEP-1)
                    Quantity: l.Quantity,
                    UnitPrice: l.UnitPrice,
                    Amount: l.LineTotal,
                    DiscountAmount: l.DiscountAmount,
                    Mode: 1,
                    Notes: null)).ToList();

                int customerId = _selectedCustomerId;

                // العميل من الفاتورة المختارة (F-10-1) — وإن كان 0 يُقرأ من الحقل المختار؛ والافتراضي النقدي = DefaultCashCustomerId من الإعدادات (1) — و0 حالة رجوع فقط عند تعذّر القراءة.
                int? returnCustomerId = _sourceCustomerId is int sourceCustomerId && sourceCustomerId > 0
                    ? sourceCustomerId
                    : (customerId > 0 ? customerId : null);
                short warehouseId = Convert.ToInt16(cmbWarehouse.SelectedValue ?? 0);

                var request = new CreateSalesReturnRequest(
                    SalesInvoiceId: _sourceInvoiceId,
                    CustomerId: returnCustomerId,
                    WarehouseId: warehouseId,
                    ReturnDate: dtpDate.Value,
                    ReturnReason: null,
                    Notes: txtNotes.Text,
                    Items: items,
                    ReturnNo: enteredReturnNo);

                var result = await _returnApi.CreateAsync(request);
                if (!result.IsSuccess || result.Value is not { } created)
                {
                    clsDialogs.Error(result.Error ?? "تعذر حفظ مرتجع البيع.");
                    return;
                }

                _createdReturnId = created.Id;
                _returnDoc = created;
                DocumentNumberHelper.ShowStored(txtInvoiceNo, created.ReturnNo);
                UpdateUIState();
                documentId = created.Id;
            }

            // (5) الترحيل — فشله لا يُلغي المسودة ولا يُنشئ مستنداً ثانياً.
            if (post)
            {
                var postResult = await _returnApi.PostAsync(documentId);
                if (!postResult.IsSuccess)
                {
                    clsDialogs.Warning(
                        $"أُنشئ المرتجع كمسودة برقم {_returnDoc?.ReturnNo.ToString() ?? txtInvoiceNo.Text} وتعذر ترحيله. " +
                        "أعد الضغط على «ترحيل» لترحيل نفس المسودة.",
                        "لم يُرحَّل المرتجع");
                    return;
                }

                clsDialogs.Success("تم الترحيل");
                try
                {
                    foreach (var line in _lines.Where(l => l.ProductId > 0))
                        EventBus.Publish(new StockChangedMessage(line.ProductId));
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "تعذر نشر حدث تغيير المخزون لمرتجع البيع {ReturnId}", documentId);
                }
            }
            else
            {
                clsDialogs.Success("تم الحفظ");
            }

            // (7) إعلام بقية الشاشات ثم الإغلاق — كما تفعل شاشة المرتجع القائمة.
            try { EventBus.Publish(new SalesReturnChangedMessage(documentId)); }
            catch (Exception ex) { Log.Warning(ex, "تعذر نشر حدث تغيير مرتجع البيع {ReturnId}", documentId); }

            CaptureSavedSignature();   // بعد نجاح الحفظ/الترحيل — الإغلاق التالي بلا سؤال (RULE-N25)
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ مرتجع البيع");
            clsDialogs.Error("خطأ في حفظ المرتجع. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            _isSaving = false;
            Cursor = Cursors.Default;

            // الحفظ الناجح يغلق النموذج ويُدمّره — لا تُلمس عناصره بعد الإغلاق.
            if (!IsDisposed)
            {
                btnSaveDraft.Enabled = btnPost.Enabled = true;
                UpdateUIState();
                if (IsEditable) txtBarcode.Focus();
            }
        }
    }

    /// <summary>إلغاء مرتجع بيع مرحَّل — بالعقد الخاص بالمرتجعات (<c>_returnApi.CancelAsync</c>).</summary>
    private async Task CancelReturnAsync()
    {
        if (_returnDoc == null) return;
        if (!clsDialogs.Confirm("هل أنت متأكد من إلغاء هذا المرتجع؟"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var cancelResult = await _returnApi.CancelAsync(_returnDoc.Id, default);
            if (!cancelResult.IsSuccess)
            {
                // لا نجاح وهمي — المرتجع لم يُلغَ فعلاً، تبقى الشاشة مفتوحة برسالة الخدمة العربية
                clsDialogs.Error(cancelResult.Error ?? "تعذر إلغاء المرتجع.");
                return;
            }

            clsDialogs.Success("تم إلغاء المرتجع");
            CaptureSavedSignature();   // بعد نجاح الإلغاء — الإغلاق التالي بلا سؤال (RULE-N25)
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء إلغاء المرتجع");
            clsDialogs.Error("حدث خطأ أثناء إلغاء المرتجع. تم تسجيل التفاصيل.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  TOTALS (PRESERVED) — Designer wires to OnCalculateTotals
    // ═════════════════════════════════════════════════════════════════

    private void OnCalculateTotals(object? sender, EventArgs? e)
    {
        CalculateTotals();
    }

    /// <summary>
    /// تغيير نوع الخصم (مبلغ / نسبة): يضبط الحد الأقصى للحقل (100 للنسبة) ثم يعيد الحساب.
    /// </summary>
    private void cmbDiscountType_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool isPercentage = cmbDiscountType.SelectedIndex == 1;

        numInvoiceDiscount.Maximum = isPercentage ? 100m : 1_000_000m;
        if (numInvoiceDiscount.Value > numInvoiceDiscount.Maximum)
            numInvoiceDiscount.Value = numInvoiceDiscount.Maximum; // تقييد وليس خطأ

        CalculateTotals();
    }

    /// <summary>
    /// يحوّل قيمة حقل الخصم (مبلغ أو نسبة) إلى مبلغ خصم فعلي مع نوعه وقيمته،
    /// مقيَّداً داخل الحدود: (0..الإجمالي) للمبلغ و(0..100) للنسبة.
    /// </summary>
    private (decimal Amount, SalesSystem.DTO.Enums.DiscountType Type, decimal Rate) ResolveInvoiceDiscount(decimal subTotal)
    {
        if (subTotal < 0m) subTotal = 0m;

        decimal value = numInvoiceDiscount.Value;

        // نسبة → مبلغ من الإجمالي
        if (cmbDiscountType.SelectedIndex == 1)
        {
            value = Math.Clamp(value, 0m, 100m);
            decimal percentAmount = RoundMoney(subTotal * value / 100m);
            if (percentAmount > subTotal) percentAmount = subTotal;
            return (percentAmount, SalesSystem.DTO.Enums.DiscountType.Percentage, value);
        }

        // مبلغ ثابت
        value = Math.Clamp(value, 0m, subTotal);
        return (RoundMoney(value), SalesSystem.DTO.Enums.DiscountType.Amount, value);
    }

    /// <summary>تقريب المال إلى منزلتين AwayFromZero — مطابق لتقريب الكيان (F-09-4 · Minor #4).</summary>
    private static decimal RoundMoney(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// إجمالي الفاتورة الصافي المستخدم في التحقق من السداد (بوابة الدفع النقدي الكامل).
    /// يتبع دستور الحسابات نفسه المستخدم في <see cref="CalculateTotals"/>:
    ///   NetTotal = SubTotal - InvoiceDiscount + OtherCharges
    /// والخصم يُحسب عبر <see cref="ResolveInvoiceDiscount"/> ليحترم النوع (مبلغ / نسبة).
    /// <para>
    /// <b>Minor #4:</b> تقريب مطابق للكيان — كل LineTotal يُقرَّب لمنزلتين AwayFromZero ثم SubTotal،
    /// ثم NetTotal مقرَّب لمنزلتين — فلا ترفض بوابة الدفع فاتورةً يقبلها الكيان ولا العكس.
    /// </para>
    /// </summary>
    private decimal ComputeTotalAmount()
    {
        decimal subTotal = RoundMoney(_lines
            .Where(l => l.ProductId > 0)
            .Sum(x => RoundMoney(x.LineTotal)));

        // الخصم: مبلغ ثابت أو نسبة من الإجمالي — لا يُستخدم numInvoiceDiscount.Value مباشرة
        decimal invoiceDiscount = RoundMoney(ResolveInvoiceDiscount(subTotal).Amount);

        decimal expenses = clsValidation.TryParseDecimal(txtExpenses.Text, out decimal exp) ? exp : 0m;

        return RoundMoney(subTotal - invoiceDiscount + expenses);
    }

    private void CalculateTotals()
    {
        if (_isUpdating) return;

        // TASK-087 — صافي الإجمالي من المصدر الواحد (_AutoNoteNetTotal): يُعرض في الشريط ويُستهلك في البيان التلقائي.
        decimal netTotal = _AutoNoteNetTotal();

        // وضع المرتجع: لا مدفوعاً في العقد (D-5) — تُتجاهَل حقوله المخفية تماماً (نفس سلوكها قبل التوحيد).
        decimal totalPaid = _documentMode == SalesDocumentMode.SaleReturn ? 0m : txtPaid.DecimalValue;
        decimal dueAmount = netTotal - totalPaid;

        // Update quick info bar (إجمالي الكمية يعرض بثلاث خانات عشرية كحد أقصى)
        int itemCount = _lines.Count(l => l.ProductId > 0);
        decimal totalQuantity = _lines.Where(l => l.ProductId > 0).Sum(l => l.Quantity);

        lblQuickInfo.Text =
            $"عدد الأصناف: {clsFormat.Number(itemCount)} | إجمالي الكمية: {clsFormat.Quantity(totalQuantity)} | الإجمالي: {clsFormat.Money(netTotal)} | المدفوع: {clsFormat.Money(totalPaid)} | المتبقي: {clsFormat.Money(dueAmount)}";

        // ── التفقيط: المبلغ الصافي كتابةً ──
        try
        {
            lblTafqitValue.Text = ArabicNumberToWords.ToWords(netTotal);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر توليد نص التفقيط للمبلغ {Amount}", netTotal);
            lblTafqitValue.Text = string.Empty;
        }

        // TASK-087 — تغيّر الإجمالي/عدد الأصناف ⇒ إعادة توليد البيان التلقائي (ما دام تلقائياً).
        _RefreshAutoNotes();
    }

    private void UpdateUIState()
    {
        bool isReturn = _documentMode == SalesDocumentMode.SaleReturn;
        bool canEdit = IsEditable;
        bool locked = IsLocked; // Posted / Cancelled → قفل تلقائي كامل (والمرتجع المحفوظ مقفل دائماً)

        // محاكاة وضع العرض (RULE-N149): بلا مستند مُبتدأ تبقى الحقول مغلقة والأزرار ظاهرة معطّلة حتى
        // «فاتورة جديدة»، والمستند المحفوظ (مسودة/مرتجع) مُبتدأ فلا يخسر قابليته للتحرير.
        bool fieldsEnabled = canEdit && _documentStarted;

        gbInvoiceInfo.Enabled = fieldsEnabled;
        pnlEntry.Enabled = fieldsEnabled;
        gbTotals.Enabled = fieldsEnabled;

        // D-08 — رقم المستند قابل للتعديل في «جديد» فقط (المستخدم يستطيع كتابة رقم مختلف عن المولَّد)؛
        // المحفوظ (فاتورة أو مرتجع) للقراءة فقط.
        bool isNewDocument = isReturn ? _returnDoc is null : _invoice is null;
        DocumentNumberHelper.SetEditable(txtInvoiceNo, fieldsEnabled && isNewDocument);

        // Minor #6 — تسمية حقل الرقم تتبع وضع المستند (فاتورة بيع / مرتجع بيع).
        lblInvoiceNoLabel.Text = isReturn ? "رقم المرتجع:" : "رقم الفاتورة:";

        // ── الشبكة: قراءة فقط عند القفل/عدم التحرير/عدم بدء المستند، ولا إضافة سطور من الشبكة (الإضافة من لوحة الإدخال وزر «إضافة») ──
        dgvItems.ReadOnly = locked || !fieldsEnabled || !_inlineGridEditingEnabled;
        dgvItems.AllowUserToAddRows = false;

        // ── أوامر الأصناف: تتعطل عند القفل أو قبل بدء المستند ──
        btnAddLine.Enabled = fieldsEnabled;
        btnEditRow.Enabled = fieldsEnabled;
        btnDeleteRow.Enabled = fieldsEnabled;
        btnCancelLine.Enabled = fieldsEnabled && _editingLineKey.HasValue;
        btnRefreshCatalog.Enabled = fieldsEnabled;
        btnToggleGridEdit.Enabled = fieldsEnabled;
        btnToggleGridEdit.Text = _inlineGridEditingEnabled
            ? "🔒 إيقاف التعديل داخل الشبكة"
            : "✏ السماح بالتعديل داخل الشبكة";

        // ── مؤشر القفل (القفل تلقائي — لا زر) ──
        if (locked || !fieldsEnabled)
        {
            lblLockIndicator.Text = locked ? "🔒 مقفلة" : "🔒 الحقول مغلقة — اضغط فاتورة جديدة";
            lblLockIndicator.BackColor = GreenThemeHelper.StatusDangerBack;
            lblLockIndicator.ForeColor = GreenThemeHelper.StatusDangerStrong;
        }
        else
        {
            lblLockIndicator.Text = "✏ قابلة للتعديل";
            lblLockIndicator.BackColor = GreenThemeHelper.StatusSuccessBack;
            lblLockIndicator.ForeColor = GreenThemeHelper.StatusPositiveDeep;
        }

        if (isReturn)
        {
            // المرتجع: «حفظ» للجديد فقط، و«ترحيل» للجديد وللمسودة المحفوظة، و«إلغاء» للمرحّل فقط.
            btnSaveDraft.Visible = canEdit;
            btnPost.Visible = _returnDoc == null || _returnDoc.Status == (byte)InvoiceStatus.Draft;
            btnCancelInvoice.Visible = btnCancelInvoice.Enabled = _returnDoc?.Status == (byte)InvoiceStatus.Posted;
            // G6-F3 Minor 6 — نصّ الزر يتبع وضع المستند فلا يظهر «إلغاء الفاتورة» لإلغاء مرتجع (نظير شاشة المشتريات).
            btnCancelInvoice.Text = "🚫 إلغاء المرتجع";
        }
        else
        {
            btnSaveDraft.Visible = canEdit;
            btnPost.Visible = canEdit;
            // G6 — RULE-N263: الفاتورة المُرحَّلة لا تُلغى (تُعكس بمرتجع بيع) — الزر مخفي ومعطّل في وضع الفاتورة
            // (يقابل G5 في frmAddUpdatePurchaseInvoice).
            btnCancelInvoice.Visible = false;
            btnCancelInvoice.Enabled = false;
            btnCancelInvoice.Text = "🚫 إلغاء الفاتورة";
        }

        // G6-F3 M4 (قرار المالك 2026-12-28) — وضع المرتجع: تاريخ الانتهاء يُؤخذ من سطر الفاتورة الأصلية وحده،
        // والعميل يُشتق من الفاتورة الأصلية؛ فيُخفى عمود الانتهاء وحقله ويُعطَّل زر اختيار العميل (بلا اختيار يدوي).
        colExpiry.Visible = !isReturn;
        dtpLineExpiry.Visible = !isReturn;
        lblLineExpiryLabel.Visible = !isReturn;
        if (isReturn)
        {
            dtpLineExpiry.Enabled = false;
            tooltip.SetToolTip(dtpLineExpiry, "في مرتجع البيع: تاريخ الانتهاء يُؤخذ من سطر الفاتورة الأصلية");
        }
        else
        {
            dtpLineExpiry.Enabled = _entryTracksExpiry;
            tooltip.SetToolTip(dtpLineExpiry, "تاريخ انتهاء صلاحية السطر — يُفعَّل تلقائياً للصنف المسجّل «ينتهي؟ = نعم»");
        }

        btnPickCustomer.Enabled = fieldsEnabled && !isReturn;
        txtSelectedCustomer.Enabled = !isReturn;
        tooltip.SetToolTip(btnPickCustomer, isReturn
            ? "العميل يُشتق من الفاتورة الأصلية"
            : "اختيار العميل من قائمة العملاء بالبحث");

        // زرّا الحفظ يظهران معطّلين قبل بدء المستند وعند القفل (RULE-N43) — ويُبقيان كذلك لظهورهما بلا فتح الحقول.
        // G6-F3b — مسودة مرتجع محفوظة (Status = Draft): زر «ترحيل» يبقى مفعّلاً لإعادة محاولة ترحيلها
        // (الحقول تبقى معطّلة — المسودة المحفوظة لا تُعدَّل — والمسار `SaveReturnAsync` يبني المستند من `_returnDoc.Id`).
        bool returnDraftPostable = isReturn && _returnDoc is { Status: (byte)InvoiceStatus.Draft };
        btnSaveDraft.Enabled = fieldsEnabled && !_isSaving;
        btnPost.Enabled = (fieldsEnabled || returnDraftPostable) && !_isSaving;

        // زر «اختيار فاتورة» يخصّ المرتجع وحده (TASK-017): يظهر في وضع المرتجع
        // ويُفعّل ما دام المرتجع قابلاً للتحرير — فلا يُعبَّأ مرتجع محفوظ/مقفل.
        btnPickInvoice.Visible = isReturn;
        btnPickInvoice.Enabled = isReturn && fieldsEnabled;

        // ── قائمة السياق: تعطيل التعديل/الحذف عند القفل ──
        tsmiEditRow.Enabled = fieldsEnabled;
        tsmiDeleteRow.Enabled = fieldsEnabled;
        tsmiCancelEdit.Enabled = fieldsEnabled && _editingLineKey.HasValue;

        byte? activeStatus = isReturn ? _returnDoc?.Status : _invoice?.Status;

        lblStatus.Text = activeStatus switch
        {
            // نص الحالة من البيت الواحد (RULE-N169) + دلالة القفل الخاصة بشاشة التحرير.
            (byte)InvoiceStatus.Draft => DocumentTextHelper.StatusText((byte)InvoiceStatus.Draft),
            (byte)InvoiceStatus.Posted => $"{DocumentTextHelper.StatusText((byte)InvoiceStatus.Posted)} — مقفلة",
            (byte)InvoiceStatus.Cancelled => DocumentTextHelper.StatusText((byte)InvoiceStatus.Cancelled),
            _ => "جديد"
        };

        lblStatus.BackColor = activeStatus switch
        {
            (byte)InvoiceStatus.Draft => GreenThemeHelper.StatusMutedSoft,
            (byte)InvoiceStatus.Posted => GreenThemeHelper.StatusPositive,
            (byte)InvoiceStatus.Cancelled => GreenThemeHelper.StatusNegative,
            _ => ThemeHelper.Primary   // «جديد» — نفس لون المصمّم (RULE-N134)
        };

        // الطباعة تخصّ فاتورة البيع وحدها — تبقى مخفية في وضع المرتجع (D-5).
        if (!isReturn)
        {
            if (btnPrintA4 != null) btnPrintA4.Visible = _invoice != null;
            if (btnPrintReceipt != null) btnPrintReceipt.Visible = _invoice != null;
            if (chkPrintSummary != null) chkPrintSummary.Visible = _invoice != null;
        }

        // RULE-N147 — الزر الافتراضي (Enter) يتبع الوضع الحالي بعد كل انتقال حالة
        // (تحميل · جديد · حفظ/ترحيل · قفل) — بلا آلة حالة إضافية.
        _SyncAcceptButton();
    }

    // ═════════════════════════════════════════════════════════════════
    //  VALIDATION HELPERS (PRESERVED)
    // ═════════════════════════════════════════════════════════════════

    private void _ValidateEmptyTextBox(object sender, CancelEventArgs e)
    {
        // الحقل المربوط بهذا المعالج في المصمّم هو «الملاحظات» — حقل اختياري (Notes في الطلب يقبل null).
        // كان يفرض «هذا الحقل مطلوب» على حقل اختياري ويُظهر أيقونة خطأ لكل فاتورة بلا ملاحظات.
        e.Cancel = false;
        if (sender is Control control)
            errorProvider.SetError(control, null);
    }

    // ═════════════════════════════════════════════════════════════════
    //  KEYBOARD SHORTCUTS (Form-level)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// هل التركيز داخل حقل إدخال؟ عندها تُترك F4/Esc/Delete لسلوك الحقل نفسه
    /// (إلغاء الحقل · حذف حرف) ولا تُسحب لاختصار الشاشة (RULE-N47).
    /// <para>
    /// الحكم على «حقل إدخال» يُستهلك من بيته الواحد <see cref="KeyboardHelper.IsTextInputFocused"/>
    /// (RULE-N169/N171 — لا قائمة حقول مكرّرة داخل الشاشة)، ويُضاف إليه حارس شبكة الأصناف وحده
    /// (RULE-N153): التركيز على الشبكة بلا تحرير خلية ليس «حقل إدخال» في نظر الـHelper، ومع ذلك يجب
    /// ألا يصل إليه اختصار الشاشة (Delete = حذف سطر · RULE-N22a؛ ومنتقي الأصناف على F3 من أي مكان).
    /// </para>
    /// </summary>
    private bool IsInputFocused()
        => KeyboardHelper.IsTextInputFocused(this) || dgvItems.ContainsFocus;

    /// <summary>F4 = حفظ وترحيل — لا يُنفَّذ داخل حقل إدخال ولا في شبكة الأصناف (RULE-N47).</summary>
    private void HandlePostShortcut()
    {
        if (IsInputFocused()) return;
        if (btnPost is { Visible: true, Enabled: true }) btnPost.PerformClick();
    }

    /// <summary>Delete = إلغاء الفاتورة المرحّلة — لا يُسحب من حذف سطر الشبكة (RULE-N22a).</summary>
    private void HandleCancelInvoiceShortcut()
    {
        if (IsInputFocused()) return;
        if (btnCancelInvoice is { Visible: true, Enabled: true }) btnCancelInvoice.PerformClick();
    }

    /// <summary>
    /// Esc = تفريغ حقل الباركود إن كان مركَّزاً وفيه نص (RULE-N42 — لا يُغلق الشاشة · البيت الواحد
    /// <see cref="ProductEntryHelper.TryClearOnEscape"/>، لأن KeyPreview يسبق KeyDown الحقل)، وإلا
    /// إلغاء التعديل الجاري، وإلا خروج — وداخل حقل إدخال يُترك للحقل (RULE-N47).
    /// </summary>
    private void HandleEscapeShortcut()
    {
        if (ProductEntryHelper.TryClearOnEscape(txtBarcode)) return;

        if (_editingLineKey.HasValue)
        {
            CancelEdit();
            return;
        }

        if (IsInputFocused()) return;

        // الإغلاق يمرّ بـFormClosing — سؤال فقدان غير المحفوظ من البيت الواحد UnsavedChangesHelper (RULE-N25).
        btnClose.PerformClick();
    }

    private void frmAddUpdateSalesInvoice_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _ = SaveInvoiceAsync(true);
        }
        else if (e.Control && e.KeyCode == Keys.S)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            _ = SaveInvoiceAsync(false);
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  ENTER = الزر الأساسي للوضع الحالي (RULE-N147)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// الزر الأساسي الذي يستقبله <c>Enter</c> (RULE-N147) — **مُعلَن مرة واحدة** ويُقرأ عند كل ضغطة
    /// (لا مرة واحدة عند الإقلاع): فاتورة جديدة أو مسودة قابلة للتحرير ⇒ «حفظ كمسودة» <c>btnSaveDraft</c>،
    /// وهو مكافئ زر «إضافة/حفظ» في شاشات الإدخال (Adding/Editing ⇒ زر الحفظ).
    /// <para>
    /// <b>«جديد» ليس الزر الأساسي هنا:</b> شاشة المستند لا تملك وضع عرض/إضافة/تعديل مثل <c>frm*Master</c>؛
    /// فلو كان <c>btnNew</c> هو زر <c>Enter</c> لأدّى Enter عابر إلى إفلات الفاتورة الحالية (RULE-N147 لا تُنفِّذ
    /// بلا طلب، لكن زر الوضع هنا يجب أن يكون غير مُتلِف). «فاتورة جديدة» تبقى على زرها و<c>F2</c>.
    /// </para>
    /// <para>
    /// الترحيل لا يُربط بـ<c>Enter</c> إطلاقاً: يبقى على زرّه و<c>F4</c> لأنه يخصم المخزون ويُحدّث
    /// رصيد العميل ويقفل الفاتورة نهائياً (§2.4) — ولا قيد محاسبي في V1 — فالمفتاح العابر لا يُرحّل مستنداً مالياً.
    /// </para>
    /// <para>
    /// حارس إلزامي (RULE-N153): التركيز داخل شبكة الأصناف (أو محرّر خليتها أو منتقي تاريخ الانتهاء
    /// المغمور فيها) ⇒ <c>null</c>، فيبقى <c>Enter</c> لإدخال السطر داخل الشبكة ولا يُنفَّذ زر الوضع
    /// ولا الترحيل من الشبكة أبداً (RULE-N22a).
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        // RULE-N153 — الشبكة تملك Enter: إدخال سطر لا حفظ/ترحيل، ولا نقر لزر الوضع من داخلها.
        if (dgvItems.ContainsFocus || dgvItems.IsCurrentCellInEditMode) return null;

        // مرحّلة أو ملغاة (مقفلة) ⇒ لا إجراء لـEnter: لا حفظ ولا ترحيل ولا بدء فاتورة جديدة بالخطأ.
        if (IsLocked) return null;

        // وضع المرتجع: «حفظ كمسودة» فقط ما دام المرتجع جديداً (القابل للتحرير) — وبعد الحفظ لا إجراء.
        if (_documentMode == SalesDocumentMode.SaleReturn)
            return btnSaveDraft is { Visible: true, Enabled: true } ? btnSaveDraft : null;

        // أثناء الحفظ الجاري الزر معطّل ⇒ لا Enter مزدوج.
        return btnSaveDraft.Enabled ? btnSaveDraft : null;
    }

    /// <summary>
    /// يزامن <see cref="Form.AcceptButton"/> مع الزر الأساسي للوضع الحالي (RULE-N147)، ويُفرّغه ما دام
    /// التركيز داخل شبكة الأصناف حتى لا يخطف <c>Enter</c> من تحرير الخلية (RULE-N22a).
    /// </summary>
    private void _SyncAcceptButton() => AcceptButton = _PrimaryActionButton();

    // ═════════════════════════════════════════════════════════════════
    //  NAVIGATION (Enter → Next Field)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// Enter in any header/footer field → move to next control (like Tab).
    /// </summary>
    private void FieldEnter_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;                    // RULE-N191 — استهلك Enter فلا ينقله محرّك التنقل أيضاً
            e.SuppressKeyPress = true;
            this.SelectNextControl(this.ActiveControl, true, true, true, true);
        }
    }

    /// <summary>
    /// تغيير المستودع ⇒ إبطال رصيد المستودع المخزَّن حتى تُقرأ أرصدة المستودع الجديد.
    /// </summary>
    private void cmbWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _warehouseStockForWarehouseId = -1;
    }

    // ═════════════════════════════════════════════════════════════════
    //  NUMERIC KEYPRESS
    // ═════════════════════════════════════════════════════════════════

    private void NumericTextBox_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (sender is not TextBox txt) return;

        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
        {
            e.Handled = true;
        }

        if (e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
        {
            e.Handled = true;
        }
    }

    private void txtSelectedCustomer_TextChanged(object sender, EventArgs e)
    {

    }

    // ═════════════════════════════════════════════════════════════════
    //  البيان التلقائي (TASK-087 — الموجة 2 · البيت الواحد AutoNotesHelper · RULE-N169/RULE-N172)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// صافي إجمالي المستند كما يعرضه <see cref="CalculateTotals"/> (المصدر الواحد لمبلغ البيان التلقائي):
    /// مرتجع البيع = مجموع السطور وحدها (بلا خصم ترويسة ولا نفقات — تُتجاهَل حقولها المخفية D-5)،
    /// فاتورة البيع = السطور − الخصم (مبلغ/نسبة عبر <see cref="ResolveInvoiceDiscount"/>) + النفقات.
    /// </summary>
    private decimal _AutoNoteNetTotal()
    {
        decimal subTotal = _lines.Where(l => l.ProductId > 0).Sum(x => x.LineTotal);

        if (_documentMode == SalesDocumentMode.SaleReturn)
            return subTotal;

        decimal invoiceDiscount = ResolveInvoiceDiscount(subTotal).Amount;
        decimal expenses = clsValidation.TryParseDecimal(txtExpenses.Text, out decimal exp) ? exp : 0m;
        return subTotal - invoiceDiscount + expenses;
    }

    /// <summary>يكتب نص الملاحظات برمجياً بلا اعتباره تعديلاً يدوياً (RULE-N169 — لا نص صيغة داخل الشاشة).</summary>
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

    /// <summary>تعديل يدوي (كتابة/حذف) ⇒ يُطفأ علم التلقائي فلا يُمحى نص المستخدم بعدها أبداً.</summary>
    private void txtNotes_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressAutoNotes > 0) return;
        _notesAuto = false;
    }

    /// <summary>
    /// إعادة توليد البيان التلقائي ما دام العلم فعّالاً (تغيّر العميل/عدد الأصناف/الإجمالي/الوضع).
    /// لا توليد قبل بدء المستند ولا على مستند غير قابل للتحرير (مرحّل/ملغى/مرتجع محفوظ) — النص المحفوظ هو المعروض.
    /// </summary>
    private void _RefreshAutoNotes()
    {
        if (_suppressAutoNotes > 0 || _isUpdating || !_notesAuto) return;
        if (!_documentStarted || !IsEditable) return;
        SetNotesTextSilently(_BuildAutoNote());
    }

    /// <summary>
    /// النص التلقائي المطابق لسياق المستند: الوضع (بيع/مرتجع) · العميل المختار · عدد الأصناف · صافي الإجمالي — الصيغة في
    /// البيت الواحد <see cref="AutoNotesHelper.SalesInvoice"/>.
    /// </summary>
    private string _BuildAutoNote()
        => AutoNotesHelper.SalesInvoice(
            _selectedCustomerName,
            _lines.Count(l => l.ProductId > 0),
            _AutoNoteNetTotal(),
            _documentMode == SalesDocumentMode.SaleReturn);
}

