using System.ComponentModel;
using System.Globalization;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

/// <summary>
/// محرِّر **المصروف (T5 — صندوق + صرف)** — الـPilot الأول لتقسيم <c>frmCashDocumentsMaster</c>
/// (<c>TASK-089</c> · <c>docs/design/SPLIT-cash-documents-controls.md</c>):
/// يملك حقول المصروف وحدها في مصمّمه (رقم المصروف · التاريخ · الصندوق + «افتراضي» · المبلغ +
/// «صافي المبلغ» + الحالة + التفقيط الحيّ · البيان الإلزامي · الطرف الثالث الاختياري)،
/// وقوائمه المرجعية، وتحقيقه، وبيانه التلقائي (<see cref="AutoNotesHelper.Expense"/>), وبناء طلب الحفظ.
/// <para>
/// <b>لا يملك:</b> دورة الحفظ/الترحيل/الإلغاء ولا الشبكة ولا الوضع — تلك ملك الشل عبر
/// <see cref="ICashDocumentEditor"/> (<c>RULE-N169</c>…<c>RULE-N172</c>).
/// </para>
/// <para>
/// <b>المكان الواحد:</b> <see cref="AutoNotesHelper"/> للصيغة · <see cref="DefaultSelectionHelper"/>
/// لصندوق «افتراضي» · <see cref="DocumentNumberHelper"/> لرقم المصروف · <see cref="LiveTafqeetHelper"/>
/// للتفقيط · <see cref="RequiredFieldHelper"/> للحقول المطلوبة (بحمل <c>Control</c>) · <see cref="clsFormat"/>.
/// </para>
/// </summary>
public partial class ctrlExpenseEditor : CashDocumentEditorBase
{
    private const string SelectCashBoxMessage = "يرجى اختيار الصندوق.";
    private const string NotesRequiredMessage = "بيان العملية مطلوب.";
    private const string AmountPositiveMessage = "المبلغ يجب أن يكون أكبر من صفر.";
    private const string CashBoxTooltip = "الصندوق الذي يُخصم منه/إليه المبلغ (إلزامي)";

    private ICashBoxDesktopService CashBoxService => Resolve<ICashBoxDesktopService>();
    private ICashDocumentsDesktopService CashDocumentsService => Resolve<ICashDocumentsDesktopService>();

    // ── القوائم المرجعية ──────────────────────────────────────────────────────
    private readonly List<CashBoxDto> _cashBoxes = new();
    private readonly List<CashThirdPartyOptionDto> _thirdPartyOptions = new();
    private bool _suppressThirdPartyEvents;

    // ── حالة العنصر ───────────────────────────────────────────────────────────
    private decimal _defaultAmountMaximum;
    private bool _editLocked;
    private bool _isLoadedDocument;
    private int? _addingDefaultCashBoxId;
    private int? _lastReadNumber;

    // لقطة المستند المحمَّل — أساس حارس «بيانات غير محفوظة» (T5)
    private decimal _loadedAmount;
    private string? _loadedNotes;
    private int? _loadedCashBoxId;
    private int? _loadedThirdPartyId;
    private DateTime _loadedDate;

    private int _suppressDirtyNotify;
    private bool _lastDirty;

