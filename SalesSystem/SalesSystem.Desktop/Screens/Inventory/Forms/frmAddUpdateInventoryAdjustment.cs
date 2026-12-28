using System.Data;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Products.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Common;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Helpers;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// مستند تسوية مخزنية (إدخال/ترحيل): العنوان ← أوامر التسوية ← بيانات التسوية ← الأصناف ← الإجماليات.
/// <para>
/// المعيار المطبَّق: §2.34 (تجميع وترتيب الكتل) + §2.27 (الستة من KeyboardHelper)
/// + §2.19/§2.35 (الثيم والمصمّم = وقت التشغيل) + RULE-N97 (التفقيط الحيّ على المبلغ).
/// مستند إدخال: بلا <c>gbFilter</c>/<c>pnlSummary</c>.
/// </para>
/// <para>
/// ⚠️ منطق التسوية نفسه لم يُمَس: حساب الفرق لكل سطر، تعديل <c>WarehouseStocks</c>،
/// تسجيل <c>InventoryTransactions</c>، والترحيل داخل <c>BeginTransactionAsync</c>
/// كلها في طبقة الخدمة — الشاشة تستدعي <see cref="IInventoryAdjustmentDesktopService"/> فقط.
/// </para>
/// <para>
/// <b>مسار إضافة الصنف (بند الإغلاق):</b> حقل باركود الصنف (Enter فارغ أو غير مسجّل) ⇒ <c>frmProductSelection</c> (منتقي الأصناف القائم)
/// ⇒ «إضافة صنف» يقرأ الكميتين بـ<c>clsFormat.TryParseQuantity</c> ويضيف السطر إلى جدول البنود، ثم
/// تُرسل السطور عند الحفظ عبر <c>AddLineAsync</c> — وهو المسار الوحيد للبنود في العقد القائم
/// (نفس نمط <c>frmOpeningStock</c>) لأن <c>CreateInventoryAdjustmentRequest</c> لا يحمل بنوداً.
/// </para>
/// <para>
/// <b>تاريخ انتهاء الدفعة (`RULE-N217` + `TASK-053`/`TASK-055`):</b> يُدخَل للسطر الذي فرقه موجب
/// (<c>actual − expected &gt; 0</c> — عبر البيت الواحد <see cref="InventoryAdjustmentQuantity.SignedDelta"/>)
/// عبر <c>cmbExpiryChoice</c> («هل ينتهي؟»: «نعم»/«لا» — <c>lblExpiryChoiceCaption</c>) ثم
/// <c>lblExpiryCaption</c> + <c>dtpExpiry</c> (اختيار «لا» = بلا تاريخ)، ويظهر في عمود
/// «الانتهاء» ويُرسل مع <c>AddInventoryAdjustmentLineRequest.ExpiryDate</c>. الحقلان يُتاحان في مكان واحد فقط
/// (<c>_ApplyExpiryFieldState</c>) لكل صنف مسجّل «ينتهي؟ = نعم» — بلا اعتماد على نوع التسوية لأن
/// الإشارة تُعرف بعد إدخال الكميتين. حارس الإلزام عند إضافة السطر يعرض رسالة عربية، والقرار النهائي في الخدمة.
/// </para>
/// </summary>
public partial class frmAddUpdateInventoryAdjustment : Form
{
    /// <summary>RULE-N46 + RULE-N54b: لون الحقل النشط يُقرأ حيّاً من لوحة الثيم (خاصية لا حقل ثابت).</summary>
    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    /// <summary>فهرسا «هل ينتهي؟» في <c>cmbExpiryChoice</c>: «نعم» ثم «لا» (RULE-N217).</summary>
    private const int ExpiryChoiceYesIndex = 0;
    private const int ExpiryChoiceNoIndex = 1;

    /// <summary>حارس إعادة الدخول: يمنع حلقة <c>SelectedIndexChanged</c> أثناء ضبط الاختيار برمجياً (RULE-N217).</summary>
    private bool _suppressExpiryChoice;

    /// <summary>حارس إعادة الدخول: يمنع حلقة <c>CheckedChanged</c> أثناء ضبط اختيار نوع التسوية برمجياً.</summary>
    private bool _suppressTypeChanged;

    /// <summary>
    /// TASK-087 — البيان التلقائي: هل نصّ <c>txtReason</c> ما زال مولَّداً من سياق المستند
    /// (نوع التسوية + المخزن + عدد الأصناف)؟ يبقى <c>true</c> حتى يحرّره المستخدم يدوياً (كتابة/حذف)
    /// فلا يُمحى تعديله بعدها أبداً — البيت الواحد <see cref="AutoNotesHelper"/> (<c>RULE-N169</c>/<c>RULE-N172</c>).
    /// </summary>
    private bool _notesAuto = true;

    /// <summary>يُكتَم أثناء الإسناد البرمجي للنص التلقائي فلا يُعدّ تعديلاً يدوياً (نمط الشاشة العامة <c>TASK-086</c> §14).</summary>
    private int _suppressAutoNotes;

    /// <summary>رسالة الحقل المطلوب لنوع التسوية — نص واحد يُستهلك في موضع واحد (<c>RULE-N172</c>).</summary>
    private const string AdjustmentTypeRequiredMessage = "يرجى اختيار نوع التسوية";

    /// <summary>
    /// القيمة الافتراضية لحقلَي الكمية (المتوقعة/الفعلية) عند التصفير/«جديد» — قرار المالك 2026-12-27:
    /// لا تُترك حقول الكمية فارغة أبداً فلا يبقى المؤشر عالقاً على رسالة «حقل فارغ». النص بصيغة البيت الواحد <see cref="clsFormat"/>.
    /// </summary>
    private const decimal DefaultEntryQuantity = 1m;

    /// <summary>نص القيمة الافتراضية لحقول الكمية بمنسّق الإدخال ثلاثي المنازل <c>0.###</c> الحيّ (لا تقريب ولا أصفار زائدة).</summary>
    private static string DefaultEntryQuantityText => PriceOptionHelper.FormatPrice(DefaultEntryQuantity);

    private readonly IServiceProvider _serviceProvider;
    private int? _adjustmentId;
    private DataTable _linesTable = new();
    private DataView _linesView = new();
    private bool _isDraft;

    /// <summary>
    /// RULE-N25 + L-30 — بصمة حالة المستند بعد آخر تحميل/حفظ/تصفير — يقارنها <see cref="HasUnsavedChanges"/>.
    /// </summary>
    private string _savedSignature = string.Empty;

    /// <summary>
    /// هل بدأ المستند فعلياً؟ <c>false</c> عند الفتح على تسوية جديدة = «وضع العرض» (RULE-N149):
    /// الرأس والبنود وأزرار الحفظ/الترحيل معطّلة ورقم المستند فارغ للقراءة فقط حتى يُضغط «🆕 جديد».
    /// </summary>
    private bool _documentStarted;

    /// <summary>R2: حالة «مسودة» من تعداد <see cref="InventoryCountStatus"/> بدل الرقم السحري 1 (RULE-019) — نفس نمط شاشة القائمة.</summary>
    private const byte DraftStatus = (byte)InventoryCountStatus.Draft;

    /// <summary>اسم حالة المستند كما ورد من الخدمة (مسودة · مرحّل · ملغي) — يُعرض في <c>lblMode</c> (RULE-N44).</summary>
    /// <remarks>RULE-N171/N172: نص المسودة من البيت الواحد <see cref="DocumentTextHelper.StatusText(byte)"/> (<see cref="DraftStatus"/>).</remarks>
    private string _statusName = DocumentTextHelper.StatusText(DraftStatus);

    /// <summary>الوحدة المختارة من منتقي الأصناف — التكلفة تُملأ من سعرها وتُستهلك عند «إضافة صنف».</summary>
    private ProductUnitDto? _pickedUnit;

    /// <summary>اسم الصنف المختار كما يُعرض في حقل الاختيار ثم في عمود «المنتج/الوحدة».</summary>
    private string _pickedProductName = string.Empty;

    /// <summary>
    /// «الصنف ينتهي؟» للصنف المختار حالياً (<c>Product.TrackExpiry</c>) — يأتي مع <c>ProductDto</c> من منتقي
    /// الأصناف نفسه فلا نداء إضافي (RULE-N217: تاريخ الانتهاء مطلوب للصنف المسجّل أنه ينتهي فقط).
    /// </summary>
    private bool _pickedProductTracksExpiry;

    /// <summary>
    /// اسم الصنف المختار وحده (بلا وحدة) — يُستهلك لإعادة بناء نص العرض عند تغيير الوحدة عبر
    /// <c>cmbEntryUnit</c> (قرار المالك 2026-12-27: التسوية بأي وحدة تناسب المستخدم).
    /// </summary>
    private string _pickedProductNameOnly = string.Empty;

    /// <summary>حارس إعادة الدخول: يمنع حلقة <c>SelectedIndexChanged</c> أثناء ربط وحدات الصنف برمجياً.</summary>
    private bool _suppressUnitChanged;

    public frmAddUpdateInventoryAdjustment(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // RULE-N217 (`TASK-055`) — «هل ينتهي؟» (نعم/لا) هو مدخل تاريخ انتهاء الدفعة الوحيد:
        // تغيير الاختيار يعيد تطبيق حالة الحقلين من المركز الواحد (_ApplyExpiryFieldState).
        // وEnter على الكومبو المغلق يُوصَّل قبل KeyboardHelper (RULE-N153) حتى يسبق معالج التنقل العام.
        cmbExpiryChoice.SelectedIndexChanged += (_, _) =>
        {
            if (_suppressExpiryChoice) return;
            _ApplyExpiryFieldState();
        };
        cmbExpiryChoice.KeyDown += cmbExpiryChoice_KeyDown;
        _SetExpiryChoice(false);

        // TASK-087 — البيان التلقائي في «السبب»: أي تعديل يدوي (كتابة/حذف) يُطفئ العلم فلا يُمحى نص المستخدم،
        // وتغيّر سياق المستند (نوع التسوية/المخزن/عدد الأصناف) يُعيد التوليد ما دام النص تلقائياً.
        txtReason.TextChanged += txtReason_TextChanged;
        cmbWarehouse.SelectedIndexChanged += (_, _) => _RefreshAutoNotes();

        // قرار المالك 2026-12-27 — اختيار الوحدة: تغيير الوحدة يعيد حساب «الكمية المتوقعة» من الرصيد
        // بالوحدة الجديدة ويحدّث التكلفة ونص العرض (RULE-N207: الرصيد مخزَّن بالوحدة الأساسية).
        cmbEntryUnit.SelectedIndexChanged += cmbEntryUnit_SelectedIndexChanged;
        _SyncEntryUnitEnabled();

        // RULE-N40…N46 — تنقل وتحديد وتظليل الحقل النشط وأسهم RTL.
        // RULE-N191 — Enter يسير بترتيب العرض على الرأس (المستودع ← السبب ← مجموعة النوع) ثم حقل باركود الصنف
        // (Enter عليه = بحث/فتح منتقي الأصناف — RULE-N42) ثم شريط إضافة الصنف
        // (النطاق pnlContent كي لا يقطع الصفوف: الباركود ← الوحدة ← المتوقعة ← الفعلية ← التكلفة ← هل ينتهي؟ ← التاريخ)
        // ثم يقف على «➕ إضافة صنف» (محطة Enter — WireEnterStop) و Enter عليه ينفّذ الإضافة نفسها ثم يعيد التركيز
        // إلى حقل الباركود (RULE-N42) — ولا يقفز Enter إلى «حفظ مسودة» (Ctrl+S يبقى)؛ والشبكة ليست حقل إدخال أصلاً
        // (RULE-N153 — Enter فيها لا يُرحِّل). مجموعة أزرار النوع (RadioButton) سلوك عام في البيت الواحد
        // KeyboardHelper (RULE-N193/RULE-N171) — لا جسر محلي ولا استدعاء لحكم حجب Enter من الشاشة (RULE-N194).
        // قرار المالك 2026-12-27: Enter من مجموعة النوع يركّز حقل الباركود.
        // البيت الواحد لسلوك الباركود (RULE-N42/RULE-N169) يُوصَّل **قبل** WireEnterAsTab حتى يسبق معالج التنقل العام.
        ProductEntryHelper.Attach(txtBarcodeEntry, _serviceProvider, OpenProductSelectionAsync, ApplyPickedProductAsync, toolTip1);
        KeyboardHelper.WireEnterStop(btnAddLine);
        KeyboardHelper.WireEnterAsTab(pnlContent, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);
        KeyboardHelper.WireArrowNavigation(this);

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً (أيقونة ✗ + الرسالة العربية + ومضة الرفض) من البيت
        // الواحد RequiredFieldHelper. موضع الاستدعاء إلزامي: **بعد** WireFocusHighlight (RULE-N183) لأن ترتيب
        // اشتراك Leave هو ما يحسم مَن يرسم الخلفية أخيراً. الرأس يُطلب على مستند جديد فقط (لا UpdateAsync في العقد).
        // مجموعة أزرار النوع (RadioButton) لا يدعمها الـHelper ⇒ حكمها الموحد الواحد في _ValidateAdjustmentTypeSelected.
        // RULE-N191 (Minor 4): «السبب» يُطلب بعد اختيار النوع فقط — النوع يملأ السبب تلقائياً، فتكون الومضة
        // الواحدة على أول ناقص في ترتيب العرض (المستودع ← النوع ← السبب) وعلى نفس الحقل الذي ينتقل إليه التركيز
        // (لا ومضة على السبب بينما ينتقل التركيز إلى مجموعة النوع).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbWarehouse, "يرجى اختيار المستودع", () => _adjustmentId is null && _documentStarted),
            new RequiredField(txtReason, "سبب التعديل مطلوب", () => _adjustmentId is null && _documentStarted && SelectedAdjustmentType is not null));

