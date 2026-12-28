using Microsoft.Extensions.DependencyInjection;
using SalesSystem.DTO;
using SalesSystem.DTO.Responses;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Helpers;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Services.Mock;

namespace SalesSystem.Desktop.Screens.Customers.Forms;

/// <summary>
/// شاشة كشف حساب عميل — تعرض حركات العميل (فواتير بيع، مرتجعات، سندات قبض)
/// مع رصيد جاري تراكمي وتحليل أعمار الديون.
/// البيانات تُجمع من خدمات المحاكاة (Mock Services) الموجودة مسبقاً.
/// </summary>
public partial class frmCustomerStatement : Form
{
    private readonly IServiceProvider _serviceProvider;

    // ── نموذج حركة الكشف ────────────────────────────────────────────────────────
    private sealed class StatementMovement
    {
        // RULE-N254: معرّف المستند الأصلي من قاعدة البيانات (فاتورة/مرتجع/سند) — وليس ترتيب الصف.
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } = "";
        public string Reference { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
    }

    // ── نموذج شريحة أعمار الديون ────────────────────────────────────────────────
    private sealed class AgingBucket
    {
        public string Label { get; set; } = "";
        public int Count { get; set; }
        public decimal Amount { get; set; }
        public decimal Percentage { get; set; }
    }

    private const string NoCustomerMessage = "اختر عميلاً من زر «اختيار عميل» لعرض كشف الحساب";
    private const string NoMovementsMessage = "لا توجد حركات في الفترة المحددة";

