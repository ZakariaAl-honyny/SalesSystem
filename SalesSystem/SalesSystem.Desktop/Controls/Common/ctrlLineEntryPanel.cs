using System.ComponentModel;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Models;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Controls.Common;

/// <summary>عنصر اختاره المستخدم من منتقي الأصناف.</summary>
public sealed record PickedProduct(ProductDto Product, ProductUnitDto? Unit);

/// <summary>
/// لوحة «إضافة صنف» أعلى شبكة السطور — <b>بيت واحد</b> للشكل والسلوك معاً (TASK-014 ·
/// <c>RULE-N169</c>…<c>RULE-N172</c>): باركود ⇒ وحدة ⇒ كمية ⇒ سعر ⇒ خصم ⇒ <c>Enter</c>
/// يُضيف السطر ويعيد المؤشر إلى الباركود، بسلوك <c>frmAddUpdateSalesInvoice</c> نفسه.
/// <para>
/// <b>لماذا UserControl؟</b> السلوك نفسه مطلوب في المشتريات والمرتجعين؛ فنسخُه في كل شاشة
/// يصنع أربع نسخ من حكم مالي واحد (<c>RULE-N172</c>). الشاشات الثلاثة تُسند مُفوَّضاتها فقط
/// وتضع المكوّن في مصمّمها — ولا تحمل سطراً من منطق الإدخال.
/// </para>
/// <para>
/// <b>لا خدمة ولا DI:</b> المكوّن لا يعرف أي طبقة — يستقبل مُفوَّضات جاهزة من الحاضن
/// (<see cref="Lines"/> · <see cref="ResolveBarcodeAsync"/> · <see cref="LoadUnitsAsync"/>
/// · <see cref="PriceSelector"/> · <see cref="PickProductAsync"/>)، ويُستهلك كما يُستهلك
/// <c>MoneyTextBox</c> و<c>ctrlCrudToolbar</c> من مصمّم الشاشة (RULE-N05/RULE-N06).
/// </para>
/// <para>
/// <b>حدّ الخطأ (<c>RULE-N205</c>):</b> الحارس الوحيد على معالجات <c>async void</c>
/// (الباركود · سلسلة <c>Enter</c> · زر الإضافة) — ولا <c>try/catch</c> حول قراءة نص أو تحويل رقم.
/// </para>
/// </summary>
public partial class ctrlLineEntryPanel : UserControl
{
    /// <summary>نص زر الإضافة في وضع الإضافة (وضع التعديل: <see cref="UpdateButtonText"/>).</summary>
    private const string AddButtonText = "إضافة السطر";

    /// <summary>نص زر الإضافة في وضع تعديل سطر محمَّل.</summary>
    private const string UpdateButtonText = "تحديث السطر";

    /// <summary>
    /// معرّف الصنف المُعبَّأ حالياً (باركود محلول أو منتقي) — صفر = لا صنف.
    /// <b>لا تُحفظ <c>ProductDto</c> هنا:</b> هوية السطر الظاهرة هي <b>باركود الوحدة</b>
    /// (<c>ProductUnits.Barcode</c>) لا باركود صنف عام (`TASK-031`).
    /// </summary>
    private int _productId;

    /// <summary><c>LineKey</c> السطر المحمَّل للتعديل — <c>null</c> يعني «سطر جديد».</summary>
    private Guid? _editingLineKey;

    /// <summary>حارس إعادة الدخول على الحفظ.</summary>
    private bool _busy;

    /// <summary>يمنع معالج تغيير الوحدة من محو سعر محمَّل (تعديل سطر) أثناء ملء القائمة.</summary>
    private bool _suppressUnitPrice;

    /// <summary>حالة إظهار حقل «الانتهاء» (يُقرأ منها ولو كان المكوّن نفسه مخفياً).</summary>
    private bool _showExpiry;

    /// <summary>
    /// هل صنف اللوحة الحالي مسجَّل «ينتهي؟ = نعم» (<c>Product.TrackExpiry</c> — <c>RULE-N217</c>)؟
    /// يُعاد حسابه عند تثبيت صنف (<see cref="FillPanel"/>) وعند تحميل سطر للتعديل (<see cref="BeginEdit"/>)
    /// وعند الحفظ (<see cref="EnsureExpiry"/>) — فلا يبقى حكماً قديماً من صنف سابق.
    /// </summary>
    private bool _tracksExpiryProduct;

