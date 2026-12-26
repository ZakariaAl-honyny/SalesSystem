using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Products.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using Serilog;
using System.Data;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// «بضاعة أول المدة» — مستند إدخال أرصدة افتتاحية بنمط شاشة فاتورة البيع (<c>frmAddUpdateSalesInvoice</c>):
/// العنوان ← أوامر المستند ← بيانات المستند ← إدخال صنف ← الأصناف ← الإجماليات
/// (<c>RULE-N79</c> / <c>RULE-N135…N138</c>).
/// <para>
/// التجربة: إدخال سريع متتابع — باركود ← صنف ← وحدة ← كمية ← تكلفة ← <c>Enter</c> يضيف السطر
/// ويعيد المؤشر إلى حقل الباركود؛ وبعد الترحيل تبقى الشاشة مفتوحة وتعود «مستنداً جديداً» (D4).
/// </para>
/// <para>
/// منطق الترحيل (تسوية افتتاحية + اعتمادها) محفوظ كما كان — الشاشة لا تلمس الباك-إند.
/// وكل سلوك مشترك يُستهلك من بيته الواحد: الثيم · التنقل · تغذية الحقول المطلوبة · التفقيط ·
/// تنسيق الأعمدة · الحوارات · التحقق (<c>RULE-N169…N172</c>).
/// </para>
/// </summary>
public partial class frmOpeningStock : Form
{
    // ── الحالة ──────────────────────────────────────────────────────

    private readonly IServiceScope _scope;

    private IServiceProvider ServiceProvider => _scope.ServiceProvider;

    private IProductDesktopService ProductApi => ServiceProvider.GetRequiredService<IProductDesktopService>();
    private IWarehouseDesktopService WarehouseApi => ServiceProvider.GetRequiredService<IWarehouseDesktopService>();
    private IInventoryAdjustmentDesktopService AdjustmentApi => ServiceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>();

    /// <summary>أسطر المستند في الذاكرة (شبكة للقراءة فقط — التعديل من لوحة الإدخال، D1).</summary>
    private readonly DataTable _dtLines = new();

    /// <summary>كاش وحدات الأصناف: <c>ProductId</c> ⇒ وحداته.</summary>
    private readonly Dictionary<int, List<ProductUnitDto>> _productUnitsCache = [];

    /// <summary>
    /// كاش «الصنف ينتهي؟» (<c>ProductDto.TrackExpiry</c>) — استدعاء واحد لكل صنف في جلسة الشاشة،
    /// فلا يتكرر <c>GetByIdAsync</c> عند إعادة تحميل السطر للتعديل (<c>RULE-N217</c>).
    /// </summary>
    private readonly Dictionary<int, bool> _productTracksExpiryCache = [];

    /// <summary>
    /// هل الصنف المحمَّل في لوحة الإدخال مسجَّل «ينتهي؟ = نعم»؟ — يحكم ظهور حقل الانتهاء وإلزامه
    /// (<c>RULE-N217</c>). يُحسب في موضع واحد لكل صنف يُحمَّل.
    /// </summary>
    private bool _productTracksExpiry;

    /// <summary>فهرس «نعم» في كومبو «هل ينتهي؟» (RULE-N217).</summary>
    private const int ExpiryChoiceYesIndex = 0;

    /// <summary>فهرس «لا» في كومبو «هل ينتهي؟» — الاختيار الافتراضي (RULE-N217).</summary>
    private const int ExpiryChoiceNoIndex = 1;

    /// <summary>حارس التعبئة البرمجية لكومبو «هل ينتهي؟» (لا يُشغّل المعالج ApplyExpiryPolicy).</summary>
    private bool _suppressExpiryChoice;

    /// <summary>الصنف المحمَّل في لوحة الإدخال للتعديل (0 = إضافة سطر جديد).</summary>
    private int _editingProductId;

    /// <summary>
    /// باركود الوحدة الأساسية للصنف المحمَّل — احتياطيّ حقل الباركود حين تكون الوحدة المختارة بلا باركود.
    /// (قرار المالك 2026-11-20: الباركود ملك الوحدة <c>ProductUnits.Barcode</c> لا الصنف؛ و<see cref="ProductDto.Barcode"/>
    /// قيمة مشتقة منه، فالمصدر هنا الوحدة نفسها.)
    /// </summary>
    private string _baseUnitBarcode = string.Empty;

    /// <summary>حارس نقر مزدوج على «حفظ وترحيل» أثناء عملية جارية.</summary>
    private bool _isSaving;

    /// <summary>
    /// هل بدأ المستخدم مستند «بضاعة أول المدة» فعلياً بزر «جديد (F2)»؟ — <c>false</c> عند فتح الشاشة:
    /// «وضع العرض» (كل الحقول ولوحة الإدخال والأزرار معطّلة عدا «جديد» و«إغلاق») مثل <c>frmCRUDCProductMaster</c>.
    /// يبقى <c>true</c> بعد الحفظ (المستند الجديد يبقى مفتوحاً للإدخال — D4)، ولا يعود <c>false</c> إلا بإعادة فتح الشاشة.
    /// </summary>
    private bool _documentStarted;

    /// <summary>يمنع معالج تغيير الوحدة من إعادة تعبئة تكلفة الوحدة أثناء التعبئة البرمجية (تحميل صنف/سطر).</summary>
    private bool _suppressUnitCost;

    /// <summary>حارس التعبئة البرمجية لقيم كومبو تكلفة الوحدة (لا يُغيّر التكلفة المحفوظة أثناء التعبئة).</summary>
    private bool _isFillingUnitCostChoices;

    /// <summary>نص شريط العنوان — يُحدَّث بعدّاد الأصناف (RULE-N44).</summary>
    private const string FormTitle = "بضاعة أول المدة";

    /// <summary>نص زر الإضافة الافتراضي (وضع الإضافة).</summary>
    private const string AddLineText = "➕ إضافة السطر";

    /// <summary>نص زر الإضافة في وضع تعديل سطر محمَّل.</summary>
    private const string UpdateLineText = "🔄 تحديث السطر";

    public frmOpeningStock(IServiceScopeFactory scopeFactory)
    {
        InitializeComponent();
        _scope = scopeFactory.CreateScope();
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        KeyPreview = true;

        _SetupLinesData();

        // RULE-N193 — معالجات الحقول تُوصَّل **قبل** توصيل Enter (RULE-N191): معالج الحقل
        // (باركود · كمية · تكلفة) يستهلك Enter ويُعلن e.Handled، فيرى محرّك التنقل الحقل مستهلكاً
        // ولا ينقل التركيز أيضاً (وإلا نُفِّذ الأمران بضغطة واحدة). الأولوية للأول.
        _WireEntryEvents();

        // RULE-N40…RULE-N46 — تنقل Enter/الأسهم + تحديد القيمة + تظليل الحقل النشط.
        // RULE-N191 — Enter داخل «بيانات المستند» (gbInfo) يمشي بترتيب العرض ثم يُركِّز زر الوضع بلا تنفيذ.
        // حقول لوحة الإدخال خارج النطاق فتبقى على سلوكها (Enter = بحث/تأكيد/إضافة سطر — RULE-N42).
        KeyboardHelper.WireEnterAsTab(gbInfo, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                                          // RULE-N45 — أسهم RTL

        // RULE-N43 — مظهر واضح للأزرار المعطّلة (رمادية بنص باهت) لا Enabled=false فقط.
        KeyboardHelper.WireButtonDisabledVisual(btnNew, btnSave, btnAddLine, btnCancelLine, btnClose);

        // RULE-N47 — اختصارات الشاشة: F2 جديد · F4 منتقي الأصناف داخل لوحة الإدخال / حفظ خارجها ·
        // Delete حذف السطر (الشبكة وحدها) · Esc إلغاء السطر ثم إغلاق.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F4, _HandleF4),
            (Keys.Delete, _HandleDeleteLine),
            (Keys.Escape, _HandleEscape));

        // RULE-N147/N153 — Enter = الزر الأساسي للوضع الحالي، ولا يعمل داخل شبكة السطور.
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً (أيقونة ✗ + الرسالة العربية + ومضة الرفض).
        // موضع الاستدعاء إلزامي: **بعد** WireFocusHighlight (RULE-N183 — ترتيب اشتراك Leave يحسم مَن
        // يرسم الخلفية أخيراً) و**قبل** GreenThemeHelper.Apply في ApplyUiTheme أدناه.
        // الشاشة تُعلن قواعدها فقط — لا حكم «فارغ» ولا لون رفض داخل هذا الملف (RULE-N172/N181).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbWarehouse, "يرجى اختيار المخزن"));

        // RULE-N153 — شبكة السطور تملك Enter: يُفرَّغ الزر الافتراضي داخلها ويُعاد عند مغادرتها.
        dgvLines.Enter += (_, _) => AcceptButton = _PrimaryActionButton();
        dgvLines.Leave += (_, _) => AcceptButton = _PrimaryActionButton();
        dgvLines.SelectionChanged += (_, _) => _UpdateButtonsState();

        // RULE-N97 — التفقيط الحيّ: كمية وتكلفة السطر + إجمالي المستند.
        LiveTafqeetHelper.Attach(liveTip,
            (txtQuantity, "الكمية", LiveTafqeetHelper.ReadMode.Quantity),
            (cmbUnitCost, "تكلفة الوحدة", LiveTafqeetHelper.ReadMode.Money),
            (txtTotalCost, "إجمالي التكلفة", LiveTafqeetHelper.ReadMode.Money));

        ApplyUiTheme();

        // وضع العرض عند الفتح (RULE-N149): تطبيق حالة الإغلاق قبل ظهور الشاشة فلا تظهر حقول مفتوحة ولو لحظة.
        _ApplyDocumentState();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
    }

