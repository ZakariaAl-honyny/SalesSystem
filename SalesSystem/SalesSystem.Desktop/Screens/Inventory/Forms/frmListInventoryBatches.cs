using System.Data;
using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.Products.Forms;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Common.Helpers;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// شاشة عرض دفعات المخزون (قراءة فقط) — بأولوية الصرف (FEFO/FIFO).
/// التصفية موحّدة داخل <c>gbFilter</c> (§2.22) وفورية بلا زر بحث،
/// والتاريخ المستخدم في النطاق الزمني هو <b>تاريخ انتهاء الدفعة (ExpiryDate)</b>.
/// وتُعرض الدفعات مرتّبة تلقائياً بأولوية الصرف (FEFO: الأقرب انتهاءً أولاً وبلا تاريخ آخراً،
/// ثم FIFO بـId) عبر البيت الواحد <c>FefoFifoOrder.OrderForDispatch</c> (RULE-N210 · RULE-N169/N172)،
/// مع فلتر «تاريخ الانتهاء:» (الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء) — قرار المالك 2026-12-23.
/// </summary>
public partial class frmListInventoryBatches : Form
{
    /// <summary>لون تظليل الحقل النشط (RULE-N46).</summary>
    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    /// <summary>خط حالة الصلاحية في الشبكة — ثابت (لا يُنشأ Font لكل خلية؛ نفس نمط frmInventoryFifo).</summary>
    private static readonly Font BoldGridFont = new("Tahoma", 10F, FontStyle.Bold);

    /// <summary>عدد الأيام التي تُعدّ الدفعة بعده «قاربت الانتهاء».</summary>
    private const int ExpiryAlertDays = 30;

    /// <summary>العمود البديل للدفعات بلا تاريخ انتهاء.</summary>
    private const string NoExpiryToken = "-";

    /// <summary>
    /// أقصى عدد أصناف تُقرأ دفعاتها عند عرض «الجميع» (طلبات متتالية على العقد) — تجاوزه يعني
    /// أن بعض الدفعات غير محمَّلة، فيُعلَن ذلك في شريط الملخص بدل عرض ناقص صامت.
    /// </summary>
    private const int MaxProductsPerLoad = 50;

    private readonly IServiceProvider _serviceProvider;

    private DataTable _batchesTable = new();
    private DataView _batchesView = new();

    /// <summary>يمنع انطلاق التصفية من داخل المنشئ/التحميل قبل اكتمال التهيئة.</summary>
    private bool _isInitializing = true;

    /// <summary>يمنع تحميلين متزامنين (تغيير المنتج أثناء التحميل).</summary>
    private bool _isLoading;

    /// <summary>تغيّر اختيار أثناء تحميل جارٍ ⇒ يُعاد التحميل فور انتهائه بدل إسقاط الاختيار صامتاً.</summary>
    private bool _pendingReload;

    /// <summary>
    /// نطاق تاريخ الانتهاء لا يُطبَّق إلا بعد أن يلمسه المستخدم؛
    /// لأن معظم الدفعات تنتهي مستقبلاً وقد يخفيها نطاق «هذا الشهر» فور فتح الشاشة.
    /// </summary>
    private bool _dateRangeActive;

    /// <summary>قيمة «من» الافتراضية لتاريخ التصفية كما تُفتح بها الشاشة — تُعاد بها «مسح التصفية» (RULE-N148).</summary>
    private DateTime _defaultRangeFrom;

    /// <summary>قيمة «إلى» الافتراضية لتاريخ التصفية كما تُفتح بها الشاشة — تُعاد بها «مسح التصفية» (RULE-N148).</summary>
    private DateTime _defaultRangeTo;

    /// <summary>
    /// تنبيه نطاق التحميل: يُملأ عندما لا تُقرأ دفعات كل الأصناف (تجاوز سقف
    /// <see cref="MaxProductsPerLoad"/>) — يُلحَق بشريط الملخص فلا تُقرأ قائمة ناقصة كأنها كاملة.
    /// </summary>
    private string _loadScopeNotice = string.Empty;

    /// <summary>معرّف الصنف المختار من منتقي الأصناف — <c>null</c> = «كل الأصناف» (الافتراضي).</summary>
    private int? _selectedProductId;

