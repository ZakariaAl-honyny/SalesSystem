using Serilog;
using SalesSystem.DTO;
using SalesSystem.Desktop.Screens.Reports;
using SalesSystem.Desktop.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.GlobalClasses;

namespace SalesSystem.Desktop.Screens.Reports.Forms;

public partial class frmProductMovementReport : Form, IExportableReport
{
    public DataGridView GetDataGridView() => dgvReport;
    public string GetReportName() => "حركة منتج";

    private readonly IServiceProvider _serviceProvider;
    private readonly BindingSource _bindingSource = new();

    /// <summary>الصنف المختار للتصفية — null حتى يختار المستخدم صنفاً من المنتقي (لا تحميل قبل الاختيار).</summary>
    private ProductDto? _selectedProduct;

    public frmProductMovementReport(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();
        this.RightToLeft = RightToLeft.Yes;
        dgvReport.AutoGenerateColumns = true;
        dgvReport.DataSource = _bindingSource;
        dgvReport.ReadOnly = true;
        dgvReport.AllowUserToAddRows = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        // نطاق التاريخ الافتراضي (آخر شهر) يُضبط هنا لا بقيم مصمّم مجمّدة (RULE-N196).
        dtpTo.Value = DateTime.Today;
        dtpFrom.Value = DateTime.Today.AddMonths(-1);
        ReportUiStandardizer.ApplyForm(this);
        ReportUiStandardizer.ApplyReferenceLook(this);
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        try
        {
            await LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تحديث تقرير حركة المنتج");
        }
    }

