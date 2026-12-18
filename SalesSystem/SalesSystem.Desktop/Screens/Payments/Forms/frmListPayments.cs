using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Globalization;
using SalesSystem.DTO;
using SalesSystem.DTO.Common;
using SalesSystem.Desktop.GlobalClasses;
using SalesSystem.Desktop.Services.Interfaces;
using SalesSystem.Desktop.Screens.Payments;
using SalesSystem.Desktop.Screens.CustomerReceipts.Forms;
using SalesSystem.Desktop.Helpers;

namespace SalesSystem.Desktop.Screens.Payments.Forms
{
    public partial class frmListPayments : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private DataTable _customerTable = new();
        private DataView _customerView = new();
        private DataTable _supplierTable = new();
        private DataView _supplierView = new();

        /// <summary>يمنع تطبيق التصفية أثناء ضبط القيم برمجياً (RULE-N59 — تصفية فورية بلا وميض).</summary>
        private bool _isInitializing;

        // RULE-N148: القيم الافتراضية الملتقطة عند الإنشاء — يعود إليها «مسح التصفية».
        private int _defaultFilterByIndex = 1;
        private int _defaultStatusIndex;
        private DateTime _defaultFrom = DateTime.Today;
        private DateTime _defaultTo = DateTime.Today;

        /// <summary>
        /// T-39 (عقد مجمَّد): <c>ISupplierPaymentDesktopService</c> لا يعرّض <c>UpdateAsync</c> — لا مسار
        /// تعديل لسند صرف بعد حفظه، فلا يُفتح سند جديد فارغ بدل السند المحدد (كان يُنشئ سنداً مكرراً).
        /// </summary>
        private const string SupplierEditUnavailableMessage =
            "تعديل سند الصرف غير متاح — لا يتيح العقد تعديل سند صرف بعد حفظه. أنشئ سنداً جديداً إن لزم.";

        public frmListPayments(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();

            _InitializeFilters();   // RULE-N57 — عناصر gbFilter ونطاق التاريخ الابتدائي
            _InitializeToolTips();  // RULE-N47 — كل زر/حقل تصفية وله تلميح

            KeyboardHelper.WireEnterAsTab(this);                                        // RULE-N40
            KeyboardHelper.WireSelectAllOnFocus(this);                                  // RULE-N41
            KeyboardHelper.WireFocusHighlight(this, ThemePalette.DefaultFor(ThemePalette.SelectionRowColor)); // RULE-N46
            KeyboardHelper.WireArrowNavigation(this);                                   // RULE-N45
            KeyboardHelper.WireButtonDisabledVisual(btnAddCustomerPayment, btnAddSupplierPayment, btnClearFilters, btnRefresh); // RULE-N43
            KeyboardHelper.WireGlobalShortcuts(this,                                    // RULE-N47
                (Keys.F2, _AddNewForActiveTab),
                (Keys.F5, _RefreshActiveTab),
                (Keys.Escape, _GlobalEscape));

            // RULE-N147: Enter = الزر الأساسي = «سند جديد» للتبويب النشط (لا يوجد زر «جديد» موحّد في هذه الشاشة).
            KeyboardHelper.WireModeEnter(this, _PrimaryActionButton);
            AcceptButton = _PrimaryActionButton();

            FilterPanelHelper.Attach(this, _serviceProvider);
        }

        /// <summary>الثيم الأخضر (RULE-N50…RULE-N53) — يُستدعى أخيراً بعد ThemeHelper ليردّ الألوان.</summary>
        private void ApplyGreenTheme()
        {
            GreenThemeHelper.ApplyHeader(lblMode);
            GreenThemeHelper.ApplyGrid(dgvCustomerPayments);
            GreenThemeHelper.ApplyGrid(dgvSupplierPayments);

            // RULE-N22: سلوك شبكتي العرض تعلنه الشاشة نفسها — ApplyGrid لا يلمسه (RULE-N52).
            dgvCustomerPayments.ReadOnly = true;
            dgvCustomerPayments.AllowUserToAddRows = false;
            dgvCustomerPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomerPayments.MultiSelect = false;

            dgvSupplierPayments.ReadOnly = true;
            dgvSupplierPayments.AllowUserToAddRows = false;
            dgvSupplierPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSupplierPayments.MultiSelect = false;

            // RULE-N53/N54: النص المميّز يُستهلك من ثوابت الثيم لا من قيم مكرّرة.
            lblSummary.ForeColor = GreenThemeHelper.TextStrong;

            GreenThemeHelper.Apply(this);   // ← الأخير دائماً (RULE-N50)
        }

