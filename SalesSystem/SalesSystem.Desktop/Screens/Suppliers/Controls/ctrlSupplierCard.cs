using System.ComponentModel;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.DTO;

namespace SalesSystem.Desktop.Suppliers.Controls;

/// <summary>
/// بطاقة عرض المورد — <b>قراءة فقط</b> (F-002 · الوحدة الثانية بعد <c>ctrlCustomerCard</c> المشهودة).
/// <para>
/// البطاقة <b>لا تعرف أي خدمة</b> ولا تقرأ من أي طبقة: تستقبل <see cref="SupplierDto"/> جاهزاً من
/// الحاضن (<see cref="LoadData"/>) — فيبقى مسار البيانات واحداً عبر <c>ISupplierDesktopService</c>
/// (RULE-N05 / RULE-N06).
/// </para>
/// <para>
/// كل السلوك المشترك يُستهلك من بيته: الثيم من <see cref="GreenThemeHelper"/>، والتنسيق من
/// <see cref="clsFormat"/> — ولا لون ولا صيغة مكتوبة داخل هذه الشاشة (RULE-N112 / RULE-N169).
/// </para>
/// <para>
/// <b>الحقول المعروضة</b> هي ما يحمله <see cref="SupplierDto"/> فعلاً: Id · Name · Phone · Email ·
/// Address · CreditLimit · Notes · IsActive · HasCreditLimit.
/// «الرصيد الحالي» <b>غير معروض عن قصد</b>: <c>SupplierDto.CurrentBalance</c> خاصية توافق رجعي
/// ثابتها <c>0m</c> وليست رصيداً من الخدمة — عرضها يعرض صفراً كاذباً (RULE-N167: لا نجاح كاذب).
/// </para>
/// </summary>
public partial class ctrlSupplierCard : UserControl
{
    /// <summary>قيمة بديلة لحقل نصّي غير مُدخل — نص عربي صريح (RULE-N28، قرار المالك D12).</summary>
    private const string MissingText = "غير مُدخل";

    /// <summary>بديل أي قيمة غائبة (المعرّف/الحالة) — شرطة عربية بدل رموز لاتينية (D12).</summary>
    private const string DashText = "—";

    /// <summary>السجل المعروض — <c>null</c> بعد <see cref="ResetSupplierInfo"/>.</summary>
    private SupplierDto? _supplier;

    public ctrlSupplierCard()
    {
        InitializeComponent();

        // البطاقة عرض للقراءة فقط: لا حقول إدخال فيها، فلا تحتاج تنقّل Enter/الأسهم
        // (RULE-N40…RULE-N47 تخصّ شاشات الإدخال)، ولا اختصارات (WireGlobalShortcuts تعمل على Form فقط).
        ApplyUiTheme();
        ResetSupplierInfo();
    }

    // ── العقد المشترك لبطاقات الكيانات (F-002 — لا يُخترع لكل وحدة) ────────────

    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    /// <summary>معرّف المورد المعروض، أو <c>null</c> بعد التصفير.</summary>
    [Browsable(false)]
    public int? SupplierId => _supplier?.Id;

    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    /// <summary>سجل المورد المعروض (نسخة الخدمة كما هي) — <c>null</c> بعد التصفير.</summary>
    [Browsable(false)]
    public SupplierDto? SelectedSupplierInfo => _supplier;

    // WFO1000: واجهة وقت تشغيل لا خاصية مصمّم — المصمّم لا يعرضها ولا يُسلسلها.
    /// <summary>
    /// إظهار/إخفاء رابط «تعديل بيانات المورد». البطاقة المفردة في نموذج العرض تُبقيه ظاهراً
    /// (تُستهلك <see cref="EditRequested"/> هناك)، أما المنتقيات التي لا تُنفّذ التعديل فتُخفيه —
    /// فلا يبقى رابط ظاهر بلا فعل (درس F2-3).
    /// </summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowEditLink
    {
        get => lnkEdit.Visible;
        set => lnkEdit.Visible = value;
    }

    /// <summary>
    /// يُطلقها رابط «تعديل بيانات المورد» — <b>الحاضن</b> يقرّر ماذا يفتح
    /// (نموذج العرض يفتح شاشة الدليل). البطاقة لا تفتح شيئاً بنفسها.
    /// </summary>
    public event EventHandler? EditRequested;

