using Serilog;
using SalesSystem.Common;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Common.Enums;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Models;
using SalesSystem.Desktop.Messaging.Messages;
using System.ComponentModel;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Printing;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Screens.Purchases;
using SalesSystem.Desktop.Products.Forms;
using SalesSystem.Desktop.Suppliers.Forms;
using PaymentType = SalesSystem.DTO.Enums.PaymentType;

namespace SalesSystem.Desktop.Screens.Purchases.Forms;

/// <summary>عنصر اختاره المستخدم من منتقي الأصناف.</summary>
public sealed record PickedProduct(ProductDto Product, ProductUnitDto? Unit);

public partial class frmAddUpdatePurchaseInvoice : Form
{
    private readonly IServiceProvider _serviceProvider;
    private IPurchaseInvoiceDesktopService _purchaseApi => _serviceProvider.GetRequiredService<IPurchaseInvoiceDesktopService>();
    private IPurchaseReturnDesktopService _returnApi => _serviceProvider.GetRequiredService<IPurchaseReturnDesktopService>();
    private IProductDesktopService _productApi => _serviceProvider.GetRequiredService<IProductDesktopService>();
    private IWarehouseDesktopService _warehouseApi => _serviceProvider.GetRequiredService<IWarehouseDesktopService>();
    // RULE-N169: بيت الرسائل الواحد هو clsDialogs — لا خدمة إشعارات ثانية داخل الشاشة.
    private IEventBus _eventBus => _serviceProvider.GetRequiredService<IEventBus>();
    private IInvoicePrinter _invoicePrinter => _serviceProvider.GetRequiredService<IInvoicePrinter>();
    private ISettingsDesktopService _settingsApi => _serviceProvider.GetRequiredService<ISettingsDesktopService>();
    private ICashBoxDesktopService _cashBoxApi => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private IDocumentSequenceDesktopService _documentSequenceApi => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();

    /// <summary>مفتاح تسلسل المستند الحالي (D-08): فاتورة شراء أو مرتجع شراء حسب الوضع.</summary>
    private string CurrentSequenceKey => _documentMode == PurchaseDocumentMode.PurchaseReturn
        ? DocumentSequenceKeys.PurchaseReturn
        : DocumentSequenceKeys.PurchaseInvoice;

    /// <summary>معرّف المورد المختار (0 إذا لم يُحدَّد) — <c>SupplierDto.Id</c> من نوع <c>int</c>.</summary>
    private int _selectedSupplierId;

    /// <summary>اسم المورد المعروض في الحقل المقروء — يُملأ من المنتقي أو المستند المحفوظ.</summary>
    private string _selectedSupplierName = string.Empty;

    /// <summary>معرّف المورد النقدي الافتراضي من الإعدادات (0 = غير متاح ⇒ السلوك القديم).</summary>
    private int _defaultCashSupplierId;

    /// <summary>اسم المورد النقدي الافتراضي (يُقرأ من بيانات المورد بالمعرّف وإلا النص الحرفي المزروع).</summary>
    private string _defaultCashSupplierName = "المورد الافتراضي في النظام";

    private int _SelectedSupplierId => _selectedSupplierId;

    /// <summary>
    /// معرّف المستودع المحدد (0 إذا لم يُحدَّد).
    /// <para>
    /// <c>WarehouseDto.Id</c> من نوع <c>short</c>، فالتحويل الصريح <c>(int)cmbWarehouse.SelectedValue</c>
    /// يرمي <c>InvalidCastException</c> (فكّ صندوق <c>short</c> إلى <c>int</c> غير صالح) فيسقط الحفظ كله؛
    /// والقراءة هنا بالنمط <c>is short</c> كما في بقية الشاشات (<c>frmAddUpdateSalesInvoice</c> · <c>frmOpeningStock</c>).
    /// </para>
    /// </summary>
    private int _SelectedWarehouseId => cmbWarehouse.SelectedValue is short warehouseId ? warehouseId : 0;

    private PurchaseInvoiceDto? _invoice;
    private BindingList<InvoiceLineItem> _lines = new();

    /// <summary>
    /// «هل الصنف ينتهي؟» لكل معرّف صنف مرّ على هذه الشاشة (<c>RULE-N217</c>) — يُملأ من مسارات حلّ
    /// الصنف الثلاثة (الباركود · المنتقي · تحميل مسودة) بنداء **واحد لكل صنف**، لأن
    /// <c>BarcodeResolutionDto</c> لا يحمل <c>TrackExpiry</c>.
    /// </summary>
    private readonly Dictionary<int, bool> _trackExpiryByProduct = new();

    /// <summary>
    /// أصناف فشلت قراءة «هل ينتهي؟» لها (<c>RULE-N217</c>) — حالة «غير معروفة» لا «لا ينتهي»:
    /// يُترك حقل الانتهاء مفعّلاً ولا يُمحى تاريخ محفوظ، والخدمة تحكم بـ<c>TrackExpiry</c> الصحيح.
    /// </summary>
    private readonly HashSet<int> _unknownTrackExpiry = new();
    private bool _isUpdating = false;
    private bool _tafqeetAttached = false;

    // ── البيان التلقائي (TASK-087 — الموجة 2 · البيت الواحد AutoNotesHelper · RULE-N169/N172) ──
    /// <summary>
    /// هل نصّ <c>txtNotes</c> ما زال مولَّداً من سياق المستند (الوضع + المورد + عدد الأصناف + الإجمالي)؟
    /// يبقى <c>true</c> حتى يحرّره المستخدم يدوياً (كتابة/حذف) فلا يُمحى تعديله بعدها أبداً.
    /// </summary>
    private bool _notesAuto = true;

    /// <summary>يُكتَم أثناء الإسناد البرمجي للنص التلقائي فلا يُعدّ تعديلاً يدوياً (نمط الموجة 1).</summary>
    private int _suppressAutoNotes;

    // ── نوع الدفع (TASK-069) — ثلاثة أنواع مستقلة: نقدي · آجل · مختلط ────────────────────────
    /// <summary>نوع الدفع المختار حالياً (القرار والتحقق والنصوص كلها في البيت الواحد PaymentEntryHelper).</summary>
    private PaymentType _lastPaymentType = PaymentType.Cash;

    /// <summary>حارس برمجي: يمنع معالجات نوع الدفع من إعادة الدخول أثناء الملء/إعادة الضبط/التحويل التلقائي.</summary>
    private bool _suppressPaymentTypeEvents;

    /// <summary>
    /// «مختلط» نتج تلقائياً من «آجل» بعد إدخال مبلغ جزئي — يسمح بالتحويل التلقائي التالي إلى «نقدي»
    /// عند إكمال المبلغ؛ ويُصفَّر عند أي اختيار يدوي أو ملء/إعادة ضبط (فلا يُحوَّل مختلط اختاره المستخدم).
    /// </summary>
    private bool _autoConvertedCreditToMixed;

    // ── وضع المستند (TASK-018) — الشاشة نفسها لفاتورة الشراء ومرتجع الشراء ──────────────────
    private PurchaseDocumentMode _documentMode = PurchaseDocumentMode.Purchase;

    /// <summary>
    /// هل بدأ المستخدم مستنداً فعلياً (زر «🆕 جديد» أو مستند محفوظ محمَّل)؟ <c>false</c> = «وضع العرض»
    /// (<c>RULE-N149</c>): الحقول ولوحة الإدخال والأزرار معطّلة، ورقم المستند فارغ وللقراءة فقط.
    /// </summary>
    private bool _documentStarted;

    private PurchaseReturnDto? _returnDoc;        // المرتجع المحمَّل/المُنشأ في وضع المرتجع
    private int? _createdReturnId;                // يمنع إنشاء مرتجع ثانٍ عند إعادة محاولة الترحيل
    private bool _isApplyingMode;                 // حارس إعادة الدخول على معالجات زرّي الوضع

    // ── مرجع فاتورة الشراء الأصلية في وضع المرتجع (F-10-6): معرّف الفاتورة ومعرّف كل بند أصلي،
    //    مربوطة بـ LineKey (لا بالفهرس) فتبقى صحيحة بعد الحذف/إعادة الترتيب/تحرير السطر نفسه.
    private int? _sourcePurchaseInvoiceId;
    private readonly Dictionary<Guid, (int LineId, int ProductId)> _sourcePurchaseLines = new();

    /// <summary>وضع المستند الحالي — يقرأه المستدعي عند الحاجة (TASK-018).</summary>
    public PurchaseDocumentMode DocumentMode => _documentMode;

    /// <summary>
    /// هل بيانات المستند قابلة للتحرير؟ فاتورة الشراء: جديدة أو مسودة (السلوك القائم حرفياً).
    /// مرتجع الشراء: جديد فقط — العقد <see cref="IPurchaseReturnDesktopService"/> بلا <c>UpdateAsync</c>
    /// فتحرير مستند محفوظ لا يُرسَل (D-5).
    /// </summary>
    private bool IsEditable => _documentMode == PurchaseDocumentMode.PurchaseReturn
        ? _returnDoc == null
        : _invoice == null || _invoice.Status == (byte)InvoiceStatus.Draft;

    // ── حارس الإغلاق مع بيانات غير محفوظة (RULE-N25 · بيت UnsavedChangesHelper) ──
    /// <summary>بصمة حالة المستند بعد آخر تحميل/حفظ/تصفير — يقارنها <see cref="HasUnsavedChanges"/>.</summary>
    private string _savedSignature = string.Empty;

    /// <summary>
    /// بصمة نصية مختصرة لكل ما قد يفقده المستخدم عند الإغلاق (رأس المستند + السطور) —
    /// **لا تشمل رقم المستند** لأنه يُملأ لا-متزامن عند «جديد» فيولّد «متسخاً» كاذباً.
    /// </summary>
    private string BuildDraftSignature()
    {
        var sb = new StringBuilder();
        sb.Append(_documentMode).Append('|')
          .Append(_sourcePurchaseInvoiceId?.ToString() ?? string.Empty).Append('|')
          .Append(_selectedSupplierId).Append('|')
          .Append(cmbWarehouse.SelectedValue?.ToString() ?? string.Empty).Append('|')
          .Append(dtpDate.Value.Date.ToString("yyyyMMdd")).Append('|')
          .Append(_SelectedPaymentType).Append('|')
          .Append(cmbCashBox.SelectedValue?.ToString() ?? string.Empty).Append('|')
          .Append(numInvoiceDiscount.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
          .Append(txtPaid.DecimalValue.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('|')
          .Append(txtSupplierInvoiceNo.Text.Trim()).Append('|')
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

    /// <summary>هل يوجد ما يُفقد عند الإغلاق؟ (مستند قابل للتحرير + تعديل غير محفوظ أو سطر قيد التعديل/الإدخال).</summary>
    private bool HasUnsavedChanges()
        => IsEditable && (_entryEditingLineKey.HasValue || _entryProductId > 0
            || !string.Equals(BuildDraftSignature(), _savedSignature, StringComparison.Ordinal));

    /// <summary>حارس إعادة الدخول على الحفظ: يمنع نقراً مزدوجاً أو تحرير سطر أثناء الإرسال.</summary>
    private bool _isSaving = false;

    // ── حالة لوحة إدخال السطر (مدمجة في الشاشة — لا UserControl) ─────────────────────────────
    /// <summary>معرّف الصنف المُعبَّأ حالياً — صفر = لا صنف.</summary>
    private int _entryProductId;

    /// <summary><c>LineKey</c> السطر المحمَّل للتعديل — <c>null</c> يعني «سطر جديد».</summary>
    private Guid? _entryEditingLineKey;

    /// <summary>حارس إعادة الدخول على حفظ السطر.</summary>
    private bool _entryBusy;

    /// <summary>يمنع معالج تغيير الوحدة من محو سعر محمَّل (تعديل سطر) أثناء ملء القائمة.</summary>
    private bool _entrySuppressUnitPrice;

    /// <summary>حارس تعبئة قائمة أسعار الكومبو برمجياً (لا يعالج مفاتيح/اختياراً أثناءها).</summary>
    private bool _entryIsFillingPriceChoices;

    /// <summary>هل صنف اللوحة الحالي مسجَّل «ينتهي؟ = نعم» (<c>Product.TrackExpiry</c> — <c>RULE-N217</c>)؟</summary>
    private bool _entryTracksExpiry;

    public frmAddUpdatePurchaseInvoice(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // ── لوحة «إضافة صنف» أعلى الشبكة — لوحة الإدخال مدمجة في الشاشة (لا UserControl) ──────
        // الشاشة نفسها تعرف «كيف يُدخل سطر» و«من أين يأتي الصنف وكيف يُحسب المال» في مكان واحد.
        // سعر الشراء = ProductUnitDto.CostPrice. ‏ProductDto نفسه يحمل سعري بيع/شراء مرميّين على 0m
        // (مقيس) — فالسعر يُقرأ من الوحدة حصراً وإلا مُلئ كل سطر بسعر صفر.
        // (نص «سعر التكلفة:» معلن في المصمّم على lblPriceCaption — المصمّم = التشغيل RULE-N134.)

        // TASK-069 — أنواع الدفع الثلاثة (نقدي/آجل/مختلط): التلميحات من البيت الواحد PaymentEntryHelper
        // وربط واحد لمعالج اختيار النوع (لا توصيل مكرّر في المصمّم).
        toolTip.SetToolTip(rbtnPaymentTypeCash, PaymentEntryHelper.HintText(PaymentType.Cash, isPurchase: true));
        toolTip.SetToolTip(rbtnPaymentTypeCredit, PaymentEntryHelper.HintText(PaymentType.Credit, isPurchase: true));
        toolTip.SetToolTip(rbtnPaymentTypeMixed, PaymentEntryHelper.HintText(PaymentType.Mixed, isPurchase: true));
        rbtnPaymentTypeCash.CheckedChanged += PaymentType_CheckedChanged;
        rbtnPaymentTypeCredit.CheckedChanged += PaymentType_CheckedChanged;
        rbtnPaymentTypeMixed.CheckedChanged += PaymentType_CheckedChanged;

        // TASK-087 — البيان التلقائي: أي تعديل يدوي على الملاحظات (كتابة/حذف) يُطفئ العلم فلا يُمحى نص المستخدم،
        // وتغيّر سياق المستند (المورد/الأصناف/الإجمالي/الوضع) يُعيد التوليد ما دام النص تلقائياً.
        txtNotes.TextChanged += txtNotes_TextChanged;

        // RULE-N42 · RULE-N169…N172 — البيت الواحد لسلوك حقل الباركود (ProductEntryHelper):
        // Enter على حقل فارغ أو باركود غير مسجّل ⇒ منتقي الأصناف (PickAndApplyEntryAsync)، وباركود مسجّل
        // ⇒ حلّ الباركود ثم نفس مسار الإدخال القائم مع وحدة المسح (OnBarcodeProductFoundAsync).
        // يُوصَّل قبل معالج التنقل العام، وRULE-N193 مضمون بأن Entry_PreviewKeyDown يُعلن Enter مفتاحَ إدخال على txtBarcode.
        ProductEntryHelper.Attach(txtBarcode, _serviceProvider, PickAndApplyEntryAsync, OnBarcodeProductFoundAsync, toolTip);

        // RULE-N40…N46 — تنقل وتحديد وتظليل الحقل النشط (4 من 6).
        // RULE-N191 — Enter داخل رأس الفاتورة (gbInvoiceInfo) يمشي بترتيب العرض حقلاً بحقل ثم «يُركِّز»
        // زر الحفظ عند آخر حقل بلا تنفيذ. حقول المجاميع خارج النطاق فتبقى على SelectNextControl كما هي،
        // وشبكة السطور ليست حقل إدخال لهذا الـHelper فتبقى Enter ملكاً لها (RULE-N153 / RULE-N22a).
        KeyboardHelper.WireEnterAsTab(gbInvoiceInfo, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                  // RULE-N45

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + رسالة عربية + ومضة رفض تعود إلى لون
        // المصمّم تلقائياً. إلزامي: **بعد** WireFocusHighlight (ترتيب Leave يحسم مَن يرسم الخلفية أخيراً)
        // و**قبل** ApplyUiTheme وما فيه من WireDisabledVisuals. الشاشة تُعلن قواعدها فقط — لا أيقونة
        // ولا لون ولا استعادة خلفية هنا (RULE-N169…RULE-N172).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtSelectedSupplier, "يرجى اختيار المورد"),
            new RequiredField(cmbWarehouse, "يرجى اختيار المستودع"));

        // RULE-N43 — مظهر واضح للأزرار المعطّلة.
        KeyboardHelper.WireButtonDisabledVisual(
            btnAddLine, btnEditRow, btnDeleteRow, btnCancelLine,
            btnSaveDraft, btnPost, btnCancelInvoice, btnPrintA4, btnClose, btnPickInvoice, btnPickSupplier, btnNew);

        // RULE-N47 — الاختصارات الموحّدة على الأزرار الموجودة فعلاً في الشاشة.
        // F2 = «🆕 جديد» (مستند جديد فارغ) — مثل شاشة المبيعات.
        // **F4 أُزيل من هنا عمداً:**WireGlobalShortcuts يعمل على Form.KeyDown مع KeyPreview فيبتلع
        // المفتاح قبل حقل الباركود، فيُقتل F4 = منتقي الأصناف في المكوّن. الترحيل يبقى على زرّه.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),            // جديد = مستند جديد فارغ
            (Keys.F3, () => btnSaveDraft.PerformClick()),      // حفظ/عرض المسودة
            (Keys.F5, _RefreshAsync),                          // تحديث
            (Keys.Delete, _GlobalDelete),                      // حذف السطر المحدد
            (Keys.Escape, _GlobalEscape));                     // خروج

        // RULE-N147 — Enter = الزر الأساسي للوضع الحالي (Enter داخل حقل = الحقل التالي — RULE-N40).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        _SyncAcceptButton();   // الزر الافتراضي الابتدائي = الزر الأساسي الحالي

        this.RightToLeft = RightToLeft.Yes;
        this.RightToLeftLayout = true;

        SetupGrid();
        ApplyUiTheme();   // ينتهي بالثيم الأخضر (RULE-N50)
        ResetEntryPanel();

        // RULE-N25 — حارس الإغلاق مع بيانات غير محفوظة (البيت الواحد: UnsavedChangesHelper).
        UnsavedChangesHelper.Attach(this, HasUnsavedChanges);
    }

    public void LoadData(PurchaseInvoiceDto? invoice)
    {
        // TASK-018 — نسخة معاد استخدامها من الحاوية لا يجوز أن تبقى في وضع المرتجع أو على مرتجع سابق.
        _documentMode = PurchaseDocumentMode.Purchase;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();

        _invoice = invoice;
        _documentStarted = invoice is not null;   // المستند المحفوظ مُبتدأ (قابل للتحرير إن كان مسودة)
        ApplyUiTheme();
        _ApplyDocumentMode();   // الراديو + رؤية الحقول + العنوان + الحالة + الإجماليات
    }

    /// <summary>
    /// يفتح الشاشة في وضع «مرتجع شراء» على المستند المطلوب (أو على مرتجع جديد حين يكون <c>null</c>).
    /// يُستدعى قبل إظهار النموذج — والربط يحدث في <see cref="OnLoad"/> بعد تحميل القوائم.
    /// <para>
    /// <c>PurchaseReturnDto</c> يحمل سطوره (<c>Items</c>) فلا حاجة إلى نداء <c>GetByIdAsync</c>
    /// على خدمة الفواتير.
    /// </para>
    /// </summary>
    public void LoadAsReturn(PurchaseReturnDto? purchaseReturn)
    {
        _documentMode = PurchaseDocumentMode.PurchaseReturn;
        _returnDoc = purchaseReturn;
        _createdReturnId = purchaseReturn?.Id;
        _invoice = null;
        _documentStarted = purchaseReturn is not null;   // المرتجع المحفوظ مُبتدأ؛ الفتح الجديد يبدأ بوضع العرض
        ClearReturnSource();
        _sourcePurchaseInvoiceId = purchaseReturn?.PurchaseInvoiceId;

        ApplyUiTheme();
        _ApplyDocumentMode();
    }

    /// <summary>
    /// يبدأ مستنداً جديداً بالوضع المطلوب — يُستدعى من القائمة (مرتجع شراء) قبل العرض أو على نموذج مفتوح.
    /// لا تأكيد هنا: الطلب صريح من المستخدم، والتحرير غير المحفوظ يخصّ مستنداً آخر يبدأ من جديد.
    /// </summary>
    public void StartNewDocument(PurchaseDocumentMode mode)
    {
        _invoice = null;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();
        _documentMode = mode;
        _documentStarted = false;   // فتح الشاشة على مستند جديد = وضع العرض حتى يضغط «🆕 جديد»

        ResetForm(loadNextNumber: false);   // فتح الشاشة ليس ضغط «جديد» — الرقم يُحمَّل من زر «🆕 جديد»
        _ApplyDocumentMode();
        UpdateUIState();
        CalculateTotals();
        CaptureSavedSignature();

        if (IsHandleCreated)
        {
            if (IsEditable && !_documentStarted) btnNew.Focus();   // وضع العرض: الحقول معطّلة حتى «جديد»
            else if (IsEditable) FocusEntryBarcode();
        }
    }

    /// <summary>
    /// نفس <see cref="StartNewDocument"/> لكن بتأكيد عربي حين يوجد مستند أو سطور غير محفوظة.
    /// يعود <c>false</c> عند إلغاء المستخدم فيبقى المستند الحالي كما هو.
    /// </summary>
    public bool TryStartNewDocument(PurchaseDocumentMode mode)
    {
        bool holdsDocument = _invoice is not null || _returnDoc is not null;
        bool holdsLines = _lines.Any(l => l.ProductId > 0);

        if ((holdsDocument || holdsLines) &&
            !clsDialogs.Confirm("سيبدأ مستند جديد وسيتم فقدان غير المحفوظ. هل تريد المتابعة؟"))
            return false;

        StartNewDocument(mode);
        return true;
    }

    /// <summary>
    /// يصفّر مرجع فاتورة الشراء الأصلية في وضع المرتجع (F-10-6): الفاتورة وخريطة السطر الأصلي.
    /// يُستدعى عند بدء مستند جديد أو تبديل الوضع — فلا يبقى مرجع فاتورة سابقة على مستند آخر.
    /// </summary>
    private void ClearReturnSource()
    {
        _sourcePurchaseInvoiceId = null;
        _sourcePurchaseLines.Clear();
    }

    // ═════════════════════════════════════════════════════════════════
    //  DOCUMENT MODE (TASK-018) — زرّا اختيار: فاتورة شراء / مرتجع شراء
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// حقول الفاتورة التي لا معنى لها في المرتجع (نوع الدفع · المدفوع · المتبقي · خصم الترويسة ·
    /// طباعة الفاتورة) — تُخفى في وضع المرتجع وتظهر في وضع الفاتورة (D-3 / RULE-N167: الواجهة لا تكذب).
    /// </summary>
    private Control[] PurchaseOnlyControls => new Control[]
    {
        lblPaymentType, flpPaymentType, rbtnPaymentTypeCash, rbtnPaymentTypeCredit, rbtnPaymentTypeMixed,
        lblCashBox, cmbCashBox, chkDefaultCashBox,
        lblSupplierInvoiceNo, txtSupplierInvoiceNo,
        lblPaid, txtPaid,
        lblDue, lblDueVal,
        lblInvoiceDiscount, numInvoiceDiscount,
        btnPrintA4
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
            rbtnModePurchase.Checked = _documentMode == PurchaseDocumentMode.Purchase;
            rbtnModeReturn.Checked = _documentMode == PurchaseDocumentMode.PurchaseReturn;
        }
        finally
        {
            _isApplyingMode = false;
        }

        bool isReturn = _documentMode == PurchaseDocumentMode.PurchaseReturn;
        foreach (var control in PurchaseOnlyControls)
            control.Visible = !isReturn;

        _UpdateModeHeader();   // شريط الوضع + عنوان النافذة
        UpdateUIState();       // الأزرار وحدود التحرير حسب الوضع
        CalculateTotals();     // الإجماليات: خصم/مدفوع في الفاتورة فقط
    }

    /// <summary>
    /// تبديل نوع المستند من زرّي الاختيار. مستند قائم أو سطور غير محفوظة ⇒ تأكيد عربي،
    /// والإلغاء يُعيد الاختيار السابق ولا يفقد سطراً.
    /// </summary>
    private void DocumentMode_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isApplyingMode) return;