    public ctrlLineEntryPanel()
    {
        InitializeComponent();
        ApplyUiTheme();
        ResetPanel();
    }

    // ── عقد الحاضن (يُسند في مُنشئ الشاشة — لا مصمّم ولا DI) ─────────────────

    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    /// <summary>سطور المستند الحيّة — تُضاف وتُحدَّث من هنا في مكان واحد.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public BindingList<InvoiceLineItem>? Lines { get; set; }

    /// <summary>
    /// بحث الباركود: يُعيد <b>حلّ الباركود</b> — الصنف + الوحدة التي تملك هذا الباركود
    /// (<c>ProductUnits.Barcode</c> هو مصدر الباركود الوحيد — `TASK-031`) — أو <c>null</c>
    /// حين لا يوجد (فيُفتح المنتقي).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<string, Task<BarcodeResolutionDto?>>? ResolveBarcodeAsync { get; set; }

    /// <summary>تحميل وحدات الصنف من عقد الحاضن.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int, Task<IReadOnlyList<ProductUnitDto>>>? LoadUnitsAsync { get; set; }

    /// <summary>سعر الوحدة: الشراء = CostPrice، البيع = SalePrice.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<ProductUnitDto, decimal>? PriceSelector { get; set; }

    /// <summary>فتح منتقي الأصناف وإرجاع ما اختاره المستخدم (أو <c>null</c> عند الإلغاء).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<Task<PickedProduct?>>? PickProductAsync { get; set; }

    /// <summary>هل يُسمح بالإدخال الآن؟ (وضع الإضافة، المستند غير مرحّل) — الافتراضي: نعم دائماً.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<bool> IsEditable { get; set; } = static () => true;

    /// <summary>إعادة حساب مجاميع المستند بعد أي تغيير في السطور.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action? TotalsChanged { get; set; }

    /// <summary>
    /// إظهار حقل «الانتهاء» **فرضاً** بغض النظر عن الصنف (تجاوز صريح) — الشاشة التي لا تحتاجه
    /// لا تمسّه (الافتراضي <c>false</c>)، فيظهر الحقل للصنف «ينتهي؟ = نعم» عبر <see cref="TracksExpiry"/>.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowExpiry
    {
        get => _showExpiry;
        set
        {
            _showExpiry = value;
            ApplyExpiryVisibility();
        }
    }

    /// <summary>
    /// هل الصنف يُتبَّع بالصلاحية؟ المصدر <c>Product.TrackExpiry</c> — يُسند من الحاضن.
    /// <c>null</c> = لا سياسة: يبقى السلوك القديم (الحقل يظهر فقط عند <see cref="ShowExpiry"/>).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<int, bool>? TracksExpiry { get; set; }

    /// <summary>
    /// فحص إضافي قبل تثبيت السطر (كفاية المخزون…) يستقبل <b>السطر المرشَّح</b> كاملاً.
    /// <c>false</c> = لا تغيير ولا تفريغ ولا إبلاغ ولا تحريك تركيز — الشاشة تكون قالت كلمتها
    /// (رسالتها العربية وموضع تركيزها) بنفسها. <c>null</c> = لا فحص، والسطر يمرّ.
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Func<InvoiceLineItem, Task<bool>>? BeforeCommit { get; set; }

    /// <summary>هل اللوحة تحمّل سطراً للتعديل؟</summary>
    public bool IsEditing => _editingLineKey.HasValue;

    /// <summary>يُطلقها الحفظ بعد إضافة سطر أو دمج كميته أو تحديثه في مكانه.</summary>
    public event EventHandler? LineCommitted;

    /// <summary>
    /// السطر الذي وقع عليه آخر إبلاغ (<see cref="LineCommitted"/>): السطر المُضاف أو المُحدَّث
    /// أو المزيدة كميته بالمسح السريع — يُقرأ من معالج الحدث (الحدث نفسه بلا حمولة EventArgs ثابتة).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public InvoiceLineItem? CommittedLine { get; private set; }