    public ctrlExpenseEditor()
    {
        InitializeComponent();
        _defaultAmountMaximum = numAmount.Maximum;

        // RULE-N191/RULE-N193 — Enter داخل نطاق العنصر ثم يُسلِّم لزر الوضع الحالي للشل (AcceptButton).
        WireCommonKeyboard(this, () => FindForm()?.AcceptButton as Button);

        // RULE-N180…N183 — بعد WireFocusHighlight وقبل GreenThemeHelper.Apply.
        // قاعدتان فقط (الصندوق · البيان) — T5 لا طرف له ولا يفترض إلزاماً آخر (RULE-N172).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbCashBox, SelectCashBoxMessage),
            new RequiredField(txtNotes, NotesRequiredMessage));

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip,
            (numAmount, "المبلغ", LiveTafqeetHelper.ReadMode.Money));

        ApplyUiTheme();
    }

    // ── العقد ICashDocumentEditor ─────────────────────────────────────────────

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override CashDocumentKind Kind => CashDocumentKind.Expense;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int PreferredHeight => 310;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsPost => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsCancel => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool AllowsEdit => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsLinkMode => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsEditLocked => _editLocked;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string DocumentNumberText => txtExpenseNo.Text;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string PartyDisplay => string.Empty;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsDirty
    {
        get
        {
            if (!_isLoadedDocument)
            {
                // وضع الإضافة/التهيئة — نفس عناصر حارس الشل الخاصة بـT5 (بلا طرف ولا فاتورة ولا أصل)
                return numAmount.Value > 0m
                    || !string.IsNullOrWhiteSpace(txtNotes.Text)
                    || SelectedThirdParty is not null
                    || TryGetSelectedId(cmbCashBox) != _addingDefaultCashBoxId
                    || dtpDate.Value.Date != DateTime.Today;
            }

            // مستند محمَّل — مقارنة باللقطة المحفوظة (نفس مقارنة الشل الخاصة بـT5)
            return numAmount.Value != _loadedAmount
                || !string.Equals(txtNotes.Text.Trim(), _loadedNotes ?? string.Empty, StringComparison.Ordinal)
                || TryGetSelectedId(cmbCashBox) != _loadedCashBoxId
                || dtpDate.Value.Date != _loadedDate.Date
                || SelectedThirdParty?.Id != _loadedThirdPartyId;
        }
    }

    protected override TextBox NotesBox => txtNotes;

    /// <summary>الثيم الأخضر للعنصر — آخر خطوة في تهيئة المظهر (RULE-N50).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── التهيئة (القوائم المرجعية) ────────────────────────────────────────────

    /// <summary>
    /// تحميل الصناديق النشطة (مع «افتراضي» عبر <see cref="DefaultSelectionHelper"/>) وخيارات
    /// «الطرف الثالث» الموحّدة (عملاء + موردون بصيغة «الاسم (الرقم)» — <c>RULE-N264</c>).
    /// تُستدعى من الشل ضمن تحميل/تحديث الشاشة (مرة لكل تحميل — نفس سلوك الشل القائم).
    /// </summary>
    public override async Task InitializeAsync(CancellationToken ct = default)
    {
        if (ServiceProvider is null) return;

        var cashBoxes = await CashBoxService.GetAllAsync(ct: ct);

        if (cashBoxes.IsSuccess && cashBoxes.Value is not null)
        {
            _cashBoxes.Clear();
            _cashBoxes.AddRange(cashBoxes.Value.Where(b => b.IsActive));
            await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
                ServiceProvider, chkDefaultCashBox, cmbCashBox, _cashBoxes, isNewDocument: true, ct: ct);
        }
        else
        {
            clsDialogs.Error(cashBoxes.Error ?? "تعذر تحميل قائمة الصناديق.");
        }

        var thirdParty = await CashDocumentsService.GetThirdPartyOptionsAsync(ct);

        if (thirdParty.IsSuccess && thirdParty.Value is not null)
        {
            _thirdPartyOptions.Clear();
            _thirdPartyOptions.AddRange(thirdParty.Value);
            BindThirdPartyOptions();
        }
        else
        {
            clsDialogs.Error(thirdParty.Error ?? "تعذر تحميل قائمة الأطراف.");
        }
    }

    /// <summary>ربط قائمة «الطرف الثالث»: DisplayMember/ValueMember قبل DataSource (قاعدة WinForms).</summary>
    private void BindThirdPartyOptions()
    {
        cmbThirdParty.DisplayMember = nameof(CashThirdPartyOptionDto.Display);
        cmbThirdParty.ValueMember = nameof(CashThirdPartyOptionDto.Key);
        cmbThirdParty.DataSource = null;
        cmbThirdParty.DataSource = _thirdPartyOptions;
        cmbThirdParty.SelectedIndex = -1;
    }

    /// <summary>الطرف الثالث المختار (اختياري — بلا شرط) — يُرسل ضمن الطلب إن اختير فقط.</summary>
    private CashThirdPartyOptionDto? SelectedThirdParty =>
        cmbThirdParty.SelectedItem as CashThirdPartyOptionDto;

    /// <summary>يعكس الطرف الثالث المحفوظ إلى الكومبو؛ القيمة غير الموجودة في القائمة تُعرض بلا فقد.</summary>
    private void SetThirdPartySelection(int? thirdPartyId, string? thirdPartyDisplay)
    {
        _suppressThirdPartyEvents = true;
        try
        {
            if (thirdPartyId is not int tpId || tpId <= 0)
            {
                cmbThirdParty.SelectedIndex = -1;
                return;
            }

            string? display = string.IsNullOrWhiteSpace(thirdPartyDisplay) ? null : thirdPartyDisplay.Trim();

            var match = _thirdPartyOptions.FirstOrDefault(o => o.Id == tpId
                && (display is null || string.Equals(o.Display, display, StringComparison.Ordinal)));

            if (match is null)
            {
                match = new CashThirdPartyOptionDto(0, tpId, false, display ?? $"#{tpId}");
                _thirdPartyOptions.Add(match);
                BindThirdPartyOptions();
            }

            int index = _thirdPartyOptions.IndexOf(match);
            cmbThirdParty.SelectedIndex = index >= 0 ? index : -1;
        }
        finally
        {
            _suppressThirdPartyEvents = false;
        }
    }

    // ── التحميل/الوضع ─────────────────────────────────────────────────────────

    /// <summary>
    /// <c>null</c> ⇒ إعادة ضبط الحقول إلى حالة العرض الافتراضية (بلا قفل).
    /// مستند ⇒ تعبئة حقول T5 + قفل العرض (<see cref="IsEditLocked"/>) حتى «تعديل».
    /// </summary>
    public override Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default)
    {
        BeginSuppressDirtyNotify();
        BeginSuppressAutoNotes();
        try
        {
            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);
            _lastReadNumber = null;
            _editLocked = false;

            if (document is null)
            {
                _isLoadedDocument = false;
                ResetFields();
                return Task.CompletedTask;
            }

            _isLoadedDocument = true;
            _editLocked = true;   // T5: المصروف المحمَّل يُفتح للعرض ثم «✏️ تعديل» يفتح التحرير
            _loadedAmount = document.Amount;
            _loadedNotes = document.Notes;
            _loadedCashBoxId = document.CashBoxId;
            _loadedDate = document.DocumentDate.Date;
            _loadedThirdPartyId = document.ThirdPartyId is int tpId && tpId > 0 ? tpId : null;

            DocumentNumberHelper.ShowStored(txtExpenseNo, document.DocumentNo);
            SetThirdPartySelection(_loadedThirdPartyId, document.ThirdPartyDisplay);
            dtpDate.Value = document.DocumentDate.Date;
            SelectCashBox(document.CashBoxId);
            if (numAmount.Maximum < document.Amount)
                numAmount.Maximum = document.Amount;   // سقف الحقل لا يقصّ مبلغاً محفوظاً أكبر
            numAmount.Value = NumericInputHelper.Clamp(numAmount, document.Amount);
            SetNotesTextSilently(document.Notes ?? string.Empty);
            lblStatusValue.Text = string.IsNullOrWhiteSpace(document.StatusName)
                ? DocumentTextHelper.StatusText(document.Status)
                : document.StatusName;

            // R-19-3: البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق التركيبة.
            NotesAuto = !string.IsNullOrWhiteSpace(_loadedNotes)
                && string.Equals(_loadedNotes.Trim(), BuildAutoNote(), StringComparison.Ordinal);
            UpdateAmountValue();
        }
        finally
        {
            EndSuppressAutoNotes();
            EndSuppressDirtyNotify();
        }

        return Task.CompletedTask;
    }

    /// <summary>وضع «إضافة»: تفريغ + افتراضيات + إعادة حالة «افتراضي» (RULE-N149/N150).</summary>
    public override void ResetNew()
    {
        BeginSuppressDirtyNotify();
        BeginSuppressAutoNotes();
        try
        {
            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);
            _lastReadNumber = null;
            _editLocked = false;
            _isLoadedDocument = false;

            numAmount.Maximum = _defaultAmountMaximum;
            SetThirdPartySelection(null, null);
            txtExpenseNo.Clear();
            DocumentNumberHelper.SetEditable(txtExpenseNo, false);
            lblStatusValue.Text = "—";
            dtpDate.Value = DateTime.Today;
            numAmount.Value = 0m;
            SetNotesTextSilently(string.Empty);
            NotesAuto = true;   // إعادة الضبط/جديد: البيان تلقائي من جديد (R-19)

            // مستند جديد: حالة «جديد» من آخر ربط عبر البيت الواحد (RULE-N169).
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox, fieldsEnabled: true);
            _addingDefaultCashBoxId = TryGetSelectedId(cmbCashBox);
            UpdateAmountValue();
        }
        finally
        {
            EndSuppressAutoNotes();
            EndSuppressDirtyNotify();
        }
    }

    /// <summary>إعادة ضبط الحقول (تحميل <c>null</c> / وضع العرض) — قيم افتراضية بلا قفل.</summary>
    private void ResetFields()
    {
        numAmount.Maximum = _defaultAmountMaximum;
        SetThirdPartySelection(null, null);
        txtExpenseNo.Clear();
        DocumentNumberHelper.SetEditable(txtExpenseNo, false);
        lblStatusValue.Text = "—";
        dtpDate.Value = DateTime.Today;
        numAmount.Value = 0m;
        SetNotesTextSilently(string.Empty);
        NotesAuto = true;
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
        _addingDefaultCashBoxId = TryGetSelectedId(cmbCashBox);
        UpdateAmountValue();
    }

    /// <summary>رقم المصروف التالي المقترح في وضع الإضافة (نقل 2529–2538).</summary>
    public override async Task LoadNextNumberAsync(CancellationToken ct = default)
    {
        if (ServiceProvider is null) return;

        var result = await CashDocumentsService.GetNextNumberAsync(CashDocumentKind.Expense, ct);

        if (result.IsSuccess && result.Value > 0
            && !txtExpenseNo.IsDisposed && string.IsNullOrWhiteSpace(txtExpenseNo.Text))
        {
            txtExpenseNo.Text = result.Value.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// تفعيل/تعطيل حقول T5 (نقل فرع T5 من <c>_SetEditorEnabled</c>):
    /// التاريخ قابل للتحرير في التعديل · المبلغ والبيان والطرف الثالث تتبع المحرر ·
    /// «افتراضي» والصندوق عبر البيت الواحد <see cref="DefaultSelectionHelper"/>.
    /// </summary>
    public override void SetEditable(bool enabled)
    {
        dtpDate.Enabled = enabled;
        numAmount.Enabled = enabled;
        txtNotes.Enabled = enabled;
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultCashBox, cmbCashBox, enabled);
        toolTip.SetToolTip(cmbCashBox, CashBoxTooltip);
        cmbThirdParty.Enabled = enabled;
    }

    /// <summary>رقم المصروف قابل للتعديل في «جديد/إضافة» فقط (D-08).</summary>
    public void SetNumberEditable(bool editable)
    {
        DocumentNumberHelper.SetEditable(txtExpenseNo, editable);
    }

    /// <summary>فتح تحرير المصروف المحمَّل بعد «✏️ تعديل» (<c>btnEdit</c> في الشل).</summary>
    public override void BeginEdit()
    {
        _editLocked = false;
    }

    /// <summary>أول حقل قابل للتحرير في ترتيب العرض = التاريخ (RULE-N191).</summary>
    public override void FocusFirstField()
    {
        if (dtpDate.Enabled) dtpDate.Focus();
    }

    // ── الحالة والحفظ ────────────────────────────────────────────────────────

    /// <summary>مسح علامات التحقق (عند الانتقال إلى وضع العرض/التحميل الجديد).</summary>
    public void ClearValidation()
    {
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);
    }

    /// <summary>
    /// تحقق محرّر المصروف: (1) المطلوب من البيت الواحد (الصندوق · البيان)،
    /// (2) قاعدة المال «المبلغ &gt; صفر». العنصر يضبط <c>errorProvider</c> والومضة بنفسه.
    /// </summary>
    public override IReadOnlyList<(Control Field, string Message)> Validate()
    {
        var failures = new List<(Control Field, string Message)>();

        bool requiredValid = RequiredFieldHelper.Validate(this);
        if (!requiredValid)
        {
            foreach (var missing in RequiredFieldHelper.Missing(this))
                failures.Add(missing);

            if (RequiredFieldHelper.FirstMissing(this) is { } firstMissing)
                firstMissing.Focus();
        }

        // قاعدة المال (RULE-001) — ليست حكم «مطلوب»، فلا تُعلَن في RequiredFieldHelper (RULE-N172).
        if (numAmount.Value <= 0m)
        {
            errorProvider.SetError(numAmount, AmountPositiveMessage);
            clsInputFeedback.ShowRejectTooltip(numAmount, AmountPositiveMessage, liveTip);
            if (requiredValid) numAmount.Focus();
            failures.Add((numAmount, AmountPositiveMessage));
        }
        else
        {
            errorProvider.SetError(numAmount, string.Empty);
        }

        // «طرف ثالث (اختياري)»: حقل اختياري بلا تحقق إلزامي — يُمسح أي خطأ سابق عليه فقط.
        errorProvider.SetError(cmbThirdParty, string.Empty);

        return failures;
    }

    /// <summary>قراءة رقم المصروف في وضع الإضافة (رقم صحيح &gt; 0 — والرفض النهائي في الخدمة).</summary>
    public override bool TryReadDocumentNumber(bool isNew, out int? enteredNo)
    {
        enteredNo = null;
        _lastReadNumber = null;

        if (!isNew)
        {
            errorProvider.SetError(txtExpenseNo, string.Empty);
            return true;
        }

        if (!DocumentNumberHelper.TryGetNumber(txtExpenseNo, out int number, out string numberError))
        {
            errorProvider.SetError(txtExpenseNo, numberError);
            clsInputFeedback.ShowRejectTooltip(txtExpenseNo, numberError, toolTip);
            clsDialogs.Warning(numberError);
            txtExpenseNo.Focus();
            return false;
        }

        errorProvider.SetError(txtExpenseNo, string.Empty);
        enteredNo = number;
        _lastReadNumber = number;
        return true;
    }

    /// <summary>بناء طلب الحفظ لـT5 (بلا طرف ولا طريقة دفع ولا فاتورة ولا مستند أصلي — R-11-9).</summary>
    public override CashDocumentSaveRequest BuildSaveRequest(int? documentId)
    {
        var thirdParty = SelectedThirdParty;

        return new CashDocumentSaveRequest(
            Kind: CashDocumentKind.Expense,
            Id: documentId,
            PartyId: 0,
            CashBoxId: TryGetSelectedId(cmbCashBox) ?? 0,
            Amount: numAmount.Value,
            PaymentMethod: 0,
            DocumentDate: dtpDate.Value.Date,
            DocumentNo: _lastReadNumber,
            Notes: string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
            PurchaseInvoiceId: null,
            OriginalDocumentId: null,
            ThirdPartyId: thirdParty?.Id,
            ThirdPartyDisplay: thirdParty?.Display,
            LinkedInvoiceId: null,
            ReversalInvoiceId: null);
    }

    /// <summary>البيان التلقائي للمصروف (صيغة <see cref="AutoNotesHelper.Expense"/> — اسم الصندوق والمبلغ).</summary>
    protected override string BuildAutoNote()
    {
        decimal amount = numAmount.Value;
        if (amount <= 0m) return string.Empty;

        string? cashBoxName = (cmbCashBox.SelectedItem as CashBoxOption)?.Name ?? cmbCashBox.Text?.Trim();
        return string.IsNullOrWhiteSpace(cashBoxName)
            ? string.Empty
            : AutoNotesHelper.Expense(cashBoxName, amount);
    }

    // ── أحداث الحقول ─────────────────────────────────────────────────────────

    private void cmbThirdParty_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressThirdPartyEvents) return;

        if (cmbThirdParty.SelectedItem is not null)
            errorProvider.SetError(cmbThirdParty, string.Empty);

        NotifyDirtyChanged();
    }

    private void cmbCashBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        NotifyDirtyChanged();
    }

    private void chkDefaultCashBox_CheckedChanged(object? sender, EventArgs e)
    {
        NotifyDirtyChanged();
    }

    private void dtpDate_ValueChanged(object? sender, EventArgs e)
    {
        NotifyDirtyChanged();
    }

    private void numAmount_ValueChanged(object? sender, EventArgs e)
    {
        UpdateAmountValue();
        RefreshAutoNotes();   // R-19-3 — تغيّر المبلغ = إعادة توليد البيان التلقائي (ما دام تلقائياً)
        NotifyDirtyChanged();
        RaiseTotalsChanged();
    }

    private void txtNotes_TextChanged(object? sender, EventArgs e)
    {
        HandleNotesTextChanged();
        NotifyDirtyChanged();
        RaiseTotalsChanged();
    }

    private void UpdateAmountValue()
    {
        // T5 — «صافي المبلغ» يعرض المبلغ (لا ضريبة ولا خصم في المصروف)
        lblNetTotalValue.Text = clsFormat.Money(numAmount.Value);
    }

    /// <summary>
    /// اختيار الصندوق برمجياً (تحميل مستند/إعادة ضبط): يفكّ قفل «افتراضي» ثم يعيّن القيمة
    /// ويعيد توليد بيان المصروف (اسم الصندوق جزء من الصيغة — تصميم §14.1).
    /// </summary>
    private void SelectCashBox(int? cashBoxId)
    {
        chkDefaultCashBox.Checked = false;

        if (cashBoxId is not int id)
        {
            cmbCashBox.SelectedIndex = -1;
            RefreshAutoNotes();
            return;
        }

        cmbCashBox.SelectedValue = id;

        if (cmbCashBox.SelectedValue is not int selected || selected != id)
            cmbCashBox.SelectedIndex = -1;

        RefreshAutoNotes();
    }

    // ── حارس التغييرات ───────────────────────────────────────────────────────

    private void BeginSuppressDirtyNotify() => _suppressDirtyNotify++;

    private void EndSuppressDirtyNotify()
    {
        if (_suppressDirtyNotify > 0) _suppressDirtyNotify--;
        if (_suppressDirtyNotify == 0) NotifyDirtyChanged();
    }

    private void NotifyDirtyChanged()
    {
        if (_suppressDirtyNotify > 0) return;

        bool dirty = IsDirty;
        if (dirty == _lastDirty) return;

        _lastDirty = dirty;
        RaiseDirtyChanged();
    }

    /// <summary>معرّف العنصر المختار في قائمة منسدلة (بلا تحويل صريح قد يرمي على معرّف <c>short</c>).</summary>
    private static int? TryGetSelectedId(ComboBox combo) => combo.SelectedValue switch
    {
        int id => id > 0 ? id : null,
        short shortId => shortId > 0 ? shortId : null,
        byte byteId => byteId > 0 ? byteId : null,
        long longId when longId is > 0 and <= int.MaxValue => (int)longId,
        _ => null
    };
}
