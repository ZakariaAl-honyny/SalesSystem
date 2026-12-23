namespace SalesSystem.Desktop.Screens.Inventory.Forms;

partial class frmImportOpeningStockExcel
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        btnSelectFile = new Button();
        btnDownloadTemplate = new Button();
        lblFileCaption = new Label();
        txtFilePath = new TextBox();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblWarehouse = new Label();
        cmbWarehouse = new ComboBox();
        lblCategory = new Label();
        cmbCategory = new ComboBox();
        chkExcludeStocked = new CheckBox();
        lblFilterBy = new Label();
        cbFilterBy = new ComboBox();
        txtFilterValue = new TextBox();
        btnClearFilters = new Button();
        lblMatchCount = new Label();
        btnToggleFilters = new Button();
        gbPreview = new GroupBox();
        dgvPreview = new DataGridView();
        colStatus = new DataGridViewTextBoxColumn();
        colRowNo = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colUnit = new DataGridViewTextBoxColumn();
        colFactor = new DataGridViewTextBoxColumn();
        colQty = new DataGridViewTextBoxColumn();
        colBaseQty = new DataGridViewTextBoxColumn();
        colUnitCost = new DataGridViewTextBoxColumn();
        colLineTotal = new DataGridViewTextBoxColumn();
        colExpiryDate = new DataGridViewTextBoxColumn();
        colCurrentStock = new DataGridViewTextBoxColumn();
        colMessage = new DataGridViewTextBoxColumn();
        lblNoData = new Label();
        cmsRows = new ContextMenuStrip(components);
        tsmiCopyCellValue = new ToolStripMenuItem();
        pnlSummary = new Panel();
        lblSummary = new Label();
        pnlFooter = new Panel();
        btnPost = new Button();
        btnClose = new Button();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        gbToolbar.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        gbPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
        cmsRows.SuspendLayout();
        pnlSummary.SuspendLayout();
        pnlFooter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // lblMode
        // 
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1080, 48);
        lblMode.TabIndex = 0;
        lblMode.Text = "استيراد أرصدة افتتاحية من Excel — اختر المخزن والفلتر";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(btnSelectFile);
        gbToolbar.Controls.Add(btnDownloadTemplate);
        gbToolbar.Controls.Add(lblFileCaption);
        gbToolbar.Controls.Add(txtFilePath);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 48);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(8);
        gbToolbar.Size = new Size(1080, 86);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // btnSelectFile
        // 
        btnSelectFile.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnSelectFile.FlatAppearance.BorderSize = 0;
        btnSelectFile.FlatStyle = FlatStyle.Flat;
        btnSelectFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSelectFile.ForeColor = System.Drawing.Color.White;
        btnSelectFile.Location = new Point(888, 32);
        btnSelectFile.Name = "btnSelectFile";
        btnSelectFile.Size = new Size(160, 40);
        btnSelectFile.TabIndex = 0;
        btnSelectFile.Text = "استيراد من Excel";
        toolTip.SetToolTip(btnSelectFile, "اختيار ملف الأرصدة الافتتاحية (.xlsx) وبناء المعاينة");
        btnSelectFile.UseVisualStyleBackColor = false;
        btnSelectFile.Click += btnSelectFile_Click;
        // 
        // btnDownloadTemplate
        // 
        btnDownloadTemplate.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnDownloadTemplate.FlatAppearance.BorderSize = 0;
        btnDownloadTemplate.FlatStyle = FlatStyle.Flat;
        btnDownloadTemplate.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnDownloadTemplate.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(30), Convert.ToInt32(41), Convert.ToInt32(59));
        btnDownloadTemplate.Location = new Point(680, 32);
        btnDownloadTemplate.Name = "btnDownloadTemplate";
        btnDownloadTemplate.Size = new Size(200, 40);
        btnDownloadTemplate.TabIndex = 1;
        btnDownloadTemplate.Text = "تنزيل ملف الأرصدة الافتتاحية";
        toolTip.SetToolTip(btnDownloadTemplate, "تنزيل ملف Excel مُعبّأ بالأصناف المطابقة ووحداتها (F5)");
        btnDownloadTemplate.UseVisualStyleBackColor = false;
        btnDownloadTemplate.Click += btnDownloadTemplate_Click;
        // 
        // lblFileCaption
        // 
        lblFileCaption.AutoSize = true;
        lblFileCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFileCaption.Location = new Point(613, 42);
        lblFileCaption.Name = "lblFileCaption";
        lblFileCaption.Size = new Size(42, 20);
        lblFileCaption.TabIndex = 2;
        lblFileCaption.Text = "الملف:";
        // 
        // txtFilePath
        // 
        txtFilePath.BackColor = System.Drawing.Color.White;
        txtFilePath.BorderStyle = BorderStyle.FixedSingle;
        txtFilePath.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilePath.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtFilePath.Location = new Point(24, 36);
        txtFilePath.Name = "txtFilePath";
        txtFilePath.PlaceholderText = "لم يتم اختيار ملف بعد";
        txtFilePath.ReadOnly = true;
        txtFilePath.RightToLeft = RightToLeft.Yes;
        txtFilePath.Size = new Size(580, 30);
        txtFilePath.TabIndex = 3;
        txtFilePath.TabStop = false;
        txtFilePath.TextAlign = HorizontalAlignment.Right;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 134);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1080, 156);
        pnlFilters.TabIndex = 2;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbFilter.Controls.Add(lblWarehouse);
        gbFilter.Controls.Add(cmbWarehouse);
        gbFilter.Controls.Add(lblCategory);
        gbFilter.Controls.Add(cmbCategory);
        gbFilter.Controls.Add(chkExcludeStocked);
        gbFilter.Controls.Add(lblFilterBy);
        gbFilter.Controls.Add(cbFilterBy);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Controls.Add(lblMatchCount);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F);
        gbFilter.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(928, 148);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // lblWarehouse
        // 
        lblWarehouse.AutoSize = true;
        lblWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblWarehouse.Location = new Point(838, 34);
        lblWarehouse.Name = "lblWarehouse";
        lblWarehouse.Size = new Size(60, 20);
        lblWarehouse.TabIndex = 0;
        lblWarehouse.Text = "المخزن:";
        // 
        // cmbWarehouse
        // 
        cmbWarehouse.BackColor = System.Drawing.Color.White;
        cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbWarehouse.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbWarehouse.FormattingEnabled = true;
        cmbWarehouse.Location = new Point(610, 28);
        cmbWarehouse.Name = "cmbWarehouse";
        cmbWarehouse.RightToLeft = RightToLeft.Yes;
        cmbWarehouse.Size = new Size(220, 28);
        cmbWarehouse.TabIndex = 1;
        toolTip.SetToolTip(cmbWarehouse, "المخزن الذي ستُرحَّل إليه الأرصدة الافتتاحية (إلزامي)");
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCategory.Location = new Point(536, 34);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(68, 20);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "التصنيف:";
        // 
        // cmbCategory
        // 
        cmbCategory.BackColor = System.Drawing.Color.White;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbCategory.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(360, 28);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.RightToLeft = RightToLeft.Yes;
        cmbCategory.Size = new Size(170, 28);
        cmbCategory.TabIndex = 3;
        toolTip.SetToolTip(cmbCategory, "تصفية الأصناف في ملف التنزيل حسب التصنيف");
        cmbCategory.SelectedIndexChanged += _Filter_Changed;
        // 
        // chkExcludeStocked
        // 
        chkExcludeStocked.AutoSize = true;
        chkExcludeStocked.Checked = true;
        chkExcludeStocked.CheckState = CheckState.Checked;
        chkExcludeStocked.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        chkExcludeStocked.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        chkExcludeStocked.Location = new Point(40, 32);
        chkExcludeStocked.Name = "chkExcludeStocked";
        chkExcludeStocked.Size = new Size(293, 24);
        chkExcludeStocked.TabIndex = 4;
        chkExcludeStocked.Text = "استبعاد الأصناف التي لها رصيد حالي في المخزن";
        toolTip.SetToolTip(chkExcludeStocked, "عند التحديد تُستبعد من ملف التنزيل الأصناف التي لها رصيد أكبر من صفر في المخزن المختار");
        chkExcludeStocked.UseVisualStyleBackColor = false;
        chkExcludeStocked.CheckedChanged += _Filter_Changed;
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFilterBy.Location = new Point(838, 82);
        lblFilterBy.Name = "lblFilterBy";
        lblFilterBy.Size = new Size(79, 20);
        lblFilterBy.TabIndex = 5;
        lblFilterBy.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = System.Drawing.Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbFilterBy.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cbFilterBy.FormattingEnabled = true;
        cbFilterBy.Items.AddRange(new object[] { "اسم الصنف", "الباركود" });
        cbFilterBy.Location = new Point(690, 76);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.RightToLeft = RightToLeft.Yes;
        cbFilterBy.Size = new Size(140, 28);
        cbFilterBy.TabIndex = 6;
        cbFilterBy.SelectedIndex = 0;
        cbFilterBy.SelectedIndexChanged += _Filter_Changed;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = System.Drawing.Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtFilterValue.Location = new Point(420, 76);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة البحث...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(260, 28);
        txtFilterValue.TabIndex = 7;
        txtFilterValue.TextChanged += _Filter_Changed;
        // 
        // btnClearFilters
        // 
        btnClearFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClearFilters.Cursor = Cursors.Hand;
        btnClearFilters.Enabled = false;
        btnClearFilters.FlatAppearance.BorderSize = 0;
        btnClearFilters.FlatStyle = FlatStyle.Flat;
        btnClearFilters.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnClearFilters.ForeColor = System.Drawing.Color.White;
        btnClearFilters.Location = new Point(250, 74);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(160, 34);
        btnClearFilters.TabIndex = 8;
        btnClearFilters.Text = "مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح أدوات التصفية فقط — لا يعيد تحميل البيانات");
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
        // 
        // lblMatchCount
        // 
        lblMatchCount.AutoSize = true;
        lblMatchCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMatchCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblMatchCount.Location = new Point(24, 82);
        lblMatchCount.Name = "lblMatchCount";
        lblMatchCount.Size = new Size(150, 20);
        lblMatchCount.TabIndex = 9;
        lblMatchCount.Text = "الأصناف المطابقة: 0";
        // 
        // btnToggleFilters
        // 
        btnToggleFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(248), Convert.ToInt32(249), Convert.ToInt32(250));
        btnToggleFilters.Cursor = Cursors.Hand;
        btnToggleFilters.Dock = DockStyle.Left;
        btnToggleFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        btnToggleFilters.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(240), Convert.ToInt32(240), Convert.ToInt32(240));
        btnToggleFilters.FlatStyle = FlatStyle.Popup;
        btnToggleFilters.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        btnToggleFilters.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Size = new Size(140, 148);
        btnToggleFilters.TabIndex = 1;
        btnToggleFilters.Text = "إخفاء التصفية";
        toolTip.SetToolTip(btnToggleFilters, "إخفاء/إظهار لوحة التصفية — F9");
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // gbPreview
        // 
        gbPreview.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbPreview.Controls.Add(dgvPreview);
        gbPreview.Controls.Add(lblNoData);
        gbPreview.Dock = DockStyle.Fill;
        gbPreview.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbPreview.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbPreview.Location = new Point(0, 290);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(10);
        gbPreview.Size = new Size(1080, 334);
        gbPreview.TabIndex = 3;
        gbPreview.TabStop = false;
        gbPreview.Text = "معاينة الصفوف";
        // 
        // dgvPreview
        // 
        dgvPreview.AllowUserToAddRows = false;
        dgvPreview.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(245), Convert.ToInt32(252), Convert.ToInt32(245));
        dgvPreview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvPreview.AutoGenerateColumns = false;
        dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        dgvPreview.BackgroundColor = System.Drawing.Color.FromArgb(Convert.ToInt32(220), Convert.ToInt32(240), Convert.ToInt32(220));
        dgvPreview.BorderStyle = BorderStyle.None;
        dgvPreview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
        dgvPreview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvPreview.ColumnHeadersHeight = 45;
        dgvPreview.Columns.AddRange(new DataGridViewColumn[] {
            colStatus, colRowNo, colName, colCategory, colUnit, colFactor, colQty,
            colBaseQty, colUnitCost, colLineTotal, colExpiryDate, colCurrentStock, colMessage });
        dgvPreview.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(255), Convert.ToInt32(255), Convert.ToInt32(180));
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvPreview.DefaultCellStyle = dataGridViewCellStyle3;
        dgvPreview.Dock = DockStyle.Fill;
        dgvPreview.EnableHeadersVisualStyles = false;
        dgvPreview.GridColor = System.Drawing.Color.FromArgb(Convert.ToInt32(205), Convert.ToInt32(225), Convert.ToInt32(205));
        dgvPreview.Location = new Point(10, 35);
        dgvPreview.Margin = new Padding(0);
        dgvPreview.MultiSelect = false;
        dgvPreview.Name = "dgvPreview";
        dgvPreview.ReadOnly = true;
        dgvPreview.RightToLeft = RightToLeft.Yes;
        dgvPreview.RowHeadersVisible = false;
        dgvPreview.RowHeadersWidth = 62;
        dgvPreview.RowTemplate.Height = 32;
        dgvPreview.ScrollBars = ScrollBars.Both;
        dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPreview.Size = new Size(1060, 289);
        dgvPreview.TabIndex = 0;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.HeaderText = "الحالة";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Width = 80;
        // 
        // colRowNo
        // 
        colRowNo.DataPropertyName = "RowNo";
        colRowNo.HeaderText = "الصف";
        colRowNo.Name = "colRowNo";
        colRowNo.ReadOnly = true;
        colRowNo.Width = 55;
        // 
        // colName
        // 
        colName.DataPropertyName = "Name";
        colName.HeaderText = "اسم الصنف";
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 190;
        // 
        // colCategory
        // 
        colCategory.DataPropertyName = "Category";
        colCategory.HeaderText = "التصنيف";
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 120;
        // 
        // colUnit
        // 
        colUnit.DataPropertyName = "Unit";
        colUnit.HeaderText = "الوحدة";
        colUnit.Name = "colUnit";
        colUnit.ReadOnly = true;
        colUnit.Width = 85;
        // 
        // colFactor
        // 
        colFactor.DataPropertyName = "Factor";
        colFactor.HeaderText = "المعامل";
        colFactor.Name = "colFactor";
        colFactor.ReadOnly = true;
        colFactor.Width = 75;
        // 
        // colQty
        // 
        colQty.DataPropertyName = "Qty";
        colQty.HeaderText = "الكمية الافتتاحية";
        colQty.Name = "colQty";
        colQty.ReadOnly = true;
        colQty.Width = 100;
        // 
        // colBaseQty
        // 
        colBaseQty.DataPropertyName = "BaseQty";
        colBaseQty.HeaderText = "الكمية بالأساسية";
        colBaseQty.Name = "colBaseQty";
        colBaseQty.ReadOnly = true;
        colBaseQty.Width = 105;
        // 
        // colUnitCost
        // 
        colUnitCost.DataPropertyName = "UnitCost";
        colUnitCost.HeaderText = "تكلفة الوحدة";
        colUnitCost.Name = "colUnitCost";
        colUnitCost.ReadOnly = true;
        colUnitCost.Width = 95;
        // 
        // colLineTotal
        // 
        colLineTotal.DataPropertyName = "LineTotal";
        colLineTotal.HeaderText = "إجمالي التكلفة";
        colLineTotal.Name = "colLineTotal";
        colLineTotal.ReadOnly = true;
        colLineTotal.Width = 105;
        // 
        // colExpiryDate
        // 
        colExpiryDate.DataPropertyName = "ExpiryDate";
        colExpiryDate.HeaderText = "تاريخ الانتهاء";
        colExpiryDate.Name = "colExpiryDate";
        colExpiryDate.ReadOnly = true;
        colExpiryDate.Width = 100;
        // 
        // colCurrentStock
        // 
        colCurrentStock.DataPropertyName = "CurrentStock";
        colCurrentStock.HeaderText = "الرصيد الحالي";
        colCurrentStock.Name = "colCurrentStock";
        colCurrentStock.ReadOnly = true;
        colCurrentStock.Width = 100;
        // 
        // colMessage
        // 
        colMessage.DataPropertyName = "Message";
        colMessage.HeaderText = "الملاحظات";
        colMessage.Name = "colMessage";
        colMessage.ReadOnly = true;
        colMessage.Width = 320;
        // 
        // lblNoData
        // 
        lblNoData.Dock = DockStyle.Top;
        lblNoData.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNoData.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblNoData.Location = new Point(10, 35);
        lblNoData.Name = "lblNoData";
        lblNoData.Size = new Size(1060, 34);
        lblNoData.TabIndex = 1;
        lblNoData.Text = "لا توجد بيانات — اختر المخزن ونزّل الملف أو استورد ملف Excel لبدء المعاينة";
        lblNoData.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cmsRows
        // 
        cmsRows.BackColor = System.Drawing.Color.White;
        cmsRows.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { tsmiCopyCellValue });
        cmsRows.Name = "cmsRows";
        cmsRows.RightToLeft = RightToLeft.Yes;
        cmsRows.Size = new Size(220, 34);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // tsmiCopyCellValue
        // 
        tsmiCopyCellValue.Name = "tsmiCopyCellValue";
        tsmiCopyCellValue.Size = new Size(219, 30);
        tsmiCopyCellValue.Text = "نسخ قيمة الخلية";
        tsmiCopyCellValue.Click += tsmiCopyCellValue_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 624);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1080, 48);
        pnlSummary.TabIndex = 4;
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(24, 12);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(402, 20);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المقبولة: 0 · المرفوضة: 0 · إجمالي الكمية الأساسية: 0 · إجمالي التكلفة: 0";
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFooter.Controls.Add(btnPost);
        pnlFooter.Controls.Add(btnClose);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 672);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(10);
        pnlFooter.Size = new Size(1080, 68);
        pnlFooter.TabIndex = 5;
        // 
        // btnPost
        // 
        btnPost.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnPost.Enabled = false;
        btnPost.FlatAppearance.BorderSize = 0;
        btnPost.FlatStyle = FlatStyle.Flat;
        btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnPost.ForeColor = System.Drawing.Color.White;
        btnPost.Location = new Point(858, 12);
        btnPost.Name = "btnPost";
        btnPost.Size = new Size(210, 44);
        btnPost.TabIndex = 0;
        btnPost.Text = "حفظ وترحيل (F4)";
        toolTip.SetToolTip(btnPost, "ترحيل الأرصدة الافتتاحية كمستند «بضاعة أول المدة» واحد (F4)");
        btnPost.UseVisualStyleBackColor = false;
        btnPost.Click += btnPost_Click;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(726, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(120, 44);
        btnClose.TabIndex = 1;
        btnClose.Text = "إغلاق (Esc)";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // frmImportOpeningStockExcel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(1080, 740);
        Controls.Add(gbPreview);
        Controls.Add(pnlSummary);
        Controls.Add(pnlFooter);
        Controls.Add(pnlFilters);
        Controls.Add(gbToolbar);
        Controls.Add(lblMode);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "frmImportOpeningStockExcel";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "استيراد أرصدة افتتاحية من Excel";
        Load += frmImportOpeningStockExcel_Load;
        gbToolbar.ResumeLayout(false);
        gbToolbar.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
        cmsRows.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        pnlSummary.PerformLayout();
        pnlFooter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private Label lblMode;
    private GroupBox gbToolbar;
    private Button btnSelectFile;
    private Button btnDownloadTemplate;
    private Label lblFileCaption;
    private TextBox txtFilePath;
    private Panel pnlFilters;
    private GroupBox gbFilter;
    private Label lblWarehouse;
    private ComboBox cmbWarehouse;
    private Label lblCategory;
    private ComboBox cmbCategory;
    private CheckBox chkExcludeStocked;
    private Label lblFilterBy;
    private ComboBox cbFilterBy;
    private TextBox txtFilterValue;
    private Button btnClearFilters;
    private Label lblMatchCount;
    private Button btnToggleFilters;
    private GroupBox gbPreview;
    private DataGridView dgvPreview;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colRowNo;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colUnit;
    private DataGridViewTextBoxColumn colFactor;
    private DataGridViewTextBoxColumn colQty;
    private DataGridViewTextBoxColumn colBaseQty;
    private DataGridViewTextBoxColumn colUnitCost;
    private DataGridViewTextBoxColumn colLineTotal;
    private DataGridViewTextBoxColumn colExpiryDate;
    private DataGridViewTextBoxColumn colCurrentStock;
    private DataGridViewTextBoxColumn colMessage;
    private Label lblNoData;
    private ContextMenuStrip cmsRows;
    private ToolStripMenuItem tsmiCopyCellValue;
    private Panel pnlSummary;
    private Label lblSummary;
    private Panel pnlFooter;
    private Button btnPost;
    private Button btnClose;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
}
