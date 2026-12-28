using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// «طباعة باركود الأصناف» — معاينة ملصق الباركود لصنف من دليل الأصناف الحقيقي.
/// الهيكل (RULE-N79 / RULE-N135…N138): العنوان ← أوامر الملصق ← بيانات الملصق ← معاينة الملصق.
/// RULE-N42: Enter في حقل الباركود = بحث فوري، ويبقى التركيز في الحقل جاهزاً للمسح التالي.
/// RULE-N191/N194/N180: Enter يمشي بترتيب العرض ثم يُسلِّم التركيز لزر الإجراء بلا تنفيذ،
/// والحقول المطلوبة تُغذّى من البيت الواحد <see cref="RequiredFieldHelper"/> (لا حكم محلي في الشاشة).
/// <para>
/// <b>مصدر البيانات:</b> منتقي الأصناف <c>frmProductSelection</c> (يُفتح من DI) للاختيار اليدوي،
/// و<see cref="IProductDesktopService.ResolveBarcodeAsync"/> للبحث بالباركود،
/// و<see cref="IProductDesktopService.GetByIdAsync"/> لتحميل الصنف الممسوح. الباركود لم يعد على
/// مستوى الصنف (قرار المالك 2026-11-20): مصدره الوحيد <c>ProductUnits.Barcode</c>، فالبحث يعيد
/// الصنف **ووحدته** (الكرتون/العلبة/الوحدة الأساسية) ومعامل تحويلها، والملصق يطبع باركود تلك الوحدة
/// نفسها ولا يُستبدل أبداً بباركود الوحدة الأساسية.
/// لا يُولَّد ولا يُختلق أي باركود: الباركود المعروض هو المسجَّل في الدليل فعلاً.
/// </para>
/// <para>
/// <b>الطباعة:</b> لا توجد خدمة طباعة في هذه النسخة — الضغط على «طباعة الملصقات» يعرض رسالة عربية
/// صريحة بأن الطباعة غير موصولة، ولا يدّعي نجاحاً.
/// </para>
/// </summary>
public partial class frmInventoryBarcode : Form
{
    private readonly IServiceProvider _serviceProvider;

    /// <summary>الصنف المحدد حالياً (من منتقي الأصناف أو من مسح باركود) — <c>null</c> قبل الاختيار.</summary>
    private ProductDto? _selectedProduct;

    /// <summary>الباركود المراد طباعته: باركود الوحدة المحلولة من المسح، أو باركود الوحدة الأساسية عند الاختيار اليدوي.</summary>
    private string _labelBarcode = string.Empty;

    /// <summary>
    /// نتيجة حلّ الباركود الممسوح — تحمل <b>الوحدة</b> التي يخصّها الباركود واسمها ومعامل تحويلها
    /// (مصدرها <c>ProductUnits.Barcode</c>؛ الصنف نفسه لا يملك باركوداً — قرار المالك 2026-11-20).
    /// تُصفَّر عند أي اختيار يدوي من منتقي الأصناف كي لا تُنسَب وحدة مسحٍ سابق للصنف المختار الآن.
    /// </summary>
    private BarcodeResolutionDto? _resolution;

    /// <summary>نص شريط العنوان الأساسي — تُضاف إليه حالة الصنف المحدد (RULE-N44).</summary>
    private const string FormTitle = "طباعة باركود الأصناف";

    public frmInventoryBarcode(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // RULE-N191 — Enter داخل «بيانات الملصق» يمشي بترتيب العرض (صفاً صفاً من اليمين لليسار) ثم
        // يُسلِّم التركيز لزر الإجراء بلا تنفيذ (RULE-N147). ومعالج الباركود في الشاشة مُوصَّل من
        // المصمّم **قبل** هذا السطر، فيرى Enter أولاً ويستهلكه (e.Handled) فلا ينقل الـHelper التركيز
        // أيضاً — تنفيذ الأمرين بضغطة واحدة هو نفس عيب PILOT-13 (RULE-N193 / RULE-N42).
        KeyboardHelper.WireEnterAsTab(gbInfo, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));
        KeyboardHelper.WireArrowNavigation(this);

