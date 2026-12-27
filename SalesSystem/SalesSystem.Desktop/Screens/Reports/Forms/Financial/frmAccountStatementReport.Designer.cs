namespace SalesSystem.Desktop.Screens.Reports.Forms;

partial class frmAccountStatementReport
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        components?.Dispose();
        base.Dispose(disposing);
    }

    // ── الهيكل المرجعي RULE-N79(أ) — مبنيّ في المصمّم لا وقت التشغيل ─────────────
    // أسماء الحاويات هنا مطابقة حرفياً لثوابت معيار واجهة التقارير
    // (pnlReportRoot / pnlHeader / pnlToolbar / pnlFilters / pnlGrid / pnlSummary /
    // gbToolbar / gbGrid / gbSummary / flpToolbar / flpFilterControls /
    // flpSummary)، فيعود BuildReportShell فوراً عند وجود pnlReportRoot
    // وتبقى بقية الأدوات تجد عناصرها بالاسم ⇒ المصمّم = وقت التشغيل (RULE-N134).
    private TableLayoutPanel pnlReportRoot;
    private Panel pnlHeader;
    private Label lblMode;
    private Panel pnlToolbar;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Panel pnlFilters;
    private GroupBox gbFilter;
    private FlowLayoutPanel flpFilterControls;
    private Panel pnlGrid;
    private GroupBox gbGrid;
    private Panel pnlSummary;
    private GroupBox gbSummary;
    private FlowLayoutPanel flpSummary;

    private DataGridView dgvReport;
    private Button btnRefresh;
    private Button btnExport;
    private Button btnClose;
    private Label lblRecordsCount;
    private Label lblSummary;
    private Panel loadingPanel;
    // RULE-N146 — شريط تنقل التقارير مُعلَن في المصمّم كما يظهر وقت التشغيل
    private Panel pnlReportNav;
    private FlowLayoutPanel flpReportNav;
    private Label lblNavCaption;
    private Button btnNavAllReports;
    private DateTimePicker dtpFrom;
    private DateTimePicker dtpTo;
    private Label lblSelectedParty;
    private TextBox txtPartyId;
    private Button btnPickParty;
    private ComboBox cmbPartyType;
    private Label label3;
    private Label label4;
    private Label label5;
    private Label label6;
    private Label ll;

    // RULE-N228 — حاوية توسيط أفقية (نمط frmOpeningStock المرجعي)
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlReportRoot = new TableLayoutPanel();
        pnlHeader = new Panel();
        lblMode = new Label();
        pnlToolbar = new Panel();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnRefresh = new Button();
        btnExport = new Button();
        btnClose = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        flpFilterControls = new FlowLayoutPanel();
        label5 = new Label();
        cmbPartyType = new ComboBox();
        label6 = new Label();
        lblSelectedParty = new Label();
        txtPartyId = new TextBox();
        btnPickParty = new Button();
        label3 = new Label();
        dtpFrom = new DateTimePicker();
        label4 = new Label();
        dtpTo = new DateTimePicker();
        pnlGrid = new Panel();
        gbGrid = new GroupBox();
        dgvReport = new DataGridView();
        pnlSummary = new Panel();
        gbSummary = new GroupBox();
        flpSummary = new FlowLayoutPanel();
        lblRecordsCount = new Label();
        lblSummary = new Label();
        loadingPanel = new Panel();
        ll = new Label();
        pnlReportNav = new Panel();
        flpReportNav = new FlowLayoutPanel();
        btnNavAllReports = new Button();
        lblNavCaption = new Label();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlReportRoot.SuspendLayout();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        flpFilterControls.SuspendLayout();
        pnlGrid.SuspendLayout();
        gbGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
        pnlSummary.SuspendLayout();
        gbSummary.SuspendLayout();
        flpSummary.SuspendLayout();
        loadingPanel.SuspendLayout();
        pnlReportNav.SuspendLayout();
        flpReportNav.SuspendLayout();
        SuspendLayout();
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
        tlpRoot.Size = new Size(1267, 738);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(pnlReportRoot);
        pnlContent.Controls.Add(loadingPanel);
        pnlContent.Controls.Add(pnlReportNav);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1267, 738);
        pnlContent.TabIndex = 0;
        // 
        // pnlReportRoot
        // 
        pnlReportRoot.BackColor = Color.FromArgb(170, 220, 170);
        pnlReportRoot.ColumnCount = 1;
        pnlReportRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlReportRoot.Controls.Add(pnlHeader, 0, 0);
        pnlReportRoot.Controls.Add(pnlToolbar, 0, 1);
        pnlReportRoot.Controls.Add(pnlFilters, 0, 2);
        pnlReportRoot.Controls.Add(pnlGrid, 0, 3);
        pnlReportRoot.Controls.Add(pnlSummary, 0, 4);
        pnlReportRoot.Dock = DockStyle.Fill;
        pnlReportRoot.Location = new Point(0, 0);
        pnlReportRoot.Margin = new Padding(0);
        pnlReportRoot.Name = "pnlReportRoot";
        pnlReportRoot.RowCount = 5;
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        pnlReportRoot.Size = new Size(1267, 680);
        pnlReportRoot.TabIndex = 0;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
        pnlHeader.Controls.Add(lblMode);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1267, 46);
        pnlHeader.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1267, 46);
        lblMode.TabIndex = 30;
        lblMode.Text = "كشف حساب الطرف";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = Color.FromArgb(170, 220, 170);
        pnlToolbar.Controls.Add(gbToolbar);
        pnlToolbar.Dock = DockStyle.Fill;
        pnlToolbar.Location = new Point(0, 46);
        pnlToolbar.Margin = new Padding(0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1267, 82);
        pnlToolbar.TabIndex = 1;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Fill;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 0);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(8, 2, 8, 4);
        gbToolbar.Size = new Size(1267, 82);
        gbToolbar.TabIndex = 0;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر التقرير";
        // 
        // flpToolbar
        // 
        flpToolbar.AutoScroll = true;
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnExport);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(8, 27);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(8, 8, 8, 4);
        flpToolbar.Size = new Size(1251, 51);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(14, 165, 103);
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(14, 165, 103);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(1093, 12);
        btnRefresh.Margin = new Padding(4);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "🔄 تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnExport
        // 
        btnExport.AutoSize = true;
        btnExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnExport.BackColor = Color.FromArgb(23, 162, 184);
        btnExport.FlatAppearance.BorderColor = Color.FromArgb(14, 165, 103);
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnExport.ForeColor = Color.White;
        btnExport.Location = new Point(894, 12);
        btnExport.Margin = new Padding(4);
        btnExport.MaximumSize = new Size(0, 35);
        btnExport.MinimumSize = new Size(0, 35);
        btnExport.Name = "btnExport";
        btnExport.Padding = new Padding(12, 0, 12, 0);
        btnExport.Size = new Size(191, 35);
        btnExport.TabIndex = 2;
        btnExport.Text = "📤 تصدير Excel";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += btnExport_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderColor = Color.FromArgb(14, 165, 103);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(755, 12);
        btnClose.Margin = new Padding(4);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(131, 35);
        btnClose.TabIndex = 0;
        btnClose.Text = "✖ إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Dock = DockStyle.Fill;
        pnlFilters.Location = new Point(0, 128);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Size = new Size(1267, 120);
        pnlFilters.TabIndex = 2;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(flpFilterControls);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFilter.ForeColor = Color.FromArgb(14, 82, 52);
        gbFilter.Location = new Point(0, 0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.Size = new Size(1267, 120);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // flpFilterControls
        // 
        flpFilterControls.BackColor = Color.FromArgb(170, 220, 170);
        flpFilterControls.Controls.Add(label5);
        flpFilterControls.Controls.Add(cmbPartyType);
        flpFilterControls.Controls.Add(label6);
        flpFilterControls.Controls.Add(lblSelectedParty);
        flpFilterControls.Controls.Add(txtPartyId);
        flpFilterControls.Controls.Add(btnPickParty);
        flpFilterControls.Controls.Add(label3);
        flpFilterControls.Controls.Add(dtpFrom);
        flpFilterControls.Controls.Add(label4);
        flpFilterControls.Controls.Add(dtpTo);
        flpFilterControls.Dock = DockStyle.Fill;
        flpFilterControls.Location = new Point(8, 33);
        flpFilterControls.Name = "flpFilterControls";
        flpFilterControls.Padding = new Padding(0, 4, 0, 0);
        flpFilterControls.Size = new Size(1251, 79);
        flpFilterControls.TabIndex = 0;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.ForeColor = Color.FromArgb(33, 37, 41);
        label5.Location = new Point(1185, 4);
        label5.Name = "label5";
        label5.Size = new Size(63, 24);
        label5.TabIndex = 3;
        label5.Text = "النوع:";
        label5.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cmbPartyType
        // 
        cmbPartyType.BackColor = Color.White;
        cmbPartyType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPartyType.FlatStyle = FlatStyle.Flat;
        cmbPartyType.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbPartyType.Items.AddRange(new object[] { "عميل", "مورد" });
        cmbPartyType.Location = new Point(1058, 7);
        cmbPartyType.Name = "cmbPartyType";
        cmbPartyType.Size = new Size(121, 32);
        cmbPartyType.TabIndex = 4;
        cmbPartyType.SelectedIndexChanged += cmbPartyType_SelectedIndexChanged;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label6.ForeColor = Color.FromArgb(33, 37, 41);
        label6.Location = new Point(975, 4);
        label6.Name = "label6";
        label6.Size = new Size(77, 24);
        label6.TabIndex = 5;
        label6.Text = "الطرف:";
        label6.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSelectedParty
        // 
        lblSelectedParty.AutoEllipsis = true;
        lblSelectedParty.BackColor = Color.White;
        lblSelectedParty.BorderStyle = BorderStyle.FixedSingle;
        lblSelectedParty.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblSelectedParty.ForeColor = Color.FromArgb(33, 37, 41);
        lblSelectedParty.Location = new Point(729, 4);
        lblSelectedParty.Name = "lblSelectedParty";
        lblSelectedParty.Size = new Size(240, 32);
        lblSelectedParty.TabIndex = 6;
        lblSelectedParty.Text = "— اختر طرفاً —";
        lblSelectedParty.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // txtPartyId
        // 
        txtPartyId.BackColor = System.Drawing.SystemColors.Control;
        txtPartyId.BorderStyle = BorderStyle.FixedSingle;
        txtPartyId.Enabled = false;
        txtPartyId.Font = new Font("Tahoma", 10F);
        txtPartyId.ForeColor = Color.FromArgb(33, 37, 41);
        txtPartyId.Location = new Point(665, 4);
        txtPartyId.Margin = new Padding(6, 0, 3, 0);
        txtPartyId.Name = "txtPartyId";
        txtPartyId.ReadOnly = true;
        txtPartyId.Size = new Size(58, 32);
        txtPartyId.TabIndex = 12;
        txtPartyId.TabStop = false;
        txtPartyId.TextAlign = HorizontalAlignment.Center;
        // 
        // btnPickParty
        // 
        btnPickParty.AutoSize = true;
        btnPickParty.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickParty.BackColor = Color.FromArgb(23, 162, 184);
        btnPickParty.Cursor = Cursors.Hand;
        btnPickParty.FlatAppearance.BorderSize = 0;
        btnPickParty.FlatStyle = FlatStyle.Flat;
        btnPickParty.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickParty.ForeColor = Color.White;
        btnPickParty.Location = new Point(480, 7);
        btnPickParty.MaximumSize = new Size(0, 35);
        btnPickParty.MinimumSize = new Size(0, 35);
        btnPickParty.Name = "btnPickParty";
        btnPickParty.Padding = new Padding(12, 0, 12, 0);
        btnPickParty.Size = new Size(179, 35);
        btnPickParty.TabIndex = 11;
        btnPickParty.Text = "✅ اختيار طرف";
        btnPickParty.UseVisualStyleBackColor = false;
        btnPickParty.Click += btnPickParty_Click;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.ForeColor = Color.FromArgb(33, 37, 41);
        label3.Location = new Point(428, 4);
        label3.Name = "label3";
        label3.Size = new Size(46, 24);
        label3.TabIndex = 7;
        label3.Text = "من:";
        label3.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = Color.White;
        dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(247, 7);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(175, 32);
        dtpFrom.TabIndex = 8;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.ForeColor = Color.FromArgb(33, 37, 41);
        label4.Location = new Point(189, 4);
        label4.Name = "label4";
        label4.Size = new Size(52, 24);
        label4.TabIndex = 9;
        label4.Text = "إلى:";
        label4.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpTo
        // 
        dtpTo.BackColor = Color.White;
        dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(8, 7);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(175, 32);
        dtpTo.TabIndex = 10;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
        pnlGrid.Controls.Add(gbGrid);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 248);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(8);
        pnlGrid.Size = new Size(1267, 364);
        pnlGrid.TabIndex = 3;
        // 
        // gbGrid
        // 
        gbGrid.BackColor = Color.FromArgb(170, 220, 170);
        gbGrid.Controls.Add(dgvReport);
        gbGrid.Dock = DockStyle.Fill;
        gbGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbGrid.ForeColor = Color.FromArgb(33, 37, 41);
        gbGrid.Location = new Point(8, 8);
        gbGrid.Name = "gbGrid";
        gbGrid.Padding = new Padding(8, 2, 8, 4);
        gbGrid.Size = new Size(1251, 348);
        gbGrid.TabIndex = 0;
        gbGrid.TabStop = false;
        gbGrid.Text = "بيانات التقرير";
        // 
        // dgvReport
        // 
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.AllowUserToOrderColumns = true;
        dgvReport.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvReport.BorderStyle = BorderStyle.None;
        dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvReport.ColumnHeadersHeight = 45;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvReport.DefaultCellStyle = dataGridViewCellStyle3;
        dgvReport.Dock = DockStyle.Fill;
        dgvReport.EnableHeadersVisualStyles = false;
        dgvReport.GridColor = Color.FromArgb(205, 225, 205);
        dgvReport.Location = new Point(8, 27);
        dgvReport.MultiSelect = false;
        dgvReport.Name = "dgvReport";
        dgvReport.ReadOnly = true;
        dgvReport.RowHeadersVisible = false;
        dgvReport.RowHeadersWidth = 62;
        dgvReport.RowTemplate.Height = 32;
        dgvReport.Size = new Size(1235, 317);
        dgvReport.TabIndex = 11;
        dgvReport.TabStop = false;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(gbSummary);
        pnlSummary.Dock = DockStyle.Fill;
        pnlSummary.Location = new Point(0, 612);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1267, 68);
        pnlSummary.TabIndex = 4;
        // 
        // gbSummary
        // 
        gbSummary.BackColor = Color.FromArgb(170, 220, 170);
        gbSummary.Controls.Add(flpSummary);
        gbSummary.Dock = DockStyle.Fill;
        gbSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbSummary.ForeColor = Color.FromArgb(33, 37, 41);
        gbSummary.Location = new Point(0, 0);
        gbSummary.Name = "gbSummary";
        gbSummary.Padding = new Padding(8, 2, 8, 4);
        gbSummary.Size = new Size(1267, 68);
        gbSummary.TabIndex = 0;
        gbSummary.TabStop = false;
        gbSummary.Text = "الإجماليات";
        // 
        // flpSummary
        // 
        flpSummary.BackColor = Color.FromArgb(170, 220, 170);
        flpSummary.Controls.Add(lblRecordsCount);
        flpSummary.Controls.Add(lblSummary);
        flpSummary.Dock = DockStyle.Fill;
        flpSummary.Location = new Point(8, 27);
        flpSummary.Name = "flpSummary";
        flpSummary.Padding = new Padding(8, 4, 8, 4);
        flpSummary.Size = new Size(1251, 37);
        flpSummary.TabIndex = 0;
        flpSummary.WrapContents = false;
        // 
        // lblRecordsCount
        // 
        lblRecordsCount.AutoSize = true;
        lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsCount.ForeColor = Color.FromArgb(14, 82, 52);
        lblRecordsCount.Location = new Point(1202, 10);
        lblRecordsCount.Margin = new Padding(10, 6, 0, 0);
        lblRecordsCount.Name = "lblRecordsCount";
        lblRecordsCount.Size = new Size(23, 24);
        lblRecordsCount.TabIndex = 14;
        lblRecordsCount.Text = "0";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(1134, 10);
        lblSummary.Margin = new Padding(10, 6, 0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(58, 24);
        lblSummary.TabIndex = 12;
        lblSummary.Text = "جاهز";
        // 
        // loadingPanel
        // 
        loadingPanel.BackColor = Color.FromArgb(100, 255, 255, 255);
        loadingPanel.Controls.Add(ll);
        loadingPanel.Dock = DockStyle.Fill;
        loadingPanel.Location = new Point(0, 0);
        loadingPanel.Name = "loadingPanel";
        loadingPanel.Size = new Size(1267, 680);
        loadingPanel.TabIndex = 31;
        loadingPanel.Visible = false;
        // 
        // ll
        // 
        ll.AutoSize = true;
        ll.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        ll.ForeColor = Color.FromArgb(33, 37, 41);
        ll.Location = new Point(507, 320);
        ll.Name = "ll";
        ll.Size = new Size(168, 29);
        ll.TabIndex = 0;
        ll.Text = "جارٍ التحميل...";
        // 
        // pnlReportNav
        // 
        pnlReportNav.BackColor = Color.FromArgb(170, 220, 170);
        pnlReportNav.Controls.Add(flpReportNav);
        pnlReportNav.Controls.Add(lblNavCaption);
        pnlReportNav.Dock = DockStyle.Bottom;
        pnlReportNav.Location = new Point(0, 680);
        pnlReportNav.Name = "pnlReportNav";
        pnlReportNav.RightToLeft = RightToLeft.Yes;
        pnlReportNav.Size = new Size(1267, 58);
        pnlReportNav.TabIndex = 32;
        // 
        // flpReportNav
        // 
        flpReportNav.AutoScroll = true;
        flpReportNav.BackColor = Color.FromArgb(170, 220, 170);
        flpReportNav.Controls.Add(btnNavAllReports);
        flpReportNav.Dock = DockStyle.Fill;
        flpReportNav.Location = new Point(0, 0);
        flpReportNav.Margin = new Padding(0);
        flpReportNav.Name = "flpReportNav";
        flpReportNav.Size = new Size(1117, 58);
        flpReportNav.TabIndex = 0;
        flpReportNav.WrapContents = false;
        // 
        // btnNavAllReports
        // 
        btnNavAllReports.AutoSize = true;
        btnNavAllReports.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNavAllReports.BackColor = Color.FromArgb(248, 249, 250);
        btnNavAllReports.FlatStyle = FlatStyle.Flat;
        btnNavAllReports.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNavAllReports.ForeColor = Color.FromArgb(30, 41, 59);
        btnNavAllReports.Location = new Point(948, 4);
        btnNavAllReports.Margin = new Padding(4);
        btnNavAllReports.MaximumSize = new Size(0, 35);
        btnNavAllReports.MinimumSize = new Size(0, 35);
        btnNavAllReports.Name = "btnNavAllReports";
        btnNavAllReports.Padding = new Padding(12, 0, 12, 0);
        btnNavAllReports.RightToLeft = RightToLeft.Yes;
        btnNavAllReports.Size = new Size(165, 35);
        btnNavAllReports.TabIndex = 0;
        btnNavAllReports.Text = "كل التقارير ▾";
        btnNavAllReports.UseVisualStyleBackColor = false;
        // 
        // lblNavCaption
        // 
        lblNavCaption.BackColor = Color.FromArgb(170, 220, 170);
        lblNavCaption.Dock = DockStyle.Right;
        lblNavCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblNavCaption.ForeColor = Color.FromArgb(14, 82, 52);
        lblNavCaption.Location = new Point(1117, 0);
        lblNavCaption.Name = "lblNavCaption";
        lblNavCaption.Size = new Size(150, 58);
        lblNavCaption.TabIndex = 1;
        lblNavCaption.Text = "تقارير هذه المجموعة:";
        lblNavCaption.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // frmAccountStatementReport
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1267, 738);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmAccountStatementReport";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "كشف حساب الطرف";
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlReportRoot.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlToolbar.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        flpFilterControls.ResumeLayout(false);
        flpFilterControls.PerformLayout();
        pnlGrid.ResumeLayout(false);
        gbGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
        pnlSummary.ResumeLayout(false);
        gbSummary.ResumeLayout(false);
        flpSummary.ResumeLayout(false);
        flpSummary.PerformLayout();
        loadingPanel.ResumeLayout(false);
        loadingPanel.PerformLayout();
        pnlReportNav.ResumeLayout(false);
        flpReportNav.ResumeLayout(false);
        flpReportNav.PerformLayout();
        ResumeLayout(false);
    }

    // RULE-N134 — أنماط خلايا الشبكة الحرفية (تعيش في المصمّم ليعرضها VS بنفس ألوان التشغيل).
}
