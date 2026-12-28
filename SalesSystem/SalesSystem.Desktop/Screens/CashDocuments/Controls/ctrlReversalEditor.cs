using System.ComponentModel;
using System.Globalization;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using Serilog;

namespace SalesSystem.Desktop.Screens.CashDocuments.Controls;

/// <summary>
/// محرِّر **عكس السند النقدي (T3 · T4)** — المرحلة 2‑ج من تقسيم <c>frmCashDocumentsMaster</c>
/// (<c>TASK-089</c> · <c>docs/design/SPLIT-cash-documents-controls.md</c> §2.4/§2.5):
/// نسخة واحدة تخدم الاتجاهين — يُحقن الاتجاه بـ<see cref="Configure"/> قبل <see cref="Attach"/>:
/// <list type="bullet">
/// <item><b>T3</b> <see cref="CashDocumentKind.CustomerReceiptReversal"/> — عميل + صرف = عكس سند قبض.</item>
/// <item><b>T4</b> <see cref="CashDocumentKind.SupplierPaymentReversal"/> — مورد + قبض = عكس سند صرف.</item>
/// </list>
/// يملك حقول العكس وحدها في مصمّمه (الطرف + رقمه · <c>gbOriginalDocument</c> «المستند الأصلي — المتبقي القابل للعكس»
/// وأبناءه الثلاثة عشر · صف «الفاتورة (التخصيص)» · <c>cmsOriginal</c> · المبلغ + التفقيط الحيّ · الصندوق + «افتراضي» ·
/// طريقة الدفع · التاريخ · رقم السند · البيان · الطرف الثالث)، وقوائمه المرجعية، ومنتقيات الطرف، وتحقيقه،
/// وبيانه التلقائي (<see cref="AutoNotesHelper.ReceiptReversal"/> /
/// <see cref="AutoNotesHelper.PaymentReversal"/>), وبناء طلب الحفظ — بنفس نصوص وقواعد وسقوف فروع T3/T4 في الشل حرفياً.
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
public partial class ctrlReversalEditor : CashDocumentEditorBase
{
    private const byte StatusDraft = 1;

    private const string SelectCashBoxMessage = "يرجى اختيار الصندوق.";
    private const string CashBoxTooltip = "الصندوق الذي يُخصم منه/إليه المبلغ (إلزامي)";
    private const string DefaultOriginalSummary = "الأصلي: 0.00 — المُعكَس سابقاً: 0.00 — المتبقي القابل للعكس: 0.00";
    private const string DefaultOriginalCount = "عدد العكوس: 0";
    private const string DefaultRevInvoiceCap = "سقف العكس: 0.00";
    private const string RevInvoiceRequiredMessage = "يرجى اختيار الفاتورة المرتبطة بالسند الأصلي.";

    // Minor #2 — سند العكس المحفوظ: الصندوق والمستند الأصلي لا يتغيران بعد الحفظ (نفس قيد BLL/الـMock — RULE-N167).
    private const string ReversalSourceLockedDraftHint =
        "الصندوق/المستند الأصلي غير قابلين للتغيير بعد الحفظ — ألغِ المسودة وأنشئ عكساً جديداً";
    private const string ReversalSourceLockedHint = "الصندوق/المستند الأصلي غير قابلين للتغيير بعد الحفظ";

    private ICashDocumentsDesktopService CashDocumentsService => Resolve<ICashDocumentsDesktopService>();
    private ICashBoxDesktopService CashBoxService => Resolve<ICashBoxDesktopService>();

    // ── القوائم المرجعية ──────────────────────────────────────────────────────
    private readonly List<CashBoxDto> _cashBoxes = new();
    private readonly List<CashThirdPartyOptionDto> _thirdPartyOptions = new();
    private bool _suppressThirdPartyEvents;

    // ── حالة العنصر ───────────────────────────────────────────────────────────
    private readonly decimal _defaultAmountMaximum;

    /// <summary>الاتجاه المُهيَّأ بـ<see cref="Configure"/> (T3 افتراضياً — يطابق مصمّم العنصر).</summary>
    private CashDocumentKind _kind = CashDocumentKind.CustomerReceiptReversal;

    private int _selectedPartyId;
    private string _selectedPartyName = string.Empty;

    // ── المستند الأصلي (T3/T4) ────────────────────────────────────────────────
    private readonly List<CashReversalSourceDto> _originalOptions = new();
    private CashReversalSourceDto? _original;
    private readonly List<CashReversalInvoiceDto> _revInvoiceOptions = new();
    private CashReversalInvoiceDto? _revInvoice;

    /// <summary>الفاتورة المحفوظة لهذه المسودة استُنفدت بعكوس أخرى (ليست ضمن <see cref="_revInvoiceOptions"/>) — Minor #13.</summary>
    private bool _revInvoiceExhausted;

    private bool _isLoadedDocument;
    private byte _loadedStatus = StatusDraft;
    private decimal _loadedAmount;
    private string? _loadedNotes;
    private int? _loadedCashBoxId;
    private byte _loadedPaymentMethod = 1;
    private int? _loadedOriginalId;
    private int? _loadedRevInvoiceId;
    private int? _loadedThirdPartyId;

    private int? _addingDefaultCashBoxId;
    private int? _lastReadNumber;
    private bool _editable;
    private int _loadToken;

    private int _suppressDirtyNotify;
    private bool _lastDirty;