    private async void btnExport_Click(object? sender, EventArgs e)
    {
        try
        {
            await ExportToExcelAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "خطأ في تصدير تقرير حركة المنتج");
        }
    }

    /// <summary>
    /// «اختيار صنف» — يفتح منتقي الأصناف القائم <see cref="SalesSystem.Desktop.Products.Forms.frmProductSelection"/> بالبحث.
    /// الإلغاء يترك الاختيار الحالي كما هو. الاختيار يعيد تحميل حركات الصنف المحدد فقط.
    /// </summary>
    private void btnPickProduct_Click(object? sender, EventArgs e)
    {
        try
        {
            Cursor = Cursors.WaitCursor;

            using var dialog = _serviceProvider.GetRequiredService<SalesSystem.Desktop.Products.Forms.frmProductSelection>();
            // تصفية فقط: لا تحذير مخزن على الشاشة ولا تأكيد رصيد صفري.
            dialog.ShowWarehouseWarning = false;
            dialog.ConfirmZeroStock = false;

            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            ProductDto? picked = null;
            dialog.DataBack += (_, d) => picked = d.Product;

            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not ProductDto product)
                return;

            _selectedProduct = product;
            _UpdateProductDisplay();

            _ = LoadReportAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "فشل فتح قائمة الأصناف في تقرير حركة المنتج");
            clsDialogs.Error("تعذر فتح قائمة الأصناف. يرجى إعادة المحاولة.");
        }
        finally
        {
            if (!IsDisposed)
                Cursor = Cursors.Default;
        }
    }

    /// <summary>يعرض الصنف المختار في التسمية المقروءة — «— اختر منتجاً —» عند عدم الاختيار.</summary>
    private void _UpdateProductDisplay()
    {
        lblSelectedProduct.Text = _selectedProduct is null
            ? "— اختر منتجاً —"
            : string.IsNullOrWhiteSpace(_selectedProduct.Name)
                ? $"صنف #{_selectedProduct.Id}"
                : _selectedProduct.Name;
    }

    private async Task LoadReportAsync()
    {
        if (_selectedProduct is null)
        {
            clsDialogs.Warning("يرجى اختيار منتج");
            return;
        }
        int productId = _selectedProduct.Id;

        // RULE-N169 — حكم نطاق التاريخ من بيته الواحد clsValidation، والرفض بصيغة عربية واحدة.
        if (!clsValidation.IsDateRangeValid(dtpFrom.Value, dtpTo.Value))
        {
            clsDialogs.Warning(clsValidation.DateRangeErrorMessage);
            return;
        }

        try
        {
            ShowLoading(true);
            // نهاية اليوم شاملة: ReportRepository.GetProductMovementsReportAsync يطبّع الحد الأعلى حصرياً عبر EndOfDayExclusive(to) = to.Date.AddDays(1) ويقارن CreatedAt < الحد، فقيمة EndOfDay تطابقه ولا تُسقط حركات اليوم الأخير (المحاكاة تقارن التاريخ <= to.Date فلا تتأثر).
            var result = await _serviceProvider.GetRequiredService<IReportDesktopService>().GetMovementsAsync(productId, null, dtpFrom.Value.Date, clsValidation.EndOfDay(dtpTo.Value));
            if (result.IsSuccess && result.Value is not null)
            {
                // نوع الحركة يُعرض عربياً دائماً (RULE-N28): ما يصل عربياً (بيانات التجربة) يبقى كما هو،
                // واسم التعداد الإنجليزي القادم من طبقة البيانات يُترجم عبر خريطة واحدة في هذه الشاشة.
                var data = result.Value
                    .Select(x => x with { MovementType = MovementTypeLabel(x.MovementType) })
                    .ToList();
                _bindingSource.DataSource = data;

                // عمود «قبل» غير مرتبط بالبيانات — يُملأ بقيمة رقمية بعد الربط حتى يخرج في التصدير
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    if (row.DataBoundItem is ProductMovementReportDto item)
                        row.Cells[colBefore.Name].Value = item.QuantityAfter - item.QuantityChange;
                }

                FormatGrid();
                UpdateSummary(data);
            }
            else
            {
                clsDialogs.Error(result.Error ?? "تعذر تحميل بيانات التقرير.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تحميل تقرير حركة المنتج");
            clsDialogs.Error("حدث خطأ غير متوقع أثناء تحميل البيانات. تم تسجيل التفاصيل للدعم الفني.");
        }
        finally
        {
            ShowLoading(false);
        }
    }

    /// <summary>
    /// اسم نوع الحركة بالعربية — النص العربي (بيانات التجربة والحالات المترجَمة) يُعاد كما هو،
    /// واسم التعداد الإنجليزي القادم من طبقة البيانات يُترجم بمفردات تقرير المخزون نفسها.
    /// <para>
    /// <b>البيت الصحيح لهذه الخريطة طبقة البيانات</b> (مالكها: مالك تقرير حركة المنتج في المرحلة ب)،
    /// وتُعلَن هنا مرة واحدة فقط لأن لا بيت مشترك لأسماء أنواع الحركة في <c>Helpers/</c> —
    /// وشاشة عربية لا تعرض نصاً إنجليزياً (<c>RULE-N28</c>). تُنقل إلى بيتها عند إنشائه (<c>RULE-N170</c>).
    /// </para>
    /// </summary>
    private static string MovementTypeLabel(string? movementType) => movementType switch
    {
        null or "" => string.Empty,
        "Purchase" => "مشتريات",
        "PurchaseReturn" => "مرتجع مشتريات",
        "Sale" => "مبيعات",
        "SaleReturn" => "مرتجع مبيعات",
        "TransferOut" => "تحويل صادر",
        "TransferIn" => "تحويل وارد",
        "Count" => "جرد",
        "Adjustment" => "تسوية",
        "Damage" => "تالف",
        "OpeningBalance" => "رصيد افتتاحي",
        "InternalIssue" => "صرف داخلي",
        "InternalReceipt" => "استلام داخلي",
        _ => movementType ?? string.Empty
    };

    private void UpdateSummary(List<ProductMovementReportDto> data)
    {
        lblRecordsCount.Text = clsFormat.Number(data.Count);

        if (data.Count == 0)
        {
            lblSummary.Text = "لا توجد بيانات";
            return;
        }

        var totalIn = data.Where(x => x.QuantityChange > 0).Sum(x => x.QuantityChange);
        var totalOut = data.Where(x => x.QuantityChange < 0).Sum(x => x.QuantityChange);

        lblSummary.Text = $"إجمالي الحركات: {clsFormat.Number(data.Count)} | الوارد: {clsFormat.Quantity(totalIn)} | الصادر: {clsFormat.Quantity(totalOut)}";
    }

    /// <summary>
    /// RULE-N169 — تنسيق أعمدة التقرير من بيته الواحد <see cref="GridFormatHelper"/>: الشاشة تعلن
    /// <b>الدلالة</b> لا نص التنسيق، فتأتي منازل الكميات وصيغة التاريخ من <c>clsFormat</c> الحيّ
    /// ويقرأها <c>ExportHelper</c> عند التصدير.
    /// <para>
    /// أسماء الأعمدة هي <c>Name</c> المعلن في المصمّم لا اسم حقل البيانات (<c>RULE-N179</c>)، والعمود
    /// غير الموجود يُتجاهل بصمت. ولا يلمس الـHelper أي سلوك بنيوي في الشبكة (<c>RULE-N52</c>).
    /// </para>
    /// </summary>
    private void FormatGrid()
    {
        if (dgvReport.Columns.Count == 0) return;

        // «قبل» عمود محسوب يدوياً بلا DataPropertyName — لا يُسمح بفرزه من رأس العمود
        // (فرزه كان يزيح صفوفه عن ترتيب المصدر فيقرأ التصدير قيمة سطر آخر).
        colBefore.SortMode = DataGridViewColumnSortMode.NotSortable;

        // RULE-N254 (§2.51) — «رقم الصنف» و«رقم المرجع» مفتاحا قاعدة البيانات: أول عمودين من اليمين (RULE-N169).
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ProductId", "رقم الصنف", 0);
        ReportUiStandardizer.ShowKeyColumn(dgvReport, "ReferenceId", "رقم المرجع", 1);

        // RULE-N28 — عناوين عربية للأعمدة المُوَلَّدة تلقائياً من عقد <ProductMovementReportDto>.
        SetHeader("Date", "التاريخ"); SetHeader("WarehouseName", "المستودع");
        SetHeader("MovementType", "نوع الحركة"); SetHeader("ReferenceNo", "المرجع");
        SetHeader("QuantityChange", "التغيير"); SetHeader("QuantityAfter", "بعد");

        // «قبل» بعد «التغيير» مباشرة (بين التغيير وبعد) — الفهرس يُحسب بعد إزاحة «قبل» من مكانه الحالي.
        if (dgvReport.Columns.Contains("QuantityChange") && dgvReport.Columns.Contains(colBefore.Name))
        {
            int changeDisplayIndex = dgvReport.Columns["QuantityChange"]!.DisplayIndex;
            if (colBefore.DisplayIndex < changeDisplayIndex) changeDisplayIndex--;
            colBefore.DisplayIndex = Math.Min(changeDisplayIndex + 1, dgvReport.Columns.Count - 1);
        }

        // كميات: التغير · «قبل» (غير مرتبط بالبيانات، يملؤه LoadReportAsync) · بعد
        GridFormatHelper.ApplyColumns(dgvReport, GridFormatKind.Quantity,
            "QuantityChange", "colBefore", "QuantityAfter");

        // التاريخ: صيغة يوم/شهر/سنة الحيّة — مطابقة لقيمة المصمّم "dd/MM/yyyy"
        GridFormatHelper.ApplyColumn(dgvReport, "Date", GridFormatKind.DateDayMonthYear);
    }

    private async Task ExportToExcelAsync()
    {
        if (dgvReport.Rows.Count == 0)
        {
            clsDialogs.Warning("لا توجد بيانات للتصدير");
            return;
        }

        try
        {
            // عمود «قبل» غير مرتبط بالبيانات — يُملأ من DataBoundItem لكل صف (لا بفهرس data)
            // حتى تبقى القيمة صحيحة حتى لو غُيّر ترتيب عرض الشبكة.
            for (int i = 0; i < dgvReport.Rows.Count; i++)
                if (dgvReport.Rows[i].DataBoundItem is ProductMovementReportDto item)
                    dgvReport.Rows[i].Cells["colBefore"].Value = item.QuantityAfter - item.QuantityChange;

            using var dialog = new SaveFileDialog
            {
                Filter = "Excel Files (*.xlsx)|*.xlsx",
                FileName = $"حركة_منتج_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ExportHelper.ExportToExcel(dgvReport, "حركة منتج", dialog.FileName);
                clsDialogs.Success("تم تصدير التقرير بنجاح");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "حدث خطأ في تصدير تقرير حركة المنتج إلى Excel");
            clsDialogs.Error("حدث خطأ أثناء التصدير. تم تسجيل التفاصيل للدعم الفني.");
        }
    }

    private void ShowLoading(bool show) => ReportUiStandardizer.ShowLoading(this, loadingPanel, show);

    private void SetHeader(string col, string text) => ReportUiStandardizer.SetHeader(dgvReport, col, text);
}
