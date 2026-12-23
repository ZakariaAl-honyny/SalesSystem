using System.Data;
using System.Globalization;
using System.Text;
using ClosedXML.Excel;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Common.Helpers;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.DTO.Requests;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using Serilog;
using SalesSystem.Desktop.Messaging.Messages;

namespace SalesSystem.Desktop.Screens.Products.Forms;

/// <summary>
/// استيراد الأصناف من ملف Excel: اختيار الملف ← خيارات الاستيراد ← معاينة الصفوف ← اعتماد.
/// الشاشة عرض وتنظيم فقط: قراءة الملف والتحقق من الصفوف وتمرير الطلبات تبقى كما هي،
/// وكل ما يمسّ الخادم يمرّ عبر العقود المكتبية <see cref="IProductDesktopService"/> و
/// <see cref="IInventoryAdjustmentDesktopService"/> و <see cref="IWarehouseDesktopService"/> (RULE-N06).
/// </summary>
public partial class frmImportProductsExcel : Form
{
    private readonly IServiceProvider _serviceProvider;
    private readonly DataTable _dtPreview = new();
    private int _generatedBarcodeSeq = 1000;

    /// <summary>دليل التصنيفات — يُحلّ منه اسم التصنيف المكتوب في الملف إلى معرّفه (لا معرّف ثابت).</summary>
    private List<CategoryDto> _categories = new();

    /// <summary>دليل الوحدات — يُحلّ منه اسم/رمز الوحدة في الملف إلى معرّفها.</summary>
    private List<UnitDto> _units = new();

    /// <summary>أسماء الأصناف الموجودة بالنظام (بما فيها المعطّلة) — الاستيراد إضافة فقط.</summary>
    private HashSet<string> _existingProductNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// سقف محاولات توليد باركود حرّ للصف الواحد: عند تصادم الكود مع وحدة مسجّلة يتقدّم التسلسل
    /// ويُعاد السؤال — بعدد محدود فلا حلقة مفتوحة.
    /// </summary>
    private const int MaxGeneratedBarcodeAttempts = 50;

    /// <summary>يمنع تكرار الاعتماد/اختيار الملف/توليد الباركود أثناء عملية جارية (RULE-N25).</summary>
    private bool _isBusy;

    /// <summary>رؤوس قالب Excel بالترتيب الرسمي.</summary>
    private static readonly string[] TemplateHeaders =
    {
        "اسم الصنف",
        "التصنيف",
        "الوحدة الأساسية",
        "باركود الوحدة الأساسية",
        "سعر التكلفة",
        "سعر التجزئة",
        "سعر الجملة",
        "الخصم المسموح به",
        "نقطة إعادة الطلب",
        "الصنف ينتهي؟",
        "نقطة التنبيه بالانتهاء",
        "العنوان في المخزن",
        "الاسم الأجنبي",
        "ملاحظات",
        "الكمية الافتتاحية",
        "تاريخ الانتهاء"
    };

    /// <summary>
    /// خريطة الرؤوس: اسم الرأس (الرسمي أو اسم القالب القديم) إلى مفتاح الحقل الداخلي.
    /// القراءة بالاسم لا بالترتيب، والمقارنة بلا حساسية لحالة الأحرف بعد Trim.
    /// </summary>
    private static readonly Dictionary<string, string> HeaderAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["اسم الصنف"] = "Name",
        ["اسم المنتج"] = "Name",
        ["Product Name"] = "Name",

        ["التصنيف"] = "Category",
        ["المجموعة"] = "Category",
        ["Category"] = "Category",

        ["الوحدة الأساسية"] = "Unit",
        ["الوحدة"] = "Unit",
        ["Base Unit"] = "Unit",

        ["باركود الوحدة الأساسية"] = "Barcode",
        ["الباركود"] = "Barcode",
        ["Barcode"] = "Barcode",

