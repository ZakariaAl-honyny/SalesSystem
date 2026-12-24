using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common;
using SalesSystem.Desktop.GlobalClasses;
using Serilog;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Suppliers.Forms;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;

namespace SalesSystem.Desktop.Screens.Payments.Forms;

/// <summary>
/// حوار سند الصرف للمورد — WinForms كلاسيكي، منطق الشاشة في المعالجات (RULE-N109).
/// البنية (§2.34): بيانات السند (gbPaymentInfo) ← شريط الأسفل بالأوامر، بلا gbFilter ولا pnlSummary.
/// </summary>
public partial class frmSupplierPaymentDialog : Form
{
    private readonly IServiceProvider _serviceProvider;

    private ISupplierPaymentDesktopService PaymentApi => _serviceProvider.GetRequiredService<ISupplierPaymentDesktopService>();
    private IPurchaseInvoiceDesktopService PurchaseApi => _serviceProvider.GetRequiredService<IPurchaseInvoiceDesktopService>();
    private ICashBoxDesktopService CashBoxApi => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private IDocumentSequenceDesktopService DocumentSequenceApi => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();
    // RULE-N169: بيت الرسائل الواحد هو clsDialogs — لا خدمة إشعارات ثانية داخل الشاشة.
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();

    /// <summary>المورد المختار من قائمة الموردين (<see cref="frmSupplierSelection"/>) — مصدر الاسم والرصيد والرقم.</summary>
    private SupplierDto? _selectedSupplier;
    private decimal _currentBalance = 0;

    /// <summary>وضع العرض: النافذة تفتح بلا سند مفتوح — لا يُحمَّل الرقم ولا تُفتح الحقول إلا بزر «🆕 جديد» (أو F2).</summary>
    private bool _documentStarted;

    /// <summary>حارس إعادة الدخول أثناء الحفظ.</summary>
    private bool _isSaving;

    /// <summary>عرض الرصيد عند عدم توفر رصيد حقيقي من العقد (<c>SupplierDto.CurrentBalance</c> ثابت 0).</summary>
    private const string BalanceUnavailable = "—";