    // ═════════════════════════════════════════════════════════════════
    //  الثيم (RULE-N50…RULE-N54)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>الثيم الموحّد — <c>GreenThemeHelper.Apply(this)</c> آخر سطر دائماً (RULE-N50).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvLines);

        // RULE-N134/N179 — تنسيق الأعمدة وقت التشغيل من البيت الواحد (يتبع إعدادات التنسيق الحيّة).
        GridFormatHelper.ApplyColumn(dgvLines, "colQuantity", GridFormatKind.Quantity);
        GridFormatHelper.ApplyColumn(dgvLines, "colBaseQuantity", GridFormatKind.Quantity);
        GridFormatHelper.ApplyColumn(dgvLines, "colExpiry", GridFormatKind.DateDayMonthYear);
        if (dgvLines.Columns["colExpiry"] is { } expiryColumn)
            expiryColumn.DefaultCellStyle.NullValue = "—";
        GridFormatHelper.ApplyColumns(dgvLines, GridFormatKind.Money, "colUnitCost", "colTotalCost");

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }

    // ═════════════════════════════════════════════════════════════════
    //  الزر الأساسي + آلة الحالة (RULE-N43/N44/N147/N153)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// RULE-N147 — الزر الأساسي للوضع الحالي: «جديد» في وضع العرض (قبل بدء المستند — نفس نمط
    /// <c>frmCRUDCProductMaster</c>) · «حفظ وترحيل» بعد البدء (زر حقيقي من المصمّم، وحالته يملكها
    /// <see cref="_ApplyDocumentState"/> فيتبعها <c>AcceptButton</c>).
    /// <para>
    /// <b>RULE-N153:</b> يرجع <c>null</c> عندما يكون التركيز داخل شبكة السطور (<c>dgvLines</c>) أو خليتها
    /// في وضع التحرير، فلا يُرحَّل المستند من داخل الشبكة أبداً — الترحيل المالي يبقى على زرّه و<kbd>F4</kbd>.
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvLines.ContainsFocus || dgvLines.IsCurrentCellInEditMode) return null;
        if (!_documentStarted) return btnNew;          // وضع العرض: Enter = «جديد (F2)» (RULE-N147)
        return _isSaving ? null : btnSave;
    }

    /// <summary>
    /// مؤشر الوضع (RULE-N44): «وضع العرض» قبل بدء المستند · «مستند جديد + عدد الأصناف» بعد البدء.
    /// </summary>
    private void _UpdateModeHeader()
    {
        lblMode.Text = !_documentStarted
            ? $"{FormTitle} — وضع العرض"
            : $"{FormTitle} — مستند جديد (عدد الأصناف: {_dtLines.Rows.Count})";
    }

    /// <summary>
    /// حالة الشاشة الموحّدة (RULE-N43/N44/N139/N152 — بيت واحد لا نسختان: RULE-N172):
    /// حقول مستند الإدخال + لوحة الإدخال + الشبكة + قائمة السياق + حالة الأزرار + شريط الوضع.
    /// <para>
    /// <b>وضع العرض قبل بدء المستند:</b> ما لم يبدأ المستخدم مستنداً بزر «جديد (F2)»
    /// (<c>_documentStarted == false</c>) تكون حقول الرأس ولوحة الإدخال وقائمة السياق معطّلة،
    /// ولا يبقى مفعّلاً إلا «جديد» و«إغلاق» (نفس نمط <c>frmCRUDCProductMaster</c> — RULE-N149)؛
    /// وبعد البدء تعمل الشاشة كما كانت مع الحفاظ على قفل <see cref="_isSaving"/> أثناء الترحيل.
    /// </para>
    /// <para>
    /// <b>قفل إعادة الدخول:</b> ما دام المستند قيد الحفظ/الترحيل (<see cref="_isSaving"/>) تُعطَّل
    /// <b>كل</b> الأزرار وعناصر قائمة السياق والحقول التي يمكن أن تُعدّل المستند أو تُغادره — كانت الحلقة
    /// تنتظر <c>AddLineAsync</c> بينما <kbd>F2</kbd> يُفرّغ <c>_dtLines.Rows</c> و<kbd>Esc</kbd> يُغلق
    /// الشاشة فيُفسد التعداد المفتوح وتضيع رسالة العدد العربية الحقيقية.
    /// </para>
    /// </summary>
    private void _ApplyDocumentState()
    {
        bool hasSelectedLine = _dtLines.Rows.Count > 0 && dgvLines.CurrentRow is { IsNewRow: false };
        bool isIdle = !_isSaving;
        bool fieldsEnabled = _documentStarted && isIdle;

        // وضع العرض: لا علامات «مطلوب» على حقول معطّلة (RULE-N183 — الحقل المعطّل لا يُوسَم أبداً).
        if (!_documentStarted) RequiredFieldHelper.Clear(this);

        // حقول رأس المستند (تاريخ الترحيل يبقى معطّلاً كما في المصمّم — يُسجَّل تلقائياً بتاريخ اليوم).
        // RULE-N169 — حالة مربع «افتراضي» وقائمة المخزن معاً عبر البيت الواحد DefaultSelectionHelper.
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultWarehouse, cmbWarehouse, fieldsEnabled);
        dtpDate.Enabled = false;

        // لوحة الإدخال
        txtBarcode.Enabled = fieldsEnabled;
        btnPickProduct.Enabled = fieldsEnabled;
        cmbUnit.Enabled = fieldsEnabled;
        txtQuantity.Enabled = fieldsEnabled;
        cmbUnitCost.Enabled = fieldsEnabled;
        btnAddLine.Enabled = fieldsEnabled;
        btnCancelLine.Enabled = fieldsEnabled && _editingProductId > 0;
        ApplyExpiryPolicy();   // حقل الانتهاء: يتبع «الصنف ينتهي؟» + حالة المستند معاً (RULE-N217)

        // الشبكة للقراءة فقط دائماً (D1) — تعديل الأسطر من لوحة الإدخال وحدها
        dgvLines.ReadOnly = true;

        // الأزرار: «جديد» و«إغلاق» وحدهما مفعّلان قبل بدء المستند
        btnSave.Enabled = fieldsEnabled;
        btnNew.Enabled = isIdle;
        btnClose.Enabled = isIdle;

        // قائمة السياق: لا تعديل/حذف/منتقي قبل بدء المستند
        miEditLine.Enabled = fieldsEnabled && hasSelectedLine;
        miRemoveLine.Enabled = fieldsEnabled && hasSelectedLine;
        miPickProduct.Enabled = fieldsEnabled;

        _UpdateModeHeader();
        AcceptButton = _PrimaryActionButton();
    }

    /// <summary>
    /// الاسم القائم لحالة الأزرار — يفوّض إلى <see cref="_ApplyDocumentState"/> (RULE-N172: تنفيذ واحد
    /// يحترم <see cref="_documentStarted"/> و<see cref="_isSaving"/> معاً، بلا نسخة ثانية من الحكم).
    /// </summary>
    private void _UpdateButtonsState() => _ApplyDocumentState();

    // ═════════════════════════════════════════════════════════════════
    //  بيانات الشبكة + الإجماليات
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// جدول أسطر المستند — أسماء الأعمدة تطابق <c>DataPropertyName</c> في المصمّم،
    /// والقراءة منها لا من خلايا الشبكة (<c>RULE-N179</c>).
    /// <para>
    /// <c>ProductId</c> هو معرّف الصنف من قاعدة البيانات ويُعرض في الشبكة بعمود «رقم الصنف»
    /// (TASK-079 — لا ترقيم وهمي مشتق من ترتيب الصف)، و<c>Factor</c> و<c>ProductUnitId</c>
    /// عمودان داخليان بلا عمود في الشبكة (<c>RULE-N207</c>)،
    /// و<c>BaseQuantity</c> هو المشتق المعروض: الكمية بالوحدة الأساسية (<c>RULE-N208</c>)،
    /// و<c>ExpiryDate</c> تاريخ انتهاء دفعة السطر ويُرسل مع طلب السطر إلى الباك-إند (<c>RULE-N217</c>).
    /// </para>
    /// </summary>
    private void _SetupLinesData()
    {
        _dtLines.Columns.Add("ProductId", typeof(int));
        _dtLines.Columns.Add("ProductUnitId", typeof(int));
        _dtLines.Columns.Add("Barcode", typeof(string));
        _dtLines.Columns.Add("ProductName", typeof(string));
        _dtLines.Columns.Add("UnitName", typeof(string));
        _dtLines.Columns.Add("Quantity", typeof(decimal));
        _dtLines.Columns.Add("Factor", typeof(decimal));         // معامل الوحدة — لا يظهر في الشبكة
        _dtLines.Columns.Add("BaseQuantity", typeof(decimal));   // الكمية × المعامل — يُحسب في _UpdateTotals
        _dtLines.Columns.Add("ExpiryDate", typeof(DateTime));    // تاريخ انتهاء دفعة السطر — RULE-N217 (DBNull = بلا تاريخ)
        _dtLines.Columns.Add("UnitCost", typeof(decimal));
        _dtLines.Columns.Add("TotalCost", typeof(decimal));

        // RULE-N134/N179 — الأعمدة معلنة صراحةً (AutoGenerateColumns = false) بأسماء تطابق ما ينسّقه
        // ApplyUiTheme عبر GridFormatHelper؛ والأعمدة الداخلية (ProductUnitId/Factor) بلا عمود فلا تظهر،
        // وProductId معروض أول عمود من اليمين بعنوان «رقم الصنف» (TASK-079 — لا ترقيم وهمي «م»).
        dgvLines.AutoGenerateColumns = false;
        dgvLines.Columns.Clear();
        dgvLines.Columns.Add(_MakeLineColumn("colProductId", "ProductId", "رقم الصنف", 6, 65));
        dgvLines.Columns.Add(_MakeLineColumn("colBarcode", "Barcode", "الباركود", 12, 110));
        dgvLines.Columns.Add(_MakeLineColumn("colProductName", "ProductName", "الصنف", 22, 180));
        dgvLines.Columns.Add(_MakeLineColumn("colUnit", "UnitName", "الوحدة", 8, 90));
        dgvLines.Columns.Add(_MakeLineColumn("colQuantity", "Quantity", "الكمية", 8, 80));
        dgvLines.Columns.Add(_MakeLineColumn("colBaseQuantity", "BaseQuantity", "الكمية الأساسية", 10, 95));
        dgvLines.Columns.Add(_MakeLineColumn("colExpiry", "ExpiryDate", "الانتهاء", 10, 95));
        dgvLines.Columns.Add(_MakeLineColumn("colUnitCost", "UnitCost", "تكلفة الوحدة", 9, 95));
        dgvLines.Columns.Add(_MakeLineColumn("colTotalCost", "TotalCost", "الإجمالي", 10, 100));

        dgvLines.DataSource = new DataView(_dtLines);
    }

    /// <summary>عمود قراءة فقط للشبكة: اسم العمود + الخاصية المنطقية + العنوان العربي.</summary>
    private static DataGridViewTextBoxColumn _MakeLineColumn(
        string name, string propertyName, string header, int fill, int min)
        => new()
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = propertyName,
            MinimumWidth = min,
            FillWeight = fill,
            ReadOnly = true,
        };

    /// <summary>
    /// إعادة حساب الأسطر (الكمية بالوحدة الأساسية + إجمالي السطر) وشريط الإجماليات وشريط الوضع.
    /// <para>
    /// <b><c>RULE-N207</c>:</b> <c>BaseQuantity = Quantity × Factor</c> — وبه تُجمع
    /// «إجمالي الكمية» لأن الوحدات المدخلة مختلفة (كرتون/باكت/حبة) فلا تُجمع كما هي؛
    /// والمالي يبقى بالوحدات المدخلة (<c>TotalCost</c> = الكمية × تكلفة الوحدة) كما في السند.
    /// </para>
    /// </summary>
    private void _UpdateTotals()
    {
        decimal totalBaseQuantity = 0m;
        decimal totalCost = 0m;

        foreach (DataRow row in _dtLines.Rows)
        {
            decimal quantity = ExcelCellReadHelper.DecimalOf(row, "Quantity");
            decimal factor = ExcelCellReadHelper.DecimalOf(row, "Factor");
            decimal unitCost = ExcelCellReadHelper.DecimalOf(row, "UnitCost");
            decimal baseQuantity = quantity * factor;
            decimal lineTotal = quantity * unitCost;

            row["BaseQuantity"] = baseQuantity;
            row["TotalCost"] = lineTotal;

            totalBaseQuantity += baseQuantity;
            totalCost += lineTotal;
        }

        lblItemCountValue.Text = clsFormat.Number(_dtLines.Rows.Count);
        lblTotalQtyValue.Text = clsFormat.Quantity(totalBaseQuantity);
        txtTotalCost.Text = clsFormat.Money(totalCost);
        lblTafqitValue.Text = totalCost > 0m ? ArabicNumberToWords.ToWords(totalCost) : string.Empty;

        _UpdateButtonsState();
        _UpdateModeHeader();
    }

    // N3 — قراءة العشرية من سطر المستند في البيت الواحد ExcelCellReadHelper.DecimalOf
    // (الخلية الفارغة/DBNull تُقرأ صفراً بلا رمي — كانت Convert.ToDecimal تُسقط الشاشة لو فُرّغت كمية أو تكلفة).

    /// <summary>سطر المستند الخاص بصنف ما (سطر واحد لكل صنف — D2)، أو <c>null</c>.</summary>
    private DataRow? _FindLineRow(int productId)
        => _dtLines.AsEnumerable().FirstOrDefault(r => r.Field<int>("ProductId") == productId);

    // ═════════════════════════════════════════════════════════════════
    //  التحميل
    // ═════════════════════════════════════════════════════════════════

    private async void frmOpeningStock_Load(object? sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            await _LoadWarehousesAsync();

            dtpDate.Value = DateTime.Today;
            _UpdateTotals();
            _ApplyDocumentState();

            // فتح الشاشة = «وضع العرض»: التركيز على «جديد (F2)» — الباركود معطّل قبل بدء المستند.
            if (_documentStarted) txtBarcode.Focus();
            else btnNew.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ غير متوقع أثناء تحميل شاشة بضاعة أول المدة");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private async Task _LoadWarehousesAsync()
    {
        var result = await WarehouseApi.GetAllAsync();

        if (!result.IsSuccess || result.Value == null)
        {
            clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة المخازن.");
            return;
        }

        // القرار (2026-12-23): لا عنصر نائب — القائمة تعرض المخازن النشطة فقط بلا صفر،
        // والاختيار التلقائي للافتراضي وقفل المربع/القائمة عبر البيت الواحد
        // DefaultSelectionHelper (RULE-N169…RULE-N172).
        await DefaultSelectionHelper.BindWarehouseDefaultToggleAsync(
            ServiceProvider, chkDefaultWarehouse, cmbWarehouse,
            result.Value.Where(w => w.IsActive).ToList(), isNewDocument: true);
    }

    // ═════════════════════════════════════════════════════════════════
    //  لوحة الإدخال — التوصيل
    // ═════════════════════════════════════════════════════════════════

    private void _WireEntryEvents()
    {
        txtBarcode.KeyDown += txtBarcode_KeyDown;
        txtQuantity.KeyDown += txtQuantity_KeyDown;
        cmbUnitCost.KeyDown += cmbUnitCost_KeyDown;

        // Enter في «هل ينتهي؟» و«تاريخ الانتهاء» لا يفعّل زر «حفظ وترحيل» (RULE-N153).
        cmbExpiryChoice.SelectedIndexChanged += (_, _) =>
        {
            if (_suppressExpiryChoice) return;
            ApplyExpiryPolicy();
        };
        cmbExpiryChoice.KeyDown += cmbExpiryChoice_KeyDown;
        dtpExpiry.KeyDown += dtpExpiry_KeyDown;

        // قرار المالك 2026-11-20: الباركود ملك الوحدة — تغيير الوحدة يتبع حقلَ الباركود بباركود الوحدة الجديدة،
        // وتكلفة الوحدة تُعبَّأ من سعر التكلفة للوحدة الجديدة (RULE-N169 — عبر البيت الواحد PriceOptionHelper).
        cmbUnit.SelectedIndexChanged += (_, _) =>
        {
            _SyncBarcodeField();
            if (!_suppressUnitCost && cmbUnit.SelectedItem is ProductUnitDto unit)
                FillUnitCostChoices(unit);
        };

        txtQuantity.TextChanged += (_, _) => _RecalculateLineTotal();
        cmbUnitCost.TextChanged += (_, _) => _RecalculateLineTotal();
    }

    /// <summary>
    /// يملأ كومبو تكلفة الوحدة (قابل للكتابة) بقيمة سعر التكلفة للوحدة المختارة عبر البيت الواحد
    /// <see cref="PriceOptionHelper"/> (RULE-N169/N172 — لا صيغة تنسيق داخل الشاشة):
    /// قيمة واحدة (<c>CostPrice</c>) — لا سعر جملة لفتح المخزون؛ وحدة <c>null</c> ⇒ قائمة فارغة.
    /// <para>
    /// <c>savedPrice</c> مُمرَّر (تحميل سطر محفوظ): يُحدَّد العنصر المطابق إن وُجد وإلا <c>-1</c>،
    /// ويبقى نص التكلفة المحفوظة كما هو (لا يُستبدل).
    /// غير مُمرَّر (اختيار صنف/تغيير وحدة): تُختار القيمة الافتراضية للوحدة (<c>CostPrice</c>) إن وُجدت.
    /// </para>
    /// </summary>
    private void FillUnitCostChoices(ProductUnitDto? unit, decimal? savedPrice = null)
    {
        string? costText = unit is null ? null : PriceOptionHelper.FormatPrice(unit.CostPrice);

        _isFillingUnitCostChoices = true;
        cmbUnitCost.BeginUpdate();
        try
        {
            cmbUnitCost.Items.Clear();

            if (costText != null)
                cmbUnitCost.Items.Add(costText);

            if (savedPrice is decimal saved)
            {
                string savedText = PriceOptionHelper.FormatPrice(saved);
                int matchIndex = -1;
                for (int i = 0; i < cmbUnitCost.Items.Count; i++)
                {
                    if (string.Equals(cmbUnitCost.Items[i]?.ToString(), savedText, StringComparison.Ordinal))
                    {
                        matchIndex = i;
                        break;
                    }
                }
                cmbUnitCost.SelectedIndex = matchIndex;
                cmbUnitCost.Text = savedText;           // لا يُغيَّر السعر المحفوظ
            }
            else if (costText != null)
            {
                cmbUnitCost.SelectedIndex = 0;          // القيمة الافتراضية للوحدة المختارة
                cmbUnitCost.Text = costText;
            }
            else
            {
                cmbUnitCost.SelectedIndex = -1;
                cmbUnitCost.Text = string.Empty;
            }
        }
        finally
        {
            cmbUnitCost.EndUpdate();
            _isFillingUnitCostChoices = false;
        }
    }

    /// <summary>
    /// تحديد نص حقل تكلفة الوحدة كاملاً (ComboBox قابل للكتابة — لا يملك SelectAll على نمط TextBox).
    /// </summary>
    private void SelectAllUnitCostText()
    {
        if (!cmbUnitCost.IsHandleCreated) return;
        cmbUnitCost.Focus();
        cmbUnitCost.SelectionStart = 0;
        cmbUnitCost.SelectionLength = cmbUnitCost.Text.Length;
    }

    /// <summary>الكمية × تكلفة الوحدة — معاينة إجمالي السطر قبل إضافته.</summary>
    private void _RecalculateLineTotal()
    {
        decimal quantity = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal q) ? q : 0m;
        decimal unitCost = clsValidation.TryParseDecimal(cmbUnitCost.Text, out decimal c) ? c : 0m;

        lblLineTotal.Text = clsFormat.Money(quantity * unitCost);
    }

    // ═════════════════════════════════════════════════════════════════
    //  لوحة الإدخال — الباركود والمنتقي
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// RULE-N42 — Enter في الباركود = بحث فوري: باركود معروف ⇒ تحميل الصنف؛ فارغ أو غير معروف ⇒
    /// منتقي الأصناف. و<see cref="KeyEventArgs.Handled"/> إلزامي (RULE-N191/N193) حتى لا ينقل
    /// محرّك التنقل التركيز أيضاً.
    /// </summary>
    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        if (!_documentStarted || _isSaving) return;      // وضع العرض (قبل «جديد») + قفل إعادة الدخول — لا بحث/منتقي

        e.Handled = true;
        e.SuppressKeyPress = true;

        try
        {
            await _ProcessBarcodeAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء معالجة باركود الصنف");
            Cursor = Cursors.Default;
            clsDialogs.Error("حدث خطأ أثناء البحث عن الصنف. يرجى إعادة المحاولة.");
        }
    }

    private async Task _ProcessBarcodeAsync()
    {
        string barcode = txtBarcode.Text.Trim();

        if (string.IsNullOrWhiteSpace(barcode))
        {
            await _PickProductAsync();
            return;
        }

        ProductDto? product = null;
        BarcodeResolutionDto? resolution = null;

        Cursor = Cursors.WaitCursor;
        try
        {
            // قرار المالك 2026-11-20: الباركود ملك الوحدة (ProductUnits.Barcode) لا الصنف.
            // يُحلّ الباركود إلى صنف + وحدة، ثم يُحمَّل الصنف بمعرّفه وتُختار الوحدة المحلولة.
            var resolved = await ProductApi.ResolveBarcodeAsync(barcode);
            if (resolved.IsSuccess) resolution = resolved.Value;

            if (resolution != null)
            {
                var productResult = await ProductApi.GetByIdAsync(resolution.ProductId);
                if (productResult.IsSuccess) product = productResult.Value;
            }
        }
        finally
        {
            Cursor = Cursors.Default;
        }

        if (product != null)
        {
            // وحدة الباركود الممسوح تُختار في قائمة الوحدة، وحقل الباركود يعرض باركودها المعتمد (لا نص المسح الخام).
            await _LoadProductForEntryAsync(product, resolution?.ProductUnitId);
            return;
        }

        // باركود غير معروف ⇒ منتقي الأصناف (نفس سلوك فاتورة البيع)
        await _PickProductAsync();
    }

    /// <summary>
    /// حقل الباركود يتبع الوحدة المختارة: باركود الوحدة، فإن كانت بلا باركود فباركود الوحدة الأساسية
    /// (نفس <see cref="ProductDto.Barcode"/> المشتق، لكن من مصدره — الوحدة نفسها)، ثم فراغ.
    /// يُستدعى عند تحميل صنف وعند كل تغيير للوحدة (<c>RULE-N42</c> — قرار المالك 2026-11-20).
    /// </summary>
    private void _SyncBarcodeField()
    {
        string barcode = (cmbUnit.SelectedItem as ProductUnitDto)?.Barcode?.Trim() ?? string.Empty;
        txtBarcode.Text = barcode.Length > 0 ? barcode : _baseUnitBarcode;
    }

    /// <summary>باركود الوحدة الأساسية من وحدات الصنف المحمَّلة (وإلا أول وحدة) — بلا استدعاء خدمة إضافي.</summary>
    private static string _BaseBarcodeOf(IReadOnlyList<ProductUnitDto> units)
        => (units.FirstOrDefault(u => u.IsBaseUnit) ?? units.FirstOrDefault())?.Barcode?.Trim() ?? string.Empty;

    /// <summary>
    /// منتقي الأصناف (D5): يُمرَّر مخزن المستند المحدد لعرض المتاح الحقيقي منه، ويُلغى تأكيد
    /// الرصيد الصفري — بضاعة أول المدة هي مَن يُثبّت أول كمية فلا معنى للتأكيد.
    /// <para>
    /// <b>جدار الحماية الثاني (قرار المالك 2026-12-23):</b> بلا مخزن محدد لا يُفتح المنتقي —
    /// إشعار عربي واحد («لم تقم بتحديد المخزن…») والتركيز يعود إلى <c>cmbWarehouse</c>
    /// عبر البيت الواحد <see cref="DefaultSelectionHelper.EnsureWarehouseSelected"/>.
    /// </para>
    /// </summary>
    private async Task _PickProductAsync()
    {
        if (!DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse)) return;

        var dialog = ServiceProvider.GetRequiredService<frmProductSelection>();

        // المتاح الحقيقي للمخزن المختار — يُمرَّر لقراءة الأرصدة فقط، والقرار النهائي عند الترحيل.
        if (cmbWarehouse.SelectedValue is short warehouseId && warehouseId > 0)
            dialog.WarehouseId = warehouseId;

        // تأكيد الرصيد الصفري غير منطبق هنا (إنشاء أول رصيد) — قرار المالك (2026-12-23).
        dialog.ConfirmZeroStock = false;

        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedProduct == null)
        {
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return;
        }

        var product = dialog.SelectedProduct;

        await _LoadProductForEntryAsync(product, dialog.SelectedUnit?.Id);
    }

    private async void btnPickProduct_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول

        try
        {
            await _PickProductAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار صنف من القائمة");
            clsDialogs.Error("حدث خطأ أثناء اختيار الصنف. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>
    /// تحميل صنف إلى لوحة الإدخال: إن كان مضافاً مسبقاً يُحمَّل سطره للتعديل برسالة معلومات (D2 —
    /// لا دمج صامت ولا تكرار)؛ وإلا تُختار الوحدة (وحدة الباركود الممسوح، أو المختارة من المنتقي، أو
    /// الأساسية — <c>preferredUnitId</c>) ويُعبَّأ باركود تلك الوحدة والكمية = 1 ويستقر المؤشر على الكمية.
    /// </summary>
    private async Task _LoadProductForEntryAsync(ProductDto product, int? preferredUnitId)
    {
        // RULE-N217 — «الصنف ينتهي؟» يصل مع نفس ProductDto المحمَّل (بلا استدعاء خدمة إضافي):
        // يُكاش ليستهلكه تحميل السطر للتعديل، ويُحدَّد منه ظهور حقل الانتهاء وإلزامه.
        _productTracksExpiryCache[product.Id] = product.TrackExpiry;
        _productTracksExpiry = product.TrackExpiry;
        _SetExpiryChoice(false);   // RULE-N217 — الافتراضي «لا»: لا تاريخ موروث لسطر جديد
        dtpExpiry.Value = DateTime.Today;   // لا يورث تاريخ صنف/سطر سابق عند تحميل صنف جديد للوحة — RULE-N217

        var existing = _FindLineRow(product.Id);

        if (existing != null)
        {
            if (_editingProductId == product.Id)
            {
                // السطر نفسه محمَّل للتعديل بالفعل — لا إعادة تحميل ولا رسالة
                txtQuantity.Focus();
                txtQuantity.SelectAll();
                return;
            }

            await _LoadLineForEditingAsync(existing);
            clsDialogs.Info("هذا الصنف مضاف مسبقاً — تم تحميل السطر للتعديل.");
            return;
        }

        // مسح صنف جديد أثناء تعديل سطر آخر ⇒ إنهاء التعديل أولاً (لا دمج ولا فقدان صامت)
        if (_editingProductId > 0) _EndLineEdit();

        var units = await _GetUnitsAsync(product.Id);
        if (units.Count == 0)
        {
            // بلا وحدات لا يمكن تحديد الوحدة ⇒ سطر لا يُحفظ. كان يُضاف سطر بوحدة صفرية فيرفضه التحقق لاحقاً.
            clsDialogs.Warning("تعذر تحميل وحدات هذا الصنف — لا يمكن إضافته. راجع وحدات الصنف في دليل الأصناف.");
            _ClearEntryPanel();
            txtBarcode.Focus();
            return;
        }

        var unitToSelect = units.FirstOrDefault(u => u.Id == preferredUnitId)
                           ?? units.FirstOrDefault(u => u.IsBaseUnit)
                           ?? units[0];

        _baseUnitBarcode = _BaseBarcodeOf(units);

        lblProductName.Text = product.Name;
        cmbUnit.Tag = product.Id;
        _suppressUnitCost = true;
        try
        {
            cmbUnit.DisplayMember = "UnitName";
            cmbUnit.ValueMember = "Id";
            cmbUnit.DataSource = new List<ProductUnitDto>(units);
            cmbUnit.SelectedValue = unitToSelect.Id;
        }
        finally
        {
            _suppressUnitCost = false;
        }

        _SyncBarcodeField();   // باركود الوحدة المختارة (قرار المالك 2026-11-20 — لا باركود للصنف)

        txtQuantity.Text = "1";
        FillUnitCostChoices(unitToSelect);   // تكلفة الوحدة تُعبَّأ تلقائياً من سعر التكلفة للوحدة المختارة
        _RecalculateLineTotal();

        txtQuantity.Focus();
        txtQuantity.SelectAll();
    }

    private async Task<List<ProductUnitDto>> _GetUnitsAsync(int productId)
    {
        if (_productUnitsCache.TryGetValue(productId, out var cached)) return cached;

        var result = await ProductApi.GetProductUnitsAsync(productId);
        if (!result.IsSuccess || result.Value == null)
        {
            Log.Warning("تعذر تحميل وحدات الصنف {ProductId}: {Error}", productId, result.Error);
            return [];
        }

        var units = result.Value.ToList();
        _productUnitsCache[productId] = units;
        return units;
    }

    // ═════════════════════════════════════════════════════════════════
    //  تاريخ انتهاء الصلاحية لكل سطر (RULE-N217)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// «الصنف ينتهي؟» بمعرّفه — من الكاش، فإن غاب يُسأل مرة واحدة ويُخزَّن
    /// (مسار تعديل سطر محفوظ لا يملك <see cref="ProductDto"/> جاهزاً).
    /// </summary>
    private async Task<bool> _TracksExpiryOfAsync(int productId)
    {
        if (_productTracksExpiryCache.TryGetValue(productId, out bool cached)) return cached;

        var result = await ProductApi.GetByIdAsync(productId);
        if (!result.IsSuccess || result.Value is null)
        {
            // فشل القراءة لا يُكاش: كاش «لا ينتهي» خاطئ يُسقط إلزام تاريخ الانتهاء طوال الجلسة (RULE-N217).
            Log.Warning("تعذر قراءة بيانات الصنف {ProductId} لتحديد إلزام تاريخ الانتهاء: {Error}", productId, result.Error);
            return false;
        }

        _productTracksExpiryCache[productId] = result.Value.TrackExpiry;
        return result.Value.TrackExpiry;
    }

    /// <summary>
    /// هل اختار المستخدم «نعم» لسؤال «هل ينتهي؟» لصنف مسجّل أنه ينتهي؟ — حكم واحد يُستهلك في
    /// تفعيل حقل التاريخ وإسناد خلية السطر وإلزام التاريخ (<c>RULE-N217</c>).
    /// </summary>
    private bool IsExpirySelected
        => _productTracksExpiry && cmbExpiryChoice.SelectedIndex == ExpiryChoiceYesIndex;

    /// <summary>
    /// ضبط اختيار «هل ينتهي؟» من مكان واحد ثم تطبيق السياسة: «نعم» للصنف الذي ينتهي فقط،
    /// وغير ذلك «لا» (الافتراضي). تُستخدم عند تحميل صنف أو سطر للتعديل أو تفريغ اللوحة.
    /// </summary>
    private void _SetExpiryChoice(bool yes)
    {
        _suppressExpiryChoice = true;
        try
        {
            cmbExpiryChoice.SelectedIndex = yes && _productTracksExpiry
                ? ExpiryChoiceYesIndex
                : ExpiryChoiceNoIndex;
        }
        finally
        {
            _suppressExpiryChoice = false;
        }

        ApplyExpiryPolicy();
    }

    /// <summary>
    /// <c>RULE-N217</c> — المركز الوحيد لسياسة حقلي الانتهاء: العنوانان والكومبو والتاريخ ظاهرة دائماً ولا تُخفى؛
    /// كومبو «هل ينتهي؟» يُفعَّل فقط لصنف مسجّل «ينتهي؟ = نعم» بعد بدء المستند وبلا حفظ جارٍ (وإلا يبقى
    /// معطّلاً على «لا»)، وتاريخ الانتهاء يُفعَّل فقط عندما يكون «هل ينتهي؟ = نعم».
    /// </summary>
    private void ApplyExpiryPolicy()
    {
        lblExpiryCaption.Visible = true;
        lblExpiryChoiceCaption.Visible = true;
        cmbExpiryChoice.Visible = true;
        dtpExpiry.Visible = true;

        bool entryEnabled = _documentStarted && !_isSaving;
        bool canChoose = _productTracksExpiry && entryEnabled;

        // صنف لا ينتهي ⇒ الاختيار «لا» إجبارياً (بلا تاريخ محفوظ).
        if (!_productTracksExpiry && cmbExpiryChoice.SelectedIndex != ExpiryChoiceNoIndex)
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

        cmbExpiryChoice.Enabled = canChoose;
        dtpExpiry.Enabled = canChoose && IsExpirySelected;
    }

    /// <summary>
    /// Enter في «هل ينتهي؟»: القائمة المنسدلة المفتوحة تملك Enter (تثبيت العنصر)، وإلا:
    /// «نعم» ⇒ التركيز على تاريخ الانتهاء، «لا» ⇒ إضافة/تحديث السطر إن كان المستند جاهزاً —
    /// ولا يصل Enter إلى زر «حفظ وترحيل» بالخطأ (<c>RULE-N153</c>).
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

        if (_documentStarted && !_isSaving) _AddOrUpdateLine();
    }

    /// <summary>
    /// Enter في تاريخ الانتهاء ⇒ إضافة/تحديث السطر (إن كان المستند بدأ وبلا حفظ جارٍ) —
    /// ولا يفعّل زر «حفظ وترحيل» بالخطأ (<c>RULE-N153</c>).
    /// </summary>
    private void dtpExpiry_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        if (_documentStarted && !_isSaving) _AddOrUpdateLine();
    }

    // ═════════════════════════════════════════════════════════════════
    //  لوحة الإدخال — التنقل بين الحقول
    // ═════════════════════════════════════════════════════════════════

    /// <summary>Enter في الكمية ⇒ تحقق ثم الانتقال إلى تكلفة الوحدة.</summary>
    private void txtQuantity_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        if (!clsValidation.IsPositiveDecimal(txtQuantity.Text)) // GAP-08b — بيت التحقق الواحد (RULE-N169)
        {
            clsDialogs.Warning("الرجاء إدخال كمية صحيحة (أكبر من صفر).");
            txtQuantity.Focus();
            txtQuantity.SelectAll();
            return;
        }

        SelectAllUnitCostText();
    }

    /// <summary>
    /// Enter في تكلفة الوحدة ⇒ إضافة/تحديث السطر ثم العودة إلى الباركود.
    /// والقائمة المنسدلة المفتوحة تملك Enter (تثبيت العنصر وإغلاق القائمة) فلا يُضاف سطر.
    /// </summary>
    private void cmbUnitCost_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        if (_isFillingUnitCostChoices || cmbUnitCost.DroppedDown) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        _AddOrUpdateLine();
    }

    // ═════════════════════════════════════════════════════════════════
    //  لوحة الإدخال — التحقق (بنمط ValidateEntryFields في فاتورة البيع)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// تحقق لوحة الإدخال — نفس نمط <c>ValidateEntryFields</c> في <c>frmAddUpdateSalesInvoice</c>:
    /// صنف محدَّد · وحدة محدَّدة · كمية &gt; 0 (<see cref="clsValidation.IsPositiveDecimal"/>) ·
    /// تكلفة صالحة ≥ 0 (<see cref="clsValidation.TryParseDecimal"/>) — كل فشل = رسالة عربية + تركيز + تحديد.
    /// </summary>
    private bool _ValidateEntryFields()
    {
        if (cmbUnit.Tag is not int productId || productId <= 0)
        {
            clsDialogs.Warning("الرجاء اختيار منتج أولاً (مسح باركود أو F4).");
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return false;
        }

        if (cmbUnit.SelectedValue is not int unitId || unitId <= 0)
        {
            clsDialogs.Warning("الرجاء اختيار الوحدة.");
            cmbUnit.Focus();
            return false;
        }

        if (!clsValidation.IsPositiveDecimal(txtQuantity.Text))
        {
            clsDialogs.Warning("الرجاء إدخال كمية صحيحة (أكبر من صفر).");
            txtQuantity.Focus();
            txtQuantity.SelectAll();
            return false;
        }

        if (!clsValidation.TryParseDecimal(cmbUnitCost.Text, out decimal unitCost) || unitCost < 0m)
        {
            clsDialogs.Warning("الرجاء إدخال تكلفة صحيحة (صفر أو أكثر).");
            SelectAllUnitCostText();
            return false;
        }

        return true;
    }

    // ═════════════════════════════════════════════════════════════════
    //  لوحة الإدخال — إضافة/تحديث/إلغاء السطر
    // ═════════════════════════════════════════════════════════════════

    private void btnAddLine_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        _AddOrUpdateLine();
    }

    private void btnCancelLine_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول

        _EndLineEdit();
        txtBarcode.Focus();
    }

    /// <summary>
    /// إضافة سطر جديد أو تحديث السطر المحمَّل، ثم — طلب المالك — تفريغ لوحة الإدخال وإعادة المؤشر
    /// إلى حقل الباركود (إدخال سريع متتابع).
    /// <para>
    /// <b><c>RULE-N207</c>:</b> يُقرأ <c>ProductUnitDto.ConversionFactor</c> من نفس كائن الوحدة الذي يملأ
    /// <c>cmbUnit</c> (بلا استدعاء خدمة إضافي) ويُخزَّن في عمود <c>Factor</c> الداخلي، ومنه تُشتق الكمية
    /// بالوحدة الأساسية (<c>RULE-N208</c>). ومعامل غير صالح (<c>&lt;= 0</c>) يمنع إضافة السطر لأن الباك-إند
    /// يرفضه ويرفض كل المستند معه.
    /// </para>
    /// </summary>
    private void _AddOrUpdateLine()
    {
        if (!_ValidateEntryFields()) return;

        // RULE-N217 — الحارس الوحيد لقاعدة الإلزام (نفس قانون الباك-إند عند الترحيل):
        // الصنف المسجّل «ينتهي؟ = نعم» لا يُضاف سطره بلا اختيار «نعم» وتحديد تاريخ انتهاء.
        if (_productTracksExpiry && !IsExpirySelected)
        {
            clsDialogs.Warning("تاريخ انتهاء الصلاحية مطلوب لهذا الصنف — الصنف مسجّل أنه ينتهي. اختر «نعم» من «هل ينتهي؟» ثم حدّد التاريخ.");
            cmbExpiryChoice.Focus();
            return;
        }

        decimal factor = (cmbUnit.SelectedItem as ProductUnitDto)?.ConversionFactor ?? 0m;
        if (factor <= 0m)
        {
            clsDialogs.Warning("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            cmbUnit.Focus();
            return;
        }

        int productId = (int)cmbUnit.Tag!;
        int productUnitId = (int)cmbUnit.SelectedValue!;
        decimal quantity = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal parsedQuantity) ? parsedQuantity : 0m;
        decimal unitCost = clsValidation.TryParseDecimal(cmbUnitCost.Text, out decimal parsedCost) ? parsedCost : 0m;

        var row = _FindLineRow(_editingProductId > 0 ? _editingProductId : productId);

        if (row == null)
        {
            // الإضافة **بالاسم** لا بالترتيب: أعمدة الجدول تتغيّر بإضافة أعمدة مشتقة (Factor/BaseQuantity)،
            // فالإضافة الموضعية القديمة كانت ستكتب القيم في أعمدة خاطئة بصمت.
            row = _dtLines.NewRow();
            row["ProductId"] = productId;
            row["Barcode"] = txtBarcode.Text.Trim();
            row["ProductName"] = lblProductName.Text;
            row["TotalCost"] = 0m;                   // يُحسب في _UpdateTotals
            _dtLines.Rows.Add(row);
        }
        else
        {
            // باركود السطر المحفوظ يبقى كما هو: في وضع التعديل قد يكون المستخدم كتب نصاً آخر
            // في حقل الباركود بلا Enter، فلا يُكتب فوق باركود وحدة السطر المحمَّل (يتغيّر فقط عبر
            // بحث باركود ناجح أو تغيير الوحدة أو منتقي الأصناف — وكلها تُعيد تحميل/مزامنة السطر).
            row["ProductId"] = productId;
            row["ProductName"] = lblProductName.Text;
        }

        row["ProductUnitId"] = productUnitId;
        row["UnitName"] = cmbUnit.Text;
        row["Quantity"] = quantity;
        row["Factor"] = factor;
        row["UnitCost"] = unitCost;

        // RULE-N217 — تاريخ انتهاء دفعة السطر (بلا جزء وقت): «هل ينتهي؟ = نعم» ⇒ التاريخ · غير ذلك ⇒ NULL.
        // شرط «الصنف ينتهي؟» معه حتى لا يتسرّب تاريخ إلى سطر صنف لا ينتهي (نفس القاعدة، تفشل مغلقة).
        // عمود الجدول من نوع DateTime فالقيمة الفارغة تُسند DBNull.Value لا null — إسناد null يرمي ArgumentException
        // (نفس نمط frmAddUpdateInventoryAdjustment._AddLineRow).
        if (IsExpirySelected)
            row["ExpiryDate"] = dtpExpiry.Value.Date;
        else
            row["ExpiryDate"] = DBNull.Value;

        _EndLineEdit();
        _UpdateTotals();
        txtBarcode.Focus();
    }

    /// <summary>خروج وضع التعديل: تفريغ اللوحة + إعادة نص زر الإضافة + رفع تظليل السطر.</summary>
    private void _EndLineEdit()
    {
        _editingProductId = 0;
        _ClearEntryPanel();
        btnAddLine.Text = AddLineText;
        _RefreshEditingRowHighlight();
        _UpdateButtonsState();
    }

    private void _ClearEntryPanel()
    {
        // يُفرَّغ قبل إسقاط مصدر الوحدة: معالج تغيير الوحدة يعيد كتابة حقل الباركود من هذا الاحتياطي.
        _baseUnitBarcode = string.Empty;

        txtBarcode.Clear();
        lblProductName.Text = string.Empty;
        cmbUnit.DataSource = null;
        cmbUnit.Tag = null;
        txtQuantity.Text = "1";
        _isFillingUnitCostChoices = true;
        try
        {
            cmbUnitCost.Items.Clear();
            cmbUnitCost.SelectedIndex = -1;
            cmbUnitCost.Text = string.Empty;
        }
        finally
        {
            _isFillingUnitCostChoices = false;
        }
        lblLineTotal.Text = clsFormat.Money(0m);

        _productTracksExpiry = false;   // RULE-N217 — لا صنف محمَّل ⇒ الكومبو والتاريخ معطّلان على «لا»
        _SetExpiryChoice(false);
        dtpExpiry.Value = DateTime.Today;   // لا يورث تاريخ سطر سابق — RULE-N217

        liveTip.Hide(pnlEntry);   // تفقيط حيّ — إخفاء التلميح عند بدء سطر جديد
    }

    /// <summary>
    /// تظليل السطر المحمَّل للتعديل بلون التحديد الحيّ من اللوحة، وإعادة وراثة نمط بقية الأسطر
    /// (<c>Color.Empty</c> — <c>RULE-N179</c>) فلا يبقى لون سطر بعد نهاية التعديل.
    /// </summary>
    private void _RefreshEditingRowHighlight()
    {
        foreach (DataGridViewRow gridRow in dgvLines.Rows)
        {
            bool isEditing = _editingProductId > 0
                && gridRow.DataBoundItem is DataRowView view
                && view.Row.Field<int>("ProductId") == _editingProductId;

            gridRow.DefaultCellStyle.BackColor = isEditing ? GreenThemeHelper.SelectionBack : Color.Empty;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  الشبكة — تحميل سطر للتعديل + حذف سطر
    // ═════════════════════════════════════════════════════════════════

    private void dgvLines_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        _EditSelectedLine();
    }

    private void miEditLine_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        _EditSelectedLine();
    }

    private void miRemoveLine_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        _DeleteSelectedLine();
    }

    private void miPickProduct_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        btnPickProduct.PerformClick();
    }

    /// <summary>حدّ واحد لمعالجة خطأ تحميل السطر (RULE-N205) — يُستهلك من النقر المزدوج وقائمة السياق.</summary>
    private async void _EditSelectedLine()
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        if (dgvLines.CurrentRow?.DataBoundItem is not DataRowView view) return;

        Cursor = Cursors.WaitCursor;
        try
        {
            await _LoadLineForEditingAsync(view.Row);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل السطر للتعديل");
            clsDialogs.Error("حدث خطأ أثناء تحميل السطر. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    /// <summary>تحميل سطر المستند في لوحة الإدخال (D1 — الشبكة للقراءة فقط).</summary>
    private async Task _LoadLineForEditingAsync(DataRow row)
    {
        int productId = row.Field<int>("ProductId");
        var units = await _GetUnitsAsync(productId);

        // RULE-N217 — إعادة تقييم «ينتهي؟» للصنف المحمَّل (من الكاش عادةً) قبل استعادة تاريخ السطر.
        _productTracksExpiry = await _TracksExpiryOfAsync(productId);
        _SetExpiryChoice(false);

        _editingProductId = productId;
        _baseUnitBarcode = _BaseBarcodeOf(units);

        lblProductName.Text = row["ProductName"]?.ToString() ?? string.Empty;

        cmbUnit.Tag = productId;
        _suppressUnitCost = true;
        try
        {
            cmbUnit.DisplayMember = "UnitName";
            cmbUnit.ValueMember = "Id";
            cmbUnit.DataSource = new List<ProductUnitDto>(units);

            int unitId = row["ProductUnitId"] is int savedUnitId ? savedUnitId : 0;
            if (units.Any(u => u.Id == unitId)) cmbUnit.SelectedValue = unitId;
            else if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
        }
        finally
        {
            _suppressUnitCost = false;
        }

        // باركود السطر المحفوظ يبقى كما حُفظ (قد يكون نصاً كتبه المستخدم) — ويُتبع بباركود الوحدة عند تغييرها.
        txtBarcode.Text = row["Barcode"]?.ToString() ?? string.Empty;

        txtQuantity.Text = ExcelCellReadHelper.DecimalOf(row, "Quantity").ToString("G");

        // تكلفة السطر المحفوظة تبقى كما هي: تُملأ قائمة الكومبو لوحدة السطر مع تحديد المطابق دون استبدال النص.
        FillUnitCostChoices(cmbUnit.SelectedItem as ProductUnitDto, savedPrice: ExcelCellReadHelper.DecimalOf(row, "UnitCost"));

        // RULE-N217 — استعادة تاريخ انتهاء السطر المحفوظ (DBNull = بلا تاريخ ⇒ «لا»).
        // الحقل المعطّل (صنف لا ينتهي) يبقى بلا تاريخ عالق حتى لو حمل الصف تاريخاً قديماً.
        if (_productTracksExpiry && row["ExpiryDate"] is DateTime savedExpiry)
        {
            dtpExpiry.Value = savedExpiry;
            _SetExpiryChoice(true);
        }
        else
        {
            _SetExpiryChoice(false);
            dtpExpiry.Value = DateTime.Today;   // سطر محفوظ بلا تاريخ لا يحمل تاريخاً من تحرير سابق — RULE-N217
        }

        _RecalculateLineTotal();

        btnAddLine.Text = UpdateLineText;
        _RefreshEditingRowHighlight();
        _UpdateButtonsState();

        txtBarcode.Focus();
        txtBarcode.SelectAll();
    }

    /// <summary>حذف السطر المحدد بعد تأكيد (قائمة السياق · <kbd>Delete</kbd> على الشبكة).</summary>
    private void _DeleteSelectedLine()
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول — لا حذف أسطر داخل حلقة الترحيل

        if (dgvLines.CurrentRow?.DataBoundItem is not DataRowView view)
        {
            clsDialogs.Info("اختر سطراً من الجدول أولاً.");
            return;
        }

        int productId = view.Row.Field<int>("ProductId");
        if (!clsDialogs.Confirm("هل أنت متأكد من حذف هذا السطر من المستند؟")) return;

        bool wasEditing = _editingProductId == productId;
        _dtLines.Rows.Remove(view.Row);

        if (wasEditing) _EndLineEdit();

        _UpdateTotals();
    }

    // ═════════════════════════════════════════════════════════════════
    //  اختصارات الشاشة
    // ═════════════════════════════════════════════════════════════════

    /// <summary>F4 — داخل لوحة الإدخال: منتقي الأصناف؛ خارجها: حفظ وترحيل.</summary>
    private void _HandleF4()
    {
        if (_isSaving) return;      // قفل إعادة الدخول — لا منتقي ولا حفظ ثانٍ

        if (gbEntry.ContainsFocus)
        {
            if (btnPickProduct.Enabled) btnPickProduct.PerformClick();
            return;
        }

        if (btnSave.Enabled) btnSave.PerformClick();
    }

    /// <summary>Delete — حذف السطر المحدد، ولا يُسحب من أي حقل إدخال (RULE-N47).</summary>
    private void _HandleDeleteLine()
    {
        if (!_documentStarted || _isSaving) return;      // وضع العرض + قفل إعادة الدخول
        if (!dgvLines.ContainsFocus) return;
        _DeleteSelectedLine();
    }

    /// <summary>Esc — إلغاء تعديل السطر إن كان جارياً، وإلا إغلاق الشاشة بعد تأكيد فقدان غير المرحَّل.</summary>
    private void _HandleEscape()
    {
        if (_isSaving) return;      // قفل إعادة الدخول — لا إغلاق أثناء الترحيل

        if (_editingProductId > 0)
        {
            _EndLineEdit();
            txtBarcode.Focus();
            return;
        }

        _CloseScreen();
    }

    // ═════════════════════════════════════════════════════════════════
    //  مستند جديد / إغلاق
    // ═════════════════════════════════════════════════════════════════

    private void btnNew_Click(object? sender, EventArgs e)
    {
        if (_isSaving) return;      // قفل إعادة الدخول — لا تفريغ للمستند داخل حلقة الترحيل

        if (_dtLines.Rows.Count > 0
            && !clsDialogs.Confirm("هل تريد بدء مستند جديد؟ سيتم فقدان الأصناف غير المرحّلة."))
            return;

        _documentStarted = true;    // الخروج من «وضع العرض» — فتح حقول المستند ولوحة الإدخال
        _ResetDocument(keepWarehouse: true);
        _ApplyDocumentState();
        txtBarcode.Focus();
    }

    private void btnClose_Click(object? sender, EventArgs e) => _CloseScreen();

    private void _CloseScreen()
    {
        if (_isSaving) return;      // قفل إعادة الدخول — لا إغلاق/تخلّص من النطاق أثناء الترحيل

        if (_dtLines.Rows.Count > 0
            && !clsDialogs.Confirm("سيتم إغلاق الشاشة وفقدان الأصناف غير المرحّلة. هل تريد المتابعة؟"))
            return;

        Close();
    }

    /// <summary>
    /// D4 — إعادة الشاشة إلى «مستند جديد» على نفس النموذج المفتوح: تفريغ الأسطر ولوحة الإدخال،
    /// إبقاء المخزن المختار، تاريخ اليوم، شريط الوضع «مستند جديد (عدد الأصناف: 0)»، والمؤشر على الباركود.
    /// <para>
    /// المخزن المختار يُستعاد بمعرّفه من نوع <c>short</c> (نفس نوع <c>WarehouseDto.Id</c> في ربط
    /// <see cref="DefaultSelectionHelper"/>)؛ وحالة مربع «افتراضي» تبقى كما ضبطها الربط — فالمربع
    /// لا يكون محدداً إلا والاختيار هو الافتراضي نفسه (RULE-N169).
    /// </para>
    /// </summary>
    private void _ResetDocument(bool keepWarehouse)
    {
        object? selectedWarehouse = keepWarehouse ? cmbWarehouse.SelectedValue : null;

        _editingProductId = 0;
        _dtLines.Rows.Clear();
        _ClearEntryPanel();
        btnAddLine.Text = AddLineText;

        dtpDate.Value = DateTime.Today;
        if (keepWarehouse && selectedWarehouse is short warehouseId)
            cmbWarehouse.SelectedValue = warehouseId;

        // لا تبقى علامة «مطلوب» موروثة من محاولة حفظ سابقة (RULE-N183).
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _UpdateTotals();
        txtBarcode.Focus();
    }

    // ═════════════════════════════════════════════════════════════════
    //  التحقق قبل الحفظ
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// بوابة الحفظ: (1) الحقول المطلوبة — الحكم والعَلم في البيت الواحد <see cref="RequiredFieldHelper"/>
    /// فلا نسخة ثانية لحكم «فارغ» هنا (RULE-N172/N184)، ثم (2) قواعد المستند في <see cref="_ValidateRangeRules"/>.
    /// </summary>
    private bool _ValidateBeforeSave()
    {
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        if (!RequiredFieldHelper.Validate(this))
        {
            // يُوسَم كل ناقص من الـHelper (أيقونة ✗ + الرسالة العربية + ومضة الرفض)، ثم ينتقل المؤشر إلى أوله.
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();

            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
            return false;
        }

        return _ValidateRangeRules();
    }

    /// <summary>
    /// قواعد المستند — **منقولة حرفياً** من التحقق القديم (نفس الرسائل العربية ونفس ترتيب الفحص):
    /// سطر واحد على الأقل · وحدة صالحة لكل سطر · كمية أكبر من صفر — ويُضاف إليها منع الحفظ بسطر
    /// معلَّق في لوحة الإدخال لم يُضَف (حماية من الفقدان الصامت؛ لا وجود له في النسخة القديمة لأنها بلا لوحة إدخال).
    /// ولا حكم على «فارغ» هنا: المخزن حقل مطلوب يملكه <see cref="RequiredFieldHelper"/> وحده (RULE-N172).
    /// </summary>
    private bool _ValidateRangeRules()
    {
        if (_dtLines.Rows.Count == 0)
        {
            clsDialogs.Warning("يرجى إضافة منتج واحد على الأقل.");
            return false;
        }

        foreach (DataRow row in _dtLines.Rows)
        {
            if (row["ProductUnitId"] is not int productUnitId || productUnitId <= 0)
            {
                clsDialogs.Warning("يرجى اختيار الوحدة المناسبة لكل المنتجات.");
                return false;
            }

            if (ExcelCellReadHelper.DecimalOf(row, "Quantity") <= 0m)
            {
                clsDialogs.Warning("الكمية يجب أن تكون أكبر من صفر.");
                return false;
            }
        }

        if (_editingProductId > 0)
        {
            clsDialogs.Warning("هناك تعديل على سطر محمَّل لم يُحدَّث — اضغط «تحديث السطر» أو «إلغاء السطر» أولاً.");
            btnAddLine.Focus();
            return false;
        }

        if (_editingProductId <= 0 && cmbUnit.Tag is int pendingProductId && pendingProductId > 0)
        {
            clsDialogs.Warning("هناك صنف في لوحة الإدخال لم يُضَف إلى المستند — أضِفه أو ألغِه أولاً.");
            cmbUnitCost.Focus();
            return false;
        }

        return true;
    }

    /// <summary>
    /// حارس الترحيل: يرفض حفظ المستند إذا كان أي صنف من سطوره له رصيد حالي أكبر من صفر في المخزن المختار —
    /// «بضاعة أول المدة» تُنشئ الرصيد الأول ولا تُضاف فوق رصيد قائم (<c>RULE-N206</c>).
    /// </summary>
    private async Task<bool> _ValidateNoExistingStockAsync(short warehouseId)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var stockResult = await WarehouseApi.GetStockAsync(warehouseId);
            if (!stockResult.IsSuccess || stockResult.Value == null)
            {
                clsDialogs.Error(stockResult.Error ?? "تعذر التحقق من أرصدة المخزن المختار. يرجى إعادة المحاولة.");
                return false;
            }

            var stockedProducts = new Dictionary<int, decimal>();
            foreach (var stock in stockResult.Value)
            {
                if (stock.Quantity <= 0m) continue;
                stockedProducts[stock.ProductId] = stockedProducts.TryGetValue(stock.ProductId, out decimal existing)
                    ? existing + stock.Quantity
                    : stock.Quantity;
            }

            if (stockedProducts.Count == 0) return true;

            var conflicts = new List<(int ProductId, string Name, decimal Quantity)>();
            foreach (DataRow row in _dtLines.Rows)
            {
                int productId = row["ProductId"] is int id ? id : 0;
                if (productId <= 0 || conflicts.Any(c => c.ProductId == productId)) continue;
                if (!stockedProducts.TryGetValue(productId, out decimal currentQty)) continue;

                string name = row["ProductName"]?.ToString() ?? "-";
                conflicts.Add((productId, name, currentQty));
            }

            if (conflicts.Count == 0) return true;

            const int maxListed = 10;
            string list = string.Join(" · ", conflicts.Take(maxListed).Select(c =>
                $"{c.Name} (رقم {c.ProductId}) — الرصيد الحالي: {clsFormat.Quantity(c.Quantity)}"));
            int remaining = conflicts.Count - maxListed;
            string extra = remaining > 0 ? $" … و{clsFormat.Number(remaining)} صنفاً آخر" : string.Empty;

            clsDialogs.Warning(
                $"لا يمكن حفظ بضاعة أول المدة: الأصناف التالية لها رصيد حالي في المخزن المختار — {list}{extra}. " +
                "احذف هذه الأصناف من المستند أو استخدم تسوية مخزون بدلاً من ذلك.");
            return false;
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  الحفظ والترحيل (المنطق محفوظ حرفياً + إعادة التهيئة D4)
    // ═════════════════════════════════════════════════════════════════

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (!_documentStarted || _isSaving) return;   // لا حفظ/ترحيل قبل بدء المستند ولا أثناءه

        if (!_ValidateBeforeSave()) return;

        if (!clsDialogs.Confirm("هل أنت متأكد من حفظ وترحيل المستند؟ لا يمكن تعديله بعد الترحيل.")) return;

        _isSaving = true;
        _ApplyDocumentState();
        Cursor = Cursors.WaitCursor;

        // معرّف المسودة المُنشأة في هذه المحاولة — يُلغى بصمت عند أي فشل لاحق (لا مسودات معلّقة على إعادة المحاولة).
        int? createdAdjustmentId = null;
        bool resetToNewDocument = false;   // نجح الترحيل وأُعيدت الشاشة إلى «مستند جديد» (D4)

        try
        {
            // نوع القراءة فقط (WarehouseDto.Id = short) — حكم «فارغ» يملكه RequiredFieldHelper وحده (RULE-N172).
            if (cmbWarehouse.SelectedValue is not short warehouseId) return;

            if (!await _ValidateNoExistingStockAsync(warehouseId)) return;
            Cursor = Cursors.WaitCursor;

            var createRequest = new CreateInventoryAdjustmentRequest(
                WarehouseId: warehouseId,
                AdjustmentType: (byte)SalesSystem.Common.Enums.InventoryAdjustmentType.Opening);

            var createResult = await AdjustmentApi.CreateAsync(createRequest);
            if (!createResult.IsSuccess || createResult.Value == null)
            {
                clsDialogs.Error(createResult.Error ?? "حدث خطأ أثناء إنشاء التسوية.");
                return;
            }

            int adjustmentId = createResult.Value.Id;
            createdAdjustmentId = adjustmentId;
            int successCount = 0;
            int failedCount = 0;

            // لقطة من الأسطر قبل الحلقة: أي تغيير مفاجئ للمصدر لا يُبطل التعداد (حزام أمان فوق قفل الأزرار)،
            // ورسالة المتعذر تُقرأ من عدد اللقطة نفسه فلا تصف المستند بحالة تغيّرت في منتصف الترحيل.
            var lines = _dtLines.Rows.Cast<DataRow>().ToList();
            int lineCount = lines.Count;

            foreach (DataRow row in lines)
            {
                int productUnitId = row["ProductUnitId"] is int unitId ? unitId : 0;
                decimal quantity = ExcelCellReadHelper.DecimalOf(row, "Quantity");
                decimal unitCost = ExcelCellReadHelper.DecimalOf(row, "UnitCost");

                if (productUnitId <= 0 || quantity <= 0) continue;

                var lineRequest = new AddInventoryAdjustmentLineRequest(
                    InventoryAdjustmentId: adjustmentId,
                    ProductUnitId: productUnitId,
                    ExpectedQuantity: 0m,
                    ActualQuantity: quantity,
                    UnitCost: unitCost,
                    ExpiryDate: row["ExpiryDate"] as DateTime?);   // RULE-N217 — DBNull ⇒ null

                var lineResult = await AdjustmentApi.AddLineAsync(adjustmentId, lineRequest);
                if (lineResult.IsSuccess)
                    successCount++;
                else
                    failedCount++;   // لا تسقيط صامت: يُحسب ويُبلَّغ قبل الترحيل
            }

            if (successCount == 0)
            {
                await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentApi, adjustmentId);
                clsDialogs.Error("فشل إضافة جميع المنتجات. تحقق من البيانات.");
                return;
            }

            if (failedCount > 0)
            {
                // لا ترحيل بمستند ناقص: تُلغى المسودة الفارغة/الناقصة ويُبلَّغ المستخدم بالعدد الحقيقي.
                await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentApi, adjustmentId);
                clsDialogs.Error(
                    $"تعذر إضافة {clsFormat.Number(failedCount)} من {clsFormat.Number(lineCount)} صنفاً، ولم يُرحَّل المستند. راجع بيانات الأصناف المتعذرة وأعد المحاولة.");
                return;
            }

            var postResult = await AdjustmentApi.PostAsync(adjustmentId);
            if (!postResult.IsSuccess)
            {
                await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentApi, adjustmentId);
                clsDialogs.Error(postResult.Error ?? "حدث خطأ أثناء ترحيل التسوية.");
                return;
            }

            createdAdjustmentId = null;   // رُحِّل المستند فعلاً — لا إلغاء بعده

            string documentNo = string.IsNullOrWhiteSpace(postResult.Value?.AdjustmentNo)
                ? string.Empty
                : $" — رقم المستند: {postResult.Value!.AdjustmentNo}";

            clsDialogs.Success(
                $"تم حفظ وترحيل {clsFormat.Number(successCount)} منتج بنجاح كبضاعة أول المدة.{documentNo}");

            // D4 — الشاشة تبقى مفتوحة وتُعاد إلى مستند جديد (المستند الجديد يبقى مفتوحاً للإدخال).
            _ResetDocument(keepWarehouse: true);
            resetToNewDocument = true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ أثناء حفظ الكميات الافتتاحية");

            if (createdAdjustmentId is int orphanId)
            {
                createdAdjustmentId = null;
                await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentApi, orphanId);
            }

            clsDialogs.Error("حدث خطأ أثناء الحفظ. تم تسجيل التفاصيل.");
        }
        finally
        {
            Cursor = Cursors.Default;
            _isSaving = false;
            _ApplyDocumentState();
            // D4 — المؤشر على الباركود بعد الترحيل؛ يُركَّز بعد إعادة تفعيل الحقول (كانت معطّلة أثناء الحفظ).
            if (resetToNewDocument) txtBarcode.Focus();
        }
    }

    private void dgvLines_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
