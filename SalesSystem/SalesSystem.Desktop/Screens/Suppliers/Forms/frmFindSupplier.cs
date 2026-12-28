using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.DTO;

namespace SalesSystem.Desktop.Suppliers.Forms;

/// <summary>
/// منتقي المورد (F-002) — نموذج <b>نمطي</b> رقيق: يلفّ <c>ctrlSupplierCardWithFilter</c>
/// ويُرجع المورد المختار عبر <see cref="SelectedSupplier"/> مع <see cref="DialogResult.OK"/>
/// — ونفس الكائن المحمَّل يُرفع عبر حدث <see cref="DataBack"/> قبل الإغلاق (RULE-N268).
/// </summary>
public partial class frmFindSupplier : Form
{
    public frmFindSupplier()
    {
        InitializeComponent();

        // RULE-N40…RULE-N47 — الحقل الوحيد للإدخال هو حقل التصفية (داخل العنصر المضمَّن).
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);
        KeyboardHelper.WireButtonDisabledVisual(btnSelect);   // RULE-N43

        // Enter = «اختيار» (AcceptButton) · Esc = «إغلاق» (CancelButton + الاختصار) — RULE-N47.
        KeyboardHelper.WireGlobalShortcuts(this, (Keys.Escape, Close));

        ctrlSupplierCardWithFilter1.SupplierSelected += _OnSupplierSelected;

        ApplyUiTheme();
        _UpdateButtonsState();
    }

    public frmFindSupplier(IServiceProvider serviceProvider) : this()
    {
        // إلزامي قبل أي بحث — بدونه يبقى العنصر خامداً ويُبلّغ برسالة عربية (لا استثناء).
        ctrlSupplierCardWithFilter1.Attach(serviceProvider);
    }

    /// <summary>المورد المختار — يقرأه المستدعي بعد <c>ShowDialog</c> و<see cref="DialogResult.OK"/>
    /// (والمعرّف منه: <c>SelectedSupplier.Id</c> — نفس عقد منتقي العملاء المشهود).</summary>
    public SupplierDto? SelectedSupplier { get; private set; }

    /// <summary>RULE-N268 — حدث إرجاع الاختيار: يُطلق مرة واحدة عند القبول بالكائن المحمَّل قبل <see cref="DialogResult.OK"/>
    /// (البيت الواحد للمفوّض: <c>Helpers/SelectionEvents.cs</c>).</summary>
    public event DataBackEventHandler<SupplierDto>? DataBack;

    // ── المظهر ────────────────────────────────────────────────────────────────

    /// <summary>الثيم (RULE-N50): آخر خطوة دائماً هي <c>GreenThemeHelper.Apply</c>.</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── المعالجات ─────────────────────────────────────────────────────────────

    /// <summary>التركيز يبدأ في حقل التصفية (نمط المرجع: البحث أول ما يراه المستخدم).</summary>
    private void frmFindSupplier_Shown(object? sender, EventArgs e)
        => ctrlSupplierCardWithFilter1.FilterFocus();

    private void _OnSupplierSelected(object? sender, SupplierDto? supplier)
    {
        SelectedSupplier = supplier;
        _UpdateButtonsState();
    }

    /// <summary>آلة حالة الأزرار (RULE-N43): «اختيار» يعمل على مورد معروض فقط.</summary>
    private void _UpdateButtonsState()
    {
        btnSelect.Enabled = SelectedSupplier is not null;
    }

    private void btnSelect_Click(object? sender, EventArgs e)
    {
        var selected = SelectedSupplier;
        if (selected is null)
        {
            // إلغاء الإغلاق التلقائي الذي يضبطه DialogResult = OK على الزر (RULE-N28: لا نجاح كاذب).
            DialogResult = DialogResult.None;
            clsDialogs.Warning("يرجى البحث عن مورد واختياره أولاً.");
            ctrlSupplierCardWithFilter1.FilterFocus();
            return;
        }

        // RULE-N268 — مسار القبول الوحيد (النقر · Enter عبر AcceptButton) يُطلق الحدث قبل الإغلاق.
        DataBack?.Invoke(this, selected);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnClose_Click(object? sender, EventArgs e) => Close();
}