        // RULE-N217 (`TASK-055`) — إتاحة «هل ينتهي؟» وتاريخ الانتهاء تتبع «الصنف ينتهي؟» وحده لا نوع التسوية
        // (القرار نفسه في مكان واحد: `_ApplyExpiryFieldState`، ويُعاد تطبيقه عند اختيار الصنف عبر `_SetExpiryChoice`).

        // RULE-N43 — مظهر واضح للأزرار المعطّلة (زر «ترحيل» يُعطَّل بعد الترحيل، وأزرار البنود تُعطَّل على مستند غير مسودة).
        KeyboardHelper.WireButtonDisabledVisual(btnSaveDraft, btnPost, btnNew, btnClose, btnAddLine);

        // RULE-N47 — F2 جديد · Ctrl+S حفظ مسودة · F4 ترحيل · F5 تحديث · Esc (تفريغ حقل الباركود إن كان مركَّزاً وفيه نص — RULE-N42 — وإلا إغلاق).
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.Control | Keys.S, () => btnSaveDraft.PerformClick()),
            (Keys.F4, () => btnPost.PerformClick()),
            (Keys.F5, () => _Reload()),
            (Keys.Escape, _HandleEscape));

        // RULE-N147 — Enter = الزر الأساسي: «حفظ مسودة» قبل وجود مسودة و«ترحيل» بعدها.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        // RULE-N153 — Enter داخل شبكة البنود لا يُرحِّل/يحفظ المستند أبداً: إعادة تقييم الزر الافتراضي عند دخول
        // الشبكة والخروج منها (نمط frmOpeningStock) لأن _PrimaryActionButton تُعيد null داخل الشبكة.
        dgvLines.Enter += (_, _) => AcceptButton = _PrimaryActionButton();
        dgvLines.Leave += (_, _) => AcceptButton = _PrimaryActionButton();

        // RULE-N97 — التفقيط الحيّ على حقول المبالغ والكميات المُدخَلة يدوياً (الكمية المتوقعة/الفعلية/تكلفة الوحدة).
        LiveTafqeetHelper.Attach(liveTip,
            (txtTotalsValue, "قيمة الفرق", LiveTafqeetHelper.ReadMode.Money),
            (txtEntryUnitCost, "تكلفة الوحدة", LiveTafqeetHelper.ReadMode.Money),
            (txtEntryExpected, "الكمية المتوقعة", LiveTafqeetHelper.ReadMode.Quantity),
            (txtEntryActual, "الكمية الفعلية", LiveTafqeetHelper.ReadMode.Quantity));

        // عرض حيّ لفرق السطر الجاري أثناء الكتابة (RULE-N225 — البيت الواحد InventoryAdjustmentQuantity.SignedDelta):
        // إجماليات السطور المضافة تبقى في _UpdateTotals وحدها، وهذا معاينة السطر الجاري فقط.
        txtEntryExpected.TextChanged += (_, _) => _UpdateEntryDiffPreview();
        txtEntryActual.TextChanged += (_, _) => _UpdateEntryDiffPreview();
        _UpdateEntryDiffPreview();

        _SetupToolTips();

        ApplyUiTheme();   // RULE-N50 — ينتهي بالثيم الأخضر

        // RULE-N25 + L-30 — حارس الإغلاق مع بيانات غير محفوظة (البيت الواحد: UnsavedChangesHelper).
        UnsavedChangesHelper.Attach(this, HasUnsavedChanges);
    }

    /// <summary>عقد الطبقة المكتبية لتسويات المخزون (RULE-N04/N05).</summary>
    private IInventoryAdjustmentDesktopService AdjustmentService
        => _serviceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>();

    /// <summary>عقد الطبقة المكتبية لتسلسل أرقام المستندات (D-08).</summary>
    private IDocumentSequenceDesktopService DocumentSequenceService
        => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();

    /// <summary>عقد الطبقة المكتبية للمستودعات (RULE-N04/N05).</summary>
    private IWarehouseDesktopService WarehouseService
        => _serviceProvider.GetRequiredService<IWarehouseDesktopService>();

    /// <summary>عقد الطبقة المكتبية للأصناف — لقراءة وحدات الصنف المختار (RULE-N04/N05).</summary>
    private IProductDesktopService ProductService
        => _serviceProvider.GetRequiredService<IProductDesktopService>();

    /// <summary>عقد الطبقة المكتبية للمخزون — لقراءة الرصيد المسجّل (الكمية المتوقعة) عند اختيار الصنف (RULE-N225).</summary>
    private IInventoryDesktopService InventoryService
        => _serviceProvider.GetRequiredService<IInventoryDesktopService>();

    // ── الثيم ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// الثيم الأخضر (RULE-N50…RULE-N53): يبدأ بـ ThemeHelper وينتهي بـ
    /// <c>GreenThemeHelper.Apply(this)</c> **كآخر سطر**، والقيم النهائية مطابقة حرفياً
    /// لما أُعلن في <c>frmAddUpdateInventoryAdjustment.Designer.cs</c> (RULE-N134/N140…N144).
    /// </summary>
    private void ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);   // يفرض أبيض/Segoe UI ⇒ يردّه الثيم الأخضر أدناه

        GreenThemeHelper.ApplyHeader(lblMode);              // RULE-N53
        GreenThemeHelper.ApplyGrid(dgvLines);              // RULE-N51/N52

        // RULE-N22: سلوك الشبكة تعلنه الشاشة نفسها — ApplyGrid لا يلمسه (RULE-N52).
        dgvLines.ReadOnly = true;
        dgvLines.AllowUserToAddRows = false;
        dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLines.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>تلميحات الأزرار مع اختصاراتها (RULE-N47).</summary>
    private void _SetupToolTips()
    {
        toolTip1.SetToolTip(btnNew, "تسوية جديدة فارغة (F2)");
        toolTip1.SetToolTip(btnSaveDraft, "حفظ التسوية كمسودة دون تعديل الأرصدة (Ctrl+S)");
        toolTip1.SetToolTip(btnPost, "ترحيل التسوية وتعديل الأرصدة (F4)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        toolTip1.SetToolTip(txtBarcodeEntry, "Enter على الحقل الفارغ يفتح قائمة الأصناف · أو اكتب/امسح باركود الوحدة واضغط Enter");
        toolTip1.SetToolTip(btnAddLine, "إضافة الصنف بالأرقام المدخلة إلى بنود التسوية");
        toolTip1.SetToolTip(txtEntryProduct, "الصنف والوحدة المختاران");
        toolTip1.SetToolTip(txtEntryProductId, "رقم الصنف في قاعدة البيانات");
        toolTip1.SetToolTip(txtEntryExpected, "الكمية المسجّلة في النظام قبل التسوية");
        toolTip1.SetToolTip(txtEntryActual, "الكمية الفعلية بعد الجرد");
        toolTip1.SetToolTip(txtEntryUnitCost, "تكلفة الوحدة — تُستخدم في قيمة الفرق");
        toolTip1.SetToolTip(dtpExpiry, "تاريخ انتهاء صلاحية الدفعة — مطلوب لسطور الزيادة عندما يكون الصنف مسجّلاً «ينتهي؟ = نعم»");
        toolTip1.SetToolTip(cmbWarehouse, "المستودع الذي تُطبَّق عليه التسوية");
        toolTip1.SetToolTip(txtReason, "سبب التعديل — مطلوب للترحيل");
        // تلميحات أزرار النوع تُملأ من البيت الواحد InventoryAdjustmentTypeHelper في _LoadAdjustmentTypes.
        toolTip1.SetToolTip(dgvLines, "بنود التسوية للقراءة فقط");
    }

    // ── Public Loader ──────────────────────────────────────────────────────────────

    /// <summary>تحميل تسوية قائمة للتعديل/الترحيل (يُستدعى قبل <c>ShowDialog</c>).</summary>
    public void LoadAdjustment(int adjustmentId)
    {
        _adjustmentId = adjustmentId;
        _documentStarted = true;   // المستند المحفوظ مُبتدأ — قابل للتحرير إن كان مسودة، ومقفل بعد الترحيل/الإلغاء
        Text = "تعديل تسوية مخزون";
        lblMode.Text = "تعديل تسوية مخزون";

        if (IsHandleCreated)
            _ = _LoadAdjustmentDataSafelyAsync();
    }

    /// <summary>غلاف آمن لنداء التحميل غير المنتظَر — يمسك الاستثناء فلا يصبح غير مُلاحَظ (RULE-N205).</summary>
    private async Task _LoadAdjustmentDataSafelyAsync()
    {
        try
        {
            await _LoadAdjustmentDataAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحميل بيانات تسوية المخزون");
            clsDialogs.Error("تعذر تحميل بيانات التسوية. يرجى إعادة المحاولة.");
        }
    }

    // ── Grid Setup ─────────────────────────────────────────────────────────────────

    private DataGridViewColumn _MakeColumn(string name, string header, int fill, int min, bool readOnly = true)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = name,
            MinimumWidth = min,
            FillWeight = fill,
            ReadOnly = readOnly,
        };
    }

    /// <summary>
    /// جدول البنود — المصدر الوحيد لبيانات الشبكة وللطلب (RULE-N169): <c>ProductId</c> هو رقم الصنف من
    /// قاعدة البيانات ويُعرض أول عمود من اليمين بعنوان «رقم الصنف» (<c>RULE-N254</c> — لا ترقيم وهمي)،
    /// و<c>LineId</c> مفتاح البند من قاعدة البيانات ويبقى في الجدول للمنطق الداخلي فقط ولا يُعرض كعمود
    /// (قرار المالك 2026-12-27 — FU11)،
    /// و<c>ProductUnitId</c> مخفيّ عن الشبكة (لا عمود له و<c>AutoGenerateColumns = false</c>)
    /// ويستهلكانه <c>_FlushPendingLinesAsync</c> وحارس التكرار.
    /// </summary>
    private void _CreateLinesTable()
    {
        _linesTable = new DataTable();
        _linesTable.Columns.Add("ProductId", typeof(int));        // RULE-N254 — رقم الصنف من قاعدة البيانات
        _linesTable.Columns.Add("LineId", typeof(int));
        _linesTable.Columns.Add("ProductUnitId", typeof(int));
        _linesTable.Columns.Add("ProductUnitName", typeof(string));
        _linesTable.Columns.Add("ExpectedQuantity", typeof(decimal));
        _linesTable.Columns.Add("ActualQuantity", typeof(decimal));
        _linesTable.Columns.Add("UnitCost", typeof(decimal));
        _linesTable.Columns.Add("ExpiryDate", typeof(DateTime));   // RULE-N217 — تاريخ انتهاء الدفعة للسطر (فرق موجب فقط)
        _linesTable.Columns.Add("Difference", typeof(decimal));

        _linesView = new DataView(_linesTable);
    }

    private void _SetupLinesGrid()
    {
        _CreateLinesTable();

        // RULE-N22/N179 — الأعمدة معلنة أدناه؛ AutoGenerateColumns يمنع ظهور ProductUnitId الداخلي.
        // RULE-N254 (TASK-079 — FU6 · FU11 2026-12-27): العمود الأول من اليمين «رقم الصنف» = ProductId
        // (المفتاح الأساسي للصنف من قاعدة البيانات) — لا ترقيم وهمي مشتق من ترتيب الصف · للقراءة فقط ·
        // ≈65 بكسل · توسيط · ولا عمود لـ«رقم السطر» (قيمة LineId تبقى في الجدول للمنطق الداخلي فقط).
        dgvLines.AutoGenerateColumns = false;
        dgvLines.Columns.Clear();

        var productIdColumn = _MakeColumn("ProductId", "رقم الصنف", 6, 65);
        productIdColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dgvLines.Columns.Add(productIdColumn);

        dgvLines.Columns.Add(_MakeColumn("ProductUnitName", "المنتج/الوحدة", 25, 200));
        dgvLines.Columns.Add(_MakeColumn("ExpectedQuantity", "الكمية المتوقعة", 15, 100));
        dgvLines.Columns.Add(_MakeColumn("ActualQuantity", "الكمية الفعلية", 15, 100));
        dgvLines.Columns.Add(_MakeColumn("UnitCost", "تكلفة الوحدة", 12, 100));
        dgvLines.Columns.Add(_MakeColumn("ExpiryDate", "الانتهاء", 12, 90));
        dgvLines.Columns.Add(_MakeColumn("Difference", "الفرق", 12, 100));

        // RULE-N179 — تنسيق الأعمدة من البيت الواحد (RULE-N169): كمية 3 / مبلغ 2 حسب إعدادات التنسيق الحيّة.
        GridFormatHelper.ApplyColumns(dgvLines, GridFormatKind.Quantity,
            "ExpectedQuantity", "ActualQuantity", "Difference");
        GridFormatHelper.ApplyColumn(dgvLines, "UnitCost", GridFormatKind.Money);
        GridFormatHelper.ApplyColumn(dgvLines, "ExpiryDate", GridFormatKind.DateDayMonthYear);   // RULE-N217
        if (dgvLines.Columns["ExpiryDate"] is { } expiryColumn) expiryColumn.DefaultCellStyle.NullValue = "—";   // سطر بلا تاريخ (فرق سالب/صنف لا ينتهي)

        dgvLines.DataSource = _linesView;

        // RULE-N254 — المعرّف الصفري (لا وجود له في قاعدة البيانات) يُعرض «—» بدل الصفر
        dgvLines.CellFormatting -= dgvLines_CellFormatting;
        dgvLines.CellFormatting += dgvLines_CellFormatting;
    }

    /// <summary>
    /// RULE-N254 (TASK-079): خلية «رقم الصنف» = <c>ProductId</c> كما جاءت من الخدمة (رقم قاعدة البيانات)؛
    /// وأي معرّف غير محفوظ بعد (<c>0</c>) لا وجود له في قاعدة البيانات فيُعرض «—» بدل الصفر (ولا يُشتق
    /// أي رقم من ترتيب الصف)؛ ويظهر المعرّف الحقيقي بعد الحفظ وإعادة التحميل.
    /// </summary>
    private void dgvLines_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        var columnName = dgvLines.Columns[e.ColumnIndex].Name;
        if (columnName != "ProductId") return;

        if (e.Value is int id && id > 0) return;   // معرّف حقيقي من قاعدة البيانات

        e.Value = "—";
        e.FormattingApplied = true;
    }

    /// <summary>يضيف سطراً واحداً إلى جدول البنود — الفرق يُحسب مرة واحدة هنا (RULE-N172).</summary>
    /// <param name="productId">رقم الصنف من قاعدة البيانات (<c>RULE-N254</c> — عمود «رقم الصنف»).</param>
    /// <param name="expiryDate">تاريخ انتهاء الدفعة — يُملأ للسطر الذي فرقه موجب فقط، ويبقى <c>null</c> للفرق السالب (<c>RULE-N217</c>).</param>
    private void _AddLineRow(int lineId, int productId, int productUnitId, string productUnitName,
        decimal expectedQuantity, decimal actualQuantity, decimal unitCost, DateTime? expiryDate = null)
    {
        var row = _linesTable.NewRow();

        row["ProductId"] = productId;
        row["LineId"] = lineId;
        row["ProductUnitId"] = productUnitId;
        row["ProductUnitName"] = productUnitName;
        row["ExpectedQuantity"] = expectedQuantity;
        row["ActualQuantity"] = actualQuantity;
        row["UnitCost"] = unitCost;
        row["ExpiryDate"] = expiryDate.HasValue ? expiryDate.Value.Date : (object)DBNull.Value;
        row["Difference"] = Math.Round(InventoryAdjustmentQuantity.SignedDelta(expectedQuantity, actualQuantity), 3);

        _linesTable.Rows.Add(row);
    }

    // ── Data Loading ───────────────────────────────────────────────────────────────

    /// <summary>RULE-N25/N26: تحميل غير متزامن مع WaitCursor واستعادته في finally.</summary>
    private async Task<bool> _LoadAdjustmentDataAsync()
    {
        if (_adjustmentId is null) return false;

        var result = await AdjustmentService.GetByIdAsync(_adjustmentId.Value);

        if (!result.IsSuccess || result.Value is null)
        {
            clsDialogs.Warning(result.Error ?? "تعذر تحميل بيانات التسوية");
            return false;
        }

        var adj = result.Value;

        // TASK-087 — كتم توليد البيان التلقائي أثناء التحميل: يبقى بيان المستند المحفوظ كما هو (نفس نمط الشاشة العامة §14.3).
        _suppressAutoNotes++;
        try
        {
            _documentStarted = true;   // المستند المحفوظ مُبتدأ — لا يُقفل بمنطق «لم تبدأ»

            // Populate header fields
            DocumentNumberHelper.ShowStored(txtAdjustmentNo, adj.AdjustmentNo);

            // الاختيار بالمفتاح لا بالنص: القائمة مُقيَّدة (DropDownList) فلا يعمل إسناد Text فيها،
            // والقائمة تحمل المخازن كاملة في المستند المحفوظ (includeInactive) فيُختار مخزن المستند حتى لو كان معطَّلاً.
            // مستند محفوظ: مربع «افتراضي» غير محدد (فلا يبقى القفل على الافتراضي) ثم يُختار مخزن المستند المحفوظ.
            chkDefaultWarehouse.Checked = false;
            cmbWarehouse.SelectedValue = adj.WarehouseId;

            // القيمة المخزّنة (byte) تُحدِّد الزر المطابق — لا يُشتق الحكم من نص الزر (RULE-N60).
            _SelectAdjustmentType(adj.AdjustmentType);

            txtReason.Text = adj.Reason ?? "";
            _isDraft = adj.Status == DraftStatus;
            _statusName = string.IsNullOrWhiteSpace(adj.StatusName) ? DocumentTextHelper.StatusText(DraftStatus) : adj.StatusName!;   // DraftStatus = Draft (RULE-019)

            // Load lines
            _CreateLinesTable();

            if (adj.Lines is { Count: > 0 })
            {
                foreach (var line in adj.Lines)
                {
                    _AddLineRow(
                        line.Id,
                        line.ProductId,
                        line.ProductUnitId,
                        line.ProductUnitName ?? "",
                        line.ExpectedQuantity,
                        line.ActualQuantity,
                        line.UnitCost,
                        line.ExpiryDate);   // RULE-N217 — يُستعاد تاريخ الدفعة فيظهر في الشبكة ويُرسل كما هو
                }
            }

            dgvLines.DataSource = _linesView;

            // TASK-087 — البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق المستند (وإلا فهو تعديل مستخدم محفوظ).
            _notesAuto = !string.IsNullOrWhiteSpace(adj.Reason)
                && string.Equals(adj.Reason.Trim(), _BuildAutoNote(), StringComparison.Ordinal);

            _ResetEntry();   // لوحة الإدخال تُصفَّر عند كل تحميل/إعادة تحميل فلا تبقى أثر صنف سابق
            _UpdateTotals();
            _ApplyDocumentState();   // RULE-N43/N44 — حالة الأزرار والحقول تتبع حالة المستند (مسودة/غيرها)

            CaptureSavedSignature();   // خطّ أساس بعد التحميل — لا سؤال فقدان كاذب (RULE-N25 · L-30)
        }
        finally
        {
            _suppressAutoNotes--;
        }

        return true;
    }

    private async Task _LoadWarehousesAsync()
    {
        // مستند محفوظ قد يكون مخزنه معطَّلاً الآن ⇒ تُقرأ القائمة كاملة (includeInactive) ليُختار مخزن المستند بمعرّفه،
        // أما المستند الجديد فيبقى على النشط فقط (القرار 2026-12-27 · RULE-N264).
        bool isSavedDocument = _adjustmentId is not null;
        var result = await WarehouseService.GetAllAsync(includeInactive: isSavedDocument);

        if (result.IsSuccess && result.Value is { Count: > 0 })
        {
            var warehouses = isSavedDocument
                ? result.Value.ToList()
                : result.Value.Where(w => w.IsActive).ToList();

            // RULE-N169/N172 — البيت الواحد: عرض «الاسم (الرقم) — افتراضي» + ربط مربع «افتراضي»
            // (تحديد وقفل القائمة على الافتراضي في المستند الجديد فقط). الاختيار في مستند محفوظ
            // تضبطه شاشة التحميل (_LoadAdjustmentDataAsync) من مخزن المستند نفسه.
            await DefaultSelectionHelper.BindWarehouseDefaultToggleAsync(
                _serviceProvider, chkDefaultWarehouse, cmbWarehouse,
                warehouses, isNewDocument: !isSavedDocument);
            return;
        }

        // فشل صامت كان يُترك المستخدم أمام قائمة فارغة بلا سبب — الرسالة العربية من الخدمة تُعرض الآن.
        clsDialogs.Warning(result.Error ?? "تعذر تحميل قائمة المستودعات");
    }

    /// <summary>
    /// أربعة أزرار نوع ظاهرة أمام العين بدلاً من القائمة المنسدلة — كل زر يُربط بخياره من البيت الواحد
    /// <see cref="InventoryAdjustmentTypeHelper"/> (القيمة الرقمية في <c>Tag</c> لا نص الزر — RULE-N60).
    /// </summary>
    private void _LoadAdjustmentTypes()
    {
        _BindTypeRadio(rbTypeAddition, InventoryAdjustmentTypeHelper.Addition);
        _BindTypeRadio(rbTypeDeduction, InventoryAdjustmentTypeHelper.Deduction);
        _BindTypeRadio(rbTypeCorrection, InventoryAdjustmentTypeHelper.Correction);
        _BindTypeRadio(rbTypeOpening, InventoryAdjustmentTypeHelper.Opening);

        lblAdjustmentTypeHint.Text = InventoryAdjustmentTypeHelper.SelectionPrompt;
    }

    /// <summary>يربط زر النوع بخياره: القيمة (byte) في <c>Tag</c> والاسم والتلميح من البيت الواحد.</summary>
    private void _BindTypeRadio(RadioButton radio, InventoryAdjustmentTypeOption option)
    {
        radio.Tag = option.Value;
        radio.Text = option.Name;
        toolTip1.SetToolTip(radio, option.Description);
    }

    /// <summary>أزرار نوع التسوية الأربعة — مصدر واحد لتعدادها في كل مواضع الشاشة.</summary>
    private RadioButton[] _TypeRadios()
        => new[] { rbTypeAddition, rbTypeDeduction, rbTypeCorrection, rbTypeOpening };

    /// <summary>نوع التسوية المحدد من الزر المحدد (قيمة <c>byte</c> من <c>Tag</c>)، أو <c>null</c> إن لم يُحدد نوع.</summary>
    private byte? SelectedAdjustmentType
    {
        get
        {
            foreach (var radio in _TypeRadios())
            {
                if (radio.Checked && radio.Tag is byte value) return value;
            }

            return null;
        }
    }

    /// <summary>تحديد زر النوع المطابق للقيمة المخزِّنة برمجياً بلا إطلاق السبب التلقائي (لتحميل مستند محفوظ).</summary>
    private void _SelectAdjustmentType(byte adjustmentType)
    {
        var target = _TypeRadios().FirstOrDefault(r => r.Tag is byte value && value == adjustmentType);

        _suppressTypeChanged = true;
        try
        {
            foreach (var radio in _TypeRadios())
                radio.Checked = ReferenceEquals(radio, target);
        }
        finally
        {
            _suppressTypeChanged = false;
        }

        var option = InventoryAdjustmentTypeHelper.Find(adjustmentType);
        lblAdjustmentTypeHint.Text = option?.Description ?? InventoryAdjustmentTypeHelper.SelectionPrompt;
        ClearAdjustmentTypeError();
    }

    /// <summary>إلغاء تحديد كل أزرار النوع (جديد/تصفير) وإعادة الإرشاد إلى نصه الافتراضي — بلا سبب تلقائي.</summary>
    private void _ClearAdjustmentTypeSelection()
    {
        _suppressTypeChanged = true;
        try
        {
            foreach (var radio in _TypeRadios())
                radio.Checked = false;
        }
        finally
        {
            _suppressTypeChanged = false;
        }

        lblAdjustmentTypeHint.Text = InventoryAdjustmentTypeHelper.SelectionPrompt;
        ClearAdjustmentTypeError();
    }

    /// <summary>
    /// تغيير نوع التسوية: يحدّث نص الإرشاد، ويعيد توليد «السبب» من سياق المستند (النوع + المخزن + عدد الأصناف)
    /// ما دام النص تلقائياً؛ والنص الذي حرّره المستخدم بنفسه لا يُلمس (TASK-087 — البيت الواحد <see cref="AutoNotesHelper"/>).
    /// ويزيل علامة «نوع التسوية مطلوب».
    /// </summary>
    private void rbType_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressTypeChanged) return;
        if (sender is not RadioButton { Checked: true } radio) return;

        var option = radio.Tag is byte value ? InventoryAdjustmentTypeHelper.Find(value) : null;
        if (option is not InventoryAdjustmentTypeOption typeOption) return;

        lblAdjustmentTypeHint.Text = typeOption.Description;
        ClearAdjustmentTypeError();

        _RefreshAutoNotes();
    }

    /// <summary>هل «نوع التسوية» مطلوب الآن؟ (مستند جديد بدأ فقط — مثل بقية حقول الرأس في RULE-N149).</summary>
    private bool _IsAdjustmentTypeRequired => _adjustmentId is null && _documentStarted;

    /// <summary>
    /// قاعدة الحقل المطلوب لمجموعة أزرار النوع: RadioButton لا يدعمها <see cref="RequiredFieldHelper"/>،
    /// فالحكم الواحد هنا (نص واحد · حقل واحد للأيقونة · الومضة من البيت الواحد <c>clsInputFeedback</c>).
    /// </summary>
    private bool _ValidateAdjustmentTypeSelected(bool flash)
    {
        if (!_IsAdjustmentTypeRequired || SelectedAdjustmentType is not null)
        {
            ClearAdjustmentTypeError();
            return true;
        }

        errorProvider.SetError(flpAdjustmentTypes, AdjustmentTypeRequiredMessage);

        if (flash)
            clsInputFeedback.ShowRejectTooltip(flpAdjustmentTypes, AdjustmentTypeRequiredMessage, toolTip1);

        return false;
    }

    /// <summary>يمسح أيقونة خطأ مجموعة النوع (تُستدعى عند الاختيار وعند تعطيل القاعدة وإعادة الضبط).</summary>
    private void ClearAdjustmentTypeError() => errorProvider.SetError(flpAdjustmentTypes, "");

    // ── البيان التلقائي (TASK-087 — البيت الواحد AutoNotesHelper · RULE-N169/RULE-N172) ──────────

    /// <summary>يكتب نص السبب برمجياً بلا اعتباره تعديلاً يدوياً (RULE-N169 — لا نص صيغة داخل الشاشة).</summary>
    private void SetReasonTextSilently(string text)
    {
        _suppressAutoNotes++;
        try
        {
            if (!string.Equals(txtReason.Text, text, StringComparison.Ordinal))
                txtReason.Text = text;
        }
        finally
        {
            _suppressAutoNotes--;
        }
    }

    /// <summary>تعديل يدوي (كتابة/حذف) ⇒ يُطفأ علم التلقائي فلا يُمحى نص المستخدم بعدها أبداً.</summary>
    private void txtReason_TextChanged(object? sender, EventArgs e)
    {
        if (_suppressAutoNotes > 0) return;
        _notesAuto = false;
    }

    /// <summary>
    /// إعادة توليد البيان التلقائي ما دام العلم فعّالاً (تغيّر نوع التسوية/المخزن/عدد الأصناف).
    /// لا توليد بعد إنشاء المستند (<c>_adjustmentId</c> موجود): رأس التسوية لا يُحدَّث في العقد بعد إنشائه
    /// (<c>CreateAsync</c> وحده)، فتوليد نصٍّ جديد هنا لا يمكن حفظه ويكون عرضاً مضلِّلاً — النص المحفوظ هو المعروض.
    /// </summary>
    private void _RefreshAutoNotes()
    {
        if (_suppressAutoNotes > 0 || !_notesAuto) return;
        if (_adjustmentId is not null) return;
        SetReasonTextSilently(_BuildAutoNote());
    }

    /// <summary>
    /// النص التلقائي المطابق لسياق المستند: النوع من <see cref="SelectedAdjustmentType"/>،
    /// والمخزن من عنصر القائمة المختار، وعدد الأصناف من جدول البنود — الصيغة في البيت الواحد
    /// <see cref="AutoNotesHelper.InventoryAdjustment"/>.
    /// </summary>
    private string _BuildAutoNote()
    {
        string? typeName = SelectedAdjustmentType is byte adjustmentType
            ? InventoryAdjustmentTypeHelper.Find(adjustmentType)?.Name
            : null;
        string? warehouseName = (cmbWarehouse.SelectedItem as WarehouseOption)?.Name;

        return AutoNotesHelper.InventoryAdjustment(typeName, warehouseName, _linesTable.Rows.Count);
    }

    /// <summary>RULE-N61 (بلا pnlSummary): شريط الإجماليات — عدد البنود + فرق الكمية + قيمة الفرق.</summary>
    private void _UpdateTotals()
    {
        decimal totalDifference = 0m;
        decimal totalValue = 0m;

        foreach (DataRow row in _linesTable.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            decimal diff = row["Difference"] is decimal d ? d : 0m;
            decimal cost = row["UnitCost"] is decimal c ? c : 0m;

            totalDifference += diff;
            totalValue += diff * cost;
        }

        lblLinesCount.Text = clsFormat.Number(_linesTable.Rows.Count);
        lblTotalsDiff.Text = clsFormat.Quantity(totalDifference);
        txtTotalsValue.Text = clsFormat.Money(Math.Abs(totalValue));

        lblEmpty.Visible = _linesTable.Rows.Count == 0;

        if (lblEmpty.Visible)
            lblEmpty.BringToFront();
    }

    /// <summary>
    /// عرض حيّ لفرق السطر الجاري (<c>SignedDelta(expected, actual)</c> من البيت الواحد
    /// <see cref="InventoryAdjustmentQuantity.SignedDelta"/> — RULE-N225/RULE-N172: لا معادلة محلية).
    /// يُستدعى من <c>TextChanged</c> لحقلَي الكمية ومن التصفير/التعبئة/الافتراضات؛ إن كان أحد الحقلين
    /// فارغاً أو غير صالح للقراءة يُعرض «—» بلا رسالة ولا استثناء. لا يمسّ إجماليات السطور المضافة.
    /// </summary>
    private void _UpdateEntryDiffPreview()
    {
        if (!clsFormat.TryParseQuantity(txtEntryExpected.Text, out decimal expectedQuantity)
            || !clsFormat.TryParseQuantity(txtEntryActual.Text, out decimal actualQuantity))
        {
            txtEntryDiff.Text = "—";
            return;
        }

        decimal delta = Math.Round(
            InventoryAdjustmentQuantity.SignedDelta(expectedQuantity, actualQuantity), 3);
        txtEntryDiff.Text = clsFormat.Quantity(delta);
    }

    /// <summary>
    /// RULE-N43/RULE-N44/N150 — آلة حالة واحدة تُستدعى بعد كل انتقال (تحميل · إنشاء · حفظ · ترحيل · تحديث):
    /// قبل بدء المستند («وضع العرض») كل شيء معطّل عدا «🆕 جديد» (RULE-N149)، وبعده الحقول والبنود
    /// قابلة للتعديل على مستند جديد أو مسودة فقط، والرأس لا يُعدَّل بعد إنشائه
    /// لأن العقد لا يعرّض <c>UpdateAsync</c> (تعديل الرأس بعد الحفظ لا يُحفظ ⇒ يُقفل بدل أن يُضيع صامتاً).
    /// </summary>
    private bool _CanEditLines()
        => _documentStarted && (_adjustmentId is null || _isDraft);

    private void _ApplyDocumentState()
    {
        bool isNewDocument = _adjustmentId is null;
        bool fieldsEnabled = isNewDocument && _documentStarted;   // RULE-N149 — وضع العرض قبل «🆕 جديد»
        bool canEditLines = _CanEditLines();

        // RULE-N169/N172 — الحكم الواحد لتفعيل القائمة ومربع «افتراضي»: القائمة معطّلة متى كان المربع محدداً.
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultWarehouse, cmbWarehouse, fieldsEnabled);
        foreach (var typeRadio in _TypeRadios())
            typeRadio.Enabled = fieldsEnabled;   // RULE-N43/N154 — مظهر التعطيل يوصِّله الثيم لكل زر
        if (!_IsAdjustmentTypeRequired) ClearAdjustmentTypeError();
        txtReason.Enabled = fieldsEnabled;

        // D-08 — رقم التسوية قابل للتعديل في «جديد» بعد بدء المستند فقط؛
        // وقبل البدء/المحفوظ للقراءة فقط.
        DocumentNumberHelper.SetEditable(txtAdjustmentNo, fieldsEnabled);

        pnlLineEntry.Enabled = canEditLines;
        _SyncEntryUnitEnabled();   // الوحدة تُتاح فقط بعد اختيار صنف (وبقية الحقول معطّلة حتى «جديد»)
        btnAddLine.Enabled = canEditLines;
        dgvLines.Enabled = _documentStarted || !isNewDocument;   // الشبكة معطّلة في «وضع العرض» قبل «جديد» فقط

        btnSaveDraft.Enabled = canEditLines;
        btnPost.Enabled = _isDraft && _adjustmentId.HasValue;
        btnNew.Enabled = true;

        _ApplyExpiryFieldState();                // RULE-N217 — إتاحة تاريخ الانتهاء تتبع «الصنف ينتهي؟» وحده
        AcceptButton = _PrimaryActionButton();   // RULE-N147 — الزر الافتراضي يتبع حالة المستند
        _UpdateModeHeader();
    }

    /// <summary>
    /// هل اختار المستخدم «نعم» في «هل ينتهي؟» لصنف مسجّل «ينتهي؟ = نعم»؟ — حكم واحد يُستهلك في
    /// تفعيل حقل التاريخ وإسناد تاريخ السطر (<c>RULE-N217</c>).
    /// </summary>
    private bool IsExpirySelected
        => _pickedProductTracksExpiry && cmbExpiryChoice.SelectedIndex == ExpiryChoiceYesIndex;

    /// <summary>
    /// ضبط اختيار «هل ينتهي؟» من مكان واحد ثم تطبيق حالة الحقلين: «نعم» للصنف المسجّل «ينتهي؟ = نعم»
    /// فقط، وغير ذلك «لا» (الافتراضي) — تحت الحارس كي لا تتكرر دورة الحدث.
    /// </summary>
    private void _SetExpiryChoice(bool yes)
    {
        _suppressExpiryChoice = true;
        try
        {
            cmbExpiryChoice.SelectedIndex = yes && _pickedProductTracksExpiry
                ? ExpiryChoiceYesIndex
                : ExpiryChoiceNoIndex;
        }
        finally
        {
            _suppressExpiryChoice = false;
        }

        _ApplyExpiryFieldState();
    }

    /// <summary>
    /// RULE-N217 (`TASK-053`/`TASK-055`) — الموضع **الوحيد** الذي يقرّر إتاحة «هل ينتهي؟» وتاريخ الانتهاء:
    /// يُتاح لكل صنف مسجّل «ينتهي؟ = نعم» — بلا اعتماد على نوع التسوية، لأن اتجاه الحركة
    /// (<c>actual − expected</c>) لا يُعرف إلا بعد إدخال الكميتين، والحكم على السطر في موضع الإضافة.
    /// العنوانان وحقل التاريخ تبقى ظاهرة دائماً (لا تُخفى)، وحقل التاريخ يُفعَّل فقط عند اختيار «نعم»؛
    /// وعند تعذّر الإدخال يُجبر الاختيار على «لا» تحت الحارس.
    /// </summary>
    private void _ApplyExpiryFieldState()
    {
        // RULE-N149 — لا يُفتح حقل الانتهاء والرأس/المستند مقفل (قبل بدء المستند أو بعد الترحيل/الإلغاء).
        bool canEnterExpiry = _CanEditLines() && _pickedProductTracksExpiry;

        if (!canEnterExpiry && cmbExpiryChoice.SelectedIndex != ExpiryChoiceNoIndex)
        {
            _suppressExpiryChoice = true;
            try
            {
                cmbExpiryChoice.SelectedIndex = ExpiryChoiceNoIndex;
            }
            finally
            {
                _suppressExpiryChoice = false;
            }
        }

        lblExpiryCaption.Enabled = canEnterExpiry;
        lblExpiryChoiceCaption.Enabled = canEnterExpiry;
        cmbExpiryChoice.Enabled = canEnterExpiry;
        dtpExpiry.Enabled = canEnterExpiry && cmbExpiryChoice.SelectedIndex == ExpiryChoiceYesIndex;
    }

    /// <summary>
    /// RULE-N153 + RULE-N217 — Enter في «هل ينتهي؟»: القائمة المنسدلة المفتوحة تملك Enter (تثبيت العنصر
    /// وإغلاق القائمة)، وإن كانت مغلقة فلا يصل الأمر إلى زر الحفظ/الترحيل:
    /// «نعم» ⇒ التركيز على تاريخ الانتهاء، و«لا» ⇒ نفس الخطوة التالية التي ينفّذها Enter على حقل التاريخ
    /// في هذه الشاشة (تنقّل الحقول — بلا استدعاء لـ«إضافة صنف» ولا لزر الحفظ/الترحيل).
    /// </summary>
    private void cmbExpiryChoice_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        if (cmbExpiryChoice.DroppedDown) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        if (IsExpirySelected)
        {
            dtpExpiry.Focus();
            return;
        }

        // حقل التاريخ معطَّل حين «لا» ⇒ SelectNextControl من النموذج يتجاوزه إلى العنصر التالي — بلا أي منطق حفظ/إضافة.
        FindForm()?.SelectNextControl(dtpExpiry, true, true, true, true);
    }

    /// <summary>RULE-N44 — مؤشر الوضع: وضع العرض / جديد / مسودة رقم … / حالة أخرى للقراءة فقط.</summary>
    private void _UpdateModeHeader()
    {
        string documentNo = string.IsNullOrWhiteSpace(txtAdjustmentNo.Text)
            ? string.Empty
            : $" رقم {txtAdjustmentNo.Text.Trim()}";

        if (_adjustmentId is null)
        {
            lblMode.Text = _documentStarted ? "تسوية مخزون جديدة" : "وضع العرض";
            return;
        }

        lblMode.Text = _isDraft
            ? $"تسوية مخزون — مسودة{documentNo}"
            : $"تسوية مخزون — {_statusName}{documentNo} (للقراءة فقط)";
    }

    /// <summary>هل يوجد سطر لم يُرسل إلى الخدمة بعد؟ (يُحدَّد بـ<c>LineId = 0</c>).</summary>
    private bool _HasPendingLines()
        => _linesTable.Rows.Cast<DataRow>()
            .Any(r => r.RowState != DataRowState.Deleted
                      && (r["LineId"] is not int lineId || lineId <= 0));

    // ── حارس الإغلاق مع بيانات غير محفوظة (RULE-N25 · L-30 · البيت الواحد UnsavedChangesHelper) ──

    /// <summary>
    /// بصمة نصية مختصرة لكل ما قد يفقده المستخدم عند الإغلاق (رأس التسوية + البنود + حقول لوحة الإدخال) —
    /// **لا تشمل رقم المستند** لأنه يُملأ لا-متزامن عند «🆕 جديد» فيولّد «متسخاً» كاذباً (L-30).
    /// </summary>
    private string BuildDraftSignature()
    {
        var sb = new StringBuilder();
        sb.Append(cmbWarehouse.SelectedValue?.ToString() ?? string.Empty).Append('|')
          .Append(SelectedAdjustmentType?.ToString() ?? string.Empty).Append('|')
          .Append(txtReason.Text.Trim()).Append('|')
          .Append(cmbExpiryChoice.SelectedIndex).Append('|')
          .Append(dtpExpiry.Value.Date.ToString("yyyyMMdd")).Append('|')
          .Append(_pickedUnit?.Id.ToString() ?? string.Empty).Append('|')
          .Append(txtEntryProduct.Text).Append('|')
          .Append(txtEntryExpected.Text).Append('|')
          .Append(txtEntryActual.Text).Append('|')
          .Append(txtEntryUnitCost.Text);

        foreach (DataRow row in _linesTable.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;

            string expected = row["ExpectedQuantity"] is decimal e
                ? e.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            string actual = row["ActualQuantity"] is decimal a
                ? a.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            string cost = row["UnitCost"] is decimal c
                ? c.ToString(System.Globalization.CultureInfo.InvariantCulture)
                : string.Empty;
            string expiry = row["ExpiryDate"] is DateTime d ? d.Date.ToString("yyyyMMdd") : string.Empty;

            sb.Append("||")
              .Append(row["ProductUnitId"]).Append('|')
              .Append(expected).Append('|')
              .Append(actual).Append('|')
              .Append(cost).Append('|')
              .Append(expiry);
        }

        return sb.ToString();
    }

    /// <summary>يحفظ البصمة الحالية خطَّ أساس: يُستدعى بعد كل تحميل/جديد/حفظ/ترحيل ناجح (RULE-N25 · L-30).</summary>
    private void CaptureSavedSignature() => _savedSignature = BuildDraftSignature();

    /// <summary>هل يوجد ما يُفقد عند الإغلاق؟ (مستند قابل للتعديل + تعديل غير محفوظ أو إدخال قيد التحرير).</summary>
    private bool HasUnsavedChanges()
        => _CanEditLines()
            && (_pickedUnit is not null
                || !string.IsNullOrWhiteSpace(txtEntryProduct.Text)
                // القيمة الافتراضية للكمية (1) ليست إدخالاً — تُقارن بالنص الافتراضي لا بـ«غير فارغ» فلا «تغيير» كاذب بعد «جديد».
                || !string.Equals(txtEntryExpected.Text, DefaultEntryQuantityText, StringComparison.Ordinal)
                || !string.Equals(txtEntryActual.Text, DefaultEntryQuantityText, StringComparison.Ordinal)
                || !string.IsNullOrWhiteSpace(txtEntryUnitCost.Text)
                || !string.Equals(BuildDraftSignature(), _savedSignature, StringComparison.Ordinal));

    // ── Actions ────────────────────────────────────────────────────────────────────

    /// <summary>
    /// الزر الأساسي لـ <c>Enter</c> (RULE-N147): قبل بدء المستند («وضع العرض») هو «🆕 جديد»،
    /// والمستند لا يُرحَّل قبل حفظ مسودته، فالزر الأساسي هو «حفظ مسودة» قبل الحفظ و«ترحيل»
    /// بعد وجود مسودة — ويُعاد <c>null</c> عندما يكون التركيز داخل شبكة البنود حتى يبقى
    /// <c>Enter</c> فيها تنقّلاً بين السطور (RULE-N40) ولا يُرحِّل المستند أثناء مراجعة السطور (سلامة المخزون — §2.7).
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvLines.ContainsFocus) return null;

        if (!_documentStarted) return btnNew;   // وضع العرض: Enter = «جديد» (RULE-N147)

        if (_isDraft && _adjustmentId.HasValue) return btnPost;

        // مستند جديد أو مسودة ⇒ «حفظ مسودة»؛ ومستند مرحّل/ملغي للقراءة فقط ⇒ لا زر أساسي.
        return _adjustmentId is null || _isDraft ? btnSaveDraft : null;
    }

    // ── New Document (🆕 جديد — F2) ──────────────────────────────────────────────────

    /// <summary>
    /// «🆕 جديد» (F2): هنا فقط يبدأ المستند فعلياً — تُفتح الحقول، ويُصفَّر المستند،
    /// ويُحمَّل الرقم التالي من التسلسل بلا استهلاك (PeekNext) في حقل قابل للتعديل (D-08 · RULE-N149).
    /// </summary>
    private void btnNew_Click(object sender, EventArgs e)
    {
        try
        {
            if (_HasPendingLines()
                && !clsDialogs.Confirm("لديك بنود غير محفوظة — بدء تسوية جديدة سيُهملها. هل تريد المتابعة؟"))
            {
                return;
            }

            _documentStarted = true;   // بدء المستند فعلياً — هنا فقط تُفتح الحقول ويُحمَّل الرقم التالي
            _adjustmentId = null;
            _isDraft = false;
            _statusName = DocumentTextHelper.StatusText(DraftStatus);   // DraftStatus = Draft (RULE-019)

            // تفريغ البنود والرأس — نفس منطق التهيئة القائم.
            _CreateLinesTable();
            dgvLines.DataSource = _linesView;
            txtAdjustmentNo.Clear();
            // RULE-N169/N172 — حالة «مستند جديد» لمربع «افتراضي» وقائمة المخزن من البيت الواحد:
            // افتراضي نشط ⇒ المربع محدد والقائمة معطّلة عليه؛ وإلا ⇒ المربع غير محدد والقائمة مفعّلة على أول نشط
            // (ويُعاد الضبط بعد أن ألغى المستخدم المربع وقلب على «جديد»، فلا يبقى التصفير بلا افتراضي).
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultWarehouse);
            _ClearAdjustmentTypeSelection();
            // TASK-087 — «جديد»: البيان تلقائي من جديد (لا تعديل مستخدم سابق).
            SetReasonTextSilently(string.Empty);
            _notesAuto = true;
            _ResetEntry();
            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);
            _UpdateTotals();

            // D-08 — الرقم التالي بلا استهلاك (PeekNext) في حقل قابل للتعديل.
            DocumentNumberHelper.SetEditable(txtAdjustmentNo, true);
            _ = DocumentNumberHelper.LoadNextAsync(txtAdjustmentNo, DocumentSequenceService, DocumentSequenceKeys.InventoryAdjustment);

            _ApplyDocumentState();
            txtAdjustmentNo.Focus();
            txtAdjustmentNo.SelectAll();
            CaptureSavedSignature();   // خطّ أساس للمستند الجديد بعد «جديد» (RULE-N25 · L-30)
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر بدء تسوية مخزون جديدة");
            clsDialogs.Error("تعذر بدء تسوية جديدة. يرجى إعادة المحاولة.");
        }
    }

    // ── Add Line (المسار الوحيد لبنود التسوية) ──────────────────────────────────────

    /// <summary>
    /// فتح منتقي الأصناف القائم <c>frmProductSelection</c> (نفس نمط <c>frmOpeningStock</c>) — يُستدعى من
    /// البيت الواحد <see cref="ProductEntryHelper"/> عند Enter على حقل باركود فارغ أو باركود غير مسجّل.
    /// لا يُضاف السطر هنا: يُملأ الصنف والوحدة والتكلفة الافتراضية، ثم «إضافة صنف» يقرأ الكميات ويضيف السطر.
    /// </summary>
    private async Task OpenProductSelectionAsync()
    {
        // الحارس الثاني (قرار المالك 2026-12-23): بلا مستودع محدد لا يُفتح منتقي الأصناف —
        // إشعار عربي واحد من البيت الواحد + التركيز يعود إلى cmbWarehouse.
        if (!DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse)) return;

        var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();

        // المتاح الحقيقي من المستودع المحدد في رأس التسوية.
        if (cmbWarehouse.SelectedValue is short warehouseId && warehouseId > 0)
            dialog.WarehouseId = warehouseId;

        // تسوية المخزون قد تُنشئ رصيداً — تأكيد الرصيد الصفري غير منطبق (قرار المالك 2026-12-23).
        dialog.ConfirmZeroStock = false;

        // RULE-N268 — الكائن المحمَّل والوحدة المختارة يصلان عبر DataBack قبل الإغلاق فيُستهلكان بلا إعادة قراءة.
        ProductDto? picked = null;
        ProductUnitDto? pickedUnit = null;
        dialog.DataBack += (_, d) => { picked = d.Product; pickedUnit = d.Unit; };

        if (dialog.ShowDialog(this) != DialogResult.OK || picked is null)
            return;

        await ApplyPickedProductAsync(picked, pickedUnit);
    }

    /// <summary>
    /// تجهيز الصنف المختار — المسار الواحد لكلٍّ من منتقي الأصناف والباركود الممسوح (RULE-N169/N172):
    /// الوحدة المختارة (أو الأساسية) + التكلفة + الكمية المتوقعة من الرصيد + «هل ينتهي؟» ثم التركيز على الفعلية.
    /// </summary>
    private async Task ApplyPickedProductAsync(ProductDto product, ProductUnitDto? pickedUnit)
    {
        Cursor = Cursors.WaitCursor;

        try
        {
            // وحدات الصنف تُقرأ مرة واحدة لملء cmbEntryUnit (اختيار الوحدة — قرار المالك 2026-12-27)؛
            // إن تعذّرت القراءة ومعنا وحدة مختارة/ممسوحة من المنتقي نُكمل بها وحدها (لا نُسقط اختيار المستخدم).
            var units = await _GetProductUnitsAsync(product.Id);
            if (units.Count == 0)
            {
                if (pickedUnit is null)
                {
                    clsDialogs.Warning("تعذر تحديد وحدة هذا الصنف. يرجى اختيار صنف له وحدة معرَّفة.");
                    txtBarcodeEntry.Clear();
                    txtBarcodeEntry.Focus();
                    return;
                }

                units.Add(pickedUnit);
            }

            // الافتراضي: وحدة المنتقي/الباركود إن وُجدت في السلّم، وإلا الوحدة الأساسية، وإلا الأولى.
            var unit = (pickedUnit is not null ? units.FirstOrDefault(u => u.Id == pickedUnit.Id) : null)
                       ?? units.FirstOrDefault(u => u.IsBaseUnit)
                       ?? units[0];

            if (_HasLineFor(unit.Id))
            {
                clsDialogs.Warning("هذا الصنف مضاف مسبقاً في بنود هذه التسوية.");
                txtBarcodeEntry.Clear();
                txtBarcodeEntry.Focus();
                return;
            }

            _pickedProductNameOnly = product.Name;
            _pickedProductTracksExpiry = product.TrackExpiry;   // RULE-N217 — «ينتهي؟» من نفس كائن المنتقي (بلا نداء إضافي)
            _BindEntryUnits(units, unit);                       // قائمة الوحدات + الافتراضي (بلا إطلاق معالج التغيير)
            _ApplyPickedUnit(unit);                             // الوحدة + نص العرض + رقم الصنف + باركود الوحدة (FU12 — لا يُفرَّغ الباركود بعده)

            txtEntryUnitCost.Text = PriceOptionHelper.FormatPrice(unit.CostPrice);
            await _FillExpectedQuantityAsync(product.Id, unit);   // RULE-N225 — «المتوقع» = الرصيد المسجّل في المخزن المختار
            _SetExpiryChoice(false);                             // RULE-N217 — يبدأ «لا» لكل صنف جديد (لا يبقى «نعم» من صنف سابق)
            dtpExpiry.Value = DateTime.Today;                   // RULE-N217 — لا يورث تاريخ صنف/سطر سابق
            // قرار المالك 2026-12-27: بعد اختيار الصنف ينتقل التركيز مباشرةً إلى «الكمية الفعلية» — «المتوقعة»
            // مُلئت آلياً من الرصيد و«الفعلية» بدأت مساوية لها، فيكتب المستخدم الفعلية وحده ثم Enter.
            txtEntryActual.Focus();
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// تعيين الوحدة المختارة وحده في مكان واحد (<c>RULE-N169</c>/<c>RULE-N172</c>) — للمسارين:
    /// اختيار الصنف (منتقي/باركود) وتغيير الوحدة من <c>cmbEntryUnit</c>:
    /// <c>_pickedUnit</c> + اسم البند في الشبكة + نص العرض «الاسم — الوحدة»
    /// (FU12 — قرار المالك 2026-12-27: رقم الصنف من قاعدة البيانات صار له حقل صريح
    /// <c>txtEntryProductId</c> — <c>RULE-N254</c>/<c>L-05</c> — فلا يُكرَّر داخل النص)
    /// + باركود الوحدة المختارة في حقل الباركود (أو يُفرَّغ إن كانت بلا باركود — ملاحظة المالك FU12).
    /// </summary>
    private void _ApplyPickedUnit(ProductUnitDto unit)
    {
        _pickedUnit = unit;
        _pickedProductName = $"{_pickedProductNameOnly} — {unit.UnitName}";
        txtEntryProduct.Text = _pickedProductName;
        txtEntryProductId.Text = unit.ProductId > 0 ? unit.ProductId.ToString() : string.Empty;   // FU12 — رقم الصنف من قاعدة البيانات (L-05)
        txtBarcodeEntry.Text = unit.Barcode?.Trim() ?? string.Empty;   // FU12 — باركود الوحدة المختارة يُعبَّأ (أو يُفرَّغ إن لا باركود)
        _SyncEntryUnitEnabled();
    }

    /// <summary>تفعيل <c>cmbEntryUnit</c> تابع لوجود صنف مختار (والحاوية <c>pnlLineEntry.Enabled</c> تبقى لآلة حالة المستند).</summary>
    private void _SyncEntryUnitEnabled() => cmbEntryUnit.Enabled = _pickedUnit is not null;

    /// <summary>
    /// ربط وحدات الصنف في <c>cmbEntryUnit</c> وتحديد الوحدة الافتراضية — تحت حارس إعادة الدخول
    /// فلا يُطلق معالج التغيير أثناء الربط (<c>RULE-N192</c> — <c>DisplayMember</c>/<c>ValueMember</c> من الـDTO).
    /// </summary>
    private void _BindEntryUnits(List<ProductUnitDto> units, ProductUnitDto selected)
    {
        _suppressUnitChanged = true;
        try
        {
            cmbEntryUnit.DisplayMember = "UnitName";
            cmbEntryUnit.ValueMember = "Id";
            cmbEntryUnit.DataSource = new List<ProductUnitDto>(units);
            cmbEntryUnit.SelectedValue = selected.Id;
        }
        finally
        {
            _suppressUnitChanged = false;
        }
    }

    /// <summary>
    /// قرار المالك 2026-12-27 — تغيير الوحدة من <c>cmbEntryUnit</c>: (1) الوحدة + اسم البند + نص العرض
    /// (2) تكلفة الوحدة من سعر الوحدة (3) إعادة حساب «الكمية المتوقعة» من الرصيد بالوحدة الجديدة مع مزامنة
    /// «الفعلية = المتوقعة» (<c>RULE-N207</c> — الرصيد بالوحدة الأساسية ÷ معامل التحويل) (4) إعادة تطبيق حالة
    /// حقلي الانتهاء كما هي (اختيار «هل ينتهي؟» لا يتغير بتغيير الوحدة لنفس الصنف).
    /// «منع التكرار» يبقى في <c>btnAddLine_Click</c> وحده (<c>_HasLineFor</c>) — لا قاعدة جديدة هنا.
    /// </summary>
    private async void cmbEntryUnit_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressUnitChanged) return;
        if (cmbEntryUnit.SelectedItem is not ProductUnitDto unit) return;

        try
        {
            _ApplyPickedUnit(unit);
            txtEntryUnitCost.Text = PriceOptionHelper.FormatPrice(unit.CostPrice);
            await _FillExpectedQuantityAsync(unit.ProductId, unit);
            _ApplyExpiryFieldState();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تغيير وحدة الصنف المختار في تسوية المخزون");
            clsDialogs.Error("تعذر تحديث بيانات الوحدة المختارة. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// RULE-N225 — «الكمية المتوقعة» هي الرصيد المسجّل للصنف في المستودع المختار <b>قبل</b> التسوية
    /// (لا صفر مُخترع ولا إدخال يدوي أعمى): تُقرأ من أرصدة المخزن بنفس عقد المخزون الذي يعرضه منتقي الأصناف
    /// (<see cref="IInventoryDesktopService.GetStockByWarehouseAsync"/>) وتُحوَّل من الوحدة الأساسية إلى وحدة
    /// السطر المختارة بـ<see cref="ProductUnitDto.ConversionFactor"/> (<c>RULE-N207</c> — الرصيد مخزَّن بالأساسية).
    /// عند تعذّر القراءة يبقى الحقلان على الصفر المحايد (لا فارغَين — قرار المالك 2026-12-27) بلا حجب ويُسجَّل السبب فقط.
    /// </summary>
    private async Task _FillExpectedQuantityAsync(int productId, ProductUnitDto unit)
    {
        // قرار المالك 2026-12-27: حقول الكمية لا تُترك فارغة أبداً — صفر محايد حتى يُقرأ الرصيد (يُستبدل أدناه).
        // الكتابة بمنسّق الإدخال 0.### (ثلاث منازل — RULE-002) فلا يُقرَّب الرصيد المخزَّن decimal(18,3) عند الحفظ.
        txtEntryExpected.Text = PriceOptionHelper.FormatPrice(0m);
        txtEntryActual.Text = PriceOptionHelper.FormatPrice(0m);
        _UpdateEntryDiffPreview();

        if (cmbWarehouse.SelectedValue is not short warehouseId || warehouseId <= 0) return;

        var result = await InventoryService.GetStockByWarehouseAsync(warehouseId);

        if (!result.IsSuccess || result.Value is null)
        {
            Log.Warning("تعذر قراءة رصيد المخزن {WarehouseId} لملء الكمية المتوقعة: {Error}", warehouseId, result.Error);
            return;
        }

        decimal baseQuantity = result.Value.FirstOrDefault(s => s.ProductId == productId)?.Quantity ?? 0m;
        decimal factor = unit.ConversionFactor > 0m ? unit.ConversionFactor : 1m;

        string expectedText = PriceOptionHelper.FormatPrice(baseQuantity / factor);
        txtEntryExpected.Text = expectedText;

        // RULE-N206/N225 — سلامة المخزون: «الفعلية» تبدأ مساوية لـ«المتوقعة» (فرق صفري مقصود لا يُنشئ حركة)،
        // فلا تبقى القيمة الافتراضية «1» أمام رصيد 240 فتُنتج فرقاً ضخماً غير مقصود بضغطة «إضافة صنف»،
        // ويبقى المستخدم قادراً على كتابة الكمية الفعلية (والتركيز عليها بعد الاختيار).
        txtEntryActual.Text = expectedText;
        _UpdateEntryDiffPreview();
    }

    /// <summary>
    /// 「إضافة صنف」 — يقرأ الكميتين بـ<c>clsFormat.TryParseQuantity</c> والتكلفة بـ<c>clsFormat.TryParseMoney</c>،
    /// يرفض الكمية غير الرقمية وبلا قيمة موجبة، ثم يضيف السطر إلى جدول البنود ويعيد حساب الإجماليات.
    /// رفض «الفرق حسب نوع التسوية» يبقى في الخدمة وحدها (RULE-N167/RULE-N172) وتُعرض رسالتها العربية.
    /// </summary>
    private void btnAddLine_Click(object sender, EventArgs e)
    {
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);   // RULE-N183 — إعادة الضبط تمسح علامات الحقول المطلوبة مع أيقوناتها

        var pickedUnit = _pickedUnit;

        if (pickedUnit is null)
        {
            clsDialogs.Warning("يرجى اختيار الصنف أولاً.");
            txtBarcodeEntry.Focus();
            return;
        }

        if (!clsFormat.TryParseQuantity(txtEntryExpected.Text, out decimal expectedQuantity)
            || !clsFormat.TryParseQuantity(txtEntryActual.Text, out decimal actualQuantity))
        {
            const string quantityMessage = "الكمية غير صحيحة — أدخل أرقاماً صالحة في الكمية المتوقعة والفعلية";

            errorProvider.SetError(txtEntryActual, quantityMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryActual, quantityMessage, toolTip1);
            clsDialogs.Warning(quantityMessage);
            txtEntryActual.Focus();
            return;
        }

        if (expectedQuantity < 0m || actualQuantity < 0m)
        {
            const string negativeMessage = "الكمية لا يمكن أن تكون سالبة";

            errorProvider.SetError(txtEntryActual, negativeMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryActual, negativeMessage, toolTip1);
            clsDialogs.Warning(negativeMessage);
            return;
        }

        if (expectedQuantity == 0m && actualQuantity == 0m)
        {
            const string zeroMessage = "الكمية يجب أن تكون أكبر من صفر";

            errorProvider.SetError(txtEntryExpected, zeroMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryExpected, zeroMessage, toolTip1);
            clsDialogs.Warning(zeroMessage);
            txtEntryExpected.Focus();
            return;
        }

        if (expectedQuantity == actualQuantity)
        {
            const string sameMessage = "الكمية الفعلية مساوية للمتوقعة — لا يوجد فرق يُسوّى";

            errorProvider.SetError(txtEntryActual, sameMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryActual, sameMessage, toolTip1);
            clsDialogs.Warning(sameMessage);
            txtEntryActual.Focus();
            return;
        }

        decimal unitCost = 0m;

        if (!string.IsNullOrWhiteSpace(txtEntryUnitCost.Text)
            && !clsFormat.TryParseMoney(txtEntryUnitCost.Text, out unitCost))
        {
            const string costMessage = "تكلفة الوحدة غير صحيحة — أدخل رقماً صالحاً";

            errorProvider.SetError(txtEntryUnitCost, costMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryUnitCost, costMessage, toolTip1);
            clsDialogs.Warning(costMessage);
            txtEntryUnitCost.Focus();
            return;
        }

        if (unitCost < 0m)
        {
            const string negativeCostMessage = "تكلفة الوحدة لا يمكن أن تكون سالبة";

            errorProvider.SetError(txtEntryUnitCost, negativeCostMessage);
            clsInputFeedback.ShowRejectTooltip(txtEntryUnitCost, negativeCostMessage, toolTip1);
            clsDialogs.Warning(negativeCostMessage);
            txtEntryUnitCost.Focus();
            return;
        }

        if (_HasLineFor(pickedUnit.Id))
        {
            clsDialogs.Warning("هذا الصنف مضاف مسبقاً في بنود هذه التسوية.");
            return;
        }

        // RULE-N217 (`TASK-055`): تاريخ الانتهاء يُطلب للسطر الذي فرقه موجب (زيادة) وللصنف المسجّل «ينتهي؟ = نعم» —
        // بغض النظر عن نوع التسوية، والقانون من البيت الواحد InventoryAdjustmentQuantity.SignedDelta.
        DateTime? expiryDate = null;
        bool isIncrease = InventoryAdjustmentQuantity.SignedDelta(expectedQuantity, actualQuantity) > 0m;

        if (isIncrease)
        {
            if (_pickedProductTracksExpiry && !IsExpirySelected)
            {
                clsDialogs.Warning("تاريخ انتهاء الصلاحية مطلوب لهذا الصنف — الصنف مسجّل أنه ينتهي.");
                cmbExpiryChoice.Focus();
                return;
            }

            if (IsExpirySelected)
                expiryDate = dtpExpiry.Value.Date;
        }

        _AddLineRow(0, pickedUnit.ProductId, pickedUnit.Id, _pickedProductName, expectedQuantity, actualQuantity, unitCost, expiryDate);

        _ResetEntry();
        _UpdateTotals();
        _RefreshAutoNotes();   // TASK-087 — تغيّر عدد الأصناف ⇒ إعادة توليد السبب التلقائي (ما دام تلقائياً)
        _ApplyDocumentState();
    }

    /// <summary>تفريغ حقل الإدخال بعد إضافة السطر وإعادة التركيز إلى حقل باركود الصنف.</summary>
    private void _ResetEntry()
    {
        _pickedUnit = null;
        _pickedProductName = string.Empty;
        _pickedProductNameOnly = string.Empty;
        _pickedProductTracksExpiry = false;

        // قرار المالك 2026-12-27 — تُفرَّغ قائمة الوحدات وتُعطَّل حتى يُختار صنف جديد (تحت حارس التغيير).
        _suppressUnitChanged = true;
        try
        {
            cmbEntryUnit.DataSource = null;
        }
        finally
        {
            _suppressUnitChanged = false;
        }
        _SyncEntryUnitEnabled();

        txtBarcodeEntry.Clear();
        txtEntryProduct.Text = string.Empty;
        txtEntryProductId.Text = string.Empty;   // FU12 — رقم الصنف يُفرَّغ مع بقية حقول الإدخال
        // قرار المالك 2026-12-27: حقول الكمية لا تُترك فارغة أبداً — افتراضي 1 بصيغة البيت الواحد clsFormat.
        txtEntryExpected.Text = DefaultEntryQuantityText;
        txtEntryActual.Text = DefaultEntryQuantityText;
        txtEntryUnitCost.Clear();

        // RULE-N217 — «هل ينتهي؟» وتاريخ الانتهاء لكل سطر: يُفرَّغان مع بقية حقول الإدخال ويُعطَّلان
        // حتى يُختار صنف مسجّل «ينتهي؟ = نعم» (الاختيار «لا» تحت الحارس ثم تطبيق حالة الحقلين).
        _SetExpiryChoice(false);
        dtpExpiry.Value = DateTime.Today;   // لا يورث تاريخ سطر سابق — RULE-N217

        errorProvider.SetError(txtEntryExpected, "");
        errorProvider.SetError(txtEntryActual, "");
        errorProvider.SetError(txtEntryUnitCost, "");

        _UpdateEntryDiffPreview();

        txtBarcodeEntry.Focus();
    }

    /// <summary>
    /// يضمن ألا يبقى حقل كمية فارغاً عند فتح الشاشة (مستند جديد قبل «جديد» أو مستند محفوظ) —
    /// الافتراضي <see cref="DefaultEntryQuantity"/> فلا تُستقبل الشاشة بحقل فارغ (قرار المالك 2026-12-27).
    /// </summary>
    private void _EnsureQuantityDefaults()
    {
        if (string.IsNullOrWhiteSpace(txtEntryExpected.Text))
            txtEntryExpected.Text = DefaultEntryQuantityText;

        if (string.IsNullOrWhiteSpace(txtEntryActual.Text))
            txtEntryActual.Text = DefaultEntryQuantityText;

        _UpdateEntryDiffPreview();
    }

    /// <summary>هل وحدة الصنف هذه موجودة في البنود أصلاً؟ (حارس تكرار قبل الإضافة).</summary>
    private bool _HasLineFor(int productUnitId)
        => _linesTable.Rows.Cast<DataRow>()
            .Any(r => r.RowState != DataRowState.Deleted
                      && r["ProductUnitId"] is int existing && existing == productUnitId);

    /// <summary>
    /// وحدات الصنف — تُقرأ من عقد الأصناف القائم (لا حساب محلي — <c>RULE-N169</c>) لملء <c>cmbEntryUnit</c>:
    /// سلّم كامل (كل وحدة بمعامل تحويلها وسعر تكلفتها وباركودها)؛ فشل القراءة ⇒ قائمة فارغة ويُسجَّل السبب.
    /// </summary>
    private async Task<List<ProductUnitDto>> _GetProductUnitsAsync(int productId)
    {
        var result = await ProductService.GetProductUnitsAsync(productId);

        if (!result.IsSuccess || result.Value is not { Count: > 0 } units)
        {
            Log.Warning("تعذر تحميل وحدات الصنف {ProductId}: {Error}", productId, result.Error);
            return new List<ProductUnitDto>();
        }

        return units.ToList();
    }

    // ── Save / Post ───────────────────────────────────────────────────────────────

    /// <summary>RULE-N25/N26: حفظ المسودة — معالج async مع try/catch و WaitCursor.</summary>
    private async Task _SaveDraftAsync()
    {
        if (!_documentStarted) return;   // RULE-N149 — لا حفظ قبل بدء المستند من «🆕 جديد»
        if (!_ValidateBeforeSave()) return;

        Cursor = Cursors.WaitCursor;
        btnSaveDraft.Enabled = false;
        btnNew.Enabled = false;

        try
        {
            await _EnsureSavedAsync(showSuccess: true);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر حفظ مسودة تسوية المخزون");
            clsDialogs.Error("تعذر حفظ مسودة التسوية. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
            {
                _ApplyDocumentState();
                Cursor = Cursors.Default;
            }
        }
    }

    /// <summary>
    /// ينشئ رأس المستند مرة واحدة (لا <c>UpdateAsync</c> في العقد) ثم يُرسل **كل سطر معلّق** عبر
    /// <c>AddLineAsync</c> — وهو المسار الوحيد للبنود — وأخيراً يُعيد تحميل المستند من الخدمة
    /// لتُثبَّت معرّفات البنود فلا يُرسل السطر مرتين عند حفظ متكرر (RULE-N167).
    /// </summary>
    private async Task<bool> _EnsureSavedAsync(bool showSuccess)
    {
        if (!_documentStarted) return false;   // RULE-N149 — لا إنشاء مستند قبل بدئه من «🆕 جديد»

        bool headerCreatedNow = false;

        if (_adjustmentId is null)
        {
            // لا قيمة افتراضية صامتة: مستودع/نوع غير مقروءين من القائمة ⇒ رفض عربي بدل مستند بمخزن صفر أو نوع «إضافة» مُخترع.
            if (cmbWarehouse.SelectedValue is not short warehouseId || warehouseId <= 0
                || SelectedAdjustmentType is not byte adjustmentType)
            {
                clsDialogs.Warning("بيانات رأس التسوية غير مكتملة — يرجى اختيار المستودع ونوع التسوية.");
                _ApplyDocumentState();
                return false;
            }

            // D-08 — رقم التسوية المُدخل (قابل للتعديل في «جديد») يجب أن يكون رقماً صحيحاً أكبر من الصفر.
            if (!DocumentNumberHelper.TryGetNumber(txtAdjustmentNo, out int enteredAdjustmentNo, out string numberError))
            {
                clsDialogs.Warning(numberError);
                txtAdjustmentNo.Focus();
                _ApplyDocumentState();
                return false;
            }

            var request = new CreateInventoryAdjustmentRequest(
                WarehouseId: warehouseId,
                AdjustmentType: adjustmentType,
                Reason: txtReason.Text.Trim(),
                AdjustmentNo: enteredAdjustmentNo);

            var created = await AdjustmentService.CreateAsync(request);

            if (!created.IsSuccess || created.Value is null)
            {
                clsDialogs.Warning(created.Error ?? "تعذر حفظ مسودة التسوية.");
                return false;
            }

            _adjustmentId = created.Value.Id;
            _documentStarted = true;   // المستند أنشئ فعلياً (المسودة المحفوظة مُبتدأة وقابلة للتعديل)
            _isDraft = true;
            _statusName = DocumentTextHelper.StatusText(DraftStatus);   // DraftStatus = Draft (RULE-019)
            headerCreatedNow = true;
            DocumentNumberHelper.ShowStored(txtAdjustmentNo, created.Value.AdjustmentNo);
        }

        if (!await _FlushPendingLinesAsync())
        {
            // تعويض: رأس أُنشئ في هذه المحاولة ولم تُحفظ بنوده ⇒ يُلغى حتى لا تبقى مسودة فارغة في القائمة.
            // (سبب الرفض يظهر للمستخدم من رسالة الخدمة العربية أعلاه.)
            // ولا يُفرَّغ المعرّف إلا إذا نجح الإلغاء فعلاً — وإلا لحُذف من الشاشة وبقي في القائمة
            // فأنشأ الحفظ التالي رأساً ثانياً مكرراً.
            if (headerCreatedNow && _adjustmentId is int orphanId &&
                await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentService, orphanId))
            {
                _adjustmentId = null;
                _isDraft = false;
                // R2: الرأس اليتيم أُلغي فعلاً ⇒ تُصفَّر معرّفات البنود على الصفوف أيضاً، وإلا بقيت LineId > 0
                // فيتخطّاها _FlushPendingLinesAsync في الحفظ التالي ويُنشأ رأس جديد ببنود ناقصة صامتة.
                foreach (DataRow orphanRow in _linesTable.Rows)
                    if (orphanRow.RowState != DataRowState.Deleted)
                        orphanRow["LineId"] = 0;
                txtAdjustmentNo.Clear();
                DocumentNumberHelper.SetEditable(txtAdjustmentNo, true);
                _ = DocumentNumberHelper.LoadNextAsync(txtAdjustmentNo, DocumentSequenceService, DocumentSequenceKeys.InventoryAdjustment);
            }
            else
            {
                // فشل جزئي/كلي في حفظ البنود وهناك مستند باقٍ في الخدمة ⇒ إعادة تحميل لمزامنة معرّفات البنود
                // فلا يبقى صف محفوظ بـ LineId=0 فيُرسل ثانية عند الحفظ التالي (RULE-N167 — سلامة المخزون).
                // R2: إعادة التحميل تُستبدل بها البنود من الخدمة ⇒ السطور المعلّقة غير المحفوظة تُسقط — يُبلَّغ المستخدم صراحةً.
                bool hadPendingLines = _HasPendingLines();
                bool reloadedDraft = await _LoadAdjustmentDataAsync();
                if (reloadedDraft && hadPendingLines)
                    clsDialogs.Warning("تمت إعادة تحميل بنود المسودة المحفوظة — السطور غير المحفوظة أُسقطت، أعد إدخالها.");
            }

            _ApplyDocumentState();
            return false;
        }

        bool reloaded = await _LoadAdjustmentDataAsync();   // إعادة تحميل موثوقة: معرّفات البنود تأتي من الخدمة

        // حفظ ناجح ⇒ خطّ أساس جديد فلا يسأل الإغلاق عن فقدان محفوظ (RULE-N25 · L-30).
        if (reloaded) CaptureSavedSignature();

        // لا «نجاح» بعد رسالة فشل التحميل: الرسالة تتبع نتيجة إعادة التحميل فعلاً.
        if (showSuccess && reloaded)
            clsDialogs.Success("تم حفظ مسودة التسوية بنجاح");

        // فشل إعادة التحميل ⇒ لا يُعلن الحفظ ناجحاً (المستند قد لا تكون معرّفات بنوده متزامنة).
        return reloaded;
    }

    /// <summary>يُرسل السطور المعلّقة (<c>LineId = 0</c>) إلى الخدمة، ويُظهر رسالة الرفض العربية عند أول فشل.</summary>
    private async Task<bool> _FlushPendingLinesAsync()
    {
        if (_adjustmentId is not int adjustmentId) return false;

        // RULE-N217 (`TASK-055`) — تاريخ الانتهاء يُرسل للسطر الذي فرقه موجب فقط (حسب إشارة فرق السطر نفسه
        // من البيت الواحد SignedDelta)؛ الفرق السالب لا يُنشئ دفعة فلا يحمل تاريخاً — بلا اعتماد على نوع التسوية.
        foreach (DataRow row in _linesTable.Rows)
        {
            if (row.RowState == DataRowState.Deleted) continue;
            if (row["LineId"] is int lineId && lineId > 0) continue;

            decimal rowExpected = row["ExpectedQuantity"] is decimal expected ? expected : 0m;
            decimal rowActual = row["ActualQuantity"] is decimal actual ? actual : 0m;
            bool rowIsIncrease = InventoryAdjustmentQuantity.SignedDelta(rowExpected, rowActual) > 0m;

            DateTime? expiryDate = null;
            if (rowIsIncrease && row["ExpiryDate"] is DateTime lineExpiry)
                expiryDate = lineExpiry;

            var request = new AddInventoryAdjustmentLineRequest(
                InventoryAdjustmentId: adjustmentId,
                ProductUnitId: row["ProductUnitId"] is int productUnitId ? productUnitId : 0,
                ExpectedQuantity: rowExpected,
                ActualQuantity: rowActual,
                UnitCost: row["UnitCost"] is decimal unitCost ? unitCost : 0m,
                ExpiryDate: expiryDate);

            var result = await AdjustmentService.AddLineAsync(adjustmentId, request);

            if (!result.IsSuccess)
            {
                clsDialogs.Warning(result.Error ?? "تعذر إضافة صنف إلى التسوية.");
                return false;
            }

            // اكتب معرّف البند من استجابة الخدمة على الصف فور نجاحه — فلا يُعاد إرسال السطر الناجح
            // إذا فشل سطر لاحق ثم أُعيد الحفظ (RULE-N167 — رصيد/دفعة مضاعفة).
            var addedLine = result.Value?.Lines?
                .LastOrDefault(l => l.ProductUnitId == request.ProductUnitId && l.Id > 0);
            if (addedLine is not null)
                row["LineId"] = addedLine.Id;
        }

        return true;
    }

    /// <summary>RULE-N25/N26: ترحيل التسوية — الخدمة تُنفّذه داخل معاملة (RULE-N03).</summary>
    private async Task _PostAdjustmentAsync()
    {
        if (!_documentStarted) return;   // RULE-N149 — لا ترحيل قبل بدء المستند من «🆕 جديد»
        if (!_ValidateBeforeSave()) return;

        Cursor = Cursors.WaitCursor;
        btnPost.Enabled = false;
        btnNew.Enabled = false;

        try
        {
            // الترحيل يشمل السطور المعلّقة: تُحفظ أولاً ثم يُرحَّل المستند كاملاً.
            if (!await _EnsureSavedAsync(showSuccess: false)) return;

            if (_adjustmentId is not int adjustmentId) return;

            var result = await AdjustmentService.PostAsync(adjustmentId);

            if (result.IsSuccess)
            {
                CaptureSavedSignature();   // بعد نجاح الترحيل — الإغلاق التالي بلا سؤال (RULE-N25 · L-30)
                clsDialogs.Success("تم ترحيل تسوية المخزون بنجاح");

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                clsDialogs.Warning(result.Error ?? "تعذر ترحيل التسوية.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر ترحيل تسوية المخزون");
            clsDialogs.Error("تعذر ترحيل التسوية. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
            {
                _ApplyDocumentState();   // RULE-N43/RULE-N147 — إعادة مزامنة الأزرار والزر الافتراضي
                Cursor = Cursors.Default;
            }
        }
    }

    /// <summary>
    /// بوابة الحفظ/الترحيل: (1) الحقول المطلوبة — الحكم والعَلم في البيت الواحد
    /// <see cref="RequiredFieldHelper"/> فلا نسخة ثانية لحكم «فارغ» هنا (RULE-N172/RULE-N184)،
    /// ثم (2) قواعد المستند الرقمية في <see cref="_ValidateRangeRules"/> كما هي.
    /// </summary>
    private bool _ValidateBeforeSave()
    {
        bool requiredFieldsValid = RequiredFieldHelper.Validate(this);
        bool typeSelected = _ValidateAdjustmentTypeSelected(flash: requiredFieldsValid);

        if (!requiredFieldsValid || !typeSelected)
        {
            // الترتيب: المستودع أولاً (من الـHelper)، ثم نوع التسوية، ثم السبب (لا حكم ثانٍ على «فارغ»).
            Control? firstMissing = requiredFieldsValid ? null : RequiredFieldHelper.FirstMissing(this);
            if (!typeSelected && (firstMissing is null || ReferenceEquals(firstMissing, txtReason)))
                firstMissing = rbTypeAddition;

            firstMissing?.Focus();
            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
            return false;
        }

        return _ValidateRangeRules();
    }

    /// <summary>
    /// قواعد المستند غير المتعلقة بالحقول المطلوبة — **منقولة حرفياً** من التحقق القديم
    /// (نفس الرسالة العربية ونفس <c>errorProvider</c>): لا حفظ ولا ترحيل بلا بند واحد على الأقل.
    /// <para>
    /// فحوص الكميات (سالب · صفر · مساوٍ للمتوقعة · تكلفة غير رقمية) تبقى **مكانها الأصلي**
    /// <c>btnAddLine_Click</c> بلا مساس — تُقيَّم عند إضافة السطر لا عند الحفظ (RULE-N167: رفض الفرق
    /// حسب نوع التسوية يبقى في الخدمة وحدها).
    /// </para>
    /// </summary>
    private bool _ValidateRangeRules()
    {
        if (_linesTable.Rows.Count == 0)
        {
            const string noLinesMessage = "يجب إضافة صنف واحد على الأقل";

            errorProvider.SetError(dgvLines, noLinesMessage);
            clsInputFeedback.ShowRejectTooltip(dgvLines, noLinesMessage, toolTip1);
            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
            return false;
        }

        errorProvider.SetError(dgvLines, "");
        return true;
    }

    /// <summary>تحديث بيانات المستند من الخدمة (F5).</summary>
    private async void _Reload()
    {
        if (!IsHandleCreated) return;

        // مستند جديد لم يُحفظ بعد: لا شيء يُحدَّث من الخدمة — البنود المدخلة تبقى كما هي.
        if (!_adjustmentId.HasValue) return;

        if (_HasPendingLines()
            && !clsDialogs.Confirm("لديك بنود غير محفوظة — تحديث البيانات سيُهملها. هل تريد المتابعة؟"))
            return;

        Cursor = Cursors.WaitCursor;

        try
        {
            await _LoadAdjustmentDataAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحديث بيانات تسوية المخزون");
            clsDialogs.Error("تعذر تحديث بيانات التسوية. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    // ── Form Events ────────────────────────────────────────────────────────────────

    /// <summary>RULE-N25/N26: تحميل الشاشة غير متزامن مع try/catch و WaitCursor.</summary>
    private async void frmInventoryAdjustmentEditor_Load(object sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;

        try
        {
            await _LoadWarehousesAsync();
            _LoadAdjustmentTypes();
            _SetupLinesGrid();

            if (_adjustmentId.HasValue)
            {
                await _LoadAdjustmentDataAsync();
            }
            else
            {
                _UpdateTotals();
                txtAdjustmentNo.Clear();   // RULE-N149 — «وضع العرض»: بلا رقم وبلا تحميل تلقائي حتى «🆕 جديد»
                _ApplyDocumentState();
                _EnsureQuantityDefaults();   // قرار المالك 2026-12-27 — حقول الكمية لا تبقى فارغة
                CaptureSavedSignature();   // خطّ أساس عند فتح الشاشة في «وضع العرض» (RULE-N25 · L-30)
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحميل شاشة تسوية المخزون");
            clsDialogs.Error("تعذر تحميل بيانات الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
            {
                // تفعيل/تعطيل حقول الإدخال النهائي بعد ظهور الشاشة (RULE-N152).
                _ApplyDocumentState();
                if (!_documentStarted) btnNew.Focus();   // RULE-N149 — «وضع العرض» يركّز على «🆕 جديد»
                Cursor = Cursors.Default;
            }
        }
    }

    private async void btnSaveDraft_Click(object sender, EventArgs e)
    {
        await _SaveDraftAsync();
    }

    private async void btnPost_Click(object sender, EventArgs e)
    {
        if (!clsDialogs.Confirm("هل أنت متأكد من ترحيل التسوية؟"))
            return;

        await _PostAdjustmentAsync();
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        // L-30 — الحوار من البيت الواحد UnsavedChangesHelper (FormClosing) فلا تأكيد محلي مكرر — سؤال واحد.
        Close();
    }

    /// <summary>
    /// Esc — تفريغ حقل الباركود إن كان مركَّزاً وفيه نص (RULE-N42 — لا يُغلق الشاشة)، وإلا إغلاقها
    /// (الحقل الفارغ لا يستهلك Esc — M1).
    /// Esc يُقرأ في اختصار الشاشة العام قبل KeyDown الحقل (KeyPreview) — فيُسأل البيت الواحد هنا.
    /// </summary>
    private void _HandleEscape()
    {
        if (ProductEntryHelper.TryClearOnEscape(txtBarcodeEntry)) return;

        btnClose.PerformClick();
    }

    // ── Context Menu ──────────────────────────────────────────────────────────────

    private void miCopyCell_Click(object sender, EventArgs e)
    {
        var cell = dgvLines.CurrentCell;

        if (cell?.Value is null)
        {
            clsDialogs.Warning("يرجى تحديد خلية تحتوي قيمة أولاً.");
            return;
        }

        try
        {
            Clipboard.SetText(cell.Value?.ToString() ?? string.Empty);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر نسخ قيمة خلية من بنود التسوية");
            clsDialogs.Error("تعذر نسخ القيمة. يرجى إعادة المحاولة.");
        }
    }

    private void miRefresh_Click(object sender, EventArgs e)
        => _Reload();
}