        // ── التصفية (§2.22) ────────────────────────────────────────────────────

        /// <summary>RULE-N57: تجهيز عناصر gbFilter ونطاق التاريخ الابتدائي.</summary>
        private void _InitializeFilters()
        {
            _isInitializing = true;
            try
            {
                cbFilterBy.Items.Clear();
                cbFilterBy.Items.AddRange(new object[]
                {
                    "لا شيء",
                    "المستفيد/المورد",
                    "رقم السند",
                    "البيان",
                    "المبلغ"
                });

                cbStatus.Items.Clear();
                cbStatus.Items.Add("الكل");   // العنصر المحايد ليس نص حالة

                // RULE-N169: نصوص الحالات من البيت الواحد — لا تُكرَّر هنا (RULE-N172).
                foreach (var option in DocumentTextHelper.StatusOptions)
                    cbStatus.Items.Add(option.Text);

                cbFilterBy.SelectedIndex = 1;   // المستفيد/المورد
                cbStatus.SelectedIndex = 0;     // الكل

                // نطاق ابتدائي واسع (آخر 4 أشهر) كي لا تُخفى السندات القديمة عند فتح الشاشة،
                // وهو **الافتراضي الوحيد** الذي يعيده «مسح التصفية» وEsc عبر _defaultFrom/_defaultTo
                // (RULE-N148 / RULE-N169) — لا قيمة افتراضية ثانية في الشاشة.
                var today = DateTime.Today;
                dtpFrom.Value = new DateTime(today.Year, today.Month, 1).AddMonths(-3);
                dtpTo.Value = today;

                txtFilterValue.Visible = true;

                // RULE-N148: تُلتقط القيم الافتراضية هنا لأنها مصدر «مسح التصفية».
                _defaultFilterByIndex = cbFilterBy.SelectedIndex;
                _defaultStatusIndex = cbStatus.SelectedIndex;
                _defaultFrom = dtpFrom.Value;
                _defaultTo = dtpTo.Value;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        /// <summary>RULE-N47: تلميحات الأزرار/الحقول مع اختصاراتها.</summary>
        private void _InitializeToolTips()
        {
            toolTip1.SetToolTip(cbFilterBy, "اختر الحقل الذي تُصفّي به السندات");
            toolTip1.SetToolTip(txtFilterValue, "اكتب قيمة التصفية — تُطبَّق فوراً (Enter يطبّق)");
            toolTip1.SetToolTip(cbStatus, "حالة السند: الكل / مسودة / مرحل / ملغي (سندات القبض)");
            toolTip1.SetToolTip(dtpFrom, "تاريخ البداية (من)");
            toolTip1.SetToolTip(dtpTo, "تاريخ النهاية (إلى)");
            toolTip1.SetToolTip(btnRangeToday, "تصفية سندات اليوم فقط");
            toolTip1.SetToolTip(btnRangeMonth, "من بداية الشهر الحالي حتى اليوم");
            toolTip1.SetToolTip(btnRange30, "آخر 30 يوماً");
            toolTip1.SetToolTip(chkOnlyCancelled, "إظهار السندات الملغاة فقط");
            toolTip1.SetToolTip(btnAddCustomerPayment, "سند قبض جديد (F2)");
            toolTip1.SetToolTip(btnAddSupplierPayment, "سند صرف جديد (F2)");
            toolTip1.SetToolTip(btnClose, "إغلاق الشاشة");
        }

        /// <summary>RULE-N59: تصفية فورية على الشبكتين + تحديث شريط الملخص.</summary>
        private void _ApplyFilter()
        {
            if (_isInitializing)
                return;

            try
            {
                if (_customerView.Table != null)
                    _customerView.RowFilter = _BuildCustomerFilter();

                if (_supplierView.Table != null)
                    _supplierView.RowFilter = _BuildSupplierFilter();
            }
            catch (Exception ex)
            {
                // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
                Serilog.Log.Error(ex, "فشل تطبيق تصفية المقبوضات والمدفوعات");
                clsDialogs.Warning("تعذر تطبيق التصفية الحالية. يرجى تعديل معايير التصفية.");
                return;
            }

            _UpdateSummary();
            _UpdateClearFiltersState();   // RULE-N148 — بعد كل تطبيق تصفية
        }

        /// <summary>
        /// «مسح التصفية» (RULE-N148) — يمسح **أدوات التصفية فقط** ويعيد الشبكة إلى وضعها الافتراضي،
        /// بلا إعادة تحميل ولا لمس للبيانات. «تحديث» (F5) هو المسؤول عن إعادة تحميل الشاشة.
        /// </summary>
        private void btnClearFilters_Click(object sender, EventArgs e)
        {
            _ClearAllFilters();
            txtFilterValue.Focus();
        }

        /// <summary>تفريغ أدوات التصفية وحدها إلى قيمها الافتراضية (بلا تطبيق ولا تحميل).</summary>
        private void _ClearFilterInputs()
        {
            _isInitializing = true;
            try
            {
                txtFilterValue.Clear();
                cbFilterBy.SelectedIndex = _defaultFilterByIndex;
                cbStatus.SelectedIndex = _defaultStatusIndex;
                chkOnlyCancelled.Checked = false;

                dtpFrom.Value = _defaultFrom;
                dtpTo.Value = _defaultTo;

                txtFilterValue.Visible = cbFilterBy.SelectedIndex > 0;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        /// <summary>يمسح كل أدوات التصفية ويعيد الشبكة إلى حالتها الافتراضية بلا إعادة تحميل (RULE-N148).</summary>
        private void _ClearAllFilters()
        {
            _ClearFilterInputs();
            _ApplyFilter();
        }

        /// <summary>RULE-N43: زر «مسح التصفية» مفعّل فقط عند وجود تصفية تختلف عن الافتراضي.</summary>
        private void _UpdateClearFiltersState()
        {
            btnClearFilters.Enabled =
                !string.IsNullOrWhiteSpace(txtFilterValue.Text)
                || cbFilterBy.SelectedIndex != _defaultFilterByIndex
                || cbStatus.SelectedIndex != _defaultStatusIndex
                || chkOnlyCancelled.Checked
                || dtpFrom.Value.Date != _defaultFrom.Date
                || dtpTo.Value.Date != _defaultTo.Date;
        }

        /// <summary>RULE-N60: بناء التصفية بأسماء أعمدة معروفة — لا نص المستخدم مباشرة.</summary>
        private string _BuildCustomerFilter()
        {
            var parts = new List<string>
            {
                _DateRangeClause("ReceiptDate")
            };

            if (chkOnlyCancelled.Checked)
                parts.Add("Status = 3");
            else if (cbStatus.SelectedIndex > 0)
                // القيمة الرقمية للحالة من العنصر المختار — 1 مسودة · 2 مرحل · 3 ملغي (RULE-N60)
                parts.Add($"Status = {cbStatus.SelectedIndex}");

            string text = txtFilterValue.Text.Trim();
            int filterBy = cbFilterBy.SelectedIndex;

            if (filterBy > 0 && text.Length > 0)
            {
                switch (filterBy)
                {
                    case 1:
                        parts.Add(RowFilterHelper.Like("CustomerName", text));
                        break;
                    case 2:
                        parts.Add(int.TryParse(text, out int receiptNo)
                            ? $"ReceiptNo = {receiptNo}"
                            : "ReceiptNo < 0");
                        break;
                    case 3:
                        parts.Add(RowFilterHelper.Like("Notes", text));
                        break;
                    case 4:
                        // RULE-N169: قارئ الأرقام الواحد (يتكفّل بالفاصل الحيّ والأرقام العربية) — لا decimal.TryParse محلي.
                        parts.Add(clsFormat.TryParseMoney(text, out decimal amount)
                            ? $"Amount = {amount.ToString(CultureInfo.InvariantCulture)}"
                            : "Amount < 0");
                        break;
                }
            }

            return string.Join(" AND ", parts);
        }

        /// <summary>سندات الصرف: الحالة معروضة في الشبكة (StatusName) لكن تصفية الحالة تبقى على سندات القبض — فتُصفّى هنا بالتاريخ والبحث النصي فقط.</summary>
        private string _BuildSupplierFilter()
        {
            var parts = new List<string>
            {
                _DateRangeClause("PaymentDate")
            };

            string text = txtFilterValue.Text.Trim();
            int filterBy = cbFilterBy.SelectedIndex;

            if (filterBy > 0 && text.Length > 0)
            {
                switch (filterBy)
                {
                    case 1:
                        parts.Add(RowFilterHelper.Like("SupplierName", text));
                        break;
                    case 2:
                        parts.Add(RowFilterHelper.Like("PaymentNo", text));
                        break;
                    case 3:
                        parts.Add(RowFilterHelper.Like("Notes", text));
                        break;
                    case 4:
                        // RULE-N169: قارئ الأرقام الواحد (يتكفّل بالفاصل الحيّ والأرقام العربية) — لا decimal.TryParse محلي.
                        parts.Add(clsFormat.TryParseMoney(text, out decimal amount)
                            ? $"Amount = {amount.ToString(CultureInfo.InvariantCulture)}"
                            : "Amount < 0");
                        break;
                }
            }

            return string.Join(" AND ", parts);
        }

        /// <summary>نطاق التاريخ على عمود نصي بصيغة yyyy/MM/dd (ترتيب نصي = ترتيب زمني).</summary>
        private string _DateRangeClause(string column)
            => $"{column} >= '{dtpFrom.Value:yyyy/MM/dd}' AND {column} <= '{dtpTo.Value:yyyy/MM/dd}'";

        /// <summary>RULE-N61: «المعروض: N من M — الإجمالي: X» بعد كل تصفية أو تحميل.</summary>
        private void _UpdateSummary()
        {
            bool isSupplierTab = tabPayments.SelectedTab == tpSupplierPayments;

            int shown = 0;
            int total = 0;
            int posted = 0;
            int cancelled = 0;
            decimal sum = 0m;

            try
            {
                if (isSupplierTab)
                {
                    total = _supplierTable.Rows.Count;

                    if (_supplierView.Table != null)
                    {
                        foreach (DataRowView row in _supplierView)
                        {
                            shown++;
                            sum += _AmountOf(row);
                        }
                    }
                }
                else
                {
                    total = _customerTable.Rows.Count;

                    if (_customerView.Table != null)
                    {
                        foreach (DataRowView row in _customerView)
                        {
                            shown++;
                            sum += _AmountOf(row);

                            byte status = _StatusOf(row);
                            if (status == 2) posted++;
                            else if (status == 3) cancelled++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, "فشل حساب ملخص المقبوضات والمدفوعات");
            }

            lblCustomerCount.Text = _customerView.Table != null ? clsFormat.Number(_customerView.Count) : clsFormat.Number(0);
            lblSupplierCount.Text = _supplierView.Table != null ? clsFormat.Number(_supplierView.Count) : clsFormat.Number(0);

            // RULE-N22: سطر «لا توجد بيانات» لكل تبويب بعد كل تصفية.
            _UpdateEmptyState(lblCustomerEmpty, _customerView);
            _UpdateEmptyState(lblSupplierEmpty, _supplierView);

            string summary = $"المعروض: {clsFormat.Number(shown)} من {clsFormat.Number(total)} — الإجمالي: {clsFormat.Money(sum)}";

            // عدّادات الحالة (مرحّل/ملغى) تبقى لسندات القبض — تصفية الحالة لا تُطبَّق على تبويب سندات الصرف.
            if (!isSupplierTab)
                summary += $" · مرحّل: {clsFormat.Number(posted)} · ملغى: {clsFormat.Number(cancelled)}";

            lblSummary.Text = summary;
        }

        /// <summary>يُظهر/يُخفي سطر «لا توجد بيانات» حسب عدد أسطر العرض المصفّى (RULE-N22).</summary>
        private static void _UpdateEmptyState(Label label, DataView view)
        {
            label.Visible = view.Table == null || view.Count == 0;

            if (label.Visible)
                label.BringToFront();
        }

        private static decimal _AmountOf(DataRowView row)
        {
            if (!row.Row.Table.Columns.Contains("Amount"))
                return 0m;

            object? value = row["Amount"];
            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        private static byte _StatusOf(DataRowView row)
        {
            if (!row.Row.Table.Columns.Contains("Status"))
                return 0;

            object? value = row["Status"];
            return value == null || value == DBNull.Value ? (byte)0 : Convert.ToByte(value);
        }

        /// <summary>
        /// معرّف السند المحدد — من العمود الداخلي «Id» في <see cref="DataView"/> (لا من ترتيب الأعمدة المعروضة).
        /// </summary>
        private static int _GetSelectedId(DataGridView grid)
        {
            if (grid.CurrentRow?.DataBoundItem is not DataRowView row)
                return -1;

            if (!row.Row.Table.Columns.Contains("Id"))
                return -1;

            object? value = row["Id"];
            return value == null || value == DBNull.Value ? -1 : Convert.ToInt32(value);
        }

        /// <summary>
        /// RULE-N59/RULE-N148: Esc يمسح كل التصفية ويعيد **نفس** الافتراضي الذي يعيده
        /// «مسح التصفية» — مصدر واحد (<c>_ClearFilterInputs</c> + <c>_defaultFrom/_defaultTo</c>)
        /// فلا يعود النطاق إلى «هذا الشهر» بينما افتراضي الشاشة نطاق أوسع.
        /// </summary>
        private void _ResetFilters()
        {
            _ClearAllFilters();
            txtFilterValue.Focus();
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

            _ApplyFilter();
        }

        /// <summary>RULE-N47 + RULE-N59: Esc داخل صندوق التصفية = مسحها، وخارجه = إغلاق الشاشة.</summary>
        private void _GlobalEscape()
        {
            if (gbFilter.ContainsFocus)
            {
                _ResetFilters();
                return;
            }

            Close();
        }

        // ── أحداث التصفية (فورية — RULE-N59) ───────────────────────────────────

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

            txtFilterValue.Visible = cbFilterBy.SelectedIndex > 0;

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Clear();
                txtFilterValue.Focus();
            }

            _ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

            _ApplyFilter();
        }

        /// <summary>RULE-N59: Enter يطبّق التصفية فوراً.</summary>
        private void txtFilterValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || e.Modifiers != Keys.None)
                return;

            e.SuppressKeyPress = true;
            e.Handled = true;
            _ApplyFilter();
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

            _ApplyFilter();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

            _ApplyFilter();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

            _ApplyFilter();
        }

        private void chkOnlyCancelled_CheckedChanged(object sender, EventArgs e)
        {
            if (_isInitializing)
                return;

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

        private void tabPayments_SelectedIndexChanged(object sender, EventArgs e)
        {
            // تصفية الحالة تخص سندات القبض — تُعطَّل أدوات الحالة على تبويب سندات الصرف.
            bool isSupplierTab = tabPayments.SelectedTab == tpSupplierPayments;
            cbStatus.Enabled = !isSupplierTab;
            chkOnlyCancelled.Enabled = !isSupplierTab;

            AcceptButton = _PrimaryActionButton();   // RULE-N147 — يتبع التبويب النشط
            _UpdateSummary();
        }

        // ── الشبكات ────────────────────────────────────────────────────────────

        private void _SetupCustomerGrid()
        {
            dgvCustomerPayments.AutoGenerateColumns = false;   // حتى لا يظهر عمود Status الداخلي
            dgvCustomerPayments.Columns.Clear();

            var cols = new[]
            {
                new { Name = "ReceiptNo",     Header = "\u0631\u0642\u0645 \u0627\u0644\u0633\u0646\u062f",   Width = 100 },
                new { Name = "CustomerName",  Header = "\u0627\u0633\u0645 \u0627\u0644\u0639\u0645\u064a\u0644", Width = 200 },
                new { Name = "Amount",        Header = "\u0627\u0644\u0645\u0628\u0644\u063a",              Width = 120 },
                new { Name = "ReceiptDate",   Header = "\u0627\u0644\u062a\u0627\u0631\u064a\u062e",        Width = 110 },
                new { Name = "Notes",         Header = "\u0627\u0644\u0628\u064a\u0627\u0646",              Width = 150 },
            };

            foreach (var c in cols)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    Name = c.Name,
                    HeaderText = c.Header,
                    DataPropertyName = c.Name,
                    Width = c.Width,
                    ReadOnly = true,
                };

                dgvCustomerPayments.Columns.Add(column);

                // RULE-001: عرض المال N2 — الدلالة من البيت الواحد فيتبع النمط إعدادات التنسيق الحيّة (RULE-N179).
                if (c.Name == "Amount")
                    GridFormatHelper.ApplyColumn(dgvCustomerPayments, column.Name, GridFormatKind.Money);
            }
        }

        private void _SetupSupplierGrid()
        {
            dgvSupplierPayments.AutoGenerateColumns = false;   // شبكة صريحة الأعمدة
            dgvSupplierPayments.Columns.Clear();

            var cols = new[]
            {
                new { Name = "PaymentNo",     Header = "\u0631\u0642\u0645 \u0627\u0644\u0633\u0646\u062f",   Width = 100 },
                new { Name = "SupplierName",  Header = "\u0627\u0633\u0645 \u0627\u0644\u0645\u0648\u0631\u062f", Width = 200 },
                new { Name = "Amount",        Header = "\u0627\u0644\u0645\u0628\u0644\u063a",              Width = 120 },
                new { Name = "PaymentDate",   Header = "\u0627\u0644\u062a\u0627\u0631\u064a\u062e",        Width = 110 },
                new { Name = "StatusName",    Header = "\u0627\u0644\u062d\u0627\u0644\u0629",              Width = 90 },
                new { Name = "Notes",         Header = "\u0627\u0644\u0628\u064a\u0627\u0646",              Width = 150 },
            };

            foreach (var c in cols)
            {
                var column = new DataGridViewTextBoxColumn
                {
                    Name = c.Name,
                    HeaderText = c.Header,
                    DataPropertyName = c.Name,
                    Width = c.Width,
                    ReadOnly = true,
                };

                dgvSupplierPayments.Columns.Add(column);

                // RULE-001: عرض المال N2 — الدلالة من البيت الواحد فيتبع النمط إعدادات التنسيق الحيّة (RULE-N179).
                if (c.Name == "Amount")
                    GridFormatHelper.ApplyColumn(dgvSupplierPayments, column.Name, GridFormatKind.Money);
            }
        }

        // ── تحميل البيانات ─────────────────────────────────────────────────────

        private async void _RefreshCustomerPayments()
        {
            Cursor = dgvCustomerPayments.Cursor = Cursors.WaitCursor;
            try
            {
                _customerTable = new DataTable();
                _customerTable.Columns.Add("Id", typeof(int));        // داخلي: ربط سطر «تعديل» بالمعرّف (غير معروض — RULE-N22)
                _customerTable.Columns.Add("ReceiptNo", typeof(int));
                _customerTable.Columns.Add("CustomerName", typeof(string));
                _customerTable.Columns.Add("Amount", typeof(decimal));
                _customerTable.Columns.Add("ReceiptDate", typeof(string));
                _customerTable.Columns.Add("Notes", typeof(string));
                _customerTable.Columns.Add("Status", typeof(byte));   // داخلي للتصفية والملخص

                var result = await _serviceProvider.GetRequiredService<ICustomerReceiptDesktopService>().GetAllAsync();

                if (result.IsSuccess && result.Value != null)
                {
                    foreach (var p in result.Value)
                    {
                        _customerTable.Rows.Add(
                            p.Id,
                            p.ReceiptNo,
                            p.CustomerName ?? "",
                            p.Amount,
                            p.ReceiptDate.ToString("yyyy/MM/dd"),
                            p.Notes ?? "",
                            p.Status);
                    }
                }
                else if (!result.IsSuccess)
                {
                    clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل سندات القبض");
                }
            }
            catch (Exception ex)
            {
                // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
                Serilog.Log.Error(ex, "فشل تحميل سندات القبض في شاشة المدفوعات");
                clsDialogs.Error("حدث خطأ أثناء تحميل سندات القبض.");
            }
            finally
            {
                // الشاشة قد تُغلق أثناء التحميل — لا لمس لعناصر متخلَّصة (RULE-N26).
                if (!IsDisposed)
                {
                    _customerView = new DataView(_customerTable);
                    dgvCustomerPayments.DataSource = _customerView;
                    _ApplyFilter();
                    Cursor = dgvCustomerPayments.Cursor = Cursors.Default;
                }
            }
        }

        private async void _RefreshSupplierPayments()
        {
            Cursor = dgvSupplierPayments.Cursor = Cursors.WaitCursor;
            try
            {
                _supplierTable = new DataTable();
                _supplierTable.Columns.Add("PaymentNo", typeof(string));
                _supplierTable.Columns.Add("SupplierName", typeof(string));
                _supplierTable.Columns.Add("Amount", typeof(decimal));
                _supplierTable.Columns.Add("PaymentDate", typeof(string));
                _supplierTable.Columns.Add("StatusName", typeof(string));
                _supplierTable.Columns.Add("Notes", typeof(string));

                var result = await _serviceProvider.GetRequiredService<ISupplierPaymentDesktopService>().GetAllAsync();

                if (result.IsSuccess && result.Value != null)
                {
                    foreach (var p in result.Value)
                    {
                        _supplierTable.Rows.Add(
                            p.PaymentNo ?? "",
                            p.SupplierName ?? "",
                            p.Amount,
                            p.PaymentDate.ToString("yyyy/MM/dd"),
                            // R-1: حالة السند من العقد الجديد (StatusName) وإلا من البيت الواحد لنص الحالة.
                            p.StatusName ?? DocumentTextHelper.StatusText(p.Status),
                            p.Notes ?? "");
                    }
                }
                else if (!result.IsSuccess)
                {
                    clsDialogs.Error(result.Error ?? "حدث خطأ في تحميل سندات الصرف");
                }
            }
            catch (Exception ex)
            {
                // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
                Serilog.Log.Error(ex, "فشل تحميل سندات الصرف في شاشة المدفوعات");
                clsDialogs.Error("حدث خطأ أثناء تحميل سندات الصرف.");
            }
            finally
            {
                // الشاشة قد تُغلق أثناء التحميل — لا لمس لعناصر متخلَّصة (RULE-N26).
                if (!IsDisposed)
                {
                    _supplierView = new DataView(_supplierTable);
                    dgvSupplierPayments.DataSource = _supplierView;
                    _ApplyFilter();
                    Cursor = dgvSupplierPayments.Cursor = Cursors.Default;
                }
            }
        }

        /// <summary>
        /// «تحديث» كامل (RULE-N148): تصفية افتراضية ← إعادة بناء الأعمدة ← إعادة تحميل الشبكتين ←
        /// شريط الملخص وحالة زر «مسح التصفية» — وليس مسح التصفية فقط.
        /// </summary>
        private void _RefreshAll()
        {
            _ClearFilterInputs();       // التصفية تعود للافتراضي — بلا تطبيق هنا (التحميل سيطبّقها)
            _SetupCustomerGrid();
            _SetupSupplierGrid();
            _RefreshCustomerPayments();
            _RefreshSupplierPayments();
            _UpdateClearFiltersState();
        }

        /// <summary>RULE-N47/N148: F5 = «تحديث» كامل لإعادة تحميل الشاشة بلا مسح تصفية فقط.</summary>
        private void _RefreshActiveTab()
        {
            _RefreshAll();
        }

        /// <summary>
        /// RULE-N148: زر «تحديث» الظاهر — نفس مسار F5 وعنصر قائمة السياق: إعادة تحميل كاملة
        /// (تصفية افتراضية ← إعادة بناء الأعمدة ← تحميل الشبكتين) وليس مسح التصفية فقط.
        /// </summary>
        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                await Task.Yield();   // RULE-N26 — يرسم مؤشر الانتظار قبل إعادة التحميل
                _RefreshAll();
            }
            catch (Exception ex)
            {
                // RULE-N29 — التفاصيل تُسجَّل ولا تُعرض للمستخدم
                Serilog.Log.Error(ex, "فشل تحديث شاشة المقبوضات والمدفوعات");
                clsDialogs.Error("تعذر تحديث البيانات. يرجى المحاولة مرة أخرى.");
            }
            finally
            {
                if (!IsDisposed) Cursor = Cursors.Default;
            }
        }