    /// <summary>نص عنوان حقل السعر — شاشة الشراء تضبطه «سعر التكلفة:».</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PriceCaption
    {
        get => lblPriceCaption.Text;
        set => lblPriceCaption.Text = value;
    }

    // ── المظهر ───────────────────────────────────────────────────────────────

    /// <summary>الثيم (RULE-N50): آخر خطوة دائماً هي <c>GreenThemeHelper.Apply</c> — ولا لون هنا.</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);
    }

    /// <summary>حكم الإظهار الواحد: تجاوز الحاضن الصريح <b>أو</b> صنف مسجَّل «ينتهي؟ = نعم».</summary>
    private bool ShouldShowExpiry => _showExpiry || _tracksExpiryProduct;

    /// <summary>
    /// البيت الواحد لظهور حقل «الانتهاء» (<c>RULE-N169</c>): العنوان والتقويم معاً — يُستدعى بعد كل
    /// تغيير في <see cref="_showExpiry"/> أو <see cref="_tracksExpiryProduct"/>.
    /// </summary>
    private void ApplyExpiryVisibility()
    {
        lblExpiryCaption.Visible = ShouldShowExpiry;
        dtpExpiry.Visible = ShouldShowExpiry;
    }

    // ── العقد العام ──────────────────────────────────────────────────────────

    /// <summary>يعيد المؤشر إلى الباركود مع تحديد ما فيه — نهاية كل سطر وبدايته.</summary>
    public void FocusBarcode()
    {
        txtBarcode.Focus();
        txtBarcode.SelectAll();
    }

    /// <summary>
    /// يحمّل سطراً موجوداً في اللوحة لتعديله. <b>لا يُعدَّل السطر هنا:</b> التغيير يقع في
    /// الحفظ وحده، فـ<see cref="CancelEdit"/> لا يحتاج نسخة احتياطية.
    /// </summary>
    public void BeginEdit(InvoiceLineItem line)
    {
        if (line is null) return;

        _productId = 0;                        // الهوية تأتي من السطر نفسه حتى يمسح المستخدم باركوداً
        _editingLineKey = line.LineKey;

        txtBarcode.Text = line.Barcode ?? line.ProductCode ?? string.Empty;
        txtItemCode.Text = line.ProductCode ?? string.Empty;
        lblProductName.Text = line.ProductName ?? string.Empty;
        txtQuantity.Text = line.Quantity.ToString("0.###");
        txtPrice.Text = line.UnitPrice.ToString("0.###");
        txtDiscount.Text = line.DiscountAmount.ToString("0.###");
        dtpExpiry.Checked = line.ExpiryDate.HasValue;
        if (line.ExpiryDate.HasValue) dtpExpiry.Value = line.ExpiryDate.Value;

        // تعديل سطر لصنف «ينتهي؟ = نعم» ⇒ يُظهر حقل الانتهاء بتاريخه المحفوظ (RULE-N217).
        _tracksExpiryProduct = TracksExpiry?.Invoke(line.ProductId) == true;
        ApplyExpiryVisibility();

        btnAddLine.Text = UpdateButtonText;
        btnCancelLine.Enabled = true;

        txtQuantity.Focus();
        txtQuantity.SelectAll();

        // الوحدات تُحمَّل بلا حجب الواجهة؛ وقائمة الوحدات لا تمسّ سعر السطر المحمَّل (_suppressUnitPrice).
        _ = LoadUnitsForEditAsync(line);
    }

    /// <summary>يُلغي التعديل ويُفرّغ اللوحة ويعيد المؤشر إلى الباركود.</summary>
    public void CancelEdit()
    {
        ResetPanel();
        FocusBarcode();
    }

    /// <summary>يُفرّغ اللوحة إلى حالة سطر جديد (بلا لمس سطور المستند).</summary>
    public void ResetPanel()
    {
        txtBarcode.Clear();
        txtItemCode.Clear();
        lblProductName.Text = string.Empty;

        _suppressUnitPrice = true;
        try { cmbUnit.DataSource = null; }
        finally { _suppressUnitPrice = false; }

        txtQuantity.Text = "1";
        txtPrice.Clear();
        txtDiscount.Text = "0";
        dtpExpiry.Checked = false;
        lblLineTotal.Text = clsFormat.Money(0m);

        _productId = 0;
        _editingLineKey = null;

        // سطر جديد = لا صنف ⇒ لا سياسة انتهاء؛ والحقل يظهر فقط إن فرضه الحاضن (ShowExpiry).
        _tracksExpiryProduct = false;
        ApplyExpiryVisibility();

        btnAddLine.Text = AddButtonText;
        btnCancelLine.Enabled = false;
    }

    // ── التفعيل/التعطيل: تعطيل المكوّن يُعطّل كل حقوله (Control.Enabled) ──────

    /// <summary>عند تعطيل اللوحة يُلغى التعديل أولاً — فلا تبقى سطور نصف معدَّلة.</summary>
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);

        if (!Enabled) CancelEdit();
    }

    // ── الحفظ ────────────────────────────────────────────────────────────────

    /// <summary>هل أسند الحاضن كل ما يحتاجه الإدخال؟ غير المسند = لا فعل (لا استثناء للمستخدم).</summary>
    private bool IsReady =>
        Lines is not null
        && ResolveBarcodeAsync is not null
        && LoadUnitsAsync is not null
        && PriceSelector is not null
        && PickProductAsync is not null;

    /// <summary>
    /// الحفظ الوحيد: تحقق ⇒ قصّ الخصم على قيمة السطر ⇒ <b>سطر مرشَّح</b> ⇒ فحص الحاضن
    /// (<see cref="BeforeCommit"/>) ⇒ <b>دمج كمية</b> لسطر بنفس (الصنف + الوحدة) ⇒ إضافة/تحديث
    /// ⇒ تفريغ اللوحة ⇒ إعادة المجاميع ⇒ باركود.
    /// </summary>
    private async Task AddOrUpdateAsync()
    {
        if (!IsReady) return;
        if (!IsEditable()) return;
        if (_busy) return;

        _busy = true;
        try
        {
            await CommitAsync();
        }
        finally
        {
            _busy = false;
        }
    }

    private async Task CommitAsync()
    {
        var lines = Lines!;

        var editingLine = _editingLineKey is { } key
            ? lines.FirstOrDefault(l => l.LineKey == key)
            : null;

        // في التعديل: السطر نفسه هو دليل الصنف (اللوحة لا تحمل هوية الصنف للوهلة الأولى).
        if (_productId == 0 && editingLine is null)
        {
            clsDialogs.Warning("اختر الصنف أولاً بالباركود أو بمفتاح F4.");
            FocusBarcode();
            return;
        }

        // ── تكامل البيانات (بلاغ المراجعة 2026-11-18) ──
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

        if (barcodeChanged && !await ResolveTypedBarcodeAsync(typedBarcode)) return;

        if (!EnsureUnitSelected()) return;
        if (!EnsureExpiry()) return;
        if (!EnsureQuantity()) return;
        if (!EnsurePrice()) return;
        if (!EnsureDiscount()) return;

        // الحكم وقع في Ensure* أعلاه — والقراءة هنا من نفس بيت التحقق (RULE-N169).
        _ = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal quantity);
        _ = clsValidation.TryParseDecimal(txtPrice.Text, out decimal price);
        _ = clsValidation.TryParseDecimal(txtDiscount.Text, out decimal discount);

        var unit = (ProductUnitDto)cmbUnit.SelectedItem!;
        int productId = _productId > 0 ? _productId : editingLine!.ProductId;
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

        // السطر المرشَّح: كل قيم السطر قبل أي مساس بالسطور — وهو نفسه ما يفحصه الحاضن وما يُثبَّت.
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
            ExpiryDate = dtpExpiry.Checked ? dtpExpiry.Value.Date : (DateTime?)null
        };

        // فحص الحاضن (كفاية المخزون…) **قبل** أي مساس: إرجاعه false = لا تغيير ولا تفريغ ولا إبلاغ،
        // واستثناءه يُلتقط عند حدّ المعالج (RULE-N205) فيُظهر الرسالة العربية العامة ويلغي الحفظ
        // كاملاً — فلا نصف تثبيت.
        var beforeCommit = BeforeCommit;
        if (beforeCommit is not null && !await beforeCommit(candidate)) return;

        // ── دمج الكمية: نفس (الصنف + الوحدة) ⇒ لا سطر ثانٍ ──
        if (editingLine is null)
        {
            var existing = lines.FirstOrDefault(
                l => l.ProductId == candidate.ProductId && l.ProductUnitId == candidate.ProductUnitId);
            if (existing is not null)
            {
                existing.Quantity += candidate.Quantity;
                if (candidate.DiscountAmount > 0m) existing.DiscountAmount = candidate.DiscountAmount;
                existing.ExpiryDate = candidate.ExpiryDate;

                NotifyCommitted(existing);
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

        NotifyCommitted(committedLine);
    }

    /// <summary>
    /// يحلّ باركوداً مكتوباً في اللوحة **وقت الحفظ** (لم يمرّ على <c>Enter</c>) ويطبّق وحدة صنفه على اللوحة:
    /// الصنف والوحدة والاسم والباركود والسعر من **حلّ الباركود**، والكمية/الخصم كما كتبهما المستخدم.
    /// <c>false</c> = الباركود غير مسجّل ⇒ لا يُغيَّر شيء ويبقى التركيز في حقل الباركود
    /// (فلا يُكتب نص باركود بجانب <c>ProductId</c> لصنف آخر).
    /// </summary>
    private async Task<bool> ResolveTypedBarcodeAsync(string typedBarcode)
    {
        var resolution = await ResolveBarcodeAsync!(typedBarcode);
        if (resolution is null)
        {
            clsDialogs.Warning("الباركود المكتوب غير مسجّل — امسح الباركود ثم اضغط Enter لتأكيد الصنف.");
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return false;
        }

        var units = await LoadUnitsCoreAsync(resolution.ProductId);
        if (txtBarcode.IsDisposed) return false;

        // لا مسار سريع هنا: تعبئة لتأكيد هوية السطر قبل تثبيته نفسه، والكمية تبقى كما كتبها المستخدم.
        FillPanel(
            resolution.ProductId,
            resolution.ProductName,
            units,
            PickUnit(units, null, resolution.ProductUnitId),
            typedBarcode);

        return true;
    }

    /// <summary>
    /// نهاية أي حفظ ناجح: تسجيل السطر المُثبَّت ⇒ تفريغ اللوحة ⇒ إعادة المجاميع ⇒ باركود ⇒ إبلاغ الحاضن.
    /// </summary>
    private void NotifyCommitted(InvoiceLineItem line)
    {
        CommittedLine = line;
        ResetPanel();
        TotalsChanged?.Invoke();
        FocusBarcode();
        LineCommitted?.Invoke(this, EventArgs.Empty);
    }

    // ── الصنف والوحدات ───────────────────────────────────────────────────────

    private async Task PickAndApplyAsync()
    {
        var picked = await PickProductAsync!();
        if (picked is null) return;

        await ApplyResolvedProductAsync(picked.Product.Id, picked.Product.Name, picked.Unit, null, null);
    }

    /// <summary>
    /// طريق الإدخال الواحد بعد حلّ الصنف (باركود أو منتقي): تُحمَّل الوحدات **مرة واحدة**،
    /// ثم إما <b>المسار السريع</b> (+1 لسطر بنفس الصنف والوحدة) أو تعبئة اللوحة للمسار الكامل.
    /// <para>
    /// الوحدة تُختار من <paramref name="preferredUnit"/> (المنتقي) أو <paramref name="preferredUnitId"/>
    /// — وهي <c>BarcodeResolutionDto.ProductUnitId</c> أي الوحدة <b>التي تملك الباركود المسموح</b>
    /// (<c>TASK-031</c>) — في بيت الحكم الواحد <see cref="PickUnit"/>، ثم الأساسية ثم الأولى.
    /// </para>
    /// </summary>
    private async Task ApplyResolvedProductAsync(
        int productId,
        string productName,
        ProductUnitDto? preferredUnit,
        int? preferredUnitId,
        string? typedBarcode)
    {
        if (!IsReady) return;

        var units = await LoadUnitsCoreAsync(productId);
        if (txtBarcode.IsDisposed) return;

        var unitToSelect = PickUnit(units, preferredUnit, preferredUnitId);

        // ── المسار السريع (أمر المالك 2026-11-18): «إدخال الصنف نفسه مرة أخرى ⇒ الكمية +1» ──
        // لا تعبئة للوحة ولا رسالة ولا تمرير على BeforeCommit — والسطر يُبلَّغ عنه بالحدث
        // ويُعاد التركيز إلى الباركود جاهزاً للصنف التالي (تحقّق الشاشة عند الحفظ يبقى كما هو).
        if (!IsEditing && unitToSelect is not null && TryIncrementExisting(productId, unitToSelect))
        {
            txtBarcode.Clear();
            txtBarcode.Focus();
            txtBarcode.SelectAll();
            return;
        }

        FillPanel(productId, productName, units, unitToSelect, typedBarcode);

        txtQuantity.Text = "1";
        txtQuantity.Focus();
        txtQuantity.SelectAll();
    }

    /// <summary>
    /// المسار السريع: سطر قائم بنفس (الصنف + الوحدة) ⇒ كميته +1 بالضبط، بلا رسالة وبلا لمس اللوحة.
    /// يُعيد <c>false</c> إن لم يوجد سطر مطابق ⇒ يمرّ الإدخال إلى المسار الكامل كما كان.
    /// <para>
    /// <b>لا يُنفّذ</b> <see cref="BeforeCommit"/>: لا يدخل المستندَ إلا وحدة واحدة، والفحص المسبق
    /// للشاشة (كفاية المخزون) يبقى على الحفظ، فلا تُقاطع عملية المسح برسالة وسط الإدخال السريع.
    /// </para>
    /// </summary>
    private bool TryIncrementExisting(int productId, ProductUnitDto unit)
    {
        var lines = Lines;
        if (lines is null) return false;

        var existing = lines.FirstOrDefault(l => l.ProductId == productId && l.ProductUnitId == unit.Id);
        if (existing is null) return false;

        existing.Quantity += 1m;

        CommittedLine = existing;
        TotalsChanged?.Invoke();
        LineCommitted?.Invoke(this, EventArgs.Empty);
        return true;
    }

    /// <summary>
    /// وحدة الصنف المختارة: وحدة المنتقي إن أُرسلت، ثم <b>الوحدة التي تملك الباركود المسموح</b>
    /// (<c>preferredUnitId</c> من <c>BarcodeResolutionDto.ProductUnitId</c>)، ثم الوحدة الأساسية، ثم الأولى —
    /// <b>حكم واحد</b> يستهلكه المساران (السريع والكامل) و<see cref="LoadUnitsForEditAsync"/>
    /// و<see cref="ResolveTypedBarcodeAsync"/> (<c>TASK-031</c>).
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
    private async Task<IReadOnlyList<ProductUnitDto>> LoadUnitsCoreAsync(int productId)
    {
        IReadOnlyList<ProductUnitDto> units = Array.Empty<ProductUnitDto>();

        var form = FindForm();
        if (form is not null) form.Cursor = Cursors.WaitCursor;
        try
        {
            units = await LoadUnitsAsync!(productId);
        }
        finally
        {
            if (form is not null && !form.IsDisposed) form.Cursor = Cursors.Default;
        }

        return units;
    }

    /// <summary>
    /// تعبئة اللوحة بهوية السطر: الاسم والسعر من <b>الوحدة المختارة</b>، و<c>txtItemCode</c> و<c>txtBarcode</c>
    /// يحملان باركود تلك الوحدة (<c>ProductUnits.Barcode</c> — <c>TASK-031</c>)؛ والباركود المسموح يبقى كما هو
    /// في الحقل، ولا يُلفَّق باركود من الصنف. الكمية لا تُمسّ هنا — كل مسار يضبطها بنفسه.
    /// </summary>
    private void FillPanel(
        int productId,
        string productName,
        IReadOnlyList<ProductUnitDto> units,
        ProductUnitDto? unitToSelect,
        string? scannedBarcode)
    {
        FillUnitCombo(units, unitToSelect);

        _productId = productId;
        lblProductName.Text = productName;

        // سياسة الصلاحية من الصنف المُثبَّت الآن — نقطة واحدة لكل مسارات الحلّ (باركود · منتقي) — RULE-N217.
        _tracksExpiryProduct = TracksExpiry?.Invoke(productId) == true;
        ApplyExpiryVisibility();

        string unitBarcode = UnitBarcode(unitToSelect);
        txtItemCode.Text = unitBarcode.Length > 0 ? unitBarcode : productName;

        string barcodeText = scannedBarcode?.Trim() ?? string.Empty;
        txtBarcode.Text = barcodeText.Length > 0 ? barcodeText : unitBarcode;

        txtPrice.Text = unitToSelect is null
            ? string.Empty
            : PriceSelector!(unitToSelect).ToString("0.###");
    }

    /// <summary>
    /// باركود الوحدة — <b>مصدر هوية السطر الوحيد</b> (<c>ProductUnits.Barcode</c>): <c>Product.Barcode</c>
    /// لم يبقَ عموداً، و<c>ProductDto.Barcode</c> مجرّد اشتقاق لباركود الوحدة الأساسية — فيكون خطأً حين
    /// يُمسح باركود كرتون (<c>TASK-031</c>).
    /// </summary>
    private static string UnitBarcode(ProductUnitDto? unit) => unit?.Barcode?.Trim() ?? string.Empty;

    /// <summary>ملء قائمة الوحدات واختيار وحدة (بلا لمس السعر المعروض — يُعاد ضبطه بعد الاستدعاء).</summary>
    private void FillUnitCombo(IReadOnlyList<ProductUnitDto> units, ProductUnitDto? selected)
    {
        _suppressUnitPrice = true;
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
            _suppressUnitPrice = false;
        }
    }

    /// <summary>تحميل وحدات سطر محمَّل للتعديل — بلا حجب الواجهة وبلا مسّ السعر/الكمية.</summary>
    private async Task LoadUnitsForEditAsync(InvoiceLineItem line)
    {
        var loader = LoadUnitsAsync;
        if (loader is null) return;

        try
        {
            var units = await loader(line.ProductId);
            if (cmbUnit.IsDisposed) return;

            FillUnitCombo(units, PickUnit(units, null, line.ProductUnitId));
        }
        catch (Exception)
        {
            // حدّ الخطأ لمسار بلا منتظِر: لا يُسقط الشاشة ولا يكشف تفاصيل الاستثناء.
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    // ── لوحة المفاتيح ────────────────────────────────────────────────────────

    /// <summary>
    /// <c>RULE-N193</c> — <c>Enter</c> يجب أن يُعلَن مفتاح إدخال على كل حقل، وإلا ابتلعه
    /// <c>AcceptButton</c> في <c>ProcessDialogKey</c> قبل وصوله إلى <c>KeyDown</c>.
    /// </summary>
    private void Entry_PreviewKeyDown(object? sender, PreviewKeyDownEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None) return;

        // القائمة المنسدلة المفتوحة تملك Enter (تُثبّت العنصر وتُغلق القائمة)
        if (ReferenceEquals(sender, cmbUnit) && cmbUnit.DroppedDown) return;

        // تقويم الانتهاء: يُعلَن المفتاح فقط والحقل هو المركَّز — والنافذة المنبثقة للتقويم
        // نافذة مستقلة تملك Enter بنفسها (لا يوجد علم «منسدل» على DateTimePicker).
        if (ReferenceEquals(sender, dtpExpiry) && !dtpExpiry.Focused) return;

        e.IsInputKey = true;
    }

    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (cmbUnit.DroppedDown) return;
        if (!IsReady) return;

        try
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                string barcode = txtBarcode.Text.Trim();
                if (barcode.Length == 0)
                {
                    await PickAndApplyAsync();
                    return;
                }

                var resolution = await ResolveBarcodeAsync!(barcode);
                if (resolution is null)
                {
                    // باركود غير مسجّل ⇒ منتقي الأصناف (نمط الشاشة المرجعية) لا تحذير نصف تعبئة
                    await PickAndApplyAsync();
                    return;
                }

                // الوحدة المالكة للباركود تُختار داخل اللوحة وحدها (PickUnit) — TASK-031.
                await ApplyResolvedProductAsync(
                    resolution.ProductId,
                    resolution.ProductName,
                    null,
                    resolution.ProductUnitId,
                    barcode);
                return;
            }

            if (e.KeyCode == Keys.F4)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                await PickAndApplyAsync();
                return;
            }

            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CancelEdit();
            }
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
        // تقويم الانتهاء: لا يُعالَج Enter إلا والحقل هو المركَّز (المنبثقة تملك Enter بنفسها)
        if (ReferenceEquals(sender, dtpExpiry) && !dtpExpiry.Focused) return;
        if (!IsReady) return;

        try
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                CancelEdit();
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
                FocusAndSelect(txtPrice);
                return;
            }

            if (ReferenceEquals(sender, txtPrice))
            {
                if (!EnsurePrice()) return;
                FocusAndSelect(txtDiscount);
                return;
            }

            if (ReferenceEquals(sender, txtDiscount))
            {
                if (!EnsureDiscount()) return;

                if (dtpExpiry.Visible)
                {
                    dtpExpiry.Focus();
                    return;
                }

                await AddOrUpdateAsync();
                return;
            }

            if (ReferenceEquals(sender, dtpExpiry))
            {
                await AddOrUpdateAsync();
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
    /// <c>RULE-N217</c>: تاريخ الانتهاء إلزامي **فقط** للصنف المسجَّل «ينتهي؟ = نعم» — والحكم
    /// يُقرأ من الصنف الحالي هنا (لا من تعبئة سابقة) فلا يمرّ صنف إنتهاؤه مطلوب.
    /// </summary>
    private bool EnsureExpiry()
    {
        // الصنف الحالي: المعبَّأ، وإلا صنف السطر المحمَّل للتعديل (اللوحة تُصفّر _productId في BeginEdit).
        int currentProductId = _productId > 0
            ? _productId
            : (_editingLineKey is { } key
                ? Lines?.FirstOrDefault(l => l.LineKey == key)?.ProductId ?? 0
                : 0);
        _tracksExpiryProduct = TracksExpiry?.Invoke(currentProductId) == true;
        ApplyExpiryVisibility();

        if (!_tracksExpiryProduct) return true;
        if (dtpExpiry.Checked) return true;

        clsDialogs.Warning("تاريخ انتهاء الصلاحية مطلوب لهذا الصنف — الصنف مسجّل أنه ينتهي.");
        dtpExpiry.Focus();
        return false;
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
        if (clsValidation.TryParseDecimal(txtPrice.Text, out decimal price) && price >= 0m) return true;

        clsDialogs.Warning("السعر لا يمكن أن يكون سالباً.");
        txtPrice.Focus();
        txtPrice.SelectAll();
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

    // ── المعاينة الحيّة والأزرار ─────────────────────────────────────────────

    private void cmbUnit_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressUnitPrice) return;
        if (cmbUnit.SelectedItem is not ProductUnitDto unit) return;

        // هوية السطر = باركود وحدته (TASK-031): يُزامن الحقل المرئي مع الوحدة المختارة — وإلا التُقط
        // باركود وحدة أخرى عند الحفظ كأنه «باركود مكتوب لم يُحلّ» فأُعيدت الوحدة صامتة.
        txtBarcode.Text = UnitBarcode(unit);

        var selector = PriceSelector;
        if (selector is null) return;

        txtPrice.Text = selector(unit).ToString("0.###");
    }

    /// <summary>معاينة إجمالي السطر: (كمية × سعر) − خصم، وما لا يُقرأ يُحسب صفراً.</summary>
    private void Entry_Amount_TextChanged(object? sender, EventArgs e)
    {
        _ = clsValidation.TryParseDecimal(txtQuantity.Text, out decimal quantity);
        _ = clsValidation.TryParseDecimal(txtPrice.Text, out decimal price);
        _ = clsValidation.TryParseDecimal(txtDiscount.Text, out decimal discount);

        lblLineTotal.Text = clsFormat.Money((quantity * price) - discount);
    }

    private async void btnAddLine_Click(object? sender, EventArgs e)
    {
        try
        {
            await AddOrUpdateAsync();
        }
        catch (Exception)
        {
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private void btnCancelLine_Click(object? sender, EventArgs e) => CancelEdit();
}
