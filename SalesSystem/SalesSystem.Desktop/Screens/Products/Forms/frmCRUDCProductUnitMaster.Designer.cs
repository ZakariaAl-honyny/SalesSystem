namespace SalesSystem.Desktop.Screens.Products.Forms;

partial class frmCRUDCProductUnitMaster
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        pnlGrid = new Panel();
        dgvUnits = new DataGridView();
        cmsRows = new ContextMenuStrip(components);
        cmsEdit = new ToolStripMenuItem();
        cmsDelete = new ToolStripMenuItem();
        cmsSeparator = new ToolStripSeparator();
        cmsRefresh = new ToolStripMenuItem();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        label2 = new Label();
        cbFilterBy = new ComboBox();
        lblSearch = new Label();
        txtFilterValue = new TextBox();
        chkOnlyBaseUnit = new CheckBox();
        chkOnlyWithBarcode = new CheckBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        btnClose = new Button();
        pnlFields = new Panel();
        lblProduct = new Label();
        lblUnit = new Label();
        lblUnitReq = new Label();
        cmbUnit = new ComboBox();
        lblBarcode = new Label();
        txtBarcode = new TextBox();
        lblFactor = new Label();
        numFactor = new NumericUpDown();
        lblSalePrice = new Label();
        numSalePrice = new NumericUpDown();
        lblWholesalePrice = new Label();
        numWholesalePrice = new NumericUpDown();
        lblCostPrice = new Label();
        numCostPrice = new NumericUpDown();
        lblMaxDiscount = new Label();
        numMaxDiscount = new NumericUpDown();
        lblMode = new Label();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUnits).BeginInit();
        cmsRows.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numFactor).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSalePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numWholesalePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numCostPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMaxDiscount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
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
        tlpRoot.Size = new Size(1200, 803);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(pnlGrid);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(pnlFields);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1200, 803);
        pnlContent.TabIndex = 0;
        // 
        // pnlGrid
        // 
        pnlGrid.BackColor = Color.FromArgb(170, 220, 170);
        pnlGrid.Controls.Add(dgvUnits);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 425);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1200, 346);
        pnlGrid.TabIndex = 4;
        // 
        // dgvUnits
        // 
        dgvUnits.AllowUserToAddRows = false;
        dgvUnits.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvUnits.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvUnits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUnits.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvUnits.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvUnits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvUnits.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvUnits.DefaultCellStyle = dataGridViewCellStyle3;
        dgvUnits.Dock = DockStyle.Fill;
        dgvUnits.EnableHeadersVisualStyles = false;
        dgvUnits.Font = new Font("Tahoma", 10F);
        dgvUnits.GridColor = Color.FromArgb(205, 225, 205);
        dgvUnits.Location = new Point(0, 10);
        dgvUnits.MultiSelect = false;
        dgvUnits.Name = "dgvUnits";
        dgvUnits.ReadOnly = true;
        dgvUnits.RowHeadersVisible = false;
        dgvUnits.RowHeadersWidth = 62;
        dgvUnits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUnits.Size = new Size(1200, 336);
        dgvUnits.TabIndex = 0;
        dgvUnits.CellClick += dgvUnits_CellClick;
        dgvUnits.SelectionChanged += dgvUnits_SelectionChanged;
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsEdit, cmsDelete, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.Size = new Size(198, 106);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // cmsEdit
        // 
        cmsEdit.Name = "cmsEdit";
        cmsEdit.Size = new Size(197, 32);
        cmsEdit.Text = "✏️ تعديل";
        cmsEdit.Click += cmsEdit_Click;
        // 
        // cmsDelete
        // 
        cmsDelete.Name = "cmsDelete";
        cmsDelete.Size = new Size(197, 32);
        cmsDelete.Text = "🗑 حذف";
        cmsDelete.Click += cmsDelete_Click;
        // 
        // cmsSeparator
        // 
        cmsSeparator.Name = "cmsSeparator";
        cmsSeparator.Size = new Size(194, 6);
        // 
        // cmsRefresh
        // 
        cmsRefresh.Name = "cmsRefresh";
        cmsRefresh.Size = new Size(197, 32);
        cmsRefresh.Text = "🔄 تحديث (F5)";
        cmsRefresh.Click += cmsRefresh_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 771);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Padding = new Padding(10, 0, 10, 0);
        pnlSummary.Size = new Size(1200, 32);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.Location = new Point(10, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1180, 32);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المعروض: 0 من 0 — أساسية: 0 · فرعية: 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 313);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Size = new Size(1200, 112);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(label2);
        gbFilter.Controls.Add(cbFilterBy);
        gbFilter.Controls.Add(lblSearch);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(chkOnlyBaseUnit);
        gbFilter.Controls.Add(chkOnlyWithBarcode);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        gbFilter.Location = new Point(140, 0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.Size = new Size(1060, 112);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new Point(856, 36);
        label2.Name = "label2";
        label2.Size = new Size(86, 22);
        label2.TabIndex = 0;
        label2.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.FlatStyle = FlatStyle.Flat;
        cbFilterBy.Font = new Font("Tahoma", 9F);
        cbFilterBy.FormattingEnabled = true;
        cbFilterBy.Items.AddRange(new object[] { "الكل", "اسم الوحدة", "الباركود", "رقم الوحدة" });
        cbFilterBy.Location = new Point(666, 32);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.Size = new Size(180, 30);
        cbFilterBy.TabIndex = 1;
        cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(586, 36);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(56, 22);
        lblSearch.TabIndex = 2;
        lblSearch.Text = "بحث:";
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.Font = new Font("Tahoma", 9F);
        txtFilterValue.Location = new Point(316, 32);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.Size = new Size(260, 29);
        txtFilterValue.TabIndex = 3;
        txtFilterValue.TextChanged += txtSearch_TextChanged;
        txtFilterValue.KeyDown += txtFilterValue_KeyDown;
        txtFilterValue.KeyPress += txtSearch_KeyPress;
        // 
        // chkOnlyBaseUnit
        // 
        chkOnlyBaseUnit.AutoSize = true;
        chkOnlyBaseUnit.Location = new Point(614, 68);
        chkOnlyBaseUnit.Name = "chkOnlyBaseUnit";
        chkOnlyBaseUnit.Size = new Size(221, 26);
        chkOnlyBaseUnit.TabIndex = 4;
        chkOnlyBaseUnit.Text = "الوحدة الأساسية فقط";
        chkOnlyBaseUnit.CheckedChanged += chkOnlyBaseUnit_CheckedChanged;
        // 
        // chkOnlyWithBarcode
        // 
        chkOnlyWithBarcode.AutoSize = true;
        chkOnlyWithBarcode.Location = new Point(430, 68);
        chkOnlyWithBarcode.Name = "chkOnlyWithBarcode";
        chkOnlyWithBarcode.Size = new Size(154, 26);
        chkOnlyWithBarcode.TabIndex = 5;
        chkOnlyWithBarcode.Text = "لها باركود فقط";
        chkOnlyWithBarcode.CheckedChanged += chkOnlyWithBarcode_CheckedChanged;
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
        btnClearFilters.Location = new Point(6, 23);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 6;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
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
        btnToggleFilters.ForeColor = Color.FromArgb(30, 41, 59);
        btnToggleFilters.Location = new Point(0, 0);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 112);
        btnToggleFilters.TabIndex = 25;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 230);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1200, 83);
        gbToolbar.TabIndex = 2;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnEdit);
        flpToolbar.Controls.Add(btnDelete);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1188, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnNew
        // 
        btnNew.AutoSize = true;
        btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNew.BackColor = Color.FromArgb(13, 110, 253);
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(1051, 3);
        btnNew.Margin = new Padding(3, 3, 8, 3);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(122, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد";
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(25, 135, 84);
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(909, 3);
        btnSave.Margin = new Padding(3, 3, 8, 3);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(131, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "💾 إضافة";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnEdit
        // 
        btnEdit.AutoSize = true;
        btnEdit.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnEdit.BackColor = Color.FromArgb(255, 193, 7);
        btnEdit.FlatStyle = FlatStyle.Flat;
        btnEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnEdit.ForeColor = Color.FromArgb(30, 41, 59);
        btnEdit.Location = new Point(768, 3);
        btnEdit.Margin = new Padding(3, 3, 8, 3);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.Size = new Size(130, 35);
        btnEdit.TabIndex = 2;
        btnEdit.Text = "✏️ تعديل";
        btnEdit.UseVisualStyleBackColor = false;
        btnEdit.Click += btnEdit_Click;
        // 
        // btnDelete
        // 
        btnDelete.AutoSize = true;
        btnDelete.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDelete.BackColor = Color.FromArgb(220, 53, 69);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(634, 3);
        btnDelete.Margin = new Padding(3, 3, 8, 3);
        btnDelete.MaximumSize = new Size(0, 35);
        btnDelete.MinimumSize = new Size(0, 35);
        btnDelete.Name = "btnDelete";
        btnDelete.Padding = new Padding(12, 0, 12, 0);
        btnDelete.Size = new Size(123, 35);
        btnDelete.TabIndex = 3;
        btnDelete.Text = "🗑 حذف";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(485, 3);
        btnRefresh.Margin = new Padding(3, 3, 8, 3);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.Size = new Size(138, 35);
        btnRefresh.TabIndex = 4;
        btnRefresh.Text = "🔄 تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(352, 3);
        btnClose.Margin = new Padding(3, 3, 8, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(122, 35);
        btnClose.TabIndex = 5;
        btnClose.TabStop = false;
        btnClose.Text = "🚪 خروج";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlFields
        // 
        pnlFields.BackColor = Color.FromArgb(170, 220, 170);
        pnlFields.Controls.Add(lblProduct);
        pnlFields.Controls.Add(lblUnit);
        pnlFields.Controls.Add(lblUnitReq);
        pnlFields.Controls.Add(cmbUnit);
        pnlFields.Controls.Add(lblBarcode);
        pnlFields.Controls.Add(txtBarcode);
        pnlFields.Controls.Add(lblFactor);
        pnlFields.Controls.Add(numFactor);
        pnlFields.Controls.Add(lblSalePrice);
        pnlFields.Controls.Add(numSalePrice);
        pnlFields.Controls.Add(lblWholesalePrice);
        pnlFields.Controls.Add(numWholesalePrice);
        pnlFields.Controls.Add(lblCostPrice);
        pnlFields.Controls.Add(numCostPrice);
        pnlFields.Controls.Add(lblMaxDiscount);
        pnlFields.Controls.Add(numMaxDiscount);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Size = new Size(1200, 180);
        pnlFields.TabIndex = 1;
        // 
        // lblProduct
        // 
        lblProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblProduct.ForeColor = Color.FromArgb(30, 86, 160);
        lblProduct.Location = new Point(20, 6);
        lblProduct.Name = "lblProduct";
        lblProduct.Size = new Size(1160, 26);
        lblProduct.TabIndex = 0;
        lblProduct.Text = "الصنف:";
        lblProduct.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblUnit
        // 
        lblUnit.AutoSize = true;
        lblUnit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblUnit.Location = new Point(996, 38);
        lblUnit.Name = "lblUnit";
        lblUnit.Size = new Size(79, 24);
        lblUnit.TabIndex = 1;
        lblUnit.Text = "الوحدة:";
        // 
        // lblUnitReq
        // 
        lblUnitReq.AutoSize = true;
        lblUnitReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblUnitReq.ForeColor = Color.Red;
        lblUnitReq.Location = new Point(1024, 38);
        lblUnitReq.Name = "lblUnitReq";
        lblUnitReq.Size = new Size(23, 24);
        lblUnitReq.TabIndex = 2;
        lblUnitReq.Text = "*";
        // 
        // cmbUnit
        // 
        cmbUnit.BackColor = Color.White;
        cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUnit.FlatStyle = FlatStyle.Flat;
        cmbUnit.Font = new Font("Tahoma", 10F);
        cmbUnit.Location = new Point(910, 65);
        cmbUnit.Name = "cmbUnit";
        cmbUnit.Size = new Size(250, 32);
        cmbUnit.TabIndex = 0;
        // 
        // lblBarcode
        // 
        lblBarcode.AutoSize = true;
        lblBarcode.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblBarcode.Location = new Point(732, 38);
        lblBarcode.Name = "lblBarcode";
        lblBarcode.Size = new Size(87, 24);
        lblBarcode.TabIndex = 3;
        lblBarcode.Text = "الباركود:";
        // 
        // txtBarcode
        // 
        txtBarcode.BackColor = Color.White;
        txtBarcode.Font = new Font("Tahoma", 10F);
        txtBarcode.Location = new Point(650, 65);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.Size = new Size(250, 32);
        txtBarcode.TabIndex = 1;
        // 
        // lblFactor
        // 
        lblFactor.AutoSize = true;
        lblFactor.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblFactor.Location = new Point(439, 38);
        lblFactor.Name = "lblFactor";
        lblFactor.Size = new Size(152, 24);
        lblFactor.TabIndex = 4;
        lblFactor.Text = "معامل التحويل:";
        // 
        // numFactor
        // 
        numFactor.BackColor = Color.White;
        numFactor.DecimalPlaces = 3;
        numFactor.Font = new Font("Tahoma", 10F);
        numFactor.Location = new Point(390, 65);
        numFactor.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numFactor.Minimum = new decimal(new int[] { 1, 0, 0, 196608 });
        numFactor.Name = "numFactor";
        numFactor.Size = new Size(250, 32);
        numFactor.TabIndex = 2;
        numFactor.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // 
        // lblSalePrice
        // 
        lblSalePrice.AutoSize = true;
        lblSalePrice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSalePrice.Location = new Point(189, 38);
        lblSalePrice.Name = "lblSalePrice";
        lblSalePrice.Size = new Size(133, 24);
        lblSalePrice.TabIndex = 5;
        lblSalePrice.Text = "سعر التجزئة:";
        // 
        // numSalePrice
        // 
        numSalePrice.BackColor = Color.White;
        numSalePrice.DecimalPlaces = 2;
        numSalePrice.Font = new Font("Tahoma", 10F);
        numSalePrice.Location = new Point(130, 65);
        numSalePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numSalePrice.Name = "numSalePrice";
        numSalePrice.Size = new Size(250, 32);
        numSalePrice.TabIndex = 3;
        numSalePrice.ThousandsSeparator = true;
        // 
        // lblWholesalePrice
        // 
        lblWholesalePrice.AutoSize = true;
        lblWholesalePrice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblWholesalePrice.Location = new Point(971, 105);
        lblWholesalePrice.Name = "lblWholesalePrice";
        lblWholesalePrice.Size = new Size(129, 24);
        lblWholesalePrice.TabIndex = 6;
        lblWholesalePrice.Text = "سعر الجملة:";
        // 
        // numWholesalePrice
        // 
        numWholesalePrice.BackColor = Color.White;
        numWholesalePrice.DecimalPlaces = 2;
        numWholesalePrice.Font = new Font("Tahoma", 10F);
        numWholesalePrice.Location = new Point(910, 132);
        numWholesalePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numWholesalePrice.Name = "numWholesalePrice";
        numWholesalePrice.Size = new Size(250, 32);
        numWholesalePrice.TabIndex = 4;
        numWholesalePrice.ThousandsSeparator = true;
        // 
        // lblCostPrice
        // 
        lblCostPrice.AutoSize = true;
        lblCostPrice.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCostPrice.Location = new Point(709, 105);
        lblCostPrice.Name = "lblCostPrice";
        lblCostPrice.Size = new Size(132, 24);
        lblCostPrice.TabIndex = 7;
        lblCostPrice.Text = "سعر التكلفة:";
        // 
        // numCostPrice
        // 
        numCostPrice.BackColor = Color.White;
        numCostPrice.DecimalPlaces = 2;
        numCostPrice.Font = new Font("Tahoma", 10F);
        numCostPrice.Location = new Point(650, 132);
        numCostPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numCostPrice.Name = "numCostPrice";
        numCostPrice.Size = new Size(250, 32);
        numCostPrice.TabIndex = 5;
        numCostPrice.ThousandsSeparator = true;
        // 
        // lblMaxDiscount
        // 
        lblMaxDiscount.AutoSize = true;
        lblMaxDiscount.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblMaxDiscount.Location = new Point(449, 105);
        lblMaxDiscount.Name = "lblMaxDiscount";
        lblMaxDiscount.Size = new Size(132, 24);
        lblMaxDiscount.TabIndex = 8;
        lblMaxDiscount.Text = "أقصى خصم:";
        // 
        // numMaxDiscount
        // 
        numMaxDiscount.BackColor = Color.White;
        numMaxDiscount.DecimalPlaces = 2;
        numMaxDiscount.Font = new Font("Tahoma", 10F);
        numMaxDiscount.Location = new Point(390, 132);
        numMaxDiscount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numMaxDiscount.Name = "numMaxDiscount";
        numMaxDiscount.Size = new Size(250, 32);
        numMaxDiscount.TabIndex = 6;
        numMaxDiscount.ThousandsSeparator = true;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1200, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "(( وحدات الصنف ))";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // frmCRUDCProductUnitMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1200, 803);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MinimumSize = new Size(1200, 803);
        Name = "frmCRUDCProductUnitMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "وحدات الصنف";
        Load += frmProductUnitMaster_Load;
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUnits).EndInit();
        cmsRows.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlFields.ResumeLayout(false);
        pnlFields.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numFactor).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSalePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numWholesalePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numCostPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMaxDiscount).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.Label lblProduct;
    private System.Windows.Forms.Label lblUnit;
    private System.Windows.Forms.Label lblUnitReq;
    private System.Windows.Forms.ComboBox cmbUnit;
    private System.Windows.Forms.Label lblBarcode;
    private System.Windows.Forms.TextBox txtBarcode;
    private System.Windows.Forms.Label lblFactor;
    private System.Windows.Forms.NumericUpDown numFactor;
    private System.Windows.Forms.Label lblSalePrice;
    private System.Windows.Forms.NumericUpDown numSalePrice;
    private System.Windows.Forms.Label lblWholesalePrice;
    private System.Windows.Forms.NumericUpDown numWholesalePrice;
    private System.Windows.Forms.Label lblCostPrice;
    private System.Windows.Forms.NumericUpDown numCostPrice;
    private System.Windows.Forms.Label lblMaxDiscount;
    private System.Windows.Forms.NumericUpDown numMaxDiscount;
    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.DataGridView dgvUnits;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsEdit;
    private System.Windows.Forms.ToolStripMenuItem cmsDelete;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.GroupBox gbFilter;
    private System.Windows.Forms.Button btnToggleFilters;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.ComboBox cbFilterBy;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.TextBox txtFilterValue;
    private System.Windows.Forms.CheckBox chkOnlyBaseUnit;
    private System.Windows.Forms.CheckBox chkOnlyWithBarcode;
    private System.Windows.Forms.Button btnClearFilters;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Panel pnlContent;
}
