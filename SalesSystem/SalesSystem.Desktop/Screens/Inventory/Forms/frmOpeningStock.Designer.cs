namespace SalesSystem.Desktop.Screens.Inventory.Forms;

partial class frmOpeningStock
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _scope?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        errorProvider = new ErrorProvider(components);
        tooltip = new ToolTip(components);
        btnNew = new Button();
        btnSave = new Button();
        btnClose = new Button();
        cmbWarehouse = new ComboBox();
        chkDefaultWarehouse = new CheckBox();
        dtpDate = new DateTimePicker();
        txtBarcode = new TextBox();
        btnPickProduct = new Button();
        lblProductName = new Label();
        cmbUnit = new ComboBox();
        txtQuantity = new TextBox();
        cmbUnitCost = new ComboBox();
        lblLineTotal = new Label();
        dtpExpiry = new DateTimePicker();
        btnAddLine = new Button();
        btnCancelLine = new Button();
        dgvLines = new DataGridView();
        cmsLines = new ContextMenuStrip(components);
        miEditLine = new ToolStripMenuItem();
        miRemoveLine = new ToolStripMenuItem();
        miPickProduct = new ToolStripMenuItem();
        txtTotalCost = new TextBox();
        lblTafqitValue = new Label();
        cmbExpiryChoice = new ComboBox();
        lblExpiryCaption = new Label();
        lblExpiryChoiceCaption = new Label();
        liveTip = new ToolTip(components);
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        gbInfo = new GroupBox();
        lblWarehouseReq = new Label();
        lblWarehouse = new Label();
        lblDate = new Label();
        gbEntry = new GroupBox();
        pnlEntry = new Panel();
        lblBarcodeLabel = new Label();
        lblProductLabel = new Label();
        lblUnitLabel = new Label();
        lblQtyLabel = new Label();
        lblCostLabel = new Label();
        lblLineTotalHeaderLabel = new Label();
        gbItems = new GroupBox();
        lblProductsHeader = new Label();
        gbTotals = new GroupBox();
        lblItemCountCaption = new Label();
        lblItemCountValue = new Label();
        lblTotalQtyCaption = new Label();
        lblTotalQtyValue = new Label();
        lblTotalCostCaption = new Label();
        lblTafqitLabel = new Label();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvLines).BeginInit();
        cmsLines.SuspendLayout();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        gbInfo.SuspendLayout();
        gbEntry.SuspendLayout();
        pnlEntry.SuspendLayout();
        gbItems.SuspendLayout();
        gbTotals.SuspendLayout();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // tooltip
        // 
        tooltip.AutoPopDelay = 6000;
        tooltip.InitialDelay = 300;
        tooltip.ReshowDelay = 100;
        // 
        // btnNew
        // 
        btnNew.AutoSize = true;
        btnNew.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnNew.BackColor = Color.FromArgb(13, 110, 253);
        btnNew.Cursor = Cursors.Hand;
        btnNew.FlatAppearance.BorderSize = 0;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(1522, 8);
        btnNew.Margin = new Padding(6, 4, 6, 4);
        btnNew.MaximumSize = new Size(0, 35);
        btnNew.MinimumSize = new Size(0, 35);
        btnNew.Name = "btnNew";
        btnNew.Padding = new Padding(12, 0, 12, 0);
        btnNew.Size = new Size(169, 35);
        btnNew.TabIndex = 0;
        btnNew.Text = "🆕 جديد (F2)";
        tooltip.SetToolTip(btnNew, "بدء مستند بضاعة أول المدة جديد (F2)");
        btnNew.UseVisualStyleBackColor = false;
        btnNew.Click += btnNew_Click;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(25, 135, 84);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(1271, 8);
        btnSave.Margin = new Padding(6, 4, 6, 4);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(239, 35);
        btnSave.TabIndex = 1;
        btnSave.Text = "✅ حفظ وترحيل (F4)";
        tooltip.SetToolTip(btnSave, "حفظ وترحيل الأرصدة الافتتاحية ثم بدء مستند جديد (F4)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.Cursor = Cursors.Hand;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(1073, 8);
        btnClose.Margin = new Padding(6, 4, 6, 4);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(186, 35);
        btnClose.TabIndex = 2;
        btnClose.Text = "✖ إغلاق (Esc)";
        tooltip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // cmbWarehouse
        // 
        cmbWarehouse.BackColor = Color.White;
        cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbWarehouse.FlatStyle = FlatStyle.Flat;
        cmbWarehouse.Font = new Font("Tahoma", 10F);
        cmbWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
        cmbWarehouse.FormattingEnabled = true;
        cmbWarehouse.Location = new Point(1190, 26);
        cmbWarehouse.Name = "cmbWarehouse";
        cmbWarehouse.Size = new Size(240, 32);
        cmbWarehouse.TabIndex = 0;
        tooltip.SetToolTip(cmbWarehouse, "المخزن الذي تُضاف إليه الأرصدة الافتتاحية");
        // 
        // chkDefaultWarehouse
        // 
        chkDefaultWarehouse.AutoSize = true;
        chkDefaultWarehouse.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultWarehouse.Cursor = Cursors.Hand;
        chkDefaultWarehouse.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultWarehouse.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultWarehouse.Location = new Point(1310, 58);
        chkDefaultWarehouse.Name = "chkDefaultWarehouse";
        chkDefaultWarehouse.Size = new Size(112, 26);
        chkDefaultWarehouse.TabIndex = 4;
        chkDefaultWarehouse.Text = "افتراضي";
        tooltip.SetToolTip(chkDefaultWarehouse, "استخدام المخزن الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultWarehouse.UseVisualStyleBackColor = false;
        // 
        // dtpDate
        // 
        dtpDate.BackColor = Color.White;
        dtpDate.CustomFormat = "yyyy/MM/dd";
        dtpDate.Enabled = false;
        dtpDate.Font = new Font("Tahoma", 10F);
        dtpDate.Format = DateTimePickerFormat.Custom;
        dtpDate.Location = new Point(840, 26);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(230, 32);
        dtpDate.TabIndex = 2;
        tooltip.SetToolTip(dtpDate, "تاريخ الترحيل يُسجَّل تلقائياً بتاريخ اليوم");
        // 
        // txtBarcode
        // 
        txtBarcode.BackColor = Color.White;
        txtBarcode.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        txtBarcode.ForeColor = Color.FromArgb(33, 37, 41);
        txtBarcode.Location = new Point(1368, 29);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.Size = new Size(270, 34);
        txtBarcode.TabIndex = 6;
        txtBarcode.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtBarcode, "امسح باركود وحدة الصنف أو اكتبه ثم Enter — وEnter على حقل فارغ يفتح منتقي الأصناف");
        // 
        // btnPickProduct
        // 
        btnPickProduct.AutoSize = true;
        btnPickProduct.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPickProduct.BackColor = Color.FromArgb(23, 162, 184);
        btnPickProduct.Cursor = Cursors.Hand;
        btnPickProduct.FlatAppearance.BorderSize = 0;
        btnPickProduct.FlatStyle = FlatStyle.Flat;
        btnPickProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickProduct.ForeColor = Color.White;
        btnPickProduct.Location = new Point(1136, 29);
        btnPickProduct.MaximumSize = new Size(0, 35);
        btnPickProduct.MinimumSize = new Size(0, 35);
        btnPickProduct.Name = "btnPickProduct";
        btnPickProduct.Padding = new Padding(12, 0, 12, 0);
        btnPickProduct.Size = new Size(226, 35);
        btnPickProduct.TabIndex = 7;
        btnPickProduct.Text = "✅ اختيار منتج (F4)";
        tooltip.SetToolTip(btnPickProduct, "فتح قائمة الأصناف واختيار صنف (F4)");
        btnPickProduct.UseVisualStyleBackColor = false;
        btnPickProduct.Click += btnPickProduct_Click;
        // 
        // lblProductName
        // 
        lblProductName.BackColor = Color.White;
        lblProductName.BorderStyle = BorderStyle.FixedSingle;
        lblProductName.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        lblProductName.ForeColor = Color.FromArgb(33, 37, 41);
        lblProductName.Location = new Point(890, 31);
        lblProductName.Name = "lblProductName";
        lblProductName.Size = new Size(240, 34);
        lblProductName.TabIndex = 8;
        lblProductName.TextAlign = ContentAlignment.MiddleCenter;
        tooltip.SetToolTip(lblProductName, "اسم الصنف المحدد — للعرض فقط");
        // 
        // cmbUnit
        // 
        cmbUnit.BackColor = Color.White;
        cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUnit.FlatStyle = FlatStyle.Flat;
        cmbUnit.Font = new Font("Tahoma", 10F);
        cmbUnit.ForeColor = Color.FromArgb(33, 37, 41);
        cmbUnit.FormattingEnabled = true;
        cmbUnit.Location = new Point(780, 32);
        cmbUnit.Name = "cmbUnit";
        cmbUnit.Size = new Size(100, 32);
        cmbUnit.TabIndex = 9;
        tooltip.SetToolTip(cmbUnit, "وحدة القياس التي تُدخل بها الكمية والتكلفة");
        // 
        // txtQuantity
        // 
        txtQuantity.BackColor = Color.White;
        txtQuantity.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        txtQuantity.ForeColor = Color.FromArgb(33, 37, 41);
        txtQuantity.Location = new Point(670, 31);
        txtQuantity.Name = "txtQuantity";
        txtQuantity.Size = new Size(100, 34);
        txtQuantity.TabIndex = 10;
        txtQuantity.Text = "1";
        txtQuantity.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtQuantity, "الكمية الافتتاحية بالوحدة المختارة");
        // 
        // cmbUnitCost
        // 
        cmbUnitCost.BackColor = Color.White;
        cmbUnitCost.FlatStyle = FlatStyle.Flat;
        cmbUnitCost.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        cmbUnitCost.ForeColor = Color.FromArgb(33, 37, 41);
        cmbUnitCost.FormattingEnabled = true;
        cmbUnitCost.Location = new Point(550, 31);
        cmbUnitCost.Name = "cmbUnitCost";
        cmbUnitCost.Size = new Size(110, 35);
        cmbUnitCost.TabIndex = 11;
        tooltip.SetToolTip(cmbUnitCost, "تكلفة الوحدة — اختر من القائمة أو اكتب الرقم");
        // 
        // lblLineTotal
        // 
        lblLineTotal.BackColor = Color.White;
        lblLineTotal.BorderStyle = BorderStyle.FixedSingle;
        lblLineTotal.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        lblLineTotal.ForeColor = Color.FromArgb(33, 37, 41);
        lblLineTotal.Location = new Point(410, 31);
        lblLineTotal.Name = "lblLineTotal";
        lblLineTotal.Size = new Size(130, 34);
        lblLineTotal.TabIndex = 12;
        lblLineTotal.Text = "0.00";
        lblLineTotal.TextAlign = ContentAlignment.MiddleCenter;
        tooltip.SetToolTip(lblLineTotal, "الكمية × تكلفة الوحدة");
        // 
        // dtpExpiry
        // 
        dtpExpiry.BackColor = Color.White;
        dtpExpiry.CalendarMonthBackground = Color.White;
        dtpExpiry.Enabled = false;
        dtpExpiry.Font = new Font("Tahoma", 10F);
        dtpExpiry.Format = DateTimePickerFormat.Short;
        dtpExpiry.Location = new Point(550, 95);
        dtpExpiry.Name = "dtpExpiry";
        dtpExpiry.RightToLeft = RightToLeft.Yes;
        dtpExpiry.Size = new Size(236, 32);
        dtpExpiry.TabIndex = 16;
        tooltip.SetToolTip(dtpExpiry, "تاريخ انتهاء صلاحية دفعة هذا الصنف — يُفعَّل عند اختيار «نعم»");
        // 
        // btnAddLine
        // 
        btnAddLine.AutoSize = true;
        btnAddLine.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnAddLine.BackColor = Color.FromArgb(25, 135, 84);
        btnAddLine.Cursor = Cursors.Hand;
        btnAddLine.FlatAppearance.BorderSize = 0;
        btnAddLine.FlatStyle = FlatStyle.Flat;
        btnAddLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnAddLine.ForeColor = Color.White;
        btnAddLine.Location = new Point(205, 30);
        btnAddLine.MaximumSize = new Size(0, 35);
        btnAddLine.MinimumSize = new Size(0, 35);
        btnAddLine.Name = "btnAddLine";
        btnAddLine.Padding = new Padding(12, 0, 12, 0);
        btnAddLine.Size = new Size(199, 35);
        btnAddLine.TabIndex = 13;
        btnAddLine.Text = "➕ إضافة السطر";
        tooltip.SetToolTip(btnAddLine, "إضافة السطر إلى المستند (Enter في آخر حقل يفعل نفس الشيء)");
        btnAddLine.UseVisualStyleBackColor = false;
        btnAddLine.Click += btnAddLine_Click;
        // 
        // btnCancelLine
        // 
        btnCancelLine.AutoSize = true;
        btnCancelLine.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnCancelLine.BackColor = Color.FromArgb(108, 117, 125);
        btnCancelLine.Cursor = Cursors.Hand;
        btnCancelLine.Enabled = false;
        btnCancelLine.FlatAppearance.BorderSize = 0;
        btnCancelLine.FlatStyle = FlatStyle.Flat;
        btnCancelLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnCancelLine.ForeColor = Color.White;
        btnCancelLine.Location = new Point(16, 30);
        btnCancelLine.MaximumSize = new Size(0, 35);
        btnCancelLine.MinimumSize = new Size(0, 35);
        btnCancelLine.Name = "btnCancelLine";
        btnCancelLine.Padding = new Padding(12, 0, 12, 0);
        btnCancelLine.Size = new Size(183, 35);
        btnCancelLine.TabIndex = 14;
        btnCancelLine.Text = "✖ إلغاء السطر";
        tooltip.SetToolTip(btnCancelLine, "إلغاء تعديل السطر وإفراغ لوحة الإدخال (Esc)");
        btnCancelLine.UseVisualStyleBackColor = false;
        btnCancelLine.Click += btnCancelLine_Click;
        // 
        // dgvLines
        // 
        dgvLines.AllowUserToAddRows = false;
        dgvLines.AllowUserToDeleteRows = false;
        dgvLines.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvLines.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvLines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvLines.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvLines.BorderStyle = BorderStyle.None;
        dgvLines.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvLines.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvLines.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvLines.ColumnHeadersHeight = 45;
        dgvLines.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvLines.ContextMenuStrip = cmsLines;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvLines.DefaultCellStyle = dataGridViewCellStyle3;
        dgvLines.Dock = DockStyle.Fill;
        dgvLines.EnableHeadersVisualStyles = false;
        dgvLines.GridColor = Color.FromArgb(205, 225, 205);
        dgvLines.Location = new Point(3, 54);
        dgvLines.MultiSelect = false;
        dgvLines.Name = "dgvLines";
        dgvLines.ReadOnly = true;
        dgvLines.RowHeadersVisible = false;
        dgvLines.RowHeadersWidth = 62;
        dgvLines.RowTemplate.Height = 32;
        dgvLines.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLines.Size = new Size(1709, 275);
        dgvLines.TabIndex = 1;
        tooltip.SetToolTip(dgvLines, "أسطر المستند — نقرة مزدوجة على سطر تحمّله في لوحة الإدخال للتعديل");
        dgvLines.CellDoubleClick += dgvLines_CellDoubleClick;
        // 
        // cmsLines
        // 
        cmsLines.Font = new Font("Tahoma", 10F);
        cmsLines.ImageScalingSize = new Size(24, 24);
        cmsLines.Items.AddRange(new ToolStripItem[] { miEditLine, miRemoveLine, miPickProduct });
        cmsLines.Name = "cmsLines";
        cmsLines.RightToLeft = RightToLeft.Yes;
        cmsLines.Size = new Size(242, 94);
        // 
        // miEditLine
        // 
        miEditLine.Name = "miEditLine";
        miEditLine.Size = new Size(241, 30);
        miEditLine.Text = "✏️ تعديل السطر";
        miEditLine.Click += miEditLine_Click;
        // 
        // miRemoveLine
        // 
        miRemoveLine.Name = "miRemoveLine";
        miRemoveLine.Size = new Size(241, 30);
        miRemoveLine.Text = "🗑 حذف السطر";
        miRemoveLine.Click += miRemoveLine_Click;
        // 
        // miPickProduct
        // 
        miPickProduct.Name = "miPickProduct";
        miPickProduct.Size = new Size(241, 30);
        miPickProduct.Text = "✅ اختيار منتج (F4)";
        miPickProduct.Click += miPickProduct_Click;
        // 
        // txtTotalCost
        // 
        txtTotalCost.BackColor = Color.White;
        txtTotalCost.Font = new Font("Tahoma", 11F, FontStyle.Bold);
        txtTotalCost.ForeColor = Color.FromArgb(33, 37, 41);
        txtTotalCost.Location = new Point(670, 26);
        txtTotalCost.Name = "txtTotalCost";
        txtTotalCost.ReadOnly = true;
        txtTotalCost.Size = new Size(190, 34);
        txtTotalCost.TabIndex = 5;
        txtTotalCost.TabStop = false;
        txtTotalCost.Text = "0.00";
        txtTotalCost.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtTotalCost, "إجمالي تكلفة المستند (اقترب بالمؤشر لعرض التفقيط)");
        // 
        // lblTafqitValue
        // 
        lblTafqitValue.BackColor = Color.White;
        lblTafqitValue.BorderStyle = BorderStyle.FixedSingle;
        lblTafqitValue.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblTafqitValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblTafqitValue.Location = new Point(150, 20);
        lblTafqitValue.Name = "lblTafqitValue";
        lblTafqitValue.Padding = new Padding(4);
        lblTafqitValue.Size = new Size(420, 56);
        lblTafqitValue.TabIndex = 7;
        lblTafqitValue.TextAlign = ContentAlignment.MiddleRight;
        tooltip.SetToolTip(lblTafqitValue, "إجمالي تكلفة المستند كتابةً (تفقيط)");
        // 
        // cmbExpiryChoice
        // 
        cmbExpiryChoice.BackColor = Color.White;
        cmbExpiryChoice.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbExpiryChoice.FlatStyle = FlatStyle.Flat;
        cmbExpiryChoice.Font = new Font("Tahoma", 10F);
        cmbExpiryChoice.ForeColor = Color.FromArgb(33, 37, 41);
        cmbExpiryChoice.FormattingEnabled = true;
        cmbExpiryChoice.Items.AddRange(new object[] { "نعم", "لا" });
        cmbExpiryChoice.Location = new Point(820, 95);
        cmbExpiryChoice.Name = "cmbExpiryChoice";
        cmbExpiryChoice.RightToLeft = RightToLeft.Yes;
        cmbExpiryChoice.Size = new Size(130, 32);
        cmbExpiryChoice.TabIndex = 15;
        tooltip.SetToolTip(cmbExpiryChoice, "اختر «نعم» لتفعيل تاريخ الانتهاء واختيار التاريخ، أو «لا» إذا لم يكن للصنف تاريخ انتهاء");
        // 
        // lblExpiryCaption
        // 
        lblExpiryCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblExpiryCaption.ForeColor = Color.FromArgb(108, 117, 125);
        lblExpiryCaption.Location = new Point(593, 70);
        lblExpiryCaption.Name = "lblExpiryCaption";
        lblExpiryCaption.Size = new Size(150, 22);
        lblExpiryCaption.TabIndex = 6;
        lblExpiryCaption.Text = "تاريخ الانتهاء:";
        lblExpiryCaption.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblExpiryChoiceCaption
        // 
        lblExpiryChoiceCaption.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblExpiryChoiceCaption.ForeColor = Color.FromArgb(108, 117, 125);
        lblExpiryChoiceCaption.Location = new Point(810, 70);
        lblExpiryChoiceCaption.Name = "lblExpiryChoiceCaption";
        lblExpiryChoiceCaption.Size = new Size(150, 22);
        lblExpiryChoiceCaption.TabIndex = 7;
        lblExpiryChoiceCaption.Text = "هل ينتهي؟";
        lblExpiryChoiceCaption.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // liveTip
        // 
        liveTip.AutoPopDelay = 4000;
        liveTip.InitialDelay = 200;
        liveTip.ReshowDelay = 100;
        liveTip.ShowAlways = true;
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.FlatStyle = FlatStyle.Flat;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1715, 42);
        lblMode.TabIndex = 0;
        lblMode.Text = "بضاعة أول المدة";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 42);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Size = new Size(1715, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر المستند";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnNew);
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(3, 28);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 4, 6, 4);
        flpToolbar.Size = new Size(1709, 52);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // gbInfo
        // 
        gbInfo.BackColor = Color.FromArgb(170, 220, 170);
        gbInfo.Controls.Add(cmbWarehouse);
        gbInfo.Controls.Add(chkDefaultWarehouse);
        gbInfo.Controls.Add(lblWarehouseReq);
        gbInfo.Controls.Add(lblWarehouse);
        gbInfo.Controls.Add(dtpDate);
        gbInfo.Controls.Add(lblDate);
        gbInfo.Dock = DockStyle.Top;
        gbInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbInfo.ForeColor = Color.FromArgb(33, 37, 41);
        gbInfo.Location = new Point(0, 125);
        gbInfo.Name = "gbInfo";
        gbInfo.Size = new Size(1715, 86);
        gbInfo.TabIndex = 2;
        gbInfo.TabStop = false;
        gbInfo.Text = "بيانات المستند";
        // 
        // lblWarehouseReq
        // 
        lblWarehouseReq.AutoSize = true;
        lblWarehouseReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblWarehouseReq.ForeColor = Color.Red;
        lblWarehouseReq.Location = new Point(1449, 34);
        lblWarehouseReq.Name = "lblWarehouseReq";
        lblWarehouseReq.Size = new Size(23, 24);
        lblWarehouseReq.TabIndex = 20;
        lblWarehouseReq.Text = "*";
        // 
        // lblWarehouse
        // 
        lblWarehouse.Font = new Font("Tahoma", 10F);
        lblWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
        lblWarehouse.Location = new Point(1440, 30);
        lblWarehouse.Name = "lblWarehouse";
        lblWarehouse.Size = new Size(110, 24);
        lblWarehouse.TabIndex = 1;
        lblWarehouse.Text = "المخزن:";
        lblWarehouse.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Tahoma", 10F);
        lblDate.ForeColor = Color.FromArgb(33, 37, 41);
        lblDate.Location = new Point(1080, 30);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(68, 24);
        lblDate.TabIndex = 3;
        lblDate.Text = "التاريخ:";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // gbEntry
        // 
        gbEntry.BackColor = Color.FromArgb(170, 220, 170);
        gbEntry.Controls.Add(pnlEntry);
        gbEntry.Dock = DockStyle.Top;
        gbEntry.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbEntry.ForeColor = Color.FromArgb(33, 37, 41);
        gbEntry.Location = new Point(0, 211);
        gbEntry.Name = "gbEntry";
        gbEntry.Size = new Size(1715, 161);
        gbEntry.TabIndex = 3;
        gbEntry.TabStop = false;
        gbEntry.Text = "إدخال صنف";
        // 
        // pnlEntry
        // 
        pnlEntry.BackColor = Color.FromArgb(170, 220, 170);
        pnlEntry.BorderStyle = BorderStyle.FixedSingle;
        pnlEntry.Controls.Add(lblBarcodeLabel);
        pnlEntry.Controls.Add(lblProductLabel);
        pnlEntry.Controls.Add(lblUnitLabel);
        pnlEntry.Controls.Add(lblQtyLabel);
        pnlEntry.Controls.Add(lblCostLabel);
        pnlEntry.Controls.Add(lblLineTotalHeaderLabel);
        pnlEntry.Controls.Add(lblExpiryCaption);
        pnlEntry.Controls.Add(lblExpiryChoiceCaption);
        pnlEntry.Controls.Add(cmbExpiryChoice);
        pnlEntry.Controls.Add(txtBarcode);
        pnlEntry.Controls.Add(btnPickProduct);
        pnlEntry.Controls.Add(lblProductName);
        pnlEntry.Controls.Add(cmbUnit);
        pnlEntry.Controls.Add(txtQuantity);
        pnlEntry.Controls.Add(cmbUnitCost);
        pnlEntry.Controls.Add(lblLineTotal);
        pnlEntry.Controls.Add(dtpExpiry);
        pnlEntry.Controls.Add(btnAddLine);
        pnlEntry.Controls.Add(btnCancelLine);
        pnlEntry.Dock = DockStyle.Fill;
        pnlEntry.Location = new Point(3, 28);
        pnlEntry.Name = "pnlEntry";
        pnlEntry.Size = new Size(1709, 130);
        pnlEntry.TabIndex = 0;
        // 
        // lblBarcodeLabel
        // 
        lblBarcodeLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblBarcodeLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblBarcodeLabel.Location = new Point(1368, 4);
        lblBarcodeLabel.Name = "lblBarcodeLabel";
        lblBarcodeLabel.Size = new Size(270, 22);
        lblBarcodeLabel.TabIndex = 0;
        lblBarcodeLabel.Text = "باركود الوحدة";
        lblBarcodeLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblProductLabel
        // 
        lblProductLabel.BorderStyle = BorderStyle.FixedSingle;
        lblProductLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblProductLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblProductLabel.Location = new Point(890, 6);
        lblProductLabel.Name = "lblProductLabel";
        lblProductLabel.Size = new Size(472, 22);
        lblProductLabel.TabIndex = 1;
        lblProductLabel.Text = "الصنف";
        lblProductLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUnitLabel
        // 
        lblUnitLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblUnitLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblUnitLabel.Location = new Point(780, 6);
        lblUnitLabel.Name = "lblUnitLabel";
        lblUnitLabel.Size = new Size(100, 22);
        lblUnitLabel.TabIndex = 2;
        lblUnitLabel.Text = "الوحدة";
        lblUnitLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblQtyLabel
        // 
        lblQtyLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblQtyLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblQtyLabel.Location = new Point(670, 6);
        lblQtyLabel.Name = "lblQtyLabel";
        lblQtyLabel.Size = new Size(100, 22);
        lblQtyLabel.TabIndex = 3;
        lblQtyLabel.Text = "الكمية";
        lblQtyLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblCostLabel
        // 
        lblCostLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblCostLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblCostLabel.Location = new Point(550, 6);
        lblCostLabel.Name = "lblCostLabel";
        lblCostLabel.Size = new Size(110, 22);
        lblCostLabel.TabIndex = 4;
        lblCostLabel.Text = "تكلفة الوحدة";
        lblCostLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblLineTotalHeaderLabel
        // 
        lblLineTotalHeaderLabel.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblLineTotalHeaderLabel.ForeColor = Color.FromArgb(108, 117, 125);
        lblLineTotalHeaderLabel.Location = new Point(410, 6);
        lblLineTotalHeaderLabel.Name = "lblLineTotalHeaderLabel";
        lblLineTotalHeaderLabel.Size = new Size(130, 22);
        lblLineTotalHeaderLabel.TabIndex = 5;
        lblLineTotalHeaderLabel.Text = "إجمالي السطر";
        lblLineTotalHeaderLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbItems
        // 
        gbItems.BackColor = Color.FromArgb(170, 220, 170);
        gbItems.Controls.Add(dgvLines);
        gbItems.Controls.Add(lblProductsHeader);
        gbItems.Dock = DockStyle.Fill;
        gbItems.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbItems.ForeColor = Color.FromArgb(33, 37, 41);
        gbItems.Location = new Point(0, 372);
        gbItems.Name = "gbItems";
        gbItems.Size = new Size(1715, 332);
        gbItems.TabIndex = 4;
        gbItems.TabStop = false;
        gbItems.Text = "الأصناف";
        // 
        // lblProductsHeader
        // 
        lblProductsHeader.Dock = DockStyle.Top;
        lblProductsHeader.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        lblProductsHeader.ForeColor = Color.FromArgb(33, 37, 41);
        lblProductsHeader.Location = new Point(3, 28);
        lblProductsHeader.Name = "lblProductsHeader";
        lblProductsHeader.Size = new Size(1709, 26);
        lblProductsHeader.TabIndex = 0;
        lblProductsHeader.Text = "امسح الباركود أو اختر صنفاً (F4) ثم الكمية وتكلفة الوحدة — Enter في آخر حقل يضيف السطر ويعيدك إلى الباركود";
        lblProductsHeader.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbTotals
        // 
        gbTotals.BackColor = Color.FromArgb(170, 220, 170);
        gbTotals.Controls.Add(lblItemCountCaption);
        gbTotals.Controls.Add(lblItemCountValue);
        gbTotals.Controls.Add(lblTotalQtyCaption);
        gbTotals.Controls.Add(lblTotalQtyValue);
        gbTotals.Controls.Add(lblTotalCostCaption);
        gbTotals.Controls.Add(txtTotalCost);
        gbTotals.Controls.Add(lblTafqitLabel);
        gbTotals.Controls.Add(lblTafqitValue);
        gbTotals.Dock = DockStyle.Bottom;
        gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbTotals.ForeColor = Color.FromArgb(33, 37, 41);
        gbTotals.Location = new Point(0, 704);
        gbTotals.Name = "gbTotals";
        gbTotals.Size = new Size(1715, 96);
        gbTotals.TabIndex = 5;
        gbTotals.TabStop = false;
        gbTotals.Text = "الإجماليات";
        // 
        // lblItemCountCaption
        // 
        lblItemCountCaption.Font = new Font("Tahoma", 10F);
        lblItemCountCaption.ForeColor = Color.FromArgb(33, 37, 41);
        lblItemCountCaption.Location = new Point(1430, 30);
        lblItemCountCaption.Name = "lblItemCountCaption";
        lblItemCountCaption.Size = new Size(120, 24);
        lblItemCountCaption.TabIndex = 0;
        lblItemCountCaption.Text = "عدد الأصناف:";
        lblItemCountCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblItemCountValue
        // 
        lblItemCountValue.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblItemCountValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblItemCountValue.Location = new Point(1350, 30);
        lblItemCountValue.Name = "lblItemCountValue";
        lblItemCountValue.Size = new Size(70, 24);
        lblItemCountValue.TabIndex = 1;
        lblItemCountValue.Text = "0";
        lblItemCountValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTotalQtyCaption
        // 
        lblTotalQtyCaption.Font = new Font("Tahoma", 10F);
        lblTotalQtyCaption.ForeColor = Color.FromArgb(33, 37, 41);
        lblTotalQtyCaption.Location = new Point(1120, 30);
        lblTotalQtyCaption.Name = "lblTotalQtyCaption";
        lblTotalQtyCaption.Size = new Size(220, 24);
        lblTotalQtyCaption.TabIndex = 2;
        lblTotalQtyCaption.Text = "إجمالي الكمية (بالوحدة الأساسية):";
        lblTotalQtyCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTotalQtyValue
        // 
        lblTotalQtyValue.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblTotalQtyValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblTotalQtyValue.Location = new Point(1030, 30);
        lblTotalQtyValue.Name = "lblTotalQtyValue";
        lblTotalQtyValue.Size = new Size(80, 24);
        lblTotalQtyValue.TabIndex = 3;
        lblTotalQtyValue.Text = "0.000";
        lblTotalQtyValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblTotalCostCaption
        // 
        lblTotalCostCaption.Font = new Font("Tahoma", 10F);
        lblTotalCostCaption.ForeColor = Color.FromArgb(33, 37, 41);
        lblTotalCostCaption.Location = new Point(870, 30);
        lblTotalCostCaption.Name = "lblTotalCostCaption";
        lblTotalCostCaption.Size = new Size(150, 24);
        lblTotalCostCaption.TabIndex = 4;
        lblTotalCostCaption.Text = "إجمالي التكلفة:";
        lblTotalCostCaption.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTafqitLabel
        // 
        lblTafqitLabel.Font = new Font("Tahoma", 10F);
        lblTafqitLabel.ForeColor = Color.FromArgb(33, 37, 41);
        lblTafqitLabel.Location = new Point(580, 30);
        lblTafqitLabel.Name = "lblTafqitLabel";
        lblTafqitLabel.Size = new Size(80, 24);
        lblTafqitLabel.TabIndex = 6;
        lblTafqitLabel.Text = "التفقيط:";
        lblTafqitLabel.TextAlign = ContentAlignment.MiddleLeft;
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
        tlpRoot.Size = new Size(1715, 800);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(gbItems);
        pnlContent.Controls.Add(gbTotals);
        pnlContent.Controls.Add(gbEntry);
        pnlContent.Controls.Add(gbInfo);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1715, 800);
        pnlContent.TabIndex = 0;
        // 
        // frmOpeningStock
        // 
        AcceptButton = btnSave;
        AutoScaleMode = AutoScaleMode.None;
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        BackColor = Color.FromArgb(170, 220, 170);
        ClientSize = new Size(1715, 800);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmOpeningStock";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "بضاعة أول المدة";
        Load += frmOpeningStock_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvLines).EndInit();
        cmsLines.ResumeLayout(false);
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        gbInfo.ResumeLayout(false);
        gbInfo.PerformLayout();
        gbEntry.ResumeLayout(false);
        pnlEntry.ResumeLayout(false);
        pnlEntry.PerformLayout();
        gbItems.ResumeLayout(false);
        gbTotals.ResumeLayout(false);
        gbTotals.PerformLayout();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    // ═════════════════════════════════════════════════════════════════
    //  حقول الشاشة — كل عنصر دائم معلن هنا (RULE-N145)
    // ═════════════════════════════════════════════════════════════════

    private ErrorProvider errorProvider;
    private ToolTip tooltip;
    private ToolTip liveTip;

    // شريط العنوان
    private Label lblMode;

    // أوامر المستند
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private Button btnNew;
    private Button btnSave;
    private Button btnClose;

    // بيانات المستند
    private GroupBox gbInfo;
    private Label lblWarehouse;
    private Label lblWarehouseReq;
    private ComboBox cmbWarehouse;
    private CheckBox chkDefaultWarehouse;
    private Label lblDate;
    private DateTimePicker dtpDate;

    // إدخال صنف
    private GroupBox gbEntry;
    private Panel pnlEntry;
    private Label lblBarcodeLabel;
    private TextBox txtBarcode;
    private Button btnPickProduct;
    private Label lblProductLabel;
    private Label lblProductName;
    private Label lblUnitLabel;
    private ComboBox cmbUnit;
    private Label lblQtyLabel;
    private TextBox txtQuantity;
    private Label lblCostLabel;
    private ComboBox cmbUnitCost;
    private Label lblLineTotalHeaderLabel;
    private Label lblLineTotal;
    private Label lblExpiryCaption;
    private Label lblExpiryChoiceCaption;
    private ComboBox cmbExpiryChoice;
    private DateTimePicker dtpExpiry;
    private Button btnAddLine;
    private Button btnCancelLine;

    // الأصناف
    private GroupBox gbItems;
    private Label lblProductsHeader;
    private DataGridView dgvLines;
    // أعمدة dgvLines تُبنى في _SetupLinesData (AutoGenerateColumns = false) بأسماء col* المطلوبة لـ GridFormatHelper.
    private ContextMenuStrip cmsLines;
    private ToolStripMenuItem miEditLine;
    private ToolStripMenuItem miRemoveLine;
    private ToolStripMenuItem miPickProduct;

    // الإجماليات
    private GroupBox gbTotals;
    private Label lblItemCountCaption;
    private Label lblItemCountValue;
    private Label lblTotalQtyCaption;
    private Label lblTotalQtyValue;
    private Label lblTotalCostCaption;
    private TextBox txtTotalCost;
    private Label lblTafqitLabel;
    private Label lblTafqitValue;

    // حاوية توسيط المحتوى
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
