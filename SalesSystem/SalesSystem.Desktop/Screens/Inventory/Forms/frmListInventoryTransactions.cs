using System.Data;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;

namespace SalesSystem.Desktop.Screens.Inventory.Forms;

/// <summary>
/// قائمة حركات المخزون — شاشة عرض للقراءة فقط (RULE-N100 لا تنطبق: مستند/حركة ⇒ frmList*).
/// التصفية كلها داخل <c>gbFilter</c> وفورية (RULE-N56…N61)، والثيم أخضر (RULE-N50…N54).
/// </summary>
public partial class frmListInventoryTransactions : Form
{
    /// <summary>RULE-N46: لون الحقل النشط الموحّد.</summary>
    private static Color FocusColor => ThemePalette.DefaultFor(ThemePalette.SelectionRowColor);

    private readonly IServiceProvider _serviceProvider;
    private readonly CancellationTokenSource _loadCts = new();

    private DataTable _transactionsTable = new();
    private DataView _transactionsView = new();

    // RULE-N148: الوضع الافتراضي لأدوات التصفية («هذا الشهر») — يُلتقط مرة عند الإنشاء
    // وتُعاد إليه أدوات التصفية عند «مسح التصفية» وعند «تحديث».
    private readonly DateTime _defaultFrom;
    private readonly DateTime _defaultTo;

    // يبدأ true حتى لا تنطلق تصفية من داخل المنشئ/التحميل قبل اكتمال تهيئة أدوات التصفية.
    private bool _isInitializing = true;

    // حارس بسيط ضد التنفيذ المزدوج لعرض التفاصيل (نقر مزدوج + قائمة سياق أثناء الانتظار).
    private bool _isViewingDetails;

    // M5: حارس إعادة دخول التحميل — تغيير النطاق الزمني أثناء تحميل جارٍ يُؤجَّل لنداء واحد بعده.
    private bool _isLoading;
    private bool _pendingReload;

    /// <summary>
    /// حجم الصفحة المقروءة من عقد الحركات: العقد يقرأ صفحة واحدة (بلا تصفّح صفحات)، فبلوغ هذا الحد
    /// يعني احتمال وجود حركات أقدم غير محمَّلة — يُعلَن في شريط الملخص بدل عرض ناقص صامت.
    /// </summary>
    private const int PageSize = 500;

    /// <summary>تنبيه نطاق التحميل (يُملأ عند بلوغ سقف الصفحة) — يُلحَق بشريط الملخص.</summary>
    private string _pageSizeNotice = string.Empty;

