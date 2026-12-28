using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common.Enums;
using SalesSystem.Common.Helpers;
using SalesSystem.DTO;
using SalesSystem.DTO.Requests;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using Serilog;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// استيراد الأرصدة الافتتاحية من Excel — شاشة مستقلة عن استيراد الأصناف:
/// اختيار المخزن والفلتر ← تنزيل ملف Excel مُعبّأ بالأصناف المطابقة ووحداتها ← تعبئة الكميات ←
/// استيراد الملف وبناء المعاينة (تحقق عربي) ← ترحيل مستند تسوية «Opening» واحد للمخزن المختار.
/// <para>
/// الشاشة تعمل عبر العقود المكتبية القائمة فقط (<see cref="IProductDesktopService"/> ·
/// <see cref="ICategoryDesktopService"/> · <see cref="IWarehouseDesktopService"/> ·
/// <see cref="IInventoryAdjustmentDesktopService"/>) في وضعي Mock/Real بلا لمس الباك-إند.
/// </para>
/// <para>
/// الثيم والتنقل والحقول المطلوبة وتنسيق الأعمدة وتنسيق قوالب Excel كلها من بيوتها الواحدة
/// (<c>RULE-N169…N172</c>). أي فشل في إضافة سطر أو ترحيل المستند يُلغي المسودة بهدوء فلا أثر جزئي
/// (<c>RULE-N209</c>/<c>RULE-N213</c>/<c>RULE-N225</c>).
/// </para>
/// </summary>
public partial class frmImportOpeningStockExcel : Form
{
    // ── الحالة ──────────────────────────────────────────────────────

    private readonly IServiceProvider _serviceProvider;
    private readonly DataTable _dtPreview = new();

    private List<ProductDto> _products = new();
    private readonly Dictionary<int, ProductDto> _productsById = new();
    private List<CategoryDto> _categories = new();

    /// <summary>كاش وحدات الأصناف: <c>ProductId</c> ⇒ وحداته.</summary>
    private readonly Dictionary<int, List<ProductUnitDto>> _productUnitsCache = new();

    /// <summary>رصيد المخزن المختار لكل صنف (بالوحدة الأساسية) — مصدر حكم «له رصيد حالي».</summary>
    private readonly Dictionary<int, decimal> _currentStockByProduct = new();
    private int _cachedStockWarehouseId = -1;

    /// <summary>اسم المخزن المكتوب في صف عنوان ملف Excel المستورد (لتنبيه اختلاف المخزن قبل الترحيل).</summary>
    private string? _fileWarehouseName;

    /// <summary>حارس إعادة الدخول أثناء العمليات غير المتزامنة (RULE-N25).</summary>
    private bool _isBusy;

    /// <summary>يمنع معالجات التصفية من إعادة الحساب أثناء التعبئة البرمجية للكومبوهات.</summary>
    private bool _suppressFilterEvents;

    private ICategoryDesktopService CategoryService => _serviceProvider.GetRequiredService<ICategoryDesktopService>();
    private IUnitDesktopService UnitService => _serviceProvider.GetRequiredService<IUnitDesktopService>();
    private IProductDesktopService ProductService => _serviceProvider.GetRequiredService<IProductDesktopService>();
    private IWarehouseDesktopService WarehouseService => _serviceProvider.GetRequiredService<IWarehouseDesktopService>();
    private IInventoryAdjustmentDesktopService AdjustmentService => _serviceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>();

    // ── قالب Excel (أعمدة ثابتة) ────────────────────────────────────

    private const int TemplateTitleRow = 1;
    private const int TemplateHeaderRow = 2;
    private const int TemplateFirstDataRow = 3;
    private const int MaxHeaderSearchRows = 10;

    /// <summary>رؤوس قالب الأرصدة الافتتاحية الـ12 بالترتيب الرسمي (أول عمودين مخفيان).</summary>
    private static readonly string[] TemplateHeaders =
    {
        "كود الصنف",
        "كود الوحدة",
        "اسم الصنف",
        "التصنيف",
        "الوحدة",
        "باركود الوحدة",
        "معامل التحويل",
        "الصنف ينتهي؟",
        "الرصيد الحالي (أساسي)",
        "الكمية الافتتاحية",
        "تكلفة الوحدة",
        "تاريخ الانتهاء"
    };

    private const int ColProductId = 1;
    private const int ColProductUnitId = 2;
    private const int ColProductName = 3;
    private const int ColCategory = 4;
    private const int ColUnit = 5;
    private const int ColBarcode = 6;
    private const int ColFactor = 7;
    private const int ColTrackExpiry = 8;
    private const int ColCurrentStock = 9;
    private const int ColOpeningQty = 10;
    private const int ColUnitCost = 11;
    private const int ColExpiryDate = 12;

    /// <summary>
    /// خريطة رؤوس ملف الاستيراد: اسم الرأس (العربي الرسمي أو بديل بسيط) ← مفتاح الحقل الداخلي.
    /// القراءة بالاسم لا بالترتيب، والمقارنة بلا حساسية لحالة الأحرف بعد Trim.
    /// </summary>
    private static readonly Dictionary<string, string> ImportHeaderAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["كود الصنف"] = "ProductId",
        ["ProductId"] = "ProductId",
        ["Product Id"] = "ProductId",

        ["كود الوحدة"] = "ProductUnitId",
        ["ProductUnitId"] = "ProductUnitId",
        ["Product Unit Id"] = "ProductUnitId",

        ["اسم الصنف"] = "Name",
        ["اسم المنتج"] = "Name",
        ["Product Name"] = "Name",

        ["الكمية الافتتاحية"] = "Qty",
        ["رصيد افتتاحي"] = "Qty",
        ["Opening Qty"] = "Qty",

        ["تكلفة الوحدة"] = "UnitCost",
        ["سعر التكلفة"] = "UnitCost",
        ["Unit Cost"] = "UnitCost",

