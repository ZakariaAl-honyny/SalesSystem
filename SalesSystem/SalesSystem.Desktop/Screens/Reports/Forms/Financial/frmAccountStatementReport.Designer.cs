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
    // pnlFooter / gbToolbar / gbGrid / gbSummary / flpToolbar / flpFilterControls /
    // flpSummary / flpFooter)، فيعود BuildReportShell فوراً عند وجود pnlReportRoot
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
    private Panel pnlFooter;
    private FlowLayoutPanel flpFooter;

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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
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
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        flpFilterControls = new FlowLayoutPanel();
        label5 = new Label();
        cmbPartyType = new ComboBox();
        label6 = new Label();
        lblSelectedParty = new Label();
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
        pnlFooter = new Panel();
        flpFooter = new FlowLayoutPanel();
        btnClose = new Button();
        loadingPanel = new Panel();
        pnlReportNav = new Panel();
        flpReportNav = new FlowLayoutPanel();
        lblNavCaption = new Label();
        btnNavAllReports = new Button();
        ll = new Label();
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
        pnlFooter.SuspendLayout();
        flpFooter.SuspendLayout();
        loadingPanel.SuspendLayout();
        pnlReportNav.SuspendLayout();
        flpReportNav.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // pnlReportRoot
        // 
        pnlReportRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlReportRoot.ColumnCount = 1;
        pnlReportRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlReportRoot.Controls.Add(pnlHeader, 0, 0);
        pnlReportRoot.Controls.Add(pnlToolbar, 0, 1);
        pnlReportRoot.Controls.Add(pnlFilters, 0, 2);
        pnlReportRoot.Controls.Add(pnlGrid, 0, 3);
        pnlReportRoot.Controls.Add(pnlSummary, 0, 4);
        pnlReportRoot.Controls.Add(pnlFooter, 0, 5);
        pnlReportRoot.Dock = DockStyle.Fill;
        pnlReportRoot.Location = new Point(0, 0);
        pnlReportRoot.Margin = new Padding(0);
        pnlReportRoot.Name = "pnlReportRoot";
        pnlReportRoot.RowCount = 6;
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        pnlReportRoot.Size = new Size(1200, 680);
        pnlReportRoot.TabIndex = 0;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlHeader.Controls.Add(lblMode);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1200, 46);
        pnlHeader.TabIndex = 0;
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Fill;
        lblMode.Font = new Font("Tahoma", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1200, 46);
        lblMode.TabIndex = 30;
        lblMode.Text = "كشف حساب الطرف";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlToolbar
        // 
        pnlToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlToolbar.Controls.Add(gbToolbar);
        pnlToolbar.Dock = DockStyle.Fill;
        pnlToolbar.Location = new Point(0, 46);
        pnlToolbar.Margin = new Padding(0);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1200, 82);
        pnlToolbar.TabIndex = 1;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Fill;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 0);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(8, 2, 8, 4);
        gbToolbar.Size = new Size(1200, 82);
        gbToolbar.TabIndex = 0;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر التقرير";
        // 
        // flpToolbar
        // 
        flpToolbar.AutoScroll = true;
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnExport);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(8, 27);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(8, 8, 8, 4);
        flpToolbar.Size = new Size(1184, 51);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnRefresh.ForeColor = System.Drawing.Color.White;
        btnRefresh.Location = new Point(1031, 12);
        btnRefresh.Margin = new Padding(4);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(133, 36);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "🔄 تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnExport
        // 
        btnExport.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnExport.ForeColor = System.Drawing.Color.White;
        btnExport.Location = new Point(890, 12);
        btnExport.Margin = new Padding(4);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(133, 36);
        btnExport.TabIndex = 2;
        btnExport.Text = "📤 تصدير Excel";
        btnExport.UseVisualStyleBackColor = false;
        btnExport.Click += btnExport_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Dock = DockStyle.Fill;
        pnlFilters.Location = new Point(0, 128);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Size = new Size(1200, 120);
        pnlFilters.TabIndex = 2;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbFilter.Controls.Add(flpFilterControls);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFilter.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        gbFilter.Location = new Point(0, 0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.Size = new Size(1200, 120);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // flpFilterControls
        // 
        flpFilterControls.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpFilterControls.Controls.Add(label5);
        flpFilterControls.Controls.Add(cmbPartyType);
        flpFilterControls.Controls.Add(label6);
        flpFilterControls.Controls.Add(lblSelectedParty);
        flpFilterControls.Controls.Add(btnPickParty);
        flpFilterControls.Controls.Add(label3);
        flpFilterControls.Controls.Add(dtpFrom);
        flpFilterControls.Controls.Add(label4);
        flpFilterControls.Controls.Add(dtpTo);
        flpFilterControls.Dock = DockStyle.Fill;
        flpFilterControls.Location = new Point(8, 33);
        flpFilterControls.Name = "flpFilterControls";
        flpFilterControls.Padding = new Padding(0, 4, 0, 0);
        flpFilterControls.Size = new Size(1184, 79);
        flpFilterControls.TabIndex = 0;
        // 
        // label5
        // 
        label5.AutoSize = true;
        label5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label5.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        label5.Location = new Point(1118, 4);
        label5.Name = "label5";
        label5.Size = new Size(63, 24);
        label5.TabIndex = 3;
        label5.Text = "النوع:";
        label5.TextAlign = ContentAlignment.MiddleRight;
        // 
        // cmbPartyType
        // 
        cmbPartyType.BackColor = System.Drawing.Color.White;
        cmbPartyType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPartyType.FlatStyle = FlatStyle.Flat;
        cmbPartyType.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbPartyType.Items.AddRange(new object[] { "عميل", "مورد" });
        cmbPartyType.Location = new Point(1022, 7);
        cmbPartyType.Name = "cmbPartyType";
        cmbPartyType.Size = new Size(90, 32);
        cmbPartyType.TabIndex = 4;
        cmbPartyType.SelectedIndexChanged += cmbPartyType_SelectedIndexChanged;
        // 
        // label6
        // 
        label6.AutoSize = true;
        label6.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label6.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        label6.Location = new Point(898, 4);
        label6.Name = "label6";
        label6.Size = new Size(55, 24);
        label6.TabIndex = 5;
        label6.Text = "الطرف:";
        label6.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSelectedParty
        // 
        lblSelectedParty.AutoEllipsis = true;
        lblSelectedParty.BackColor = System.Drawing.Color.White;
        lblSelectedParty.BorderStyle = BorderStyle.FixedSingle;
        lblSelectedParty.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblSelectedParty.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblSelectedParty.Location = new Point(700, 5);
        lblSelectedParty.Name = "lblSelectedParty";
        lblSelectedParty.Size = new Size(160, 32);
        lblSelectedParty.TabIndex = 6;
        lblSelectedParty.TabStop = false;
        lblSelectedParty.Text = "— اختر طرفاً —";
        lblSelectedParty.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnPickParty
        // 
        btnPickParty.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickParty.Cursor = Cursors.Hand;
        btnPickParty.FlatAppearance.BorderSize = 0;
        btnPickParty.FlatStyle = FlatStyle.Flat;
        btnPickParty.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnPickParty.ForeColor = System.Drawing.Color.White;
        btnPickParty.Location = new Point(650, 5);
        btnPickParty.Name = "btnPickParty";
        btnPickParty.Size = new Size(120, 32);
        btnPickParty.TabIndex = 11;
        btnPickParty.Text = "✅ اختيار طرف";
        btnPickParty.UseVisualStyleBackColor = false;
        btnPickParty.Click += btnPickParty_Click;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        label3.Location = new Point(760, 4);
        label3.Name = "label3";
        label3.Size = new Size(46, 24);
        label3.TabIndex = 7;
        label3.Text = "من:";
        label3.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpFrom
        // 
        dtpFrom.BackColor = System.Drawing.Color.White;
        dtpFrom.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(579, 7);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(175, 32);
        dtpFrom.TabIndex = 8;
        // 
        // label4
        // 
        label4.AutoSize = true;
        label4.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label4.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        label4.Location = new Point(521, 4);
        label4.Name = "label4";
        label4.Size = new Size(52, 24);
        label4.TabIndex = 9;
        label4.Text = "إلى:";
        label4.TextAlign = ContentAlignment.MiddleRight;
        // 
        // dtpTo
        // 
        dtpTo.BackColor = System.Drawing.Color.White;
        dtpTo.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dtpTo.Format = DateTimePickerFormat.Short;
        dtpTo.Location = new Point(340, 7);
        dtpTo.Name = "dtpTo";
        dtpTo.Size = new Size(175, 32);
        dtpTo.TabIndex = 10;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlGrid.Controls.Add(gbGrid);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 248);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(8);
        pnlGrid.Size = new Size(1200, 308);
        pnlGrid.TabIndex = 3;
        // 
        // gbGrid
        // 
        gbGrid.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbGrid.Controls.Add(dgvReport);
        gbGrid.Dock = DockStyle.Fill;
        gbGrid.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbGrid.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbGrid.Location = new Point(8, 8);
        gbGrid.Name = "gbGrid";
        gbGrid.Padding = new Padding(8, 2, 8, 4);
        gbGrid.Size = new Size(1184, 292);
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
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvReport.BorderStyle = BorderStyle.None;
        dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.White;
        dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvReport.ColumnHeadersHeight = 45;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvReport.DefaultCellStyle = dataGridViewCellStyle6;
        dgvReport.Dock = DockStyle.Fill;
        dgvReport.EnableHeadersVisualStyles = false;
        dgvReport.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvReport.Location = new Point(8, 27);
        dgvReport.MultiSelect = false;
        dgvReport.Name = "dgvReport";
        dgvReport.ReadOnly = true;
        dgvReport.RowHeadersVisible = false;
        dgvReport.RowHeadersWidth = 62;
        dgvReport.RowTemplate.Height = 32;
        dgvReport.Size = new Size(1168, 261);
        dgvReport.TabIndex = 11;
        dgvReport.TabStop = false;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlSummary.Controls.Add(gbSummary);
        pnlSummary.Dock = DockStyle.Fill;
        pnlSummary.Location = new Point(0, 556);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1200, 68);
        pnlSummary.TabIndex = 4;
        // 
        // gbSummary
        // 
        gbSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbSummary.Controls.Add(flpSummary);
        gbSummary.Dock = DockStyle.Fill;
        gbSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbSummary.Location = new Point(0, 0);
        gbSummary.Name = "gbSummary";
        gbSummary.Padding = new Padding(8, 2, 8, 4);
        gbSummary.Size = new Size(1200, 68);
        gbSummary.TabIndex = 0;
        gbSummary.TabStop = false;
        gbSummary.Text = "الإجماليات";
        // 
        // flpSummary
        // 
        flpSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpSummary.Controls.Add(lblRecordsCount);
        flpSummary.Controls.Add(lblSummary);
        flpSummary.Dock = DockStyle.Fill;
        flpSummary.FlowDirection = FlowDirection.LeftToRight;
        flpSummary.Location = new Point(8, 27);
        flpSummary.Name = "flpSummary";
        flpSummary.Padding = new Padding(8, 4, 8, 4);
        flpSummary.Size = new Size(1184, 37);
        flpSummary.TabIndex = 0;
        flpSummary.WrapContents = false;
        // 
        // lblRecordsCount
        // 
        lblRecordsCount.AutoSize = true;
        lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblRecordsCount.Location = new Point(8, 10);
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
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(41, 10);
        lblSummary.Margin = new Padding(10, 6, 0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(58, 24);
        lblSummary.TabIndex = 12;
        lblSummary.Text = "جاهز";
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFooter.Controls.Add(flpFooter);
        pnlFooter.Dock = DockStyle.Fill;
        pnlFooter.Location = new Point(0, 624);
        pnlFooter.Margin = new Padding(0);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new Size(1200, 56);
        pnlFooter.TabIndex = 5;
        // 
        // flpFooter
        // 
        flpFooter.AutoScroll = true;
        flpFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpFooter.Controls.Add(btnClose);
        flpFooter.Dock = DockStyle.Fill;
        flpFooter.Location = new Point(0, 0);
        flpFooter.Name = "flpFooter";
        flpFooter.Padding = new Padding(8, 6, 8, 6);
        flpFooter.Size = new Size(1200, 56);
        flpFooter.TabIndex = 0;
        flpFooter.WrapContents = false;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(1040, 10);
        btnClose.Margin = new Padding(4);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(140, 36);
        btnClose.TabIndex = 0;
        btnClose.Text = "✖ إغلاق";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // loadingPanel
        // 
        loadingPanel.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(100), Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(255));
        loadingPanel.Controls.Add(ll);
        loadingPanel.Dock = DockStyle.Fill;
        loadingPanel.Location = new Point(0, 0);
        loadingPanel.Name = "loadingPanel";
        loadingPanel.Size = new Size(1200, 680);
        loadingPanel.TabIndex = 31;
        loadingPanel.Visible = false;
        // 
        // ll
        // 
        ll.AutoSize = true;
        ll.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        ll.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        ll.Location = new Point(507, 320);
        ll.Name = "ll";
        ll.Size = new Size(168, 29);
        ll.TabIndex = 0;
        ll.Text = "جارٍ التحميل...";
        // 
        // pnlReportNav
        // 
        pnlReportNav.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlReportNav.Controls.Add(flpReportNav);
        pnlReportNav.Controls.Add(lblNavCaption);
        pnlReportNav.Dock = DockStyle.Bottom;
        pnlReportNav.Height = 58;
        pnlReportNav.Location = new Point(0, 622);
        pnlReportNav.Name = "pnlReportNav";
        pnlReportNav.RightToLeft = RightToLeft.Yes;
        pnlReportNav.Size = new Size(1200, 58);
        pnlReportNav.TabIndex = 32;
        // 
        // flpReportNav
        // 
        flpReportNav.AutoScroll = true;
        flpReportNav.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpReportNav.Controls.Add(btnNavAllReports);
        flpReportNav.Dock = DockStyle.Fill;
        flpReportNav.FlowDirection = FlowDirection.LeftToRight;
        flpReportNav.Location = new Point(0, 0);
        flpReportNav.Margin = new Padding(0);
        flpReportNav.Name = "flpReportNav";
        flpReportNav.Size = new Size(1050, 58);
        flpReportNav.TabIndex = 0;
        flpReportNav.WrapContents = false;
        // 
        // btnNavAllReports
        // 
        btnNavAllReports.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnNavAllReports.FlatStyle = FlatStyle.Flat;
        btnNavAllReports.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnNavAllReports.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(30), Convert.ToInt32(41), Convert.ToInt32(59));
        btnNavAllReports.Location = new Point(896, 4);
        btnNavAllReports.Margin = new Padding(4);
        btnNavAllReports.Name = "btnNavAllReports";
        btnNavAllReports.RightToLeft = RightToLeft.Yes;
        btnNavAllReports.Size = new Size(150, 40);
        btnNavAllReports.TabIndex = 0;
        btnNavAllReports.Text = "كل التقارير ▾";
        btnNavAllReports.UseVisualStyleBackColor = false;
        // 
        // lblNavCaption
        // 
        lblNavCaption.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        lblNavCaption.Dock = DockStyle.Right;
        lblNavCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblNavCaption.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblNavCaption.Location = new Point(1050, 0);
        lblNavCaption.Name = "lblNavCaption";
        lblNavCaption.Size = new Size(150, 58);
        lblNavCaption.TabIndex = 1;
        lblNavCaption.Text = "تقارير هذه المجموعة:";
        lblNavCaption.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1200F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.Controls.Add(pnlContent, 1, 0);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Margin = new Padding(0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1200, 738);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlContent.Controls.Add(pnlReportRoot);
        pnlContent.Controls.Add(loadingPanel);
        pnlContent.Controls.Add(pnlReportNav);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(1200, 738);
        pnlContent.TabIndex = 0;
        // 
        // frmAccountStatementReport
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(1200, 738);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimizeBox = true;
        Name = "frmAccountStatementReport";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "كشف حساب الطرف";
        pnlReportRoot.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        pnlToolbar.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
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
        pnlFooter.ResumeLayout(false);
        flpFooter.ResumeLayout(false);
        loadingPanel.ResumeLayout(false);
        loadingPanel.PerformLayout();
        flpReportNav.ResumeLayout(false);
        flpReportNav.PerformLayout();
        pnlReportNav.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }

    // RULE-N134 — أنماط خلايا الشبكة الحرفية (تعيش في المصمّم ليعرضها VS بنفس ألوان التشغيل).
}