    public frmSupplierPaymentDialog(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // RULE-N95 — الستة من KeyboardHelper معاً في المُنشئ.
        // RULE-N191/N193: نطاق معلومات السند بترتيب العرض فلا يبتلع AcceptButton ضغطة Enter داخل الحقول.
        KeyboardHelper.WireEnterAsTab(gbPaymentInfo, _PrimaryActionButton);         // RULE-N40
        KeyboardHelper.WireSelectAllOnFocus(this);                                  // RULE-N41
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));  // RULE-N46
        KeyboardHelper.WireArrowNavigation(this);                                   // RULE-N45
        KeyboardHelper.WireButtonDisabledVisual(btnSave, btnNew, btnCancel);        // RULE-N43
        KeyboardHelper.WireGlobalShortcuts(this,                                    // RULE-N47
            (Keys.F2, _StartNewEntry),
            (Keys.F4, () => { if (btnSave.Enabled) btnSave.PerformClick(); }),
            (Keys.F5, () => _ = _RefreshAsync()),
            (Keys.Escape, () => btnCancel.PerformClick()));
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N97 — التفقيط الحيّ كتلميح على حقل المبلغ.
        LiveTafqeetHelper.Attach(liveTip, (numAmount, "المبلغ المدفوع", LiveTafqeetHelper.ReadMode.Money));

        _SetupToolTips();
    }

    /// <summary>RULE-N147: الزر الأساسي لهذا الحوار — «جديد» في وضع العرض، و«حفظ» بعد بدء السند.</summary>
    private Button? _PrimaryActionButton() => _documentStarted && !_isSaving ? btnSave : btnNew;

    // ── الثيم والتلميحات ────────────────────────────────────────────────────────

    /// <summary>
    /// الثيم الأخضر (RULE-N50…RULE-N53): يبدأ بـ ThemeHelper وينتهي بـ GreenThemeHelper.Apply
    /// **كآخر سطر** — والقيم النهائية للأزرار مطابقة حرفياً لِما في *.Designer.cs (RULE-N134/N140).
    /// لا شريط عنوان (lblMode) ولا شبكة في هذا الحوار: لا ApplyHeader ولا ApplyGrid.
    /// </summary>
    private void ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);
        ThemeHelper.ApplyButtonStyle(btnSave, ThemeHelper.ButtonType.Success);
        ThemeHelper.ApplyButtonStyle(btnNew, ThemeHelper.ButtonType.Primary);
        ThemeHelper.ApplyButtonStyle(btnCancel, ThemeHelper.ButtonType.Neutral);

        // يُعاد ضبط ما فرضه ThemeHelper (AutoSize/خط Segoe UI) إلى قيم المصمّم.
        foreach (var btn in new[] { btnSave, btnNew, btnCancel })
        {
            btn.AutoSize = false;
            btn.UseVisualStyleBackColor = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        }

        btnSave.Size = new Size(140, 40);
        btnNew.Size = new Size(136, 40);
        btnCancel.Size = new Size(136, 40);

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    /// <summary>تلميحات الأزرار والحقول مع اختصاراتها (RULE-N47).</summary>
    private void _SetupToolTips()
    {
        toolTip1.SetToolTip(btnSave, "حفظ سند الصرف (F4)");
        toolTip1.SetToolTip(btnNew, "سند صرف جديد (F2)");
        toolTip1.SetToolTip(btnCancel, "إلغاء وإغلاق السند (Esc)");
        toolTip1.SetToolTip(txtPaymentNo, "رقم سند الصرف — يُحمَّل عند الضغط على «🆕 جديد» (F2) ويبقى قابلاً للتعديل (إلزامي)");
        toolTip1.SetToolTip(txtSelectedSupplier, "المورد الذي يُسدد له (إلزامي)");
        toolTip1.SetToolTip(btnPickSupplier, "المورد الذي يُسدد له (إلزامي) — اختيار من قائمة الموردين بالبحث");
        toolTip1.SetToolTip(cmbInvoice, "ربط السداد بفاتورة شراء غير مسددة (اختياري)");
        toolTip1.SetToolTip(numAmount, "المبلغ المدفوع — يظهر تفقيطه بالحروف تلقائياً (إلزامي)");
        toolTip1.SetToolTip(cmbCashBox, "الصندوق الذي يُخصم منه المبلغ (إلزامي)");
        toolTip1.SetToolTip(dtpDate, "تاريخ سند الصرف");
        toolTip1.SetToolTip(txtNotes, "ملاحظات السند (اختياري)");
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        try
        {
            ApplyUiTheme();   // RULE-N50 — الأخير في مسار التحميل
            await _LoadCashBoxesAsync();

            // وضع العرض (RULE-N149): النافذة تفتح بلا سند — لا يُحمَّل رقم السند هنا،
            // ولا تُفتح الحقول إلا بالضغط على «🆕 جديد» (أو F2) ← _StartNewEntry.
            _documentStarted = false;
            _ClearFields();
            _ApplyStartedState();
            btnNew.Focus();
        }
        catch (Exception ex)
        {
            // RULE-N25/N29 — لا يهرب استثناء من async void، والتفاصيل للتسجيل فقط.
            Log.Error(ex, "تعذر تهيئة حوار سند الصرف");
            clsDialogs.Error("تعذر تهيئة شاشة سند الصرف. يرجى إعادة المحاولة.");
        }
    }

    private async Task _LoadCashBoxesAsync()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            var res = await CashBoxApi.GetAllAsync();
            if (res.IsSuccess)
            {
                // Minor #8: الصناديق النشطة فقط — لا يُختار صندوق معطّل.
                var boxes = res.Value?.Where(b => b.IsActive).ToList() ?? new List<CashBoxDto>();

                // RULE-N169: البيت الواحد للاختيار الافتراضي + مربع «افتراضي» (عرض «الاسم (الرقم) — افتراضي»،
                // اختيار الافتراضي تلقائياً في سند جديد، وقفل القائمة ما دام المربع محدداً).
                await DefaultSelectionHelper.BindCashBoxDefaultToggleAsync(
                    _serviceProvider, chkDefaultCashBox, cmbCashBox, boxes, isNewDocument: !_documentStarted);
            }
            else
            {
                clsDialogs.Error(res.Error ?? "تعذر تحميل قائمة الصناديق.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تحميل قائمة الصناديق في سند صرف");
            clsDialogs.Error("حدث خطأ في تحميل البيانات.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>F5 — تحديث قائمة الصناديق.</summary>
    private async Task _RefreshAsync()
    {
        if (IsDisposed) return;
        await _LoadCashBoxesAsync();
        _ApplyStartedState();   // إعادة تطبيق حالة وضع العرض/الإدخال بعد الربط (Bind يضبط combo.Enabled)
    }

    /// <summary>تفريغ حقول السند وقيمه إلى الحالة الافتراضية (بلا تحميل رقم ولا تغيير حالة).</summary>
    private void _ClearFields()
    {
        _currentBalance = 0m;

        txtPaymentNo.Clear();
        _selectedSupplier = null;
        _UpdateSupplierDisplay();
        cmbInvoice.DataSource = null;
        numAmount.Value = 0m;
        // RULE-N169: سند جديد ⇒ الصندوق الافتراضي مقفول إن وُجد (وإلا أول نشط بلا قفل) — من البيت الواحد.
        DefaultSelectionHelper.ReapplyDefaultState(chkDefaultCashBox);
        dtpDate.Value = DateTime.Today;
        txtNotes.Clear();
        lblBalanceVal.Text = BalanceUnavailable;                                                  // لا رصيد حقيقي من العقد
        lblBalanceVal.ForeColor = GreenThemeHelper.StatusInfo;                                    // RULE-N54: لا لون حرفي
        errorProvider.Clear();
    }

    /// <summary>
    /// زر «🆕 جديد» و F2 — بدء سند صرف جديد: تفريغ النموذج، فتح الحقول،
    /// وتحميل الرقم التالي من <c>DocumentSequences</c> (المسار الوحيد لتحميل الرقم — Peek بلا استهلاك).
    /// </summary>
    private void _StartNewEntry()
    {
        if (_isSaving) return;

        _documentStarted = true;
        _ClearFields();
        _ApplyStartedState();

        _ = DocumentNumberHelper.LoadNextAsync(txtPaymentNo, DocumentSequenceApi, DocumentSequenceKeys.SupplierPayment);
        btnPickSupplier.Focus();
    }

    private void btnNew_Click(object? sender, EventArgs e) => _StartNewEntry();

    /// <summary>
    /// آلة حالة واحدة للأزرار والحقول: في وضع العرض كل شيء معطّل سوى «جديد» و«إلغاء»،
    /// وخلال الحفظ تُعطّل الأزرار الثلاثة والحقول ثم تُستعاد في finally.
    /// </summary>
    private void _ApplyStartedState()
    {
        bool fieldsEnabled = _documentStarted && !_isSaving;

        txtSelectedSupplier.Enabled = fieldsEnabled;
        btnPickSupplier.Enabled = fieldsEnabled;
        cmbInvoice.Enabled = fieldsEnabled;
        numAmount.Enabled = fieldsEnabled;
        // RULE-N169: الحكم الواحد لتفعيل مربع «افتراضي» وقائمة الصندوق (القائمة معطّلة متى كان المربع محدداً).
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultCashBox, cmbCashBox, fieldsEnabled);
        dtpDate.Enabled = fieldsEnabled;
        txtNotes.Enabled = fieldsEnabled;

        // RULE-N169: البيت الواحد لرقم المستند — قابل للتعديل عند بدء سند فقط، وللقراءة في وضع العرض/الحفظ.
        DocumentNumberHelper.SetEditable(txtPaymentNo, fieldsEnabled);

        btnSave.Enabled = fieldsEnabled;
        btnNew.Enabled = !_isSaving;
        btnCancel.Enabled = !_isSaving;

        if (!IsDisposed)
            AcceptButton = fieldsEnabled ? btnSave : btnNew;   // لا Enter يحفظ قبل البدء
    }

    // ── التغيير والتحقق ────────────────────────────────────────────────────────

    /// <summary>
    /// «اختيار مورد» — يفتح منتقي الموردين القائم <see cref="frmSupplierSelection"/> بالبحث.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يحدّث الاسم والرصيد وفواتير المورد.
    /// </summary>
    private async void btnPickSupplier_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmSupplierSelection>();
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedSupplier is not SupplierDto supplier)
                return;

            _selectedSupplier = supplier;
            _UpdateSupplierDisplay();
            errorProvider.SetError(txtSelectedSupplier, string.Empty);

            await OnSupplierChanged();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة الموردين في حوار سند الصرف");
            clsDialogs.Error("تعذر فتح قائمة الموردين. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>يعرض اسم المورد المختار في الحقل المقروء فقط.</summary>
    private void _UpdateSupplierDisplay()
    {
        txtSelectedSupplier.Text = _selectedSupplier?.Name?.Trim() ?? string.Empty;
    }

    private async Task OnSupplierChanged()
    {
        // لا يعمل حدث تغيير المورد قبل بدء السند.
        if (!_documentStarted) return;

        // لا مورد محدد: تُفرَّغ الفواتير والرصيد — كان يبقى ربط فواتير المورد
        // السابق فيُحفظ السند على فاتورة مورد آخر (خطأ مالي).
        if (_selectedSupplier is null)
        {
            _currentBalance = 0m;
            lblBalanceVal.Text = BalanceUnavailable;
            lblBalanceVal.ForeColor = GreenThemeHelper.StatusInfo;   // RULE-N54
            cmbInvoice.DataSource = null;
            return;
        }

        int supplierId = _selectedSupplier.Id;

        // Minor #8: SupplierDto.CurrentBalance ثابت 0 في العقد ⇒ يُعرض «—» بدل رصيد وهمي.
        _currentBalance = _selectedSupplier.CurrentBalance;
        lblBalanceVal.Text = _currentBalance > 0m ? clsFormat.Money(_currentBalance) : BalanceUnavailable;
        lblBalanceVal.ForeColor = _currentBalance > 0 ? GreenThemeHelper.StatusDanger : GreenThemeHelper.StatusInfo;   // RULE-N54

        // تحميل فواتير الشراء غير المسددة للمورد (المرحّلة فقط).
        var invoicesRes = await PurchaseApi.GetAllAsync(status: 2);

        // سباق القوائم: تغيّر المورد أثناء التحميل ⇒ لا يُربط الجواب القديم على المورد الجديد.
        if (_selectedSupplier is null || _selectedSupplier.Id != supplierId)
            return;

        if (invoicesRes.IsSuccess && invoicesRes.Value != null)
        {
            var list = invoicesRes.Value.Where(i => i.SupplierId == supplierId && i.DueAmount > 0).ToList();
            cmbInvoice.DataSource = list;
            cmbInvoice.DisplayMember = "InvoiceNo";
            cmbInvoice.ValueMember = "Id";
            cmbInvoice.SelectedIndex = -1;
        }
        else
        {
            cmbInvoice.DataSource = null;   // لا يبقى ربط فواتير قديم عند فشل التحميل
        }
    }

    private bool _ValidateForm(out int paymentNo)
    {
        bool isValid = true;
        paymentNo = 0;

        if (_selectedSupplier is null)
        {
            errorProvider.SetError(txtSelectedSupplier, "يرجى اختيار المورد.");
            clsInputFeedback.ShowRejectTooltip(txtSelectedSupplier, "يرجى اختيار المورد.", toolTip1);
            isValid = false;
        }
        else
        {
            errorProvider.SetError(txtSelectedSupplier, string.Empty);
        }

        // RULE-N169: البيت الواحد لتحويل نص رقم المستند (DocumentNumberHelper.TryGetNumber) — لا try/parse محلي.
        if (!DocumentNumberHelper.TryGetNumber(txtPaymentNo, out paymentNo, out string numberError))
        {
            errorProvider.SetError(txtPaymentNo, numberError);
            clsInputFeedback.ShowRejectTooltip(txtPaymentNo, numberError, toolTip1);
            isValid = false;
        }
        else
        {
            errorProvider.SetError(txtPaymentNo, string.Empty);
        }

        if (numAmount.Value <= 0)
        {
            errorProvider.SetError(numAmount, "المبلغ يجب أن يكون أكبر من صفر.");
            clsInputFeedback.ShowRejectTooltip(numAmount, "المبلغ يجب أن يكون أكبر من صفر.", toolTip1);
            isValid = false;
        }
        else
        {
            errorProvider.SetError(numAmount, string.Empty);
        }

        if (cmbCashBox.SelectedValue is not int)
        {
            errorProvider.SetError(cmbCashBox, "يرجى اختيار الصندوق.");
            clsInputFeedback.ShowRejectTooltip(cmbCashBox, "يرجى اختيار الصندوق.", toolTip1);
            isValid = false;
        }
        else
        {
            errorProvider.SetError(cmbCashBox, string.Empty);
        }

        if (!isValid)
        {
            clsDialogs.Warning("يرجى تصحيح الأخطاء الموضحة قبل المتابعة.");
        }

        return isValid;
    }

    // ── الحفظ ──────────────────────────────────────────────────────────────────

    private async void btnSave_Click(object? sender, EventArgs e) => await SaveAsync();

    /// <summary>
    /// RULE-N25/RULE-N205: الحارس على حدّ <c>async void</c> — كل شيء داخل try من أول سطر،
    /// مع <c>Cursor.WaitCursor</c> واستعادته وحالة الزر في finally.
    /// </summary>
    private async Task SaveAsync()
    {
        if (!_documentStarted || _isSaving) return;

        try
        {
            if (!_ValidateForm(out int paymentNo)) return;

            int supplierId = _selectedSupplier!.Id;
            int cashBoxId = (int)cmbCashBox.SelectedValue;
            decimal amount = numAmount.Value;

            // Minor #8: Confirm فقط عند وجود رصيد حقيقي موجب — SupplierDto.CurrentBalance ثابت 0 في العقد.
            if (_currentBalance > 0m && amount > _currentBalance)
            {
                if (!clsDialogs.Confirm("المبلغ المدفوع أكبر من الرصيد. هل تريد المتابعة؟"))
                    return;
            }

            Cursor = Cursors.WaitCursor;
            _isSaving = true;
            _ApplyStartedState();

            int? invoiceId = cmbInvoice.SelectedValue as int?;
            var request = new CreateSupplierPaymentRequest(
                supplierId, amount, SalesSystem.DTO.Enums.PaymentMethod.Cash, dtpDate.Value, invoiceId,
                cashBoxId, txtNotes.Text, paymentNo);

            var res = await PaymentApi.CreateAsync(request);
            if (res.IsSuccess)
            {
                // R-1: الباك-إند يُرحّل السند فور الإنشاء (payment.Post) — الرسالة تعكس ذلك.
                clsDialogs.Success("تم حفظ وترحيل سند الصرف بنجاح");
                if (res.Value is not null)
                    EventBus.Publish(new SupplierPaymentChangedMessage(res.Value.Id));
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                clsDialogs.Error(res.Error ?? "تعذر حفظ سند الصرف.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في حفظ سند الصرف");
            clsDialogs.Error("حدث خطأ أثناء الحفظ. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            _isSaving = false;
            if (!IsDisposed)
            {
                _ApplyStartedState();
                Cursor = Cursors.Default;
            }
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e) => Close();
}
