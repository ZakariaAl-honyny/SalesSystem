using System.ComponentModel;
using System.Globalization;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.Purchases.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

/// <summary>
/// محرِّر **سند صرف المورد (T2 — مورد + صرف)** — المرحلة 2‑ب من تقسيم <c>frmCashDocumentsMaster</c>
/// (<c>TASK-089</c> · <c>docs/design/SPLIT-cash-documents-controls.md</c> §2.4/§2.5):
/// يملك حقول سند الصرف وحدها في مصمّمه (المورد + رقمه · فاتورة الشراء المرتبطة · المبلغ + التفقيط الحيّ ·
/// الصندوق + «افتراضي» · طريقة الدفع · التاريخ · رقم السند (إلزامي) · البيان · الطرف الثالث الاختياري
/// في صفّه المستقل أسفل الصندوق — <c>SupplierPaymentThirdPartyComboLocation</c> وارتفاع 344/350)،
/// وقوائمه المرجعية، ومنتقيات المورد/الفاتورة، وتحقيقه، وبيانه التلقائي
/// (<see cref="AutoNotesHelper.SupplierPayment"/>), وبناء طلب الحفظ.
/// <para>
/// <b>R-1:</b> الحفظ في T2 يُرحّل السند فوراً (<see cref="SupportsPost"/> = <c>false</c> — بلا زرّ ترحيل)،
/// والمستند المحمَّل غير قابل للتعديل (<see cref="AllowsEdit"/> = <c>false</c>).
/// </para>
/// <para>
/// <b>لا يملك:</b> دورة الحفظ/الترحيل/الإلغاء ولا الشبكة ولا الأوضاع ولا الـradio — تلك ملك الشل عبر
/// <see cref="ICashDocumentEditor"/> (<c>RULE-N169</c>…<c>RULE-N172</c>).
/// </para>
/// <para>
/// <b>المكان الواحد:</b> <see cref="AutoNotesHelper"/> للصيغة · <see cref="DefaultSelectionHelper"/>
/// لصندوق «افتراضي» · <see cref="DocumentNumberHelper"/> لرقم السند · <see cref="NumericInputHelper"/>
/// لسقف المبلغ · <see cref="LiveTafqeetHelper"/> للتفقيط · <see cref="RequiredFieldHelper"/>
/// للحقول المطلوبة (بحمل <c>Control</c>) · <see cref="clsFormat"/>.
/// </para>
/// </summary>
public partial class ctrlSupplierPaymentEditor : CashDocumentEditorBase
{
    private const byte StatusPosted = 2;

    private const string SelectCashBoxMessage = "يرجى اختيار الصندوق.";
    private const string NotesRequiredMessage = "بيان العملية مطلوب.";
    private const string CashBoxTooltip = "الصندوق الذي يُخصم منه/إليه المبلغ (إلزامي)";
    private const string InvalidInvoiceMessage = "الفاتورة المرتبطة لا تصلح لهذا المورد أو غير مُرحّلة. يرجى إعادة اختيار الفاتورة.";

    private ICashDocumentsDesktopService CashDocumentsService => Resolve<ICashDocumentsDesktopService>();
    private IPurchaseInvoiceDesktopService PurchaseInvoiceService => Resolve<IPurchaseInvoiceDesktopService>();
    private ICashBoxDesktopService CashBoxService => Resolve<ICashBoxDesktopService>();

    // ── الفاتورة المرتبطة (T2 مشتريات — TASK-086) ─────────────────────────────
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

    // ── القوائم المرجعية ──────────────────────────────────────────────────────
    private readonly List<CashBoxDto> _cashBoxes = new();
    private readonly List<CashThirdPartyOptionDto> _thirdPartyOptions = new();
    private bool _suppressThirdPartyEvents;

    // ── حالة العنصر ───────────────────────────────────────────────────────────
    private readonly decimal _defaultAmountMaximum;
    private int _selectedPartyId;
    private string _selectedPartyName = string.Empty;
    private LinkedInvoiceInfo? _selectedInvoice;
    private bool _linkInvoiceMode = true;

    private bool _isLoadedDocument;

    private int? _addingDefaultCashBoxId;
    private int? _lastReadNumber;
    private bool _editable;
    private int _loadToken;