        /// <summary>RULE-N147: الزر الأساسي = «سند جديد» للتبويب النشط (لا يقرأ مرة واحدة بل عند كل ضغطة).</summary>
        private Button _PrimaryActionButton()
            => tabPayments.SelectedTab == tpSupplierPayments ? btnAddSupplierPayment : btnAddCustomerPayment;

        /// <summary>RULE-N47: F2 — سند جديد حسب التبويب النشط (نفس أزرار الإضافة القائمة).</summary>
        private void _AddNewForActiveTab()
        {
            _PrimaryActionButton().PerformClick();
        }

        private void frmListPayments_Load(object sender, EventArgs e)
        {
            _RefreshAll();
            ApplyGreenTheme();   // RULE-N50 — الأخير في مسار التحميل
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tsbRefreshCustomer_Click(object sender, EventArgs e)
        {
            _RefreshCustomerPayments();
        }

        private void tsbRefreshSupplier_Click(object sender, EventArgs e)
        {
            _RefreshSupplierPayments();
        }

        private void btnAddCustomerPayment_Click(object sender, EventArgs e)
        {
            // شاشة Master تُفتح داخل النافذة لا كحوار نمطي (RULE-N132) — بلا سند محدد: وضع الإضافة فيها.
            var master = _serviceProvider.GetRequiredService<frmCRUDCustomerReceiptsMaster>();
            clsGlobal._OpenForm(master);
            _RefreshCustomerPayments();
        }

        private void btnAddSupplierPayment_Click(object sender, EventArgs e)
        {
            var dialog = _serviceProvider.GetRequiredService<frmSupplierPaymentDialog>();
            dialog.ShowDialog(this);   // RULE-N09: نمطي بمالك — لا يهرب خلف النافذة الرئيسية
            _RefreshSupplierPayments();
        }

        private void dgvCustomerPayments_DoubleClick(object? sender, EventArgs e)
            => tsmiCustomerEdit_Click(sender!, e);

        private void dgvSupplierPayments_DoubleClick(object? sender, EventArgs e)
            => tsmiSupplierEdit_Click(sender!, e);

        private void cmsCustomerPayments_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool hasRows = dgvCustomerPayments.Rows.Count > 0 && dgvCustomerPayments.CurrentRow != null;
            tsmiCustomerRefresh.Enabled = true;
            tsmiCustomerEdit.Enabled = hasRows;
            tsmiCustomerAdd.Enabled = true;
            cmsCustomerPayments.Enabled = hasRows;
        }