    /// <summary>يعرض سجلاً جاهزاً في البطاقة (بلا أي نداء خدمة).</summary>
    public void LoadData(SupplierDto dto)
    {
        if (dto is null)
        {
            ResetSupplierInfo();
            return;
        }

        _supplier = dto;

        lblIdValue.Text = dto.Id > 0 ? clsFormat.Number(dto.Id) : DashText;
        lblNameValue.Text = _OrMissing(dto.Name);
        lblPhoneValue.Text = _OrMissing(dto.Phone);
        lblEmailValue.Text = _OrMissing(dto.Email);
        lblAddressValue.Text = _OrMissing(dto.Address);

        // المال يُعرض بمنسّق البيت الواحد دائماً (RULE-N169).
        lblCreditLimitValue.Text = clsFormat.Money(dto.CreditLimit);

        // ملاحظات: سطر واحد (يُقصّ بصرياً) والتلميح يعرض النص الكامل.
        string notes = _SingleLine(dto.Notes);
        lblNotesValue.Text = notes.Length == 0 ? MissingText : notes;
        toolTip1.SetToolTip(lblNotesValue, _SingleLine(dto.Notes));

        _ApplyStatusColors(dto);
        lnkEdit.Enabled = dto.Id > 0;
    }

    /// <summary>يُفرّغ البطاقة ويعيدها إلى حالتها المحايدة (بلا سجل).</summary>
    public void ResetSupplierInfo()
    {
        _supplier = null;

        lblIdValue.Text = DashText;
        lblNameValue.Text = MissingText;
        lblPhoneValue.Text = MissingText;
        lblEmailValue.Text = MissingText;
        lblAddressValue.Text = MissingText;
        lblCreditLimitValue.Text = clsFormat.Money(0m);
        lblNotesValue.Text = MissingText;
        toolTip1.SetToolTip(lblNotesValue, string.Empty);

        _ApplyStatusColors(null);
        lnkEdit.Enabled = false;
    }

    // ── المظهر ────────────────────────────────────────────────────────────────

    /// <summary>الثيم (RULE-N50): آخر خطوة دائماً هي <c>GreenThemeHelper.Apply</c>.</summary>
    private void ApplyUiTheme()
    {
        _ApplyStatusColors(null);        // لون حالة وقت التشغيل فقط (لا يُعلَن في المصمّم)
        GreenThemeHelper.Apply(this);    // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>
    /// ألوان الحالة تُطبَّق <b>وقت التشغيل فقط</b> من ثوابت البيت الواحد
    /// (استثناء موثَّق على RULE-N134 لأنها ألوان حالة لا ألوان تصميم).
    /// </summary>
    private void _ApplyStatusColors(SupplierDto? dto)
    {
        if (dto is null)
        {
            lblStatusValue.Text = DashText;
            lblStatusValue.ForeColor = GreenThemeHelper.StatusMuted;

            lblCreditFlagValue.Text = DashText;
            lblCreditFlagValue.ForeColor = GreenThemeHelper.StatusNeutral;
            return;
        }

        lblStatusValue.Text = dto.IsActive ? "نشط" : "معطّل";
        lblStatusValue.ForeColor = dto.IsActive
            ? GreenThemeHelper.StatusSuccess
            : GreenThemeHelper.StatusMuted;

        lblCreditFlagValue.Text = dto.HasCreditLimit ? "نعم" : "لا";
        lblCreditFlagValue.ForeColor = GreenThemeHelper.StatusNeutral;
    }

    // ── المعالجات ─────────────────────────────────────────────────────────────

    /// <summary>الرابط لا يعمل على بطاقة فارغة — والحاضن وحده يقرّر ما يُفتح.</summary>
    private void lnkEdit_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        if (_supplier is null) return;

        EditRequested?.Invoke(this, EventArgs.Empty);
    }

    // ── أدوات محلية صغيرة ─────────────────────────────────────────────────────

    private static string _OrMissing(string? value)
        => string.IsNullOrWhiteSpace(value) ? MissingText : value.Trim();

    /// <summary>يحوّل نصاً متعدد الأسطر إلى سطر واحد (البطاقة سطر واحد لكل قيمة).</summary>
    private static string _SingleLine(string? value)
        => string.IsNullOrWhiteSpace(value)
            ? string.Empty
            : value.Replace("\r", " ").Replace("\n", " ").Trim();
}