    private int _suppressDirtyNotify;
    private bool _lastDirty;

    public ctrlSupplierPaymentEditor()
    {
        InitializeComponent();
        _defaultAmountMaximum = numAmount.Maximum;

        BindPaymentMethods();

        // RULE-N191/RULE-N193 — Enter داخل نطاق العنصر ثم يُسلِّم لزر الوضع الحالي للشل (AcceptButton).
        WireCommonKeyboard(this, () => FindForm()?.AcceptButton as Button);

        // RULE-N43/RULE-N154 — مظهر التعطيل الموحّد لأزرار العنصر.
        KeyboardHelper.WireButtonDisabledVisual(btnPickParty, btnPickInvoice, btnClearInvoice);

        // RULE-N180…N183 — بعد WireFocusHighlight وقبل GreenThemeHelper.Apply.
        // قاعدتان (الصندوق · البيان في «مبلغ مفتوح» فقط) — والمورد ورقم السند والفاتورة رسائلهم
        // تُقيَّم في Validate كما في الشل (RULE-N172).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbCashBox, SelectCashBoxMessage),
            new RequiredField(txtNotes, NotesRequiredMessage, () => IsOpenLinkMode));

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip,
            (numAmount, "المبلغ", LiveTafqeetHelper.ReadMode.Money));

        ApplyLinkLayout();
        ApplyUiTheme();
    }

    // ── العقد ICashDocumentEditor ─────────────────────────────────────────────

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override CashDocumentKind Kind => CashDocumentKind.SupplierPayment;

    /// <summary>ارتفاع لوحة الحقول المقيس في الشل لـT2 (<c>SupplierPaymentFieldsHeight</c> = 350).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int PreferredHeight => 350;

    /// <summary>T2 — الحفظ يُرحّل السند فوراً (R-1) فلا زرّ ترحيل.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsPost => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsCancel => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool AllowsEdit => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsLinkMode => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsEditLocked => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string DocumentNumberText => txtDocumentNo.Text;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string PartyDisplay => _selectedPartyName;

    /// <summary>معرّف المورد المختار — يستهلكه الشل لترشيح الشبكة بالطرف (معتمد س‑2).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int PartyId => _selectedPartyId;

    /// <summary>المبلغ المدخل — يستهلكه الشل في نصّ تأكيد حفظ وترحيل سند الصرف.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Amount => numAmount.Value;

    /// <summary>رقم فاتورة الشراء المرتبطة المختارة (null = بلا فاتورة) — نصّ تأكيد T2.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? LinkedInvoiceNo => _selectedInvoice?.InvoiceNo;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsDirty
    {
        get
        {
            if (!_isLoadedDocument)
            {
                // وضع الإضافة/التهيئة — نفس عناصر حارس الشل الخاصة بـT2.
                return _selectedPartyId > 0
                    || numAmount.Value > 0m
                    || !string.IsNullOrWhiteSpace(txtNotes.Text)
                    || _selectedInvoice is not null
                    || SelectedThirdParty is not null
                    || TryGetSelectedId(cmbCashBox) != _addingDefaultCashBoxId
                    || dtpDate.Value.Date != DateTime.Today
                    || GetSelectedPaymentMethod() != 1;
            }

            // T2 لا يُعدَّل (R-1): المحمَّل يُعرض للقراءة فقط فلا «تغييرات غير محفوظة» (مقيس في الشل).
            return false;
        }
    }

    protected override TextBox NotesBox => txtNotes;

    /// <summary>الثيم الأخضر للعنصر — آخر خطوة في تهيئة المظهر (RULE-N50).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    private bool IsLinkInvoiceMode => _linkInvoiceMode;
    private bool IsOpenLinkMode => !_linkInvoiceMode;

    /// <summary>T2 لا يُعدَّل (R-1): اختيار الفاتورة مسموح في الإضافة فقط.</summary>
    private bool CanEditInvoiceLink => _editable && !_isLoadedDocument;

    // ── التهيئة (القوائم المرجعية) ────────────────────────────────────────────

    /// <summary>
    /// تحميل الصناديق النشطة (مع «افتراضي» عبر <see cref="DefaultSelectionHelper"/>) وخيارات
    /// «الطرف الثالث» الموحّدة (عملاء + موردون بصيغة «الاسم (الرقم)» — <c>RULE-N264</c>).
    /// تُستدعى من الشل ضمن تحميل/تحديث الشاشة (نفس سلوك الشل القائم).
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

    /// <summary>طرق الدفع من البيت الواحد <see cref="DocumentTextHelper.PaymentMethodOptions"/>.</summary>
    private void BindPaymentMethods()
    {
        cmbPaymentMethod.DisplayMember = "Text";
        cmbPaymentMethod.ValueMember = "Value";
        cmbPaymentMethod.DataSource = DocumentTextHelper.PaymentMethodOptions
            .Select(o => new { o.Value, o.Text })
            .ToList();
        cmbPaymentMethod.SelectedIndex = 0;
    }

    private void SelectPaymentMethod(byte value)
    {
        byte target = value == 0 ? (byte)1 : value;

        cmbPaymentMethod.SelectedValue = target;
        if (TryGetSelectedId(cmbPaymentMethod) == target) return;

        for (int i = 0; i < DocumentTextHelper.PaymentMethodOptions.Count; i++)
        {
            if (DocumentTextHelper.PaymentMethodOptions[i].Value != target) continue;
            if (i < cmbPaymentMethod.Items.Count) cmbPaymentMethod.SelectedIndex = i;
            return;
        }

        if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;
    }

    private byte GetSelectedPaymentMethod()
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
    /// <c>null</c> ⇒ إعادة ضبط الحقول إلى حالة العرض الافتراضية.
    /// مستند ⇒ تعبئة حقول T2 + ربط فاتورة الشراء المحفوظة (قراءة الخدمة كما في الشل) + نوع الربط المحفوظ.
    /// </summary>
    public override async Task LoadDocumentAsync(CashDocumentDto? document, CancellationToken ct = default)
    {
        BeginSuppressDirtyNotify();
        BeginSuppressAutoNotes();
        try
        {
            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);
            _lastReadNumber = null;

            int token = ++_loadToken;

            if (document is null)
            {
                _isLoadedDocument = false;
                ResetFields();
                return;
            }

            _isLoadedDocument = true;

            // T2 — الفاتورة المرتبطة المحفوظة (فاتورة الشراء · R-18-4 سند ↔ فاتورة واحدة).
            int? linkedPurchaseInvoiceId = document.PurchaseInvoiceId;

            // نوع الربط المحفوظ (مقفل في التعديل/العرض — §9.2): مربوط إن وُجد ربط، وإلا «مبلغ مفتوح».
            _linkInvoiceMode = linkedPurchaseInvoiceId is not null;
            ApplyLinkLayout();

            DocumentNumberHelper.ShowStored(txtDocumentNo, document.DocumentNo);
            SetThirdPartySelection(
                document.ThirdPartyId is int tpId && tpId > 0 ? tpId : null,
                document.ThirdPartyDisplay);
            dtpDate.Value = document.DocumentDate.Date;
            SetSelectedParty(document.PartyId, document.PartyName);
            SelectCashBox(document.CashBoxId);
            // سقف الحقل من المصمّم لا يكفي لمبلغ محفوظ أكبر: نوسّعه قبل الإسناد بدل قصّه بصمت.
            if (numAmount.Maximum < document.Amount)
                numAmount.Maximum = document.Amount;
            numAmount.Value = NumericInputHelper.Clamp(numAmount, document.Amount);
            SetNotesTextSilently(document.Notes ?? string.Empty);
            SelectPaymentMethod(document.PaymentMethod);

            SetSelectedInvoice(null);

            // T2 — الفاتورة المرتبطة (فاتورة شراء · عرض فقط كما في الشل).
            if (linkedPurchaseInvoiceId is int purchaseInvoiceId)
            {
                var invRes = await PurchaseInvoiceService.GetByIdAsync(purchaseInvoiceId, ct);

                if (token != _loadToken) return;

                if (invRes.IsSuccess && invRes.Value is not null)
                {
                    SetSelectedInvoice(BuildPurchaseLinked(invRes.Value), applyAmount: false);
                }
                else
                {
                    Log.Warning("تعذر تحميل الفاتورة المرتبطة {InvoiceId} لسند الصرف {DocumentId}: {Error}",
                        purchaseInvoiceId, document.Id, invRes.Error);
                    _selectedInvoice = null;
                    txtSelectedInvoice.Text = $"فاتورة #{purchaseInvoiceId}";
                    lblInvoiceDetails.Text = "—";
                }
            }

            // R-19-3: البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق التركيبة.
            NotesAuto = !string.IsNullOrWhiteSpace(document.Notes)
                && string.Equals(document.Notes.Trim(), BuildAutoNote(), StringComparison.Ordinal);

            UpdateAmountValue();
            ApplyEditorEnabled();
        }
        finally
        {
            EndSuppressAutoNotes();
            EndSuppressDirtyNotify();
        }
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
            _isLoadedDocument = false;
            _loadToken++;

            ResetFields();
            DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox, fieldsEnabled: true);
            _addingDefaultCashBoxId = TryGetSelectedId(cmbCashBox);
            UpdateAmountValue();
            ApplyEditorEnabled();
        }
        finally
        {
            EndSuppressAutoNotes();
            EndSuppressDirtyNotify();
        }
    }

    /// <summary>إعادة ضبط الحقول لإعادة الضبط/وضع العرض — نفس ترتيب فرع T2 من _ResetForm.</summary>
    private void ResetFields()
    {
        numAmount.Maximum = _defaultAmountMaximum;
        SetThirdPartySelection(null, null);
        txtDocumentNo.Clear();
        DocumentNumberHelper.SetEditable(txtDocumentNo, false);
        dtpDate.Value = DateTime.Today;
        numAmount.Value = 0m;
        SetNotesTextSilently(string.Empty);
        NotesAuto = true;   // إعادة الضبط/جديد: البيان تلقائي من جديد (R-19)
        SelectPaymentMethod(1);
        SetSelectedInvoice(null);

        // R-14-3: عند فتح T2 (أو العودة إليه) يعود الافتراضي «ربط بفاتورة».
        _linkInvoiceMode = true;
        ApplyLinkLayout();

        SetSelectedParty(0, null);

        // مستند جديد/إعادة ضبط: حالة «جديد» من آخر ربط عبر البيت الواحد (RULE-N169).
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
        _addingDefaultCashBoxId = TryGetSelectedId(cmbCashBox);
        UpdateAmountValue();
    }

    /// <summary>رقم السند التالي المقترح في وضع الإضافة (نفس منطق الشل).</summary>
    public override async Task LoadNextNumberAsync(CancellationToken ct = default)
    {
        if (ServiceProvider is null) return;

        var result = await CashDocumentsService.GetNextNumberAsync(CashDocumentKind.SupplierPayment, ct);

        if (result.IsSuccess && result.Value > 0
            && !txtDocumentNo.IsDisposed && string.IsNullOrWhiteSpace(txtDocumentNo.Text))
        {
            txtDocumentNo.Text = result.Value.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// تفعيل/تعطيل حقول T2 (نقل فرع T2 من _SetEditorEnabled): المورد والتاريخ يُقفلان في التعديل
    /// (العقد لا يحملهما)، والمورد يُقفل أيضاً عند الربط بفاتورة (TASK-086 §15.2)،
    /// والصندوق عبر البيت الواحد <see cref="DefaultSelectionHelper"/>.
    /// </summary>
    public override void SetEditable(bool enabled)
    {
        _editable = enabled;
        ApplyEditorEnabled();
    }

    private void ApplyEditorEnabled()
    {
        bool editing = _isLoadedDocument;

        // TASK-086 §15.2: عند الربط بفاتورة يُقفل منتقي الطرف (الطرف يُعبَّأ من الفاتورة — يُفتح بـ«إلغاء الربط»).
        bool linkedToInvoice = _linkInvoiceMode && _selectedInvoice is not null;

        txtSelectedParty.Enabled = _editable && !editing && !linkedToInvoice;
        btnPickParty.Enabled = _editable && !editing && !linkedToInvoice;
        dtpDate.Enabled = _editable && !editing;
        numAmount.Enabled = _editable;
        cmbPaymentMethod.Enabled = _editable;
        txtNotes.Enabled = _editable;

        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultCashBox, cmbCashBox, _editable);
        toolTip.SetToolTip(cmbCashBox, CashBoxTooltip);

        // الفاتورة المرتبطة (نمط «ربط بفاتورة» فقط): بعد اختيار الطرف · والتفريغ بعد وجود ربط.
        bool invoiceLinkActive = _editable && _linkInvoiceMode;
        btnPickInvoice.Enabled = invoiceLinkActive && _selectedPartyId > 0;
        btnClearInvoice.Enabled = invoiceLinkActive && _selectedInvoice is not null;

        // «طرف ثالث (اختياري)» يتبع تفعيل المحرر فقط — بلا شرط CheckBox ولا تفعيل مشروط.
        cmbThirdParty.Enabled = _editable;
    }

    /// <summary>رقم السند قابل للتعديل في «جديد/إضافة» فقط (D-08).</summary>
    public void SetNumberEditable(bool editable)
    {
        DocumentNumberHelper.SetEditable(txtDocumentNo, editable);
    }

    /// <summary>نوع الربط من الشل (الـradio ملك الشل — §2.6): إظهار/إخفاء صف الفاتورة وعلامة البيان وتلميحه.</summary>
    public override void SetLinkMode(bool invoiceMode)
    {
        _linkInvoiceMode = invoiceMode;

        // «مبلغ مفتوح (بدون ربط)» ⇒ يُلغى ربط الفاتورة ويُرفع السقف ويبقى المبلغ كما أدخله المستخدم (R-14-5 · A-10).
        if (!invoiceMode)
            SetSelectedInvoice(null);

        errorProvider.SetError(btnPickInvoice, string.Empty);
        ApplyLinkLayout();
        RefreshAutoNotes();
        NotifyDirtyChanged();
    }

    /// <summary>صف الفاتورة يظهر في «ربط بفاتورة» ويُخفى في «مبلغ مفتوح»، وعلامة البيان الإلزامي «*».</summary>
    private void ApplyLinkLayout()
    {
        bool invoiceRowVisible = _linkInvoiceMode;
        lblInvoice.Visible = invoiceRowVisible;
        txtSelectedInvoice.Visible = invoiceRowVisible;
        btnPickInvoice.Visible = invoiceRowVisible;
        btnClearInvoice.Visible = invoiceRowVisible;
        lblInvoiceDetails.Visible = invoiceRowVisible;

        lblNotesReq.Visible = IsOpenLinkMode;
        toolTip.SetToolTip(txtNotes, IsOpenLinkMode ? "بيان العملية (إلزامي)" : "بيان المستند (اختياري)");
    }

    /// <summary>T5 فقط يفتح التحرير — T2 لا-op.</summary>
    public override void BeginEdit()
    {
    }

    /// <summary>أول حقل قابل للتحرير في ترتيب العرض = منتقي المورد (RULE-N191 — كما _StartNewEntrySafe).</summary>
    public override void FocusFirstField()
    {
        if (btnPickParty.Enabled)
        {
            btnPickParty.Focus();
            return;
        }

        if (numAmount.Enabled)
        {
            numAmount.Focus();
            numAmount.Select(0, numAmount.Text.Length);
        }
    }

    // ── حالة الحفظ ────────────────────────────────────────────────────────────

    /// <summary>مسح علامات التحقق (عند الانتقال إلى وضع العرض/التحميل الجديد).</summary>
    public void ClearValidation()
    {
        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);
    }

    /// <summary>
    /// تحقق محرّر سند صرف المورد — نفس فروع T2 من _ValidateEditor حرفياً:
    /// (1) المطلوب من البيت الواحد (الصندوق · البيان في «مبلغ مفتوح»)، (2) المورد،
    /// (3) قاعدة المال «المبلغ &gt; صفر»، (4) الفاتورة المرتبطة في نمط «ربط بفاتورة».
    /// العنصر يضبط <c>errorProvider</c> والومضة بنفسه.
    /// </summary>
    public override IReadOnlyList<(Control Field, string Message)> Validate()
    {
        var failures = new List<(Control Field, string Message)>();

        bool isValid = RequiredFieldHelper.Validate(this);
        if (!isValid)
        {
            foreach (var missing in RequiredFieldHelper.Missing(this))
                failures.Add(missing);

            if (RequiredFieldHelper.FirstMissing(this) is { } firstMissing)
                firstMissing.Focus();
        }

        if (_selectedPartyId <= 0)
        {
            const string partyMessage = "يرجى اختيار المورد.";
            errorProvider.SetError(txtSelectedParty, partyMessage);
            clsInputFeedback.ShowRejectTooltip(txtSelectedParty, partyMessage, toolTip);
            if (isValid) btnPickParty.Focus();
            isValid = false;
            failures.Add((txtSelectedParty, partyMessage));
        }
        else
        {
            errorProvider.SetError(txtSelectedParty, string.Empty);
        }

        // قاعدة المال (RULE-001) — ليست حكم «مطلوب»، فلا تُعلَن في RequiredFieldHelper (RULE-N172).
        if (numAmount.Value <= 0m)
        {
            const string amountMessage = "المبلغ يجب أن يكون أكبر من صفر.";
            errorProvider.SetError(numAmount, amountMessage);
            clsInputFeedback.ShowRejectTooltip(numAmount, amountMessage, liveTip);
            if (isValid) numAmount.Focus();
            isValid = false;
            failures.Add((numAmount, amountMessage));
        }
        else
        {
            errorProvider.SetError(numAmount, string.Empty);
        }

        // الفاتورة المرتبطة في نمط «ربط بفاتورة»: اختيار إلزامي (R-15-1) + حارس دفاعي
        // (المورد/الترحيل) + سقف المبلغ = المتبقي (R-15-3 · R-15-7) — نصوص T2 القائمة كما هي.
        if (IsLinkInvoiceMode)
        {
            if (_selectedInvoice is null)
            {
                const string invoiceRequired = "يرجى اختيار الفاتورة.";
                errorProvider.SetError(btnPickInvoice, invoiceRequired);
                clsInputFeedback.ShowRejectTooltip(btnPickInvoice, invoiceRequired, toolTip);
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
                failures.Add((btnPickInvoice, invoiceRequired));
            }
            else if (_selectedInvoice.PartyId != _selectedPartyId)
            {
                clsDialogs.Warning(InvalidInvoiceMessage);
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
                failures.Add((btnPickInvoice, InvalidInvoiceMessage));
            }
            else if (_selectedInvoice.Status != StatusPosted)
            {
                clsDialogs.Warning(InvalidInvoiceMessage);
                if (isValid) btnPickInvoice.Focus();
                isValid = false;
                failures.Add((btnPickInvoice, InvalidInvoiceMessage));
            }
            else if (numAmount.Value > _selectedInvoice.Remaining)
            {
                string remainingError =
                    $"المبلغ أكبر من المتبقي في الفاتورة ({clsFormat.Money(_selectedInvoice.Remaining)}).";
                errorProvider.SetError(numAmount, remainingError);
                clsInputFeedback.ShowRejectTooltip(numAmount, remainingError, liveTip);
                if (isValid) numAmount.Focus();
                isValid = false;
                failures.Add((numAmount, remainingError));
            }
            else
            {
                errorProvider.SetError(btnPickInvoice, string.Empty);
            }
        }

        // «طرف ثالث (اختياري)»: حقل اختياري بلا تحقق إلزامي — يُمسح أي خطأ سابق عليه فقط.
        errorProvider.SetError(cmbThirdParty, string.Empty);

        return failures;
    }

    /// <summary>
    /// قراءة رقم السند في وضع الإضافة: رقم السند إلزامي في T2 («يرجى إدخال رقم السند.»)،
    /// ثم رقم صحيح &gt; 0 (والرفض النهائي في الخدمة) — نفس رسائل الشل حرفياً.
    /// </summary>
    public override bool TryReadDocumentNumber(bool isNew, out int? enteredNo)
    {
        enteredNo = null;
        _lastReadNumber = null;

        if (!isNew)
        {
            errorProvider.SetError(txtDocumentNo, string.Empty);
            return true;
        }

        if (string.IsNullOrWhiteSpace(txtDocumentNo.Text))
        {
            const string required = "يرجى إدخال رقم السند.";
            errorProvider.SetError(txtDocumentNo, required);
            clsInputFeedback.ShowRejectTooltip(txtDocumentNo, required, toolTip);
            clsDialogs.Warning(required);
            txtDocumentNo.Focus();
            return false;
        }

        if (!DocumentNumberHelper.TryGetNumber(txtDocumentNo, out int number, out string numberError))
        {
            errorProvider.SetError(txtDocumentNo, numberError);
            clsInputFeedback.ShowRejectTooltip(txtDocumentNo, numberError, toolTip);
            clsDialogs.Warning(numberError);
            txtDocumentNo.Focus();
            return false;
        }

        errorProvider.SetError(txtDocumentNo, string.Empty);
        enteredNo = number;
        _lastReadNumber = number;
        return true;
    }

    /// <summary>بناء طلب حفظ T2 (مورد + صرف) — نفس حقول/قيم فرع T2 من btnSave_Click.</summary>
    public override CashDocumentSaveRequest BuildSaveRequest(int? documentId)
    {
        var thirdParty = SelectedThirdParty;

        return new CashDocumentSaveRequest(
            Kind: CashDocumentKind.SupplierPayment,
            Id: documentId,
            PartyId: _selectedPartyId,
            CashBoxId: TryGetSelectedId(cmbCashBox) ?? 0,
            Amount: numAmount.Value,
            PaymentMethod: GetSelectedPaymentMethod(),
            DocumentDate: dtpDate.Value.Date,
            DocumentNo: _lastReadNumber,
            Notes: string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
            PurchaseInvoiceId: IsLinkInvoiceMode ? _selectedInvoice?.Id : null,
            OriginalDocumentId: null,
            ThirdPartyId: thirdParty?.Id,
            ThirdPartyDisplay: thirdParty?.Display,
            LinkedInvoiceId: null,
            ReversalInvoiceId: null);
    }

    /// <summary>البيان التلقائي لسند صرف المورد (صيغة <see cref="AutoNotesHelper.SupplierPayment"/> — مع رقم فاتورة الشراء عند الربط).</summary>
    protected override string BuildAutoNote()
    {
        decimal amount = numAmount.Value;
        if (amount <= 0m) return string.Empty;
        if (_selectedPartyId <= 0) return string.Empty;

        string? invoiceNo = IsLinkInvoiceMode && _selectedInvoice is not null
            ? _selectedInvoice.InvoiceNo
            : null;

        return AutoNotesHelper.SupplierPayment(_selectedPartyName, amount, invoiceNo);
    }

    // ── الطرف المختار ─────────────────────────────────────────────────────────

    /// <summary>
    /// يعرض الطرف المختار في <c>txtSelectedParty</c> ورقمه في <c>txtPartyId</c> (RULE-N264).
    /// تبديل الطرف يفرّغ الفاتورة المرتبطة — لا يبقى ربط طرف سابق.
    /// </summary>
    private void SetSelectedParty(int id, string? name)
    {
        if (id > 0)
        {
            if (id != _selectedPartyId)
                SetSelectedInvoice(null);

            _selectedPartyId = id;
            _selectedPartyName = string.IsNullOrWhiteSpace(name)
                ? $"مورد #{id}"
                : name.Trim();
        }
        else
        {
            _selectedPartyId = 0;
            _selectedPartyName = string.Empty;
            SetSelectedInvoice(null);
        }

        txtSelectedParty.Text = _selectedPartyName;
        txtPartyId.Text = _selectedPartyId > 0
            ? _selectedPartyId.ToString(CultureInfo.InvariantCulture)
            : string.Empty;

        RaisePartyChanged();   // ترشيح الشبكة بالطرف المختار (معتمد س-2) — يملك الشبكةَ الشل
        RefreshAutoNotes();    // R-19-3 — طرف جديد = إعادة توليد البيان التلقائي (ما دام لم يُحرَّر يدوياً)
        NotifyDirtyChanged();
    }

    private void SelectCashBox(int? cashBoxId)
    {
        // مستند محفوظ: تحرير قفل «افتراضي» أولاً (المربع غير محدد والقائمة مفعّلة) ثم تُعيَّن قيمة المستند.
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

    private void UpdateAmountValue()
    {
        lblAmountValue.Text = clsFormat.Money(numAmount.Value);
    }

    // ── الفاتورة المرتبطة (T2 — «ربط بفاتورة» — TASK-086 §3.1) ────────────────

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

    private void SetSelectedInvoice(LinkedInvoiceInfo? invoice, bool applyAmount = true)
    {
        _selectedInvoice = invoice;

        if (invoice is null)
        {
            txtSelectedInvoice.Clear();
            lblInvoiceDetails.Text = "—";
            errorProvider.SetError(btnPickInvoice, string.Empty);
            numAmount.Maximum = _defaultAmountMaximum;   // إلغاء الربط/التبديل للمفتوح ⇒ السقف العام
            RefreshAutoNotes();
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
            UpdateAmountValue();
            errorProvider.SetError(numAmount, string.Empty);
        }
        else
        {
            // تحميل مستند محفوظ: السقف = المتبقي دون تغيير المبلغ المحمَّل.
            decimal cap = Math.Max(invoice.Remaining, numAmount.Value);
            numAmount.Maximum = Math.Min(cap, _defaultAmountMaximum);
        }

        errorProvider.SetError(btnPickInvoice, string.Empty);
        RefreshAutoNotes();
    }

    // ── الأحداث ───────────────────────────────────────────────────────────────

    private void btnPickParty_Click(object? sender, EventArgs e)
    {
        if (_isLoadedDocument || !_editable) return;

        try
        {
            using var dialog = Resolve<frmSupplierSelection>();

            SupplierDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;

            Form? owner = FindForm();
            var dialogResult = owner is not null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
            if (dialogResult != DialogResult.OK || picked is not { } supplier)
                return;

            SetSelectedParty(supplier.Id, supplier.Name);
            errorProvider.SetError(txtSelectedParty, string.Empty);
            ApplyEditorEnabled();

            if (IsLinkInvoiceMode)
            {
                // أول حقل بعد الطرف في ترتيب العرض هو زر اختيار الفاتورة (§5.2).
                btnPickInvoice.Focus();
            }
            else
            {
                numAmount.Focus();
                numAmount.Select(0, numAmount.Text.Length);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح منتقي المورد في شاشة السندات النقدية");
            clsDialogs.Error("تعذر فتح قائمة الاختيار. يرجى إعادة المحاولة.");
        }
    }

    private void btnPickInvoice_Click(object? sender, EventArgs e)
    {
        if (!IsLinkInvoiceMode) return;
        if (!CanEditInvoiceLink) return;

        if (_selectedPartyId <= 0)
        {
            clsDialogs.Warning("يرجى اختيار المورد أولاً.");
            btnPickParty.Focus();
            return;
        }

        try
        {
            // T2 — شاشة اختيار فاتورة الشراء القائمة بتهيئة «سند صرف مورد» (نفس _PickPurchaseInvoice في الشل).
            using var dialog = Resolve<frmPurchaseInvoiceSelection>();
            dialog.ConfigureForSupplierPayment(_selectedPartyId, _selectedPartyName);

            PurchaseInvoiceDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;

            Form? owner = FindForm();
            var dialogResult = owner is not null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
            if (dialogResult != DialogResult.OK || picked is not { } invoice)
                return;

            SetSelectedInvoice(BuildPurchaseLinked(invoice));
            ApplyEditorEnabled();
            ApplyLinkLayout();
            NotifyDirtyChanged();

            numAmount.Focus();
            numAmount.Select(0, numAmount.Text.Length);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح قائمة اختيار فاتورة الشراء المرتبطة ({Kind})", CashDocumentKind.SupplierPayment);
            clsDialogs.Error("تعذر فتح قائمة فواتير الشراء. يرجى إعادة المحاولة.");
        }
    }

    private void btnClearInvoice_Click(object? sender, EventArgs e)
    {
        if (!IsLinkInvoiceMode) return;
        if (!CanEditInvoiceLink) return;

        // R-17-2 · Q-3: مسح الفاتورة المختارة وإعادة السقف العام والبيان التلقائي (إن لم يُحرَّر يدوياً).
        SetSelectedInvoice(null);
        ApplyEditorEnabled();
        ApplyLinkLayout();
        NotifyDirtyChanged();

        if (btnPickInvoice.Enabled)
            btnPickInvoice.Focus();
    }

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

    private void cmbPaymentMethod_SelectedIndexChanged(object? sender, EventArgs e)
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
