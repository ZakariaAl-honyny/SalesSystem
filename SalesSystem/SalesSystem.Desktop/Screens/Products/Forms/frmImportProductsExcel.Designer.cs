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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        flpToolbar = new FlowLayoutPanel();
        btnSave = new Button();
        btnClose = new Button();
        gbFile = new GroupBox();
        btnSelectFile = new Button();
        btnDownloadTemplate = new Button();
        lblFileCaption = new Label();
        lblFileCaptionReq = new Label();
        txtFilePath = new TextBox();
        gbOptions = new GroupBox();
        btnGenerateBarcodes = new Button();
        pnlFilters = new Panel();
        gbFilter = new GroupBox();
        lblFilterBy = new Label();
        cbFilterBy = new ComboBox();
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
        lblNoData = new Label();
        cmsRows = new ContextMenuStrip(components);
        tsmiCopyCellValue = new ToolStripMenuItem();
        tsmiGenerateMissingBarcode = new ToolStripMenuItem();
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
        lblMode.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(165), Convert.ToInt32(103));
        lblMode.Dock = DockStyle.Top;
        lblMode.Font = new Font("Tahoma", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblMode.ForeColor = System.Drawing.Color.White;
        lblMode.Location = new Point(0, 0);
        lblMode.Name = "lblMode";
        lblMode.Size = new Size(1000, 48);
        lblMode.TabIndex = 0;
        lblMode.Text = "استيراد الأصناف من ملف Excel — اختر الملف";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbToolbar.Controls.Add(flpToolbar);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbToolbar.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbToolbar.Location = new Point(0, 48);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(6, 4, 6, 4);
        gbToolbar.Size = new Size(1000, 83);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الشاشة";
        // 
        // flpToolbar
        // 
        flpToolbar.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        flpToolbar.Controls.Add(btnSave);
        flpToolbar.Controls.Add(btnClose);
        flpToolbar.Dock = DockStyle.Fill;
        flpToolbar.Location = new Point(6, 29);
        flpToolbar.Name = "flpToolbar";
        flpToolbar.Padding = new Padding(6, 0, 6, 0);
        flpToolbar.Size = new Size(988, 50);
        flpToolbar.TabIndex = 0;
        flpToolbar.WrapContents = false;
        // 
        // gbFile
        // 
        gbFile.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbFile.Controls.Add(btnSelectFile);
        gbFile.Controls.Add(btnDownloadTemplate);
        gbFile.Controls.Add(lblFileCaptionReq);
        gbFile.Controls.Add(lblFileCaption);
        gbFile.Controls.Add(txtFilePath);
        gbFile.Dock = DockStyle.Top;
        gbFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbFile.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbFile.Location = new Point(0, 131);
        gbFile.Name = "gbFile";
        gbFile.Padding = new Padding(8);
        gbFile.Size = new Size(1000, 86);
        gbFile.TabIndex = 2;
        gbFile.TabStop = false;
        gbFile.Text = "ملف الاستيراد";
        // 
        // btnSelectFile
        // 
        btnSelectFile.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnSelectFile.FlatAppearance.BorderSize = 0;
        btnSelectFile.FlatStyle = FlatStyle.Flat;
        btnSelectFile.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSelectFile.ForeColor = System.Drawing.Color.White;
        btnSelectFile.Location = new Point(808, 34);
        btnSelectFile.Name = "btnSelectFile";
        btnSelectFile.Size = new Size(160, 38);
        btnSelectFile.TabIndex = 0;
        btnSelectFile.Text = "📂 اختر ملف إكسل";
        toolTip.SetToolTip(btnSelectFile, "اختيار ملف Excel (F5)");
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
        btnDownloadTemplate.Location = new Point(640, 34);
        btnDownloadTemplate.Name = "btnDownloadTemplate";
        btnDownloadTemplate.Size = new Size(160, 38);
        btnDownloadTemplate.TabIndex = 1;
        btnDownloadTemplate.Text = "📥 تحميل نموذج";
        toolTip.SetToolTip(btnDownloadTemplate, "تنزيل قالب Excel: صف شرح + صف مثال جاهز للنسخ + رأس الأعمدة الأخضر + ورقة تعليمات");
        btnDownloadTemplate.UseVisualStyleBackColor = false;
        btnDownloadTemplate.Click += btnDownloadTemplate_Click;
        // 
        // lblFileCaption
        // 
        lblFileCaption.AutoSize = true;
        lblFileCaption.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFileCaption.Location = new Point(573, 41);
        lblFileCaption.Name = "lblFileCaption";
        lblFileCaption.Size = new Size(72, 24);
        lblFileCaption.TabIndex = 2;
        lblFileCaption.Text = "الملف:";
        // 
        // lblFileCaptionReq
        // 
        lblFileCaptionReq.AutoSize = true;
        lblFileCaptionReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblFileCaptionReq.ForeColor = System.Drawing.Color.Red;
        lblFileCaptionReq.Location = new Point(555, 41);
        lblFileCaptionReq.Name = "lblFileCaptionReq";
        lblFileCaptionReq.Size = new Size(23, 24);
        lblFileCaptionReq.TabIndex = 20;
        lblFileCaptionReq.Text = "*";
        // 
        // txtFilePath
        // 
        txtFilePath.BackColor = System.Drawing.Color.White;
        txtFilePath.BorderStyle = BorderStyle.FixedSingle;
        txtFilePath.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilePath.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtFilePath.Location = new Point(24, 38);
        txtFilePath.Name = "txtFilePath";
        txtFilePath.PlaceholderText = "لم يتم اختيار ملف بعد";
        txtFilePath.ReadOnly = true;
        txtFilePath.RightToLeft = RightToLeft.Yes;
        txtFilePath.Size = new Size(540, 32);
        txtFilePath.TabIndex = 3;
        txtFilePath.TabStop = false;
        txtFilePath.TextAlign = HorizontalAlignment.Right;
        // 
        // gbOptions
        // 
        gbOptions.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbOptions.Controls.Add(btnGenerateBarcodes);
        gbOptions.Dock = DockStyle.Top;
        gbOptions.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        gbOptions.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbOptions.Location = new Point(0, 217);
        gbOptions.Name = "gbOptions";
        gbOptions.Padding = new Padding(8);
        gbOptions.Size = new Size(1000, 78);
        gbOptions.TabIndex = 3;
        gbOptions.TabStop = false;
        gbOptions.Text = "خيارات الاستيراد";
        // 
        // btnGenerateBarcodes
        // 
        btnGenerateBarcodes.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
        btnGenerateBarcodes.FlatAppearance.BorderSize = 0;
        btnGenerateBarcodes.FlatStyle = FlatStyle.Flat;
        btnGenerateBarcodes.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnGenerateBarcodes.ForeColor = System.Drawing.Color.White;
        btnGenerateBarcodes.Location = new Point(718, 27);
        btnGenerateBarcodes.Name = "btnGenerateBarcodes";
        btnGenerateBarcodes.Size = new Size(250, 38);
        btnGenerateBarcodes.TabIndex = 0;
        btnGenerateBarcodes.Text = "🏷️ توليد باركود للوحدة الأساسية";
        toolTip.SetToolTip(btnGenerateBarcodes, "توليد باركود للوحدات الأساسية التي لا تحمل باركوداً");
        btnGenerateBarcodes.UseVisualStyleBackColor = false;
        btnGenerateBarcodes.Click += btnGenerateBarcodes_Click;
        // 
        // pnlFilters
        // 
        pnlFilters.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlFilters.Controls.Add(gbFilter);
        pnlFilters.Controls.Add(btnToggleFilters);
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Location = new Point(0, 295);
        pnlFilters.Margin = new Padding(0);
        pnlFilters.Name = "pnlFilters";
        pnlFilters.Padding = new Padding(6, 4, 6, 4);
        pnlFilters.Size = new Size(1000, 128);
        pnlFilters.TabIndex = 4;
        // 
        // gbFilter
        // 
        gbFilter.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        gbFilter.Controls.Add(lblFilterBy);
        gbFilter.Controls.Add(cbFilterBy);
        gbFilter.Controls.Add(txtFilterValue);
        gbFilter.Controls.Add(lblStatus);
        gbFilter.Controls.Add(cbStatus);
        gbFilter.Controls.Add(btnClearFilters);
        gbFilter.Dock = DockStyle.Fill;
        gbFilter.Font = new Font("Tahoma", 10F);
        gbFilter.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        gbFilter.Location = new Point(146, 4);
        gbFilter.Margin = new Padding(0);
        gbFilter.Name = "gbFilter";
        gbFilter.Padding = new Padding(8);
        gbFilter.RightToLeft = RightToLeft.Yes;
        gbFilter.Size = new Size(848, 120);
        gbFilter.TabIndex = 0;
        gbFilter.TabStop = false;
        gbFilter.Text = "بحث وتصفية";
        // 
        // lblFilterBy
        // 
        lblFilterBy.AutoSize = true;
        lblFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblFilterBy.Location = new Point(760, 34);
        lblFilterBy.Name = "lblFilterBy";
        lblFilterBy.Size = new Size(80, 24);
        lblFilterBy.TabIndex = 0;
        lblFilterBy.Text = "تصفية بـ:";
        // 
        // cbFilterBy
        // 
        cbFilterBy.BackColor = System.Drawing.Color.White;
        cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
        cbFilterBy.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbFilterBy.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cbFilterBy.FormattingEnabled = true;
        cbFilterBy.Items.AddRange(new object[] { "الاسم", "الباركود", "التصنيف", "الوحدة", "ملاحظات" });
        cbFilterBy.Location = new Point(600, 30);
        cbFilterBy.Name = "cbFilterBy";
        cbFilterBy.RightToLeft = RightToLeft.Yes;
        cbFilterBy.Size = new Size(150, 32);
        cbFilterBy.TabIndex = 1;
        cbFilterBy.SelectedIndex = 0;
        cbFilterBy.SelectedIndexChanged += Filter_Changed;
        // 
        // txtFilterValue
        // 
        txtFilterValue.BackColor = System.Drawing.Color.White;
        txtFilterValue.BorderStyle = BorderStyle.FixedSingle;
        txtFilterValue.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtFilterValue.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        txtFilterValue.Location = new Point(350, 30);
        txtFilterValue.Name = "txtFilterValue";
        txtFilterValue.PlaceholderText = "اكتب قيمة التصفية...";
        txtFilterValue.RightToLeft = RightToLeft.Yes;
        txtFilterValue.Size = new Size(240, 32);
        txtFilterValue.TabIndex = 2;
        txtFilterValue.TextChanged += txtFilterValue_TextChanged;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblStatus.Location = new Point(760, 80);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(62, 24);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "الحالة:";
        // 
        // cbStatus
        // 
        cbStatus.BackColor = System.Drawing.Color.White;
        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cbStatus.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        cbStatus.FormattingEnabled = true;
        cbStatus.Items.AddRange(new object[] { "كل الحالات", "مقبول", "خطأ" });
        cbStatus.Location = new Point(600, 76);
        cbStatus.Name = "cbStatus";
        cbStatus.RightToLeft = RightToLeft.Yes;
        cbStatus.Size = new Size(150, 32);
        cbStatus.TabIndex = 4;
        cbStatus.SelectedIndex = 0;
        cbStatus.SelectedIndexChanged += Filter_Changed;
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
        btnClearFilters.Location = new Point(440, 74);
        btnClearFilters.Name = "btnClearFilters";
        btnClearFilters.Size = new Size(150, 34);
        btnClearFilters.TabIndex = 5;
        btnClearFilters.Text = "🧹 مسح التصفية";
        toolTip.SetToolTip(btnClearFilters, "مسح أدوات التصفية فقط — لا يعيد تحميل الملف");
        btnClearFilters.UseVisualStyleBackColor = false;
        btnClearFilters.Click += btnClearFilters_Click;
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
        btnToggleFilters.Size = new Size(140, 120);
        btnToggleFilters.TabIndex = 1;
        btnToggleFilters.Text = "🔽 إخفاء التصفية";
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
        gbPreview.Location = new Point(0, 423);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(10);
        gbPreview.Size = new Size(1000, 251);
        gbPreview.TabIndex = 5;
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
            colStatus, colRowNo, colName, colCategory, colUnit, colBarcode,
            colCost, colSalePrice, colWholesalePrice, colMaxDiscount, colReorderLevel, colTrackExpiry,
            colExpiryAlertDays, colLocation, colForeignName, colDescription, colMessage });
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
        dgvPreview.Size = new Size(980, 206);
        dgvPreview.TabIndex = 0;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.HeaderText = "الحالة";
        colStatus.Name = "colStatus";
        colStatus.ReadOnly = true;
        colStatus.Width = 90;
        // 
        // colRowNo
        // 
        colRowNo.DataPropertyName = "RowNo";
        colRowNo.HeaderText = "الصف";
        colRowNo.Name = "colRowNo";
        colRowNo.ReadOnly = true;
        colRowNo.Width = 60;
        // 
        // colName
        // 
        colName.DataPropertyName = "Name";
        colName.HeaderText = "اسم الصنف";
        colName.Name = "colName";
        colName.ReadOnly = true;
        colName.Width = 200;
        // 
        // colCategory
        // 
        colCategory.DataPropertyName = "Category";
        colCategory.HeaderText = "التصنيف";
        colCategory.Name = "colCategory";
        colCategory.ReadOnly = true;
        colCategory.Width = 130;
        // 
        // colUnit
        // 
        colUnit.DataPropertyName = "Unit";
        colUnit.HeaderText = "الوحدة";
        colUnit.Name = "colUnit";
        colUnit.ReadOnly = true;
        colUnit.Width = 90;
        // 
        // colBarcode
        // 
        colBarcode.DataPropertyName = "Barcode";
        colBarcode.HeaderText = "باركود الوحدة الأساسية";
        colBarcode.Name = "colBarcode";
        colBarcode.ReadOnly = true;
        colBarcode.Width = 150;
        // 
        // colCost
        // 
        colCost.DataPropertyName = "Cost";
        colCost.HeaderText = "سعر التكلفة";
        colCost.Name = "colCost";
        colCost.ReadOnly = true;
        colCost.Width = 95;
        // 
        // colSalePrice
        // 
        colSalePrice.DataPropertyName = "SalePrice";
        colSalePrice.HeaderText = "سعر التجزئة";
        colSalePrice.Name = "colSalePrice";
        colSalePrice.ReadOnly = true;
        colSalePrice.Width = 95;
        // 
        // colWholesalePrice
        // 
        colWholesalePrice.DataPropertyName = "WholesalePrice";
        colWholesalePrice.HeaderText = "سعر الجملة";
        colWholesalePrice.Name = "colWholesalePrice";
        colWholesalePrice.ReadOnly = true;
        colWholesalePrice.Width = 95;
        // 
        // colMaxDiscount
        // 
        colMaxDiscount.DataPropertyName = "MaxDiscount";
        colMaxDiscount.HeaderText = "الخصم المسموح به";
        colMaxDiscount.Name = "colMaxDiscount";
        colMaxDiscount.ReadOnly = true;
        colMaxDiscount.Width = 95;
        // 
        // colReorderLevel
        // 
        colReorderLevel.DataPropertyName = "ReorderLevel";
        colReorderLevel.HeaderText = "نقطة إعادة الطلب";
        colReorderLevel.Name = "colReorderLevel";
        colReorderLevel.ReadOnly = true;
        colReorderLevel.Width = 95;
        // 
        // colTrackExpiry
        // 
        colTrackExpiry.DataPropertyName = "TrackExpiry";
        colTrackExpiry.HeaderText = "ينتهي؟";
        colTrackExpiry.Name = "colTrackExpiry";
        colTrackExpiry.ReadOnly = true;
        colTrackExpiry.Width = 75;
        // 
        // colExpiryAlertDays
        // 
        colExpiryAlertDays.DataPropertyName = "ExpiryAlertDays";
        colExpiryAlertDays.HeaderText = "تنبيه الانتهاء (يوم)";
        colExpiryAlertDays.Name = "colExpiryAlertDays";
        colExpiryAlertDays.ReadOnly = true;
        colExpiryAlertDays.Width = 95;
        // 
        // colLocation
        // 
        colLocation.DataPropertyName = "Location";
        colLocation.HeaderText = "العنوان في المخزن";
        colLocation.Name = "colLocation";
        colLocation.ReadOnly = true;
        colLocation.Width = 130;
        // 
        // colForeignName
        // 
        colForeignName.DataPropertyName = "ForeignName";
        colForeignName.HeaderText = "الاسم الأجنبي";
        colForeignName.Name = "colForeignName";
        colForeignName.ReadOnly = true;
        colForeignName.Width = 140;
        // 
        // colDescription
        // 
        colDescription.DataPropertyName = "Description";
        colDescription.HeaderText = "ملاحظات";
        colDescription.Name = "colDescription";
        colDescription.ReadOnly = true;
        colDescription.Width = 200;
        // 
        // colMessage
        // 
        colMessage.DataPropertyName = "Message";
        colMessage.HeaderText = "سبب الرفض / ملاحظات";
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
        lblNoData.Size = new Size(980, 34);
        lblNoData.TabIndex = 1;
        lblNoData.Text = "لا توجد بيانات — اختر ملف Excel لبدء المعاينة";
        lblNoData.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // cmsRows
        // 
        cmsRows.BackColor = System.Drawing.Color.White;
        cmsRows.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
        cmsRows.ImageScalingSize = new Size(24, 24);
        cmsRows.Items.AddRange(new ToolStripItem[] { tsmiCopyCellValue, tsmiGenerateMissingBarcode });
        cmsRows.Name = "cmsRows";
        cmsRows.RightToLeft = RightToLeft.Yes;
        cmsRows.Size = new Size(386, 64);
        cmsRows.Opening += cmsRows_Opening;
        // 
        // tsmiCopyCellValue
        // 
        tsmiCopyCellValue.Name = "tsmiCopyCellValue";
        tsmiCopyCellValue.Size = new Size(385, 30);
        tsmiCopyCellValue.Text = "📋 نسخ قيمة الخلية";
        tsmiCopyCellValue.Click += tsmiCopyCellValue_Click;
        // 
        // tsmiGenerateMissingBarcode
        // 
        tsmiGenerateMissingBarcode.Name = "tsmiGenerateMissingBarcode";
        tsmiGenerateMissingBarcode.Size = new Size(385, 30);
        tsmiGenerateMissingBarcode.Text = "🏷️ توليد باركود الوحدة الأساسية المفقود";
        tsmiGenerateMissingBarcode.Click += tsmiGenerateMissingBarcode_Click;
        // 
        // pnlSummary
        // 
        pnlSummary.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        pnlSummary.Controls.Add(lblCount);
        pnlSummary.Controls.Add(lblSummary);
        pnlSummary.Dock = DockStyle.Bottom;
        pnlSummary.Location = new Point(0, 674);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(1000, 46);
        pnlSummary.TabIndex = 6;
        // 
        // lblCount
        // 
        lblCount.AutoSize = true;
        lblCount.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblCount.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
        lblCount.Location = new Point(770, 11);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(173, 24);
        lblCount.TabIndex = 0;
        lblCount.Text = "المعروض: 0 من 0";
        // 
        // lblSummary
        // 
        lblSummary.AutoSize = true;
        lblSummary.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblSummary.ForeColor = System.Drawing.Color.FromArgb(Convert.ToInt32(14), Convert.ToInt32(82), Convert.ToInt32(52));
        lblSummary.Location = new Point(430, 11);
        lblSummary.Name = "lblSummary";
        lblSummary.Size = new Size(259, 24);
        lblSummary.TabIndex = 1;
        lblSummary.Text = "المقبولة: 0 · المرفوضة: 0";
        // 
        // btnSave
        // 
        btnSave.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(25), Convert.ToInt32(135), Convert.ToInt32(84));
        btnSave.Enabled = false;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnSave.ForeColor = System.Drawing.Color.White;
        btnSave.Location = new Point(788, 12);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(200, 44);
        btnSave.TabIndex = 0;
        btnSave.Text = "✅ اعتماد وحفظ الأصناف (F2)";
        toolTip.SetToolTip(btnSave, "اعتماد وحفظ الأصناف الصالحة (F2)");
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnClose
        // 
        btnClose.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(108), Convert.ToInt32(117), Convert.ToInt32(125));
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnClose.ForeColor = System.Drawing.Color.White;
        btnClose.Location = new Point(656, 12);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(120, 44);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق (Esc)";
        toolTip.SetToolTip(btnClose, "إغلاق الشاشة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // errorProvider
        // 
        errorProvider.ContainerControl = this;
        errorProvider.RightToLeft = true;
        // 
        // tlpRoot
        // 
        tlpRoot.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        tlpRoot.ColumnCount = 3;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1000F));
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpRoot.Controls.Add(pnlContent, 1, 0);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Location = new Point(0, 0);
        tlpRoot.Margin = new Padding(0);
        tlpRoot.Name = "tlpRoot";
        tlpRoot.Padding = new Padding(0);
        tlpRoot.RowCount = 1;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpRoot.Size = new Size(1000, 720);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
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
        pnlContent.Padding = new Padding(0);
        pnlContent.Size = new Size(1000, 720);
        pnlContent.TabIndex = 0;
        // 
        // frmImportProductsExcel
        // 
        AutoScaleMode = AutoScaleMode.None;
        BackColor = System.Drawing.Color.FromArgb(Convert.ToInt32(170), Convert.ToInt32(220), Convert.ToInt32(170));
        CancelButton = btnClose;
        ClientSize = new Size(1000, 720);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 10F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = true;
        MinimizeBox = true;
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
        pnlContent.PerformLayout();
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
    private Label lblFilterBy;
    private ComboBox cbFilterBy;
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
