namespace SalesSystem.Desktop.Screens.Inventory.Forms;

partial class frmInventoryBarcode
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        errorProvider = new ErrorProvider(components);
        tooltip = new ToolTip(components);
        btnPrint = new Button();
        btnClose = new Button();
        txtSelectedProduct = new TextBox();
        btnPickProduct = new Button();
        txtBarcode = new TextBox();
        lblBarcodeValue = new Label();
        nudLabelsCount = new NumericUpDown();
        cmbLabelSize = new ComboBox();
        pnlBarcodePreview = new Panel();
        tlpProductPicker = new TableLayoutPanel();
        lblMode = new Label();
        gbToolbar = new GroupBox();
        gbInfo = new GroupBox();
        lblLabelsCount = new Label();
        lblLabelSize = new Label();
        lblBarcodeReq = new Label();
        lblBarcode = new Label();
        lblScanBarcode = new Label();
        lblProductReq = new Label();
        lblProduct = new Label();
        gbPreview = new GroupBox();
        tlpRoot = new TableLayoutPanel();
        pnlContent = new Panel();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudLabelsCount).BeginInit();
        tlpProductPicker.SuspendLayout();
        gbToolbar.SuspendLayout();
        gbInfo.SuspendLayout();
        gbPreview.SuspendLayout();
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
        // btnPrint
        // 
        btnPrint.AutoSize = true;
        btnPrint.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnPrint.BackColor = Color.FromArgb(23, 162, 184);
        btnPrint.Cursor = Cursors.Hand;
        btnPrint.FlatAppearance.BorderSize = 0;
        btnPrint.FlatStyle = FlatStyle.Flat;
        btnPrint.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPrint.ForeColor = Color.White;
        btnPrint.Location = new Point(688, 27);
        btnPrint.MaximumSize = new Size(0, 35);
        btnPrint.MinimumSize = new Size(0, 35);
        btnPrint.Name = "btnPrint";
        btnPrint.Padding = new Padding(12, 0, 12, 0);
        btnPrint.Size = new Size(229, 35);
        btnPrint.TabIndex = 0;
        btnPrint.Text = "🖨 طباعة الملصقات";
        tooltip.SetToolTip(btnPrint, "طباعة الملصقات (نسخة تجريبية)");
        btnPrint.UseVisualStyleBackColor = false;
        btnPrint.Click += btnPrint_Click;
        // 
        // btnClose
        // 
        btnClose.AutoSize = true;
        btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btnClose.BackColor = Color.FromArgb(108, 117, 125);
        btnClose.Cursor = Cursors.Hand;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnClose.ForeColor = Color.White;
        btnClose.Location = new Point(553, 27);
        btnClose.MaximumSize = new Size(0, 35);
        btnClose.MinimumSize = new Size(0, 35);
        btnClose.Name = "btnClose";
        btnClose.Padding = new Padding(12, 0, 12, 0);
        btnClose.Size = new Size(129, 35);
        btnClose.TabIndex = 1;
        btnClose.Text = "✖ إغلاق";
        tooltip.SetToolTip(btnClose, "إغلاق النافذة (Esc)");
        btnClose.UseVisualStyleBackColor = false;
        btnClose.Click += btnClose_Click;
        // 
        // txtSelectedProduct
        // 
        txtSelectedProduct.BackColor = Color.White;
        txtSelectedProduct.BorderStyle = BorderStyle.FixedSingle;
        txtSelectedProduct.Dock = DockStyle.Fill;
        txtSelectedProduct.Font = new Font("Tahoma", 10F);
        txtSelectedProduct.ForeColor = Color.FromArgb(33, 37, 41);
        txtSelectedProduct.Location = new Point(180, 0);
        txtSelectedProduct.Margin = new Padding(0);
        txtSelectedProduct.Name = "txtSelectedProduct";
        txtSelectedProduct.PlaceholderText = "— اختر صنفاً —";
        txtSelectedProduct.ReadOnly = true;
        txtSelectedProduct.Size = new Size(304, 32);
        txtSelectedProduct.TabIndex = 0;
        txtSelectedProduct.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtSelectedProduct, "الصنف المختار لطباعة باركود الملصق");
        // 
        // btnPickProduct
        // 
        btnPickProduct.BackColor = Color.FromArgb(23, 162, 184);
        btnPickProduct.Cursor = Cursors.Hand;
        btnPickProduct.Dock = DockStyle.Fill;
        btnPickProduct.FlatAppearance.BorderSize = 0;
        btnPickProduct.FlatStyle = FlatStyle.Flat;
        btnPickProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        btnPickProduct.ForeColor = Color.White;
        btnPickProduct.Location = new Point(0, 0);
        btnPickProduct.Margin = new Padding(0);
        btnPickProduct.Name = "btnPickProduct";
        btnPickProduct.Padding = new Padding(12, 0, 12, 0);
        btnPickProduct.Size = new Size(180, 32);
        btnPickProduct.TabIndex = 1;
        btnPickProduct.Text = "✅ اختيار صنف";
        tooltip.SetToolTip(btnPickProduct, "اختيار الصنف من قائمة الأصناف بالبحث");
        btnPickProduct.UseVisualStyleBackColor = false;
        btnPickProduct.Click += btnPickProduct_Click;
        // 
        // txtBarcode
        // 
        txtBarcode.BackColor = Color.White;
        txtBarcode.Font = new Font("Tahoma", 10F);
        txtBarcode.ForeColor = Color.FromArgb(33, 37, 41);
        txtBarcode.Location = new Point(86, 85);
        txtBarcode.Name = "txtBarcode";
        txtBarcode.Size = new Size(482, 32);
        txtBarcode.TabIndex = 3;
        txtBarcode.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(txtBarcode, "امسح الباركود ثم Enter — يُحدَّد الصنف فوراً ويبقى الحقل جاهزاً للمسح التالي");
        txtBarcode.KeyDown += txtBarcode_KeyDown;
        // 
        // lblBarcodeValue
        // 
        lblBarcodeValue.BackColor = Color.White;
        lblBarcodeValue.BorderStyle = BorderStyle.FixedSingle;
        lblBarcodeValue.Font = new Font("Consolas", 10F, FontStyle.Bold);
        lblBarcodeValue.ForeColor = Color.FromArgb(33, 37, 41);
        lblBarcodeValue.Location = new Point(86, 120);
        lblBarcodeValue.Name = "lblBarcodeValue";
        lblBarcodeValue.Size = new Size(480, 28);
        lblBarcodeValue.TabIndex = 5;
        lblBarcodeValue.Text = "----------";
        lblBarcodeValue.TextAlign = ContentAlignment.MiddleCenter;
        tooltip.SetToolTip(lblBarcodeValue, "باركود الوحدة الممسوحة (أو باركود الوحدة الأساسية عند الاختيار من القائمة)");
        // 
        // nudLabelsCount
        // 
        nudLabelsCount.BackColor = Color.White;
        nudLabelsCount.Font = new Font("Tahoma", 10F);
        nudLabelsCount.ForeColor = Color.FromArgb(33, 37, 41);
        nudLabelsCount.Location = new Point(84, 151);
        nudLabelsCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
        nudLabelsCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudLabelsCount.Name = "nudLabelsCount";
        nudLabelsCount.Size = new Size(158, 32);
        nudLabelsCount.TabIndex = 7;
        nudLabelsCount.TextAlign = HorizontalAlignment.Center;
        tooltip.SetToolTip(nudLabelsCount, "عدد ملصقات الباركود المطلوب طباعتها (1 - 1000)");
        nudLabelsCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // cmbLabelSize
        // 
        cmbLabelSize.BackColor = Color.White;
        cmbLabelSize.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLabelSize.FlatStyle = FlatStyle.Flat;
        cmbLabelSize.Font = new Font("Tahoma", 10F);
        cmbLabelSize.ForeColor = Color.FromArgb(33, 37, 41);
        cmbLabelSize.FormattingEnabled = true;
        cmbLabelSize.Items.AddRange(new object[] { "صغير", "متوسط", "كبير" });
        cmbLabelSize.Location = new Point(402, 151);
        cmbLabelSize.Name = "cmbLabelSize";
        cmbLabelSize.Size = new Size(164, 32);
        cmbLabelSize.TabIndex = 9;
        tooltip.SetToolTip(cmbLabelSize, "اختر حجم ملصق الباركود");
        // 
        // pnlBarcodePreview
        // 
        pnlBarcodePreview.BackColor = Color.FromArgb(170, 220, 170);
        pnlBarcodePreview.BorderStyle = BorderStyle.FixedSingle;
        pnlBarcodePreview.Dock = DockStyle.Fill;
        pnlBarcodePreview.Location = new Point(8, 33);
        pnlBarcodePreview.Name = "pnlBarcodePreview";
        pnlBarcodePreview.Size = new Size(924, 349);
        pnlBarcodePreview.TabIndex = 0;
        tooltip.SetToolTip(pnlBarcodePreview, "معاينة الباركود قبل الطباعة");
        pnlBarcodePreview.Paint += pnlBarcodePreview_Paint;
        // 
        // tlpProductPicker
        // 
        tlpProductPicker.ColumnCount = 2;
        tlpProductPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpProductPicker.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        tlpProductPicker.Controls.Add(txtSelectedProduct, 0, 0);
        tlpProductPicker.Controls.Add(btnPickProduct, 1, 0);
        tlpProductPicker.Location = new Point(84, 50);
        tlpProductPicker.Margin = new Padding(0);
        tlpProductPicker.Name = "tlpProductPicker";
        tlpProductPicker.RightToLeft = RightToLeft.Yes;
        tlpProductPicker.RowCount = 1;
        tlpProductPicker.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpProductPicker.Size = new Size(484, 32);
        tlpProductPicker.TabIndex = 1;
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
        lblMode.Size = new Size(940, 42);
        lblMode.TabIndex = 0;
        lblMode.Text = "طباعة باركود الأصناف";
        lblMode.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // gbToolbar
        // 
        gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
        gbToolbar.Controls.Add(btnClose);
        gbToolbar.Controls.Add(btnPrint);
        gbToolbar.Dock = DockStyle.Top;
        gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
        gbToolbar.Location = new Point(0, 42);
        gbToolbar.Name = "gbToolbar";
        gbToolbar.Padding = new Padding(8);
        gbToolbar.Size = new Size(940, 68);
        gbToolbar.TabIndex = 1;
        gbToolbar.TabStop = false;
        gbToolbar.Text = "أوامر الملصق";
        // 
        // gbInfo
        // 
        gbInfo.BackColor = Color.FromArgb(170, 220, 170);
        gbInfo.Controls.Add(cmbLabelSize);
        gbInfo.Controls.Add(lblLabelsCount);
        gbInfo.Controls.Add(lblLabelSize);
        gbInfo.Controls.Add(nudLabelsCount);
        gbInfo.Controls.Add(lblBarcodeValue);
        gbInfo.Controls.Add(lblBarcodeReq);
        gbInfo.Controls.Add(lblBarcode);
        gbInfo.Controls.Add(txtBarcode);
        gbInfo.Controls.Add(lblScanBarcode);
        gbInfo.Controls.Add(tlpProductPicker);
        gbInfo.Controls.Add(lblProductReq);
        gbInfo.Controls.Add(lblProduct);
        gbInfo.Dock = DockStyle.Top;
        gbInfo.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbInfo.ForeColor = Color.FromArgb(33, 37, 41);
        gbInfo.Location = new Point(0, 110);
        gbInfo.Name = "gbInfo";
        gbInfo.Padding = new Padding(8);
        gbInfo.RightToLeft = RightToLeft.Yes;
        gbInfo.Size = new Size(940, 200);
        gbInfo.TabIndex = 2;
        gbInfo.TabStop = false;
        gbInfo.Text = "بيانات الملصق";
        // 
        // lblLabelsCount
        // 
        lblLabelsCount.AutoSize = true;
        lblLabelsCount.Font = new Font("Tahoma", 10F);
        lblLabelsCount.ForeColor = Color.FromArgb(33, 37, 41);
        lblLabelsCount.Location = new Point(248, 155);
        lblLabelsCount.Name = "lblLabelsCount";
        lblLabelsCount.Size = new Size(132, 24);
        lblLabelsCount.TabIndex = 6;
        lblLabelsCount.Text = "عدد الملصقات:";
        lblLabelsCount.Click += lblLabelsCount_Click;
        // 
        // lblLabelSize
        // 
        lblLabelSize.AutoSize = true;
        lblLabelSize.Font = new Font("Tahoma", 10F);
        lblLabelSize.ForeColor = Color.FromArgb(33, 37, 41);
        lblLabelSize.Location = new Point(572, 155);
        lblLabelSize.Name = "lblLabelSize";
        lblLabelSize.Size = new Size(127, 24);
        lblLabelSize.TabIndex = 8;
        lblLabelSize.Text = "حجم الملصق:";
        // 
        // lblBarcodeReq
        // 
        lblBarcodeReq.AutoSize = true;
        lblBarcodeReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblBarcodeReq.ForeColor = Color.Red;
        lblBarcodeReq.Location = new Point(572, 124);
        lblBarcodeReq.Name = "lblBarcodeReq";
        lblBarcodeReq.Size = new Size(23, 24);
        lblBarcodeReq.TabIndex = 21;
        lblBarcodeReq.Text = "*";
        // 
        // lblBarcode
        // 
        lblBarcode.AutoSize = true;
        lblBarcode.Font = new Font("Tahoma", 10F);
        lblBarcode.ForeColor = Color.FromArgb(33, 37, 41);
        lblBarcode.Location = new Point(598, 124);
        lblBarcode.Name = "lblBarcode";
        lblBarcode.Size = new Size(76, 24);
        lblBarcode.TabIndex = 4;
        lblBarcode.Text = "الباركود:";
        // 
        // lblScanBarcode
        // 
        lblScanBarcode.AutoSize = true;
        lblScanBarcode.Font = new Font("Tahoma", 10F);
        lblScanBarcode.ForeColor = Color.FromArgb(33, 37, 41);
        lblScanBarcode.Location = new Point(572, 81);
        lblScanBarcode.Name = "lblScanBarcode";
        lblScanBarcode.Size = new Size(345, 24);
        lblScanBarcode.TabIndex = 2;
        lblScanBarcode.Text = "بحث بالباركود (امسح أو اكتب ثم Enter):";
        // 
        // lblProductReq
        // 
        lblProductReq.AutoSize = true;
        lblProductReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        lblProductReq.ForeColor = Color.Red;
        lblProductReq.Location = new Point(572, 54);
        lblProductReq.Name = "lblProductReq";
        lblProductReq.Size = new Size(23, 24);
        lblProductReq.TabIndex = 20;
        lblProductReq.Text = "*";
        // 
        // lblProduct
        // 
        lblProduct.AutoSize = true;
        lblProduct.Font = new Font("Tahoma", 10F);
        lblProduct.ForeColor = Color.FromArgb(33, 37, 41);
        lblProduct.Location = new Point(598, 54);
        lblProduct.Name = "lblProduct";
        lblProduct.Size = new Size(68, 24);
        lblProduct.TabIndex = 0;
        lblProduct.Text = "الصنف:";
        lblProduct.Click += lblProduct_Click;
        // 
        // gbPreview
        // 
        gbPreview.BackColor = Color.FromArgb(170, 220, 170);
        gbPreview.Controls.Add(pnlBarcodePreview);
        gbPreview.Dock = DockStyle.Fill;
        gbPreview.Font = new Font("Tahoma", 10F, FontStyle.Bold);
        gbPreview.ForeColor = Color.FromArgb(33, 37, 41);
        gbPreview.Location = new Point(0, 310);
        gbPreview.Name = "gbPreview";
        gbPreview.Padding = new Padding(8);
        gbPreview.RightToLeft = RightToLeft.Yes;
        gbPreview.Size = new Size(940, 390);
        gbPreview.TabIndex = 3;
        gbPreview.TabStop = false;
        gbPreview.Text = "معاينة الملصق";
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
        tlpRoot.Size = new Size(940, 700);
        tlpRoot.TabIndex = 0;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Color.FromArgb(170, 220, 170);
        pnlContent.Controls.Add(gbPreview);
        pnlContent.Controls.Add(gbInfo);
        pnlContent.Controls.Add(gbToolbar);
        pnlContent.Controls.Add(lblMode);
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 0);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Size = new Size(940, 700);
        pnlContent.TabIndex = 0;
        // 
        // frmInventoryBarcode
        // 
        AcceptButton = btnPrint;
        AutoScaleMode = AutoScaleMode.None;
        AutoValidate = AutoValidate.EnableAllowFocusChange;
        BackColor = Color.FromArgb(170, 220, 170);
        CancelButton = btnClose;
        ClientSize = new Size(940, 700);
        Controls.Add(tlpRoot);
        Font = new Font("Tahoma", 12F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Name = "frmInventoryBarcode";
        RightToLeft = RightToLeft.Yes;
        RightToLeftLayout = true;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "طباعة باركود";
        Load += frmInventoryBarcode_Load;
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudLabelsCount).EndInit();
        tlpProductPicker.ResumeLayout(false);
        tlpProductPicker.PerformLayout();
        gbToolbar.ResumeLayout(false);
        gbToolbar.PerformLayout();
        gbInfo.ResumeLayout(false);
        gbInfo.PerformLayout();
        gbPreview.ResumeLayout(false);
        tlpRoot.ResumeLayout(false);
        pnlContent.ResumeLayout(false);
        ResumeLayout(false);
    }

    private ErrorProvider errorProvider;
    private ToolTip tooltip;
    private Label lblMode;
    private GroupBox gbToolbar;
    private Button btnPrint;
    private Button btnClose;
    private GroupBox gbInfo;
    private Label lblProduct;
    private Label lblProductReq;
    private TableLayoutPanel tlpProductPicker;
    private TextBox txtSelectedProduct;
    private Button btnPickProduct;
    private Label lblScanBarcode;
    private TextBox txtBarcode;
    private Label lblBarcode;
    private Label lblBarcodeReq;
    private Label lblBarcodeValue;
    private Label lblLabelsCount;
    private NumericUpDown nudLabelsCount;
    private Label lblLabelSize;
    private ComboBox cmbLabelSize;
    private GroupBox gbPreview;
    private Panel pnlBarcodePreview;
    private TableLayoutPanel tlpRoot;
    private Panel pnlContent;
}
