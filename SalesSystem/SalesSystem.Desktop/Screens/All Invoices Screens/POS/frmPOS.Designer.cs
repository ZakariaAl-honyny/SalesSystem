namespace SalesSystem.Desktop.Screens.POS.Forms
{
    partial class frmPOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblMode = new Label();
            lblInvoiceInfo = new Label();
            gbToolbar = new GroupBox();
            flpToolbar = new FlowLayoutPanel();
            btnSave = new Button();
            btnNew = new Button();
            btnClose = new Button();
            gbSalesCommands = new GroupBox();
            pnlTop = new Panel();
            flpTopBar = new FlowLayoutPanel();
            flpBarcode = new FlowLayoutPanel();
            lblBarcodeCaption = new Label();
            flpProductSearch = new FlowLayoutPanel();
            txtBarcode = new TextBox();
            flpCategory = new FlowLayoutPanel();
            lblProductSearchCaption = new Label();
            txtProductSearch = new TextBox();
            lblCategoryCaption = new Label();
            cbCategory = new ComboBox();
            btnRefreshCatalog = new Button();
            gbCustomerPayment = new GroupBox();
            pnlPayment = new Panel();
            flpPayment = new FlowLayoutPanel();
            flpCustomer = new FlowLayoutPanel();
            lblCustomerCaption = new Label();
            lblCustomerCaptionReq = new Label();
            txtSelectedCustomer = new TextBox();
            btnPickCustomer = new Button();
            flpWarehouse = new FlowLayoutPanel();
            lblWarehouseCaption = new Label();
            lblWarehouseCaptionReq = new Label();
            cbWarehouse = new ComboBox();
            flpCashBox = new FlowLayoutPanel();
            lblCashBoxCaption = new Label();
            lblCashBoxCaptionReq = new Label();
            cbCashBox = new ComboBox();
            rbtnCash = new RadioButton();
            rbtnCredit = new RadioButton();
            rbtnMixed = new RadioButton();
            flpPaid = new FlowLayoutPanel();
            lblPaidCaption = new Label();
            numPaid = new NumericUpDown();
            lblRemaining = new Label();
            gbCart = new GroupBox();
            pnlCart = new Panel();
            dgvCart = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colProduct = new DataGridViewTextBoxColumn();
            colBarcode = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            colDiscount = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            pnlProducts = new Panel();
            flpProducts = new FlowLayoutPanel();
            pnlLine = new Panel();
            flpLine = new FlowLayoutPanel();
            flpQty = new FlowLayoutPanel();
            lblSelectedProduct = new Label();
            lblQtyCaption = new Label();
            numQty = new NumericUpDown();
            flpPrice = new FlowLayoutPanel();
            lblPriceCaption = new Label();
            cbUnitPrice = new ComboBox();
            flpLineDiscount = new FlowLayoutPanel();
            lblLineDiscountCaption = new Label();
            numLineDiscount = new NumericUpDown();
            btnApplyLine = new Button();
            btnRemoveLine = new Button();
            btnToggleGridEdit = new Button();
            gbTotals = new GroupBox();
            pnlTotals = new Panel();
            flpTotals = new FlowLayoutPanel();
            lblSubTotal = new Label();
            lblDiscountTotal = new Label();
            lblNetTotal = new Label();
            flpInvoiceDiscount = new FlowLayoutPanel();
            lblInvoiceDiscountCaption = new Label();
            numInvoiceDiscount = new NumericUpDown();
            lblTafqit = new Label();
            toolTip = new ToolTip(components);
            errorProvider = new ErrorProvider(components);
            tlpRoot = new TableLayoutPanel();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            gbSalesCommands.SuspendLayout();
            pnlTop.SuspendLayout();
            flpTopBar.SuspendLayout();
            flpBarcode.SuspendLayout();
            flpProductSearch.SuspendLayout();
            flpCategory.SuspendLayout();
            gbCustomerPayment.SuspendLayout();
            pnlPayment.SuspendLayout();
            flpPayment.SuspendLayout();
            flpCustomer.SuspendLayout();
            flpWarehouse.SuspendLayout();
            flpCashBox.SuspendLayout();
            flpPaid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPaid).BeginInit();
            gbCart.SuspendLayout();
            pnlCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlProducts.SuspendLayout();
            pnlLine.SuspendLayout();
            flpLine.SuspendLayout();
            flpQty.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            flpPrice.SuspendLayout();
            flpLineDiscount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLineDiscount).BeginInit();
            gbTotals.SuspendLayout();
            pnlTotals.SuspendLayout();
            flpTotals.SuspendLayout();
            flpInvoiceDiscount.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).BeginInit();
            gbToolbar.SuspendLayout();
            flpToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            tlpRoot.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(170, 220, 170);
            pnlHeader.Controls.Add(lblMode);
            pnlHeader.Controls.Add(lblInvoiceInfo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(8, 6, 8, 4);
            pnlHeader.Size = new Size(1381, 71);
            pnlHeader.TabIndex = 0;
            // 
            // lblMode
            // 
            lblMode.BackColor = Color.FromArgb(14, 165, 103);
            lblMode.Dock = DockStyle.Top;
            lblMode.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(8, 6);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(1365, 30);
            lblMode.TabIndex = 0;
            lblMode.Text = "نقطة البيع — فاتورة جديدة";
            lblMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblInvoiceInfo
            // 
            lblInvoiceInfo.BackColor = Color.FromArgb(14, 165, 103);
            lblInvoiceInfo.Dock = DockStyle.Bottom;
            lblInvoiceInfo.Font = new Font("Tahoma", 9F);
            lblInvoiceInfo.ForeColor = Color.White;
            lblInvoiceInfo.Location = new Point(8, 36);
            lblInvoiceInfo.Name = "lblInvoiceInfo";
            lblInvoiceInfo.Size = new Size(1365, 31);
            lblInvoiceInfo.TabIndex = 1;
            lblInvoiceInfo.Text = "التاريخ: —   |   المخزن: —   |   الصندوق: —";
            lblInvoiceInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // gbToolbar
            // 
            gbToolbar.BackColor = Color.FromArgb(170, 220, 170);
            gbToolbar.Controls.Add(flpToolbar);
            gbToolbar.Dock = DockStyle.Top;
            gbToolbar.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbToolbar.ForeColor = Color.FromArgb(33, 37, 41);
            gbToolbar.Location = new Point(0, 71);
            gbToolbar.Name = "gbToolbar";
            gbToolbar.Padding = new Padding(6, 4, 6, 4);
            gbToolbar.Size = new Size(1381, 85);
            gbToolbar.TabIndex = 1;
            gbToolbar.TabStop = false;
            gbToolbar.Text = "أوامر الشاشة";
            // 
            // flpToolbar
            // 
            flpToolbar.BackColor = Color.FromArgb(170, 220, 170);
            flpToolbar.Controls.Add(btnSave);
            flpToolbar.Controls.Add(btnNew);
            flpToolbar.Controls.Add(btnClose);
            flpToolbar.Dock = DockStyle.Fill;
            flpToolbar.Location = new Point(6, 29);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new Padding(6, 0, 6, 0);
            flpToolbar.Size = new Size(1369, 52);
            flpToolbar.TabIndex = 0;
            flpToolbar.WrapContents = false;
            // 
            // gbSalesCommands
            // 
            gbSalesCommands.BackColor = Color.FromArgb(170, 220, 170);
            gbSalesCommands.Controls.Add(pnlTop);
            gbSalesCommands.Dock = DockStyle.Top;
            gbSalesCommands.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbSalesCommands.ForeColor = Color.FromArgb(33, 37, 41);
            gbSalesCommands.Location = new Point(0, 156);
            gbSalesCommands.Name = "gbSalesCommands";
            gbSalesCommands.Padding = new Padding(6, 22, 6, 6);
            gbSalesCommands.Size = new Size(1381, 108);
            gbSalesCommands.TabIndex = 2;
            gbSalesCommands.TabStop = false;
            gbSalesCommands.Text = "أوامر البيع";
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(170, 220, 170);
            pnlTop.Controls.Add(flpTopBar);
            pnlTop.Dock = DockStyle.Fill;
            pnlTop.Location = new Point(6, 47);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(6, 4, 6, 4);
            pnlTop.Size = new Size(1369, 55);
            pnlTop.TabIndex = 0;
            // 
            // flpTopBar
            // 
            flpTopBar.BackColor = Color.FromArgb(170, 220, 170);
            flpTopBar.Controls.Add(flpBarcode);
            flpTopBar.Controls.Add(flpProductSearch);
            flpTopBar.Controls.Add(flpCategory);
            flpTopBar.Controls.Add(btnRefreshCatalog);
            flpTopBar.Dock = DockStyle.Fill;
            flpTopBar.Location = new Point(6, 4);
            flpTopBar.Name = "flpTopBar";
            flpTopBar.Size = new Size(1357, 47);
            flpTopBar.TabIndex = 0;
            flpTopBar.WrapContents = false;
            // 
            // flpBarcode
            // 
            flpBarcode.AutoSize = true;
            flpBarcode.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpBarcode.BackColor = Color.FromArgb(170, 220, 170);
            flpBarcode.Controls.Add(lblBarcodeCaption);
            flpBarcode.Location = new Point(1251, 4);
            flpBarcode.Margin = new Padding(4);
            flpBarcode.Name = "flpBarcode";
            flpBarcode.Size = new Size(102, 37);
            flpBarcode.TabIndex = 0;
            flpBarcode.WrapContents = false;
            // 
            // lblBarcodeCaption
            // 
            lblBarcodeCaption.AutoSize = true;
            lblBarcodeCaption.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblBarcodeCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblBarcodeCaption.Location = new Point(4, 10);
            lblBarcodeCaption.Margin = new Padding(0, 10, 4, 0);
            lblBarcodeCaption.Name = "lblBarcodeCaption";
            lblBarcodeCaption.Size = new Size(98, 27);
            lblBarcodeCaption.TabIndex = 0;
            lblBarcodeCaption.Text = "الباركود:";
            lblBarcodeCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpProductSearch
            // 
            flpProductSearch.AutoSize = true;
            flpProductSearch.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpProductSearch.BackColor = Color.FromArgb(170, 220, 170);
            flpProductSearch.Controls.Add(txtBarcode);
            flpProductSearch.Location = new Point(929, 4);
            flpProductSearch.Margin = new Padding(4);
            flpProductSearch.Name = "flpProductSearch";
            flpProductSearch.Size = new Size(314, 42);
            flpProductSearch.TabIndex = 1;
            flpProductSearch.WrapContents = false;
            // 
            // txtBarcode
            // 
            txtBarcode.BackColor = Color.White;
            txtBarcode.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtBarcode.ForeColor = Color.FromArgb(33, 37, 41);
            txtBarcode.Location = new Point(4, 3);
            txtBarcode.Margin = new Padding(4, 3, 4, 3);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "امسح الباركود ثم اضغط Enter";
            txtBarcode.Size = new Size(306, 36);
            txtBarcode.TabIndex = 1;
            txtBarcode.TextAlign = HorizontalAlignment.Center;
            // 
            // flpCategory
            // 
            flpCategory.AutoSize = true;
            flpCategory.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCategory.BackColor = Color.FromArgb(170, 220, 170);
            flpCategory.Controls.Add(lblProductSearchCaption);
            flpCategory.Controls.Add(txtProductSearch);
            flpCategory.Controls.Add(lblCategoryCaption);
            flpCategory.Controls.Add(cbCategory);
            flpCategory.Location = new Point(307, 4);
            flpCategory.Margin = new Padding(4);
            flpCategory.Name = "flpCategory";
            flpCategory.Size = new Size(614, 40);
            flpCategory.TabIndex = 2;
            flpCategory.WrapContents = false;
            // 
            // lblProductSearchCaption
            // 
            lblProductSearchCaption.AutoSize = true;
            lblProductSearchCaption.Font = new Font("Tahoma", 10F);
            lblProductSearchCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblProductSearchCaption.Location = new Point(490, 8);
            lblProductSearchCaption.Margin = new Padding(0, 8, 4, 0);
            lblProductSearchCaption.Name = "lblProductSearchCaption";
            lblProductSearchCaption.Size = new Size(124, 24);
            lblProductSearchCaption.TabIndex = 0;
            lblProductSearchCaption.Text = "بحث الأصناف:";
            lblProductSearchCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtProductSearch
            // 
            txtProductSearch.BackColor = Color.White;
            txtProductSearch.Font = new Font("Tahoma", 11F);
            txtProductSearch.ForeColor = Color.FromArgb(33, 37, 41);
            txtProductSearch.Location = new Point(254, 3);
            txtProductSearch.Margin = new Padding(4, 3, 4, 3);
            txtProductSearch.Name = "txtProductSearch";
            txtProductSearch.PlaceholderText = "اسم الصنف أو التصنيف";
            txtProductSearch.Size = new Size(228, 34);
            txtProductSearch.TabIndex = 1;
            // 
            // lblCategoryCaption
            // 
            lblCategoryCaption.AutoSize = true;
            lblCategoryCaption.Font = new Font("Tahoma", 10F);
            lblCategoryCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblCategoryCaption.Location = new Point(168, 8);
            lblCategoryCaption.Margin = new Padding(0, 8, 4, 0);
            lblCategoryCaption.Name = "lblCategoryCaption";
            lblCategoryCaption.Size = new Size(82, 24);
            lblCategoryCaption.TabIndex = 0;
            lblCategoryCaption.Text = "التصنيف:";
            lblCategoryCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbCategory
            // 
            cbCategory.BackColor = Color.White;
            cbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategory.FlatStyle = FlatStyle.Flat;
            cbCategory.Font = new Font("Tahoma", 10F);
            cbCategory.ForeColor = Color.FromArgb(33, 37, 41);
            cbCategory.FormattingEnabled = true;
            cbCategory.Location = new Point(4, 3);
            cbCategory.Margin = new Padding(4, 3, 4, 3);
            cbCategory.Name = "cbCategory";
            cbCategory.Size = new Size(156, 32);
            cbCategory.TabIndex = 1;
            // 
            // btnRefreshCatalog
            // 
            btnRefreshCatalog.BackColor = Color.FromArgb(23, 162, 184);
            btnRefreshCatalog.Cursor = Cursors.Hand;
            btnRefreshCatalog.FlatAppearance.BorderColor = Color.FromArgb(205, 225, 205);
            btnRefreshCatalog.FlatStyle = FlatStyle.Flat;
            btnRefreshCatalog.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRefreshCatalog.ForeColor = Color.White;
            btnRefreshCatalog.Location = new Point(157, 4);
            btnRefreshCatalog.Margin = new Padding(4);
            btnRefreshCatalog.Name = "btnRefreshCatalog";
            btnRefreshCatalog.Size = new Size(142, 40);
            btnRefreshCatalog.TabIndex = 3;
            btnRefreshCatalog.Text = "🔄 تحديث الأصناف [F5]";
            btnRefreshCatalog.UseVisualStyleBackColor = false;
            // 
            // gbCustomerPayment
            // 
            gbCustomerPayment.BackColor = Color.FromArgb(170, 220, 170);
            gbCustomerPayment.Controls.Add(pnlPayment);
            gbCustomerPayment.Dock = DockStyle.Top;
            gbCustomerPayment.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbCustomerPayment.ForeColor = Color.FromArgb(33, 37, 41);
            gbCustomerPayment.Location = new Point(0, 264);
            gbCustomerPayment.Name = "gbCustomerPayment";
            gbCustomerPayment.Padding = new Padding(6, 22, 6, 6);
            gbCustomerPayment.Size = new Size(1381, 96);
            gbCustomerPayment.TabIndex = 3;
            gbCustomerPayment.TabStop = false;
            gbCustomerPayment.Text = "العميل والدفع";
            // 
            // pnlPayment
            // 
            pnlPayment.BackColor = Color.FromArgb(170, 220, 170);
            pnlPayment.Controls.Add(flpPayment);
            pnlPayment.Dock = DockStyle.Fill;
            pnlPayment.Location = new Point(6, 47);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Padding = new Padding(6, 4, 6, 4);
            pnlPayment.Size = new Size(1369, 43);
            pnlPayment.TabIndex = 0;
            // 
            // flpPayment
            // 
            flpPayment.BackColor = Color.FromArgb(170, 220, 170);
            flpPayment.Controls.Add(flpCustomer);
            flpPayment.Controls.Add(flpWarehouse);
            flpPayment.Controls.Add(flpCashBox);
            flpPayment.Controls.Add(rbtnCash);
            flpPayment.Controls.Add(rbtnCredit);
            flpPayment.Controls.Add(rbtnMixed);
            flpPayment.Controls.Add(flpPaid);
            flpPayment.Controls.Add(lblRemaining);
            flpPayment.Dock = DockStyle.Fill;
            flpPayment.Location = new Point(6, 4);
            flpPayment.Name = "flpPayment";
            flpPayment.Size = new Size(1357, 35);
            flpPayment.TabIndex = 0;
            flpPayment.WrapContents = false;
            // 
            // flpCustomer
            // 
            flpCustomer.AutoSize = true;
            flpCustomer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCustomer.BackColor = Color.FromArgb(170, 220, 170);
            flpCustomer.Controls.Add(lblCustomerCaption);
            flpCustomer.Controls.Add(lblCustomerCaptionReq);
            flpCustomer.Controls.Add(txtSelectedCustomer);
            flpCustomer.Controls.Add(btnPickCustomer);
            flpCustomer.Location = new Point(1090, 4);
            flpCustomer.Margin = new Padding(4);
            flpCustomer.Name = "flpCustomer";
            flpCustomer.Size = new Size(265, 38);
            flpCustomer.TabIndex = 0;
            flpCustomer.WrapContents = false;
            // 
            // lblCustomerCaption
            // 
            lblCustomerCaption.AutoSize = true;
            lblCustomerCaption.Font = new Font("Tahoma", 10F);
            lblCustomerCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblCustomerCaption.Location = new Point(192, 6);
            lblCustomerCaption.Margin = new Padding(0, 6, 4, 0);
            lblCustomerCaption.Name = "lblCustomerCaption";
            lblCustomerCaption.Size = new Size(71, 24);
            lblCustomerCaption.TabIndex = 0;
            lblCustomerCaption.Text = "العميل:";
            lblCustomerCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCustomerCaptionReq
            // 
            lblCustomerCaptionReq.AutoSize = true;
            lblCustomerCaptionReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblCustomerCaptionReq.ForeColor = System.Drawing.Color.Red;
            lblCustomerCaptionReq.Location = new Point(174, 6);
            lblCustomerCaptionReq.Margin = new Padding(0, 6, 4, 0);
            lblCustomerCaptionReq.Name = "lblCustomerCaptionReq";
            lblCustomerCaptionReq.Size = new Size(23, 24);
            lblCustomerCaptionReq.TabIndex = 20;
            lblCustomerCaptionReq.Text = "*";
            // 
            // txtSelectedCustomer
            // 
            txtSelectedCustomer.BackColor = Color.White;
            txtSelectedCustomer.BorderStyle = BorderStyle.FixedSingle;
            txtSelectedCustomer.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSelectedCustomer.ForeColor = Color.FromArgb(Convert.ToInt32(33), Convert.ToInt32(37), Convert.ToInt32(41));
            txtSelectedCustomer.Location = new Point(106, 6);
            txtSelectedCustomer.Margin = new Padding(0, 3, 0, 3);
            txtSelectedCustomer.Name = "txtSelectedCustomer";
            txtSelectedCustomer.PlaceholderText = "— اختر عميلاً —";
            txtSelectedCustomer.ReadOnly = true;
            txtSelectedCustomer.Size = new Size(86, 27);
            txtSelectedCustomer.TabIndex = 1;
            txtSelectedCustomer.TabStop = true;
            txtSelectedCustomer.TextAlign = HorizontalAlignment.Right;
            toolTip.SetToolTip(txtSelectedCustomer, "العميل المختار — البيع النقدي بلا اختيار يُسجَّل على «عميل نقدي» تلقائياً");
            // 
            // btnPickCustomer
            // 
            btnPickCustomer.BackColor = Color.FromArgb(Convert.ToInt32(23), Convert.ToInt32(162), Convert.ToInt32(184));
            btnPickCustomer.Cursor = Cursors.Hand;
            btnPickCustomer.FlatAppearance.BorderSize = 0;
            btnPickCustomer.FlatStyle = FlatStyle.Flat;
            btnPickCustomer.Font = new Font("Tahoma", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPickCustomer.ForeColor = Color.White;
            btnPickCustomer.Location = new Point(4, 4);
            btnPickCustomer.Margin = new Padding(2, 3, 2, 3);
            btnPickCustomer.Name = "btnPickCustomer";
            btnPickCustomer.Size = new Size(100, 32);
            btnPickCustomer.TabIndex = 2;
            btnPickCustomer.Text = "✅ اختيار عميل";
            toolTip.SetToolTip(btnPickCustomer, "اختيار العميل من قائمة العملاء بالبحث");
            btnPickCustomer.UseVisualStyleBackColor = false;
            btnPickCustomer.Click += btnPickCustomer_Click;
            // 
            // flpWarehouse
            // 
            flpWarehouse.AutoSize = true;
            flpWarehouse.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpWarehouse.BackColor = Color.FromArgb(170, 220, 170);
            flpWarehouse.Controls.Add(lblWarehouseCaption);
            flpWarehouse.Controls.Add(lblWarehouseCaptionReq);
            flpWarehouse.Controls.Add(cbWarehouse);
            flpWarehouse.Location = new Point(855, 4);
            flpWarehouse.Margin = new Padding(4);
            flpWarehouse.Name = "flpWarehouse";
            flpWarehouse.Size = new Size(227, 38);
            flpWarehouse.TabIndex = 1;
            flpWarehouse.WrapContents = false;
            // 
            // lblWarehouseCaption
            // 
            lblWarehouseCaption.AutoSize = true;
            lblWarehouseCaption.Font = new Font("Tahoma", 10F);
            lblWarehouseCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblWarehouseCaption.Location = new Point(152, 6);
            lblWarehouseCaption.Margin = new Padding(0, 6, 4, 0);
            lblWarehouseCaption.Name = "lblWarehouseCaption";
            lblWarehouseCaption.Size = new Size(75, 24);
            lblWarehouseCaption.TabIndex = 0;
            lblWarehouseCaption.Text = "المخزن:";
            lblWarehouseCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblWarehouseCaptionReq
            // 
            lblWarehouseCaptionReq.AutoSize = true;
            lblWarehouseCaptionReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblWarehouseCaptionReq.ForeColor = System.Drawing.Color.Red;
            lblWarehouseCaptionReq.Location = new Point(134, 6);
            lblWarehouseCaptionReq.Margin = new Padding(0, 6, 4, 0);
            lblWarehouseCaptionReq.Name = "lblWarehouseCaptionReq";
            lblWarehouseCaptionReq.Size = new Size(23, 24);
            lblWarehouseCaptionReq.TabIndex = 21;
            lblWarehouseCaptionReq.Text = "*";
            // 
            // cbWarehouse
            // 
            cbWarehouse.BackColor = Color.White;
            cbWarehouse.DropDownStyle = ComboBoxStyle.DropDownList;
            cbWarehouse.FlatStyle = FlatStyle.Flat;
            cbWarehouse.Font = new Font("Tahoma", 10F);
            cbWarehouse.ForeColor = Color.FromArgb(33, 37, 41);
            cbWarehouse.FormattingEnabled = true;
            cbWarehouse.Location = new Point(4, 3);
            cbWarehouse.Margin = new Padding(4, 3, 4, 3);
            cbWarehouse.Name = "cbWarehouse";
            cbWarehouse.Size = new Size(140, 32);
            cbWarehouse.TabIndex = 1;
            // 
            // flpCashBox
            // 
            flpCashBox.AutoSize = true;
            flpCashBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpCashBox.BackColor = Color.FromArgb(170, 220, 170);
            flpCashBox.Controls.Add(lblCashBoxCaption);
            flpCashBox.Controls.Add(lblCashBoxCaptionReq);
            flpCashBox.Controls.Add(cbCashBox);
            flpCashBox.Location = new Point(619, 4);
            flpCashBox.Margin = new Padding(4);
            flpCashBox.Name = "flpCashBox";
            flpCashBox.Size = new Size(228, 38);
            flpCashBox.TabIndex = 2;
            flpCashBox.WrapContents = false;
            // 
            // lblCashBoxCaption
            // 
            lblCashBoxCaption.AutoSize = true;
            lblCashBoxCaption.Font = new Font("Tahoma", 10F);
            lblCashBoxCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblCashBoxCaption.Location = new Point(142, 6);
            lblCashBoxCaption.Margin = new Padding(0, 6, 4, 0);
            lblCashBoxCaption.Name = "lblCashBoxCaption";
            lblCashBoxCaption.Size = new Size(86, 24);
            lblCashBoxCaption.TabIndex = 0;
            lblCashBoxCaption.Text = "الصندوق:";
            lblCashBoxCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCashBoxCaptionReq
            // 
            lblCashBoxCaptionReq.AutoSize = true;
            lblCashBoxCaptionReq.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblCashBoxCaptionReq.ForeColor = System.Drawing.Color.Red;
            lblCashBoxCaptionReq.Location = new Point(124, 6);
            lblCashBoxCaptionReq.Margin = new Padding(0, 6, 4, 0);
            lblCashBoxCaptionReq.Name = "lblCashBoxCaptionReq";
            lblCashBoxCaptionReq.Size = new Size(23, 24);
            lblCashBoxCaptionReq.TabIndex = 22;
            lblCashBoxCaptionReq.Text = "*";
            // 
            // cbCashBox
            // 
            cbCashBox.BackColor = Color.White;
            cbCashBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCashBox.FlatStyle = FlatStyle.Flat;
            cbCashBox.Font = new Font("Tahoma", 10F);
            cbCashBox.ForeColor = Color.FromArgb(33, 37, 41);
            cbCashBox.FormattingEnabled = true;
            cbCashBox.Location = new Point(4, 3);
            cbCashBox.Margin = new Padding(4, 3, 4, 3);
            cbCashBox.Name = "cbCashBox";
            cbCashBox.Size = new Size(130, 32);
            cbCashBox.TabIndex = 1;
            // 
            // rbtnCash
            // 
            rbtnCash.AutoSize = true;
            rbtnCash.BackColor = Color.FromArgb(170, 220, 170);
            rbtnCash.Checked = true;
            rbtnCash.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnCash.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnCash.Location = new Point(527, 4);
            rbtnCash.Margin = new Padding(4);
            rbtnCash.Name = "rbtnCash";
            rbtnCash.Size = new Size(84, 28);
            rbtnCash.TabIndex = 3;
            rbtnCash.TabStop = true;
            rbtnCash.Text = "نقدي";
            rbtnCash.UseVisualStyleBackColor = false;
            // 
            // rbtnCredit
            // 
            rbtnCredit.AutoSize = true;
            rbtnCredit.BackColor = Color.FromArgb(170, 220, 170);
            rbtnCredit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnCredit.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnCredit.Location = new Point(447, 4);
            rbtnCredit.Margin = new Padding(4);
            rbtnCredit.Name = "rbtnCredit";
            rbtnCredit.Size = new Size(72, 28);
            rbtnCredit.TabIndex = 4;
            rbtnCredit.Text = "آجل";
            rbtnCredit.UseVisualStyleBackColor = false;
            // 
            // rbtnMixed
            // 
            rbtnMixed.AutoSize = true;
            rbtnMixed.BackColor = Color.FromArgb(170, 220, 170);
            rbtnMixed.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            rbtnMixed.ForeColor = Color.FromArgb(33, 37, 41);
            rbtnMixed.Location = new Point(344, 4);
            rbtnMixed.Margin = new Padding(4);
            rbtnMixed.Name = "rbtnMixed";
            rbtnMixed.Size = new Size(95, 28);
            rbtnMixed.TabIndex = 5;
            rbtnMixed.Text = "مختلط";
            rbtnMixed.UseVisualStyleBackColor = false;
            // 
            // flpPaid
            // 
            flpPaid.AutoSize = true;
            flpPaid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpPaid.BackColor = Color.FromArgb(170, 220, 170);
            flpPaid.Controls.Add(lblPaidCaption);
            flpPaid.Controls.Add(numPaid);
            flpPaid.Location = new Point(164, 4);
            flpPaid.Margin = new Padding(4);
            flpPaid.Name = "flpPaid";
            flpPaid.Size = new Size(172, 38);
            flpPaid.TabIndex = 5;
            flpPaid.WrapContents = false;
            // 
            // lblPaidCaption
            // 
            lblPaidCaption.AutoSize = true;
            lblPaidCaption.Font = new Font("Tahoma", 10F);
            lblPaidCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblPaidCaption.Location = new Point(92, 6);
            lblPaidCaption.Margin = new Padding(0, 6, 4, 0);
            lblPaidCaption.Name = "lblPaidCaption";
            lblPaidCaption.Size = new Size(80, 24);
            lblPaidCaption.TabIndex = 0;
            lblPaidCaption.Text = "المدفوع:";
            lblPaidCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numPaid
            // 
            numPaid.BackColor = Color.White;
            numPaid.DecimalPlaces = 2;
            numPaid.Font = new Font("Tahoma", 10F);
            numPaid.ForeColor = Color.FromArgb(33, 37, 41);
            numPaid.Location = new Point(4, 3);
            numPaid.Margin = new Padding(4, 3, 4, 3);
            numPaid.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numPaid.Name = "numPaid";
            numPaid.Size = new Size(80, 32);
            numPaid.TabIndex = 1;
            numPaid.TextAlign = HorizontalAlignment.Center;
            // 
            // lblRemaining
            // 
            lblRemaining.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            lblRemaining.ForeColor = Color.FromArgb(14, 82, 52);
            lblRemaining.Location = new Point(10, 4);
            lblRemaining.Margin = new Padding(4);
            lblRemaining.Name = "lblRemaining";
            lblRemaining.Size = new Size(146, 34);
            lblRemaining.TabIndex = 6;
            lblRemaining.Text = "الباقي: 0.00";
            lblRemaining.TextAlign = ContentAlignment.MiddleRight;
            // 
            // gbCart
            // 
            gbCart.BackColor = Color.FromArgb(170, 220, 170);
            gbCart.Controls.Add(pnlCart);
            gbCart.Controls.Add(pnlProducts);
            gbCart.Controls.Add(pnlLine);
            gbCart.Dock = DockStyle.Fill;
            gbCart.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbCart.ForeColor = Color.FromArgb(33, 37, 41);
            gbCart.Location = new Point(0, 360);
            gbCart.Name = "gbCart";
            gbCart.Padding = new Padding(6, 22, 6, 6);
            gbCart.Size = new Size(1381, 464);
            gbCart.TabIndex = 4;
            gbCart.TabStop = false;
            gbCart.Text = "سلة الأصناف";
            // 
            // pnlCart
            // 
            pnlCart.BackColor = Color.FromArgb(170, 220, 170);
            pnlCart.Controls.Add(dgvCart);
            pnlCart.Dock = DockStyle.Fill;
            pnlCart.Location = new Point(6, 47);
            pnlCart.Name = "pnlCart";
            pnlCart.Size = new Size(989, 366);
            pnlCart.TabIndex = 0;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 252, 245);
            dgvCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = Color.FromArgb(220, 240, 220);
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(14, 165, 103);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCart.ColumnHeadersHeight = 45;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colProductId, colProduct, colBarcode, colQuantity, colUnitPrice, colDiscount, colTotal });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Tahoma", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(255, 255, 180);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCart.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.GridColor = Color.FromArgb(205, 225, 205);
            dgvCart.Location = new Point(0, 0);
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 62;
            dgvCart.RowTemplate.Height = 32;
            dgvCart.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvCart.Size = new Size(989, 366);
            dgvCart.TabIndex = 0;
            // 
            // colProductId
            // 
            colProductId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProductId.DataPropertyName = "ProductId";
            colProductId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colProductId.FillWeight = 7F;
            colProductId.HeaderText = "رقم الصنف";
            colProductId.MinimumWidth = 60;
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;
            colProductId.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colProduct
            // 
            colProduct.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colProduct.DataPropertyName = "Name";
            colProduct.FillWeight = 28F;
            colProduct.HeaderText = "الصنف";
            colProduct.MinimumWidth = 8;
            colProduct.Name = "colProduct";
            colProduct.ReadOnly = true;
            // 
            // colBarcode
            // 
            colBarcode.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colBarcode.DataPropertyName = "Barcode";
            colBarcode.FillWeight = 16F;
            colBarcode.HeaderText = "الباركود";
            colBarcode.MinimumWidth = 8;
            colBarcode.Name = "colBarcode";
            colBarcode.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.FillWeight = 12F;
            colQuantity.HeaderText = "الكمية";
            colQuantity.MinimumWidth = 8;
            colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            colUnitPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colUnitPrice.DataPropertyName = "UnitPrice";
            colUnitPrice.FillWeight = 14F;
            colUnitPrice.HeaderText = "سعر الوحدة";
            colUnitPrice.MinimumWidth = 8;
            colUnitPrice.Name = "colUnitPrice";
            // 
            // colDiscount
            // 
            colDiscount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDiscount.DataPropertyName = "Discount";
            colDiscount.FillWeight = 12F;
            colDiscount.HeaderText = "الخصم";
            colDiscount.MinimumWidth = 8;
            colDiscount.Name = "colDiscount";
            // 
            // colTotal
            // 
            colTotal.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTotal.DataPropertyName = "LineTotal";
            colTotal.FillWeight = 14F;
            colTotal.HeaderText = "الإجمالي";
            colTotal.MinimumWidth = 8;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // pnlProducts
            // 
            pnlProducts.AutoScroll = true;
            pnlProducts.BackColor = Color.FromArgb(170, 220, 170);
            pnlProducts.Controls.Add(flpProducts);
            pnlProducts.Dock = DockStyle.Right;
            pnlProducts.Location = new Point(995, 47);
            pnlProducts.Name = "pnlProducts";
            pnlProducts.Padding = new Padding(4);
            pnlProducts.Size = new Size(380, 366);
            pnlProducts.TabIndex = 1;
            // 
            // flpProducts
            // 
            flpProducts.AutoSize = true;
            flpProducts.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpProducts.BackColor = Color.FromArgb(170, 220, 170);
            flpProducts.Dock = DockStyle.Top;
            flpProducts.FlowDirection = FlowDirection.TopDown;
            flpProducts.Location = new Point(4, 4);
            flpProducts.Name = "flpProducts";
            flpProducts.Padding = new Padding(2);
            flpProducts.Size = new Size(372, 4);
            flpProducts.TabIndex = 0;
            flpProducts.WrapContents = false;
            // 
            // pnlLine
            // 
            pnlLine.BackColor = Color.FromArgb(170, 220, 170);
            pnlLine.Controls.Add(flpLine);
            pnlLine.Dock = DockStyle.Bottom;
            pnlLine.Location = new Point(6, 413);
            pnlLine.Name = "pnlLine";
            pnlLine.Padding = new Padding(6, 4, 6, 4);
            pnlLine.Size = new Size(1369, 62);
            pnlLine.TabIndex = 2;
            // 
            // flpLine
            // 
            flpLine.BackColor = Color.FromArgb(170, 220, 170);
            flpLine.Controls.Add(flpQty);
            flpLine.Controls.Add(flpPrice);
            flpLine.Controls.Add(flpLineDiscount);
            flpLine.Controls.Add(btnApplyLine);
            flpLine.Controls.Add(btnRemoveLine);
            flpLine.Controls.Add(btnToggleGridEdit);
            flpLine.Dock = DockStyle.Fill;
            flpLine.Location = new Point(6, 4);
            flpLine.Name = "flpLine";
            flpLine.Size = new Size(1357, 54);
            flpLine.TabIndex = 0;
            flpLine.WrapContents = false;
            // 
            // flpQty
            // 
            flpQty.AutoSize = true;
            flpQty.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpQty.BackColor = Color.FromArgb(170, 220, 170);
            flpQty.Controls.Add(lblSelectedProduct);
            flpQty.Controls.Add(lblQtyCaption);
            flpQty.Controls.Add(numQty);
            flpQty.Location = new Point(1030, 4);
            flpQty.Margin = new Padding(4);
            flpQty.Name = "flpQty";
            flpQty.Size = new Size(323, 46);
            flpQty.TabIndex = 1;
            flpQty.WrapContents = false;
            // 
            // lblSelectedProduct
            // 
            lblSelectedProduct.AutoEllipsis = true;
            lblSelectedProduct.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            lblSelectedProduct.ForeColor = Color.FromArgb(14, 82, 52);
            lblSelectedProduct.Location = new Point(169, 4);
            lblSelectedProduct.Margin = new Padding(4);
            lblSelectedProduct.Name = "lblSelectedProduct";
            lblSelectedProduct.Size = new Size(150, 38);
            lblSelectedProduct.TabIndex = 0;
            lblSelectedProduct.Text = "لم يُحدد سطر";
            lblSelectedProduct.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblQtyCaption
            // 
            lblQtyCaption.AutoSize = true;
            lblQtyCaption.Font = new Font("Tahoma", 10F);
            lblQtyCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblQtyCaption.Location = new Point(96, 6);
            lblQtyCaption.Margin = new Padding(0, 6, 4, 0);
            lblQtyCaption.Name = "lblQtyCaption";
            lblQtyCaption.Size = new Size(69, 24);
            lblQtyCaption.TabIndex = 0;
            lblQtyCaption.Text = "الكمية:";
            lblQtyCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numQty
            // 
            numQty.BackColor = Color.White;
            numQty.DecimalPlaces = 3;
            numQty.Font = new Font("Tahoma", 10F);
            numQty.ForeColor = Color.FromArgb(33, 37, 41);
            numQty.Location = new Point(4, 3);
            numQty.Margin = new Padding(4, 3, 4, 3);
            numQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numQty.Name = "numQty";
            numQty.Size = new Size(84, 32);
            numQty.TabIndex = 1;
            numQty.TextAlign = HorizontalAlignment.Center;
            numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // flpPrice
            // 
            flpPrice.AutoSize = true;
            flpPrice.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpPrice.BackColor = Color.FromArgb(170, 220, 170);
            flpPrice.Controls.Add(lblPriceCaption);
            flpPrice.Controls.Add(cbUnitPrice);
            flpPrice.Location = new Point(833, 4);
            flpPrice.Margin = new Padding(4);
            flpPrice.Name = "flpPrice";
            flpPrice.Size = new Size(189, 38);
            flpPrice.TabIndex = 2;
            flpPrice.WrapContents = false;
            // 
            // lblPriceCaption
            // 
            lblPriceCaption.AutoSize = true;
            lblPriceCaption.Font = new Font("Tahoma", 10F);
            lblPriceCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblPriceCaption.Location = new Point(122, 6);
            lblPriceCaption.Margin = new Padding(0, 6, 4, 0);
            lblPriceCaption.Name = "lblPriceCaption";
            lblPriceCaption.Size = new Size(67, 24);
            lblPriceCaption.TabIndex = 0;
            lblPriceCaption.Text = "السعر:";
            lblPriceCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // cbUnitPrice
            // 
            cbUnitPrice.BackColor = Color.White;
            cbUnitPrice.FlatStyle = FlatStyle.Flat;
            cbUnitPrice.Font = new Font("Tahoma", 10F);
            cbUnitPrice.ForeColor = Color.FromArgb(33, 37, 41);
            cbUnitPrice.FormattingEnabled = true;
            cbUnitPrice.Location = new Point(4, 3);
            cbUnitPrice.Margin = new Padding(4, 3, 4, 3);
            cbUnitPrice.Name = "cbUnitPrice";
            cbUnitPrice.Size = new Size(110, 32);
            cbUnitPrice.TabIndex = 1;
            cbUnitPrice.Text = "0.00";
            // 
            // flpLineDiscount
            // 
            flpLineDiscount.AutoSize = true;
            flpLineDiscount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpLineDiscount.BackColor = Color.FromArgb(170, 220, 170);
            flpLineDiscount.Controls.Add(lblLineDiscountCaption);
            flpLineDiscount.Controls.Add(numLineDiscount);
            flpLineDiscount.Location = new Point(654, 4);
            flpLineDiscount.Margin = new Padding(4);
            flpLineDiscount.Name = "flpLineDiscount";
            flpLineDiscount.Size = new Size(171, 38);
            flpLineDiscount.TabIndex = 4;
            flpLineDiscount.WrapContents = false;
            // 
            // lblLineDiscountCaption
            // 
            lblLineDiscountCaption.AutoSize = true;
            lblLineDiscountCaption.Font = new Font("Tahoma", 10F);
            lblLineDiscountCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblLineDiscountCaption.Location = new Point(100, 6);
            lblLineDiscountCaption.Margin = new Padding(0, 6, 4, 0);
            lblLineDiscountCaption.Name = "lblLineDiscountCaption";
            lblLineDiscountCaption.Size = new Size(71, 24);
            lblLineDiscountCaption.TabIndex = 0;
            lblLineDiscountCaption.Text = "الخصم:";
            lblLineDiscountCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numLineDiscount
            // 
            numLineDiscount.BackColor = Color.White;
            numLineDiscount.DecimalPlaces = 2;
            numLineDiscount.Font = new Font("Tahoma", 10F);
            numLineDiscount.ForeColor = Color.FromArgb(33, 37, 41);
            numLineDiscount.Location = new Point(4, 3);
            numLineDiscount.Margin = new Padding(4, 3, 4, 3);
            numLineDiscount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numLineDiscount.Name = "numLineDiscount";
            numLineDiscount.Size = new Size(88, 32);
            numLineDiscount.TabIndex = 1;
            numLineDiscount.TextAlign = HorizontalAlignment.Center;
            // 
            // btnApplyLine
            // 
            btnApplyLine.BackColor = Color.FromArgb(25, 135, 84);
            btnApplyLine.Cursor = Cursors.Hand;
            btnApplyLine.FlatAppearance.BorderSize = 0;
            btnApplyLine.FlatStyle = FlatStyle.Flat;
            btnApplyLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnApplyLine.ForeColor = Color.White;
            btnApplyLine.Location = new Point(475, 4);
            btnApplyLine.Margin = new Padding(4);
            btnApplyLine.Name = "btnApplyLine";
            btnApplyLine.Size = new Size(171, 40);
            btnApplyLine.TabIndex = 5;
            btnApplyLine.Text = "✅ تطبيق";
            btnApplyLine.UseVisualStyleBackColor = false;
            // 
            // btnRemoveLine
            // 
            btnRemoveLine.BackColor = Color.FromArgb(220, 53, 69);
            btnRemoveLine.Cursor = Cursors.Hand;
            btnRemoveLine.FlatAppearance.BorderSize = 0;
            btnRemoveLine.FlatStyle = FlatStyle.Flat;
            btnRemoveLine.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnRemoveLine.ForeColor = Color.White;
            btnRemoveLine.Location = new Point(310, 4);
            btnRemoveLine.Margin = new Padding(4);
            btnRemoveLine.Name = "btnRemoveLine";
            btnRemoveLine.Size = new Size(157, 40);
            btnRemoveLine.TabIndex = 6;
            btnRemoveLine.Text = "🗑 حذف السطر [Del]";
            btnRemoveLine.UseVisualStyleBackColor = false;
            // 
            // btnToggleGridEdit
            // 
            btnToggleGridEdit.BackColor = Color.FromArgb(23, 162, 184);
            btnToggleGridEdit.Cursor = Cursors.Hand;
            btnToggleGridEdit.FlatAppearance.BorderSize = 0;
            btnToggleGridEdit.FlatStyle = FlatStyle.Flat;
            btnToggleGridEdit.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnToggleGridEdit.ForeColor = Color.White;
            btnToggleGridEdit.Location = new Point(112, 4);
            btnToggleGridEdit.Margin = new Padding(4);
            btnToggleGridEdit.Name = "btnToggleGridEdit";
            btnToggleGridEdit.Size = new Size(190, 40);
            btnToggleGridEdit.TabIndex = 7;
            btnToggleGridEdit.Text = "🔒 إيقاف التعديل داخل الشبكة";
            btnToggleGridEdit.UseVisualStyleBackColor = false;
            // 
            // gbTotals
            // 
            gbTotals.BackColor = Color.FromArgb(170, 220, 170);
            gbTotals.Controls.Add(pnlTotals);
            gbTotals.Dock = DockStyle.Bottom;
            gbTotals.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            gbTotals.ForeColor = Color.FromArgb(33, 37, 41);
            gbTotals.Location = new Point(0, 824);
            gbTotals.Name = "gbTotals";
            gbTotals.Padding = new Padding(6, 22, 6, 6);
            gbTotals.Size = new Size(1381, 76);
            gbTotals.TabIndex = 5;
            gbTotals.TabStop = false;
            gbTotals.Text = "الإجماليات";
            // 
            // pnlTotals
            // 
            pnlTotals.BackColor = Color.FromArgb(170, 220, 170);
            pnlTotals.Controls.Add(flpTotals);
            pnlTotals.Location = new Point(6, 22);
            pnlTotals.Name = "pnlTotals";
            pnlTotals.Padding = new Padding(6, 2, 6, 2);
            pnlTotals.Size = new Size(1268, 48);
            pnlTotals.TabIndex = 0;
            // 
            // flpTotals
            // 
            flpTotals.BackColor = Color.FromArgb(170, 220, 170);
            flpTotals.Controls.Add(lblSubTotal);
            flpTotals.Controls.Add(lblDiscountTotal);
            flpTotals.Controls.Add(lblNetTotal);
            flpTotals.Controls.Add(flpInvoiceDiscount);
            flpTotals.Controls.Add(lblTafqit);
            flpTotals.Dock = DockStyle.Fill;
            flpTotals.Location = new Point(6, 2);
            flpTotals.Name = "flpTotals";
            flpTotals.Size = new Size(1256, 44);
            flpTotals.TabIndex = 0;
            flpTotals.WrapContents = false;
            // 
            // lblSubTotal
            // 
            lblSubTotal.AutoSize = true;
            lblSubTotal.Font = new Font("Tahoma", 10F);
            lblSubTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblSubTotal.Location = new Point(1053, 6);
            lblSubTotal.Margin = new Padding(4, 6, 12, 0);
            lblSubTotal.Name = "lblSubTotal";
            lblSubTotal.Size = new Size(199, 24);
            lblSubTotal.TabIndex = 0;
            lblSubTotal.Text = "المجموع الفرعي: 0.00";
            lblSubTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDiscountTotal
            // 
            lblDiscountTotal.AutoSize = true;
            lblDiscountTotal.Font = new Font("Tahoma", 10F);
            lblDiscountTotal.ForeColor = Color.FromArgb(33, 37, 41);
            lblDiscountTotal.Location = new Point(853, 6);
            lblDiscountTotal.Margin = new Padding(4, 6, 12, 0);
            lblDiscountTotal.Name = "lblDiscountTotal";
            lblDiscountTotal.Size = new Size(184, 24);
            lblDiscountTotal.TabIndex = 1;
            lblDiscountTotal.Text = "إجمالي الخصم: 0.00";
            lblDiscountTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblNetTotal
            // 
            lblNetTotal.AutoSize = true;
            lblNetTotal.Font = new Font("Tahoma", 13F, FontStyle.Bold);
            lblNetTotal.ForeColor = Color.FromArgb(14, 82, 52);
            lblNetTotal.Location = new Point(651, 4);
            lblNetTotal.Margin = new Padding(4, 4, 12, 0);
            lblNetTotal.Name = "lblNetTotal";
            lblNetTotal.Size = new Size(186, 31);
            lblNetTotal.TabIndex = 2;
            lblNetTotal.Text = "الصافي: 0.00";
            lblNetTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpInvoiceDiscount
            // 
            flpInvoiceDiscount.AutoSize = true;
            flpInvoiceDiscount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpInvoiceDiscount.BackColor = Color.FromArgb(170, 220, 170);
            flpInvoiceDiscount.Controls.Add(lblInvoiceDiscountCaption);
            flpInvoiceDiscount.Controls.Add(numInvoiceDiscount);
            flpInvoiceDiscount.Location = new Point(400, 4);
            flpInvoiceDiscount.Margin = new Padding(4);
            flpInvoiceDiscount.Name = "flpInvoiceDiscount";
            flpInvoiceDiscount.Size = new Size(235, 38);
            flpInvoiceDiscount.TabIndex = 3;
            flpInvoiceDiscount.WrapContents = false;
            // 
            // lblInvoiceDiscountCaption
            // 
            lblInvoiceDiscountCaption.AutoSize = true;
            lblInvoiceDiscountCaption.Font = new Font("Tahoma", 10F);
            lblInvoiceDiscountCaption.ForeColor = Color.FromArgb(33, 37, 41);
            lblInvoiceDiscountCaption.Location = new Point(112, 6);
            lblInvoiceDiscountCaption.Margin = new Padding(0, 6, 4, 0);
            lblInvoiceDiscountCaption.Name = "lblInvoiceDiscountCaption";
            lblInvoiceDiscountCaption.Size = new Size(123, 24);
            lblInvoiceDiscountCaption.TabIndex = 0;
            lblInvoiceDiscountCaption.Text = "خصم الفاتورة:";
            lblInvoiceDiscountCaption.TextAlign = ContentAlignment.MiddleRight;
            // 
            // numInvoiceDiscount
            // 
            numInvoiceDiscount.BackColor = Color.White;
            numInvoiceDiscount.DecimalPlaces = 2;
            numInvoiceDiscount.Font = new Font("Tahoma", 10F);
            numInvoiceDiscount.ForeColor = Color.FromArgb(33, 37, 41);
            numInvoiceDiscount.Location = new Point(4, 3);
            numInvoiceDiscount.Margin = new Padding(4, 3, 4, 3);
            numInvoiceDiscount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numInvoiceDiscount.Name = "numInvoiceDiscount";
            numInvoiceDiscount.Size = new Size(100, 32);
            numInvoiceDiscount.TabIndex = 1;
            numInvoiceDiscount.TextAlign = HorizontalAlignment.Center;
            // 
            // lblTafqit
            // 
            lblTafqit.AutoEllipsis = true;
            lblTafqit.BorderStyle = BorderStyle.FixedSingle;
            lblTafqit.Font = new Font("Tahoma", 9F, FontStyle.Bold);
            lblTafqit.ForeColor = Color.FromArgb(14, 82, 52);
            lblTafqit.Location = new Point(4, 4);
            lblTafqit.Margin = new Padding(4);
            lblTafqit.Name = "lblTafqit";
            lblTafqit.Padding = new Padding(4, 0, 4, 0);
            lblTafqit.Size = new Size(388, 34);
            lblTafqit.TabIndex = 4;
            lblTafqit.Text = "—";
            lblTafqit.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(25, 135, 84);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Tahoma", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(1128, 0);
            btnSave.Margin = new Padding(6, 0, 6, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(231, 46);
            btnSave.TabIndex = 0;
            btnSave.Text = "✅ حفظ وترحيل [F4]";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            btnNew.BackColor = Color.FromArgb(13, 110, 253);
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderSize = 0;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnNew.ForeColor = Color.White;
            btnNew.Location = new Point(968, 0);
            btnNew.Margin = new Padding(6, 0, 6, 0);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(148, 46);
            btnNew.TabIndex = 1;
            btnNew.Text = "🆕 جديد [F2]";
            btnNew.UseVisualStyleBackColor = false;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(108, 117, 125);
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Tahoma", 10F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(808, 0);
            btnClose.Margin = new Padding(6, 0, 6, 0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(148, 46);
            btnClose.TabIndex = 2;
            btnClose.Text = "✖ إغلاق [Esc]";
            btnClose.UseVisualStyleBackColor = false;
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
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 1381F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpRoot.Controls.Add(pnlContent, 1, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1381, 900);
            tlpRoot.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(170, 220, 170);
            pnlContent.Controls.Add(gbCart);
            pnlContent.Controls.Add(gbTotals);
            pnlContent.Controls.Add(gbCustomerPayment);
            pnlContent.Controls.Add(gbSalesCommands);
            pnlContent.Controls.Add(gbToolbar);
            pnlContent.Controls.Add(pnlHeader);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 0);
            pnlContent.Margin = new Padding(0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1381, 900);
            pnlContent.TabIndex = 0;
            // 
            // frmPOS
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(170, 220, 170);
            ClientSize = new Size(1381, 900);
            Controls.Add(tlpRoot);
            Font = new Font("Tahoma", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MinimumSize = new Size(1024, 800);
            Name = "frmPOS";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نقطة البيع";
            pnlHeader.ResumeLayout(false);
            gbSalesCommands.ResumeLayout(false);
            pnlTop.ResumeLayout(false);
            flpTopBar.ResumeLayout(false);
            flpTopBar.PerformLayout();
            flpBarcode.ResumeLayout(false);
            flpBarcode.PerformLayout();
            flpProductSearch.ResumeLayout(false);
            flpProductSearch.PerformLayout();
            flpCategory.ResumeLayout(false);
            flpCategory.PerformLayout();
            gbCustomerPayment.ResumeLayout(false);
            pnlPayment.ResumeLayout(false);
            flpPayment.ResumeLayout(false);
            flpPayment.PerformLayout();
            flpCustomer.ResumeLayout(false);
            flpCustomer.PerformLayout();
            flpWarehouse.ResumeLayout(false);
            flpWarehouse.PerformLayout();
            flpCashBox.ResumeLayout(false);
            flpCashBox.PerformLayout();
            flpPaid.ResumeLayout(false);
            flpPaid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPaid).EndInit();
            gbCart.ResumeLayout(false);
            pnlCart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlProducts.ResumeLayout(false);
            pnlProducts.PerformLayout();
            pnlLine.ResumeLayout(false);
            flpLine.ResumeLayout(false);
            flpLine.PerformLayout();
            flpQty.ResumeLayout(false);
            flpQty.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            flpPrice.ResumeLayout(false);
            flpPrice.PerformLayout();
            flpLineDiscount.ResumeLayout(false);
            flpLineDiscount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLineDiscount).EndInit();
            gbTotals.ResumeLayout(false);
            pnlTotals.ResumeLayout(false);
            flpTotals.ResumeLayout(false);
            flpTotals.PerformLayout();
            flpInvoiceDiscount.ResumeLayout(false);
            flpInvoiceDiscount.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInvoiceDiscount).EndInit();
            gbToolbar.ResumeLayout(false);
            flpToolbar.ResumeLayout(false);
            flpToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            tlpRoot.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Label lblInvoiceInfo;
        private System.Windows.Forms.GroupBox gbToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.GroupBox gbSalesCommands;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.FlowLayoutPanel flpTopBar;
        private System.Windows.Forms.FlowLayoutPanel flpBarcode;
        private System.Windows.Forms.Label lblBarcodeCaption;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.FlowLayoutPanel flpProductSearch;
        private System.Windows.Forms.Label lblProductSearchCaption;
        private System.Windows.Forms.TextBox txtProductSearch;
        private System.Windows.Forms.FlowLayoutPanel flpCategory;
        private System.Windows.Forms.Label lblCategoryCaption;
        private System.Windows.Forms.ComboBox cbCategory;
        private System.Windows.Forms.Button btnRefreshCatalog;
        private System.Windows.Forms.GroupBox gbCustomerPayment;
        private System.Windows.Forms.Panel pnlPayment;
        private System.Windows.Forms.FlowLayoutPanel flpPayment;
        private System.Windows.Forms.FlowLayoutPanel flpCustomer;
        private System.Windows.Forms.Label lblCustomerCaption;
        private System.Windows.Forms.Label lblCustomerCaptionReq;
        private System.Windows.Forms.TextBox txtSelectedCustomer;
        private System.Windows.Forms.Button btnPickCustomer;
        private System.Windows.Forms.FlowLayoutPanel flpWarehouse;
        private System.Windows.Forms.Label lblWarehouseCaption;
        private System.Windows.Forms.Label lblWarehouseCaptionReq;
        private System.Windows.Forms.ComboBox cbWarehouse;
        private System.Windows.Forms.FlowLayoutPanel flpCashBox;
        private System.Windows.Forms.Label lblCashBoxCaption;
        private System.Windows.Forms.Label lblCashBoxCaptionReq;
        private System.Windows.Forms.ComboBox cbCashBox;
        private System.Windows.Forms.RadioButton rbtnCash;
        private System.Windows.Forms.RadioButton rbtnCredit;
        private System.Windows.Forms.RadioButton rbtnMixed;
        private System.Windows.Forms.FlowLayoutPanel flpPaid;
        private System.Windows.Forms.Label lblPaidCaption;
        private System.Windows.Forms.NumericUpDown numPaid;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.GroupBox gbCart;
        private System.Windows.Forms.Panel pnlCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.Panel pnlLine;
        private System.Windows.Forms.FlowLayoutPanel flpLine;
        private System.Windows.Forms.Label lblSelectedProduct;
        private System.Windows.Forms.FlowLayoutPanel flpQty;
        private System.Windows.Forms.Label lblQtyCaption;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.FlowLayoutPanel flpPrice;
        private System.Windows.Forms.Label lblPriceCaption;
        private System.Windows.Forms.ComboBox cbUnitPrice;
        private System.Windows.Forms.FlowLayoutPanel flpLineDiscount;
        private System.Windows.Forms.Label lblLineDiscountCaption;
        private System.Windows.Forms.NumericUpDown numLineDiscount;
        private System.Windows.Forms.Button btnApplyLine;
        private System.Windows.Forms.Button btnRemoveLine;
        private System.Windows.Forms.Button btnToggleGridEdit;
        private System.Windows.Forms.Panel pnlProducts;
        private System.Windows.Forms.FlowLayoutPanel flpProducts;
        private System.Windows.Forms.GroupBox gbTotals;
        private System.Windows.Forms.Panel pnlTotals;
        private System.Windows.Forms.FlowLayoutPanel flpTotals;
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblDiscountTotal;
        private System.Windows.Forms.Label lblNetTotal;
        private System.Windows.Forms.FlowLayoutPanel flpInvoiceDiscount;
        private System.Windows.Forms.Label lblInvoiceDiscountCaption;
        private System.Windows.Forms.NumericUpDown numInvoiceDiscount;
        private System.Windows.Forms.Label lblTafqit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private TableLayoutPanel tlpRoot;
        private Panel pnlContent;
    }
}
