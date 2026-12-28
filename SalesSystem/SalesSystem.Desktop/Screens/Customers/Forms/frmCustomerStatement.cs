using Microsoft.Extensions.DependencyInjection;
using SalesSystem.DTO;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;

namespace SalesSystem.Desktop.Screens.Customers.Forms;

/// <summary>
/// شاشة كشف حساب عميل — تعرض حركات العميل (فواتير بيع، مدفوع مع الفاتورة، مرتجعات، سندات قبض
/// وسندات العكس) والرصيد الجاري وتحليل أعمار الديون.
/// البيت الموحّد: الكشف من <see cref="IFinancialReportDesktopService.GetAccountStatementAsync"/>
/// (PartyBalanceCalculator) والتقادم من <see cref="IReportDesktopService.GetAgingReportAsync"/> —
/// لا جمع محلي في الشاشة (RULE-N169/N172).
/// </summary>
public partial class frmCustomerStatement : Form
{
    private readonly IServiceProvider _serviceProvider;

    private const string NoCustomerMessage = "اختر عميلاً من زر «اختيار عميل» لعرض كشف الحساب";
    private const string NoMovementsMessage = "لا توجد حركات في الفترة المحددة";
    private const string LoadFailedMessage = "تعذر تحميل كشف الحساب. يرجى إعادة المحاولة.";

    private CustomerDto? _selectedCustomer;

    // M-1: كشف مطلوب أثناء تنفيذ كشف جارٍ (تغيير تاريخ/عميل) — يُعاد توليده بعد إعادة تمكين «تحديث».
    private bool _refreshPending;

    // m-2: خط عريض واحد يُنشأ مرة ويُعاد استخدامه في الخلايا وصفوف الإجمالي (لا new Font لكل خلية).
    private Font? _boldFont;
    private Font BoldFont => _boldFont ??= new Font(dgvStatement.Font, FontStyle.Bold);