        // RULE-N43 — مظهر واضح للأزرار المعطّلة.
        KeyboardHelper.WireButtonDisabledVisual(btnPrint, btnClose, btnPickProduct);

        // RULE-N47 — Esc يغلق الشاشة (لا «جديد/تحديث/ترحيل» على هذه الشاشة).
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.Escape, () => { if (btnClose.Enabled) btnClose.PerformClick(); }
        ));

        // RULE-N180…N183 — الحقول المطلوبة في البيت الواحد: أيقونة ✗ + رسالة + ومضة رفض عند مغادرة
        // حقل مطلوب فارغ، و«الحقل الفارغ يحجب Enter» (RULE-N194) بلا أي حكم محلي في هذه الشاشة.
        // ترتيب الاستدعاء إلزامي: **بعد** WireFocusHighlight و**قبل** GreenThemeHelper.Apply (RULE-N183).
        RequiredFieldHelper.Attach(this, errorProvider,
            // الشرط: الصنف مطلوب ما دام حقل الباركود فارغاً — أي لا مسح باركود جارٍ. أثناء المسح يكون نص
            // الباركود في الحقل والصنف يُحدَّد من نتيجة الحلّ، فلا يجب أن يحجب حكم «الصنف مطلوب» البحث
            // (RULE-N42: Enter في حقل الباركود = بحث فوري).
            new(txtSelectedProduct, "يرجى اختيار الصنف أولاً", () => string.IsNullOrWhiteSpace(txtBarcode.Text)),
            // الشرط: لا يُطلب نص الباركود ما دامت حالة الملصق تحمل باركوداً صالحاً (_labelBarcode من
            // مسح ناجح أو اختيار صنف) — حقل txtBarcode يُفرَّغ بعد كل مسح ناجح فلا يمنع ذلك الطباعة.
            new(txtBarcode, "أدخل أو امسح الباركود أولاً", () => string.IsNullOrWhiteSpace(_labelBarcode)));

        // RULE-N147 — Enter يُبرز زر الإجراء الحالي (زر إجراء واحد في الشاشة: «طباعة الملصقات»).
        AcceptButton = _PrimaryActionButton();

        ApplyUiTheme();
    }

    // ── عقد الطبقة المكتبية (RULE-N04/N05) ─────────────────────────────

    /// <summary>عقد الأصناف — مصدر البحث بالباركود وتحميل الصنف الممسوح.</summary>
    private IProductDesktopService ProductService
        => _serviceProvider.GetRequiredService<IProductDesktopService>();

    // ── الثيم (RULE-N50…RULE-N54) ─────────────────────────────────────

    /// <summary>الثيم الأخضر — <c>GreenThemeHelper.Apply(this)</c> آخر سطر دائماً (لا شبكة في هذه الشاشة).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }

    // ── الإجراء الأساسي (RULE-N147 / RULE-N191) ──────────────────────────

    /// <summary>
    /// الزر الأساسي للشاشة — يُقرأ عند كل ضغطة Enter وعند الاشتراك في <c>WireEnterAsTab</c>.
    /// هذه الشاشة لا تملك آلة أوضاع (عرض/إضافة/تعديل): إجراؤها واحد دائماً وهو «طباعة الملصقات»،
    /// و«إغلاق» ليس إجراءً أساسياً (Esc و<see cref="Form.CancelButton"/>).
    /// </summary>
    private Button? _PrimaryActionButton() => btnPrint;

    // ── التهيئة عند الفتح ────────────────────────────────────────────────

    private void frmInventoryBarcode_Load(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            // بداية نظيفة: لا علامة «مطلوب» معلّقة من محاولة سابقة (RULE-N183 — Clear مع كل إعادة ضبط).
            RequiredFieldHelper.Clear(this);

            cmbLabelSize.SelectedIndex = 1;   // متوسط — العناصر معلنة في المصمّم

            // RULE-N42: التركيز يبدأ في حقل الباركود ليكون جاهزاً للمسح التالي.
            txtBarcode.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تجهيز شاشة طباعة الباركود");
            clsDialogs.Error("حدث خطأ أثناء تجهيز الشاشة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ── أحداث الواجهة ────────────────────────────────────────────────────

    /// <summary>
    /// «اختيار صنف» — يفتح منتقي الأصناف القائم <c>frmProductSelection</c> بالبحث (يُحلّ من DI).
    /// لا سياق مخزن على شاشة الملصقات فلا تحذير مخزن ولا تأكيد رصيد صفري (مثل شاشة دفعات المخزون).
    /// الإلغاء يترك الاختيار السابق كما هو.
    /// </summary>
    private void btnPickProduct_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<SalesSystem.Desktop.Products.Forms.frmProductSelection>();
            dialog.ShowWarehouseWarning = false;
            dialog.ConfirmZeroStock = false;

            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            ProductDto? picked = null;
            dialog.DataBack += (_, d) => picked = d.Product;

            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not ProductDto product)
                return;

            _SetSelectedProduct(product);
            RequiredFieldHelper.Clear(this);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح قائمة الأصناف في شاشة طباعة باركود الأصناف");
            clsDialogs.Error("تعذر فتح قائمة الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// يعتمد الصنف المختار يدوياً من المنتقي: يعرض اسمه في الحقل المقروء، ويُصفّر نتيجة حلّ الباركود
    /// السابقة (لا وحدة ممسوحة)، ويعرض باركود الوحدة الأساسية المسجَّل في الدليل.
    /// </summary>
    private void _SetSelectedProduct(ProductDto? product)
    {
        _selectedProduct = product;
        // RULE-N264 — عرض المعرّف الحقيقي من قاعدة البيانات مع الاسم: «الاسم (الرقم)».
        txtSelectedProduct.Text = product is null ? string.Empty : $"{product.Name} ({product.Id})";

        // اختيار يدوي من المنتقي = لا وحدة ممسوحة: تُصفَّر نتيجة الحلّ السابقة كي لا يبقى اسم وحدة/معامل
        // تحويل مسحٍ سابق معلَّقاً على صنف آخر (RULE-N167 — لا عرض مضلِّل).
        _resolution = null;

        // الباركود المعروض عند الاختيار اليدوي هو باركود الوحدة الأساسية المسجَّل في الدليل (ProductDto.Barcode
        // مشتقّ من ProductUnits ولا يُختلق)؛ وباركود أي وحدة أخرى يصل عبر البحث بالباركود وحده.
        _labelBarcode = product?.Barcode ?? string.Empty;
        lblBarcodeValue.Text = string.IsNullOrWhiteSpace(_labelBarcode) ? "—" : _labelBarcode;

        errorProvider.SetError(lblBarcodeValue,
            string.IsNullOrWhiteSpace(_labelBarcode) ? "لا يوجد باركود مسجَّل للوحدة الأساسية" : "");

        pnlBarcodePreview.Invalidate();
        _UpdateModeHeader();
    }

    /// <summary>
    /// RULE-N44 — مؤشر الوضع: اسم الصنف المحدد أو «بلا تحديد»، ويُضاف إليه عند المسح
    /// <b>وحدة الباركود المحلولة</b> واسمها ومعامل تحويلها (الباركود باركود وحدة لا باركود صنف).
    /// يُكتب في <c>lblMode</c> المُعلَن في المصمّم — لا عنصر جديد (RULE-N145).
    /// </summary>
    private void _UpdateModeHeader()
    {
        if (_selectedProduct is null)
        {
            lblMode.Text = FormTitle;
            return;
        }

        var header = $"{FormTitle} — {_selectedProduct.Name} ({_selectedProduct.Id})";

        if (_resolution is not null && !string.IsNullOrWhiteSpace(_resolution.UnitName))
            header += $" — الوحدة: {_resolution.UnitName} (معامل التحويل: {_UnitFactorText(_resolution)})";

        lblMode.Text = header;
    }

    /// <summary>معامل تحويل وحدة الباركود كنص عربي واحد يستهلكه شريط العنوان والمعاينة ورسالة الطباعة.</summary>
    private static string _UnitFactorText(BarcodeResolutionDto resolution)
        => clsFormat.Quantity(resolution.ConversionFactor);

    // ── RULE-N42: بحث فوري بالباركود ─────────────────────────────────────

    private void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        // استهلاك Enter هنا يُبطل نقل التركيز في KeyboardHelper.WireEnterAsTab(scope, …) (RULE-N193):
        // البحث يعمل ويبقى الحقل جاهزاً للمسح التالي، ولا يُنفَّذ أمران بضغطة واحدة.
        e.Handled = true;
        e.SuppressKeyPress = true;

        _FindByBarcodeAsync();
    }

    /// <summary>
    /// يبحث عن الصنف بالباركود عبر العقد: يُحدَّد فوراً إن وُجد، وإلا رسالة عربية ويُبقى النص للتعديل.
    /// </summary>
    private async void _FindByBarcodeAsync()
    {
        try
        {
            // «الباركود مطلوب» حكمه ووسمه في البيت الواحد RequiredFieldHelper (RULE-N172/RULE-N183):
            // أيقونة ✗ + الرسالة + ومضة الرفض من قواعد الشاشة المعلنة في المُنشئ — لا نسخة محلية.
            if (!RequiredFieldHelper.Validate(this))
            {
                if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
                return;
            }

            string code = txtBarcode.Text.Trim();

            // حرس باركود فارغ: نجاح حكم «مطلوب» لا يعني أن الحقل يحمل نصاً — فحين يكون _labelBarcode
            // باركوداً صالحاً (من مسح/اختيار سابق) يمرّ الحقل الفارغ، ونداء ResolveBarcodeAsync("")
            // يُظهر خطأً مضللاً «لا يوجد صنف بهذا الباركود: ». الأقل تعطيلاً: لا نداء بلا نص، ولا رسالة
            // إن كانت حالة الملصق سليمة أصلاً؛ وإلا تلميح عربي واضح.
            if (string.IsNullOrEmpty(code))
            {
                if (string.IsNullOrWhiteSpace(_labelBarcode))
                    clsDialogs.Warning("أدخل أو امسح الباركود أولاً.");
                return;
            }

            Cursor = Cursors.WaitCursor;

            // المصدر الوحيد للباركود هو ProductUnits.Barcode — الصنف نفسه لا يملك باركوداً (قرار المالك
            // 2026-11-20). الحلّ يعيد الصنف **و** الوحدة التي يخصّها الكود واسمها ومعامل تحويلها، بدل
            // GetByBarcodeAsync الذي كان يعتمد على باركود الصنف المشتقّ من الوحدة الأساسية فقط.
            var result = await ProductService.ResolveBarcodeAsync(code);
            if (!result.IsSuccess || result.Value is null)
            {
                errorProvider.SetError(txtBarcode, "لا يوجد صنف بهذا الباركود");
                clsInputFeedback.ShowRejectTooltip(txtBarcode, "لا يوجد صنف بهذا الباركود", tooltip);
                clsDialogs.Warning($"لا يوجد صنف بهذا الباركود: {code}");
                return;
            }

            // نجاح البحث = القيمة موجودة: تُرفع علامة «مطلوب» من البيت الواحد (لا مسح محلي للأيقونة).
            RequiredFieldHelper.Clear(this);

            var resolution = result.Value;

            // يُجلب الصنف بالمعرّف عبر العقد (لا قائمة أصناف محلية في الشاشة). الصنف غير النشط لا يظهر
            // في منتقي الأصناف، لكن مسح باركوده يبقى مقبولاً مع تنبيه صريح (نفس سلوك الشاشة السابق).
            var lookup = await ProductService.GetByIdAsync(resolution.ProductId);
            if (lookup.IsSuccess && lookup.Value is not null)
            {
                _selectedProduct = lookup.Value;
                // RULE-N264 — عرض المعرّف الحقيقي من قاعدة البيانات مع الاسم: «الاسم (الرقم)».
                txtSelectedProduct.Text = $"{lookup.Value.Name} ({lookup.Value.Id})";

                if (!lookup.Value.IsActive)
                    clsDialogs.Warning("الصنف الممسوح غير نشط — لا يظهر في قائمة الأصناف.");
            }
            else
            {
                _selectedProduct = null;
                txtSelectedProduct.Text = string.Empty;
                clsDialogs.Warning(lookup.Error ?? "تعذر تحميل بيانات الصنف الممسوح.");
            }

            // الباركود المطبوع هو باركود **الوحدة التي يخصّها الكود الممسوح** كما أعاده الحلّ:
            // الكرتون/الباكت له باركود يختلف عن باركود الوحدة الأساسية، وطباعة باركود الأساس
            // تُخرج ملصقاً لا يطابق ما مسحه المستخدم. ووحدة الحلّ تُعرض باسمها ومعامل تحويلها.
            _resolution = resolution;
            _labelBarcode = string.IsNullOrWhiteSpace(resolution.Barcode) ? code : resolution.Barcode;
            lblBarcodeValue.Text = _labelBarcode;
            errorProvider.SetError(lblBarcodeValue, "");
            _UpdateModeHeader();
            pnlBarcodePreview.Invalidate();

            txtBarcode.Clear();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء البحث بالباركود في شاشة طباعة الملصقات");
            clsDialogs.Error("حدث خطأ أثناء البحث بالباركود. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    private void btnPrint_Click(object? sender, EventArgs e)
    {
        try
        {
            // الحقول المطلوبة (الصنف + الباركود) حكمها ووسمها في البيت الواحد RequiredFieldHelper
            // (RULE-N172/RULE-N183): يُوسَم كل ناقص ثم ينتقل المؤشر إلى أوله — بلا نسخة محلية.
            if (!RequiredFieldHelper.Validate(this))
            {
                if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
                return;
            }

            // شرطُ الطباعة المشتقّ (لا حقل إدخال): الصنف المحدد نفسه + باركوده المسجَّل في الدليل.
            // تغذيةُ حقلَي «الصنف/الباركود» عند نقصهما ملكُ RequiredFieldHelper أعلاه (RULE-N172/RULE-N183).
            var product = _selectedProduct;
            if (product is null)
            {
                clsDialogs.Warning("يرجى اختيار الصنف أولاً.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_labelBarcode))
            {
                clsDialogs.Warning("لا يوجد باركود مسجَّل للوحدة الأساسية — امسح باركود الوحدة من حقل البحث أو أضف الباركود من شاشة الوحدات والأسعار.");
                return;
            }

            // عدد الملصقات مضمون ≥ 1 من المصمّم (nudLabelsCount.Minimum = 1).
            int count = (int)nudLabelsCount.Value;

            string sizeName = cmbLabelSize.SelectedItem?.ToString() ?? "متوسط";

            // وحدة الباركود الممسوح — تُذكر في المعاينة فقط عند مسح باركود وحدة معروفة (لا اختلاق).
            string unitLine = _resolution is not null && !string.IsNullOrWhiteSpace(_resolution.UnitName)
                ? $"وحدة الباركود: {_resolution.UnitName} (معامل التحويل: {_UnitFactorText(_resolution)})\r\n"
                : string.Empty;

            Cursor = Cursors.WaitCursor;

            // لا خدمة طباعة في هذه النسخة — رسالة صريحة بدل ادّعاء نجاح الطباعة.
            clsDialogs.Info(
                "معاينة الملصق جاهزة، لكن الطباعة الفعلية لم تُوصَّل بعد (لا توجد خدمة طباعة في هذه النسخة).\r\n" +
                $"الصنف: {product.Name} ({product.Id})\r\n" +
                $"الباركود: {_labelBarcode}\r\n" +
                unitLine +
                $"عدد الملصقات: {count} | حجم الملصق: {sizeName}");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تجهيز معاينة الباركود");
            clsDialogs.Error("حدث خطأ أثناء تجهيز الطباعة.");
        }
        finally
        {
            Cursor = Cursors.Default;
            txtBarcode.Focus();
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        Close();
    }

    // ── رسم معاينة الباركود (من باركود الوحدة المسجَّل فعلاً) ─────────────

    private void pnlBarcodePreview_Paint(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(pnlBarcodePreview.BackColor);

        int width = pnlBarcodePreview.Width;
        int height = pnlBarcodePreview.Height;

        if (_selectedProduct is null)
        {
            using var hintFont = new Font("Tahoma", 11F, FontStyle.Bold);
            TextRenderer.DrawText(g, "اختر صنفاً لعرض الباركود", hintFont,
                new Rectangle(0, height / 2 - 14, width, 28),
                GreenThemeHelper.StatusMutedSoft,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        if (string.IsNullOrWhiteSpace(_labelBarcode))
        {
            using var noBarcodeFont = new Font("Tahoma", 11F, FontStyle.Bold);
            TextRenderer.DrawText(g, "لا يوجد باركود للوحدة الأساسية — امسح باركود الوحدة", noBarcodeFont,
                new Rectangle(0, height / 2 - 14, width, 28),
                GreenThemeHelper.TextStrong,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

        // اسم الصنف (أعلى الملصق)
        using (var nameFont = new Font("Tahoma", 12F, FontStyle.Bold))
        {
            TextRenderer.DrawText(g, _selectedProduct.Name, nameFont,
                new Rectangle(6, 8, width - 12, 26),
                Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // المجموعة + الرصيد الحالي + وحدة الباركود المحلولة — حقول حقيقية من دليل الأصناف وحلّ الباركود
        using (var infoFont = new Font("Tahoma", 9.5F))
        {
            string category = string.IsNullOrWhiteSpace(_selectedProduct.CategoryName)
                ? "—"
                : _selectedProduct.CategoryName;

            string info =
                $"المجموعة: {category} | الرصيد الحالي: {clsFormat.Quantity(_selectedProduct.CurrentStock)}";

            // الباركود يخصّ وحدة: تُعرض الوحدة ومعامل تحويلها على الملصق نفسه (لا في عنصر منفصل — RULE-N145).
            if (_resolution is not null && !string.IsNullOrWhiteSpace(_resolution.UnitName))
                info += $" | الوحدة: {_resolution.UnitName} (معامل التحويل: {_UnitFactorText(_resolution)})";

            TextRenderer.DrawText(g,
                info,
                infoFont,
                new Rectangle(6, 36, width - 12, 20),
                GreenThemeHelper.StatusMutedDeep,
                TextFormatFlags.HorizontalCenter);
        }

        // أعمدة الباركود — مولّدة بشكل ثابت من رقم الباركود المسجَّل (معاينة فقط)
        int barsTop = 62;
        int barsBottom = height - 38;
        int barsHeight = Math.Max(20, barsBottom - barsTop);
        int left = 36;
        int right = width - 36;

        int seed = _labelBarcode.Aggregate(0, (acc, ch) => acc * 31 + ch);
        var rng = new Random(seed);

        int x = left;
        while (x < right - 2)
        {
            int barWidth = rng.Next(1, 4);
            int gap = rng.Next(1, 4);
            if (x + barWidth > right - 2)
                barWidth = right - 2 - x;
            if (barWidth <= 0) break;

            g.FillRectangle(Brushes.Black, x, barsTop, barWidth, barsHeight);
            x += barWidth + gap;
        }

        // رقم الباركود أسفل الأعمدة
        using (var codeFont = new Font("Consolas", 13F, FontStyle.Bold))
        {
            TextRenderer.DrawText(g, _labelBarcode, codeFont,
                new Rectangle(6, barsBottom + 6, width - 12, 24),
                Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

}