    private CustomerDto? _selectedCustomer;
    private List<SalesInvoiceDto> _allInvoices = new();
    private List<SalesReturnDto> _allReturns = new();
    private List<CustomerReceiptDto> _allReceipts = new();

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
            (Keys.F5, () => _RefreshStatement()));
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
        _SetupGridColumns();
        _SetupAgingGridColumns();

        // الفترة الافتراضية = أول الشهر الحالي ← اليوم. تُضبط قبل أول تحميل
        // حتى لا يُعاد الكشف مرتين إضافيتين عبر ValueChanged (RULE-N113: بلا راية كتم وبلا Helper).
        dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dtpTo.Value = DateTime.Today;

        await _LoadBaseDataAsync();

        _UpdateCustomerDisplay();
        _RefreshStatement();
        ApplyGreenTheme();
    }

    // ── تحميل البيانات الأساسية من خدمات المحاكاة ─────────────────────────────

    private async Task _LoadBaseDataAsync()
    {
        Cursor = Cursors.WaitCursor;
        try
        {
            // فشل أي تحميل يُعلَن ويوقف الكشف: كشف ناقص التحميل يعرض رصيداً كاذباً بلا أي تحذير.

            // تحميل فواتير البيع
            var invoiceResult = await _serviceProvider.GetRequiredService<ISalesInvoiceDesktopService>()
                .GetAllAsync(status: 2); // المرحلة فقط
            if (!invoiceResult.IsSuccess)
            {
                clsDialogs.Error(invoiceResult.Error ?? "تعذر تحميل فواتير البيع.");
                return;
            }
            _allInvoices = invoiceResult.Value?.ToList() ?? new();

            // تحميل مرتجعات المبيعات
            var returnResult = await _serviceProvider.GetRequiredService<ISalesReturnDesktopService>()
                .GetAllAsync();
            if (!returnResult.IsSuccess)
            {
                clsDialogs.Error(returnResult.Error ?? "تعذر تحميل مرتجعات المبيعات.");
                return;
            }
            _allReturns = returnResult.Value?.ToList() ?? new();

            // تحميل سندات القبض
            var receiptResult = await _serviceProvider.GetRequiredService<ICustomerReceiptDesktopService>()
                .GetAllAsync();
            if (!receiptResult.IsSuccess)
            {
                clsDialogs.Error(receiptResult.Error ?? "تعذر تحميل سندات القبض.");
                return;
            }
            _allReceipts = receiptResult.Value?.ToList() ?? new();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء تحميل البيانات"); // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
            clsDialogs.Error("حدث خطأ أثناء تحميل البيانات. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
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
        dgvStatement.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColType",
            HeaderText = "النوع",
            FillWeight = 11,
            MinimumWidth = 90,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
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
            Name = "ColDescription",
            HeaderText = "البيان",
            FillWeight = 20,
            MinimumWidth = 160,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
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

        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColPeriod",
            HeaderText = "الفترة",
            FillWeight = 35,
            MinimumWidth = 200,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColInvCount",
            HeaderText = "عدد الفواتير",
            FillWeight = 15,
            MinimumWidth = 90,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColAmount",
            HeaderText = "المبلغ المستحق",
            FillWeight = 25,
            MinimumWidth = 120,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvAging.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ColPercent",
            HeaderText = "النسبة",
            FillWeight = 15,
            MinimumWidth = 80,
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
    }

    // ── تحديث الكشف ────────────────────────────────────────────────────────────

    private void _RefreshStatement()
    {
        // حارس مزدوج: لا عميل محدد (تظهر رسالة الاختيار) · ولا إعادة دخول أثناء تنفيذ الكشف.
        if (_selectedCustomer is null)
        {
            _ShowNoCustomerState();
            return;
        }
        if (!btnRefresh.Enabled) return;

        DateTime from = dtpFrom.Value.Date;
        DateTime to = dtpTo.Value.Date;

        // RULE-N169 — حكم نطاق التاريخ من بيته الواحد clsValidation، والرفض بصيغة عربية واحدة.
        if (!clsValidation.IsDateRangeValid(from, to))
        {
            clsDialogs.Warning(clsValidation.DateRangeErrorMessage);
            return;
        }

        _SetBusy(true);
        Cursor = Cursors.WaitCursor;
        try
        {
            var customer = _selectedCustomer!;

            // ── جمع الحركات الخام ──────────────────────────────────────────────
            var rawMovements = new List<StatementMovement>();

            // 1. فواتير البيع المرحلة لهذا العميل
            foreach (var inv in _allInvoices.Where(i => i.CustomerId == customer.Id))
            {
                if (inv.PaymentType == 2) // بيع آجل
                {
                    // المدين = إجمالي الفاتورة
                    rawMovements.Add(new StatementMovement
                    {
                        Id = inv.Id,
                        Date = inv.InvoiceDate,
                        Type = "فاتورة بيع",
                        Reference = inv.InvoiceNo.ToString(),
                        Description = $"فاتورة بيع آجلة [{clsFormat.Number(inv.Items.Count)} صنف]",
                        Debit = inv.NetTotal,
                        Credit = 0
                    });

                    // إذا دُفع جزء مع الفاتورة
                    if (inv.PaidAmount > 0)
                    {
                        rawMovements.Add(new StatementMovement
                        {
                            Id = inv.Id,
                            Date = inv.InvoiceDate,
                            Type = "دفعة مع الفاتورة",
                            Reference = $"DP-{inv.InvoiceNo}",
                            Description = $"دفعة نقدية مسددة فورياً مع الفاتورة {inv.InvoiceNo}",
                            Debit = 0,
                            Credit = inv.PaidAmount
                        });
                    }
                }
                else if (inv.PaymentType == 1) // بيع نقدي
                {
                    // بيع نقدي مرتبط بالعميل — مدين ودائن متساويان
                    rawMovements.Add(new StatementMovement
                    {
                        Id = inv.Id,
                        Date = inv.InvoiceDate,
                        Type = "فاتورة بيع نقدية",
                        Reference = inv.InvoiceNo.ToString(),
                        Description = "فاتورة بيع نقدية مسددة فوراً",
                        Debit = inv.NetTotal,
                        Credit = inv.NetTotal
                    });
                }
                else if (inv.PaymentType == 3) // مختلط
                {
                    rawMovements.Add(new StatementMovement
                    {
                        Id = inv.Id,
                        Date = inv.InvoiceDate,
                        Type = "فاتورة بيع",
                        Reference = inv.InvoiceNo.ToString(),
                        Description = $"فاتورة بيع مختلطة [{clsFormat.Number(inv.Items.Count)} صنف]",
                        Debit = inv.NetTotal,
                        Credit = 0
                    });

                    if (inv.PaidAmount > 0)
                    {
                        rawMovements.Add(new StatementMovement
                        {
                            Id = inv.Id,
                            Date = inv.InvoiceDate,
                            Type = "دفعة مختلطة",
                            Reference = $"DP-{inv.InvoiceNo}",
                            Description = "دفعة نقدية مع فاتورة مختلطة",
                            Debit = 0,
                            Credit = inv.PaidAmount
                        });
                    }
                }
            }

            // 2. مرتجعات المبيعات المرحلة لهذا العميل
            foreach (var ret in _allReturns.Where(r => r.CustomerId == customer.Id && r.Status == 2))
            {
                rawMovements.Add(new StatementMovement
                {
                    Id = ret.Id,
                    Date = ret.ReturnDate,
                    Type = "مردود مبيعات",
                    Reference = ret.ReturnNo.ToString(),
                    Description = $"مردود مبيعات [{clsFormat.Number(ret.Items.Count)} صنف]",
                    Debit = 0,
                    // RULE-N169/N172 — صافي المرتجع من البيت الواحد (TotalAmount − ReturnedDiscountAmount + ReturnedChargeAmount)
                    Credit = MockCashBoxReportDesktopService.SalesReturnNetAmount(ret)
                });
            }

            // 3. سندات القبض المرحلة لهذا العميل
            foreach (var receipt in _allReceipts.Where(r => r.CustomerId == customer.Id && r.Status == 2))
            {
                string payMethod = receipt.PaymentMethodName ?? "نقدي";
                rawMovements.Add(new StatementMovement
                {
                    Id = receipt.Id,
                    Date = receipt.ReceiptDate,
                    Type = "سند قبض",
                    Reference = receipt.ReceiptNo.ToString(),
                    Description = $"سند قبض ({payMethod})",
                    Debit = 0,
                    Credit = receipt.Amount
                });
            }

            // ── ترتيب زمني ─────────────────────────────────────────────────────
            // الترتيب على التاريخ نفسه (بلا مفتاح نصي مكتوب يدوياً) وOrderBy مستقرّ،
            // فيبقى ترتيب حركات اليوم الواحد كما أُضيفت: الفاتورة ثم دفعتِها.
            rawMovements = rawMovements.OrderBy(m => m.Date).ToList();

            // ── حساب الرصيد السابق (قبل الفترة) ───────────────────────────────
            decimal openingBalance = 0m;
            var periodMovements = new List<StatementMovement>();

            foreach (var m in rawMovements)
            {
                if (m.Date.Date < from)
                {
                    openingBalance += m.Debit - m.Credit;
                }
                else if (m.Date.Date <= to)
                {
                    periodMovements.Add(m);
                }
            }

            // ── ملء الشبكة مع الرصيد الجاري ────────────────────────────────────
            dgvStatement.Rows.Clear();

            // صف الرصيد السابق
            if (openingBalance != 0)
            {
                int rowIdx = dgvStatement.Rows.Add(
                    "",                           // ColId — صف الرصيد السابق بلا مستند (RULE-N254: بلا اختلاق رقم)
                    clsFormat.DateToDayMonthYear(from),
                    "رصيد سابق",
                    "—",
                    "الرصيد المحمل من فترة سابقة",
                    "",
                    "",
                    clsFormat.Money(openingBalance),
                    openingBalance);          // ColBalanceValue — رقم للّون لا نص منسّق
                dgvStatement.Rows[rowIdx].Tag = "Opening";
            }

            decimal running = openingBalance;
            decimal totalDebit = 0, totalCredit = 0;

            foreach (var m in periodMovements)
            {
                running += m.Debit - m.Credit;
                totalDebit += m.Debit;
                totalCredit += m.Credit;

                dgvStatement.Rows.Add(
                    m.Id,                          // ColId — معرّف المستند الأصلي من قاعدة البيانات (RULE-N254)
                    clsFormat.DateToDayMonthYear(m.Date),
                    m.Type,
                    m.Reference,
                    m.Description,
                    m.Debit > 0 ? clsFormat.Money(m.Debit) : "",
                    m.Credit > 0 ? clsFormat.Money(m.Credit) : "",
                    clsFormat.Money(running),
                    running);                 // ColBalanceValue — رقم للّون لا نص منسّق
            }

            // ── بطاقات الملخص ──────────────────────────────────────────────────
            cardOpeningValue.Text = clsFormat.Money(openingBalance);
            cardDebitValue.Text = clsFormat.Money(totalDebit);
            cardCreditValue.Text = clsFormat.Money(totalCredit);
            cardClosingValue.Text = clsFormat.Money(running);
            cardClosingValue.ForeColor = running > 0
                ? GreenThemeHelper.StatusDanger    // مدين (عليه)
                : running < 0
                    ? GreenThemeHelper.StatusSuccess // دائن (له)
                    : GreenThemeHelper.StatusNeutral;

            lblRecordsCount.Text = clsFormat.Number(periodMovements.Count);

            // RULE-N22: إشعار «لا توجد بيانات» داخل الشاشة عند خلو الفترة من الحركات.
            lblNoData.Text = NoMovementsMessage;
            lblNoData.Visible = dgvStatement.Rows.Count == 0;
            if (lblNoData.Visible) lblNoData.BringToFront();

            // ── تحليل أعمار الديون ──────────────────────────────────────────────
            // العمر يُقاس إلى **نهاية الفترة** (تاريخ الكشف) لا بدايتها، وإلا صُنِّف الدَّين
            // المتأخر أحدث مما هو عليه فعلاً.
            _CalculateAging(customer.Id, to);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء إعداد كشف الحساب"); // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
            clsDialogs.Error("حدث خطأ أثناء إعداد كشف الحساب. يرجى إعادة المحاولة.");
        }
        finally
        {
            Cursor = Cursors.Default;
            _SetBusy(false);
        }
    }

    /// <summary>
    /// حالة «لا عميل محدد»: تفريغ الشبكتين وتصفير البطاقات وسطر إشعار يوجّه المستخدم إلى زر «اختيار عميل».
    /// </summary>
    private void _ShowNoCustomerState()
    {
        dgvStatement.Rows.Clear();
        dgvAging.Rows.Clear();

        cardOpeningValue.Text = clsFormat.Money(0m);
        cardDebitValue.Text = clsFormat.Money(0m);
        cardCreditValue.Text = clsFormat.Money(0m);
        cardClosingValue.Text = clsFormat.Money(0m);
        cardClosingValue.ForeColor = GreenThemeHelper.StatusNeutral;

        lblRecordsCount.Text = clsFormat.Number(0);

        lblNoData.Text = NoCustomerMessage;
        lblNoData.Visible = true;
        lblNoData.BringToFront();
    }

    // ── حساب تحليل أعمار الديون ────────────────────────────────────────────────

    private void _CalculateAging(int customerId, DateTime asOfDate)
    {
        // فواتير بيع آجلة أو مختلطة مرحلة بها مبلغ متبقي (TASK-069: المختلط جزء نقدي والباقي على الحساب)
        var creditInvoices = _allInvoices.Where(inv =>
            inv.CustomerId == customerId &&
            inv.PaymentType is 2 or 3 &&
            inv.Status == 2 &&
            inv.RemainingAmount > 0).ToList();

        var b0_30 = new AgingBucket { Label = "0 - 30 يوم (حالي)" };
        var b31_60 = new AgingBucket { Label = "31 - 60 يوم (متأخر أول)" };
        var b61_90 = new AgingBucket { Label = "61 - 90 يوم (متأخر ثانٍ)" };
        var b91Plus = new AgingBucket { Label = "+90 يوم (حرج)" };

        foreach (var inv in creditInvoices)
        {
            int days = (int)(asOfDate - inv.InvoiceDate).TotalDays;
            if (days < 0) days = 0;

            if (days <= 30)
            {
                b0_30.Count++;
                b0_30.Amount += inv.RemainingAmount;
            }
            else if (days <= 60)
            {
                b31_60.Count++;
                b31_60.Amount += inv.RemainingAmount;
            }
            else if (days <= 90)
            {
                b61_90.Count++;
                b61_90.Amount += inv.RemainingAmount;
            }
            else
            {
                b91Plus.Count++;
                b91Plus.Amount += inv.RemainingAmount;
            }
        }

        decimal totalOverdue = b0_30.Amount + b31_60.Amount + b61_90.Amount + b91Plus.Amount;

        // بلا تقريب محلي: نص النسبة يُصاغ في بيته الواحد clsFormat.Percent بقيمته الكاملة.
        b0_30.Percentage = totalOverdue > 0 ? b0_30.Amount / totalOverdue * 100 : 0;
        b31_60.Percentage = totalOverdue > 0 ? b31_60.Amount / totalOverdue * 100 : 0;
        b61_90.Percentage = totalOverdue > 0 ? b61_90.Amount / totalOverdue * 100 : 0;
        b91Plus.Percentage = totalOverdue > 0 ? b91Plus.Amount / totalOverdue * 100 : 0;

        var buckets = new[] { b0_30, b31_60, b61_90, b91Plus };

        dgvAging.Rows.Clear();
        foreach (var b in buckets)
        {
            dgvAging.Rows.Add(
                b.Label,
                clsFormat.Number(b.Count),
                clsFormat.Money(b.Amount),
                clsFormat.Percent(b.Percentage));
        }

        // صف الإجمالي
        int totalRow = dgvAging.Rows.Add(
            "الإجمالي",
            clsFormat.Number(creditInvoices.Count),
            clsFormat.Money(totalOverdue),
            clsFormat.Percent(totalOverdue > 0 ? 100m : 0m));
        dgvAging.Rows[totalRow].Tag = "Total";
        dgvAging.Rows[totalRow].DefaultCellStyle.Font = new Font(dgvAging.Font, FontStyle.Bold);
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
            e.CellStyle.Font = new Font(dgvStatement.Font, FontStyle.Bold);
            return;
        }

        // RULE-N179 — القراءة عبر GridRowHelper وحده (اسم العمود ثم DataPropertyName)، لا Cells["..."].
        string type = GridRowHelper.GetText(dgvStatement.Rows[e.RowIndex], "ColType");

        switch (dgvStatement.Columns[e.ColumnIndex].Name)
        {
            case "ColType":
                e.CellStyle.Font = new Font(dgvStatement.Font, FontStyle.Bold);
                e.CellStyle.ForeColor = type switch
                {
                    "فاتورة بيع" or "فاتورة بيع نقدية" => GreenThemeHelper.StatusInfo,     // أزرق
                    "سند قبض" or "دفعة مع الفاتورة" or "دفعة مختلطة" => GreenThemeHelper.StatusSuccess,    // أخضر
                    "مردود مبيعات" => GreenThemeHelper.StatusWarning,   // برتقالي
                    _ => GreenThemeHelper.StatusNeutral
                };
                break;

            case "ColDebit":
                if (e.Value is string debitText && debitText.Length > 0)
                {
                    e.CellStyle.ForeColor = GreenThemeHelper.StatusDanger;
                    e.CellStyle.Font = new Font(dgvStatement.Font, FontStyle.Bold);
                }
                break;

            case "ColCredit":
                if (e.Value is string creditText && creditText.Length > 0)
                {
                    e.CellStyle.ForeColor = GreenThemeHelper.StatusSuccess;
                    e.CellStyle.Font = new Font(dgvStatement.Font, FontStyle.Bold);
                }
                break;

            case "ColBalance":
                // اللون من **الرقم** المخزَّن (ColBalanceValue) لا من النص المنسّق للخلية
                // — تحليل نص منسّق يفشل مع فاصلة الآلاف/الأرقام العربية. القراءة عبر
                // GridRowHelper وحده (RULE-N179) فلا حلّ ثانٍ للخلية بالاسم.
                {
                    decimal balance = GridRowHelper.GetDecimal(dgvStatement.Rows[e.RowIndex], "ColBalanceValue");

                    e.CellStyle.Font = new Font(dgvStatement.Font, FontStyle.Bold);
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
            e.CellStyle.Font = new Font(dgvAging.Font, FontStyle.Bold);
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
            _RefreshStatement();
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "خطأ أثناء فتح قائمة العملاء في شاشة كشف الحساب"); // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
            clsDialogs.Error("تعذر فتح قائمة العملاء. يرجى إعادة المحاولة.");
        }
    }

    private void dtpFrom_ValueChanged(object sender, EventArgs e)
        => _RefreshStatement();

    private void dtpTo_ValueChanged(object sender, EventArgs e)
        => _RefreshStatement();

    private void btnRefresh_Click(object sender, EventArgs e)
        => _RefreshStatement();

    // ── قائمة السياق + النقر المزدوج (عرض للقراءة فقط — RULE-N23) ───────────────

    private void dgvStatement_DoubleClick(object sender, EventArgs e) => _ShowMovementDetails();

    private void cmsStatementRefresh_Click(object sender, EventArgs e) => _RefreshStatement();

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
            $"التاريخ: {Cell("ColDate")}{Environment.NewLine}" +
            $"النوع: {Cell("ColType")}{Environment.NewLine}" +
            $"المرجع: {Cell("ColReference")}{Environment.NewLine}" +
            $"البيان: {Cell("ColDescription")}{Environment.NewLine}" +
            $"مدين: {Cell("ColDebit")}{Environment.NewLine}" +
            $"دائن: {Cell("ColCredit")}{Environment.NewLine}" +
            $"الرصيد: {Cell("ColBalance")}";

        clsDialogs.Info(message);
    }

    private void btnClose_Click(object sender, EventArgs e)
        => Close();

    private void flowFilter_Paint(object sender, PaintEventArgs e)
    {

    }
}
