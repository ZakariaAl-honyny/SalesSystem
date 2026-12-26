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
        flpToolbar = new FlowLayoutPanel();
        btnPost = new Button();
        btnClose = new Button();
        gbFile = new GroupBox();
        btnSelectFile = new Button();
        btnDownloadTemplate = new Button();
        lblFileCaption = new Label();
        txtFilePath = new TextBox();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblWarehouseReq = new Label();
        lblWarehouse = new Label();
        cmbWarehouse = new ComboBox();
        chkDefaultWarehouse = new CheckBox();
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
        cmsRows = new ContextMenuStrip(components);
        tsmiCopyCellValue = new ToolStripMenuItem();
        lblNoData = new Label();
        pnlSummary = new Panel();
        lblSummary = new Label();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        colRowNo = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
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
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        gbFile.SuspendLayout();
        pnlFilters.SuspendLayout();
        gbFilter.SuspendLayout();
        gbPreview.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
        cmsRows.SuspendLayout();
        pnlSummary.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        tlpRoot.SuspendLayout();
        pnlContent.SuspendLayout();
        SuspendLayout();
        // 
        // lblMode
        // 
        lblMode.BackColor = Color.FromArgb(14, 165, 103);
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1219, 48);
        lblMode.TabIndex = 0;
        lblMode.Text = "استيراد أرصدة افتتاحية من Excel — اختر المخزن والفلتر";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 48);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1219, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnPost);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1207, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnPost
        // 
        btnPost.AutoSize = true;
        btnPost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPost.BackColor = Color.FromArgb(25, 135, 84);
        btnPost.Enabled = false;
        btnPost.FlatAppearance.BorderSize = 0;
        btnPost.FlatStyle = FlatStyle.Flat;
        btnPost.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnPost.ForeColor = Color.White;
        btnPost.Location = new Point(953, 3);
        btnPost.MaximumSize = new Size(0, 35);
        btnPost.MinimumSize = new Size(0, 35);
        btnPost.Name = "btnPost";
        btnPost.Padding = new Padding(12, 0, 12, 0);
        btnPost.Size = new Size(239, 35);
        btnPost.TabIndex = 0;
        btnPost.Text = "✅ حفظ وترحيل (F4)";
        toolTip.SetToolTip(btnPost, "ترحيل الأرصدة الافتتاحية كمستند «بضاعة أول المدة» واحد (F4)");
        btnPost.UseVisualStyleBackColor = false;
        btnPost.Click += btnPost_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(761, 3);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(186, 35);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق (Esc)";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // gbFile
        // 
        gbFile.BackColor = Color.FromArgb(170, 220, 170);
        gbFile.Controls.Add(btnSelectFile);
        gbFile.Controls.Add(btnDownloadTemplate);
        gbFile.Controls.Add(lblFileCaption);
        gbFile.Controls.Add(txtFilePath);
        gbFile.Dock = DockStyle.Top;
        gbFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFile.ForeColor = Color.FromArgb(33, 37, 41);
        gbFile.Location = new Point(0, 131);
        gbFile.Name = "gbFile";
        gbFile.Padding = new Padding(8);
        gbFile.Size = new Size(1219, 114);
        gbFile.TabIndex = 2;
        gbFile.TabStop = false;
        gbFile.Text = "ملف الاستيراد";
        // 
        // btnSelectFile
        // 
        btnSelectFile.AutoSize = true;
        btnSelectFile.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSelectFile.BackColor = Color.FromArgb(23, 162, 184);
        btnSelectFile.FlatAppearance.BorderSize = 0;
        btnSelectFile.FlatStyle = FlatStyle.Flat;
        btnSelectFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSelectFile.ForeColor = Color.White;
        btnSelectFile.Location = new Point(743, 68);
        btnSelectFile.MaximumSize = new Size(0, 35);
        btnSelectFile.MinimumSize = new Size(0, 35);
        btnSelectFile.Name = "btnSelectFile";
        btnSelectFile.Padding = new Padding(12, 0, 12, 0);
        btnSelectFile.Size = new Size(239, 35);
        btnSelectFile.TabIndex = 0;
        btnSelectFile.Text = "📥 استيراد من Excel";
        toolTip.SetToolTip(btnSelectFile, "اختيار ملف الأرصدة الافتتاحية (.xlsx) وبناء المعاينة");
        btnSelectFile.UseVisualStyleBackColor = false;
        btnSelectFile.Click += btnSelectFile_Click;
        // 
        // btnDownloadTemplate
        // 
        btnDownloadTemplate.AutoSize = true;
        btnDownloadTemplate.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnDownloadTemplate.BackColor = Color.FromArgb(248, 249, 250);
        btnDownloadTemplate.FlatAppearance.BorderSize = 0;
        btnDownloadTemplate.FlatStyle = FlatStyle.Flat;
        btnDownloadTemplate.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnDownloadTemplate.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadTemplate.Location = new Point(691, 27);
        btnDownloadTemplate.MaximumSize = new Size(0, 35);
        btnDownloadTemplate.MinimumSize = new Size(0, 35);
        btnDownloadTemplate.Name = "btnDownloadTemplate";
        btnDownloadTemplate.Padding = new Padding(12, 0, 12, 0);
        btnDownloadTemplate.Size = new Size(342, 35);
        btnDownloadTemplate.TabIndex = 1;
        btnDownloadTemplate.Text = "📥 تنزيل ملف الأرصدة الافتتاحية";
        toolTip.SetToolTip(btnDownloadTemplate, "تنزيل ملف Excel مُعبّأ بالأصناف المطابقة ووحداتها (F5)");
        btnDownloadTemplate.UseVisualStyleBackColor = false;
        btnDownloadTemplate.Click += btnDownloadTemplate_Click;
        // 
        // lblFileCaption
        // 
        lblFileCaption.AutoSize = true;
        lblFileCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFileCaption.Location = new Point(613, 32);
        lblFileCaption.Name = "lblFileCaption";
        lblFileCaption.Size = new Size(72, 24);
        lblFileCaption.TabIndex = 2;
        lblFileCaption.Text = "الملف:";
        // 
        // txtFilePath
        // 
        txtFilePath.BackColor = Color.White;
        txtFilePath.BorderStyle = BorderStyle.FixedSingle;
        txtFilePath.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilePath.ForeColor = Color.FromArgb(33, 37, 41);
        txtFilePath.Location = new Point(24, 28);
        txtFilePath.Name = "txtFilePath";
        txtFilePath.PlaceholderText = "لم يتم اختيار ملف بعد";
        txtFilePath.ReadOnly = true;
        txtFilePath.RightToLeft = RightToLeft.Yes;
        txtFilePath.Size = new Size(580, 32);
        txtFilePath.TabIndex = 3;
        txtFilePath.TabStop = false;
        txtFilePath.TextAlign = HorizontalAlignment.Center;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 245);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1219, 156);
        pnlFilters.TabIndex = 3;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(lblWarehouseReq);
        gbFilter.Controls.Add(lblWarehouse);
        gbFilter.Controls.Add(cmbWarehouse);
        gbFilter.Controls.Add(chkDefaultWarehouse);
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
        gbFilter.ForeColor = Color.FromArgb(33, 37, 41);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(1067, 148);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        gbFilter.Enter += gbFilter_Enter;
        // 
        // lblWarehouseReq
        // 
        lblWarehouseReq.AutoSize = true;
        lblWarehouseReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblWarehouseReq.ForeColor = Color.Red;
        lblWarehouseReq.Location = new Point(835, 31);
        lblWarehouseReq.Name = "lblWarehouseReq";
        lblWarehouseReq.Size = new Size(23, 24);
        lblWarehouseReq.TabIndex = 20;
        lblWarehouseReq.Text = "*";
        // 
        // lblWarehouse
        // 
        lblWarehouse.AutoSize = true;
        lblWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblWarehouse.Location = new Point(853, 31);
        lblWarehouse.Name = "lblWarehouse";
        lblWarehouse.Size = new Size(84, 24);
        lblWarehouse.TabIndex = 0;
        lblWarehouse.Text = "المخزن:";
        // 
        // cmbWarehouse
        // 
        cmbWarehouse.BackColor = Color.White;
        cmbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbWarehouse.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
        cmbWarehouse.FormattingEnabled = true;
        cmbWarehouse.Location = new Point(609, 27);
        cmbWarehouse.Name = "cmbWarehouse";
        cmbWarehouse.RightToLeft = RightToLeft.Yes;
        cmbWarehouse.Size = new Size(220, 32);
        cmbWarehouse.TabIndex = 1;
        toolTip.SetToolTip(cmbWarehouse, "المخزن الذي ستُرحَّل إليه الأرصدة الافتتاحية (إلزامي)");
        cmbWarehouse.SelectedIndexChanged += cmbWarehouse_SelectedIndexChanged;
        // 
        // chkDefaultWarehouse
        // 
        chkDefaultWarehouse.AutoSize = true;
        chkDefaultWarehouse.BackColor = Color.FromArgb(170, 220, 170);
        chkDefaultWarehouse.Cursor = Cursors.Hand;
        chkDefaultWarehouse.Font = new Font("Tahoma", 9F, FontStyle.Bold);
        chkDefaultWarehouse.ForeColor = Color.FromArgb(14, 82, 52);
        chkDefaultWarehouse.Location = new Point(943, 31);
        chkDefaultWarehouse.Name = "chkDefaultWarehouse";
        chkDefaultWarehouse.Size = new Size(112, 26);
        chkDefaultWarehouse.TabIndex = 10;
        chkDefaultWarehouse.Text = "افتراضي";
        toolTip.SetToolTip(chkDefaultWarehouse, "استخدام المخزن الافتراضي المحفوظ في إعدادات النظام");
        chkDefaultWarehouse.UseVisualStyleBackColor = false;
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCategory.Location = new Point(509, 31);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(95, 24);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "التصنيف:";
        // 
        // cmbCategory
        // 
        cmbCategory.BackColor = Color.White;
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmbCategory.ForeColor = Color.FromArgb(33, 37, 41);
        cmbCategory.FormattingEnabled = true;
        cmbCategory.Location = new Point(333, 27);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.RightToLeft = RightToLeft.Yes;
        cmbCategory.Size = new Size(170, 32);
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
        chkExcludeStocked.ForeColor = Color.FromArgb(33, 37, 41);
        chkExcludeStocked.Location = new Point(409, 111);
        chkExcludeStocked.Name = "chkExcludeStocked";
        chkExcludeStocked.Size = new Size(436, 28);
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
        lblFilterBy.Location = new Point(853, 79);
        lblFilterBy.Name = "lblFilterBy";
        lblFilterBy.Size = new Size(95, 24);
        lblFilterBy.TabIndex = 5;
        lblFilterBy.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbFilterBy.ForeColor = Color.FromArgb(33, 37, 41);
        cbFilterBy.FormattingEnabled = true;
        cbFilterBy.Items.AddRange(new object[] { "اسم الصنف", "الباركود" });
        cbFilterBy.Location = new Point(705, 73);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.RightToLeft = RightToLeft.Yes;
        cbFilterBy.Size = new Size(140, 32);
        cbFilterBy.TabIndex = 6;
        cbFilterBy.SelectedIndexChanged += _Filter_Changed;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.ForeColor = Color.FromArgb(33, 37, 41);
        txtFilterValue.Location = new Point(435, 73);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة البحث...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(260, 32);
        txtFilterValue.TabIndex = 7;
        txtFilterValue.TextChanged += _Filter_Changed;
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
        btnClearFilters.Location = new Point(11, 36);
        btnClearFilters.MaximumSize = new Size(0, 35);
        btnClearFilters.MinimumSize = new Size(0, 35);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Padding = new Padding(12, 0, 12, 0);
        btnClearFilters.Size = new Size(204, 35);
        btnClearFilters.TabIndex = 8;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح أدوات التصفية فقط — لا يعيد تحميل البيانات");
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
        // 
        // lblMatchCount
        // 
        lblMatchCount.AutoSize = true;
        lblMatchCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMatchCount.ForeColor = Color.FromArgb(14, 82, 52);
        lblMatchCount.Location = new Point(232, 75);
        lblMatchCount.Name = "lblMatchCount";
        lblMatchCount.Size = new Size(197, 24);
        lblMatchCount.TabIndex = 9;
        lblMatchCount.Text = "الأصناف المطابقة: 0";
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
        btnToggleFilters.Size = new Size(140, 148);
        btnToggleFilters.TabIndex = 1;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
        toolTip.SetToolTip(btnToggleFilters, "إخفاء/إظهار لوحة التصفية — F9");
        btnToggleFilters.UseVisualStyleBackColor = false;
        // 
        // gbPreview
        // 
        gbPreview.BackColor = Color.FromArgb(170, 220, 170);
        gbPreview.Controls.Add(dgvPreview);
        gbPreview.Controls.Add(lblNoData);
        gbPreview.Dock = DockStyle.Fill;
        gbPreview.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbPreview.ForeColor = Color.FromArgb(33, 37, 41);
        gbPreview.Location = new Point(0, 401);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(10);
        gbPreview.Size = new Size(1219, 291);
        gbPreview.TabIndex = 4;
        gbPreview.TabStop = false;
        gbPreview.Text = "معاينة الصفوف";
        // 
        // dgvPreview
        // 
        dgvPreview.AllowUserToAddRows = false;
        dgvPreview.AllowUserToDeleteRows = false;
        dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
        dgvPreview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvPreview.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvPreview.BorderStyle = BorderStyle.None;
        dgvPreview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle2.SelectionForeColor = Color.White;
        dgvPreview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvPreview.ColumnHeadersHeight = 45;
        dgvPreview.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvPreview.DefaultCellStyle = dataGridViewCellStyle3;
        dgvPreview.Dock = DockStyle.Fill;
        dgvPreview.EnableHeadersVisualStyles = false;
        dgvPreview.GridColor = Color.FromArgb(205, 225, 205);
        dgvPreview.Location = new Point(10, 69);
        dgvPreview.Margin = new Padding(0);
        dgvPreview.MultiSelect = false;
        dgvPreview.Name = "dgvPreview";
        dgvPreview.ReadOnly = true;
        dgvPreview.RightToLeft = RightToLeft.Yes;
        dgvPreview.RowHeadersVisible = false;
        dgvPreview.RowHeadersWidth = 62;
        dgvPreview.RowTemplate.Height = 32;
        dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPreview.Size = new Size(1199, 212);
        dgvPreview.TabIndex = 0;
        dgvPreview.Columns.AddRange(new DataGridViewColumn[] { colRowNo, colStatus, colName, colCategory, colUnit, colFactor, colQty, colBaseQty, colUnitCost, colLineTotal, colExpiryDate, colCurrentStock, colMessage });
        // 
        // colRowNo
        // 
        colRowNo.DataPropertyName = "RowNo";
        colRowNo.FillWeight = 6F;
        colRowNo.HeaderText = "رقم الصف";
        colRowNo.MinimumWidth = 70;
        colRowNo.Name = "colRowNo";
        colRowNo.ReadOnly = true;
        colRowNo.Width = 70;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.FillWeight = 8F;
        colStatus.HeaderText = "الحالة";
        colStatus.MinimumWidth = 90;
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Width = 90;
        // 
        // colName
        // 
        colName.DataPropertyName = "Name";
        colName.FillWeight = 20F;
        colName.HeaderText = "اسم الصنف";
        colName.MinimumWidth = 160;
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 160;
        // 
        // colCategory
        // 
        colCategory.DataPropertyName = "Category";
        colCategory.FillWeight = 10F;
        colCategory.HeaderText = "التصنيف";
        colCategory.MinimumWidth = 100;
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 100;
        // 
        // colUnit
        // 
        colUnit.DataPropertyName = "Unit";
        colUnit.FillWeight = 8F;
        colUnit.HeaderText = "الوحدة";
        colUnit.MinimumWidth = 80;
        colUnit.Name = "colUnit";
        colUnit.ReadOnly = true;
        colUnit.Width = 80;
        // 
        // colFactor
        // 
        colFactor.DataPropertyName = "Factor";
        colFactor.FillWeight = 8F;
        colFactor.HeaderText = "معامل التحويل";
        colFactor.MinimumWidth = 85;
        colFactor.Name = "colFactor";
        colFactor.ReadOnly = true;
        colFactor.Width = 85;
        // 
        // colQty
        // 
        colQty.DataPropertyName = "Qty";
        colQty.FillWeight = 9F;
        colQty.HeaderText = "الكمية الافتتاحية";
        colQty.MinimumWidth = 95;
        colQty.Name = "colQty";
        colQty.ReadOnly = true;
        colQty.Width = 95;
        // 
        // colBaseQty
        // 
        colBaseQty.DataPropertyName = "BaseQty";
        colBaseQty.FillWeight = 10F;
        colBaseQty.HeaderText = "الكمية الأساسية";
        colBaseQty.MinimumWidth = 100;
        colBaseQty.Name = "colBaseQty";
        colBaseQty.ReadOnly = true;
        colBaseQty.Width = 100;
        // 
        // colUnitCost
        // 
        colUnitCost.DataPropertyName = "UnitCost";
        colUnitCost.FillWeight = 9F;
        colUnitCost.HeaderText = "تكلفة الوحدة";
        colUnitCost.MinimumWidth = 95;
        colUnitCost.Name = "colUnitCost";
        colUnitCost.ReadOnly = true;
        colUnitCost.Width = 95;
        // 
        // colLineTotal
        // 
        colLineTotal.DataPropertyName = "LineTotal";
        colLineTotal.FillWeight = 10F;
        colLineTotal.HeaderText = "الإجمالي";
        colLineTotal.MinimumWidth = 95;
        colLineTotal.Name = "colLineTotal";
        colLineTotal.ReadOnly = true;
        colLineTotal.Width = 95;
        // 
        // colExpiryDate
        // 
        colExpiryDate.DataPropertyName = "ExpiryDate";
        colExpiryDate.FillWeight = 10F;
        colExpiryDate.HeaderText = "تاريخ الانتهاء";
        colExpiryDate.MinimumWidth = 100;
        colExpiryDate.Name = "colExpiryDate";
        colExpiryDate.ReadOnly = true;
        colExpiryDate.Width = 100;
        // 
        // colCurrentStock
        // 
        colCurrentStock.DataPropertyName = "CurrentStock";
        colCurrentStock.FillWeight = 9F;
        colCurrentStock.HeaderText = "الرصيد الحالي";
        colCurrentStock.MinimumWidth = 95;
        colCurrentStock.Name = "colCurrentStock";
        colCurrentStock.ReadOnly = true;
        colCurrentStock.Width = 95;
        // 
        // colMessage
        // 
        colMessage.DataPropertyName = "Message";
        colMessage.FillWeight = 18F;
        colMessage.HeaderText = "الملاحظة";
        colMessage.MinimumWidth = 150;
        colMessage.Name = "colMessage";
        colMessage.ReadOnly = true;
        colMessage.Width = 150;
        // 
        // cmsRows
        // 
        cmsRows.BackColor = Color.White;
        cmsRows.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { tsmiCopyCellValue });
        cmsRows.Name = "cmsRows";
        cmsRows.RightToLeft = RightToLeft.Yes;
        cmsRows.Size = new Size(248, 34);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // tsmiCopyCellValue
        // 
        tsmiCopyCellValue.Name = "tsmiCopyCellValue";
        tsmiCopyCellValue.Size = new Size(247, 30);
        tsmiCopyCellValue.Text = "📋 نسخ قيمة الخلية";
        tsmiCopyCellValue.Click += tsmiCopyCellValue_Click;
        // 
        // lblNoData
        // 
        lblNoData.Dock = DockStyle.Top;
        lblNoData.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNoData.ForeColor = Color.FromArgb(33, 37, 41);
        lblNoData.Location = new Point(10, 35);
        lblNoData.Name = "lblNoData";
        lblNoData.Size = new Size(1199, 34);
        lblNoData.TabIndex = 1;
        lblNoData.Text = "لا توجد بيانات — اختر المخزن ونزّل الملف أو استورد ملف Excel لبدء المعاينة";
        lblNoData.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 692);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1219, 48);
        pnlSummary.TabIndex = 5;
        // 
        // lblSummary
        // 
        lblSummary.Dock = DockStyle.Fill;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(0, 0);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(1219, 48);
        lblSummary.TabIndex = 0;
        lblSummary.Text = "المقبولة: 0 · المرفوضة: 0 · إجمالي الكمية الأساسية: 0 · إجمالي التكلفة: 0";
        lblSummary.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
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
        tlpRoot.Size = new Size(1219, 740);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(gbPreview);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbFile);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1219, 740);
        pnlContent.TabIndex = 0;
        // 
        // frmImportOpeningStockExcel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1219, 740);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmImportOpeningStockExcel";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "استيراد أرصدة افتتاحية من Excel";
        Load += frmImportOpeningStockExcel_Load;
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        gbFile.ResumeLayout(false);
        gbFile.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
        cmsRows.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Label lblMode;
    private GroupBox gbToolbar;
    private FlowLayoutPanel flpToolbar;
    private GroupBox gbFile;
    private Button btnSelectFile;
    private Button btnDownloadTemplate;
    private Label lblFileCaption;
    private TextBox txtFilePath;
    private Panel pnlFilters;
    private GroupBox gbFilter;
    private Label lblWarehouse;
    private Label lblWarehouseReq;
    private ComboBox cmbWarehouse;
    private CheckBox chkDefaultWarehouse;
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
    private Button btnPost;
    private Button btnClose;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