    public frmListInventoryTransactions(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        var today = DateTime.Today;
        _defaultFrom = new DateTime(today.Year, today.Month, 1);
        _defaultTo = today;

        // RULE-N40…N46 — تنقل وتحديد وتظليل وأسهم RTL.
        // RULE-N191/N193: نطاق التصفية بترتيب العرض فلا يبتلع AcceptButton ضغطة Enter (نمط frmListSales).
        KeyboardHelper.WireEnterAsTab(gbFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, FocusColor);
        KeyboardHelper.WireArrowNavigation(this);

        // RULE-N43 — الأزرار المعطّلة تظهر رمادية باهتة.
        KeyboardHelper.WireButtonDisabledVisual(btnRefresh, btnClose, btnClearFilters);

        // RULE-N47 — F5 تحديث · Esc مسح كل التصفية وإرجاع «هذا الشهر» (لا يوجد زر بحث: RULE-N59).
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F5, () => btnRefresh.PerformClick()),
            (Keys.Escape, _ClearAllFilters));

        // RULE-N147: شاشة قائمة بلا «جديد» ⇒ Enter = الزر الأساسي «تحديث» (لا آلة حالة إدخال).
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
        AcceptButton = _PrimaryActionButton();

        // RULE-N153 — Enter داخل الشبكة لا ينقر «تحديث»: يُفرَّغ AcceptButton عند دخول الشبكة
        // ويُعاد عند مغادرتها (نفس نمط frmListInventoryBatches؛ والحكم نفسه في _PrimaryActionButton).
        dgvTransactions.Enter += (_, _) => AcceptButton = null;
        dgvTransactions.Leave += (_, _) => AcceptButton = btnRefresh;

        FormClosing += (s, e) =>
        {
            // الإلغاء قد يرمي ObjectDisposedException إن أُتلف المصدر للتوّ — التقاط مُضيَّق بلا ابتلاع صامت (RULE-N205).
            try { _loadCts.Cancel(); }
            catch (ObjectDisposedException) { }
        };
        FormClosed += (s, e) => _loadCts.Dispose();

        _SetupToolTips();
        ApplyUiTheme();
        FilterPanelHelper.Attach(this, _serviceProvider);
    }

    private IInventoryDesktopService DesktopService
        => _serviceProvider.GetRequiredService<IInventoryDesktopService>();

    /// <summary>
    /// RULE-N147: الزر الأساسي للشاشة — «تحديث» (لا زر «جديد» ولا آلة حالة إدخال في شاشة القائمة).
    /// <para>
    /// m-2 (RULE-N153، نمط <c>frmListCashBoxTransactions</c>): يُعيد <c>null</c> عندما يكون المؤشر
    /// داخل الشبكة — Enter هناك يعمل داخل الشبكة نفسها، فلا يُنفَّذ «تحديث» فيمحو تصفية المستخدم.
    /// </para>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        if (dgvTransactions.ContainsFocus) return null;

        return btnRefresh;
    }


    /// <summary>تلميحات الأزرار مع اختصاراتها (RULE-N47).</summary>
    private void _SetupToolTips()
    {
        toolTip1.SetToolTip(btnRefresh, "تحديث القائمة من الخدمة (F5)");
        toolTip1.SetToolTip(btnClose, "إغلاق الشاشة (Esc يمسح التصفية فقط)");
        toolTip1.SetToolTip(btnRangeToday, "حركات اليوم فقط");
        toolTip1.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
        toolTip1.SetToolTip(btnRange30, "آخر 30 يوماً");
        toolTip1.SetToolTip(txtFilterValue, "بحث مباشر بالصنف أو المستودع أو النوع أو المرجع أو البيان");
        toolTip1.SetToolTip(cbMovementType, "نوع الحركة — الكل أو نوع محدد");
        toolTip1.SetToolTip(rbAll, "إظهار كل الحركات (الوارد والصادر والجرد والتسوية)");
        toolTip1.SetToolTip(rbOnlyIn, "إظهار الحركات الواردة فقط (حسب نوع الحركة؛ الجرد والتسوية محايدان)");
        toolTip1.SetToolTip(rbOnlyOut, "إظهار الحركات الصادرة فقط (حسب نوع الحركة؛ الجرد والتسوية محايدان)");
    }

    // ═════════════════════════════════════════════════════════════════
    //  الثيم الأخضر (RULE-N50…RULE-N54)
    // ═════════════════════════════════════════════════════════════════

    private void ApplyUiTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvTransactions);

        // RULE-N22: سلوك شبكة العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه (RULE-N52).
        dgvTransactions.ReadOnly = true;
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ═════════════════════════════════════════════════════════════════
    //  الشبكة
    // ═════════════════════════════════════════════════════════════════

    private static DataGridViewTextBoxColumn _MakeColumn(string name, string header, int fill, int min)
    {
        // RULE-N179: لا صيغة حرفية في العمود — العرض الرقمي/التاريخي يمرّ عبر clsFormat في CellFormatting.
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = name,
            MinimumWidth = min,
            FillWeight = fill,
            ReadOnly = true,
        };
    }

    /// <summary>
    /// RULE-N179 — التاريخ والكمية المعروضان في الشبكة يأتيان من البيت الواحد <see cref="clsFormat"/>،
    /// والقيمة الأصلية (DateTime/decimal) تبقى في <c>Value</c> فيحتفظ الترتيب والتصفية بنوعيهما.
    /// </summary>
    private void dgvTransactions_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value is null or DBNull) return;

        switch (dgvTransactions.Columns[e.ColumnIndex].Name)
        {
            case "CreatedAt" when e.Value is DateTime createdAt:
                e.Value = clsFormat.DateToLong(createdAt);
                e.FormattingApplied = true;
                break;

            case "Quantity" when e.Value is decimal quantity:
                e.Value = _FormatQuantityCell(e.RowIndex, quantity);
                e.FormattingApplied = true;
                break;
        }
    }

    /// <summary>
    /// M9: خلية الكمية — مجموع موقّع مع اسم الوحدة (كل السطور بوحدة واحدة)، أو «متعدد الوحدات (N سطر)»
    /// عند اختلاف <c>ProductUnitId</c> (لا تُجمع وحدات مختلفة)، أو «—» عند غياب السطور.
    /// </summary>
    private string _FormatQuantityCell(int rowIndex, decimal quantity)
    {
        if (dgvTransactions.Rows[rowIndex].DataBoundItem is not DataRowView row)
            return clsFormat.Quantity(quantity);

        if ((row["QuantityNote"] as string) is { Length: > 0 } note)
            return note;

        string unitName = row["QuantityUnitName"] as string ?? string.Empty;
        string formatted = clsFormat.Quantity(quantity);

        return unitName.Length > 0 ? $"{formatted} ({unitName})" : formatted;
    }

    private void _SetupGridColumns()
    {
        // فصل البيانات قبل إعادة بناء الأعمدة (تفادي تعديل مجموعة أعمدة مرتبطة).
        dgvTransactions.DataSource = null;
        dgvTransactions.AutoGenerateColumns = false;
        dgvTransactions.Columns.Clear();

        dgvTransactions.Columns.Add(_MakeColumn("Id", "رقم", 5, 60));
        dgvTransactions.Columns.Add(_MakeColumn("TransactionNo", "رقم الحركة", 8, 100));
        dgvTransactions.Columns.Add(_MakeColumn("MovementTypeDisplay", "نوع الحركة", 12, 120));
        dgvTransactions.Columns.Add(_MakeColumn("WarehouseName", "المستودع", 12, 130));
        dgvTransactions.Columns.Add(_MakeColumn("CreatedAt", "التاريخ", 10, 130));
        dgvTransactions.Columns.Add(_MakeColumn("Quantity", "الكمية", 8, 100));
        dgvTransactions.Columns.Add(_MakeColumn("Notes", "ملاحظات", 15, 200));

        // RULE-N179: عرض التاريخ والكمية من البيت الواحد clsFormat — بلا صيغة حرفية داخل العمود.
        dgvTransactions.CellFormatting -= dgvTransactions_CellFormatting;
        dgvTransactions.CellFormatting += dgvTransactions_CellFormatting;

        // الشاشة عرض فقط: لا تحرير ولا إضافة أسطر (RULE-N22).
        dgvTransactions.AllowUserToAddRows = false;
    }

    // ═════════════════════════════════════════════════════════════════
    //  تحميل البيانات (F5)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>RULE-N25/N26: تحميل غير متزامن مع Cursor.WaitCursor واستعادته في finally.</summary>
    private async Task _RefreshListAsync()
    {
        Cursor = Cursors.WaitCursor;
        dgvTransactions.Cursor = Cursors.WaitCursor;
        btnRefresh.Enabled = false;
        _pageSizeNotice = string.Empty;

        try
        {
            var table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("TransactionNo", typeof(string));
            table.Columns.Add("MovementType", typeof(byte));
            table.Columns.Add("MovementDirection", typeof(int));
            table.Columns.Add("MovementTypeDisplay", typeof(string));
            table.Columns.Add("WarehouseName", typeof(string));
            table.Columns.Add("Products", typeof(string));
            table.Columns.Add("ReferenceNo", typeof(string));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("Quantity", typeof(decimal));
            table.Columns.Add("QuantityUnitName", typeof(string));
            table.Columns.Add("QuantityNote", typeof(string));
            table.Columns.Add("Notes", typeof(string));

            // M5: نطاق التاريخ يُطبَّق في الخدمة (from/to) — لا تكرار للتصفية الزمنية محلياً.
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            var result = await DesktopService.GetMovementsAsync(
                from: from,
                to: to,
                pageSize: PageSize,
                ct: _loadCts.Token);

            // m-4: عند فشل التحميل تُعرض الرسالة وتبقى البيانات السابقة كما هي (بلا استبدالها بجدول فارغ).
            if (!result.IsSuccess)
            {
                clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل قائمة الحركات");
                return;
            }

            if (result.Value is { Count: > 0 })
            {
                // بلوغ سقف الصفحة يعني احتمال وجود حركات أقدم ضمن النطاق لم تُقرأ — يُعلَن في الملخص ولا يُخفى.
                if (result.Value.Count >= PageSize)
                {
                    _pageSizeNotice =
                        $" — تنبيه: تُعرض أحدث {clsFormat.Number(PageSize)} حركة ضمن النطاق الزمني المحدد فقط؛ اختر نطاقاً أقدم لرؤية ما قبلها";

                    Serilog.Log.Warning(
                        "حركات المخزون: بلغت الصفحة سقفها ({PageSize}) — قد توجد حركات أقدم غير محمَّلة",
                        PageSize);
                }

                foreach (var t in result.Value)
                {
                    // M9: لا تُجمع وحدات مختلفة — الاتجاه من نوع الحركة (7/8 محايدان دائماً)، والمجموع فقط لوحدة واحدة.
                    bool singleUnit = _TryGetSignedQuantity(t, out decimal signedQuantity);
                    decimal quantity = singleUnit ? signedQuantity : 0m;

                    var direction = InventoryMovementHelper.DirectionOf(t.MovementType);

                    table.Rows.Add(
                        t.Id,
                        t.TransactionNo,
                        t.MovementType,
                        (int)direction,
                        t.MovementTypeDisplay,
                        t.WarehouseName ?? "",
                        _ProductsOf(t),
                        t.ReferenceId?.ToString() ?? "",
                        t.CreatedAt,
                        quantity,
                        singleUnit ? _UnitNameOf(t) : "",
                        _QuantityNote(t, singleUnit),
                        t.Notes ?? "");
                }
            }

            _transactionsTable = table;
            _transactionsView = new DataView(_transactionsTable);
            dgvTransactions.DataSource = _transactionsView;

            _ApplyFilter();
        }
        catch (OperationCanceledException)
        {
            // أُغلقت الشاشة أثناء التحميل — لا رسالة.
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل قائمة حركات المخزون في الشاشة");
            clsDialogs.Error("تعذر تحميل حركات المخزون. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
            {
                btnRefresh.Enabled = true;
                Cursor = Cursors.Default;
                dgvTransactions.Cursor = Cursors.Default;
            }
        }
    }

    private Task _ReloadFormAsync() => _RequestReloadAsync(rebuildColumns: true);

    /// <summary>
    /// M5: حارس إعادة الدخول — تغيير النطاق الزمني أثناء تحميل جارٍ لا يُطلق نداءً متوازياً،
    /// بل يرفع <c>_pendingReload</c> فيُعاد التحميل مرة واحدة بعده بأحدث قيم الأدوات.
    /// </summary>
    private async Task _RequestReloadAsync(bool rebuildColumns = false)
    {
        if (_isLoading)
        {
            _pendingReload = true;
            return;
        }

        _isLoading = true;
        try
        {
            do
            {
                _pendingReload = false;

                if (rebuildColumns)
                {
                    _SetupGridColumns();
                    rebuildColumns = false;
                }

                await _RefreshListAsync();

                // إعادة ضبط الاختيار بعد كل تحميل (RULE-N148: «تحديث» يُرجع الاختيار للافتراضي).
                if (!IsDisposed)
                    dgvTransactions.ClearSelection();
            }
            while (_pendingReload && !IsDisposed);
        }
        finally
        {
            _isLoading = false;
        }
    }

    /// <summary>أسماء الأصناف في الحركة (من سطور المستند) — تُستخدم في التصفية والبيان.</summary>
    private static string _ProductsOf(InventoryTransactionDto t)
    {
        if (t.Lines is not { Count: > 0 })
            return string.Empty;

        var names = new List<string>();

        foreach (var line in t.Lines)
        {
            var name = line.ProductUnitName;

            if (string.IsNullOrWhiteSpace(name))
                continue;

            if (!names.Contains(name))
                names.Add(name);
        }

        return string.Join("، ", names);
    }

    /// <summary>
    /// M9: المجموع الموقّع لحركة — يُحسب **فقط** إذا كانت كل سطور الحركة بنفس <c>ProductUnitId</c>
    /// (لا تُجمع كميات بوحدات مختلفة)، والإشارة من نوع الحركة (وارد موجب · صادر سالب).
    /// والجرد/التسوية (7/8) محايدان دائماً ⇒ الكمية مجموع بلا إشارة (كمية السطر مطلقة في الوضع
    /// الحقيقي فلا إشارة في DTO القائمة — M-1). الاتجاه نفسه من البيت الواحد <see cref="InventoryMovementHelper"/>.
    /// </summary>
    private static bool _TryGetSignedQuantity(InventoryTransactionDto t, out decimal signedQuantity)
    {
        signedQuantity = 0m;

        if (t.Lines is not { Count: > 0 })
            return false;

        int firstUnitId = t.Lines[0].ProductUnitId;
        decimal total = 0m;

        foreach (var line in t.Lines)
        {
            if (line.ProductUnitId != firstUnitId)
                return false;

            total += line.Quantity;
        }

        signedQuantity = InventoryMovementHelper.DirectionOf(t.MovementType) switch
        {
            InventoryMovementDirection.Incoming => Math.Abs(total),
            InventoryMovementDirection.Outgoing => -Math.Abs(total),
            _ => total,
        };

        return true;
    }

    /// <summary>اسم الصنف/الوحدة لعرض الكمية — من <c>ProductUnitName</c> (صار غير فارغ بعد إصلاح الباك-إند).</summary>
    private static string _UnitNameOf(InventoryTransactionDto t)
        => t.Lines is { Count: > 0 } ? t.Lines[0].ProductUnitName ?? string.Empty : string.Empty;

    /// <summary>
    /// M9: نص بديل لخلية الكمية — «—» عند غياب السطور، و«متعدد الوحدات (N سطر)» عند اختلاف
    /// <c>ProductUnitId</c> بين السطور (لا يُجمع ولا تُعرض كمية واحدة).
    /// </summary>
    private static string _QuantityNote(InventoryTransactionDto t, bool singleUnit)
    {
        if (t.Lines is not { Count: > 0 })
            return "—";

        return singleUnit ? string.Empty : $"متعدد الوحدات ({clsFormat.Number(t.Lines.Count)} سطر)";
    }

    // ═════════════════════════════════════════════════════════════════
    //  التصفية الفورية (RULE-N56…N61)
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// التصفية الفورية على <see cref="DataView.RowFilter"/>: نوع الحركة + الاتجاه (وارد/صادر من نوع الحركة — M9)
    /// + نص التصفية على الحقل المختار. النطاق الزمني يُصفّى في الخدمة (M5) فلا تكرار محلي.
    /// لا يوجد زر بحث (RULE-N59)، والمقارنة بـ SelectedIndex لا بالنص (RULE-N60).
    /// </summary>
    private void _ApplyFilter()
    {
        if (_isInitializing)
            return;

        var conditions = new List<string>();

        // 1) نوع الحركة — SelectedIndex 1..12 = قيمة MovementType الرقمية.
        int movementType = cbMovementType.SelectedIndex;

        if (movementType > 0)
            conditions.Add(RowFilterHelper.EqualsNumber("MovementType", movementType));

        // 2) الوارد/الصادر — حسب اتجاه الحركة المشتق من نوعها (M9: لا من إشارة الكمية؛ 7/8 محايدان فلا يظهران هنا).
        if (rbOnlyIn.Checked)
            conditions.Add(RowFilterHelper.EqualsNumber("MovementDirection", (int)InventoryMovementDirection.Incoming));
        else if (rbOnlyOut.Checked)
            conditions.Add(RowFilterHelper.EqualsNumber("MovementDirection", (int)InventoryMovementDirection.Outgoing));

        // 3) البحث المباشر يشمل الصنف والمستودع ونوع الحركة ورقم المرجع والبيان (RULE-N60 / L-07).
        string text = txtFilterValue.Text.Trim();
        if (text.Length > 0)
        {
            conditions.Add("(" + RowFilterHelper.Like("Products", text)
                           + " OR " + RowFilterHelper.Like("WarehouseName", text)
                           + " OR " + RowFilterHelper.Like("MovementTypeDisplay", text)
                           + " OR " + RowFilterHelper.Like("ReferenceNo", text)
                           + " OR " + RowFilterHelper.Like("Notes", text) + ")");
        }

        // إن فشل بناء الصيغة تُترك التصفية السابقة كما هي (لا سقوط إلى «بلا تصفية»
        // فيُعرض كل شيء كأنه نتيجة التصفية) — ولا يُسمح للاستثناء بالخروج من معالج الحدث.
        try
        {
            _transactionsView.RowFilter = RowFilterHelper.Build(conditions);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "تعذر تطبيق تصفية حركات المخزون — أُبقيت التصفية السابقة كما هي");
        }

        _UpdateSummary();
        _UpdateClearFiltersState();   // RULE-N148: حالة زر «مسح التصفية» بعد كل تطبيق
    }

    /// <summary>
    /// RULE-N61 / M9: شريط الملخص — المعروض من الكل + عدد **حركات** الوارد والصادر والمحايد (جرد/تسوية)
    /// (الاتجاه من نوع الحركة لا من جمع كميات بوحدات مختلفة، و7/8 محايدان دائماً — M-1).
    /// </summary>
    private void _UpdateSummary()
    {
        int shown = 0;
        int incomingCount = 0;
        int outgoingCount = 0;
        int neutralCount = 0;

        foreach (DataRowView row in _transactionsView)
        {
            shown++;

            int direction = row["MovementDirection"] is int value ? value : 0;

            if (direction == (int)InventoryMovementDirection.Incoming)
                incomingCount++;
            else if (direction == (int)InventoryMovementDirection.Outgoing)
                outgoingCount++;
            else
                neutralCount++;   // M-1: الجرد/التسوية محايدان دائماً — يُعدّان صراحةً فلا يضيعان من التفصيل
        }

        lblSummary.Text =
            $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(_transactionsTable.Rows.Count)} — وارد: {clsFormat.Number(incomingCount)} حركة · صادر: {clsFormat.Number(outgoingCount)} حركة · محايد: {clsFormat.Number(neutralCount)} حركة" +
            _pageSizeNotice;   // نطاق تحميل ناقص يُعلَن ولا يُخفى

        lblRecordsCount.Text = clsFormat.Number(shown);

        // سطر «لا توجد بيانات» — طبقة نصية فوق الشبكة عند فراغ النتيجة.
        bool empty = shown == 0;
        lblEmpty.Visible = empty;

        if (empty)
            lblEmpty.BringToFront();
    }

    /// <summary>M5: ضبط النطاق الزمني من أزرار النطاق السريع ثم إعادة التحميل من الخدمة (لا تصفية محلية وحدها).</summary>
    private async Task _SetDateRangeAsync(DateTime from, DateTime to)
    {
        // m-3: ترميم القيمة السابقة لحارس التهيئة (كما في _ClearFilterInputs) بدل تصفيره مطلقاً.
        bool wasInitializing = _isInitializing;

        _isInitializing = true;
        try
        {
            dtpFrom.Value = from;
            dtpTo.Value = to;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }

        await _RequestDateReloadAsync();
    }

    /// <summary>
    /// «مسح التصفية» — يمسح أدوات التصفية ويعيد الشبكة إلى النطاق الافتراضي، ويُعيد التركيز إلى حقل التصفية.
    /// M5: النطاق الزمني يُطبَّق في الخدمة ⇒ إعادة التحميل لازمة بعد إعادته للافتراضي (نمط frmListSales).
    /// </summary>
    private void btnClearFilters_Click(object sender, EventArgs e)
        => _ClearAllFilters();

    /// <summary>
    /// تفريغ أدوات التصفية وحدها إلى الوضع الافتراضي (بلا تطبيق ولا إعادة تحميل) — RULE-N148.
    /// تُستهلك من «مسح التصفية» (ثم إعادة تحميل M5) و«تحديث» وعند فتح الشاشة.
    /// </summary>
    private void _ClearFilterInputs()
    {
        bool wasInitializing = _isInitializing;

        // منع تصفية وسيطة عند كل ضبط حقل — تُطبَّق مرة واحدة بعد التفريغ.
        _isInitializing = true;
        try
        {
            txtFilterValue.Clear();
            cbMovementType.SelectedIndex = 0;   // «الكل»
            rbAll.Checked = true;
            dtpFrom.Value = _defaultFrom;
            dtpTo.Value = _defaultTo;
        }
        finally
        {
            _isInitializing = wasInitializing;
        }
    }

    /// <summary>
    /// RULE-N148 / M5: يمسح أدوات التصفية ثم يعيد التحميل بالنطاق الافتراضي (النطاق الزمني في الخدمة)،
    /// ويعيد التركيز إلى حقل التصفية.
    /// </summary>
    private async void _ClearAllFilters()
    {
        try
        {
            _ClearFilterInputs();
            await _RequestReloadAsync();

            if (!IsDisposed)
                txtFilterValue.Focus();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل مسح تصفية حركات المخزون");
            clsDialogs.Error("تعذر تحديث قائمة الحركات. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>RULE-N43/RULE-N148: زر «مسح التصفية» مفعّل فقط عند وجود تصفية تختلف عن الوضع الافتراضي.</summary>
    private void _UpdateClearFiltersState()
    {
        btnClearFilters.Enabled =
            !string.IsNullOrWhiteSpace(txtFilterValue.Text)
            || cbMovementType.SelectedIndex > 0
            || !rbAll.Checked
            || dtpFrom.Value.Date != _defaultFrom.Date
            || dtpTo.Value.Date != _defaultTo.Date;
    }

    // ═════════════════════════════════════════════════════════════════
    //  التفاصيل
    // ═════════════════════════════════════════════════════════════════

    /// <summary>
    /// عرض تفاصيل الحركة المحددة — async (RULE-N25/N26/N29): انتظار غير متزامن بلا
    /// <c>GetAwaiter().GetResult()</c>، مع مؤشر انتظار واستعادته في <c>finally</c>،
    /// وحارس ضد التنفيذ المزدوج، ورسالة عربية عند الفشل (بلا <c>ex.Message</c>).
    /// </summary>
    private async void _ViewDetails()
    {
        if (_isViewingDetails) return;   // حارس: لا تنفيذ مزدوج أثناء الانتظار
        if (dgvTransactions.SelectedRows.Count == 0) return;
        var row = dgvTransactions.SelectedRows[0];
        if (row.DataBoundItem is not DataRowView drv) return;

        int id = Convert.ToInt32(drv["Id"]);

        _isViewingDetails = true;
        Cursor = Cursors.WaitCursor;
        dgvTransactions.Cursor = Cursors.WaitCursor;

        try
        {
            var result = await DesktopService.GetInventoryTransactionByIdAsync(id, _loadCts.Token);

            if (!result.IsSuccess || result.Value is null)
            {
                clsDialogs.Error("تعذر تحميل تفاصيل الحركة");
                return;
            }

            var tx = result.Value;
            var details = new System.Text.StringBuilder();
            details.AppendLine($"الرقم: {tx.Id}");
            details.AppendLine($"رقم الحركة: {tx.TransactionNo}");
            details.AppendLine($"النوع: {tx.MovementTypeDisplay}");
            details.AppendLine($"المستودع: {tx.WarehouseName ?? "-"}");
            details.AppendLine($"التاريخ: {clsFormat.DateToLong(tx.CreatedAt)}");
            details.AppendLine($"ملاحظات: {tx.Notes ?? "-"}");
            details.AppendLine($"--- البنود ({clsFormat.Number(tx.Lines?.Count ?? 0)}) ---");

            if (tx.Lines is { Count: > 0 })
            {
                foreach (var line in tx.Lines)
                {
                    details.AppendLine($"- {line.ProductUnitName ?? "?"} | كمية: {clsFormat.Quantity(line.Quantity)} | تكلفة: {clsFormat.Money(line.UnitCost)}");
                }
            }

            clsDialogs.Info(details.ToString());
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل عرض تفاصيل حركة المخزون {TransactionId}", id);
            clsDialogs.Error("تعذر تحميل تفاصيل الحركة. يرجى إعادة المحاولة.");
        }
        finally
        {
            _isViewingDetails = false;

            if (!IsDisposed)
            {
                Cursor = Cursors.Default;
                dgvTransactions.Cursor = Cursors.Default;
            }
        }
    }

    // ═════════════════════════════════════════════════════════════════
    //  Form Events
    // ═════════════════════════════════════════════════════════════════

    private async void frmListInventoryTransactions_Load(object sender, EventArgs e)
    {
        // الشاشة تفتح على الوضع الافتراضي لأدوات التصفية (RULE-N148) — بلا لفّ كتلة متزامنة في catch (RULE-N205).
        _isInitializing = true;
        try
        {
            _ClearFilterInputs();
        }
        finally
        {
            _isInitializing = false;
        }

        try
        {
            await _ReloadFormAsync();
            _UpdateClearFiltersState();   // RULE-N148: حالة الزر بعد التحميل مباشرة
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحميل شاشة حركات المخزون");
        }
    }

    private void btnClose_Click(object sender, EventArgs e) { Close(); }

    /// <summary>
    /// «تحديث» (F5) — إعادة تحميل **كل** بيانات الشاشة (RULE-N148): أدوات التصفية إلى الافتراضي
    /// ← الشبكة من الخدمة (بالنطاق الزمني الافتراضي — M5) ← الملخص والاختيار.
    /// «مسح التصفية» يمسح أدوات التصفية ثم يعيد التحميل بالنطاق الافتراضي أيضاً (لأن النطاق في الخدمة).
    /// </summary>
    private async void btnRefresh_Click(object sender, EventArgs e)
    {
        try
        {
            _ClearFilterInputs();
            await _ReloadFormAsync();
            _UpdateClearFiltersState();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تحديث قائمة حركات المخزون");
            clsDialogs.Error("تعذر تحديث قائمة الحركات. يرجى إعادة المحاولة.");
        }
    }

    private void txtFilterValue_TextChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;

        _ApplyFilter();
    }

    private void cbMovementType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;

        _ApplyFilter();
    }

    // M5: النطاق الزمني جزء من نداء الخدمة ⇒ تغييره يعيد التحميل (نداء جديد) لا تصفية محلية وحدها.
    private async void dtpFrom_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;

        await _RequestDateReloadAsync();
    }

    private async void dtpTo_ValueChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;

        await _RequestDateReloadAsync();
    }

    /// <summary>M5: إعادة تحميل بعد تغيير النطاق الزمني — بحدّ try/catch عند الحد (RULE-N25).</summary>
    private async Task _RequestDateReloadAsync()
    {
        try
        {
            await _RequestReloadAsync();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل إعادة تحميل حركات المخزون بعد تغيير النطاق الزمني");
            clsDialogs.Error("تعذر تحميل حركات المخزون. يرجى إعادة المحاولة.");
        }
    }

    private void _MovementFilter_CheckedChanged(object sender, EventArgs e)
    {
        if (_isInitializing) return;
        if (sender is RadioButton { Checked: false }) return;   // RadioButton يرفع الحدث للذي يُلغى أيضاً — نُطبّق مرة واحدة
        _ApplyFilter();
    }

    // m-3: معالجو أزرار النطاق async void — لكل منهم حدّ try/catch خاص (RULE-N25).
    private async void btnRangeToday_Click(object sender, EventArgs e)
    {
        try
        {
            await _SetDateRangeAsync(DateTime.Today, DateTime.Today);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تطبيق نطاق «اليوم» في حركات المخزون");
            clsDialogs.Error("تعذر تحديث قائمة الحركات. يرجى إعادة المحاولة.");
        }
    }

    private async void btnRangeMonth_Click(object sender, EventArgs e)
    {
        try
        {
            await _SetDateRangeAsync(_defaultFrom, _defaultTo);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تطبيق نطاق «هذا الشهر» في حركات المخزون");
            clsDialogs.Error("تعذر تحديث قائمة الحركات. يرجى إعادة المحاولة.");
        }
    }

    private async void btnRange30_Click(object sender, EventArgs e)
    {
        try
        {
            await _SetDateRangeAsync(DateTime.Today.AddDays(-29), DateTime.Today);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "فشل تطبيق نطاق «آخر 30 يوماً» في حركات المخزون");
            clsDialogs.Error("تعذر تحديث قائمة الحركات. يرجى إعادة المحاولة.");
        }
    }

    private void dgvTransactions_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        _ViewDetails();
    }

    private void ShowContextMenu(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right) return;
        var hit = dgvTransactions.HitTest(e.X, e.Y);
        if (hit.RowIndex < 0) return;
        dgvTransactions.ClearSelection();
        dgvTransactions.Rows[hit.RowIndex].Selected = true;
        contextMenuStrip.Show(dgvTransactions, e.Location);
    }

    private void dgvTransactions_MouseDown(object sender, MouseEventArgs e)
    {
        ShowContextMenu(e);
    }

    private void tsmiView_Click(object sender, EventArgs e) { _ViewDetails(); }
}
