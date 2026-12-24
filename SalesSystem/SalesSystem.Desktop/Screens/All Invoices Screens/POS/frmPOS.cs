using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Messaging.Messages;
using SalesSystem.Desktop.Screens.Customers.Forms;
using SalesSystem.Desktop.Services.Interfaces;

using DtoDiscountType = SalesSystem.DTO.Enums.DiscountType;
using DtoPaymentType = SalesSystem.DTO.Enums.PaymentType;
using InvoiceStatus = SalesSystem.Common.Enums.InvoiceStatus;

namespace SalesSystem.Desktop.Screens.POS.Forms;

/// <summary>
/// نقطة بيع تجزئة (§2.25 / RULE-N80…N85): اختيار سريع للأصناف + باركود ← سلة قابلة للتحرير
/// ← مجاميع وتفقيط ← دفع ← إنشاء وترحيل <c>SalesInvoice</c> ذرّياً.
/// الكتل مرتّبة ومجمّعة حسب §2.34: العنوان ← «أوامر البيع» ← «العميل والدفع» ← «سلة الأصناف»
/// ← «الإجماليات» ← الشريط السفلي (RULE-N135…N137) — بلا <c>gbFilter</c>/<c>pnlSummary</c>
/// لأن الشاشة بيع سريع (RULE-N81).
/// لا تصل الشاشة إلى قاعدة البيانات ولا إلى BLL مباشرةً؛ كل شيء عبر <c>I*DesktopService</c>
/// (Mock في وضع التجربة و Direct في الوضع الحقيقي) — RULE-N82.
/// </summary>
public partial class frmPOS : Form
{
    // ═════════════════════════════════════════════════════════════════
    //  الحالة
    // ═════════════════════════════════════════════════════════════════

    private readonly IServiceProvider _serviceProvider;

    /// <summary>سلة البيع — حالة عرض فقط (وليست بيانات تجريبية).</summary>
    private readonly BindingList<CartLine> _cart = new();

    /// <summary>أصناف الكتالوج المحمّلة من الخدمة.</summary>
    private readonly List<ProductDto> _allProducts = new();

    /// <summary>كاش وحدات البيع لكل صنف (تُجلب مرة واحدة لكل صنف).</summary>
    private readonly Dictionary<int, List<ProductUnitDto>> _unitsCache = new();

    private CartLine? _editingLine;      // السطر المحمّل في محرر pnlLine
    private bool _inlineGridEditingEnabled = true;   // السماح بالتحرير المباشر داخل dgvCart (مثل شاشة المبيعات)
    private CartLine? _gridEditLine;     // السطر الجاري تحرير خليته (snapshot)
    private decimal _gridEditQuantity;
    private decimal _gridEditUnitPrice;
    private decimal _gridEditDiscount;
    private string? _lastAddedInfo;      // آخر صنف أُضيف (يظهر في lblInvoiceInfo)
    private bool _autoPaid = true;       // هل المدفوع مُزامَن تلقائياً مع الصافي (بيع نقدي)؟
    private bool _isBusy;                // حارس ضد الحفظ المزدوج
    private int _updateDepth;            // حارس إعادة الدخول (re-entrancy)
    private int? _pendingInvoiceId;      // فاتورة أُنشئت ولم تُرحَّل بعد
    private int? _pendingInvoiceNo;      // رقم فاتورة البيع الحقيقي للمسودة المعلّقة
    private bool _draftChangedSinceSave; // تغيّرت بيانات الفاتورة بعد حفظ المسودة ⇒ لا تُرحَّل بلا تأكيد
    private int? _nextInvoiceNo;         // الرقم التالي للفاتورة من تسلسل SalesInvoice (Peek بلا استهلاك)
    private DtoPaymentType _lastPaymentType = DtoPaymentType.Cash;   // آخر نوع دفع مُثبَّت (للرجوع عند إلغاء منتقي العميل)
    private bool _suppressPaymentEvents; // كتم أحداث الراديو المدفوع أثناء التبديل البرمجي/التراجع
    private bool _autoConvertedCreditToMixed; // «مختلط» نتج تلقائياً من «آجل» بعد إدخال دفعة جزئية
    private bool _isReady;               // اكتمل تحميل البيانات — لا يُفتح منتقي العميل قبلها
    private int _selectedCustomerId;     // العميل المختار (0 = «عميل نقدي» افتراضياً)
    private string _selectedCustomerName = string.Empty;
    private bool IsUpdating => _updateDepth > 0;