        ["سعر التكلفة"] = "Cost",
        ["سعر التجزئة"] = "SalePrice",
        ["سعر البيع"] = "SalePrice",
        ["Sale Price"] = "SalePrice",
        ["سعر الجملة"] = "WholesalePrice",
        ["الخصم المسموح به"] = "MaxDiscount",
        ["نقطة إعادة الطلب"] = "ReorderLevel",
        ["الحد الأدنى للمخزون"] = "ReorderLevel",
        ["Min Stock"] = "ReorderLevel",
        ["الصنف ينتهي؟"] = "TrackExpiry",
        ["نقطة التنبيه بالانتهاء"] = "ExpiryAlertDays",
        ["العنوان في المخزن"] = "Location",
        ["المكان في المخزن"] = "Location",
        ["Location"] = "Location",
        ["الاسم الأجنبي"] = "ForeignName",
        ["ملاحظات"] = "Description",
        ["الوصف"] = "Description",
        ["Description"] = "Description",
        ["الكمية الافتتاحية"] = "Qty",
        ["رصيد افتتاحي"] = "Qty",
        ["Opening Qty"] = "Qty",
        ["تاريخ الانتهاء"] = "ExpiryDate",
        ["الانتهاء"] = "ExpiryDate",
        ["Expiry Date"] = "ExpiryDate",
    };

    /// <summary>منشئ التصميم — يستخدمه مصمم Visual Studio فقط (بلا خدمات DI).</summary>
    private frmImportProductsExcel()
    {
        InitializeComponent();
    }

    public frmImportProductsExcel(IServiceProvider serviceProvider) : this()
    {
        _serviceProvider = serviceProvider;
        _SetupGrid();

        // RULE-N40…RULE-N47 — كل الستة من KeyboardHelper (RULE-N95)
        // RULE-N191 — Enter داخل كتلة الملف يمشي بترتيب العرض ثم يُسلِّم **تركيزاً** لزر الوضع بلا تنفيذ.
        KeyboardHelper.WireEnterAsTab(gbFile, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46 — الحقل النشط
        KeyboardHelper.WireArrowNavigation(this);                                  // RULE-N45 — أسهم RTL
        KeyboardHelper.WireButtonDisabledVisual(                                    // RULE-N43
            btnSave, btnGenerateBarcodes, btnSelectFile, btnDownloadTemplate, btnClose, btnClearFilters);
        KeyboardHelper.WireGlobalShortcuts(this,                                    // RULE-N47
            (Keys.F5, () => btnSelectFile.PerformClick()),
            (Keys.F2, () => btnSave.PerformClick()),
            (Keys.Escape, () => btnClose.PerformClick()));

        // RULE-N147 — Enter = الزر الأساسي لوضع الاستيراد الحالي (يُقرأ عند كل ضغطة لا مرة واحدة)
        KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);

        // RULE-N180…N183 — تغذية الحقول المطلوبة حيّاً (أيقونة ✗ + ومضة رفض).
        // ترتيب الاستدعاء ملزم: يأتي **بعد** WireFocusHighlight أعلاه و**قبل** GreenThemeHelper.Apply في ApplyUiTheme أدناه.
        RequiredFieldHelper.Attach(this, errorProvider,
            new RequiredField(txtFilePath, "يجب اختيار ملف إكسل أولاً"),
            new RequiredField(cmbWarehouse, "يرجى اختيار المخزن لترحيل الرصيد الافتتاحي", () => _HasOpeningQuantity()));

        // RULE-N63 — يتبنّى زر btnToggleFilters المُعلَن في المصمّم ويحفظ حالته في SystemSettings.
        FilterPanelHelper.Attach(this, _serviceProvider);

        // RULE-N25 — لا إغلاق للشاشة أثناء عملية استيراد جارية (الأزرار معطّلة أيضاً).
        FormClosing += frmImportProductsExcel_FormClosing;

        _UpdateModeHeader();
        _UpdateButtonsState();
        _ApplyPreviewFilter();
        ApplyUiTheme(); // RULE-N50
    }

    // ── Enter = الزر الأساسي للوضع (RULE-N147) ─────────────────────────────────

    /// <summary>
    /// الزر الأساسي لوضع الاستيراد الحالي — شاشة معالج (Wizard) فلا يجوز أن يُعتمد الاستيراد بالخطأ:
    /// <list type="bullet">
    /// <item>قبل اختيار الملف (لا صفوف في المعاينة) ⇒ «اختر ملف إكسل» — الخطوة التالية الطبيعية وبلا كتابة بيانات.</item>
    /// <item>بعد ظهور المعاينة ⇒ <c>null</c>: زر «اعتماد وحفظ» يكتب بيانات ولا يُربط بـ<c>Enter</c> أبداً.</item>
    /// <item>شبكة المعاينة في التركيز ⇒ <c>null</c> دائماً (حماية إضافية من اعتماد/فتح ملف غير مقصود).</item>
    /// </list>
    /// </summary>
    private Button? _PrimaryActionButton()
    {
        // شبكة المعاينة (أو محرر خلية داخلها) في التركيز ⇒ لا إجراء أساسي إطلاقاً.
        if (dgvPreview.ContainsFocus) return null;

        // وُجد ملف ومعه صفوف معاينة ⇒ المرحلة الحاسمة: الاعتماد بنقرة صريحة فقط.
        if (_dtPreview.Rows.Count > 0) return null;

        return btnSelectFile;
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

        bool hasValidRows = false;
        foreach (DataRow row in _dtPreview.Rows)
        {
            if (row["IsValid"] is true)
            {
                hasValidRows = true;
                break;
            }
        }

        btnSelectFile.Enabled = !_isBusy;
        btnDownloadTemplate.Enabled = !_isBusy;
        btnGenerateBarcodes.Enabled = !_isBusy;
        btnSave.Enabled = !_isBusy && hasValidRows;
        btnClose.Enabled = !_isBusy;
        btnClearFilters.Enabled = !_isBusy && _IsPreviewFilterActive();

        _SyncPrimaryAction();
    }

    // ── الشبكة ────────────────────────────────────────────────────────────────

    /// <summary>
    /// جدول المعاينة وأسماء أعمدته تطابق <c>DataPropertyName</c> في المصمّم (RULE-N145)؛
    /// الأعمدة الدائمة معلنة في <c>frmImportProductsExcel.Designer.cs</c> بلا إنشاء وقت تشغيل.
    /// </summary>
    private void _SetupGrid()
    {
        dgvPreview.AutoGenerateColumns = false;

        _dtPreview.Columns.Add("Status", typeof(string));
        _dtPreview.Columns.Add("RowNo", typeof(int));
        _dtPreview.Columns.Add("Name", typeof(string));
        _dtPreview.Columns.Add("Category", typeof(string));
        _dtPreview.Columns.Add("Unit", typeof(string));
        _dtPreview.Columns.Add("Barcode", typeof(string));
        _dtPreview.Columns.Add("Qty", typeof(decimal));
        _dtPreview.Columns.Add("ExpiryDate", typeof(DateTime));
        _dtPreview.Columns.Add("Cost", typeof(decimal));
        _dtPreview.Columns.Add("SalePrice", typeof(decimal));
        _dtPreview.Columns.Add("WholesalePrice", typeof(decimal));
        _dtPreview.Columns.Add("MaxDiscount", typeof(decimal));
        _dtPreview.Columns.Add("ReorderLevel", typeof(decimal));
        _dtPreview.Columns.Add("TrackExpiry", typeof(bool));
        _dtPreview.Columns.Add("ExpiryAlertDays", typeof(short));
        _dtPreview.Columns.Add("Location", typeof(string));
        _dtPreview.Columns.Add("ForeignName", typeof(string));
        _dtPreview.Columns.Add("Description", typeof(string));
        _dtPreview.Columns.Add("Message", typeof(string));
        _dtPreview.Columns.Add("ParseError", typeof(string));   // داخلي — سبب خطأ قراءة القيمة
        _dtPreview.Columns.Add("IsValid", typeof(bool));

        // العرض عبر DataView حتى تعمل التصفية الفورية (RULE-N24 / RULE-N60)
        dgvPreview.DataSource = _dtPreview.DefaultView;

        // عرض «الصنف ينتهي؟» بالعربية بدل True/False الإنجليزية.
        dgvPreview.CellFormatting += dgvPreview_CellFormatting;

        // RULE-N147 — الزر الأساسي يتبع التركيز: فرع «شبكة المعاينة في التركيز ⇒ لا إجراء أساسي».
        dgvPreview.Enter += (_, _) => _SyncPrimaryAction();
        dgvPreview.Leave += (_, _) => _SyncPrimaryAction();
    }

    /// <summary>يعرض عمود «الصنف ينتهي؟» نصاً عربياً («نعم»/«لا») بدل القيمة المنطقية الإنجليزية.</summary>
    private void dgvPreview_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colTrackExpiry.Index) return;

        if (e.Value is bool trackExpiry)
        {
            e.Value = trackExpiry ? "نعم" : "لا";
            e.FormattingApplied = true;
        }
        else if (e.Value is null || e.Value == DBNull.Value)
        {
            e.Value = "—";
            e.FormattingApplied = true;
        }
    }

    // ── اختيار الملف والقراءة ──────────────────────────────────────────────────

    private async void btnSelectFile_Click(object sender, EventArgs e)
    {
        if (_isBusy) return;

        using var ofd = new OpenFileDialog { Filter = "Excel Files|*.xlsx", Title = "اختر ملف المنتجات" };
        if (ofd.ShowDialog() != DialogResult.OK) return;

        _SetBusy(true);
        try
        {
            // الدلائل إلزامية قبل التحقق: التصنيف والوحدة والصنف الموجود بالنظام والمخازن.
            if (!await _LoadLookupsAsync())
            {
                _ClearPreview(clearPath: true);
                clsDialogs.Error("تعذر تحميل دليل التصنيفات والوحدات والأصناف والمخازن، فلا يمكن التحقق من الملف الآن. يرجى إعادة المحاولة.");
                return;
            }

            txtFilePath.Text = ofd.SafeFileName;
            if (!_ProcessExcelFile(ofd.FileName))
            {
                // فشل قراءة الملف (أو ملف فارغ/بلا رؤوس إلزامية/بلا صفوف): لا تُترك معاينة أو مسار قديم.
                _ClearPreview(clearPath: true);
                return;
            }

            // مسار «المعاينة»: حكم الباركود من البيت الواحد بعد قراءة الملف.
            await _ValidateBarcodesAsync();

            errorProvider.Clear();
            RequiredFieldHelper.Clear(this);

            _ApplyGridColors();
            _ApplyPreviewFilter();
            _UpdateModeHeader();
            _UpdateButtonsState();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تحميل بيانات استيراد الأصناف");
            _ClearPreview(clearPath: true);
            clsDialogs.Error("تعذر تحميل بيانات الاستيراد. يرجى إعادة المحاولة.");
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
        if (clearPath) txtFilePath.Clear();

        errorProvider.Clear();
        RequiredFieldHelper.Clear(this);

        _ApplyGridColors();
        _ApplyPreviewFilter();
        _UpdateModeHeader();
        _UpdateButtonsState();
    }

    /// <summary>
    /// تحميل دلائل التصنيفات والوحدات والمخازن وقائمة الأصناف القائمة (بما فيها المعطّلة)
    /// عبر العقود المكتبية فقط. يُرجع <c>false</c> إذا تعذر تحميل أي دليل — فلا يُتحقق من الملف بقائمة فارغة.
    /// </summary>
    private async Task<bool> _LoadLookupsAsync()
    {
        var categoryRes = await _serviceProvider.GetRequiredService<ICategoryDesktopService>().GetAllAsync();
        var unitRes = await _serviceProvider.GetRequiredService<IUnitDesktopService>().GetAllAsync();
        var warehouseRes = await _serviceProvider.GetRequiredService<IWarehouseDesktopService>().GetAllAsync();
        var productRes = await _serviceProvider.GetRequiredService<IProductDesktopService>().GetAllAsync(includeInactive: true);

        if (!categoryRes.IsSuccess || categoryRes.Value is null ||
            !unitRes.IsSuccess || unitRes.Value is null ||
            !warehouseRes.IsSuccess || warehouseRes.Value is null ||
            !productRes.IsSuccess || productRes.Value is null)
        {
            Log.Warning("تعذر تحميل دلائل الاستيراد: التصنيفات={CategoryError} الوحدات={UnitError} المخازن={WarehouseError} الأصناف={ProductError}",
                categoryRes.Error, unitRes.Error, warehouseRes.Error, productRes.Error);
            return false;
        }

        _categories = categoryRes.Value.ToList();
        _units = unitRes.Value.ToList();
        _existingProductNames = new HashSet<string>(
            productRes.Value
                .Select(p => (p.Name ?? string.Empty).Trim())
                .Where(n => n.Length > 0),
            StringComparer.OrdinalIgnoreCase);

        // حفظ المخزن المختار سابقاً قبل إعادة إسناد مصدر القائمة (لا يُفقد اختيار المستخدم عند كل ملف جديد).
        short? previousWarehouseId = cmbWarehouse.SelectedValue is short selectedWarehouseId && selectedWarehouseId > 0
            ? selectedWarehouseId
            : null;

        // سطر نائب بمعرّف صفر يجعل «المخزن» حقلًا مطلوباً حقيقياً عبر RequiredFieldHelper.
        var warehouses = new List<WarehouseDto> { new(0, "— اختر المخزن —", null, null, null, true) };
        warehouses.AddRange(warehouseRes.Value);

        cmbWarehouse.DisplayMember = "Name";
        cmbWarehouse.ValueMember = "Id";
        cmbWarehouse.DataSource = warehouses;
        cmbWarehouse.SelectedIndex = 0;

        if (previousWarehouseId is short keepId && warehouses.Any(w => w.Id == keepId))
            cmbWarehouse.SelectedValue = keepId;

        return true;
    }

    /// <summary>
    /// يقرأ ملف Excel ويبني صفوف المعاينة ويتحقق منها. يُرجع <c>false</c> عند فشل القراءة
    /// أو الملف الفارغ أو نقص الرؤوس الإلزامية أو غياب صفوف البيانات.
    /// </summary>
    private bool _ProcessExcelFile(string filePath)
    {
        try
        {
            _dtPreview.Clear();

            using var wb = new XLWorkbook(filePath);
            var ws = wb.Worksheet(1);

            // RangeUsed() = null على ورقة فارغة — الرسالة تقول الحقيقة.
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

            int headerRowNo = usedRows[0].RowNumber();
            int lastCol = usedRange.RangeAddress.LastAddress.ColumnNumber;
            var columnMap = _ReadHeaderMap(ws, headerRowNo, lastCol, out var missingHeaders);

            if (missingHeaders.Count > 0)
            {
                clsDialogs.Warning(
                    $"الملف لا يحتوي على الأعمدة الإلزامية التالية: {string.Join("، ", missingHeaders)}.\nيرجى استخدام قالب الاستيراد الصحيح.",
                    "أعمدة ناقصة");
                return false;
            }

            foreach (var row in usedRows.Where(r => r.RowNumber() > headerRowNo))
            {
                int rowNo = row.RowNumber();
                if (_IsRowEmpty(ws, rowNo, lastCol)) continue;   // الصفوف الفارغة تماماً تُتجاهل
                _AddPreviewRow(ws, rowNo, columnMap);
            }

            if (_dtPreview.Rows.Count == 0)
            {
                clsDialogs.Warning("الملف لا يحتوي على صفوف بيانات (رأس فقط) — لا شيء لاستيراده.", "لا بيانات");
                return false;
            }

            // التكرار داخل الملف يُحسب بعد قراءة كل الصفوف قبل إسناد الحالة.
            foreach (DataRow row in _dtPreview.Rows)
                _ValidatePreviewRow(row);

            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في قراءة ملف Excel");
            _dtPreview.Clear();   // لا تُترك صفوف قديمة من ملف سابق
            clsDialogs.Error("تعذر قراءة الملف. تأكد من أن الملف بصيغة Excel صحيحة وغير مفتوح في تطبيق آخر.");
            return false;
        }
    }

    /// <summary>يبني خريطة «مفتاح الحقل ← رقم عمود الرأس» بالاسم لا بالترتيب، ويجمع الرؤوس الإلزامية الناقصة.</summary>
    private static Dictionary<string, int> _ReadHeaderMap(
        IXLWorksheet ws, int headerRowNo, int lastCol, out List<string> missingHeaders)
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int col = 1; col <= lastCol; col++)
        {
            string header = ws.Cell(headerRowNo, col).GetString().Trim();
            if (header.Length == 0) continue;
            if (!HeaderAliases.TryGetValue(header, out string? field)) continue;
            if (!map.ContainsKey(field)) map[field] = col;
        }

        missingHeaders = new List<string>();
        var requiredHeaders = new (string Field, string Label)[]
        {
            ("Name", "اسم الصنف"),
            ("Category", "التصنيف"),
            ("Unit", "الوحدة الأساسية")
        };

        foreach (var (field, label) in requiredHeaders)
        {
            if (!map.ContainsKey(field)) missingHeaders.Add(label);
        }

        return map;
    }

    private static bool _IsRowEmpty(IXLWorksheet ws, int rowNo, int lastCol)
    {
        for (int col = 1; col <= lastCol; col++)
        {
            if (!ws.Cell(rowNo, col).IsEmpty()) return false;
        }

        return true;
    }

    /// <summary>يقرأ صف بيانات واحداً بقيم حقيقية (بلا افتراضيات ثابتة) ويخزّن أخطاء القراءة الرقمية/التاريخية.</summary>
    private void _AddPreviewRow(IXLWorksheet ws, int rowNo, IReadOnlyDictionary<string, int> columnMap)
    {
        IXLCell? Cell(string field) => columnMap.TryGetValue(field, out int col) ? ws.Cell(rowNo, col) : null;

        var parseErrors = new List<string>();

        string name = _ReadText(Cell("Name"));
        string categoryName = _ReadText(Cell("Category"));
        string unitName = _ReadText(Cell("Unit"));
        string barcode = _ReadText(Cell("Barcode"));
        string location = _ReadText(Cell("Location"));
        string foreignName = _ReadText(Cell("ForeignName"));
        string description = _ReadText(Cell("Description"));

        decimal? qty = _ReadDecimalCell(Cell("Qty"), "الكمية الافتتاحية", parseErrors);
        if (qty < 0m) parseErrors.Add("قيمة سالبة في عمود «الكمية الافتتاحية»");

        decimal? cost = _ReadDecimalCell(Cell("Cost"), "سعر التكلفة", parseErrors);
        if (cost < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر التكلفة»");

        decimal? salePrice = _ReadDecimalCell(Cell("SalePrice"), "سعر التجزئة", parseErrors);
        if (salePrice < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر التجزئة»");

        decimal? wholesalePrice = _ReadDecimalCell(Cell("WholesalePrice"), "سعر الجملة", parseErrors);
        if (wholesalePrice < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر الجملة»");

        decimal? maxDiscount = _ReadDecimalCell(Cell("MaxDiscount"), "الخصم المسموح به", parseErrors);
        if (maxDiscount < 0m) parseErrors.Add("قيمة سالبة في عمود «الخصم المسموح به»");

        decimal? reorderLevel = _ReadDecimalCell(Cell("ReorderLevel"), "نقطة إعادة الطلب", parseErrors);
        if (reorderLevel < 0m) parseErrors.Add("قيمة سالبة في عمود «نقطة إعادة الطلب»");

        decimal? expiryAlertValue = _ReadDecimalCell(Cell("ExpiryAlertDays"), "نقطة التنبيه بالانتهاء", parseErrors);
        if (expiryAlertValue < 0m) parseErrors.Add("قيمة سالبة في عمود «نقطة التنبيه بالانتهاء»");

        short? expiryAlertDays = null;
        if (expiryAlertValue is > 0m)
        {
            if (expiryAlertValue > short.MaxValue)
                parseErrors.Add("قيمة «نقطة التنبيه بالانتهاء» أكبر من الحد المسموح");
            else
                expiryAlertDays = (short)expiryAlertValue.Value;
        }

        bool trackExpiry = false;
        if (!_TryReadTrackExpiry(Cell("TrackExpiry"), out trackExpiry))
            parseErrors.Add("قيمة غير صالحة في عمود «الصنف ينتهي؟» — استخدم «نعم» أو «لا»");

        DateTime? expiryDate = null;
        if (trackExpiry)
        {
            if (!_TryReadExpiryDate(Cell("ExpiryDate"), out expiryDate))
            {
                parseErrors.Add("تاريخ غير صالح في عمود «تاريخ الانتهاء»");
            }
            else if (expiryDate is null && (qty ?? 0m) > 0m)
            {
                // RULE-N217 — تاريخ انتهاء الدفعة إلزامي عند TrackExpiry مع كمية افتتاحية > 0.
                parseErrors.Add("تاريخ الانتهاء مطلوب عند «الصنف ينتهي؟ = نعم» مع كمية افتتاحية أكبر من صفر");
            }
        }

        var dr = _dtPreview.NewRow();
        dr["RowNo"] = rowNo;
        dr["Name"] = name;
        dr["Category"] = categoryName;
        dr["Unit"] = unitName;
        dr["Barcode"] = barcode;
        dr["Qty"] = qty ?? 0m;
        dr["ExpiryDate"] = expiryDate.HasValue ? (object)expiryDate.Value : DBNull.Value;
        dr["Cost"] = cost ?? 0m;
        dr["SalePrice"] = salePrice ?? 0m;
        dr["WholesalePrice"] = wholesalePrice.HasValue ? (object)wholesalePrice.Value : DBNull.Value;
        dr["MaxDiscount"] = maxDiscount.HasValue ? (object)maxDiscount.Value : DBNull.Value;
        dr["ReorderLevel"] = reorderLevel ?? 0m;
        dr["TrackExpiry"] = trackExpiry;
        dr["ExpiryAlertDays"] = expiryAlertDays.HasValue ? (object)expiryAlertDays.Value : DBNull.Value;
        dr["Location"] = location;
        dr["ForeignName"] = foreignName;
        dr["Description"] = description;
        dr["ParseError"] = parseErrors.Count > 0 ? string.Join("؛ ", parseErrors) : string.Empty;
        dr["Status"] = "مقبول";
        dr["Message"] = string.Empty;
        dr["IsValid"] = false;

        _dtPreview.Rows.Add(dr);
    }

    // ── قراءة الخلايا ─────────────────────────────────────────────────────────

    private static string _ReadText(IXLCell? cell)
        => cell is null || cell.IsEmpty() ? string.Empty : cell.GetString().Trim();

    /// <summary>أنماط النص الرقمي المقبولة: إشارة وفاصلة عشرية ومسافات طرفية فقط — بلا فواصل آلاف نصية.</summary>
    private const NumberStyles PlainDecimalStyles =
        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

    /// <summary>
    /// يقرأ قيمة عشرية: الخلية الفارغة ⇒ <c>null</c> (تتحول إلى 0 أو null حسب العمود)،
    /// والخلايا الرقمية عبر <c>TryGetValue&lt;decimal&gt;</c>، والنص الرقمي الواضح فقط (نقطة عشرية بلا فواصل آلاف)،
    /// والنص غير الرقمي أو الملتبس ⇒ خطأ صف «قيمة غير رقمية» ولا يتحول صامتة إلى صفر.
    /// </summary>
    private static decimal? _ReadDecimalCell(IXLCell? cell, string columnLabel, List<string> errors)
    {
        if (cell is null || cell.IsEmpty()) return null;

        if (cell.TryGetValue<decimal>(out decimal parsed)) return parsed;

        string raw = cell.GetString().Trim();
        if (raw.Length == 0) return null;

        if (decimal.TryParse(raw, PlainDecimalStyles, CultureInfo.InvariantCulture, out parsed))
            return parsed;

        // الثقافة الحالية تُستعمل فقط إن كانت فاصلة الكسر لديها هي نفسها النقطة (فلا يُفسَّر «1,5» صامتاً كـ15).
        if (string.Equals(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator,
                CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator, StringComparison.Ordinal)
            && decimal.TryParse(raw, PlainDecimalStyles, CultureInfo.CurrentCulture, out parsed))
            return parsed;

        errors.Add($"قيمة غير رقمية في عمود «{columnLabel}»");
        return null;
    }

    private static bool _TryReadTrackExpiry(IXLCell? cell, out bool value)
    {
        value = false;
        if (cell is null || cell.IsEmpty()) return true;

        if (cell.DataType == XLDataType.Boolean)
        {
            value = cell.GetBoolean();
            return true;
        }

        if (cell.DataType == XLDataType.Number)
        {
            double number = cell.GetDouble();
            if (number == 1d) { value = true; return true; }
            if (number == 0d) { value = false; return true; }
            return false;
        }

        string text = cell.GetString().Trim();
        if (text.Length == 0) return true;

        if (text.SameText("نعم") || text.SameText("yes") || text.SameText("true") || text == "1")
        {
            value = true;
            return true;
        }

        if (text.SameText("لا") || text.SameText("no") || text.SameText("false") || text == "0")
        {
            value = false;
            return true;
        }

        return false;
    }

    private static bool _TryReadExpiryDate(IXLCell? cell, out DateTime? value)
    {
        value = null;
        if (cell is null || cell.IsEmpty()) return true;

        if (cell.DataType == XLDataType.DateTime)
        {
            value = cell.GetDateTime().Date;
            return true;
        }

        string raw = cell.GetString().Trim();
        if (raw.Length == 0) return true;

        string[] formats =
        {
            "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "yyyy/M/d",
            "dd-MM-yyyy", "d-M-yyyy", "dd.MM.yyyy"
        };

        if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ||
            DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out parsed) ||
            DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
        {
            value = parsed.Date;
            return true;
        }

        return false;
    }

    // ── تحقق صف المعاينة (بيت واحد يُستهلك عند القراءة وعند إعادة التحقق) ─────────

    /// <summary>
    /// يضع حالة الصف وسببه: أخطاء القراءة، الاسم (مطلوب · مكرر في الملف · موجود بالنظام)،
    /// الباركود المكرر في الملف، التصنيف والوحدة من الدلائل النشطة.
    /// <para>
    /// تكرار الباركود مع سجل مسجّل <b>ليس هنا</b>: حكمه في البيت الواحد <see cref="_BarcodeRefusalAsync"/>
    /// ويُطبّق عبر <see cref="_ValidateBarcodesAsync"/>.
    /// </para>
    /// </summary>
    private void _ValidatePreviewRow(DataRow dr)
    {
        string parseError = _TextOf(dr, "ParseError");
        if (parseError.Length > 0)
        {
            _RejectPreviewRow(dr, parseError);
            return;
        }

        string name = _TextOf(dr, "Name");
        string barcode = _TextOf(dr, "Barcode");
        string categoryName = _TextOf(dr, "Category");
        string unitName = _TextOf(dr, "Unit");

        string status = "مقبول";
        string message = string.Empty;

        if (string.IsNullOrEmpty(name))
        {
            status = "خطأ"; message = "اسم الصنف مفقود";
        }
        else if (_CountPreviewMatches("Name", name) > 1)
        {
            status = "خطأ"; message = "اسم الصنف مكرر في هذا الملف";
        }
        else if (_existingProductNames.Contains(name))
        {
            status = "خطأ"; message = "اسم الصنف موجود مسبقاً في النظام (قد يكون معطلاً)";
        }
        else if (!string.IsNullOrEmpty(barcode) && _CountPreviewMatches("Barcode", barcode) > 1)
        {
            status = "خطأ"; message = "الباركود مكرر في هذا الملف";
        }
        else if (string.IsNullOrEmpty(categoryName))
        {
            status = "خطأ"; message = "التصنيف مفقود — اكتب اسم تصنيف مسجل في عمود «التصنيف»";
        }
        else if (!_categories.Any(c => c.Name.SameText(categoryName)))
        {
            status = "خطأ"; message = $"التصنيف «{categoryName}» غير مسجل في دليل التصنيفات";
        }
        else if (string.IsNullOrEmpty(unitName))
        {
            status = "خطأ"; message = "الوحدة مفقودة — اكتب اسم وحدة مسجلة في عمود «الوحدة الأساسية»";
        }
        else if (!_units.Any(u => u.Name.SameText(unitName) || (u.Symbol ?? string.Empty).SameText(unitName)))
        {
            status = "خطأ"; message = $"الوحدة «{unitName}» غير مسجلة في دليل الوحدات";
        }

        dr["Status"] = status;
        dr["Message"] = message;
        dr["IsValid"] = status == "مقبول";
    }

    /// <summary>عدد صفوف المعاينة التي تساوي قيمتها قيمة معيّنة في عمود معيّن (بلا حساسية لحالة الأحرف).</summary>
    private int _CountPreviewMatches(string column, string value)
    {
        int count = 0;
        foreach (DataRow row in _dtPreview.Rows)
        {
            if (_TextOf(row, column).SameText(value)) count++;
        }

        return count;
    }

    // ── حكم الباركود (البيت الواحد — الباركود ملكُ الوحدة لا الصنف) ─────────────

    /// <summary>
    /// الحكم الوحيد على باركود الصف: يُسأل <see cref="IProductDesktopService.ResolveBarcodeAsync"/>؛
    /// النجاح يعني أن **وحدة ما** تملكه فيُرفض الصف، وفشلٌ رمزه <see cref="ErrorCodes.NotFound"/> وحده
    /// يعني أنه حرّ فيمضي. أي فشل آخر عطلُ خدمة لا حرّية باركود.
    /// </summary>
    /// <param name="barcode">الباركود المكتوب في الملف (قد يكون فارغاً).</param>
    /// <returns>
    /// <c>null</c> إذا كان الباركود حرّاً (<see cref="ErrorCodes.NotFound"/>) أو فارغاً،
    /// أو رسالة الرفض العربية إذا كان مملوكاً لوحدة أخرى أو تعذر التحقق منه (عطل خدمة).
    /// </returns>
    private async Task<string?> _BarcodeRefusalAsync(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode)) return null;

        var resolved = await _serviceProvider.GetRequiredService<IProductDesktopService>()
            .ResolveBarcodeAsync(barcode.Trim());

        if (!resolved.IsSuccess)
        {
            // «الباركود غير موجود» هو الإشارة الوحيدة إلى أن الكود حرّ.
            // أي رمز آخر = عطل خدمة: لا يجوز تفسيره بحرّية الباركود.
            if (resolved.ErrorCode == ErrorCodes.NotFound) return null;

            string fault = string.IsNullOrWhiteSpace(resolved.Error)
                ? "تعذر التحقق من الباركود (عطل غير معروف في خدمة الأصناف)"
                : resolved.Error;

            return $"تعذر التحقق من باركود الوحدة الأساسية «{barcode.Trim()}»: {fault} — لم يُعتمد الصف، أعد المحاولة";
        }

        string owner = resolved.Value?.ProductName ?? "صنف مسجّل";

        return $"باركود الوحدة الأساسية «{barcode.Trim()}» مستخدم مسبقاً في الصنف «{owner}» — لا يمكن إسناده لصنف آخر";
    }

    /// <summary>
    /// مرور واحد على صفوف المعاينة يطبّق حكم الباركود من البيت الواحد <see cref="_BarcodeRefusalAsync"/>
    /// مع كاش لكل كود (يُسأل كل باركود مرة واحدة في المرور). يُستهلك في مسارين فقط:
    /// بعد قراءة الملف (المعاينة) وفي بداية الاعتماد (الحفظ).
    /// </summary>
    private async Task _ValidateBarcodesAsync()
    {
        var refusalCache = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (var dr in _dtPreview.AsEnumerable().ToList())
        {
            if (dr["IsValid"] is not true) continue;   // مرفوض لسبب آخر — يبقى كما هو

            string barcode = _TextOf(dr, "Barcode");
            if (string.IsNullOrEmpty(barcode)) continue;

            if (!refusalCache.TryGetValue(barcode, out string? refusal))
            {
                refusal = await _BarcodeRefusalAsync(barcode);
                refusalCache[barcode] = refusal;
            }

            if (refusal is not null)
                _RejectPreviewRow(dr, refusal);
        }
    }

    // ── الرصيد الافتتاحي ───────────────────────────────────────────────────────

    /// <summary>هل توجد صفوف معاينة صالحة تحمل كمية افتتاحية أكبر من صفر؟ (يفعّل إلزام اختيار المخزن).</summary>
    private bool _HasOpeningQuantity()
        => _dtPreview.Rows.Cast<DataRow>().Any(r => r["IsValid"] is true && _DecimalOf(r, "Qty") > 0m);

    /// <summary>إلغاء مسودة تسوية أُنشئت في محاولة فاشلة — يُسجَّل الفشل فقط بلا إسقاط الشاشة.</summary>
    private async Task _CancelAdjustmentDraftQuietlyAsync(int adjustmentId)
    {
        try
        {
            var result = await _serviceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>()
                .CancelAsync(adjustmentId);

            if (!result.IsSuccess)
                Log.Warning("تعذر إلغاء مسودة تسوية الرصيد الافتتاحي {AdjustmentId}: {Error}", adjustmentId, result.Error);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء إلغاء مسودة تسوية الرصيد الافتتاحي {AdjustmentId}", adjustmentId);
        }
    }

    // ── التصفية والملخص ────────────────────────────────────────────────────────

    private void txtFilterValue_TextChanged(object? sender, EventArgs e) => _ApplyPreviewFilter();

    private void Filter_Changed(object? sender, EventArgs e) => _ApplyPreviewFilter();

    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        cbFilterBy.SelectedIndex = 0;
        cbStatus.SelectedIndex = 0;
        txtFilterValue.Clear();

        _ApplyPreviewFilter();
    }

    /// <summary>هل توجد تصفية نشطة الآن؟ (يفعّل زر «مسح التصفية» — RULE-N148).</summary>
    private bool _IsPreviewFilterActive()
        => !string.IsNullOrWhiteSpace(txtFilterValue.Text)
           || cbFilterBy.SelectedIndex > 0
           || cbStatus.SelectedIndex > 0;

    /// <summary>
    /// تصفية فورية عبر <c>DataView.RowFilter</c> آمن التهريب (RULE-N60): عمود معروف من ثوابت الكود
    /// بقيمة المستخدم مهرَّبة عبر <see cref="RowFilterHelper"/>، وشرط الحالة من قيمة ثابتة آمنة.
    /// </summary>
    private void _ApplyPreviewFilter()
    {
        try
        {
            string text = txtFilterValue.Text.Trim();

            string? textCondition = null;
            if (text.Length > 0)
            {
                string column = cbFilterBy.SelectedIndex switch
                {
                    1 => "Barcode",
                    2 => "Category",
                    3 => "Unit",
                    4 => "Description",
                    _ => "Name"
                };

                textCondition = RowFilterHelper.Like(column, text);
            }

            string? statusCondition = cbStatus.SelectedIndex switch
            {
                1 => RowFilterHelper.EqualsText("Status", "مقبول"),
                2 => RowFilterHelper.EqualsText("Status", "خطأ"),
                _ => null
            };

            _dtPreview.DefaultView.RowFilter = RowFilterHelper.Build(new[] { textCondition, statusCondition });
        }
        catch (Exception ex)
        {
            Log.Error(ex, "تعذر تصفية معاينة استيراد الأصناف");
            _dtPreview.DefaultView.RowFilter = string.Empty;
            clsDialogs.Warning("تعذر تطبيق التصفية على المعاينة.");
        }

        _UpdateSummary();
        _UpdateButtonsState();
    }

    /// <summary>RULE-N61 — شريط الملخص: المعروض من الإجمالي + المقبولة/المرفوضة + حالة «لا توجد بيانات».</summary>
    private void _UpdateSummary()
    {
        int total = _dtPreview.Rows.Count;
        int shown = _dtPreview.DefaultView.Count;
        int accepted = 0;
        int rejected = 0;

        foreach (DataRow row in _dtPreview.Rows)
        {
            if (row["IsValid"] is true) accepted++;
            else rejected++;
        }

        lblCount.Text = $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)}";
        lblSummary.Text = $"المقبولة: {clsFormat.Number(accepted)} · المرفوضة: {clsFormat.Number(rejected)}";

        lblNoData.Visible = shown == 0;
        if (shown == 0)
        {
            lblNoData.Text = total == 0
                ? "لا توجد بيانات — اختر ملف Excel لبدء المعاينة"
                : "لا توجد صفوف مطابقة للتصفية الحالية";
        }
    }

    // ── تلوين حالة الصفوف ──────────────────────────────────────────────────────

    private void _ApplyGridColors()
    {
        string currentFilter = _dtPreview.DefaultView.RowFilter;

        try
        {
            // إزالة التصفية مؤقتاً لتلوين كل الصفوف لا المعروض منها فقط.
            _dtPreview.DefaultView.RowFilter = string.Empty;

            foreach (DataGridViewRow row in dgvPreview.Rows)
            {
                var status = GridRowHelper.GetText(row, "Status");
                if (status == "خطأ") row.DefaultCellStyle.BackColor = GreenThemeHelper.StatusDangerBack;
                else row.DefaultCellStyle.BackColor = Color.Empty;   // الصف السليم يورّث تنسيق الشبكة (RULE-N51a)
            }
        }
        finally
        {
            _dtPreview.DefaultView.RowFilter = currentFilter;
        }
    }

    // ── الأوامر ────────────────────────────────────────────────────────────────

    /// <summary>
    /// «توليد باركود للأصناف الفارغة»: يمنح كل صف بلا باركود باركوداً للوحدة الأساسية،
    /// مع سؤال البيت الواحد <see cref="_BarcodeRefusalAsync"/> قبل الإسناد وحدّ محدود للمحاولات.
    /// </summary>
    private async void btnGenerateBarcodes_Click(object sender, EventArgs e)
    {
        if (_isBusy) return;

        _SetBusy(true);
        try
        {
            int failedRows = 0;

            foreach (DataRow row in _dtPreview.Rows)
            {
                if (!string.IsNullOrWhiteSpace(_TextOf(row, "Barcode"))) continue;

                string? freeCode = null;
                for (int attempt = 0; attempt < MaxGeneratedBarcodeAttempts; attempt++)
                {
                    string candidate = $"629{_generatedBarcodeSeq++}";

                    // لا يُسند كود يتصادم مع باركود صف آخر في المعاينة نفسها.
                    if (_CountPreviewMatches("Barcode", candidate) > 0) continue;

                    if (await _BarcodeRefusalAsync(candidate) is null)
                    {
                        freeCode = candidate;
                        break;
                    }
                }

                if (freeCode is null)
                {
                    failedRows++;
                    _RejectPreviewRow(row,
                        "تعذر توليد باركود حرّ للوحدة الأساسية — كل المرشحات مستخدمة، أدخل الباركود يدوياً في الملف");
                    continue;
                }

                row["Barcode"] = freeCode;

                // إعادة التحقق من نفس البيت: الصف الذي كان مرفوضاً لسبب آخر لا يُقبل لمجرد توليد باركود له.
                _ValidatePreviewRow(row);
                if (row["IsValid"] is true)
                    row["Message"] = "تم توليد باركود للوحدة الأساسية";
            }

            if (failedRows > 0)
                clsDialogs.Warning($"تعذر توليد باركود لـ{clsFormat.Number(failedRows)} صفاً — راجع عمود «ملاحظات».", "توليد الباركود");

            _ApplyGridColors();
            _ApplyPreviewFilter();
        }
        catch (Exception ex)
        {
            // حدّ الخطأ الوحيد للمعالج غير المتزامن (RULE-N25) — لا try/catch داخل حكم الباركود نفسه.
            Log.Error(ex, "خطأ أثناء توليد باركود الوحدة الأساسية في استيراد الأصناف");
            clsDialogs.Error("تعذر توليد الباركود. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }
    }

    private async void btnSave_Click(object sender, EventArgs e)
    {
        if (_isBusy) return;

        // RULE-N180…N183 — الحقول المطلوبة: ملف مختار + مخزن عند وجود كمية افتتاحية.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        _SetBusy(true);
        bool closeAfterSuccess = false;
        try
        {
            // مسار «الاعتماد»: نفس حكم الباركود من البيت الواحد قبل أي إنشاء.
            await _ValidateBarcodesAsync();
            _ApplyGridColors();
            _ApplyPreviewFilter();

            var validRows = _dtPreview.Rows.Cast<DataRow>().Where(r => r["IsValid"] is true).ToList();
            if (validRows.Count == 0)
            {
                clsDialogs.Warning("لا توجد أصناف صالحة للاعتماد. راجع عمود «ملاحظات» لمعرفة سبب الرفض.");
                return;
            }

            int openingRows = validRows.Count(r => _DecimalOf(r, "Qty") > 0m);
            short? warehouseId = cmbWarehouse.SelectedValue is short selectedWarehouse && selectedWarehouse > 0
                ? selectedWarehouse
                : null;

            if (openingRows > 0 && warehouseId is null)
            {
                clsDialogs.Warning("يرجى اختيار المخزن لترحيل الرصيد الافتتاحي.");
                cmbWarehouse.Focus();
                return;
            }

            string warehouseName = (cmbWarehouse.SelectedItem as WarehouseDto)?.Name ?? string.Empty;

            var confirmMessage = new StringBuilder();
            confirmMessage.AppendLine($"سيتم إنشاء {clsFormat.Number(validRows.Count)} صنفاً من صفوف المعاينة الصالحة.");
            if (openingRows > 0)
            {
                confirmMessage.AppendLine(
                    $"عدد الأصناف ذات الرصيد الافتتاحي: {clsFormat.Number(openingRows)}، " +
                    $"وسيُرحَّل الرصيد الافتتاحي كتسوية «بضاعة أول المدة» في المخزن «{warehouseName}».");
            }
            confirmMessage.AppendLine("هل تريد المتابعة؟");

            Cursor = Cursors.Default;
            bool confirmed = clsDialogs.Confirm(confirmMessage.ToString().TrimEnd(), "تأكيد استيراد الأصناف");
            Cursor = Cursors.WaitCursor;
            if (!confirmed) return;

            int totalBefore = _dtPreview.Rows.Count;
            var productService = _serviceProvider.GetRequiredService<IProductDesktopService>();

            int successCount = 0;                                 // اسم + تصنيف + وحدة + أسعار
            int incompleteCount = 0;                              // أُنشئ الصنف وتعذرت وحدته/سعره
            var refusals = new List<string>();                    // رفض كامل قبل الإنشاء
            var incompleteReasons = new List<string>();           // الصنف أُنشئ ناقصاً
            var createdRows = new List<DataRow>();                // صفوف أُنشئت أصنافها ⇒ تُزال من المعاينة
            var openingLines = new List<(int ProductUnitId, decimal Quantity, decimal UnitCost, DateTime? ExpiryDate, string ProductName)>();

            foreach (var r in validRows)
            {
                string name = _TextOf(r, "Name");
                string barcode = _TextOf(r, "Barcode");
                string categoryName = _TextOf(r, "Category");
                string unitName = _TextOf(r, "Unit");
                decimal salePrice = _DecimalOf(r, "SalePrice");
                decimal cost = _DecimalOf(r, "Cost");
                decimal? wholesalePrice = _NullableDecimalOf(r, "WholesalePrice");
                decimal? maxDiscount = _NullableDecimalOf(r, "MaxDiscount");
                decimal reorderLevel = _DecimalOf(r, "ReorderLevel");
                bool trackExpiry = r["TrackExpiry"] is bool track && track;
                short? expiryAlertDays = r["ExpiryAlertDays"] is short alert ? alert : null;
                string? location = _NullableTextOf(r, "Location");
                string? foreignName = _NullableTextOf(r, "ForeignName");
                string? description = _NullableTextOf(r, "Description");
                decimal qty = _DecimalOf(r, "Qty");
                DateTime? expiryDate = trackExpiry && r["ExpiryDate"] is DateTime dt ? dt.Date : null;

                // (1) التصنيف يُحلّ بالاسم من الدليل.
                var category = _categories.FirstOrDefault(c => c.Name.SameText(categoryName));
                if (category is null)
                {
                    _RejectPreviewRow(r, $"التصنيف «{categoryName}» غير مسجل في دليل التصنيفات");
                    refusals.Add($"الصنف «{name}»: التصنيف «{categoryName}» غير مسجل");
                    continue;
                }

                // (2) الوحدة تُحلّ بالاسم أو الرمز من الدليل.
                var unit = _units.FirstOrDefault(u => u.Name.SameText(unitName) || (u.Symbol ?? string.Empty).SameText(unitName));
                if (unit is null)
                {
                    _RejectPreviewRow(r, $"الوحدة «{unitName}» غير مسجلة في دليل الوحدات");
                    refusals.Add($"الصنف «{name}»: الوحدة «{unitName}» غير مسجلة");
                    continue;
                }

                // (3) الصنف بحقوله الحقيقية من الصف.
                var req = new CreateProductRequest(
                    Name: name,
                    CategoryId: category.Id,
                    Description: description,
                    ReorderLevel: reorderLevel,
                    TrackExpiry: trackExpiry,
                    ImagePath: null,
                    ForeignName: foreignName,
                    LocationInStore: location,
                    ExpiryAlertDays: expiryAlertDays);

                var res = await productService.CreateAsync(req);
                if (!res.IsSuccess || res.Value is not { } product)
                {
                    string reason = res.Error ?? "تعذر الاعتماد";
                    _RejectPreviewRow(r, reason);
                    refusals.Add($"الصنف «{name}»: {reason}");
                    Log.Warning("تعذر اعتماد صنف مستورد: {ProductName} — {Error}", name, res.Error);
                    continue;
                }

                createdRows.Add(r);

                // (4) الوحدة الأساسية بأسعارها وباركودها وخصمها.
                var unitRes = await productService.AddProductUnitAsync(product.Id, new AddProductUnitRequest(
                    UnitId: (short)unit.Id,
                    Factor: 1m,
                    IsBaseUnit: true,
                    Barcode: string.IsNullOrEmpty(barcode) ? null : barcode,
                    SalePrice: salePrice,
                    WholesalePrice: wholesalePrice,
                    CostPrice: cost,
                    MaxDiscountAmount: maxDiscount));

                if (!unitRes.IsSuccess || unitRes.Value is null)
                {
                    string reason = unitRes.Error ?? "تعذر تسجيل الوحدة والسعر";
                    incompleteCount++;

                    // لا يبقى صنف نشط بلا وحدة: تُحاول إعادة التعطيل تلقائياً.
                    bool deactivated = false;
                    try
                    {
                        var deactivateResult = await productService.DeactivateAsync(product.Id);
                        deactivated = deactivateResult.IsSuccess;
                        if (!deactivated)
                            Log.Warning("تعذر تعطيل الصنف {ProductId} بعد فشل تسجيل وحدته: {Error}", product.Id, deactivateResult.Error);
                    }
                    catch (Exception deactivateEx)
                    {
                        Log.Error(deactivateEx, "خطأ أثناء محاولة تعطيل الصنف {ProductId} بعد فشل تسجيل وحدته", product.Id);
                    }

                    string deactivationNote = deactivated
                        ? "أُعيد تعطيل الصنف تلقائياً."
                        : "تعذر تعطيل الصنف تلقائياً — يرجى تعطيله يدوياً من دليل الأصناف.";

                    _RejectPreviewRow(r, $"أُنشئ الصنف لكن لم تُسجَّل وحدته وسعره: {reason} — {deactivationNote}");
                    incompleteReasons.Add($"الصنف «{name}» أُنشئ بلا وحدة/سعر: {reason} — {deactivationNote}");
                    Log.Error("تعذر إضافة وحدة الصنف المستورد {ProductId}: {Error}", product.Id, unitRes.Error);
                    continue;
                }

                successCount++;

                if (qty > 0m)
                    openingLines.Add((unitRes.Value.Id, qty, cost, expiryDate, name));
            }

            // (5) الرصيد الافتتاحي: تسوية «بضاعة أول المدة» تُنشأ وتُملأ ثم تُرحَّل.
            string? openingStockError = null;
            string? openingDocumentNo = null;

            if (openingLines.Count > 0)
            {
                var adjustmentService = _serviceProvider.GetRequiredService<IInventoryAdjustmentDesktopService>();

                var createResult = await adjustmentService.CreateAsync(new CreateInventoryAdjustmentRequest(
                    WarehouseId: warehouseId!.Value,
                    AdjustmentType: (byte)SalesSystem.Common.Enums.InventoryAdjustmentType.Opening));

                if (!createResult.IsSuccess || createResult.Value is null)
                {
                    openingStockError = createResult.Error ?? "تعذر إنشاء تسوية بضاعة أول المدة";
                    Log.Warning("تعذر إنشاء تسوية الرصيد الافتتاحي: {Error}", createResult.Error);
                }
                else
                {
                    int adjustmentId = createResult.Value.Id;
                    bool linesOk = true;
                    string? lineError = null;

                    foreach (var line in openingLines)
                    {
                        var addLineResult = await adjustmentService.AddLineAsync(adjustmentId,
                            new AddInventoryAdjustmentLineRequest(
                                adjustmentId,
                                line.ProductUnitId,
                                ExpectedQuantity: 0m,
                                ActualQuantity: line.Quantity,
                                UnitCost: line.UnitCost,
                                ExpiryDate: line.ExpiryDate));

                        if (!addLineResult.IsSuccess)
                        {
                            linesOk = false;
                            lineError = addLineResult.Error ?? "تعذر إضافة سطر إلى تسوية بضاعة أول المدة";
                            Log.Warning("تعذر إضافة سطر الرصيد الافتتاحي للصنف {ProductName}: {Error}", line.ProductName, addLineResult.Error);
                            break;
                        }
                    }

                    if (!linesOk)
                    {
                        await _CancelAdjustmentDraftQuietlyAsync(adjustmentId);
                        openingStockError = lineError ?? "تعذر إضافة أحد أسطر الرصيد الافتتاحي";
                    }
                    else
                    {
                        var postResult = await adjustmentService.PostAsync(adjustmentId);
                        if (!postResult.IsSuccess)
                        {
                            await _CancelAdjustmentDraftQuietlyAsync(adjustmentId);
                            openingStockError = postResult.Error ?? "تعذر ترحيل تسوية بضاعة أول المدة";
                            Log.Warning("تعذر ترحيل تسوية الرصيد الافتتاحي {AdjustmentId}: {Error}", adjustmentId, postResult.Error);
                        }
                        else
                        {
                            openingDocumentNo = postResult.Value?.AdjustmentNo;
                        }
                    }
                }
            }

            // الصفوف التي أُنشئت أصنافها تُزال من المعاينة (حتى لو فشل الرصيد الافتتاحي) فلا يُعاد إرسالها.
            foreach (var createdRow in createdRows)
            {
                if (createdRow.RowState != DataRowState.Detached)
                    _dtPreview.Rows.Remove(createdRow);
            }

            int skippedCount = totalBefore - validRows.Count;
            var message = new StringBuilder();
            message.AppendLine($"تم استيراد {clsFormat.Number(successCount)} صنفاً كاملاً (الاسم · التصنيف · الوحدة الأساسية · باركود الوحدة · الأسعار).");

            if (openingLines.Count > 0)
            {
                if (openingStockError is null)
                {
                    string documentNo = string.IsNullOrWhiteSpace(openingDocumentNo)
                        ? string.Empty
                        : $" — رقم المستند: {openingDocumentNo}";
                    message.AppendLine($"تم ترحيل الرصيد الافتتاحي لـ{clsFormat.Number(openingLines.Count)} صنفاً كتسوية «بضاعة أول المدة»{documentNo}.");
                }
                else
                {
                    message.AppendLine($"تم إنشاء الأصناف لكن لم يُرحَّل الرصيد الافتتاحي: {openingStockError}");
                }
            }

            if (incompleteCount > 0)
            {
                message.AppendLine($"أُنشئ {clsFormat.Number(incompleteCount)} صنفاً بلا وحدة/سعر وأُزيلت صفوفها من المعاينة — التفاصيل:");
                foreach (var reason in incompleteReasons.Take(10))
                    message.AppendLine("• " + reason);
                if (incompleteReasons.Count > 10)
                    message.AppendLine($"• … و{clsFormat.Number(incompleteReasons.Count - 10)} حالة أخرى (راجع السجل).");
                Log.Warning("أصناف مستوردة أُنشئت بلا وحدة/سعر ({Count}): {Details}",
                    incompleteReasons.Count, string.Join(" | ", incompleteReasons));
            }

            if (refusals.Count > 0)
            {
                message.AppendLine($"لم يُستورد {clsFormat.Number(refusals.Count)} صنفاً، والأسباب:");
                foreach (var reason in refusals.Take(10))
                    message.AppendLine("• " + reason);
                if (refusals.Count > 10)
                    message.AppendLine($"• … و{refusals.Count - 10} سبب آخر في عمود «ملاحظات».");
            }

            if (skippedCount > 0)
                message.AppendLine($"{clsFormat.Number(skippedCount)} صفاً لم يُرسل لأنه غير صالح (سبب الرفض في عمود «ملاحظات»).");

            bool anyCreated = successCount > 0 || incompleteCount > 0;
            if (anyCreated)
                clsDialogs.Info(message.ToString().TrimEnd(), "نتيجة الاستيراد");
            else
                clsDialogs.Warning(message.ToString().TrimEnd(), "تعذر الاستيراد");

            _ApplyGridColors();
            _ApplyPreviewFilter();
            _UpdateModeHeader();

            if (anyCreated)
            {
                _serviceProvider.GetRequiredService<IEventBus>().Publish(new ProductChangedMessage(0));

                bool cleanSuccess = skippedCount == 0
                    && refusals.Count == 0
                    && incompleteCount == 0
                    && openingStockError is null
                    && successCount > 0;

                // الإغلاق فقط عند استيراد نظيف تماماً؛ وإلا تبقى الشاشة ليرى المستخدم أسباب الرفض سطراً بسطر.
                // يُرفع العلم هنا ثم يُغلق **بعد** finally حيث خُفّض الانشغال — وإلا ألغى حارس FormClosing الإغلاق.
                closeAfterSuccess = cleanSuccess;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ أثناء اعتماد الأصناف المستوردة");
            clsDialogs.Error("تعذر اعتماد الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }

        if (closeAfterSuccess && !IsDisposed)
            Close();
    }

    /// <summary>RULE-N25 — لا إغلاق للشاشة أثناء اعتماد/استيراد جارٍ.</summary>
    private void frmImportProductsExcel_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isBusy) e.Cancel = true;
    }

    /// <summary>يوسم صف المعاينة برفض قاطع («خطأ») وسببه (لا يُرسَل ولا يبقى «مقبولاً» في العدّ).</summary>
    private void _RejectPreviewRow(DataRow row, string reason)
    {
        row["Status"] = "خطأ";
        row["Message"] = reason;
        row["IsValid"] = false;
    }

    /// <summary>تنزيل قالب Excel بالرؤوس الجديدة + ورقة «تعليمات» مختصرة (RTL · رؤوس عريضة · تجميد الصف الأول).</summary>
    private void btnDownloadTemplate_Click(object sender, EventArgs e)
    {
        if (_isBusy) return;

        using var sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", FileName = "نموذج_استيراد_الاصناف.xlsx" };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        _SetBusy(true);
        try
        {
            using var wb = new XLWorkbook();

            var ws = wb.Worksheets.Add("الأصناف");
            ws.RightToLeft = true;

            for (int i = 0; i < TemplateHeaders.Length; i++)
                ws.Cell(1, i + 1).Value = TemplateHeaders[i];

            ws.Row(1).Style.Font.Bold = true;
            ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Row(1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.SheetView.FreezeRows(1);

            for (int i = 0; i < TemplateHeaders.Length; i++)
                ws.Column(i + 1).Width = Math.Clamp(TemplateHeaders[i].Length + 6, 16, 34);

            var wsHelp = wb.Worksheets.Add("تعليمات");
            wsHelp.RightToLeft = true;
            wsHelp.Column(1).Width = 110;

            var instructions = new[]
            {
                "تعليمات استيراد الأصناف من Excel",
                "1) اسم الصنف إلزامي، ولا يتكرر داخل الملف، ولا يكون موجوداً مسبقاً في النظام.",
                "2) التصنيف إلزامي ويجب أن يكون تصنيفاً مسجلاً في النظام.",
                "3) الوحدة الأساسية إلزامية ويجب أن تكون وحدة مسجلة في النظام (بالاسم أو الرمز).",
                "4) باركود الوحدة الأساسية اختياري، وإذا كُتب فيجب أن يكون فريداً على مستوى وحدات كل الأصناف.",
                "5) الكميات والأسعار والخصم المسموح به ونقطة إعادة الطلب ونقطة التنبيه بالانتهاء يجب ألا تكون سالبة.",
                "6) عمود «الصنف ينتهي؟»: اكتب «نعم» أو «لا»، وإذا كانت «نعم» مع كمية افتتاحية أكبر من صفر فتاريخ الانتهاء إلزامي.",
                "7) الرصيد الافتتاحي (الكمية الافتتاحية أكبر من صفر) يتطلب اختيار مخزن في الشاشة، ويُرحَّل كتسوية «بضاعة أول المدة».",
                "8) الرؤوس تُقرأ بالأسماء لا بالترتيب، ويمكن استخدام أسماء القالب القديمة.",
                "9) الصفوف الفارغة تماماً تُتجاهل.",
                "10) اكتب الأرقام كخلايا رقمية بلا فواصل آلاف نصية؛ الخلايا النصية غير الرقمية أو الملتبسة تُرفض ولا تُحوَّل إلى صفر."
            };

            for (int i = 0; i < instructions.Length; i++)
                wsHelp.Cell(i + 1, 1).Value = instructions[i];

            wsHelp.Cell(1, 1).Style.Font.Bold = true;
            wsHelp.Cell(1, 1).Style.Font.FontSize = 13;

            wb.SaveAs(sfd.FileName);
            clsDialogs.Success("تم حفظ نموذج الاستيراد.");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في إنشاء نموذج الاستيراد");
            clsDialogs.Error("تعذر حفظ النموذج. يرجى إعادة المحاولة.");
        }
        finally
        {
            _SetBusy(false);
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    // ── قائمة سطر السياق (RULE-N23) ────────────────────────────────────────────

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
            Log.Error(ex, "تعذر نسخ قيمة خلية من معاينة استيراد الأصناف");
            clsDialogs.Error("تعذر نسخ القيمة. يرجى إعادة المحاولة.");
        }
    }

    /// <summary>«توليد الباركود المفقود»: يستدعي زر «توليد باركود» الموجود نفسه بلا منطق مكرّر.</summary>
    private void tsmiGenerateMissingBarcode_Click(object? sender, EventArgs e)
    {
        if (btnGenerateBarcodes.Enabled)
            btnGenerateBarcodes.PerformClick();
    }

    // ── قراءة قيم صف المعاينة ──────────────────────────────────────────────────

    private static string _TextOf(DataRow row, string column)
        => (row[column]?.ToString() ?? string.Empty).Trim();

    private static string? _NullableTextOf(DataRow row, string column)
    {
        string text = _TextOf(row, column);
        return text.Length == 0 ? null : text;
    }

    private static decimal _DecimalOf(DataRow row, string column)
        => row[column] is decimal value ? value : 0m;

    private static decimal? _NullableDecimalOf(DataRow row, string column)
        => row[column] is decimal value ? value : null;

    // ── العنوان والثيم ─────────────────────────────────────────────────────────

    /// <summary>RULE-N44 — مؤشر المرحلة: قبل المعاينة «اختر الملف»، وبعدها «مراجعة المعاينة (N صفاً)».</summary>
    private void _UpdateModeHeader()
    {
        int count = _dtPreview.Rows.Count;
        lblMode.Text = count > 0
            ? $"استيراد الأصناف — مراجعة المعاينة ({clsFormat.Number(count)} صفاً)"
            : "استيراد الأصناف من ملف Excel — اختر الملف";
    }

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
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Quantity, "colQty", "colReorderLevel");
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Money, "colCost", "colSalePrice", "colWholesalePrice", "colMaxDiscount");
        GridFormatHelper.ApplyColumn(dgvPreview, "colExpiryDate", GridFormatKind.DateDayMonthYear);
        if (dgvPreview.Columns["colExpiryDate"] is { } expiryColumn)
            expiryColumn.DefaultCellStyle.NullValue = "—";

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }
}