    /// <summary>اسم الصنف المختار — للعرض في التسمية المقروءة فقط.</summary>
    private string _selectedProductName = string.Empty;

    public frmListInventoryBatches(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // قيمتا تاريخ التصفية الافتراضيتان تُلتقطان عند البناء (قبل أي تفاعل) — RULE-N148.
        _SetRangeToThisMonth();
        _defaultRangeFrom = dtpFrom.Value;
        _defaultRangeTo = dtpTo.Value;

        // RULE-N40…N46 — تنقل وتحديد وتظليل الحقل النشط وأسهم RTL.
        KeyboardHelper.WireEnterAsTab(this);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);
        KeyboardHelper.WireArrowNavigation(this);

        _ApplyUiTheme();

        // RULE-N43 / RULE-N47 — مظهر التعطيل واختصارات الشاشة.
        KeyboardHelper.WireButtonDisabledVisual(btnRefresh, btnClose, btnClearFilters);
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F4, () => btnPickProduct.PerformClick()),
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Escape, () => _ClearAllFilters()));

        // RULE-N147 — Enter = الزر الأساسي؛ شاشة عرض بلا «جديد» ⇒ «تحديث».
        KeyboardHelper.WireModeEnter(this, () => btnRefresh);
        AcceptButton = btnRefresh;

        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    // ── Theme & Shortcuts ──────────────────────────────────────────────────────────

    /// <summary>الثيم الأخضر — <c>GreenThemeHelper.Apply</c> آخر خطوة على النموذج (RULE-N50).</summary>
    private void _ApplyUiTheme()
    {
        ThemeHelper.ApplyMainFormStyle(this);

        ThemeHelper.ApplyButtonStyle(btnRefresh, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnClose, ThemeHelper.ButtonType.Secondary);
        ThemeHelper.ApplyButtonStyle(btnRangeToday, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnRange30, ThemeHelper.ButtonType.Neutral);
        ThemeHelper.ApplyButtonStyle(btnRangeMonth, ThemeHelper.ButtonType.Neutral);

        // ThemeHelper يفرض Segoe UI ويوسّع الأزرار — نثبّت Tahoma والأحجام (RULE-N21).
        foreach (var btn in new[] { btnRefresh, btnClose })
        {
            btn.AutoSize = false;
            btn.UseVisualStyleBackColor = false;
            btn.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btn.Size = new Size(124, 36);
            btn.Margin = new Padding(4, 0, 4, 0);
        }

        foreach (var btn in new[] { btnRangeToday, btnRange30, btnRangeMonth })
        {
            btn.AutoSize = false;
            btn.UseVisualStyleBackColor = false;
            btn.MinimumSize = Size.Empty;
            btn.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        }
        btnRangeToday.Size = new Size(100, 30);
        btnRange30.Size = new Size(128, 30);
        btnRangeMonth.Size = new Size(100, 30);

        toolTip1.SetToolTip(btnRefresh, "إعادة تحميل الدفعات من المصدر (F5)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة");
        toolTip1.SetToolTip(btnRangeToday, "تاريخ انتهاء الدفعة = اليوم");
        toolTip1.SetToolTip(btnRangeMonth, "تاريخ انتهاء الدفعة من بداية الشهر حتى اليوم");
        toolTip1.SetToolTip(btnRange30, "تاريخ انتهاء الدفعة خلال آخر 30 يوماً");
        toolTip1.SetToolTip(txtFilterValue, "تصفية فورية — Enter يطبّق و Esc يمسح كل التصفية");
        toolTip1.SetToolTip(cbFilterBy, "العمود الذي يُبحث فيه");
        toolTip1.SetToolTip(cbStatus, "حالة الصلاحية المشتقة من تاريخ الانتهاء");
        toolTip1.SetToolTip(dtpFrom, "بداية نطاق تاريخ الانتهاء");
        toolTip1.SetToolTip(dtpTo, "نهاية نطاق تاريخ الانتهاء");
        toolTip1.SetToolTip(cbExpiryPresence, "تصفية الدفعات: لها تاريخ انتهاء / بلا تاريخ انتهاء");
        toolTip1.SetToolTip(btnPickProduct, "اختيار صنف من قائمة الأصناف بالبحث (F4)");
        _UpdateProductDisplay();

        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvBatches);

        // RULE-N22 / RULE-N52 — سلوك شبكة العرض تعلنه الشاشة نفسها.
        dgvBatches.ReadOnly = true;
        dgvBatches.AllowUserToAddRows = false;
        dgvBatches.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvBatches.MultiSelect = false;
        dgvBatches.AutoGenerateColumns = false;

        GreenThemeHelper.Apply(this); // LAST (RULE-N50)
    }

    // ── Grid Setup ─────────────────────────────────────────────────────────────────

    private DataGridViewColumn _MakeColumn(string name, string header, int fill, int min)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name, HeaderText = header, DataPropertyName = name,
            MinimumWidth = min, FillWeight = fill, ReadOnly = true,
        };
    }

    private void _SetupGridColumns()
    {
        dgvBatches.Columns.Clear();

        dgvBatches.Columns.Add(_MakeColumn("Id", "رقم", 4, 50));
        dgvBatches.Columns.Add(_MakeColumn("ProductName", "المنتج", 18, 180));
        dgvBatches.Columns.Add(_MakeColumn("WarehouseName", "المستودع", 10, 120));
        dgvBatches.Columns.Add(_MakeColumn("QuantityReceived", "الكمية المستلمة", 10, 100));
        dgvBatches.Columns.Add(_MakeColumn("QuantityRemaining", "الكمية المتبقية", 10, 100));
        dgvBatches.Columns.Add(_MakeColumn("UnitCost", "تكلفة الوحدة", 8, 90));
        dgvBatches.Columns.Add(_MakeColumn("TotalValue", "القيمة الإجمالية", 10, 100));
        dgvBatches.Columns.Add(_MakeColumn("ExpiryDate", "تاريخ الانتهاء", 8, 90));
        dgvBatches.Columns.Add(_MakeColumn("ExpiryStatus", "حالة الصلاحية", 8, 80));

        // RULE-N179 — تنسيق الأعمدة من البيت الواحد (RULE-N169): كمية 3 / مبلغ 2 حسب إعدادات التنسيق الحيّة.
        GridFormatHelper.ApplyColumns(dgvBatches, GridFormatKind.Quantity, "QuantityReceived", "QuantityRemaining");
        GridFormatHelper.ApplyColumns(dgvBatches, GridFormatKind.Money, "UnitCost", "TotalValue");
    }

    // ── Data Loading ───────────────────────────────────────────────────────────────

    private async void frmListInventoryBatches_Load(object sender, EventArgs e)
    {
        try
        {
            _isInitializing = true;
            try
            {
                cbFilterBy.SelectedIndex = 0;
                cbStatus.SelectedIndex = 0;
                cbExpiryPresence.SelectedIndex = 0;
                _SetRangeToThisMonth();
                _dateRangeActive = false;
            }
            finally
            {
                _isInitializing = false;
            }

            await _ReloadFormAsync();
            _UpdateClearFiltersState();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تهيئة شاشة دفعات المخزون");
            clsDialogs.Error("تعذر تهيئة الشاشة. يرجى إعادة المحاولة.");
        }
    }

    private async Task _ReloadFormAsync()
    {
        bool previous = _isInitializing;
        _isInitializing = true;
        try
        {
            _SetupGridColumns();
        }
        finally
        {
            _isInitializing = previous;
        }

        await _RefreshListAsync();
    }

    private async Task _RefreshListAsync()
    {
        if (_isLoading)
        {
            _pendingReload = true;
            return;
        }

        _isLoading = true;
        Cursor = dgvBatches.Cursor = Cursors.WaitCursor;
        _loadScopeNotice = string.Empty;

        try
        {
            var api = _serviceProvider.GetRequiredService<IInventoryBatchDesktopService>();
            var allBatches = new List<InventoryBatchDto>();

            int? filterProductId = _selectedProductId is > 0 ? _selectedProductId : null;

            if (filterProductId.HasValue)
            {
                var result = await api.GetByProductAsync(filterProductId.Value);
                if (result.IsSuccess && result.Value is not null)
                    allBatches.AddRange(result.Value);
                else if (!result.IsSuccess)
                    clsDialogs.Error(result.Error ?? "تعذر تحميل دفعات الصنف المحدد.");
            }
            else
            {
                // تحميل دفعات كل الأصناف من خلال قائمة الأصناف (حد أقصى MaxProductsPerLoad صنفاً لتفادي البطء).
                var productApi = _serviceProvider.GetRequiredService<IProductDesktopService>();
                var productsResult = await productApi.GetAllAsync();

                if (!productsResult.IsSuccess || productsResult.Value is not { Count: > 0 })
                {
                    clsDialogs.Error(productsResult.Error ?? "تعذر تحميل قائمة الأصناف لعرض الدفعات.");
                }
                else
                {
                    var products = productsResult.Value;

                    foreach (var prod in products.Take(MaxProductsPerLoad))
                    {
                        var result = await api.GetByProductAsync(prod.Id);
                        if (result.IsSuccess && result.Value is not null)
                            allBatches.AddRange(result.Value);
                    }

                    // عرض ناقص صامت كان يُوهم بأن هذه كل الدفعات: يُعلَن السقف بصراحة في الملخص.
                    if (products.Count > MaxProductsPerLoad)
                    {
                        _loadScopeNotice =
                            $" — تنبيه: تُعرض دفعات أول {clsFormat.Number(MaxProductsPerLoad)} صنف من {clsFormat.Number(products.Count)}؛ اختر صنفاً بعينه لعرض كل دفعاته";

                        Serilog.Log.Warning(
                            "دفعات المخزون: حُمِّلت دفعات {Loaded} صنفاً من {Total} — الباقي يحتاج اختيار صنف",
                            MaxProductsPerLoad, products.Count);
                    }
                }
            }

            // ترتيب العرض التلقائي (قرار المالك 2026-12-23 — RULE-N210 · RULE-N169/N172):
            // FEFO (الأقرب انتهاءً أولاً، وبلا تاريخ آخراً) ثم FIFO بـId عبر البيت الواحد FefoFifoOrder.
            var (_, orderedBatches) = FefoFifoOrder.OrderForDispatch(
                allBatches, b => b.ExpiryDate, b => b.Id);

            _BuildBatchesTable(orderedBatches);
            _batchesView = new DataView(_batchesTable);
            dgvBatches.DataSource = _batchesView;

            _ApplyFilter();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل دفعات المخزون");
            clsDialogs.Error("تعذر تحميل دفعات المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isLoading = false;
            if (!IsDisposed)
                Cursor = dgvBatches.Cursor = Cursors.Default;

            if (_pendingReload && !IsDisposed)
            {
                _pendingReload = false;
                _ = _RefreshListAsync();
            }
        }
    }

    /// <summary>يبني جدول العرض الكامل (بلا تصفية) — التصفية تُطبَّق بعده عبر DataView.RowFilter.</summary>
    private void _BuildBatchesTable(List<InventoryBatchDto> batches)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("ProductName", typeof(string));
        table.Columns.Add("WarehouseName", typeof(string));
        table.Columns.Add("QuantityReceived", typeof(decimal));
        table.Columns.Add("QuantityRemaining", typeof(decimal));
        table.Columns.Add("UnitCost", typeof(decimal));
        table.Columns.Add("TotalValue", typeof(decimal));
        table.Columns.Add("ExpiryDate", typeof(string));
        table.Columns.Add("ExpiryStatus", typeof(string));

        foreach (var b in batches)
        {
            table.Rows.Add(
                b.Id,
                b.ProductName ?? string.Empty,
                b.WarehouseName ?? string.Empty,
                b.QuantityReceived,
                b.QuantityRemaining,
                b.UnitCost,
                b.TotalValue,
                b.ExpiryDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? NoExpiryToken,
                b.ExpiryStatus);
        }

        _batchesTable = table;
    }

    // ── Filtering (§2.22) ──────────────────────────────────────────────────────────

    /// <summary>تعبير «منتهية» — مشتق من تاريخ الانتهاء.</summary>
    private static string _ExpiredCondition => $"ExpiryDate <> '{NoExpiryToken}' AND ExpiryDate <= '{_TodayIso}'";

    /// <summary>تعبير «قاربت الانتهاء» — تنتهي خلال <see cref="ExpiryAlertDays"/> يوماً.</summary>
    private static string _ExpiringSoonCondition =>
        $"ExpiryDate <> '{NoExpiryToken}' AND ExpiryDate > '{_TodayIso}' AND ExpiryDate <= '{_SoonIso}'";

    /// <summary>تعبير «سارية» — غير منتهية (تشمل الدفعات بلا تاريخ انتهاء).</summary>
    private static string _ValidCondition =>
        $"(ExpiryDate = '{NoExpiryToken}' OR ExpiryDate > '{_TodayIso}')";

    private static string _TodayIso => DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string _SoonIso =>
        DateTime.Today.AddDays(ExpiryAlertDays).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>تصفية فورية على DataView.RowFilter — بلا زر بحث (RULE-N59/N60).</summary>
    private void _ApplyFilter()
    {
        if (_batchesView is null || _batchesView.Table is null)
        {
            _UpdateSummary();
            _UpdateClearFiltersState();
            return;
        }

        var conditions = new List<string>();

        // (1) البحث النصي — يُهرَّب عبر RowFilterHelper قبل بناء التعبير (RULE-N60/N112).
        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
        {
            string productName = RowFilterHelper.Like("ProductName", text);
            string warehouse = RowFilterHelper.Like("WarehouseName", text);

            conditions.Add(cbFilterBy.SelectedIndex switch
            {
                1 => productName,
                2 => warehouse,
                _ => $"({productName} OR {warehouse})"
            });
        }

        // (2) حالة الصلاحية (مشتقة من تاريخ الانتهاء).
        switch (cbStatus.SelectedIndex)
        {
            case 1: conditions.Add(_ValidCondition); break;
            case 2: conditions.Add(_ExpiringSoonCondition); break;
            case 3: conditions.Add(_ExpiredCondition); break;
        }

        // (2b) نوع تاريخ الانتهاء (قرار المالك 2026-12-23): الكل / لها تاريخ انتهاء / بلا تاريخ انتهاء.
        switch (cbExpiryPresence.SelectedIndex)
        {
            case 1: conditions.Add($"ExpiryDate <> '{NoExpiryToken}'"); break;
            case 2: conditions.Add($"ExpiryDate = '{NoExpiryToken}'"); break;
        }

        // (3) النطاق الزمني على تاريخ انتهاء الدفعة — يُطبَّق بعد أن يلمسه المستخدم.
        if (_dateRangeActive)
        {
            string from = dtpFrom.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            string to = dtpTo.Value.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            if (string.CompareOrdinal(from, to) > 0)
                (from, to) = (to, from);

            conditions.Add($"ExpiryDate <> '{NoExpiryToken}' AND ExpiryDate >= '{from}' AND ExpiryDate <= '{to}'");
        }

        // (4) مربعات الاختيار القياسية (RULE-N58).
        if (chkOnlyExpiringSoon.Checked)
            conditions.Add(_ExpiringSoonCondition);

        if (chkOnlyExpired.Checked)
            conditions.Add(_ExpiredCondition);

        try
        {
            _batchesView.RowFilter = conditions.Count == 0 ? string.Empty : string.Join(" AND ", conditions);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تطبيق تصفية دفعات المخزون");
            _batchesView.RowFilter = string.Empty;
        }

        _UpdateSummary();
        _UpdateClearFiltersState();
    }

    /// <summary>شريط الملخص (RULE-N61): المعروض من الإجمالي + الكميات + حالات الانتهاء + القيمة.</summary>
    private void _UpdateSummary()
    {
        int total = _batchesTable.Rows.Count;
        int shown = 0;
        int expired = 0;
        int expiringSoon = 0;
        decimal quantity = 0m;
        decimal value = 0m;

        if (_batchesView?.Table is null)
        {
            lblSummary.Text =
                $"المعروض: 0 من {clsFormat.Number(total)} — إجمالي الكمية: {clsFormat.Quantity(0m)}" +
                $" · منتهية: 0 · قاربت الانتهاء: 0 · إجمالي القيمة: {clsFormat.Money(0m)}";

            _UpdateEmptyState(0);
            return;
        }

        foreach (DataRowView rowView in _batchesView)
        {
            var row = rowView.Row;
            shown++;

            if (row["QuantityRemaining"] is decimal qty)
                quantity += qty;

            if (row["TotalValue"] is decimal amount)
                value += amount;

            string expiry = row["ExpiryDate"] as string ?? NoExpiryToken;
            if (_IsExpired(expiry))
                expired++;
            else if (_IsExpiringSoon(expiry))
                expiringSoon++;
        }

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — إجمالي الكمية: {clsFormat.Quantity(quantity)}" +
            $" · منتهية: {clsFormat.Number(expired)} · قاربت الانتهاء: {clsFormat.Number(expiringSoon)}" +
            $" · إجمالي القيمة: {clsFormat.Money(value)}" +
            _loadScopeNotice;   // نطاق تحميل ناقص يُعلَن ولا يُخفى

        _UpdateEmptyState(shown);
    }

    /// <summary>سطر «لا توجد بيانات» فوق الشبكة عند فراغ النتيجة (RULE-N22).</summary>
    private void _UpdateEmptyState(int shown)
    {
        bool empty = shown == 0;

        lblEmpty.Visible = empty;

        if (empty)
            lblEmpty.BringToFront();
    }

    private static bool _IsExpired(string expiryIso)
        => !string.Equals(expiryIso, NoExpiryToken, StringComparison.Ordinal)
           && string.CompareOrdinal(expiryIso, _TodayIso) <= 0;

    private static bool _IsExpiringSoon(string expiryIso)
        => !string.Equals(expiryIso, NoExpiryToken, StringComparison.Ordinal)
           && string.CompareOrdinal(expiryIso, _TodayIso) > 0
           && string.CompareOrdinal(expiryIso, _SoonIso) <= 0;

    // ── Filter reset (RULE-N148) ───────────────────────────────────────────────────

    /// <summary>
    /// «مسح التصفية» — يمسح **أدوات التصفية فقط** ويعيد الشبكة إلى وضعها الافتراضي،
    /// بلا إعادة تحميل ولا لمس لبيانات المصدر (RULE-N148). «تحديث» هو المسؤول عن إعادة التحميل.
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
    {
        _ClearAllFilters();
        txtFilterValue.Focus();
    }

    /// <summary>
    /// تفريغ أدوات التصفية وحدها (بلا تطبيق ولا تحميل) — تُستهلك من «مسح التصفية» و«تحديث» (RULE-N148).
    /// التاريخان يعودان إلى قيمتهما الافتراضية الملتقطة عند البناء، والنطاق الزمني يعود غير مفعّل.
    /// </summary>
    private void _ClearFilterInputs()
    {
        bool previous = _isInitializing;
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();
            cbFilterBy.SelectedIndex = 0;
            cbStatus.SelectedIndex = 0;
            cbExpiryPresence.SelectedIndex = 0;
            chkOnlyExpiringSoon.Checked = false;
            chkOnlyExpired.Checked = false;
            dtpFrom.Value = _defaultRangeFrom;
            dtpTo.Value = _defaultRangeTo;
            _dateRangeActive = false;
            _selectedProductId = null;
            _selectedProductName = string.Empty;
            _UpdateProductDisplay();
        }
        finally
        {
            _isInitializing = previous;
        }
    }

    /// <summary>
    /// يمسح كل أدوات التصفية ثم يُعيد تطبيق الوضع الافتراضي على الشبكة — بلا أي إعادة تحميل (RULE-N148).
    /// إن كان هناك صنف مختار فالعودة إلى «كل الأصناف» تغيّر نطاق البيانات فيلزم إعادة التحميل.
    /// </summary>
    private void _ClearAllFilters()
    {
        bool hadProduct = _selectedProductId.HasValue;

        _ClearFilterInputs();

        if (hadProduct)
            _ = _RefreshListAsync();
        else
            _ApplyFilter();
    }

    /// <summary>RULE-N43 / RULE-N148: زر «مسح التصفية» مفعّل فقط عند وجود تصفية تخالف الافتراضي.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || cbFilterBy.SelectedIndex > 0
            || cbStatus.SelectedIndex > 0
            || cbExpiryPresence.SelectedIndex > 0
            || chkOnlyExpiringSoon.Checked
            || chkOnlyExpired.Checked
            || _dateRangeActive
            || _selectedProductId.HasValue;
    }

    private void _SetRangeToThisMonth()
    {
        var today = DateTime.Today;
        dtpFrom.Value = new DateTime(today.Year, today.Month, 1);
        dtpTo.Value = today;
    }

    private void _SetDateRange(DateTime from, DateTime to)
    {
        _isInitializing = true;
        try
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
        }
        finally
        {
            _isInitializing = false;
        }

        _dateRangeActive = true;
        _ApplyFilter();
    }

    // ── Cell Formatting ────────────────────────────────────────────────────────────

    private void dgvBatches_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (e.ColumnIndex == dgvBatches.Columns["ExpiryStatus"].Index && e.Value is string)
        {
            // الحالة مشتقة من تاريخ الانتهاء بنفس اشتقاق الشاشة (لا مقارنة بنص «منتهي» ثابت)،
            // فتبقى تلويناً واحداً مع الملخص ولا تتباعد إن تغيّر نص الحالة في العقد.
            string expiry = GridRowHelper.GetText(dgvBatches.Rows[e.RowIndex], "ExpiryDate", NoExpiryToken);

            e.CellStyle.ForeColor = _IsExpired(expiry)
                ? GreenThemeHelper.StatusDanger
                : GreenThemeHelper.TextStrong;
            e.CellStyle.Font = BoldGridFont;
        }
    }

    // ── Filter Events (فورية — بلا زر بحث) ────────────────────────────────────────

    private void txtFilterValue_TextChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)Keys.Enter)
        {
            e.Handled = true;
            _ApplyFilter();
        }
    }

    private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void cbExpiryPresence_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _ApplyFilter();
    }

    private void chkOnlyExpiringSoon_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        // الشرطان متناقضان (قاربت الانتهاء ∧ منتهية) ⇒ جمعهما يُفرغ الشبكة بلا سبب مفهوم.
        // فحص «قاربت الانتهاء» يُلغي «منتهية» كما في شاشة حركات المخزون.
        if (chkOnlyExpiringSoon.Checked && chkOnlyExpired.Checked)
        {
            _isInitializing = true;
            try { chkOnlyExpired.Checked = false; } finally { _isInitializing = false; }
        }

        _ApplyFilter();
    }

    private void chkOnlyExpired_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        if (chkOnlyExpired.Checked && chkOnlyExpiringSoon.Checked)
        {
            _isInitializing = true;
            try { chkOnlyExpiringSoon.Checked = false; } finally { _isInitializing = false; }
        }

        _ApplyFilter();
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _dateRangeActive = true;
        _ApplyFilter();
    }

    private void dtpTo_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing)
            return;

        _dateRangeActive = true;
        _ApplyFilter();
    }

    private void btnRangeToday_Click(object sender, EventArgs e)
        => _SetDateRange(DateTime.Today, DateTime.Today);

    private void btnRangeMonth_Click(object sender, EventArgs e)
    {
        var today = DateTime.Today;
        _SetDateRange(new DateTime(today.Year, today.Month, 1), today);
    }

    private void btnRange30_Click(object sender, EventArgs e)
        => _SetDateRange(DateTime.Today.AddDays(-29), DateTime.Today);

    // ── Toolbar Events ─────────────────────────────────────────────────────────────

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة وإرجاعها إلى إعداداتها الافتراضية (RULE-N148):
    /// أدوات التصفية ← الدلائل (الأصناف) ← الشبكة ← الملخص والتحديد.
    /// </summary>
    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            _ClearFilterInputs();          // التصفية تعود للافتراضي — بلا تحميل
            await _ReloadFormAsync();      // الدلائل + الشبكة + الملخص
            dgvBatches.ClearSelection();
            _UpdateClearFiltersState();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحديث دفعات المخزون");
            clsDialogs.Error("تعذر تحديث دفعات المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    private void btnClose_Click(object sender, EventArgs e) => Close();

    /// <summary>
    /// «اختيار صنف» (F4) — يفتح منتقي الأصناف القائم <see cref="frmProductSelection"/> بالبحث.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يعيد تحميل دفعات الصنف المحدد فقط.
    /// </summary>
    private async void btnPickProduct_Click(object sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<frmProductSelection>();
            // تصفية فقط: لا منتقي مخزن على الشاشة ولا تأكيد رصيد صفري.
            dialog.ShowWarehouseWarning = false;
            dialog.ConfirmZeroStock = false;

            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedProduct is not ProductDto product)
                return;

            _selectedProductId = product.Id;
            _selectedProductName = product.Name ?? string.Empty;
            _UpdateProductDisplay();

            await _RefreshListAsync();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل فتح قائمة الأصناف في شاشة دفعات المخزون");
            clsDialogs.Error("تعذر فتح قائمة الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>يعرض الصنف المختار في التسمية المقروءة — «كل الأصناف» عند عدم الاختيار.</summary>
    private void _UpdateProductDisplay()
    {
        bool hasProduct = _selectedProductId is > 0 && !string.IsNullOrWhiteSpace(_selectedProductName);

        lblSelectedProduct.Text = hasProduct ? _selectedProductName : "كل الأصناف";
        toolTip1.SetToolTip(
            lblSelectedProduct,
            hasProduct ? _selectedProductName : "الصنف المختار للتصفية — «كل الأصناف» افتراضياً");
    }

    // ── قائمة السياق والنقر المزدوج (RULE-N23) ────────────────────────────────────

    /// <summary>نقر يمين على الشبكة = تحديد السطر تحت المؤشر ثم إظهار قائمة السياق.</summary>
    private void dgvBatches_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right) return;

        var hit = dgvBatches.HitTest(e.X, e.Y);
        if (hit.RowIndex < 0) return;

        dgvBatches.ClearSelection();
        dgvBatches.Rows[hit.RowIndex].Selected = true;
        dgvBatches.CurrentCell = dgvBatches.Rows[hit.RowIndex].Cells[0];
    }

    private void dgvBatches_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        _ShowSelectedBatchDetails();
    }

    private void tsmiView_Click(object sender, EventArgs e) => _ShowSelectedBatchDetails();

    private void tsmiRefresh_Click(object sender, EventArgs e) => btnRefresh_Click(sender, e);

    private void tsmiExport_Click(object sender, EventArgs e) => _ExportToExcel();

    /// <summary>تفاصيل الدفعة المحددة من صفوف الشبكة — بلا استدعاء خدمة جديدة.</summary>
    private void _ShowSelectedBatchDetails()
    {
        try
        {
            if (dgvBatches.SelectedRows.Count == 0)
            {
                clsDialogs.Warning("يرجى اختيار دفعة من القائمة أولاً.");
                return;
            }

            var row = dgvBatches.SelectedRows[0];

            // RULE-N179 — القراءة عبر البيت الواحد GridRowHelper (بالحقل المنطقي)،
            // والأرقام تُنسَّق من clsFormat لا كنص خام.
            var details = new System.Text.StringBuilder();
            details.AppendLine($"المنتج: {GridRowHelper.GetText(row, "ProductName", NoExpiryToken)}");
            details.AppendLine($"المستودع: {GridRowHelper.GetText(row, "WarehouseName", NoExpiryToken)}");
            details.AppendLine($"الكمية المستلمة: {clsFormat.Quantity(GridRowHelper.GetDecimal(row, "QuantityReceived"))}");
            details.AppendLine($"الكمية المتبقية: {clsFormat.Quantity(GridRowHelper.GetDecimal(row, "QuantityRemaining"))}");
            details.AppendLine($"تكلفة الوحدة: {clsFormat.Money(GridRowHelper.GetDecimal(row, "UnitCost"))}");
            details.AppendLine($"القيمة الإجمالية: {clsFormat.Money(GridRowHelper.GetDecimal(row, "TotalValue"))}");
            details.AppendLine($"تاريخ الانتهاء: {GridRowHelper.GetText(row, "ExpiryDate", NoExpiryToken)}");
            details.AppendLine($"حالة الصلاحية: {GridRowHelper.GetText(row, "ExpiryStatus", NoExpiryToken)}");

            clsDialogs.Info(details.ToString());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل عرض تفاصيل دفعة المخزون");
            clsDialogs.Error("تعذر عرض تفاصيل الدفعة. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>تصدير الشبكة عبر الأداة الموحّدة <see cref="ExportHelper"/> (RULE-N112).</summary>
    private void _ExportToExcel()
    {
        try
        {
            if (dgvBatches.Rows.Count == 0)
            {
                clsDialogs.Warning("لا توجد بيانات للتصدير.");
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"دفعات_المخزون_{DateTime.Now:yyyyMMdd}.xlsx",
                Title = "تصدير دفعات المخزون إلى Excel"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            Cursor = Cursors.WaitCursor;

            ExportHelper.ExportToExcel(dgvBatches, "دفعات المخزون", dialog.FileName);

            clsDialogs.Success("تم تصدير البيانات بنجاح.");
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تصدير دفعات المخزون إلى Excel");
            clsDialogs.Error("تعذر تصدير البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }
}