    public frmPOS(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        ApplyUiTheme();

        // RULE-N95 — الستة من KeyboardHelper (تنقل + تحديد + تظليل + أسهم + أزرار + اختصارات)
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));   // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                     // RULE-N45
        KeyboardHelper.WireButtonDisabledVisual(btnNew, btnSave, btnRemoveLine, btnApplyLine, btnToggleGridEdit, btnPickCustomer); // RULE-N43
        KeyboardHelper.WireGlobalShortcuts(this,                                      // RULE-N47
            (Keys.F2, () => btnNew.PerformClick()),
            (Keys.F4, () => btnSave.PerformClick()),
            (Keys.F5, () => btnRefreshCatalog.PerformClick()),
            (Keys.Escape, () => btnClose.PerformClick()),
            (Keys.Delete, DeleteSelectedLineIfAllowed));

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً: أيقونة ✗ + رسالة عربية + ومضة رفض تعود إلى لون المصمّم.
        // ترتيب الاستدعاء إلزامي: بعد WireFocusHighlight (ترتيب اشتراك Leave يحسم مَن يرسم الخلفية أخيراً).
        // الشاشة تُعلن القواعد فقط — لا أيقونة ولا لون ولا استعادة خلفية هنا (RULE-N181).
        // حقل العرض المقروء txtSelectedCustomer فارغ افتراضياً («— اختر عميلاً —») فيُعدّ فارغاً،
        // ولذلك قاعدة العميل مشروطة بالبيع الآجل أو المختلط.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cbWarehouse, "اختر المخزن أولاً."),
            new RequiredField(cbCashBox, "اختر الصندوق النقدي أولاً."),
            new RequiredField(txtSelectedCustomer, "البيع الآجل أو المختلط يتطلب اختيار عميل.", () => rbtnCredit.Checked || rbtnMixed.Checked));

        // RULE-N147 — Enter = الزر الأساسي للشاشة («حفظ وترحيل»)، ولا يعمل داخل حقل أو شبكة
        // (Enter في الباركود = بحث فوري RULE-N42، وفي السلة = تنقّل بين السطور RULE-N80/N85).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // ⚠️ إلزامي: WireEvents أولاً — اشتراك txtBarcode.KeyDown يجب أن يسبق سلسلة التنقل،
        // فيُعلن الباركود Enter «مُعالَجاً» فتنصرف سلسلة WireEnterAsTab (RULE-N42 / RULE-N193).
        WireEvents();

        // RULE-N191/N193 — Enter داخل حقل يمشي بترتيب العرض (صفاً صفاً من اليمين لليسار) ثم يُركِّز زر
        // الوضع بلا تنفيذ. النطاق = الشاشة كلها لأن حقول نقطة البيع موزّعة على pnlTop (الباركود/البحث/التصنيف)
        // وpnlPayment وpnlLine (محرر السطر) وpnlTotals — ولا توجد لوحة محرّر واحدة.
        KeyboardHelper.WireEnterAsTab(this, _PrimaryActionButton);

        SyncAcceptButton();                       // RULE-N153 — حالة AcceptButton تُزامَن مع التركيز
        SetupGrid();
        ApplyGridEditState();                     // حالة السماح بالتحرير داخل الشبكة عند بداية التشغيل
    }

    /// <summary>
    /// الزر الأساسي لـ <c>Enter</c> (RULE-N147): «حفظ وترحيل» — ويعود <c>null</c> في الحالات التالية
    /// فيبقى <c>Enter</c> للعنصر نفسه ولا يُرحَّل بيع صامت:
    /// <list type="bullet">
    /// <item>الشبكة <see cref="dgvCart"/> بالتركيز أو خليتها في وضع التحرير — الشبكة تملك <c>Enter</c> (RULE-N153).</item>
    /// <item>حقل الباركود بالتركيز — <c>Enter</c> هناك بحث فوري (RULE-N42).</item>
    /// <item>السلة فارغة — لا شيء ليُرحَّل.</item>
    /// <item>حفظ جارٍ (<c>_isBusy</c>) — لا ترحيل مزدوج.</item>
    /// </list>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (_isBusy) return null;                                                  // حفظ جارٍ — لا ترحيل مزدوج

        // RULE-N153 — لا زر أساسي والشبكة مالكة للتركيز أو للخلية قيد التحرير
        if (dgvCart.ContainsFocus || dgvCart.IsCurrentCellInEditMode) return null;

        // RULE-N42 — حقل السكانر يملك Enter (بحث فوري) فلا يُسلَّم إلى زر الترحيل
        if (txtBarcode.ContainsFocus) return null;

        // لا شيء ليُرحَّل: سلة فارغة ⇒ لا زر أساسي
        if (_cart.Count == 0) return null;

        return btnSave;
    }

    /// <summary>
    /// RULE-N153 — يُفرَّغ <see cref="Form.AcceptButton"/> فور دخول التركيز إلى شبكة السلة أو حقل
    /// الباركود ويُعاد عند خروجه، فلا يُرحَّل مستند من داخل شبكة السطور أبداً. القرار يبقى في
    /// <see cref="_PrimaryActionButton"/> وحده (مكان واحد).
    /// </summary>
    private void SyncAcceptButton() => AcceptButton = _PrimaryActionButton();

    // ═════════════════════════════════════════════════════════════════
    //  الخدمات — كلها عبر الواجهات فقط (RULE-N03/N04/N05)
    // ═════════════════════════════════════════════════════════════════

    private IProductDesktopService ProductApi => _serviceProvider.GetRequiredService<IProductDesktopService>();
    private ISalesInvoiceDesktopService SalesApi => _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>();
    private IWarehouseDesktopService WarehouseApi => _serviceProvider.GetRequiredService<IWarehouseDesktopService>();
    private ICashBoxDesktopService CashBoxApi => _serviceProvider.GetRequiredService<ICashBoxDesktopService>();
    private IEventBus EventBus => _serviceProvider.GetRequiredService<IEventBus>();
    private IDocumentSequenceDesktopService DocumentSequenceApi => _serviceProvider.GetRequiredService<IDocumentSequenceDesktopService>();

    /// <summary>
    /// ينشر تحديث «تغيّرت فاتورة بيع» بعد نجاح الترحيل. الفشل في النشر (خطأ في مستمع لوحة التحكم)
    /// لا يجوز أن يُحوِّل بيعاً مُرحَّلاً إلى رسالة خطأ — وإلا أعاد المستخدم المحاولة فتُنشأ فاتورة
    /// ثانية. لذلك يُسجَّل التحذير ويبقى البيع ناجحاً (RULE-N167 — لا فشل مضلِّل).
    /// </summary>
    private void PublishInvoiceChanged(int invoiceId)
    {
        try
        {
            EventBus.Publish(new SaleInvoiceChangedMessage(invoiceId));
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر نشر تحديث فاتورة البيع رقم {InvoiceId}", invoiceId);
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  المظهر (RULE-N50…N54)
    // ═════════════════════════════════════════════════════════════════

    private void ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);

        ThemeHelper.ApplyButtonStyle(btnSave, ThemeHelper.ButtonType.Success);
        ThemeHelper.ApplyButtonStyle(btnNew, ThemeHelper.ButtonType.Primary);
        ThemeHelper.ApplyButtonStyle(btnClose, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnApplyLine, ThemeHelper.ButtonType.Primary);
        ThemeHelper.ApplyButtonStyle(btnRemoveLine, ThemeHelper.ButtonType.Danger);
        ThemeHelper.ApplyButtonStyle(btnRefreshCatalog, ThemeHelper.ButtonType.Secondary);

        // أزرار نقطة البيع أكبر من القياسي — تُضبط بعد ApplyButtonStyle (يفرض AutoSize/ارتفاع 35)
        foreach (var button in new[] { btnSave, btnNew, btnClose, btnApplyLine, btnRemoveLine, btnRefreshCatalog, btnToggleGridEdit })
        {
            button.AutoSize = false;
            button.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        }

        btnSave.Size = new Size(202, 46);
        btnNew.Size = new Size(148, 46);
        btnClose.Size = new Size(126, 46);
        btnApplyLine.Size = new Size(100, 40);
        btnRemoveLine.Size = new Size(128, 40);
        btnRefreshCatalog.Size = new Size(142, 40);
        btnToggleGridEdit.Size = new Size(190, 40);
        btnSave.Font = new Font("Tahoma", 12F, FontStyle.Bold);

        // RULE-N47 — كل زر يحمل اختصاره في ToolTip
        toolTip.SetToolTip(btnNew, "جديد — تفريغ السلة وبدء فاتورة جديدة [F2]");
        toolTip.SetToolTip(btnSave, "حفظ وترحيل الفاتورة [F4]");
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة [Esc]");
        toolTip.SetToolTip(btnRemoveLine, "حذف السطر المحدد [Delete]");
        toolTip.SetToolTip(btnApplyLine, "تطبيق الكمية/السعر/الخصم على السطر المحدد");
        toolTip.SetToolTip(btnRefreshCatalog, "إعادة تحميل قائمة الأصناف [F5]");
        toolTip.SetToolTip(btnToggleGridEdit, "إيقاف/السماح بتحرير خلايا السلة (الكمية · السعر · الخصم)");
        toolTip.SetToolTip(txtBarcode, "امسح الباركود ثم اضغط Enter لإضافة الصنف");
        toolTip.SetToolTip(numQty, "كمية السطر المحدد (3 خانات عشرية)");
        toolTip.SetToolTip(cbUnitPrice, "سعر الوحدة — الأعلى سعر التجزئة والأصغر سعر الجملة (اختر أو اكتب)");
        toolTip.SetToolTip(numLineDiscount, "خصم السطر المحدد (مبلغ)");
        // تلميح كل نوع دفع من البيت الواحد PaymentEntryHelper (RULE-N169…N172)
        toolTip.SetToolTip(rbtnCash, PaymentEntryHelper.HintText(DtoPaymentType.Cash));
        toolTip.SetToolTip(rbtnCredit, PaymentEntryHelper.HintText(DtoPaymentType.Credit));
        toolTip.SetToolTip(rbtnMixed, PaymentEntryHelper.HintText(DtoPaymentType.Mixed));

        // الألوان من الـ Helper فقط، وقيمها مطابقة حرفياً لما أُعلن في المصمّم
        // (RULE-N54 / RULE-N134 / RULE-N140…N144): المصمّم = وقت التشغيل.
        lblInvoiceInfo.BackColor = GreenThemeHelper.HeaderBackground;
        lblInvoiceInfo.ForeColor = GreenThemeHelper.HeaderForeground;
        lblSelectedProduct.ForeColor = GreenThemeHelper.TextStrong;
        lblNetTotal.ForeColor = GreenThemeHelper.TextStrong;
        lblTafqit.ForeColor = GreenThemeHelper.TextStrong;
        lblRemaining.ForeColor = GreenThemeHelper.TextStrong;

        // RULE-N50 — الترتيب الأخير إلزامي: العنوان ← الشبكة ← الشاشة كاملة
        GreenThemeHelper.ApplyHeader(lblMode);                                     // RULE-N53
        GreenThemeHelper.ApplyGrid(dgvCart);                                       // RULE-N51/N52 — لا يمسّ ReadOnly/SelectionMode/AllowUserToAddRows (RULE-N83)
        GreenThemeHelper.Apply(this);                                              // RULE-N50 — الأخير دائماً
    }

    // ═════════════════════════════════════════════════════════════════
    //  التوصيل والتهيئة
    // ═════════════════════════════════════════════════════════════════

    private void SetupGrid()
    {
        dgvCart.AutoGenerateColumns = false;
        dgvCart.DataSource = _cart;

        // دلالات التنسيق من البيت الواحد (RULE-N169): منازل المبالغ/الكميات حيّة من clsFormat
        // بدل نص تنسيق مكتوب — ولا يُلمس ReadOnly/SelectionMode/AllowUserToAddRows (RULE-N52).
        GridFormatHelper.ApplyColumns(dgvCart, GridFormatKind.Quantity, nameof(colQuantity));
        GridFormatHelper.ApplyColumns(dgvCart, GridFormatKind.Money,
            nameof(colUnitPrice), nameof(colDiscount), nameof(colTotal));
    }

    private void WireEvents()
    {
        txtBarcode.KeyDown += txtBarcode_KeyDown;
        txtBarcode.Enter += (s, e) => SyncAcceptButton();          // RULE-N153
        txtBarcode.Leave += (s, e) => SyncAcceptButton();

        txtProductSearch.TextChanged += txtProductSearch_TextChanged;
        cbCategory.SelectedIndexChanged += cbCategory_SelectedIndexChanged;
        btnRefreshCatalog.Click += btnRefreshCatalog_Click;

        // سعر الوحدة (كومبو قابل للكتابة): أسهم Up/Down تبدّل الاختيار دورة بلا فتح القائمة
        cbUnitPrice.KeyDown += cbUnitPrice_KeyDown;

        dgvCart.SelectionChanged += dgvCart_SelectionChanged;
        dgvCart.CellBeginEdit += dgvCart_CellBeginEdit;            // RULE-N153 + حراسة التحرير المباشر (snapshot)
        dgvCart.CellEndEdit += dgvCart_CellEndEdit;
        dgvCart.CellValueChanged += dgvCart_CellValueChanged;
        dgvCart.DataError += dgvCart_DataError;
        dgvCart.Enter += (s, e) => SyncAcceptButton();
        dgvCart.Leave += (s, e) => SyncAcceptButton();

        btnApplyLine.Click += btnApplyLine_Click;
        btnRemoveLine.Click += btnRemoveLine_Click;
        btnToggleGridEdit.Click += btnToggleGridEdit_Click;
        btnNew.Click += btnNew_Click;
        btnSave.Click += btnSave_Click;
        btnClose.Click += btnClose_Click;

        numInvoiceDiscount.ValueChanged += InvoiceDiscount_ValueChanged;
        numPaid.ValueChanged += Paid_ValueChanged;
        rbtnCash.CheckedChanged += PaymentType_CheckedChanged;
        rbtnCredit.CheckedChanged += PaymentType_CheckedChanged;
        rbtnMixed.CheckedChanged += PaymentType_CheckedChanged;
        cbWarehouse.SelectedIndexChanged += Lookup_SelectedIndexChanged;
        cbCashBox.SelectedIndexChanged += Lookup_SelectedIndexChanged;

        // §2.20 بند 3 / RULE-N97 — تفقيط حيّ على الحقول الرقمية
        LiveTafqeetHelper.Attach(
            toolTip,
            (numQty, "الكمية", LiveTafqeetHelper.ReadMode.Quantity),
            (cbUnitPrice, "سعر الوحدة", LiveTafqeetHelper.ReadMode.Money),
            (numLineDiscount, "خصم السطر", LiveTafqeetHelper.ReadMode.Money),
            (numInvoiceDiscount, "خصم الفاتورة", LiveTafqeetHelper.ReadMode.Money),
            (numPaid, "المدفوع", LiveTafqeetHelper.ReadMode.Money));
    }

    protected override async void OnLoad(EventArgs e)
    {
        try
        {
            base.OnLoad(e);
            Cursor = Cursors.WaitCursor;

            await LoadCatalogAsync();
            await LoadLookupsAsync();
            await LoadNextInvoiceNumberAsync();       // رقم الفاتورة التالي للقراءة فقط (Peek بلا استهلاك)
            _isReady = true;

            UpdateInvoiceInfoLabel();
            RecalculateTotals();
            UpdateButtonState();

            ActiveControl = txtBarcode;
            txtBarcode.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحميل شاشة نقطة البيع");
            clsDialogs.Error("حدث خطأ أثناء تحميل شاشة نقطة البيع. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  تحميل البيانات (Mock/Real بنفس المسار — RULE-N82)
    // ═════════════════════════════════════════════════════════════════

    private async Task LoadCatalogAsync()
    {
        var result = await ProductApi.GetAllAsync();
        if (!result.IsSuccess || result.Value is null)
        {
            clsDialogs.Error(result.Error ?? "تعذر تحميل قائمة الأصناف.");
            return;
        }

        _allProducts.Clear();
        _allProducts.AddRange(result.Value.Where(p => p.IsActive));
        _unitsCache.Clear();

        BuildCategoryFilter();
        RenderProductCards();
    }

    /// <summary>يعيد بناء قائمة التصنيفات من الأصناف المحمّلة (تُربط بـ CategoryId — RULE-N60).</summary>
    private void BuildCategoryFilter()
    {
        var categories = new List<CategoryFilter> { new(0, "كل التصنيفات") };

        categories.AddRange(_allProducts
            .Where(p => p.CategoryId > 0)
            .GroupBy(p => p.CategoryId)
            .Select(g => new CategoryFilter(g.Key, g.First().CategoryName ?? $"تصنيف {g.Key}"))
            .OrderBy(c => c.Name));

        BeginUpdate();
        try
        {
            cbCategory.DisplayMember = nameof(CategoryFilter.Name);
            cbCategory.ValueMember = nameof(CategoryFilter.Id);
            cbCategory.DataSource = categories;
            cbCategory.SelectedIndex = 0;
        }
        finally
        {
            EndUpdate();
        }
    }

    private async Task LoadLookupsAsync()
    {
        // ── المخازن ──
        var warehousesResult = await WarehouseApi.GetAllAsync();
        if (warehousesResult.IsSuccess && warehousesResult.Value is not null)
        {
            var warehouses = warehousesResult.Value.Where(w => w.IsActive).ToList();
            BeginUpdate();
            try
            {
                cbWarehouse.DisplayMember = nameof(WarehouseDto.Name);
                cbWarehouse.ValueMember = nameof(WarehouseDto.Id);
                cbWarehouse.DataSource = warehouses;
                if (warehouses.Count > 0) cbWarehouse.SelectedIndex = 0;
            }
            finally
            {
                EndUpdate();
            }
        }

        // ── الصناديق النقدية ──
        var cashBoxesResult = await CashBoxApi.GetAllAsync();
        if (cashBoxesResult.IsSuccess && cashBoxesResult.Value is not null)
        {
            var cashBoxes = cashBoxesResult.Value.Where(c => c.IsActive).ToList();
            BeginUpdate();
            try
            {
                cbCashBox.DisplayMember = nameof(CashBoxDto.Name);
                cbCashBox.ValueMember = nameof(CashBoxDto.Id);
                cbCashBox.DataSource = cashBoxes;
                if (cashBoxes.Count > 0) cbCashBox.SelectedIndex = 0;
            }
            finally
            {
                EndUpdate();
            }
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  كروت الأصناف (الاختيار السريع — RULE-N81)
    // ═════════════════════════════════════════════════════════════════

    private void RenderProductCards()
    {
        if (IsUpdating) return;

        flpProducts.SuspendLayout();
        try
        {
            flpProducts.Controls.Clear();

            var search = txtProductSearch.Text.Trim();
            int? categoryId = cbCategory.SelectedValue is int id && id > 0 ? id : null;

            // بحث الكتالوج نصيّ فقط: اسم الصنف أو اسم التصنيف (وهما المعرّفان النصيان الوحيدان في ProductDto).
            // الباركود لم يعد على مستوى الصنف — صار على مستوى الوحدة (ProductUnits.Barcode، قرار المالك
            // 2026-11-20)، وProductDto.Barcode هو باركود الوحدة الأساسية المشتقّ، فقراءته هنا تجعل باركود
            // الكرتون لا يطابق شيئاً وتوهم بأن البحث يشمل الباركود. مسار الباركود المُصمَّم هو حقل السكانر
            // txtBarcode وحده (RULE-N42 / RULE-N80).
            var matches = _allProducts.Where(p =>
                (categoryId is null || p.CategoryId == categoryId.Value) &&
                (search.Length == 0
                 || p.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                 || (p.CategoryName ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)));

            foreach (var product in matches)
                flpProducts.Controls.Add(CreateProductCard(product));

            if (flpProducts.Controls.Count == 0)
            {
                flpProducts.Controls.Add(new Label
                {
                    Text = "لا توجد أصناف مطابقة للبحث.",
                    AutoSize = false,
                    Size = new Size(340, 40),
                    Margin = new Padding(4),
                    Font = new Font("Tahoma", 10F, FontStyle.Bold),
                    ForeColor = GreenThemeHelper.TextStrong,
                    TextAlign = ContentAlignment.MiddleCenter
                });
            }
        }
        finally
        {
            flpProducts.ResumeLayout(true);
        }
    }

    private Panel CreateProductCard(ProductDto product)
    {
        var card = new Panel
        {
            Width = 344,
            Height = 68,
            Margin = new Padding(4),
            Padding = new Padding(4),
            BackColor = GreenThemeHelper.GroupBackground,
            Cursor = Cursors.Hand,
            Tag = product
        };

        var lblName = new Label
        {
            Text = product.Name,
            Font = new Font("Tahoma", 10F, FontStyle.Bold),
            ForeColor = GreenThemeHelper.TextStrong,
            Location = new Point(108, 4),
            Size = new Size(226, 24),
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Cursor = Cursors.Hand,
            Tag = product
        };

        var lblCode = new Label
        {
            Text = string.IsNullOrWhiteSpace(product.Barcode) ? "بلا باركود" : product.Barcode,
            Font = new Font("Tahoma", 8F),
            ForeColor = ThemeHelper.TextSecondary,
            Location = new Point(108, 27),
            Size = new Size(226, 17),
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Cursor = Cursors.Hand,
            Tag = product
        };

        var lblStock = new Label
        {
            Text = $"المتاح: {clsFormat.Quantity(product.CurrentStock)}",
            Font = new Font("Tahoma", 9F, FontStyle.Bold),
            ForeColor = GreenThemeHelper.TextStrong,
            Location = new Point(108, 45),
            Size = new Size(226, 18),
            TextAlign = ContentAlignment.MiddleRight,
            AutoEllipsis = true,
            Cursor = Cursors.Hand,
            Tag = product
        };

        var lblAdd = new Label
        {
            Text = "إضافة",
            Font = new Font("Tahoma", 9F, FontStyle.Bold),
            BackColor = GreenThemeHelper.HeaderBackground,
            ForeColor = GreenThemeHelper.HeaderForeground,
            Location = new Point(8, 14),
            Size = new Size(92, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            Tag = product
        };

        card.Controls.AddRange(new Control[] { lblName, lblCode, lblStock, lblAdd });

        card.Click += ProductCard_Click;
        foreach (Control child in card.Controls)
            child.Click += ProductCard_Click;

        return card;
    }

    private async void ProductCard_Click(object? sender, EventArgs e)
    {
        if ((sender as Control)?.Tag is not ProductDto product) return;
        if (_isBusy) return;                      // حفظ جارٍ — لا تُعدَّل السلة المُرسَلة للخدمة

        try
        {
            Cursor = Cursors.WaitCursor;
            await AddProductToCartAsync(product, null);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر إضافة الصنف من الكتالوج");
            clsDialogs.Error("تعذر إضافة الصنف. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
            txtBarcode.Focus();
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  الباركود (RULE-N42 / RULE-N80)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// Enter في حقل الباركود يُلتقط هنا كشبكة أمان ثانية قبل وصوله إلى سلسلة التنقل، فيبقى التركيز
    /// في حقل السكانر (RULE-N42). المسار الأساسي هو <see cref="txtBarcode_KeyDown"/> نفسه (مُشترك
    /// قبل <c>WireEnterAsTab</c> في المُنشئ)، والمساران لا يعملان معاً أبداً لأن كل مسار يُعيد <c>true</c>.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter && txtBarcode.Focused)
        {
            txtBarcode_KeyDown(txtBarcode, new KeyEventArgs(Keys.Enter));
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// RULE-N147 + RULE-N80: <c>AcceptButton</c> في WinForms يسبق <c>KeyDown</c> ويلتقط <c>Enter</c>،
    /// فنمنعه داخل حقل الباركود وشبكة السلة وبقية حقول الإدخال كي يبقى <c>Enter</c> هناك للعنصر نفسه
    /// (بحث باركود · تنقّل بين السطور · الحقل التالي — `RULE-N40`) ولا يُرحَّل بيع من داخل حقل.
    /// حكم «هل المؤكد داخل حقل إدخال» من البيت الواحد <see cref="KeyboardHelper.IsTextInputFocused"/> (RULE-N172).
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData == Keys.Enter && (KeyboardHelper.IsTextInputFocused(this) || dgvCart.ContainsFocus))
            return false;   // غير مُعالج ⇒ يمرّ إلى KeyDown فيُطبَّق سلوك العنصر الحالي

        return base.ProcessDialogKey(keyData);
    }

    /// <summary>
    /// Enter في الباركود = بحث فوري (RULE-N42). يُعلن <c>e.Handled</c> في أول سطر حتى تنصرف سلسلة
    /// <see cref="KeyboardHelper.WireEnterAsTab(Control, Func{Button})"/> فلا ينتقل التركيز ولا يُنقَر
    /// زر الترحيل (<c>AcceptButton</c> يبتلع Enter قبل KeyDown — RULE-N193)؛ ولذلك اشتراك هذا المعالج
    /// يسبق اشتراك السلسلة في المُنشئ، و<see cref="ProcessCmdKey"/> يبقى شبكة أمان للطريق الآخر.
    /// </summary>
    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        // حفظ جارٍ: لا تُضاف بنود إلى سلة أُرسلت بالفعل — يبقى الباركود في الحقل ليُعاد بعد الحفظ
        if (_isBusy) return;

        var code = txtBarcode.Text.Trim();
        if (code.Length == 0) return;

        try
        {
            Cursor = Cursors.WaitCursor;

            // بحث فوري على مستوى **الوحدة**: المنتج لا يملك باركود بعد قرار المالك (2026-11-20)، والمصدر
            // الوحيد هو ProductUnits.Barcode الذي يحلّه ResolveBarcodeAsync إلى (الصنف + الوحدة + معاملها).
            // استخدام GetByBarcodeAsync كان يعتمد على باركود الصنف المشتقّ من الوحدة الأساسية فلا يجد الكرتون.
            var result = await ProductApi.ResolveBarcodeAsync(code);
            txtBarcode.Clear();

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Warning(result.Error ?? "لا يوجد صنف بهذا الباركود.");
                return;
            }

            var productResult = await ProductApi.GetByIdAsync(result.Value.ProductId);
            if (!productResult.IsSuccess || productResult.Value is null)
            {
                clsDialogs.Warning(productResult.Error ?? "لا يوجد صنف بهذا الباركود.");
                return;
            }

            await AddProductToCartAsync(productResult.Value, code, result.Value.ProductUnitId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر البحث بالباركود");
            clsDialogs.Error("تعذر البحث بالباركود. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
            txtBarcode.Focus();                                      // التركيز يبقى في السكانر
        }
    }

    /// <summary>
    /// يضيف الصنف إلى السلة بوحدته الصحيحة: وحدة الباركود الممسوح، ثم الوحدة الأساسية، ثم الأولى.
    /// إن كان الصنف بالوحدة نفسها موجوداً ⇒ تُزاد الكمية بمقدار 1 بدل إضافة سطر مكرر.
    /// <paramref name="scannedBarcode"/> هو الكود الممسوح فعلاً (باركود وحدة من <c>ProductUnits.Barcode</c>)
    /// ويُحفظ بباركود السطر نفسه؛ ولا يُستبدل أبداً بباركود الصنف المشتقّ من الوحدة الأساسية.
    /// </summary>
    private async Task AddProductToCartAsync(ProductDto product, string? scannedBarcode, int? resolvedProductUnitId = null)
    {
        var (units, unitsError) = await GetUnitsAsync(product.Id);
        if (unitsError is not null)
        {
            // فشل الخدمة يُعلَن بصدق — ولا يُقدَّم للمستخدم على أنه «لا توجد وحدة» (RULE-N167)
            clsDialogs.Warning(unitsError);
            return;
        }

        if (units.Count == 0)
        {
            clsDialogs.Warning($"لا توجد وحدة بيع معرّفة للصنف «{product.Name}».");
            return;
        }

        var unit = (resolvedProductUnitId is int unitId ? units.FirstOrDefault(u => u.Id == unitId) : null)
                   ?? units.FirstOrDefault(u => !string.IsNullOrWhiteSpace(scannedBarcode)
                                                && string.Equals(u.Barcode, scannedBarcode, StringComparison.OrdinalIgnoreCase))
                   ?? units.FirstOrDefault(u => u.IsBaseUnit)
                   ?? units[0];

        CartLine line;

        var existing = _cart.FirstOrDefault(l => l.ProductId == product.Id && l.ProductUnitId == unit.Id);
        if (existing is not null)
        {
            existing.Quantity += 1m;
            line = existing;
        }
        else
        {
            line = new CartLine
            {
                ProductId = product.Id,
                ProductUnitId = unit.Id,
                Name = product.Name,
                UnitName = unit.UnitName ?? string.Empty,
                // باركود السطر هو باركود وحدته فعلاً: الكود الممسوح (وهو باركود الوحدة المختارة)، وإلا
                // باركود الوحدة نفسها، وإلا فراغ. لا يُستعمل باركود الصنف المشتقّ (الوحدة الأساسية) بديلاً
                // لباركود كرتون/باكت ممسوح — فيظهر في السلة باركود لا يخصّ الوحدة المباعة.
                Barcode = !string.IsNullOrWhiteSpace(scannedBarcode)
                    ? scannedBarcode
                    : unit.Barcode ?? string.Empty,
                Quantity = 1m,
                UnitPrice = unit.SalePrice,
                Discount = 0m
            };

            _cart.Add(line);
        }

        RecalculateTotals();
        SelectCartRow(line);
        MarkDraftChanged();

        _lastAddedInfo = $"{product.Name} — {unit.UnitName} — {clsFormat.Money(unit.SalePrice)}";
        UpdateInvoiceInfoLabel();
    }

    /// <summary>
    /// وحدات الصنف وكاشها. تُعيد الخطأ منفصلاً عن النتيجة الفارغة: «لا توجد وحدة بيع معرّفة»
    /// حالة نجاح بلا وحدات، أما فشل الخدمة فيُعلَن برسالته العربية ولا يُخزَّن في الكاش (ليُعاد السؤال).
    /// </summary>
    private async Task<(List<ProductUnitDto> Units, string? Error)> GetUnitsAsync(int productId)
    {
        if (_unitsCache.TryGetValue(productId, out var cached))
            return (cached, null);

        var result = await ProductApi.GetProductUnitsAsync(productId);
        if (!result.IsSuccess)
            return (new List<ProductUnitDto>(),
                    string.IsNullOrWhiteSpace(result.Error) ? "تعذر تحميل وحدات الصنف." : result.Error);

        var units = result.Value?.ToList() ?? new List<ProductUnitDto>();
        _unitsCache[productId] = units;
        return (units, null);
    }

    // ═════════════════════════════════════════════════════════════════
    //  السلة والمجاميع
    // ═════════════════════════════════════════════════════════════════

    private decimal ComputeSubTotal() => _cart.Sum(l => l.LineTotal);

    /// <summary>
    /// خصم الفاتورة المطبَّق فعلاً: مقيَّد بين صفر والمجموع الفرعي.
    /// الحد الأعلى يُحمى بـ <see cref="Math.Max(decimal, decimal)"/> لأن <c>Math.Clamp</c> يرمي
    /// <c>ArgumentException</c> إذا كان الحد الأدنى أكبر من الأعلى (مجموع سالب).
    /// </summary>
    private decimal ComputeInvoiceDiscount() => NormalizeInvoiceDiscount(ComputeSubTotal());

    private decimal NormalizeInvoiceDiscount(decimal subTotal)
        => Math.Clamp(numInvoiceDiscount.Value, 0m, Math.Max(0m, subTotal));

    private decimal ComputeNetTotal() => ComputeSubTotal() - ComputeInvoiceDiscount();

    /// <summary>يعيد حساب المجاميع والتفقيط والباقي بشكل حيّ.</summary>
    private void RecalculateTotals()
    {
        if (IsUpdating) return;

        decimal subTotal = ComputeSubTotal();
        decimal invoiceDiscount = NormalizeInvoiceDiscount(subTotal);
        decimal netTotal = subTotal - invoiceDiscount;

        // TASK-070 (Minor): إعادة تقييم تحويل «آجل + مبلغ مدفوع» لو تغيّر إجمالي السلة بعد إدخال المدفوع —
        // قبل رسم الشرائح في نفس المرور، بلا استدعاء متبادل مع RecalculateTotals (RULE-N172).
        TryAutoConvertCreditWithPaid(netTotal);

        BeginUpdate();
        try
        {
            lblSubTotal.Text = $"المجموع الفرعي: {clsFormat.Money(subTotal)}";
            lblDiscountTotal.Text = $"إجمالي الخصم: {clsFormat.Money(invoiceDiscount)}";
            lblNetTotal.Text = $"الصافي: {clsFormat.Money(netTotal)}";

            // التفقيط الحيّ — نفس نمط شاشة الفاتورة المرجعية
            lblTafqit.Text = netTotal > 0m ? ArabicNumberToWords.ToWords(netTotal) : "—";

            // البيع النقدي: المدفوع يُزامَن مع الصافي ما لم يُعدّله المستخدم يدوياً
            if (rbtnCash.Checked && _autoPaid)
                numPaid.Value = Clamp(netTotal, numPaid);

            decimal paid = numPaid.Value;
            decimal remaining = netTotal - paid;
            bool cash = rbtnCash.Checked;

            lblRemaining.Text = cash ? $"الباقي: {clsFormat.Money(remaining)}" : $"المتبقي: {clsFormat.Money(remaining)}";
            lblRemaining.ForeColor = cash && remaining != 0m
                ? ThemeHelper.Danger
                : GreenThemeHelper.TextStrong;
        }
        finally
        {
            EndUpdate();
        }
    }

    /// <summary>
    /// إعادة تقييم تحويل نوع الدفع لو تغيّر إجمالي السلة/الخصم بعد إدخال مبلغ مدفوع أثناء «آجل» (TASK-070 — Minor):
    /// «آجل» + جزئي ⇒ «مختلط» · «آجل» + كامل المبلغ ⇒ «نقدي» عبر البيت الواحد
    /// <see cref="PaymentEntryHelper.ResolveAfterPaidEdit"/> — وكذلك «مختلط» الناتج تلقائياً من «آجل» إذا صار
    /// المبلغ المدفوع ≥ الإجمالي بعد انخفاض الإجمالي ⇒ «نقدي». بلا استدعاء متبادل مع <see cref="RecalculateTotals"/>،
    /// والتحويل يقع مرة واحدة لأن الراديو يغادر «آجل»/«مختلط» (فلا يتكرّر التنبيه).
    /// </summary>
    private void TryAutoConvertCreditWithPaid(decimal netTotal)
    {
        if (_isBusy || _suppressPaymentEvents || !_isReady) return;

        // نفس تقريب الإجمالي المستخدم في Paid_ValueChanged والتحقق عند الحفظ (ValidatePaymentAmount)
        // حتى لا يبقى «مختلط» بمدفوع ≥ الصافي المقرَّب فترفضه قواعد الأنواع الثلاثة عند الحفظ.
        decimal roundedNetTotal = Math.Round(netTotal, 2, MidpointRounding.AwayFromZero);
        if (roundedNetTotal <= 0m || numPaid.Value <= 0m) return;

        var currentType = SelectedPaymentType();
        DtoPaymentType newType;

        if (rbtnCredit.Checked && currentType == DtoPaymentType.Credit)
        {
            // «آجل» + جزئي ⇒ «مختلط» · «آجل» + كامل المبلغ ⇒ «نقدي»
            newType = PaymentEntryHelper.ResolveAfterPaidEdit(DtoPaymentType.Credit, numPaid.Value, roundedNetTotal);
            if (newType == DtoPaymentType.Credit) return;
        }
        else if (currentType == DtoPaymentType.Mixed
                 && _autoConvertedCreditToMixed
                 && numPaid.Value >= roundedNetTotal)
        {
            // «مختلط» تحوّل تلقائياً من «آجل»، ثم صار المدفوع ≥ الإجمالي ⇒ «نقدي»
            newType = DtoPaymentType.Cash;
        }
        else
        {
            return;
        }

        _suppressPaymentEvents = true;
        try
        {
            ApplyPaymentRadio(newType);
            _lastPaymentType = newType;
            _autoPaid = newType == DtoPaymentType.Cash;
            _autoConvertedCreditToMixed = newType == DtoPaymentType.Mixed;
        }
        finally
        {
            _suppressPaymentEvents = false;
        }

        clsDialogs.Info(PaymentEntryHelper.ConversionMessage(newType), "تحويل نوع الدفع");
        errorProvider.SetError(numPaid, string.Empty);      // أخطاء المبلغ القديمة لم تعد صالحة
        RequiredFieldHelper.Clear(this);
        MarkDraftChanged();
    }

    private static decimal Clamp(decimal value, NumericUpDown nud)
        => Math.Min(Math.Max(value, nud.Minimum), nud.Maximum);

    private void SelectCartRow(CartLine line)
    {
        var index = _cart.IndexOf(line);
        if (index < 0) return;

        dgvCart.ClearSelection();
        dgvCart.CurrentCell = dgvCart.Rows[index].Cells[colQuantity.Index];
        dgvCart.Rows[index].Selected = true;
        LoadLineEditor(line);
    }

    /// <summary>يفرّغ السلة ويعيد الشاشة لبيع جديد (RULE-N85).</summary>
    private void ClearCart(bool focusBarcode = true)
    {
        BeginUpdate();
        try
        {
            _cart.Clear();
            _editingLine = null;
            _gridEditLine = null;
            _lastAddedInfo = null;
            _draftChangedSinceSave = false;
            lblSelectedProduct.Text = "لم يُحدد سطر";
            numInvoiceDiscount.Value = 0m;
            _autoPaid = true;
            numPaid.Value = 0m;
            numQty.Value = 1m;
            numLineDiscount.Value = 0m;
            FillUnitPriceChoices(null);
            cbUnitPrice.Text = "0.00";
            // بيع جديد يعود إلى الإعدادات الافتراضية: نقدي + «عميل نقدي» (لا يورّث آجل/عميل من بيع سابق).
            // الكتم تحت حارس _suppressPaymentEvents كي لا يُفتح منتقي العميل عند تبديل الراديو برمجياً.
            _suppressPaymentEvents = true;
            try
            {
                rbtnCash.Checked = true;
                _lastPaymentType = DtoPaymentType.Cash;
                _autoConvertedCreditToMixed = false;
            }
            finally
            {
                _suppressPaymentEvents = false;
            }

            _ClearSelectedCustomer();
        }
        finally
        {
            EndUpdate();
        }

        RequiredFieldHelper.Clear(this);        // علامات الحقول المطلوبة — من البيت الواحد (RULE-N172)
        errorProvider.Clear();                 // أيقونات قواعد المال/السلة (خارج الحقول المطلوبة)
        RecalculateTotals();
        UpdateButtonState();
        UpdateModeHeader();

        if (focusBarcode)
            txtBarcode.Focus();

        SyncAcceptButton();                    // RULE-N153 — بعد إعادة التركيز إلى السكانر
    }

    /// <summary>
    /// يسجّل أن بيانات الفاتورة (السلة · الخصم · المدفوع · طريقة الدفع · العميل · المخزن · الصندوق)
    /// تغيّرت بعد حفظ مسودة معلّقة: الترحيل التالي سيرسل المسودة المحفوظة لا ما يراه المستخدم،
    /// فلا يُرحَّل إلا بتأكيد صريح (RULE-N167 — لا نجاح مضلِّل).
    /// </summary>
    private void MarkDraftChanged()
    {
        if (_pendingInvoiceId is not null) _draftChangedSinceSave = true;
    }

    // ═════════════════════════════════════════════════════════════════
    //  محرر السطر (pnlLine)
    // ═════════════════════════════════════════════════════════════════

    private void LoadLineEditor(CartLine? line)
    {
        _editingLine = line;

        BeginUpdate();
        try
        {
            if (line is null)
            {
                lblSelectedProduct.Text = "لم يُحدد سطر";
                numQty.Value = 1m;
                numLineDiscount.Value = 0m;
                FillUnitPriceChoices(null);
                cbUnitPrice.Text = "0.00";
            }
            else
            {
                lblSelectedProduct.Text = line.DisplayName;
                numQty.Value = Clamp(line.Quantity, numQty);
                numLineDiscount.Value = Clamp(line.Discount, numLineDiscount);

                // قيم سعر الوحدة من وحدة السطر (التجزئة أولاً ثم الجملة الصغرى إن وُجدت) —
                // بدون تغيير سعر السطر: يُعرض سعره المحفوظ ويُحدَّد فهرسه إن طابق قيمة
                var unit = FindLineUnit(line);
                if (unit is not null)
                {
                    FillUnitPriceChoices(unit, savedPrice: line.UnitPrice);
                }
                else
                {
                    // الوحدة غير محمّلة في الكاش: قائمة فارغة + نص السعر الحالي بلا تغيير
                    FillUnitPriceChoices(null);
                    cbUnitPrice.Text = PriceOptionHelper.FormatPrice(line.UnitPrice);
                }
            }
        }
        finally
        {
            EndUpdate();
        }

        UpdateModeHeader();
        UpdateButtonState();
    }

    /// <summary>يبحث وحدة سطر السلة في الكاش المحمّل (بلا استدعاء خدمة — لا يكسر التحميل).</summary>
    private ProductUnitDto? FindLineUnit(CartLine line)
    {
        if (!_unitsCache.TryGetValue(line.ProductId, out var units)) return null;
        return units.FirstOrDefault(u => u.Id == line.ProductUnitId);
    }

    /// <summary>
    /// يبني قيم سعر الوحدة من البيت الواحد <see cref="PriceOptionHelper"/> (<c>BuildPriceValues</c>:
    /// التجزئة أولاً، ثم الجملة فقط إن كانت أكبر من صفر وأصغر تماماً من التجزئة) ويعرضها أرقاماً في
    /// <see cref="cbUnitPrice"/> — للعرض والاختيار فقط؛ لا يغيّر سعر السطر المحفوظ.
    /// <paramref name="savedPrice"/> يكتب السعر المحفوظ نصاً، ويحدّد فهرسه إن طابق أحد الأرقام وإلا
    /// <c>SelectedIndex = -1</c>. وبلا <paramref name="savedPrice"/> يُختار الأول (التجزئة) إن وُجدت قيم.
    /// </summary>
    private void FillUnitPriceChoices(ProductUnitDto? unit, decimal? savedPrice = null)
    {
        var prices = PriceOptionHelper.BuildPriceValues(unit);

        cbUnitPrice.BeginUpdate();
        try
        {
            cbUnitPrice.Items.Clear();
            foreach (var price in prices)
                cbUnitPrice.Items.Add(PriceOptionHelper.FormatPrice(price));

            if (savedPrice is decimal saved)
            {
                // لا يُغيَّر السعر المحفوظ: يُحدَّد الفهرس المطابق إن وُجد، ثم يُكتب النص كما هو
                var savedText = PriceOptionHelper.FormatPrice(saved);
                cbUnitPrice.SelectedIndex = cbUnitPrice.Items.IndexOf(savedText);
                cbUnitPrice.Text = savedText;
            }
            else if (cbUnitPrice.Items.Count > 0)
            {
                cbUnitPrice.SelectedIndex = 0;      // التجزئة أولاً
            }
            else
            {
                cbUnitPrice.SelectedIndex = -1;
            }
        }
        finally
        {
            cbUnitPrice.EndUpdate();
        }
    }

    /// <summary>
    /// أسهم Up/Down في <see cref="cbUnitPrice"/> تبدّل الاختيار دورة بلا فتح القائمة (لعرض التجزئة/الجملة
    /// والكتابة اليدوية تبقى فعّالة)؛ وعند <c>DroppedDown</c> تبقى الأسهم لقائمة الاختيار المنسدلة.
    /// لا معالج تغيير فهرس هنا: النص (.Text) يتحدث تلقائياً والقراءة منه عند «تطبيق».
    /// </summary>
    private void cbUnitPrice_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode is not (Keys.Up or Keys.Down)) return;
        if (cbUnitPrice.DroppedDown || cbUnitPrice.Items.Count == 0) return;

        var count = cbUnitPrice.Items.Count;
        var current = cbUnitPrice.SelectedIndex;

        cbUnitPrice.SelectedIndex = e.KeyCode == Keys.Down
            ? (current < 0 || current >= count - 1 ? 0 : current + 1)
            : (current <= 0 ? count - 1 : current - 1);

        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void UpdateModeHeader()
    {
        lblMode.Text = _editingLine is null
            ? "نقطة البيع — فاتورة جديدة"
            : "نقطة البيع — تعديل سطر";
    }

    private void UpdateButtonState()
    {
        bool hasLine = _editingLine is not null && _cart.Contains(_editingLine);

        btnRemoveLine.Enabled = hasLine;
        btnApplyLine.Enabled = hasLine;
        numQty.Enabled = hasLine;
        cbUnitPrice.Enabled = hasLine;
        numLineDiscount.Enabled = hasLine;
        btnPickCustomer.Enabled = !_isBusy;      // لا يُفتح منتقي العميل أثناء الحفظ

        // حالة السماح بالتحرير داخل الشبكة تتزامن مع _isBusy (وتعطيل الزر أثناء الحفظ)
        ApplyGridEditState();

        // RULE-N147/N153 — AcceptButton يتبع الوضع الحالي: سلة فارغة أو تركيز داخل الشبكة ⇒ لا زر أساسي
        SyncAcceptButton();
    }

    /// <summary>
    /// حالة «السماح بالتعديل داخل الشبكة» — نمط شاشة المبيعات: <c>dgvCart.ReadOnly</c> يُضبط هنا فقط
    /// (لا في أي مكان آخر)، ونص زر التبديل وتمكينه يتبعان الحالة و<i>_isBusy</i>. عند المنع يبقى
    /// اختيار السطر والنقر عليه يعملان لأن ReadOnly يمنع تحرير الخلايا فقط.
    /// </summary>
    private void ApplyGridEditState()
    {
        dgvCart.ReadOnly = !_inlineGridEditingEnabled;
        btnToggleGridEdit.Text = _inlineGridEditingEnabled
            ? "🔒 إيقاف التعديل داخل الشبكة"
            : "✏ السماح بالتعديل داخل الشبكة";
        btnToggleGridEdit.Enabled = !_isBusy;
    }

    /// <summary>
    /// تبديل السماح/المنع للتحرير المباشر داخل شبكة السلة — مثل <c>btnToggleGridEdit</c> في شاشة المبيعات:
    /// يُنهي أي تحرير جارٍ ثم يقلب الحالة ويعيد التركيز للشبكة دون تغيير شيء في السلة.
    /// </summary>
    private void btnToggleGridEdit_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        try
        {
            if (dgvCart.IsCurrentCellInEditMode)
                dgvCart.EndEdit();

            _inlineGridEditingEnabled = !_inlineGridEditingEnabled;
            UpdateButtonState();

            if (dgvCart.CanFocus)
                dgvCart.Focus();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تبديل السماح بالتحرير داخل شبكة السلة");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى إعادة المحاولة.");
        }
    }

    private void btnApplyLine_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;                      // حفظ جارٍ — لا تُعدَّل السلة المُرسَلة للخدمة

        if (_editingLine is null || !_cart.Contains(_editingLine))
        {
            clsDialogs.Warning("حدد سطراً في الشبكة أولاً.");
            return;
        }

        if (numQty.Value <= 0m)
        {
            clsDialogs.Warning("الكمية يجب أن تكون أكبر من صفر.");
            return;
        }

        // السعر يُقرأ من نص الكومبو القابل للكتابة (اختيار من القائمة أو كتابة يدوية)
        if (!clsValidation.TryParseDecimal(cbUnitPrice.Text, out decimal price) || price < 0m)
        {
            clsDialogs.Warning("الرجاء إدخال سعر صحيح.");
            cbUnitPrice.Focus();
            cbUnitPrice.SelectAll();
            return;
        }

        _editingLine.Quantity = numQty.Value;
        _editingLine.UnitPrice = price;
        _editingLine.Discount = numLineDiscount.Value;

        RefreshCartRow(_cart.IndexOf(_editingLine));
        RecalculateTotals();
        MarkDraftChanged();
        SelectCartRow(_editingLine);
    }

    private void btnRemoveLine_Click(object? sender, EventArgs e) => DeleteSelectedLine();

    /// <summary>
    /// Delete كاختصار على الشاشة: يعمل فقط عندما تكون شبكة السلة هي ذات التركيز — فلا يُحذف
    /// سطر صامتاً والمؤشر على زر أو حقل آخر، ويبقى Delete داخل أي حقل إدخال للحقل نفسه
    /// (RULE-N47 / RULE-N153). حكم «المؤكد داخل حقل إدخال» من البيت الواحد
    /// <see cref="KeyboardHelper.IsTextInputFocused"/> — لا نسخة محلية (RULE-N169).
    /// </summary>
    private void DeleteSelectedLineIfAllowed()
    {
        if (!dgvCart.ContainsFocus || KeyboardHelper.IsTextInputFocused(this)) return;
        DeleteSelectedLine();
    }

    private void DeleteSelectedLine()
    {
        if (_isBusy) return;                           // حفظ جارٍ — لا تُعدَّل السلة المُرسَلة للخدمة
        if (dgvCart.IsCurrentCellInEditMode) return;   // Delete داخل الخلية = حذف نص

        var line = _editingLine ?? dgvCart.CurrentRow?.DataBoundItem as CartLine;
        if (line is null) return;

        var index = _cart.IndexOf(line);
        if (index < 0) return;

        _cart.RemoveAt(index);
        MarkDraftChanged();

        BeginUpdate();
        try
        {
            _editingLine = null;
            lblSelectedProduct.Text = "لم يُحدد سطر";
            numQty.Value = 1m;
            numLineDiscount.Value = 0m;
            FillUnitPriceChoices(null);
            cbUnitPrice.Text = "0.00";
        }
        finally
        {
            EndUpdate();
        }

        RecalculateTotals();

        if (_cart.Count > 0)
        {
            SelectCartRow(_cart[Math.Min(index, _cart.Count - 1)]);
            return;
        }

        UpdateModeHeader();
        UpdateButtonState();
    }

    // ═════════════════════════════════════════════════════════════════
    //  أحداث الشبكة (RULE-N83 — شبكة السلة قابلة للتحرير جزئياً)
    // ═════════════════════════════════════════════════════════════════

    private void dgvCart_SelectionChanged(object? sender, EventArgs e)
    {
        if (IsUpdating) return;

        var line = dgvCart.CurrentRow?.DataBoundItem as CartLine;
        if (!ReferenceEquals(line, _editingLine))
            LoadLineEditor(line);
    }

    /// <summary>
    /// بدء تحرير خلية في شبكة السلة — نمط شاشة المبيعات: يُنهي حالة <c>AcceptButton</c> (RULE-N153)،
    /// ثم يمنع التحرير عند الحفظ الجاري أو عند إيقاف التعديل من الزر، ويقصر التحرير على الأعمدة الآمنة
    /// فقط (<c>Quantity</c> · <c>UnitPrice</c> · <c>Discount</c>)، ويلتقط snapshot للسطر قبل أي تعديل.
    /// </summary>
    private void dgvCart_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        SyncAcceptButton();                        // RULE-N153 — لا زر أساسي أثناء تحرير خلية

        if (_isBusy || !_inlineGridEditingEnabled)
        {
            e.Cancel = true;
            return;
        }

        if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) { e.Cancel = true; return; }
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvCart.Columns.Count) { e.Cancel = true; return; }

        var property = dgvCart.Columns[e.ColumnIndex].DataPropertyName;
        bool isEditableColumn = property == nameof(CartLine.Quantity)
                                || property == nameof(CartLine.UnitPrice)
                                || property == nameof(CartLine.Discount);
        if (!isEditableColumn) { e.Cancel = true; return; }

        var line = _cart[e.RowIndex];
        _gridEditLine = line;
        _gridEditQuantity = line.Quantity;
        _gridEditUnitPrice = line.UnitPrice;
        _gridEditDiscount = line.Discount;
    }

    private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (IsUpdating) return;
        if (e.RowIndex < 0 || e.RowIndex >= _cart.Count || e.ColumnIndex < 0) { ClearGridEditSnapshot(); return; }
        if (e.ColumnIndex >= dgvCart.Columns.Count) { ClearGridEditSnapshot(); return; }

        var property = dgvCart.Columns[e.ColumnIndex].DataPropertyName;
        if (string.IsNullOrEmpty(property)) { ClearGridEditSnapshot(); return; }

        var line = _cart[e.RowIndex];

        // حفظ جارٍ: لا تُقبل تعديلات على سلة أُرسلت بالفعل — تُعاد القيمة المحفوظة (snapshot)
        if (_isBusy)
        {
            RestoreGridEditSnapshot(line);
            _gridEditLine = null;
            RefreshCartRow(e.RowIndex);
            RecalculateTotals();
            SyncLineEditorFromGridLine(line);
            return;
        }

        bool isQuantity = property == nameof(CartLine.Quantity);
        bool isMoney = property == nameof(CartLine.UnitPrice) || property == nameof(CartLine.Discount);
        if (!isQuantity && !isMoney) { ClearGridEditSnapshot(); return; }

        var entered = dgvCart.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

        // القراءة من البيت الواحد (clsFormat) لا من نسخة محلية للتحليل الرقمي — RULE-N169
        if (!TryReadDecimal(entered, isMoney, out var value))
        {
            RejectGridEdit(e.RowIndex, line,
                isQuantity ? "الكمية يجب أن تكون أكبر من صفر."
                : property == nameof(CartLine.UnitPrice) ? "الرجاء إدخال سعر صحيح."
                : "قيمة الخصم غير صحيحة. يجب أن تكون رقماً أكبر من أو يساوي صفر.");
            return;
        }

        if (isQuantity)
        {
            if (value <= 0m)
            {
                // كمية صفر/سالب في الشبكة: رفض عربي فوري وإرجاع القيمة السابقة — لا تحويل صامت
                RejectGridEdit(e.RowIndex, line, "الكمية يجب أن تكون أكبر من صفر.");
                return;
            }

            line.Quantity = value;
        }
        else if (property == nameof(CartLine.UnitPrice))
        {
            if (value < 0m)
            {
                RejectGridEdit(e.RowIndex, line, "الرجاء إدخال سعر صحيح.");
                return;
            }

            line.UnitPrice = value;
        }
        else
        {
            if (value < 0m)
            {
                RejectGridEdit(e.RowIndex, line, "قيمة الخصم غير صحيحة. يجب أن تكون رقماً أكبر من أو يساوي صفر.");
                return;
            }

            line.Discount = value;
        }

        ClearGridEditSnapshot();
        errorProvider.SetError(dgvCart, string.Empty);

        RefreshCartRow(e.RowIndex);   // يعكس أي تقييد طبّقه النموذج على القيمة
        RecalculateTotals();
        MarkDraftChanged();
        SyncLineEditorFromGridLine(line);
    }

    /// <summary>يرفض تعديل الخلية: يسترجع snapshot السطر ثم يحدّث الشبكة والمجاميع ويعرض رفضاً عربياً.</summary>
    private void RejectGridEdit(int rowIndex, CartLine line, string message)
    {
        RestoreGridEditSnapshot(line);
        _gridEditLine = null;

        RefreshCartRow(rowIndex);
        RecalculateTotals();
        SyncLineEditorFromGridLine(line);

        errorProvider.SetError(dgvCart, message);
        clsInputFeedback.ShowRejectTooltip(dgvCart, message, toolTip);
        clsDialogs.Warning(message);
    }

    /// <summary>يستعيد قيم السطر الثلاث من snapshot التحرير (إن وُجد لذات السطر).</summary>
    private void RestoreGridEditSnapshot(CartLine line)
    {
        if (_gridEditLine is null || !ReferenceEquals(_gridEditLine, line)) return;
        line.RestoreValues(_gridEditQuantity, _gridEditUnitPrice, _gridEditDiscount);
    }

    private void ClearGridEditSnapshot()
    {
        _gridEditLine = null;
    }

    /// <summary>يعكس قيم السطر في محرر السطر (<c>pnlLine</c>) إن كان هو السطر المحمّل حالياً.</summary>
    private void SyncLineEditorFromGridLine(CartLine line)
    {
        if (!ReferenceEquals(line, _editingLine)) return;

        BeginUpdate();
        try
        {
            numQty.Value = Clamp(line.Quantity, numQty);
            numLineDiscount.Value = Clamp(line.Discount, numLineDiscount);

            // أعِد ملء قائمة أسعار الوحدة بالسعر الجديد — بدون تغيير سطر السطر
            var unit = FindLineUnit(line);
            if (unit is not null)
            {
                FillUnitPriceChoices(unit, savedPrice: line.UnitPrice);
            }
            else
            {
                FillUnitPriceChoices(null);
                cbUnitPrice.Text = PriceOptionHelper.FormatPrice(line.UnitPrice);
            }
        }
        finally
        {
            EndUpdate();
        }
    }

    private void dgvCart_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (IsUpdating) return;
        if (e.RowIndex < 0) return;

        RecalculateTotals();
    }

    private void dgvCart_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        // إدخال غير رقمي في خلية كمية/سعر/خصم: لا نُسقط الشاشة ولا نُظهر تفاصيل تقنية
        e.ThrowException = false;
        e.Cancel = false;
    }

    /// <summary>يعيد كتابة قيم السطر من النموذج إلى الخلايا (بعد أي تقييد) دون كسر الحارس.</summary>
    private void RefreshCartRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= _cart.Count || rowIndex >= dgvCart.Rows.Count) return;

        var line = _cart[rowIndex];
        var cells = dgvCart.Rows[rowIndex].Cells;

        BeginUpdate();
        try
        {
            cells[colQuantity.Index].Value = line.Quantity;
            cells[colUnitPrice.Index].Value = line.UnitPrice;
            cells[colDiscount.Index].Value = line.Discount;
        }
        finally
        {
            EndUpdate();
        }
    }

    /// <summary>
    /// يقرأ قيمة رقمية من خانة الشبكة. القيم المكتوبة تُقرأ عبر
    /// <see cref="clsFormat.TryParseMoney"/> / <see cref="clsFormat.TryParseQuantity"/> (البيت الواحد
    /// للتحليل الرقمي — أرقام عربية وفواصل حيّة — <c>RULE-N169</c>) بدل نسخة محلية ثانية.
    /// </summary>
    private static bool TryReadDecimal(object? raw, bool money, out decimal value)
    {
        value = 0m;

        switch (raw)
        {
            case null:
            case DBNull:
                return false;
            case decimal typed:
                value = typed;
                return true;
            case int intValue:
                value = intValue;
                return true;
            case long longValue:
                value = longValue;
                return true;
        }

        var text = raw?.ToString();
        return money ? clsFormat.TryParseMoney(text, out value) : clsFormat.TryParseQuantity(text, out value);
    }

    // ═════════════════════════════════════════════════════════════════
    //  أحداث التصفية والدفع
    // ═════════════════════════════════════════════════════════════════

    private void txtProductSearch_TextChanged(object? sender, EventArgs e) => RenderProductCards();

    private void cbCategory_SelectedIndexChanged(object? sender, EventArgs e) => RenderProductCards();

    private async void btnRefreshCatalog_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            await LoadCatalogAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحديث كتالوج الأصناف");
            clsDialogs.Error("تعذر تحديث قائمة الأصناف. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = Cursors.Default;
            txtBarcode.Focus();
        }
    }

    private void InvoiceDiscount_ValueChanged(object? sender, EventArgs e)
    {
        if (IsUpdating) return;
        if (_isBusy) return;                      // حفظ جارٍ — الخصم أُرسل بالفعل
        MarkDraftChanged();
        RecalculateTotals();
    }

    private void Paid_ValueChanged(object? sender, EventArgs e)
    {
        if (IsUpdating) return;
        if (_isBusy) return;                      // حفظ جارٍ — المدفوع أُرسل بالفعل
        if (_suppressPaymentEvents) return;       // تبديل برمجي لنوع الدفع

        _autoPaid = false;        // المستخدم عدّل المبلغ يدوياً

        // «آجل» + مبلغ جزئي ⇒ «مختلط» · «آجل» + كامل المبلغ ⇒ «نقدي»، ثم «مختلط» الناتج تلقائياً من
        // «آجل» + صار المبلغ كاملاً ⇒ «نقدي». القرار والنص من البيت الواحد PaymentEntryHelper (RULE-N169…N172).
        // لا تحويل من «نقدي» ولا من «مختلط» المختار يدوياً (يُحكم بعلم _autoConvertedCreditToMixed)،
        // ولا تحويل عندما يكون الإجمالي صفراً أو أقل.
        var currentType = SelectedPaymentType();
        decimal netTotal = Math.Round(ComputeNetTotal(), 2, MidpointRounding.AwayFromZero);
        decimal paid = numPaid.Value;
        DtoPaymentType? newType = null;

        if (netTotal > 0m)
        {
            if (currentType == DtoPaymentType.Credit && paid > 0m)
            {
                var resolved = PaymentEntryHelper.ResolveAfterPaidEdit(DtoPaymentType.Credit, paid, netTotal);
                if (resolved != DtoPaymentType.Credit)
                {
                    newType = resolved;
                    _autoConvertedCreditToMixed = resolved == DtoPaymentType.Mixed;
                }
            }
            else if (currentType == DtoPaymentType.Mixed
                     && _autoConvertedCreditToMixed
                     && paid >= netTotal)
            {
                newType = DtoPaymentType.Cash;
                _autoConvertedCreditToMixed = false;
            }
        }

        if (newType is DtoPaymentType converted && converted != currentType)
        {
            _suppressPaymentEvents = true;
            try
            {
                ApplyPaymentRadio(converted);
                _lastPaymentType = converted;
                _autoPaid = converted == DtoPaymentType.Cash;
            }
            finally
            {
                _suppressPaymentEvents = false;
            }

            clsDialogs.Info(PaymentEntryHelper.ConversionMessage(converted), "تحويل نوع الدفع");
            errorProvider.SetError(numPaid, string.Empty);      // أخطاء المبلغ القديمة لم تعد صالحة
            RequiredFieldHelper.Clear(this);
        }

        MarkDraftChanged();
        RecalculateTotals();
    }

    private void PaymentType_CheckedChanged(object? sender, EventArgs e)
    {
        if (IsUpdating) return;
        if (_isBusy) return;                      // حفظ جارٍ — طريقة الدفع أُرسلت بالفعل
        if (_suppressPaymentEvents) return;       // تبديل برمجي/تراجع

        // الراديو يرفع الحدث مرتين عند التبديل (فكّ القديم ثم تحديد الجديد) — نتفاعل مع المحدَّد وحده.
        if (sender is not RadioButton radio || !radio.Checked) return;

        var selectedType = radio == rbtnCash ? DtoPaymentType.Cash
            : radio == rbtnCredit ? DtoPaymentType.Credit
            : DtoPaymentType.Mixed;

        if (selectedType == _lastPaymentType) return;

        var previousType = _lastPaymentType;

        // اختيار يدوي لنوع الدفع ⇒ لا يُورَّث علم «مختلط ناتج تلقائياً من آجل»
        _autoConvertedCreditToMixed = false;

        // «آجل» أو «مختلط» بلا عميل حقيقي ⇒ افتح منتقي العميل تلقائياً (لا أثناء التحميل/البدء)
        if (_isReady
            && PaymentEntryHelper.RequiresParty(selectedType)
            && !PaymentEntryHelper.HasRealCustomer(_selectedCustomerId, _selectedCustomerName))
        {
            var customer = PaymentEntryHelper.PickCustomerForDeferredSale(_serviceProvider, this);
            if (customer is null)
            {
                // إلغاء المنتقي ⇒ رجوع إلى نوع الدفع السابق (نقدي افتراضاً) مع تنبيه عربي
                _autoConvertedCreditToMixed = false;
                _suppressPaymentEvents = true;
                try
                {
                    ApplyPaymentRadio(previousType);
                    ApplyPaymentAmountsForType(previousType, ComputeNetTotal());
                }
                finally
                {
                    _suppressPaymentEvents = false;
                }

                clsDialogs.Info("لم يتم اختيار عميل؛ تم الرجوع إلى نوع الدفع السابق.", "نوع الدفع");
                RequiredFieldHelper.Clear(this);
                UpdateInvoiceInfoLabel();
                RecalculateTotals();
                return;
            }

            _SetSelectedCustomer(customer.Id, customer.Name);
        }

        MarkDraftChanged();
        _lastPaymentType = selectedType;

        BeginUpdate();
        try
        {
            ApplyPaymentAmountsForType(selectedType, ComputeNetTotal());
        }
        finally
        {
            EndUpdate();
        }

        // تغيّرت شروط قاعدة «العميل المطلوب» (البيع الآجل/المختلط) ⇒ تُمسح العلامات القديمة كي لا تبقى ✗
        // على حقل لم يعد مطلوباً؛ وإعادة الوسم تحدث عند مغادرة الحقل أو عند الحفظ (RULE-N183).
        RequiredFieldHelper.Clear(this);
        UpdateInvoiceInfoLabel();
        RecalculateTotals();

        if (selectedType is DtoPaymentType.Credit or DtoPaymentType.Mixed)
            numPaid.Focus();      // لإدخال دفعة جزئية اختيارية (مختلط) أو تعديل المدفوع
    }

    /// <summary>نوع الدفع المحدَّد حالياً من الراديو الثلاثي (نقدي · آجل · مختلط).</summary>
    private DtoPaymentType SelectedPaymentType()
        => rbtnCash.Checked ? DtoPaymentType.Cash
            : rbtnCredit.Checked ? DtoPaymentType.Credit
            : DtoPaymentType.Mixed;

    /// <summary>يحدد الراديو الموافق لنوع الدفع — يُستدعى تحت حارس <see cref="_suppressPaymentEvents"/>.</summary>
    private void ApplyPaymentRadio(DtoPaymentType type)
    {
        switch (type)
        {
            case DtoPaymentType.Cash: rbtnCash.Checked = true; break;
            case DtoPaymentType.Credit: rbtnCredit.Checked = true; break;
            case DtoPaymentType.Mixed: rbtnMixed.Checked = true; break;
        }
    }

    /// <summary>
    /// يضبط <see cref="_autoPaid"/> والمبلغ المدفوع حسب نوع الدفع المختار:
    /// نقدي = مزامنة تلقائية مع الصافي · آجل = صفر · مختلط = صفر إن كان خارج المدى (0، الصافي) مع التركيز عليه.
    /// يُستدعى داخل حارس التحديث/الكتم.
    /// </summary>
    private void ApplyPaymentAmountsForType(DtoPaymentType type, decimal netTotal)
    {
        switch (type)
        {
            case DtoPaymentType.Cash:
                _autoPaid = true;
                numPaid.Enabled = true;
                break;

            case DtoPaymentType.Credit:
                _autoPaid = false;
                numPaid.Value = Clamp(0m, numPaid);
                numPaid.Enabled = true;
                break;

            case DtoPaymentType.Mixed:
                _autoPaid = false;
                if (numPaid.Value <= 0m || numPaid.Value >= netTotal)
                    numPaid.Value = Clamp(0m, numPaid);
                numPaid.Enabled = true;
                break;
        }
    }

    private void Lookup_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (IsUpdating) return;
        MarkDraftChanged();                       // المخزن/الصندوق تغيّرا بعد حفظ مسودة
        UpdateInvoiceInfoLabel();
    }

    /// <summary>
    /// يقرأ الرقم التالي لفاتورة البيع من التسلسل (<c>SalesInvoice</c>) بلا استهلاك (Peek)
    /// ويعرضه للقراءة فقط في شريط معلومات الفاتورة. أي فشل يُسجَّل تحذيراً ويُترك الرقم <c>null</c>
    /// (يُعرض «—») ولا يرمي — قراءة الرقم للعرض لا يجوز أن تُسقط شاشة البيع (RULE-N167).
    /// </summary>
    private async Task LoadNextInvoiceNumberAsync()
    {
        try
        {
            var result = await DocumentSequenceApi.GetNextNumberAsync(SalesSystem.Common.DocumentSequenceKeys.SalesInvoice);
            if (result.IsSuccess && result.Value > 0)
            {
                _nextInvoiceNo = result.Value;
            }
            else
            {
                _nextInvoiceNo = null;
                Log.Warning("تعذر قراءة رقم فاتورة البيع التالي — {Error}", result.Error);
            }
        }
        catch (Exception ex)
        {
            _nextInvoiceNo = null;
            Log.Warning(ex, "تعذر قراءة رقم فاتورة البيع التالي");
        }
    }

    private void UpdateInvoiceInfoLabel()
    {
        var invoiceNo = _pendingInvoiceNo?.ToString() ?? _nextInvoiceNo?.ToString() ?? "—";
        var text =
            $"رقم الفاتورة: {invoiceNo}   |   {clsFormat.DateToShort(DateTime.Today)}   |   المخزن: {cbWarehouse.Text}   |   الصندوق: {cbCashBox.Text}   |   العميل: {CustomerDisplayName}";

        if (!string.IsNullOrWhiteSpace(_lastAddedInfo))
            text += $"   |   آخر صنف: {_lastAddedInfo}";

        lblInvoiceInfo.Text = text;
    }

    // ═════════════════════════════════════════════════════════════════
    //  اختيار العميل — حقل عرض مقروء + زر يفتح منتقي العملاء القائم
    //  (نفس نمط lblSelectedProduct / btnPickProduct في frmListInventoryBatches)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// نص العميل المعروض: اسم العميل المختار، أو «عميل نقدي» عند عدم الاختيار
    /// (الاسم من بيته الواحد <see cref="DocumentTextHelper.CashCustomerName"/> — لا نسخة محلية).
    /// </summary>
    private string CustomerDisplayName => DocumentTextHelper.CashCustomerNameOr(_selectedCustomerName);

    /// <summary>
    /// «اختيار عميل» — يفتح منتقي العملاء القائم <see cref="frmCustomerSelection"/> بالبحث نمطياً.
    /// الإلغاء يترك الاختيار الحالي كما هو؛ والاختيار يعرض العميل في الحقل المقروء ويحدّث الشاشة.
    /// </summary>
    private void btnPickCustomer_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;                      // حفظ جارٍ — لا تغيير للعميل المُرسَل للخدمة

        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedCustomer is not CustomerDto customer)
                return;

            _SetSelectedCustomer(customer.Id, customer.Name);

            errorProvider.SetError(txtSelectedCustomer, string.Empty);
            RequiredFieldHelper.Clear(this);
            MarkDraftChanged();
            UpdateInvoiceInfoLabel();
            RecalculateTotals();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر فتح قائمة العملاء في شاشة نقطة البيع");
            clsDialogs.Error("تعذر فتح قائمة العملاء. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed) Cursor = Cursors.Default;
        }
    }

    /// <summary>
    /// يضبط العميل المختار من مكان واحد (زر الاختيار · منتقي البيع الآجل · تصفير بيع جديد).
    /// <c>TextChanged</c> على الحقل يُشعر <see cref="RequiredFieldHelper"/> بالقيمة الصحيحة فيزيل العلامة حيّاً.
    /// </summary>
    private void _SetSelectedCustomer(int id, string? name)
    {
        _selectedCustomerId = id > 0 ? id : 0;
        _selectedCustomerName = _selectedCustomerId > 0
            ? (string.IsNullOrWhiteSpace(name) ? $"عميل #{_selectedCustomerId}" : name!)
            : string.Empty;
        txtSelectedCustomer.Text = _selectedCustomerName;
    }

    /// <summary>يصرّف العميل (بيع نقدي بلا اختيار ⇒ «عميل نقدي» بمعرّف 0).</summary>
    private void _ClearSelectedCustomer() => _SetSelectedCustomer(0, null);

    // ═════════════════════════════════════════════════════════════════
    //  جديد / إغلاق
    // ═════════════════════════════════════════════════════════════════

    private async void btnNew_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_isBusy) return;                      // حفظ جارٍ — لا تفريغ للسلة المُرسَلة للخدمة

            // مسودة لم تُرحَّل: تحذير واضح قبل بدء بيع جديد — ولا يُحذف شيء من هذه الشاشة
            if (_pendingInvoiceId is int pendingDraft)
            {
                var pendingNo = _pendingInvoiceNo?.ToString() ?? "-";
                if (!clsDialogs.Confirm(
                        $"توجد فاتورة محفوظة كمسودة برقم {pendingNo} لم تُرحَّل بعد. " +
                        "هل تريد إبقاءها كمسودة وبدء بيع جديد؟"))
                {
                    return;   // «لا» — البقاء على الحالة الحالية
                }

                _pendingInvoiceId = null;   // تبقى مسودة في النظام (لا يوجد حذف من نقطة البيع)
                _pendingInvoiceNo = null;
                _draftChangedSinceSave = false;
            }

            if (_cart.Count > 0 &&
                !clsDialogs.Confirm("سيتم إفراغ سلة البيع وبدء فاتورة جديدة. هل تريد المتابعة؟"))
            {
                return;
            }

            ClearCart();
            await LoadNextInvoiceNumberAsync();      // الرقم التالي بعد تفريغ الشاشة لبيع جديد
            UpdateInvoiceInfoLabel();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء بدء فاتورة جديدة في نقطة البيع");
            clsDialogs.Error("حدث خطأ أثناء بدء فاتورة جديدة. يرجى المحاولة مرة أخرى.");
        }
    }

    private void btnClose_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;                      // حفظ جارٍ — لا إغلاق أثناء انتظار الخدمة

        if (_cart.Count > 0 &&
            !clsDialogs.Confirm("توجد سلة غير محفوظة. هل تريد إغلاق الشاشة؟"))
        {
            return;
        }

        Close();
    }

    // ═════════════════════════════════════════════════════════════════
    //  حفظ وترحيل (RULE-N84/RULE-N85)
    // ═════════════════════════════════════════════════════════════════

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        try
        {
            // فاتورة أُنشئت ولم تُرحَّل بعد: لا نُنشئ ثانية — نُعيد الترحيل فقط (يمنع ازدواج المخزون/النقد/القيد)
            if (_pendingInvoiceId is int pendingInvoiceId)
            {
                var pendingNo = _pendingInvoiceNo?.ToString() ?? "-";
                // تغيّرت بيانات الفاتورة بعد حفظ المسودة ⇒ الترحيل سيرسل المسودة المحفوظة لا ما يراه المستخدم.
                // لا ترحيل صامت: تأكيد صريح يوضّح أن التعديلات الحالية لن تُحفظ (RULE-N167).
                if (_draftChangedSinceSave &&
                    !clsDialogs.Confirm(
                        $"الفاتورة رقم {pendingNo} محفوظة كمسودة ببياناتها السابقة، وقد تغيّرت بيانات الفاتورة بعد الحفظ " +
                        "(البنود أو الخصم أو المدفوع أو طريقة الدفع أو العميل أو المخزن أو الصندوق).\n" +
                        "سيتم ترحيل المسودة كما حُفظت (وليس التعديلات الحالية) ثم إفراغ الشاشة. هل تريد المتابعة؟"))
                {
                    return;
                }

                _isBusy = true;
                Cursor = Cursors.WaitCursor;
                UpdateButtonState();

                lblInvoiceInfo.Text = $"جارٍ ترحيل الفاتورة المحفوظة كمسودة رقم {pendingNo}…";

                var retryPost = await SalesApi.PostAsync(pendingInvoiceId);
                if (!retryPost.IsSuccess)
                {
                    clsDialogs.Warning(
                        $"الفاتورة رقم {pendingNo} محفوظة كمسودة ولم تُرحَّل بعد: {retryPost.Error}");
                    UpdateInvoiceInfoLabel();
                    return;
                }

                _pendingInvoiceId = null;
                _pendingInvoiceNo = null;
                PublishInvoiceChanged(pendingInvoiceId);                       // تحديث لوحة التحكم

                clsDialogs.Success($"تم ترحيل الفاتورة المحفوظة كمسودة رقم {pendingNo} بنجاح.");

                ClearCart();                                                   // RULE-N85 — الشاشة تبقى مفتوحة
                await LoadNextInvoiceNumberAsync();                            // الرقم التالي بعد الترحيل
                UpdateInvoiceInfoLabel();
                return;
            }

            if (!ValidateBeforeSave(out var warehouseId, out var cashBoxId, out var customerId,
                    out var paymentType, out var error))
            {
                if (!string.IsNullOrWhiteSpace(error))
                {
                    clsDialogs.Warning(error);
                }

                return;
            }

            _isBusy = true;
            Cursor = Cursors.WaitCursor;
            UpdateButtonState();

            var items = _cart.Select(line => new CreateSalesInvoiceLineRequest(
                ProductId: line.ProductId,
                Quantity: line.Quantity,
                UnitPrice: line.UnitPrice,
                ProductUnitId: line.ProductUnitId,
                DiscountType: DtoDiscountType.Amount,
                DiscountRate: line.Discount,
                ExpiryDate: null)).ToList();

            var request = new CreateSalesInvoiceRequest(
                WarehouseId: warehouseId,
                InvoiceNo: null,
                CustomerId: customerId,
                CashBoxId: cashBoxId,
                InvoiceDate: DateTime.Today,
                PaymentType: paymentType,
                DiscountAmount: ComputeInvoiceDiscount(),
                OtherCharges: 0m,
                PaidAmount: numPaid.Value,
                Notes: null,
                Items: items,
                DiscountType: DtoDiscountType.Amount,
                DiscountRate: null);

            var createResult = await SalesApi.CreateAsync(request);
            if (!createResult.IsSuccess || createResult.Value is null)
            {
                clsDialogs.Error(createResult.Error ?? "تعذر إنشاء الفاتورة.");
                return;
            }

            var created = createResult.Value;

            // AutoPostInvoices قد تُرحّل الفاتورة أثناء CreateAsync — فتُعاد مرحّلة ولا يُنادى PostAsync
            // مرة أخرى (RULE-N167: لا رفض مضلِّل ولا مسودة معلّقة لفاتورة مرحّلة).
            if (created.Status == (byte)InvoiceStatus.Posted)
            {
                _pendingInvoiceId = null;
                _pendingInvoiceNo = null;
                PublishInvoiceChanged(created.Id);                        // تحديث لوحة التحكم
                clsDialogs.Success($"تم حفظ وترحيل الفاتورة رقم {created.InvoiceNo} بنجاح.");
                ClearCart();                                               // RULE-N85 — الشاشة تبقى مفتوحة
                await LoadNextInvoiceNumberAsync();                        // الرقم التالي بعد الحفظ
                UpdateInvoiceInfoLabel();
                return;
            }

            _pendingInvoiceId = created.Id;                                // لم تُرحَّل بعد — نحمي من إعادة الإنشاء
            _pendingInvoiceNo = created.InvoiceNo;                        // رقم الفاتورة الحقيقي للرسائل

            var postResult = await SalesApi.PostAsync(created.Id);
            if (!postResult.IsSuccess)
            {
                // لا نُسقط نجاح الإنشاء: الفاتورة محفوظة كمسودة، ونحتفظ بمعرّفها لإعادة الترحيل فقط
                clsDialogs.Warning(
                    $"تم إنشاء الفاتورة رقم {created.InvoiceNo} وحفظها كمسودة، لكن تعذر ترحيلها: {postResult.Error}");
                UpdateInvoiceInfoLabel();                                  // يظهر رقم المسودة المعلّقة
                return;
            }

            _pendingInvoiceId = null;                                      // تم الترحيل — لا مسودة معلّقة
            _pendingInvoiceNo = null;

            PublishInvoiceChanged(created.Id);                             // تحديث لوحة التحكم

            clsDialogs.Success($"تم حفظ وترحيل الفاتورة رقم {created.InvoiceNo} بنجاح.");

            ClearCart();                                                   // RULE-N85 — الشاشة تبقى مفتوحة
            await LoadNextInvoiceNumberAsync();                            // الرقم التالي بعد الحفظ
            UpdateInvoiceInfoLabel();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء حفظ وترحيل فاتورة نقطة البيع");
            clsDialogs.Error("حدث خطأ أثناء حفظ الفاتورة. تم تسجيل التفاصيل في السجل.");
        }
        finally
        {
            Cursor = Cursors.Default;
            _isBusy = false;
            UpdateButtonState();
        }
    }

    /// <summary>
    /// تحقق عربي كامل قبل الحفظ — بمسارين لا يتكرر أي منهما في الآخر:
    /// <list type="number">
    /// <item>قواعد المال والسلة في <see cref="_ValidateRangeRules"/> (كما هي حرفياً — RULE-N167).</item>
    /// <item>الحقول المطلوبة (المخزن · الصندوق · العميل الآجل) في البيت الواحد
    /// <see cref="RequiredFieldHelper"/> (RULE-N172 / RULE-N180…N183) — أيقونة ✗ + رسالة عربية + ومضة.</item>
    /// </list>
    /// «عميل نقدي» (CustomerId = 0) مقبول في البيع النقدي لأن BLL يستبدله بـ DefaultCashCustomerId،
    /// ومرفوض في البيع الآجل (قاعدة <c>txtSelectedCustomer</c> الشرطية).
    /// </summary>
    private bool ValidateBeforeSave(
        out int warehouseId,
        out int? cashBoxId,
        out int customerId,
        out DtoPaymentType paymentType,
        out string? error)
    {
        paymentType = rbtnCash.Checked ? DtoPaymentType.Cash
            : rbtnCredit.Checked ? DtoPaymentType.Credit
            : DtoPaymentType.Mixed;

        // المعرّفات تُقرأ مرة واحدة هنا — قواعد «الاختيار المطلوب» صارت في RequiredFieldHelper،
        // فلا يبقى في الشاشة حكم ثانٍ على «فارغ/غير مختار» (RULE-N172).
        warehouseId = cbWarehouse.SelectedValue is null ? 0 : Convert.ToInt32(cbWarehouse.SelectedValue);
        cashBoxId = cbCashBox.SelectedValue is null ? null : Convert.ToInt32(cbCashBox.SelectedValue);
        customerId = _selectedCustomerId;

        // لا تبقى علامة من محاولة سابقة: علامات الحقول المطلوبة من بيتها، وأيقونات قواعد المال من هنا.
        RequiredFieldHelper.Clear(this);
        errorProvider.Clear();

        // (1) قواعد المال والسلة — أول خطأ عربي كما كان، بلا أي تغيير في شروطها.
        if (!_ValidateRangeRules(out error)) return false;

        // (2) الحقول المطلوبة — الحكم والعَلم والومضة من البيت الواحد، ثم يُنقل المؤشر إلى أول ناقص.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return false;
        }

        return true;
    }

    /// <summary>
    /// قواعد المال والسلة قبل الترحيل — **تبقى كما هي حرفياً** (RULE-N167): السلة الفارغة · كمية السطر
    /// صفر أو سالب · سعر السطر صفر أو سالب · خصم السطر خارج مداه · خصم الفاتورة أكبر من المجموع الفرعي ·
    /// المدفوع خارج المدى. كلها ترفض برسالة عربية على الحقل المخالف (أيقونة + ومضة) ولا تُنقل إلى الـHelper
    /// لأنها ليست قواعد «حقل مطلوب فارغ».
    /// </summary>
    private bool _ValidateRangeRules(out string? error)
    {
        error = null;

        if (_cart.Count == 0)
        {
            error = "السلة فارغة. أضف صنفاً واحداً على الأقل.";
            errorProvider.SetError(dgvCart, error);
            clsInputFeedback.ShowRejectTooltip(dgvCart, error!, toolTip);   // GAP-08b — تغذية مرئية بنفس نص الرفض
            return false;
        }

        foreach (var line in _cart)
        {
            if (line.Quantity <= 0m)
            {
                error = $"كمية الصنف «{line.Name}» يجب أن تكون أكبر من صفر.";
                errorProvider.SetError(dgvCart, error);
                clsInputFeedback.ShowRejectTooltip(dgvCart, error!, toolTip);   // GAP-08b
                return false;
            }

            if (line.UnitPrice <= 0m)
            {
                error = $"سعر الصنف «{line.Name}» يجب أن يكون أكبر من صفر.";
                errorProvider.SetError(dgvCart, error);
                clsInputFeedback.ShowRejectTooltip(dgvCart, error!, toolTip);   // GAP-08b
                return false;
            }

            if (line.Discount < 0m || line.Discount > line.Quantity * line.UnitPrice)
            {
                error = $"خصم الصنف «{line.Name}» يجب أن يكون بين صفر وقيمة السطر.";
                errorProvider.SetError(dgvCart, error);
                clsInputFeedback.ShowRejectTooltip(dgvCart, error!, toolTip);   // GAP-08b
                return false;
            }
        }

        decimal subTotal = ComputeSubTotal();
        decimal netTotal = ComputeNetTotal();

        // خصم الفاتورة لا يتجاوز المجموع الفرعي — رفض عربي صريح بدل تقييد صامت (RULE-N167)
        if (numInvoiceDiscount.Value > subTotal)
        {
            error = $"خصم الفاتورة ({clsFormat.Money(numInvoiceDiscount.Value)}) أكبر من المجموع الفرعي " +
                    $"({clsFormat.Money(subTotal)}). عدّل قيمة الخصم.";
            errorProvider.SetError(numInvoiceDiscount, error);
            clsInputFeedback.ShowRejectTooltip(numInvoiceDiscount, error!, toolTip);   // GAP-08b
            return false;
        }

        // المدفوع حسب نوع الدفع (نقدي · آجل · مختلط) — القاعدة واحدة في البيت الواحد PaymentEntryHelper
        // (تغطي السالب والزيادة ونقدي بأقل من الكامل وآجل بمبلغ ومختلط خارج المدى — RULE-N167/N172).
        decimal roundedNetTotal = Math.Round(netTotal, 2, MidpointRounding.AwayFromZero);
        var paymentError = PaymentEntryHelper.ValidatePaymentAmount(
            SelectedPaymentType(), numPaid.Value, roundedNetTotal, isPurchase: false);
        if (paymentError is not null)
        {
            error = paymentError;
            errorProvider.SetError(numPaid, error);
            clsInputFeedback.ShowRejectTooltip(numPaid, error, toolTip);
            return false;
        }

        errorProvider.SetError(numPaid, string.Empty);
        return true;
    }

    // ═════════════════════════════════════════════════════════════════
    //  حارس إعادة الدخول
    // ═════════════════════════════════════════════════════════════════

    private void BeginUpdate() => _updateDepth++;

    private void EndUpdate()
    {
        if (_updateDepth > 0) _updateDepth--;
    }

    // ═════════════════════════════════════════════════════════════════
    //  نماذج العرض الداخلية
    // ═════════════════════════════════════════════════════════════════

    /// <summary>عنصر تصنيف في قائمة التصفية (يُربط بالمعرّف لا بالنص — RULE-N60).</summary>
    private sealed record CategoryFilter(int Id, string Name);

    /// <summary>سطر سلة البيع — حالة عرض داخل الشاشة فقط.</summary>
    private sealed class CartLine : INotifyPropertyChanged
    {
        private decimal _quantity = 1m;
        private decimal _unitPrice;
        private decimal _discount;

        public int ProductId { get; init; }
        public int ProductUnitId { get; init; }
        public string Name { get; init; } = string.Empty;
        public string UnitName { get; init; } = string.Empty;
        public string Barcode { get; init; } = string.Empty;

        public string DisplayName => string.IsNullOrWhiteSpace(UnitName) ? Name : $"{Name} ({UnitName})";

        /// <summary>
        /// الكمية decimal(18,3) — تُقرَّب إلى 3 منازل، والقيمة غير الموجبة تبقى <c>0</c> لتُرفض
        /// عربياً عند الإدخال/الحفظ. ممنوع تحويل الصفر صامتاً إلى كمية دنيا (0.001): كان ذلك
        /// يُرحّل بيعاً بكمية 0 لم يطلبها المستخدم ويُفرِّغ فحص «الكمية > 0» من معناه (RULE-002).
        /// </summary>
        public decimal Quantity
        {
            get => _quantity;
            set
            {
                var normalized = Math.Round(Math.Max(value, 0m), 3, MidpointRounding.AwayFromZero);
                if (_quantity == normalized) return;
                _quantity = normalized;
                ReclampDiscount();
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        /// <summary>سعر الوحدة decimal(18,2) — لا يقبل السالب (RULE-001).</summary>
        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                var normalized = Math.Round(value < 0m ? 0m : value, 2, MidpointRounding.AwayFromZero);
                if (_unitPrice == normalized) return;
                _unitPrice = normalized;
                ReclampDiscount();
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        /// <summary>خصم السطر مبلغاً — مقيَّد بين صفر وقيمة السطر.</summary>
        public decimal Discount
        {
            get => _discount;
            set
            {
                var normalized = Math.Round(Math.Clamp(value, 0m, LineGross), 2, MidpointRounding.AwayFromZero);
                if (_discount == normalized) return;
                _discount = normalized;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LineTotal));
            }
        }

        /// <summary>قيمة السطر قبل الخصم (الكمية × السعر) — الحد الأعلى لخصم السطر.</summary>
        private decimal LineGross => Quantity * UnitPrice;

        /// <summary>
        /// يعيد تقييد الخصم على قيمة السطر بعد تغيّر الكمية أو السعر، فلا يصبح إجمالي السطر
        /// سالباً (سطر يخصم من مجاميع الفاتورة) ولا يرمي تقييد خصم الفاتورة استثناءً.
        /// </summary>
        private void ReclampDiscount()
        {
            if (_discount <= LineGross) return;

            _discount = Math.Round(Math.Max(0m, LineGross), 2, MidpointRounding.AwayFromZero);
            OnPropertyChanged(nameof(Discount));
        }

        /// <summary>
        /// يستعيد قيم السطر الثلاث من snapshot التحرير دفعة واحدة (بعد رفض تعديل خلية)
        /// ويطلق <c>PropertyChanged</c> للحقول الثلاثة وللإجمالي.
        /// </summary>
        public void RestoreValues(decimal quantity, decimal unitPrice, decimal discount)
        {
            _quantity = Math.Round(Math.Max(quantity, 0m), 3, MidpointRounding.AwayFromZero);
            _unitPrice = Math.Round(unitPrice < 0m ? 0m : unitPrice, 2, MidpointRounding.AwayFromZero);
            _discount = Math.Round(Math.Clamp(discount, 0m, Math.Max(0m, _quantity * _unitPrice)), 2, MidpointRounding.AwayFromZero);

            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(UnitPrice));
            OnPropertyChanged(nameof(Discount));
            OnPropertyChanged(nameof(LineTotal));
        }

        /// <summary>إجمالي السطر: (الكمية × السعر) − الخصم.</summary>
        public decimal LineTotal => LineGross - Discount;

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
