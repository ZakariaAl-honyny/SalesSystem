namespace SalesSystem.Desktop.Screens.Reports.Forms;

partial class frmSupplierBalanceReport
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
    // gbToolbar / gbGrid / gbSummary / flpToolbar / flpSummary)،
    // فيعود BuildReportShell فوراً عند وجود pnlReportRoot وتبقى بقية الأدوات تجد
    // عناصرها بالاسم ⇒ المصمّم = وقت التشغيل (RULE-N134 + §2.34).
    // صفّ التصفية مفتوح (ارتفاع 96) ويحمل صندوق «بحث وتصفية» لاختيار المورد.
    // ولا يُشير أي سطر هنا إلى Helpers (RULE-N128).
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
    private Label label1;
    private Label lblRecordsCount;
    private Label lblSummary;
    private Label lblSupplier;
    private Label lblSelectedSupplier;
    private TextBox txtSupplierId;
    private ToolTip tooltip;
    private Button btnPickSupplier;
    private Button btnShowAllSuppliers;
    private Panel loadingPanel;
    private Label ll;

    // RULE-N228 — حاوية توسيط أفقية (نمط frmOpeningStock المرجعي)
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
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
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        flpFilterControls = new FlowLayoutPanel();
        lblSupplier = new Label();
        lblSelectedSupplier = new Label();
        txtSupplierId = new TextBox();
        tooltip = new ToolTip(components);
        btnPickSupplier = new Button();
        btnShowAllSuppliers = new Button();
        pnlGrid = new Panel();
        gbGrid = new GroupBox();
        dgvReport = new DataGridView();
        pnlSummary = new Panel();
        gbSummary = new GroupBox();
        flpSummary = new FlowLayoutPanel();
        label1 = new Label();
        lblRecordsCount = new Label();
        lblSummary = new Label();
        btnClose = new Button();
        loadingPanel = new Panel();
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
        loadingPanel.SuspendLayout();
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
        pnlReportRoot.Dock = DockStyle.Fill;
        pnlReportRoot.Location = new Point(0, 0);
        pnlReportRoot.Margin = new Padding(0);
        pnlReportRoot.Name = "pnlReportRoot";
        pnlReportRoot.RowCount = 5;
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlReportRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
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
        lblMode.Text = "كشف حساب موردين";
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
        flpToolbar.Controls.Add(btnClose);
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
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnRefresh.ForeColor = System.Drawing.Color.White;
        btnRefresh.Location = new Point(988, 12);
        btnRefresh.Margin = new Padding(4);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "🔄 تحديث التقرير";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnExport
        // 
        btnExport.AutoSize = true;
        btnExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnExport.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnExport.FlatStyle = FlatStyle.Flat;
        btnExport.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnExport.ForeColor = System.Drawing.Color.White;
        btnExport.Location = new Point(804, 12);
        btnExport.Margin = new Padding(4);
        btnExport.MaximumSize = new Size(0, 35);
        btnExport.MinimumSize = new Size(0, 35);
        btnExport.Name = "btnExport";
        btnExport.Padding = new Padding(12, 0, 12, 0);
        btnExport.TabIndex = 2;
        btnExport.Text = "📊 تصدير Excel";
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
        pnlFilters.Size = new Size(1200, 96);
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
        gbFilter.Size = new Size(1200, 96);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // flpFilterControls
        // 
        flpFilterControls.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpFilterControls.Controls.Add(lblSupplier);
        flpFilterControls.Controls.Add(lblSelectedSupplier);
        flpFilterControls.Controls.Add(txtSupplierId);
        flpFilterControls.Controls.Add(btnPickSupplier);
        flpFilterControls.Controls.Add(btnShowAllSuppliers);
        flpFilterControls.Dock = DockStyle.Fill;
        flpFilterControls.Location = new Point(8, 33);
        flpFilterControls.Name = "flpFilterControls";
        flpFilterControls.Padding = new Padding(0, 4, 0, 0);
        flpFilterControls.Size = new Size(1184, 55);
        flpFilterControls.TabIndex = 0;
        // 
        // lblSupplier
        // 
        lblSupplier.AutoSize = true;
        lblSupplier.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSupplier.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblSupplier.Location = new Point(1102, 4);
        lblSupplier.Name = "lblSupplier";
        lblSupplier.Size = new Size(79, 24);
        lblSupplier.TabIndex = 3;
        lblSupplier.Text = "المورد:";
        lblSupplier.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSelectedSupplier
        // 
        lblSelectedSupplier.AutoEllipsis = true;
        lblSelectedSupplier.BackColor = System.Drawing.Color.White;
        lblSelectedSupplier.BorderStyle = BorderStyle.FixedSingle;
        lblSelectedSupplier.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblSelectedSupplier.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblSelectedSupplier.Location = new Point(916, 2);
        lblSelectedSupplier.Name = "lblSelectedSupplier";
        lblSelectedSupplier.Size = new Size(180, 28);
        lblSelectedSupplier.TabIndex = 6;
        lblSelectedSupplier.TabStop = false;
        lblSelectedSupplier.Text = "جميع الموردين";
        lblSelectedSupplier.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // txtSupplierId
        // 
        txtSupplierId.BackColor = System.Drawing.SystemColors.Control;
        txtSupplierId.BorderStyle = BorderStyle.FixedSingle;
        txtSupplierId.Enabled = false;
        txtSupplierId.Font = new Font("Tahoma", 10F);
        txtSupplierId.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtSupplierId.Location = new Point(852, 2);
        txtSupplierId.Margin = new Padding(6, 2, 3, 3);
        txtSupplierId.Name = "txtSupplierId";
        txtSupplierId.ReadOnly = true;
        txtSupplierId.Size = new Size(58, 32);
        txtSupplierId.TabIndex = 7;
        txtSupplierId.TabStop = false;
        txtSupplierId.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtSupplierId, "رقم المورد في قاعدة البيانات");
        // 
        // btnPickSupplier
        // 
        btnPickSupplier.AutoSize = true;
        btnPickSupplier.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickSupplier.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnPickSupplier.Cursor = Cursors.Hand;
        btnPickSupplier.FlatAppearance.BorderSize = 0;
        btnPickSupplier.FlatStyle = FlatStyle.Flat;
        btnPickSupplier.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickSupplier.ForeColor = System.Drawing.Color.White;
        btnPickSupplier.Location = new Point(722, 2);
        btnPickSupplier.MaximumSize = new Size(0, 35);
        btnPickSupplier.MinimumSize = new Size(0, 35);
        btnPickSupplier.Name = "btnPickSupplier";
        btnPickSupplier.Padding = new Padding(12, 0, 12, 0);
        btnPickSupplier.TabIndex = 4;
        btnPickSupplier.Text = "✅ اختيار مورد";
        btnPickSupplier.UseVisualStyleBackColor = false;
        btnPickSupplier.Click += btnPickSupplier_Click;
        // 
        // btnShowAllSuppliers
        // 
        btnShowAllSuppliers.AutoSize = true;
        btnShowAllSuppliers.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnShowAllSuppliers.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnShowAllSuppliers.Cursor = Cursors.Hand;
        btnShowAllSuppliers.FlatAppearance.BorderSize = 0;
        btnShowAllSuppliers.FlatStyle = FlatStyle.Flat;
        btnShowAllSuppliers.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnShowAllSuppliers.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        btnShowAllSuppliers.Location = new Point(616, 2);
        btnShowAllSuppliers.MaximumSize = new Size(0, 35);
        btnShowAllSuppliers.MinimumSize = new Size(0, 35);
        btnShowAllSuppliers.Name = "btnShowAllSuppliers";
        btnShowAllSuppliers.Padding = new Padding(12, 0, 12, 0);
        btnShowAllSuppliers.TabIndex = 5;
        btnShowAllSuppliers.Text = "عرض الكل";
        btnShowAllSuppliers.UseVisualStyleBackColor = false;
        btnShowAllSuppliers.Click += btnShowAllSuppliers_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlGrid.Controls.Add(gbGrid);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 128);
        pnlGrid.Margin = new Padding(0);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(8);
        pnlGrid.Size = new Size(1200, 428);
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
        gbGrid.Size = new Size(1184, 412);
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
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvReport.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvReport.BorderStyle = BorderStyle.None;
        dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvReport.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
        dgvReport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvReport.ColumnHeadersHeight = 45;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvReport.DefaultCellStyle = dataGridViewCellStyle3;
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
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.Size = new Size(1168, 381);
        dgvReport.TabIndex = 7;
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
        flpSummary.Controls.Add(label1);
        flpSummary.Controls.Add(lblRecordsCount);
        flpSummary.Controls.Add(lblSummary);
        flpSummary.Dock = DockStyle.Fill;
        flpSummary.Location = new Point(8, 27);
        flpSummary.Name = "flpSummary";
        flpSummary.Padding = new Padding(8, 4, 8, 4);
        flpSummary.Size = new Size(1184, 37);
        flpSummary.TabIndex = 0;
        flpSummary.WrapContents = false;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        label1.Location = new Point(1013, 10);
        label1.Margin = new Padding(10, 6, 0, 0);
        label1.Name = "label1";
        label1.Size = new Size(145, 24);
        label1.TabIndex = 9;
        label1.Text = "عدد السجلات:";
        // 
        // lblRecordsCount
        // 
        lblRecordsCount.AutoSize = true;
        lblRecordsCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblRecordsCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblRecordsCount.Location = new Point(980, 10);
        lblRecordsCount.Margin = new Padding(10, 6, 0, 0);
        lblRecordsCount.Name = "lblRecordsCount";
        lblRecordsCount.Size = new Size(23, 24);
        lblRecordsCount.TabIndex = 10;
        lblRecordsCount.Text = "0";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(912, 10);
        lblSummary.Margin = new Padding(10, 6, 0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(58, 24);
        lblSummary.TabIndex = 8;
        lblSummary.Text = "جاهز";
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(1040, 10);
        btnClose.Margin = new Padding(4);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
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
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F));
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
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(1200, 738);
        pnlContent.TabIndex = 0;
        // 
        // frmSupplierBalanceReport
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
        Name = "frmSupplierBalanceReport";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "كشف حساب موردين";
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
        loadingPanel.ResumeLayout(false);
        loadingPanel.PerformLayout();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlContent.PerformLayout();
        ResumeLayout(false);
    }
}
