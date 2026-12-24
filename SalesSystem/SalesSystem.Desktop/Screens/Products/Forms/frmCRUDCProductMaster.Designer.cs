namespace SalesSystem.Desktop.Screens.Products.Forms;

partial class frmCRUDCProductMaster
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
    {        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        cmsRows = new ContextMenuStrip(components);
        cmsEdit = new ToolStripMenuItem();
        cmsDelete = new ToolStripMenuItem();
        cmsReactivate = new ToolStripMenuItem();
        cmsSeparator = new ToolStripSeparator();
        cmsRefresh = new ToolStripMenuItem();
        lblMode = new Label();
        pnlFields = new Panel();
        lblCode = new Label();
        txtCode = new TextBox();
        lblName = new Label();
        lblNameReq = new Label();
        txtName = new TextBox();
        lblForeignName = new Label();
        txtForeignName = new TextBox();
        lblCategory = new Label();
        lblCategoryReq = new Label();
        cmbCategory = new ComboBox();
        btnAddCategory = new Button();
        lblReorderLevel = new Label();
        numReorderLevel = new NumericUpDown();
        lblTrackExpiry = new Label();
        cmbTrackExpiry = new ComboBox();
        lblExpiryDays = new Label();
        numExpiryAlertDays = new NumericUpDown();
        lblLocation = new Label();
        txtLocationInStore = new TextBox();
        lblNotes = new Label();
        txtNotes = new TextBox();
        grpMainUnit = new GroupBox();
        lblMainUnit = new Label();
        lblMainUnitReq = new Label();
        cmbMainUnit = new ComboBox();
        lblMainUnitCostPrice = new Label();
        numMainUnitCostPrice = new NumericUpDown();
        lblMainUnitSalePrice = new Label();
        numMainUnitSalePrice = new NumericUpDown();
        lblMainUnitWholesalePrice = new Label();
        numMainUnitWholesalePrice = new NumericUpDown();
        lblMainUnitBarcode = new Label();
        txtMainUnitBarcode = new TextBox();
        lblMainUnitMaxDiscount = new Label();
        numMainUnitMaxDiscount = new NumericUpDown();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnNew = new Button();
        btnSave = new Button();
        btnEdit = new Button();
        btnDelete = new Button();
        btnReactivate = new Button();
        btnRefresh = new Button();
        btnManageUnits = new Button();
        btnClose = new Button();
        pnlGrid = new Panel();
        dgvProducts = new DataGridView();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblSearch = new Label();
        chkShowInactive = new CheckBox();
        btnClearFilters = new Button();
        txtSearch = new TextBox();
        chkOnlyOutOfStock = new CheckBox();
        chkOnlyLowStock = new CheckBox();
        btnToggleFilters = new Button();
        pnlSummary = new Panel();
        lblSummary = new Label();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        cmsRows.SuspendLayout();
        pnlFields.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numReorderLevel).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numExpiryAlertDays).BeginInit();
        grpMainUnit.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMainUnitCostPrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitSalePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitWholesalePrice).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitMaxDiscount).BeginInit();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        pnlGrid.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        pnlSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // cmsRows
        // 
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { cmsEdit, cmsDelete, cmsReactivate, cmsSeparator, cmsRefresh });
        cmsRows.Name = "cmsRows";
        cmsRows.Size = new Size(198, 138);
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
        // cmsReactivate
        // 
        cmsReactivate.Name = "cmsReactivate";
        cmsReactivate.Size = new Size(197, 32);
        cmsReactivate.Text = "↺ إعادة تنشيط";
        cmsReactivate.Click += cmsReactivate_Click;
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
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1432, 50);
        lblMode.TabIndex = 0;
        lblMode.Text = "(( دليل الأصناف ))";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlFields
        // 
        pnlFields.Controls.Add(lblCode);
        pnlFields.Controls.Add(txtCode);
        pnlFields.Controls.Add(lblName);
        pnlFields.Controls.Add(lblNameReq);
        pnlFields.Controls.Add(txtName);
        pnlFields.Controls.Add(lblForeignName);
        pnlFields.Controls.Add(txtForeignName);
        pnlFields.Controls.Add(lblCategory);
        pnlFields.Controls.Add(lblCategoryReq);
        pnlFields.Controls.Add(cmbCategory);
        pnlFields.Controls.Add(btnAddCategory);
        pnlFields.Controls.Add(lblReorderLevel);
        pnlFields.Controls.Add(numReorderLevel);
        pnlFields.Controls.Add(lblTrackExpiry);
        pnlFields.Controls.Add(cmbTrackExpiry);
        pnlFields.Controls.Add(lblExpiryDays);
        pnlFields.Controls.Add(numExpiryAlertDays);
        pnlFields.Controls.Add(lblLocation);
        pnlFields.Controls.Add(txtLocationInStore);
        pnlFields.Controls.Add(lblNotes);
        pnlFields.Controls.Add(txtNotes);
        pnlFields.Controls.Add(grpMainUnit);
        pnlFields.Dock = DockStyle.Top;
        pnlFields.Location = new Point(0, 50);
        pnlFields.Name = "pnlFields";
        pnlFields.Size = new Size(1432, 200);
        pnlFields.TabIndex = 1;
        // 
        // lblCode
        // 
        lblCode.AutoSize = true;
        lblCode.Location = new Point(1267, 71);
        lblCode.Name = "lblCode";
        lblCode.Size = new Size(96, 24);
        lblCode.TabIndex = 16;
        lblCode.Text = "رقم الصنف";
        // 
        // txtCode
        // 
        txtCode.BackColor = Color.White;
        txtCode.Location = new Point(1267, 98);
        txtCode.Name = "txtCode";
        txtCode.ReadOnly = true;
        txtCode.Size = new Size(110, 32);
        txtCode.TabIndex = 0;
        txtCode.TabStop = false;
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(967, 3);
        lblName.Name = "lblName";
        lblName.Size = new Size(106, 24);
        lblName.TabIndex = 13;
        lblName.Text = "اسم الصنف";
        // 
        // lblNameReq
        // 
        lblNameReq.AutoSize = true;
        lblNameReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblNameReq.ForeColor = Color.Red;
        lblNameReq.Location = new Point(949, 3);
        lblNameReq.Name = "lblNameReq";
        lblNameReq.Size = new Size(23, 24);
        lblNameReq.TabIndex = 14;
        lblNameReq.Text = "*";
        // 
        // txtName
        // 
        txtName.BackColor = Color.White;
        txtName.Location = new Point(911, 30);
        txtName.Name = "txtName";
        txtName.Size = new Size(240, 32);
        txtName.TabIndex = 2;
        // 
        // lblForeignName
        // 
        lblForeignName.AutoSize = true;
        lblForeignName.Location = new Point(694, 3);
        lblForeignName.Name = "lblForeignName";
        lblForeignName.Size = new Size(190, 24);
        lblForeignName.TabIndex = 15;
        lblForeignName.Text = "الاسم الأجنبي للصنف";
        // 
        // txtForeignName
        // 
        txtForeignName.BackColor = Color.White;
        txtForeignName.Location = new Point(675, 30);
        txtForeignName.Name = "txtForeignName";
        txtForeignName.Size = new Size(230, 32);
        txtForeignName.TabIndex = 3;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(1200, 3);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(135, 24);
        lblCategory.TabIndex = 11;
        lblCategory.Text = "مجموعة الصنف";
        // 
        // lblCategoryReq
        // 
        lblCategoryReq.AutoSize = true;
        lblCategoryReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblCategoryReq.ForeColor = Color.Red;
        lblCategoryReq.Location = new Point(1182, 3);
        lblCategoryReq.Name = "lblCategoryReq";
        lblCategoryReq.Size = new Size(23, 24);
        lblCategoryReq.TabIndex = 12;
        lblCategoryReq.Text = "*";
        // 
        // cmbCategory
        // 
        cmbCategory.BackColor = Color.White;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FlatStyle = FlatStyle.Flat;
        cmbCategory.Location = new Point(1157, 30);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(180, 32);
        cmbCategory.TabIndex = 1;
        // 
        // btnAddCategory
        // 
        btnAddCategory.AutoSize = true;
        btnAddCategory.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnAddCategory.BackColor = Color.FromArgb(13, 110, 253);
        btnAddCategory.FlatStyle = FlatStyle.Flat;
        btnAddCategory.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnAddCategory.ForeColor = Color.White;
        btnAddCategory.Location = new Point(1341, 30);
        btnAddCategory.MaximumSize = new Size(0, 35);
        btnAddCategory.MinimumSize = new Size(0, 35);
        btnAddCategory.Name = "btnAddCategory";
        btnAddCategory.Padding = new Padding(12, 0, 12, 0);
        btnAddCategory.TabIndex = 10;
        btnAddCategory.TabStop = false;
        btnAddCategory.Text = "➕";
        btnAddCategory.UseVisualStyleBackColor = false;
        btnAddCategory.Click += btnAddCategory_Click;
        // 
        // lblReorderLevel
        // 
        lblReorderLevel.AutoSize = true;
        lblReorderLevel.Location = new Point(1106, 71);
        lblReorderLevel.Name = "lblReorderLevel";
        lblReorderLevel.Size = new Size(155, 24);
        lblReorderLevel.TabIndex = 17;
        lblReorderLevel.Text = "نقطة إعادة الطلب";
        // 
        // numReorderLevel
        // 
        numReorderLevel.BackColor = Color.White;
        numReorderLevel.DecimalPlaces = 3;
        numReorderLevel.Location = new Point(1106, 99);
        numReorderLevel.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numReorderLevel.Name = "numReorderLevel";
        numReorderLevel.Size = new Size(155, 32);
        numReorderLevel.TabIndex = 5;
        // 
        // lblTrackExpiry
        // 
        lblTrackExpiry.AutoSize = true;
        lblTrackExpiry.Location = new Point(952, 71);
        lblTrackExpiry.Name = "lblTrackExpiry";
        lblTrackExpiry.Size = new Size(127, 24);
        lblTrackExpiry.TabIndex = 21;
        lblTrackExpiry.Text = "الصنف ينتهي؟";
        // 
        // cmbTrackExpiry
        // 
        cmbTrackExpiry.BackColor = Color.White;
        cmbTrackExpiry.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTrackExpiry.FlatStyle = FlatStyle.Flat;
        cmbTrackExpiry.Font = new Font("Tahoma", 10F);
        cmbTrackExpiry.ForeColor = Color.FromArgb(33, 37, 41);
        cmbTrackExpiry.FormattingEnabled = true;
        cmbTrackExpiry.Items.AddRange(new object[] { "نعم", "لا" });
        cmbTrackExpiry.Location = new Point(911, 101);
        cmbTrackExpiry.Name = "cmbTrackExpiry";
        cmbTrackExpiry.RightToLeft = RightToLeft.Yes;
        cmbTrackExpiry.Size = new Size(154, 32);
        cmbTrackExpiry.TabIndex = 6;
        toolTip.SetToolTip(cmbTrackExpiry, "اختر «نعم» إذا كان للصنف تاريخ انتهاء صلاحية وتُطلب نقطة التنبيه، أو «لا» إذا لم يكن له تاريخ انتهاء");
        // 
        // lblExpiryDays
        // 
        lblExpiryDays.AutoSize = true;
        lblExpiryDays.Location = new Point(730, 74);
        lblExpiryDays.Name = "lblExpiryDays";
        lblExpiryDays.Size = new Size(175, 24);
        lblExpiryDays.TabIndex = 18;
        lblExpiryDays.Text = "نقطة التنبيه بالانتهاء";
        // 
        // numExpiryAlertDays
        // 
        numExpiryAlertDays.BackColor = Color.White;
        numExpiryAlertDays.Location = new Point(675, 101);
        numExpiryAlertDays.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        numExpiryAlertDays.Name = "numExpiryAlertDays";
        numExpiryAlertDays.Size = new Size(230, 32);
        numExpiryAlertDays.TabIndex = 7;
        // 
        // lblLocation
        // 
        lblLocation.AutoSize = true;
        lblLocation.Location = new Point(1050, 134);
        lblLocation.Name = "lblLocation";
        lblLocation.Size = new Size(163, 24);
        lblLocation.TabIndex = 19;
        lblLocation.Text = "العنوان في المخزن";
        // 
        // txtLocationInStore
        // 
        txtLocationInStore.BackColor = Color.White;
        txtLocationInStore.Location = new Point(914, 161);
        txtLocationInStore.Name = "txtLocationInStore";
        txtLocationInStore.Size = new Size(463, 32);
        txtLocationInStore.TabIndex = 8;
        // 
        // lblNotes
        // 
        lblNotes.AutoSize = true;
        lblNotes.Location = new Point(752, 134);
        lblNotes.Name = "lblNotes";
        lblNotes.Size = new Size(83, 24);
        lblNotes.TabIndex = 20;
        lblNotes.Text = "ملاحظات";
        // 
        // txtNotes
        // 
        txtNotes.BackColor = Color.White;
        txtNotes.Location = new Point(675, 161);
        txtNotes.Name = "txtNotes";
        txtNotes.Size = new Size(233, 32);
        txtNotes.TabIndex = 9;
        // 
        // grpMainUnit
        // 
        grpMainUnit.BackColor = Color.FromArgb(170, 220, 170);
        grpMainUnit.Controls.Add(lblMainUnit);
        grpMainUnit.Controls.Add(lblMainUnitReq);
        grpMainUnit.Controls.Add(cmbMainUnit);
        grpMainUnit.Controls.Add(lblMainUnitCostPrice);
        grpMainUnit.Controls.Add(numMainUnitCostPrice);
        grpMainUnit.Controls.Add(lblMainUnitSalePrice);
        grpMainUnit.Controls.Add(numMainUnitSalePrice);
        grpMainUnit.Controls.Add(lblMainUnitWholesalePrice);
        grpMainUnit.Controls.Add(numMainUnitWholesalePrice);
        grpMainUnit.Controls.Add(lblMainUnitBarcode);
        grpMainUnit.Controls.Add(txtMainUnitBarcode);
        grpMainUnit.Controls.Add(lblMainUnitMaxDiscount);
        grpMainUnit.Controls.Add(numMainUnitMaxDiscount);
        grpMainUnit.ImeMode = ImeMode.On;
        grpMainUnit.Location = new Point(39, 3);
        grpMainUnit.Name = "grpMainUnit";
        grpMainUnit.Size = new Size(630, 170);
        grpMainUnit.TabIndex = 4;
        grpMainUnit.TabStop = false;
        grpMainUnit.Text = "الوحدة الرئيسية";
        // 
        // lblMainUnit
        // 
        lblMainUnit.AutoSize = true;
        lblMainUnit.Location = new Point(314, 27);
        lblMainUnit.Name = "lblMainUnit";
        lblMainUnit.Size = new Size(140, 24);
        lblMainUnit.TabIndex = 5;
        lblMainUnit.Text = "الوحدة الرئيسية";
        // 
        // lblMainUnitReq
        // 
        lblMainUnitReq.AutoSize = true;
        lblMainUnitReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblMainUnitReq.ForeColor = Color.Red;
        lblMainUnitReq.Location = new Point(296, 27);
        lblMainUnitReq.Name = "lblMainUnitReq";
        lblMainUnitReq.Size = new Size(23, 24);
        lblMainUnitReq.TabIndex = 6;
        lblMainUnitReq.Text = "*";
        // 
        // cmbMainUnit
        // 
        cmbMainUnit.BackColor = Color.White;
        cmbMainUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMainUnit.FlatStyle = FlatStyle.Flat;
        cmbMainUnit.Location = new Point(314, 54);
        cmbMainUnit.Name = "cmbMainUnit";
        cmbMainUnit.Size = new Size(140, 32);
        cmbMainUnit.TabIndex = 0;
        cmbMainUnit.SelectedIndexChanged += cmbMainUnit_SelectedIndexChanged;
        // 
        // lblMainUnitCostPrice
        // 
        lblMainUnitCostPrice.AutoSize = true;
        lblMainUnitCostPrice.Location = new Point(191, 28);
        lblMainUnitCostPrice.Name = "lblMainUnitCostPrice";
        lblMainUnitCostPrice.Size = new Size(111, 24);
        lblMainUnitCostPrice.TabIndex = 7;
        lblMainUnitCostPrice.Text = "سعر التكلفة";
        // 
        // numMainUnitCostPrice
        // 
        numMainUnitCostPrice.BackColor = Color.White;
        numMainUnitCostPrice.DecimalPlaces = 2;
        numMainUnitCostPrice.Location = new Point(175, 54);
        numMainUnitCostPrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numMainUnitCostPrice.Name = "numMainUnitCostPrice";
        numMainUnitCostPrice.Size = new Size(127, 32);
        numMainUnitCostPrice.TabIndex = 1;
        // 
        // lblMainUnitSalePrice
        // 
        lblMainUnitSalePrice.AutoSize = true;
        lblMainUnitSalePrice.Location = new Point(52, 27);
        lblMainUnitSalePrice.Name = "lblMainUnitSalePrice";
        lblMainUnitSalePrice.Size = new Size(111, 24);
        lblMainUnitSalePrice.TabIndex = 8;
        lblMainUnitSalePrice.Text = "سعر التجزئة";
        // 
        // numMainUnitSalePrice
        // 
        numMainUnitSalePrice.BackColor = Color.White;
        numMainUnitSalePrice.DecimalPlaces = 2;
        numMainUnitSalePrice.Location = new Point(36, 54);
        numMainUnitSalePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numMainUnitSalePrice.Name = "numMainUnitSalePrice";
        numMainUnitSalePrice.Size = new Size(127, 32);
        numMainUnitSalePrice.TabIndex = 2;
        // 
        // lblMainUnitWholesalePrice
        // 
        lblMainUnitWholesalePrice.AutoSize = true;
        lblMainUnitWholesalePrice.Location = new Point(482, 27);
        lblMainUnitWholesalePrice.Name = "lblMainUnitWholesalePrice";
        lblMainUnitWholesalePrice.Size = new Size(109, 24);
        lblMainUnitWholesalePrice.TabIndex = 11;
        lblMainUnitWholesalePrice.Text = "سعر الجملة";
        // 
        // numMainUnitWholesalePrice
        // 
        numMainUnitWholesalePrice.BackColor = Color.White;
        numMainUnitWholesalePrice.DecimalPlaces = 2;
        numMainUnitWholesalePrice.Location = new Point(466, 54);
        numMainUnitWholesalePrice.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
        numMainUnitWholesalePrice.Name = "numMainUnitWholesalePrice";
        numMainUnitWholesalePrice.Size = new Size(127, 32);
        numMainUnitWholesalePrice.TabIndex = 5;
        toolTip.SetToolTip(numMainUnitWholesalePrice, "سعر الجملة للوحدة الرئيسية (اختياري — يجب ألا يتجاوز سعر التجزئة)");
        // 
        // lblMainUnitBarcode
        // 
        lblMainUnitBarcode.AutoSize = true;
        lblMainUnitBarcode.Location = new Point(76, 98);
        lblMainUnitBarcode.Name = "lblMainUnitBarcode";
        lblMainUnitBarcode.Size = new Size(104, 24);
        lblMainUnitBarcode.TabIndex = 9;
        lblMainUnitBarcode.Text = "رقم الباركود";
        // 
        // txtMainUnitBarcode
        // 
        txtMainUnitBarcode.BackColor = Color.White;
        txtMainUnitBarcode.Location = new Point(36, 125);
        txtMainUnitBarcode.Name = "txtMainUnitBarcode";
        txtMainUnitBarcode.Size = new Size(180, 32);
        txtMainUnitBarcode.TabIndex = 4;
        txtMainUnitBarcode.KeyDown += txtMainUnitBarcode_KeyDown;
        // 
        // lblMainUnitMaxDiscount
        // 
        lblMainUnitMaxDiscount.AutoSize = true;
        lblMainUnitMaxDiscount.Location = new Point(444, 98);
        lblMainUnitMaxDiscount.Name = "lblMainUnitMaxDiscount";
        lblMainUnitMaxDiscount.Size = new Size(170, 24);
        lblMainUnitMaxDiscount.TabIndex = 10;
        lblMainUnitMaxDiscount.Text = "الخصم المسموح به";
        // 
        // numMainUnitMaxDiscount
        // 
        numMainUnitMaxDiscount.BackColor = Color.White;
        numMainUnitMaxDiscount.DecimalPlaces = 2;
        numMainUnitMaxDiscount.Location = new Point(466, 125);
        numMainUnitMaxDiscount.Name = "numMainUnitMaxDiscount";
        numMainUnitMaxDiscount.Size = new Size(127, 32);
        numMainUnitMaxDiscount.TabIndex = 3;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 250);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.RightToLeft = RightToLeft.Yes;
        gbToolbar.Size = new Size(1432, 83);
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
        flpToolbar.Controls.Add(btnReactivate);
        flpToolbar.Controls.Add(btnRefresh);
        flpToolbar.Controls.Add(btnManageUnits);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Margin = new Padding(0);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1420, 50);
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
        btnNew.Location = new Point(1283, 3);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.TabIndex = 16;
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
        btnSave.Location = new Point(1146, 3);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.TabIndex = 17;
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
        btnEdit.Location = new Point(1010, 3);
        btnEdit.MaximumSize = new Size(0, 35);
        btnEdit.MinimumSize = new Size(0, 35);
        btnEdit.Name = "btnEdit";
        btnEdit.Padding = new Padding(12, 0, 12, 0);
        btnEdit.TabIndex = 19;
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
        btnDelete.Location = new Point(881, 3);
        btnDelete.MaximumSize = new Size(0, 35);
        btnDelete.MinimumSize = new Size(0, 35);
        btnDelete.Name = "btnDelete";
        btnDelete.Padding = new Padding(12, 0, 12, 0);
        btnDelete.TabIndex = 18;
        btnDelete.Text = "🗑 حذف";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnReactivate
        // 
        btnReactivate.AutoSize = true;
        btnReactivate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnReactivate.BackColor = Color.FromArgb(23, 162, 184);
        btnReactivate.Enabled = false;
        btnReactivate.FlatStyle = FlatStyle.Flat;
        btnReactivate.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnReactivate.ForeColor = Color.White;
        btnReactivate.Location = new Point(690, 3);
        btnReactivate.MaximumSize = new Size(0, 35);
        btnReactivate.MinimumSize = new Size(0, 35);
        btnReactivate.Name = "btnReactivate";
        btnReactivate.Padding = new Padding(12, 0, 12, 0);
        btnReactivate.TabIndex = 23;
        btnReactivate.Text = "↺ إعادة تنشيط";
        toolTip.SetToolTip(btnReactivate, "إعادة تنشيط السجل المعطّل");
        btnReactivate.UseVisualStyleBackColor = false;
        btnReactivate.Click += btnReactivate_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.AutoSize = true;
        btnRefresh.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnRefresh.BackColor = Color.FromArgb(23, 162, 184);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(546, 3);
        btnRefresh.MaximumSize = new Size(0, 35);
        btnRefresh.MinimumSize = new Size(0, 35);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Padding = new Padding(12, 0, 12, 0);
        btnRefresh.TabIndex = 21;
        btnRefresh.Text = "🔄 تحديث";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnManageUnits
        // 
        btnManageUnits.AutoSize = true;
        btnManageUnits.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnManageUnits.BackColor = Color.FromArgb(23, 162, 184);
        btnManageUnits.FlatStyle = FlatStyle.Flat;
        btnManageUnits.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnManageUnits.ForeColor = Color.White;
        btnManageUnits.Location = new Point(301, 3);
        btnManageUnits.MaximumSize = new Size(0, 35);
        btnManageUnits.MinimumSize = new Size(0, 35);
        btnManageUnits.Name = "btnManageUnits";
        btnManageUnits.Padding = new Padding(12, 0, 12, 0);
        btnManageUnits.TabIndex = 20;
        btnManageUnits.Text = "📦 الوحدات والأسعار";
        btnManageUnits.UseVisualStyleBackColor = false;
        btnManageUnits.Click += btnManageUnits_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(173, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.TabIndex = 22;
        btnClose.TabStop = false;
        btnClose.Text = "🚪 خروج";
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // pnlGrid
        // 
        pnlGrid.Controls.Add(dgvProducts);
        pnlGrid.Dock = DockStyle.Fill;
        pnlGrid.Location = new Point(0, 445);
        pnlGrid.Name = "pnlGrid";
        pnlGrid.Padding = new Padding(0, 10, 0, 0);
        pnlGrid.Size = new Size(1432, 269);
        pnlGrid.TabIndex = 4;
        // 
        // dgvProducts
        // 
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
        dgvProducts.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvProducts.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.SelectionForeColor = Color.White;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvProducts.DefaultCellStyle = dataGridViewCellStyle6;
        dgvProducts.Dock = DockStyle.Fill;
        dgvProducts.EnableHeadersVisualStyles = false;
        dgvProducts.GridColor = Color.FromArgb(205, 225, 205);
        dgvProducts.Location = new Point(0, 10);
        dgvProducts.MultiSelect = false;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.ReadOnly = true;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.RowHeadersWidth = 62;
        dgvProducts.RowTemplate.Height = 32;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.Size = new Size(1432, 259);
        dgvProducts.TabIndex = 0;
        dgvProducts.CellClick += dgvProducts_CellClick;
        // 
        // pnlFilters
        // 
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 333);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1432, 112);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.Controls.Add(lblSearch);
        gbFilter.Controls.Add(chkShowInactive);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Controls.Add(txtSearch);
        gbFilter.Controls.Add(chkOnlyOutOfStock);
        gbFilter.Controls.Add(chkOnlyLowStock);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1280, 104);
        gbFilter.TabIndex = 22;
        gbFilter.TabStop = false;
        gbFilter.Text = "محرك البحث";
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(1176, 40);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(56, 24);
        lblSearch.TabIndex = 1;
        lblSearch.Text = "بحث:";
        // 
        // chkShowInactive
        // 
        chkShowInactive.AutoSize = true;
        chkShowInactive.FlatStyle = FlatStyle.Flat;
        chkShowInactive.Location = new Point(688, 38);
        chkShowInactive.Name = "chkShowInactive";
        chkShowInactive.Size = new Size(166, 28);
        chkShowInactive.TabIndex = 21;
        chkShowInactive.Text = "عرض غير النشط";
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
        btnClearFilters.Location = new Point(160, 34);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.TabIndex = 26;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح كل أدوات التصفية (Esc) — لا يعيد تحميل البيانات");
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.White;
        txtSearch.Location = new Point(870, 36);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "اكتب قيمة التصفية...";
        txtSearch.Size = new Size(300, 32);
        txtSearch.TabIndex = 20;
        txtSearch.TextChanged += txtSearch_TextChanged;
        txtSearch.KeyDown += txtSearch_KeyDown;
        txtSearch.KeyPress += txtSearch_KeyPress;
        // 
        // chkOnlyOutOfStock
        // 
        chkOnlyOutOfStock.AutoSize = true;
        chkOnlyOutOfStock.FlatStyle = FlatStyle.Flat;
        chkOnlyOutOfStock.Location = new Point(370, 38);
        chkOnlyOutOfStock.Name = "chkOnlyOutOfStock";
        chkOnlyOutOfStock.Size = new Size(112, 28);
        chkOnlyOutOfStock.TabIndex = 23;
        chkOnlyOutOfStock.Text = "النافد فقط";
        chkOnlyOutOfStock.CheckedChanged += chkOnlyOutOfStock_CheckedChanged;
        // 
        // chkOnlyLowStock
        // 
        chkOnlyLowStock.AutoSize = true;
        chkOnlyLowStock.FlatStyle = FlatStyle.Flat;
        chkOnlyLowStock.Location = new Point(510, 38);
        chkOnlyLowStock.Name = "chkOnlyLowStock";
        chkOnlyLowStock.Size = new Size(157, 28);
        chkOnlyLowStock.TabIndex = 24;
        chkOnlyLowStock.Text = "تحت حد الطلب";
        chkOnlyLowStock.CheckedChanged += chkOnlyLowStock_CheckedChanged;
        // 
        // btnToggleFilters
        // 
        btnToggleFilters.BackColor = Color.FromArgb(248, 249, 250);
        btnToggleFilters.Cursor = Cursors.Hand;
        btnToggleFilters.Dock = DockStyle.Left;
        btnToggleFilters.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
        btnToggleFilters.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 240, 240);
        btnToggleFilters.FlatStyle = FlatStyle.Popup;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = Color.FromArgb(14, 82, 52);
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 104);
        btnToggleFilters.TabIndex = 25;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 714);
        pnlSummary.Margin = new Padding(0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1432, 32);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1432, 32);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المعروض: 0 من 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // errorProvider
        // 
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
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
        tlpRoot.Size = new Size(1432, 746);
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
        pnlContent.Size = new Size(1432, 746);
        pnlContent.TabIndex = 0;
        // 
        // frmCRUDCProductMaster
        // 
        AutoScaleDimensions = new SizeF(11F, 24F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1432, 746);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmCRUDCProductMaster";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterParent;
        Text = "دليل الأصناف";
        Load += frmProductMaster_Load;
        cmsRows.ResumeLayout(false);
        pnlFields.ResumeLayout(false);
        pnlFields.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numReorderLevel).EndInit();
        ((System.ComponentModel.ISupportInitialize)numExpiryAlertDays).EndInit();
        grpMainUnit.ResumeLayout(false);
        grpMainUnit.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMainUnitCostPrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitSalePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitWholesalePrice).EndInit();
        ((System.ComponentModel.ISupportInitialize)numMainUnitMaxDiscount).EndInit();
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        pnlGrid.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        pnlSummary.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);

    }

    private System.Windows.Forms.Label lblMode;
    private System.Windows.Forms.Panel pnlFields;
    private System.Windows.Forms.Label lblCode;
    private System.Windows.Forms.TextBox txtCode;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblNameReq;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblForeignName;
    private System.Windows.Forms.TextBox txtForeignName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.Label lblCategoryReq;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Button btnAddCategory;
    private System.Windows.Forms.Label lblReorderLevel;
    private System.Windows.Forms.NumericUpDown numReorderLevel;
    private System.Windows.Forms.Label lblTrackExpiry;
    private System.Windows.Forms.ComboBox cmbTrackExpiry;
    private System.Windows.Forms.Label lblExpiryDays;
    private System.Windows.Forms.NumericUpDown numExpiryAlertDays;
    private System.Windows.Forms.Label lblLocation;
    private System.Windows.Forms.TextBox txtLocationInStore;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.TextBox txtNotes;
    
    // Main Unit Group
    private System.Windows.Forms.GroupBox grpMainUnit;
    private System.Windows.Forms.Label lblMainUnit;
    private System.Windows.Forms.Label lblMainUnitReq;
    private System.Windows.Forms.ComboBox cmbMainUnit;
    private System.Windows.Forms.Label lblMainUnitCostPrice;
    private System.Windows.Forms.NumericUpDown numMainUnitCostPrice;
    private System.Windows.Forms.Label lblMainUnitSalePrice;
    private System.Windows.Forms.NumericUpDown numMainUnitSalePrice;
    private System.Windows.Forms.Label lblMainUnitWholesalePrice;
    private System.Windows.Forms.NumericUpDown numMainUnitWholesalePrice;
    private System.Windows.Forms.Label lblMainUnitBarcode;
    private System.Windows.Forms.TextBox txtMainUnitBarcode;
    private System.Windows.Forms.Label lblMainUnitMaxDiscount;
    private System.Windows.Forms.NumericUpDown numMainUnitMaxDiscount;

    private System.Windows.Forms.GroupBox gbToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpToolbar;
    private System.Windows.Forms.Button btnNew;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnReactivate;
    private System.Windows.Forms.Button btnManageUnits;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Panel pnlGrid;
    private System.Windows.Forms.DataGridView dgvProducts;
    private System.Windows.Forms.ContextMenuStrip cmsRows;
    private System.Windows.Forms.ToolStripMenuItem cmsEdit;
    private System.Windows.Forms.ToolStripMenuItem cmsDelete;
    private System.Windows.Forms.ToolStripMenuItem cmsReactivate;
    private System.Windows.Forms.ToolStripSeparator cmsSeparator;
    private System.Windows.Forms.ToolStripMenuItem cmsRefresh;
    private System.Windows.Forms.Panel pnlFilters;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Button btnRefresh;
    private System.Windows.Forms.Label lblSearch;
    private System.Windows.Forms.CheckBox chkShowInactive;
    private System.Windows.Forms.CheckBox chkOnlyOutOfStock;
    private System.Windows.Forms.CheckBox chkOnlyLowStock;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblSummary;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private GroupBox gbFilter;
    private Button btnToggleFilters;
    private Button btnClearFilters;

    // حاوية توسيط المحتوى
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
