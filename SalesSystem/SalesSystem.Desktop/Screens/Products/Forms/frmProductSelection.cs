using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using Serilog;

namespace SalesSystem.Desktop.Products.Forms;

public partial class frmProductSelection : Form
{
    /// <summary>
    /// سقف تمريرة تفكيك الكميات في الشبكة: فوقه تُعرض كميات البقية رقماً خاماً ويُسجَّل السبب —
    /// شاشة الاختيار تُفتح سريعاً ولا تنتظر نداءً لكل صنف في الدليل كله.
    /// </summary>
    private const int MaxBreakdownProducts = 300;

    private readonly IServiceScope _scope;
    private IServiceProvider ServiceProvider => _scope.ServiceProvider;
    private DataTable _productsTable;
    private DataView _productsView;

    private readonly List<ProductUnitDto> _units = new();
    private readonly Dictionary<int, decimal> _stockByProduct = new();

    /// <summary>
    /// سلّم وحدات كل صنف كما ورد من الخدمة — يُخزَّن مرة واحدة ليُعاد رسم التفكيك بلا نداء ثانٍ
    /// (<c>BR-204</c>). الشاشة نموذجية فتحديث الأرصدة يعيد الحساب من نفس السلّم.
    /// </summary>
    private readonly Dictionary<int, List<ProductUnitDto>> _unitsByProduct = new();

    /// <summary>الأصناف كما وردت من الخدمة — مصدر <see cref="SelectedProduct"/> (لا DTO مصطنع من الشبكة).</summary>
    private readonly Dictionary<int, ProductDto> _productsById = new();

    private bool _loadingProducts;
    private bool _loadingProductsBusy;
    private bool _unitsLoadFailed;
    private int _unitsProductId;

    public ProductDto? SelectedProduct { get; private set; }

    /// <summary>RULE-N268 — حدث إرجاع الاختيار: يُطلق بالصنف المحمَّل كاملاً ووحدته المختارة (<see cref="ProductSelectionData"/>) قبل إغلاق الحوار بـ<c>OK</c> (الخاصيتان <see cref="SelectedProduct"/> و<see cref="SelectedUnit"/> باقيتان للتوافق الرجعي).</summary>
    public event DataBackEventHandler<ProductSelectionData>? DataBack;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ProductUnitDto? SelectedUnit { get; private set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public short WarehouseId { get; set; }

    /// <summary>
    /// هل تُعرض رسالة المخزن الإرشادية داخل الشاشة حين لا يوجد مخزن محدد؟ (الافتراضي <c>true</c>).
    /// عند <c>false</c> (مثل شاشة طبقات FIFO/FEFO التي بلا منتقي مخزن) لا تُعرض أي رسالة مخزن
    /// وتبقى الكميات رقماً <c>0</c> بلا تحذير.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowWarehouseWarning { get; set; } = true;

    /// <summary>
    /// هل يُطلب تأكيد اختيار وحدة رصيدها صفر في المخزن المحدد؟ (الافتراضي <c>true</c>).
    /// عند <c>false</c> (بضاعة أول المدة · تسويات المخزون · شاشة الطبقات) يُختار الصنف بلا تأكيد.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ConfirmZeroStock { get; set; } = true;

    private frmProductSelection()
    {
        InitializeComponent();

        // RULE-N40: الأربعة معاً — Enter/Tab + تحديد القيمة + تظليل الحقل + أسهم RTL.
        // تُوصَّل بعد InitializeComponent وقبل أي ربط أحداث يعتمد على التركيز؛
        // معالجة Enter في txtSearch_KeyDown و dgvProducts_KeyDown تبقى كما هي
        // (WireArrowNavigation لا يلمس Enter ولا شبكات البيانات).
        // RULE-N191/RULE-N193 — الواجهة ثنائية الوسيط: تُعلن Enter مفتاحَ إدخال في PreviewKeyDown
        // فلا يبتلعه AcceptButton قبل KeyDown؛ النطاق = gbFilter (بيت حقول الشاشة الوحيد — هذه شاشة
        // منتقٍ بلا لوحة محرر)، وEnter داخل حقل البحث يستهلكه معالج الشاشة أولاً (e.Handled).
        // النداء الأحادي أُزيل نهائياً — لا يجتمع النداءان (RULE-N191).
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));   // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                     // RULE-N45
        KeyboardHelper.WireSearchToGrid(txtSearch, dgvProducts);                      // ↓ من البحث إلى الشبكة