        var requested = rbtnModeReturn.Checked
            ? PurchaseDocumentMode.PurchaseReturn
            : PurchaseDocumentMode.Purchase;
        if (requested == _documentMode) return;

        bool holdsDocument = _invoice is not null || _returnDoc is not null;
        bool holdsLines = _lines.Any(l => l.ProductId > 0);
        if ((holdsDocument || holdsLines) &&
            !clsDialogs.Confirm("تغيير نوع المستند سيبدأ مستنداً جديداً ويفقد غير المحفوظ. هل تريد المتابعة؟"))
        {
            _ApplyDocumentMode();   // إعادة الاختيار إلى الوضع القائم بلا فقدان سطر
            return;
        }

        _invoice = null;
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();
        _documentMode = requested;
        _documentStarted = false;   // تبديل الوضع يبدأ بوضع العرض — الرقم والمستند من «🆕 جديد»

        if (dgvItems.IsCurrentCellInEditMode) dgvItems.CancelEdit();   // لا تبقى خلية قيد التحرير على سطور ستُمسح
        ResetForm(loadNextNumber: false);   // تبديل الوضع لا يولّد رقماً — المستخدم يضغط «🆕 جديد»
        _ApplyDocumentMode();
        CaptureSavedSignature();   // خطّ أساس للمستند الجديد بعد تبديل الوضع (RULE-N25)

