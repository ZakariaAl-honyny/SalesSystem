namespace SalesSystem.Desktop.Screens.Products.Forms;

partial class frmImportProductsExcel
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
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        gbFile = new GroupBox();
        btnSelectFile = new Button();
        btnDownloadTemplate = new Button();
        lblFileCaptionReq = new Label();
        lblFileCaption = new Label();
        txtFilePath = new TextBox();
        gbOptions = new GroupBox();
        btnGenerateBarcodes = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        txtFilterValue = new TextBox();
        lblStatus = new Label();
        cbStatus = new ComboBox();
        btnClearFilters = new Button();
        btnToggleFilters = new Button();
        gbPreview = new GroupBox();
        dgvPreview = new DataGridView();
        colStatus = new DataGridViewTextBoxColumn();
        colRowNo = new DataGridViewTextBoxColumn();
        colName = new DataGridViewTextBoxColumn();
        colCategory = new DataGridViewTextBoxColumn();
        colUnit = new DataGridViewTextBoxColumn();
        colBarcode = new DataGridViewTextBoxColumn();
        colCost = new DataGridViewTextBoxColumn();
        colSalePrice = new DataGridViewTextBoxColumn();
        colWholesalePrice = new DataGridViewTextBoxColumn();
        colMaxDiscount = new DataGridViewTextBoxColumn();
        colReorderLevel = new DataGridViewTextBoxColumn();
        colTrackExpiry = new DataGridViewTextBoxColumn();
        colExpiryAlertDays = new DataGridViewTextBoxColumn();
        colLocation = new DataGridViewTextBoxColumn();
        colForeignName = new DataGridViewTextBoxColumn();
        colDescription = new DataGridViewTextBoxColumn();
        colMessage = new DataGridViewTextBoxColumn();
        cmsRows = new ContextMenuStrip(components);
        tsmiCopyCellValue = new ToolStripMenuItem();
        tsmiGenerateMissingBarcode = new ToolStripMenuItem();
        lblNoData = new Label();
        pnlSummary = new Panel();
        lblCount = new Label();
        lblSummary = new Label();
        errorProvider = new ErrorProvider(components);
        toolTip = new ToolTip(components);
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        gbToolbar.SuspendLayout();
        flpToolbar.SuspendLayout();
        gbFile.SuspendLayout();
        gbOptions.SuspendLayout();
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
        lblMode.Size = new Size(1127, 48);
        lblMode.TabIndex = 0;
        lblMode.Text = "استيراد الأصناف من ملف Excel — اختر الملف";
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
        gbToolbar.Size = new Size(1127, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(1115, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.AutoSize = true;
        btnSave.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnSave.BackColor = Color.FromArgb(25, 135, 84);
        btnSave.Enabled = false;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(778, 3);
        btnSave.MaximumSize = new Size(0, 35);
        btnSave.MinimumSize = new Size(0, 35);
        btnSave.Name = "btnSave";
        btnSave.Padding = new Padding(12, 0, 12, 0);
        btnSave.Size = new Size(322, 35);
        btnSave.TabIndex = 0;
        btnSave.Text = "✅ اعتماد وحفظ الأصناف (F2)";
        toolTip.SetToolTip(btnSave, "اعتماد وحفظ الأصناف الصالحة (F2)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(586, 3);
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
        gbFile.Controls.Add(lblFileCaptionReq);
        gbFile.Controls.Add(lblFileCaption);
        gbFile.Controls.Add(txtFilePath);
        gbFile.Dock = DockStyle.Top;
        gbFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFile.ForeColor = Color.FromArgb(33, 37, 41);
        gbFile.Location = new Point(0, 131);
        gbFile.Name = "gbFile";
        gbFile.Padding = new Padding(8);
        gbFile.Size = new Size(1127, 86);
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
        btnSelectFile.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnSelectFile.ForeColor = Color.White;
        btnSelectFile.Location = new Point(819, 34);
        btnSelectFile.MaximumSize = new Size(0, 35);
        btnSelectFile.MinimumSize = new Size(0, 35);
        btnSelectFile.Name = "btnSelectFile";
        btnSelectFile.Padding = new Padding(12, 0, 12, 0);
        btnSelectFile.Size = new Size(222, 35);
        btnSelectFile.TabIndex = 0;
        btnSelectFile.Text = "📂 اختر ملف إكسل";
        toolTip.SetToolTip(btnSelectFile, "اختيار ملف Excel (F5)");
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
        btnDownloadTemplate.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnDownloadTemplate.ForeColor = Color.FromArgb(30, 41, 59);
        btnDownloadTemplate.Location = new Point(629, 34);
        btnDownloadTemplate.MaximumSize = new Size(0, 35);
        btnDownloadTemplate.MinimumSize = new Size(0, 35);
        btnDownloadTemplate.Name = "btnDownloadTemplate";
        btnDownloadTemplate.Padding = new Padding(12, 0, 12, 0);
        btnDownloadTemplate.Size = new Size(195, 35);
        btnDownloadTemplate.TabIndex = 1;
        btnDownloadTemplate.Text = "📥 تحميل نموذج";
        toolTip.SetToolTip(btnDownloadTemplate, "تنزيل قالب Excel: صف شرح + صف مثال جاهز للنسخ + رأس الأعمدة الأخضر + ورقة تعليمات");
        btnDownloadTemplate.UseVisualStyleBackColor = false;
        btnDownloadTemplate.Click += btnDownloadTemplate_Click;
        // 
        // lblFileCaptionReq
        // 
        lblFileCaptionReq.AutoSize = true;
        lblFileCaptionReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblFileCaptionReq.ForeColor = Color.Red;
        lblFileCaptionReq.Location = new Point(533, 41);
        lblFileCaptionReq.Name = "lblFileCaptionReq";
        lblFileCaptionReq.Size = new Size(23, 24);
        lblFileCaptionReq.TabIndex = 20;
        lblFileCaptionReq.Text = "*";
        // 
        // lblFileCaption
        // 
        lblFileCaption.AutoSize = true;
        lblFileCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFileCaption.Location = new Point(551, 41);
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
        txtFilePath.Location = new Point(12, 36);
        txtFilePath.Name = "txtFilePath";
        txtFilePath.PlaceholderText = "لم يتم اختيار ملف بعد";
        txtFilePath.ReadOnly = true;
        txtFilePath.RightToLeft = RightToLeft.Yes;
        txtFilePath.Size = new Size(515, 32);
        txtFilePath.TabIndex = 3;
        txtFilePath.TabStop = false;
        txtFilePath.TextAlign = HorizontalAlignment.Center;
        // 
        // gbOptions
        // 
        gbOptions.BackColor = Color.FromArgb(170, 220, 170);
        gbOptions.Controls.Add(btnGenerateBarcodes);
        gbOptions.Dock = DockStyle.Top;
        gbOptions.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbOptions.ForeColor = Color.FromArgb(33, 37, 41);
        gbOptions.Location = new Point(0, 217);
        gbOptions.Name = "gbOptions";
        gbOptions.Padding = new Padding(8);
        gbOptions.Size = new Size(1127, 78);
        gbOptions.TabIndex = 3;
        gbOptions.TabStop = false;
        gbOptions.Text = "خيارات الاستيراد";
        // 
        // btnGenerateBarcodes
        // 
        btnGenerateBarcodes.AutoSize = true;
        btnGenerateBarcodes.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnGenerateBarcodes.BackColor = Color.FromArgb(23, 162, 184);
        btnGenerateBarcodes.FlatAppearance.BorderSize = 0;
        btnGenerateBarcodes.FlatStyle = FlatStyle.Flat;
        btnGenerateBarcodes.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnGenerateBarcodes.ForeColor = Color.White;
        btnGenerateBarcodes.Location = new Point(707, 27);
        btnGenerateBarcodes.MaximumSize = new Size(0, 35);
        btnGenerateBarcodes.MinimumSize = new Size(0, 35);
        btnGenerateBarcodes.Name = "btnGenerateBarcodes";
        btnGenerateBarcodes.Padding = new Padding(12, 0, 12, 0);
        btnGenerateBarcodes.Size = new Size(349, 35);
        btnGenerateBarcodes.TabIndex = 0;
        btnGenerateBarcodes.Text = "🏷️ توليد باركود للوحدة الأساسية";
        toolTip.SetToolTip(btnGenerateBarcodes, "توليد باركود للوحدات الأساسية التي لا تحمل باركوداً");
        btnGenerateBarcodes.UseVisualStyleBackColor = false;
        btnGenerateBarcodes.Click += btnGenerateBarcodes_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = Color.FromArgb(170, 220, 170);
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 295);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1127, 128);
        pnlFilters.TabIndex = 4;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = Color.FromArgb(170, 220, 170);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(lblStatus);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F);
        gbFilter.ForeColor = Color.FromArgb(33, 37, 41);
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(975, 120);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.ForeColor = Color.FromArgb(33, 37, 41);
        txtFilterValue.Location = new Point(279, 38);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "ابحث بالاسم أو الباركود أو التصنيف أو الوحدة...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(304, 32);
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStatus.Location = new Point(753, 76);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(72, 24);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "الحالة:";
        // 
        // cbStatus
        // 
        cbStatus.BackColor = Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbStatus.ForeColor = Color.FromArgb(33, 37, 41);
        cbStatus.FormattingEnabled = true;
        cbStatus.Items.AddRange(new object[] { "كل الحالات", "مقبول", "خطأ" });
        cbStatus.Location = new Point(593, 76);
        cbStatus.Name = "cbStatus";
        cbStatus.RightToLeft = RightToLeft.Yes;
        cbStatus.Size = new Size(154, 32);
        cbStatus.TabIndex = 4;
        cbStatus.SelectedIndexChanged += Filter_Changed;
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
        btnClearFilters.TabIndex = 5;
        btnClearFilters.Text = "\U0001f9f9 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح أدوات التصفية فقط — لا يعيد تحميل الملف");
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
        btnToggleFilters.FlatStyle = FlatStyle.Popup;
        btnToggleFilters.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnToggleFilters.ForeColor = Color.FromArgb(14, 82, 52);
        btnToggleFilters.Location = new Point(6, 4);
        btnToggleFilters.Name = "btnToggleFilters";
        btnToggleFilters.Padding = new Padding(12, 0, 12, 0);
        btnToggleFilters.Size = new Size(140, 120);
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
        gbPreview.Location = new Point(0, 423);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(10);
        gbPreview.Size = new Size(1127, 251);
        gbPreview.TabIndex = 5;
        gbPreview.TabStop = false;
        gbPreview.Text = "معاينة الصفوف";
        // 
        // dgvPreview
        // 
        dgvPreview.AllowUserToAddRows = false;
        dgvPreview.AllowUserToDeleteRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(245, 252, 245);
        dgvPreview.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvPreview.BackgroundColor = Color.FromArgb(220, 240, 220);
        dgvPreview.BorderStyle = BorderStyle.None;
        dgvPreview.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(14, 165, 103);
        dataGridViewCellStyle5.SelectionForeColor = Color.White;
        dgvPreview.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvPreview.ColumnHeadersHeight = 45;
        dgvPreview.ContextMenuStrip = cmsRows;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(255, 255, 180);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(33, 37, 41);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvPreview.DefaultCellStyle = dataGridViewCellStyle6;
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
        dgvPreview.Size = new Size(1107, 172);
        dgvPreview.TabIndex = 0;
        dgvPreview.Columns.AddRange(new DataGridViewColumn[] { colStatus, colRowNo, colName, colCategory, colUnit, colBarcode, colCost, colSalePrice, colWholesalePrice, colMaxDiscount, colReorderLevel, colTrackExpiry, colExpiryAlertDays, colLocation, colForeignName, colDescription, colMessage });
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
        // colBarcode
        // 
        colBarcode.DataPropertyName = "Barcode";
        colBarcode.FillWeight = 12F;
        colBarcode.HeaderText = "الباركود";
        colBarcode.MinimumWidth = 110;
        colBarcode.Name = "colBarcode";
        colBarcode.ReadOnly = true;
        colBarcode.Width = 110;
        // 
        // colCost
        // 
        colCost.DataPropertyName = "Cost";
        colCost.FillWeight = 8F;
        colCost.HeaderText = "التكلفة";
        colCost.MinimumWidth = 80;
        colCost.Name = "colCost";
        colCost.ReadOnly = true;
        colCost.Width = 80;
        // 
        // colSalePrice
        // 
        colSalePrice.DataPropertyName = "SalePrice";
        colSalePrice.FillWeight = 8F;
        colSalePrice.HeaderText = "سعر البيع";
        colSalePrice.MinimumWidth = 80;
        colSalePrice.Name = "colSalePrice";
        colSalePrice.ReadOnly = true;
        colSalePrice.Width = 80;
        // 
        // colWholesalePrice
        // 
        colWholesalePrice.DataPropertyName = "WholesalePrice";
        colWholesalePrice.FillWeight = 8F;
        colWholesalePrice.HeaderText = "سعر الجملة";
        colWholesalePrice.MinimumWidth = 80;
        colWholesalePrice.Name = "colWholesalePrice";
        colWholesalePrice.ReadOnly = true;
        colWholesalePrice.Width = 80;
        // 
        // colMaxDiscount
        // 
        colMaxDiscount.DataPropertyName = "MaxDiscount";
        colMaxDiscount.FillWeight = 8F;
        colMaxDiscount.HeaderText = "أقصى خصم";
        colMaxDiscount.MinimumWidth = 80;
        colMaxDiscount.Name = "colMaxDiscount";
        colMaxDiscount.ReadOnly = true;
        colMaxDiscount.Width = 80;
        // 
        // colReorderLevel
        // 
        colReorderLevel.DataPropertyName = "ReorderLevel";
        colReorderLevel.FillWeight = 8F;
        colReorderLevel.HeaderText = "حد إعادة الطلب";
        colReorderLevel.MinimumWidth = 90;
        colReorderLevel.Name = "colReorderLevel";
        colReorderLevel.ReadOnly = true;
        colReorderLevel.Width = 90;
        // 
        // colTrackExpiry
        // 
        colTrackExpiry.DataPropertyName = "TrackExpiry";
        colTrackExpiry.FillWeight = 7F;
        colTrackExpiry.HeaderText = "الصنف ينتهي؟";
        colTrackExpiry.MinimumWidth = 85;
        colTrackExpiry.Name = "colTrackExpiry";
        colTrackExpiry.ReadOnly = true;
        colTrackExpiry.Width = 85;
        // 
        // colExpiryAlertDays
        // 
        colExpiryAlertDays.DataPropertyName = "ExpiryAlertDays";
        colExpiryAlertDays.FillWeight = 9F;
        colExpiryAlertDays.HeaderText = "نقطة التنبيه بالانتهاء";
        colExpiryAlertDays.MinimumWidth = 110;
        colExpiryAlertDays.Name = "colExpiryAlertDays";
        colExpiryAlertDays.ReadOnly = true;
        colExpiryAlertDays.Width = 110;
        // 
        // colLocation
        // 
        colLocation.DataPropertyName = "Location";
        colLocation.FillWeight = 9F;
        colLocation.HeaderText = "العنوان بالمخزن";
        colLocation.MinimumWidth = 100;
        colLocation.Name = "colLocation";
        colLocation.ReadOnly = true;
        colLocation.Width = 100;
        // 
        // colForeignName
        // 
        colForeignName.DataPropertyName = "ForeignName";
        colForeignName.FillWeight = 10F;
        colForeignName.HeaderText = "الاسم الأجنبي";
        colForeignName.MinimumWidth = 110;
        colForeignName.Name = "colForeignName";
        colForeignName.ReadOnly = true;
        colForeignName.Width = 110;
        // 
        // colDescription
        // 
        colDescription.DataPropertyName = "Description";
        colDescription.FillWeight = 14F;
        colDescription.HeaderText = "الوصف";
        colDescription.MinimumWidth = 140;
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        colDescription.Width = 140;
        // 
        // colMessage
        // 
        colMessage.DataPropertyName = "Message";
        colMessage.FillWeight = 16F;
        colMessage.HeaderText = "ملاحظات";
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
        cmsRows.Items.AddRange(new ToolStripItem[] { tsmiCopyCellValue, tsmiGenerateMissingBarcode });
        cmsRows.Name = "cmsRows";
        cmsRows.RightToLeft = RightToLeft.Yes;
        cmsRows.Size = new Size(415, 64);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // tsmiCopyCellValue
        // 
        tsmiCopyCellValue.Name = "tsmiCopyCellValue";
        tsmiCopyCellValue.Size = new Size(414, 30);
        tsmiCopyCellValue.Text = "📋 نسخ قيمة الخلية";
        tsmiCopyCellValue.Click += tsmiCopyCellValue_Click;
        // 
        // tsmiGenerateMissingBarcode
        // 
        tsmiGenerateMissingBarcode.Name = "tsmiGenerateMissingBarcode";
        tsmiGenerateMissingBarcode.Size = new Size(414, 30);
        tsmiGenerateMissingBarcode.Text = "🏷️ توليد باركود الوحدة الأساسية المفقود";
        tsmiGenerateMissingBarcode.Click += tsmiGenerateMissingBarcode_Click;
        // 
        // lblNoData
        // 
        lblNoData.Dock = DockStyle.Top;
        lblNoData.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblNoData.ForeColor = Color.FromArgb(33, 37, 41);
        lblNoData.Location = new Point(10, 35);
        lblNoData.Name = "lblNoData";
        lblNoData.Size = new Size(1107, 34);
        lblNoData.TabIndex = 1;
        lblNoData.Text = "لا توجد بيانات — اختر ملف Excel لبدء المعاينة";
        lblNoData.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = Color.FromArgb(170, 220, 170);
        pnlSummary.Controls.Add(lblCount);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 674);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1127, 46);
        pnlSummary.TabIndex = 6;
        // 
        // lblCount
        // 
        lblCount.AutoSize = true;
        lblCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCount.ForeColor = Color.FromArgb(33, 37, 41);
        lblCount.Location = new Point(770, 11);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(177, 24);
        lblCount.TabIndex = 0;
        lblCount.Text = "المعروض: 0 من 0";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = Color.FromArgb(14, 82, 52);
        lblSummary.Location = new Point(430, 11);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(247, 24);
        lblSummary.TabIndex = 1;
        lblSummary.Text = "المقبولة: 0 · المرفوضة: 0";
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
        tlpRoot.Size = new Size(1127, 720);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(gbPreview);
        pnlContent.Controls.Add(pnlSummary);
        pnlContent.Controls.Add(pnlFilters);
        pnlContent.Controls.Add(gbOptions);
        pnlContent.Controls.Add(gbFile);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(1127, 720);
        pnlContent.TabIndex = 0;
        // 
        // frmImportProductsExcel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(1127, 720);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmImportProductsExcel";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "استيراد الأصناف من Excel";
        gbToolbar.ResumeLayout(false);
        flpToolbar.ResumeLayout(false);
        flpToolbar.PerformLayout();
        gbFile.ResumeLayout(false);
        gbFile.PerformLayout();
        gbOptions.ResumeLayout(false);
        gbOptions.PerformLayout();
        pnlFilters.ResumeLayout(false);
        gbFilter.ResumeLayout(false);
        gbFilter.PerformLayout();
        gbPreview.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
        cmsRows.ResumeLayout(false);
        pnlSummary.ResumeLayout(false);
        pnlSummary.PerformLayout();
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
    private Label lblFileCaptionReq;
    private TextBox txtFilePath;
    private GroupBox gbOptions;
    private Button btnGenerateBarcodes;
    private Panel pnlFilters;
    private GroupBox gbFilter;
    private TextBox txtFilterValue;
    private Label lblStatus;
    private ComboBox cbStatus;
    private Button btnClearFilters;
    private Button btnToggleFilters;
    private GroupBox gbPreview;
    private DataGridView dgvPreview;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colRowNo;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colCategory;
    private DataGridViewTextBoxColumn colUnit;
    private DataGridViewTextBoxColumn colBarcode;
    private DataGridViewTextBoxColumn colCost;
    private DataGridViewTextBoxColumn colSalePrice;
    private DataGridViewTextBoxColumn colWholesalePrice;
    private DataGridViewTextBoxColumn colMaxDiscount;
    private DataGridViewTextBoxColumn colReorderLevel;
    private DataGridViewTextBoxColumn colTrackExpiry;
    private DataGridViewTextBoxColumn colExpiryAlertDays;
    private DataGridViewTextBoxColumn colLocation;
    private DataGridViewTextBoxColumn colForeignName;
    private DataGridViewTextBoxColumn colDescription;
    private DataGridViewTextBoxColumn colMessage;
    private Label lblNoData;
    private Panel pnlSummary;
    private Label lblCount;
    private Label lblSummary;
    private Button btnSave;
    private Button btnClose;
    private ContextMenuStrip cmsRows;
    private ToolStripMenuItem tsmiCopyCellValue;
    private ToolStripMenuItem tsmiGenerateMissingBarcode;
    private System.Windows.Forms.ErrorProvider errorProvider;
    private System.Windows.Forms.ToolTip toolTip;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