        // RULE-N43: زر «اختيار» معطّل بلا سجل محدد، و«مسح التصفية» معطّل ما لم توجد تصفية نشطة
        // (RULE-N148) — رماديان باهتان عند التعطيل.
        KeyboardHelper.WireButtonDisabledVisual(btnSelect, btnClearFilters);

        // RULE-N47: F5 تحديث القائمة. Enter/Esc يُديرهما AcceptButton/CancelButton
        // ومعالجات الشبكة الموجودة — لا تُكرَّر هنا لتجنّب التنفيذ المزدوج.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F5, () => _LoadProducts()));

        // RULE-N153 — شبكتا الأصناف والوحدات تملكان Enter: يُفرَّغ AcceptButton عند دخولهما ويُعاد عند
        // مغادرتهما، فلا ينقر Form.ProcessDialogKey «اختيار» قبل وصول Enter إلى KeyDown (RULE-N193).
        AcceptButton = _PrimaryActionButton();
        _WireGridEnterOwnership();

        dgvProducts.AutoGenerateColumns = false;
        dgvUnits.AutoGenerateColumns = false;

        _UpdateButtonsState();
        _UpdateClearFiltersState();
    }

    /// <summary>
    /// الزر الأساسي للشاشة (RULE-N147): إجراؤها الوحيد «اختيار» — يُقرأ عند كل ضغطة Enter
    /// لا مرة واحدة. <see cref="KeyboardHelper.WireEnterAsTab(Control, Func{Button?})"/>
    /// يُبرزه تركيزاً فقط بعد آخر حقل ولا ينقره (RULE-N191).
    /// <para>
    /// RULE-N153 — شبكتا الأصناف والوحدات تملكان Enter بمعالجيهما (الانتقال إلى الوحدات / تأكيد
    /// الاختيار)، فتُعيد الدالة <c>null</c> ما دام التركيز داخلهما أو في خلية قيد التحرير:
    /// لا تنفيذ لزر «اختيار» ولا نقل تركيز خارج الشبكة بـEnter أبداً.
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvProducts.ContainsFocus || dgvProducts.IsCurrentCellInEditMode) return null;
        if (dgvUnits.ContainsFocus || dgvUnits.IsCurrentCellInEditMode) return null;

        return btnSelect;
    }

    /// <summary>
    /// RULE-N153 — يُفرَّغ <c>AcceptButton</c> عند دخول أي شبكة ويُعاد عند مغادرتها، فلا ينقر
    /// <c>Form.ProcessDialogKey</c> «اختيار» عند ضغط <c>Enter</c> داخل الشبكة (Enter هناك لتنقل الأسطر/الوحدات).
    /// </summary>
    private void _WireGridEnterOwnership()
    {
        foreach (var grid in new[] { dgvProducts, dgvUnits })
        {
            grid.Enter += (_, _) => AcceptButton = null;
            grid.Leave += (_, _) => AcceptButton = _PrimaryActionButton();
        }
    }

    /// <summary>آلة حالة الأزرار (RULE-N43): «اختيار» متاح فقط عند وجود صنف محدد.</summary>
    private void _UpdateButtonsState()
    {
        btnSelect.Enabled = _CurrentProductId() > 0 && !_unitsLoadFailed;
    }

    public frmProductSelection(IServiceScopeFactory scopeFactory) : this()
    {
        _scope = scopeFactory.CreateScope();

        // RULE-N63/RULE-N145: يتبنّى btnToggleFilters المُعلَن في المصمّم ويوصِّل طيّ التصفية + F9
        // وحفظ الحالة. آخر سطر في المُنشئ العام — الأداة null-safe.
        FilterPanelHelper.Attach(this, ServiceProvider);
    }

    private void frmProductSelection_Load(object sender, EventArgs e)
    {
        _LoadProducts();

        ApplyGreenTheme();   // RULE-N50 — آمن للاستدعاء المتكرر (idempotent)
        _UpdateSelectedProductLabel();

        // بعد الربط والثيم: ضبط ActiveControl هنا هو المسار الموثوق لبدء المؤشر في حقل التصفية،
        // لأن أول DataSource يُلغي أي تركيز سابق. الكتابة مقصودة — التحذير الموثَّق يخصّ **قراءة**
        // Form.ActiveControl كحارس (تُرجع الحاوية لا الحقل)، لا إسنادها.
        ActiveControl = txtSearch;   // المؤشر جاهز في حقل التصفية عند الفتح
        txtSearch.Focus();

        // بلا مخزن محدد: رسالة إرشادية داخل الشاشة فقط عبر _UpdateSelectedProductLabel — بلا تحذير
        // نمطي ولا حجب ولا إغلاق، ويبقى اختيار الصنف متاحاً والكميات تظهر 0 (قرار المالك 2026-12-23).
    }

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — أخيراً بعد ThemeHelper.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvProducts);
        GreenThemeHelper.ApplyGrid(dgvUnits);
        lblRecordsCount.ForeColor = GreenThemeHelper.TextStrong;   // RULE-N53
        GridFormatHelper.ApplyColumn(dgvUnits, "colSalePrice", GridFormatKind.Money);   // RULE-N179 — تنسيق العمود يتبع إعدادات التنسيق الحيّة
        GridFormatHelper.ApplyColumn(dgvUnits, "colWholesalePrice", GridFormatKind.Money);   // الخيار أ — سعر الجملة بجانب التجزئة
        GridFormatHelper.ApplyColumn(dgvUnits, "colAvailable", GridFormatKind.Quantity);   // RULE-N179 — اسم العمود لا اسم حقل البيانات

        // RULE-N22/RULE-N52: سلوك الشبكتين تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvProducts.ReadOnly = true;
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.MultiSelect = false;

        dgvUnits.ReadOnly = true;
        dgvUnits.AllowUserToAddRows = false;
        dgvUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUnits.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير (RULE-N50)
    }

    // ── تحميل المنتجات + أرصدة المخزن ──────────────────────────────────────
    private async void _LoadProducts()
    {
        // حارس إعادة دخول: ضغطتا F5 سريعتان لا تُطلقان تحميلين متوازيين — يُصفَّر دائماً في finally.
        if (_loadingProductsBusy) return;
        _loadingProductsBusy = true;
        _loadingProducts = true;
        try
        {
            Cursor = dgvProducts.Cursor = Cursors.WaitCursor;
            await _LoadStockAsync();

            var result = await ServiceProvider.GetRequiredService<IProductDesktopService>().GetAllAsync();

            if (result.IsSuccess && result.Value != null)
            {
                var productsTable = new DataTable();
                productsTable.Columns.Add("Id", typeof(int));
                productsTable.Columns.Add("Name", typeof(string));
                productsTable.Columns.Add("CategoryName", typeof(string));
                productsTable.Columns.Add("Available", typeof(string));
                productsTable.Columns.Add("AvailableValue", typeof(decimal));

                _productsById.Clear();
                _unitsByProduct.Clear();   // سلّم الوحدات يُعاد جلبه للقائمة الجديدة فلا يبقى تفكيك قديم

                foreach (var p in result.Value)
                {
                    _productsById[p.Id] = p;

                    // قرار المالك 2026-12-27 (النهائي): الباركود على مستوى الوحدة فقط (ProductUnits.Barcode) —
                    // لا عمود باركود في شبكة الأصناف؛ يُعرض باركود كل وحدة في شبكة الوحدات (colUnitBarcode).
                    // عمودان للمتاح: «المتاح (رقم)» قيمة رقمية دائماً (0 بلا مخزن/رصيد — لا DBNull ولا «—»)،
                    // و«المتاح (تفكيك)» نص التفكيك الهرمي.
                    productsTable.Rows.Add(
                        p.Id,
                        p.Name,
                        p.CategoryName ?? string.Empty,
                        _FormatBaseAvailable(p.Id),
                        _GetBaseAvailable(p.Id));
                }

                _productsTable = productsTable;
                _productsView = new DataView(_productsTable);
                dgvProducts.DataSource = _productsView;
                // إعادة تطبيق نص البحث القائم بعد التحديث (RULE-N59) + العدّ وإشعار «لا توجد بيانات».
                _ApplyFilter();

                // الشبكة ظهرت بالكميات الرقمية الخام، ثم يُرسم التفكيك الهرمي فوقها فلا يتأخر فتح الشاشة
                // (BR-200…BR-204 · RULE-N169 — الخوارزمية في QuantityBreakdownHelper وحده).
                await _EnrichBreakdownAsync();

                _loadingProducts = false;

                // تحديث الأرصدة يجب أن يصل إلى شبكة الوحدات أيضاً — وإلا بقيت كمياتها المتاحة قديمة (F5).
                _unitsProductId = 0;
                await _RefreshUnitsAsync();
            }
            else if (!result.IsSuccess)
            {
                clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل قائمة المنتجات");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل قائمة المنتجات");
            clsDialogs.Error("حدث خطأ في تحميل البيانات. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            _loadingProducts = false;
            _loadingProductsBusy = false;
            Cursor = dgvProducts.Cursor = Cursors.Default;
        }
    }

    /// <summary>نداء واحد لأرصدة المخزن الحالي — يبني خريطة ProductId → الكمية (وحدة أساسية).</summary>
    private async Task _LoadStockAsync()
    {
        if (WarehouseId <= 0)
            return;

        var result = await ServiceProvider.GetRequiredService<IInventoryDesktopService>()
            .GetStockByWarehouseAsync(WarehouseId);

        if (result.IsSuccess && result.Value != null)
        {
            _stockByProduct.Clear();

            foreach (var stock in result.Value)
                _stockByProduct[stock.ProductId] = stock.Quantity;

            return;
        }

        if (!result.IsSuccess)
        {
            _stockByProduct.Clear();
            Log.Error("تعذر تحميل أرصدة المخزن {WarehouseId}: {Error}", WarehouseId, result.Error);
            clsDialogs.Warning("تعذر تحميل أرصدة المخزن. قد تظهر الكميات المتاحة غير محدّثة.");
        }
    }

    /// <summary>
    /// يُرسم عمود «المتاح» تفكيكاً هرمياً لكل صنف رصيده أكبر من صفر (<c>BR-200</c>…<c>BR-204</c>)،
    /// **بعد** ربط الشبكة كي تظهر الشاشة سريعاً. النداءات تُنفَّذ **متتالية** لأن الـ<c>DbContext</c>
    /// واحد وغير آمن للتزامن — ممنوع <c>Task.WhenAll</c> على نفس النطاق. والخوارزمية نفسها في
    /// <see cref="QuantityBreakdownHelper"/> وحده فلا نسخة ثانية هنا (<c>RULE-N172</c>).
    /// </summary>
    private async Task _EnrichBreakdownAsync()
    {
        if (WarehouseId <= 0 || _productsTable == null) return;

        var rowsByProduct = new Dictionary<int, DataRow>();
        var pending = new List<int>();

        foreach (DataRow row in _productsTable.Rows)
        {
            if (row["Id"] == DBNull.Value) continue;

            int productId = Convert.ToInt32(row["Id"]);
            rowsByProduct[productId] = row;

            // الصنف الصفري يُعرض «0» بلا سلّم — لا معنى لتفكيك صفر.
            if (_GetBaseAvailable(productId) > 0m)
                pending.Add(productId);
        }

        if (pending.Count == 0) return;

        if (pending.Count > MaxBreakdownProducts)
        {
            Log.Information(
                "عمود المتاح: {Count} صنفاً يتجاوز السقف {Max} — تُعرض كميات البقية رقماً خاماً",
                pending.Count, MaxBreakdownProducts);

            pending = pending.Take(MaxBreakdownProducts).ToList();
        }

        foreach (int productId in pending)
        {
            if (!_unitsByProduct.TryGetValue(productId, out var units))
            {
                var result = await ServiceProvider.GetRequiredService<IProductDesktopService>()
                    .GetProductUnitsAsync(productId);

                if (!result.IsSuccess || result.Value == null)
                {
                    // يفشل بصمت: السطر يبقى على كميته الرقمية الخام بلا نافذة خطأ لكل صنف.
                    Log.Debug("تخطّي تفكيك كمية الصنف {ProductId}: {Error}", productId, result.Error);
                    continue;
                }

                units = result.Value.ToList();
                _unitsByProduct[productId] = units;
            }

            rowsByProduct[productId]["Available"] =
                QuantityBreakdownHelper.Describe(units, _GetBaseAvailable(productId));
        }
    }

    private string _FormatBaseAvailable(int productId)
    {
        decimal baseAvailable = _GetBaseAvailable(productId);

        // سلّم الصنف معروف ⇒ تفكيك هرمي؛ وإلا فالكمية الخام، والصفر يبقى «0» لا «0.000» ولا «—»
        // (التنسيقان كلاهما من الـHelper — لا صيغة رقمية ولا صفر مكتوب داخل الشاشة).
        return _unitsByProduct.TryGetValue(productId, out var units)
            ? QuantityBreakdownHelper.Describe(units, baseAvailable)
            : QuantityBreakdownHelper.Describe((IEnumerable<ProductUnitDto>?)null, baseAvailable);
    }

    private decimal _GetBaseAvailable(int productId)
        => _stockByProduct.TryGetValue(productId, out decimal quantity) ? quantity : 0m;

    // ── شبكة الوحدات (التفصيل) ───────────────────────────────────────────────
    private async Task _RefreshUnitsAsync()
    {
        int productId = _CurrentProductId();

        if (productId <= 0)
        {
            _ClearUnits();
            return;
        }

        if (_unitsProductId == productId)
        {
            // الوحدات المعروضة لهذا الصنف محمَّلة فعلاً — فشل سابق لصنف آخر لا ينطبق عليها.
            _unitsLoadFailed = false;
            _UpdateSelectedProductLabel();
            _UpdateButtonsState();
            return;
        }

        Cursor = dgvUnits.Cursor = Cursors.WaitCursor;
        try
        {
            _unitsLoadFailed = false;

            var result = await ServiceProvider.GetRequiredService<IProductDesktopService>()
                .GetProductUnitsAsync(productId);

            // سباق: تغيّر الصنف المحدد أثناء انتظار الاستجابة ⇒ تُهمل النتيجة القديمة بلا كتابة.
            if (_CurrentProductId() != productId) return;

            if (result.IsSuccess && result.Value != null)
            {
                _units.Clear();
                _units.AddRange(result.Value);

                // يُخزَّن السلّم ليُعاد رسم سطر شبكة الأصناف بلا نداء ثانٍ (BR-204).
                _unitsByProduct[productId] = _units.ToList();

                decimal baseAvailable = _GetBaseAvailable(productId);

                // BR-200: الترويسة تُحدَّث من البيت الواحد (تحذير المخزن · الاسم + التفكيك + الرقم معاً).
                _UpdateSelectedProductLabel();

                var unitsTable = _CreateUnitsTable();

                foreach (var unit in _units)
                {
                    decimal factor = unit.ConversionFactor;
                    decimal available = factor > 0 ? baseAvailable / factor : 0m;

                    // «الكمية المتاحة» رقمية دائماً (0 بلا مخزن/رصيد — لا «—» ولا نص).
                    unitsTable.Rows.Add(
                        unit.Id,
                        QuantityBreakdownHelper.UnitDisplayName(unit),
                        unit.Barcode ?? string.Empty,
                        factor,
                        available,
                        unit.SalePrice,
                        unit.WholesalePrice);
                }

                dgvUnits.DataSource = unitsTable;
                _unitsProductId = productId;
                lblNoUnits.Visible = _units.Count == 0;

                if (dgvUnits.Rows.Count > 0)
                {
                    int targetCol = dgvUnits.Columns.Contains("colUnitName") ? dgvUnits.Columns["colUnitName"]!.Index : 0;
                    dgvUnits.CurrentCell = dgvUnits.Rows[0].Cells[targetCol];
                }
            }
            else
            {
                // القيم الفارغة مع نجاح الشكل تُعامل كفشل: لا يُسمح باختيار وحدات قديمة لصنف آخر.
                _unitsLoadFailed = true;
                Log.Error("تعذر تحميل وحدات المنتج {ProductId}: {Error}", productId, result.Error);
                clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل وحدات المنتج");
            }
        }
        catch (Exception ex)
        {
            // الوحدات المعروضة قد تخصّ صنفاً آخر ⇒ لا يُسمح بالاختيار من عرض قديم (RULE-N153).
            _unitsLoadFailed = true;
            Log.Error(ex, "خطأ أثناء تحميل وحدات المنتج {ProductId}", productId);
            clsDialogs.Error("حدث خطأ في تحميل وحدات المنتج. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            Cursor = dgvUnits.Cursor = Cursors.Default;
            _UpdateButtonsState();
        }
    }

    private static DataTable _CreateUnitsTable()
    {
        var table = new DataTable();
        table.Columns.Add("UnitId", typeof(int));
        table.Columns.Add("UnitName", typeof(string));
        table.Columns.Add("Barcode", typeof(string));
        table.Columns.Add("ConversionFactor", typeof(decimal));
        table.Columns.Add("Available", typeof(decimal));
        table.Columns.Add("SalePrice", typeof(decimal));
        table.Columns.Add("WholesalePrice", typeof(decimal));
        return table;
    }

    private void _ClearUnits()
    {
        _units.Clear();
        dgvUnits.DataSource = null;
        _unitsProductId = 0;
        _unitsLoadFailed = false;
        _UpdateSelectedProductLabel();
        lblNoUnits.Visible = false;
        _UpdateButtonsState();
    }

    private int _CurrentProductId()
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not DataRowView row) return 0;
        if (row["Id"] == DBNull.Value) return 0;

        return Convert.ToInt32(row["Id"]);
    }

    private string _CurrentProductName()
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not DataRowView row) return string.Empty;

        return row["Name"] as string ?? string.Empty;
    }

    /// <summary>
    /// البيت الواحد لنص الترويسة «المنتج المحدد» (<c>RULE-N169</c>…<c>RULE-N172</c>):
    /// بلا مخزن و<see cref="ShowWarehouseWarning"/> مُفعَّل يُعرض تحذير
    /// <see cref="WarehouseMessageHelper.SelectWarehouseFirstMessage"/>؛ وبلا مخزن والتحذير مُكتَّم
    /// (مثل شاشة الطبقات) يُعرض الاسم والمتاح صفراً؛ وبمخزن وصنف محدد يُعرض الاسم + المتاح تفكيكاً
    /// هرمياً + الكمية الرقمية معاً. تُستدعى من كل مسارات التحديث (التحميل · اختيار سطر · مسح الوحدات)
    /// فلا تُكرَّر صياغة النص في الشاشة.
    /// </summary>
    private void _UpdateSelectedProductLabel()
    {
        if (WarehouseId <= 0 && ShowWarehouseWarning)
        {
            lblSelectedProduct.Text = WarehouseMessageHelper.SelectWarehouseFirstMessage;
            return;
        }

        int productId = _CurrentProductId();
        if (productId <= 0)
        {
            lblSelectedProduct.Text = "المنتج المحدد: لم يتم الاختيار";
            return;
        }

        if (WarehouseId <= 0)
        {
            lblSelectedProduct.Text = $"المنتج المحدد: {_CurrentProductName()} — المتاح: 0";
            return;
        }

        decimal baseAvailable = _GetBaseAvailable(productId);

        lblSelectedProduct.Text =
            $"المنتج المحدد: {_CurrentProductName()} — المتاح: {QuantityBreakdownHelper.Describe(_units, baseAvailable)} ({clsFormat.Quantity(baseAvailable)})";
    }

    private decimal _GetAvailableForUnit(ProductUnitDto unit)
        => unit.ConversionFactor > 0
            ? _GetBaseAvailable(unit.ProductId) / unit.ConversionFactor
            : 0m;

    // ── البحث ────────────────────────────────────────────────────────────────
    private void txtSearch_TextChanged(object sender, EventArgs e) => _ApplyFilter();

    /// <summary>
    /// التصفية الفورية (RULE-N59) + عدّ النتائج (RULE-N61) + آلة حالة «مسح التصفية» (RULE-N148).
    /// لا تُعيد التحميل ولا تلمس التحديد — تعمل على <see cref="_productsView"/> القائم.
    /// </summary>
    private void _ApplyFilter()
    {
        _UpdateClearFiltersState();

        if (_productsView == null) return;

        string search = txtSearch.Text.Trim();

        if (string.IsNullOrEmpty(search))
        {
            _productsView.RowFilter = string.Empty;
        }
        else
        {
            // RULE-N24/RULE-N60: قيمة البحث تُهرَّب عبر RowFilterHelper — لا إدراج خام.
            _productsView.RowFilter = RowFilterHelper.Like("Name", search)
                + " OR " + RowFilterHelper.Like("CategoryName", search);
        }

        lblRecordsCount.Text = $"النتائج: {clsFormat.Number(_productsView.Count)}";
        lblNoData.Visible = _productsView.Count == 0;
    }

    /// <summary>آلة حالة «مسح التصفية» الواحدة (RULE-N148): مفعّل فقط عند وجود تصفية نشطة.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled = !string.IsNullOrWhiteSpace(txtSearch.Text);
    }

    /// <summary>
    /// «مسح التصفية» يمسح أداة التصفية وحدها ثم يُعيد التصفية فوراً (RULE-N148):
    /// بلا إعادة تحميل للبيانات وبلا تغيير للسطر المحدد — الاحترام الكامل لباقي حالة الشاشة.
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        if (txtSearch.TextLength == 0) return;

        txtSearch.Clear();   // TextChanged ⇒ _ApplyFilter (تصفية فورية بلا تحميل)
        txtSearch.Focus();
    }

    private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        try
        {
            await _AdvanceToUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء الانتقال إلى وحدات المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    // ── أحداث شبكة المنتجات ──────────────────────────────────────────────────
    private async void dgvProducts_SelectionChanged(object sender, EventArgs e)
    {
        if (_loadingProducts) return;

        try
        {
            await _RefreshUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل وحدات المنتج");
            clsDialogs.Error("حدث خطأ في تحميل وحدات المنتج. يرجى المحاولة مرة أخرى.");
        }
    }

    private async void dgvProducts_DoubleClick(object sender, EventArgs e)
    {
        try
        {
            await _AdvanceToUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء الانتقال إلى وحدات المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    private async void dgvProducts_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        try
        {
            await _AdvanceToUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء الانتقال إلى وحدات المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>الانتقال من شبكة المنتجات إلى شبكة الوحدات — أو الإغلاق مباشرة إن لم توجد وحدات.</summary>
    private async Task _AdvanceToUnitsAsync()
    {
        if (_CurrentProductId() <= 0) return;

        await _RefreshUnitsAsync();

        // ننتظر دورة رسائل واحدة حتى تنتهي معالجة Enter الحالية (WireEnterAsTab) قبل نقل التركيز
        await Task.Yield();

        if (_unitsLoadFailed) return;

        if (_units.Count > 0 && dgvUnits.Rows.Count > 0)
        {
            if (dgvUnits.CurrentCell == null)
            {
                int targetCol = dgvUnits.Columns.Contains("colUnitName") ? dgvUnits.Columns["colUnitName"]!.Index : 0;
                dgvUnits.CurrentCell = dgvUnits.Rows[0].Cells[targetCol];
            }

            dgvUnits.Focus();
            return;
        }

        // لا توجد وحدات لهذا الصنف — الرجوع للسلوك السابق (اختيار المنتج فقط)
        _CommitProduct(null);
    }

    // ── أحداث شبكة الوحدات ───────────────────────────────────────────────────
    private async void dgvUnits_DoubleClick(object sender, EventArgs e)
    {
        try
        {
            await _CommitFromUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار وحدة المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    private async void dgvUnits_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = true;
        e.SuppressKeyPress = true;

        try
        {
            await _CommitFromUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار وحدة المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    private async void btnSelect_Click(object sender, EventArgs e)
    {
        try
        {
            await _CommitFromUnitsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اختيار المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
    }

    /// <summary>اختيار الوحدة الحالية في شبكة الوحدات والتأكيد.</summary>
    private async Task _CommitFromUnitsAsync()
    {
        if (_CurrentProductId() <= 0) return;

        await _RefreshUnitsAsync();

        if (_unitsLoadFailed) return;

        if (_units.Count == 0)
        {
            // الرجوع للسلوك السابق — اختيار المنتج بدون وحدة
            _CommitProduct(null);
            return;
        }

        if (dgvUnits.CurrentRow?.DataBoundItem is not DataRowView row) return;

        int unitId = row["UnitId"] == DBNull.Value ? 0 : Convert.ToInt32(row["UnitId"]);
        var unit = _units.FirstOrDefault(u => u.Id == unitId);

        if (unit == null) return;

        if (ConfirmZeroStock && WarehouseId > 0 && _GetAvailableForUnit(unit) <= 0)
        {
            // قرار المالك (2026-11-23): لا حجب صامت — تحقّق «نعم/لا» والافتراضي «لا».
            var proceed = clsDialogs.Confirm(
                $"لا توجد كمية متاحة من وحدة «{QuantityBreakdownHelper.UnitDisplayName(unit)}» في المخزن المحدد.{Environment.NewLine}هل تريد المتابعة على أي حال؟",
                "تأكيد الكمية المتاحة");

            if (!proceed) return;
        }

        _CommitProduct(unit);
    }

    private void _CommitProduct(ProductUnitDto? unit)
    {
        int id = _CurrentProductId();
        if (id <= 0) return;

        // الصنف الحقيقي من الخدمة — لا DTO مصطنع من الشبكة يصفّر التصنيف والحد الأدنى وحالة التنشيط.
        if (!_productsById.TryGetValue(id, out var product)) return;

        SelectedProduct = product;
        SelectedUnit = unit;
        DataBack?.Invoke(this, new ProductSelectionData(product, unit));   // RULE-N268 — الكائن المحمَّل كاملاً + الوحدة المختارة قبل الإغلاق

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── Context Menu (RULE-N23) ───────────────────────────────────────────────

    /// <summary>
    /// «اختيار» من قائمة السياق تستدعي نفس زر «اختيار» (نفس مسار النقر المزدوج/Enter)
    /// ولا تُنفَّذ إن كان الزر معطّلاً — بلا أي منطق مكرر (RULE-N23).
    /// </summary>
    private void cmsSelect_Click(object sender, EventArgs e)
    {
        if (btnSelect.Enabled) btnSelect.PerformClick();
    }

    /// <summary>«تحديث» من قائمة السياق تستدعي نفس معالج F5 الموجود في الشاشة (RULE-N23/RULE-N47).</summary>
    private void cmsRefresh_Click(object sender, EventArgs e) => _LoadProducts();

    /// <summary>تُلغى القائمة عند عدم وجود سطر محدد في شبكة المنتجات (RULE-N23).</summary>
    private void cmsRows_Opening(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is not DataRowView)
        {
            e.Cancel = true;
            return;
        }

        cmsSelect.Enabled = btnSelect.Enabled;
    }
}
