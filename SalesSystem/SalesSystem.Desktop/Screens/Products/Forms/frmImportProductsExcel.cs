using System.Data;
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
/// استيراد الأصناف من ملف Excel فقط (بلا رصيد افتتاحي ولا تاريخ انتهاء ولا مخزن):
/// اختيار الملف ← معاينة الصفوف ← اعتماد.
/// الشاشة عرض وتنظيم فقط: قراءة الملف والتحقق من الصفوف وتمرير الطلبات تبقى كما هي،
/// وكل ما يمسّ الخادم يمرّ عبر العقد المكتبي <see cref="IProductDesktopService"/> (RULE-N06).
/// الأرصدة الافتتاحية تُستورد من الشاشة المستقلة «استيراد أرصدة افتتاحية من Excel».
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
        "ملاحظات"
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
    };

    /// <summary>
    /// رؤوس الرصيد الافتتاحي القديمة (قالب ما قبل فصل الأرصدة الافتتاحية): وجود أي منها في الملف
    /// ⇒ **رفض الملف** برسالة توجّه المستخدم إلى شاشة «استيراد أرصدة افتتاحية من Excel» — ممنوع تجاهلها
    /// بصمت حتى لا يُفقد رصيد المستخدم.
    /// </summary>
    private static readonly HashSet<string> LegacyOpeningStockHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "الكمية الافتتاحية",
        "رصيد افتتاحي",
        "Opening Qty",
        "تاريخ الانتهاء",
        "الانتهاء",
        "Expiry Date"
    };

    // ── صفوف القالب وثوابت صف المثال ───────────────────────────────────────────

    private const int TemplateTitleRow = 1;
    private const int TemplateExampleRow = 2;
    private const int TemplateHeaderRow = 3;
    private const int TemplateFirstDataRow = 4;
    private const int TemplateDataRowCount = 200;
    private const int MaxHeaderSearchRows = 10;

    private const string ExampleProductName = "مثال — عدّل الاسم قبل الاستيراد";
    private const string ExampleDescription = "صف مثال — انسخ الصف وعدّل الاسم والبيانات قبل الاستيراد؛ يُستبعد تلقائياً ما دام لم يُعدَّل";
    private const string FallbackCategoryName = "عام";
    private const string FallbackUnitName = "قطعة";
    private const string GeneratedBarcodeMessage = "تم توليد باركود للوحدة الأساسية";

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
            new RequiredField(txtFilePath, "يجب اختيار ملف إكسل أولاً"));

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
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.ColumnIndex >= dgvPreview.Columns.Count) return;

        var col = dgvPreview.Columns[e.ColumnIndex];
        if (!string.Equals(col.DataPropertyName, "TrackExpiry", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(col.Name, "colTrackExpiry", StringComparison.OrdinalIgnoreCase))
            return;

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
            // الدلائل إلزامية قبل التحقق: التصنيف والوحدة والصنف الموجود بالنظام.
            if (!await _LoadLookupsAsync())
            {
                _ClearPreview(clearPath: true);
                clsDialogs.Error("تعذر تحميل دليل التصنيفات والوحدات والأصناف، فلا يمكن التحقق من الملف الآن. يرجى إعادة المحاولة.");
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
    /// تحميل دلائل التصنيفات والوحدات وقائمة الأصناف القائمة (بما فيها المعطّلة)
    /// عبر العقود المكتبية فقط. يُرجع <c>false</c> إذا تعذر تحميل أي دليل — فلا يُتحقق من الملف بقائمة فارغة.
    /// </summary>
    private async Task<bool> _LoadLookupsAsync()
    {
        var categoryRes = await _serviceProvider.GetRequiredService<ICategoryDesktopService>().GetAllAsync();
        var unitRes = await _serviceProvider.GetRequiredService<IUnitDesktopService>().GetAllAsync();
        var productRes = await _serviceProvider.GetRequiredService<IProductDesktopService>().GetAllAsync(includeInactive: true);

        if (!categoryRes.IsSuccess || categoryRes.Value is null ||
            !unitRes.IsSuccess || unitRes.Value is null ||
            !productRes.IsSuccess || productRes.Value is null)
        {
            Log.Warning("تعذر تحميل دلائل الاستيراد: التصنيفات={CategoryError} الوحدات={UnitError} الأصناف={ProductError}",
                categoryRes.Error, unitRes.Error, productRes.Error);
            return false;
        }

        _categories = categoryRes.Value.ToList();
        _units = unitRes.Value.ToList();
        _existingProductNames = new HashSet<string>(
            productRes.Value
                .Select(p => (p.Name ?? string.Empty).Trim())
                .Where(n => n.Length > 0),
            StringComparer.OrdinalIgnoreCase);

        return true;
    }

    /// <summary>
    /// يقرأ ملف Excel ويبني صفوف المعاينة ويتحقق منها. يُرجع <c>false</c> عند فشل القراءة
    /// أو الملف الفارغ أو وجود رؤوس رصيد افتتاحي قديمة أو نقص الرؤوس الإلزامية أو غياب صفوف البيانات.
    /// <para>
    /// صف الرؤوس يُبحث عنه في أول 10 صفوف مستخدمة (لا يُفترض الصف الأول: قبله صف شرح وصف مثال)،
    /// وكل الصفوف قبل صف الرؤوس تُتجاهل برمجياً، ونسخة صف المثال بعد الرؤوس تُتجاهل بصمت.
    /// </para>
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

            int lastCol = usedRange.RangeAddress.LastAddress.ColumnNumber;
            var headerCandidates = usedRows.Take(MaxHeaderSearchRows).ToList();

            // (1) البحث عن صف الرؤوس بالاسم في أول 10 صفوف مستخدمة (صف يحتوي الرؤوس الإلزامية الثلاثة).
            int headerRowNo = -1;
            Dictionary<string, int>? columnMap = null;

            foreach (var row in headerCandidates)
            {
                var candidateMap = ExcelCellReadHelper.ReadHeaderMap(
                    ws, row.RowNumber(), lastCol, HeaderAliases, RequiredHeaders, out var candidateMissing);
                if (candidateMissing.Count != 0) continue;

                headerRowNo = row.RowNumber();
                columnMap = candidateMap;
                break;
            }

            if (headerRowNo < 0 || columnMap is null)
            {
                // لا صف رؤوس صالح: إن كان الملف يحمل رؤوس الرصيد الافتتاحي القديمة فوجّه المستخدم للشاشة المخصصة.
                string? legacyHeader = _FindLegacyOpeningHeader(ws, headerCandidates, lastCol);
                if (legacyHeader is not null)
                {
                    _WarnLegacyOpeningHeaders(legacyHeader);
                    return false;
                }

                _ = ExcelCellReadHelper.ReadHeaderMap(
                    ws, usedRows[0].RowNumber(), lastCol, HeaderAliases, RequiredHeaders, out var missingHeaders);
                clsDialogs.Warning(
                    $"الملف لا يحتوي على الأعمدة الإلزامية التالية: {string.Join("، ", missingHeaders)}.\nيرجى استخدام قالب الاستيراد الصحيح.",
                    "أعمدة ناقصة");
                return false;
            }

            // (2) ملف بالقالب القديم (به عمود كمية افتتاحية/تاريخ انتهاء) ⇒ رفض صريح — لا تجاهل صامت.
            string? legacyHeaderInHeaderRow = _FindLegacyHeaderInRow(ws, headerRowNo, lastCol);
            if (legacyHeaderInHeaderRow is not null)
            {
                _WarnLegacyOpeningHeaders(legacyHeaderInHeaderRow);
                return false;
            }

            // (3) كل الصفوف قبل صف الرؤوس (شرح/مثال) تُتجاهل برمجياً، ويُقرأ صف المثال (إن وُجد) للتعرّف على نسخه الملصوقة.
            var exampleSignature = _ReadExampleSignature(ws, headerRowNo, columnMap);

            foreach (var row in usedRows.Where(r => r.RowNumber() > headerRowNo))
            {
                int rowNo = row.RowNumber();
                if (ExcelCellReadHelper.IsRowEmpty(ws, rowNo, lastCol)) continue;   // الصفوف الفارغة تماماً تُتجاهل
                if (_IsExampleRow(ws, rowNo, columnMap, exampleSignature)) continue;   // نسخة صف المثال تُتجاهل بصمت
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

    // ── صف الرؤوس وصف المثال والرؤوس القديمة ────────────────────────────────────

    /// <summary>يرجع أول رأس رصيد افتتاحي قديم موجود في صف رؤوس معيّن، أو <c>null</c> إن لم يوجد.</summary>
    private static string? _FindLegacyHeaderInRow(IXLWorksheet ws, int rowNo, int lastCol)
    {
        for (int col = 1; col <= lastCol; col++)
        {
            string header = ws.Cell(rowNo, col).GetString().Trim();
            if (header.Length > 0 && LegacyOpeningStockHeaders.Contains(header)) return header;
        }

        return null;
    }

    /// <summary>يرجع أول رأس رصيد افتتاحي قديم موجود في الصفوف المرشّحة للرؤوس، أو <c>null</c>.</summary>
    private static string? _FindLegacyOpeningHeader(IXLWorksheet ws, IEnumerable<IXLRangeRow> rows, int lastCol)
    {
        foreach (var row in rows)
        {
            string? header = _FindLegacyHeaderInRow(ws, row.RowNumber(), lastCol);
            if (header is not null) return header;
        }

        return null;
    }

    /// <summary>رسالة الرفض الصريحة لملف يحمل رؤوس الرصيد الافتتاحي القديمة.</summary>
    private static void _WarnLegacyOpeningHeaders(string offendingHeader)
    {
        clsDialogs.Warning(
            $"هذا الملف يحتوي على العمود «{offendingHeader}» الخاص بالرصيد الافتتاحي، ولم تعد شاشة استيراد الأصناف تستورد الكمية الافتتاحية أو تاريخ الانتهاء.\n" +
            "احفظ الأصناف بقالبها الجديد بلا أعمدة الرصيد الافتتاحي، ثم أدخل الكميات الافتتاحية من شاشة «استيراد أرصدة افتتاحية من Excel».\n" +
            "لم يُستورد أي صف.",
            "أعمدة رصيد افتتاحي غير مدعومة");
    }

    /// <summary>
    /// يقرأ قيم صف المثال الموجود أعلى صف الرؤوس (إن وُجد) لتُقارن بها صفوف البيانات —
    /// فنسخة صف المثال الملصوقة تُعرف تماماً بأي تصنيف/وحدة نشطين استُخدما وقت تنزيل القالب.
    /// </summary>
    private static Dictionary<string, string>? _ReadExampleSignature(
        IXLWorksheet ws, int headerRowNo, IReadOnlyDictionary<string, int> columnMap)
    {
        if (headerRowNo <= 1) return null;

        int exampleRowNo = headerRowNo - 1;

        // لا يُعتبر الصف مثالاً إلا إذا حمل اسم المثال أو وصفه — فلا يُتجاهل صف بيانات حقيقي أعلى الرؤوس في ملف غريب.
        string nameValue = columnMap.TryGetValue("Name", out int nameCol)
            ? ExcelCellReadHelper.NormalizeForCompare(ws.Cell(exampleRowNo, nameCol))
            : string.Empty;
        string descriptionValue = columnMap.TryGetValue("Description", out int descriptionCol)
            ? ExcelCellReadHelper.NormalizeForCompare(ws.Cell(exampleRowNo, descriptionCol))
            : string.Empty;

        if (!_LooksLikeExampleRow(nameValue, descriptionValue))
        {
            return null;
        }

        var signature = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        bool hasValue = false;

        foreach (var (field, col) in columnMap)
        {
            string value = ExcelCellReadHelper.NormalizeForCompare(ws.Cell(exampleRowNo, col));
            if (value.Length > 0) hasValue = true;
            signature[field] = value;
        }

        return hasValue ? signature : null;
    }

    /// <summary>
    /// هل هذا الصف نسخة مطابقة لصف المثال؟ (1) تطابق كامل مُطبَّع مع صف المثال المقروء من أعلى الرؤوس
    /// في نفس الملف، أو (2) حمل اسم صف المثال أو وصفه بالثوابت (مثل فرع التوقيع) — فلا يُشترط تطابق
    /// التصنيف/الوحدة لأن صف المثال يحمل أول تصنيف/وحدة نشطين لا الثابتين الاحتياطيين.
    /// </summary>
    private static bool _IsExampleRow(
        IXLWorksheet ws,
        int rowNo,
        IReadOnlyDictionary<string, int> columnMap,
        IReadOnlyDictionary<string, string>? exampleSignature)
    {
        if (columnMap.Count == 0) return false;

        // (1) مطابقة كاملة مع صف المثال كما هو مكتوب في نفس الملف.
        if (exampleSignature is not null && exampleSignature.Count > 0)
        {
            bool matchesFileExample = true;
            foreach (var (field, col) in columnMap)
            {
                if (!exampleSignature.TryGetValue(field, out string? expected) ||
                    !string.Equals(ExcelCellReadHelper.NormalizeForCompare(ws.Cell(rowNo, col)), expected, StringComparison.OrdinalIgnoreCase))
                {
                    matchesFileExample = false;
                    break;
                }
            }

            if (matchesFileExample) return true;
        }

        // (2) هوية صف المثال بالثوابت: اسم المثال أو وصفه (مثل فرع التوقيع أعلاه).
        string rowName = columnMap.TryGetValue("Name", out int rowNameCol)
            ? ExcelCellReadHelper.NormalizeForCompare(ws.Cell(rowNo, rowNameCol))
            : string.Empty;
        string rowDescription = columnMap.TryGetValue("Description", out int rowDescriptionCol)
            ? ExcelCellReadHelper.NormalizeForCompare(ws.Cell(rowNo, rowDescriptionCol))
            : string.Empty;

        return _LooksLikeExampleRow(rowName, rowDescription);
    }

    /// <summary>هل يحمل الزوج (الاسم · الوصف) بصمة صف المثال بالثوابت؟ — المكان الواحد للحكم في الموضعين.</summary>
    private static bool _LooksLikeExampleRow(string? name, string? description)
        => string.Equals(name, ExampleProductName, StringComparison.OrdinalIgnoreCase)
            || string.Equals(description, ExampleDescription, StringComparison.OrdinalIgnoreCase);

    /// <summary>الرؤوس الإلزامية لملف الأصناف (مفتاح الحقل ← التسمية العربية) — تُمرَّر لبيت خريطة الرؤوس.</summary>
    private static readonly (string Field, string Label)[] RequiredHeaders =
    {
        ("Name", "اسم الصنف"),
        ("Category", "التصنيف"),
        ("Unit", "الوحدة الأساسية")
    };

    /// <summary>يقرأ صف بيانات واحداً بقيم حقيقية (بلا افتراضيات ثابتة) ويخزّن أخطاء القراءة الرقمية/التاريخية.</summary>
    private void _AddPreviewRow(IXLWorksheet ws, int rowNo, IReadOnlyDictionary<string, int> columnMap)
    {
        IXLCell? Cell(string field) => columnMap.TryGetValue(field, out int col) ? ws.Cell(rowNo, col) : null;

        var parseErrors = new List<string>();

        string name = ExcelCellReadHelper.ReadText(Cell("Name"));
        string categoryName = ExcelCellReadHelper.ReadText(Cell("Category"));
        string unitName = ExcelCellReadHelper.ReadText(Cell("Unit"));
        string barcode = ExcelCellReadHelper.ReadText(Cell("Barcode"));
        string location = ExcelCellReadHelper.ReadText(Cell("Location"));
        string foreignName = ExcelCellReadHelper.ReadText(Cell("ForeignName"));
        string description = ExcelCellReadHelper.ReadText(Cell("Description"));

        // حدود أطوال الحقول (ProductConfiguration/ProductUnitConfiguration) — الصف الأطول يُرفض برسالة واضحة.
        if (name.Length > 200) parseErrors.Add("اسم الصنف أطول من الحد المسموح (200 حرف)");
        if (description.Length > 500) parseErrors.Add("الملاحظات أطول من الحد المسموح (500 حرف)");
        if (foreignName.Length > 200) parseErrors.Add("الاسم الأجنبي أطول من الحد المسموح (200 حرف)");
        if (location.Length > 100) parseErrors.Add("العنوان في المخزن أطول من الحد المسموح (100 حرف)");
        if (barcode.Length > 50) parseErrors.Add("باركود الوحدة الأساسية أطول من الحد المسموح (50 حرف)");

        decimal? cost = ExcelCellReadHelper.ReadDecimal(Cell("Cost"), "سعر التكلفة", parseErrors);
        if (cost < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر التكلفة»");

        decimal? salePrice = ExcelCellReadHelper.ReadDecimal(Cell("SalePrice"), "سعر التجزئة", parseErrors);
        if (salePrice < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر التجزئة»");

        decimal? wholesalePrice = ExcelCellReadHelper.ReadDecimal(Cell("WholesalePrice"), "سعر الجملة", parseErrors);
        if (wholesalePrice < 0m) parseErrors.Add("قيمة سالبة في عمود «سعر الجملة»");

        decimal? maxDiscount = ExcelCellReadHelper.ReadDecimal(Cell("MaxDiscount"), "الخصم المسموح به", parseErrors);
        if (maxDiscount < 0m) parseErrors.Add("قيمة سالبة في عمود «الخصم المسموح به»");

        decimal? reorderLevel = ExcelCellReadHelper.ReadDecimal(Cell("ReorderLevel"), "نقطة إعادة الطلب", parseErrors);
        if (reorderLevel < 0m) parseErrors.Add("قيمة سالبة في عمود «نقطة إعادة الطلب»");

        decimal? expiryAlertValue = ExcelCellReadHelper.ReadDecimal(Cell("ExpiryAlertDays"), "نقطة التنبيه بالانتهاء", parseErrors);
        if (expiryAlertValue < 0m) parseErrors.Add("قيمة سالبة في عمود «نقطة التنبيه بالانتهاء»");

        short? expiryAlertDays = null;
        if (expiryAlertValue is >= 0m)
        {
            if (expiryAlertValue.Value != decimal.Truncate(expiryAlertValue.Value))
                parseErrors.Add("نقطة التنبيه بالانتهاء يجب أن تكون عدداً صحيحاً");
            else if (expiryAlertValue > short.MaxValue)
                parseErrors.Add("قيمة «نقطة التنبيه بالانتهاء» أكبر من الحد المسموح");
            else
                expiryAlertDays = (short)expiryAlertValue.Value;
        }

        bool trackExpiry = false;
        if (!ExcelCellReadHelper.TryReadTrackExpiry(Cell("TrackExpiry"), out trackExpiry))
            parseErrors.Add("قيمة غير صالحة في عمود «الصنف ينتهي؟» — استخدم «نعم» أو «لا»");

        var dr = _dtPreview.NewRow();
        dr["RowNo"] = rowNo;
        dr["Name"] = name;
        dr["Category"] = categoryName;
        dr["Unit"] = unitName;
        dr["Barcode"] = barcode;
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

    // ── تحقق صف المعاينة (بيت واحد يُستهلك عند القراءة وعند إعادة التحقق) ─────────

    /// <summary>يحلّ التصنيف بالاسم (بلا حساسية لحالة الأحرف) من دليل التصنيفات — مصدر واحد لحكم التصنيف.</summary>
    private CategoryDto? _ResolveCategory(string? name)
        => _categories.FirstOrDefault(c => c.Name.SameText(name));

    /// <summary>يحلّ الوحدة بالاسم أو الرمز (بلا حساسية لحالة الأحرف) من دليل الوحدات — مصدر واحد لحكم الوحدة.</summary>
    private UnitDto? _ResolveUnit(string? name)
        => _units.FirstOrDefault(u => u.Name.SameText(name) || (u.Symbol ?? string.Empty).SameText(name));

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
        string parseError = ExcelCellReadHelper.TextOf(dr, "ParseError");
        if (parseError.Length > 0)
        {
            ExcelCellReadHelper.RejectPreviewRow(dr, parseError);
            return;
        }

        string name = ExcelCellReadHelper.TextOf(dr, "Name");
        string barcode = ExcelCellReadHelper.TextOf(dr, "Barcode");
        string categoryName = ExcelCellReadHelper.TextOf(dr, "Category");
        string unitName = ExcelCellReadHelper.TextOf(dr, "Unit");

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
        else if (_ResolveCategory(categoryName) is null)
        {
            status = "خطأ"; message = $"التصنيف «{categoryName}» غير مسجل في دليل التصنيفات";
        }
        else if (string.IsNullOrEmpty(unitName))
        {
            status = "خطأ"; message = "الوحدة مفقودة — اكتب اسم وحدة مسجلة في عمود «الوحدة الأساسية»";
        }
        else if (_ResolveUnit(unitName) is null)
        {
            status = "خطأ"; message = $"الوحدة «{unitName}» غير مسجلة في دليل الوحدات";
        }

        // الصف الذي يبقى «مقبولاً» لا تُمحى منه ملاحظة «تم توليد باركود…»؛ وعند الرفض تأخذ الرسالة سبب الرفض.
        if (status == "مقبول" &&
            string.Equals(ExcelCellReadHelper.TextOf(dr, "Message"), GeneratedBarcodeMessage, StringComparison.OrdinalIgnoreCase))
        {
            message = GeneratedBarcodeMessage;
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
            if (ExcelCellReadHelper.TextOf(row, column).SameText(value)) count++;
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

            string barcode = ExcelCellReadHelper.TextOf(dr, "Barcode");
            if (string.IsNullOrEmpty(barcode)) continue;

            if (!refusalCache.TryGetValue(barcode, out string? refusal))
            {
                refusal = await _BarcodeRefusalAsync(barcode);
                refusalCache[barcode] = refusal;
            }

            if (refusal is not null)
                ExcelCellReadHelper.RejectPreviewRow(dr, refusal);
        }
    }

    // ── التصفية والملخص ────────────────────────────────────────────────────────

    private void txtFilterValue_TextChanged(object? sender, EventArgs e) => _ApplyPreviewFilter();

    private void Filter_Changed(object? sender, EventArgs e) => _ApplyPreviewFilter();

    private void btnClearFilters_Click(object? sender, EventArgs e)
    {
        if (_isBusy) return;

        cbStatus.SelectedIndex = 0;
        txtFilterValue.Clear();

        _ApplyPreviewFilter();
    }

    /// <summary>هل توجد تصفية نشطة الآن؟ (يفعّل زر «مسح التصفية» — RULE-N148).</summary>
    private bool _IsPreviewFilterActive()
        => !string.IsNullOrWhiteSpace(txtFilterValue.Text)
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
                // البحث النصي المباشر: الاسم أو الباركود أو التصنيف أو الوحدة أو الوصف (L-07)
                textCondition = "(" + RowFilterHelper.Like("Name", text)
                                + " OR " + RowFilterHelper.Like("Barcode", text)
                                + " OR " + RowFilterHelper.Like("Category", text)
                                + " OR " + RowFilterHelper.Like("Unit", text)
                                + " OR " + RowFilterHelper.Like("Description", text) + ")";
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
                if (!string.IsNullOrWhiteSpace(ExcelCellReadHelper.TextOf(row, "Barcode"))) continue;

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
                    ExcelCellReadHelper.RejectPreviewRow(row,
                        "تعذر توليد باركود حرّ للوحدة الأساسية — كل المرشحات مستخدمة، أدخل الباركود يدوياً في الملف");
                    continue;
                }

                row["Barcode"] = freeCode;

                // إعادة التحقق من نفس البيت: الصف الذي كان مرفوضاً لسبب آخر لا يُقبل لمجرد توليد باركود له.
                _ValidatePreviewRow(row);
                if (row["IsValid"] is true)
                    row["Message"] = GeneratedBarcodeMessage;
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

        // RULE-N180…N183 — الحقل المطلوب: ملف إكسل مختار.
        if (!RequiredFieldHelper.Validate(this))
        {
            if (RequiredFieldHelper.FirstMissing(this) is Control firstMissing) firstMissing.Focus();
            return;
        }

        _SetBusy(true);
        bool closeAfterSuccess = false;
        try
        {
            // إعادة قراءة الدلائل قبل الاعتماد: قد يكون أُنشئ تصنيف/وحدة بعد اختيار الملف فلا يُرفض الصف بلا سبب.
            if (!await _LoadLookupsAsync())
            {
                clsDialogs.Error("تعذر تحميل دليل التصنيفات والوحدات والأصناف، فلا يمكن اعتماد الأصناف الآن. يرجى إعادة المحاولة.");
                return;
            }

            // إعادة التحقق بعد تحديث الدلائل حتى تُقبل الصفوف التي كان سبب رفضها تصنيفاً/وحدة أُنشئت لاحقاً.
            foreach (DataRow row in _dtPreview.Rows)
                _ValidatePreviewRow(row);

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

            string confirmMessage =
                $"سيتم إنشاء {clsFormat.Number(validRows.Count)} صنفاً من صفوف المعاينة الصالحة.\nهل تريد المتابعة؟";

            Cursor = Cursors.Default;
            bool confirmed = clsDialogs.Confirm(confirmMessage, "تأكيد استيراد الأصناف");
            Cursor = Cursors.WaitCursor;
            if (!confirmed) return;

            int totalBefore = _dtPreview.Rows.Count;
            var productService = _serviceProvider.GetRequiredService<IProductDesktopService>();

            int successCount = 0;                                 // اسم + تصنيف + وحدة + أسعار
            int incompleteCount = 0;                              // أُنشئ الصنف وتعذرت وحدته/سعره
            var refusals = new List<string>();                    // رفض كامل قبل الإنشاء
            var incompleteReasons = new List<string>();           // الصنف أُنشئ ناقصاً
            var createdRows = new List<DataRow>();                // صفوف أُنشئت أصنافها ⇒ تُزال من المعاينة

            foreach (var r in validRows)
            {
                string name = ExcelCellReadHelper.TextOf(r, "Name");
                string barcode = ExcelCellReadHelper.TextOf(r, "Barcode");
                string categoryName = ExcelCellReadHelper.TextOf(r, "Category");
                string unitName = ExcelCellReadHelper.TextOf(r, "Unit");
                decimal salePrice = ExcelCellReadHelper.DecimalOf(r, "SalePrice");
                decimal cost = ExcelCellReadHelper.DecimalOf(r, "Cost");
                decimal? wholesalePrice = _NullableDecimalOf(r, "WholesalePrice");
                decimal? maxDiscount = _NullableDecimalOf(r, "MaxDiscount");
                decimal reorderLevel = ExcelCellReadHelper.DecimalOf(r, "ReorderLevel");
                bool trackExpiry = r["TrackExpiry"] is bool track && track;
                short? expiryAlertDays = r["ExpiryAlertDays"] is short alert ? alert : null;
                string? location = _NullableTextOf(r, "Location");
                string? foreignName = _NullableTextOf(r, "ForeignName");
                string? description = _NullableTextOf(r, "Description");

                // (1) التصنيف يُحلّ بالاسم من الدليل.
                var category = _ResolveCategory(categoryName);
                if (category is null)
                {
                    ExcelCellReadHelper.RejectPreviewRow(r, $"التصنيف «{categoryName}» غير مسجل في دليل التصنيفات");
                    refusals.Add($"الصنف «{name}»: التصنيف «{categoryName}» غير مسجل");
                    continue;
                }

                // (2) الوحدة تُحلّ بالاسم أو الرمز من الدليل.
                var unit = _ResolveUnit(unitName);
                if (unit is null)
                {
                    ExcelCellReadHelper.RejectPreviewRow(r, $"الوحدة «{unitName}» غير مسجلة في دليل الوحدات");
                    refusals.Add($"الصنف «{name}»: الوحدة «{unitName}» غير مسجلة");
                    continue;
                }

                // معرّف الوحدة يُرسل short في طلب الوحدة — تجاوز الحد يُرفض قبل إنشاء الصنف (لا صنف بلا وحدة).
                if (unit.Id > short.MaxValue)
                {
                    const string unitIdMessage = "معرّف الوحدة أكبر من الحد المسموح في النظام";
                    ExcelCellReadHelper.RejectPreviewRow(r, unitIdMessage);
                    refusals.Add($"الصنف «{name}»: {unitIdMessage}");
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
                    ExcelCellReadHelper.RejectPreviewRow(r, reason);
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

                    ExcelCellReadHelper.RejectPreviewRow(r, $"أُنشئ الصنف لكن لم تُسجَّل وحدته وسعره: {reason} — {deactivationNote}");
                    incompleteReasons.Add($"الصنف «{name}» أُنشئ بلا وحدة/سعر: {reason} — {deactivationNote}");
                    Log.Error("تعذر إضافة وحدة الصنف المستورد {ProductId}: {Error}", product.Id, unitRes.Error);
                    continue;
                }

                successCount++;
            }

            // الصفوف التي أُنشئت أصنافها تُزال من المعاينة فلا يُعاد إرسالها.
            foreach (var createdRow in createdRows)
            {
                if (createdRow.RowState != DataRowState.Detached)
                    _dtPreview.Rows.Remove(createdRow);
            }

            int skippedCount = totalBefore - validRows.Count;
            var message = new StringBuilder();
            message.AppendLine($"تم استيراد {clsFormat.Number(successCount)} صنفاً كاملاً (الاسم · التصنيف · الوحدة الأساسية · باركود الوحدة · الأسعار).");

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

            bool cleanSuccess = skippedCount == 0
                && refusals.Count == 0
                && incompleteCount == 0
                && successCount > 0;

            bool anyCreated = successCount > 0 || incompleteCount > 0;
            if (cleanSuccess)
                clsDialogs.Success(message.ToString().TrimEnd(), "نتيجة الاستيراد");
            else if (anyCreated)
                clsDialogs.Info(message.ToString().TrimEnd(), "نتيجة الاستيراد");
            else
                clsDialogs.Warning(message.ToString().TrimEnd(), "تعذر الاستيراد");

            _ApplyGridColors();
            _ApplyPreviewFilter();
            _UpdateModeHeader();

            if (anyCreated)
            {
                _serviceProvider.GetRequiredService<IEventBus>().Publish(new ProductChangedMessage(0));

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

    /// <summary>
    /// تنزيل قالب Excel: صف شرح مدموج + صف مثال جاهز للنسخ واللصق + رأس أعمدة أخضر مُجمَّد
    /// + منطقة بيانات منسّقة + ورقة «تعليمات». التنسيق كله من البيت الواحد <see cref="ExcelTemplateStyleHelper"/>.
    /// </summary>
    private async void btnDownloadTemplate_Click(object sender, EventArgs e)
    {
        if (_isBusy) return;

        using var sfd = new SaveFileDialog
        {
            Filter = "Excel Files|*.xlsx",
            FileName = "نموذج_استيراد_الاصناف.xlsx",
            Title = "حفظ نموذج استيراد الأصناف"
        };
        if (sfd.ShowDialog() != DialogResult.OK) return;

        _SetBusy(true);
        try
        {
            // أول تصنيف/وحدة نشطين لصف المثال + قائمتا التصنيفات والوحدات لورقة «القيم المتاحة» —
            // من نفس النداءين، وعند فشل التحميل تبقى القيم الاحتياطية ولا يفشل القالب.
            var lookups = await _LoadExampleLookupNamesAsync();

            using var wb = new XLWorkbook();

            var ws = wb.Worksheets.Add("الأصناف");
            ExcelTemplateStyleHelper.ApplySheetDefaults(ws);

            // الصف 1 — الشرح المدموج عبر الأعمدة الـ14.
            ExcelTemplateStyleHelper.WriteTitleRow(ws, TemplateTitleRow, TemplateHeaders.Length,
                "قالب استيراد الأصناف — الصف 2 مثال جاهز للنسخ واللصق (يُستبعد تلقائياً) · الصف 3 رؤوس الأعمدة (لا تعدّلها) · " +
                "ابدأ بياناتك من الصف 4 · لا تُكتب كمية افتتاحية هنا (استخدم شاشة «استيراد أرصدة افتتاحية من Excel») · " +
                "راجع ورقة «القيم المتاحة» لمعرفة القيم المقبولة لكل عمود");

            var numberFormats = _BuildTemplateNumberFormats();

            // الصف 2 — مثال كامل بالقيم الـ14.
            ExcelTemplateStyleHelper.WriteExampleRow(ws, TemplateExampleRow,
                _BuildExampleRowValues(lookups.ExampleCategory, lookups.ExampleUnit),
                numberFormatsByColumn: numberFormats);

            // الصف 3 — رؤوس الأعمدة الـ14 الأخضر + تجميد الصفوف 1–3.
            ExcelTemplateStyleHelper.WriteHeaderRow(ws, TemplateHeaderRow, TemplateHeaders);

            // الصف 4 وما بعده — منطقة البيانات (حدود + تلوين متبادل خفيف + تنسيقات الأرقام).
            int lastTemplateDataRow = TemplateFirstDataRow + TemplateDataRowCount - 1;
            ExcelTemplateStyleHelper.ApplyDataArea(ws, TemplateFirstDataRow,
                lastTemplateDataRow, TemplateHeaders.Length, numberFormats);

            // قائمة منسدلة «نعم/لا» لعمود «الصنف ينتهي؟» على صفوف البيانات.
            ExcelTemplateStyleHelper.ApplyYesNoListValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("الصنف ينتهي؟"));

            // ورقة «القيم المتاحة» — بعد ورقة «الأصناف» وقبل «تعليمات».
            var allowedValuesRows = new List<(string Column, string Required, string AllowedValues, string Example, string Rejects)>
            {
                ("اسم الصنف", "إلزامي", "نص غير مكرر داخل الملف وغير موجود مسبقاً في النظام", "شاي أحمر 400 جم", "فارغ · مكرر في الملف · موجود مسبقاً في النظام"),
                ("التصنيف", "إلزامي", "اسم تصنيف مسجل في النظام (انظر القائمة أدناه)", "مواد غذائية", "فارغ · تصنيف غير مسجل"),
                ("الوحدة الأساسية", "إلزامي", "اسم أو رمز وحدة مسجلة في النظام (انظر القائمة أدناه)", "قطعة", "فارغة · وحدة غير مسجلة"),
                ("باركود الوحدة الأساسية", "اختياري", "نص/أرقام فريدة غير مستخدمة في أي وحدة أخرى", "6901234567890", "مكرر في الملف · مستخدم مسبقاً لصنف آخر"),
                ("سعر التكلفة", "اختياري", "رقم ≥ 0 (اكتب الرقم كخلية رقمية بلا فواصل آلاف نصية)", "100", "سالب · نص غير رقمي"),
                ("سعر التجزئة", "اختياري", "رقم ≥ 0", "150", "سالب · نص غير رقمي"),
                ("سعر الجملة", "اختياري", "رقم ≥ 0", "140", "سالب · نص غير رقمي"),
                ("الخصم المسموح به", "اختياري", "رقم ≥ 0", "5", "سالب · نص غير رقمي"),
                ("نقطة إعادة الطلب", "اختياري", "رقم ≥ 0", "10", "سالب · نص غير رقمي"),
                ("الصنف ينتهي؟", "اختياري (الافتراضي «لا»)", "«نعم» أو «لا» فقط — اختر من القائمة المنسدلة", "لا", "أي قيمة أخرى غير «نعم» أو «لا»"),
                ("نقطة التنبيه بالانتهاء", "اختياري", "عدد صحيح ≥ 0 (حتى 32767)", "30", "سالب · نص غير رقمي · أكبر من 32767"),
                ("العنوان في المخزن", "اختياري", "نص", "رف A1", "—"),
                ("الاسم الأجنبي", "اختياري", "نص", "Sample Product", "—"),
                ("ملاحظات", "اختياري", "نص", "ملاحظة قصيرة", "—")
            };

            var allowedSheet = ExcelTemplateStyleHelper.AddAllowedValuesSheet(wb, "القيم المتاحة",
                "دليل إدخال بيانات الأصناف — القيم المتاحة لكل عمود (لا تُدخل هنا كمية افتتاحية ولا تاريخ انتهاء)",
                allowedValuesRows, lookups.CategoryNames, lookups.UnitNames,
                out var categoryRows, out var unitRows);

            // قوائم منسدلة من أسماء التصنيفات/الوحدات المسجلة — تُطبَّق بعد كتابة ورقة «القيم المتاحة».
            ExcelTemplateStyleHelper.ApplyListFromSheetValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("التصنيف"), "القيم المتاحة", categoryRows.FirstRow, categoryRows.LastRow,
                "اختر تصنيفاً مسجلاً في النظام من القائمة المنسدلة.", "التصنيف",
                "اختر اسم تصنيف مسجل في النظام (راجع القائمة المنسدلة).");
            ExcelTemplateStyleHelper.ApplyListFromSheetValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("الوحدة الأساسية"), "القيم المتاحة", unitRows.FirstRow, unitRows.LastRow,
                "اختر وحدة مسجلة في النظام من القائمة المنسدلة.", "الوحدة الأساسية",
                "اختر اسم أو رمز وحدة مسجلة في النظام (راجع القائمة المنسدلة).");

            // الحقول الرقمية: عشري ≥ 0 للأسعار/الخصم/نقطة إعادة الطلب، وعدد صحيح 0..32767 لنقطة التنبيه.
            const string decimalErrorMessage = "أدخل رقماً صحيحاً صفراً أو أكبر (بلا فواصل آلاف نصية).";
            ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("سعر التكلفة"), decimalErrorMessage, "سعر التكلفة", "اتركه فارغاً أو أدخل رقماً ≥ 0 (بلا فواصل آلاف).");
            ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("سعر التجزئة"), decimalErrorMessage, "سعر التجزئة", "اتركه فارغاً أو أدخل رقماً ≥ 0 (بلا فواصل آلاف).");
            ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("سعر الجملة"), decimalErrorMessage, "سعر الجملة", "اتركه فارغاً أو أدخل رقماً ≥ 0 (بلا فواصل آلاف).");
            ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("الخصم المسموح به"), decimalErrorMessage, "الخصم المسموح به", "اتركه فارغاً أو أدخل رقماً ≥ 0 (بلا فواصل آلاف).");
            ExcelTemplateStyleHelper.ApplyDecimalAtLeastZeroValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("نقطة إعادة الطلب"), decimalErrorMessage, "نقطة إعادة الطلب", "اتركه فارغاً أو أدخل رقماً ≥ 0 (بلا فواصل آلاف).");
            ExcelTemplateStyleHelper.ApplyWholeNumberRangeValidation(ws, TemplateFirstDataRow, lastTemplateDataRow,
                _TemplateColumnNo("نقطة التنبيه بالانتهاء"), 0, short.MaxValue,
                "أدخل عدداً صحيحاً من 0 إلى 32767.", "نقطة التنبيه بالانتهاء",
                "اتركه فارغاً أو أدخل عدداً صحيحاً من 0 إلى 32767.");

            var instructions = new[]
            {
                "1) اسم الصنف إلزامي، ولا يتكرر داخل الملف، ولا يكون موجوداً مسبقاً في النظام.",
                "2) التصنيف إلزامي ويجب أن يكون تصنيفاً مسجلاً في النظام.",
                "3) الوحدة الأساسية إلزامية ويجب أن تكون وحدة مسجلة في النظام (بالاسم أو الرمز).",
                "4) باركود الوحدة الأساسية اختياري، وإذا كُتب فيجب أن يكون فريداً على مستوى وحدات كل الأصناف.",
                "5) الأسعار والخصم المسموح به ونقطة إعادة الطلب ونقطة التنبيه بالانتهاء يجب ألا تكون سالبة.",
                "6) عمود «الصنف ينتهي؟»: اختر «نعم» أو «لا» من القائمة المنسدلة.",
                "7) استيراد الأصناف هنا لا يشمل أي كمية افتتاحية أو تاريخ انتهاء؛ لأرصدة الافتتاح استخدم شاشة «استيراد أرصدة افتتاحية من Excel».",
                "8) الصف 2 مثال جاهز للنسخ واللصق — يُستبعد تلقائياً ما دام لم تُعدَّل قيمه؛ انسخه وعدّل الاسم وبقية البيانات.",
                "9) الصف 3 رؤوس الأعمدة (لا تعدّلها) — ابدأ بياناتك من الصف 4، والرؤوس تُقرأ بالأسماء لا بالترتيب.",
                "10) الصفوف الفارغة تماماً تُتجاهل.",
                "11) اكتب الأرقام كخلايا رقمية بلا فواصل آلاف نصية؛ الخلايا النصية غير الرقمية أو الملتبسة تُرفض ولا تُحوَّل إلى صفر.",
                "12) راجع ورقة «القيم المتاحة»: جدول لكل عمود (القيم المتاحة + مثال صحيح + أخطاء تُرفض) وقائمتا التصنيفات والوحدات المسجلة حالياً في النظام.",
                "13) عمود «الصنف ينتهي؟» قائمة منسدلة: «نعم» أو «لا» فقط.",
                "14) الحقول المعبّأة مسبقاً محمية للقراءة فقط — عدّل فقط خلايا صفوف البيانات (الأعمدة 1–14 من الصف 4 حتى 203)؛ لا يمكن تعديل العنوان أو المثال أو رؤوس الأعمدة."
            };

            var instructionsSheet = ExcelTemplateStyleHelper.AddInstructionsSheet(wb, "تعليمات", "تعليمات استيراد الأصناف من Excel", instructions);

            // الحماية بعد كل الكتابة/التنسيق/التحقق: البيانات وحدها قابلة للتحرير، وباقي الأوراق للقراءة فقط.
            ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(ws, TemplateFirstDataRow, lastTemplateDataRow, 1, TemplateHeaders.Length);
            ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(allowedSheet, 0, -1, 0, -1);
            ExcelTemplateStyleHelper.ProtectSheetWithEditableRange(instructionsSheet, 0, -1, 0, -1);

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

    /// <summary>
    /// أول تصنيف نشط وأول وحدة نشطة لاستخدامهما في صف مثال القالب، بالإضافة إلى قائمتي أسماء التصنيفات
    /// والوحدات النشطة لورقة «القيم المتاحة» — من نفس نداءي الخدمتين بلا نداءات إضافية.
    /// عند فشل التحميل أو القائمة الفارغة تُستخدم القيم الاحتياطية «عام»/«قطعة» والقائمة الفارغة ولا يفشل تنزيل القالب بسبب ذلك.
    /// </summary>
    private async Task<(string ExampleCategory, string ExampleUnit, IReadOnlyList<string> CategoryNames, IReadOnlyList<string> UnitNames)> _LoadExampleLookupNamesAsync()
    {
        string categoryName = FallbackCategoryName;
        string unitName = FallbackUnitName;
        var categoryNames = new List<string>();
        var unitNames = new List<string>();

        try
        {
            var categoryRes = await _serviceProvider.GetRequiredService<ICategoryDesktopService>().GetAllAsync();
            categoryNames = ExcelTemplateStyleHelper.DistinctLookupNames(categoryRes.IsSuccess && categoryRes.Value is not null
                ? categoryRes.Value.Select(c => c.Name)
                : null);
            if (categoryNames.Count > 0) categoryName = categoryNames[0];

            var unitRes = await _serviceProvider.GetRequiredService<IUnitDesktopService>().GetAllAsync();

            // Minor #4 — المستورد يقبل اسم الوحدة أو رمزها، فتُبنى القائمة المنسدلة (والقيم المتاحة) من الاثنين معاً.
            unitNames = ExcelTemplateStyleHelper.DistinctLookupNames(unitRes.IsSuccess && unitRes.Value is not null
                ? unitRes.Value.SelectMany(u => new[] { u.Name, u.Symbol })
                : null);
            if (unitNames.Count > 0) unitName = unitNames[0];
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "تعذر تحميل أول تصنيف/وحدة لصف مثال قالب الأصناف — سيُستخدم النص الاحتياطي");
        }

        return (categoryName, unitName, categoryNames, unitNames);
    }

    /// <summary>قيم صف المثال الـ14 بترتيب <see cref="TemplateHeaders"/>.</summary>
    private static object?[] _BuildExampleRowValues(string categoryName, string unitName) => new object?[]
    {
        ExampleProductName,      // اسم الصنف
        categoryName,            // التصنيف
        unitName,                // الوحدة الأساسية
        string.Empty,            // باركود الوحدة الأساسية (فارغ في المثال)
        100m,                    // سعر التكلفة
        150m,                    // سعر التجزئة
        140m,                    // سعر الجملة
        5m,                      // الخصم المسموح به
        10m,                     // نقطة إعادة الطلب
        "لا",                    // الصنف ينتهي؟
        30,                      // نقطة التنبيه بالانتهاء (يوم)
        "رف A1",                 // العنوان في المخزن
        "Sample Product",        // الاسم الأجنبي
        ExampleDescription       // ملاحظات
    };

    /// <summary>
    /// تنسيقات أرقام منطقة البيانات في القالب حسب رقم العمود (1-based) —
    /// الصيغ من البيت الواحد <see cref="ExcelTemplateStyleHelper"/> بلا نص صيغة حرفي هنا (Minor #6 · RULE-N169).
    /// </summary>
    private static IReadOnlyDictionary<int, string> _BuildTemplateNumberFormats() => new Dictionary<int, string>
    {
        [_TemplateColumnNo("سعر التكلفة")] = ExcelTemplateStyleHelper.MoneyFormat,
        [_TemplateColumnNo("سعر التجزئة")] = ExcelTemplateStyleHelper.MoneyFormat,
        [_TemplateColumnNo("سعر الجملة")] = ExcelTemplateStyleHelper.MoneyFormat,
        [_TemplateColumnNo("الخصم المسموح به")] = ExcelTemplateStyleHelper.MoneyFormat,
        [_TemplateColumnNo("نقطة إعادة الطلب")] = ExcelTemplateStyleHelper.QuantityFormat,
        [_TemplateColumnNo("نقطة التنبيه بالانتهاء")] = ExcelTemplateStyleHelper.IntegerFormat
    };

    /// <summary>رقم عمود رأس القالب (1-based) — 0 إن لم يوجد.</summary>
    private static int _TemplateColumnNo(string header) => Array.IndexOf(TemplateHeaders, header) + 1;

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
    // N3 — TextOf/DecimalOf/RejectPreviewRow/ReadHeaderMap كلها في البيت الواحد ExcelCellReadHelper.

    private static string? _NullableTextOf(DataRow row, string column)
    {
        string text = ExcelCellReadHelper.TextOf(row, column);
        return text.Length == 0 ? null : text;
    }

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

        // RULE-N134/N169 — تنسيق أعمدة المعاينة من البيت الواحد (الكميات · الأموال).
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Quantity, "colReorderLevel");
        GridFormatHelper.ApplyColumns(dgvPreview, GridFormatKind.Money, "colCost", "colSalePrice", "colWholesalePrice", "colMaxDiscount");

        GreenThemeHelper.Apply(this); // ← الأخير دائماً (RULE-N50)
    }
}