    public ctrlReversalEditor()
    {
        InitializeComponent();
        _defaultAmountMaximum = numAmount.Maximum;

        BindPaymentMethods();

        // RULE-N191/RULE-N193 — Enter داخل نطاق العنصر ثم يُسلِّم لزر الوضع الحالي للشل (AcceptButton).
        WireCommonKeyboard(this, () => FindForm()?.AcceptButton as Button);

        // RULE-N43/RULE-N154 — مظهر التعطيل الموحّد لأزرار العنصر.
        KeyboardHelper.WireButtonDisabledVisual(btnPickParty, btnPickOriginal, btnPickRevInvoice);

        // RULE-N180…N183 — بعد WireFocusHighlight وقبل GreenThemeHelper.Apply.
        // قاعدة واحدة (الصندوق) — الطرف والمبلغ والمستند الأصلي/الفاتورة رسائلهم تُقيَّم في Validate كما في الشل (RULE-N172).
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbCashBox, SelectCashBoxMessage));

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip,
            (numAmount, "المبلغ", LiveTafqeetHelper.ReadMode.Money));

        ApplyRevInvoiceVisibility();
        ApplyUiTheme();
    }

    // ── العقد ICashDocumentEditor ─────────────────────────────────────────────

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override CashDocumentKind Kind => _kind;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int PreferredHeight => 468;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsPost => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsCancel => true;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool AllowsEdit => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool SupportsLinkMode => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsEditLocked => false;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string DocumentNumberText => txtDocumentNo.Text;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override string PartyDisplay => _selectedPartyName;

    /// <summary>معرّف الطرف المختار (عميل T3 / مورد T4) — يستهلكه الشل لترشيح الشبكة بالطرف (معتمد س‑2).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override int PartyId => _selectedPartyId;

    /// <summary>مبلغ العكس المدخل — يستهلكه الشل في نصّ تأكيد الترحيل (رسالة T3/T4).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Amount => numAmount.Value;

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public override bool IsDirty
    {
        get
        {
            if (!_isLoadedDocument)
            {
                // وضع الإضافة/التهيئة — نفس عناصر حارس الشل الخاصة بـT3/T4.
                return _selectedPartyId > 0
                    || numAmount.Value > 0m
                    || !string.IsNullOrWhiteSpace(txtNotes.Text)
                    || _original is not null
                    || SelectedThirdParty is not null
                    || TryGetSelectedId(cmbCashBox) != _addingDefaultCashBoxId
                    || dtpDate.Value.Date != DateTime.Today
                    || GetSelectedPaymentMethod() != 1;
            }

            if (_loadedStatus != StatusDraft) return false;

            // مستند محمَّل — مقارنة باللقطة المحفوظة (نفس مقارنة الشل الخاصة بـT3/T4).
            return numAmount.Value != _loadedAmount
                || !string.Equals(txtNotes.Text.Trim(), _loadedNotes ?? string.Empty, StringComparison.Ordinal)
                || TryGetSelectedId(cmbCashBox) != _loadedCashBoxId
                || GetSelectedPaymentMethod() != _loadedPaymentMethod
                || _original?.OriginalId != _loadedOriginalId
                || _revInvoice?.InvoiceId != _loadedRevInvoiceId
                || SelectedThirdParty?.Id != _loadedThirdPartyId;
        }
    }

    protected override TextBox NotesBox => txtNotes;

    private bool IsCustomerKind => _kind == CashDocumentKind.CustomerReceiptReversal;

    /// <summary>الثيم الأخضر للعنصر — آخر خطوة في تهيئة المظهر (RULE-N50).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>
    /// تهيئة اتجاه العنصر — T3 (عميل + صرف) أو T4 (مورد + قبض) — تُستدعى من الشل قبل <see cref="Attach"/>
    /// (نفس النوع يُحلّ مرتين في DI · <c>docs/design/SPLIT-cash-documents-controls.md</c> §2.4).
    /// نصوص حقول الطرف/عنوان الصندوق كما في الشل.
    /// </summary>
    public override void Configure(CashDocumentKind kind)
    {
        _kind = kind;

        bool customer = kind == CashDocumentKind.CustomerReceiptReversal;
        lblParty.Text = customer ? "العميل:" : "المورد:";
        btnPickParty.Text = customer ? "✅ اختيار عميل" : "✅ اختيار مورد";
        txtSelectedParty.PlaceholderText = customer ? "— اختر عميلاً —" : "— اختر مورداً —";
        gbDocument.Text = customer ? "بيانات عكس سند القبض" : "بيانات عكس سند الصرف";
        lblAmount.Text = "مبلغ العكس:";
    }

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
    /// مستند ⇒ تعبئة حقول T3/T4 + المستند الأصلي وفاتورة التخصيص المحفوظة (قراءة الخدمة كما في الشل).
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
                _loadedStatus = StatusDraft;
                ResetFields();
                return;
            }

            _isLoadedDocument = true;
            _loadedStatus = document.Status;
            _loadedAmount = document.Amount;
            _loadedNotes = document.Notes;
            _loadedCashBoxId = document.CashBoxId;
            _loadedPaymentMethod = document.PaymentMethod;
            _loadedOriginalId = document.OriginalDocumentId;
            _loadedRevInvoiceId = document.ReversalInvoiceId;
            _loadedThirdPartyId = document.ThirdPartyId is int tpId && tpId > 0 ? tpId : null;

            DocumentNumberHelper.ShowStored(txtDocumentNo, document.DocumentNo);
            SetThirdPartySelection(_loadedThirdPartyId, document.ThirdPartyDisplay);
            dtpDate.Value = document.DocumentDate.Date;
            SetSelectedParty(document.PartyId, document.PartyName);
            SelectCashBox(document.CashBoxId);
            // سقف الحقل من المصمّم لا يكفي لمبلغ محفوظ أكبر: نوسّعه قبل الإسناد بدل قصّه بصمت.
            if (numAmount.Maximum < document.Amount)
                numAmount.Maximum = document.Amount;
            numAmount.Value = NumericInputHelper.Clamp(numAmount, document.Amount);
            SetNotesTextSilently(document.Notes ?? string.Empty);
            SelectPaymentMethod(document.PaymentMethod);
            ClearOriginal();

            // المستند الأصلي (T3/T4) — نفس ترتيب فرع T3/T4 من _ApplyDocumentToEditorAsync في الشل.
            if (document.OriginalDocumentId is int originalId)
            {
                // Minor #2 — استثناء مسودة العكس الجاري تعديلها من المحجوز مشروط بـStatusDraft فقط
                // (نفس شرط نداء الفواتير أدناه): عكس مُرحَّل/ملغى يُحمَّل للعرض بلا استثناء نفسه.
                var sourceRes = await CashDocumentsService.GetReversalSourceAsync(_kind, originalId,
                    excludeReversalId: document.Status == StatusDraft ? document.Id : null);

                if (token != _loadToken) return;

                if (sourceRes.IsSuccess && sourceRes.Value is not null)
                {
                    // R-20 — مسودة العكس الجاري تعديلها تُستثنى من المحجوز عند حساب القابل للعكس على الفاتورة.
                    // Minor #3 — عند التحميل لا تُختار فاتورة تلقائياً (ولا بديل صامت عن الفاتورة المحفوظة).
                    await ApplyOriginalAsync(sourceRes.Value, applyAmount: false,
                        excludeReversalId: document.Status == StatusDraft ? document.Id : null,
                        autoSelectSingleInvoice: false);

                    if (token != _loadToken) return;

                    if (numAmount.Value > document.Amount) numAmount.Value = document.Amount;

                    // الفاتورة المرتبطة المحفوظة (R-20 — «العكس المرتبط بالفاتورة»).
                    if (document.ReversalInvoiceId is int revInvoiceId)
                    {
                        var savedInvoice = _revInvoiceOptions.FirstOrDefault(v => v.InvoiceId == revInvoiceId);
                        if (savedInvoice is not null)
                        {
                            SetRevInvoice(savedInvoice, applyAmount: false);
                        }
                        else if (_revInvoice is null)
                        {
                            // Minor #13 — الفاتورة المحفوظة لم تعد قابلة للعكس (استُنفدت بعكوس أخرى):
                            // تُعرض للعلم بحالة «مستنفدة»، ويمنعها Validate برسالة عربية واضحة لها مخرج.
                            _revInvoiceExhausted = true;
                            txtRevInvoice.Text =
                                $"فاتورة رقم {document.ReversalInvoiceNo ?? revInvoiceId.ToString(CultureInfo.InvariantCulture)} — {_selectedPartyName} — مستنفدة (غير قابلة للعكس)";
                            txtRevInvoiceId.Text = revInvoiceId.ToString(CultureInfo.InvariantCulture);
                            lblRevInvoiceCap.Text = CapText(Math.Max(0m, _original?.ReversibleRemaining ?? 0m));
                            ApplyRevInvoiceVisibility();
                        }
                    }

                    // Minor #13 — المستنفدة أُسقطت من الاختيار الفعّال ⇒ لا يُعدّ المستند المحمَّل «معدَّلاً» فور تحميله.
                    _loadedRevInvoiceId = _revInvoice?.InvoiceId
                        ?? (_revInvoiceExhausted ? null : document.ReversalInvoiceId);
                }
                else
                {
                    _original = null;
                    _revInvoice = null;
                    _revInvoiceOptions.Clear();
                    txtOriginalNo.Text = document.OriginalDocumentNo ?? string.Empty;
                    txtOriginalId.Text = originalId.ToString(CultureInfo.InvariantCulture);
                    lblOriginalSummary.Text = "—";
                    lblOriginalCount.Text = DefaultOriginalCount;
                    ApplyRevInvoiceVisibility();
                    Log.Warning("تعذر تحميل المستند الأصلي {OriginalId} للمستند العاكس {DocumentId}: {Error}",
                        originalId, document.Id, sourceRes.Error);
                }
            }

            // R-19-3: البيان المحفوظ «تلقائي» فقط إن طابق الصيغة المطابقة لسياق التركيبة.
            NotesAuto = !string.IsNullOrWhiteSpace(_loadedNotes)
                && string.Equals(_loadedNotes.Trim(), BuildAutoNote(), StringComparison.Ordinal);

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
            _loadedStatus = StatusDraft;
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

    /// <summary>إعادة ضبط الحقول لإعادة الضبط/وضع العرض — نفس ترتيب فرع T3/T4 من _ResetForm.</summary>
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
        ClearOriginal();
        SetSelectedParty(0, null);

        // مستند جديد/إعادة ضبط: حالة «جديد» من آخر ربط عبر البيت الواحد (RULE-N169).
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
        _addingDefaultCashBoxId = TryGetSelectedId(cmbCashBox);
        UpdateAmountValue();
    }

    /// <summary>رقم السند التالي المقترح في وضع الإضافة (نفس منطق الشل — ترقيم مستقل لنوع العكس).</summary>
    public override async Task LoadNextNumberAsync(CancellationToken ct = default)
    {
        if (ServiceProvider is null) return;

        var result = await CashDocumentsService.GetNextNumberAsync(_kind, ct);

        if (result.IsSuccess && result.Value > 0
            && !txtDocumentNo.IsDisposed && string.IsNullOrWhiteSpace(txtDocumentNo.Text))
        {
            txtDocumentNo.Text = result.Value.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// تفعيل/تعطيل حقول T3/T4 (نقل فرع T3/T4 من _SetEditorEnabled): الطرف والتاريخ يُقفلان في التعديل،
    /// والصندوق والمستند الأصلي يُقفلان في التعديل (Minor #2 — R-20)، والطرف يتبع التفعيل.
    /// </summary>
    public override void SetEditable(bool enabled)
    {
        _editable = enabled;
        ApplyEditorEnabled();
    }

    private void ApplyEditorEnabled()
    {
        bool editing = _isLoadedDocument;

        // عقد التعديل لا يحمل الطرف ولا التاريخ ⇒ يُقفلان في التعديل (مقيس في الشل).
        txtSelectedParty.Enabled = _editable && !editing;
        btnPickParty.Enabled = _editable && !editing;
        dtpDate.Enabled = _editable && !editing;
        numAmount.Enabled = _editable;
        cmbPaymentMethod.Enabled = _editable;
        txtNotes.Enabled = _editable;

        // Minor #2 — سند العكس المحفوظ: الصندوق والمستند الأصلي مقفولان في التعديل (نفس قيد BLL
        // CashReversalService.UpdateAsync والـMock، وبنفس نصوص الرفض — RULE-N167) مع تلميح موجز.
        bool reversalSourceLocked = editing;
        string reversalLockedHint = _loadedStatus == StatusDraft
            ? ReversalSourceLockedDraftHint
            : ReversalSourceLockedHint;

        // RULE-N169 — حالة مربع «افتراضي» وقائمة الصندوق معاً عبر البيت الواحد DefaultSelectionHelper.
        DefaultSelectionHelper.ApplyToggleEnabled(
            chkDefaultCashBox, cmbCashBox, _editable && !reversalSourceLocked);
        toolTip.SetToolTip(cmbCashBox, reversalSourceLocked
            ? reversalLockedHint
            : CashBoxTooltip);

        btnPickOriginal.Enabled = _editable && !reversalSourceLocked;
        toolTip.SetToolTip(btnPickOriginal, reversalSourceLocked
            ? reversalLockedHint
            : "سندات الطرف المُرحّلة التي لها متبقٍّ قابل للعكس");
        btnPickRevInvoice.Enabled = _editable && _original is not null && CanPickRevInvoice;

        // «طرف ثالث (اختياري)» يتبع تفعيل المحرر فقط — بلا شرط CheckBox ولا تفعيل مشروط.
        cmbThirdParty.Enabled = _editable;
    }

    /// <summary>رقم السند قابل للتعديل في «جديد/إضافة» فقط (D-08).</summary>
    public void SetNumberEditable(bool editable)
    {
        DocumentNumberHelper.SetEditable(txtDocumentNo, editable);
    }

    /// <summary>T5 فقط يفتح التحرير — T3/T4 لا-op.</summary>
    public override void BeginEdit()
    {
    }

    /// <summary>أول حقل قابل للتحرير في ترتيب العرض = منتقي الطرف (RULE-N191 — كما _StartNewEntrySafe).</summary>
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
    /// تحقق محرّر عكس السند — نفس فروع T3/T4 من _ValidateEditor حرفياً:
    /// (1) المطلوب من البيت الواحد (الصندوق)، (2) الطرف (عميل/مورد)، (3) قاعدة المال «المبلغ &gt; صفر»،
    /// (4) المستند الأصلي والمتبقي القابل للعكس، (5) «الفاتورة (التخصيص)» وسقفها (R-20).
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
            string partyMessage = IsCustomerKind ? "يرجى اختيار العميل." : "يرجى اختيار المورد.";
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

        // المستند الأصلي (T3/T4).
        if (_original is null)
        {
            const string originalRequired = "يرجى اختيار المستند الأصلي.";
            errorProvider.SetError(btnPickOriginal, originalRequired);
            clsInputFeedback.ShowRejectTooltip(btnPickOriginal, originalRequired, toolTip);
            if (isValid) btnPickOriginal.Focus();
            isValid = false;
            failures.Add((btnPickOriginal, originalRequired));
        }
        else if (numAmount.Value > _original.ReversibleRemaining)
        {
            string remainingError =
                $"المبلغ يتجاوز المتبقي القابل للعكس من المستند الأصلي (المتبقي: {clsFormat.Money(_original.ReversibleRemaining)}).";
            errorProvider.SetError(numAmount, remainingError);
            clsInputFeedback.ShowRejectTooltip(numAmount, remainingError, liveTip);
            if (isValid) numAmount.Focus();
            isValid = false;
            failures.Add((numAmount, remainingError));
        }
        else
        {
            errorProvider.SetError(btnPickOriginal, string.Empty);
        }

        // R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»:
        // إن كان للسند الأصلي تخصيص قابل للعكس ⇒ اختيار الفاتورة إلزامي + سقف المخصّص عليها.
        if (_original is not null)
        {
            if (_revInvoiceExhausted && _revInvoice is null)
            {
                // Minor #13 — الفاتورة المحفوظة استُنفدت بعكوس أخرى: رسالة واضحة ولها مخرج
                // (اختيار فاتورة أخرى من المتاح · تعديل المبلغ · إلغاء المسودة وإنشاء عكس جديد).
                const string exhaustedError =
                    "الفاتورة المرتبطة بهذا العكس استُنفدت (غير قابلة للعكس) — اختر فاتورة أخرى من المتاح إن وُجدت، أو ألغِ المسودة وأنشئ عكساً جديداً.";
                errorProvider.SetError(btnPickRevInvoice, exhaustedError);
                clsInputFeedback.ShowRejectTooltip(btnPickRevInvoice, exhaustedError, toolTip);
                if (isValid)
                {
                    if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled) btnPickRevInvoice.Focus();
                    else numAmount.Focus();
                }
                isValid = false;
                failures.Add((btnPickRevInvoice, exhaustedError));
            }
            else if (_revInvoiceOptions.Count > 0 && _revInvoice is null)
            {
                errorProvider.SetError(btnPickRevInvoice, RevInvoiceRequiredMessage);
                clsInputFeedback.ShowRejectTooltip(btnPickRevInvoice, RevInvoiceRequiredMessage, toolTip);
                if (isValid) btnPickRevInvoice.Focus();
                isValid = false;
                failures.Add((btnPickRevInvoice, RevInvoiceRequiredMessage));
            }
            else if (_revInvoice is not null
                && numAmount.Value <= _original.ReversibleRemaining
                && numAmount.Value > _revInvoice.Reversible)
            {
                string invoiceError =
                    $"المبلغ أكبر من المخصّص المتبقي على الفاتورة (المتبقي للعكس: {clsFormat.Money(_revInvoice.Reversible)}).";
                errorProvider.SetError(numAmount, invoiceError);
                clsInputFeedback.ShowRejectTooltip(numAmount, invoiceError, liveTip);
                if (isValid) numAmount.Focus();
                isValid = false;
                failures.Add((numAmount, invoiceError));
            }
            else
            {
                errorProvider.SetError(btnPickRevInvoice, string.Empty);
            }
        }

        // «طرف ثالث (اختياري)»: حقل اختياري بلا تحقق إلزامي — يُمسح أي خطأ سابق عليه فقط.
        errorProvider.SetError(cmbThirdParty, string.Empty);

        return failures;
    }

    /// <summary>قراءة رقم السند في وضع الإضافة (رقم صحيح &gt; 0 — والرفض النهائي في الخدمة).</summary>
    public override bool TryReadDocumentNumber(bool isNew, out int? enteredNo)
    {
        enteredNo = null;
        _lastReadNumber = null;

        if (!isNew)
        {
            errorProvider.SetError(txtDocumentNo, string.Empty);
            return true;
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

    /// <summary>بناء طلب حفظ T3/T4 (عكس سند قبض/صرف) — نفس حقول/قيم فرع العكس من btnSave_Click.</summary>
    public override CashDocumentSaveRequest BuildSaveRequest(int? documentId)
    {
        var thirdParty = SelectedThirdParty;

        return new CashDocumentSaveRequest(
            Kind: _kind,
            Id: documentId,
            PartyId: _selectedPartyId,
            CashBoxId: TryGetSelectedId(cmbCashBox) ?? 0,
            Amount: numAmount.Value,
            PaymentMethod: GetSelectedPaymentMethod(),
            DocumentDate: dtpDate.Value.Date,
            DocumentNo: _lastReadNumber,
            Notes: string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
            PurchaseInvoiceId: null,
            OriginalDocumentId: _original?.OriginalId,
            ThirdPartyId: thirdParty?.Id,
            ThirdPartyDisplay: thirdParty?.Display,
            LinkedInvoiceId: null,
            ReversalInvoiceId: _revInvoice?.InvoiceId);
    }

    /// <summary>البيان التلقائي للعكس (صيغة <see cref="AutoNotesHelper.ReceiptReversal"/> / <see cref="AutoNotesHelper.PaymentReversal"/> — مع الفاتورة عند اختيارها).</summary>
    protected override string BuildAutoNote()
    {
        decimal amount = numAmount.Value;
        if (amount <= 0m) return string.Empty;
        if (_original is null || _selectedPartyId <= 0) return string.Empty;

        // R-20-7 · §14.1.1 (صفّا 8–9): مع فاتورة السند الأصلي تُضاف «الفاتورة {#}» (InvoiceNo) إلى الصيغة.
        string? invoiceNo = _revInvoice?.InvoiceNo;

        return IsCustomerKind
            ? AutoNotesHelper.ReceiptReversal(_selectedPartyName, amount, _original.DocumentNo, invoiceNo)
            : AutoNotesHelper.PaymentReversal(_selectedPartyName, amount, _original.DocumentNo, invoiceNo);
    }

    // ── المستند الأصلي (T3/T4) ─────────────────────────────────────────────────

    private void ClearOriginal()
    {
        _original = null;
        _originalOptions.Clear();
        txtOriginalNo.Clear();
        txtOriginalId.Clear();
        lblOriginalSummary.Text = DefaultOriginalSummary;
        lblOriginalCount.Text = DefaultOriginalCount;
        numAmount.Maximum = _defaultAmountMaximum;
        errorProvider.SetError(btnPickOriginal, string.Empty);
        ClearRevInvoice();
        RefreshAutoNotes();
    }

    /// <summary>
    /// R-20 (قرار المالك 2026-12-28) — «العكس المرتبط بالفاتورة»: يطبّق السند الأصلي المختار
    /// (القراءة المالية + السقف العام) ثم يجلب فواتير السند الأصلي المخصَّص عليها:
    /// فاتورة واحدة ⇒ تُملأ تلقائياً · أكثر من تخصيص ⇒ الصف ظاهر فارغ + زر «📄 اختيار الفاتورة» ·
    /// بلا تخصيص (مبلغ مفتوح / تخصيص مستنفد) ⇒ الصف مخفي («إخفاء لا تعطيل» — §6.5).
    /// </summary>
    private async Task ApplyOriginalAsync(
        CashReversalSourceDto source, bool applyAmount = true, int? excludeReversalId = null,
        bool autoSelectSingleInvoice = true)
    {
        _original = source;
        _revInvoice = null;
        _revInvoiceExhausted = false;
        _revInvoiceOptions.Clear();

        txtOriginalNo.Text = source.DocumentNo;
        txtOriginalId.Text = source.OriginalId.ToString(CultureInfo.InvariantCulture);
        lblOriginalSummary.Text =
            $"الأصلي: {clsFormat.Money(source.OriginalAmount)}"
            + $" — المُعكَس سابقاً: {clsFormat.Money(source.ReversedAmount)}"
            + $" — المتبقي القابل للعكس: {clsFormat.Money(source.ReversibleRemaining)}";
        lblOriginalCount.Text = $"عدد العكوس: {clsFormat.Number(source.ReversalCount)}";

        // سقف المبلغ العام = المتبقي القابل للعكس من السند الأصلي (R-04-4).
        decimal cap = Math.Max(0m, source.ReversibleRemaining);
        if (numAmount.Value > cap)
            numAmount.Value = cap;
        numAmount.Maximum = cap;
        if (applyAmount && cap > 0m)
            numAmount.Value = cap;

        UpdateAmountValue();
        errorProvider.SetError(btnPickOriginal, string.Empty);

        var invoiceResult = await CashDocumentsService.GetReversalInvoicesAsync(
            _kind, source.OriginalId, excludeReversalId);

        if (invoiceResult.IsSuccess && invoiceResult.Value is { Count: > 0 })
        {
            _revInvoiceOptions.AddRange(invoiceResult.Value);
            lblRevInvoiceCap.Text = CapText(cap);

            // فاتورة واحدة فقط ⇒ تُختار تلقائياً في وضع الإضافة/اختيار أصل جديد فقط (Minor #3):
            // عند تحميل مستند محفوظ لا تُختار غير فاتورته المحفوظة (بلا بديل صامت).
            if (autoSelectSingleInvoice && _revInvoiceOptions.Count == 1)
                SetRevInvoice(_revInvoiceOptions[0], applyAmount);
        }
        else if (!invoiceResult.IsSuccess)
        {
            Log.Warning("تعذر تحميل فواتير المستند الأصلي {OriginalId} للعكس ({Kind}): {Error}",
                source.OriginalId, _kind, invoiceResult.Error);
        }

        ApplyRevInvoiceVisibility();
        RefreshAutoNotes();   // R-19 · R-20-7 — صيغة العكس (مع رقم الفاتورة إن اختيرت)
        ApplyEditorEnabled();
    }

    /// <summary>
    /// تطبيق المستند الأصلي المختار من قائمة السياق «↩ عكس السند» في الشل (T3/T4): يختار الطرف
    /// ثم يطبّق الأصل (وسقف المبلغ) ثم يركّز الخطوة التالية (<c>cmsReverse_Click</c> — المرحلة 2‑ج).
    /// </summary>
    public override async Task ApplyReversalSourceAsync(int partyId, string? partyName, CashReversalSourceDto source)
    {
        SetSelectedParty(partyId, partyName);
        await ApplyOriginalAsync(source);
        ApplyEditorEnabled();

        // تعدد تخصيصات الأصل ⇒ الخطوة التالية الإلزامية هي اختيار الفاتورة (§6.3.1 حدث 2).
        if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled)
            btnPickRevInvoice.Focus();
        else
            btnPickOriginal.Focus();
    }

    // ── صف «الفاتورة (التخصيص)» (R-20 · تصميم §6.3.1) ──────────────────────────

    private static string CapText(decimal cap) => $"سقف العكس: {clsFormat.Money(cap)}";

    private void ClearRevInvoice()
    {
        _revInvoice = null;
        _revInvoiceExhausted = false;
        _revInvoiceOptions.Clear();
        txtRevInvoice.Clear();
        txtRevInvoiceId.Clear();
        lblRevInvoiceCap.Text = DefaultRevInvoiceCap;
        errorProvider.SetError(btnPickRevInvoice, string.Empty);
        ApplyRevInvoiceVisibility();
    }

    /// <summary>
    /// Minor #3 — متاح فتح قائمة الفواتير: أكثر من تخصيص · أو الفاتورة المحفوظة استُنفدت
    /// وبقي خيار متاح واحد على الأقل (مخرج المستخدم بدل البديل الصامت — رسالة Validate تفترضه).
    /// </summary>
    private bool CanPickRevInvoice =>
        _revInvoiceOptions.Count > 1
        || (_revInvoiceExhausted && _revInvoice is null && _revInvoiceOptions.Count >= 1);

    /// <summary>«إخفاء لا تعطيل» (§6.5): الصف يظهر فقط مع أصل مختار له تخصيص قابل للعكس.</summary>
    private void ApplyRevInvoiceVisibility()
    {
        // Minor #13 — تُعرض الفاتورة المحفوظة المستنفدة للعلم حتى لو لم يبقَ خيار متاح.
        bool rowVisible = _original is not null
            && (_revInvoiceOptions.Count > 0 || _revInvoiceExhausted);

        lblRevInvoice.Visible = rowVisible;
        lblRevInvoiceReq.Visible = rowVisible;
        txtRevInvoice.Visible = rowVisible;
        txtRevInvoiceId.Visible = rowVisible;
        btnPickRevInvoice.Visible = rowVisible && CanPickRevInvoice;
        lblRevInvoiceCap.Visible = rowVisible;
    }

    /// <summary>
    /// يعرض الفاتورة المختارة في السطر الملخّص: «فاتورة رقم {#} — {الطرف} · المخصّص: {…:N2} · القابل للعكس: {…:N2}»
    /// (<c>{#}</c> = <c>InvoiceNo</c> — Q-2) + رقمها في <c>txtRevInvoiceId</c>، ويضبط السقف الفعّال
    /// = min(متبقي السند الأصلي، القابل للعكس على الفاتورة) — R-20-3.
    /// </summary>
    private void SetRevInvoice(CashReversalInvoiceDto? invoice, bool applyAmount = true)
    {
        _revInvoice = invoice;
        if (invoice is not null) _revInvoiceExhausted = false;   // اختيار فاتورة متاحة يُبطل حالة «المستنفدة» (Minor #13)

        if (invoice is null)
        {
            txtRevInvoice.Clear();
            txtRevInvoiceId.Clear();
            lblRevInvoiceCap.Text = CapText(Math.Max(0m, _original?.ReversibleRemaining ?? 0m));
            errorProvider.SetError(btnPickRevInvoice, string.Empty);
            ApplyRevInvoiceVisibility();
            RefreshAutoNotes();
            ApplyEditorEnabled();
            return;
        }

        txtRevInvoice.Text =
            $"فاتورة رقم {invoice.InvoiceNo} — {_selectedPartyName}"
            + $" · المخصّص: {clsFormat.Money(invoice.Allocated)}"
            + $" · القابل للعكس: {clsFormat.Money(invoice.Reversible)}";
        txtRevInvoiceId.Text = invoice.InvoiceId.ToString(CultureInfo.InvariantCulture);

        decimal originalCap = Math.Max(0m, _original?.ReversibleRemaining ?? invoice.Reversible);
        decimal cap = Math.Min(originalCap, Math.Max(0m, invoice.Reversible));
        lblRevInvoiceCap.Text = CapText(cap);

        if (applyAmount)
        {
            if (numAmount.Value > cap) numAmount.Value = cap;
            numAmount.Maximum = Math.Max(cap, numAmount.Minimum);
            numAmount.Value = NumericInputHelper.Clamp(numAmount, cap);
            UpdateAmountValue();
            errorProvider.SetError(numAmount, string.Empty);
        }
        else
        {
            // تحميل مستند محفوظ: لا يُغيَّر المبلغ المحمَّل — السقف يستوعبه للعرض (الحارس في Validate).
            decimal safeMax = Math.Max(cap, numAmount.Value);
            if (safeMax >= numAmount.Minimum)
                numAmount.Maximum = safeMax;
        }

        errorProvider.SetError(btnPickRevInvoice, string.Empty);
        ApplyRevInvoiceVisibility();
        RefreshAutoNotes();
        ApplyEditorEnabled();
    }

    /// <summary>
    /// «📄 اختيار الفاتورة» — يظهر عند تعدد تخصيصات السند الأصلي (§6.3.1)، أو عند استنفاد
    /// الفاتورة المحفوظة مع بقاء خيار متاح (Minor #3) — لا يُفتح القائمة بلا خيارات.
    /// </summary>
    private void btnPickRevInvoice_Click(object? sender, EventArgs e)
    {
        if (!_editable) return;

        if (_original is null)
        {
            clsDialogs.Warning("يرجى اختيار المستند الأصلي أولاً.");
            btnPickOriginal.Focus();
            return;
        }

        if (!CanPickRevInvoice) return;

        cmsOriginal.Items.Clear();

        foreach (var invoice in _revInvoiceOptions)
        {
            string text =
                $"{invoice.InvoiceNo} — {clsFormat.DateToShort(invoice.InvoiceDate)}"
                + $" — المخصّص: {clsFormat.Money(invoice.Allocated)}"
                + $" — المُعكَس سابقاً: {clsFormat.Money(invoice.Reversed)}"
                + $" — القابل للعكس: {clsFormat.Money(invoice.Reversible)}";
            var item = new ToolStripMenuItem(text) { Tag = invoice };
            item.Click += cmsRevInvoiceItem_Click;
            cmsOriginal.Items.Add(item);
        }

        if (cmsOriginal.Items.Count > 0)
            cmsOriginal.Show(btnPickRevInvoice, new Point(0, btnPickRevInvoice.Height));
    }

    private void cmsRevInvoiceItem_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem { Tag: CashReversalInvoiceDto invoice }) return;

        SetRevInvoice(invoice);
        ApplyEditorEnabled();

        if (numAmount.Enabled)
        {
            numAmount.Focus();
            numAmount.Select(0, numAmount.Text.Length);
        }
    }

    private async void btnPickOriginal_Click(object? sender, EventArgs e)
    {
        if (!_editable || _isLoadedDocument) return;

        if (_selectedPartyId <= 0)
        {
            clsDialogs.Warning(IsCustomerKind ? "يرجى اختيار العميل أولاً." : "يرجى اختيار المورد أولاً.");
            btnPickParty.Focus();
            return;
        }

        Form? owner = FindForm();
        Cursor? previousCursor = owner?.Cursor;
        if (owner is not null && !owner.IsDisposed) owner.Cursor = Cursors.WaitCursor;
        try
        {
            var result = await CashDocumentsService.GetReversalSourcesAsync(_kind, _selectedPartyId);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل المستندات القابلة للعكس.");
                return;
            }

            if (result.Value.Count == 0)
            {
                clsDialogs.Warning("لا توجد مستندات مُرحَّلة قابلة للعكس لهذا الطرف.");
                return;
            }

            _originalOptions.Clear();
            _originalOptions.AddRange(result.Value);
            ShowOriginalMenu();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل المستندات الأصلية القابلة للعكس ({Kind})", _kind);
            clsDialogs.Error("تعذر فتح قائمة المستندات الأصلية. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (owner is not null && !owner.IsDisposed)
                owner.Cursor = previousCursor ?? Cursors.Default;
        }
    }

    /// <summary>قائمة منسدلة على زر الاختيار — عنصر لكل مستند أصلي: الرقم · التاريخ · المتبقي القابل للعكس.</summary>
    private void ShowOriginalMenu()
    {
        cmsOriginal.Items.Clear();

        foreach (var source in _originalOptions)
        {
            string text =
                $"{source.DocumentNo} — {clsFormat.DateToShort(source.DocumentDate)} — المتبقي: {clsFormat.Money(source.ReversibleRemaining)}";
            var item = new ToolStripMenuItem(text) { Tag = source };
            item.Click += cmsOriginalItem_Click;
            cmsOriginal.Items.Add(item);
        }

        if (cmsOriginal.Items.Count > 0)
            cmsOriginal.Show(btnPickOriginal, new Point(0, btnPickOriginal.Height));
    }

    private async void cmsOriginalItem_Click(object? sender, EventArgs e)
    {
        if (sender is not ToolStripMenuItem { Tag: CashReversalSourceDto source }) return;

        try
        {
            await ApplyOriginalAsync(source);
            ApplyEditorEnabled();

            // تعدد تخصيصات الأصل ⇒ الخطوة التالية الإلزامية هي اختيار الفاتورة (§6.3.1 حدث 2).
            if (btnPickRevInvoice.Visible && btnPickRevInvoice.Enabled)
            {
                btnPickRevInvoice.Focus();
            }
            else if (numAmount.Enabled)
            {
                numAmount.Focus();
                numAmount.Select(0, numAmount.Text.Length);
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تطبيق المستند الأصلي المختار ({Kind})", _kind);
            clsDialogs.Error("تعذر تطبيق المستند الأصلي المختار. يرجى إعادة المحاولة.");
        }
    }

    // ── الطرف المختار ─────────────────────────────────────────────────────────

    /// <summary>
    /// يعرض الطرف المختار في <c>txtSelectedParty</c> ورقمه في <c>txtPartyId</c> (RULE-N264).
    /// تبديل الطرف يفرّغ المستند الأصلي وفاتورته — لا يبقى ربط طرف سابق.
    /// </summary>
    private void SetSelectedParty(int id, string? name)
    {
        if (id > 0)
        {
            if (id != _selectedPartyId)
                ClearOriginal();

            _selectedPartyId = id;
            _selectedPartyName = string.IsNullOrWhiteSpace(name)
                ? $"{(IsCustomerKind ? "عميل" : "مورد")} #{id}"
                : name.Trim();
        }
        else
        {
            _selectedPartyId = 0;
            _selectedPartyName = string.Empty;
            ClearOriginal();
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

    // ── الأحداث ───────────────────────────────────────────────────────────────

    private void btnPickParty_Click(object? sender, EventArgs e)
    {
        if (_isLoadedDocument || !_editable) return;

        try
        {
            if (IsCustomerKind)
            {
                using var dialog = Resolve<frmCustomerSelection>();

                CustomerDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;

                Form? owner = FindForm();
                var dialogResult = owner is not null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
                if (dialogResult != DialogResult.OK || picked is not { } customer)
                    return;

                SetSelectedParty(customer.Id, customer.Name);
            }
            else
            {
                using var dialog = Resolve<frmSupplierSelection>();

                SupplierDto? picked = null;
                dialog.DataBack += (_, value) => picked = value;

                Form? owner = FindForm();
                var dialogResult = owner is not null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
                if (dialogResult != DialogResult.OK || picked is not { } supplier)
                    return;

                SetSelectedParty(supplier.Id, supplier.Name);
            }

            errorProvider.SetError(txtSelectedParty, string.Empty);
            ApplyEditorEnabled();

            // العكس — أول حقل بعد الطرف في ترتيب العرض هو زر اختيار المستند الأصلي (كما الشل).
            btnPickOriginal.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء فتح منتقي الطرف في شاشة السندات النقدية");
            clsDialogs.Error("تعذر فتح قائمة الاختيار. يرجى إعادة المحاولة.");
        }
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
