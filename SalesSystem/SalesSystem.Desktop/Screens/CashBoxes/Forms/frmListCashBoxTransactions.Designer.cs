namespace SalesSystem.Desktop.Screens.CashBoxes.Forms;

partial class frmCashBoxTransactions
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        pnlHeader = new Panel();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblCashBox = new Label();
        cmbCashBox = new ComboBox();
        chkDefaultCashBox = new CheckBox();
        txtFilterValue = new TextBox();
        lblStatus = new Label();
        cbStatus = new ComboBox();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblTo = new Label();
        dtpTo = new DateTimePicker();
        btnRangeToday = new Button();
        btnRangeMonth = new Button();
        btnRange30 = new Button();
        chkOnlyCancelled = new CheckBox();
        chkShowInactive = new CheckBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        pnlSummary = new Panel();
        lblSummary = new Label();
        lblRecordsCount = new Label();
        pnlGrid = new Panel();
        dgvTransactions = new DataGridView();
        colDocId = new DataGridViewTextBoxColumn();
        colDocNo = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colAmount = new DataGridViewTextBoxColumn();
        colRunningBalance = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        colStatusName = new DataGridViewTextBoxColumn();
        colMovementDate = new DataGridViewTextBoxColumn();
        cmsTransactions = new ContextMenuStrip(components);
        tsmiOpenDocument = new ToolStripMenuItem();
        tsSep1 = new ToolStripSeparator();
        tsmiExport = new ToolStripMenuItem();
        tsmiRefresh = new ToolStripMenuItem();
        lblEmpty = new Label();
        pnlFooter = new Panel();
        lblHint = new Label();
        toolTip1 = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlHeader.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        cmsTransactions.SuspendLayout();
        pnlFooter.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
        pnlHeader.Controls.Add(lblMode);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1320, 50);
        pnlHeader.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Margin = new Padding(0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1320, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "حركات الصندوق";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 50);
        gbToolbar.Margin = new Padding(0);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(8, 4, 8, 4);
        gbToolbar.Size = new Size(1320, 76);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(8, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1304, 43);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(1103, 4);
        btnRefresh.Margin = new Padding(4);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(185, 35);
        btnRefresh.TabIndex = 0;
        btnRefresh.Text = "🔄 تحديث (F5)";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(220, 53, 69);
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(909, 4);
        btnClose.Margin = new Padding(4);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(186, 35);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق (Esc)";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 126);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1320, 144);
        pnlFilters.TabIndex = 2;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(lblCashBox);
        gbFilter.Controls.Add(cmbCashBox);
        gbFilter.Controls.Add(chkDefaultCashBox);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(lblStatus);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(lblFrom);
        gbFilter.Controls.Add(dtpFrom);
        gbFilter.Controls.Add(lblTo);
        gbFilter.Controls.Add(dtpTo);
        gbFilter.Controls.Add(btnRangeToday);
        gbFilter.Controls.Add(btnRangeMonth);
        gbFilter.Controls.Add(btnRange30);
        gbFilter.Controls.Add(chkOnlyCancelled);
        gbFilter.Controls.Add(chkShowInactive);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFilter.ForeColor = Color.FromArgb(33, 37, 41);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(10);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1168, 136);
        gbFilter.TabIndex = 1;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // lblCashBox
        // 
        lblCashBox.AutoSize = true;
        lblCashBox.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCashBox.ForeColor = Color.FromArgb(33, 37, 41);
        lblCashBox.Location = new Point(1055, 31);
        lblCashBox.Margin = new Padding(0);
        lblCashBox.Name = "lblCashBox";
        lblCashBox.Size = new Size(101, 24);
        lblCashBox.TabIndex = 0;
        lblCashBox.Text = "الصندوق:";
        lblCashBox.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cmbCashBox
        // 
        cmbCashBox.BackColor = Color.White;
        cmbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCashBox.FlatStyle = FlatStyle.Flat;
        cmbCashBox.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbCashBox.FormattingEnabled = true;
        cmbCashBox.Location = new Point(855, 27);
        cmbCashBox.Margin = new Padding(0);
        cmbCashBox.Name = "cmbCashBox";
        cmbCashBox.Size = new Size(185, 32);
        cmbCashBox.TabIndex = 1;
        cmbCashBox.SelectedIndexChanged += cmbCashBox_SelectedIndexChanged;
        // 
        // chkDefaultCashBox
        // 
        chkDefaultCashBox.AutoSize = true;
        chkDefaultCashBox.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultCashBox.Cursor = Cursors.Hand;
        chkDefaultCashBox.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultCashBox.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultCashBox.Location = new Point(906, 62);
        chkDefaultCashBox.Name = "chkDefaultCashBox";
        chkDefaultCashBox.Size = new Size(112, 26);
        chkDefaultCashBox.TabIndex = 17;
        chkDefaultCashBox.Text = "افتراضي";
        toolTip1.SetToolTip(chkDefaultCashBox, "استخدام الصندوق الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultCashBox.UseVisualStyleBackColor = false;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.Location = new Point(215, 27);
        txtFilterValue.Margin = new Padding(0);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "ابحث برقم المستند أو النوع أو البيان أو الحالة";
        txtFilterValue.Size = new Size(620, 32);
        txtFilterValue.TabIndex = 4;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStatus.ForeColor = Color.FromArgb(33, 37, 41);
        lblStatus.Location = new Point(996, 99);
        lblStatus.Margin = new Padding(0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(72, 24);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "الحالة:";
        lblStatus.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cbStatus
        // 
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.FlatStyle = FlatStyle.Flat;
        cbStatus.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbStatus.FormattingEnabled = true;
        cbStatus.Location = new Point(869, 95);
        cbStatus.Margin = new Padding(0);
        cbStatus.Name = "cbStatus";
        cbStatus.Size = new Size(120, 32);
        cbStatus.TabIndex = 6;
        cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
        // 
        // lblFrom
        // 
        lblFrom.AutoSize = true;
        lblFrom.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFrom.ForeColor = Color.FromArgb(33, 37, 41);
        lblFrom.Location = new Point(515, 66);
        lblFrom.Margin = new Padding(0);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(46, 24);
        lblFrom.TabIndex = 7;
        lblFrom.Text = "من:";
        lblFrom.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = Color.White;
        dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(352, 63);
        dtpFrom.Margin = new Padding(0);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(155, 32);
        dtpFrom.TabIndex = 8;
        dtpFrom.ValueChanged += dtpFrom_ValueChanged;
        // 
        // lblTo
        // 
        lblTo.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTo.ForeColor = Color.FromArgb(33, 37, 41);
        lblTo.Location = new Point(292, 66);
        lblTo.Margin = new Padding(0);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(52, 26);
        lblTo.TabIndex = 9;
        lblTo.Text = "إلى:";
        lblTo.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpTo
        // 
        dtpTo.BackColor = Color.White;
        dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(129, 63);
        dtpTo.Margin = new Padding(0);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(155, 32);
        dtpTo.TabIndex = 10;
        dtpTo.ValueChanged += dtpTo_ValueChanged;
        // 
        // btnRangeToday
        // 
        btnRangeToday.AutoSize = true;
        btnRangeToday.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeToday.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeToday.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeToday.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnRangeToday.FlatStyle = FlatStyle.Flat;
        btnRangeToday.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeToday.ForeColor = Color.FromArgb(14, 82, 52);
        btnRangeToday.Location = new Point(458, 97);
        btnRangeToday.Margin = new Padding(0);
        btnRangeToday.MaximumSize = new Size(0, 35);
        btnRangeToday.MinimumSize = new Size(0, 35);
        btnRangeToday.Name = "btnRangeToday";
        btnRangeToday.Padding = new Padding(12, 0, 12, 0);
        btnRangeToday.Size = new Size(121, 35);
        btnRangeToday.TabIndex = 11;
        btnRangeToday.Text = "📅 اليوم";
        btnRangeToday.UseVisualStyleBackColor = false;
        btnRangeToday.Click += btnRangeToday_Click;
        // 
        // btnRangeMonth
        // 
        btnRangeMonth.AutoSize = true;
        btnRangeMonth.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRangeMonth.BackColor = Color.FromArgb(248, 249, 250);
        btnRangeMonth.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRangeMonth.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnRangeMonth.FlatStyle = FlatStyle.Flat;
        btnRangeMonth.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRangeMonth.ForeColor = Color.FromArgb(14, 82, 52);
        btnRangeMonth.Location = new Point(286, 97);
        btnRangeMonth.Margin = new Padding(0);
        btnRangeMonth.MaximumSize = new Size(0, 35);
        btnRangeMonth.MinimumSize = new Size(0, 35);
        btnRangeMonth.Name = "btnRangeMonth";
        btnRangeMonth.Padding = new Padding(12, 0, 12, 0);
        btnRangeMonth.Size = new Size(172, 35);
        btnRangeMonth.TabIndex = 12;
        btnRangeMonth.Text = "🗓️ هذا الشهر";
        btnRangeMonth.UseVisualStyleBackColor = false;
        btnRangeMonth.Click += btnRangeMonth_Click;
        // 
        // btnRange30
        // 
        btnRange30.AutoSize = true;
        btnRange30.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRange30.BackColor = Color.FromArgb(248, 249, 250);
        btnRange30.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnRange30.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnRange30.FlatStyle = FlatStyle.Flat;
        btnRange30.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRange30.ForeColor = Color.FromArgb(14, 82, 52);
        btnRange30.Location = new Point(105, 97);
        btnRange30.Margin = new Padding(0);
        btnRange30.MaximumSize = new Size(0, 35);
        btnRange30.MinimumSize = new Size(0, 35);
        btnRange30.Name = "btnRange30";
        btnRange30.Padding = new Padding(12, 0, 12, 0);
        btnRange30.Size = new Size(181, 35);
        btnRange30.TabIndex = 13;
        btnRange30.Text = "📆 آخر 30 يوماً";
        btnRange30.UseVisualStyleBackColor = false;
        btnRange30.Click += btnRange30_Click;
        // 
        // chkOnlyCancelled
        // 
        chkOnlyCancelled.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        chkOnlyCancelled.ForeColor = Color.FromArgb(33, 37, 41);
        chkOnlyCancelled.Location = new Point(703, 72);
        chkOnlyCancelled.Margin = new Padding(0);
        chkOnlyCancelled.Name = "chkOnlyCancelled";
        chkOnlyCancelled.Size = new Size(150, 28);
        chkOnlyCancelled.TabIndex = 14;
        chkOnlyCancelled.Text = "الملغاة فقط";
        chkOnlyCancelled.UseVisualStyleBackColor = false;
        chkOnlyCancelled.CheckedChanged += chkOnlyCancelled_CheckedChanged;
        // 
        // chkShowInactive
        // 
        chkShowInactive.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        chkShowInactive.ForeColor = Color.FromArgb(33, 37, 41);
        chkShowInactive.Location = new Point(662, 103);
        chkShowInactive.Margin = new Padding(0);
        chkShowInactive.Name = "chkShowInactive";
        chkShowInactive.Size = new Size(191, 28);
        chkShowInactive.TabIndex = 15;
        chkShowInactive.Text = "عرض غير النشط";
        chkShowInactive.UseVisualStyleBackColor = false;
        chkShowInactive.CheckedChanged += chkShowInactive_CheckedChanged;
        // 
        // btnClearFilters
        // 
        btnClearFilters.AutoSize = true;
        btnClearFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClearFilters.BackColor = Color.FromArgb(108, 117, 125);
        btnClearFilters.Cursor = Cursors.Hand;
        btnClearFilters.Enabled = false;
        btnClearFilters.FlatAppearance.BorderSize = 0;
        btnClearFilters.FlatStyle = FlatStyle.Flat;
        btnClearFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClearFilters.ForeColor = Color.White;
        btnClearFilters.Location = new Point(8, 25);
        btnClearFilters.Margin = new Padding(0);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 16;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip1.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
        // 
        // btnToggleFilters
        // 
        btnToggleFilters.BackColor = Color.FromArgb(248, 249, 250);
        btnToggleFilters.Cursor = Cursors.Hand;
        btnToggleFilters.Dock = DockStyle.Left;
        btnToggleFilters.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnToggleFilters.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnToggleFilters.FlatStyle = FlatStyle.Flat;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = Color.FromArgb(33, 37, 41);
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Margin = new Padding(0);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 136);
        btnToggleFilters.TabIndex = 2;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Controls.Add(lblRecordsCount);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Location = new Point(0, 270);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1320, 40);
        pnlSummary.TabIndex = 3;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(90, 0);
        lblSummary.Margin = new Padding(0);
        lblSummary.Name = "lblSummary";
        lblSummary.Padding = new Padding(10, 0, 10, 0);
        lblSummary.Size = new Size(1230, 40);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "عدد الحركات: 0 — الوارد: 0.00 · الصادر: 0.00 · الرصيد: 0.00";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblRecordsCount
        // 
        lblRecordsCount.Dock = DockStyle.Left;
        lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsCount.ForeColor = Color.FromArgb(14, 82, 52);
        lblRecordsCount.Location = new Point(0, 0);
        lblRecordsCount.Margin = new Padding(0);
        lblRecordsCount.Name = "lblRecordsCount";
        lblRecordsCount.Size = new Size(90, 40);
        lblRecordsCount.TabIndex = 1;
        lblRecordsCount.Text = "0";
        lblRecordsCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
        pnlGrid.Controls.Add(dgvTransactions);
        pnlGrid.Controls.Add(lblEmpty);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 310);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(6);
        pnlGrid.Size = new Size(1320, 384);
        pnlGrid.TabIndex = 4;
        // 
        // dgvTransactions
        // 
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
        dgvTransactions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvTransactions.AutoGenerateColumns = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvTransactions.BorderStyle = BorderStyle.None;
        dgvTransactions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.SelectionForeColor = Color.White;
        dgvTransactions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvTransactions.ColumnHeadersHeight = 45;
        dgvTransactions.Columns.AddRange(new DataGridViewColumn[] { colDocId, colDocNo, colType, colAmount, colRunningBalance, colDescription, colStatusName, colMovementDate });
        dgvTransactions.ContextMenuStrip = cmsTransactions;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvTransactions.DefaultCellStyle = dataGridViewCellStyle6;
        dgvTransactions.Dock = DockStyle.Fill;
        dgvTransactions.EnableHeadersVisualStyles = false;
        dgvTransactions.GridColor = Color.FromArgb(205, 225, 205);
        dgvTransactions.Location = new Point(6, 6);
        dgvTransactions.Margin = new Padding(0);
        dgvTransactions.MultiSelect = false;
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.ReadOnly = true;
        dgvTransactions.RowHeadersVisible = false;
        dgvTransactions.RowHeadersWidth = 62;
        dgvTransactions.RowTemplate.Height = 32;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.Size = new Size(1308, 372);
        dgvTransactions.TabIndex = 0;
        dgvTransactions.KeyDown += dgvTransactions_KeyDown;
        // 
        // colDocId
        // 
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDocId.DefaultCellStyle = dataGridViewCellStyle7;
        colDocId.DataPropertyName = "DocId";
        colDocId.FillWeight = 6F;
        colDocId.HeaderText = "الرقم";
        colDocId.MinimumWidth = 55;
        colDocId.Name = "colDocId";
        colDocId.ReadOnly = true;
        // 
        // colDocNo
        // 
        colDocNo.DataPropertyName = "DocNo";
        colDocNo.FillWeight = 8F;
        colDocNo.HeaderText = "رقم المستند";
        colDocNo.MinimumWidth = 100;
        colDocNo.Name = "colDocNo";
        colDocNo.ReadOnly = true;
        // 
        // colType
        // 
        colType.DataPropertyName = "Type";
        colType.FillWeight = 10F;
        colType.HeaderText = "النوع";
        colType.MinimumWidth = 120;
        colType.Name = "colType";
        colType.ReadOnly = true;
        // 
        // colAmount
        // 
        colAmount.DataPropertyName = "Amount";
        colAmount.FillWeight = 9F;
        colAmount.HeaderText = "المبلغ";
        colAmount.MinimumWidth = 100;
        colAmount.Name = "colAmount";
        colAmount.ReadOnly = true;
        // 
        // colRunningBalance
        // 
        colRunningBalance.DataPropertyName = "RunningBalance";
        colRunningBalance.FillWeight = 9F;
        colRunningBalance.HeaderText = "الرصيد الجاري";
        colRunningBalance.MinimumWidth = 110;
        colRunningBalance.Name = "colRunningBalance";
        colRunningBalance.ReadOnly = true;
        // 
        // colDescription
        // 
        colDescription.DataPropertyName = "Description";
        colDescription.FillWeight = 20F;
        colDescription.HeaderText = "البيان";
        colDescription.MinimumWidth = 200;
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        // 
        // colStatusName
        // 
        colStatusName.DataPropertyName = "StatusName";
        colStatusName.FillWeight = 7F;
        colStatusName.HeaderText = "الحالة";
        colStatusName.MinimumWidth = 90;
        colStatusName.Name = "colStatusName";
        colStatusName.ReadOnly = true;
        // 
        // colMovementDate
        // 
        colMovementDate.DataPropertyName = "MovementDate";
        colMovementDate.FillWeight = 9F;
        colMovementDate.HeaderText = "التاريخ";
        colMovementDate.MinimumWidth = 110;
        colMovementDate.Name = "colMovementDate";
        colMovementDate.ReadOnly = true;
        // 
        // cmsTransactions
        // 
        cmsTransactions.BackColor = Color.White;
        cmsTransactions.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsTransactions.ImageScalingSize = new Size(24, 24);
        cmsTransactions.Items.AddRange(new ToolStripItem[] { tsmiOpenDocument, tsSep1, tsmiExport, tsmiRefresh });
        cmsTransactions.Name = "cmsTransactions";
        cmsTransactions.RightToLeft = RightToLeft.Yes;
        cmsTransactions.Size = new Size(271, 100);
        cmsTransactions.Opening += cmsTransactions_Opening;
        // 
        // tsmiOpenDocument
        // 
        tsmiOpenDocument.Name = "tsmiOpenDocument";
        tsmiOpenDocument.ShortcutKeyDisplayString = "Enter";
        tsmiOpenDocument.Size = new Size(270, 30);
        tsmiOpenDocument.Text = "👁️ فتح المستند";
        tsmiOpenDocument.Click += tsmiOpenDocument_Click;
        // 
        // tsSep1
        // 
        tsSep1.Name = "tsSep1";
        tsSep1.Size = new Size(267, 6);
        // 
        // tsmiExport
        // 
        tsmiExport.Name = "tsmiExport";
        tsmiExport.Size = new Size(270, 30);
        tsmiExport.Text = "📊 تصدير إلى Excel";
        tsmiExport.Click += tsmiExport_Click;
        // 
        // tsmiRefresh
        // 
        tsmiRefresh.Name = "tsmiRefresh";
        tsmiRefresh.ShortcutKeyDisplayString = "F5";
        tsmiRefresh.Size = new Size(270, 30);
        tsmiRefresh.Text = "🔄 تحديث";
        tsmiRefresh.Click += tsmiRefresh_Click;
        // 
        // lblEmpty
        // 
        lblEmpty.BackColor = Color.FromArgb(170, 220, 170);
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblEmpty.ForeColor = Color.FromArgb(33, 37, 41);
        lblEmpty.Location = new Point(6, 6);
        lblEmpty.Margin = new Padding(0);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(1308, 372);
        lblEmpty.TabIndex = 1;
        lblEmpty.Text = "لا توجد بيانات للعرض";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.Visible = false;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(170, 220, 170);
        pnlFooter.Controls.Add(lblHint);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 694);
        pnlFooter.Margin = new Padding(0);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(1320, 34);
        pnlFooter.TabIndex = 5;
        // 
        // lblHint
        // 
        lblHint.BackColor = Color.FromArgb(170, 220, 170);
        lblHint.Dock = DockStyle.Fill;
        lblHint.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblHint.ForeColor = Color.FromArgb(14, 82, 52);
        lblHint.Location = new Point(0, 0);
        lblHint.Margin = new Padding(0);
        lblHint.Name = "lblHint";
        lblHint.Padding = new Padding(10, 0, 10, 0);
        lblHint.Size = new Size(1320, 34);
        lblHint.TabIndex = 0;
        lblHint.Text = "F5 تحديث · F9 إخفاء/إظهار التصفية · Enter فتح المستند · Esc مسح التصفية/إغلاق";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // toolTip1
        // 
        toolTip1.AutomaticDelay = 300;
        toolTip1.BackColor = Color.White;
        toolTip1.ForeColor = Color.Black;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = Color.FromArgb(170, 220, 170);
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));
        tlpRoot.Controls.Add(pnlContent, 1, 0);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Margin = new Padding(0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1320, 728);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Controls.Add(pnlFooter);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlHeader);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1320, 728);
        pnlContent.TabIndex = 0;
        // 
        // frmCashBoxTransactions
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1320, 728);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        KeyPreview = true;
        MinimumSize = new Size(1100, 640);
        Name = "frmCashBoxTransactions";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "حركات الصندوق";
        Load += frmCashBoxTransactions_Load;
        pnlHeader.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        pnlSummary.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        cmsTransactions.ResumeLayout(false);
        pnlFooter.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlHeader;
    private Label lblMode;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Button btnRefresh;
    private Button btnClose;
    private Panel pnlFilters;
    private GroupBox gbFilter;
    private Label lblCashBox;
    private ComboBox cmbCashBox;
    private CheckBox chkDefaultCashBox;
    private TextBox txtFilterValue;
    private Label lblStatus;
    private ComboBox cbStatus;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblTo;
    private DateTimePicker dtpTo;
    private Button btnRangeToday;
    private Button btnRangeMonth;
    private Button btnRange30;
    private CheckBox chkOnlyCancelled;
    private CheckBox chkShowInactive;
    private Button btnClearFilters;
    private Button btnToggleFilters;
    private Panel pnlSummary;
    private Label lblSummary;
    private Label lblRecordsCount;
    private Panel pnlGrid;
    private DataGridView dgvTransactions;
    private DataGridViewTextBoxColumn colDocId;
    private DataGridViewTextBoxColumn colDocNo;
    private DataGridViewTextBoxColumn colType;
    private DataGridViewTextBoxColumn colAmount;
    private DataGridViewTextBoxColumn colRunningBalance;
    private DataGridViewTextBoxColumn colDescription;
    private DataGridViewTextBoxColumn colStatusName;
    private DataGridViewTextBoxColumn colMovementDate;
    private ContextMenuStrip cmsTransactions;
    private ToolStripMenuItem tsmiOpenDocument;
    private ToolStripMenuItem tsmiExport;
    private ToolStripMenuItem tsmiRefresh;
    private ToolStripSeparator tsSep1;
    private Label lblEmpty;
    private Panel pnlFooter;
    private Label lblHint;
    private ToolTip toolTip1;

    // حاوية توسيط المحتوى
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