    public frmCustomerStatement(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        InitializeComponent();

        // RULE-N40…RULE-N46 — تنقل وتحديد وتظليل الحقل النشط (شاشة عرض/كشف: لا تُعاد بنيتها).
        // RULE-N191/RULE-N193 — نطاق التنقل = لوحة أدوات الكشف `flowFilter` (اختيار العميل ← من ← إلى):
        // Enter يمشي عليها بترتيب العرض (يمين ← يسار في RTL) وبعد آخر حقل **يُركِّز** «تحديث» بلا تنفيذ
        // (لا كشف بـEnter وحده)، و`_PrimaryActionButton` يُقرأ عند كل ضغطة فيتبع تعطيل الزر أثناء التنفيذ.
        KeyboardHelper.WireEnterAsTab(flowFilter, _PrimaryActionButton);
        KeyboardHelper.WireSelectAllOnFocus(this);
        KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor));   // RULE-N46 + RULE-N54b
        KeyboardHelper.WireArrowNavigation(this);                                    // RULE-N45

        // RULE-N43: مظهر واضح للأزرار عند التعطيل (تحديث معطّل أثناء تنفيذ الكشف).
        KeyboardHelper.WireButtonDisabledVisual(btnRefresh, btnClose, btnPickCustomer);

        // RULE-N47: F4 اختيار العميل · F5 تحديث الكشف. Esc يُديره CancelButton (btnClose) — بلا تكرار ولا تنفيذ مزدوج.
        KeyboardHelper.WireGlobalShortcuts(this,
            (Keys.F4, () => { if (btnPickCustomer.Enabled) btnPickCustomer.PerformClick(); }),
            (Keys.F5, () => _ = _RefreshStatementAsync()));

        // m-10: الثيم آخر خطوة في المُنشئ بعد InitializeComponent (لا داخل Load).
        ApplyGreenTheme();
    }

    /// <summary>آلة حالة الأزرار (RULE-N43): «تحديث» معطّل أثناء تنفيذ الكشف.</summary>
    private void _SetBusy(bool busy) => btnRefresh.Enabled = !busy;

    /// <summary>
    /// الزر الأساسي للشاشة (RULE-N191): «تحديث» — كشف الحساب شاشة عرض للقراءة فقط، فلا «إضافة» ولا
    /// «تعديل»، وفعلها الأساسي الوحيد هو إعادة توليد الكشف. يُقرأ عند كل ضغطة Enter (لا مرة واحدة)،
    /// وتعطيله أثناء التنفيذ يمنع تركيز زر معطّل — والمساعد يتحقق من <c>Enabled</c> والتوجيه بنفسه.
    /// </summary>
    private Button? _PrimaryActionButton() => btnRefresh;

    // ── الثيم الأخضر ───────────────────────────────────────────────────────────

    /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستدعى أخيراً بعد ThemeHelper ليردّ الألوان.</summary>
    private void ApplyGreenTheme()
    {
        GreenThemeHelper.ApplyHeader(lblMode);
        GreenThemeHelper.ApplyGrid(dgvStatement);
        GreenThemeHelper.ApplyGrid(dgvAging);

        // RULE-N22/RULE-N52: سلوك شبكة العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه.
        dgvStatement.ReadOnly = true;
        dgvStatement.AllowUserToAddRows = false;
        dgvStatement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvStatement.MultiSelect = false;

        dgvAging.ReadOnly = true;
        dgvAging.AllowUserToAddRows = false;
        dgvAging.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAging.MultiSelect = false;

        GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
    }

    // ── تحميل الشاشة ───────────────────────────────────────────────────────────

    private async void frmCustomerStatement_Load(object sender, EventArgs e)
    {
        try
        {
            _SetupGridColumns();
            _SetupAgingGridColumns();

            // الفترة الافتراضية = أول الشهر الحالي ← اليوم. تُضبط قبل أول تحميل
            // حتى لا يُعاد الكشف مرتين إضافيتين عبر ValueChanged (RULE-N113: بلا راية كتم وبلا Helper).
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;

            _UpdateCustomerDisplay();
            await _RefreshStatementAsync();
        }
        catch (Exception ex)
        {
            // m-9 / RULE-N25 — حارس async void: التفاصيل تُسجَّل ولا تُعرض للمستخدم (RULE-N29).
            Serilog.Log.Error(ex, "خطأ أثناء تهيئة شاشة كشف الحساب");
            clsDialogs.Error("حدث خطأ أثناء تحميل الشاشة. يرجى إعادة المحاولة.");
        }
    }

    // ── إعداد أعمدة الشبكة الرئيسية ────────────────────────────────────────────

    private void _SetupGridColumns()
    {
        dgvStatement.AutoGenerateColumns = false;
        dgvStatement.Columns.Clear();

        // RULE-N254: عمود «الرقم» = المفتاح الأساسي من قاعدة البيانات (Id) أولاً من اليمين.
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColId",
            HeaderText = "الرقم",
            FillWeight = 7,
            MinimumWidth = 65,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });

        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColDate",
            HeaderText = "التاريخ",
            FillWeight = 12,
            MinimumWidth = 90,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        // العمود محفوظ الاسم ColType (يستهلكه CellFormatting وعرض التفاصيل) ويحمل «البيان» القادم من البيت الموحّد.
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColType",
            HeaderText = "البيان",
            FillWeight = 22,
            MinimumWidth = 160,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColReference",
            HeaderText = "المرجع",
            FillWeight = 12,
            MinimumWidth = 100,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColDebit",
            HeaderText = "مدين",
            FillWeight = 13,
            MinimumWidth = 90,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColCredit",
            HeaderText = "دائن",
            FillWeight = 13,
            MinimumWidth = 90,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColBalance",
            HeaderText = "الرصيد",
            FillWeight = 14,
            MinimumWidth = 100,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });

        // عمود رقمي مخفي: يحمل الرصيد **عدداً** (decimal)، لأن ColBalance يحمل نصاً منسّقاً
        // بـclsFormat.Money — وتحليل نص منسّق يفشل مع فاصلة الآلاف/الأرقام العربية فيبقى
        // لون الرصيد بلا تمييز. القراءة عبر GridRowHelper فقط (RULE-N179).
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColBalanceValue",
            HeaderText = "قيمة الرصيد",
            Visible = false,
            ReadOnly = true
        });
    }

    // ── إعداد أعمدة شبكة تحليل الأعمار ─────────────────────────────────────────

    private void _SetupAgingGridColumns()
    {
        dgvAging.AutoGenerateColumns = false;
        dgvAging.Columns.Clear();

        // 3 أعمدة فقط: الشريحة · المبلغ · النسبة (AgingReportDto يحمل 5 شرائح مبالغَ بلا عدد فواتير).
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColPeriod",
            HeaderText = "الفترة",
            FillWeight = 40,
            MinimumWidth = 200,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColAmount",
            HeaderText = "المبلغ المستحق",
            FillWeight = 35,
            MinimumWidth = 120,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColPercent",
            HeaderText = "النسبة",
            FillWeight = 25,
            MinimumWidth = 80,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
    }

    // ── تحديث الكشف ────────────────────────────────────────────────────────────

    /// <summary>
    /// يعيد قراءة الكشف من البيت الموحّد <see cref="IFinancialReportDesktopService.GetAccountStatementAsync"/>
    /// (فواتير · مدفوع مع الفاتورة · مرتجعات · سندات قبض · سندات عكس · رصيد افتتاحي) والتقادم من
    /// <see cref="IReportDesktopService.GetAgingReportAsync"/> — كل نداء يقرأ من الخدمة (لا لقطات قديمة).
    /// </summary>
    private async Task _RefreshStatementAsync()
    {
        // حارس مزدوج: لا عميل محدد (تظهر رسالة الاختيار) · ولا إعادة دخول أثناء تنفيذ الكشف.
        if (_selectedCustomer is null)
        {
            _ShowNoCustomerState();
            return;
        }
        // M-1: نداء أثناء تنفيذ الكشف (تغيير تاريخ/عميل) لا يُسقط صامتاً — يُسجَّل ويُعاد بعد finally.
        if (!btnRefresh.Enabled)
        {
            _refreshPending = true;
            return;
        }

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;

        // RULE-N169 — حكم نطاق التاريخ من بيته الواحد clsValidation، والرفض بصيغة عربية واحدة
        // معروضة داخل lblNoData (بلا حوار نمطي يتكرر مع كل تغيير من التاريخين — RULE-N25/N28).
        if (!clsValidation.IsDateRangeValid(from, to))
        {
            _ResetView(clsValidation.DateRangeErrorMessage);   // m-5: لا تُبقِ أرقام نطاق سابق
            return;
        }

        _SetBusy(true);
        Cursor = Cursors.WaitCursor;
        try
        {
            var customer = _selectedCustomer!;

            var statementResult = await _serviceProvider
                .GetRequiredService<IFinancialReportDesktopService>()
                .GetAccountStatementAsync(customer.Id, from, to);

            if (!statementResult.IsSuccess || statementResult.Value is null)
            {
                // M-3: فشل التحميل لا يُبقي رصيداً قديماً — تفريغ + رسالة عربية.
                _ShowStatementError(statementResult.Error);
                return;
            }

            var statementRows = statementResult.Value;

            // ── ملء الشبكة من صفوف البيت الموحّد ────────────────────────────────
            dgvStatement.Rows.Clear();

            decimal openingBalance = 0m;
            decimal totalDebit = 0m, totalCredit = 0m;
            decimal closingBalance = 0m;
            int movementsCount = 0;

            foreach (var entry in statementRows)
            {
                // صف الرصيد الافتتاحي: Description = «رصيد افتتاحي» وReferenceId <= 0 (Sequence = 0).
                bool isOpeningRow = entry.ReferenceId <= 0;

                int rowIndex = dgvStatement.Rows.Add(
                    isOpeningRow ? "" : entry.ReferenceId.ToString(),   // ColId — معرّف المستند الأصلي (RULE-N254: بلا اختلاق رقم للافتتاحي)
                    clsFormat.DateToDayMonthYear(entry.Date),
                    entry.Description,                                  // ColType — «البيان»
                    string.IsNullOrWhiteSpace(entry.ReferenceNumber) ? "—" : entry.ReferenceNumber,
                    entry.Debit > 0m ? clsFormat.Money(entry.Debit) : "",
                    entry.Credit > 0m ? clsFormat.Money(entry.Credit) : "",
                    clsFormat.Money(entry.Balance),
                    entry.Balance);                                     // ColBalanceValue — رقم للّون لا نص منسّق

                if (isOpeningRow)
                {
                    dgvStatement.Rows[rowIndex].Tag = "Opening";
                    openingBalance = entry.Balance;
                }
                else
                {
                    totalDebit += entry.Debit;
                    totalCredit += entry.Credit;
                    movementsCount++;
                }

                closingBalance = entry.Balance;
            }

            // ── بطاقات الملخص ──────────────────────────────────────────────────
            cardOpeningValue.Text = clsFormat.Money(openingBalance);
            cardDebitValue.Text = clsFormat.Money(totalDebit);
            cardCreditValue.Text = clsFormat.Money(totalCredit);
            cardClosingValue.Text = clsFormat.Money(closingBalance);
            cardClosingValue.ForeColor = closingBalance > 0m
                ? GreenThemeHelper.StatusDanger    // مدين (عليه)
                : closingBalance < 0m
                    ? GreenThemeHelper.StatusSuccess // دائن (له)
                    : GreenThemeHelper.StatusNeutral;

            // عدد الحركات في الفترة (بلا صف الرصيد الافتتاحي) — التسمية الثابتة: «عدد الحركات:»
            lblRecordsCount.Text = clsFormat.Number(movementsCount);

            // RULE-N22: إشعار «لا توجد بيانات» داخل الشاشة عند خلو الفترة من الحركات.
            lblNoData.Text = NoMovementsMessage;
            lblNoData.Visible = dgvStatement.Rows.Count == 0;
            if (lblNoData.Visible) lblNoData.BringToFront();

            // ── تحليل أعمار الديون من البيت الموحّد (نفس ما يعرضه frmAgingReport) ──
            var agingResult = await _serviceProvider
                .GetRequiredService<IReportDesktopService>()
                .GetAgingReportAsync("Customers", customer.Id);

            AgingReportDto? aging = null;
            if (agingResult.IsSuccess && agingResult.Value is not null)
            {
                aging = agingResult.Value.FirstOrDefault(a => a.PartyId == customer.Id);
                if (aging is null)
                {
                    Serilog.Log.Warning("لم يُوجد صف تحليل أعمار للعميل {CustomerId} في نتيجة التقرير", customer.Id);
                }
            }
            else
            {
                Serilog.Log.Warning("تعذر تحميل تحليل أعمار الديون للعميل {CustomerId}: {Error}", customer.Id, agingResult.Error);
            }

            _RenderAging(aging);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء إعداد كشف الحساب"); // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
            _ShowStatementError(null);
        }
        finally
        {
            Cursor = Cursors.Default;
            _SetBusy(false);

            // M-1: إن وصل تغيير أثناء التنفيذ أُعيد التوليد الآن بعد إعادة تمكين «تحديث» (بلا حلقة:
            // الإسقاط يحدث فقط حين يكون الزر معطلاً، وإعادة النداء تجري بعد تمكينه).
            if (_refreshPending)
            {
                _refreshPending = false;
                _ = _RefreshStatementAsync();
            }
        }
    }

    /// <summary>
    /// تفريغ الشبكتين وتصفير البطاقات وعدّاد الحركات، مع رسالة إشعار وسط الشبكة.
    /// تُستهلك في: «لا عميل محدد» · نطاق تاريخ معكوس · فشل تحميل الكشف (M-3/M-5).
    /// </summary>
    private void _ResetView(string message)
    {
        dgvStatement.Rows.Clear();
        dgvAging.Rows.Clear();

        cardOpeningValue.Text = clsFormat.Money(0m);
        cardDebitValue.Text = clsFormat.Money(0m);
        cardCreditValue.Text = clsFormat.Money(0m);
        cardClosingValue.Text = clsFormat.Money(0m);
        cardClosingValue.ForeColor = GreenThemeHelper.StatusNeutral;

        lblRecordsCount.Text = clsFormat.Number(0);

        lblNoData.Text = message;
        lblNoData.Visible = true;
        lblNoData.BringToFront();
    }

    /// <summary>
    /// M-3: فشل تحميل الكشف — تفريغ العرض كله (لا رصيد قديم) + إشعار + رسالة عربية واحدة.
    /// </summary>
    private void _ShowStatementError(string? error)
    {
        string message = string.IsNullOrWhiteSpace(error) ? LoadFailedMessage : error;
        _ResetView(message);
        clsDialogs.Error(message);
    }

    /// <summary>
    /// حالة «لا عميل محدد»: تفريغ الشبكتين وتصفير البطاقات وسطر إشعار يوجّه المستخدم إلى زر «اختيار عميل».
    /// </summary>
    private void _ShowNoCustomerState() => _ResetView(NoCustomerMessage);

    // ── عرض تحليل أعمار الديون ────────────────────────────────────────────────

    /// <summary>
    /// يعرض شرائح <see cref="AgingReportDto"/> الخمس (حالي · 1-30 · 31-60 · 61-90 · أكثر من 90)
    /// + صف الإجمالي، والنسبة = مبلغ الشريحة ÷ إجمالي الشرائح × 100 (صفر آمن).
    /// <c>null</c> ⇒ صف رسالة «تعذر تحميل تحليل الأعمار» (لا صفوف صفرية تُوهم «لا دين»).
    /// </summary>
    private void _RenderAging(AgingReportDto? aging)
    {
        dgvAging.Rows.Clear();

        if (aging is null)
        {
            dgvAging.Rows.Add("تعذر تحميل تحليل الأعمار", "—", "—");
            return;
        }

        decimal current = aging.Current;
        decimal d1To30 = aging.Days1To30;
        decimal d31To60 = aging.Days31To60;
        decimal d61To90 = aging.Days61To90;
        decimal d90Plus = aging.Days90Plus;
        decimal total = current + d1To30 + d31To60 + d61To90 + d90Plus;

        var buckets = new (string Label, decimal Amount)[]
        {
            ("الحالي", current),
            ("1-30 يوم", d1To30),
            ("31-60 يوم", d31To60),
            ("61-90 يوم", d61To90),
            ("أكثر من 90", d90Plus),
        };

        foreach (var (label, amount) in buckets)
        {
            decimal percentage = total > 0m ? amount / total * 100m : 0m;
            dgvAging.Rows.Add(
                label,
                clsFormat.Money(amount),
                clsFormat.Percent(percentage));
        }

        int totalRow = dgvAging.Rows.Add(
            "الإجمالي",
            clsFormat.Money(total),
            clsFormat.Percent(total > 0m ? 100m : 0m));
        dgvAging.Rows[totalRow].Tag = "Total";
        dgvAging.Rows[totalRow].DefaultCellStyle.Font = BoldFont;
    }

    // ── تنسيق الشبكة ───────────────────────────────────────────────────────────

    private void dgvStatement_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvStatement.Rows.Count) return;
        if (e.ColumnIndex < 0 || e.ColumnIndex >= dgvStatement.Columns.Count) return;

        bool isOpeningRow = dgvStatement.Rows[e.RowIndex].Tag as string == "Opening";

        if (isOpeningRow)
        {
            e.CellStyle.BackColor = GreenThemeHelper.StatusNeutralBack;
            e.CellStyle.ForeColor = GreenThemeHelper.StatusMuted;
            e.CellStyle.Font = BoldFont;
            return;
        }

        // RULE-N179 — القراءة عبر GridRowHelper وحده (اسم العمود ثم DataPropertyName)، لا Cells["..."].
        // ColType يحمل «البيان» القادم من البيت الموحّد (فاتورة بيع · مدفوع مع الفاتورة · مرتجع بيع · سند قبض · عكس سند قبض).
        string type = GridRowHelper.GetText(dgvStatement.Rows[e.RowIndex], "ColType");

        switch (dgvStatement.Columns[e.ColumnIndex].Name)
        {
            case "ColType":
                e.CellStyle.Font = BoldFont;
                e.CellStyle.ForeColor = type switch
                {
                    "فاتورة بيع" => GreenThemeHelper.StatusInfo,                                    // أزرق
                    "سند قبض" or "مدفوع مع الفاتورة" => GreenThemeHelper.StatusSuccess,            // أخضر
                    "مرتجع بيع" => GreenThemeHelper.StatusWarning,                                   // برتقالي
                    _ when type is not null && type.StartsWith("عكس سند قبض", StringComparison.Ordinal) => GreenThemeHelper.StatusDanger, // أحمر (مدين)
                    _ => GreenThemeHelper.StatusNeutral
                };
                break;

            case "ColDebit":
                if (e.Value is string debitText && debitText.Length > 0)
                {
                    e.CellStyle.ForeColor = GreenThemeHelper.StatusDanger;
                    e.CellStyle.Font = BoldFont;
                }
                break;

            case "ColCredit":
                if (e.Value is string creditText && creditText.Length > 0)
                {
                    e.CellStyle.ForeColor = GreenThemeHelper.StatusSuccess;
                    e.CellStyle.Font = BoldFont;
                }
                break;

            case "ColBalance":
                // اللون من **الرقم** المخزَّن (ColBalanceValue) لا من النص المنسّق للخلية
                // — تحليل نص منسّق يفشل مع فاصلة الآلاف/الأرقام العربية. القراءة عبر
                // GridRowHelper وحده (RULE-N179) فلا حلّ ثانٍ للخلية بالاسم.
                {
                    decimal balance = GridRowHelper.GetDecimal(dgvStatement.Rows[e.RowIndex], "ColBalanceValue");

                    e.CellStyle.Font = BoldFont;
                    e.CellStyle.ForeColor = balance > 0
                        ? GreenThemeHelper.StatusDanger    // مدين
                        : balance < 0
                            ? GreenThemeHelper.StatusSuccess // دائن
                            : GreenThemeHelper.StatusNeutral;
                }
                break;
        }
    }

    private void dgvAging_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvAging.Rows.Count) return;

        if (dgvAging.Rows[e.RowIndex].Tag as string == "Total")
        {
            e.CellStyle.BackColor = GreenThemeHelper.StatusNeutral;
            e.CellStyle.ForeColor = GreenThemeHelper.HeaderForeground;   // نص فاتح على شريط غامق — من البيت الواحد
            e.CellStyle.Font = BoldFont;
        }
    }

    // ── أحداث الواجهة ─────────────────────────────────────────────────────────

    /// <summary>يعرض العميل المختار وملخص رصيده — أو حالة «بلا عميل» مع تلميحات توضيحية.</summary>
    private void _UpdateCustomerDisplay()
    {
        if (_selectedCustomer is null)
        {
            lblSelectedCustomer.Text = "— اختر عميلاً —";
            txtCustomerId.Text = string.Empty;   // RULE-N254 — لا عميل مختار ⇒ لا رقم
            //lblCustomerInfo.Text = string.Empty;
            tooltip.SetToolTip(lblSelectedCustomer, "العميل المختار لعرض كشف حسابه");
            //tooltip.SetToolTip(lblCustomerInfo, "الرصيد الحالي والحد الائتماني للعميل المختار");
            return;
        }

        var customer = _selectedCustomer;
        lblSelectedCustomer.Text = customer.Name ?? string.Empty;
        txtCustomerId.Text = customer.Id > 0 ? customer.Id.ToString() : string.Empty;   // RULE-N254 — رقم العميل من قاعدة البيانات
        //lblCustomerInfo.Text = $"الرصيد الحالي: {clsFormat.Money(customer.CurrentBalance)} | الحد الائتماني: {clsFormat.Money(customer.CreditLimit)}";
        tooltip.SetToolTip(lblSelectedCustomer, $"{customer.Id} - {customer.Name}");
        //tooltip.SetToolTip(lblCustomerInfo, lblCustomerInfo.Text);
    }

    /// <summary>
    /// «اختيار عميل» (F4) — يفتح منتقي العملاء القائم <see cref="frmCustomerSelection"/> بالبحث.
    /// الإلغاء يترك الاختيار السابق والكشف كما هما. الاختيار يعيد توليد كشف العميل المحدد فقط.
    /// </summary>
    private void btnPickCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            using var dialog = _serviceProvider.GetRequiredService<frmCustomerSelection>();
            // RULE-N268 — الكائن المحمَّل يصل عبر DataBack قبل الإغلاق فيُستهلك بلا إعادة قراءة.
            CustomerDto? picked = null;
            dialog.DataBack += (_, value) => picked = value;
            if (dialog.ShowDialog(this) != DialogResult.OK || picked is not CustomerDto customer)
                return;

            _selectedCustomer = customer;
            _UpdateCustomerDisplay();
            _ = _RefreshStatementAsync();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء فتح قائمة العملاء في شاشة كشف الحساب"); // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
            clsDialogs.Error("تعذر فتح قائمة العملاء. يرجى إعادة المحاولة.");
        }
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
        => _ = _RefreshStatementAsync();

    private void dtpTo_ValueChanged(object sender, EventArgs e)
        => _ = _RefreshStatementAsync();

    private void btnRefresh_Click(object sender, EventArgs e)
        => _ = _RefreshStatementAsync();

    // ── قائمة السياق + النقر المزدوج (عرض للقراءة فقط — RULE-N23) ───────────────

    private void dgvStatement_DoubleClick(object sender, EventArgs e) => _ShowMovementDetails();

    private void cmsStatementRefresh_Click(object sender, EventArgs e) => _ = _RefreshStatementAsync();

    private void cmsStatementClose_Click(object sender, EventArgs e) => Close();

    /// <summary>عرض تفاصيل الحركة المحددة — لا يعدّل أي بيانات.</summary>
    private void _ShowMovementDetails()
    {
        if (dgvStatement.CurrentRow is not DataGridViewRow row) return;
        if (row.IsNewRow) return;

        string Cell(string columnName)
        {
            // RULE-N179 — القراءة عبر GridRowHelper وحده (اسم العمود ثم DataPropertyName)، لا Cells["..."].
            string value = GridRowHelper.GetText(row, columnName);
            return string.IsNullOrWhiteSpace(value) ? "—" : value;
        }

        string message =
            $"الرقم: {Cell("ColId")}{Environment.NewLine}" +
            $"التاريخ: {Cell("ColDate")}{Environment.NewLine}" +
            $"البيان: {Cell("ColType")}{Environment.NewLine}" +
            $"المرجع: {Cell("ColReference")}{Environment.NewLine}" +
            $"مدين: {Cell("ColDebit")}{Environment.NewLine}" +
            $"دائن: {Cell("ColCredit")}{Environment.NewLine}" +
            $"الرصيد: {Cell("ColBalance")}";

        clsDialogs.Info(message);
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();
}