        private void cmsSupplierPayments_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool hasRows = dgvSupplierPayments.Rows.Count > 0 && dgvSupplierPayments.CurrentRow != null;
            tsmiSupplierRefresh.Enabled = true;
            tsmiSupplierEdit.Enabled = false;   // T-39: لا UpdateAsync في العقد ⇒ لا «تعديل» (RULE-N167)
            tsmiSupplierAdd.Enabled = true;
            cmsSupplierPayments.Enabled = hasRows;
        }

        private void tsmiCustomerRefresh_Click(object sender, EventArgs e)
        {
            _RefreshCustomerPayments();
        }

        /// <summary>«تعديل»: يفتح السند المحدد في وضع التعديل، ويمنع فتح سند مرحّل/ملغى (RULE-N167).</summary>
        private void tsmiCustomerEdit_Click(object sender, EventArgs e)
        {
            int id = _GetSelectedId(dgvCustomerPayments);
            if (id <= 0) return;

            if (_SelectedCustomerStatus() != 1)
            {
                clsDialogs.Warning("لا يمكن تعديل سند قبض مرحّل أو ملغى. السندات المرحّلة تُلغى ولا تُعدَّل.");
                return;
            }

            // «تعديل» = فتح السند المحدد في وضع التعديل (لا سند جديد فارغ) داخل النافذة لا كحوار نمطي (RULE-N132).
            var master = _serviceProvider.GetRequiredService<frmCRUDCustomerReceiptsMaster>();
            // تحديد السند نفسه على النسخة الحيّة التي يُعيدها الفتح (المفتوحة أو المعروضة للتوّ — RULE-N133)،
            // كما يفعل نقر المستخدم في الشبكة.
            (clsGlobal._OpenForm(master) as frmCRUDCustomerReceiptsMaster)?.SelectRecord(id);
            _RefreshCustomerPayments();
        }

        /// <summary>حالة السند المحدد في شبكة المقبوضات — من العمود الداخلي «Status» (بلا ربط بترتيب الأعمدة).</summary>
        private byte _SelectedCustomerStatus()
            => dgvCustomerPayments.CurrentRow?.DataBoundItem is DataRowView row ? _StatusOf(row) : (byte)0;

        private void tsmiCustomerAdd_Click(object sender, EventArgs e)
        {
            btnAddCustomerPayment_Click(sender, e);
        }

        private void tsmiSupplierRefresh_Click(object sender, EventArgs e)
        {
            _RefreshSupplierPayments();
        }

        private void tsmiSupplierEdit_Click(object sender, EventArgs e)
        {
            if (dgvSupplierPayments.CurrentRow == null) return;

            // T-39 (عقد مجمَّد): لا UpdateAsync في ISupplierPaymentDesktopService — وفتح حوار سند جديد
            // بدل السند المحدد كان يُنشئ سند صرف مكرراً ويوهم المستخدم بأنه يعدّل. الشاشة تبقى صادقة.
            clsDialogs.Info(SupplierEditUnavailableMessage, "تعديل السند");
        }

        private void tsmiSupplierAdd_Click(object sender, EventArgs e)
        {
            btnAddSupplierPayment_Click(sender, e);
        }

        private void gbFilter_Enter(object sender, EventArgs e)
        {

        }
    }
}