        if (gbEntry.Enabled) FocusEntryBarcode();
        else if (IsEditable && !_documentStarted) btnNew.Focus();
    }

    // ── الاختصارات العامة (RULE-N47) ─────────────────────────────────────────

    /// <summary>Delete: حذف السطر المحدد — يعمل فقط عندما تكون الشبكة هي صاحبة التركيز،
    /// ولا يحذف أثناء تحرير خلية داخلها (RULE-N22a — نفس حارس معالج Esc).</summary>
    private void _GlobalDelete()
    {
        if (dgvItems.IsCurrentCellInEditMode) return;

        if (dgvItems.ContainsFocus && btnDeleteRow.Enabled) btnDeleteRow.PerformClick();
    }

    /// <summary>
    /// Esc: يُلغي أولاً ما هو جارٍ (تحرير خلية · سطر في لوحة الإضافة)، وإلا يُغلق النموذج (RULE-N47).
    /// <para>
    /// <b>لماذا يُعالَج Esc هنا؟</b> ‏<see cref="KeyboardHelper.WireGlobalShortcuts"/> يعمل على
    /// <c>Form.KeyDown</c> مع <c>KeyPreview</c> فيسبق حقلَ الباركود — ولو لم يُعالَج هنا لأغلق Esc
    /// الفاتورة بدل إلغاء السطر (نفس سبب إزالة F4 من قائمة الاختصارات).
    /// </para>
    /// </summary>
    private void _GlobalEscape()
    {
        if (dgvItems.IsCurrentCellInEditMode)
        {
            dgvItems.CancelEdit();
            return;
        }

        // Esc داخل لوحة الإضافة = إلغاء السطر الجاري وتفريغها (نمط الشاشة المرجعية) — لا إغلاق.
        if (gbEntry.ContainsFocus)
        {
            CancelEntryEdit();
            return;
        }

        btnClose.PerformClick();
    }

    /// <summary>F5: إعادة تحميل القوائم وإعادة حساب الإجماليات (RULE-N47).</summary>
    private async void _RefreshAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            // نحفظ الاختيارات قبل إعادة الربط حتى لا تتغير بيانات الفاتورة الحالية.
            // (المورد اختياره محفوظ في _selectedSupplierId وعرضه في txtSelectedSupplier — لا يُعاد ضبطه هنا.)
            int warehouseId = _SelectedWarehouseId;
            // TASK-075 — هل كان «افتراضي» مقفولاً قبل التحديث؟ (مستند جديد: القفل يبقى كما هو بعد التحديث).
            bool wasDefaultLocked = chkDefaultWarehouse.Checked;

            await LoadLookups();

            if (_invoice != null || _returnDoc != null)
            {
                // مستند محفوظ: السلوك القائم — إلغاء قفل مربع «افتراضي» أولاً حتى لا تُستعاد القيمة المختارة
                // على قائمة مقفلة، ثم تُستعاد قيمة المستودع المحفوظة (WarehouseDto.Id من نوع short —
                // الإسناد بقيمة int لا يطابق أي عنصر).
                if (warehouseId > 0)
                {
                    chkDefaultWarehouse.Checked = false;
                    cmbWarehouse.SelectedValue = Convert.ToInt16(warehouseId);
                }
            }
            else if (!wasDefaultLocked)
            {
                // TASK-075 — مستند جديد لم يكن «افتراضي» فيه مقفولاً: يُستعاد اختيار المستخدم اليدوي كما هو
                // (أو بلا اختيار إن لم يختر) — أما إن كان القفل قائماً فيُترك ما ضبطه LoadLookups (الافتراضي مقفول).
                chkDefaultWarehouse.Checked = false;
                if (warehouseId > 0)
                    cmbWarehouse.SelectedValue = Convert.ToInt16(warehouseId);
                else
                    cmbWarehouse.SelectedIndex = -1;
            }

            CalculateTotals();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحديث بيانات فاتورة المشتريات");
            clsDialogs.Error("تعذر تحديث البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// مؤشر الوضع في شريط العنوان (RULE-N44) — يتبع الوضع الحالي: فاتورة شراء أو مرتجع شراء،
    /// جديد أو محفوظ. عنوان النافذة من نفس المصدر فلا نسخة ثانية للعنوان في مكان آخر.
    /// </summary>
    private void _UpdateModeHeader()
    {
        bool isReturn = _documentMode == PurchaseDocumentMode.PurchaseReturn;

        // «وضع العرض» (RULE-N149): لا مستند ولا مستند مُبتدأ — الشريط يقول ذلك، وعنوان النافذة يبقى كما هو.
        if (!_documentStarted && _invoice is null && _returnDoc is null)
        {
            lblMode.Text = "وضع العرض";
        }
        else
        {
            lblMode.Text = isReturn
                ? (_returnDoc == null
                    ? "(( مرتجع مشتريات جديد ))"
                    : $"(( مرتجع مشتريات — {_returnDoc.ReturnNo} ))")
                : (_invoice == null
                    ? "(( فاتورة مشتريات جديدة ))"
                    : $"(( فاتورة مشتريات — {_invoice.InvoiceNo} ))");
        }

        this.Text = isReturn
            ? (_returnDoc == null ? "مرتجع مشتريات جديد" : $"مرتجع مشتريات - {_returnDoc.ReturnNo}")
            : (_invoice == null ? "فاتورة مشتريات جديدة" : $"فاتورة مشتريات - {_invoice.InvoiceNo}");

        _SyncAcceptButton();
    }

    /// <summary>
    /// الزر الأساسي الذي يستقبله <c>Enter</c> (RULE-N147) — تعريف واحد في الشاشة يُقرأ عند كل ضغطة:
    /// وضع التحرير (فاتورة جديدة/مسودة أو مرتجع جديد) ⇒ «حفظ مسودة» · وضع العرض (مرحّلة/ملغاة أو
    /// مرتجع محفوظ) ⇒ <c>null</c> (بلا أي حفظ أو ترحيل).
    /// <para>
    /// <b>الترحيل ليس زر Enter أبداً:</b> يبقى على زرّه لأنه يخصم/يزيد المخزون ويقفل المستند (§2.4) —
    /// فالمفتاح العابر لا يُرحّل مستنداً مالياً.
    /// </para>
    /// <para>
    /// حارس إلزامي (RULE-N153): التركيز داخل شبكة السطور (أو خلية قيد التحرير) ⇒ <c>null</c>، فـ<c>Enter</c>
    /// هناك يبقى تنقّلاً/إدخالاً داخل الشبكة ولا يُنفّذ زر الوضع أبداً.
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        // RULE-N153 — الشبكة تملك Enter: إدخال سطر لا حفظ/ترحيل، ولا نقر لزر الوضع من داخلها.
        if (dgvItems.ContainsFocus || dgvItems.IsCurrentCellInEditMode) return null;

        // لوحة الإضافة تحمّل سطراً للتعديل: Enter هناك يُثبّت السطر ولا يُنفّذ زر الوضع.
        if (_entryEditingLineKey.HasValue) return null;

        // غير قابل للتحرير (مرحّلة/ملغاة · مرتجع محفوظ) ⇒ لا إجراء لـEnter.
        if (!IsEditable) return null;

        // أثناء الحفظ الجاري الزر معطّل ⇒ لا Enter مزدوج.
        return btnSaveDraft is { Visible: true, Enabled: true } ? btnSaveDraft : null;
    }

    /// <summary>
    /// يزامن <see cref="Form.AcceptButton"/> مع الزر الأساسي للوضع الحالي، فلا يظل Enter مرتبطاً بزر
    /// لم يعد صالحاً بعد تغيّر الوضع (RULE-N147).
    /// </summary>
    private void _SyncAcceptButton() => AcceptButton = _PrimaryActionButton();

    /// <summary>المظهر: ThemeHelper أولاً ثم الثيم الأخضر أخيراً (RULE-N50).</summary>
    private void ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);
        // عنوان النافذة يملكه _UpdateModeHeader وحده (RULE-N44/RULE-N172) — لا نسخة ثانية هنا.

        // الأزرار: ألوانها وخط Tahoma معلنة حرفياً في المصمّم بقيم مطابقة لثوابت الثيم
        // (RULE-N134 / RULE-N144) — فلا يُعاد تنسيقها وقت التشغيل، وتبقى حالة التعطيل
        // المرسومة بـ WireButtonDisabledVisual (RULE-N43) سليمة دون أن يمحوها الثيم.

        GreenThemeHelper.ApplyHeader(lblMode);   // RULE-N53
        GreenThemeHelper.ApplyGrid(dgvItems);    // RULE-N51/N52 — لا يلمس ReadOnly/SelectionMode

        GreenThemeHelper.Apply(this);            // ← الأخير دائماً (RULE-N50)

        // RULE-N97 — التفقيط الحيّ على حقول المال (مرة واحدة لكل نموذج).
        if (!_tafqeetAttached)
        {
            _tafqeetAttached = true;
            LiveTafqeetHelper.Attach(toolTip,
                (txtPaid, "المبلغ المدفوع", LiveTafqeetHelper.ReadMode.Money),
                (numInvoiceDiscount, "خصم الفاتورة", LiveTafqeetHelper.ReadMode.Money),
                (cmbPrice, "سعر التكلفة", LiveTafqeetHelper.ReadMode.Money),
                (txtDiscount, "خصم السطر", LiveTafqeetHelper.ReadMode.Money),
                (txtQuantity, "الكمية", LiveTafqeetHelper.ReadMode.Quantity));
        }
    }

    protected override async void OnLoad(EventArgs e)
    {
        try
        {
            base.OnLoad(e);
            Cursor = Cursors.WaitCursor;
            await LoadLookups();

            _defaultCashSupplierId = await DefaultSelectionHelper.ReadDefaultCashSupplierIdAsync(_serviceProvider) ?? 0;
            if (_defaultCashSupplierId > 0)
            {
                // اسم المورد الافتراضي من بيانات الموردين بالمعرّف؛ وإن تعذّر يبقى النص الحرفي المزروع.
                var defaultSupplierRes = await _serviceProvider
                    .GetRequiredService<ISupplierDesktopService>()
                    .GetByIdAsync(_defaultCashSupplierId);
                if (defaultSupplierRes.IsSuccess && defaultSupplierRes.Value is { } defaultSupplier
                    && !string.IsNullOrWhiteSpace(defaultSupplier.Name))
                {
                    _defaultCashSupplierName = defaultSupplier.Name;
                }
            }

            if (_documentMode == PurchaseDocumentMode.PurchaseReturn)
            {
                // وضع المرتجع: الـDTO يحمل سطوره، فيُربط هنا مباشرة — لا نداء GetByIdAsync على
                // خدمة الفواتير ولا ربط قبل اكتمال القوائم (وإلا أُسند المورد/المستودع الخطأ).
                if (_returnDoc is not null) BindReturn();
                else ResetForm(loadNextNumber: false);   // فتح الشاشة ليس ضغط «جديد» — لا يُولَّد رقم
            }
            else if (_invoice is not null)
            {
                // المستند الكامل يُقرأ بالمعرّف: شاشة القائمة قد تُمرّر رأس الفاتورة بلا سطور، وفتح مسودة
                // بلا سطور يجعل إعادة الحفظ تُسقط أصنافها (فقد بيانات)، وكذلك تُقرأ الحالة الحقيقية
                // فلا يُعدَّل مستند رُحّل من شاشة أخرى.
                var full = await _purchaseApi.GetByIdAsync(_invoice.Id);
                if (!full.IsSuccess || full.Value is null)
                {
                    // لا نكمل برأس وحده: ذلك يُظهر حقولاً ناقصة ويسمح بحفظ يُسقط سطور الفاتورة.
                    clsDialogs.Error(full.Error ?? "تعذر تحميل تفاصيل الفاتورة.");
                    CaptureSavedSignature();   // إغلاق مسار الخطأ يمرّ بـFormClosing فلا سؤال فقدان كاذب (RULE-N25)
                    Close();
                    return;
                }

                _invoice = full.Value;
                BindInvoice();

                // RULE-N217 — مسودة محفوظة: «هل الصنف ينتهي؟» لسطورها يُقرأ مرة واحدة لكل صنف (نداء
                // واحد لكل معرّف، تتابعاً بلا Task.WhenAll) حتى يُعدَّل السطر وتاريخه ظاهر ومطالَب به.
                foreach (int productId in _lines.Select(l => l.ProductId).Distinct())
                    await CacheTrackExpiryAsync(productId);
            }
            else ResetForm(loadNextNumber: false);   // فتح الشاشة ليس ضغط «جديد» — لا يُولَّد رقم

            // الراديو + رؤية الحقول + العنوان + الحالة + الإجماليات — من مصدر واحد (RULE-N150).
            _ApplyDocumentMode();
            ApplyUiTheme();

            // وضع العرض (RULE-N149): الحقول معطّلة حتى «🆕 جديد» — التركيز على زر «جديد» بدل الباركود المعطّل.
            if (IsEditable && !_documentStarted) btnNew.Focus();
            else if (IsEditable) FocusEntryBarcode();
            else btnClose.Focus();

            // RULE-N22a — الشبكة عرض/اختيار فقط: الإدخال كله في لوحة الإضافة أعلاه، فصفوفها لا تُضاف
            // من الشبكة (AllowUserToAddRows/ReadOnly مضبوطان في SetupGrid) ولا تحرير خلية فيها.
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تحميل النموذج");
            clsDialogs.Error("حدث خطأ في تحميل البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
            {
                Cursor = Cursors.Default;
                // خطّ الأساس بعد اكتمال التحميل والربط — فلا تنبيه كاذب عند الإغلاق بلا تعديل (RULE-N25).
                CaptureSavedSignature();
            }
        }
    }

    private async Task LoadLookups()
    {
        try
        {
            // المورد لا يُحمَّل كقائمة منسدلة: اختياره من منتقي الموردين القائم (زر «اختيار مورد»).
            var warehouseRes = await _warehouseApi.GetAllAsync();
            if (warehouseRes.IsSuccess && warehouseRes.Value is not null)
            {
                // TASK-075 — الاختيار الافتراضي ومربع «افتراضي» في البيت الواحد DefaultSelectionHelper (RULE-N169):
                // «الاسم (الرقم) — افتراضي» + قفل القائمة على الافتراضي في المستند الجديد، وأول نشط عند غيابه.
                await DefaultSelectionHelper.BindWarehouseDefaultToggleAsync(
                    _serviceProvider, chkDefaultWarehouse, cmbWarehouse,
                    warehouseRes.Value.ToList(), isNewDocument: _invoice == null && _returnDoc == null);
            }
            else
            {
                clsDialogs.Error(warehouseRes.Error ?? "تعذر تحميل قائمة المستودعات.");
            }

            // الصناديق (نشطة فقط) — R-2: ربط فاتورة الشراء بصندوق (يُخفى في وضع المرتجع).
            var cashBoxRes = await _cashBoxApi.GetAllAsync();
            if (cashBoxRes.IsSuccess && cashBoxRes.Value is not null)
            {
                var cashBoxes = cashBoxRes.Value.Where(c => c.IsActive).ToList();
                // TASK-075 — الافتراضي ببيت واحد DefaultSelectionHelper (RULE-N169): «الاسم (الرقم) — افتراضي»
                // + قفل القائمة على الافتراضي بمربع chkDefaultCashBox في المستند الجديد، وأول نشط عند غيابه.
                await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
                    _serviceProvider, chkDefaultCashBox, cmbCashBox,
                    cashBoxes, isNewDocument: _invoice == null && _returnDoc == null);
            }
            else
            {
                Log.Warning("تعذر تحميل قائمة الصناديق: {Error}", cashBoxRes.Error);
                clsDialogs.Error(cashBoxRes.Error ?? "تعذر تحميل قائمة الصناديق.");
            }

            // الأصناف لم تعد مصدر باركود: باركود السطر من وحدته (ProductUnits.Barcode — TASK-031)،
            // والنداء يبقى فحصاً لتوفّر الخدمة وتغذية رسالتها العربية عند تعذّره.
            var productRes = await _productApi.GetAllAsync();
            if (!productRes.IsSuccess || productRes.Value is null)
                clsDialogs.Error(productRes.Error ?? "تعذر تحميل قائمة الأصناف.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تحميل البيانات");
            clsDialogs.Error("حدث خطأ في تحميل البيانات. يرجى إعادة المحاولة.");
        }
    }

    private void BindInvoice()
    {
        _documentStarted = true;   // المستند المحفوظ مُبتدأ — لا يُقفل بمنطق «لم تبدأ»
        _isUpdating = true;
        try
        {
            this.Text = $"فاتورة مشتريات - {_invoice!.InvoiceNo}";
            DocumentNumberHelper.ShowStored(txtInvoiceNo, _invoice.InvoiceNo);
            dtpDate.Value = _invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue);
            _SetSelectedSupplier(_invoice.SupplierId, _invoice.SupplierName);
            // TASK-075 — فاتورة محفوظة: إلغاء قفل «افتراضي» أولاً حتى لا تُستعاد قيمة المستند على قائمة مقفلة.
            chkDefaultWarehouse.Checked = false;
            // WarehouseDto.Id من نوع short — الإسناد بقيمة int لا يطابق أي عنصر فيُفرغ المستودع المحفوظ.
            cmbWarehouse.SelectedValue = Convert.ToInt16(_invoice.WarehouseId);
            // TASK-069 — نوع الدفع المحفوظ يُستعاد بدقة: 1=نقدي · 2=آجل · 3=مختلط · غير المعروف ⇒ نقدي.
            PaymentType savedType = _invoice.PaymentType switch
            {
                (byte)PaymentType.Credit => PaymentType.Credit,
                (byte)PaymentType.Mixed => PaymentType.Mixed,
                _ => PaymentType.Cash
            };
            _SetPaymentTypeRadio(savedType);
            _autoConvertedCreditToMixed = false;
            // R-2: الصندوق ورقم فاتورة المورد المحفوظان يُعرضان كما هما.
            // TASK-075 — إلغاء قفل «افتراضي» أولاً ثم عرض الصندوق المحفوظ (أو بلا اختيار).
            chkDefaultCashBox.Checked = false;
            if (_invoice.CashBoxId is int savedCashBoxId && savedCashBoxId > 0)
                cmbCashBox.SelectedValue = savedCashBoxId;
            else
                cmbCashBox.SelectedIndex = -1;
            txtSupplierInvoiceNo.Text = _invoice.SupplierInvoiceNo ?? string.Empty;

            // سقف الحقل من المصمّم لا يكفي لخصم أكبر: نوسّعه قبل الإسناد بدل رمي ArgumentOutOfRangeException
            // أو قصّ الخصم بصمت (المعروض = المحفوظ).
            if (numInvoiceDiscount.Maximum < _invoice.DiscountAmount)
                numInvoiceDiscount.Maximum = _invoice.DiscountAmount;
            numInvoiceDiscount.Value = _invoice.DiscountAmount;
            txtPaid.Text = clsFormat.Money(_invoice.PaidAmount);
            // TASK-087 — يُحمَّل البيان المحفوظ كما هو بلا اعتباره تعديلاً يدوياً (ثم يُقاس مطابقته للصيغة أسفل).
            SetNotesTextSilently(_invoice.Notes ?? string.Empty);

            _lines.Clear();
            foreach (var item in _invoice.Items)
            {
                _lines.Add(new InvoiceLineItem
                {
                    LineId = item.Id,   // RULE-N254 (TASK-079): «رقم السطر» = LineId من قاعدة البيانات
                    ProductId = item.ProductId,
                    ProductCode = item.ProductCode,
                    ProductName = item.ProductName,
                    // الوحدة المحفوظة على السطر تُحمَل لتعود كما هي عند إعادة الحفظ (لا تُستبدل بالوحدة الأساسية).
                    ProductUnitId = item.ProductUnitId,
                    // اسم الوحدة يُعرض في عمود «الوحدة» — لا يبقى اختيار الوحدة في اللوحة غير مرئي في الشبكة.
                    UnitName = item.ProductUnitName,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitPrice,
                    UnitPrice = item.UnitPrice,    // ما يُرسل عند الحفظ هو سعر الوحدة — فيُعرض هو لا التكلفة المستقرّة
                    DiscountAmount = item.DiscountAmount,
                    // RULE-N217 — تاريخ انتهاء السطر المحفوظ يُستعاد كما هو، فيُعرض في الشبكة ويُعاد
                    // إرساله عند إعادة الحفظ (لا يُفقد بين فتح مسودة وحفظها).
                    ExpiryDate = item.ExpiryDate
                });
            }

            // TASK-087 — البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق المستند (وإلا فهو تعديل مستخدم محفوظ).
            _notesAuto = !string.IsNullOrWhiteSpace(_invoice!.Notes)
                && string.Equals(_invoice.Notes!.Trim(), _BuildAutoNote(), StringComparison.Ordinal);
        }
        finally
        {
            _isUpdating = false;
        }

        _UpdateModeHeader();
        CaptureSavedSignature();
    }

    /// <summary>
    /// ربط مرتجع شراء محمَّل بالشاشة (نظير <see cref="BindInvoice"/>). الـDTO لا يحمل كود الصنف،
    /// فيبقى <c>ProductCode</c> فارغاً، واسم الوحدة يأتي من <c>PurchaseReturnItemDto.ProductUnitName</c>.
    /// <para>
    /// سعر السطر = <c>UnitCost</c> نفسه (<c>UnitPrice</c>) لأن <c>LineTotal</c> تُحسب من <c>UnitPrice</c>
    /// و<i>_FirstLineError</i> يتحقق من <c>UnitCost</c> — فلا سطر محمَّل بتكلفة صفر يُرفض عند الترحيل.
    /// </para>
    /// </summary>
    private void BindReturn()
    {
        _documentStarted = true;   // المرتجع المحفوظ مُبتدأ — لا يُقفل بمنطق «لم تبدأ»
        _isUpdating = true;
        try
        {
            // مرتجع محفوظ: معرّفه يمنع إنشاء نسخة ثانية عند إعادة محاولة الترحيل.
            _createdReturnId = _returnDoc!.Id;
            ClearReturnSource();
            _sourcePurchaseInvoiceId = _returnDoc.PurchaseInvoiceId;
            DocumentNumberHelper.ShowStored(txtInvoiceNo, _returnDoc.ReturnNo);
            dtpDate.Value = _returnDoc.ReturnDate.ToDateTime(TimeOnly.MinValue);
            _SetSelectedSupplier(_returnDoc.SupplierId, _returnDoc.SupplierName);
            // TASK-075 — مرتجع محفوظ: إلغاء قفل «افتراضي» أولاً حتى لا تُستعاد قيمة المستند على قائمة مقفلة.
            chkDefaultWarehouse.Checked = false;
            // WarehouseDto.Id من نوع short — الإسناد بقيمة int لا يطابق أي عنصر فيُفرغ المستودع المحفوظ.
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
                    ProductCode = string.Empty,   // غير موجود في PurchaseReturnItemDto
                    ProductName = item.ProductName,
                    ProductUnitId = item.ProductUnitId,
                    UnitName = item.ProductUnitName,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitCost,
                    UnitPrice = item.UnitCost,
                    DiscountAmount = 0m,
                    ConversionFactor = 1m
                });
            }

            // TASK-087 — البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق المستند (وإلا فهو تعديل مستخدم محفوظ).
            _notesAuto = !string.IsNullOrWhiteSpace(_returnDoc!.Notes)
                && string.Equals(_returnDoc.Notes!.Trim(), _BuildAutoNote(), StringComparison.Ordinal);
        }
        finally
        {
            _isUpdating = false;
        }

        _UpdateModeHeader();
        CaptureSavedSignature();
    }

    /// <summary>
    /// إعادة ضبط المحرر لمستند جديد — <b>يتبع الوضع الحالي</b>: حقول الفاتورة (نوع الدفع · خصم
    /// الترويسة · المدفوع) لا تُعاد تهيئتها في وضع المرتجع لأنها مخفيّة وعقد المرتجع لا يحملها.
    /// </summary>
    private void ResetForm(bool loadNextNumber = false)
    {
        bool isReturn = _documentMode == PurchaseDocumentMode.PurchaseReturn;

        // مستند جديد ⇒ لا مستند مرتجع سابق ولا معرّف محفوظ يُرحَّل بدل الجديد (لا تكرار للمستند)
        // ولا مرجع فاتورة أصلية سابقة (F-10-6).
        _returnDoc = null;
        _createdReturnId = null;
        ClearReturnSource();

        // مستند جديد ⇒ كاش «هل الصنف ينتهي؟» يبدأ فارغاً فلا تُقرأ قيمة قديمة إن تغيّر الصنف في شاشة أخرى
        // (يُعاد ملؤه عبر CacheTrackExpiryAsync عند تحميل مسودة أو عند إضافة صنف).
        _trackExpiryByProduct.Clear();
        _unknownTrackExpiry.Clear();

        // D-08 — مستند جديد: حقل الرقم قابل للتعديل، ويُعرض الرقم التالي بلا استهلاك (PeekNext) عند زر «جديد» فقط.
        // فتح الشاشة أو تبديل الوضع لا يولّد رقماً: الحقل يبقى فارغاً وقابلاً للكتابة اليدوية بعد بدء المستند.
        txtInvoiceNo.Clear();
        DocumentNumberHelper.SetEditable(txtInvoiceNo, true);
        if (loadNextNumber)
            _ = DocumentNumberHelper.LoadNextAsync(txtInvoiceNo, _documentSequenceApi, CurrentSequenceKey);

        dtpDate.Value = DateTime.Now;

        // G5-10: المستند الجديد بلا مورد مختار — يُفرَّغ المورد المعروض والمعرّف فلا يورّث مستنداً سابقاً.
        _SetSelectedSupplier(0, null);

        if (!isReturn)
        {
            // نوع الدفع يعود إلى «نقدي» في المستند الجديد — لا يورّث نوع المستند السابق المحمَّل (تحت حارس).
            _SetPaymentTypeRadio(PaymentType.Cash);
            _autoConvertedCreditToMixed = false;
            _ApplyDefaultCashSupplierIfNone();
            numInvoiceDiscount.Value = 0;
            txtPaid.Text = "0";
            // TASK-075 — مستند جديد: حالة «افتراضي» للصندوق من آخر ربط في البيت الواحد
            // DefaultSelectionHelper (محدد + قائمة مقفلة على الافتراضي النشط، أو غير محدد + قائمة مفعّلة على أول نشط).
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
            txtSupplierInvoiceNo.Clear();
        }

        // TASK-075 — المخزن يعود لاختياره الافتراضي في المستند الجديد (نفس المسار في وضعي الفاتورة والمرتجع).
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultWarehouse);

        _lines.Clear();

        // TASK-087 — «جديد»: البيان تلقائي من جديد (لا تعديل مستخدم سابق) — يُملأ من السياق عند إعادة الحساب.
        SetNotesTextSilently(string.Empty);
        _notesAuto = true;

        // RULE-N183 — مسار إعادة الضبط يزيل أي علامة «مطلوب» موروثة من محاولة حفظ سابقة.
        RequiredFieldHelper.Clear(this);

        // مستند جديد ⇒ لوحة الإضافة تبدأ من باركود فارغ — فلا يبقى سطر نصف مُدخل من مستند سابق.
        ResetEntryPanel();
        if (IsEditable && _documentStarted) FocusEntryBarcode();   // وضع العرض: لا تركيز على حقل معطّل

        _UpdateModeHeader();
        CaptureSavedSignature();
    }

    /// <summary>
    /// عند الظهور: المؤشر على باركود لوحة الإضافة — أول ما يفعله المستخدم. (<c>OnLoad</c> يسبق الظهور
    /// فلا ينجح <c>Focus</c> فيه، ولذلك يقع الطلب هنا.)
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        // وضع العرض (RULE-N149): الحقول معطّلة حتى «🆕 جديد» — التركيز على زر «جديد» بدل الباركود المعطّل.
        if (IsEditable && !_documentStarted) btnNew.Focus();
        else if (IsEditable) FocusEntryBarcode();
        else btnClose.Focus();
    }

    /// <summary>
    /// إعداد الشبكة: <b>عرض واختيار فقط</b> — الإدخال كله في لوحة «إضافة صنف» أعلى الشاشة
    /// (TASK-014)، فلا تحرير داخل الخلية ولا صف إدخال جديد هنا. أعمدة الشبكة تُقرأ من
    /// <see cref="InvoiceLineItem"/> فقط، ولا تحمل الشاشة أي منطق بحث/دمج للأصناف.
    /// </summary>
    private void SetupGrid()
    {
        dgvItems.AutoGenerateColumns = false;
        dgvItems.Columns.Clear();
        // RULE-N254 — «رقم الصنف» = ProductId من قاعدة البيانات دائماً (معرّف الصنف الحقيقي).
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColProductId",
            HeaderText = "رقم الصنف",
            DataPropertyName = "ProductId",
            Width = 65,
            MinimumWidth = 55,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColCode", HeaderText = "الكود/الباركود", DataPropertyName = "ProductCode", Width = 150 });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColName", HeaderText = "اسم المنتج", DataPropertyName = "ProductName", Width = 250, ReadOnly = true });
        // عمود الوحدة: اللوحة تتيح اختيار وحدة الصنف، وبدون هذا العمود يبقى الاختيار غير مرئي في الشبكة.
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColUnit", HeaderText = "الوحدة", DataPropertyName = "UnitName", Width = 90, ReadOnly = true });
        // RULE-N217 — تاريخ انتهاء صلاحية السطر: يُعرض لكل سطر، ويُطالَب به فقط لأصناف «ينتهي؟ = نعم».
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColExpiry", HeaderText = "الانتهاء", DataPropertyName = "ExpiryDate", Width = 100, ReadOnly = true });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColQty", HeaderText = "الكمية", DataPropertyName = "Quantity", Width = 80 });
        // عمود التكلفة: يُعرض من UnitCost، والاشتراك في المُنشئ يُزامن UnitCost = UnitPrice عند كل
        // تأكيد سطر — فما تراه في الشبكة هو نفسه ما يُرسل في الطلب (لا صفر ولا سعر قديم).
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColCost", HeaderText = "التكلفة", DataPropertyName = "UnitCost", Width = 100 });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColDisc", HeaderText = "خصم", DataPropertyName = "DiscountAmount", Width = 80 });
        dgvItems.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColTotal", HeaderText = "الإجمالي", DataPropertyName = "LineTotal", Width = 120, ReadOnly = true, DefaultCellStyle = new DataGridViewCellStyle { ForeColor = GreenThemeHelper.TextStrong, Font = new Font(dgvItems.Font, FontStyle.Bold) } });

        // RULE-N169: الدلالة تُعلَن (مبلغ مالي) والنمط يأتي من clsFormat الحيّ عبر البيت الواحد — لا "N2" مكتوبة هنا.
        GridFormatHelper.ApplyColumns(dgvItems, GridFormatKind.Money, "ColTotal");

        // RULE-N22 — شبكة عرض: لا صف إدخال، ولا تحرير (SelectionMode = FullRowSelect معلن في المصمّم — A-7).
        dgvItems.AllowUserToAddRows = false;
        dgvItems.ReadOnly = true;

        dgvItems.DataSource = _lines;

        // النقر المزدوج يحمّل السطر في اللوحة (نمط frmAddUpdateSalesInvoice) — لا تحرير داخل الخلية.
        dgvItems.CellDoubleClick += DgvItems_CellDoubleClick;

        // اختيار السطر يحدّث أزرار تعديل/حذف — دالة واحدة UpdateLineActions (RULE-N171/N172).
        dgvItems.SelectionChanged += (_, _) => UpdateLineActions();

        // RULE-N217 — تاريخ الانتهاء يُعرض yyyy/MM/dd و«—» عند غيابه: **نفس آلية شاشة البيع**
        // (CellFormatting) لا أسلوب خلية محلي، فلا يختلف العرض بين الشاشتين (RULE-N169).
        dgvItems.CellFormatting += DgvItems_CellFormatting;

        // RULE-N153 — Enter داخل شبكة السطور تنقّل ولا ينفّذ الزر الأساسي أبداً:
        // AcceptButton يُفرَّغ عند دخول الشبكة ويُعاد عند مغادرتها.
        dgvItems.Enter += (_, _) => _SyncAcceptButton();
        dgvItems.Leave += (_, _) => _SyncAcceptButton();

        UpdateLineActions();
    }

    /// <summary>
    /// نقر مزدوج على سطر ⇒ تحميله في لوحة «إضافة صنف» لتعديله، و<c>Esc</c> للإلغاء.
    /// الحكم على «هل التعديل مسموح» يأتي من <c>gbEntry.Enabled</c> نفسه الذي يضبطه
    /// <see cref="UpdateUIState"/> — فلا نسخة ثانية من شرط «مسودة» هنا (RULE-N172).
    /// </summary>
    private void DgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvItems.Rows.Count) return;
        if (_isSaving || !gbEntry.Enabled) return;
        if (dgvItems.Rows[e.RowIndex].DataBoundItem is not InvoiceLineItem line) return;

        BeginEditEntryLine(line);
    }

    /// <summary>صيغة عرض تاريخ الانتهاء — نفس صيغة شاشة البيع حرفياً.</summary>
    private const string ExpiryDateFormat = "yyyy/MM/dd";

    /// <summary>
    /// عرض عمود «الانتهاء»: <c>yyyy/MM/dd</c> و«—» عند سطر بلا تاريخ — آلية <c>CellFormatting</c>
    /// نفسها المستخدمة في <c>frmAddUpdateSalesInvoice</c>، والقيمة تُقرأ من نموذج السطر لا من نص الخلية.
    /// </summary>
    private void DgvItems_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvItems.Rows.Count) return;
        if (dgvItems.Rows[e.RowIndex].DataBoundItem is not InvoiceLineItem line) return;

        if (dgvItems.Columns[e.ColumnIndex].Name != "ColExpiry") return;

        DateTime? expiry = line.ExpiryDate;
        e.Value = expiry.HasValue ? expiry.Value.ToString(ExpiryDateFormat) : "—";
        e.FormattingApplied = true;
    }

    // ── لوحة إدخال السطر (مدمجة في الشاشة) ──────────────────────────────────

    /// <summary>
    /// بحث الباركود للوحة الإضافة: <b>حلّ باركود الوحدة</b> — مصدر الباركود الوحيد هو
    /// <c>ProductUnits.Barcode</c> (<c>TASK-031</c>)، فيُعاد مع الصنف الوحدةُ التي تملك الباركود
    /// ومعامل تحويلها؛ واللوحة تختار وحدتها بالمعرّف (<c>PickUnit</c>).
    /// لا قائمة أصناف احتياطية: فشل الحلّ = باركود غير مسجّل ⇒ يفتح المكوّن منتقي الأصناف.
    /// السعر لا يأتي من هنا — <c>ProductDto</c> يحمل سعري بيع/شراء مرميّين على <c>0m</c> (مقيس)،
    /// والسعر من <see cref="ProductUnitDto.CostPrice"/>.
    /// </summary>
    private async Task<BarcodeResolutionDto?> ResolveBarcodeAsync(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode)) return null;

        var result = await _productApi.ResolveBarcodeAsync(barcode.Trim());
        if (!result.IsSuccess || result.Value is null) return null;

        // RULE-N217 — حلّ الباركود لا يحمل TrackExpiry، فيُقرأ الصنف مرة واحدة لكل معرّف (ولا مرة
        // لكل سطر) قبل أن تسأل اللوحة عن إظهار حقل «الانتهاء» والمطالبة به.
        await CacheTrackExpiryAsync(result.Value.ProductId);

        return result.Value;
    }

    /// <summary>
    /// يحفظ «هل الصنف ينتهي؟» لمعرّف صنف **مرة واحدة** — لا نداء متكرّر لنفس الصنف ولا
    /// <c>Task.WhenAll</c>. يُستهلك من مسار الباركود ومسار تحميل المسودة (RULE-N169: بيت واحد للحكم).
    /// </summary>
    private async Task CacheTrackExpiryAsync(int productId)
    {
        if (productId <= 0 || _trackExpiryByProduct.ContainsKey(productId) || _unknownTrackExpiry.Contains(productId)) return;

        var result = await _productApi.GetByIdAsync(productId);
        if (result.IsSuccess && result.Value is not null)
        {
            _trackExpiryByProduct[productId] = result.Value.TrackExpiry;
            _unknownTrackExpiry.Remove(productId);
        }
        else
        {
            // فشل القراءة = «غير معروفة» لا «لا ينتهي» (A-3): لا يُعطَّل حقل الانتهاء ولا يُمحى تاريخ محفوظ.
            _unknownTrackExpiry.Add(productId);
        }
    }

    /// <summary>
    /// منتقي الأصناف (F4 أو باركود غير مسجّل) — <see cref="frmProductSelection"/> القائم (RULE-N169)،
    /// ويُمرَّر المستودع المختار فيُظهر أرصدة ذلك المخزن. الإلغاء يعود <c>null</c> بلا أي تغيير.
    /// </summary>
    private Task<PickedProduct?> PickProductAsync()
    {
        // TASK-075 — الحارس الثاني: لا يُفتح منتقي الأصناف بلا مخزن محدد (إشعار عربي + تركيز على المخزن).
        if (!DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse))
            return Task.FromResult<PickedProduct?>(null);

        using var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();
        if (_SelectedWarehouseId > 0) dialog.WarehouseId = Convert.ToInt16(_SelectedWarehouseId);

        // RULE-N268 — الكائن المحمَّل والوحدة المختارة يصلان عبر DataBack قبل الإغلاق فيُستهلكان بلا إعادة قراءة.
        ProductDto? picked = null;
        ProductUnitDto? pickedUnit = null;
        dialog.DataBack += (_, d) => { picked = d.Product; pickedUnit = d.Unit; };

        if (dialog.ShowDialog(this) != DialogResult.OK || picked is null)
            return Task.FromResult<PickedProduct?>(null);

        // RULE-N217 — المنتقي يُعيد ProductDto كاملاً ⇒ «هل الصنف ينتهي؟» يُحفظ مباشرة بلا نداء إضافي.
        _trackExpiryByProduct[picked.Id] = picked.TrackExpiry;
        _unknownTrackExpiry.Remove(picked.Id);   // صارت القيمة معروفة — تزول حالة «غير معروفة»

        return Task.FromResult<PickedProduct?>(
            new PickedProduct(picked, pickedUnit));
    }

    // ── لوحة إدخال السطر (مدمجة في الشاشة) ─────────────────────────────────

    /// <summary>هل الصنف مسجَّل «ينتهي؟ = نعم»؟ تاريخ الصلاحية إلزامي في فاتورة الشراء وحدها (RULE-N217).</summary>
    private bool EntryTracksExpiryFor(int productId)
    {
        if (_documentMode != PurchaseDocumentMode.Purchase) return false;
        if (_trackExpiryByProduct.TryGetValue(productId, out bool tracksExpiry)) return tracksExpiry;

        // A-3: فشل قراءة الصنف = «غير معروفة» ⇒ يُعامَل كـ«ينتهي» فيُترك الحقل مفعّلاً ولا يُمحى التاريخ المدخل،
        // والخدمة (بعد C-2) تحكم بـTrackExpiry الصحيح.
        return IsTrackExpiryUnknown(productId);
    }

    /// <summary>حالة «غير معروفة» (A-3): فشل قراءة الصنف — لا نعرف هل ينتهي أم لا.</summary>
    private bool IsTrackExpiryUnknown(int productId)
        => productId > 0
           && !_trackExpiryByProduct.ContainsKey(productId)
           && _unknownTrackExpiry.Contains(productId);

    /// <summary>
    /// تاريخ الانتهاء الذي يُكتب في السطر: المعروف «ينتهي؟ = نعم» ⇒ قيمة الحقل، «لا» ⇒ null؛
    /// وحالة «غير معروفة» (R5c) ⇒ لا يُلفَّق تاريخ اليوم — يبقى تاريخ السطر المحفوظ إن وُجد وإلا null،
    /// ويُترك الحكم للخدمة (<c>EffectiveExpiryDate.Resolve</c>).
    /// </summary>
    private DateTime? ResolveEntryExpiryDate(int productId, InvoiceLineItem? editingLine)
    {
        if (_trackExpiryByProduct.TryGetValue(productId, out bool tracksExpiry))
            return tracksExpiry ? dtpExpiry.Value.Date : (DateTime?)null;

        // السطر المحفوظ يُعرض تاريخه في الحقل (BeginEditEntryLine) ⇒ ما يعرضه الحقل هو تاريخ السطر المحفوظ/المعدَّل.
        return editingLine?.ExpiryDate is not null ? dtpExpiry.Value.Date : (DateTime?)null;
    }

    /// <summary>
    /// حقل «الانتهاء» ظاهر دائماً (لا يُخفى أبداً)؛ يُفعَّل تلقائياً فقط لصنف مسجَّل «ينتهي؟ = نعم»
    /// (<c>Product.TrackExpiry</c> — <c>RULE-N217</c>) بلا سؤال المستخدم، وإلا يُعطَّل بلا تاريخ
    /// (المظهر الرمادي الموحّد من WireDisabledVisuals).
    /// </summary>
    private void ApplyExpiryVisibility()
    {
        lblExpiryCaption.Visible = true;
        dtpExpiry.Visible = true;
        dtpExpiry.Enabled = _entryTracksExpiry;
    }

    /// <summary>يعيد المؤشر إلى الباركود مع تحديد ما فيه — نهاية كل سطر وبدايته.</summary>
    private void FocusEntryBarcode()
    {
        txtBarcode.Focus();
        txtBarcode.SelectAll();
    }

    /// <summary>
    /// يحمّل سطراً موجوداً في اللوحة لتعديله. <b>لا يُعدَّل السطر هنا:</b> التغيير يقع في
    /// الحفظ وحده، فـ<see cref="CancelEntryEdit"/> لا يحتاج نسخة احتياطية.
    /// </summary>
    private void BeginEditEntryLine(InvoiceLineItem line)
    {
        if (line is null) return;

        _entryProductId = 0;                        // الهوية تأتي من السطر نفسه حتى يمسح المستخدم باركوداً
        _entryEditingLineKey = line.LineKey;

        txtBarcode.Text = line.Barcode ?? line.ProductCode ?? string.Empty;
        txtItemCode.Text = line.ProductCode ?? string.Empty;
        lblProductName.Text = line.ProductName ?? string.Empty;
        txtQuantity.Text = line.Quantity.ToString("0.###");
        FillPriceChoices(null, savedPrice: line.UnitPrice);   // السعر المحفوظ يبقى حتى تُحمَّل وحدات السطر
        txtDiscount.Text = line.DiscountAmount.ToString("0.###");
        dtpExpiry.Value = line.ExpiryDate ?? DateTime.Today;

        // تعديل سطر لصنف «ينتهي؟ = نعم» ⇒ يُفعَّل حقل الانتهاء بتاريخه المحفوظ تلقائياً (RULE-N217).
        _entryTracksExpiry = EntryTracksExpiryFor(line.ProductId);
        ApplyExpiryVisibility();

        UpdateLineActions();

        txtQuantity.Focus();
        txtQuantity.SelectAll();

        // الوحدات تُحمَّل بلا حجب الواجهة؛ وقائمة الوحدات لا تمسّ سعر السطر المحمَّل (_entrySuppressUnitPrice).
        _ = LoadUnitsForEditAsync(line);
    }

    /// <summary>يُلغي التعديل ويُفرّغ اللوحة ويعيد المؤشر إلى الباركود.</summary>
    private void CancelEntryEdit()
    {
        ResetEntryPanel();
        FocusEntryBarcode();
    }

    /// <summary>يُفرّغ اللوحة إلى حالة سطر جديد (بلا لمس سطور المستند).</summary>
    private void ResetEntryPanel()
    {
        txtBarcode.Clear();
        txtItemCode.Clear();
        lblProductName.Text = string.Empty;

        _entrySuppressUnitPrice = true;
        try { cmbUnit.DataSource = null; }
        finally { _entrySuppressUnitPrice = false; }

        txtQuantity.Text = "1";
        FillPriceChoices(null);          // تفريغ قائمة السعر والنص تحت الحارس (Items.Clear · SelectedIndex=-1 · Text="")
        txtDiscount.Text = "0";
        dtpExpiry.Value = DateTime.Today;
        lblLineTotal.Text = clsFormat.Money(0m);

        _entryProductId = 0;
        _entryEditingLineKey = null;

        // سطر جديد = لا صنف ⇒ لا سياسة انتهاء.
        _entryTracksExpiry = false;
        ApplyExpiryVisibility();

        UpdateLineActions();
    }

    /// <summary>
    /// نقطة الدخول العامة للحفظ — يستدعيها زر «إضافة» في صف أوامر الأصناف
    /// (نفس ما كان يفعله زر الإضافة داخل اللوحة سابقاً · <c>RULE-N205</c>).
    /// </summary>
    private async Task SubmitEntryLineAsync()
    {
        try
        {
            await AddOrUpdateEntryLineAsync();
        }
        catch (Exception)
        {
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// الحفظ الوحيد: تحقق ⇒ قصّ الخصم على قيمة السطر ⇒ <b>سطر مرشَّح</b> ⇒ <b>دمج كمية</b>
    /// لسطر بنفس (الصنف + الوحدة) ⇒ إضافة/تحديث ⇒ تفريغ اللوحة ⇒ إعادة المجاميع ⇒ باركود.
    /// </summary>
    private async Task AddOrUpdateEntryLineAsync()
    {
        if (!IsEditable) return;
        if (_entryBusy) return;

        _entryBusy = true;
        try
        {
            await CommitEntryLine();
        }
        finally
        {
            _entryBusy = false;
        }
    }

    private async Task CommitEntryLine()
    {
        var lines = _lines;

        var editingLine = _entryEditingLineKey is { } key
            ? lines.FirstOrDefault(l => l.LineKey == key)
            : null;

        // في التعديل: السطر نفسه هو دليل الصنف (اللوحة لا تحمل هوية الصنف للوهلة الأولى).
        if (_entryProductId == 0 && editingLine is null)
        {
            clsDialogs.Warning("اختر الصنف أولاً بالباركود أو بمفتاح F4.");
            FocusEntryBarcode();
            return;
        }

        // لا يُكتب نص باركود بجانب `ProductId` لصنف آخر: باركود مكتوب لم يمرّ على Enter يُحلّ الآن
        // كما لو ضغط المستخدم Enter في حقل الباركود (وفي التعديل: أي نص يخالف هوية السطر المحمَّل).
        // الهوية = **باركود الوحدة المختارة** (`ProductUnits.Barcode`) ثم باركود السطر المحمَّل — `TASK-031`.
        string typedBarcode = txtBarcode.Text.Trim();
        string identityBarcode = UnitBarcode(cmbUnit.SelectedItem as ProductUnitDto);
        if (identityBarcode.Length == 0)
            identityBarcode = (editingLine?.Barcode ?? editingLine?.ProductCode ?? string.Empty).Trim();

        bool barcodeChanged = typedBarcode.Length > 0
                              && !string.Equals(typedBarcode, identityBarcode, StringComparison.OrdinalIgnoreCase)
                              && (editingLine is not null || identityBarcode.Length > 0);

        if (barcodeChanged && !await ResolveTypedBarcodeEntryAsync(typedBarcode)) return;

        if (!EnsureUnitSelected()) return;
        if (!EnsureExpiry()) return;
        if (!EnsureQuantity()) return;
        if (!EnsurePrice()) return;
        if (!EnsureDiscount()) return;

        // الحكم وقع في Ensure* أعلاه — والقراءة هنا من نفس بيت التحقق (RULE-N169).
        _ = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal quantity);
        _ = clsValidation.TryParseDecimal(cmbPrice.Text, out decimal price);
        _ = clsValidation.TryParseDecimal(txtDiscount.Text, out decimal discount);

        var unit = (ProductUnitDto)cmbUnit.SelectedItem!;
        int productId = _entryProductId > 0 ? _entryProductId : editingLine!.ProductId;
        // باركود السطر = ما مسحه المستخدم، وإلا باركود وحدته — ولا يُلفَّق باركود من الصنف (TASK-031).
        string barcode = txtBarcode.Text.Trim();
        if (barcode.Length == 0)
            barcode = UnitBarcode(unit);
        if (barcode.Length == 0)
            barcode = editingLine?.Barcode ?? editingLine?.ProductCode ?? string.Empty;

        // خصم السطر لا يتجاوز قيمة السطر (الكمية × السعر) — نفس تقييد الشاشة المرجعية.
        decimal maxDiscount = Math.Max(0m, quantity * price);
        if (discount > maxDiscount)
        {
            discount = maxDiscount;
            txtDiscount.Text = discount.ToString("0.###");
            clsDialogs.Info(
                $"لا يمكن أن يتجاوز خصم السطر قيمة السطر ({clsFormat.Money(maxDiscount)}).\n" +
                $"تم تقييد الخصم إلى {clsFormat.Money(maxDiscount)}.");
        }

        // السطر المرشَّح: كل قيم السطر قبل أي مساس بالسطور.
        var candidate = new InvoiceLineItem
        {
            ProductId = productId,
            ProductCode = barcode,
            Barcode = barcode,
            ProductName = lblProductName.Text,
            UnitName = unit.UnitName ?? string.Empty,
            ProductUnitId = unit.Id,
            ConversionFactor = unit.ConversionFactor > 0m ? unit.ConversionFactor : 1m,
            Quantity = quantity,
            UnitPrice = price,
            DiscountAmount = discount,
            ExpiryDate = ResolveEntryExpiryDate(productId, editingLine)
        };

        // ── دمج الكمية: نفس (الصنف + الوحدة) ⇒ لا سطر ثانٍ ──
        if (editingLine is null)
        {
            var existing = lines.FirstOrDefault(
                l => l.ProductId == candidate.ProductId && l.ProductUnitId == candidate.ProductUnitId);
            if (existing is not null)
            {
                existing.Quantity += candidate.Quantity;
                if (candidate.DiscountAmount > 0m) existing.DiscountAmount = candidate.DiscountAmount;
                // «غير معروفة» (R5c): لا يُمحى تاريخ سطر قائم لصنف فشلت قراءته.
                if (!IsTrackExpiryUnknown(productId)) existing.ExpiryDate = candidate.ExpiryDate;

                NotifyEntryCommitted(existing);
                return;
            }
        }

        InvoiceLineItem committedLine;

        if (editingLine is not null)
        {
            editingLine.ProductId = candidate.ProductId;
            editingLine.ProductCode = candidate.ProductCode;
            editingLine.Barcode = candidate.Barcode;
            editingLine.ProductName = candidate.ProductName;
            editingLine.UnitName = candidate.UnitName;
            editingLine.ProductUnitId = candidate.ProductUnitId;
            editingLine.ConversionFactor = candidate.ConversionFactor;
            editingLine.Quantity = candidate.Quantity;
            editingLine.UnitPrice = candidate.UnitPrice;
            editingLine.DiscountAmount = candidate.DiscountAmount;
            editingLine.ExpiryDate = candidate.ExpiryDate;
            committedLine = editingLine;
        }
        else
        {
            lines.Add(candidate);
            committedLine = candidate;
        }

        NotifyEntryCommitted(committedLine);
    }

    /// <summary>
    /// يحلّ باركوداً مكتوباً في اللوحة **وقت الحفظ** (لم يمرّ على <c>Enter</c>) ويطبّق وحدة صنفه على اللوحة.
    /// <c>false</c> = الباركود غير مسجّل ⇒ لا يُغيَّر شيء ويبقى التركيز في حقل الباركود.
    /// </summary>
    private async Task<bool> ResolveTypedBarcodeEntryAsync(string typedBarcode)
    {
        var resolution = await ResolveBarcodeAsync(typedBarcode);
        if (resolution is null)
        {
            clsDialogs.Warning("الباركود المكتوب غير مسجّل — امسح الباركود ثم اضغط Enter لتأكيد الصنف.");
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return false;
        }

        var units = await LoadUnitsForEntryAsync(resolution.ProductId);
        if (txtBarcode.IsDisposed) return false;

        // لا مسار سريع هنا: تعبئة لتأكيد هوية السطر قبل تثبيته نفسه، والكمية تبقى كما كتبها المستخدم.
        FillEntryPanel(
            resolution.ProductId,
            resolution.ProductName,
            units,
            PickUnit(units, null, resolution.ProductUnitId),
            typedBarcode);

        return true;
    }

    /// <summary>
    /// نهاية أي حفظ ناجح: مزامنة التكلفة ⇒ تفريغ اللوحة ⇒ إعادة المجاميع ⇒ باركود ⇒ تحديث الأزرار.
    /// </summary>
    private void NotifyEntryCommitted(InvoiceLineItem line)
    {
        // مزامنة التكلفة: كل سطر يُثبَّت (إضافة · دمج · +1 · تعديل) يأخذ UnitCost = UnitPrice.
        line.UnitCost = line.UnitPrice;
        _ClearLinesError();   // G5-16: تغيّرت السطور ⇒ علامة الرفض القديمة على الشبكة لم تعد صحيحة
        ResetEntryPanel();
        CalculateTotals();
        FocusEntryBarcode();
        UpdateLineActions();
    }

    private async Task PickAndApplyEntryAsync()
    {
        var picked = await PickProductAsync();
        if (picked is null) return;

        await ApplyResolvedProductEntryAsync(picked.Product.Id, picked.Product.Name, picked.Unit, null, null);
    }

    /// <summary>
    /// البيت الواحد <see cref="ProductEntryHelper"/>: باركود مسجّل ⇒ الصنف ووحدة المسح (<c>ProductUnits.Barcode</c> — <c>TASK-031</c>).
    /// يمرّ على نفس <see cref="ApplyResolvedProductEntryAsync"/> الذي يمرّ عليه المنتقي (مسار إدخال واحد)،
    /// وإبقاء/تفريغ حقل الباركود مسؤولية تلك الدالة وحدها (<c>RULE-N172</c> — لا تفريغ مزدوج).
    /// </summary>
    private async Task OnBarcodeProductFoundAsync(ProductDto product, ProductUnitDto? scannedUnit)
    {
        // RULE-N217 — «هل الصنف ينتهي؟» من نفس نداء الصنف الذي جلبه الـHelper (بلا نداء إضافي).
        _trackExpiryByProduct[product.Id] = product.TrackExpiry;
        _unknownTrackExpiry.Remove(product.Id);   // صارت القيمة معروفة — تزول حالة «غير معروفة»

        await ApplyResolvedProductEntryAsync(
            product.Id,
            product.Name,
            scannedUnit,
            scannedUnit?.Id,
            txtBarcode.Text.Trim());
    }

    /// <summary>
    /// طريق الإدخال الواحد بعد حلّ الصنف (باركود أو منتقي): تُحمَّل الوحدات **مرة واحدة**،
    /// ثم إما <b>المسار السريع</b> (+1 لسطر بنفس الصنف والوحدة) أو تعبئة اللوحة للمسار الكامل.
    /// </summary>
    private async Task ApplyResolvedProductEntryAsync(
        int productId,
        string productName,
        ProductUnitDto? preferredUnit,
        int? preferredUnitId,
        string? typedBarcode)
    {
        var units = await LoadUnitsForEntryAsync(productId);
        if (txtBarcode.IsDisposed) return;

        var unitToSelect = PickUnit(units, preferredUnit, preferredUnitId);

        // المسار السريع: إدخال الصنف نفسه مرة أخرى ⇒ الكمية +1 بلا لمس اللوحة.
        if (!_entryEditingLineKey.HasValue && unitToSelect is not null && TryIncrementExistingEntry(productId, unitToSelect))
        {
            txtBarcode.Clear();
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return;
        }

        FillEntryPanel(productId, productName, units, unitToSelect, typedBarcode);

        txtQuantity.Text = "1";
        txtQuantity.Focus();
        txtQuantity.SelectAll();
    }

    /// <summary>المسار السريع: سطر قائم بنفس (الصنف + الوحدة) ⇒ كميته +1 بالضبط.</summary>
    private bool TryIncrementExistingEntry(int productId, ProductUnitDto unit)
    {
        var existing = _lines.FirstOrDefault(l => l.ProductId == productId && l.ProductUnitId == unit.Id);
        if (existing is null) return false;

        existing.Quantity += 1m;
        existing.UnitCost = existing.UnitPrice;

        CalculateTotals();
        UpdateLineActions();
        return true;
    }

    /// <summary>
    /// وحدة الصنف المختارة: وحدة المنتقي إن أُرسلت، ثم الوحدة التي تملك الباركود المسموح،
    /// ثم الوحدة الأساسية، ثم الأولى — حكم واحد يستهلكه المساران (السريع والكامل) وتحميل التعديل.
    /// </summary>
    private static ProductUnitDto? PickUnit(
        IReadOnlyList<ProductUnitDto> units,
        ProductUnitDto? preferredUnit,
        int? preferredUnitId = null)
        => (preferredUnit is not null ? units.FirstOrDefault(u => u.Id == preferredUnit.Id) : null)
           ?? (preferredUnitId is not null ? units.FirstOrDefault(u => u.Id == preferredUnitId.Value) : null)
           ?? units.FirstOrDefault(u => u.IsBaseUnit)
           ?? units.FirstOrDefault();

    /// <summary>تحميل وحدات الصنف مع مؤشر انتظار — نقطة واحدة، فلا وحدة تُطلب مرتين في إدخال واحد.</summary>
    private async Task<IReadOnlyList<ProductUnitDto>> LoadUnitsForEntryAsync(int productId)
    {
        IReadOnlyList<ProductUnitDto> units = Array.Empty<ProductUnitDto>();

        Cursor = Cursors.WaitCursor;
        try
        {
            var result = await _productApi.GetProductUnitsAsync(productId);
            units = result.Value ?? Array.Empty<ProductUnitDto>();
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }

        return units;
    }

    /// <summary>
    /// تعبئة اللوحة بهوية السطر: الاسم والسعر من <b>الوحدة المختارة</b>، و<c>txtItemCode</c> و<c>txtBarcode</c>
    /// يحملان باركود تلك الوحدة (<c>ProductUnits.Barcode</c> — <c>TASK-031</c>). الكمية لا تُمسّ هنا.
    /// </summary>
    private void FillEntryPanel(
        int productId,
        string productName,
        IReadOnlyList<ProductUnitDto> units,
        ProductUnitDto? unitToSelect,
        string? scannedBarcode)
    {
        FillUnitCombo(units, unitToSelect);

        _entryProductId = productId;
        lblProductName.Text = productName;

        // سياسة الصلاحية من الصنف المُثبَّت الآن — نقطة واحدة لكل مسارات الحلّ (باركود · منتقي) — RULE-N217.
        _entryTracksExpiry = EntryTracksExpiryFor(productId);
        ApplyExpiryVisibility();

        string unitBarcode = UnitBarcode(unitToSelect);
        txtItemCode.Text = unitBarcode.Length > 0 ? unitBarcode : productName;

        string barcodeText = scannedBarcode?.Trim() ?? string.Empty;
        txtBarcode.Text = barcodeText.Length > 0 ? barcodeText : unitBarcode;

        FillPriceChoices(unitToSelect);   // سعر التكلفة للوحدة المختارة (قيمة واحدة) — أو قائمة فارغة بلا وحدة
    }

    /// <summary>
    /// يملأ كومبو السعر (قابل للكتابة) بقيمة سعر وحدة الشراء المختارة (سعر التكلفة) عبر
    /// <see cref="PriceOptionHelper"/> — لا تنسيق سعر محلياً. و<c>savedPrice</c> لتحميل سطر محفوظ.
    /// </summary>
    private void FillPriceChoices(ProductUnitDto? unit, decimal? savedPrice = null)
    {
        IReadOnlyList<decimal> values = unit is not null
            ? new[] { unit.CostPrice }
            : Array.Empty<decimal>();

        _entryIsFillingPriceChoices = true;
        cmbPrice.BeginUpdate();
        try
        {
            cmbPrice.Items.Clear();

            foreach (decimal value in values)
                cmbPrice.Items.Add(PriceOptionHelper.FormatPrice(value));

            if (savedPrice is decimal saved)
            {
                string savedText = PriceOptionHelper.FormatPrice(saved);
                int matchIndex = -1;
                for (int i = 0; i < cmbPrice.Items.Count; i++)
                {
                    if (string.Equals(cmbPrice.Items[i]?.ToString(), savedText, StringComparison.Ordinal))
                    {
                        matchIndex = i;
                        break;
                    }
                }
                cmbPrice.SelectedIndex = matchIndex;
                cmbPrice.Text = savedText;           // لا يُغيَّر سعر السطر المحفوظ
                return;
            }

            if (values.Count == 0)
            {
                cmbPrice.SelectedIndex = -1;
                cmbPrice.Text = string.Empty;
                return;
            }

            cmbPrice.SelectedIndex = 0;
            cmbPrice.Text = PriceOptionHelper.FormatPrice(values[0]);
        }
        finally
        {
            cmbPrice.EndUpdate();
            _entryIsFillingPriceChoices = false;
        }
    }

    /// <summary>
    /// باركود الوحدة — <b>مصدر هوية السطر الوحيد</b> (<c>ProductUnits.Barcode</c> — <c>TASK-031</c>).
    /// </summary>
    private static string UnitBarcode(ProductUnitDto? unit) => unit?.Barcode?.Trim() ?? string.Empty;

    /// <summary>ملء قائمة الوحدات واختيار وحدة (بلا لمس السعر المعروض — يُعاد ضبطه بعد الاستدعاء).</summary>
    private void FillUnitCombo(IReadOnlyList<ProductUnitDto> units, ProductUnitDto? selected)
    {
        _entrySuppressUnitPrice = true;
        try
        {
            cmbUnit.DisplayMember = nameof(ProductUnitDto.UnitName);
            cmbUnit.ValueMember = nameof(ProductUnitDto.Id);
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.DataSource = new List<ProductUnitDto>(units);
            if (selected is not null) cmbUnit.SelectedValue = selected.Id;
        }
        finally
        {
            _entrySuppressUnitPrice = false;
        }
    }

    /// <summary>تحميل وحدات سطر محمَّل للتعديل — بلا حجب الواجهة وبلا مسّ السعر/الكمية.</summary>
    private async Task LoadUnitsForEditAsync(InvoiceLineItem line)
    {
        try
        {
            var result = await _productApi.GetProductUnitsAsync(line.ProductId);
            if (cmbUnit.IsDisposed) return;
            if (_entryEditingLineKey != line.LineKey) return;   // أُلغي التعديل أو تغيّر السطر أثناء التحميل

            var units = result.Value ?? Array.Empty<ProductUnitDto>();
            FillUnitCombo(units, PickUnit(units, null, line.ProductUnitId));

            // قائمة السعر تُملأ لوحدة السطر المختارة — والنص يبقى سعر السطر المحفوظ (لا سعر التكلفة).
            FillPriceChoices(cmbUnit.SelectedItem as ProductUnitDto, savedPrice: line.UnitPrice);
        }
        catch (Exception)
        {
            // حدّ الخطأ لمسار بلا منتظِر: لا يُسقط الشاشة ولا يكشف تفاصيل الاستثناء.
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    // ── لوحة المفاتيح (لوحة الإدخال) ─────────────────────────────────────────

    /// <summary>
    /// <c>RULE-N193</c> — <c>Enter</c> يجب أن يُعلَن مفتاح إدخال على كل حقل، وإلا ابتلعه
    /// <c>AcceptButton</c> في <c>ProcessDialogKey</c> قبل وصوله إلى <c>KeyDown</c>.
    /// </summary>
    private void Entry_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None) return;

        // القائمة المنسدلة المفتوحة تملك Enter (تُثبّت العنصر وتُغلق القائمة)
        if (ReferenceEquals(sender, cmbUnit) && cmbUnit.DroppedDown) return;
        if (ReferenceEquals(sender, cmbPrice) && cmbPrice.DroppedDown) return;

        // تقويم الانتهاء: يُعلَن المفتاح فقط والحقل هو المركَّز — النافذة المنبثقة للتقويم
        // نافذة مستقلة تملك Enter بنفسها (لا يوجد علم «منسدل» على DateTimePicker).
        if (ReferenceEquals(sender, dtpExpiry) && !dtpExpiry.Focused) return;

        e.IsInputKey = true;
    }

    /// <summary>
    /// <c>F4</c> = منتقي الأصناف من حقل الباركود — الاختصار الوحيد الباقي هنا: <c>Enter</c> وحلّ الباركود
    /// (ومنه «غير مسجّل ⇒ منتقي الأصناف») يملكهما البيت الواحد <see cref="ProductEntryHelper"/>
    /// (<c>RULE-N42</c> · <c>RULE-N169</c>…<c>N172</c>)، و<c>Esc</c> يملكه اختصار الشاشة العام
    /// <see cref="_GlobalEscape"/> (يعمل بـ<c>KeyPreview</c> فيسبق <c>KeyDown</c> الحقل).
    /// </summary>
    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.F4) return;
        if (cmbUnit.DroppedDown) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        try
        {
            await PickAndApplyEntryAsync();
        }
        catch (Exception)
        {
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// سلسلة <c>Enter</c>: وحدة ⇒ كمية ⇒ سعر ⇒ خصم ⇒ (الانتهاء إن ظهر) ⇒ إضافة السطر.
    /// و<c>Esc</c> يُلغي.
    /// </summary>
    private async void Entry_KeyDown(object? sender, KeyEventArgs e)
    {
        if (cmbUnit.DroppedDown) return;
        if (ReferenceEquals(sender, cmbPrice) && cmbPrice.DroppedDown) return;
        // تقويم الانتهاء: لا يُعالَج Enter إلا والحقل هو المركَّز (المنبثقة تملك Enter بنفسها)
        if (ReferenceEquals(sender, dtpExpiry) && !dtpExpiry.Focused) return;

        try
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CancelEntryEdit();
                return;
            }

            // Up/Down على كومبو السعر (والقائمة مغلقة): تبديل العنصر إن وُجد أكثر من عنصر
            if (ReferenceEquals(sender, cmbPrice) && e.Modifiers == Keys.None && e.KeyCode is (Keys.Up or Keys.Down))
            {
                if (_entryIsFillingPriceChoices || cmbPrice.Items.Count <= 1) return;

                int index = cmbPrice.SelectedIndex;
                if (e.KeyCode == Keys.Down)
                    index = index < 0 || index >= cmbPrice.Items.Count - 1 ? 0 : index + 1;
                else
                    index = index <= 0 ? cmbPrice.Items.Count - 1 : index - 1;

                cmbPrice.SelectedIndex = index;      // يحدّث Text ⇒ TextChanged يعيد حساب إجمالي السطر
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }

            if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None) return;

            e.Handled = true;
            e.SuppressKeyPress = true;

            if (ReferenceEquals(sender, cmbUnit))
            {
                if (!EnsureUnitSelected()) return;
                FocusAndSelect(txtQuantity);
                return;
            }

            if (ReferenceEquals(sender, txtQuantity))
            {
                if (!EnsureQuantity()) return;
                FocusAndSelectPrice();
                return;
            }

            if (ReferenceEquals(sender, cmbPrice))
            {
                if (!EnsurePrice()) return;
                FocusAndSelect(txtDiscount);
                return;
            }

            if (ReferenceEquals(sender, txtDiscount))
            {
                if (!EnsureDiscount()) return;

                if (dtpExpiry.Enabled)
                {
                    dtpExpiry.Focus();
                    return;
                }

                await AddOrUpdateEntryLineAsync();
                return;
            }

            if (ReferenceEquals(sender, dtpExpiry))
            {
                await AddOrUpdateEntryLineAsync();
            }
        }
        catch (Exception)
        {
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    // ── التحقق (حكم واحد لكل حقل — يُستهلك من السلسلة ومن الحفظ معاً) ─────────

    private bool EnsureUnitSelected()
    {
        if (cmbUnit.SelectedItem is ProductUnitDto) return true;

        clsDialogs.Warning("اختر وحدة الصنف.");
        cmbUnit.Focus();
        return false;
    }

    /// <summary>
    /// <c>RULE-N217</c>: تاريخ الانتهاء يُفعَّل تلقائياً **فقط** للصنف المسجَّل «ينتهي؟ = نعم» —
    /// والحكم يُقرأ من الصنف الحالي هنا (لا من تعبئة سابقة) فلا يمرّ صنف إنتهاؤه مطلوب.
    /// </summary>
    private bool EnsureExpiry()
    {
        // الصنف الحالي: المعبَّأ، وإلا صنف السطر المحمَّل للتعديل (اللوحة تُصفّر _entryProductId في BeginEditEntryLine).
        int currentProductId = _entryProductId > 0
            ? _entryProductId
            : (_entryEditingLineKey is { } key
                ? _lines.FirstOrDefault(l => l.LineKey == key)?.ProductId ?? 0
                : 0);
        _entryTracksExpiry = EntryTracksExpiryFor(currentProductId);
        ApplyExpiryVisibility();

        // تاريخ الانتهاء يُفعَّل تلقائياً للصنف «ينتهي؟ = نعم» وقيمته الافتراضية اليوم — فلا سؤال للمستخدم.
        return true;
    }

    private bool EnsureQuantity()
    {
        if (clsValidation.TryParseDecimal(txtQuantity.Text, out decimal quantity) && quantity > 0m) return true;

        clsDialogs.Warning("الكمية يجب أن تكون أكبر من صفر.");
        txtQuantity.Focus();
        txtQuantity.SelectAll();
        return false;
    }

    private bool EnsurePrice()
    {
        if (clsValidation.TryParseDecimal(cmbPrice.Text, out decimal price) && price >= 0m) return true;

        clsDialogs.Warning("السعر لا يمكن أن يكون سالباً.");
        FocusAndSelectPrice();
        return false;
    }

    private bool EnsureDiscount()
    {
        if (clsValidation.TryParseDecimal(txtDiscount.Text, out decimal discount) && discount >= 0m) return true;

        clsDialogs.Warning("الخصم لا يمكن أن يكون سالباً.");
        txtDiscount.Focus();
        txtDiscount.SelectAll();
        return false;
    }

    private static void FocusAndSelect(TextBox control)
    {
        control.Focus();
        control.SelectAll();
    }

    /// <summary>
    /// تحديد نص حقل السعر كاملاً (ComboBox قابل للكتابة — لا <c>SelectAll</c> على نمط <c>TextBox</c>)
    /// — نفس نمط الشاشة المرجعية <c>frmAddUpdateSalesInvoice</c>.
    /// </summary>
    private void FocusAndSelectPrice()
    {
        if (!cmbPrice.IsHandleCreated) return;
        cmbPrice.Focus();
        cmbPrice.SelectionStart = 0;
        cmbPrice.SelectionLength = cmbPrice.Text.Length;
    }

    // ── المعاينة الحيّة للوحة الإدخال ────────────────────────────────────────

    private void cmbUnit_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_entrySuppressUnitPrice) return;
        if (cmbUnit.SelectedItem is not ProductUnitDto unit) return;

        // هوية السطر = باركود وحدته (TASK-031): يُزامن الحقل المرئي مع الوحدة المختارة — وإلا التُقط
        // باركود وحدة أخرى عند الحفظ كأنه «باركود مكتوب لم يُحلّ» فأُعيدت الوحدة صامتة.
        txtBarcode.Text = UnitBarcode(unit);

        // قائمة السعر تُعاد لقيمة الوحدة الجديدة (سعر التكلفة للشراء) — لا سعر قديم من وحدة سابقة.
        FillPriceChoices(unit);
    }

    /// <summary>معاينة إجمالي السطر: (كمية × سعر) − خصم، وما لا يُقرأ يُحسب صفراً.</summary>
    private void Entry_Amount_TextChanged(object? sender, EventArgs e)
    {
        _ = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal quantity);
        _ = clsValidation.TryParseDecimal(cmbPrice.Text, out decimal price);
        _ = clsValidation.TryParseDecimal(txtDiscount.Text, out decimal discount);

        lblLineTotal.Text = clsFormat.Money((quantity * price) - discount);
    }

    // ── أحداث الحقول (كما كانت مربوطة في المصمّم) ────────────────────────────

    private void numInvoiceDiscount_ValueChanged(object? sender, EventArgs e) => CalculateTotals();
    private void txtPaid_TextChanged(object? sender, EventArgs e)
    {
        CalculateTotals();
        _ConvertCreditOnPaidEdit();
    }

    /// <summary>
    /// إجمالي المستند الصافي — المصدر الواحد للمجاميع والبيان التلقائي (<c>TASK-087</c>):
    /// مرتجع الشراء = مجموع السطور وحدها (بلا خصم ترويسة — D-3) · فاتورة الشراء = السطور − خصم الترويسة.
    /// </summary>
    private decimal _AutoNoteTotal()
    {
        decimal subTotal = _lines.Sum(x => x.LineTotal);
        return _documentMode == PurchaseDocumentMode.PurchaseReturn
            ? subTotal
            : subTotal - numInvoiceDiscount.Value;
    }

    private void CalculateTotals()
    {
        if (_isUpdating) return;
        decimal subTotal = _lines.Sum(x => x.LineTotal);
        int itemCount = _lines.Count(l => l.ProductId > 0);
        decimal totalQuantity = _lines.Where(l => l.ProductId > 0).Sum(l => l.Quantity);

        // TASK-087 — صافي الإجمالي من المصدر الواحد: يُعرض في الشريط ويُستهلك في البيان التلقائي.
        // قرار المالك: MVP V1 بلا ضريبة على مستندات الشراء — الإجمالي = الفرعي - خصم الفاتورة (والمرتجع بلا خصم).
        decimal totalAmount = _AutoNoteTotal();

        // وضع المرتجع: العقد لا يحمل خصم ترويسة ولا مدفوعاً (D-3) — فالمجاميع تُقرأ من السطور
        // وحدها، والحقول المخفية لا تُلمس ولا تدخل الحساب (RULE-N167).
        if (_documentMode == PurchaseDocumentMode.PurchaseReturn)
        {
            lblSubTotalVal.Text = clsFormat.Money(subTotal);
            lblTotalVal.Text = clsFormat.Money(totalAmount);
            // شريط الملخّص: المرتجع بلا خصم ترويسة وبلا مدفوع (D-3) ⇒ المدفوع صفر والمتبقي = الإجمالي.
            lblQuickInfo.Text = $"عدد الأصناف: {clsFormat.Number(itemCount)} | إجمالي الكمية: {clsFormat.Quantity(totalQuantity)} | الإجمالي: {clsFormat.Money(totalAmount)} | المدفوع: {clsFormat.Money(0m)} | المتبقي: {clsFormat.Money(totalAmount)}";
            _RefreshAutoNotes();   // TASK-087 — تغيّر الإجمالي/عدد الأصناف ⇒ إعادة توليد البيان التلقائي (ما دام تلقائياً)
            return;
        }

        decimal paidAmount = txtPaid.DecimalValue;
        decimal dueAmount = totalAmount - paidAmount;

        lblSubTotalVal.Text = clsFormat.Money(subTotal);
        lblTotalVal.Text = clsFormat.Money(totalAmount);
        lblDueVal.Text = clsFormat.Money(dueAmount);
        lblDueVal.ForeColor = dueAmount > 0 ? GreenThemeHelper.StatusNegative : GreenThemeHelper.StatusPositive;
        lblQuickInfo.Text = $"عدد الأصناف: {clsFormat.Number(itemCount)} | إجمالي الكمية: {clsFormat.Quantity(totalQuantity)} | الإجمالي: {clsFormat.Money(totalAmount)} | المدفوع: {clsFormat.Money(paidAmount)} | المتبقي: {clsFormat.Money(dueAmount)}";
        _RefreshAutoNotes();   // TASK-087 — تغيّر الإجمالي/عدد الأصناف ⇒ إعادة توليد البيان التلقائي (ما دام تلقائياً)
    }

    // ── أنواع الدفع الثلاثة (TASK-069) — نقدي · آجل · مختلط ──────────────────────────────
    // القرار والتحقق والنصوص كلها في البيت الواحد PaymentEntryHelper (RULE-N169…N172):
    // الشاشة تعلن الحالة وتستهلك الـHelper ولا تكرّر أي قاعدة مالية.

    /// <summary>النوع المختار حالياً من أزرار الراديو — يُقرأ من الحالة الظاهرة لا من حقل مخزّن.</summary>
    private PaymentType _SelectedPaymentType => rbtnPaymentTypeMixed.Checked
        ? PaymentType.Mixed
        : rbtnPaymentTypeCredit.Checked
            ? PaymentType.Credit
            : PaymentType.Cash;

    /// <summary>إجمالي الفاتورة الصافي بنفس حساب التحقق: مجموع السطور (أصناف حقيقية) − خصم الترويسة.</summary>
    private decimal _CurrentNetTotal()
    {
        decimal subTotal = _lines.Where(l => l.ProductId > 0).Sum(l => l.LineTotal);
        return Math.Round(subTotal - numInvoiceDiscount.Value, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>يبدّل أزرار نوع الدفع برمجياً تحت حارس (BindInvoice · ResetForm · التحويل التلقائي) بلا إعادة دخول.</summary>
    private void _SetPaymentTypeRadio(PaymentType type)
    {
        bool previous = _suppressPaymentTypeEvents;
        _suppressPaymentTypeEvents = true;
        try
        {
            rbtnPaymentTypeCash.Checked = type == PaymentType.Cash;
            rbtnPaymentTypeCredit.Checked = type == PaymentType.Credit;
            rbtnPaymentTypeMixed.Checked = type == PaymentType.Mixed;
            _lastPaymentType = type;
        }
        finally
        {
            _suppressPaymentTypeEvents = previous;
        }
    }

    /// <summary>تفريغ txtPaid برمجياً (آجل/اختيار مختلط غير صالح) تحت حارس بلا تحويل تلقائي ولا إعادة دخول.</summary>
    private void _SetPaidToZeroGuarded()
    {
        if (txtPaid.Text == "0") return;

        bool previous = _suppressPaymentTypeEvents;
        _suppressPaymentTypeEvents = true;
        try
        {
            txtPaid.Text = "0";
        }
        finally
        {
            _suppressPaymentTypeEvents = previous;
        }
    }

    /// <summary>
    /// اختيار المستخدم لنوع الدفع يدوياً: نقدي ⇒ بلا تغيير للمبلغ · آجل ⇒ تصفير المدفوع ·
    /// مختلط ⇒ تصفير المدفوع والتركيز على الحقل إن كان المبلغ ≤0 أو ≥ الإجمالي.
    /// </summary>
    private void PaymentType_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressPaymentTypeEvents || _isUpdating || _isApplyingMode) return;
        if (_documentMode != PurchaseDocumentMode.Purchase) return;   // الحقول مخفية في وضع المرتجع
        if (sender is not RadioButton { Checked: true } radio) return;

        PaymentType type = radio == rbtnPaymentTypeCredit
            ? PaymentType.Credit
            : radio == rbtnPaymentTypeMixed
                ? PaymentType.Mixed
                : PaymentType.Cash;

        _lastPaymentType = type;
        _autoConvertedCreditToMixed = false;
        errorProvider.SetError(txtPaid, "");

        // درس L-31 (نمط شاشة البيع): عند التحويل إلى «آجل/مختلط» يُفرَّغ المورد النقدي الافتراضي
        // كي يعمل حارس RequiredField(txtSelectedSupplier) بدل أن يبقى المعرّف الافتراضي في الطلب —
        // ولا يُمسّ مورد حقيقي مختار (الشرط يقصر على الافتراضي بالمعرّف أو بالاسم المحفوظ).
        bool currentIsDefaultCashSupplier = _selectedSupplierId > 0
            && ((_defaultCashSupplierId > 0 && _selectedSupplierId == _defaultCashSupplierId)
                || string.Equals(_selectedSupplierName.Trim(), _defaultCashSupplierName.Trim(), StringComparison.Ordinal));
        if (PaymentEntryHelper.RequiresParty(type) && currentIsDefaultCashSupplier)
            _SetSelectedSupplier(0, null);

        // شراء نقدي بلا مورد مختار ⇒ المورد النقدي الافتراضي بمعرّفه الحقيقي (RULE-N169…N172)
        if (type == PaymentType.Cash)
            _ApplyDefaultCashSupplierIfNone();

        if (type == PaymentType.Credit)
        {
            _SetPaidToZeroGuarded();
            return;
        }

        if (type == PaymentType.Mixed)
        {
            decimal paid = txtPaid.DecimalValue;
            if (paid <= 0m || paid >= _CurrentNetTotal())
            {
                _SetPaidToZeroGuarded();
                txtPaid.Focus();
            }
        }
    }

    /// <summary>
    /// تحرير المبلغ المدفوع: «آجل» + مبلغ جزئي ⇒ «مختلط» (يُعلَّم أنه نتج تلقائياً) · «آجل» + كامل
    /// المبلغ ⇒ «نقدي» · و«مختلط» الناتج تلقائياً + إكمال المبلغ ⇒ «نقدي». القرار والنص من البيت
    /// الواحد PaymentEntryHelper، ولا تحويل بلا إجمالي صالح ولا من مختلط اختاره المستخدم يدوياً.
    /// </summary>
    private void _ConvertCreditOnPaidEdit()
    {
        if (_isUpdating || _isApplyingMode || _suppressPaymentTypeEvents) return;
        if (_documentMode != PurchaseDocumentMode.Purchase) return;

        PaymentType current = _SelectedPaymentType;
        decimal total = _CurrentNetTotal();
        if (total <= 0m) return;

        decimal paid = txtPaid.DecimalValue;
        PaymentType newType = current;

        if (current == PaymentType.Credit && paid > 0m)
        {
            newType = PaymentEntryHelper.ResolveAfterPaidEdit(PaymentType.Credit, paid, total);
            if (newType != current)
                _autoConvertedCreditToMixed = newType == PaymentType.Mixed;
        }
        else if (current == PaymentType.Mixed && _autoConvertedCreditToMixed && paid >= total)
        {
            newType = PaymentType.Cash;
            _autoConvertedCreditToMixed = false;
        }

        if (newType == current) return;

        _SetPaymentTypeRadio(newType);
        errorProvider.SetError(txtPaid, "");
        clsDialogs.Info(PaymentEntryHelper.ConversionMessage(newType, isPurchase: true), "تحويل نوع الدفع");

        // GX — التحويل التلقائي «آجل/مختلط → نقدي» مكتوم عن PaymentType_CheckedChanged فلا يُعاد إسناد الافتراضي هنا؟
        if (newType == PaymentType.Cash)
            _ApplyDefaultCashSupplierIfNone();
    }

    private void UpdateUIState()
    {
        bool isReturn = _documentMode == PurchaseDocumentMode.PurchaseReturn;
        bool canEdit = IsEditable;

        // محاكاة وضع العرض (RULE-N149): بلا مستند مُبتدأ تبقى الحقول ولوحة الإدخال والأزرار ظاهرة معطّلة
        // حتى «🆕 جديد»، والمستند المحفوظ مُبتدأ فلا يخسر قابليته للتحرير (مسودة) أو قفله (مرحّل/ملغى).
        bool fieldsEnabled = canEdit && _documentStarted;

        gbInvoiceInfo.Enabled = fieldsEnabled;
        // رأس الفاتورة وإجمالياتها يتبعان حالة التحرير: معطّلان على مستند مرحّل/ملغى أو قبل بدء المستند.
        gbTotals.Enabled = fieldsEnabled;

        // D-08 — رقم المستند قابل للتعديل في «جديد» فقط؛ المحفوظ (فاتورة أو مرتجع) للقراءة فقط.
        bool isNewDocument = isReturn ? _returnDoc is null : _invoice is null;
        DocumentNumberHelper.SetEditable(txtInvoiceNo, fieldsEnabled && isNewDocument);

        // Minor #6 — تسمية حقل الرقم تتبع وضع المستند (فاتورة شراء / مرتجع شراء).
        lblInvoiceNoLabel.Text = isReturn ? "رقم المرتجع:" : "رقم الفاتورة:";

        // لوحة «إضافة صنف» هي مسار الإدخال الوحيد: تعطيلها يقفل الإدخال كله على مستند مرحّل/ملغى
        // أو مرتجع محفوظ أو قبل بدء المستند، وResetEntryPanel يُلغي أي سطر نصف مُدخل فلا يبقى سطر لا يمكن حفظه.
        gbEntry.Enabled = fieldsEnabled;
        if (!fieldsEnabled)
        {
            ResetEntryPanel();
            // RULE-N183 — الانتقال إلى وضع العرض يزيل علامات «مطلوب» عن الحقول المعطّلة.
            RequiredFieldHelper.Clear(this);
        }

        UpdateLineActions();

        if (isReturn)
        {
            // المرتجع: «حفظ» للجديد فقط، و«ترحيل» للجديد وللمسودة المحفوظة، و«إلغاء» للمرحّل فقط،
            // و«اختيار فاتورة» للجديد فقط (يملأ الرأس والسطور فلا معنى له على مستند محفوظ).
            bool hasReturn = _returnDoc is not null;
            bool returnIsDraft = hasReturn && _returnDoc!.Status == (byte)InvoiceStatus.Draft;

            btnSaveDraft.Visible = canEdit;
            btnSaveDraft.Enabled = fieldsEnabled;
            bool canPost = !hasReturn || returnIsDraft;
            btnPost.Visible = canPost;
            btnPost.Enabled = canPost && (_documentStarted || hasReturn);
            // A-8: نصّ الزر يتبع وضع المستند (مرتجع شراء) فلا يظهر «إلغاء الفاتورة» لإلغاء مرتجع.
            btnCancelInvoice.Text = "🚫 إلغاء المرتجع";
            btnCancelInvoice.Visible = btnCancelInvoice.Enabled =
                hasReturn && _returnDoc!.Status == (byte)InvoiceStatus.Posted;
            btnPickInvoice.Visible = canEdit;
            btnPickInvoice.Enabled = fieldsEnabled;
        }
        else
        {
            // الإخفاء وحده لا يمنع اختصار F3 — التعطيل إلزامي (RULE-N43/N152)، ويُفعَّل فقط في وضع التحرير
            // وبعد بدء المستند بزر «🆕 جديد» أو بتحميل مسودة محفوظة.
            btnSaveDraft.Visible = canEdit;
            btnSaveDraft.Enabled = fieldsEnabled;
            btnPost.Visible = canEdit;
            btnPost.Enabled = fieldsEnabled;
            // G5 — قاعدة المالك 2026-12-26: الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع شراء (كامل أو جزئي)،
            // والمسودة تُدار بالحفظ/الترحيل؛ فالزر لا يظهر ولا يُفعَّل في وضع الفاتورة إطلاقاً.
            btnCancelInvoice.Text = "🚫 إلغاء الفاتورة";
            btnCancelInvoice.Visible = false;
            btnCancelInvoice.Enabled = false;
            // «اختيار فاتورة» يخصّ المرتجع وحده — مخفي في وضع الفاتورة (D-4).
            btnPickInvoice.Visible = false;
            btnPickInvoice.Enabled = false;
        }

        // RULE-N171/N172: نص الحالة من البيت الواحد DocumentTextHelper (1..3 — RULE-019)؛
        // و«جديد» حين لا يوجد مستند بعد.
        byte? activeStatus = isReturn ? _returnDoc?.Status : _invoice?.Status;

        lblStatus.Text = activeStatus is null
            ? "جديد"
            : DocumentTextHelper.StatusText(activeStatus.Value);

        // ألوان الحالة من ثوابت ThemeHelper (لا أرقام لون داخل الشاشة) — مطابقة لقيمة المصمّم.
        lblStatus.BackColor = activeStatus switch
        {
            1 => ThemeHelper.Neutral,
            2 => ThemeHelper.Success,
            3 => ThemeHelper.Danger,
            _ => ThemeHelper.Primary
        };

        // RULE-N147 — الزر الذي يستقبله Enter يتبع الوضع الحالي (بلا حفظ/ترحيل من شبكة السطور).
        _SyncAcceptButton();
    }

    /// <summary>
    /// حالة أزرار صف أوامر الأصناف (إضافة · تعديل · حذف · إلغاء التعديل) وبندي القائمة — <b>بيت واحد</b>
    /// (<c>RULE-N171</c>/<c>RULE-N172</c>) يستدعيه تغيّر حالة التعديل في لوحة الإدخال
    /// واختيار الشبكة و<see cref="UpdateUIState"/> وبعد الحذف/الحفظ.
    /// </summary>
    private void UpdateLineActions()
    {
        bool editable = IsEditable && !_isSaving;
        bool panelEnabled = gbEntry.Enabled;
        bool hasRow = dgvItems.CurrentRow?.DataBoundItem is InvoiceLineItem;

        btnAddLine.Enabled = editable && panelEnabled;
        btnEditRow.Enabled = editable && panelEnabled && hasRow;
        btnDeleteRow.Enabled = editable && panelEnabled && hasRow;
        btnCancelLine.Enabled = _entryEditingLineKey.HasValue && editable && panelEnabled;

        tsmiEditRow.Enabled = editable && panelEnabled && hasRow;
        tsmiDeleteRow.Enabled = editable && panelEnabled && hasRow;
        tsmiCancelEdit.Enabled = _entryEditingLineKey.HasValue && editable && panelEnabled;
    }

    /// <summary>زر «إضافة»: يفد إلى لوحة الإدخال — نفس مسار <c>Enter</c> الأخير (الحفظ الواحد في اللوحة).</summary>
    private async void btnAddLine_Click(object? sender, EventArgs e)
    {
        try
        {
            await SubmitEntryLineAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في إضافة/تعديل السطر");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>زر «تعديل» وبند القائمة: يحمّل السطر المحدد في لوحة الإدخال — نفس شرط النقر المزدوج.</summary>
    private void btnEditRow_Click(object? sender, EventArgs e)
    {
        if (_isSaving || !gbEntry.Enabled) return;
        if (dgvItems.CurrentRow?.DataBoundItem is not InvoiceLineItem line) return;

        BeginEditEntryLine(line);
    }

    /// <summary>زر «حذف» وبند القائمة: يحذف السطر المحدد ويعيد حساب المجاميع (مستند قابل للتحرير فقط).</summary>
    private void btnDeleteRow_Click(object? sender, EventArgs e)
    {
        if (dgvItems.CurrentRow?.DataBoundItem is not InvoiceLineItem line || !IsEditable || _isSaving)
            return;

        // G5-16 (USER-MESSAGING-POLICY): تأكيد صريح قبل حذف سطر — clsDialogs.Confirm افتراضه «لا».
        string lineRef = string.IsNullOrWhiteSpace(line.ProductName) ? "المحدد" : $"«{line.ProductName}»";
        if (!clsDialogs.Confirm($"هل تريد حذف السطر {lineRef}؟"))
            return;

        _lines.Remove(line);
        _ClearLinesError();   // G5-16: تغيّرت السطور ⇒ علامة الرفض القديمة على الشبكة لم تعد صحيحة
        CalculateTotals();
        UpdateLineActions();
    }

    /// <summary>يمسح علامة رفض سطور الشبكة بعد أي تغيير على الأسطر (إضافة/دمج/تعديل/حذف) — G5-16.</summary>
    private void _ClearLinesError() => errorProvider.SetError(dgvItems, string.Empty);

    /// <summary>زر «إلغاء التعديل» وبند القائمة: يُلغي تحميل السطر في اللوحة ويعيد المؤشر للباركود.</summary>
    private void btnCancelLine_Click(object? sender, EventArgs e) => CancelEntryEdit();

    private async void btnSaveDraft_Click(object? sender, EventArgs e)
    {
        try
        {
            await SaveInvoiceAsync(false);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع في زر حفظ مسودة فاتورة المشتريات");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private async void btnPost_Click(object? sender, EventArgs e)
    {
        try
        {
            await SaveInvoiceAsync(true);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع في زر ترحيل فاتورة المشتريات");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// تحقق الشاشة — قسمان لا يُخلطان:
    /// <para>
    /// (1) <b>الحقول المطلوبة</b> (المورد · المستودع): الحكم والوسم والنقل إلى أول ناقص في البيت الواحد
    /// <see cref="RequiredFieldHelper"/> (RULE-N172 / RULE-N180…N183) — يُوسَم كل ناقص (أيقونة ✗ + الرسالة
    /// + ومضة الرفض) بلا نسخة ثانية من حكم «فارغ» هنا، وبالرسالتين العربيتين نفسيهما المعلنتين في
    /// <c>RequiredFieldHelper.Attach</c> بالمُنشئ. والحقل المعطّل (مستند مرحّل/ملغى) لا يُوسَم (RULE-N154).
    /// </para>
    /// <para>
    /// (2) <b>قواعد الأسطر</b> (RULE-001 / RULE-002): سطر صنف واحد على الأقل · وحدة الصنف · كمية &gt; صفر ·
    /// تكلفة &gt; صفر — <b>تبقى كما هي حرفياً</b> بالرسالة والتلميح نفسهما وبالترتيب نفسه، وتُستهلك في
    /// <b>الوضعين</b> (فاتورة ومرتجع) بلا نسخة ثانية (D-6).
    /// </para>
    /// <para>
    /// (3) <b>قواعد مال الفاتورة وحدها</b> (خصم الترويسة · المدفوع): تُنفَّذ في وضع «فاتورة شراء» فقط،
    /// لأن الحقلين مخفيّان في وضع المرتجع وعقد المرتجع لا يحملهما (D-3).
    /// </para>
    /// </summary>
    private bool _ValidateRangeRules()
    {
        bool isValid = true;

        // (1) الحقول المطلوبة — التقييم والوسم والنقل إلى أول ناقص من البيت الواحد (لا نسخة ثانية هنا).
        if (!RequiredFieldHelper.Validate(this))
        {
            isValid = false;
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
        }

        // (2) قواعد الأسطر — لم تُمسّ (تُنفَّذ في الوضعين).
        // كل سطر ملموس يجب أن يشير إلى صنف وكمية وتكلفة صحيحة — لا سطر يُعرض ويُسقط بصمت من الطلب.
        string? lineError = _FirstLineError();
        if (lineError is not null)
        {
            errorProvider.SetError(dgvItems, lineError);
            clsInputFeedback.ShowRejectTooltip(dgvItems, lineError, toolTip);
            isValid = false;
        }
        else
        {
            errorProvider.SetError(dgvItems, "");
        }

        // (3) قواعد المال الخاصة بفاتورة الشراء وحدها: خصم الترويسة والمدفوع. الحقلان مخفيّان في وضع
        // المرتجع وعقد المرتجع لا يحملهما (D-3) ⇒ لا حكم عليهما هناك — وRequiredFieldHelper و
        // _FirstLineError أعلاه يُنفَّذان في الوضعين بلا تغيير (RULE-N167: الواجهة لا تكذب).
        if (_documentMode == PurchaseDocumentMode.Purchase)
        {
            // الحساب من **نفس** مجموعة الأسطر المرسلة (ProductId > 0) — فالمعروض في الشاشة = المحفوظ.
            decimal subTotal = _lines.Where(l => l.ProductId > 0).Sum(l => l.LineTotal);
            decimal invoiceDiscount = numInvoiceDiscount.Value;
            decimal netTotal = Math.Round(subTotal - invoiceDiscount, 2, MidpointRounding.AwayFromZero);

            if (invoiceDiscount > subTotal)
            {
                const string discountMessage = "خصم الفاتورة أكبر من مجموع الأصناف.";
                errorProvider.SetError(numInvoiceDiscount, discountMessage);
                clsInputFeedback.ShowRejectTooltip(numInvoiceDiscount, discountMessage, toolTip);
                isValid = false;
            }
            else
            {
                errorProvider.SetError(numInvoiceDiscount, "");
            }

            string? paidError = PaymentEntryHelper.ValidatePaymentAmount(
                _SelectedPaymentType, txtPaid.DecimalValue, netTotal, isPurchase: true);
            if (paidError is not null)
            {
                errorProvider.SetError(txtPaid, paidError);
                clsInputFeedback.ShowRejectTooltip(txtPaid, paidError, toolTip);
                txtPaid.Focus();
                isValid = false;
            }
            else
            {
                errorProvider.SetError(txtPaid, "");
            }
        }

        if (!isValid)
        {
            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
        }

        return isValid;
    }

    /// <summary>
    /// أول خطأ في سطور الأصناف أو <c>null</c> — رسالة واحدة محددة لكل حالة
    /// (تكافؤ الرفض: لا صنف مجهول · لا وحدة · لا كمية صفر · لا تكلفة صفر — <c>RULE-N167</c>).
    /// </summary>
    private string? _FirstLineError()
    {
        if (_lines.All(l => l.ProductId <= 0))
            return "يجب إضافة صنف واحد على الأقل للفاتورة";

        for (int i = 0; i < _lines.Count; i++)
        {
            var line = _lines[i];

            // صف الإدخال الجديد الفارغ تماماً لا يمنع الحفظ ولا يُرسل.
            bool touched = line.ProductId > 0
                           || line.Quantity != 0m
                           || line.UnitCost != 0m
                           || line.DiscountAmount != 0m
                           || !string.IsNullOrWhiteSpace(line.ProductCode);
            if (!touched) continue;

            // RULE-N254: لا ترقيم صف مشتق من الترتيب — يُعرَّف السطر بمعرّفه (LineId) أو باسم صنفه/رقمه.
            string lineRef = line.LineId > 0
                ? $"السطر رقم {line.LineId}"
                : !string.IsNullOrWhiteSpace(line.ProductName)
                    ? $"السطر «{line.ProductName}»"
                    : line.ProductId > 0
                        ? $"السطر (رقم الصنف {line.ProductId})"
                        : "السطر بلا صنف محدد";

            if (line.ProductId <= 0)
                return $"{lineRef}: الصنف غير محدد — ابحث عن الصنف بالكود أو احذف السطر.";

            // LEP-1 (مقيس: 4 مواضع في 3 شاشات): كان الحفظ يسقط بصمت إلى الوحدة رقم 1 عند غياب
            // ProductUnitId — أي وحدة صنف آخر. الآن الوحدة تُختار في لوحة الإضافة فعلياً، والمتبقي رفض.
            if (line.ProductUnitId <= 0)
                return $"{lineRef}: لم تُحدَّد وحدة الصنف — أعد اختياره من لوحة الإضافة.";

            if (line.Quantity <= 0m)
                return $"{lineRef}: الكمية يجب أن تكون أكبر من صفر.";

            if (line.UnitCost <= 0m)
                return $"{lineRef}: التكلفة يجب أن تكون أكبر من صفر.";
        }

        return null;
    }

    private async Task SaveInvoiceAsync(bool post)
    {
        // حارس «وضع العرض» (RULE-N149): لا حفظ/ترحيل قبل بدء المستند بزر «🆕 جديد» أو تحميل مستند محفوظ —
        // اختصارات مثل F3 تستدعي الدالة مباشرة رغم تعطيل الزرّين.
        if (!_documentStarted) return;

        // TASK-018 — الشاشة تحمل وضعين: عقد المرتجعات بلا UpdateAsync وله تحققه وطلبه وإشعاراته،
        // فالحفظ يتفرّع من سطر واحد هنا (لا نسخة ثانية من آلة الحالة).
        if (_documentMode == PurchaseDocumentMode.PurchaseReturn)
        {
            await SaveReturnAsync(post);
            return;
        }

        // حارس المسودة: فاتورة غير مسودة (مرحّلة/ملغاة) لا تُحفظ ولا تُرحّل من أي مسار — زر مخفي
        // لا يمنع اختصار F3، وهذا الحارس يقطعه قبل أي تحقق أو طلب للخدمة.
        if (_invoice is not null && _invoice.Status != (byte)InvoiceStatus.Draft)
        {
            clsDialogs.Warning("لا يمكن تعديل أو إعادة حفظ فاتورة غير مسودة.");
            return;
        }

        // الحقول المطلوبة (المورد/المستودع) في البيت الواحد RequiredFieldHelper، والمال/الأسطر في
        // _ValidateRangeRules — لا دالة تحقق ثانية في الشاشة (RULE-N172).
        if (!_ValidateRangeRules()) return;

        // رقم المستند (D-08) — رقم صحيح أكبر من الصفر قبل الإرسال (الرفض النهائي في الخدمة).
        if (!DocumentNumberHelper.TryGetNumber(txtInvoiceNo, out int enteredInvoiceNo, out string invoiceNoError))
        {
            clsDialogs.Warning(invoiceNoError);
            txtInvoiceNo.Focus();
            return;
        }

        if (post && !clsDialogs.Confirm("هل أنت متأكد من ترحيل فاتورة المشتريات؟ سيتم زيادة المخزون.")) return;

        btnSaveDraft.Enabled = btnPost.Enabled = false;
        _isSaving = true;
        Cursor = Cursors.WaitCursor;
        try
        {
            // خصم السطر مبلغٌ ثابت: DiscountType.Amount + DiscountRate = المبلغ نفسه (بلا أي حساب)،
            // فيتساوى المحفوظ مع ما يعرضه اللصق والشبكة. الأسطر بلا خصم تبقى على الافتراضيات (null/null).
            // الوحدة تُرسل من السطر كما اختارها المستخدم في لوحة الإضافة — **لا سقوط صامت إلى الوحدة 1**
            // (LEP-1): غيابها رُفض قبل الوصول إلى هنا في _FirstLineError.
            var items = _lines
                .Where(l => l.ProductId > 0)
                .Select(l => l.DiscountAmount > 0m
                    ? new CreatePurchaseInvoiceLineRequest(
                        l.ProductId, l.ProductUnitId, l.Quantity, l.UnitCost,
                        SalesSystem.DTO.Enums.DiscountType.Amount, l.DiscountAmount, l.ExpiryDate)
                    : new CreatePurchaseInvoiceLineRequest(
                        l.ProductId, l.ProductUnitId, l.Quantity, l.UnitCost,
                        ExpiryDate: l.ExpiryDate))
                .ToList();
            // R-2 — الصندوق ورقم فاتورة المورد يرسلان مع الفاتورة (يُحفظان في الإنشاء والتعديل معاً).
            // Major #2 — إن كان الصندوق المحفوظ للمسودة غير نشط/غير موجود في القائمة المفلترة (IsActive)
            // فلا يُفقد: يُعاد إرسال CashBoxId المحفوظ إن لم يوجد اختيار مطابق للمستخدم.
            int? cashBoxId = cmbCashBox.SelectedValue is int selectedCashBoxId && selectedCashBoxId > 0
                ? selectedCashBoxId
                : (_invoice?.CashBoxId is int savedCashBoxId && savedCashBoxId > 0 ? savedCashBoxId : (int?)null);
            string? supplierInvoiceNo = string.IsNullOrWhiteSpace(txtSupplierInvoiceNo.Text)
                ? null
                : txtSupplierInvoiceNo.Text.Trim();

            var request = new CreatePurchaseInvoiceRequest(
                _SelectedWarehouseId,
                _SelectedSupplierId,
                enteredInvoiceNo,
                dtpDate.Value,
                _SelectedPaymentType,
                numInvoiceDiscount.Value,
                null,
                null,
                0m,
                txtPaid.DecimalValue,
                txtNotes.Text,
                null,
                items,
                cashBoxId,
                supplierInvoiceNo
            )
            {
                // G5-F8 — «مسودة حقيقية دائماً»: زر مسودة (post=false) لا يُرحَّل تلقائياً في الخدمة.
                SaveAsDraft = !post
            };

            // فاتورة جديدة ⇒ إنشاء · فاتورة محفوظة (مسودة) ⇒ تعديل نفس السجل فلا تُنشأ نسخة ثانية.
            int? existingId = _invoice?.Id;
            Result<PurchaseInvoiceDto> result;
            if (existingId.HasValue)
                result = await _purchaseApi.UpdateAsync(existingId.Value, request);
            else
                result = await _purchaseApi.CreateAsync(request);

            if (result.IsSuccess)
            {
                // المعرّف من التحديث أو من الخدمة عند الإنشاء — بلا فكّ مرجعي أعمى لقيمة قد تكون null.
                int invoiceId = existingId ?? result.Value?.Id ?? 0;

                // AutoPost (PurchaseAutoPost) قد يكون رحّل الفاتورة أثناء الإنشاء — نحدّث نسخة المحرر
                // من قيمة الخدمة فلا نكرّر PostAsync على فاتورة مرحّلة (RULE-N167).
                // ومسار المسودة (SaveAsDraft = true ⇒ post = false) لا يُرحَّل تلقائياً في الخدمة أبداً.
                if (result.Value is not null)
                    _invoice = result.Value;

                if (post && invoiceId > 0)
                {
                    bool alreadyPosted = _invoice is not null && _invoice.Status != (byte)InvoiceStatus.Draft;

                    if (alreadyPosted)
                    {
                        clsDialogs.Success(existingId.HasValue
                            ? "تم تعديل وترحيل فاتورة المشتريات بنجاح"
                            : "تم إنشاء وترحيل فاتورة المشتريات بنجاح");
                        foreach (var item in items) _eventBus.Publish(new StockChangedMessage(item.ProductId));
                    }
                    else
                    {
                        var postRes = await _purchaseApi.PostAsync(invoiceId);
                        if (postRes.IsSuccess)
                        {
                            clsDialogs.Success("تم الترحيل بنجاح");
                            foreach (var item in items) _eventBus.Publish(new StockChangedMessage(item.ProductId));

                            var fresh = await _purchaseApi.GetByIdAsync(invoiceId);
                            if (fresh.IsSuccess && fresh.Value is not null) _invoice = fresh.Value;
                        }
                        else
                        {
                            // فشل الترحيل بعد نجاح الحفظ: نُبقي الشاشة مفتوحة على المستند المحفوظ (المعرّف محفوظ) لإعادة المحاولة.
                            clsDialogs.Error("تم الحفظ ولكن فشل الترحيل: " + (postRes.Error ?? "خطأ غير معروف"));
                            _eventBus.Publish(new PurchaseInvoiceChangedMessage(invoiceId));
                            _UpdateModeHeader();
                            UpdateUIState();
                            CaptureSavedSignature();   // حُفظت المسودة على الخادم — لا سؤال فقدان عند الإغلاق (RULE-N25)
                            return;
                        }
                    }
                }
                else if (post)
                {
                    clsDialogs.Warning("تم الحفظ كمسودة، لكن تعذر ترحيلها لأن الخدمة لم تُرجع رقم الفاتورة.");
                }
                else clsDialogs.Success("تم حفظ المسودة بنجاح.");

                _eventBus.Publish(new PurchaseInvoiceChangedMessage(invoiceId));
                CaptureSavedSignature();   // حفظ/ترحيل ناجح — الإغلاق التالي بلا سؤال (RULE-N25)
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else clsDialogs.Error(result.Error ?? "تعذر حفظ فاتورة المشتريات.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء حفظ فاتورة المشتريات");
            clsDialogs.Error("حدث خطأ أثناء الحفظ. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            _isSaving = false;
            // استعادة الحالة حسب الوضع: المسودة/الجديدة فقط تُعيد تفعيل أزرار الحفظ والترحيل.
            bool fieldsEnabled = IsEditable && _documentStarted;
            btnSaveDraft.Enabled = btnPost.Enabled = fieldsEnabled;
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    private async void btnCancelInvoice_Click(object? sender, EventArgs e)
    {
        try
        {
            // TASK-018 — الإلغاء يتبع وضع المستند: المرتجع بعقده (_returnApi.CancelAsync).
            if (_documentMode == PurchaseDocumentMode.PurchaseReturn)
            {
                await CancelReturnAsync();
                return;
            }

            // G5 — قاعدة المالك 2026-12-26: الفاتورة المُرحَّلة لا تُلغى — تُعكس بمرتجع شراء كامل أو جزئي.
            // حارس واجهة مكافئ لرفض الخدمة: لا نداء إلغاء للفاتورة أصلاً.
            clsDialogs.Info("لا يمكن إلغاء فاتورة مُرحَّلة — استخدم مرتجع شراء (كامل أو جزئي)");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع في زر إلغاء مرتجع/فاتورة المشتريات");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private async void btnPrintA4_Click(object? sender, EventArgs e)
    {
        if (_invoice == null)
        {
            clsDialogs.Info("احفظ الفاتورة أولاً قبل الطباعة.");
            return;
        }

        try
        {
            Cursor = Cursors.WaitCursor;
            var settingsRes = await _settingsApi.GetSettingsAsync();
            if (!settingsRes.IsSuccess)
            {
                clsDialogs.Error("فشل تحميل إعدادات المتجر: " + (settingsRes.Error ?? "خطأ غير معروف"));
                return;
            }

            var storeInfo = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDto(settingsRes.Value);
            var printInvoice = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDto(_invoice);
            var printItems = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToPrintDtos(_invoice.Items);
            var printTotals = SalesSystem.Desktop.Printing.Extensions.PrintDtoExtensions.ToTotalsPrintDto(_invoice);

            _invoicePrinter.PrintPreview(printInvoice, printItems, printTotals, storeInfo);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء طباعة فاتورة المشتريات A4");
            clsDialogs.Error("حدث خطأ أثناء الطباعة. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    private void btnClose_Click(object? sender, EventArgs e) => this.Close();

    // ═════════════════════════════════════════════════════════════════
    //  NEW DOCUMENT — «🆕 جديد» (F2)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// «🆕 جديد» — يتأكد من عدم فقدان مستند/سطور غير محفوظة ثم يبدأ مستنداً فارغاً في الوضع الحالي:
    /// هنا فقط تُفتح الحقول ويُحمَّل الرقم التالي من التسلسل (D-08)؛ فتح الشاشة أو تبديل الوضع لا يولّدان رقماً.
    /// </summary>
    private void btnNew_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_isSaving) return;

            bool holdsDocument = _invoice is not null || _returnDoc is not null;
            bool holdsLines = _lines.Any(l => l.ProductId > 0);
            if ((holdsDocument || holdsLines) &&
                !clsDialogs.Confirm(_documentMode == PurchaseDocumentMode.PurchaseReturn
                    ? "هل تريد بدء مرتجع شراء جديد؟ سيتم فقدان البيانات غير المحفوظة."
                    : "هل تريد بدء فاتورة شراء جديدة؟ سيتم فقدان البيانات غير المحفوظة."))
                return;

            _invoice = null;
            _returnDoc = null;
            _createdReturnId = null;
            ClearReturnSource();
            _documentStarted = true;            // بدء المستند فعلياً — هنا فقط تُفتح الحقول ويُحمَّل الرقم
            ResetForm(loadNextNumber: true);    // هنا فقط يُحمَّل الرقم التالي الحقيقي من التسلسل
            UpdateUIState();
            CalculateTotals();
            FocusEntryBarcode();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء بدء مستند مشتريات جديد");
            clsDialogs.Error("حدث خطأ أثناء بدء مستند جديد. يرجى المحاولة مرة أخرى.");
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  RETURN MODE (TASK-018) — مرتجع الشراء: عقد IPurchaseReturnDesktopService
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// حفظ/ترحيل مرتجع الشراء. لا <c>UpdateAsync</c> في العقد ⇒ المرتجع يُنشأ مرة واحدة ويُرحَّل بمعرّفه
    /// (<see cref="_createdReturnId"/> يمنع مستنداً ثانياً عند إعادة محاولة الترحيل)، ثم تُغلق الشاشة
    /// بـ<see cref="DialogResult.OK"/> كما كانت شاشة المرتجع القديمة تفعل.
    /// </summary>
    private async Task SaveReturnAsync(bool post)
    {
        // حارس «وضع العرض» (RULE-N149): لا حفظ/ترحيل قبل بدء المرتجع بزر «🆕 جديد» أو تحميل مرتجع محفوظ.
        if (!_documentStarted) return;

        // (0) حالة المستند: مرحَّل/ملغي ⇒ لا شيء؛ مسودة محفوظة ⇒ «ترحيل» فقط.
        if (_returnDoc is not null && _returnDoc.Status != (byte)InvoiceStatus.Draft)
        {
            clsDialogs.Info("المرتجع مرحّل أو ملغي — لا يمكن تعديله أو ترحيله مرة أخرى.");
            return;
        }

        if (!post && _returnDoc is not null)
        {
            clsDialogs.Info("المرتجع محفوظ كمسودة ولا يقبل التعديل — استخدم «ترحيل» لترحيله.");
            return;
        }

        // (1) الحقول المطلوبة (المورد · المستودع) — الحكم والوسم والنقل في البيت الواحد RequiredFieldHelper.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        // (2) قواعد الأسطر — نفس _FirstLineError المستهلكة في وضع الفاتورة (RULE-N172: لا نسخة ثانية
        // من حكم «وحدة · كمية > 0 · تكلفة > 0»).
        string? lineError = _FirstLineError();
        if (lineError is not null)
        {
            errorProvider.SetError(dgvItems, lineError);
            clsInputFeedback.ShowRejectTooltip(dgvItems, lineError, toolTip);
            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
            return;
        }
        errorProvider.SetError(dgvItems, string.Empty);

        // (2ب) مرجع الفاتورة الأصلية والبند الأصلي لكل سطر (F-10-6) — عند إنشاء مرتجع جديد فقط؛
        // المرتجع المحفوظ (مسودة) يُرحَّل ببياناته المخزّنة ولا يُعاد بناء طلبه.
        if (_createdReturnId is null && !_ValidateReturnSource()) return;

        // رقم المرتجع (D-08) — عند الإنشاء فقط رقم صحيح أكبر من الصفر (المرتجع المحفوظ يحمل رقمه).
        int? enteredReturnNo = null;
        if (_createdReturnId is null)
        {
            if (!DocumentNumberHelper.TryGetNumber(txtInvoiceNo, out int returnNoValue, out string returnNoError))
            {
                clsDialogs.Warning(returnNoError);
                txtInvoiceNo.Focus();
                return;
            }
            enteredReturnNo = returnNoValue;
        }

        // (3) تأكيد الترحيل — الترحيل يقلّل المخزون ورصيد المورد فلا يُنفَّذ بمفتاح عابر.
        if (post && !clsDialogs.Confirm("ترحيل المرتجع؟ سيتم تقليل المخزون وتقليل رصيد المورد.")) return;

        btnSaveDraft.Enabled = btnPost.Enabled = false;
        _isSaving = true;
        Cursor = Cursors.WaitCursor;
        try
        {
            int documentId;

            if (_createdReturnId is int existingReturnId)
            {
                // لا مستند مكرر: إن نجح الإنشاء سابقاً وفشل الترحيل، تُرحَّل المسودة نفسها.
                documentId = existingReturnId;
            }
            else
            {
                // الوحدة تُرسل من السطر كما اختارها المستخدم — **لا سقوط صامت إلى الوحدة 1**
                // (غيابها رُفض قبل الوصول إلى هنا في _FirstLineError).
                // F-10-6 — كل بند يحمل معرّف بنده الأصلي في فاتورة الشراء الأصلية (مربوط بـ LineKey)،
                // والمنتج والوحدة كما في السطر — فلا يصل المنتج 0 إلى الخدمة.
                var items = _lines.Where(l => l.ProductId > 0).Select(l => new CreatePurchaseReturnItemRequest(
                    PurchaseInvoiceLineId: _sourcePurchaseLines.TryGetValue(l.LineKey, out var source) ? source.LineId : 0,
                    ProductId: l.ProductId,
                    ProductUnitId: l.ProductUnitId,
                    Quantity: l.Quantity,
                    UnitCost: l.UnitCost,
                    Amount: l.LineTotal)).ToList();

                // CreatePurchaseReturnRequest.WarehouseId من نوع int (بخلاف المبيعات short).
                var request = new CreatePurchaseReturnRequest(
                    _sourcePurchaseInvoiceId,
                    _SelectedSupplierId,
                    _SelectedWarehouseId,
                    dtpDate.Value,
                    null,
                    null,
                    txtNotes.Text,
                    items,
                    enteredReturnNo);

                var result = await _returnApi.CreateAsync(request);
                if (!result.IsSuccess || result.Value is not { } created)
                {
                    clsDialogs.Error(result.Error ?? "تعذر حفظ مرتجع الشراء.");
                    return;
                }

                _createdReturnId = created.Id;
                _returnDoc = created;
                DocumentNumberHelper.ShowStored(txtInvoiceNo, created.ReturnNo);
                documentId = created.Id;

                // المستند أصبح محفوظاً ⇒ يقفل التحرير ويبقى «ترحيل» للمسودة (RULE-N150: مصدر واحد).
                UpdateUIState();
            }

            if (post)
            {
                var postResult = await _returnApi.PostAsync(documentId);
                if (!postResult.IsSuccess)
                {
                    // لا إغلاق عند فشل الترحيل: المرتجع محفوظ كمسودة، وإعادة المحاولة تُرحّل نفسه.
                    clsDialogs.Warning(
                        $"أُنشئ المرتجع كمسودة برقم {_returnDoc?.ReturnNo.ToString() ?? txtInvoiceNo.Text} وتعذر ترحيله. " +
                        "أعد الضغط على «ترحيل» لترحيل نفس المسودة.",
                        "لم يُرحَّل المرتجع");
                    return;
                }

                clsDialogs.Success("تم الترحيل");
                foreach (var line in _lines.Where(l => l.ProductId > 0))
                    _eventBus.Publish(new StockChangedMessage(line.ProductId));
            }
            else clsDialogs.Success("تم الحفظ");

            _eventBus.Publish(new PurchaseReturnChangedMessage(documentId));
            CaptureSavedSignature();   // حفظ/ترحيل ناجح — الإغلاق التالي بلا سؤال (RULE-N25)
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء حفظ مرتجع المشتريات");
            clsDialogs.Error("خطأ في حفظ المرتجع. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            _isSaving = false;

            // الحفظ الناجح يغلق النموذج ويُدمّره — لا تُلمس عناصره بعد الإغلاق.
            if (!IsDisposed)
            {
                Cursor = Cursors.Default;
                UpdateUIState();
            }
        }
    }

    /// <summary>إلغاء مرتجع شراء مرحَّل — بالعقد الخاص بالمرتجعات (<c>_returnApi.CancelAsync</c>).</summary>
    private async Task CancelReturnAsync()
    {
        if (_returnDoc is null) return;
        if (!clsDialogs.Confirm("هل أنت متأكد من إلغاء المرتجع؟")) return;

        try
        {
            Cursor = Cursors.WaitCursor;
            var result = await _returnApi.CancelAsync(_returnDoc.Id);
            if (!result.IsSuccess)
            {
                // لا نجاح وهمي — المرتجع لم يُلغَ فعلاً، تبقى الشاشة مفتوحة برسالة الخدمة العربية.
                clsDialogs.Error(result.Error ?? "تعذر إلغاء المرتجع.");
                return;
            }

            clsDialogs.Success("تم إلغاء المرتجع");
            _eventBus.Publish(new PurchaseReturnChangedMessage(_returnDoc.Id));
            foreach (var item in _returnDoc.Items)
                _eventBus.Publish(new StockChangedMessage(item.ProductId));

            CaptureSavedSignature();   // بعد نجاح الإلغاء — الإغلاق التالي بلا سؤال (RULE-N25)
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء إلغاء مرتجع المشتريات");
            clsDialogs.Error("حدث خطأ أثناء الإلغاء. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// مرجع فاتورة الشراء الأصلية في وضع المرتجع (F-10-6): لا مرتجع بلا فاتورة أصلية مختارة، وكل سطر
    /// يجب أن يرتبط ببندها الأصلي (PurchaseInvoiceLineId صحيح ولم يتغيّر صنفه) — وإلا وصل للخدمة بند
    /// بمعرّف 0 فيصبح المنتج 0 ويُرحَّل المرتجع بلا أثر مخزني.
    /// </summary>
    private bool _ValidateReturnSource()
    {
        if (_sourcePurchaseInvoiceId is not int invoiceId || invoiceId <= 0)
        {
            const string invoiceMessage = "اختر فاتورة الشراء الأصلية أولاً عبر زر «اختيار فاتورة» — لا يُقبل مرتجع بلا فاتورة أصلية.";
            errorProvider.SetError(btnPickInvoice, invoiceMessage);
            clsInputFeedback.ShowRejectTooltip(btnPickInvoice, invoiceMessage, toolTip);
            btnPickInvoice.Focus();
            clsDialogs.Warning(invoiceMessage);
            return false;
        }

        errorProvider.SetError(btnPickInvoice, string.Empty);

        foreach (var line in _lines.Where(l => l.ProductId > 0))
        {
            if (_sourcePurchaseLines.TryGetValue(line.LineKey, out var source) && source.LineId > 0 && source.ProductId == line.ProductId)
                continue;

            string lineMessage = $"السطر «{line.ProductName}» لا يرتبط ببند في الفاتورة الأصلية — احذفه أو أعد اختيار الفاتورة الأصلية.";
            errorProvider.SetError(dgvItems, lineMessage);
            clsInputFeedback.ShowRejectTooltip(dgvItems, lineMessage, toolTip);
            clsDialogs.Warning(lineMessage);
            return false;
        }

        return true;
    }

    /// <summary>
    /// «اختيار فاتورة» (وضع المرتجع وحده): يفتح منتقي فواتير الشراء القائم ويُعيد الفاتورة بسطورها،
    /// فيُملأ رأس المرتجع (المورد والمستودع) وسطوره منها ليعدّل المستخدم الكميات ثم يُرحّل.
    /// <para>
    /// <b>لا يُمسّ تاريخ المرتجع</b> ولا ملاحظاته — تاريخ الإرجاع لا تاريخ الفاتورة. و<b>لا حساب مالي
    /// هنا</b>: كل قيمة من الـDTO كما هي، والمجاميع تُعاد بـ<see cref="CalculateTotals"/> القائم.
    /// </para>
    /// </summary>
    private void btnPickInvoice_Click(object? sender, EventArgs e)
    {
        // الزر مخفي في وضع الفاتورة واختصاراته لا تشمله — حارس صريح حتى لا يُعبَّأ مرتجع من فاتورة
        // والشاشة تعمل على مستند شراء.
        if (_documentMode != PurchaseDocumentMode.PurchaseReturn) return;
        if (_isSaving) return;

        // لا استبدال صامت: السطور ستُمسح فعلاً ⇒ تأكيد صريح أولاً (clsDialogs.Confirm افتراضه «لا»).
        if (_lines.Any(l => l.ProductId > 0) &&
            !clsDialogs.Confirm("لديك سطور في المرتجع — سيتم استبدالها ببيانات الفاتورة. هل تريد المتابعة؟"))
            return;

        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmPurchaseInvoiceSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            PurchaseInvoiceDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not { } invoice) return;

            // (1) الرأس: المورد والمستودع من الفاتورة (التاريخ والملاحظات كما هي).
            _SetSelectedSupplier(invoice.SupplierId, invoice.SupplierName);
            // TASK-075 — تعبئة المرتجع من فاتورة: إلغاء قفل «افتراضي» أولاً حتى يُعرض مخزن الفاتورة المختارة.
            chkDefaultWarehouse.Checked = false;
            // WarehouseDto.Id من نوع short — الإسناد بقيمة int لا يطابق أي عنصر فيُفرغ المستودع.
            cmbWarehouse.SelectedValue = Convert.ToInt16(invoice.WarehouseId);

            // (2) السطور: سطر لكل بند، وسعر السطر = تكلفة الفاتورة (LineTotal = كمية × سعر − خصم)،
            // وUnitCost يُملأ أيضاً حتى يمر _FirstLineError (تكلفة > 0) في الوضعين.
            // F-10-6 — مرجع الفاتورة الأصلية: معرّف الفاتورة وخريطة كل سطر لبنده الأصلي (PurchaseInvoiceLineId).
            _sourcePurchaseInvoiceId = invoice.Id;
            _sourcePurchaseLines.Clear();

            _lines.Clear();
            foreach (var item in invoice.Items)
            {
                var line = new InvoiceLineItem
                {
                    // RULE-N254 (TASK-079): سطر مرتجع جديد غير محفوظ ⇒ LineId يبقى 0 («رقم السطر» فارغ)
                    // ولا يُعرض معرّف بند الفاتورة الأصلية — مرجعه يُحفظ في _sourcePurchaseLines وحدها (PurchaseInvoiceLineId).
                    ProductId = item.ProductId,
                    ProductCode = item.ProductCode,
                    ProductName = item.ProductName,
                    ProductUnitId = item.ProductUnitId,
                    UnitName = item.ProductUnitName,
                    Quantity = item.Quantity,
                    UnitCost = item.UnitCost,
                    UnitPrice = item.UnitCost,
                    DiscountAmount = item.DiscountAmount,
                    ConversionFactor = 1m
                };
                _lines.Add(line);
                if (item.Id > 0) _sourcePurchaseLines[line.LineKey] = (item.Id, item.ProductId);
            }

            errorProvider.SetError(btnPickInvoice, string.Empty);

            // علامة رفض قديمة على الشبكة (من محاولة حفظ بلا سطور) لم تعد صحيحة بعد التعبئة.
            errorProvider.SetError(dgvItems, string.Empty);

            CalculateTotals();   // المسار القائم — لا جمع مالي في هذا المعالج

            if (gbEntry.Enabled) FocusEntryBarcode();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تعبئة مرتجع المشتريات من الفاتورة المختارة");
            clsDialogs.Error("تعذر تعبئة المرتجع من الفاتورة المختارة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  اختيار المورد — حقل عرض مقروء + زر يفتح منتقي الموردين القائم
    //  (نفس نمط lblSelectedProduct / btnPickProduct في frmListInventoryBatches)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// «اختيار مورد» — يفتح منتقي الموردين القائم <see cref="frmSupplierSelection"/> بالبحث.
    /// الإلغاء يترك الاختيار الحالي كما هو؛ والاختيار يعرض المورد في الحقل المقروء ويمسح علامة «مطلوب».
    /// </summary>
    private void btnPickSupplier_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            SupplierDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not SupplierDto supplier)
                return;

            _SetSelectedSupplier(supplier.Id, supplier.Name);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح قائمة الموردين في شاشة فاتورة المشتريات");
            clsDialogs.Error("تعذر فتح قائمة الموردين. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>يعرض المورد المختار في الحقل المقروء — ويفرغه عند عدم الاختيار، ويحدّث حقل رقم المورد.</summary>
    private void _UpdateSupplierDisplay()
    {
        txtSelectedSupplier.Text = _selectedSupplierName;
        txtSupplierId.Text = _selectedSupplierId > 0 ? _selectedSupplierId.ToString() : string.Empty;
    }

    /// <summary>
    /// يضبط المورد المختار من مكان واحد (المنتقي · فاتورة محفوظة · مرتجع محفوظ · «اختيار فاتورة»).
    /// <c>TextChanged</c> على الحقل يُشعر <see cref="RequiredFieldHelper"/> بالقيمة الصحيحة فيزيل العلامة حيّاً.
    /// </summary>
    private void _SetSelectedSupplier(int id, string? name)
    {
        _selectedSupplierId = id > 0 ? id : 0;
        _selectedSupplierName = _selectedSupplierId > 0
            ? (string.IsNullOrWhiteSpace(name) ? $"مورد #{id}" : name!)
            : string.Empty;
        _UpdateSupplierDisplay();
        _RefreshAutoNotes();   // TASK-087 — تغيّر المورد ⇒ إعادة توليد البيان التلقائي (ما دام تلقائياً)
    }

    /// <summary>
    /// يُسند المورد النقدي الافتراضي بمعرّفه الحقيقي من الإعدادات فقط عند عدم وجود مورد مختار
    /// (<c>RULE-N169</c>…<c>RULE-N172</c>) — يُستهلك من نوع الدفع «نقدي» ومن <c>ResetForm</c>
    /// (مكان واحد بلا تكرار — نمط <c>_ApplyDefaultCashCustomerIfNone</c> في شاشة البيع).
    /// </summary>
    private void _ApplyDefaultCashSupplierIfNone()
    {
        if (_selectedSupplierId <= 0 && _defaultCashSupplierId > 0)
            _SetSelectedSupplier(_defaultCashSupplierId, _defaultCashSupplierName);
    }

    // ═════════════════════════════════════════════════════════════════
    //  البيان التلقائي (TASK-087 — الموجة 2 · البيت الواحد AutoNotesHelper · RULE-N169/RULE-N172)
    // ═════════════════════════════════════════════════════════════════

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
    /// إعادة توليد البيان التلقائي ما دام العلم فعّالاً (تغيّر المورد/عدد الأصناف/الإجمالي/الوضع).
    /// لا توليد قبل بدء المستند ولا على مستند غير قابل للتحرير (مرحّل/ملغى/مرتجع محفوظ) — النص المحفوظ هو المعروض.
    /// </summary>
    private void _RefreshAutoNotes()
    {
        if (_suppressAutoNotes > 0 || _isUpdating || !_notesAuto) return;
        if (!_documentStarted || !IsEditable) return;
        SetNotesTextSilently(_BuildAutoNote());
    }

    /// <summary>
    /// النص التلقائي المطابق لسياق المستند: الوضع (شراء/مرتجع) · المورد المختار · عدد الأصناف · صافي الإجمالي —
    /// الصيغة في البيت الواحد <see cref="AutoNotesHelper.PurchaseInvoice"/>.
    /// </summary>
    private string _BuildAutoNote()
        => AutoNotesHelper.PurchaseInvoice(
            _selectedSupplierName,
            _lines.Count(l => l.ProductId > 0),
            _AutoNoteTotal(),
            _documentMode == PurchaseDocumentMode.PurchaseReturn);
}