        ["تاريخ الانتهاء"] = "ExpiryDate",
        ["الانتهاء"] = "ExpiryDate",
        ["Expiry Date"] = "ExpiryDate"
    };

    /// <summary>الرؤوس الإلزامية لملف الأرصدة الافتتاحية (مفتاح الحقل ← التسمية العربية).</summary>
    private static readonly (string Field, string Label)[] RequiredImportHeaders =
    {
        ("ProductId", "كود الصنف"),
        ("ProductUnitId", "كود الوحدة"),
        ("Name", "اسم الصنف"),
        ("Qty", "الكمية الافتتاحية"),
        ("UnitCost", "تكلفة الوحدة"),
        ("ExpiryDate", "تاريخ الانتهاء")
    };

    /// <summary>صف واحد في قالب التنزيل: (صنف × وحدة) مع بيانات العرض المملوءة مسبقاً.</summary>
    private sealed record TemplateRow(
        int ProductId,
        int ProductUnitId,
        string ProductName,
        string CategoryName,
        string UnitName,
        string? Barcode,
        decimal Factor,
        bool TrackExpiry,
        decimal CurrentStock,
        decimal UnitCost);

    // ── المنشئات ────────────────────────────────────────────────────

    /// <summary>منشئ التصميم — يستخدمه مصمم Visual Studio فقط (بلا خدمات DI).</summary>
    private frmImportOpeningStockExcel()
    {
        InitializeComponent();
    }

    public frmImportOpeningStockExcel(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
        _SetupGrid();

        // RULE-N40…RULE-N47 — كل الستة من KeyboardHelper (RULE-N95)
        // RULE-N191 — Enter داخل كتلة التصفية يمشي بترتيب العرض ثم يُركّز الزر الأساسي بلا تنفيذ.
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 — الحقل النشط
        KeyboardHelper.WireArrowNavigation(this);                                  // RULE-N45 — أسهم RTL
        KeyboardHelper.WireButtonDisabledVisual(                                    // RULE-N43
            btnDownloadTemplate, btnSelectFile, btnPost, btnClose, btnClearFilters);
        KeyboardHelper.WireGlobalShortcuts(this,                                    // RULE-N47
            (Keys.F5, () => { if (btnDownloadTemplate.Enabled) btnDownloadTemplate.PerformClick(); }
        ),
            (Keys.F4, () => { if (btnPost.Enabled) btnPost.PerformClick(); }
        ),
            (Keys.Escape, () => { if (btnClose.Enabled) btnClose.PerformClick(); }
        ));

        // RULE-N147 — Enter = الزر الأساسي للوضع الحالي (يُقرأ عند كل ضغطة لا مرة واحدة)
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً (أيقونة ✗ + ومضة رفض).
        // ترتيب الاستدعاء ملزم: يأتي **بعد** WireFocusHighlight أعلاه و**قبل** GreenThemeHelper.Apply في ApplyUiTheme أدناه.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(cmbWarehouse, "يرجى اختيار المخزن"));

        // RULE-N63 — يتبنّى زر btnToggleFilters المُعلَن في المصمّم ويحفظ حالته في SystemSettings.
        FilterPanelHelper.Attach(this, _serviceProvider);

        // RULE-N25 — لا إغلاق للشاشة أثناء عملية جارية (الأزرار معطّلة أيضاً).
        FormClosing += frmImportOpeningStockExcel_FormClosing;

        _UpdateModeHeader();
        _UpdateSummary();
        _RefreshProductFilter();
        _ApplyGridColors();
        ApplyUiTheme(); // RULE-N50
    }

    // ── Enter = الزر الأساسي للوضع (RULE-N147) ─────────────────────────────────

    /// <summary>
    /// الزر الأساسي للوضع الحالي — شاشة معالج (Wizard) فلا يجوز ترحيل مستند بالخطأ:
    /// <list type="bullet">
    /// <item>قبل وجود صفوف معاينة ⇒ «تنزيل ملف الأرصدة الافتتاحية» — الخطوة التالية الطبيعية وبلا كتابة بيانات.</item>
    /// <item>بعد ظهور المعاينة ⇒ <c>null</c>: زر «حفظ وترحيل» يكتب بيانات ولا يُربط بـ<c>Enter</c> أبداً.</item>
    /// <item>شبكة المعاينة في التركيز ⇒ <c>null</c> دائماً (حماية إضافية).</item>
    /// </list>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvPreview.ContainsFocus || dgvPreview.IsCurrentCellInEditMode) return null;
        if (_dtPreview.Rows.Count > 0) return null;
        return btnDownloadTemplate;
    }

    /// <summary>يزامن <see cref="Form.AcceptButton"/> مع الزر الأساسي للوضع الحالي (RULE-N147).</summary>
    private void _SyncPrimaryAction()
    {
        if (IsDisposed || Disposing) return;
        AcceptButton = _PrimaryActionButton();
    }

    // ── حالة الانشغال والأزرار ─────────────────────────────────────────────────

    /// <summary>حالة الانشغال الواحدة: تمنع إعادة الدخول وتضبط المؤشر وتفعيل الأزرار (RULE-N25).</summary>
    private void _SetBusy(bool busy)
    {
        _isBusy = busy;
        if (IsDisposed || Disposing) return;

        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        _UpdateButtonsState();
    }

    /// <summary>المكان الوحيد لتعيين تفعيل أزرار الشاشة — لا تعيين متفرّق داخل المعالجات (RULE-N43).</summary>
    private void _UpdateButtonsState()
    {
        if (IsDisposed || Disposing) return;

        int validCount = 0;
        int errorCount = 0;
        foreach (DataRow row in _dtPreview.Rows)
        {
            if (row["IsValid"] is true) validCount++;
            else errorCount++;
        }

        bool hasWarehouse = _SelectedWarehouseId != 0;

        // RULE-N169 — حالة مربع «افتراضي» وقائمة المخزن معاً عبر البيت الواحد DefaultSelectionHelper.
        DefaultSelectionHelper.ApplyToggleEnabled(chkDefaultWarehouse, cmbWarehouse, !_isBusy);
        btnDownloadTemplate.Enabled = !_isBusy;
        btnSelectFile.Enabled = !_isBusy;
        btnPost.Enabled = !_isBusy && hasWarehouse && validCount > 0 && errorCount == 0;
        btnClose.Enabled = !_isBusy;
        btnClearFilters.Enabled = !_isBusy && _IsFilterActive();

        _SyncPrimaryAction();
    }

    // ── الشبكة ────────────────────────────────────────────────────────────────

    /// <summary>
    /// جدول المعاينة وأسماء أعمدته تطابق <c>DataPropertyName</c> في المصمّم (RULE-N145)؛
    /// الأعمدة الدائمة معلنة في <c>frmImportOpeningStockExcel.Designer.cs</c> بلا إنشاء وقت تشغيل.
    /// </summary>
    private void _SetupGrid()
    {
        dgvPreview.AutoGenerateColumns = false;

        _dtPreview.Columns.Add("Status", typeof(string));
        _dtPreview.Columns.Add("RowNo", typeof(int));
        _dtPreview.Columns.Add("Name", typeof(string));
        _dtPreview.Columns.Add("Category", typeof(string));
        _dtPreview.Columns.Add("Unit", typeof(string));
        _dtPreview.Columns.Add("Factor", typeof(decimal));
        _dtPreview.Columns.Add("Qty", typeof(decimal));
        _dtPreview.Columns.Add("BaseQty", typeof(decimal));
        _dtPreview.Columns.Add("UnitCost", typeof(decimal));
        _dtPreview.Columns.Add("LineTotal", typeof(decimal));
        _dtPreview.Columns.Add("ExpiryDate", typeof(DateTime));
        _dtPreview.Columns.Add("CurrentStock", typeof(decimal));
        _dtPreview.Columns.Add("Message", typeof(string));
        _dtPreview.Columns.Add("ProductId", typeof(int));        // يُعرض في الشبكة بعمود «رقم الصنف» (colProductId المُعلَن في المصمّم)
        _dtPreview.Columns.Add("ProductUnitId", typeof(int));    // داخلي — لا عمود في الشبكة
        _dtPreview.Columns.Add("IsValid", typeof(bool));

        dgvPreview.DataSource = _dtPreview.DefaultView;

        // RULE-N147 — الزر الأساسي يتبع التركيز: فرع «شبكة المعاينة في التركيز ⇒ لا إجراء أساسي».
        dgvPreview.Enter += (_, _) => _SyncPrimaryAction();
        dgvPreview.Leave += (_, _) => _SyncPrimaryAction();

        // تلميح «الملاحظة»: رسائل الرفض أطول من عمود الشبكة فتُقصّ — التلميح يعرض النص الكامل ولخلية «الملاحظة» وحدها.
        dgvPreview.CellToolTipTextNeeded += dgvPreview_CellToolTipTextNeeded;
    }

    /// <summary>يعرض نص خلية «الملاحظة» كاملاً في التلميح (ولخلية «الملاحظة» فقط — بقية الخلايا على سلوكها التلقائي).</summary>
    private void dgvPreview_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvPreview.Columns[e.ColumnIndex].Name != "colMessage") return;
        e.ToolTipText = dgvPreview.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? string.Empty;
    }

    // ── التحميل ────────────────────────────────────────────────────────────────

    private async void frmImportOpeningStockExcel_Load(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        bool lookupsLoaded = false;
        _SetBusy(true);
        try
        {
            if (!await _LoadLookupsAsync()) return;

            _RefreshProductFilter();
            _UpdateModeHeader();
            lookupsLoaded = true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل شاشة استيراد الأرصدة الافتتاحية من Excel");
            clsDialogs.Error("تعذر تحميل بيانات الشاشة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }

        // TASK-075 (قرار المالك 2026-12-23) — المخزن الافتراضي يُختار تلقائياً عند التحميل:
        // يُستدعى معالج اختيار المخزن نفسه بعد رفع راية الانشغال فيُحمَّل رصيد المخزن وتُحدَّث
        // التصفية والملخص كما لو اختاره المستخدم — بلا نسخ منطقه (RULE-N172).
        if (lookupsLoaded && !IsDisposed && !Disposing)
            cmbWarehouse_SelectedIndexChanged(cmbWarehouse, EventArgs.Empty);
    }

    /// <summary>
    /// تحميل التصنيفات النشطة والمخازن النشطة والأصناف النشطة عبر العقود المكتبية فقط، وملء الكومبوهات.
    /// يُرجع <c>false</c> عند فشل أي تحميل (مع رسالة عربية) فلا تُفتح الشاشة بدلائل ناقصة.
    /// </summary>
    private async Task<bool> _LoadLookupsAsync()
    {
        var categoryRes = await CategoryService.GetAllAsync();
        var warehouseRes = await WarehouseService.GetAllAsync();
        var productRes = await ProductService.GetAllAsync(includeInactive: false);

        if (!categoryRes.IsSuccess || categoryRes.Value is null ||
            !warehouseRes.IsSuccess || warehouseRes.Value is null ||
            !productRes.IsSuccess || productRes.Value is null)
        {
            Log.Warning("تعذر تحميل دلائل شاشة الأرصدة الافتتاحية: التصنيفات={CategoryError} المخازن={WarehouseError} الأصناف={ProductError}",
                categoryRes.Error, warehouseRes.Error, productRes.Error);
            clsDialogs.Error("تعذر تحميل المخازن والتصنيفات والأصناف. يرجى إعادة المحاولة.");
            return false;
        }

        _suppressFilterEvents = true;
        try
        {
            _categories = categoryRes.Value.ToList();

            // TASK-075 (قرار المالك 2026-12-23): لا عنصر نائب — القائمة تعرض المخازن النشطة فقط بلا صفر،
            // ويُختار المخزن الافتراضي تلقائياً ويُربط مربع «افتراضي» عبر البيت الواحد DefaultSelectionHelper
            // (RULE-N169…RULE-N172).
            await DefaultSelectionHelper.BindWarehouseDefaultToggleAsync(
                _serviceProvider, chkDefaultWarehouse, cmbWarehouse,
                warehouseRes.Value.Where(w => w.IsActive).ToList(), isNewDocument: true);

            var categoryList = new List<CategoryDto> { new(0, "— كل التصنيفات —", null, true) };
            categoryList.AddRange(_categories);
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";
            cmbCategory.DataSource = categoryList;
            cmbCategory.SelectedIndex = 0;

            _products = productRes.Value.ToList();
            _productsById.Clear();
            foreach (var product in _products)
                _productsById[product.Id] = product;
        }
        finally
        {
            _suppressFilterEvents = false;
        }

        return true;
    }

    // ── المخزن والرصيد الحالي ──────────────────────────────────────────────────

    private short _SelectedWarehouseId
        => cmbWarehouse.SelectedValue is short id ? id : (short)0;

    private string _SelectedWarehouseName
        => cmbWarehouse.SelectedItem is WarehouseOption warehouse ? warehouse.Name : "مخزن";

    private async void cmbWarehouse_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressFilterEvents || _isBusy) return;

        short warehouseId = _SelectedWarehouseId;

        if (warehouseId == 0)
        {
            _cachedStockWarehouseId = -1;
            _currentStockByProduct.Clear();
            _RefreshProductFilter();
            _UpdateModeHeader();
            return;
        }

        _SetBusy(true);
        try
        {
            // المعاينة المبنية لمخزن آخر لم تعد صالحة (حكم «له رصيد حالي» يخص المخزن المختار).
            if (_dtPreview.Rows.Count > 0)
            {
                _ClearPreview(clearPath: true);
                clsDialogs.Info("تم تغيير المخزن — أعد استيراد ملف الأرصدة الافتتاحية للمخزن الجديد.");
            }

            if (!await _LoadStockForWarehouseAsync(warehouseId))
            {
                clsDialogs.Warning("تعذر تحميل أرصدة المخزن المختار — قد لا تُستبعد الأصناف التي لها رصيد.");
            }

            _RefreshProductFilter();
            _UpdateModeHeader();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تحميل أرصدة المخزن المختار في شاشة الأرصدة الافتتاحية");
            clsDialogs.Error("تعذر تحميل أرصدة المخزن المختار. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }
    }

    /// <summary>
    /// تحميل رصيد مخزن واحد إلى الكاش (<c>ProductId</c> ⇒ الكمية بالوحدة الأساسية).
    /// لا يلمس حالة الانشغال — المستدعي يدير <see cref="_SetBusy"/> وحده.
    /// </summary>
    private async Task<bool> _LoadStockForWarehouseAsync(short warehouseId, bool force = false)
    {
        if (!force && _cachedStockWarehouseId == warehouseId) return true;

        var stockRes = await WarehouseService.GetStockAsync(warehouseId);
        if (!stockRes.IsSuccess || stockRes.Value is null)
        {
            Log.Warning("تعذر تحميل رصيد المخزن {WarehouseId}: {Error}", warehouseId, stockRes.Error);

            // Minor #3 — لا يبقى رصيد مخزن سابق في الكاش بعد فشل التحميل (حكم «له رصيد حالي» يعتمد عليه).
            _currentStockByProduct.Clear();
            _cachedStockWarehouseId = -1;
            return false;
        }

        _currentStockByProduct.Clear();
        foreach (var stock in stockRes.Value)
        {
            if (_currentStockByProduct.TryGetValue(stock.ProductId, out decimal existing))
                _currentStockByProduct[stock.ProductId] = existing + stock.Quantity;
            else
                _currentStockByProduct[stock.ProductId] = stock.Quantity;
        }

        _cachedStockWarehouseId = warehouseId;
        return true;
    }

    /// <summary>
    /// جدار الحماية الثاني (قرار المالك 2026-12-23 — TASK-075): لا يُنفَّذ أي إجراء يحتاج مخزناً
    /// بلا مخزن محدد — التحذير العربي والتركيز على <c>cmbWarehouse</c> من البيت الواحد
    /// <see cref="DefaultSelectionHelper.EnsureWarehouseSelected"/>، وتغذية الحقل المطلوب من
    /// <see cref="RequiredFieldHelper"/> (RULE-N180…N183).
    /// </summary>
    private bool _ValidateWarehouseSelected()
    {
        if (DefaultSelectionHelper.EnsureWarehouseSelected(cmbWarehouse)) return true;

        RequiredFieldHelper.Validate(this);
        return false;
    }

    // ── التصفية وعدّ الأصناف المطابقة ──────────────────────────────────────────

    private int _SelectedCategoryId
        => cmbCategory.SelectedValue is int id ? id : 0;

    private bool _IsFilterActive()
        => !string.IsNullOrWhiteSpace(txtFilterValue.Text)
           || _SelectedCategoryId != 0
           || !chkExcludeStocked.Checked;

    private void _Filter_Changed(object? sender, EventArgs e)
    {
        if (_suppressFilterEvents) return;
        _RefreshProductFilter();
    }

    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        _suppressFilterEvents = true;
        try
        {
            txtFilterValue.Clear();
            cmbCategory.SelectedIndex = 0;
            chkExcludeStocked.Checked = true;
        }
        finally
        {
            _suppressFilterEvents = false;
        }

        _RefreshProductFilter();
    }

    private void _RefreshProductFilter()
    {
        if (IsDisposed || Disposing) return;

        var matched = _GetFilteredProducts();
        lblMatchCount.Text = $"الأصناف المطابقة: {clsFormat.Number(matched.Count)}";

        _UpdateButtonsState();
    }

    /// <summary>
    /// الأصناف النشطة المطابقة لتصفية الشاشة (التصنيف · البحث بالاسم أو الباركود · استبعاد ما له رصيد).
    /// </summary>
    private List<ProductDto> _GetFilteredProducts()
    {
        int categoryId = _SelectedCategoryId;
        string text = txtFilterValue.Text.Trim();
        bool excludeStocked = chkExcludeStocked.Checked;
        short warehouseId = _SelectedWarehouseId;

        return _products.Where(product =>
        {
            if (!product.IsActive) return false;
            if (categoryId != 0 && product.CategoryId != categoryId) return false;

            if (text.Length > 0)
            {
                // البحث المباشر يشمل اسم الصنف أو الباركود معاً (L-07)
                bool matches =
                    (product.Name ?? string.Empty).Contains(text, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrEmpty(product.Barcode) && product.Barcode.Contains(text, StringComparison.OrdinalIgnoreCase));

                if (!matches) return false;
            }

            if (excludeStocked && warehouseId != 0 &&
                _currentStockByProduct.TryGetValue(product.Id, out decimal stock) && stock > 0m)
                return false;

            return true;
        }).ToList();
    }

    // ── تنزيل ملف الأرصدة الافتتاحية ───────────────────────────────────────────

    private async void btnDownloadTemplate_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        if (!_ValidateWarehouseSelected()) return;

        short warehouseId = _SelectedWarehouseId;

        _SetBusy(true);
        try
        {
            if (!await _LoadStockForWarehouseAsync(warehouseId))
            {
                clsDialogs.Error("تعذر تحميل أرصدة المخزن المختار — لا يمكن بناء ملف الأرصدة الافتتاحية الآن.");
                return;
            }

            var (rowsLoaded, rows, skippedNoUnit) = await _BuildTemplateRowsAsync();
            if (!rowsLoaded)
            {
                // Minor #4 — فشل خدمة الوحدات ≠ «صنف بلا وحدات»: تُجهَض العملية بلا إعلان تخطي مضلّل.
                clsDialogs.Error("تعذر تحميل وحدات الأصناف من الخدمة — لم يُنشأ الملف. يرجى إعادة المحاولة.");
                return;
            }

            if (rows.Count == 0)
            {
                clsDialogs.Warning(
                    "لا توجد أصناف مطابقة للتصفية الحالية لها وحدات مسجّلة — عدّل المخزن أو التصفية ثم أعد المحاولة.",
                    "لا أصناف مطابقة");
                return;
            }

            string warehouseName = _SelectedWarehouseName;
            string suggestedFileName =
                $"أرصدة_افتتاحية_{FileHelper.SanitizeFileName(warehouseName)}_{DateTime.Now:yyyyMMdd}.xlsx";

            string? filePath = null;
            Cursor = Cursors.Default;
            using (var sfd = new SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                FileName = suggestedFileName,
                Title = "حفظ ملف الأرصدة الافتتاحية"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK) filePath = sfd.FileName;
            }

            if (filePath is null) return;
            Cursor = Cursors.WaitCursor;

            // قائمتا التصنيفات والوحدات المسجلة لورقة «القيم المتاحة» — فشل التحميل لا يفشل تنزيل القالب.
            var (categoryNames, unitNames) = await _LoadAllowedLookupNamesAsync();

            _WriteTemplateWorkbook(filePath, rows, warehouseName, categoryNames, unitNames);

            clsDialogs.Success(
                skippedNoUnit > 0
                    ? $"تم حفظ ملف الأرصدة الافتتاحية ({clsFormat.Number(rows.Count)} صفاً). تم تخطي {clsFormat.Number(skippedNoUnit)} صنفاً بلا وحدات مسجّلة."
                    : $"تم حفظ ملف الأرصدة الافتتاحية ({clsFormat.Number(rows.Count)} صفاً).");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء تنزيل ملف الأرصدة الافتتاحية");
            clsDialogs.Error("تعذر حفظ ملف الأرصدة الافتتاحية. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }
    }

    /// <summary>
    /// بناء صفوف القالب = (كل صنف مطابق × كل وحداته)؛ صنف بلا وحدات مسجّلة يُتخطّى ويُسجَّل تحذيره.
    /// <para>
    /// Minor #4 — فشل خدمة الوحدات لأي صنف يُجهِض بناء القالب كله (<c>Success = false</c>) فلا يُعلن
    /// «تم تخطي صنف بلا وحدات» على عطل خدمة؛ والتخطي يبقى للنجاح بقائمة وحدات فارغة فعلاً.
    /// </para>
    /// </summary>
    private async Task<(bool Success, List<TemplateRow> Rows, int SkippedNoUnit)> _BuildTemplateRowsAsync()
    {
        var rows = new List<TemplateRow>();
        int skipped = 0;

        foreach (var product in _GetFilteredProducts())
        {
            var (unitsLoaded, units) = await _TryGetUnitsAsync(product.Id);
            if (!unitsLoaded)
            {
                Log.Warning("تعذر بناء قالب الأرصدة الافتتاحية — فشل تحميل وحدات الصنف {ProductId} ({ProductName})",
                    product.Id, product.Name);
                return (false, new List<TemplateRow>(), 0);
            }

            if (units.Count == 0)
            {
                skipped++;
                Log.Warning("تخطي الصنف {ProductId} ({ProductName}) في قالب الأرصدة الافتتاحية — لا توجد وحدات مسجّلة له",
                    product.Id, product.Name);
                continue;
            }

            string categoryName = _categories.FirstOrDefault(c => c.Id == product.CategoryId)?.Name
                                  ?? product.CategoryName
                                  ?? string.Empty;

            decimal currentStock = _currentStockByProduct.TryGetValue(product.Id, out decimal stock) ? stock : 0m;

            foreach (var unit in units)
            {
                rows.Add(new TemplateRow(
                    product.Id,
                    unit.Id,
                    product.Name,
                    categoryName,
                    unit.UnitName ?? string.Empty,
                    unit.Barcode,
                    unit.ConversionFactor,
                    product.TrackExpiry,
                    currentStock,
                    unit.CostPrice));
            }
        }

        return (true, rows, skipped);
    }

    /// <summary>كتابة المصنّف كاملاً: ورقة الأرصدة + ورقة «القيم المتاحة» + ورقة «تعليمات» — التنسيق من البيت الواحد <see cref="ExcelTemplateStyleHelper"/>.</summary>
    private static void _WriteTemplateWorkbook(
        string filePath,
        IReadOnlyList<TemplateRow> rows,
        string warehouseName,
        IReadOnlyList<string> categoryNames,
        IReadOnlyList<string> unitNames)
    {
        using var wb = new XLWorkbook();

        var ws = wb.Worksheets.Add("الأرصدة الافتتاحية");
        ExcelTemplateStyleHelper.ApplySheetDefaults(ws);

        // الصف 1 — العنوان/الشرح المدموج عبر الأعمدة الـ12.
        ExcelTemplateStyleHelper.WriteTitleRow(ws, TemplateTitleRow, TemplateHeaders.Length,
            $"ملف الأرصدة الافتتاحية — المخزن: {warehouseName} · املأ «الكمية الافتتاحية» و«تكلفة الوحدة» وتاريخ الانتهاء (عند اللزوم) ثم استورد الملف — " +
            "لا تعدّل الأعمدة الرمادية/المخفية (كود الصنف وكود الوحدة) ولا الرؤوس · " +
            "راجع ورقة «القيم المتاحة» لمعرفة القواعد والقيم المقبولة لكل عمود");

        // الصف 2 — رؤوس الأعمدة الأخضر + تجميد الصفوف 1–2.
        ExcelTemplateStyleHelper.WriteHeaderRow(ws, TemplateHeaderRow, TemplateHeaders);

        // Minor #6 — الصيغ من البيت الواحد ExcelTemplateStyleHelper بلا نص صيغة حرفي هنا (RULE-N169).
        var numberFormats = new Dictionary<int, string>
        {
            [ColProductId] = ExcelTemplateStyleHelper.IntegerFormat,
            [ColProductUnitId] = ExcelTemplateStyleHelper.IntegerFormat,
            [ColFactor] = ExcelTemplateStyleHelper.FactorFormat,
            [ColCurrentStock] = ExcelTemplateStyleHelper.QuantityFormat,
            [ColOpeningQty] = ExcelTemplateStyleHelper.QuantityFormat,
            [ColUnitCost] = ExcelTemplateStyleHelper.MoneyFormat,
            [ColExpiryDate] = ExcelTemplateStyleHelper.DateFormat
        };

        int rowNo = TemplateFirstDataRow;
        foreach (var row in rows)
        {
            ws.Cell(rowNo, ColProductId).Value = (double)row.ProductId;
            ws.Cell(rowNo, ColProductUnitId).Value = (double)row.ProductUnitId;
            ws.Cell(rowNo, ColProductName).Value = row.ProductName;
            ws.Cell(rowNo, ColCategory).Value = row.CategoryName;
            ws.Cell(rowNo, ColUnit).Value = row.UnitName;
            ws.Cell(rowNo, ColBarcode).Value = row.Barcode ?? string.Empty;
            ws.Cell(rowNo, ColFactor).Value = (double)row.Factor;
            ws.Cell(rowNo, ColTrackExpiry).Value = row.TrackExpiry ? "نعم" : "لا";
            ws.Cell(rowNo, ColCurrentStock).Value = (double)row.CurrentStock;
            // (ColOpeningQty) الكمية الافتتاحية — فارغة للإدخال
            ws.Cell(rowNo, ColUnitCost).Value = (double)row.UnitCost;
            // (ColExpiryDate) تاريخ الانتهاء — فارغ للإدخال
            rowNo++;
        }

        int lastRow = TemplateFirstDataRow + rows.Count - 1;
        ExcelTemplateStyleHelper.ApplyDataArea(ws, TemplateFirstDataRow, lastRow, TemplateHeaders.Length, numberFormats);

        // العمودان الأولان مخفيان (كود الصنف وكود الوحدة) — قارئ الاستيراد يقرأ رؤوسهما بالاسم.
        ws.Column(ColProductId).Hide();
        ws.Column(ColProductUnitId).Hide();

        // ورقة «القيم المتاحة» — بعد ورقة الأرصدة الافتتاحية وقبل «تعليمات» (لا DataValidation هنا:
        // عمود «الصنف ينتهي؟» معبّأ من بيانات الصنف المسجلة ولا يُعدَّل).
        var allowedValuesRows = new List<(string Column, string Required, string AllowedValues, string Example, string Rejects)>
        {
            ("كود الصنف", "مخفي — لا تعدّله", "رقم صحيح يعرّف الصنف من النظام", "101", "تعديل/مسح الكود ⇒ «كود الصنف غير صالح — أعد تنزيل الملف»"),
            ("كود الوحدة", "مخفي — لا تعدّله", "رقم صحيح يعرّف وحدة الصنف من النظام", "205", "تعديل/مسح الكود ⇒ «كود الوحدة غير صالح — أعد تنزيل الملف»"),
            ("اسم الصنف", "معبّأ آلياً — للعرض", "نص من دليل الأصناف", "شاي أحمر 400 جم", "لا تعدّله"),
            ("التصنيف", "معبّأ آلياً — للعرض", "اسم تصنيف الصنف", "مواد غذائية", "لا تعدّله"),
            ("الوحدة", "معبّأ آلياً — للعرض", "اسم وحدة الصنف (القائمة أدناه تضم اسم الوحدة ورمزها)", "كرتونة", "لا تعدّله"),
            ("باركود الوحدة", "معبّأ آلياً — للعرض", "باركود الوحدة أو فراغ", "6901234567890", "لا تعدّله"),
            ("معامل التحويل", "معبّأ آلياً — للعرض", "رقم > 0 من بيانات وحدة الصنف", "12", "لا تعدّله"),
            ("الصنف ينتهي؟", "معبّأ آلياً — للعرض", "«نعم» أو «لا» من بيانات الصنف المسجلة", "نعم", "لا تعدّله — القاعدة تؤخذ من الصنف المسجل"),
            ("الرصيد الحالي (أساسي)", "للعرض فقط", "رقم ≥ 0 — رصيد الصنف في المخزن المختار", "0", "إذا كان > 0 يُرفض الصف (لا رصيد افتتاحي فوق رصيد قائم)"),
            ("الكمية الافتتاحية", "إلزامية للصف (فارغ/صفر ⇒ يُتجاهل الصف)", "رقم > 0 (يمكن أكثر من وحدة لنفس الصنف في صفوف مختلفة وتُجمع بالأساسية)", "5", "سالب · نص غير رقمي"),
            ("تكلفة الوحدة", "اختياري", "رقم ≥ 0 — فارغ = تُستخدم تكلفة الوحدة المسجلة", "1200.50", "سالب · نص غير رقمي"),
            ("تاريخ الانتهاء", "إلزامي فقط عندما «الصنف ينتهي؟ = نعم» والكمية > 0", "تاريخ بصيغة يوم/شهر/سنة مثل 31/12/2027 أو 2027-12-31", "31/12/2027", "نص غير تاريخي · مفقود لصنف ينتهي")
        };

        var allowedSheet = ExcelTemplateStyleHelper.AddAllowedValuesSheet(wb, "القيم المتاحة",
            "دليل إدخال الأرصدة الافتتاحية — القيم المتاحة لكل عمود",
            allowedValuesRows, categoryNames, unitNames, out _, out _);

        // تحقق الإدخال لأعمدة الإدخال الثلاثة فقط (الكمية الافتتاحية · تكلفة الوحدة · تاريخ الانتهاء):
        // الصفوف تبدأ من TemplateFirstDataRow وحتى آخر صف بيانات، والخلايا الفارغة مسموحة.
        ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastRow, ColOpeningQty,
            "أدخل كمية صحيحة (0 أو أكثر) — الصفر أو الفراغ يعني تجاهل الصف.",
            "الكمية الافتتاحية",
            "اتركها فارغة أو 0 لتجاهل الصف، أو أدخل كمية أكبر من 0.");
        ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastRow, ColUnitCost,
            "أدخل تكلفة صحيحة (0 أو أكثر) أو اتركها فارغة لاستخدام التكلفة المسجلة.",
            "تكلفة الوحدة",
            "اتركها فارغة لاستخدام التكلفة المسجلة، أو أدخل رقماً ≥ 0.");
        ExcelTemplateStyleHelper.ApplyDateValidation(ws, TemplateFirstDataRow, lastRow, ColExpiryDate,
            "أدخل تاريخاً صحيحاً بصيغة يوم/شهر/سنة مثل 31/12/2027 — إلزامي فقط لصنف «ينتهي؟=نعم» وكمية > 0.",
            "تاريخ الانتهاء",
            "تاريخ بصيغة يوم/شهر/سنة (مثل 31/12/2027) — اتركه فارغاً لصنف لا ينتهي.");

        var instructions = new List<string>
        {
            "1) اختر المخزن في الشاشة أولاً — كل الكميات تُرحَّل إلى هذا المخزن كمستند تسوية «بضاعة أول المدة» واحد.",
            "2) لا تعدّل صف العنوان (الصف 1) ولا رؤوس الأعمدة (الصف 2) ولا العمودين المخفيين «كود الصنف» و«كود الوحدة».",
            "3) أدخل «الكمية الافتتاحية» و«تكلفة الوحدة» و«تاريخ الانتهاء» (عند اللزوم) ثم احفظ الملف واستورده بزر «استيراد من Excel».",
            "4) يمكن إدخال أكثر من وحدة لنفس الصنف (صفوف مختلفة بوحدات مختلفة) — تُجمع الكميات بالوحدة الأساسية.",
            "5) «تاريخ الانتهاء» إلزامي فقط عندما «الصنف ينتهي؟ = نعم» والكمية الافتتاحية أكبر من صفر — اكتبه بصيغة يوم/شهر/سنة (مثل 31/12/2027).",
            "6) «تكلفة الوحدة» فارغة ⇒ تُستخدم تكلفة الوحدة المسجّلة للوحدة.",
            "7) لا يمكن إضافة رصيد افتتاحي لصنف له رصيد حالي في المخزن المختار — استبعد الأصناف التي لها رصيد من التصفية قبل التنزيل.",
            "8) الصفوف التي «الكمية الافتتاحية» فيها فارغة أو صفر تُتجاهل (ليست خطأ ولا تُرحَّل).",
            "9) تكرار نفس (كود الصنف + كود الوحدة) في الملف ⇒ تُرفض كل الصفوف المكررة.",
            "10) أي صف مرفوض يمنع ترحيل المستند بالكامل — صحّح الملف أو احذف الصفوف المرفوضة ثم أعد الاستيراد.",
            "11) الصفوف الفارغة تماماً تُتجاهل.",
            "12) الكمية بالأساسية = الكمية الافتتاحية × معامل التحويل (من بيانات النظام الحالية)، وتكلفة الوحدة تُطبَّق على الوحدة المدخلة.",
            "13) راجع ورقة «القيم المتاحة»: جدول لكل عمود (القيم المتاحة + مثال صحيح + أخطاء تُرفض) وقائمتا التصنيفات والوحدات المسجلة حالياً في النظام.",
            "14) الحقول المعبّأة مسبقاً محمية للقراءة فقط — عدّل فقط «الكمية الافتتاحية» و«تكلفة الوحدة» و«تاريخ الانتهاء» في صفوف البيانات؛ لا يمكن تعديل اسم الصنف ولا التصنيف ولا الوحدة ولا الرؤوس."
        };

        var instructionsSheet = ExcelTemplateStyleHelper.AddInstructionsSheet(wb, "تعليمات", "تعليمات استيراد الأرصدة الافتتاحية من Excel", instructions);

        // الحماية بعد كل الكتابة/التنسيق/التحقق: أعمدة الإدخال الثلاثة وحدها قابلة للتحرير، وباقي الأوراق للقراءة فقط.
        ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(ws, TemplateFirstDataRow, lastRow, ColOpeningQty, ColExpiryDate);
        ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(allowedSheet, 0, -1, 0, -1);
        ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(instructionsSheet, 0, -1, 0, -1);

        wb.SaveAs(filePath);
    }

    /// <summary>
    /// أسماء التصنيفات والوحدات النشطة لورقة «القيم المتاحة» — عند فشل أي نداء يُسجَّل تحذير
    /// ويُتابع تنزيل القالب بقائمة فارغة (لا يُفشل التنزيل).
    /// </summary>
    private async Task<(IReadOnlyList<string> Categories, IReadOnlyList<string> Units)> _LoadAllowedLookupNamesAsync()
    {
        var categories = new List<string>();
        var units = new List<string>();

        try
        {
            var categoryRes = await CategoryService.GetAllAsync();
            if (categoryRes.IsSuccess && categoryRes.Value is not null)
                categories = ExcelTemplateStyleHelper.DistinctLookupNames(categoryRes.Value.Select(c => c.Name));
            else
                Log.Warning("تعذر تحميل أسماء التصنيفات لورقة «القيم المتاحة» في قالب الأرصدة الافتتاحية: {Error}", categoryRes.Error);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تحميل أسماء التصنيفات لورقة «القيم المتاحة» في قالب الأرصدة الافتتاحية");
        }

        try
        {
            var unitRes = await UnitService.GetAllAsync();
            if (unitRes.IsSuccess && unitRes.Value is not null)
            {
                // Minor #4 — القائمة المرجعية تضم اسم الوحدة ورمزها غير الفارغين (قاعدة «وحدة مسجلة بالاسم أو الرمز»).
                units = ExcelTemplateStyleHelper.DistinctLookupNames(
                    unitRes.Value.SelectMany(u => new[] { u.Name, u.Symbol }));
            }
            else
                Log.Warning("تعذر تحميل أسماء الوحدات لورقة «القيم المتاحة» في قالب الأرصدة الافتتاحية: {Error}", unitRes.Error);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تحميل أسماء الوحدات لورقة «القيم المتاحة» في قالب الأرصدة الافتتاحية");
        }

        return (categories, units);
    }

    // ── استيراد ملف الأرصدة (معاينة) ───────────────────────────────────────────

    private async void btnSelectFile_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        if (!_ValidateWarehouseSelected()) return;

        using var ofd = new OpenFileDialog
        {
            Filter = "Excel Files|*.xlsx",
            Title = "اختر ملف الأرصدة الافتتاحية"
        };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        short warehouseId = _SelectedWarehouseId;

        _SetBusy(true);
        try
        {
            // رصيد المخزن المختار يُحدَّث قبل التحقق (حكم «له رصيد حالي» يعتمد عليه).
            if (!await _LoadStockForWarehouseAsync(warehouseId, force: true))
            {
                _ClearPreview(clearPath: true);
                clsDialogs.Error("تعذر تحميل أرصدة المخزن المختار — لا يمكن التحقق من الملف الآن.");
                return;
            }

            txtFilePath.Text = ofd.SafeFileName;

            if (!await _ProcessExcelFileAsync(ofd.FileName))
            {
                _ClearPreview(clearPath: true);
                return;
            }

            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);

            _ApplyGridColors();
            _UpdateSummary();
            _UpdateModeHeader();
            _UpdateButtonsState();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحميل ملف الأرصدة الافتتاحية من Excel");
            _ClearPreview(clearPath: true);
            clsDialogs.Error("تعذر قراءة الملف. تأكد من أن الملف بصيغة Excel صحيحة وغير مفتوح في تطبيق آخر.");
        }
        finally
        {
            _SetBusy(false);
        }
    }

    /// <summary>يمسح المعاينة والمسار (حسب الطلب) ويعيد الشاشة إلى حالتها الأولى.</summary>
    private void _ClearPreview(bool clearPath)
    {
        _dtPreview.Clear();
        _fileWarehouseName = null;
        if (clearPath) txtFilePath.Clear();

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _ApplyGridColors();
        _UpdateSummary();
        _UpdateModeHeader();
        _UpdateButtonsState();
    }

    /// <summary>
    /// قراءة ملف Excel وبناء صفوف المعاينة والتحقق منها. يُرجع <c>false</c> عند فشل القراءة
    /// أو الملف الفارغ أو غياب صف الرؤوس/نقص الأعمدة الإلزامية أو غياب صفوف الكميات.
    /// </summary>
    private async Task<bool> _ProcessExcelFileAsync(string filePath)
    {
        _dtPreview.Clear();
        _fileWarehouseName = null;

        using var wb = new XLWorkbook(filePath);
        var ws = wb.Worksheet(1);

        if (ws.RangeUsed() is not { } usedRange)
        {
            clsDialogs.Warning("الملف فارغ — لا توجد صفوف لاستيرادها.", "لا بيانات");
            return false;
        }

        var usedRows = usedRange.RowsUsed().ToList();
        if (usedRows.Count == 0)
        {
            clsDialogs.Warning("الملف فارغ — لا توجد صفوف لاستيرادها.", "لا بيانات");
            return false;
        }

        int lastCol = usedRange.RangeAddress.LastAddress.ColumnNumber;
        var headerCandidates = usedRows.Take(MaxHeaderSearchRows).ToList();

        // (1) البحث عن صف الرؤوس بالاسم في أول 10 صفوف مستخدمة (الصفوف أعلى الرأس = العنوان/الشرح تُتجاهل).
        int headerRowNo = -1;
        Dictionary<string, int>? columnMap = null;
        var bestMissing = new List<string>();

        foreach (var row in headerCandidates)
        {
            var candidateMap = ExcelCellReadHelper.ReadHeaderMap(
                ws, row.RowNumber(), lastCol, ImportHeaderAliases, RequiredImportHeaders, out var candidateMissing);

            if (candidateMissing.Count == 0)
            {
                headerRowNo = row.RowNumber();
                columnMap = candidateMap;
                break;
            }

            if (bestMissing.Count == 0 || candidateMissing.Count < bestMissing.Count)
                bestMissing = candidateMissing;
        }

        if (headerRowNo < 0 || columnMap is null)
        {
            if (bestMissing.Count == 0)
                bestMissing = RequiredImportHeaders.Select(h => h.Label).ToList();

            clsDialogs.Warning(
                $"الملف ليس ملف أرصدة افتتاحية صالحاً — الأعمدة الإلزامية الناقصة: {string.Join("، ", bestMissing)}.\n" +
                "يرجى تنزيل الملف من زر «تنزيل ملف الأرصدة الافتتاحية» واستخدامه كما هو.",
                "ملف غير صالح");
            return false;
        }

        var map = columnMap;
        _fileWarehouseName = _TryReadFileWarehouseName(ws, headerRowNo, lastCol);

        // (2) قراءة صفوف البيانات بعد صف الرؤوس.
        foreach (var row in usedRows.Where(r => r.RowNumber() > headerRowNo))
        {
            int rowNo = row.RowNumber();
            if (ExcelCellReadHelper.IsRowEmpty(ws, rowNo, lastCol)) continue;

            IXLCell? Cell(string field) => map.TryGetValue(field, out int col) ? ws.Cell(rowNo, col) : null;

            // الكمية الافتتاحية: فارغة أو صفر ⇒ يُتجاهل الصف (ليس خطأ ولا يُرحَّل).
            var qtyCell = Cell("Qty");
            if (qtyCell is null || qtyCell.IsEmpty()) continue;

            var qtyErrors = new List<string>();
            decimal? qty = ExcelCellReadHelper.ReadDecimal(qtyCell, "الكمية الافتتاحية", qtyErrors);
            if (qtyErrors.Count == 0 && (qty is null || qty.Value == 0m)) continue;

            decimal qtyValue = qty ?? 0m;

            var errors = new List<string>();
            if (qtyErrors.Count > 0) errors.AddRange(qtyErrors);
            if (qtyValue < 0m) errors.Add("قيمة سالبة في عمود «الكمية الافتتاحية»");

            // كود الصنف / كود الوحدة (أرقام صحيحة > 0).
            if (!ExcelCellReadHelper.TryReadPositiveInt(Cell("ProductId"), out int productId))
                errors.Add("كود الصنف غير صالح — أعد تنزيل الملف");
            if (!ExcelCellReadHelper.TryReadPositiveInt(Cell("ProductUnitId"), out int productUnitId))
                errors.Add("كود الوحدة غير صالح — أعد تنزيل الملف");

            // الصنف من دليل الأصناف النشطة المحمَّل.
            ProductDto? product = null;
            if (productId > 0)
            {
                _productsById.TryGetValue(productId, out product);
                if (product is null || !product.IsActive)
                    errors.Add("الصنف غير موجود أو معطّل — أعد تنزيل الملف");
            }

            // الوحدة يجب أن تتبع الصنف فعلاً — والمعامل من بيانات النظام لا من الإكسل.
            ProductUnitDto? unit = null;
            if (product is not null && productUnitId > 0)
            {
                var (unitsLoaded, units) = await _TryGetUnitsAsync(product.Id);
                if (!unitsLoaded)
                {
                    // Minor #4 — عطل خدمة الوحدات لا يُفسَّر كـ«الوحدة لا تتبع الصنف»: يُجهَض استيراد الملف كله.
                    Log.Warning("تعذر التحقق من وحدات الصنف {ProductId} ({ProductName}) أثناء استيراد ملف الأرصدة الافتتاحية",
                        product.Id, product.Name);
                    clsDialogs.Error("تعذر التحقق من وحدات الأصناف — حاول مرة أخرى.");
                    return false;
                }

                unit = units.FirstOrDefault(u => u.Id == productUnitId);
                if (unit is null)
                    errors.Add("الوحدة لا تتبع الصنف");
                else if (unit.ConversionFactor <= 0m)
                    errors.Add("معامل تحويل الوحدة غير صالح — راجع وحدات الصنف");
            }

            string displayName = product?.Name ?? ExcelCellReadHelper.ReadText(Cell("Name"));
            string displayCategory = product is null
                ? string.Empty
                : (_categories.FirstOrDefault(c => c.Id == product.CategoryId)?.Name ?? product.CategoryName ?? string.Empty);
            string displayUnitName = unit?.UnitName ?? string.Empty;
            decimal factor = unit?.ConversionFactor ?? 0m;
            bool trackExpiry = product?.TrackExpiry ?? false;
            decimal currentStock = product is not null && _currentStockByProduct.TryGetValue(product.Id, out decimal stock)
                ? stock
                : 0m;

            // حماية من التكرار/تلف البيانات: لا رصيد افتتاحي فوق رصيد حالي في المخزن المختار.
            if (product is not null && currentStock > 0m)
                errors.Add($"الصنف له رصيد حالي ({clsFormat.Quantity(currentStock)}) في المخزن — لا يمكن إضافة رصيد افتتاحي فوقه");

            // تكلفة الوحدة: فارغة ⇒ تكلفة الوحدة المسجّلة؛ غير رقمية/سالبة ⇒ خطأ.
            decimal? unitCost = null;
            var costCell = Cell("UnitCost");
            bool costCellHasValue = costCell is not null && !costCell.IsEmpty() && ExcelCellReadHelper.ReadText(costCell).Length > 0;

            if (costCellHasValue)
            {
                var costErrors = new List<string>();
                unitCost = ExcelCellReadHelper.ReadDecimal(costCell, "تكلفة الوحدة", costErrors);
                if (costErrors.Count > 0)
                    errors.AddRange(costErrors);
                else if (unitCost is < 0m)
                    errors.Add("قيمة سالبة في عمود «تكلفة الوحدة»");
            }
            else if (unit is not null)
            {
                unitCost = unit.CostPrice;
            }

            // تاريخ الانتهاء (RULE-N217): إلزامي لصنف «ينتهي؟ = نعم» وكمية > 0؛ وإلا يُهمل ويصبح null.
            DateTime? expiryDate = null;
            if (product is not null && trackExpiry && qtyValue > 0m)
            {
                expiryDate = ExcelCellReadHelper.ReadDate(Cell("ExpiryDate"), out bool invalidDate);

                if (expiryDate is null)
                {
                    errors.Add(invalidDate
                        ? "تاريخ الانتهاء غير صالح — استخدم صيغة يوم/شهر/سنة"
                        : "تاريخ الانتهاء إلزامي لهذا الصنف (الصنف مسجّل أنه ينتهي)");
                }
            }

            decimal baseQuantity = Math.Round(qtyValue * factor, 3, MidpointRounding.AwayFromZero);
            decimal lineTotal = qtyValue * (unitCost ?? 0m);

            var dr = _dtPreview.NewRow();
            dr["RowNo"] = rowNo;
            dr["Name"] = displayName;
            dr["Category"] = displayCategory;
            dr["Unit"] = displayUnitName;
            dr["Factor"] = factor;
            dr["Qty"] = qtyValue;
            dr["BaseQty"] = baseQuantity;
            dr["UnitCost"] = unitCost ?? 0m;
            dr["LineTotal"] = lineTotal;
            if (expiryDate.HasValue) dr["ExpiryDate"] = expiryDate.Value;
            dr["CurrentStock"] = currentStock;
            dr["Message"] = errors.Count > 0 ? string.Join("؛ ", errors) : string.Empty;
            dr["Status"] = errors.Count > 0 ? "خطأ" : "مقبول";
            dr["IsValid"] = errors.Count == 0;
            dr["ProductId"] = productId;
            dr["ProductUnitId"] = productUnitId;

            _dtPreview.Rows.Add(dr);
        }

        if (_dtPreview.Rows.Count == 0)
        {
            clsDialogs.Warning("الملف لا يحتوي على صفوف كميات افتتاحية — لا شيء لاستيراده.", "لا بيانات");
            return false;
        }

        // (3) التكرار يُحسب بعد قراءة كل الصفوف: كل الصفوف المكررة (ProductId + ProductUnitId) خطأ.
        var duplicateKeys = _dtPreview.AsEnumerable()
            .Where(r => r.Field<int>("ProductId") > 0 && r.Field<int>("ProductUnitId") > 0)
            .GroupBy(r => (ProductId: r.Field<int>("ProductId"), ProductUnitId: r.Field<int>("ProductUnitId")))
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToHashSet();

        foreach (DataRow row in _dtPreview.Rows)
        {
            if (row.Field<int>("ProductId") <= 0 || row.Field<int>("ProductUnitId") <= 0) continue;

            var key = (ProductId: row.Field<int>("ProductId"), ProductUnitId: row.Field<int>("ProductUnitId"));
            if (!duplicateKeys.Contains(key)) continue;

            string existingMessage = ExcelCellReadHelper.TextOf(row, "Message");
            ExcelCellReadHelper.RejectPreviewRow(row, existingMessage.Length > 0 ? $"{existingMessage}؛ مكرر في الملف" : "مكرر في الملف");
        }

        return true;
    }

    /// <summary>
    /// استخراج اسم المخزن من صف عنوان القالب في الصفوف أعلى الرؤوس («المخزن: {الاسم} · …»).
    /// يُرجع <c>null</c> إن لم يوجد عنوان بهذا الشكل (ملف بلا عنوان أو معدَّل) — بلا تخمين.
    /// </summary>
    private static string? _TryReadFileWarehouseName(IXLWorksheet ws, int headerRowNo, int lastCol)
    {
        const string marker = "المخزن:";

        for (int rowNo = 1; rowNo < headerRowNo; rowNo++)
        {
            for (int colNo = 1; colNo <= lastCol; colNo++)
            {
                var cell = ws.Cell(rowNo, colNo);
                if (cell.IsEmpty()) continue;

                string text = ExcelCellReadHelper.ReadText(cell);
                int markerIndex = text.IndexOf(marker, StringComparison.Ordinal);
                if (markerIndex < 0) continue;

                string after = text[(markerIndex + marker.Length)..];
                int delimiter = after.IndexOf('·');
                if (delimiter >= 0) after = after[..delimiter];

                string name = after.Trim();
                if (name.Length > 0) return name;
            }
        }

        return null;
    }

    // ── قراءة الرؤوس والخلايا ──────────────────────────────────────────────────
    // N3 — منطق الخريطة/التسميات في البيت الواحد ExcelCellReadHelper.ReadHeaderMap
    // (تستدعيه الشاشة بخريطة HeaderAliases وقائمة الرؤوس الإلزامية الخاصة بها).

    // ── وحدات الأصناف والملخص والتلوين ─────────────────────────────────────────

    /// <summary>
    /// يقرأ وحدات صنف من الكاش أو الخدمة مع تمييز النجاح من الفشل (Minor #4):
    /// الفشل لا يُكاش (<c>Success = false</c>) فيُعاد السؤال لاحقاً، والنجاح بقائمة فارغة يُكاش
    /// ويعني حقاً «لا وحدات مسجّلة لهذا الصنف».
    /// </summary>
    private async Task<(bool Success, List<ProductUnitDto> Units)> _TryGetUnitsAsync(int productId)
    {
        if (_productUnitsCache.TryGetValue(productId, out var cached)) return (true, cached);

        var result = await ProductService.GetProductUnitsAsync(productId);
        if (!result.IsSuccess || result.Value is null)
        {
            Log.Warning("تعذر تحميل وحدات الصنف {ProductId}: {Error}", productId, result.Error);
            return (false, new List<ProductUnitDto>());   // لا يُكاش الفشل — يُعاد السؤال لاحقاً
        }

        var units = result.Value.ToList();
        _productUnitsCache[productId] = units;
        return (true, units);
    }

    private void _ApplyGridColors()
    {
        foreach (DataGridViewRow row in dgvPreview.Rows)
        {
            var status = GridRowHelper.GetText(row, "Status");
            row.DefaultCellStyle.BackColor = status == "خطأ" ? GreenThemeHelper.StatusDangerBack : Color.Empty;
        }
    }

    /// <summary>RULE-N61 — شريط الملخص: المقبولة/المرفوضة + إجماليات الصفوف الصالحة فقط + حالة «لا توجد بيانات».</summary>
    private void _UpdateSummary()
    {
        int accepted = 0;
        int rejected = 0;
        decimal totalBaseQuantity = 0m;
        decimal totalCost = 0m;

        foreach (DataRow row in _dtPreview.Rows)
        {
            if (row["IsValid"] is true)
            {
                accepted++;
                totalBaseQuantity += ExcelCellReadHelper.DecimalOf(row, "BaseQty");
                totalCost += ExcelCellReadHelper.DecimalOf(row, "LineTotal");
            }
            else
            {
                rejected++;
            }
        }

        lblSummary.Text =
            $"المقبولة: {clsFormat.Number(accepted)} · المرفوضة: {clsFormat.Number(rejected)}" +
            $" · إجمالي الكمية الأساسية: {clsFormat.Quantity(totalBaseQuantity)}" +
            $" · إجمالي التكلفة: {clsFormat.Money(totalCost)}";

        lblNoData.Visible = _dtPreview.Rows.Count == 0;
        if (_dtPreview.Rows.Count == 0)
            lblNoData.Text = "لا توجد بيانات — اختر المخزن ونزّل الملف أو استورد ملف Excel لبدء المعاينة";
    }

    /// <summary>RULE-N44 — مؤشر المرحلة: قبل المعاينة «اختر المخزن والفلتر»، وبعدها ملخص المراجعة.</summary>
    private void _UpdateModeHeader()
    {
        int count = _dtPreview.Rows.Count;

        if (count > 0)
        {
            decimal totalBaseQuantity = 0m;
            foreach (DataRow row in _dtPreview.Rows)
            {
                if (row["IsValid"] is true) totalBaseQuantity += ExcelCellReadHelper.DecimalOf(row, "BaseQty");
            }

            lblMode.Text =
                $"مراجعة أرصدة افتتاحية — {clsFormat.Number(count)} صفاً · إجمالي الكمية الأساسية: {clsFormat.Quantity(totalBaseQuantity)}";
        }
        else
        {
            lblMode.Text = "استيراد أرصدة افتتاحية من Excel — اختر المخزن والفلتر";
        }
    }

    // ── الترحيل ────────────────────────────────────────────────────────────────

    private async void btnPost_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        if (!_ValidateWarehouseSelected()) return;

        if (_dtPreview.Rows.Count == 0)
        {
            clsDialogs.Warning("لا توجد صفوف معاينة للترحيل. استورد ملف Excel أولاً.", "لا بيانات");
            return;
        }

        bool hasRejected = _dtPreview.AsEnumerable()
            .Any(r => ExcelCellReadHelper.TextOf(r, "Status") == "خطأ" || r["IsValid"] is not true);

        if (hasRejected)
        {
            clsDialogs.Warning(
                "صحّح الصفوف المرفوضة أو احذفها من الملف ثم أعد الاستيراد. لا يُرحَّل أي صف عند وجود صف مرفوض.",
                "لا يمكن الترحيل");
            return;
        }

        var validRows = _dtPreview.AsEnumerable().Where(r => r["IsValid"] is true).ToList();
        if (validRows.Count == 0)
        {
            clsDialogs.Warning("لا توجد صفوف صالحة للترحيل.", "لا بيانات");
            return;
        }

        short warehouseId = _SelectedWarehouseId;
        string warehouseName = _SelectedWarehouseName;

        _SetBusy(true);
        int? createdAdjustmentId = null;
        string draftNo = string.Empty;       // N1 — رقم المسودة المعروض للمستخدم (AdjustmentNo لا Id الداخلي)
        bool posted = false;                 // Minor #7 — يُثبَّت فور نجاح PostAsync فلا يُعلن «لم يُرحَّل» بعد ترحيل ناجح
        string successMessage = string.Empty;
        try
        {
            // تحقق نهائي من رصيد المخزن المختار قبل الترحيل (حماية من رصيد أُضيف بعد بناء المعاينة).
            if (!await _LoadStockForWarehouseAsync(warehouseId, force: true))
            {
                clsDialogs.Error("تعذر التحقق من أرصدة المخزن قبل الترحيل. يرجى إعادة المحاولة.");
                return;
            }

            var stockConflicts = validRows
                .Where(r => _currentStockByProduct.TryGetValue(r.Field<int>("ProductId"), out decimal stock) && stock > 0m)
                .ToList();

            if (stockConflicts.Count > 0)
            {
                string names = string.Join("، ", stockConflicts.Take(5).Select(r => ExcelCellReadHelper.TextOf(r, "Name")));
                string more = stockConflicts.Count > 5 ? " …" : string.Empty;
                clsDialogs.Warning(
                    $"أصبح لبعض الأصناف رصيد حالي في المخزن ({names}{more}) — أعد استيراد الملف بعد تحديث التصفية.",
                    "رصيد حالي");
                return;
            }

            // تنبيه تأكيدي (غير مانع): اسم المخزن المكتوب في عنوان القالب يختلف عن المخزن المختار.
            string? fileWarehouseName = _fileWarehouseName;
            if (!string.IsNullOrWhiteSpace(fileWarehouseName) &&
                !string.Equals(fileWarehouseName.Trim(), warehouseName.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                Cursor = Cursors.Default;
                bool proceedWithMismatch = clsDialogs.Confirm(
                    $"اسم المخزن المكتوب في قالب Excel («{fileWarehouseName}») يختلف عن المخزن المختار («{warehouseName}»).\n" +
                    $"سيتم ترحيل الأرصدة الافتتاحية إلى المخزن المختار: {warehouseName}.\nهل تريد المتابعة؟",
                    "تنبيه — اسم المخزن في الملف لا يطابق المخزن المختار");
                Cursor = Cursors.WaitCursor;
                if (!proceedWithMismatch) return;
            }

            decimal totalBaseQuantity = validRows.Sum(r => ExcelCellReadHelper.DecimalOf(r, "BaseQty"));
            decimal totalCost = validRows.Sum(r => ExcelCellReadHelper.DecimalOf(r, "LineTotal"));
            int distinctProducts = validRows.Select(r => r.Field<int>("ProductId")).Distinct().Count();

            string confirmMessage =
                $"سيتم ترحيل مستند «بضاعة أول المدة» واحد للمخزن: {warehouseName}\n" +
                $"عدد الأصناف: {clsFormat.Number(distinctProducts)} · عدد الأسطر: {clsFormat.Number(validRows.Count)}\n" +
                $"إجمالي الكمية الأساسية: {clsFormat.Quantity(totalBaseQuantity)} · إجمالي التكلفة: {clsFormat.Money(totalCost)}\n" +
                "هل تريد المتابعة؟ لا يمكن تعديل المستند بعد الترحيل.";

            Cursor = Cursors.Default;
            bool confirmed = clsDialogs.Confirm(confirmMessage, "تأكيد ترحيل الأرصدة الافتتاحية");
            Cursor = Cursors.WaitCursor;
            if (!confirmed) return;

            var createResult = await AdjustmentService.CreateAsync(new CreateInventoryAdjustmentRequest(
                WarehouseId: warehouseId,
                AdjustmentType: (byte)InventoryAdjustmentType.Opening));

            if (!createResult.IsSuccess || createResult.Value is null)
            {
                clsDialogs.Error(createResult.Error ?? "تعذر إنشاء مسودة التسوية.");
                return;
            }

            int adjustmentId = createResult.Value.Id;
            createdAdjustmentId = adjustmentId;

            // N1 — رقم المسودة المعروض = AdjustmentNo من الخدمة (رقم المستند المرئي في شاشة التسويات)،
            // ولا يظهر المعرّف الداخلي إلا إذا جاء AdjustmentNo فارغاً.
            string adjustmentNo = createResult.Value.AdjustmentNo;
            draftNo = string.IsNullOrWhiteSpace(adjustmentNo)
                ? adjustmentId.ToString(CultureInfo.InvariantCulture)
                : adjustmentNo.Trim();

            foreach (DataRow row in validRows)
            {
                var lineRequest = new AddInventoryAdjustmentLineRequest(
                    InventoryAdjustmentId: adjustmentId,
                    ProductUnitId: row.Field<int>("ProductUnitId"),
                    ExpectedQuantity: 0m,
                    ActualQuantity: ExcelCellReadHelper.DecimalOf(row, "Qty"),
                    UnitCost: ExcelCellReadHelper.DecimalOf(row, "UnitCost"),
                    ExpiryDate: row["ExpiryDate"] is DateTime expiry ? expiry : null);

                var lineResult = await AdjustmentService.AddLineAsync(adjustmentId, lineRequest);
                if (!lineResult.IsSuccess)
                {
                    // لا ترحيل بمستند ناقص: تُلغى المسودة بهدوء فلا أثر جزئي (RULE-N213).
                    // Minor #5 — فشل الإلغاء يُبلَّغ برقم المسودة ليبقى المستخدم قادراً على إلغائها يدوياً.
                    bool cancelled = await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentService, adjustmentId);
                    createdAdjustmentId = null;
                    string draftWarning = cancelled ? string.Empty : " " + _DraftCancelWarning(draftNo);
                    clsDialogs.Error(
                        $"تعذر إضافة سطر «{ExcelCellReadHelper.TextOf(row, "Name")}»: {lineResult.Error ?? "سبب غير معروف"} — لم يُرحَّل المستند." + draftWarning);
                    return;
                }
            }

            var postResult = await AdjustmentService.PostAsync(adjustmentId);
            if (!postResult.IsSuccess)
            {
                bool cancelled = await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentService, adjustmentId);
                createdAdjustmentId = null;
                string draftWarning = cancelled ? string.Empty : " " + _DraftCancelWarning(draftNo);
                clsDialogs.Error((postResult.Error ?? "تعذر ترحيل مستند الأرصدة الافتتاحية.") + draftWarning);
                return;
            }

            // رُحِّل المستند فعلاً: يُثبَّت العلم أولاً ثم تُبنى رسالة النجاح (Minor #7).
            createdAdjustmentId = null;
            posted = true;

            string documentNo = string.IsNullOrWhiteSpace(postResult.Value?.AdjustmentNo)
                ? string.Empty
                : $" — رقم المستند: {postResult.Value!.AdjustmentNo}";

            successMessage =
                $"تم ترحيل {clsFormat.Number(distinctProducts)} صنفاً ({clsFormat.Number(validRows.Count)} سطراً) " +
                $"بكلفة {clsFormat.Money(totalCost)} وكمية أساسية {clsFormat.Quantity(totalBaseQuantity)} " +
                $"إلى المخزن: {warehouseName}.{documentNo}";
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء ترحيل الأرصدة الافتتاحية من Excel");

            if (posted)
            {
                // نجح الترحيل ثم وقع خطأ غير متوقع بعد ذلك — لا يُعلن «لم يُرحَّل المستند»، ويُستكمل الإغلاق الآمن أدناه.
                successMessage = string.Empty;
                clsDialogs.Error("تم ترحيل المستند بنجاح، لكن حدث خطأ غير متوقع بعد الترحيل — راجع تسويات المخزون.");
            }
            else
            {
                string draftWarning = string.Empty;

                if (createdAdjustmentId is int orphanId)
                {
                    createdAdjustmentId = null;
                    bool cancelled = await InventoryAdjustmentDraftHelper.CancelDraftQuietlyAsync(AdjustmentService, orphanId);
                    string warningNo = draftNo.Length > 0 ? draftNo : orphanId.ToString(CultureInfo.InvariantCulture);
                    if (!cancelled) draftWarning = " " + _DraftCancelWarning(warningNo);
                }

                clsDialogs.Error("حدث خطأ أثناء الترحيل ولم يُرحَّل المستند. يرجى إعادة المحاولة." + draftWarning);
            }
        }
        finally
        {
            _SetBusy(false);
        }

        // Minor #7 — رسالة النجاح والإغلاق **بعد** finally (بعد خفض الانشغال) وعند posted == true فقط.
        if (posted)
        {
            if (successMessage.Length > 0) clsDialogs.Success(successMessage);

            if (!IsDisposed)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }

    /// <summary>
    /// Minor #5 + N1 — تنبيه صريح برقم المسودة (<c>AdjustmentNo</c> المرئي في شاشة التسويات لا المعرّف الداخلي)
    /// الذي تعذر إلغاؤها تلقائياً — يُلحق برسالة الفشل.
    /// </summary>
    private static string _DraftCancelWarning(string draftNo)
        => $"تنبيه: تعذر إلغاء المسودة رقم {draftNo} — راجع شاشة تسويات المخزون وألغِها يدوياً.";

    // ── إغلاق الشاشة وقائمة السياق ─────────────────────────────────────────────

    private void btnClose_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    /// <summary>RULE-N25 — لا إغلاق للشاشة أثناء عملية جارية.</summary>
    private void frmImportOpeningStockExcel_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isBusy) e.Cancel = true;
    }

    /// <summary>RULE-N23: لا قائمة بلا سطر محدد — تُلغى إذا لم يكن هناك سطر معاينة محدد.</summary>
    private void cmsRows_Opening(object? sender, System.ComponentModel.CancelEventArgs e)
        => e.Cancel = dgvPreview.CurrentRow is null || dgvPreview.CurrentRow.IsNewRow;

    /// <summary>«نسخ قيمة الخلية»: نسخ نص الخلية الحالية إلى الحافظة — عرض فقط بلا منطق أعمال.</summary>
    private void tsmiCopyCellValue_Click(object? sender, EventArgs e)
    {
        try
        {
            string? value = dgvPreview.CurrentCell?.Value?.ToString();

            if (string.IsNullOrWhiteSpace(value))
            {
                clsInputFeedback.ShowInfoTooltip(dgvPreview, "الخلية فارغة — لا يوجد ما يُنسخ.");
                return;
            }

            Clipboard.SetText(value);
            clsInputFeedback.ShowSuccessTooltip(dgvPreview, "تم نسخ القيمة.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر نسخ قيمة خلية من معاينة الأرصدة الافتتاحية");
            clsDialogs.Error("تعذر نسخ القيمة. يرجى إعادة المحاولة.");
        }
    }

    // ── أدوات قراءة صف المعاينة ────────────────────────────────────────────────
    // N3 — كلها في البيت الواحد ExcelCellReadHelper (TextOf · DecimalOf · RejectPreviewRow).

    // ── الثيم ──────────────────────────────────────────────────────────────────

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستهلك من الـHelper فقط (RULE-N112).</summary>
    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvPreview);

        // RULE-N22 — شبكة معاينة للعرض فقط: السلوك تعلنه الشاشة (ApplyGrid لا يلمسه — RULE-N52)
        dgvPreview.ReadOnly = true;
        dgvPreview.AllowUserToAddRows = false;
        dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPreview.MultiSelect = false;

        // RULE-N134/N169 — تنسيق أعمدة المعاينة من البيت الواحد (الكميات · الأموال · التاريخ).
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Quantity,
            "colFactor", "colQty", "colBaseQty", "colCurrentStock");
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Money, "colUnitCost", "colLineTotal");
        GridFormatHelper.ApplyColumn(dgvPreview, "colExpiryDate", GridFormatKind.DateDayMonthYear);
        if (dgvPreview.Columns["colExpiryDate"] is { } expiryColumn)
            expiryColumn.DefaultCellStyle.NullValue = "—";

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }
}
